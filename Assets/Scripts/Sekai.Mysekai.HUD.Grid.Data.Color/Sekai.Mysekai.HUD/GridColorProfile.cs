using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class GridColorProfile : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HeaderAttribute("実線")]
		public SingleColorData GridLine = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("点線")]
		public SingleColorData DottedGridLine = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("家具が置いてないタイル")]
		public TwoColorData EmptyTile = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("家具が置いてあるタイル")]
		public SingleColorData PlacedFixtureTile = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("移動している家具のタイル (家具が置けるとき)")]
		public SingleColorData MovingFixtureTileSafe = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("移動している家具のタイル (家具が置けないとき) ")]
		public SingleColorData MovingFixtureTileAlert = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("非表示にしている家具のタイル")]
		public TwoColorData HidedFixtureTile = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("家具の足元で追従させるグリッド (家具が置けるとき)")]
		public SingleColorData FloatingHighlightGridSafe = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("家具の足元で追従させるグリッド (家具が置けないとき)")]
		public SingleColorData FloatingHighlightGridAlert = new SingleColorData();

		[global::UnityEngine.HeaderAttribute("光の柱の本体 (家具が置けるとき)")]
		public TwoColorData LightPoleBodyMaterialSafe = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("光の柱の本体 (家具が置けないとき)")]
		public TwoColorData LightPoleBodyMaterialAlert = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("光の柱の角の線 (家具が置けるとき)")]
		public TwoColorData LightPoleLineMaterialSafe = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("光の柱の角の線 (家具が置けないとき)")]
		public TwoColorData LightPoleLineMaterialAlert = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("モーションエリア")]
		public TwoColorData MotionAreaTileMaterial = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("モーションエリア(移動不可)")]
		public TwoColorData MotionDisableAreaTileMaterial = new TwoColorData();

		[global::UnityEngine.HeaderAttribute("モーションエリア(重複)")]
		public TwoColorData MotionConflictAreaTileMaterial = new TwoColorData();

		public bool IsDirty { get; private set; }

		public void ResetFlags()
		{
			IsDirty = false;
		}

		private void OnValidate()
		{
			IsDirty = true;
		}
	}
}
