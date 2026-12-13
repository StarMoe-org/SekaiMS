using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public class EmissiveAnimator : global::UnityEngine.MonoBehaviour
	{
		public enum TimeMode
		{
			SceneTime,
			RhythmTime
		}

		[global::System.SerializableAttribute]
		public class EmissiveMaterialAnimator
		{
			[global::UnityEngine.HeaderAttribute("Source")]
			public global::UnityEngine.Renderer renderer;

			public int materialIndex;

			public float emissiveIntensity;

			[global::UnityEngine.HeaderAttribute("Animator")]
			public CurveAnimator animator = new CurveAnimator();

			public EmissiveMaterialAnimator(global::UnityEngine.Renderer renderer, int materialIndex, float emissiveIntensity)
			{
				this.renderer = renderer;
				this.materialIndex = materialIndex;
				this.emissiveIntensity = emissiveIntensity;
			}

			public EmissiveMaterialAnimator(global::UnityEngine.Renderer renderer, int materialIndex, float emissiveIntensity, CurveAnimator animator)
			{
				this.renderer = renderer;
				this.materialIndex = materialIndex;
				this.emissiveIntensity = emissiveIntensity;
				this.animator = animator;
			}

			public override string ToString()
			{
				return string.Format("{0} / Material: {1} / Emissive: {2}", (!(renderer != null)) ? "<null>" : renderer.name, materialIndex, emissiveIntensity);
			}
		}

		[global::System.SerializableAttribute]
		public class Serializer
		{
			[global::System.SerializableAttribute]
			public class EmissiveMaterialAnimatorSerializer
			{
				[global::UnityEngine.HeaderAttribute("Source")]
				public string renderer;

				public int materialIndex;

				public float emissiveIntensity;

				[global::UnityEngine.HeaderAttribute("Animator")]
				public CurveAnimator animator = new CurveAnimator();

				public EmissiveMaterialAnimatorSerializer(UnityEngine.Object renderer, int materialIndex, float emissiveIntensity, CurveAnimator animator)
				{
					this.renderer = ((!(renderer != null)) ? "" : renderer.name);
					this.materialIndex = materialIndex;
					this.emissiveIntensity = emissiveIntensity;
					this.animator = animator;
				}
			}

			public bool updateAutomatically = true;

			public TimeMode timeMode = TimeMode.RhythmTime;

			public double timeScale = 1.0;

			public double timeOffset;

			public float globalWeight = 1f;

			public EmissiveMaterialAnimatorSerializer[] emissiveAnimators;

			public Serializer(bool updateAutomatically, TimeMode timeMode, double timeScale, double timeOffset, float globalWeight, EmissiveMaterialAnimatorSerializer[] emissiveAnimators)
			{
				this.updateAutomatically = updateAutomatically;
				this.timeMode = timeMode;
				this.timeScale = timeScale;
				this.emissiveAnimators = emissiveAnimators;
				this.timeOffset = timeOffset;
				this.globalWeight = globalWeight;
			}

			public void ApplyToAnimator(EmissiveAnimator targetAnimator, global::UnityEngine.GameObject rootObject)
			{
				if (!(targetAnimator == null))
				{
					global::UnityEngine.GameObject rootObject2 = ((!(rootObject == null)) ? rootObject : targetAnimator.gameObject);
					targetAnimator.updateAutomatically = updateAutomatically;
					targetAnimator.timeMode = timeMode;
					double num = timeScale;
					double num2 = timeOffset;
					targetAnimator.timeScale = num;
					targetAnimator.timeOffset = num2;
					targetAnimator.globalWeight = globalWeight;
					targetAnimator.SetEmissiveAnimators(BuildMaterialAnimators(emissiveAnimators, rootObject2));
				}
				static EmissiveMaterialAnimator[] BuildMaterialAnimators(EmissiveMaterialAnimatorSerializer[] serializers, global::UnityEngine.GameObject rootObject3)
				{
					if (serializers != null)
					{
						if (serializers.Length == 0)
						{
							return global::System.Array.Empty<EmissiveMaterialAnimator>();
						}
						global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator> list = new global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator>(serializers.Length);
						if (serializers.Length >= 1)
						{
							long num3 = 0L;
							while (true)
							{
								EmissiveMaterialAnimatorSerializer emissiveMaterialAnimatorSerializer = serializers[(nint)num3];
								if (emissiveMaterialAnimatorSerializer != null)
								{
									list.Add(new EmissiveMaterialAnimator(rootObject3.FindChildComponentByName<global::UnityEngine.Renderer>(emissiveMaterialAnimatorSerializer.renderer), emissiveMaterialAnimatorSerializer.materialIndex, emissiveMaterialAnimatorSerializer.emissiveIntensity, emissiveMaterialAnimatorSerializer.animator));
								}
								if (num3 + 1L >= serializers.Length)
								{
									break;
								}
								num3++;
							}
							return list.ToArray();
						}
						return list.ToArray();
					}
					return global::System.Array.Empty<EmissiveMaterialAnimator>();
				}
			}

			public static Serializer BuildSerializer(EmissiveAnimator sourceAnimator)
			{
				if (!(sourceAnimator == null))
				{
					return new Serializer(emissiveAnimators: BuildAnimatorSerializers(sourceAnimator.emissiveAnimators), updateAutomatically: sourceAnimator.updateAutomatically, timeMode: sourceAnimator.timeMode, timeScale: sourceAnimator.timeScale, timeOffset: sourceAnimator.timeOffset, globalWeight: sourceAnimator.globalWeight);
				}
				return null;
				static EmissiveMaterialAnimatorSerializer[] BuildAnimatorSerializers(EmissiveMaterialAnimator[] sourceAnimators)
				{
					if (sourceAnimators != null)
					{
						if (sourceAnimators.Length == 0)
						{
							return global::System.Array.Empty<EmissiveMaterialAnimatorSerializer>();
						}
						global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.Serializer.EmissiveMaterialAnimatorSerializer> list = new global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.Serializer.EmissiveMaterialAnimatorSerializer>(sourceAnimators.Length);
						if (sourceAnimators.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								EmissiveMaterialAnimator emissiveMaterialAnimator = sourceAnimators[(nint)num];
								if (emissiveMaterialAnimator != null)
								{
									list.Add(new EmissiveMaterialAnimatorSerializer(emissiveMaterialAnimator.renderer, emissiveMaterialAnimator.materialIndex, emissiveMaterialAnimator.emissiveIntensity, emissiveMaterialAnimator.animator));
								}
								if (num + 1L >= sourceAnimators.Length)
								{
									break;
								}
								num++;
							}
							return list.ToArray();
						}
						return list.ToArray();
					}
					return global::System.Array.Empty<EmissiveMaterialAnimatorSerializer>();
				}
			}
		}

		[global::UnityEngine.TooltipAttribute("LateUpdateで自動的に適用するか（動作確認用）")]
		[global::UnityEngine.HeaderAttribute("Updates")]
		public bool updateAutomatically;

		[global::UnityEngine.TooltipAttribute("時間の種類")]
		public TimeMode timeMode = TimeMode.RhythmTime;

		[global::UnityEngine.TooltipAttribute("シーンの経過時間に乗算される係数。timeOffsetの加算の後にかかります。")]
		public double timeScale = 1.0;

		[global::UnityEngine.TooltipAttribute("シーンの経過時間に加算されるオフセット値")]
		public double timeOffset;

		[global::UnityEngine.TooltipAttribute("登録レンダラーにかかるエミッシブのウェイト値。元のマテリアルのEmissiveIntensityに乗算でかかる数値。")]
		[global::UnityEngine.HeaderAttribute("Global Weight")]
		public float globalWeight = 1f;

		[global::UnityEngine.TooltipAttribute("各レンダラーとマテリアルのエミッシブアニメーター")]
		[global::UnityEngine.HeaderAttribute("Animators")]
		[global::UnityEngine.SerializeField]
		private EmissiveMaterialAnimator[] emissiveAnimators;

		private static readonly int EmissiveIntensityPropertyId = global::UnityEngine.Shader.PropertyToID("_EmissiveIntensity");

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public global::System.Collections.Generic.IList<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator> EmissiveAnimators => emissiveAnimators;

		public void SetEmissiveAnimators(global::System.Collections.Generic.IList<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator> newAnimators)
		{
			emissiveAnimators = newAnimators.CopyToArray();
		}

		private void Apply()
		{
			double timeSinceLevelLoadAsDouble = global::UnityEngine.Time.timeSinceLevelLoadAsDouble;
			Apply(timeSinceLevelLoadAsDouble, timeSinceLevelLoadAsDouble * 120.0 / 60.0);
		}

		public void Apply(double sceneTime, double rhythmTime)
		{
			EmissiveMaterialAnimator[] array = emissiveAnimators;
			if (array == null)
			{
				return;
			}
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = propertyBlock;
			TimeMode timeMode = this.timeMode;
			double num = timeScale;
			if (materialPropertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
				array = emissiveAnimators;
			}
			if (array.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				EmissiveMaterialAnimator emissiveMaterialAnimator = array[(nint)num2];
				float num4 = emissiveMaterialAnimator.animator.Evaluate(num * ((timeMode != TimeMode.SceneTime) ? rhythmTime : sceneTime));
				global::UnityEngine.Renderer renderer = emissiveMaterialAnimator.renderer;
				float emissiveIntensity = emissiveMaterialAnimator.emissiveIntensity;
				int materialIndex = emissiveMaterialAnimator.materialIndex;
				global::UnityEngine.MaterialPropertyBlock properties = propertyBlock;
				float num5 = globalWeight;
				renderer.GetPropertyBlock(properties, materialIndex);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = propertyBlock;
				int emissiveIntensityPropertyId = EmissiveIntensityPropertyId;
				float num6 = num4 * num5 * emissiveIntensity;
				float num7 = 0f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				materialPropertyBlock2.SetFloat(emissiveIntensityPropertyId, (num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
				renderer.SetPropertyBlock(propertyBlock, materialIndex);
				if (num3 + 1 >= array.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		[global::UnityEngine.ContextMenu("エミッシブが有効なレンダラーを検出")]
		public void FindEmissiveRenderers()
		{
			FindEmissiveRenderers(gameObject);
		}

		public void FindEmissiveRenderers(global::UnityEngine.GameObject rootObject)
		{
			emissiveAnimators = FindEmissiveRendererItems(rootObject);
			static EmissiveMaterialAnimator[] FindEmissiveRendererItems(global::UnityEngine.GameObject gameObject)
			{
				int nameID = global::UnityEngine.Shader.PropertyToID("_EnableEmissive");
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator> list = new global::System.Collections.Generic.List<global::FUnit.EmissiveAnimator.EmissiveMaterialAnimator>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
						global::UnityEngine.Material[] materials = GetMaterials(renderer);
						int num2 = materials.Length;
						if (num2 >= 1)
						{
							if (num2 == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								global::UnityEngine.Material material = materials[(nint)num3];
								if (material.HasProperty(nameID) && material.GetInt(nameID) != 0 && material.HasProperty(EmissiveIntensityPropertyId))
								{
									list.Add(new EmissiveMaterialAnimator(renderer, num4, material.GetFloat(EmissiveIntensityPropertyId)));
								}
								if (num2 + -1 == num4)
								{
									break;
								}
								if ((uint)(num4 + 1) >= (uint)materials.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
						if (num + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
		}

		private static global::UnityEngine.Material[] GetMaterials(global::UnityEngine.Renderer renderer)
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				return renderer.materials;
			}
			return renderer.sharedMaterials;
		}

		private void Start()
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			if (emissiveAnimators == null)
			{
				emissiveAnimators = global::System.Array.Empty<EmissiveMaterialAnimator>();
			}
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				double timeSinceLevelLoadAsDouble = global::UnityEngine.Time.timeSinceLevelLoadAsDouble;
				Apply(timeSinceLevelLoadAsDouble, timeSinceLevelLoadAsDouble * 120.0 / 60.0);
			}
		}
	}
}
