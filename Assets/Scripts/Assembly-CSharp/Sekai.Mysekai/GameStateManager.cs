using System;
using System.Collections.Generic;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class GameStateManager : MysekaiSingletonMonoBehaviour<GameStateManager>
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiContextBase> _contextBaseList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiContextBase>();

		private GameStateMachine _stateMachine = new GameStateMachine();

		public GameStateType CurrentType => _stateMachine?.CurrentKey ?? GameStateType.None;

		public override void OnInitialize()
		{
			base.OnInitialize();
			if (_stateMachine == null)
			{
				_stateMachine = new GameStateMachine();
			}
		}

		private void Update()
		{
			_stateMachine?.Update();
		}

		public void ChangeState(GameStateType type)
		{
			GameStateMachine stateMachine = _stateMachine;
			if (stateMachine != null)
			{
				if (stateMachine.CurrentKey != type)
				{
					stateMachine.ChangeTo(type);
				}
			}
			else if (type != GameStateType.None)
			{
				throw new global::System.NullReferenceException();
			}
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		protected override void OnDestroy()
		{
			GameStateMachine stateMachine = _stateMachine;
			if (stateMachine != null)
			{
				global::Sekai.FSM.IState currentState = stateMachine.CurrentState;
				if (currentState == null)
				{
					base.OnDestroy();
					_contextBaseList = null;
					return;
				}
				currentState.OnExit();
			}
			base.OnDestroy();
			_contextBaseList = null;
		}

		public void AddContext(MysekaiContextType contextType, MysekaiContextParamBase param = null)
		{
			if (!_contextBaseList.Any((MysekaiContextBase context) => context.MysekaiContextType == contextType))
			{
				MysekaiContextBase mysekaiContextBase = CreateContext(contextType, param);
				if (mysekaiContextBase != null)
				{
					_contextBaseList.Add(mysekaiContextBase);
					mysekaiContextBase.OnEnter();
				}
			}
		}

		public void RemoveContext(MysekaiContextType contextType)
		{
			MysekaiContextBase mysekaiContextBase = _contextBaseList.FirstOrDefault((MysekaiContextBase context) => context.MysekaiContextType == contextType);
			if (mysekaiContextBase != null)
			{
				bool flag = _contextBaseList.Remove(mysekaiContextBase);
				mysekaiContextBase.OnExit();
			}
		}

		private MysekaiContextBase CreateContext(MysekaiContextType contextType, MysekaiContextParamBase param = null)
		{
			switch (contextType)
			{
			case MysekaiContextType.Birthday:
				if (param != null)
				{
					bool flag = param is MysekaiBirthdayPartyContext.MysekaiBirthdayPartyParam;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					MysekaiBirthdayPartyContext.MysekaiBirthdayPartyParam mysekaiBirthdayPartyParam = param as MysekaiBirthdayPartyContext.MysekaiBirthdayPartyParam;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return new MysekaiBirthdayPartyContext(param as MysekaiBirthdayPartyContext.MysekaiBirthdayPartyParam);
			default:
				return null;
			}
		}

		public bool HasContext(MysekaiContextType contextType)
		{
			return _contextBaseList.Any((MysekaiContextBase context) => context.MysekaiContextType == contextType);
		}

		public T GetContext<T>() where T : MysekaiContextBase
		{
			MysekaiContextBase mysekaiContextBase = _contextBaseList.FirstOrDefault((MysekaiContextBase context) => context is T);
			T val;
			if (mysekaiContextBase == null)
			{
				val = null;
			}
			else
			{
				val = mysekaiContextBase as T;
				if (val == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			return val;
		}
	}
}
