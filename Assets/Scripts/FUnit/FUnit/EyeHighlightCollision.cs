using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteAlways]
	public class EyeHighlightCollision : global::UnityEngine.MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass12_0
		{
			public global::UnityEngine.Vector4[] eyeOffsets;

			public EyeHighlightCollision _003C_003E4__this;

			public global::UnityEngine.Vector4[] eyeHighlightOffsets;
		}

		[global::UnityEngine.TooltipAttribute("目のレンダラー")]
		[global::UnityEngine.HeaderAttribute("Objects")]
		public global::UnityEngine.Renderer eyeRenderer;

		[global::UnityEngine.TooltipAttribute("瞼のレンダラー（ブレンドシェイプあり）")]
		public global::UnityEngine.SkinnedMeshRenderer eyelidRenderer;

		[global::UnityEngine.TooltipAttribute("ウェイトを0~100%の間に制限するかどうか")]
		public bool clampWeights = true;

		[global::UnityEngine.HeaderAttribute("Highlight")]
		[global::UnityEngine.TooltipAttribute("ハイライトのローカル初期位置")]
		public global::UnityEngine.Vector3 localHighlightInitialPosition;

		[global::UnityEngine.TooltipAttribute("ハイライトの半径")]
		public float highlightRadius = 0.002f;

		[global::UnityEngine.TooltipAttribute("ローカルからUVへのスケール値")]
		public global::UnityEngine.Vector2 localToUVScale = new global::UnityEngine.Vector2
		{
			x = -15f,
			y = 15f
		};

		[global::UnityEngine.HeaderAttribute("Collision")]
		[global::UnityEngine.TooltipAttribute("当たり判定の有効化")]
		public bool enableCollision = true;

		[global::UnityEngine.TooltipAttribute("判定の各線の頂点")]
		public global::UnityEngine.Vector3[] localEdgePoints;

		private BlendShapeVertexUpdater[] vertexUpdaters;

		private float[] blendShapeWeightCache;

		private global::UnityEngine.Vector2[] currentPoints;

		private int eyeLookMaterialIndex;

		public void CopyPropertiesFrom(EyeHighlightCollision source)
		{
			clampWeights = source.clampWeights;
			localHighlightInitialPosition = source.localHighlightInitialPosition;
			highlightRadius = source.highlightRadius;
			localToUVScale = source.localToUVScale;
			enableCollision = source.enableCollision;
			localEdgePoints = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(source.localEdgePoints).ToArray();
		}

		public void Initialize()
		{
			if (eyelidRenderer == null)
			{
				global::UnityEngine.Debug.LogError("瞼のオブジェクトが指定されていません！", gameObject);
				return;
			}
			global::UnityEngine.Mesh sharedMesh = eyelidRenderer.sharedMesh;
			global::UnityEngine.Vector3[] array = localEdgePoints;
			if (array == null)
			{
				localEdgePoints = global::System.Array.Empty<global::UnityEngine.Vector3>();
				array = localEdgePoints;
			}
			vertexUpdaters = BuildVertexUpdaters(sharedMesh, array);
			currentPoints = new global::UnityEngine.Vector2[vertexUpdaters.Length];
			blendShapeWeightCache = new float[sharedMesh.blendShapeCount];
			EyeLookNew componentInParent = GetComponentInParent<EyeLookNew>();
			if (componentInParent != null)
			{
				eyeLookMaterialIndex = FindEyeLookMaterialIndex(componentInParent, eyeRenderer);
			}
			static bool AreMaterialsEqual(UnityEngine.Object a, UnityEngine.Object b)
			{
				if (a == b)
				{
					return true;
				}
				return string.Equals(MaterialUtilities.RemoveInstanceFromMaterialName(a.name), MaterialUtilities.RemoveInstanceFromMaterialName(b.name), global::System.StringComparison.OrdinalIgnoreCase);
			}
			static int FindEyeLookMaterialIndex(EyeLookNew eyeLook, global::UnityEngine.Renderer eyeRenderer)
			{
				global::UnityEngine.Material aLocal2 = ((!global::UnityEngine.Application.isPlaying) ? eyeRenderer.sharedMaterial : eyeRenderer.material);
				EyeLookNew.EyeMaterial[] array2 = (EyeLookNew.EyeMaterial[])eyeLook.EyeMaterials;
				int num;
				if (array2 != null)
				{
					int count = ((global::System.Collections.Generic.ICollection<global::FUnit.EyeLookNew.EyeMaterial>)array2).Count;
					if (count >= 1)
					{
						num = 0;
						while (!AreMaterialsEqual(aLocal2, ((global::System.Collections.Generic.IList<global::FUnit.EyeLookNew.EyeMaterial>)array2)[num].GetMaterial()))
						{
							if (num + 1 == count)
							{
								num = -1;
								break;
							}
							num++;
						}
					}
					else
					{
						num = -1;
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("EyeLookNew must be Initialized before calling EyeHighlightCollision.Initialize!", eyeLook.gameObject);
					num = -1;
				}
				return num;
			}
		}

		public static void CacheBlendShapeWeights(global::UnityEngine.SkinnedMeshRenderer renderer, bool clampWeights, global::System.Collections.Generic.IList<float> weights)
		{
			BlendShapeVertexUpdater.CacheBlendShapeWeights(renderer, clampWeights, weights);
		}

		public static void PerformCollisionChecks(global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightOffsets, float[] blendShapeWeights, EyeHighlightCollision[] highlightColliders)
		{
			int num = highlightColliders.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					EyeHighlightCollision eyeHighlightCollision = highlightColliders[(nint)num2];
					BlendShapeVertexUpdater.ComputeLocalXYPoints(blendShapeWeights, eyeHighlightCollision.vertexUpdaters, eyeHighlightCollision.currentPoints);
					num = highlightColliders.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			if (num < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				EyeHighlightCollision eyeHighlightCollision2 = highlightColliders[(nint)num4];
				int num6 = eyeHighlightCollision2.eyeLookMaterialIndex;
				if ((uint)num6 >= (uint)eyeOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num6 >= (uint)eyeHighlightOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = eyeHighlightCollision2.localHighlightInitialPosition.x;
				float y = eyeHighlightCollision2.localHighlightInitialPosition.y;
				float x2 = eyeHighlightCollision2.localToUVScale.x;
				float y2 = eyeHighlightCollision2.localToUVScale.y;
				float x3 = eyeOffsets[num6].x;
				float y3 = eyeOffsets[num6].y;
				float x4 = eyeHighlightOffsets[num6].x;
				float y4 = eyeHighlightOffsets[num6].y;
				float highlightX = x + (x3 + x4) / x2;
				float highlightY = y + (y3 + y4) / y2;
				if (eyeHighlightCollision2.CheckForCollision(ref highlightX, ref highlightY))
				{
					eyeHighlightOffsets[num6].x = x2 * (highlightX - x) - x3;
					eyeHighlightOffsets[num6].y = y2 * (highlightY - y) - y3;
				}
				if (num5 + 1 >= highlightColliders.Length)
				{
					break;
				}
				num4++;
				num5++;
			}
		}

		public void PerformCollisionChecks(global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightOffsets, float[] blendShapeWeights)
		{
			if (!enableCollision)
			{
				return;
			}
			BlendShapeVertexUpdater[] array = vertexUpdaters;
			if (array == null)
			{
				return;
			}
			BlendShapeVertexUpdater.ComputeLocalXYPoints(blendShapeWeights, array, currentPoints);
			_003C_003Ec__DisplayClass12_0 obj = new _003C_003Ec__DisplayClass12_0
			{
				eyeOffsets = eyeOffsets,
				_003C_003E4__this = this,
				eyeHighlightOffsets = eyeHighlightOffsets
			};
			global::UnityEngine.Vector3 vector = _003CPerformCollisionChecks_003Eg__GetHighlightPositionFromEyeMaterial_007C12_0(ref obj);
			float highlightX = vector.x;
			float highlightY = vector.y;
			if (CheckForCollision(ref highlightX, ref highlightY))
			{
				if (obj.eyeHighlightOffsets == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num = eyeLookMaterialIndex;
				if ((uint)num >= (uint)obj.eyeOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num >= (uint)obj.eyeHighlightOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = localHighlightInitialPosition.x;
				float x2 = localToUVScale.x;
				float x3 = obj.eyeOffsets[num].x;
				obj.eyeHighlightOffsets[num].x = x2 * (highlightX - x) - x3;
				if ((uint)num >= (uint)obj.eyeOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num >= (uint)obj.eyeHighlightOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y = localHighlightInitialPosition.y;
				float y2 = localToUVScale.y;
				float y3 = obj.eyeOffsets[num].y;
				obj.eyeHighlightOffsets[num].y = y2 * (highlightY - y) - y3;
			}
		}

		private static BlendShapeVertexUpdater[] BuildVertexUpdaters(global::UnityEngine.Mesh mesh, global::UnityEngine.Vector3[] localEdgePoints)
		{
			int num = localEdgePoints.Length;
			BlendShapeVertexUpdater[] array = new BlendShapeVertexUpdater[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					BlendShapeVertexUpdater blendShapeVertexUpdater = BlendShapeVertexUpdater.CreateByClosestPosition(mesh, localEdgePoints[(nint)num2]);
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = blendShapeVertexUpdater;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return array;
			}
			return array;
		}

		private bool CheckForCollision(ref float highlightX, ref float highlightY)
		{
			global::UnityEngine.Vector2[] array = currentPoints;
			int num = array.Length;
			bool result;
			if (num < 2)
			{
				result = false;
			}
			else
			{
				float num2 = highlightX;
				float x = array[0].x;
				float num3 = highlightRadius;
				float x2 = array[(nint)(((num & 0x1FFFFFFFFFFFFFFFL) + 2305843009213693951L) & 0x1FFFFFFFFFFFFFFFL)].x;
				float num4 = highlightY;
				long num5 = ((num + -1L <= 1L) ? 1L : (num + -1L));
				result = false;
				long num6 = num5;
				float num7 = x;
				long num8 = 0L;
				while (true)
				{
					if ((uint)(((uint)(num + -1) >= (uint)(num + -2)) ? (num + -2) : (num + -1)) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float num9 = array[(nint)num8].y;
					float x3 = array[(nint)(num8 + 1L)].x;
					float num10 = array[(nint)(num8 + 1L)].y;
					float num11;
					if (num7 > x3)
					{
						num11 = x3;
					}
					else
					{
						float num12 = num7;
						float num13 = num10;
						num10 = num9;
						num9 = num13;
						num11 = num12;
						num7 = x3;
					}
					if (!(((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) - num3 >= num7) && !(num3 + ((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) <= num11) && !(((!(num7 - num11 < 0f)) ? (num7 - num11) : (-(num7 - num11))) < 1E-05f) && !((((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) - num11) * ((num9 - num10) * (1f / (float)global::System.Math.Sqrt((num9 - num10) * (num9 - num10) + (num7 - num11) * (num7 - num11)))) + (num4 - num10) * (1f / (float)global::System.Math.Sqrt((num9 - num10) * (num9 - num10) + (num7 - num11) * (num7 - num11)) * -(num7 - num11)) - num3 >= 0f))
					{
						float num14 = num10 + (((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) - num11) * ((num9 - num10) / (num7 - num11)) + num3 * (num4 - (num10 + (((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) - num11) * ((num9 - num10) / (num7 - num11)))) / ((((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2)) - num11) * ((num9 - num10) * (1f / (float)global::System.Math.Sqrt((num9 - num10) * (num9 - num10) + (num7 - num11) * (num7 - num11)))) + (num4 - num10) * (1f / (float)global::System.Math.Sqrt((num9 - num10) * (num9 - num10) + (num7 - num11) * (num7 - num11)) * -(num7 - num11)));
						result = true;
						num4 = num14;
					}
					if (num6 == 1L)
					{
						break;
					}
					num8++;
					num7 = x3;
					num6 += -1L;
				}
				highlightX = ((!(((!(num2 < x - num3)) ? (x - num3) : num2) > num3 + x2)) ? (num3 + x2) : ((!(num2 < x - num3)) ? (x - num3) : num2));
				highlightY = num4;
			}
			return result;
		}

		private void Start()
		{
			Initialize();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private global::UnityEngine.Vector3 _003CPerformCollisionChecks_003Eg__GetHighlightPositionFromEyeMaterial_007C12_0(ref _003C_003Ec__DisplayClass12_0 P_0)
		{
			global::UnityEngine.Vector4[] array = P_0.eyeOffsets;
			int num = eyeLookMaterialIndex;
			if ((uint)num >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector4[] array2 = P_0.eyeHighlightOffsets;
			if ((uint)num >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = array[num].x;
			float y = array[num].y;
			float x2 = array2[num].x;
			float y2 = array2[num].y;
			global::UnityEngine.Vector2 vector = localToUVScale;
			float x3 = localHighlightInitialPosition.x;
			float y3 = localHighlightInitialPosition.y;
			float z = localHighlightInitialPosition.z;
			return new global::UnityEngine.Vector3
			{
				x = (x + x2) / vector.x + x3,
				y = (y + y2) / vector.y + y3,
				z = z
			};
		}
	}
}
