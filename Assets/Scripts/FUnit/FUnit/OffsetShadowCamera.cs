using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class OffsetShadowCamera : global::UnityEngine.MonoBehaviour
	{
		public enum CastTiming
		{
			Manual,
			OnPreCull,
			LateUpdate
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass27_0
		{
			public OffsetShadowCamera _003C_003E4__this;

			public global::UnityEngine.RenderTexture targetTexture;
		}

		[global::UnityEngine.HeaderAttribute("タイミング")]
		public CastTiming castTiming;

		[global::UnityEngine.HeaderAttribute("描画サイズによるカリング")]
		public bool enableScreenSizeCulling = true;

		public float worldHeadSize = 0.4f;

		public float minHeadScreenRatio = 0.1f;

		[global::UnityEngine.TooltipAttribute("カメラの距離によるカリングの有効化")]
		[global::UnityEngine.HeaderAttribute("距離によるカリング")]
		public bool enableDistanceCulling;

		[global::UnityEngine.TooltipAttribute("カリングするカメラ距離。enableDistanceCullingがtrueの場合適用されます。")]
		public float cameraCullDistance = 20f;

		[global::UnityEngine.HeaderAttribute("方向カリング")]
		public bool enableDirectionalCulling = true;

		public float directionalDotLimit = 0.88f;

		[global::UnityEngine.HeaderAttribute("シャドウパラメータ")]
		[global::UnityEngine.RangeAttribute(0f, 6f)]
		[global::UnityEngine.TooltipAttribute("陰影の強さ")]
		public float shadowStrength = 1f;

		[global::UnityEngine.TooltipAttribute("シーン全体の陰影のオフセット値")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 shadowOffset = new global::UnityEngine.Vector2
		{
			x = -1f,
			y = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("カメラ方向のオフセット値")]
		private float depthBias = 0.002f;

		[global::UnityEngine.TooltipAttribute("レガシーシェーダー")]
		[global::UnityEngine.HeaderAttribute("レンダーリング")]
		public global::UnityEngine.Shader cameraShader;

		[global::UnityEngine.TooltipAttribute("Casterに使われるシェーダー")]
		public global::UnityEngine.Shader casterShader;

		[global::UnityEngine.TooltipAttribute("Receiverに使われるシェーダー")]
		public global::UnityEngine.Shader receiverShader;

		[global::UnityEngine.TooltipAttribute("対象のカメラ")]
		public global::UnityEngine.Camera mainCamera;

		public AutoRenderTarget autoRenderTarget = new AutoRenderTarget(new global::UnityEngine.RenderTextureFormat[2]
		{
			global::UnityEngine.RenderTextureFormat.R8,
			global::UnityEngine.RenderTextureFormat.ARGB32
		});

		private const float DefaultDepthBias = 0.002f;

		private const string GlobalEnableDropShadowKeyword = "GLOBAL_ENABLE_DROP_SHADOW";

		private static int globalShadowOffsetProperty;

		private static int offsetShadowMapProperty;

		private static int offsetShadowDepthBiasProperty;

		private static int shadowStrengthProperty;

		private static int shadowOffsetProperty;

		private OffsetShadowCastersRegistry casters;

		private bool isInitialized;

		private bool hasCasters;

		private bool hasCameras;

		private bool shadowsEnabled = true;

		private global::UnityEngine.Rendering.CommandBuffer shadowCommandBuffer;

		private CameraFrustum cameraFrustum;

		private global::UnityEngine.Material casterMaterial;

		private global::UnityEngine.Material receiverMaterial;

		private global::UnityEngine.Texture emptyTexture;

		private bool[] characterVisibilities;

		public global::UnityEngine.Vector2 ShadowOffset
		{
			get
			{
				return shadowOffset;
			}
			set
			{
				shadowOffset = value;
			}
		}

		public float DepthBias
		{
			get
			{
				return depthBias;
			}
			set
			{
				depthBias = value;
			}
		}

		[global::UnityEngine.ContextMenu("Depth Biasをリセット")]
		public void ResetDepthBiasToDefault()
		{
			depthBias = 0.002f;
		}

		public static void DisableShadows(global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			commandBuffer.DisableShaderKeyword("GLOBAL_ENABLE_DROP_SHADOW");
		}

		public static void EnableShadows(global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			commandBuffer.EnableShaderKeyword("GLOBAL_ENABLE_DROP_SHADOW");
		}

		public void Initialize()
		{
			if (cameraShader == null)
			{
				cameraShader = global::UnityEngine.Shader.Find("FlightUnit/EnStars/OffsetShadowMap");
			}
			if (casterShader == null)
			{
				casterShader = global::UnityEngine.Shader.Find("FlightUnit/EnStars/OffsetShadowMapCaster");
			}
			if (receiverShader == null)
			{
				receiverShader = global::UnityEngine.Shader.Find("FlightUnit/EnStars/OffsetShadowMapReceiver");
			}
			if (cameraFrustum == null)
			{
				cameraFrustum = new CameraFrustum();
			}
			RecreateEmptyTexture();
			OffsetShadowCastersRegistry offsetShadowCastersRegistry = casters;
			if (offsetShadowCastersRegistry == null)
			{
				bool flag = OffsetShadowCastersLocator.TryGetInstance(out casters);
				offsetShadowCastersRegistry = casters;
			}
			hasCasters = offsetShadowCastersRegistry != null;
			AcquireShaderProperties();
			if (mainCamera == null)
			{
				mainCamera = global::UnityEngine.Camera.main;
			}
			hasCameras = mainCamera != null;
			global::UnityEngine.Camera component = GetComponent<global::UnityEngine.Camera>();
			if (component != null && component != mainCamera && component.enabled)
			{
				component.enabled = false;
			}
			if (!hasCameras)
			{
				global::UnityEngine.Debug.LogError(string.Format("カメラが登録されていません！ {0}\n{1} : {2}", name, "mainCamera", mainCamera), gameObject);
			}
			AutoRenderTarget autoRenderTarget = this.autoRenderTarget;
			if (autoRenderTarget != null)
			{
				autoRenderTarget.LogContext = gameObject;
			}
			InitializeMaterials();
			ApplyShaderProperties(applyEmpty: false);
			ApplyShadows(shadowsEnabled);
			isInitialized = true;
			void InitializeMaterials()
			{
				casterMaterial = new global::UnityEngine.Material(casterShader);
				casterMaterial.SetVector(shadowOffsetProperty, new global::UnityEngine.Vector4
				{
					x = 0.015f,
					y = 0.01f
				});
				receiverMaterial = new global::UnityEngine.Material(receiverShader);
				receiverMaterial.SetVector(shadowOffsetProperty, new global::UnityEngine.Vector4
				{
					x = 0.015f,
					y = 0.01f
				});
			}
		}

		public void CastShadows()
		{
			bool applyEmpty;
			if (shadowsEnabled)
			{
				if (!isInitialized)
				{
					Initialize();
				}
				if (hasCasters && hasCameras)
				{
					global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> characterRecords = casters.CharacterRecords;
					if (characterRecords != null && characterRecords.Count != 0)
					{
						AutoRenderTarget autoRenderTarget = this.autoRenderTarget;
						if (autoRenderTarget == null)
						{
							this.autoRenderTarget = new AutoRenderTarget(new global::UnityEngine.RenderTextureFormat[2]
							{
								global::UnityEngine.RenderTextureFormat.R8,
								global::UnityEngine.RenderTextureFormat.ARGB32
							});
							autoRenderTarget = this.autoRenderTarget;
						}
						global::UnityEngine.RenderTexture renderTexture = autoRenderTarget.AcquireRenderTexture(mainCamera);
						if (!(renderTexture == null))
						{
							if (!renderTexture.IsCreated())
							{
								global::UnityEngine.Debug.LogError($"レンダーターゲットを作成できません: {this}", gameObject);
							}
							else
							{
								characterVisibilities = PerformCulling(casters.CharacterRecords, characterVisibilities);
								bool[] array = characterVisibilities;
								int num = array.Length;
								if (num >= 1)
								{
									int num2 = 0;
									long num3 = 0L;
									while (true)
									{
										if (num == num2)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if (array[(nint)num3])
										{
											break;
										}
										if (num == num2 + 1)
										{
											applyEmpty = true;
											goto IL_03bb;
										}
										num3 = (uint)(num2 + 1);
										num2++;
									}
									_003C_003Ec__DisplayClass27_0 obj = new _003C_003Ec__DisplayClass27_0
									{
										_003C_003E4__this = this,
										targetTexture = renderTexture
									};
									_003CCastShadows_003Eg__RecreateRenderCommandBuffer_007C27_0(ref obj);
									global::UnityEngine.Graphics.ExecuteCommandBuffer(shadowCommandBuffer);
									applyEmpty = false;
									goto IL_03bb;
								}
							}
						}
						else
						{
							global::UnityEngine.Debug.LogError($"レンダーターゲットを作成できません: {this}", gameObject);
						}
					}
				}
			}
			applyEmpty = true;
			IL_03bb:
			ApplyShaderProperties(applyEmpty);
		}

		private static void AcquireShaderProperties()
		{
			globalShadowOffsetProperty = global::UnityEngine.Shader.PropertyToID("_GlobalShadowOffset");
			offsetShadowMapProperty = global::UnityEngine.Shader.PropertyToID("_OffsetShadowMap");
			offsetShadowDepthBiasProperty = global::UnityEngine.Shader.PropertyToID("_OffsetShadowDepthBias");
			shadowStrengthProperty = global::UnityEngine.Shader.PropertyToID("_ShadowStrength");
			shadowOffsetProperty = global::UnityEngine.Shader.PropertyToID("_OffsetShadowCoordinates");
		}

		private void ApplyShadows(bool enable)
		{
			if (enable)
			{
				if (!global::UnityEngine.Shader.IsKeywordEnabled("GLOBAL_ENABLE_DROP_SHADOW"))
				{
					global::UnityEngine.Shader.EnableKeyword("GLOBAL_ENABLE_DROP_SHADOW");
				}
			}
			else
			{
				ApplyShaderProperties(applyEmpty: true);
			}
		}

		private void AcquireCasters()
		{
			OffsetShadowCastersRegistry offsetShadowCastersRegistry = casters;
			if (offsetShadowCastersRegistry == null)
			{
				bool flag = OffsetShadowCastersLocator.TryGetInstance(out casters);
				offsetShadowCastersRegistry = casters;
			}
			hasCasters = offsetShadowCastersRegistry != null;
		}

		private void ApplyShaderProperties(bool applyEmpty)
		{
			if (globalShadowOffsetProperty != 0)
			{
				if (applyEmpty)
				{
					goto IL_005d;
				}
			}
			else
			{
				AcquireShaderProperties();
				if (applyEmpty)
				{
					goto IL_005d;
				}
			}
			IL_0069:
			float x = shadowOffset.x;
			float y = shadowOffset.y;
			global::UnityEngine.Shader.SetGlobalVector(globalShadowOffsetProperty, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			global::UnityEngine.Shader.SetGlobalFloat(offsetShadowDepthBiasProperty, depthBias);
			global::UnityEngine.Shader.SetGlobalTexture(offsetShadowMapProperty, (!applyEmpty) ? autoRenderTarget.RenderTarget : emptyTexture);
			global::UnityEngine.Shader.SetGlobalFloat(shadowStrengthProperty, shadowStrength);
			return;
			IL_005d:
			RecreateEmptyTexture();
			goto IL_0069;
		}

		private void RecreateEmptyTexture()
		{
			if (!(emptyTexture != null))
			{
				emptyTexture = SolidColorTexture.Create(default(global::UnityEngine.Color));
			}
		}

		private bool[] PerformCulling(global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> characterRecords, bool[] visibleStates)
		{
			bool flag = default;
			int count = characterRecords.Count;
			bool[] array = ((visibleStates == null) ? new bool[count] : ((count != visibleStates.Length) ? new bool[count] : visibleStates));
			CameraFrustum.Plane[] array2 = cameraFrustum.UpdateFrustum(mainCamera);
			global::UnityEngine.Transform transform = mainCamera.transform;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Vector3 up = transform.up;
			if (count >= 1)
			{
				float num = minHeadScreenRatio;
				int num2 = 0;
				long num3 = 0L;
				int num4 = -32;
				while (true)
				{
					OffsetShadowCastersRegistry.CharacterRecord characterRecord = characterRecords[num2];
					global::UnityEngine.Vector3 position2 = characterRecord.headBone.position;
					if (enableDirectionalCulling)
					{
						float num7;
						float num8;
						float num9;
						if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) > 1E-05f)
						{
							float num5 = (position2.z - position.z) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
							float num6 = (position2.x - position.x) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
							num7 = (position2.y - position.y) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
							num8 = num6;
							num9 = num5;
						}
						else
						{
							num8 = global::UnityEngine.Vector3.zero.x;
							num7 = global::UnityEngine.Vector3.zero.y;
							num9 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Vector3 forward2 = characterRecord.headBone.forward;
						float num10 = directionalDotLimit;
						if (num9 * forward2.z + (num8 * forward2.x + num7 * forward2.y) >= num10)
						{
							goto IL_0862;
						}
					}
					if (enableDistanceCulling)
					{
						float num11 = cameraCullDistance;
						if (forward.z * (position2.z - position.z) + (forward.x * (position2.x - position.x) + forward.y * (position2.y - position.y)) > num11)
						{
							goto IL_0862;
						}
					}
					if (enableScreenSizeCulling)
					{
						global::UnityEngine.Camera camera = mainCamera;
						float num12 = worldHeadSize;
						global::UnityEngine.Vector3 vector = camera.WorldToViewportPoint(new global::UnityEngine.Vector3
						{
							x = position2.x + up.x * num12,
							y = position2.y + up.y * num12,
							z = position2.z + up.z * num12
						});
						global::UnityEngine.Vector3 vector2 = mainCamera.WorldToViewportPoint(position2);
						if (num * num > (vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)))
						{
							goto IL_0862;
						}
					}
					if (!characterRecords[num2].HasActiveRenderers())
					{
						goto IL_0862;
					}
					float worldScaledRadius = characterRecords[num2].GetWorldScaledRadius();
					int num13 = array2.Length;
					if ((long)((ulong)(uint)num13 << 32) >= 1L)
					{
						long num14 = 0L;
						while (true)
						{
							if ((uint)num13 == num14)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (worldScaledRadius < array2[(nint)num14].GetPointDistance(position2))
							{
								break;
							}
							if (num13 == num14 + 1L)
							{
								goto IL_0826;
							}
							num14++;
						}
						if (num14 < num13)
						{
							goto IL_0862;
						}
					}
					goto IL_0826;
					IL_0898:
					array[(nint)(num4 + 32L)] = flag;
					if (num3 + 1L == (uint)count)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
					continue;
					IL_0826:
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					flag = true;
					goto IL_0898;
					IL_0862:
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					flag = false;
					goto IL_0898;
				}
			}
			return array;
		}

		private void Awake()
		{
			RecreateEmptyTexture();
			OffsetShadowCastersRegistry offsetShadowCastersRegistry = casters;
			if (offsetShadowCastersRegistry == null)
			{
				bool flag = OffsetShadowCastersLocator.TryGetInstance(out casters);
				offsetShadowCastersRegistry = casters;
			}
			hasCasters = offsetShadowCastersRegistry != null;
			AcquireShaderProperties();
			ApplyShaderProperties(applyEmpty: false);
		}

		private void Start()
		{
			if (!isInitialized)
			{
				Initialize();
			}
		}

		private void OnEnable()
		{
			shadowsEnabled = true;
			ApplyShadows(enable: true);
		}

		private void OnDisable()
		{
			shadowsEnabled = false;
			ApplyShadows(enable: false);
		}

		private void OnPreCull()
		{
			if (castTiming == CastTiming.OnPreCull)
			{
				CastShadows();
			}
		}

		private void LateUpdate()
		{
			if (castTiming == CastTiming.LateUpdate)
			{
				CastShadows();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CCastShadows_003Eg__RecreateRenderCommandBuffer_007C27_0(ref _003C_003Ec__DisplayClass27_0 P_0)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = shadowCommandBuffer;
			if (commandBuffer == null)
			{
				shadowCommandBuffer = new global::UnityEngine.Rendering.CommandBuffer
				{
					name = name
				};
				commandBuffer = shadowCommandBuffer;
			}
			commandBuffer.Clear();
			global::UnityEngine.RenderTexture renderTexture = P_0.targetTexture;
			shadowCommandBuffer.SetRenderTarget(renderTexture);
			shadowCommandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			global::UnityEngine.Camera camera = mainCamera;
			shadowCommandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, mainCamera.projectionMatrix);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = shadowCommandBuffer;
			float x = shadowOffset.x;
			float y = shadowOffset.y;
			commandBuffer2.SetGlobalVector(globalShadowOffsetProperty, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			shadowCommandBuffer.SetGlobalFloat(offsetShadowDepthBiasProperty, depthBias);
			global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> characterRecords = casters.CharacterRecords;
			int count = characterRecords.Count;
			if (count < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = -32;
			int num3 = 0;
			while (true)
			{
				bool[] array = characterVisibilities;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)(num2 + 32L)])
				{
					OffsetShadowCastersRegistry.CharacterRecord characterRecord = characterRecords[num3];
					OffsetShadowCastersRegistry.CharacterRecord characterRecord2 = characterRecords[num3];
					if (characterRecord2.receivers.Length >= 1)
					{
						long num4 = 0L;
						int num5 = 0;
						bool flag = false;
						while (true)
						{
							global::UnityEngine.Renderer renderer = characterRecord2.receivers[(nint)num4].renderer;
							if (renderer is null)
							{
								throw new global::System.NullReferenceException();
							}
							int subMeshIndex = characterRecord2.receivers[(nint)num4].subMeshIndex;
							if (renderer.enabled && renderer.gameObject.activeInHierarchy)
							{
								shadowCommandBuffer.DrawRenderer(renderer, receiverMaterial, subMeshIndex);
								flag = true;
							}
							if (num5 + 1 >= characterRecord2.receivers.Length)
							{
								break;
							}
							num4 = (uint)(num5 + 1);
							num5++;
						}
						if (flag && characterRecord.casters.Length >= 1)
						{
							long num6 = 0L;
							int num7 = 0;
							while (true)
							{
								global::UnityEngine.Renderer renderer2 = characterRecord.casters[(nint)num6].renderer;
								if (renderer2 is null)
								{
									throw new global::System.NullReferenceException();
								}
								int subMeshIndex2 = characterRecord.casters[(nint)num6].subMeshIndex;
								if (renderer2.enabled && renderer2.gameObject.activeInHierarchy)
								{
									shadowCommandBuffer.DrawRenderer(renderer2, casterMaterial, subMeshIndex2);
								}
								if (num7 + 1 >= characterRecord.casters.Length)
								{
									break;
								}
								num6 = (uint)(num7 + 1);
								num7++;
							}
						}
					}
				}
				if (num + 1L == (uint)count)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}
	}
}
