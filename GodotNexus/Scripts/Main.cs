using Godot;

namespace Nexus.GodotGame;

public partial class Main : Node3D
{
    private Label _status = null!;

    public override void _Ready()
    {
        BuildEnvironment();
        var player = new Player { Name = "Explorer" };
        AddChild(player);
        player.AddToGroup("player");
        player.GlobalPosition = new Vector3(0, 1.2f, 4);

        var enemy = new Enemy { Name = "Sentinel" };
        AddChild(enemy);
        enemy.GlobalPosition = new Vector3(0, 1, -5);

        var canvas = new CanvasLayer();
        AddChild(canvas);
        var panel = new PanelContainer();
        panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);
        panel.Position = new Vector2(24, 20);
        panel.CustomMinimumSize = new Vector2(440, 96);
        canvas.AddChild(panel);
        _status = new Label();
        _status.AddThemeColorOverride("font_color", new Color(0.83f, 0.94f, 1f));
        _status.AddThemeFontSizeOverride("font_size", 17);
        _status.Text = "NEXUS  /  FRONTERA SALVAJE\nWASD mover · Shift correr · Espacio saltar · clic izq. atacar · clic der. esquivar · Esc liberar cursor";
        panel.AddChild(_status);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public void Notify(string message) => _status.Text = message;

    private void BuildEnvironment()
    {
        var world = new WorldEnvironment();
        var environment = new Environment
        {
            BackgroundMode = Environment.BGMode.Color,
            BackgroundColor = new Color(0.16f, 0.28f, 0.37f),
            AmbientLightSource = Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.66f, 0.76f, 0.84f),
            AmbientLightEnergy = 0.55f,
            TonemapMode = Environment.ToneMapper.Filmic,
            GlowEnabled = true,
            GlowIntensity = 0.18f,
            SsaoEnabled = true,
            SsrEnabled = false
        };
        world.Environment = environment;
        AddChild(world);

        var sun = new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-48, -32, 0),
            LightColor = new Color(1f, 0.82f, 0.62f),
            LightEnergy = 1.35f,
            ShadowEnabled = true,
            DirectionalShadowMaxDistance = 70
        };
        AddChild(sun);

        var ground = new StaticBody3D { Name = "Ground" };
        AddChild(ground);
        var groundMesh = new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(110, 110), SubdivideWidth = 80, SubdivideDepth = 80 }
        };
        var groundMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.18f, 0.25f, 0.18f),
            Roughness = 0.94f,
            Metallic = 0
        };
        groundMesh.MaterialOverride = groundMaterial;
        ground.AddChild(groundMesh);
        var collision = new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(110, 0.4f, 110) }, Position = new Vector3(0, -0.2f, 0) };
        ground.AddChild(collision);

        AddRock(new Vector3(-5, 0.7f, 1), new Vector3(2.6f, 1.4f, 1.8f));
        AddRock(new Vector3(5, 0.85f, -3), new Vector3(1.8f, 1.7f, 2));
        AddRock(new Vector3(-8, 0.9f, -8), new Vector3(3.3f, 1.8f, 2.4f));
        AddTree(new Vector3(8, 0, 7));
        AddTree(new Vector3(-10, 0, 4));
        AddTree(new Vector3(10, 0, -10));
        AddTree(new Vector3(-13, 0, -14));
        AddTree(new Vector3(3, 0, -14));
    }

    private void AddRock(Vector3 position, Vector3 scale)
    {
        var body = new StaticBody3D { Position = position };
        AddChild(body);
        var mesh = new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = 1, Height = 2, RadialSegments = 12, Rings = 6 },
            Scale = scale * 0.5f,
            Rotation = new Vector3(0.2f, 0.4f, 0.15f)
        };
        mesh.MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.25f, 0.29f, 0.3f), Roughness = 0.98f };
        body.AddChild(mesh);
        body.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = scale.Length() * 0.27f } });
    }

    private void AddTree(Vector3 position)
    {
        var tree = new Node3D { Position = position };
        AddChild(tree);
        var trunk = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 0.18f, BottomRadius = 0.3f, Height = 2.6f },
            Position = new Vector3(0, 1.3f, 0)
        };
        trunk.MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.24f, 0.15f, 0.09f), Roughness = 0.96f };
        tree.AddChild(trunk);
        var crown = new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = 1.4f, Height = 2.8f, RadialSegments = 18, Rings = 12 },
            Position = new Vector3(0, 3.2f, 0),
            Scale = new Vector3(1, 1.25f, 1)
        };
        crown.MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.15f, 0.31f, 0.2f), Roughness = 0.9f };
        tree.AddChild(crown);
    }
}
