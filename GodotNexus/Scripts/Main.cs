using System.Collections.Generic;
using Godot;

namespace Nexus.GodotGame;

public partial class Main : Node3D
{
    private sealed record Dimension(string Name, string Chapter, string Story, Color Sky, Color Ground, Color Light, Color Accent, string Landmark);
    private static readonly Dimension[] Dimensions =
    {
        new("TIERRA SALVAJE", "I · La primera cicatriz", "Las huellas gigantes rodean un portal recién abierto. Encuentra quién lo despertó.", new(0.30f,0.49f,0.60f), new(0.16f,0.23f,0.15f), new(1f,0.82f,0.62f), new(0.28f,0.78f,0.34f), "BOSQUE ANCESTRAL"),
        new("ZONA ZOMBI", "II · La señal rota", "La señal de emergencia atrae infectados. Cruza el distrito y encuentra quién sigue transmitiendo.", new(0.25f,0.32f,0.31f), new(0.19f,0.20f,0.16f), new(0.78f,0.78f,0.61f), new(0.56f,0.72f,0.32f), "DISTRITO EN RUINAS"),
        new("CONGELACIÓN", "III · El invierno que escucha", "El hielo repite voces del pasado. Sigue el eco hasta la torre del norte.", new(0.43f,0.64f,0.74f), new(0.42f,0.58f,0.64f), new(0.72f,0.86f,1f), new(0.46f,0.88f,1f), "GLACIAR DE VIDRIO"),
        new("CIUDAD NEXUS", "IV · Señal fantasma", "Una ciudad tecnológica transmite desde una dimensión que ya no existe.", new(0.12f,0.19f,0.32f), new(0.19f,0.22f,0.28f), new(0.55f,0.76f,1f), new(0.22f,0.83f,1f), "DISTRITO LUMEN"),
        new("ERA JURÁSICA", "V · Gigantes bajo la lluvia", "Los dinosaurios huyen de una tormenta extraña. Descubre qué altera su territorio.", new(0.33f,0.47f,0.37f), new(0.23f,0.26f,0.17f), new(0.82f,0.92f,0.68f), new(0.82f,0.62f,0.23f), "VALLE DE LOS TITANES"),
        new("REINO DRACÓNICO", "VI · Ceniza en el cielo", "Una cría de dragón protege el último nido. Gánate su confianza antes de cruzar.", new(0.24f,0.28f,0.43f), new(0.20f,0.17f,0.20f), new(0.73f,0.78f,1f), new(0.35f,0.78f,1f), "NIDO DE LAS BRUMAS")
    };

    private Label _status = null!;
    private Label _story = null!;
    private Label _catalog = null!;
    private string _playerName = "Explorador";
    private int _launchDimension;
    private readonly List<string> _tamedCreatures = new();
    private StandardMaterial3D _groundMaterial = null!;
    private Godot.Environment _environment = null!;
    private DirectionalLight3D _sun = null!;
    private Node3D _landmarks = null!;
    private Player _player = null!;
    private Enemy _enemy = null!;
    private int _dimension;
    private bool _chapterComplete;

