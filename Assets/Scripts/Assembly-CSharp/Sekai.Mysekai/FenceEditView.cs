using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class FenceEditView
	{
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> PlannedFixtureList { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> PlacedPutFenceList { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		public async global::Cysharp.Threading.Tasks.UniTask UpdatePlannedFixtureList(FenceEditState editor, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureLayoutData> selectedTileList)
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
				fixtureController.SetDither(0.75f);
				PlannedFixtureList.Add(fixtureController);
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

		public void ClearPlannedFixtureList()
		{
			foreach (FixtureController item in new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>(PlannedFixtureList))
			{
				bool flag = PlannedFixtureList.Remove(item);
				item.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = PlannedFixtureList;
			int count = list.Count;
			list.Clear();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> PutFixture(FenceEditState editor, FixtureLayoutData layoutData)
		{
			FixtureController fixtureController = await editor.CreateFence();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
			fixtureController.SetGridPosition(layoutData.Center);
			fixtureController.ForceSetRotate(layoutData.Direction);
			fixtureController.SetVisible(visible: true);
			fixtureController.PlayScaleAnimation();
			fixtureController.ShowPutEffect();
			fixtureController.SetLocatedSiteType(editor.SiteType);
			editor.UpdateTileData(fixtureController);
			return fixtureController;
		}

		public void SetPlacedFenceList(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fenceList)
		{
			PlacedPutFenceList = fenceList;
		}

		public void HidePlacedFixture(MysekaiUniqueID id)
		{
			foreach (FixtureController item in PlacedPutFenceList)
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
