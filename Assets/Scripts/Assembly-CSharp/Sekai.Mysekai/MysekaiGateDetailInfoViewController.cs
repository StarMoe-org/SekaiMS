using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateDetailInfoViewController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitDetailInfoView _unitDetailInfoView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateSkinDetailInfoView _skinDetailInfoView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateShuffleDetailInfoView _shuffleDetailInfoView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateInvitationDetailInfoView _invitationDetailInfoView;

		private IMysekaiGateDetailInfoView _currentDetailInfoView;

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiGateDetailInfoView> DetailInfoViews
		{
			get
			{
				yield return _unitDetailInfoView;
				yield return _shuffleDetailInfoView;
				yield return _skinDetailInfoView;
				yield return _invitationDetailInfoView;
			}
		}

		public void Setup(MysekaiGateUnitDetailInfoViewDataModel viewDataModel)
		{
			_unitDetailInfoView.Setup(viewDataModel);
		}

		public void Setup(MysekaiGateShuffleDetailInfoViewDataModel viewDataModel)
		{
			_shuffleDetailInfoView.Setup(viewDataModel);
		}

		public void Setup(MysekaiGateSkinDetailInfoViewDataModel viewDataModel)
		{
			_skinDetailInfoView.Setup(viewDataModel);
		}

		public void Setup(MysekaiGateInvitationDetailInfoViewDataModel viewDataModel)
		{
			_invitationDetailInfoView.Setup(viewDataModel);
		}

		public void SwitchDetailInfoView(MysekaiGateViewType viewType)
		{
			foreach (IMysekaiGateDetailInfoView detailInfoView in DetailInfoViews)
			{
				detailInfoView.Hide();
			}
			_currentDetailInfoView = viewType switch
			{
				MysekaiGateViewType.Shuffle => (IMysekaiGateDetailInfoView)_shuffleDetailInfoView, 
				MysekaiGateViewType.Unit => _unitDetailInfoView, 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
			_currentDetailInfoView.Show();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayLevelUpEffectAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			try
			{
				await _unitDetailInfoView.PlayLevelUpEffectAsync(cancellationToken);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void Release()
		{
			foreach (IMysekaiGateDetailInfoView detailInfoView in DetailInfoViews)
			{
				detailInfoView.Release();
			}
		}
	}
}
