using System.Collections;
namespace Week10_IEnumerable;

public class Party : IEnumerable<Character>
{
    public List<Character> _list = new List<Character>();
    public void Add(Character c) => _list.Add(c);

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var c in _list)
        {
            yield return c;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Character> GetActive()
    {
        foreach (var c in _list)
        {
            if (c.Status == "Active")
            {
                yield return c;
            }
        }
    }
    public IEnumerable<Character> GetBelowHP(int examp)
    {
        foreach (var c in _list)
        {
            if (c.HP < examp)
            {
                yield return c;
            }
        }
    }
    
}