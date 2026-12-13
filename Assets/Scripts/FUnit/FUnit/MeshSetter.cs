using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class MeshSetter
	{
		private class CachedMeshSet
		{
			public MeshSet SourceSet { get; }

			public global::System.Collections.Generic.IList<global::FUnit.MeshApplier> MeshAppliers { get; }

			public CachedMeshSet(global::UnityEngine.GameObject rootObject, MeshSet set)
			{
				SourceSet = set;
				MeshAppliers = set.GetMeshAppliers(rootObject);
			}

			public void Apply()
			{
				foreach (MeshApplier item in MeshAppliers)
				{
					item.ApplyMesh();
				}
			}
		}

		private readonly global::System.Collections.Generic.List<global::FUnit.MeshSetter.CachedMeshSet> meshSets = new global::System.Collections.Generic.List<global::FUnit.MeshSetter.CachedMeshSet>();

		private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::FUnit.MeshApplier> originalMeshAppliers = new global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::FUnit.MeshApplier>();

		public void AddSet(global::UnityEngine.GameObject rootObject, MeshSet newSet)
		{
			bool flag = rootObject == null;
			if (newSet == null || flag)
			{
				return;
			}
			CachedMeshSet cachedMeshSet = new CachedMeshSet(rootObject, newSet);
			foreach (MeshApplier meshApplier2 in cachedMeshSet.MeshAppliers)
			{
				global::UnityEngine.GameObject owner = meshApplier2.Owner;
				if (!originalMeshAppliers.ContainsKey(owner))
				{
					MeshApplier meshApplier = MeshApplier.Create(owner);
					if (meshApplier != null)
					{
						originalMeshAppliers.Add(owner, meshApplier);
					}
				}
			}
			meshSets.Add(cachedMeshSet);
			ApplyMeshes();
		}

		public void RemoveSet(MeshSet setToRemove)
		{
			if (setToRemove == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.MeshSetter.CachedMeshSet> list = meshSets;
			int count = list.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			bool flag = false;
			while (true)
			{
				if (list[num].SourceSet != setToRemove)
				{
					if (num + -1 < 0)
					{
						if (flag)
						{
							break;
						}
						return;
					}
				}
				else
				{
					meshSets.RemoveAt(num);
					if (num < 1)
					{
						ApplyMeshes();
						return;
					}
					flag = true;
				}
				list = meshSets;
				num += -1;
			}
			ApplyMeshes();
		}

		public void ClearSets()
		{
			if (meshSets.Count != 0)
			{
				ApplyMeshes();
				global::System.Collections.Generic.List<global::FUnit.MeshSetter.CachedMeshSet> list = meshSets;
				int count = list.Count;
				list.Clear();
				originalMeshAppliers.Clear();
			}
		}

		public void ApplyMeshes()
		{
			foreach (MeshApplier value in originalMeshAppliers.Values)
			{
				value.ApplyMesh();
			}
			foreach (CachedMeshSet meshSet in meshSets)
			{
				meshSet.Apply();
			}
		}
	}
}
