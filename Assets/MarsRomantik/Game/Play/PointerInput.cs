using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MarsRomantik.Game.Play
{
    /// <summary>Bir karedeki birincil işaretçi: fare sol tuşu ya da ilk parmak.</summary>
    public readonly struct PointerFrame
    {
        public PointerFrame(bool has, bool isTouch, Vector2 position, Vector2 delta, bool pressed, bool wasPressed,
            bool wasReleased, int touchCount, float pinchRatio)
        {
            Has = has;
            IsTouch = isTouch;
            Position = position;
            Delta = delta;
            Pressed = pressed;
            WasPressed = wasPressed;
            WasReleased = wasReleased;
            TouchCount = touchCount;
            PinchRatio = pinchRatio;
        }

        public bool Has { get; }

        /// <summary>Bu kare dokunmatik ekrandan mı.</summary>
        public bool IsTouch { get; }
        public Vector2 Position { get; }
        public Vector2 Delta { get; }
        public bool Pressed { get; }
        public bool WasPressed { get; }
        public bool WasReleased { get; }

        /// <summary>Ekrana değen parmak sayısı.</summary>
        public int TouchCount { get; }

        /// <summary>İki parmak arası uzaklığın önceki kareye oranı (1 değişmedi; &gt; 1 açıldı, yakınlaştır).</summary>
        public float PinchRatio { get; }
    }

    /// <summary>
    /// Fare ve dokunmatik ekranı tek yerden okur (mobil, Ege 2026-12-07). Tarayıcıda dokunuşlar ayrı bir cihazdır (fare
    /// her zaman güncellenmez); bir parmak ekrandayken ya da bu karede kalktıysa dokunuş, değilse fare okunur. Kare başına
    /// bir kez hesaplanır.
    /// </summary>
    public static class PointerInput
    {
        private static int _frame = -1;
        private static PointerFrame _cached;
        private static float _lastPinch;

        /// <summary>Oyunda en az bir dokunuş görüldü: dokunmatik arayüz öğeleri (Rotate düğmesi, geniş dokunma alanı) açılır.</summary>
        public static bool TouchSeen { get; set; }

        /// <summary>
        /// Dokunuştan sonra fare olaylarının yok sayıldığı süre (saniye). Telefon tarayıcıları dokunuşun ardından taklit fare
        /// olayları gönderir; okunsalar karo ilk dokunuşta konar, düğmeye iki kez basılır (QA, 2026-12-07).
        /// </summary>
        public const float SyntheticMouseSeconds = 0.8f;

        private static float _lastTouchTime = -100f;

        /// <summary>
        /// Fare bu karede gerçekten kullanılıyor mu: dokunmatik görülmediyse her zaman; görüldüyse yalnızca son dokunuştan
        /// yeterince sonra ve fare kıpırdadıysa ya da tuşuna basıldıysa (dokunmatik dizüstü). Değilse farenin eski konumu el
        /// ve önizlemeyi oynatmasın.
        /// </summary>
        public static bool MouseActive
        {
            get
            {
                Mouse mouse = Mouse.current;
                if (mouse == null)
                {
                    return false;
                }
                if (!TouchSeen)
                {
                    return true;
                }
                if (Time.unscaledTime - _lastTouchTime < SyntheticMouseSeconds)
                {
                    return false;
                }
                return mouse.delta.ReadValue().sqrMagnitude > 0.01f || mouse.leftButton.isPressed || mouse.rightButton.isPressed
                    || mouse.leftButton.wasReleasedThisFrame || mouse.scroll.ReadValue().sqrMagnitude > 0.001f;
            }
        }

        /// <summary>Bu karenin işaretçisi.</summary>
        public static PointerFrame Current
        {
            get
            {
                if (_frame != Time.frameCount)
                {
                    _frame = Time.frameCount;
                    _cached = Read();
                }
                return _cached;
            }
        }

        private static PointerFrame Read()
        {
            Touchscreen touch = Touchscreen.current;
            if (touch != null)
            {
                int count = 0;
                TouchControl first = null, second = null;
                foreach (TouchControl control in touch.touches)
                {
                    if (control.press.isPressed)
                    {
                        count++;
                        if (first == null)
                        {
                            first = control;
                        }
                        else if (second == null)
                        {
                            second = control;
                        }
                    }
                }
                TouchControl primary = touch.primaryTouch;
                bool released = primary.press.wasReleasedThisFrame;
                if (count > 0 || released)
                {
                    TouchSeen = true;
                    _lastTouchTime = Time.unscaledTime;
                    float pinch = 1f;
                    if (first != null && second != null)
                    {
                        float distance = Vector2.Distance(first.position.ReadValue(), second.position.ReadValue());
                        pinch = _lastPinch > 1f && distance > 1f ? distance / _lastPinch : 1f;
                        _lastPinch = distance;
                    }
                    else
                    {
                        _lastPinch = 0f;
                    }
                    return new PointerFrame(true, true, primary.position.ReadValue(), primary.delta.ReadValue(),
                        primary.press.isPressed, primary.press.wasPressedThisFrame, released, count, pinch);
                }
                _lastPinch = 0f;
            }
            Mouse mouse = Mouse.current;
            if (mouse == null || !MouseActive && TouchSeen)
            {
                return default; // dokunmatikte taklit fare olayları ve farenin eski konumu yok sayılır
            }
            return new PointerFrame(true, false, mouse.position.ReadValue(), mouse.delta.ReadValue(), mouse.leftButton.isPressed,
                mouse.leftButton.wasPressedThisFrame, mouse.leftButton.wasReleasedThisFrame, 0, 1f);
        }
    }
}
