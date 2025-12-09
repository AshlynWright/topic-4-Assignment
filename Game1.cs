using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace topic_4_Assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState;

        SpriteFont timeFont;

        Texture2D BombTexture;
        Rectangle BombRect;

        SoundEffect explode;

        float seconds;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.Window.Title = "Assignment - 4";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 800;  
            _graphics.PreferredBackBufferHeight = 500;  
            _graphics.ApplyChanges();


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            BombRect = new Rectangle(50, 50, 700, 400);
            //startTime = 0;
            seconds = 0;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            BombTexture = Content.Load<Texture2D>("Bomb");
            //timeFont = Content.Load<SpriteFont>("Time");
            //explode = Content.Load<SoundEffect>("explosion");

        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            
            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

           
            if (mouseState.LeftButton == ButtonState.Pressed)
                seconds = 0f;

           
            if (seconds >= 10)
            {
                explode.Play();
                seconds = 0f;  
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(BombTexture, BombRect, Color.White);
            // (10 - seconds) will display the timer as counting down from 10
            //_spriteBatch.DrawString(timeFont, (10 - seconds).ToString("00.0"), new Vector2(270, 200), Color.Black);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
