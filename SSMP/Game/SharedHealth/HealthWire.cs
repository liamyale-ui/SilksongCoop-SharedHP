using System;
using System.IO;
using SSMP.Networking.Packet;
using SSMP.Networking.Packet.Data;
namespace SSMP.Game.SharedHealth;

internal enum HealthChannel { Ready, Hit, State }
// A fresh visit nonce prevents delayed snapshots from binding after a reload.
internal sealed class HealthWire : IPacketData {
    public Guid Visit; public byte Group; public byte Kind; public int Amount; public byte[] Payload=Array.Empty<byte>();
    public bool IsReliable=>true; public bool DropReliableDataIfNewerExists=>false;
    public void WriteData(IPacket p){p.Write(Visit.ToByteArray());p.Write(Group);p.Write(Kind);p.Write(Amount);p.Write(Payload);}
    public void ReadData(IPacket p){Visit=new Guid(p.ReadBytes(16));Group=p.ReadByte();Kind=p.ReadByte();Amount=p.ReadInt();Payload=p.ReadBytes(Kind switch {0=>0,1=>34,2=>43,_=>throw new InvalidDataException()});}
    public static string Scene(byte group)=>group<3?"Tut_01":group==3?"Cog_Dancers_Boss":"";
    public static bool InScene(byte group,string scene)=>group<=3 && string.Equals(Scene(group),scene,StringComparison.OrdinalIgnoreCase);
}
