using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Story scenes. Their scenery goes on layer by layer like that of a stage (LayerTable.cs, BodyTable.cs). Only in cutscenes:
    /// the black covers beside the picture step aside, the scrolling run to town gets the tiles it lacks, and the filmed book
    /// lies on more of its cloth.
    public static partial class Wide
    {
        /// Half of the widest picture: characters that wait for their turn stand not far beyond it.
        private const float CutsceneHalf = 900f;
        /// Just inside the end of a frame of the book.
        private const float PageEnd = 679f;

        private static bool cutscene;
        private static Transform cover, leftCover, rightCover, cutsceneIris;
        private static int cutsceneFrames;

        private static void ResetCutscene(string scene)
        {
            cutscene = scene != null && current is CupheadCutsceneCamera && scene.StartsWith("scene_cutscene_");
            cover = leftCover = rightCover = cutsceneIris = null;
            cutsceneFrames = 0;
            for (int i = 0; i < pieces.Count; i++) if (pieces[i].copy != null) Drop(pieces[i].copy);
            pieces.Clear();
            pages.Clear();
            stills.Clear();
            for (int i = 0; i < runTiles.Count; i++) Drop(runTiles[i].copy);
            runTiles.Clear();
        }

        private static void UpdateCutscene()
        {
            if (cutsceneFrames < 120)
            {
                cutsceneFrames++;
                if (cover == null) FindCovers();
                if (cutsceneFrames == 2) FindDrawings();
            }
            float side = FullAspect() * current.camera.orthographicSize;
            if (cover != null)
            {
                PutCover(leftCover, -side);
                PutCover(rightCover, side);
            }
            // The closing circle of the first DLC scene stays round.
            if (cutsceneIris != null && cutsceneIris.localScale.y != Cover())
            {
                Vector3 scale = cutsceneIris.localScale;
                scale.y = Cover();
                cutsceneIris.localScale = scale;
            }
        }

        private static void PutCover(Transform t, float x)
        {
            if (t == null || t.position.x == x) return;
            Vector3 position = t.position;
            position.x = x;
            t.position = position;
        }

        private static void FindCovers()
        {
            GameObject border = GameObject.Find("Border");
            if (border == null) return;
            cover = border.transform;
            leftCover = cover.Find("Left");
            rightCover = cover.Find("Right");
        }

        private static void FindDrawings()
        {
            foreach (GameObject root in current.gameObject.scene.GetRootGameObjects())
            {
                if (root.name == "SkipFirstShotCanvas") cutsceneIris = root.transform.Find("FaderContainer");
                root.GetComponentsInChildren(true, found);
                for (int i = 0; i < found.Count; i++)
                {
                    SpriteRenderer r = found[i] as SpriteRenderer;
                    if (r == null) continue;
                    string name = r.name;
                    if (name == "Book" || name == "Book_Localized" || name == "BookLocalized") pages.Add(r);
                    if (!PathOf(r.transform).StartsWith("Cutscene/ScreensHolder/Screen 4/BG/")) continue;
                    // The run to town: the tiles end where the original picture ends.
                    if (name == "ForestLoop2" || name == "CloudsLoop2" || name == "MidR2") AddRunTile(r, RunTile, false);
                    if (name == "ForestLoop1" || name == "MidR") AddRunTile(r, -RunTile, true);
                }
            }
            found.Clear();
            if (pages.Count == 0) return;
            foreach (Object o in Resources.FindObjectsOfTypeAll(typeof(Sprite)))
            {
                Sprite s = (Sprite)o;
                if (s.name == IntroCloth || s.name == IntroClothLocalized || s.name == EndCloth) stills[s.name] = s;
            }
        }

        private static void SyncCutscene(bool wide)
        {
            for (int i = 0; i < runTiles.Count; i++) SyncRunTile(runTiles[i], wide);
            for (int i = 0; i < pieces.Count; i++) pieces[i].used = false;
            if (wide)
                for (int i = 0; i < pages.Count; i++)
                {
                    SpriteRenderer r = pages[i];
                    if (r != null && r.enabled && r.gameObject.activeInHierarchy && r.sprite != null) SyncPage(r);
                }
            for (int i = 0; i < pieces.Count; i++)
            {
                Copy copy = pieces[i].copy;
                if (copy != null && copy.renderer.enabled != pieces[i].used) copy.renderer.enabled = pieces[i].used;
            }
        }

        // The run to town.

        private const float RunTile = 1280f;

        private class Runner
        {
            public Copy copy;
            public Sprite sprite;
            /// Shows only once the scenery has gone round: before that, the start of the road lies there.
            public bool later, round;
            public float last;
        }

        private static readonly List<Runner> runTiles = new List<Runner>();

        private static void AddRunTile(SpriteRenderer r, float shift, bool later)
        {
            Copy copy = NewCopy(r);
            copy.root = r.transform.parent;
            copy.shift = shift;
            runTiles.Add(new Runner { copy = copy, sprite = r.sprite, later = later, last = r.transform.position.x });
        }

        private static void SyncRunTile(Runner tile, bool wide)
        {
            Copy copy = tile.copy;
            if (copy.source == null)
            {
                if (copy.renderer != null) copy.renderer.enabled = false;
                return;
            }
            float x = copy.from.position.x;
            if (x - tile.last > RunTile * 0.5f) tile.round = true;
            tile.last = x;
            // The last tile turns into the town.
            bool on = wide && (tile.round || !tile.later) && copy.source.enabled && copy.from.gameObject.activeInHierarchy
                && copy.source.sprite != null && ReferenceEquals(copy.source.sprite, tile.sprite);
            if (on) Sync(copy);
            if (copy.renderer.enabled != on) copy.renderer.enabled = on;
        }

        // The book. Its frames are filmed pictures, so the cloth and the paper at their ends go on instead.

        private const string IntroCloth = "book_intro_0000", IntroClothLocalized = "book_intro_loc_0000", EndCloth = "book_outro_0044";

        private class Piece
        {
            public SpriteRenderer page;
            /// The frame that it is cut from. Null: the one that shows.
            public string still;
            /// The strip of the frame, and the side of the book that it goes to.
            public float from, to;
            public int side;
            /// Whether the first strip is a reflection, and whether each next one turns around again.
            public bool mirrored, folds;
            /// How far each next strip lies lower, for the spine, which crosses the end aslant.
            public float drop;
            public Color tint;
            public int order;
            public Copy copy;
            public bool used;
        }

        private static readonly List<Piece> pieces = new List<Piece>();
        private static readonly List<SpriteRenderer> pages = new List<SpriteRenderer>();
        private static readonly Dictionary<string, Sprite> stills = new Dictionary<string, Sprite>();
        private static readonly Color plain = new Color(1f, 1f, 1f, 1f);

        private static void SyncPage(SpriteRenderer page)
        {
            string name = page.sprite.name;
            if (!name.StartsWith("book_", System.StringComparison.Ordinal)) return;
            int digits = name.Length;
            while (char.IsDigit(name[digits - 1])) digits--;
            int frame;
            if (!int.TryParse(name.Substring(digits), out frame)) return;
            bool localized = name.Contains("_loc_") || name.StartsWith("book_p12a", System.StringComparison.Ordinal);
            string cloth = localized ? IntroClothLocalized : IntroCloth;
            if (name.StartsWith("book_outro", System.StringComparison.Ordinal))
            {
                if (frame < 36)
                {
                    Fold(page, null, -PageEnd, localized ? frame < 20 ? -656f : -640f : -600f, -1, true, plain);
                    Fold(page, EndCloth, -PageEnd, -590f, 1, false, plain);
                    return;
                }
                if (frame < 45) Fold(page, null, -PageEnd, -590f, -1, true, plain);
                else Fold(page, EndCloth, -PageEnd, -590f, -1, true, plain);
                Fold(page, EndCloth, -PageEnd, -590f, 1, false, plain);
                if (frame >= (localized ? 68 : 38)) Use(page, null, 590f, PageEnd, 1, false, false, 220f, plain, 1);
            }
            else if (name.StartsWith("book_intro", System.StringComparison.Ordinal))
            {
                if (frame < 64)
                {
                    Fold(page, null, -PageEnd, -585f, -1, true, plain);
                    Fold(page, null, -PageEnd, -585f, 1, false, plain);
                    return;
                }
                Fold(page, null, -PageEnd, localized ? -656f : -600f, -1, true, plain);
                Fold(page, cloth, -PageEnd, -480f, 1, false, plain);
            }
            else
            {
                Fold(page, null, -PageEnd, -674f, -1, true, plain);
                bool end = name.Length > 7 && name[6] == '1' && name[7] >= '2' && name[7] <= '9';
                if (end) Fold(page, EndCloth, -PageEnd, -590f, 1, false, new Color(0.75f, 0.75f, 0.8f, 1f));
                else Fold(page, cloth, -PageEnd, -480f, 1, false, localized ? new Color(0.5f, 0.58f, 0.75f, 1f) : new Color(0.62f, 0.71f, 0.92f, 1f));
            }
        }

        private static void Fold(SpriteRenderer page, string still, float from, float to, int side, bool mirrored, Color tint)
        {
            Use(page, still, from, to, side, mirrored, true, 0f, tint, 0);
        }

        private static void Use(SpriteRenderer page, string still, float from, float to, int side, bool mirrored, bool folds, float drop, Color tint, int order)
        {
            Sprite sprite = null;
            if (still != null && (!stills.TryGetValue(still, out sprite) || sprite == null || sprite.texture == null)) return;
            Piece piece = null;
            for (int i = 0; i < pieces.Count && piece == null; i++)
            {
                Piece p = pieces[i];
                if (ReferenceEquals(p.page, page) && p.still == still && p.from == from && p.to == to && p.side == side && p.drop == drop && p.tint.r == tint.r)
                    piece = p;
            }
            if (piece == null)
            {
                piece = new Piece { page = page, still = still, from = from, to = to, side = side, mirrored = mirrored, folds = folds, drop = drop, tint = tint, order = order };
                piece.copy = NewCopy(page);
                piece.copy.side = side;
                piece.copy.piece = piece;
                piece.copy.still = sprite;
                piece.copy.ahead = order > 0;
                pieces.Add(piece);
            }
            piece.used = true;
            Sync(piece.copy);
        }

        private static void PutPiece(Piece piece, Vector2[] points, Vector2[] uvs, ushort[] corners,
            List<Vector3> vertices, List<Vector2> uv, List<int> triangles)
        {
            float width = piece.to - piece.from;
            int times = (int)System.Math.Ceiling((JoinReach - PageEnd) / width);
            for (int n = 0; n < times; n++)
            {
                bool mirrored = piece.mirrored != (piece.folds && n % 2 == 1);
                // The left end of this strip beside the book.
                float left = piece.side > 0 ? PageEnd + n * width : -PageEnd - (n + 1) * width;
                for (int i = 0; i < corners.Length; i += 3)
                {
                    stripPoints.Clear();
                    stripUvs.Clear();
                    for (int k = 0; k < 3; k++)
                    {
                        stripPoints.Add(points[corners[i + k]]);
                        stripUvs.Add(uvs[corners[i + k]]);
                    }
                    Clip(1f, 0f, piece.from);
                    Clip(-1f, 0f, -piece.to);
                    int start = vertices.Count;
                    for (int k = 0; k < stripPoints.Count; k++)
                    {
                        Vector2 p = stripPoints[k];
                        vertices.Add(new Vector3(mirrored ? left + piece.to - p.x : left + p.x - piece.from, p.y - piece.drop * (n + 1), 0f));
                        uv.Add(stripUvs[k]);
                    }
                    for (int k = start + 2; k < vertices.Count; k++)
                    {
                        triangles.Add(start);
                        triangles.Add(mirrored ? k : k - 1);
                        triangles.Add(mirrored ? k - 1 : k);
                    }
                }
            }
        }
    }
}