    public override void _Ready()
    {
        ReadLaunchArguments();
        BuildEnvironment();
        _player = new Player { Name = _playerName };
        AddChild(_player);
        _player.AddToGroup("player");
        _player.GlobalPosition = new Vector3(0, 0.1f, 4);
        _enemy = new Enemy { Name = "Vigía" };
        AddChild(_enemy);
        _enemy.GlobalPosition = new Vector3(0, 0.1f, -5);

        _landmarks = new Node3D { Name = "PaisajeDelMundo" };
        AddChild(_landmarks);
        var canvas = new CanvasLayer(); AddChild(canvas);
        var card = new PanelContainer();
        card.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);
        card.Position = new Vector2(22, 18); card.CustomMinimumSize = new Vector2(700, 170);
        canvas.AddChild(card);
        var stack = new VBoxContainer(); card.AddChild(stack);
        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart }; _status.CustomMinimumSize = new Vector2(670, 58); _status.AddThemeColorOverride("font_color", new Color(0.82f,0.95f,1f)); _status.AddThemeFontSizeOverride("font_size", 14); stack.AddChild(_status);
        _story = new Label(); _story.AutowrapMode = TextServer.AutowrapMode.WordSmart; _story.CustomMinimumSize = new Vector2(540,48); _story.AddThemeColorOverride("font_color", new Color(0.88f,0.9f,0.94f)); _story.AddThemeFontSizeOverride("font_size", 14); stack.AddChild(_story);
        _catalog = new Label { Visible = false, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _catalog.CustomMinimumSize = new Vector2(540, 76);
        _catalog.AddThemeColorOverride("font_color", new Color(0.70f,0.91f,1f));
        _catalog.AddThemeFontSizeOverride("font_size", 13);
        stack.AddChild(_catalog);
        SetDimension(_launchDimension);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (key.Keycode >= Key.Key1 && key.Keycode <= Key.Key6)
            SetDimension((int)key.Keycode - (int)Key.Key1);
        else if (key.Keycode == Key.C)
        {
            _catalog.Visible = !_catalog.Visible;
            RefreshHud();
        }
        else if (key.Keycode == Key.Escape)
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        else if (key.Keycode == Key.E)
        {
            if (_dimension >= 4 && _enemy.Health > 0 && _player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) < 4.5f)
            {
                if (_enemy.Health > 35)
                    _story.Text = "La criatura está alerta. Debilítala antes de intentar ganarte su confianza.";
                else
                {
                    string species = _dimension == 4 ? "Raptor del Valle" : "Dragón de las Brumas";
                    if (!_tamedCreatures.Contains(species)) _tamedCreatures.Add(species);
                    _enemy.MarkTamed();
                    _chapterComplete = true;
                    RefreshHud();
                }
            }
            else if (_player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) < 4.5f)
            {
                _chapterComplete = true;
                RefreshHud();
            }
            else _story.Text = "Acércate al objetivo para interactuar.";
        }
    }

    public void Notify(string message)
    {
        _chapterComplete = true;
        _story.Text = message;
        RefreshHud();
    }

    private void SetDimension(int index)
    {
        _dimension = Mathf.Clamp(index, 0, Dimensions.Length - 1);
        _chapterComplete = false;
        var d = Dimensions[_dimension];
        _environment.BackgroundColor = d.Sky;
        _groundMaterial.AlbedoColor = d.Ground;
        _sun.LightColor = d.Light;
        foreach (Node child in _landmarks.GetChildren()) child.QueueFree();
        BuildLandmark(d);
        _player.GlobalPosition = new Vector3(0, 0.1f, 4);
        _player.Velocity = Vector3.Zero;
        _enemy.ResetForDimension(new Vector3(0, 0.1f, -5), d.Accent, _dimension);
        RefreshHud();
    }

    private void RefreshHud()
    {
        var d = Dimensions[_dimension];
        _status.Text = $"NEXUS  /  {_dimension + 1}/6  {d.Name}     ♥ 100    {d.Chapter}\nExplorador: {_playerName} · WASD mover · Shift correr · Espacio saltar · Ratón mirar · clic atacar · clic der. esquivar · E interactuar/domesticar · C catálogo · 1–6 dimensiones";
        _story.Text = _chapterComplete ? $"CAPÍTULO COMPLETADO · {d.Story}" : d.Story;
        _catalog.Text = BuildCatalogText();
    }

    private string BuildCatalogText()
    {
        string worldEntry = _dimension == 4 ? "Era Jurásica · Raptor del Valle (modelo de campaña)" :
            _dimension == 5 ? "Reino dracónico · Dragón de las Brumas (modelo de campaña)" :
            "Catálogo de criaturas disponible al entrar en Era Jurásica o Reino Dracónico.";
        string companions = _tamedCreatures.Count == 0 ? "Ninguna criatura domesticada" : string.Join(", ", _tamedCreatures);
        return $"REGISTRO DE CRIATURAS · {worldEntry}\nCompañeros: {companions}\nAcércate, reduce la salud del objetivo y pulsa E para domesticar.";
    }

    private void ReadLaunchArguments()
    {
        var args = OS.GetCmdlineUserArgs();
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] == "--name") _playerName = args[++i];
            else if (args[i] == "--world" && int.TryParse(args[++i], out int world)) _launchDimension = Mathf.Clamp(world, 0, 5);
            else if (args[i] == "--character") i++; // reserved for the character selection screen
        }
        if (string.IsNullOrWhiteSpace(_playerName)) _playerName = "Explorador";
    }
    private void BuildEnvironment()
    {
        _environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(0.3f,0.49f,0.6f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(0.66f,0.76f,0.84f), AmbientLightEnergy = 0.65f, TonemapMode = Godot.Environment.ToneMapper.Filmic, GlowEnabled = true, GlowIntensity = 0.2f, SsaoEnabled = true, SsrEnabled = false };
        AddChild(new WorldEnvironment { Environment = _environment });
        _sun = new DirectionalLight3D { RotationDegrees = new Vector3(-48,-32,0), LightColor = new Color(1f,0.82f,0.62f), LightEnergy = 1.25f, ShadowEnabled = true, DirectionalShadowMaxDistance = 70 };
        AddChild(_sun);
        var ground = new StaticBody3D { Name = "Ground" }; AddChild(ground);
        var mesh = new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(110,110), SubdivideWidth = 80, SubdivideDepth = 80 } };
        _groundMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.16f,0.23f,0.15f), Roughness = 0.94f };
        mesh.MaterialOverride = _groundMaterial; ground.AddChild(mesh);
        ground.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(110,0.4f,110) }, Position = new Vector3(0,-0.2f,0) });
    }

    private void BuildLandmark(Dimension d)
    {
        var accent = new StandardMaterial3D { AlbedoColor = d.Accent, Metallic = 0.18f, Roughness = 0.3f, EmissionEnabled = true, Emission = d.Accent * 0.28f };
        var rock = new StandardMaterial3D { AlbedoColor = new Color(d.Ground.R*1.45f,d.Ground.G*1.45f,d.Ground.B*1.45f), Roughness = 0.9f };
        // Each world gets a distinct silhouette around a shared playable clearing.
        for (int i = 0; i < 12; i++)
        {
            float angle = Mathf.Tau * i / 12f;
            var pos = new Vector3(Mathf.Cos(angle)*14, 0, Mathf.Sin(angle)*14);
            if (_dimension == 0 || _dimension == 4) AddTree(pos, i, d.Accent);
            else if (_dimension == 2 || _dimension == 5) AddCrystal(pos, accent, i);
            else AddTechSpire(pos, accent, i);
        }
        for (int i=0;i<7;i++)
        {
            float angle = Mathf.Tau * i / 7f;
            var boulder = new MeshInstance3D { Mesh = new SphereMesh { Radius = 1, Height = 1.7f, RadialSegments = 24, Rings = 12 }, Position = new Vector3(Mathf.Cos(angle)*7,0.6f,Mathf.Sin(angle)*7), Scale = new Vector3(1.35f,0.8f,1.1f), MaterialOverride = rock };
            _landmarks.AddChild(boulder);
        }
        AddPortal(new Vector3(0,0,-13), accent);
        var title = new Label3D { Text = d.Landmark, Position = new Vector3(0,4.8f,-11), FontSize = 38, PixelSize = 0.008f, Modulate = d.Accent, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled };
        _landmarks.AddChild(title);
    }

    private void AddTree(Vector3 pos, int seed, Color accent)
    {
        var tree = new Node3D { Position = pos, Rotation = new Vector3(0, seed*0.71f, 0), Scale = new Vector3(0.82f+(seed%4)*0.13f, 0.82f+(seed%3)*0.18f, 0.82f+(seed%4)*0.13f) };
        _landmarks.AddChild(tree);
        var bark = new StandardMaterial3D { AlbedoColor = new Color(0.24f,0.15f,0.09f), Roughness = 0.95f };
        tree.AddChild(new MeshInstance3D { Mesh = new CylinderMesh { TopRadius=0.16f,BottomRadius=0.28f,Height=2.8f }, Position=new Vector3(0,1.4f,0), MaterialOverride=bark });
        var leaves = new StandardMaterial3D { AlbedoColor = _dimension == 4 ? new Color(0.42f,0.48f,0.21f) : new Color(0.12f,0.32f,0.18f), Roughness=0.88f };
        tree.AddChild(new MeshInstance3D { Mesh = new SphereMesh { Radius=1.35f,Height=2.4f,RadialSegments=28,Rings=16 }, Position=new Vector3(0,3f,0), Scale=new Vector3(1,1.24f,1), MaterialOverride=leaves });
        tree.AddChild(new MeshInstance3D { Mesh = new SphereMesh { Radius=0.72f,Height=1.3f,RadialSegments=24,Rings=14 }, Position=new Vector3(0.72f,2.55f,0.18f), MaterialOverride=leaves });
    }
    private void AddCrystal(Vector3 pos, Material material, int seed)
    {
        var crystal = new MeshInstance3D { Mesh = new PrismMesh { Size = new Vector3(1.1f+(seed%3)*0.3f,2.8f+(seed%4)*0.5f,1.0f) }, Position=pos+new Vector3(0,1.3f,0), Rotation=new Vector3(0,seed*0.8f,0), MaterialOverride=material };
        _landmarks.AddChild(crystal);
    }
    private void AddTechSpire(Vector3 pos, Material material, int seed)
    {
        var node = new Node3D { Position=pos, Rotation=new Vector3(0,seed*0.45f,0) }; _landmarks.AddChild(node);
        node.AddChild(new MeshInstance3D { Mesh=new BoxMesh { Size=new Vector3(0.9f,4.2f+(seed%3),0.9f) }, Position=new Vector3(0,2f,0), MaterialOverride=new StandardMaterial3D { AlbedoColor=new Color(0.12f,0.17f,0.24f),Metallic=0.7f,Roughness=0.24f } });
        node.AddChild(new MeshInstance3D { Mesh=new BoxMesh { Size=new Vector3(1.5f,0.14f,1.5f) }, Position=new Vector3(0,3.8f,0), MaterialOverride=material });
    }
    private void AddPortal(Vector3 pos, Material material)
    {
        var portal = new Node3D { Position=pos }; _landmarks.AddChild(portal);
        var archMesh = new TorusMesh { InnerRadius=1.05f,OuterRadius=1.25f,Rings=16,RingSegments=36 };
        portal.AddChild(new MeshInstance3D { Mesh=archMesh, Position=new Vector3(0,2.35f,0), Rotation=new Vector3(Mathf.Pi/2,0,0), Scale=new Vector3(1,1.8f,0.5f), MaterialOverride=material });
        var accentColor = ((StandardMaterial3D)material).AlbedoColor;
        portal.AddChild(new MeshInstance3D { Mesh=new PlaneMesh { Size=new Vector2(2.1f,3.8f) }, Position=new Vector3(0,2.1f,0.12f), Rotation=new Vector3(Mathf.Pi/2,0,0), MaterialOverride=new StandardMaterial3D { AlbedoColor=new Color(0.1f,0.4f,0.7f,0.42f),Transparency=BaseMaterial3D.TransparencyEnum.Alpha,EmissionEnabled=true,Emission=accentColor } });
    }
}
