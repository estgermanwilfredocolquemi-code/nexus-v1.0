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
    private const uint Blend = 0x0BE2, SrcAlpha = 0x0302, OneMinusSrcAlpha = 0x0303, TriangleFan = 0x0006, Normalize = 0x0BA1;
    private const uint DepthTest = 0x0B71, Lighting = 0x0B50, Light0 = 0x4000, ColorMaterial = 0x0B57;
    private const uint Fog = 0x0B60, CullFace = 0x0B44, Back = 0x0405, FrontAndBack = 0x0408, AmbientAndDiffuse = 0x1602;
    private const uint Projection = 0x1701, ModelView = 0x1700, Quads = 0x0007, QuadStrip = 0x0008, Triangles = 0x0004, Lines = 0x0001;
    private const uint Smooth = 0x1D01, FogMode = 0x0B65, FogDensity = 0x0B62, FogColor = 0x0B66, Exp2 = 0x0801;
    private const uint Texture2D = 0x0DE1, TextureMinFilter = 0x2801, TextureMagFilter = 0x2800, TextureWrapS = 0x2802, TextureWrapT = 0x2803;
    private const int Linear = 0x2601, Repeat = 0x2901;
    private const uint Rgba = 0x1908, UnsignedByte = 0x1401;
    private const uint UnpackAlignment = 0x0CF5;
    private const uint TextureEnvironment = 0x2300, TextureEnvironmentMode = 0x2200, Modulate = 0x2100;
    private const int TextureSize = 256;
    private readonly uint[] groundTextures = new uint[6];
    private uint characterTexture;
    private uint creatureTexture;
    private readonly AdventureGameControl owner;
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer frameTimer = new() { Interval = 16 };
    private IntPtr dc, context;
    private bool ready;
    private float visualX, visualY;
    private float visualVelocityX, visualVelocityY;
    private float walkPhase;
    private float previousFrameTime;
    private float cameraYaw;
    private bool cameraYawReady;
    private bool visualPositionReady;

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
    [DllImport("opengl32.dll")] private static extern void glColor4f(float r, float g, float b, float a);
    [DllImport("opengl32.dll")] private static extern void glBlendFunc(uint source, uint destination);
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
            glEnable(DepthTest); glEnable(Lighting); glEnable(Light0); glEnable(ColorMaterial); glEnable(Normalize); glEnable(Blend); glBlendFunc(SrcAlpha, OneMinusSrcAlpha); glDisable(CullFace);
            glShadeModel(Smooth); glColorMaterial(FrontAndBack, AmbientAndDiffuse);
            glLightfv(Light0, 0x1200, [0.42f, 0.44f, 0.48f, 1f]);
            glLightfv(Light0, 0x1201, [0.9f, 0.88f, 0.82f, 1f]);
            glLightfv(Light0, 0x1203, [-0.35f, 0.8f, 0.3f, 0f]);
            CreateGroundTextures();
            CreateCharacterTexture();
            CreateCreatureTexture();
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
        float t = (float)clock.Elapsed.TotalSeconds;
        float deltaTime = previousFrameTime <= 0f ? 0f : Math.Clamp(t - previousFrameTime, 0f, .05f);
        previousFrameTime = t;
        int px = owner.SceneX, py = owner.SceneY;
        if (!visualPositionReady) { visualX = px; visualY = py; visualPositionReady = true; }
        else
        {
            AdvanceSpring(ref visualX, ref visualVelocityX, px, deltaTime);
            AdvanceSpring(ref visualY, ref visualVelocityY, py, deltaTime);
        }
        float heroOffsetX = visualX - px, heroOffsetZ = visualY - py;
        float movementSpeed = MathF.Sqrt(visualVelocityX * visualVelocityX + visualVelocityY * visualVelocityY);
        walkPhase += movementSpeed * 7f * deltaTime;

        float targetCameraYaw = owner.SceneInBattle ? 0f : 180f - owner.SceneFacingAngle;
        if (!cameraYawReady) { cameraYaw = targetCameraYaw; cameraYawReady = true; }
        else
        {
            float yawDifference = (targetCameraYaw - cameraYaw) % 360f;
            if (yawDifference > 180f) yawDifference -= 360f;
            if (yawDifference < -180f) yawDifference += 360f;
            cameraYaw += yawDifference * (1f - MathF.Exp(-7f * deltaTime));
        }

        float daylight = .32f + .68f * (.5f + .5f * MathF.Sin(t * .03f + world * .55f - MathF.PI / 2f));
        int weatherPhase = ((int)(t / 85f) + world - 1) % 4;
        float skyR = (world switch { 1 => .31f, 2 => .23f, 3 => .45f, 5 => .49f, 6 => .31f, _ => .13f }) * daylight;
        float skyG = (world switch { 1 => .57f, 2 => .31f, 3 => .69f, 5 => .69f, 6 => .25f, _ => .20f }) * daylight;
        float skyB = (world switch { 1 => .76f, 2 => .34f, 3 => .82f, 5 => .48f, 6 => .35f, _ => .42f }) * daylight;
        glLightfv(Light0, 0x1200, [.20f + .22f * daylight, .21f + .23f * daylight, .23f + .24f * daylight, 1f]);
        glLightfv(Light0, 0x1201, [.48f + .42f * daylight, .47f + .41f * daylight, .43f + .39f * daylight, 1f]);
        glFogf(FogDensity, .012f + (weatherPhase == 2 ? .009f : weatherPhase == 3 ? .004f : 0f));
        glClearColor(skyR, skyG, skyB, 1f); glFogfv(FogColor, [skyR, skyG, skyB, 1f]); glClear(ColorBufferBit | DepthBufferBit);
        glMatrixMode(Projection); glLoadIdentity();
        float aspect = Math.Max(1, ClientSize.Width) / (float)Math.Max(1, ClientSize.Height);
        glFrustum(-aspect * .42, aspect * .42, -.42, .42, .55, 110.0);
        glMatrixMode(ModelView); glLoadIdentity();
        // Elevated adventure camera: keeps the hero readable and reveals the route ahead.
        glRotatef(cameraYaw, 0f, 1f, 0f);
        glRotatef(33f, 1f, 0f, 0f); glTranslatef(0f, -2.65f, -6.15f);

        if (owner.SceneInBattle) DrawBattleArena(world, t, owner.SceneBattleX + 2f, owner.SceneBattleZ - .6f);
        else DrawOpenWorld(world, px, py, heroOffsetX, heroOffsetZ, walkPhase, movementSpeed, t);
    }

    private static void AdvanceSpring(ref float position, ref float velocity, float target, float deltaTime)
    {
        if (deltaTime <= 0f) return;
        const float frequency = 8.5f;
        float offset = position - target;
        float combinedVelocity = velocity + frequency * offset;
        float decay = MathF.Exp(-frequency * deltaTime);
        position = target + (offset + combinedVelocity * deltaTime) * decay;
        velocity = (velocity - frequency * combinedVelocity * deltaTime) * decay;
    }

    private void DrawOpenWorld(int world, int px, int py, float heroX, float heroZ, float walkPhase, float movementSpeed, float t)
    {
        glPushMatrix();
        glTranslatef(-heroX, 0f, -heroZ);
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
                if ((world == 1 || world == 5) && tile == '.' && owner.SceneNoise(mapX, mapY) % 4 != 0) DrawGrassTufts(x, z, owner.SceneNoise(mapX, mapY));
                if (tile == 'T') { if (world == 5) DrawJurassicPlant(x, z, owner.SceneNoise(mapX, mapY)); else DrawTree(x, z, owner.SceneNoise(mapX, mapY), world); }
                else if (tile == 'H') DrawBuilding(x, z, owner.SceneNoise(mapX, mapY));
                else if (tile == '~') DrawWater(x, z, t, owner.SceneNoise(mapX, mapY));
                else if (tile == 'L') DrawLava(x, z, t, owner.SceneNoise(mapX, mapY));
                else if (tile == '#' && world == 4) DrawBox(x, .52f, z, .72f, 1.04f, .72f, .34f, .22f, .49f);
                else if (tile == '#') DrawRock(x, z, owner.SceneNoise(mapX, mapY));
                else if (tile == '.' && owner.SceneNoise(mapX, mapY) % 23 == 0) DrawBush(x, z, owner.SceneNoise(mapX, mapY));

                if (tile == 'E' && !owner.SceneEnemyCleared(mapX, mapY))
                {
                    DrawGroundShadow(x, z, world is 5 or 6 ? .55f : .34f, world is 5 or 6 ? .34f : .22f);
                    if (world == 5) DrawDinosaur(x, z, .86f, false, t, owner.SceneCreatureVariantAt(mapX, mapY));
                    else if (world == 6) DrawDragon(x, z, .72f, false, t, owner.SceneCreatureVariantAt(mapX, mapY));
                    else DrawCharacter(x, z, 1.04f, (mapX * 31 + mapY * 17) & 1, false, t, true, 0f);
                }
                if (tile == 'B' && !owner.SceneBossCleared())
                {
                    DrawGroundShadow(x, z, .78f, .48f);
                    if (world == 5) DrawDinosaur(x, z, 1.48f, true, t, owner.SceneEnemyCreatureVariant);
                    else if (world == 6) DrawDragon(x, z, 1.35f, true, t, owner.SceneEnemyCreatureVariant);
                    else DrawCharacter(x, z, 1.42f, 4, false, t, true, 0f);
                }
                if (tile == 'Q') DrawQuestGiver(x, z, world, t);
                if (tile == 'C' && !owner.SceneChestOpened(mapX, mapY)) DrawChest(x, z, t);
                if (tile == 'D') DrawDungeonGate(x, z, t);
                if (tile == 'P') DrawPortal(x, z, t);
                glPopMatrix();
            }
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, px, py), 0f);
        DrawGroundShadow(heroX, heroZ, .46f, .29f);
        DrawCharacter(heroX, heroZ, 1.30f, owner.SceneCharacter, true, t, movementSpeed > .08f, owner.SceneFacingAngle, walkPhase);
        if (owner.SceneHasDragonCompanion || owner.SceneHasDinosaurCompanion) DrawGroundShadow(heroX - 1.35f, heroZ + 1.55f, .42f, .27f);
        if (owner.SceneHasDragonCompanion) DrawDragon(heroX - 1.35f, heroZ + 1.55f, .56f, false, t, owner.SceneCompanionCreatureVariant);
        if (owner.SceneHasDinosaurCompanion) DrawDinosaur(heroX - 1.35f, heroZ + 1.55f, .64f, false, t, owner.SceneCompanionCreatureVariant);
        if (owner.SceneHasIris) DrawIris(heroX + .75f, heroZ + .15f, t);
        glPopMatrix();
        DrawGuideBeacons(t);
        DrawWeather(world, t);
        glPopMatrix();
    }

    private void DrawWeather(int world, float t)
    {
        int phase = ((int)(t / 85f) + world - 1) % 4;
        if (phase == 0) return; // Clear interval.

        bool snow = world == 3;
        bool digitalRain = world == 4;
        bool embers = world == 6;
        int count = phase == 3 ? 112 : 68;
        float fallSpeed = phase == 3 ? 5.2f : 3.1f;
        glDisable(Lighting);
        glBegin(Lines);
        for (int i = 0; i < count; i++)
        {
            uint seed = unchecked((uint)(i + 1) * 0x9E3779B9u + (uint)world * 0x85EBCA6Bu);
            float baseX = (seed % 2400) / 100f - 12f;
            float baseZ = ((seed >> 9) % 1800) / 100f - 9f;
            float drift = snow ? .22f : digitalRain ? -.10f : .38f;
            float x = (baseX + MathF.Sin(t * .7f + i) * drift + 12f) % 24f - 12f;
            float z = (baseZ + MathF.Cos(t * .4f + i * .31f) * .15f + 9f) % 18f - 9f;
            float phaseOffset = ((seed >> 17) % 900) / 100f;
            float y = 8.5f - ((t * fallSpeed + phaseOffset) % 9f);

            if (snow)
            {
                glColor3f(.82f, .91f, 1f);
                glVertex3f(x - .035f, y, z); glVertex3f(x + .035f, y, z);
                glVertex3f(x, y - .035f, z); glVertex3f(x, y + .035f, z);
            }
            else if (digitalRain)
            {
                glColor3f(.18f, .72f, 1f);
                glVertex3f(x, y, z); glVertex3f(x - .035f, y - .52f, z);
            }
            else if (embers)
            {
                float pulse = .55f + .35f * MathF.Sin(t * 3f + i);
                glColor3f(1f, .22f + pulse * .35f, .035f);
                glVertex3f(x, y, z); glVertex3f(x - .04f, y - .16f, z);
            }
            else
            {
                float tint = phase == 3 ? .72f : .52f;
                glColor3f(tint, tint + .12f, tint + .20f);
                glVertex3f(x, y, z); glVertex3f(x - .10f, y - .38f, z);
            }
        }
        glEnd();
        glEnable(Lighting);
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
                if ((world == 1 || world == 5) && owner.SceneNoise(x, z) % 4 != 0) DrawGrassTufts(x, z, owner.SceneNoise(x, z));
                if (Math.Abs(x) > 7 && Math.Abs(z) > 4 && (owner.SceneNoise(x, z) % 5 == 0)) DrawBush(x, z, owner.SceneNoise(x, z));
                if (Math.Abs(x) == 11 && Math.Abs(z) > 2 && z % 3 == 0) DrawTree(x, z, owner.SceneNoise(x, z));
                glPopMatrix();
            }
        float heroXPosition = -2.0f + heroX, heroZPosition = 0.6f + heroZ;
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, heroXPosition, heroZPosition), 0f);
        DrawGroundShadow(heroXPosition, heroZPosition, .48f, .30f);
        DrawCharacter(heroXPosition, heroZPosition, 1.30f, owner.SceneCharacter, true, t, true, owner.SceneFacingAngle, float.NaN, owner.SceneAttackKind, owner.SceneAttackProgress);
        glPopMatrix();
        if (owner.SceneDodgeProgress >= 0f) DrawDodgeTrail(world, owner.SceneDodgeFromX, owner.SceneDodgeFromZ, owner.SceneDodgeToX, owner.SceneDodgeToZ, owner.SceneDodgeProgress, t);
        glPushMatrix(); glTranslatef(0f, GroundHeight(world, 2, -1), 0f);
        DrawGroundShadow(2.2f, -1.0f, owner.SceneEnemyIsBoss ? .8f : .58f, owner.SceneEnemyIsBoss ? .5f : .36f);
        float enemyFlinch = owner.SceneEnemyHit ? .12f + .08f * (float)Math.Sin(t * 42f) : 0f;
        float enemyLungeX = owner.SceneEnemyCharging ? -.22f : 0f;
        if (world == 5) DrawDinosaur(2.2f + enemyLungeX, -1.0f + enemyFlinch, owner.SceneEnemyIsBoss ? 1.55f : 1.02f, owner.SceneEnemyIsBoss, t, owner.SceneEnemyCreatureVariant);
        else if (world == 6) DrawDragon(2.2f + enemyLungeX, -1.0f + enemyFlinch, owner.SceneEnemyIsBoss ? 1.42f : .98f, owner.SceneEnemyIsBoss, t, owner.SceneEnemyCreatureVariant);
        else DrawCharacter(2.2f + enemyLungeX, -1.0f + enemyFlinch, owner.SceneEnemyIsBoss ? 1.5f : 1.05f, owner.SceneEnemyIsBoss ? 4 : 3, false, t, false, -90f);
        if (owner.SceneEnemyHit) DrawImpactBurst(2.2f + enemyLungeX, 1.05f, -1.0f + enemyFlinch, t);
        glPopMatrix();
        if (owner.SceneEnemyCharging || owner.SceneEnemyStunned)
        {
            glPushMatrix(); glTranslatef(2.2f, GroundHeight(world, 2, -1) + .025f, -1f);
            DrawCombatCue(owner.SceneEnemyCharging, t, owner.SceneEnemyIsBoss ? 1.25f : .88f);
            glPopMatrix();
        }
        DrawHealthBar3D(2.2f, owner.SceneEnemyHealthFraction, t);
        if (owner.SceneAttackProgress >= 0f) DrawAttackArc(heroXPosition, GroundHeight(world, heroXPosition, heroZPosition), heroZPosition, owner.SceneFacingAngle, owner.SceneAttackProgress, owner.SceneAttackKind, owner.SceneComboCount);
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

    private static void DrawDodgeTrail(int world, float fromX, float fromZ, float toX, float toZ, float progress, float t)
    {
        glDisable(Lighting); glDisable(Texture2D); glBegin(Lines);
        const int segments = 9;
        for (int i = 0; i < segments; i++)
        {
            float p0 = i / (float)segments, p1 = (i + 1) / (float)segments;
            float x0 = toX + (fromX - toX) * p0, z0 = toZ + (fromZ - toZ) * p0;
            float x1 = toX + (fromX - toX) * p1, z1 = toZ + (fromZ - toZ) * p1;
            float fade = (1f - p0) * (1f - progress * .45f);
            glColor4f(.28f, .82f, 1f, .72f * fade);
            glVertex3f(x0, GroundHeight(world, x0, z0) + .08f + .04f * MathF.Sin(t * 20f + i), z0);
            glVertex3f(x1, GroundHeight(world, x1, z1) + .08f + .04f * MathF.Sin(t * 20f + i + 1), z1);
        }
        glEnd(); glEnable(Lighting);
    }

    private static void DrawAttackArc(float x, float groundY, float z, float facing, float progress, int kind, int combo)
    {
        float sweep = .35f + progress * 2.25f;
        float start = -1.1f;
        float radius = .72f + .40f * MathF.Sin(progress * MathF.PI);
        glPushMatrix(); glTranslatef(x, groundY, z); glRotatef(facing, 0f, 1f, 0f);
        glDisable(Lighting); glDisable(Texture2D);
        float red = kind == 2 ? .20f : combo >= 3 ? 1f : .30f;
        float green = kind == 2 ? .86f : combo >= 3 ? .72f : .92f;
        float blue = 1f;
        glBegin(Lines);
        const int segments = 16;
        for (int i = 0; i < segments; i++)
        {
            float a0 = start + sweep * i / segments, a1 = start + sweep * (i + 1) / segments;
            float r0 = radius * (.76f + .24f * i / segments), r1 = radius * (.76f + .24f * (i + 1) / segments);
            glColor4f(red, green, blue, .84f * (1f - progress * .45f));
            glVertex3f(MathF.Sin(a0) * r0, 1.10f + MathF.Cos(a0) * .42f, .52f + MathF.Cos(a0) * r0 * .35f);
            glVertex3f(MathF.Sin(a1) * r1, 1.10f + MathF.Cos(a1) * .42f, .52f + MathF.Cos(a1) * r1 * .35f);
        }
        glEnd();
        glBegin(Lines);
        for (int i = 0; i < 5; i++)
        {
            float a = start + sweep * (.22f + i * .14f), r = radius * (1.04f + .10f * MathF.Sin(progress * 8f + i));
            glColor4f(1f, .85f, .48f, .72f);
            glVertex3f(MathF.Sin(a) * r, 1.10f + MathF.Cos(a) * .42f, .52f + MathF.Cos(a) * r * .35f);
            glVertex3f(MathF.Sin(a) * (r + .10f), 1.10f + MathF.Cos(a) * .42f + .04f, .52f + MathF.Cos(a) * (r + .10f) * .35f);
        }
        glEnd();
        glEnable(Lighting); glPopMatrix();
    }

    private static void DrawImpactBurst(float x, float y, float z, float t)
    {
        glDisable(Lighting); glDisable(Texture2D); glBegin(Lines);
        for (int i = 0; i < 12; i++)
        {
            float angle = i * MathF.PI / 6f + t * 3f;
            float length = .22f + .08f * (float)Math.Sin(t * 28f + i);
            glColor4f(1f, .62f + .25f * (i % 2), .23f, .9f);
            glVertex3f(x + MathF.Cos(angle) * .10f, y + MathF.Sin(angle) * .10f, z);
            glVertex3f(x + MathF.Cos(angle) * length, y + MathF.Sin(angle) * length, z + .02f);
        }
        glEnd(); glEnable(Lighting);
    }

    private static void DrawGroundShadow(float x, float z, float radiusX, float radiusZ)
    {
        glDisable(Lighting); glDisable(Texture2D);
        glBegin(TriangleFan);
        glColor4f(.015f, .025f, .035f, .24f); glVertex3f(x, .018f, z);
        for (int i = 0; i <= 32; i++)
        {
            double angle = i * Math.PI * 2 / 32;
            float fade = i == 0 || i == 32 ? .015f : .045f;
            glColor4f(.015f, .025f, .035f, fade);
            glVertex3f(x + MathF.Cos((float)angle) * radiusX, .018f, z + MathF.Sin((float)angle) * radiusZ);
        }
        glEnd(); glEnable(Lighting);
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
        (int r, int g, int b)[] palettes = [(78, 99, 58), (102, 91, 75), (166, 186, 192), (77, 79, 103), (76, 100, 57), (105, 76, 60)];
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
                    float leafLitter = WrappedNoise(px, py, 16, (uint)(world * 613 + 29));
                    float shade = .82f + broad * .25f + grain * .11f + detail * .035f;
                    if ((world is 1 or 5) && leafLitter > .78f) shade += .09f;
                    if (world == 3 && grain > .72f) shade += .05f;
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

    private void CreateCreatureTexture()
    {
        uint[] texture = new uint[1]; glGenTextures(1, texture); creatureTexture = texture[0];
        byte[] pixels = new byte[TextureSize * TextureSize * 4];
        for (int y = 0; y < TextureSize; y++)
            for (int x = 0; x < TextureSize; x++)
            {
                float broad = WrappedNoise(x, y, 12, 0xD1A05Au);
                float scaleNoise = WrappedNoise(x, y, 64, 0x5CA1E5u);
                float fine = WrappedNoise(x, y, TextureSize, 0x0F31u);
                float rowOffset = (y % 12 < 6) ? 0f : 6f;
                float cellX = (x + rowOffset) % 12;
                float edge = MathF.Abs(cellX - 6f) + MathF.Abs((y % 12) - 6f) * .82f;
                float scaleRelief = edge > 7.4f ? -.11f : edge < 2.0f ? .045f : 0f;
                byte value = (byte)Math.Clamp((.88f + broad * .12f + scaleNoise * .085f + fine * .035f + scaleRelief) * 255f, 0f, 255f);
                int i = (y * TextureSize + x) * 4;
                pixels[i] = pixels[i + 1] = pixels[i + 2] = value; pixels[i + 3] = 255;
            }
        GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            glBindTexture(Texture2D, creatureTexture);
            glTexParameteri(Texture2D, TextureMinFilter, Linear); glTexParameteri(Texture2D, TextureMagFilter, Linear);
            glTexParameteri(Texture2D, TextureWrapS, Repeat); glTexParameteri(Texture2D, TextureWrapT, Repeat);
            glTexImage2D(Texture2D, 0, 4, TextureSize, TextureSize, 0, Rgba, UnsignedByte, pinned.AddrOfPinnedObject());
        }
        finally { pinned.Free(); }
        glBindTexture(Texture2D, 0);
    }

    private void CreateCharacterTexture()
    {
        uint[] texture = new uint[1];
        glGenTextures(1, texture);
        characterTexture = texture[0];
        byte[] pixels = new byte[TextureSize * TextureSize * 4];
        for (int y = 0; y < TextureSize; y++)
            for (int x = 0; x < TextureSize; x++)
            {
                float fiber = WrappedNoise(x, y, 32, 0x51A7u);
                float weave = (x % 4 == 0 ? -.055f : 0f) + (y % 5 == 0 ? .035f : 0f);
                byte shade = (byte)Math.Clamp((.88f + fiber * .10f + weave) * 255f, 0f, 255f);
                int i = (y * TextureSize + x) * 4;
                pixels[i] = pixels[i + 1] = pixels[i + 2] = shade;
                pixels[i + 3] = 255;
            }
        GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            glBindTexture(Texture2D, characterTexture);
            glTexParameteri(Texture2D, TextureMinFilter, Linear); glTexParameteri(Texture2D, TextureMagFilter, Linear);
            glTexParameteri(Texture2D, TextureWrapS, Repeat); glTexParameteri(Texture2D, TextureWrapT, Repeat);
            glTexImage2D(Texture2D, 0, 4, TextureSize, TextureSize, 0, Rgba, UnsignedByte, pinned.AddrOfPinnedObject());
        }
        finally { pinned.Free(); }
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

    private static void DrawGrassTufts(float x, float z, uint seed)
    {
        float offsetX = ((seed >> 4) % 61) / 100f - .30f;
        float offsetZ = ((seed >> 11) % 61) / 100f - .30f;
        float height = .10f + ((seed >> 19) % 8) / 100f;
        glDisable(Lighting); glBegin(Triangles);
        for (int blade = 0; blade < 3; blade++)
        {
            float bx = x + offsetX + blade * .09f - .09f;
            float bz = z + offsetZ + (blade - 1) * .055f;
            float tint = ((seed >> (blade * 3)) & 7) / 100f;
            glColor3f(.24f + tint, .43f + tint, .16f + tint * .35f);
            glVertex3f(bx - .035f, .012f, bz); glVertex3f(bx + .035f, .012f, bz);
            glVertex3f(bx + ((blade - 1) * .025f), height, bz + .018f);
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
        float green = .30f + ((seed >> 12) % 9) / 100f;
        DrawEllipsoid(x + lean, h * .77f, z, .43f, .49f, .41f, .08f, green, .12f);
        DrawEllipsoid(x - .31f, h * .69f, z + .08f, .31f, .37f, .30f, .11f, green + .035f, .13f);
        DrawEllipsoid(x + .30f, h * .70f, z - .08f, .32f, .35f, .31f, .10f, green - .015f, .12f);
        DrawEllipsoid(x + lean * 1.5f, h * 1.02f, z, .27f, .34f, .27f, .12f, green + .045f, .15f);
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

    private void DrawCharacter(float x, float z, float scale, int character, bool hero, float t, bool walking, float facing, float walkPhase = float.NaN, int attackKind = 0, float attackProgress = -1f)
    {
        float gaitPhase = float.IsNaN(walkPhase) ? t * 10f : walkPhase;
        float swing = walking ? (float)Math.Sin(gaitPhase) * .40f : (float)Math.Sin(t * 1.7f) * .025f;
        bool robot = character is 2 or 4 || (!hero && character == 4);
        (float r, float g, float b) suit = hero ? character switch { 2 => (.16f, .48f, .43f), 3 => (.61f, .20f, .25f), 4 => (.34f, .38f, .47f), _ => (.15f, .40f, .61f) }
            : character == 4 ? (.47f, .17f, .22f) : (.39f, .43f, .36f);
        float bodyBounce = walking ? (1f - MathF.Cos(gaitPhase * 2f)) * .018f : 0f;
        glEnable(Texture2D); glBindTexture(Texture2D, characterTexture);
        glPushMatrix(); glTranslatef(x, bodyBounce, z); glRotatef(facing, 0, 1, 0); glScalef(scale, scale, scale);
        DrawEllipsoid(0, 1.02f, 0, .31f, .45f, .22f, suit.r, suit.g, suit.b);
        DrawEllipsoid(0, .56f, 0, .25f, .17f, .21f, .18f, .21f, .28f);
        DrawEllipsoid(0, 1.39f, 0, .105f, .15f, .11f, .71f, .49f, .35f);
        DrawEllipsoid(0, .73f, 0, .26f, .16f, .20f, suit.r * .82f, suit.g * .82f, suit.b * .82f);
        DrawEllipsoid(-.27f, .69f, .06f, .095f, .10f, .08f, .16f, .18f, .20f);
        DrawEllipsoid(.27f, .69f, .06f, .095f, .10f, .08f, .16f, .18f, .20f);
        // Layered chest plate, collar and utility strap make the explorer read clearly from above.
        DrawEllipsoid(0, 1.05f, .19f, .22f, .25f, .065f, suit.r * .72f, suit.g * .72f, suit.b * .72f);
        DrawEllipsoid(0, 1.34f, .03f, .17f, .09f, .18f, .66f, .69f, .65f);
        DrawBox(-.19f, .99f, .205f, .035f, .38f, .025f, .73f, .59f, .28f);
        DrawEllipsoid(-.29f, 1.34f, .01f, .18f, .14f, .17f, suit.r * .82f, suit.g * .82f, suit.b * .82f);
        DrawEllipsoid(.29f, 1.34f, .01f, .18f, .14f, .17f, suit.r * .82f, suit.g * .82f, suit.b * .82f);
        DrawBox(0, .79f, .214f, .35f, .10f, .05f, .10f, .13f, .17f);
        DrawBox(-.24f, .84f, .18f, .12f, .20f, .10f, .14f, .17f, .20f);
        DrawBox(.24f, .84f, .18f, .12f, .20f, .10f, .14f, .17f, .20f);
        if (robot)
        {
            DrawEllipsoid(0, 1.70f, 0, .25f, .26f, .24f, .40f, .52f, .57f);
            DrawBox(0, 1.70f, .214f, .29f, .09f, .04f, .15f, .91f, 1f);
            DrawEllipsoid(0, 1.35f, 0, .15f, .13f, .15f, .31f, .41f, .47f);
            DrawBox(0, 1.04f, .225f, .33f, .045f, .025f, .15f, .82f, .89f);
            DrawEllipsoid(-.29f, 1.30f, 0, .08f, .11f, .09f, .43f, .56f, .61f);
            DrawEllipsoid(.29f, 1.30f, 0, .08f, .11f, .09f, .43f, .56f, .61f);
        }
        else
        {
            DrawEllipsoid(0, 1.72f, 0, .23f, .26f, .22f, .75f, .52f, .37f);
            DrawEllipsoid(0, 1.82f, -.02f, .24f, .15f, .23f, .18f, .14f, .14f);
            DrawEllipsoid(-.075f, 1.75f, .194f, .025f, .022f, .018f, .12f, .16f, .18f);
            DrawEllipsoid(.075f, 1.75f, .194f, .025f, .022f, .018f, .12f, .16f, .18f);
            DrawEllipsoid(0, 1.68f, .218f, .035f, .045f, .03f, .62f, .38f, .28f);
            DrawEllipsoid(-.226f, 1.70f, 0, .045f, .075f, .07f, .68f, .46f, .32f);
            DrawEllipsoid(.226f, 1.70f, 0, .045f, .075f, .07f, .68f, .46f, .32f);
            DrawEllipsoid(-.073f, 1.755f, .213f, .010f, .012f, .009f, .035f, .055f, .075f);
            DrawEllipsoid(.077f, 1.755f, .213f, .010f, .012f, .009f, .035f, .055f, .075f);
            DrawEllipsoid(-.075f, 1.785f, .195f, .040f, .012f, .02f, .17f, .12f, .10f);
            DrawEllipsoid(.075f, 1.785f, .195f, .040f, .012f, .02f, .17f, .12f, .10f);
            DrawEllipsoid(-.075f, 1.51f, .05f, .026f, .10f, .028f, .63f, .45f, .32f);
            DrawEllipsoid(.075f, 1.51f, .05f, .026f, .10f, .028f, .63f, .45f, .32f);
        }
        DrawEllipsoid(-.38f, 1.32f, 0, .15f, .16f, .15f, suit.r, suit.g, suit.b);
        DrawEllipsoid(.38f, 1.32f, 0, .15f, .16f, .15f, suit.r, suit.g, suit.b);
        float attackPulse = attackProgress < 0f ? 0f : MathF.Sin(MathF.PI * attackProgress);
        float leftArm = attackProgress < 0f ? -.10f - swing : (attackKind == 2 ? -.75f : -.35f) - attackPulse * .78f;
        float rightArm = attackProgress < 0f ? .10f + swing : (attackKind == 2 ? .82f : .25f) + attackPulse * 1.18f;
        DrawLimb(-.40f, 1.29f, leftArm, robot, suit.r, suit.g, suit.b);
        DrawLimb(.40f, 1.29f, rightArm, robot, suit.r, suit.g, suit.b);
        DrawLeg(-.14f, swing, suit.r, suit.g, suit.b);
        DrawLeg(.14f, -swing, suit.r, suit.g, suit.b);
        if (hero && character == 4) DrawEllipsoid(-.36f, 1.06f, -.13f, .22f, .28f, .12f, .71f, .42f, .12f);
        glPopMatrix();
        glDisable(Texture2D);
    }

    private static void DrawDinosaur(float x, float z, float scale, bool alpha, float t, int variant = 0)
    {
        glEnable(Texture2D); glBindTexture(Texture2D, creatureTexture);
        float stride = (float)Math.Sin(t * (alpha ? 3.2 : 5.5)) * (alpha ? .10f : .18f);
        float bodyR = alpha ? .40f : new[] { .34f, .24f, .43f, .19f, .48f }[variant % 5];
        float bodyG = alpha ? .22f : new[] { .31f, .40f, .25f, .34f, .26f }[variant % 5];
        float bodyB = alpha ? .13f : new[] { .19f, .17f, .12f, .45f, .32f }[variant % 5];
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
        glDisable(Texture2D);
    }

    private static void DrawDragon(float x, float z, float scale, bool alpha, float t, int variant = 0)
    {
        glEnable(Texture2D); glBindTexture(Texture2D, creatureTexture);
        float wingbeat = (float)Math.Sin(t * (alpha ? 3.1f : 4.4f)) * (alpha ? 25f : 34f);
        float stride = (float)Math.Sin(t * 4.8f) * .08f;
        float dark = alpha ? .075f : new[] { .075f, .12f, .18f, .10f, .16f }[variant % 5] + (float)Math.Sin(t * .6f) * .008f;
        float green = alpha ? .22f : new[] { .30f, .20f, .48f, .38f, .27f }[variant % 5];
        float blue = alpha ? .30f : new[] { .27f, .52f, .68f, .22f, .60f }[variant % 5];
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
        glDisable(Texture2D);
    }

    private static void DrawDragonWing(float side, float angle)
    {
        glPushMatrix();
        glTranslatef(side * .36f, 1.22f, -.02f);
        glRotatef(angle, 0f, 0f, 1f);
        glScalef(side, 1f, 1f);
        glDisable(Texture2D);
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
        glEnable(Texture2D);
        glPopMatrix();
    }

    private static void DrawLimb(float x, float y, float swing, bool robot, float r, float g, float b)
    {
        glPushMatrix(); glTranslatef(x, y, 0); glRotatef(swing * 57f, 1, 0, 0);
        DrawEllipsoid(0, -.18f, 0, robot ? .105f : .11f, .28f, .11f, r * .86f, g * .86f, b * .86f);
        DrawEllipsoid(0, -.43f, 0, .105f, .10f, .105f, robot ? .60f : .75f, robot ? .68f : .52f, robot ? .70f : .37f);
        DrawEllipsoid(0, -.48f, .045f, .11f, .065f, .13f, .11f, .14f, .19f);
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
        for (int i = 0; i <= 20; i++) { double a = i * Math.PI / 10; float nx = (float)Math.Cos(a), nz = (float)Math.Sin(a); float u = i / 10f; glNormal3f(nx, 0, nz); glTexCoord2f(u, 0f); glVertex3f(x + nx * radius, y + bottom, z + nz * radius); glTexCoord2f(u, 1f); glVertex3f(x + nx * radius * .72f, y + top, z + nz * radius * .72f); }
        glEnd();
    }

    private static void DrawEllipsoid(float x, float y, float z, float rx, float ry, float rz, float r, float g, float b)
    {
        glColor3f(r, g, b);
        const int latitudes = 16, longitudes = 24;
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
        glTexCoord2f((float)(longitude / (Math.PI * 2)), (float)((latitude + Math.PI / 2) / Math.PI));
        glNormal3f(nx, ny, nz); glVertex3f(x + nx * rx, y + ny * ry, z + nz * rz);
    }

    private static void TexturedVertex(float u, float v, float x, float y, float z)
    {
        glTexCoord2f(u, v); glVertex3f(x, y, z);
    }

    private static void DrawBox(float x, float y, float z, float sx, float sy, float sz, float r, float g, float b)
    {
        glPushMatrix(); glTranslatef(x, y, z); glScalef(sx, sy, sz); glColor3f(r, g, b);
        glBegin(Quads);
        glNormal3f(0, 0, 1); TexturedVertex(0, 0, -.5f, -.5f, .5f); TexturedVertex(1, 0, .5f, -.5f, .5f); TexturedVertex(1, 1, .5f, .5f, .5f); TexturedVertex(0, 1, -.5f, .5f, .5f);
        glNormal3f(0, 0, -1); TexturedVertex(0, 0, .5f, -.5f, -.5f); TexturedVertex(1, 0, -.5f, -.5f, -.5f); TexturedVertex(1, 1, -.5f, .5f, -.5f); TexturedVertex(0, 1, .5f, .5f, -.5f);
        glNormal3f(1, 0, 0); TexturedVertex(0, 0, .5f, -.5f, .5f); TexturedVertex(1, 0, .5f, -.5f, -.5f); TexturedVertex(1, 1, .5f, .5f, -.5f); TexturedVertex(0, 1, .5f, .5f, .5f);
        glNormal3f(-1, 0, 0); TexturedVertex(0, 0, -.5f, -.5f, -.5f); TexturedVertex(1, 0, -.5f, -.5f, .5f); TexturedVertex(1, 1, -.5f, .5f, .5f); TexturedVertex(0, 1, -.5f, .5f, -.5f);
        glNormal3f(0, 1, 0); TexturedVertex(0, 0, -.5f, .5f, .5f); TexturedVertex(1, 0, .5f, .5f, .5f); TexturedVertex(1, 1, .5f, .5f, -.5f); TexturedVertex(0, 1, -.5f, .5f, -.5f);
        glNormal3f(0, -1, 0); TexturedVertex(0, 0, -.5f, -.5f, -.5f); TexturedVertex(1, 0, .5f, -.5f, -.5f); TexturedVertex(1, 1, .5f, -.5f, .5f); TexturedVertex(0, 1, -.5f, -.5f, .5f);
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
            if (wglMakeCurrent(dc, context))
            {
                uint[] textures = [.. groundTextures, characterTexture, creatureTexture];
                glDeleteTextures(textures.Length, textures);
            }
            wglMakeCurrent(IntPtr.Zero, IntPtr.Zero); wglDeleteContext(context); context = IntPtr.Zero;
            Array.Clear(groundTextures, 0, groundTextures.Length);
            characterTexture = 0; creatureTexture = 0;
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

