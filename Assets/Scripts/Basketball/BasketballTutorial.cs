using KneeFit.Core;
using UnityEngine;

namespace KneeFit.Basketball
{
    public class BasketballTutorial : MonoBehaviour
    {
        public enum Step { None, Grab, StandUp, Throw, SitDown }

        [SerializeField] BasketballGame _game;
        [SerializeField] StandUpDetector _standUp;
        [SerializeField] TutorialPanel _panel;

        [Header("When to show")]
        [SerializeField] float _hintDelay = 6f;
        [SerializeField] float _warningTime = 3f;

        [Header("Texts")]
        [SerializeField] string _grabText = "Coge una bola del soporte";
        [SerializeField] string _standUpText = "Levántate de la silla";
        [SerializeField] string _throwText = "¡Lanza a canasta!";
        [SerializeField] string _sitDownText = "Siéntate en la silla";
        [SerializeField] string _throwTooEarlyText = "Levántate antes de lanzar";

        readonly HintTimer _hints = new();
        float _warningUntil = -1f;
        string _warning = "";

        void OnEnable() => _game.OnNeedStandUp.AddListener(Warn);
        void OnDisable() => _game.OnNeedStandUp.RemoveListener(Warn);

        void Warn()
        {
            _warning = _standUp.Armed ? _throwTooEarlyText : _sitDownText;
            _warningUntil = Time.time + _warningTime;
        }

        void Update() => _panel.Show(CurrentText());

        string CurrentText()
        {
            if (Time.time < _warningUntil) return _warning;
            if (!_standUp.Calibrated) return _standUp.CalibrationInstruction;

            Step step = NextStep(_game.Holding, _standUp.Armed, _standUp.ReadyToThrow, _game.CanGrabFromRack);
            return _hints.ShouldShow((int)step, Time.time, _hintDelay) ? TextFor(step) : "";
        }

        string TextFor(Step step) => step switch
        {
            Step.Grab => _grabText,
            Step.StandUp => _standUpText,
            Step.Throw => _throwText,
            Step.SitDown => _sitDownText,
            _ => ""
        };

        public static Step NextStep(bool holding, bool armed, bool readyToThrow, bool canGrab)
        {
            if (holding) return readyToThrow ? Step.Throw : Step.StandUp;
            return armed && canGrab ? Step.Grab : Step.SitDown;
        }
    }
}
