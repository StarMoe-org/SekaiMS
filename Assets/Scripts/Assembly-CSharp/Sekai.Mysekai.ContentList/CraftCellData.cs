using Sekai.ApiData;

namespace Sekai.Mysekai.ContentList
{
	public sealed class CraftCellData
	{
		public global::Sekai.ApiData.MasterMysekaiBlueprint Blueprint { get; }

		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm Term { get; }

		public CraftCellData(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
		{
			Blueprint = blueprint;
			Term = term;
		}
	}
}
