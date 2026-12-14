using System;
using System.Collections.Generic;
namespace SSMP.Game.Client.SharedHealth;
internal sealed class VisitBindings<T> where T:class {
    internal readonly Dictionary<(string,int),T> Objects=new();
    internal Guid Token { get; private set; }
    internal int Handle { get; private set; }
    internal void Begin(int handle){Clear();Handle=handle;Token=Guid.NewGuid();}
    internal bool Matches(Guid token,int handle)=>Token!=Guid.Empty && Token==token && Handle==handle;
    internal void Clear(){Objects.Clear();Token=Guid.Empty;Handle=0;}
}
