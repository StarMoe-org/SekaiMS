using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// The account SekaiMS runs with (no server): MySEKAI past its tutorial at the highest rank, every fixture in every
	/// colour, every material, tool, record, weather, photo frame and avatar part, all gates at their highest level.
	/// Shape follows SekaiMV's MVMock (cards, deck, 3D costumes); the MySEKAI part fills what PostUserMysekaiApi's
	/// updatedResources would carry. Ids come from the synced master JSON (MasterDataManager has no getter for most of
	/// these tables).
	/// </summary>
	public static class MSMock
	{
		public const long MockUserId = 1000000000000001L;

		/// <summary>
		/// Owned count of every fixture in every colour at start (2,885 of them: about 29 million in all, the chest has no limit
		/// here); the edit list offers quantity minus placed, and the workbench makes more (MSStore.AddCraftedFixture).
		/// </summary>
		public const int FixtureQuantity = 9999;

		public const int MaterialQuantity = 9999;

		/// <summary>The gate set at the home site: 1 = Leo/need (light_sound), as the master mysekaiGates rows.</summary>
		public const int HomeGateId = 1;

		/// <summary>Owned count of each MySEKAI item (photo film, blueprints): film is what photo mode checks before a shot.</summary>
		public const int ItemQuantity = 999;

		// What the player changed, kept by MSStore (paths under the user folder) and put over the built account.
		public const string AvatarFile = "avatar.bin";
		public const string PenlightsFile = "penlights.bin";
		public const string MotionFavoritesFile = "avatar-motion-favorites.bin";
		public const string InfoPhotoFile = "mysekai/info-photo.bin";
		public const string GateFile = "mysekai/gate.bin";
		public const string MusicFile = "mysekai/music-play.bin";
		/// <summary>Characters invited through the gate (gameCharacterUnitIds); they visit until the gate is changed.</summary>
		public const string InvitedFile = "mysekai/invited.bin";

		public static int[] Invited => MSStore.Load<int[]>(InvitedFile) ?? new int[0];

		private const int ShuffleVisitors = 6;

		/// <summary>The gate set at the home site: the one the player changed to, or <see cref="HomeGateId"/>.</summary>
		public static int CurrentGateId
		{
			get
			{
				int[] saved = MSStore.Load<int[]>(GateFile);
				return saved != null && saved.Length > 0 && saved[0] > 0 ? saved[0] : HomeGateId;
			}
		}

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>Builds the account from the loaded master data and hands it to UserDataManager.</summary>
		public static void Use(string masterDir)
		{
			// The game's clock is the server's (TimeUtility.GetCurrentTimestamp = last server date + time since): without one
			// it reads 1970, and lists filtered by publishedAt come out almost empty. Set first: the MySEKAI refresh time uses it.
			M.SaveSystemData(new SystemResponse { serverDate = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
			SuiteUser s = Build(masterDir);
			Normalize(s);
			Users.UpdateAll(s);
			// The logged-in account (login sets it): MySEKAI's owner check and the API paths read this id, not UserDataManager's.
			UserAccountManager account = CP.SingletonMonoBehaviour<UserAccountManager>.Instance;
			if (account.Data == null) account.Load();
			if (account.Data != null) account.Data.UserId = MockUserId;
		}

		private static SuiteUser Build(string masterDir)
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var s = new SuiteUser();

			// --- cards: every card, trained when it can be (OfflineMysekaiRoom reads the deck leader for the player's room info) ---
			Dictionary<CardRarityType, MasterCardRarity> rarities = M.GetMasterCardRarityMap();
			var cards = new List<UserCard>();
			foreach (MasterCard mc in M.GetMasterCardMap().Values.OrderBy(c => c.id))
			{
				rarities.TryGetValue(mc.RarityType, out MasterCardRarity r);
				bool trainable = r != null && r.trainingMaxLevel > 0;
				cards.Add(new UserCard
				{
					userId = MockUserId,
					cardId = mc.id,
					level = r == null ? 1 : (trainable ? r.trainingMaxLevel : r.maxLevel),
					skillLevel = r == null ? 1 : Math.Max(1, r.maxSkillLevel),
					masterRank = 5,
					specialTrainingStatus = trainable ? "done" : "not_doing",
					defaultImage = trainable ? "special_training" : "original",
					createdAt = now,
					episodes = new UserCardEpisode[0]
				});
			}
			s.userCards = cards.ToArray();

			// --- account ---
			s.userRegistration = new UserRegistration { userId = MockUserId, platform = "android", registeredAt = (ulong)now };
			// Highest player rank (levels, levelType user): some MySEKAI features open at a player rank.
			JObject topRank = Table(masterDir, "levels").Where(l => (string)l["levelType"] == "user").OrderBy(l => Int(l, "level")).LastOrDefault();
			s.userGamedata = new UserGamedata
			{
				userId = MockUserId, name = "SekaiMS", deck = 1,
				rank = topRank != null ? Int(topRank, "level") : 1,
				totalExp = topRank != null ? Int(topRank, "totalExp") : 0
			};
			// The server always sends both; the general header reads them (ScreenLayerHeader.UpdatePlayerInfo).
			s.userChargedCurrency = new ChargedCurrency { paid = 0, free = 0, paidUnitPrices = new List<UserGamedata.PaidUnitPrice>() };
			s.userBoost = new Boost { current = 10 };
			s.userProfile = new UserProfile { word = string.Empty, profileImageType = "leader", twitterId = string.Empty };
			// A full deck of five (an empty slot is card 0, which the card cache logs as missing).
			int[] members = cards.Select(c => c.cardId).Take(5).ToArray();
			int Member(int i) => members.Length == 0 ? 0 : members[Math.Min(i, members.Length - 1)];
			s.userDecks = new[]
			{
				new UserDeck
				{
					userId = MockUserId, deckId = 1, name = "1", leader = Member(0), subLeader = Member(1),
					member1 = Member(0), member2 = Member(1), member3 = Member(2), member4 = Member(3), member5 = Member(4)
				}
			};
			s.userCharacters = M.GetMasterGameCharacterList().Select(c => new UserCharacter { userId = MockUserId, characterId = c.id, characterRank = 1 }).ToArray();
			s.userMusics = M.GetMasterMusicAllMap().Keys.Select(id => new UserMusic { musicId = id }).ToArray();
			// Every vocal version owned: the record player locks the ones that are not and leaves out the Connect Live ones.
			s.userMusicVocals = (M.GetMasterMusicVocalAll() ?? new MasterMusicVocal[0])
				.Select(v => new UserMusicVocal { musicId = v.musicId, musicVocalId = v.id }).ToList();

			// --- 3D costumes (as SekaiMV): every costume available, each character in the game's default setup per unit ---
			s.userCostume3dStatuses = M.GetMasterCostume3DMap().Keys
				.Select(id => new UserCostume3DStatus { costume3dId = id, status = CostumeStatus.available.ToString(), obtainedAt = now }).ToArray();
			s.userCharacterCostume3ds = Table(masterDir, "character3ds")
				.Where(c => (string)c["characterType"] == "game_character" && Int(c, "characterId") > 0 && !string.IsNullOrEmpty((string)c["unit"]))
				.GroupBy(c => (Int(c, "characterId"), (string)c["unit"])).Select(g => g.OrderBy(c => Int(c, "id")).First())
				.Select(c => new UserCharacterCostume3D(Int(c, "characterId"), (string)c["unit"], Int(c, "headCostume3dId"), Int(c, "hairCostume3dId"), Int(c, "bodyCostume3dId")))
				.ToArray();

			// --- avatar (the player in MySEKAI is the virtual live avatar): every part owned, the first of each worn ---
			int[] costumes = Ids(masterDir, "avatarCostumes"), accessories = Ids(masterDir, "avatarAccessories");
			int[] skins = Ids(masterDir, "avatarSkinColors"), coordinates = Ids(masterDir, "avatarCoordinates");
			s.userAvatar = new UserAvatar
			{
				avatarCostumeId = costumes.FirstOrDefault(),
				avatarAccessoryId = accessories.FirstOrDefault(),
				avatarSkinColorId = skins.FirstOrDefault(),
				avatarCoordinateId = null
			};
			s.userAvatarCostumes = costumes.Select(id => new UserAvatarCostume { avatarCostumeId = id }).ToArray();
			s.userAvatarAccessories = accessories.Select(id => new UserAvatarAccessory { avatarAccessoryId = id }).ToArray();
			s.userAvatarSkinColors = skins.Select(id => new UserAvatarSkinColor { avatarSkinColorId = id }).ToArray();
			s.userAvatarCoordinates = coordinates.Select(id => new UserAvatarCoordinate { avatarCoordinateId = id }).ToArray();
			s.userAvatarMotions = Ids(masterDir, "avatarMotions").Select(id => new UserAvatarMotion { avatarMotionId = id }).ToArray();
			// Penlights (a tab of the avatar setting): every one, the first in use.
			int[] penlights = Ids(masterDir, "penlights");
			s.userPenlights = penlights.Select(id => new UserPenlight { penlightId = id, favoriteFlg = id == penlights.FirstOrDefault() }).ToArray();
			// Motion palette: a new account starts with five (VirtualLiveAvatarMotionSelector shows five; the motion page
			// indexes its first slot): the first five motions by seq.
			s.userAvatarMotionFavorites = Table(masterDir, "avatarMotions").OrderBy(m => Int(m, "seq")).Take(5)
				.Select((m, i) => new UserAvatarMotionFavorite { avatarMotionId = Int(m, "id"), num = i }).ToArray();
			// The player's own choices from earlier runs.
			s.userAvatar = MSStore.Load<UserAvatar>(AvatarFile) ?? s.userAvatar;
			s.userPenlights = MSStore.Load<UserPenlight[]>(PenlightsFile) ?? s.userPenlights;
			s.userAvatarMotionFavorites = MSStore.Load<UserAvatarMotionFavorite[]>(MotionFavoritesFile) ?? s.userAvatarMotionFavorites;

			BuildMysekai(s, masterDir, now);
			return s;
		}

		private static void BuildMysekai(SuiteUser s, string masterDir, long now)
		{
			// Highest rank and possession levels; the tutorial is over (a null gamedata means the prologue).
			List<JObject> ranks = Table(masterDir, "mysekaiRanks");
			JObject top = ranks.OrderBy(r => Int(r, "mysekaiRank")).LastOrDefault();
			s.userMysekaiGamedata = new UserMysekaiGamedata
			{
				mysekaiRank = top != null ? Int(top, "mysekaiRank") : 1,
				totalExp = top != null ? Int(top, "totalExp") : 0,
				mysekaiConvertFixtureLevel = MaxOf(masterDir, "mysekaiConvertFixtureLevels", "level", 1),
				mysekaiMaterialPossessionLevel = MaxOf(masterDir, "mysekaiMaterialPossessions", "level", 1),
				mysekaiFixturePossessionLevel = MaxOf(masterDir, "mysekaiFixturePossessions", "level", 1),
				refreshedAt = now,
				isMysekaiTutorialEnd = true
			};

			// Every fixture in its own colour (textureId 1) and in each other colour the master lists. Not the canvases: a canvas
			// shows one card's picture, so it is made for a card at the workbench, as in the game (userMysekaiCanvases); one
			// owned as a plain fixture had no card and broke the layout save.
			var fixtures = new List<UserMysekaiFixture>();
			foreach (JObject f in Table(masterDir, "mysekaiFixtures"))
			{
				if ((string)f["mysekaiFixtureType"] == "canvas") continue;
				int id = Int(f, "id");
				fixtures.Add(new UserMysekaiFixture { mysekaiFixtureId = id, textureId = 1, quantity = FixtureQuantity, lastObtainedAt = now });
				if (f["mysekaiFixtureAnotherColors"] is JArray colors)
				{
					foreach (JToken c in colors)
					{
						int texture = c.Value<int?>("textureId") ?? 0;
						if (texture > 1)
						{
							fixtures.Add(new UserMysekaiFixture { mysekaiFixtureId = id, textureId = texture, quantity = FixtureQuantity, lastObtainedAt = now });
						}
					}
				}
			}
			// With the ones made at the workbench in earlier runs.
			AddFixtures(fixtures, MSStore.LoadCraftedFixtures());
			s.userMysekaiFixtures = fixtures.ToArray();
			s.userMysekaiCanvases = MSStore.LoadCanvases();

			s.userMysekaiMaterials = Ids(masterDir, "mysekaiMaterials")
				.Select(id => new UserMysekaiMaterial { mysekaiMaterialId = id, quantity = MaterialQuantity, lastObtainedAt = now }).ToArray();
			s.userMysekaiMaterialPossession = new UserMysekaiMaterialPossession { quantity = 0 };
			s.userMysekaiTools = Table(masterDir, "mysekaiTools")
				.Select(t => new UserMysekaiTool { mysekaiToolId = Int(t, "id"), quantity = 1, durability = Math.Max(1, Int(t, "maxDurability")), lastObtainedAt = now }).ToArray();
			// Every blueprint, so the workbench lists everything (MSServer.Craft: a made fixture adds to the owned ones).
			s.userMysekaiBlueprints = Ids(masterDir, "mysekaiBlueprints").Select(id => new UserMysekaiBlueprint { mysekaiBlueprintId = id, obtainedAt = now }).ToArray();
			s.userMysekaiMusicRecords = Ids(masterDir, "mysekaiMusicRecords").Select(id => new UserMysekaiMusicRecord { mysekaiMusicRecordId = id, obtainedAt = now }).ToArray();
			s.userMysekaiPhenomenas = Ids(masterDir, "mysekaiPhenomenas").Select(id => new UserMysekaiPhenomena { mysekaiPhenomenaId = id, obtainedAt = now }).ToArray();
			s.userMysekaiPhotoDecorations = Ids(masterDir, "mysekaiPhotoDecorations")
				.Select(id => new UserMysekaiPhotoDecoration { mysekaiPhotoDecorationId = id, obtainedAt = now }).ToArray();
			s.userMysekaiItems = Ids(masterDir, "mysekaiItems").Select(id => new UserMysekaiItem { mysekaiItemId = id, quantity = ItemQuantity }).ToArray();
			// Photos taken in earlier runs, and the one shown on the MySEKAI info page.
			s.userMysekaiPhotos = MSStore.LoadPhotos();
			s.userMysekaiSiteHousingPresetSlots = MSStore.LoadPresets();
			// The colorful pass without end: ten preset slots, character invitations at the gate, bulk harvest.
			s.userMysekaiColorfulPass = new UserMysekaiColorfulPass { mysekaiColorfulPassId = 1, expiredAt = DateTimeOffset.UtcNow.AddYears(100).ToUnixTimeMilliseconds() };
			int[] infoPhoto = MSStore.Load<int[]>(InfoPhotoFile);
			int infoSeq = infoPhoto != null && infoPhoto.Length > 0 ? infoPhoto[0] : 0;
			s.userMysekaiGamedata.userMysekaiPhotoSeq = s.userMysekaiPhotos.Any(p => p.seq == infoSeq) ? infoSeq : 0;

			// Gates: each at its highest level in mysekaiGateLevels; the home site has HomeGateId.
			int homeGate = CurrentGateId;
			Dictionary<int, int> gateMax = Table(masterDir, "mysekaiGateLevels").GroupBy(g => Int(g, "mysekaiGateId")).ToDictionary(g => g.Key, g => g.Max(x => Int(x, "level")));
			s.userMysekaiGates = Ids(masterDir, "mysekaiGates").Select(id => new UserMysekaiGate
			{
				mysekaiGateId = id,
				mysekaiGateLevel = gateMax.TryGetValue(id, out int level) ? level : 1,
				lastRefreshedAt = now,
				isSettingAtHomeSite = id == homeGate
			}).ToArray();
			// The record on each site's player (PutUserMysekaiMusicPlaySetApi).
			s.userMysekaiMusicPlayFixtureSettings = MSStore.Load<UserMysekaiMusicPlayFixtureSetting[]>(MusicFile) ?? new UserMysekaiMusicPlayFixtureSetting[0];
			// The layouts the player saved, or the starting one.
			s.userMysekaiSiteHousingLayouts = MSStore.LoadLayouts();
			// Every MySEKAI mission done: the last sheet (by seq) and nothing left on it (MysekaiMissionUtility.IsAllCompleted).
			JObject lastSheet = Table(masterDir, "mysekaiNormalMissionSheets").OrderBy(m => Int(m, "seq")).LastOrDefault();
			if (lastSheet != null)
			{
				s.userMysekaiNormalMissionSheet = new UserMysekaiNormalMissionSheet { mysekaiNormalMissionSheetId = Int(lastSheet, "id") };
				s.userMysekaiNormalMissions = new UserMysekaiNormalMission[0];
			}
			// Every stamina kind full (master mysekaiStaminas: 1000 / 1000 / 10000): bulk harvest spends an object's hp each.
			int MaxStamina(string type) => Table(masterDir, "mysekaiStaminas").Where(t => (string)t["mysekaiStaminaType"] == type).Select(t => Int(t, "maxStamina")).DefaultIfEmpty(1000).First();
			s.userMysekaiStamina = new UserMysekaiStamina { normalStamina = MaxStamina("normal"), enhanceStamina = MaxStamina("enhance"), boostStamina = MaxStamina("boost") };
			s.userMysekaiVisitSetting = new UserMysekaiVisitSetting { mysekaiRoomAcceptUserType = MysekaiRoomAcceptUserType.reject.ToString() };
		}

		/// <summary>
		/// Adds made fixtures to the owned ones, each as a new entry (the game's list is not changed in place): to its fixture
		/// and colour, or listed on its own when that colour is not owned yet.
		/// </summary>
		public static void AddFixtures(List<UserMysekaiFixture> owned, IEnumerable<UserMysekaiFixture> made)
		{
			foreach (UserMysekaiFixture m in made)
			{
				if (m == null || m.quantity <= 0) continue;
				int i = owned.FindIndex(f => f.mysekaiFixtureId == m.mysekaiFixtureId && f.textureId == m.textureId);
				UserMysekaiFixture had = i >= 0 ? owned[i] : null;
				var sum = new UserMysekaiFixture
				{
					mysekaiFixtureId = m.mysekaiFixtureId,
					textureId = m.textureId,
					quantity = (had != null ? had.quantity : 0) + m.quantity,
					lastObtainedAt = Math.Max(had != null ? had.lastObtainedAt : 0, m.lastObtainedAt)
				};
				if (i >= 0) owned[i] = sum;
				else owned.Add(sum);
			}
		}

		// ------------------------------------------------------------------ PostUserMysekaiApi

		/// <summary>
		/// What PostUserMysekaiApi answers on entering one's own MySEKAI (LoginHelper.Execute): today's weather schedule and
		/// the visitors of the gate set at home with the talks the server picked (see <see cref="GateVisit"/>).
		/// </summary>
		public static UserMysekaiResponse LoginResponse(string masterDir, int phenomenaId)
		{
			UserMysekaiGamedata gamedata = Users.UserMysekaiGamedata;
			UserMysekaiGate gate = Users.UserMysekaiGates?.FirstOrDefault(g => g.isSettingAtHomeSite);
			return new UserMysekaiResponse
			{
				mysekaiPhenomenaSchedules = Schedule(gamedata != null ? gamedata.refreshedAt : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), phenomenaId),
				isRefreshed = false,
				isEnabled = true,
				userMysekaiGateCharacterVisit = GateVisit(masterDir, gate != null ? gate.mysekaiGateId : HomeGateId, Invited)
			};
		}

		/// <summary>
		/// The gate's visitors with their talks, as login and PostUserMysekaiGateChangeApi answer: every character the gate's
		/// lottery can bring (mysekaiGateCharacterLotteries) plus the invited ones, and every talk among only them.
		/// </summary>
		public static UserMysekaiGateCharacterVisitResponse GateVisit(string masterDir, int gateId, IEnumerable<int> invited = null)
		{
			List<int> pool = Table(masterDir, "mysekaiGateCharacterLotteries")
				.Where(l => Int(l, "mysekaiGateId") == gateId).Select(l => Int(l, "gameCharacterUnitId")).Distinct().OrderBy(u => u).ToList();
			// The shuffle gate's pool is every character (30): like a unit gate, ShuffleVisitors of them come, others by invitation.
			// A new set each refresh period (5 h and 17 h, the game's mysekaiRefreshTimePeriods).
			if (Table(masterDir, "mysekaiGates").Any(g => Int(g, "id") == gateId && (string)g["mysekaiGateType"] == "shuffle"))
			{
				int period = (int)((DateTime.Now.Ticks / TimeSpan.TicksPerHour - 5) / 12);
				var random = new System.Random(period * 31 + gateId);
				pool = pool.OrderBy(_ => random.Next()).Take(ShuffleVisitors).ToList();
			}
			var units = new HashSet<int>(pool);
			if (invited != null) units.UnionWith(invited);
			// A unit group lists its units in gameCharacterUnitId1..n; a visitor is a group of one.
			var groups = new Dictionary<int, HashSet<int>>();
			foreach (JObject g in Table(masterDir, "mysekaiGameCharacterUnitGroups"))
			{
				groups[Int(g, "id")] = new HashSet<int>(g.Properties().Where(p => p.Name.StartsWith("gameCharacterUnitId", StringComparison.Ordinal))
					.Select(p => p.Value.Value<int?>() ?? 0).Where(v => v > 0));
			}
			List<int> visitors = groups.Where(g => g.Value.Count == 1 && units.Contains(g.Value.First())).Select(g => g.Key).OrderBy(id => id).ToList();
			var talks = Table(masterDir, "mysekaiCharacterTalks")
				.Where(t => groups.TryGetValue(Int(t, "mysekaiGameCharacterUnitGroupId"), out HashSet<int> members) && members.Count > 0 && members.IsSubsetOf(units))
				.Select(t => new UserMysekaiCharacterTalkWithReadHistory { mysekaiCharacterTalkId = Int(t, "id"), isRead = false })
				.ToList();
			UserMysekaiGate gate = Users.UserMysekaiGates?.FirstOrDefault(g => g.mysekaiGateId == gateId);
			return new UserMysekaiGateCharacterVisitResponse
			{
				userMysekaiGate = gate ?? new UserMysekaiGate { mysekaiGateId = gateId, mysekaiGateLevel = 1, isSettingAtHomeSite = true },
				userMysekaiGateCharacters = visitors.Select(id => new UserMysekaiGateCharacter { mysekaiGateId = gateId, mysekaiGameCharacterUnitGroupId = id, visitCount = 1 }).ToList(),
				mysekaiCharacterTalkWithReadHistories = talks
			};
		}

		/// <summary>
		/// One schedule entry covering the refresh time (UserDataManager.GetTodayCurrentPhenomenaIndex picks the entry whose
		/// period, master mysekaiRefreshTimePeriods 5–17 h and 17–29 h of its scheduleDate's day, holds refreshedAt).
		/// </summary>
		private static List<MysekaiPhenomenaSchedule> Schedule(long refreshedAt, int phenomenaId)
		{
			int hour = TimeUtility.TimestampToDateTime(refreshedAt).Hour;
			long day = 24L * 3600L * 1000L;
			if (hour >= 5 && hour < 17)
			{
				return new List<MysekaiPhenomenaSchedule> { new MysekaiPhenomenaSchedule { mysekaiRefreshTimePeriodId = 1, scheduleDate = refreshedAt, mysekaiPhenomenaId = phenomenaId } };
			}
			// Before 5 h the night period started on the day before.
			long date = hour < 5 ? refreshedAt - day : refreshedAt;
			return new List<MysekaiPhenomenaSchedule> { new MysekaiPhenomenaSchedule { mysekaiRefreshTimePeriodId = 2, scheduleDate = date, mysekaiPhenomenaId = phenomenaId } };
		}

		// ------------------------------------------------------------------ master JSON

		private static readonly Dictionary<string, List<JObject>> tables = new Dictionary<string, List<JObject>>();

		private static string tablesDir;

		/// <summary>A synced master table as JSON objects (empty when the file is missing).</summary>
		public static List<JObject> Table(string masterDir, string name)
		{
			if (tablesDir != masterDir)
			{
				tables.Clear();
				tablesDir = masterDir;
			}
			if (tables.TryGetValue(name, out List<JObject> rows)) return rows;
			rows = new List<JObject>();
			try
			{
				string path = Path.Combine(masterDir, name + ".json");
				if (File.Exists(path))
				{
					rows.AddRange(JArray.Parse(File.ReadAllText(path)).OfType<JObject>());
				}
				else
				{
					Debug.LogError("[SekaiMS] master table missing: " + path);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			tables[name] = rows;
			return rows;
		}

		private static int Int(JObject o, string key) => o.Value<int?>(key) ?? 0;

		private static int[] Ids(string masterDir, string name) => Table(masterDir, name).Select(r => Int(r, "id")).Where(id => id != 0).OrderBy(id => id).ToArray();

		private static int MaxOf(string masterDir, string name, string key, int fallback)
		{
			List<JObject> rows = Table(masterDir, name);
			return rows.Count == 0 ? fallback : rows.Max(r => Int(r, key));
		}

		/// <summary>The server sends [] for an empty list, never null; some managers only build their maps from a non-null array (from SekaiCP's CPStore).</summary>
		private static void Normalize(SuiteUser s)
		{
			foreach (System.Reflection.FieldInfo field in typeof(SuiteUser).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
			{
				if (field.FieldType.IsArray && field.GetValue(s) == null)
				{
					field.SetValue(s, Array.CreateInstance(field.FieldType.GetElementType(), 0));
				}
			}
		}
	}
}
