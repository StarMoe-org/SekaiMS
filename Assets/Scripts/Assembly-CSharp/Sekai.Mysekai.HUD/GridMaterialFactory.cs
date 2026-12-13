using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public static class GridMaterialFactory
	{
		private static global::Sekai.Mysekai.MysekaiMaterialBuilder _materialBuilder;

		public static MaterialLibrary CreateMaterialLibrary(MaterialLibrary original, bool isWall)
		{
			if (_materialBuilder == null)
			{
				_materialBuilder = new global::Sekai.Mysekai.MysekaiMaterialBuilder();
			}
			MaterialLibrary materialLibrary = new MaterialLibrary();
			materialLibrary.GridLine = CloneMaterial(original.GridLine, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.DottedGridLine = CloneMaterial(original.DottedGridLine, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.EmptyTile = CloneMaterial(original.EmptyTile, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.PlacedFixtureTile = CloneMaterial(original.PlacedFixtureTile, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.MovingFixtureTileSafe = CloneMaterial(original.MovingFixtureTileSafe, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.MovingFixtureTileAlert = CloneMaterial(original.MovingFixtureTileAlert, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.HidedFixtureTile = CloneMaterial(original.HidedFixtureTile, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.FloatingHighlightGridSafe = CloneMaterial(original.FloatingHighlightGridSafe, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorFloatingGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallFloatingGrid);
			materialLibrary.FloatingHighlightGridAlert = CloneMaterial(original.FloatingHighlightGridAlert, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorFloatingGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallFloatingGrid);
			materialLibrary.LightPoleBodyMaterialSafe = CloneMaterial(original.LightPoleBodyMaterialSafe, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.LightPoleBodyMaterialAlert = CloneMaterial(original.LightPoleBodyMaterialAlert, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.LightPoleLineMaterialSafe = CloneMaterial(original.LightPoleLineMaterialSafe, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.LightPoleLineMaterialAlert = CloneMaterial(original.LightPoleLineMaterialAlert, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.MotionAreaTileMaterial = CloneMaterial(original.MotionAreaTileMaterial, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.MotionDisableAreaTileMaterial = CloneMaterial(original.MotionDisableAreaTileMaterial, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.MotionConflictAreaTileMaterial = CloneMaterial(original.MotionConflictAreaTileMaterial, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			materialLibrary.UberMaterial = CloneMaterial(original.UberMaterial, (!isWall) ? global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid : global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid);
			return materialLibrary;
		}

		private static global::UnityEngine.Material CloneMaterial(global::UnityEngine.Material material, global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute)
		{
			global::UnityEngine.Material material2;
			if (material == null)
			{
				material2 = null;
			}
			else
			{
				material2 = new global::UnityEngine.Material(material.shader);
				material2.hideFlags = global::UnityEngine.HideFlags.DontSave;
				material2.CopyPropertiesFromMaterial(material);
				_materialBuilder.BuildMaterialWithAttribte(material2, shaderAttribute);
			}
			return material2;
		}
	}
}
