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
        public Vector2 spriteTestPos = new Vector2(20, 20);
        int nextLevelX = 1000; //change later, will be set each level to the next location and will be originPoint+this

        //class creation calls
        player character = new player();

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("GeoMash");
            Window.SetSize(800, 400);
            //800, 400

        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            assetLoading.Setup();
            Draw();

        }
        public void Draw()
        {
            Graphics.Rotation = 0;
            Graphics.DrawSubset(
               assetLoading.spriteSheet,
               spriteTestPos,
               assetLoading.player,
               assetLoading.spriteSize,
               assetLoading.spriteRotation
               );

            Graphics.Rotation = 0;
            Graphics.DrawSubset(
               assetLoading.spriteSheet,
               new Vector2(500, 100),
               assetLoading.block1,
               assetLoading.spriteSize,
               assetLoading.spriteRotation
               );


        }
    }

}
