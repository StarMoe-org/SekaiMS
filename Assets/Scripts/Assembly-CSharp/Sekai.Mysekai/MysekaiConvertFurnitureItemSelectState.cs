using System;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectState : global::Sekai.FSM.IState, global::System.IDisposable
	{
		private readonly MysekaiConvertFurnitureItemSelectView _itemSelectView;

		private global::System.Action<int, global::Sekai.Mysekai.IMysekaiConvertItemModel> _onConvertStart;

		public MysekaiConvertFurnitureItemSelectState(MysekaiConvertFurnitureItemSelectView itemSelectView, global::System.Action<int, global::Sekai.Mysekai.IMysekaiConvertItemModel> onConvertStart)
		{
			_itemSelectView = itemSelectView;
			_onConvertStart = onConvertStart;
		}

		public void Setup(int convertSlotId)
		{
			_itemSelectView.Setup(convertSlotId, OnConvertStart);
		}

		public void OnEnter()
		{
			SetupItemSelectView();
		}

		public void OnUpdate()
		{
		}

		public void OnExit()
		{
			_itemSelectView.Hide();
		}

		private void SetupItemSelectView()
		{
			_itemSelectView.Refresh();
			_itemSelectView.Show();
		}

		private void OnConvertStart(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
		{
			_onConvertStart?.Invoke(convertSlotId, convertItemModel);
		}

		public void Dispose()
		{
			_itemSelectView.Dispose();
			_onConvertStart = null;
		}
	}
}
