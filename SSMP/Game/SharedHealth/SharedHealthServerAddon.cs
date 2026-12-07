using System;
using System.Collections.Generic;
using SSMP.Api.Server;
using SSMP.Game.Server.SharedHealth;
using SSMP.Game.Settings;
using SSMP.Networking.Packet.Data;
namespace SSMP.Game.SharedHealth;

internal sealed class SharedHealthServerAddon : ServerAddon {
    protected override string Name=>"SharedHP"; protected override string Version=>"2.0"; public override uint ApiVersion=>1; public override bool NeedsNetwork=>true;
    readonly SharedHealthOptions options; readonly object gate=new();
    sealed class Room {public readonly EncounterAuthority Auth; public readonly Dictionary<ushort,Guid> Visits=new(); public Room(EncounterAuthority a)=>Auth=a;}
    readonly Dictionary<byte,Room> rooms=new();
    public SharedHealthServerAddon(SharedHealthOptions o)=>options=o;
    public override void Initialize(IServerApi api){
        var tx=api.NetServer.GetNetworkSender<HealthChannel>(this);var rx=api.NetServer.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        void Push(byte group,Room room){foreach(var peer in room.Visits) for(int i=0;i<(group==3?2:1);i++){
            try {tx.SendCollectionData(HealthChannel.State,new HealthWire{Visit=peer.Value,Group=group,Kind=2,Payload=room.Auth.Snapshot(i).Encode()},peer.Key);} catch(InvalidOperationException){/* disconnected before flush */}
        }}
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.Ready,(id,w)=>{lock(gate){
            if(w.Kind!=0||w.Visit==Guid.Empty||!api.ServerManager.TryGetPlayer(id,out var p)||!HealthWire.InScene(w.Group,p.CurrentScene))return;
            if(!rooms.TryGetValue(w.Group,out var room)) rooms[w.Group]=room=new Room(new EncounterAuthority(options,w.Group==3,1,w.Group==3?2:1,w.Group==3?new[]{190,220,220,180}:new[]{w.Group==2?45:12}));
            if(room.Visits.TryGetValue(id,out var old)){if(old!=w.Visit)return;}else {room.Visits.Add(id,w.Visit);room.Auth.SetReady(w.Visit,true);}Push(w.Group,room);
        }});
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.Hit,(id,w)=>{lock(gate){if(w.Kind!=1||!rooms.TryGetValue(w.Group,out var room)||!room.Visits.TryGetValue(id,out var visit)||visit!=w.Visit||!api.ServerManager.TryGetPlayer(id,out var p)||!HealthWire.InScene(w.Group,p.CurrentScene))return;
            if(room.Auth.Hit(visit,SharedHealthEnvelope.Decode(w.Payload),w.Amount))Push(w.Group,room);
        }});
        void Leave(IServerPlayer player){lock(gate){for(byte g=0;g<4;g++){if(!rooms.TryGetValue(g,out var room)||!room.Visits.Remove(player.Id,out var visit))continue;room.Auth.SetReady(visit,false);if(room.Visits.Count==0)rooms.Remove(g);else Push(g,room);}}}
        api.ServerManager.PlayerLeaveSceneEvent+=Leave;api.ServerManager.PlayerDisconnectEvent+=Leave;api.ServerManager.ServerShutdownEvent+=()=>{lock(gate)rooms.Clear();};
    }
}
