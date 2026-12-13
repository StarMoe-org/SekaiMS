using System;
using System.Collections.Generic;

namespace XLua
{
	public class ObjectPool
	{
		private struct Slot
		{
			public int next;

			public object obj;

			public Slot(int next, object obj)
			{
				this.next = next;
				this.obj = obj;
			}
		}

		private const int LIST_END = -1;

		private const int ALLOCED = -2;

		private Slot[] list = new Slot[512];

		private int freelist = -1;

		private int count;

		public object this[int i]
		{
			get
			{
				if ((uint)i >> 31 << 31 == 0)
				{
					if (count <= i)
					{
						return null;
					}
					return list[i].obj;
				}
				return null;
			}
		}

		public void Clear()
		{
			freelist = -1;
			count = 0;
			list = new Slot[512];
		}

		private void extend_capacity()
		{
			Slot[] array = new Slot[(list.Length & 0x7FFFFFFF) << 1];
			Slot[] array2 = list;
			long num = 2L;
			while (true)
			{
				int num2 = array2.Length;
				if (num + -2L >= num2)
				{
					break;
				}
				if ((uint)(num + -2L) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + -2L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num + -2L)] = array2[(nint)(num + -2L)];
				array2 = list;
				num++;
			}
			list = array;
		}

		public int Add(object obj)
		{
			int num = freelist;
			if (num != -1)
			{
				list[num].obj = obj;
				Slot[] array = list;
				freelist = array[num].next;
				array[num].next = -2;
			}
			else
			{
				Slot[] array2 = list;
				num = count;
				long num2;
				if (num != array2.Length)
				{
					num2 = (uint)num;
				}
				else
				{
					extend_capacity();
					num = count;
					array2 = list;
					num2 = (uint)num;
				}
				array2[(nint)num2] = new Slot
				{
					next = -2,
					obj = obj
				};
				count = num + 1;
			}
			return num;
		}

		public bool TryGetValue(int index, out object obj)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (count <= index)
				{
					obj = null;
					return false;
				}
				Slot[] array = list;
				if (array[index].next != -2)
				{
					obj = null;
					return false;
				}
				obj = array[index].obj;
				return true;
			}
			obj = null;
			return false;
		}

		public object Get(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (count <= index)
				{
					return null;
				}
				return list[index].obj;
			}
			return null;
		}

		public object Remove(int index)
		{
			object result;
			if ((uint)index >> 31 << 31 == 0)
			{
				if (count <= index)
				{
					result = null;
				}
				else
				{
					Slot[] array = list;
					if (array[index].next != -2)
					{
						result = null;
					}
					else
					{
						result = array[index].obj;
						array[index].obj = null;
						Slot[] array2 = list;
						int next = freelist;
						array2[index].next = next;
						freelist = index;
					}
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public object Replace(int index, object o)
		{
			object result;
			if ((uint)index >> 31 << 31 == 0)
			{
				if (count <= index)
				{
					result = null;
				}
				else
				{
					Slot[] array = list;
					result = array[index].obj;
					array[index].obj = o;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public int Check(int check_pos, int max_check, global::System.Func<object, bool> checker, global::System.Collections.Generic.Dictionary<object, int> reverse_map)
		{
			int num = count;
			if (num != 0)
			{
				int num2 = 0;
				int num3 = check_pos;
				while (true)
				{
					int num4 = global::System.Math.Min(max_check, num);
					int num5 = count;
					if (num2 >= num4)
					{
						int num6 = num3;
						int num7 = num3;
						int num8 = num5;
						int num9 = num7;
						return num6 - num8 switch
						{
							0 => 0, 
							-1 => -num9, 
							_ => num9 / num8, 
						} * num5;
					}
					Slot[] array = list;
					int num10 = array.Length;
					int num11 = num3;
					int num12 = num3;
					int num13 = num5;
					int num14 = num12;
					if ((uint)(num11 - num13 switch
					{
						0 => 0, 
						-1 => -num14, 
						_ => num14 / num13, 
					} * num5) >= (uint)num10)
					{
						break;
					}
					int num15 = num3;
					int num16 = num3;
					int num17 = num5;
					int num18 = num16;
					if (array[num15 - num17 switch
					{
						0 => 0, 
						-1 => -num18, 
						_ => num18 / num17, 
					} * num5].next == -2)
					{
						int num19 = num3;
						int num20 = num3;
						int num21 = num5;
						int num22 = num20;
						object obj = array[num19 - num21 switch
						{
							0 => 0, 
							-1 => -num22, 
							_ => num22 / num21, 
						} * num5].obj;
						if (obj != null && !checker(obj))
						{
							int num23 = num3;
							int num24 = num3;
							int num25 = num5;
							int num26 = num24;
							object key = Replace(num23 - num25 switch
							{
								0 => 0, 
								-1 => -num26, 
								_ => num26 / num25, 
							} * num5, null);
							if (reverse_map.TryGetValue(key, out var value))
							{
								int num27 = value;
								int num28 = num3;
								int num29 = num3;
								int num30 = num5;
								int num31 = num29;
								if (num27 == num28 - num30 switch
								{
									0 => 0, 
									-1 => -num31, 
									_ => num31 / num30, 
								} * num5)
								{
									bool flag = reverse_map.Remove(key);
								}
							}
						}
					}
					num = count;
					int num32 = num2 + 1;
					int num33 = num3;
					int num34 = num3;
					int num35 = num5;
					int num36 = num34;
					num3 = num33 - num35 switch
					{
						0 => 0, 
						-1 => -num36, 
						_ => num36 / num35, 
					} * num5 + 1;
					num2 = num32;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return 0;
		}
	}
}
