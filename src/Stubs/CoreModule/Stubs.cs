// Signatures only, so the helper compiles without any Unity or game file.
// At run time these types come from the game's own UnityEngine.CoreModule.dll.
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.SceneManagement
{
    public struct Scene
    {
        public string name { get { throw null; } }
        public GameObject[] GetRootGameObjects() { throw null; }
    }
}

namespace UnityEngine
{
    public class Object
    {
        public string name { get { throw null; } set { } }
        public static void Destroy(Object obj) { throw null; }
        public int GetInstanceID() { throw null; }
        public static Object[] FindObjectsOfType(System.Type type) { throw null; }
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
        public T GetComponent<T>() { throw null; }
        public bool CompareTag(string tag) { throw null; }
        public void GetComponents<T>(List<T> results) { throw null; }
    }

    public class Behaviour : Component
    {
        public bool enabled { get { throw null; } set { } }
    }

    public class Renderer : Component
    {
        public bool enabled { get { throw null; } set { } }
        public Bounds bounds { get { throw null; } }
        public int sortingLayerID { get { throw null; } set { } }
        public int sortingOrder { get { throw null; } set { } }
        public Material sharedMaterial { get { throw null; } set { } }
        public void SetPropertyBlock(MaterialPropertyBlock properties) { throw null; }
    }

    public class MeshRenderer : Renderer { }

    public sealed class MeshFilter : Component
    {
        public Mesh sharedMesh { get { throw null; } set { } }
    }

    public sealed class Mesh : Object
    {
        public Mesh() { }
        public Vector3[] vertices { get { throw null; } set { } }
        public Vector2[] uv { get { throw null; } set { } }
        public Color[] colors { get { throw null; } set { } }
        public int[] triangles { get { throw null; } set { } }
        public void RecalculateBounds() { throw null; }
    }

    public class Material : Object { }

    public sealed class MaterialPropertyBlock
    {
        public MaterialPropertyBlock() { }
        public void SetTexture(string name, Texture value) { throw null; }
    }

    public sealed class SpriteRenderer : Renderer
    {
        public Sprite sprite { get { throw null; } set { } }
        public Color color { get { throw null; } set { } }
        public bool flipX { get { throw null; } set { } }
        public bool flipY { get { throw null; } set { } }
    }

    public sealed class Sprite : Object
    {
        public Vector2[] vertices { get { throw null; } }
        public Vector2[] uv { get { throw null; } }
        public ushort[] triangles { get { throw null; } }
        public Texture2D texture { get { throw null; } }
        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { throw null; }
    }

    public enum TextureWrapMode { Repeat = 0, Clamp = 1 }

    public class Texture : Object
    {
        public virtual int width { get { throw null; } set { } }
        public virtual int height { get { throw null; } set { } }
        public TextureWrapMode wrapMode { get { throw null; } set { } }
    }

    public sealed class Texture2D : Texture
    {
        public Texture2D(int width, int height) { }
        public void SetPixel(int x, int y, Color color) { }
        public void Apply() { }
    }

    public sealed class Resources
    {
        public static Object[] FindObjectsOfTypeAll(System.Type type) { throw null; }
    }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { throw null; }
    }

    public struct Bounds
    {
        public Vector3 min { get { throw null; } set { } }
        public Vector3 max { get { throw null; } set { } }
    }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) { throw null; }
    }

    public class YieldInstruction { }
    public sealed class Coroutine : YieldInstruction { }
    public sealed class WaitForEndOfFrame : YieldInstruction { }

    public sealed class GameObject : Object
    {
        public static GameObject Find(string name) { throw null; }
        public GameObject(string name) { }
        public Transform transform { get { throw null; } }
        public bool activeInHierarchy { get { throw null; } }
        public SceneManagement.Scene scene { get { throw null; } }
        public int layer { get { throw null; } set { } }
        public T AddComponent<T>() where T : Component { throw null; }
        public void GetComponentsInChildren<T>(bool includeInactive, List<T> results) { throw null; }
    }

    public class Transform : Component
    {
        public Vector3 position { get { throw null; } set { } }
        public Vector3 localPosition { get { throw null; } set { } }
        public Vector3 localScale { get { throw null; } set { } }
        public Quaternion localRotation { get { throw null; } set { } }
        public Transform parent { get { throw null; } set { } }
        public bool hasChanged { get { throw null; } set { } }
        public Quaternion rotation { get { throw null; } set { } }
        public Vector3 lossyScale { get { throw null; } }
        public int childCount { get { throw null; } }
        public Transform GetChild(int index) { throw null; }
        public Vector3 TransformVector(Vector3 vector) { throw null; }
        public Transform Find(string name) { throw null; }
        public void SetParent(Transform parent, bool worldPositionStays) { throw null; }
    }

    public sealed class RectTransform : Transform { }

    public sealed class Camera : Behaviour
    {
        public delegate void CameraCallback(Camera cam);
        public static CameraCallback onPreCull;
        public bool orthographic { get { throw null; } set { } }
        public float orthographicSize { get { throw null; } set { } }
        public float nearClipPlane { get { throw null; } set { } }
        public float farClipPlane { get { throw null; } set { } }
        public float depth { get { throw null; } set { } }
        public int cullingMask { get { throw null; } set { } }
        public Rect rect { get { throw null; } set { } }
        public Color backgroundColor { get { throw null; } set { } }
        public CameraClearFlags clearFlags { get { throw null; } set { } }
        public Matrix4x4 projectionMatrix { get { throw null; } set { } }
        public RenderTexture targetTexture { get { throw null; } set { } }
    }

    public sealed class Random
    {
        public static float value { get { throw null; } }
    }

    public class RenderTexture : Texture
    {
        public override int width { get { throw null; } set { } }
        public override int height { get { throw null; } set { } }
        public void Release() { }
        public bool Create() { throw null; }
    }

    public enum CameraClearFlags { Skybox = 1, Color = 2, SolidColor = 2, Depth = 3, Nothing = 4 }

    public sealed class Shader : Object { }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a) { throw null; }
    }

    public struct Matrix4x4
    {
        public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar) { throw null; }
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
        public static int width { get { throw null; } }
        public static int height { get { throw null; } }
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
        public Vector3(float x, float y, float z) { throw null; }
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
        public static float Floor(float f) { throw null; }
        public static float Abs(float f) { throw null; }
        public static float Max(float a, float b) { throw null; }
        public static float Min(float a, float b) { throw null; }
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height) { }
        public float y { get { throw null; } set { } }
        public float width { get { throw null; } set { } }
        public float height { get { throw null; } set { } }
    }
}
