using System;
using Godot;

namespace Nexus.GodotGame;

/// <summary>Original creature silhouettes for the six NEXUS realities.</summary>
internal static class CreatureModels
{
    private static readonly Texture2D FineSurface = CreateFineSurface();

    internal static void ApplySurfaceDetail(StandardMaterial3D material)
    {
        if (material.Metallic > 0.45f) return;
        material.AlbedoTexture = FineSurface;
        material.Uv1Scale = new Vector3(2.2f, 2.2f, 2.2f);
    }

    private static Texture2D CreateFineSurface()
    {
        const int size = 128;
        var image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        uint state = 0x51F15E5Du;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                state ^= state << 13; state ^= state >> 17; state ^= state << 5;
                float grain = (state & 255) / 255f;
                float broad = 0.5f + 0.5f * Mathf.Sin(x * 0.21f + Mathf.Sin(y * 0.13f));
                float value = Mathf.Clamp(0.86f + (grain - 0.5f) * 0.14f + (broad - 0.5f) * 0.06f, 0.68f, 1f);
                image.SetPixel(x, y, new Color(value, value, value, 1f));
            }
        return ImageTexture.CreateFromImage(image);
    }

    private static float ScaleForModel(string resourcePath)
    {
        string path = resourcePath.ToLowerInvariant();
        if (path.Contains("/dragons/"))
        {
            if (path.Contains("eastern-dragon")) return 0.42f;
            if (path.Contains("sea-dragon")) return 0.48f;
            if (path.Contains("hydra")) return 0.40f;
            if (path.Contains("hatchling")) return 1.6f;
            if (path.Contains("sleeping-dragon")) return 0.24f;
            return 0.32f;
        }

        return path switch
        {
            var p when p.Contains("tyrannosaurus-rex") => 0.65f,
            var p when p.Contains("triceratops") => 0.72f,
            var p when p.Contains("stegosaurus") => 0.55f,
            var p when p.Contains("brachiosaurus") => 0.18f,
            var p when p.Contains("ankylosaurus") => 1.10f,
            var p when p.Contains("parasaurolophus") => 0.60f,
            var p when p.Contains("velociraptor") => 1.75f,
            var p when p.Contains("pteranodon") => 0.75f,
            var p when p.Contains("diplodocus") => 0.10f,
            var p when p.Contains("iguanodon") => 0.60f,
            var p when p.Contains("edmontosaurus") => 0.52f,
            var p when p.Contains("corythosaurus") => 0.64f,
            var p when p.Contains("pachycephalosaurus") => 1.00f,
            var p when p.Contains("kentrosaurus") => 1.05f,
            var p when p.Contains("edmontonia") => 0.95f,
            var p when p.Contains("amargasaurus") => 0.60f,
            var p when p.Contains("therizinosaurus") => 0.40f,
            var p when p.Contains("protoceratops") => 1.55f,
            var p when p.Contains("psittacosaurus") => 1.50f,
            var p when p.Contains("styracosaurus") => 0.90f,
            var p when p.Contains("spinosaurus") => 0.18f,
            var p when p.Contains("giganotosaurus") => 0.19f,
            var p when p.Contains("allosaurus") => 0.72f,
            var p when p.Contains("carnotaurus") => 0.78f,
            var p when p.Contains("utahraptor") => 0.95f,
            var p when p.Contains("dilophosaurus") => 0.90f,
            var p when p.Contains("baryonyx") => 0.58f,
            var p when p.Contains("ceratosaurus") => 0.92f,
            var p when p.Contains("deinonychus") => 1.70f,
            var p when p.Contains("albertosaurus") => 0.66f,
            var p when p.Contains("microraptor") => 1.80f,
            var p when p.Contains("compsognathus") => 1.80f,
            _ => 1f
        };
    }

    private static bool TryAddModel(Node3D root, string resourcePath, float scale)
    {
        if (!ResourceLoader.Exists(resourcePath)) return false;
        var scene = GD.Load<PackedScene>(resourcePath);
        if (scene == null) return false;
        var imported = scene.Instantiate();
        if (imported is not Node3D model) { imported.QueueFree(); return false; }
        model.Name = "ImportedLicensedModel";
        model.Scale = Vector3.One * scale;
        model.Rotation = new Vector3(0f, Mathf.Pi, 0f);
        root.AddChild(model);
        return true;
    }

    internal static AnimationPlayer? FindAnimationPlayer(Node root)
    {
        if (root is AnimationPlayer player) return player;
        foreach (Node child in root.GetChildren())
        {
            var found = FindAnimationPlayer(child);
            if (found != null) return found;
        }
        return null;
    }

    internal static StandardMaterial3D Build(Node3D root, int dimension, Color accent, string? selectedModelPath = null)
    {
        foreach (Node child in root.GetChildren()) child.Free();
        var hide = Mat(new Color(0.17f, 0.19f, 0.20f), 0.92f);
        var hideLight = Mat(accent.Darkened(0.22f), 0.84f);
        var armor = Mat(new Color(0.12f, 0.17f, 0.21f), 0.38f, 0.62f);
        var glow = Mat(accent.Lightened(0.20f), 0.26f, 0.14f);
        glow.EmissionEnabled = true;
        glow.Emission = accent * 0.42f;
        if (!string.IsNullOrWhiteSpace(selectedModelPath) && TryAddModel(root, selectedModelPath, ScaleForModel(selectedModelPath)))
            return hide;
        switch (dimension)
        {
            case 1:
                if (!TryAddModel(root, "res://Assets/Models/Zombies/zombie-walker.glb", 1f))
                    BuildInfected(root, hide, hideLight, armor, glow);
                return hide;
            case 2: BuildIceWarden(root, hide, hideLight, armor, glow); return hide;
            case 3: BuildSentinel(root, armor, glow); return armor;
            case 4:
                if (!TryAddModel(root, "res://Assets/Models/Dinosaurs/velociraptor.glb", 1.75f))
                    BuildRaptor(root, hideLight, armor, glow);
                return hideLight;
            case 5: BuildDragon(root, hide, hideLight, armor, glow); return hide;
            default: BuildRaider(root, hide, hideLight, armor, glow); return hide;
        }
    }

    private static void BuildRaider(Node3D root, Material skin, Material cloth, Material armor, Material glow)
    {
        Body(root, skin, cloth, armor, glow, false);
        AddBox(root, new Vector3(0.46f, .44f, .22f), new Vector3(0, 1.32f, -.015f), armor);
        AddBox(root, new Vector3(.19f,.22f,.13f), new Vector3(-.29f,1.13f,-.04f), glow);
        AddCapsule(root, .085f, .45f, new Vector3(.47f,.93f,-.04f), armor, new Vector3(0,0,-.25f));
    }

    private static void BuildInfected(Node3D root, Material skin, Material cloth, Material armor, Material glow)
    {
        Body(root, skin, cloth, armor, glow, true);
        AddSphere(root, new Vector3(.03f,1.78f,-.015f), new Vector3(.23f,.26f,.21f), skin);
        AddCapsule(root,.055f,.42f,new Vector3(-.34f,1.10f,0),skin,new Vector3(0,0,.30f));
        AddCapsule(root,.052f,.40f,new Vector3(.34f,1.05f,0),skin,new Vector3(0,0,-.36f));
        AddSphere(root,new Vector3(-.10f,1.82f,-.205f),new Vector3(.045f,.028f,.018f),glow);
        AddSphere(root,new Vector3(.09f,1.79f,-.205f),new Vector3(.045f,.028f,.018f),glow);
        for(int i=0;i<5;i++)
            AddCone(root,.025f,.13f,new Vector3(-.30f+i*.15f,1.53f,-.02f),armor,new Vector3(0,0,(i%2==0?-.28f:.22f)));
    }

    private static void BuildIceWarden(Node3D root, Material hide, Material pale, Material armor, Material glow)
    {
        Body(root,hide,pale,armor,glow,false);
        AddSphere(root,new Vector3(0,1.0f,0),new Vector3(.56f,.62f,.40f),pale);
        for(int side=-1;side<=1;side+=2)
        {
            AddCone(root,.10f,.48f,new Vector3(side*.34f,1.55f,.01f),glow,new Vector3(0,0,-side*.54f));
            AddCone(root,.08f,.34f,new Vector3(side*.34f,1.19f,-.02f),armor,new Vector3(0,0,side*.45f));
        }
        AddSphere(root,new Vector3(0,1.75f,-.15f),new Vector3(.31f,.32f,.26f),hide);
        AddSphere(root,new Vector3(-.11f,1.79f,-.39f),new Vector3(.045f,.035f,.025f),glow);
        AddSphere(root,new Vector3(.11f,1.79f,-.39f),new Vector3(.045f,.035f,.025f),glow);
        for(int i=0;i<7;i++) AddCone(root,.055f,.30f,new Vector3(-.30f+i*.10f,1.48f,.29f),glow,new Vector3(0,0,.18f));
    }

    private static void BuildSentinel(Node3D root, Material armor, Material glow)
    {
        AddCapsule(root,.34f,1.10f,new Vector3(0,1.04f,0),armor);
        AddSphere(root,new Vector3(0,1.78f,0),new Vector3(.28f,.27f,.24f),armor);
        AddBox(root,new Vector3(.38f,.12f,.045f),new Vector3(0,1.80f,-.235f),glow);
        AddBox(root,new Vector3(.68f,.16f,.38f),new Vector3(0,1.45f,0),glow);
        for(int side=-1;side<=1;side+=2)
        {
            AddCapsule(root,.12f,.65f,new Vector3(side*.43f,1.15f,0),armor,new Vector3(0,0,side*.08f));
            AddSphere(root,new Vector3(side*.46f,.77f,-.02f),new Vector3(.14f,.14f,.14f),glow);
            AddCapsule(root,.14f,.72f,new Vector3(side*.16f,.48f,0),armor);
            AddBox(root,new Vector3(.30f,.18f,.42f),new Vector3(side*.16f,.12f,-.07f),armor);
            AddBox(root,new Vector3(.06f,.40f,.07f),new Vector3(side*.16f,.95f,-.17f),glow);
        }
        AddCone(root,.16f,.55f,new Vector3(0,.98f,-.36f),armor,new Vector3(Mathf.Pi/2,0,0));
    }

    private static void BuildRaptor(Node3D root, Material scales, Material armor, Material glow)
    {
        AddSphere(root,new Vector3(0,.92f,0),new Vector3(.46f,.43f,.76f),scales);
        AddCapsule(root,.20f,.90f,new Vector3(0,1.17f,-.45f),scales,new Vector3(-.48f,0,0));
        AddSphere(root,new Vector3(0,1.48f,-.89f),new Vector3(.28f,.25f,.40f),scales);
        AddSphere(root,new Vector3(0,1.33f,-1.22f),new Vector3(.21f,.13f,.40f),armor);
        AddSphere(root,new Vector3(-.13f,1.55f,-1.12f),new Vector3(.055f,.045f,.035f),glow);
        AddSphere(root,new Vector3(.13f,1.55f,-1.12f),new Vector3(.055f,.045f,.035f),glow);
        AddCapsule(root,.12f,1.20f,new Vector3(0,.86f,.82f),scales,new Vector3(.8f,0,0));
        for(int side=-1;side<=1;side+=2)
        {
            AddCapsule(root,.14f,.66f,new Vector3(side*.30f,.53f,.35f),scales,new Vector3(.25f,0,side*.06f));
            AddSphere(root,new Vector3(side*.31f,.17f,.13f),new Vector3(.21f,.13f,.31f),armor);
            for(int claw=0;claw<3;claw++) AddCone(root,.025f,.18f,new Vector3(side*.31f+(claw-1)*.12f,.11f,-.10f),glow,new Vector3(-Mathf.Pi/2,0,0));
            AddCapsule(root,.07f,.40f,new Vector3(side*.31f,1.03f,-.37f),scales,new Vector3(.35f,0,side*.5f));
        }
        for(int i=0;i<9;i++)
            AddCone(root,.055f,.20f,new Vector3(0,1.29f-i*.055f,-.47f+i*.17f),armor,new Vector3(.25f,0,0));
        for(int i=0;i<6;i++)
            AddSphere(root,new Vector3((i%2==0?-.34f:.34f),.98f+(i%3)*.13f,.30f-i*.10f),new Vector3(.07f,.055f,.09f),glow);
    }

    private static void BuildDragon(Node3D root, Material scales, Material belly, Material armor, Material glow)
    {
        AddSphere(root,new Vector3(0,.92f,.05f),new Vector3(.49f,.40f,.70f),scales);
        AddSphere(root,new Vector3(0,.83f,-.31f),new Vector3(.39f,.29f,.47f),belly);
        AddCapsule(root,.18f,.83f,new Vector3(0,1.19f,-.38f),scales,new Vector3(-.40f,0,0));
        AddSphere(root,new Vector3(0,1.47f,-.77f),new Vector3(.27f,.24f,.35f),scales);
        AddSphere(root,new Vector3(0,1.31f,-1.04f),new Vector3(.22f,.11f,.27f),belly);
        for(int side=-1;side<=1;side+=2)
        {
            AddSphere(root,new Vector3(side*.14f,1.52f,-.98f),new Vector3(.045f,.035f,.028f),glow);
            AddCone(root,.06f,.31f,new Vector3(side*.16f,1.69f,-.70f),armor,new Vector3(0,0,-side*.35f));
            var wing=new Node3D { Position=new Vector3(side*.34f,1.22f,.02f) }; root.AddChild(wing);
            var membrane=Mat(new Color(.11f,.24f,.31f,.86f),.62f); membrane.Transparency=BaseMaterial3D.TransparencyEnum.Alpha; membrane.CullMode=BaseMaterial3D.CullModeEnum.Disabled;
            var plane=new MeshInstance3D { Mesh=new PlaneMesh { Size=new Vector2(1.25f,.95f),SubdivideWidth=3,SubdivideDepth=2 },Position=new Vector3(side*.55f,.05f,.04f),Rotation=new Vector3(0,0,side*.28f),MaterialOverride=membrane };
            wing.AddChild(plane);
            for(int rib=0;rib<4;rib++) AddCapsule(wing,.025f,.85f,new Vector3(side*(.24f+rib*.17f),-.02f,.01f),armor,new Vector3(0,0,-side*(.24f+rib*.07f)));
            AddSphere(root,new Vector3(side*.29f,.55f,.35f),new Vector3(.14f,.29f,.17f),scales);
        }
        for(int i=0;i<11;i++)
            AddCone(root,.045f,.17f,new Vector3(0,1.28f-i*.045f,.22f+i*.16f),armor,new Vector3(0,0,.25f));
        AddCapsule(root,.13f,1.16f,new Vector3(0,.77f,.88f),scales,new Vector3(.72f,0,0));
        AddCone(root,.16f,.36f,new Vector3(0,.72f,1.42f),glow,new Vector3(Mathf.Pi/2,0,0));
    }

    private static void Body(Node3D root,Material skin,Material cloth,Material armor,Material glow,bool hunched)
    {
        AddCapsule(root,.31f,.92f,new Vector3(0,1.04f,0),cloth);
        AddSphere(root,new Vector3(0,1.30f,.005f),new Vector3(.42f,.30f,.33f),armor);
        AddSphere(root,new Vector3(0,1.79f,0),new Vector3(.23f,.28f,.22f),skin);
        AddBox(root,new Vector3(.42f,.19f,.14f),new Vector3(0,.82f,-.015f),armor);
        AddBox(root,new Vector3(.11f,.13f,.035f),new Vector3(0,.82f,-.095f),glow);
        for(int side=-1;side<=1;side+=2)
        {
            AddCapsule(root,.13f,.76f,new Vector3(side*.42f,1.08f,0),cloth,new Vector3(0,0,side*.08f));
            AddSphere(root,new Vector3(side*.42f,.66f,-.01f),new Vector3(.14f,.14f,.13f),skin);
            for(int finger=0;finger<4;finger++)
                AddCapsule(root,.022f,.18f,new Vector3(side*.42f+(finger-1.5f)*.052f,.53f,-.06f),skin,new Vector3(.18f,0,0));
            AddCapsule(root,.13f,.78f,new Vector3(side*.16f,.47f,0),skin,new Vector3(hunched?.12f:0,0,0));
            AddBox(root,new Vector3(.30f,.18f,.42f),new Vector3(side*.16f,.08f,-.055f),armor);
            AddSphere(root,new Vector3(side*.10f,1.82f,-.19f),new Vector3(.035f,.028f,.02f),glow);
        }
        for(int i=0;i<3;i++) AddBox(root,new Vector3(.55f-i*.08f,.035f,.04f),new Vector3(0,1.25f-i*.07f,-.32f),skin);
    }

    private static void AddCapsule(Node3D p,float radius,float height,Vector3 pos,Material mat,Vector3? rot=null)
        => Part(p,new CapsuleMesh { Radius=radius,Height=height,RadialSegments=24,Rings=12 },pos,mat,rot);
    private static void AddSphere(Node3D p,Vector3 pos,Vector3 scale,Material mat)
        => Part(p,new SphereMesh { Radius=1,Height=2,RadialSegments=32,Rings=20 },pos,mat,null,scale);
    private static void AddBox(Node3D p,Vector3 size,Vector3 pos,Material mat)
        => Part(p,new BoxMesh { Size=size },pos,mat);
    private static void AddCone(Node3D p,float radius,float height,Vector3 pos,Material mat,Vector3? rot=null)
        => Part(p,new CylinderMesh { TopRadius=0.005f,BottomRadius=radius,Height=height,RadialSegments=12 },pos,mat,rot);
    private static void Part(Node3D parent,Mesh mesh,Vector3 pos,Material material,Vector3? rot=null,Vector3? scale=null)
    {
        var part=new MeshInstance3D { Mesh=mesh,Position=pos,MaterialOverride=material };
        if(rot.HasValue) part.Rotation=rot.Value;
        if(scale.HasValue) part.Scale=scale.Value;
        parent.AddChild(part);
    }
    private static StandardMaterial3D Mat(Color c,float roughness,float metallic=0.02f)
    {
        var material = new StandardMaterial3D { AlbedoColor=c,Roughness=roughness,Metallic=metallic,ClearcoatEnabled=true,Clearcoat=.08f };
        ApplySurfaceDetail(material);
        return material;
    }
}
