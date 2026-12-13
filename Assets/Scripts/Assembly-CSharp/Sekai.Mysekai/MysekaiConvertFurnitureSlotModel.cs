using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureSlotModel
	{
		private bool _isErrorLogUserDataManagerNull;

		private bool _isErrorLogPrintUserMysekaiConvertSlotsNull;

		private global::Sekai.ApiData.UserMysekaiConvertSlot _userMysekaiConvertSlot;

		public readonly bool IsExtendedByMysekaiColorfulPass;

		public int SlotId { get; }

		public MysekaiConvertSlotState SlotState { get; private set; }

		public int TotalConvertCount { get; private set; }

		public int ReceivedCount { get; private set; }

		public int RemainingConvertCount { get; private set; }

		public int TotalCompletedConvertCount { get; private set; }

		public int CurrentCompletedConvertCount { get; private set; }

		public global::System.TimeSpan RemainingTimeToCompleteConvert { get; private set; } = global::System.TimeSpan.Zero;

		public float NormalizedProgressTime { get; private set; }

		public int ConsumedJewelQuantityForShorten { get; private set; }

		public bool IsReceivable => CurrentCompletedConvertCount > 0;

		public bool IsProcessing => SlotState == MysekaiConvertSlotState.Processing;

		public IMysekaiConvertItemModel ConvertItemModel { get; private set; }

		public bool IsReleasedShorten { get; }

		public int ReleasedShortenFixtureLevel { get; }

		public int ChoiceId => _userMysekaiConvertSlot?.choiceId ?? 0;

		public MysekaiConvertFurnitureSlotModel(int slotId)
		{
			SlotId = slotId;
			IsExtendedByMysekaiColorfulPass = MysekaiConvertUtility.IsExtendedSlotByMysekaiColorfulPass(slotId);
			SetupSlotState();
			IsReleasedShorten = MysekaiConvertUtility.IsReleasedShorten();
			ReleasedShortenFixtureLevel = MysekaiConvertUtility.GetReleasedShortenFixtureLevel();
		}

		public void UpdateSlot()
		{
			SetupSlotState();
		}

		[return: global::System.Diagnostics.CodeAnalysis.NotNullAttribute]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]> GetObtainResourcesDictionary()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]>();
			if (_userMysekaiConvertSlot != null)
			{
				int num = global::System.Math.Min(TotalCompletedConvertCount, TotalConvertCount);
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]> item in _userMysekaiConvertSlot.ConvertObtainResourcesToDictionary())
				{
					if (num >= item.Key && ReceivedCount < item.Key)
					{
						dictionary.Add(item.Key, item.Value);
					}
				}
			}
			return dictionary;
		}

		internal void SetupSlotState()
		{
			bool isLogPrintedHolder = default;
			ref bool isLogPrinted = ref isLogPrintedHolder;
			string message;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiConvertSlots != null)
				{
					_userMysekaiConvertSlot = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiConvertSlot(SlotId);
					global::Sekai.ApiData.UserMysekaiConvertSlot userMysekaiConvertSlot = _userMysekaiConvertSlot;
					if (userMysekaiConvertSlot != null)
					{
						RemainingConvertCount = (TotalConvertCount = userMysekaiConvertSlot.convertCount) - (ReceivedCount = userMysekaiConvertSlot.receivedProgress);
						ConvertItemModel = MysekaiConvertUtility.CreateMysekaiConvertItemModel(userMysekaiConvertSlot.mysekaiConvertItemId, userMysekaiConvertSlot.choiceId);
						int progress = global::System.Math.Min(TotalCompletedConvertCount + 1, TotalConvertCount);
						global::Sekai.UserResource[] obtainResources = _userMysekaiConvertSlot.GetObtainResources(progress);
						ConvertItemModel.SetupObtainUserResources(obtainResources);
						switch (_userMysekaiConvertSlot.ConvertSlotStatus)
						{
						case global::Sekai.MysekaiConvertSlotStatus.processing:
							SetupInProcessing();
							break;
						case global::Sekai.MysekaiConvertSlotStatus.complete:
							SetupInComplete();
							break;
						}
						CurrentCompletedConvertCount = TotalCompletedConvertCount - ReceivedCount;
						SetupConsumedJewelQuantityForShorten();
					}
					else
					{
						SetupInEmpty();
					}
					return;
				}
				isLogPrinted = ref _isErrorLogPrintUserMysekaiConvertSlotsNull;
				message = "UserDataManager.Instance.UserMysekaiConvertSlots存在しないため、スロットの状態を設定ができません";
			}
			else
			{
				isLogPrinted = ref _isErrorLogUserDataManagerNull;
				message = "UserDataManager.Instanceが存在しないため、スロットの状態を設定ができません";
			}
			LogErrorOnce(message, ref isLogPrinted);
		}

		private void LogErrorOnce(string message, ref bool isLogPrinted)
		{
			if (!isLogPrinted)
			{
				global::CP.LogUtility.LogError(message);
				isLogPrinted = true;
			}
		}

		private void SetupInEmpty()
		{
			if (IsExtendedByMysekaiColorfulPass)
			{
				if (MysekaiUtility.HasMysekaiColorfulPass())
				{
					SetupInReady();
				}
				else
				{
					SetupInLocked();
				}
			}
			else
			{
				SetupInReady();
			}
		}

		private void SetupInLocked()
		{
			ConvertItemModel = null;
			SlotState = MysekaiConvertSlotState.Locked;
			ReceivedCount = 0;
			RemainingConvertCount = 0;
			TotalConvertCount = 0;
			global::System.TimeSpan zero = global::System.TimeSpan.Zero;
			NormalizedProgressTime = 0f;
			TotalCompletedConvertCount = 0;
			RemainingTimeToCompleteConvert = zero;
		}

		private void SetupInReady()
		{
			ConvertItemModel = null;
			SlotState = MysekaiConvertSlotState.Ready;
			ReceivedCount = 0;
			RemainingConvertCount = 0;
			TotalConvertCount = 0;
			global::System.TimeSpan zero = global::System.TimeSpan.Zero;
			NormalizedProgressTime = 0f;
			TotalCompletedConvertCount = 0;
			RemainingTimeToCompleteConvert = zero;
		}

		private void SetupInProcessing()
		{
			SlotState = MysekaiConvertSlotState.Processing;
			UpdateInProcessing();
			if (RemainingTimeToCompleteConvert <= global::System.TimeSpan.Zero)
			{
				SetupInComplete();
			}
		}

		private void UpdateInProcessing()
		{
			long currentTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
			long num = global::Sekai.TimeUtility.MinuteToTimestamp(_userMysekaiConvertSlot.onceConvertMinutes);
			long num2 = _userMysekaiConvertSlot.convertStartAt + num * TotalConvertCount;
			global::System.TimeSpan timeSpan = global::Sekai.TimeUtility.TimestampToDateTime(num2) - global::Sekai.TimeUtility.GetCurrentTime();
			global::Sekai.ApiData.UserMysekaiConvertSlot userMysekaiConvertSlot = _userMysekaiConvertSlot;
			RemainingTimeToCompleteConvert = timeSpan;
			long convertStartAt = userMysekaiConvertSlot.convertStartAt;
			int num3 = TotalConvertCount;
			long num4 = convertStartAt + num * ReceivedCount;
			num2 -= num4;
			long num5 = currentTimestamp - num4;
			float num11;
			if (!((float)num5 / (float)num2 < 0f))
			{
				float num6 = (float)num5 / (float)num2;
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				num11 = 0f;
			}
			NormalizedProgressTime = num11;
			if (num >= 1L)
			{
				long num12 = currentTimestamp - convertStartAt;
				long num13 = num;
				long num14 = num12;
				num3 = global::System.Math.Min((int)((num13 switch
				{
					0L => 0L, 
					-1L => -num14, 
					_ => num14 / num13, 
				}) & 0xFFFFFFFFL), num3);
			}
			TotalCompletedConvertCount = num3;
		}

		private void SetupInComplete()
		{
			SlotState = MysekaiConvertSlotState.Complete;
			int num = TotalConvertCount;
			global::System.TimeSpan zero = global::System.TimeSpan.Zero;
			NormalizedProgressTime = 1f;
			TotalCompletedConvertCount = num;
			RemainingTimeToCompleteConvert = zero;
		}

		private void SetupConsumedJewelQuantityForShorten()
		{
			double totalMinutes = ((global::System.TimeSpan)RemainingTimeToCompleteConvert).TotalMinutes;
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_convert_time_shorten_consume_jewel_per_minute");
			int num = masterConfigToInt;
			int num2;
			if (global::System.Math.Ceiling(totalMinutes) == double.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				double num3 = global::System.Math.Ceiling(totalMinutes);
				num2 = ((num3 == num3) ? ((!(num3 < 2147483648.0)) ? int.MaxValue : ((num3 > -2147483648.0) ? ((int)num3) : int.MinValue)) : 0);
			}
			ConsumedJewelQuantityForShorten = num * num2;
		}
	}
}
