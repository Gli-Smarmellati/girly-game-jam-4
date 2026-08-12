using FMODUnity;
using Izinspector.Runtime.PropertyAttributes;
using TMPro;
using UnityEngine;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    public class SpeechPlayable : DelegatePlayableBase {
        [SerializeField] private CanvasGroup m_canvasGroup;
        [SerializeField] private TMP_Text m_text;
        [SerializeField, TextArea(2, 4)] private string m_contents;

        [SerializeField] private EventReference m_popSound;

        [SerializeField, ReadOnly] private string[] _words;
        private float _progress;

        private void OnValidate() => _words = m_contents.Split(' ', '\n');

        private void Awake() => m_canvasGroup.alpha = 0;

        public override float GetValue() => _progress;

        public override void SetValue(float evt) {
            _progress = evt;

            m_text.text = string.Join(' ', _words[..(int)(evt * _words.Length)]);

            var wasOn = m_canvasGroup.alpha > 0;
            m_canvasGroup.alpha = m_text.text.Length > 0 ? 1 : 0;
            if (!wasOn && m_canvasGroup.alpha > 0)
                RuntimeManager.PlayOneShot(m_popSound);
        }
    }
}