using System;
using Sekai.Mysekai.Data;
using Sekai.Rendering.Mysekai;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMaterialBuilder
	{
		private readonly global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _config;

		private static MysekaiMaterialBuilder _instance;

		public static MysekaiMaterialBuilder Instance
		{
			get
			{
				MysekaiMaterialBuilder instance = _instance;
				if (instance == null)
				{
					_instance = new MysekaiMaterialBuilder();
					instance = _instance;
				}
				return instance;
			}
		}

		public MysekaiMaterialBuilder()
		{
			_config = MysekaiGraphicsConfigLoader.LoadFromResource();
		}

		public MysekaiMaterialBuilder(global::Sekai.Mysekai.Data.MysekaiGraphicsConfig config)
		{
			_config = config;
		}

		public void BuildMaterialWithPath(global::UnityEngine.Material material, string materialPath, ref bool isShaderReplaced)
		{
			BuildMaterialCore(material, GetAttributeWithPath(material, materialPath));
		}

		public void BuildMaterialWithObjectUsage(global::UnityEngine.Material material, ObjectShaderUsage usage, ref bool isShaderReplaced)
		{
			if (!(material == null) && !(material.shader == null))
			{
				if (material.shader.name.Equals("Mysekai/Object"))
				{
					material.TrySetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage, (int)usage);
				}
				BuildMaterialCore(material, GetAttribute(material));
			}
		}

		public void BuildMaterialWithAttribte(global::UnityEngine.Material material, global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute)
		{
			BuildMaterialCore(material, shaderAttribute);
		}

		public void BuildMaterial(global::UnityEngine.Material material)
		{
			bool isShaderReplaced = false;
			BuildMaterial(material, ref isShaderReplaced);
		}

		public void BuildMaterial(global::UnityEngine.Material material, ref bool isShaderReplaced)
		{
			if (!(material == null) && !(material.shader == null))
			{
				BuildMaterialCore(material, GetAttribute(material));
			}
		}

		private void BuildMaterialCore(global::UnityEngine.Material material, global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute)
		{
			if (material == null)
			{
				return;
			}
			global::Sekai.Mysekai.Data.MaterialRenderingSettings materialRenderingSettings = _config.GetMaterialRenderingSettings(shaderAttribute);
			if (materialRenderingSettings == null)
			{
				return;
			}
			string name = material.shader.name;
			if (!name.StartsWith("Mysekai"))
			{
				return;
			}
			if (name == "Mysekai/Site/Ground")
			{
				Set_HeightFade(material);
			}
			if (name == "Mysekai/Site/Tree")
			{
				Set_TreeHeightFade(material);
			}
			Set_RealtimeShadow(material, shaderAttribute);
			if (material.HasProperty(ShaderPropertyId.ObjectShader.ObjectShaderUsage))
			{
				int usage = material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage);
				Set_ObjectShaderModule(material, (ObjectShaderUsage)usage);
				Set_UseVertexColorBlend(material, (ObjectShaderUsage)usage);
				Set_UseVertexAlphaOpacity(material, (ObjectShaderUsage)usage);
				Set_BaseOpacity(material, (ObjectShaderUsage)usage);
				Set_MainTextureUV(material, (ObjectShaderUsage)usage);
				Set_Culling(material, (ObjectShaderUsage)usage);
				Set_AlphaClip(material, (ObjectShaderUsage)usage);
			}
			material.TrySetInt(ShaderPropertyId.ObjectShader.DisableDither, 1);
			MysekaiMaterialKeywordBuilder.UpdateShaderKeyword(material, out var _);
			SetRenderQueue(material, materialRenderingSettings);
			global::Sekai.Mysekai.Data.PassRenderingSettings[] passRenderSettingArray = materialRenderingSettings.PassRenderSettingArray;
			if (passRenderSettingArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.Mysekai.Data.PassRenderingSettings passRenderingSettings = passRenderSettingArray[(nint)num];
				MysekaiMaterialExtension.TrySetInt(value: passRenderingSettings.ColorMask, material: material, nameId: ShaderPropertyId.ColorMask);
				global::Sekai.Mysekai.Data.PassDepthSettings depthSettings = passRenderingSettings.DepthSettings;
				if (depthSettings.isActiveZWrite)
				{
					MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.ZWrite, depthSettings.zWrite ? 1 : 0);
				}
				if (depthSettings.isActiveZTest)
				{
					MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.ZTest, (int)depthSettings.zTest);
				}
				global::Sekai.Mysekai.Data.PassBlendSettings blendSettings = passRenderingSettings.BlendSettings;
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.SrcBlend, (int)blendSettings.srcBlend);
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.DstBlend, (int)blendSettings.dstBlend);
				global::Sekai.Mysekai.Data.PassStencilSettings stencilSettings = passRenderingSettings.StencilSettings;
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.Stencil, global::Sekai.Mysekai.Data.StencilDefineData.GetStencilId(stencilSettings.stencilIdReference));
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.StencilComp, (int)stencilSettings.stencilComp);
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.StencilOp, (int)stencilSettings.stencilPassOp);
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.StencilFail, (int)stencilSettings.stencilFailOp);
				MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.StencilZFail, (int)stencilSettings.stencilZFailOp);
				Set_ShowRenderPriority(material, blendSettings);
				if (num2 + 1 >= passRenderSettingArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Set_HeightFade(global::UnityEngine.Material material)
		{
			float num = material.GetFloat(ShaderPropertyId.Ground.HeightFadePosition);
			float num2 = material.GetFloat(ShaderPropertyId.Ground.HeightFadeLength);
			material.SetFloat(ShaderPropertyId.Ground.HeightFadeRcpLength, 1f / num2);
			material.SetFloat(ShaderPropertyId.Ground.HeightFadeStartTimeRcpLength, (num - num2) / num2);
		}

		private void Set_TreeHeightFade(global::UnityEngine.Material material)
		{
			float num = material.GetFloat(ShaderPropertyId.Tree.HeightFadePosition);
			float num2 = material.GetFloat(ShaderPropertyId.Tree.HeightFadeLength);
			float value;
			float value2;
			if (num == 0f && num2 == 0f)
			{
				value = 0f;
				value2 = 0f;
			}
			else
			{
				value = 1f / (num + num2);
				value2 = num / (num + num2);
			}
			material.SetFloat(ShaderPropertyId.Tree.HeightFadeRcpLength, value);
			material.SetFloat(ShaderPropertyId.Tree.HeightFadeStartTimeRcpLength, value2);
		}

		private static void Set_ShowRenderPriority(global::UnityEngine.Material material, global::Sekai.Mysekai.Data.PassBlendSettings blendSettings)
		{
			MysekaiMaterialExtension.TrySetInt(material, ShaderPropertyId.ShowRenderPriority, ((blendSettings.dstBlend != UnityEngine.Rendering.BlendMode.Zero) ? 1 : 0) & 1);
		}

		private void Set_Culling(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			if (usage == ObjectShaderUsage.Floor)
			{
				material.TrySetInt(ShaderPropertyId.ObjectShader.ShowCulling, 0);
				material.TrySetInt(ShaderPropertyId.Cull, 2);
			}
		}

		public void SetRenderQueue(global::UnityEngine.Material material)
		{
			SetRenderQueue(material, GetAttribute(material));
		}

		public void SetRenderQueue(global::UnityEngine.Material material, global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute)
		{
			global::Sekai.Mysekai.Data.MaterialRenderingSettings materialRenderingSettings = _config.GetMaterialRenderingSettings(shaderAttribute);
			if (materialRenderingSettings != null)
			{
				SetRenderQueue(material, materialRenderingSettings);
			}
		}

		private static void SetRenderQueue(global::UnityEngine.Material material, global::Sekai.Mysekai.Data.MaterialRenderingSettings settings)
		{
			int num = settings.RenderQueueSettings.renderQueue;
			if (material.HasProperty(ShaderPropertyId.RenderPriority))
			{
				num = material.GetInt(ShaderPropertyId.RenderPriority) + num;
			}
			material.renderQueue = num;
		}

		private void Set_MainTextureUV(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			int num = usage switch
			{
				ObjectShaderUsage.Wall => 1, 
				ObjectShaderUsage.Floor => 1, 
				ObjectShaderUsage.Road => 2, 
				_ => 0, 
			};
			material.TrySetInt(ShaderPropertyId.ObjectShader.MainTextureUVSelectionMode, num);
			MysekaiMaterialExtension.TrySetInt(value: (int)GetMainTextureUV(material, (MainTextureUVSelectionMode)num), material: material, nameId: ShaderPropertyId.ObjectShader.MainTextureUV);
			static MainTextureUVMode GetMainTextureUV(global::UnityEngine.Material material2, MainTextureUVSelectionMode selectionMode)
			{
				switch (selectionMode)
				{
				case MainTextureUVSelectionMode.OnlyUV1:
					return MainTextureUVMode.UV1;
				default:
					throw new global::System.ArgumentOutOfRangeException("selectionMode", selectionMode, null);
				case MainTextureUVSelectionMode.UVs:
				{
					int num2 = material2.GetInt(ShaderPropertyId.ObjectShader.MainTextureUVSelection_UVs);
					if ((uint)num2 >= 3u)
					{
						throw new global::System.ArgumentOutOfRangeException();
					}
					return num2 switch
					{
						0 => MainTextureUVMode.UV1, 
						1 => MainTextureUVMode.UV2, 
						_ => MainTextureUVMode.UV3, 
					};
				}
				case MainTextureUVSelectionMode.OnlyWorld:
					return MainTextureUVMode.WorldXZ;
				}
			}
		}

		private void Set_BaseOpacity(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			if ((uint)usage <= 15u)
			{
				if ((((1 << (int)usage) & 0x1F) | (int)((((uint)(1 << (int)usage) >> 6) & 1) << 6) | (int)((((uint)(1 << (int)usage) >> 9) & 0xF) << 9) | (int)((((uint)(1 << (int)usage) >> 14) & 3) << 14)) != 0)
				{
					material.TrySetInt(ShaderPropertyId.ObjectShader.ShowBaseOpacity, 0);
					material.TrySetFloat(ShaderPropertyId.ObjectShader.BaseOpacity, 1f);
				}
				else
				{
					material.TrySetInt(ShaderPropertyId.ObjectShader.ShowBaseOpacity, 1);
				}
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("usage", usage, null);
		}

		private void Set_UseVertexColorBlend(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			int value;
			if ((uint)usage > 14u)
			{
				value = 0;
			}
			else
			{
				switch (usage)
				{
				case ObjectShaderUsage.FieldObject:
					return;
				case ObjectShaderUsage.GroundClip:
				case ObjectShaderUsage.Wall:
				case ObjectShaderUsage.DoorWallClip:
				case ObjectShaderUsage.Fixture:
				case ObjectShaderUsage.Water:
				case ObjectShaderUsage.InnerGateClip:
				case ObjectShaderUsage.InnerGate:
				case ObjectShaderUsage.Road:
				case ObjectShaderUsage.CustomFixture:
					value = 0;
					goto IL_00e3;
				}
				value = 1;
			}
			IL_00e3:
			material.TrySetInt(ShaderPropertyId.ObjectShader.UseVertexColorBlend, value);
			return;
		}

		private void Set_UseVertexAlphaOpacity(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			int value;
			switch (usage)
			{
			case ObjectShaderUsage.CustomFixture:
				value = 1;
				break;
			case ObjectShaderUsage.ShadowMesh:
				material.TrySetInt(ShaderPropertyId.ObjectShader.UseVertexAlphaOpacity, 1);
				value = 1;
				break;
			default:
				value = 0;
				break;
			case ObjectShaderUsage.Ground:
				value = 1;
				break;
			}
			material.TrySetInt(ShaderPropertyId.ObjectShader.ShowVertexAlphaOpacity, value);
		}

		private static void Set_AlphaClip(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			if (!material.HasProperty(ShaderPropertyId.ObjectShader.AlphaClip))
			{
				return;
			}
			material.TrySetFloat(ShaderPropertyId.ObjectShader.AlphaClip, 0.5f);
			if (usage > ObjectShaderUsage.Fixture)
			{
				if ((uint)usage > 13u || (((((uint)(1 << (int)usage) >> 8) & 1) << 8) | ((((uint)(1 << (int)usage) >> 11) & 7) << 11)) == 0)
				{
					goto IL_0145;
				}
			}
			else if ((usage | ObjectShaderUsage.Fixture) != ObjectShaderUsage.Fixture)
			{
				goto IL_0145;
			}
			int nameId = ShaderPropertyId.ObjectShader.ShowAlphaClip;
			int value = 1;
			goto IL_0190;
			IL_0145:
			material.TrySetInt(ShaderPropertyId.ObjectShader.ShowAlphaClip, 0);
			nameId = ShaderPropertyId.ObjectShader.UseAlphaClip;
			value = 0;
			IL_0190:
			material.TrySetInt(nameId, value);
		}

		private static void Set_RealtimeShadow(global::UnityEngine.Material material, global::Sekai.Rendering.Mysekai.ShaderAttribute attribute)
		{
			if ((uint)(attribute + -1) <= 27u)
			{
				bool enabled;
				switch (attribute + -1)
				{
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundOpaque:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.Wall:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.ShadowMesh:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.DoorOutside:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.Road:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.DropItem:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowWallClip:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.RoomBG:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.WallFloatingGrid:
					return;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectAlphaBlended:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.Water:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.InnerGateClip:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FieldObjectAlphaBlended:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.Character:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.Tree:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowOutsideFixtureAlphaBlended:
					material.TrySetInt(ShaderPropertyId.ReceiveShadowsOff, 0);
					enabled = false;
					break;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.DoorWallClip:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectOpaque:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.InnerGate:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FieldObjectOpaque:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundAlphaBlended:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorFloatingGrid:
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowOutsideFixtureOpaque:
					material.TrySetInt(ShaderPropertyId.ReceiveShadowsOff, 1);
					enabled = true;
					break;
				case global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundClip:
					material.TrySetInt(ShaderPropertyId.ReceiveShadowsOff, 1);
					enabled = false;
					break;
				default:
					material.TrySetInt(ShaderPropertyId.ReceiveShadowsOff, 0);
					enabled = true;
					break;
				}
				material.SetShaderPassEnabled("ShadowCaster", enabled);
			}
		}

		private void Set_ObjectShaderModule(global::UnityEngine.Material material, ObjectShaderUsage usage)
		{
			if (!material.shader.name.Equals("Mysekai/Object"))
			{
				return;
			}
			ObjectShaderModuleSettingsData objectShaderModuleSettingsData = ObjectShaderModuleSettingsFactory.Get(usage);
			foreach (object value in global::System.Enum.GetValues(typeof(ObjectShaderModule)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				SetModuleActive(material, (ObjectShaderModule)value, active: false);
			}
			ObjectShaderModule[] activeModules = objectShaderModuleSettingsData.ActiveModules;
			if (activeModules.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				SetModuleActive(material, activeModules[(nint)num], active: true);
				if (num + 1L >= activeModules.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void SetModuleActive(global::UnityEngine.Material material, ObjectShaderModule module, bool active)
		{
			material.TrySetInt($"_Enable_{module}", active ? 1 : 0);
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetAttributeWithPath(global::UnityEngine.Material material, string materialPath)
		{
			if (materialPath.Contains("FloorGrid", global::System.StringComparison.OrdinalIgnoreCase))
			{
				return global::Sekai.Rendering.Mysekai.ShaderAttribute.FloorGrid;
			}
			if (materialPath.Contains("WallGrid", global::System.StringComparison.OrdinalIgnoreCase))
			{
				return global::Sekai.Rendering.Mysekai.ShaderAttribute.WallGrid;
			}
			return GetAttribute(material);
		}

		public static global::Sekai.Rendering.Mysekai.ShaderAttribute GetAttribute(global::UnityEngine.Material material)
		{
			string name = material.shader.name;
			uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(name);
			string text;
			string text2;
			if (num <= 2323141926u)
			{
				if (num <= 1547376782)
				{
					if (num <= 539128918)
					{
						if (num != 195045938)
						{
							if (num == 539128918)
							{
								text = "Mysekai/Fixture/Fence";
								goto IL_05c3;
							}
						}
						else if (name == "Mysekai/Indoor/BG")
						{
							return global::Sekai.Rendering.Mysekai.ShaderAttribute.RoomBG;
						}
					}
					else
					{
						if (num == 857055117)
						{
							text2 = "Mysekai/Character-Accessory";
							goto IL_057c;
						}
						if (num != 1140432504)
						{
							if (num == 1547376782 && name == "Mysekai/Water")
							{
								return global::Sekai.Rendering.Mysekai.ShaderAttribute.Water;
							}
						}
						else if (name == "Mysekai/Fixture/ShadowMesh")
						{
							return global::Sekai.Rendering.Mysekai.ShaderAttribute.ShadowMesh;
						}
					}
				}
				else if (num <= 1965202080)
				{
					if (num != 1777337965)
					{
						if (num == 1965202080 && name == "Mysekai/Site/FieldObject")
						{
							return GetFieldObjectShaderAttribute(material);
						}
					}
					else if (name == "Mysekai/Room/Floor")
					{
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundOpaque;
					}
				}
				else if (num != 2323141926u)
				{
					if (num != 2026781458)
					{
						if (num == 2076740733 && name == "Mysekai/Fixture/Basic")
						{
							return GetBasicFixtureShaderAttribute(material);
						}
					}
					else if (name == "Mysekai/Site/Ground")
					{
						return GetGroundAttribute(material);
					}
				}
				else if (name == "Mysekai/Fixture/TransparentBlock")
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectAlphaBlended;
				}
			}
			else if (num <= 3472870875u)
			{
				if (num <= 2542827544u)
				{
					switch (num)
					{
					case 2542827544u:
						if (!(name == "Mysekai/Fixture/Acrylic"))
						{
							break;
						}
						return GetAcrylicShaderAttribute(material);
					case 2497970405u:
						if (!(name == "Mysekai/DropItem"))
						{
							break;
						}
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.DropItem;
					}
				}
				else
				{
					if (num == 2568115014u)
					{
						text2 = "Mysekai/Character";
						goto IL_057c;
					}
					if (num != 3465535269u)
					{
						if (num == 3472870875u && name == "Mysekai/Fixture/Road")
						{
							return global::Sekai.Rendering.Mysekai.ShaderAttribute.Road;
						}
					}
					else if (name == "Mysekai/Skybox")
					{
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.Skybox;
					}
				}
			}
			else if (num <= 3979844998u)
			{
				if (num == 3599151025u)
				{
					text = "Mysekai/Fixture/Canvas";
					goto IL_05c3;
				}
				if (num == 3979844998u)
				{
					text2 = "Mysekai/Avatar";
					goto IL_057c;
				}
			}
			else if (num != 4024911196u)
			{
				if (num != 4156772313u)
				{
					if (num == 4190307845u && name == "Mysekai/Fixture/Rug")
					{
						return GetRugFixtureShaderAttribute(material);
					}
				}
				else if (name == "Mysekai/Site/Tree")
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.Tree;
				}
			}
			else if (name == "Mysekai/Object")
			{
				int num2 = material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage);
				if ((uint)num2 <= 15u)
				{
					switch (num2)
					{
					case 2:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.Wall;
					case 15:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowWallClip;
					case 12:
						break;
					case 11:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.Road;
					case 10:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.DoorOutside;
					case 9:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.ShadowMesh;
					case 8:
						return GetFieldObjectShaderAttribute(material);
					case 7:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.InnerGate;
					case 6:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.InnerGateClip;
					case 5:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.Water;
					case 4:
					case 13:
						return GetBasicFixtureShaderAttribute(material);
					case 3:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.DoorWallClip;
					case 1:
						return global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundClip;
					default:
						return GetGroundAttribute(material);
					}
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.Tree;
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return global::Sekai.Rendering.Mysekai.ShaderAttribute.None;
			IL_05c3:
			if (!(name == text))
			{
				return global::Sekai.Rendering.Mysekai.ShaderAttribute.None;
			}
			return global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectOpaque;
			IL_057c:
			if (!(name == text2))
			{
				return global::Sekai.Rendering.Mysekai.ShaderAttribute.None;
			}
			return global::Sekai.Rendering.Mysekai.ShaderAttribute.Character;
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetFieldObjectShaderAttribute(global::UnityEngine.Material material)
		{
			return material.GetInt(ShaderPropertyId.ObjectShader.FieldObjectBlendMode) switch
			{
				1 => global::Sekai.Rendering.Mysekai.ShaderAttribute.FieldObjectAlphaBlended, 
				0 => global::Sekai.Rendering.Mysekai.ShaderAttribute.FieldObjectOpaque, 
				_ => throw new global::System.ArgumentOutOfRangeException("FieldObjectBlendMode"), 
			};
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetGroundAttribute(global::UnityEngine.Material material)
		{
			return material.GetInt(ShaderPropertyId.ObjectShader.GroundObjectBlendMode) switch
			{
				1 => global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundAlphaBlended, 
				0 => global::Sekai.Rendering.Mysekai.ShaderAttribute.GroundOpaque, 
				_ => throw new global::System.ArgumentOutOfRangeException("FixtureObjectBlendMode"), 
			};
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetBasicFixtureShaderAttribute(global::UnityEngine.Material material)
		{
			bool flag = material.TryGetInt(ShaderPropertyId.FixtureShaderUsage, out var value);
			bool flag2 = material.TryGetInt(ShaderPropertyId.ObjectShader.FixtureObjectBlendMode, out var value2);
			string paramName;
			if ((flag ? value : 0) != 1)
			{
				if (flag && value != 0)
				{
					paramName = "FixtureObjectBlendMode";
					throw new global::System.ArgumentOutOfRangeException(paramName);
				}
				if (!flag2 || value2 == 0)
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectOpaque;
				}
				if ((flag2 ? value2 : 0) == 1)
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectAlphaBlended;
				}
			}
			else
			{
				if (!flag2 || value2 == 0)
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowOutsideFixtureOpaque;
				}
				if ((flag2 ? value2 : 0) == 1)
				{
					return global::Sekai.Rendering.Mysekai.ShaderAttribute.WindowOutsideFixtureAlphaBlended;
				}
			}
			paramName = "FixtureShaderUsage";
			throw new global::System.ArgumentOutOfRangeException(paramName);
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetRugFixtureShaderAttribute(global::UnityEngine.Material material)
		{
			return material.GetInt(ShaderPropertyId.ObjectShader.FixtureObjectBlendMode) switch
			{
				1 => global::Sekai.Rendering.Mysekai.ShaderAttribute.RugAlphaBlended, 
				0 => global::Sekai.Rendering.Mysekai.ShaderAttribute.RugOpaque, 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
		}

		private static global::Sekai.Rendering.Mysekai.ShaderAttribute GetAcrylicShaderAttribute(global::UnityEngine.Material material)
		{
			return material.GetInt(ShaderPropertyId.BlendMode) switch
			{
				1 => global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectAlphaBlended, 
				0 => global::Sekai.Rendering.Mysekai.ShaderAttribute.FixtureObjectOpaque, 
				_ => throw new global::System.ArgumentOutOfRangeException("FixtureObjectBlendMode"), 
			};
		}
	}
}
