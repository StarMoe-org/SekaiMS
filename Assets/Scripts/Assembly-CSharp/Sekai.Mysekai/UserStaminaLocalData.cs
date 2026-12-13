namespace Sekai.Mysekai
{
	public class UserStaminaLocalData
	{
		private int _normalStamina;

		private int _enhanceStamina;

		private int _boostStamina;

		public void UpdateStamina(int normalStamina, int enhanceStamina, int boostStamina)
		{
			_normalStamina = normalStamina;
			_enhanceStamina = enhanceStamina;
			_boostStamina = boostStamina;
		}

		public void DecreaseStamina(int decreaseStamina)
		{
			int boostStamina = _boostStamina;
			int boostStamina2;
			if (boostStamina > decreaseStamina)
			{
				boostStamina2 = boostStamina - decreaseStamina;
			}
			else
			{
				int enhanceStamina = _enhanceStamina;
				if (enhanceStamina >= 1)
				{
					_enhanceStamina = boostStamina - decreaseStamina + enhanceStamina;
					boostStamina2 = 0;
				}
				else
				{
					_normalStamina = boostStamina - decreaseStamina + _normalStamina;
					boostStamina2 = 0;
				}
			}
			_boostStamina = boostStamina2;
		}

		public StaminaData GetStamina()
		{
			int boostStamina = _boostStamina;
			int normalStamina = _normalStamina;
			int enhanceStamina = _enhanceStamina;
			return new StaminaData
			{
				normal = normalStamina,
				enhance = enhanceStamina,
				boost = boostStamina
			};
		}
	}
}
