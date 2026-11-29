using System;
using System.Numerics;

namespace MohawkGame2D;

public class Levels
{
    Destructables Destructable = new Destructables();
    Vector2 Iterator = new Vector2();

    public void Setup()
    {
    }

    public void Update()
    {
    }
    public Vector2 DrawLevel1(int Value)
    {
        Vector2[] Level1 = new Vector2[18];
        Level1[0] = new Vector2(0, 200);
        Level1[1] = new Vector2(100, 200);
        Level1[2] = new Vector2(200, 200);
        Level1[3] = new Vector2(300, 200);
        Level1[4] = new Vector2(400, 200);
        Level1[5] = new Vector2(500, 200);
        Level1[6] = new Vector2(0, 250);
        Level1[7] = new Vector2(100, 250);
        Level1[8] = new Vector2(200, 250);
        Level1[9] = new Vector2(300, 250);
        Level1[10] = new Vector2(400, 250);
        Level1[11] = new Vector2(500, 250);
        Level1[12] = new Vector2(0, 300);
        Level1[13] = new Vector2(100, 300);
        Level1[14] = new Vector2(200, 300);
        Level1[15] = new Vector2(300, 300);
        Level1[16] = new Vector2(400, 300);
        Level1[17] = new Vector2(500, 300);

        return Level1[Value];

    }
}