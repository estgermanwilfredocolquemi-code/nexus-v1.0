using System;
using Godot;

namespace Nexus.GodotGame;

public partial class Player : CharacterBody3D
{
    private const float WalkSpeed = 5.2f, RunSpeed = 8.1f, Acceleration = 20f, Gravity = 22f;
    private Node3D _visual = null!, _cameraPivot = null!, _leftArm = null!, _rightArm = null!, _leftLeg = null!, _rightLeg = null!, _torso = null!, _weapon = null!;
    private float _yaw, _pitch = -0.18f, _attackCooldown, _dodgeTimer, _invulnerableTimer, _comboTimer, _attackTime, _walkPhase;
    private int _comboStep;
    private bool _attacking;
    private int _health = 100, _maxHealth = 100, _level = 1, _experience;
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int Level => _level;
    public int Experience => _experience;
    public int ExperienceForNextLevel => _level * 100;

    private MeshInstance3D? _slashEffect;
    private AnimationPlayer? _modelAnimationPlayer;
    private string _currentModelAnimation = "";

    public override void _Ready()
    {
        MotionMode = MotionModeEnum.Grounded;
        UpDirection = Vector3.Up;
        FloorSnapLength = 0.55f;
        FloorStopOnSlope = true;
        AddChild(new CollisionShape3D { Shape = new CapsuleShape3D { Radius=0.38f,Height=1.82f }, Position=new Vector3(0,0.91f,0) });
        _visual = new Node3D { Name="CharacterVisual" }; AddChild(_visual);
        BuildCharacter();
        BuildSlashEffect();
        _cameraPivot = new Node3D { Position=new Vector3(0,1.52f,0) }; AddChild(_cameraPivot);
        var spring = new SpringArm3D { SpringLength=5.0f,CollisionMask=1,Margin=0.2f }; _cameraPivot.AddChild(spring);
        spring.AddChild(new Camera3D { Current=true,Fov=70,Position=new Vector3(1.2f,0.45f,0) });
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is InputEventMouseMotion motion && Input.MouseMode==Input.MouseModeEnum.Captured)
        { _yaw-=motion.Relative.X*0.0027f; _pitch=Mathf.Clamp(_pitch-motion.Relative.Y*0.002f,-0.55f,0.18f); _cameraPivot.Rotation=new Vector3(_pitch,_yaw,0); }
        if (input is InputEventMouseButton button && button.Pressed)
        {
            if (Input.MouseMode==Input.MouseModeEnum.Visible) Input.MouseMode=Input.MouseModeEnum.Captured;
            if (button.ButtonIndex==MouseButton.Left) StartAttack();
            if (button.ButtonIndex==MouseButton.Right) StartDodge();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt=(float)delta;
        _attackCooldown=Mathf.Max(0,_attackCooldown-dt); _dodgeTimer=Mathf.Max(0,_dodgeTimer-dt); _invulnerableTimer=Mathf.Max(0,_invulnerableTimer-dt); _comboTimer=Mathf.Max(0,_comboTimer-dt);
        if (_comboTimer<=0) _comboStep=0;
        Vector2 input=Vector2.Zero;
        if (Input.IsKeyPressed(Key.A)) input.X-=1; if (Input.IsKeyPressed(Key.D)) input.X+=1;
        if (Input.IsKeyPressed(Key.W)) input.Y-=1; if (Input.IsKeyPressed(Key.S)) input.Y+=1;
        input=input.Normalized();
        Vector3 forward = -_cameraPivot.GlobalBasis.Z;
        forward.Y = 0f;
        forward = forward.Normalized();
        Vector3 right = _cameraPivot.GlobalBasis.X;
        right.Y = 0f;
        right = right.Normalized();
        Vector3 direction = (right * input.X + forward * -input.Y).Normalized();
        float speed=Input.IsKeyPressed(Key.Shift)?RunSpeed:WalkSpeed;
        Vector3 velocity=Velocity, target=direction*speed*(IsOnFloor()?1f:0.72f);
        velocity.X=Mathf.MoveToward(velocity.X,target.X,Acceleration*dt); velocity.Z=Mathf.MoveToward(velocity.Z,target.Z,Acceleration*dt);
        if (_dodgeTimer>0) { Vector3 dodge=direction.LengthSquared()>0.01f?direction:forward; velocity.X=dodge.X*12.5f; velocity.Z=dodge.Z*12.5f; }
        if (IsOnFloor()) velocity.Y=Input.IsKeyPressed(Key.Space)?7.2f:-0.2f; else velocity.Y-=Gravity*dt;
        Velocity=velocity; MoveAndSlide();
        bool moving=direction.LengthSquared()>0.01f;
        if (moving && _dodgeTimer<=0) { float angle=Mathf.Atan2(-direction.X,-direction.Z); _visual.Rotation=new Vector3(0,Mathf.LerpAngle(_visual.Rotation.Y,angle,dt*11f),0); }
        Animate(dt,moving,Input.IsKeyPressed(Key.Shift));
    }

