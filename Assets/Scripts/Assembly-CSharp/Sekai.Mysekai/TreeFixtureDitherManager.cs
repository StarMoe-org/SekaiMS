using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public class TreeFixtureDitherManager : MysekaiSingletonMonoBehaviour<TreeFixtureDitherManager>
	{
		private TreeFixtureDitherManagerModel _managerModel;

		private TreeFixtureDitherCalculation _ditherCalculation;

		private FieldCamera FieldCamera => _managerModel.FieldCamera;

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig GraphicsConfig => _managerModel.GraphicsConfig;

		private global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView> TreeFixtureViewHashSet => _managerModel.TreeFixtureViewHashSet;

		public bool IsCanUpdate { get; private set; }

		public bool IsNeedLowHeightDither => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.IsNeedLowHeightDither;

		public override void OnInitialize()
		{
			base.OnInitialize();
			TreeFixtureDitherManagerModel model = (_managerModel = new TreeFixtureDitherManagerModel());
			TreeFixtureDitherManagerModel managerModel = _managerModel;
			_ditherCalculation = new TreeFixtureDitherCalculation(model);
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
				global::Sekai.Mysekai.Site.SiteObjectManager.HideMode hideModeValue = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideModeValue;
				if (hideModeValue != global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.None)
				{
					if ((uint)(hideModeValue + -1) <= 2u)
					{
						foreach (TreeFixtureView item in _managerModel.TreeFixtureViewHashSet)
						{
							item.SetDitherActive(active: false);
						}
						return;
					}
					throw new global::System.ArgumentOutOfRangeException("hideMode", hideModeValue, null);
				}
				{
					foreach (TreeFixtureView item2 in _managerModel.TreeFixtureViewHashSet)
					{
						ApplyMaterialDither(item2);
					}
					return;
				}
			}
			foreach (TreeFixtureView item3 in _managerModel.TreeFixtureViewHashSet)
			{
				item3.SetDitherActive(active: false);
			}
		}

		private bool IsDitherActive(TreeFixtureView treeFixtureView, float siteObjectDepth, float avatarDepth, bool isIntersect)
		{
			if (_ditherCalculation == null)
			{
				throw new global::System.NullReferenceException();
			}
			return siteObjectDepth < avatarDepth && isIntersect;
		}

		private void ApplyMaterialDither(TreeFixtureView treeFixtureView)
		{
			if (!treeFixtureView.IsCameraDitherTarget || !treeFixtureView.IsRendererActive)
			{
				return;
			}
			TreeFixtureDitherCalculation ditherCalculation = _ditherCalculation;
			if (ditherCalculation == null)
			{
				throw new global::System.NullReferenceException();
			}
			float ditherAlpha;
			if (treeFixtureView.IsRaycastHit)
			{
				float cameraDepth = treeFixtureView.CameraDepth;
				if (!(cameraDepth < ditherCalculation.AvatarDepth))
				{
					treeFixtureView.SetDitherActive(active: false);
					ditherAlpha = 1f;
				}
				else
				{
					float ditherStartDistance = ditherCalculation.DitherStartDistance;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.CutScene)
					{
						return;
					}
					global::Sekai.Mysekai.Data.MysekaiGraphicsConfig graphicsConfig = _managerModel.GraphicsConfig;
					float siteObjectDitherDistanceLength = graphicsConfig.SiteObjectDitherDistanceLength;
					float siteObjectFarDitherAlpha = graphicsConfig.SiteObjectFarDitherAlpha;
					treeFixtureView.SetDitherActive(active: true);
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
					ditherAlpha = siteObjectFarDitherAlpha * num6;
				}
			}
			else
			{
				treeFixtureView.SetDitherActive(active: false);
				ditherAlpha = 1f;
			}
			treeFixtureView.SetDitherAlpha(ditherAlpha);
		}

		public void Setup(FieldCamera fieldCamera)
		{
			_managerModel.TreeFixtureViewHashSet.Clear();
			_managerModel.FieldCamera = fieldCamera;
			_managerModel.GraphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
			bool flag = _managerModel.GraphicsConfig != null;
			IsCanUpdate = true;
		}

		public void Register([global::JetBrains.Annotations.NotNullAttribute] TreeFixtureView treeFixtureView)
		{
			treeFixtureView.SetDitherActive(active: false, force: true);
			treeFixtureView.SetDitherAlpha(1f);
			_managerModel.TreeFixtureViewHashSet.Add(treeFixtureView);
		}

		public void Unregister([global::JetBrains.Annotations.NotNullAttribute] TreeFixtureView treeFixtureView)
		{
			_managerModel.TreeFixtureViewHashSet.Remove(treeFixtureView);
		}

		public void SetCanUpdate(bool flag)
		{
			IsCanUpdate = flag;
		}
	}
}
