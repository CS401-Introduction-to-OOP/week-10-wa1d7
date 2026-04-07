namespace Week10_IEnumerable;

public class GameEvent
{
    public int Turn { get; set; }
    public string Description { get; set; }
    public string Type { get; set; }
    public string StatChange { get; set; }

    public override string ToString() => $"Turn {Turn}: {Type}, {Description}, {StatChange}";
}