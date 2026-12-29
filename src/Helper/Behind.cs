using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Where the wall behind a boss is open, the boss also shoots back at whoever stays there. The shots are its own:
    /// the same prefab and damage as in its other attacks, only aimed the other way.
    public static partial class Wide
    {
        /// How long a player can be behind the boss before the first shot, and the time between the others.
        private const float BehindFirst = 0.9f, BehindNext = 1.5f;
        /// A player counts as behind only near the side of the picture, not while passing over the boss.
        private const float BehindFrom = 540f, BehindGap = 90f;

        private class Guard
        {
            /// The parts that can be the boss, one for each phase.
            public string[] bosses;
            /// The script that holds the shot, and its field.
            public string owner, field;
            public float speed;
        }

        private static readonly Dictionary<string, Guard> guards = new Dictionary<string, Guard>
        {
            { "scene_level_flying_bird", Shots("FlyingBirdLevelTurret", "childPrefab", 430f, "FlyingBirdLevelSmallBird", "FlyingBirdLevelBird") },
            { "scene_level_flying_blimp", Shots("FlyingBlimpLevelGeminiShoot", "projectilePrefab", 430f, "FlyingBlimpLevelBlimpLady") },
            { "scene_level_flying_mermaid", Shots("FlyingMermaidLevelMermaid", "fishSpreadshotBulletPrefab", 430f, "FlyingMermaidLevelMerdusaHead", "FlyingMermaidLevelMerdusa", "FlyingMermaidLevelMermaid") },
            { "scene_level_flying_cowboy", Shots("FlyingCowboyLevelUFO", "projectilePrefab", 430f, "FlyingCowboyLevelMeat", "FlyingCowboyLevelCowboy") },
            { "scene_level_flying_genie", Shots("FlyingGenieLevelGenieTransform", "shotBullet", 430f, "FlyingGenieLevelGenieTransform", "FlyingGenieLevelGenie") },
            { "scene_level_robot", Shots("RobotLevelRobotHead", "nutProjectile", 430f, "RobotLevelRobot", "RobotLevelHelihead") },
            { "scene_level_dice_palace_flying_horse", Shots("DicePalaceFlyingHorseLevelMiniHorse", "bullet", 430f, "DicePalaceFlyingHorseLevelHorse") },
        };

        private static Guard guard;
        private static BasicProjectile guardShot;
        private static float behindTime;

        private static Guard Shots(string owner, string field, float speed, params string[] bosses)
        {
            return new Guard { owner = owner, field = field, speed = speed, bosses = bosses };
        }

        private static void ResetBehind(string scene)
        {
            guard = null;
            if (scene != null) guards.TryGetValue(scene, out guard);
            guardShot = null;
            behindTime = 0f;
        }

        private static void UpdateBehind()
        {
            if (guard == null || openRight <= 0f) return;
            Level level = Level.Current;
            if (level == null || !level.Started || level.Ending) return;
            AbstractPlayerController player = Hiding(PlayerId.PlayerOne);
            if (player == null) player = Hiding(PlayerId.PlayerTwo);
            if (player == null)
            {
                behindTime = 0f;
                return;
            }
            behindTime += Time.deltaTime;
            if (behindTime < BehindFirst) return;
            behindTime = BehindFirst - BehindNext;
            Transform boss = Boss();
            if (boss == null || player.center.x < boss.position.x + BehindGap) return;
            if (guardShot == null) guardShot = FindShot();
            if (guardShot == null) return;
            Vector3 to = player.center;
            // Some bosses are placed by their feet, below the picture.
            Vector2 from = new Vector2(boss.position.x, Mathf.Max(-200f, Mathf.Min(200f, boss.position.y)));
            double angle = System.Math.Atan2(to.y - from.y, to.x - from.x) * 180.0 / System.Math.PI;
            BasicProjectile shot = guardShot.Create(from, (float)angle, guard.speed);
            shot.CollisionDeath.OnlyPlayer();
            shot.DamagesType.OnlyPlayer();
        }

        private static AbstractPlayerController Hiding(PlayerId id)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(id);
            return player != null && !player.IsDead && player.center.x > BehindFrom ? player : null;
        }

        /// The part of the boss that is in the picture now.
        private static Transform Boss()
        {
            float half = GameAspect() * current.camera.orthographicSize;
            float middle = current.transform.position.x;
            Transform low = null;
            for (int i = 0; i < guard.bosses.Length; i++)
            {
                foreach (Object o in Object.FindObjectsOfType(GameType(guard.bosses[i])))
                {
                    Transform t = ((Component)o).transform;
                    Vector3 p = t.position;
                    if (Mathf.Abs(p.x - middle) >= half) continue;
                    if (Mathf.Abs(p.y) < 360f) return t;
                    low = t;
                }
            }
            return low;
        }

        private static BasicProjectile FindShot()
        {
            System.Type owner = GameType(guard.owner);
            FieldInfo field = owner.GetField(guard.field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            // Most of these scripts are on prefabs, which only this finds.
            foreach (Object o in Resources.FindObjectsOfTypeAll(owner))
            {
                BasicProjectile shot = field.GetValue(o) as BasicProjectile;
                if (shot != null) return shot;
            }
            return null;
        }

        private static System.Type GameType(string name)
        {
            return typeof(Level).Assembly.GetType(name);
        }
    }
}
