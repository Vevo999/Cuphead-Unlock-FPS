// Signature of the one game type the helper extends. No game code is included.
using System.Collections;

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