    public void RestoreHealth(int health) => _health = Mathf.Clamp(health, 1, _maxHealth);

    public void RestoreProgress(int level, int experience)
    {
        _level = Mathf.Max(1, level);
        _experience = Mathf.Max(0, experience);
        _maxHealth = 100 + (_level - 1) * 15;
        _health = Mathf.Min(_health, _maxHealth);
    }

    public void AwardExperience(int amount)
    {
        _experience += Mathf.Max(0, amount);
        while (_experience >= ExperienceForNextLevel)
        {
            _experience -= ExperienceForNextLevel;
            _level++;
            _maxHealth += 15;
            _health = _maxHealth;
        }
    }

    public void ReceiveHit(int damage)
    {
        if (_invulnerableTimer > 0f) return;
        _health=Mathf.Max(0,_health-damage);
        if (_health==0)
        {
            _health = _maxHealth;
            var world = GetTree().Root.FindChild("Main", true, false);
            if (world is Main main) GlobalPosition = main.PlayerSpawnPosition;
            else GlobalPosition = new Vector3(0, 2.2f, 4);
            Velocity = Vector3.Zero;
            _visual.Rotation = Vector3.Zero;
        }
    }

    private void StartAttack()
    {
        if (_attackCooldown>0) return;
        _comboStep=_comboTimer>0?(_comboStep%3)+1:1; _comboTimer=0.82f; _attackCooldown=0.42f; _attacking=true; _attackTime=0;
        GetTree().CreateTimer(0.20).Timeout+=()=>_attacking=false;
        GetTree().CreateTimer(0.12).Timeout+=DealDamage;
    }
    private void DealDamage()
    {
        foreach (var node in GetTree().GetNodesInGroup("enemies"))
            if (node is Enemy enemy && GlobalPosition.DistanceTo(enemy.GlobalPosition)<2.6f) enemy.TakeDamage(_comboStep==3?40:25);
        foreach (var node in GetTree().GetNodesInGroup("breakables"))
            if (node is LootCrate crate && GlobalPosition.DistanceTo(crate.GlobalPosition)<2.8f) crate.Hit();
    }
    private void StartDodge() { if (_dodgeTimer>0)return; _dodgeTimer=0.30f; _invulnerableTimer=0.72f; _attackCooldown=Mathf.Max(_attackCooldown,0.2f); }

