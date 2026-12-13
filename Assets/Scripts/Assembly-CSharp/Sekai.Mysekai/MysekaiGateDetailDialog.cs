using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateDetailDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private MysekaiGateDetailUnitContentView _unitContentView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateDetailShuffleContentView _shuffleContentView;

		public void Setup(MysekaiGateDetailDialogViewDataModel viewDataModel)
		{
			_unitContentView.gameObject.SetActive(!viewDataModel.IsShuffleGate);
			_shuffleContentView.gameObject.SetActive(viewDataModel.IsShuffleGate);
			if (viewDataModel.IsShuffleGate)
			{
				_shuffleContentView.Setup(viewDataModel);
			}
			else
			{
				_unitContentView.Setup(viewDataModel);
			}
		}

		public override void Close()
		{
			_unitContentView.Dispose();
			_shuffleContentView.Dispose();
			base.Close();
		}
	}
}
