using System.Collections;
namespace Week10_IEnumerable;

public class EventLog : IEnumerable<GameEvent>
{
 public List<GameEvent> _list = new List<GameEvent>();
 public void Add(GameEvent e) => _list.Add(e);

 public IEnumerator<GameEvent> GetEnumerator()
 {
  foreach (var e in _list.OrderBy(e => e.Turn))
  {
   yield return e;
  }
  
 }

 IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

 public IEnumerable<GameEvent> GetByType(string type)
 {
  foreach (var e in _list)
  {
   if (e.Type == type)
   {
    yield return e;
   }
  }
 }
}