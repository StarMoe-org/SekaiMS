using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadCell : global::UnityEngine.MonoBehaviour
	{
		private static class MaterialIndex
		{
			public const int RD = 0;

			public const int LD = 1;

			public const int RU = 2;

			public const int LU = 3;
		}

		public struct NeighbourData
		{
			public bool CanConnectL;

			public bool CanConnectR;

			public bool CanConnectU;

			public bool CanConnectD;

			public bool CanConnectLU;

			public bool CanConnectRU;

			public bool CanConnectLD;

			public bool CanConnectRD;

			public NeighbourData(TileNeighbourData data)
			{
				TileNeighbourData tileNeighbourData = data;
				CanConnectL = tileNeighbourData.CanConnectL;
				CanConnectR = tileNeighbourData.CanConnectR;
				CanConnectU = tileNeighbourData.CanConnectU;
				CanConnectD = tileNeighbourData.CanConnectD;
				CanConnectLU = tileNeighbourData.CanConnectLU;
				CanConnectRU = tileNeighbourData.CanConnectRU;
				CanConnectLD = tileNeighbourData.CanConnectLD;
				CanConnectRD = tileNeighbourData.CanConnectRD;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

		private const int ROAD_SUBMESH_COUNT = 4;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer _renderer;

		private NeighbourData _neighbourData;

		public static global::UnityEngine.MaterialPropertyBlock MaterialPropertyBlock
		{
			get
			{
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				if (materialPropertyBlock == null)
				{
					_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
					materialPropertyBlock = _materialPropertyBlock;
				}
				return materialPropertyBlock;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.Mesh Mesh { get; private set; }

		public bool IsConnectXPlus => _neighbourData.CanConnectR;

		public bool IsConnectXMinus => _neighbourData.CanConnectL;

		public bool IsConnectYPlus => _neighbourData.CanConnectU;

		public bool IsConnectYMinus => _neighbourData.CanConnectD;

		public void SetupRenderer(bool preview)
		{
			if (_renderer == null)
			{
				_renderer = GetComponent<global::UnityEngine.MeshRenderer>();
			}
			CreateMaterialCache(preview);
			if (preview)
			{
				ChangeUseLocalPosition(use: true);
			}
			global::UnityEngine.MeshFilter component = GetComponent<global::UnityEngine.MeshFilter>();
			if (component != null)
			{
				Mesh = component.sharedMesh;
			}
			if (!preview)
			{
				if (component != null)
				{
					global::UnityEngine.Object.Destroy(component);
				}
				if (_renderer != null)
				{
					global::UnityEngine.Object.Destroy(_renderer);
				}
			}
		}

		private void CreateMaterialCache(bool preview)
		{
			if (_renderer == null || !preview)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				_renderer.GetPropertyBlock(MaterialPropertyBlock, num);
				MaterialPropertyBlock.SetVector(ShaderPropertyId.ObjectShader.AlphaTilingOffset, TextureTilingOffsetLibrary.Get(xFill: true, yFill: true));
				_renderer.SetPropertyBlock(MaterialPropertyBlock, num);
				if (num + 1 == 4)
				{
					break;
				}
				num++;
			}
		}

		public void ChangeUseLocalPosition(bool use)
		{
			if (_renderer == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				_renderer.GetPropertyBlock(MaterialPropertyBlock, num);
				MaterialPropertyBlock.SetLocalMapping(use);
				_renderer.SetPropertyBlock(MaterialPropertyBlock, num);
				if (num + 1 == 4)
				{
					break;
				}
				num++;
			}
		}

		public void UpdateView(TileNeighbourData data)
		{
			NeighbourData neighbourData = default;
			UpdateRoadConnection(_neighbourData = new NeighbourData(data));
		}

		public bool IsAlphaClipOn(int materialIndex)
		{
			if ((uint)materialIndex <= 3u)
			{
				int num;
				int num2;
				int num3;
				switch (materialIndex)
				{
				case 3:
				{
					bool canConnectL2 = _neighbourData.CanConnectL;
					return !(_neighbourData.CanConnectU & canConnectL2 & _neighbourData.CanConnectLU);
				}
				case 2:
				{
					bool canConnectR2 = _neighbourData.CanConnectR;
					bool canConnectU = _neighbourData.CanConnectU;
					bool canConnectRU = _neighbourData.CanConnectRU;
					num = (canConnectU ? 1 : 0);
					num2 = (canConnectR2 ? 1 : 0);
					num3 = (canConnectRU ? 1 : 0);
					break;
				}
				case 1:
				{
					bool canConnectL = _neighbourData.CanConnectL;
					bool canConnectD2 = _neighbourData.CanConnectD;
					bool canConnectLD = _neighbourData.CanConnectLD;
					num = (canConnectD2 ? 1 : 0);
					num2 = (canConnectL ? 1 : 0);
					num3 = (canConnectLD ? 1 : 0);
					break;
				}
				default:
				{
					bool canConnectR = _neighbourData.CanConnectR;
					bool canConnectD = _neighbourData.CanConnectD;
					bool canConnectRD = _neighbourData.CanConnectRD;
					num = (canConnectD ? 1 : 0);
					num2 = (canConnectR ? 1 : 0);
					num3 = (canConnectRD ? 1 : 0);
					break;
				}
				}
				return (num & num2 & num3) == 0;
			}
			return true;
		}

		public global::UnityEngine.Vector4 GetAlphaTilingOffset(int materialIndex)
		{
			float w;
			float z2;
			float y2;
			float x2;
			if ((uint)materialIndex <= 3u)
			{
				int num;
				int num2;
				switch (materialIndex)
				{
				case 3:
				{
					bool canConnectU2 = _neighbourData.CanConnectU;
					bool canConnectL2 = _neighbourData.CanConnectL;
					num = (canConnectU2 ? 1 : 0);
					num2 = (canConnectL2 ? 1 : 0);
					break;
				}
				case 2:
				{
					bool canConnectR2 = _neighbourData.CanConnectR;
					bool canConnectU = _neighbourData.CanConnectU;
					num = (canConnectR2 ? 1 : 0);
					num2 = (canConnectU ? 1 : 0);
					break;
				}
				case 1:
				{
					bool canConnectL = _neighbourData.CanConnectL;
					bool canConnectD2 = _neighbourData.CanConnectD;
					num = (canConnectL ? 1 : 0);
					num2 = (canConnectD2 ? 1 : 0);
					break;
				}
				default:
				{
					bool canConnectD = _neighbourData.CanConnectD;
					bool canConnectR = _neighbourData.CanConnectR;
					num = (canConnectD ? 1 : 0);
					num2 = (canConnectR ? 1 : 0);
					break;
				}
				}
				global::UnityEngine.Vector4 vector = TextureTilingOffsetLibrary.Get(num != 0, num2 != 0);
				float x = vector.x;
				float y = vector.y;
				float z = vector.z;
				w = vector.w;
				z2 = z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = 1f;
				y2 = 1f;
				z2 = 0f;
				w = 0f;
			}
			return new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			};
		}

		public void UpdateView(NeighbourData neighbourData)
		{
			_neighbourData = neighbourData;
			UpdateRoadConnection(neighbourData);
		}

		private void UpdateRoadConnection(NeighbourData neighbourData)
		{
			if (_renderer == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				_renderer.GetPropertyBlock(MaterialPropertyBlock, num);
				if ((uint)num <= 3u)
				{
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock3;
					int value3;
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock;
					int value;
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2;
					int value2;
					switch (num)
					{
					case 3:
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXMinus, (byte)((neighbourData.CanConnectL ? 1 : 0) & 1));
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectYMinus, 1);
						materialPropertyBlock3 = MaterialPropertyBlock;
						value3 = 1;
						goto IL_0193;
					case 2:
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXMinus, 1);
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectYMinus, 1);
						materialPropertyBlock3 = MaterialPropertyBlock;
						value3 = (byte)((neighbourData.CanConnectR ? 1 : 0) & 1);
						goto IL_0193;
					case 1:
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXMinus, (byte)((neighbourData.CanConnectL ? 1 : 0) & 1));
						MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectYMinus, (byte)((neighbourData.CanConnectD ? 1 : 0) & 1));
						materialPropertyBlock = MaterialPropertyBlock;
						value = 1;
						goto IL_02d0;
					default:
						{
							MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXMinus, 1);
							MaterialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectYMinus, (byte)((neighbourData.CanConnectD ? 1 : 0) & 1));
							materialPropertyBlock = MaterialPropertyBlock;
							value = (byte)((neighbourData.CanConnectR ? 1 : 0) & 1);
							goto IL_02d0;
						}
						IL_02d0:
						materialPropertyBlock.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXPlus, value);
						materialPropertyBlock2 = MaterialPropertyBlock;
						value2 = 1;
						break;
						IL_0193:
						materialPropertyBlock3.SetInt(ShaderPropertyId.ObjectShader.RoadConnectXPlus, value3);
						materialPropertyBlock2 = MaterialPropertyBlock;
						value2 = (byte)((neighbourData.CanConnectU ? 1 : 0) & 1);
						break;
					}
					materialPropertyBlock2.SetInt(ShaderPropertyId.ObjectShader.RoadConnectYPlus, value2);
				}
				MaterialPropertyBlock.EnableAlphaClip(IsAlphaClipOn(num));
				_renderer.SetPropertyBlock(MaterialPropertyBlock, num);
				if (num + 1 == 4)
				{
					break;
				}
				num++;
			}
		}

		public void AttachComponents()
		{
			_renderer = GetComponent<global::UnityEngine.MeshRenderer>();
		}
	}
}
