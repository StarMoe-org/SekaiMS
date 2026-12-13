using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureManager : MysekaiSingletonMonoBehaviour<FixtureManager>
	{
		private global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> _fixtureList = new global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _cachedFixtureList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		private HouseView _houseView;

		private BlockFixtureViewManager _blockFixtureViewManager;

		public void CreateBlockFixtureViewManager()
		{
			FixtureFactory.CreateBlockFixtureViewManager(transform);
			_blockFixtureViewManager = GetComponentInChildren<BlockFixtureViewManager>();
		}

		public MysekaiUniqueID CreateUniqueId()
		{
			int num = 100;
			MysekaiUniqueID mysekaiUniqueID;
			while (true)
			{
				mysekaiUniqueID = new MysekaiUniqueID();
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList = _fixtureList;
				if (fixtureList == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!fixtureList.ContainsKey(mysekaiUniqueID.Guid))
				{
					break;
				}
				if (num != 1)
				{
					num += -1;
					continue;
				}
				global::CP.LogUtility.LogError("重複しないユニークIDの生成に失敗しました。最大リトライ回数に達しました。");
				mysekaiUniqueID = MysekaiUniqueID.InValid;
				break;
			}
			return mysekaiUniqueID;
		}

		public void AddFixture(FixtureController obj)
		{
			if (obj.UId == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList = _fixtureList;
			MysekaiUniqueID uId = obj.UId;
			if (fixtureList == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!fixtureList.ContainsKey(uId.Guid))
			{
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList2 = _fixtureList;
				MysekaiUniqueID uId2 = obj.UId;
				if (fixtureList2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				fixtureList2.Add(uId2.Guid, obj);
				RemoveCachedFixture(obj.UId);
			}
		}

		public void RemoveFixture(FixtureController obj)
		{
			if (obj.UId != null)
			{
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList = _fixtureList;
				MysekaiUniqueID uId = obj.UId;
				if (fixtureList == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fixtureList.ContainsKey(uId.Guid))
				{
					global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList2 = _fixtureList;
					MysekaiUniqueID uId2 = obj.UId;
					if (fixtureList2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag = fixtureList2.Remove(uId2.Guid);
				}
			}
			if (!_cachedFixtureList.Contains(obj))
			{
				_cachedFixtureList.Add(obj);
			}
		}

		public void RemoveCachedFixture(MysekaiUniqueID uniqueID)
		{
			if (ExistsCacheFixture(uniqueID))
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> cachedFixtureList = _cachedFixtureList;
				cachedFixtureList.Remove(cachedFixtureList.First((FixtureController fixture) => fixture.UId == uniqueID));
			}
		}

		public void Clear()
		{
			_fixtureList.Clear();
		}

		public void ClearCachedFixtureData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> cachedFixtureList = _cachedFixtureList;
			int count = cachedFixtureList.Count;
			cachedFixtureList.Clear();
		}

		public FixtureController GetFixture(MysekaiUniqueID uid)
		{
			if (!_fixtureList.IsNullOrEmpty())
			{
				if (uid == null)
				{
					return null;
				}
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList = _fixtureList;
				if (fixtureList == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!fixtureList.ContainsKey(uid.Guid))
				{
					return null;
				}
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController> fixtureList2 = _fixtureList;
				if (fixtureList2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				return fixtureList2[uid.Guid];
			}
			return null;
		}

		private FixtureController GetFixture(GridData gridData, global::UnityEngine.Vector3Int gridPosition)
		{
			GridPosition gridPosition2 = default;
			TileData tileData = gridData.GetTileData(new GridPosition(gridPosition));
			if (tileData.IsNullOrEmpty)
			{
				return null;
			}
			return GetFixture(tileData.UId);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetFixtures_003Ed__13))]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFixtures(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiUniqueID> uids)
		{
			_003CGetFixtures_003Ed__13 obj = new _003CGetFixtures_003Ed__13(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__uids = uids;
			return obj;
		}

		public FixtureController GetCachedFixture(MysekaiUniqueID uid)
		{
			if (_cachedFixtureList.IsNullOrEmpty())
			{
				return null;
			}
			return _cachedFixtureList.FirstOrDefault((FixtureController fixture) => fixture.UId == uid);
		}

		public FixtureController GetCachedFixture(int fixtureId)
		{
			if (_cachedFixtureList.IsNullOrEmpty())
			{
				return null;
			}
			return _cachedFixtureList.FirstOrDefault((FixtureController fixture) => fixture.FixtureId == fixtureId);
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetCachedFixtureList()
		{
			return _cachedFixtureList;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFixtures(int fixtureId)
		{
			return _fixtureList.Values.Where((FixtureController fixture) => fixture.FixtureId == fixtureId);
		}

		public void GetFixtures(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> result, int fixtureId)
		{
			foreach (FixtureController value in _fixtureList.Values)
			{
				if (value.FixtureId == fixtureId)
				{
					result.Add(value);
				}
			}
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetTargetSiteFixtures(int fixtureId, global::Sekai.MysekaiSiteType siteType)
		{
			return _fixtureList.Values.Where((FixtureController fixture) => fixture.FixtureId == fixtureId && fixture.LocatedSiteType == siteType);
		}

		public bool ExistsFixture(int fixtureId)
		{
			return _fixtureList.Values.Any((FixtureController fixture) => fixture.FixtureId == fixtureId);
		}

		public bool ExistsFixture(int fixtureId, int textureId)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController>.ValueCollection.Enumerator enumerator = _fixtureList.Values.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					FixtureController current = enumerator.Current;
					if (current.FixtureId != fixtureId || current.ColorId != textureId)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool AnyExistsFixtures(global::System.Collections.Generic.ICollection<int> targetFixtureIds, global::Sekai.MysekaiSiteType characterCurrentSiteType)
		{
			return _fixtureList.Values.Any((FixtureController fixture) => targetFixtureIds.Contains(fixture.FixtureId) && fixture.LocatedSiteType == characterCurrentSiteType);
		}

		public bool AnyExistsFixturesNonAlloc(global::System.Collections.Generic.ICollection<int> targetFixtureIds, global::Sekai.MysekaiSiteType characterCurrentSiteType)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController>.ValueCollection.Enumerator enumerator = _fixtureList.Values.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					FixtureController current = enumerator.Current;
					if (current.LocatedSiteType != characterCurrentSiteType || !targetFixtureIds.Contains(current.FixtureId))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool ExistsCacheFixture(MysekaiUniqueID uid)
		{
			if (_cachedFixtureList.IsNullOrEmpty())
			{
				return false;
			}
			return _cachedFixtureList.Any((FixtureController fixture) => fixture.UId == uid);
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetAllFixture()
		{
			return _fixtureList.Values;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetFixturesBy(int fixtureId)
		{
			return _fixtureList.Values.Where((FixtureController fixture) => fixture.FixtureId == fixtureId).ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetFixtureTagBy(int fixtureTagId)
		{
			return _fixtureList.Values.Where((FixtureController fixture) => fixture.Tag.id == fixtureTagId).ToList();
		}

		public FixtureController GetHomeFixture()
		{
			return _fixtureList.Values.FirstOrDefault((FixtureController fixture) => MysekaiFixtureUtility.IsHomeFixture(fixture.FixtureId));
		}

		public HouseView GetHouseView()
		{
			if (_houseView == null)
			{
				_houseView = GetHomeFixture().ViewObject.GetComponent<HouseView>();
			}
			return _houseView;
		}

		public FixtureController GetGateFixture()
		{
			return _fixtureList.Values.FirstOrDefault((FixtureController fixture) => MysekaiFixtureUtility.IsGateFixture(fixture.FixtureId));
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetWarpPointFixture()
		{
			return _fixtureList.Values.Where((FixtureController fixture) => MysekaiFixtureUtility.IsWarpPointFixture(fixture.FixtureId)).ToList();
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetSystemFixtureList(global::Sekai.MysekaiSystemFixtureType systemFixtureType)
		{
			return _fixtureList.Values.Where((FixtureController fixture) => MysekaiFixtureUtility.IsSystemFixture(fixture.FixtureId, systemFixtureType));
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFenceFixtureList()
		{
			return _fixtureList.Values.Where((FixtureController fixture) => MysekaiFixtureUtility.IsFence(fixture.FixtureId));
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetRoadFixtureList()
		{
			return _fixtureList.Values.Where((FixtureController fixture) => MysekaiFixtureUtility.IsRoad(fixture.FixtureId));
		}

		public void ShowAll()
		{
			foreach (FixtureController value in _fixtureList.Values)
			{
				value.ViewObject.SetActive(value: true);
			}
		}

		public void HideObstacleListIfNeeded()
		{
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			int photoShotHideAreaTileCount = global::Sekai.ClientConfig.Mysekai.PhotoShotHideAreaTileCount;
			global::UnityEngine.Transform transform = fieldCamera.transform;
			global::UnityEngine.Vector3 position = transform.position;
			float x = MysekaiConstants.TILE_SIZE.x;
			float z = MysekaiConstants.TILE_SIZE.z;
			global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
			MysekaiCollisionBox2D mysekaiCollisionBox2D = new MysekaiCollisionBox2D(position, new global::UnityEngine.Vector2
			{
				x = x * (float)photoShotHideAreaTileCount,
				y = z * (float)photoShotHideAreaTileCount
			}, eulerAngles.y);
			foreach (FixtureController value in _fixtureList.Values)
			{
				value.ViewObject.SetActive(!mysekaiCollisionBox2D.IsOrientedRectangleCollide(value.CollisionBox));
			}
		}

		public void UpdateMotionAreaOverlapState(global::Sekai.MysekaiSiteType siteType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = (from fixture in _fixtureList
				where fixture.Value.LocatedSiteType == siteType
				select fixture.Value).ToList();
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType);
			if (site == null)
			{
				return;
			}
			GridData gridData = site.SiteModel.GetGridData(MysekaiLayoutType.floor);
			if (gridData == null)
			{
				return;
			}
			foreach (FixtureController item in list)
			{
				UpdateOverlapOtherFixtureList(item, gridData);
			}
		}

		public void UpdateCutsceneAreaWithinGridAll(global::Sekai.MysekaiSiteType siteType)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType);
			if (site == null)
			{
				return;
			}
			GridData gridData = site.SiteModel.GetGridData(MysekaiLayoutType.floor);
			if (gridData == null)
			{
				return;
			}
			foreach (FixtureController item in (from fixture in _fixtureList
				where fixture.Value.LocatedSiteType == siteType
				select fixture.Value).ToList())
			{
				item.UpdateCutsceneAreaWithinGrid(gridData);
			}
		}

		private void UpdateOverlapOtherFixtureList(FixtureController fixture, GridData gridData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3Int> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3Int>();
			foreach (GridBound motionAreaBound in fixture.GetMotionAreaBoundList())
			{
				list2.AddRange(GetGridPositionsInRange(motionAreaBound.Min.ToVector3Int(), motionAreaBound.Max.ToVector3Int()));
			}
			if (MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(fixture.FixtureId))
			{
				foreach (GridBound cutsceneAreaBound in fixture.GetCutsceneAreaBoundList())
				{
					list2.AddRange(GetGridPositionsInRange(cutsceneAreaBound.Min.ToVector3Int(), cutsceneAreaBound.Max.ToVector3Int()));
				}
			}
			foreach (global::UnityEngine.Vector3Int item in list2)
			{
				FixtureController fixture2 = GetFixture(gridData, item);
				if (CanAddOtherFixtureList(fixture2, fixture) && !list.Contains(fixture2))
				{
					list.Add(fixture2);
				}
			}
			fixture.UpdateMotionAreaAndCutsceneArea(list);
		}

		private bool CanAddOtherFixtureList(FixtureController otherFixture, FixtureController setupTarget)
		{
			bool flag = global::CP.GameObjectUtility.IsNull(otherFixture);
			return otherFixture != setupTarget && !flag;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Vector3Int> GetGridPositionsInRange(global::UnityEngine.Vector3Int min, global::UnityEngine.Vector3Int max)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3Int> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3Int>();
			if (min.x <= max.x)
			{
				int num = min.x;
				while (true)
				{
					if (min.z <= max.z)
					{
						int num2 = min.z;
						while (true)
						{
							list.Add(new global::UnityEngine.Vector3Int(num, 0, num2));
							if (num2 + 1 > max.z)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 > max.x)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public void ReleaseUsingFixture(int characterUnitId, FixtureController targetFixture)
		{
			int characterUnitId2 = characterUnitId;
			if (targetFixture == null)
			{
				return;
			}
			targetFixture.SetNPCOnlyTalkUsingFlag(isUsing: false, characterUnitId, NPCAvatarAITalkType.None);
			if (targetFixture.ActionPoints == null || targetFixture.ActionPoints.Count == 0)
			{
				return;
			}
			foreach (FixtureAttachPoint actionPoint in targetFixture.ActionPoints.Where((FixtureAttachPoint ap) => ap.CharacterId == characterUnitId2))
			{
				if (!global::CP.GameObjectUtility.IsNull(actionPoint.StartLoc) && !global::CP.GameObjectUtility.IsNull(actionPoint.EndLoc))
				{
					targetFixture.SetActionPointUsingState(characterUnitId2, global::System.Array.FindIndex(targetFixture.ActionPoints.ToArray(), (FixtureAttachPoint ap) => ap == actionPoint), isUsing: false);
				}
			}
		}

		public void ShowTransparentBlock(global::Sekai.MysekaiSiteType siteType)
		{
			if (_blockFixtureViewManager != null)
			{
				_blockFixtureViewManager.SetLayoutMode(isLayoutMode: true);
			}
			foreach (FixtureController value in _fixtureList.Values)
			{
				if (value.LocatedSiteType == siteType && value.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.block_transparent)
				{
					value.SetRendererActive(visible: true);
				}
			}
		}

		public void HideAllTransparentBlock(global::Sekai.MysekaiSiteType siteType)
		{
			if (_blockFixtureViewManager != null)
			{
				_blockFixtureViewManager.SetLayoutMode(isLayoutMode: false);
			}
			foreach (FixtureController value in _fixtureList.Values)
			{
				if (value.LocatedSiteType == siteType && value.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.block_transparent)
				{
					value.SetRendererActive(visible: false);
				}
			}
		}

		public void DisposeAll()
		{
			foreach (FixtureController value in _fixtureList.Values)
			{
				value.Dispose();
			}
			_fixtureList.Clear();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetFixtures_003Ed__13 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal FixtureController _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public FixtureManager _003C_003E4__this;

			internal global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiUniqueID> uids;

			public global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiUniqueID> _003C_003E3__uids;

			internal global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController>.ValueCollection.Enumerator _003C_003E7__wrap1;

			FixtureController global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetFixtures_003Ed__13(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num == 0)
						{
							FixtureManager fixtureManager = _003C_003E4__this;
							_003C_003E1__state = -1;
							if (!fixtureManager._fixtureList.IsNullOrEmpty())
							{
								_003C_003E7__wrap1 = fixtureManager._fixtureList.Values.GetEnumerator();
								_003C_003E1__state = -3;
								goto IL_0139;
							}
						}
						return false;
					}
					_003C_003E1__state = -3;
					IL_0139:
					while (_003C_003E7__wrap1.MoveNext())
					{
						FixtureController current = ((global::System.Collections.Generic.Dictionary<global::System.Guid, global::Sekai.Mysekai.FixtureController>.ValueCollection.Enumerator)_003C_003E7__wrap1).Current;
						if (!uids.Contains(current.UId))
						{
							continue;
						}
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>.GetEnumerator()
			{
				_003CGetFixtures_003Ed__13 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetFixtures_003Ed__13(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetFixtures_003Ed__13(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.uids = _003C_003E3__uids;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>)this).GetEnumerator();
			}
		}
	}
}
