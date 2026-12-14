using System;
using System.IO;
using SSMP.Networking.Packet;
using SSMP.Networking.Packet.Data;
namespace SSMP.Game.SharedHealth;
internal enum HealthChannel { JoinScene, Welcome, Register, Hit, State, SetPhaseHp, Wave, WaveState }
[Flags] internal enum EntityRole : byte { None=0, Boss=1, Minion=2, WaveMember=4 }
internal sealed class HealthWire : IPacketData {
    public Guid Visit, EntityId;
    public string Scene="", Key="";
    public int Generation, Hp;
    public ulong Serial;
    public EntityRole Role;
    public bool Producer;
    // v3 State has no request scene; Hit has no path. Keep the packet layout and
    // role mask unchanged. A missing phase is legacy phase one, never "any phase".
    internal int BossPhase {
        get=>ParsePhase(Scene);
        set=>Scene=PhaseTag(value);
    }
    internal int HitPhase {
        get=>ParsePhase(Key);
        set=>Key=PhaseTag(value);
    }
    static string PhaseTag(int phase)=>phase switch { 2=>"#2",3=>"#3",4=>"#4",_=>"" };
    static int ParsePhase(string tag)=>tag switch { "#2"=>2,"#3"=>3,"#4"=>4,_=>1 };
    public bool IsReliable=>true;
    public bool DropReliableDataIfNewerExists=>false;
    public HealthWire For(Guid visit) { var copy=(HealthWire)MemberwiseClone(); copy.Visit=visit; return copy; }
    public void WriteData(IPacket p) {
        p.Write((byte)3); p.Write(Visit.ToByteArray()); p.Write(EntityId.ToByteArray());
        p.Write(Scene); p.Write(Key); p.Write(Generation); p.Write(Hp); p.Write(Serial); p.Write((byte)Role); p.Write(Producer);
    }
    public void ReadData(IPacket p) {
        if(p.ReadByte()!=3) throw new InvalidDataException("SharedHP protocol mismatch");
        Visit=new Guid(p.ReadBytes(16)); EntityId=new Guid(p.ReadBytes(16)); Scene=p.ReadString(); Key=p.ReadString();
        Generation=p.ReadInt(); Hp=p.ReadInt(); Serial=p.ReadULong(); Role=(EntityRole)p.ReadByte(); Producer=p.ReadBool();
        if(Scene.Length>256 || Key.Length>512 || ((byte)Role & ~7)!=0) throw new InvalidDataException("Invalid SharedHP fields");
    }
    internal static string Normalize(string? scene)=>(scene??"").Trim().ToUpperInvariant();
}
