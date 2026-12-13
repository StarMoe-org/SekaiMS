using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public class BlendShapeSetter : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct TargetRecord
		{
			public string targetName;

			[global::UnityEngine.RangeAttribute(0f, 100f)]
			public float targetWeight;

			public TargetRecord(string targetName, float targetWeight)
			{
				this.targetName = targetName;
				this.targetWeight = targetWeight;
			}
		}

		private struct CachedTarget
		{
			public global::UnityEngine.SkinnedMeshRenderer renderer;

			public int targetIndex;

			public float weight;

			public CachedTarget(global::UnityEngine.SkinnedMeshRenderer renderer, int targetIndex, float weight)
			{
				this.renderer = renderer;
				this.targetIndex = targetIndex;
				this.weight = weight;
			}
		}

		private struct BlendShapeLookup
		{
			public global::UnityEngine.SkinnedMeshRenderer renderer;

			public string[] blendShapeNames;

			public BlendShapeLookup(global::UnityEngine.SkinnedMeshRenderer renderer, string[] blendShapeNames)
			{
				this.renderer = renderer;
				this.blendShapeNames = blendShapeNames;
			}

			public static global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.BlendShapeLookup> BuildFromRootObject(global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
				global::System.Collections.Generic.List<global::FUnit.BlendShapeSetter.BlendShapeLookup> list = new global::System.Collections.Generic.List<global::FUnit.BlendShapeSetter.BlendShapeLookup>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[(nint)num];
						string[] array = GetBlendShapeNames(skinnedMeshRenderer);
						if (array.Length >= 1)
						{
							list.Add(new BlendShapeLookup
							{
								renderer = skinnedMeshRenderer,
								blendShapeNames = array
							});
						}
						if (num + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num++;
					}
					return list;
				}
				return list;
				static string[] GetBlendShapeNames(global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2)
				{
					global::UnityEngine.Mesh sharedMesh = skinnedMeshRenderer2.sharedMesh;
					string[] array2;
					if (!(sharedMesh == null))
					{
						if (sharedMesh.blendShapeCount == 0)
						{
							array2 = global::System.Array.Empty<string>();
						}
						else
						{
							int blendShapeCount = sharedMesh.blendShapeCount;
							array2 = new string[blendShapeCount];
							if (blendShapeCount >= 1)
							{
								int num2 = 0;
								long num3 = 0L;
								while (true)
								{
									array2[(nint)num3] = TrimBlendShapeName(sharedMesh.GetBlendShapeName(num2));
									if ((uint)blendShapeCount == num3 + 1L)
									{
										break;
									}
									num2++;
									num3++;
								}
							}
						}
					}
					else
					{
						array2 = global::System.Array.Empty<string>();
					}
					return array2;
				}
				static string TrimBlendShapeName(string originalName)
				{
					int num2 = originalName.LastIndexOf('.');
					if (num2 != -1)
					{
						return originalName.Substring(num2 + 1, originalName.Length - (num2 + 1));
					}
					return originalName;
				}
			}

			public static global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.CachedTarget> CacheTargets(global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.BlendShapeLookup> lookups, global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.TargetRecord> targetRecords)
			{
				global::System.Collections.Generic.List<global::FUnit.BlendShapeSetter.CachedTarget> list = new global::System.Collections.Generic.List<global::FUnit.BlendShapeSetter.CachedTarget>();
				int count = targetRecords.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						TargetRecord record = targetRecords[num];
						int count2 = lookups.Count;
						if (count2 >= 1)
						{
							int num2 = 0;
							while (true)
							{
								BlendShapeLookup blendShapeLookup = lookups[num2];
								int num3 = global::System.Array.FindIndex(match: (string name) => name.Equals(record.targetName, global::System.StringComparison.OrdinalIgnoreCase), array: blendShapeLookup.blendShapeNames);
								if (num3 == -1)
								{
									if (num2 + 1 == count2)
									{
										break;
									}
									num2++;
									continue;
								}
								BlendShapeLookup blendShapeLookup2 = lookups[num2];
								float targetWeight = record.targetWeight;
								list.Add(new CachedTarget
								{
									renderer = blendShapeLookup2.renderer,
									targetIndex = num3,
									weight = targetWeight
								});
								break;
							}
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					return list;
				}
				return list;
			}
		}

		[global::UnityEngine.SerializeField]
		private TargetRecord[] targetRecords;

		private CachedTarget[] cachedTargets;

		public global::System.Collections.Generic.IList<global::FUnit.BlendShapeSetter.TargetRecord> TargetRecords => targetRecords;

		public int CachedTargetCount => cachedTargets?.Length ?? 0;

		public global::UnityEngine.SkinnedMeshRenderer GetCachedRenderer(int index)
		{
			return cachedTargets[index].renderer;
		}

		public int GetCachedBlendShapeIndex(int index)
		{
			return cachedTargets[index].targetIndex;
		}

		public float GetCachedBlendShapeWeight(int index)
		{
			return cachedTargets[index].weight;
		}

		public void SetTargetRecords(TargetRecord[] newRecords, global::UnityEngine.GameObject rootObject = null)
		{
			targetRecords = newRecords;
			AcquireTargets(rootObject);
		}

		public void AcquireTargets(global::UnityEngine.GameObject rootObject = null)
		{
			TargetRecord[] array = targetRecords;
			if (array != null)
			{
				if (array.Length == 0)
				{
					cachedTargets = global::System.Array.Empty<CachedTarget>();
				}
				else
				{
					cachedTargets = BlendShapeLookup.CacheTargets(BlendShapeLookup.BuildFromRootObject((rootObject == null) ? gameObject : rootObject), targetRecords).CopyToArray();
				}
			}
			else
			{
				cachedTargets = global::System.Array.Empty<CachedTarget>();
			}
		}

		private void Start()
		{
			CachedTarget[] array = cachedTargets;
			if (array != null)
			{
				if (array.Length == 0)
				{
					AcquireTargets();
				}
			}
			else
			{
				AcquireTargets();
			}
		}

		private void LateUpdate()
		{
			CachedTarget[] array = cachedTargets;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.SkinnedMeshRenderer renderer = array[(nint)num].renderer;
				if (renderer is null)
				{
					throw new global::System.NullReferenceException();
				}
				renderer.SetBlendShapeWeight(array[(nint)num].targetIndex, array[(nint)num].weight);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
