using System;
using System.Collections.Generic;
using Godot;

namespace Nexus.GodotGame;

public partial class Main : Node3D
{
    private sealed record Dimension(string Name, string Chapter, string Story, Color Sky, Color Ground, Color Light, Color Accent, string Landmark);
    private static readonly string[] ZombieModels = { "zombie-walker", "zombie-woman", "zombie-runner", "zombie-crawler", "zombie-worker", "zombie-nurse", "zombie-soldier", "zombie-office-worker", "zombie-rotten", "zombie-bloated", "zombie-prisoner" };
    private static readonly string[] DinosaurModels = { "tyrannosaurus-rex", "triceratops", "stegosaurus", "brachiosaurus", "ankylosaurus", "parasaurolophus", "velociraptor", "styracosaurus", "iguanodon", "diplodocus", "edmontosaurus", "corythosaurus", "pachycephalosaurus", "kentrosaurus", "edmontonia", "amargasaurus", "therizinosaurus", "protoceratops", "psittacosaurus", "spinosaurus", "allosaurus", "carnotaurus", "giganotosaurus", "utahraptor", "dilophosaurus", "baryonyx", "ceratosaurus", "deinonychus", "albertosaurus", "microraptor", "compsognathus", "pteranodon" };
    private static readonly string[] DragonModels = { "fire-dragon", "ice-dragon", "wyvern", "eastern-dragon", "saddled-drake", "sleeping-dragon", "shadow-dragon", "three-headed-hydra", "forest-dragon", "sea-dragon", "bone-dragon", "dragon-hatchling" };
    private int _selectedZombie;
    private int _selectedDinosaur = 6;
    private int _selectedDragon;

    private static readonly Dimension[] Dimensions =
    {
        new("CIUDAD NEXUS", "I · La primera cicatriz", "Explora el distrito, rompe las cajas de suministro y derrota al Caballero del Umbral.", new(0.28f,0.43f,0.56f), new(0.18f,0.20f,0.22f), new(1f,0.82f,0.66f), new(0.28f,0.78f,0.92f), "DISTRITO NEXUS"),
        new("ZONA ZOMBI", "II · La señal rota", "La señal de emergencia atrae infectados. Cruza el distrito y encuentra quién sigue transmitiendo.", new(0.25f,0.32f,0.31f), new(0.19f,0.20f,0.16f), new(0.78f,0.78f,0.61f), new(0.56f,0.72f,0.32f), "DISTRITO EN RUINAS"),
        new("CONGELACIÓN", "III · El invierno que escucha", "El hielo repite voces del pasado. Sigue el eco hasta la torre del norte.", new(0.43f,0.64f,0.74f), new(0.42f,0.58f,0.64f), new(0.72f,0.86f,1f), new(0.46f,0.88f,1f), "GLACIAR DE VIDRIO"),
        new("EL UMBRAL", "IV · Señal fantasma", "Una ciudad tecnológica transmite desde una dimensión que ya no existe.", new(0.12f,0.19f,0.32f), new(0.19f,0.22f,0.28f), new(0.55f,0.76f,1f), new(0.22f,0.83f,1f), "DISTRITO LUMEN"),
        new("ERA JURÁSICA", "V · Gigantes bajo la lluvia", "Los dinosaurios huyen de una tormenta extraña. Descubre qué altera su territorio.", new(0.33f,0.47f,0.37f), new(0.23f,0.26f,0.17f), new(0.82f,0.92f,0.68f), new(0.82f,0.62f,0.23f), "VALLE DE LOS TITANES"),
        new("REINO DRACÓNICO", "VI · Ceniza en el cielo", "Una cría de dragón protege el último nido. Gánate su confianza antes de cruzar.", new(0.24f,0.28f,0.43f), new(0.20f,0.17f,0.20f), new(0.73f,0.78f,1f), new(0.35f,0.78f,1f), "NIDO DE LAS BRUMAS")
    };

