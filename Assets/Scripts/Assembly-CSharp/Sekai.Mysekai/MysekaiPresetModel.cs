namespace Sekai.Mysekai
{
	public class MysekaiPresetModel
	{
		private int _needCount;

		private int _currentSiteUseCount;

		private int _otherSiteUseCount;

		public int NeedCount => _needCount;

		public int CurrentSiteUseCount => _currentSiteUseCount;

		public int OtherSiteUseCount => _otherSiteUseCount;

		public int AllSiteUseCount
		{
			get
			{
				int currentSiteUseCount = _currentSiteUseCount;
				return _otherSiteUseCount + currentSiteUseCount;
			}
		}

		public void SetNeedCount(int value)
		{
			_needCount = value;
		}

		public void SetCurrentSiteUseCount(int value)
		{
			_currentSiteUseCount = value;
		}

		public void SetOtherSiteUseCount(int value)
		{
			_otherSiteUseCount = value;
		}
	}
}
