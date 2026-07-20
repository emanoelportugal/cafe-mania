using System.Collections.Generic;

namespace CafeGame.Utilities
{
    public sealed class MinPriorityQueue<T>
    {
        private readonly List<(T Item, float Priority)> heap = new();
        public int Count => heap.Count;
        public void Enqueue(T item, float priority)
        {
            heap.Add((item, priority));
            int index = heap.Count - 1;
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (heap[parent].Priority <= priority) break;
                heap[index] = heap[parent];
                index = parent;
            }
            heap[index] = (item, priority);
        }
        public T Dequeue()
        {
            T result = heap[0].Item;
            var last = heap[^1];
            heap.RemoveAt(heap.Count - 1);
            if (heap.Count == 0) return result;
            int index = 0;
            while (true)
            {
                int left = index * 2 + 1;
                if (left >= heap.Count) break;
                int right = left + 1;
                int smallest = right < heap.Count && heap[right].Priority < heap[left].Priority ? right : left;
                if (heap[smallest].Priority >= last.Priority) break;
                heap[index] = heap[smallest];
                index = smallest;
            }
            heap[index] = last;
            return result;
        }
    }
}