    private Label _status = null!;
    private Label _story = null!;
    private Label _catalog = null!;
    private string _playerName = "Explorador";
    private int _launchDimension;
    private readonly List<string> _tamedCreatures = new();
    private readonly HashSet<string> _brokenCrates = new();
    private Vector3 _savedPlayerPosition;
    private int _savedDimension;
    private int _savedPlayerHealth = 100;
    private int _savedEnemyHealth = 100;
    private int _savedPlayerLevel = 1;
    private int _savedPlayerExperience;
    private bool _hasSavedPosition;
    private StandardMaterial3D _groundMaterial = null!;
    private StaticBody3D _terrainBody = null!;
    private StaticBody3D _cityFloor = null!;
    private int _credits;
    private int _cratesDestroyed;
    private FastNoiseLite _terrainNoise = null!;
    private Node3D _grass = null!;
    private StandardMaterial3D _grassMaterial = null!;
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
        LoadGame();
        BuildEnvironment();
        _player = new Player { Name = _playerName };
        AddChild(_player);
        _player.AddToGroup("player");
        _player.GlobalPosition = PlayerSpawnPosition;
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
        if (input is InputEventKey saveKey && saveKey.Pressed && !saveKey.Echo && saveKey.Keycode == Key.S && saveKey.CtrlPressed)
        {
            SaveGame(true);
            return;
        }
        if (input is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (key.Keycode >= Key.Key1 && key.Keycode <= Key.Key6)
            SetDimension((int)key.Keycode - (int)Key.Key1);
        else if (key.Keycode == Key.C)
        {
            _catalog.Visible = !_catalog.Visible;
            RefreshHud();
        }
        else if ((key.Keycode == Key.Pageup || key.Keycode == Key.Pagedown) && (_dimension == 1 || _dimension == 4 || _dimension == 5))
        {
            CycleCreature(key.Keycode == Key.Pagedown ? 1 : -1);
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
                    string species = CreatureDisplayName();
                    if (!_tamedCreatures.Contains(species)) _tamedCreatures.Add(species);
                    _enemy.MarkTamed();
                    _chapterComplete = true;
        RefreshHud();
                    SaveGame(false);
        _story.Text = message;
            }
            else if (_player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) < 4.5f)
            {
                _chapterComplete = true;
                RefreshHud();
            }
            else _story.Text = "Acércate al objetivo para interactuar.";
        }
    }

    public void OnCrateDestroyed(string crateId, int reward)
    {
        _brokenCrates.Add(crateId);
        _credits += reward;
        _cratesDestroyed++;
        _player.AwardExperience(15);
        RefreshHud();
        _story.Text = $"CAJA ROTA · +{reward} créditos · +15 XP.";
        SaveGame(false);
    }

    public void OnBossDefeated()
    {
        _player.AwardExperience(250);
        Notify("CABALLERO DEL UMBRAL DERROTADO · +250 XP. Primera dimensión asegurada.");
    }

    public void SaveProgress() => SaveGame(false);

    public void Notify(string message)
    {
        _chapterComplete = true;
        _story.Text = message;
        RefreshHud();
        SaveGame(false);
    }

    private void LoadGame()
    {
        var file = new ConfigFile();
        if (file.Load("user://nexus-save.cfg") != Error.Ok) return;
        _savedDimension = Mathf.Clamp(file.GetValue("state","dimension",0).AsInt32(),0,5);
        _playerName = file.GetValue("state","player_name",_playerName).AsString();
        _launchDimension = _savedDimension;
        _credits = Math.Max(0,file.GetValue("state","credits",0).AsInt32());
        _cratesDestroyed = Math.Max(0,file.GetValue("state","crates_destroyed",0).AsInt32());
        _savedPlayerHealth = Math.Max(1,file.GetValue("state","player_health",100).AsInt32());
        _savedEnemyHealth = Math.Max(0,file.GetValue("state","enemy_health",100).AsInt32());
        _savedPlayerLevel = Math.Max(1,file.GetValue("state","player_level",1).AsInt32());
        _savedPlayerExperience = Math.Max(0,file.GetValue("state","player_experience",0).AsInt32());
        if (file.HasSectionKey("state","player_position"))
        {
            _savedPlayerPosition = file.GetValue("state","player_position",Vector3.Zero).AsVector3();
            _hasSavedPosition = true;
        }
        foreach (string id in file.GetValue("state","broken_crates","").AsString().Split('|',StringSplitOptions.RemoveEmptyEntries)) _brokenCrates.Add(id);
        foreach (string name in file.GetValue("state","tamed","").AsString().Split('|',StringSplitOptions.RemoveEmptyEntries)) _tamedCreatures.Add(name);
    }

    private void SaveGame(bool showMessage)
    {
        if (_player == null || !GodotObject.IsInstanceValid(_player) || _enemy == null || !GodotObject.IsInstanceValid(_enemy)) return;
        var file = new ConfigFile();
        file.SetValue("state","dimension",_dimension);
        file.SetValue("state","player_name",_playerName);
        file.SetValue("state","player_position",_player.GlobalPosition);
        file.SetValue("state","player_health",_player.Health);
        file.SetValue("state","player_level",_player.Level);
        file.SetValue("state","player_experience",_player.Experience);
        file.SetValue("state","enemy_health",_enemy.Health);
        file.SetValue("state","credits",_credits);
        file.SetValue("state","crates_destroyed",_cratesDestroyed);
        file.SetValue("state","broken_crates",string.Join("|",_brokenCrates));
        file.SetValue("state","tamed",string.Join("|",_tamedCreatures));
        _savedDimension = _dimension;
        _savedPlayerPosition = _player.GlobalPosition;
        _savedPlayerHealth = _player.Health;
        _savedEnemyHealth = _enemy.Health;
        _savedPlayerLevel = _player.Level;
        _savedPlayerExperience = _player.Experience;
        _hasSavedPosition = true;
        Error error = file.Save("user://nexus-save.cfg");
        if (showMessage && _story != null) _story.Text = error == Error.Ok ? "PARTIDA GUARDADA · Dimensión, posición y nivel registrados." : "No se pudo guardar la partida.";
    }

    public override void _ExitTree() => SaveGame(false);

    private void SetDimension(int index)
    {
        _dimension = Mathf.Clamp(index, 0, Dimensions.Length - 1);
        _chapterComplete = false;
        var d = Dimensions[_dimension];
        _environment.BackgroundColor = d.Sky;
        _groundMaterial.AlbedoColor = d.Ground;
        bool cityMode = _dimension == 0;
        _grass.Visible = _dimension == 4;
        _terrainBody.CollisionLayer = cityMode ? 0u : 1u;
        _terrainBody.CollisionMask = cityMode ? 0u : 1u;
        _terrainBody.Visible = !cityMode;
        _cityFloor.GetChild<CollisionShape3D>(0).Disabled = !cityMode;
        _cityFloor.CollisionLayer = cityMode ? 1u : 0u;
        _cityFloor.CollisionMask = cityMode ? 1u : 0u;
        _grassMaterial.AlbedoColor = _dimension == 4 ? new Color(0.42f,0.46f,0.20f) : new Color(0.28f,0.48f,0.19f);
        _sun.LightColor = d.Light;
        foreach (Node child in _landmarks.GetChildren()) child.QueueFree();
        BuildLandmark(d);
        _player.GlobalPosition = PlayerSpawnPosition;
        _player.Velocity = Vector3.Zero;
        _enemy.ResetForDimension(EnemySpawnPosition, d.Accent, _dimension, SelectedCreaturePath());
        if (_hasSavedPosition && _savedDimension == _dimension)
        {
            _player.GlobalPosition = _savedPlayerPosition;
            _player.RestoreProgress(_savedPlayerLevel,_savedPlayerExperience);
            _player.RestoreHealth(_savedPlayerHealth);
            _enemy.RestoreHealth(_savedEnemyHealth);
            _chapterComplete = _savedEnemyHealth <= 0;
        }
        RefreshHud();
        SaveGame(false);
    }

    public void RefreshHud()
    {
        var d = Dimensions[_dimension];
        string objective = _dimension == 0 ? $"   ¤ {_credits} créditos · cajas {_cratesDestroyed}/4 · JEFE {_enemy.Health}/{_enemy.MaxHealth} HP" : "";
        _status.Text = $"NEXUS  /  {_dimension + 1}/6  {d.Name}     ♥ {_player.Health}/{_player.MaxHealth} · NIV {_player.Level} · XP {_player.Experience}/{_player.ExperienceForNextLevel}    {d.Chapter}{objective}\nExplorador: {_playerName} · WASD mover · Shift correr · Espacio saltar · Ratón mirar · clic atacar · clic der. esquivar · E interactuar/domesticar · Ctrl+S guardar · C catálogo · 1–6 dimensiones";
        _story.Text = _chapterComplete ? $"CAPÍTULO COMPLETADO · {d.Story}" : d.Story;
        _catalog.Text = BuildCatalogText();
    }

    private string BuildCatalogText()
    {
        string worldEntry = _dimension switch
        {
            1 => $"Zona zombi · activo: {ZombieModels[_selectedZombie]}. Catálogo: {string.Join(", ", ZombieModels)}.",
            4 => $"Era Jurásica · {_selectedDinosaur + 1}/{DinosaurModels.Length}: {DinosaurModels[_selectedDinosaur]}. Especies: {string.Join(", ", DinosaurModels)}.",
            5 => $"Reino dracónico · {_selectedDragon + 1}/{DragonModels.Length}: {DragonModels[_selectedDragon]}. Catálogo original: {string.Join(", ", DragonModels)}.",
            _ => "Catálogo de especies disponible en los mundos jurásico y zombi."
        };
        string companions = _tamedCreatures.Count == 0 ? "Ninguna criatura domesticada" : string.Join(", ", _tamedCreatures);
        return $"REGISTRO DE CRIATURAS · Usa RePág/AvPág para cambiar el modelo\n{worldEntry}\nCompañeros: {companions}\nAcércate, reduce la salud del objetivo y pulsa E para domesticar.";
    }

    private Vector3 EnemySpawnPosition => _dimension == 0 ? new Vector3(0,0.22f,-9f) : new Vector3(0,GroundHeightAt(0,-5)+0.12f,-5f);

    private string SelectedCreaturePath()
    {
        if (_dimension == 0) return "res://Assets/Models/Bosses/plate-armour-knight.glb";
        if (_dimension == 1) return $"res://Assets/Models/Zombies/{ZombieModels[_selectedZombie]}.glb";
        if (_dimension == 4) return $"res://Assets/Models/Dinosaurs/{DinosaurModels[_selectedDinosaur]}.glb";
        if (_dimension == 5) return $"res://Assets/Models/Dragons/{DragonModels[_selectedDragon]}.glb";
        return string.Empty;
    }

    private void CycleCreature(int delta)
    {
        if (_dimension == 1)
            _selectedZombie = (_selectedZombie + delta + ZombieModels.Length) % ZombieModels.Length;
        else if (_dimension == 4)
            _selectedDinosaur = (_selectedDinosaur + delta + DinosaurModels.Length) % DinosaurModels.Length;
        else if (_dimension == 5)
            _selectedDragon = (_selectedDragon + delta + DragonModels.Length) % DragonModels.Length;
        var d = Dimensions[_dimension];
        _enemy.ResetForDimension(EnemySpawnPosition, d.Accent, _dimension, SelectedCreaturePath());
        RefreshHud();
    }

    private string CreatureDisplayName()
    {
        string slug = _dimension == 4 ? DinosaurModels[_selectedDinosaur] : DragonModels[_selectedDragon];
        return slug.Replace("-", " ").ToUpperInvariant();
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
        _terrainNoise = new FastNoiseLite { Seed = 48127, Frequency = 0.035f, FractalOctaves = 4, FractalGain = 0.48f, FractalLacunarity = 2.0f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth };
        _environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(0.3f,0.49f,0.6f), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(0.66f,0.76f,0.84f), AmbientLightEnergy = 0.72f, TonemapMode = Godot.Environment.ToneMapper.Filmic, GlowEnabled = true, GlowIntensity = 0.16f, SsaoEnabled = true, SsrEnabled = false };
        AddChild(new WorldEnvironment { Environment = _environment });
        _sun = new DirectionalLight3D { RotationDegrees = new Vector3(-48,-32,0), LightColor = new Color(1f,0.82f,0.62f), LightEnergy = 1.3f, ShadowEnabled = true, DirectionalShadowMaxDistance = 80 };
        AddChild(_sun);

        const int cells = 96;
        const float size = 110f;
        float step = size / cells;
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        for (int z = 0; z < cells; z++)
        for (int x = 0; x < cells; x++)
        {
            float x0 = -size * 0.5f + x * step, x1 = x0 + step;
            float z0 = -size * 0.5f + z * step, z1 = z0 + step;
            Vector3 a = new(x0, GroundHeightAt(x0,z0), z0), b = new(x0, GroundHeightAt(x0,z1), z1);
            Vector3 c = new(x1, GroundHeightAt(x1,z1), z1), d = new(x1, GroundHeightAt(x1,z0), z0);
            float tone = 0.88f + 0.10f * (_terrainNoise.GetNoise2D((x0+x1)*0.15f,(z0+z1)*0.15f) * 0.5f + 0.5f);
            AddTerrainVertex(surface, a, new Vector2(x0/6f,z0/6f), tone);
            AddTerrainVertex(surface, b, new Vector2(x0/6f,z1/6f), tone);
            AddTerrainVertex(surface, c, new Vector2(x1/6f,z1/6f), tone);
            AddTerrainVertex(surface, a, new Vector2(x0/6f,z0/6f), tone);
            AddTerrainVertex(surface, c, new Vector2(x1/6f,z1/6f), tone);
            AddTerrainVertex(surface, d, new Vector2(x1/6f,z0/6f), tone);
        }
        surface.Index();
        surface.GenerateNormals();
        var terrainMesh = surface.Commit();
        _groundMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.16f,0.23f,0.15f), Roughness = 0.96f, VertexColorUseAsAlbedo = true };
        terrainMesh.SurfaceSetMaterial(0, _groundMaterial);
        var ground = new StaticBody3D { Name = "TerrenoConRelieve", CollisionLayer = 1, CollisionMask = 1 };
        _terrainBody = ground;
        AddChild(ground);
        ground.AddChild(new MeshInstance3D { Name = "MallaDelTerreno", Mesh = terrainMesh });
        ground.AddChild(new CollisionShape3D { Shape = terrainMesh.CreateTrimeshShape() });

        // A solid base remains below the raised terrain so a collision-mesh issue cannot leave the player falling through the world.
        var safetyFloor = new MeshInstance3D { Name = "PisoBaseVisible", Mesh = new PlaneMesh { Size = new Vector2(size,size) } };
        safetyFloor.MaterialOverride = _groundMaterial;
        ground.AddChild(safetyFloor);
        ground.AddChild(new CollisionShape3D
        {
            Name = "ColisionPisoBase",
            Shape = new BoxShape3D { Size = new Vector3(size,0.5f,size) },
            Position = new Vector3(0,-0.25f,0)
        });
        BuildGrass(cells);
        _cityFloor = new StaticBody3D { Name = "ColisionSueloCiudad", CollisionLayer = 0, CollisionMask = 0 };
        _cityFloor.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(58f,0.4f,98f) } });
        AddChild(_cityFloor);
    }

