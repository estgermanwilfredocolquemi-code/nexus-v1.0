using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoSemestreNEXUS;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ExpeditionForm());
    }
}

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

internal sealed class ExpeditionRepository
{
    private readonly string connectionString;

    public ExpeditionRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task SaveAsync(Explorer explorer, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.ExpeditionSave (ExplorerName, Energy, Inventory)
            VALUES (@name, @energy, @inventory);
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = explorer.Name;
        command.Parameters.Add("@energy", SqlDbType.Int).Value = explorer.Energy;
        command.Parameters.Add("@inventory", SqlDbType.NVarChar, 1000).Value =
            string.Join(", ", explorer.Inventory);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

internal sealed class ExpeditionForm : Form
{
    private readonly Explorer explorer = new("Mara");
    private readonly Label status = new() { AutoSize = true, Dock = DockStyle.Top };
    private readonly ExpeditionRepository? repository;

    public ExpeditionForm()
    {
        Text = "NEXUS — Expedición";
        Width = 460;
        Height = 220;

        var exploreButton = new Button { Text = "Explorar", Dock = DockStyle.Top };
        var saveButton = new Button { Text = "Guardar en SQL Server", Dock = DockStyle.Top };
        Controls.Add(saveButton);
        Controls.Add(exploreButton);
        Controls.Add(status);

        exploreButton.Click += (_, _) =>
        {
            if (explorer.Explore())
                status.Text = $"Energía: {explorer.Energy} | Hallazgo: Fragmento NEXUS";
            else
                status.Text = "Energía insuficiente para explorar.";
        };

        saveButton.Click += async (_, _) =>
        {
            if (repository is null)
            {
                status.Text = "Configura NEXUS_SQL_CONNECTION para guardar.";
                return;
            }

            try
            {
                await repository.SaveAsync(explorer);
                status.Text = "Partida guardada.";
            }
            catch (SqlException ex)
            {
                status.Text = $"No se pudo guardar: {ex.Message}";
            }
        };

        string? connectionString = Environment.GetEnvironmentVariable("NEXUS_SQL_CONNECTION");
        if (!string.IsNullOrWhiteSpace(connectionString))
            repository = new ExpeditionRepository(connectionString);

        status.Text = $"Explorador: {explorer.Name} | Energía: {explorer.Energy}";
    }
}

