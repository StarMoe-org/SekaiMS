using System;
using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class SetupDeliveryScreenLayerEventData : MysekaiEventDataBase
	{
		public readonly global::System.Action<global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BirthdayPartySiteData>> OnScreenLayerSetupActionsList;

		public SetupDeliveryScreenLayerEventData(global::System.Action<global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BirthdayPartySiteData>> actionList)
			: base(MysekaiEventType.SetupDeliveryScreenLayer)
		{
			OnScreenLayerSetupActionsList = actionList;
		}
	}
}
