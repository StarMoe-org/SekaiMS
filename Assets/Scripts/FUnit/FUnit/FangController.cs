using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class FangController : global::UnityEngine.MonoBehaviour
	{
		internal interface IFangEnabler
		{
			void SetEnabled(bool enabled);

			void RestoreComponents();
		}

		private class FangRendererEnabler : IFangEnabler
		{
			private readonly global::System.Collections.Generic.IList<global::UnityEngine.Renderer> renderers;

			public FangRendererEnabler(global::System.Collections.Generic.IList<global::UnityEngine.Renderer> renderers)
			{
				this.renderers = renderers;
			}

			public void SetEnabled(bool enabled)
			{
				int count = renderers.Count;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					renderers[num].enabled = enabled;
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}

			public void RestoreComponents()
			{
				int count = renderers.Count;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					renderers[num].enabled = true;
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}

			public override string ToString()
			{
				global::System.Collections.Generic.IList<global::UnityEngine.Renderer> list = renderers;
				int num;
				string arg;
				string format;
				if (list != null)
				{
					num = list.Count;
					string obj = ((list != null) ? "{0} : Renderer count: {1}" : null);
					arg = ((list != null) ? "FangRendererEnabler" : null);
					format = obj;
				}
				else
				{
					arg = "FangRendererEnabler";
					format = "{0} : Renderer count: {1}";
					num = 0;
				}
				return string.Format(format, arg, num);
			}
		}

		private class FangBlendShapeEnabler : IFangEnabler
		{
			private readonly global::UnityEngine.SkinnedMeshRenderer renderer;

			private readonly int blendShapeIndex;

			private readonly BlendShapeSetter blendShapeSetter;

			private readonly bool hasBlendShapeSetter;

			public FangBlendShapeEnabler(global::UnityEngine.SkinnedMeshRenderer renderer, int blendShapeIndex, BlendShapeSetter blendShapeSetter = null)
			{
				this.renderer = renderer;
				this.blendShapeSetter = blendShapeSetter;
				this.blendShapeIndex = blendShapeIndex;
				hasBlendShapeSetter = blendShapeSetter != null;
			}

			public void SetEnabled(bool enabled)
			{
				if (hasBlendShapeSetter)
				{
					blendShapeSetter.enabled = false;
				}
				renderer.SetBlendShapeWeight(blendShapeIndex, (!enabled) ? 0f : 100f);
			}

			public void RestoreComponents()
			{
				if (hasBlendShapeSetter)
				{
					blendShapeSetter.enabled = true;
				}
			}

			public override string ToString()
			{
				object[] array = new object[4];
				string text;
				if ("FangBlendShapeEnabler" != null)
				{
					if (!("FangBlendShapeEnabler" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text = "FangBlendShapeEnabler";
				}
				else
				{
					text = null;
				}
				array[0] = text;
				array[1] = renderer;
				array[2] = blendShapeIndex;
				object obj2 = hasBlendShapeSetter;
				if (obj2 != null)
				{
					array[3] = obj2;
					return string.Format("{0} : {1} : {2} : hasBlendShapeSetter: {3}", array);
				}
				array[3] = obj2;
				return string.Format("{0} : {1} : {2} : hasBlendShapeSetter: {3}", array);
			}
		}

		public const string FangBlendShapeName = "M_Mth_B_TDevil_Up";

		public bool applyAutomatically = true;

		public bool areFangsVisible;

		private const global::System.StringComparison NameComparison = global::System.StringComparison.OrdinalIgnoreCase;

		private IFangEnabler fangEnabler;

		public void Apply()
		{
			fangEnabler?.SetEnabled(areFangsVisible);
		}

		private static IFangEnabler AutoBuildFangEnabler(global::UnityEngine.GameObject rootObject)
		{
			IFangEnabler fangEnabler = BuildFromFangConstraint(rootObject);
			if (fangEnabler == null)
			{
				fangEnabler = BuildFromBlendShape(rootObject);
				if (fangEnabler != null)
				{
					return fangEnabler;
				}
				return BuildFromFangObjects(rootObject);
			}
			return fangEnabler;
			static IFangEnabler BuildFromBlendShape(global::UnityEngine.GameObject gameObject)
			{
				if (!FangConstraint.TryFindMouthRenderer(gameObject.transform, out var mouthRenderer))
				{
					return null;
				}
				int num = FindFangBlendShapeIndex(mouthRenderer);
				if (num != -1)
				{
					BlendShapeSetter blendShapeSetter = FindMatchingBlendShapeSetter(gameObject, mouthRenderer, num);
					if (blendShapeSetter != null)
					{
						global::UnityEngine.Debug.Log("<b>FangController : " + gameObject.name + "</b> の <b>BlendShapeSetter</b> を無効化", gameObject);
						blendShapeSetter.enabled = false;
					}
					return new FangBlendShapeEnabler(mouthRenderer, num, blendShapeSetter);
				}
				return null;
			}
			static IFangEnabler BuildFromFangConstraint(global::UnityEngine.GameObject gameObject)
			{
				if (gameObject.TryGetComponent<FangConstraint>(out var component))
				{
					global::UnityEngine.Transform[] fangs = component.Fangs;
					if (fangs == null)
					{
						return null;
					}
					if (fangs.Length == 0)
					{
						return null;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>(fangs.Length);
					if (fangs.Length >= 1)
					{
						long numLocal2 = 0L;
						int num2 = 0;
						while (true)
						{
							if (fangs[(nint)numLocal2].TryGetComponent<global::UnityEngine.Renderer>(out var component2))
							{
								list.Add(component2);
							}
							if (num2 + 1 >= fangs.Length)
							{
								break;
							}
							numLocal2++;
							num2++;
						}
					}
					if (list.Count < 1)
					{
						return null;
					}
					return new FangRendererEnabler(list);
				}
				return null;
			}
			static IFangEnabler BuildFromFangObjects(global::UnityEngine.GameObject rootObject2)
			{
				global::System.Collections.Generic.IList<global::UnityEngine.Renderer> listLocal2 = FangConstraint.FindDefaultFangs<global::UnityEngine.Renderer>(rootObject2);
				if (listLocal2.Count >= 1)
				{
					return new FangRendererEnabler(listLocal2);
				}
				return null;
			}
			static int FindFangBlendShapeIndex(global::UnityEngine.SkinnedMeshRenderer renderer)
			{
				global::UnityEngine.Mesh sharedMesh = renderer.sharedMesh;
				if (!(sharedMesh == null))
				{
					int numLocal3 = sharedMesh.blendShapeCount;
					while (true)
					{
						if (numLocal3 + -1 < 0)
						{
							return -1;
						}
						if (IsFangBlendShapeName(sharedMesh.GetBlendShapeName(numLocal3 + -1)))
						{
							break;
						}
						numLocal3 += -1;
					}
					return numLocal3 + -1;
				}
				return -1;
			}
			static BlendShapeSetter FindMatchingBlendShapeSetter(global::UnityEngine.GameObject gameObject, global::UnityEngine.SkinnedMeshRenderer mouthRenderer, int fangBlendShapeIndex)
			{
				if (gameObject.TryGetComponent<BlendShapeSetter>(out var componentLocal2))
				{
					int cachedTargetCount = componentLocal2.CachedTargetCount;
					int numLocal4 = 0;
					while (true)
					{
						if ((cachedTargetCount & ~((int)((uint)cachedTargetCount >> 31 << 31) >> 31)) == numLocal4)
						{
							BlendShapeSetter.TargetRecord[] array = (BlendShapeSetter.TargetRecord[])componentLocal2.TargetRecords;
							if (array == null)
							{
								return null;
							}
							int count = ((global::System.Collections.Generic.ICollection<global::FUnit.BlendShapeSetter.TargetRecord>)array).Count;
							if (count < 1)
							{
								return null;
							}
							int num2 = 0;
							while (true)
							{
								if (IsFangBlendShapeName(((global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.TargetRecord>)array)[num2].targetName))
								{
									return componentLocal2;
								}
								if (num2 + 1 == count)
								{
									break;
								}
								num2++;
							}
							return null;
						}
						if (componentLocal2.GetCachedBlendShapeIndex(numLocal4) == fangBlendShapeIndex && componentLocal2.GetCachedRenderer(numLocal4) == mouthRenderer)
						{
							break;
						}
						if (componentLocal2 is null)
						{
							throw new global::System.NullReferenceException();
						}
						numLocal4++;
					}
					return componentLocal2;
				}
				return null;
			}
			static bool IsFangBlendShapeName(string name)
			{
				if (name.Equals("M_Mth_B_TDevil_Up", global::System.StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return name.EndsWith(".M_Mth_B_TDevil_Up", global::System.StringComparison.OrdinalIgnoreCase);
			}
		}

		private void OnDisable()
		{
			fangEnabler?.RestoreComponents();
		}

		private void OnDestroy()
		{
			OnDisable();
		}

		private void Start()
		{
			fangEnabler = AutoBuildFangEnabler(gameObject);
		}

		private void LateUpdate()
		{
			if (applyAutomatically)
			{
				Apply();
			}
		}
	}
}
