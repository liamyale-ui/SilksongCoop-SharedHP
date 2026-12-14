using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using SSMP.Game.SharedHealth;
using Xunit;

namespace SSMP.Tests;

// Inspect the actual mod assembly. No reference to the Unity runtime is needed.
public class RemoteAttackContractTests {
    [Fact] public void FixRemoteAttackDisablesAllDamageEnemiesBeforeDeferredDestroy() {
        using var stream=File.OpenRead(typeof(HealthWire).Assembly.Location);
        using var pe=new PEReader(stream);
        var md=pe.GetMetadataReader();
        var type=md.TypeDefinitions.Select(md.GetTypeDefinition)
            .Single(t=>md.GetString(t.Name)=="DamageAnimationEffect");
        var fix=type.GetMethods().Select(md.GetMethodDefinition)
            .Single(m=>md.GetString(m.Name)=="FixRemoteAttack");
        var il=pe.GetMethodBody(fix.RelativeVirtualAddress).GetILBytes()!;

        // Resolve generic method instantiations, not just a similarly named call.
        int Call(string name,string? argument=null) {
            for(int i=0;i+4<il.Length;i++) {
                if(il[i]!=0x28 && il[i]!=0x6f)continue; // call / callvirt
                int token=BitConverter.ToInt32(il,i+1);
                if((token>>24) is not (0x2b or 0x0a))continue;
                var handle=MetadataTokens.EntityHandle(token);
                if(argument!=null) {
                    if(handle.Kind!=HandleKind.MethodSpecification)continue;
                    var spec=md.GetMethodSpecification((MethodSpecificationHandle)handle);
                    var sig=md.GetBlobReader(spec.Signature);
                    if(sig.ReadByte()!=0x0a || sig.ReadCompressedInteger()!=1 || sig.ReadByte()!=0x12)continue;
                    var arg=sig.ReadTypeHandle();
                    string actual=arg.Kind==HandleKind.TypeReference
                        ? md.GetString(md.GetTypeReference((TypeReferenceHandle)arg).Name)
                        : md.GetString(md.GetTypeDefinition((TypeDefinitionHandle)arg).Name);
                    if(actual!=argument)continue;
                    handle=spec.Method;
                }
                var method=handle.Kind switch {
                    HandleKind.MethodDefinition=>md.GetMethodDefinition((MethodDefinitionHandle)handle).Name,
                    HandleKind.MemberReference=>md.GetMemberReference((MemberReferenceHandle)handle).Name,
                    _=>default
                };
                if(!method.IsNil && md.GetString(method)==name)return i;
            }
            throw new InvalidOperationException($"Missing {name}<{argument}> in FixRemoteAttack");
        }
        int mark=Call("AddComponentIfNotPresent","RemoteAttackComponent");
        int children=Call("GetComponentsInChildren","DamageEnemies");
        int disable=Call("set_enabled");
        int destroy=Call("Destroy");
        Assert.True(mark<children && children<disable && disable<destroy);
        Assert.Equal(0x17,il[children-1]); // ldc.i4.1: include inactive children
        Assert.Equal(0x16,il[disable-1]);  // ldc.i4.0: enabled = false
    }
}
