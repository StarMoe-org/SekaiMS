using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Site;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Furniture by coordinates, for the remote control: what stands in the courtyard or on the floor the player is on, the
	/// catalogue, and a list of changes (place, move, remove, clear) done without the layout editor's screen. Each step is
	/// the editor's own: the fixture is made by the site's view, checked with SiteLayoutUtility (CanPutFloor, CanPutWall),
	/// entered in the site's tiles as SiteLayoutLoader does, and the whole site is saved with SiteLayoutEditor.SaveLayoutAsync,
	/// so the characters react to it as after an edit. Like EditGameState, the characters are out of the way meanwhile.
	/// Positions are the saved layout's: tiles of 0.25 m, the middle of the fixture, the site's middle being 0.
	/// </summary>
	public static class MSLayout
	{
		private const int MaxErrors = 10;

		private static readonly Dictionary<string, MysekaiLayoutType> Walls = new Dictionary<string, MysekaiLayoutType>
		{
			{ "front", MysekaiLayoutType.wall_front }, { "back", MysekaiLayoutType.wall_back },
			{ "left", MysekaiLayoutType.wall_left }, { "right", MysekaiLayoutType.wall_right }
		};

		/// <summary>Each site's layout before the last change made here, for undo (this run only).</summary>
		private static readonly Dictionary<int, byte[]> previous = new Dictionary<int, byte[]>();

		/// <summary>A change is being made (a call the remote gave up waiting for still finishes).</summary>
		public static bool Busy { get; private set; }

		private static FixtureManager Fixtures => CP.SingletonMonoBehaviour<FixtureManager>.Instance;

		private static FixtureSiteLayoutedManager Placed => CP.SingletonMonoBehaviour<FixtureSiteLayoutedManager>.Instance;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		private static AvatarDataStore Avatars => CP.SingletonMonoBehaviour<AvatarDataStore>.Instance;

		// ------------------------------------------------------------------ where

		private static SiteLayoutEditor Editor(out ISiteController site)
		{
			site = SiteManager.IsExistInstance ? SiteManager.Instance.GetCurrentSite() : null;
			SiteLayoutEditor editor = site is HomeSiteController home ? home.Editor : site is MyRoomSiteController room ? room.Editor : null;
			if (editor?.Model == null)
			{
				throw new InvalidOperationException("只有庭院和室内能布置（status 的 site 要是 home_site、first_floor、second_floor 或 third_floor）");
			}
			return editor;
		}

		private static void RequireWalking()
		{
			if (Busy) throw new InvalidOperationException("上一次布置尚未完成，请稍后再试");
			if (MSVR.On) throw new InvalidOperationException("先关掉 VR 再布置");
			if (!CP.SingletonMonoBehaviour<GameStateManager>.ExistsInstance || CP.SingletonMonoBehaviour<GameStateManager>.Instance.CurrentType != GameStateType.Normal)
			{
				throw new InvalidOperationException("只在场地上自由走动时能布置（先退出编辑、拍照、对话这些界面）");
			}
			if (MysekaiGateUtility.IsVisitingCharacterFromGate()) throw new InvalidOperationException("角色正从门里出来，稍等几秒再试");
		}

		// ------------------------------------------------------------------ reading

		private static string ShortId(MysekaiUniqueID uid) => uid.ToString().Substring(0, 8);

		private static string LayerName(MysekaiLayoutType layer) => layer.ToString();

		private static bool IsWall(MysekaiLayoutType layer) => (layer & MysekaiLayoutType.wall) != 0;

		/// <summary>The place as the saved layout has it: [x, height, z], or [along the wall, height].</summary>
		private static JArray Position(FixtureController f, MysekaiLayoutType layer)
		{
			GridPosition p = f.GetGridPosition();
			if (!IsWall(layer)) return new JArray((int)p.X, (int)p.Y, (int)p.Z);
			p = FieldUtility.ConvertPositionToWallPosition(layer, p);
			return new JArray((int)p.X, (int)p.Y);
		}

		/// <summary>The tiles a fixture takes on its wall, as SiteLayoutUtility.CanPutWall counts them.</summary>
		private static RectInt WallArea(FixtureController f, MysekaiLayoutType layer)
		{
			var on = new FixtureLayoutData(FieldUtility.ConvertPositionToWallPosition(layer, f.Center), f.GridSizeOrigin, Direction.Front, layer);
			on.ConvertToWallLayout();
			return new RectInt(on.Min.X, on.Center.Y, f.GridSizeOrigin.x, f.GridSizeOrigin.y);
		}

		private static JObject Describe(MysekaiSiteModel model, FixtureController f)
		{
			MysekaiLayoutType layer = model.GetPlacedLayoutType(f.UId);
			Vector3Int size = IsWall(layer) ? f.GridSizeOrigin : f.CurrentGridSize;
			var o = new JObject
			{
				["uid"] = ShortId(f.UId), ["id"] = f.FixtureId, ["name"] = f.Name, ["color"] = f.ColorId, ["layer"] = LayerName(layer),
				["pos"] = Position(f, layer)
			};
			if (!IsWall(layer))
			{
				o["rotation"] = MysekaiFixtureUtility.DirectionToRotation(f.FixtureDirection);
				GridPosition min = f.LayoutData.Min, max = f.LayoutData.Max;
				o["area"] = new JArray((int)min.X, (int)min.Z, (int)max.X, (int)max.Z);
				MysekaiUniqueID under = f.GetUnderFixtureUid();
				if (under != null) o["on"] = ShortId(under);
			}
			else
			{
				RectInt area = WallArea(f, layer);
				o["area"] = new JArray(area.xMin, area.yMin, area.xMax - 1, area.yMax - 1);
			}
			o["size"] = new JArray(size.x, size.z, size.y);
			return o;
		}

		/// <summary>The site the player is on: its grids, what may not be built on, the cost, and every fixture.</summary>
		public static JObject Get()
		{
			SiteLayoutEditor editor = Editor(out ISiteController site);
			MysekaiSiteModel model = editor.Model;
			var grids = new JObject();
			foreach (GridData grid in model.GetGridDataAll())
			{
				GridPosition min = grid.GridBound.Min, max = grid.GridBound.Max;
				var g = new JObject { ["x"] = new JArray((int)min.X, (int)max.X), ["height"] = grid.TileCount.y };
				if (!IsWall(grid.LayoutType)) g["z"] = new JArray((int)min.Z, (int)max.Z);
				IList<GridBound> closed = SiteLayoutUtility.GetUnavailableZone(model.SiteId, grid.LayoutType, MysekaiUtility.GetMysekaiRank());
				if (closed != null && closed.Count > 0)
				{
					g["closed"] = new JArray(closed.Select(b => (object)(IsWall(grid.LayoutType)
						? new JArray((int)b.Min.X, (int)b.Min.Y, (int)b.Max.X, (int)b.Max.Y)
						: new JArray((int)b.Min.X, (int)b.Min.Z, (int)b.Max.X, (int)b.Max.Z))).ToArray());
				}
				grids[LayerName(grid.LayoutType)] = g;
			}
			Vector3 origin = model.SitePosition;
			var o = new JObject
			{
				["site"] = model.SiteType.ToString(),
				["grids"] = grids,
				["origin"] = Round(origin),
				["tile"] = MysekaiConstants.TILE_SIZE.x,
				["cost"] = new JObject { ["used"] = model.GetTotalLayoutedCost(), ["limit"] = SiteEditModeUtility.GetFixturePutLimitPutCost() },
				["can_undo"] = previous.ContainsKey(model.SiteId),
				["fixtures"] = new JArray(editor.View.Fixtures.Where(f => f.UId != null && model.GetPlacedLayoutType(f.UId) != MysekaiLayoutType.none)
					.Select(f => (object)Describe(model, f)).ToArray())
			};
			if (model.IsIndoor)
			{
				o["floor_appearance"] = Surface(model.SurfaceAppearanceFloorData);
				o["wall_appearance"] = Surface(model.SurfaceAppearanceWallData);
			}
			PlayerAvatarPresenter player = MSVR.Player();
			if (player != null)
			{
				GridPosition p = (player.Position - origin).ToGridPosition();
				o["player"] = new JArray((int)p.X, (int)p.Z);
			}
			return o;
		}

		private static JToken Surface(MysekaiFixtureSurfaceAppearanceData s) =>
			s == null ? (JToken)JValue.CreateNull() : new JObject { ["id"] = s.mysekaiFixtureId, ["name"] = Find(s.mysekaiFixtureId)?.name, ["color"] = s.textureId };

		internal static JArray Round(Vector3 v) => new JArray(Math.Round(v.x, 3), Math.Round(v.y, 3), Math.Round(v.z, 3));

		/// <summary>Where a fixture stands in the world: the middle of its model's height (for the camera to look at).</summary>
		public static Vector3 WorldPosition(string uid)
		{
			SiteLayoutEditor editor = Editor(out _);
			FixtureController f = ByUid(editor, new JObject { ["uid"] = uid });
			return f.ViewObject.transform.position + Vector3.up * (f.CurrentGridSize.y * MysekaiConstants.TILE_SIZE.y * 0.5f);
		}

		// ------------------------------------------------------------------ the catalogue

		private static Dictionary<int, string> genres;

		private static MasterMysekaiFixture Find(int id) => Master.GetMasterFixtures()?.FirstOrDefault(f => f.id == id);

		private static string Genre(int id)
		{
			genres ??= new Dictionary<int, string>();
			if (genres.TryGetValue(id, out string name)) return name;
			try
			{
				name = Master.GetMysekaiFixtureMainGenre(id)?.name ?? string.Empty;
			}
			catch (KeyNotFoundException)
			{
				name = string.Empty;
			}
			return genres[id] = name;
		}

		/// <summary>Where a fixture goes: fence and road apart (they join up), else the master's layout type.</summary>
		private static string Kind(MasterMysekaiFixture f) =>
			f.FixtureHandleType == MysekaiFixtureHandleType.fence ? "fence" : f.SettableLayoutType.ToString();

		/// <summary>Fixtures by name or reading, kind, genre and site, in the game's order.</summary>
		public static JObject Search(string text, string kind, string genre, string site, int offset, int limit)
		{
			IEnumerable<MasterMysekaiFixture> all = Master.GetMasterFixtures() ?? throw new InvalidOperationException("家具数据尚未读入：请先调用 enter 进入 MYSEKAI");
			MysekaiSettableSiteType? wanted = null;
			if (!string.IsNullOrEmpty(site))
			{
				wanted = site == "home" ? MysekaiSettableSiteType.home : site == "room" ? MysekaiSettableSiteType.room : throw new ArgumentException("site 只能是 home、room");
			}
			List<MasterMysekaiFixture> found = all.Where(f => (string.IsNullOrEmpty(text) || MysekaiFixtureUtility.ContainsWord(f, text))
					&& (string.IsNullOrEmpty(kind) || Kind(f) == kind)
					&& (string.IsNullOrEmpty(genre) || Genre(f.mysekaiFixtureMainGenreId) == genre)
					&& (wanted == null || f.SettableSiteType == MysekaiSettableSiteType.any || f.SettableSiteType == wanted))
				.OrderBy(f => f.seq).ThenBy(f => f.id).ToList();
			var o = new JObject { ["total"] = found.Count, ["offset"] = offset };
			if (string.IsNullOrEmpty(genre))
			{
				o["genres"] = new JArray(found.Select(f => Genre(f.mysekaiFixtureMainGenreId)).Where(n => n.Length > 0).Distinct().Cast<object>().ToArray());
			}
			o["fixtures"] = new JArray(found.Skip(offset).Take(limit).Select(f => (object)Describe(f)).ToArray());
			return o;
		}

		private static JObject Describe(MasterMysekaiFixture f)
		{
			var colors = new JObject { ["1"] = f.colorCode };
			foreach (MasterMysekaiFixtureAnotherColor c in f.mysekaiFixtureAnotherColors ?? new List<MasterMysekaiFixtureAnotherColor>())
			{
				colors[c.textureId.ToString()] = c.colorCode;
			}
			return new JObject
			{
				["id"] = f.id, ["name"] = f.name, ["genre"] = Genre(f.mysekaiFixtureMainGenreId), ["kind"] = Kind(f),
				["site"] = f.SettableSiteType.ToString(), ["size"] = new JArray(f.GridSize.x, f.GridSize.z, f.GridSize.y),
				["stack"] = f.FixturePutType.ToString().Replace("put_", string.Empty), ["cost"] = new JArray(f.FirstPutCost, f.SecondPutCost), ["colors"] = colors
			};
		}

		// ------------------------------------------------------------------ changing

		/// <summary>
		/// Does the changes in order and saves the site. One that cannot be done (off the grid, on top of something, over the
		/// cost limit) undoes all of them, unless <paramref name="partial"/>: then the others are kept and it is reported.
		/// </summary>
		/// <param name="interval">Seconds between two changes, each shown with the editor's put effect; 0 = at once.</param>
		public static async UniTask<JObject> Edit(JArray ops, float interval, bool partial)
		{
			SiteLayoutEditor editor = Editor(out ISiteController site);
			RequireWalking();
			var done = new JArray();
			var errors = new JArray();
			bool saved = false;
			int siteId = editor.Model.SiteId;
			byte[] before = Snapshot(siteId);
			Busy = true;
			ScreenManager.Instance.DisableTapScreen((UnityEngine.Object)site);
			try
			{
				await HideCharacters();
				for (int i = 0; i < ops.Count; i++)
				{
					try
					{
						JObject result = await Run(editor, ops[i] as JObject ?? throw new ArgumentException("每一项都要是对象"), interval > 0f);
						result["index"] = i;
						done.Add(result);
					}
					catch (Exception ex) when (!(ex is HouseException) && (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException || ex is InvalidCastException || ex is OverflowException))
					{
						errors.Add(new JObject { ["index"] = i, ["error"] = ex.Message });
						if (!partial && errors.Count >= MaxErrors) break;
					}
					if (interval > 0f) await UniTask.Delay(TimeSpan.FromSeconds(interval), true);
				}
				if (errors.Count > 0 && !partial)
				{
					throw new ArgumentException("没有保存，布局没有改动。" + string.Join("；", errors.Select(e => $"第 {(int)e["index"]} 项：{(string)e["error"]}")));
				}
				SiteLayoutUtility.UpdateConnectFence(siteId);
				SiteLayoutUtility.UpdateConnectRoad(siteId);
				saved = done.Count > 0 && await editor.SaveLayoutAsync(new RequestSaveLayoutEventData(false));
				if (done.Count > 0 && !saved) throw new InvalidOperationException("保存失败，布局没有改动");
				if (saved && before != null) previous[siteId] = before;
			}
			finally
			{
				try
				{
					if (!saved) await Reload(site);
					else
					{
						DisposeRemoved();
						RefreshButtons();
					}
				}
				finally
				{
					ShowCharacters();
					ScreenManager.Instance.EnableTapScreen((UnityEngine.Object)site);
					Busy = false;
				}
			}
			var o = new JObject { ["saved"] = saved, ["done"] = done, ["cost"] = new JObject { ["used"] = editor.Model.GetTotalLayoutedCost(), ["limit"] = SiteEditModeUtility.GetFixturePutLimitPutCost() } };
			if (errors.Count > 0) o["errors"] = errors;
			return o;
		}

		/// <summary>Back to the layout before the last change made here; once more brings the change back.</summary>
		public static async UniTask<JObject> Undo()
		{
			SiteLayoutEditor editor = Editor(out ISiteController site);
			RequireWalking();
			int siteId = editor.Model.SiteId;
			if (!previous.TryGetValue(siteId, out byte[] kept)) throw new InvalidOperationException("这个场地这次运行里还没有用 layout 改过，没有可撤销的");
			UserMysekaiSiteHousingLayout old = CP.BinarySerializer.Deserialize<UserMysekaiSiteHousingLayout[]>(kept)[0];
			byte[] now = Snapshot(siteId);
			Busy = true;
			ScreenManager.Instance.DisableTapScreen((UnityEngine.Object)site);
			try
			{
				await HideCharacters();
				Users.UpdateUserMysekaiSiteHousingLayouts(MSStore.SaveLayout(new UserMysekaiHousingEditLayoutRequest
				{
					mysekaiSiteId = siteId,
					mysekaiPhenomenaId = old.mysekaiPhenomenaId,
					userMysekaiSiteHousingLayout = new UserMysekaiSiteHousingLayoutEdit
					{
						mysekaiSiteHousingLayouts = old.mysekaiSiteHousingLayouts,
						mysekaiFixtureSurfaceAppearances = old.mysekaiFixtureSurfaceAppearances
					}
				}));
				await Reload(site);
				previous[siteId] = now;
			}
			finally
			{
				ShowCharacters();
				ScreenManager.Instance.EnableTapScreen((UnityEngine.Object)site);
				Busy = false;
			}
			return new JObject { ["undone"] = true, ["fixtures"] = editor.View.Fixtures.Count };
		}

		private static byte[] Snapshot(int siteId)
		{
			UserMysekaiSiteHousingLayout layout = Users.GetUserMysekaiSiteHousingLayouts(siteId);
			return layout == null ? null : CP.BinarySerializer.Serialize(new[] { layout });
		}

		private static async UniTask<JObject> Run(SiteLayoutEditor editor, JObject o, bool show)
		{
			string op = (string)o["op"] ?? "place";
			switch (op)
			{
			case "place": return await Place(editor, o, show);
			case "move": return Move(editor, o, show);
			case "remove":
			{
				FixtureController f = ByUid(editor, o);
				JObject was = Describe(editor.Model, f);
				RequireRemovable(editor.Model, f);
				Remove(editor, f);
				return new JObject { ["removed"] = was["uid"], ["name"] = was["name"] };
			}
			case "clear": return Clear(editor, (string)o["layer"]);
			default: throw new ArgumentException($"不认识的 op：{op}（place、move、remove、clear）");
			}
		}

		// ------------------------------------------------------------------ place

		private static async UniTask<JObject> Place(SiteLayoutEditor editor, JObject o, bool show)
		{
			MysekaiSiteModel model = editor.Model;
			int id = Number(o, "id") ?? throw new ArgumentException("place 要给家具编号 id（fixtures 工具里查）");
			int color = Number(o, "color") ?? 1;
			MasterMysekaiFixture master = Find(id) ?? throw new ArgumentException($"没有家具 {id}");
			string name = $"{master.name}（{id}）";
			if (!MysekaiFixtureUtility.IsCurrentFixtureMysekaiSettableSiteType(master, model.SiteType))
			{
				throw new ArgumentException($"{name}只能放在{(master.SettableSiteType == MysekaiSettableSiteType.home ? "庭院" : "室内")}");
			}
			if (Users.GetUserMysekaiFixture(id, color) == null) throw new ArgumentException($"{name}没有颜色 {color}");
			switch (master.SettableLayoutType)
			{
			case MysekaiSettableLayoutType.floor_appearance:
			case MysekaiSettableLayoutType.wall_appearance:
				return Cover(editor, master, color);
			}
			if (MysekaiFixtureUtility.IsGateFixture(master)) throw new ArgumentException("门在游戏的门菜单里换；这里可以用 move 移动它");
			if (master.FixtureType == MysekaiFixtureType.canvas || master.FixtureType == MysekaiFixtureType.custom)
			{
				throw new ArgumentException($"{name}要先选好卡面、照片这些内容，请在游戏的布置界面里摆；摆好后可以用 move、remove");
			}
			if (MysekaiFixtureUtility.IsHomeFixture(master)) return await Rebuild(editor, master, color, show);
			if (SiteEditModeUtility.GetFixturePlaceableCount(id, color) < 1) throw new InvalidOperationException($"{name}已经全部摆出去了");
			if (!SiteEditModeUtility.CanPutFixtureInCurrentSite(id, color))
			{
				throw new InvalidOperationException($"布置成本到上限了（{model.GetTotalLayoutedCost()}/{SiteEditModeUtility.GetFixturePutLimitPutCost()}），放不下{name}");
			}
			MysekaiLayoutType layer = MysekaiFixtureUtility.GetPutLayoutType(id);
			if (layer == MysekaiLayoutType.wall) layer = Wall(o) ?? throw new ArgumentException($"{name}挂在墙上，要给 wall（front、back、left、right）");
			if (o["pos"] == null) throw new ArgumentException("place 要给位置 pos");
			Direction facing = Rotation(o) ?? Direction.Front;
			FixtureController f = await editor.View.CreateFixture(id, color, layer)
				?? throw new InvalidOperationException($"{name}的模型没有读出来（离线且没下载过？）");
			Fixtures.AddFixture(f);
			Placed.AddSiteLayoutedData(f);
			string why;
			try
			{
				why = Arrange(editor, f, layer, Target(model, layer, o["pos"], f), facing);
			}
			catch
			{
				Drop(editor, f);
				throw;
			}
			if (why != null)
			{
				Drop(editor, f);
				throw new ArgumentException($"{name}放不下：{why}");
			}
			f.SetVisible(true);
			f.AddObjectCollisionTarget();
			if (show) Show(editor, f);
			return Describe(model, f);
		}

		/// <summary>The editor's put effect and sound.</summary>
		private static void Show(SiteLayoutEditor editor, FixtureController f)
		{
			editor.View.ShowPutEffect(f);
			SoundManager.Instance.PlaySEOneShot("se_housing_finish");
		}

		/// <summary>Floor or wall covering of a room (FloorEditState.ChangeFloorAppearance and the wall's).</summary>
		private static JObject Cover(SiteLayoutEditor editor, MasterMysekaiFixture master, int color)
		{
			if (!editor.Model.IsIndoor) throw new ArgumentException($"{master.name}是室内的地板或墙纸，庭院里用不了");
			if (master.SettableLayoutType == MysekaiSettableLayoutType.floor_appearance)
			{
				editor.Model.SetSurfaceAppearanceFloorId(master.id, color);
				editor.View.Room.ChangeFloorAppearance(master.id, color);
			}
			else
			{
				editor.Model.SetSurfaceAppearanceWallId(master.id, color);
				editor.View.Room.ChangeWallAppearance(master.id, color);
			}
			return new JObject { ["id"] = master.id, ["name"] = master.name, ["color"] = color, ["layer"] = master.SettableLayoutType.ToString() };
		}

		/// <summary>Another house where the house stands (FloorEditState.SwitchHouse); there is always exactly one.</summary>
		private static async UniTask<JObject> Rebuild(SiteLayoutEditor editor, MasterMysekaiFixture master, int color, bool show)
		{
			MysekaiSiteModel model = editor.Model;
			FixtureController house = Fixtures.GetHomeFixture() ?? throw new InvalidOperationException("庭院里没有房子");
			if (!SiteEditModeUtility.CanReplaceFixture(master.firstPutCost, Find(house.FixtureId)?.firstPutCost ?? 0)) throw new InvalidOperationException("布置成本到上限了，换不了房子");
			Detach(model, house);
			FixtureController f = await editor.View.UpdateFixture(house, master.id, color, MysekaiLayoutType.floor, default, false);
			string why = Arrange(editor, f, MysekaiLayoutType.floor, f.GetGridPosition(), f.FixtureDirection);
			// The old house is gone by now: only loading the saved layout brings it back.
			if (why != null) throw new HouseException($"{master.name}在原来的位置放不下：{why}（先用 move 把房子移到空一点的地方）");
			if (show) Show(editor, f);
			return Describe(model, f);
		}

		/// <summary>A house that did not fit: the site has none now, so the batch cannot go on, partial or not.</summary>
		private sealed class HouseException : InvalidOperationException
		{
			public HouseException(string message)
				: base(message)
			{
			}
		}

		// ------------------------------------------------------------------ move, remove, clear

		private static JObject Move(SiteLayoutEditor editor, JObject o, bool show)
		{
			MysekaiSiteModel model = editor.Model;
			FixtureController f = ByUid(editor, o);
			MysekaiLayoutType from = model.GetPlacedLayoutType(f.UId), to = IsWall(from) ? Wall(o) ?? from : from;
			Direction facing = f.FixtureDirection, turned = Rotation(o) ?? facing;
			if (turned != facing && !f.CanRotation()) throw new ArgumentException($"{f.Name}不能旋转");
			GridPosition at = f.GetGridPosition();
			// What stands on it goes along, lowest first.
			List<FixtureController> stacked = SiteLayoutUtility.GetStackedFixtures(f)?.OrderBy(s => (int)s.GetGridPosition().Y).ToList() ?? new List<FixtureController>();
			if (stacked.Count > 0 && turned != facing) throw new ArgumentException($"{f.Name}上面放着东西，不能旋转；先把上面的移开");
			RequireRemovable(model, f, true);
			List<(FixtureController f, GridPosition at)> before = stacked.Select(s => (s, s.GetGridPosition())).ToList();
			foreach ((FixtureController s, _) in before) Detach(model, s);
			Detach(model, f);
			string why;
			try
			{
				GridPosition target = o["pos"] != null ? Target(model, to, o["pos"], f) : at;
				why = Arrange(editor, f, to, target, turned);
				foreach ((FixtureController s, GridPosition was) in before)
				{
					if (why != null) break;
					why = Arrange(editor, s, from, was + (target - at), s.FixtureDirection);
				}
			}
			catch (ArgumentException ex)
			{
				why = ex.Message;
			}
			if (why != null)
			{
				foreach ((FixtureController s, _) in before) Detach(model, s);
				Detach(model, f);
				Arrange(editor, f, from, at, facing);
				foreach ((FixtureController s, GridPosition was) in before) Arrange(editor, s, from, was, s.FixtureDirection);
				throw new ArgumentException($"{f.Name}（{ShortId(f.UId)}）移不过去：{why}");
			}
			if (show) Show(editor, f);
			return Describe(model, f);
		}

		/// <summary>A fixture whose load also rests on another one stays, as in the editor; the house and the gate can only be moved.</summary>
		private static void RequireRemovable(MysekaiSiteModel model, FixtureController f, bool moving = false)
		{
			if (!moving && !f.CanCleanUp()) throw new ArgumentException($"{f.Name}不能拿走，只能移动");
			if (SiteLayoutUtility.HasStackedFixtureCrossingMultipleBaseFixtures(f, model.GetPlacedLayoutType(f.UId), model))
			{
				throw new ArgumentException($"{f.Name}上面的东西还压着别的家具，先把上面的移开");
			}
		}

		/// <summary>With what stands on it (FloorEditState.RemoveFixture).</summary>
		private static void Remove(SiteLayoutEditor editor, FixtureController f)
		{
			foreach (MysekaiUniqueID uid in f.GetStackFixtureUidList()?.ToArray() ?? new MysekaiUniqueID[0])
			{
				FixtureController above = Fixtures.GetFixture(uid);
				if (above != null) Remove(editor, above);
			}
			Detach(editor.Model, f);
			f.ClearStackFixtureUidList();
			Drop(editor, f);
		}

		private static void Drop(SiteLayoutEditor editor, FixtureController f)
		{
			Placed.RemoveSiteLayoutedData(f);
			editor.View.RemoveFixture(f.UId);
		}

		private static JObject Clear(SiteLayoutEditor editor, string layer)
		{
			MysekaiLayoutType wanted = MysekaiLayoutType.all;
			if (!string.IsNullOrEmpty(layer) && !Enum.TryParse(layer, out wanted)) throw new ArgumentException("layer 只能是 floor、rug、road、wall 或 wall_front 这样的一面墙");
			int n = 0;
			foreach (FixtureController f in editor.View.Fixtures.ToArray())
			{
				MysekaiLayoutType at = f.UId == null ? MysekaiLayoutType.none : editor.Model.GetPlacedLayoutType(f.UId);
				if (at == MysekaiLayoutType.none || (at & wanted) == 0 || !f.CanCleanUp()) continue;
				Detach(editor.Model, f);
				f.ClearStackFixtureUidList();
				Drop(editor, f);
				n++;
			}
			return new JObject { ["cleared"] = n };
		}

		// ------------------------------------------------------------------ tiles

		/// <summary>
		/// Stands the fixture there and enters it in the tiles (SiteLayoutLoader's steps), if the game's rules allow it.
		/// Returns why not, the tiles then being as they were.
		/// </summary>
		private static string Arrange(SiteLayoutEditor editor, FixtureController f, MysekaiLayoutType layer, GridPosition at, Direction facing)
		{
			MysekaiSiteModel model = editor.Model;
			f.LayoutData.SetLayoutType(layer);
			f.SetupLayout(model.SiteType, layer, at, IsWall(layer) ? SiteLayoutUtility.GetDirectionFromLayerType(layer) : facing);
			bool joint = MysekaiFixtureUtility.IsJoint(f.FixtureId);
			bool fits = IsWall(layer) ? SiteLayoutUtility.CanPutWall(layer, f, editor)
				: joint ? CanJoin(model, f, layer)
				: SiteLayoutUtility.CanPutFloor(layer, f, editor);
			if (!fits) return Why(model, f, layer);
			if (joint)
			{
				model.AddJointData(layer, f.FixtureId, f.UId, f.LayoutData);
				return null;
			}
			model.AddTileData(layer, f.FixtureId, f.UId, f.LayoutData, f.GetAddUsingGridBoundList());
			if (!IsWall(layer) && f.LayoutData.Min.Y > 0)
			{
				FixtureController under = MysekaiFixtureUtility.GetUnderFixture(model.SiteType, layer, f);
				if (under != null && MysekaiFixtureUtility.IsPutBase(under.FixtureId))
				{
					under.AddStackFixtureUid(f.UId);
					f.SetUnderFixtureUid(under.UId);
				}
			}
			return null;
		}

		/// <summary>Takes the fixture out of the tiles and off what it stands on; what stands on it stays noted.</summary>
		private static void Detach(MysekaiSiteModel model, FixtureController f)
		{
			MysekaiLayoutType layer = model.GetPlacedLayoutType(f.UId);
			if (layer != MysekaiLayoutType.none)
			{
				if (MysekaiFixtureUtility.IsJoint(f.FixtureId)) model.RemoveJointData(layer, f.LayoutData.Min, f.LayoutData.GridSize, f.UId);
				else model.RemoveTileData(layer, f.UId);
			}
			MysekaiUniqueID under = f.GetUnderFixtureUid();
			if (under == null) return;
			Fixtures.GetFixture(under)?.RemoveStackFixtureUid(f.UId);
			f.ClearUnderFixtureUid();
		}

		/// <summary>
		/// Fences and roads (RoadEditState.CanPutRoad, FenceEditState's twin): on the grid, over nothing but their own kind,
		/// which they may share edge tiles with, not two on one spot.
		/// </summary>
		private static bool CanJoin(MysekaiSiteModel model, FixtureController f, MysekaiLayoutType layer)
		{
			GridPosition min = f.LayoutData.Min, max = f.LayoutData.Max;
			if (model.GetTileData(layer, min).IsExists) return false;
			IList<GridBound> closed = SiteLayoutUtility.GetUnavailableZone(model.SiteId, layer, MysekaiUtility.GetMysekaiRank());
			for (int x = min.X; x <= max.X; x++)
			{
				for (int z = min.Z; z <= max.Z; z++)
				{
					TileData tile = model.GetTileData(layer, new GridPosition(x, 0, z));
					if (tile.IsNull) return false;
					if (closed != null && closed.Any(b => b.IntersectsXZ(new Vector2Int(x, z)))) return false;
					if (tile.IsExists && tile.FixtureId != f.FixtureId) return false;
					if (tile.IsJointExists && tile.JointFixtureUIDs.Any(uid => Fixtures.GetFixture(uid) is FixtureController other && other.FixtureId != f.FixtureId)) return false;
				}
			}
			return true;
		}

		/// <summary>The first thing in the way, for the message.</summary>
		private static string Why(MysekaiSiteModel model, FixtureController f, MysekaiLayoutType layer)
		{
			if (IsWall(layer))
			{
				RectInt on = WallArea(f, layer);
				string where = $"占 {on.xMin}…{on.xMax - 1}、高度 {on.yMin}…{on.yMax - 1}";
				foreach (Vector2Int at in on.allPositionsWithin)
				{
					TileData tile = model.GetTileData(layer, new GridPosition(at.x, at.y, 0));
					if (tile.IsNull) return $"超出墙的范围（{where}）";
					if (tile.IsExists && tile.UId != f.UId && Fixtures.GetFixture(tile.UId) is FixtureController there) return $"和{there.Name}（{ShortId(there.UId)}）重叠（{where}）";
				}
				return $"这里不能挂东西（门旁边等）（{where}）";
			}
			GridPosition min = f.LayoutData.Min, max = f.LayoutData.Max;
			string area = $"占 x {min.X}…{max.X}、z {min.Z}…{max.Z}";
			for (int x = min.X; x <= max.X; x++)
			{
				for (int z = min.Z; z <= max.Z; z++)
				{
					TileData tile = model.GetTileData(layer, new GridPosition(x, (int)min.Y, z));
					if (tile.IsNull) return $"超出范围（{area}）";
					FixtureController other = tile.IsExists && tile.UId != f.UId ? Fixtures.GetFixture(tile.UId) : null;
					if (other == null && tile.IsJointExists) other = tile.JointFixtureUIDs.Select(uid => Fixtures.GetFixture(uid)).FirstOrDefault(j => j != null && j.UId != f.UId);
					if (other != null) return $"和{other.Name}（{ShortId(other.UId)}）重叠（{area}）";
				}
			}
			return min.Y > 0 ? $"下面的家具上不能放，或者没有完全落在它上面（{area}）" : $"这里是不能布置的区域，或者和别的家具的使用空间冲突（{area}）";
		}

		// ------------------------------------------------------------------ arguments

		private static int? Number(JObject o, string key)
		{
			JToken t = o[key];
			if (t == null || t.Type == JTokenType.Null) return null;
			if (t.Type != JTokenType.Integer) throw new ArgumentException(key + " 要是整数");
			return (int)t;
		}

		private static MysekaiLayoutType? Wall(JObject o)
		{
			string wall = (string)o["wall"];
			if (string.IsNullOrEmpty(wall)) return null;
			return Walls.TryGetValue(wall, out MysekaiLayoutType layer) ? layer : throw new ArgumentException("wall 只能是 front、back、left、right");
		}

		private static Direction? Rotation(JObject o)
		{
			int? degrees = Number(o, "rotation");
			if (degrees == null) return null;
			if (degrees < 0 || degrees > 270 || degrees % 90 != 0) throw new ArgumentException("rotation 只能是 0、90、180、270");
			return (Direction)(degrees.Value / 90);
		}

		/// <summary>pos: [x, z] (on top of what is there, for things that may stand on others), [x, height, z]; on a wall [along, height].</summary>
		private static GridPosition Target(MysekaiSiteModel model, MysekaiLayoutType layer, JToken pos, FixtureController f)
		{
			bool wall = IsWall(layer);
			if (!(pos is JArray p) || p.Any(v => v.Type != JTokenType.Integer) || (wall ? p.Count != 2 : p.Count != 2 && p.Count != 3))
			{
				throw new ArgumentException(wall ? "墙上的 pos 是 [沿墙的位置, 高度]，整数" : "pos 是 [x, z] 或 [x, 高度, z]，整数");
			}
			GridData grid = model.GetGridData(layer) ?? throw new ArgumentException($"这个场地没有 {LayerName(layer)}");
			int x = (int)p[0], y = wall ? (int)p[1] : p.Count == 3 ? (int)p[1] : 0, z = wall ? 0 : (int)p[p.Count - 1];
			GridPosition min = grid.GridBound.Min, max = grid.GridBound.Max;
			if (x < min.X || x > max.X || y < 0 || y >= grid.TileCount.y || (!wall && (z < min.Z || z > max.Z)))
			{
				throw new ArgumentException($"位置超出范围（x {min.X}…{max.X}{(wall ? string.Empty : $"、z {min.Z}…{max.Z}")}、高度 0…{grid.TileCount.y - 1}）");
			}
			if (wall) return FieldUtility.ConvertWallPositionToPosition(layer, new GridPosition(x, y, 0), model.SiteId);
			if (p.Count == 2 && MysekaiFixtureUtility.IsPutTarget(f.FixtureId))
			{
				while (y < grid.TileCount.y - 1 && SiteLayoutUtility.IsExistsObj(grid.GetTileData(new GridPosition(x, y, z)), f)) y++;
			}
			return new GridPosition(x, y, z);
		}

		private static FixtureController ByUid(SiteLayoutEditor editor, JObject o)
		{
			string uid = (string)o["uid"];
			if (string.IsNullOrEmpty(uid) || uid.Length < 6) throw new ArgumentException("要给 uid（layout 的 get 里列出的）");
			FixtureController[] found = editor.View.Fixtures.Where(f => f.UId != null && f.UId.ToString().StartsWith(uid, StringComparison.OrdinalIgnoreCase)
				&& editor.Model.GetPlacedLayoutType(f.UId) != MysekaiLayoutType.none).Take(2).ToArray();
			if (found.Length == 1) return found[0];
			throw new ArgumentException(found.Length == 0 ? $"这里没有 uid 为 {uid} 的家具" : $"uid {uid} 对上了不止一件，请多给几位");
		}

		// ------------------------------------------------------------------ the site around it

		/// <summary>As EditGameState.OnEnter: whoever sits or lies on something gets up, nobody stands in the way.</summary>
		private static async UniTask HideCharacters()
		{
			Avatars.Player.ChangeState(PlayerActionState.Edit);
			Avatars.Player.Hide();
			foreach (NPCAvatarPresenter npc in Avatars.NPCList.ToArray())
			{
				CancelAction(npc).Forget();
				npc.HideAndCancelObjective();
				npc.PauseForEdit();
			}
			CP.SingletonMonoBehaviour<EventDispatcher>.Instance.Publish(MysekaiEventType.HideTweets, new HideTweetsEvent());
			await UniTask.Yield();
		}

		private static async UniTask CancelAction(NPCAvatarPresenter npc)
		{
			try
			{
				await npc.ForceCancelFixtureAction();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SekaiMS] " + npc.CharacterUnitId + " did not stop using its furniture: " + ex.Message);
			}
		}

		private static void ShowCharacters()
		{
			Avatars.Player.Show();
			Avatars.Player.ChangeState(PlayerActionState.Idle);
			foreach (NPCAvatarPresenter npc in Avatars.NPCList.ToArray())
			{
				npc.Show();
				npc.ResumeFromEdit();
			}
			CP.SingletonMonoBehaviour<EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTweets, new ShowTweetsEvent());
		}

		/// <summary>Removed fixtures are kept by the manager until the editor closes (it may take them back); here they are done with.</summary>
		private static void DisposeRemoved()
		{
			foreach (FixtureController f in Fixtures.GetCachedFixtureList().ToArray()) f.Dispose();
			Fixtures.ClearCachedFixtureData();
		}

		/// <summary>
		/// Builds the site again from the saved layout, as after another player's edit (ISiteController.UpdateSite): fixtures,
		/// coverings, the navigation mesh, what the player can touch, and the action buttons of what is gone.
		/// </summary>
		private static async UniTask Reload(ISiteController site)
		{
			await site.UpdateSite();
			Placed.SyncByUserData();
			site.SiteModel.UpdateWalkableGridPositionList();
			Avatars.NPCList.ForEach(npc => npc.ClearUnmovableFixtureList());
		}

		/// <summary>Action buttons of fixtures that are gone (the editor gets rid of them by leaving the courtyard's screen).</summary>
		private static void RefreshButtons()
		{
			ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHome>(MenuScreenType.MysekaiHome)?.RemoveUnusedShowActionButtonStack();
			ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMyRoom>(MenuScreenType.MysekaiMyRoom)?.RemoveUnusedShowActionButtonStack();
			CP.SingletonMonoBehaviour<ObjectCollisionManager>.Instance.ForceUpdate();
		}
	}
}
