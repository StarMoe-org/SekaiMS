using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit.Kisekae
{
	public class TransformApplierBehaviour : global::UnityEngine.MonoBehaviour
	{
		public bool applyAutomatically = true;

		private global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier> appliers;

		public void Initialize(global::UnityEngine.Transform root, global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecord> transformRecords)
		{
			appliers = TransformApplier.BuildFromRecords(root, transformRecords).ConvertToList();
		}

		[global::UnityEngine.ContextMenu("Apply now")]
		public void Apply()
		{
			global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformApplier> list = appliers;
			if (list == null)
			{
				return;
			}
			foreach (TransformApplier item in list)
			{
				item.Apply();
			}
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
