using System;
using System.Numerics;
using System.Collections.Generic;

namespace MohawkGame2D;

public class player
{
    // Stores the player's position
    public Vector2 playerCenterXY;

    // Stores the player's movement speed
    public Vector2 playerSpeedXY;

    // Checks if the player is standing on a platform
    public bool playerOnGround;

    // Checks if the player is sliding down a ramp
    public bool playerOnRamp;

    // Checks if the player is dead
    public bool playerDeath;

    // The player's fixed horizontal screen position
    public const float ScreenX = 200;

    // Half of the player's 30x30 size
    public const float Half = 15;

    // Controls the strength of gravity
    public const float Gravity = 0.4f;

    // Controls the height of the player's jump
    public const float JumpSpeed = -11.5f;

    // Controls the normal movement speed
    public const float MoveSpeed = 4;

    // Controls the movement speed on ramps
    public const float RampSpeed = 6;

    // Set up the player
    public void Setup()
    {
        // Set the player's starting position
        playerCenterXY = new Vector2(ScreenX, 300);

        // Reset the player's speed
        playerSpeedXY = Vector2.Zero;

        // Reset the player's states
        playerOnGround = false;
        playerOnRamp = false;
        playerDeath = false;
    }

    // Update the player's movement and collision
    public void Update(Level level, ref float scroll)
    {
        // Stop movement if the player is dead
        if (playerDeath)
        {
            return;
        }

        // Remember the player's previous ramp state
        bool wasOnRamp = playerOnRamp;

        // Store the player's previous world position
        float oldX = scroll + ScreenX;
        float oldY = playerCenterXY.Y;
        float oldBottom = oldY + Half;

        // Allow the player to jump while on the ground
        if (playerOnGround &&
            !playerOnRamp &&
            Input.IsKeyboardKeyPressed(KeyboardKey.Space))
        {
            // Move the player upwards
            playerSpeedXY.Y = JumpSpeed;
        }
        else if (playerOnGround || playerOnRamp)
        {
            // Stop vertical movement on a surface
            playerSpeedXY.Y = 0;
        }

        // Apply gravity to the player
        playerSpeedXY.Y += Gravity;

        // Limit the player's falling speed
        if (playerSpeedXY.Y > 10)
        {
            playerSpeedXY.Y = 10;
        }

        // Increase movement speed while sliding
        if (wasOnRamp)
        {
            playerSpeedXY.X = RampSpeed;
        }
        else
        {
            playerSpeedXY.X = MoveSpeed;
        }

        // Move the world horizontally
        scroll += playerSpeedXY.X;

        // Calculate the player's new world position
        float x = scroll + ScreenX;
        float y = oldY + playerSpeedXY.Y;

        // Reset surface states before checking collisions
        playerOnGround = false;
        playerOnRamp = false;

        // Stores the surface the player will land on
        float surface = float.PositiveInfinity;



        // PLATFORM COLLISION
        foreach (Platform platform in level.Platforms)
        {
            // Calculate the platform boundaries
            float left = platform.Position.X;
            float top = platform.Position.Y;
            float right = left + platform.Size.X;
            float bottom = top + platform.Size.Y;

            // Skip platforms outside the player's X position
            if (x + Half <= left ||
                x - Half >= right)
            {
                continue;
            }

            // Check if the player is landing on a platform
            if (playerSpeedXY.Y >= 0 &&
                oldBottom <= top + 0.1f &&
                y + Half >= top)
            {
                // Select the highest landing surface
                surface = Math.Min(surface, top);
            }

            // Check if the player hits a wall or ceiling
            else if (y + Half > top + 0.1f &&
                     y - Half < bottom)
            {
                // Kill the player after an invalid collision
                playerDeath = true;
            }
        }



        // RAMP COLLISION
        foreach (Ramp ramp in level.Ramps)
        {
            // Check if the player is above the ramp
            if (x < ramp.X ||
                x >= ramp.X + ramp.Width)
            {
                continue;
            }

            // Calculate the ramp surface
            float rampTop = ramp.Surface(x);

            // Calculate the previous ramp surface
            float previousTop = ramp.Surface(oldX);

            // Check if the player was already sliding
            bool sliding = wasOnRamp &&
                           oldX >= ramp.X &&
                           oldX < ramp.X + ramp.Width;

            // Check if the player is landing on the ramp
            bool landing = playerSpeedXY.Y >= 0 &&
                           oldBottom <= previousTop + 0.1f &&
                           y + Half >= rampTop;

            // Attach the player to the ramp
            if (sliding || landing)
            {
                // Use the ramp if it is the highest surface
                if (rampTop <= surface)
                {
                    surface = rampTop;
                    playerOnRamp = true;
                }
            }
            else if (y + Half > rampTop + 0.1f &&
                     y - Half < ramp.Y + ramp.Height)
            {
                // Kill the player if they hit the ramp incorrectly
                playerDeath = true;
            }
        }





        // Check if a landing surface was found
        if (!float.IsPositiveInfinity(surface))
        {
            // Place the player on top of the surface
            y = surface - Half;

            // Stop vertical movement
            playerSpeedXY.Y = 0;

            // Allow jumping only when not sliding
            playerOnGround = !playerOnRamp;
        }

        // Update the player's vertical position
        playerCenterXY.Y = y;

        // Keep the player's horizontal screen position fixed
        playerCenterXY.X = ScreenX;




        // OBSTACLE COLLISION
        foreach (Obstacle obstacle in level.Obstacles)
        {
            // Check if the player touches a spike
            if (obstacle.Hits(x, y))
            {
                playerDeath = true;
            }
        }

        // Kill the player if they fall off the map
        if (playerCenterXY.Y > 650)
        {
            playerDeath = true;
        }
    }

    // Draw the player
    public void Render()
    {
        // Change the player colour depending on their state
        if (playerDeath)
        {
            Draw.FillColor = Color.Red;
        }
        else
        {
            Draw.FillColor = Color.Cyan;
        }

        // Draw the temporary player shape
        Draw.Circle(playerCenterXY, Half);
    }
}
