namespace CP.Realtime
{
	public interface IProtocolProvider
	{
		IProtocol Protocol { get; }

		bool IsValidProtocol();
	}
}
