using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace MGGameLibrary.Button
{
    public class UIHelper
    {
        public static Vector2 CenterText(SpriteFont font, string text, Rectangle container)
        {
            Vector2 textSize = font.MeasureString(text);
            return new Vector2(
                container.X + (container.Width - textSize.X) / 2f,
                container.Y + (container.Height - textSize.Y) / 2f
            );
        }

        public static Rectangle CenterRectangle(int width, int height, Rectangle container)
        {
            int x = container.X + (container.Width - width) / 2;
            int y = container.Y + (container.Height - height) / 2;
            return new Rectangle(x, y, width, height);
        }

        public static Rectangle CenterOnScreen(int width, int height, Viewport viewport, int offsetY = 0)
        {
            int x = (viewport.Width - width) / 2;
            int y = (viewport.Height - height) / 2 + offsetY;
            return new Rectangle(x, y, width, height);
        }
        public static Vector2 CenterTextOnScreen(SpriteFont font, string text, Viewport viewport, float offsetY = 0f)
        {
            Vector2 textSize = font.MeasureString(text);
            float x = (viewport.Width - textSize.X) / 2f;
            float y = (viewport.Height - textSize.Y) / 2f + offsetY;

            return new Vector2(x, y);
        }
    }
}

