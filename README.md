# NEXUS v1.0 — Aventura de ciencia ficción

NEXUS es una aventura de exploración para Windows escrita en C#. La ruta de inicio actual abre el prototipo 3D de **Godot con C#**. El repositorio conserva la edición clásica Windows Forms y el código de consola/SQL como rutas de legado.


## Juego 3D activo en Godot con C#

La solución incluye `GodotNexus/`, un prototipo 3D jugable con movimiento WASD continuo, cámara de tercera persona, carrera, salto, esquiva, combate, seis dimensiones con ambientes diferentes y una misión por capítulo. Al abrir `nexus v1.0.slnx` y presionar **F5**, el proyecto de inicio construye el código C# y abre esta versión en Godot. Requiere **Godot 4.8 edición .NET** y **.NET SDK 10**. Si Godot no se detecta automáticamente, define la variable `NEXUS_GODOT_EXE` con la ruta a `Godot_v4.8-stable_mono_win64.exe`. Consulta `GodotNexus/README.md` para controles y estado de los recursos.

El personaje y los ambientes siguen siendo un prototipo estilizado hecho con mallas generadas por código. Aún faltan modelos humanos detallados, texturas PBR, animaciones avanzadas, mapas grandes y los catálogos completos de criaturas. No se incluyen modelos ajenos ni assets sin licencia verificada.
## Abrir en Windows

