using System;

namespace Sekai.Mysekai
{
	public static class ObjectShaderModuleSettingsFactory
	{
		private static readonly ObjectShaderModuleSettingsData OnlyClip = new ObjectShaderModuleSettingsData(new ObjectShaderModule[1] { ObjectShaderModule.MainTexture });

		public static ObjectShaderModuleSettingsData Get(ObjectShaderUsage usage)
		{
			if ((uint)usage <= 15u)
			{
				ObjectShaderModule[] activeModules;
				switch (usage)
				{
				case ObjectShaderUsage.Floor:
				{
					activeModules = new ObjectShaderModule[3];
					int num3 = activeModules.Length;
					activeModules[1] = ObjectShaderModule.MainTexture;
					activeModules[2] = ObjectShaderModule.Fresnel;
					return new ObjectShaderModuleSettingsData(activeModules);
				}
				case ObjectShaderUsage.CustomFixture:
					activeModules = new ObjectShaderModule[5]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.Emission,
						ObjectShaderModule.CustomFixture,
						ObjectShaderModule.Shading
					};
					goto IL_0341;
				case ObjectShaderUsage.Tree:
					activeModules = new ObjectShaderModule[5]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.Shading,
						ObjectShaderModule.Fresnel,
						ObjectShaderModule.Tree
					};
					goto IL_0341;
				case ObjectShaderUsage.Road:
					activeModules = new ObjectShaderModule[2]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture
					};
					break;
				case ObjectShaderUsage.DoorOutside:
				{
					activeModules = new ObjectShaderModule[3];
					int num2 = activeModules.Length;
					activeModules[1] = ObjectShaderModule.MainTexture;
					if (num2 == 2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					activeModules[2] = ObjectShaderModule.Shading;
					break;
				}
				case ObjectShaderUsage.ShadowMesh:
					return new ObjectShaderModuleSettingsData(new ObjectShaderModule[1]);
				case ObjectShaderUsage.FieldObject:
					activeModules = new ObjectShaderModule[7]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.TextureOverlay,
						ObjectShaderModule.Shading,
						ObjectShaderModule.Fresnel,
						ObjectShaderModule.Gradient,
						ObjectShaderModule.GodRay
					};
					goto IL_0341;
				case ObjectShaderUsage.InnerGate:
				{
					activeModules = new ObjectShaderModule[3];
					int num = activeModules.Length;
					activeModules[1] = ObjectShaderModule.MainTexture;
					if (num == 2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					activeModules[2] = ObjectShaderModule.Gate;
					break;
				}
				case ObjectShaderUsage.Water:
					activeModules = new ObjectShaderModule[4]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.Fresnel,
						ObjectShaderModule.Water
					};
					goto IL_0341;
				case ObjectShaderUsage.Fixture:
					activeModules = new ObjectShaderModule[4]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.Emission,
						ObjectShaderModule.Shading
					};
					goto IL_0341;
				case ObjectShaderUsage.Wall:
					activeModules = new ObjectShaderModule[6]
					{
						ObjectShaderModule.RenderingSettings,
						ObjectShaderModule.MainTexture,
						ObjectShaderModule.TextureOverlay,
						ObjectShaderModule.Shading,
						ObjectShaderModule.Fresnel,
						ObjectShaderModule.GodRay
					};
					goto IL_0341;
				case ObjectShaderUsage.GroundClip:
				case ObjectShaderUsage.DoorWallClip:
				case ObjectShaderUsage.InnerGateClip:
				case ObjectShaderUsage.WindowWallClip:
					return OnlyClip;
				default:
					{
						activeModules = new ObjectShaderModule[5]
						{
							ObjectShaderModule.RenderingSettings,
							ObjectShaderModule.MainTexture,
							ObjectShaderModule.TextureOverlay,
							ObjectShaderModule.Fresnel,
							ObjectShaderModule.Shading
						};
						goto IL_0341;
					}
					IL_0341:
					return new ObjectShaderModuleSettingsData(activeModules);
				}
				return new ObjectShaderModuleSettingsData(activeModules);
			}
			throw new global::System.ArgumentOutOfRangeException("usage", usage, null);
		}
	}
}
