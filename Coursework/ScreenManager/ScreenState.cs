using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MGGameLibrary;

namespace Coursework
{
    public abstract class ScreenState : DrawableGameComponent, IState
    {
        protected ScreenState(Game game) : base(game) { }
        public abstract void OnEnter();
        public abstract void OnExit();
        public abstract void OnUpdate(float seconds);
        public abstract override void Draw(GameTime gameTime);
    }

    public class TitleScreenState : ScreenState
    {
        SpriteBatch _spriteBatch;
        public TitleScreenState(Game game, SpriteFont font) : base(game) {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Teal);
            _spriteBatch.Begin();
            _spriteBatch.DrawString(Game.Content.Load<SpriteFont>("font"), "Press Space to Start, C for Credits", new Vector2(100, 100), Color.White);
            _spriteBatch.End();
        }

        public override void OnEnter() { }
        public override void OnExit() { }
        public override void OnUpdate(float seconds) { }
    }

    public class FlashScreenState : ScreenState
    {
        public Timer Timer;
        public Texture2D Texture;
        public SpriteBatch SpriteBatch { get; private set; }

        public FlashScreenState(float time, Texture2D texture, Game game) : base(game)
        {
            Timer = new Timer(time);
            Texture = texture;
            SpriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Blue);
            SpriteBatch.Begin();
            SpriteBatch.Draw(Texture, new Vector2((GraphicsDevice.Viewport.Width - Texture.Width) / 2, (GraphicsDevice.Viewport.Height - Texture.Height) / 2), Color.White);
            SpriteBatch.End();
        }

        public override void OnEnter()
        {
            this.Timer.Start();
        }

        public override void OnExit() { }

        public override void OnUpdate(float seconds)
        {
            this.Timer.Update(seconds);
        }
    }

   
}
