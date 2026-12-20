using System;
using UnityEngine;

namespace KneeFit.Core
{
    public class RiseGate
    {
        readonly float _lowThreshold;
        readonly float _hysteresis;
        float _low, _high;
        bool _wasReady;

        public RiseGate(float target, float lowThreshold, float hysteresis)
        {
            Target = target;
            _lowThreshold = lowThreshold;
            _hysteresis = hysteresis;
        }

        public float Target { get; set; }
        public float Progress { get; private set; }
        public bool Armed { get; private set; }
        public bool Low { get; private set; }
        public bool Ready => Armed && Progress >= Target;

        public event Action OnReady;
        public event Action OnBackLow;

        public void SetRange(float low, float high)
        {
            _low = low;
            _high = high;
            Armed = true;
            Low = false;
            _wasReady = false;
        }

        public void Consume()
        {
            Armed = false;
            _wasReady = false;
        }

        public void Tick(float height)
        {
            Progress = Mathf.InverseLerp(_low, _high, height);
            if (Progress <= _lowThreshold) Low = true;
            else if (Progress > _lowThreshold + _hysteresis) Low = false;

            if (!Armed && Progress <= _lowThreshold)
            {
                Armed = true;
                OnBackLow?.Invoke();
            }

            bool ready = Ready;
            if (ready && !_wasReady) OnReady?.Invoke();
            _wasReady = ready;
        }
    }
}
