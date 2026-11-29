using System;
using System.Numerics;

namespace MohawkGame2D;

public class HighScoreCount
{
    public float HighScore = 0;
    Color TextColour = new Color(27, 54, 93);

    public void update()
    {
        DisplayHighScore();
    }

    public void DisplayHighScore()
    {
        Text.Color = TextColour;
        Text.Draw("HighScore:", 5, 750);
        Text.Draw(HighScore.ToString("n0"), 180, 751);
    }
}