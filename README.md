# NEXUS v1.0 â€” Aventura de ciencia ficciÃ³n

NEXUS es una aventura de exploraciÃ³n para Windows escrita en C#. La ruta de inicio actual abre el prototipo 3D de **Godot con C#**. El repositorio conserva la ediciÃ³n clÃ¡sica Windows Forms y el cÃ³digo de consola/SQL como rutas de legado.


## Juego 3D activo en Godot con C#

La soluciÃ³n incluye `GodotNexus/`, un prototipo 3D jugable con movimiento WASD continuo, cÃ¡mara de tercera persona, carrera, salto, esquiva, combate, seis dimensiones con ambientes diferentes y una misiÃ³n por capÃ­tulo. Al abrir `nexus v1.0.slnx` y presionar **F5**, el proyecto de inicio construye el cÃ³digo C# y abre esta versiÃ³n en Godot. Requiere **Godot 4.8 ediciÃ³n .NET** y **.NET SDK 10**. Si Godot no se detecta automÃ¡ticamente, define la variable `NEXUS_GODOT_EXE` con la ruta a `Godot_v4.8-stable_mono_win64.exe`. Consulta `GodotNexus/README.md` para controles y estado de los recursos.

El personaje y los ambientes siguen siendo un prototipo estilizado hecho con mallas generadas por cÃ³digo. AÃºn faltan modelos humanos detallados, texturas PBR, animaciones avanzadas, mapas grandes y los catÃ¡logos completos de criaturas. No se incluyen modelos ajenos ni assets sin licencia verificada.
## Abrir en Windows

