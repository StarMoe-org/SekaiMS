using System;
using UnityEngine.Rendering;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class PassDepthSettings
	{
		public bool isActiveZWrite = true;

		public bool isActiveZTest = true;

		public global::UnityEngine.Rendering.CompareFunction zTest = global::UnityEngine.Rendering.CompareFunction.LessEqual;

		public bool zWrite = true;
	}
}
