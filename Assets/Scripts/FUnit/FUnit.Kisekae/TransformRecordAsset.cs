using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.Kisekae
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/Kisekae/TransformRecordAsset")]
	public class TransformRecordAsset : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("対象（キャラなど）の名前")]
		public string targetName;

		[global::UnityEngine.TooltipAttribute("各トランスフォーム（ボーンなど）の情報")]
		public global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord> transformRecords;

		public void ApplyToChildren(global::UnityEngine.GameObject root)
		{
			if (root == null)
			{
				return;
			}
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = root.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
			foreach (TransformRecord transformRecord in transformRecords)
			{
				if (dictionary.TryGetValue(transformRecord.name, out var value))
				{
					transformRecord.Apply(value);
				}
				else
				{
					global::UnityEngine.Debug.LogWarning($"<b>{root}</b> : 子供が見つかりません: <b>{transformRecord.name}</b>", root);
				}
			}
		}

		public override string ToString()
		{
			return name + " : " + targetName;
		}
	}
}