- Al clonar el repositorio, abre `nexus v1.0.slnx` en Visual Studio y ejecuta el perfil **NEXUS Godot (C#)** con F5.
- Requiere **Godot 4.8 ediciÃ³n .NET** y **.NET SDK 10** para construir y jugar esta versiÃ³n.
- Para iniciar el proyecto directamente, abre `GodotNexus/project.godot` en Godot y presiona F5.
- El proyecto clÃ¡sico de consola y sus expediciones SQL se conservan en `Program.cs`; no son el modo de inicio del prototipo Godot.

## Mundo y campaÃ±a

- Seis realidades: Bosque Vivo, Zona Cero, Frontera CriogÃ©nica, Ciudad NEXUS, Valle CretÃ¡ceo y el Reino de los Dragones, que cierra la campaÃ±a.
- El mapa exterior se genera por coordenadas y continÃºa al explorar en cualquier direcciÃ³n. Bosques, ruinas, agua, enemigos y suministros vuelven a aparecer en el mismo sitio al regresar.
- Vista en tercera persona, terreno tridimensional, Ã¡rboles, arbustos, rocas, ruinas, portales, cofres y personajes con extremidades animadas.
- Un prÃ³logo presenta la primera fractura, el misterio de IRIS y el conflicto con el TitÃ¡n. Cada hÃ©roe tiene un origen y una ventaja jugable.
- Mara, Tarek, Niva, Kael y Yara ofrecen encargos en diÃ¡logos propios con objetivo, recompensa y opciones para aceptar o rechazar.
- Las mazmorras conectan cada capÃ­tulo. El TitÃ¡n NEXUS requiere nivel 2 e IRIS; el Alfa del CrÃ¡ter del mundo jurÃ¡sico recomienda nivel 3.
- La Reserva Velada aÃ±ade flora prehistÃ³rica, raptores y al jefe Tyran, con equipo y misiÃ³n secundaria propios.
- El Reino de los Dragones aÃ±ade islas volcÃ¡nicas, corrientes de lava, dracos alados, una misiÃ³n de nidos y el jefe original Varkuun. Al derrotarlo se forma un vÃ­nculo: Varkuun acompaÃ±a al explorador y potencia su habilidad especial.
- La escena 3D solicita cuadros cada 16 ms y limita la cantidad de terreno visible para mantener el movimiento fluido en equipos modestos.
- La banda sonora instrumental original se genera en estÃ©reo y se guarda en `%LOCALAPPDATA%\NEXUS\Audio`; no usa voces ni audio de los videos de referencia. El botÃ³n **MÃºsica** permite silenciarla o reactivarla.
- Al ganar un combate aparece una pantalla de botÃ­n con la probabilidad de caÃ­da. Los enemigos normales empiezan en 51% en la primera realidad, la probabilidad sube con la regiÃ³n y el nivel, y queda limitada a 82%; los jefes entregan siempre su nÃºcleo legendario.
- El botÃ­n normal tiene calidades comÃºn, poco comÃºn, rara, Ã©pica y legendaria. Las armas y protecciones de mayor calidad elevan el ataque o la defensa, y el equipo disponible cambia segÃºn la realidad.
- Los ataques enemigos ahora castigan el descuido: los golpes normales escalan con el mundo y los golpes pesados pueden dejarte al borde de la derrota. La seÃ±al de carga permite bloquear; caer te devuelve al campamento con media salud y una pÃ©rdida pequeÃ±a de crÃ©ditos.
- El ejecutable de Windows requiere .NET 10 Desktop Runtime. Usa `NEXUS.exe` desde la carpeta publicada o ejecuta `Instalar-NEXUS.cmd` para copiar el juego a tu perfil y crear un acceso directo en el escritorio.

## Controles

- **WASD** o **flechas**: moverse.
- **E**: hablar, abrir cofres, entrar a mazmorras y usar portales.
- **I**: inventario; **M**: diario de misiones; **Esc**: pausa.
- En combate: **1** ataque normal, **2** habilidad especial, **3** defensa, **4** objeto y **5** intentar huir.
- El golpe crÃ­tico depende del hÃ©roe. Las habilidades consumen energÃ­a; defenderse reduce el daÃ±o y recarga energÃ­a. Los enemigos cargan ataques pesados que se pueden bloquear.

## Guardados y modo clÃ¡sico

Las partidas grÃ¡ficas se guardan como JSON en `%LOCALAPPDATA%\NEXUS\Partidas`; no necesitan SQL Server. `Program.cs` y el menÃº **NEXUS v1.0 clÃ¡sico** conservan el juego original de consola y sus expediciones SQL Server.

---

## MISIÃ“N 01 â€” Technical Assessment

## Alcance

RevisÃ© el repositorio pÃºblico [NEXUS v1.0](https://github.com/estgermanwilfredocolquemi-code/nexus-v1.0), rama `main`. Como el proyecto original del semestre no estaba disponible en el espacio de trabajo, creÃ© [ProyectoSemestreNEXUS](ProyectoSemestreNEXUS/README.md) como complemento de ejemplo. El informe identifica la fuente de cada fragmento: NEXUS o el proyecto nuevo. El cÃ³digo creado no se presenta como si perteneciera al repositorio original.

## 1. LÃ³gica de programaciÃ³n: ciclo, decisiÃ³n y selecciÃ³n

**UbicaciÃ³n:** [Program.cs, Main(), lÃ­neas 75â€“94](https://github.com/estgermanwilfredocolquemi-code/nexus-v1.0/blob/main/Program.cs#L75-L94)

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

**QuÃ© hace:** mientras la partida siga conectada, muestra el menÃº, lee la opciÃ³n del jugador y ejecuta la acciÃ³n correspondiente mediante `switch`.

**Por quÃ© importa:** este ciclo mantiene activa la exploraciÃ³n y permite que el jugador elija quÃ© hacer en cada turno. La condiciÃ³n `conectado` permite salir del ciclo cuando termina la sesiÃ³n.

## 2. Arreglos y colecciones: inventario con lista genÃ©rica

**UbicaciÃ³n:** [ProyectoSemestreNEXUS/Program.cs, clase Explorer, lÃ­neas 16â€“21](ProyectoSemestreNEXUS/Program.cs)

```csharp
internal sealed class Explorer
{
    public string Name { get; }
    public int Energy { get; private set; } = 100;
    public List<string> Inventory { get; } = ["BotiquÃ­n"];
}
```

**QuÃ© hace:** mantiene una colecciÃ³n genÃ©rica `List<string>` con los objetos del explorador y la inicializa con un botiquÃ­n.

**Por quÃ© importa:** la lista admite nuevos hallazgos durante la expediciÃ³n sin crear una variable por objeto. NEXUS tambiÃ©n contiene el arreglo `string[]` de realidades, en `Program.cs`.

## 3. ProgramaciÃ³n orientada a objetos: herencia y especializaciÃ³n

**UbicaciÃ³n:** [ProyectoSemestreNEXUS/Program.cs, clase Explorer, lÃ­neas 16â€“34](ProyectoSemestreNEXUS/Program.cs)

```cshars]ıçËh‘éì¶»§q«^v[Y\‹Ø]XÚÕ[YKİØ[Ô\ÙNÂˆš]˜]H[ØÛÛX›Ôİ\Âˆš]˜]H›ÛÛØ]XÚÚ[™ÎÂˆš]˜]H[ÚX[HLÂ‚ˆX›XÈİ™\œšYH›ÚYÔ™XYJ
BˆÂˆ›ÛÜ”Û˜\[™İHŒÙÂˆYÚ[
™]ÈÛÛ\Ú[Û”Ú\LÑÈÚ\HH™]ÈØ\İ[TÚ\LÑÈ˜Y]\ÏLŒÎ‹ZYÚLK™ˆKÜÚ][Û[™]È™XİÜŒÊLY‹
HJNÂˆİš\İX[H™]È›ÙLÑÈ˜[YOHÚ\˜Xİ\•š\İX[ˆNÈYÚ[
İš\İX[
NÂˆZ[Ú\˜Xİ\Š
NÂˆØØ[Y\˜T]›İH™]È›ÙLÑÈÜÚ][Û[™]È™XİÜŒÊKL™‹
HNÈYÚ[
ØØ[Y\˜T]›İ
NÂˆ˜\ˆÜš[™ÈH™]ÈÜš[™Ğ\›LÑÈÜš[™Ó[™İMKŒ‹ÛÛ\Ú[Û“X\ÚÏLKX\™Ú[LŒ™ˆNÈØØ[Y\˜T]›İYÚ[
Üš[™ÊNÂˆÜš[™ËYÚ[
™]ÈØ[Y\˜LÑÈİ\œ™[]YK›İMÌÜÚ][Û[™]È™XİÜŒÊKŒ™‹Y‹
HJNÂˆB‚ˆX›XÈİ™\œšYH›ÚYÕ[š[™Y[œ]
[œ]]™[[œ]
BˆÂˆYˆ
[œ]\È[œ]]™[[İ\ÙS[İ[Ûˆ[İ[Ûˆ	‰ˆ[œ]“[İ\ÙS[ÙOOR[œ]“[İ\ÙS[ÙQ[[KØ\\™Y
BˆÈŞX]ËO[[İ[Û‹”™[]]™K–
ŒŒÙÈÜ]ÚSX]‹Û[\
Ü]Ú[[İ[Û‹”™[]]™K–JŒŒ™‹LMY‹ŒNŠNÈØØ[Y\˜T]›İ”›İ][Û[™]È™XİÜŒÊÜ]ÚŞX]Ë
NÈBˆYˆ
[œ]\È[œ]]™[Ù^HÙ^H	‰ˆÙ^K”™\ÜÙY	‰ˆÙ^K’Ù^XÛÙOORÙ^K‘\ØØ\JBˆ[œ]“[İ\ÙS[ÙOR[œ]“[İ\ÙS[ÙOOR[œ]“[İ\ÙS[ÙQ[[KØ\\™YÒ[œ]“[İ\ÙS[ÙQ[[K•š\ÚX›N’[œ]“[İ\ÙS[ÙQ[[KØ\\™YÂˆYˆ
[œ]\È[œ]]™[[İ\ÙP]Ûˆ]Ûˆ	‰ˆ]Û‹”™\ÜÙY
BˆÂˆYˆ
[œ]“[İ\ÙS[ÙOOR[œ]“[İ\ÙS[ÙQ[[K•š\ÚX›JH[œ]“[İ\ÙS[ÙOR[œ]“[İ\ÙS[ÙQ[[KØ\\™YÂˆYˆ
]Û‹]Û’[™^OS[İ\ÙP]Û‹“Y
Hİ\]XÚÊ
NÂˆYˆ
]Û‹]Û’[™^OS[İ\ÙP]Û‹”šYÚ
Hİ\ÙÙJ
NÂˆBˆB‚ˆX›XÈİ™\œšYH›ÚYÔ\ÚXÜÔ›ØÙ\ÜÊİX›H[JBˆÂˆ›Ø]J›Ø]
Y[NÂˆØ]XÚĞÛÛÛİÛSX]‹“X^
Ø]XÚĞÛÛÛİÛ‹Y
NÈÙÙÙU[Y\SX]‹“X^
ÙÙÙU[Y\‹Y
NÈØÛÛX›Õ[Y\SX]‹“X^
ØÛÛX›Õ[Y\‹Y
NÂˆYˆ
ØÛÛX›Õ[Y\L
HØÛÛX›Ôİ\LÂˆ™XİÜŒˆ[œ]U™XİÜŒ‹–™\›ÎÂˆYˆ
[œ]’\ÒÙ^T™\ÜÙY
Ù^KJJH[œ]–OLNÈYˆ
[œ]’\ÒÙ^T™\ÜÙY
Ù^K‘
JH[œ]–
ÏLNÂˆYˆ
[œ]’\ÒÙ^T™\ÜÙY
Ù^K•ÊJH[œ]–KOLNÈYˆ
[œ]’\ÒÙ^T™\ÜÙY
Ù^K”ÊJH[œ]–JÏLNÂˆ[œ]Z[œ]“›Ü›X[^™Y

NÂˆ™XİÜŒÈ›ÜØ\™[™]ÊSX]‹”Ú[ŠŞX]ÊKSX]‹ÛÜÊŞX]ÊJKšYÚ[™]ÊX]‹ÛÜÊŞX]ÊKSX]‹”Ú[ŠŞX]ÊJNÂˆ™XİÜŒÈ\™Xİ[ÛJšYÚ
š[œ]–
Ù›ÜØ\™
‹Z[œ]–JK“›Ü›X[^™Y

NÂˆ›Ø]ÜYYR[œ]’\ÒÙ^T™\ÜÙY
Ù^K”ÚY
OÔ[”ÜYY•Ø[ÔÜYYÂˆ™XİÜŒÈ™[ØÚ]OU™[ØÚ]K\™Ù]Y\™Xİ[ÛŠœÜYY
Š\ÓÛ‘›ÛÜŠ
OÌYŒÌ™ŠNÂˆ™[ØÚ]K–SX]‹“[İ™UİØ\™
™[ØÚ]K–\™Ù]–XØÙ[\˜][ÛŠ™
NÈ™[ØÚ]K–SX]‹“[İ™UİØ\™
™[ØÚ]K–‹\™Ù]–‹XØÙ[\˜][ÛŠ™
NÂˆYˆ
ÙÙÙU[Y\Œ
HÈ™XİÜŒÈÙÙOY\™Xİ[Û‹“[™İÜ]X\™Y

OŒŒYÙ\™Xİ[Û™›ÜØ\™È™[ØÚ]K–YÙÙK–
ŒL‹YÈ™[ØÚ]K–YÙÙK–ŠŒL‹YÈBˆYˆ
\ÓÛ‘›ÛÜŠ
JH™[ØÚ]K–OR[œ]’\ÒÙ^T™\ÜÙY
Ù^K”ÜXÙJOÍËŒ™‹LŒ™È[ÙH™[ØÚ]K–KOQÜ˜]š]J™Âˆ™[ØÚ]O]™[ØÚ]NÈ[İ™P[™ÛYJ
NÂˆ›ÛÛ[İš[™ÏY\™Xİ[Û‹“[™İÜ]X\™Y

OŒŒYÂˆYˆ
[İš[™È	‰ˆÙÙÙU[Y\L
HÈ›Ø][™ÛOSX]‹][ŒŠ\™Xİ[Û‹–\™Xİ[Û‹–ŠNÈİš\İX[”›İ][Û[™]È™XİÜŒÊX]‹“\œ[™ÛJİš\İX[”›İ][Û‹–K[™ÛK
ŒLYŠK
NÈBˆ[š[X]J[İš[™Ë[œ]’\ÒÙ^T™\ÜÙY
Ù^K”ÚY
JNÂˆB‚ˆX›XÈ›ÚY™XÙZ]™R]
[[XYÙJBˆÂˆÚX[SX]‹“X^
ÚX[Y[XYÙJNÂˆYˆ
ÚX[OL
HÈÚX[LLÈÛØ˜[ÜÚ][Û[™]È™XİÜŒÊŒY‹
NÈ™[ØÚ]OU™XİÜŒË–™\›ÎÈBˆB‚ˆš]˜]H›ÚYİ\]XÚÊ
BˆÂˆYˆ
Ø]XÚĞÛÛÛİÛŒ
H™]\›ÂˆØÛÛX›Ôİ\WØÛÛX›Õ[Y\ŒÊØÛÛX›Ôİ\	LÊJÌNŒNÈØÛÛX›Õ[Y\L™ÈØ]XÚĞÛÛÛİÛL™ÈØ]XÚÚ[™Ï]YNÈØ]XÚÕ[YOLÂˆÙ]™YJ
KÜ™X]U[Y\ŠŒŒ
K•[Y[İ]
ÏJ
OO—Ø]XÚÚ[™ÏY˜[ÙNÂˆÙ]™YJ
KÜ™X]U[Y\ŠŒLŠK•[Y[İ]
ÏQX[[XYÙNÂˆBˆš]˜]H›ÚYX[[XYÙJ
BˆÂˆ›Ü™XXÚ
˜\ˆ›ÙH[ˆÙ]™YJ
K‘Ù]›Ù\Ò[‘Ü›İ\
™[™[ZY\ÈŠJBˆYˆ
›ÙH\È[™[^H[™[^H	‰ˆÛØ˜[ÜÚ][Û‹‘\İ[˜ÙUÊ[™[^K‘ÛØ˜[ÜÚ][ÛŠO‹™ŠH[™[^K•ZÙQ[XYÙJØÛÛX›Ôİ\OLÏÍŒJNÂˆBˆš]˜]H›ÚYİ\ÙÙJ
HÈYˆ
ÙÙÙU[Y\Œ
\™]\›ÈÙÙÙU[Y\LŒÈØ]XÚĞÛÛÛİÛSX]‹“X^
Ø]XÚĞÛÛÛİÛ‹Œ™ŠNÈB‚ˆš]˜]H›ÚY[š[X]J›Ø]›ÛÛ[İš[™Ë›ÛÛ[›š[™ÊBˆÂˆ›Ø][[œÚ]O[[İš[™É‰’\ÓÛ‘›ÛÜŠ
OÌYŒÂˆİØ[Ô\ÙJÏY
Š[›š[™ÏÌMYŠNÂˆ›Ø]İšYOSX]‹”Ú[ŠİØ[Ô\ÙJJŒMYŠš[[œÚ]NÂˆÛYYË”›İ][Û[™]È™XİÜŒÊX]‹“\œ
ÛYYË”›İ][Û‹–İšYK
ŒLŠK
NÂˆÜšYÚYË”›İ][Û[™]È™XİÜŒÊX]‹“\œ
ÜšYÚYË”›İ][Û‹–\İšYK
ŒLŠK
NÂˆ›Ø]\›TİÚ[™ÏK\İšYJŒÂˆÛY\›K”›İ][Û[™]È™XİÜŒÊX]‹“\œ
ÛY\›K”›İ][Û‹–\›TİÚ[™Ë
ŒLJK
NÂˆYˆ
WØ]XÚÚ[™ÊHÜšYÚ\›K”›İ][Û[™]È™XİÜŒÊX]‹“\œ
ÜšYÚ\›K”›İ][Û‹–X\›TİÚ[™Ë
ŒLJK
NÂˆ›Ø]›ØR\ÓÛ‘›ÛÜŠ
OÓX]‹XœÊX]‹”Ú[ŠİØ[Ô\ÙJŒŠJJŒŒÍYŠš[[œÚ]NŒÂˆİš\İX[”ÜÚ][Û[™]È™XİÜŒÊ›Ø‹
NÂˆİÜœÛË”›İ][Û[™]È™XİÜŒÊX]‹”Ú[ŠİØ[Ô\ÙJJŒŒYŠš[[œÚ]JNÂˆYˆ
Ø]XÚÚ[™ÊBˆÂˆØ]XÚÕ[YJÏYÂˆ›Ø]ÚYÛWØÛÛX›Ôİ\OLËLYŒYÂˆ›Ø]İÚ[™ÏSX]‹”Ú[ŠX]‹Û[\
Ø]XÚÕ[YKÌŒ™‹JJ“X]‹”JJœÚYÛÂˆÜšYÚ\›K”›İ][Û[™]È™XİÜŒÊLKYŠœİÚ[™Ë
NÂˆİÜœÛË”›İ][Û[™]È™XİÜŒÊLŒŒ™ŠœİÚ[™ÊNÂˆİÙX\Û‹•š\ÚX›OWØ]XÚÕ[YOŒŒYÂˆBˆ[ÙHİÙX\Û‹•š\ÚX›OY˜[ÙNÂˆB‚ˆš]˜]H›ÚYZ[Ú\˜Xİ\Š
BˆÂˆ˜\ˆÚÚ[SX]
™]ÈÛÛÜŠN‹ŒÍ™‹ŒYŠKŠNÂˆ˜\ˆ˜XÚÙ]SX]
™]ÈÛÛÜŠŒ‹ŒŒ™‹ŒYŠKÍ™ŠNÂˆ˜\ˆÛİSX]
™]ÈÛÛÜŠŒMY‹ŒÍ‹ŒÎYŠK™ŠNÂˆ˜\ˆ[ÏSX]
™]ÈÛÛÜŠŒÍY‹ŒMY‹ŒL™ŠK™ŠNÂˆ˜\ˆX]\SX]
™]ÈÛÛÜŠŒŒ‹ŒL™‹ŒÍYŠKŠNÂˆ˜\ˆY][SX]
™]ÈÛÛÜŠŒ‹ŒÎ‹ÙŠKŒÍY‹Œ™ŠNÂˆ˜\ˆÛİÏSX]
™]ÈÛÛÜŠŒLÙ‹Í™‹L™ŠKŒ™‹ŒMŠNÈÛİË‘[Z\ÜÚ[Û‘[˜X›Y]YNÈÛİË‘[Z\ÜÚ[Û[™]ÈÛÛÜŠŒÙ‹MY‹ŠNÂˆ˜\ˆZ\SX]
™]ÈÛÛÜŠŒY‹ŒMY‹ŒŠKL™ŠNÂˆ˜\ˆÚÚ[“YÚSX]
™]ÈÛÛÜŠÙ‹Y‹ŒÌÙŠKÍ™ŠNÂˆ˜\ˆÚÚ[”ÚYOSX]
™]ÈÛÛÜŠ‹ŒŒÙ‹ŒMÙŠKŠNÂˆ˜\ˆš[OSX]
™]ÈÛÛÜŠŒÍY‹ŒMY‹ŒLÙŠKÌ™ŠNÂˆ˜\ˆ^YUÚ]OSX]
™]ÈÛÛÜŠ‹Î‹ÙŠKŒÌ™ŠNÂˆ˜\ˆ\š\ÏSX]
™]ÈÛÛÜŠŒŒ™‹Ù‹ŠKŒŠNÂˆ˜\ˆ\[SX]
™]ÈÛÛÜŠŒN‹ŒŒ™‹ŒŠKŒ™ŠNÂ‚ˆËÈZ[Ü™Y^Y\™Yİ]š]ÈÙ\\˜]H›Ú[È]HÚ[İY]H[š[X]H[œİXYÙˆÜ]X\Ú[™È\ÈÛ™HYXÙK‚ˆİÜœÛÏ[™]È›ÙLÑÈÜÚ][Û[™]È™XİÜŒÊKŒL™‹
HNÈİš\İX[YÚ[
İÜœÛÊNÂˆ\
İÜœÛË™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒÌ‹ZYÚL‹˜YX[ÙYÛY[ÏLš[™ÜÏLLˆK™XİÜŒË–™\›Ë˜XÚÙ]
NÂˆ\
İÜœÛË™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒ‹ZYÚLM‹˜YX[ÙYÛY[ÏLš[™ÜÏLLK™]È™XİÜŒÊŒ™‹LŒYŠKÛİ
NÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒY‹‹ŒÍYŠHK™]È™XİÜŒÊLŒÙŠKY][
NÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊ‹ŒL‹ŒÍŠHK™]È™XİÜŒÊLŒÎ‹
KX]\ŠNÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒL‹ŒL™‹ŒŠHK™]È™XİÜŒÊLŒÎ‹LŒNYŠKY][
NÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒÌY‹ŒÌÙ‹ŒNYŠHK™]È™XİÜŒÊŒÍ‹LŒ™‹ŒŠKX]\ŠNÈËÈÛÛ\XİšY[XÚÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒÍY‹ŒY‹ŒÙŠHK™]È™XİÜŒÊŒÍ‹LŒ™‹ŒMÙŠKY][
NÂˆËÈ˜XİXØ[šY[]ÛÜ›ˆ]Z[ÈY™XYX›HX]\šX[œ™XZÜÈ[™H[Ü™HZ[Ü™YÚ[İY]K‚ˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒL™‹Ì‹ŒÍYŠHK™]È™XİÜŒÊLŒL™‹ŒY‹LŒÍÙŠKš[K™]È™XİÜŒÊLŒŠJNÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒL™‹Ì‹ŒÍYŠHK™]È™XİÜŒÊŒL™‹ŒY‹LŒÍÙŠKš[K™]È™XİÜŒÊŒŠJNÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒN‹™‹Œ™ŠHK™]È™XİÜŒÊŒ™‹LŒÌNYŠKY][
NÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒŒ™‹ŒLÙ‹ŒYŠHK™]È™XİÜŒÊLŒN‹LŒŒ™‹LŒ™ŠKX]\ŠNÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒY‹ŒY‹ŒÍYŠHK™]È™XİÜŒÊLŒÎY‹LŒNYŠKY][
NÂˆ\
İÜœÛË™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒY‹ŒY‹ŒYŠHK™]È™XİÜŒÊLŒÎY‹LŒŒMYŠKÛİÊNÂˆ\
İÜœÛË™]ÈÜ\ÓY\ÚÈ[›™\”˜Y]\ÏLŒ™‹İ]\”˜Y]\ÏLŒÌ™‹š[™ÜÏLLš[™ÔÙYÛY[ÏLK™]È™XİÜŒÊ‹
KÛİ™]È™XİÜŒÊX]‹”KÌ‹
JNÂ‚ˆ˜\ˆ\Ï[™]È›ÙLÑÈÜÚ][Û[™]È™XİÜŒÊÍÙ‹
HNÈİš\İX[YÚ[
\ÊNÂˆ\
\Ë™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊ™‹Œ‹ŒÙŠHK™XİÜŒË–™\›Ë[ÊNÂˆÛYYÏPZ[[XŠ”Y\›˜R^œ]ZY\™H‹\Ë™]È™XİÜŒÊLŒMY‹LŒ‹
KŒL™‹Î‹[ËX]\ŠNÂˆÜšYÚYÏPZ[[XŠ”Y\›˜Q\™XÚH‹\Ë™]È™XİÜŒÊŒMY‹LŒ‹
KŒL™‹Î‹[ËX]\ŠNÂˆÛY\›OPZ[\›J™]È™XİÜŒÊLŒÍ‹KÙ‹
K˜XÚÙ]ÚÚ[‹X]\‹Y][
NÂˆÜšYÚ\›OPZ[\›J™]È™XİÜŒÊŒÍ‹KÙ‹
K˜XÚÙ]ÚÚ[‹X]\‹Y][
NÂ‚ˆ˜\ˆXY[™]È›ÙLÑÈÜÚ][Û[™]È™XİÜŒÊKÎ‹
HNÈİš\İX[YÚ[
XY
NÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒŒÍY‹ZYÚLM‹˜YX[ÙYÛY[ÏLš[™ÜÏLNK™XİÜŒË–™\›ËÚÚ[‹™]È™XİÜŒÊŒL™‹
JNÂˆ\
XY™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒLY‹ZYÚLŒŒ™‹˜YX[ÙYÛY[ÏLŒ‹š[™ÜÏLLK™]È™XİÜŒÊLŒÌ‹ŒYŠKÚÚ[”ÚYJNÂˆËÈZ\ˆØ\[™İÙ\œš[™ÙHœ˜[YHH˜XÙNÈ˜XÙH[™\Ë^Y\Ë›ÜÙH[™X\œÈXZÙH]™XYX›H]Ø[YH\İ[˜ÙK‚ˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒŒÍÙ‹ZYÚLŒY‹˜YX[ÙYÛY[ÏLÌš[™ÜÏLMK™]È™XİÜŒÊŒN‹ŒÍYŠKZ\ŠNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒŒY‹ZYÚLŒL™‹˜YX[ÙYÛY[ÏLš[™ÜÏLLˆK™]È™XİÜŒÊŒLY‹LŒMMYŠKZ\‹™]È™XİÜŒÊLŒL‹
JNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒY‹ZYÚLŒY‹˜YX[ÙYÛY[ÏLNš[™ÜÏLLK™]È™XİÜŒÊŒY‹LŒNM™ŠKZ\‹™]È™XİÜŒÊŒNŠJNÂˆ›ÜŠ[ÚYOKLNÜÚYOLNÜÚYJÏLŠBˆÂˆ›Ø]\ÚYJŒŒÙÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒ‹ZYÚLŒL™‹˜YX[ÙYÛY[ÏLNš[™ÜÏLLK™]È™XİÜŒÊŒN‹LŒŒŠKÚÚ[”ÚYK™]È™XİÜŒÊÚYJŒŒLŠJNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒÍ‹ZYÚLŒY‹˜YX[ÙYÛY[ÏLNš[™ÜÏLLK™]È™XİÜŒÊŒN‹LŒŒŠK^YUÚ]JNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒNY‹ZYÚLŒÌ™‹˜YX[ÙYÛY[ÏLM‹š[™ÜÏNK™]È™XİÜŒÊLŒ™‹LŒÙŠK\š\ÊNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒL‹ZYÚLŒŒY‹˜YX[ÙYÛY[ÏLL‹š[™ÜÏNK™]È™XİÜŒÊLŒ™‹LŒMÙŠK\[
NÂˆ\
XY™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒY‹ZYÚLŒMY‹˜YX[ÙYÛY[ÏLMš[™ÜÏNK™]È™XİÜŒÊŒÎ‹LŒŒŠKZ\‹™]È™XİÜŒÊ\ÚYJŒŒNŠJNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒÙ‹ZYÚLŒÍY‹˜YX[ÙYÛY[ÏLM‹š[™ÜÏLLK™]È™XİÜŒÊÚYJŒŒŒÌY‹LŒY‹
KÚÚ[ŠNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒŒ‹ZYÚLŒÍY‹˜YX[ÙYÛY[ÏLL‹š[™ÜÏNK™]È™XİÜŒÊÚYJŒŒY‹LŒY‹LŒŠKÚÚ[“YÚ
NÂˆBˆ\
XY™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒÍ‹ZYÚLŒM‹˜YX[ÙYÛY[ÏLM‹š[™ÜÏNK™]È™XİÜŒÊLŒMY‹LŒŒ™ŠKÚÚ[“YÚ™]È™XİÜŒÊX]‹”KÌ‹
JNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒÙ‹ZYÚLŒÍ‹˜YX[ÙYÛY[ÏLMš[™ÜÏNK™]È™XİÜŒÊLŒY‹LŒŠKÚÚ[”ÚYJNÂˆ\
XY™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒL™‹ZYÚLŒLMY‹˜YX[ÙYÛY[ÏLL‹š[™ÜÏMˆK™]È™XİÜŒÊLŒLY‹LŒŒYŠKÚÚ[”ÚYK™]È™XİÜŒÊX]‹”KÌ‹
JNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒ‹ZYÚLŒÍY‹˜YX[ÙYÛY[ÏLL‹š[™ÜÏNK™]È™XİÜŒÊLŒŒÍY‹
KÚÚ[ŠNÂˆ\
XY™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒ‹ZYÚLŒÍY‹˜YX[ÙYÛY[ÏLL‹š[™ÜÏNK™]È™XİÜŒÊŒŒÍY‹
KÚÚ[ŠNÂˆ\
XY™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊL‹ŒMY‹ŒYŠHK™]È™XİÜŒÊŒŒ‹Œ™ŠKX]\ŠNÂˆ\
XY™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒ‹ŒY‹ŒYŠHK™]È™XİÜŒÊŒ‹ŒYŠKÛİÊNÂˆ\
XY™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊ™‹ŒÍY‹ŒÍYŠHK™]È™XİÜŒÊŒMY‹LŒŒŠKš[K™]È™XİÜŒÊŒ™ŠJNÂˆ˜\ˆÚX][™]ÈY\Ú[œİ[˜ÙLÑÈY\Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒLY‹M™‹ŒYŠHKÜÚ][Û[™]È™XİÜŒÊLŒÌ‹LY‹ŒŒ™ŠK›İ][Û[™]È™XİÜŒÊLŒÌ™ŠKX]\šX[İ™\œšYO[Y][NÂˆİš\İX[YÚ[
ÚX]
NÂˆB‚ˆš]˜]H›ÙLÑZ[[XŠİš[™È˜[YK›ÙLÑ\™[™XİÜŒÈÜÚ][Û‹›Ø]˜Y]\Ë›Ø][™İX]\šX[˜XœšXËX]\šX[›Ûİ
BˆÂˆ˜\ˆ›Ú[[™]È›ÙLÑÈ˜[YO[˜[YKÜÚ][Û\ÜÚ][ÛˆNÈ\™[YÚ[
›Ú[
NÂˆ\
›Ú[™]ÈØ\İ[SY\ÚÈ˜Y]\Ï\˜Y]\ËZYÚ[[™İ˜YX[ÙYÛY[ÏLŒš[™ÜÏLLK™]È™XİÜŒÊ[[™İ
Œ™‹
K˜XœšXÊNÂˆ\
›Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒ™‹ŒM‹ŒÎŠHK™]È™XİÜŒÊ[[™İLŒ‹LŒMYŠK›Ûİ
NÂˆ\
›Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒÙ‹ŒÍY‹ŠHK™]È™XİÜŒÊ[[™İLŒLL™‹LŒMYŠKX]
™]ÈÛÛÜŠŒÍY‹Œ‹ŒYŠKYŠJNÂˆ™]\›ˆ›Ú[ÂˆBˆš]˜]H›ÙLÑZ[\›J™XİÜŒÈÜÚ][Û‹X]\šX[˜XÚÙ]X]\šX[ÚÚ[‹X]\šX[X]\‹X]\šX[Y][
BˆÂˆ˜\ˆ›Ú[[™]È›ÙLÑÈÜÚ][Û\ÜÚ][ÛˆNÈİš\İX[YÚ[
›Ú[
NÂˆ\
›Ú[™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒNY‹ZYÚLŒÌY‹˜YX[ÙYÛY[ÏLŒš[™ÜÏLLˆK™XİÜŒË–™\›Ë˜XÚÙ]
NÂˆ\
›Ú[™]ÈØ\İ[SY\ÚÈ˜Y]\ÏLŒL™‹ZYÚLŒÙ‹˜YX[ÙYÛY[ÏLNš[™ÜÏLLK™]È™XİÜŒÊLŒÌ™‹
K˜XÚÙ]™]È™XİÜŒÊÜÚ][Û‹–ÌŒL™‹LŒL™ŠJNÂˆ\
›Ú[™]ÈÜ\ÓY\ÚÈ[›™\”˜Y]\ÏLŒLY‹İ]\”˜Y]\ÏLŒM‹š[™ÜÏNš[™ÔÙYÛY[ÏLNK™]È™XİÜŒÊLMY‹
KY][™]È™XİÜŒÊX]‹”KÌ‹
JNÂˆ\
›Ú[™]ÈÜ\™SY\ÚÈ˜Y]\ÏLŒLMY‹ZYÚLŒNY‹˜YX[ÙYÛY[ÏLNš[™ÜÏLLK™]È™XİÜŒÊLY‹
KÚÚ[ŠNÂˆ\
›Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒNY‹ŒM™‹ŒNŠHK™]È™XİÜŒÊL‹LŒMYŠKX]\ŠNÂˆYˆ
ÜÚ][Û‹–Œ
BˆÂˆİÙX\Û[™]È›ÙLÑÈÜÚ][Û[™]È™XİÜŒÊLÌÙ‹LŒ™ŠHNÈ›Ú[YÚ[
İÙX\ÛŠNÂˆ˜\ˆ›YOSX]
™]ÈÛÛÜŠŒM™‹™‹MŠKŒ™‹ŒNŠNÈ›YK‘[Z\ÜÚ[Û‘[˜X›Y]YNÈ›YK‘[Z\ÜÚ[Û[™]ÈÛÛÜŠŒÙ‹M™‹ŠNÂˆİÙX\Û‹YÚ[
™]ÈY\Ú[œİ[˜ÙLÑÈY\Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒY‹Ì™‹ŒYŠHKÜÚ][Û[™]È™XİÜŒÊL™‹LŒŠKX]\šX[İ™\œšYOX›YHJNÂˆİÙX\Û‹YÚ[
™]ÈY\Ú[œİ[˜ÙLÑÈY\Ú[™]È›ŞY\ÚÈÚ^™O[™]È™XİÜŒÊŒ™‹Œ‹ŒYŠHKÜÚ][Û[™]È™XİÜŒÊLŒY‹LŒ™ŠKX]\šX[İ™\œšYO[Y][JNÂˆİÙX\Û‹•š\ÚX›OY˜[ÙNÂˆBˆ™]\›ˆ›Ú[ÂˆBˆš]˜]Hİ]XÈ›ÚY\
›ÙLÑ\™[Y\ÚY\Ú™XİÜŒÈÜÚ][Û‹X]\šX[X]\šX[™XİÜŒÏÈ›İ][Û[[
BˆÂˆ˜\ˆ\[™]ÈY\Ú[œİ[˜ÙLÑÈY\Ú[Y\ÚÜÚ][Û\ÜÚ][Û‹X]\šX[İ™\œšYO[X]\šX[NÂˆYŠ›İ][Û‹’\Õ˜[YJ\\”›İ][Û\›İ][Û‹•˜[YNÈ\™[YÚ[
\
NÂˆBˆš]˜]Hİ]XÈİ[™\™X]\šX[ÑX]
ÛÛÜˆÛÛÜ‹›Ø]›İYÚ™\ÜË›Ø]Y][XÏLŒ™ŠOO›™]Ê
^Ğ[™YĞÛÛÜXÛÛÜ‹›İYÚ™\ÜÏ\›İYÚ™\ÜËY][XÏ[Y][XËÛX\˜ÛØ][˜X›Y]YKÛX\˜ÛØ]LŒLŸNÂŸB