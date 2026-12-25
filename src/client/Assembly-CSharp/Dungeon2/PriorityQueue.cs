using System.Collections.Generic;
using Game.Core.Extension;

namespace Dungeon2
{
	public class PriorityQueue<T> where T : IPriorityNode
	{
		private List<T> heap;

		public PriorityQueue()
		{
			heap = new List<T>();
		}

		public void Enqueue(T newNode)
		{
			heap.Add(newNode);
			int count = heap.Count;
			int num = count - 1;
			for (int i = 0; i < num; i++)
			{
				if (heap[i].GetPriority() > heap[num].GetPriority())
				{
					for (int num2 = num; num2 > i; num2--)
					{
						Swap(num2, num2 - 1);
					}
					break;
				}
			}
		}

		public T Dequeue()
		{
			T result = heap[0];
			heap.RemoveAt(0);
			return result;
		}

		public bool Contains(T n)
		{
			return heap.Contains(n);
		}

		public bool isEmpty()
		{
			return heap.Count == 0;
		}

		public void Remove(T n)
		{
			heap.Remove(n);
		}

		private void Swap(int a, int b)
		{
			T value = heap[a];
			heap[a] = heap[b];
			heap[b] = value;
		}

		public void Relese()
		{
			heap.Clear();
			heap = null;
		}

		public void Clear()
		{
			heap.Clear();
		}

		public override string ToString()
		{
			return IListExtension.ToString(heap);
		}
	}
}
