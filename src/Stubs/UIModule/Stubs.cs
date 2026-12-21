// Signatures only. See ../CoreModule/Stubs.cs.
namespace UnityEngine
{
    public sealed class Canvas : Behaviour
    {
        public delegate void WillRenderCanvases();
        public static event WillRenderCanvases willRenderCanvases { add { } remove { } }
    }
}
