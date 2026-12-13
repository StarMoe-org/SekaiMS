using System.Collections.Generic;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiSketchModel
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _fixtureControllers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		private int _currentSelectFixtureID;

		internal MysekaiItemModel _itemModel;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> FixtureControllers => _fixtureControllers;

		public int CurrentSelectFixtureID => _currentSelectFixtureID;

		public int Quantity => _itemModel.Quantity;

		public void Setup()
		{
			_itemModel = new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint);
		}

		public void SetCurrentSelectFixtureID(int fixtureId)
		{
			_currentSelectFixtureID = fixtureId;
		}

		public void UpdateFixtureControllers(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureControllers)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureControllers2 = _fixtureControllers;
			int count = fixtureControllers2.Count;
			fixtureControllers2.Clear();
			if (!fixtureControllers.IsNullOrEmpty())
			{
				_fixtureControllers.AddRange(fixtureControllers);
			}
		}

		public void UpdateWhiteBlueprintCount()
		{
			_itemModel = new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint);
		}
	}
}
