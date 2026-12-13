using Sekai.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationUnitTabData : global::Sekai.UI.GenericTabData
	{
		public global::Sekai.UnitType UnitType { get; }

		public string IconSpriteName { get; }

		public MysekaiGateInvitationUnitTabData(int index, global::Sekai.UnitType unitType, string iconSpriteName)
			: base(index)
		{
			IconSpriteName = iconSpriteName;
			UnitType = unitType;
		}
	}
}
