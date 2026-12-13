using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Mysekai.Site;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class HarvestUtility
	{
		private const float MS_TO_S = 1000f;

		public static global::Sekai.MysekaiToolType MaterialTypeToToolType(global::Sekai.MysekaiSiteHarvestFixtureType materialType)
		{
			if ((uint)materialType < 10u)
			{
				return materialType switch
				{
					global::Sekai.MysekaiSiteHarvestFixtureType.wood => global::Sekai.MysekaiToolType.axe, 
					global::Sekai.MysekaiSiteHarvestFixtureType.mineral => global::Sekai.MysekaiToolType.pickaxe, 
					_ => global::Sekai.MysekaiToolType.none, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("materialType", materialType, null);
		}

		public static global::UnityEngine.Vector3 GetNavMeshPosition(int siteId, global::UnityEngine.Vector3 targetPosition)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			return MoveUtility.TryGetCanNavmeshTargetPosition(new global::UnityEngine.Vector3
			{
				x = positionX,
				y = positionY,
				z = positionZ
			}, targetPosition);
		}

		public static void NoticeCollectItem(MysekaiDropItemModel dropItemModel)
		{
			MysekaiResourceUtility.NoticeCollectItem(dropItemModel.ResourceType, dropItemModel.ResourceId, dropItemModel.Quantity);
		}

		public static void OnCollectDropItem(MysekaiUniqueID mysekaiUniqueID)
		{
			MysekaiDropItemModel mysekaiDropItemModel = HarvestObjectDataManager.Instance.GetMysekaiDropItemModel(mysekaiUniqueID);
			NoticeCollectItem(mysekaiDropItemModel);
			EnqueueDropItemLog(mysekaiDropItemModel);
		}

		private static void EnqueueDropItemLog(MysekaiDropItemModel dropItemModel)
		{
			GatherStackData actionData = new GatherStackData(dropItemModel.ResourceType, dropItemModel.ResourceId, dropItemModel.Hp, dropItemModel.PositionX, dropItemModel.PositionZ, dropItemModel.Seq, dropItemModel.SiteId, dropItemModel.Quantity);
			HarvestUserDataManager.Instance.EnqueueActionStack(actionData);
		}

		public static void NoticeCollectItem(global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop dropItemModel)
		{
			MysekaiResourceUtility.NoticeCollectItem(dropItemModel.resourceType, dropItemModel.resourceId, dropItemModel.quantity);
		}

		public static global::Sekai.UserEvent GetCurrentEventPoint()
		{
			global::Sekai.MasterEvent masterEvent = global::Sekai.EventUtility.GetMasterEventInSession();
			if (masterEvent != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userEventMap == null)
				{
					return null;
				}
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				global::Sekai.MasterEvent masterEvent2 = masterEvent;
				if (!instance.userEventMap.ContainsKey(masterEvent2.id))
				{
					return null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userEventMap.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserEvent> x) => masterEvent.id == x.Key).Value;
			}
			return null;
		}

		public static void SaveHarvestPoint(int playerExp, global::Sekai.UserEvent getEventExp)
		{
			global::System.Collections.Generic.List<global::Sekai.UserEvent> list = new global::System.Collections.Generic.List<global::Sekai.UserEvent>();
			global::System.Collections.Generic.List<global::Sekai.UserEventItem> list2 = new global::System.Collections.Generic.List<global::Sekai.UserEventItem>();
			if (getEventExp != null)
			{
				list.Add(getEventExp);
				(global::Sekai.MasterEventItem, int?) masterEventItem = global::Sekai.Utility.EventItemUtility.GetMasterEventItem(getEventExp.eventId);
				global::Sekai.UserEventItem userEventItemByEventIdAndCharacterId = global::Sekai.Utility.EventItemUtility.GetUserEventItemByEventIdAndCharacterId(getEventExp.eventId, masterEventItem.Item2);
				if (userEventItemByEventIdAndCharacterId != null)
				{
					list2.Add(userEventItemByEventIdAndCharacterId);
				}
			}
			if (!global::Sekai.PersistentDataUtility.Save(new MysekaiHarvestPoint(playerExp, list, list2)))
			{
				global::CP.LogUtility.LogError("SaveHarvestPoint failed");
			}
		}

		private static MysekaiHarvestPoint GetHarvestPoint()
		{
			MysekaiHarvestPoint mysekaiHarvestPoint = global::Sekai.PersistentDataUtility.Load<MysekaiHarvestPoint>();
			if (mysekaiHarvestPoint == null)
			{
				return null;
			}
			int totalExp = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.totalExp;
			global::Sekai.UserEvent currentEventPoint = GetCurrentEventPoint();
			global::Sekai.UserEventItem latestEventItem;
			if (currentEventPoint != null)
			{
				(global::Sekai.MasterEventItem, int?) masterEventItem = global::Sekai.Utility.EventItemUtility.GetMasterEventItem(currentEventPoint.eventId);
				latestEventItem = global::Sekai.Utility.EventItemUtility.GetUserEventItemByEventIdAndCharacterId(currentEventPoint.eventId, masterEventItem.Item2);
			}
			else
			{
				latestEventItem = null;
			}
			return new MysekaiHarvestPoint(userEvents: CalculatorHarvestEventPoint(currentEventPoint, mysekaiHarvestPoint.UserEvents), userEventItems: CalculatorHarvestEventItem(latestEventItem, mysekaiHarvestPoint.UserEventItems), playerExp: totalExp - mysekaiHarvestPoint.PlayerExp);
		}

		private static global::System.Collections.Generic.List<global::Sekai.UserEvent> CalculatorHarvestEventPoint(global::Sekai.UserEvent latestEvent, global::System.Collections.Generic.List<global::Sekai.UserEvent> beforeEventPoints)
		{
			global::System.Collections.Generic.List<global::Sekai.UserEvent> list = new global::System.Collections.Generic.List<global::Sekai.UserEvent>();
			global::Sekai.UserEvent userEvent = latestEvent;
			if (userEvent != null)
			{
				if (beforeEventPoints != null)
				{
					if (beforeEventPoints.Any((global::Sekai.UserEvent x) =>
					{
						global::Sekai.UserEvent userEvent4 = latestEvent;
						return x.eventId == userEvent4.eventId;
					}))
					{
						foreach (global::Sekai.UserEvent beforeEventPoint in beforeEventPoints)
						{
							global::Sekai.UserEvent userEvent2 = latestEvent;
							if (userEvent2 != null && beforeEventPoint.eventId == userEvent2.eventId)
							{
								global::Sekai.UserEvent userEvent3 = new global::Sekai.UserEvent();
								userEvent3.eventId = beforeEventPoint.eventId;
								userEvent3.eventPoint = latestEvent.eventPoint - beforeEventPoint.eventPoint;
								list.Add(userEvent3);
							}
							else
							{
								list.Add(beforeEventPoint);
							}
						}
					}
					else
					{
						userEvent = latestEvent;
						if (userEvent != null)
						{
							list.Add(userEvent);
						}
					}
				}
				else
				{
					list.Add(userEvent);
				}
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::Sekai.UserEventItem> CalculatorHarvestEventItem(global::Sekai.UserEventItem latestEventItem, global::System.Collections.Generic.List<global::Sekai.UserEventItem> beforeEventItems)
		{
			global::System.Collections.Generic.List<global::Sekai.UserEventItem> list = new global::System.Collections.Generic.List<global::Sekai.UserEventItem>();
			if (beforeEventItems != null && beforeEventItems.Any((global::Sekai.UserEventItem x) =>
			{
				global::Sekai.UserEventItem userEventItem4 = latestEventItem;
				return x.eventItemId == userEventItem4.eventItemId;
			}))
			{
				foreach (global::Sekai.UserEventItem beforeEventItem in beforeEventItems)
				{
					global::Sekai.UserEventItem userEventItem = latestEventItem;
					if (userEventItem != null && beforeEventItem.eventItemId == userEventItem.eventItemId)
					{
						global::Sekai.UserEventItem userEventItem2 = new global::Sekai.UserEventItem();
						userEventItem2.eventItemId = beforeEventItem.eventItemId;
						userEventItem2.quantity = latestEventItem.quantity - beforeEventItem.quantity;
						list.Add(userEventItem2);
					}
					else
					{
						list.Add(beforeEventItem);
					}
				}
			}
			else
			{
				global::Sekai.UserEventItem userEventItem3 = latestEventItem;
				if (userEventItem3 != null)
				{
					list.Add(userEventItem3);
				}
			}
			return list;
		}

		public static void ShowHarvestPointSummary()
		{
			MysekaiHarvestPoint harvestPoint = GetHarvestPoint();
			if (harvestPoint == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserEvent> userEvents = harvestPoint.UserEvents;
			int num;
			int eventId;
			if (userEvents != null)
			{
				int count = userEvents.Count;
				if (count + -1 < 0)
				{
					num = 0;
					eventId = 0;
				}
				else
				{
					global::Sekai.UserEvent userEvent = userEvents[count + -1];
					global::System.Collections.Generic.List<global::Sekai.UserEvent> userEvents2 = harvestPoint.UserEvents;
					num = userEvent.eventPoint;
					eventId = userEvents2[count + -1].eventId;
				}
			}
			else
			{
				num = 0;
				eventId = 0;
			}
			global::System.Collections.Generic.List<global::Sekai.UserEventItem> userEventItems = harvestPoint.UserEventItems;
			int badgeCount;
			if (userEventItems != null)
			{
				int count2 = userEventItems.Count;
				badgeCount = ((count2 + -1 >= 0) ? userEventItems[count2 + -1].quantity : 0);
			}
			else
			{
				badgeCount = 0;
			}
			bool flag = HarvestUserDataManager.Instance.WasHarvestInBreakTime();
			IfNeedShowBreakTimeNotification(flag, 0);
			if (num <= 0 && harvestPoint.PlayerExp < 1)
			{
				return;
			}
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiHarvestSummary))
			{
				global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiHarvestSummary);
			}
			global::Sekai.ScreenLayerMysekaiHarvestSummary layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHarvestSummary>(global::Sekai.MenuScreenType.MysekaiHarvestSummary);
			if (!(layerComponent == null))
			{
				layerComponent.Play(harvestPoint.PlayerExp, eventId, num, badgeCount);
				if (flag)
				{
					HarvestUserDataManager.Instance.SetHarvestInBreakTime(isInBreakTime: false);
				}
				global::Sekai.PersistentDataUtility.Delete<MysekaiHarvestPoint>();
			}
		}

		private static void IfNeedShowBreakTimeNotification(bool wasInBreakTime, int eventPoint)
		{
			if (MysekaiTutorialManager.IsTutorial && !global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.Home))
			{
				return;
			}
			if (wasInBreakTime)
			{
				if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.Home))
				{
					global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("WORD_BREAK_POINT_OVER_LIMIT"));
				}
				else
				{
					EventBreakTimeNotificationManager.Instance.ShowNoPointNotificationIfNeeded();
				}
			}
			else if (global::Sekai.EventBreakTimeUtility.IsBreakTimeOverMaxWithLocal())
			{
				EventBreakTimeNotificationManager.Instance.ShowBreakTimeNotification();
			}
		}

		public static (StaminaData staminaData, int boostStockCount) GetStaminaData(int plusValue = 0)
		{
			global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina;
			int boostStaminaStockCount = GetBoostStaminaStockCount(userMysekaiStamina.boostStamina + plusValue);
			int boostStamina = userMysekaiStamina.boostStamina;
			int normalStamina = userMysekaiStamina.normalStamina;
			int enhanceStamina = userMysekaiStamina.enhanceStamina;
			(StaminaData, int) result = default;
			result = (new StaminaData
			{
				normal = normalStamina,
				enhance = enhanceStamina,
				boost = boostStamina
			}, boostStaminaStockCount);
			return result;
		}

		public static (float normalStaminaRate, float enhanceStaminaRate, float boostStaminaRate) GetStaminaGageRate(StaminaData staminaData)
		{
			global::Sekai.ApiData.MasterMysekaiStamina masterMysekaiStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost);
			int num;
			if (masterMysekaiStamina != null)
			{
				int maxStamina = masterMysekaiStamina.maxStamina;
				num = (int)((ulong)(maxStamina * 1717986919L) >> 63) + ((int)((ulong)(maxStamina * 1717986919L) >> 34) << 2 >> 2);
			}
			else
			{
				num = 0;
			}
			global::Sekai.ApiData.MasterMysekaiStamina masterMysekaiStamina2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.normal);
			float num2 = ((masterMysekaiStamina2 == null) ? 0f : ((float)masterMysekaiStamina2.maxStamina));
			global::Sekai.ApiData.MasterMysekaiStamina masterMysekaiStamina3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.enhance);
			float num3 = ((masterMysekaiStamina3 == null) ? 0f : ((float)masterMysekaiStamina3.maxStamina));
			(float, float, float) result = default;
			float item = (float)staminaData.normal / num2;
			float item2 = (float)staminaData.enhance / num3;
			int num4 = staminaData.boost;
			int num5 = staminaData.boost;
			int num6 = num;
			int num7 = num5;
			result = (item, item2, (float)(num4 - num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			} * num) / (float)num);
			return result;
		}

		public static int GetBoostStaminaStockCount(int boostStamina)
		{
			int maxStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost).maxStamina;
			int num = boostStamina;
			int num2 = (int)((ulong)(maxStamina * 1717986919L) >> 63) + ((int)((ulong)(maxStamina * 1717986919L) >> 34) << 2 >> 2);
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
		}

		public static int GetBoostStaminaPerGauge()
		{
			int maxStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost).maxStamina;
			return (int)((ulong)(maxStamina * 1717986919L) >> 63) + ((int)((ulong)(maxStamina * 1717986919L) >> 34) << 2 >> 2);
		}

		public static float GetCurrentStaminaGageRate(StaminaData staminaData)
		{
			if (GetBoostStaminaStockCount(staminaData.boost) > 9)
			{
				return 1f;
			}
			(float, float, float) staminaGageRate = GetStaminaGageRate(staminaData);
			if (staminaData.boost > 0)
			{
				return staminaGageRate.Item3;
			}
			float result = default;
			if (staminaData.enhance <= 0)
			{
				(result, _, _) = staminaGageRate;
			}
			else
			{
				result = staminaGageRate.Item2;
			}
			return result;
		}

		public static string GetHarvestAnimationName(global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, ToolDataModel toolDataModel, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			string text = (((uint)harvestToolState <= 3u) ? (harvestToolState switch
			{
				HarvestToolState.None => "_o", 
				HarvestToolState.End => "_e", 
				HarvestToolState.Loop => "_l", 
				_ => "_s", 
			}) : "");
			string text2;
			string text3;
			if (toolDataModel == null)
			{
				text2 = "";
				text3 = "";
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = toolDataModel.MasterMysekaiTool;
				if (masterMysekaiTool == null)
				{
					throw new global::System.NullReferenceException();
				}
				text3 = ((toolDataModel.MasterMysekaiTool.MysekaiToolType != global::Sekai.MysekaiToolType.axe) ? "mov_u000_site_pickax" : "mov_u000_site_ax");
				text2 = masterMysekaiTool.toolLevel.ToString("D2");
			}
			if ((uint)mysekaiSiteHarvestFixtureType <= 9u)
			{
				switch (mysekaiSiteHarvestFixtureType)
				{
				case global::Sekai.MysekaiSiteHarvestFixtureType.birthday_plant:
					return "mov_u000_site_birthday_plant01_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.driftage:
					return "mov_u000_site_barrel01_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.toolbox:
					return "mov_u000_site_toolbox01_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.tone:
					return "mov_u000_site_listen01_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.other:
					return "mov_u000_site_pick04_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.treasure_box_transport:
				case global::Sekai.MysekaiSiteHarvestFixtureType.treasure_box_fixed:
					return "mov_u000_site_treasure01_o";
				case global::Sekai.MysekaiSiteHarvestFixtureType.plant:
					return "mov_u000_site_pick001_o";
				default:
					return text3 + text2 + text;
				}
			}
			return null;
		}

		public static float GetHarvestActionTime(ToolDataModel toolDataModel, global::Sekai.MysekaiSiteHarvestFixtureType fixtureType, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			if (toolDataModel != null && harvestToolState == HarvestToolState.Loop)
			{
				float coolTimeMicroSeconds = toolDataModel.MasterMysekaiTool.coolTimeMicroSeconds;
				if (!(coolTimeMicroSeconds <= 0f))
				{
					return coolTimeMicroSeconds / 1000f;
				}
				global::CP.LogUtility.LogError($"ツールのクールタイムが0以下になっています. coolTime:{coolTimeMicroSeconds}");
				return 1f;
			}
			return GetAnimationClipLength(GetHarvestAnimationName(fixtureType, toolDataModel, harvestToolState));
		}

		private static float GetAnimationClipLength(string animationName)
		{
			global::UnityEngine.AnimationClip animationClip = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>("mysekai/player/motion/unique", animationName);
			if (animationClip == null)
			{
				global::CP.LogUtility.LogError("アニメーションクリップのロードエラー " + animationName);
				return 0f;
			}
			return animationClip.length;
		}

		public static void CheckHarvestToolMatchLog(ToolDataModel selectTool, global::Sekai.MysekaiSiteHarvestFixtureType targetObjectType)
		{
			if ((uint)(targetObjectType + -2) >= 8u)
			{
				switch (targetObjectType)
				{
				case global::Sekai.MysekaiSiteHarvestFixtureType.wood:
					_ = selectTool?.ToolType;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException("targetObjectType", targetObjectType, null);
				case global::Sekai.MysekaiSiteHarvestFixtureType.mineral:
					_ = selectTool?.ToolType;
					break;
				}
			}
		}

		public static float GetHarvestAnimationRate(ToolDataModel toolDataModel, global::Sekai.MysekaiSiteHarvestFixtureType targetObjectType, StaminaData staminaData, HarvestToolState harvestToolState = HarvestToolState.None)
		{
			string harvestAnimationName = GetHarvestAnimationName(targetObjectType, toolDataModel, harvestToolState);
			if (string.IsNullOrEmpty(harvestAnimationName))
			{
				return 1f;
			}
			float animationClipLength = GetAnimationClipLength(harvestAnimationName);
			if (!(animationClipLength <= 0f))
			{
				float coolTimeMicroSeconds = toolDataModel.MasterMysekaiTool.coolTimeMicroSeconds;
				if (staminaData.boost >= 1)
				{
					float boostStaminaAnimationSpeed = global::Sekai.ClientConfig.Mysekai.BoostStaminaAnimationSpeed;
					float num = (coolTimeMicroSeconds / 1000f + -0.2f) / (animationClipLength * boostStaminaAnimationSpeed);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
				}
				float num6 = (animationClipLength + 0.2f) / (coolTimeMicroSeconds / 1000f);
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				return (num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8)))));
			}
			global::CP.LogUtility.LogError($"アニメーションクリップの長さが0以下になっています. animationClipLength:{animationClipLength}");
			return 1f;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask CreateDropItem(global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userMysekaiSiteHarvestResourceDrop, int siteId, global::UnityEngine.Vector3 objectPosition, global::UnityEngine.Transform siteTransform)
		{
			global::Sekai.Constants.ResourceType resourceTypeEnum = userMysekaiSiteHarvestResourceDrop.ResourceTypeEnum;
			int resourceId = userMysekaiSiteHarvestResourceDrop.resourceId;
			global::UnityEngine.GameObject dropItemPrefab = GetDropItemPrefab(resourceTypeEnum, resourceId);
			if (!global::CP.GameObjectUtility.IsNull(dropItemPrefab))
			{
				global::Sekai.MysekaiMaterialRarityType dropRarityType = GetDropRarityType(resourceTypeEnum, resourceId);
				float x = objectPosition.x;
				float z = objectPosition.z;
				global::UnityEngine.Vector3 position = siteTransform.position;
				float dropMinRange = GetDropMinRange(resourceTypeEnum, resourceId);
				float dropMaxRange = GetDropMaxRange(resourceTypeEnum, resourceId);
				float dropHeight = GetDropHeight(resourceTypeEnum, resourceId);
				float value = UnityEngine.Random.Range(0f, (float)3.141592653589793 * 2f);
				float num = UnityEngine.Random.Range(dropMinRange, dropMaxRange);
				float sine = default;
				float cosine = default;
				global::ReSekai.Decompiler.NativeImports.sincosf(value, ref sine, ref cosine);
				MysekaiUniqueID uid = new MysekaiUniqueID();
				MysekaiDropItemModel dropItemModel = new MysekaiDropItemModel(resourceType: userMysekaiSiteHarvestResourceDrop.resourceType, resourceTypeEnum: userMysekaiSiteHarvestResourceDrop.ResourceTypeEnum, resourceId: userMysekaiSiteHarvestResourceDrop.resourceId, positionX: userMysekaiSiteHarvestResourceDrop.positionX, positionZ: userMysekaiSiteHarvestResourceDrop.positionZ, uid: uid, mysekaiMaterialRarityType: dropRarityType, hp: userMysekaiSiteHarvestResourceDrop.hp, seq: userMysekaiSiteHarvestResourceDrop.seq, siteId: siteId, quantity: userMysekaiSiteHarvestResourceDrop.quantity);
				HarvestObjectDataManager.Instance.AddMysekaiDropItemModel(dropItemModel);
				MysekaiAreaDropItemView mysekaiAreaDropItemView = await CreateDropItemObject(rarityType: dropItemModel.RarityType, targetObjectPosition: objectPosition, siteTransform: siteTransform, siteId: siteId, uid: uid, createObject: dropItemPrefab, searchPosition: new global::UnityEngine.Vector3
				{
					x = x + position.x + cosine * num,
					y = dropHeight,
					z = z + position.z + sine * num
				}, isScatter: dropMaxRange > 0f);
				if (mysekaiAreaDropItemView != null)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"採取ドロップアイテム生成 {mysekaiAreaDropItemView.name} Uid:{mysekaiAreaDropItemView.UniqueId}, ResourceTypeId:{dropItemModel.ResourceType}, HP:{dropItemModel.Hp}");
				}
			}
		}

		public static global::UnityEngine.GameObject GetDropItemPrefab(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			global::Sekai.Constants.ResourceType resourceType2;
			string text2;
			string text;
			if ((uint)(resourceType + -39) <= 5u)
			{
				global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial;
				switch (resourceType + -39)
				{
				case global::Sekai.Constants.ResourceType.music_vocal:
					break;
				case global::Sekai.Constants.ResourceType.area_item:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resourceId) != null)
					{
						goto IL_0208;
					}
					resourceType2 = global::Sekai.Constants.ResourceType.mysekai_item;
					goto IL_041d;
				case global::Sekai.Constants.ResourceType.material:
					masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
					if (masterMysekaiMaterial != null)
					{
						text2 = global::Sekai.AssetBundleNames.GetHatrvestObjectBundleName(masterMysekaiMaterial.modelAssetbundleName);
						text = masterMysekaiMaterial.modelAssetbundleName;
						goto IL_04ac;
					}
					resourceType2 = global::Sekai.Constants.ResourceType.mysekai_material;
					goto IL_041d;
				case global::Sekai.Constants.ResourceType.virtual_coin:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(resourceId) != null)
					{
						goto IL_0208;
					}
					resourceType2 = global::Sekai.Constants.ResourceType.mysekai_blueprint;
					goto IL_041d;
				default:
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(resourceId) != null)
					{
						goto IL_03c7;
					}
					resourceType2 = global::Sekai.Constants.ResourceType.mysekai_fixture;
					goto IL_041d;
				case global::Sekai.Constants.ResourceType.music:
					goto IL_056a;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(resourceId) == null)
				{
					resourceType2 = global::Sekai.Constants.ResourceType.mysekai_music_record;
					goto IL_041d;
				}
				text = "mdl_site_record_common_recorddrop01";
				text2 = global::Sekai.AssetBundleNames.GetHatrvestObjectBundleName(text);
			}
			else
			{
				if (resourceType != global::Sekai.Constants.ResourceType.material)
				{
					goto IL_056a;
				}
				global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(resourceId);
				if (masterMaterial == null)
				{
					resourceType2 = global::Sekai.Constants.ResourceType.material;
					goto IL_041d;
				}
				if (masterMaterial.MaterialType != global::Sekai.MaterialType.birthday_party_delivery)
				{
					goto IL_03c7;
				}
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParties().FirstOrDefault((global::Sekai.ApiData.MasterBirthdayParty master) => master.deliveryItemMaterialId == resourceId);
				if (masterBirthdayParty != null)
				{
					text = global::Cysharp.Text.ZString.Format("mdl_site_dewdrop_birthday_dew1{0:D2}", masterBirthdayParty.gameCharacterUnitId);
					text2 = global::Sekai.AssetBundleNames.GetHatrvestObjectBundleName(text);
				}
				else
				{
					global::CP.LogUtility.LogError($"[birthday_party_delivery] ResourceId:{resourceId}のBirthdayPartyマスターデータが見つかりませんでした。");
					text2 = null;
					text = null;
				}
			}
			goto IL_04ac;
			IL_0208:
			text = "mdl_site_blueprint_common_blueprintdrop01";
			text2 = global::Sekai.AssetBundleNames.GetHatrvestObjectBundleName(text);
			goto IL_04ac;
			IL_03c7:
			text = "mdl_site_glassball_common_glassballdrop01";
			text2 = global::Sekai.AssetBundleNames.GetHatrvestObjectBundleName(text);
			goto IL_04ac;
			IL_041d:
			global::CP.LogUtility.LogError($"{resourceType2}のドロップアイテム[{resourceId}]のマスターデータが見つかりませんでした。");
			text2 = null;
			text = null;
			IL_04ac:
			if (text2.IsNullOrEmpty())
			{
				return null;
			}
			if (text.IsNullOrEmpty())
			{
				return null;
			}
			global::UnityEngine.GameObject gameObject;
			bool flag;
			try
			{
				gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(text2, text + ".prefab");
				flag = global::CP.GameObjectUtility.IsNull(gameObject);
			}
			catch (global::System.Exception)
			{
				return null;
			}
			return (!flag) ? gameObject : null;
			IL_056a:
			global::CP.LogUtility.LogError($"ドロップアイテムのタイプ[{resourceType}]は想定されていません。");
			return null;
		}

		public static float GetDropHeight(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			int value;
			if (!((uint)resourceType > 44u))
			{
				if ((((((ulong)(1L << (int)resourceType) >> 2) & 1L) << 2) | ((((ulong)(1L << (int)resourceType) >> 39) & 3L) << 39) | ((((ulong)(1L << (int)resourceType) >> 42) & 1L) << 42) | ((((ulong)(1L << (int)resourceType) >> 44) & 1L) << 44)) != 0L)
				{
					value = 0;
				}
				else
				{
					if (resourceType != global::Sekai.Constants.ResourceType.mysekai_material)
					{
						goto IL_025e;
					}
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
					if (masterMysekaiMaterial != null)
					{
						global::Sekai.MysekaiMaterialType mysekaiMaterialType = masterMysekaiMaterial.MysekaiMaterialType;
						value = (((uint)mysekaiMaterialType >= 2u) ? ((mysekaiMaterialType == global::Sekai.MysekaiMaterialType.tone) ? 1065353216 : 0) : 1045220557);
					}
					else
					{
						global::CP.LogUtility.LogError($"{(global::Sekai.Constants.ResourceType.mysekai_material)}のドロップアイテム[{resourceId}]のマスターデータが見つかりませんでした。");
						value = 0;
					}
				}
				return global::System.BitConverter.Int32BitsToSingle(value);
			}
			IL_025e:
			global::CP.LogUtility.LogError($"ドロップアイテムのタイプ[{resourceType}]は想定されていません。");
			value = 0;
			return global::System.BitConverter.Int32BitsToSingle(value);
		}

		public static float GetDropMinRange(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			int value;
			if (!((uint)resourceType > 44u))
			{
				if ((((((ulong)(1L << (int)resourceType) >> 2) & 1L) << 2) | ((((ulong)(1L << (int)resourceType) >> 39) & 3L) << 39) | ((((ulong)(1L << (int)resourceType) >> 42) & 1L) << 42) | ((((ulong)(1L << (int)resourceType) >> 44) & 1L) << 44)) != 0L)
				{
					value = 1058642330;
				}
				else
				{
					if (resourceType != global::Sekai.Constants.ResourceType.mysekai_material)
					{
						goto IL_025e;
					}
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
					if (masterMysekaiMaterial != null)
					{
						global::Sekai.MysekaiMaterialType mysekaiMaterialType = masterMysekaiMaterial.MysekaiMaterialType;
						value = (((uint)mysekaiMaterialType >= 2u) ? ((mysekaiMaterialType != global::Sekai.MysekaiMaterialType.tone) ? 1058642330 : 0) : 1060320051);
					}
					else
					{
						global::CP.LogUtility.LogError($"{(global::Sekai.Constants.ResourceType.mysekai_material)}のドロップアイテム[{resourceId}]のマスターデータが見つかりませんでした。");
						value = 1058642330;
					}
				}
				return global::System.BitConverter.Int32BitsToSingle(value);
			}
			IL_025e:
			global::CP.LogUtility.LogError($"ドロップアイテムのタイプ[{resourceType}]は想定されていません。");
			value = 1058642330;
			return global::System.BitConverter.Int32BitsToSingle(value);
		}

		public static float GetDropMaxRange(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			int value;
			if (!((uint)resourceType > 44u))
			{
				if ((((((ulong)(1L << (int)resourceType) >> 2) & 1L) << 2) | ((((ulong)(1L << (int)resourceType) >> 39) & 3L) << 39) | ((((ulong)(1L << (int)resourceType) >> 42) & 1L) << 42) | ((((ulong)(1L << (int)resourceType) >> 44) & 1L) << 44)) != 0L)
				{
					value = 1065353216;
				}
				else
				{
					if (resourceType != global::Sekai.Constants.ResourceType.mysekai_material)
					{
						goto IL_025e;
					}
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
					if (masterMysekaiMaterial != null)
					{
						global::Sekai.MysekaiMaterialType mysekaiMaterialType = masterMysekaiMaterial.MysekaiMaterialType;
						value = (((uint)mysekaiMaterialType >= 2u) ? ((mysekaiMaterialType != global::Sekai.MysekaiMaterialType.tone) ? 1065353216 : 0) : 1067030938);
					}
					else
					{
						global::CP.LogUtility.LogError($"{(global::Sekai.Constants.ResourceType.mysekai_material)}のドロップアイテム[{resourceId}]のマスターデータが見つかりませんでした。");
						value = 1065353216;
					}
				}
				return global::System.BitConverter.Int32BitsToSingle(value);
			}
			IL_025e:
			global::CP.LogUtility.LogError($"ドロップアイテムのタイプ[{resourceType}]は想定されていません。");
			value = 1065353216;
			return global::System.BitConverter.Int32BitsToSingle(value);
		}

		public static global::Sekai.MysekaiMaterialRarityType GetDropRarityType(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			if ((uint)resourceType <= 44u)
			{
				if ((((((ulong)(1L << (int)resourceType) >> 39) & 3L) << 39) | ((((ulong)(1L << (int)resourceType) >> 42) & 1L) << 42) | ((((ulong)(1L << (int)resourceType) >> 44) & 1L) << 44)) != 0L)
				{
					return global::Sekai.MysekaiMaterialRarityType.rarity_1;
				}
				switch (resourceType)
				{
				case global::Sekai.Constants.ResourceType.material:
					return (global::Sekai.MysekaiMaterialRarityType)resourceType;
				case global::Sekai.Constants.ResourceType.mysekai_material:
				{
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
					if (masterMysekaiMaterial != null)
					{
						return masterMysekaiMaterial.MysekaiMaterialRarityType;
					}
					global::CP.LogUtility.LogError($"{(global::Sekai.Constants.ResourceType.mysekai_material)}のドロップアイテム[{resourceId}]のマスターデータが見つかりませんでした。");
					return global::Sekai.MysekaiMaterialRarityType.rarity_1;
				}
				}
			}
			global::CP.LogUtility.LogError($"ドロップアイテムのタイプ[{resourceType}]は想定されていません。");
			return global::Sekai.MysekaiMaterialRarityType.rarity_1;
		}

		public static global::Cysharp.Threading.Tasks.UniTask CreateUnclaimedDropItems(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> targetResourceDrops, int objectHp, global::UnityEngine.Vector3 objectPosition, global::UnityEngine.Transform siteTransform, int siteId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>.Enumerator enumerator = targetResourceDrops.GetEnumerator();
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = null;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop current = enumerator.Current;
					if (current.MysekaiSiteHarvestResourceDropStatus == global::Sekai.MysekaiSiteHarvestResourceDropStatus.dropped && current.hp >= objectHp)
					{
						if (list == null)
						{
							list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
						}
						list.Add(CreateDropItem(current, siteId, objectPosition, siteTransform));
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.MysekaiAreaDropItemView> CreateDropItemObject(MysekaiUniqueID uid, global::UnityEngine.GameObject createObject, global::UnityEngine.Vector3 searchPosition, global::Sekai.MysekaiMaterialRarityType rarityType, bool isScatter, global::UnityEngine.Vector3 targetObjectPosition, global::UnityEngine.Transform siteTransform, int siteId)
		{
			float x = searchPosition.x;
			float z2;
			float y3;
			float x3;
			if ((global::System.BitConverter.SingleToInt32Bits(x) & 0x7FFFFFFF) != 2139095040)
			{
				float y = searchPosition.y;
				if ((global::System.BitConverter.SingleToInt32Bits(y) & 0x7FFFFFFF) != 2139095040)
				{
					float z = searchPosition.z;
					if ((global::System.BitConverter.SingleToInt32Bits(z) & 0x7FFFFFFF) != 2139095040)
					{
						global::UnityEngine.Vector3 navMeshPosition = GetNavMeshPosition(siteId, new global::UnityEngine.Vector3
						{
							x = x,
							y = y,
							z = z
						});
						float x2 = navMeshPosition.x;
						float y2 = navMeshPosition.y;
						z2 = navMeshPosition.z;
						y3 = y2;
						x3 = x2;
						goto IL_01ca;
					}
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"無効な座標が指定されました。{searchPosition}");
			x3 = searchPosition.x;
			y3 = searchPosition.y;
			z2 = searchPosition.z;
			IL_01ca:
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(createObject, global::UnityEngine.Vector3.zero, siteTransform);
			MysekaiAreaDropItemView dropItemView;
			MysekaiAreaDropItemView mysekaiAreaDropItemView;
			if (gameObject.TryGetComponent<MysekaiAreaDropItemView>(out var component))
			{
				dropItemView = component;
			}
			else
			{
				if (!gameObject.TryGetComponent<MysekaiAreaToneDropItemView>(out var component2))
				{
					global::CP.LogUtility.LogError("ドロップアイテムのコンポーネントが見つかりませんでした " + gameObject.name);
					mysekaiAreaDropItemView = null;
					return mysekaiAreaDropItemView;
				}
				dropItemView = component2;
			}
			gameObject.transform.localPosition = targetObjectPosition;
			MysekaiAreaDropItemView mysekaiAreaDropItemView2 = dropItemView;
			mysekaiAreaDropItemView2.Radius = 0f;
			mysekaiAreaDropItemView2.Init(uid);
			dropItemView.ShowRareDropEffect(rarityType);
			if (isScatter)
			{
				await dropItemView.PlayDropAnimationAsync(new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z2
				}, siteId);
			}
			mysekaiAreaDropItemView = dropItemView;
			mysekaiAreaDropItemView.Radius = 1f;
			return mysekaiAreaDropItemView;
		}

		public static void ShowLearnPhenomenaDialog(global::Sekai.ApiData.MasterMysekaiPhenomena masterPhenomena, global::System.Action OnFinished)
		{
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetMysekaiPhenomenaThumbnail(masterPhenomena.iconAssetbundleName));
			global::UnityEngine.Texture2D image = loader?.LoadResource<global::UnityEngine.Texture2D>(masterPhenomena.iconAssetbundleName);
			LearnPhenomenaSubWindowDialog learnPhenomenaSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<LearnPhenomenaSubWindowDialog>(string.Empty, () =>
			{
				if (loader != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(loader.AssetName, unloadLoadedAssets: true);
				}
				OnFinished?.Invoke();
			}, allowCloseExternal: true, global::Sekai.DialogType.LearnPhenomenaSubWindowDialog);
			if (learnPhenomenaSubWindowDialog != null)
			{
				learnPhenomenaSubWindowDialog.Setup(masterPhenomena.name, image);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowLearnPhenomenaDialog(global::Sekai.ApiData.MasterMysekaiPhenomena masterPhenomena, global::System.Threading.CancellationToken token)
		{
			bool isFinished = false;
			ShowLearnPhenomenaDialog(masterPhenomena, () =>
			{
				isFinished = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> GetTargetBeforeDrops(int siteId, int positionX, int positionZ)
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap userMysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == siteId);
			string formatMessage;
			if (userMysekaiHarvestMap != null)
			{
				if (userMysekaiHarvestMap.userMysekaiSiteHarvestFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHarvestFixture x) => x.positionX == positionX && x.positionZ == positionZ) != null)
				{
					return userMysekaiHarvestMap.userMysekaiSiteHarvestResourceDrops.Where((global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop x) => x.positionX == positionX && x.positionZ == positionZ && x.MysekaiSiteHarvestResourceDropStatus == global::Sekai.MysekaiSiteHarvestResourceDropStatus.before_drop);
				}
				formatMessage = $"targetObject[x:{positionX},z:{positionZ}] is null";
			}
			else
			{
				formatMessage = $"currentHarvestMap[mysekaiSiteId:{siteId}] is null, ";
			}
			global::CP.LogUtility.LogError(formatMessage);
			return null;
		}

		public static bool IsSustainableTool(int toolId)
		{
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(toolId);
			return toolId switch
			{
				5 => true, 
				10 => true, 
				_ => false, 
			};
		}

		public static bool IsSustainableToolLevel(int toolLevel)
		{
			return toolLevel == 5;
		}

		public static bool IsToolRequiredForHarvest(global::Sekai.MysekaiSiteHarvestFixtureType fixtureType)
		{
			if ((uint)fixtureType < 10u)
			{
				return (uint)fixtureType < 2u;
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		public static bool HasToolRequiredForHarvest(ToolDataModel selectTool, global::Sekai.MysekaiSiteHarvestFixtureType fixtureType)
		{
			if (IsToolRequiredForHarvest(fixtureType))
			{
				if (selectTool != null)
				{
					switch (fixtureType)
					{
					default:
						return false;
					case global::Sekai.MysekaiSiteHarvestFixtureType.wood:
						if (selectTool.ToolType == global::Sekai.MysekaiToolType.axe)
						{
							break;
						}
						return false;
					case global::Sekai.MysekaiSiteHarvestFixtureType.mineral:
						if (selectTool.ToolType == global::Sekai.MysekaiToolType.pickaxe)
						{
							break;
						}
						return false;
					}
					return selectTool.Durability > 0;
				}
				return false;
			}
			return true;
		}

		public static int GetLatestReleaseSiteId(int mysekaiRank)
		{
			using global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiRankRelease> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(mysekaiRank)
				where x.MysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level
				select x).GetEnumerator();
			int num = 0;
			num = 0;
			while (enumerator.MoveNext())
			{
				global::Sekai.ApiData.MasterMysekaiRankRelease current = enumerator.Current;
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(current.externalId);
				if (masterMysekaiSiteLevel != null)
				{
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
					if (masterMysekaiSite != null && masterMysekaiSite.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
					{
						num = masterMysekaiSiteLevel.mysekaiSiteId;
					}
				}
			}
			return num;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask DestroySiteAllHarvestFixtures()
		{
			HarvestSiteController[] array = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController>)global::Sekai.Mysekai.Site.SiteManager.Instance.GetSiteControllerAll()).OfType<HarvestSiteController>().ToArray();
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				HarvestSiteController[] array2 = array;
				if (num2 >= array2.Length)
				{
					break;
				}
				HarvestSiteController harvestSiteController = array2[(nint)num3];
				await harvestSiteController.DestroySiteHarvestFixturesAsync();
				harvestSiteController.TriggerHarvestRespawn();
				int num4 = num;
				num = num4 + 1;
				num2 = num4 + 1;
				num3 = (uint)(num4 + 1);
			}
			HarvestObjectDataManager.Instance.RemoveAllHarvestObjectPresenter();
			HarvestObjectDataManager.Instance.RemoveAllDropItem();
		}
	}
}
