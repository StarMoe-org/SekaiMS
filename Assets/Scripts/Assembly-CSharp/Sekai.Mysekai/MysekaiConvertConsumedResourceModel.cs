using System;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertConsumedResourceModel
	{
		public readonly global::Sekai.UserResource UserResource;

		public readonly int PossessionQuantity;

		public readonly bool IsEnoughResource;

		public MysekaiConvertConsumedResourceModel(global::Sekai.UserResource userResource)
		{
			if (userResource != null)
			{
				UserResource = userResource;
				int num = (PossessionQuantity = global::Sekai.Utility.UserDataUtility.GetHaveQuantity(userResource));
				IsEnoughResource = userResource.quantity <= num;
				return;
			}
			throw new global::System.ArgumentNullException("userResource is null");
		}
	}
}
