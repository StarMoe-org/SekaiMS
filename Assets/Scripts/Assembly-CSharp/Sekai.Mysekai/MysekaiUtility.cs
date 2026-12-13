using System.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Notification;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MysekaiUtility
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass28_0
		{
			public global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel;

			internal void _003CPlayUnlockSiteLevelCutScene_003Eb__0()
			{
				OnUnlockSiteLevelCutSceneSkip(unlockMysekaiSiteLevel.level);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CPlayUnlockSiteLevelCutScene_003Ed__28 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel;

			internal int _003CmysekaiRank_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag = default;
				try
				{
					int num = _003C_003E1__state;
					_003C_003Ec__DisplayClass28_0 obj;
					int[] characterUnitIds;
					int cutSceneId;
					global::UnityEngine.Transform startTransform;
					global::UnityEngine.Camera camera;
					if (num == 0)
					{
						obj = null;
						characterUnitIds = null;
						cutSceneId = 0;
						startTransform = null;
						camera = null;
					}
					else
					{
						obj = new _003C_003Ec__DisplayClass28_0();
						obj.unlockMysekaiSiteLevel = unlockMysekaiSiteLevel;
						_003CmysekaiRank_003E5__2 = GetMysekaiRank();
						int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
						global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCutScene(obj.unlockMysekaiSiteLevel.id, global::Sekai.MysekaiCutSceneConditionType.mysekai_site_level);
						if (masterMysekaiCutScene != null)
						{
							ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
							cutSceneId = masterMysekaiCutScene.id;
							characterUnitIds = global::System.Array.Empty<int>();
							startTransform = currentSite.SiteView.transform;
							camera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.SetCanUpdateDitherController(flag: false);
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.SaveUnlockSiteLevel(obj.unlockMysekaiSiteLevel.id);
							CutSceneExecutor.HideFixtureAll();
							goto IL_0368;
						}
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.SaveUnlockSiteLevel(obj.unlockMysekaiSiteLevel.id);
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.MysekaiRankUp, new MysekaiRankUpEventData(_003CmysekaiRank_003E5__2));
						goto end_IL_0006;
					}
					IL_0368:
					try
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
						if (num != 0)
						{
							flag = (uint)num >> 31 != 0;
							global::System.Action onSkip = obj._003CPlayUnlockSiteLevelCutScene_003Eb__0;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = CutSceneExecutor.PlayAsync(characterUnitIds, cutSceneId, startTransform, useAlreadyExistCharacter: false, camera, hidePlayer: false, showUI: true, null, null, onSkip);
							flag = (uint)num >> 31 != 0;
							if (task.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								flag = false;
								return;
							}
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag = (uint)num >> 31 != 0;
							awaiter3 = awaiter2;
						}
						else
						{
							awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						awaiter3.GetResult();
					}
					finally
					{
						if (flag)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.SetCanUpdateDitherController(flag: true);
							CutSceneExecutor.ShowFixtureAll();
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.MysekaiRankUp, new MysekaiRankUpEventData(_003CmysekaiRank_003E5__2));
						}
					}
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		public static readonly int EnableDisplayThumbnailMaxValue = 999;

		private static readonly global::UnityEngine.Bounds DefaultBounds;

		private static string _mysekaiCharacterTypeKey;

		private static int _mysekaiAgentTypeId;

		private static readonly global::Sekai.MenuScreenType[] SiteChangeRemoveScreenTypes;

		public static bool RequireTutorial => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata == null;

		public static int GetMysekaiAgentTypeId()
		{
			if (_mysekaiAgentTypeId == -1 && global::UnityEngine.AI.NavMesh.GetSettingsCount() >= 1)
			{
				int num = 0;
				while (true)
				{
					int agentTypeID = global::UnityEngine.AI.NavMesh.GetSettingsByIndex(num).agentTypeID;
					if (!(global::UnityEngine.AI.NavMesh.GetSettingsNameFromID(agentTypeID) == _mysekaiCharacterTypeKey))
					{
						if (num + 1 >= global::UnityEngine.AI.NavMesh.GetSettingsCount())
						{
							break;
						}
						num++;
						continue;
					}
					_mysekaiAgentTypeId = agentTypeID;
					break;
				}
			}
			return _mysekaiAgentTypeId;
		}

		public static string GetContentListTabWordingKey(global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			if ((uint)contentListType < 23u && ((8388603u >> (int)contentListType) & 1) != 0)
			{
				return contentListType switch
				{
					global::Sekai.Mysekai.ContentList.ContentListType.OutDoor => "WORD_GARDEN", 
					global::Sekai.Mysekai.ContentList.ContentListType.Road => "WORD_ROAD", 
					global::Sekai.Mysekai.ContentList.ContentListType.Fence => "WORD_GARDEN", 
					global::Sekai.Mysekai.ContentList.ContentListType.Floor => "WORD_FLOOR", 
					global::Sekai.Mysekai.ContentList.ContentListType.Wall => "WORD_WALL", 
					global::Sekai.Mysekai.ContentList.ContentListType.Preset => "WORD_PRESET", 
					global::Sekai.Mysekai.ContentList.ContentListType.Fixture => "WORD_FIXTURE", 
					global::Sekai.Mysekai.ContentList.ContentListType.Material => "WORD_ELEMENT", 
					global::Sekai.Mysekai.ContentList.ContentListType.Item => "WORD_ITEM", 
					global::Sekai.Mysekai.ContentList.ContentListType.Tool => "WORD_TOOL", 
					global::Sekai.Mysekai.ContentList.ContentListType.Collection => "WORD_COLLECTION", 
					global::Sekai.Mysekai.ContentList.ContentListType.Penlight => "WORD_PENLIGHT", 
					global::Sekai.Mysekai.ContentList.ContentListType.RecordJacket => "WORD_RECORDJACKET", 
					global::Sekai.Mysekai.ContentList.ContentListType.Member => "WORD_MEMBER", 
					global::Sekai.Mysekai.ContentList.ContentListType.Photo => "WORD_PHOTO", 
					global::Sekai.Mysekai.ContentList.ContentListType.Honor => "WORD_HONOR", 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarFullSet => "WORD_FULLSET", 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarCostume => "WORD_AVATAR_COSTUME", 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarAccessory => "WORD_ACCESSORY", 
					global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment => "WORD_SITE_ENVIRONMENT", 
					global::Sekai.Mysekai.ContentList.ContentListType.Craft => "WORD_FIXTURE", 
					global::Sekai.Mysekai.ContentList.ContentListType.LimitedCraft => "WORD_LIMITED_FIXTURE", 
					_ => "WORD_BD_AND_AN", 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("contentListType", contentListType, null);
		}

		public static global::UnityEngine.EventSystems.EventTrigger.Entry CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType eventID, global::System.Action<global::UnityEngine.EventSystems.BaseEventData> action)
		{
			global::UnityEngine.EventSystems.EventTrigger.Entry entry = new global::UnityEngine.EventSystems.EventTrigger.Entry();
			entry.eventID = eventID;
			entry.callback.AddListener(action.Invoke);
			return entry;
		}

		public static void FitObjectToCameraView(global::UnityEngine.Camera camera, global::UnityEngine.GameObject targetObject, global::UnityEngine.Quaternion rotation, float scale, float minLength = 0f, global::UnityEngine.Vector3? setPosition = null)
		{
			targetObject.transform.position = global::UnityEngine.Vector3.zero;
			targetObject.transform.rotation = rotation;
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.MeshFilter> enumerable = from v in targetObject.GetComponentsInChildren<global::UnityEngine.MeshFilter>()
				where v.name != "mdl_shadow"
				select v;
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.SkinnedMeshRenderer> enumerable2 = from v in targetObject.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>()
				where v.name != "mdl_shadow"
				select v;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.MeshFilter> enumerator = enumerable.GetEnumerator();
			float num = float.MinValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MaxValue;
			float num5;
			float num6;
			float num7;
			float num8;
			try
			{
				while (true)
				{
					num5 = float.MinValue;
					num6 = float.MaxValue;
					num7 = float.MinValue;
					num8 = float.MaxValue;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					if (!enumerator.MoveNext())
					{
						break;
					}
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					global::UnityEngine.MeshFilter current = enumerator.Current;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					global::UnityEngine.Mesh sharedMesh = current.sharedMesh;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					if (sharedMesh == null)
					{
						continue;
					}
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					global::UnityEngine.Vector3[] vertices = sharedMesh.vertices;
					num5 = num;
					num6 = num2;
					num7 = num3;
					num8 = num4;
					if (vertices.Length < 1)
					{
						continue;
					}
					long num9 = 0L;
					global::UnityEngine.Vector3 vector;
					while (true)
					{
						num5 = num;
						num6 = num2;
						num7 = num3;
						num8 = num4;
						global::UnityEngine.Vector3 position = vertices[(nint)num9];
						num5 = num;
						num6 = num2;
						num7 = num3;
						num8 = num4;
						global::UnityEngine.Transform transform = current.transform;
						num5 = num;
						num6 = num2;
						num7 = num3;
						num8 = num4;
						num5 = num;
						num6 = num2;
						num7 = num3;
						num8 = num4;
						vector = transform.TransformPoint(position);
						if (num9 + 1L >= vertices.Length)
						{
							break;
						}
						long num10 = num9 + 1L;
						float num11 = ((!(num > vector.x)) ? vector.x : num);
						float num12 = ((!(num2 < vector.x)) ? vector.x : num2);
						float num13 = ((!(num3 > vector.y)) ? vector.y : num3);
						num4 = ((!(num4 < vector.y)) ? vector.y : num4);
						num3 = num13;
						num2 = num12;
						num = num11;
						num9 = num10;
					}
					float num14 = ((!(num > vector.x)) ? vector.x : num);
					float num15 = ((!(num2 < vector.x)) ? vector.x : num2);
					float num16 = ((!(num3 > vector.y)) ? vector.y : num3);
					num4 = ((!(num4 < vector.y)) ? vector.y : num4);
					num3 = num16;
					num2 = num15;
					num = num14;
				}
				num5 = num;
				num6 = num2;
				num7 = num3;
				num8 = num4;
			}
			finally
			{
				enumerator?.Dispose();
			}
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.SkinnedMeshRenderer> enumerator2 = enumerable2.GetEnumerator();
			float num17 = num5;
			float num18 = num6;
			float num19 = num7;
			float num20 = num8;
			float num21 = default;
			float num22 = default;
			float num23 = default;
			float num24 = default;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					num21 = num5;
					num22 = num6;
					num23 = num7;
					num24 = num8;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					global::UnityEngine.SkinnedMeshRenderer current2 = enumerator2.Current;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					global::UnityEngine.Mesh sharedMesh2 = current2.sharedMesh;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					if (sharedMesh2 == null)
					{
						continue;
					}
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					global::UnityEngine.Vector3[] vertices2 = sharedMesh2.vertices;
					num21 = num17;
					num22 = num18;
					num23 = num19;
					num24 = num20;
					if (vertices2.Length < 1)
					{
						continue;
					}
					long num25 = 0L;
					global::UnityEngine.Vector3 vector2;
					while (true)
					{
						num21 = num17;
						num22 = num18;
						num23 = num19;
						num24 = num20;
						global::UnityEngine.Vector3 position2 = vertices2[(nint)num25];
						num21 = num17;
						num22 = num18;
						num23 = num19;
						num24 = num20;
						global::UnityEngine.Transform transform2 = current2.transform;
						num21 = num17;
						num22 = num18;
						num23 = num19;
						num24 = num20;
						num21 = num17;
						num22 = num18;
						num23 = num19;
						num24 = num20;
						vector2 = transform2.TransformPoint(position2);
						if (num25 + 1L >= vertices2.Length)
						{
							break;
						}
						long num26 = num25 + 1L;
						float num27 = ((!(num17 > vector2.x)) ? vector2.x : num17);
						float num28 = ((!(num18 < vector2.x)) ? vector2.x : num18);
						float num29 = ((!(num19 > vector2.y)) ? vector2.y : num19);
						num20 = ((!(num20 < vector2.y)) ? vector2.y : num20);
						num19 = num29;
						num18 = num28;
						num17 = num27;
						num25 = num26;
					}
					float num30 = ((!(num17 > vector2.x)) ? vector2.x : num17);
					float num31 = ((!(num18 < vector2.x)) ? vector2.x : num18);
					float num32 = ((!(num19 > vector2.y)) ? vector2.y : num19);
					num20 = ((!(num20 < vector2.y)) ? vector2.y : num20);
					num19 = num32;
					num18 = num31;
					num17 = num30;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator2 == null)
				{
					goto IL_0adc;
				}
				goto IL_0acd;
			}
			if (enumerator2 != null)
			{
				ex2 = null;
				num21 = num17;
				num22 = num18;
				num23 = num19;
				num24 = num20;
				goto IL_0acd;
			}
			ex2 = null;
			num21 = num17;
			num22 = num18;
			num23 = num19;
			num24 = num20;
			IL_0adc:
			if (ex2 != null)
			{
				throw ex2;
			}
			float orthographicSize = camera.orthographicSize;
			float aspect = camera.aspect;
			global::UnityEngine.Transform transform3 = targetObject.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform3.localScale = new global::UnityEngine.Vector3
			{
				x = (((global::System.BitConverter.SingleToInt32Bits((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)))) & 0x7FFFFFFF) == 2139095040) ? 1f : ((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22))))) * x * scale,
				y = (((global::System.BitConverter.SingleToInt32Bits((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)))) & 0x7FFFFFFF) == 2139095040) ? 1f : ((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22))))) * y * scale,
				z = (((global::System.BitConverter.SingleToInt32Bits((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)))) & 0x7FFFFFFF) == 2139095040) ? 1f : ((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22))))) * z * scale
			};
			global::UnityEngine.Transform transform4 = targetObject.transform;
			if (setPosition.HasValue)
			{
				transform4.position = ((global::UnityEngine.Vector3?)setPosition).Value;
				return;
			}
			global::UnityEngine.Vector3 position3 = transform4.position;
			targetObject.transform.position = new global::UnityEngine.Vector3
			{
				x = position3.x - (num21 + num22) * 0.5f * (((global::System.BitConverter.SingleToInt32Bits((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)))) & 0x7FFFFFFF) == 2139095040) ? 1f : ((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22))))) * scale,
				y = position3.y - (num23 + num24) * 0.5f * (((global::System.BitConverter.SingleToInt32Bits((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)))) & 0x7FFFFFFF) == 2139095040) ? 1f : ((!((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22)) < (orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24)))) ? ((orthographicSize + orthographicSize) / ((!(num23 - num24 > minLength)) ? minLength : (num23 - num24))) : ((orthographicSize + orthographicSize) * aspect / ((!(num21 - num22 > minLength)) ? minLength : (num21 - num22))))) * scale,
				z = position3.z
			};
			global::UnityEngine.Bounds bounds = CombineBounds(enumerable, enumerable2);
			global::UnityEngine.Transform transform5 = targetObject.transform;
			global::UnityEngine.Vector3 position4 = transform5.position;
			transform5.position = new global::UnityEngine.Vector3
			{
				x = position4.x - bounds.center.x,
				y = position4.y,
				z = position4.z - bounds.center.z
			};
			return;
			IL_0acd:
			enumerator2.Dispose();
			goto IL_0adc;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask PlaySiteMapOpenDirectionIfNeeded(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(MysekaiTopicEnum.HarvestSiteDialogReleased))
			{
				int latestReleaseSiteId = HarvestUtility.GetLatestReleaseSiteId(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveTopic(MysekaiTopicEnum.HarvestSiteDialogReleased);
				await MysekaiRankUtility.OpenMysekaiNewHarvestReleaseDialogAsync(latestReleaseSiteId, cancellationToken);
			}
		}

		private static global::UnityEngine.Bounds CombineBounds(global::System.Collections.Generic.IEnumerable<global::UnityEngine.MeshFilter> meshFilters, global::System.Collections.Generic.IEnumerable<global::UnityEngine.SkinnedMeshRenderer> skinnedMeshRenderers)
		{
			global::UnityEngine.Bounds result = default;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.MeshFilter> enumerator = meshFilters.GetEnumerator();
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			global::UnityEngine.Bounds bounds = default;
			bool flag = false;
			bool flag2 = default;
			global::UnityEngine.Bounds bounds2 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			float num10 = default;
			float num11 = default;
			float num12 = default;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag2 = false;
					bounds2 = default;
					num7 = 0f;
					num8 = 0f;
					num9 = 0f;
					num10 = 0f;
					num11 = 0f;
					num12 = 0f;
					flag2 = flag;
					bounds2 = bounds;
					num7 = num6;
					num8 = num5;
					num9 = num4;
					num10 = num3;
					num11 = num2;
					num12 = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					flag2 = flag;
					bounds2 = bounds;
					num7 = num6;
					num8 = num5;
					num9 = num4;
					num10 = num3;
					num11 = num2;
					num12 = num;
					global::UnityEngine.MeshFilter current = enumerator.Current;
					flag2 = flag;
					bounds2 = bounds;
					num7 = num6;
					num8 = num5;
					num9 = num4;
					num10 = num3;
					num11 = num2;
					num12 = num;
					flag2 = flag;
					bounds2 = bounds;
					num7 = num6;
					num8 = num5;
					num9 = num4;
					num10 = num3;
					num11 = num2;
					num12 = num;
					global::UnityEngine.Mesh sharedMesh = current.sharedMesh;
					flag2 = flag;
					bounds2 = bounds;
					num7 = num6;
					num8 = num5;
					num9 = num4;
					num10 = num3;
					num11 = num2;
					num12 = num;
					if (sharedMesh != null)
					{
						if (flag)
						{
							flag2 = true;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							global::UnityEngine.Mesh sharedMesh2 = current.sharedMesh;
							flag2 = true;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							flag2 = true;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							global::UnityEngine.Bounds bounds3 = sharedMesh2.bounds;
							global::UnityEngine.Bounds bounds4 = new global::UnityEngine.Bounds
							{
								center = new global::UnityEngine.Vector3
								{
									x = ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f)) + (((!((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f) > bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : ((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) - ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) * 0.5f,
									y = ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f)) + (((!((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f) > bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : ((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) - ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) * 0.5f,
									z = ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f)) + (((!((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f) > bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : ((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) * 0.5f
								},
								extents = new global::UnityEngine.Vector3
								{
									x = (((!((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f) > bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : ((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) - ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) * 0.5f,
									y = (((!((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f) > bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : ((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) - ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) * 0.5f,
									z = (((!((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f) > bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : ((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) * 0.5f
								}
							};
							float num13 = ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f)) + (((!((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f) > bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : ((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) - ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) * 0.5f;
							float num14 = (((!((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f) > bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : ((((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f + (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) - ((!(((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f < bounds3.center.x + bounds3.extents.x)) ? (bounds3.center.x + bounds3.extents.x) : (((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5)) + (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f - (((!(num5 + num6 > bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num5 + num6)) - ((!(num6 - num5 < bounds3.center.x - bounds3.extents.x)) ? (bounds3.center.x - bounds3.extents.x) : (num6 - num5))) * 0.5f))) * 0.5f;
							float num15 = ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f)) + (((!((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f) > bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : ((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) - ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) * 0.5f;
							float num16 = (((!((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f) > bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : ((((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f + (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) - ((!(((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f < bounds3.center.y + bounds3.extents.y)) ? (bounds3.center.y + bounds3.extents.y) : (((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3)) + (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f - (((!(num3 + num4 > bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num3 + num4)) - ((!(num4 - num3 < bounds3.center.y - bounds3.extents.y)) ? (bounds3.center.y - bounds3.extents.y) : (num4 - num3))) * 0.5f))) * 0.5f;
							float num17 = ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f)) + (((!((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f) > bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : ((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) * 0.5f;
							num = (((!((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f) > bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : ((((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f + (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f < bounds3.center.z + bounds3.extents.z)) ? (bounds3.center.z + bounds3.extents.z) : (((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num)) + (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f - (((!(num + num2 > bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num + num2)) - ((!(num2 - num < bounds3.center.z - bounds3.extents.z)) ? (bounds3.center.z - bounds3.extents.z) : (num2 - num))) * 0.5f))) * 0.5f;
							num2 = num17;
							num3 = num16;
							num4 = num15;
							num5 = num14;
							num6 = num13;
							bounds = bounds4;
						}
						else
						{
							flag2 = false;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							global::UnityEngine.Mesh sharedMesh3 = current.sharedMesh;
							flag2 = false;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							flag2 = false;
							bounds2 = bounds;
							num7 = num6;
							num8 = num5;
							num9 = num4;
							num10 = num3;
							num11 = num2;
							num12 = num;
							bounds = sharedMesh3.bounds;
							float x = bounds.center.x;
							float x2 = bounds.extents.x;
							float y = bounds.center.y;
							float y2 = bounds.extents.y;
							float z = bounds.center.z;
							num = bounds.extents.z;
							num2 = z;
							num3 = y2;
							num4 = y;
							num5 = x2;
							num6 = x;
						}
						flag = true;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator == null)
				{
					goto IL_82a6;
				}
				goto IL_8297;
			}
			if (enumerator != null)
			{
				ex2 = null;
				flag2 = flag;
				bounds2 = bounds;
				num7 = num6;
				num8 = num5;
				num9 = num4;
				num10 = num3;
				num11 = num2;
				num12 = num;
				goto IL_8297;
			}
			ex2 = null;
			flag2 = flag;
			bounds2 = bounds;
			num7 = num6;
			num8 = num5;
			num9 = num4;
			num10 = num3;
			num11 = num2;
			num12 = num;
			IL_82a6:
			global::System.Exception ex4;
			if (ex2 == null)
			{
				global::System.Collections.Generic.IEnumerator<global::UnityEngine.SkinnedMeshRenderer> enumerator2 = skinnedMeshRenderers.GetEnumerator();
				global::UnityEngine.Bounds bounds5 = bounds2;
				try
				{
					while (true)
					{
						result = bounds2;
						result = bounds5;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						result = bounds5;
						global::UnityEngine.SkinnedMeshRenderer current2 = enumerator2.Current;
						result = bounds5;
						result = bounds5;
						global::UnityEngine.Mesh sharedMesh4 = current2.sharedMesh;
						result = bounds5;
						if (sharedMesh4 != null)
						{
							if (flag2)
							{
								result = bounds5;
								global::UnityEngine.Mesh sharedMesh5 = current2.sharedMesh;
								result = bounds5;
								result = bounds5;
								global::UnityEngine.Bounds bounds6 = sharedMesh5.bounds;
								global::UnityEngine.Bounds bounds7 = new global::UnityEngine.Bounds
								{
									center = new global::UnityEngine.Vector3
									{
										x = ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f)) + (((!((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f) > bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : ((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) - ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) * 0.5f,
										y = ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f)) + (((!((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f) > bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : ((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) - ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) * 0.5f,
										z = ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f)) + (((!((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f) > bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : ((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) - ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) * 0.5f
									},
									extents = new global::UnityEngine.Vector3
									{
										x = (((!((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f) > bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : ((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) - ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) * 0.5f,
										y = (((!((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f) > bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : ((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) - ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) * 0.5f,
										z = (((!((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f) > bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : ((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) - ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) * 0.5f
									}
								};
								float num18 = ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f)) + (((!((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f) > bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : ((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) - ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) * 0.5f;
								float num19 = (((!((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f) > bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : ((((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f + (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) - ((!(((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f < bounds6.center.x + bounds6.extents.x)) ? (bounds6.center.x + bounds6.extents.x) : (((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8)) + (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f - (((!(num8 + num7 > bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num8 + num7)) - ((!(num7 - num8 < bounds6.center.x - bounds6.extents.x)) ? (bounds6.center.x - bounds6.extents.x) : (num7 - num8))) * 0.5f))) * 0.5f;
								float num20 = ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f)) + (((!((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f) > bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : ((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) - ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) * 0.5f;
								float num21 = (((!((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f) > bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : ((((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f + (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) - ((!(((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f < bounds6.center.y + bounds6.extents.y)) ? (bounds6.center.y + bounds6.extents.y) : (((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10)) + (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f - (((!(num10 + num9 > bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num10 + num9)) - ((!(num9 - num10 < bounds6.center.y - bounds6.extents.y)) ? (bounds6.center.y - bounds6.extents.y) : (num9 - num10))) * 0.5f))) * 0.5f;
								float num22 = ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f)) + (((!((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f) > bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : ((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) - ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) * 0.5f;
								num12 = (((!((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f) > bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : ((((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f + (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) - ((!(((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f < bounds6.center.z + bounds6.extents.z)) ? (bounds6.center.z + bounds6.extents.z) : (((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12)) + (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f - (((!(num12 + num11 > bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num12 + num11)) - ((!(num11 - num12 < bounds6.center.z - bounds6.extents.z)) ? (bounds6.center.z - bounds6.extents.z) : (num11 - num12))) * 0.5f))) * 0.5f;
								num11 = num22;
								num10 = num21;
								num9 = num20;
								num8 = num19;
								num7 = num18;
								bounds5 = bounds7;
							}
							else
							{
								result = bounds5;
								global::UnityEngine.Mesh sharedMesh6 = current2.sharedMesh;
								result = bounds5;
								result = bounds5;
								bounds5 = sharedMesh6.bounds;
								float x3 = bounds5.center.x;
								float x4 = bounds5.extents.x;
								float y3 = bounds5.center.y;
								float y4 = bounds5.extents.y;
								float z2 = bounds5.center.z;
								num12 = bounds5.extents.z;
								num11 = z2;
								num10 = y4;
								num9 = y3;
								num8 = x4;
								num7 = x3;
							}
							flag2 = true;
						}
					}
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					if (enumerator2 == null)
					{
						goto IL_101f7;
					}
					enumerator2.Dispose();
					goto IL_101f7;
				}
				if (enumerator2 != null)
				{
					ex4 = null;
					result = bounds5;
					enumerator2.Dispose();
					goto IL_101f7;
				}
				ex4 = null;
				result = bounds5;
			}
			else
			{
				throw ex2;
			}
			IL_101f7:
			if (ex4 == null)
			{
				return result;
			}
			throw ex4;
			IL_8297:
			enumerator.Dispose();
			goto IL_82a6;
		}

		public static void SetMysekaiCommonEnable(bool isEnable)
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.SetEnable(isEnable);
			}
		}

		public static void EnableGestureLayer(bool isEnable)
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.EnableGestureLayer(isEnable);
			}
		}

		public static void EnableJoyStick()
		{
			EnableJoyStick(isEnable: true);
		}

		public static void DisableJoyStick()
		{
			EnableJoyStick(isEnable: false);
		}

		public static void EnableJoyStick(bool isEnable)
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.EnableJoyStick(isEnable);
			}
		}

		public static void ForceResetJoyStick()
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.ForceResetJoyStick();
			}
		}

		private static ScreenLayerMysekaiNotice GetScreenLayerMysekaiNotice()
		{
			return global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
		}

		public static void NoticeCollectItem(string itemName, string assetBundleName, string resourceName, int getCount, bool isLimit, bool isNew, bool isRare)
		{
			GetScreenLayerMysekaiNotice()?.NoticeCollectItem(itemName, assetBundleName, resourceName, getCount, isLimit, isNew, isRare);
		}

		public static void NoticeWearOutTool(global::Sekai.ApiData.MasterMysekaiTool mysekaiTool)
		{
			GetScreenLayerMysekaiNotice()?.NoticeWearOutTool(mysekaiTool);
		}

		public static void NoticeBrokenTool(global::Sekai.ApiData.MasterMysekaiTool mysekaiTool)
		{
			GetScreenLayerMysekaiNotice()?.NoticeBrokenTool(mysekaiTool);
		}

		public static void NoticeSaveLayout()
		{
			GetScreenLayerMysekaiNotice()?.NoticeSaveLayout();
		}

		public static bool IsPlaySitePhenomenaSound(global::Sekai.MysekaiSiteType mysekaiSiteType)
		{
			if ((uint)mysekaiSiteType < 9u)
			{
				return ((240u >> (int)mysekaiSiteType) & 1) != 0;
			}
			throw new global::System.ArgumentOutOfRangeException("mysekaiSiteType", mysekaiSiteType, null);
		}

		public static void DefaultNotice(string description, string assetBundleName, string resourceName, global::uPalette.Generated.ColorEntry colorEntry, string seName = null)
		{
			GetScreenLayerMysekaiNotice()?.DefaultNotice(description, assetBundleName, resourceName, colorEntry, seName);
		}

		public static global::Sekai.MysekaiFixtureTabViewType ContentListTypeToMysekaiFixtureTabViewType(global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			if ((uint)contentListType < 23u && ((7912543u >> (int)contentListType) & 1) != 0)
			{
				return contentListType switch
				{
					global::Sekai.Mysekai.ContentList.ContentListType.OutDoor => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Road => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home_road, 
					global::Sekai.Mysekai.ContentList.ContentListType.Fence => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home_fence, 
					global::Sekai.Mysekai.ContentList.ContentListType.Floor => global::Sekai.MysekaiFixtureTabViewType.edit_layout_room_floor, 
					global::Sekai.Mysekai.ContentList.ContentListType.Wall => global::Sekai.MysekaiFixtureTabViewType.edit_layout_room_wall, 
					global::Sekai.Mysekai.ContentList.ContentListType.Preset => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Fixture => global::Sekai.MysekaiFixtureTabViewType.chest_mysekai_fixture, 
					global::Sekai.Mysekai.ContentList.ContentListType.Material => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Item => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Tool => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Collection => global::Sekai.MysekaiFixtureTabViewType.set_custom_fixture_collection, 
					global::Sekai.Mysekai.ContentList.ContentListType.Penlight => global::Sekai.MysekaiFixtureTabViewType.set_custom_fixture_penlight, 
					global::Sekai.Mysekai.ContentList.ContentListType.RecordJacket => global::Sekai.MysekaiFixtureTabViewType.set_custom_fixture_mysekai_music_record, 
					global::Sekai.Mysekai.ContentList.ContentListType.Member => global::Sekai.MysekaiFixtureTabViewType.select_canvas_card, 
					global::Sekai.Mysekai.ContentList.ContentListType.Photo => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.Honor => global::Sekai.MysekaiFixtureTabViewType.set_custom_fixture_honor, 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarFullSet => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarCostume => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.AvatarAccessory => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home, 
					global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment => global::Sekai.MysekaiFixtureTabViewType.edit_layout_home_phenomena, 
					global::Sekai.Mysekai.ContentList.ContentListType.Craft => global::Sekai.MysekaiFixtureTabViewType.craft_tool_mysekai_fixture, 
					_ => global::Sekai.MysekaiFixtureTabViewType.craft_tool_mysekai_fixture_in_term, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("contentListType", contentListType, null);
		}

		public static bool MatchContentListTypeFixtureTabViewType(string mysekaiFixtureTabViewType, global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			object obj = global::System.Enum.Parse(typeof(global::Sekai.MysekaiFixtureTabViewType), mysekaiFixtureTabViewType);
			global::Sekai.MysekaiFixtureTabViewType mysekaiFixtureTabViewType2 = ContentListTypeToMysekaiFixtureTabViewType(contentListType);
			if (obj == null)
			{
				throw new global::System.NullReferenceException();
			}
			return (global::Sekai.MysekaiFixtureTabViewType)obj == mysekaiFixtureTabViewType2;
		}

		public static string GetCharacterName(int characterUnitId)
		{
			global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterUnitId);
			if (masterGameCharacterUnit != null)
			{
				global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
				if (masterGameCharacter == null)
				{
					return string.Empty;
				}
				return masterGameCharacter.FullName;
			}
			return string.Empty;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CPlayUnlockSiteLevelCutScene_003Ed__28))]
		public static global::Cysharp.Threading.Tasks.UniTask PlayUnlockSiteLevelCutScene(global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel)
		{
			_003CPlayUnlockSiteLevelCutScene_003Ed__28 obj = new _003CPlayUnlockSiteLevelCutScene_003Ed__28
			{
				_003C_003E1__state = -1,
				unlockMysekaiSiteLevel = unlockMysekaiSiteLevel
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private static void OnUnlockSiteLevelCutSceneSkip(int siteLevel)
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			if (!(instance == null))
			{
				ISiteController site = instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
				HomeSiteController homeSiteController = ((site == null) ? null : (site as HomeSiteController));
				if (!(homeSiteController == null))
				{
					homeSiteController.UpdateObstacle(siteLevel);
				}
			}
		}

		public static void ShowHUD()
		{
			ShowHUDAsync(0f).Forget();
		}

		public static void HideHUD()
		{
			HideHUDAsync(0f).Forget();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowHUDAsync(float duration)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				await layerComponent.ShowAsync(duration);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask HideHUDAsync(float duration)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				await layerComponent.HideAsync(duration);
			}
		}

		public static void ShowMysekaiMultiplayUI()
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (layerComponent != null)
			{
				layerComponent.Show();
			}
		}

		public static void HideMysekaiMultiplayUI()
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (layerComponent != null)
			{
				layerComponent.Hide();
			}
		}

		public static void HideMysekaiOwnerProfileButton()
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (layerComponent != null)
			{
				layerComponent.ToggleOwnerProfileButtonVisibility(showsOwnerProfileButton: false);
			}
		}

		public static bool IsPhotoShotMode()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.ExistsInstance)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.PhotoShot;
			}
			return false;
		}

		public static void ShowSimpleMessageDialog(string titleKey, string messageKey, global::System.Action callback)
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, titleKey, messageKey, null, callback, global::Sekai.DisplayLayerType.Layer_Overlay);
		}

		public static void TransitionToOutGame()
		{
			SceneMysekai.BootData = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsForceAllReloadOnlyMysekai = false;
				global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
			});
		}

		public static void TransitionToTitle()
		{
			SceneMysekai.BootData = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.Title);
			});
		}

		public static global::Sekai.GameCharacterUnitId GetFirstMatchCharacterUnitId(int characterGroupId)
		{
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(characterGroupId);
			int num;
			if (mysekaiGameCharacterUnitGroup == null)
			{
				num = 0;
			}
			else
			{
				num = mysekaiGameCharacterUnitGroup.gameCharacterUnitId1;
				if (num != 0)
				{
					return (global::Sekai.GameCharacterUnitId)num;
				}
				num = mysekaiGameCharacterUnitGroup.gameCharacterUnitId2;
				if (num != 0)
				{
					return (global::Sekai.GameCharacterUnitId)num;
				}
				num = mysekaiGameCharacterUnitGroup.gameCharacterUnitId3;
				if (num != 0)
				{
					return (global::Sekai.GameCharacterUnitId)num;
				}
				num = mysekaiGameCharacterUnitGroup.gameCharacterUnitId4;
				if (num != 0)
				{
					return (global::Sekai.GameCharacterUnitId)num;
				}
				num = mysekaiGameCharacterUnitGroup.gameCharacterUnitId5;
			}
			return (global::Sekai.GameCharacterUnitId)num;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42))]
		public static global::System.Collections.Generic.IEnumerable<int> GetCharacterUnitIdsFromCharacterGroupId(int characterGroupId)
		{
			_003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42 obj = new _003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42(-2);
			obj._003C_003E3__characterGroupId = characterGroupId;
			return obj;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetFixtureTagIdsFromTagGroupId_003Ed__43))]
		public static global::System.Collections.Generic.IEnumerable<int> GetFixtureTagIdsFromTagGroupId(int tagGroupId)
		{
			_003CGetFixtureTagIdsFromTagGroupId_003Ed__43 obj = new _003CGetFixtureTagIdsFromTagGroupId_003Ed__43(-2);
			obj._003C_003E3__tagGroupId = tagGroupId;
			return obj;
		}

		public static global::System.Collections.Generic.IEnumerable<int> GetCharacterUnitIdsFromCharacterGroupIds(global::System.Collections.Generic.ICollection<int> groupIds)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (int groupId in groupIds)
			{
				list.AddRange(GetCharacterUnitIdsFromCharacterGroupId(groupId).ToList());
			}
			return list.Distinct();
		}

		public static bool HasMysekaiColorfulPass()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiColorfulPass != null)
			{
				long expiredAt = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiColorfulPass.expiredAt;
				return global::Sekai.TimeUtility.GetCurrentTimestamp() < expiredAt;
			}
			return false;
		}

		public static global::System.TimeSpan GetRemainingTimeValidMysekaiColorfulPass()
		{
			global::System.TimeSpan timeSpan;
			if (HasMysekaiColorfulPass())
			{
				timeSpan = global::Sekai.TimeUtility.TimestampToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiColorfulPass.expiredAt) - global::Sekai.TimeUtility.GetCurrentTime();
				if (timeSpan < global::System.TimeSpan.Zero)
				{
					timeSpan = global::System.TimeSpan.Zero;
				}
			}
			else
			{
				timeSpan = global::System.TimeSpan.Zero;
			}
			return timeSpan;
		}

		public static global::System.Collections.Generic.IEnumerable<int> GetFixtureTagIdsFromTagGroupIds(global::System.Collections.Generic.ICollection<int> groupIds)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (int groupId in groupIds)
			{
				list.AddRange(GetFixtureTagIdsFromTagGroupId(groupId).ToList());
			}
			return list.Distinct();
		}

		public static string GetOriginAnimationName(string animationName)
		{
			return animationName.Substring(animationName.Length + -2, 2) switch
			{
				"_L" => animationName.Substring(0, animationName.Length + -2), 
				"_E" => animationName.Substring(0, animationName.Length + -2), 
				"_O" => animationName.Substring(0, animationName.Length + -2), 
				"_S" => animationName.Substring(0, animationName.Length + -2), 
				_ => string.Empty, 
			};
		}

		public static (bool isEnable, string iconName) GetPlayerHUDIconName(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType lobbyStatus)
		{
			string item;
			bool item2;
			(bool, string) tuple;
			if ((uint)lobbyStatus <= 20u)
			{
				switch (lobbyStatus)
				{
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Sketch:
					item = "icon_action_sketch_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GoHomeSite:
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.LeaveMysekai:
					item = "icon_exit_room_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenSecretShop:
					item = "icon_action_secretshop_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenAvatarDressUp:
					item = "icon_action_avatardressup_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenOtherMysekai:
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiCompetition:
					item = "icon_action_visit_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.ChangeActionTarget:
					item = "btn_selectchange_h80_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiConvert:
					item = "icon_action_convert_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiBGMSelect:
					item = "icon_action_bgm_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiInfo:
					item = "icon_action_mysekaiinformation_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenCraftTool:
					item = "icon_action_crafttool_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GateEdit:
					item = "icon_action_gate_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenChest:
					item = "icon_action_chest_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Edit:
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.PhotoShot:
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Invitation:
					item = string.Empty;
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GimmickFixture:
					item = "icon_action_gimmick_wh";
					goto IL_01e0;
				case global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk:
					{
						item = "icon_action_talk_wh";
						goto IL_01e0;
					}
					IL_01e0:
					item2 = true;
					tuple = default;
					return (isEnable: item2, iconName: item);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"想定しないPlayerStatusIconType届きました({lobbyStatus})");
			}
			item = string.Empty;
			item2 = false;
			tuple = default;
			return (isEnable: item2, iconName: item);
		}

		public static global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType ConvertActionButtonTypeToStatusIconType(PlayerActionButtonType actionButtonType)
		{
			if ((uint)(actionButtonType + -1) < 24u && ((16216055u >> (int)(actionButtonType + -1)) & 1) != 0)
			{
				return (actionButtonType + -1 == PlayerActionButtonType.None) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk : ((actionButtonType + -1 == PlayerActionButtonType.Talk) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GimmickFixture : ((actionButtonType + -1 != PlayerActionButtonType.GimmickFixture) ? ((actionButtonType + -1 == PlayerActionButtonType.TimelineFixture) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk : ((actionButtonType + -1 != (PlayerActionButtonType)4) ? ((actionButtonType + -1 == PlayerActionButtonType.HouseEntry) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenChest : ((actionButtonType + -1 == PlayerActionButtonType.OpenChest) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GateEdit : ((actionButtonType + -1 == PlayerActionButtonType.GateEdit) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenCraftTool : ((actionButtonType + -1 == PlayerActionButtonType.OpenCraftTool) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiInfo : ((actionButtonType + -1 == PlayerActionButtonType.OpenMysekaiInfo) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiBGMSelect : ((actionButtonType + -1 == PlayerActionButtonType.OpenMysekaiBGMSelect) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiConvert : ((actionButtonType + -1 == PlayerActionButtonType.OpenMysekaiConvert) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.ChangeActionTarget : ((actionButtonType + -1 == PlayerActionButtonType.ChangeActionTarget) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk : ((actionButtonType + -1 == (PlayerActionButtonType)13) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenOtherMysekai : ((actionButtonType + -1 == PlayerActionButtonType.OpenOtherMysekai) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenAvatarDressUp : ((actionButtonType + -1 == PlayerActionButtonType.OpenAvatarDressUp) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk : ((actionButtonType + -1 == PlayerActionButtonType.Dash) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenSecretShop : ((actionButtonType + -1 == PlayerActionButtonType.OpenSecretShop) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GoHomeSite : ((actionButtonType + -1 == PlayerActionButtonType.GoHomeSite) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.LeaveMysekai : ((actionButtonType + -1 == PlayerActionButtonType.LeaveMysekai) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Talk : ((actionButtonType + -1 != PlayerActionButtonType.Sketch) ? ((actionButtonType + -1 != PlayerActionButtonType.Delivery) ? ((actionButtonType + -1 != PlayerActionButtonType.BirthdayCutScene) ? global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiCompetition : global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.GateEdit) : global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None) : global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None)))))))))))))))) : global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None)) : global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None));
			}
			global::CP.LogUtility.LogError($"想定しないPlayerActionButtonType届きました({actionButtonType})");
			throw new global::System.ArgumentOutOfRangeException($"想定しないPlayerActionButtonType届きました({actionButtonType})");
		}

		public static global::System.DateTime GetWeeklyRefreshDateTime()
		{
			if (global::System.Enum.TryParse<global::System.DayOfWeek>(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("mysekai_weekly_reference"), ignoreCase: true, out var result))
			{
				return global::Sekai.TimeUtility.GetNextWeekFirst(refreshHour: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_refresh_hour"), refreshDayOfWeek: result);
			}
			return default;
		}

		public static global::System.DayOfWeek GetWeeklyRefreshDayOfWeek()
		{
			global::System.DayOfWeek result;
			return global::System.Enum.TryParse<global::System.DayOfWeek>(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("mysekai_weekly_reference"), ignoreCase: true, out result) ? result : global::System.DayOfWeek.Sunday;
		}

		public static bool HasCrossedWeeklyRefresh(long targetAt)
		{
			return global::Sekai.TimeUtility.HasCrossedWeeklyRefresh(targetAt, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_refresh_hour"), GetWeeklyRefreshDayOfWeek());
		}

		public static bool HasCrossedMonthlyRefresh(long targetAt)
		{
			return global::Sekai.TimeUtility.HasCrossedMonthlyRefresh(targetAt, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("mysekai_refresh_hour"));
		}

		public static int GetMysekaiRank()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata != null)
				{
					if (MysekaiMultiplayController.IsVisiting())
					{
						return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiRank;
					}
					return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;
				}
				global::CP.LogUtility.LogError("UserDataManager.Instance.UserMysekaiGamedataが存在しないため、MysekaiRankを取得できませんでした。代わりにマイセカイランク1をリターンします");
				return 1;
			}
			global::CP.LogUtility.LogError("UserDataManager.Instanceが存在しないため、MysekaiRankを取得できませんでした。代わりにマイセカイランク1をリターンします");
			return 1;
		}

		public static int GetMysekaiRank(int totalExp)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRanks.OrderByDescending((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank).FirstOrDefault((global::Sekai.ApiData.MasterMysekaiRank x) => x.totalExp <= totalExp)?.mysekaiRank ?? 0;
		}

		public static int GetMaxMysekaiRank()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRanks.OrderByDescending((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank).FirstOrDefault()?.mysekaiRank ?? 0;
		}

		public static global::Sekai.ApiData.MasterMysekaiRank GetMasterMysekaiRank(int rank)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRank(rank);
		}

		public static int GetMysekaiSiteLevel(int siteId)
		{
			int mysekaiRank = GetMysekaiRank();
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(siteId, mysekaiRank)?.level ?? 0;
		}

		public static int GetMysekaiSiteUnlockedLevel(int siteId, global::Sekai.MysekaiSiteType siteType)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(MysekaiTopicEnum.SiteExpansion);
				if ((uint)siteType > 1u)
				{
					return GetMysekaiSiteLevel(siteId);
				}
				if (!flag)
				{
					return GetMysekaiSiteLevel(siteId);
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetSiteUnlockedLevel(siteId);
			}
			return GetMysekaiSiteLevel(siteId);
		}

		public static int GetMysekaiSiteUnlockLevel(int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteLevels(siteId).First();
			if (masterMysekaiSiteLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankReleaseByMysekaiLvId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleaseByMysekaiLvId(masterMysekaiSiteLevel.id);
				if (masterMysekaiRankReleaseByMysekaiLvId != null)
				{
					return masterMysekaiRankReleaseByMysekaiLvId.mysekaiRank;
				}
				global::CP.LogUtility.LogError($"指定されたサイトID({siteId})に対応するサイト解放マスタは存在しませんでした");
				return -1;
			}
			global::CP.LogUtility.LogError($"指定されたサイトID({siteId})に対応するサイトレベルマスタは存在しませんでした");
			return -1;
		}

		public static bool IsMysekaiGateActivateTime()
		{
			global::System.DateTime currentTime = global::Sekai.TimeUtility.GetCurrentTime();
			int hour = currentTime.Hour;
			int totalMinute = currentTime.Minute + hour * 60;
			global::System.DateTime lastVisitAt = MysekaiUserDataUtility.LastVisitAt;
			int hour2 = lastVisitAt.Hour;
			int leaveAtTotalMinute = lastVisitAt.Minute + hour2 * 60;
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateRefreshSchedules()?.Any((global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule schedule) => IsWithinSchedule(totalMinute, leaveAtTotalMinute, schedule)) ?? false;
		}

		private static bool IsWithinSchedule(int currentMinute, int leaveAtMinute, global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule schedule)
		{
			int fromHour = schedule.fromHour;
			int fromMinute = schedule.fromMinute;
			int toHour = schedule.toHour;
			int toMinute = schedule.toMinute;
			int num = toMinute + toHour * 60;
			if (fromMinute + fromHour * 60 != num && fromMinute + fromHour * 60 <= currentMinute)
			{
				int num2 = num + 1440;
				if (((num >= fromMinute + fromHour * 60) ? num : num2) > currentMinute)
				{
					return fromMinute + fromHour * 60 <= leaveAtMinute && ((num >= fromMinute + fromHour * 60) ? num : num2) > leaveAtMinute;
				}
			}
			return fromMinute + fromHour * 60 == toMinute + toHour * 60;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecuteGetModuleMaintenance(global::System.Action maintenanceMysekaiAction, global::System.Action maintenanceMysekaiMultiAction, global::System.Action onError = null, bool throughMultiMaintenance = false)
		{
			bool hasMaintenanceMysekai = false;
			global::Sekai.APICoreParam param = global::CP.API.APIUtility.ExecuteGetModuleMaintenance(global::Sekai.MenuScreenType.MysekaiHome, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ModuleMaintenanceResponse> apiCore) =>
			{
				if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					if (apiCore.Response.isOngoing)
					{
						maintenanceMysekaiAction?.Invoke();
						hasMaintenanceMysekai = true;
					}
				}
				else
				{
					onError?.Invoke();
				}
			}, global::Sekai.APICoreParam.AfterErrorDetectionType.Through);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(param.ApiID));
			if (hasMaintenanceMysekai || throughMultiMaintenance)
			{
				return;
			}
			param = global::CP.API.APIUtility.ExecuteGetModuleMaintenance(global::Sekai.MenuScreenType.MysekaiMultiplayUI, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ModuleMaintenanceResponse> apiCore) =>
			{
				global::System.Action action;
				if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					if (!apiCore.Response.isOngoing)
					{
						return;
					}
					action = maintenanceMysekaiMultiAction;
					if (action == null)
					{
						return;
					}
				}
				else
				{
					action = onError;
					if (action == null)
					{
						return;
					}
				}
				action();
			}, global::Sekai.APICoreParam.AfterErrorDetectionType.Through);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(param.ApiID));
		}

		public static async global::Cysharp.Threading.Tasks.UniTask JoinSelectModelRoom(int exhibitionId, global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::System.Action onMaintenanceCallback = null)
		{
			bool hasMaintenanceMysekai = false;
			await ExecuteGetModuleMaintenance(() =>
			{
				global::Sekai.ScreenManager.Instance.ShowModuleMaintenanceDialog();
				hasMaintenanceMysekai = true;
			}, null);
			if (hasMaintenanceMysekai)
			{
				onMaintenanceCallback?.Invoke();
				return;
			}
			SetEnableTapScreen(enable: false);
			LoginHelper loginHelper = new LoginHelper();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != global::Sekai.SceneManager.Scene.Mysekai)
			{
				await loginHelper.Execute();
			}
			SceneMysekai.BootData = new global::Sekai.MysekaiBootData(null, null, null, global::Sekai.MenuScreenType.MysekaiHome, global::Sekai.MysekaiSiteType.home_site, GameStateType.Normal, isOfflineMode: true, global::Sekai.MysekaiVisitType.id_search, isRefreshed: false, hasReturnedFromOtherRoom: false, exhibitionId);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
			{
				global::System.Action action2 = default;
				global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = null;
					global::System.Action action = action2;
					int num = exhibitionId;
					global::System.Action onMatchingSuccess2 = onMatchingSuccess;
					if (action == null)
					{
						action = (action2 = () =>
						{
							SetEnableTapScreen(enable: true);
							onMatchingFailed?.Invoke();
						});
					}
					StartSelectRoomMatching(num, onMatchingSuccess2, action, () =>
					{
						SetEnableTapScreen(enable: true);
					}, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo, showsCancelButton: false, "MSG_MYSEKAI_MATCHING_MODEL_ROOM_DESCRIPTION");
				};
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Disconnect();
				}
			}
			else
			{
				StartSelectRoomMatching(exhibitionId, onMatchingSuccess, () =>
				{
					SetEnableTapScreen(enable: true);
					onMatchingFailed?.Invoke();
				}, () =>
				{
					SetEnableTapScreen(enable: true);
				}, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo, showsCancelButton: true, "MSG_MYSEKAI_MATCHING_MODEL_ROOM_DESCRIPTION");
			}
		}

		

		private static async global::Cysharp.Threading.Tasks.UniTask<bool> IsMaintenanceMysekaiAsync()
		{
			bool result = false;
			await ExecuteGetModuleMaintenance(() =>
			{
				result = true;
			}, null);
			return result;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<bool> TryDisconnectRoomAsync()
		{
			bool result;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.ExistsInstance)
			{
				bool isDisconnected = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = null;
					isDisconnected = true;
				};
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
				{
					isDisconnected = true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Disconnect();
				}
				global::System.Threading.CancellationToken timeOutToken = new global::Cysharp.Threading.Tasks.TimeoutController().Timeout(global::System.TimeSpan.FromSeconds(10.0));
				while (!isDisconnected)
				{
					try
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield(timeOutToken);
					}
					catch (global::System.Exception)
					{
						result = false;
						return result;
					}
				}
			}
			result = true;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask JoinSelectMysekai(long userId, global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode mode, global::Sekai.MysekaiVisitType mysekaiVisitType, bool homeToMysekai = false, global::System.Action onMaintenanceCallback = null, global::System.Action onMatchingCancelled = null)
		{
			bool hasMaintenanceMysekai = false;
			await ExecuteGetModuleMaintenance(() =>
			{
				global::Sekai.ScreenManager.Instance.ShowModuleMaintenanceDialog();
				hasMaintenanceMysekai = true;
			}, () =>
			{
				mode = global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo;
			}, () =>
			{
				SetEnableTapScreen(enable: true);
				onMatchingFailed?.Invoke();
			});
			if (hasMaintenanceMysekai)
			{
				onMaintenanceCallback?.Invoke();
				return;
			}
			SetEnableTapScreen(enable: false);
			bool isPrologue = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata == null;
			LoginHelper loginHelper = new LoginHelper();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId == userId)
			{
				global::Sekai.ApiData.UserMysekaiResponse result = await loginHelper.Execute();
				if (loginHelper.CurrentStatus == LoginHelper.ExecuteStatus.Error)
				{
					global::CP.LogUtility.LogError("マイセカイのログインに失敗しました");
					SetEnableTapScreen(enable: true);
					return;
				}
				global::Sekai.ApiData.UserMysekaiResponse userMysekaiResponse = result;
				if (userMysekaiResponse == null)
				{
					global::CP.LogUtility.LogError("マイセカイのログインAPIレスポンスが空です");
					SetEnableTapScreen(enable: true);
					return;
				}
				if (!(await ConfirmExpireSiteHousingPresetExtendSlotProcessAsync(userMysekaiResponse.isExpireMysekaiSiteHousingPresetExtendSlot)))
				{
					SetEnableTapScreen(enable: true);
					return;
				}
				bool hasReturnedFromOtherRoom = !homeToMysekai && MysekaiMultiplayController.IsVisiting();
				global::Sekai.ApiData.UserMysekaiResponse userMysekaiResponse2 = result;
				global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse userMysekaiGateCharacterVisit = userMysekaiResponse2.userMysekaiGateCharacterVisit;
				SceneMysekai.BootData = new global::Sekai.MysekaiBootData(isRefreshed: userMysekaiResponse2.isRefreshed, userMysekaiGate: userMysekaiGateCharacterVisit.userMysekaiGate, userMysekaiGateCharacters: userMysekaiGateCharacterVisit.userMysekaiGateCharacters, talkIds: userMysekaiGateCharacterVisit.mysekaiCharacterTalkWithReadHistories, screenType: global::Sekai.MenuScreenType.MysekaiHome, siteType: global::Sekai.MysekaiSiteType.home_site, gameStateType: GameStateType.Normal, isOfflineMode: mode == global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo, visitType: mysekaiVisitType, hasReturnedFromOtherRoom: hasReturnedFromOtherRoom);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.AddTopicIfNeeded(result);
				if (result.HasUnreadBanInfo)
				{
					
					
				}
				if (result.HasMysekaiHousingCompetitionReviewed)
				{
					
					
				}
				if (result.HasMysekaiHousingCompetitionBackNumberNewArrival)
				{
					global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber latestMysekaiHousingCompetitionBackNumber = result.GetLatestMysekaiHousingCompetitionBackNumber();
					
					
				}
			}
			else
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != global::Sekai.SceneManager.Scene.Mysekai)
				{
					await loginHelper.Execute();
				}
				SceneMysekai.BootData = new global::Sekai.MysekaiBootData(null, null, null, global::Sekai.MenuScreenType.MysekaiHome, global::Sekai.MysekaiSiteType.home_site, GameStateType.Normal, isOfflineMode: false, mysekaiVisitType);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiOwnerIdWhenEnabled)
				{
					mode = global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo;
					global::Sekai.MysekaiBootData bootData = SceneMysekai.BootData;
					bootData.IsOfflineMode = true;
					bootData.EnabledMysekaiOwnerId = userId;
				}
			}
			if (MysekaiTutorialManager.IsTutorial)
			{
				mode = global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo;
				SceneMysekai.BootData.HasReturnedFromOtherRoom = false;
				if (isPrologue)
				{
					await ShowTutorialStory(global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject);
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_PROLOGUE, isPrologue);
				}
			}
			long userId2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId;
			string waitingDialogKey;
			if (MysekaiMultiplayController.IsVisiting())
			{
				waitingDialogKey = ((userId2 != userId) ? "MSG_MOVE_TO_OTHER_MYSEKAI" : "MSG_RETURN_TO_PLAYER_MYSEKAI");
			}
			else
			{
				waitingDialogKey = "MSG_MYSEKAI_MATCHING_NOW_DESCRIPTION";
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
			{
				global::System.Action action2 = default;
				global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = null;
					global::System.Action action = action2;
					long userId3 = userId;
					global::System.Action onMatchingSuccess2 = onMatchingSuccess;
					if (action == null)
					{
						action = (action2 = () =>
						{
							SetEnableTapScreen(enable: true);
							onMatchingFailed?.Invoke();
						});
					}
					StartSelectRoomMatching(userId3, onMatchingSuccess2, action, () =>
					{
						SetEnableTapScreen(enable: true);
						onMatchingCancelled?.Invoke();
					}, mode, showsCancelButton: false, waitingDialogKey);
				};
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Disconnect();
				}
			}
			else
			{
				StartSelectRoomMatching(userId, onMatchingSuccess, () =>
				{
					SetEnableTapScreen(enable: true);
					onMatchingFailed?.Invoke();
				}, () =>
				{
					SetEnableTapScreen(enable: true);
					onMatchingCancelled?.Invoke();
				}, mode, showsCancelButton: true, waitingDialogKey);
			}
		}

		private static void SetEnableTapScreen(bool enable)
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::UnityEngine.GameObject gameObject = global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject;
			if (enable)
			{
				instance.EnableTapScreen(gameObject, global::Sekai.DisplayLayerType.Layer_Header);
				global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject, global::Sekai.DisplayLayerType.Layer_BG);
				global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject, global::Sekai.DisplayLayerType.Layer_UI);
			}
			else
			{
				instance.DisableTapScreen(gameObject, global::Sekai.DisplayLayerType.Layer_Header);
				global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject, global::Sekai.DisplayLayerType.Layer_UI);
				global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.gameObject, global::Sekai.DisplayLayerType.Layer_BG);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<bool> ConfirmExpireSiteHousingPresetExtendSlotProcessAsync(bool isExpireMysekaiSiteHousingPresetExtendSlot)
		{
			bool result2;
			if (isExpireMysekaiSiteHousingPresetExtendSlot)
			{
				bool result = false;
				global::Sekai.ScreenManager.Instance.ShowDialog<MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog>(global::Sekai.DialogType.MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog).Setup((bool isConfirmed) =>
				{
					result = isConfirmed;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::Sekai.ScreenManager.Instance.IsActiveDialog<MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog>());
				result2 = result;
			}
			else
			{
				result2 = true;
			}
			return result2;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ShowTutorialStory(global::UnityEngine.GameObject commandObj)
		{
			bool isFinish = false;
			global::Sekai.ScreenManager.Instance.DisableTapScreen(commandObj);
			global::Sekai.UIUtility.PlayLiveTransition(global::Sekai.LiveTransitioner.TransitionType.VirtualArea, () =>
			{
				
				
				
				
				
				
				global::Sekai.LiveTransitioner.Instance.Finish();
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(commandObj);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask JoinRandomMysekai(global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode mode)
		{
			bool hasMaintenanceMysekai = false;
			await ExecuteGetModuleMaintenance(() =>
			{
				global::Sekai.ScreenManager.Instance.ShowModuleMaintenanceDialog();
				hasMaintenanceMysekai = true;
			}, () =>
			{
				global::Sekai.ScreenManager.Instance.ShowModuleMaintenanceDialog();
				hasMaintenanceMysekai = true;
			});
			if (hasMaintenanceMysekai)
			{
				return;
			}
			SceneMysekai.BootData = new global::Sekai.MysekaiBootData(null, null, null, global::Sekai.MenuScreenType.MysekaiHome, global::Sekai.MysekaiSiteType.home_site, GameStateType.Normal, isOfflineMode: false, global::Sekai.MysekaiVisitType.random);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.OnDisconnected = null;
					StartRandomRoomMatching(onMatchingSuccess, onMatchingFailed, mode, showsCancelButton: false);
				};
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Disconnect();
				}
			}
			else
			{
				StartRandomRoomMatching(onMatchingSuccess, onMatchingFailed, mode, showsCancelButton: true);
			}
		}

		public static void ShowJoinOtherPlayerMysekaiVisitDialog(long userId, string userName, global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::Sekai.MysekaiVisitType mysekaiVisitType)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, null, "WORD_OK", "WORD_CANCEL", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsForceAllReloadOnlyMysekai = false;
				JoinSelectMysekai(userId, onMatchingSuccess, onMatchingFailed, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Multi, mysekaiVisitType).Forget();
			}, null).SetMessageBodyText(string.Format(global::Sekai.WordingManager.Get("MSG_CONFIRME_OTHER_PLAYER_MYSEKAI_VISIT"), userName));
		}

		public static void ShowJoinRandomMysekaiVisitDialog(global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_CONFIRM_RANDOM_VISIT", "WORD_OK", "WORD_CANCEL", () =>
			{
				JoinRandomMysekai(onMatchingSuccess, onMatchingFailed, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Multi);
			}, null);
		}

		private static void StartSelectRoomMatching(long userId, global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::System.Action onCanceled, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode mode, bool showsCancelButton, string waitingDialogKey = "MSG_MYSEKAI_MATCHING_NOW_DESCRIPTION")
		{
			global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer organizer = new global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer();
			global::Sekai.ConnectingSubWindowDialog dialog = global::Sekai.ConnectingSubWindowDialog.Create(global::Sekai.WordingManager.Get(waitingDialogKey));
			global::Sekai.ConnectingSubWindowDialog connectingSubWindowDialog = dialog;
			bool isUserCancelled = false;
			connectingSubWindowDialog.Setup((!showsCancelButton) ? null : ((global::System.Action)(() =>
			{
				global::Sekai.ConnectingSubWindowDialog connectingSubWindowDialog2 = dialog;
				isUserCancelled = true;
				if (connectingSubWindowDialog2 != null)
				{
					dialog.Close();
					dialog = null;
				}
				bool flag = organizer.CancelMatching();
				onCanceled();
			})));
			organizer.StartSelectRoomMatching(userId, () =>
			{
				if (dialog != null)
				{
					dialog.Close();
					dialog = null;
				}
				if (isUserCancelled)
				{
					organizer.Disconnect();
				}
				else
				{
					OnJoinComplete(onMatchingSuccess).Forget();
				}
			}, () =>
			{
				if (dialog != null)
				{
					dialog.Close();
					dialog = null;
				}
				if (!isUserCancelled)
				{
					onMatchingFailed?.Invoke();
				}
			}, mode);
		}

		private static async global::Cysharp.Threading.Tasks.UniTaskVoid OnJoinComplete(global::System.Action onMatchingSuccess)
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "マイセカイのマッチング完了.");
			onMatchingSuccess?.Invoke();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(MysekaiConstants.WARP_DELAY_TIME));
			global::Sekai.LiveTransitioner.TransitionType type;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ContainsTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_PROLOGUE))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_PROLOGUE);
				type = global::Sekai.LiveTransitioner.TransitionType.ForceWhite;
			}
			else
			{
				type = global::Sekai.LiveTransitioner.TransitionType.Live;
			}
			global::Sekai.UIUtility.PlayLiveTransition(type, () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.Mysekai);
			}, "SE_AREA_TRANSITION_SEKAI", showsLoading: true, 300f);
		}

		private static void StartRandomRoomMatching(global::System.Action onMatchingSuccess, global::System.Action onMatchingFailed, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode mode, bool showsCancelButton)
		{
			global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode mode2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasUserMysekaiReleaseElement(global::Sekai.MysekaiReleaseElementType.mysekai_random_visit))
			{
				mode2 = mode;
			}
			else
			{
				SceneMysekai.BootData = new global::Sekai.MysekaiBootData(null, null, null, global::Sekai.MenuScreenType.MysekaiHome, global::Sekai.MysekaiSiteType.home_site, GameStateType.Normal, isOfflineMode: true, global::Sekai.MysekaiVisitType.random);
				mode2 = global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Solo;
			}
			global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer organizer = new global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer();
			global::Sekai.ConnectingSubWindowDialog dialog = global::Sekai.ConnectingSubWindowDialog.Create(global::Sekai.WordingManager.Get("MSG_MYSEKAI_MATCHING_NOW_DESCRIPTION"));
			dialog.Setup((!showsCancelButton) ? null : ((global::System.Action)(() =>
			{
				if (dialog != null)
				{
					dialog.Close();
					dialog = null;
				}
				organizer.CancelMatching();
			})));
			organizer.StartRandomRoomMatching(() =>
			{
				if (dialog != null)
				{
					dialog.Close();
					dialog = null;
				}
				OnJoinComplete(onMatchingSuccess).Forget();
			}, () =>
			{
				if (dialog != null)
				{
					dialog.Close();
					dialog = null;
				}
				onMatchingFailed?.Invoke();
			}, mode2);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ChangeSiteProcessAsync(global::Sekai.MysekaiSiteType nextSiteType, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onPlayAnimationAsync, global::System.Threading.CancellationToken token, UnityEngine.Object commandObject)
		{
			if (nextSiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
			{
				return;
			}
			try
			{
				global::Sekai.ScreenManager.Instance.DisableTapScreen(commandObject);
				await ChangeSite(nextSiteType, onPlayAnimationAsync, token);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			finally
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(commandObject);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ChangeSite(global::Sekai.MysekaiSiteType nextSiteType, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onPlayAnimationAsync, global::System.Threading.CancellationToken token)
		{
			global::Sekai.MenuScreenType[] siteChangeRemoveScreenTypes = SiteChangeRemoveScreenTypes;
			if (siteChangeRemoveScreenTypes.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::Sekai.MenuScreenType screenType = siteChangeRemoveScreenTypes[(nint)num];
					if (global::Sekai.ScreenManager.Instance.IsExistInScreenMap(screenType) && global::Sekai.ScreenManager.Instance.IsActiveScreen(screenType))
					{
						global::Sekai.ScreenManager.Instance.RemoveScreen(screenType);
					}
					if (num + 1L >= siteChangeRemoveScreenTypes.Length)
					{
						break;
					}
					num++;
				}
			}
			try
			{
				if (onPlayAnimationAsync != null)
				{
					await onPlayAnimationAsync();
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.HarvestPlayerPresenter.HidePlayerToolModel();
				PublishMoveMapEvent(nextSiteType);
			}
		}

		private static void PublishMoveMapEvent(global::Sekai.MysekaiSiteType nextSiteType)
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(nextSiteType);
			if (masterMysekaiSite != null)
			{
				if ((uint)currentSiteType <= 8u)
				{
					global::Sekai.Mysekai.Event.ChangeSiteEventData eventData;
					if ((((1 << (int)currentSiteType) & 1) | (int)((((uint)(1 << (int)currentSiteType) >> 4) & 0x1F) << 4)) != 0)
					{
						eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(nextPhenomenaId: (masterMysekaiSite.SiteCategory != global::Sekai.MysekaiSiteCategory.delivery) ? SiteEnvironmentUtility.GetSiteEnvironment(masterMysekaiSite.id).id : global::Sekai.ClientConfig.Mysekai.DeliveryPhenomenaId, nextSiteId: masterMysekaiSite.id);
					}
					else
					{
						int id = masterMysekaiSite.id;
						eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(nextEvent: new global::Sekai.Mysekai.Event.ChangeSiteEventData(id, SiteEnvironmentUtility.GetSiteEnvironment(id).id), nextType: global::Sekai.MysekaiSiteType.home_site, nextPhenomenaId: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId);
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSite, eventData);
					return;
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			throw new global::System.Exception($"サイトが見つからなかったため、エリア間移動のイベント発火が行われませんでした nextSiteType={nextSiteType}, currentSiteType={currentSiteType}");
		}

		public static void OnUpdateGateModel()
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			FixtureController fixtureController = site.SiteView.Fixtures.FirstOrDefault((FixtureController x) => MysekaiFixtureUtility.IsGateFixture(x.FixtureId));
			if (fixtureController != null)
			{
				UpdateGateModelAsync(site, fixtureController).Forget();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask UpdateGateModelAsync(ISiteController homeSite, FixtureController currentFixtureController)
		{
			RemovePutData(homeSite, currentFixtureController);
			MysekaiSiteView siteView = homeSite.SiteView;
			FixtureController fixtureController = await siteView.UpdateFixture(currentFixtureController, currentFixtureController.FixtureId, currentFixtureController.ColorId, MysekaiLayoutType.floor);
			homeSite.SiteModel.AddTileData(MysekaiLayoutType.floor, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
		}

		private static void RemovePutData(ISiteController homeSite, FixtureController target)
		{
			if (homeSite.SiteModel.GetGridData(MysekaiLayoutType.floor).FixtureUIDList.Contains(target.UId))
			{
				homeSite.SiteModel.RemoveTileData(MysekaiLayoutType.floor, target.UId);
			}
		}

		public static bool IsDropMaterialSite(int resourceId, string resourceType, global::Sekai.ApiData.MasterMysekaiSite site)
		{
			if (site != null)
			{
				global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId);
				if (masterMysekaiMaterial == null)
				{
					return false;
				}
				if (!masterMysekaiMaterial.mysekaiSiteIds.Contains(site.id))
				{
					return false;
				}
				if (masterMysekaiMaterial.mysekaiPhenomenaGroupId != 0)
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup> mysekaiPhenomenaGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomenaGroup(masterMysekaiMaterial.mysekaiPhenomenaGroupId);
					global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (mysekaiPhenomenaGroup == null)
					{
						return false;
					}
					int todayMysekaiPhenomenaId = instance.TodayMysekaiPhenomenaId;
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>.Enumerator enumerator = mysekaiPhenomenaGroup.GetEnumerator();
					bool flag;
					int num;
					while (true)
					{
						try
						{
							flag = enumerator.MoveNext();
							if (flag)
							{
								if (enumerator.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_01e4;
							}
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								flag = false;
								num = 0;
								break;
							}
							throw;
						}
						num = 10;
						IL_0232:
						enumerator.Dispose();
						break;
						IL_01e4:
						if (enumerator.Current.mysekaiPhenomenaId != todayMysekaiPhenomenaId)
						{
							continue;
						}
						num = 9;
						goto IL_0232;
					}
					return flag && num == 9;
				}
				return true;
			}
			return false;
		}

		public static bool IsPlayVoice()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return true;
			}
			return global::Sekai.ApplicationLocalSettings.LoadFromStorage().IsMysekaiVoice;
		}

		public static void ShowVoiceDownloadDialog()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(global::Sekai.AssetBundleCategory.MysekaiVoice.ToString());
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(list);
			double num2 = global::System.Math.Round(global::System.Math.Ceiling((double)global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.AdditionalDownloadConfirmDialog>(global::Sekai.DialogType.AdditionalDownloadConfirmDialog, () =>
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				applicationLocalSettings.IsMysekaiVoice = true;
				global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.Title);
			}, null).Setup(num2.ToString(), "MSG_DOWNLOAD_CONFIRM_SIZE");
		}

		public static bool IsAllowedToChangeDashMode()
		{
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(currentSiteId);
			if (masterMysekaiSite == null)
			{
				return false;
			}
			return masterMysekaiSite.SiteCategory != global::Sekai.MysekaiSiteCategory.housing_room;
		}

		public static float GetRotateTime(NPCAvatarPresenter npc, global::UnityEngine.Vector3 targetVector)
		{
			global::UnityEngine.Vector3 forward = npc.GetViewTransform().forward;
			global::UnityEngine.Vector3 position = npc.Position;
			return global::System.Math.Abs(global::UnityEngine.Vector3.SignedAngle(axis: global::UnityEngine.Vector3.up, from: forward, to: new global::UnityEngine.Vector3
			{
				x = targetVector.x - position.x,
				y = targetVector.y - position.y,
				z = targetVector.z - position.z
			})) / 60f;
		}

		public static global::UnityEngine.Vector3 GetPlayerPos()
		{
			float x;
			float y;
			float z;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player == null)
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				else
				{
					global::UnityEngine.Vector3 position = player.Position;
					float x2 = position.x;
					float y2 = position.y;
					z = position.z;
					y = y2;
					x = x2;
				}
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowPlayerRankUpDialogIfNeededAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			MysekaiPlayerRankUpData mysekaiPlayerRankUpData = MysekaiPlayerRankUpData.LoadFromStorage();
			if (mysekaiPlayerRankUpData == null)
			{
				return;
			}
			int beforeRank = mysekaiPlayerRankUpData.BeforeRank;
			int afterRank = mysekaiPlayerRankUpData.AfterRank;
			global::System.Collections.Generic.List<global::Sekai.UserResource> rankUpRewards = new global::System.Collections.Generic.List<global::Sekai.UserResource>(mysekaiPlayerRankUpData.RankUpRewards);
			MysekaiPlayerRankUpData.ClearData();
			if (beforeRank < afterRank)
			{
				global::Sekai.RankUpDialog dialog = global::Sekai.ScreenManager.Instance.ShowDialog<global::Sekai.RankUpDialog>(global::Sekai.DialogType.RankUpDialog);
				dialog.Setup(beforeRank, afterRank);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => dialog == null || dialog.CurrentState == global::Sekai.DialogState.Closed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
				bool isFinishedShowReward = false;
				global::Sekai.UIUtility.ShowRewardDialog(rankUpRewards.ToArray(), null, () =>
				{
					isFinishedShowReward = true;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinishedShowReward, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
			}
		}

		public static void SetScreenShotMode(OnUIScreenShotModeEventData.SituationType situationType)
		{
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_UI, interactable: false, blockRaycasts: false);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_UI, 0f, 0.2f);
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_BG, interactable: false, blockRaycasts: false);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.2f);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnUIScreenShotMode, new OnUIScreenShotModeEventData(situationType));
		}

		public static void ResetScreenShotMode()
		{
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_BG, 0f, 0.2f);
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_UI, 0f, 0.2f, () =>
			{
				global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_UI, interactable: true);
				global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_BG, interactable: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnUIScreenShotMode, new OnUIScreenShotModeEventData(OnUIScreenShotModeEventData.SituationType.None));
			});
		}

		public static void OnBackKey()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Idle && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				TransitionToOutGame();
			}
		}

		public static void DrawRay(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 dir, global::UnityEngine.Color color, float duration)
		{
		}

		public static GridPosition PositionToGridPosition(global::UnityEngine.Vector3 pos)
		{
			float x = MysekaiConstants.TILE_SIZE.x;
			float y = MysekaiConstants.TILE_SIZE.y;
			float z = MysekaiConstants.TILE_SIZE.z;
			GridPosition result = default;
			int x2;
			if ((float)global::System.Math.Floor(pos.x / x) == float.PositiveInfinity)
			{
				x2 = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Floor(pos.x / x);
				x2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			float y2 = pos.y;
			float num2 = 0f;
			float num3 = y2;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			int y3;
			if ((float)global::System.Math.Floor(((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) / y) == float.PositiveInfinity)
			{
				y3 = int.MinValue;
			}
			else
			{
				float y4 = pos.y;
				float num6 = 0f;
				float num7 = y4;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				float num10 = (float)global::System.Math.Floor(((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))) / y);
				y3 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			int z2;
			if ((float)global::System.Math.Floor(pos.z / z) == float.PositiveInfinity)
			{
				z2 = int.MinValue;
			}
			else
			{
				float num11 = (float)global::System.Math.Floor(pos.z / z);
				z2 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			result = new GridPosition(x2, y3, z2);
			return result;
		}

		public static bool IsNormalGameAtOwnerMysekai()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Normal)
			{
				return global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			}
			return false;
		}

		public static bool IsAllowedToOpenCrystalShop()
		{
			{
				if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					global::Sekai.MysekaiBootData bootData = SceneMysekai.BootData;
					if (bootData == null)
					{
						return false;
					}
					if (!bootData.IsOfflineMode)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public static bool IsReleasedSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteType);
			if (masterMysekaiSite == null)
			{
				return false;
			}
			int mysekaiRank = GetMysekaiRank();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(masterMysekaiSite.id, mysekaiRank) == null)
			{
				return false;
			}
			
			return true;
		}

		public static void ChangeActiveMultiPlayUI(bool show)
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (!global::CP.GameObjectUtility.IsNull(layerComponent))
			{
				layerComponent.gameObject.SetActive(show);
			}
		}

		static MysekaiUtility()
		{
			DefaultBounds.center = new global::UnityEngine.Vector3
			{
				y = 32f
			};
			DefaultBounds.extents = new global::UnityEngine.Vector3
			{
				x = 16f,
				y = 16f,
				z = 16f
			};
			_mysekaiCharacterTypeKey = "MysekaiCharacter";
			_mysekaiAgentTypeId = -1;
			SiteChangeRemoveScreenTypes = new global::Sekai.MenuScreenType[16]
			{
				global::Sekai.MenuScreenType.MysekaiSiteMap,
				global::Sekai.MenuScreenType.SiteEditMode,
				global::Sekai.MenuScreenType.MysekaiInventory,
				global::Sekai.MenuScreenType.MysekaiCraft,
				global::Sekai.MenuScreenType.MysekaiMission,
				global::Sekai.MenuScreenType.MysekaiInfo,
				global::Sekai.MenuScreenType.MysekaiSecretShop,
				global::Sekai.MenuScreenType.MysekaiConvertFurniture,
				global::Sekai.MenuScreenType.MysekaiGate,
				global::Sekai.MenuScreenType.MysekaiPhotoShot,
				global::Sekai.MenuScreenType.MysekaiCustomFixtureEditor,
				global::Sekai.MenuScreenType.MysekaiCanvas,
				global::Sekai.MenuScreenType.MysekaiPhotoAlbum,
				global::Sekai.MenuScreenType.MysekaiPhotoAlbumPreview,
				global::Sekai.MenuScreenType.MysekaiSketchUI,
				global::Sekai.MenuScreenType.MysekaiHousingCompetition
			};
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42 : global::System.Collections.Generic.IEnumerable<int>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<int>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal int _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal int characterGroupId;

			public int _003C_003E3__characterGroupId;

			internal global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup _003CmasterTalkCharacterGroup_003E5__2;

			int global::System.Collections.Generic.IEnumerator<int>.Current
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
			public _003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup masterMysekaiGameCharacterUnitGroup;
				int gameCharacterUnitId3;
				int gameCharacterUnitId2;
				switch (_003C_003E1__state)
				{
				case 5:
					_003C_003E1__state = -1;
					break;
				case 4:
					masterMysekaiGameCharacterUnitGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_0273;
				case 3:
					masterMysekaiGameCharacterUnitGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_022e;
				case 2:
					masterMysekaiGameCharacterUnitGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_01e9;
				case 1:
					masterMysekaiGameCharacterUnitGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_01a4;
				case 0:
					{
						_003C_003E1__state = -1;
						_003CmasterTalkCharacterGroup_003E5__2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(characterGroupId);
						masterMysekaiGameCharacterUnitGroup = _003CmasterTalkCharacterGroup_003E5__2;
						int gameCharacterUnitId = masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId1;
						if (gameCharacterUnitId == 0)
						{
							goto IL_01a4;
						}
						_003C_003E2__current = gameCharacterUnitId;
						_003C_003E1__state = 1;
						return true;
					}
					IL_01a4:
					gameCharacterUnitId2 = masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId2;
					if (gameCharacterUnitId2 == 0)
					{
						goto IL_01e9;
					}
					_003C_003E2__current = gameCharacterUnitId2;
					_003C_003E1__state = 2;
					return true;
					IL_01e9:
					gameCharacterUnitId2 = masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId3;
					if (gameCharacterUnitId2 == 0)
					{
						goto IL_022e;
					}
					_003C_003E2__current = gameCharacterUnitId2;
					_003C_003E1__state = 3;
					return true;
					IL_0273:
					gameCharacterUnitId3 = masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId5;
					if (gameCharacterUnitId3 == 0)
					{
						break;
					}
					_003C_003E2__current = gameCharacterUnitId3;
					_003C_003E1__state = 5;
					return true;
					IL_022e:
					gameCharacterUnitId2 = masterMysekaiGameCharacterUnitGroup.gameCharacterUnitId4;
					if (gameCharacterUnitId2 == 0)
					{
						goto IL_0273;
					}
					_003C_003E2__current = gameCharacterUnitId2;
					_003C_003E1__state = 4;
					return true;
				}
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<int> global::System.Collections.Generic.IEnumerable<int>.GetEnumerator()
			{
				_003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetCharacterUnitIdsFromCharacterGroupId_003Ed__42(0);
				}
				obj.characterGroupId = _003C_003E3__characterGroupId;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetFixtureTagIdsFromTagGroupId_003Ed__43 : global::System.Collections.Generic.IEnumerable<int>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<int>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal int _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal int tagGroupId;

			public int _003C_003E3__tagGroupId;

			internal global::Sekai.ApiData.MasterMysekaiFixtureTagGroup _003CmasterTalkCharacterGroup_003E5__2;

			int global::System.Collections.Generic.IEnumerator<int>.Current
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
			public _003CGetFixtureTagIdsFromTagGroupId_003Ed__43(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				global::Sekai.ApiData.MasterMysekaiFixtureTagGroup masterMysekaiFixtureTagGroup;
				int mysekaiFixtureTagId3;
				int mysekaiFixtureTagId2;
				switch (_003C_003E1__state)
				{
				case 5:
					_003C_003E1__state = -1;
					break;
				case 4:
					masterMysekaiFixtureTagGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_0273;
				case 3:
					masterMysekaiFixtureTagGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_022e;
				case 2:
					masterMysekaiFixtureTagGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_01e9;
				case 1:
					masterMysekaiFixtureTagGroup = _003CmasterTalkCharacterGroup_003E5__2;
					_003C_003E1__state = -1;
					goto IL_01a4;
				case 0:
					{
						_003C_003E1__state = -1;
						_003CmasterTalkCharacterGroup_003E5__2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTagGroup(tagGroupId);
						masterMysekaiFixtureTagGroup = _003CmasterTalkCharacterGroup_003E5__2;
						int mysekaiFixtureTagId = masterMysekaiFixtureTagGroup.mysekaiFixtureTagId1;
						if (mysekaiFixtureTagId == 0)
						{
							goto IL_01a4;
						}
						_003C_003E2__current = mysekaiFixtureTagId;
						_003C_003E1__state = 1;
						return true;
					}
					IL_01a4:
					mysekaiFixtureTagId2 = masterMysekaiFixtureTagGroup.mysekaiFixtureTagId2;
					if (mysekaiFixtureTagId2 == 0)
					{
						goto IL_01e9;
					}
					_003C_003E2__current = mysekaiFixtureTagId2;
					_003C_003E1__state = 2;
					return true;
					IL_01e9:
					mysekaiFixtureTagId2 = masterMysekaiFixtureTagGroup.mysekaiFixtureTagId3;
					if (mysekaiFixtureTagId2 == 0)
					{
						goto IL_022e;
					}
					_003C_003E2__current = mysekaiFixtureTagId2;
					_003C_003E1__state = 3;
					return true;
					IL_0273:
					mysekaiFixtureTagId3 = masterMysekaiFixtureTagGroup.mysekaiFixtureTagId5;
					if (mysekaiFixtureTagId3 == 0)
					{
						break;
					}
					_003C_003E2__current = mysekaiFixtureTagId3;
					_003C_003E1__state = 5;
					return true;
					IL_022e:
					mysekaiFixtureTagId2 = masterMysekaiFixtureTagGroup.mysekaiFixtureTagId4;
					if (mysekaiFixtureTagId2 == 0)
					{
						goto IL_0273;
					}
					_003C_003E2__current = mysekaiFixtureTagId2;
					_003C_003E1__state = 4;
					return true;
				}
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<int> global::System.Collections.Generic.IEnumerable<int>.GetEnumerator()
			{
				_003CGetFixtureTagIdsFromTagGroupId_003Ed__43 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetFixtureTagIdsFromTagGroupId_003Ed__43(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetFixtureTagIdsFromTagGroupId_003Ed__43(0);
				}
				obj.tagGroupId = _003C_003E3__tagGroupId;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
			}
		}
	}
}
