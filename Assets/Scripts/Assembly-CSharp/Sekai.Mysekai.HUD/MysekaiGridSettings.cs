using System;
using CP;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class MysekaiGridSettings : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class LayoutDefineData
		{
			public float GridLine = 0.02f;

			public float GridInnerLine = 0.02f;

			public float Checkerboard = 0.01f;

			public float CenterRect = 0.02f;

			public float FloatingFace = 0.01f;
		}

		private bool _isCreateClone;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MaterialLibrary WallMaterialLibrary { get; private set; }

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MaterialLibrary FloorMaterialLibrary { get; private set; }

		[field: global::UnityEngine.SerializeField]
		private MaterialLibrary MaterialLibrary { get; set; } = new MaterialLibrary();

		[field: global::UnityEngine.SerializeField]
		public LayoutDefineData LayoutDefine { get; private set; } = new LayoutDefineData();

		[field: global::UnityEngine.RangeAttribute(0.001f, 0.1f)]
		[field: global::UnityEngine.SerializeField]
		public float VerticleLineSize { get; private set; } = 0.1f;

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.RangeAttribute(0.001f, 0.1f)]
		public float HorizontalLineSize { get; private set; } = 0.1f;

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.RangeAttribute(0.001f, 0.1f)]
		public float VerticleInnerLineSize { get; private set; } = 0.05f;

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.RangeAttribute(0.001f, 0.1f)]
		public float HorizontalInnerLineSize { get; private set; } = 0.05f;

		[field: global::UnityEngine.SerializeField]
		public bool IsShowCenterQuad { get; set; } = true;

		[field: global::UnityEngine.SerializeField]
		public bool IsShowLine { get; set; } = true;

		[field: global::UnityEngine.SerializeField]
		public bool IsShowInnerLine { get; set; } = true;

		[field: global::UnityEngine.SerializeField]
		public float PositionY { get; set; } = 0.05f;

		[field: global::UnityEngine.SerializeField]
		public float FloatingGridOffsetY { get; set; } = 0.05f;

		[field: global::UnityEngine.SerializeField]
		public float WallGridOffsetZ { get; set; } = 0.005f;

		[field: global::UnityEngine.SerializeField]
		public bool IsShowCheckerboard { get; set; }

		private void OnValidate()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ChangeGridSettings, global::Sekai.Mysekai.ChangeGridSettingsEventData.Default);
			}
		}

		public void CreateMaterialClone()
		{
			if (!_isCreateClone)
			{
				MaterialLibrary original = MaterialLibrary;
				_isCreateClone = true;
				WallMaterialLibrary = GridMaterialFactory.CreateMaterialLibrary(original, isWall: true);
				FloorMaterialLibrary = GridMaterialFactory.CreateMaterialLibrary(MaterialLibrary, isWall: false);
			}
		}

		public void DisposeMaterialClone()
		{
			if (_isCreateClone)
			{
				MaterialLibrary materialLibrary = WallMaterialLibrary;
				_isCreateClone = false;
				materialLibrary?.DestroyMaterials();
				FloorMaterialLibrary?.DestroyMaterials();
				WallMaterialLibrary = null;
				FloorMaterialLibrary = null;
			}
		}

		public float GetLineSize(GridLineType lineType)
		{
			if ((uint)lineType <= 3u)
			{
				return lineType switch
				{
					GridLineType.HorizontalInnerLine => HorizontalInnerLineSize, 
					GridLineType.VerticalInnerLine => VerticleInnerLineSize, 
					GridLineType.HorizontalLine => HorizontalLineSize, 
					_ => VerticleLineSize, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("lineType", lineType, null);
		}

		public void SetColor(GridColorProfile profile)
		{
			FloorMaterialLibrary?.SetColor(profile);
			WallMaterialLibrary?.SetColor(profile);
		}
	}
}
