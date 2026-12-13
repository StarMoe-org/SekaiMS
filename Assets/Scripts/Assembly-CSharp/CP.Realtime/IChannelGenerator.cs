namespace CP.Realtime
{
	public interface IChannelGenerator
	{
		string GenerateName(ref JoinGroupPayload data);
	}
}
