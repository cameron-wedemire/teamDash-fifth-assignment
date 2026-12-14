using System;
using System.Numerics;


namespace MohawkGame2D;

public class Ramp
{
    // Stores the starting position of the ramp
    public float X;
    public float Y;

    // Stores the width and height of the ramp
    public float Width;
    public float Height;

    // Constructor for creating a ramp
    public Ramp(float x, float y, int columns, int rows)
    {
        // Set the ramp position
        X = x;
        Y = y;

        // Calculate the ramp size using 30x30 units
        Width = columns * 30;
        Height = rows * 30;
    }

    // Calculate the surface height at a given X position
    public float Surface(float x)
    {
        // Calculate how far the player is along the ramp
        float progress = Math.Clamp(
            (x - X) / Width,
            0f,
            1f
        );

        // Return the Y position of the ramp surface
        return Y + progress * Height;
    }

    // Draw the ramp on the screen
    public void Render(float scroll)
    {
        // Temporary ramp colour.
        Draw.FillColor = Color.Gray;

        // Draw the ramp using thin rectangles
        for (int i = 0; i < Width; i++)
        {
            // Calculate the screen position
            float screenX = X + i - scroll;

            // Only draw visible sections
            if (screenX >= -1 && screenX <= 800)
            {
                // Calculate the top of the ramp
                float top = Surface(X + i);

                // Calculate the height of this section
                float height = Y + Height - top;

                // Draw one vertical section
                //Draw.Rectangle(
                //    screenX,
                //    top,
                //    1,
                //    height
                //);
                Graphics.DrawSubset(
                assetLoading.spriteSheet,
                new Vector2(screenX, top),
                assetLoading.transparentRamp,
                assetLoading.spriteSize
                );
            }
        }
    }
}