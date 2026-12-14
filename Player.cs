using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Nestad_Athor
{
    public class Player
    {
        //Variables that are used for the player
        public float speed = 450;
        public float x = 900;
        public float y = 540;
        public float rotation;
        public Vector2 distance;
        public MouseState prevMouseState;
        public bool IsAttacking = false;
        public float attackTimer = 1f;
        public float attackCooldown = 5f;
        public float playerAttackCooldown = 1f;
        public float MaxHealth = 100f;
        public float Health = 100f;
        public Color livingStatus = Color.Gold;
        public float hitCooldown = 3f;
        public float HitCooldownDuration = 1f;
        public bool hasHitThisSwing = false;
        public bool IsRolling = false;
        public float rollTimer = 1f;
        public float rollCooldown = 0f;
        public float RollCooldownDuration = 2f;
        public float rollDuration = 2;
        public float rollDistance = 200f;
        public Vector2 StartRollPos;
        public Vector2 EndRollPos;
        public float LevelTransitionCooldown = 0f;
        public int Damage = 10;
        public bool hasPlayed = true;
        public bool hasPlayedslash = true;
        private SoundEffect soundEffect;
        private SoundEffectInstance soundEffectInstance;
        private float pitch = 0.75f;
        private float volume = 0.5f;



        // ---- Chemo sprite sheet animation ----
        // The sheet is a grid of 48x48 frames, 4 per row. Each animation is 3 frames in a row,
        // and these are the numbers of their first frames (counting left to right, top to bottom).
        public int FrameSize = 48;
        public int SheetColumns = 4;
        public int SpriteScale = 2;          

        // 8 directions, in this order: Right, DownRight, Down, DownLeft, Left, UpLeft, Up, UpRight.
        // Each array holds the first frame (counting from 0) of that direction's 3 frames.
        // Taken from the individual sprites in "Chemo individual sprites" (W/A/S/D names).
        static readonly int[] WalkFrames = { 21, 6, 45, 0, 12, 3, 57, 9 };
        static readonly int[] IdleFrames = { 72, 75, 81, 66, 63, 69, 84, 78 };
        // Roll: right, left, up and down have their own frames; the 4 diagonals share one set.
        static readonly int[] RollFrames = { 42, 24, 27, 24, 39, 24, 51, 24 };
        public int Death = 60;
        public int FramesPerAnimation = 3;
        // There are no attack sprites yet, so Chemo holds the idle pose for the
        // direction he is aiming in while the slash effect plays.

        int animStart = IdleFrames[2];
        float animFps = 5f;
        bool animateLoops = true;
        bool animPingPong = true;          
        float animTimer = 0f;
        int animStep = 0;
        int direction = 2;   // which of the 8 directions Chemo faces (2 = down)

        // Turns an angle (radians, screen y pointing down) into one of the 8 directions:
        // each direction covers 45 degrees centred on it.
        static int DirectionFromAngle(float angle)
        {
            int d = (int)Math.Round(angle / MathHelper.PiOver4);
            return ((d % 8) + 8) % 8;
        }

        
        public const float AttackDuration = 0.5f;
        const float SlashArc = MathHelper.Pi * 0.8f;    
        const float SlashInner = 40f;                  
        const float SlashOuter = 110f;
        const float SlashRadius = 78f;                 // where the slash is drawn


        float SlashProgress()
        {
            float t = MathHelper.Clamp(1f - attackTimer / AttackDuration, 0f, 1f);
            float sweep = MathHelper.Clamp(t / 0.6f, 0f, 1f);
            return 1f - (1f - sweep) * (1f - sweep) * (1f - sweep);
        }

        float SlashStartAngle => rotation - SlashArc / 2f;

        // True if the slash has swept over any part of the target this swing
        public bool AttackHits(Rectangle target)
        {
            if (!IsAttacking) return false;

            Vector2 center = new Vector2(x + 25, y + 25);
            float swept = SlashArc * SlashProgress();

            for (float a = 0f; a <= swept + 0.001f; a += 0.1f)
            {
                Vector2 dir = new Vector2((float)Math.Cos(SlashStartAngle + a), (float)Math.Sin(SlashStartAngle + a));
                for (float r = SlashInner; r <= SlashOuter; r += 14f)
                {
                    if (target.Contains(center + dir * r))
                        return true;
                }
            }
            return false;
        }

       
        void DrawSlash(SpriteBatch spriteBatch, Texture2D pixel)
        {
            Vector2 center = new Vector2(x + 25, y + 25);
            float head = SlashArc * SlashProgress();
            float trail = MathHelper.Pi * 0.55f;
            float tail = Math.Max(0f, head - trail);

            float t = 1f - attackTimer / AttackDuration;
            float fade = t < 0.6f ? 1f : MathHelper.Clamp(1f - (t - 0.6f) / 0.4f, 0f, 1f);

            const float step = 0.04f;
            for (float a = tail; a <= head; a += step)
            {
                float k = MathHelper.Clamp((a - (head - trail)) / trail, 0f, 1f);
                float angle = SlashStartAngle + a;
                Vector2 pos = center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * SlashRadius;

                float thickness = MathHelper.Lerp(3f, 38f, k);
                float length = SlashRadius * step + 2f;
                Color color = Color.Lerp(Color.OrangeRed, Color.White, k) * (fade * (0.25f + 0.75f * k));

                spriteBatch.Draw(pixel, pos, null, color, angle + MathHelper.PiOver2,
                    new Vector2(0.5f, 0.5f), new Vector2(length, thickness), SpriteEffects.None, 0f);
            }
        }

        
        public void PlayerDrawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerAttackTexture, 
            SoundEffect chemoDead, 
            SoundEffect swordSlash,
            Texture2D HealthBarTexture, 
            Texture2D playerTexture, 
            Player player)
        {
            
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

           
            int frame = player.CurrentFrame();
            Rectangle source = new Rectangle(
                (frame % SheetColumns) * FrameSize,
                (frame / SheetColumns) * FrameSize,
                FrameSize,
                FrameSize);
            int drawSize = FrameSize * SpriteScale;
            Rectangle destination = new Rectangle(
                (int)player.x + 25 - drawSize / 2,
                (int)player.y + 50 - 42 * SpriteScale,   
                drawSize,
                drawSize);
            spriteBatch.Draw(game.ChemoSpriteSheet, destination, source, Color.White, 0f, Vector2.Zero,
                SpriteEffects.None, 0f);   // every direction has its own frames, so no flipping

            if (player.Health <= 0 && hasPlayed == true) //play audio when dead
            {
                chemoDead.Play();
                hasPlayed = false;
            }

            if (player.IsAttacking && hasPlayedslash == true) //play audio when attacking
            {
                pitch = MathHelper.Clamp(pitch, -1.0f, 1.0f);
                swordSlash.Play();
                hasPlayedslash = false;
            }

            if (player.IsAttacking)
            {
                player.DrawSlash(spriteBatch, HealthBarTexture);
            }

            spriteBatch.Draw(HealthBarTexture, new Rectangle(0, 0, 440, 60), Color.Black);
            spriteBatch.Draw(HealthBarTexture, new Rectangle(20, 20, (int)(player.Health * 4), 20), Color.Red);

        
            float rollCharge = player.IsRolling ? 0f : 1f - MathHelper.Clamp(player.rollCooldown / player.RollCooldownDuration, 0f, 1f);
            spriteBatch.Draw(HealthBarTexture, new Rectangle(0, 60, 220, 16), Color.Black);
            spriteBatch.Draw(HealthBarTexture, new Rectangle(10, 64, (int)(200 * rollCharge), 8), Color.DeepSkyBlue);

           
            float attackCharge;
            if (player.IsAttacking)
                attackCharge = 0f;
            else if (player.playerAttackCooldown <= 0f)
                attackCharge = 1f;
            else
                attackCharge = MathHelper.Clamp(player.attackCooldown / player.playerAttackCooldown, 0f, 1f);
            spriteBatch.Draw(HealthBarTexture, new Rectangle(0, 76, 220, 16), Color.Black);
            spriteBatch.Draw(HealthBarTexture, new Rectangle(10, 80, (int)(200 * attackCharge), 8), Color.Gold);

            spriteBatch.End();
        }

        //Code that makes the player move
        public void PlayerMovement(GameTime gameTime, 
            Player player, 
            CancerousCell cancerousCell)

        {
            Rectangle cancerousCellHitbox = new Rectangle((int)cancerousCell.x, (int)cancerousCell.y, 50, 50);

            Rectangle playerHitbox = new Rectangle(
                (int)player.x,
                (int)player.y,
                50,
                50);

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState keyboard = Keyboard.GetState();

            float startX = player.x;
            float startY = player.y;

            //level cooldown (i did this to make it less buggier)
            if (LevelTransitionCooldown > 0f)
            {
                LevelTransitionCooldown -= deltaTime;
            }

            if (player.Health <= 0) //change color when dead
            {
                player.livingStatus = Color.Black;

            }



            if (player.hitCooldown > 0f)
                player.hitCooldown -= deltaTime;

            

            Rectangle topWall = new Rectangle(0, 0, 1800, 19);
            Rectangle leftWall = new Rectangle(0, 0, 19, 1080);
            Rectangle rightWall = new Rectangle(1780, 0, 20, 1080);
            Rectangle bottomWall = new Rectangle(0, 1060, 1800, 20);

            float oldX = player.x;

            //Death
            if (player.Health > 0)
            {
                if (!player.IsRolling)
                {
                    //Horizontal movement
                    if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left))
                    {
                        player.x -= player.speed * deltaTime;

                        if (player.x < 19)
                            player.x = 19;
                    }

                    if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right))
                    {
                        player.x += player.speed * deltaTime;

                        if (player.x + 50 > 1780)
                            player.x = 1730;
                    }

                    if (playerHitbox.Intersects(leftWall) ||
                        playerHitbox.Intersects(rightWall))
                    {
                        player.x = oldX;
                    }

                    // Vertical movement
                    // Snaps right up against the wall (like left/right) so the top and bottom doors can be reached
                    if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up))
                    {
                        player.y -= player.speed * deltaTime;

                        if (player.y < 19)
                            player.y = 19;
                    }

                    if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down))
                    {
                        player.y += player.speed * deltaTime;

                        if (player.y + 50 > 1060)
                            player.y = 1010;
                    }

                    playerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);
                }
            }

            MouseState mouse = Mouse.GetState();

            float dx = mouse.X - (player.x + 25);
            float dy = mouse.Y - (player.y + 25);

            player.rotation = (float)Math.Atan2(dy, dx);

            if (mouse.LeftButton == ButtonState.Pressed && 
               !player.IsAttacking && player.Health > 0 && 
               attackCooldown >= playerAttackCooldown)
            {

                player.IsAttacking = true;
                player.attackTimer = AttackDuration;
            }

            if (player.IsAttacking)
            {
                player.attackTimer -= deltaTime;

                if (player.attackTimer <= 0)
                {
                    player.IsAttacking = false;
                    attackCooldown = 0f;
                    hasPlayedslash = true;
                }
            }
            else
            {
                player.attackCooldown += deltaTime;
            }
           
            if (mouse.RightButton == ButtonState.Pressed &&
                player.prevMouseState.RightButton == ButtonState.Released &&
                !player.IsRolling &&
                player.rollCooldown <= 0f)
            {
                player.IsRolling = true;

                player.StartRollPos = new Vector2(player.x, player.y);

                player.EndRollPos = new Vector2(
                    player.x + player.rollDistance * (float)Math.Cos(player.rotation),
                    player.y + player.rollDistance * (float)Math.Sin(player.rotation));

                player.EndRollPos.X =
                    MathHelper.Clamp(player.EndRollPos.X, 19, 1730);

                player.EndRollPos.Y =
                    MathHelper.Clamp(player.EndRollPos.Y, 19, 1010);

                player.rollTimer = 0f;
            }

            // Rolling (yeah)
            if (player.IsRolling && player.Health > 0)
            {
                player.rollTimer += deltaTime * 8f;

                float nextX = MathHelper.Lerp(
                    player.StartRollPos.X,
                    player.EndRollPos.X,
                    player.rollTimer);

                float nextY = MathHelper.Lerp(
                    player.StartRollPos.Y,
                    player.EndRollPos.Y,
                    player.rollTimer);

                Rectangle nextHitbox = new Rectangle(
                    (int)nextX,
                    (int)nextY,
                    50,
                    50);

                if (!nextHitbox.Intersects(leftWall) &&
                    !nextHitbox.Intersects(rightWall) &&
                    !nextHitbox.Intersects(topWall) &&
                    !nextHitbox.Intersects(bottomWall))
                {
                    player.x = nextX;
                    player.y = nextY;
                }
                else
                {
                    player.StopRoll();
                    player.rollCooldown = player.RollCooldownDuration;
                }

                // Wall Clamp (so no noclip)
                player.x = MathHelper.Clamp(player.x, 19, 1730);
                player.y = MathHelper.Clamp(player.y, 19, 1010);

                if (player.rollTimer >= 1f)
                {
                    player.x = player.EndRollPos.X;
                    player.y = player.EndRollPos.Y;

                    player.IsRolling = false;
                    player.rollCooldown = player.RollCooldownDuration;
                }
            }

            if (player.rollCooldown > 0)
            {
                player.rollCooldown -= deltaTime;
            }

            Vector2 mousePosition = Mouse.GetState().Position.ToVector2();

            player.distance.X = mousePosition.X - (player.x + 25);
            player.distance.Y = mousePosition.Y - (player.y + 25);

            player.rotation = (float)Math.Atan2(
                player.distance.Y,
                player.distance.X
            );

            player.prevMouseState = mouse;

            bool moved = player.x != startX || player.y != startY;
            player.UpdateAnimation(deltaTime, moved);
        }

        // Picks which animation to play and moves it forward in time
        void UpdateAnimation(float deltaTime, bool moved)
        {
            // Face the mouse, in one of 8 directions
            direction = DirectionFromAngle(rotation);

            if (Health <= 0)
            {
                SetAnimation(Death, 8f, false, false);
            }
            else if (IsRolling)
            {
                // Roll frames follow the roll's direction and progress so they line up with the dash
                Vector2 rollDir = EndRollPos - StartRollPos;
                int rollDirection = rollDir == Vector2.Zero ? direction : DirectionFromAngle((float)Math.Atan2(rollDir.Y, rollDir.X));
                SetAnimation(RollFrames[rollDirection], 0f, false, false);
                animStep = Math.Min(FramesPerAnimation - 1, (int)(rollTimer * FramesPerAnimation));
                return;
            }
            else if (IsAttacking)
            {
                // No attack sprites yet: hold the idle pose facing the mouse
                SetAnimation(IdleFrames[direction], 9f, true, true);
            }
            else if (moved)
            {
                SetAnimation(WalkFrames[direction], 10f, true, true);
            }
            else
            {
                SetAnimation(IdleFrames[direction], 9f, true, true);
            }

            animTimer += deltaTime;
            float frameTime = 1f / animFps;
            int steps = animPingPong ? FramesPerAnimation * 2 - 2 : FramesPerAnimation;

            while (animTimer >= frameTime)
            {
                animTimer -= frameTime;

                if (animateLoops)
                    animStep = (animStep + 1) % steps;
                else
                    animStep = Math.Min(animStep + 1, FramesPerAnimation - 1);   
            }
        }

      
        void SetAnimation(int start, float fps, bool loops, bool pingPong)
        {
            if (animStart != start)
            {
                
                bool keepStep = loops && animateLoops;
                animStart = start;
                if (!keepStep)
                {
                    animStep = 0;
                    animTimer = 0f;
                }
            }

            animFps = fps;
            animateLoops = loops;
            animPingPong = pingPong;
        }

        // The sheet frame number to draw right now
        int CurrentFrame()
        {
            int step = animStep;
            if (animPingPong && step >= FramesPerAnimation)
                step = FramesPerAnimation * 2 - 2 - step;   // 3 -> 1 on the way back
            return animStart + step;
        }

        //function to stop rolling (ayden use this whenever u want the player not being able to roll)
        public void StopRoll()
        {
            IsRolling = false;
            rollTimer = 0f;

            StartRollPos = new Vector2(x, y);
            EndRollPos = new Vector2(x, y);
        }
    }
}
