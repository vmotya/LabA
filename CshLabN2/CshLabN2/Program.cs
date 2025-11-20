using System.Buffers;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace CshLabN2
{
    internal class Program
    {
        static bool isCorrect = false;
        static double F(double a, double b) {
            const double Pi = Math.PI;
            double f1 = Math.Pow(Math.Cos(Pi), 7);
            double f2 = Math.Sqrt(Math.Log(Math.Pow(b, 4)));
            double f3 = Math.Sin(Math.Pow(Pi / 2 + a, 2));
            double f = (f1 + f2) / f3;
            return f;
        }
        static void LogicGuessAnswer(double correctAnswer) {
            bool isUserRight = false;
            for (int i = 0; i < 3; i++)
            {
                double userAnswer;
                do
                {
                    Console.Write($"Осталось попыток: {3 - i}\nВведите предполагаемый ответ(с двумя цифрами после запятой):");
                    userAnswer = DoubleInput();
                }
                while (!isCorrect);
                if (userAnswer == correctAnswer)
                {
                    Console.WriteLine("Правильно!");
                    i = 3;
                    isUserRight = true;
                }
            }
            if (!isUserRight) Console.WriteLine($"Вы не отгадали число. Правильный ответ: {correctAnswer}");
        }
        static void GuessAnswer()
        {
            //4 вариант
            const double Pi = Math.PI;
            double a, b;

            do
            {
                Console.Write("Введите число a: ");
                a = DoubleInput();
                if (Math.Sin(Math.Pow(Pi / 2 + a, 2)) == 0) isCorrect = false;
            } while (!isCorrect);

            do
            {
                Console.Write("Введите число b: ");
                b = DoubleInput();
                if (Math.Log(Math.Pow(b, 4)) < 0) isCorrect = false;
            } while (!isCorrect);

            double f = F(a, b);
            double correctAnswer = Math.Round(f, 2);
            LogicGuessAnswer(correctAnswer);


        }
        static void AboutAuthor() { Console.WriteLine("Гусев Владимир Сергеевич, 6102-090301D"); }
        static int Exit()
        {
            char applyExit;
            do 
            { 
                Console.Write("Вы точно хотите выйти из программы('д'/'н'): ");
                isCorrect = char.TryParse(Console.ReadLine(), out applyExit);
                if (applyExit != 'д' && applyExit != 'н') isCorrect = false;
            } while (isCorrect == false);

            if (applyExit == 'н') return 0;
            return -1;
        }
        static int[] SortBuble(int[] arr)
        {
            for (int j = 0; j < arr.Length - 1; j++)
            {
                for (int i = 0; i < arr.Length - 1 - j; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        var temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                    }
                }
            }
            return arr;
        }
        static int[] SortShell(int[] arr)
        {
            for (int s = arr.Length / 2; s > 0; s /= 2)
            {
                for (int i = s; i < arr.Length; ++i)
                {
                    for (int j = i - s; j >= 0 && arr[j] > arr[j + s]; j -= s)
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + s];
                        arr[j + s] = temp;
                    }
                }
            }
            return arr;
        }
        static void ShowArray(int[] arr)
        {
            if (arr.Length <= 10)
            {
                Console.Write("{");
                for(int i =0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                Console.Write("}\n");
            }
            else
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10.");
            }
        }
        static int SizeInput()
        {
            int size;
            do
            {
                Console.Write("Введите размер массива: ");
                size = IntInput();
                if (size < 1) isCorrect = false;
            } while (!isCorrect);
            return size;
        }
        static int[] CreateArray(int size)
        {
            int[] arr = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++) arr[i] = rand.Next(0, 100);
            return arr;
        }
        static int[] CopyArray(int[] arr) { 
            int[] tempArr = new int[arr.Length];
            for(int i  =0; i < arr.Length; i++) tempArr[i] = arr[i];
            return tempArr;
        }
        static void SortArrays()
        {
            int size = SizeInput();
            int[] arr = CreateArray(size);
            int[] arrCopy = CopyArray(arr); 
            Console.WriteLine("Несортированный массив:");
            ShowArray(arr);

            Stopwatch stopWatch = new Stopwatch();

            //Пузырьком
            stopWatch.Start();
            int[] sortArr = SortBuble(arr);
            stopWatch.Stop();
            TimeSpan time1 = stopWatch.Elapsed;

            stopWatch.Reset();

            //Шелла
            stopWatch.Start();
            int[] sortArrCopy = SortShell(arrCopy);
            stopWatch.Stop();
            TimeSpan time2 = stopWatch.Elapsed;

            Console.WriteLine("Сортировка пузырьком: " + time1.Microseconds + " микросекунд");
            Console.WriteLine("Сортировка Шелла: " + time2.Microseconds + " микросекунд");

            if (sortArr == sortArrCopy)
            {
                Console.WriteLine("Cортированный массив:");
                ShowArray(sortArr);
            }
            else
            {
                Console.WriteLine("Сортированные массивы не совпадают(");
            }
        }
        static int IntInput()
        {
            int n;
            if (int.TryParse(Console.ReadLine(), out n))
            {
                isCorrect = true;
                return n;
            }
            isCorrect = false;
            return 0;
        }
        static double DoubleInput()
        {
            double n;
            if (double.TryParse(Console.ReadLine(), out n))
            {
                isCorrect = true;
                return n;
            }
            isCorrect = false;
            return 0;
        }


        const int ROWS = 6;
        const int COLS = 7;
        const char EMPTY = '.';
        const char PLAYER1 = 'X';
        const char PLAYER2 = 'O';

        static void InitializeBoard(char[,] board)
        {
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    board[r, c] = EMPTY;
        }

        static void DisplayBoard(char[,] board)
        {
            Console.WriteLine();
            for (int c = 1; c <= COLS; c++)
                Console.Write($" {c} ");
            Console.WriteLine();

            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                    Console.Write($"[{board[r, c]}]");
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static bool IsColumnFull(char[,] board, int col)
        {
            return board[0, col] != EMPTY;
        }
            
            

        static bool TryGetValidColumnInput(char[,] board, out int col)
        {
            col = -1;
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int userInput) || userInput < 1 || userInput > COLS)
            {
                Console.WriteLine($"Ошибка: введите число от 1 до {COLS}.");
                return false;
            }

            col = userInput - 1;

            if (IsColumnFull(board, col))
            {
                Console.WriteLine("Ошибка: столбец уже заполнен.");
                return false;
            }

            return true;
        }

        static int DropPiece(char[,] board, int col, char player)
        {
            for (int r = ROWS - 1; r >= 0; r--)
                if (board[r, col] == EMPTY)
                {
                    board[r, col] = player;
                    return r;
                }
            return -1;
        }

        static bool CheckDirection(char[,] board, int row, int col, int dr, int dc, char player)
        {
            int count = 1;

            int r = row + dr, c = col + dc;
            while (r >= 0 && r < ROWS && c >= 0 && c < COLS && board[r, c] == player)
            {
                count++;
                r += dr;
                c += dc;
            }

            r = row - dr;
            c = col - dc;
            while (r >= 0 && r < ROWS && c >= 0 && c < COLS && board[r, c] == player)
            {
                count++;
                r -= dr;
                c -= dc;
            }

            return count >= 4;
        }

        static bool CheckWin(char[,] board, int row, int col, char player)
        {
            return CheckDirection(board, row, col, 0, 1, player) ||
            CheckDirection(board, row, col, 1, 0, player) ||
            CheckDirection(board, row, col, 1, 1, player) ||
            CheckDirection(board, row, col, 1, -1, player);
        }
            

        static bool AskToPlayAgain()
        {
            while (true)
            {
                Console.WriteLine("Хотите сыграть ещё раз? (y/n): ");
                string ans = Console.ReadLine()?.Trim().ToLower();
                if (ans == "y" || ans == "yes" || ans == "да") return true;
                if (ans == "n" || ans == "no" || ans == "нет") return false;
                Console.WriteLine("Пожалуйста, введите 'y' или 'n'.");
            }
        }
        static void Game()
        {
            bool playAgain;
            do
            {
                char[,] board = new char[ROWS, COLS];
                InitializeBoard(board);
                bool isPlayer1Turn = true;
                int moves = 0;
                bool won = false;

                Console.WriteLine("Добро пожаловать в 'Четыре в ряд'!");
                Console.WriteLine("Игрок 1: X, Игрок 2: O");
                DisplayBoard(board);

                while (!won && moves < ROWS * COLS)
                {
                    char currentPlayer = isPlayer1Turn ? PLAYER1 : PLAYER2;
                    Console.Write($"Ход игрока {currentPlayer}. Столбец (1-{COLS}): ");

                    if (!TryGetValidColumnInput(board, out int col))
                        continue;

                    int row = DropPiece(board, col, currentPlayer);
                    moves++;
                    DisplayBoard(board);

                    if (CheckWin(board, row, col, currentPlayer))
                    {
                        Console.WriteLine($"Победил игрок {currentPlayer}!");
                        won = true;
                    }

                    isPlayer1Turn = !isPlayer1Turn;
                }

                if (!won)
                    Console.WriteLine("Ничья! Игровое поле заполнено.");

                playAgain = AskToPlayAgain();
                Console.WriteLine();
            } while (playAgain);

            Console.WriteLine("Спасибо за игру!");
        }
        static void Main(string[] args)
        {
            //4 вариант
            
            int userChoice;
            do {
                Console.WriteLine("\t-----Меню-----");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Игра");
                Console.WriteLine("5. Выход");

                do {
                    Console.Write("Введите номер варианта меню: ");
                    userChoice = IntInput();
                    if (userChoice < 1 && userChoice > 5) isCorrect = false;
                } while (!isCorrect);

                switch (userChoice)
                {
                    case 1:
                        GuessAnswer();
                        break;

                    case 2:
                        AboutAuthor();
                        break;

                    case 3:
                        SortArrays();
                        break;
                        
                    case 4:
                        Game();
                        break;
                    case 5:
                        userChoice = Exit();
                        break;
                }

            } while (userChoice != -1);

            Console.WriteLine("Пока<3");
        }
    }
}
