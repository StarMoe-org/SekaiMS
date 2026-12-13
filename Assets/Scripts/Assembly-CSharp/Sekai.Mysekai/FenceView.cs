using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceView : global::UnityEngine.MonoBehaviour
	{
		public enum TutorialPreviewSet
		{
			Default,
			HorizontalStart,
			HorizontalEnd,
			VerticalStart,
			VerticalEnd
		}

		private static MysekaiMaterialBuilder _materialBuilder;

		private static readonly global::UnityEngine.Vector3[] FenceSamplePositions;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.PoleViewData> _poleViewDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PoleViewData>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.WingViewData> _wingViewDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.WingViewData>();

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public global::UnityEngine.MeshFilter[] MeshFilters { get; private set; } = global::System.Array.Empty<global::UnityEngine.MeshFilter>();

		public void Initialize()
		{
			if (_materialBuilder == null)
			{
				_materialBuilder = new MysekaiMaterialBuilder();
			}
			foreach (PoleViewData poleViewData in _poleViewDataList)
			{
				global::UnityEngine.GameObject view = poleViewData.View;
				PoleType poleType = poleViewData.PoleType;
				view.SetActive((poleType == PoleType.LEFT) | (poleType == PoleType.RIGHT));
				global::UnityEngine.Material material = poleViewData.View.GetComponent<global::UnityEngine.MeshRenderer>()?.sharedMaterial;
				if (material != null)
				{
					_materialBuilder.SetRenderQueue(material);
				}
			}
			foreach (WingViewData wingViewData in _wingViewDataList)
			{
				wingViewData.View.SetActive(wingViewData.WingType == WingType.DEFAULT);
				global::UnityEngine.Material material2 = wingViewData.View.GetComponent<global::UnityEngine.MeshRenderer>()?.sharedMaterial;
				if (material2 != null)
				{
					_materialBuilder.SetRenderQueue(material2);
				}
			}
		}

		public void CacheMeshFilters()
		{
			MeshFilters = GetComponentsInChildren<global::UnityEngine.MeshFilter>(includeInactive: true);
		}

		public void HideAll()
		{
			foreach (PoleViewData poleViewData in _poleViewDataList)
			{
				poleViewData.View.SetActive(value: false);
			}
			foreach (WingViewData wingViewData in _wingViewDataList)
			{
				wingViewData.View.SetActive(value: false);
			}
		}

		public void SwitchPole(PoleType poleType, bool active)
		{
			foreach (PoleViewData poleViewData in _poleViewDataList)
			{
				if (poleViewData.PoleType != poleType)
				{
					continue;
				}
				poleViewData.View.SetActive(active);
				break;
			}
		}

		public void SwitchWing(WingType wingType, bool active)
		{
			foreach (WingViewData wingViewData in _wingViewDataList)
			{
				if (wingViewData.WingType != wingType)
				{
					continue;
				}
				wingViewData.View.SetActive(active);
				break;
			}
		}

		public void SetupPreview(int i)
		{
			HideAll();
			SwitchWing(WingType.DEFAULT, active: true);
			SwitchPole(PoleType.RIGHT, active: true);
			if (i == 0)
			{
				SwitchPole(PoleType.LEFT, active: true);
			}
			transform.localPosition = GetFenceSamplePosition(i);
			gameObject.SetActive(value: true);
		}

		public void SetupTutorialPreview(TutorialPreviewSet previewSet)
		{
			HideAll();
			if ((uint)previewSet <= 4u)
			{
				PoleType poleType;
				switch (previewSet)
				{
				case TutorialPreviewSet.HorizontalEnd:
				case TutorialPreviewSet.VerticalStart:
					SwitchWing(WingType.SHORT_LEFT, active: true);
					poleType = PoleType.CENTER;
					break;
				case TutorialPreviewSet.HorizontalStart:
				case TutorialPreviewSet.VerticalEnd:
					SwitchWing(WingType.SHORT_RIGHT, active: true);
					poleType = PoleType.CENTER;
					break;
				default:
					SwitchWing(WingType.DEFAULT, active: true);
					SwitchPole(PoleType.RIGHT, active: true);
					poleType = PoleType.LEFT;
					break;
				}
				SwitchPole(poleType, active: true);
			}
			gameObject.SetActive(value: true);
		}

		private global::UnityEngine.Vector3 GetFenceSamplePosition(int index)
		{
			return FenceSamplePositions[index];
		}

		static FenceView()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[2];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = -0.25f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = 0.25f
			};
			FenceSamplePositions = array;
		}
	}
}
