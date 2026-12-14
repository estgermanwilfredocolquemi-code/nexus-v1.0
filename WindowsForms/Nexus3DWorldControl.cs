using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NexusWinForms;

/// <summary>Native Windows OpenGL scene for the NEXUS third-person adventure.</summary>
internal sealed class Nexus3DWorldControl : Control
{
    private const uint PfdDrawToWindow = 0x00000004, PfdSupportOpenGl = 0x00000020, PfdDoubleBuffer = 0x00000001;
    private const uint ColorBufferBit = 0x00004000, DepthBufferBit = 0x00000100;
    private const uint DepthTest = 0x0B71, Lighting = 0x0B50, Light0 = 0x4000, ColorMaterial = 0x0B57;
    private const uint Fog = 0x0B60, CullFace = 0x0B44, Back = 0x0405, FrontAndBack = 0x0408, AmbientAndDiffuse = 0x1602;
    private const uint Projection = 0x1701, ModelView = 0x1700, Quads = 0x0007, QuadStrip = 0x0008, Triangles = 0x0004, Lines = 0x0001;
    private const uint Smooth = 0x1D01, FogMode = 0x0B65, FogDensity = 0x0B62, FogColor = 0x0B66, Exp2 = 0x0801;
    private const uint Texture2D = 0x0DE1, TextureMinFilter = 0x2801, TextureMagFilter = 0x2800, TextureWrapS = 0x2802, TextureWrapT = 0x2803;
    private const int Linear = 0x2601, Repeat = 0x2901;
    private const uint Rgba = 0x1908, UnsignedByte = 0x1401;
    private const uint UnpackAlignment = 0x0CF5;
    private const uint TextureEnvironment = 0x2300, TextureEnvironmentMode = 0x2200, Modulate = 0x2100;
    private const int TextureSize = 128;
    private readonly uint[] groundTextures = new uint[6];
    private readonly AdventureGameControl owner;
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer frameTimer = new() { Interval = 16 };
    private IntPtr dc, context;
    private bool ready;
    private float visualX, visualY;
    private bool visualPositionReady;
    private static bool drawCharacterInk;

    [StructLayout(LayoutKind.Sequential)]
    private struct PixelFormatDescriptor
    {
        public ushort Size, Version;
        public uint Flags;
        public byte PixelType, ColorBits, RedBits, RedShift, GreenBits, GreenShift, BlueBits, BlueShift, AlphaBits, AlphaShift;
        public byte AccumBits, AccumRedBits, AccumGreenBits, AccumBlueBits, AccumAlphaBits, DepthBits, StencilBits, AuxBuffers, LayerType, Reserved;
        public uint LayerMask, VisibleMask, DamageMask;
    }

