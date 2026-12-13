using JetBrains.Annotations;
using Sekai.Mysekai.Rendering;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public static class ColorProfileExtension
	{
		private static class PropertyId
		{
			public static readonly int Color = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Color");

			public static readonly int Color1 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Color1");

			public static readonly int Color2 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Color2");
		}

		public static void SetColor(this MaterialLibrary materialLibrary, GridColorProfile profile)
		{
			SetMaterialColor(materialLibrary.GridLine, profile.GridLine);
			SetMaterialColor(materialLibrary.DottedGridLine, profile.DottedGridLine);
			SetMaterialColor(materialLibrary.EmptyTile, profile.EmptyTile);
			SetMaterialColor(materialLibrary.PlacedFixtureTile, profile.PlacedFixtureTile);
			SetMaterialColor(materialLibrary.MovingFixtureTileSafe, profile.MovingFixtureTileSafe);
			SetMaterialColor(materialLibrary.MovingFixtureTileAlert, profile.MovingFixtureTileAlert);
			SetMaterialColor(materialLibrary.HidedFixtureTile, profile.HidedFixtureTile);
			SetMaterialColor(materialLibrary.FloatingHighlightGridSafe, profile.FloatingHighlightGridSafe);
			SetMaterialColor(materialLibrary.FloatingHighlightGridAlert, profile.FloatingHighlightGridAlert);
			SetMaterialColor(materialLibrary.LightPoleBodyMaterialSafe, profile.LightPoleBodyMaterialSafe);
			SetMaterialColor(materialLibrary.LightPoleBodyMaterialAlert, profile.LightPoleBodyMaterialAlert);
			SetMaterialColor(materialLibrary.LightPoleLineMaterialSafe, profile.LightPoleLineMaterialSafe);
			SetMaterialColor(materialLibrary.LightPoleLineMaterialAlert, profile.LightPoleLineMaterialAlert);
			SetMaterialColor(materialLibrary.MotionAreaTileMaterial, profile.MotionAreaTileMaterial);
			SetMaterialColor(materialLibrary.MotionDisableAreaTileMaterial, profile.MotionDisableAreaTileMaterial);
			SetMaterialColor(materialLibrary.MotionConflictAreaTileMaterial, profile.MotionConflictAreaTileMaterial);
		}

		public static void CopyFrom(this GridColorProfile profile, MaterialLibrary materialLibrary)
		{
			GetMaterialColor(materialLibrary.GridLine, profile.GridLine);
			GetMaterialColor(materialLibrary.DottedGridLine, profile.DottedGridLine);
			GetMaterialColor(materialLibrary.EmptyTile, profile.EmptyTile);
			GetMaterialColor(materialLibrary.PlacedFixtureTile, profile.PlacedFixtureTile);
			GetMaterialColor(materialLibrary.MovingFixtureTileSafe, profile.MovingFixtureTileSafe);
			GetMaterialColor(materialLibrary.MovingFixtureTileAlert, profile.MovingFixtureTileAlert);
			GetMaterialColor(materialLibrary.HidedFixtureTile, profile.HidedFixtureTile);
			GetMaterialColor(materialLibrary.FloatingHighlightGridSafe, profile.FloatingHighlightGridSafe);
			GetMaterialColor(materialLibrary.FloatingHighlightGridAlert, profile.FloatingHighlightGridAlert);
			GetMaterialColor(materialLibrary.LightPoleBodyMaterialSafe, profile.LightPoleBodyMaterialSafe);
			GetMaterialColor(materialLibrary.LightPoleBodyMaterialAlert, profile.LightPoleBodyMaterialAlert);
			GetMaterialColor(materialLibrary.LightPoleLineMaterialSafe, profile.LightPoleLineMaterialSafe);
			GetMaterialColor(materialLibrary.LightPoleLineMaterialAlert, profile.LightPoleLineMaterialAlert);
			GetMaterialColor(materialLibrary.MotionAreaTileMaterial, profile.MotionAreaTileMaterial);
			GetMaterialColor(materialLibrary.MotionDisableAreaTileMaterial, profile.MotionDisableAreaTileMaterial);
			GetMaterialColor(materialLibrary.MotionConflictAreaTileMaterial, profile.MotionConflictAreaTileMaterial);
		}

		private static void SetMaterialColor([global::JetBrains.Annotations.CanBeNullAttribute] global::UnityEngine.Material material, TwoColorData data)
		{
			if (!(material == null))
			{
				if (material.HasProperty(PropertyId.Color))
				{
					material.SetColor(PropertyId.Color, data.color);
				}
				if (material.HasProperty(PropertyId.Color1))
				{
					material.SetColor(PropertyId.Color1, data.color);
				}
				material.SetColor(PropertyId.Color2, data.color2);
			}
		}

		private static void SetMaterialColor([global::JetBrains.Annotations.CanBeNullAttribute] global::UnityEngine.Material material, SingleColorData data)
		{
			if (!(material == null))
			{
				if (material.HasProperty(PropertyId.Color))
				{
					material.SetColor(PropertyId.Color, data.color);
				}
				if (material.HasProperty(PropertyId.Color1))
				{
					material.SetColor(PropertyId.Color1, data.color);
				}
			}
		}

		private static void GetMaterialColor(global::UnityEngine.Material material, TwoColorData data)
		{
			if (material.HasProperty(PropertyId.Color))
			{
				data.color = material.GetColor(PropertyId.Color);
			}
			if (material.HasProperty(PropertyId.Color1))
			{
				data.color = material.GetColor(PropertyId.Color1);
			}
			data.color2 = material.GetColor(PropertyId.Color2);
		}

		private static void GetMaterialColor(global::UnityEngine.Material material, SingleColorData data)
		{
			if (material.HasProperty(PropertyId.Color))
			{
				data.color = material.GetColor(PropertyId.Color);
			}
			if (material.HasProperty(PropertyId.Color1))
			{
				data.color = material.GetColor(PropertyId.Color1);
			}
		}
	}
}
