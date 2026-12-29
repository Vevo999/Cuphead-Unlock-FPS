// Signatures of the game types the helper uses. No game code is included.
using System.Collections;
using UnityEngine;

public class WaitForFrameTimePersistent : IEnumerator
{
    public WaitForFrameTimePersistent(float frameTime, bool useUnalteredTime) { }
    public float accumulator { get { throw null; } protected set { } }
    public float frameTime { get { throw null; } protected set { } }
    public virtual object Current { get { throw null; } }
    public bool MoveNext() { throw null; }
    public void Reset() { throw null; }
    protected virtual float deltaTime() { throw null; }
}

public abstract class AbstractCupheadCamera : MonoBehaviour
{
    public Camera camera { get { throw null; } }
}

public abstract class AbstractCupheadGameCamera : AbstractCupheadCamera { }

public class CupheadLevelCamera : AbstractCupheadGameCamera
{
    public static CupheadLevelCamera Current { get { throw null; } }
    public float Left { get { throw null; } }
    public float Right { get { throw null; } }
}

public class CupheadCutsceneCamera : AbstractCupheadGameCamera
{
    public static CupheadCutsceneCamera Current { get { throw null; } }
}

public class CupheadMapCamera : AbstractCupheadGameCamera
{
    public static CupheadMapCamera Current { get { throw null; } }
}

public class SceneLoaderCamera : AbstractCupheadCamera { }

public class Level : MonoBehaviour
{
    public static Level Current { get { throw null; } }
    public int Left { get { throw null; } }
    public int Right { get { throw null; } }
    public bool Started { get { throw null; } }
    public bool Ending { get { throw null; } }
}

public enum PlayerId { PlayerOne, PlayerTwo }

public static class PlayerManager
{
    public static AbstractPlayerController GetPlayer(PlayerId id) { throw null; }
}

public abstract class AbstractPlayerController : MonoBehaviour
{
    public bool IsDead { get { throw null; } }
    public virtual Vector3 center { get { throw null; } }
}

public class DamageDealer
{
    public class DamageTypesManager
    {
        public DamageTypesManager OnlyPlayer() { throw null; }
    }
}

public abstract class AbstractProjectile : MonoBehaviour
{
    public class CollisionProperties
    {
        public void OnlyPlayer() { }
    }
    public DamageDealer.DamageTypesManager DamagesType;
    public CollisionProperties CollisionDeath;
}

public class BasicProjectile : AbstractProjectile
{
    public virtual BasicProjectile Create(Vector2 position, float rotation, float speed) { throw null; }
}

public class ScrollingSprite : MonoBehaviour
{
    public enum Axis { X, Y }
    public Axis axis;
}

public class ScrollingAnimatedSprite : MonoBehaviour
{
    public enum Axis { X, Y }
    public Axis axis;
}

namespace UnityStandardAssets.ImageEffects
{
    public class BlurOptimized : MonoBehaviour
    {
        public enum BlurType { }
        public int downsample;
        public float blurSize;
        public int blurIterations;
        public BlurType blurType;
        public Shader blurShader;
    }
}
