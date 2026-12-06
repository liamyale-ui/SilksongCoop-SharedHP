using System;
using System.IO;
namespace SSMP.Networking.Packet.Data;

// Absolute per-member snapshot. Revisions are encounter-wide; replicas track them per member.
internal readonly struct SharedHealthSnapshot {
    public readonly Guid Encounter;
    public readonly int Member, Phase, Hp, Max;
    public readonly ulong Revision;
    public readonly bool Defeated;
    public SharedHealthSnapshot(Guid encounter,int member,int phase,int hp,int max,ulong revision,bool defeated) =>
        (Encounter,Member,Phase,Hp,Max,Revision,Defeated)=(encounter,member,phase,hp,max,revision,defeated);
    public byte[] Encode() {
        using var s=new MemoryStream(); using var w=new BinaryWriter(s);
        w.Write((byte)1); w.Write((byte)2); w.Write(Encounter.ToByteArray()); w.Write(Member); w.Write(Phase); w.Write(Hp); w.Write(Max); w.Write(Revision); w.Write(Defeated); return s.ToArray();
    }
    public static SharedHealthSnapshot Decode(byte[] bytes) {
        using var b=SharedHealthEnvelope.Reader(bytes,43,2);
        var x=new SharedHealthSnapshot(new Guid(b.ReadBytes(16)),b.ReadInt32(),b.ReadInt32(),b.ReadInt32(),b.ReadInt32(),b.ReadUInt64(),b.ReadBoolean());
        if (x.Encounter==Guid.Empty || x.Member<0 || x.Phase<1 || x.Max<1 || x.Hp<0 || x.Hp>x.Max || x.Revision==0 || bytes[42]>1 || (x.Defeated && x.Hp!=0)) throw new InvalidDataException();
        return x;
    }
}

// The receive path never calls the local-intent publisher, even through a synchronous observer.
internal sealed class HealthReplica {
    readonly Guid encounter; readonly int member; readonly Action<SharedHealthEnvelope> send;
    bool applying; readonly Func<ulong> nextSequence;
    public SharedHealthSnapshot State { get; private set; }
    public HealthReplica(Guid encounter,int member,Action<SharedHealthEnvelope> send, Func<ulong> nextSequence) => (this.encounter,this.member,this.send,this.nextSequence)=(encounter,member,send,nextSequence);
    public void LocalHit() { if (!applying && State.Revision!=0 && State.Hp>0 && !State.Defeated) send(new SharedHealthEnvelope(encounter,member,State.Phase,nextSequence())); }
    public bool Receive(byte[] frame,Action? onChanged=null) {
        var next=SharedHealthSnapshot.Decode(frame);
        if (applying || next.Encounter!=encounter || next.Member!=member || next.Revision<=State.Revision || State.Defeated) return false;
        applying=true; try { State=next; onChanged?.Invoke(); } finally { applying=false; } return true;
    }
}
