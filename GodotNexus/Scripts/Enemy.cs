using Godot;

namespace Nexus.GodotGame;

public partial class Enemy : CharacterBody3D
{
    private int _health=100;
    private Node3D? _player;
    private StandardMaterial3D _bodyMaterial=null!;
    private int _dimension;
    private Color _baseColor=new(0.48f,0.19f,0.12f);
    private double _attackWait=0.7;
    private Node3D _model=null!;
    private AnimationPlayer? _animationPlayer;
    private string _currentAnimation = "";

    public int Health => _health;

    public override void _Ready()
    {
        AddToGroup("enemies");
        AddChild(new CollisionShape3D { Shape=new CapsuleShape3D { Radius=0.46f,Height=1.9f },Position=new Vector3(0,0.95f,0) });
        _model=new Node3D { Name="ModeloCriatura" }; AddChild(_model);
        _player=GetTree().GetFirstNodeInGroup("player") as Node3D;
        _bodyMaterial=CreatureModels.Build(_model,0,_baseColor);
    }

    public void ResetForDimension(Vector3 position,Color accent,int dimension,string? selectedModelPath = null)
    {
        _health=100; _attackWait=0.7; GlobalPosition=position; Velocity=Vector3.Zero; _model.Visible=true;
        _dimension=dimension; _baseColor=accent.Darkened(0.50f);
        _bodyMaterial=CreatureModels.Build(_model,dimension,_baseColor,selectedModelPath);
        _animationPlayer = CreatureModels.FindAnimationPlayer(_model);
        _currentAnimation = "";
        PlayAnimation("Idle");
        CollisionLayer=1; CollisionMask=1;
    }

    public void MarkTamed()
    {
        _health = 0;
        _model.Visible = false;
        CollisionLayer = 0;
        CollisionMask = 0;
        Velocity = Vector3.Zero;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_health<=0||!GodotObject.IsInstanceValid(_player))return;
        Vector3 toPlayer=_player!.GlobalPosition-GlobalPosition; toPlayer.Y=0; float distance=toPlayer.Length();
        if(distance>0.95f&&distance<14f)
        {
            Vector3 direction=toPlayer.Normalized();
            Velocity=new Vector3(direction.X*2.0f,IsOnFloor()?-0.15f:Velocity.Y-22f*(float)delta,direction.Z*2.0f);
            MoveAndSlide(); LookAt(new Vector3(_player.GlobalPosition.X,GlobalPosition.Y,_player.GlobalPosition.Z));
            _model.Position=new Vector3(0,Mathf.Abs(Mathf.Sin((float)Time.GetTicksMsec()*0.008f))*0.025f,0);
            PlayAnimation(distance > 5f ? "Run" : "Walk");
        }
        else PlayAnimation("Idle");
        _attackWait-=delta;
        if(distance<1.5f&&_attackWait<=0)
        {
            _attackWait=1.25;
            if (_animationPlayer != null) PlayAnimation("Attack", "Bite");
            if(_player is Player player)player.ReceiveHit(8);
        }
    }

    public void TakeDamage(int amount)
    {
        if(_health<=0)return;
        _health=Mathf.Max(0,_health-amount); _bodyMaterial.AlbedoColor=new Color(1f,0.42f,0.24f);
        GetTree().CreateTimer(0.14).Timeout+=()=>{if(GodotObject.IsInstanceValid(_bodyMaterial)&&_health>0)_bodyMaterial.AlbedoColor=_baseColor;};
        if(_health==0)
        {
            _model.Visible=false; CollisionLayer=0; CollisionMask=0; Velocity=Vector3.Zero;
            var root=GetTree().Root.FindChild("Main",true,false);
            if(root is Main main) main.Notify("VIGÍA VENCIDO · Habla con él de nuevo con E. Usa 1–6 para explorar los seis mundos.");
        }
    }
    private void PlayAnimation(params string[] preferredNames)
    {
        if (_animationPlayer == null) return;
        foreach (string preferred in preferredNames)
        foreach (string clip in _animationPlayer.GetAnimationList())
        {
            if (!string.Equals(clip, preferred, System.StringComparison.OrdinalIgnoreCase)) continue;
            if (_currentAnimation != clip) { _animationPlayer.Play(clip); _currentAnimation = clip; }
            return;
        }
    }

    private void Part(Mesh mesh,Vector3 position,Material material)
    { _model.AddChild(new MeshInstance3D { Mesh=mesh,Position=position,MaterialOverride=material }); }
}
