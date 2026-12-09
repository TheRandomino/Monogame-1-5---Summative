using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Monogame_1_5___Summative
{
    public enum screen
    {
        intro, clash, victory
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D fightBG;
        Texture2D introBG;
        Texture2D iconTexture;
        Texture2D heathcliffMove;
        Texture2D heathcliffHurt;
        Texture2D HeathcliffSwing;
        Texture2D erlkingMove;
        Texture2D erlkingHurt;
        Texture2D erlkingPierce;
        Rectangle window;
        Rectangle fightBGRect;
        Rectangle introBGRect;
        Rectangle heathcliffRect;
        Rectangle erlkingRect;
        SoundEffect clashSFX;
        Song throughPatchesOfVioletInst;
        screen currentScreen;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
           
        }

        protected override void Initialize()
        {

            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            this.Window.Title = "The Wild Hunt";
            _graphics.ApplyChanges();
            /*Change to intro when finished*/ currentScreen = screen.clash;
            fightBGRect = new Rectangle(0, 0, 800, 500);
            introBGRect = new Rectangle(0, 0, 800, 500);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            fightBG = Content.Load<Texture2D>("erlkingFightBG");
            introBG = Content.Load<Texture2D>("canto6");
            iconTexture = Content.Load<Texture2D>("heathcliffIcon");
            heathcliffHurt = Content.Load<Texture2D>("heathcliffHurt");
            heathcliffMove = Content.Load<Texture2D>("heathcliffMove");
            HeathcliffSwing = Content.Load<Texture2D>("HeathcliffSwing");
            erlkingHurt  = Content.Load<Texture2D>("erlkingHurt");
            erlkingMove = Content.Load<Texture2D>("erlkingMove");
            erlkingPierce = Content.Load<Texture2D>("erlkingPierce");


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (currentScreen == screen.clash)
            {
                
            }
            if (currentScreen == screen.intro)
            {
                
            }
            if (currentScreen == screen.victory)
            {
                
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();

            if (currentScreen == screen.clash)
            {
                _spriteBatch.Draw(fightBG, fightBGRect, Color.White);
            }
            if (currentScreen == screen.intro)
            {
                _spriteBatch.Draw(introBG, introBGRect, Color.White);
            }
            if (currentScreen == screen.victory)
            {
                //_spriteBatch.Draw
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
