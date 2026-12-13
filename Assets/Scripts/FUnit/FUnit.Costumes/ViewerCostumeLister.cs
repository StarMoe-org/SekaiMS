using System;
using System.Collections.Generic;

namespace FUnit.Costumes
{
	public static class ViewerCostumeLister
	{
		public static global::System.Collections.Generic.IList<string> GetCostumeNames(string characterName)
		{
			return GetCostumeNames(CostumeLocationDatabase.LoadDefaultDatabase(), characterName);
		}

		public static global::System.Collections.Generic.IList<string> GetCostumeNames(CostumeLocationDatabase database, string characterName)
		{
			if (!(database == null))
			{
				if (string.IsNullOrWhiteSpace(characterName))
				{
					return global::System.Array.Empty<string>();
				}
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.OrdinalIgnoreCase);
				foreach (string costumeName in database.GetCostumeNames(characterName))
				{
					bool flag = hashSet.Add(costumeName);
				}
				foreach (string costumeName2 in global::FUnit.GamePathUtil.GetCostumeNames(characterName))
				{
					bool flag2 = hashSet.Add(costumeName2);
				}
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(hashSet);
				list.Sort(new global::FUnit.CostumeNameComparer());
				return list;
			}
			return global::System.Array.Empty<string>();
		}
	}
}
