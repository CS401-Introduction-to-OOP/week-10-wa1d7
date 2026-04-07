namespace Week10_IEnumerable;

public class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int LVL { get; set; }
    public float HP { get; set; }
    public float Gold { get; set; }
    public string Status { get; set; }

    public override string ToString() => $"[{Status}], {Name}, {Role}, Lvl:{LVL}, HP:{HP}, Gold:{Gold}";
}
