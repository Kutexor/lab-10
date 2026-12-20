using System.Globalization;
using CsvHelper;

namespace Wpr.Lab10.Bestiary;

public class MonsterLoader
{
    public List<Monster> Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "monsters.csv");
        List<Monster> monsters = new List<Monster>();

        using (StreamReader reader = new StreamReader(path))
        using (CsvReader csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            foreach (Monster monster in csv.GetRecords<Monster>()) monsters.Add(monster);
        }

        return monsters;
    }
}
//yo