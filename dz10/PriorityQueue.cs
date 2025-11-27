namespace dz10
{
    internal class PriorityQueue<T>
    {
        public List<T> priorityQueue { get; set; }
        public int Size { get; set; }
        public int Capacity { get; set; }
        public PriorityQueue(int capacity)
        {
            Capacity = capacity;
            priorityQueue = new List<T>(10);
            Size = 0;
        }

        public bool isEmpty()
        {
            return Size == 0;
        }
        public bool isFull()
        {
            return Size >= Capacity;
        }
        public void Push(T item)
        {
            priorityQueue.Add(item);
            priorityQueue.Sort();
            priorityQueue.Reverse();
            ++Size;
        }
        public void Pop()
        {
            if (priorityQueue.Count == 0) throw new Exception("Queue is empty");
            priorityQueue.RemoveAt(0);
            --Size;
        }
        public void Show()
        {
            foreach(T item in priorityQueue)
            {
                Console.Write($"{item} ");
            }
        }
        public T Peek()
        {
            if (priorityQueue.Count == 0)
                throw new Exception("Queue is empty");
            return priorityQueue[0];
        }

    }
}
