using UnityEngine;

namespace CupheadUnlockFPS
{
    /// Screens and stages that stay 16:9 darken softly toward the edge of the picture instead of ending in a hard cut.
    /// The border lies inside the picture, so it shows nothing that the original game hides. The HUD is drawn over it.
    public static partial class Wide
    {
        /// In units of the original 1280 wide picture.
        private const float BorderLength = 60f;

        private static AbstractCupheadCamera bordered;
        private static Transform leftBorder, rightBorder;

        private static void UpdateBorder(AbstractCupheadCamera camera)
        {
            bool needed = ScreenAspect() > Original + 0.001f && FullAspect() <= Original + 0.001f;
            if (!ReferenceEquals(camera, bordered) || rightBorder == null)
            {
                if (!needed) return;
                bordered = camera;
                Texture2D texture = GradientTexture();
                leftBorder = NewShade(camera.camera, texture);
                rightBorder = NewShade(camera.camera, texture);
            }
            float size = camera.camera.orthographicSize;
            float length = needed ? BorderLength * size / 360f : 0f;
            float start = size * Original - length;
            float z = (camera.camera.nearClipPlane + camera.camera.farClipPlane) / 2f;
            Shade(rightBorder, start, length, size, z);
            Shade(leftBorder, -start, -length, size, z);
        }
    }
}
