using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Nestad_Athor.Items;
using System;


//Hi

namespace Nestad_Athor
{
    public class Game1 : Game
    {
        //Level variables
        public int Level = 0;

        Tears tears = new Tears(0, 0);
        Player player = new Player();
        Damage_up_items damage = new Damage_up_items();
        Allstatsup statup = new Allstatsup();
        TumorBoss tumor = new TumorBoss();

        Spitters spitter = new Spitters(1000, 400);
        Spitters spitter2 = new Spitters(1000, 200);
        Spitters spitter3 = new Spitters(1000, 600);
        
        CancerousCell cancerousCell = new CancerousCell(1200, 400, 200);
        CancerousCell cancerousCell2 = new CancerousCell(1000, 400, 200);
        CancerousCell cancerousCell3 = new CancerousCell(1400, 400, 200);
        CancerousCell cancerousCell4 = new CancerousCell(20, 20, 300);
        CancerousCell cancerousCell5 = new CancerousCell(1800, 400, 250);
        CancerousCell cancerousCell6 = new CancerousCell(1400, 400, 300);

        private GraphicsDeviceManager _graphics;
        public Texture2D TearTexture;
        SpriteBatch spriteBatch;
        Texture2D LevelWalls;
        public Texture2D FloorTexture;
        public Texture2D tumorBossTexture;
        public Texture2D StatupItem;
        Texture2D playerTexture;
       
        public Texture2D cancerousCellTexture;
        Texture2D Door;
        Texture2D loadingScreenTexture;
        Texture2D PlayerAttackTexture;
        Texture2D PlayerHitboxTexture;
        public Texture2D SpittersTexture;
        public Texture2D TearsTexture;
        public Texture2D PinkTearsTexture;
        public Texture2D ChemoSpriteSheet;
        public Texture2D HealthBarTexture;
        public Texture2D EnemyHealthBarTexture;
        public SpriteFont StartScreenText;
        public Texture2D chunkofflesh;
        public SoundEffect chemoDead;
        public SoundEffect swordSlash;
        public SoundEffect bloodSplat;
        public SoundEffect minigun;
        public SoundEffect minigunEnd;
        public static Random soundRandom = new Random();
        Song backgroundSong;

        void PlaySongFromStart()
        {
            MediaPlayer.Stop();
            MediaPlayer.Play(backgroundSong);
        }

        public static float RandomPitch()
        {
            return (float)(soundRandom.NextDouble() * 0.3 - 0.15);
        }

        public void PlayRandomPitch(SoundEffect sound, float volume = 0.05f)
        {
            sound.Play(volume, RandomPitch(), 0f);
        }

        KeyboardState previousKeyboardState;

        // Window is like 1800x1080 so everythin is like black
        public const int VirtualWidth = 1800;
        public const int VirtualHeight = 1080;
        RenderTarget2D gameScreen;
        bool resizing = false;

        static Rectangle screenArea = new Rectangle(0, 0, VirtualWidth, VirtualHeight);

        public static Vector2 WindowToGame(Point windowPoint)
        {
            float scale = (float)screenArea.Width / VirtualWidth;
            return new Vector2((windowPoint.X - screenArea.X) / scale,
                               (windowPoint.Y - screenArea.Y) / scale);
        }

        // When the window is resized, make the back buffer match the new window size
        void OnWindowResized(object sender, EventArgs e)
        {
            if (resizing || Window.ClientBounds.Width == 0 || Window.ClientBounds.Height == 0) return;
            resizing = true;
            _graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
            _graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;
            _graphics.ApplyChanges();
            resizing = false;
        }

        // Max limit or smth
        Rectangle FitToWindow()
        {
            int windowWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int windowHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
            float scale = Math.Min((float)windowWidth / VirtualWidth, (float)windowHeight / VirtualHeight);
            int width = (int)(VirtualWidth * scale);
            int height = (int)(VirtualHeight * scale);
            return new Rectangle((windowWidth - width) / 2, (windowHeight - height) / 2, width, height);
        }

