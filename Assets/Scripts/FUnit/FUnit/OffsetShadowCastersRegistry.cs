using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public class OffsetShadowCastersRegistry
	{
		public struct SubMeshInfo
		{
			public global::UnityEngine.Renderer renderer;

			public int subMeshIndex;

			public SubMeshInfo(global::UnityEngine.Renderer renderer, int subMeshIndex)
			{
				this.renderer = renderer;
				this.subMeshIndex = subMeshIndex;
			}
		}

		public readonly struct CharacterRecord
		{
			public readonly global::UnityEngine.GameObject owner;

			public readonly global::UnityEngine.Transform headBone;

			public readonly float headRadius;

			public readonly SubMeshInfo[] casters;

			public readonly SubMeshInfo[] receivers;

			public CharacterRecord(global::UnityEngine.GameObject owner, global::UnityEngine.Transform headBone, float headRadius, global::System.Collections.Generic.IList<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo> casters, global::System.Collections.Generic.IList<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo> receivers)
			{
				this.owner = owner;
				this.headBone = headBone;
				this.headRadius = headRadius;
				this.casters = casters.CopyToArray();
				this.receivers = receivers.CopyToArray();
			}

			public float GetWorldScaledRadius()
			{
				global::UnityEngine.Vector3 lossyScale = headBone.lossyScale;
				return headRadius * ((!(((!(global::System.Math.Abs(lossyScale.x) > global::System.Math.Abs(lossyScale.y))) ? global::System.Math.Abs(lossyScale.y) : global::System.Math.Abs(lossyScale.x)) > global::System.Math.Abs(lossyScale.z))) ? global::System.Math.Abs(lossyScale.z) : ((!(global::System.Math.Abs(lossyScale.x) > global::System.Math.Abs(lossyScale.y))) ? global::System.Math.Abs(lossyScale.y) : global::System.Math.Abs(lossyScale.x)));
			}

			public bool HasActiveRenderers()
			{
				if (owner.activeInHierarchy)
				{
					SubMeshInfo[] array = receivers;
					if (array.Length < 1)
					{
						return false;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = array[(nint)num].renderer;
						if (renderer.enabled && renderer.gameObject.activeInHierarchy)
						{
							SubMeshInfo[] array2 = casters;
							if (array2.Length < 1)
							{
								return false;
							}
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								global::UnityEngine.Renderer renderer2 = array2[(nint)num3].renderer;
								if (renderer2.enabled && renderer2.gameObject.activeInHierarchy)
								{
									return true;
								}
								if (num4 + 1 >= array2.Length)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
							return false;
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return false;
				}
				return false;
			}

			public override string ToString()
			{
				if (owner != null)
				{
					return owner.name;
				}
				return "<null>";
			}

			public static int FindIndexByOwner(global::System.Collections.Generic.IList<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> records, UnityEngine.Object owner)
			{
				int count = records.Count;
				int num;
				if (count >= 1)
				{
					num = 0;
					while (!(records[num].owner == owner))
					{
						if (num + 1 != count)
						{
							num++;
							continue;
						}
						num = -1;
						break;
					}
				}
				else
				{
					num = -1;
				}
				return num;
			}
		}

		public const float DefaultHeadRadius = 0.2f;

		private readonly global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> characterRecords = new global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord>(16);

		public static OffsetShadowCastersRegistry Instance { get; } = new OffsetShadowCastersRegistry();

		private static readonly int castOffsetShadowProperty = global::UnityEngine.Shader.PropertyToID("_CastOffsetShadow");

		private static readonly int receiveOffsetShadowProperty = global::UnityEngine.Shader.PropertyToID("_ReceiveOffsetShadow");

		public global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> CharacterRecords => characterRecords;

		public void RegisterAllCastersInScene()
		{
			global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> list = characterRecords;
			int count = list.Count;
			list.Clear();
			CharaAnimator[] array = UnityEngine.Object.FindObjectsOfType<CharaAnimator>();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RegisterCharacter(array[(nint)num].gameObject);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UnregisterAllCharacters()
		{
			global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> list = characterRecords;
			int count = list.Count;
			list.Clear();
		}

		public void RegisterCharacter(global::UnityEngine.GameObject rootObject, float headRadius = 0.2f)
		{
			RegisterCharacter(rootObject, rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true), headRadius);
		}

		public void RegisterCharacter(global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<global::UnityEngine.Renderer> newRenderers, float headRadius = 0.2f)
		{
			bool flag = rootObject == null;
			if (newRenderers == null || flag || newRenderers.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo> list;
			global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo> list2;
			using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.Renderer> enumerator = newRenderers.GetEnumerator())
			{
				list = null;
				list2 = null;
				list = null;
				list2 = null;
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Renderer current = enumerator.Current;
					global::UnityEngine.Material[] materials = current.materials;
					if (materials.Length < 1)
					{
						continue;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Material material = materials[(nint)num];
						if (IsCasterMaterial(material))
						{
							if (list == null)
							{
								list = null;
								list = null;
								list = new global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo>();
							}
							list.Add(new SubMeshInfo
							{
								renderer = current,
								subMeshIndex = num2
							});
						}
						if (IsReceiverMaterial(material))
						{
							if (list2 == null)
							{
								list2 = null;
								list2 = null;
								list2 = new global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.SubMeshInfo>();
							}
							list2.Add(new SubMeshInfo
							{
								renderer = current,
								subMeshIndex = num2
							});
						}
						if (num + 1L >= materials.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			if (list != null)
			{
				if (list.Count == 0)
				{
					global::UnityEngine.Debug.LogWarning($"<b>{rootObject}</b> : 落ち影を落とすレンダラーがありません", rootObject);
				}
				else if (list2 != null)
				{
					if (list2.Count == 0)
					{
						global::UnityEngine.Debug.LogWarning($"<b>{rootObject}</b> : 落ち影を受けるレンダラーがありません", rootObject);
						return;
					}
					UnregisterCharacter(rootObject);
					global::System.Collections.Generic.List<global::FUnit.OffsetShadowCastersRegistry.CharacterRecord> list3 = characterRecords;
					global::UnityEngine.Transform headBone = FindHeadBone(rootObject);
					CharacterRecord characterRecord = default;
					list3.Add(new CharacterRecord(rootObject, headBone, headRadius, list, list2));
				}
				else
				{
					global::UnityEngine.Debug.LogWarning($"<b>{rootObject}</b> : 落ち影を受けるレンダラーがありません", rootObject);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"<b>{rootObject}</b> : 落ち影を落とすレンダラーがありません", rootObject);
			}
			static bool IsCasterMaterial(global::UnityEngine.Material material2)
			{
				return IsPropertySet(material2, castOffsetShadowProperty);
			}
			static bool IsPropertySet(global::UnityEngine.Material material2, int property)
			{
				if (material2.HasProperty(property))
				{
					return material2.GetInt(property) != 0;
				}
				return false;
			}
			static bool IsReceiverMaterial(global::UnityEngine.Material material2)
			{
				return IsPropertySet(material2, receiveOffsetShadowProperty);
			}
		}

		public void UnregisterCharacter(global::UnityEngine.GameObject rootObject)
		{
			int num = CharacterRecord.FindIndexByOwner(characterRecords, rootObject);
			if (num != -1)
			{
				characterRecords.RemoveAt(num);
			}
		}

		private static global::UnityEngine.Transform FindHeadBone(global::UnityEngine.GameObject root)
		{
			global::UnityEngine.Transform transform = root.transform.Find("Reference/Hips/Spine/Spine1/Spine2/Spine3/Neck/Head");
			if (!(transform != null))
			{
				global::UnityEngine.Transform[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						transform = componentsInChildren[(nint)num];
						if ("Head".Equals(transform.name, global::System.StringComparison.OrdinalIgnoreCase) && transform.TryGetComponent<global::UnityEngine.Renderer>(out var _))
						{
							return transform;
						}
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					global::UnityEngine.Debug.LogWarning(string.Format("<b>{0}</b> : Head bone not found: <b>{1}</b>", root, "Head"), root);
					transform = root.transform;
				}
				else
				{
					global::UnityEngine.Debug.LogWarning(string.Format("<b>{0}</b> : Head bone not found: <b>{1}</b>", root, "Head"), root);
					transform = root.transform;
				}
			}
			return transform;
		}

		private OffsetShadowCastersRegistry()
		{
			if (!OffsetShadowCastersLocator.HasInstance)
			{
				global::UnityEngine.Debug.Log("Registering new <b>OffsetShadowCastersRegistry</b>");
				OffsetShadowCastersLocator.RegisterInstance(this);
			}
		}
	}
}
