using System.IO;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Screenshots on Android (Plugins/Android/MSAndroidFiles.java): from Android 10 a PNG written in the app's folder moves
	/// into the gallery's Pictures/SekaiMS; Android 9 and older keep it in the app's folder. Elsewhere <see cref="Active"/> is false.
	/// </summary>
	internal static class MSAndroidFiles
	{
		public const string PictureFolder = "Pictures/SekaiMS";

#if UNITY_ANDROID && !UNITY_EDITOR
		public static bool Active => true;

		/// <summary>Moves a PNG into the gallery; returns where it is now (the same path before Android 10).</summary>
		public static string Publish(string path)
		{
			string shown;
			using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
			using (var java = new AndroidJavaClass("com.resekai.mysekai.MSAndroidFiles"))
			{
				shown = java.CallStatic<string>("publish", activity, path, PictureFolder);
			}
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}
#else
		public static bool Active => false;

		public static string Publish(string path) => path;
#endif
	}
}
