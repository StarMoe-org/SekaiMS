using System.Collections.Generic;
using Sekai.Api;

namespace Sekai.Mysekai
{
	public struct HarvestApiBlukData
	{
		public global::Sekai.Api.PostUserMysekaiHarvestApi api;

		public global::Sekai.Api.PostUserMysekaiTutorialHarvestApi tutorialApi;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> actionStacks;
	}
}
