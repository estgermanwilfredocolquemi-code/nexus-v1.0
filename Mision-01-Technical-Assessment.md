# MISIÓN 01 — Technical Assessment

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

