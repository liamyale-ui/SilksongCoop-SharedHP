using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Reflection;
using HutongGames.PlayMaker.Actions;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using SSMP.Util;
namespace SSMP.Game.Client.SharedHealth;

// Replace only the actual HP store. Armor, rejection and damage scaling run first.
internal sealed class HealthHooks : IDisposable {
    readonly HealthClientAddon client;
    readonly List<ILHook> hooks = new();
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    [ThreadStatic] static bool attributedLocal;
    delegate void HitOriginal(HealthManager hm,HitInstance hit);
    delegate void HitWrapper(HitOriginal original,HealthManager hm,HitInstance hit);
    readonly List<Hook> provenance=new();
    static bool Local(HitInstance hit)=>hit.Source && !RemoteAttackComponent.IsRemoteAttack(hit.Source) && (hit.IsHeroDamage || hit.Source.GetComponentInParent<HeroController>());
    static void WithOrigin(HitOriginal original,HealthManager hm,HitInstance hit){
        var previous=attributedLocal;attributedLocal=Local(hit);
        try{original(hm,hit);}finally{attributedLocal=previous;}
    }
    public HealthHooks(HealthClientAddon client) => this.client=client;
    public void Install() {
        try {
            foreach(var method in typeof(HealthManager).GetMethods(Flags)) {
                if(method.Name is "OnEnable" or "OnDisable") {
                    bool enabled=method.Name=="OnEnable";
                    provenance.Add(new Hook(method,(Action<Action<HealthManager>,HealthManager>)((orig,hm)=>{
                        orig(hm); if(enabled)client.Activated(hm); else client.Deactivated(hm);
                    })));
                }
                if(method.Name is "TakeDamage" or "ApplyExtraDamage") {
                    bool hasSource=method.GetParameters()[0].ParameterType==typeof(HitInstance);
                    if(hasSource)provenance.Add(new Hook(method,(HitWrapper)WithOrigin));
                    hooks.Add(new ILHook(method,il=>{
                        var c=new ILCursor(il); int count=0;
                        while(c.TryGotoNext(MoveType.Before,i=>Store(i,"hp"))) {
                            c.Remove();
                            if(hasSource){c.Emit(OpCodes.Ldarg_1);c.EmitDelegate<Action<HealthManager,int,HitInstance>>(WriteHit);}
                            else c.EmitDelegate<Action<HealthManager,int>>((hm,value)=>hm.hp=client.Damage(hm,value,attributedLocal,false));
                            count++;
                        }
                        if(count!=(method.Name=="TakeDamage"?3:1)) throw new InvalidOperationException("Unsupported damage IL: "+method);
                    }));
                }
                if(method.Name=="SendDeathEvent" || (method.Name=="Die" && method.GetParameters().Length==8)) {
                    hooks.Add(new ILHook(method,il=>{
                        var c=new ILCursor(il);var original=c.Next;
                        c.Emit(OpCodes.Ldarg_0);c.EmitDelegate<Func<HealthManager,bool>>(method.Name=="SendDeathEvent" ? client.BlockDeathNotice : client.BlockDeath);
                        c.Emit(OpCodes.Brfalse,original);c.Emit(OpCodes.Ret);
                    }));
                }
            }
            hooks.Add(new ILHook(typeof(SetHP).GetMethod(nameof(SetHP.OnEnter),Flags)!,il=>{
                var c=new ILCursor(il);
                if(!c.TryGotoNext(MoveType.Before,i=>Store(i,"hp"))) throw new InvalidOperationException("Missing SetHP.hp store");
                c.Remove();c.EmitDelegate<Action<HealthManager,int>>((hm,value)=>{if(!client.Reconcile(hm,value))hm.hp=value;});
                if(!c.TryGotoNext(MoveType.Before,i=>Store(i,"isDead")))throw new InvalidOperationException("Missing SetHP.isDead store");
                c.Remove();c.EmitDelegate<Action<HealthManager,bool>>((hm,value)=>{if(!client.Reconcile(hm))hm.SetIsDead(value);});
            }));
        } catch {Dispose();throw;}
    }
    static bool Store(Instruction i,string field)=>i.OpCode==OpCodes.Stfld && i.Operand is FieldReference f && f.DeclaringType.FullName=="HealthManager" && f.Name==field;
    void WriteHit(HealthManager hm,int value,HitInstance hit){
        bool local=Local(hit);
        hm.hp=client.Damage(hm,value,local,hit.NonLethal);
    }
    public void Dispose(){for(int i=hooks.Count-1;i>=0;i--)hooks[i].Dispose();hooks.Clear();for(int i=provenance.Count-1;i>=0;i--)provenance[i].Dispose();provenance.Clear();}
}
