using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CP;
using JetBrains.Annotations;
using NaughtyAttributes;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class MysekaiGridManager : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>, global::System.IDisposable
	{
		private static class ResourcePath
		{
			public const string SETTINGS = "Data/MysekaiGridSettings";
		}

		private bool _isRegisterEvent;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiSiteType, global::Sekai.Mysekai.HUD.MysekaiGridController> _gridControllers = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiSiteType, global::Sekai.Mysekai.HUD.MysekaiGridController>();

		private static MysekaiGridSettings _settings;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public GridColorProfile CurrentProfile { get; private set; }

		public static MysekaiGridSettings Settings
		{
			get
			{
				if (_settings == null)
				{
					_settings = global::UnityEngine.Resources.Load<MysekaiGridSettings>("Data/MysekaiGridSettings");
					if (!(_settings == null))
					{
						return _settings;
					}
					global::CP.LogUtility.LogError("ロードに失敗しました : " + "Data/MysekaiGridSettings");
				}
				return _settings;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public MysekaiGridController GetOrCreateController(global::Sekai.MysekaiSiteType siteType, global::UnityEngine.Transform parent, global::Sekai.Mysekai.GridBound bound)
		{
			MysekaiGridController mysekaiGridController;
			if (_gridControllers.TryGetValue(siteType, out var value))
			{
				mysekaiGridController = value;
			}
			else
			{
				mysekaiGridController = MysekaiGridController.Create(siteType, parent, bound);
				if (!(mysekaiGridController != null))
				{
					return mysekaiGridController;
				}
				_gridControllers.Add(siteType, mysekaiGridController);
			}
			return mysekaiGridController;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private MysekaiGridController GetController(global::Sekai.MysekaiSiteType siteType, bool errorLog = true)
		{
			if (_gridControllers.TryGetValue(siteType, out var value))
			{
				return value;
			}
			if (errorLog)
			{
				global::CP.LogUtility.LogError($"グリッドのコントローラーがまだ作成されていません {siteType}");
			}
			return null;
		}

		public void RemoveGridController(global::Sekai.MysekaiSiteType siteType)
		{
			if (_gridControllers.TryGetValue(siteType, out var value))
			{
				bool flag = _gridControllers.Remove(siteType);
				value.Dispose();
				global::CP.GameObjectUtility.Destroy(value.gameObject);
			}
		}

		public void UpdateGridColor([JetBrains.Annotations.NotNull] GridColorProfile profile)
		{
			CurrentProfile = profile;
			Settings.CreateMaterialClone();
			Settings.SetColor(profile);
		}

		public void Dispose()
		{
			_settings?.DisposeMaterialClone();
			DisposeEvents();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiSiteType, global::Sekai.Mysekai.HUD.MysekaiGridController> gridController in _gridControllers)
			{
				if (!(gridController.Value == null))
				{
					gridController.Value.Dispose();
				}
			}
		}

		public void RegisterEvents()
		{
			if (!_isRegisterEvent)
			{
				_isRegisterEvent = true;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.ShowGrid, OnShowGridEventReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.HideGrid, OnHideGridEventReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.LayoutEdit, OnReceivedLayoutEdit);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.ChangeGridSettings, OnChangeGridSettingsReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.ChangeLayoutType, OnChangeLayoutTypeReceived);
			}
		}

		public void DisposeEvents()
		{
			if (_isRegisterEvent)
			{
				_isRegisterEvent = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.ShowGrid, OnShowGridEventReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.HideGrid, OnHideGridEventReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.LayoutEdit, OnReceivedLayoutEdit);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.ChangeGridSettings, OnChangeGridSettingsReceived);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.ChangeLayoutType, OnChangeLayoutTypeReceived);
			}
		}

		public void OnShowGridEventReceived(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.ShowGridEventData && obj is global::Sekai.Mysekai.ShowGridEventData showGridEventData)
			{
				GetController(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)?.SetShow(showGridEventData.LayoutType);
			}
		}

		public void OnHideGridEventReceived(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.HideGridEventData)
			{
				global::Sekai.Mysekai.HideGridEventData hideGridEventData = obj as global::Sekai.Mysekai.HideGridEventData;
				GetController(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)?.SetHide();
			}
		}

		public void OnReceivedLayoutEdit(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.LayoutEditEventData && obj is global::Sekai.Mysekai.LayoutEditEventData data)
			{
				GetController(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)?.UpdateLightPole(data);
			}
		}

		private void OnChangeGridSettingsReceived(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			GetController(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType, errorLog: false)?.RefreshGridView(updateTile: false, updateLine: true);
		}

		private void OnChangeLayoutTypeReceived(global::Sekai.Mysekai.MysekaiEventDataBase obj)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == global::Sekai.Mysekai.GameStateType.Edit && obj != null && obj is global::Sekai.Mysekai.ChangeEditLayoutEventData && obj is global::Sekai.Mysekai.ChangeEditLayoutEventData changeEditLayoutEventData)
			{
				GetController(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)?.ChangeLayoutType(changeEditLayoutEventData.Next);
			}
		}

		protected override void OnDestroy()
		{
			Dispose();
			base.OnDestroy();
		}
	}
}
