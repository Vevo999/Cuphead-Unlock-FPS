using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Carries a drawing on past its end with another part of itself, moved and not mirrored. The place and the winding seam
    /// were found offline, where both parts look most alike (LayerTable.cs); the edge is soft and the colours meet there.
    public static partial class Wide
    {
        private const float SeamRow = 16f;
        /// How far from the seam the colours of the moved part are its own again.
        private const float ShadeReach = 240f;
        /// How much of the side a drawing has to fill, on the widest screens.
        private const float JoinReach = 1000f;
        private const int MostVertices = 60000;
        /// In how many bands a reflection dissolves.
        private const int MeltBands = 10;

        private static readonly List<Vector2> rowPoints = new List<Vector2>(8), rowUvs = new List<Vector2>(8);

        private static void PutJoin(Join join, int side, Vector2[] points, Vector2[] uvs, ushort[] corners,
            List<Vector3> vertices, List<Vector2> uv, List<int> triangles, List<Color> shades)
        {
            // Lines that follow the seam: the soft edge, and then where the colours are the drawing's own again.
            float edge = join.fade * 0.5f;

            for (int i = 0; i < corners.Length; i += 3)
            {
                float low = float.MaxValue, high = float.MinValue;
                for (int k = 0; k < 3; k++)
                {
                    low = Mathf.Min(low, points[corners[i + k]].y);
                    high = Mathf.Max(high, points[corners[i + k]].y);
                }
                int from = System.Math.Max(-1, (int)System.Math.Floor((join.top - high) / SeamRow));
                int to = System.Math.Min(join.seam.Length - 1, (int)System.Math.Floor((join.top - low) / SeamRow));
                for (int row = System.Math.Min(from, join.seam.Length - 1); row <= to; row++)
                {
                    stripPoints.Clear();
                    stripUvs.Clear();
                    for (int k = 0; k < 3; k++)
                    {
                        stripPoints.Add(points[corners[i + k]]);
                        stripUvs.Add(uvs[corners[i + k]]);
                    }
                    // Above the first point and below the last one, the seam goes straight on.
                    if (row >= 0) Clip(0f, -1f, row * SeamRow - join.top);
                    if (row < join.seam.Length - 1) Clip(0f, 1f, join.top - (row + 1) * SeamRow);
                    // In this row the seam is a straight line, x = at + lean * y.
                    float at = join.seam[System.Math.Max(0, row)], lean = 0f;
                    if (row >= 0 && row < join.seam.Length - 1)
                    {
                        lean = (join.seam[row] - join.seam[row + 1]) / SeamRow;
                        at -= lean * (join.top - row * SeamRow);
                    }
                    // Measured outwards: the moved part starts here in the drawing.
                    float start = at * side - join.move;
                    Clip(side, -lean * side, start - edge);
                    if (stripPoints.Count < 3) continue;
                    Keep(rowPoints, rowUvs);
                    Clip(-side, lean * side, -start - edge);
                    PutCell(join, side, vertices, uv, triangles, shades);
                    Take(rowPoints, rowUvs);
                    Clip(side, -lean * side, start + edge);
                    if (join.shade == null)
                    {
                        PutCell(join, side, vertices, uv, triangles, shades);
                        continue;
                    }
                    Keep(rowPoints, rowUvs);
                    Clip(-side, lean * side, -start - edge - ShadeReach);
                    PutCell(join, side, vertices, uv, triangles, shades);
                    Take(rowPoints, rowUvs);
                    Clip(side, -lean * side, start + edge + ShadeReach);
                    PutCell(join, side, vertices, uv, triangles, shades);
                }
            }

            // Wider screens see the same part again, joined in the same way.
            int count = vertices.Count, sides = triangles.Count;
            int times = count == 0 ? 0 : (int)System.Math.Ceiling(JoinReach / join.move);
            for (int n = 1; n < times && (n + 1) * count < MostVertices; n++)
            {
                for (int k = 0; k < count; k++)
                {
                    Vector3 v = vertices[k];
                    v.x += n * join.move * side;
                    vertices.Add(v);
                    uv.Add(uv[k]);
                    shades.Add(shades[k]);
                }
                for (int k = 0; k < sides; k++) triangles.Add(triangles[k] + n * count);
            }
        }

        private static void PutCell(Join join, int side, List<Vector3> vertices, List<Vector2> uv, List<int> triangles, List<Color> shades)
        {
            if (stripPoints.Count < 3) return;
            int start = vertices.Count;
            for (int k = 0; k < stripPoints.Count; k++)
            {
                Vector2 p = stripPoints[k];
                float row = Mathf.Max(0f, Mathf.Min(join.seam.Length - 1, (join.top - p.y) / SeamRow));
                int a = System.Math.Min((int)row, join.seam.Length - 1), b = System.Math.Min(a + 1, join.seam.Length - 1);
                float t = row - a;
                float past = p.x * side + join.move - (join.seam[a] + (join.seam[b] - join.seam[a]) * t) * side;
                Color shade = new Color(1f, 1f, 1f, Mathf.Clamp01(past / join.fade + 0.5f));
                if (join.shade != null)
                {
                    float near = Mathf.Clamp01(1f - (past - join.fade * 0.5f) / ShadeReach);
                    shade.r = 1f - near * (1f - Shade(join, a, b, t, 0));
                    shade.g = 1f - near * (1f - Shade(join, a, b, t, 1));
                    shade.b = 1f - near * (1f - Shade(join, a, b, t, 2));
                }
                vertices.Add(new Vector3(p.x + join.move * side, p.y, 0f));
                uv.Add(stripUvs[k]);
                shades.Add(shade);
            }
            for (int k = start + 2; k < vertices.Count; k++)
            {
                triangles.Add(start);
                triangles.Add(k - 1);
                triangles.Add(k);
            }
        }

        /// A reflection that is whole at its line, so that no seam shows, and has dissolved before its shapes read as a mirror.
        private static void PutMelt(Copy copy, Vector2[] points, Vector2[] uvs, ushort[] corners,
            List<Vector3> vertices, List<Vector2> uv, List<int> triangles, List<Color> shades)
        {
            float width = copy.melt / MeltBands, line = copy.line * copy.side;
            for (int i = 0; i < corners.Length; i += 3)
            {
                for (int band = 0; band < MeltBands; band++)
                {
                    stripPoints.Clear();
                    stripUvs.Clear();
                    for (int k = 0; k < 3; k++)
                    {
                        stripPoints.Add(points[corners[i + k]]);
                        stripUvs.Add(uvs[corners[i + k]]);
                    }
                    Clip(-copy.side, 0f, band * width - line);
                    Clip(copy.side, 0f, line - (band + 1) * width);
                    if (stripPoints.Count < 3) continue;
                    int start = vertices.Count;
                    for (int k = 0; k < stripPoints.Count; k++)
                    {
                        Vector2 p = stripPoints[k];
                        float t = Mathf.Clamp01((line - p.x * copy.side) / copy.melt);
                        vertices.Add(new Vector3(2f * copy.line - p.x, p.y, 0f));
                        uv.Add(stripUvs[k]);
                        shades.Add(new Color(1f, 1f, 1f, 1f - t * t * (3f - 2f * t)));
                    }
                    for (int k = start + 2; k < vertices.Count; k++)
                    {
                        triangles.Add(start);
                        triangles.Add(k);
                        triangles.Add(k - 1);
                    }
                }
            }
        }

        private static float Shade(Join join, int a, int b, float t, int channel)
        {
            float from = join.shade[a * 3 + channel], to = join.shade[b * 3 + channel];
            return from + (to - from) * t;
        }

        private static void Keep(List<Vector2> points, List<Vector2> uvs)
        {
            points.Clear();
            uvs.Clear();
            for (int i = 0; i < stripPoints.Count; i++)
            {
                points.Add(stripPoints[i]);
                uvs.Add(stripUvs[i]);
            }
        }

        private static void Take(List<Vector2> points, List<Vector2> uvs)
        {
            stripPoints.Clear();
            stripUvs.Clear();
            for (int i = 0; i < points.Count; i++)
            {
                stripPoints.Add(points[i]);
                stripUvs.Add(uvs[i]);
            }
        }
    }
}
