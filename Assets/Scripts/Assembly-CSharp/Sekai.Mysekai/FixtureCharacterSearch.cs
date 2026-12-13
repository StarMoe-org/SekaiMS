using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureCharacterSearch : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.CharacterFilterContent _characterFilterContent;

		public void Setup(MysekaiFixtureFilteredData filteredData)
		{
			_characterFilterContent.Setup(global::Sekai.CharacterUtility.UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(filteredData.UnCheckedCharacterIds), null, filteredData.VirtualSingerOutSide);
			_characterFilterContent.SetCheckValueByToggleEnabled();
		}

		public int[] GetUnCheckedIds()
		{
			return _characterFilterContent.GetUnCheckedIds();
		}
	}
}
