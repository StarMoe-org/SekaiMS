using System;
using UnityEngine;

namespace FUnit
{
	public class RenderCharacterTargetInfo
	{
		private readonly global::UnityEngine.GameObject[] renderedObjects;

		private readonly int[] originalLayers;

		public global::UnityEngine.GameObject RootObject { get; }

		public global::UnityEngine.Transform PositionTransform { get; }

		public RenderCharacterTargetInfo(global::UnityEngine.GameObject rootObject, global::UnityEngine.Transform positionTransform)
		{
			RootObject = rootObject;
			PositionTransform = positionTransform;
			renderedObjects = GetRendererGameObjects(rootObject);
			originalLayers = GetLayers(renderedObjects);
			static int[] GetLayers(global::UnityEngine.GameObject[] gameObjects)
			{
				int num = gameObjects.Length;
				int[] array = new int[num];
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = gameObjects[(nint)num2].layer;
						if (num == num3 + 1)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return array;
				}
				return array;
			}
			static global::UnityEngine.GameObject[] GetRendererGameObjects(global::UnityEngine.GameObject gameObject)
			{
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				int num = componentsInChildren.Length;
				global::UnityEngine.GameObject[] arrayLocal2 = new global::UnityEngine.GameObject[num];
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						arrayLocal2[(nint)num2] = componentsInChildren[(nint)num2].gameObject;
						if (num == num3 + 1)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return arrayLocal2;
				}
				return arrayLocal2;
			}
		}

		public void SetGameObjectLayers(int newLayer)
		{
			global::UnityEngine.GameObject[] array = renderedObjects;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if (array[(nint)num2] != null)
				{
					renderedObjects[(nint)num2].layer = newLayer;
				}
				if ((uint)num + -1L == num2)
				{
					break;
				}
				array = renderedObjects;
				num2++;
			}
		}

		public void ResetGameObjectLayers()
		{
			global::UnityEngine.GameObject[] array = renderedObjects;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if (array[(nint)num2] != null)
				{
					global::UnityEngine.GameObject[] array2 = renderedObjects;
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int[] array3 = originalLayers;
					if ((uint)num2 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.GameObject gameObject = array2[(nint)num2];
					if (gameObject is null)
					{
						throw new global::System.NullReferenceException();
					}
					gameObject.layer = array3[(nint)num2];
				}
				if ((uint)num + -1L == num2)
				{
					break;
				}
				array = renderedObjects;
				num2++;
			}
		}
	}
}
