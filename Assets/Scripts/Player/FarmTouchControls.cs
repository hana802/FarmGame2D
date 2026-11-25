#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace FarmGame2D.Player
{
    internal sealed class FarmTouchControls
    {
        internal enum Control { Up, Left, Down, Right, Bag, Interact, Tool }

        private const int ControlCount = (int)Control.Tool + 1;
        private readonly Rect[] regions = new Rect[ControlCount];
        private int? directionFinger;
        private bool mouseDirectionHeld;
#if UNITY_WEBGL && !UNITY_EDITOR
        private bool? browserHasTouch;

        [DllImport("__Internal")]
        private static extern int FarmBrowserHasTouch();

        public bool Available => browserHasTouch ??= FarmBrowserHasTouch() != 0;
#else
        public bool Available => Application.isMobilePlatform && Input.touchSupported;
#endif

        public Vector2 Movement { get; private set; }
        public bool BagPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool ToolPressed { get; private set; }

        public void Read(bool canPlay, bool canUseTool = false)
        {
            Movement = Vector2.zero;
            BagPressed = InteractPressed = ToolPressed = false;
            if (!canPlay || !Available || !Application.isFocused)
            {
                directionFinger = null;
                mouseDirectionHeld = false;
                return;
            }

            UpdateRegions(canUseTool);
            if (Input.touchCount == 0)
            {
                directionFinger = null;
                ReadMouse();
                return;
            }

            mouseDirectionHeld = false;
            var directionFingerPresent = false;
            for (var i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;

                var point = ToGuiPoint(touch.position);
                var direction = DirectionAt(point);
                if (touch.phase == TouchPhase.Began)
                {
                    if (direction != Vector2.zero && !directionFinger.HasValue) directionFinger = touch.fingerId;
                    ReadActionButtons(point);
                }

                if (touch.fingerId == directionFinger)
                {
                    directionFingerPresent = true;
                    Movement = direction;
                }
            }

            if (!directionFingerPresent) directionFinger = null;
        }

        private void ReadMouse()
        {
            var point = ToGuiPoint(Input.mousePosition);
            var direction = DirectionAt(point);
            if (Input.GetMouseButtonDown(0))
            {
                mouseDirectionHeld = direction != Vector2.zero;
                ReadActionButtons(point);
            }

            mouseDirectionHeld &= Input.GetMouseButton(0);
            if (mouseDirectionHeld) Movement = direction;
        }

        private void ReadActionButtons(Vector2 point)
        {
            BagPressed |= regions[(int)Control.Bag].Contains(point);
            InteractPressed |= regions[(int)Control.Interact].Contains(point);
            ToolPressed |= regions[(int)Control.Tool].Contains(point);
        }

        public Rect Region(Control control) => regions[(int)control];

        public bool Contains(Vector2 screenPoint)
        {
            var point = ToGuiPoint(screenPoint);
            foreach (var region in regions)
            {
                if (region.Contains(point)) return true;
            }

            return false;
        }

        public void UpdateRegions(bool canUseTool)
        {
            var safe = Screen.safeArea;
            var size = Mathf.Min(safe.height * 0.12f, safe.width * 0.125f);
            var gap = size * 0.1f;
            var inset = size * 0.25f;
            var step = size + gap;
            var left = safe.xMin + inset;
            var bottom = Screen.height - safe.yMin - inset - size;
            regions[(int)Control.Up] = new Rect(left + step, bottom - step * 2f, size, size);
            regions[(int)Control.Left] = new Rect(left, bottom - step, size, size);
            regions[(int)Control.Down] = new Rect(left + step, bottom, size, size);
            regions[(int)Control.Right] = new Rect(left + step * 2f, bottom - step, size, size);

            var actionWidth = size * 1.35f;
            var right = safe.xMax - inset - actionWidth;
            regions[(int)Control.Interact] = new Rect(right, bottom, actionWidth, size);
            regions[(int)Control.Tool] = canUseTool ? new Rect(right - actionWidth - gap, bottom, actionWidth, size) : default;
            regions[(int)Control.Bag] = new Rect(right, bottom - step, actionWidth, size);
        }

        private Vector2 DirectionAt(Vector2 point)
        {
            if (regions[(int)Control.Up].Contains(point)) return Vector2.up;
            if (regions[(int)Control.Left].Contains(point)) return Vector2.left;
            if (regions[(int)Control.Down].Contains(point)) return Vector2.down;
            return regions[(int)Control.Right].Contains(point) ? Vector2.right : Vector2.zero;
        }

        private static Vector2 ToGuiPoint(Vector2 point) => new(point.x, Screen.height - point.y);
    }
}
