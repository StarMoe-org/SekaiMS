using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class FixtureAttachPoint
	{
		public global::UnityEngine.GameObject StartLoc;

		public global::UnityEngine.GameObject EndLoc;

		public bool IsUsing;

		public int CharacterId;

		public FixtureAttachPoint(global::UnityEngine.GameObject startLoc, global::UnityEngine.GameObject endLoc)
		{
			StartLoc = startLoc;
			EndLoc = endLoc;
		}
	}
}
