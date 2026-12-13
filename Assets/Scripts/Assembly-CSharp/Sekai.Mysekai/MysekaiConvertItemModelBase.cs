using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public abstract class MysekaiConvertItemModelBase : IMysekaiConvertItemModel, global::System.IEquatable<global::Sekai.Mysekai.IMysekaiConvertItemModel>, global::System.IComparable<global::Sekai.Mysekai.IMysekaiConvertItemModel>
	{
		protected internal global::Sekai.UserResource[] _obtainUserResources;

		private readonly global::Sekai.ApiData.MasterMysekaiConvertItem _masterMysekaiConvertItem;

		public int Id { get; }

		public int ChoiceId { get; protected set; }

		public int RequiredConvertFixtureLevel { get; }

		public int OnceConvertLimit { get; }

		public long StartAt { get; }

		public long EndAt { get; }

		public bool IsReleased { get; private set; }

		public bool IsLimited { get; }

		public bool IsResetItem { get; }

		public bool HasConvertLimit { get; }

		public float ConvertMinutes { get; private set; }

		public string ObtainedItemName { get; protected set; }

		public string ObtainedItemDescription { get; protected set; }

		public int ObtainedItemQuantity { get; protected set; }

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertConsumedResourceModel> ConsumedUserResourceModelList { get; private set; }

		public bool EnoughConsumedResources => ConsumedUserResourceModelList?.All((MysekaiConvertConsumedResourceModel x) => x.IsEnoughResource) ?? false;

		public bool HasMultipleObtainResources => _obtainUserResources.Length > 1;

		public global::Sekai.UserResource SingleObtainResource => _obtainUserResources.FirstOrDefault();

		public bool IsAllowedToConvertStart { get; protected set; }

		public int ConvertCount { get; private set; }

		public int ConvertibleCount { get; private set; }

		public bool HasConvertibleCount => ConvertibleCount > 0;

		public int OnceConvertibleCount { get; private set; }

		protected MysekaiConvertItemModelBase(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem)
		{
			if (masterMysekaiConvertItem != null)
			{
				_masterMysekaiConvertItem = masterMysekaiConvertItem;
				Id = masterMysekaiConvertItem.id;
				RequiredConvertFixtureLevel = masterMysekaiConvertItem.requiredConvertFixtureLevel;
				OnceConvertLimit = masterMysekaiConvertItem.onceConvertLimit;
				long startAt = masterMysekaiConvertItem.startAt;
				long endAt = masterMysekaiConvertItem.endAt;
				StartAt = startAt;
				EndAt = endAt;
				IsResetItem = masterMysekaiConvertItem.IsResetItem;
				HasConvertLimit = masterMysekaiConvertItem.HasConvertLimit;
				SetupConvertibleCount();
				int num = RequiredConvertFixtureLevel;
				int currentConvertFixtureLevel = MysekaiConvertUtility.GetCurrentConvertFixtureLevel();
				long num2 = StartAt;
				IsReleased = num <= currentConvertFixtureLevel;
				IsLimited = num2 > 0L || EndAt > 0L;
				return;
			}
			throw new global::System.ArgumentNullException("masterMysekaiConvertItem is null");
		}

		public int GetOnceConvertMinutes()
		{
			bool flag = MysekaiUtility.HasMysekaiColorfulPass();
			int num = _masterMysekaiConvertItem.convertMinutes;
			if (flag)
			{
				float convertTimeDecreaseRate = MysekaiConvertUtility.GetConvertTimeDecreaseRate();
				int num2;
				if ((float)global::System.Math.Floor(convertTimeDecreaseRate * (float)num) == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(convertTimeDecreaseRate * (float)num);
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				num = num2;
			}
			return num;
		}

		public virtual void Setup(int convertCount)
		{
			ConvertCount = convertCount;
			ConvertMinutes = GetOnceConvertMinutes() * convertCount;
			ConsumedUserResourceModelList = GetConsumedResourceList(convertCount);
			IsAllowedToConvertStart = IsReleased && ConvertibleCount >= 1 && EnoughConsumedResources;
		}

		private int GetConvertMinutes(int convertCount)
		{
			return GetOnceConvertMinutes() * convertCount;
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertConsumedResourceModel> GetConsumedResourceList(int convertCount)
		{
			return from x in global::Sekai.Utility.ResourceBoxUtility.GetResources(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_convert_consumption", _masterMysekaiConvertItem.consumeResourceBoxId), convertCount)
				select new MysekaiConvertConsumedResourceModel(x);
		}

		private void SetupReleased()
		{
			IsReleased = RequiredConvertFixtureLevel <= MysekaiConvertUtility.GetCurrentConvertFixtureLevel();
		}

		private void SetupConvertibleCount()
		{
			int num3;
			int convertibleCount;
			if (HasConvertLimit)
			{
				global::Sekai.ApiData.UserMysekaiConvertItemHistory[] userMysekaiConvertItemHistories = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiConvertItemHistories;
				int num;
				if (userMysekaiConvertItemHistories != null)
				{
					global::Sekai.ApiData.UserMysekaiConvertItemHistory userMysekaiConvertItemHistory = userMysekaiConvertItemHistories.FirstOrDefault((global::Sekai.ApiData.UserMysekaiConvertItemHistory x) => x.mysekaiConvertItemId == Id);
					if (!IsRefreshed(userMysekaiConvertItemHistory))
					{
						num = userMysekaiConvertItemHistory?.convertCount ?? 0;
					}
					else
					{
						userMysekaiConvertItemHistory.convertCount = 0;
						num = 0;
					}
				}
				else
				{
					if (IsRefreshed(null))
					{
						throw new global::System.NullReferenceException();
					}
					num = 0;
				}
				int num2 = global::System.Math.Max(_masterMysekaiConvertItem.convertLimit - num, 0);
				int val = OnceConvertLimit;
				ConvertibleCount = num2;
				num3 = global::System.Math.Min(val, num2);
				convertibleCount = ConvertibleCount;
				OnceConvertibleCount = num3;
			}
			else
			{
				num3 = OnceConvertLimit;
				ConvertibleCount = int.MaxValue;
				OnceConvertibleCount = num3;
				convertibleCount = int.MaxValue;
			}
			int num4 = global::System.Math.Min(num3, EvaluateConvertibleCountWithUserResources(convertibleCount));
			OnceConvertibleCount = ((num4 <= 1) ? 1 : num4);
		}

		private bool IsRefreshed(global::Sekai.ApiData.UserMysekaiConvertItemHistory convertItemHistory)
		{
			if (convertItemHistory != null)
			{
				return _masterMysekaiConvertItem.RefreshType switch
				{
					global::Sekai.RefreshType.weekly => MysekaiUtility.HasCrossedWeeklyRefresh(convertItemHistory.lastConvertStartAt), 
					global::Sekai.RefreshType.monthly => MysekaiUtility.HasCrossedMonthlyRefresh(convertItemHistory.lastConvertStartAt), 
					_ => false, 
				};
			}
			return false;
		}

		private int EvaluateConvertibleCountWithUserResources(int convertibleCount)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> resources = global::Sekai.Utility.ResourceBoxUtility.GetResources(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_convert_consumption", _masterMysekaiConvertItem.consumeResourceBoxId), 1);
			int[] array = resources.Select(global::Sekai.Utility.UserDataUtility.GetHaveQuantity).ToArray();
			if (convertibleCount < 2)
			{
				return convertibleCount;
			}
			int num = 1;
			while (true)
			{
				int num2 = 0;
				long num3 = 0L;
				while (num2 < resources.Count)
				{
					if (array[(nint)num3] >= resources[num2].quantity * num)
					{
						num2++;
						num3++;
						continue;
					}
					return num + -1;
				}
				if (num + 1 == convertibleCount)
				{
					break;
				}
				num++;
			}
			return convertibleCount;
		}

		public bool IsDisplayable()
		{
			if (IsLimited)
			{
				long num = StartAt;
				if (num >= 1L)
				{
					long num2 = EndAt;
					if (num2 >= 1L)
					{
						return global::Sekai.TimeUtility.IsWithinCurrentTime(num, num2);
					}
					return global::Sekai.TimeUtility.IsPassedCurrentTime(num);
				}
				return false;
			}
			return true;
		}

		public bool Equals(IMysekaiConvertItemModel other)
		{
			if (other != null)
			{
				if (Id != other.Id)
				{
					return false;
				}
				return ChoiceId == other.ChoiceId;
			}
			return false;
		}

		public int CompareTo(IMysekaiConvertItemModel other)
		{
			if (ConvertibleCount <= 0)
			{
				if (other.HasConvertibleCount)
				{
					return 1;
				}
				if (ConvertibleCount < 1)
				{
					goto IL_009f;
				}
			}
			if (other.HasConvertibleCount)
			{
				goto IL_009f;
			}
			return -1;
			IL_015d:
			if (!EnoughConsumedResources && other.EnoughConsumedResources)
			{
				return 1;
			}
			if (EnoughConsumedResources)
			{
				if (other.EnoughConsumedResources)
				{
					return Id.CompareTo(other.Id);
				}
				return -1;
			}
			return Id.CompareTo(other.Id);
			IL_009f:
			if (!IsReleased)
			{
				if (other.IsReleased)
				{
					return 1;
				}
				if (!IsReleased)
				{
					goto IL_015d;
				}
			}
			if (other.IsReleased)
			{
				goto IL_015d;
			}
			return -1;
		}

		public bool IsMatch(int tabId)
		{
			return _masterMysekaiConvertItem.mysekaiConvertItemTabId == tabId;
		}

		public global::System.DateTime GetResetAt()
		{
			return _masterMysekaiConvertItem.RefreshType switch
			{
				global::Sekai.RefreshType.monthly => global::Sekai.TimeUtility.GetNextMonthFirst(), 
				global::Sekai.RefreshType.weekly => MysekaiUtility.GetWeeklyRefreshDateTime(), 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
		}

		public global::System.DateTime GetEndAt()
		{
			return global::Sekai.TimeUtility.TimestampToDateTime(_masterMysekaiConvertItem.endAt);
		}

		protected abstract string GetObtainedItemDescription();

		public void SetupObtainUserResources(global::Sekai.UserResource[] userResources)
		{
			_obtainUserResources = userResources;
		}
	}
}