- Al clonar el repositorio, abre `nexus v1.0.slnx` en Visual Studio y ejecuta el perfil **NEXUS Godot (C#)** con F5.
- Requiere **Godot 4.8 edición .NET** y **.NET SDK 10** para construir y jugar esta versión.
- Para iniciar el proyecto directamente, abre `GodotNexus/project.godot` en Godot y presiona F5.
- El proyecto clásico de consola y sus expediciones SQL se conservan en `Program.cs`; no son el modo de inicio del prototipo Godot.

## Mundo y campaña

- Seis realidades: Bosque Vivo, Zona Cero, Frontera Criogénica, Ciudad NEXUS, Valle Cretáceo y el Reino de los Dragones, que cierra la campaña.
- El mapa exterior se genera por coordenadas y continúa al explorar en cualquier dirección. Bosques, ruinas, agua, enemigos y suministros vuelven a aparecer en el mismo sitio al regresar.
- Vista en tercera persona, terreno tridimensional, árboles, arbustos, rocas, ruinas, portales, cofres y personajes con extremidades animadas.
- Un prólogo presenta la primera fractura, el misterio de IRIS y el conflicto con el Titán. Cada héroe tiene un origen y una ventaja jugable.
- Mara, Tarek, Niva, Kael y Yara ofrecen encargos en diálogos propios con objetivo, recompensa y opciones para aceptar o rechazar.
- Las mazmorras conectan cada capítulo. El Titán NEXUS requiere nivel 2 e IRIS; el Alfa del Cráter del mundo jurásico recomienda nivel 3.
- La Reserva Velada añade flora prehistórica, raptores y al jefe Tyran, con equipo y misión secundaria propios.
- El Reino de los Dragones añade islas volcánicas, corrientes de lava, dracos alados, una misión de nidos y el jefe original Varkuun. Al derrotarlo se forma un vínculo: Varkuun acompaña al explorador y potencia su habilidad especial.
- La escena 3D solicita cuadros cada 16 ms y limita la cantidad de terreno visible para mantener el movimiento fluido en equipos modestos.
- La banda sonora instrumental original se genera en estéreo y se guarda en `%LOCALAPPDATA%\NEXUS\Audio`; no usa voces ni audio de los videos de referencia. El botón **Música** permite silenciarla o reactivarla.
- Al ganar un combate aparece una pantalla de botín con la probabilidad de caída. Los enemigos normales empiezan en 51% en la primera realidad, la probabilidad sube con la región y el nivel, y queda limitada a 82%; los jefes entregan siempre su núcleo legendario.
- El botín normal tiene calidades común, poco común, rara, épica y legendaria. Las armas y protecciones de mayor calidad elevan el ataque o la defensa, y el equipo disponible cambia según la realidad.
- Los ataques enemigos ahora castigan el descuido: los golpes normales escalan con el mundo y los golpes pesados pueden dejarte al borde de la derrota. La señal de carga permite bloquear; caer te devuelve al campamento con media salud y una pérdida pequeña de créditos.
- El ejecutable de Windows requiere .NET 10 Desktop Runtime. Usa `NEXUS.exe` desde la carpeta publicada o ejecuta `Instalar-NEXUS.cmd` para copiar el juego a tu perfil y crear un acceso directo en el escritorio.

## Controles

- **WASD** o **flechas**: moverse.
- **E**: hablar, abrir cofres, entrar a mazmorras y usar portales.
- **I**: inventario; **M**: diario de misiones; **Esc**: pausa.
- En combate: **1** ataque normal, **2** habilidad especial, **3** defensa, **4** objeto y **5** intentar huir.
- El golpe crítico depende del héroe. Las habilidades consumen energía; defenderse reduce el daño y recarga energía. Los enemigos cargan ataques pesados que se pueden bloquear.

## Guardados y modo clásico

Las partidas gráficas se guardan como JSON en `%LOCALAPPDATA%\NEXUS\Partidas`; no necesitan SQL Server. `Program.cs` y el menú **NEXUS v1.0 clásico** conservan el juego original de consola y sus expediciones SQL Server.

---

## MISIÓN 01 — Technical Assessment

## Alcance

Revisé el repositorio público [NEXUS v1.0](https://github.com/estgermanwilfredocolquemi-code/nexus-v1.0), rama `main`. Como el proyecto original del semestre no estaba disponible en el espacio de trabajo, creé [ProyectoSemestreNEXUS](ProyectoSemestreNEXUS/README.md) como complemento de ejemplo. El informe identifica la fuente de cada fragmento: NEXUS o el proyecto nuevo. El código creado no se presenta como si perteneciera al repositorio original.

## 1. Lógica de programación: ciclo, decisión y selección

**Ubicación:** [Program.cs, Main(), líneas 75–94](https://github.com/estgermanwilfredocolquemi-code/nexus-v1.0/blob/main/Program.cs#L75-L94)

```csharp
while (conectado)
{
    MostrarInterfazPrincipal();

    string opcion = Console.ReadLine() ?? "";

    Console.Clear();

    switch (opcion)
    {
        case "1":
            Explorar();
            break;

        case "2":
            AnalizarIRIS();
            break;

        case "3":
            MostrarEstado();
            break;
    }
}
```

**Qué hace:** mientras la partida siga conectada, muestra el menú, lee la opción del jugador y ejecuta la acción correspondiente mediante `switch`.

**Por qué importa:** este ciclo mantiene activa la exploración y permite que el jugador elija qué hacer en cada turno. La condición `conectado` permite salir del ciclo cuando termina la sesión.

## 2. Arreglos y colecciones: inventario con lista genérica

**Ubicación:** [ProyectoSemestreNEXUS/Program.cs, clase Explorer, líneas 16–21](ProyectoSemestreNEXUS/Program.cs)

```csharp
internal sealed class Explorer
{
    public string Name { get; }
    public int Energy { get; private set; } = 100;
    public List<string> Inventory { get; } = ["Botiquín"];
}
```

**Qué hace:** mantiene una colección genérica `List<string>` con los objetos del explorador y la inicializa con un botiquín.

**Por qué importa:** la lista admite nuevos hallazgos durante la expedición sin crear una variable por objeto. NEXUS también contiene el arreglo `string[]` de realidades, en `Program.cs`.

## 3. Programación orientada a objetos: herencia y especialización

**Ubicación:** [ProyectoSemestreNEXUS/Program.cs, clase Explorer, líneas 16–34](ProyectoSemestreNEXUS/Program.cs)

```csharp
internal sealed class Explorer
{
    public string Name { get; }
    public int Energy { get; private set; } = 100;
    public List<string> Inventory { get; } = ["Botiquín"];

    public Explorer(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Explorador" : name.Trim();
    }

    public bool Explore()
    {
        if (Energy < 20)
            return false;

        Energy -= 20;
        Inventory.Add("Fragmento NEXUS");
        return true;
    }
}
```

**Qué hace:** la clase `Explorer` encapsula nombre, energía e inventario. Su constructor valida el nombre y el método `Explore` cambia el estado del objeto.

**Por qué importa:** el estado y las acciones del explorador quedan agrupados en un objeto del dominio del juego. En el NEXUS original también hay herencia entre `Personaje` y `Humano`, visible en `Program.cs`.

## 4. Windows Forms: formulario y eventos de teclado y botón

**Ubicación:** [ProyectoSemestreNEXUS/Program.cs, clase ExpeditionForm, líneas 65–99](ProyectoSemestreNEXUS/Program.cs)

```csharp
var exploreButton = new Button { Text = "Explorar", Dock = DockStyle.Top };
exploreButton.Click += (_, _) =>
{
    if (explorer.Explore())
        status.Text = $"Energía: {explorer.Energy} | Hallazgo: Fragmento NEXUS";
    else
        status.Text = "Energía insuficiente para explorar.";
};
```

**Qué hace:** el formulario crea un botón y enlaza el evento `Click` con la acción de explorar. Actualiza la etiqueta según el resultado del método del explorador.

**Por qué importa:** demuestra cómo Windows Forms conecta un control visual con la lógica del juego mediante un evento. El fragmento pertenece al proyecto complementario.

## 5. Integración de C# con SQL Server

**Ubicación:** [ProyectoSemestreNEXUS/Program.cs, ExpeditionRepository.SaveAsync(), líneas 38–62](ProyectoSemestreNEXUS/Program.cs)

```csharp
public async Task SaveAsync(Explorer explorer, CancellationToken cancellationToken = default)
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync(cancellationToken);

    const string sql = """
        INSERT INTO dbo.ExpeditionSave (ExplorerName, Energy, Inventory)
        VALUES (@name, @energy, @inventory);
        """;

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = explorer.Name;
    command.Parameters.Add("@energy", SqlDbType.Int).Value = explorer.Energy;
    command.Parameters.Add("@inventory", SqlDbType.NVarChar, 1000).Value =
        string.Join(", ", explorer.Inventory);
    await command.ExecuteNonQueryAsync(cancellationToken);
}
```

**Qué hace:** abre una conexión SQL Server, prepara un `INSERT` parametrizado y guarda nombre, energía e inventario del explorador.

**Por qué importa:** la partida puede almacenarse en una base de datos y los parámetros reducen errores al pasar valores a SQL. El proyecto incluye `schema.sql` con la tabla destino y requiere una cadena válida en la variable de entorno `NEXUS_SQL_CONNECTION`.

## Mejora pendiente / información faltante

El proyecto original del semestre no estaba disponible, por lo que creé un proyecto complementario ejecutable con los ejemplos de colección, POO, Windows Forms y SQL Server. Para sustituirlo por el proyecto auténtico del curso, se necesitará su carpeta o enlace. El informe distingue ese material nuevo del código existente en NEXUS.

---

## MISIÓN 02 — Database Assessment

### Alcance y método

Se revisaron el esquema y el código del repositorio: [esquema SQL](WindowsForms/database/002-schema.sql), [NexusPersistence.cs](WindowsForms/NexusPersistence.cs), [NexusForm.cs](WindowsForms/NexusForm.cs) y el proyecto complementario [ProyectoSemestreNEXUS](ProyectoSemestreNEXUS/README.md). La matriz refleja operaciones implementadas en el código. No se ejecutó una sesión contra SQL Server en este entorno; por eso no se afirma que la conexión o las consultas hayan sido probadas en una instancia activa.

### Tablas y CRUD en NEXUS

| Tabla | Create | Read | Update | Delete |
| --- | --- | --- | --- | --- |
| ExplorerProfile (exploradores) | Sí: se crea al guardar si el nombre no existe | Sí: búsqueda por nombre y unión al listar partidas | Pendiente: el perfil existente no actualiza género, edad, condición física ni personaje | N/A en la interfaz actual; no hay borrado de perfiles |
| Reality (realidades) | Sí: catálogo insertado/asegurado por código | Sí: se consulta al guardar y listar partidas | N/A: catálogo de referencia | N/A: catálogo de referencia |
| MissionDefinition (misiones) | Sí: se asegura al guardar | Sí: búsqueda por nombre | N/A: definiciones fijas en el juego | N/A: definiciones fijas en el juego |
| MissionObjective (objetivos definidos) | Sí: se insertan los objetivos que falten | Sí: se consulta para registrar progreso | N/A: catálogo de objetivos | N/A: catálogo de objetivos |
| Expedition (partidas SQL) | Sí: se crea si no existe el nombre para ese explorador | Sí: listado y carga del snapshot | Sí: SaveAsync actualiza la partida existente | Sí: DeleteAsync elimina la partida |
| ItemDefinition (catálogo de objetos) | Sí: se crea el objeto si falta | Sí: búsqueda por nombre y tipo al guardar | N/A: catálogo sin editor en la aplicación | N/A: se conserva como referencia |
| InventoryItem (inventario relacional) | Sí: se insertan los objetos al guardar | Parcial: la partida se restaura desde SnapshotJson; no se consulta directamente esta tabla para cargar el inventario | Sí, por reemplazo: se borran y se insertan otra vez las filas del inventario en la misma transacción | Sí: reemplazo al guardar y borrado en cascada al eliminar la partida |
| ExpeditionMission (misión de una partida) | Sí: se crea si falta | Sí: se consulta para asociar el progreso | Sí: se actualiza estado y experiencia | Sí: borrado en cascada desde Expedition |
| ObjectiveProgress (progreso por objetivo) | Sí: se insertan filas al guardar | Sí: se cuentan objetivos completados para el listado | Sí, por reemplazo: se vuelven a insertar los valores actuales al guardar | Sí: reemplazo al guardar y borrado en cascada |
| GameEvent (eventos de partida) | Sí: se insertan eventos al guardar | Parcial: los eventos se restauran desde SnapshotJson; no hay lectura directa de esta tabla | Sí, por reemplazo: se eliminan y se vuelven a insertar en la transacción | Sí: reemplazo al guardar y borrado en cascada |

El esquema declara diez tablas. Las tablas de catálogo (Reality, MissionDefinition, MissionObjective e ItemDefinition) no tienen edición o eliminación desde el juego; esas operaciones no son necesarias para el flujo actual. Las partidas y sus datos dependientes sí tienen ciclo de vida. SaveAsync reemplaza filas hijas dentro de una transacción y confirma todo junto; si ocurre un error, revierte los cambios.

### Matriz del proyecto semestral complementario

El proyecto de ejemplo tiene una sola tabla:

| Tabla | Create | Read | Update | Delete |
| --- | --- | --- | --- | --- |
| ExpeditionSave | Sí: schema.sql crea la tabla; SaveAsync inserta una fila | Pendiente: no hay consulta ni pantalla para listar/cargar partidas | Pendiente: cada guardado inserta una fila nueva, no actualiza una existente | Pendiente: no hay operación de borrado |

El esquema debe ejecutarse manualmente en la base NEXUS y la aplicación necesita la variable NEXUS_SQL_CONNECTION. El proyecto es complementario y no reemplaza al proyecto original del seme…5697 tokens truncated…82f,0.95f,1f)); _status.AddThemeFontSizeOverride("font_size", 16); stack.AddChild(_status);
        _story = new Label(); _story.AutowrapMode = TextServer.AutowrapMode.WordSmart; _story.CustomMinimumSize = new Vector2(540,48); _story.AddThemeColorOverride("font_color", new Color(0.88f,0.9f,0.94f)); _story.AddThemeFontSizeOverride("font_size", 14); stack.AddChild(_story);
        SetDimension(0);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (key.Keycode >= Key.Key1 && key.Keycode <= Key.Key6)
            SetDimension((int)key.Keycode - (int)Key.Key1);
        else if (key.Keycode == Key.Escape)
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        else if (key.Keycode == Key.E && _player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) < 4.5f)
        {
            _chapterComplete = true;
            RefreshHud();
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
        _enemy.ResetForDimension(new Vector3(0, 0.1f, -5), d.Accent);
        RefreshHud();
    }

    private void RefreshHud()
    {
        var d = Dimensions[_dimension];
        _status.Text = $"NEXUS  /  {_dimension + 1}/6  {d.Name}     ♥ 100    {d.Chapter}\nWASD mover · Shift correr · Espacio saltar · Ratón mirar · clic atacar · clic der. esquivar · E interactuar · 1–6 dimensiones";
        _story.Text = _chapterComplete ? $"CAPÍTULO COMPLETADO · {d.Story}" : d.Story;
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
            if (_dimension == 0 || _dimension == 3) AddTree(pos, i, d.Accent);
            else if (_dimension == 1 || _dimension == 2) AddCrystal(pos, accent, i);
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
        var leaves = new StandardMaterial3D { AlbedoColor = _dimension == 3 ? new Color(0.42f,0.48f,0.21f) : new Color(0.12f,0.32f,0.18f), Roughness=0.88f };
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
