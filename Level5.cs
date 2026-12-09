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
    public class Level5
    {

        Damage_up_items chunky = new Damage_up_items();

        public static void Level5Update(Game1 game, 
            GameTime gameTime, 
            Player player, 
            CancerousCell 
            cancerousCell, 
            Damage_up_items damage)

        {

            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(0, 270, 21, 540);
            Rectangle Door2 = new Rectangle(1779, 270, 21, 540);
            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);


            damage.ChunkofFleshLogic(player, damage);

            player.PlayerMovement(gameTime, player, cancerousCell);

            if (PlayerHitbox.Intersects(Door))
            {
                game.Level = 4;
                player.x = 1700;
            }
            else if (PlayerHitbox.Intersects(Door2))
            {
                game.Level = 6;
                player.x = 50;
            }

        }



        public static void Level5Drawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerTexture, 
            Texture2D LevelWalls, 
            Player player, 
            CancerousCell cancerousCell,
            Texture2D chunkofflesh, 
            Texture2D PlayerAttackTexture, 
            Damage_up_items damage, 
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
            // No enemies in this room, so the doors are always there
            spriteBatch.Draw(Door, new Rectangle(21, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
            spriteBatch.Draw(Door, new Rectangle(1800, 270, 540, 21), null, Color.White, rot, Vector2.Zero, SpriteEffects.None, 0f);

            spriteBatch.End();


            damage.ChunkofFleshDraw(game, spriteBatch, damage, chunkofflesh);

            player.PlayerDrawn(game, 
                spriteBatch, 
                playerTexture,
                game.swordSlash,
                game.chemoDead, 
                game.HealthBarTexture, 
                PlayerAttackTexture, 
                player);
            
        }


    }
}
