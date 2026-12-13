using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateListViewController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitListView _unitListView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateSkinListView _skinListView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateShuffleListView _shuffleListView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateInvitationListView _invitationListView;

		private IMysekaiGateListView _currentListView;

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiGateListView> GateListViews
		{
			get
			{
				yield return _unitListView;
				yield return _shuffleListView;
				yield return _skinListView;
				yield return _invitationListView;
			}
		}

		public void Setup(MysekaiGateUnitListCell.ViewData[] unitListCellViewDataArray)
		{
			_unitListView.Setup(unitListCellViewDataArray);
		}

		public void Setup(MysekaiGateShuffleListCell.ViewData[] shuffleListCellViewDataArray)
		{
			_shuffleListView.Setup(shuffleListCellViewDataArray);
		}

		public void Setup(MysekaiGateSkinListCell.ViewData[] skinListCellViewDataArray)
		{
			_skinListView.Setup(skinListCellViewDataArray);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySkinReleaseEffectAsync(int mysekaiGateSkinId, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _skinListView.PlaySkinReleaseEffectAsync(mysekaiGateSkinId, cancellationToken);
		}

		public void Setup(MysekaiGateInvitationListCell.ViewData[] invitationListCellViewDataArray)
		{
			_invitationListView.Setup(invitationListCellViewDataArray);
		}

		public void SwitchListView(MysekaiGateViewType viewType)
		{
			foreach (IMysekaiGateListView gateListView in GateListViews)
			{
				gateListView.Hide();
			}
			_currentListView = viewType switch
			{
				MysekaiGateViewType.Shuffle => (IMysekaiGateListView)_shuffleListView, 
				MysekaiGateViewType.Unit => _unitListView, 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
			_currentListView.Show();
		}
	}
}
