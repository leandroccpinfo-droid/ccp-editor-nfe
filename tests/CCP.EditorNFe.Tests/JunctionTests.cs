using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using static CCP.EditorNFe.Tests.Program;
using FixtureIni = CCP.EditorNFe.Tests.Fixtures.InitialIni;

namespace CCP.EditorNFe.Tests.Fixtures
{
    // Apenas no executor. A aplicação compila o mesmo algoritmo com origem constante e sem os hooks.
    internal static partial class InitialIni
    {
        internal static string Origin = "";
        internal static Action? Change;
        internal static int Reads;
        static partial void BeforeConfirmation() => Change?.Invoke();
        static partial void BeforeReading() => Reads++;
    }
}

namespace CCP.EditorNFe.Tests
{
    internal static class JunctionTests
    {
        private static readonly WindowsOperationalEnvironment Windows = new();

        internal static void Run()
        {
            using var fixture = new LocalFixture();
            string root = fixture.Root;
            string afm = Directory.CreateDirectory(Path.Combine(root, "AFM-3000")).FullName;
            string arq = Path.Combine(afm, "ARQ");
            string target = Directory.CreateDirectory(Path.Combine(root, "Local ã")).FullName;
            string ini = Path.Combine(target, "CCPinfo.ini");
            string source = Path.Combine(arq, "CCPinfo.ini");
            FixtureIni.Origin = source;
            Directory.CreateDirectory(arq);
            File.WriteAllText(source, "[Empresa]\nLoja=04");
            var direct = FixtureIni.Read();
            Console.WriteLine($"J01 direto: {direct.Result}");
            Test("J01", direct.Store == "04");
            string previous = Path.Combine(root, "Anterior");
            Link(previous, afm);
            FixtureIni.Origin = Path.Combine(previous, "ARQ", "CCPinfo.ini");
            bool refusedAncestor = Rejected();
            FixtureIni.Origin = source;
            File.Delete(source);
            Directory.Delete(arq);

            Link(arq, target);
            File.WriteAllText(ini, "[Empresa]\nLoja=04");
            var hash = SHA256.HashData(File.ReadAllBytes(ini));
            var local = FixtureIni.Read();
            Console.WriteLine($"J02 Junction: {local.Result}");
            Test("J02", local.Store == "04" && hash.SequenceEqual(SHA256.HashData(File.ReadAllBytes(ini))) &&
                WindowsOperationalEnvironment.ReadIni(source).Store == null);
            File.WriteAllText(ini, "[Empresa]\nLoja=1");
            Test("J03", FixtureIni.Read().Store == "01");
            File.WriteAllText(ini, "[Empresa]\nLoja=32");
            var env = new SyntheticEnvironment { IdentifyFromFixture = FixtureIni.Read };
            var validator = new EnvironmentValidator(env);
            var missing = validator.Start();
            Test("J04", !missing.Ready && missing.Configuration.Store == null &&
                missing.Details.Any(d => d.Resource.Contains("32")) &&
                validator.Revalidate(OperationalConfiguration.Default("04")).Ready);
            File.WriteAllText(ini, "[Empresa]\nLoja=1\nLoja=04");
            Test("J05", FixtureIni.Read().Result.Reason.Contains("ambígua"));
            File.Delete(ini);
            Directory.Delete(target);
            Test("J06", Rejected());
            Directory.CreateDirectory(target);
            Test("J07", Rejected());
            File.WriteAllText(ini, "[Empresa]\nLoja=04");
            using (File.Open(ini, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                FixtureIni.Reads = 0;
                var denied = FixtureIni.Read();
                Console.WriteLine($"J08: {denied.Result.Reason}");
                Test("J08", denied.Store == null && denied.Result.Status == Outcome.Unknown &&
                    denied.Result.Reason.Contains("C0000043") && FixtureIni.Reads == 0);
            }

            Test("J09", refusedAncestor);
            string extra = Path.Combine(root, "Extra");
            Link(extra, target);
            Directory.Delete(arq);
            Link(arq, extra);
            Test("J10", Rejected());

            // A cadeia apontaria de volta para AFM-3000\ARQ. Nunca segui-la, nem na limpeza.
            Directory.Delete(arq);
            string cycle = Path.Combine(root, "Ciclo");
            string nested = Path.Combine(cycle, "ARQ");
            Directory.CreateDirectory(nested);
            Link(arq, nested);
            Directory.Delete(nested);
            Directory.Delete(cycle);
            Link(cycle, afm);
            Test("J11", Rejected());
            Directory.Delete(cycle);
            Directory.Delete(arq);
            Classifier();

            Link(arq, target);
            string other = Directory.CreateDirectory(Path.Combine(root, "Alternativo")).FullName;
            File.WriteAllText(Path.Combine(other, "CCPinfo.ini"), "[Empresa]\nLoja=99");
            string ready = Path.Combine(afm, "Nova");
            string saved = Path.Combine(afm, "Antiga");
            Link(ready, other);
            bool moved = false;
            try
            {
                FixtureIni.Change = () => moved = TryMove(() => Directory.Move(arq, saved));
                FixtureIni.Change += () => { if (moved) Directory.Move(ready, arq); };
                Race("J16", () => moved);
            }
            finally
            {
                FixtureIni.Change = null;
                if (moved)
                {
                    Directory.Delete(arq);
                    Directory.Move(saved, arq);
                }
            }

            string original = Path.Combine(target, "Anterior.ini");
            moved = false;
            try
            {
                FixtureIni.Change = () =>
                {
                    moved = TryMove(() => File.Move(ini, original));
                    if (moved) File.WriteAllText(ini, "[Empresa]\nLoja=99");
                };
                Race("J17", () => moved);
            }
            finally
            {
                FixtureIni.Change = null;
                if (moved) File.Move(original, ini, true);
            }
            File.Delete(ini);
            Directory.CreateDirectory(ini);
            bool directory = Rejected();
            Directory.Delete(ini);
            Link(ini, other);
            Test("J18", directory && Rejected());
            Directory.Delete(ini);
            File.WriteAllText(ini, "[Empresa]\nLoja=04");
            var restricted = new[] { "XML", "ACBrMonitorPLUS04", "TEMPOR", "DEBUG.txt" };
            foreach (string name in restricted) Link(Path.Combine(root, name), target);
            Test("J19", restricted.Take(3).All(name =>
            {
                string path = Path.Combine(root, name);
                return !Windows.DirectoryAt(path).Passed && !Windows.Permissions(path, name != "ACBrMonitorPLUS04").Passed;
            }) && !WindowsOperationalEnvironment.ProbeControl(Path.Combine(root, "DEBUG.txt")).Passed &&
                !WindowsOperationalEnvironment.ProbeControl(Path.Combine(root, "TEMPOR", "DEBUG.txt")).Passed);
            env = new SyntheticEnvironment { IdentifyFromFixture = FixtureIni.Read };
            validator = new(env);
            var initial = validator.Start();
            var custom = initial.Configuration with { Xml = SyntheticEnvironment.Custom };
            File.WriteAllText(ini, "[Empresa]\nLoja=01");
            var again = validator.Revalidate(custom);
            Test("J20", initial.Configuration.Store == "04" && again.Ready && again.Configuration == custom &&
                env.Reads == 1 && env.Searches == 2 && validator.Start().Configuration.Store == "01" && env.Reads == 2);
        }

        private static bool Rejected()
        {
            FixtureIni.Reads = 0;
            var result = FixtureIni.Read();
            return result.Store == null && !result.Result.Passed && FixtureIni.Reads == 0;
        }

        private static bool TryMove(Action move)
        {
            try { move(); return true; }
            catch (IOException ex) when ((ex.HResult & 0xffff) == 32)
            {
                Console.WriteLine("Troca recusada pelo Windows: compartilhamento (32).");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Troca recusada pelo Windows: acesso negado.");
                return false;
            }
        }

        private static void Race(string id, Func<bool> moved)
        {
            FixtureIni.Reads = 0;
            bool attempted = false;
            FixtureIni.Change += () => attempted = true;
            var result = FixtureIni.Read();
            Console.WriteLine($"{id}: troca efetuada={moved()}, leituras={FixtureIni.Reads}, loja={result.Store ?? "nenhuma"}");
            Test(id, attempted && (moved() ? result.Store == null && FixtureIni.Reads == 0 :
                result.Store == "04" && FixtureIni.Reads == 1));
        }

        private static void Classifier()
        {
            int opens = 0, queries = 0;
            string? ResolveBuffer(byte[] data, string? mapping = @"\Device\HarddiskVolume3") =>
                InitialIni.WithTarget(data, _ => { queries++; return mapping; }, nt => { opens++; return nt; });
            byte[] local = BufferFor(@"\??\Z:\Local");
            if (ResolveBuffer(local) != @"\Device\HarddiskVolume3\Local" || opens != 1)
                throw new InvalidOperationException("Controle positivo da classificação falhou.");
            opens = queries = 0;
            Test("J12", new uint[] { 0xA000000C, 0x80000001, 0 }.All(tag =>
                ResolveBuffer(BufferFor(@"\??\Z:\Local", tag)) == null) && opens == 0);
            string[] remote = [@"\??\UNC\synthetic.invalid\share", @"\Device\Mup\synthetic.invalid",
                @"\??\GLOBALROOT\Device\HarddiskVolume1", @"\??\Volume{00000000-0000-0000-0000-000000000000}\",
                @"\??\Z:\..\outro", @"\??\Z:\aux", @"\??\Z:\pasta:fluxo", @"\??\Z:relativo"];
            Test("J13", remote.All(path => ResolveBuffer(BufferFor(path)) == null) && opens == 0 && queries == 0);
            Console.WriteLine($"J13: consultas de unidade={queries}, aberturas={opens}");
            string?[] drives = [@"\Device\Mup\synthetic.invalid", @"\Device\LanmanRedirector\synthetic.invalid",
                @"\??\C:\Subst", @"\Device\HarddiskVolume1\pasta", null];
            Test("J14", drives.All(d => ResolveBuffer(local, d) == null) && opens == 0 && queries == drives.Length);
            Console.WriteLine($"J14: consultas simuladas={queries}, aberturas={opens}");
            bool malformed = Enumerable.Range(0, local.Length).All(n => ResolveBuffer(local[..n]) == null);
            foreach (int index in new[] { 4, 8, 10, 12, 14, local.Length - 2 })
            {
                byte[] invalid = local.ToArray();
                invalid[index] = 255;
                malformed &= ResolveBuffer(invalid) == null;
            }
            Test("J15", malformed && opens == 0);
        }

        private static byte[] BufferFor(string substitute, uint tag = 0xA0000003)
        {
            byte[] value = Encoding.Unicode.GetBytes(substitute);
            byte[] buffer = new byte[16 + value.Length + 4];
            BinaryPrimitives.WriteUInt32LittleEndian(buffer, tag);
            BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(4), (ushort)(buffer.Length - 8));
            BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(10), (ushort)value.Length);
            BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(12), (ushort)(value.Length + 2));
            value.CopyTo(buffer, 16);
            return buffer;
        }

        internal static void Link(string link, string target)
        {
            var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"))
            {
                UseShellExecute = false, CreateNoWindow = true,
                WorkingDirectory = Path.GetDirectoryName(link)!
            };
            start.Environment["FIXTURE_LINK"] = link;
            start.Environment["FIXTURE_TARGET"] = target;
            start.ArgumentList.Add("-NoProfile");
            start.ArgumentList.Add("-NonInteractive");
            start.ArgumentList.Add("-Command");
            start.ArgumentList.Add("New-Item -ItemType Junction -Path $env:FIXTURE_LINK -Target $env:FIXTURE_TARGET -ErrorAction Stop | Out-Null");
            using var process = Process.Start(start)!;
            process.WaitForExit();
            if (process.ExitCode != 0 || !File.GetAttributes(link).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("Não foi possível preparar a Junction sintética.");
        }
    }

    internal sealed class LocalFixture : IDisposable
    {
        private readonly WindowsOperationalEnvironment windows = new();
        internal string Root { get; }

        internal LocalFixture()
        {
            if (!windows.DirectoryAt(Path.GetTempPath()).Passed)
                throw new IOException("TEMP não confirmado como local sem redirecionamento.");
            Root = Directory.CreateTempSubdirectory("CCP-002B-").FullName;
        }

        public void Dispose()
        {
            DeleteLocal(new DirectoryInfo(Root));
            if (Directory.Exists(Root)) throw new IOException("Raiz temporária não removida.");
        }

        private void DeleteLocal(DirectoryInfo directory)
        {
            if (!windows.DirectoryAt(directory.FullName).Passed) throw new IOException("Raiz de limpeza insegura.");
            foreach (var item in directory.EnumerateFileSystemInfos())
            {
                if (!item.FullName.StartsWith(Root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Objeto fora da fixture.");
                if (item is DirectoryInfo child && !item.Attributes.HasFlag(FileAttributes.ReparsePoint))
                    DeleteLocal(child);
                else item.Delete(); // Não recursivo: remove a entrada, nunca o conteúdo de uma junção.
            }
            directory.Delete(false);
        }
    }
}
