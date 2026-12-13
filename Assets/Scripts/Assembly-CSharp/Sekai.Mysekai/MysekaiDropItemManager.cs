using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiDropItemManager
	{
		private static MysekaiDropItemManager itemManager;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> _dropItemList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>();

		private bool _isEnableUpdate = true;

		public static MysekaiDropItemManager Instance
		{
			get
			{
				MysekaiDropItemManager mysekaiDropItemManager = itemManager;
				if (mysekaiDropItemManager == null)
				{
					mysekaiDropItemManager = (itemManager = new MysekaiDropItemManager());
				}
				return mysekaiDropItemManager;
			}
		}

		public void OnUpdate()
		{
			if (_isEnableUpdate)
			{
				OnCollectDropItem();
			}
		}

		public void AddDropItem(MysekaiAreaDropItemView itemView)
		{
			if (!_dropItemList.Contains(itemView))
			{
				_dropItemList.Add(itemView);
			}
		}

		public void RemoveDropItem(MysekaiAreaDropItemView itemView)
		{
			if (_dropItemList.Contains(itemView))
			{
				_dropItemList.Remove(itemView);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask AllCollectCollisionDropItemAsync()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> dropItemList = _dropItemList;
			_isEnableUpdate = false;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>.Enumerator enumerator = dropItemList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					MysekaiAreaDropItemView current = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>.Enumerator)enumerator).Current;
					if (!(current == null))
					{
						MysekaiDropItemModel mysekaiDropItemModel = HarvestObjectDataManager.Instance.GetMysekaiDropItemModel(current.UniqueId);
						if (HarvestUserDataManager.Instance.CanCollectResource(mysekaiDropItemModel.ResourceId, quantity: mysekaiDropItemModel.Quantity, resourceType: mysekaiDropItemModel.ResourceTypeEnum))
						{
							HarvestUtility.OnCollectDropItem(current.UniqueId);
							global::UnityEngine.Object.Destroy(current.gameObject);
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> dropItemList2 = _dropItemList;
			_ = dropItemList2.Count;
			dropItemList2.Clear();
			_isEnableUpdate = true;
		}

		private void OnCollectDropItem()
		{
			int num = _dropItemList.RemoveAll((MysekaiAreaDropItemView item) => item == null);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> itemsToCollect = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>();
			foreach (MysekaiAreaDropItemView dropItem in _dropItemList)
			{
				if (dropItem == null)
				{
					continue;
				}
				MysekaiDropItemModel mysekaiDropItemModel = HarvestObjectDataManager.Instance.GetMysekaiDropItemModel(dropItem.UniqueId);
				if (!HarvestUserDataManager.Instance.CanCollectResource(mysekaiDropItemModel.ResourceId, quantity: mysekaiDropItemModel.Quantity, resourceType: mysekaiDropItemModel.ResourceTypeEnum))
				{
					return;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Move || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Dash)
				{
					dropItem.MoveItemTowardsPlayer((MysekaiAreaDropItemView itemToRemove) =>
					{
						itemsToCollect.Add(itemToRemove);
					});
				}
			}
			foreach (MysekaiAreaDropItemView item in itemsToCollect)
			{
				MysekaiDropItemModel mysekaiDropItemModel2 = HarvestObjectDataManager.Instance.GetMysekaiDropItemModel(item.UniqueId);
				if (HarvestUserDataManager.Instance.CanCollectResource(mysekaiDropItemModel2.ResourceId, quantity: mysekaiDropItemModel2.Quantity, resourceType: mysekaiDropItemModel2.ResourceTypeEnum))
				{
					HarvestUtility.OnCollectDropItem(item.UniqueId);
					GetDropItem(item);
				}
			}
		}

		private void GetDropItem(MysekaiAreaDropItemView itemView)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_item");
			bool flag = _dropItemList.Remove(itemView);
			global::UnityEngine.Object.Destroy(itemView.gameObject);
		}
	}
}
