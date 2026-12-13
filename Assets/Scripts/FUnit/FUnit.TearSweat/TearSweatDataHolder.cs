using UnityEngine;

namespace FUnit.TearSweat
{
	public class TearSweatDataHolder : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::FUnit.RendererMaterialSwitcher[] materialSwitchers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture[] customCoordTextures;

		public global::FUnit.RendererMaterialSwitcher[] MaterialSwitchers
		{
			get
			{
				return materialSwitchers;
			}
			set
			{
				materialSwitchers = value;
			}
		}

		public global::UnityEngine.Texture[] CustomCoordTextures
		{
			get
			{
				return customCoordTextures;
			}
			set
			{
				customCoordTextures = value;
			}
		}
	}
}
