using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nestad_Athor
{
    public class Level3
    {


        public static void Level3Update(Game1 game, 
            GameTime gameTime, 
            Player player, 
            CancerousCell cancerousCell4, 
            CancerousCell cancerousCell5, 
            CancerousCell cancerousCell6)

        {

            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(1779, 270, 21, 540);
            Rectangle Door2 = new Rectangle(550, 1059, 900, 21);

            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);

            CancerousCell.CancerousCellMovement(gameTime, player, cancerousCell4);
            CancerousCell.CancerousCellMovement(gameTime, player, cancerousCell5);
            CancerousCell.CancerousCellMovement(gameTime, player, cancerousCell6);

            player.PlayerMovement(gameTime, player, cancerousCell4);

            // Doors stay locked until every enemy in the room is dead
            bool roomCleared = !cancerousCell4.Alive && !cancerousCell5.Alive && !cancerousCell6.Alive;

            if (roomCleared && PlayerHitbox.Intersects(Door))
            {
                game.Level = 4;
                player.x = 80;
            }
            else if (roomCleared && PlayerHitbox.Intersects(Door2))
            {
                game.Level = 2;
                player.y = 100;
            }

        }


        public static void Level3Drawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerTexture, 
            Texture2D LevelWalls, 
            Player player, 
            CancerousCell cancerousCell4, 
            CancerousCell cancerousCell5, 
            CancerousCell cancerousCell6,
            Texture2D cancerousCellTexture, 
            Texture2D PlayerAttackTexture, 
            Texture2D Door)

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
            if (!cancerousCell4.Alive && !cancerousCell5.Alive && !cancerousCell6.Alive)
            {
                spriteBatch.Draw(Door, new Rectangle(550, 1059, 900, 21), Color.White);
                spriteBatch.Draw(Door, new Rectangle(1800, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.None, 0f);
            }

            spriteBatch.End();

            
            CancerousCell.CancerousCellDrawn(game, spriteBatch, cancerousCellTexture, cancerousCell4);
            CancerousCell.CancerousCellDrawn(game, spriteBatch, cancerousCellTexture, cancerousCell5);
            CancerousCell.CancerousCellDrawn(game, spriteBatch, cancerousCellTexture, cancerousCell6);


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
