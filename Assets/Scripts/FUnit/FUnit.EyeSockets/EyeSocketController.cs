using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit.EyeSockets
{
	[global::UnityEngine.ExecuteAlways]
	public class EyeSocketController : global::UnityEngine.MonoBehaviour
	{
		public enum EyeSocketMode
		{
			Manual,
			Auto
		}

		private struct FloatMapping
		{
			public float scale;

			public float sourceMin;

			public float targetMin;

			public float targetMax;

			public FloatMapping(float sourceMin, float sourceMax, float targetMin, float targetMax)
			{
				float num = ((global::System.Math.Abs((double)sourceMax - (double)sourceMin) > 1E-06) ? ((float)(((double)targetMax - (double)targetMin) / ((double)sourceMax - (double)sourceMin))) : 0f);
				this.scale = num;
				this.sourceMin = sourceMin;
				this.targetMin = targetMin;
				this.targetMax = targetMax;
			}
		}

		[global::UnityEngine.SerializeField]
		private EyeSocketMode mode = EyeSocketMode.Auto;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer eyebrowRenderer;

		[global::UnityEngine.SerializeField]
		private bool clampBlendShapeWeights = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] eyeSocketBones;

		[global::UnityEngine.SerializeField]
		private EyeSocketData eyeSocketData;

		private const string DefaultEyebrowRendererName = "M_Brw_B_Def";

		private float[] blendShapeWeightCache;

		private global::FUnit.BlendShapeVertexUpdater[] vertexUpdaters;

		private float[] currentEyebrowPositions;

		private FloatMapping[] socketToEyebrowMappings;

		private global::UnityEngine.Vector3[] initialSocketBonePositions;

		private bool isInitialized;

		public global::UnityEngine.SkinnedMeshRenderer EyebrowRenderer => eyebrowRenderer;

		public EyeSocketData EyeSocketData => eyeSocketData;

		public bool IsInitialized => isInitialized;

		public void CopyFieldsTo(EyeSocketController target)
		{
			target.mode = mode;
			target.eyebrowRenderer = eyebrowRenderer;
			target.clampBlendShapeWeights = clampBlendShapeWeights;
			target.eyeSocketBones = eyeSocketBones.CopyToArray();
			target.eyeSocketData = eyeSocketData;
		}

		public void FindDefaultEyebrowRenderer()
		{
			eyebrowRenderer = gameObject.FindChildComponentByName<global::UnityEngine.SkinnedMeshRenderer>("M_Brw_B_Def");
			if (eyebrowRenderer == null)
			{
				global::UnityEngine.Debug.LogError(string.Format("<b>{0}</b> : 眉毛レンダラーが見つかりいません: <b>{1}</b>", this, "M_Brw_B_Def"), gameObject);
			}
		}

		[global::UnityEngine.ContextMenu("眼窩のボーンを検出")]
		public void FindEyeSocketBones()
		{
			if (!(eyeSocketData == null))
			{
				EyeSocketData.EyeSocketRecord[] eyeSockets = eyeSocketData.EyeSockets;
				if (eyeSockets == null)
				{
					eyeSocketBones = global::System.Array.Empty<global::UnityEngine.Transform>();
				}
				else if (eyeSockets.Length == 0)
				{
					eyeSocketBones = global::System.Array.Empty<global::UnityEngine.Transform>();
				}
				else
				{
					if (DoSocketBonesMatch(eyeSockets, eyeSocketBones))
					{
						return;
					}
					global::UnityEngine.Transform[] array = eyeSocketBones;
					int num = eyeSockets.Length;
					if (array != null)
					{
						if (array.Length != num)
						{
							eyeSocketBones = new global::UnityEngine.Transform[num];
						}
					}
					else
					{
						eyeSocketBones = new global::UnityEngine.Transform[num];
					}
					global::UnityEngine.GameObject root = gameObject;
					if (num < 1)
					{
						return;
					}
					long num2 = 0L;
					while (true)
					{
						string boneName = eyeSockets[(nint)num2].boneName;
						global::UnityEngine.Transform[] array2 = eyeSocketBones;
						global::UnityEngine.Transform transform = root.FindChildByName(boneName);
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (transform is not null)
						{
							object obj = transform;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						array2[(nint)num2] = transform;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			else
			{
				eyeSocketBones = global::System.Array.Empty<global::UnityEngine.Transform>();
			}
			static bool DoSocketBonesMatch(global::System.Collections.Generic.IList<global::FUnit.EyeSockets.EyeSocketData.EyeSocketRecord> list, global::System.Collections.Generic.IList<global::UnityEngine.Transform> socketBones)
			{
				int count = list.Count;
				if (socketBones != null)
				{
					if (socketBones.Count != count)
					{
						return false;
					}
					if (count >= 1)
					{
						int num3 = 0;
						while (true)
						{
							if (socketBones[num3] == null)
							{
								return false;
							}
							if (socketBones[num3].name != list[num3].boneName)
							{
								return false;
							}
							if (num3 + 1 == count)
							{
								break;
							}
							num3++;
						}
						return true;
					}
					return true;
				}
				return false;
			}
		}

		public bool Initialize()
		{
			if (isInitialized)
			{
				return true;
			}
			if (VerifyData(this))
			{
				global::UnityEngine.Mesh sharedMesh = eyebrowRenderer.sharedMesh;
				float[] array = new float[sharedMesh.blendShapeCount];
				global::UnityEngine.Matrix4x4 inverseBindPose = sharedMesh.bindposes[0].inverse;
				EyeSocketData.EyeSocketRecord[] eyeSockets = eyeSocketData.EyeSockets;
				int num = eyeSockets.Length;
				global::FUnit.BlendShapeVertexUpdater[] array2 = new global::FUnit.BlendShapeVertexUpdater[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						global::FUnit.BlendShapeVertexUpdater blendShapeVertexUpdater = global::FUnit.BlendShapeVertexUpdater.CreateByClosestPosition(sharedMesh, inverseBindPose.MultiplyPoint(eyeSockets[(nint)num2].eyebrowPoint));
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num2] = blendShapeVertexUpdater;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
				float[] array3 = new float[num];
				FloatMapping[] array4 = RebuildMappings(eyeSockets, ref inverseBindPose);
				FindEyeSocketBones();
				global::UnityEngine.Vector3[] array5 = new global::UnityEngine.Vector3[num];
				if (num >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						array5[(nint)num3] = eyeSocketBones[(nint)num3].localPosition;
						if (num == num4 + 1)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				blendShapeWeightCache = array;
				vertexUpdaters = array2;
				currentEyebrowPositions = array3;
				socketToEyebrowMappings = array4;
				initialSocketBonePositions = array5;
				isInitialized = true;
				return true;
			}
			return false;
			static bool VerifyData(EyeSocketController controller)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = controller.eyebrowRenderer;
				if (!(skinnedMeshRenderer == null))
				{
					if (skinnedMeshRenderer.sharedMesh == null)
					{
						global::UnityEngine.Debug.LogError(string.Format("<b>{0}</b> : {1} にブレンドシェイプがありません！", controller, "eyebrowRenderer"), controller.gameObject);
						return false;
					}
					if (skinnedMeshRenderer.sharedMesh.blendShapeCount == 0)
					{
						global::UnityEngine.Debug.LogError(string.Format("<b>{0}</b> : {1} にブレンドシェイプがありません！", controller, "eyebrowRenderer"), controller.gameObject);
						return false;
					}
					string format;
					if (controller.eyeSocketData == null)
					{
						format = "<b>{0}</b> : 眼窩情報のアセットがありません！";
					}
					else
					{
						EyeSocketData.EyeSocketRecord[] eyeSockets2 = controller.eyeSocketData.EyeSockets;
						if (eyeSockets2 != null)
						{
							int num5 = eyeSockets2.Length;
							if (num5 == 0)
							{
								format = "<b>{0}</b> : 眼窩情報がありません！";
							}
							else
							{
								if (num5 < 1)
								{
									return true;
								}
								long num6 = 0L;
								while (!string.IsNullOrWhiteSpace(eyeSockets2[(nint)num6].boneName))
								{
									if (num6 + 1L >= eyeSockets2.Length)
									{
										return true;
									}
									num6++;
								}
								format = "<b>{0}</b> : 眼窩ボーン名が無効です！";
							}
						}
						else
						{
							format = "<b>{0}</b> : 眼窩情報がありません！";
						}
					}
					global::UnityEngine.Debug.LogError(string.Format(format, controller), controller.gameObject);
					return false;
				}
				global::UnityEngine.Debug.LogError(string.Format("<b>{0}</b> : {1} にブレンドシェイプがありません！", controller, "eyebrowRenderer"), controller.gameObject);
				return false;
			}
		}

		[global::UnityEngine.ContextMenu("Reset socket bone positions")]
		public void ResetSocketPositions()
		{
			if (!isInitialized)
			{
				return;
			}
			global::UnityEngine.Transform[] array = eyeSocketBones;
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
				global::UnityEngine.Vector3[] array2 = initialSocketBonePositions;
				if ((uint)num2 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Transform transform = array[(nint)num3];
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				transform.localPosition = array2[(nint)num3];
				if (num == num2 + 1)
				{
					break;
				}
				array = eyeSocketBones;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Apply()
		{
			if (mode != EyeSocketMode.Auto || !isInitialized || eyebrowRenderer == null || eyebrowRenderer.sharedMesh == null)
			{
				return;
			}
			global::FUnit.BlendShapeVertexUpdater.CacheBlendShapeWeights(eyebrowRenderer, clampBlendShapeWeights, blendShapeWeightCache);
			int num = eyeSocketBones.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				global::FUnit.BlendShapeVertexUpdater[] array = vertexUpdaters;
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] blendShapeWeights = blendShapeWeightCache;
				currentEyebrowPositions[(nint)num2] = array[(nint)num2].ComputeLocalXY(blendShapeWeights).y;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
			if (num < 1)
			{
				return;
			}
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				FloatMapping[] array2 = socketToEyebrowMappings;
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array3 = currentEyebrowPositions;
				if ((uint)num3 >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float scale = array2[(nint)num4].scale;
				float sourceMin = array2[(nint)num4].sourceMin;
				float num5 = array3[(nint)num4];
				float targetMin = array2[(nint)num4].targetMin;
				float targetMax = array2[(nint)num4].targetMax;
				global::UnityEngine.Vector3[] array4 = initialSocketBonePositions;
				if ((uint)num3 >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Transform transform = eyeSocketBones[(nint)num4];
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = array4[(nint)num4].x;
				float z = array4[(nint)num4].z;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x,
					y = ((targetMin + scale * (num5 - sourceMin) < targetMin) ? targetMin : ((!(targetMin + scale * (num5 - sourceMin) > targetMax)) ? (targetMin + scale * (num5 - sourceMin)) : targetMax)),
					z = z
				};
				if (num == num3 + 1)
				{
					break;
				}
				num4 = (uint)(num3 + 1);
				num3++;
			}
		}

		private static FloatMapping[] RebuildMappings(EyeSocketData.EyeSocketRecord[] eyeSockets, ref global::UnityEngine.Matrix4x4 inverseBindPose)
		{
			FloatMapping[] array;
			if (eyeSockets != null)
			{
				int num = eyeSockets.Length;
				array = new FloatMapping[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						float x = eyeSockets[(nint)num2].eyebrowPoint.x;
						float z = eyeSockets[(nint)num2].eyebrowPoint.z;
						float browYMin = eyeSockets[(nint)num2].browYMin;
						float browYMax = eyeSockets[(nint)num2].browYMax;
						float socketYMin = eyeSockets[(nint)num2].socketYMin;
						float socketYMax = eyeSockets[(nint)num2].socketYMax;
						global::UnityEngine.Vector3 vector = inverseBindPose.MultiplyPoint(new global::UnityEngine.Vector3
						{
							x = x,
							y = browYMin,
							z = z
						});
						global::UnityEngine.Vector3 vector2 = inverseBindPose.MultiplyPoint(new global::UnityEngine.Vector3
						{
							x = x,
							y = browYMax,
							z = z
						});
						FloatMapping floatMapping = default;
						array[(nint)num2] = new FloatMapping(vector.y, vector2.y, socketYMin, socketYMax);
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			else
			{
				array = global::System.Array.Empty<FloatMapping>();
			}
			return array;
		}

		private void Start()
		{
			Initialize();
		}

		private void LateUpdate()
		{
			if (mode == EyeSocketMode.Auto)
			{
				Apply();
			}
		}
	}
}
