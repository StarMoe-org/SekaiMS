using CP.Realtime;

namespace Sekai.Mysekai.Multi
{
	public class MysekaiNetworkTransformView : global::CP.Realtime.NetworkTransformView
	{
		protected override uint GetSyncTransformCommand()
		{
			return 8030u;
		}
	}
}
