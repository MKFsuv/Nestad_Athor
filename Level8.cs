using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Nestad_Athor.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nestad_Athor
{
    public class Level8
    {

        TumorBoss tumor = new TumorBoss();

        public static void Level8Update(Game1 game, 
            GameTime gameTime, 
            Player player, 
            CancerousCell cancerousCell, 
            Damage_up_items damage, 
            TumorBoss tumor,
            SoundEffect minigun,
            SoundEffect minigunEnd)
        {

            Rectangle Level2Wall1 = new Rectangle(0, 0, 1800, 20);
            Rectangle Level2Wall2 = new Rectangle(0, 0, 20, 1080);
            Rectangle Level2Wall3 = new Rectangle(1780, 0, 20, 1080);
            Rectangle Level2Wall4 = new Rectangle(0, 1060, 1800, 20);

            Rectangle Door = new Rectangle(0, 270, 21, 540);
            
            Rectangle PlayerHitbox = new Rectangle((int)player.x, (int)player.y, 50, 50);

            tumor.TumorBossLogic(gameTime, player, minigun, minigunEnd);


            player.PlayerMovement(gameTime, player, cancerousCell);

            // Door stays locked until the boss is dead
            bool roomCleared = !tumor.Alive;

            if (roomCleared && PlayerHitbox.Intersects(Door))
            {
                game.Level = 7;
                player.x = 1700;
            }
            

        }



        public static void Level8Drawn(Game1 game, 
            SpriteBatch spriteBatch, 
            Texture2D playerTexture, 
            Texture2D LevelWalls, 
            Player player, 
            CancerousCell cancerousCell,
            Texture2D chunkofflesh, 
            Texture2D PlayerAttackTexture, 
            Damage_up_items damage, 
            Texture2D Door, 
            Texture2D tumorBossTexture, 
            TumorBoss tumor)

        {


            spriteBatch.Begin();

            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 1080), Color.White);
            float rot = MathHelper.PiOver2;

            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 1080), Color.White);
            spriteBatch.Draw(LevelWalls, new Rectangle(0, 0, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(0, 1060, 1800, 20), Color.DarkRed);
            spriteBatch.Draw(LevelWalls, new Rectangle(20, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);
            spriteBatch.Draw(LevelWalls, new Rectangle(1800, 0, 1080, 20), null, Color.DarkRed, rot, Vector2.Zero, SpriteEffects.None, 0f);

            //Door
            // Locked doors are darker until every enemy in the room is dead
            Color doorColor = (!tumor.Alive) ? Color.MediumVioletRed : Color.Lerp(Color.MediumVioletRed, Color.Black, 0.6f);

            spriteBatch.Draw(Door, new Rectangle(0, 270, 21, 540), doorColor);

            spriteBatch.End();

            tumor.TumorBossDraw(game, spriteBatch, tumorBossTexture);


            player.PlayerDrawn(game, 
                spriteBatch, 
                playerTexture, 
                game.chemoDead, 
                game.HealthBarTexture, 
                PlayerAttackTexture, 
                player);

        }


    }
}