public Vector3 PlayerSpawnPosition => _dimension == 0 ? new Vector3(0,0.22f,8f) : new Vector3(0,GroundHeightAt(0,4)+0.08f,4);

    private float GroundHeightAt(float x, float z)
    {
        return 1.8f + _terrainNoise.GetNoise2D(x,z) * 1.15f + _terrainNoise.GetNoise2D(x*2.7f+17f,z*2.7f-9f) * 0.22f;
    }

    private static void AddTerrainVertex(SurfaceTool surface, Vector3 position, Vector2 uv, float tone)
    {
        surface.SetUV(uv);
        surface.SetColor(new Color(tone, tone, tone, 1f));
        surface.AddVertex(position);
    }

    private void BuildGrass(int clumps)
    {
        _grass = new Node3D { Name = "HierbaInstanciada" };
        AddChild(_grass);
        _grassMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.28f,0.48f,0.19f), Roughness = 1f, CullMode = BaseMaterial3D.CullModeEnum.Disabled } ;
        var blade = new PlaneMesh { Size = new Vector2(0.11f,0.42f), Material = _grassMaterial } ;
        const int count = 1100;
        var first = MakeGrassMultiMesh(blade, count);
        var crossed = MakeGrassMultiMesh(blade, count);
        var random = new Random(71831);
        for (int i = 0; i < count; i++)
        {
            float x = (float)(random.NextDouble()*92.0-46.0), z = (float)(random.NextDouble()*92.0-46.0);
            if (x*x + (z-4f)*(z-4f) < 100f) { i--; continue; }
            float height = (float)(0.72 + random.NextDouble()*0.8);
            float angle = (float)(random.NextDouble()*Mathf.Tau);
            var pos = new Vector3(x, GroundHeightAt(x,z) + height*0.5f, z);
            var basis = new Basis(Vector3.Up, angle).Scaled(new Vector3(1f,height,1f));
            var basisCrossed = new Basis(Vector3.Up, angle + Mathf.Pi*0.5f).Scaled(new Vector3(1f,height,1f));
            first.SetInstanceTransform(i,new Transform3D(basis,pos));
            crossed.SetInstanceTransform(i,new Transform3D(basisCrossed,pos));
        }
        var grassA = new MultiMeshInstance3D { Name = "HierbaA", Multimesh = first };
        var grassB = new MultiMeshInstance3D { Name = "HierbaB", Multimesh = crossed };
        _grass.AddChild(grassA); _grass.AddChild(grassB);
    }

    private static MultiMesh MakeGrassMultiMesh(Mesh blade, int count)
    {
        return new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = blade, InstanceCount = count, VisibleInstanceCount = count };
    }
    private void BuildLandmark(Dimension d)
    {
        var accent = new StandardMaterial3D { AlbedoColor = d.Accent, Metallic = 0.18f, Roughness = 0.3f, EmissionEnabled = true, Emission = d.Accent * 0.28f };
        if (_dimension == 0 && BuildCityScene(d)) return;
        var rock = new StandardMaterial3D { AlbedoColor = new Color(d.Ground.R*1.45f,d.Ground.G*1.45f,d.Ground.B*1.45f), Roughness = 0.9f };
        // Each world gets a distinct silhouette around a shared playable clearing.
        for (int i = 0; i < 12; i++)
        {
            float angle = Mathf.Tau * i / 12f;
            float x = Mathf.Cos(angle)*14, z = Mathf.Sin(angle)*14;
            var pos = new Vector3(x, GroundHeightAt(x,z), z);
            if (_dimension == 0 || _dimension == 4) AddTree(pos, i, d.Accent);
            else if (_dimension == 2 || _dimension == 5) AddCrystal(pos, accent, i);
            else AddTechSpire(pos, accent, i);
        }
        for (int i=0;i<7;i++)
        {
            float angle = Mathf.Tau * i / 7f;
            var boulder = new MeshInstance3D { Mesh = new SphereMesh { Radius = 1, Height = 1.7f, RadialSegments = 24, Rings = 12 }, Position = new Vector3(Mathf.Cos(angle)*7,GroundHeightAt(Mathf.Cos(angle)*7,Mathf.Sin(angle)*7)+0.6f,Mathf.Sin(angle)*7), Scale = new Vector3(1.35f,0.8f,1.1f), MaterialOverride = rock };
            _landmarks.AddChild(boulder);
        }
        AddPortal(new Vector3(0,GroundHeightAt(0,-13),-13), accent);
        var title = new Label3D { Text = d.Landmark, Position = new Vector3(0,GroundHeightAt(0,-11)+4.8f,-11), FontSize = 38, PixelSize = 0.008f, Modulate = d.Accent, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled };
        _landmarks.AddChild(title);
    }

    private bool BuildCityScene(Dimension d)
    {
        const string cityPath = "res://Assets/Models/Worlds/san-francisco-hill-district.glb";
        if (!ResourceLoader.Exists(cityPath)) return false;
        var packed = GD.Load<PackedScene>(cityPath);
        if (packed == null) return false;
        var city = packed.Instantiate<Node3D>();
        city.Name = "DistritoUrbanoConTexturas";
        city.Scale = Vector3.One * 0.20f;
        city.Position = new Vector3(0,0.20f,0);
        _landmarks.AddChild(city);
        var crateSpawns = new[]
        {
            ("supplies-01", new Vector3(-4f,0.22f,-4f)), ("supplies-02", new Vector3(4f,0.22f,-4f)),
            ("supplies-03", new Vector3(-4f,0.22f,-13f)), ("supplies-04", new Vector3(4f,0.22f,-13f))
        };
        foreach (var spawn in crateSpawns)
        {
            var crate = new LootCrate { SaveId=spawn.Item1, Position=spawn.Item2 };
            if (_brokenCrates.Contains(crate.SaveId)) crate.RestoreBroken();
            _landmarks.AddChild(crate);
        }

        AddPortal(new Vector3(0,0.20f,-19f), new StandardMaterial3D { AlbedoColor=d.Accent,EmissionEnabled=true,Emission=d.Accent*0.7f,Metallic=0.25f });
        _landmarks.AddChild(new Label3D { Text="DISTRITO NEXUS · CABALLERO DEL UMBRAL",Position=new Vector3(0,8f,-18f),FontSize=28,PixelSize=0.009f,Modulate=d.Accent,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled });
        return true;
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
