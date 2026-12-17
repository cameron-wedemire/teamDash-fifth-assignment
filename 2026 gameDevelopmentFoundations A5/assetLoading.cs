// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D;

public class assetLoading
{
    //variables
    //public static Texture2D spriteSheet2;
    public static Texture2D spriteSheet;
    public static Vector2 spriteSize = new Vector2(30F, 30F);
    public static Vector2 spriteRotation = new Vector2(15F, 15F);

    public static Vector2 player = new Vector2(0F, 0F);
    public static Vector2 playerBroken = new Vector2(0F, 30F);
    public static Vector2 platform = new Vector2(30F, 0F);
    public static Vector2 ramp = new Vector2(120F, 0F);
    public static Vector2 transparentRamp = new Vector2(120F, 60F);
    public static Vector2 redSpike = new Vector2(90F, 0F);
    //public static Vector2 block = new Vector2(0F, 30F);


    public static void Setup()
    {
        //spriteSheet2 = Graphics.LoadTexture("../../../assets/sprites/placeholderSprites-Assignment-5.png");
        spriteSheet = Graphics.LoadTexture("../../../assets/sprites/sprites-Assignment-5.png");

    }

}
   