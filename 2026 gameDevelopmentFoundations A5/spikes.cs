using System;
using System.Numerics;
using System.Collections.Generic;

namespace MohawkGame2D;

public class Spike
{
    // Stores the spike position for each level
    private List<Vector2> locations = new List<Vector2>();

    // Stores the current spike position
    public Vector2 position;

    // Stores the total spike width and height
    public Vector2 size;

    // Each spike tile is 30x30 pixels
    private const int tileSize = 30;

    // Set up the spike
    public void Setup()
    {
        // Clear previous locations
        locations.Clear();

        // Temporary XY locations for each level
        // These will later come from Game.cs
        locations.Add(new Vector2(420, 450)); // Level 0
        locations.Add(new Vector2(600, 450)); // Level 1


        // Temporary size of 3 spikes next to each other
        size = new Vector2(90, 30);
    }

    // Update the spike using the current level and origin
    public void Update(int currentLevel, Vector2 origin)
    {
        // Check that the current level exists
        if (currentLevel < 0 ||
            currentLevel >= locations.Count)
        {
            return;
        }

        // Select the location for the current level
        position = locations[currentLevel] + origin;

        // Temporary red colour to indicate danger
        Draw.FillColor = Color.Red;

        // Repeat spikes horizontally
        for (int x = 0; x < size.X; x += tileSize)
        {
            // Create a triangular spike.
            for (int i = 0; i < tileSize; i++)
            {
                // Calculate the height of the triangle
                float height = tileSize -
                    Math.Abs(i - 14.5f) * 2;

                // Draw one section of the spike
                Draw.Rectangle(
                    position.X + x + i,
                    position.Y + tileSize - height,
                    1,
                    height
                );
            }
        }
    }
}
