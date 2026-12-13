using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class ActionButtonEventData : MysekaiEventDataBase
	{
		private readonly PlayerActionButtonType[] _disableActionButtonTypes;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> DisableActionButtonTypes => _disableActionButtonTypes;

		public ActionButtonEventData(PlayerActionButtonType[] disableActionButtonTypes = null)
			: base(MysekaiEventType.ActionButtonRefresh)
		{
			_disableActionButtonTypes = disableActionButtonTypes;
		}
	}
}
