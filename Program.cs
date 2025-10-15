using System.Reflection.Metadata.Ecma335;

void TicTacToe()
{
    Beginning:
    Console.WriteLine("Welcome to Tic-Tac-Toe! We are fighting for life or death so you better do well!");

    string[,] board =
    {
        { " ", " ", " " },
        { " ", " ", " " },
        { " ", " ", " " },
    };
    
    bool playerTurn = false;
    string plrChoice = "";
    string compChoice = "X";
    
    while (plrChoice != "X" && plrChoice != "O")
    {
        Console.WriteLine("Please choose to play with either X or O?");
        plrChoice = Console.ReadLine();
        
        if (plrChoice.ToLower().StartsWith("x"))
        {
            playerTurn = true;
            compChoice = "O";
        }
    }
    
    plrChoice = plrChoice.ToUpper();
    
    PrintBoard(true);

    while (true)
    {
        (bool win, string who) = CheckWin();

        if (win)
        {
            if (who == plrChoice)
                Console.WriteLine("You beat me! Congratulations!");
            else if (who == compChoice)
                Console.WriteLine("I beat you!");
            else 
                Console.WriteLine("It's a draw!");
            Console.WriteLine("Would you like to play again?");
            string playAgain = Console.ReadLine();
            if (playAgain.ToLower().StartsWith('y'))
            {
                goto Beginning;
            }

            return;
        }

        if (playerTurn)
            PlayerChoice();
        else
            ComputerChoice();
        PrintBoard(playerTurn);
        playerTurn = !playerTurn;
        Console.WriteLine();
    }

    void ComputerChoice()
    {
        const int friendPts = 12;
        const int foePts = 8;
        const int emptyPts = 1;

        int Score(int row, int col)
        {
            if (board[row, col] == plrChoice) return foePts;
            if (board[row, col] == compChoice) return friendPts;
            return emptyPts;
        }

        int[] rows =
        {
            Score(0, 0) * Score(0, 1) * Score(0, 2),
            Score(1, 0) * Score(1, 1) * Score(1, 2),
            Score(2, 0) * Score(2, 1) * Score(2, 2),
        };

        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] != " " && board[i, 0] != board[i, 1] && board[i, 1] != " ")
                rows[i] = 0;
            if (board[i, 1] != " " && board[i, 1] != board[i, 2] && board[i, 2] != " ")
                rows[i] = 0;
        }

        int[] cols =
        {
            Score(0, 0) * Score(1, 0) * Score(2, 0),
            Score(0, 1) * Score(1, 1) * Score(2, 1),
            Score(0, 2) * Score(1, 2) * Score(2, 2),
        };

        for (int i = 0; i < 3; i++)
        {
            if (board[0, i] != " " && board[0, i] != board[1, i] && board[1, i] != " ")
                cols[i] = 0;
            if (board[1, i] != " " && board[1, i] != board[2, i] && board[2, i] != " ")
                cols[i] = 0;
        }

        int[] diags =
        {
            Score(0, 0) * Score(1, 1) * Score(2, 2),
            Score(0, 2) * Score(1, 1) * Score(2, 0),
        };

        if (board[0, 0] != " " && board[0, 0] != board[1, 1] && board[1, 1] != " ")
            diags[0] = 0;
        if (board[1, 1] != " " && board[1, 1] != board[2, 2] && board[2, 2] != " ")
            diags[0] = 0;
        if (board[0, 2] != " " && board[0, 2] != board[1, 1] && board[1, 1] != " ")
            diags[1] = 0;
        if (board[2, 0] != " " && board[2, 0] != board[1, 1] && board[1, 1] != " ")
            diags[1] = 0;

        int[,] points =
        {
            { rows[0] + cols[0] + diags[0], rows[0] + cols[1], rows[0] + cols[2] + diags[1] },
            { rows[1] + cols[0] + diags[0], rows[1] + cols[1] + diags[0] + diags[1], rows[1] + cols[2] + diags[1] },
            { rows[2] + cols[0] + diags[1], rows[2] + cols[1], rows[2] + cols[2] + diags[0] },
        };

        int maxPts = 0;
        int maxRow = -1;
        int maxCol = -1;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (board[i, j] != " ")
                    continue;
                if (points[i, j] > maxPts)
                {
                    maxPts = points[i, j];
                    maxRow = i;
                    maxCol = j;
                }
            }
        }

        board[maxRow, maxCol] = compChoice;
    }

    (bool, string) CheckWin()
    {
        (bool win, string who) = CheckRows();
        if (win)
            return (true, who);
        (win, who) = CheckCols();
        if (win)
            return (true, who);
        (win, who) = CheckDiags();
        if (win)
            return (true, who);
        if (CheckBoard())
            return (true, "XO");
        return (false, "");
    }


    (bool, string) CheckRows()
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2] && board[i, 0] != " ")
            {
                return (true, board[i, 0]);
            }
        }

        return (false, "");
    }

    (bool, string) CheckCols()
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[0, i] == board[1, i] && board[1, i] == board[2, i] && board[0, i] != " ")
            {
                return (true, board[0, i]);
            }
        }

        return (false, "");
    }

    (bool, string) CheckDiags()
    {
        if (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2] && board[0, 0] != " ")
            return (true, board[0, 0]);

        if (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0] && board[0, 2] != " ")
            return (true, board[0, 2]);

        return (false, "");
    }

    bool CheckBoard()
    {
        foreach (string square in board)
        {
            if (square == " ")
            {
                return false;
            }
        }

        return true;
    }

    void PlayerChoice()
    {
        int playerRow = -1; // -1 == no choice
        int playerCol = -1;

        while(true)
        {
            Console.WriteLine("Choose which row and column to place your pawn.");
            try
            {
                playerRow = Convert.ToInt32(Console.ReadLine()) - 1;
                playerCol = Convert.ToInt32(Console.ReadLine()) - 1;

                if (playerCol < 0 || playerCol > 2 || playerRow < 0 || playerRow > 2)
                {
                    Console.WriteLine("Out of bounds!");
                    continue;
                }

                if (board[playerRow, playerCol] != " ")
                {
                    Console.WriteLine("This space is already taken, choose another one!");
                    playerRow = -1;
                    playerCol = -1;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Stop trying to break my game!");
                playerRow = -1;
                playerCol = -1;
            }

            break;
        }

        board[playerRow, playerCol] = plrChoice;
    }

    void PrintBoard(bool playerTurn)
    {
        if (!playerTurn)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(board[i, j]);
                if (j < 2) Console.Write("|");
            }

            Console.WriteLine();
            if (i < 2) Console.WriteLine("-----");
        }

        Console.ResetColor();
    }
}

TicTacToe();