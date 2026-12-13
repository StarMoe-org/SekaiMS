using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public struct EnvironmentLoadData
	{
		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string siteName;

		public int phenomenaId;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.Mysekai.Data.SiteEnvironmentConfig Config;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.Texture2D RampTexture;

		public global::UnityEngine.Color SkyBottomColor;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.GameObject EffectSkyPrefab;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.GameObject EffectCameraPrefab;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.GameObject EffectUniquePrefab;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.Rendering.VolumeProfile PostProcessProfile;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.List<string> AssetBundles;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.Playables.PlayableAsset PlayableAsset;
	}
}
