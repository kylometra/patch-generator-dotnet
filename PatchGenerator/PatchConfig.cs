using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PatchGenerator;

public class PatchConfig
{
    // idk if there are more possible options so ive put it in a struct
    public class PatchSettings
    {
        public bool Enabled { get; set; }
    }

    // PPU hash:
    //    Patch name:
    //      Game name:
    //        TitleID:
    //          Game version:
    //            PatchSettings
    public class Versions : Dictionary<string, PatchSettings> { }
    public class Titles : Dictionary<string, Versions> { }
    public class GameNames : Dictionary<string, Titles> { }
    public class PatchNames : Dictionary<string, GameNames> { }
    public class PPUHashes : Dictionary<string, PatchNames> { }
    public class Patches : PPUHashes { }
    public Patches Config { get; set; } = new();

    // idk if this will be needed but i will leave it
    public void AddPatch(
        string ppuHash,
        string patchName,
        string gameName,
        string titleId,
        string gameVersion,
        PatchSettings settings)
    {
        Config.TryAdd(ppuHash, new());
        Config[ppuHash].TryAdd(patchName, new());
        Config[ppuHash][patchName].TryAdd(gameName, new());
        Config[ppuHash][patchName][gameName].TryAdd(titleId, new());
        Config[ppuHash][patchName][gameName][titleId].TryAdd(gameVersion, settings);
    }

    // `settings` will be applied to all patches added
    public void AddAllPatchesFromPatchFile(PatchFile patchFile, PatchSettings settings)
    {
        foreach (var (ppuHash, patchNames) in patchFile.Patches)
        {
            Config.TryAdd(ppuHash, new());
            foreach (var (patchName, patchData) in patchNames)
            {
                Config[ppuHash].TryAdd(patchName, new());
                foreach (var (gameName, titleIds) in patchData.Games)
                {
                    Config[ppuHash][patchName].TryAdd(gameName, new());
                    foreach (var (titleId, versions) in titleIds)
                    {
                        Config[ppuHash][patchName][gameName].TryAdd(titleId, new());
                        foreach (var gameVersion in versions)
                        {
                            // create a new instance of the settings because yamldotnet will try using anchors
                            // to avoid serializing them over and over again which might break something idk
                            Config[ppuHash][patchName][gameName][titleId].TryAdd(
                                gameVersion, 
                                new PatchSettings {
                                    Enabled = settings.Enabled,
                                });
                        }
                    }
                }
            }
        }
    }

    public static PatchConfig From(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .Build();

        return new PatchConfig
        {
            Config = deserializer.Deserialize<Patches>(yaml) ?? new(),
        };
    }

    public void WriteTo(Stream output)
    {
        using var sw = new StreamWriter(output);
        var serializer = new SerializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .Build();

        string yaml = serializer.Serialize(Config, typeof(Patches));
        sw.Write(yaml);
    }

    public void Save(string outputPath)
    {
        using var output = File.Create(outputPath);
        WriteTo(output);
    }
}