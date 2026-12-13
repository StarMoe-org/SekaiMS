using System.Collections.Generic;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiSiteDataModel
	{
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridData> GridDataList;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> WalkableGridPositionList;

		public global::Sekai.ApiData.MasterMysekaiSite MasterMysekaiSite;

		public LocationTable LocationTable;

		public global::UnityEngine.Vector3 SitePosition;

		public global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData SurfaceAppearanceFloorData;

		public global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData SurfaceAppearanceWallData;
	}
}
