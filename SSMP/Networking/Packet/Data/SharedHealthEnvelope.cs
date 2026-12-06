using System;
using System.IO;

namespace SSMP.Networking.Packet.Data;

// Wire v1: little endian, fixed lengths; room/instance is identified by an encounter GUID.
// The transport supplies the authenticated sender, never the payload.
internal readonly struct SharedHealthEnvelope {
    public readonly Guid Encounter;
    public readonly int Member, Phase;
    public readonly ulong Sequence;
    public SharedHealthEnvelope(Guid encounter, int member, int phase, ulong sequence) =>
        (Encounter, Member, Phase, Sequence) = (encounter, member, phase, sequence);
    public byte[] Encode() {
        using var stream = new MemoryStream(); using var w = new BinaryWriter(stream);
        w.Write((byte)1); w.Write((byte)1); w.Write(Encounter.ToByteArray()); w.Write(Member); w.Write(Phase); w.Write(Sequence);
        return stream.ToArray();
    }
    public static SharedHealthEnvelope Decode(byte[] bytes) {
        using var b = Reader(bytes, 34, 1);
        var hit = new SharedHealthEnvelope(new Guid(b.ReadBytes(16)), b.ReadInt32(), b.ReadInt32(), b.ReadUInt64());
        if (hit.Encounter == Guid.Empty || hit.Member < 0 || hit.Phase < 1 || hit.Sequence == 0) throw new InvalidDataException();
        return hit;
    }
    internal static BinaryReader Reader(byte[] bytes,int size,byte kind) {
        if (bytes.Length != size || bytes[0] != 1 || bytes[1] != kind) throw new InvalidDataException("Invalid SharedHealth frame");
        var b = new BinaryReader(new MemoryStream(bytes,false)); b.ReadUInt16(); return b;
    }
}
