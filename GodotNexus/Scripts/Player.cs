using Godot;

namespace Nexus.GodotGame;

public partial class Player : CharacterBody3D
{
    private const float WalkSpeed = 5.2f;
    private const float RunSpeed = 8.1f;
    private const float Acceleration = 22f;
    private const float Gravity = 22f;
    private Node3D _visual = null!;
    private Node3D _cameraPivot = null!;
    private Camera3D _camera = null!;
    private float _yaw;
    private float _pitch = -0.22f;
    private float _attackCooldown;
    private float _dodgeTimer;
    private float _comboTimer;
    private int _comboStep;
    private bool _attacking;
    private int _health = 100;

    public override void _Ready()
    {
        FloorSnapLength = 0.3f;
        var collider = new CollisionShape3D { Shape = new CapsuleShape3D { Radius = 0.42f, Height = 1.85f }, Position = new Vector3(0, 0.93f, 0) };
        AddChild(collider);
        _visual = new Node3D { Name = "CharacterVisual" };
        AddChild(_visual);
        BuildCharacter();
        _cameraPivot = new Node3D { Position = new Vector3(0, 1.45f, 0) };
        AddChild(_cameraPivot);
        var spring = new SpringArm3D { SpringLength = 5.4f, CollisionMask = 1, Margin = 0.2f };
        _cameraPivot.AddChild(spring);
        _camera = new Camera3D { Current = true, Fov = 72, Position = new Vector3(1.25f, 0.5f, 0) };
        spring.AddChild(_camera);
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            _yaw -= motion.Relative.X * 0.0028f;
            _pitch = Mathf.Clamp(_pitch - motion.Relative.Y * 0.0022f, -0.62f, 0.22f);
            _cameraPivot.Rotation = new Vector3(_pitch, _yaw, 0);
        }
        if (input is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        if (input is InputEventMouseButton button && button.Pressed)
        {
            if (Input.MouseMode == Input.MouseModeEnum.Visible) Input.MouseMode = Input.MouseModeEnum.Captured;
            if (button.ButtonIndex == MouseButton.Left) StartAttack();
            if (button.ButtonIndex == MouseButton.Right) StartDodge();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _attackCooldown = Mathf.Max(0, _attackCooldown - dt);
        _dodgeTimer = Mathf.Max(0, _dodgeTimer - dt);
        _comboTimer = Mathf.Max(0, _comboTimer - dt);
        if (_comboTimer <= 0) _comboStep = 0;

        Vector2 input = Vector2.Zero;
        if (Input.IsKeyPressed(Key.A)) input.X -= 1;
        if (Input.IsKeyPressed(Key.D)) input.X += 1;
        if (Input.IsKeyPressed(Key.W)) input.Y -= 1;
        if (Input.IsKeyPressed(Key.S)) input.Y += 1;
        input = input.Normalized();

        Vector3 forward = new Vector3(-Mathf.Sin(_yaw), 0, -Mathf.Cos(_yaw));
        Vector3 right = new Vector3(Mathf.Cos(_yaw), 0, -Mathf.Sin(_yaw));
        Vector3 direction = (right * input.X + forward * -input.Y).Normalized();
        float speed = Input.IsKeyPressed(Key.Shift) ? RunSpeed : WalkSpeed;
        float control = IsOnFloor() ? 1f : 0.72f;
        Vector3 velocity = Velocity;
        Vector3 target = direction * speed * control;
        velocity.X = Mathf.MoveToward(velocity.X, target.X, Acceleration * dt);
        velocity.Z = Mathf.MoveToward(velocity.Z, target.Z, Acceleration * dt);

        if (_dodgeTimer > 0)
        {
            Vector3 dodgeDirection = direction.LengthSquared() > 0.01f ? direction : forward;
            velocity.X = dodgeDirection.X * 12.5f;
            velocity.Z = dodgeDirection.Z * 12.5f;
        }
        if (IsOnFloor())
        {
            if (Input.IsKeyPressed(Key.Space)) velocity.Y = 7.2f;
            else velocity.Y = -0.2f;
        }
        else velocity.Y -= Gravity * dt;

        Velocity = velocity;
        MoveAndSlide();

        if (direction.LengthSquared() > 0.01f && _dodgeTimer <= 0)
        {
            float targetAngle = Mathf.Atan2(direction.X, direction.Z);
            _visual.Rotation = new Vector3(0, Mathf.LerpAngle(_visual.Rotation.Y, targetAngle, dt * 13f), 0);
        }
        Animate(dt, input.Length() > 0.05f);
    }

    public void ReceiveHit(int damage)
    {
        _health = Mathf.Max(0, _health - damage);
        if (_health == 0)
        {
            _health = 100;
            GlobalPosition = new Vector3(0, 1.2f, 4);
            Velocity = Vector3.Zero;
        }
    }

    private void StartAttack()
    {
        if (_attackCooldown > 0) return;
        _comboStep = _comboTimer > 0 ? (_comboStep % 3) + 1 : 1;
        _comboTimer = 0.72f;
        _attackCooldown = 0.34f;
        _attacking = true;
        _visual.Scale = new Vector3(1.08f, 0.96f, 1.08f);
        GetTree().CreateTimer(0.16).Timeout += () => _attacking = false;
        GetTree().CreateTimer(0.11).Timeout += DealDamage;
    }

    private void DealDamage()
    {
        foreach (var node in GetTree().GetNodesInGroup("enemies"))
            if (node is Enemy enemy && GlobalPosition.DistanceTo(enemy.GlobalPosition) < 2.35f)
                enemy.TakeDamage(_comboStep == 3 ? 38 : 24);
    }

    private void StartDodge()
    {
        if (_dodgeTimer > 0) return;
        _dodgeTimer = 0.22f;
        _attackCooldown = Mathf.Max(_attackCooldown, 0.18f);
    }

    private void Animate(float dt, bool moving)
    {
        float bob = moving && IsOnFloor() ? Mathf.Sin((float)Time.GetTicksMsec() * 0.012f) * 0.045f : 0;
        _visual.Position = new Vector3(0, bob, 0);
        Vector3 goalScale = _attacking ? new Vector3(1.08f, 0.96f, 1.08f) : Vector3.One;
        _visual.Scale = _visual.Scale.Lerp(goalScale, dt * 10f);
    }

    private void BuildCharacter()
    {
        var jacket = Mat(new Color(0.12f, 0.27f, 0.34f), 0.78f);
        var pants = Mat(new Color(0.12f, 0.15f, 0.18f), 0.86f);
        var skin = Mat(new Color(0.64f, 0.42f, 0.29f), 0.72f);
        var dark = Mat(new Color(0.035f, 0.045f, 0.052f), 0.58f);
        Part(new CapsuleMesh { Radius = 0.3f, Height = 0.82f, RadialSegments = 20, Rings = 8 }, new Vector3(0, 1.15f, 0), jacket);
        Part(new SphereMesh { Radius = 0.23f, Height = 0.46f, RadialSegments = 20, Rings = 12 }, new Vector3(0, 1.78f, 0), skin);
        Part(new BoxMesh { Size = new Vector3(0.48f, 0.14f, 0.48f) }, new Vector3(0, 1.96f, 0), dark);
        Part(new CapsuleMesh { Radius = 0.13f, Height = 0.83f, RadialSegments = 12 }, new Vector3(-0.15f, 0.48f, 0), pants);
        Part(new CapsuleMesh { Radius = 0.13f, Height = 0.83f, RadialSegments = 12 }, new Vector3(0.15f, 0.48f, 0), pants);
        Part(new CapsuleMesh { Radius = 0.105f, Height = 0.72f, RadialSegments = 12 }, new Vector3(-0.39f, 1.17f, 0), jacket, new Vector3(0, 0, -0.16f));
        Part(new CapsuleMesh { Radius = 0.105f, Height = 0.72f, RadialSegments = 12 }, new Vector3(0.39f, 1.17f, 0), jacket, new Vector3(0, 0, 0.16f));
        Part(new BoxMesh { Size = new Vector3(0.25f, 0.12f, 0.39f) }, new Vector3(-0.15f, 0.12f, -0.04f), dark);
        Part(new BoxMesh { Size = new Vector3(0.25f, 0.12f, 0.39f) }, new Vector3(0.15f, 0.12f, -0.04f), dark);
    }

    private void Part(Mesh mesh, Vector3 position, Material material, Vector3? rotation = null)
    {
        var part = new MeshInstance3D { Mesh = mesh, Position = position, MaterialOverride = material };
        if (rotation.HasValue) part.Rotation = rotation.Value;
        _visual.AddChild(part);
    }

    private static StandardMaterial3D Mat(Color color, float roughness) =>
        new() { AlbedoColor = color, Roughness = roughness, Metallic = 0.02f, ClearcoatEnabled = true, Clearcoat = 0.12f };
}
