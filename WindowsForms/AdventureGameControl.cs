using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NexusWinForms;

/// <summary>The graphical, six-reality adventure layer for the original NEXUS game.</summary>
internal sealed class AdventureGameControl : UserControl
{
    private const int WorldCount = 6;
    private static readonly Color Ink = Color.FromArgb(8, 12, 27);
    private static readonly Color PanelColor = Color.FromArgb(17, 29, 49);
    private static readonly Color Cyan = Color.FromArgb(119, 226, 255);
    private static readonly string SaveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NEXUS", "Partidas");
    private static readonly string[] Realities = ["TIERRA-01", "TIERRA-02", "TIERRA-07", "NEXUS-09", "TIERRA-04", "TIERRA-06"];
    private static readonly string[] WorldNames = ["TIERRA-01 · BOSQUE VIVO", "TIERRA-02 · ZONA ZOMBI", "TIERRA-07 · FRONTERA CRIOGÉNICA", "NEXUS-09 · CIUDAD DIGITAL", "TIERRA-04 · VALLE CRETÁCEO", "TIERRA-06 · REINO DE LOS DRAGONES"];
    private static readonly string[] WorldLore = [
        "La primera fractura partió el cielo sobre el Bosque Vivo. Mara Veld mantiene encendido el Refugio Raíz mientras busca a la cartógrafa que oyó por primera vez la voz de IRIS.",
        "La Zona Cero cayó cuando Némesis reescribió las órdenes de evacuación. Vexa conoce cada calle, pero aún busca a su hermano entre las máquinas infectadas.",
        "La científica Niva Orun sigue transmitiendo desde una estación bajo el hielo. Sus datos podrían demostrar quién abrió realmente los portales.",
        "En NEXUS-09, el Titán protege el núcleo de la anomalía. Kael-7 y los desertores saben que el robot no nació hostil: alguien le borró sus recuerdos.",
        "TIERRA-04 conserva un ecosistema imposible bajo una cúpula temporal. La paleobióloga Yara Sol busca el origen de las criaturas y necesita que alguien cruce el valle sin despertar al depredador alfa.",
        "TIERRA-06 es un archipiélago volcánico donde los dragones planean entre acantilados y fumarolas. Eira Nhal protege sus nidos y busca frenar a Varkuun, el Alfa del Umbral, antes de que la anomalía alcance los cielos."];
    // Each reality is a large, scrolling region. The camera only shows a portion
    // at once, and undiscovered terrain remains hidden until the explorer travels.
    // Each reality is a large, procedurally textured region with plenty of room
    // between the story route and optional exploration sites.
    private static readonly CreatureSpecies[] CreatureCatalog = [
        new("dino-ash-raptor", "Raptor ceniciento", 5, "Ágil y ligero; responde bien a un compañero veloz."),
        new("dino-crown-rex", "Rex de cresta", 5, "Depredador robusto con una corona ósea."),
        new("dino-bastion", "Tricoraza del valle", 5, "Herbívoro acorazado que protege el campamento."),
        new("dino-shadow-stalker", "Acechador nocturno", 5, "Cazador silencioso de las cuevas."),
        new("dino-iron-jaw", "Mandíbula férrea", 5, "Gran carnívoro con placas dorsales."),
        new("dragon-night-glider", "Planeador nocturno", 6, "Dragón de vuelo silencioso y maniobras cerradas."),
        new("dragon-lumen-wing", "Ala luminosa", 6, "Dragón veloz cuyas escamas reflejan la luz."),
        new("dragon-mist-scout", "Explorador de bruma", 6, "Especialista en navegar nubes y fumarolas."),
        new("dragon-ember-spitter", "Draco volcánico", 6, "Resiste el calor y protege los nidos."),
        new("dragon-crystal-sail", "Navegante prismático", 6, "Planea largas distancias con alas amplias.")
    ];

    private const int DungeonWidth = 14;
    private const int DungeonHeight = 10;

    internal sealed class SaveData
    {
        public string Name { get; set; } = "Expedición";
        public string Explorer { get; set; } = "Explorador";
        public bool Female { get; set; }
        public int CharacterId { get; set; } = 1;
        public int World { get; set; } = 1;
        public int X { get; set; } = 2;
        public int Y { get; set; } = 10;
        public int Hp { get; set; } = 100;
        public int MaxHp { get; set; } = 100;
        public int Coins { get; set; } = 25;
        public int EnemiesDefeated { get; set; }
        public int Experience { get; set; }
        public int Level { get; set; } = 1;
        public List<string> Inventory { get; set; } = ["Batería de campo", "Poción médica"];
        public string Weapon { get; set; } = "Hoja de supervivencia";
        public string Armor { get; set; } = "Uniforme NEXUS";
        public List<string> CompletedMissions { get; set; } = [];
        public List<string> AcceptedMissions { get; set; } = [];
        public List<string> OpenedChests { get; set; } = [];
        public List<string> DefeatedBosses { get; set; } = [];
        public List<string> ClearedEnemies { get; set; } = [];
        public List<string> DiscoveredTiles { get; set; } = [];
        public List<string> CapturedCreatures { get; set; } = [];
        public string ActiveCreature { get; set; } = "";
        public bool CaptureKitGranted { get; set; }
        public bool IrisAwake { get; set; }
        public bool DragonBonded { get; set; }
        public bool InDungeon { get; set; }
        public bool PrologueSeen { get; set; }
        public int DungeonX { get; set; } = 1;
        public int DungeonY { get; set; } = 6;
        public int Energy { get; set; } = 50;
        public DateTime Updated { get; set; } = DateTime.Now;
    }

    private sealed record CreatureSpecies(string Id, string Name, int World, string Description);

    internal sealed record SaveSummary(string Name, string Explorer, int World, int Level, int Hp, int MaxHp, int Coins, string Weapon, string Armor, DateTime Updated);

    private sealed class EnemyData
    {
        public string Name { get; init; }
        public int Hp { get; set; }
        public int MaxHp { get; init; }
        public bool Boss { get; init; }
        public string Key { get; init; }
        public string CreatureId { get; init; }
        public bool Charging { get; set; }
        public bool Stunned { get; set; }
    }

