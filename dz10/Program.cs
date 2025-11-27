namespace dz10
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var program = new Program();
            program.Swap<int>(10, 123);


            PriorityQueue<int> priorityQueue = new PriorityQueue<int>(10);
            priorityQueue.Push(5);
            priorityQueue.Push(12);
            priorityQueue.Show();
            Console.WriteLine();

            priorityQueue.Push(1);
            priorityQueue.Push(23);
            priorityQueue.Show();
            Console.WriteLine();

            priorityQueue.Pop();
            priorityQueue.Show();
            Console.WriteLine();

            Console.WriteLine(priorityQueue.Peek());

            Console.WriteLine(priorityQueue.isEmpty());
            Console.WriteLine(priorityQueue.isFull());

            priorityQueue.Push(3);
            priorityQueue.Push(63);
            priorityQueue.Push(312);
            priorityQueue.Push(213);
            priorityQueue.Push(10);
            priorityQueue.Push(45);
            priorityQueue.Push(11);
            priorityQueue.Show();
            Console.WriteLine();
            Console.WriteLine(priorityQueue.isFull());



            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            priorityQueue.Pop();
            Console.WriteLine(priorityQueue.isEmpty());

        }
        public void Swap<T>(T a, T b)
        {
            Console.WriteLine($"Before: {a}, {b}");
            T c = a;
            a = b;
            b = c;
            Console.WriteLine($"After: {a}, {b}");
        }



    }
}
