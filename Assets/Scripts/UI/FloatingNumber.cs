using UnityEngine;
using TMPro;
using CashMachine.Core;

namespace CashMachine.UI
{
    public class FloatingNumber : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float _duration = 1f;
        [SerializeField] private float _moveDistance = 100f;
        [SerializeField] private AnimationCurve _moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private AnimationCurve _alphaCurve = AnimationCurve.Linear(0, 1, 1, 0);
        [SerializeField] private AnimationCurve _scaleCurve = AnimationCurve.EaseInOut(0, 1.2f, 1, 0.8f);

        [Header("Components")]
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private CanvasGroup _canvasGroup;

        private Vector3 _startPosition;
        private float _elapsedTime;
        private bool _isAnimating;

        private void Awake()
        {
            if (_text == null)
            {
                _text = GetComponent<TextMeshProUGUI>();
            }

            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }
        }

        /// <summary>
        /// Initializes the floating number with a value
        /// </summary>
        /// <param name="value">The currency value to display</param>
        public void Initialize(double value)
        {
            if (_text != null)
            {
                _text.text = "+" + NumberFormatter.FormatCurrency(value);
            }

            _startPosition = transform.localPosition;
            _elapsedTime = 0f;
            _isAnimating = true;
        }

        /// <summary>
        /// Initializes with custom text
        /// </summary>
        public void Initialize(string text)
        {
            if (_text != null)
            {
                _text.text = text;
            }

            _startPosition = transform.localPosition;
            _elapsedTime = 0f;
            _isAnimating = true;
        }

        private void Update()
        {
            if (!_isAnimating) return;

            _elapsedTime += Time.deltaTime;
            float normalizedTime = _elapsedTime / _duration;

            if (normalizedTime >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            // Animate position (move up)
            float moveProgress = _moveCurve.Evaluate(normalizedTime);
            transform.localPosition = _startPosition + Vector3.up * (_moveDistance * moveProgress);

            // Animate alpha (fade out)
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = _alphaCurve.Evaluate(normalizedTime);
            }

            // Animate scale
            float scale = _scaleCurve.Evaluate(normalizedTime);
            transform.localScale = Vector3.one * scale;
        }

        /// <summary>
        /// Sets the color of the text
        /// </summary>
        public void SetColor(Color color)
        {
            if (_text != null)
            {
                _text.color = color;
            }
        }

        /// <summary>
        /// Stops animation and destroys immediately
        /// </summary>
        public void DestroyImmediate()
        {
            Destroy(gameObject);
        }
    }
}
