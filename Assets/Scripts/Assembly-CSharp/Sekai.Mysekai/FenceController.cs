namespace Sekai.Mysekai
{
	public class FenceController
	{
		private readonly FenceConnectData _connectData;

		private readonly FenceView _view;

		public FenceController(FenceConnectData connectData, FenceView view)
		{
			_connectData = connectData;
			_view = view;
		}

		public void UpdateConnectData()
		{
			_connectData.Update();
		}

		public void Connect()
		{
			_view.HideAll();
			ConnectCenter();
			ConnectCenterUp();
			ConnectRightUp();
			ConnectLeftUp();
			ConnectRight();
			ConnectLeft();
			ConnectCenterDown();
			ConnectRightDown();
			ConnectLeftDown();
		}

		private void ConnectCenter()
		{
			bool flag = CanShowPole();
			_view.SwitchPole(PoleType.CENTER, flag);
			_view.SwitchWing(WingType.DEFAULT, !flag);
			bool CanShowPole()
			{
				bool flag2 = _connectData.CanConnectRight();
				bool flag3 = _connectData.CanConnectLeft();
				return _connectData.CanConnectCenterUp() != _connectData.CanConnectCenterDown() || !flag2 || !flag3;
			}
		}

		private void ConnectCenterUp()
		{
			bool active = _connectData.CanConnectCenterUp();
			_view.SwitchPole(PoleType.CENTER_UP, active);
			_view.SwitchWing(WingType.SHORT_CENTER_UP, active);
		}

		private void ConnectRightUp()
		{
			bool active = _connectData.CanConnectRightUp();
			_view.SwitchPole(PoleType.RIGHT_UP, active);
			_view.SwitchWing(WingType.SHORT_RIGHT_UP, active);
		}

		private void ConnectLeftUp()
		{
			bool active = _connectData.CanConnectLeftUp();
			_view.SwitchPole(PoleType.LEFT_UP, active);
			_view.SwitchWing(WingType.SHORT_LEFT_UP, active);
		}

		private bool ShowRightShortWing()
		{
			if (_connectData.CanConnectRight())
			{
				bool flag = _connectData.CanConnectCenterUp();
				bool flag2 = _connectData.CanConnectCenterDown();
				if (flag || flag2)
				{
					return true;
				}
				return !_connectData.CanConnectLeft();
			}
			return false;
		}

		private bool ShowLeftShortWing()
		{
			if (_connectData.CanConnectLeft())
			{
				bool flag = _connectData.CanConnectCenterUp();
				bool flag2 = _connectData.CanConnectCenterDown();
				if (flag || flag2)
				{
					return true;
				}
				return !_connectData.CanConnectRight();
			}
			return false;
		}

		private void ConnectRight()
		{
			bool active = _connectData.CanConnectRight();
			Direction direction = _connectData._layoutData.Direction;
			FenceView view = _view;
			if ((byte)((uint)direction >> (1 & 7)) << 1 != 2)
			{
				active = false;
			}
			view.SwitchPole(PoleType.RIGHT, active);
			_view.SwitchWing(WingType.SHORT_RIGHT, ShowRightShortWing());
		}

		private void ConnectLeft()
		{
			bool active = _connectData.CanConnectLeft();
			Direction direction = _connectData._layoutData.Direction;
			FenceView view = _view;
			if ((byte)((uint)direction >> (1 & 7)) << 1 == 2)
			{
				active = false;
			}
			view.SwitchPole(PoleType.LEFT, active);
			_view.SwitchWing(WingType.SHORT_LEFT, ShowLeftShortWing());
		}

		private void ConnectCenterDown()
		{
			bool active = _connectData.CanConnectCenterDown();
			_view.SwitchPole(PoleType.CENTER_DOWN, active);
			_view.SwitchWing(WingType.SHORT_CENTER_DOWN, active);
		}

		private void ConnectRightDown()
		{
			bool active = _connectData.CanConnectRightDown();
			_view.SwitchPole(PoleType.RIGHT_DOWN, active);
			_view.SwitchWing(WingType.SHORT_RIGHT_DOWN, active);
		}

		private void ConnectLeftDown()
		{
			bool active = _connectData.CanConnectLeftDown();
			_view.SwitchPole(PoleType.LEFT_DOWN, active);
			_view.SwitchWing(WingType.SHORT_LEFT_DOWN, active);
		}
	}
}
