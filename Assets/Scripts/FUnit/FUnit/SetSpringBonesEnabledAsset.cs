using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SetSpringBonesEnabledAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TooltipAttribute("対象のSpringBoneを有効にするか否か。")]
		public bool enableBones;

		[global::UnityEngine.TooltipAttribute("すべてのSpringBoneに適用するか否か。オンの場合はボーン名のリストが無視されます。")]
		public bool applyToAllBones;

		[global::UnityEngine.TooltipAttribute("適用するボーンの名前")]
		public string[] boneNames;

		[global::System.NonSerializedAttribute]
		private global::System.Collections.Generic.List<global::FUnit.SpringBone> cachedBones;

		public global::System.Collections.Generic.List<global::FUnit.SpringBone> CachedBones => cachedBones;

		public void ClearCachedBones()
		{
			global::System.Collections.Generic.List<global::FUnit.SpringBone> list = cachedBones;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				cachedBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			}
		}

		public void CacheBones(SpringManager manager)
		{
			ClearCachedBones();
			if (applyToAllBones)
			{
				cachedBones.AddRange(manager.GetComponentsInChildren<SpringBone>(includeInactive: true));
				return;
			}
			string[] array = boneNames;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num == 0)
			{
				return;
			}
			cachedBones.Capacity = num;
			SpringBone[] componentsInChildren = manager.GetComponentsInChildren<SpringBone>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				SpringBone springBone = componentsInChildren[(nint)num2];
				if (global::System.Array.IndexOf(boneNames, springBone.name) != -1)
				{
					cachedBones.Add(springBone);
				}
				if (num3 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SetSpringBonesEnabledBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SetSpringBonesEnabledBehaviour>.Create(graph);
			SetSpringBonesEnabledBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (cachedBones == null)
			{
				cachedBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			}
			behaviour.SourceAsset = this;
			return scriptPlayable;
		}
	}
}
