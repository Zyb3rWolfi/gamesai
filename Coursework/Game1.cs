using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Coursework
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private ScreenManager _screenManager;

        // Set by GameState when play starts; entities use it to draw themselves
        public Camera Camera { get; set; }

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void LoadContent()
        {
            _screenManager = new ScreenManager(this);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Components (player, zombies, bullets) move first, so the screen
            // checks collisions against their new positions
            base.Update(gameTime);
            _screenManager.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // The screen clears and draws the background, then entities draw on top
            _screenManager.Draw(gameTime);
            base.Draw(gameTime);
        }
    }
}
