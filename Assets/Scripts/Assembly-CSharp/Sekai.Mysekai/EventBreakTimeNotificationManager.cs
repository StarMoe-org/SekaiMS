namespace Sekai.Mysekai
{
	public class EventBreakTimeNotificationManager
	{
		private static EventBreakTimeNotificationManager _instance;

		private bool _hasShownBreakTimeNotification;

		public static EventBreakTimeNotificationManager Instance => _instance;

		public static void Initialize()
		{
			if (_instance == null)
			{
				_instance = new EventBreakTimeNotificationManager();
			}
		}

		public static void Dispose()
		{
			_instance = null;
		}

		public void ShowNoPointNotificationIfNeeded()
		{
			if (!_hasShownBreakTimeNotification)
			{
				global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("WORD_BREAK_POINT_OVER_LIMIT"));
				_hasShownBreakTimeNotification = true;
			}
		}

		public void ShowBreakTimeNotification()
		{
			if (!_hasShownBreakTimeNotification)
			{
				global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("WORD_BREAK_POINT_EXCEED_THRESHOLD"));
				_hasShownBreakTimeNotification = true;
			}
		}

		public void ShowBorderNotification()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
				if (layerComponent != null)
				{
					layerComponent.NoticeEventBreakTimeReachBorder();
				}
			}
		}
	}
}
