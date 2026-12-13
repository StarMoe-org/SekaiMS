using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CP;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;

using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.CustomProfile
{
	public static class CustomProfileUtility
	{
		public enum SortType
		{
			Get,
			Rarity
		}

		private const string VIEW_PREFAB_PATH_BASE = "CustomProfile/ContentView/";

		private const int WAIT_FRAME_PER_INSTANTIATE_COUNT = 3;

		public const int MAX_GROUP_COUNT = 10;

		public const int MAX_CARD_COUNT = 10;

		public const float BASE_ATLAS_SIZE = 3000f;

		public static readonly global::UnityEngine.Vector2Int DYNAMIC_ATLAS_TEXTURE_SIZE;

		public static readonly float DYNAMIC_ATLAS_CAMERA_SIZE;

		public const int MAX_CONTROL_SAMPLING_COUNT = 4;

		public static float CanSnapDeltaRotationDeg { get; private set; }

		public static float RotationPerSnapDeg { get; private set; }

		public static float UnsnappedRotationThresHoldDeg { get; private set; }

		public static float CanSnapDeltaMoveValue { get; private set; }

		public static float UnsnappedMoveThreshold { get; private set; }

		public static float DeltaMoveValuePerSnap { get; private set; }

		public static float MinContentSize { get; private set; }

		public static float MaxContentScale { get; private set; }

		public static float ScaleBaseSize { get; private set; }

		public static float DragModeLongPressTimeSec { get; private set; }

		public static float MinTextFontSize { get; private set; }

		public static float MaxTextFontSize { get; private set; }

		public static float TextLineSpacingFactor { get; private set; }

		public static global::Sekai.UIPartsToggleBase.State SnapToggleState
		{
			get
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (applicationLocalSettings != null)
				{
					return (!applicationLocalSettings.CustomProfileSnapOn) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On;
				}
				return global::Sekai.UIPartsToggleBase.State.On;
			}
			set
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				applicationLocalSettings.CustomProfileSnapOn = value == global::Sekai.UIPartsToggleBase.State.On;
				global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
		}

		public static float ThumbnailQuarity => 0.65f;

		public static int MaxPlaceContentCount { get; private set; }

		public static string CacheDirectoryPath => global::UnityEngine.Application.temporaryCachePath + "/custom_profile";

		public static int SettingProfileId
		{
			get
			{
				if (((int?)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.customProfileId).HasValue)
				{
					global::Sekai.UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
					if (userGamedata == null)
					{
						throw new global::System.NullReferenceException();
					}
					return userGamedata.customProfileId.Value;
				}
				return 0;
			}
		}

		public static bool IsSetToCustomProfile => SettingProfileId != 0;

		public static MasterTextColor DefaultTextColorData => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.First().Value;

		static CustomProfileUtility()
		{
			global::UnityEngine.Vector2Int one = global::UnityEngine.Vector2Int.one;
			DYNAMIC_ATLAS_TEXTURE_SIZE = new global::UnityEngine.Vector2Int(one.x * 3000, one.y * 3000);
			DYNAMIC_ATLAS_CAMERA_SIZE = 8.165323f;
			RefreshParams();
		}

		public static bool UseCustomProfile(global::Sekai.GetUserProfileResponse response)
		{
			UserCustomProfileCard[] userCustomProfileCards = response.userCustomProfileCards;
			if (userCustomProfileCards != null)
			{
				return userCustomProfileCards.Length != 0;
			}
			return false;
		}

		public static bool UseCustomProfile(global::Sekai.GetAnotherProfileResponse response)
		{
			UserCustomProfileCard[] userCustomProfileCards = response.userCustomProfileCards;
			if (userCustomProfileCards != null)
			{
				return userCustomProfileCards.Length != 0;
			}
			return false;
		}

		public static void RefreshParams()
		{
			float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_can_snap_delta_rotation_deg", 1f);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			CanSnapDeltaRotationDeg = masterConfigToFloat;
			RotationPerSnapDeg = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_rotation_per_snap_deg", 45f);
			UnsnappedRotationThresHoldDeg = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_unsnapped_rotation_threshold_deg", 15f);
			CanSnapDeltaMoveValue = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_can_snap_delta_move_value", 5f);
			UnsnappedMoveThreshold = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_unsnapped_move_threshold", 50f);
			DeltaMoveValuePerSnap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_delta_move_value_per_snap", 25f);
			MinContentSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_min_content_size", 128f);
			MaxContentScale = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_max_content_scale", 2f);
			ScaleBaseSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_scale_base_size", 256f);
			MinTextFontSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_min_text_size", 24f);
			MaxTextFontSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_max_text_size", 96f);
			DragModeLongPressTimeSec = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_drag_mode_long_press_time_sec", 0.2f);
			MaxPlaceContentCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("custom_profile_max_place_content_count", 100);
			TextLineSpacingFactor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_text_line_spacing_factor", 1.325f);
		}

		public static global::UnityEngine.Vector3 CalcDeltaScaleValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float dpi = global::UnityEngine.Screen.dpi;
			return new global::UnityEngine.Vector3
			{
				x = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * x / dpi,
				y = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * y / dpi,
				z = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * z / dpi
			};
		}

		public static global::UnityEngine.Vector3 CalcDeltaConvertibleScaleValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y)) > 1E-05f)
			{
				float num = (currentVector.x - prevVector.x) / (float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y));
				num2 = (currentVector.y - prevVector.y) / (float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y));
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector2.zero.x;
				num2 = global::UnityEngine.Vector2.zero.y;
			}
			float dpi = global::UnityEngine.Screen.dpi;
			return new global::UnityEngine.Vector3
			{
				x = global::System.Math.Abs((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * num3 / dpi * 1.5f,
				y = global::System.Math.Abs((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * num2 / dpi * 1.5f
			};
		}

		public static float CalcDeltaRotationValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			float num;
			if ((float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y)) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((currentVector.x * x + currentVector.y * y) / (float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y)) < -1f))
				{
					float num2 = (currentVector.x * x + currentVector.y * y) / (float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			float x2 = global::UnityEngine.Vector2.right.x;
			float y2 = global::UnityEngine.Vector2.right.y;
			float num8;
			if ((float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2)) < 1E-15f)
			{
				num8 = 0f;
			}
			else
			{
				float num14;
				if (!((prevVector.x * x2 + prevVector.y * y2) / (float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2)) < -1f))
				{
					float num9 = (prevVector.x * x2 + prevVector.y * y2) / (float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2));
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = -1f;
				}
				num8 = (float)global::ReSekai.Decompiler.NativeImports.acos(num14) * 57.29578f;
			}
			float num20;
			if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
			{
				float num15 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
				float num16 = 360f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
			}
			else
			{
				num20 = 0f;
			}
			float result;
			if (num20 > 180f)
			{
				float num26;
				if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
				{
					float num21 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
					float num22 = 360f;
					float num23 = num21;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				result = num26 + -360f;
			}
			else if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
			{
				float num27 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
				float num28 = 360f;
				float num29 = num27;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				result = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		

		

		public static global::Sekai.GetUserProfileResponse GetClientUserProfileData()
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse = new global::Sekai.GetUserProfileResponse();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information != null)
			{
				global::Sekai.UserData userData = new global::Sekai.UserData();
				userData.userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
				getUserProfileResponse.user = userData;
				getUserProfileResponse.userProfile = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Profile;
				getUserProfileResponse.userCards = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards;
				getUserProfileResponse.userDecks = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks;
				getUserProfileResponse.userMusics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics;
				getUserProfileResponse.userMusicResults = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusicResults;
				getUserProfileResponse.userCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters;
				getUserProfileResponse.userChallengeLiveSoloResults = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetChallengeLiveSoloResults();
				getUserProfileResponse.userChallengeLiveSoloStages = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userChallengeLiveSoloStages;
				getUserProfileResponse.userAreaItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaList.userAreas.SelectMany((global::Sekai.UserArea x) => x.areaItems).ToArray();
				getUserProfileResponse.userHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors.Values.ToArray();
				getUserProfileResponse.userProfileHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.ToArray();
				global::Sekai.UserProfileHonor[] userProfileHonors = getUserProfileResponse.userProfileHonors;
				int num = 0;
				long num2 = 0L;
				while (num < userProfileHonors.Length)
				{
					global::Sekai.UserProfileHonor userProfileHonor = userProfileHonors[(nint)num2];
					switch (userProfileHonor.Type)
					{
					case global::Sekai.HonorType.normal:
						userProfileHonor.honorLevel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors[userProfileHonor.honorId].level;
						break;
					case global::Sekai.HonorType.bonds:
						userProfileHonor.honorLevel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors[userProfileHonor.honorId].level;
						break;
					}
					userProfileHonors = getUserProfileResponse.userProfileHonors;
					num++;
					num2++;
				}
				getUserProfileResponse.userBondsHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors.Values.ToArray();
				getUserProfileResponse.userCustomProfileCards = null;
				getUserProfileResponse.userStoryFavorites = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userStoryFavorites;
			}
			return getUserProfileResponse;
		}

		public static bool TryTakeOutDeckDataFrom(global::Sekai.GetUserProfileResponse response, out global::Sekai.UserDeck result)
		{
			result = null;
			if (response.userDecks != null)
			{
				if (response.user.userGamedata.userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId)
				{
					int currentDeckId = response.user.userGamedata.deck;
					result = response.userDecks.FirstOrDefault((global::Sekai.UserDeck x) => x.deckId == currentDeckId);
					if (result == null)
					{
						global::CP.LogUtility.LogError($"DeckID = {currentDeckId}に設定されている情報が存在しません");
						global::Sekai.UserDeck[] userDecks = response.userDecks;
						if (userDecks.Length == 0)
						{
							return result != null;
						}
						result = userDecks[0];
						global::CP.LogUtility.LogError($"DeckID = {response.userDecks[0].deckId}に設定されている情報を設定します");
						return result != null;
					}
					return result != null;
				}
				global::Sekai.UserDeck[] userDecks2 = response.userDecks;
				if (userDecks2.Length == 0)
				{
					return result != null;
				}
				result = userDecks2[0];
				return result != null;
			}
			return false;
		}

		

		public static ProfileCardData GetCardData(int profileId, int cardId)
		{
			UserCustomProfileCard userCustomProfileCard = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileCards.Find((UserCustomProfileCard x) => x.customProfileId == profileId && x.customProfileCardId == cardId);
			if (userCustomProfileCard != null)
			{
				return userCustomProfileCard.customProfileCard;
			}
			return new ProfileCardData();
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> GetCardOrdersFrom(int profileId)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileCards.FindAll((UserCustomProfileCard x) => x.customProfileId == profileId);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list2 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list2.Add(new UserCustomProfileCardOrder(profileId, list[num].customProfileCardId, list[num].seq));
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			list2.Sort((UserCustomProfileCardOrder a, UserCustomProfileCardOrder b) => a.seq - b.seq);
			return list2;
		}

		

		

		public static bool ExistProfileOf(int profileId)
		{
			return (uint)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfiles.FindIndex((UserCustomProfile x) => x.customProfileId == profileId) >> 31 == 0;
		}

		public static string GetProfileName(int profileId)
		{
			UserCustomProfile userCustomProfile = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfiles.Find((UserCustomProfile x) => x.customProfileId == profileId);
			if (userCustomProfile != null)
			{
				return userCustomProfile.name;
			}
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(global::Sekai.WordingManager.Get("WORD_DEFAULT_PROFILE_NAME"));
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("{0:00}", profileId);
			return stringBuilder.ToString();
		}

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		private static void RefreshCollectionObjectViewTo(ref global::UnityEngine.GameObject gameObject, ResourceCollectionType type, GenerateCollectionData generateData)
		{
			if (type == ResourceCollectionType.omikuji)
			{
				
			}
		}

		public static ProfileTemplateLayoutData ReadTemplateLayoutData()
		{
			global::UnityEngine.TextAsset textAsset = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.TextAsset>("custom_profile/template", "TemplateLayout");
			ProfileTemplateLayoutData result = new ProfileTemplateLayoutData();
			if (textAsset != null)
			{
				result = global::CP.JsonSerializer.FromJson<ProfileTemplateLayoutData>(textAsset.text);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("custom_profile/template");
			return result;
		}

		public static string EncodeCardTexture(global::UnityEngine.Texture2D texture)
		{
			return global::CP.Base64Utility.Encode(texture.EncodeToJPG());
		}

		public static global::UnityEngine.Texture2D DecodeCardTexture(string base64RawData)
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(1, 1);
			bool flag = texture2D.LoadImage(global::CP.Base64Utility.Decode(base64RawData));
			return texture2D;
		}

		public static bool ExistDiffCardData(ProfileCardData source, ProfileCardData target)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals = source.generals;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals2 = target.generals;
			if (generals.Count == generals2.Count)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds = source.generalBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds2 = target.generalBackgrounds;
				if (generalBackgrounds.Count == generalBackgrounds2.Count)
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds = source.storyBackgrounds;
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds2 = target.storyBackgrounds;
					if (storyBackgrounds.Count == storyBackgrounds2.Count)
					{
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors = source.honors;
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors2 = target.honors;
						if (honors.Count == honors2.Count)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers = source.standMembers;
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers2 = target.standMembers;
							if (standMembers.Count == standMembers2.Count)
							{
								global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers = source.cardMembers;
								global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers2 = target.cardMembers;
								if (cardMembers.Count == cardMembers2.Count)
								{
									global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts = source.texts;
									global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts2 = target.texts;
									if (texts.Count == texts2.Count)
									{
										global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps = source.stamps;
										global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps2 = target.stamps;
										if (stamps.Count == stamps2.Count)
										{
											if (source.version >= 2)
											{
												global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes = source.shapes;
												global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes2 = target.shapes;
												if (shapes.Count != shapes2.Count)
												{
													return true;
												}
											}
											ProfileCardData profileCardData = new ProfileCardData(source);
											profileCardData.version = 4;
											target.version = 4;
											global::System.Text.Encoding uTF = global::System.Text.Encoding.UTF8;
											byte[] bytes = uTF.GetBytes(global::CP.JsonSerializer.ToJson(profileCardData));
											byte[] bytes2 = uTF.GetBytes(global::CP.JsonSerializer.ToJson(target));
											int num = bytes.Length;
											if (num == bytes2.Length)
											{
												if (num >= 1)
												{
													int num2 = 0;
													long num3 = 0L;
													byte b;
													byte b2;
													while (true)
													{
														if (0 - num + num2 == 0)
														{
															throw new global::System.IndexOutOfRangeException();
														}
														b = bytes[(nint)num3];
														b2 = bytes2[(nint)num3];
														if (0 - num + num2 == -1)
														{
															break;
														}
														if (b == b2)
														{
															num3 = (uint)(num2 + 1);
															num2++;
															continue;
														}
														return b != b2;
													}
													return b != b2;
												}
												return false;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return true;
		}

		public static global::System.Collections.Generic.List<(global::Sekai.UserCard card, int seq, bool afterSpecialTraining)> GetSelectableUserCards(global::Sekai.CardRarityFilterType[] filterRarities, global::System.Collections.Generic.List<int> filterCharacterIds, SortType sortType, global::Sekai.SortOrderBy order)
		{
			global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards == null)
				{
					list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>();
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.UserCard> list2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.ToList();
					list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>(list2.Count);
					int rarityOrderByScale = 2;
					int sortOrderByScale = 4;
					switch (sortType)
					{
					case SortType.Get:
						list2.Sort((global::Sekai.UserCard a, global::Sekai.UserCard b) =>
						{
							if (a == null)
							{
								throw new global::System.NullReferenceException();
							}
							int cardId = b.cardId;
							int num5 = a.cardId.CompareTo(cardId);
							int sortRarityValue = global::Sekai.CardUtility.GetSortRarityValue(a, b);
							long createdAt = b.createdAt;
							int num6 = rarityOrderByScale;
							int num7 = a.createdAt.CompareTo(createdAt);
							return num5 + num6 * sortRarityValue + sortOrderByScale * num7;
						});
						break;
					case SortType.Rarity:
						list2.Sort((global::Sekai.UserCard a, global::Sekai.UserCard b) =>
						{
							if (a == null)
							{
								throw new global::System.NullReferenceException();
							}
							int cardId = b.cardId;
							int num5 = a.cardId.CompareTo(cardId);
							int sortRarityValue = global::Sekai.CardUtility.GetSortRarityValue(a, b);
							return num5 + sortOrderByScale * sortRarityValue;
						});
						break;
					}
					if (order == global::Sekai.SortOrderBy.Desc)
					{
						list2.Reverse();
					}
					if (list2.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(list2[num]);
							if ((filterRarities == null || filterRarities.Contains(masterCard.RarityFilterType)) && (filterCharacterIds == null || filterCharacterIds.Contains(masterCard.characterId)))
							{
								if (!masterCard.IsOnlyAfterTraining)
								{
									global::Sekai.UserCard item = list2[num];
									int seq = masterCard.seq;
									(global::Sekai.UserCard, int, bool) tuple = default;
									list.Add((item, seq, false));
								}
								if (list2[num].DoneSpecialTraining)
								{
									global::Sekai.UserCard item2 = list2[num];
									int seq2 = masterCard.seq;
									(global::Sekai.UserCard, int, bool) tuple2 = default;
									list.Add((item2, seq2, true));
								}
							}
							if (num + 1 >= list2.Count)
							{
								break;
							}
							num++;
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>();
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> exculExcludeCards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileMemberResourceExcludeCards;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> list3 = exculExcludeCards;
			int i = 0;
			int num2 = 0;
			while (num2 < list3.Count)
			{
				int num3 = list.RemoveAll(((global::Sekai.UserCard card, int seq, bool afterSpecialTraining) x) =>
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> list4 = exculExcludeCards;
					int index = i;
					return x.card.cardId == list4[index].cardId;
				});
				int num4 = i;
				list3 = exculExcludeCards;
				i = num4 + 1;
				num2 = num4 + 1;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<(global::Sekai.UserCard card, int seq, bool afterSpecialTraining)> GetAllSelectableUserCards()
		{
			return GetSelectableUserCards(null, null, SortType.Get, global::Sekai.SortOrderBy.Desc);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStandMemberImageData(global::System.Collections.Generic.List<int> filterCharacterIds)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allStandMemberImageData = GetAllStandMemberImageData();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(allStandMemberImageData.Count);
			if (allStandMemberImageData.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (filterCharacterIds.Contains(allStandMemberImageData[num].characterId))
					{
						list.Add(allStandMemberImageData[num]);
					}
					if (num + 1 >= allStandMemberImageData.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStandMemberImageData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.member_standing_picture, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("メンバーの立ち絵マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllGeneralBackgroundMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.general_background, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("汎用背景マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStoryBackgroundMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.story_background, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("ストーリー背景マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllGeneralMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.player_info, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("基本情報マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllOtherMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.etc, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("その他マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllCollectionMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.collection, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("コレクションマスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllShapeMasterData()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.shape, out var value))
			{
				global::CP.LogUtility.LogError("図形マスターデータが見つかりません");
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
				string[] array = new string[6] { "heart", "round", "square", "square_r50", "star", "triangle" };
				if (array.Length < 1)
				{
					return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(list);
				}
				int num = 1;
				while (true)
				{
					MasterResource masterResource = new MasterResource();
					masterResource.id = num;
					masterResource.name = array[num + -1];
					masterResource.fileName = array[num + -1];
					masterResource.seq = num;
					masterResource.resourceLoadType = ResourceType.shape.ToString();
					masterResource.resourceLoadVal = "custom_profile/shape";
					list.Add(masterResource);
					if (num + 1 > array.Length)
					{
						break;
					}
					num++;
				}
				return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(list);
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(value);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStampMasterData()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.stamp, out var value);
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(value);
		}

		public static MasterResource GetShapeMasterData(int id)
		{
			foreach (MasterResource allShapeMasterDatum in GetAllShapeMasterData())
			{
				if (allShapeMasterDatum.id != id)
				{
					continue;
				}
				return allShapeMasterDatum;
			}
			return null;
		}

		public static global::UnityEngine.Sprite LoadShapeImage(MasterResource resource)
		{
			if (resource != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(resource.resourceLoadVal, resource.fileName);
			}
			global::CP.LogUtility.LogError("図形の画像取得に失敗");
			return null;
		}

		public static global::Sekai.MasterCustomProfileUserInterfaceIconResource GetUserInterfaceIconMasterData(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> customProfileUserInterfaceIconResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileUserInterfaceIconResources;
			if (customProfileUserInterfaceIconResources != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>.Enumerator enumerator = customProfileUserInterfaceIconResources.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00b2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00b2:
					if (enumerator.Current.id != id)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public static global::UnityEngine.Sprite LoadIconImage(global::Sekai.MasterCustomProfileUserInterfaceIconResource resource)
		{
			if (resource != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(resource.resourceLoadVal, resource.fileName);
			}
			global::CP.LogUtility.LogError("その他アイコンの画像取得に失敗");
			return null;
		}

		

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> GetAllHasResourceUserData(ResourceType type, int profileId)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResourceUsages == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>();
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources.FindAll((UserCustomProfileResource x) => x.ResourceType == type);
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> list3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResourceUsages.FindAll((UserCustomProfileResourceUsages x) => x.customProfileId == profileId);
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> copyResources = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>(list2.Count);
					int resourceIndex;
					int num2;
					if (list2.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							copyResources.Add(new UserCustomProfileResource(list2[num]));
							if (num + 1 >= list2.Count)
							{
								break;
							}
							num++;
						}
						list = copyResources;
						resourceIndex = 0;
						num2 = 0;
					}
					else
					{
						list = copyResources;
						resourceIndex = 0;
						num2 = 0;
					}
					while (num2 < list.Count)
					{
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> list4 = list3.FindAll((UserCustomProfileResourceUsages x) =>
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list5 = copyResources;
							int index = resourceIndex;
							return x.customProfileResourceId == list5[index].customProfileResourceId;
						});
						if (list4.Count >= 1)
						{
							int num3 = 0;
							while (true)
							{
								UserCustomProfileResource userCustomProfileResource = copyResources[resourceIndex];
								userCustomProfileResource.quantity -= list4[num3].quantity;
								if (num3 + 1 >= list4.Count)
								{
									break;
								}
								num3++;
							}
						}
						int num4 = resourceIndex;
						list = copyResources;
						resourceIndex = num4 + 1;
						num2 = num4 + 1;
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>();
			}
			return list;
		}

		public static string BuildCardThumbnailAccessUrl(string imagePath)
		{
			return global::System.IO.Path.Combine(path2: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("custom_profile_thumbnail_path_prefix"), path1: global::Sekai.EnvironmentConfig.SekaiGameAPIDomain, path3: imagePath);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SaveCardAPI(int profileId, int cardId, ProfileCardData cardData, string thumbnailData)
		{
			bool result;
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				
				UserSaveCustomProfileCardRequest request = new UserSaveCustomProfileCardRequest(thumbnailData, cardData);
				global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse> apiCore = null;
				{
					
					
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse> aPICore = apiCore;
					return aPICore == null || (uint)(aPICore.CurrentState + -17) > 1u;
				});
				result = apiCore.CurrentState == global::Sekai.APIState.SuccessComplete;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::Sekai.Common1ButtonDialog dialog = OpenConnectionErrorDialog();
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => dialog.CurrentState != global::Sekai.DialogState.Closed);
				result = false;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> DeleteCardAPI(int profileId, int cardId)
		{
			bool result;
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse> apiCore = null;
				
				
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse> aPICore = apiCore;
					return aPICore == null || (uint)(aPICore.CurrentState + -17) > 1u;
				});
				result = apiCore.CurrentState == global::Sekai.APIState.SuccessComplete;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::Sekai.Common1ButtonDialog dialog = OpenConnectionErrorDialog();
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => dialog.CurrentState != global::Sekai.DialogState.Closed);
				result = false;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ChangeProfileNameAPI(int profileId, string name)
		{
			bool result;
			if (string.IsNullOrEmpty(name))
			{
				string messageBody = global::Sekai.WordingManager.Get("MSG_ERROR_NAME_INPUT_MIN");
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody);
			}
			else
			{
				if (!global::Sekai.NGWordChecker.CheckNGWords(name))
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					result = await SaveProfileAPI(profileId, name, GetCardOrdersFrom(profileId), showLoadindicator: true);
					return result;
				}
				global::Sekai.NGWordChecker.ShowNGWordSubWindow();
			}
			result = false;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ReorderCardAPI(int profileId, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			return await SaveProfileAPI(profileId, GetProfileName(profileId), orders, showLoadindicator: true);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SaveProfileAPI(int profileId, string name, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders, bool showLoadindicator)
		{
			bool result;
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				UserSaveCustomProfileRequest request = new UserSaveCustomProfileRequest(name, orders);
				global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> apiCore = null;
				
				
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> aPICore = apiCore;
					return aPICore == null || (uint)(aPICore.CurrentState + -17) > 1u;
				});
				result = apiCore.CurrentState == global::Sekai.APIState.SuccessComplete;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::Sekai.Common1ButtonDialog dialog = OpenConnectionErrorDialog();
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => dialog.CurrentState != global::Sekai.DialogState.Closed);
				result = false;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SetProfileAPI(int profileId)
		{
			bool result;
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> apiCore = null;
				
				
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> aPICore = apiCore;
					return aPICore == null || (uint)(aPICore.CurrentState + -17) > 1u;
				});
				result = apiCore.CurrentState == global::Sekai.APIState.SuccessComplete;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::Sekai.Common1ButtonDialog dialog = OpenConnectionErrorDialog();
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => dialog.CurrentState != global::Sekai.DialogState.Closed);
				result = false;
			}
			return result;
		}

		

		public static global::Sekai.HonorBackgroundAndWordSelectDialog OpenHonorBackgroundAndWordSelectDialog(global::Sekai.HonorUtility.HonorGroupData groupData, global::System.Action<global::Sekai.HonorUtility.HonorCustomizeSelect> onSelected)
		{
			global::Sekai.HonorBackgroundAndWordSelectDialog honorBackgroundAndWordSelectDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorBackgroundAndWordSelectDialog>(global::Sekai.DialogType.HonorBackgroundAndWordSelectDialog, null, null);
			honorBackgroundAndWordSelectDialog.Setup(groupData, useSizeSelector: true);
			honorBackgroundAndWordSelectDialog.OnSelected = onSelected;
			honorBackgroundAndWordSelectDialog.ChangeDecideButtonSE("SE_UI_LAYER_ADD");
			return honorBackgroundAndWordSelectDialog;
		}

		

		public static global::Sekai.Common2ButtonDialog OpenCleanupDialog(global::System.Action<bool> callback)
		{
			return global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "WORD_SELECT_CLEANUP_TITLE", "MSG_CHECK_REVERT_BEFORE_EDIT", "WORD_REVERT_BEFORE_EDIT", "WORD_CANCEL", () =>
			{
				global::CP.SystemUtility.SafeCallback(callback, true);
			}, null);
		}

		

		

		public static global::Sekai.Common1ButtonDialog OpenConnectionErrorDialog()
		{
			return OpenConnectionErrorDialog(null);
		}

		public static global::Sekai.Common1ButtonDialog OpenConnectionErrorDialog(global::System.Action onClickOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_NETWORK_CONNECTION_ERROR", "WORD_CLOSE", onClickOk);
		}

		public static global::Sekai.Common1ButtonDialog OpneMaxPlaceContentCountDialog(global::System.Action onOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_MAX_PLACE_COUNT", "WORD_CLOSE", onOk);
		}

		public static global::Sekai.Common1ButtonDialog OpenCollectionUseLimitDialog(global::System.Action onOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonMediumDialog, "WORD_CUSTOM_PROFILE_COLLECTION_ALERT_TITLE", "MSG_CUSTOM_PROFILE_COLLECTION_ALERT", "WORD_OK", onOk);
		}

		public static void AddScreenSelectTemplate(ProfileTemplateLayoutData templateData, global::System.Action<global::Sekai.CustomProfile.ProfileCardData> onSelect)
		{
			
		}

		public static string GetFont(int id)
		{
			string result = string.Empty;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.ContainsKey(id))
			{
				result = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont[id].fontName;
			}
			return result;
		}

		public static string[] GetFont()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (MasterFont value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.Values)
			{
				list.Add(value.fontName);
			}
			return list.ToArray();
		}

		public static string GetFontName(int id)
		{
			return GetFontName()[id];
		}

		public static string[] GetFontName()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (MasterFont value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.Values)
			{
				list.Add(value.name);
			}
			return list.ToArray();
		}

		

		

		public static MasterTextColor GetMasterColorFromColorCode(string colorCode)
		{
			int length = colorCode.Length;
			string lower = ((length >= 8) ? colorCode.Remove(length + -2, 2) : colorCode).ToLower();
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.Values.ToList().Find((MasterTextColor x) => x.colorCode == lower);
		}

		public static MasterTextColor GetMasterColorFromColorId(int colorId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.TryGetValue(colorId, out var value))
			{
				return value;
			}
			MasterTextColor[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.Values.ToArray();
			if (array.Length == 0)
			{
				return value;
			}
			return array[0];
		}

		public static global::UnityEngine.Color GetColorFromColorId(int colorId)
		{
			return global::Sekai.ColorUtility.Create(GetMasterColorFromColorId(colorId).colorCode);
		}

		public static global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> GetSelectableUserHonor()
		{
			global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = new global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData>();
			foreach (global::Sekai.UserHonor value in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors.Values)
			{
				global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(value.honorId);
				if (masterHonor == null)
				{
					list = null;
					break;
				}
				global::Sekai.HonorUtility.ViewData viewData = new global::Sekai.HonorUtility.ViewData(masterHonor);
				if (viewData.HonorGroup.honorType == "birthday" && list.Any((global::Sekai.HonorUtility.ViewData x) =>
				{
					global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
					global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
					return honorGroup.id == honorGroup2.id;
				}))
				{
					if (list.Where((global::Sekai.HonorUtility.ViewData x) =>
					{
						global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
						global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
						return honorGroup.id == honorGroup2.id;
					}).Any((global::Sekai.HonorUtility.ViewData x) =>
					{
						if (x.GetHonorRarity() < viewData.GetHonorRarity())
						{
							return true;
						}
						if (x.GetHonorRarity() == viewData.GetHonorRarity())
						{
							global::Sekai.UserHonor userData = x.UserData;
							global::Sekai.UserHonor userData2 = viewData.UserData;
							return userData.level <= userData2.level;
						}
						return false;
					}))
					{
						int num = list.RemoveAll((global::Sekai.HonorUtility.ViewData x) =>
						{
							global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
							global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
							return honorGroup.id == honorGroup2.id;
						});
						list.Add(viewData);
					}
				}
				else
				{
					list.Add(viewData);
				}
			}
			return list;
		}

		public static void SetFont(global::TMPro.TextMeshProUGUI textMeshPro, int fontId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.ContainsKey(fontId))
			{
				textMeshPro.font = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::TMPro.TMP_FontAsset>("custom_profile/font", global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont[fontId].fontName);
			}
			else
			{
				global::CP.LogUtility.LogError("指定IDのフォントがないです");
			}
		}

		

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> GetValidateRemainCollectionResources(global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> collectionResources, global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource>(collectionResources.Count);
			if (collectionResources.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					ResourceType resourceType = collectionResources[num].ResourceType;
					int customProfileResourceId = collectionResources[num].customProfileResourceId;
					if (resourceType == ResourceType.collection)
					{
						dictionary.Add(customProfileResourceId, new UserCustomProfileResource(collectionResources[num]));
					}
					else
					{
						global::CP.LogUtility.LogError($"コレクションリソースではないリソースが含まれています。{customProfileResourceId},{collectionResources[num].ResourceType}");
					}
					if (num + 1 >= collectionResources.Count)
					{
						break;
					}
					num++;
				}
			}
			if (collections.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					CollectionData collectionData = collections[num2];
					if (collectionData != null)
					{
						UserCustomProfileResource userCustomProfileResource = dictionary[collectionData.id];
						userCustomProfileResource.quantity += -1;
					}
					if (num2 + 1 >= collections.Count)
					{
						break;
					}
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static global::System.Collections.IEnumerator GetCacheOrDownloadProfileThumbnailTexture(string imagePath, global::System.Action<global::UnityEngine.Texture2D> callback)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			string filePath = CacheDirectoryPath + "/" + imagePath;
			string path = filePath;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			if (!global::System.IO.Directory.Exists(directoryName))
			{
				global::System.IO.Directory.CreateDirectory(directoryName);
			}
			global::UnityEngine.Texture2D texture = null;
			if (global::System.IO.File.Exists(filePath))
			{
				byte[] data = global::System.IO.File.ReadAllBytes(filePath);
				texture = new global::UnityEngine.Texture2D(1, 1);
				texture.LoadImage(data);
				texture.Apply();
			}
			else
			{
				using global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				string text = BuildCardThumbnailAccessUrl(imagePath);
				global::UnityEngine.Networking.UnityWebRequest.ClearCookieCache(new global::System.Uri(text));
				client.Get(text, new global::UnityEngine.Networking.DownloadHandlerTexture());
				client.SendRequest();
				yield return client.WaitForResponse();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					texture = unityWebRequestClient.ResponseTexture;
				}
				else
				{
					global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
				}
				global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
				global::UnityEngine.Texture2D saveBuffer = new global::UnityEngine.Texture2D(texture.width, texture.height);
				saveBuffer.SetPixels32(texture.GetPixels32());
				saveBuffer.Apply();
				yield return waitForEndOfFrame;
				global::System.IO.File.WriteAllBytes(filePath, saveBuffer.EncodeToPNG());
				yield return waitForEndOfFrame;
				UnityEngine.Object.DestroyImmediate(saveBuffer);
				yield return waitForEndOfFrame;
			}
			callback(texture);
		}

		public static void CleanThumbnailCache()
		{
			if (global::System.IO.Directory.Exists(CacheDirectoryPath))
			{
				global::System.IO.Directory.Delete(CacheDirectoryPath, recursive: true);
			}
		}

		public static void DeleteThumbnailCache(string imagePath)
		{
			string path = CacheDirectoryPath + "/" + imagePath;
			if (global::System.IO.File.Exists(path))
			{
				global::System.IO.File.Delete(path);
			}
		}

		public static int GetOmikujiCountOf(int omikujiGroupId)
		{
			
			int num = 4;
			long num2 = 4L;
			int num3 = 0;
			
			return num3;
		}

		

		public static global::Sekai.UserMusicResult[] ExcludeLimitedTimeMusic(global::Sekai.UserMusicResult[] result)
		{
			global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterLimitedTimeMusics();
			return result.Where((global::Sekai.UserMusicResult x) => !limitedTimeMusics.Any((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) =>
			{
				global::Sekai.UserMusicResult userMusicResult = x;
				return limitedTimeMusic.musicId == userMusicResult.musicId;
			})).ToArray();
		}

		public static void OpenCantCopyCardSetDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_CANT_COPY_CARD_SET", "WORD_CLOSE", null);
		}

		public static bool IsCollectionSufficientForSave(int selectedProfileId, ProfileCardData cardData)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.UserCustomProfileResource>> list = (from x in GetValidateRemainCollectionResources(GetAllHasResourceUserData(ResourceType.collection, selectedProfileId), cardData.collections)
				where (uint)x.Value.quantity >> 31 != 0
				select x).ToList();
			int count = list.Count;
			if (count >= 1)
			{
				OpenNeedCollectionDialog(list);
			}
			return count < 1;
		}

		public static void OpenNeedCollectionDialog(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.UserCustomProfileResource>> remainResources)
		{
			global::Sekai.ResourceShortageDialog resourceShortageDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.ResourceShortageDialog>(global::Sekai.DialogType.ResourceShortageDialog, null);
			global::Sekai.ResourceShortageDialogCell.CellData[] array = new global::Sekai.ResourceShortageDialogCell.CellData[remainResources.Count];
			if (remainResources.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					remainResources[num].Deconstruct(out var _, out var value);
					global::Sekai.ResourceShortageDialogCell.CellData cellData = new global::Sekai.ResourceShortageDialogCell.CellData(new global::Sekai.UserResource(value.customProfileResourceId, Sekai.Constants.ResourceType.custom_profile_collection_resource, 0, 0), value.quantity);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (cellData != null && !(cellData is global::Sekai.ResourceShortageDialogCell.CellData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = cellData;
					if (num2 + 1L >= remainResources.Count)
					{
						break;
					}
					num++;
					num2++;
				}
				resourceShortageDialog.Setup(array);
				resourceShortageDialog.SetCollectionShortageText();
			}
			else
			{
				resourceShortageDialog.Setup(array);
				resourceShortageDialog.SetCollectionShortageText();
			}
		}

		public static void OpenCopyProfileCardDialog(string profileName, global::UnityEngine.Texture texture, global::System.Action onOk)
		{
			global::Sekai.CopyProfileCardDialog copyProfileCardDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.CopyProfileCardDialog>(global::Sekai.DialogType.CopyProfileCardDialog, null, "WORD_COPY", "WORD_CANCEL", onOk, null);
			copyProfileCardDialog.SetMessageBodyText(global::Sekai.WordingManager.GetFormat("MSG_COPY_CARD_CONFIRMATION", profileName));
			copyProfileCardDialog.Setup(texture);
		}
	}
}
