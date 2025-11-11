    namespace livello_medio_array
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                int[] V1 = { 5, 7, 4, 9, 2};
                int[] V2 = { 5, 6, 2, 7, 1};

                int[] V3 = new int[V1.Length + V2.Length];

                for (int i = 0; i < V1.Length; i++)
                {
                    V3[i] = V1[i];
                }

                for (int i = V1.Length; i<V3.Length; i++)
                {
                    V3[i] = V2[i - V1.Length];
                }

                for (int i = 0; i<V3.Length; i++)
                {
                    Console.Write($"[{V3[i]}]");
                }
          
            }
        }
    }