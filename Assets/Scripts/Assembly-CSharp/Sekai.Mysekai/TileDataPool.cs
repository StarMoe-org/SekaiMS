using System;
using System.Collections.Generic;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class TileDataPool
	{
		private const int DEFAULT_CAPACITY = 8000;

		private int _arraySize = 8000;

		public int AllocationCounter { get; set; }

		public static TileDataPool Instance { get; private set; }

		public static bool ExistInstance => Instance != null;

		public int Capacity => _arraySize + -1;

		public int ArraySize => _arraySize;

		public int TileDataCount { get; private set; }

		public int LastKey { get; set; }

		public bool[] IsKeyExistList { get; private set; } = new bool[8000];

		public MysekaiUniqueID[] UIdList { get; private set; } = new MysekaiUniqueID[8000];

		public FixtureLayoutData[] LayoutDataList { get; private set; } = new FixtureLayoutData[8000];

		public int[] FixtureIdList { get; private set; } = new int[8000];

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] JointFixtureUIDList { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[8000];

		public TileDataPool()
		{
			AllocationCounter = 0;
			Clear();
		}

		public static void CreateInstance()
		{
			TileDataPool tileDataPool = Instance;
			if (tileDataPool != null)
			{
				tileDataPool.Clear();
			}
			else
			{
				Instance = new TileDataPool();
			}
		}

		public void Dispose()
		{
			Clear();
			Instance = null;
		}

		private void Clear()
		{
			int arraySize = _arraySize;
			TileDataCount = 0;
			LastKey = 0;
			if (arraySize < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = -32;
			while (true)
			{
				bool[] array = IsKeyExistList;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num2 + 32L)] = false;
				UIdList[(nint)num] = null;
				LayoutDataList[(nint)num] = null;
				JointFixtureUIDList[(nint)num] = null;
				FixtureIdList[(nint)num] = -1;
				if (num + 1L >= _arraySize)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void SetValue(int key, MysekaiUniqueID uId, int fixtureID, FixtureLayoutData layoutData)
		{
			if ((uint)key >> 31 << 31 != 0)
			{
				return;
			}
			if (IsKeyExistList[key])
			{
				FixtureLayoutData[] array = LayoutDataList;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (layoutData != null)
				{
					if (((!array.GetType().GetElementType().IsInstanceOfType(layoutData)) ? null : layoutData) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[key] = layoutData;
				MysekaiUniqueID[] array2 = UIdList;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (uId is not null)
				{
					if (((!array2.GetType().GetElementType().IsInstanceOfType(uId)) ? null : uId) is null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[key] = uId;
					FixtureIdList[key] = fixtureID;
				}
				else
				{
					array2[key] = uId;
					FixtureIdList[key] = fixtureID;
				}
				return;
			}
			throw new global::System.Collections.Generic.KeyNotFoundException($"存在しないKeyに対して値を設定しようとしました key={key}");
		}

		public void Add(int key, MysekaiUniqueID uId, int fixturId, FixtureLayoutData layoutData)
		{
			if ((uint)key >> 31 << 31 != 0)
			{
				return;
			}
			bool[] array = IsKeyExistList;
			if (!array[key])
			{
				TileDataCount++;
				LastKey = key;
			}
			array[key] = true;
			FixtureLayoutData[] array2 = LayoutDataList;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (layoutData != null)
			{
				if (((!array2.GetType().GetElementType().IsInstanceOfType(layoutData)) ? null : layoutData) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array2[key] = layoutData;
			MysekaiUniqueID[] array3 = UIdList;
			if (array3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (uId is not null)
			{
				if (((!array3.GetType().GetElementType().IsInstanceOfType(uId)) ? null : uId) is null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array3[key] = uId;
			FixtureIdList[key] = fixturId;
			int arraySize = _arraySize;
			if (TileDataCount >= arraySize + -1)
			{
				Resize((arraySize & 0x7FFFFFFF) << 1);
			}
		}

		public void SetJointData(int key, MysekaiUniqueID uid)
		{
			if ((uint)key >> 31 << 31 != 0)
			{
				return;
			}
			if (IsKeyExistList[key])
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array = JointFixtureUIDList;
				if (array[key] == null)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>();
					if (list != null)
					{
						object obj = list;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[key] = list;
						array = JointFixtureUIDList;
					}
					else
					{
						array[key] = list;
						array = JointFixtureUIDList;
					}
				}
				array[key].Add(uid);
				return;
			}
			throw new global::System.Collections.Generic.KeyNotFoundException($"存在しないKeyに対して値を設定しようとしました key={key}");
		}

		public void AddJointData(int key, MysekaiUniqueID uid)
		{
			if ((uint)key >> 31 << 31 != 0)
			{
				return;
			}
			bool[] array = IsKeyExistList;
			if (!array[key])
			{
				TileDataCount++;
				LastKey = key;
			}
			array[key] = true;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array2 = JointFixtureUIDList;
			if (array2[key] == null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>();
				if (list != null)
				{
					object obj = list;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[key] = list;
					array2 = JointFixtureUIDList;
				}
				else
				{
					array2[key] = list;
					array2 = JointFixtureUIDList;
				}
			}
			array2[key].Add(uid);
			int arraySize = _arraySize;
			if (TileDataCount >= arraySize + -1)
			{
				Resize((arraySize & 0x7FFFFFFF) << 1);
			}
		}

		public void Delete(int key)
		{
			if ((uint)key >> 31 << 31 == 0)
			{
				bool[] array = IsKeyExistList;
				if (array[key])
				{
					TileDataCount += -1;
					array[key] = false;
					UIdList[key] = null;
					LayoutDataList[key] = null;
					FixtureIdList[key] = -1;
					JointFixtureUIDList[key] = null;
				}
			}
		}

		public void RemoveJointData(int key, MysekaiUniqueID uId)
		{
			if (IsKeyExistList[key] && !JointFixtureUIDList[key].IsNullOrEmpty())
			{
				int num = JointFixtureUIDList[key].RemoveAll((MysekaiUniqueID id) => id == uId);
				if (UIdList[key] == uId)
				{
					UIdList[key] = null;
					LayoutDataList[key] = null;
					FixtureIdList[key] = -1;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array = JointFixtureUIDList;
				if (array[key].Count <= 0)
				{
					int num2 = TileDataCount;
					bool[] array2 = IsKeyExistList;
					TileDataCount = num2 + -1;
					array2[key] = false;
					array[key] = null;
				}
			}
		}

		private void Resize(int newSize)
		{
			MysekaiUniqueID[] array = UIdList;
			int[] array2 = FixtureIdList;
			FixtureLayoutData[] array3 = LayoutDataList;
			bool[] array4 = IsKeyExistList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array5 = JointFixtureUIDList;
			UIdList = new MysekaiUniqueID[newSize];
			LayoutDataList = new FixtureLayoutData[newSize];
			FixtureIdList = new int[newSize];
			JointFixtureUIDList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[newSize];
			IsKeyExistList = new bool[newSize];
			TileDataCount = 0;
			int num = global::System.Math.Min(_arraySize, newSize);
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MysekaiUniqueID[] array6 = UIdList;
					if (array6 == null)
					{
						throw new global::System.NullReferenceException();
					}
					MysekaiUniqueID mysekaiUniqueID = array[(nint)num2];
					if (mysekaiUniqueID is not null)
					{
						object obj = mysekaiUniqueID;
						if (((!array6.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array6[(nint)num2] = mysekaiUniqueID;
					if ((uint)num2 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					FixtureLayoutData[] array7 = LayoutDataList;
					if (array7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixtureLayoutData fixtureLayoutData = array3[(nint)num2];
					if (fixtureLayoutData != null)
					{
						object obj2 = fixtureLayoutData;
						if (((!array7.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array7[(nint)num2] = fixtureLayoutData;
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int[] array8 = FixtureIdList;
					if ((uint)num2 >= (uint)array8.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array8[(nint)num2] = array2[(nint)num2];
					if ((uint)num2 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array9 = JointFixtureUIDList;
					if (array9 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> list = array5[(nint)num2];
					if (list != null)
					{
						object obj3 = list;
						if (((!array9.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array9[(nint)num2] = list;
					if ((uint)num2 >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool[] array10 = IsKeyExistList;
					if ((uint)num2 >= (uint)array10.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array10[(nint)(num3 + 32L)] = array4[(nint)(num3 + 32L)])
					{
						TileDataCount++;
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			if (num < newSize)
			{
				int num4 = 0;
				long num5 = 0L;
				while (true)
				{
					MysekaiUniqueID[] array11 = UIdList;
					if ((uint)(num + num4) >= (uint)array11.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[(nint)((num & 0x1FFFFFFFFFFFFFFFL) + (num5 & 0x1FFFFFFFFFFFFFFFL))] = null;
					FixtureLayoutData[] array12 = LayoutDataList;
					if ((uint)(num + num4) >= (uint)array12.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array12[(nint)((num & 0x1FFFFFFFFFFFFFFFL) + (num5 & 0x1FFFFFFFFFFFFFFFL))] = null;
					int[] array13 = FixtureIdList;
					if ((uint)(num + num4) >= (uint)array13.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array13[(nint)((num & 0x3FFFFFFFFFFFFFFFL) + (num5 & 0x3FFFFFFFFFFFFFFFL))] = -1;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>[] array14 = JointFixtureUIDList;
					if ((uint)(num + num4) >= (uint)array14.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array14[(nint)((num & 0x1FFFFFFFFFFFFFFFL) + (num5 & 0x1FFFFFFFFFFFFFFFL))] = null;
					bool[] array15 = IsKeyExistList;
					if ((uint)(num + num4) >= (uint)array15.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array15[(nint)(num + num5)] = false;
					if ((long)num - (long)newSize + (num5 + 1L) == 0L)
					{
						break;
					}
					num4++;
					num5++;
				}
				_arraySize = newSize;
			}
			else
			{
				_arraySize = newSize;
			}
		}

		public bool IsKeyExist(int key)
		{
			return IsKeyExistList[key];
		}

		public bool IsValueExist(int key)
		{
			return FixtureIdList[key] != -1;
		}

		public bool IsJointValueExist(int key)
		{
			return !JointFixtureUIDList[key].IsNullOrEmpty();
		}
	}
}
