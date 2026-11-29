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
        Walls Wall = new Walls();
        Player Player = new Player();
        Ball Ball = new Ball();
        Destructables Destructable = new Destructables();

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(600, 800);
            Window.SetTitle("Arkavoid");
            Window.TargetFPS = 60;
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(255);
            Player.Update();
            Ball.Update();
            Destructable.Update();
            //Console.WriteLine(Destructable.DestructablesCollision(Ball.Ballposition)); //debug code
            // I genuinely don't know why this code doesn't work in the Ball class, it is literally the same code, but I'm so tired, I'm keeping this here
            // If you (Raph) have the time and could analyse why it didn't work in the Ball class I would be glad, but I know you're busy grading all the other assignments, so it's not nescessary
            if (Destructable.DestructablesCollision(Ball.Ballposition) == true && Destructable.IsAlive == true) 
            { 
                Ball.Direction = Destructable.DestructablesBounce(Ball.Direction);
                Destructable.Hitpoints -= 1;
            }

        }
    }

}
