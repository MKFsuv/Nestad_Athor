using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nestad_Athor
{
    public class LoadingScreen
    {
        public static void LoadingScreenUpdate(Game1 game, GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.Enter))
            {
                game.Level = 1;
            }

        }
        public static void LoadingScreenDrawn(Game1 game, SpriteBatch spriteBatch, Texture2D loadingScreenTexture)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(loadingScreenTexture, new Rectangle(0, 0, 1800, 1080), Color.OrangeRed);
            DrawBanner(spriteBatch, game.HealthBarTexture, 200);

            spriteBatch.End();
        }

        // "PRESS ENTER TO START" as block letters
        static readonly string[] Banner =
        {
            "██████╗ ██████╗ ███████╗███████╗███████╗    ███████╗███╗   ██╗████████╗███████╗██████╗     ████████╗ ██████╗     ███████╗████████╗ █████╗ ██████╗ ████████╗",
            "██╔══██╗██╔══██╗██╔════╝██╔════╝██╔════╝    ██╔════╝████╗  ██║╚══██╔══╝██╔════╝██╔══██╗    ╚══██╔══╝██╔═══██╗    ██╔════╝╚══██╔══╝██╔══██╗██╔══██╗╚══██╔══╝",
            "██████╔╝██████╔╝█████╗  ███████╗███████╗    █████╗  ██╔██╗ ██║   ██║   █████╗  ██████╔╝       ██║   ██║   ██║    ███████╗   ██║   ███████║██████╔╝   ██║   ",
            "██╔═══╝ ██╔══██╗██╔══╝  ╚════██║╚════██║    ██╔══╝  ██║╚██╗██║   ██║   ██╔══╝  ██╔══██╗       ██║   ██║   ██║    ╚════██║   ██║   ██╔══██║██╔══██╗   ██║   ",
            "██║     ██║  ██║███████╗███████║███████║    ███████╗██║ ╚████║   ██║   ███████╗██║  ██║       ██║   ╚██████╔╝    ███████║   ██║   ██║  ██║██║  ██║   ██║   ",
            "╚═╝     ╚═╝  ╚═╝╚══════╝╚══════╝╚══════╝    ╚══════╝╚═╝  ╚═══╝   ╚═╝   ╚══════╝╚═╝  ╚═╝       ╚═╝    ╚═════╝     ╚══════╝   ╚═╝   ╚═╝  ╚═╝╚═╝  ╚═╝   ╚═╝",
        };

        // Draws the banner one character cell at a time with a 1x1 white texture,
        // centered across the screen. Blocks are solid, the box lines are a thin dark outline.
        static void DrawBanner(SpriteBatch spriteBatch, Texture2D pixel, int top)
        {
            int columns = Banner.Max(line => line.Length);
            int cellWidth = (1800 - 60) / columns;   // fit the screen width with a little margin
            int cellHeight = cellWidth * 2;          // text characters are about twice as tall as wide
            int left = (1800 - columns * cellWidth) / 2;
            int thickness = Math.Max(2, cellWidth / 4);

            Color blockColor = Color.White;
            Color lineColor = new Color(60, 15, 15);

            for (int row = 0; row < Banner.Length; row++)
            {
                for (int collum = 0; collum < Banner[row].Length; collum++)
                {
                    int x = left + collum * cellWidth;
                    int y = top + row * cellHeight;
                    int midX = x + (cellWidth - thickness) / 2;
                    int midY = y + (cellHeight - thickness) / 2;

                    // Pieces of a box-drawing character, from the middle of the cell outwards
                    Rectangle toLeft = new Rectangle(x, midY, midX - x + thickness, thickness);
                    Rectangle toRight = new Rectangle(midX, midY, x + cellWidth - midX, thickness);
                    Rectangle up = new Rectangle(midX, y, thickness, midY - y + thickness);
                    Rectangle down = new Rectangle(midX, midY, thickness, y + cellHeight - midY);

                    switch (Banner[row][collum])
                    {
                        case '█':
                            spriteBatch.Draw(pixel, new Rectangle(x, y, cellWidth, cellHeight), blockColor);
                            break;
                        case '═':
                            spriteBatch.Draw(pixel, toLeft, lineColor);
                            spriteBatch.Draw(pixel, toRight, lineColor);
                            break;
                        case '║':
                            spriteBatch.Draw(pixel, up, lineColor);
                            spriteBatch.Draw(pixel, down, lineColor);
                            break;
                        case '╔':
                            spriteBatch.Draw(pixel, toRight, lineColor);
                            spriteBatch.Draw(pixel, down, lineColor);
                            break;
                        case '╗':
                            spriteBatch.Draw(pixel, toLeft, lineColor);
                            spriteBatch.Draw(pixel, down, lineColor);
                            break;
                        case '╚':
                            spriteBatch.Draw(pixel, toRight, lineColor);
                            spriteBatch.Draw(pixel, up, lineColor);
                            break;
                        case '╝':
                            spriteBatch.Draw(pixel, toLeft, lineColor);
                            spriteBatch.Draw(pixel, up, lineColor);
                            break;
                    }
                }
            }
        }

    }
}