        // Puts the player, enemies and items back to how they start and goes to level 1
        void Restart()
        {
            tumor.StopMinigun();

            tears = new Tears(0, 0);
            player = new Player();
            damage = new Damage_up_items();
            statup = new Allstatsup();
            tumor = new TumorBoss();

            spitter = new Spitters(1000, 400);
            spitter2 = new Spitters(1000, 200);
            spitter3 = new Spitters(1000, 600);

            cancerousCell = new CancerousCell(1200, 400, 200);
            cancerousCell2 = new CancerousCell(1000, 400, 200);
            cancerousCell3 = new CancerousCell(1400, 400, 200); // same as the start values
            cancerousCell4 = new CancerousCell(20, 20, 300);
            cancerousCell5 = new CancerousCell(1800, 400, 250); // same as the start values
            cancerousCell6 = new CancerousCell(1400, 400, 300);

            Level = 1;
            PlaySongFromStart();
        }



        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.AllowAltF4 = true;
            Window.AllowUserResizing = true;

            _graphics.PreferredBackBufferWidth = 1800;
            _graphics.PreferredBackBufferHeight = 1080;

            Window.ClientSizeChanged += OnWindowResized;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {


            //Area for sounds 
           chemoDead = Content.Load<SoundEffect>("Chemo//SFX//chemoDeath");
           swordSlash = Content.Load<SoundEffect>("Chemo//SFX//swordSlash");
           bloodSplat = Content.Load<SoundEffect>("SFX//BloodSplat");
           minigun = Content.Load<SoundEffect>("SFX//Minigun");
           minigunEnd = Content.Load<SoundEffect>("SFX//MinigunEnd");

           backgroundSong = Content.Load<Song>("Music//HeartStyle");
           MediaPlayer.IsRepeating = true;
           MediaPlayer.Volume = 0.6f;


            
            // List of the creating of Textures
            playerTexture = new Texture2D(GraphicsDevice, 1, 1);
            playerTexture.SetData(new[] { Color.White });

            StatupItem = new Texture2D(GraphicsDevice, 1, 1);
            StatupItem.SetData(new[] { Color.White });

            cancerousCellTexture = Content.Load<Texture2D>("BadGuys//CancerousCell//CCspritesheet");

            LevelWalls = Content.Load<Texture2D>("Assets//Wall");
            FloorTexture = Content.Load<Texture2D>("Assets//Floor");

            Door = Content.Load<Texture2D>("Assets//Door");

            PlayerAttackTexture = new Texture2D(GraphicsDevice, 1, 1);
            PlayerAttackTexture.SetData(new[] { Color.White });

            loadingScreenTexture = Content.Load<Texture2D>("LoadingScreen//LoadingScreen");

            TearsTexture = Content.Load<Texture2D>("Assets//Tear");

            // Fleshy pink copy of the tear sprite for the brain boss. Each pixel's
            // shading is remapped onto the brain sprite's own range of pinks,
            // from its shadow tone up to its highlight.
            Color[] tearPixels = new Color[TearsTexture.Width * TearsTexture.Height];
            TearsTexture.GetData(tearPixels);
            int maxBrightness = 1;
            foreach (Color c in tearPixels)
                if (c.A > 0)
                    maxBrightness = System.Math.Max(maxBrightness, System.Math.Max(c.R, System.Math.Max(c.G, c.B)));
            Color fleshShadow = new Color(206, 126, 126);
            Color fleshHighlight = new Color(255, 209, 209);
            for (int i = 0; i < tearPixels.Length; i++)
            {
                Color c = tearPixels[i];
                if (c.A == 0) continue;
                float t = System.Math.Max(c.R, System.Math.Max(c.G, c.B)) / (float)maxBrightness;
                Color pink = Color.Lerp(fleshShadow, fleshHighlight, t) * (c.A / 255f); // textures are premultiplied
                pink.A = c.A;
                tearPixels[i] = pink;
            }
            PinkTearsTexture = new Texture2D(GraphicsDevice, TearsTexture.Width, TearsTexture.Height);
            PinkTearsTexture.SetData(tearPixels);

            ChemoSpriteSheet = Content.Load<Texture2D>("Chemo/sprites/Chemospritesheet");
            HealthBarTexture = new Texture2D(GraphicsDevice, 1, 1);
            HealthBarTexture.SetData(new[] { Color.White });

            EnemyHealthBarTexture = new Texture2D(GraphicsDevice, 1, 1);
            EnemyHealthBarTexture.SetData(new[] { Color.White });

            SpittersTexture = Content.Load<Texture2D>("BadGuys//Spitter//Spitterspritesheet");

            chunkofflesh = new Texture2D(GraphicsDevice, 1, 1);
            chunkofflesh.SetData(new[] { Color.White });

            tumorBossTexture = Content.Load<Texture2D>("Boss/brain_sheet");

            StartScreenText = Content.Load<SpriteFont>("Text//StartScreenText");

            spriteBatch = new SpriteBatch(GraphicsDevice);

            gameScreen = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            KeyboardState keyboardState = Keyboard.GetState();

            int levelBefore = Level;

            LoadingScreen.LoadingScreenUpdate(this, gameTime);

            //Debug switching between levels using NumPad keys
            if (keyboardState.IsKeyDown(Keys.NumPad1))
            {
                Level = 1;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad2))
            {
                Level = 2;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad3))
            {
                Level = 3;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad4))
            {
                Level = 4;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad0))
            {
                Level = 0;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad5))
            {
                Level = 5;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad6))
            {
                Level = 6;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad7))
            {
                Level = 7;
            }
            else if (keyboardState.IsKeyDown(Keys.NumPad8))
            {
                Level = 8;
            }

            if (levelBefore == 0 && Level != 0)
            {
                PlaySongFromStart();
            }

            // Press R to restart (only once per press, and not on the start screen)
            if (Level != 0 && keyboardState.IsKeyDown(Keys.R) && previousKeyboardState.IsKeyUp(Keys.R))
            {
                Restart();
            }
            previousKeyboardState = keyboardState;

            // Call the appropriate level update method based on the current level
            switch (Level)
            {
                case 1:
                    Level1.Level1Update(this, gameTime, player, cancerousCell);
                    break;
                case 2:
                    Level2.Level2Update(this, gameTime, player, cancerousCell2, cancerousCell3);
                    break;
                case 3:
                    Level3.Level3Update(this, gameTime, player, cancerousCell4, cancerousCell5, cancerousCell6);
                    break;
                case 4:
                    Level4.Level4Update(this, gameTime, player, cancerousCell, spitter, tears);
                    break;
                case 5:
                    Level5.Level5Update(this, gameTime, player, cancerousCell, damage);
                    break;
                case 6:
                    Level6.Level6Update(this, gameTime, player, cancerousCell, spitter3, damage, spitter2, tears);
                    break;
                case 7:
                    Level7.Level7Update(this, gameTime, player, cancerousCell, statup);
                    break;
                case 8:
                    Level8.Level8Update(this, gameTime, player, cancerousCell, damage, tumor);
                    break;
            }

            if (Level != 8)
            {
                tumor.StopMinigun();
            }


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // This little thingy draws the whole game on 1800x1080
            GraphicsDevice.SetRenderTarget(gameScreen);
            GraphicsDevice.Clear(Color.DarkRed);

            


            // Call the appropriate level draw method based on the current level
            switch (Level)
            {
                case 0:
                    LoadingScreen.LoadingScreenDrawn(this, spriteBatch, loadingScreenTexture);
                    break;
                case 1:
                    Level1.Level1Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, cancerousCellTexture, PlayerAttackTexture, Door);
                    break;
                case 2:
                    Level2.Level2Drawn(this, spriteBatch, playerTexture, PlayerAttackTexture, LevelWalls, player, cancerousCell2, cancerousCell3, Door,
                        cancerousCellTexture, PlayerHitboxTexture);
                    break;
                case 3:
                    Level3.Level3Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell4, cancerousCell5, cancerousCell6, cancerousCellTexture, PlayerAttackTexture,
                        Door);
                    break;
                case 4:
                    Level4.Level4Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, PlayerAttackTexture, tears, spitter, Door);
                        break;
                case 5:
                    Level5.Level5Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, cancerousCellTexture, PlayerAttackTexture, damage, Door);
                    break;
                case 6:
                    Level6.Level6Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, cancerousCellTexture, PlayerAttackTexture, damage, Door, 
                        spitter2, spitter3, tears);
                    break;
                case 7:
                    Level7.Level7Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, cancerousCellTexture, PlayerAttackTexture, damage, Door,
                        statup,  StatupItem);
                    break;
                case 8:
                    Level8.Level8Drawn(this, spriteBatch, playerTexture, LevelWalls, player, cancerousCell, cancerousCellTexture, PlayerAttackTexture, damage, Door, 
                        tumorBossTexture, tumor);
                    break;
            }
            

            // And this little thingy streches the game screen so it doesn't look ugly yk
            GraphicsDevice.SetRenderTarget(null);
            GraphicsDevice.Clear(Color.DarkRed); //change this to what color u want idm
            screenArea = FitToWindow();
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(gameScreen, screenArea, Color.White);
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
