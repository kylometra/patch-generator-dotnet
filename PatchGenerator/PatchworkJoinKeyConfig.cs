using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PatchGenerator;

public struct PatchworkJoinKeyConfig
{
    public bool EnableJoinKey;
    public string? JoinKey;

    public static PatchworkJoinKeyConfig From(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();
        return deserializer.Deserialize<PatchworkJoinKeyConfig>(yaml);
    }
}