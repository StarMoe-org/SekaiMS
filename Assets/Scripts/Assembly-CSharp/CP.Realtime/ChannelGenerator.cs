namespace CP.Realtime
{
	public class ChannelGenerator : IChannelGenerator
	{
		public string GenerateName(ref JoinGroupPayload data)
		{
			return "PublicChannel";
		}
	}
}
