using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nestad_Athor.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nestad_Athor
{
    public class VictoryRoom
    {

        public static void VictoryRoomUpdate(Game1 game,
            GameTime gameTime,
            Player player,
            CancerousCell cancerousCell)

        {

            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(0, 270, 21, 540);
            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);

            


            player.PlayerMovement(gameTime, player, cancerousCell);

            // Doors stay locked until every enemy in the room is dead
          

            if (PlayerHitbox.Intersects(Door))
            {
                game.Level = 8;
                player.x = 1700;
            }

        }



        public static void VictoryRoomDrawn(Game1 game,
            SpriteBatch spriteBatch,
            Texture2D playerTexture,
            Texture2D LevelWalls,
            Player player,
            CancerousCell cancerousCell,
            Texture2D PlayerAttackTexture,
            Texture2D Door)

        {


            spriteBatch.Begin();

            float rot = MathHelper.PiOver2;

            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 1080), Color.White); //Floor

            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(0, 1060, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(20, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);
            spriteBatch.Draw(LevelWalls, new Rectangle(1800, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);

            //Door
            // Locked doors are darker until every enemy in the room is dead


            spriteBatch.End();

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
