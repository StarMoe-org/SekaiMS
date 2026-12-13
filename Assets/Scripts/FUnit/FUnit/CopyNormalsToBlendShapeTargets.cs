using System;
using UnityEngine;

namespace FUnit
{
	public static class CopyNormalsToBlendShapeTargets
	{
		private class BlendShapeFrame
		{
			public readonly global::UnityEngine.Vector3[] deltaVertices;

			public readonly global::UnityEngine.Vector3[] deltaNormals;

			public readonly global::UnityEngine.Vector3[] deltaTangents;

			public readonly float weight;

			public BlendShapeFrame(global::UnityEngine.Mesh mesh, int shapeIndex, int frameIndex)
			{
				weight = mesh.GetBlendShapeFrameWeight(shapeIndex, frameIndex);
				int vertexCount = mesh.vertexCount;
				deltaVertices = new global::UnityEngine.Vector3[vertexCount];
				deltaNormals = new global::UnityEngine.Vector3[vertexCount];
				deltaTangents = new global::UnityEngine.Vector3[vertexCount];
				mesh.GetBlendShapeFrameVertices(shapeIndex, frameIndex, deltaVertices, deltaNormals, deltaTangents);
			}

			public void FixNormalsAtSamePositions(float threshold)
			{
				global::UnityEngine.Vector3[] array = deltaVertices;
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					float x = array[(nint)num2].x;
					float y = array[(nint)num2].y;
					float z = array[(nint)num2].z;
					if (x * x + y * y + z * z <= threshold * threshold)
					{
						global::UnityEngine.Vector3[] array2 = deltaNormals;
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num2] = global::UnityEngine.Vector3.zero;
						global::UnityEngine.Vector3[] array3 = deltaTangents;
						if ((uint)num2 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)num2] = global::UnityEngine.Vector3.zero;
					}
					if ((uint)num + -1L == num2)
					{
						return;
					}
					array = deltaVertices;
					if (array == null)
					{
						break;
					}
					num2++;
				}
				throw new global::System.NullReferenceException();
			}
		}

		private class BlendShapeTarget
		{
			private readonly string name;

			private readonly BlendShapeFrame[] frames;

			public BlendShapeTarget(global::UnityEngine.Mesh mesh, int shapeIndex)
			{
				int blendShapeFrameCount = mesh.GetBlendShapeFrameCount(shapeIndex);
				BlendShapeFrame[] array = new BlendShapeFrame[blendShapeFrameCount];
				if (blendShapeFrameCount >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						BlendShapeFrame blendShapeFrame = new BlendShapeFrame(mesh, shapeIndex, num);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (blendShapeFrame != null && !(blendShapeFrame is BlendShapeFrame))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = blendShapeFrame;
						if ((uint)blendShapeFrameCount == num2 + 1L)
						{
							break;
						}
						num++;
						num2++;
					}
					name = mesh.GetBlendShapeName(shapeIndex);
					frames = array;
				}
				else
				{
					name = mesh.GetBlendShapeName(shapeIndex);
					frames = array;
				}
			}

			public void FixNormalsAtSamePositions(float threshold)
			{
				BlendShapeFrame[] array = frames;
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].FixNormalsAtSamePositions(threshold);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}

			public void AddToMesh(global::UnityEngine.Mesh mesh)
			{
				BlendShapeFrame[] array = frames;
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					BlendShapeFrame blendShapeFrame = array[(nint)num];
					mesh.AddBlendShapeFrame(name, blendShapeFrame.weight, blendShapeFrame.deltaVertices, blendShapeFrame.deltaNormals, blendShapeFrame.deltaTangents);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public static void FixNormalsAtSamePosition(global::UnityEngine.Mesh mesh, float threshold = 0.001f)
		{
			int blendShapeCount = mesh.blendShapeCount;
			BlendShapeTarget[] array = new BlendShapeTarget[blendShapeCount];
			if (blendShapeCount >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					BlendShapeTarget blendShapeTarget = new BlendShapeTarget(mesh, num);
					blendShapeTarget.FixNormalsAtSamePositions(threshold);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (blendShapeTarget is BlendShapeTarget)
					{
						array[(nint)num2] = blendShapeTarget;
						if ((uint)blendShapeCount == num2 + 1L)
						{
							break;
						}
						num++;
						num2++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				mesh.ClearBlendShapes();
			}
			else
			{
				mesh.ClearBlendShapes();
			}
			if (array.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					array[(nint)num3].AddToMesh(mesh);
					if (num4 + 1 >= array.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				mesh.UploadMeshData(markNoLongerReadable: false);
			}
			else
			{
				mesh.UploadMeshData(markNoLongerReadable: false);
			}
		}
	}
}
