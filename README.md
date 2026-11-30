# NEXUS v1.0 — Aventura de ciencia ficción

NEXUS es una aventura de exploración para Windows escrita en C#. La campaña gráfica ahora muestra el mundo en **3D en tiempo real** mediante OpenGL nativo de Windows. El juego también conserva el modo original de consola y sus expediciones SQL.

## Abrir en Windows

- Ejecuta `NEXUS.exe` desde el paquete publicado, o abre `nexus v1.0.slnx` en Visual Studio y elige `NEXUS Windows Forms`.
- Requiere **.NET 10 Desktop Runtime para Windows**. El render 3D usa `opengl32.dll` que incluye Windows; no hay que instalar un motor ni paquetes adicionales.
- Para iniciar desde terminal: `dotnet run --project "WindowsForms/NEXUS-WindowsForms.csproj"`.
- Para iniciar el modo clásico: `dotnet run --project "nexus 3.csproj"`.

## Mundo y campaña

- Cinco realidades: Bosque Vivo, Zona Cero, Frontera Criogénica, Ciudad NEXUS y el Valle Cretáceo.
- El mapa exterior se genera por coordenadas y continúa al explorar en cualquier dirección. Bosques, ruinas, agua, enemigos y suministros vuelven a aparecer en el mismo sitio al regresar.
- Vista en tercera persona, terreno tridimensional, árboles, arbustos, rocas, ruinas, portales, cofres y personajes con extremidades animadas.
- Un prólogo presenta la primera fractura, el misterio de IRIS y el conflicto con el Titán. Cada héroe tiene un origen y una ventaja jugable.
- Mara, Tarek, Niva, Kael y Yara ofrecen encargos en diálogos propios con objetivo, recompensa y opciones para aceptar o rechazar.
- Las mazmorras conectan cada capítulo. El Titán NEXUS requiere nivel 2 e IRIS; el Alfa del Cráter del mundo jurásico recomienda nivel 3.
- La Reserva Velada añade flora prehistórica, raptores y al jefe Tyran, con equipo y misión secundaria propios.
- La banda sonora instrumental original se genera en estéreo y se guarda en `%LOCALAPPDATA%\NEXUS\Audio`; no usa voces ni audio de los videos de referencia. El botón **Música** permite silenciarla o reactivarla.
- Al ganar un combate aparece una pantalla de botín con la probabilidad de caída. Los enemigos normales empiezan en 51% en la primera realidad, la probabilidad sube con la región y el nivel, y queda limitada a 82%; los jefes entregan siempre su núcleo legendario.
- El botín normal tiene calidades común, poco común, rara, épica y legendaria. Las armas y protecciones de mayor calidad elevan el ataque o la defensa, y el equipo disponible cambia según la realidad.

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
