// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        //for each level to know where to put everything, this is hte bottom middle of each map
        public Vector2 originPoint = new Vector2(400, 0);
        int nextLevelX = 1000; //change later, will be set each level to the next location and will be originPoint+this
        public Vector2 originSpeedXY = new Vector2(5, 0); //temp numbers

        //class creation calls
        player character = new player();

        //variables
        //temp for creation
        Vector2 tempBlockXY = new Vector2(200, 350);
        Vector2 tempBlockWidthHeight = new Vector2(30, 30);
        

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("GeoMash");
            Window.SetSize(800, 400);

            character.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.Gray);

            //temp will be called from the main code later once other class lists are added
            tempBlockXY = Input.GetMousePosition();

            //character.playerGround(tempBlockXY, tempBlockWidthHeight);
            ////temp block draw for jump function creation
            //Draw.FillColor = Color.OffWhite;
            //Draw.LineColor = Color.Green;
            //Draw.Rectangle(tempBlockXY, tempBlockWidthHeight);
            
            character.playerRamp(tempBlockXY, tempBlockWidthHeight);
            Draw.FillColor = Color.OffWhite;
            Draw.LineColor = Color.Green;
            Draw.Line(tempBlockXY, tempBlockXY + new Vector2(tempBlockWidthHeight.X, tempBlockWidthHeight.Y));

            //call player update
            character.Update();
        }
    }

}
