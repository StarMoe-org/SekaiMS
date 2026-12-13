using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SetTotalPowerLimitPayload
	{
		[global::MessagePack.KeyAttribute("TotalPowerUpperLimit")]
		public int? totalPowerUpperLimit;

		[global::MessagePack.KeyAttribute("TotalPowerLowerLimit")]
		public int? totalPowerLowerLimit;
	}
}
