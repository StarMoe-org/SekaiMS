using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// What the game server would keep for SekaiMS's one account, under the app's user folder: the furniture layout of every
	/// site, the avatar (costume, penlight, favourite motions) and the photos. Stored with the game's own msgpack formatters
	/// (the same bytes the server sends), one file per kind; photos as the JPG files the game uploads.
	/// </summary>
	public static class MSStore
	{
		private static string Dir => Path.Combine(ReSekai.ReSekaiPaths.User, "mysekai");

		private static string LayoutsPath => Path.Combine(Dir, "layouts.bin");

		private static string PhotoDir => Path.Combine(Dir, "photos");

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		// ------------------------------------------------------------------ files

		/// <summary>A kept value (path under the user folder), or null when never saved or unreadable.</summary>
		public static T Load<T>(string name) where T : class
		{
			return Read<T>(Path.Combine(ReSekai.ReSekaiPaths.User, name));
		}

		/// <summary>
		/// The file, or its .bak (the version before the last save, see <see cref="Write"/>) when it is missing or cannot be
		/// read; null when there is neither. A file that cannot be read is kept as .broken before a later save replaces it.
		/// </summary>
		private static T Read<T>(string path) where T : class
		{
			foreach (string p in new[] { path, path + ".bak" })
			{
				if (!File.Exists(p)) continue;
				try
				{
					T value = CP.BinarySerializer.Deserialize<T>(File.ReadAllBytes(p));
					if (value != null)
					{
						if (p != path) Debug.LogWarning("[SekaiMS] " + Path.GetFileName(path) + " missing or unreadable: read from its .bak");
						return value;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("[SekaiMS] " + Path.GetFileName(p) + " unreadable: " + ex.Message);
					try
					{
						File.Copy(p, p + ".broken", true);
						// Out of the way, so that the next save does not make this file the .bak in place of a good one.
						if (p == path) File.Delete(p);
					}
					catch (Exception) { }
				}
			}
			return null;
		}

		/// <summary>Keeps a value (path under the user folder); the old file is replaced only once the new one is written.</summary>
		public static void Save<T>(string name, T value)
		{
			Write(Path.Combine(ReSekai.ReSekaiPaths.User, name), CP.BinarySerializer.Serialize(value));
		}

		private static void Write(string path, byte[] bytes)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string tmp = path + ".tmp";
			File.WriteAllBytes(tmp, bytes);
			// One step, the old file kept as .bak: deleting it first left a moment with no file, and a start in that state
			// read the starting layout, which the next save then wrote over every site.
			if (File.Exists(path)) File.Replace(tmp, path, path + ".bak");
			else File.Move(tmp, path);
		}

		// ------------------------------------------------------------------ canvases

		private const string CanvasesFile = "mysekai/canvases.bin";

		/// <summary>Canvases made at the workbench: each is one fixture showing one card's picture (normal or trained).</summary>
		public static UserMysekaiCanvas[] LoadCanvases() => Load<UserMysekaiCanvas[]>(CanvasesFile) ?? new UserMysekaiCanvas[0];

		/// <summary>Adds made canvases (up to the ×9999 every other fixture starts with); gives all of them.</summary>
		public static UserMysekaiCanvas[] AddCanvases(int fixtureId, int cardId, bool trained, int quantity)
		{
			List<UserMysekaiCanvas> canvases = LoadCanvases().ToList();
			UserMysekaiCanvas canvas = canvases.FirstOrDefault(c => c.mysekaiFixtureId == fixtureId && c.cardId == cardId && c.isSpecialTraining == trained);
			if (canvas == null)
			{
				canvas = new UserMysekaiCanvas { mysekaiFixtureId = fixtureId, cardId = cardId, isSpecialTraining = trained };
				canvases.Add(canvas);
			}
			canvas.quantity = Math.Min(MSMock.FixtureQuantity, canvas.quantity + Math.Max(1, quantity));
			canvas.lastObtainedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			UserMysekaiCanvas[] all = canvases.ToArray();
			Save(CanvasesFile, all);
			return all;
		}

		// ------------------------------------------------------------------ fixtures made at the workbench

		private const string CraftedFixturesFile = "mysekai/crafted-fixtures.bin";

		/// <summary>Fixtures made at the workbench, each fixture and colour with how many: on top of the ones owned at start.</summary>
		public static UserMysekaiFixture[] LoadCraftedFixtures() => Load<UserMysekaiFixture[]>(CraftedFixturesFile) ?? new UserMysekaiFixture[0];

		public static void AddCraftedFixture(UserMysekaiFixture made)
		{
			List<UserMysekaiFixture> crafted = LoadCraftedFixtures().ToList();
			MSMock.AddFixtures(crafted, new[] { made });
			Save(CraftedFixturesFile, crafted.ToArray());
		}

		// ------------------------------------------------------------------ layouts

		/// <summary>Saved layouts, or the starting layout (MSDefaultLayout) when nothing was saved yet.</summary>
		public static UserMysekaiSiteHousingLayout[] LoadLayouts()
		{
			bool saved = File.Exists(LayoutsPath) || File.Exists(LayoutsPath + ".bak");
			UserMysekaiSiteHousingLayout[] layouts = Read<UserMysekaiSiteHousingLayout[]>(LayoutsPath);
			if (layouts != null) return layouts;
			if (saved) Debug.LogError("[SekaiMS] saved layouts unreadable (kept as .broken), using the starting layout");
			return MSDefaultLayout.Create();
		}

		/// <summary>
		/// PostUserMysekaiHousingLayoutApi: the edited site replaces its saved layout (the request carries the whole site).
		/// Returns every site's layout, as the server's updatedResources does.
		/// </summary>
		public static UserMysekaiSiteHousingLayout[] SaveLayout(UserMysekaiHousingEditLayoutRequest request)
		{
			var site = new UserMysekaiSiteHousingLayout
			{
				mysekaiSiteId = request.mysekaiSiteId,
				mysekaiSiteHousingLayouts = request.userMysekaiSiteHousingLayout?.mysekaiSiteHousingLayouts ?? new List<UserMysekaiSiteHousingLayoutData>(),
				mysekaiFixtureSurfaceAppearances = request.userMysekaiSiteHousingLayout?.mysekaiFixtureSurfaceAppearances ?? new List<MysekaiFixtureSurfaceAppearanceData>(),
				mysekaiPhenomenaId = request.mysekaiPhenomenaId ?? 0
			};
			List<UserMysekaiSiteHousingLayout> all = (Users.UserMysekaiSiteHousingLayouts ?? new UserMysekaiSiteHousingLayout[0])
				.Where(l => l.mysekaiSiteId != site.mysekaiSiteId).ToList();
			all.Add(site);
			UserMysekaiSiteHousingLayout[] result = all.OrderBy(l => l.mysekaiSiteId).ToArray();
			Write(LayoutsPath, CP.BinarySerializer.Serialize(result));
			return result;
		}

		// ------------------------------------------------------------------ layout presets

		private const string PresetsFile = "mysekai/presets.bin";

		private static string PresetDir => Path.Combine(Dir, "presets");

		/// <summary>The kept presets, each thumbnail put where the preset screen looks first (see <see cref="CacheFile"/>).</summary>
		public static UserMysekaiSiteHousingPresetSlot[] LoadPresets()
		{
			UserMysekaiSiteHousingPresetSlot[] slots = Load<UserMysekaiSiteHousingPresetSlot[]>(PresetsFile) ?? new UserMysekaiSiteHousingPresetSlot[0];
			foreach (UserMysekaiSiteHousingPresetSlot slot in slots) CacheFile(PresetDir, slot.thumbnailPath, "presetThumbnail");
			return slots;
		}

		/// <summary>
		/// PostUserMysekaiHousingPresetSlotApi: the site's saved layout (the screen saves it just before) goes into the slot,
		/// with the screenshot the game sends (base64) as thumbnail. A slot saved over keeps its name.
		/// </summary>
		public static UserMysekaiSiteHousingPresetSlot[] SavePreset(int groupId, int slotNo, UserMysekaiSiteHousingPresetSaveRequest request)
		{
			UserMysekaiSiteHousingLayout layout = (Users.UserMysekaiSiteHousingLayouts ?? new UserMysekaiSiteHousingLayout[0])
				.FirstOrDefault(l => l.mysekaiSiteId == request.mysekaiSiteId);
			UserMysekaiSiteHousingPresetSlot old = FindPreset(groupId, slotNo);
			string file = null;
			if (!string.IsNullOrEmpty(request.thumbnail))
			{
				file = "preset_" + groupId + "_" + slotNo + "_" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ".png";
				Write(Path.Combine(PresetDir, file), CP.Base64Utility.Decode(request.thumbnail));
				CacheFile(PresetDir, file, "presetThumbnail");
			}
			if (old != null && old.thumbnailPath != file) DeleteFile(PresetDir, old.thumbnailPath);
			var slot = new UserMysekaiSiteHousingPresetSlot
			{
				mysekaiSiteHousingPresetGroupId = groupId,
				slotNo = slotNo,
				name = old?.name,
				mysekaiSiteHousingLayouts = layout?.mysekaiSiteHousingLayouts ?? new List<UserMysekaiSiteHousingLayoutData>(),
				mysekaiFixtureSurfaceAppearances = layout?.mysekaiFixtureSurfaceAppearances ?? new List<MysekaiFixtureSurfaceAppearanceData>(),
				mysekaiPhenomenaId = layout?.mysekaiPhenomenaId ?? 0,
				thumbnailPath = file
			};
			return SavePresets(Presets().Where(p => p != old).Append(slot));
		}

		/// <summary>PostUserMysekaiHousingPresetSlotRenameApi.</summary>
		public static UserMysekaiSiteHousingPresetSlot[] RenamePresets(UserMysekaiSiteHousingPresetSlotNameSaveRequest request)
		{
			foreach (UserMysekaiSiteHousingPresetSlotNameRequest n in request.userMysekaiSiteHousingPresetSlotNames ?? new List<UserMysekaiSiteHousingPresetSlotNameRequest>())
			{
				UserMysekaiSiteHousingPresetSlot slot = FindPreset(n.mysekaiSiteHousingPresetGroupId, n.slotNo);
				if (slot != null) slot.name = n.name;
			}
			return SavePresets(Presets());
		}

		/// <summary>DeleteUserMysekaiHousingPresetSlotApi.</summary>
		public static UserMysekaiSiteHousingPresetSlot[] DeletePreset(int groupId, int slotNo)
		{
			UserMysekaiSiteHousingPresetSlot old = FindPreset(groupId, slotNo);
			if (old != null) DeleteFile(PresetDir, old.thumbnailPath);
			return SavePresets(Presets().Where(p => p != old));
		}

		private static UserMysekaiSiteHousingPresetSlot[] Presets() => Users.UserMysekaiSiteHousingPresetSlots ?? new UserMysekaiSiteHousingPresetSlot[0];

		private static UserMysekaiSiteHousingPresetSlot FindPreset(int groupId, int slotNo) =>
			Presets().FirstOrDefault(p => p.mysekaiSiteHousingPresetGroupId == groupId && p.slotNo == slotNo);

		private static UserMysekaiSiteHousingPresetSlot[] SavePresets(IEnumerable<UserMysekaiSiteHousingPresetSlot> slots)
		{
			UserMysekaiSiteHousingPresetSlot[] all = slots.OrderBy(p => p.mysekaiSiteHousingPresetGroupId).ThenBy(p => p.slotNo).ToArray();
			Save(PresetsFile, all);
			return all;
		}

		private static void DeleteFile(string dir, string name)
		{
			if (string.IsNullOrEmpty(name)) return;
			try
			{
				File.Delete(Path.Combine(dir, name));
			}
			catch (Exception ex)
			{
				Debug.LogError("[SekaiMS] " + name + " not deleted: " + ex.Message);
			}
		}

		// ------------------------------------------------------------------ photos

		/// <summary>The photo list, each photo's file put where the album looks first (see <see cref="CachePhotos"/>).</summary>
		public static UserMysekaiPhoto[] LoadPhotos()
		{
			UserMysekaiPhoto[] photos = Load<UserMysekaiPhoto[]>("mysekai/photos.bin") ?? new UserMysekaiPhoto[0];
			photos = photos.Where(p => File.Exists(Path.Combine(PhotoDir, p.imagePath))).ToArray();
			CachePhotos(photos);
			return photos;
		}

		/// <summary>
		/// PostUserMysekaiPhotoApi: the photo (base64 JPG, MysekaiPhotoShotUtility.EncodePhotoTexture) is kept as a file and
		/// listed under the seq the game picked. Film is not used up (SekaiMS has no limits). Returns the whole list.
		/// </summary>
		public static UserMysekaiPhoto[] SavePhoto(int seq, UserMysekaiPhotoSaveRequest request)
		{
			string file = "photo_" + seq + ".jpg";
			Write(Path.Combine(PhotoDir, file), CP.Base64Utility.Decode(request.photoImage));
			var photo = new UserMysekaiPhoto
			{
				seq = seq,
				mysekaiPhotoDecorationId = request.mysekaiPhotoDecorationId,
				obtainedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
				imagePath = file
			};
			UserMysekaiPhoto[] all = (Users.UserMysekaiPhotos ?? new UserMysekaiPhoto[0]).Where(p => p.seq != seq).Append(photo).OrderBy(p => p.seq).ToArray();
			Save("mysekai/photos.bin", all);
			CachePhotos(new[] { photo });
			return all;
		}

		/// <summary>
		/// The album reads a photo from Application.temporaryCachePath/mysekai_photo_album/imagePath and only downloads it
		/// from the game server when that file is missing (MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture),
		/// so the kept files are copied there (the temporary folder may have been emptied since).
		/// </summary>
		private static void CachePhotos(IEnumerable<UserMysekaiPhoto> photos)
		{
			foreach (UserMysekaiPhoto p in photos) CacheFile(PhotoDir, p.imagePath, "mysekai_photo_album");
		}

		/// <summary>
		/// Copies a kept image into Application.temporaryCachePath/folder, where the game looks before downloading
		/// (photos: mysekai_photo_album, preset thumbnails: presetThumbnail, MysekaiPresetUtility.CacheDirectoryPath).
		/// </summary>
		private static void CacheFile(string dir, string name, string folder)
		{
			if (string.IsNullOrEmpty(name)) return;
			try
			{
				string source = Path.Combine(dir, name);
				string target = Path.Combine(Application.temporaryCachePath, folder, name);
				if (File.Exists(target) || !File.Exists(source)) return;
				Directory.CreateDirectory(Path.GetDirectoryName(target));
				File.Copy(source, target);
			}
			catch (Exception ex)
			{
				Debug.LogError("[SekaiMS] " + name + " not copied to " + folder + ": " + ex.Message);
			}
		}
	}
}
