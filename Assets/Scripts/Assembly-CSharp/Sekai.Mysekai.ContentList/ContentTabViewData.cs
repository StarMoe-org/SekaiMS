using System.Collections.Generic;
using Sekai.UI;

namespace Sekai.Mysekai.ContentList
{
	public class ContentTabViewData : global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData
	{
		public global::System.Collections.Generic.List<int> parentIds { get; set; }

		public global::System.Collections.Generic.List<int> ids { get; set; }

		public string name { get; set; }

		public string assetbundleName { get; set; }

		public bool isMission { get; set; }

		public ContentTabViewData(global::System.Collections.Generic.List<int> ids, string name, string assetbundleName, global::System.Collections.Generic.List<int> parentIds, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] subTabData = null, bool isSub = false)
			: base(subTabData, isSub)
		{
			this.ids = ids;
			this.name = name;
			this.assetbundleName = assetbundleName;
			this.parentIds = parentIds;
		}

		public ContentTabViewData(int id, string name, string assetbundleName, int parentId, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] subTabData = null, bool isSub = false)
			: base(id, subTabData, isSub)
		{
			ids = new global::System.Collections.Generic.List<int> { id };
			this.name = name;
			this.assetbundleName = assetbundleName;
			parentIds = new global::System.Collections.Generic.List<int> { parentId };
		}
	}
}
