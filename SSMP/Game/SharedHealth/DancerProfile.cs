using System;
using System.Text.RegularExpressions;

namespace SSMP.Game.SharedHealth;

// Only the known encounter has this phase table. Never group unrelated bosses by role alone.
internal static class DancerProfile {
    static readonly Regex Path=new(@"^(Dancer%20Control\[[0-9]+\])/Dancer%20([AB])\[0\]:0$");
    public static bool Match(string scene,string key,out string root,out int member) {
        root=string.Empty;
        member=0;
        if(!string.Equals(scene,"COG_DANCERS_BOSS",StringComparison.Ordinal))return false;
        var match=Path.Match(key);
        if(!match.Success)return false;
        root=match.Groups[1].Value;
        member=match.Groups[2].Value=="A"?0:1;
        return true;
    }
}
