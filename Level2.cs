using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nestad_Athor
{
    public class Level2
    {



        public static void Level2Update(Game1 game, 
            GameTime gameTime, 
            Player player, 
            CancerousCell cancerousCell, 
            CancerousCell cancerousCell2)

        {
            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(0, 270, 21, 540);
            Rectangle Door2 = new Rectangle(550, 0, 900, 21);

            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);

            // Doors stay locked until every enemy in the room is dead
            bool roomCleared = !cancerousCell.Alive && !cancerousCell2.Alive;

            if (roomCleared && PlayerHitbox.Intersects(Door))
            {
                game.Level = 1;

                player.x = 1600;
            }
            else if (roomCleared && PlayerHitbox.Intersects(Door2))
            {
                game.Level = 3;
                player.y = 1000;
            }



            CancerousCell.CancerousCellMovement(gameTime, player, cancerousCell);
            CancerousCell.CancerousCellMovement(gameTime, player, cancerousCell2);
            player.PlayerMovement(gameTime, player, cancerousCell);
        }

        public static void Level2Drawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerTexture, 
            Texture2D playerAttackTexture, 
            Texture2D LevelWalls, 
            Player player, 
            CancerousCell cancerousCell2, CancerousCell cancerousCell3, Texture2D Door,
            Texture2D cancerousCellTexture, 
            Texture2D playerHitboxTexture)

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
            // (side doors are the door picture turned on its side, like the walls)
            if (!cancerousCell2.Alive && !cancerousCell3.Alive)
            {
                spriteBatch.Draw(Door, new Rectangle(21, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
                spriteBatch.Draw(Door, new Rectangle(550, 0, 900, 21), Color.White);
            }

            spriteBatch.End();

            CancerousCell.CancerousCellDrawn(game, spriteBatch, cancerousCellTexture, cancerousCell2);
            CancerousCell.CancerousCellDrawn(game, spriteBatch, cancerousCellTexture, cancerousCell3);


            player.PlayerDrawn(game, 
                spriteBatch, 
                playerTexture, 
                game.chemoDead,
                game.swordSlash,
                game.HealthBarTexture, 
                playerAttackTexture, 
                player);

        }
    }
}
