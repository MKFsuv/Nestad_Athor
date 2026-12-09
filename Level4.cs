using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nestad_Athor
{
    public class Level4
    {



        public static void Level4Update(Game1 game, 
            GameTime gameTime, 
            Player player, 
            CancerousCell cancerousCell, 
            Spitters spitter, 
            Tears tears)

        {
            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(0, 270, 21, 540);
            Rectangle Door2 = new Rectangle(1779, 270, 21, 540);
            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);
            

            Spitters.SpittersMovement(game, gameTime, player, spitter, tears);

            player.PlayerMovement(gameTime, player, cancerousCell);



            // Doors stay locked until every enemy in the room is dead
            bool roomCleared = !spitter.Alive;

            if (roomCleared && PlayerHitbox.Intersects(Door))
            {
                game.Level = 3;
                player.x = 1700;
            }
            else if (roomCleared && PlayerHitbox.Intersects(Door2))
            {
                game.Level = 5;
                player.x = 100;
            }
        }

        public static void Level4Drawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerTexture, 
            Texture2D LevelWalls, 
            Player player, 
            CancerousCell cancerousCell, 
            Texture2D PlayerAttackTexture, Tears tears,
            Spitters spitter, Texture2D Door)

        {
            spriteBatch.Begin();

            spriteBatch.Draw(game.FloorTexture, new Rectangle(0, 0, 1800, 1080), Color.White);
            float rot = MathHelper.PiOver2;

            spriteBatch.Draw(game.FloorTexture, new Rectangle(0, 0, 1800, 1080), Color.White);
            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(0, 1060, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(20, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);
            spriteBatch.Draw(LevelWalls, new Rectangle(1800, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);
            //Door

            // The doors only appear once every enemy in the room is dead
            if (!spitter.Alive)
            {
                spriteBatch.Draw(Door, new Rectangle(21, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
                spriteBatch.Draw(Door, new Rectangle(1800, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.None, 0f);
            }


            spriteBatch.End();

            Spitters.SpittersDrawn(game, spriteBatch, game.SpittersTexture, spitter, tears, game.EnemyHealthBarTexture);

            player.PlayerDrawn(game, 
                spriteBatch, 
                playerTexture, 
                game.chemoDead, 
                game.swordSlash,
                game.HealthBarTexture, 
                PlayerAttackTexture, 
                player);
        }

    }
}
