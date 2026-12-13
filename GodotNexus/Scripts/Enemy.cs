using Godot;

namespace Nexus.GodotGame;

public partial class Enemy : CharacterBody3D
{
    private int _health = 100;
    private MeshInstance3D _body = null!;
    private double _attackWait = 0.7;
    private Node3D? _player;
    private StandardMaterial3D _bodyMaterial = null!;

    public override void _Ready()
    {
        AddToGroup("enemies");
        AddChild(new CollisionShape3D { Shape = new CapsuleShape3D { Radius = 0.45f, Height = 1.8f }, Position = new Vector3(0, 0.9f, 0) });
        _body = new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = 0.36f, Height = 1.72f, RadialSegments = 18, Rings = 8 },
            Position = new Vector3(0, 0.9f, 0),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.48f, 0.19f, 0.12f), Roughness = 0.76f }
        };
        _bodyMaterial = (StandardMaterial3D)_body.MaterialOverride!;
        AddChild(_body);
        var head = new MeshInstance3D { Mesh = new SphereMesh { Radius = 0.24f, Height = 0.48f }, Position = new Vector3(0, 1.83f, 0) };
        head.MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.61f, 0.4f, 0.29f), Roughness = 0.75f };
        AddChild(head);
        _player = GetTree().GetFirstNodeInGroup("player") as Node3D;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_health <= 0 || !GodotObject.IsInstanceValid(_player)) return;
        Vector3 toPlayer = _player!.GlobalPosition - GlobalPosition;
        toPlayer.Y = 0;
        float distance = toPlayer.Length();
        if (distance > 0.9f && distance < 13f)
        {
            Vector3 direction = toPlayer.Normalized();
            Velocity = new Vector3(direction.X * 2.2f, Velocity.Y - 22f * (float)delta, direction.Z * 2.2f);
            MoveAndSlide();
            LookAt(new Vector3(_player.GlobalPosition.X, GlobalPosition.Y, _player.GlobalPosition.Z));
        }
        _attackWait -= delta;
        if (distance < 1.45f && _attackWait <= 0)
        {
            _attackWait = 1.25;
            if (_player is Player player) player.ReceiveHit(9);
        }
    }

    public void TakeDamage(int amount)
    {
        if (_health <= 0) return;
        _health = Mathf.Max(0, _health - amount);
        _bodyMaterial.AlbedoColor = new Color(0.95f, 0.42f, 0.28f);
        GetTree().CreateTimer(0.14).Timeout += () => { if (GodotObject.IsInstanceValid(_bodyMaterial)) _bodyMaterial.AlbedoColor = new Color(0.48f, 0.19f, 0.12f); };
        if (_health == 0)
        {
            QueueFree();
            var popup = GetTree().Root.FindChild("Main", true, false);
            if (popup is Main main) main.Notify("Centinela derrotado · E para entrenar criatura");
        }
    }
}
