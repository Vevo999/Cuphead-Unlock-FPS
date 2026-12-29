using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Attacks that appear, turn round or disappear just past the 16:9 picture do it past the wide one, out of sight.
    /// What happens where the players can be stays the same: the same paths, speeds and aim (see the list in Patcher.cs).
    public static partial class Wide
    {
        /// How long the space between clouds is a little wider, until they come from the new place.
        private const float CloudsTime = 15f;

        private static float cloudsStart;
        private static float frontSpacing, backSpacing;

        private static void ResetEdges()
        {
            cloudsStart = -1f;
            frontSpacing = backSpacing = 0f;
        }

        /// How much wider the picture is on one side, with walls or without.
        private static float Beyond(int side)
        {
            Ready();
            if (current == null) return 0f;
            float extra = (GameAspect() - Original) * current.camera.orthographicSize;
            return Mathf.Max(0f, extra - side * toOriginal);
        }

        /// A place just outside the original picture, moved outside the wide one.
        public static float OutsideEdge(float x)
        {
            return x < 0f ? x - Beyond(-1) : x + Beyond(1);
        }

        public static int OutsideWhole(int x)
        {
            return x < 0 ? OutsideLeft(x) : OutsideRight(x);
        }

        public static int OutsideLeft(int x)
        {
            return x - (int)(Beyond(-1) + 0.5f);
        }

        public static int OutsideRight(int x)
        {
            return x + (int)(Beyond(1) + 0.5f);
        }

        public static Vector3 OutsidePoint(Vector3 point)
        {
            // Zero is where parts are kept while they are not in use.
            if (Mathf.Abs(point.x) > 1f) point.x = OutsideEdge(point.x);
            return point;
        }

        /// The wait of something that leaves the picture and comes back. The longer way there and back takes that much less
        /// waiting, so it returns to the players at the same moment as before.
        public static float Sooner(float wait, float speed)
        {
            speed = Mathf.Abs(speed);
            return speed < 1f ? wait : Mathf.Max(0f, wait - (Beyond(-1) + Beyond(1)) / speed);
        }

        /// The time for a path to the left that is now longer, at the same speed.
        public static float Longer(float time, float start)
        {
            float before = start + 740f;
            return before < 1f ? time : time * (before + Beyond(-1)) / before;
        }

        /// The same number of shots from further away, closer together, so that the space between them is the same.
        public static float Narrower(float angle)
        {
            return angle * 705f / (705f + Beyond(1));
        }

        /// A wave that starts further out still passes the players at the same height.
        public static float WaveStart(float phase, float length)
        {
            return length < 1f ? phase : phase - Beyond(1) / length;
        }

        /// Something that jumps in starts whole jumps further out, and so lands on the same places.
        public static Vector3 JumpStart(Vector3 point, float speedX, float speedY, float gravity)
        {
            float jump = Mathf.Abs(speedX) * 2f * speedY / Mathf.Max(1f, gravity);
            float more = Beyond(speedX > 0f ? -1 : 1);
            if (more <= 0f || jump < 50f) return point;
            float jumps = Mathf.Floor(more / jump) + 1f;
            point.x -= jumps * jump * (speedX > 0f ? 1f : -1f);
            return point;
        }

        /// The clouds to stand on. Moving their start at once would leave a hole in the row.
        public static float OutsideClouds(float x)
        {
            if (cloudsStart < 0f) cloudsStart = Time.unscaledTime;
            float part = Mathf.Min(1f, (Time.unscaledTime - cloudsStart) / CloudsTime);
            return x + (OutsideEdge(x) - x) * part;
        }

        /// The row of swings: a few more on each side, with the others at the same places.
        public static float SwingFront(float spacing)
        {
            return frontSpacing = spacing;
        }

        public static float SwingBack(float spacing)
        {
            return backSpacing = spacing;
        }

        private static int MoreSwings()
        {
            float least = Mathf.Min(frontSpacing, backSpacing);
            if (least < 50f) return 0;
            return (int)System.Math.Ceiling(Mathf.Max(Beyond(-1), Beyond(1)) / least);
        }

        public static int Swings(int count)
        {
            return count + 2 * MoreSwings();
        }

        public static float SwingsBetween(float count)
        {
            return count + MoreSwings();
        }

        public static float SwingEdge(float x)
        {
            return x < 0f ? x - MoreSwings() * frontSpacing : x + MoreSwings() * backSpacing;
        }

        /// The invisible walls stop the players, but a shot flies on until it is out of the picture.
        public static bool DiesAtWall(bool dies, AbstractProjectile shot)
        {
            if (!dies || Beyond(-1) + Beyond(1) <= 0f) return dies;
            float x = shot.transform.position.x - current.transform.position.x;
            int side = x + toOriginal < 0f ? -1 : 1;
            float half = Original * current.camera.orthographicSize;
            float past = (x + toOriginal) * side - half;
            // Walls inside the stage are real ones.
            if (past < -100f || past > Beyond(side) + 100f) return true;
            if (shot.CompareTag("PlayerProjectile"))
            {
                // The others need the wall or the ground to end.
                if (!(shot is BasicProjectile)) return true;
                Collider2D collider = shot.GetComponent<Collider2D>();
                // Nothing can be hit out there that could not be hit before.
                if (collider != null) collider.enabled = false;
            }
            return false;
        }
    }
}
