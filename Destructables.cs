using Raylib_cs;
using System;
using System.Numerics;

namespace MohawkGame2D;

public class Destructables
{
    Ball Balls = new Ball();
    // Positioning of Destructable
    public Vector2 Position;
    public Vector2 Length = new Vector2(100, 50);
    // Collision
    float left;
    float right;
    float top;
    float bottom;

    // hits
    public float Hitpoints = 1;
    public Boolean IsAlive = true;

    // HighScore
    public const int Value = 50;

    public void Setup()
    {
    }

    public void Update()
    {
        if (Balls.IsGameLost == false) // stops everything if the game is lost / won
        {
            DrawDestructables(Position, Length);
            Collisions();
            Death();
        }
    }
    //draw
    // Living and Death

    void Death()
    {
        if (Hitpoints == 0)
        {
            IsAlive = false;
        }
    }

    public void DrawDestructables(Vector2 Pos, Vector2 Length)
    {
        if (IsAlive == true)
        {
            Draw.SetLineColor(27, 54, 93);
            Draw.SetFillColor(0, 90, 156);
            Draw.Rectangle(Pos, Length);
        }
    }
    void Collisions() // determines collision points
    {
        left = Position.X;
        right = Position.X + Length.X;
        top = Position.Y;
        bottom = Position.Y + Length.Y;
    }

    // Collisions ahead. I wanna thank module 3.2 for saving my life. I don't know why my previous code wasn't working, but I already spent 2 hours testing it and I'm tired
    public bool IsInX(Vector2 Ball) // Detects if Ball has collided with the X of Destructables
    {
        if (Ball.X > left && Ball.X < right) 
        { return true; }
        else {  return false; }
    }

    public bool IsInY(Vector2 Ball) // Detects if Ball has collided with the Y of Destructables
    {
        if (Ball.Y > top && Ball.Y < bottom) 
        { return true; }
        else { return false;  }
    }

    public bool DestructablesCollision(Vector2 PosOfBall) // General Collision detection
    {
        if ((IsInX(PosOfBall) == true) && (IsInY(PosOfBall) == true)) {  return true; }
        else { return false; }
    }

    // Bounce

    public string DestructablesBounce(String Direction)
    {
        if (Direction == "Up") { return "Down"; }
        else if (Direction == "Down") { return "Up"; }
        else if (Direction == "Right") { return "Left"; }
        else if (Direction == "Left") { return "Right"; }
        else if (Direction == "UpLeft") { return "DownLeft"; }
        else if (Direction == "DownLeft") { return "UpLeft"; }
        else if (Direction == "UpRight") { return "DownRight"; }
        else { return "UpRight"; }
    }
}