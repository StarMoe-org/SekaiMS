using System;
using System.Linq;
using CP;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectDetailViewModel : global::System.IDisposable
	{
		public readonly int ConvertSlotId;

		private global::System.Action _onConvertStart;

		public IMysekaiConvertItemModel ConvertItemModel { get; }

		public MysekaiConvertFurnitureConsumedResourceCell.ViewData[] ConsumedResourceCellDataList { get; private set; }

		public int OnceConvertMinCount => 1;

		public string ConvertTimeString { get; private set; }

		public int ConvertCount => ConvertItemModel.ConvertCount;

		public bool IsAllowedToConvertStart { get; private set; }

		public bool IsResetItem => ConvertItemModel.IsResetItem;

		public bool IsLimited => ConvertItemModel?.IsLimited ?? false;

		public bool HasConvertLimit => ConvertItemModel.HasConvertLimit;

		public int ConvertibleCount => ConvertItemModel.ConvertibleCount;

		public bool HasConvertibleCount => ConvertItemModel.HasConvertibleCount;

		public bool EnoughConsumedResources => ConvertItemModel.EnoughConsumedResources;

		public bool IsReleased => ConvertItemModel.IsReleased;

		public bool IsEmpty => ConvertItemModel == null;

		public MysekaiConvertFurnitureItemSelectDetailViewModel(int convertSlotId, IMysekaiConvertItemModel convertItemModel, global::System.Action onConvertStart)
		{
			ConvertSlotId = convertSlotId;
			ConvertItemModel = convertItemModel;
			_onConvertStart = onConvertStart;
		}

		public void Setup(int convertCount = 1)
		{
			IMysekaiConvertItemModel mysekaiConvertItemModel = ConvertItemModel;
			if (mysekaiConvertItemModel != null)
			{
				mysekaiConvertItemModel.Setup(convertCount);
				ConsumedResourceCellDataList = ConvertItemModel.ConsumedUserResourceModelList.Select((MysekaiConvertConsumedResourceModel x) => new MysekaiConvertFurnitureConsumedResourceCell.ViewData(x)).ToArray();
				bool isAllowedToConvertStart = ConvertItemModel.IsAllowedToConvertStart;
				IMysekaiConvertItemModel mysekaiConvertItemModel2 = ConvertItemModel;
				IsAllowedToConvertStart = isAllowedToConvertStart;
				ConvertTimeString = global::System.TimeSpan.FromMinutes(mysekaiConvertItemModel2.ConvertMinutes).ToTimeString();
			}
			else
			{
				SetupEmpty();
			}
		}

		private void SetupEmpty()
		{
			ConsumedResourceCellDataList = global::System.Array.Empty<MysekaiConvertFurnitureConsumedResourceCell.ViewData>();
			IsAllowedToConvertStart = false;
			ConvertTimeString = string.Empty;
		}

		public void InvokeConvertStart()
		{
			_onConvertStart?.Invoke();
		}

		public string GetResetAtMessage()
		{
			try
			{
				return ConvertItemModel.GetResetAt().ToString("MM/dd HH:mm");
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return string.Empty;
			}
		}

		public string GetEndAtMessage()
		{
			try
			{
				return ConvertItemModel.GetEndAt().ToString("MM/dd HH:mm");
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return string.Empty;
			}
		}

		public bool ShowsNotEnoughResourceBalloon()
		{
			IMysekaiConvertItemModel mysekaiConvertItemModel = ConvertItemModel;
			if (mysekaiConvertItemModel != null)
			{
				if (!mysekaiConvertItemModel.IsReleased)
				{
					return false;
				}
				if (!ConvertItemModel.HasConvertibleCount)
				{
					return false;
				}
				IMysekaiConvertItemModel mysekaiConvertItemModel2 = ConvertItemModel;
				if (mysekaiConvertItemModel2 == null)
				{
					return false;
				}
				return !mysekaiConvertItemModel2.EnoughConsumedResources;
			}
			return false;
		}

		public bool ShowsShortenByJoinedPassBalloon()
		{
			return MysekaiUtility.HasMysekaiColorfulPass();
		}

		public string GetShortenByJoinedPassMessage()
		{
			return string.Format(global::Sekai.WordingManager.Get("FORMAT_CONVERT_SHORTEN_TIME_HAVE_JOINED_PASS"), MysekaiConvertUtility.GetConvertTimeDecreaseRate() * 100f);
		}

		public int GetOnceConvertibleCount()
		{
			return MysekaiConvertUtility.GetOnceConvertibleCount(ConvertSlotId, ConvertItemModel);
		}

		public void Dispose()
		{
			_onConvertStart = null;
		}
	}
}
