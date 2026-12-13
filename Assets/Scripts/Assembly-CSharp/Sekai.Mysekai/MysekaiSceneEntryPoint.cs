using CP;
using Sekai.Core.Rendering;

namespace Sekai.Mysekai
{
	public class MysekaiSceneEntryPoint : global::Sekai.SceneEntryPoint
	{
		protected override void Start()
		{
			base.Start();
			global::Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP((global::CP.LogFilterType)0);
		}
	}
}
