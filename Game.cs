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
        Player Player = new Player();
        Ball Ball = new Ball();
        //Destructables Destructable = new Destructables();
        Destructables Destructables = new Destructables();
        Destructables[] Destructable = new Destructables[18];
        Levels Level = new Levels();
        HighScoreCount HighScore = new HighScoreCount();
        public int GameWinTrigger = 18;
        Color TextColour = new Color(27, 54, 93);

        Boolean HorribleHackToMakeDestructiveWork = false; // made to solve a collision bug with Destructive Arrays
        // for spawning destructables according to level

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(600, 800);
            Window.SetTitle("Arkavoid");
            Window.TargetFPS = 60;
            if (Ball.IsGameLost == false || Ball.HasGameBeenWon == false) // stops everything if the game is lost / won
            {
                for (int i = 0; i < 18; i += 1) //array tutorial save me. Arrays for destructive, runs Destructive Setup 18 times
                {
                    Destructable[i] = new Destructables();
                    Destructable[i].Setup();
                }
            }
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            // Determines victory
            //Console.WriteLine(GameWinTrigger);
            if (GameWinTrigger == 0 && Ball.Cheats == false)
            {
                Ball.HasGameBeenWon = true;
                Window.ClearBackground(96, 193, 229);
                Text.Color = TextColour;
                Text.Draw("You Won!!!", 225, 400);
                HighScore.update();
            }
            else if (GameWinTrigger == 0 && Ball.Cheats == true)
            {
                Ball.HasGameBeenWon = true;
                Window.ClearBackground(96, 193, 229);
                Text.Color = TextColour;
                Text.Draw("You Cheated!", 225, 400);
                HighScore.update();
            }


            if (Ball.IsGameLost == false && GameWinTrigger > 0) // stops everything if the game is lost / won
            {
                
                Window.ClearBackground(96, 193, 229);
                Player.Update();
                Ball.Update();
                Level.Setup();
                HighScore.update();
                //Console.WriteLine(Destructable.DestructablesCollision(Ball.Ballposition)); //debug code
                // I genuinely don't know why this code doesn't work in the Ball class, it is literally the same code, but I'm so tired, I'm keeping this here
                // If you (Raph) have the time and could analyse why it didn't work in the Ball class I would be glad, but I know you're busy grading all the other assignments, so it's not nescessary
                if ((Destructables.DestructablesCollision(Ball.Ballposition) == true && Destructables.IsAlive == true) || (HorribleHackToMakeDestructiveWork == true)) //Determines Collision between ball and Destructable
                {
                    Ball.Direction = Destructables.DestructablesBounce(Ball.Direction);
                    Destructables.Hitpoints -= 1; // Kills Destructable
                    HorribleHackToMakeDestructiveWork = false;
                    Ball.Speed += 15;
                }

                for (int i = 0; i < 18; i += 1) //array tutorial save me. Runs array update 18 times and also handles a weird collision bug
                {
                    Destructable[i].Position = Level.DrawLevel1(i);
                    Destructable[i].Update();

                    if (Destructable[i].DestructablesCollision(Ball.Ballposition) == true && Destructable[i].IsAlive == true) //Determines Collision between ball and Destructable
                    {
                        HorribleHackToMakeDestructiveWork = true;
                        Destructable[i].Hitpoints -= 1; // Kills Destructable
                        HighScore.HighScore += 100;
                        GameWinTrigger -= 1;
                    }
                }
            }


        }
    }

}
