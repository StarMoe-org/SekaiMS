using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class FloorGridLightPole : global::UnityEngine.MonoBehaviour
	{
		private const float SCALE_OFFSET_Y = 0.002f;

		private const float SCALE_OFFSET_XZ = 0.002f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject root;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer bodyRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer[] lineRenderers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineLD;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineLU;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineRD;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineRU;

		public void SetPosition(global::Sekai.Mysekai.GridBound fixtureBound, global::Sekai.Mysekai.GridBound roomBound)
		{
			global::Sekai.Mysekai.LocationData location = fixtureBound.Min.GetLocation();
			global::Sekai.Mysekai.LocationData location2 = fixtureBound.Max.GetLocation();
			root.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = (location.Min.x + location2.Max.x) * 0.5f,
				z = (location.Min.z + location2.Max.z) * 0.5f
			};
			lineLD.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = location.Min.x,
				z = location.Min.z
			};
			lineLU.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = location.Min.x,
				z = location2.Max.z
			};
			lineRD.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = location2.Max.x,
				z = location.Min.z
			};
			lineRU.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = location2.Max.x,
				z = location2.Max.z
			};
			global::Sekai.Mysekai.LocationData location3 = roomBound.Max.GetLocation();
			global::Sekai.Mysekai.LocationData location4 = roomBound.Min.GetLocation();
			root.transform.localScale = new global::UnityEngine.Vector3
			{
				x = location2.Max.x - location.Min.x + 0.002f,
				y = location3.Max.y - location4.Min.y + 0.002f,
				z = location2.Max.z - location.Min.z + 0.002f
			};
			lineLD.transform.localScale = new global::UnityEngine.Vector3
			{
				x = location2.Max.x - location.Min.x + 0.002f,
				y = location3.Max.y - location4.Min.y + 0.002f,
				z = location2.Max.z - location.Min.z + 0.002f
			};
			lineLU.transform.localScale = new global::UnityEngine.Vector3
			{
				x = location2.Max.x - location.Min.x + 0.002f,
				y = location3.Max.y - location4.Min.y + 0.002f,
				z = location2.Max.z - location.Min.z + 0.002f
			};
			lineRD.transform.localScale = new global::UnityEngine.Vector3
			{
				x = location2.Max.x - location.Min.x + 0.002f,
				y = location3.Max.y - location4.Min.y + 0.002f,
				z = location2.Max.z - location.Min.z + 0.002f
			};
			lineRU.transform.localScale = new global::UnityEngine.Vector3
			{
				x = location2.Max.x - location.Min.x + 0.002f,
				y = location3.Max.y - location4.Min.y + 0.002f,
				z = location2.Max.z - location.Min.z + 0.002f
			};
		}

		public void SetMaterial(global::UnityEngine.Material bodyMaterial, global::UnityEngine.Material lineMaterial)
		{
			bodyRenderer.sharedMaterial = bodyMaterial;
			global::UnityEngine.MeshRenderer[] array = lineRenderers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].sharedMaterial = lineMaterial;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
