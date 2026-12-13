using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class HarvestPlayerModel : global::System.IDisposable
	{
		private readonly global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.ToolDataModel> _readonlyUserToolList;

		internal HarvestPlayerLocalData HarvestPlayerLocalData { get; private set; }

		public MysekaiUniqueID TargetHarvestUid => HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId;

		public UserStaminaLocalData UserMysekaiStaminaLocal { get; }

		public UserStaminaLocalData BeforeUserMysekaiStaminaLocal { get; private set; }

		public StaminaData ActiveStamina { get; private set; }

		public bool ExistsTargetHarvestBase => HarvestPlayerLocalData.TargetHarvestBaseView != null;

		public bool IsAutoChangedTool { get; set; }

		public ToolDataModel SelectToolDataModel => HarvestPlayerLocalData.SelectToolDataModel;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.ToolDataModel> UserToolList => _readonlyUserToolList;

		public HarvestPlayerModel()
		{
			UserMysekaiStaminaLocal = new UserStaminaLocalData();
			HarvestPlayerLocalData = new HarvestPlayerLocalData();
			_readonlyUserToolList = HarvestPlayerLocalData.UserToolList.AsReadOnly();
		}

		public void UpdateStamina(global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina)
		{
			UserMysekaiStaminaLocal.UpdateStamina(userMysekaiStamina.normalStamina, userMysekaiStamina.enhanceStamina, userMysekaiStamina.boostStamina);
		}

		public void ResetActiveStamina()
		{
			ActiveStamina = StaminaData.Zero;
		}

		public void AddActiveStamina(StaminaData staminaData)
		{
			ActiveStamina += staminaData;
		}

		public void SetBeforeUserMysekaiStamina(StaminaData staminaData)
		{
			BeforeUserMysekaiStaminaLocal = new UserStaminaLocalData();
			BeforeUserMysekaiStaminaLocal.UpdateStamina(staminaData.normal, staminaData.enhance, staminaData.boost);
		}

		public void SetTargetHarvestBaseView(HarvestBaseView harvestBaseView)
		{
			HarvestPlayerLocalData.TargetHarvestBaseView = harvestBaseView;
		}

		public void DecreaseStamina(int decreaseHp)
		{
			int decreaseStamina = DecreaseHarvestObjectHp(decreaseHp);
			UserMysekaiStaminaLocal.DecreaseStamina(decreaseStamina);
		}

		private int DecreaseHarvestObjectHp(int decreaseHp)
		{
			HarvestObjectPresenter harvestObjectPresenter = HarvestObjectDataManager.Instance.GetHarvestObjectPresenter(HarvestPlayerLocalData.TargetHarvestBaseView?.UniqueId);
			if (harvestObjectPresenter == null)
			{
				return decreaseHp;
			}
			HarvestObjectModel harvestObjectModel = harvestObjectPresenter.HarvestObjectModel;
			if (harvestObjectModel == null)
			{
				return decreaseHp;
			}
			if (!harvestObjectModel.IsLastAttack)
			{
				return decreaseHp;
			}
			return harvestObjectModel.LastAttackStamina;
		}

		public int GetTargetToolDamage(ToolDataModel toolDataModel)
		{
			return toolDataModel?.MasterMysekaiTool.attackPower ?? 1;
		}

		public void DecreaseToolDurability()
		{
			ToolDataModel selectToolDataModel = HarvestPlayerLocalData.SelectToolDataModel;
			if (selectToolDataModel != null)
			{
				if (selectToolDataModel.Durability < 1)
				{
					throw new global::System.Exception("ツールの耐久値がマイナスになっています");
				}
				selectToolDataModel.DecreaseDurability();
			}
		}

		public void DecreaseCountAndResetDurability()
		{
			ToolDataModel selectToolDataModel = HarvestPlayerLocalData.SelectToolDataModel;
			if (selectToolDataModel == null)
			{
				return;
			}
			int durability = selectToolDataModel.Durability;
			if (durability != 0)
			{
				if ((uint)durability >> 31 << 31 != 0)
				{
					throw new global::System.Exception("ツールの耐久値がマイナスになっています");
				}
				return;
			}
			selectToolDataModel.DecreaseToolCount();
			if (selectToolDataModel.ToolQuantity >= 1)
			{
				selectToolDataModel.ResetDurability();
			}
			else
			{
				DeleteToolData();
			}
		}

		private void DeleteToolData()
		{
			ToolDataModel toolDataModel = HarvestPlayerLocalData.SelectToolDataModel;
			ToolDataModel toolDataModel2 = toolDataModel;
			if (toolDataModel2 != null && toolDataModel2.ToolQuantity == 0)
			{
				int num = HarvestPlayerLocalData.UserToolList.RemoveAll((ToolDataModel x) =>
				{
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = x.MasterMysekaiTool;
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = toolDataModel.MasterMysekaiTool;
					return masterMysekaiTool.id == masterMysekaiTool2.id;
				});
				HarvestPlayerLocalData.SelectToolDataModel = null;
			}
		}

		public void SetAppropriateToolData(global::Sekai.MysekaiSiteHarvestFixtureType targetObjectType)
		{
			global::Sekai.MysekaiToolType mysekaiToolType = HarvestUtility.MaterialTypeToToolType(targetObjectType);
			HarvestPlayerLocalData harvestPlayerLocalData = HarvestPlayerLocalData;
			if (mysekaiToolType != global::Sekai.MysekaiToolType.none)
			{
				if (harvestPlayerLocalData.UsedTools.TryGetValue(mysekaiToolType, out var value) && value.ToolQuantity >= 1)
				{
					HarvestPlayerLocalData.SelectToolDataModel = value;
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> targetTools = GetTargetTools(mysekaiToolType);
				if (targetTools.Count != 0)
				{
					ToolDataModel toolDataModel = targetTools.FirstOrDefault((ToolDataModel x) => x.ToolQuantity > 0);
					if (toolDataModel == null)
					{
						HarvestPlayerLocalData.SelectToolDataModel = null;
						return;
					}
					if (toolDataModel.ToolQuantity == 0)
					{
						HarvestPlayerLocalData.SelectToolDataModel = null;
						return;
					}
					HarvestPlayerLocalData.SelectToolDataModel = toolDataModel;
					HarvestPlayerLocalData.UsedTools[mysekaiToolType] = toolDataModel;
				}
				else
				{
					HarvestPlayerLocalData.SelectToolDataModel = null;
				}
			}
			else
			{
				harvestPlayerLocalData.SelectToolDataModel = null;
			}
		}

		public void SetSelectTool(ToolDataModel selectToolModel)
		{
			HarvestPlayerLocalData harvestPlayerLocalData = HarvestPlayerLocalData;
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = selectToolModel.MasterMysekaiTool;
			harvestPlayerLocalData.UsedTools[masterMysekaiTool.MysekaiToolType] = selectToolModel;
			HarvestPlayerLocalData.SelectToolDataModel = selectToolModel;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> GetTargetTools()
		{
			ToolDataModel selectToolDataModel = HarvestPlayerLocalData.SelectToolDataModel;
			if (selectToolDataModel != null)
			{
				return GetTargetTools(selectToolDataModel.MasterMysekaiTool.MysekaiToolType);
			}
			return null;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> GetTargetTools(global::Sekai.MysekaiToolType toolType)
		{
			return HarvestPlayerLocalData.UserToolList.Where((ToolDataModel x) => x.MasterMysekaiTool.MysekaiToolType == toolType && x.ToolQuantity > 0).ToList();
		}

		public ToolDataModel GetToolDataModel(int toolId)
		{
			return HarvestPlayerLocalData.UserToolList.FirstOrDefault((ToolDataModel x) => x.MasterMysekaiTool.id == toolId);
		}

		public global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> GetUsedTools()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int>();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, global::Sekai.Mysekai.ToolDataModel> usedTool in HarvestPlayerLocalData.UsedTools)
			{
				dictionary.Add(value: usedTool.Value.MasterMysekaiTool.id, key: usedTool.Key);
			}
			return dictionary;
		}

		public void Dispose()
		{
			HarvestPlayerLocalData = null;
		}

		public void RefreshUsedTool(global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> usedTools, global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools, global::Sekai.ApiData.MasterMysekaiTool[] masterMysekaiTools)
		{
			HarvestPlayerLocalData.UsedTools.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int> usedTool2 in usedTools)
			{
				global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int> usedTool = usedTool2;
				if (!userMysekaiTools.Any((global::Sekai.ApiData.UserMysekaiTool x) => x.mysekaiToolId == ((global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int>)usedTool).Value))
				{
					break;
				}
				global::Sekai.ApiData.UserMysekaiTool userMysekaiTool = userMysekaiTools.First((global::Sekai.ApiData.UserMysekaiTool x) => x.mysekaiToolId == ((global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int>)usedTool).Value);
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = masterMysekaiTools.First((global::Sekai.ApiData.MasterMysekaiTool x) => x.id == ((global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int>)usedTool).Value);
				global::Sekai.MysekaiToolType key = ((global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiToolType, int>)usedTool).Key;
				ToolDataModel value = new ToolDataModel(toolQuantity: userMysekaiTool.quantity, masterMysekaiTool: masterMysekaiTool, durability: userMysekaiTool.durability);
				HarvestPlayerLocalData.UsedTools.Add(key, value);
			}
		}

		private void RefreshToolList(global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiTool> userToolList, global::Sekai.ApiData.MasterMysekaiTool[] masterMysekaiTools)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> userToolList2 = HarvestPlayerLocalData.UserToolList;
			int count = userToolList2.Count;
			userToolList2.Clear();
			foreach (global::Sekai.ApiData.UserMysekaiTool userMysekaiTool in userToolList)
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = masterMysekaiTools.First((global::Sekai.ApiData.MasterMysekaiTool x) =>
				{
					global::Sekai.ApiData.UserMysekaiTool userMysekaiTool3 = userMysekaiTool;
					return x.id == userMysekaiTool3.mysekaiToolId;
				});
				global::Sekai.ApiData.UserMysekaiTool userMysekaiTool2 = userMysekaiTool;
				ToolDataModel item = new ToolDataModel(toolQuantity: userMysekaiTool2.quantity, masterMysekaiTool: masterMysekaiTool, durability: userMysekaiTool2.durability);
				HarvestPlayerLocalData.UserToolList.Add(item);
			}
		}

		public void RefreshUserDataFromServer(global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina, global::Sekai.ApiData.UserMysekaiTool[] toolList, global::Sekai.ApiData.MasterMysekaiTool[] masterMysekaiTools, StaminaData unSynchronizedStamina)
		{
			UserStaminaLocalData userStaminaLocalData = UserMysekaiStaminaLocal;
			int normalStamina = userMysekaiStamina.normalStamina;
			int enhanceStamina = userMysekaiStamina.enhanceStamina;
			userStaminaLocalData.UpdateStamina(normalStamina - unSynchronizedStamina.normal, enhanceStamina - unSynchronizedStamina.enhance, userMysekaiStamina.boostStamina - unSynchronizedStamina.boost);
			RefreshToolList(toolList, masterMysekaiTools);
		}
	}
}
