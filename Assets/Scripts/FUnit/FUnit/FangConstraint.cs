using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class FangConstraint : global::UnityEngine.MonoBehaviour
	{
		public const string LeftFangDefaultName = "M_Devil_L";

		public const string RightFangDefaultName = "M_Devil_R";

		[global::UnityEngine.TooltipAttribute("ブレンドシェイプのウェイトを0～1の幅に制限するか否か")]
		public bool clampWeights = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("歯のブレンドシェイプのある口のSkinnedMeshRenderer（普段はM_Mth_B_Def）")]
		private global::UnityEngine.SkinnedMeshRenderer mouthRenderer;

		[global::UnityEngine.TooltipAttribute("牙オブジェクト")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] fangs;

		private const global::System.StringComparison NameComparison = global::System.StringComparison.OrdinalIgnoreCase;

		private BlendShapeVertexUpdater[] vertexUpdaters;

		private float[] blendShapeWeights;

		private bool isInitialized;

		public global::UnityEngine.SkinnedMeshRenderer MouthRenderer => mouthRenderer;

		public global::UnityEngine.Transform[] Fangs
		{
			get
			{
				return fangs;
			}
			set
			{
				fangs = value;
			}
		}

		public void Initialize()
		{
			isInitialized = false;
			string message;
			if (mouthRenderer == null)
			{
				message = "口のSkinnedMeshRendererが指定されていません";
			}
			else
			{
				fangs = CleanUpArray<global::UnityEngine.Transform>(fangs);
				if (fangs.Length != 0)
				{
					global::UnityEngine.Mesh sharedMesh = mouthRenderer.sharedMesh;
					blendShapeWeights = new float[sharedMesh.blendShapeCount];
					vertexUpdaters = BuildVertexUpdaters(sharedMesh, fangs);
					isInitialized = true;
					return;
				}
				message = "牙が指定されていません";
			}
			LogError(message);
			static BlendShapeVertexUpdater[] BuildVertexUpdaters(global::UnityEngine.Mesh mouthMesh, global::UnityEngine.Transform[] fangs)
			{
				int num = fangs.Length;
				BlendShapeVertexUpdater[] array = new BlendShapeVertexUpdater[num];
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						BlendShapeVertexUpdater blendShapeVertexUpdater = BlendShapeVertexUpdater.CreateByClosestPosition(mouthMesh, fangs[(nint)num2].localPosition, ignoreZ: false);
						if ((uint)num3 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num2] = blendShapeVertexUpdater;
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
			static T[] CleanUpArray<T>(T[] items) where T : class
			{
				return RemoveDuplicateItems<T>(RemoveNullItems<T>((items == null) ? global::System.Array.Empty<T>() : items));
			}
			void LogError(string text)
			{
				global::UnityEngine.Debug.LogError("<b>" + name + "</b>: " + text, gameObject);
			}
			static T[] RemoveDuplicateItems<T>(T[] items) where T : class
			{
				int num = items.Length;
				if (num != 1)
				{
					if (num == 2 && items[0] != items[1])
					{
						return items;
					}
					global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(items.Length);
					int num2Local2 = items.Length;
					if (num2Local2 >= 1)
					{
						long num3Local2 = 0L;
						uint num4 = (uint)num2Local2;
						while (true)
						{
							if ((uint)num3Local2 >= num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							T item = items[(nint)num3Local2];
							if (!list.Contains(item))
							{
								list.Add(item);
							}
							int num5 = items.Length;
							if (num3Local2 + 1L >= num5)
							{
								break;
							}
							num3Local2++;
							num4 = (uint)num5;
						}
					}
					return list.ToArray();
				}
				return items;
			}
			static T[] RemoveNullItems<T>(T[] items) where T : class
			{
				int num = items.Length;
				int num9;
				if ((long)((ulong)(uint)num << 32) >= 1L)
				{
					long num2Local3 = (uint)num;
					long num3Local3 = 0L;
					long num4Local2 = num;
					int num5 = 0;
					T val;
					while (true)
					{
						if (num2Local3 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						val = items[(nint)num3Local3];
						if (num4Local2 + -1L == 0L)
						{
							break;
						}
						long num6 = num2Local3 + -1L;
						long num7 = num3Local3 + 1L;
						long num8 = num4Local2 + -1L;
						num5 = ((val != null) ? (num5 + 1) : num5);
						num4Local2 = num8;
						num3Local3 = num7;
						num2Local3 = num6;
					}
					num9 = ((val != null) ? (num5 + 1) : num5);
				}
				else
				{
					num9 = 0;
				}
				T[] arrayLocal2;
				if (num9 == num)
				{
					arrayLocal2 = items;
				}
				else
				{
					arrayLocal2 = new T[num9];
					int num10 = items.Length;
					if (num10 >= 1)
					{
						long num11 = 0L;
						uint num12 = (uint)num10;
						int num13 = 0;
						long num14 = 0L;
						while (true)
						{
							if ((uint)num11 >= num12)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (num13 == num9)
							{
								break;
							}
							T val2 = items[(nint)num11];
							if (val2 != null)
							{
								arrayLocal2[(nint)num14] = val2;
								num12 = (uint)items.Length;
								num14 = (uint)(num13 + 1);
								num13++;
							}
							if (num11 + 1L >= (int)num12)
							{
								break;
							}
							num11++;
						}
					}
				}
				return arrayLocal2;
			}
		}

		public void Initialize(global::UnityEngine.SkinnedMeshRenderer newMouthRenderer)
		{
			mouthRenderer = newMouthRenderer;
			Initialize();
		}

		public void Initialize(global::UnityEngine.SkinnedMeshRenderer newMouthRenderer, global::UnityEngine.Transform[] newFangs)
		{
			mouthRenderer = newMouthRenderer;
			fangs = newFangs;
			Initialize();
		}

		public void Apply()
		{
			if (!isInitialized)
			{
				return;
			}
			BlendShapeVertexUpdater.CacheBlendShapeWeights(mouthRenderer, clampWeights, blendShapeWeights);
			global::UnityEngine.Transform[] array = fangs;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				BlendShapeVertexUpdater[] array2 = vertexUpdaters;
				if ((uint)num2 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array3 = blendShapeWeights;
				array[(nint)num3].localPosition = array2[(nint)num3].ComputeLocalPosition(array3);
				if (num == num2 + 1)
				{
					break;
				}
				array = fangs;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public static bool TryFindMouthRenderer(global::UnityEngine.Transform root, out global::UnityEngine.SkinnedMeshRenderer mouthRenderer)
		{
			mouthRenderer = default;
			global::UnityEngine.Transform transform = root.Find("MODEL/M_Mth_B_Def");
			if (!(transform != null) || !transform.TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out mouthRenderer))
			{
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer;
					while (true)
					{
						skinnedMeshRenderer = componentsInChildren[(nint)num];
						if ("M_Mth_B_Def".Equals(skinnedMeshRenderer.name, global::System.StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						if (num2 + 1 < componentsInChildren.Length)
						{
							num = (uint)(num2 + 1);
							num2++;
							continue;
						}
						mouthRenderer = null;
						return false;
					}
					mouthRenderer = skinnedMeshRenderer;
					return true;
				}
				mouthRenderer = null;
				return false;
			}
			return true;
		}

		public static global::System.Collections.Generic.IList<T> FindDefaultFangs<T>(global::UnityEngine.GameObject rootObject) where T : global::UnityEngine.Component
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(2);
			T[] componentsInChildren = rootObject.GetComponentsInChildren<T>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				bool flag = false;
				bool flag2 = false;
				while (true)
				{
					T item = componentsInChildren[(nint)num];
					string value = item.name;
					if ("M_Devil_L".Equals(value, global::System.StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item);
						flag = true;
					}
					if ("M_Devil_R".Equals(value, global::System.StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item);
						flag2 = true;
					}
					if (flag && flag2)
					{
						return list;
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		private void Start()
		{
			Initialize();
		}

		private void LateUpdate()
		{
			Apply();
		}
	}
}
