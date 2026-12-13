using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public struct TileData
	{
		public static readonly TileData Null;

		private const int EMPTY_KEY = 0;

		private bool _allocate;

		private int _key;

		public MysekaiUniqueID UId
		{
			get
			{
				if (_key != 0)
				{
					return TileDataPool.Instance.UIdList[_key];
				}
				return null;
			}
		}

		public FixtureLayoutData LayoutData
		{
			get
			{
				if (_key != 0)
				{
					return TileDataPool.Instance.LayoutDataList[_key];
				}
				return null;
			}
		}

		public int FixtureId
		{
			get
			{
				if (_key != 0)
				{
					return TileDataPool.Instance.FixtureIdList[_key];
				}
				return -1;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> JointFixtureUIDs
		{
			get
			{
				if (_key != 0)
				{
					return TileDataPool.Instance.JointFixtureUIDList[_key];
				}
				return null;
			}
		}

		public GridPosition Center => LayoutData?.Center ?? GridPosition.INVALID_VALUE;

		public bool IsExists
		{
			get
			{
				if (_key != 0)
				{
					if (!TileDataPool.Instance.IsKeyExist(_key))
					{
						return false;
					}
					return TileDataPool.Instance.IsValueExist(_key);
				}
				return false;
			}
		}

		public bool IsJointExists
		{
			get
			{
				if (_key != 0)
				{
					if (!TileDataPool.Instance.IsKeyExist(_key))
					{
						return false;
					}
					return TileDataPool.Instance.IsJointValueExist(_key);
				}
				return false;
			}
		}

		public bool IsNull => !_allocate;

		public bool IsNullOrEmpty
		{
			get
			{
				if (_allocate)
				{
					return !IsExists;
				}
				return true;
			}
		}

		public bool IsNullOrJointEmpty
		{
			get
			{
				if (_allocate)
				{
					return !IsJointExists;
				}
				return true;
			}
		}

		public bool IsNotNull => _allocate;

		public void Allocate()
		{
			_allocate = true;
		}

		public void Set(MysekaiUniqueID uId, int fixtureID, FixtureLayoutData layoutData)
		{
			if (_key != 0)
			{
				try
				{
					TileDataPool.Instance.SetValue(_key, uId, fixtureID, layoutData);
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogError("TileDataPoolへのデータ上書きで例外が発生しました");
					global::CP.LogUtility.LogException(exception);
					return;
				}
			}
			if (FindEmptyKey(TileDataPool.Instance.LastKey + 1, out _key))
			{
				TileDataPool.Instance.Add(_key, uId, fixtureID, layoutData);
			}
		}

		public void SetJointData(MysekaiUniqueID uid)
		{
			if (_key != 0)
			{
				try
				{
					TileDataPool.Instance.SetJointData(_key, uid);
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogError("TileDataPoolへのデータ上書きで例外が発生しました");
					global::CP.LogUtility.LogException(exception);
					return;
				}
			}
			if (FindEmptyKey(TileDataPool.Instance.LastKey + 1, out _key))
			{
				TileDataPool.Instance.AddJointData(_key, uid);
			}
		}

		private static bool FindEmptyKey(int startKey, out int resultKey)
		{
			int num = 0;
			int num2 = startKey;
			int capacity;
			while (true)
			{
				capacity = TileDataPool.Instance.Capacity;
				if (num < capacity)
				{
					TileDataPool instance = TileDataPool.Instance;
					int arraySize = instance.ArraySize;
					if (instance.IsKeyExist((num2 >= arraySize) ? 1 : num2))
					{
						int num3 = num + 1;
						num2 = ((num2 >= arraySize) ? 1 : num2) + 1;
						num = num3;
						continue;
					}
					resultKey = ((num2 >= arraySize) ? 1 : num2);
					break;
				}
				resultKey = 0;
				global::CP.LogUtility.LogError($"TileDataの設定に失敗しました startKey={startKey} Capacity={TileDataPool.Instance.Capacity}");
				break;
			}
			return num < capacity;
		}

		public void RemoveJointData(MysekaiUniqueID uid)
		{
			if (_key != 0)
			{
				TileDataPool.Instance.RemoveJointData(_key, uid);
				if (TileDataPool.Instance.JointFixtureUIDList[_key].IsNullOrEmpty())
				{
					_key = 0;
				}
			}
		}

		public void Clear()
		{
			if (_key != 0)
			{
				TileDataPool.Instance.Delete(_key);
				_key = 0;
			}
		}
	}
}
