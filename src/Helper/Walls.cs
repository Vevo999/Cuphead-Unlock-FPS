using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Takes the invisible walls beside the players to the edges of the wider picture.
    /// Only the walls and the players' own limits move: the numbers that bosses use to walk and turn stay as they are.
    public static partial class Wide
    {
        /// A level that ends this close to the original picture ends there because the picture did.
        private const float SameEdge = 45f;
        /// How fast a wall comes back in, in units per second, so it never drags a player across the screen at once.
        private const float CloseSpeed = 600f;

        // Stages with floor, or open air, all the way to the sides. The rest have a pit, a machine or a frame there.
        // The number is the farthest that the walls may move, where the floor ends sooner than the picture.
        private static readonly Dictionary<string, float> open = new Dictionary<string, float>
        {
            { "scene_level_pirate", float.MaxValue },
            { "scene_level_flower", float.MaxValue },
            { "scene_level_veggies", float.MaxValue },
            { "scene_level_frogs", float.MaxValue },
            { "scene_level_mouse", float.MaxValue },
            { "scene_level_slime", float.MaxValue },
            { "scene_level_baroness", float.MaxValue },
            { "scene_level_clown", float.MaxValue },
            { "scene_level_sally_stage_play", float.MaxValue },
            { "scene_level_mausoleum", float.MaxValue },
            { "scene_level_snow_cult", float.MaxValue },
            { "scene_level_rum_runners", 95f },
            { "scene_level_dice_palace_chips", float.MaxValue },
            { "scene_level_dice_palace_booze", float.MaxValue },
            { "scene_level_dice_palace_roulette", float.MaxValue },
            { "scene_level_dice_palace_rabbit", float.MaxValue },
            { "scene_level_dice_palace_eight_ball", float.MaxValue },
            { "scene_level_chess_knight", float.MaxValue },
            { "scene_level_chess_pawn", float.MaxValue },
            { "scene_level_chess_queen", float.MaxValue },
            { "scene_level_chess_rook", float.MaxValue },
            { "scene_level_chess_bishop", float.MaxValue },
            // Airplane stages
            { "scene_level_flying_bird", float.MaxValue },
            { "scene_level_flying_blimp", float.MaxValue },
            { "scene_level_flying_mermaid", float.MaxValue },
            { "scene_level_flying_cowboy", float.MaxValue },
            { "scene_level_robot", float.MaxValue },
            { "scene_level_dice_palace_flying_horse", float.MaxValue },
        };

        /// How far the walls may move here: zero keeps them.
        private static float reach;
        /// Run and gun: only the walls that follow the camera move, never the ends of the level.
        private static bool followsCamera;
        /// How far the camera stands from where the original game would put it.
        private static float cameraBack;
        private static float openLeft, openRight;
        private static float movedLeft, movedRight;
        private static bool placed;
        private static Transform levelLeft, levelRight;

        private static void ResetWalls(string scene)
        {
            reach = 0f;
            followsCamera = scene != null && scene.Contains("platforming");
            if (followsCamera) reach = float.MaxValue;
            else if (scene != null) open.TryGetValue(scene, out reach);
            cameraBack = openLeft = openRight = movedLeft = movedRight = 0f;
            placed = false;
            levelLeft = levelRight = null;
        }

        /// The limits of the players. Everything else in the game keeps reading the original ones.
        public static int PlayerLeft(int left)
        {
            return followsCamera ? left : left - (int)openLeft;
        }

        public static int PlayerRight(int right)
        {
            return followsCamera ? right : right + (int)openRight;
        }

        private static void UpdateWalls(CupheadLevelCamera camera)
        {
            Level level = Level.Current;
            if (reach <= 0f || limits == null || level == null) return;
            float size = camera.camera.orthographicSize;
            float extra = (GameAspect() - Original) * size;
            float left = Mathf.Max(0f, Mathf.Min(reach, extra + cameraBack));
            float right = Mathf.Max(0f, Mathf.Min(reach, extra - cameraBack));
            if (!followsCamera)
            {
                // The travel of the camera. Where the level is narrower than the picture, it stays in the middle.
                bool travels = camera.Right >= camera.Left;
                float half = Original * size;
                // A boss, or another phase, holds the players further in than the picture: that side stays closed.
                if (level.Left > (travels ? camera.Left : 0f) - half + SameEdge) left = 0f;
                if (level.Right < (travels ? camera.Right : 0f) + half - SameEdge) right = 0f;
            }
            float step = CloseSpeed * Time.deltaTime;
            openLeft = placed ? Mathf.Max(left, openLeft - step) : left;
            openRight = placed ? Mathf.Max(right, openRight - step) : right;
            placed = true;

            if (walls != null)
            {
                Shift(walls.Find("Level_Wall_Left"), ref movedLeft, -openLeft);
                Shift(walls.Find("Level_Wall_Right"), ref movedRight, openRight);
            }
            if (followsCamera) return;
            if (levelLeft == null) levelLeft = level.transform.Find("Colliders/Level_Wall_Left");
            if (levelRight == null) levelRight = level.transform.Find("Colliders/Level_Wall_Right");
            // Each wall is 400 units thick, and the game places it by its middle.
            SetX(levelLeft, level.Left - (int)openLeft - 200f);
            SetX(levelRight, level.Right + (int)openRight + 200f);
        }

        private static void Shift(Transform wall, ref float moved, float to)
        {
            if (wall == null || moved == to) return;
            Vector3 position = wall.position;
            position.x += to - moved;
            wall.position = position;
            moved = to;
        }

        private static void SetX(Transform wall, float x)
        {
            if (wall == null) return;
            Vector3 position = wall.position;
            if (Mathf.Abs(position.x - x) < 0.01f) return;
            position.x = x;
            wall.position = position;
        }
    }
}
