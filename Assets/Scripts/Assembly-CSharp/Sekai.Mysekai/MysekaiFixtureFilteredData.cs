using System;
using MessagePack;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MysekaiFixtureFilteredData
	{
		public enum SearchTargetType
		{
			Craft,
			Inventory,
			SiteEdit,
			LimitedCraft
		}

		[global::MessagePack.KeyAttribute("word")]
		public string Word = string.Empty;

		[global::MessagePack.KeyAttribute("tagIds")]
		public int[] TagIds = global::System.Array.Empty<int>();

		[global::MessagePack.KeyAttribute("isNotCreatedFilter")]
		public bool IsNotCreatedFilter;

		[global::MessagePack.KeyAttribute("seriesSortOrderBy")]
		public global::Sekai.SortOrderBy SeriesSortOrderBy;

		[global::MessagePack.KeyAttribute("UnCheckedCharacterIds")]
		public int[] UnCheckedCharacterIds { get; set; }

		[global::MessagePack.KeyAttribute("VirtualSingerOutSide")]
		public bool VirtualSingerOutSide { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsFilteredTag => !TagIds.IsNullOrEmpty();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsFiltered
		{
			get
			{
				if (!IsFilteredTag)
				{
					if (IsNotCreatedFilter)
					{
						return true;
					}
					return !UnCheckedCharacterIds.IsNullOrEmpty();
				}
				return true;
			}
		}

		public static MysekaiFixtureFilteredData LoadFromStorage(SearchTargetType type)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings.MysekaiFixtureFilteredData.TryGetValue(type, out var value))
			{
				return value;
			}
			bool flag = applicationLocalSettings.MysekaiFixtureFilteredData.TryAdd(type, new MysekaiFixtureFilteredData());
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			return new MysekaiFixtureFilteredData();
		}

		public static void SaveToStorage(MysekaiFixtureFilteredData filteredData, SearchTargetType type)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.MysekaiFixtureFilteredData[type] = filteredData;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		public void SetData(string word)
		{
			Word = word;
		}

		public void AddTag(int tagId)
		{
			int[] tagIds = TagIds;
			if (tagIds == null)
			{
				TagIds = global::System.Array.Empty<int>();
				tagIds = TagIds;
			}
			global::System.Array.Resize(array: ref TagIds, newSize: tagIds.Length + 1);
			int[] tagIds2 = TagIds;
			int num = tagIds2.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			tagIds2[num + -1] = tagId;
		}

		public void RemoveTag(int modelTagId)
		{
			TagIds = global::System.Array.FindAll(TagIds, (int x) => modelTagId != x);
		}

		public bool Contains(int modelTagId)
		{
			return TagIds.Any((int id) => modelTagId == id);
		}

		public void SetData(int tagId)
		{
			TagIds = new int[1] { tagId };
		}

		public void SetData(int[] tagId)
		{
			TagIds = tagId;
		}

		public void SetIsNotCreatedFilter(bool isNotCreatedFilter)
		{
			IsNotCreatedFilter = isNotCreatedFilter;
		}

		public void SetSeriesSortOrderBy(global::Sekai.SortOrderBy sortOrder)
		{
			SeriesSortOrderBy = sortOrder;
		}

		private void ResetSearchData()
		{
			Word = string.Empty;
			TagIds = global::System.Array.Empty<int>();
		}

		public void ResetData()
		{
			ResetSearchData();
			IsNotCreatedFilter = false;
		}

		public void SetUnCheckedCharacterData(int[] characterIds)
		{
			UnCheckedCharacterIds = characterIds;
		}

		public MysekaiFixtureFilteredData Clone()
		{
			MysekaiFixtureFilteredData mysekaiFixtureFilteredData = new MysekaiFixtureFilteredData();
			mysekaiFixtureFilteredData.Word = Word;
			mysekaiFixtureFilteredData.TagIds = TagIds;
			mysekaiFixtureFilteredData.IsNotCreatedFilter = IsNotCreatedFilter;
			mysekaiFixtureFilteredData.SeriesSortOrderBy = SeriesSortOrderBy;
			mysekaiFixtureFilteredData.UnCheckedCharacterIds = UnCheckedCharacterIds;
			mysekaiFixtureFilteredData.VirtualSingerOutSide = VirtualSingerOutSide;
			return mysekaiFixtureFilteredData;
		}
	}
}
