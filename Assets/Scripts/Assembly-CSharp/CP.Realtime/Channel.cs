using System.Text;

namespace CP.Realtime
{
	public class Channel
	{
		public string GroupId { get; protected set; }

		public string ChannelName { get; protected set; }

		public byte[] GroupIdBytes { get; protected set; }

		public Channel(string groupId, string channelName)
		{
			GroupId = groupId;
			ChannelName = channelName;
			GroupIdBytes = global::System.Text.Encoding.UTF8.GetBytes(groupId);
		}
	}
}
