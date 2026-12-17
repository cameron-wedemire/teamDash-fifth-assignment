using System;
using System.Numerics;


namespace MohawkGame2D;

public class Obstacle
{
    // Stores the position of the obstacle
    public Vector2 Position { get; }

    // Stores the width and height of the obstacle
    public Vector2 Size { get; }

    // Size of each individual tile
    public const int TileSize = 30;

    // Create a new obstacle
    public Obstacle(float x, float y, int width, int height = 1)
    {
        Position = new Vector2(x, y);

        Size = new Vector2(
            width * TileSize,
            height * TileSize
        );
    }

    // Calculate the surface of the triangular obstacle
    public float Surface(float x)
    {
        float middle = Position.X + Size.X / 2;

        return Position.Y + Size.Y *
            Math.Abs(x - middle) / (Size.X / 2);
    }

    // Draw the obstacle
    public void Render(float scroll)
    {
        // Draw the large red triangular obstacle
        Draw.FillColor = Color.Red;

        for (int i = 0; i < Size.X; i++)
        {
            float x = Position.X + i;
            float top = Surface(x);
            float height = Position.Y + Size.Y - top;

            if (height > 0)
            {
                Draw.FillColor = Color.Red;
                Draw.Rectangle(
                    x - scroll,
                    top,
                    1,
                    height
                );
            }
        }

        // Add small spikes along the obstacle
        if (Size.X > TileSize)
        {
            for (int i = 0; i < Size.X; i += TileSize)
            {
                // Calculate the location of each spike
                float spikeX = Position.X + i;
                float spikeY = Surface(spikeX + 15);

                // Draw each triangular spike
                for (int j = 0; j < TileSize; j++)
                {
                    float height = 15 -
                        Math.Abs(j - 14.5f);

                    Draw.FillColor = Color.Red;
                    Draw.Rectangle(
                        spikeX + j - scroll,
                        spikeY - height,
                        1,
                        height
                    );
                }
            }
        }
    }

    // Check if the player touches the obstacle
    public bool Hits(float x, float y)
    {
        // Use a smaller hitbox for forgiving gameplay
        float half = 10;

        float left = Position.X;
        float right = Position.X + Size.X;
        float bottom = Position.Y + Size.Y;
        float middle = left + Size.X / 2;

        // Calculate horizontal overlap
        float a = Math.Max(x - half, left);
        float b = Math.Min(x + half, right);

        // Check if the player is outside the obstacle
        if (a >= b || y - half >= bottom)
        {
            return false;
        }

        // Check collision with the large triangle
        float nearest = Math.Clamp(middle, a, b);

        if (y + half > Surface(nearest))
        {
            return true;
        }

        // Check collision with the smaller spikes
        if (Size.X > TileSize)
        {
            for (int i = 0; i < Size.X; i += TileSize)
            {
                float spikeX = Position.X + i;
                float spikeY = Surface(spikeX + 15);

                float start = Math.Max(a, spikeX);
                float end = Math.Min(b, spikeX + 30);

                if (start >= end)
                {
                    continue;
                }

                float point = Math.Clamp(
                    spikeX + 15, start, end
                );

                float top = spikeY - 15 +
                    Math.Abs(point - spikeX - 15);

                if (y + half > top &&
                    y - half < spikeY)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
