using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Renders above 60 FPS while the 60 Hz game logic keeps its original speed.
    /// Objects moved by the 60 Hz logic are drawn interpolated and put back right after rendering,
    /// so collisions and gameplay never see the smoothed positions.
    public class FpsUnlock : MonoBehaviour
    {
        private class Entry
        {
            public Transform t;
            public Transform parent;
            public Vector3 prev, cur, shown;
            public Quaternion prevR, curR, shownR;
            public float step;
            public float moved;
            public int movedTicks;
            public float frameDrivenUntil;
            public int score;
            public bool movedLastTick;
            public bool ready;
        }

        private const float SnapDistance = 40f;
        private const float SnapAngle = 60f;
        private const int MaxScore = 4;

        private static FpsUnlock instance;
        private static readonly List<Entry> entries = new List<Entry>(2048);
        private static readonly HashSet<int> known = new HashSet<int>();
        private readonly List<Entry> applied = new List<Entry>(512);

        private static int tickFrame = -1;
        private static float tickFixedTime = float.NaN;
        private static int ticks;
        private bool pending;
        private FrameLimiter limiter;
        private int cap;
        private float nextRateCheck;

        public static void Install()
        {
            Application.targetFrameRate = -1;
            DisableVSync();
            if (instance != null) return;
            GameObject go = new GameObject("CupheadUnlockFPS");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<FpsUnlock>();
        }

        /// VSync stays off whatever the saved option says, so G-SYNC/FreeSync can pace the display.
        private static void DisableVSync()
        {
            if (QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;
        }

        /// How many 60 Hz steps ran since the previous frame: none above 60 FPS on most frames, two on some below it.
        public static int Ticks()
        {
            UpdateTicks();
            return ticks;
        }

        private static void UpdateTicks()
        {
            int frame = Time.frameCount;
            if (frame == tickFrame) return;
            tickFrame = frame;
            float now = Time.fixedTime;
            ticks = float.IsNaN(tickFixedTime) ? 1 : Mathf.RoundToInt((now - tickFixedTime) / Time.fixedDeltaTime);
            if (ticks < 0) ticks = 1;
            tickFixedTime = now;
        }

        /// Replaces the 1/24 s (or 1/12 s) step of hand-stepped motion: one step per frame.
        public static float Step()
        {
            return Mathf.Max(Time.deltaTime * 0.9999f, 0.00001f);
        }

        public static WaitForFrameTimePersistent PerFrame(float frameTime, bool useUnalteredTime)
        {
            return new PerFrameWait(useUnalteredTime);
        }

        public static void Register(Component c)
        {
            Transform t = c.transform;
            if (t is RectTransform || !known.Add(t.GetInstanceID())) return;
            Entry e = new Entry();
            e.t = t;
            entries.Add(e);
        }

        private void Awake()
        {
            Canvas.willRenderCanvases += OnBeforeRender;
            Camera.onPreCull += OnCameraPreCull;
        }

        private void OnEnable()
        {
            StartCoroutine(EndOfFrameLoop());
        }

        private void OnDestroy()
        {
            Canvas.willRenderCanvases -= OnBeforeRender;
            Camera.onPreCull -= OnCameraPreCull;
            Restore();
        }

        private void FixedUpdate() { Restore(); }

        private void Update()
        {
            DisableVSync();
            UpdateCap();
            UpdateTicks();
            Restore();
        }

        /// Follows the monitor: the window may move to another one, or its refresh rate may change.
        private void UpdateCap()
        {
            if (Time.unscaledTime < nextRateCheck) return;
            nextRateCheck = Time.unscaledTime + 1f;
            int rate = 0;
            try
            {
                rate = DisplayRate.Current();
                if (limiter == null) limiter = new FrameLimiter();
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            if (rate == 0) rate = Screen.currentResolution.refreshRate;
            cap = DisplayRate.CapFor(rate);
            // Only used where the Windows functions are missing.
            int unityCap = limiter == null && cap > 0 ? cap : -1;
            if (Application.targetFrameRate != unityCap) Application.targetFrameRate = unityCap;
        }

        /// The last point before the frame is presented, which keeps the time between presented frames even.
        private void LimitFrameRate()
        {
            if (limiter == null || cap <= 0) return;
            GL.Flush();
            limiter.Wait(cap);
        }

        private void LateUpdate() { pending = true; }

        private void OnCameraPreCull(Camera cam) { OnBeforeRender(); }

        private void OnBeforeRender()
        {
            if (!pending) return;
            pending = false;
            Smooth();
        }

        private IEnumerator EndOfFrameLoop()
        {
            WaitForEndOfFrame wait = new WaitForEndOfFrame();
            while (true)
            {
                yield return wait;
                Restore();
                LimitFrameRate();
            }
        }

        private void Smooth()
        {
            float now = Time.unscaledTime;
            float alpha = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
#if ULTRAWIDE
            Wide.HideParked();
#endif
            int live = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                Entry e = entries[i];
                if (e.t == null)
                {
                    if (!ReferenceEquals(e.t, null)) known.Remove(e.t.GetInstanceID());
                    continue;
                }
                entries[live++] = e;
                Track(e, now);
                if (e.score < 2 || now < e.frameDrivenUntil || !e.movedLastTick) continue;
                e.t.localPosition = Vector3.Lerp(e.prev, e.cur, alpha);
                e.t.localRotation = Quaternion.Slerp(e.prevR, e.curR, alpha);
                // Read back: Unity normalises rotations, and Restore compares exact values.
                e.shown = e.t.localPosition;
                e.shownR = e.t.localRotation;
                applied.Add(e);
            }
            entries.RemoveRange(live, entries.Count - live);
#if ULTRAWIDE
            Wide.SyncLayers();
#endif
        }

        private static void Track(Entry e, float now)
        {
            bool moved = false;
            Vector3 p = e.cur;
            Quaternion r = e.curR;
            if (!e.ready || e.t.hasChanged)
            {
                e.t.hasChanged = false;
                p = e.t.localPosition;
                r = e.t.localRotation;
                Transform parent = e.t.parent;
                if (!e.ready || !ReferenceEquals(parent, e.parent) || !e.t.gameObject.activeInHierarchy)
                {
                    e.ready = true;
                    e.parent = parent;
                    e.step = 0f;
                    e.movedLastTick = false;
                    Snap(e, p, r);
                    return;
                }
                moved = !Same(p, e.cur) || !Same(r, e.curR);
            }

            if (ticks == 0)
            {
                if (moved)
                {
                    // Already moves on every rendered frame: leave it alone.
                    e.frameDrivenUntil = now + 0.5f;
                    e.score = 0;
                    e.movedLastTick = false;
                    Snap(e, p, r);
                }
                else if (e.movedLastTick && e.score < MaxScore)
                {
                    e.score++;
                }
                return;
            }

            if (!moved)
            {
                Snap(e, e.cur, e.curR);
                e.step = 0f;
                e.moved = 0f;
                e.movedLastTick = false;
                return;
            }

            Classify(e, p, r);
            float step = Vector3.Distance(p, e.cur) / ticks;
            bool teleport = (step > SnapDistance && step > e.step * 3f) || Quaternion.Angle(r, e.curR) > SnapAngle * ticks;
            e.step = step;
            e.movedLastTick = true;
            if (teleport)
            {
                Snap(e, p, r);
                return;
            }
            float last = 1f - 1f / ticks;
            e.prev = ticks == 1 ? e.cur : Vector3.Lerp(e.cur, p, last);
            e.prevR = ticks == 1 ? e.curR : Quaternion.Slerp(e.curR, r, last);
            e.cur = p;
            e.curR = r;
        }

        /// Below 60 FPS every frame has a step, so the test is how far the object moves on frames with one step
        /// and with two: 60 Hz logic moves it in proportion to the steps, per-frame code moves it evenly.
        private static void Classify(Entry e, Vector3 p, Quaternion r)
        {
            float moved = Vector3.Distance(p, e.cur);
            if (moved < 0.001f) moved = Quaternion.Angle(r, e.curR);
            if (e.moved > 0f && moved > 0f && e.movedTicks != ticks)
            {
                float ratio = moved / e.moved;
                float expected = (float)ticks / e.movedTicks;
                bool stepped = Mathf.Abs(ratio - expected) < Mathf.Abs(ratio - 1f);
                if (stepped && e.score < MaxScore) e.score++;
                else if (!stepped && e.score > 0) e.score--;
            }
            e.moved = moved;
            e.movedTicks = ticks;
        }

        private static void Snap(Entry e, Vector3 p, Quaternion r)
        {
            e.prev = p;
            e.cur = p;
            e.prevR = r;
            e.curR = r;
        }

        private void Restore()
        {
#if ULTRAWIDE
            Wide.ShowParked();
#endif
            if (applied.Count == 0) return;
            for (int i = 0; i < applied.Count; i++)
            {
                Entry e = applied[i];
                if (e.t == null) continue;
                // If something else wrote to the object meanwhile, that value wins.
                bool own = ReferenceEquals(e.t.parent, e.parent);
                bool pos = own && Same(e.t.localPosition, e.shown);
                bool rot = own && Same(e.t.localRotation, e.shownR);
                if (pos) e.t.localPosition = e.cur;
                if (rot) e.t.localRotation = e.curR;
                if (pos && rot) e.t.hasChanged = false;
            }
            applied.Clear();
        }

        private static bool Same(Vector3 a, Vector3 b)
        {
            return a.x == b.x && a.y == b.y && a.z == b.z;
        }

        private static bool Same(Quaternion a, Quaternion b)
        {
            return a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
        }
    }

    /// Resumes on the next frame and reports the time that really passed.
    public class PerFrameWait : WaitForFrameTimePersistent, IEnumerator
    {
        private bool waited;

        public PerFrameWait(bool useUnalteredTime) : base(0f, useUnalteredTime) { }

        object IEnumerator.Current { get { return null; } }

        bool IEnumerator.MoveNext()
        {
            waited = !waited;
            if (waited) return true;
            frameTime = deltaTime();
            accumulator = 0f;
            return false;
        }

        void IEnumerator.Reset() { waited = false; }
    }
}
