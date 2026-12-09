using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PatchGenerator;

public struct PatchworkServerConfig
{
    public PatchworkServer[] Servers;
    
    public static PatchworkServerConfig From(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();
        return deserializer.Deserialize<PatchworkServerConfig>(yaml);
    }
}