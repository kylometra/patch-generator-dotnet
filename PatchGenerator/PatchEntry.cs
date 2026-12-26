using System.Globalization;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace PatchGenerator;

public readonly record struct PatchEntry(PatchType type, uint address, string value) : IYamlConvertible
{
    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotImplementedException();
    }

    public void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
        emitter.Emit(new Scalar(Enum.GetName(typeof(PatchType), type)!.ToLowerInvariant()));
        emitter.Emit(new Scalar("0x"+address.ToString("x8", CultureInfo.InvariantCulture)));
        emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty, value, ScalarStyle.DoubleQuoted, true, false));
        emitter.Emit(new SequenceEnd());
    }
}