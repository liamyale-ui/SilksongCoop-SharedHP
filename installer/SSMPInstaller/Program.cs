using Microsoft.Win32;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

internal static class Program {
    const string Game = "Hollow Knight Silksong";
    const string Digest = "40cae4a8d308175846cf52748d2c8b8580659169564a0c2622dc3fde04d9f0ae";
    static int Main(string[] args) {
        try {
            if (args.Length > 1) throw new ArgumentException("Uso: instalador [carpeta del juego]");
            string? target = args.Length == 1 ? args[0] : Detect();
            Console.WriteLine("Cierra Silksong antes de instalar. No se descargan archivos.");
            if (target != null) Console.WriteLine($"Destino: {target}\nPulsa Enter para confirmar o pega otra carpeta:");
            else Console.WriteLine("No se encontró el juego. Pega su carpeta de instalación:");
            var answer = Console.ReadLine() ?? throw new IOException("No se recibió confirmación.");
            if (!string.IsNullOrWhiteSpace(answer)) target = answer.Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(target) || !Regex.IsMatch(target, @"^[A-Za-z]:[\\/]"))
                throw new IOException("Se requiere una ruta local absoluta.");
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(target));
            var marker = Path.Combine(root, Game + ".exe");
            if (!File.Exists(marker)) throw new IOException($"Destino no válido: falta {Game}.exe. No se instaló nada.");
            NoLinks(marker);
            Install(root);
            return 0;
        } catch (Exception e) { Console.Error.WriteLine("Instalación no completada: " + e.Message); return 1; }
        finally { Console.WriteLine("Presiona Enter para salir..."); Console.ReadLine(); }
    }

    static string? Detect() {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var folder in new[]{Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.ProgramFiles})
            roots.Add(Path.Combine(Environment.GetFolderPath(folder), "Steam"));
        foreach (var (key,value) in new[]{(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath"),
                 (@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam","InstallPath"),
                 (@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam","InstallPath")}) {
            try { if (Registry.GetValue(key,value,null) is string s) roots.Add(s); }
            catch (UnauthorizedAccessException) { } catch (System.Security.SecurityException) { }
        }
        var libraries = new HashSet<string>(roots,StringComparer.OrdinalIgnoreCase);
        foreach (var steam in roots) {
            try {
                foreach (var line in File.ReadLines(Path.Combine(steam,"steamapps","libraryfolders.vdf"))) {
                    var m = Regex.Match(line,"^\\s*\"(?:path|[0-9]+)\"\\s+\"(?<p>(?:\\\\.|[^\"\\\\])+)\"",RegexOptions.IgnoreCase);
                    if (m.Success) libraries.Add(m.Groups["p"].Value.Replace(@"\\", @"\"));
                }
            } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        return libraries.Select(p=>Path.Combine(p,"steamapps","common",Game)).FirstOrDefault(p=>File.Exists(Path.Combine(p,Game+".exe")));
    }

    static void NoLinks(string path) {
        for (string? p=path; p!=null; p=Path.GetDirectoryName(p)) {
            try { if ((File.GetAttributes(p) & FileAttributes.ReparsePoint)!=0) throw new IOException("Enlace o junction no permitido: "+p); }
            catch (FileNotFoundException) { } catch (DirectoryNotFoundException) { }
        }
    }
    static void Install(string root) {
        using var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip") ?? throw new InvalidDataException("Falta payload.zip");
        if (!Convert.ToHexString(SHA256.HashData(data)).Equals(Digest,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Hash del payload incorrecto");
        data.Position=0; using var zip=new ZipArchive(data,ZipArchiveMode.Read);
        var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var plan=new List<(ZipArchiveEntry entry,string dest,bool dir)>();
        foreach(var entry in zip.Entries) {
            bool dir=entry.FullName.EndsWith('/'); var name=entry.FullName.TrimEnd('/');
            if(name.Split('/').Any(s=>s.Length==0||s=="."||s==".."||!Regex.IsMatch(s,@"^[A-Za-z0-9_.-]+$"))) throw new InvalidDataException(name);
            string dest=Path.GetFullPath(Path.Combine(root,name));
            if(!dest.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||!seen.Add(dest)) throw new InvalidDataException(name);
            NoLinks(dest); plan.Add((entry,dest,dir));
        }
        var cfg=Path.Combine(root,@"BepInEx\config\ssmp.cfg");
        if(File.Exists(cfg)) {
            string bak=cfg+".bak"; for(int i=1;File.Exists(bak);i++) bak=cfg+".bak."+i;
            NoLinks(bak); File.Copy(cfg,bak,false); Console.WriteLine("Copia de seguridad: "+bak);
        }
        int count=0;
        foreach(var (entry,dest,dir) in plan) {
            NoLinks(dest); if(dir){Directory.CreateDirectory(dest);continue;}
            var parent=Path.GetDirectoryName(dest)!; Directory.CreateDirectory(parent);
            var tmp=Path.Combine(parent,Guid.NewGuid()+".ssmp-tmp");
            try {
                using(var output=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                    using var input=entry.Open(); input.CopyTo(output);
                    if(output.Length!=entry.Length) throw new InvalidDataException(entry.FullName);
                }
                File.Move(tmp,dest,true);
            } finally { if(File.Exists(tmp)) File.Delete(tmp); }
            count++; Console.WriteLine("Instalado: "+entry.FullName);
        }
        Console.WriteLine($"Instalación completada: {count} archivos en {root}");
    }
}
