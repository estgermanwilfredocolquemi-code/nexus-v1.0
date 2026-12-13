using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace NexusWinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var projectRoot = FindGodotProject();
        var godot = FindGodotExecutable();

        if (projectRoot == null || godot == null)
        {
            ApplicationConfiguration.Initialize();
            var details = projectRoot == null
                ? "No se encontró GodotNexus/project.godot junto a la solución."
                : "No se encontró Godot 4.8 edición .NET. Instálalo o configura NEXUS_GODOT_EXE con la ruta a su ejecutable.";
            MessageBox.Show(
                $"NEXUS 3D no pudo iniciarse.\n\n{details}\n\nAbre nexus v1.0.slnx desde la raíz del clon y vuelve a intentarlo.",
                "NEXUS · falta el motor Godot",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = godot,
                Arguments = $"--path \"{projectRoot}\"",
                WorkingDirectory = projectRoot,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            ApplicationConfiguration.Initialize();
            MessageBox.Show(
                $"No se pudo abrir el juego Godot.\n\n{ex.Message}",
                "NEXUS · error al iniciar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static string FindGodotProject()
    {
        var starts = new[] { AppContext.BaseDirectory, Environment.CurrentDirectory };
        foreach (var start in starts)
        {
            var directory = new DirectoryInfo(start);
            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, "GodotNexus");
                if (File.Exists(Path.Combine(candidate, "project.godot")))
                    return candidate;
                directory = directory.Parent;
            }
        }
        return null;
    }

    private static string FindGodotExecutable()
    {
        var configured = new[] { Environment.GetEnvironmentVariable("NEXUS_GODOT_EXE"), Environment.GetEnvironmentVariable("GODOT4") };
        foreach (var path in configured)
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) return path;

        var executableNames = new[] { "Godot_v4.8-stable_mono_win64.exe", "Godot_v4.8-stable_mono_win64_console.exe", "godot4.exe", "godot.exe" };
        var pathEntries = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        foreach (var directory in pathEntries)
            foreach (var name in executableNames)
            {
                var candidate = Path.Combine(directory.Trim('"'), name);
                if (File.Exists(candidate)) return candidate;
            }

        var portable = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Codex", "NEXUS-Entrega", "GodotPortable",
            "Godot_v4.8-stable_mono_win64", "Godot_v4.8-stable_mono_win64.exe");
        return File.Exists(portable) ? portable : null;
    }
}
