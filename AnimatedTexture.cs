using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nestad_Athor
{
    // Plays a single-row sprite sheet, frames laid out left to right
    public class AnimatedTexture
    {
        public Texture2D Texture;
        public int FrameCount;
        public float FramesPerSecond;
        public Rectangle? Crop;

        float timer = 0f;
        int currentFrame = 0;

        public AnimatedTexture(Texture2D texture, int frameCount, float framesPerSecond)
        {
            Texture = texture;
            FrameCount = frameCount;
            FramesPerSecond = framesPerSecond;
        }

        public void Update(float deltaTime)
        {
            timer += deltaTime;
            float frameTime = 1f / FramesPerSecond;

            while (timer >= frameTime)
            {
                timer -= frameTime;
                currentFrame = (currentFrame + 1) % FrameCount;
            }
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle destination, Color color)
        {
            int frameWidth = Texture.Width / FrameCount;
            Rectangle source = new Rectangle(currentFrame * frameWidth, 0, frameWidth, Texture.Height);

            if (Crop.HasValue)
            {
                Rectangle c = Crop.Value;
                source = new Rectangle(source.X + c.X, source.Y + c.Y, c.Width, c.Height);
            }

            // Scale to fit inside the destination without stretching, centered
            float scale = MathHelper.Min((float)destination.Width / source.Width, (float)destination.Height / source.Height);
            int drawWidth = (int)(source.Width * scale);
            int drawHeight = (int)(source.Height * scale);
            Rectangle fitted = new Rectangle(
                destination.X + (destination.Width - drawWidth) / 2,
                destination.Y + (destination.Height - drawHeight) / 2,
                drawWidth,
                drawHeight);

            spriteBatch.Draw(Texture, fitted, source, color);
        }
    }
}
