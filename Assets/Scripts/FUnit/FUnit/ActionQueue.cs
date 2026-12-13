using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class ActionQueue : global::UnityEngine.MonoBehaviour
	{
		private global::System.Collections.Generic.Queue<global::FUnit.GameAction> actions = new global::System.Collections.Generic.Queue<global::FUnit.GameAction>();

		private GameAction activeAction;

		private global::System.Action<global::FUnit.GameAction> onCompleteNotification;

		private bool needsToStartNextAction;

		public int Count => actions.Count;

		public bool IsEmpty => actions.Count == 0;

		public bool HasActiveAction => activeAction != null;

		public global::System.Action<global::FUnit.GameAction> OnCompleteNotification
		{
			get
			{
				return onCompleteNotification;
			}
			set
			{
				onCompleteNotification = value;
			}
		}

		public void AddAction(GameAction inAction)
		{
			global::System.Collections.Generic.Queue<global::FUnit.GameAction> queue = actions;
			needsToStartNextAction = activeAction == null;
			queue.Enqueue(inAction);
			if (needsToStartNextAction)
			{
				Update();
			}
		}

		public void Clear()
		{
			activeAction?.Kill();
			actions.Clear();
			activeAction = null;
		}

		private void StartNextAction()
		{
			global::System.Collections.Generic.Queue<global::FUnit.GameAction> queue = actions;
			needsToStartNextAction = false;
			if (queue.Count >= 1)
			{
				activeAction = queue.Dequeue();
				activeAction.Activate();
			}
			else
			{
				activeAction = null;
			}
		}

		private void OnActiveActionComplete()
		{
			onCompleteNotification?.Invoke(activeAction);
			StartNextAction();
		}

		private void Awake()
		{
			actions = new global::System.Collections.Generic.Queue<global::FUnit.GameAction>();
		}

		private void Update()
		{
			if (needsToStartNextAction)
			{
				StartNextAction();
				GameAction gameAction = activeAction;
				if (gameAction != null && !gameAction.Update())
				{
					OnActiveActionComplete();
				}
			}
		}
	}
}
