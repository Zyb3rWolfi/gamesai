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


    public class GameOverState : ScreenState
    {
        SpriteBatch _spriteBatch;
        public GameOverState(Game game, SpriteFont font) : base(game) {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Teal);
            _spriteBatch.Begin();
            _spriteBatch.DrawString(Game.Content.Load<SpriteFont>("font"), "Game Over!", new Vector2(100, 100), Color.White);
            _spriteBatch.End();
        }

        public override void OnEnter() { }
        public override void OnExit() { }
        public override void OnUpdate(float seconds) { }
    }
    

   
}
