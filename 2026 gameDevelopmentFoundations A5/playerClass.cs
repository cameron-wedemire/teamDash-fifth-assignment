// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D;

public class player
{
    //variables
    public Vector2 playerCenterXY;

    public void Setup()
    {
        this.playerCenterXY = new Vector2(200,300);
    }

    public void Update()
    {


        //draw the player
        Draw.FillColor = Color.OffWhite;
        Draw.Circle(this.playerCenterXY, 5);
    }
}