using Collections_lection;
using System.Net.Cache;

string[] lines = File.ReadAllLines("1.txt");
List<People> result = new List<People>();
foreach (string line in lines)
{
    string[] parts = line.Split(' ');

    People p = new People();
    {
        p.LastName = parts[0];
        p.FirstName = parts[1];
        p.MiddleName = parts[2];
        p.Age = int.Parse(parts[3]);
        p.Weight = int.Parse(parts[4]);
    
    };
    result.Add(p);
    
}
var YoungPeople = result.Where(p => p.Age < 40);
foreach (People a in YoungPeople)
{
    Console.WriteLine($"{a.LastName} {a.FirstName} {a.MiddleName} {a.Age} {a.Weight}");
}
Console.ReadLine();