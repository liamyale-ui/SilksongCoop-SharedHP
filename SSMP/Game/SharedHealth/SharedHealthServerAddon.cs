using System;
using System.Collections.Generic;
using SSMP.Api.Server;
using SSMP.Game.Server.SharedHealth;
using SSMP.Game.Settings;
using SSMP.Networking.Packet.Data;
namespace SSMP.Game.SharedHealth;
internal sealed class SharedHealthServerAddon : ServerAddon {
    protected override string Name=>"SharedHP"; protected override string Version=>"3.0";
    public override uint ApiVersion=>1; public override bool NeedsNetwork=>true;
    readonly SharedHealthOptions options;
    public SharedHealthServerAddon(SharedHealthOptions options)=>this.options=options;
    sealed class Room {
        public readonly Dictionary<ushort,Guid> Peers=new(); public readonly SceneAuthority Authority;
        public Room(SharedHealthOptions options,string scene)=>Authority=new(options,scene);
    }
    public override void Initialize(IServerApi api) {
        var tx=api.NetServer.GetNetworkSender<HealthChannel>(this);
        var rx=api.NetServer.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        var rooms=new Dictionary<string,Room>(); var gate=new object();
        void Send(HealthChannel c,HealthWire w,ushort id) {
            try { tx.SendCollectionData(c,w,id); }catch(InvalidOperationException){ /* disconnected */ }
        }
        void Roster(Room r) {
            var snapshot=r.Authority.Snapshot();
            foreach(var peer in r.Peers){
                Send(HealthChannel.Welcome,new HealthWire{Visit=peer.Value,Producer=r.Authority.Producer==peer.Value},peer.Key);
                foreach(var wave in r.Authority.Waves())Send(HealthChannel.WaveState,wave.For(peer.Value),peer.Key);
                foreach(var state in snapshot)Send(HealthChannel.State,state.For(peer.Value),peer.Key);
            }
        }
        void Process(HealthChannel c,ushort id,HealthWire w) { lock(gate){
            if(w.Visit==Guid.Empty||!api.ServerManager.TryGetPlayer(id,out var p))return;
            var scene=HealthWire.Normalize(p.CurrentScene);
            if(scene.Length==0||scene!=w.Scene)return;
            if(c==HealthChannel.JoinScene){
                if(!rooms.TryGetValue(scene,out var room))rooms.Add(scene,room=new Room(options,scene));
                if(room.Peers.TryGetValue(id,out var old)){if(old!=w.Visit)return;}
                else {if(room.Peers.ContainsValue(w.Visit))return;room.Peers.Add(id,w.Visit);room.Authority.Join(w.Visit);}
                Roster(room);return;
            }
            if(!rooms.TryGetValue(scene,out var r)||!r.Peers.TryGetValue(id,out var visit)||visit!=w.Visit)return;
            // Zero HP is a lookup, never a registration. Reply only to the requesting visitor.
            if(c==HealthChannel.Register && w.Hp==0) {
                var cached=r.Authority.Lookup(w.Key);
                if(cached!=null)Send(HealthChannel.State,cached.For(visit),id);
                return;
            }
            if(c==HealthChannel.Wave){var wave=r.Authority.Wave(visit,w.Key,w.Generation,w.Hp==0);
                if(wave!=null)foreach(var peer in r.Peers)Send(HealthChannel.WaveState,wave.For(peer.Value),peer.Key);return;}
            var result=c==HealthChannel.Register?r.Authority.Register(visit,w.Key,w.Generation,w.Hp,w.Role):
                c==HealthChannel.SetPhaseHp?r.Authority.SetPhaseHp(visit,w.EntityId,w.Generation,w.Serial,w.Hp):
                r.Authority.Hit(visit,w.EntityId,w.Generation,w.Serial,w.Hp,w.HitPhase);
            if(result==null && c==HealthChannel.Register && visit==r.Authority.Producer) {
                // A producer taking over mid-pool may have missed a generation.
                var canonical=r.Authority.Lookup(w.Key);
                if(canonical!=null)Send(HealthChannel.State,canonical.For(visit),id);
                return;
            }
            if(result!=null)foreach(var state in r.Authority.Affected(result))
                foreach(var peer in r.Peers)Send(HealthChannel.State,state.For(peer.Value),peer.Key);
        }}
        foreach(var c in new[]{HealthChannel.JoinScene,HealthChannel.Register,HealthChannel.Hit,HealthChannel.SetPhaseHp,HealthChannel.Wave})
            rx.RegisterPacketHandler<HealthWire>(c,(id,w)=>Process(c,id,w));
        void Leave(IServerPlayer p){lock(gate){ string? empty=null;
            foreach(var pair in rooms){var r=pair.Value;if(!r.Peers.TryGetValue(p.Id,out var v))continue;
                r.Peers.Remove(p.Id);r.Authority.Leave(v);if(r.Peers.Count==0)empty=pair.Key;else Roster(r);break;}
            if(empty!=null)rooms.Remove(empty);
        }}
        api.ServerManager.PlayerLeaveSceneEvent+=Leave;api.ServerManager.PlayerDisconnectEvent+=Leave;
        api.ServerManager.ServerShutdownEvent+=()=>{lock(gate)rooms.Clear();};
    }
}
