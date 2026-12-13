using System;
using System.Collections.Generic;
using CP;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class GatheringActionLogToAPIConverter
	{
		private static string GetRequestKey(int id, int x, int y)
		{
			return $"{((int)id).ToString()}_{((int)x).ToString()}_{((int)y).ToString()}";
		}

		private static bool IsToolChange(global::System.Collections.Generic.Dictionary<int, int> toolDurabilityMap, HarvestStackData before, HarvestStackData current)
		{
			if (before != null)
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = current.MasterMysekaiTool;
				if (masterMysekaiTool != null)
				{
					int id = before.MasterMysekaiTool.id;
					if (id != masterMysekaiTool.id)
					{
						return true;
					}
					if (!toolDurabilityMap.ContainsKey(id))
					{
						return false;
					}
					if (toolDurabilityMap[current.MasterMysekaiTool.id] >= 1)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestApiBlukData> CreateHarvestRequests(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> harvestActions)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHarvestRequest> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHarvestRequest>();
			string text = string.Empty;
			int normalStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.normalStamina;
			int enhanceStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.enhanceStamina;
			int boostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina;
			StaminaData staminaData = default;
			staminaData = new StaminaData(normalStamina, enhanceStamina, boostStamina);
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			global::System.Collections.Generic.Dictionary<string, int> dictionary2 = new global::System.Collections.Generic.Dictionary<string, int>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData>> list2 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData>>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData>.Enumerator enumerator = harvestActions.GetEnumerator();
			int normal = staminaData.normal;
			int enhance = staminaData.enhance;
			int boost = staminaData.boost;
			global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest = null;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> list3 = null;
			int rest = boost;
			int rest2 = enhance;
			int rest3 = normal;
			HarvestStackData before = null;
			try
			{
				while (enumerator.MoveNext())
				{
					HarvestStackData current = enumerator.Current;
					HarvestObjectModel harvestObjectModel = current.HarvestObjectModel;
					global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = MysekaiUserDataUtility.GetHarvestSiteFixture(current.SiteId, posZ: harvestObjectModel.PositionZ, id: harvestObjectModel.MysekaiSiteAreaFixtureId, posX: harvestObjectModel.PositionX);
					string requestKey = GetRequestKey(userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId, userMysekaiSiteHarvestFixture.positionX, userMysekaiSiteHarvestFixture.positionZ);
					if (text != requestKey || IsToolChange(dictionary, before, current))
					{
						userMysekaiHarvestRequest = new global::Sekai.ApiData.UserMysekaiHarvestRequest();
						int siteId = current.SiteId;
						userMysekaiHarvestRequest.mysekaiToolUsed = null;
						userMysekaiHarvestRequest.mysekaiSiteId = siteId;
						global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = current.MasterMysekaiTool;
						if (masterMysekaiTool != null)
						{
							if (!dictionary.ContainsKey(masterMysekaiTool.id))
							{
								int id = current.MasterMysekaiTool.id;
								dictionary.Add(id, MysekaiUserDataUtility.GetToolDurability(id));
							}
							global::Sekai.ApiData.MysekaiToolUsed mysekaiToolUsed = new global::Sekai.ApiData.MysekaiToolUsed();
							int key = (mysekaiToolUsed.mysekaiToolId = current.MasterMysekaiTool.id);
							mysekaiToolUsed.useCount = 0;
							mysekaiToolUsed.durability = dictionary[key];
							userMysekaiHarvestRequest.mysekaiToolUsed = mysekaiToolUsed;
						}
						if (!dictionary2.ContainsKey(requestKey))
						{
							dictionary2.Add(requestKey, userMysekaiSiteHarvestFixture.hp);
						}
						global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget mysekaiSiteHarvestFixtureTarget = new global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget();
						mysekaiSiteHarvestFixtureTarget.isLastAttack = current.IsLastAttack;
						mysekaiSiteHarvestFixtureTarget.mysekaiSiteHarvestFixtureId = userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
						mysekaiSiteHarvestFixtureTarget.hp = dictionary2[requestKey];
						int positionX = userMysekaiSiteHarvestFixture.positionX;
						int positionZ = userMysekaiSiteHarvestFixture.positionZ;
						mysekaiSiteHarvestFixtureTarget.positionX = positionX;
						mysekaiSiteHarvestFixtureTarget.positionZ = positionZ;
						userMysekaiHarvestRequest.mysekaiSiteHarvestFixtureTarget = mysekaiSiteHarvestFixtureTarget;
						userMysekaiHarvestRequest.mysekaiStaminaUseds = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>();
						global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds = userMysekaiHarvestRequest.mysekaiStaminaUseds;
						global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed = new global::Sekai.ApiData.MysekaiStaminaUsed();
						mysekaiStaminaUsed.mysekaiStaminaType = global::Sekai.MysekaiStaminaType.normal.ToString();
						mysekaiStaminaUsed.rest = rest3;
						mysekaiStaminaUseds.Add(mysekaiStaminaUsed);
						global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds2 = userMysekaiHarvestRequest.mysekaiStaminaUseds;
						global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed2 = new global::Sekai.ApiData.MysekaiStaminaUsed();
						mysekaiStaminaUsed2.mysekaiStaminaType = global::Sekai.MysekaiStaminaType.enhance.ToString();
						mysekaiStaminaUsed2.rest = rest2;
						mysekaiStaminaUseds2.Add(mysekaiStaminaUsed2);
						global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds3 = userMysekaiHarvestRequest.mysekaiStaminaUseds;
						global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed3 = new global::Sekai.ApiData.MysekaiStaminaUsed();
						mysekaiStaminaUsed3.mysekaiStaminaType = global::Sekai.MysekaiStaminaType.boost.ToString();
						mysekaiStaminaUsed3.rest = rest;
						mysekaiStaminaUseds3.Add(mysekaiStaminaUsed3);
						list3 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData>();
						list.Add(userMysekaiHarvestRequest);
						list2.Add(list3);
					}
					list3.Add(current);
					global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget mysekaiSiteHarvestFixtureTarget2 = userMysekaiHarvestRequest.mysekaiSiteHarvestFixtureTarget;
					mysekaiSiteHarvestFixtureTarget2.hp = global::System.Math.Max(mysekaiSiteHarvestFixtureTarget2.hp - current.TargetObjectDamage, 0);
					dictionary2[requestKey] = userMysekaiHarvestRequest.mysekaiSiteHarvestFixtureTarget.hp;
					userMysekaiHarvestRequest.mysekaiSiteHarvestFixtureTarget.isLastAttack = current.IsLastAttack;
					global::Sekai.ApiData.MysekaiToolUsed mysekaiToolUsed2 = userMysekaiHarvestRequest.mysekaiToolUsed;
					if (mysekaiToolUsed2 != null)
					{
						int useCount = mysekaiToolUsed2.useCount;
						int durability = mysekaiToolUsed2.durability;
						mysekaiToolUsed2.useCount = useCount + 1;
						mysekaiToolUsed2.durability = durability + -1;
						global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = current.MasterMysekaiTool;
						int value;
						if (durability + -1 >= 0)
						{
							value = durability + -1;
						}
						else
						{
							int maxDurability = masterMysekaiTool2.maxDurability;
							mysekaiToolUsed2.durability = maxDurability + -1;
							value = maxDurability + -1;
						}
						dictionary[masterMysekaiTool2.id] = value;
					}
					global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed4 = userMysekaiHarvestRequest.mysekaiStaminaUseds[0];
					int rest4 = userMysekaiHarvestRequest.mysekaiStaminaUseds[0].rest;
					int normal2 = current.UseStamina.normal;
					int enhance2 = current.UseStamina.enhance;
					mysekaiStaminaUsed4.rest = global::System.Math.Max(rest4 - normal2, 0);
					userMysekaiHarvestRequest.mysekaiStaminaUseds[1].rest = global::System.Math.Max(userMysekaiHarvestRequest.mysekaiStaminaUseds[1].rest - current.UseStamina.enhance, 0);
					userMysekaiHarvestRequest.mysekaiStaminaUseds[2].rest = global::System.Math.Max(userMysekaiHarvestRequest.mysekaiStaminaUseds[2].rest - current.UseStamina.boost, 0);
					rest3 = userMysekaiHarvestRequest.mysekaiStaminaUseds[0].rest;
					rest2 = userMysekaiHarvestRequest.mysekaiStaminaUseds[1].rest;
					rest = userMysekaiHarvestRequest.mysekaiStaminaUseds[2].rest;
					text = requestKey;
					before = current;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestApiBlukData> list4 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestApiBlukData>();
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (list.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::Sekai.Api.PostUserMysekaiTutorialHarvestApi tutorialApi = new global::Sekai.Api.PostUserMysekaiTutorialHarvestApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, list[num]);
						global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> actionStacks = list2[num];
						list4.Add(new HarvestApiBlukData
						{
							tutorialApi = tutorialApi,
							actionStacks = actionStacks
						});
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
				}
				return list4;
			}
			if (list.Count < 1)
			{
				return list4;
			}
			int num2 = 0;
			while (true)
			{
				global::Sekai.Api.PostUserMysekaiHarvestApi api = new global::Sekai.Api.PostUserMysekaiHarvestApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, list[num2]);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> actionStacks2 = list2[num2];
				list4.Add(new HarvestApiBlukData
				{
					api = api,
					actionStacks = actionStacks2
				});
				if (num2 + 1 >= list.Count)
				{
					break;
				}
				num2++;
			}
			return list4;
		}

		public static global::Sekai.ApiData.UserMysekaiHarvestGatherRequest CreateGatherRequest(global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData> dropLogData)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData>.Enumerator enumerator = dropLogData.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					GatherStackData current = enumerator.Current;
					int hp = current.Hp;
					num = current.SiteId;
					global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop mysekaiSiteHarvestResourceDrop = CreateDropItemData(current.PositionX, current.PositionZ, current.Seq, hp, num);
					if (mysekaiSiteHarvestResourceDrop != null)
					{
						list.Add(mysekaiSiteHarvestResourceDrop);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::Sekai.ApiData.UserMysekaiHarvestGatherRequest userMysekaiHarvestGatherRequest = new global::Sekai.ApiData.UserMysekaiHarvestGatherRequest();
			userMysekaiHarvestGatherRequest.mysekaiSiteId = num;
			userMysekaiHarvestGatherRequest.mysekaiSiteHarvestResourceDrops = list;
			return userMysekaiHarvestGatherRequest;
		}

		private static global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop CreateDropItemData(int positionX, int positionZ, int seq, int hp, int siteId)
		{
			global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userDropItemInfo = GetUserDropItemInfo(positionX, positionZ, seq, siteId);
			global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop mysekaiSiteHarvestResourceDrop;
			if (userDropItemInfo != null)
			{
				mysekaiSiteHarvestResourceDrop = new global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop();
				mysekaiSiteHarvestResourceDrop.positionX = positionX;
				mysekaiSiteHarvestResourceDrop.positionZ = positionZ;
				mysekaiSiteHarvestResourceDrop.hp = hp;
				mysekaiSiteHarvestResourceDrop.seq = seq;
				mysekaiSiteHarvestResourceDrop.resourceId = userDropItemInfo.resourceId;
				mysekaiSiteHarvestResourceDrop.resourceType = userDropItemInfo.resourceType;
				mysekaiSiteHarvestResourceDrop.quantity = userDropItemInfo.quantity;
			}
			else
			{
				mysekaiSiteHarvestResourceDrop = null;
			}
			return mysekaiSiteHarvestResourceDrop;
		}

		private static global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop GetUserDropItemInfo(int positionX, int positionZ, int seq, int siteId)
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == siteId);
			global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userMysekaiSiteHarvestResourceDrop;
			if (userMysekaiHarvestMap != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> userMysekaiSiteHarvestResourceDrops = userMysekaiHarvestMap.userMysekaiSiteHarvestResourceDrops;
				if (userMysekaiSiteHarvestResourceDrops != null)
				{
					userMysekaiSiteHarvestResourceDrop = userMysekaiSiteHarvestResourceDrops.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop info) => info.positionX == positionX && info.positionZ == positionZ && info.seq == seq);
					if (userMysekaiSiteHarvestResourceDrop == null)
					{
						object[] array = new object[4] { siteId, positionX, positionZ, null };
						object obj = seq;
						string formatMessage;
						if (obj != null)
						{
							array[3] = obj;
							formatMessage = string.Format("なんらかの原因でドロップアイテム情報を取得出来ませんでした siteId:{0} positionX:{1} positionZ:{2} seq:{3}", array);
						}
						else
						{
							array[3] = obj;
							formatMessage = string.Format("なんらかの原因でドロップアイテム情報を取得出来ませんでした siteId:{0} positionX:{1} positionZ:{2} seq:{3}", array);
						}
						global::CP.LogUtility.LogError(formatMessage);
						userMysekaiSiteHarvestResourceDrop = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"対応するUserMysekaiHarvestMapsが見つかりません siteId:{siteId}");
					userMysekaiSiteHarvestResourceDrop = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"対応するUserMysekaiHarvestMapsが見つかりません siteId:{siteId}");
				userMysekaiSiteHarvestResourceDrop = null;
			}
			return userMysekaiSiteHarvestResourceDrop;
		}
	}
}
