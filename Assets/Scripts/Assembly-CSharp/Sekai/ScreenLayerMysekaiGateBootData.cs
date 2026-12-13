using System;

namespace Sekai
{
	public sealed class ScreenLayerMysekaiGateBootData : ScreenLayer.BootArgBase
	{
		public global::System.Action OnUpdateGateModel { get; }

		public ScreenLayerMysekaiGateBootData(global::System.Action onUpdateGateModel)
		{
			OnUpdateGateModel = onUpdateGateModel;
		}
	}
}
