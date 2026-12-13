namespace Sekai.Mysekai
{
	public struct ActionSelectorVisibility
	{
		private bool _IsShowSelector;

		private bool _IsShowDeleteButton;

		private bool _IsShowRotation;

		private bool _IsEnableDeleteButton;

		private bool _IsEnableRotation;

		private bool _IsEnableDecideButton;

		private bool _IsEnableCancelButton;

		public static readonly ActionSelectorVisibility Hidden = default;

		public bool IsShowSelector => _IsShowSelector;

		public bool IsShowDeleteButton => _IsShowDeleteButton;

		public bool IsShowRotation => _IsShowRotation;

		public bool IsEnableDeleteButton => _IsEnableDeleteButton;

		public bool IsEnableRotation => _IsEnableRotation;

		public bool IsEnableDecideButton => _IsEnableDecideButton;

		public bool IsEnableCancelButton => _IsEnableCancelButton;

		public ActionSelectorVisibility(bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDeleteButton, bool isEnableRotation, bool isEnableDecideButton, bool isEnableCancelButton)
		{
			this._IsShowSelector = isShowSelector;
			this._IsShowDeleteButton = isShowDeleteButton;
			this._IsShowRotation = isShowRotation;
			this._IsEnableDeleteButton = isEnableDeleteButton;
			this._IsEnableRotation = isEnableRotation;
			this._IsEnableDecideButton = isEnableDecideButton;
			this._IsEnableCancelButton = isEnableCancelButton;
		}

		public static ActionSelectorVisibility FromFixture(FixtureController target, bool isEnableDecideButton, bool isEnableCancelButton)
		{
			bool flag = target.CanCleanUp();
			bool flag2 = target.CanRotation();
			return new ActionSelectorVisibility
			{
				_IsShowSelector = true,
				_IsShowDeleteButton = flag,
				_IsShowRotation = flag2,
				_IsEnableDeleteButton = flag,
				_IsEnableRotation = flag2,
				_IsEnableDecideButton = isEnableDecideButton,
				_IsEnableCancelButton = isEnableCancelButton
			};
		}
	}
}
