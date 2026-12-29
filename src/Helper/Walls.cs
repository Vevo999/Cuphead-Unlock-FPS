using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Takes the invisible walls to the edges of the wider picture, but only on the sides where the boss reaches too.
    /// There, the places where its attacks turn, land or leave the screen move out together with the wall (Patcher.cs).
    /// Everywhere else the walls stay where the original game has them, so the wider picture never gives a safe corner.
    public static partial class Wide
    {
        /// A level that ends this close to the original picture ends there because the picture did.
        private const float SameEdge = 45f;
        /// How fast a wall comes back in, in units per second, so it never drags a player across the screen at once.
        private const float CloseSpeed = 600f;

        [System.Flags]
        private enum Sides { None = 0, Left = 1, Right = 2, Both = 3 }

        private static readonly Dictionary<string, Sides> open = new Dictionary<string, Sides>
        {
            // The boss stands on the right and everything it does travels to the left.
            { "scene_level_pirate", Sides.Left },
            { "scene_level_baroness", Sides.Left },
            // In the air there is room behind the boss too, and it shoots back at whoever stays there (Behind.cs).
            { "scene_level_flying_bird", Sides.Both },
            { "scene_level_flying_blimp", Sides.Both },
            { "scene_level_flying_mermaid", Sides.Both },
            { "scene_level_flying_cowboy", Sides.Both },
            { "scene_level_flying_genie", Sides.Both },
            { "scene_level_robot", Sides.Both },
            { "scene_level_dice_palace_flying_horse", Sides.Both },
            // The boss, or its attacks, cross the whole stage both ways.
            { "scene_level_slime", Sides.Both },
            { "scene_level_dice_palace_chips", Sides.Both },
            { "scene_level_dice_palace_eight_ball", Sides.Both },
        };

        private static Sides sides;
        private static float openLeft, openRight;
        private static float movedLeft, movedRight;
        private static bool wallsPlaced;
        private static Transform levelLeft, levelRight;

        private static void ResetWalls(string scene)
        {
            sides = Sides.None;
            if (scene != null) open.TryGetValue(scene, out sides);
            openLeft = openRight = movedLeft = movedRight = 0f;
            wallsPlaced = false;
            levelLeft = levelRight = null;
        }

        /// The left end of the level, for the players and for the bosses of the open stages.
        public static int ReachLeft(int left)
        {
            Ready();
            return left - (int)openLeft;
        }

        public static int ReachRight(int right)
        {
            Ready();
            return right + (int)openRight;
        }

        /// A place near one side, written as a number in the code of a boss.
        public static float Reach(float x)
        {
            Ready();
            return x < 0f ? x - openLeft : x + openRight;
        }

        /// The length of a path that ends on the left side.
        public static float ReachWidth(float width)
        {
            Ready();
            return width + openLeft;
        }

        /// Where a row of enemies starts to count its places. A few of them start further out, to cover the new part too.
        public static int ReachSome(int left)
        {
            Ready();
            return Random.value < 0.25f ? left - (int)openLeft : left;
        }

        /// A boss can ask before the camera has moved for the first time.
        private static void Ready()
        {
            if (wallsPlaced && ReferenceEquals(CupheadLevelCamera.Current, current)) return;
            FindCamera();
            if (current != null) UpdateWalls(current as CupheadLevelCamera);
        }

        private static void UpdateWalls(CupheadLevelCamera camera)
        {
            Level level = Level.Current;
            if (sides == Sides.None || camera == null || level == null) return;
            float size = camera.camera.orthographicSize;
            float extra = (GameAspect() - Original) * size;
            float half = Original * size;
            // The travel of the camera. Where the level is narrower than the picture, it stays in the middle.
            bool travels = camera.Right >= camera.Left;
            float left = Mathf.Max(0f, extra + toOriginal), right = Mathf.Max(0f, extra - toOriginal);
            // A boss, or another phase, holds the players further in than the picture: that side stays closed.
            if ((sides & Sides.Left) == 0 || level.Left > (travels ? camera.Left : 0f) - half + SameEdge) left = 0f;
            if ((sides & Sides.Right) == 0 || level.Right < (travels ? camera.Right : 0f) + half - SameEdge) right = 0f;
            float step = CloseSpeed * Time.deltaTime;
            openLeft = wallsPlaced ? Mathf.Max(left, openLeft - step) : left;
            openRight = wallsPlaced ? Mathf.Max(right, openRight - step) : right;
            wallsPlaced = true;

            if (walls != null)
            {
                Shift(walls.Find("Level_Wall_Left"), ref movedLeft, -openLeft);
                Shift(walls.Find("Level_Wall_Right"), ref movedRight, openRight);
            }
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
