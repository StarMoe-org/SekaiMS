using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using ReSekai.Decompiler;
using Sekai.FSM;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class TalkCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> _targetGameObjects;

		private readonly FieldCameraModel _model;

		private float _minPitchAtMaxZoom;

		private global::UnityEngine.Vector3 _targetPos;

		public static float DistanceValue = 4.7f;

		private bool _isCompletedZoom;

		public static float CameraOffsetAngle = 37f;

		public static float CameraOffsetPitch = 16f;

		public static float MinPitchValue = 15f;

		public static float MaxPitchValue = 80f;

		private float _ditherRange = 45f;

		public static float FixtureDitherRange = 10f;

		public static float FixtureDitherAngle = 40f;

		public static float FixtureDitherZeroAngle = 20f;

		private static readonly float TalkBackCameraAngle = 45f;

		private const float TALK_CAMERA_DISTANCE = 3.7f;

		private bool _isCompletedInitializePosition;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureView> _cameraBetweenCharacterObject = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureView>();

		public TalkCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
			_model.MinPitch = MinPitchValue;
			_model.MaxPitch = MaxPitchValue;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			owner.SetLock(isLock: false);
			FieldCameraModel model = _model;
			FieldCameraModel model2 = owner.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			model2.MinDistance = minDistance;
			model2.MaxDistance = maxDistance;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ShowTalkCameraPosition, OnReceiveEvent);
		}

		private void OnReceiveEvent(MysekaiEventDataBase mysekaiEventDataBase)
		{
			ShowTalkCamera(mysekaiEventDataBase);
		}

		private float GetStartCameraAngle(global::System.Collections.Generic.List<global::UnityEngine.Transform> targetGameObjects)
		{
			global::UnityEngine.Vector3 position = targetGameObjects[1].transform.position;
			global::UnityEngine.Vector3 position2 = targetGameObjects[0].transform.position;
			global::UnityEngine.Vector3 position3 = _owner.ViewCamera.transform.position;
			global::UnityEngine.Vector3 position4 = targetGameObjects[0].position;
			float num;
			if ((float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!(((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < -1f))
				{
					float num2 = ((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f)));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			float yaw = _owner.Model.Yaw;
			float cameraOffsetAngle = CameraOffsetAngle;
			return yaw + -180f - ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num : (-num)) + ((!(((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num : (-num)) > 0f)) ? (-cameraOffsetAngle) : cameraOffsetAngle) + 180f;
		}

		private void ShowTalkCamera(MysekaiEventDataBase mysekaiEventDataBase)
		{
			global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData;
			if (mysekaiEventDataBase != null)
			{
				changeTalkCameraPositionEventData = mysekaiEventDataBase as global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData;
				if (mysekaiEventDataBase is global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData)
				{
					global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData2 = mysekaiEventDataBase as global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData;
				}
			}
			else
			{
				changeTalkCameraPositionEventData = null;
			}
			global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData3 = changeTalkCameraPositionEventData;
			if (changeTalkCameraPositionEventData3 == null)
			{
				return;
			}
			_targetGameObjects = changeTalkCameraPositionEventData3.TargetGameObjects.ToList();
			float startCameraAngle = GetStartCameraAngle(_targetGameObjects);
			float yaw = _owner.Model.Yaw;
			float num = ((global::System.Math.Abs(startCameraAngle - yaw) >= 90f) ? (yaw + ((!(startCameraAngle > yaw)) ? (-90f) : 90f)) : startCameraAngle);
			if (global::System.Math.Abs(startCameraAngle - yaw) >= 110f)
			{
				float talkBackCameraAngle = TalkBackCameraAngle;
				num = ((!(num > yaw)) ? (yaw - talkBackCameraAngle) : (yaw + talkBackCameraAngle));
			}
			global::System.Collections.Generic.ICollection<global::UnityEngine.Transform> targetGameObjects = changeTalkCameraPositionEventData.TargetGameObjects;
			if (targetGameObjects.Count < 3)
			{
				if (targetGameObjects.Count == 2)
				{
					_targetPos = targetGameObjects.First().position;
				}
			}
			else
			{
				_targetPos = CalcCenterPos(targetGameObjects.Where((global::UnityEngine.Transform obj) => obj != changeTalkCameraPositionEventData.PlayerTransform).ToArray());
			}
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			if (site != null)
			{
				global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
				FieldCamera owner = _owner;
				_targetPos.y = sitePosition.y;
				FieldCameraModel model = owner.Model;
				FieldCameraModel model2 = _model;
				float pitch = model.Pitch;
				float x = _targetPos.x;
				float z = _targetPos.z;
				DoTweenCameraSetting(toFov: model2.FOV, onCompleted: () =>
				{
					_isCompletedZoom = true;
				}, to: new global::UnityEngine.Vector3
				{
					x = x,
					y = sitePosition.y,
					z = z
				}, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch,
					y = num
				}, distance: 3.7f, duration: 0.7f);
				_isCompletedInitializePosition = true;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "サイトが存在しません 現在のサイトタイプ:" + global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			}
		}

		private void SetPlayerDitherValue()
		{
			FieldCameraModel model = _owner.Model;
			PlayerAvatarPresenter player;
			float num;
			if (model.Distance - model.MinDistance > 1f)
			{
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				num = 1f;
			}
			else
			{
				global::UnityEngine.Transform transform = _targetGameObjects[0];
				global::UnityEngine.Transform[] array = _targetGameObjects.Skip(1).ToArray();
				if (array.Any(global::CP.GameObjectUtility.IsNull))
				{
					return;
				}
				if (array.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					num = 1f;
					while (true)
					{
						global::UnityEngine.Vector3 position = transform.position;
						global::UnityEngine.Vector3 position2 = array[(nint)num2].position;
						global::UnityEngine.Vector3 position3 = _owner.ViewCamera.transform.position;
						global::UnityEngine.Vector3 position4 = array[(nint)num2].position;
						float num4;
						if ((float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < 1E-15f)
						{
							num4 = 0f;
						}
						else
						{
							float num10;
							if (!(((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < -1f))
							{
								float num5 = ((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f)));
								float num6 = 1f;
								float num7 = num5;
								uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
								uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
								num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
							}
							else
							{
								num10 = -1f;
							}
							num4 = (float)global::ReSekai.Decompiler.NativeImports.acos(num10) * 57.29578f;
						}
						float ditherRange = _ditherRange;
						if ((((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) >= -180f && ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) < ditherRange + -180f) || (((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) <= 180f && ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) > 180f - ditherRange))
						{
							float ditherRange2 = _ditherRange;
							double num11 = global::System.Math.Pow(1f - (ditherRange2 - (180f - global::System.Math.Abs(num4))) / ditherRange2, 5.0);
							num = ((!(num < 1f - (float)(1.0 - num11))) ? (1f - (float)(1.0 - num11)) : num);
						}
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				else
				{
					num = 1f;
				}
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (!(num < 1f))
				{
					num = 1f;
				}
			}
			player.SetDitherValue(num);
		}

		private global::UnityEngine.Vector3 CalcCenterPos(global::UnityEngine.Transform[] targets)
		{
			int num = targets.Length;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			float num4 = global::UnityEngine.Vector3.zero.x;
			if (num >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				global::UnityEngine.Vector3 position;
				while (true)
				{
					position = targets[(nint)num5].position;
					num = targets.Length;
					if (num6 + 1 >= num)
					{
						break;
					}
					ulong num7 = (uint)(num6 + 1);
					int num8 = num6 + 1;
					float num9 = num4 + position.x;
					float num10 = num2 + position.y;
					num3 += position.z;
					num2 = num10;
					num4 = num9;
					num6 = num8;
					num5 = (long)num7;
				}
				float num11 = num4 + position.x;
				float num12 = num2 + position.y;
				num3 += position.z;
				num2 = num12;
				num4 = num11;
				return new global::UnityEngine.Vector3
				{
					x = num4 / (float)num,
					y = num2 / (float)num,
					z = num3 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num4 / (float)num,
				y = num2 / (float)num,
				z = num3 / (float)num
			};
		}

		public void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetDitherValue(1f);
			SetDitherCameraBetweenCharacterObject();
			_isCompletedInitializePosition = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ShowTalkCameraPosition, OnReceiveEvent);
		}

		private void SetDitherCameraBetweenCharacterObject()
		{
			foreach (FixtureView item in _cameraBetweenCharacterObject)
			{
				item.SetDither(1f);
				item.SetCullMode(global::UnityEngine.Rendering.CullMode.Back);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureView> cameraBetweenCharacterObject = _cameraBetweenCharacterObject;
			int count = cameraBetweenCharacterObject.Count;
			cameraBetweenCharacterObject.Clear();
		}

		public void OnUpdate()
		{
			if (_isCompletedInitializePosition)
			{
				_owner.UpdatePosition();
				global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
				FieldCameraModel model = _owner.Model;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z = model.LookAt.z;
				float z2 = model.Offset.z;
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float x2 = model.Offset.x;
				float y2 = model.Offset.y;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = x + x2,
					y = y + y2,
					z = z + z2
				});
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player != null)
				{
					SetPlayerDitherValue();
				}
				UpdateDitherNearFixtures();
			}
		}

		private void UpdateDitherNearFixtures()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> targetGameObjects = _targetGameObjects;
			if (targetGameObjects == null || targetGameObjects.Any(global::CP.GameObjectUtility.IsNull))
			{
				return;
			}
			FieldCameraModel model = _owner.Model;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			FieldCamera owner = _owner;
			float z = owner.Model.LookAt.z;
			float pLAYER_HEIGHT = MysekaiConstants.PLAYER_HEIGHT;
			global::UnityEngine.Vector3 position = owner.transform.position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - (y + pLAYER_HEIGHT)) * (position.y - (y + pLAYER_HEIGHT)))) > 1E-05f)
			{
				float num = (position.z - z) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - (y + pLAYER_HEIGHT)) * (position.y - (y + pLAYER_HEIGHT))));
				float num2 = (position.x - x) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - (y + pLAYER_HEIGHT)) * (position.y - (y + pLAYER_HEIGHT))));
				num3 = (position.y - (y + pLAYER_HEIGHT)) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - (y + pLAYER_HEIGHT)) * (position.y - (y + pLAYER_HEIGHT))));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			if (!((float)global::System.Math.Sqrt(num5 * num5 + (num4 * num4 + num3 * num3)) > 1E-05f))
			{
				float z2 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.RaycastHit[] array = new global::UnityEngine.RaycastHit[10];
			int num6 = global::UnityEngine.Physics.RaycastNonAlloc(new global::UnityEngine.Ray(new global::UnityEngine.Vector3
			{
				x = x,
				y = y + pLAYER_HEIGHT,
				z = z
			}, new global::UnityEngine.Vector3
			{
				x = num4,
				y = num3,
				z = num5
			}), array);
			CameraBetweenCharacterObjectCacheAllRemove();
			if (num6 == 0 || array.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			while (true)
			{
				global::UnityEngine.RaycastHit raycastHit = array[(nint)num7];
				if (!(raycastHit.collider == null))
				{
					if (raycastHit.distance > _owner.Model.Distance)
					{
						break;
					}
					if (raycastHit.transform.gameObject.layer == global::UnityEngine.LayerMask.NameToLayer("MysekaiNavMeshBuildTarget"))
					{
						FixtureView componentInParent = raycastHit.transform.GetComponentInParent<FixtureView>();
						if (!(componentInParent == null))
						{
							global::UnityEngine.Vector3 position2 = raycastHit.transform.position;
							global::UnityEngine.Vector3 position3 = _owner.transform.position;
							float distance = _owner.Model.Distance;
							float dither;
							if (!(1f - (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) / distance < 0f))
							{
								float num8 = 1f - (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) / distance;
								float num9 = 1f;
								float num10 = num8;
								uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
								uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
								dither = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
							}
							else
							{
								dither = 0f;
							}
							componentInParent.SetDither(dither);
							componentInParent.SetCullMode(global::UnityEngine.Rendering.CullMode.Off);
							_cameraBetweenCharacterObject.Add(componentInParent);
						}
					}
				}
				if (num7 + 1L >= array.Length)
				{
					break;
				}
				num7++;
			}
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (_isCompletedZoom)
			{
				_owner.UpdateAngle(delta.x, delta.y);
			}
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			if (!_isCompletedZoom)
			{
				return;
			}
			AddDistance(addDistanceRatioConfig * -distance);
			FieldCameraModel model = _owner.Model;
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			float num;
			if (minDistance == maxDistance)
			{
				num = 0f;
			}
			else
			{
				float distance2 = model.Distance;
				if ((distance2 - minDistance) / (maxDistance - minDistance) < 0f)
				{
					num = 0f;
				}
				else
				{
					float num2 = (distance2 - minDistance) / (maxDistance - minDistance);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
			}
			FieldCameraModel model2 = _model;
			float minPitchAtMaxZoom = _minPitchAtMaxZoom;
			float maxPitch = model.MaxPitch;
			float num7 = num;
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float maxPitch2;
			if (minPitchAtMaxZoom + ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * (maxPitch - minPitchAtMaxZoom) < maxPitch)
			{
				float num12 = num;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				maxPitch2 = minPitchAtMaxZoom + ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14)))))) * (maxPitch - minPitchAtMaxZoom);
			}
			else
			{
				maxPitch2 = maxPitch;
			}
			model2.MaxPitch = maxPitch2;
			float minPitchValue = MinPitchValue;
			float num17 = num;
			float num18 = 0f;
			float num19 = num17;
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			float minPitch;
			if (!(minPitchValue < minPitchAtMaxZoom + ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19)))))) * (maxPitch - minPitchAtMaxZoom)))
			{
				float num22 = num;
				float num23 = 0f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				minPitch = minPitchAtMaxZoom + ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * (maxPitch - minPitchAtMaxZoom);
			}
			else
			{
				minPitch = MinPitchValue;
			}
			model2.MinPitch = minPitch;
		}

		private void CameraBetweenCharacterObjectCacheAllRemove()
		{
			foreach (FixtureView item in _cameraBetweenCharacterObject.ToList())
			{
				item.SetDither(1f);
				item.SetCullMode(global::UnityEngine.Rendering.CullMode.Back);
				bool flag = _cameraBetweenCharacterObject.Remove(item);
			}
		}
	}
}
