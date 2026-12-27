using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace PatchGenerator;

public struct PatchGame : IYamlConvertible
{
    public string Name;
    public string[] TitleIds;
    public string[] Versions;
    
    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotImplementedException();
    }

    public void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty, Name, ScalarStyle.DoubleQuoted, true, false));
        emitter.Emit(new MappingStart(AnchorName.Empty, TagName.Empty, false, MappingStyle.Block));
        foreach (string titleId in TitleIds)
        {
            emitter.Emit(new Scalar(titleId));
            emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
            foreach (string version in Versions)
            {
                emitter.Emit(new Scalar(version));
            }
            emitter.Emit(new SequenceEnd());
        }
        emitter.Emit(new MappingEnd());
    }
}