    [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll", SetLastError = true)] private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    [DllImport("gdi32.dll", SetLastError = true)] private static extern int ChoosePixelFormat(IntPtr hdc, ref PixelFormatDescriptor descriptor);
    [DllImport("gdi32.dll", SetLastError = true)] private static extern bool SetPixelFormat(IntPtr hdc, int format, ref PixelFormatDescriptor descriptor);
    [DllImport("gdi32.dll", SetLastError = true)] private static extern bool SwapBuffers(IntPtr hdc);
    [DllImport("opengl32.dll", SetLastError = true)] private static extern IntPtr wglCreateContext(IntPtr hdc);
    [DllImport("opengl32.dll", SetLastError = true)] private static extern bool wglMakeCurrent(IntPtr hdc, IntPtr hglrc);
    [DllImport("opengl32.dll", SetLastError = true)] private static extern bool wglDeleteContext(IntPtr hglrc);

    [DllImport("opengl32.dll")] private static extern void glViewport(int x, int y, int width, int height);
    [DllImport("opengl32.dll")] private static extern void glClearColor(float r, float g, float b, float a);
    [DllImport("opengl32.dll")] private static extern void glClear(uint mask);
    [DllImport("opengl32.dll")] private static extern void glEnable(uint cap);
    [DllImport("opengl32.dll")] private static extern void glDisable(uint cap);
    [DllImport("opengl32.dll")] private static extern void glShadeModel(uint mode);
    [DllImport("opengl32.dll")] private static extern void glMatrixMode(uint mode);
    [DllImport("opengl32.dll")] private static extern void glLoadIdentity();
    [DllImport("opengl32.dll")] private static extern void glFrustum(double left, double right, double bottom, double top, double near, double far);
    [DllImport("opengl32.dll")] private static extern void glTranslatef(float x, float y, float z);
    [DllImport("opengl32.dll")] private static extern void glRotatef(float angle, float x, float y, float z);
    [DllImport("opengl32.dll")] private static extern void glScalef(float x, float y, float z);
    [DllImport("opengl32.dll")] private static extern void glPushMatrix();
    [DllImport("opengl32.dll")] private static extern void glPopMatrix();
    [DllImport("opengl32.dll")] private static extern void glBegin(uint mode);
    [DllImport("opengl32.dll")] private static extern void glEnd();
    [DllImport("opengl32.dll")] private static extern void glColor3f(float r, float g, float b);
    [DllImport("opengl32.dll")] private static extern void glNormal3f(float x, float y, float z);
    [DllImport("opengl32.dll")] private static extern void glVertex3f(float x, float y, float z);
    [DllImport("opengl32.dll")] private static extern void glColorMaterial(uint face, uint mode);
    [DllImport("opengl32.dll")] private static extern void glLightfv(uint light, uint pname, [In] float[] values);
    [DllImport("opengl32.dll")] private static extern void glFogi(uint pname, int value);
    [DllImport("opengl32.dll")] private static extern void glFogf(uint pname, float value);
    [DllImport("opengl32.dll")] private static extern void glFogfv(uint pname, [In] float[] values);
    [DllImport("opengl32.dll")] private static extern void glGenTextures(int count, [Out] uint[] textures);
    [DllImport("opengl32.dll")] private static extern void glDeleteTextures(int count, [In] uint[] textures);
    [DllImport("opengl32.dll")] private static extern void glBindTexture(uint target, uint texture);
    [DllImport("opengl32.dll")] private static extern void glTexParameteri(uint target, uint parameter, int value);
    [DllImport("opengl32.dll")] private static extern void glTexEnvi(uint target, uint parameter, int value);
    [DllImport("opengl32.dll")] private static extern void glTexImage2D(uint target, int level, int internalFormat, int width, int height, int border, uint format, uint type, IntPtr pixels);
    [DllImport("opengl32.dll")] private static extern void glTexCoord2f(float s, float t);
    [DllImport("opengl32.dll")] private static extern void glPixelStorei(uint parameter, int value);

    internal Nexus3DWorldControl(AdventureGameControl owner)
    {
        this.owner = owner;
        Dock = DockStyle.Fill;
        TabStop = true;
        BackColor = Color.FromArgb(10, 17, 26);
        SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
        frameTimer.Tick += (_, _) => Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            dc = GetDC(Handle);
            var pfd = new PixelFormatDescriptor { Size = (ushort)Marshal.SizeOf<PixelFormatDescriptor>(), Version = 1, Flags = PfdDrawToWindow | PfdSupportOpenGl | PfdDoubleBuffer, PixelType = 0, ColorBits = 32, DepthBits = 24, LayerType = 0 };
            int format = ChoosePixelFormat(dc, ref pfd);
            if (format == 0 || !SetPixelFormat(dc, format, ref pfd)) throw new InvalidOperationException("Windows no pudo crear el formato de pantalla OpenGL.");
            context = wglCreateContext(dc);
            if (context == IntPtr.Zero || !wglMakeCurrent(dc, context)) throw new InvalidOperationException("No se pudo iniciar el contexto gráfico 3D.");
            glEnable(DepthTest); glEnable(Lighting); glEnable(Light0); glEnable(ColorMaterial); glDisable(CullFace);
            glShadeModel(Smooth); glColorMaterial(FrontAndBack, AmbientAndDiffuse);
            glLightfv(Light0, 0x1200, [0.42f, 0.44f, 0.48f, 1f]);
            glLightfv(Light0, 0x1201, [0.9f, 0.88f, 0.82f, 1f]);
            glLightfv(Light0, 0x1203, [-0.35f, 0.8f, 0.3f, 0f]);
            CreateGroundTextures();
            glEnable(Fog); glFogi(FogMode, (int)Exp2); glFogf(FogDensity, 0.018f);
            glViewport(0, 0, Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));
            frameTimer.Start(); ready = true;
        }
        catch (Exception ex)
        {
            ready = false;
            Tag = "3D_ERROR:" + ex.Message;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (!ready || dc == IntPtr.Zero) return;
        wglMakeCurrent(dc, context);
        glViewport(0, 0, Math.Max(1, ClientSize.Width), Math.Max(1, ClientSize.Height));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!ready)
        {
            e.Graphics.Clear(BackColor);
            using var font = new Font("Segoe UI", 14, FontStyle.Bold);
            using var brush = new SolidBrush(Color.FromArgb(140, 225, 255));
            e.Graphics.DrawString(Tag?.ToString().StartsWith("3D_ERROR:") == true ? Tag.ToString()[10..] : "Iniciando mundo 3D…", font, brush, 24, 24);
            return;
        }
        if (!wglMakeCurrent(dc, context)) return;
        RenderScene();
        SwapBuffers(dc);
    }

    private void RenderScene()
    {
        int world = owner.SceneWorld;
        float skyR = world switch { 1 => .31f, 2 => .23f, 3 => .45f, 5 => .49f, 6 => .31f, _ => .13f };
        float skyG = world switch { 1 => .57f, 2 => .31f, 3 => .69f, 5 => .69f, 6 => .25f, _ => .20f };
        float skyB = world switch { 1 => .76f, 2 => .34f, 3 => .82f, 5 => .48f, 6 => .35f, _ => .42f };
        glClearColor(skyR, skyG, skyB, 1f); glFogfv(FogColor, [skyR, skyG, skyB, 1f]); glClear(ColorBufferBit | DepthBufferBit);
        glMatrixMode(Projection); glLoadIdentity();
        float aspect = Math.Max(1, ClientSize.Width) / (float)Math.Max(1, ClientSize.Height);
        glFrustum(-aspect * .48, aspect * .48, -.48, .48, .55, 110.0);
        glMatrixMode(ModelView); glLoadIdentity();
        // Elevated adventure camera: keeps the hero readable and reveals the route ahead.
        glRotatef(49f, 1f, 0f, 0f); glTranslatef(0f, -3.65f, -8.2f);

        int px = owner.SceneX, py = owner.SceneY;
        if (!visualPositionReady) { visualX = px; visualY = py; visualPositionReady = true; }
        visualX += (px - visualX) * .19f; visualY += (py - visualY) * .19f;
        float heroOffsetX = visualX - px, heroOffsetZ = visualY - py;
        float t = (float)clock.Elapsed.TotalSeconds;

        if (owner.SceneInBattle) DrawBattleArena(world, t, heroOffsetX, heroOffsetZ);
        else DrawOpenWorld(world, px, py, heroOffsetX, heroOffsetZ, t);
    }

    private void DrawOpenWorld(int world, int px, int py, float heroX, float heroZ, float t)
    {
        int radiusX = owner.SceneInDungeon ? 7 : 12;
        int radiusZ = owner.SceneInDungeon ? 5 : 12;
        glEnable(Texture2D); glBindTexture(Texture2D, groundTextures[Math.Clamp(world - 1, 0, groundTextures.Length - 1)]); glBegin(Quads);
        for (int z = -radiusZ; z <= radiusZ; z++)
            for (int x = -radiusX; x <= radiusX; x++)
            {
                int mapX = px + x, mapY = py + z;
                DrawTerrainTile(world, owner.SceneTile(mapX, mapY), x, z, owner.SceneNoise(mapX, mapY), mapX, mapY);
            }
        glEnd(); glDisable(Texture2D);
        for (int z = -radiusZ; z <= radiusZ; z++)
            for (int x = -radiusX; x <= radiusX; x++)
            {
                int mapX = px + x, mapY = py + z;
                char tile = owner.SceneTile(mapX, mapY);
                glPushMatrix(); glTranslatef(0f, GroundHeight(world, mapX, mapY), 0f);
                if ((world == 1 || world == 5) && tile == '.' && owner.SceneNoise(mapX, mapY) % 4 != 0) DrawGrassTufts(x, z, owner.SceneNoise(mapX, mapY), t);
                if (tile == 'T') { if (world == 5) DrawJurassicPlant(x, z, owner.SceneNoise(mapX, mapY)); else DrawTree(x, z, owner.SceneNoise(mapX, mapY), world); }
                else if (tile == 'H') DrawBuilding(x, z, owner.SceneNoise(mapX, mapY));
                else if (tile == '~') DrawWater(x, z, t, owner.SceneNoise(mapX, mapY));
                else if (tile == 'L') DrawLava(x, z, t, owner.SceneNoise(mapX, mapY));
                else if (tile == '#' && world == 4) DrawBox(x, .52f, z, .72f, 1.04f, .72f, .34f, .22f, .49f);
                else if (tile == '#') DrawRock(x, z, owner.SceneNoise(mapX, mapY));
                else if (tile == '.' && owner.SceneNoise(mapX, mapY) % 23 == 0) DrawBush(x, z, owner.SceneNoise(mapX, mapY));

                if (tile == 'E' && !owner.SceneEnemyCleared(mapX, mapY))
                {
                    DrawWorldEnemy(x, z, world == 5 ? .86f : .92f, world, false, t, owner.SceneNoise(mapX, mapY));
                }
                if (tile == 'B' && !owner.SceneBossCleared())
                {
                    DrawWorldEnemy(x, z, world == 5 ? 1.48f : 1.42f, world, true, t, owner.SceneNoise(mapX, mapY));
                }
                if (tile == 'Q') DrawQuestGiver(x, z, world, t);
                if (tile == 'C' && !owner.SceneChestOpened(mapX, mapY)) DrawChest(x, z, t);
                if (tile == 'D') DrawDungeonGate(x, z, t);
                if (tile == 'P') DrawPortal(x, z, t);
                glPopMatrix();
            }
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, px, py), 0f);
        DrawCharacter(heroX, heroZ, 1f, owner.SceneCharacter, true, t, Math.Abs(heroX) + Math.Abs(heroZ) > .06f, owner.SceneFacingAngle);
        if (owner.SceneHasCreatureCompanion)
        {
            if (owner.SceneCompanionWorld == 5) DrawDinosaur(heroX - 1.35f, heroZ + 1.55f, .62f, false, t, owner.SceneCompanionSpecies);
            else if (owner.SceneCompanionWorld == 6) DrawDragon(heroX - 1.35f, heroZ + 1.55f, .56f, false, t, owner.SceneCompanionSpecies);
        }
        if (owner.SceneHasIris) DrawIris(heroX + .75f, heroZ + .15f, t);
        glPopMatrix();
        DrawGuideBeacons(t);
    }

    private void DrawBattleArena(int world, float t, float heroX, float heroZ)
    {
        glEnable(Texture2D); glBindTexture(Texture2D, groundTextures[Math.Clamp(world - 1, 0, groundTextures.Length - 1)]); glBegin(Quads);
        for (int z = -10; z <= 10; z++)
            for (int x = -12; x <= 12; x++) DrawTerrainTile(world, '.', x, z, owner.SceneNoise(x, z), x, z);
        glEnd(); glDisable(Texture2D);
        for (int z = -10; z <= 10; z++)
            for (int x = -12; x <= 12; x++)
            {
                glPushMatrix(); glTranslatef(0f, GroundHeight(world, x, z), 0f);
                if ((world == 1 || world == 5) && owner.SceneNoise(x, z) % 4 != 0) DrawGrassTufts(x, z, owner.SceneNoise(x, z), t);
                if (Math.Abs(x) > 7 && Math.Abs(z) > 4 && (owner.SceneNoise(x, z) % 5 == 0)) DrawBush(x, z, owner.SceneNoise(x, z));
                if (Math.Abs(x) == 11 && Math.Abs(z) > 2 && z % 3 == 0) DrawTree(x, z, owner.SceneNoise(x, z));
                glPopMatrix();
            }
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, -2, 0), 0f);
        DrawCharacter(owner.SceneBattlePlayerX + heroX, owner.SceneBattlePlayerZ + heroZ, 1f, owner.SceneCharacter, true, t, true, owner.SceneFacingAngle);
        glPopMatrix();
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, 2, -1), 0f);
        DrawWorldEnemy(2.2f, -1.0f, world == 5 ? (owner.SceneEnemyIsBoss ? 1.55f : 1.02f) : 1f, world, owner.SceneEnemyIsBoss, t, owner.SceneNoise(world, 11));
        glPopMatrix();
        if (owner.SceneEnemyCharging || owner.SceneEnemyStunned)
        {
            glPushMatrix(); glTranslatef(2.2f, GroundHeight(world, 2, -1) + .025f, -1f);
            DrawCombatCue(owner.SceneEnemyCharging, t, owner.SceneEnemyIsBoss ? 1.25f : .88f);
            glPopMatrix();
        }
        DrawHealthBar3D(2.2f, owner.SceneEnemyHealthFraction, t);
        if (owner.SceneAttackFlash) DrawEnergyStrike(t);
    }

    private void DrawTerrainTile(int world, char tile, int x, int z, uint noise, float worldX, float worldZ)
    {
        // Procedural, seamless surface maps add soil grain, stone flecks and ice variation.
        (float r, float g, float b) tint = tile switch
        {
            '~' => world == 3 ? (.63f, .82f, .91f) : (.36f, .69f, .87f),
            'L' => (.72f, .36f, .20f),
            '#' => world == 4 ? (.75f, .66f, .92f) : (.69f, .71f, .73f),
            'H' => (.68f, .66f, .61f),
            _ => (1f, 1f, 1f)
        };
        float y00 = GroundHeight(world, worldX - .5f, worldZ - .5f) + (tile == '~' ? -.06f : 0f);
        float y10 = GroundHeight(world, worldX + .5f, worldZ - .5f) + (tile == '~' ? -.06f : 0f);
        float y11 = GroundHeight(world, worldX + .5f, worldZ + .5f) + (tile == '~' ? -.06f : 0f);
        float y01 = GroundHeight(world, worldX - .5f, worldZ + .5f) + (tile == '~' ? -.06f : 0f);
        glColor3f(tint.r, tint.g, tint.b); glNormal3f(0, 1, 0);
        float u = worldX * .28f, v = worldZ * .28f;
        glTexCoord2f(u, v); glVertex3f(x - .5f, y00, z - .5f); glTexCoord2f(u + .28f, v); glVertex3f(x + .5f, y10, z - .5f);
        glTexCoord2f(u + .28f, v + .28f); glVertex3f(x + .5f, y11, z + .5f); glTexCoord2f(u, v + .28f); glVertex3f(x - .5f, y01, z + .5f);
    }

    private static float GroundHeight(int world, float x, float z)
    {
        float relief = world == 4 || world == 2 ? .035f : world == 6 ? .19f : .12f;
        return relief * ((float)Math.Sin(x * .17f + Math.Sin(z * .11f)) + .55f * (float)Math.Cos(z * .23f + Math.Sin(x * .09f)));
    }

    private static void DrawCombatCue(bool charging, float t, float radius)
    {
        float pulse = .72f + .28f * (float)Math.Sin(t * (charging ? 8f : 3f));
        glDisable(Lighting);
        glColor3f(charging ? 1f : .12f, charging ? .25f * pulse : .9f, charging ? .04f : 1f);
        glBegin(Lines);
        for (int i = 0; i < 48; i++)
        {
            double a = i * Math.PI * 2 / 48, b = (i + 1) * Math.PI * 2 / 48;
            glVertex3f(radius * (float)Math.Cos(a), 0f, radius * (float)Math.Sin(a));
            glVertex3f(radius * (float)Math.Cos(b), 0f, radius * (float)Math.Sin(b));
            if (i % 4 == 0)
            {
                glVertex3f(radius * .78f * (float)Math.Cos(a), 0f, radius * .78f * (float)Math.Sin(a));
                glVertex3f(radius * 1.12f * (float)Math.Cos(a), 0f, radius * 1.12f * (float)Math.Sin(a));
            }
        }
        glEnd(); glEnable(Lighting);
    }

    private void CreateGroundTextures()
    {
        glGenTextures(groundTextures.Length, groundTextures);
        glPixelStorei(UnpackAlignment, 1);
        glTexEnvi(TextureEnvironment, TextureEnvironmentMode, (int)Modulate);
        (int r, int g, int b)[] palettes = [(57, 91, 43), (99, 91, 78), (158, 184, 194), (66, 70, 92), (61, 87, 40), (92, 70, 59)];
        for (int world = 0; world < groundTextures.Length; world++)
        {
            byte[] pixels = new byte[TextureSize * TextureSize * 4];
            var palette = palettes[world];
            for (int py = 0; py < TextureSize; py++)
                for (int px = 0; px < TextureSize; px++)
                {
                    float broad = WrappedNoise(px, py, 8, (uint)(world * 177 + 17));
                    float grain = WrappedNoise(px, py, 32, (uint)(world * 271 + 51));
                    float detail = WrappedNoise(px, py, TextureSize, (uint)(world * 397 + 103));
                    float shade = .72f + broad * .36f + grain * .20f + detail * .09f;
                    if (grain > .76f) shade += .13f;
                    if (grain < .19f) shade -= .14f;
                    int i = (py * TextureSize + px) * 4;
                    pixels[i] = (byte)Math.Clamp(palette.r * shade, 0, 255);
                    pixels[i + 1] = (byte)Math.Clamp(palette.g * shade, 0, 255);
                    pixels[i + 2] = (byte)Math.Clamp(palette.b * shade, 0, 255);
                    pixels[i + 3] = 255;
                }
            GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                glBindTexture(Texture2D, groundTextures[world]);
                glTexParameteri(Texture2D, TextureMinFilter, Linear); glTexParameteri(Texture2D, TextureMagFilter, Linear);
                glTexParameteri(Texture2D, TextureWrapS, Repeat); glTexParameteri(Texture2D, TextureWrapT, Repeat);
                glTexImage2D(Texture2D, 0, 4, TextureSize, TextureSize, 0, Rgba, UnsignedByte, pinned.AddrOfPinnedObject());
            }
            finally { pinned.Free(); }
        }
        glBindTexture(Texture2D, 0);
    }

    private static float WrappedNoise(int x, int y, int cells, uint seed)
    {
        float px = x * (float)cells / TextureSize, py = y * (float)cells / TextureSize;
        int x0 = (int)MathF.Floor(px), y0 = (int)MathF.Floor(py);
        float fx = px - x0, fy = py - y0;
        fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
        float a = LatticeNoise(x0, y0, cells, seed), b = LatticeNoise(x0 + 1, y0, cells, seed);
        float c = LatticeNoise(x0, y0 + 1, cells, seed), d = LatticeNoise(x0 + 1, y0 + 1, cells, seed);
        return ((a + (b - a) * fx) + ((c + (d - c) * fx) - (a + (b - a) * fx)) * fy) * 2f - 1f;
    }

    private static float LatticeNoise(int x, int y, int cells, uint seed)
    {
        uint n = unchecked((uint)(x % cells) * 0x8DA6B343u ^ (uint)(y % cells) * 0xD8163841u ^ seed * 0xCB1AB31Fu);
        n ^= n >> 13; n *= 0x85EBCA6Bu; n ^= n >> 16;
        return (n & 0x00FFFFFFu) / 16777215f;
    }

    private static void DrawLava(float x, float z, float t, uint seed)
    {
        float glow = .48f + .12f * (float)Math.Sin(t * 2.1f + seed % 31);
        glDisable(Lighting);
        glColor3f(.72f + glow * .35f, .12f + glow * .12f, .015f);
        glBegin(Quads);
        glVertex3f(x - .48f, .018f, z - .48f); glVertex3f(x + .48f, .018f, z - .48f);
        glVertex3f(x + .48f, .018f, z + .48f); glVertex3f(x - .48f, .018f, z + .48f);
        glEnd();
        glColor3f(1f, .36f + glow * .25f, .035f);
        glBegin(Lines);
        glVertex3f(x - .28f, .021f, z - .08f); glVertex3f(x + .20f, .021f, z - .08f);
        glVertex3f(x - .10f, .022f, z + .20f); glVertex3f(x + .30f, .022f, z + .20f);
        glEnd();
        glEnable(Lighting);
    }

    private static void DrawGrassTufts(float x, float z, uint seed, float t)
    {
        float offsetX = ((seed >> 4) % 61) / 100f - .30f;
        float offsetZ = ((seed >> 11) % 61) / 100f - .30f;
        float height = .14f + ((seed >> 19) % 12) / 100f;
        float wind = .035f * (float)Math.Sin(t * 2.2f + seed % 23);
        glDisable(Lighting); glBegin(Triangles);
        for (int blade = 0; blade < 9; blade++)
        {
            float angle = (float)(seed % 29) * .11f + blade * 2.399f;
            float radius = .04f + blade * .011f;
            float bx = x + offsetX + (float)Math.Cos(angle) * radius;
            float bz = z + offsetZ + (float)Math.Sin(angle) * radius;
            float tint = ((seed >> (blade % 16)) & 7) / 100f;
            float lean = wind + (blade % 3 - 1) * .025f;
            glColor3f(.17f + tint, .34f + tint, .095f + tint * .4f);
            glVertex3f(bx - .025f, .012f, bz); glVertex3f(bx + .025f, .012f, bz);
            glVertex3f(bx + lean, height * (.72f + (blade % 4) * .08f), bz + .04f);
        }
        glEnd(); glEnable(Lighting);
    }

    private static void DrawTree(float x, float z, uint seed, int world = 1)
    {
        float h = 1.75f + (seed % 100) / 230f;
        float lean = ((int)((seed >> 7) % 21) - 10) / 100f;
        if (world == 6)
        {
            DrawCylinder(x, 0, z, .15f, 0, h, .24f, .19f, .16f);
            for (int tier = 0; tier < 4; tier++)
            {
                float y = h * (.34f + tier * .16f);
                float radius = .54f - tier * .10f;
                float tint = ((seed >> (tier * 3)) & 7) / 100f;
                DrawEllipsoid(x + lean * tier, y, z, radius, .28f, radius * .76f, .075f + tint, .17f + tint, .15f + tint);
            }
            DrawEllipsoid(x + lean * 4, h * 1.05f, z, .09f, .24f, .09f, .12f, .21f, .19f);
            return;
        }
        DrawCylinder(x, 0, z, .15f, 0, h * .73f, .31f, .22f, .13f);
        DrawCylinder(x, h * .36f, z, .075f, 0, h * .38f, .35f, .25f, .14f);
        float green = .28f + ((seed >> 12) % 13) / 100f;
        float crown = h * .75f;
        DrawEllipsoid(x + lean, h * .77f, z, .43f, .49f, .41f, .08f, green, .12f);
        DrawEllipsoid(x - .31f, h * .69f, z + .08f, .31f, .37f, .30f, .11f, green + .035f, .13f);
        DrawEllipsoid(x + .30f, h * .70f, z - .08f, .32f, .35f, .31f, .10f, green - .015f, .12f);
        DrawEllipsoid(x + lean * 1.5f, h * 1.02f, z, .27f, .34f, .27f, .12f, green + .045f, .15f);
        for (int leaf = 0; leaf < 11; leaf++)
        {
            float angle = (float)(seed % 41) * .13f + leaf * 2.399f;
            float spread = .20f + (leaf % 4) * .105f;
            float lift = crown + ((leaf % 5) - 2) * .105f;
            float shade = ((seed >> (leaf % 16)) & 7) / 100f;
            DrawEllipsoid(x + lean + (float)Math.Cos(angle) * spread, lift, z + (float)Math.Sin(angle) * spread, .14f + (leaf % 3) * .025f, .12f + (leaf % 2) * .035f, .14f, .075f + shade, green + shade, .085f + shade * .5f);
        }
    }

    private static void DrawJurassicPlant(float x, float z, uint seed)
    {
        float height = 1.65f + (seed % 80) / 190f;
        float green = .37f + ((seed >> 8) % 8) / 100f;
        DrawCylinder(x, 0, z, .17f, 0, height * .65f, .34f, .25f, .13f);
        DrawCylinder(x, height * .38f, z, .075f, 0, height * .45f, .38f, .28f, .14f);
        DrawEllipsoid(x, height * .77f, z, .48f, .40f, .45f, .12f, green, .13f);
        DrawEllipsoid(x - .34f, height * .70f, z + .10f, .33f, .31f, .34f, .15f, green + .07f, .17f);
        DrawEllipsoid(x + .33f, height * .73f, z - .08f, .34f, .34f, .33f, .10f, green - .03f, .12f);
        DrawEllipsoid(x, height * 1.02f, z, .28f, .30f, .27f, .19f, green + .10f, .18f);
        glDisable(Lighting); glBegin(Triangles);
        for (int frond = 0; frond < 5; frond++)
        {
            double angle = (seed % 37) * .1 + frond * Math.PI * 2 / 5;
            float dx = (float)Math.Cos(angle), dz = (float)Math.Sin(angle);
            float baseY = .34f + frond % 2 * .08f, tipY = .20f + (frond % 3) * .04f;
            glColor3f(.14f + frond * .012f, .38f + frond * .018f, .10f);
            glVertex3f(x, baseY, z); glVertex3f(x + dx * .62f, tipY, z + dz * .62f);
            glVertex3f(x + dx * .30f - dz * .12f, baseY + .12f, z + dz * .30f + dx * .12f);
            glVertex3f(x, baseY, z); glVertex3f(x + dx * .62f, tipY, z + dz * .62f);
            glVertex3f(x + dx * .30f + dz * .12f, baseY + .12f, z + dz * .30f - dx * .12f);
        }
        glEnd(); glEnable(Lighting);
    }

    private static void DrawBush(float x, float z, uint seed)
    {
        float green = .28f + (seed % 20) / 160f;
        DrawEllipsoid(x, .22f, z, .39f, .24f, .34f, .08f, green, .07f);
        DrawEllipsoid(x - .18f, .24f, z + .05f, .24f, .23f, .24f, .10f, green + .08f, .08f);
        DrawEllipsoid(x + .17f, .20f, z - .08f, .25f, .20f, .24f, .07f, green, .06f);
    }

    private static void DrawBuilding(float x, float z, uint seed)
    {
        float h = 1.1f + (seed % 11) * .10f;
        DrawBox(x, h / 2, z, .82f, h, .82f, .27f, .28f, .32f);
        DrawBox(x, h + .04f, z, .91f, .10f, .91f, .18f, .17f, .19f);
        for (int side = -1; side <= 1; side += 2)
            DrawBox(x + side * .416f, h * .58f, z - .16f, .018f, .19f, .16f, .22f, .67f, .78f);
    }

    private static void DrawRock(float x, float z, uint seed)
    {
        float size = .24f + (seed % 9) * .035f;
        DrawEllipsoid(x, size * .55f, z, size, size * .75f, size, .34f, .37f, .40f);
    }

    private static void DrawWater(float x, float z, float t, uint seed)
    {
        float shimmer = .04f * (float)Math.Sin(t * 2 + seed % 17);
        glDisable(Lighting); glColor3f(.10f + shimmer, .38f + shimmer, .60f + shimmer);
        glBegin(Quads); glVertex3f(x - .5f, -.035f, z - .5f); glVertex3f(x + .5f, -.035f, z - .5f); glVertex3f(x + .5f, -.035f, z + .5f); glVertex3f(x - .5f, -.035f, z + .5f); glEnd(); glEnable(Lighting);
    }

    private void DrawQuestGiver(float x, float z, int world, float t)
    {
        DrawCharacter(x, z, .96f, 1, false, t, true, 180f);
        DrawEllipsoid(x, 2.25f + .08f * (float)Math.Sin(t * 2), z, .10f, .14f, .10f, 1f, .78f, .27f);
    }

    private static void DrawChest(float x, float z, float t)
    {
        DrawBox(x, .22f, z, .56f, .42f, .43f, .51f, .29f, .10f);
        DrawBox(x, .45f, z, .58f, .09f, .45f, .82f, .59f, .21f);
        DrawBox(x, .28f, z - .225f, .08f, .20f, .025f, .91f, .76f, .35f);
        DrawEllipsoid(x, .67f + .04f * (float)Math.Sin(t * 2), z, .12f, .10f, .12f, 1f, .81f, .38f);
    }

    private static void DrawDungeonGate(float x, float z, float t)
    {
        DrawBox(x, .8f, z, .94f, 1.6f, .30f, .21f, .23f, .29f);
        DrawEllipsoid(x, .84f, z - .18f, .48f, .70f, .12f, .10f, .66f + .10f * (float)Math.Sin(t * 2), .92f);
        DrawBox(x, 1.66f, z, 1.0f, .18f, .36f, .41f, .45f, .53f);
    }

    private static void DrawPortal(float x, float z, float t)
    {
        glPushMatrix(); glTranslatef(x, 1.22f, z); glRotatef(t * 24f, 0, 0, 1);
        glDisable(Lighting); glColor3f(.20f, .86f, 1f); glBegin(Lines);
        for (int i = 0; i < 36; i++) { double a = i * Math.PI * 2 / 36, b = (i + 1) * Math.PI * 2 / 36; glVertex3f(.52f * (float)Math.Cos(a), .82f * (float)Math.Sin(a), 0); glVertex3f(.52f * (float)Math.Cos(b), .82f * (float)Math.Sin(b), 0); }
        glEnd(); glEnable(Lighting); glPopMatrix();
        DrawEllipsoid(x, .92f, z, .30f, .57f, .10f, .13f, .55f, .92f);
    }

    private void DrawWorldEnemy(float x, float z, float scale, int world, bool boss, float t, uint seed)
    {
        if (world == 5) { DrawDinosaur(x,z,scale,boss,t,boss?4:(int)(seed%4u)); return; }
        if (world == 6) { DrawDragon(x,z,scale,boss,t,boss?4:(int)(seed%4u)); return; }
        if (world == 1) { DrawCharacter(x, z, scale, boss ? 4 : (int)(seed & 1), false, t, true, 0f); return; }
        bool previousInk = drawCharacterInk;
        drawCharacterInk = true;
        glPushMatrix(); glTranslatef(x, 0f, z); glScalef(scale, scale, scale);
        if (world == 2)
        {
            float stagger = .06f * (float)Math.Sin(t * 2.4f + seed % 9);
            DrawEllipsoid(0, .92f + stagger, 0, .40f, .47f, .24f, .28f, .34f, .24f);
            DrawEllipsoid(0, 1.60f + stagger, -.04f, .25f, .27f, .23f, .36f, .42f, .29f);
            DrawEllipsoid(0, 1.38f, -.22f, .17f, .24f, .08f, .20f, .26f, .18f);
            DrawEllipsoid(-.08f, 1.64f, -.255f, .035f, .025f, .02f, .98f, .30f, .08f);
            DrawEllipsoid(.08f, 1.64f, -.255f, .035f, .025f, .02f, .98f, .30f, .08f);
            for (int side=-1; side<=1; side+=2)
            {
                DrawEllipsoid(side*.42f,1.10f,0,.15f,.30f,.15f,.30f,.36f,.24f);
                DrawEllipsoid(side*.44f,.78f,-.12f,.12f,.10f,.13f,.32f,.39f,.26f);
                DrawEllipsoid(side*.15f,.44f,0,.13f,.32f,.14f,.19f,.24f,.18f);
                for(int finger=0;finger<4;finger++) DrawEllipsoid(side*.44f+(finger-1.5f)*.045f,.66f,-.20f,.025f,.10f,.028f,.24f,.30f,.20f);
            }
        }
        else if (world == 3)
        {
            DrawEllipsoid(0,.98f,0,.47f,.53f,.38f,.52f,.70f,.76f);
            DrawEllipsoid(0,1.70f,-.01f,.30f,.31f,.27f,.62f,.79f,.84f);
            DrawEllipsoid(-.10f,1.73f,-.255f,.045f,.04f,.025f,.66f,.95f,1f);
            DrawEllipsoid(.10f,1.73f,-.255f,.045f,.04f,.025f,.66f,.95f,1f);
            for(int side=-1;side<=1;side+=2)
            {
                DrawEllipsoid(side*.36f,1.28f,0,.25f,.25f,.30f,.36f,.55f,.62f);
                DrawEllipsoid(side*.16f,.50f,0,.16f,.38f,.18f,.44f,.62f,.68f);
                DrawEllipsoid(side*.62f,1.25f,-.03f,.13f,.38f,.15f,.40f,.64f,.71f);
                DrawEllipsoid(side*.65f,.91f,-.11f,.14f,.13f,.16f,.54f,.75f,.82f);
                DrawEllipsoid(side*.20f,1.12f,.30f,.11f,.25f,.12f,.74f,.91f,.95f);
            }
            for(int spike=0;spike<5;spike++) DrawEllipsoid((spike-2)*.15f,1.33f,.33f,.055f,.19f,.07f,.82f,.94f,1f);
        }
        else
        {
            // Armored NEXUS sentinel with plated torso, visor, powered joints and a heavy forearm.
            DrawEllipsoid(0,1.03f,0,.38f,.52f,.27f,.15f,.20f,.27f);
            DrawEllipsoid(0,1.72f,0,.27f,.28f,.24f,.24f,.31f,.38f);
            DrawEllipsoid(0,1.72f,-.22f,.22f,.075f,.035f,.10f,.82f,.98f);
            DrawEllipsoid(0,.61f,.02f,.32f,.20f,.25f,.12f,.16f,.21f);
            for(int side=-1;side<=1;side+=2)
            {
                DrawEllipsoid(side*.40f,1.34f,0,.20f,.20f,.22f,.25f,.33f,.39f);
                DrawEllipsoid(side*.47f,1.02f,-.01f,.14f,.32f,.15f,.17f,.24f,.29f);
                DrawEllipsoid(side*.50f,.73f,-.05f,.14f,.13f,.15f,.35f,.48f,.53f);
                DrawEllipsoid(side*.16f,.35f,0,.14f,.32f,.16f,.18f,.24f,.29f);
                DrawEllipsoid(side*.17f,.10f,-.04f,.18f,.11f,.23f,.10f,.14f,.18f);
                DrawEllipsoid(side*.17f,1.14f,.18f,.05f,.21f,.035f,.13f,.84f,.96f);
            }
            for(int plate=0;plate<3;plate++) DrawEllipsoid(0,1.25f-plate*.15f,-.25f,.27f,.045f,.025f,.35f,.46f,.52f);
        }
        if (boss)
        {
            DrawEllipsoid(0,2.08f,0,.36f,.08f,.20f,.82f,.53f,.17f);
            DrawEllipsoid(-.18f,2.05f,-.06f,.06f,.18f,.07f,.86f,.64f,.22f);
            DrawEllipsoid(.18f,2.05f,-.06f,.06f,.18f,.07f,.86f,.64f,.22f);
        }
        glPopMatrix();
        drawCharacterInk = previousInk;
    }

    private void DrawCharacter(float x, float z, float scale, int character, bool hero, float t, bool walking, float facing)
    {
        float swing = walking ? (float)Math.Sin(t * 10) * .55f : (float)Math.Sin(t * 1.7f) * .025f;
        bool robot = character is 2 or 4 || (!hero && character == 4);
        (float r, float g, float b) suit = hero ? character switch { 2 => (.16f, .48f, .43f), 3 => (.61f, .20f, .25f), 4 => (.34f, .38f, .47f), _ => (.15f, .40f, .61f) }
            : character == 4 ? (.47f, .17f, .22f) : (.39f, .43f, .36f);
        glPushMatrix(); glTranslatef(x, 0, z); glRotatef(facing, 0, 1, 0); glScalef(scale, scale, scale);
        drawCharacterInk = true;
        DrawEllipsoid(0, 1.02f, 0, .31f, .45f, .22f, suit.r, suit.g, suit.b);
        DrawEllipsoid(0, .56f, 0, .25f, .17f, .21f, .18f, .21f, .28f);
        // Layered chest plate, collar and utility strap make the explorer read clearly from above.
        DrawEllipsoid(0, 1.05f, .19f, .22f, .25f, .065f, suit.r * .72f, suit.g * .72f, suit.b * .72f);
        DrawEllipsoid(0, 1.34f, .03f, .17f, .09f, .18f, .66f, .69f, .65f);
        DrawBox(-.19f, .99f, .205f, .035f, .38f, .025f, .73f, .59f, .28f);
        if (robot)
        {
            DrawEllipsoid(0, 1.70f, 0, .25f, .26f, .24f, .40f, .52f, .57f);
            DrawBox(0, 1.70f, .214f, .29f, .09f, .04f, .15f, .91f, 1f);
            DrawEllipsoid(0, 1.35f, 0, .15f, .13f, .15f, .31f, .41f, .47f);
        }
        else
        {
            DrawEllipsoid(0, 1.72f, 0, .23f, .26f, .22f, .75f, .52f, .37f);
            DrawEllipsoid(0, 1.82f, -.02f, .24f, .15f, .23f, .18f, .14f, .14f);
            DrawEllipsoid(-.075f, 1.75f, .194f, .025f, .022f, .018f, .12f, .16f, .18f);
            DrawEllipsoid(.075f, 1.75f, .194f, .025f, .022f, .018f, .12f, .16f, .18f);
            DrawEllipsoid(0, 1.68f, .218f, .035f, .045f, .03f, .62f, .38f, .28f);
        }
        DrawEllipsoid(-.38f, 1.32f, 0, .15f, .16f, .15f, suit.r, suit.g, suit.b);
        DrawEllipsoid(.38f, 1.32f, 0, .15f, .16f, .15f, suit.r, suit.g, suit.b);
        DrawLimb(-.40f, 1.29f, -.10f - swing, robot, suit.r, suit.g, suit.b);
        DrawLimb(.40f, 1.29f, .10f + swing, robot, suit.r, suit.g, suit.b);
        DrawLeg(-.14f, swing, suit.r, suit.g, suit.b);
        DrawLeg(.14f, -swing, suit.r, suit.g, suit.b);
        if (hero && character == 4) DrawEllipsoid(-.36f, 1.06f, -.13f, .22f, .28f, .12f, .71f, .42f, .12f);
        drawCharacterInk = false;
        glPopMatrix();
    }

    // Encounter seed selects a distinct original silhouette for each creature.
    private static void DrawDinosaur(float x,float z,float scale,bool boss,float t,int species)
    {
        bool previousInk = drawCharacterInk;
        drawCharacterInk = true;
        float formScale=species switch { 1=>.78f, 2=>1.08f, 3=>1.03f, 4=>1.16f, _=>1f };
        DrawDinosaurCore(x,z,scale*formScale,boss||species==4,t);
        if(species==1) DrawDinoFeathers(x,z,scale*formScale,t);
        else if(species==2) DrawDinoHorns(x,z,scale*formScale);
        else if(species==3) DrawDinoPlates(x,z,scale*formScale);
        else if(species==4) DrawDinoTitanCrest(x,z,scale*formScale);
        drawCharacterInk = previousInk;
    }

    private static void DrawDinoFeathers(float x,float z,float scale,float t)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int side=-1;side<=1;side+=2) for(int i=0;i<5;i++)
            DrawEllipsoid(side*(.24f+i*.035f),1.10f+i*.025f,.36f-i*.18f,.045f,.17f,.075f,.72f,.47f,.20f);
        DrawEllipsoid(0,1.59f,.72f,.18f,.11f,.21f,.71f,.40f,.16f);
        glPopMatrix();
    }

    private static void DrawDinoHorns(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        DrawEllipsoid(0,1.56f,.86f,.42f,.30f,.28f,.62f,.49f,.30f);
        for(int side=-1;side<=1;side+=2) {
            DrawEllipsoid(side*.30f,1.67f,.97f,.07f,.22f,.08f,.91f,.85f,.67f);
            DrawEllipsoid(side*.39f,1.47f,.91f,.06f,.07f,.08f,.91f,.85f,.67f);
            DrawEllipsoid(side*.47f,.35f,.38f,.13f,.31f,.15f,.38f,.31f,.20f);
            DrawEllipsoid(side*.47f,.35f,-.46f,.13f,.31f,.15f,.38f,.31f,.20f);
        }
        glPopMatrix();
    }

    private static void DrawDinoPlates(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int i=0;i<9;i++) DrawEllipsoid(0,1.43f-i*.075f,.40f-i*.29f,.12f,.22f,.09f,.72f,.42f,.16f);
        for(int side=-1;side<=1;side+=2) for(int i=0;i<2;i++)
            DrawEllipsoid(side*(.17f+i*.04f),.93f,-.99f,.045f,.10f,.06f,.84f,.78f,.59f);
        glPopMatrix();
    }

    private static void DrawDinoTitanCrest(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        DrawEllipsoid(0,1.73f,.66f,.39f,.13f,.17f,.80f,.51f,.17f);
        for(int side=-1;side<=1;side+=2) DrawEllipsoid(side*.24f,1.60f,1.0f,.055f,.14f,.06f,.93f,.83f,.53f);
        glPopMatrix();
    }

    private static void DrawDragon(float x,float z,float scale,bool boss,float t,int species)
    {
        bool previousInk = drawCharacterInk;
        drawCharacterInk = true;
        float formScale=species switch { 1=>.98f, 2=>1.04f, 3=>1.10f, 4=>1.20f, _=>1f };
        DrawDragonCore(x,z,scale*formScale,boss||species==4,t);
        if(species==1) DrawDragonCrystalCrest(x,z,scale*formScale);
        else if(species==2) DrawDragonSunCrest(x,z,scale*formScale);
        else if(species==3) DrawDragonSpines(x,z,scale*formScale);
        else if(species==4) DrawDragonElderCrest(x,z,scale*formScale);
        drawCharacterInk = previousInk;
    }

    private static void DrawDragonCrystalCrest(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int side=-1;side<=1;side+=2) {
            DrawEllipsoid(side*.19f,1.73f,.66f,.06f,.28f,.06f,.62f,.91f,1f);
            DrawEllipsoid(side*.33f,1.48f,.43f,.055f,.19f,.07f,.48f,.81f,.96f);
        }
        for(int i=0;i<5;i++) DrawEllipsoid(0,1.31f-i*.07f,.36f-i*.25f,.045f,.13f,.06f,.71f,.94f,1f);
        glPopMatrix();
    }

    private static void DrawDragonSunCrest(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int side=-1;side<=1;side+=2) {
            DrawEllipsoid(side*.18f,1.72f,.64f,.065f,.28f,.065f,.96f,.74f,.34f);
            DrawEllipsoid(side*.36f,1.35f,.36f,.06f,.16f,.07f,.94f,.63f,.24f);
        }
        for(int i=0;i<7;i++) DrawEllipsoid(0,1.30f-i*.07f,.37f-i*.27f,.075f,.12f,.09f,.97f,.76f,.32f);
        glPopMatrix();
    }

    private static void DrawDragonSpines(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int i=0;i<11;i++) DrawEllipsoid(0,1.33f-i*.065f,.40f-i*.25f,.085f,.19f,.10f,.48f,.63f,.25f);
        for(int side=-1;side<=1;side+=2) for(int i=0;i<4;i++)
            DrawEllipsoid(side*(.29f+i*.035f),1.12f-i*.11f,.34f-i*.22f,.055f,.12f,.07f,.59f,.69f,.31f);
        glPopMatrix();
    }

    private static void DrawDragonElderCrest(float x,float z,float scale)
    {
        glPushMatrix(); glTranslatef(x,0,z); glScalef(scale,scale,scale);
        for(int side=-1;side<=1;side+=2) {
            DrawEllipsoid(side*.22f,1.78f,.63f,.09f,.34f,.09f,.80f,.66f,.34f);
            DrawEllipsoid(side*.39f,1.53f,.34f,.07f,.24f,.08f,.63f,.52f,.32f);
        }
        glPopMatrix();
    }

    private static void DrawDinosaurCore(float x, float z, float scale, bool alpha, float t)
    {
        float stride = (float)Math.Sin(t * (alpha ? 3.2 : 5.5)) * (alpha ? .10f : .18f);
        float bodyR = alpha ? .40f : .34f, bodyG = alpha ? .22f : .31f, bodyB = alpha ? .13f : .19f;
        glPushMatrix(); glTranslatef(x, 0, z); glScalef(scale, scale, scale);
        DrawEllipsoid(0, .94f + Math.Abs(stride) * .12f, 0, .46f, .48f, .78f, bodyR, bodyG, bodyB);
        DrawEllipsoid(0, 1.18f, .42f, .34f, .34f, .43f, bodyR * 1.12f, bodyG * 1.12f, bodyB * 1.12f);
        DrawEllipsoid(0, 1.40f, .77f, .28f, .27f, .37f, bodyR * 1.08f, bodyG * 1.08f, bodyB * 1.08f);
        DrawEllipsoid(-.13f, 1.47f, 1.04f, .055f, .06f, .035f, 1f, .76f, .25f);
        DrawEllipsoid(.13f, 1.47f, 1.04f, .055f, .06f, .035f, 1f, .76f, .25f);
        DrawEllipsoid(0, 1.27f, 1.08f, .20f, .10f, .19f, .19f, .09f, .06f);
        DrawEllipsoid(0, .91f, -1.02f, .24f, .27f, .82f, bodyR * .82f, bodyG * .82f, bodyB * .82f);
        DrawEllipsoid(-.34f, .70f + stride, .18f, .15f, .48f, .19f, bodyR * .78f, bodyG * .78f, bodyB * .78f);
        DrawEllipsoid(.34f, .70f - stride, .18f, .15f, .48f, .19f, bodyR * .78f, bodyG * .78f, bodyB * .78f);
        DrawEllipsoid(-.39f, .64f - stride, -.40f, .19f, .25f, .22f, bodyR, bodyG, bodyB);
        DrawEllipsoid(.39f, .64f + stride, -.40f, .19f, .25f, .22f, bodyR, bodyG, bodyB);
        DrawEllipsoid(-.13f, 1.02f, .56f, .13f, .15f, .20f, bodyR * .68f, bodyG * .68f, bodyB * .68f);
        DrawEllipsoid(.13f, 1.02f, .56f, .13f, .15f, .20f, bodyR * .68f, bodyG * .68f, bodyB * .68f);
        for (int i = 0; i < 5; i++)
            DrawEllipsoid(0, 1.43f - i * .08f, .42f - i * .36f, alpha ? .13f : .08f, .13f, .13f, .71f, .53f, .22f);
        glPopMatrix();
    }

    private static void DrawDragonCore(float x, float z, float scale, bool alpha, float t)
    {
        float wingbeat = (float)Math.Sin(t * (alpha ? 3.1f : 4.4f)) * (alpha ? 25f : 34f);
        float stride = (float)Math.Sin(t * 4.8f) * .08f;
        float dark = alpha ? .075f : .075f + (float)Math.Sin(t * .6f) * .012f;
        float green = alpha ? .22f : .30f;
        float blue = alpha ? .30f : .27f;
        glPushMatrix(); glTranslatef(x, .05f + Math.Abs(stride) * .20f, z); glScalef(scale, scale, scale);

        // Compact torso, long neck and sweeping tail form an original gliding dragon silhouette.
        DrawEllipsoid(0, .91f, 0, .46f, .42f, .72f, dark, green, blue);
        DrawEllipsoid(0, 1.10f, .42f, .31f, .32f, .43f, dark + .025f, green + .025f, blue + .025f);
        DrawEllipsoid(0, 1.37f, .70f, .24f, .23f, .34f, dark + .035f, green + .035f, blue + .035f);
        DrawEllipsoid(0, 1.27f, .94f, .20f, .12f, .26f, .12f, .19f, .22f);
        DrawEllipsoid(-.13f, 1.43f, .84f, .045f, .05f, .035f, 1f, .69f, .16f);
        DrawEllipsoid(.13f, 1.43f, .84f, .045f, .05f, .035f, 1f, .69f, .16f);
        DrawEllipsoid(-.16f, 1.60f, .62f, .055f, .20f, .07f, .18f, .22f, .25f);
        DrawEllipsoid(.16f, 1.60f, .62f, .055f, .20f, .07f, .18f, .22f, .25f);

        // Shoulder joints and independently animated webbed wings.
        DrawEllipsoid(-.33f, 1.18f, -.02f, .22f, .24f, .30f, dark + .02f, green + .04f, blue + .04f);
        DrawEllipsoid(.33f, 1.18f, -.02f, .22f, .24f, .30f, dark + .02f, green + .04f, blue + .04f);
        DrawDragonWing(-1f, wingbeat);
        DrawDragonWing(1f, -wingbeat);

        DrawEllipsoid(-.30f, .61f + stride, .26f, .14f, .36f, .19f, dark, green, blue);
        DrawEllipsoid(.30f, .61f - stride, .26f, .14f, .36f, .19f, dark, green, blue);
        DrawEllipsoid(-.31f, .49f - stride, .50f, .17f, .14f, .22f, .12f, .17f, .20f);
        DrawEllipsoid(.31f, .49f + stride, .50f, .17f, .14f, .22f, .12f, .17f, .20f);
        DrawEllipsoid(0, .83f, -1.03f, .16f, .17f, .70f, dark * .85f, green * .85f, blue * .85f);
        DrawEllipsoid(-.10f, .78f, -1.57f, .22f, .08f, .25f, .10f, .24f, .28f);
        DrawEllipsoid(.10f, .78f, -1.57f, .22f, .08f, .25f, .10f, .24f, .28f);
        for (int i = 0; i < 5; i++)
            DrawEllipsoid(0, 1.24f - i * .07f, .40f - i * .29f, alpha ? .105f : .07f, .09f, .12f, .48f, .40f, .29f);
        glPopMatrix();
    }

    private static void DrawDragonWing(float side, float angle)
    {
        glPushMatrix();
        glTranslatef(side * .36f, 1.22f, -.02f);
        glRotatef(angle, 0f, 0f, 1f);
        glScalef(side, 1f, 1f);
        glDisable(Lighting);
        glColor3f(.055f, .13f, .17f);
        glBegin(Triangles);
        glVertex3f(0f, 0f, 0f); glVertex3f(.58f, .42f, 0f); glVertex3f(1.12f, .29f, .015f);
        glVertex3f(0f, 0f, 0f); glVertex3f(1.12f, .29f, .015f); glVertex3f(1.52f, -.02f, .025f);
        glVertex3f(0f, 0f, 0f); glVertex3f(1.52f, -.02f, .025f); glVertex3f(1.22f, -.34f, .015f);
        glVertex3f(0f, 0f, 0f); glVertex3f(1.22f, -.34f, .015f); glVertex3f(.66f, -.22f, 0f);
        glEnd();
        glColor3f(.20f, .38f, .42f);
        glBegin(Lines);
        glVertex3f(0f, 0f, .03f); glVertex3f(.58f, .42f, .03f);
        glVertex3f(0f, 0f, .03f); glVertex3f(1.12f, .29f, .03f);
        glVertex3f(0f, 0f, .03f); glVertex3f(1.52f, -.02f, .03f);
        glVertex3f(0f, 0f, .03f); glVertex3f(1.22f, -.34f, .03f);
        glVertex3f(0f, 0f, .03f); glVertex3f(.66f, -.22f, .03f);
        glEnd();
        glEnable(Lighting);
        glPopMatrix();
    }

    private static void DrawLimb(float x, float y, float swing, bool robot, float r, float g, float b)
    {
        glPushMatrix(); glTranslatef(x, y, 0); glRotatef(swing * 57f, 1, 0, 0);
        DrawEllipsoid(0, -.18f, 0, robot ? .105f : .11f, .28f, .11f, r * .86f, g * .86f, b * .86f);
        DrawEllipsoid(0, -.43f, 0, .105f, .10f, .105f, robot ? .60f : .75f, robot ? .68f : .52f, robot ? .70f : .37f);
        DrawEllipsoid(0, -.48f, .045f, .11f, .065f, .13f, .11f, .14f, .19f);
        for (int finger = 0; finger < 4; finger++)
            DrawEllipsoid((finger - 1.5f) * .042f, -.56f, .095f, .022f, .085f, .025f, .72f, .58f, .42f);
        DrawEllipsoid(x < 0 ? -.12f : .12f, -.51f, .03f, .035f, .075f, .035f, .68f, .54f, .39f);
        glPopMatrix();
    }

    private static void DrawLeg(float x, float swing, float r, float g, float b)
    {
        glPushMatrix(); glTranslatef(x, .52f, 0); glRotatef(swing * 48f, 1, 0, 0);
        DrawEllipsoid(0, -.20f, 0, .13f, .30f, .14f, .18f, .22f, .30f);
        DrawEllipsoid(0, -.47f, -.05f, .14f, .12f, .22f, .12f, .15f, .20f);
        DrawEllipsoid(0, -.50f, .07f, .15f, .07f, .16f, .10f, .12f, .16f);
        glPopMatrix();
    }

    private static void DrawIris(float x, float z, float t)
    {
        float y = 1.0f + .13f * (float)Math.Sin(t * 2.4f);
        DrawEllipsoid(x, y, z, .22f, .25f, .22f, .17f, .79f, 1f);
        DrawEllipsoid(x, y, z + .13f, .08f, .08f, .06f, .86f, 1f, 1f);
    }

    private static void DrawHealthBar3D(float x, float fraction, float t)
    {
        glDisable(Lighting); DrawBox(x, 2.62f, -1.0f, .95f, .11f, .05f, .19f, .08f, .09f);
        DrawBox(x - .48f + .48f * Math.Clamp(fraction, 0f, 1f), 2.63f, -1.04f, .94f * Math.Clamp(fraction, 0f, 1f), .06f, .025f, .95f, .18f, .20f);
        glEnable(Lighting);
    }

    private static void DrawEnergyStrike(float t)
    {
        glDisable(Lighting); glColor3f(.44f, .92f, 1f); glBegin(Lines);
        glVertex3f(-1.4f, 1.1f, -.2f); glVertex3f(1.65f, 1.35f, -1.0f);
        glVertex3f(-1.25f, 1.2f, -.12f); glVertex3f(1.55f, 1.45f, -.9f);
        glEnd(); glEnable(Lighting);
    }

    private void DrawGuideBeacons(float t)
    {
        // Subtle distant light columns lead the eye toward the story landmarks.
        foreach (var beacon in new[] { (8, 10, .12f, .75f, .9f), (28, 10, .43f, .85f, 1f) })
        {
            glPushMatrix(); glTranslatef((beacon.Item1 - owner.SceneX) * .025f, .45f, (beacon.Item2 - owner.SceneY) * .025f);
            glDisable(Lighting); glColor3f(beacon.Item3, beacon.Item4, beacon.Item5); glBegin(Lines); glVertex3f(0, 0, 0); glVertex3f(0, .58f + .1f * (float)Math.Sin(t * 2), 0); glEnd(); glEnable(Lighting); glPopMatrix();
        }
    }

    private static void DrawCylinder(float x, float y, float z, float radius, float bottom, float top, float r, float g, float b)
    {
        glColor3f(r, g, b); glBegin(QuadStrip);
        for (int i = 0; i <= 10; i++) { double a = i * Math.PI / 5; float nx = (float)Math.Cos(a), nz = (float)Math.Sin(a); glNormal3f(nx, 0, nz); glVertex3f(x + nx * radius, y + bottom, z + nz * radius); glVertex3f(x + nx * radius * .72f, y + top, z + nz * radius * .72f); }
        glEnd();
    }

    private static void DrawEllipsoid(float x, float y, float z, float rx, float ry, float rz, float r, float g, float b)
    {
        if (drawCharacterInk)
            DrawEllipsoidGeometry(x, y, z, rx * 1.055f, ry * 1.055f, rz * 1.055f, .035f, .045f, .075f);
        DrawEllipsoidGeometry(x, y, z, rx, ry, rz, r, g, b);
    }

    private static void DrawEllipsoidGeometry(float x, float y, float z, float rx, float ry, float rz, float r, float g, float b)
    {
        glColor3f(r, g, b);
        const int latitudes = 12, longitudes = 18;
        for (int i = 0; i < latitudes; i++)
        {
            double lat0 = -Math.PI / 2 + Math.PI * i / latitudes, lat1 = -Math.PI / 2 + Math.PI * (i + 1) / latitudes;
            glBegin(QuadStrip);
            for (int j = 0; j <= longitudes; j++)
            {
                double lon = Math.PI * 2 * j / longitudes;
                VertexOnEllipsoid(x, y, z, rx, ry, rz, lat0, lon); VertexOnEllipsoid(x, y, z, rx, ry, rz, lat1, lon);
            }
            glEnd();
        }
    }

    private static void VertexOnEllipsoid(float x, float y, float z, float rx, float ry, float rz, double latitude, double longitude)
    {
        float nx = (float)(Math.Cos(latitude) * Math.Cos(longitude)), ny = (float)Math.Sin(latitude), nz = (float)(Math.Cos(latitude) * Math.Sin(longitude));
        glNormal3f(nx, ny, nz); glVertex3f(x + nx * rx, y + ny * ry, z + nz * rz);
    }

    private static void DrawBox(float x, float y, float z, float sx, float sy, float sz, float r, float g, float b)
    {
        glPushMatrix(); glTranslatef(x, y, z); glScalef(sx, sy, sz); glColor3f(r, g, b);
        glBegin(Quads);
        glNormal3f(0, 0, 1); glVertex3f(-.5f, -.5f, .5f); glVertex3f(.5f, -.5f, .5f); glVertex3f(.5f, .5f, .5f); glVertex3f(-.5f, .5f, .5f);
        glNormal3f(0, 0, -1); glVertex3f(.5f, -.5f, -.5f); glVertex3f(-.5f, -.5f, -.5f); glVertex3f(-.5f, .5f, -.5f); glVertex3f(.5f, .5f, -.5f);
        glNormal3f(1, 0, 0); glVertex3f(.5f, -.5f, .5f); glVertex3f(.5f, -.5f, -.5f); glVertex3f(.5f, .5f, -.5f); glVertex3f(.5f, .5f, .5f);
        glNormal3f(-1, 0, 0); glVertex3f(-.5f, -.5f, -.5f); glVertex3f(-.5f, -.5f, .5f); glVertex3f(-.5f, .5f, .5f); glVertex3f(-.5f, .5f, -.5f);
        glNormal3f(0, 1, 0); glVertex3f(-.5f, .5f, .5f); glVertex3f(.5f, .5f, .5f); glVertex3f(.5f, .5f, -.5f); glVertex3f(-.5f, .5f, -.5f);
        glNormal3f(0, -1, 0); glVertex3f(-.5f, -.5f, -.5f); glVertex3f(.5f, -.5f, -.5f); glVertex3f(.5f, -.5f, .5f); glVertex3f(-.5f, -.5f, .5f);
        glEnd(); glPopMatrix();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        owner.ProcessGameKey(e);
        base.OnKeyDown(e);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        frameTimer.Stop();
        if (context != IntPtr.Zero)
        {
            if (wglMakeCurrent(dc, context)) glDeleteTextures(groundTextures.Length, groundTextures);
            wglMakeCurrent(IntPtr.Zero, IntPtr.Zero); wglDeleteContext(context); context = IntPtr.Zero;
            Array.Clear(groundTextures, 0, groundTextures.Length);
        }
        if (dc != IntPtr.Zero) { ReleaseDC(Handle, dc); dc = IntPtr.Zero; }
        ready = false;
        base.OnHandleDestroyed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) frameTimer.Dispose();
        base.Dispose(disposing);
    }
}

