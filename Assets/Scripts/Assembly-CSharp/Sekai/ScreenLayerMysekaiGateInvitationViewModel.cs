using System;
using System.Collections.Generic;
using Sekai.Mysekai;

namespace Sekai
{
	public sealed class ScreenLayerMysekaiGateInvitationViewModel : global::System.IDisposable
	{
		private global::System.Action<int> _onSelectCharacter;

		private global::System.Action _onRefreshReserveWaitingTime;

		private global::System.Action _onReserve;

		private global::System.Action _onCancelReserve;

		private global::System.Action _onClickInfo;

		private global::System.Action<int> _onSwitchUnit;

		public UnitType UnitType { get; private set; }

		public int[] VisitGameCharacterUnitIdArray { get; private set; }

		public int GameCharacterUnitIdInInvitation { get; private set; }

		public bool InInvitation => GameCharacterUnitIdInInvitation > 0;

		public int SelectedGameCharacterUnitId { get; private set; }

		public bool IsSelected => SelectedGameCharacterUnitId > 0;

		public global::System.TimeSpan ReserveWaitingTime { get; private set; }

		public bool IsWaitingToReserve => ReserveWaitingTime > global::System.TimeSpan.Zero;

		public bool IsSelectable
		{
			get
			{
				if (GameCharacterUnitIdInInvitation > 0)
				{
					return false;
				}
				return !IsWaitingToReserve;
			}
		}

		public bool IsAllowedToReserve
		{
			get
			{
				if (GameCharacterUnitIdInInvitation <= 0)
				{
					if (IsWaitingToReserve)
					{
						return false;
					}
					return SelectedGameCharacterUnitId > 0;
				}
				return false;
			}
		}

		public bool ShowsInvitationMessage
		{
			get
			{
				if (GameCharacterUnitIdInInvitation > 0)
				{
					return false;
				}
				return !IsWaitingToReserve;
			}
		}

		public bool ShowsUnitTabList
		{
			get
			{
				if (IsShuffleGate)
				{
					return GameCharacterUnitIdInInvitation < 1;
				}
				return false;
			}
		}

		public bool IsShuffleGate { get; private set; }

		public global::Sekai.Mysekai.MysekaiGateViewType GateViewType => IsShuffleGate ? global::Sekai.Mysekai.MysekaiGateViewType.Shuffle : global::Sekai.Mysekai.MysekaiGateViewType.Unit;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UnitType> ShuffleGateUnitTypes { get; private set; }

		public int CurrentUnitIndex { get; private set; }

		public ScreenLayerMysekaiGateInvitationViewModel(UnitType unitType, int[] visitGameCharacterUnitIdArray, int gameCharacterUnitIdInInvitation, int selectedGameCharacterUnitId, global::System.TimeSpan reserveWaitingTime, bool isShuffleGate, global::System.Collections.Generic.IReadOnlyList<global::Sekai.UnitType> shuffleGateUnitTypes, global::System.Action<int> onSelectCharacter, global::System.Action onRefreshReserveWaitingTime, global::System.Action onReserve, global::System.Action onCancelReserve, global::System.Action onClickInfo, global::System.Action<int> onSwitchUnit = null)
		{
			VisitGameCharacterUnitIdArray = visitGameCharacterUnitIdArray;
			UnitType = unitType;
			GameCharacterUnitIdInInvitation = gameCharacterUnitIdInInvitation;
			SelectedGameCharacterUnitId = selectedGameCharacterUnitId;
			ReserveWaitingTime = reserveWaitingTime;
			IsShuffleGate = isShuffleGate;
			ShuffleGateUnitTypes = ((shuffleGateUnitTypes == null) ? global::System.Array.Empty<UnitType>() : shuffleGateUnitTypes);
			_onSelectCharacter = onSelectCharacter;
			_onRefreshReserveWaitingTime = onRefreshReserveWaitingTime;
			_onReserve = onReserve;
			_onCancelReserve = onCancelReserve;
			_onClickInfo = onClickInfo;
			_onSwitchUnit = onSwitchUnit;
		}

		public string GetToGameCharacterName()
		{
			int num = SelectedGameCharacterUnitId;
			if (num < 1)
			{
				num = GameCharacterUnitIdInInvitation;
				if (num >= 1)
				{
					return GetGameCharacterName(num);
				}
				return string.Empty;
			}
			return GetGameCharacterName(num);
		}

		private string GetGameCharacterName(int gameCharacterUnitId)
		{
			return CharacterUtility.GetMasterGameCharacter(CharacterUtility.GetMasterCharacterId(gameCharacterUnitId))?.FullNameEnglish;
		}

		public void SetGameCharacterUnitIdInInvitation(int gameCharacterUnitId)
		{
			GameCharacterUnitIdInInvitation = gameCharacterUnitId;
		}

		public void SetSelectedGameCharacterUnitId(int gameCharacterUnitId)
		{
			SelectedGameCharacterUnitId = gameCharacterUnitId;
		}

		public void SetReserveWaitingTime(global::System.TimeSpan reserveWaitingTime)
		{
			ReserveWaitingTime = reserveWaitingTime;
		}

		public void InvokeOnSelectCharacter(int gameCharacterUnitId)
		{
			_onSelectCharacter?.Invoke(gameCharacterUnitId);
		}

		public void InvokeOnRefreshReserveWaitingTime()
		{
			_onRefreshReserveWaitingTime?.Invoke();
		}

		public void InvokeOnReserve()
		{
			_onReserve?.Invoke();
		}

		public void InvokeOnCancelReserve()
		{
			_onCancelReserve?.Invoke();
		}

		public void InvokeOnClickInfo()
		{
			_onClickInfo?.Invoke();
		}

		public void InvokeOnSwitchUnit(int index)
		{
			_onSwitchUnit?.Invoke(index);
		}

		public void SetUnitType(UnitType unitType)
		{
			UnitType = unitType;
		}

		public void SetVisitGameCharacterUnitIdArray(int[] visitGameCharacterUnitIdArray)
		{
			VisitGameCharacterUnitIdArray = visitGameCharacterUnitIdArray;
		}

		public void SetCurrentUnitIndex(int currentUnitIndex)
		{
			CurrentUnitIndex = currentUnitIndex;
		}

		public void Dispose()
		{
			_onSelectCharacter = null;
			_onRefreshReserveWaitingTime = null;
			_onReserve = null;
			_onCancelReserve = null;
			_onClickInfo = null;
			_onSwitchUnit = null;
		}
	}
}
