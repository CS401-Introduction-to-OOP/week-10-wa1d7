using System.Linq;
namespace Week10_IEnumerable;
class Program
{
    static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
    }
 
    static void Main()
    {
 
        var party = new Party();
        party.Add(new Character { Name="Harry",Role="Mage",LVL=8,  HP=45, Gold=120, Status="Active"  });
        party.Add(new Character { Name="Torfin",Role="Warior",LVL=10, HP=20, Gold=85,  Status="Wounded" });
        party.Add(new Character { Name="Artemida",Role="Archer",  LVL=14,  HP=122, Gold=200, Status="Active"  });
        party.Add(new Character { Name="Muhich", Role="Kliric",   LVL=9,  HP=55, Gold=60,  Status="Active"  });
        party.Add(new Character { Name="Severus Swag", Role="Bad guy",  LVL=6,  HP=10, Gold=350, Status="Wounded" });
        party.Add(new Character { Name="Anna", Role="Paladin", LVL=11, HP=90, Gold=40,  Status="Active"  });
        party.Add(new Character { Name="Egor", Role="Barbarian",  LVL=5,  HP=0,  Gold=15,  Status="Dead"    });
 
        var log = new EventLog();
        log.Add(new GameEvent { Turn=1, Type="Combat",Description="Goblin attack",StatChange="HP -15"});
        log.Add(new GameEvent { Turn=2, Type="Healing", Description="Muhich are healing damaged!",StatChange="HP +20" });
        log.Add(new GameEvent { Turn=3, Type="Treasure", Description="You found the chest omg", StatChange="Gold +50"});
        log.Add(new GameEvent { Turn=4, Type="Combat",   Description="Battle with serafim",StatChange="HP -40"});
        log.Add(new GameEvent { Turn=5, Type="Treasure", Description="Milovanov had rewarded you!",StatChange="Gold +100"});
 
        Header("All Characters");
        foreach (var c in party)
            Console.WriteLine(c);
 
        Header("Active - yield");
        foreach (var c in party.GetActive())
            Console.WriteLine(c);
        
        Header("half hp-> HP < 50 yield");
        foreach (var c in party.GetBelowHP(50))
            Console.WriteLine(c);
 
        Header("All Events");
        foreach (var e in log)
            Console.WriteLine(e);
 
        Header("Battle Events yield");
        foreach (var e in log.GetByType("Combat"))
            Console.WriteLine(e);
 
        
        Header("Linq: lvl > 7, HP sort");
        foreach (var c in party.Where(c => c.LVL > 7).OrderBy(c => c.HP))
            Console.WriteLine(c);
 
        Header("Linq: names of acrive");
        Console.WriteLine(string.Join(", ", party.GetActive().Select(c => c.Name)));
 
        Header("Linq: агрегування");
        Console.WriteLine("Damaged      : " + party.Count(c => c.Status == "Wounded"));
        Console.WriteLine("Max gold : " + party.Max(c => c.Gold));
        Console.WriteLine("Avg lvl: " + party.Average(c => c.LVL).ToString());
 
    }
}