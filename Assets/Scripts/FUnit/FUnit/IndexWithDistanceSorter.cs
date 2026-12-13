using System;
using System.Collections.Generic;

namespace FUnit
{
	public class IndexWithDistanceSorter
	{
		private readonly global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> sortedItems = new global::System.Collections.Generic.List<global::FUnit.IndexWithDistance>();

		private readonly global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> unsortedItems = new global::System.Collections.Generic.List<global::FUnit.IndexWithDistance>();

		private readonly global::System.Collections.Generic.List<bool> sortedState = new global::System.Collections.Generic.List<bool>();

		public global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> UnsortedItems => unsortedItems;

		public global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> SortedItems => sortedItems;

		public void ResizeLists(int count)
		{
			global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> list = sortedItems;
			if (list.Count != count)
			{
				list.Clear();
				list.Capacity = count;
				if (count >= 1)
				{
					int num = 0;
					uint value = 0u;
					long num2 = 0L;
					while (true)
					{
						sortedItems.Add(new IndexWithDistance
						{
							index = num,
							distance = global::System.BitConverter.Int32BitsToSingle((int)value)
						});
						if ((uint)count == num2 + 1L)
						{
							break;
						}
						num++;
						value = (uint)((ulong)(num2 + 1L) >> 32);
						num2++;
					}
				}
			}
			global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> list2 = unsortedItems;
			if (list2.Count != count)
			{
				list2.Clear();
				list2.Capacity = count;
				if (count >= 1)
				{
					int num3 = 0;
					uint value2 = 0u;
					long num4 = 0L;
					while (true)
					{
						unsortedItems.Add(new IndexWithDistance
						{
							index = num3,
							distance = global::System.BitConverter.Int32BitsToSingle((int)value2)
						});
						if ((uint)count == num4 + 1L)
						{
							break;
						}
						num3++;
						value2 = (uint)((ulong)(num4 + 1L) >> 32);
						num4++;
					}
				}
			}
			global::System.Collections.Generic.List<bool> list3 = sortedState;
			if (list3.Count == count)
			{
				return;
			}
			list3.Clear();
			list3.Capacity = count;
			if (count < 1)
			{
				return;
			}
			int num5 = count;
			while (true)
			{
				sortedState.Add(item: false);
				if (num5 == 1)
				{
					break;
				}
				num5 += -1;
			}
		}

		public void SortItems()
		{
			int count = unsortedItems.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				sortedState[num] = false;
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
			if (count < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				int num3 = 0;
				int num4 = -1;
				float num5 = -10000f;
				while (true)
				{
					if (!sortedState[num3])
					{
						IndexWithDistance indexWithDistance = unsortedItems[num3];
						int num6 = ((!((num4 == -1) | (num5 < indexWithDistance.distance))) ? num4 : num3);
						num5 = ((!((num4 == -1) | (num5 < indexWithDistance.distance))) ? num5 : indexWithDistance.distance);
						num4 = num6;
					}
					if (count == num3 + 1)
					{
						break;
					}
					num3++;
				}
				global::System.Collections.Generic.List<global::FUnit.IndexWithDistance> list = unsortedItems;
				sortedItems[num2] = list[num4];
				sortedState[num4] = true;
				if (num2 + 1 == count)
				{
					break;
				}
				num2++;
			}
		}
	}
}
