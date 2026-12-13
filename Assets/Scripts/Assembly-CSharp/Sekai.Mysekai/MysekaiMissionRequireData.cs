using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class MysekaiMissionRequireData
	{
		public global::System.Collections.Generic.HashSet<int> craftTargetSpecificFixtures;

		public global::System.Collections.Generic.HashSet<int> craftTargetMainGenreFixtureAll;

		public global::System.Collections.Generic.HashSet<int> craftTargetMainGenreIds;

		public global::System.Collections.Generic.HashSet<int> craftTargetSubGenreIds;

		public global::System.Collections.Generic.HashSet<int> craftTargetTagIds;

		public global::System.Collections.Generic.HashSet<int> craftTargetTools;

		public bool craftAnyTool;

		public global::System.Collections.Generic.HashSet<int> putTargetSpecificFixtures;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> putTargetSpecificFixturesBySite;

		public global::System.Collections.Generic.HashSet<int> putTargetSpecificMainGenreIds;

		public global::System.Collections.Generic.HashSet<int> putTargetSpecificSubGenreIds;

		public global::System.Collections.Generic.HashSet<int> putTargetMainGenreIds;

		public global::System.Collections.Generic.HashSet<int> putTargetSubGenreIds;

		public global::System.Collections.Generic.HashSet<int> putTargetMainGenreFixtureAll;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> putTargetMainGenreFixtureAllBySite;

		public global::System.Collections.Generic.Dictionary<int, int> convertPutMainGenreMap;

		public bool IsCraftFixture
		{
			get
			{
				global::System.Collections.Generic.HashSet<int> hashSet = craftTargetSpecificFixtures;
				global::System.Collections.Generic.HashSet<int> hashSet2 = craftTargetMainGenreFixtureAll;
				global::System.Collections.Generic.HashSet<int> hashSet3 = craftTargetMainGenreIds;
				int count = hashSet.Count;
				return hashSet2.Count + count + hashSet3.Count > 0;
			}
		}

		public bool IsCraftTool
		{
			get
			{
				if (craftAnyTool)
				{
					return true;
				}
				return craftTargetTools.Count > 0;
			}
		}

		public MysekaiMissionRequireData()
		{
			craftTargetSpecificFixtures = new global::System.Collections.Generic.HashSet<int>();
			craftTargetMainGenreFixtureAll = new global::System.Collections.Generic.HashSet<int>();
			craftTargetTools = new global::System.Collections.Generic.HashSet<int>();
			craftTargetMainGenreIds = new global::System.Collections.Generic.HashSet<int>();
			craftTargetSubGenreIds = new global::System.Collections.Generic.HashSet<int>();
			craftTargetTagIds = new global::System.Collections.Generic.HashSet<int>();
			putTargetSpecificFixtures = new global::System.Collections.Generic.HashSet<int>();
			putTargetSpecificFixturesBySite = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>>();
			putTargetMainGenreIds = new global::System.Collections.Generic.HashSet<int>();
			putTargetSubGenreIds = new global::System.Collections.Generic.HashSet<int>();
			putTargetMainGenreFixtureAll = new global::System.Collections.Generic.HashSet<int>();
			putTargetMainGenreFixtureAllBySite = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>>();
			putTargetSpecificMainGenreIds = new global::System.Collections.Generic.HashSet<int>();
			putTargetSpecificSubGenreIds = new global::System.Collections.Generic.HashSet<int>();
			convertPutMainGenreMap = new global::System.Collections.Generic.Dictionary<int, int>();
		}

		public void Reset()
		{
			craftTargetSpecificFixtures.Clear();
			craftTargetMainGenreFixtureAll.Clear();
			craftTargetTools.Clear();
			craftTargetMainGenreIds.Clear();
			craftTargetSubGenreIds.Clear();
			craftTargetTagIds.Clear();
			global::System.Collections.Generic.HashSet<int> hashSet = putTargetSpecificFixtures;
			craftAnyTool = false;
			hashSet.Clear();
			putTargetMainGenreIds.Clear();
			putTargetSubGenreIds.Clear();
			putTargetSpecificFixturesBySite.Clear();
			putTargetMainGenreFixtureAll.Clear();
			putTargetMainGenreFixtureAllBySite.Clear();
			putTargetSpecificMainGenreIds.Clear();
			putTargetSpecificSubGenreIds.Clear();
			convertPutMainGenreMap.Clear();
		}

		public bool IsMissionCraftFixture(global::Sekai.ApiData.MasterMysekaiFixture fixture)
		{
			if (fixture != null)
			{
				if (craftTargetSpecificFixtures.Contains(fixture.id))
				{
					return fixture != null;
				}
				return craftTargetMainGenreFixtureAll.Contains(fixture.mysekaiFixtureMainGenreId);
			}
			return fixture != null;
		}

		public bool IsMissionCraftMainGenre(int meinGenreId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = craftTargetMainGenreIds;
			if (meinGenreId == 1)
			{
				if (hashSet.Count > 0)
				{
					return true;
				}
				if (craftTargetMainGenreFixtureAll.Count >= 1)
				{
					return true;
				}
			}
			if (hashSet.Contains(meinGenreId))
			{
				return true;
			}
			return craftTargetMainGenreFixtureAll.Contains(meinGenreId);
		}

		public bool IsMissionCraftSubGenre(int meinGenreId, int subGenreId)
		{
			if (!craftTargetMainGenreFixtureAll.Contains(meinGenreId))
			{
				if (IsMissionCraftMainGenre(meinGenreId))
				{
					if (craftTargetSubGenreIds.Contains(subGenreId))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public bool IsMissionPutFixture(global::Sekai.ApiData.MasterMysekaiFixture fixture, int siteId)
		{
			if (fixture != null)
			{
				if (!putTargetSpecificFixtures.Contains(fixture.id))
				{
					if (putTargetSpecificFixturesBySite.ContainsKey(siteId) && putTargetSpecificFixturesBySite[siteId].Contains(fixture.id))
					{
						return true;
					}
					if (putTargetMainGenreFixtureAll.Contains(fixture.mysekaiFixtureMainGenreId))
					{
						return true;
					}
					if (!putTargetMainGenreFixtureAllBySite.ContainsKey(siteId))
					{
						return false;
					}
					if (putTargetMainGenreFixtureAllBySite[siteId].Contains(fixture.mysekaiFixtureMainGenreId))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public bool IsMissionPutMainGenre(int mainGenreId)
		{
			if (!putTargetMainGenreFixtureAll.Contains(mainGenreId))
			{
				if (putTargetMainGenreIds.Contains(mainGenreId))
				{
					return true;
				}
				return putTargetSpecificMainGenreIds.Contains(mainGenreId);
			}
			return true;
		}

		public bool IsMissionPutSubGenre(int mainGenreId, int subGenreId)
		{
			if (!putTargetMainGenreFixtureAll.Contains(mainGenreId))
			{
				if (IsMissionPutMainGenre(mainGenreId) && putTargetSubGenreIds.Contains(subGenreId))
				{
					return true;
				}
				if (IsMissionPutMainGenre(mainGenreId))
				{
					if (!putTargetSpecificSubGenreIds.Contains(subGenreId))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public bool IsMissionPutMainGenre(int mainGenreId, int siteId)
		{
			if (!putTargetMainGenreFixtureAll.Contains(mainGenreId))
			{
				if (putTargetMainGenreFixtureAllBySite.ContainsKey(siteId))
				{
					if (putTargetMainGenreFixtureAllBySite[siteId].Contains(mainGenreId))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public bool IsPutFloor(int siteId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = putTargetSpecificFixtures;
			if (hashSet.Count >= 1)
			{
				foreach (int item in hashSet)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item);
					if (masterFixture.SettableLayoutType != global::Sekai.MysekaiSettableLayoutType.floor || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			if (putTargetSpecificFixturesBySite.Count >= 1 && putTargetSpecificFixturesBySite.ContainsKey(siteId))
			{
				foreach (int item2 in putTargetSpecificFixturesBySite[siteId])
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item2);
					if (masterFixture2.SettableLayoutType != global::Sekai.MysekaiSettableLayoutType.floor || masterFixture2.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.fence || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture2.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases;
			if (userMysekaiCanvases.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = userMysekaiCanvases[(nint)num];
					if (userMysekaiCanvas.quantity >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiCanvas.mysekaiFixtureId);
						if (masterFixture3.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor && IsMissionPutMainGenre(masterFixture3.mysekaiFixtureMainGenreId, siteId) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining) > 0)
						{
							return true;
						}
					}
					if (num2 + 1 >= userMysekaiCanvases.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
			if (userMysekaiFixtures.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num3];
					if (userMysekaiFixture.quantity >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId);
						if (masterFixture4 != null && masterFixture4.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.floor && IsMissionPutMainGenre(masterFixture4.mysekaiFixtureMainGenreId, siteId) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture4.id) > 0)
						{
							return true;
						}
					}
					if (num4 + 1 >= userMysekaiFixtures.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				return false;
			}
			return false;
		}

		public bool IsPutWall(int siteId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = putTargetSpecificFixtures;
			if (hashSet.Count >= 1)
			{
				foreach (int item in hashSet)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item);
					if (masterFixture.SettableLayoutType != global::Sekai.MysekaiSettableLayoutType.wall || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			if (putTargetSpecificFixturesBySite.Count >= 1 && putTargetSpecificFixturesBySite.ContainsKey(siteId))
			{
				foreach (int item2 in putTargetSpecificFixturesBySite[siteId])
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item2);
					if (masterFixture2.SettableLayoutType != global::Sekai.MysekaiSettableLayoutType.wall || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture2.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases;
			if (userMysekaiCanvases.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = userMysekaiCanvases[(nint)num];
					if (userMysekaiCanvas.quantity >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiCanvas.mysekaiFixtureId);
						if (masterFixture3.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall && IsMissionPutMainGenre(masterFixture3.mysekaiFixtureMainGenreId, siteId) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining) > 0)
						{
							return true;
						}
					}
					if (num2 + 1 >= userMysekaiCanvases.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
			if (userMysekaiFixtures.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num3];
					if (userMysekaiFixture.quantity >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId);
						if (masterFixture4.SettableLayoutType == global::Sekai.MysekaiSettableLayoutType.wall && IsMissionPutMainGenre(masterFixture4.mysekaiFixtureMainGenreId, siteId) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture4.id) > 0)
						{
							return true;
						}
					}
					if (num4 + 1 >= userMysekaiFixtures.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				return false;
			}
			return false;
		}

		public bool IsPutGround(int siteId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = putTargetSpecificFixtures;
			if (hashSet.Count >= 1)
			{
				foreach (int item in hashSet)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item);
					if ((uint)(masterFixture.FixtureHandleType + -1) >= 2u || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			if (putTargetSpecificFixturesBySite.Count >= 1 && putTargetSpecificFixturesBySite.ContainsKey(siteId))
			{
				foreach (int item2 in putTargetSpecificFixturesBySite[siteId])
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item2);
					if ((uint)(masterFixture2.FixtureHandleType + -1) >= 2u || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture2.id) < 1)
					{
						continue;
					}
					return true;
				}
			}
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
			if (userMysekaiFixtures.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num];
					if (userMysekaiFixture.quantity >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId);
						if (masterFixture3 != null && IsMissionPutMainGenre(masterFixture3.mysekaiFixtureMainGenreId, siteId) && (uint)(masterFixture3.FixtureHandleType + -1) <= 1u && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterFixture3.id) > 0)
						{
							return true;
						}
					}
					if (num2 + 1 >= userMysekaiFixtures.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return false;
			}
			return false;
		}
	}
}
