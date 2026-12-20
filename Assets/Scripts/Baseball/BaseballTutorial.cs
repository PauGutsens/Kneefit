using KneeFit.Core;
using UnityEngine;

namespace KneeFit.Baseball
{
    public class BaseballTutorial : MonoBehaviour
    {
        public enum Step { None, HeelsDown, Wait, RiseNow, Catch }

        [SerializeField] BaseballGame _game;
        [SerializeField] PlayerHeights _heights;
        [SerializeField] TutorialPanel _panel;

        [Header("When to show")]
        [SerializeField] float _hintDelay = 6f;
        [SerializeField] float _warningTime = 3f;

        [Header("Texts")]
        [SerializeField] string _heelsDownText = "Apoya los talones";
        [SerializeField] string _waitText = "Espera la pelota";
        [SerializeField] string _waitOnTiptoeText = "Ponte de puntillas para que lance";
        [SerializeField] string _riseNowText = "¡Ponte de puntillas!";
        [SerializeField] string _catchText = "¡Atrápala!";
        [SerializeField] string _rejectedText = "Ponte de puntillas para atraparla";

        readonly HintTimer _hints = new();
        float _warningUntil = -1f;

        void OnEnable() => _game.OnRejected.AddListener(Warn);
        void OnDisable() => _game.OnRejected.RemoveListener(Warn);

        void Warn() => _warningUntil = Time.time + _warningTime;

        void Update() => _panel.Show(CurrentText());

        string CurrentText()
        {
            if (Time.time < _warningUntil) return _rejectedText;
            if (!_game.Calibrated) return _heights.Instruction;

            bool onTiptoeMode = _game.Profile.throwWhenOnTiptoe;
            RiseGate g = _game.Gate;
            Step step = NextStep(g.Armed, g.Low, _game.BallInFlight, g.Ready, onTiptoeMode);
            return _hints.ShouldShow((int)step, Time.time, _hintDelay) ? TextFor(step, onTiptoeMode) : "";
        }

        public string TextFor(Step step, bool throwWhenOnTiptoe) => step switch
        {
            Step.HeelsDown => _heelsDownText,
            Step.Wait => throwWhenOnTiptoe ? _waitOnTiptoeText : _waitText,
            Step.RiseNow => _riseNowText,
            Step.Catch => _catchText,
            _ => ""
        };

        public static Step NextStep(bool armed, bool low, bool ballInFlight, bool ready, bool throwWhenOnTiptoe)
        {
            if (!armed || (!ballInFlight && !low && !throwWhenOnTiptoe)) return Step.HeelsDown;
            if (!ballInFlight) return Step.Wait;
            return ready ? Step.Catch : Step.RiseNow;
        }
    }
}
