using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class GridLine : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public static class MaterialTable
		{
			public static readonly int SoldLine = 0;

			public static readonly int DottedLine = 1;

			public static readonly int MaterialCount = 2;
		}

		private global::UnityEngine.Mesh _mesh;

		private global::UnityEngine.MeshFilter _meshFilter;

		private global::UnityEngine.MeshRenderer _meshRenderer;

		private global::System.Collections.Generic.List<int> soldLineTriangles = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<int> dottedLineTriangles = new global::System.Collections.Generic.List<int>();

		public void CreateMesh(global::UnityEngine.Material solidMaterial, global::UnityEngine.Material dotMaterial, GridLineMeshSettings settings)
		{
			if (_meshFilter == null)
			{
				_meshFilter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
			}
			if (_meshRenderer == null)
			{
				_meshRenderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			}
			if (_mesh == null)
			{
				_mesh = new global::UnityEngine.Mesh();
			}
			_meshFilter.sharedMesh = _mesh;
			global::UnityEngine.Material[] array = new global::UnityEngine.Material[MaterialTable.MaterialCount];
			int dottedLine = MaterialTable.DottedLine;
			if (dotMaterial is null || dotMaterial is global::UnityEngine.Material)
			{
				array[dottedLine] = dotMaterial;
				int soldLine = MaterialTable.SoldLine;
				if (solidMaterial is not null && !(solidMaterial is global::UnityEngine.Material))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[soldLine] = solidMaterial;
				_meshRenderer.sharedMaterials = array;
				CalculateMesh(_mesh, settings);
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void CalculateMesh(global::UnityEngine.Mesh mesh, GridLineMeshSettings settings)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[(((settings.VLineCount & 0x3FFFFFFF) + (settings.HLineCount & 0x3FFFFFFF)) & 0x3FFFFFFF) << 2];
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[(((settings.VLineCount & 0x3FFFFFFF) + (settings.HLineCount & 0x3FFFFFFF)) & 0x3FFFFFFF) << 2];
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[(((settings.VLineCount & 0x3FFFFFFF) + (settings.HLineCount & 0x3FFFFFFF)) & 0x3FFFFFFF) << 2];
			soldLineTriangles.Clear();
			dottedLineTriangles.Clear();
			long num132;
			int num133;
			if (settings.VLineCount >= 1)
			{
				long num = 0L;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					nint num4 = (nint)num;
					global::UnityEngine.Vector3 vector = default;
					float num5 = settings.FaceNormal.x * settings.Z;
					float num6 = settings.Min.y * settings.FaceUp.x;
					float num7 = settings.FaceNormal.x * 0f;
					float x = settings.FaceRight.x;
					float x2 = settings.Min.x;
					float num8 = settings.Max.x - settings.Min.x;
					float num14;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num9 = (float)num2 / (float)(settings.VLineCount + -1);
						float num10 = 1f;
						float num11 = num9;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
					}
					else
					{
						num14 = 0f;
					}
					vector.x = num5 + (num6 + (num7 + x * (x2 + num8 * num14 - settings.VLineWidth * 0.5f)));
					float num15 = settings.FaceNormal.y * settings.Z;
					float num16 = settings.Min.y * settings.FaceUp.y;
					float num17 = settings.FaceNormal.y * 0f;
					float y = settings.FaceRight.y;
					float x3 = settings.Min.x;
					float num18 = settings.Max.x - settings.Min.x;
					float num24;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num19 = (float)num2 / (float)(settings.VLineCount + -1);
						float num20 = 1f;
						float num21 = num19;
						uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
						num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
					}
					else
					{
						num24 = 0f;
					}
					vector.y = num15 + (num16 + (num17 + y * (x3 + num18 * num24 - settings.VLineWidth * 0.5f)));
					float num25 = settings.FaceNormal.z * settings.Z;
					float num26 = settings.Min.y * settings.FaceUp.z;
					float num27 = settings.FaceNormal.z * 0f;
					float z = settings.FaceRight.z;
					float x4 = settings.Min.x;
					float num28 = settings.Max.x - settings.Min.x;
					float num34;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num29 = (float)num2 / (float)(settings.VLineCount + -1);
						float num30 = 1f;
						float num31 = num29;
						uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
						uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
						num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
					}
					else
					{
						num34 = 0f;
					}
					vector.z = num25 + (num26 + (num27 + z * (x4 + num28 * num34 - settings.VLineWidth * 0.5f)));
					array[num4] = vector;
					int num35 = num3 + 1;
					global::UnityEngine.Vector3 vector2 = default;
					float num36 = settings.FaceNormal.x * settings.Z;
					float num37 = settings.Min.y * settings.FaceUp.x;
					float num38 = settings.FaceNormal.x * 0f;
					float x5 = settings.FaceRight.x;
					float x6 = settings.Min.x;
					float num39 = settings.Max.x - settings.Min.x;
					float num45;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num40 = (float)num2 / (float)(settings.VLineCount + -1);
						float num41 = 1f;
						float num42 = num40;
						uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
						uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
						num45 = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42))))));
					}
					else
					{
						num45 = 0f;
					}
					vector2.x = num36 + (num37 + (num38 + x5 * (x6 + num39 * num45 + settings.VLineWidth * 0.5f)));
					float num46 = settings.FaceNormal.y * settings.Z;
					float num47 = settings.Min.y * settings.FaceUp.y;
					float num48 = settings.FaceNormal.y * 0f;
					float y2 = settings.FaceRight.y;
					float x7 = settings.Min.x;
					float num49 = settings.Max.x - settings.Min.x;
					float num55;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num50 = (float)num2 / (float)(settings.VLineCount + -1);
						float num51 = 1f;
						float num52 = num50;
						uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
						uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
						num55 = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 < num51)) ? num51 : num52))))));
					}
					else
					{
						num55 = 0f;
					}
					vector2.y = num46 + (num47 + (num48 + y2 * (x7 + num49 * num55 + settings.VLineWidth * 0.5f)));
					float num56 = settings.FaceNormal.z * settings.Z;
					float num57 = settings.Min.y * settings.FaceUp.z;
					float num58 = settings.FaceNormal.z * 0f;
					float z2 = settings.FaceRight.z;
					float x8 = settings.Min.x;
					float num59 = settings.Max.x - settings.Min.x;
					float num65;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num60 = (float)num2 / (float)(settings.VLineCount + -1);
						float num61 = 1f;
						float num62 = num60;
						uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
						uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
						num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
					}
					else
					{
						num65 = 0f;
					}
					vector2.z = num56 + (num57 + (num58 + z2 * (x8 + num59 * num65 + settings.VLineWidth * 0.5f)));
					array[num35] = vector2;
					int num66 = num3 + 2;
					global::UnityEngine.Vector3 vector3 = default;
					float num67 = settings.FaceNormal.x * settings.Z;
					float num68 = settings.Max.y * settings.FaceUp.x;
					float num69 = settings.FaceNormal.x * 0f;
					float x9 = settings.FaceRight.x;
					float x10 = settings.Min.x;
					float num70 = settings.Max.x - settings.Min.x;
					float num76;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num71 = (float)num2 / (float)(settings.VLineCount + -1);
						float num72 = 1f;
						float num73 = num71;
						uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
						uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
						num76 = ((num73 == num72) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | num75)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : ((!(num73 < num72)) ? num72 : num73))))));
					}
					else
					{
						num76 = 0f;
					}
					vector3.x = num67 + (num68 + (num69 + x9 * (x10 + num70 * num76 + settings.VLineWidth * 0.5f)));
					float num77 = settings.FaceNormal.y * settings.Z;
					float num78 = settings.Max.y * settings.FaceUp.y;
					float num79 = settings.FaceNormal.y * 0f;
					float y3 = settings.FaceRight.y;
					float x11 = settings.Min.x;
					float num80 = settings.Max.x - settings.Min.x;
					float num86;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num81 = (float)num2 / (float)(settings.VLineCount + -1);
						float num82 = 1f;
						float num83 = num81;
						uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
						uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
						num86 = ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : ((!(num83 < num82)) ? num82 : num83))))));
					}
					else
					{
						num86 = 0f;
					}
					vector3.y = num77 + (num78 + (num79 + y3 * (x11 + num80 * num86 + settings.VLineWidth * 0.5f)));
					float num87 = settings.FaceNormal.z * settings.Z;
					float num88 = settings.Max.y * settings.FaceUp.z;
					float num89 = settings.FaceNormal.z * 0f;
					float z3 = settings.FaceRight.z;
					float x12 = settings.Min.x;
					float num90 = settings.Max.x - settings.Min.x;
					float num96;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num91 = (float)num2 / (float)(settings.VLineCount + -1);
						float num92 = 1f;
						float num93 = num91;
						uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
						uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
						num96 = ((num93 == num92) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | num95)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : ((!(num93 < num92)) ? num92 : num93))))));
					}
					else
					{
						num96 = 0f;
					}
					vector3.z = num87 + (num88 + (num89 + z3 * (x12 + num90 * num96 + settings.VLineWidth * 0.5f)));
					array[num66] = vector3;
					int num97 = num3 + 3;
					global::UnityEngine.Vector3 vector4 = default;
					float num98 = settings.FaceNormal.x * settings.Z;
					float num99 = settings.Max.y * settings.FaceUp.x;
					float num100 = settings.FaceNormal.x * 0f;
					float x13 = settings.FaceRight.x;
					float x14 = settings.Min.x;
					float num101 = settings.Max.x - settings.Min.x;
					float num107;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num102 = (float)num2 / (float)(settings.VLineCount + -1);
						float num103 = 1f;
						float num104 = num102;
						uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
						uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
						num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : ((!(num104 < num103)) ? num103 : num104))))));
					}
					else
					{
						num107 = 0f;
					}
					vector4.x = num98 + (num99 + (num100 + x13 * (x14 + num101 * num107 - settings.VLineWidth * 0.5f)));
					float num108 = settings.FaceNormal.y * settings.Z;
					float num109 = settings.Max.y * settings.FaceUp.y;
					float num110 = settings.FaceNormal.y * 0f;
					float y4 = settings.FaceRight.y;
					float x15 = settings.Min.x;
					float num111 = settings.Max.x - settings.Min.x;
					float num117;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num112 = (float)num2 / (float)(settings.VLineCount + -1);
						float num113 = 1f;
						float num114 = num112;
						uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num114);
						uint num116 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
						num117 = ((num114 == num113) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | num116)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040 && (num116 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : ((!(num114 < num113)) ? num113 : num114))))));
					}
					else
					{
						num117 = 0f;
					}
					vector4.y = num108 + (num109 + (num110 + y4 * (x15 + num111 * num117 - settings.VLineWidth * 0.5f)));
					float num118 = settings.FaceNormal.z * settings.Z;
					float num119 = settings.Max.y * settings.FaceUp.z;
					float num120 = settings.FaceNormal.z * 0f;
					float z4 = settings.FaceRight.z;
					float x16 = settings.Min.x;
					float num121 = settings.Max.x - settings.Min.x;
					float num127;
					if (!((float)num2 / (float)(settings.VLineCount + -1) < 0f))
					{
						float num122 = (float)num2 / (float)(settings.VLineCount + -1);
						float num123 = 1f;
						float num124 = num122;
						uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
						uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
						num127 = ((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : ((!(num124 < num123)) ? num123 : num124))))));
					}
					else
					{
						num127 = 0f;
					}
					vector4.z = num118 + (num119 + (num120 + z4 * (x16 + num121 * num127 - settings.VLineWidth * 0.5f)));
					array[num97] = vector4;
					array2[(nint)num] = settings.FaceNormal;
					array2[num3 + 1] = settings.FaceNormal;
					array2[num3 + 2] = settings.FaceNormal;
					array2[num3 + 3] = settings.FaceNormal;
					array3[(nint)num].x = settings.Min.y;
					array3[num3 + 1].x = settings.Min.y;
					array3[num3 + 2].x = settings.Max.y;
					array3[num3 + 3].x = settings.Max.y;
					int num128 = num2;
					int num129 = num2;
					int num130 = settings.SolidVLineInterval;
					int num131 = num129;
					global::System.Collections.Generic.List<int> list = ((num128 - num130 switch
					{
						0 => 0, 
						-1 => -num131, 
						_ => num131 / num130, 
					} * settings.SolidVLineInterval != 0) ? dottedLineTriangles : soldLineTriangles);
					if (!settings.IsReverse)
					{
						list.Add(num3);
						list.Add(num3 + 3);
						list.Add(num3 + 1);
						list.Add(num3 + 1);
						list.Add(num3 + 3);
						list.Add(num3 + 2);
					}
					else
					{
						list.Add(num3 + 1);
						list.Add(num3 + 3);
						list.Add(num3);
						list.Add(num3 + 2);
						list.Add(num3 + 3);
						list.Add(num3 + 1);
					}
					if (settings.VLineCount == num2 + 1)
					{
						break;
					}
					num = (uint)(num3 + 4);
					num2++;
					num3 += 4;
				}
				num132 = (uint)(num3 + 4);
				num133 = num3 + 4;
			}
			else
			{
				num132 = 0L;
				num133 = 0;
			}
			if (settings.HLineCount >= 1)
			{
				int num134 = 0;
				while (true)
				{
					long num135 = (long)((ulong)num133 >> 2);
					long num136 = num135 << 2;
					long num137 = 2L | num136;
					num136 |= 3L;
					int num138 = (int)(((ulong)num132 >> 2) & 0x3FFFFFFFL) << 2;
					int num139 = 2 | num138;
					num138 |= 3;
					long num140 = (long)(1L | ((ulong)num133 >> 1 << 1));
					int num141 = 1 | ((int)(((ulong)num132 >> 1) & 0x7FFFFFFFL) << 1);
					nint num142 = (nint)num132;
					global::UnityEngine.Vector3 vector5 = default;
					float num143 = settings.FaceNormal.x * settings.Z;
					float num144 = settings.Min.x * settings.FaceRight.x + settings.FaceNormal.x * 0f;
					float x17 = settings.FaceUp.x;
					float y5 = settings.Min.y;
					float num145 = settings.Max.y - settings.Min.y;
					float num151;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num146 = (float)num134 / (float)(settings.HLineCount + -1);
						float num147 = 1f;
						float num148 = num146;
						uint num149 = (uint)global::System.BitConverter.SingleToInt32Bits(num148);
						uint num150 = (uint)global::System.BitConverter.SingleToInt32Bits(num147);
						num151 = ((num148 == num147) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | num150)) : (((num149 & 0x7FFFFFFF) > 2139095040 && (num149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040 && (num150 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : ((!(num148 < num147)) ? num147 : num148))))));
					}
					else
					{
						num151 = 0f;
					}
					vector5.x = num143 + (num144 + x17 * (y5 + num145 * num151 - settings.HLineWidth * 0.5f));
					float num152 = settings.FaceNormal.y * settings.Z;
					float num153 = settings.Min.x * settings.FaceRight.y + settings.FaceNormal.y * 0f;
					float y6 = settings.FaceUp.y;
					float y7 = settings.Min.y;
					float num154 = settings.Max.y - settings.Min.y;
					float num160;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num155 = (float)num134 / (float)(settings.HLineCount + -1);
						float num156 = 1f;
						float num157 = num155;
						uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num157);
						uint num159 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
						num160 = ((num157 == num156) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | num159)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num159 & 0x7FFFFFFF) > 2139095040 && (num159 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num159 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : ((!(num157 < num156)) ? num156 : num157))))));
					}
					else
					{
						num160 = 0f;
					}
					vector5.y = num152 + (num153 + y6 * (y7 + num154 * num160 - settings.HLineWidth * 0.5f));
					float num161 = settings.FaceNormal.z * settings.Z;
					float num162 = settings.Min.x * settings.FaceRight.z + settings.FaceNormal.z * 0f;
					float z5 = settings.FaceUp.z;
					float y8 = settings.Min.y;
					float num163 = settings.Max.y - settings.Min.y;
					float num169;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num164 = (float)num134 / (float)(settings.HLineCount + -1);
						float num165 = 1f;
						float num166 = num164;
						uint num167 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
						uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num165);
						num169 = ((num166 == num165) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | num168)) : (((num167 & 0x7FFFFFFF) > 2139095040 && (num167 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num167 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : ((!(num166 < num165)) ? num165 : num166))))));
					}
					else
					{
						num169 = 0f;
					}
					vector5.z = num161 + (num162 + z5 * (y8 + num163 * num169 - settings.HLineWidth * 0.5f));
					array[num142] = vector5;
					if ((uint)num141 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nint num170 = (nint)num140;
					global::UnityEngine.Vector3 vector6 = default;
					float num171 = settings.FaceNormal.x * settings.Z;
					float num172 = settings.Max.x * settings.FaceRight.x + settings.FaceNormal.x * 0f;
					float x18 = settings.FaceUp.x;
					float y9 = settings.Min.y;
					float num173 = settings.Max.y - settings.Min.y;
					float num179;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num174 = (float)num134 / (float)(settings.HLineCount + -1);
						float num175 = 1f;
						float num176 = num174;
						uint num177 = (uint)global::System.BitConverter.SingleToInt32Bits(num176);
						uint num178 = (uint)global::System.BitConverter.SingleToInt32Bits(num175);
						num179 = ((num176 == num175) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | num178)) : (((num177 & 0x7FFFFFFF) > 2139095040 && (num177 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040 && (num178 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : (((num177 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : ((!(num176 < num175)) ? num175 : num176))))));
					}
					else
					{
						num179 = 0f;
					}
					vector6.x = num171 + (num172 + x18 * (y9 + num173 * num179 - settings.HLineWidth * 0.5f));
					float num180 = settings.FaceNormal.y * settings.Z;
					float num181 = settings.Max.x * settings.FaceRight.y + settings.FaceNormal.y * 0f;
					float y10 = settings.FaceUp.y;
					float y11 = settings.Min.y;
					float num182 = settings.Max.y - settings.Min.y;
					float num188;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num183 = (float)num134 / (float)(settings.HLineCount + -1);
						float num184 = 1f;
						float num185 = num183;
						uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num185);
						uint num187 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
						num188 = ((num185 == num184) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | num187)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num187 & 0x7FFFFFFF) > 2139095040 && (num187 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num187 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : ((!(num185 < num184)) ? num184 : num185))))));
					}
					else
					{
						num188 = 0f;
					}
					vector6.y = num180 + (num181 + y10 * (y11 + num182 * num188 - settings.HLineWidth * 0.5f));
					float num189 = settings.FaceNormal.z * settings.Z;
					float num190 = settings.Max.x * settings.FaceRight.z + settings.FaceNormal.z * 0f;
					float z6 = settings.FaceUp.z;
					float y12 = settings.Min.y;
					float num191 = settings.Max.y - settings.Min.y;
					float num197;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num192 = (float)num134 / (float)(settings.HLineCount + -1);
						float num193 = 1f;
						float num194 = num192;
						uint num195 = (uint)global::System.BitConverter.SingleToInt32Bits(num194);
						uint num196 = (uint)global::System.BitConverter.SingleToInt32Bits(num193);
						num197 = ((num194 == num193) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | num196)) : (((num195 & 0x7FFFFFFF) > 2139095040 && (num195 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num195 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : ((!(num194 < num193)) ? num193 : num194))))));
					}
					else
					{
						num197 = 0f;
					}
					vector6.z = num189 + (num190 + z6 * (y12 + num191 * num197 - settings.HLineWidth * 0.5f));
					array[num170] = vector6;
					if ((uint)num139 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nint num198 = (nint)num137;
					global::UnityEngine.Vector3 vector7 = default;
					float num199 = settings.FaceNormal.x * settings.Z;
					float num200 = settings.Max.x * settings.FaceRight.x + settings.FaceNormal.x * 0f;
					float x19 = settings.FaceUp.x;
					float y13 = settings.Min.y;
					float num201 = settings.Max.y - settings.Min.y;
					float num207;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num202 = (float)num134 / (float)(settings.HLineCount + -1);
						float num203 = 1f;
						float num204 = num202;
						uint num205 = (uint)global::System.BitConverter.SingleToInt32Bits(num204);
						uint num206 = (uint)global::System.BitConverter.SingleToInt32Bits(num203);
						num207 = ((num204 == num203) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | num206)) : (((num205 & 0x7FFFFFFF) > 2139095040 && (num205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num206 & 0x7FFFFFFF) > 2139095040 && (num206 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num206 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : ((!(num204 < num203)) ? num203 : num204))))));
					}
					else
					{
						num207 = 0f;
					}
					vector7.x = num199 + (num200 + x19 * (y13 + num201 * num207 + settings.HLineWidth * 0.5f));
					float num208 = settings.FaceNormal.y * settings.Z;
					float num209 = settings.Max.x * settings.FaceRight.y + settings.FaceNormal.y * 0f;
					float y14 = settings.FaceUp.y;
					float y15 = settings.Min.y;
					float num210 = settings.Max.y - settings.Min.y;
					float num216;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num211 = (float)num134 / (float)(settings.HLineCount + -1);
						float num212 = 1f;
						float num213 = num211;
						uint num214 = (uint)global::System.BitConverter.SingleToInt32Bits(num213);
						uint num215 = (uint)global::System.BitConverter.SingleToInt32Bits(num212);
						num216 = ((num213 == num212) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | num215)) : (((num214 & 0x7FFFFFFF) > 2139095040 && (num214 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : (((num215 & 0x7FFFFFFF) > 2139095040 && (num215 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : (((num214 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : (((num215 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : ((!(num213 < num212)) ? num212 : num213))))));
					}
					else
					{
						num216 = 0f;
					}
					vector7.y = num208 + (num209 + y14 * (y15 + num210 * num216 + settings.HLineWidth * 0.5f));
					float num217 = settings.FaceNormal.z * settings.Z;
					float num218 = settings.Max.x * settings.FaceRight.z + settings.FaceNormal.z * 0f;
					float z7 = settings.FaceUp.z;
					float y16 = settings.Min.y;
					float num219 = settings.Max.y - settings.Min.y;
					float num225;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num220 = (float)num134 / (float)(settings.HLineCount + -1);
						float num221 = 1f;
						float num222 = num220;
						uint num223 = (uint)global::System.BitConverter.SingleToInt32Bits(num222);
						uint num224 = (uint)global::System.BitConverter.SingleToInt32Bits(num221);
						num225 = ((num222 == num221) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | num224)) : (((num223 & 0x7FFFFFFF) > 2139095040 && (num223 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040 && (num224 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : (((num223 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : ((!(num222 < num221)) ? num221 : num222))))));
					}
					else
					{
						num225 = 0f;
					}
					vector7.z = num217 + (num218 + z7 * (y16 + num219 * num225 + settings.HLineWidth * 0.5f));
					array[num198] = vector7;
					if ((uint)num138 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nint num226 = (nint)num136;
					global::UnityEngine.Vector3 vector8 = default;
					float num227 = settings.FaceNormal.x * settings.Z;
					float num228 = settings.Min.x * settings.FaceRight.x + settings.FaceNormal.x * 0f;
					float x20 = settings.FaceUp.x;
					float y17 = settings.Min.y;
					float num229 = settings.Max.y - settings.Min.y;
					float num235;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num230 = (float)num134 / (float)(settings.HLineCount + -1);
						float num231 = 1f;
						float num232 = num230;
						uint num233 = (uint)global::System.BitConverter.SingleToInt32Bits(num232);
						uint num234 = (uint)global::System.BitConverter.SingleToInt32Bits(num231);
						num235 = ((num232 == num231) ? global::System.BitConverter.Int32BitsToSingle((int)(num233 | num234)) : (((num233 & 0x7FFFFFFF) > 2139095040 && (num233 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num233 | 0x400000)) : (((num234 & 0x7FFFFFFF) > 2139095040 && (num234 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : (((num233 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num233 | 0x400000)) : (((num234 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : ((!(num232 < num231)) ? num231 : num232))))));
					}
					else
					{
						num235 = 0f;
					}
					vector8.x = num227 + (num228 + x20 * (y17 + num229 * num235 + settings.HLineWidth * 0.5f));
					float num236 = settings.FaceNormal.y * settings.Z;
					float num237 = settings.Min.x * settings.FaceRight.y + settings.FaceNormal.y * 0f;
					float y18 = settings.FaceUp.y;
					float y19 = settings.Min.y;
					float num238 = settings.Max.y - settings.Min.y;
					float num244;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num239 = (float)num134 / (float)(settings.HLineCount + -1);
						float num240 = 1f;
						float num241 = num239;
						uint num242 = (uint)global::System.BitConverter.SingleToInt32Bits(num241);
						uint num243 = (uint)global::System.BitConverter.SingleToInt32Bits(num240);
						num244 = ((num241 == num240) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | num243)) : (((num242 & 0x7FFFFFFF) > 2139095040 && (num242 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : (((num243 & 0x7FFFFFFF) > 2139095040 && (num243 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num243 | 0x400000)) : (((num242 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : (((num243 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num243 | 0x400000)) : ((!(num241 < num240)) ? num240 : num241))))));
					}
					else
					{
						num244 = 0f;
					}
					vector8.y = num236 + (num237 + y18 * (y19 + num238 * num244 + settings.HLineWidth * 0.5f));
					float num245 = settings.FaceNormal.z * settings.Z;
					float num246 = settings.Min.x * settings.FaceRight.z + settings.FaceNormal.z * 0f;
					float z8 = settings.FaceUp.z;
					float y20 = settings.Min.y;
					float num247 = settings.Max.y - settings.Min.y;
					float num253;
					if (!((float)num134 / (float)(settings.HLineCount + -1) < 0f))
					{
						float num248 = (float)num134 / (float)(settings.HLineCount + -1);
						float num249 = 1f;
						float num250 = num248;
						uint num251 = (uint)global::System.BitConverter.SingleToInt32Bits(num250);
						uint num252 = (uint)global::System.BitConverter.SingleToInt32Bits(num249);
						num253 = ((num250 == num249) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | num252)) : (((num251 & 0x7FFFFFFF) > 2139095040 && (num251 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040 && (num252 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : ((!(num250 < num249)) ? num249 : num250))))));
					}
					else
					{
						num253 = 0f;
					}
					vector8.z = num245 + (num246 + z8 * (y20 + num247 * num253 + settings.HLineWidth * 0.5f));
					array[num226] = vector8;
					array2[(nint)num132] = settings.FaceNormal;
					if ((uint)num141 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num140] = settings.FaceNormal;
					if ((uint)num139 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num137] = settings.FaceNormal;
					if ((uint)num138 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num136] = settings.FaceNormal;
					int num254 = array3.Length;
					array3[(nint)num132].x = settings.Min.x;
					if ((uint)num141 >= (uint)num254)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)(((long)((((((ulong)num133 >> 1) & 0xFFFFFFFFFFFFFFFL) * 2L) & 0xFFFFFFFFFFFFFFFL) << 4) >> 4) + 1L)].x = settings.Max.x;
					if ((uint)num139 >= (uint)num254)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num255 = (((num135 & 0x7FFFFFFFFFFFFFFL) * 4L) & 0x7FFFFFFFFFFFFFFL) << 5 >> 5;
					array3[(nint)(num255 + 2L)].x = settings.Max.x;
					if ((uint)num138 >= (uint)num254)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)(num255 + 3L)].x = settings.Min.x;
					int num256 = num134;
					int num257 = num134;
					int num258 = settings.SolidHLineInterval;
					int num259 = num257;
					global::System.Collections.Generic.List<int> list2 = ((num256 - num258 switch
					{
						0 => 0, 
						-1 => -num259, 
						_ => num259 / num258, 
					} * settings.SolidHLineInterval != 0) ? dottedLineTriangles : soldLineTriangles);
					if (!settings.IsReverse)
					{
						int item = ((int)(((ulong)num132 >> 1) & 0x7FFFFFFFL) << 1) | 1;
						int num260 = (int)(((ulong)num132 >> 2) & 0x3FFFFFFFL) << 2;
						int item2 = num260 | 3;
						num260 |= 2;
						list2.Add(num133);
						list2.Add(item2);
						list2.Add(item);
						list2.Add(item);
						list2.Add(item2);
						list2.Add(num260);
					}
					else
					{
						int item3 = ((int)(((ulong)num132 >> 2) & 0x3FFFFFFFL) << 2) | 2;
						int item4 = ((int)(((ulong)num132 >> 2) & 0x3FFFFFFFL) << 2) | 3;
						int item5 = ((int)(((ulong)num132 >> 1) & 0x7FFFFFFFL) << 1) | 1;
						list2.Add(item5);
						list2.Add(item4);
						list2.Add(num133);
						list2.Add(item3);
						list2.Add(item4);
						list2.Add(item5);
					}
					if (settings.HLineCount == num134 + 1)
					{
						break;
					}
					num132 = (uint)(num133 + 4);
					num134++;
					num133 += 4;
				}
			}
			mesh.triangles = null;
			mesh.vertices = array;
			mesh.normals = array2;
			mesh.uv = array3;
			mesh.subMeshCount = MaterialTable.MaterialCount;
			mesh.SetTriangles(soldLineTriangles, MaterialTable.SoldLine);
			mesh.SetTriangles(dottedLineTriangles, MaterialTable.DottedLine);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (_mesh != null)
			{
				UnityEngine.Object.Destroy(_mesh);
			}
			_mesh = null;
		}
	}
}