    private void Animate(float dt,bool moving,bool running)
    {
        if (_modelAnimationPlayer != null)
        {
            PlayModelAnimation(!moving ? "Idle" : running ? "Run" : "Walk");
            _visual.Position = new Vector3(0, IsOnFloor() ? Mathf.Abs(Mathf.Sin(_walkPhase * 2f)) * 0.018f : 0f, 0);
            if (_attacking)
            {
                _attackTime += dt;
                if (_slashEffect != null)
                {
                    _slashEffect.Visible = _attackTime < 0.20f;
                    _slashEffect.Rotation = new Vector3(Mathf.Pi/2, (_comboStep-2)*0.35f, Mathf.Sin(_attackTime*18f)*0.22f);
                }
            }
            else if (_slashEffect != null) _slashEffect.Visible = false;
            return;
        }
        float intensity=moving&&IsOnFloor()?1f:0f;
        _walkPhase+=dt*(running?14f:9f);
        float stride=Mathf.Sin(_walkPhase)*0.55f*intensity;
        _leftLeg.Rotation=new Vector3(Mathf.Lerp(_leftLeg.Rotation.X,stride,dt*12),0,0);
        _rightLeg.Rotation=new Vector3(Mathf.Lerp(_rightLeg.Rotation.X,-stride,dt*12),0,0);
        float armSwing=-stride*0.68f;
        _leftArm.Rotation=new Vector3(Mathf.Lerp(_leftArm.Rotation.X,armSwing,dt*11),0,0);
        if (!_attacking) _rightArm.Rotation=new Vector3(Mathf.Lerp(_rightArm.Rotation.X,-armSwing,dt*11),0,0);
        float bob=IsOnFloor()?Mathf.Abs(Mathf.Sin(_walkPhase*2))*0.035f*intensity:0;
        _visual.Position=new Vector3(0,bob,0);
        _torso.Rotation=new Vector3(0,0,Mathf.Sin(_walkPhase)*0.025f*intensity);
        if (_attacking)
        {
            _attackTime+=dt;
            float sign=_comboStep==2?-1f:1f;
            float swing=Mathf.Sin(Mathf.Clamp(_attackTime/0.2f,0,1)*Mathf.Pi)*sign;
            _rightArm.Rotation=new Vector3(-1.45f*swing,0,0);
            _torso.Rotation=new Vector3(0,0,-0.22f*swing);
            _weapon.Visible=_attackTime>0.045f;
        }
        else _weapon.Visible=false;
    }

