using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class CharaCostume : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.GameObject facePrefab;

		public global::UnityEngine.Transform headBone;

		private void Awake()
		{
			if (facePrefab == null || headBone == null)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(facePrefab);
			global::UnityEngine.Transform transform = gameObject.transform;
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Transform>.Enumerator enumerator;
			if (transform.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(transform.GetChild(num));
					if (num + 1 >= transform.childCount)
					{
						break;
					}
					num++;
				}
				enumerator = list.GetEnumerator();
			}
			else
			{
				enumerator = list.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Transform current = enumerator.Current;
					current.GetLocalPositionAndRotation(out var localPosition, out var localRotation);
					current.parent = headBone;
					current.SetLocalPositionAndRotation(localPosition, localRotation);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			UnityEngine.Object.Destroy(gameObject);
			global::UnityEngine.Vector4 vector = HeadNormalController.ApplyTo(base.gameObject);
		}
	}
}
