using CP;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class GridPoleController : global::UnityEngine.MonoBehaviour
	{
		private static class ResourcePath
		{
			public const string LightPole = "Mysekai/Mock/Prefabs/LightPole";
		}

		private FloorGridLightPole _pole1;

		public void Setup(global::UnityEngine.Transform root)
		{
			if (_pole1 == null)
			{
				_pole1 = global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Mysekai/Mock/Prefabs/LightPole"), root).GetComponent<FloorGridLightPole>();
			}
			SetHide();
		}

		public void Refresh(Grid2DModel model, global::Sekai.Mysekai.GridBound fixtureBound, global::Sekai.Mysekai.GridBound roomBound)
		{
			_pole1.SetPosition(fixtureBound, roomBound);
			MaterialLibrary floorMaterialLibrary = MysekaiGridManager.Settings.FloorMaterialLibrary;
			FloorGridLightPole pole = _pole1;
			bool canPlaceFixture = model.CanPlaceFixture;
			pole.SetMaterial(canPlaceFixture ? floorMaterialLibrary.LightPoleBodyMaterialSafe : floorMaterialLibrary.LightPoleBodyMaterialAlert, canPlaceFixture ? floorMaterialLibrary.LightPoleLineMaterialSafe : floorMaterialLibrary.LightPoleLineMaterialAlert);
		}

		public void SetShow()
		{
			_pole1.gameObject.SetActive(value: true);
		}

		public void SetHide()
		{
			_pole1.gameObject.SetActive(value: false);
		}
	}
}
