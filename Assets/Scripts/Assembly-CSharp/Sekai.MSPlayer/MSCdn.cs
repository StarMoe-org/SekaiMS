using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ReSekai;
using Debug = UnityEngine.Debug;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's part of the shared sync (<see cref="ReSekaiSync"/>): which master tables it reads and how they become
	/// the game's master data.
	/// </summary>
	public static class MSCdn
	{
		/// <summary>
		/// Large tables SekaiMS never reads; they stay empty to keep the first sync small (SekaiMV's list without the
		/// MySEKAI tables: character talks, their pre-actions and tweets, blueprint material costs).
		/// </summary>
		public static readonly HashSet<string> SkipTables = new HashSet<string>
		{
			"gachas", "resourceBoxes", "costume3dShopItems", "virtualLives", "bondsRewards",
			"ingameCutinCharacters", "liveMissions", "characterArchiveVoices",
			"systemLive2ds", "materialExchangeSummaries",
			"gachaCeilExchangeSummaries", "eventExchangeSummaries", "shopItems",
			"panelMissionCampaigns", "characterArchiveMysekaiCharacterTalkGroups", "materialExchanges"
		};

		private static readonly ReSekaiSyncApp App = new ReSekaiSyncApp
		{
			Tag = "MSCdn",
			Tables = MasterTables,
			SkipTables = SkipTables,
			ObjectTables = ObjectTables(),
			PackName = "_master-ms.msgpack",
			LoadMaster = LoadMasterAsync,
			SetCookie = cookie => CP.SingletonMonoBehaviour<UserAccountManager>.Instance.SignedCookieSignature = cookie
		};

		public static bool IsReady => ReSekaiSync.IsReady;

		public static ReSekaiSync.VersionInfo Last => ReSekaiSync.Last;

		public static string MasterDir(string dataVersion) => ReSekaiSync.MasterDir(dataVersion);

		/// <summary>
		/// Master table names: the msgpack keys of SuiteMaster's fields. Most tables are arrays; a few are lists, and a few
		/// are one object (mysekaiSiteHousingPreset, mysekaiConvertFixtureSlot, ...: slot limits the MySEKAI screens read).
		/// </summary>
		public static List<string> MasterTables()
		{
			var names = new List<string>();
			foreach (KeyValuePair<string, Type> field in TableFields()) names.Add(field.Key);
			return names;
		}

		private static HashSet<string> ObjectTables()
		{
			var names = new HashSet<string>();
			foreach (KeyValuePair<string, Type> field in TableFields())
			{
				if (!IsList(field.Value)) names.Add(field.Key);
			}
			return names;
		}

		private static List<KeyValuePair<string, Type>> tableFields;

		private static List<KeyValuePair<string, Type>> TableFields()
		{
			if (tableFields != null) return tableFields;
			var fields = new List<KeyValuePair<string, Type>>();
			foreach (FieldInfo f in typeof(SuiteMaster).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				var key = f.GetCustomAttribute<MessagePack.KeyAttribute>();
				string n = key?.StringKey ?? f.Name;
				if (!string.IsNullOrEmpty(n)) fields.Add(new KeyValuePair<string, Type>(n, f.FieldType));
			}
			return tableFields = fields;
		}

		private static bool IsList(Type t) => t.IsArray || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>));

		/// <summary>What the last sync left on disk; no network.</summary>
		public static UniTask<bool> LoadCachedAsync(Action<string> onStatus = null) => ReSekaiSync.LoadCachedAsync(App, onStatus);

		public static UniTask<bool> SyncAsync(bool force, Action<string> onStatus, CancellationToken ct) => ReSekaiSync.SyncAsync(App, force, onStatus, ct);

		public static List<string> GetMissingBundles(List<string> bundleNames) => ReSekaiSync.GetMissingBundles(bundleNames);

		/// <summary>
		/// The whole MySEKAI set: a file the servers no longer give out is left out (<see cref="ReSekaiSync.Refused"/>), and
		/// remembered for this manifest (<see cref="SaveRefused"/>).
		/// </summary>
		public static async UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
		{
			int before = ReSekaiSync.Refused.Count;
			try
			{
				await ReSekaiSync.DownloadBundlesAsync(needed, onProgress, ct, skipRefused: true);
			}
			finally
			{
				if (ReSekaiSync.Refused.Count != before) SaveRefused();
			}
		}

		// ------------------------------------------------------------------ refused files across runs

		/// <summary>
		/// The files the servers refused (<see cref="ReSekaiSync.Refused"/>, kept for one run by the shared sync), kept across
		/// runs for the manifest they were refused in: without it each launch asked for them again on the first entry (three
		/// tries and two new cookies, about 3 s) and the start page counted them as still to download. A new manifest, or a
		/// sync the user asks for (<see cref="ForgetRefused"/>), tries them again.
		/// </summary>
		private static string RefusedPath => Path.Combine(ReSekaiPaths.User, "ms-refused.json");

		/// <summary>The manifest the last sync set up (asset version and hash); null before a sync, or offline.</summary>
		private static string ManifestKey => Last != null && !string.IsNullOrEmpty(Last.assetVersion) ? Last.assetVersion + "/" + Last.assetHash : null;

		/// <summary>After a sync: the files refused for this manifest are left out of the count and the downloads.</summary>
		public static void LoadRefused()
		{
			// Offline (the manifest from disk, no key): the file is the last online sync's, whose manifest that is.
			string key = ManifestKey;
			try
			{
				if (!File.Exists(RefusedPath)) return;
				JObject saved = JObject.Parse(File.ReadAllText(RefusedPath));
				if (key != null && (string)saved["manifest"] != key)
				{
					File.Delete(RefusedPath);
					return;
				}
				if (!(saved["refused"] is JArray names)) return;
				foreach (JToken name in names)
				{
					string n = (string)name;
					if (!string.IsNullOrEmpty(n)) ReSekaiSync.Refused.Add(n);
				}
				if (ReSekaiSync.Refused.Count > 0) Debug.Log($"[MSCdn] left out as refused for {key}: {string.Join(", ", ReSekaiSync.Refused)}");
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSCdn] refused files not read: " + e.Message);
			}
		}

		private static void SaveRefused()
		{
			string key = ManifestKey;
			if (key == null || ReSekaiSync.Refused.Count == 0) return;
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(RefusedPath));
				File.WriteAllText(RefusedPath, new JObject
				{
					["manifest"] = key,
					["refused"] = new JArray(ReSekaiSync.Refused.OrderBy(n => n, StringComparer.Ordinal).ToArray())
				}.ToString());
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSCdn] refused files not saved: " + e.Message);
			}
		}

		/// <summary>A sync the user asked for: refused files are asked for again on the next entry.</summary>
		public static void ForgetRefused()
		{
			ReSekaiSync.Refused.Clear();
			try
			{
				if (File.Exists(RefusedPath)) File.Delete(RefusedPath);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSCdn] refused files not cleared: " + e.Message);
			}
		}

		public static List<string> GetStoragePaths(List<string> bundleNames) => ReSekaiSync.GetStoragePaths(bundleNames);

		private static async UniTask LoadMasterAsync(string dir, string dataVersion, Action<string> onStatus, CancellationToken ct)
		{
			SuiteMaster suite = await ReSekaiSync.ReadMasterAsync(App, dir, bytes => CP.BinarySerializer.Deserialize<SuiteMaster>(bytes), onStatus, ct);
			var update = Stopwatch.StartNew();
			CP.SingletonMonoBehaviour<MasterDataManager>.Instance.UpdateMasterData(suite, dataVersion);
			Debug.Log($"[MSCdn] master data set up in {update.ElapsedMilliseconds} ms");
		}
	}
}
