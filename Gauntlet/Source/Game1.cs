using Gauntlet.DesktopGL.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

namespace Gauntlet;

public class Game1() : Core ("Gauntlet", 1600, 900, false)
{
    
    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
        ChangeScene(new RoomScene()); // New levelscene
    }

    protected override void LoadContent()
    {
        base.LoadContent();
        
    }

    protected override void Update(GameTime gameTime)
    {
        #if !__IOS__
                // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
                // (iOS does not allow programmatically closing an app.)
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                    Exit();
        #endif

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        /*
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        */

        base.Draw(gameTime);
    }
}
