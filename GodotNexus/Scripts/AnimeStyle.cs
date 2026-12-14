using Godot;

namespace Nexus.GodotGame;

internal static class AnimeStyle
{
    private static readonly Shader Toon = GD.Load<Shader>("res://Shaders/anime_toon.gdshader");
    private static readonly Shader Outline = GD.Load<Shader>("res://Shaders/anime_outline.gdshader");

    internal static void Apply(Node root, Color ink)
    {
        if (Toon == null || Outline == null) return;
        ApplyRecursive(root, ink);
    }

    private static void ApplyRecursive(Node node, Color ink)
    {
        if (node is MeshInstance3D instance && instance.Mesh != null)
        {
            for (int surface = 0; surface < instance.Mesh.GetSurfaceCount(); surface++)
            {
                if (instance.GetActiveMaterial(surface) is not StandardMaterial3D source) continue;
                var outline = new ShaderMaterial { Shader = Outline };
                outline.SetShaderParameter("ink_color", ink);
                outline.SetShaderParameter("outline_width", 0.018f);
                var toon = new ShaderMaterial { Shader = Toon, NextPass = outline };
                toon.SetShaderParameter("albedo_tint", source.AlbedoColor);
                if (source.AlbedoTexture != null)
                    toon.SetShaderParameter("albedo_texture", source.AlbedoTexture);
                instance.SetSurfaceOverrideMaterial(surface, toon);
            }
        }

        foreach (Node child in node.GetChildren())
            ApplyRecursive(child, ink);
    }
}
