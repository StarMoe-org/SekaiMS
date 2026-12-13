using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class LayoutEditData
	{
		public bool IsPrePlacement { get; private set; }

		public bool CanReset { get; private set; } = true;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutEditData> _stackedFixtures = new global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutEditData>();

		public GridPosition StartPosition { get; private set; }

		public Direction StartDirection { get; private set; }

		public FixtureController Fixture { get; private set; }

		public LayoutEditData(GridPosition startPosition, Direction dir, FixtureController fixture)
		{
			Fixture = fixture;
			StartPosition = startPosition;
			StartDirection = dir;
		}

		public void UpdateStartPosition()
		{
			StartPosition = Fixture.GetGridPosition();
		}

		public void SetStackedFixtures(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutEditData> stackedFixtures = _stackedFixtures;
			int count = stackedFixtures.Count;
			stackedFixtures.Clear();
			foreach (FixtureController fixture in fixtures)
			{
				LayoutEditData item = new LayoutEditData(fixture.GetGridPosition(), fixture.FixtureDirection, fixture);
				_stackedFixtures.Add(item);
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutEditData> GetStackedFixtures()
		{
			return _stackedFixtures;
		}

		public void SetPrePlacement(bool isPrePlacement)
		{
			IsPrePlacement = isPrePlacement;
		}

		public void SetCanReset(bool canReset)
		{
			CanReset = canReset;
		}
	}
}
