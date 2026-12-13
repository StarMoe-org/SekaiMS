using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct TotalPowerLimitResponsePayload
	{
		[global::MessagePack.KeyAttribute("TotalPowerUpperLimit")]
		public object totalPowerUpperLimit;

		[global::MessagePack.KeyAttribute("TotalPowerLowerLimit")]
		public object totalPowerLowerLimit;
	}
}
