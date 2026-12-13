using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai.ContentList
{
	public sealed class CraftContentListGetSortComparer : global::System.Collections.Generic.IComparer<global::Sekai.ApiData.MasterMysekaiBlueprint>
	{
		public int Compare(global::Sekai.ApiData.MasterMysekaiBlueprint source, global::Sekai.ApiData.MasterMysekaiBlueprint target)
		{
			int num = 0;
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = source;
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint2 = target;
			if (masterMysekaiBlueprint != null)
			{
				if (masterMysekaiBlueprint2 != null)
				{
					global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprints;
					long num2;
					if (userMysekaiBlueprints != null)
					{
						global::Sekai.ApiData.UserMysekaiBlueprint userMysekaiBlueprint = userMysekaiBlueprints.FirstOrDefault((global::Sekai.ApiData.UserMysekaiBlueprint v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint4 = source;
							return v.mysekaiBlueprintId == masterMysekaiBlueprint4.id;
						});
						if (userMysekaiBlueprint == null)
						{
							num2 = 0L;
						}
						else
						{
							long obtainedAt = userMysekaiBlueprint.obtainedAt;
							long? num3 = null;
							num2 = new long?(obtainedAt).GetValueOrDefault();
						}
					}
					else
					{
						num2 = 0L;
					}
					global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprints;
					long num4;
					if (userMysekaiBlueprints2 != null)
					{
						global::Sekai.ApiData.UserMysekaiBlueprint userMysekaiBlueprint2 = userMysekaiBlueprints2.FirstOrDefault((global::Sekai.ApiData.UserMysekaiBlueprint v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint4 = target;
							return v.mysekaiBlueprintId == masterMysekaiBlueprint4.id;
						});
						if (userMysekaiBlueprint2 == null)
						{
							num4 = 0L;
						}
						else
						{
							long obtainedAt2 = userMysekaiBlueprint2.obtainedAt;
							long? num5 = null;
							num4 = new long?(obtainedAt2).GetValueOrDefault();
						}
					}
					else
					{
						num4 = 0L;
					}
					if (num2 == num4)
					{
						int value;
						int referenceHolder = default;
						ref int reference = ref referenceHolder;
						if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(source) && global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(target))
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint3 = target;
							value = source.id;
							reference = ref masterMysekaiBlueprint3.id;
						}
						else
						{
							num = GetSortTypeDefaultOrderValue(source);
							value = GetSortTypeDefaultOrderValue(target);
							reference = ref num;
						}
						return reference.CompareTo(value);
					}
					return num2.CompareTo(num4);
				}
				return -1;
			}
			return ((masterMysekaiBlueprint2 != null) ? 1 : 0) & 1;
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			switch (sort.MysekaiCraftType)
			{
			default:
				return 0;
			case global::Sekai.MysekaiCraftType.mysekai_tool:
			{
				global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.craftTargetId);
				if (mysekaiTool == null)
				{
					break;
				}
				return mysekaiTool.seq;
			}
			case global::Sekai.MysekaiCraftType.mysekai_fixture:
			case global::Sekai.MysekaiCraftType.mysekai_canvas:
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(sort.craftTargetId);
				if (masterFixture == null)
				{
					break;
				}
				return masterFixture.id;
			}
			}
			return int.MaxValue;
		}
	}
}
