using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public interface IFUnitConstraint
	{
		bool Enabled { get; set; }

		bool IsValid();

		global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetTargets();

		global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindDependencies();

		global::UnityEngine.Transform GetConstrainedObject();

		void Initialize();

		void Apply();
	}
}
