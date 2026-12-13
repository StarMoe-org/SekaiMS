using UnityEngine;

namespace Sekai.Mysekai
{
	public class CharacterBand : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CharacterBandIcon _characterSDIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject background;

		public void Setup(int[] characterUnitIds)
		{
			int num = characterUnitIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					int gameCharacterUnitId = characterUnitIds[(nint)num2];
					global::UnityEngine.Object.Instantiate(_characterSDIcon, transform).Setup(gameCharacterUnitId);
					if (num2 + 1L >= characterUnitIds.Length)
					{
						break;
					}
					num2++;
				}
				background.SetActive(num != 1);
			}
			else
			{
				background.SetActive(num != 1);
			}
		}
	}
}
