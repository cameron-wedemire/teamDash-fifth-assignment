//this was camerons playerclass but josh couldnt find how to open it so he remade it, doesnt need to be in code but i want it known that i did do something it was just left due to communication error


//// Include the namespaces (code libraries) you need below.
//using System;
//using System.Numerics;

//// The namespace your code is in.
//namespace MohawkGame2D;

//public class player
//{
//    //variables
//    public Vector2 playerCenterXY;
//    //the player speed x will only be non 0 when on ramps, speed y will be changed far more often then x as it is the only axis the player can control
//    public Vector2 playerSpeedXY;
//    bool playerOnGround;
//    bool playerOnRamp;
//    public bool playerDeath;

//    public void Setup()
//    {
//        //the X value of the playerCenterXY will never change
//        this.playerCenterXY = new Vector2(200,300); //this is where it WILL spawn
//        this.playerSpeedXY = new Vector2(0, 0);
//        this.playerOnGround = false;
//        this.playerOnRamp = false;
//        this.playerDeath = false;
//    }

//    public void Update()
//    {
//        //allows the player to jump ONLY WHEN playerOnGround==true
//        if (playerOnGround == true)
//        {
//            //checks if player is trying to jump
//            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true)
//            {
//                //change player speed to -5 which acts like player jumping
//                this.playerSpeedXY.Y = -5;
//            }
//            else
//            {
//                //if player isnt trying to jump it will set the players speed to 0 so it isnt at terminal speed when it falls off the platform
//                this.playerSpeedXY.Y = 0;
//            }
//        }
//        else if (this.playerOnRamp == true)
//        {
//            this.playerSpeedXY.Y = 0;
//        }
//        //if player not on ground and not at terminal velocity apply gravity to the players speed
//        else if (this.playerSpeedXY.Y < 7)
//        {
//            this.playerSpeedXY.Y += 0.2f;
//        }

//        //change player y based on its speed variable, the X will change the origin points position in the main group
//        this.playerCenterXY.Y += this.playerSpeedXY.Y;




//        //draw the player (temp till i get the sprite), will later be changed to make an exploding spyral when the player dies and needs to stop origin movement
//        if (this.playerDeath == false)
//        {
//            Draw.FillColor = Color.Cyan;

//        }
//        else
//        {
//            Draw.FillColor = Color.Red;
//        }

//        Draw.Circle(this.playerCenterXY, 15);

//        //temp player hit circles for visualization... top right=wallHitCheck, bottom right=floor hit check, bottom left floor hit check + ramp hit check
//        Draw.FillColor = Color.Red;
//        //top right
//        Draw.Circle(this.playerCenterXY + new Vector2(10, -3), 5);
//        //bottom right
//        Draw.Circle(this.playerCenterXY + new Vector2(10, 10), 5);
//        //bottom left
//        Draw.Circle(this.playerCenterXY + new Vector2(-10, 10), 5);
//    }

//    //later will be called from the main loop from a loop that calls EVERY ground tile that activly is within 100 pixels from the player left/right
//    public void playerGround(Vector2 tileCenterXY, Vector2 tileWidthAndHeight)
//    {
//        //detect if hitting wall (since player will only go 1 direction left/right will only check player top right). will need number change once player sprite done
//        if ((this.playerCenterXY.X + 10 > tileCenterXY.X) && (this.playerCenterXY.X + 10 < (tileCenterXY.X + tileWidthAndHeight.X)))
//        {
//            if ((this.playerCenterXY.Y -3 > tileCenterXY.Y) && (this.playerCenterXY.Y -3 < (tileCenterXY.Y + tileWidthAndHeight.Y)))
//            {
//                this.playerDeath = true;
//            }
//        }

//        //detect if standing on ground (either bottom left or bottom right of player is on the top of the tile)
//        if (((this.playerCenterXY.X - 10 > tileCenterXY.X) && (this.playerCenterXY.X - 10 < (tileCenterXY.X + tileWidthAndHeight.X))) || (this.playerCenterXY.X + 10 > tileCenterXY.X) && (this.playerCenterXY.X + 10 < (tileCenterXY.X + tileWidthAndHeight.X)))
//        {
//            if ((this.playerCenterXY.Y + 10 > tileCenterXY.Y) && (this.playerCenterXY.Y + 10 < (tileCenterXY.Y + 15)))
//            {
//                //set bottom of player to top of tile
//                this.playerCenterXY.Y = tileCenterXY.Y - 10;
//                //tells the player it is on the ground thus able to jump
//                this.playerOnGround = true;
//            }
//            else
//            {
//                this.playerOnGround = false;
//            }
//        }
//    }

//    public void playerRamp(Vector2 tileCenterXY, Vector2 tileWidthAndHeight)
//    {
//        //checks if the player is on the X value of the ramp
//        if ((this.playerCenterXY.X - 10 > tileCenterXY.X) && (this.playerCenterXY.X - 10 < (tileCenterXY.X + tileWidthAndHeight.X)))
//        {
//            //(player and tile centerXY difference + 10) < (player and tile difference in height + tile height) && not below the ramp
//            if (((tileCenterXY.Y - this.playerCenterXY.Y) +10 < ((tileCenterXY.X - this.playerCenterXY.X)  + tileWidthAndHeight.Y)) && (this.playerCenterXY.Y < (tileCenterXY.Y + tileWidthAndHeight.Y)))
//            {
//                //set bottom of player to top of ramp at current hypotonuse Y value
//                this.playerCenterXY.Y = tileCenterXY.Y - ((tileCenterXY.X - this.playerCenterXY.X) + tileWidthAndHeight.Y) + 3;
//                //tell player playerOnRamp = true to stop jump code and in main code speed up the origins X movement speed.. FIX LATER TO TURN FALSE AFTER ALL RAMPS ARE CHECKED WITHOUT PLAYER BEING MOVED
//                this.playerOnRamp = true;
//            }
//        }
//    }
//}