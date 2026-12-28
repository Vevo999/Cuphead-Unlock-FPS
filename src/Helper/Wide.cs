using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Ultrawide: shows more scenery at the sides, with the original proportions and the original height.
    /// The picture grows as far as the art of the current scene goes; in stages, SideScenery fills what is left.
    /// Title, menus, shops, cutscenes and the scenes in "framed" keep the game's 16:9 picture.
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

            // Bosses and single-screen stages
            { "scene_level_frogs", Art(-810f, 795f) },
            { "scene_level_dragon", Art(-790f, 790f) },
            { "scene_level_flying_bird", Art(-1090f, 1090f) },
            { "scene_level_flying_blimp", Art(-845f, 845f) },
            { "scene_level_slime", Art(-690f, 710f) },
            { "scene_level_robot", Art(-712f, 712f) },
            { "scene_level_clown", Art(-725f, 690f) },
            { "scene_level_dice_palace_booze", Art(-705f, 685f) },
            { "scene_level_dice_palace_flying_horse", Art(-790f, 790f) },
            { "scene_level_dice_palace_flying_memory", Art(-755f, 730f) },
            { "scene_level_mausoleum", Art(-834f, 844f) },
            { "scene_level_chalice_tutorial", Art(-894f, 1015f) },
            { "scene_level_chess_castle", Art(-919f, 924f) },
        };

        private static readonly Limits noExtraArt = new Limits { half = 0f };

        // Drawn inside a dark round frame, or not measured.
        private static readonly HashSet<string> framed = new HashSet<string>
        {
            "scene_level_house_elder_kettle", "scene_level_dice_gate", "scene_level_kitchen", "scene_level_shmup_tutorial"
        };

        // Stages where a reflection repeats faces or large objects, or whose scenery could not be checked.
        // Their sides fade into black instead: how far, in units of the original 1280 wide picture, on each side.
        private static readonly Dictionary<string, Fade> faded = new Dictionary<string, Fade>
        {
            // The castle has real art past the original picture on the right, so that side fades later.
            { "scene_level_baroness", new Fade(55f, 115f) },
            { "scene_level_train", new Fade(70f, 70f) },
            { "scene_level_dice_palace_chips", new Fade(70f, 70f) },
            { "scene_level_dice_palace_cigar", new Fade(70f, 70f) },
            { "scene_level_dice_palace_rabbit", new Fade(70f, 70f) },
            { "scene_level_dice_palace_eight_ball", new Fade(70f, 70f) },
            { "scene_level_flying_genie", new Fade(70f, 70f) },
            { "scene_level_airplane", new Fade(70f, 70f) },
            { "scene_level_old_man", new Fade(70f, 70f) },
            { "scene_level_snow_cult", new Fade(70f, 70f) },
            { "scene_level_graveyard", new Fade(70f, 70f) },
            { "scene_level_chess_queen", new Fade(70f, 70f) },
        };

        private class Fade
        {
            public readonly float left, right;
            public Fade(float left, float right) { this.left = left; this.right = right; }
        }

        // Enemies and vehicles here turn back at the edge of the picture, which must stay where it was.
        private static readonly HashSet<string> originalEdges = new HashSet<string>
        {
            "scene_level_rum_runners", "scene_level_old_man", "scene_level_airplane"
        };

        private static AbstractCupheadGameCamera current;
        private static Fade fade;
        private static bool filled;
        private static bool keepEdges;
        private static Limits limits;
        private static Transform walls;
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
            if (ReferenceEquals(camera, current)) return;
            current = camera;
            walls = null;
            limits = null;
            filled = false;
            keepEdges = false;
            ResetSides();
            if (camera == null) return;
            string scene = camera.gameObject.scene.name;
            scenes.TryGetValue(scene, out limits);
            faded.TryGetValue(scene, out fade);
            filled = camera is CupheadLevelCamera && !framed.Contains(scene);
            keepEdges = originalEdges.Contains(scene);
            stage = filled && !scene.Contains("platforming");
            if (filled && limits == null) limits = noExtraArt;
        }

        /// Called instead of setting the level camera's position. Near the end of the art the wider picture stops,
        /// but it always contains everything the original picture shows.
        public static void Place(Transform camera, Vector3 position)
        {
            float x = position.x;
            position.x = PlaceX(camera, x);
            camera.position = position;
            if (limits == null || camera != current.transform) return;
            // The invisible walls around the players stay where the original game has them.
            if (walls == null) walls = camera.Find("Colliders");
            if (walls == null) return;
            Vector3 local = walls.localPosition;
            float back = x - position.x;
            if (local.x == back) return;
            local.x = back;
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
            else if (filled && ReferenceEquals(camera, current))
            {
                UpdateSides(current);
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
    }
}
