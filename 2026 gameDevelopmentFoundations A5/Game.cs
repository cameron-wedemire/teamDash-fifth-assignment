using System;
using System.Numerics;


namespace MohawkGame2D;

public class Game
{
    // Create the player object
    private player runner = new player();

    // Create the level object
    private Level level = new Level();

    // Stores how far the world has scrolled
    private float scroll;

    // Checks if the player has completed the game
    private bool won;

    // Set up the game
    public void Setup()
    {
        Window.SetTitle("GeoMash");

        // Set the game window size
        Window.SetSize(800, 600);

        // Create level layouts
        level = Level.Build();

        // Set up the player
        runner.Setup();

        // Reset the scrolling position
        scroll = 0;

        // Reset the win state
        won = false;

        // 
        assetLoading.Setup();
    }

    // Update the game every frame
    public void Update()
    {
        // Clear the screen using a black background
        Window.ClearBackground(Color.White);


        // RESTART SYSTEM

        // Allow the player to restart after dying or winning
        if (runner.playerDeath || won)
        {
            // Press Space to restart
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                // Reset the player
                runner.Setup();

                // Reset the map position
                scroll = 0;

                // Reset the win state
                won = false;
            }
        }
        else
        {
            // Update movement and collision
            runner.Update(level, ref scroll);

            // Calculate the player's world position
            float playerWorldX = scroll + player.ScreenX;

            // Check if the player has reached the finish
            if (!runner.playerDeath &&
                playerWorldX >= level.FinishX)
            {
                won = true;
            }
        }


        // Draw all platforms, ramps and obstacles
        level.Render(scroll);

        // Draw the finish marker
        Draw.FillColor = Color.Green;

        Draw.Rectangle(
            level.FinishX - scroll,
            360,
            15,
            120
        );

        // Draw the player
        runner.Render();




        // DEATH INDICATOR
        if (runner.playerDeath)
        {
            // Display a red bar when the player dies
            Draw.FillColor = Color.Red;
            Draw.Rectangle(300, 100, 200, 30);
        }




        // WIN INDICATOR
        if (won)
        {
            // Display a green bar when the player wins
            Draw.FillColor = Color.Green;
            Draw.Rectangle(300, 100, 200, 30);
        }
    }

    // Temporary current level
    int currentLevel = 0;

    // Temporary origin position
    Vector2 origin = new Vector2(0, 0);
}