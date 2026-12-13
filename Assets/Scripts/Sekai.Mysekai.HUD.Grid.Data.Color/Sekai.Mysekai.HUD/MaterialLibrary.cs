using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::System.SerializableAttribute]
	public class MaterialLibrary
	{
		public global::UnityEngine.Material GridLine;

		public global::UnityEngine.Material DottedGridLine;

		public global::UnityEngine.Material EmptyTile;

		public global::UnityEngine.Material PlacedFixtureTile;

		public global::UnityEngine.Material MovingFixtureTileSafe;

		public global::UnityEngine.Material MovingFixtureTileAlert;

		public global::UnityEngine.Material HidedFixtureTile;

		public global::UnityEngine.Material FloatingHighlightGridSafe;

		public global::UnityEngine.Material FloatingHighlightGridAlert;

		public global::UnityEngine.Material LightPoleBodyMaterialSafe;

		public global::UnityEngine.Material LightPoleBodyMaterialAlert;

		public global::UnityEngine.Material LightPoleLineMaterialSafe;

		public global::UnityEngine.Material LightPoleLineMaterialAlert;

		public global::UnityEngine.Material MotionAreaTileMaterial;

		public global::UnityEngine.Material MotionDisableAreaTileMaterial;

		public global::UnityEngine.Material MotionConflictAreaTileMaterial;

		public global::UnityEngine.Material UberMaterial;

		private readonly global::UnityEngine.Material[] _materials;

		public void DestroyMaterials()
		{
			DestroyMaterial(ref GridLine);
			DestroyMaterial(ref DottedGridLine);
			DestroyMaterial(ref EmptyTile);
			DestroyMaterial(ref PlacedFixtureTile);
			DestroyMaterial(ref MovingFixtureTileSafe);
			DestroyMaterial(ref MovingFixtureTileAlert);
			DestroyMaterial(ref HidedFixtureTile);
			DestroyMaterial(ref FloatingHighlightGridSafe);
			DestroyMaterial(ref FloatingHighlightGridAlert);
			DestroyMaterial(ref LightPoleBodyMaterialSafe);
			DestroyMaterial(ref LightPoleBodyMaterialAlert);
			DestroyMaterial(ref LightPoleLineMaterialSafe);
			DestroyMaterial(ref LightPoleLineMaterialAlert);
			DestroyMaterial(ref MotionAreaTileMaterial);
			DestroyMaterial(ref MotionDisableAreaTileMaterial);
			DestroyMaterial(ref MotionConflictAreaTileMaterial);
			DestroyMaterial(ref UberMaterial);
		}

		private void DestroyMaterial(ref global::UnityEngine.Material material)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
				material = null;
			}
		}
	}
}