    private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 34, ForeColor = Cyan, BackColor = Color.FromArgb(12, 19, 35), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0) };
    private readonly Label hud = new() { Dock = DockStyle.Top, Height = 54, ForeColor = Color.White, BackColor = Color.FromArgb(13, 20, 39), Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0) };
    private readonly FlowLayoutPanel toolbar = new() { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(10, 16, 32), Padding = new Padding(8, 6, 8, 4), WrapContents = false, AutoScroll = true };
    private readonly FlowLayoutPanel battleActions = new() { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.FromArgb(225, 9, 14, 29), Padding = new Padding(8, 8, 8, 6), WrapContents = false, AutoScroll = true, Visible = false };
    private readonly Nexus3DWorldControl canvas;
    private readonly Action returnToMenu;
    private readonly Image heroPortrait;
    private SaveData data;
    private string mode = "map";
    private bool prologuePending;
    private string notice = "Mantén WASD o flechas para avanzar · Shift correr · E interactuar · I inventario · M misiones";
    private EnemyData enemy;
    private Panel overlay;
    private DateTime battleImpactUntil = DateTime.MinValue;
    private DateTime attackStartedAt = DateTime.MinValue;
    private DateTime attackEndsAt = DateTime.MinValue;
    private DateTime comboWindowUntil = DateTime.MinValue;
    private DateTime enemyHitUntil = DateTime.MinValue;
    private int attackKind;
    private int comboCount;
    private DateTime dodgeCooldownUntil = DateTime.MinValue;
    private DateTime dodgeStartedAt = DateTime.MinValue;
    private DateTime dodgeEndsAt = DateTime.MinValue;
    private DateTime dodgeInvulnerableUntil = DateTime.MinValue;
    private float dodgeFromX, dodgeFromZ, dodgeToX, dodgeToZ;
    private readonly Random combatRng = new();
    private readonly HashSet<Keys> heldMovementKeys = [];
    private readonly HashSet<Keys> ignoredUntilReleased = [];
    private readonly System.Windows.Forms.Timer movementTimer = new() { Interval = 16 };
    private readonly Stopwatch movementHoldClock = new();
    private readonly Stopwatch movementStepClock = new();
    private DateTime lastBattleMovementAt = DateTime.UtcNow;
    private float battleHeroX = -2f, battleHeroZ = .6f;
    private bool guarding;
    private bool sprintHeld;
    private int lastMoveX, lastMoveY = -1;

    private static readonly string[] Dungeon = [
        "##############", "#....#.......#", "#....#..##...#", "#.......##...#", "###.#........#", "#...#..###...#", "#......#.....#", "#..##........#", "#............#", "##############"];

    internal AdventureGameControl(string explorer, bool female, int character, Action returnToMenu, SaveData loaded = null, int startingWorld = 1)
    {
        this.returnToMenu = returnToMenu;
        Dock = DockStyle.Fill;
        data = loaded ?? new SaveData { Explorer = explorer, Female = female, CharacterId = character, World = Math.Clamp(startingWorld, 1, WorldCount) };
        data.Explorer = string.IsNullOrWhiteSpace(data.Explorer) ? explorer : data.Explorer;
        data.World = Math.Clamp(data.World, 1, WorldCount); data.X = Math.Clamp(data.X, -1_000_000, 1_000_000); data.Y = Math.Clamp(data.Y, -1_000_000, 1_000_000);
        data.Level = Math.Max(1, data.Level); data.MaxHp = Math.Max(100, data.MaxHp); data.Hp = Math.Clamp(data.Hp, 1, data.MaxHp);
        data.Inventory ??= []; data.CompletedMissions ??= []; data.AcceptedMissions ??= []; data.OpenedChests ??= []; data.DefeatedBosses ??= []; data.ClearedEnemies ??= []; data.DiscoveredTiles ??= []; data.CapturedCreatures ??= []; data.ActiveCreature ??= "";
        if (!data.CaptureKitGranted) { data.Inventory.AddRange(["Trampa de contención", "Trampa de contención", "Trampa de contención"]); data.CaptureKitGranted = true; }
        data.Energy = Math.Clamp(data.Energy, 0, 100);
        data.IrisAwake |= data.Level >= 2;
        DiscoverAroundPlayer();
        string portrait = data.CharacterId switch { 2 => "portrait-robot-aliado.png", 3 => "portrait-humano-enemigo.png", 4 => "portrait-robot-enemigo.png", _ => data.Female ? "portrait-humana-mujer.png" : "portrait-humano-hombre.png" };
        string portraitPath = Path.Combine(AppContext.BaseDirectory, portrait);
        if (File.Exists(portraitPath)) { using var image = Image.FromFile(portraitPath); heroPortrait = new Bitmap(image); }
        canvas = new Nexus3DWorldControl(this);
        movementTimer.Tick += (_, _) => AdvanceHeldMovement();
        canvas.MouseDown += (_, _) => canvas.Focus();
        var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(10, 16, 32) };
        header.Controls.Add(new Label { Text = "N E X U S   //   MULTIVERSO", Dock = DockStyle.Left, Width = 330, ForeColor = Cyan, Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0) });
        header.Controls.Add(new Label { Text = "EXPLORADOR: " + data.Explorer.ToUpperInvariant(), Dock = DockStyle.Fill, ForeColor = Color.FromArgb(195, 210, 235), TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 18, 0) });
        AddTool("Guardar", () => SaveCurrent()); AddTool("Inventario [I]", ShowInventory); AddTool("Equipo", ShowEquipment); AddTool("Misiones [M]", ShowMissions); AddTool("Mapa", ShowMapInfo); AddTool("Música: ON", () => { bool on = NexusSoundtrack.Toggle(); SetNotice(on ? "Música ambiental activada." : "Música ambiental silenciada."); }); AddTool("Pausa [Esc]", ShowPause); AddTool("Menú principal", () => ConfirmReturn());
        AddTool("Fauna", ShowCreatureCatalog);
        AddBattleAction("1 · ATAQUE", 1); AddBattleAction("2 · HABILIDAD", 2); AddBattleAction("3 · DEFENDER", 3); AddBattleAction("4 · OBJETO", 4); AddBattleAction("5 · ESQUIVA", 5); AddBattleAction("6 · CAPTURAR", 6);
        Controls.Add(canvas); Controls.Add(status); Controls.Add(battleActions); Controls.Add(hud); Controls.Add(toolbar); Controls.Add(header);
        UpdateHud(); status.Text = notice;
        ShownFocus();
        if (!data.PrologueSeen && loaded == null)
        {
            data.PrologueSeen = true;
            prologuePending = true;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!prologuePending || IsDisposed || Disposing) return;

        prologuePending = false;
        BeginInvoke((Action)(() =>
        {
            if (!IsDisposed && !Disposing) ShowPrologue();
        }));
    }

    private void AddBattleAction(string text, int action)
    {
        var button = new Button { Text = text, Width = action == 6 ? 132 : 168, Height = 48, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(27, 46, 75), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(6, 2, 6, 2), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderColor = Color.FromArgb(85, 151, 194);
        button.Click += (_, _) => { BattleAction(action); canvas.Focus(); };
        battleActions.Controls.Add(button);
    }

    private string CreatureIdAt(int world, int x, int y)
    {
        if (world is not (5 or 6)) return "";
        var species = CreatureCatalog.Where(c => c.World == world).ToArray();
        return species[CellNoise(world, x, y) % (uint)species.Length].Id;
    }

    private static int CreatureVariant(string id)
    {
        int index = Array.FindIndex(CreatureCatalog, c => c.Id == id);
        return Math.Max(0, index % 5);
    }

    private string CreatureName(string id) => CreatureCatalog.FirstOrDefault(c => c.Id == id)?.Name ?? "Criatura desconocida";

    private void ShowCreatureCatalog()
    {
        ShowOverlay("CATÁLOGO DE FAUNA", "Explora los mundos 5 y 6, debilita a una criatura y usa CAPTURAR.", panel =>
        {
            var list = MakeList();
            foreach (var species in CreatureCatalog)
            {
                bool captured = data.CapturedCreatures.Contains(species.Id);
                string active = data.ActiveCreature == species.Id ? " · ACOMPAÑANTE" : "";
                list.Items.Add($"{(captured ? "◆" : "◇")} {species.Name}{active} — {species.Description}");
            }
            panel.Controls.Add(list);
            panel.Controls.Add(MakeAction("ELEGIR ACOMPAÑANTE", () =>
            {
                if (list.SelectedIndex < 0) return;
                var species = CreatureCatalog[list.SelectedIndex];
                if (!data.CapturedCreatures.Contains(species.Id)) { SetNotice("Todavía no has capturado esa criatura."); CloseOverlay(); return; }
                data.ActiveCreature = species.Id; SetNotice($"{species.Name} ahora te acompaña."); CloseOverlay(); UpdateHud(); canvas.Invalidate();
            }));
            panel.Controls.Add(MakeAction("GUARDAR ACOMPAÑANTE", () => { data.ActiveCreature = ""; SetNotice("Tu acompañante quedó en el catálogo."); CloseOverlay(); canvas.Invalidate(); }));
        });
    }

    private void ShowPrologue()
    {
        string origin = data.CharacterId switch
        {
            2 => "AUR0 apagó su núcleo de combate para sacar a seis familias del Refugio Raíz. Una voz desconocida volvió a encenderlo: IRIS.",
            3 => "Vexa cruzó sola la Zona Cero durante tres inviernos. La última señal de su hermano llegó desde la torre de Némesis.",
            4 => "Bastión-9 recibió la orden de borrar su ciudad. La desobedeció y perdió la memoria en la primera fractura.",
            _ => "Lía/Elián Veld heredó el mapa incompleto de su madre, desaparecida al otro lado de la primera grieta. En sus notas encontró un nombre: IRIS."
        };
        ShowOverlay("CAPÍTULO I · LA PRIMERA FRACTURA", WorldLore[data.World - 1], panel =>
        {
            var story = new Label { Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 12), Text = $"{origin}\r\n\r\nLa Anomalía está conectando realidades y despertando máquinas que ya no distinguen aliados. Sigue las señales hasta el refugio, escucha a sus habitantes y averigua quién abrió el primer portal.\r\n\r\nMantén WASD o flechas para avanzar · Shift para correr · E para hablar y usar estructuras · 1–5 durante el combate · M para el diario.", TextAlign = ContentAlignment.MiddleLeft };
            panel.Controls.Add(story);
        });
    }

    internal int SceneWorld => data.World;
    internal int SceneX => data.InDungeon ? data.DungeonX : data.X;
    internal int SceneY => data.InDungeon ? data.DungeonY : data.Y;
    internal bool SceneInDungeon => data.InDungeon;
    internal bool SceneInBattle => mode == "battle" && enemy != null;
    internal bool SceneHasIris => data.IrisAwake;
    internal bool SceneHasDragonCompanion => data.World == 6 && !data.InDungeon && !SceneInBattle && (data.DragonBonded || data.ActiveCreature.StartsWith("dragon-"));
    internal bool SceneHasDinosaurCompanion => data.World == 5 && !data.InDungeon && !SceneInBattle && data.ActiveCreature.StartsWith("dino-");
    internal int SceneCompanionCreatureVariant => CreatureVariant(data.ActiveCreature);
    internal string SceneActiveCreature => data.ActiveCreature;
    internal int SceneCreatureVariantAt(int x, int y) => CreatureVariant(CreatureIdAt(data.World, x, y));
    internal int SceneEnemyCreatureVariant => CreatureVariant(enemy?.CreatureId);
    internal int SceneCharacter => data.CharacterId;
    internal float SceneFacingAngle => (float)(Math.Atan2(lastMoveX, lastMoveY) * 180.0 / Math.PI);
    internal float SceneBattleX => battleHeroX;
    internal float SceneBattleZ => battleHeroZ;
    internal bool SceneEnemyIsBoss => enemy?.Boss == true;
    internal bool SceneEnemyCharging => enemy?.Charging == true;
    internal bool SceneEnemyStunned => enemy?.Stunned == true;
    internal float SceneEnemyHealthFraction => enemy == null ? 0 : enemy.Hp / (float)Math.Max(1, enemy.MaxHp);
    internal bool SceneAttackFlash => DateTime.UtcNow < battleImpactUntil;
    internal bool SceneEnemyHit => DateTime.UtcNow < enemyHitUntil;
    internal int SceneAttackKind => attackKind;
    internal int SceneComboCount => comboCount;
    internal float SceneDodgeProgress
    {
        get
        {
            DateTime now = DateTime.UtcNow;
            if (dodgeStartedAt == DateTime.MinValue || now >= dodgeEndsAt) return -1f;
            return Math.Clamp((float)(now - dodgeStartedAt).TotalMilliseconds / Math.Max(1f, (float)(dodgeEndsAt - dodgeStartedAt).TotalMilliseconds), 0f, 1f);
        }
    }
    internal float SceneDodgeFromX => dodgeFromX;
    internal float SceneDodgeFromZ => dodgeFromZ;
    internal float SceneDodgeToX => dodgeToX;
    internal float SceneDodgeToZ => dodgeToZ;
    internal float SceneAttackProgress
    {
        get
        {
            DateTime now = DateTime.UtcNow;
            if (attackStartedAt == DateTime.MinValue || now >= attackEndsAt) return -1f;
            return Math.Clamp((float)(now - attackStartedAt).TotalMilliseconds / Math.Max(1f, (float)(attackEndsAt - attackStartedAt).TotalMilliseconds), 0f, 1f);
        }
    }
    internal static string[] WorldNamesForUi => WorldNames;
    internal uint SceneNoise(int x, int y) => CellNoise(data.World, x, y);
    internal char SceneTile(int x, int y)
    {
        if (!data.InDungeon) return GetWorldTile(data.World, x, y);
        if (x == 10 && y == 7 && !data.DefeatedBosses.Contains("boss-" + data.World)) return 'B';
        if (x == 10 && y == 1 && !data.OpenedChests.Contains("dungeon-" + data.World)) return 'C';
        return y >= 0 && y < Dungeon.Length && x >= 0 && x < Dungeon[y].Length ? Dungeon[y][x] : '#';
    }
    internal bool SceneEnemyCleared(int x, int y) => data.ClearedEnemies.Contains($"field-{data.World}-{x}-{y}");
    internal bool SceneBossCleared() => data.DefeatedBosses.Contains((data.InDungeon ? "boss-" : "guardian-") + data.World);
    internal bool SceneChestOpened(int x, int y) => data.InDungeon ? data.OpenedChests.Contains("dungeon-" + data.World) : data.OpenedChests.Contains($"field-{data.World}-{x}-{y}");

    private void ShownFocus() { if (IsHandleCreated) canvas.Focus(); else HandleCreated += (_, _) => canvas.Focus(); }
    private void AddTool(string text, Action action)
    {
        var b = new Button { Text = text, AutoSize = true, Height = 30, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(31, 48, 75), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(4, 0, 4, 0), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderColor = Color.FromArgb(75, 135, 170); b.Click += (_, _) => action(); toolbar.Controls.Add(b);
    }

    internal static List<SaveSummary> ListSaves()
    {
        Directory.CreateDirectory(SaveFolder);
        return Directory.GetFiles(SaveFolder, "*.json").Select(path =>
        {
            try
            {
                var s = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path));
                return s == null ? null : new SaveSummary(s.Name, s.Explorer, Math.Clamp(s.World, 1, WorldCount), Math.Max(1, s.Level), Math.Max(0, s.Hp), Math.Max(1, s.MaxHp), Math.Max(0, s.Coins), s.Weapon ?? "Sin arma", s.Armor ?? "Sin protección", s.Updated);
            }
            catch { return null; }
        }).Where(x => x != null).OrderByDescending(x => x.Updated).ToList();
    }
    internal static SaveData LoadSave(string name)
    {
        Directory.CreateDirectory(SaveFolder);
        foreach (var path in Directory.GetFiles(SaveFolder, "*.json")) { try { var s = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path)); if (s?.Name == name) return s; } catch { } }
        return null;
    }
    internal static void DeleteSave(string name)
    {
        foreach (var path in Directory.GetFiles(SaveFolder, "*.json")) { try { var s = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path)); if (s?.Name == name) File.Delete(path); } catch { } }
    }

    private bool SaveCurrent()
    {
        using var dialog = new Form { Text = "Guardar expedición", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, ClientSize = new Size(460, 235), BackColor = PanelColor, ForeColor = Color.White, MaximizeBox = false, MinimizeBox = false };
        var label = new Label { Text = "Nombre de la partida", Left = 18, Top = 16, Width = 420, ForeColor = Cyan, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        var input = new TextBox { Text = data.Name, Left = 18, Top = 46, Width = 420, BackColor = Color.FromArgb(29, 43, 67), ForeColor = Color.White };
        var details = new Label { Text = $"{WorldNames[data.World - 1]}   ·   NIVEL {data.Level}\r\nSalud {data.Hp}/{data.MaxHp}   ·   Créditos {data.Coins}\r\nArma: {data.Weapon}   ·   Protección: {data.Armor}", Left = 18, Top = 82, Width = 420, Height = 76, ForeColor = Color.FromArgb(205, 219, 239), Font = new Font("Segoe UI", 9) };
        var cancel = MakeButton("CANCELAR", 115, 36); cancel.Left = 177; cancel.Top = 176; cancel.DialogResult = DialogResult.Cancel;
        var save = MakeButton("GUARDAR", 125, 36); save.Left = 313; save.Top = 176; save.DialogResult = DialogResult.OK;
        dialog.Controls.AddRange([label, input, details, cancel, save]); dialog.AcceptButton = save; dialog.CancelButton = cancel;
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return false;
        string name = input.Text.Trim();
        if (name.Length is < 1 or > 60) { MessageBox.Show("Usa un nombre de 1 a 60 caracteres.", "NEXUS"); return false; }
        data.Name = name; data.Updated = DateTime.Now; Directory.CreateDirectory(SaveFolder);
        string safe = string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        string savePath = Path.Combine(SaveFolder, safe + ".json");
        if (File.Exists(savePath) && MessageBox.Show($"Ya existe una partida llamada '{name}'. ¿Quieres reemplazarla?", "NEXUS · confirmar reemplazo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return false;
        File.WriteAllText(savePath, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        SetNotice($"Partida '{data.Name}' guardada · {WorldNames[data.World - 1]} · nivel {data.Level}.");
        MessageBox.Show($"Partida guardada correctamente.\r\n\r\n{data.Name}\r\n{WorldNames[data.World - 1]} · Nivel {data.Level}\r\nSalud {data.Hp}/{data.MaxHp} · {data.Coins} créditos", "NEXUS · guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        canvas.Focus();
        return true;
    }

    private void ShowInventory()
    {
        ShowOverlay("INVENTARIO", $"Nivel {data.Level} · {data.Experience}/{ExperienceToNext()} XP · créditos {data.Coins}", panel =>
        {
            var list = MakeList();
            foreach (string item in data.Inventory) list.Items.Add("◆  " + item);
            if (list.Items.Count == 0) list.Items.Add("El inventario está vacío.");
            panel.Controls.Add(list);
            panel.Controls.Add(MakeAction("USAR OBJETO SELECCIONADO", () =>
            {
                int index = list.SelectedIndex; if (index < 0 || index >= data.Inventory.Count) return;
                string item = data.Inventory[index];
                if (item.Contains("Poción") || item.Contains("Batería") || item.Contains("Botiquín")) { int heal = item.Contains("Botiquín") ? 45 : 30; data.Hp = Math.Min(data.MaxHp, data.Hp + heal); data.Inventory.RemoveAt(index); CloseOverlay(); SetNotice($"Usaste {item}; recuperaste {heal} de salud."); }
                else if (item.Contains("Espada") || item.Contains("Rifle") || item.Contains("Lanza") || item.Contains("Hoja")) { data.Weapon = item; CloseOverlay(); SetNotice("Arma equipada: " + item); }
                else if (item.Contains("Armadura") || item.Contains("Blindaje") || item.Contains("Traje")) { data.Armor = item; CloseOverlay(); SetNotice("Protección equipada: " + item); }
                else { SetNotice("Ese objeto se conserva para una misión."); }
                UpdateHud(); canvas.Invalidate();
            }));
        });
    }

    private void ShowEquipment() => ShowOverlay("EQUIPAMIENTO", "El equipo cambia tu poder de ataque y defensa.", panel =>
    {
        var text = new Label { Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 13), Text = $"ARMA ACTUAL\r\n{data.Weapon}\r\n\r\nPROTECCIÓN ACTUAL\r\n{data.Armor}\r\n\r\nAtaque: {AttackPower()}   ·   Defensa: {DefensePower()}", TextAlign = ContentAlignment.MiddleLeft };
        panel.Controls.Add(text);
        panel.Controls.Add(MakeAction("EQUIPAR OBJETO DEL INVENTARIO", () => { CloseOverlay(); ShowInventory(); }));
    });

    private void ShowMissions() => ShowOverlay("DIARIO DE MISIÓN", "Objetivo principal y encargos secundarios de las seis realidades.", panel =>
    {
        var list = MakeList();
        for (int w = 1; w <= WorldCount; w++)
        {
            string key = "main-" + w;
            bool mainComplete = data.CompletedMissions.Contains(key) || data.DefeatedBosses.Contains("boss-" + w);
            string bossObjective = w == 4 && !data.IrisAwake ? "Nivel 2 requerido · despierta a IRIS" : w == 5 && data.Level < 3 ? "Nivel 3 recomendado · prepara tu equipo" : w == 6 && data.Level < 5 ? "Nivel 5 recomendado · prepara tu equipo" : "Derrota al jefe de la mazmorra";
            list.Items.Add((mainComplete ? "✓" : "○") + $" PRINCIPAL · {WorldNames[w - 1]} · {(mainComplete ? "Jefe derrotado, portal abierto" : bossObjective)}");
            string objective = w switch { 1 => "Abre un cofre de suministros", 2 => "Derrota 3 robots de esta zona", 3 => "Recupera el cofre de la mazmorra", 4 => "Derrota al Titán NEXUS", 5 => "Captura 3 criaturas del valle", _ => "Vincúlate con 3 dragones" };
            bool sideComplete = data.CompletedMissions.Contains("side-" + w);
            string questState = sideComplete ? "COMPLETADA" : data.AcceptedMissions.Contains("side-" + w) ? "ACEPTADA" : "HABLA CON " + QuestNpcName(w).ToUpperInvariant();
            list.Items.Add((sideComplete ? "✓" : "○") + $" SECUNDARIA · {objective} · {questState} · {SecondaryProgress(w)}");
            list.Items.Add($"   Premio: {SecondaryReward(w)} + 30 créditos + 40 XP");
        }
        list.Items.Add("Progreso de campaña: " + data.DefeatedBosses.Count + "/" + WorldCount + " jefes · " + data.EnemiesDefeated + " enemigos derrotados · " + data.OpenedChests.Count + " cofres abiertos");
        panel.Controls.Add(list);
    });

    private void ShowMapInfo() => ShowOverlay("MAPA DE REALIDADES", "Seis mundos conectados. Los portales se activan al derrotar al guardián de cada mazmorra.", panel =>
    {
        var list = MakeList();
        int revealed = data.DiscoveredTiles.Count(k => k.StartsWith(data.World + ":"));
        list.Items.Add($"COORDENADAS · X {data.X} / Y {data.Y} · {revealed} casillas descubiertas en esta realidad");
        list.Items.Add("Mundo generado por regiones sin borde: explora en cualquier dirección; cada zona nueva se crea al llegar.");
        list.Items.Add("MARCADORES: Q encargo · C suministro · E enemigo · D mazmorra · P portal · B guardián");
        list.Items.Add("SEÑALES LEJANAS: suministro al este (35,20) · enlace de misión al sureste (49,31) · alijo al noreste (51,6)");
        for (int i = 0; i < WorldCount; i++)
        {
            string requirement = i == 3 ? " · Titán: nivel 2 + IRIS" : i == 4 ? " · Alfa: nivel 3 recomendado" : i == 5 ? " · Dragón Alfa: nivel 5 recomendado · final de campaña" : " · Derrota al guardián para abrir el portal";
            list.Items.Add($"MUNDO {i + 1} · {WorldNames[i]}{requirement}\r\n{WorldLore[i]}");
        }
        panel.Controls.Add(list);
    });

    private void ShowPause() => ShowOverlay("JUEGO EN PAUSA", "Tu expedición queda en su estado actual.", panel =>
    {
        panel.Controls.Add(MakeAction("GUARDAR PARTIDA", () => SaveCurrent()));
        panel.Controls.Add(MakeAction("CONTINUAR", CloseOverlay));
        panel.Controls.Add(MakeAction("VOLVER AL MENÚ", ConfirmReturn));
    });

    private void ShowOverlay(string title, string subtitle, Action<Panel> build)
    {
        StopMovement();
        CloseOverlay();
        overlay = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(225, 5, 10, 25), Padding = new Padding(30) };
        var card = new Panel { Width = 640, Height = 440, BackColor = PanelColor, Padding = new Padding(22) };
        card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 44, ForeColor = Cyan, Font = new Font("Segoe UI", 18, FontStyle.Bold) });
        card.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Top, Height = 54, ForeColor = Color.FromArgb(198, 215, 234), Font = new Font("Segoe UI", 9) });
        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        card.Controls.Add(content);
        var close = MakeAction("CERRAR", CloseOverlay); close.Dock = DockStyle.Bottom; close.Height = 38; card.Controls.Add(close);
        overlay.Controls.Add(card);
        void Center() => card.Location = new Point(Math.Max(0, (overlay.ClientSize.Width - card.Width) / 2), Math.Max(0, (overlay.ClientSize.Height - card.Height) / 2));
        overlay.Resize += (_, _) => Center(); Center(); Controls.Add(overlay); overlay.BringToFront(); build(content);
    }
    private ListBox MakeList() => new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(12, 22, 39), ForeColor = Color.White, Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.None, IntegralHeight = false };
    private Button MakeAction(string text, Action action) { var b = MakeButton(text, 250, 38); b.Dock = DockStyle.Bottom; b.Click += (_, _) => action(); return b; }
    private static Button MakeButton(string text, int width, int height) => new() { Text = text, Width = width, Height = height, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(77, 39, 145), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
    private void CloseOverlay() { if (overlay != null) { Controls.Remove(overlay); overlay.Dispose(); overlay = null; canvas.Focus(); } }
    private void ConfirmReturn()
    {
        var result = MessageBox.Show("¿Guardar la expedición antes de volver al menú principal?", "NEXUS", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (result == DialogResult.Cancel) return;
        if (result == DialogResult.Yes && !SaveCurrent()) return;
        CloseOverlay(); returnToMenu();
    }

    private void HandleKey(KeyEventArgs e)
    {
        if (overlay != null) { if (e.KeyCode == Keys.Escape) CloseOverlay(); return; }
        if (e.KeyCode == Keys.I) { ShowInventory(); e.SuppressKeyPress = true; return; }
        if (e.KeyCode == Keys.M) { ShowMissions(); e.SuppressKeyPress = true; return; }
        if (e.KeyCode == Keys.Escape) { ShowPause(); e.SuppressKeyPress = true; return; }
        if (mode == "battle")
        {
            if (IsMovementKey(e.KeyCode)) RegisterMovementKey(e.KeyCode);
            else if (e.KeyCode is Keys.D1 or Keys.NumPad1) BattleAction(1);
            else if (e.KeyCode is Keys.D2 or Keys.NumPad2) BattleAction(2);
            else if (e.KeyCode is Keys.D3 or Keys.NumPad3) BattleAction(3);
            else if (e.KeyCode is Keys.D4 or Keys.NumPad4) BattleAction(4);
            else if (e.KeyCode is Keys.D5 or Keys.NumPad5) BattleAction(5);
            else if (e.KeyCode is Keys.D6 or Keys.NumPad6) BattleAction(6);
            e.SuppressKeyPress = true; return;
        }
        if (e.KeyCode == Keys.E) { Interact(); e.SuppressKeyPress = true; return; }
        if (!IsMovementKey(e.KeyCode)) return;
        RegisterMovementKey(e.KeyCode); e.SuppressKeyPress = true;
    }

    private static bool IsMovementKey(Keys key) => key is Keys.Up or Keys.W or Keys.Down or Keys.S or Keys.Left or Keys.A or Keys.Right or Keys.D;

    private void RegisterMovementKey(Keys key)
    {
        if (ignoredUntilReleased.Contains(key) || !heldMovementKeys.Add(key)) return;
        if (heldMovementKeys.Count > 1) return;
        movementHoldClock.Restart(); movementStepClock.Restart(); lastBattleMovementAt = DateTime.UtcNow;
        movementTimer.Start();
        if (mode != "battle" && TryGetHeldDirection(out int dx, out int dy))
        {
            MovePlayer(dx, dy);
            movementStepClock.Restart();
        }
    }

    internal void ProcessGameKey(KeyEventArgs e) { sprintHeld = e.Shift; HandleKey(e); }
    internal void ProcessGameKeyUp(KeyEventArgs e)
    {
        sprintHeld = e.Shift;
        ignoredUntilReleased.Remove(e.KeyCode);
        if (heldMovementKeys.Remove(e.KeyCode) && heldMovementKeys.Count == 0) StopMovement();
    }

    internal void StopMovement()
    {
        foreach (Keys key in heldMovementKeys) ignoredUntilReleased.Add(key);
        heldMovementKeys.Clear(); sprintHeld = false; movementTimer.Stop(); movementHoldClock.Reset(); movementStepClock.Reset();
    }

    private bool TryGetHeldDirection(out int dx, out int dy)
    {
        dx = (heldMovementKeys.Any(k => k is Keys.Right or Keys.D) ? 1 : 0) - (heldMovementKeys.Any(k => k is Keys.Left or Keys.A) ? 1 : 0);
        dy = (heldMovementKeys.Any(k => k is Keys.Down or Keys.S) ? 1 : 0) - (heldMovementKeys.Any(k => k is Keys.Up or Keys.W) ? 1 : 0);
        return dx != 0 || dy != 0;
    }

    private void AdvanceHeldMovement()
    {
        if (overlay != null || heldMovementKeys.Count == 0) { StopMovement(); return; }
        if (!TryGetHeldDirection(out int dx, out int dy)) return;
        if (mode == "battle") { AdvanceBattleMovement(dx, dy); return; }

        float heldSeconds = (float)movementHoldClock.Elapsed.TotalSeconds;
        bool sprinting = sprintHeld;
        float baseInterval = sprinting ? .13f : .22f;
        float interval = Math.Max(sprinting ? .09f : .14f, baseInterval - Math.Min(.06f, heldSeconds * .035f));
        if (dx != 0 && dy != 0) interval *= MathF.Sqrt(2f);
        if (movementStepClock.Elapsed.TotalSeconds < interval) return;
        movementStepClock.Restart();
        MovePlayer(dx, dy);
    }

    private void AdvanceBattleMovement(int dx, int dy)
    {
        DateTime now = DateTime.UtcNow;
        float deltaTime = (float)Math.Clamp((now - lastBattleMovementAt).TotalSeconds, 0.0, .06);
        lastBattleMovementAt = now;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        if (length <= 0f || deltaTime <= 0f) return;
        float speed = sprintHeld ? 5f : 3f;
        battleHeroX = Math.Clamp(battleHeroX + dx / length * speed * deltaTime, -10f, 10f);
        battleHeroZ = Math.Clamp(battleHeroZ + dy / length * speed * deltaTime, -8f, 8f);
        lastMoveX = dx; lastMoveY = dy;
        canvas.Invalidate();
    }

    internal void FocusGame() { if (canvas.CanFocus) canvas.Focus(); }

    private bool IsMovementBlocked(int x, int y)
    {
        if (data.InDungeon) return y < 0 || y >= Dungeon.Length || x < 0 || x >= Dungeon[y].Length || Dungeon[y][x] == '#';
        if (x is < -1_000_000 or > 1_000_000 || y is < -1_000_000 or > 1_000_000) return true;
        return GetWorldTile(data.World, x, y) is '#' or 'T' or '~' or 'H' or 'L';
    }

    private void MovePlayer(int dx, int dy)
    {
        int x = data.InDungeon ? data.DungeonX : data.X, y = data.InDungeon ? data.DungeonY : data.Y;
        if (dx != 0 && dy != 0 && (IsMovementBlocked(x + dx, y) || IsMovementBlocked(x, y + dy))) return;
        int nx = x + dx, ny = y + dy;
        if (data.InDungeon && (ny < 0 || nx < 0 || ny >= Dungeon.Length || nx >= Dungeon[ny].Length)) return;
        if (!data.InDungeon && (nx is < -1_000_000 or > 1_000_000 || ny is < -1_000_000 or > 1_000_000)) return;
        char tile = data.InDungeon ? Dungeon[ny][nx] : GetWorldTile(data.World, nx, ny);
        if (tile is '#' or 'T' or '~' or 'H' or 'L') return;
        if (data.InDungeon) { data.DungeonX = nx; data.DungeonY = ny; }
        else { data.X = nx; data.Y = ny; }
        lastMoveX = dx; lastMoveY = dy;
        if (!data.InDungeon) DiscoverAroundPlayer();
        if (tile == 'E' && !data.InDungeon) StartBattle(false, "field-" + data.World + "-" + nx + "-" + ny, CreatureIdAt(data.World, nx, ny));
        else if (tile == 'B' && !data.InDungeon) StartBattle(true, "guardian-" + data.World);
        else if (tile == 'C' && !data.InDungeon) OpenChest("field-" + data.World + "-" + nx + "-" + ny);
        else if (data.InDungeon && nx == 12 && ny == 8) Interact();
        UpdateHud(); canvas.Invalidate();
    }

    private void Interact()
    {
        if (data.InDungeon)
        {
            if (data.DungeonX <= 1 && data.DungeonY >= 6) { data.InDungeon = false; SetNotice("Saliste de la mazmorra."); }
            else if (data.DungeonX == 10 && data.DungeonY == 1) OpenChest("dungeon-" + data.World);
            else if (data.DungeonX == 10 && data.DungeonY == 7 && !data.DefeatedBosses.Contains("boss-" + data.World)) StartBattle(true, "boss-" + data.World);
            else if (data.DungeonX == 10 && data.DungeonY == 7) SetNotice("La mazmorra quedó despejada. Regresa a la salida.");
        }
        else
        {
            char here = GetWorldTile(data.World, data.X, data.Y);
            if (here == 'D') { data.InDungeon = true; data.DungeonX = 1; data.DungeonY = 6; SetNotice("Entraste a la mazmorra. Explora, abre el cofre y derrota al jefe."); }
            else if (here == 'Q') GiveQuest();
            else if (here == 'P') AdvanceWorld();
            else if (here == 'C') OpenChest("field-" + data.World + "-" + data.X + "-" + data.Y);
            else if (here == 'H') SetNotice("Refugio seguro. Aquí puedes reorganizar tu equipo.");
            else SetNotice("No hay nada que activar aquí. Busca el símbolo de misión, los cofres y la mazmorra.");
        }
        UpdateHud(); canvas.Invalidate();
    }

    private void GiveQuest()
    {
        string key = "side-" + data.World;
        if (data.CompletedMissions.Contains(key)) { SetNotice("La misión secundaria de esta realidad ya está completa."); return; }
        string npc = QuestNpcName(data.World);
        if (!data.AcceptedMissions.Contains(key))
        {
            string offer = data.World switch
            {
                1 => $"{npc}: El bosque está perdiendo su luz. Necesito que recuperes suministros de un cofre. ¿Aceptas?",
                2 => $"{npc}: La infección tomó tres drones de patrulla. Desactívalos antes de que encuentren el refugio. ¿Aceptas?",
                3 => $"{npc}: En la estación hay datos capaces de estabilizar el clima. Recupera el módulo de la mazmorra. ¿Aceptas?",
                4 => $"{npc}: El Titán controla la ciudad. Necesito que lo derrotes para abrir una ruta de evacuación. ¿Aceptas?",
                5 => $"{npc}: Las criaturas del valle amenazan el campamento. Captura tres especies para estudiar cómo detenerlas. ¿Aceptas?",
                _ => $"{npc}: Los dragones de las islas protegen los nidos. Forma un vínculo con tres para encontrar una ruta segura. ¿Aceptas?"
            };
            ShowQuestOffer(npc, offer, key);
            return;
        }
        int worldTwoDefeats = data.ClearedEnemies.Count(x => x.StartsWith("field-2-"));
        int dinosaurCaptures = data.CapturedCreatures.Count(x => x.StartsWith("dino-"));
        int dragonCaptures = data.CapturedCreatures.Count(x => x.StartsWith("dragon-"));
        bool objectiveDone = data.World switch
        {
            1 => data.OpenedChests.Any(x => x.StartsWith("field-1-")),
            2 => worldTwoDefeats >= 3,
            3 => data.OpenedChests.Contains("dungeon-3"),
            4 => data.DefeatedBosses.Contains("boss-4"),
            5 => dinosaurCaptures >= 3,
            _ => dragonCaptures >= 3
        };
        if (!objectiveDone)
        {
            string progress = data.World switch
            {
                1 => "Abre un cofre de suministros.",
                2 => $"Desactiva drones infectados: {worldTwoDefeats}/3.",
                3 => "Recupera el módulo de datos de la mazmorra.",
                4 => "Derrota al Titán NEXUS. Recomendado: nivel 2 con IRIS.",
                5 => $"Captura criaturas del valle: {Math.Min(3, dinosaurCaptures)}/3.",
                _ => $"Forma vínculos con dragones: {Math.Min(3, dragonCaptures)}/3."
            };
            SetNotice($"{npc}: {progress} Vuelve conmigo cuando lo logres."); return;
        }
        string reward = SecondaryReward(data.World);
        data.CompletedMissions.Add(key); data.Coins += 30; GainExperience(40); data.Inventory.Add(reward);
        SetNotice($"{npc}: ¡Lo conseguiste! +30 créditos, 40 XP y {reward}. Gracias por salvar nuestra gente.");
    }

    private void ShowQuestOffer(string npc, string offer, string key)
    {
        string objective = data.World switch
        {
            1 => "Encuentra y abre un cofre de suministros en el bosque.",
            2 => "Derrota tres autómatas infectados en la Zona Cero.",
            3 => "Explora la mazmorra helada y recupera el módulo de datos.",
            4 => "Derrota al Titán NEXUS y abre la ruta de evacuación.",
            5 => "Rastrea y derrota tres raptores de ceniza en el valle cretáceo.",
            _ => "Derrota tres dracos de bruma alterados y protege sus nidos."
        };
        ShowOverlay("ENCARGO · " + WorldNames[data.World - 1], npc, panel =>
        {
            var brief = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                Text = offer + "\r\n\r\nOBJETIVO\r\n" + objective + "\r\n\r\nRECOMPENSA\r\n" + SecondaryReward(data.World) + " · 30 créditos · 40 XP",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12)
            };
            var reject = MakeAction("RECHAZAR", () =>
            {
                CloseOverlay();
                SetNotice($"{npc}: Entiendo. Estaré aquí si cambias de idea.");
            });
            var accept = MakeAction("ACEPTAR ENCARGO", () =>
            {
                if (!data.AcceptedMissions.Contains(key)) data.AcceptedMissions.Add(key);
                CloseOverlay();
                SetNotice($"{npc}: Encargo aceptado. El objetivo quedó anotado en tu diario.");
                UpdateHud(); canvas.Invalidate();
            });
            reject.Height = 40; accept.Height = 40;
            panel.Controls.Add(brief); panel.Controls.Add(reject); panel.Controls.Add(accept);
        });
    }

    private static string QuestNpcName(int world) => world switch
    {
        1 => "Mara Veld, guardabosques del Refugio Raíz",
        2 => "Tarek Sola, médico de la Zona Cero",
        3 => "Doctora Niva Orun, última científica de la estación",
        4 => "Kael-7, piloto de la resistencia NEXUS",
        5 => "Yara Sol, paleobióloga de la Reserva Velada",
        _ => "Eira Nhal, cuidadora de los nidos del Reino de los Dragones"
    };

    private void AdvanceWorld()
    {
        string boss = "boss-" + data.World;
        if (!data.DefeatedBosses.Contains(boss)) { SetNotice("El portal está sellado. Primero derrota al jefe dentro de la mazmorra."); return; }
        if (data.World == WorldCount)
        {
            if (!data.CompletedMissions.Contains("campaign-complete")) data.CompletedMissions.Add("campaign-complete");
            ShowOverlay("CAMPAÑA COMPLETADA · EL VÍNCULO", "El final de NEXUS", panel =>
            {
                var ending = new Label
                {
                    Dock = DockStyle.Fill,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12),
                    Text = "La anomalía se cierra sobre los volcanes. Varkuun vuelve a los cielos junto a su bandada y el Reino de los Dragones queda a salvo.\r\n\r\nSeis realidades vuelven a estar conectadas. IRIS conserva la señal y tu compañero dracónico te acompaña en las últimas exploraciones.",
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12)
                };
                panel.Controls.Add(ending);
                panel.Controls.Add(MakeAction("SEGUIR EXPLORANDO CON VARKUUN", CloseOverlay));
            });
            SetNotice("Final de campaña desbloqueado. Varkuun te acompaña por el Reino de los Dragones.");
            return;
        }
        data.CompletedMissions.Add("main-" + data.World);
        data.World++; data.X = 2; data.Y = 10; data.InDungeon = false; data.Hp = Math.Min(data.MaxHp, data.Hp + 25); DiscoverAroundPlayer();
        SetNotice("Portal activado: " + WorldNames[data.World - 1] + ". Recuperaste salud al cruzar.");
    }

    private void OpenChest(string key)
    {
        if (data.OpenedChests.Contains(key)) { SetNotice("Este cofre ya fue abierto."); return; }
        data.OpenedChests.Add(key); data.Coins += 20 + data.World * 5;
        string reward = data.World switch { 1 => "Espada de guardabosques", 2 => "Blindaje antiplaga", 3 => "Rifle criogénico", 4 => "Armadura NEXUS", 5 => "Lanza de obsidiana", _ => "Armadura de escamas dracónicas" };
        data.Inventory.Add(reward); data.Inventory.Add("Poción médica");
        if (key.StartsWith("dungeon-")) data.CompletedMissions.Add("cache-" + data.World);
        SetNotice($"Cofre abierto: {reward}, una poción y {20 + data.World * 5} créditos."); UpdateHud(); canvas.Invalidate();
    }

    private static string SecondaryReward(int world) => world switch
    {
        1 => "Botiquín de campo",
        2 => "Blindaje reforzado",
        3 => "Rifle de precisión",
        4 => "Armadura de fase",
        5 => "Lanza de obsidiana",
        _ => "Armadura de escamas dracónicas"
    };

    private string SecondaryProgress(int world)
    {
        if (data.CompletedMissions.Contains("side-" + world)) return "COMPLETADA";
        return world switch
        {
            1 => data.OpenedChests.Any(x => x.StartsWith("field-1-")) ? "1/1 cofre" : "0/1 cofres",
            2 => $"{Math.Min(3, data.ClearedEnemies.Count(x => x.StartsWith("field-2-")))}/3 robots",
            3 => data.OpenedChests.Contains("dungeon-3") ? "datos recuperados" : "cofre de mazmorra pendiente",
            4 => data.DefeatedBosses.Contains("boss-4") ? "Titán derrotado" : "Titán pendiente",
            5 => $"{Math.Min(3, data.CapturedCreatures.Count(x => x.StartsWith("dino-")))}/3 criaturas capturadas",
            _ => $"{Math.Min(3, data.CapturedCreatures.Count(x => x.StartsWith("dragon-")))}/3 dragones"
        };
    }

    private void StartBattle(bool boss, string key, string creatureId = "")
    {
        if (data.ClearedEnemies.Contains(key) || data.DefeatedBosses.Contains(key)) return;
        if (boss && data.World == 4 && data.Level < 2)
        {
            SetNotice("El Titán NEXUS recomienda nivel 2. Explora, completa encargos y vuelve cuando Iris despierte.");
            canvas.Invalidate(); return;
        }
        if (boss && data.World == 4 && !data.IrisAwake)
        {
            SetNotice("IRIS: Necesito que alcances el nivel 2 para sincronizarme contigo.");
            canvas.Invalidate(); return;
        }
        if (boss && data.World == 5 && data.Level < 3)
        {
            SetNotice("El Alfa del valle es peligroso. Se recomienda nivel 3, equipo mejorado y suministros.");
            canvas.Invalidate(); return;
        }
        if (boss && data.World == 6 && data.Level < 5)
        {
            SetNotice("Varkuun protege el nido final. Se recomienda nivel 5, armadura mejorada y energía completa.");
            canvas.Invalidate(); return;
        }
        int hp = (boss ? 85 : 34) + data.World * (boss ? 25 : 12);
        string[] bossNames = ["", "Coloso de raíces", "Némesis infectada", "Guardián criogénico", "Titán NEXUS", "Tyran, Alfa del Cráter", "Varkuun, Alfa del Umbral"];
        string[] enemyNames = ["", "Autómata de vigilancia", "Robot infectado", "Centinela de hielo", "Dron de la brecha", "Raptor de ceniza", "Draco de bruma alterado"];
        StopMovement(); battleHeroX = -2f; battleHeroZ = .6f;
        comboCount = 0; comboWindowUntil = DateTime.MinValue; attackStartedAt = DateTime.MinValue; attackEndsAt = DateTime.MinValue;
        dodgeCooldownUntil = DateTime.MinValue; dodgeInvulnerableUntil = DateTime.MinValue; dodgeStartedAt = DateTime.MinValue; dodgeEndsAt = DateTime.MinValue;
        enemy = new EnemyData { Name = !boss && !string.IsNullOrEmpty(creatureId) ? CreatureName(creatureId) : boss ? bossNames[data.World] : enemyNames[data.World], Hp = hp, MaxHp = hp, Boss = boss, Key = key, CreatureId = creatureId };
        mode = "battle"; battleActions.Visible = true; SetNotice("¡Encuentro! WASD para moverte · 1–3 para atacar/defender · 5 esquiva · 6 captura."); canvas.Invalidate();
    }

    private void BattleAction(int action)
    {
        if (enemy == null) return;
        bool enemyWasStunned = enemy.Stunned;
        guarding = false;
        if (action == 6)
        {
            if (enemy.Boss || string.IsNullOrEmpty(enemy.CreatureId)) { SetNotice("Solo puedes capturar criaturas de los mundos jurásico y dragón."); return; }
            if (enemy.Hp > enemy.MaxHp * .45f) { SetNotice("Debilítala hasta menos del 45% de salud para usar la trampa."); return; }
            int trap = data.Inventory.FindIndex(x => x.Contains("Trampa de contención"));
            if (trap < 0) { SetNotice("No tienes trampas. Revisa cofres y suministros."); return; }
            data.Inventory.RemoveAt(trap);
            int chance = Math.Clamp(78 - enemy.Hp * 35 / enemy.MaxHp, 35, 75);
            if (combatRng.Next(100) < chance)
            {
                string id = enemy.CreatureId; string name = enemy.Name; string key = enemy.Key;
                if (!data.CapturedCreatures.Contains(id)) data.CapturedCreatures.Add(id);
                if (string.IsNullOrEmpty(data.ActiveCreature)) data.ActiveCreature = id;
                data.ClearedEnemies.Add(key); StopMovement(); enemy = null; mode = "map"; battleActions.Visible = false;
                data.Coins += 8; GainExperience(20); SetNotice($"¡Capturaste a {name}! +8 créditos y 20 XP. Puedes gestionar tu acompañante en FAUNA.");
                UpdateHud(); canvas.Invalidate(); return;
            }
            SetNotice("La criatura rompió la trampa. Se consumió el dispositivo.");
        }
        else if (action == 5)
        {
            DateTime dodgeNow = DateTime.UtcNow;
            if (dodgeNow < dodgeCooldownUntil)
            {
                SetNotice($"La esquiva se recarga en {(dodgeCooldownUntil - dodgeNow).TotalSeconds:0.0}s.");
            }
            else
            {
                int dx, dy;
                if (heldMovementKeys.Count > 0 && TryGetHeldDirection(out int heldX, out int heldY)) { dx = heldX; dy = heldY; }
                else
                {
                    float awayX = battleHeroX - 2.2f, awayZ = battleHeroZ + 1f;
                    float awayLength = MathF.Sqrt(awayX * awayX + awayZ * awayZ);
                    dx = awayLength < .01f ? -1 : Math.Sign(awayX);
                    dy = awayLength < .01f ? 0 : Math.Sign(awayZ);
                }
                float length = MathF.Sqrt(dx * dx + dy * dy);
                if (length < .01f) { dx = -1; length = 1f; }
                dodgeFromX = battleHeroX; dodgeFromZ = battleHeroZ;
                battleHeroX = Math.Clamp(battleHeroX + dx / length * 2.25f, -10f, 10f);
                battleHeroZ = Math.Clamp(battleHeroZ + dy / length * 2.25f, -8f, 8f);
                dodgeToX = battleHeroX; dodgeToZ = battleHeroZ;
                lastMoveX = dx; lastMoveY = dy;
                dodgeStartedAt = dodgeNow; dodgeEndsAt = dodgeNow.AddMilliseconds(430);
                dodgeInvulnerableUntil = dodgeNow.AddMilliseconds(470);
                dodgeCooldownUntil = dodgeNow.AddMilliseconds(820);
                if (enemy.Charging)
                {
                    enemy.Charging = false; enemy.Stunned = true;
                    data.Energy = Math.Min(100, data.Energy + 12);
                    SetNotice($"¡Esquiva perfecta! {enemy.Name} queda expuesto; contraataca con 1 o 2.");
                }
                else SetNotice("¡Esquiva! Reposicionamiento rápido; encadena el ataque cuando te acerques.");
            }
            canvas.Invalidate();
        }
        else if (action == 1 || action == 2)
        {
            bool special = action == 2;
            if (special && data.Energy < 35) { SetNotice("Energía insuficiente. Golpea o defiéndete para recargar (35 requeridos)."); return; }
            DateTime attackNow = DateTime.UtcNow;
            attackKind = special ? 2 : 1;
            attackStartedAt = attackNow;
            attackEndsAt = attackNow.AddMilliseconds(special ? 610 : 440);
            battleImpactUntil = attackNow.AddMilliseconds(special ? 520 : 390);
            if (special) { comboCount = 0; comboWindowUntil = DateTime.MinValue; data.Energy -= 35; }
            else { comboCount = attackNow < comboWindowUntil ? comboCount % 3 + 1 : 1; comboWindowUntil = attackNow.AddMilliseconds(1350); data.Energy = Math.Min(100, data.Energy + 18); }
            int baseDamage = AttackPower() + (special ? AttackPower() * 3 / 2 : 0);
            if (!special) data.Energy = Math.Min(100, data.Energy + 18);
            int critChance = data.CharacterId switch { 2 => 32, 3 => 30, 4 => 18, _ => 22 };
            bool critical = combatRng.Next(100) < critChance;
            int damage = baseDamage + (data.IrisAwake ? 8 : 0);
            if (!special) damage = (int)(damage * (comboCount switch { 2 => 1.18f, 3 => 1.45f, _ => 1f }));
            if (enemy.Stunned) damage = (int)(damage * 1.35f);
            enemyHitUntil = attackNow.AddMilliseconds(280);
            if (special && data.DragonBonded && data.World == 6) damage += 25;
            if (critical) damage = (int)(damage * 1.75f);
            enemy.Hp -= damage;
            string ability = special && data.DragonBonded && data.World == 6
                ? "ATAQUE COORDINADO · VARKUUN"
                : special ? data.CharacterId switch { 2 => "SOBRECARGA IÓNICA", 3 => "RUPTURA DE FASE", 4 => "CAÑÓN DE ASALTO", _ => "CORTE DIMENSIONAL" } : "ATAQUE BÁSICO";
            SetNotice($"{(enemy.Stunned ? "GOLPE A RIVAL EXPUESTO · " : "")}{ability}{(!special && comboCount > 1 ? $" · COMBO {comboCount}/3" : "")}{(critical ? " · ¡CRÍTICO!" : "")}: {damage} de daño · Energía {data.Energy}/100.");
        }
        else if (action == 3)
        {
            guarding = true; data.Energy = Math.Min(100, data.Energy + (data.CharacterId == 1 ? 32 : 25));
            SetNotice(enemy.Charging
                ? $"¡Parada perfecta! Espera el impacto y abre una ventana de contraataque ({data.Energy}/100 energía)."
                : $"Postura defensiva: reducirás el próximo impacto y recargas energía ({data.Energy}/100).");
        }
        else if (action == 4)
        {
            int idx = data.Inventory.FindIndex(x => x.Contains("Poción") || x.Contains("Batería") || x.Contains("Botiquín"));
            if (idx < 0) { SetNotice("No tienes objetos de recuperación."); return; }
            string item = data.Inventory[idx]; data.Inventory.RemoveAt(idx); int heal = item.Contains("Botiquín") ? 45 : 30;
            data.Hp = Math.Min(data.MaxHp, data.Hp + heal);
            SetNotice($"Usaste {item} y recuperaste {heal} de salud.");
        }
        if (enemy.Hp <= 0)
        {
            var defeated = enemy; StopMovement(); enemy = null; mode = "map"; battleActions.Visible = false; data.EnemiesDefeated++;
            int credits = defeated.Boss ? 80 : 10 + data.World * 2;
            int experience = defeated.Boss ? 160 : 35 + data.World * 5;
            data.Coins += credits;
            LootReward reward = RollLootReward(defeated);
            if (defeated.Boss)
            {
                data.DefeatedBosses.Add(defeated.Key);
                data.CompletedMissions.Add("main-" + data.World);
                data.Inventory.Add(reward.Item);
                if (data.World == 6)
                {
                    data.DragonBonded = true;
                    data.Inventory.Add("Armadura de escamas dracónicas");
                }
                GainExperience(experience);
            }
            else
            {
                data.ClearedEnemies.Add(defeated.Key);
                if (!string.IsNullOrEmpty(reward.Item)) data.Inventory.Add(reward.Item);
                GainExperience(experience);
            }
            SetNotice(defeated.Boss && data.World == 6
                ? $"Varkuun deja de luchar y te acepta como aliado. ¡Vínculo dracónico formado! +{credits} créditos, {experience} XP y núcleo legendario."
                : defeated.Boss
                    ? $"¡Jefe derrotado! +{credits} créditos, {experience} XP y núcleo legendario. El portal quedó abierto."
                    : $"¡Victoria! +{credits} créditos y {experience} XP · {reward.Item}");
            UpdateHud();
            canvas.Invalidate();
            ShowLootReveal(defeated, reward, credits, experience);
        }
        else
        {
            if (enemyWasStunned)
            {
                enemy.Stunned = false;
            }
            else if (enemy.Stunned)
            {
                // Newly staggered by a well-timed dodge or parry: the player keeps initiative.
            }
            else if (DateTime.UtcNow < dodgeInvulnerableUntil)
            {
                SetNotice("El ataque enemigo pasó de largo. Aprovecha la ventana para acercarte.");
            }
            else if (enemy.Charging)
            {
                int incoming = Math.Max(12, 38 + data.World * 9 - DefensePower());
                if (guarding)
                {
                    enemy.Charging = false; enemy.Stunned = true;
                    data.Energy = Math.Min(100, data.Energy + 10);
                    SetNotice($"¡PARADA PERFECTA! No recibes daño; {enemy.Name} queda aturdido. Contraataca con 1 o 2.");
                }
                else
                {
                    data.Hp = Math.Max(0, data.Hp - incoming); enemy.Charging = false;
                    SetNotice($"¡{HeavyAttackName(data.World)}! Recibiste {incoming} de daño.");
                }
            }
            else if (combatRng.Next(100) < (enemy.Boss ? 38 : 25))
            {
                enemy.Charging = true;
                SetNotice($"{enemy.Name}: {HeavyTelegraph(data.World)} ¡Defiende (3) o esquiva (5)!");
            }
            else
            {
                int incoming = Math.Max(4, 22 + data.World * 6 - DefensePower());
                if (guarding) incoming = Math.Max(2, incoming / 3);
                data.Hp = Math.Max(0, data.Hp - incoming);
                SetNotice(guarding ? $"Bloqueaste parte del impacto; recibiste {incoming} de daño." : $"El enemigo golpea con fuerza: recibiste {incoming} de daño.");
            }
            if (data.Hp == 0)
            {
                string defeatedBy = enemy.Name;
                int lostCredits = Math.Min(data.Coins, data.Coins / 10);
                data.Coins -= lostCredits;
                data.Hp = Math.Max(35, data.MaxHp / 2);
                data.InDungeon = false; data.X = 2; data.Y = 10;
                StopMovement(); enemy = null; mode = "map"; battleActions.Visible = false;
                SetNotice($"Caíste ante {defeatedBy}. Volviste al refugio con media salud y perdiste {lostCredits} créditos.");
                ShowDefeatOverlay(defeatedBy, lostCredits);
            }
        }
        UpdateHud(); canvas.Invalidate();
    }

    private static string HeavyTelegraph(int world) => world switch
    {
        1 => "alza sus raíces para golpear el suelo.",
        2 => "prepara una embestida infecciosa.",
        3 => "acumula hielo para una descarga.",
        4 => "carga un pulso de energía.",
        5 => "se prepara para una embestida.",
        _ => "llena el pecho de fuego y despliega las alas."
    };

    private static string HeavyAttackName(int world) => world switch
    {
        1 => "GOLPE DE RAÍCES", 2 => "EMBESTIDA INFECTADA", 3 => "DESCARGA DE HIELO",
        4 => "PULSO DE ENERGÍA", 5 => "CARGA DEL ALFA", _ => "ALIENTO DE FUEGO"
    };

    private void ShowDefeatOverlay(string defeatedBy, int lostCredits)
    {
        ShowOverlay("DERROTA · REGRESO AL REFUGIO", $"{defeatedBy} te venció. La expedición continúa desde el campamento de este mundo.", panel =>
        {
            var recap = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                Text = $"Te retiraste del combate y recuperaste el aliento en el refugio.\r\n\r\nSALUD RESTAURADA · {data.Hp}/{data.MaxHp}\r\nCOSTE DE RESCATE · {lostCredits} créditos\r\n\r\nConsejo: guarda energía para defenderte cuando aparezca la alerta naranja de ataque pesado.",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12)
            };
            panel.Controls.Add(recap);
            panel.Controls.Add(MakeAction("CONTINUAR DESDE EL REFUGIO", CloseOverlay));
        });
    }

    private sealed record LootReward(string Item, string Rarity, int DropChance);

    private LootReward RollLootReward(EnemyData defeated)
    {
        if (defeated.Boss)
            return new LootReward("Núcleo de jefe [LEGENDARIO]", "LEGENDARIO", 100);

        int chance = Math.Min(82, 46 + data.World * 5 + Math.Min(12, (data.Level - 1) * 2));
        if (combatRng.Next(100) >= chance)
            return new LootReward("", "SIN BOTÍN", chance);

        int legendary = data.World >= 4 ? 2 : 1;
        int epic = 3 + data.World - 1;
        int rare = 9 + (data.World - 1) * 3;
        int uncommon = 24;
        int roll = combatRng.Next(100);
        string rarity;
        if (roll < legendary) rarity = "LEGENDARIO";
        else if (roll < legendary + epic) rarity = "ÉPICO";
        else if (roll < legendary + epic + rare) rarity = "RARO";
        else if (roll < legendary + epic + rare + uncommon) rarity = "POCO COMÚN";
        else rarity = "COMÚN";

        string[] items = rarity switch
        {
            "LEGENDARIO" => data.World switch
            {
                1 => ["Espada de la primera grieta"],
                2 => ["Blindaje de Némesis"],
                3 => ["Rifle del último invierno"],
                4 => ["Armadura del Titán"],
                _ => ["Filo del Alfa"]
            },
            "ÉPICO" => data.World switch
            {
                1 => ["Espada de savia estelar"],
                2 => ["Blindaje antiplaga"],
                3 => ["Rifle criogénico"],
                4 => ["Rifle NEXUS"],
                _ => ["Arco de tendón"]
            },
            "RARO" => data.World switch
            {
                1 => ["Espada de guardabosques"],
                2 => ["Blindaje de Némesis"],
                3 => ["Rifle criogénico"],
                4 => ["Armadura de fase"],
                _ => ["Grebas de explorador"]
            },
            "POCO COMÚN" => ["Botiquín de campo", "Batería de fase"],
            _ => ["Chatarra robótica", "Poción médica", "Fibra de bioma"]
        };
        string item = items[combatRng.Next(items.Length)] + " [" + rarity + "]";
        return new LootReward(item, rarity, chance);
    }

    private void ShowLootReveal(EnemyData defeated, LootReward reward, int credits, int experience)
    {
        Color rarityColor = reward.Rarity switch
        {
            "LEGENDARIO" => Color.FromArgb(255, 192, 76),
            "ÉPICO" => Color.FromArgb(211, 113, 255),
            "RARO" => Color.FromArgb(91, 170, 255),
            "POCO COMÚN" => Color.FromArgb(95, 224, 167),
            "COMÚN" => Color.FromArgb(205, 216, 229),
            _ => Color.FromArgb(135, 151, 170)
        };
        string subtitle = $"{defeated.Name} · +{credits} créditos · +{experience} XP · probabilidad de objeto: {reward.DropChance}%";
        ShowOverlay("SECUENCIA DE BOTÍN", subtitle, panel =>
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.Transparent };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 27));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 22));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 21));
            var emblem = new Label { Dock = DockStyle.Fill, Text = string.IsNullOrEmpty(reward.Item) ? "—" : "✦", ForeColor = rarityColor, Font = new Font("Segoe UI Symbol", 34, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            var item = new Label { Dock = DockStyle.Fill, Text = string.IsNullOrEmpty(reward.Item) ? "SIN OBJETO ESTA VEZ" : reward.Item, ForeColor = rarityColor, Font = new Font("Segoe UI", 17, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            var rarity = new Label { Dock = DockStyle.Fill, Text = string.IsNullOrEmpty(reward.Item) ? "El azar también forma parte de la expedición" : "CALIDAD " + reward.Rarity, ForeColor = rarityColor, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            var hint = new Label { Dock = DockStyle.Fill, Text = string.IsNullOrEmpty(reward.Item) ? "Sigue explorando: los enemigos reaparecen en nuevas rutas." : "Revisa el inventario y equipa armas o blindajes para mejorar sus atributos.", ForeColor = Color.FromArgb(198, 215, 234), Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleCenter };
            layout.Controls.Add(emblem, 0, 0);
            layout.Controls.Add(item, 0, 1);
            layout.Controls.Add(rarity, 0, 2);
            layout.Controls.Add(hint, 0, 3);
            panel.Controls.Add(layout);
        });
    }

    private static int GearRarityBonus(string gear) =>
        gear.Contains("[LEGENDARIO]") ? 12 :
        gear.Contains("[ÉPICO]") ? 8 :
        gear.Contains("[RARO]") ? 5 :
        gear.Contains("[POCO COMÚN]") ? 2 : 0;

    private int AttackPower() => 15 + data.Level * 3 + (data.Weapon.Contains("Rifle") ? 16 : data.Weapon.Contains("Espada") ? 12 : data.Weapon.Contains("Lanza") ? 10 : 0) + GearRarityBonus(data.Weapon) + (data.CharacterId == 4 ? 5 : data.CharacterId == 2 ? 2 : 0);
    private int DefensePower() => data.Level * 2 + (data.Armor.Contains("Blindaje") || data.Armor.Contains("Armadura") ? 12 : data.Armor.Contains("Traje") ? 8 : 3) + GearRarityBonus(data.Armor);
    private int ExperienceToNext() => data.Level * 100;
    private void GainExperience(int amount)
    {
        data.Experience += amount;
        while (data.Experience >= ExperienceToNext())
        {
            data.Experience -= ExperienceToNext(); data.Level++; data.MaxHp += 15; data.Hp = data.MaxHp;
            if (data.Level >= 2 && !data.IrisAwake)
            {
                data.IrisAwake = true;
                data.Inventory.Add("Módulo de sincronía IRIS");
                SetNotice("¡Nivel 2! IRIS despierta y se une a la expedición. Sus pulsos refuerzan tus ataques.");
            }
            else SetNotice("¡Subiste al nivel " + data.Level + "! Salud y ataque aumentados.");
        }
    }
    private void UpdateHud()
    {
        string fight = enemy == null ? "" : $"   VS {enemy.Name} · {enemy.Hp}/{enemy.MaxHp} HP";
        hud.Text = $"  {data.Explorer}   ◆ {WorldNames[data.World - 1]}   ♥ {data.Hp}/{data.MaxHp}   LV {data.Level} · {data.Experience}/{ExperienceToNext()} XP   ⚡ {data.Energy}/100   ◈ {data.Coins}   ⚔ {data.Weapon}   {(data.IrisAwake ? "◆ IRIS EN LÍNEA" : "IRIS · BLOQUEADA HASTA NIVEL 2")}{fight}";
    }
    private void SetNotice(string text) { notice = text; status.Text = "  " + text; }

    private string DiscoveryKey(int x, int y) => $"{data.World}:{x}:{y}";
    private bool IsDiscovered(int x, int y) => data.DiscoveredTiles.Contains(DiscoveryKey(x, y));
    private void DiscoverAroundPlayer()
    {
        const int radius = 5;
        for (int y = data.Y - radius; y <= data.Y + radius; y++)
            for (int x = data.X - radius; x <= data.X + radius; x++)
                if (Math.Abs(x - data.X) + Math.Abs(y - data.Y) <= radius && !IsDiscovered(x, y))
                    data.DiscoveredTiles.Add(DiscoveryKey(x, y));
    }

    private void DrawWorld(Graphics g, Rectangle bounds)
    {
        g.Clear(Color.FromArgb(15, 22, 34)); g.SmoothingMode = SmoothingMode.AntiAlias;
        if (bounds.Width < 20 || bounds.Height < 20) return;
        int tile = Math.Max(20, Math.Min(bounds.Width / 26, bounds.Height / 17));
        int visibleCols = bounds.Width / tile + 2, visibleRows = bounds.Height / tile + 2;
        int px = data.InDungeon ? data.DungeonX : data.X, py = data.InDungeon ? data.DungeonY : data.Y;
        int startX = data.InDungeon ? Math.Clamp(px - visibleCols / 2, 0, Math.Max(0, DungeonWidth - visibleCols)) : px - visibleCols / 2;
        int startY = data.InDungeon ? Math.Clamp(py - visibleRows / 2, 0, Math.Max(0, DungeonHeight - visibleRows)) : py - visibleRows / 2;
        if (data.InDungeon) { visibleCols = Math.Min(visibleCols, DungeonWidth); visibleRows = Math.Min(visibleRows, DungeonHeight); }
        int ox = (bounds.Width - visibleCols * tile) / 2, oy = (bounds.Height - visibleRows * tile) / 2;
        for (int y = startY; y < startY + visibleRows; y++) for (int x = startX; x < startX + visibleCols; x++)
        {
            char ch = data.InDungeon ? Dungeon[y][x] : GetWorldTile(data.World, x, y);
            var rect = new Rectangle(ox + (x - startX) * tile, oy + (y - startY) * tile, tile, tile);
            if (!data.InDungeon && !IsDiscovered(x, y))
            {
                using var fog = new SolidBrush(Color.FromArgb(252, 5, 10, 22));
                g.FillRectangle(fog, rect); using var edge = new Pen(Color.FromArgb(90, 29, 42, 62)); g.DrawRectangle(edge, rect);
                continue;
            }
            DrawTile(g, rect, ch, x, y);
            if (!data.InDungeon && ch == 'C' && data.OpenedChests.Contains($"field-{data.World}-{x}-{y}")) DrawGround(g, rect, data.World, x, y);
            if (!data.InDungeon && ch == 'E' && data.ClearedEnemies.Contains($"field-{data.World}-{x}-{y}")) DrawGround(g, rect, data.World, x, y);
            if (data.InDungeon && x == 10 && y == 1 && !data.OpenedChests.Contains("dungeon-" + data.World)) DrawChest(g, rect);
            if (data.InDungeon && x == 10 && y == 7 && !data.DefeatedBosses.Contains("boss-" + data.World)) DrawEnemy(g, rect, true, data.World);
            if (!data.InDungeon && ch == 'B' && !data.DefeatedBosses.Contains("guardian-" + data.World)) DrawEnemy(g, rect, true, data.World);
            if (!data.InDungeon && ch == 'E' && !data.ClearedEnemies.Contains($"field-{data.World}-{x}-{y}")) DrawEnemy(g, rect, false, data.World);
            if (!data.InDungeon && ch == 'C' && !data.OpenedChests.Contains($"field-{data.World}-{x}-{y}")) DrawChest(g, rect);
            if (!data.InDungeon && ch == 'Q') DrawQuestNpc(g, rect);
            if (!data.InDungeon && ch == 'P') DrawPortal(g, rect);
            if (data.InDungeon && x == 1 && y == 7) DrawDoor(g, rect);
        }
        int heroWidth = Math.Max(22, tile * 11 / 10), heroHeight = Math.Max(32, tile * 3 / 2);
        DrawHero(g, new Rectangle(ox + (px - startX) * tile + (tile - heroWidth) / 2, oy + (py - startY + 1) * tile - heroHeight, heroWidth, heroHeight));
        if (!data.InDungeon && data.DragonBonded && data.World == 6)
            DrawDragonSilhouette(g, new Rectangle(ox + (px - startX) * tile - tile / 3, oy + (py - startY) * tile - tile / 3, tile + tile / 2, tile), false);
        if (!data.InDungeon && data.IrisAwake)
            DrawIrisCompanion(g, new Rectangle(ox + (px - startX) * tile + tile / 2, oy + (py - startY) * tile + tile / 3, Math.Max(18, tile / 2), Math.Max(24, tile * 2 / 3)));
        using var titleFont = new Font("Segoe UI", 10, FontStyle.Bold);
        string title = data.InDungeon ? $"MAZMORRA · {WorldNames[data.World - 1]}" : $"{WorldNames[data.World - 1]} · SECTOR {px / 8 + 1}-{py / 8 + 1} · {data.DiscoveredTiles.Count(k => k.StartsWith(data.World + ":"))} ZONAS REVELADAS";
        using var titleBrush = new SolidBrush(Color.FromArgb(230, 231, 244, 255));
        g.DrawString(title, titleFont, titleBrush, 14, 12);
        if (mode == "battle") DrawBattle(g, bounds);
    }

    private void DrawTile(Graphics g, Rectangle r, char ch, int x, int y)
    {
        if (data.InDungeon)
        {
            DrawDungeonFloor(g, r, x, y);
            if (ch == '#') { using var wall = new LinearGradientBrush(r, Color.FromArgb(55, 66, 89), Color.FromArgb(25, 31, 48), LinearGradientMode.Vertical); g.FillRectangle(wall, r); using var pen = new Pen(Color.FromArgb(90, 126, 145, 166), 2); g.DrawLine(pen, r.Left, r.Top + 2, r.Right, r.Top + 2); }
            return;
        }
        DrawGround(g, r, data.World, x, y);
        if (ch == '~') { using var water = new LinearGradientBrush(r, Color.FromArgb(36, 107, 154), Color.FromArgb(25, 66, 113), LinearGradientMode.Vertical); g.FillRectangle(water, r); using var wave = new Pen(Color.FromArgb(115, 143, 221, 242), Math.Max(1, r.Width / 24)); g.DrawArc(wave, r.Left + 3, r.Top + r.Height / 3, r.Width - 7, r.Height / 3, 195, 140); }
        else if (ch == 'L') { using var lava = new LinearGradientBrush(r, Color.FromArgb(255, 166, 49), Color.FromArgb(105, 25, 12), LinearGradientMode.Vertical); g.FillRectangle(lava, r); using var crack = new Pen(Color.FromArgb(220, 255, 214, 87), Math.Max(1, r.Width / 18)); g.DrawLine(crack, r.Left + r.Width / 5, r.Top + r.Height / 2, r.Right - r.Width / 5, r.Top + r.Height / 2); }
        else if (ch == 'T') DrawTree(g, r, data.World, x, y);
        else if (ch == 'H') DrawBuilding(g, r, data.World, x, y);
        else if (ch == '#') { using var rock = new SolidBrush(Color.FromArgb(63, 75, 89)); g.FillRectangle(rock, r); using var shade = new Pen(Color.FromArgb(95, 20, 26, 36), 3); g.DrawLine(shade, r.Left + 3, r.Bottom - 5, r.Right - 5, r.Bottom - 5); }
        else if (ch == 'D') DrawDungeonGate(g, r);
        else if (ch == 'P') DrawGround(g, r, data.World, x, y);
        else if (ch == 'C') DrawGround(g, r, data.World, x, y);
        else if (ch == 'E' || ch == 'B' || ch == 'Q') DrawGround(g, r, data.World, x, y);
    }
    private static void DrawGround(Graphics g, Rectangle r, int world, int x, int y)
    {
        Color baseColor = world switch { 2 => Color.FromArgb(93, 89, 72), 3 => Color.FromArgb(133, 157, 169), 4 => Color.FromArgb(76, 83, 125), 6 => Color.FromArgb(66, 56, 55), _ => Color.FromArgb(79, 124, 77) };
        using var b = new SolidBrush(baseColor); g.FillRectangle(b, r);
        int shade = (int)(CellNoise(world, x, y) % 13);
        using var d = new SolidBrush(Color.FromArgb(20 + shade, world == 3 ? 255 : 18, world == 3 ? 255 : 31, world == 4 ? 255 : 20));
        g.FillEllipse(d, r.Left + r.Width / 5, r.Top + r.Height / 4, Math.Max(3, r.Width / 4), Math.Max(3, r.Height / 5));
    }
    private static void DrawDungeonFloor(Graphics g, Rectangle r, int x, int y)
    {
        using var floor = new SolidBrush(((x + y) % 2 == 0) ? Color.FromArgb(58, 61, 73) : Color.FromArgb(50, 54, 66)); g.FillRectangle(floor, r);
        using var seam = new Pen(Color.FromArgb(26, 10, 13, 22)); g.DrawRectangle(seam, r);
    }
    private static void DrawTree(Graphics g, Rectangle r, int world, int x, int y)
    {
        int s = r.Width; Color leaves = world == 2 ? Color.FromArgb(48, 75, 54) : world == 3 ? Color.FromArgb(65, 104, 119) : world == 4 ? Color.FromArgb(45, 59, 112) : world == 6 ? Color.FromArgb(30, 55, 54) : Color.FromArgb(42, 102, 56);
        using var shadow = new SolidBrush(Color.FromArgb(65, 7, 15, 13)); g.FillEllipse(shadow, r.Left + s / 9, r.Top + s * 3 / 5, s * 4 / 5, s / 3);
        using var trunk = new SolidBrush(Color.FromArgb(91, 64, 45)); g.FillRectangle(trunk, r.Left + s * 2 / 5, r.Top + s * 2 / 5, s / 5, s / 2);
        using var crownDark = new SolidBrush(leaves); g.FillEllipse(crownDark, r.Left + s / 10, r.Top + s / 12, s * 4 / 5, s * 3 / 4);
        using var crown = new SolidBrush(Color.FromArgb(Math.Min(255, leaves.R + 18), Math.Min(255, leaves.G + 20), Math.Min(255, leaves.B + 12))); g.FillEllipse(crown, r.Left + s / 4, r.Top + s / 8, s / 2, s / 2);
        using var glint = new SolidBrush(Color.FromArgb(95, 205, 225, 155)); g.FillEllipse(glint, r.Left + s / 3, r.Top + s / 5, s / 7, s / 9);
    }
    private static void DrawBuilding(Graphics g, Rectangle r, int world, int x, int y)
    {
        int inset = Math.Max(2, r.Width / 10); var body = Rectangle.Inflate(r, -inset, -inset);
        using var shadow = new SolidBrush(Color.FromArgb(90, 5, 8, 16)); g.FillRectangle(shadow, body.Left + 3, body.Top + 4, body.Width, body.Height);
        Color wall = world == 2 ? Color.FromArgb(117, 99, 77) : world == 3 ? Color.FromArgb(144, 165, 174) : world == 4 ? Color.FromArgb(73, 87, 143) : Color.FromArgb(160, 130, 87);
        using var wallBrush = new SolidBrush(wall); g.FillRectangle(wallBrush, body);
        Point[] roofPts = [new(body.Left - 2, body.Top + body.Height / 3), new(body.Left + body.Width / 2, body.Top - inset), new(body.Right + 2, body.Top + body.Height / 3)];
        using var roof = new SolidBrush(world == 4 ? Color.FromArgb(51, 213, 226) : world == 2 ? Color.FromArgb(70, 72, 68) : Color.FromArgb(117, 55, 54)); g.FillPolygon(roof, roofPts);
        using var door = new SolidBrush(Color.FromArgb(39, 35, 43)); g.FillRectangle(door, body.Left + body.Width * 2 / 5, body.Top + body.Height / 2, body.Width / 5, body.Height / 2);
        using var window = new SolidBrush(Color.FromArgb(173, 223, 228, 179)); g.FillRectangle(window, body.Left + body.Width / 8, body.Top + body.Height / 2, Math.Max(3, body.Width / 5), Math.Max(3, body.Height / 5));
    }
    private static void DrawDungeonGate(Graphics g, Rectangle r)
    {
        using var glow = new SolidBrush(Color.FromArgb(55, 88, 220, 255)); g.FillEllipse(glow, r.Left, r.Top, r.Width, r.Height);
        using var stone = new SolidBrush(Color.FromArgb(54, 58, 69)); g.FillRectangle(stone, r.Left + r.Width / 6, r.Top + r.Height / 6, r.Width * 2 / 3, r.Height * 5 / 6);
        using var gate = new Pen(Color.FromArgb(141, 211, 241), Math.Max(2, r.Width / 12)); g.DrawArc(gate, r.Left + r.Width / 5, r.Top + r.Height / 9, r.Width * 3 / 5, r.Height * 3 / 5, 180, 180); g.DrawLine(gate, r.Left + r.Width / 5, r.Top + r.Height / 2, r.Left + r.Width / 5, r.Bottom - 2); g.DrawLine(gate, r.Right - r.Width / 5, r.Top + r.Height / 2, r.Right - r.Width / 5, r.Bottom - 2);
    }
    private static void DrawChest(Graphics g, Rectangle r)
    {
        int w = r.Width * 3 / 5, h = r.Height * 2 / 5, x = r.Left + (r.Width - w) / 2, y = r.Top + r.Height / 3;
        using var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)); g.FillEllipse(shadow, x, y + h, w, h / 2);
        using var wood = new SolidBrush(Color.FromArgb(137, 79, 37)); g.FillRectangle(wood, x, y, w, h);
        using var lid = new SolidBrush(Color.FromArgb(190, 111, 44)); g.FillRectangle(lid, x, y - h / 4, w, h / 3);
        using var gold = new SolidBrush(Color.FromArgb(248, 208, 85)); g.FillRectangle(gold, x + w / 2 - Math.Max(2, w / 12), y + h / 3, Math.Max(4, w / 6), h / 3);
    }
    private static void DrawQuestNpc(Graphics g, Rectangle r)
    {
        using var robe = new SolidBrush(Color.FromArgb(150, 94, 212)); g.FillEllipse(robe, r.Left + r.Width / 4, r.Top + r.Height / 5, r.Width / 2, r.Height * 3 / 4);
        using var head = new SolidBrush(Color.FromArgb(229, 194, 160)); g.FillEllipse(head, r.Left + r.Width / 3, r.Top + r.Height / 10, r.Width / 3, r.Height / 3);
        using var q = new SolidBrush(Color.Gold); g.FillEllipse(q, r.Right - r.Width / 3, r.Top, Math.Max(4, r.Width / 4), Math.Max(4, r.Height / 4));
    }
    private static void DrawPortal(Graphics g, Rectangle r)
    {
        using var glow = new SolidBrush(Color.FromArgb(48, 88, 212, 255)); g.FillEllipse(glow, r.Left, r.Top, r.Width, r.Height);
        using var outer = new Pen(Color.FromArgb(117, 230, 255), Math.Max(2, r.Width / 12)); g.DrawEllipse(outer, r.Left + r.Width / 5, r.Top + r.Height / 12, r.Width * 3 / 5, r.Height * 5 / 6);
        using var inner = new SolidBrush(Color.FromArgb(80, 90, 67, 220)); g.FillEllipse(inner, r.Left + r.Width / 3, r.Top + r.Height / 4, r.Width / 3, r.Height / 2);
    }
    private static void DrawDoor(Graphics g, Rectangle r)
    {
        using var d = new SolidBrush(Color.FromArgb(145, 176, 221)); g.FillRectangle(d, r.Left + r.Width / 3, r.Top + r.Height / 5, r.Width / 3, r.Height * 3 / 5);
    }
    private void DrawHero(Graphics g, Rectangle r)
    {
        // Use a full-body sprite on the map; keep the portrait for combat panels.
        if (r.Height < 80)
        {
            DrawMapCharacter(g, r);
            return;
        }
        if (heroPortrait != null) { g.DrawImage(heroPortrait, r); return; }
        using var shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)); g.FillEllipse(shadow, r.Left, r.Bottom - r.Height / 5, r.Width, r.Height / 4);
        using var body = new SolidBrush(data.CharacterId == 2 ? Color.FromArgb(78, 185, 205) : Color.FromArgb(220, 231, 239)); g.FillEllipse(body, r.Left + r.Width / 5, r.Top + r.Height / 4, r.Width * 3 / 5, r.Height * 3 / 4);
        using var head = new SolidBrush(Color.FromArgb(227, 197, 168)); g.FillEllipse(head, r.Left + r.Width / 4, r.Top, r.Width / 2, r.Height / 3);
        using var visor = new SolidBrush(Color.FromArgb(46, 199, 242)); g.FillRectangle(visor, r.Left + r.Width / 3, r.Top + r.Height / 8, r.Width / 3, r.Height / 10);
    }

    private static void DrawIrisCompanion(Graphics g, Rectangle r)
    {
        using var glow = new SolidBrush(Color.FromArgb(45, 66, 223, 255));
        using var metal = new SolidBrush(Color.FromArgb(210, 138, 182, 206));
        using var dark = new SolidBrush(Color.FromArgb(210, 35, 69, 96));
        using var visor = new SolidBrush(Color.FromArgb(235, 67, 232, 255));
        using var labelFont = new Font("Segoe UI", Math.Max(7, r.Width / 4), FontStyle.Bold);
        using var labelBrush = new SolidBrush(Color.FromArgb(225, 170, 246, 255));
        g.FillEllipse(glow, Rectangle.Inflate(r, 3, 3));
        g.FillEllipse(metal, r.Left + r.Width / 5, r.Top, r.Width * 3 / 5, r.Height / 3);
        g.FillRectangle(visor, r.Left + r.Width / 3, r.Top + r.Height / 7, r.Width / 3, Math.Max(2, r.Height / 12));
        g.FillRectangle(dark, r.Left + r.Width / 6, r.Top + r.Height / 3, r.Width * 2 / 3, r.Height / 2);
        g.FillRectangle(metal, r.Left + r.Width / 4, r.Top + r.Height / 3, r.Width / 2, r.Height / 2);
        g.FillEllipse(visor, r.Left + r.Width / 2 - 2, r.Top + r.Height / 2, 4, 4);
        g.DrawString("IRIS", labelFont, labelBrush, r.Left - r.Width / 5, r.Top - labelFont.Height);
    }

    private void DrawMapCharacter(Graphics g, Rectangle r)
    {
        var oldMode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float sx = r.Width / 32f, sy = r.Height / 44f;
        float ox = r.Left, oy = r.Top;
        RectangleF Box(float x, float y, float w, float h) => new(ox + x * sx, oy + y * sy, Math.Max(1, w * sx), Math.Max(1, h * sy));
        using var outline = new Pen(Color.FromArgb(35, 27, 38), Math.Max(1f, sx * 1.4f));
        using var shadow = new SolidBrush(Color.FromArgb(90, 3, 8, 14));
        g.FillEllipse(shadow, Box(3, 38, 26, 5));

        if (data.CharacterId is 2 or 4)
        {
            Color metal = data.CharacterId == 2 ? Color.FromArgb(65, 177, 194) : Color.FromArgb(177, 82, 77);
            using var metalBrush = new SolidBrush(metal);
            using var darkMetal = new SolidBrush(Color.FromArgb(45, 63, 82));
            using var visor = new SolidBrush(Color.FromArgb(85, 231, 255));
            FillRoundedRectangle(g, darkMetal, Box(6, 14, 20, 23), 5 * sx);
            FillRoundedRectangle(g, metalBrush, Box(7, 17, 18, 20), 5 * sx);
            g.FillEllipse(metalBrush, Box(7, 2, 18, 17));
            g.DrawEllipse(outline, Box(7, 2, 18, 17));
            FillRoundedRectangle(g, visor, Box(10, 8, 12, 4), 2 * sx);
            FillRoundedRectangle(g, darkMetal, Box(7, 35, 8, 7), 2 * sx);
            FillRoundedRectangle(g, darkMetal, Box(18, 35, 8, 7), 2 * sx);
            using var joint = new SolidBrush(Color.FromArgb(222, 190, 102));
            g.FillEllipse(joint, Box(5, 19, 5, 7)); g.FillEllipse(joint, Box(22, 19, 5, 7));
            g.SmoothingMode = oldMode;
            return;
        }

        bool female = data.Female;
        Color hairColor = female ? Color.FromArgb(85, 42, 35) : Color.FromArgb(35, 31, 42);
        Color jacket = data.CharacterId == 3 ? Color.FromArgb(162, 51, 66) : Color.FromArgb(38, 113, 157);
        using var hair = new SolidBrush(hairColor);
        using var skin = new SolidBrush(Color.FromArgb(229, 180, 143));
        using var coat = new SolidBrush(jacket);
        using var coatShade = new SolidBrush(Color.FromArgb(25, 47, 77));
        using var shirt = new SolidBrush(Color.FromArgb(230, 236, 237));
        using var trousers = new SolidBrush(Color.FromArgb(42, 52, 70));
        using var boot = new SolidBrush(Color.FromArgb(30, 35, 46));
        using var pack = new SolidBrush(Color.FromArgb(193, 117, 51));
        using var trim = new SolidBrush(Color.FromArgb(83, 218, 226));
        using var eye = new SolidBrush(Color.FromArgb(33, 37, 48));

        FillRoundedRectangle(g, pack, Box(22, 17, 7, 16), 3 * sx); DrawRoundedRectangle(g, outline, Box(22, 17, 7, 16), 3 * sx);
        FillRoundedRectangle(g, trousers, Box(9, 30, 7, 10), 2 * sx);
        FillRoundedRectangle(g, trousers, Box(17, 30, 7, 10), 2 * sx);
        FillRoundedRectangle(g, boot, Box(7, 38, 10, 4), 2 * sx);
        FillRoundedRectangle(g, boot, Box(16, 38, 11, 4), 2 * sx);
        DrawRoundedRectangle(g, outline, Box(9, 30, 7, 10), 2 * sx);
        DrawRoundedRectangle(g, outline, Box(17, 30, 7, 10), 2 * sx);
        FillRoundedRectangle(g, coatShade, Box(4, 18, 7, 15), 3 * sx);
        FillRoundedRectangle(g, coatShade, Box(21, 18, 7, 15), 3 * sx);
        g.FillEllipse(skin, Box(4, 29, 7, 6)); g.FillEllipse(skin, Box(21, 29, 7, 6));
        FillRoundedRectangle(g, skin, Box(13, 14, 7, 6), 2 * sx);
        g.FillPolygon(coat, new[] { new PointF(ox + 10 * sx, oy + 18 * sy), new PointF(ox + 22 * sx, oy + 18 * sy), new PointF(ox + 25 * sx, oy + 31 * sy), new PointF(ox + 7 * sx, oy + 31 * sy) });
        g.DrawLine(outline, ox + 10 * sx, oy + 19 * sy, ox + 8 * sx, oy + 30 * sy);
        g.DrawLine(outline, ox + 22 * sx, oy + 19 * sy, ox + 24 * sx, oy + 30 * sy);
        g.FillPolygon(shirt, new[] { new PointF(ox + 14 * sx, oy + 19 * sy), new PointF(ox + 18 * sx, oy + 19 * sy), new PointF(ox + 19 * sx, oy + 30 * sy), new PointF(ox + 13 * sx, oy + 30 * sy) });
        FillRoundedRectangle(g, trim, Box(15, 21, 2, 7), sx);
        g.DrawLine(outline, ox + 10 * sx, oy + 30 * sy, ox + 22 * sx, oy + 30 * sy);
        g.FillEllipse(skin, Box(9, 2, 14, 16));
        g.DrawEllipse(outline, Box(9, 2, 14, 16));
        g.FillEllipse(hair, Box(8, 0, 16, 10));
        g.FillPolygon(hair, new[] { new PointF(ox + 9 * sx, oy + 5 * sy), new PointF(ox + 16 * sx, oy + 2 * sy), new PointF(ox + 14 * sx, oy + 8 * sy), new PointF(ox + 10 * sx, oy + 9 * sy) });
        if (female) g.FillEllipse(hair, Box(20, 6, 5, 14));
        g.FillEllipse(eye, Box(12, 9, 1.8f, 2)); g.FillEllipse(eye, Box(19, 9, 1.8f, 2));
        g.DrawLine(outline, ox + 14 * sx, oy + 14 * sy, ox + 17 * sx, oy + 14 * sy);
        FillRoundedRectangle(g, trim, Box(10, 3, 12, 2), sx);
        using var badge = new SolidBrush(Color.FromArgb(247, 204, 85));
        g.FillEllipse(badge, Box(20, 23, 3, 3));
        g.SmoothingMode = oldMode;
    }

    private static GraphicsPath RoundedPath(RectangleF rect, float radius)
    {
        float d = Math.Max(1, Math.Min(radius * 2, Math.Min(rect.Width, rect.Height)));
        var path = new GraphicsPath();
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void FillRoundedRectangle(Graphics g, Brush brush, RectangleF rect, float radius)
    {
        using var path = RoundedPath(rect, radius);
        g.FillPath(brush, path);
    }

    private static void DrawRoundedRectangle(Graphics g, Pen pen, RectangleF rect, float radius)
    {
        using var path = RoundedPath(rect, radius);
        g.DrawPath(pen, path);
    }
    private static void DrawEnemy(Graphics g, Rectangle r, bool boss, int world)
    {
        if (world == 6)
        {
            DrawDragonSilhouette(g, r, boss);
            if (boss) { using var bossFont = new Font("Segoe UI", Math.Max(8, r.Width / 7), FontStyle.Bold); using var gold = new SolidBrush(Color.Gold); g.DrawString("ALFA", bossFont, gold, r.Left, r.Top); }
            return;
        }
        int pad = boss ? 7 : 12; var body = Rectangle.Inflate(r, -pad, -pad);
        using var shadow = new SolidBrush(Color.FromArgb(75, 0, 0, 0)); g.FillEllipse(shadow, body.Left, body.Bottom - 3, body.Width, Math.Max(3, body.Height / 4));
        using var armor = new SolidBrush(boss ? Color.FromArgb(138, 45, 63) : Color.FromArgb(74, 126, 101)); g.FillEllipse(armor, body);
        using var head = new SolidBrush(boss ? Color.FromArgb(182, 61, 71) : Color.FromArgb(101, 150, 109)); g.FillEllipse(head, body.Left + body.Width / 5, body.Top - body.Height / 8, body.Width * 3 / 5, body.Height / 2);
        using var eye = new SolidBrush(Color.FromArgb(255, 225, 90)); g.FillEllipse(eye, body.Left + body.Width / 3, body.Top + body.Height / 5, Math.Max(3, body.Width / 7), Math.Max(3, body.Height / 10)); g.FillEllipse(eye, body.Left + body.Width * 3 / 5, body.Top + body.Height / 5, Math.Max(3, body.Width / 7), Math.Max(3, body.Height / 10));
        if (boss) { using var bossFont = new Font("Segoe UI", Math.Max(8, r.Width / 7), FontStyle.Bold); using var gold = new SolidBrush(Color.Gold); g.DrawString("BOSS", bossFont, gold, r.Left, r.Top); }
    }

    private static void DrawDragonSilhouette(Graphics g, Rectangle r, bool alpha)
    {
        var old = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float sx = r.Width / 100f, sy = r.Height / 100f;
        float cx = r.Left + r.Width * .50f, cy = r.Top + r.Height * .57f;
        PointF P(float x, float y) => new(r.Left + x * sx, r.Top + y * sy);
        using var wing = new SolidBrush(alpha ? Color.FromArgb(32, 43, 63) : Color.FromArgb(35, 71, 78));
        using var body = new SolidBrush(alpha ? Color.FromArgb(26, 42, 62) : Color.FromArgb(36, 91, 101));
        using var highlight = new SolidBrush(alpha ? Color.FromArgb(80, 114, 150) : Color.FromArgb(83, 157, 164));
        using var eye = new SolidBrush(Color.FromArgb(255, 224, 112));
        using var line = new Pen(Color.FromArgb(180, 14, 25, 38), Math.Max(1f, sx * 2f));
        g.FillPolygon(wing, [P(47, 49), P(15, 13), P(31, 48), P(5, 29), P(25, 62)]);
        g.FillPolygon(wing, [P(53, 49), P(85, 13), P(69, 48), P(95, 29), P(75, 62)]);
        g.DrawLines(line, [P(47, 49), P(15, 13), P(31, 48), P(5, 29)]);
        g.DrawLines(line, [P(53, 49), P(85, 13), P(69, 48), P(95, 29)]);
        g.FillPolygon(body, [P(34, 60), P(18, 76), P(4, 83), P(21, 81), P(42, 69)]);
        g.FillEllipse(body, new RectangleF(cx - 20 * sx, cy - 13 * sy, 42 * sx, 27 * sy));
        g.FillEllipse(highlight, new RectangleF(cx - 7 * sx, cy - 4 * sy, 20 * sx, 11 * sy));
        g.FillEllipse(body, new RectangleF(cx + 13 * sx, cy - 23 * sy, 21 * sx, 21 * sy));
        g.FillPolygon(body, [P(72, 34), P(85, 40), P(72, 44)]);
        g.FillPolygon(body, [P(68, 29), P(65, 17), P(76, 30)]);
        g.FillPolygon(body, [P(77, 30), P(83, 20), P(83, 34)]);
        g.FillEllipse(eye, new RectangleF(r.Left + 78 * sx, r.Top + 30 * sy, Math.Max(2, 4 * sx), Math.Max(2, 4 * sy)));
        g.DrawLine(line, P(38, 67), P(34, 84));
        g.DrawLine(line, P(57, 67), P(61, 84));
        g.SmoothingMode = old;
    }
    private void DrawBattle(Graphics g, Rectangle b)
    {
        int floorY = b.Height * 2 / 3;
        using (var sky = new LinearGradientBrush(b, Color.FromArgb(11, 25, 57), Color.FromArgb(41, 23, 69), LinearGradientMode.Vertical)) g.FillRectangle(sky, b);
        using (var skylineGlow = new SolidBrush(Color.FromArgb(45, 36, 186, 226))) g.FillEllipse(skylineGlow, b.Width / 2 - b.Width / 3, floorY - b.Height / 2, b.Width * 2 / 3, b.Height / 2);

        // Night city arena with lit windows and a glowing horizon, inspired by the reference clip.
        var skyline = new[] { (0.02f, .37f, .13f), (.17f, .30f, .11f), (.31f, .40f, .10f), (.43f, .24f, .12f), (.58f, .34f, .10f), (.72f, .28f, .12f), (.87f, .38f, .13f) };
        foreach (var building in skyline)
        {
            int x = (int)(b.Width * building.Item1), w = (int)(b.Width * building.Item3), h = (int)(b.Height * building.Item2);
            var tower = new Rectangle(x, floorY - h, w, h);
            using var facade = new LinearGradientBrush(tower, Color.FromArgb(56, 89, 143), Color.FromArgb(12, 25, 52), LinearGradientMode.Vertical);
            g.FillRectangle(facade, tower);
            using var edge = new Pen(Color.FromArgb(100, 108, 197, 232), Math.Max(1, b.Width / 900)); g.DrawLine(edge, x + 4, floorY - h, x + 4, floorY);
            using var window = new SolidBrush(Color.FromArgb(105, 93, 201, 240));
            for (int wy = floorY - h + 12; wy < floorY - 8; wy += Math.Max(12, b.Height / 22))
                for (int wx = x + 12; wx < x + w - 7; wx += Math.Max(12, b.Width / 70)) g.FillRectangle(window, wx, wy, 4, 6);
        }
        using (var horizon = new Pen(Color.FromArgb(155, 57, 223, 244), Math.Max(2, b.Width / 500))) g.DrawLine(horizon, 0, floorY, b.Width, floorY);
        using (var floor = new LinearGradientBrush(new Rectangle(0, floorY, b.Width, b.Height - floorY), Color.FromArgb(29, 77, 116), Color.FromArgb(7, 13, 29), LinearGradientMode.Vertical)) g.FillRectangle(floor, 0, floorY, b.Width, b.Height - floorY);
        using (var grid = new Pen(Color.FromArgb(66, 90, 215, 245), 1))
        {
            for (int i = 1; i <= 7; i++) { int y = floorY + i * (b.Height - floorY) / 8; g.DrawLine(grid, 0, y, b.Width, y); }
            for (int i = 0; i <= 12; i++) { int x = i * b.Width / 12; g.DrawLine(grid, b.Width / 2, floorY, x, b.Bottom); }
        }

        int heroX = b.Width * 29 / 100, enemyX = b.Width * 72 / 100;
        int spriteHeight = Math.Clamp(b.Height / 4, 86, 142), spriteWidth = spriteHeight * 3 / 4;
        int spriteY = floorY - spriteHeight + Math.Max(2, b.Height / 100);
        using (var shadow = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
        {
            g.FillEllipse(shadow, heroX - spriteWidth / 2, floorY - 7, spriteWidth, 15);
            g.FillEllipse(shadow, enemyX - spriteWidth / 2, floorY - 7, spriteWidth, 15);
        }
        DrawMapCharacter(g, new Rectangle(heroX - spriteWidth / 2, spriteY, spriteWidth, spriteHeight));
        DrawBattleEnemy(g, new Rectangle(enemyX - spriteWidth / 2, spriteY, spriteWidth, spriteHeight), enemy.Boss, data.World);
        if (data.IrisAwake) DrawIrisCompanion(g, new Rectangle(heroX + spriteWidth / 2 - 5, floorY - spriteHeight * 2 / 3, spriteWidth / 2, spriteHeight * 2 / 3));
        if (data.DragonBonded && data.World == 6) DrawDragonSilhouette(g, new Rectangle(heroX - spriteWidth / 2, spriteY + 8, spriteWidth / 2, spriteHeight / 2), false);

        if (DateTime.UtcNow < battleImpactUntil)
        {
            float phase = (Environment.TickCount % 360) / 360f;
            int impactX = enemyX, impactY = spriteY + spriteHeight / 2;
            using var beam = new Pen(Color.FromArgb(185, 111, 239, 255), Math.Max(4, b.Width / 180));
            using var core = new Pen(Color.FromArgb(235, 255, 255, 224), Math.Max(2, b.Width / 360));
            g.DrawLine(beam, heroX + spriteWidth / 3, impactY + 16, impactX - spriteWidth / 4, impactY - 8);
            g.DrawLine(core, heroX + spriteWidth / 3, impactY + 16, impactX - spriteWidth / 4, impactY - 8);
            using var ring = new Pen(Color.FromArgb(190, 76, 225, 255), 3);
            int radius = (int)(18 + phase * 30); g.DrawEllipse(ring, impactX - radius, impactY - radius, radius * 2, radius * 2);
            for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4 + phase; int sx = impactX + (int)(Math.Cos(a) * (radius + 8)), sy = impactY + (int)(Math.Sin(a) * (radius + 8)); g.FillEllipse(Brushes.LightCyan, sx, sy, 4, 4); }
        }

        using var title = new Font("Segoe UI", Math.Clamp(b.Width / 58f, 16f, 26f), FontStyle.Bold);
        using var label = new Font("Segoe UI", Math.Clamp(b.Width / 105f, 10f, 15f), FontStyle.Bold);
        using var small = new Font("Segoe UI", Math.Clamp(b.Width / 135f, 9f, 12f));
        using var white = new SolidBrush(Color.White); using var cyan = new SolidBrush(Color.FromArgb(133, 236, 255));
        g.DrawString(enemy.Boss ? "DUELO DE GUARDIÁN" : "ENCUENTRO HOSTIL", title, cyan, 24, 18);
        g.DrawString("ARENA NEXUS   //   " + WorldNames[data.World - 1], small, white, 28, 22 + title.Height);
        DrawBattleHealth(g, 28, 96, Math.Min(b.Width / 3, 330), data.Hp, data.MaxHp, data.Explorer, Color.FromArgb(66, 224, 173), label, small);
        DrawBattleHealth(g, b.Width - Math.Min(b.Width / 3, 330) - 28, 96, Math.Min(b.Width / 3, 330), enemy.Hp, enemy.MaxHp, enemy.Name, Color.FromArgb(255, 91, 117), label, small);
        if (data.IrisAwake) g.DrawString("IRIS · APOYO ACTIVO  +8 DAÑO", small, cyan, 28, 136);
        var energyBar = new Rectangle(28, 162, 230, 10);
        using (var energyBack = new SolidBrush(Color.FromArgb(180, 12, 18, 35))) g.FillRectangle(energyBack, energyBar);
        using (var energyFill = new SolidBrush(Color.FromArgb(80, 215, 255))) g.FillRectangle(energyFill, energyBar.Left, energyBar.Top, energyBar.Width * data.Energy / 100, energyBar.Height);
        g.DrawString($"ENERGÍA {data.Energy}/100 · ESPECIAL 35", small, cyan, 28, 174);
        if (enemy.Charging)
        {
            using var warning = new SolidBrush(Color.FromArgb(245, 255, 172, 87));
            g.DrawString($"⚠ {HeavyAttackName(data.World)} · DEFENDER (3) / ESQUIVAR (5)", label, warning, b.Width / 2 - 190, b.Height / 2 - 25);
        }
        else if (enemy.Stunned) g.DrawString("RIVAL EXPUESTO · TU SIGUIENTE ATAQUE HACE MÁS DAÑO", label, cyan, b.Width / 2 - 190, b.Height / 2 - 25);
        DrawBattleActionButtons(g, b, label, small);
    }

    private void HandleCanvasClick(Point point, Rectangle bounds)
    {
        if (mode != "battle") return;
        int gap = 8, buttonWidth = Math.Min(176, (bounds.Width - 56 - gap * 4) / 5), total = buttonWidth * 5 + gap * 4;
        int left = (bounds.Width - total) / 2, top = bounds.Height - 76;
        for (int i = 0; i < 5; i++)
            if (new Rectangle(left + i * (buttonWidth + gap), top, buttonWidth, 58).Contains(point)) { BattleAction(i + 1); return; }
    }

    private void DrawBattleActionButtons(Graphics g, Rectangle bounds, Font label, Font small)
    {
        int gap = 8, buttonWidth = Math.Min(176, (bounds.Width - 56 - gap * 4) / 5), total = buttonWidth * 5 + gap * 4;
        int left = (bounds.Width - total) / 2, top = bounds.Height - 76;
        string[] titles = ["1  ATAQUE", "2  ESPECIAL", "3  DEFENSA", "4  OBJETO", enemy.Charging ? "5  ESQUIVAR" : "5  HUIR"];
        string[] subtitles = [data.Weapon, $"35 energía · crítico {CriticalChance()}%", "Parada perfecta si carga", "Botiquín / poción", enemy.Charging ? "84% · expone al rival" : enemy.Boss ? "Esquiva al cargar" : "70% de escape"];
        for (int i = 0; i < 5; i++)
        {
            var rect = new Rectangle(left + i * (buttonWidth + gap), top, buttonWidth, 58);
            Color accent = i switch { 0 => Color.FromArgb(83, 41, 168), 1 => Color.FromArgb(139, 47, 106), 2 => Color.FromArgb(33, 109, 99), _ => Color.FromArgb(24, 45, 78) };
            using var fill = new LinearGradientBrush(rect, accent, Color.FromArgb(13, 25, 48), LinearGradientMode.Vertical);
            using var border = new Pen(i < 3 ? Color.FromArgb(140, 122, 229, 255) : Color.FromArgb(95, 102, 160, 205), 1.3f);
            FillRoundedRectangle(g, fill, rect, 9); DrawRoundedRectangle(g, border, rect, 9);
            using var white = new SolidBrush(Color.White); using var muted = new SolidBrush(Color.FromArgb(177, 205, 225));
            g.DrawString(titles[i], label, white, rect.Left + 12, rect.Top + 7);
            g.DrawString(subtitles[i], small, muted, rect.Left + 12, rect.Top + 31);
        }
    }

    private int CriticalChance() => data.CharacterId switch { 2 => 32, 3 => 30, 4 => 18, _ => 22 };

    private static void DrawBattleHealth(Graphics g, int x, int y, int width, int hp, int maxHp, string name, Color fill, Font label, Font small)
    {
        using var text = new SolidBrush(Color.White); using var muted = new SolidBrush(Color.FromArgb(183, 208, 226));
        g.DrawString(name.ToUpperInvariant(), label, text, x, y - label.Height - 4);
        var bar = new Rectangle(x, y, width, 15);
        using var back = new SolidBrush(Color.FromArgb(188, 12, 18, 35)); g.FillRectangle(back, bar);
        int fillWidth = (int)((bar.Width - 2) * Math.Clamp(hp / (float)Math.Max(1, maxHp), 0, 1));
        if (fillWidth > 0) { using var brush = new LinearGradientBrush(new Rectangle(bar.Left + 1, bar.Top + 1, Math.Max(1, fillWidth), bar.Height - 2), fill, Color.FromArgb(230, fill), LinearGradientMode.Horizontal); g.FillRectangle(brush, bar.Left + 1, bar.Top + 1, fillWidth, bar.Height - 2); }
        using var border = new Pen(Color.FromArgb(155, 140, 215, 245)); g.DrawRectangle(border, bar);
        g.DrawString($"{hp} / {maxHp} HP", small, muted, x, y + 17);
    }

    private static void DrawBattleEnemy(Graphics g, Rectangle r, bool boss, int world)
    {
        if (world == 6)
        {
            DrawDragonSilhouette(g, r, boss);
            return;
        }
        var old = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None;
        using var metal = new SolidBrush(boss ? Color.FromArgb(154, 49, 86) : Color.FromArgb(81, 142, 151));
        using var shade = new SolidBrush(boss ? Color.FromArgb(70, 26, 56) : Color.FromArgb(35, 63, 83));
        using var light = new SolidBrush(boss ? Color.FromArgb(255, 111, 112) : Color.FromArgb(139, 215, 220));
        using var eye = new SolidBrush(Color.FromArgb(255, 239, 123));
        int s = Math.Max(4, r.Width / 11), cx = r.Left + r.Width / 2;
        g.FillRectangle(shade, cx - 3 * s, r.Top + 5 * s, 6 * s, 9 * s);
        g.FillRectangle(metal, cx - 2 * s, r.Top + 3 * s, 4 * s, 8 * s);
        g.FillRectangle(shade, cx - 3 * s, r.Top + s, 6 * s, 5 * s);
        g.FillRectangle(light, cx - 2 * s, r.Top + 2 * s, 4 * s, 2 * s);
        g.FillRectangle(eye, cx - s, r.Top + 3 * s, 2 * s, Math.Max(2, s / 2));
        g.FillRectangle(metal, cx - 4 * s, r.Top + 6 * s, s, 6 * s);
        g.FillRectangle(metal, cx + 3 * s, r.Top + 6 * s, s, 6 * s);
        g.FillRectangle(shade, cx - 2 * s, r.Top + 13 * s, 2 * s, 4 * s);
        g.FillRectangle(shade, cx + s, r.Top + 13 * s, 2 * s, 4 * s);
        if (boss) { g.FillRectangle(light, cx - 4 * s, r.Top, 2 * s, 3 * s); g.FillRectangle(light, cx + 2 * s, r.Top, 2 * s, 3 * s); }
        g.SmoothingMode = old;
    }

    // Deterministic coordinate-based terrain: no map edges, and a region
    // regenerates identically whenever a saved explorer returns to it.
    internal static char GetWorldTile(int world, int x, int y)
    {
        uint noise = CellNoise(world, x, y);
        int terrain = (int)(noise % 100);
        char tile = world switch
        {
            1 => terrain < 9 ? 'T' : RiverAt(x, y) ? '~' : '.',
            2 => terrain < 11 ? 'H' : terrain < 19 ? '#' : '.',
            3 => terrain < 13 ? '~' : terrain < 20 ? '#' : '.',
            5 => terrain < 10 ? 'T' : terrain < 13 ? '#' : '.',
            6 => terrain < 8 ? '~' : terrain < 14 ? '#' : terrain < 20 ? 'L' : terrain < 28 ? 'T' : '.',
            _ => terrain < 16 ? '#' : '.'
        };

        // Each 32x32 region owns stable encounter and cache coordinates.
        int cx = FloorDiv(x, 32), cy = FloorDiv(y, 32);
        uint region = CellNoise(world * 13, cx, cy);
        int localX = PositiveMod(x, 32), localY = PositiveMod(y, 32);
        int enemyX = 2 + (int)(region % 27), enemyY = 2 + (int)((region >> 8) % 27);
        int cacheX = 2 + (int)((region >> 16) % 27), cacheY = 2 + (int)((region >> 24) % 27);
        if (localX == enemyX && localY == enemyY && (region & 3) != 0) tile = 'E';
        else if (localX == cacheX && localY == cacheY && (region & 3) == 0) tile = 'C';

        // Handcrafted landmarks anchor the opening chapter near the refuge.
        if (y == 10 && x is >= 2 and <= 28) tile = '.';
        if (x == 7 && y is >= 7 and <= 13) tile = '.';
        if (x == 21 && y is >= 4 and <= 15) tile = '.';
        if (x is >= 8 and <= 21 && y == 10) tile = '.';
        if (x is >= 21 and <= 28 && y == 10) tile = '.';
        if (x == 6 && y == 9) tile = 'Q';
        if (x == 8 && y == 10) tile = 'D';
        if ((x == 12 && y == 5) || (x == 35 && y == 20) || (x == 51 && y == 6)) tile = 'C';
        if ((x == 18 && y == 5) || (x == 12 && y == 14) || (x == 44 && y == 27)) tile = 'E';
        if (x == 28 && y == 10) tile = 'P';
        if (x == 22 && y == 15) tile = 'B';
        if (x == 49 && y == 31) tile = 'Q';
        return tile;
    }

    private static bool RiverAt(int x, int y) => Math.Abs(PositiveMod(y - x / 9, 83) - 41) <= 1;
    private static int FloorDiv(int value, int divisor) => (int)Math.Floor(value / (double)divisor);
    private static int PositiveMod(int value, int divisor) => (value % divisor + divisor) % divisor;
    internal static uint CellNoise(int world, int x, int y)
    {
        unchecked
        {
            uint h = (uint)world * 0x9E3779B9u ^ (uint)x * 0x85EBCA6Bu ^ (uint)y * 0xC2B2AE35u;
            h ^= h >> 16; h *= 0x7FEB352Du; h ^= h >> 15; h *= 0x846CA68Bu; h ^= h >> 16;
            return h;
        }
    }
    protected override void Dispose(bool disposing) { if (disposing) { StopMovement(); movementTimer.Dispose(); heroPortrait?.Dispose(); } base.Dispose(disposing); }
}

