using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class RoadEditView
	{
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> PlannedFixtureList { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> PlacedPutRoadList { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		public async global::Cysharp.Threading.Tasks.UniTask UpdatePlannedFixtureList(RoadEditState editor, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureLayoutData> selectedTileList, global::System.Threading.CancellationTokenSource tokenSource)
		{
			int num = PlannedFixtureList.Count((FixtureController fixture) => fixture.ViewObject.activeSelf);
			int prevCount = num;
			int count = selectedTileList.Count;
			int count2 = PlannedFixtureList.Count;
			int createCount = count - count2;
			int i = 0;
			int num2 = 0;
			int num3 = count - count2;
			while (num2 < num3)
			{
				FixtureController fixtureController = await editor.CreateDummy();
				fixtureController.SetDither(1f);
				PlannedFixtureList.Add(fixtureController);
				tokenSource.Token.ThrowIfCancellationRequested();
				num3 = createCount;
				int num4 = i;
				i = num4 + 1;
				num2 = num4 + 1;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = PlannedFixtureList;
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				int count3 = selectedTileList.Count;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> source = PlannedFixtureList;
				if (count3 > num5)
				{
					FixtureController fixtureController2 = source.ElementAt(num5);
					FixtureLayoutData fixtureLayoutData = selectedTileList.ElementAt(num5);
					fixtureController2.ViewObject.SetActive(value: true);
					fixtureController2.SetGridPosition(fixtureLayoutData.Center);
					fixtureController2.ForceSetRotate(fixtureLayoutData.Direction);
				}
				else
				{
					source.ElementAt(num5).ViewObject.SetActive(value: false);
				}
				list = PlannedFixtureList;
			}
			int num6 = list.Count((FixtureController fixture) => fixture.ViewObject.activeSelf);
			int num7 = prevCount;
			if (num6 > num7)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_put_fence");
			}
			else if (num6 < num7)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_take_fence");
			}
		}

		public void RemovePlannedData()
		{
			foreach (FixtureController item in new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>(PlannedFixtureList))
			{
				bool flag = PlannedFixtureList.Remove(item);
				item.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = PlannedFixtureList;
			int count = list.Count;
			list.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRendering();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> PutFixture(RoadEditState editor, FixtureLayoutData layoutData)
		{
			FixtureController fixtureController = await editor.CreateRoad();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
			fixtureController.SetGridPosition(layoutData.Center);
			fixtureController.ForceSetRotate(layoutData.Direction);
			fixtureController.SetVisible(visible: true);
			fixtureController.PlayScaleAnimation();
			fixtureController.SetLocatedSiteType(editor.SiteType);
			editor.UpdateTileData(fixtureController);
			return fixtureController;
		}

		public void SetPlacedRoadList(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> roadList)
		{
			PlacedPutRoadList = roadList;
		}

		public void HidePlacedFixture(MysekaiUniqueID id)
		{
			foreach (FixtureController item in PlacedPutRoadList)
			{
				if (item.UId != id)
				{
					continue;
				}
				item.ViewObject.SetActive(value: false);
				break;
			}
		}
	}
}
