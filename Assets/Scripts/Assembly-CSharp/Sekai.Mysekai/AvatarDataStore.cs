using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CP;
using JetBrains.Annotations;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public class AvatarDataStore : MysekaiSingletonMonoBehaviour<AvatarDataStore>
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter> _playerList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _npcList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerAvatarPresenter> PlayerList => _playerList;

		public PlayerAvatarPresenter Player { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> NPCList => _npcList;

		public void Initialize()
		{
			_playerList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>();
			_npcList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
		}

		public void SetPlayer(PlayerAvatarPresenter player)
		{
			if (Player == null)
			{
				Player = player;
			}
			_playerList.Add(player);
		}

		public void AddPlayer(PlayerAvatarPresenter player)
		{
			_playerList.Add(player);
		}

		public void SetNpc(NPCAvatarPresenter npc)
		{
			_npcList.Add(npc);
		}

		public PlayerAvatarPresenter FindPlayer(string userId)
		{
			return _playerList.FirstOrDefault((PlayerAvatarPresenter p) => p.UserId == userId);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public NPCAvatarPresenter FindNPC(int characterUnitId)
		{
			foreach (NPCAvatarPresenter npc in _npcList)
			{
				if (npc.CharacterUnitId != characterUnitId)
				{
					continue;
				}
				return npc;
			}
			return null;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CFindNPCs_003Ed__16))]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> FindNPCs(global::System.Collections.Generic.ICollection<int> characterUnitIds)
		{
			_003CFindNPCs_003Ed__16 obj = new _003CFindNPCs_003Ed__16(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__characterUnitIds = characterUnitIds;
			return obj;
		}

		public bool IsExistNPC(int characterUnitId)
		{
			return _npcList.Exists((NPCAvatarPresenter npc) => npc.CharacterUnitId == characterUnitId);
		}

		public bool ExistsPlayer()
		{
			return Player != null;
		}

		public bool ExistsPlayer(string userId)
		{
			return _playerList.Exists((PlayerAvatarPresenter p) => p.UserId == userId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public NPCAvatarPresenter FindNPC(MysekaiUniqueID uid)
		{
			foreach (NPCAvatarPresenter npc in _npcList)
			{
				if (npc == null || npc.IsDisposed() || !(npc.UniqueID == uid))
				{
					continue;
				}
				return npc;
			}
			return null;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> GetNPCsBySiteType(global::Sekai.MysekaiSiteType siteType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			foreach (NPCAvatarPresenter npc in _npcList)
			{
				if (npc.CurrentSiteType == siteType)
				{
					list.Add(npc);
				}
			}
			return list;
		}

		private void Update()
		{
			if (!(global::Sekai.Mysekai.Site.SiteManager.Instance == null))
			{
				Player?.OnUpdate();
				UpdateNPC();
			}
		}

		private void UpdateNPC()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player == null || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room == null)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId)
			{
				UpdateMultiPlayNPC();
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.first_floor)
				{
					enumerator = _npcList.GetEnumerator();
				}
				else if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.second_floor)
				{
					enumerator = _npcList.GetEnumerator();
				}
				else
				{
					if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != global::Sekai.MysekaiSiteType.third_floor)
					{
						return;
					}
					enumerator = _npcList.GetEnumerator();
				}
			}
			else
			{
				enumerator = _npcList.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current?.OnUpdate();
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void UpdateMultiPlayNPC()
		{
			foreach (NPCAvatarPresenter npc in _npcList)
			{
				npc?.OnMultiPlayUpdate();
			}
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public void ClearAvatars()
		{
			Player?.Dispose();
			Player = null;
			foreach (PlayerAvatarPresenter player in _playerList)
			{
				player?.Dispose();
			}
			foreach (NPCAvatarPresenter npc in _npcList)
			{
				npc.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter> playerList = _playerList;
			int count = playerList.Count;
			playerList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList = _npcList;
			int count2 = npcList.Count;
			npcList.Clear();
		}

		public void DisposeAvatar(string userId)
		{
			if (Player.UserId == userId)
			{
				Player.Dispose();
				Player = null;
			}
			foreach (PlayerAvatarPresenter player in _playerList)
			{
				if (!(player.UserId == userId))
				{
					continue;
				}
				bool flag = _playerList.Remove(player);
				player.Dispose();
				break;
			}
		}

		public void DisposeAvatarAll()
		{
			PlayerAvatarPresenter playerAvatarPresenter = Player;
			if (playerAvatarPresenter != null)
			{
				playerAvatarPresenter.Dispose();
				Player = null;
			}
			foreach (PlayerAvatarPresenter player in _playerList)
			{
				player?.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter> playerList = _playerList;
			int count = playerList.Count;
			playerList.Clear();
		}

		public void DisposeNPCAll()
		{
			NPCAvatarPresenter[] array = _npcList.ToArray();
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList = _npcList;
					if (npcList == null)
					{
						throw new global::System.NullReferenceException();
					}
					NPCAvatarPresenter nPCAvatarPresenter = array[(nint)num3];
					bool flag = npcList.Remove(nPCAvatarPresenter);
					nPCAvatarPresenter.Dispose();
					num = array.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList2 = _npcList;
				int count = npcList2.Count;
				npcList2.Clear();
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcList2 = _npcList;
				int count = npcList2.Count;
				npcList2.Clear();
			}
		}

		public void DisposeNPC(NPCAvatarPresenter npc)
		{
			if (npc != null)
			{
				bool flag = _npcList.Remove(npc);
				npc.Dispose();
			}
		}

		protected override void OnDestroy()
		{
			ClearAvatars();
			base.OnDestroy();
		}

		public bool IsExistNPCAll(int[] characterUnitIds)
		{
			int num = characterUnitIds.Length;
			if (num < 1)
			{
				return num <= 0;
			}
			bool flag = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				if ((uint)num2 >= (uint)characterUnitIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int characterUnitId = characterUnitIds[(nint)num2];
				if (!_npcList.Any((NPCAvatarPresenter npc) => npc.CharacterUnitId == characterUnitId))
				{
					return !flag;
				}
				num3 = characterUnitIds.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				flag = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L >= num3;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CFindNPCs_003Ed__16 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal NPCAvatarPresenter _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public AvatarDataStore _003C_003E4__this;

			internal global::System.Collections.Generic.ICollection<int> characterUnitIds;

			public global::System.Collections.Generic.ICollection<int> _003C_003E3__characterUnitIds;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator _003C_003E7__wrap1;

			NPCAvatarPresenter global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CFindNPCs_003Ed__16(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						AvatarDataStore avatarDataStore = _003C_003E4__this;
						_003C_003E1__state = -1;
						_003C_003E7__wrap1 = avatarDataStore._npcList.GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					while (_003C_003E7__wrap1.MoveNext())
					{
						NPCAvatarPresenter current = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator)_003C_003E7__wrap1).Current;
						if (!characterUnitIds.Contains(current.CharacterUnitId))
						{
							continue;
						}
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter>.GetEnumerator()
			{
				_003CFindNPCs_003Ed__16 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CFindNPCs_003Ed__16(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CFindNPCs_003Ed__16(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.characterUnitIds = _003C_003E3__characterUnitIds;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter>)this).GetEnumerator();
			}
		}
	}
}
