using System;
class Program
{
    const int INF = 999999;
    const int N = 4;
    static void Main(string[] args)
    {
        int[,] grafo = new int[N, N];
        for (int i = 0; i < N; i++)
        {
            for(int j = 0; j < N; j++)
            {
                if (i == j)
                    grafo[i,j] = 0;
                else
                    grafo[i,j] = INF;
            }
        }
        AgregarArista(grafo, 0, 1, 1);
        AgregarArista(grafo, 0, 2, 2);
        AgregarArista(grafo, 0, 3, 3);
        AgregarArista(grafo, 1, 2, 4);
        AgregarArista(grafo, 2, 3, 5);
        Console.WriteLine("MATRIZ DE ADYACENCIA\n");
        for (int i = 0;i < N;i++)
        {
            for(int j=0; j < N; j++)
            {
                if (grafo[i, j] == INF)
                    Console.Write("∞\t");
                else
                    Console.Write(grafo[i,j] + "\t");
            }
            Console.WriteLine();
        }
        Console.Write("\nIngrese el nodo de inicio (0-3): ");
        int inicio=
            int.Parse(Console.ReadLine());
        Dijkstra(grafo, inicio);
        Console.ReadKey();
    }
    static void AgregarArista(int[,]grafo,int origen, int destino, int peso)
    {
        grafo[origen, destino] = peso;
        grafo[destino, origen] = peso;
    }
    static void Dijkstra(int[,] grafo, int inicio)
    {
        int[] distancia = new int[N];
        bool[] visitado = new bool[N];
        for(int i = 0; i < N; i++)
        {
            distancia[i] = INF;
            visitado[i] = false;
        }
        distancia[inicio] = 0;
        for(int i = 0; i < N - 1; i++)
        {
            int u = Minimo(distancia, visitado);
            visitado[u] = true;
            for(int v = 0; v < N; v++)
            {
                if (!visitado[v]&&
                    grafo[u, v]!=INF &&
                    distancia[u]!=INF &&
                    distancia[u] + grafo[u,v]<
                    distancia[v])
                {
                    distancia[v] = distancia[u] +
                        grafo[u, v];
                }
            }
        }
        Console.WriteLine("\nDistancias minimas desde el nodo " + inicio + ":\n");
        for (int i = 0; i < N; i++)
        {
            Console.WriteLine("Hasta el nodo " +
                i + " = " + distancia[i]);
        }
    }
    static int Minimo(int[]distancia, bool[]
        visitado)
    {
        int min = INF;
        int indice = -1;
        for(int i=0;i<N;i++)
        {
            if (!visitado[i]&& distancia[i] < min)
            {
                min=distancia[i];
                indice = i;
            }
        }
        return indice; 
    }
}