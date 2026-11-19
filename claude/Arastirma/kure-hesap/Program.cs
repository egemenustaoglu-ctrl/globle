// Küre Ar-Ge hesapları (oyuna dokunmaz): Kahire beşgenleriyle kaplı küre, geometri denetimi ve bot oyunları.
// Kullanım: dotnet run -c Release [-- json <klasör>] [-- oyun <adet>]
var argv = Environment.GetCommandLineArgs().Skip(1).ToList();
int games = argv.Contains("oyun") ? int.Parse(argv[argv.IndexOf("oyun") + 1]) : 500;

var grids = new Dictionary<int, SphereGrid>();
Console.WriteLine("== Geometri ==");
foreach (int n in new[] { 1, 2, 3, 4 })
{
    grids[n] = SphereGrid.Build(n);
    Console.Write(grids[n].Report());
}

if (argv.Contains("json"))
{
    string dir = argv[argv.IndexOf("json") + 1];
    Directory.CreateDirectory(dir);
    foreach (int n in new[] { 2, 3, 4 })
        File.WriteAllText(Path.Combine(dir, $"kure-{n}.json"), grids[n].ToJson());
    Console.WriteLine($"JSON yazıldı: {dir}");
}

if (games > 0) SphereSim.Report(grids, games);
