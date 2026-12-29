using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Some bosses are drawn only up to the edge of the original picture, with nothing behind. In the wider one they go on:
    /// the last lines of colour of their own drawing, frame by frame, continue to the edge of the screen, or the drawing is
    /// reflected there (BodyTable.cs).
    public static partial class Wide
    {
        /// How much of the drawing, in its own units, is drawn out.
        private const float Strip = 2f;
        private const float BodyScan = 0.5f;

        private class Body
        {
            public SpriteRenderer source;
            public Transform transform;
            public Copy left, right;
        }

        private static readonly List<Body> bodies = new List<Body>();
        private static readonly HashSet<int> known = new HashSet<int>();
        /// What each frame needs: nothing, or the cut on its left and on its right.
        private static readonly Dictionary<int, Cut[]> frameCuts = new Dictionary<int, Cut[]>();
        private static Cut[] sceneCuts;
        private static float nextBodyScan;

        private static void ResetBodies(string scene)
        {
            for (int i = 0; i < bodies.Count; i++) Drop(bodies[i]);
            bodies.Clear();
            known.Clear();
            frameCuts.Clear();
            nextBodyScan = 0f;
            sceneCuts = null;
            if (scene != null) cuts.TryGetValue(scene, out sceneCuts);
        }

        private static void Drop(Body body)
        {
            if (body.left != null) Drop(body.left);
            if (body.right != null) Drop(body.right);
        }

        private static void FindBodies(AbstractCupheadGameCamera camera)
        {
            if (sceneCuts == null || Time.unscaledTime < nextBodyScan || FullAspect() <= Original + 0.001f) return;
            nextBodyScan = Time.unscaledTime + BodyScan;
            foreach (GameObject root in camera.gameObject.scene.GetRootGameObjects())
            {
                root.GetComponentsInChildren(true, found);
                for (int i = 0; i < found.Count; i++)
                {
                    SpriteRenderer r = found[i] as SpriteRenderer;
                    if (r == null || !known.Add(r.GetInstanceID())) continue;
                    bodies.Add(new Body { source = r, transform = r.transform });
                }
            }
            found.Clear();
        }

        private static void SyncBodies(bool wide)
        {
            for (int i = bodies.Count - 1; i >= 0; i--)
            {
                Body body = bodies[i];
                if (body.source == null)
                {
                    Drop(body);
                    bodies.RemoveAt(i);
                    continue;
                }
                Cut[] cut = null;
                if (wide && body.source.enabled && body.transform.gameObject.activeInHierarchy) cut = CutsOf(body.source.sprite);
                Extend(body, ref body.left, cut == null ? null : cut[0]);
                Extend(body, ref body.right, cut == null ? null : cut[1]);
            }
        }

        private static void Extend(Body body, ref Copy copy, Cut cut)
        {
            if (cut == null)
            {
                if (copy != null && copy.renderer.enabled) copy.renderer.enabled = false;
                return;
            }
            if (copy == null) copy = NewCopy(body.source);
            copy.strip = !cut.mirror;
            copy.line = cut.line;
            copy.side = cut.side;
            Sync(copy);
            if (!copy.renderer.enabled) copy.renderer.enabled = true;
        }

        private static Cut[] CutsOf(Sprite sprite)
        {
            if (sprite == null) return null;
            int id = sprite.GetInstanceID();
            Cut[] result;
            if (frameCuts.TryGetValue(id, out result)) return result;
            string name = sprite.name;
            for (int i = 0; i < sceneCuts.Length; i++)
            {
                Cut cut = sceneCuts[i];
                if (!Continues(name, cut)) continue;
                if (result == null) result = new Cut[2];
                int side = cut.side < 0 ? 0 : 1;
                if (result[side] == null) result[side] = cut;
            }
            frameCuts[id] = result;
            return result;
        }

        /// The start of the name must be the whole animation: "idle_" is not "idle_hand_0001".
        private static bool Continues(string name, Cut cut)
        {
            if (name == cut.start) return true;
            if (name.Length <= cut.start.Length || !name.StartsWith(cut.start, System.StringComparison.Ordinal)) return false;
            if (!char.IsDigit(name[cut.start.Length])) return false;
            string end = name.Substring(cut.start.Length);
            for (int i = 0; i < cut.skip.Length; i++)
                if (cut.skip[i] == end) return false;
            return true;
        }

        /// The part of a triangle inside the strip, with its corners in the same order.
        private static void PutStrip(Copy copy, Vector2[] points, Vector2[] uvs, ushort[] corners, int first,
            List<Vector3> vertices, List<Vector2> uv, List<int> triangles)
        {
            stripPoints.Clear();
            stripUvs.Clear();
            for (int k = 0; k < 3; k++)
            {
                stripPoints.Add(points[corners[first + k]]);
                stripUvs.Add(uvs[corners[first + k]]);
            }
            Clip(copy.side, 0f, copy.line * copy.side);
            Clip(-copy.side, 0f, -copy.line * copy.side - Strip);
            int start = vertices.Count;
            for (int k = 0; k < stripPoints.Count; k++)
            {
                Vector2 p = stripPoints[k];
                vertices.Add(new Vector3(copy.line + (p.x - copy.line) * StretchBy, p.y, 0f));
                uv.Add(stripUvs[k]);
            }
            for (int k = start + 2; k < vertices.Count; k++)
            {
                triangles.Add(start);
                triangles.Add(k - 1);
                triangles.Add(k);
            }
        }

        private static List<Vector2> stripPoints = new List<Vector2>(8), stripUvs = new List<Vector2>(8);
        private static List<Vector2> sparePoints = new List<Vector2>(8), spareUvs = new List<Vector2>(8);

        /// Cuts the shape at a line and keeps the side where x * across + y * down is at least the given number.
        private static void Clip(float across, float down, float least)
        {
            sparePoints.Clear();
            spareUvs.Clear();
            for (int k = 0; k < stripPoints.Count; k++)
            {
                Vector2 a = stripPoints[k], b = stripPoints[(k + 1) % stripPoints.Count];
                Vector2 ua = stripUvs[k], ub = stripUvs[(k + 1) % stripPoints.Count];
                float insideA = a.x * across + a.y * down - least, insideB = b.x * across + b.y * down - least;
                if (insideA >= 0f)
                {
                    sparePoints.Add(a);
                    spareUvs.Add(ua);
                }
                if (insideA < 0f == insideB < 0f) continue;
                float t = insideA / (insideA - insideB);
                sparePoints.Add(Between(a, b, t));
                spareUvs.Add(Between(ua, ub, t));
            }
            List<Vector2> swap = stripPoints;
            stripPoints = sparePoints;
            sparePoints = swap;
            swap = stripUvs;
            stripUvs = spareUvs;
            spareUvs = swap;
        }
    }
}
