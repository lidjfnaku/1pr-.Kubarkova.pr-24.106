#nullable disable
using System;
using System.Collections.Generic;

class Task4
{
    public static void Run()
    {
        string[] first = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int M = int.Parse(first[0]);
        int N = int.Parse(first[1]);

        int[,] maze = new int[M, N];
        for (int i = 0; i < M; i++)
        {
            string[] row = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < N; j++)
                maze[i, j] = int.Parse(row[j]);
        }

        string[] start = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int sx = int.Parse(start[0]);
        int sy = int.Parse(start[1]);

        string[] end = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int ex = int.Parse(end[0]);
        int ey = int.Parse(end[1]);

        if (sx < 0 || sx >= M || sy < 0 || sy >= N ||
            ex < 0 || ex >= M || ey < 0 || ey >= N ||
            maze[sx, sy] == 1 || maze[ex, ey] == 1)
        {
            Console.WriteLine("None");
            return;
        }

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        bool[,] visited = new bool[M, N];
        int[,] parentX = new int[M, N];
        int[,] parentY = new int[M, N];

        var q = new Queue<(int x, int y)>();
        q.Enqueue((sx, sy));
        visited[sx, sy] = true;
        parentX[sx, sy] = -1;
        parentY[sx, sy] = -1;

        bool found = false;

        while (q.Count > 0)
        {
            var (x, y) = q.Dequeue();

            if (x == ex && y == ey)
            {
                found = true;
                break;
            }

            for (int d = 0; d < 4; d++)
            {
                int nx = x + dx[d];
                int ny = y + dy[d];

                if (nx >= 0 && nx < M && ny >= 0 && ny < N &&
                    !visited[nx, ny] && maze[nx, ny] == 0)
                {
                    visited[nx, ny] = true;
                    parentX[nx, ny] = x;
                    parentY[nx, ny] = y;
                    q.Enqueue((nx, ny));
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("None");
            return;
        }

        var path = new List<(int x, int y)>();
        int cx = ex, cy = ey;
        while (cx != -1 && cy != -1)
        {
            path.Add((cx, cy));
            int px = parentX[cx, cy];
            int py = parentY[cx, cy];
            cx = px;
            cy = py;
        }
        path.Reverse();

        foreach (var p in path)
            Console.WriteLine($"({p.x},{p.y})");
    }
}