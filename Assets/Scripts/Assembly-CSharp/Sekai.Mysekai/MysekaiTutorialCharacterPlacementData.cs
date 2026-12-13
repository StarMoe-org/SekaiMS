using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTutorialCharacterPlacementData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTutorialCharacterPlacement> datas;

		public MysekaiTutorialCharacterPlacement Get(int unitCharacterId)
		{
			MysekaiTutorialCharacterPlacement mysekaiTutorialCharacterPlacement = datas.FirstOrDefault((MysekaiTutorialCharacterPlacement x) => x.unitCharacterId == unitCharacterId);
			if (mysekaiTutorialCharacterPlacement == null)
			{
				mysekaiTutorialCharacterPlacement = new MysekaiTutorialCharacterPlacement();
				mysekaiTutorialCharacterPlacement.unitCharacterId = unitCharacterId;
				mysekaiTutorialCharacterPlacement.position = global::UnityEngine.Vector3.zero;
				mysekaiTutorialCharacterPlacement.rotation = global::UnityEngine.Quaternion.identity;
			}
			return mysekaiTutorialCharacterPlacement;
		}
	}
}
