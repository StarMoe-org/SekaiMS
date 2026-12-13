using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit.Kisekae
{
	[global::System.SerializableAttribute]
	public class TransformRecordSet
	{
		[global::UnityEngine.TooltipAttribute("セット名")]
		public string name;

		[global::UnityEngine.TooltipAttribute("各トランスフォーム（ボーンなど）の情報")]
		public global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord> transformRecords;

		public TransformRecordSet(string name, global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord> transformRecords)
		{
			this.name = ((name != null) ? name : "");
			this.transformRecords = ((transformRecords == null) ? new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord>() : transformRecords);
		}

		public TransformRecordSet(string name, global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecord> sourceRecords)
		{
			this.name = ((name != null) ? name : "");
			transformRecords = sourceRecords.ConvertToList();
		}

		public void ApplyToChildren(global::UnityEngine.GameObject root)
		{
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
			return name;
		}
	}
}
