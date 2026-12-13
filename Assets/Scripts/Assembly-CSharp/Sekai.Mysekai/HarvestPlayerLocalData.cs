using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class HarvestPlayerLocalData
	{
		public HarvestBaseView TargetHarvestBaseView;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> UserToolList { get; }

		public ToolDataModel SelectToolDataModel { get; set; }

		public global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, global::Sekai.Mysekai.ToolDataModel> UsedTools { get; set; }

		public HarvestPlayerLocalData()
		{
			UserToolList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel>();
			SelectToolDataModel = null;
			UsedTools = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, global::Sekai.Mysekai.ToolDataModel>();
		}
	}
}
