using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// The harvest objects of the four field sites. The game server lays out each field (where trees, rocks, flowers and
	/// piles stand, and what each drops at which hp) in UserMysekaiHarvestMaps; no master table holds that, and SekaiMS has
	/// no server. So when a field loads without a map, one is laid out here: the kinds in <see cref="Plans"/>, each on open
	/// walkable ground of the field (its NavMesh, clear of edges and of each other), dropping the materials the master gives
	/// that field (mysekaiMaterials.mysekaiSiteIds, weather-only ones left out). The layout stays for the run; the map is
	/// never marked harvested, so objects stand again on the next visit (SekaiMS has no daily limit).
	/// </summary>
	public static class MSHarvest
	{
		private sealed class Kind
		{
			public int Id;
			public int Count;
		}

		/// <summary>Objects on each field (master mysekaiSiteHarvestFixtures ids): trees the field's wood comes from, rocks, its flowers and piles.</summary>
		private static readonly Dictionary<int, Kind[]> Plans = new Dictionary<int, Kind[]>
		{
			// さいしょの原っぱ: field trees, rocks, white flowers, leaf and junk piles.
			[5] = Plan(1001, 9, 1004, 1, 2001, 2, 2002, 2, 2003, 2, 2004, 1, 2005, 1, 2006, 1, 4001, 5, 4002, 1, 5001, 3, 5101, 1, 5004, 2),
			// 願いの砂浜: palms, rocks, sand and junk piles, barrels washed up.
			[6] = Plan(1003, 8, 1004, 1, 2001, 2, 2003, 2, 2004, 2, 2005, 1, 2006, 1, 5003, 4, 5103, 1, 5004, 2, 6001, 3),
			// 彩りの花畑: conifers, rocks, every flower, flower piles.
			[7] = Plan(1002, 7, 1004, 1, 2001, 2, 2002, 1, 2004, 2, 2006, 1, 4003, 1, 4004, 1, 4005, 1, 4006, 1, 4007, 1, 4008, 1, 4009, 1,
				4010, 1, 4011, 1, 4012, 1, 4013, 1, 4014, 1, 4015, 1, 4016, 1, 4017, 1, 5002, 3, 5102, 1),
			// 忘れ去られた場所: no trees grow there (no wood material lists it); rocks, junk piles, barrels.
			[8] = Plan(2001, 3, 2002, 2, 2003, 2, 2004, 2, 2005, 2, 2006, 1, 5004, 6, 5104, 1, 6001, 2),
		};

		private static Kind[] Plan(params int[] idCount)
		{
			var kinds = new Kind[idCount.Length / 2];
			for (int i = 0; i < kinds.Length; i++) kinds[i] = new Kind { Id = idCount[2 * i], Count = idCount[2 * i + 1] };
			return kinds;
		}

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>
		/// Called by HarvestSiteController.Initialize once the field's ground is placed, before it reads the map. Waits for the
		/// field's NavMesh (NavMeshField builds it asynchronously), then adds the field's map to UserDataManager.
		/// </summary>
		public static async UniTask EnsureMapAsync(int siteId, Transform site, CancellationToken ct)
		{
			UserMysekaiHarvestMap[] maps = Users.UserMysekaiHarvestMaps ?? new UserMysekaiHarvestMap[0];
			if (!Plans.TryGetValue(siteId, out Kind[] plan) || maps.Any(m => m.mysekaiSiteId == siteId)) return;
			Vector3 origin = site.position;
			Vector2 half = HalfSize(siteId);
			float until = Time.realtimeSinceStartup + 10f;
			while (!NavMesh.SamplePosition(origin, out _, Mathf.Max(half.x, half.y), NavMesh.AllAreas))
			{
				if (Time.realtimeSinceStartup > until)
				{
					Debug.LogWarning("[SekaiMS] field " + siteId + " has no NavMesh: no harvest objects");
					return;
				}
				await UniTask.Yield(ct);
			}
			UserMysekaiHarvestMap map = Lay(siteId, plan, origin, half, new System.Random(siteId * 7919 + Environment.TickCount));
			// Through the game's formatter, as a server map arrives: that sets the status enums (OnAfterDeserialize).
			map = CP.BinarySerializer.Deserialize<UserMysekaiHarvestMap>(CP.BinarySerializer.Serialize(map));
			Users.UpdateUserMysekaiHarvestMap(maps.Append(map).ToArray());
			Debug.Log($"[SekaiMS] field {siteId}: {map.userMysekaiSiteHarvestFixtures.Count} harvest objects, {map.userMysekaiSiteHarvestResourceDrops.Count} drops");
		}

		/// <summary>Half the field's floor (master mysekaiSiteLayouts, as NavMeshField sizes its NavMesh).</summary>
		private static Vector2 HalfSize(int siteId)
		{
			MasterMysekaiSiteLevel level = M.GetMysekaiSiteLevels(siteId).FirstOrDefault(l => l.mysekaiSiteId == siteId);
			MasterMysekaiSiteLayout floor = level != null ? M.GetMasterMysekaiSiteLayout(level.id, Sekai.Mysekai.MysekaiLayoutType.floor) : null;
			return floor != null ? new Vector2(floor.width * 0.5f, floor.depth * 0.5f) : new Vector2(60f, 60f);
		}

		private static UserMysekaiHarvestMap Lay(int siteId, Kind[] plan, Vector3 origin, Vector2 half, System.Random rng)
		{
			// The field's walkable triangles (the NavMesh of every loaded site is one mesh: keep the ones on this field).
			NavMeshTriangulation mesh = NavMesh.CalculateTriangulation();
			var triangles = new List<(Vector3 a, Vector3 b, Vector3 c)>();
			var areas = new List<float>();
			float total = 0f;
			for (int i = 0; i + 2 < mesh.indices.Length; i += 3)
			{
				Vector3 a = mesh.vertices[mesh.indices[i]], b = mesh.vertices[mesh.indices[i + 1]], c = mesh.vertices[mesh.indices[i + 2]];
				Vector3 mid = (a + b + c) / 3f - origin;
				if (Mathf.Abs(mid.x) > half.x || Mathf.Abs(mid.z) > half.y || Mathf.Abs(mid.y) > 20f) continue;
				float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
				if (area < 0.01f) continue;
				triangles.Add((a, b, c));
				total += area;
				areas.Add(total);
			}
			var map = new UserMysekaiHarvestMap
			{
				mysekaiSiteId = siteId,
				userMysekaiSiteHarvestFixtures = new List<UserMysekaiSiteHarvestFixture>(),
				userMysekaiSiteHarvestResourceDrops = new List<UserMysekaiSiteHarvestResourceDrop>()
			};
			if (triangles.Count == 0) return map;

			var placed = new List<(Vector3 p, float r)>();
			// Big objects first, so the small ones fill the gaps.
			foreach (Kind kind in plan.OrderByDescending(k => Radius(M.GetMasterMysekaiSiteHarvestFixture(k.Id))))
			{
				MasterMysekaiSiteHarvestFixture master = M.GetMasterMysekaiSiteHarvestFixture(kind.Id);
				if (master == null) continue;
				float radius = Radius(master);
				for (int n = 0; n < kind.Count; n++)
				{
					for (int attempt = 0; attempt < 40; attempt++)
					{
						Vector3 p = PointOn(triangles, areas, total, rng);
						if (!NavMesh.FindClosestEdge(p, out NavMeshHit edge, NavMesh.AllAreas) || edge.distance < radius) continue;
						if (placed.Any(o => (o.p - p).sqrMagnitude < (o.r + radius + 1.5f) * (o.r + radius + 1.5f))) continue;
						int x = Mathf.RoundToInt(p.x - origin.x), z = Mathf.RoundToInt(p.z - origin.z);
						placed.Add((p, radius));
						map.userMysekaiSiteHarvestFixtures.Add(new UserMysekaiSiteHarvestFixture
						{
							mysekaiSiteHarvestFixtureId = master.id,
							positionX = x,
							positionZ = z,
							hp = master.hp,
							userMysekaiSiteHarvestFixtureStatus = UserMysekaiSiteHarvestFixtureStatus.spawned.ToString()
						});
						AddDrops(map, siteId, master, x, z, rng);
						break;
					}
				}
			}
			return map;
		}

		/// <summary>Room an object needs (metres): trees spread, rocks and piles less, flowers little.</summary>
		private static float Radius(MasterMysekaiSiteHarvestFixture master)
		{
			switch (master?.mysekaiSiteHarvestFixtureType)
			{
			case "wood": return 2.5f;
			case "mineral":
			case "other":
			case "driftage": return 1.5f;
			default: return 0.8f;
			}
		}

		/// <summary>A uniform random point on the triangles (area-weighted triangle, then a point inside it).</summary>
		private static Vector3 PointOn(List<(Vector3 a, Vector3 b, Vector3 c)> triangles, List<float> areas, float total, System.Random rng)
		{
			float pick = (float)rng.NextDouble() * total;
			int i = areas.BinarySearch(pick);
			if (i < 0) i = ~i;
			i = Math.Min(i, triangles.Count - 1);
			float u = (float)rng.NextDouble(), v = (float)rng.NextDouble();
			if (u + v > 1f)
			{
				u = 1f - u;
				v = 1f - v;
			}
			(Vector3 a, Vector3 b, Vector3 c) t = triangles[i];
			return t.a + u * (t.b - t.a) + v * (t.c - t.a);
		}

		/// <summary>
		/// What an object drops, as the server lists it: each drop at the object's position, numbered by seq, released when
		/// the object's hp falls to the drop's hp (HarvestObjectModel.GetDroppingTargetItems), the last at 0.
		/// </summary>
		private static void AddDrops(UserMysekaiHarvestMap map, int siteId, MasterMysekaiSiteHarvestFixture master, int x, int z, System.Random rng)
		{
			string[] types;
			int count;
			switch (master.mysekaiSiteHarvestFixtureType)
			{
			case "wood": types = new[] { "wood" }; count = 4; break;
			case "mineral": types = new[] { "mineral" }; count = 3; break;
			case "plant": types = new[] { "plant" }; count = 2; break;
			case "driftage": types = new[] { "junk" }; count = 3; break;
			case "other":
				types = master.assetbundleName.Contains("leaf") ? new[] { "plant", "junk" }
					: master.assetbundleName.Contains("flower") ? new[] { "plant" } : new[] { "junk" };
				count = 3;
				break;
			default: return;
			}
			MasterMysekaiMaterial[] pool = Materials(siteId, types);
			if (pool.Length == 0) return;
			for (int seq = 1; seq <= count; seq++)
			{
				MasterMysekaiMaterial material = PickByRarity(pool, rng);
				map.userMysekaiSiteHarvestResourceDrops.Add(new UserMysekaiSiteHarvestResourceDrop
				{
					resourceType = "mysekai_material",
					resourceId = material.id,
					positionX = x,
					positionZ = z,
					hp = master.hp - master.hp * seq / count,
					seq = seq,
					quantity = 1,
					mysekaiSiteHarvestResourceDropStatus = MysekaiSiteHarvestResourceDropStatus.before_drop.ToString()
				});
			}
		}

		private static MasterMysekaiMaterial[] Materials(int siteId, string[] types)
		{
			MasterMysekaiMaterial[] all = M.GetMasterMysekaiMaterials() ?? new MasterMysekaiMaterial[0];
			MasterMysekaiMaterial[] here = all.Where(m => types.Contains(m.mysekaiMaterialType) && m.mysekaiPhenomenaGroupId == 0
				&& m.mysekaiSiteIds != null && m.mysekaiSiteIds.Contains(siteId)).ToArray();
			return here.Length > 0 ? here : all.Where(m => types.Contains(m.mysekaiMaterialType) && m.mysekaiPhenomenaGroupId == 0).ToArray();
		}

		/// <summary>Common materials mostly: by rarity a material weighs 100 (rarity_1), 12 (rarity_2) or 3 (rarer).</summary>
		private static MasterMysekaiMaterial PickByRarity(MasterMysekaiMaterial[] pool, System.Random rng)
		{
			double Weight(MasterMysekaiMaterial m) => m.mysekaiMaterialRarityType == "rarity_1" ? 100 : m.mysekaiMaterialRarityType == "rarity_2" ? 12 : 3;
			double total = pool.Sum(Weight), pick = rng.NextDouble() * total;
			foreach (MasterMysekaiMaterial m in pool)
			{
				pick -= Weight(m);
				if (pick <= 0) return m;
			}
			return pool[pool.Length - 1];
		}
	}
}
