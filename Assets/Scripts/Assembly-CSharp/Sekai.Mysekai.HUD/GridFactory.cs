using System.Diagnostics.CodeAnalysis;
using CP;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public static class GridFactory
	{
		private static class ResourcePath
		{
			private const string Folder = "Mysekai/Prefabs/Grid/";

			public const string MysekaiGridController = "Mysekai/Prefabs/Grid/MysekaiGridController";

			public const string FloorLineGridController = "Mysekai/Prefabs/Grid/FloorLineGridController";

			public const string FloorTileGridController = "Mysekai/Prefabs/Grid/FloorTileGridController";

			public const string WallLineGridController = "Mysekai/Prefabs/Grid/WallLineGridController";

			public const string WallTileGridController = "Mysekai/Prefabs/Grid/WallTileGridController";

			public const string FloatingGridFace = "Mysekai/Prefabs/Grid/FloatingGridFace";

			public const string Grid2DFaceMultiMaterial = "Mysekai/Prefabs/Grid/Grid2DFaceMultiMaterial";

			public const string Grid2DFaceUber = "Mysekai/Prefabs/Grid/Grid2DFaceUber";
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static MysekaiGridController CreateGridController(global::UnityEngine.Transform parent)
		{
			return Create<MysekaiGridController>("Mysekai/Prefabs/Grid/MysekaiGridController", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static FloorLineGridController CreateFloorLineGridController(global::UnityEngine.Transform parent)
		{
			return Create<FloorLineGridController>("Mysekai/Prefabs/Grid/FloorLineGridController", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static FloorTileGridController CreateFloorTileGridController(global::UnityEngine.Transform parent)
		{
			return Create<FloorTileGridController>("Mysekai/Prefabs/Grid/FloorTileGridController", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static WallLineGridController CreateWallLineGridController(global::UnityEngine.Transform parent)
		{
			return Create<WallLineGridController>("Mysekai/Prefabs/Grid/WallLineGridController", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static WallTileGridController CreateWallTileGridController(global::UnityEngine.Transform parent)
		{
			return Create<WallTileGridController>("Mysekai/Prefabs/Grid/WallTileGridController", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static FloatingGridFace CreateFloatingGridFace(global::UnityEngine.Transform parent)
		{
			return Create<FloatingGridFace>("Mysekai/Prefabs/Grid/FloatingGridFace", parent);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static Grid2DFaceUber CreateGrid2DFaceUber(global::UnityEngine.Transform parent)
		{
			return Create<Grid2DFaceUber>("Mysekai/Prefabs/Grid/Grid2DFaceUber", parent);
		}

		public static GridLine CreateGridLine(global::UnityEngine.Transform parent)
		{
			GridLine gridLine = new global::UnityEngine.GameObject("GridLine").AddComponent<GridLine>();
			gridLine.transform.SetParent(parent, worldPositionStays: false);
			return gridLine;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private static T Create<T>(string path, global::UnityEngine.Transform parent) where T : global::UnityEngine.MonoBehaviour
		{
			T val = global::UnityEngine.Resources.Load<T>(path);
			if (val == null)
			{
				global::CP.LogUtility.LogError(path + "がロードできません");
				return null;
			}
			return global::UnityEngine.Object.Instantiate(val, parent);
		}
	}
}
