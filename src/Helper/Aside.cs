using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Drawings that frame the picture, such as the flowers in front or a table cut by the edge, move out with the edge.
    /// They stand where they belong in the wider picture, so nothing has to be repeated or mirrored there.
    /// Only what is drawn moves: the objects of the game stay in their places.
    public static partial class Wide
    {
        /// What is drawn of a sprite, from one x to another in its own units, and the side it moves to (0: it stays).
        private class Part
        {
            public float from, to;
            public int side;
        }

        private struct Veiled
        {
            public SpriteRenderer source;
            public Color color;
        }

        private static readonly Color clear = new Color(0f, 0f, 0f, 0f);
        private static readonly List<Veiled> veiled = new List<Veiled>();

        private static void AddParts(SpriteRenderer source, Part[] parts)
        {
            for (int i = 0; i < parts.Length; i++) Add(source).part = parts[i];
        }

        /// How much the picture has grown on each side.
        private static float Wider()
        {
            return Mathf.Max(0f, (FullAspect() - Original) * current.camera.orthographicSize);
        }

        private static void PutPart(Part part, Vector2[] points, Vector2[] uvs, ushort[] corners,
            List<Vector3> vertices, List<Vector2> uv, List<int> triangles)
        {
            for (int i = 0; i < corners.Length; i += 3)
            {
                stripPoints.Clear();
                stripUvs.Clear();
                for (int k = 0; k < 3; k++)
                {
                    stripPoints.Add(points[corners[i + k]]);
                    stripUvs.Add(uvs[corners[i + k]]);
                }
                if (!float.IsNaN(part.from)) Clip(1f, 0f, part.from);
                if (!float.IsNaN(part.to)) Clip(-1f, 0f, -part.to);
                if (stripPoints.Count < 3) continue;
                int start = vertices.Count;
                for (int k = 0; k < stripPoints.Count; k++)
                {
                    vertices.Add(new Vector3(stripPoints[k].x, stripPoints[k].y, 0f));
                    uv.Add(stripUvs[k]);
                }
                for (int k = start + 2; k < vertices.Count; k++)
                {
                    triangles.Add(start);
                    triangles.Add(k - 1);
                    triangles.Add(k);
                }
            }
        }

        /// The source stays switched on, so that its animation goes on, but nothing of it shows in this frame.
        private static void HideSource(SpriteRenderer source)
        {
            Color color = source.color;
            if (color.a == 0f) return;
            Veiled v = new Veiled();
            v.source = source;
            v.color = color;
            veiled.Add(v);
            source.color = clear;
        }

        /// The game's own code never sees them hidden.
        private static void ShowSources()
        {
            for (int i = 0; i < veiled.Count; i++)
            {
                SpriteRenderer source = veiled[i].source;
                if (source == null) continue;
                Color color = source.color;
                // If something else wrote to the colour meanwhile, that value wins.
                if (color.r == 0f && color.g == 0f && color.b == 0f && color.a == 0f) source.color = veiled[i].color;
            }
            veiled.Clear();
        }
    }
}
