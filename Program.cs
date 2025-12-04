using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course2Lab9
{
    internal class main
    {
        public static void Main()
        {
            int[,] G;
            int[,] GD;
            int numG;
            int[] ecc;
            Random rand = new Random();
            int R = Int32.MaxValue;
            int D = Int32.MinValue;

            Console.WriteLine("Введите количество вершин в графе: ");
            numG = Convert.ToInt32(Console.ReadLine());

            ecc = new int[numG];
            G = new int[numG, numG];
            GD = new int[numG, numG];

            for (int i = 0; i < numG; i++)
            {
                ecc[i] = 0;
                for (int j = i; j < numG; j++)
                {
                    G[i, j] = G[j, i] = (i == j ? 0 : rand.Next(0, 10));
                    GD[i, j] = GD[j, i] = 0;
                }
            }

            Console.WriteLine("\nСгенерированная матрица:");
            printMatrix(G, numG);

            for (int i = 0; i < numG; i++)
            {
                BFSD(G, numG, GD, i);
            }

            Console.WriteLine("Матрица расстояний: ");
            printMatrix(GD, numG);

            for (int i = 0; i < numG; i++)
            {
                for (int j = 0; j < numG; j++)
                {
                    ecc[i] = (ecc[i] < GD[i, j] ? ecc[i] = GD[i, j] : ecc[i]);
                }
            }
            Console.WriteLine();
            Console.WriteLine("Массив эксцентриситетов: ");
            for (int i = 0; i < numG; i++)
            {
                Console.Write(ecc[i] + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < numG; i++)
            {
                if (ecc[i] < R) R = ecc[i];
                if (ecc[i] > D) D = ecc[i];
            }

            List<int> centralVertices = new List<int>();
            List<int> peripheralVertices = new List<int>();

            for (int i = 0; i < numG; i++)
            {
                if (ecc[i] == R)
                {
                    centralVertices.Add(i);
                }
                if (ecc[i] == D)
                {
                    peripheralVertices.Add(i);
                }
            }

            Console.WriteLine("\nЦентральные вершины (R = " + R + "):");
            if (centralVertices.Count > 0)
            {
                foreach (int vertex in centralVertices)
                {
                    Console.Write(vertex + " ");
                }
            }
            else
            {
                Console.Write("Нет центральных вершин");
            }
            Console.WriteLine();

            Console.WriteLine("\nПериферийные вершины (D = " + D + "):");
            if (peripheralVertices.Count > 0)
            {
                foreach (int vertex in peripheralVertices)
                {
                    Console.Write(vertex + " ");
                }
            }
            else
            {
                Console.Write("Нет периферийных вершин");
            }
            Console.WriteLine();

        }

        public static void BFSD(int[,] G, int numG, int[,] GD, int s)
        {
            Queue<int> q = new Queue<int>();
            int[] dist = new int[numG];


            for (int i = 0; i < numG; i++)
            {
                dist[i] = Int32.MaxValue;
            }
            dist[s] = 0;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue();


                for (int i = 0; i < numG; i++)
                {
                    if (G[v, i] > 0 && dist[i] > dist[v] + G[v, i])
                    {
                        q.Enqueue(i);
                        dist[i] = dist[v] + G[v, i];
                    }
                }
            }

            for (int i = 0; i < numG; i++)
            {
                GD[s, i] = (dist[i] == Int32.MaxValue ? -1 : dist[i]);
            }


        }

        public static void printMatrix(int[,] M, int numG)
        {
            for (int i = 0; i < numG; i++)
            {
                for (int j = 0; j < numG; j++)
                {
                    Console.Write(M[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}