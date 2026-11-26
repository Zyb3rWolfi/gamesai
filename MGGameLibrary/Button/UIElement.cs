using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MGGameLibrary.Button
{
    public abstract class UIElement
    {
        public Rectangle Bounds { get; set; }
        public string Text { get; set; }
        public bool Visible { get; set; }
        public bool Enabled { get; set; }

        protected Texture2D Texture;
        protected SpriteFont Font;

        protected UIElement(Rectangle rectangle, string text, Texture2D texture, SpriteFont font)
        {

            Bounds = rectangle;
            Text = text;
            Font = font;
            Texture = texture;
            Visible = true;
            Enabled = true;

        }

        public virtual void Update(GameTime gameTime, MouseState mouse, MouseState previousMouse) { }

        public virtual void Draw(SpriteBatch spriteBatch)
        {

            if (!Visible) return;

            var bg = GetBackgroundColor();
            spriteBatch.Draw(Texture, Bounds, bg);

            Vector2 textSize = Font.MeasureString(Text);
            Vector2 textPos = UIHelper.CenterText(Font, Text, Bounds);
            spriteBatch.DrawString(Font, Text, textPos, GetTextColor());
        }

        protected abstract Color GetBackgroundColor();
        protected virtual Color GetTextColor() => Color.White;


    }
}
