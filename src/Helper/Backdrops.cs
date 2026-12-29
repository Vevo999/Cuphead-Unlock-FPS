using System.Collections.Generic;
using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Two stages film part of their scenery with a second camera and show it on a 16:9 board behind or in front of the stage.
    /// The film and the board become as wide as the screen; what the second camera sees at the sides comes from LayerTable.cs.
    public static partial class Wide
    {
        // The second camera, and the board below the level camera.
        private static readonly Dictionary<string, string[]> backdrops = new Dictionary<string, string[]>
        {
            { "scene_level_airplane", new[] { "BGCamera", "BGTexture" } },
            { "scene_level_old_man", new[] { "GeeseCamera", "GeeseTexture" } },
        };

        private static string[] backdrop;
        private static Camera filming;
        private static Transform board;

        private static void ResetBackdrop(string scene)
        {
            filming = null;
            board = null;
            backdrop = null;
            if (scene != null) backdrops.TryGetValue(scene, out backdrop);
        }

        private static void UpdateBackdrop(AbstractCupheadGameCamera camera)
        {
            if (backdrop == null) return;
            if (board == null || filming == null)
            {
                board = camera.transform.Find(backdrop[1]);
                GameObject go = GameObject.Find(backdrop[0]);
                if (go != null) filming = go.transform.GetComponent<Camera>();
                if (board == null || filming == null) return;
            }
            RenderTexture film = filming.targetTexture;
            if (film == null) return;
            float aspect = Mathf.Max(Original, FullAspect());
            int width = Mathf.RoundToInt(film.height * aspect);
            if (film.width != width)
            {
                film.Release();
                film.width = width;
                film.Create();
            }
            Vector3 scale = board.localScale;
            float wide = scale.y * aspect;
            if (Mathf.Abs(scale.x - wide) < 0.01f) return;
            scale.x = wide;
            board.localScale = scale;
        }
    }
}
