namespace Sekai.Mysekai
{
	public sealed class SecretShopHasBlueprintConfirmViewModel
	{
		public readonly int BlueprintId;

		public readonly string BlueprintName;

		public SecretShopHasBlueprintConfirmViewModel(int blueprintId)
		{
			BlueprintId = blueprintId;
			BlueprintName = MysekaiResourceUtility.GetMysekaiBlueprintName(blueprintId);
		}
	}
}
