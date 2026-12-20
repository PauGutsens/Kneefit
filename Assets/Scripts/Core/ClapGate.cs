namespace KneeFit.Core
{
    public class ClapGate
    {
        readonly float _together;
        readonly float _apart;
        bool _wasApart;

        public ClapGate(float together, float apart)
        {
            _together = together;
            _apart = apart;
        }

        public bool Tick(float palmDistance)
        {
            if (palmDistance >= _apart) _wasApart = true;
            if (!_wasApart || palmDistance > _together) return false;
            _wasApart = false;
            return true;
        }
    }
}
