using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Nestad_Athor
{
    public class BouncingBall
    {
        public Vector2 Position;   
        public Vector2 Velocity;
        public int Size = 40;
        public float LifeLeft;
        public bool on = true;

        public Rectangle Hitbox => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);
    }

    public class TumorBoss
    {
        public float x = 760;
        public float y = 400;
        public int Size = 279;
        public int maxHealth = 300;
        public int health = 300;
        public bool hitThisSwing = false;
        public bool Alive = true;
        public int DamageTakenMultiplier = 2;     // each sword hit does player.Damage x this

        // Tear attack
        public float shootTimer = 0;
        public float ShootInterval = 0.025f;// seconds between tears (0 fired one every frame)      
        public float TearSpeed = 500;
        public float TearAttackDuration = 5f;  
        float tearAttackTimeLeft = 0f;

        // Ball attack
        public float BallSpeed = 450;
        public float BallLifetime = 8f;         
        public int BallCount = 8;

        // Smash attack: wind up, slam to where the player was, pause, glide back to the middle
        enum SmashPhase { None, Windup, Lunge, Land, Return }
        SmashPhase smashPhase = SmashPhase.None;
        float smashTimer = 0f;
        Vector2 smashFrom;
        Vector2 smashTarget;
        Vector2 home;                              // the middle spot the boss returns to
        Vector2 shakeOffset = Vector2.Zero;        // only changes where it's drawn, not the hitbox
        public float SmashWindupTime = 0.7f;
        public float SmashLungeTime = 0.35f;
        public float SmashLandTime = 0.5f;
        public float SmashReturnTime = 1.2f;
        public float SmashDamage = 20f;

        // Attack scheduling
        public float AttackDelay = 2f;
        float attackCooldown = 2f;
        Random random = new Random();

        public TumorBoss()
        {
            home = new Vector2(x, y);
        }

        public List<Tears> tearList = new List<Tears>();
        public List<BouncingBall> balls = new List<BouncingBall>();

        public Rectangle Hitbox => new Rectangle((int)x, (int)y, Size, Size);

        public AnimatedTexture animation;

        SoundEffectInstance minigunLoop;

        public void StopMinigun()
        {
            if (minigunLoop != null)
            {
                minigunLoop.Stop();
            }
        }

        void EndMinigun(Game1 game)
        {
            StopMinigun();
            game.PlayRandomPitch(game.minigunEnd);
        }

        public void TumorBossLogic(Game1 game, GameTime gameTime, Player player)
        {
            if (minigunLoop == null)
            {
                minigunLoop = game.minigun.CreateInstance();
                minigunLoop.IsLooped = true;
                minigunLoop.Volume = 0.05f;
            }

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Rectangle playerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);

            if (Alive)
            {
                // Player's attack: one hit per swing
                if (!player.IsAttacking)
                {
                    hitThisSwing = false;
                }
                else if (!hitThisSwing && player.AttackHits(Hitbox))
                {
                    health -= player.Damage * DamageTakenMultiplier;
                    hitThisSwing = true;
                }

                if (health <= 0)
                {
                    Alive = false;
                    balls.Clear();

                    if (tearAttackTimeLeft > 0f)
                    {
                        EndMinigun(game);
                    }
                    tearAttackTimeLeft = 0f;
                }
            }

            if (Alive)
            {
                animation?.Update(deltaTime);

                if (smashPhase != SmashPhase.None)
                {
                    UpdateSmash(deltaTime, player, playerHitbox);
                }
                // Tear shoots
                else if (tearAttackTimeLeft > 0f)
                {
                    tearAttackTimeLeft -= deltaTime;

                    shootTimer -= deltaTime;
                    if (shootTimer <= 0f)
                    {
                        shootTimer = ShootInterval;
                        FireTear(player);
                        //minigun.Play();
                    }

                    // SHwooooooooooooooooooooooooooooooooooot just ended: start the pause before the next attack
                    if (tearAttackTimeLeft <= 0f)
                    {
                        attackCooldown = AttackDelay;
                        EndMinigun(game);
                    }
                }
                else
                {
                    // Waiting for the next attack
                    attackCooldown -= deltaTime;

                    if (attackCooldown <= 0f)
                    {
                        int attack = random.Next(3);
                        if (attack == 0)
                        {
                            // Attack 1: tear shotss
                            tearAttackTimeLeft = TearAttackDuration;
                            shootTimer = 0f;
                            minigunLoop.Pitch = Game1.RandomPitch();
                            minigunLoop.Play();
                        }
                        else if (attack == 1)
                        {
                            // Attack 2: bouncing balls
                            SpawnBalls();
                            game.PlayRandomPitch(game.bloodSplat);
                            attackCooldown = AttackDelay;
                        }
                        else
                        {
                            // Attack 3: smash toward the player
                            StartSmash(player);
                        }
                    }
                }
            }

            // Tears keep flying even if the boss dies
            foreach (Tears tear in tearList)
            {
                tear.Update(deltaTime);

                Rectangle tearHitbox = new Rectangle((int)tear.x - 10, (int)tear.y - 4, 20, 8);
                // Tears pass through the player while rolling (i-frames)
                if (tear.on && tearHitbox.Intersects(playerHitbox) && !player.IsRolling)
                {
                    player.Health -= 5f;
                    tear.on = false;
                }
            }
            tearList.RemoveAll(t => !t.on);

            // Balls: move, bounce off the room walls, hurt the player
            foreach (BouncingBall ball in balls)
            {
                ball.Position += ball.Velocity * deltaTime;

                
                bool hitWall = false;

                if (ball.Position.X < 19)
                {
                    ball.Position.X = 19;
                    ball.Velocity.X = Math.Abs(ball.Velocity.X);
                    hitWall = true;
                }
                else if (ball.Position.X + ball.Size > 1780)
                {
                    ball.Position.X = 1780 - ball.Size;
                    ball.Velocity.X = -Math.Abs(ball.Velocity.X);
                    hitWall = true;
                }

                if (ball.Position.Y < 19)
                {
                    ball.Position.Y = 19;
                    ball.Velocity.Y = Math.Abs(ball.Velocity.Y);
                    hitWall = true;
                }
                else if (ball.Position.Y + ball.Size > 1060)
                {
                    ball.Position.Y = 1060 - ball.Size;
                    ball.Velocity.Y = -Math.Abs(ball.Velocity.Y);
                    hitWall = true;
                }

                if (hitWall)
                {
                    game.PlayRandomPitch(game.bloodSplat);
                }

                if (ball.Hitbox.Intersects(playerHitbox) && player.hitCooldown <= 0f && !player.IsRolling)
                {
                    player.Health -= 10;
                    player.hitCooldown = player.HitCooldownDuration;
                }

                ball.LifeLeft -= deltaTime;
                if (ball.LifeLeft <= 0f)
                {
                    ball.on = false;
                }
            }   
            balls.RemoveAll(b => !b.on);
        }

        void StartSmash(Player player)
        {
            smashPhase = SmashPhase.Windup;
            smashTimer = 0f;

            // Lock on to where the player is now, so they can dodge during the wind
            // up.
            // Keep the whole boss inside the room walls (x 19 to 1780, y 19 to 1060).
            float targetX = player.x + 25 - Size / 2f;
            float targetY = player.y + 25 - Size / 2f;
            smashTarget = new Vector2(
                MathHelper.Clamp(targetX, 19, 1780 - Size),
                MathHelper.Clamp(targetY, 19, 1060 - Size));
        }

        void UpdateSmash(float deltaTime, Player player, Rectangle playerHitbox)
        {
            smashTimer += deltaTime;
            shakeOffset = Vector2.Zero;

            switch (smashPhase)
            {
                case SmashPhase.Windup:
                    {
                        // shake the boss a bit while winding up, so the player knows it's coming
                        float p = smashTimer / SmashWindupTime;
                        float strength = 2f + 10f * p;
                        shakeOffset = new Vector2(
                            (float)(random.NextDouble() * 2 - 1) * strength,
                            (float)(random.NextDouble() * 2 - 1) * strength);

                        if (smashTimer >= SmashWindupTime)
                        {
                            smashPhase = SmashPhase.Lunge;
                            smashTimer = 0f;
                            smashFrom = new Vector2(x, y);
                        }
                        break;
                    }

                case SmashPhase.Lunge:
                    {
                        // Speeds up a it slams in the player (?) IDK what i am typeing leave me alone
                        float p = MathHelper.Clamp(smashTimer / SmashLungeTime, 0f, 1f);
                        Vector2 pos = Vector2.Lerp(smashFrom, smashTarget, p * p);
                        x = pos.X;
                        y = pos.Y;

                        HurtPlayerOnContact(player, playerHitbox);

                        if (p >= 1f)
                        {
                            smashPhase = SmashPhase.Land;
                            smashTimer = 0f;
                        }
                        break;
                    }

                case SmashPhase.Land:
                    {
                        // Short rumble on impact
                        float strength = 8f * (1f - smashTimer / SmashLandTime);
                        shakeOffset = new Vector2(
                            (float)(random.NextDouble() * 2 - 1) * strength,
                            (float)(random.NextDouble() * 2 - 1) * strength);

                        HurtPlayerOnContact(player, playerHitbox);

                        if (smashTimer >= SmashLandTime)
                        {
                            smashPhase = SmashPhase.Return;
                            smashTimer = 0f;
                            smashFrom = new Vector2(x, y);
                        }
                        break;
                    }

                case SmashPhase.Return:
                    {
                        // move smoothly back to the middle x
                        float p = MathHelper.Clamp(smashTimer / SmashReturnTime, 0f, 1f);
                        float eased = p * p * (3f - 2f * p);
                        Vector2 pos = Vector2.Lerp(smashFrom, home, eased);
                        x = pos.X;
                        y = pos.Y;

                        if (p >= 1f)
                        {
                            smashPhase = SmashPhase.None;
                            attackCooldown = AttackDelay;
                        }
                        break;
                    }
            }
        }

        void HurtPlayerOnContact(Player player, Rectangle playerHitbox)
        {
            // Dont change the size i put it like that for a reason
            Rectangle body = Hitbox;
            body.Inflate(-25, -25);

            if (body.Intersects(playerHitbox) && player.hitCooldown <= 0f && !player.IsRolling)
            {
                player.Health -= SmashDamage;
                player.hitCooldown = player.HitCooldownDuration;
            }
        }

        void FireTear(Player player)
        {
            Vector2 bossCenter = new Vector2(x + Size / 2f, y + Size / 2f);
            Vector2 playerCenter = new Vector2(player.x + 25, player.y + 25);
            Vector2 direction = playerCenter - bossCenter;

            if (direction != Vector2.Zero)
            {
                direction.Normalize();
                tearList.Add(new Tears(bossCenter.X, bossCenter.Y)
                {
                    vx = direction.X * TearSpeed,
                    vy = direction.Y * TearSpeed
                });
            }
        }

        void SpawnBalls()
        {
            for (int i = 0; i < BallCount; i++)
            {
                
                float angle = MathHelper.ToRadians(random.Next(20, 70) + 90 * random.Next(4));
                Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));

                balls.Add(new BouncingBall
                {
                    Position = new Vector2(x + Size / 2f - 20, y + Size / 2f - 20),
                    Velocity = direction * BallSpeed,
                    LifeLeft = BallLifetime
                });
            }
        }

        public void TumorBossDraw(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D tumorBossTexture)

        {
            if (animation == null)
            {
                animation = new AnimatedTexture(tumorBossTexture, 7, 5f);
                
                animation.Crop = new Rectangle(50, 39, 93, 79);
            }

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            Vector2 tearOrigin = new Vector2(game.TearsTexture.Width / 2f, game.TearsTexture.Height / 2f);
            Vector2 tearScale = new Vector2(20f / game.TearsTexture.Width, 8f / game.TearsTexture.Height);

            foreach (Tears tear in tearList)
            {
                float angle = (float)Math.Atan2(tear.vy, tear.vx);
                spriteBatch.Draw(game.PinkTearsTexture, new Vector2(tear.x, tear.y), null, Color.White, 
                    angle, tearOrigin, tearScale, SpriteEffects.None, 0f);
            }

            foreach (BouncingBall ball in balls)
            {
                spriteBatch.Draw(game.PinkTearsTexture, ball.Hitbox, Color.White);
            }

            if (Alive)
            {
                // Flash red while winding up a smash so the player knows it's coming
                Color bossColor = Color.White;
                if (smashPhase == SmashPhase.Windup)
                {
                    float pulse = (float)(Math.Sin(smashTimer * 30f) * 0.5 + 0.5);
                    bossColor = Color.Lerp(Color.White, Color.Red, 0.3f + 0.5f * pulse);
                }

                Rectangle drawRect = Hitbox;
                drawRect.Offset((int)shakeOffset.X, (int)shakeOffset.Y);
                animation.Draw(spriteBatch, drawRect, bossColor);

                float percent = MathHelper.Clamp((float)health / maxHealth, 0f, 1f);
                int barWidth = Size;

                spriteBatch.Draw(game.EnemyHealthBarTexture,
                    new Rectangle((int)x - 2, (int)y - 24, barWidth + 4, 16), Color.Black);
                spriteBatch.Draw(game.EnemyHealthBarTexture,
                    new Rectangle((int)x, (int)y - 22, (int)(barWidth * percent), 12), Color.Red);
            }

            spriteBatch.End();
        }
    }
}