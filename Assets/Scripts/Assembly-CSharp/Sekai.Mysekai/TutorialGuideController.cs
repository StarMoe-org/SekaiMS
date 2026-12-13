using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TutorialGuideController
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass21_0
		{
			public FixtureController target;

			internal bool _003CShowNavigation_003Eb__0(FixtureController x)
			{
				return target.FixtureId == x.FixtureId;
			}
		}

		private const int ADJUST_GRID_SIZE = 3;

		private TutorialHousingGuideData _guideDataList;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData> _targetDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData>();

		private TutorialHousingNavigationData _navigationDataList;

		private TutorialHousingNavigationData.NavigationData _navigationData;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _guideFixtureList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		private SiteLayoutEditor _layoutEditor;

		private global::System.Threading.CancellationTokenSource ct;

		private global::System.Collections.Generic.HashSet<int> _navigatedIds = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.FixturePutMarkerEffect> _putMarkerEffectList = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.FixturePutMarkerEffect>();

		public TutorialGuideController(SiteLayoutEditor editor)
		{
			_layoutEditor = editor;
			if (MysekaiTutorialManager.IsTutorial)
			{
				LoadGuideData().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadGuideData()
		{
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref ct);
				_guideDataList = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<TutorialHousingGuideData>("mysekai/layout_guide", "TutorialHousingGuideData", disposeAssetBundle: false, ct.Token);
				_navigationDataList = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<TutorialHousingNavigationData>("mysekai/layout_navigation", "TutorialHousingNavigationData", disposeAssetBundle: false, ct.Token);
			}
			finally
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref ct);
			}
		}

		public void SetupGuild(int fixtureId, bool ignoreIfExists = false)
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				return;
			}
			RemoveGuideFixture();
			if (_navigationDataList == null)
			{
				return;
			}
			_navigationData = null;
			foreach (TutorialHousingNavigationData.NavigationData navigationData in _navigationDataList.NavigationDataList)
			{
				if (navigationData.TargetFixtureId != fixtureId || _navigatedIds.Contains(navigationData.NavigationGroupId))
				{
					continue;
				}
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				int targetSectionId = navigationData.TargetSectionId;
				if (targetSectionId == 0 || targetSectionId == sectionId)
				{
					int targetSequenceId = navigationData.TargetSequenceId;
					if ((targetSequenceId == 0 || targetSequenceId == instance.Seq) && (ignoreIfExists || !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ExistsFixture(fixtureId)))
					{
						_navigationData = navigationData;
					}
				}
			}
			if (_navigationData != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: true);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowTutorialGuideFixture(int fixtureId)
		{
			if (!MysekaiTutorialManager.IsTutorial || _guideDataList == null)
			{
				return;
			}
			ct.SafeCancel();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData> targetDataList = _targetDataList;
			_ = targetDataList.Count;
			targetDataList.Clear();
			try
			{
				await CreateGuideFixture(fixtureId);
			}
			finally
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateGuideFixture(int fixtureId)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref ct);
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (TutorialHousingGuideData.GuideData guideData in _guideDataList.GuideDataList)
			{
				if (guideData.FixtureId != fixtureId || guideData.SiteId != currentSiteId)
				{
					continue;
				}
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				int targetSectionId = guideData.TargetSectionId;
				if (targetSectionId == 0 || targetSectionId == sectionId)
				{
					int targetSequenceId = guideData.TargetSequenceId;
					if (targetSequenceId == 0 || targetSequenceId == instance.Seq)
					{
						_targetDataList.Add(guideData);
						list.Add(CreateFixtureCore(guideData, guideData.FixtureId, guideData.TextureId, guideData.Position, guideData.Rotation));
					}
				}
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateFixtureCore(TutorialHousingGuideData.GuideData guideData, int fixtureId, int textureId, TutorialHousingGuideData.Position position, Direction rotation)
		{
			FixtureController fixtureController = await _layoutEditor.View.CreateDummy(fixtureId, textureId);
			fixtureController.SetGridPosition(new GridPosition(position.X, position.Y, position.Z));
			fixtureController.ForceSetRotate(rotation);
			fixtureController.SetVisible(visible: true);
			fixtureController.DisableGuideCollider();
			string effectName;
			if (MysekaiFixtureUtility.IsFence(fixtureId))
			{
				fixtureController.SetDither(0.3f);
				FenceView component = fixtureController.ViewObject.GetComponent<FenceView>();
				if (component != null)
				{
					component.SetupTutorialPreview(guideData.FencePreviewSet);
				}
			}
			else
			{
				if (!MysekaiFixtureUtility.IsRoad(fixtureId))
				{
					fixtureController.SetDither(0.5f);
					if (IsDummyFixtureComplete(fixtureId, fixtureController))
					{
						effectName = "fx_fixture_put_mark_01";
					}
					else
					{
						CreateNavigationArrow(fixtureController.ViewObject, 0.3f);
						effectName = "fx_fixture_put_mark_01";
					}
					goto IL_03c3;
				}
				fixtureController.SetDither(0f);
				fixtureController.ViewObject.SetActive(value: false);
			}
			effectName = "fx_fixture_put_mark_02";
			IL_03c3:
			_guideFixtureList.Add(fixtureController);
			FixturePutMarkerEffect fixturePutMarkerEffect = ((!_putMarkerEffectList.ContainsKey(fixtureController.GetGridPosition())) ? null : _putMarkerEffectList[fixtureController.GetGridPosition()]);
			if (fixturePutMarkerEffect == null)
			{
				FixturePutMarkerEffect fixturePutMarkerEffect2 = FixturePutMarkerEffect.Create();
				_putMarkerEffectList.Add(fixtureController.GetGridPosition(), fixturePutMarkerEffect2);
				await fixturePutMarkerEffect2.ShowEffect(fixtureController.CurrentGridSize, fixtureController.GlobalPosition, effectName);
			}
			else
			{
				await fixturePutMarkerEffect.ShowEffect(fixtureController.CurrentGridSize, fixtureController.GlobalPosition, effectName);
			}
		}

		private bool IsDummyFixtureComplete(int fixtureId, FixtureController dummyFixture)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(fixtureId).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					FixtureController current = enumerator.Current;
					if (dummyFixture.Center == current.Center)
					{
						goto IL_00b2;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00e8;
			}
			ex2 = null;
			IL_00e8:
			if (enumerator != null)
			{
				flag = false;
				goto IL_0112;
			}
			flag = false;
			goto IL_0121;
			IL_00b2:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0112;
			}
			ex2 = null;
			IL_0121:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_0112:
			enumerator.Dispose();
			goto IL_0121;
		}

		private void CreateNavigationArrow(global::UnityEngine.GameObject targetObj, float offsetY)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				layerComponent.CreateTutorialNavigateArrow(targetObj.transform, offsetY);
			}
		}

		private void DestroyNavigationArrow()
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				layerComponent.DestroyTutorialNavigateArrow();
			}
		}

		public global::UnityEngine.Vector3 GetPutPosition(global::UnityEngine.Vector3 fieldPositionOrigin)
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			if (navigationData != null)
			{
				float x = navigationData.FixturePutPosition.x;
				float y = navigationData.FixturePutPosition.y;
				float z = navigationData.FixturePutPosition.z;
				return new global::UnityEngine.Vector3
				{
					x = fieldPositionOrigin.x + x,
					y = fieldPositionOrigin.y + y,
					z = fieldPositionOrigin.z + z
				};
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.LockAt;
		}

		public void PublishNavigation(global::UnityEngine.Vector3 fieldPositionOrigin, FixtureController target)
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			float x = navigationData.CameraPosition.x;
			float y = navigationData.CameraPosition.y;
			float z = navigationData.CameraPosition.z;
			FocusOnTutorialLayoutEditEventData eventData = new FocusOnTutorialLayoutEditEventData(cameraYaw: navigationData.CameraYaw, onFocusCompleted: () =>
			{
				TutorialGuideController tutorialGuideController = this;
				if (!tutorialGuideController._navigationData.IsNoAnimation)
				{
					tutorialGuideController.ShowNavigation(target);
				}
			}, focusTargetPos: new global::UnityEngine.Vector3
			{
				x = fieldPositionOrigin.x + x,
				y = fieldPositionOrigin.y + y,
				z = fieldPositionOrigin.z + z
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnTutorialLayoutEdit, eventData);
		}

		private void ShowNavigation(FixtureController target)
		{
			new _003C_003Ec__DisplayClass21_0().target = target;
			if (_navigationData == null)
			{
				return;
			}
			foreach (TutorialHousingGuideData.GuideData guideData in _guideDataList.GuideDataList)
			{
				if (guideData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (_navigationData != null)
				{
					continue;
				}
				throw new global::System.NullReferenceException();
			}
		}

		public void PublishTapNavigation(global::UnityEngine.Vector3 fieldPositionOrigin)
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			float x = navigationData.CameraPosition.x;
			float y = navigationData.CameraPosition.y;
			float z = navigationData.CameraPosition.z;
			FocusOnTutorialLayoutEditEventData eventData = new FocusOnTutorialLayoutEditEventData(cameraYaw: navigationData.CameraYaw, onFocusCompleted: ShowTapNavigation, focusTargetPos: new global::UnityEngine.Vector3
			{
				x = fieldPositionOrigin.x + x,
				y = fieldPositionOrigin.y + y,
				z = fieldPositionOrigin.z + z
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FocusOnTutorialLayoutEdit, eventData);
		}

		public void PublishForcusCamera(global::UnityEngine.Vector3 fieldPositionOrigin)
		{
			if (_guideFixtureList.IsNullOrEmpty())
			{
				return;
			}
			foreach (FixtureController guideFixture in _guideFixtureList)
			{
				if (!IsDummyFixtureComplete(guideFixture.FixtureId, guideFixture))
				{
					global::UnityEngine.Vector3 fieldPosition = guideFixture.LayoutData.GetFieldPosition();
				}
			}
		}

		private void ShowTapNavigation()
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			if (navigationData == null || !navigationData.IsMultiPutNavigation)
			{
				return;
			}
			foreach (TutorialHousingGuideData.GuideData guideData in _guideDataList.GuideDataList)
			{
				if (guideData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (_navigationData != null)
				{
					continue;
				}
				throw new global::System.NullReferenceException();
			}
		}

		public void ShowSwipeNavigation()
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			if (navigationData == null || !navigationData.IsMultiPutNavigation)
			{
				return;
			}
			foreach (TutorialHousingGuideData.GuideData guideData in _guideDataList.GuideDataList)
			{
				TutorialHousingNavigationData.NavigationData navigationData2 = _navigationData;
				if (navigationData2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int guideId = guideData.GuideId;
				int dragStartGuideId = navigationData2.DragStartGuideId;
			}
		}

		public void SaveNavigatedData()
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			if (navigationData != null && !navigationData.IsNoAnimation && !_navigatedIds.Contains(navigationData.NavigationGroupId))
			{
				TutorialHousingNavigationData.NavigationData navigationData2 = _navigationData;
				_navigatedIds.Add(navigationData2.NavigationGroupId);
			}
		}

		private GridBound CreateGridBound(FixtureController from, FixtureController to)
		{
			GridBound boundingBox = from.BoundingBox;
			GridBound boundingBox2 = to.BoundingBox;
			GridBound boundingBox3 = from.BoundingBox;
			GridBound boundingBox4 = to.BoundingBox;
			GridBound boundingBox5 = from.BoundingBox;
			GridBound boundingBox6 = to.BoundingBox;
			GridBound boundingBox7 = from.BoundingBox;
			GridBound boundingBox8 = to.BoundingBox;
			GridPosition min = default;
			min = new GridPosition(((boundingBox.Min.X >= boundingBox2.Min.X) ? boundingBox2.Min.X : boundingBox.Min.X) + -3, 0, ((boundingBox3.Min.Z >= boundingBox4.Min.Z) ? boundingBox4.Min.Z : boundingBox3.Min.Z) + -3);
			GridPosition max = default;
			max = new GridPosition(((boundingBox5.Max.X <= boundingBox6.Max.X) ? boundingBox6.Max.X : boundingBox5.Max.X) + 3, 0, ((boundingBox7.Max.Z <= boundingBox8.Max.Z) ? boundingBox8.Max.Z : boundingBox7.Max.Z) + 3);
			GridBound gridBound = default;
			return new GridBound(min, max);
		}

		private GridBound CreateGridBound(GridPosition from, GridPosition to)
		{
			GridPosition min = default;
			min = new GridPosition(((from.X >= to.X) ? to.X : from.X) + -3, 0, ((from.Z >= to.Z) ? to.Z : from.Z) + -2);
			GridPosition max = default;
			max = new GridPosition(((from.X <= to.X) ? to.X : from.X) + 3, 0, ((from.Z <= to.Z) ? to.Z : from.Z) + 4);
			GridBound gridBound = default;
			return new GridBound(min, max);
		}

		public bool IsTutorialGuide()
		{
			return !_guideFixtureList.IsNullOrEmpty();
		}

		public bool IsTutorialNavigation()
		{
			return _navigationData != null;
		}

		public bool IsNotAnimation()
		{
			TutorialHousingNavigationData.NavigationData navigationData = _navigationData;
			if (navigationData != null)
			{
				return navigationData.IsNoAnimation;
			}
			return false;
		}

		public bool IsTutorialGuid()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (_targetDataList.IsNullOrEmpty())
				{
					return false;
				}
				return !_guideFixtureList.IsNullOrEmpty();
			}
			return false;
		}

		public bool CanFinishTutorialGuide(FixtureController target)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (_targetDataList.IsNullOrEmpty())
				{
					return true;
				}
				if (_guideFixtureList.IsNullOrEmpty())
				{
					return true;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator = _guideFixtureList.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					Direction fixtureDirection;
					Direction fixtureDirection2;
					try
					{
						if (enumerator.MoveNext())
						{
							FixtureController dummy = enumerator.Current;
							GridBound boundingBox = target.BoundingBox;
							GridBound boundingBox2 = dummy.BoundingBox;
							if (boundingBox.Min != boundingBox2.Min)
							{
								GridBound boundingBox3 = target.BoundingBox;
								GridBound boundingBox4 = dummy.BoundingBox;
								if (boundingBox3.Max != boundingBox4.Max)
								{
									continue;
								}
							}
							if (target.FixtureDirection == dummy.FixtureDirection)
							{
								flag = true;
								num = 9;
								goto IL_0385;
							}
							TutorialHousingGuideData.GuideData guideData = _targetDataList.FirstOrDefault((TutorialHousingGuideData.GuideData data) =>
							{
								GridPosition center = dummy.Center;
								TutorialHousingGuideData.Position position = data.Position;
								int x = position.X;
								int y = position.Y;
								int z = position.Z;
								GridPosition gridPosition = default;
								return center == new GridPosition(x, y, z);
							});
							if (guideData != null)
							{
								if (guideData.CanAllDirection)
								{
									flag = true;
									num = 9;
									goto IL_0385;
								}
								if (guideData.CanReverse)
								{
									fixtureDirection = target.FixtureDirection;
									fixtureDirection2 = dummy.FixtureDirection;
									goto IL_0306;
								}
							}
							flag = false;
							num = 9;
							goto IL_0385;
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
					flag = false;
					num = 13;
					IL_0385:
					enumerator.Dispose();
					break;
					IL_0306:
					if ((((fixtureDirection & Direction.Right) + 2) & Direction.Right) != fixtureDirection2)
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
					num = 9;
					goto IL_0385;
				}
				return flag && num == 9;
			}
			return true;
		}

		public bool CanFinishTapNavigation(GridPosition target)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (_navigationData == null)
				{
					return true;
				}
				foreach (TutorialHousingGuideData.GuideData targetData in _targetDataList)
				{
					if (targetData == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (_navigationData != null)
					{
						continue;
					}
					throw new global::System.NullReferenceException();
				}
			}
			return true;
		}

		public bool CanFinishSwipeNavigation(GridPosition target)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (_navigationData == null)
				{
					return true;
				}
				if (!IsTutorialGuide())
				{
					return true;
				}
				foreach (TutorialHousingGuideData.GuideData targetData in _targetDataList)
				{
					if (targetData == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (_navigationData != null)
					{
						continue;
					}
					throw new global::System.NullReferenceException();
				}
			}
			return true;
		}

		public bool IsSaveButtonFocus()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId != 5)
				{
					return false;
				}
				if (_guideDataList == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData>.Enumerator enumerator = _guideDataList.GuideDataList.GetEnumerator();
				GridPosition gridPosition = default;
				int num;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current.TargetSectionId != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId)
							{
								continue;
							}
							global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixturesBy = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixturesBy(enumerator.Current.FixtureId);
							if (fixturesBy.Count <= 0)
							{
								num = 8;
								goto IL_030e;
							}
							TutorialHousingGuideData.Position position = enumerator.Current.Position;
							gridPosition = new GridPosition(position.X, position.Y, position.Z);
							using (global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator2 = fixturesBy.GetEnumerator())
							{
								do
								{
									flag = enumerator2.MoveNext();
								}
								while (flag && !(gridPosition == enumerator2.Current.Center));
							}
							goto IL_02d5;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 12;
					IL_030e:
					enumerator.Dispose();
					break;
					IL_02d5:
					if (flag)
					{
						continue;
					}
					num = 8;
					goto IL_030e;
				}
				return num != 8;
			}
			return false;
		}

		public void RemoveGuideFixture()
		{
			foreach (FixtureController guideFixture in _guideFixtureList)
			{
				if (guideFixture == null)
				{
					return;
				}
				guideFixture.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> guideFixtureList = _guideFixtureList;
			int count = guideFixtureList.Count;
			guideFixtureList.Clear();
			MysekaiTutorialUtility.HideAllEditNavigation();
			_navigationData = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.FixturePutMarkerEffect> putMarkerEffect in _putMarkerEffectList)
			{
				putMarkerEffect.Value.HideEffect();
			}
			DestroyNavigationArrow();
		}

		private void SetActiveGuideEffect(FixtureController target, bool isActive)
		{
			GridPosition gridPosition = target.GetGridPosition();
			if (_putMarkerEffectList.ContainsKey(gridPosition))
			{
				FixturePutMarkerEffect fixturePutMarkerEffect = _putMarkerEffectList[gridPosition];
				if (isActive)
				{
					fixturePutMarkerEffect.ShowEffect();
				}
				else
				{
					fixturePutMarkerEffect.HideEffect();
				}
			}
		}

		public void UpdateGuideStatus()
		{
			foreach (FixtureController guideFixture in _guideFixtureList)
			{
				SetActiveGuideEffect(guideFixture, !IsDummyFixtureComplete(guideFixture.FixtureId, guideFixture));
			}
		}

		public void RemoveNavigationData()
		{
			_navigationData = null;
		}

		private void RemoveMarkerEffect()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.GridPosition, global::Sekai.Mysekai.FixturePutMarkerEffect> putMarkerEffect in _putMarkerEffectList)
			{
				if (!global::CP.GameObjectUtility.IsNull(putMarkerEffect.Value))
				{
					UnityEngine.Object.Destroy(putMarkerEffect.Value);
				}
			}
			_putMarkerEffectList.Clear();
		}

		public void ShowUITapNavigate(global::UnityEngine.GameObject targetObj, global::Sekai.UI.CustomButton targetButton = null)
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("Tutorial/TutorialGuide");
			global::Sekai.TutorialGuide guide = global::CP.GameObjectUtility.Instantiate<global::Sekai.TutorialGuide>((obj is null) ? null : (obj as global::UnityEngine.GameObject), global::Sekai.ScreenManager.Instance.GetLayerObject(global::Sekai.DisplayLayerType.Layer_Loading).transform);
			guide.SetupTapNavigate(targetObj, global::UnityEngine.Vector2.zero, () =>
			{
				guide.RestoreTargetButton();
				guide.Kill();
			}, targetButton);
		}

		public void Dispose()
		{
			ct.SafeCancel();
			RemoveGuideFixture();
			RemoveMarkerEffect();
		}
	}
}
