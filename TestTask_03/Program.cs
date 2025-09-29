using System;
using System.Collections.Generic;

class Program
{
    static int L = 256;
    static int[,] matrix;
    static int[] dx = { -1, 1, 0, 0 }; // смещения по X
    static int[] dy = { 0, 0, -1, 1 }; // смещения по Y

    static void Main(string[] args)
    {
        matrix = new int[L, L];
        Random rnd = new Random();

        for (int i = 0; i < L; i++)
        {
            for (int j = 0; j < L; j++)
            {
                matrix[i, j] = (rnd.NextDouble() < 0.7) ? 1 : 0;
            }
        }

        int groupId = 2;
        int groupCount = 0;

        for (int i = 0; i < L; i++)
        {
            for (int j = 0; j < L; j++)
            {
                if (matrix[i, j] == 1)
                {
                    BFS(i, j, groupId);
                    groupId++;
                    groupCount++;
                }
            }
        }

        Console.WriteLine($"Найдено групп: {groupCount}");

       
        PrintMatrix(16); //можетте вписать любое число до 256, чтобы увидеть частть матрицы или всю. Просчёт будет идти по всей матрице 256х256 в любом случае)
    }

    static void BFS(int startX, int startY, int groupId)
    {
        Queue<(int, int)> queue = new Queue<(int, int)>();
        queue.Enqueue((startX, startY));
        matrix[startX, startY] = groupId;

        while (queue.Count > 0)
        {
            var (x, y) = queue.Dequeue();

            for (int d = 0; d < 4; d++)
            {
                int nx = x + dx[d];
                int ny = y + dy[d];

                if (nx >= 0 && nx < L && ny >= 0 && ny < L && matrix[nx, ny] == 1)
                {
                    matrix[nx, ny] = groupId;
                    queue.Enqueue((nx, ny));
                }
            }
        }
    }

    static void PrintMatrix(int size)
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                Console.Write(matrix[i, j].ToString().PadLeft(3));
            }
            Console.WriteLine();
        }
    }
}
