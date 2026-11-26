using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Linq;

namespace MGGameLibrary.Button
{
    public class Button : UIElement
    {
        public event Action? Clicked;
        private bool _isHovering;
        private bool _isPressed;

        public Button(Rectangle bounds, string text, Texture2D texture, SpriteFont font) : base(bounds, text, texture, font) { }

        public override void Update(GameTime gameTime, MouseState mouse, MouseState previousMouse)
        {
            if (!Enabled) return;

            Point mousePos = new Point(mouse.X, mouse.Y);
            _isHovering = Bounds.Contains(mousePos);

            bool leftNow = mouse.LeftButton == ButtonState.Pressed;
            bool leftPrev = previousMouse.LeftButton == ButtonState.Pressed;

            _isPressed = _isHovering && leftPrev;

            if (_isHovering && leftNow && !leftPrev)
            {
                Clicked?.Invoke();
            }
        }

        protected override Color GetBackgroundColor()
        {
            if (!Enabled) return Color.DarkGray;
            if (_isPressed) return Color.DimGray;
            if (_isHovering) return Color.Gray;
            return Color.SlateGray;
        }
    }
}
