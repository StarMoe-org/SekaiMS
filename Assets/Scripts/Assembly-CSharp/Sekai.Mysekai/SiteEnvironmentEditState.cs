using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteEnvironmentEditState : LayoutEditorStateBase, global::Sekai.FSM.IState
	{
		private MysekaiEventAction _eventAction;

		public SiteEnvironmentEditState(SiteLayoutEditor controller)
			: base(controller)
		{
		}

		public void OnEnter()
		{
			Owner.ChangeLayoutType(MysekaiLayoutType.none);
			ChangeEditLayoutEventData eventData = new ChangeEditLayoutEventData(MysekaiLayoutType.none);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, eventData);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}

		public override void Initialize()
		{
		}

		protected override void SetupEditAction()
		{
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
		}

		public override FixtureController GetTouchedFixture(global::UnityEngine.Ray ray)
		{
			return null;
		}

		public override void RemoveFixture()
		{
		}

		public override void RemoveFixtureAll()
		{
		}

		protected override void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
		}

		protected override void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
		}

		protected override void OnDragStart(global::UnityEngine.Ray ray)
		{
		}

		protected override void OnDrag(global::UnityEngine.Ray ray, GestureEventData data)
		{
		}

		protected override void OnDragEnd(global::UnityEngine.Ray ray)
		{
		}

		public override void OnPushLayoutCheckButton()
		{
		}

		public override void OnClickDecideButton()
		{
		}

		public override void OnClickCancelButton()
		{
		}
	}
}
