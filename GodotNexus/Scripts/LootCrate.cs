using Godot;

namespace Nexus.GodotGame;

public partial class LootCrate : StaticBody3D
{
    private int _hitsRemaining = 3;
    private StandardMaterial3D _wood = null!;
    private Label3D? _rewardLabel;
    private bool _broken;

    public string SaveId { get; set; } = "supply";
    public void RestoreBroken() => _broken = true;

    public override void _Ready()
    {
        Name = SaveId;
        AddToGroup("breakables");
        CollisionLayer = _broken ? 0u : 1u;
        CollisionMask = _broken ? 0u : 1u;
        _wood = new StandardMaterial3D { AlbedoColor = new Color(0.34f,0.20f,0.10f), Roughness = 0.88f };
        var steel = new StandardMaterial3D { AlbedoColor = new Color(0.16f,0.24f,0.29f), Metallic = 0.72f, Roughness = 0.28f };
        var glow = new StandardMaterial3D { AlbedoColor = new Color(0.10f,0.75f,0.88f), EmissionEnabled = true, Emission = new Color(0.04f,0.38f,0.56f), Roughness = 0.35f };
        var collider = new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(1.15f,0.95f,0.9f) }, Position = new Vector3(0,0.48f,0), Disabled = _broken };
        AddChild(collider);
        AddPart(new BoxMesh { Size = new Vector3(1.08f,0.88f,0.82f) }, new Vector3(0,0.48f,0), _wood);
        for (int i = -1; i <= 1; i++)
            AddPart(new BoxMesh { Size = new Vector3(0.13f,0.90f,0.86f) }, new Vector3(i * 0.35f,0.48f,0), steel);
        AddPart(new BoxMesh { Size = new Vector3(1.12f,0.08f,0.94f) }, new Vector3(0,0.91f,0), steel);
        AddPart(new BoxMesh { Size = new Vector3(0.48f,0.035f,0.025f) }, new Vector3(0,0.48f,-0.43f), glow);
        _rewardLabel = new Label3D { Text = "3 GOLPES · SUMINISTROS", Position = new Vector3(0,1.35f,0), FontSize = 22, PixelSize = 0.01f, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, Modulate = new Color(0.62f,0.95f,1f), Visible = !_broken };
        AddChild(_rewardLabel);
        if (_broken) foreach (Node child in GetChildren()) if (child is MeshInstance3D mesh) mesh.Visible = false;
    }

    public void Hit()
    {
        if (_broken) return;
        _hitsRemaining--;
        _wood.AlbedoColor = _hitsRemaining == 2 ? new Color(0.52f,0.29f,0.13f) : new Color(0.70f,0.35f,0.16f);
        if (_rewardLabel != null) _rewardLabel.Text = _hitsRemaining > 0 ? $"CAJA · {_hitsRemaining} GOLPES" : "¡SUMINISTROS!";
        if (_hitsRemaining > 0) return;
        _broken = true;
        CollisionLayer = 0;
        CollisionMask = 0;
        foreach (Node child in GetChildren()) if (child is CollisionShape3D shape) shape.Disabled = true;
        var mainNode = GetTree().Root.FindChild("Main",true,false);
        if (mainNode is Main main) main.OnCrateDestroyed(SaveId,25);
        if (_rewardLabel != null) _rewardLabel.Text = "+25 CRÉDITOS";
        GetTree().CreateTimer(0.9).Timeout += QueueFree;
    }

    private void AddPart(Mesh mesh, Vector3 position, Material material)
        => AddChild(new MeshInstance3D { Mesh = mesh, Position = position, MaterialOverride = material });
}
