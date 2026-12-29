using System;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace CupheadUnlockFPS
{
    /// Fills the sides of the stages without a layer table. Each side is drawn by two cameras: one shows the scenery next to
    /// the edge reflected, so both halves of the join match, and one continues the real characters and shots over it.
    /// Characters, shots and HUD are never reflected. The sides then fade into black.
    public static partial class Wide
    {
        /// An unused layer of the game. Scenery without colliders moves to it, so it can be drawn on its own.
        private const int SceneryLayer = 29;
        /// Another unused layer, for the dark borders.
        private const int FadeLayer = 28;
        /// In units of the original 1280 wide picture.
        private const float FadeLength = 70f, SliverLength = 20f;
        private const int TopSorting = 1908977247;
        private const int BackgroundSorting = 1476054201, DefaultSorting = 0, ForegroundSorting = 1332646295;
        private const int FirstScan = 3;
        private const float RescanTime = 0.5f;
        /// How far into the original picture something waiting outside may already reach.
        private const float ParkedMargin = 40f;

        private class Side
        {
            public Camera scenery, actors;
            public BlurOptimized blur;
            public Transform gradient, black;
        }

        private class Parked
        {
            public Renderer renderer;
            public Transform transform;
            public Vector3 start;
        }

        // An object with one of these on it or above it is part of the action, not scenery.
        private static readonly HashSet<string> actorTypes = new HashSet<string>
        {
            "Collider2D", "AbstractCollidableObject", "DamageReceiver", "AbstractPlayerController", "AbstractLevelInteractiveEntity",
            "BaronessLevelCastle"
        };

        private static readonly Dictionary<Type, bool> actorCache = new Dictionary<Type, bool>();
        private static readonly List<Renderer> found = new List<Renderer>(1024);
        private static readonly List<Component> parts = new List<Component>(16);
        private static readonly HashSet<int> seen = new HashSet<int>();
        private static readonly List<Parked> parked = new List<Parked>();
        private static readonly List<Renderer> hidden = new List<Renderer>();
        private static Side left, right;
        private static bool stage;
        private static int frames;
        private static float nextScan;

        private static void ResetSides()
        {
            left = right = null;
            frames = 0;
            nextScan = 0f;
            seen.Clear();
            parked.Clear();
            hidden.Clear();
        }

        private static void UpdateSides(AbstractCupheadGameCamera camera)
        {
            if (FullAspect() <= Original + 0.001f)
            {
                Enable(left, false);
                Enable(right, false);
                return;
            }
            if (frames < FirstScan) frames++;
            if (frames == FirstScan && Time.unscaledTime >= nextScan)
            {
                Scan(camera, nextScan == 0f);
                nextScan = Time.unscaledTime + RescanTime;
            }
            Camera main = camera.camera;
            float full = FullAspect();
            Rect rect = main.rect;
            // Parts of the screen, and half widths in world units.
            float fullPart = rect.height * full / ScreenAspect();
            float half = full * main.orthographicSize;
            float edge = half * rect.width / fullPart;
            float pixels = Screen.width;
            float outer = 0.5f + fullPart / 2f;
            // The side starts two pixels inside the main picture, which is drawn later and covers them, so no gap can show.
            float inner = (Mathf.Floor((0.5f + rect.width / 2f) * pixels) - 2f) / pixels;
            bool needed = (outer - inner) * pixels > 3f;
            if (needed && left == null)
            {
                left = Create(main, "Left");
                right = Create(main, "Right");
            }
            Enable(left, needed);
            Enable(right, needed);
            if (!needed) return;

            float scale = 2f * half / fullPart;
            float from = (inner - 0.5f) * scale, to = (outer - 0.5f) * scale;
            Rect rightRect = new Rect(inner, rect.y, outer - inner, rect.height);
            Rect leftRect = new Rect(1f - outer, rect.y, outer - inner, rect.height);
            Draw(right.actors, main, rightRect, from, to);
            Draw(left.actors, main, leftRect, -to, -from);
            Draw(right.scenery, main, rightRect, 2f * edge - from, 2f * edge - to);
            Draw(left.scenery, main, leftRect, to - 2f * edge, from - 2f * edge);

            // A sliver of reflected scenery cannot be told from the real one, and is too narrow for a soft border.
            if (half - edge > SliverLength * main.orthographicSize / 360f)
            {
                Darken(right, main, edge, half, 1f);
                Darken(left, main, edge, half, -1f);
            }

            BlurOptimized blur = main.GetComponent<BlurOptimized>();
            CopyBlur(blur, left.blur);
            CopyBlur(blur, right.blur);
        }

        private static Side Create(Camera main, string name)
        {
            Side side = new Side();
            side.scenery = NewCamera(main, name + " scenery", 2f);
            side.actors = NewCamera(main, name + " actors", 1f);
            side.scenery.clearFlags = CameraClearFlags.SolidColor;
            side.actors.clearFlags = CameraClearFlags.Nothing;
            BlurOptimized original = main.GetComponent<BlurOptimized>();
            if (original != null)
            {
                side.blur = side.actors.gameObject.AddComponent<BlurOptimized>();
                CopyBlur(original, side.blur);
            }
            return side;
        }

        /// Covers a side with a gradient that starts clear at the edge of the game picture and ends in black.
        private static void Darken(Side side, Camera main, float edge, float half, float direction)
        {
            if (side.gradient == null)
            {
                side.gradient = NewShade(side.actors, GradientTexture());
                side.black = NewShade(side.actors, BlackTexture());
            }
            float size = main.orthographicSize;
            float length = Mathf.Min(FadeLength * size / 360f, half - edge);
            float z = (main.nearClipPlane + main.farClipPlane) / 2f;
            Shade(side.gradient, edge * direction, length * direction, size, z);
            Shade(side.black, (edge + length) * direction, (half - edge - length + 10f) * direction, size, z);
        }

        private static void Shade(Transform shade, float x, float width, float size, float z)
        {
            shade.localPosition = new Vector3(x, 0f, z);
            shade.localScale = new Vector3(width, size * 2f + 10f, 1f);
        }

        /// A sprite one unit wide and high that grows from its left side.
        private static Transform NewShade(Camera camera, Texture2D texture)
        {
            GameObject go = new GameObject("CupheadUnlockFPS shade");
            go.layer = FadeLayer;
            go.transform.SetParent(camera.transform, false);
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0f, 0.5f), texture.width);
            r.sortingLayerID = TopSorting;
            r.sortingOrder = 32000;
            return go.transform;
        }

        private static Texture2D GradientTexture()
        {
            const int size = 64;
            Texture2D texture = new Texture2D(size, size);
            for (int x = 0; x < size; x++)
            {
                float t = x / (size - 1f);
                Color c = new Color(0f, 0f, 0f, t * t * (3f - 2f * t));
                for (int y = 0; y < size; y++) texture.SetPixel(x, y, c);
            }
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply();
            return texture;
        }

        private static Texture2D BlackTexture()
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, new Color(0f, 0f, 0f, 1f));
            texture.Apply();
            return texture;
        }

        private static Camera NewCamera(Camera main, string name, float behind)
        {
            GameObject go = new GameObject("CupheadUnlockFPS " + name);
            go.transform.SetParent(main.transform, false);
            Camera camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.depth = main.depth - behind;
            return camera;
        }

        /// With "from" greater than "to", the picture comes out reflected.
        private static void Draw(Camera camera, Camera main, Rect rect, float from, float to)
        {
            float size = main.orthographicSize;
            camera.orthographicSize = size;
            camera.nearClipPlane = main.nearClipPlane;
            camera.farClipPlane = main.farClipPlane;
            camera.backgroundColor = main.backgroundColor;
            camera.cullingMask = camera.clearFlags == CameraClearFlags.Nothing
                ? main.cullingMask & ~(1 << SceneryLayer) | 1 << FadeLayer
                : 1 << SceneryLayer;
            camera.rect = rect;
            camera.projectionMatrix = Matrix4x4.Ortho(from, to, -size, size, main.nearClipPlane, main.farClipPlane);
        }

        private static void CopyBlur(BlurOptimized from, BlurOptimized to)
        {
            if (from == null || to == null) return;
            to.blurShader = from.blurShader;
            to.downsample = from.downsample;
            to.blurSize = from.blurSize;
            to.blurIterations = from.blurIterations;
            to.blurType = from.blurType;
            if (to.enabled != from.enabled) to.enabled = from.enabled;
        }

        private static void Enable(Side side, bool on)
        {
            if (side == null || side.scenery.enabled == on) return;
            side.scenery.enabled = on;
            side.actors.enabled = on;
        }

        private static void Scan(AbstractCupheadGameCamera camera, bool first)
        {
            int visible = camera.camera.cullingMask;
            if (first) camera.camera.cullingMask = visible | 1 << SceneryLayer;
            foreach (GameObject root in camera.gameObject.scene.GetRootGameObjects())
            {
                root.GetComponentsInChildren(true, found);
                for (int i = 0; i < found.Count; i++)
                {
                    Renderer r = found[i];
                    if (!seen.Add(r.GetInstanceID())) continue;
                    GameObject go = r.gameObject;
                    if (go.layer == FadeLayer) continue;
                    if (IsScenery(r, first) && (visible & 1 << go.layer) != 0) go.layer = SceneryLayer;
                    else if (first && stage && go.activeInHierarchy && Outside(r, camera))
                        Park(r);
                }
            }
            found.Clear();
        }

        private static void Park(Renderer r)
        {
            parked.Add(new Parked { renderer = r, transform = r.transform, start = r.transform.position });
        }

        private static bool IsScenery(Renderer r, bool first)
        {
            int sorting = r.sortingLayerID;
            if (sorting != BackgroundSorting && sorting != ForegroundSorting && sorting != DefaultSorting) return false;
            bool copy = false;
            for (Transform t = r.transform; t != null; t = t.parent)
            {
                if (t.gameObject.layer == SceneryLayer) copy = true;
                t.GetComponents(parts);
                for (int i = 0; i < parts.Count; i++)
                    if (parts[i] != null && IsActor(parts[i].GetType())) return false;
            }
            // Things created during the stage are effects, unless they are background or belong to scenery.
            return first || copy || sorting == BackgroundSorting;
        }

        private static bool IsActor(Type type)
        {
            bool actor;
            if (actorCache.TryGetValue(type, out actor)) return actor;
            for (Type t = type; t != null && !actor; t = t.BaseType) actor = actorTypes.Contains(t.Name);
            actorCache[type] = actor;
            return actor;
        }

        private static bool Outside(Renderer r, AbstractCupheadGameCamera camera)
        {
            float x = camera.transform.position.x;
            float half = camera.camera.orthographicSize * Original - ParkedMargin;
            Bounds b = r.bounds;
            return b.max.x < x - half || b.min.x > x + half;
        }

        /// Some enemies wait beside the original picture for their turn. They stay hidden until they move or enter.
        public static void HideParked()
        {
            if (parked.Count == 0 || current == null || FullAspect() <= Original + 0.001f) return;
            for (int i = parked.Count - 1; i >= 0; i--)
            {
                Parked p = parked[i];
                if (p.renderer == null || Vector3.Distance(p.transform.position, p.start) > 1f || !Outside(p.renderer, current))
                {
                    parked.RemoveAt(i);
                    continue;
                }
                if (!p.renderer.enabled) continue;
                p.renderer.enabled = false;
                hidden.Add(p.renderer);
            }
        }

        /// The game's own code never sees them hidden.
        public static void ShowParked()
        {
            for (int i = 0; i < hidden.Count; i++)
                if (hidden[i] != null) hidden[i].enabled = true;
            hidden.Clear();
        }
    }
}
