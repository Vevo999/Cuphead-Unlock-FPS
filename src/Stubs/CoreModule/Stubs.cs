// Signatures only, so the helper compiles without any Unity or game file.
// At run time these types come from the game's own UnityEngine.CoreModule.dll.
using System;
using System.Collections;

namespace UnityEngine
{
    public class Object
    {
        public int GetInstanceID() { throw null; }
        public static void DontDestroyOnLoad(Object target) { throw null; }
        public static bool operator ==(Object x, Object y) { throw null; }
        public static bool operator !=(Object x, Object y) { throw null; }
        public override bool Equals(object other) { throw null; }
        public override int GetHashCode() { throw null; }
    }

    public class Component : Object
    {
        public Transform transform { get { throw null; } }
        public GameObject gameObject { get { throw null; } }
    }

    public class Behaviour : Component { }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) { throw null; }
    }

    public class YieldInstruction { }
    public sealed class Coroutine : YieldInstruction { }
    public sealed class WaitForEndOfFrame : YieldInstruction { }

    public sealed class GameObject : Object
    {
        public GameObject(string name) { }
        public bool activeInHierarchy { get { throw null; } }
        public T AddComponent<T>() where T : Component { throw null; }
    }

    public class Transform : Component
    {
        public Vector3 localPosition { get { throw null; } set { } }
        public Quaternion localRotation { get { throw null; } set { } }
        public Transform parent { get { throw null; } set { } }
        public bool hasChanged { get { throw null; } set { } }
    }

    public sealed class RectTransform : Transform { }

    public sealed class Camera : Behaviour
    {
        public delegate void CameraCallback(Camera cam);
        public static CameraCallback onPreCull;
    }

    public sealed class Application
    {
        public static int targetFrameRate { get { throw null; } set { } }
    }

    public sealed class QualitySettings : Object
    {
        public static int vSyncCount { get { throw null; } set { } }
    }

    public struct Resolution
    {
        public int refreshRate { get { throw null; } set { } }
    }

    public sealed class Screen
    {
        public static Resolution currentResolution { get { throw null; } }
    }

    public sealed class GL
    {
        public static void Flush() { throw null; }
    }

    public class Time
    {
        public static float time { get { throw null; } }
        public static float fixedTime { get { throw null; } }
        public static float unscaledTime { get { throw null; } }
        public static float deltaTime { get { throw null; } }
        public static float fixedDeltaTime { get { throw null; } set { } }
        public static int frameCount { get { throw null; } }
    }

    public struct Vector3
    {
        public float x, y, z;
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { throw null; }
        public static float Distance(Vector3 a, Vector3 b) { throw null; }
    }

    public struct Quaternion
    {
        public float x, y, z, w;
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { throw null; }
        public static float Angle(Quaternion a, Quaternion b) { throw null; }
    }

    public struct Mathf
    {
        public static float Clamp01(float value) { throw null; }
        public static int RoundToInt(float f) { throw null; }
        public static float Abs(float f) { throw null; }
        public static float Max(float a, float b) { throw null; }
    }
}
