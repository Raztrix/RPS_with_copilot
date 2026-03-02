using System;

namespace RPS_with_copilot
{
    public enum Choice
    {
        Rock,
        Paper,
        Scissors
    }

    public enum RoundResult
    {
        PlayerWins,
        ComputerWins,
        Tie
    }

    public static class GameLogic
    {
        public static Choice GetComputerChoice(Random rng)
        {
            return (Choice)rng.Next(3);
        }

        public static string ChoiceName(Choice choice)
        {
            return choice switch
            {
                Choice.Rock => "rock",
                Choice.Paper => "paper",
                Choice.Scissors => "scissors",
                _ => "invalid",
            };
        }

        public static RoundResult DetermineWinner(Choice player, Choice computer)
        {
            if (player == computer) return RoundResult.Tie;

            if (player == Choice.Rock && computer == Choice.Scissors ||
                player == Choice.Paper && computer == Choice.Rock ||
                player == Choice.Scissors && computer == Choice.Paper)
            {
                return RoundResult.PlayerWins;
            }
            return RoundResult.ComputerWins;
        }
    }
}

