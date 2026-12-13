namespace CP.Realtime
{
	public class MultiplayCoreConst
	{
		public enum ConnectionStatus
		{
			None,
			Auth,
			ConnectToProtocol,
			Connected,
			Disconnecting,
			Disconnected
		}

		public enum ExceptionStatus
		{
			NetworkError,
			Exception
		}

		public const uint CMD_VERSION = 2u;

		public const uint STATUS_OK = 1u;

		public const uint STATUS_BAD = 4u;

		public const uint STATUS_SERVER_ERROR = 5u;

		public const uint UTIL_VERSION = 1u;

		public const uint SYSTEM_VERSION = 0u;
	}
}
