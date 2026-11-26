using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public class Zombie : DrawableGameComponent
{
    Rectangle _bounds;
    Texture2D _texture;
    SpriteBatch _spriteBatch;
    
    public Zombie(Rectangle bounds, Texture2D texture, Game game) : base(game)
    {
        _bounds = bounds;
        _texture = texture;
        _spriteBatch = new SpriteBatch(game.GraphicsDevice);
    }

    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();
        _spriteBatch.Draw(_texture, _bounds, Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }

}