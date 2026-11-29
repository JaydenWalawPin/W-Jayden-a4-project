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
        // Classes
        Walls Wall = new Walls();
        Player Player = new Player();
        Ball Ball = new Ball();
        //Destructables Destructable = new Destructables();
        Destructables Destructables = new Destructables();
        Destructables[] Destructable = new Destructables[18];
        Levels Level = new Levels();

        Boolean HorribleHackToMakeSomethingWork = false;
        // for spawning destructables according to level

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(600, 800);
            Window.SetTitle("Arkavoid");
            Window.TargetFPS = 60;

            for (int i = 0; i < 18; i+= 1) //array tutorial save me
            {
                Destructable[i] = new Destructables();
                Destructable[i].Setup();
            }
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(255);
            Player.Update();
            Ball.Update();
            Level.Setup();
            //Console.WriteLine(Destructable.DestructablesCollision(Ball.Ballposition)); //debug code
            // I genuinely don't know why this code doesn't work in the Ball class, it is literally the same code, but I'm so tired, I'm keeping this here
            // If you (Raph) have the time and could analyse why it didn't work in the Ball class I would be glad, but I know you're busy grading all the other assignments, so it's not nescessary
            if ((Destructables.DestructablesCollision(Ball.Ballposition) == true && Destructables.IsAlive == true) || (HorribleHackToMakeSomethingWork == true)) //Determines Collision between ball and Destructable
            {
                Ball.Direction = Destructables.DestructablesBounce(Ball.Direction);
                Destructables.Hitpoints -= 1; // Kills Destructable
                HorribleHackToMakeSomethingWork = false;
                Ball.Speed += 15;
            }

            for (int i = 0; i < 18; i += 1) //array tutorial save me
            {
                Destructable[i].Position = Level.DrawLevel1(i);
                Destructable[i].Update();

                if (Destructable[i].DestructablesCollision(Ball.Ballposition) == true && Destructable[i].IsAlive == true) //Determines Collision between ball and Destructable
                {
                    HorribleHackToMakeSomethingWork = true;
                    Destructable[i].Hitpoints -= 1; // Kills Destructable
                }
            }

        }

        
    }

}
