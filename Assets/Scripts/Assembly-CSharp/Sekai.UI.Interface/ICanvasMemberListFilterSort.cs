using Sekai.Mysekai;

namespace Sekai.UI.Interface
{
	public interface ICanvasMemberListFilterSort
	{
		global::Sekai.UI.CardListFilterSortSettingData SettingResult { get; }

		global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType CanvasFinishType { get; set; }
	}
}
