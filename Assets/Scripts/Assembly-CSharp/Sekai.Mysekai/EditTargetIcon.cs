using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EditTargetIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsFixtureThumbnail _fixtureThumbnail;

		public int FixtureId
		{
			get
			{
				if (_fixtureThumbnail.gameObject.activeSelf)
				{
					return _fixtureThumbnail.MasterFixture?.id ?? 0;
				}
				return 0;
			}
		}

		public int TextureId
		{
			get
			{
				if (_fixtureThumbnail.gameObject.activeSelf)
				{
					return _fixtureThumbnail.TextureId;
				}
				return 0;
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
			_fixtureThumbnail.gameObject.SetActive(value: false);
		}

		public void ChangeTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData fixtureData)
		{
			_fixtureThumbnail.gameObject.SetActive(value: true);
			_fixtureThumbnail.Setup(fixtureData, global::Sekai.UI.SeType.None);
			_fixtureThumbnail.Interactable = true;
		}

		public void UpdatePlanningQuantity(int remainingQuantity)
		{
			_fixtureThumbnail.UpdateQuantity(remainingQuantity);
		}
	}
}
