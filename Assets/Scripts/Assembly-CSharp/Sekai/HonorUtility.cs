using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorUtility
	{
		public struct HonorCustomizeSelect
		{
			public int honorId;

			public int level;

			public int honorBackgroundId;

			public int honorWordId;

			public bool isFullSize;
		}

		public class HonorGroupData
		{
			private ViewData mainViewData;

			private global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> honors;

			private HonorSlot _groupEquipSlot;

			public global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> Honors => honors;

			public HonorSlot GroupEquipSlot => _groupEquipSlot;

			public ViewData MainViewData
			{
				get
				{
					ViewData viewData;
					if (mainViewData == null)
					{
						bool isNothing = honors[0].IsNothing;
						global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = honors;
						if (!isNothing)
						{
							bool flag = list.Any((ViewData x) => x.UserData != null || x.BondsUserData != null);
							global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list2 = honors;
							if (flag)
							{
								foreach (ViewData item in list2)
								{
									if (item.UserData == null && item.BondsUserData == null)
									{
										break;
									}
									HonorSlot equipSlot = item.EquipSlot;
									mainViewData = item;
									if (equipSlot == HonorSlot.none)
									{
										continue;
									}
									break;
								}
								viewData = mainViewData;
								if (viewData != null)
								{
									goto IL_0278;
								}
								list2 = honors;
							}
							mainViewData = list2[0];
							viewData = mainViewData;
							goto IL_0278;
						}
						mainViewData = list[0];
					}
					return mainViewData;
					IL_0278:
					global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> source;
					global::System.Func<global::Sekai.HonorUtility.ViewData, int> keySelector;
					switch (viewData.HonorType)
					{
					default:
						return mainViewData;
					case HonorType.normal:
						source = honors;
						keySelector = (ViewData x) => (int)x.GetHonorRarity();
						break;
					case HonorType.bonds:
						source = honors;
						keySelector = (ViewData x) => (int)x.BondsMasterData.Rarity;
						break;
					}
					honors = source.OrderBy(keySelector).ToList();
					return mainViewData;
				}
			}

			public HonorGroupData()
			{
				mainViewData = null;
				honors = new global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData>();
				_groupEquipSlot = HonorSlot.none;
			}

			public void AddHonor(ViewData honor)
			{
				honors.Add(honor);
				HonorSlot equipSlot = honor.EquipSlot;
				if (equipSlot != HonorSlot.none)
				{
					_groupEquipSlot = equipSlot;
				}
			}
		}

		public class ViewData
		{
			public enum HonorKind
			{
				Normal,
				Bonds
			}

			public HonorType HonorType;

			public MasterHonor MasterData { get; }

			public MasterBondsHonor BondsMasterData { get; }

			public HonorSlot EquipSlot { get; set; }

			public MasterHonorGroup HonorGroup { get; }

			public UserHonor UserData { get; }

			public UserHonorMission[] UserHonorMissions { get; }

			public UserBondsHonor BondsUserData { get; }

			public bool IsNothing { get; set; }

			public long SortKeyObtainedAt { get; set; }

			public long SortKeyBonus { get; set; }

			public int HonorBackgroundId { get; set; }

			public int HonorWordId { get; set; }

			public ViewData()
			{
			}

			public ViewData(MasterHonor master, UserHonor userHonor = null)
			{
				MasterData = master;
				HonorType = HonorType.normal;
				UserData = ((userHonor == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonor(MasterData.id) : userHonor);
				UserHonorMissions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray();
				UserHonor userHonor2 = UserData;
				if (userHonor2 != null)
				{
					long obtainedAt = userHonor2.obtainedAt;
					MasterHonor masterHonor = MasterData;
					SortKeyObtainedAt = obtainedAt;
					SortKeyBonus = masterHonor.GetBonus(userHonor2.level);
					global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> userProfileHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors;
					EquipSlot = HonorSlot.none;
					if (userProfileHonors != null)
					{
						userProfileHonors.Sort((UserProfileHonor a, UserProfileHonor b) => a.seq - b.seq);
						int num = userProfileHonors.FindIndex((UserProfileHonor x) =>
						{
							MasterHonor masterHonor3 = MasterData;
							return x.honorId == masterHonor3.id;
						});
						if ((uint)num >> 31 << 31 != 0)
						{
							EquipSlot = HonorSlot.none;
						}
						else
						{
							EquipSlot = (HonorSlot)userProfileHonors[num].seq;
						}
					}
				}
				else
				{
					MasterHonor masterHonor2 = MasterData;
					SortKeyObtainedAt = masterHonor2.seq;
					SortKeyBonus = masterHonor2.GetBonus(1);
					EquipSlot = HonorSlot.none;
				}
				if (MasterData != null)
				{
					HonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(MasterData.groupId);
				}
				else
				{
					HonorGroup = null;
				}
			}

			public ViewData(MasterBondsHonor master, UserBondsHonor userHonor = null)
			{
				BondsMasterData = master;
				HonorType = HonorType.bonds;
				BondsUserData = ((userHonor == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(master.id) : userHonor);
				UserHonorMissions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray();
				UserBondsHonor userBondsHonor = BondsUserData;
				if (userBondsHonor != null)
				{
					long obtainedAt = userBondsHonor.obtainedAt;
					MasterBondsHonor masterBondsHonor = BondsMasterData;
					SortKeyObtainedAt = obtainedAt;
					SortKeyBonus = masterBondsHonor.seq;
					global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> userProfileHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors;
					EquipSlot = HonorSlot.none;
					if (userProfileHonors == null)
					{
						return;
					}
					userProfileHonors.Sort((UserProfileHonor a, UserProfileHonor b) => a.seq - b.seq);
					int num = userProfileHonors.FindIndex((UserProfileHonor x) =>
					{
						if (x.profileHonorType == HonorType.bonds.ToString())
						{
							MasterBondsHonor masterBondsHonor2 = BondsMasterData;
							return x.honorId == masterBondsHonor2.id;
						}
						return false;
					});
					if ((uint)num >> 31 << 31 != 0)
					{
						EquipSlot = HonorSlot.none;
					}
					else
					{
						EquipSlot = (HonorSlot)userProfileHonors[num].seq;
					}
				}
				else
				{
					SortKeyObtainedAt = BondsMasterData.seq;
					SortKeyBonus = 0L;
					EquipSlot = HonorSlot.none;
				}
			}

			public HonorRarity GetHonorRarity()
			{
				HonorRarity? rarity = MasterData.Rarity;
				MasterHonor masterHonor = MasterData;
				if (rarity.HasValue)
				{
					return masterHonor.Rarity.Value;
				}
				return ImprovedLinq.First(masterHonor.levels, (UserData == null) ? ((global::System.Func<global::Sekai.MasterHonorLevel, bool>)((MasterHonorLevel x) => x.level == 1)) : ((global::System.Func<global::Sekai.MasterHonorLevel, bool>)((MasterHonorLevel x) =>
				{
					UserHonor userHonor = UserData;
					return x.level == userHonor.level;
				}))).HonorRarity;
			}
		}

		private const float SCALE_FACTOR_S = 0.7f;

		private const float SCALE_FACTOR_M = 0.8f;

		private const float SCALE_FACTOR_L = 1f;

		private const float SCALE_FACTOR_LL = 1.2f;

		private const float SCALE_FACTOR_BONDS_S = 0.77f;

		private const float POSITION_FACTOR_BONDS_S = 5f;

		private const float POSITION_FACTOR_BONDS_L = 30f;

		private const float MAIN_RANK_IMAGE_DEFAULT_WIDTH = 150f;

		private const float SUB_RANK_IMAGE_DEFAULT_WIDTH = 120f;

		private static readonly global::UnityEngine.Vector2 VIEW_SIZE_MAIN = new global::UnityEngine.Vector2
		{
			x = 380f,
			y = 80f
		};

		private static readonly global::UnityEngine.Vector2 VIEW_SIZE_SUB = new global::UnityEngine.Vector2
		{
			x = 180f,
			y = 80f
		};

		public static readonly global::UnityEngine.Color COLOR_DISABLE = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		private const string HONOR_IMAGE_PATH = "UI/UIParts/Honor/UIPartsHonorImage";

		private const string BONDS_HONOR_IMAGE_PATH = "UI/UIParts/Honor/UIPartsBondsHonorImage";

		private const string HONOR_IMAGE_NOTHING_PATH = "UI/UIParts/Honor/UIPartsHonorImageNothing";

		private const string HONOR_WORD_IMAGE_PATH = "UI/UIParts/Honor/UIPartsBondsHonorWordImage";

		private const string RANK_LIVEHONOR_IMAGE_PATH = "UI/UIParts/Honor/UIPartsRankLiveHonorImage";

		public static MasterHonor GetMasterHonor(int honorId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honorId);
		}

		public static MasterHonorGroup GetMasterHonorGroup(int honorGroupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(honorGroupId);
		}

		public static global::UnityEngine.Vector2 GetSlotSize(HonorSlot slotType)
		{
			float x;
			float y;
			if (slotType == HonorSlot.main)
			{
				x = VIEW_SIZE_MAIN.x;
				y = VIEW_SIZE_MAIN.y;
			}
			else if ((uint)slotType >> 1 << 1 == 2)
			{
				x = VIEW_SIZE_SUB.x;
				y = VIEW_SIZE_SUB.y;
			}
			else
			{
				x = VIEW_SIZE_MAIN.x;
				y = VIEW_SIZE_MAIN.y;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public static float GetScaleFactorValue(UIPartsHonorImage.Size sizeType)
		{
			if ((uint)sizeType <= 3u)
			{
				return sizeType switch
				{
					UIPartsHonorImage.Size.S => 0.7f, 
					UIPartsHonorImage.Size.M => 0.8f, 
					UIPartsHonorImage.Size.L => 1f, 
					_ => 1.2f, 
				};
			}
			return 1f;
		}

		public static float GetSceleFactorBondsValue(HonorSlot slotType)
		{
			if ((uint)slotType >= 2u)
			{
				return ((uint)slotType >> 1 << 1 != 2) ? 1f : 0.77f;
			}
			return 1f;
		}

		public static float GetPositionFactorBondsValue(HonorSlot slotType)
		{
			if ((uint)slotType >= 2u)
			{
				return ((uint)slotType >> 1 << 1 != 2) ? 30f : 5f;
			}
			return 30f;
		}

		public static string GetFrameSpriteName(HonorRarity rarity, HonorSlot slotType)
		{
			string empty = string.Empty;
			string format = (((uint)rarity <= 3u) ? (rarity switch
			{
				HonorRarity.highest => "frame_degree_{0}_4", 
				HonorRarity.high => "frame_degree_{0}_3", 
				HonorRarity.middle => "frame_degree_{0}_2", 
				_ => "frame_degree_{0}_1", 
			}) : empty);
			string arg;
			if ((uint)(slotType + -2) < 2u)
			{
				arg = "s";
			}
			else
			{
				if (slotType != HonorSlot.main)
				{
					return empty;
				}
				arg = "m";
			}
			return string.Format(format, arg);
		}

		public static string GetUniqueLevelTextureName(HonorRarity rarity)
		{
			return ((uint)rarity >= 4u) ? string.Empty : (rarity switch
			{
				HonorRarity.low => "frame_degree_level_1", 
				HonorRarity.middle => "frame_degree_level_2", 
				HonorRarity.high => "frame_degree_level_3", 
				_ => "frame_degree_level_4", 
			});
		}

		public static void UpdateRankView(ref global::Sekai.UI.CustomRawImage target, AssetBundleLoader loader, HonorSlot slot)
		{
			if ((uint)(slot + -2) >= 2u)
			{
				switch (slot)
				{
				case HonorSlot.none:
					target.texture = null;
					break;
				case HonorSlot.main:
				{
					target.texture = loader.LoadResource<global::UnityEngine.Texture>("rank_main.png");
					target.SetNativeSize();
					global::UnityEngine.Rect rect = target.rectTransform.rect;
					global::Sekai.UI.CustomRawImage customRawImage = target;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					global::UnityEngine.RectTransform rectTransform = customRawImage.rectTransform;
					float num = global::System.Math.Abs(150f - rect.width);
					float num2 = global::System.Math.Abs(rect.width);
					float num3 = 150f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					float num12;
					if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
					{
						float num7 = global::System.Math.Abs(rect.width);
						float num8 = 150f;
						float num9 = num7;
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
					}
					else
					{
						num12 = epsilon * 8f;
					}
					int num13 = ((num < num12) ? 1117126656 : 0);
					int value = 0;
					int value2 = num13;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = global::System.BitConverter.Int32BitsToSingle(value2),
						y = global::System.BitConverter.Int32BitsToSingle(value)
					};
					break;
				}
				}
			}
			else
			{
				target.texture = loader.LoadResource<global::UnityEngine.Texture>("rank_sub.png");
				target.SetNativeSize();
				global::UnityEngine.Rect rect2 = target.rectTransform.rect;
				global::Sekai.UI.CustomRawImage customRawImage2 = target;
				float epsilon2 = global::UnityEngine.Mathf.Epsilon;
				global::UnityEngine.RectTransform rectTransform = customRawImage2.rectTransform;
				float num14 = global::System.Math.Abs(120f - rect2.width);
				float num15 = global::System.Math.Abs(rect2.width);
				float num16 = 120f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				float num25;
				if (((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17)))))) * 1E-06f > epsilon2 * 8f)
				{
					float num20 = global::System.Math.Abs(rect2.width);
					float num21 = 120f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22)))))) * 1E-06f;
				}
				else
				{
					num25 = epsilon2 * 8f;
				}
				int value = ((num14 < num25) ? (-1045954560) : 0);
				int value2 = 0;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = global::System.BitConverter.Int32BitsToSingle(value2),
					y = global::System.BitConverter.Int32BitsToSingle(value)
				};
			}
			target.gameObject.gameObject.SetActive(target.texture != null);
		}

		[global::System.ObsoleteAttribute("Please use HonorUtility.Instantiate function")]
		public static UIPartsHonorImage CreateHonorImage(MasterHonor master, int level, int missionProgress, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true)
		{
			IUIPartsHonor iUIPartsHonor = Instantiate(master, level, missionProgress, slot, transform, size, emitEffect);
			if (iUIPartsHonor == null)
			{
				return null;
			}
			if (!(iUIPartsHonor is UIPartsHonorImage))
			{
				return null;
			}
			return iUIPartsHonor as UIPartsHonorImage;
		}

		[global::System.ObsoleteAttribute("Please use HonorUtility.Instantiate function")]
		public static UIPartsBondsHonorWordImage CreateBondsHonorWordImage(MasterBondsHonorWord master, int rarity, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true)
		{
			return Instantiate(master, rarity, slot, transform, size, emitEffect: false);
		}

		public static IUIPartsHonor Instantiate(UserProfileHonor profileHonor, int missionProgress, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true)
		{
			switch (profileHonor.Type)
			{
			case HonorType.normal:
			{
				if (profileHonor.honorId < 1)
				{
					return InstantiateEmpty(isText: false, slot, transform, size);
				}
				MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(profileHonor.honorId);
				if (masterHonor == null)
				{
					return InstantiateEmpty(isText: false, slot, transform, size);
				}
				return Instantiate(masterHonor, profileHonor.honorLevel, missionProgress, slot, transform, size, emitEffect, HonorCustomize.FromProfileHonor(profileHonor));
			}
			case HonorType.bonds:
			{
				if (profileHonor.honorId < 1)
				{
					return InstantiateEmpty(isText: false, slot, transform, size);
				}
				MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(profileHonor.honorId);
				if (masterBondsHonor != null)
				{
					return Instantiate(masterBondsHonor, profileHonor.BondsViewType, profileHonor.honorLevel, profileHonor.bondsHonorWordId, slot, transform, size, false);
				}
				return InstantiateEmpty(isText: false, slot, transform, size);
			}
			default:
				return InstantiateEmpty(isText: false, slot, transform, size);
			}
		}

		public static IUIPartsHonor Instantiate(MasterHonor master, int level, int missionProgress, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true, HonorCustomize customize = default(HonorCustomize))
		{
			if (master != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(master.groupId).honorType == "rank_match")
				{
					global::Sekai.RankLive.UIPartsRankLiveHonorImage uIPartsRankLiveHonorImage = global::CP.GameObjectUtility.Instantiate<global::Sekai.RankLive.UIPartsRankLiveHonorImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsRankLiveHonorImage"), transform);
					
					return uIPartsRankLiveHonorImage;
				}
				UIPartsHonorImage uIPartsHonorImage = global::CP.GameObjectUtility.Instantiate<UIPartsHonorImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsHonorImage"), transform);
				uIPartsHonorImage.Refresh(master, level, missionProgress, slot, size, emitEffect, customize);
				return uIPartsHonorImage;
			}
			global::CP.LogUtility.LogError("MasterHonorの値がNullのため生成できません");
			return null;
		}

		public static IUIPartsHonor Instantiate(MasterBondsHonor master, HonorViewType viewType, int level, int wordId, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true)
		{
			UIPartsBondsHonorImage uIPartsBondsHonorImage;
			if (master != null)
			{
				uIPartsBondsHonorImage = global::CP.GameObjectUtility.Instantiate<UIPartsBondsHonorImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsBondsHonorImage"), transform);
				uIPartsBondsHonorImage.Refresh(master, viewType, wordId, level, slot, size);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterHonorの値がNullのため生成できません");
				uIPartsBondsHonorImage = null;
			}
			return uIPartsBondsHonorImage;
		}

		public static UIPartsBondsHonorWordImage Instantiate(MasterBondsHonorWord master, int level, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = true)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage;
			if (master != null)
			{
				uIPartsBondsHonorWordImage = global::CP.GameObjectUtility.Instantiate<UIPartsBondsHonorWordImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsBondsHonorWordImage"), transform);
				uIPartsBondsHonorWordImage.Setup(master, slot, level);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterHonorの値がNullのため生成できません");
				uIPartsBondsHonorWordImage = null;
			}
			return uIPartsBondsHonorWordImage;
		}

		public static UIPartsBondsHonorWordImage Instantiate(global::Sekai.ApiData.MasterHonorWord master, int rarity, HonorSlot slot, global::UnityEngine.Transform transform)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage;
			if (master != null)
			{
				uIPartsBondsHonorWordImage = global::CP.GameObjectUtility.Instantiate<UIPartsBondsHonorWordImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsBondsHonorWordImage"), transform);
				uIPartsBondsHonorWordImage.Setup(master, slot, rarity);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterHonorWordの値がNullのため生成できません");
				uIPartsBondsHonorWordImage = null;
			}
			return uIPartsBondsHonorWordImage;
		}

		public static UIPartsBondsHonorWordImage Instantiate(global::Sekai.ApiData.MasterHonorBackground master, HonorSlot slot, global::UnityEngine.Transform transform)
		{
			UIPartsBondsHonorWordImage uIPartsBondsHonorWordImage;
			if (master != null)
			{
				uIPartsBondsHonorWordImage = global::CP.GameObjectUtility.Instantiate<UIPartsBondsHonorWordImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsBondsHonorWordImage"), transform);
				uIPartsBondsHonorWordImage.Setup(master, slot);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterHonorBackgroundの値がNullのため生成できません");
				uIPartsBondsHonorWordImage = null;
			}
			return uIPartsBondsHonorWordImage;
		}

		public static IUIPartsHonor InstantiateEmpty(bool isText, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L)
		{
			UIPartsEmptyHonorImage uIPartsEmptyHonorImage = global::CP.GameObjectUtility.Instantiate<UIPartsEmptyHonorImage>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/Honor/UIPartsHonorImageNothing"), transform);
			uIPartsEmptyHonorImage.SetSlot(slot);
			uIPartsEmptyHonorImage.SetScale(size);
			uIPartsEmptyHonorImage.BodyText.gameObject.SetActive(isText);
			return uIPartsEmptyHonorImage;
		}

		public static IUIPartsHonor InstantiateEmpty(bool isText, string wordingKey, HonorSlot slot, global::UnityEngine.Transform transform, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L)
		{
			UIPartsEmptyHonorImage uIPartsEmptyHonorImage = InstantiateEmpty(isText, slot, transform, size) as UIPartsEmptyHonorImage;
			uIPartsEmptyHonorImage.BodyText.WordingKey = wordingKey;
			return uIPartsEmptyHonorImage;
		}

		public static IUIPartsHonor Instantiate(UserProfileHonor userProfileHonor, UserHonorMission userHonorMission, global::UnityEngine.Transform transform, HonorSlot slot, bool isTextIfEmpty = true, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L)
		{
			return userProfileHonor.Type switch
			{
				HonorType.normal => Instantiate(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userProfileHonor.honorId), userProfileHonor.honorLevel, userHonorMission?.progress ?? 0, slot, transform, size, true, HonorCustomize.FromProfileHonor(userProfileHonor)), 
				HonorType.bonds => Instantiate(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(userProfileHonor.honorId), userProfileHonor.BondsViewType, userProfileHonor.honorLevel, userProfileHonor.bondsHonorWordId, slot, transform, size, false), 
				_ => InstantiateEmpty(isTextIfEmpty, slot, transform, size), 
			};
		}

		public static UserHonorMission TryFindUserHonorMission(UserProfileHonor userProfileHonor, UserHonorMission[] userHonorMissions)
		{
			if (!userHonorMissions.IsNullOrEmpty())
			{
				if (userProfileHonor.Type == HonorType.bonds)
				{
					return null;
				}
				MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userProfileHonor.honorId);
				return userHonorMissions.FirstOrDefault((UserHonorMission x) =>
				{
					MasterHonor masterHonor2 = masterHonor;
					return x.Type == masterHonor2.HonorMissionType;
				});
			}
			return null;
		}

		public static int TryFindUserHonorMissionProgress(UserProfileHonor userProfileHonor, UserHonorMission[] userHonorMissions)
		{
			return TryFindUserHonorMission(userProfileHonor, userHonorMissions)?.progress ?? 0;
		}

		public static int TryFindUserHonorMissionProgress(MasterHonor masterHonor, UserHonorMission[] userHonorMissions)
		{
			if (masterHonor != null)
			{
				return userHonorMissions.FirstOrDefault((UserHonorMission x) =>
				{
					MasterHonor masterHonor2 = masterHonor;
					return x.Type == masterHonor2.HonorMissionType;
				})?.progress ?? 0;
			}
			return 0;
		}

		public static int GetTotalPowerBuff()
		{
			int num = default;
			int num2;
			try
			{
				num = 0;
				UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				num = 0;
				num = 0;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> honors = instance.GetHonors();
				if (honors != null)
				{
					num = 0;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor>.ValueCollection values = honors.Values;
					num = 0;
					num = 0;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
					num2 = 0;
					global::System.Exception ex2;
					while (true)
					{
						int bonus;
						try
						{
							if (enumerator.MoveNext())
							{
								MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(enumerator.Current.honorId);
								if (masterHonor == null)
								{
									continue;
								}
								bonus = masterHonor.GetBonus(enumerator.Current.level);
								goto IL_0135;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						break;
						IL_0135:
						num2 = bonus + num2;
					}
					num = num2;
					enumerator.Dispose();
					if (ex2 == null)
					{
						return num2;
					}
					num = num2;
					throw ex2;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				num2 = num;
				return num2;
			}
			num2 = 0;
			return num2;
		}

		public static string GetHonorLevelStr(int id, int level)
		{
			int honorLevel = GetHonorLevel(id, level);
			if (honorLevel != 0)
			{
				return string.Format(WordingManager.Get("WORD_HONOR_RANK"), honorLevel);
			}
			return string.Empty;
		}

		public static string GetBondsHonorLevelStr(int id, int level)
		{
			int bondsHonorLevel = GetBondsHonorLevel(id, level);
			if (bondsHonorLevel != 0)
			{
				return string.Format(WordingManager.Get("WORD_HONOR_RANK"), bondsHonorLevel);
			}
			return string.Empty;
		}

		public static int GetHonorLevel(int id, int level)
		{
			MasterHonor targetHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(id);
			HonorRarity? rarity = targetHonor.Rarity;
			if (targetHonor.ExistsLevels)
			{
				global::System.Collections.Generic.IEnumerator<global::Sekai.MasterHonor> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMap().Values.ToList().Where((MasterHonor x) =>
					{
						MasterHonor masterHonor = targetHonor;
						return x.groupId == masterHonor.groupId;
					}).ToList()
					orderby (int)x.Rarity.GetValueOrDefault()
					select x).GetEnumerator();
				int num = 0;
				int result;
				try
				{
					while (true)
					{
						result = 0;
						result = num;
						if (!enumerator.MoveNext())
						{
							result = num;
							break;
						}
						result = num;
						MasterHonor current = enumerator.Current;
						result = num;
						result = num;
						HonorRarity? rarity2 = current.Rarity;
						if (rarity2.GetValueOrDefault() > rarity.GetValueOrDefault())
						{
							result = num;
							break;
						}
						if (rarity2.GetValueOrDefault() != rarity.GetValueOrDefault())
						{
							result = num;
							if (current.ExistsLevels)
							{
								MasterHonorLevel[] levels = current.levels;
								result = num;
								num = levels.Count() + num;
							}
							continue;
						}
						result = num;
						result = (current.ExistsLevels ? level : 0) + num;
						break;
					}
				}
				finally
				{
					enumerator?.Dispose();
				}
				return result;
			}
			return 0;
		}

		public static int GetBondsHonorLevel(int id, int level)
		{
			MasterBondsHonor targetHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(id);
			int num;
			using (global::System.Collections.Generic.IEnumerator<global::Sekai.MasterBondsHonor> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.bondsHonors.Values.ToList().Where((MasterBondsHonor x) =>
				{
					MasterBondsHonor masterBondsHonor = targetHonor;
					return x.bondsGroupId == masterBondsHonor.bondsGroupId;
				}).ToList()
				orderby (int)x.Rarity
				select x).GetEnumerator())
			{
				num = 0;
				num = 0;
				while (enumerator.MoveNext())
				{
					MasterBondsHonor current = enumerator.Current;
					if (current.Rarity > targetHonor.Rarity)
					{
						break;
					}
					if (current.Rarity == targetHonor.Rarity)
					{
						num += level;
						break;
					}
					num = current.levels.Count() + num;
				}
			}
			return num;
		}

		public static int GetTotalPowerBuff(UserHonor[] userHonors)
		{
			int num;
			if (userHonors != null)
			{
				if (userHonors.Length < 1)
				{
					num = 0;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					num = 0;
					int num4;
					try
					{
						while (true)
						{
							UserHonor userHonor = userHonors[(nint)num2];
							MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userHonor.honorId);
							if (masterHonor != null)
							{
								num4 = masterHonor.GetBonus(userHonor.level) + num;
							}
							else
							{
								global::CP.LogUtility.LogError($"称号ID[{userHonor.honorId}]のマスターデータが存在しません");
								num4 = num;
							}
							if (num3 + 1 >= userHonors.Length)
							{
								break;
							}
							num2++;
							num3++;
							num = num4;
						}
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						return num;
					}
					num = num4;
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		public static int GetHonorMissionProgress(MasterHonor masterHonor)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonor(masterHonor.id) == null && masterHonor.IsLiveMasterHonor())
			{
				return GetFirstHonorMissionRequirement(masterHonor).GetValueOrDefault();
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.FirstOrDefault((UserHonorMission x) =>
			{
				MasterHonor masterHonor2 = masterHonor;
				return x.Type == masterHonor2.HonorMissionType;
			})?.progress ?? 0;
		}

		public static int? GetFirstHonorMissionRequirement(MasterHonor masterHonor)
		{
			int? result;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonor(masterHonor.id) == null)
			{
				if (!masterHonor.IsLiveMasterHonor())
				{
					result = null;
				}
				else
				{
					int requirement = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMissions().Values.Where((MasterHonorMission x) =>
					{
						MasterHonor masterHonor2 = masterHonor;
						return x.honorMissionType == masterHonor2.honorMissionType;
					}).First((MasterHonorMission x) => x.seq == 1).requirement;
					result = null;
					result = requirement;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public static global::Sekai.ApiData.MasterHonorBackground[] FindMasterHonorBackgrounds(int honorGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HonorBackgrounds;
			if (honorBackgrounds != null)
			{
				return (from x in honorBackgrounds.Values
					where x.honorGroupId == honorGroupId
					orderby x.seq
					select x).ToArray();
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterHonorBackground>();
		}

		public static global::Sekai.ApiData.MasterHonorWord[] FindMasterHonorWords(int honorGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HonorWords;
			if (honorWords != null)
			{
				return (from x in honorWords.Values
					where x.honorGroupId == honorGroupId
					orderby x.seq
					select x).ToArray();
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterHonorWord>();
		}

		public static UserProfileHonor FindEquippedProfileHonor(int honorGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honorMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMap();
			if (honorMap != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors?.FirstOrDefault((UserProfileHonor profileHonor) => profileHonor.Type == HonorType.normal && honorMap.TryGetValue(profileHonor.honorId, out var value) && value.groupId == honorGroupId);
			}
			return null;
		}

		public static bool CanSelectHonorBackgroundAndWord(HonorGroupData groupData)
		{
			if (groupData != null)
			{
				ViewData mainViewData = groupData.MainViewData;
				if (mainViewData == null)
				{
					return false;
				}
				MasterHonor masterData = mainViewData.MasterData;
				if (masterData == null)
				{
					return false;
				}
				MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterData.groupId);
				if (masterHonorGroup == null)
				{
					return false;
				}
				if (masterHonorGroup.honorType != "character")
				{
					return false;
				}
				if (FindMasterHonorBackgrounds(masterData.groupId).Length != 0)
				{
					return true;
				}
				return FindMasterHonorWords(masterData.groupId).Length != 0;
			}
			return false;
		}
	}
}
