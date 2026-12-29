using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Fills the sides of a stage layer by layer. The game camera itself opens to the whole screen, so the real art past
    /// the original picture shows first, and each drawing continues from its own end: clouds, trees and floor never
    /// share one mirror line. Scrolling scenery gets more real tiles, so it keeps moving in the right direction.
    public static partial class Wide
    {
        /// How many more tiles a scrolling layer gets on each side.
        private const int ExtraTiles = 2;
        /// Turns the last few units of a shade into a strip that covers any screen.
        private const float StretchBy = 400f;
        /// Puts a copy just in front of the ragged end of its own drawing.
        private const float Nearer = 0.01f;

        /// The part of a drawing that a copy shows, for one frame of its animation.
        private class Shape
        {
            public Mesh mesh;
            public Color[] colors;
            /// For a joined part: its own colour and softness at each point.
            public Color[] shades;
        }

        private class Copy
        {
            public SpriteRenderer source;
            public Transform from, to;
            public GameObject go;
            public MeshRenderer renderer;
            public MeshFilter filter;
            // A mirrored end: the line, and the side it faces. Zero means a whole tile.
            public float line;
            public int side;
            public bool stretch;
            /// Only a thin strip at the line, drawn out to the side (Bodies.cs).
            public bool strip;
            /// Another part of the drawing instead of a reflection (Joins.cs).
            public Join join;
            /// In front of another copy of the same drawing.
            public bool ahead;
            /// How far from the line a reflection has dissolved into the join behind it. Zero: it stays whole.
            public float melt;
            /// A strip of the filmed book, and the frame it is cut from when that is not the one of the source (Cutscenes.cs).
            public Piece piece;
            public Sprite still;
            /// The drawing itself, or a part of it, that moves out with the edge of the picture (Aside.cs).
            public Part part;
            // A tile: how far from its source, along the scrolling root.
            public Transform root;
            public float shift;

            public readonly Dictionary<int, Shape> shapes = new Dictionary<int, Shape>();
            public Shape shape;
            public Sprite sprite;
            public Texture texture;
            public Color color;
            public Material material;
        }

        // Scenery that waits beside the original picture for its turn.
        private static readonly HashSet<string> waiting = new HashSet<string>
        {
            "Crowd_Waiter", "DragonDash", "Car", "ClownHorse", "Preloader"
        };

        private static readonly List<Copy> copies = new List<Copy>();
        private static readonly List<Transform> scrollers = new List<Transform>();
        /// Scenery that scrolls up or down: the tiles that the game adds end at the same lines.
        private static readonly Dictionary<Transform, Layer> climbers = new Dictionary<Transform, Layer>();
        private static readonly List<Transform> climbed = new List<Transform>();
        private static readonly List<SpriteRenderer> tiles = new List<SpriteRenderer>();
        private static MaterialPropertyBlock block;
        private static Layer[] layers;

        private static void ResetLayers()
        {
            for (int i = 0; i < copies.Count; i++) Drop(copies[i]);
            copies.Clear();
            scrollers.Clear();
            climbers.Clear();
            layers = null;
        }

        private static void Drop(Copy copy)
        {
            foreach (Shape shape in copy.shapes.Values) Object.Destroy(shape.mesh);
            if (copy.go != null) Object.Destroy(copy.go);
        }

        private static void UpdateLayers(AbstractCupheadGameCamera camera)
        {
            if (frames >= FirstScan || FullAspect() <= Original + 0.001f) return;
            frames++;
            if (frames == 1) FindLayers(camera);
            // A little later, when everything has reached its first position.
            if (frames == FirstScan && !cutscene) FindParked(camera);
        }

        private static void FindLayers(AbstractCupheadGameCamera camera)
        {
            Dictionary<string, Layer> wanted = new Dictionary<string, Layer>();
            for (int i = 0; i < layers.Length; i++)
            {
                wanted.TryGetValue(layers[i].path, out layers[i].behind);
                wanted[layers[i].path] = layers[i];
            }
            foreach (GameObject root in camera.gameObject.scene.GetRootGameObjects())
            {
                root.GetComponentsInChildren(true, found);
                for (int i = 0; i < found.Count; i++)
                {
                    SpriteRenderer r = found[i] as SpriteRenderer;
                    if (r == null) continue;
                    if (Scrolls(r)) scrollers.Add(r.transform);
                    Layer layer;
                    if (!wanted.TryGetValue(PathOf(r.transform), out layer)) continue;
                    AddEnds(r, layer);
                    if (Climbs(r)) climbers[r.transform] = layer;
                }
            }
            found.Clear();
        }

        private static string PathOf(Transform t)
        {
            string path = t.name;
            for (t = t.parent; t != null; t = t.parent) path = t.name + "/" + path;
            return path;
        }

        private static bool Scrolls(SpriteRenderer r)
        {
            r.GetComponents(parts);
            bool scrolls = false;
            for (int i = 0; i < parts.Count; i++)
            {
                ScrollingSprite a = parts[i] as ScrollingSprite;
                ScrollingAnimatedSprite b = parts[i] as ScrollingAnimatedSprite;
                if (a != null) scrolls = a.axis == ScrollingSprite.Axis.X;
                // The copies that the game makes of this one are switched off.
                if (b != null) scrolls = b.enabled && b.axis == ScrollingAnimatedSprite.Axis.X;
            }
            return scrolls;
        }

        private static void FindParked(AbstractCupheadGameCamera camera)
        {
            foreach (GameObject root in camera.gameObject.scene.GetRootGameObjects())
            {
                root.GetComponentsInChildren(true, found);
                for (int i = 0; i < found.Count; i++)
                {
                    Renderer r = found[i];
                    if (!r.gameObject.activeInHierarchy || r is MeshRenderer || !Outside(r, camera)) continue;
                    if (Waits(r.transform) || !IsScenery(r, true)) Park(r);
                }
            }
            found.Clear();
        }

        private static bool Waits(Transform t)
        {
            for (; t != null; t = t.parent)
                if (waiting.Contains(t.name)) return true;
            return false;
        }

        private static bool Climbs(SpriteRenderer r)
        {
            ScrollingSprite s = r.GetComponent<ScrollingSprite>();
            return s != null && s.axis == ScrollingSprite.Axis.Y;
        }

        private static void AddClimbers()
        {
            foreach (KeyValuePair<Transform, Layer> c in climbers)
            {
                if (c.Key != null && c.Key.childCount == 0) continue;
                climbed.Add(c.Key);
                if (c.Key == null) continue;
                c.Key.gameObject.GetComponentsInChildren(true, tiles);
                for (int i = 0; i < tiles.Count; i++)
                    if (tiles[i].transform != c.Key) AddEnds(tiles[i], c.Value);
                tiles.Clear();
            }
            for (int i = 0; i < climbed.Count; i++) climbers.Remove(climbed[i]);
            climbed.Clear();
        }

        private static void AddEnds(SpriteRenderer r, Layer layer)
        {
            if (layer.behind != null) AddEnds(r, layer.behind);
            int first = copies.Count;
            if (layer.parts != null) AddParts(r, layer.parts);
            if (!float.IsNaN(layer.left)) AddEnd(r, layer.left, -1, layer.stretch, layer.leftJoin);
            if (!float.IsNaN(layer.right)) AddEnd(r, layer.right, 1, layer.stretch, layer.rightJoin);
            for (int i = first; layer.behind != null && i < copies.Count; i++) copies[i].ahead = true;
        }

        private static void AddEnd(SpriteRenderer source, float line, int side, bool stretch, Join join)
        {
            Copy copy = Add(source);
            copy.line = line;
            copy.side = side;
            copy.stretch = stretch;
            copy.join = join;
            if (join == null || join.reach == 0f) return;
            copy = Add(source);
            copy.line = line;
            copy.side = side;
            copy.melt = join.reach;
        }

        private static Copy Add(SpriteRenderer source)
        {
            Copy copy = NewCopy(source);
            copies.Add(copy);
            return copy;
        }

        private static Copy NewCopy(SpriteRenderer source)
        {
            Copy copy = new Copy();
            copy.source = source;
            copy.from = source.transform;
            // On its own, not below its source: some scripts of the game go through their children.
            copy.go = new GameObject("CupheadUnlockFPS layer");
            copy.to = copy.go.transform;
            copy.filter = copy.go.AddComponent<MeshFilter>();
            copy.renderer = copy.go.AddComponent<MeshRenderer>();
            copy.renderer.enabled = false;
            return copy;
        }

        /// The game puts its own tiles below the scrolling object when that object starts. Afterwards, more are added.
        private static bool AddTiles(Transform root)
        {
            Sprite sprite = root.GetComponent<SpriteRenderer>().sprite;
            Transform first = null, last = null;
            float step = float.MaxValue;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                SpriteRenderer r = child.GetComponent<SpriteRenderer>();
                float x = child.localPosition.x;
                if (r == null || r.sprite != sprite || Mathf.Abs(x) < 1f) continue;
                step = Mathf.Min(step, Mathf.Abs(x));
                if (first == null || x < first.localPosition.x) first = child;
                if (last == null || x > last.localPosition.x) last = child;
            }
            if (first == null) return false;
            for (int i = 1; i <= ExtraTiles; i++)
            {
                if (first.localPosition.x < 0f) AddTile(root, first, -step * i);
                if (last.localPosition.x > 0f) AddTile(root, last, step * i);
            }
            return true;
        }

        private static void AddTile(Transform root, Transform tile, float shift)
        {
            tile.gameObject.GetComponentsInChildren(true, tiles);
            for (int i = 0; i < tiles.Count; i++)
            {
                Copy copy = Add(tiles[i]);
                copy.root = root;
                copy.shift = shift;
            }
            tiles.Clear();
        }

        /// Runs right before rendering, after the smoothing, so each copy moves together with its source.
        public static void SyncLayers()
        {
            if (current == null || layers == null && sceneCuts == null && !cutscene) return;
            bool wide = FullAspect() > Original + 0.001f;
            SyncBodies(wide);
            if (cutscene) SyncCutscene(wide);
            if (wide)
            {
                for (int i = scrollers.Count - 1; i >= 0; i--)
                    if (scrollers[i] == null || AddTiles(scrollers[i])) scrollers.RemoveAt(i);
                if (climbers.Count > 0) AddClimbers();
            }
            for (int i = copies.Count - 1; i >= 0; i--)
            {
                Copy copy = copies[i];
                if (copy.source == null)
                {
                    Drop(copy);
                    copies.RemoveAt(i);
                    continue;
                }
                bool on = wide && copy.source.enabled && copy.from.gameObject.activeInHierarchy && copy.source.sprite != null;
                if (on) Sync(copy);
                if (copy.renderer.enabled != on) copy.renderer.enabled = on;
            }
            // Only now: the other copies still needed the real colour.
            for (int i = 0; i < copies.Count; i++)
                if (copies[i].part != null && copies[i].renderer.enabled) HideSource(copies[i].source);
        }

        private static void Sync(Copy copy)
        {
            SpriteRenderer source = copy.source;
            Vector3 position = copy.from.position;
            if (copy.part != null)
            {
                position.x += copy.part.side * Wider();
            }
            else if (copy.side == 0)
            {
                Vector3 shift = copy.root.TransformVector(new Vector3(copy.shift, 0f, 0f));
                position.x += shift.x;
                position.y += shift.y;
            }
            else
            {
                position.z -= (copy.ahead ? 2f * Nearer : Nearer) + (copy.melt > 0f ? 0.5f * Nearer : 0f);
            }
            copy.to.position = position;
            copy.to.rotation = copy.from.rotation;
            Vector3 scale = copy.from.lossyScale;
            if (source.flipX) scale.x = -scale.x;
            if (source.flipY) scale.y = -scale.y;
            copy.to.localScale = scale;

            Color color = source.color;
            if (copy.piece != null)
            {
                Color tint = copy.piece.tint;
                color = new Color(color.r * tint.r, color.g * tint.g, color.b * tint.b, color.a);
            }
            bool repaint = color.r != copy.color.r || color.g != copy.color.g || color.b != copy.color.b || color.a != copy.color.a;
            Sprite sprite = copy.still != null ? copy.still : source.sprite;
            if (copy.shape == null || !ReferenceEquals(sprite, copy.sprite))
            {
                int id = sprite.GetInstanceID();
                if (!copy.shapes.TryGetValue(id, out copy.shape)) copy.shapes[id] = copy.shape = Build(copy, sprite);
                copy.sprite = sprite;
                copy.filter.sharedMesh = copy.shape.mesh;
                repaint = true;
                Texture texture = sprite.texture;
                if (!ReferenceEquals(texture, copy.texture))
                {
                    copy.texture = texture;
                    if (block == null) block = new MaterialPropertyBlock();
                    block.SetTexture("_MainTex", texture);
                    copy.renderer.SetPropertyBlock(block);
                }
            }
            if (repaint)
            {
                copy.color = color;
                Color[] colors = copy.shape.colors;
                Color[] shades = copy.shape.shades;
                for (int i = 0; i < colors.Length; i++)
                    colors[i] = shades == null ? color
                        : new Color(color.r * shades[i].r, color.g * shades[i].g, color.b * shades[i].b, color.a * shades[i].a);
                copy.shape.mesh.colors = colors;
            }
            Material material = source.sharedMaterial;
            if (!ReferenceEquals(material, copy.material))
            {
                copy.material = material;
                copy.renderer.sharedMaterial = material;
            }
            if (copy.go.layer != copy.from.gameObject.layer) copy.go.layer = copy.from.gameObject.layer;
            if (copy.renderer.sortingLayerID != source.sortingLayerID) copy.renderer.sortingLayerID = source.sortingLayerID;
            if (copy.renderer.sortingOrder != source.sortingOrder) copy.renderer.sortingOrder = source.sortingOrder;
        }

        private static Shape Build(Copy copy, Sprite sprite)
        {
            Vector2[] points = sprite.vertices, uvs = sprite.uv;
            ushort[] corners = sprite.triangles;
            List<Vector3> vertices = new List<Vector3>(points.Length);
            List<Vector2> uv = new List<Vector2>(points.Length);
            List<int> triangles = new List<int>(corners.Length);
            List<Color> shades = null;
            if (copy.piece != null)
            {
                PutPiece(copy.piece, points, uvs, corners, vertices, uv, triangles);
            }
            else if (copy.part != null)
            {
                PutPart(copy.part, points, uvs, corners, vertices, uv, triangles);
            }
            else if (copy.side == 0)
            {
                for (int i = 0; i < points.Length; i++)
                {
                    vertices.Add(new Vector3(points[i].x, points[i].y, 0f));
                    uv.Add(uvs[i]);
                }
                for (int i = 0; i < corners.Length; i++) triangles.Add(corners[i]);
            }
            else if (copy.join != null)
            {
                shades = new List<Color>();
                PutJoin(copy.join, copy.side, points, uvs, corners, vertices, uv, triangles, shades);
            }
            else if (copy.melt > 0f)
            {
                shades = new List<Color>();
                PutMelt(copy, points, uvs, corners, vertices, uv, triangles, shades);
            }
            else if (copy.strip)
            {
                for (int i = 0; i < corners.Length; i += 3) PutStrip(copy, points, uvs, corners, i, vertices, uv, triangles);
            }
            else
            {
                float end = copy.line;
                for (int i = 0; i < points.Length; i++)
                    if ((points[i].x - end) * copy.side > 0f) end = points[i].x;
                // A reflection keeps what is inside the line, a stretched shade what is outside.
                int keep = copy.stretch ? copy.side : -copy.side;
                for (int i = 0; i < corners.Length; i += 3)
                {
                    int start = vertices.Count;
                    for (int k = 0; k < 3; k++)
                    {
                        int a = corners[i + k], b = corners[i + (k + 1) % 3];
                        float insideA = (points[a].x - copy.line) * keep, insideB = (points[b].x - copy.line) * keep;
                        if (insideA >= 0f) Put(copy, end, points[a], uvs[a], vertices, uv);
                        if (insideA < 0f == insideB < 0f) continue;
                        float t = insideA / (insideA - insideB);
                        Put(copy, end, Between(points[a], points[b], t), Between(uvs[a], uvs[b], t), vertices, uv);
                    }
                    for (int k = start + 2; k < vertices.Count; k++)
                    {
                        // A reflection also turns the triangles around.
                        triangles.Add(start);
                        triangles.Add(copy.stretch ? k - 1 : k);
                        triangles.Add(copy.stretch ? k : k - 1);
                    }
                }
            }
            Shape shape = new Shape();
            shape.mesh = new Mesh();
            shape.mesh.vertices = vertices.ToArray();
            shape.mesh.uv = uv.ToArray();
            shape.mesh.triangles = triangles.ToArray();
            shape.mesh.RecalculateBounds();
            shape.colors = new Color[vertices.Count];
            if (shades != null) shape.shades = shades.ToArray();
            return shape;
        }

        private static Vector2 Between(Vector2 a, Vector2 b, float t)
        {
            return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        private static void Put(Copy copy, float end, Vector2 point, Vector2 texture, List<Vector3> vertices, List<Vector2> uv)
        {
            float x = copy.stretch ? end + (point.x - copy.line) * StretchBy : 2f * copy.line - point.x;
            vertices.Add(new Vector3(x, point.y, 0f));
            uv.Add(texture);
        }
    }
}
