using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EffectModel
	{
		public EffectType EffectType { get; set; }

		public global::UnityEngine.Vector3 Position { get; set; }

		public global::UnityEngine.Vector3 Rotate { get; set; }

		public global::UnityEngine.Transform Transform { get; set; }

		public global::UnityEngine.Vector3 Offset { get; set; }

		public int Val { get; set; }

		public global::System.Action<global::Sekai.Mysekai.ManagedEffect> OnFinish { get; set; }

		public global::System.Action<global::Sekai.Mysekai.ManagedEffect> OnStop { get; set; }

		public bool RotateFreezeX { get; set; }

		public bool RotateFreezeY { get; set; }

		public bool RotateFreezeZ { get; set; }

		public bool InheritRotate { get; set; }

		public void Reset()
		{
			OnFinish = null;
			OnStop = null;
		}
	}
}
