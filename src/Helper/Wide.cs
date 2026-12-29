using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Ultrawide: shows more scenery at the sides, with the original proportions and the original height.
    /// The picture grows as far as the art of the current scene goes. In stages, Layers continues each drawing past its end;
    /// run and gun stages show the last of their own art and then its reflection (SideScenery).
    /// Title, menus, shops and the scenes in "framed" keep the game's 16:9 picture, with a soft dark border (Border.cs).
    public static partial class Wide
    {
        private const float Original = 1.7777778f;

        /// How far one scene can open, in world units.
        private class Limits
        {
            /// Half of the widest picture the scene can fill.
            public float half = float.MaxValue;
            /// Where the art ends on each side.
            public float left = float.MinValue, right = float.MaxValue;
            /// Moves the picture sideways where one side has more art than the other.
            public float offset;
        }

        // Measured from the scenery of each scene. In stages left out, the art ends at or near the original picture.
        private static readonly Dictionary<string, Limits> scenes = new Dictionary<string, Limits>
        {
            // Maps: the limits the game itself gives to the map camera.
            { "scene_map_world_1", Art(-21.5f, 19.1f) },
            { "scene_map_world_2", Art(-15.6f, 12.7f) },
            { "scene_map_world_3", Art(-20.5f, 20.5f) },
            { "scene_map_world_DLC", Art(-21.5f, 19.1f) },

            // Run and gun
            { "scene_level_platforming_1_1F", new Limits { half = 885f, offset = 49f } },
            { "scene_level_platforming_1_2F", new Limits { half = 843f } },
            { "scene_level_platforming_2_1F", new Limits { half = 1052f, right = 28140f } },
            { "scene_level_platforming_2_2F", new Limits { half = 1052f, left = -830f } },
            { "scene_level_platforming_3_1F", new Limits { half = 1052f, left = -975f } },
            { "scene_level_platforming_3_2F", new Limits { half = 990f } },

            // Stages
            // The wall behind the castle of the baroness is cut on the right, so the picture opens more to the left.
            { "scene_level_baroness", Art(-1250f, 750f) },
        };

        private static readonly Limits noExtraArt = new Limits { half = 0f };

        // Drawn inside a dark round frame, or not measured.
        private static readonly HashSet<string> framed = new HashSet<string>
        {
            "scene_level_house_elder_kettle", "scene_level_dice_gate", "scene_level_kitchen", "scene_level_shmup_tutorial"
        };

        // Enemies and vehicles here turn back at the edge of the picture, which must stay where it was.
        private static readonly HashSet<string> originalEdges = new HashSet<string>
        {
            "scene_level_rum_runners", "scene_level_old_man", "scene_level_airplane"
        };

        private static AbstractCupheadGameCamera current;
        private static bool filled;
        private static bool keepEdges;
        private static Limits limits;
        private static Transform walls;
        /// From the camera to the middle of the original picture.
        private static float toOriginal;
        private static Transform iris;

        private static Limits Art(float left, float right)
        {
            return new Limits { half = (right - left) / 2f, left = left, right = right };
        }

        private static float ScreenAspect()
        {
            return (float)Screen.width / Screen.height;
        }

        /// The width/height of the game camera, which stops where the art does.
        private static float GameAspect()
        {
            FindCamera();
            if (limits == null) return Original;
            return Mathf.Max(Original, Mathf.Min(ScreenAspect(), limits.half / current.camera.orthographicSize));
        }

        /// The width/height of the whole picture, with the filled sides.
        private static float FullAspect()
        {
            float game = GameAspect();
            // Each side can reflect at most what the game camera shows.
            return filled ? Mathf.Max(game, Mathf.Min(ScreenAspect(), game * 3f)) : game;
        }

        /// Replaces the fixed 16:9 of each camera's rectangle.
        public static float Aspect(AbstractCupheadCamera camera)
        {
            float full = FullAspect();
            return ReferenceEquals(camera, current) ? GameAspect() : full;
        }

        /// Replaces the fixed 16:9 of the area the game treats as visible.
        public static float Edges(AbstractCupheadCamera camera)
        {
            float full = FullAspect();
            return keepEdges ? Original : full;
        }

        private static void FindCamera()
        {
            AbstractCupheadGameCamera camera = CupheadLevelCamera.Current;
            if (camera == null) camera = CupheadMapCamera.Current;
            if (camera == null) camera = CupheadCutsceneCamera.Current;
            if (ReferenceEquals(camera, current)) return;
            current = camera;
            walls = null;
            toOriginal = 0f;
            limits = null;
            filled = false;
            keepEdges = false;
            ResetSides();
            ResetLayers();
            string scene = camera == null ? null : camera.gameObject.scene.name;
            ResetBodies(scene);
            ResetWalls(scene);
            ResetBehind(scene);
            ResetEdges();
            ResetBackdrop(scene);
            ResetCutscene(scene);
            if (camera == null) return;
            scenes.TryGetValue(scene, out limits);
            // The title and the menus use the same kind of camera, but they are not stages.
            filled = camera is CupheadLevelCamera && scene.StartsWith("scene_level_") && !framed.Contains(scene);
            keepEdges = originalEdges.Contains(scene);
            stage = filled && !scene.Contains("platforming");
            if (layered.TryGetValue(scene, out layers))
            {
                filled = false;
                if (limits == null) limits = new Limits();
            }
            if (filled && limits == null) limits = noExtraArt;
            if (cutscene) limits = new Limits { half = CutsceneHalf };
        }

        /// Called instead of setting the level camera's position. Near the end of the art the wider picture stops,
        /// but it always contains everything the original picture shows.
        public static void Place(Transform camera, Vector3 position)
        {
            float x = position.x;
            position.x = PlaceX(camera, x);
            camera.position = position;
            if (limits == null || camera != current.transform) return;
            toOriginal = x - position.x;
            // The invisible walls around the players keep the places of the original game; UpdateWalls opens some of them.
            if (walls == null) walls = camera.Find("Colliders");
            if (walls == null) return;
            Vector3 local = walls.localPosition;
            if (local.x == toOriginal) return;
            local.x = toOriginal;
            walls.localPosition = local;
        }

        private static float PlaceX(Transform camera, float x)
        {
            float half = GameAspect();
            if (limits == null || camera != current.transform) return x;
            float size = current.camera.orthographicSize;
            float extra = (half - Original) * size;
            if (extra <= 0f) return x;
            half *= size;
            float placed = x + limits.offset;
            placed = Mathf.Max(placed, limits.left + half);
            placed = Mathf.Min(placed, limits.right - half);
            return Mathf.Max(x - extra, Mathf.Min(x + extra, placed));
        }

        /// Runs after each camera updates its rectangle.
        public static void LateUpdate(AbstractCupheadCamera camera)
        {
            if (camera is AbstractCupheadGameCamera) UpdateBorder(camera);
            if (camera is CupheadMapCamera)
            {
                Transform t = camera.transform;
                Vector3 position = t.position;
                float x = PlaceX(t, position.x);
                if (x == position.x) return;
                position.x = x;
                t.position = position;
            }
            else if (camera is SceneLoaderCamera)
            {
                // The closing circle covers the wider picture by growing evenly, so it stays round.
                if (iris == null) iris = camera.transform.parent.Find("Canvas/FaderContainer");
                if (iris == null) return;
                Vector3 scale = iris.localScale;
                float cover = Cover();
                if (scale.y == cover) return;
                scale.y = cover;
                iris.localScale = scale;
            }
            else if (ReferenceEquals(camera, current) && cutscene)
            {
                UpdateCutscene();
                FindBodies(current);
                if (layers != null) UpdateLayers(current);
            }
            else if (ReferenceEquals(camera, current))
            {
                UpdateWalls(current as CupheadLevelCamera);
                UpdateBehind();
                FindBodies(current);
                UpdateBackdrop(current);
                if (layers != null) UpdateLayers(current);
                else if (filled) UpdateSides(current);
            }
        }

        /// How much a picture drawn for the 16:9 screen must grow to cover the current one.
        public static float Cover()
        {
            return FullAspect() / Original;
        }

        /// The original 16:9 view, where the game builds the invisible walls.
        public static Rect OriginalBounds(AbstractCupheadCamera camera)
        {
            Vector3 p = camera.transform.position;
            float height = camera.camera.orthographicSize;
            float width = height * Original;
            return new Rect(p.x - width, p.y - height, width * 2f, height * 2f);
        }

        /// Whether a point is inside the original 16:9 view. The players' homing shots only aim at what is there,
        /// so the wider picture does not give them more targets.
        public static bool InOriginalView(AbstractCupheadCamera camera, Vector2 point, Vector2 padding)
        {
            Vector3 p = camera.transform.position;
            float height = camera.camera.orthographicSize;
            float x = p.x + (ReferenceEquals(camera, current) ? toOriginal : 0f);
            return Mathf.Abs(point.x - x) <= height * Original + padding.x && Mathf.Abs(point.y - p.y) <= height + padding.y;
        }
    }
}
