using Godot;

namespace Nexus.GodotGame;

public partial class Enemy : CharacterBody3D
{
    private int _health=100;
    private Node3D? _player;
    private StandardMaterial3D _bodyMaterial=null!;
    private Color _baseColor=new(0.48f,0.19f,0.12f);
    private double _attackWait=0.7;
    private Node3D _model=null!;

    public override void _Ready()
    {
        AddToGroup("enemies");
        AddChild(new CollisionShape3D { Shape=new CapsuleShape3D { Radius=0.43f,Height=1.8f },Position=new Vector3(0,0.9f,0) });
        _model=new Node3D { Name="ModeloVigia" }; AddChild(_model);
        _bodyMaterial=new StandardMaterial3D { AlbedoColor=_baseColor,Roughness=0.74f };
        Part(new CapsuleMesh { Radius=0.36f,Height=1.16f,RadialSegments=26,Rings=12 },new Vector3(0,1.02f,0),_bodyMaterial);
        Part(new SphereMesh { Radius=0.245f,Height=0.48f,RadialSegments=24,Rings=16 },new Vector3(0,1.78f,0),new StandardMaterial3D { AlbedoColor=new Color(0.38f,0.25f,0.19f),Roughness=0.7f });
        var armor=new StandardMaterial3D { AlbedoColor=new Color(0.12f,0.15f,0.18f),Metallic=0.48f,Roughness=0.34f };
        Part(new BoxMesh { Size=new Vector3(0.72f,0.2f,0.42f) },new Vector3(0,1.47f,0),armor);
        Part(new BoxMesh { Size=new Vector3(0.16f,0.52f,0.2f) },new Vector3(-0.40f,1.12f,0),armor);
        Part(new BoxMesh { Size=new Vector3(0.16f,0.52f,0.2f) },new Vector3(0.40f,1.12f,0),armor);
        var eye=new StandardMaterial3D { AlbedoColor=new Color(1f,0.32f,0.11f),EmissionEnabled=true,Emission=new Color(0.9f,0.12f,0.02f) };
        Part(new SphereMesh { Radius=0.055f,Height=0.075f,RadialSegments=12,Rings=8 },new Vector3(-0.085f,1.8f,-0.213f),eye);
        Part(new SphereMesh { Radius=0.055f,Height=0.075f,RadialSegments=12,Rings=8 },new Vector3(0.085f,1.8f,-0.213f),eye);
        Part(new BoxMesh { Size=new Vector3(0.25f,0.06f,0.06f) },new Vector3(0,1.44f,-0.24f),new StandardMaterial3D { AlbedoColor=new Color(0.8f,0.24f,0.08f),EmissionEnabled=true,Emission=new Color(0.35f,0.05f,0.01f) });
        _player=GetTree().GetFirstNodeInGroup("player") as Node3D;
    }

    public void ResetForDimension(Vector3 position,Color accent)
    {
        _health=100; _attackWait=0.7; GlobalPosition=position; Velocity=Vector3.Zero; _model.Visible=true;
        _baseColor=accent.Darkened(0.50f); _bodyMaterial.AlbedoColor=_baseColor;
        CollisionLayer=1; CollisionMask=1;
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
        }
        _attackWait-=delta;
        if(distance<1.5f&&_attackWait<=0){_attackWait=1.25;if(_player is Player player)player.ReceiveHit(8);}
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
    private void Part(Mesh mesh,Vector3 position,Material material)
    { _model.AddChild(new MeshInstance3D { Mesh=mesh,Position=position,MaterialOverride=material }); }
}
