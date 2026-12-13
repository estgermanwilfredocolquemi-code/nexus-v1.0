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
- Cámara en tercera persona que sigue la dirección del explorador, terreno 3D con texturas, clima por bioma y personajes con ropa texturizada y animación de pasos.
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

- **Mantén WASD** o las **flechas**: caminar continuamente; **Shift**: correr. El movimiento diagonal conserva una velocidad uniforme.
- En combate, mantén WASD/flechas para moverte libremente por la arena y combinar desplazamientos con acciones **1–6**.
- **E**: hablar, abrir cofres, entrar a mazmorras y usar portales.
- **I**: inventario; **M**: diario de misiones; **Esc**: pausa.
- En combate: **1** ataque (encadena hasta 3 golpes), **2** habilidad especial, **3** defensa, **4** objeto, **5** esquiva direccional y **6** captura de fauna.
- El golpe crítico depende del héroe. Las habilidades consumen energía; defenderse reduce el daño y recarga energía. Los enemigos cargan ataques pesados que se pueden bloquear o esquivar; los combos aumentan el daño del segundo y tercer golpe.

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

El esquema debe ejecutarse manualmente en la base NEXUS y la aplicación necesita la variable NEXUS_SQL_CONNECTION. El proyecto es complementario y no reemplaza al proyecto original del semestre, que no se proporcionó.

### Guardar y continuar en NEXUS

El código contiene dos flujos distintos de guardado:

- **Expediciones SQL (modo clásico):** la opción SQL del menú abre ShowSavedGames; el listado usa ListAsync y el botón CONTINUAR llama LoadAsync. La carga deserializa SnapshotJson y StartGame restaura el estado mediante Program.RestaurarPartida. Guardar llama CapturarPartida y SaveAsync, que crea o actualiza por explorador y nombre de partida, guarda el snapshot y sincroniza inventario, objetivos y eventos dentro de una transacción.
- **Continuar / aventura (modo gráfico):** usa el sistema de archivos local de AdventureGameControl, no las tablas SQL. Sus guardados están en JSON en la carpeta local de datos de NEXUS.

La revisión estática confirma que las rutas de guardado y continuación SQL están conectadas en el código. La ejecución real depende de que SQL Server esté iniciado, exista permiso para crear la base NEXUS durante la inicialización y la cadena de conexión apunte a la instancia correcta. No se pudo confirmar desde este entorno que la instancia local abra, guarde y recupere una partida de extremo a extremo.

### Operaciones identificadas

**Implementadas en NEXUS:** crear/verificar la base y el esquema; guardar y actualizar una partida SQL; listar, cargar y eliminar expediciones SQL; persistir el snapshot y las filas relacionales con una transacción. El esquema se copia a la salida de Windows Forms durante la compilación.

**Pendientes o parciales:** actualizar y borrar perfiles; leer InventoryItem y GameEvent directamente desde sus tablas; ejecutar una prueba de ida y vuelta con una instancia SQL Server; implementar CRUD para el ejemplo complementario.

### Mejoras pendientes de base de datos

1. Añadir migraciones versionadas; ahora InitializeAsync vuelve a ejecutar el archivo de esquema completo, que depende de comprobaciones idempotentes.
2. Elegir una fuente de verdad para el estado de la partida: el snapshot JSON y las tablas hijas se escriben juntos, pero la carga lee el JSON, no reconstruye el estado desde las tablas normalizadas.
3. Usar RowVersion para detectar dos guardados concurrentes; la columna existe en Expedition, pero el código no la comprueba al actualizar.
4. Definir el ciclo de vida de perfiles: actualizar datos de un perfil existente y permitir su eliminación o documentar formalmente su conservación.
5. Agregar una prueba de integración que inicialice SQL Server, guarde una partida, la liste, la continúe y compare energía, realidad, misión, inventario y eventos.
6. Completar lectura, actualización y borrado en ProyectoSemestreNEXUS; definir también una clave o nombre único para que guardar de nuevo pueda actualizar una partida existente.

---

## MISIÓN 03 — Infrastructure Request

### Criterio de dimensionamiento

