using System;
using System.Numerics;

namespace MohawkGame2D;

public class Platform
{
    // Stores the platform position
    public Vector2 Position { get; }

    // Stores the total platform width and height
    public Vector2 Size { get; }

    // Each platform tile is 30x30 pixels
    public const int TileSize = 30;

    // Create a new platform
    public Platform(float x, float y, int width, int height)
    {
        Position = new Vector2(x, y);
        Size = new Vector2(width * TileSize, height * TileSize);
    }

    // Draw the platform
    public void Render(float scroll)
    {
        Draw.FillColor = Color.Gray;

        // Repeat the platform tiles horizontally
        for (int x = 0; x < Size.X; x += TileSize)
        {
            // Repeat the platform tiles vertically
            for (int y = 0; y < Size.Y; y += TileSize)
            {
                // Draw one 30x30 tile
                //Draw.Rectangle(
                //    Position.X + x - scroll,
                //    Position.Y + y,
                //    TileSize,
                //    TileSize
                //);
                Graphics.DrawSubset(
                assetLoading.spriteSheet,
                new Vector2(Position.X + x - scroll, Position.Y + y),
                assetLoading.platform,
                assetLoading.spriteSize
                );
            }
        }
    }
}