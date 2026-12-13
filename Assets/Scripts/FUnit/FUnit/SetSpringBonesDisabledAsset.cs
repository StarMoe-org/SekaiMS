using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SetSpringBonesDisabledAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TooltipAttribute("すべてのSpringBoneをオフにします。手付けアニメーションがある場合は Hand Made Animation Bone Names に対象のボーンを追加してください")]
		public bool disableAllBones;

		[global::UnityEngine.TooltipAttribute("適用するボーン名（手付けアニメーション用）。ボーンのresetTargetがfalseになります。")]
		public string[] handMadeAnimationBoneNames;

		[global::UnityEngine.TooltipAttribute("手付以外の適用するボーン名。ボーンのresetTargetがtrueになります。")]
		public string[] otherBoneNames;

		[global::System.NonSerializedAttribute]
		private SpringManager springManager;

		[global::System.NonSerializedAttribute]
		private global::System.Collections.Generic.List<global::FUnit.SpringBone> handMadeAnimationBones;

		[global::System.NonSerializedAttribute]
		private global::System.Collections.Generic.List<global::FUnit.SpringBone> otherDisabledBones;

		[global::System.NonSerializedAttribute]
		private global::System.Collections.Generic.List<global::FUnit.SpringBone> enabledBones;

		public void ClearCachedBones()
		{
			springManager = null;
			global::System.Collections.Generic.List<global::FUnit.SpringBone> list = handMadeAnimationBones;
			if (list == null)
			{
				handMadeAnimationBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
				list = handMadeAnimationBones;
			}
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::FUnit.SpringBone> list2 = otherDisabledBones;
			if (list2 == null)
			{
				otherDisabledBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
				list2 = otherDisabledBones;
			}
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::FUnit.SpringBone> list3 = enabledBones;
			if (list3 == null)
			{
				enabledBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
				list3 = enabledBones;
			}
			int count3 = list3.Count;
			list3.Clear();
		}

		public void CacheBones(SpringManager manager)
		{
			ClearCachedBones();
			springManager = manager;
			if (springManager == null)
			{
				return;
			}
			SpringBone[] componentsInChildren = manager.GetComponentsInChildren<SpringBone>(includeInactive: true);
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>(handMadeAnimationBoneNames, global::System.StringComparer.OrdinalIgnoreCase);
			global::System.Collections.Generic.HashSet<string> hashSet2 = new global::System.Collections.Generic.HashSet<string>(otherBoneNames, global::System.StringComparer.OrdinalIgnoreCase);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				SpringBone springBone = componentsInChildren[(nint)num];
				string item = springBone.name;
				(hashSet.Contains(item) ? handMadeAnimationBones : ((disableAllBones || hashSet2.Contains(item)) ? otherDisabledBones : enabledBones)).Add(springBone);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			if (handMadeAnimationBones == null)
			{
				handMadeAnimationBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			}
			if (otherDisabledBones == null)
			{
				otherDisabledBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			}
			if (enabledBones == null)
			{
				enabledBones = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			}
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SetSpringBonesDisabledBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SetSpringBonesDisabledBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().SourceAsset = this;
			return scriptPlayable;
		}

		public void ApplyToCachedBones()
		{
			if (springManager == null)
			{
				return;
			}
			SpringBone[] springBones = springManager.springBones;
			if (springBones == null || springBones.Length == 0 || springBones[0] == null)
			{
				return;
			}
			foreach (SpringBone handMadeAnimationBone in handMadeAnimationBones)
			{
				handMadeAnimationBone.resetTarget = false;
				handMadeAnimationBone.enabled = false;
			}
			foreach (SpringBone otherDisabledBone in otherDisabledBones)
			{
				otherDisabledBone.resetTarget = true;
				otherDisabledBone.enabled = false;
			}
			foreach (SpringBone enabledBone in enabledBones)
			{
				enabledBone.resetTarget = true;
				enabledBone.enabled = true;
			}
		}
	}
}
