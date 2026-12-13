using CP;
using Sekai.Mysekai.Data;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiGraphicsConfigLoader
	{
		private const string CONFIG_PATH = "Graphics/Data/MysekaiGraphicsConfig";

		public static global::Sekai.Mysekai.Data.MysekaiGraphicsConfig LoadFromResource()
		{
			global::Sekai.Mysekai.Data.MysekaiGraphicsConfig mysekaiGraphicsConfig = global::UnityEngine.Resources.Load<global::Sekai.Mysekai.Data.MysekaiGraphicsConfig>("Graphics/Data/MysekaiGraphicsConfig");
			if (mysekaiGraphicsConfig == null)
			{
				global::CP.LogUtility.LogError("Failed to load Graphics/Data/MysekaiGraphicsConfig");
			}
			return mysekaiGraphicsConfig;
		}
	}
}
