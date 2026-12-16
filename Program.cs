using HikingToursCLI;

const string FilePath = "..\\..\\..\\data\\tours.csv";

List<Tour> tour = new List<Tour>();

using StreamReader stream = new(FilePath);
_ = stream.ReadLine();
while (!stream.EndOfStream) tour.Add(new Tour(stream.ReadLine()));

var howmanytours = tour.Count;
Console.WriteLine($"Túrák száma: {howmanytours} db");

var allparticipants = tour.Sum(t => t.Letszam);
Console.WriteLine($"\nÖsszes résztvevő: {allparticipants} fő");

var longestTour = tour.MaxBy(t => t.Tav_km);
Console.WriteLine($"\nA leghosszabb túra: \n {longestTour.Nev}, {longestTour.Datum.ToString("yyyy.MM.dd.")}, {longestTour.Tav_km:f1} km, {longestTour.Szint_m} m szint, {longestTour.Letszam} fő, túravezető: {longestTour.Vezeto}");

var avgTav = tour.Average(t => t.Tav_km);
Console.WriteLine($"\nAz átlagos táv: {avgTav:f2} km");

var isThereAnyOver30 = tour.Any(t => t.Letszam > 30);
Console.WriteLine($"\n{(isThereAnyOver30 ? "Igen" : "Nem" )} volt olyan túra, amelyen 30 főnél többen vettek részt.");

Console.WriteLine("\nA legfeljebb 10 km-es túrák:");
var max10km = tour.Where(t => t.Tav_km <= 10).OrderBy(t => t.Tav_km);
foreach(var item in max10km) Console.WriteLine($"{item}");

Console.WriteLine("\nHegységenként a túrák száma:");
var countHegyseg = tour.GroupBy(t => t.Hegyseg);
foreach (var grp in countHegyseg) Console.WriteLine($"{grp.Key}: {grp.Count()} db");

Console.WriteLine("\nHegységenként a résztvevők száma:");
foreach (var grp in countHegyseg) Console.WriteLine($"{grp.Key}: {grp.Sum(g => g.Letszam)} fő");

Console.WriteLine("\nTúravezetőnként a leghosszabb túra:");
var groupLead = tour.GroupBy(t => t.Vezeto);
foreach (var grp in groupLead)
{
    Console.Write($"{grp.Key}:");
    var maxPerLead = grp.MaxBy(g => g.Tav_km);
    foreach ( var mnt in grp)
    {
        
        Console.Write($" {maxPerLead:f2}");
        Console.WriteLine();
        break;
    }
}

