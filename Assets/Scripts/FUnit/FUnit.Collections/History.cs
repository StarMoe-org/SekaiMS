using System;
using System.Collections;
using System.Collections.Generic;

namespace FUnit.Collections
{
	public class History<T> : global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable
	{
		private readonly global::System.Collections.Generic.List<T> items;

		private int currentIndex;

		public int Count
		{
			get
			{
				global::System.Collections.Generic.List<T> list = items;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				return list.Count;
			}
		}

		public int MaxCount { get; private set; }

		public int CurrentIndex
		{
			get
			{
				return currentIndex;
			}
			set
			{
				currentIndex = ClampIndex(value);
			}
		}

		public T CurrentItem
		{
			get
			{
				global::System.Collections.Generic.List<T> list = items;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				return list[currentIndex];
			}
		}

		public T this[int index]
		{
			get
			{
				global::System.Collections.Generic.List<T> list = items;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				return list[index];
			}
		}

		public History(int maxCount = 1000)
		{
			MaxCount = maxCount;
			items = new global::System.Collections.Generic.List<T>();
		}

		public History(global::System.Collections.Generic.IEnumerable<T> items, int maxCount = 1000)
		{
			MaxCount = maxCount;
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(items);
			int count = list.Count;
			if (count <= maxCount)
			{
				this.items = list;
				return;
			}
			throw new global::System.ArgumentException($"Number of items {count} exceeds maxCount {maxCount}", "maxCount");
		}

		public void SetMaxCount(int newMax)
		{
			if (items.Count <= newMax)
			{
				MaxCount = newMax;
				return;
			}
			throw new global::System.ArgumentException($"Number of items {items.Count} exceeds maxCount {newMax}", "newMax");
		}

		public void ReplaceAfterCurrent(T item)
		{
			RemoveAfterCurrent();
			if (items.Count + 1 > MaxCount)
			{
				items.RemoveRange(0, 1);
			}
			items.Add(item);
			currentIndex = Count + -1;
		}

		public void ReplaceRangeAfterCurrent(global::System.Collections.Generic.IEnumerable<T> newItems)
		{
			RemoveAfterCurrent();
			global::System.Collections.Generic.List<T> list = ((newItems == null) ? new global::System.Collections.Generic.List<T>() : new global::System.Collections.Generic.List<T>(newItems));
			int count = list.Count;
			if (items.Count + count > MaxCount)
			{
				items.RemoveRange(0, count);
			}
			items.AddRange(list);
			currentIndex = Count + -1;
		}

		public void MoveBack()
		{
			currentIndex = ClampIndex(currentIndex + -1);
		}

		public void MoveForward()
		{
			currentIndex = ClampIndex(currentIndex + 1);
		}

		public void MoveToFirst()
		{
			currentIndex = 0;
		}

		public void MoveToLast()
		{
			currentIndex = global::System.Math.Max(0, Count + -1);
		}

		public void RemoveFirst(int count)
		{
			items.RemoveRange(0, count);
			currentIndex = ClampIndex(currentIndex - count);
		}

		public void RemoveAfterCurrent()
		{
			int count = Count;
			int num = currentIndex;
			if (count + ~num >= 1)
			{
				global::System.Collections.Generic.List<T> list = items;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.RemoveRange(num + 1, count + ~num);
			}
		}

		public void Clear()
		{
			items.Clear();
			currentIndex = 0;
		}

		public T Last()
		{
			T val = default;
			if (Count != 0)
			{
				return items[Count + -1];
			}
			return default;
		}

		public global::System.Collections.Generic.IEnumerator<T> GetEnumerator()
		{
			return items.GetEnumerator();
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return items.GetEnumerator();
		}

		private int ClampIndex(int index)
		{
			return global::System.Math.Max(0, global::System.Math.Min(index, Count + -1));
		}
	}
}
