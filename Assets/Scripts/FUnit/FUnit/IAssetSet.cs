namespace FUnit
{
	public interface IAssetSet<out T>
	{
		string GetName();

		int GetAssetCount();

		string GetAssetName(int index);

		T GetAsset(int index);
	}
}
