using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FUnit.GameObjectExtensions;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public class AverageEdgeNormals : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct MeshNormals
		{
			public global::UnityEngine.Mesh mesh;

			public global::UnityEngine.Vector3[] normals;

			public MeshNormals(global::UnityEngine.Mesh mesh, global::System.Collections.Generic.IList<global::UnityEngine.Vector3> normals)
			{
				this.mesh = mesh;
				this.normals = normals.CopyToArray();
			}
		}

		internal readonly struct VertexInfo
		{
			public struct MeshVertexInfo
			{
				public int meshIndex;

				public int vertexIndex;

				public MeshVertexInfo(int meshIndex, int vertexIndex)
				{
					this.meshIndex = meshIndex;
					this.vertexIndex = vertexIndex;
				}
			}

			public readonly MeshVertexInfo[] meshVertexInfo;

			public VertexInfo(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.VertexInfo.MeshVertexInfo> meshVertexInfos)
			{
				meshVertexInfo = meshVertexInfos.CopyToArray();
			}
		}

		internal readonly struct MeshInfo
		{
			public readonly global::UnityEngine.Mesh mesh;

			public readonly global::UnityEngine.Vector3[] vertices;

			public readonly global::UnityEngine.Vector3[] normals;

			public MeshInfo(global::UnityEngine.Mesh mesh)
			{
				this.mesh = mesh;
				vertices = mesh.vertices.CopyToArray();
				normals = mesh.normals.CopyToArray();
			}

			public MeshInfo(global::UnityEngine.Mesh mesh, global::System.Collections.Generic.IList<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.IList<global::UnityEngine.Vector3> normals)
			{
				this.mesh = mesh;
				this.vertices = vertices.CopyToArray();
				this.normals = normals.CopyToArray();
			}

			public static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> BuildMeshInfos(global::System.Collections.Generic.IList<global::UnityEngine.Mesh> meshes)
			{
				global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshInfo> list;
				global::System.Collections.Generic.IEnumerator<global::UnityEngine.Mesh> enumerator;
				global::System.Exception ex2;
				if (meshes != null)
				{
					if (meshes.Count == 0)
					{
						return global::System.Array.Empty<MeshInfo>();
					}
					list = new global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshInfo>(meshes.Count);
					enumerator = meshes.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							global::UnityEngine.Mesh current = enumerator.Current;
							MeshInfo meshInfo = default;
							list.Add(new MeshInfo(current));
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						goto IL_0104;
					}
					ex2 = null;
				}
				else
				{
					return global::System.Array.Empty<MeshInfo>();
				}
				IL_0104:
				enumerator?.Dispose();
				if (ex2 == null)
				{
					return list;
				}
				throw ex2;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass4_0
		{
			public float positionThreshold;

			public global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> copyTargetMeshInfos;
		}

		[global::UnityEngine.SerializeField]
		private string[] objectsToAverage;

		[global::UnityEngine.SerializeField]
		private string[] copyTargets;

		[global::UnityEngine.SerializeField]
		private float positionThreshold = 0.0001f;

		[global::UnityEngine.SerializeField]
		private MeshNormals[] averagedMeshNormals;

		public static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> AverageEdgeVertexNormals(global::System.Collections.Generic.IList<global::UnityEngine.Mesh> meshesToAverage, global::System.Collections.Generic.IList<global::UnityEngine.Mesh> copyTargetMeshes, float positionThreshold)
		{
			global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> list = MeshInfo.BuildMeshInfos(meshesToAverage);
			_003C_003Ec__DisplayClass4_0 obj = new _003C_003Ec__DisplayClass4_0
			{
				positionThreshold = positionThreshold
			};
			_003CAverageEdgeVertexNormals_003Eg__AverageNormalsAndApplyToVertices_007C4_1(list, _003CAverageEdgeVertexNormals_003Eg__GetSharedPositionVertexInfo_007C4_0(list, ref obj));
			global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> copyTargetMeshInfos = MeshInfo.BuildMeshInfos(copyTargetMeshes);
			_003C_003Ec__DisplayClass4_0 obj2 = new _003C_003Ec__DisplayClass4_0
			{
				positionThreshold = obj.positionThreshold,
				copyTargetMeshInfos = copyTargetMeshInfos
			};
			global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> list2 = _003CAverageEdgeVertexNormals_003Eg__CopySharedNormals_007C4_2(list, ref obj2);
			ApplyNormalsToMeshes(list2);
			return list2;
		}

		[global::UnityEngine.ContextMenu("法線を平均化")]
		public void AverageEdgeVertexNormals()
		{
			averagedMeshNormals = AverageEdgeVertexNormals(gameObject, objectsToAverage, copyTargets, positionThreshold).CopyToArray();
			ApplyNormalsToMeshes(averagedMeshNormals);
		}

		private static VertexInfo FindVerticesWithPosition(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> meshInfos, global::UnityEngine.Vector3 position, float positionThreshold)
		{
			global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.VertexInfo.MeshVertexInfo> list = new global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.VertexInfo.MeshVertexInfo>();
			long num = 0L;
			int num2 = 0;
			uint num3 = 0u;
			while (num < meshInfos.Count)
			{
				MeshInfo meshInfo = meshInfos[num2];
				int num4 = meshInfo.vertices.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					uint num6 = (uint)num4;
					int num7 = 0;
					int num8 = 0;
					while (true)
					{
						if ((uint)num5 >= num6)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x = meshInfo.vertices[num7].x;
						float y = meshInfo.vertices[num7].y;
						float z = meshInfo.vertices[num7].z;
						if ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y) + (z - position.z) * (z - position.z) <= positionThreshold * positionThreshold)
						{
							list.Add(new VertexInfo.MeshVertexInfo
							{
								meshIndex = num2,
								vertexIndex = (num8 | (int)num3)
							});
						}
						int num9 = meshInfo.vertices.Length;
						if (num5 + 1L >= num9)
						{
							break;
						}
						num5++;
						num6 = (uint)num9;
						num7++;
						num8++;
					}
				}
				num2++;
				num3 = (uint)((ulong)(num + 1L) >> 32);
				num++;
			}
			VertexInfo vertexInfo = default;
			return new VertexInfo(list);
		}

		private static bool IsVertexSharedByMultipleMeshes(VertexInfo vertexInfo)
		{
			int num = vertexInfo.meshVertexInfo.Length;
			if (num >= 2)
			{
				int meshIndex = vertexInfo.meshVertexInfo[0].meshIndex;
				int num2 = 2;
				int meshIndex2;
				while (true)
				{
					meshIndex2 = vertexInfo.meshVertexInfo[num2 + -1].meshIndex;
					if (num == num2)
					{
						break;
					}
					if (meshIndex2 == meshIndex)
					{
						num2++;
						continue;
					}
					return meshIndex2 != meshIndex;
				}
				return meshIndex2 != meshIndex;
			}
			return false;
		}

		private static void ApplyNormalsToMeshes(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> meshNormals)
		{
			foreach (MeshNormals meshNormal in meshNormals)
			{
				if (meshNormal.mesh.normals.Length == meshNormal.normals.Length)
				{
					meshNormal.mesh.normals = meshNormal.normals;
				}
				else
				{
					global::UnityEngine.Debug.LogError("AverageEdgeNormals: メッシュの法線数と平均化された法線数が一致しません\n" + $"メッシュ名: <b>{meshNormal.mesh.name}</b>  メッシュの法線数: <b>{meshNormal.mesh.normals.Length}</b>  " + $"平均化された法線数: <b>{meshNormal.normals.Length}</b>", meshNormal.mesh);
				}
			}
			foreach (MeshNormals meshNormal2 in meshNormals)
			{
				CopyNormalsToBlendShapeTargets.FixNormalsAtSamePosition(meshNormal2.mesh);
			}
		}

		private static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> AverageEdgeVertexNormals(global::UnityEngine.GameObject root, global::System.Collections.Generic.IList<string> averageObjectPatterns, global::System.Collections.Generic.IList<string> copyTargetPatterns, float positionThreshold)
		{
			return AverageEdgeVertexNormals(FindMeshesByPatterns(root, averageObjectPatterns), FindMeshesByPatterns(root, copyTargetPatterns), positionThreshold);
			static global::System.Collections.Generic.IEnumerable<global::UnityEngine.Mesh> FindMeshesByPattern(global::UnityEngine.GameObject rootObject, string pattern)
			{
				global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> list = rootObject.FindChildComponentsByRegularExpression<global::UnityEngine.SkinnedMeshRenderer>(pattern);
				global::System.Collections.Generic.List<global::UnityEngine.MeshFilter> list2 = rootObject.FindChildComponentsByRegularExpression<global::UnityEngine.MeshFilter>(pattern);
				int count = list.Count;
				global::System.Collections.Generic.List<global::UnityEngine.Mesh> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>(list2.Count + count);
				foreach (global::UnityEngine.SkinnedMeshRenderer item in list)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Mesh> list4 = TryToAddMesh(list3, item.sharedMesh);
				}
				foreach (global::UnityEngine.MeshFilter item2 in list2)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Mesh> list5 = TryToAddMesh(list3, item2.sharedMesh);
				}
				return list3;
			}
			static global::System.Collections.Generic.IList<global::UnityEngine.Mesh> FindMeshesByPatterns(global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<string> patterns)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Mesh> listLocal2 = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();
				int count = patterns.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						listLocal2.AddRange(FindMeshesByPattern(rootObject, patterns[num]));
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					return listLocal2;
				}
				return listLocal2;
			}
			static global::System.Collections.Generic.List<global::UnityEngine.Mesh> TryToAddMesh(global::System.Collections.Generic.List<global::UnityEngine.Mesh> output, global::UnityEngine.Mesh mesh)
			{
				if (mesh != null)
				{
					if (output.Contains(mesh))
					{
						return output;
					}
					output.Add(mesh);
				}
				return output;
			}
		}

		private void Start()
		{
			AverageEdgeVertexNormals();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static void _003CAverageEdgeVertexNormals_003Eg__AverageNormalsAndApplyToVertices_007C4_1(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> sourceItems, global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.VertexInfo> vertexInfos)
		{
			global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> list = _003CAverageEdgeVertexNormals_003Eg__BuildMeshNormals_007C4_3(sourceItems);
			foreach (VertexInfo vertexInfo in vertexInfos)
			{
				global::UnityEngine.Vector3 vector = _003CAverageEdgeVertexNormals_003Eg__AverageNormal_007C4_4(sourceItems, vertexInfo.meshVertexInfo);
				int num = vertexInfo.meshVertexInfo.Length;
				if (num < 1)
				{
					continue;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					VertexInfo.MeshVertexInfo meshVertexInfo = vertexInfo.meshVertexInfo[(nint)num3];
					list[meshVertexInfo.meshIndex].normals[meshVertexInfo.vertexIndex] = vector;
					num = vertexInfo.meshVertexInfo.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			foreach (MeshNormals item in list)
			{
				item.mesh.normals = item.normals;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.VertexInfo> _003CAverageEdgeVertexNormals_003Eg__GetSharedPositionVertexInfo_007C4_0(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> meshInfos, ref _003C_003Ec__DisplayClass4_0 P_1)
		{
			global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.VertexInfo> list = new global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.VertexInfo>();
			foreach (MeshInfo meshInfo in meshInfos)
			{
				int num = meshInfo.vertices.Length;
				if (num < 1)
				{
					continue;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					VertexInfo vertexInfo = FindVerticesWithPosition(meshInfos, meshInfo.vertices[num4], P_1.positionThreshold);
					if (IsVertexSharedByMultipleMeshes(vertexInfo))
					{
						list.Add(vertexInfo);
					}
					int num5 = meshInfo.vertices.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			return list;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> _003CAverageEdgeVertexNormals_003Eg__CopySharedNormals_007C4_2(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> sourceMeshInfos, ref _003C_003Ec__DisplayClass4_0 P_1)
		{
			int count = sourceMeshInfos.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					MeshInfo meshInfo = sourceMeshInfos[num];
					global::UnityEngine.Vector3[] normals = meshInfo.mesh.normals;
					MeshInfo meshInfo2 = default;
					sourceMeshInfos[num] = new MeshInfo(meshInfo.mesh, meshInfo.vertices, normals);
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
			foreach (MeshInfo sourceMeshInfo in sourceMeshInfos)
			{
				_003CAverageEdgeVertexNormals_003Eg__CopyNormalsToTargetMeshInfos_007C4_6(sourceMeshInfo, ref P_1);
			}
			int count2 = sourceMeshInfos.Count;
			global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals> list = new global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals>(P_1.copyTargetMeshInfos.Count + count2);
			global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals> list2 = _003CAverageEdgeVertexNormals_003Eg__AddMeshNormals_007C4_5(_003CAverageEdgeVertexNormals_003Eg__AddMeshNormals_007C4_5(list, sourceMeshInfos), P_1.copyTargetMeshInfos);
			return list;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshNormals> _003CAverageEdgeVertexNormals_003Eg__BuildMeshNormals_007C4_3(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> sourceItems)
		{
			global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals> list = new global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals>(sourceItems.Count);
			foreach (MeshInfo sourceItem in sourceItems)
			{
				object obj = sourceItem.normals.Clone();
				global::UnityEngine.Vector3[] array;
				if (obj != null)
				{
					array = obj as global::UnityEngine.Vector3[];
					if (array == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					array = null;
				}
				MeshNormals meshNormals = default;
				list.Add(new MeshNormals(sourceItem.mesh, array));
			}
			return list;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static global::UnityEngine.Vector3 _003CAverageEdgeVertexNormals_003Eg__AverageNormal_007C4_4(global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> meshInfos, VertexInfo.MeshVertexInfo[] meshVertexInfos)
		{
			int num = meshVertexInfos.Length;
			float num7;
			float num8;
			float num9;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float x;
				float y;
				float z;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (meshInfos == null)
					{
						throw new global::System.NullReferenceException();
					}
					VertexInfo.MeshVertexInfo meshVertexInfo = meshVertexInfos[(nint)num3];
					MeshInfo meshInfo = meshInfos[meshVertexInfo.meshIndex];
					num = meshVertexInfos.Length;
					x = meshInfo.normals[meshVertexInfo.vertexIndex].x;
					y = meshInfo.normals[meshVertexInfo.vertexIndex].y;
					z = meshInfo.normals[meshVertexInfo.vertexIndex].z;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
					num4 += z;
					num5 += x;
					num6 += y;
				}
				num7 = num4 + z;
				num8 = num5 + x;
				num9 = num6 + y;
			}
			else
			{
				num7 = 0f;
				num8 = 0f;
				num9 = 0f;
			}
			float z2;
			float y2;
			float x2;
			if ((float)global::System.Math.Sqrt(num7 * num7 + (num8 * num8 + num9 * num9)) > 1E-05f)
			{
				float num10 = num8 / (float)global::System.Math.Sqrt(num7 * num7 + (num8 * num8 + num9 * num9));
				float num11 = num9 / (float)global::System.Math.Sqrt(num7 * num7 + (num8 * num8 + num9 * num9));
				z2 = num7 / (float)global::System.Math.Sqrt(num7 * num7 + (num8 * num8 + num9 * num9));
				y2 = num11;
				x2 = num10;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z2 = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static void _003CAverageEdgeVertexNormals_003Eg__CopyNormalsToTargetMeshInfos_007C4_6(MeshInfo sourceMeshInfo, ref _003C_003Ec__DisplayClass4_0 P_1)
		{
			int num = sourceMeshInfo.vertices.Length;
			if (num < 1)
			{
				return;
			}
			if (0u >= (uint)sourceMeshInfo.vertices.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			long num2 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)sourceMeshInfo.normals.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> meshInfos = P_1.copyTargetMeshInfos;
				global::UnityEngine.Vector3 position = sourceMeshInfo.vertices[(nint)num2];
				float num3 = P_1.positionThreshold;
				global::UnityEngine.Vector3 vector = sourceMeshInfo.normals[(nint)num2];
				VertexInfo vertexInfo = FindVerticesWithPosition(meshInfos, position, num3);
				int num4 = vertexInfo.meshVertexInfo.Length;
				if (num4 >= 1)
				{
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						if ((uint)num5 >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> list = P_1.copyTargetMeshInfos;
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						VertexInfo.MeshVertexInfo meshVertexInfo = vertexInfo.meshVertexInfo[(nint)num6];
						MeshInfo meshInfo = list[meshVertexInfo.meshIndex];
						int num7 = meshInfo.normals.Length;
						if ((uint)meshVertexInfo.vertexIndex >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						meshInfo.normals[meshVertexInfo.vertexIndex] = vector;
						num4 = vertexInfo.meshVertexInfo.Length;
						if (num5 + 1 >= num4)
						{
							break;
						}
						num6 = (uint)(num5 + 1);
						num5++;
					}
				}
				if (num2 + 1L == (uint)num)
				{
					return;
				}
				if ((uint)(num2 + 1L) >= (uint)sourceMeshInfo.vertices.Length)
				{
					break;
				}
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals> _003CAverageEdgeVertexNormals_003Eg__AddMeshNormals_007C4_5(global::System.Collections.Generic.List<global::FUnit.AverageEdgeNormals.MeshNormals> output, global::System.Collections.Generic.IList<global::FUnit.AverageEdgeNormals.MeshInfo> meshInfos)
		{
			foreach (MeshInfo meshInfo in meshInfos)
			{
				MeshNormals meshNormals = default;
				output.Add(new MeshNormals(meshInfo.mesh, meshInfo.normals));
			}
			return output;
		}
	}
}