Esta es una solicitud preliminar para un laboratorio de bootcamp con carga baja y grupos pequeños. NEXUS y el proyecto complementario son aplicaciones Windows Forms de escritorio; el servidor propuesto centraliza SQL Server. La interfaz gráfica y el render OpenGL se instalan y ejecutan en los equipos Windows de los usuarios, no dentro de la VM de base de datos.

NEXUS no fija una versión principal del motor SQL en el repositorio: su cadena predeterminada apunta a la instancia local SQLEXPRESS. El proyecto complementario tampoco fija una versión del servidor. Se propone SQL Server 2025 Express como versión inicial común; Microsoft lo admite en Windows Server 2022 y 2025. Su límite publicado de tamaño relacional es 50 GB por base, suficiente para la práctica propuesta. Si el bootcamp ya estandarizó otra versión soportada, debe prevalecer esa versión. [Compatibilidad y requisitos de SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server-2025?view=sql-server-ver17) · [Ediciones y límites](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025?view=fabric-sqldb)

### Solicitud A — NEXUS

| Pregunta | Solicitud preliminar |
| --- | --- |
| 1. Componentes en el servidor | SQL Server Database Engine, una base NEXUS, el esquema de [WindowsForms/database/002-schema.sql](WindowsForms/database/002-schema.sql), copias de seguridad y telemetría básica del servicio. La aplicación NEXUS Windows Forms/OpenGL se instala en los equipos de los jugadores. El flujo de Expediciones SQL guarda snapshots; las partidas del modo gráfico actual se guardan localmente como JSON. |
| 2. Sistema operativo y software | VM en Proxmox VE con Windows Server 2022 Standard x64 y SQL Server 2025 Express. SQL Server 2025 soporta Windows Server 2022. En clientes: Windows 11 o Windows 10 LTSC/Enterprise compatibles con .NET 10, .NET 10 Desktop Runtime y el paquete Microsoft.Data.SqlClient incluido por el proyecto. [Requisitos de SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server-2025?view=sql-server-ver17) · [Sistemas operativos compatibles con .NET 10](https://learn.microsoft.com/en-us/dotnet/core/install/windows) |
| 3. Recursos | 2 vCPU, 4 GB RAM y 80 GB SSD para la VM. Reserva inicial de 20 GB dentro del almacenamiento para copias de seguridad locales; mover respaldos periódicos fuera de la VM. |
| 4. Motor y versión | El código actual utiliza SQL Server y una instancia llamada SQLEXPRESS por defecto, pero no registra la versión mayor instalada. Propuesta para el bootcamp: SQL Server 2025 Express. La base tendría un tamaño máximo publicado de 50 GB en Express. |
| 5. Conexión | Clientes Windows Forms por la red interna del laboratorio o VPN al nombre/IP privado de la VM, vía TCP 1433. Configurar NEXUS_SQL_CONNECTION_STRING con la instancia central. Autorizar solo la subred de estudiantes; usar autenticación de Windows del dominio si existe o una cuenta SQL exclusiva con permisos mínimos. No exponer el puerto SQL a Internet. |
| 6. Justificación | Las partidas contienen perfiles, progreso, inventario, eventos y snapshot JSON, pero el volumen de un grupo de práctica es pequeño. 2 vCPU/4 GB superan los mínimos de instalación de Express y dejan capacidad para Windows Server y copias. 80 GB cubren el sistema operativo, motor, datos y registros iniciales; se debe revisar el crecimiento real después del piloto. |

### Solicitud B — Proyecto semestral complementario

| Pregunta | Solicitud preliminar |
| --- | --- |
| 1. Componentes en el servidor | SQL Server Database Engine y una base separada, por ejemplo NEXUS_Semestre, con la tabla ExpeditionSave definida en [ProyectoSemestreNEXUS/schema.sql](ProyectoSemestreNEXUS/schema.sql). La aplicación Windows Forms se ejecuta en los equipos clientes. |
| 2. Sistema operativo y software | VM en Proxmox VE con Windows Server 2022 Standard x64 y SQL Server 2025 Express, compartiendo versión con NEXUS. En clientes: Windows 11 o Windows 10 LTSC/Enterprise compatibles con .NET 10 y .NET 10 Desktop Runtime; el proyecto referencia Microsoft.Data.SqlClient. |
| 3. Recursos | 2 vCPU, 4 GB RAM y 60 GB SSD para una VM de base de datos aislada. Si se consolida con NEXUS en una única VM SQL, solicitar 4 vCPU, 8 GB RAM y 120 GB SSD totales, con bases separadas y respaldos independientes. |
| 4. Motor y versión | El proyecto usa SQL Server y Microsoft.Data.SqlClient 6.1.3; no especifica la versión del motor. Propuesta: SQL Server 2025 Express, igual que NEXUS. |
| 5. Conexión | Aplicación cliente por LAN/VPN al servidor SQL central, TCP 1433, con NEXUS_SQL_CONNECTION apuntando a NEXUS_Semestre. Mantener la misma regla de firewall y autenticación con privilegios mínimos. |
| 6. Justificación | El esquema de práctica tiene una tabla y guarda pocos campos por partida; el consumo esperado es menor que NEXUS. 2 vCPU/4 GB/60 GB ofrece aislamiento didáctico y margen para sistema operativo, motor y respaldos. Puede compartir la VM SQL de NEXUS si el bootcamp prefiere reducir recursos, manteniendo bases y permisos separados. |

### Componentes que no requieren alojarse en el servidor

Ninguno de los dos proyectos tiene una interfaz web ni un servidor de aplicación HTTP. No se solicita IIS, contenedores ni GPU para la VM de SQL. La compilación Windows Forms, controles gráficos y OpenGL se ejecutan en cada PC cliente. En los equipos debe instalarse .NET 10 Desktop Runtime; Windows Server y SQL Server van en el servidor virtualizado. [Instalación de .NET en Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)

### Condiciones y datos pendientes para aprobar la solicitud

- Confirmar concurrencia esperada, número de usuarios, tamaño y retención de respaldos; el dimensionamiento asume un piloto de baja carga.
- Confirmar licenciamiento de Windows Server y la política de Windows Authentication del bootcamp. La edición Express de SQL Server no resuelve el licenciamiento del sistema operativo invitado.
- Confirmar si se usarán dos VM aisladas o una VM SQL compartida. La opción compartida es suficiente para el piloto y conserva bases separadas.
- Probar conexión remota desde un cliente y el flujo de guardar/listar/continuar de NEXUS con SQL Server activo antes de producción.
- El repositorio no permite confirmar qué versión de SQL Server está instalada actualmente; SQL Server 2025 Express es una recomendación para la nueva VM, no una afirmación sobre el entorno actual.


### Catálogo de fauna y acompañantes

- En los mundos 5 (valle cretáceo) y 6 (reino de dragones), los encuentros de campo tienen variantes originales con apariencias y colores propios.
- Debilita a una criatura por debajo del 45% de salud y usa la acción **6 · CAPTURAR** (tecla 6). Cada partida recibe tres trampas de contención iniciales.
- Usa el botón **Fauna** para consultar el catálogo, elegir un dinosaurio o dragón capturado como acompañante, o dejarlo guardado.
- Las misiones secundarias de ambos mundos piden capturar tres criaturas de su especie; habla con el personaje de misión al regresar para reclamar la recompensa.
- El renderizador actual usa modelos geométricos originales con variantes de color. Los catálogos no incorporan modelos ni personajes de franquicias externas.

### Presentación 3D y combate

- Cámara más cercana y suave; el personaje tiene mayor presencia en pantalla.
- Suavizado de superficies, texturas procedurales de terreno y escamas, y sombras de contacto para personajes y criaturas.
- El combate muestra la dirección del golpe, el impacto y el rastro de la esquiva. La esquiva desplaza al jugador y abre una ventana breve para evitar daño; sus combos son de tres golpes.
- Estos cambios afinan el renderizador OpenGL integrado. El proyecto aún no incorpora modelos 3D escaneados, animación esquelética ni un motor AAA; no se afirma que alcance la fidelidad visual de GTA o God of War.
