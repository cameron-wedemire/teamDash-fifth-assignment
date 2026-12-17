using System;
using System.Numerics;
using System.Collections.Generic;

namespace MohawkGame2D;

public class Level
{
    // List containing all platforms
    public List<Platform> Platforms = new List<Platform>();

    // List containing all obstacles
    public List<Obstacle> Obstacles = new List<Obstacle>();

    // List containing all ramps
    public List<Ramp> Ramps = new List<Ramp>();

    // Stores the ending position of the game
    public float FinishX;

    // Draw all the level objects
    public void Render(float scroll)
    {


        // Draw every ramp
        foreach (Ramp ramp in Ramps)
        {
            ramp.Render(scroll);
        }

        // Draw every obstacle
        foreach (Obstacle obstacle in Obstacles)
        {
            obstacle.Render(scroll);
        }

        // Draw every platform
        foreach (Platform platform in Platforms)
        {
            platform.Render(scroll);
        }
    }

    // Create all levels
    public static Level Build()
    {
        // Create a new level
        Level level = new Level();



        // LEVEL 0 - TUTORIAL

        // Create the tutorial ground
        level.Platforms.Add(
            new Platform(0, 480, 60, 4)
        );

        // Create the first jumping block
        level.Platforms.Add(
            new Platform(550, 450, 1, 1)
        );

        // Create a taller jumping block
        level.Platforms.Add(
            new Platform(720, 420, 1, 2)
        );

        // Create two spikes
        level.Obstacles.Add(
            new Obstacle(460, 450, 2)
        );

        // Create a small platform
        level.Platforms.Add(
            new Platform(900, 400, 1, 1)
        );

        // Create a row of spikes
        level.Obstacles.Add(
            new Obstacle(840, 450, 4)
        );

        // Create a floating platform
        level.Platforms.Add(
            new Platform(990, 390, 3, 1)
        );

        // Create the platform before the slide
        level.Platforms.Add(
            new Platform(1080, 390, 2, 3)
        );

        // Create the tutorial slide
        level.Ramps.Add(
            new Ramp(1140, 390, 7, 3)
        );




        // LEVEL 1 - INTERMEDIATE

        // Create the ground for Level 1
        level.Platforms.Add(
            new Platform(1800, 480, 64, 4)
        );

        // Create a small jumping block
        level.Platforms.Add(
            new Platform(2010, 450, 1, 1)
        );

        // Create a floating platform
        level.Platforms.Add(
            new Platform(2150, 390, 3, 1)
        );

        // Place a spike on the floating platform
        level.Obstacles.Add(
            new Obstacle(2210, 360, 1)
        );

        // Create a taller platform
        level.Platforms.Add(
            new Platform(2310, 360, 3, 4)
        );

        //// Create spikes on the taller platform
        //level.Obstacles.Add(
        //    new Obstacle(2370, 330, 1)
        //);

        // Create a row of ground spikes
        level.Obstacles.Add(
            new Obstacle(2430, 450, 5)
        );

        // Create a platform above the spikes
        level.Platforms.Add(
            new Platform(2460, 390, 3, 1)
        );

        // Create the platform before the slide
        level.Platforms.Add(
            new Platform(2610, 360, 2, 4)
        );

        // Create the larger slide
        level.Ramps.Add(
            new Ramp(2670, 360, 6, 4)
        );

        // Create additional floating platforms
        level.Platforms.Add(
            new Platform(2910, 390, 2, 1)
        );

        level.Platforms.Add(
            new Platform(3060, 330, 2, 1)
        );

        // Create more ground spikes
        level.Obstacles.Add(
            new Obstacle(3000, 450, 3)
        );

        level.FinishX = 4500;

        return level;
    }
}