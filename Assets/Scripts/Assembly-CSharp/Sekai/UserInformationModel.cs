namespace Sekai
{
	public sealed class UserInformationModel
	{
		public UserRegistration userRegistration { get; private set; }

		public UserGamedata userGamedata { get; private set; }

		public ChargedCurrency chargedCurrency { get; private set; }

		public Boost boost { get; private set; }

		public long UserId => userRegistration.userId;

		public string UserName => userGamedata.name;

		public void SetUserRegistration(UserRegistration userRegistration)
		{
			this.userRegistration = userRegistration;
		}

		public void SetUserGamedata(UserGamedata userGamedata)
		{
			this.userGamedata = userGamedata;
		}

		public void SetChargedCurrency(ChargedCurrency chargedCurrency)
		{
			this.chargedCurrency = chargedCurrency;
		}

		public void SetBoost(Boost boost)
		{
			this.boost = boost;
		}
	}
}
