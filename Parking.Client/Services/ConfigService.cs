using System.Text.Json;
using Parking.Client.Models;

namespace Parking.Client.Services;

public static class ConfigService
{
    private static readonly string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ParkingSystem");

    private static readonly string file = Path.Combine(folder, "serverconfig.json");
    private static readonly string legacyFile = "serverconfig.json";

    public static string ConfigPath => file;

    public static ServidorConfig Load()
    {
        if (!File.Exists(file))
        {
            Directory.CreateDirectory(folder);

            if (File.Exists(legacyFile))
                File.Copy(legacyFile, file, overwrite: true);
        }

        if (!File.Exists(file))
        {
            var cfg = new ServidorConfig();
            Save(cfg);
            return cfg;
        }

        try
        {
            var json = File.ReadAllText(file);
            return JsonSerializer.Deserialize<ServidorConfig>(json) ?? new ServidorConfig();
        }
        catch
        {
            return new ServidorConfig();
        }
    }

    public static void Save(ServidorConfig cfg)
    {
        Directory.CreateDirectory(folder);

        var json = JsonSerializer.Serialize(cfg, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(file, json);
    }
}
