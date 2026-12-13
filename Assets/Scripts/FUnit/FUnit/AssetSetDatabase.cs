using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class AssetSetDatabase<T>
	{
		private readonly global::System.Collections.Generic.List<global::FUnit.IAssetSet<T>> setList = new global::System.Collections.Generic.List<global::FUnit.IAssetSet<T>>();

		private readonly global::System.Collections.Generic.Dictionary<string, global::FUnit.IAssetSet<T>> setMap = new global::System.Collections.Generic.Dictionary<string, global::FUnit.IAssetSet<T>>();

		private readonly global::System.Collections.Generic.Dictionary<string, T> assetMap = new global::System.Collections.Generic.Dictionary<string, T>();

		public int SetCount => setList.Count;

		public global::System.Collections.Generic.IList<global::FUnit.IAssetSet<T>> Sets => setList;

		public global::System.Collections.Generic.IList<string> GetSetNames()
		{
			return new global::System.Collections.Generic.List<string>(setMap.Keys);
		}

		public bool AddSet(IAssetSet<T> newSet)
		{
			bool flag = CheckIfSetCanBeAdded(setMap, newSet);
			if (flag)
			{
				setList.Add(newSet);
				setMap.Add(newSet.GetName(), newSet);
				int assetCount = newSet.GetAssetCount();
				if (assetCount < 1)
				{
					return flag;
				}
				int num = 0;
				while (true)
				{
					assetMap[newSet.GetAssetName(num)] = newSet.GetAsset(num);
					if (num + 1 == assetCount)
					{
						break;
					}
					num++;
				}
				return flag;
			}
			return flag;
			static bool CheckIfSetCanBeAdded(global::System.Collections.Generic.IDictionary<string, global::FUnit.IAssetSet<T>> setMap, IAssetSet<T> assetSet)
			{
				if (assetSet != null)
				{
					string name = assetSet.GetName();
					bool flag2 = setMap.ContainsKey(name);
					if (flag2)
					{
						global::UnityEngine.Debug.LogError("Set already exists: " + name);
					}
					return !flag2;
				}
				return false;
			}
		}

		public IAssetSet<T> RemoveSet(string setName)
		{
			if (setMap.TryGetValue(setName, out var value))
			{
				bool flag = setList.Remove(value);
				bool flag2 = setMap.Remove(value.GetName());
				RebuildAssetMap(assetMap, setList);
				return value;
			}
			return null;
			static void RebuildAssetMap(global::System.Collections.Generic.IDictionary<string, T> assetMap, global::System.Collections.Generic.IList<global::FUnit.IAssetSet<T>> setList)
			{
				assetMap.Clear();
				int count = setList.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						IAssetSet<T> assetSet = setList[num];
						int assetCount = assetSet.GetAssetCount();
						if (assetCount >= 1)
						{
							int num2 = 0;
							while (true)
							{
								assetMap[assetSet.GetAssetName(num2)] = assetSet.GetAsset(num2);
								if (num2 + 1 == assetCount)
								{
									break;
								}
								num2++;
							}
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
			}
		}

		public IAssetSet<T> GetSet(int setIndex)
		{
			if ((uint)setIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::FUnit.IAssetSet<T>> list = setList;
				if (list.Count <= setIndex)
				{
					return null;
				}
				return list[setIndex];
			}
			return null;
		}

		public IAssetSet<T> FindSet(string setName)
		{
			IAssetSet<T> value;
			return (!setMap.TryGetValue(setName, out value)) ? null : value;
		}

		public T FindAsset(string assetName)
		{
			T value;
			return (!assetMap.TryGetValue(assetName, out value)) ? default(T) : value;
		}

		public bool HasSet(IAssetSet<T> set)
		{
			return setList.Contains(set);
		}
	}
}
