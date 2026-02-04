using System;
using System.Collections.Generic;
using System.Text;
// Mohamdreza Panahandeh
namespace XO;
public class XOGame
{
    private readonly char[][] WinningPatterns = new char[][]
    {
      new char[] {'A', 'B', 'C'}, new char[] {'D', 'E', 'F'}, new char[] {'G', 'H', 'I'},
      new char[] {'A', 'D', 'G'}, new char[] {'B', 'E', 'H'}, new char[] {'C', 'F', 'I'},
      new char[] {'A', 'E', 'I'}, new char[] {'C', 'E', 'G'}
    };
    private bool CheckForWin(List<char> playerSelections)
    {
        foreach (var pattern in WinningPatterns)
        {
            if (playerSelections.Contains(pattern[0]) &&
                playerSelections.Contains(pattern[1]) &&
                playerSelections.Contains(pattern[2]))
            {
                return true;
            }
        }
        return false;
    }
    private char? FindWinningOrBlockMove(List<char> currentSelections, List<char> available)
    {
        foreach (var pattern in WinningPatterns)
        {
            var ownedCount = pattern.Count(p => currentSelections.Contains(p));
            var availableInPattern = pattern.Where(p => available.Contains(p)).ToList();

            if (ownedCount == 2 && availableInPattern.Count == 1)
            {
                return availableInPattern.First();
            }
        }
        return null;
    }
    public void RunGame()
    {
        Console.WriteLine("wellcom to XO(tic toc toe) Game!");
        Console.WriteLine("\vthere are 9 blocks that you should choose from them." +
            "\nyou only need to enter the letter of block that you want to choose :" +
            "\ne.g => F ");
        Console.WriteLine("\v A | B | C");
        Console.WriteLine("------------");
        Console.WriteLine(" D | E | F");
        Console.WriteLine("------------");
        Console.WriteLine(" G | H | I");

        bool end = false;
        char[] dimension = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I' };
        List<char> availableBlocks = new List<char>(dimension);
        List<char> playerSelections = new List<char>();
        List<char> botSelections = new List<char>();
        int totalMoves = 0;

        while (!end && totalMoves < 9)
        {
            char playerResult;
            bool validPlayerInput;

            do
            {
                Console.WriteLine($"\vPlayer X choose your block :" +
                        $" (availabe blocks:{string.Join(", ", availableBlocks)}) :");
                string input = Console.ReadLine()?.ToUpper();
                validPlayerInput = input?.Length == 1 && availableBlocks.Contains(input[0]);
                if (validPlayerInput)
                {
                    playerResult = input[0];
                }
                else
                {
                    Console.WriteLine("only empty blocks are allowed to be selected! Try again.");
                    playerResult = ' ';
                }
            } while (!validPlayerInput);

            availableBlocks.Remove(playerResult);
            playerSelections.Add(playerResult);
            totalMoves++;

            if (CheckForWin(playerSelections))
            {
                Console.WriteLine("\n*** Player X is the WINNER! ***");
                Console.WriteLine("\vPlayer X blocks :");
                foreach (var item in playerSelections)
                {
                    Console.WriteLine(item);
                }
                end = true;
                break;
            }

            if (totalMoves == 9)
            {
                Console.WriteLine("\nthe game ended in a draw!");
                Console.WriteLine("\vPlayer X blocks :");
                foreach (var item in playerSelections)
                {

                    Console.WriteLine(item);
                }
                Console.WriteLine("\vBot blocks :");
                foreach (var item in botSelections)
                {

                    Console.WriteLine(item);
                }
                end = true;
                break;
            }

            if (!end)
            {
                char botResult;
                Console.WriteLine("\vbot is choosing...");

                char? move = null;

                move = FindWinningOrBlockMove(botSelections, availableBlocks);

                if (move == null)
                {
                    move = FindWinningOrBlockMove(playerSelections, availableBlocks);
                }

                if (move == null && availableBlocks.Contains('E'))
                {
                    move = 'E';
                }

                if (move == null)
                {
                    Random random = new Random();
                    int randomIndex = random.Next(availableBlocks.Count);
                    move = availableBlocks[randomIndex];
                }

                botResult = move.Value;
                Console.WriteLine($"bot chose : {botResult}");

                availableBlocks.Remove(botResult);
                botSelections.Add(botResult);
                totalMoves++;

                if (CheckForWin(botSelections))
                {
                    Console.WriteLine("\n*** Bot is the WINNER! ***");
                    Console.WriteLine("\vBot blocks :");
                    foreach (var item in botSelections)
                    {
                        Console.WriteLine(item);
                    }
                    end = true;
                }
            }
        }
    }
}
