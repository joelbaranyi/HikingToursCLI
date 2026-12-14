using System.Text.RegularExpressions;

const string FilePath = "..\\..\\..\\data\\tours.csv";

List<Tour> tours = [];
using StreamReader reader = new(FilePath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()));

Console.WriteLine($"1. feladat: Túrák száma: {tours.Count} db");
var longest = tours.MaxBy(t => t.Distance);


int totalParticipants = tours.Sum(t => t.Participants);
Console.WriteLine($"2. feladat: Összes résztvevő: {totalParticipants} fő");

Console.WriteLine($"3. feladat: A leghosszabb túra:\n\t{longest}");

var lenghtiest = tours.MaxBy(t => t.Distance);
Console.WriteLine($"3. feladat: A leghosszabb túra:\n\t{lenghtiest}");

double averageDistance = tours.Average(t => t.Distance);
Console.WriteLine($"4. feladat: Az átlagos táv: {averageDistance:0.00} km");

bool over30 = tours.Any(t => t.Participants > 30);
if (over30)
{
    Console.WriteLine("5. feladat: Volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
else
{
    Console.WriteLine("5. feladat: Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}

Console.WriteLine("6. feladat: A legfeljebb 10 km-es túrák:");
var shortTours = tours
    .Where(t => t.Distance <= 10)
    .OrderBy(t => t.Distance);
foreach (var tour in shortTours)
{
    Console.WriteLine($"\t{tour.Name}: {tour.Distance:0.0} km");
}

Console.WriteLine("7. feladat: Hegységenként a túrák száma:");
var byMountain = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Count())
.ThenBy(g => g.Key);
foreach (var group in byMountain)
{
    Console.WriteLine($"\t{group.Key}: {group.Count()} db");
}

Console.WriteLine("8. feladat: Hegységenként a résztvevők száma:");
var participantsByMountain = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Sum(t => t.Participants));
foreach (var group in participantsByMountain)
{
    Console.WriteLine($"\t{group.Key}: {group.Sum(t => t.Participants)} fő");
}

Console.WriteLine("9. feladat: Túravezetőnként a leghosszabb túra:");
var byGuide = tours
.GroupBy(t => t.Guide)
.OrderBy(g => g.Key);
foreach (var group in byGuide)
{
    var top = group.MaxBy(t => t.Distance)!;
    Console.WriteLine($"\t{group.Key}: {top.Name} ({top.Distance:0.0} km)");

}




