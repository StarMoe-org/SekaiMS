using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// The layout a MySEKAI starts with before the player saves one: the courtyard and the first floor as a real account has
	/// them after the tutorial (the natural house, the gate, workbench, converter, record player, closet, two trees and a
	/// dirt road; the starter room furniture). The game cannot run the courtyard without a house and a gate: the player
	/// enters through the gate, and the camera reads the house every frame.
	/// </summary>
	public static class MSDefaultLayout
	{
		// site id, layout type, fixture id, texture id, x, y, z, rotation
		private static readonly object[][] Fixtures =
		{
			new object[] { 1, "floor", 136, 1, -30, 0, -4, 270 },
			new object[] { 1, "floor", 900002, 1, -35, 0, 13, 270 },
			new object[] { 1, "floor", 91, 1, -24, 0, 8, 0 },
			new object[] { 1, "floor", 97, 1, -24, 0, 5, 270 },
			new object[] { 1, "floor", 102, 1, -29, 0, 4, 270 },
			new object[] { 1, "floor", 145, 1, 10, 0, 39, 0 },
			new object[] { 1, "floor", 125, 1, -11, 0, -34, 180 },
			new object[] { 1, "floor", 125, 1, -19, 0, -34, 180 },
			new object[] { 1, "road", 111, 1, -34, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -32, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -30, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -28, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -26, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -24, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 13, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 11, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 9, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 7, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 5, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 3, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, 1, 0 },
			new object[] { 1, "road", 111, 1, -22, 0, -1, 0 },
			new object[] { 2, "floor", 142, 1, -3, 0, 2, 180 },
			new object[] { 2, "floor", 143, 1, -3, 0, -1, 180 },
			new object[] { 2, "floor", 146, 1, 5, 0, 3, 0 },
			new object[] { 2, "floor", 141, 1, -7, 0, -4, 180 },
			new object[] { 2, "floor", 140, 1, -4, 0, -6, 180 },
			new object[] { 2, "floor", 317, 1, -2, 0, -6, 180 },
			new object[] { 2, "floor", 402, 1, 4, 0, -8, 180 },
			new object[] { 2, "floor", 315, 1, -4, 0, 1, 180 },
			new object[] { 2, "floor", 173, 1, -2, 2, 2, 180 },
			new object[] { 2, "floor", 319, 1, 6, 0, -7, 180 },
			new object[] { 2, "floor", 305, 1, 10, 0, -1, 270 },
			new object[] { 2, "wall_right", 139, 1, 1, 3, 0, 90 },
			new object[] { 2, "wall_front", 139, 1, 0, 3, 0, 180 },
			new object[] { 2, "wall_front", 139, 1, 5, 3, 0, 180 },
			new object[] { 2, "wall_front", 278, 1, 0, 5, 0, 180 },
		};

		// site id, surface type, fixture id, texture id
		private static readonly object[][] Surfaces =
		{
			new object[] { 2, "floor_appearance", 138, 1 },
			new object[] { 2, "wall_appearance", 137, 1 },
		};

		// The layout types each site lists, in the server's order (empty ones included).
		private static readonly Dictionary<int, string[]> LayoutTypes = new Dictionary<int, string[]>
		{
			{ 1, new[] { "floor", "rug", "road" } },
			{ 2, new[] { "floor", "rug", "wall_right", "wall_back", "wall_left", "wall_front" } },
		};

		public static UserMysekaiSiteHousingLayout[] Create()
		{
			var result = new List<UserMysekaiSiteHousingLayout>();
			foreach (KeyValuePair<int, string[]> site in LayoutTypes)
			{
				var layouts = new List<UserMysekaiSiteHousingLayoutData>();
				foreach (string type in site.Value)
				{
					layouts.Add(new UserMysekaiSiteHousingLayoutData
					{
						mysekaiLayoutType = type,
						mysekaiFixtures = Fixtures.Where(f => (int)f[0] == site.Key && (string)f[1] == type).Select(f => new UserMysekaiFixtureLayout
						{
							mysekaiFixtureId = (int)f[2],
							textureId = (int)f[3],
							position = new UserMysekaiFixturePosition { x = (int)f[4], y = (int)f[5], z = (int)f[6] },
							rotation = (int)f[7],
							mysekaiUniqueId = Guid.NewGuid().ToString("N")
						}).ToList(),
						mysekaiCustomFixturePhotos = new List<UserMysekaiCustomFixturePhotoLayout>(),
						mysekaiCanvases = new List<UserMysekaiCanvasLayout>(),
						mysekaiCustomFixtureCollections = new List<UserMysekaiCustomFixtureCollectionLayout>(),
						mysekaiCustomFixturePenlights = new List<UserMysekaiCustomFixturePenlightLayout>(),
						mysekaiCustomFixtureHonors = new List<UserMysekaiCustomFixtureHonorLayout>(),
						mysekaiCustomFixtureBondsHonors = new List<UserMysekaiCustomFixtureBondsHonorLayout>(),
						mysekaiCustomFixtureRecordJackets = new List<UserMysekaiCustomFixtureRecordJacketLayout>(),
						mysekaiGrowingPlants = new List<UserMysekaiGrowingPlantLayout>()
					});
				}
				var layout = new UserMysekaiSiteHousingLayout
				{
					mysekaiSiteId = site.Key,
					mysekaiSiteHousingLayouts = layouts,
					mysekaiFixtureSurfaceAppearances = Surfaces.Where(a => (int)a[0] == site.Key).Select(a => new MysekaiFixtureSurfaceAppearanceData
					{
						mysekaiFixtureSurfaceAppearanceType = (string)a[1],
						mysekaiFixtureId = (int)a[2],
						textureId = (int)a[3]
					}).ToList()
				};
				result.Add(layout);
			}
			// Through msgpack once, as server data arrives: the callbacks fill the enum views (LayoutType, SurfaceAppearanceType).
			return CP.BinarySerializer.Deserialize<UserMysekaiSiteHousingLayout[]>(CP.BinarySerializer.Serialize(result.ToArray()));
		}
	}
}
