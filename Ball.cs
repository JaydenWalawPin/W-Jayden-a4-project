using System;
using System.Numerics;

namespace MohawkGame2D;

public class Ball
{
    int debugcontroller = 0; // debug feature that controls the ball

    // Adds connections to other classes
    Player Player = new Player();
    Walls Wall = new Walls();


    // Ball position
    public Vector2 Ballposition;
    // Checks if the game started or not to run the starting sequence
    public Boolean Started = false;
    // Determines direction of the ball
    public string Direction = "none";
    // Ball settings
    public int Speed = 0;
    public int BallRadius = 15;
    // Basically your life system
    public int AmountOfBall = 1;
    public Boolean IsGameLost = false;
    public Boolean HasGameBeenWon = false;
    // Cheats
    public Boolean Cheats = false;

    public void Update()
    {
        StartBall(Started);
        GameBall(Started);
        Player.Update();
        DirectionDirector();
        BouncePlayer();
        BounceWall();
        LostBallCheck();
        CallGameOver();
        InitiateGameOver(IsGameLost);
        

        // Cheats
        EnableCheats();
        if (Cheats == true) 
        {
            LivesAdder();
            DebugRotate();
            ChangeSize();
        }
    }

    void StartBall(Boolean start) //starting sequence to send ball
    {
        if (start == false && AmountOfBall > 0)
        {
            //attaches ball to player
            Ballposition.X = Player.position.X;
            Ballposition.Y = 650;

            //draws ball
            Draw.LineSize = 1;
            Draw.SetLineColor(0, 90, 156);
            Draw.SetFillColor(0, 90, 156);
            Draw.Circle(Ballposition, BallRadius);

            if (Input.IsMouseButtonPressed(MouseButton.Left) == true)
            {
                // sends ball going weeeeee
                Direction = "Up";
                Speed = 200;
                Started = true;

            }

           
        }
    }

    void CallGameOver()
    {
        if (AmountOfBall == 0 && HasGameBeenWon == false) { IsGameLost = true; }
    }
    public void InitiateGameOver(Boolean state)
    {
        if (state == true)
        {
            Window.ClearBackground(20);
            Text.Color = Color.Red;
            Text.Draw("GameOver", 235, 400);
            Text.Draw("You Missed Some Pieces", 120, 100);
        }
    }

    void GameBall(Boolean started) //draws ball
    {
        if (started == true)
        {
            //draws ball
            Draw.SetLineColor(0, 90, 156);
            Draw.SetFillColor(0, 90, 156);
            Draw.Circle(Ballposition, BallRadius);
        }
    }

    // determines where the ball will go after bouncing on the player
    void BouncePlayer()
    {
        if (Player.HasCollided(Started, Ballposition) == true) //Checks if game started and collision
        {
            Direction = Player.WhichSide(Ballposition); //Sets direction
            Speed += 20; //Sends ball
        }
    }

    // Determines where the ball will go after bouncing on the walls
    void BounceWall()
    {
        if (Wall.LeftWallCollide(Ballposition) == true) {Direction = Wall.LeftWallDirect(Direction);}
        if (Wall.RightWallCollide(Ballposition) == true) {Direction = Wall.RightWallDirect(Direction);}
        if (Wall.TopWallCollide(Ballposition) == true) {Direction = Wall.TopWallDirect(Direction);}
    }
    // Determines where the ball will go after bouncing on the destructables

    void LostBallCheck()
    {
        if (Wall.BottomWallCollide(Ballposition) == true)
        {
            Started = false;
            AmountOfBall -= 1;
        }
    }

        void DirectionDirector() // Sends the ball to where it must go
    {
        if (Direction == "Up")
        {
            Ballposition.Y -= Speed * Time.DeltaTime;
        }

        if (Direction == "Down")
        {
            Ballposition.Y += Speed * Time.DeltaTime;
        }

        if (Direction == "Right")
        {
            Ballposition.X += Speed * Time.DeltaTime;
        }

        if (Direction == "Left")
        {
            Ballposition.X -= Speed * Time.DeltaTime;
        }

        if (Direction == "UpRight")
        {
            Ballposition.Y -= Speed * Time.DeltaTime;
            Ballposition.X += Speed * Time.DeltaTime;
        }

        if (Direction == "UpLeft")
        {
            Ballposition.Y -= Speed * Time.DeltaTime;
            Ballposition.X -= Speed * Time.DeltaTime;
        }

        if (Direction == "DownRight")
        {
            Ballposition.Y += Speed * Time.DeltaTime;
            Ballposition.X += Speed * Time.DeltaTime;
        }

        if (Direction == "DownLeft")
        {
            Ballposition.Y += Speed * Time.DeltaTime;
            Ballposition.X -= Speed * Time.DeltaTime;
        }
    }

    // Cheats

    void EnableCheats()
    {
        if (Input.IsKeyboardKeyPressed(KeyboardKey.Q) == true) { Cheats = true; }
    }
    void LivesAdder()
    {
        if (Input.IsKeyboardKeyPressed(KeyboardKey.One) == true) { AmountOfBall += 1; }
    }

    void ChangeSize()
    {
        if (Input.IsKeyboardKeyPressed(KeyboardKey.Two) == true) { BallRadius = Random.Integer(0, 50); }
    }

    void DebugRotate()
    {
        string[] debugcycle = new string[8];
        debugcycle[0] = "Up";
        debugcycle[1] = "Down";
        debugcycle[2] = "Right";
        debugcycle[3] = "Left";
        debugcycle[4] = "UpRight";
        debugcycle[5] = "UpLeft";
        debugcycle[6] = "DownRight";
        debugcycle[7] = "DownLeft";

        if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true) {debugcontroller += 1;}
        if (debugcontroller == 8) { debugcontroller = 0; }


        if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true) { Direction = debugcycle[debugcontroller];}
    }
}