using System.Collections.Generic;

namespace KneeFit.Core
{
    public class HintTimer
    {
        readonly HashSet<int> _learned = new();
        int _current;
        float _since;

        public bool ShouldShow(int step, float time, float delay)
        {
            if (step != _current)
            {
                if (_current != 0) _learned.Add(_current);
                _current = step;
                _since = time;
            }
            return step != 0 && (!_learned.Contains(step) || time - _since >= delay);
        }
    }
}
