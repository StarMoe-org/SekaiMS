using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Mysekai.Data;
using UnityEngine;

namespace Sekai.Mysekai.Site
{
	public class SiteObjectManager : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>
	{
		public enum HideMode
		{
			None,
			PhotoMode,
			EditPhenomena,
			FPSMode
		}

		private const float AdjustObstacleValue = 2.5f;

		private SiteObjectManagerModel _managerModel;

		private SiteObjectDitherCalculation _ditherCalculation;

		private HideMode _hideMode;

		private global::Sekai.Mysekai.FieldCamera _fieldCamera => _managerModel.FieldCamera;

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig => _managerModel.GraphicsConfig;

		private global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.Site.SiteObjectView> _siteObjectViewList => _managerModel.SiteObjectViewList;

		public bool IsCanUpdate { get; set; } = true;

		public bool IsNeedLowHeightDither { get; set; } = true;

		public HideMode HideModeValue => _hideMode;

		public override void OnInitialize()
		{
			base.OnInitialize();
			SiteObjectManagerModel model = (_managerModel = new SiteObjectManagerModel());
			SiteObjectManagerModel managerModel = _managerModel;
			_ditherCalculation = new SiteObjectDitherCalculation(model);
		}

		private void Update()
		{
			if (IsCanUpdate)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera?.ViewCamera == null || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player == null)
				{
					return;
				}
				_ditherCalculation.OnUpdate();
				HideMode hideMode = _hideMode;
				if ((uint)hideMode <= 3u)
				{
					switch (hideMode)
					{
					case HideMode.FPSMode:
					{
						foreach (SiteObjectView siteObjectView in _managerModel.SiteObjectViewList)
						{
							ApplyMaterialDither(siteObjectView);
						}
						return;
					}
					case HideMode.PhotoMode:
					{
						int photoShotHideAreaTileCount = global::Sekai.ClientConfig.Mysekai.PhotoShotHideAreaTileCount;
						global::UnityEngine.Transform transform = _managerModel.FieldCamera.transform;
						global::UnityEngine.Vector3 position = transform.position;
						float x = global::Sekai.Mysekai.MysekaiConstants.TILE_SIZE.x;
						float z = global::Sekai.Mysekai.MysekaiConstants.TILE_SIZE.z;
						global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
						global::Sekai.Mysekai.MysekaiCollisionBox2D mysekaiCollisionBox2D = new global::Sekai.Mysekai.MysekaiCollisionBox2D(position, new global::UnityEngine.Vector2
						{
							x = x * (float)photoShotHideAreaTileCount,
							y = z * (float)photoShotHideAreaTileCount
						}, eulerAngles.y);
						{
							foreach (SiteObjectView siteObjectView2 in _managerModel.SiteObjectViewList)
							{
								siteObjectView2.SetRendererActive(!mysekaiCollisionBox2D.IsOrientedRectangleCollide(siteObjectView2.CollisionBox));
								ApplyMaterialDither(siteObjectView2);
							}
							return;
						}
					}
					case HideMode.EditPhenomena:
					{
						SiteObjectManagerModel managerModel = _managerModel;
						global::Sekai.Mysekai.Data.MysekaiGraphicsConfig graphicsConfig = managerModel.GraphicsConfig;
						global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.Site.SiteObjectView> siteObjectViewList = managerModel.SiteObjectViewList;
						float siteObjectHideDistanceInPhenomenaEdit = graphicsConfig.SiteObjectHideDistanceInPhenomenaEdit;
						{
							foreach (SiteObjectView item in siteObjectViewList)
							{
								item.SetRendererActive(item.CameraDepth >= siteObjectHideDistanceInPhenomenaEdit);
								ApplyMaterialDither(item);
							}
							return;
						}
					}
					}
					{
						foreach (SiteObjectView siteObjectView3 in _managerModel.SiteObjectViewList)
						{
							siteObjectView3.SetRendererActive(active: true);
							ApplyMaterialDither(siteObjectView3);
						}
						return;
					}
				}
				throw new global::System.ArgumentOutOfRangeException("_hideMode", hideMode, null);
			}
			foreach (SiteObjectView siteObjectView4 in _managerModel.SiteObjectViewList)
			{
				siteObjectView4.SetRendererActive(active: true);
				siteObjectView4.SetDitherActive(active: false);
			}
		}

		private bool IsDitherActive(SiteObjectView siteObjectView, float siteObjectDepth, float avatarDepth, bool isIntersect)
		{
			if (IsNeedLowHeightDither)
			{
				float y = siteObjectView.MeshBounds.extents.y;
				if (y + y < 1.5f)
				{
					return false;
				}
			}
			if (_ditherCalculation == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MysekaiSiteType currentSiteType = SiteManager.Instance.CurrentSiteType;
			return siteObjectDepth < avatarDepth && (currentSiteType == global::Sekai.MysekaiSiteType.home_site || isIntersect);
		}

		private void ApplyMaterialDither(SiteObjectView siteObjectView)
		{
			if (!siteObjectView.IsCameraDitherTarget || !siteObjectView.IsRendererActive)
			{
				return;
			}
			SiteObjectDitherCalculation ditherCalculation = _ditherCalculation;
			float cameraDepth = siteObjectView.CameraDepth;
			float avatarDepth = ditherCalculation.AvatarDepth;
			float ditherStartDistance = ditherCalculation.DitherStartDistance;
			float alpha;
			if (IsDitherActive(siteObjectView, cameraDepth, avatarDepth, siteObjectView.IsRaycastHit))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == global::Sekai.Mysekai.GameStateType.CutScene)
				{
					siteObjectView.SetRendererActive(active: false);
					return;
				}
				global::Sekai.Mysekai.Data.MysekaiGraphicsConfig graphicsConfig = _managerModel.GraphicsConfig;
				float siteObjectDitherDistanceLength = graphicsConfig.SiteObjectDitherDistanceLength;
				float siteObjectFarDitherAlpha = graphicsConfig.SiteObjectFarDitherAlpha;
				siteObjectView.SetDitherActive(active: true);
				float num6;
				if (!((cameraDepth - ditherStartDistance) / siteObjectDitherDistanceLength < 0f))
				{
					float num = (cameraDepth - ditherStartDistance) / siteObjectDitherDistanceLength;
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				alpha = siteObjectFarDitherAlpha * num6;
			}
			else
			{
				siteObjectView.SetDitherActive(active: false);
				alpha = 1f;
			}
			siteObjectView.SetDitherAlpha(alpha);
		}

		public void Setup(global::Sekai.Mysekai.FieldCamera fieldCamera)
		{
			_managerModel.SiteObjectViewList.Clear();
			_managerModel.FieldCamera = fieldCamera;
			_managerModel.GraphicsConfig = global::Sekai.Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource();
			_ = _managerModel.GraphicsConfig != null;
		}

		public void ShowAll()
		{
			foreach (SiteObjectView siteObjectView in _managerModel.SiteObjectViewList)
			{
				siteObjectView.SetRendererActive(active: true);
			}
		}

		public void HideObstacleListIfNeeded(HideMode mode)
		{
			_hideMode = mode;
		}

		public void Register([global::JetBrains.Annotations.NotNullAttribute] SiteObjectView view)
		{
			view.SetDitherActive(active: false, force: true);
			view.SetDitherAlpha(1f, force: true);
			_managerModel.SiteObjectViewList.Add(view);
		}

		public void Unregister([global::JetBrains.Annotations.NotNullAttribute] SiteObjectView view)
		{
			_managerModel.SiteObjectViewList.Remove(view);
		}

		public void SetCanUpdateDitherController(bool flag)
		{
			IsCanUpdate = flag;
		}

		public void SetIsNeedLowHeightDither(bool flag)
		{
			IsNeedLowHeightDither = flag;
		}

		public void SetIsNeedLowHeightDither(global::Sekai.ApiData.MasterMysekaiCutScene masterCutScene)
		{
			if (masterCutScene != null)
			{
				global::Sekai.MysekaiCutSceneConditionType mysekaiCutSceneConditionType = masterCutScene.MysekaiCutSceneConditionType;
				IsNeedLowHeightDither = ((int)(mysekaiCutSceneConditionType & global::Sekai.MysekaiCutSceneConditionType.mysekai_site_level) | (int)((uint)mysekaiCutSceneConditionType >> 2 << 2)) != 0;
			}
		}
	}
}
