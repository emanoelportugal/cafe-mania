using UnityEngine;

namespace CafeGame.Utilities
{
    public static class RuntimeSpriteFactory
    {
        private static Sprite square;
        public static Sprite Square => square != null ? square : square = CreateSquare();

        private static Sprite CreateSquare()
        {
            var texture = new Texture2D(1, 1) { name = "Runtime Square" };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
