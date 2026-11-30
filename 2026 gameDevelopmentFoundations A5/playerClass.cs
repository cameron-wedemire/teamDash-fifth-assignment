// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D;

public class player
{
    //variables
    public Vector2 playerCenterXY;
    bool playerOnGround;
    public bool playerDeath;

    public void Setup()
    {
        //the X value of the playerCenterXY will never change
        this.playerCenterXY = new Vector2(200,300);
        this.playerOnGround = false;
        this.playerDeath = false;
    }

    public void Update()
    {
        //place code here to allow the player to jump ONLY WHEN playerOnGround==true


        //draw the player
        Draw.FillColor = Color.Cyan;
        Draw.Circle(this.playerCenterXY, 15);

        //temp player hit circles for visualization... top right=wallHitCheck, bottom right=floor hit check, bottom left floor hit check + ramp hit check
        Draw.FillColor = Color.Red;
        //top right
        Draw.Circle(this.playerCenterXY + new Vector2(10, -3), 5);
        //bottom right
        Draw.Circle(this.playerCenterXY + new Vector2(10, 10), 5);
        //bottom left
        Draw.Circle(this.playerCenterXY + new Vector2(-10, 10), 5);
    }

    //later will be called from the main loop from a loop that calls EVERY ground tile that activly is within 100 pixels from the player left/right
    public void playerGround(Vector2 tileCenterXY, Vector2 tileWidthAndHeight)
    {
        //detect if hitting wall (since player will only go 1 direction left/right will only check player top right). will need number change once player sprite done
        if ((this.playerCenterXY.X + 10 > tileCenterXY.X) && (this.playerCenterXY.X + 10 < (tileCenterXY.X + tileWidthAndHeight.X)))
        {
            if ((this.playerCenterXY.Y -3 > tileCenterXY.Y) && (this.playerCenterXY.Y -3 < (tileCenterXY.Y + tileWidthAndHeight.Y)))
            {
                Console.WriteLine("oi");
                Console.WriteLine("");
            }
        }

        //detect if standing on ground
        //will set playerOnGround = true
        //will set player Y value to the top of the object
    }

    public void playerObsticle()
    {

    }
}