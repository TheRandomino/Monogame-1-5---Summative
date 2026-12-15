using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;

namespace Monogame_1_5___Summative
{
    public enum Screen
    {
        intro, clash, victory
    }

    public enum CharacterState
    {
        move, hurt, attack
    }
    public enum ClashResult
    {
        win, lose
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
        Screen currentScreen;
        Vector2 clashWinSpeed;
        Vector2 clashLoseSpeed;
        Vector2 clashWinKnockback;
        Vector2 clashLoseKnockback;
        Vector2 heathcliffSpeed, erlkingSpeed;
        ClashResult clashResult;
        CharacterState heathcliffState = CharacterState.move;
        CharacterState erlkingState = CharacterState.move;
        bool clash = false;
        int clashNum;
        Random generator = new Random();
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
            currentScreen = Screen.clash;
            fightBGRect = new Rectangle(0, 0, 800, 500);
            introBGRect = new Rectangle(0, 0, 800, 500);
            heathcliffRect = new Rectangle(0, 300, 201, 150);
            erlkingRect = new Rectangle(window.Width - 240, 267, 359, 183);
            clashLoseSpeed = new Vector2(8, 0);
            heathcliffSpeed = new Vector2(8, 0);
            erlkingSpeed = new Vector2(-8, 0);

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
            HeathcliffSwing = Content.Load<Texture2D>("heathcliffDownSwing");
            erlkingHurt  = Content.Load<Texture2D>("erlkingHurt");
            erlkingMove = Content.Load<Texture2D>("erlkingMove");
            erlkingPierce = Content.Load<Texture2D>("erlkingPierce");
            clashSFX = Content.Load<SoundEffect>("limbus_company_clash");
            throughPatchesOfVioletInst = Content.Load<Song>("throughPatchesOfVioletInstrumental");


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (currentScreen == Screen.clash)
            {
                
                if (clash)
                {
                    clashSFX.Play();
                    clashNum = generator.Next(1, 3);
                    if (clashNum == 1)
                    {
                        clashResult = ClashResult.win;
                        heathcliffState = CharacterState.attack;
                        erlkingState = CharacterState.hurt;
                        clash = false;
                        
                    }
                    else
                    {
                        clashResult = ClashResult.lose;
                        heathcliffState = CharacterState.hurt;
                        erlkingState = CharacterState.attack;
                        clash = false;
                    }

                    erlkingSpeed *= -1;
                    erlkingRect.X += (int)clashLoseSpeed.X;

                    heathcliffSpeed *= -1;
                    heathcliffRect.X += (int)heathcliffSpeed.X;


                }

                // Moves while they are not in the center
                if (erlkingRect.X >= window.Width / 2)
                {
                    erlkingRect.X += (int)erlkingSpeed.X;
                }
                if (heathcliffRect.X <= window.Width / 2 - heathcliffRect.X)
                {
                    heathcliffRect.X += (int)heathcliffSpeed.X;
                }
                if (erlkingRect.X <= window.Width / 2 && heathcliffRect.X >= window.Width / 2 - heathcliffRect.X)
                {
                    clash = true;
                }
                if (erlkingRect.X > (window.Width - 240) - 1)
                {
                    erlkingSpeed *= -1;
                    erlkingState = CharacterState.move;
                }
                if (heathcliffRect.X < -1)
                {
                    heathcliffSpeed *= -1;
                    heathcliffState = CharacterState.move;
                }
            }
            if (currentScreen == Screen.intro)
            {
                
            }
            if (currentScreen == Screen.victory)
            {
                
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();

            if (currentScreen == Screen.clash)
            {
                _spriteBatch.Draw(fightBG, fightBGRect, Color.White);
                if (heathcliffState == CharacterState.move)
                {
                    heathcliffRect.Width = 201;
                    heathcliffRect.Height = 150;
                    _spriteBatch.Draw(heathcliffMove, heathcliffRect, Color.MediumPurple);
                }
                if (heathcliffState == CharacterState.hurt)
                {
                    heathcliffRect.Width = 191;
                    heathcliffRect.Height = 150;
                    _spriteBatch.Draw(heathcliffHurt, heathcliffRect, Color.MediumPurple);
                }
                if (heathcliffState == CharacterState.attack)
                {
                    heathcliffRect.Width = 217;
                    heathcliffRect.Height = 150;
                    _spriteBatch.Draw(HeathcliffSwing, heathcliffRect, Color.MediumPurple);
                }
                if (erlkingState == CharacterState.move)
                {
                    erlkingRect.Width = 359;
                    erlkingRect.Height = 183;
                    _spriteBatch.Draw(erlkingMove, erlkingRect, null, Color.MediumPurple, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 1f);
                }
                if (erlkingState == CharacterState.hurt)
                {
                    erlkingRect.Width = 248;
                    erlkingRect.Height = 173;
                    _spriteBatch.Draw(erlkingHurt, erlkingRect, null, Color.MediumPurple, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 1f);
                }
                if (erlkingState == CharacterState.attack)
                {
                    erlkingRect.Width = 411;
                    erlkingRect.Height = 188;
                    _spriteBatch.Draw(erlkingPierce, erlkingRect, null, Color.MediumPurple, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 1f);
                }
            }
            if (currentScreen == Screen.intro)
            {
                _spriteBatch.Draw(introBG, introBGRect, Color.White);
            }
            if (currentScreen == Screen.victory)
            {
                //_spriteBatch.Draw
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
