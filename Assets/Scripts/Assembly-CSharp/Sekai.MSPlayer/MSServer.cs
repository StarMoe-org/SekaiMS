using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS has no game server: APICore.SendRequest asks here first, and every call is answered on this machine.
	/// Calls with a route below get the server's answer (from MSMock and MSStore); any other call gets an empty success
	/// (lists empty, updatedResources an empty SuiteUser, which UserDataManager.UpdateAll skips field by field), so a read
	/// mark or a log post does nothing instead of putting up a network error. Unanswered paths are listed in Unrouted.
	/// </summary>
	public static class MSServer
	{
		private sealed class Route
		{
			public APICoreParam.Method Method;
			public Regex Path;
			public Func<object, Match, object> Answer;
		}

		private static readonly List<Route> Routes = new List<Route>
		{
			// LoginHelper.Execute (entering one's MySEKAI).
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai$"),
				Answer = (r, m) => MSMock.LoginResponse(MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion), MSLaunch.PhenomenaId) },
			// MysekaiLayoutEditService.PostUserMysekaiSaveLayout.
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/housing/layout$"),
				Answer = (r, m) => SaveLayout((UserMysekaiHousingEditLayoutRequest)r) },
			// Layout presets (ScreenLayerMysekaiPreset): save the site's layout into a slot, apply one, rename, delete.
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/housing/preset/(\d+)/slot/(\d+)$"),
				Answer = (r, m) => new SuiteUser { userMysekaiSiteHousingPresetSlots = MSStore.SavePreset(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), (UserMysekaiSiteHousingPresetSaveRequest)r) } },
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/housing/preset/\d+/slot/\d+/apply$"),
				Answer = (r, m) => ApplyPreset((UserMysekaiSiteHousingPresetSlotApplyRequest)r) },
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/housing/preset/slot/rename$"),
				Answer = (r, m) => new SuiteUser { userMysekaiSiteHousingPresetSlots = MSStore.RenamePresets((UserMysekaiSiteHousingPresetSlotNameSaveRequest)r) } },
			new Route { Method = APICoreParam.Method.DELETE, Path = new Regex(@"^user/\d+/mysekai/housing/preset/(\d+)/slot/(\d+)$"),
				Answer = (r, m) => new SuiteUser { userMysekaiSiteHousingPresetSlots = MSStore.DeletePreset(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)) } },
			// Avatar setting (VirtualLiveSetting*Page): costume, accessory, skin colour or coordinate; penlight; favourite motions.
			new Route { Method = APICoreParam.Method.PUT, Path = new Regex(@"^user/\d+/avatar$"),
				Answer = (r, m) => SetAvatar((UserAvatarRequest)r) },
			new Route { Method = APICoreParam.Method.PATCH, Path = new Regex(@"^user/\d+/penlight/\d+$"),
				Answer = (r, m) => SetPenlight((UserPenlightRequest)r) },
			new Route { Method = APICoreParam.Method.PATCH, Path = new Regex(@"^user/\d+/avatar-motion-favorite$"),
				Answer = (r, m) => SetMotionFavorites((UserAvatarMotionFavoriteRequest)r) },
			// Photo mode's save (MysekaiPhotoAPIService) and the photo on the MySEKAI info page.
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/photo/(\d+)$"),
				Answer = (r, m) => new SuiteUser { userMysekaiPhotos = MSStore.SavePhoto(int.Parse(m.Groups[1].Value), (UserMysekaiPhotoSaveRequest)r) } },
			new Route { Method = APICoreParam.Method.PATCH, Path = new Regex(@"^user/\d+/mysekai/photo/set-to-mysekai-info$"),
				Answer = (r, m) => SetInfoPhoto((UserMysekaiPhotoSetToMysekaiInfoRequest)r) },
			// The gate's menu: change the gate set at home (its unit's characters visit instead).
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/gate/change$"),
				Answer = (r, m) => ChangeGate((UserMysekaiGateChangeGateRequest)r) },
			// Colorful pass: invite a character through the gate (ScreenLayerMysekaiGateInvitation); harvest everything around.
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/gate/reserve/(\d+)$"),
				Answer = (r, m) => Invite(int.Parse(m.Groups[1].Value)) },
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/bulk-harvest$"),
				Answer = (r, m) => BulkHarvest((UserMysekaiSiteBulkHarvestRequest)r) },
			// The workbench (MysekaiCraftService): a fixture or a canvas (for a card) is made and kept.
			new Route { Method = APICoreParam.Method.POST, Path = new Regex(@"^user/\d+/mysekai/craft$"),
				Answer = (r, m) => Craft((UserMysekaiCraftRequest)r) },
			// The record player: put a record on, take it off.
			new Route { Method = APICoreParam.Method.PUT, Path = new Regex(@"^user/\d+/mysekai/music-play/set$"),
				Answer = (r, m) => SetMusic((UserMysekaiMusicPlaySetRequest)r) },
			new Route { Method = APICoreParam.Method.PUT, Path = new Regex(@"^user/\d+/mysekai/music-play/eject$"),
				Answer = (r, m) => EjectMusic((UserMysekaiMusicPlayEjectRequest)r) },
		};

		/// <summary>Paths answered with an empty success since start, with how often.</summary>
		public static readonly Dictionary<string, int> Unrouted = new Dictionary<string, int>();

		/// <summary>Called by APICore.SendRequest before anything goes on the network.</summary>
		public static bool TryRespond<A, B>(string api, APICoreParam.Method method, A request, out B response)
		{
			string path = PathOf(api);
			foreach (Route route in Routes)
			{
				Match match;
				if (route.Method != method || !(match = route.Path.Match(path)).Success) continue;
				object answer = route.Answer(request, match);
				response = Fresh(answer is B b ? b : Empty<B>());
				return true;
			}
			string key = method + " " + Regex.Replace(path, @"\d{6,}", "{id}");
			Unrouted.TryGetValue(key, out int seen);
			Unrouted[key] = seen + 1;
			if (seen == 0) Debug.LogWarning("[SekaiMS] no local answer for " + key + ": empty success");
			response = Empty<B>();
			return true;
		}

		/// <summary>The API path after the server address, without a query.</summary>
		private static string PathOf(string api)
		{
			string path = api ?? string.Empty;
			string root = EnvironmentConfig.ApiUrlBase ?? string.Empty;
			if (root.Length > 0 && path.StartsWith(root, StringComparison.Ordinal)) path = path.Substring(root.Length);
			int q = path.IndexOf('?');
			if (q >= 0) path = path.Substring(0, q);
			return path.Trim('/');
		}

		/// <summary>
		/// The answer as the game would get it from the network: serialized and read back, so it shares no object with what
		/// MSStore keeps or with the request (the game edits its user data in place; a preset holding the same layout lists
		/// as the site emptied along with it), and deserialize callbacks run.
		/// </summary>
		private static B Fresh<B>(B answer)
		{
			if (answer == null) return answer;
			try
			{
				return CP.BinarySerializer.Deserialize<B>(CP.BinarySerializer.Serialize(answer));
			}
			catch (Exception ex)
			{
				Debug.LogError("[SekaiMS] answer " + typeof(B).Name + " not copied, given as is: " + ex.Message);
				return answer;
			}
		}

		/// <summary>
		/// A response object with every list, array and SuiteUser field present and empty. A SuiteUser itself (the answer of
		/// gather, spawn and other calls) comes back with nothing set: UpdateAll takes an empty array as the new list and
		/// would wipe that part of the account (a null field it skips).
		/// </summary>
		public static B Empty<B>()
		{
			Type t = typeof(B);
			if (t == typeof(SuiteUser)) return (B)(object)new SuiteUser();
			if (t.IsValueType || t.IsAbstract || t.GetConstructor(Type.EmptyTypes) == null) return default;
			B value = (B)Activator.CreateInstance(t);
			foreach (FieldInfo f in t.GetFields(BindingFlags.Instance | BindingFlags.Public))
			{
				if (f.GetValue(value) != null) continue;
				Type ft = f.FieldType;
				if (ft == typeof(SuiteUser))
				{
					f.SetValue(value, new SuiteUser());
				}
				else if (ft.IsArray)
				{
					f.SetValue(value, Array.CreateInstance(ft.GetElementType(), 0));
				}
				else if (ft.IsGenericType && typeof(IList).IsAssignableFrom(ft) && ft.GetConstructor(Type.EmptyTypes) != null)
				{
					f.SetValue(value, Activator.CreateInstance(ft));
				}
			}
			return value;
		}

		// ------------------------------------------------------------------ answers

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>The avatar as the request sets it (each page sends the whole avatar, the parts it does not change as they are).</summary>
		private static UserAvatarResponse SetAvatar(UserAvatarRequest request)
		{
			var avatar = new UserAvatar
			{
				avatarCostumeId = request.avatarCostumeId,
				avatarAccessoryId = request.avatarAccessoryId,
				avatarSkinColorId = request.avatarSkinColorId,
				avatarCoordinateId = request.avatarCoordinateId
			};
			MSStore.Save(MSMock.AvatarFile, avatar);
			UserAvatarResponse response = Empty<UserAvatarResponse>();
			response.updatedResources.userAvatar = avatar;
			return response;
		}

		/// <summary>The penlight page marks the one in use as favourite: that one on, the others off.</summary>
		private static UserPenlightResponse SetPenlight(UserPenlightRequest request)
		{
			UserPenlight[] penlights = (Users.penlights ?? new UserPenlight[0])
				.Select(p => new UserPenlight { penlightId = p.penlightId, favoriteFlg = p.penlightId == request.penlightId ? request.favoriteFlg : p.favoriteFlg && !request.favoriteFlg })
				.ToArray();
			MSStore.Save(MSMock.PenlightsFile, penlights);
			UserPenlightResponse response = Empty<UserPenlightResponse>();
			response.updatedResources.userPenlights = penlights;
			return response;
		}

		private static UserAvatarMotionFavoriteResponse SetMotionFavorites(UserAvatarMotionFavoriteRequest request)
		{
			UserAvatarMotionFavorite[] favorites = request.userAvatarMotionFavorites ?? new UserAvatarMotionFavorite[0];
			MSStore.Save(MSMock.MotionFavoritesFile, favorites);
			UserAvatarMotionFavoriteResponse response = Empty<UserAvatarMotionFavoriteResponse>();
			response.updatedResources.userAvatarMotionFavorites = favorites;
			return response;
		}

		private static SuiteUser SetInfoPhoto(UserMysekaiPhotoSetToMysekaiInfoRequest request)
		{
			int seq = request.userMysekaiPhotoSeq ?? 0;
			MSStore.Save(MSMock.InfoPhotoFile, new[] { seq });
			UserMysekaiGamedata gamedata = Users.UserMysekaiGamedata;
			if (gamedata != null) gamedata.userMysekaiPhotoSeq = seq;
			return new SuiteUser { userMysekaiGamedata = gamedata };
		}

		private static UserMysekaiGateCharacterVisitResponse ChangeGate(UserMysekaiGateChangeGateRequest request)
		{
			int gateId = request.afterMysekaiGateId;
			foreach (UserMysekaiGate g in Users.UserMysekaiGates ?? new UserMysekaiGate[0]) g.isSettingAtHomeSite = g.mysekaiGateId == gateId;
			MSStore.Save(MSMock.GateFile, new[] { gateId });
			MSStore.Save(MSMock.InvitedFile, new int[0]);
			UserMysekaiGateCharacterVisitResponse response = MSMock.GateVisit(MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion), gateId);
			// MysekaiGateChangeService hands updatedResources to UpdateAll (null throws): the gates with the new one set.
			response.updatedResources = new SuiteUser { userMysekaiGates = Users.UserMysekaiGates };
			return response;
		}

		/// <summary>The invited character visits with the gate's visitors (and talks among them) from now on.</summary>
		private static UserMysekaiGateCharacterVisitResponse Invite(int gameCharacterUnitId)
		{
			int[] invited = MSMock.Invited.Where(u => u != gameCharacterUnitId).Append(gameCharacterUnitId).ToArray();
			MSStore.Save(MSMock.InvitedFile, invited);
			UserMysekaiGateCharacterVisitResponse response = MSMock.GateVisit(MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion), MSMock.CurrentGateId, invited);
			response.updatedResources = new SuiteUser();
			return response;
		}

		/// <summary>
		/// The workbench: the fixture in the colour picked is made as many times as asked and kept (mysekai/crafted-fixtures.bin);
		/// a canvas is made for the card picked after "メンバー選択へ" (mysekai/canvases.bin). Materials stay full; tools never
		/// wear out (owned already).
		/// </summary>
		private static SuiteUser Craft(UserMysekaiCraftRequest request)
		{
			JObject blueprint = MSMock.Table(MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion), "mysekaiBlueprints")
				.FirstOrDefault(b => (b.Value<int?>("id") ?? 0) == request.blueprintId);
			if (blueprint == null) return new SuiteUser();
			int targetId = blueprint.Value<int?>("craftTargetId") ?? 0;
			int quantity = Math.Max(1, request.quantity);
			switch ((string)blueprint["mysekaiCraftType"])
			{
				case "mysekai_fixture":
				{
					// CraftPreview sends no colour for a fixture that has one only (and 1 for a bad one): textureId 1.
					var made = new UserMysekaiFixture
					{
						mysekaiFixtureId = targetId,
						textureId = request.textureId > 0 ? request.textureId.Value : 1,
						quantity = quantity,
						lastObtainedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
					};
					MSStore.AddCraftedFixture(made);
					List<UserMysekaiFixture> owned = (Users.UserMysekaiFixtures ?? new UserMysekaiFixture[0]).ToList();
					MSMock.AddFixtures(owned, new[] { made });
					return new SuiteUser { userMysekaiFixtures = owned.ToArray() };
				}
				case "mysekai_canvas":
					if (request.cardId == null) return new SuiteUser();
					return new SuiteUser { userMysekaiCanvases = MSStore.AddCanvases(targetId, request.cardId.Value, request.isSpecialTraining == true, quantity) };
				default:
					return new SuiteUser();
			}
		}

		/// <summary>The client already rolled the drops it gathers; they come back as obtained (quantities stay full).</summary>
		private static UserMysekaiSiteBulkHarvestResponse BulkHarvest(UserMysekaiSiteBulkHarvestRequest request)
		{
			List<UserResource> obtained = (request.gatherMysekaiSiteHarvestResourceDrops ?? new List<MysekaiSiteHarvestResourceDrop>())
				.GroupBy(d => (d.resourceType, d.resourceId))
				.Select(g => new UserResource(g.Key.resourceId, g.Key.resourceType, 0, g.Sum(d => d.quantity)))
				.ToList();
			return new UserMysekaiSiteBulkHarvestResponse
			{
				updatedResources = new SuiteUser(),
				obtainedDropResources = obtained,
				playerRankRewards = new List<UserResource>(),
				isInBreakTime = false
			};
		}

		private static SuiteUser SetMusic(UserMysekaiMusicPlaySetRequest request)
		{
			var setting = new UserMysekaiMusicPlayFixtureSetting
			{
				mysekaiSiteId = request.mysekaiSiteId,
				mysekaiMusicRecordId = request.mysekaiMusicRecordId,
				musicVocalId = request.musicVocalId ?? 0,
				isInstrumental = request.isInstrumental
			};
			return SaveMusic((Users.UserMysekaiMusicPlayFixtureSettings ?? new UserMysekaiMusicPlayFixtureSetting[0])
				.Where(x => x.mysekaiSiteId != request.mysekaiSiteId).Append(setting));
		}

		private static SuiteUser EjectMusic(UserMysekaiMusicPlayEjectRequest request)
		{
			return SaveMusic((Users.UserMysekaiMusicPlayFixtureSettings ?? new UserMysekaiMusicPlayFixtureSetting[0])
				.Where(x => x.mysekaiSiteId != request.mysekaiSiteId));
		}

		private static SuiteUser SaveMusic(IEnumerable<UserMysekaiMusicPlayFixtureSetting> settings)
		{
			UserMysekaiMusicPlayFixtureSetting[] all = settings.OrderBy(x => x.mysekaiSiteId).ToArray();
			MSStore.Save(MSMock.MusicFile, all);
			return new SuiteUser { userMysekaiMusicPlayFixtureSettings = all };
		}

		/// <summary>A preset's layouts are saved like edited ones (the request carries them whole).</summary>
		private static UserMysekaiHousingEditLayoutResponse ApplyPreset(UserMysekaiSiteHousingPresetSlotApplyRequest request)
		{
			UserMysekaiHousingEditLayoutResponse response = Empty<UserMysekaiHousingEditLayoutResponse>();
			foreach (UserMysekaiHousingEditLayoutRequest layout in request.layouts ?? new List<UserMysekaiHousingEditLayoutRequest>())
			{
				response.updatedResources.userMysekaiSiteHousingLayouts = MSStore.SaveLayout(layout);
			}
			return response;
		}

		private static UserMysekaiHousingEditLayoutResponse SaveLayout(UserMysekaiHousingEditLayoutRequest request)
		{
			UserMysekaiHousingEditLayoutResponse response = Empty<UserMysekaiHousingEditLayoutResponse>();
			response.updatedResources.userMysekaiSiteHousingLayouts = MSStore.SaveLayout(request);
			return response;
		}
	}
}
