using Sekai.Mysekai.HUD;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class SiteEnvironmentConfig : global::UnityEngine.ScriptableObject, global::Sekai.Mysekai.HUD.IGridColorData
	{
		[global::UnityEngine.SerializeField]
		private string description = "";

		[global::UnityEngine.SerializeField]
		private MysekaiRendererType rendererType;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string _gridColorKey = "0_Default";

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiPhenomenaEmissionType _emissionType;

		[global::UnityEngine.SerializeField]
		private LightSettingsData lightSettings = new LightSettingsData();

		[global::UnityEngine.SerializeField]
		private GlobalCloudSettings cloudSettings = new GlobalCloudSettings();

		[global::UnityEngine.SerializeField]
		private GlobalCharacterSettingsData globalCharacterSettings = new GlobalCharacterSettingsData();

		[global::UnityEngine.SerializeField]
		private GlobalFixtureSettingsData globalFixtureSettings = new GlobalFixtureSettingsData();

		[global::UnityEngine.SerializeField]
		private GlobalWindSettingsData globalWindSettingsData = new GlobalWindSettingsData();

		public bool IsGridDirty { get; private set; }

		public string GridColorKey
		{
			get
			{
				return _gridColorKey;
			}
			set
			{
				_gridColorKey = value;
			}
		}

		public string Description => description;

		public MysekaiRendererType RendererType => rendererType;

		public GlobalWindSettingsData WindSettingsData => globalWindSettingsData;

		public global::Sekai.Mysekai.MysekaiPhenomenaEmissionType EmissionType => _emissionType;

		public GlobalCloudSettings GetCloudSettings()
		{
			return cloudSettings;
		}

		public GlobalCharacterSettingsData GetGlobalCharacterSettings()
		{
			return globalCharacterSettings;
		}

		public GlobalFixtureSettingsData GetGlobalFixtureSettings()
		{
			return globalFixtureSettings;
		}

		public LightSettingsData GetLightSettings()
		{
			return lightSettings;
		}

		public void SetGridDirtyFlag()
		{
			IsGridDirty = true;
		}

		public void ResetGridDirtyFlag()
		{
			IsGridDirty = false;
		}
	}
}
