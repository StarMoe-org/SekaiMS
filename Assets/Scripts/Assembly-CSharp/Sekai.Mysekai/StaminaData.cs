namespace Sekai.Mysekai
{
	public struct StaminaData
	{
		public int normal;

		public int enhance;

		public int boost;

		public bool IsHasBoostStaminaOrEnhanceStamina
		{
			get
			{
				if (boost > 0)
				{
					return true;
				}
				return enhance > 0;
			}
		}

		public bool IsEmptyStamina
		{
			get
			{
				if (normal <= 0)
				{
					if (boost > 0)
					{
						return false;
					}
					return enhance < 1;
				}
				return false;
			}
		}

		public int SumStamina
		{
			get
			{
				int num = normal;
				return enhance + num + boost;
			}
		}

		public static StaminaData Zero => default;

		public StaminaData(int normal, int enhance, int boost)
		{
			this.normal = normal;
			this.enhance = enhance;
			this.boost = boost;
		}

		public static StaminaData operator +(StaminaData a, StaminaData b)
		{
			return new StaminaData
			{
				normal = b.normal + a.normal,
				enhance = b.enhance + a.enhance,
				boost = b.boost + a.boost
			};
		}

		public static StaminaData operator -(StaminaData a, StaminaData b)
		{
			return new StaminaData
			{
				normal = a.normal - b.normal,
				enhance = a.enhance - b.enhance,
				boost = a.boost - b.boost
			};
		}
	}
}