    private void BuildSlashEffect()
    {
        var slashMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.24f,0.92f,1f,0.82f),
            EmissionEnabled = true,
            Emission = new Color(0.08f,0.66f,1f),
            EmissionEnergyMultiplier = 1.6f,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled
        };
        _slashEffect = new MeshInstance3D
        {
            Name = "DestelloAnimeDeAtaque",
            Mesh = new TorusMesh { InnerRadius=0.42f,OuterRadius=0.54f,Rings=8,RingSegments=28 },
            Position = new Vector3(0,1.15f,-0.60f),
            Scale = new Vector3(1.05f,0.36f,0.52f),
            MaterialOverride = slashMaterial,
            Visible = false
        };
        _visual.AddChild(_slashEffect);
    }

    private void BuildCharacter()
    {
        if (TryBuildImportedCharacter()) return;
        var skin=Mat(new Color(0.58f,0.36f,0.25f),0.68f);
        var jacket=Mat(new Color(0.08f,0.22f,0.29f),0.76f);
        var cloth=Mat(new Color(0.15f,0.34f,0.39f),0.82f);
        var pants=Mat(new Color(0.075f,0.095f,0.12f),0.86f);
        var leather=Mat(new Color(0.20f,0.12f,0.075f),0.84f);
        var metal=Mat(new Color(0.28f,0.38f,0.43f),0.35f,0.62f);
        var glow=Mat(new Color(0.13f,0.76f,0.92f),0.26f,0.14f); glow.EmissionEnabled=true; glow.Emission=new Color(0.07f,0.55f,0.8f);
        var hair=Mat(new Color(0.09f,0.055f,0.04f),0.92f);
        var skinLight=Mat(new Color(0.67f,0.45f,0.33f),0.76f);
        var skinShade=Mat(new Color(0.40f,0.23f,0.17f),0.84f);
        var trim=Mat(new Color(0.035f,0.095f,0.13f),0.72f);
        var eyeWhite=Mat(new Color(0.84f,0.78f,0.67f),0.32f);
        var iris=Mat(new Color(0.22f,0.43f,0.40f),0.28f);
        var pupil=Mat(new Color(0.018f,0.022f,0.024f),0.2f);

        // Tailored layered outfit; separate joints let the silhouette animate instead of squashing as one piece.
        _torso=new Node3D { Position=new Vector3(0,1.12f,0) }; _visual.AddChild(_torso);
        Part(_torso,new CapsuleMesh { Radius=0.30f,Height=0.88f,RadialSegments=28,Rings=12 },Vector3.Zero,jacket);
        Part(_torso,new CapsuleMesh { Radius=0.24f,Height=0.54f,RadialSegments=24,Rings=10 },new Vector3(0,0.02f,-0.045f),cloth);
        Part(_torso,new BoxMesh { Size=new Vector3(0.065f,0.48f,0.035f) },new Vector3(0,0,-0.27f),metal);
        Part(_torso,new BoxMesh { Size=new Vector3(0.48f,0.10f,0.34f) },new Vector3(0,-0.38f,0),leather);
        Part(_torso,new BoxMesh { Size=new Vector3(0.10f,0.12f,0.04f) },new Vector3(0,-0.38f,-0.19f),metal);
        Part(_torso,new BoxMesh { Size=new Vector3(0.31f,0.33f,0.19f) },new Vector3(0.34f,-0.02f,0.28f),leather); // compact field pack
        Part(_torso,new BoxMesh { Size=new Vector3(0.35f,0.045f,0.03f) },new Vector3(0.34f,-0.02f,0.17f),metal);
        // Practical field-worn details add readable material breaks and a more tailored silhouette.
        Part(_torso,new BoxMesh { Size=new Vector3(0.12f,0.70f,0.075f) },new Vector3(-0.12f,0.005f,-0.277f),trim,new Vector3(0,0,-0.04f));
        Part(_torso,new BoxMesh { Size=new Vector3(0.12f,0.70f,0.075f) },new Vector3(0.12f,0.005f,-0.277f),trim,new Vector3(0,0,0.04f));
        Part(_torso,new BoxMesh { Size=new Vector3(0.018f,0.46f,0.02f) },new Vector3(0,0.02f,-0.319f),metal);
        Part(_torso,new BoxMesh { Size=new Vector3(0.22f,0.13f,0.025f) },new Vector3(-0.18f,-0.22f,-0.282f),leather);
        Part(_torso,new BoxMesh { Size=new Vector3(0.25f,0.045f,0.035f) },new Vector3(0,-0.39f,-0.19f),metal);
        Part(_torso,new BoxMesh { Size=new Vector3(0.09f,0.085f,0.025f) },new Vector3(0,-0.39f,-0.215f),glow);
        Part(_torso,new TorusMesh { InnerRadius=0.26f,OuterRadius=0.32f,Rings=10,RingSegments=24 },new Vector3(0,0.40f,0),cloth, new Vector3(Mathf.Pi/2,0,0));

        var hips=new Node3D { Position=new Vector3(0,0.77f,0) }; _visual.AddChild(hips);
        Part(hips,new BoxMesh { Size=new Vector3(0.46f,0.24f,0.3f) },Vector3.Zero,pants);
        _leftLeg=BuildLimb("PiernaIzquierda",hips,new Vector3(-0.15f,-0.08f,0),0.12f,0.78f,pants,leather);
        _rightLeg=BuildLimb("PiernaDerecha",hips,new Vector3(0.15f,-0.08f,0),0.12f,0.78f,pants,leather);
        _leftArm=BuildArm(new Vector3(-0.34f,1.43f,0),jacket,skin,leather,metal);
        _rightArm=BuildArm(new Vector3(0.34f,1.43f,0),jacket,skin,leather,metal);

        var head=new Node3D { Position=new Vector3(0,1.78f,0) }; _visual.AddChild(head);
        Part(head,new SphereMesh { Radius=0.235f,Height=0.54f,RadialSegments=28,Rings=18 },Vector3.Zero,skin,new Vector3(0.12f,0,0));
        Part(head,new CapsuleMesh { Radius=0.125f,Height=0.22f,RadialSegments=22,Rings=10 },new Vector3(0,-0.30f,0.025f),skinShade);
        // Hair cap and swept fringe frame the face; face planes, eyes, nose and ears make it readable at game distance.
        Part(head,new SphereMesh { Radius=0.237f,Height=0.25f,RadialSegments=30,Rings=14 },new Vector3(0,0.18f,0.035f),hair);
        Part(head,new SphereMesh { Radius=0.205f,Height=0.12f,RadialSegments=28,Rings=12 },new Vector3(0,0.105f,-0.155f),hair,new Vector3(-0.10f,0,0));
        Part(head,new SphereMesh { Radius=0.09f,Height=0.25f,RadialSegments=18,Rings=10 },new Vector3(0,0.09f,-0.196f),hair,new Vector3(0,0,0.18f));
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*0.083f;
            Part(head,new SphereMesh { Radius=0.048f,Height=0.052f,RadialSegments=18,Rings=10 },new Vector3(x,0.018f,-0.204f),skinShade,new Vector3(0,0,side*0.10f));
            Part(head,new SphereMesh { Radius=0.034f,Height=0.045f,RadialSegments=18,Rings=10 },new Vector3(x,0.018f,-0.224f),eyeWhite);
            Part(head,new SphereMesh { Radius=0.019f,Height=0.032f,RadialSegments=16,Rings=8 },new Vector3(x,-0.002f,-0.243f),iris);
            Part(head,new SphereMesh { Radius=0.010f,Height=0.021f,RadialSegments=12,Rings=8 },new Vector3(x,-0.002f,-0.257f),pupil);
            Part(head,new CapsuleMesh { Radius=0.025f,Height=0.095f,RadialSegments=14,Rings=8 },new Vector3(x,0.078f,-0.208f),hair,new Vector3(0,0,-side*0.18f));
            Part(head,new SphereMesh { Radius=0.043f,Height=0.075f,RadialSegments=16,Rings=10 },new Vector3(side*0.231f,-0.005f,0),skin);
            Part(head,new SphereMesh { Radius=0.020f,Height=0.035f,RadialSegments=12,Rings=8 },new Vector3(side*0.249f,-0.005f,-0.008f),skinLight);
        }
        Part(head,new CapsuleMesh { Radius=0.034f,Height=0.14f,RadialSegments=16,Rings=8 },new Vector3(0,-0.015f,-0.226f),skinLight,new Vector3(Mathf.Pi/2,0,0));
        Part(head,new SphereMesh { Radius=0.027f,Height=0.034f,RadialSegments=14,Rings=8 },new Vector3(0,-0.065f,-0.244f),skinShade);
        Part(head,new CapsuleMesh { Radius=0.012f,Height=0.115f,RadialSegments=12,Rings=6 },new Vector3(0,-0.105f,-0.205f),skinShade,new Vector3(Mathf.Pi/2,0,0));
        Part(head,new SphereMesh { Radius=0.04f,Height=0.075f,RadialSegments=12,Rings=8 },new Vector3(-0.235f,0,0),skin);
        Part(head,new SphereMesh { Radius=0.04f,Height=0.075f,RadialSegments=12,Rings=8 },new Vector3(0.235f,0,0),skin);
        Part(head,new BoxMesh { Size=new Vector3(0.50f,0.055f,0.29f) },new Vector3(0,0.20f,0.02f),leather);
        Part(head,new BoxMesh { Size=new Vector3(0.08f,0.025f,0.29f) },new Vector3(0,0.24f,0.01f),glow);
        Part(head,new BoxMesh { Size=new Vector3(0.42f,0.035f,0.035f) },new Vector3(0,0.145f,-0.20f),trim,new Vector3(0,0,0.02f));
        var sheath=new MeshInstance3D { Mesh=new BoxMesh { Size=new Vector3(0.11f,0.56f,0.1f) }, Position=new Vector3(-0.30f,0.91f,0.22f), Rotation=new Vector3(0,0,-0.32f), MaterialOverride=metal };
        _visual.AddChild(sheath);
    }

    private bool TryBuildImportedCharacter()
    {
        const string path = "res://Assets/Models/Characters/casual-man.glb";
        if (!ResourceLoader.Exists(path)) return false;
        var scene = GD.Load<PackedScene>(path);
        if (scene == null) return false;
        var imported = scene.Instantiate();
        if (imported is not Node3D model) { imported.QueueFree(); return false; }
        model.Name = "ExploradorModeloRiggeado";
        model.Rotation = new Vector3(0f, Mathf.Pi, 0f);
        _visual.AddChild(model);
        AnimeStyle.Apply(model,new Color(0.035f,0.025f,0.08f));
        _modelAnimationPlayer = CreatureModels.FindAnimationPlayer(model);
        PlayModelAnimation("Idle");
        return true;
    }

    private void PlayModelAnimation(string preferred)
    {
        if (_modelAnimationPlayer == null) return;
        foreach (string clip in _modelAnimationPlayer.GetAnimationList())
        {
            if (!string.Equals(clip, preferred, StringComparison.OrdinalIgnoreCase)) continue;
            if (_currentModelAnimation != clip)
            {
                _modelAnimationPlayer.Play(clip);
                _currentModelAnimation = clip;
            }
            return;
        }
    }

    private Node3D BuildLimb(string name,Node3D parent,Vector3 position,float radius,float length,Material fabric,Material boot)
{
        var joint=new Node3D { Name=name,Position=position }; parent.AddChild(joint);
        Part(joint,new CapsuleMesh { Radius=radius,Height=length,RadialSegments=20,Rings=10 },new Vector3(0,-length*0.42f,0),fabric);
        Part(joint,new BoxMesh { Size=new Vector3(0.26f,0.14f,0.38f) },new Vector3(0,-length-0.04f,-0.055f),boot);
        Part(joint,new BoxMesh { Size=new Vector3(0.27f,0.035f,0.40f) },new Vector3(0,-length-0.112f,-0.055f),Mat(new Color(0.035f,0.04f,0.045f),0.9f));
        return joint;
    }
    private Node3D BuildArm(Vector3 position,Material jacket,Material skin,Material leather,Material metal)
    {
        var joint=new Node3D { Position=position }; _visual.AddChild(joint);
        Part(joint,new SphereMesh { Radius=0.19f,Height=0.31f,RadialSegments=20,Rings=12 },Vector3.Zero,jacket);
        Part(joint,new CapsuleMesh { Radius=0.12f,Height=0.63f,RadialSegments=18,Rings=10 },new Vector3(0,-0.32f,0),jacket,new Vector3(0,0,position.X<0?0.12f:-0.12f));
        Part(joint,new TorusMesh { InnerRadius=0.11f,OuterRadius=0.14f,Rings=8,RingSegments=18 },new Vector3(0,-0.55f,0),metal,new Vector3(Mathf.Pi/2,0,0));
        Part(joint,new SphereMesh { Radius=0.115f,Height=0.19f,RadialSegments=18,Rings=10 },new Vector3(0,-0.65f,0),skin);
        Part(joint,new BoxMesh { Size=new Vector3(0.19f,0.16f,0.18f) },new Vector3(0,-0.68f,-0.015f),leather);
        // Individual finger forms follow the hand joint during the walk and combat animations.
        for (int finger = 0; finger < 4; finger++)
        {
            float fx = (finger - 1.5f) * 0.043f;
            Part(joint,new CapsuleMesh { Radius=0.022f,Height=0.14f,RadialSegments=12,Rings=8 },new Vector3(fx,-0.79f,-0.055f),skin,new Vector3(0.12f,0,0));
        }
        Part(joint,new CapsuleMesh { Radius=0.025f,Height=0.12f,RadialSegments=12,Rings=8 },new Vector3(position.X < 0 ? -0.11f : 0.11f,-0.71f,-0.02f),skin,new Vector3(0,0,position.X < 0 ? -0.7f : 0.7f));
        if (position.X>0)
        {
            _weapon=new Node3D { Position=new Vector3(0,-0.73f,-0.02f) }; joint.AddChild(_weapon);
            var blade=Mat(new Color(0.16f,0.82f,0.94f),0.2f,0.18f); blade.EmissionEnabled=true; blade.Emission=new Color(0.07f,0.56f,0.8f);
            _weapon.AddChild(new MeshInstance3D { Mesh=new BoxMesh { Size=new Vector3(0.085f,0.72f,0.045f) },Position=new Vector3(0,-0.42f,-0.04f),MaterialOverride=blade });
            _weapon.AddChild(new MeshInstance3D { Mesh=new BoxMesh { Size=new Vector3(0.26f,0.08f,0.1f) },Position=new Vector3(0,-0.09f,-0.02f),MaterialOverride=metal });
            _weapon.Visible=false;
        }
        return joint;
    }
    private static void Part(Node3D parent,Mesh mesh,Vector3 position,Material material,Vector3? rotation=null)
    {
        var part=new MeshInstance3D { Mesh=mesh,Position=position,MaterialOverride=material };
        if(rotation.HasValue)part.Rotation=rotation.Value; parent.AddChild(part);
    }
    private static StandardMaterial3D Mat(Color color,float roughness,float metallic=0.02f)
    {
        var material = new StandardMaterial3D { AlbedoColor=color,Roughness=roughness,Metallic=metallic,ClearcoatEnabled=true,Clearcoat=0.10f };
        CreatureModels.ApplySurfaceDetail(material);
        return material;
    }
}
