using Godot;

namespace Nexus.GodotGame;

public partial class Enemy : CharacterBody3D
{
    private int _health = 100;
    private int _maxHealth = 100;
    private Node3D? _player;
    private StandardMaterial3D _bodyMaterial = null!;
    private int _dimension;
    private bool _isBoss;
    private Color _baseColor = new(0.48f,0.19f,0.12f);
    private double _attackWait = 0.7;
    private double _bossWindup;
    private Node3D _model = null!;
    private AnimationPlayer? _animationPlayer;
    private string _currentAnimation = "";
    private Label3D _bossWarning = null!;

    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public bool IsBoss => _isBoss;

    public override void _Ready()
    {
        AddToGroup("enemies");
        AddChild(new CollisionShape3D { Shape=new CapsuleShape3D { Radius=0.46f,Height=1.9f },Position=new Vector3(0,0.95f,0) });
        _model = new Node3D { Name="ModeloCriatura" };
        AddChild(_model);
        _bossWarning = new Label3D { Name="AvisoDeAtaquePesado",Text="¡GOLPE PESADO! · ESQUIVA",Position=new Vector3(0,2.7f,0),FontSize=24,PixelSize=0.01f,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,Modulate=new Color(1f,0.45f,0.24f),Visible=false };
        AddChild(_bossWarning);
        _player = GetTree().GetFirstNodeInGroup("player") as Node3D;
        _bodyMaterial = CreatureModels.Build(_model,0,_baseColor);
    }

    public void ResetForDimension(Vector3 position,Color accent,int dimension,string? selectedModelPath = null)
    {
        _dimension = dimension;
        _isBoss = dimension == 0;
        _maxHealth = _isBoss ? 420 : 100;
        _health = _maxHealth;
        _attackWait = _isBoss ? 1.8 : 0.7;
        _bossWindup = 0;
        GlobalPosition = position;
        Velocity = Vector3.Zero;
        _model.Visible = true;
        _bossWarning.Visible = false;
        _baseColor = accent.Darkened(0.50f);
        _bodyMaterial = CreatureModels.Build(_model,dimension,_baseColor,selectedModelPath);
        AnimeStyle.Apply(_model,new Color(0.035f,0.025f,0.08f));
        _animationPlayer = CreatureModels.FindAnimationPlayer(_model);
        _currentAnimation = "";
        PlayAnimation("Idle");
        CollisionLayer = 1;
        CollisionMask = 1;
    }

    public void RestoreHealth(int health)
    {
        _health = Mathf.Clamp(health,0,_maxHealth);
        if (_health == 0)
        {
            _model.Visible = false;
            _bossWarning.Visible = false;
            CollisionLayer = 0;
            CollisionMask = 0;
        }
    }

    public void MarkTamed()
    {
        _health = 0;
        _model.Visible = false;
        _bossWarning.Visible = false;
        CollisionLayer = 0;
        CollisionMask = 0;
        Velocity = Vector3.Zero;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_health <= 0 || !GodotObject.IsInstanceValid(_player)) return;
        Vector3 toPlayer = _player!.GlobalPosition - GlobalPosition;
        toPlayer.Y = 0;
        float distance = toPlayer.Length();
        if (distance > 0.95f && distance < (_isBoss ? 20f : 14f))
        {
            Vector3 direction = toPlayer.Normalized();
            float speed = _isBoss ? 2.4f : 2.0f;
            Velocity = new Vector3(direction.X*speed,IsOnFloor() ? -0.15f : Velocity.Y-22f*(float)delta,direction.Z*speed);
            MoveAndSlide();
            LookAt(new Vector3(_player.GlobalPosition.X,GlobalPosition.Y,_player.GlobalPosition.Z));
            _model.Position = new Vector3(0,Mathf.Abs(Mathf.Sin((float)Time.GetTicksMsec()*0.008f))*0.025f,0);
            PlayAnimation(distance > 5f ? "Run" : "Walk");
        }
        else PlayAnimation("Idle");

        _attackWait -= delta;
        if (_isBoss)
        {
            if (_bossWindup > 0)
            {
                _bossWindup -= delta;
                if (_bossWindup <= 0)
                {
                    _bossWarning.Visible = false;
                    if (distance < 4.7f && _player is Player target) target.ReceiveHit(26);
                    _attackWait = 2.25;
                    PlayAnimation("Attack","Run","Idle");
                }
                return;
            }
            if (distance < 4.8f && _attackWait <= 0)
            {
                _bossWindup = 0.82;
                _bossWarning.Visible = true;
                PlayAnimation("Attack","Run");
            }
        }
        else if (distance < 1.5f && _attackWait <= 0)
        {
            _attackWait = 1.25;
            PlayAnimation("Attack","Bite");
            if (_player is Player target) target.ReceiveHit(8);
        }
    }

    public void TakeDamage(int amount)
    {
        if (_health <= 0) return;
        _health = Mathf.Max(0,_health-amount);
        _bodyMaterial.AlbedoColor = new Color(1f,0.42f,0.24f);
        var mainNode = GetTree().Root.FindChild("Main",true,false);
        if (mainNode is Main hud) { hud.RefreshHud(); hud.SaveProgress(); }
        GetTree().CreateTimer(0.14).Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(_bodyMaterial) && _health > 0) _bodyMaterial.AlbedoColor = _baseColor;
        };
        if (_health == 0)
        {
            _model.Visible = false;
            _bossWarning.Visible = false;
            CollisionLayer = 0;
            CollisionMask = 0;
            Velocity = Vector3.Zero;
            if (mainNode is Main main)
            {
                if (_isBoss) main.OnBossDefeated();
                else main.Notify("VIGÍA VENCIDO · Usa 1–6 para explorar los seis mundos.");
            }
        }
    }

    private void PlayAnimation(params string[] preferredNames)
    {
        if (_animationPlayer == null) return;
        foreach (string preferred in preferredNames)
        foreach (string clip in _animationPlayer.GetAnimationList())
        {
            if (!string.Equals(clip,preferred,System.StringComparison.OrdinalIgnoreCase)) continue;
            if (_currentAnimation != clip) { _animationPlayer.Play(clip); _currentAnimation = clip; }
            return;
        }
    }
}
