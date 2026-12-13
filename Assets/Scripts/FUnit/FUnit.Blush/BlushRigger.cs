using System;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.Blush
{
	public class BlushRigger : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("プロパティ")]
		public bool updateAutomatically = true;

		[global::UnityEngine.TooltipAttribute("スイッチの移動値にかける倍率")]
		[global::UnityEngine.SerializeField]
		private float switchScale = -100f;

		[global::UnityEngine.HeaderAttribute("オブジェクト")]
		[global::UnityEngine.SerializeField]
		private BlushController blushController;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform blushSwitch;

		private const string BlushRigRootName = "H_3_BlushGrp";

		private const string BlushSwitchName = "C_3_C_BlushSwitch";

		public BlushController Controller
		{
			get
			{
				return blushController;
			}
			set
			{
				blushController = value;
			}
		}

		public void BuildRig(global::UnityEngine.GameObject rootObject = null)
		{
			global::UnityEngine.GameObject gameObject = ((rootObject == null) ? base.gameObject : rootObject);
			DeleteOldRig(gameObject);
			global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject("H_3_BlushGrp");
			gameObject2.transform.parent = gameObject.transform;
			global::UnityEngine.GameObject gameObject3 = new global::UnityEngine.GameObject("C_3_C_BlushSwitch_rot");
			gameObject3.transform.parent = gameObject2.transform;
			global::UnityEngine.GameObject gameObject4 = new global::UnityEngine.GameObject("C_3_C_BlushSwitch");
			gameObject4.transform.parent = gameObject3.transform;
			Initialize(gameObject, gameObject4.transform);
			static void DeleteOldRig(global::UnityEngine.GameObject root)
			{
				global::UnityEngine.Transform transform = root.FindChildByName("H_3_BlushGrp");
				if (transform != null)
				{
					transform.parent = null;
					DestroyGameObject(transform.gameObject);
				}
			}
			static void DestroyGameObject(global::UnityEngine.GameObject obj)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		public void Initialize(global::UnityEngine.GameObject rootObject = null, global::UnityEngine.Transform newBlushSwitch = null)
		{
			if (blushController == null && !TryGetComponent<BlushController>(out blushController))
			{
				global::UnityEngine.Debug.LogError($"<b>{this}</b> : BlushControllerがありません！", gameObject);
				return;
			}
			blushController.updateAutomatically = false;
			if (newBlushSwitch != null)
			{
				blushSwitch = newBlushSwitch;
			}
			else
			{
				blushSwitch = ((rootObject == null) ? gameObject : rootObject).FindChildByName("C_3_C_BlushSwitch");
			}
		}

		public void Apply()
		{
			global::UnityEngine.Transform transform = blushSwitch;
			BlushController blushController = this.blushController;
			float num = switchScale;
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			float blushIntensity;
			if (!(num * localPosition.x < 0f))
			{
				float num2 = num * localPosition.x;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				blushIntensity = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				blushIntensity = 0f;
			}
			blushController.BlushIntensity = blushIntensity;
			this.blushController.Apply();
		}

		private void Start()
		{
			Initialize(gameObject, blushSwitch);
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				Apply();
			}
		}
	}
}
