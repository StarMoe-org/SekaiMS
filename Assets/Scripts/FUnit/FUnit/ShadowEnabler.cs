using UnityEngine;

namespace FUnit
{
	public class ShadowEnabler : global::UnityEngine.MonoBehaviour
	{
		public bool enableShadows;

		private bool lastEnableShadows;

		public void SetShadowsEnabled(bool newEnable)
		{
			enableShadows = newEnable;
			lastEnableShadows = newEnable;
			SetChildrenEnabled(newEnable);
			if (enableShadows)
			{
				global::UnityEngine.Shader.EnableKeyword("GLOBAL_ENABLE_DROP_SHADOW");
			}
			else
			{
				global::UnityEngine.Shader.DisableKeyword("GLOBAL_ENABLE_DROP_SHADOW");
			}
		}

		private void SetChildrenEnabled(bool newEnable)
		{
			int childCount = transform.childCount;
			if (childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				transform.GetChild(num).gameObject.SetActive(newEnable);
				if (childCount == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private void Start()
		{
			SetShadowsEnabled(enableShadows);
		}

		private void Update()
		{
			bool flag = lastEnableShadows;
			bool flag2 = enableShadows;
			if (flag != flag2)
			{
				SetShadowsEnabled(flag2);
			}
		}
	}
}
