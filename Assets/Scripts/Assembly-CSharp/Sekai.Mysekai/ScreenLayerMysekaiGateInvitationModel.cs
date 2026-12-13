using System;
using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiGateInvitationModel : global::System.IDisposable
	{
		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, int[]> _unitGateVisitCharacterCache = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, int[]>();

		private static readonly global::Sekai.UnitType[] ShuffleGateUnitTypeOrder = new global::Sekai.UnitType[5]
		{
			global::Sekai.UnitType.light_sound,
			global::Sekai.UnitType.idol,
			global::Sekai.UnitType.street,
			global::Sekai.UnitType.theme_park,
			global::Sekai.UnitType.school_refusal
		};

		private static readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.UnitType> ShuffleGateUnitTypeOrderReadOnly = global::System.Array.AsReadOnly(ShuffleGateUnitTypeOrder);

		private global::Sekai.ScreenLayerMysekaiGateInvitationViewModel _viewModel;

		public bool IsShuffleGate { get; private set; }

		public MysekaiGateViewType GateViewType => IsShuffleGate ? MysekaiGateViewType.Shuffle : MysekaiGateViewType.Unit;

		public global::Sekai.UnitType UnitType { get; private set; }

		public int[] VisitGameCharacterUnitIdArray { get; private set; }

		public int CurrentUnitIndex { get; private set; }

		public int GameCharacterUnitIdInInvitation { get; private set; }

		public int SelectedGameCharacterUnitId { get; private set; }

		public global::System.TimeSpan ReserveWaitingTime { get; private set; }

		public global::Sekai.ScreenLayerMysekaiGateInvitationViewModel ViewModel => _viewModel;

		public void Setup()
		{
			MysekaiGateModel gateModelInSetting = MysekaiGateUtility.GetGateModelInSetting();
			int[] array;
			if (IsShuffleGate = gateModelInSetting.IsShuffleGate)
			{
				CurrentUnitIndex = ResolveInitialUnitIndex(gateModelInSetting.GameCharacterUnitIdInInvitation);
				int num = CurrentUnitIndex;
				array = GetUnitGateVisitCharacters(UnitType = ShuffleGateUnitTypeOrder[num]);
			}
			else
			{
				UnitType = gateModelInSetting.UnitType;
				array = gateModelInSetting.VisitGameCharacterUnitIdArray;
			}
			VisitGameCharacterUnitIdArray = array;
			int gameCharacterUnitIdInInvitation = gateModelInSetting.GameCharacterUnitIdInInvitation;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			GameCharacterUnitIdInInvitation = gameCharacterUnitIdInInvitation;
			viewModel?.SetGameCharacterUnitIdInInvitation(gameCharacterUnitIdInInvitation);
			RefreshReserveWaitingTime();
		}

		public void Refresh()
		{
			int gameCharacterUnitIdInInvitation = MysekaiGateUtility.GetGateModelInSetting().GameCharacterUnitIdInInvitation;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			GameCharacterUnitIdInInvitation = gameCharacterUnitIdInInvitation;
			if (viewModel != null)
			{
				viewModel.SetGameCharacterUnitIdInInvitation(gameCharacterUnitIdInInvitation);
				global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel2 = _viewModel;
				if (viewModel2 == null)
				{
					RefreshReserveWaitingTime();
					return;
				}
				viewModel2.SetSelectedGameCharacterUnitId(SelectedGameCharacterUnitId);
			}
			RefreshReserveWaitingTime();
		}

		public void CreateViewModel(global::System.Action<int> onSelectCharacter, global::System.Action onRefreshReserveWaitingTime, global::System.Action onReserve, global::System.Action onCancelReserve, global::System.Action onClickInfo, global::System.Action<int> onSwitchUnit = null)
		{
			_viewModel = new global::Sekai.ScreenLayerMysekaiGateInvitationViewModel(UnitType, VisitGameCharacterUnitIdArray, GameCharacterUnitIdInInvitation, SelectedGameCharacterUnitId, ReserveWaitingTime, IsShuffleGate, ShuffleGateUnitTypeOrderReadOnly, onSelectCharacter, onRefreshReserveWaitingTime, onReserve, onCancelReserve, onClickInfo, onSwitchUnit);
			_viewModel.SetCurrentUnitIndex(CurrentUnitIndex);
		}

		public void SetSelectedGameCharacterUnitId(int gameCharacterUnitId)
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			SelectedGameCharacterUnitId = gameCharacterUnitId;
			viewModel?.SetSelectedGameCharacterUnitId(gameCharacterUnitId);
		}

		public void ResetSelectedGameCharacterUnitId()
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			SelectedGameCharacterUnitId = 0;
			viewModel?.SetSelectedGameCharacterUnitId(0);
		}

		public void SetGameCharacterUnitIdInInvitation(int gameCharacterUnitId)
		{
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			GameCharacterUnitIdInInvitation = gameCharacterUnitId;
			viewModel?.SetGameCharacterUnitIdInInvitation(gameCharacterUnitId);
		}

		public void RefreshReserveWaitingTime()
		{
			global::System.TimeSpan reserveWaitingTime = MysekaiGateUtility.GetReserveWaitingTime();
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			ReserveWaitingTime = reserveWaitingTime;
			viewModel?.SetReserveWaitingTime(reserveWaitingTime);
		}

		public void SwitchToUnit(int index)
		{
			if ((uint)index >> 31 << 31 == 0 && IsShuffleGate && ShuffleGateUnitTypeOrder.Length > index)
			{
				CurrentUnitIndex = index;
				ApplyCurrentUnit();
			}
		}

		private void ApplyCurrentUnit()
		{
			VisitGameCharacterUnitIdArray = GetUnitGateVisitCharacters(UnitType = ShuffleGateUnitTypeOrder[CurrentUnitIndex]);
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = _viewModel;
			if (viewModel != null)
			{
				viewModel.SetUnitType(UnitType);
				global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel2 = _viewModel;
				if (viewModel2 != null)
				{
					viewModel2.SetVisitGameCharacterUnitIdArray(VisitGameCharacterUnitIdArray);
					_viewModel?.SetCurrentUnitIndex(CurrentUnitIndex);
				}
			}
		}

		private int ResolveInitialUnitIndex(int gameCharacterUnitIdInInvitation)
		{
			int num;
			if (gameCharacterUnitIdInInvitation >= 1)
			{
				num = global::System.Array.IndexOf(ShuffleGateUnitTypeOrder, global::Sekai.CharacterUtility.GetCharacterUnitType(gameCharacterUnitIdInInvitation));
				if ((uint)num >> 31 << 31 != 0)
				{
					num = 0;
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private int[] GetUnitGateVisitCharacters(global::Sekai.UnitType unitType)
		{
			int[] array;
			if (_unitGateVisitCharacterCache.TryGetValue(unitType, out var value))
			{
				array = value;
			}
			else
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateByUnitType(unitType) != null)
				{
					array = MysekaiGateUtility.CreateMysekaiGateModel(unitType).VisitGameCharacterUnitIdArray;
					if (array == null)
					{
						array = global::System.Array.Empty<int>();
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"ユニットゲートのマスタが見つかりません. unitType: {unitType}");
					array = global::System.Array.Empty<int>();
				}
				_unitGateVisitCharacterCache[unitType] = array;
			}
			return array;
		}

		public void Dispose()
		{
			_viewModel?.Dispose();
		}
	}
}
