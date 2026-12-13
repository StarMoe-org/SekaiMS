using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestModel
	{
		private const string BULK_HARVEST_TOOL_TIMELINE_FILE_NAME = "tl_bulk_harvest_main";

		private const string BULK_HARVEST_COMPLETE_EFFECT_FILE_NAME = "fx_aggregation_01";

		private const int INVALID_TOOL_HIT_COUNT = -1;

		public readonly int SiteId;

		private readonly global::System.Collections.Generic.HashSet<int> _checkedTargetIds = new global::System.Collections.Generic.HashSet<int>();

		private readonly global::System.Collections.Generic.Dictionary<int, int> _targetSeqs = new global::System.Collections.Generic.Dictionary<int, int>();

		private readonly global::System.Collections.Generic.Dictionary<int, int?> _requiredToolIds = new global::System.Collections.Generic.Dictionary<int, int?>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget> _orderedTargets = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget>();

		private readonly global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTarget> _readonlyOrderedTargets;

		public string BulkHarvestToolTimelineAssetBundleName => global::Sekai.AssetBundleNames.GetMysekaiPlayerMotionName("bulk_harvest");

		public string BulkHarvestToolTimelineFileName => "tl_bulk_harvest_main";

		public string BulkHarvestCompleteEffectAssetBundleName => global::Sekai.AssetBundleNames.GetSiteMoveEffectAssetName("fx_aggregation_01");

		public string BulkHarvestCompleteEffectFileName => "fx_aggregation_01";

		public string BulkHarvestRewardSEAssetBundleName => global::Sekai.AssetBundleNames.GetMysekaiSEAssetBundleName(global::Sekai.ClientConfig.Mysekai.BulkHarvestRewardAcbFileName);

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BulkHarvestTarget> OrderedTargets => _readonlyOrderedTargets;

		public int TotalConsumedStamina { get; private set; }

		public bool ExistsToolShortageExcludedTarget { get; private set; }

		public bool ExistsStaminaShortageExcludedTarget { get; private set; }

		public BulkHarvestUnavailableReason BulkHarvestUnavailableReason { get; private set; }

		public HarvestModel(int siteId)
		{
			SiteId = siteId;
			_readonlyOrderedTargets = _orderedTargets.AsReadOnly();
		}

		public void CalculateOrderedTargets(global::UnityEngine.Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget> orderedTargets = _orderedTargets;
			int count = orderedTargets.Count;
			orderedTargets.Clear();
			ExistsToolShortageExcludedTarget = false;
			ExistsStaminaShortageExcludedTarget = false;
			int num = ((StaminaData)currentStamina).SumStamina;
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget>.Enumerator enumerator = BuildOrderedTargets(avatarPosition).GetEnumerator();
			int num2 = 0;
			int num3;
			try
			{
				while (true)
				{
					num3 = num2;
					if (!enumerator.MoveNext())
					{
						break;
					}
					BulkHarvestTarget current = enumerator.Current;
					num3 = num2;
					HarvestObjectModel harvestObjectModel = current.HarvestObjectPresenter.HarvestObjectModel;
					num3 = num2;
					int? requiredToolId = GetRequiredToolId(current.MysekaiSiteBulkHarvestTargetId);
					int num12;
					if (requiredToolId.HasValue)
					{
						num3 = num2;
						int value = requiredToolId.Value;
						num3 = num2;
						num3 = num2;
						ToolDataModel toolDataModel = harvestPlayerModel.GetToolDataModel(value);
						if (toolDataModel != null && toolDataModel.ToolQuantity > 0)
						{
							num3 = num2;
							int value2 = requiredToolId.Value;
							num3 = num2;
							num3 = num2;
							int num4;
							if (dictionary.TryGetValue(value2, out var value3))
							{
								num4 = value3;
							}
							else
							{
								global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = toolDataModel.MasterMysekaiTool;
								num3 = num2;
								if (masterMysekaiTool.attackPower > 0)
								{
									num3 = num2;
									num4 = CalculateTotalToolHitCount(toolDataModel);
								}
								else
								{
									num4 = -1;
								}
								num3 = num2;
								int value4 = requiredToolId.Value;
								num3 = num2;
								dictionary[value4] = num4;
							}
							if (num4 != -1)
							{
								global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = toolDataModel.MasterMysekaiTool;
								num3 = num2;
								num3 = num2;
								int attackPower = masterMysekaiTool2.attackPower;
								int hp = harvestObjectModel.Hp;
								int num5 = num4;
								int num6 = attackPower + hp + -1;
								int num7 = attackPower;
								int num8 = num6;
								if (num5 >= num7 switch
								{
									0 => 0, 
									-1 => -num8, 
									_ => num8 / num7, 
								} + 1)
								{
									int num9 = attackPower + hp + -1;
									int num10 = attackPower;
									int num11 = num9;
									num12 = num10 switch
									{
										0 => 0, 
										-1 => -num11, 
										_ => num11 / num10, 
									} + 1;
									goto IL_03e2;
								}
							}
						}
						ExistsToolShortageExcludedTarget = true;
						continue;
					}
					num3 = num2;
					num12 = 0;
					IL_03e2:
					int hp2 = harvestObjectModel.Hp;
					int lastAttackStamina = harvestObjectModel.LastAttackStamina;
					if (num >= lastAttackStamina + hp2)
					{
						if (requiredToolId.HasValue)
						{
							num3 = lastAttackStamina + hp2 + num2;
							int value5 = requiredToolId.Value;
							num3 = lastAttackStamina + hp2 + num2;
							num3 = lastAttackStamina + hp2 + num2;
							int num13 = dictionary[value5];
							num3 = lastAttackStamina + hp2 + num2;
							dictionary[value5] = num13 - num12;
						}
						global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget> orderedTargets2 = _orderedTargets;
						num3 = lastAttackStamina + hp2 + num2;
						num3 = lastAttackStamina + hp2 + num2;
						orderedTargets2.Add(new BulkHarvestTarget(current.HarvestObjectPresenter, current.MysekaiSiteBulkHarvestTargetId, current.Seq, current.SqrDistance, lastAttackStamina + hp2));
						num -= lastAttackStamina + hp2;
						num2 = lastAttackStamina + hp2 + num2;
					}
					else
					{
						ExistsStaminaShortageExcludedTarget = true;
					}
				}
				num3 = num2;
			}
			finally
			{
				enumerator.Dispose();
			}
			TotalConsumedStamina = num3;
		}

		public void RecalculateBulkHarvestAvailability(global::UnityEngine.Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
		{
			BulkHarvestUnavailableReason = JudgeBulkHarvestUnavailableReason(avatarPosition, currentStamina, harvestPlayerModel);
		}

		private BulkHarvestUnavailableReason JudgeBulkHarvestUnavailableReason(global::UnityEngine.Vector3 avatarPosition, StaminaData currentStamina, HarvestPlayerModel harvestPlayerModel)
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				if (MysekaiUserDataUtility.IsReachedMaterialPossessionLimit())
				{
					return BulkHarvestUnavailableReason.PossessionLimit;
				}
				if (!HarvestUserDataManager.Instance.ExistsUnspawnTresureBox())
				{
					if (HarvestUserDataManager.Instance.IsSpawningTreasureBox(SiteId))
					{
						return BulkHarvestUnavailableReason.TreasureBoxNotSynced;
					}
					StaminaData currentStamina2 = currentStamina;
					if (currentStamina2.SumStamina >= 1)
					{
						CalculateOrderedTargets(avatarPosition, currentStamina2, harvestPlayerModel);
						if (_orderedTargets.Count > 0)
						{
							return BulkHarvestUnavailableReason.None;
						}
						StaminaData staminaData = default;
						CalculateOrderedTargets(avatarPosition, new StaminaData(1073741823, 0, 0), harvestPlayerModel);
						if (_orderedTargets.Count > 0)
						{
							return BulkHarvestUnavailableReason.StaminaShortage;
						}
						return (!ExistsCheckedSpawnedTarget(avatarPosition)) ? BulkHarvestUnavailableReason.NoTarget : BulkHarvestUnavailableReason.ToolShortage;
					}
					return BulkHarvestUnavailableReason.StaminaShortage;
				}
				return BulkHarvestUnavailableReason.TreasureBoxNotSynced;
			}
			return BulkHarvestUnavailableReason.PassExpired;
		}

		public global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest CreateBulkHarvestRequest(StaminaData currentStamina)
		{
			global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest userMysekaiSiteBulkHarvestRequest = new global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest();
			userMysekaiSiteBulkHarvestRequest.mysekaiSiteId = SiteId;
			userMysekaiSiteBulkHarvestRequest.mysekaiSiteBulkHarvestTargetIds = new global::System.Collections.Generic.List<int>();
			userMysekaiSiteBulkHarvestRequest.targetMysekaiSiteHarvestFixtures = new global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture>();
			userMysekaiSiteBulkHarvestRequest.gatherMysekaiSiteHarvestResourceDrops = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop>();
			userMysekaiSiteBulkHarvestRequest.mysekaiStaminaUseds = CreateStaminaUsedList(currentStamina);
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			foreach (BulkHarvestTarget orderedTarget in _orderedTargets)
			{
				HarvestObjectModel harvestObjectModel = orderedTarget.HarvestObjectPresenter.HarvestObjectModel;
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = MysekaiUserDataUtility.GetHarvestSiteFixture(SiteId, posZ: harvestObjectModel.PositionZ, id: harvestObjectModel.MysekaiSiteAreaFixtureId, posX: harvestObjectModel.PositionX);
				if (userMysekaiSiteHarvestFixture == null)
				{
					continue;
				}
				if (hashSet.Add(orderedTarget.MysekaiSiteBulkHarvestTargetId))
				{
					userMysekaiSiteBulkHarvestRequest.mysekaiSiteBulkHarvestTargetIds.Add(orderedTarget.MysekaiSiteBulkHarvestTargetId);
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture> targetMysekaiSiteHarvestFixtures = userMysekaiSiteBulkHarvestRequest.targetMysekaiSiteHarvestFixtures;
				global::Sekai.ApiData.BulkHarvestFixture bulkHarvestFixture = new global::Sekai.ApiData.BulkHarvestFixture();
				int positionX = harvestObjectModel.PositionX;
				int positionZ = harvestObjectModel.PositionZ;
				bulkHarvestFixture.positionX = positionX;
				bulkHarvestFixture.positionZ = positionZ;
				bulkHarvestFixture.mysekaiSiteHarvestFixtureId = userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
				targetMysekaiSiteHarvestFixtures.Add(bulkHarvestFixture);
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> targetBeforeDrops = HarvestUtility.GetTargetBeforeDrops(SiteId, harvestObjectModel.PositionX, harvestObjectModel.PositionZ);
				if (targetBeforeDrops == null)
				{
					continue;
				}
				foreach (global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop item in targetBeforeDrops)
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop> gatherMysekaiSiteHarvestResourceDrops = userMysekaiSiteBulkHarvestRequest.gatherMysekaiSiteHarvestResourceDrops;
					global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop mysekaiSiteHarvestResourceDrop = new global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop();
					int positionX2 = item.positionX;
					int positionZ2 = item.positionZ;
					int hp = item.hp;
					int seq = item.seq;
					mysekaiSiteHarvestResourceDrop.positionX = positionX2;
					mysekaiSiteHarvestResourceDrop.positionZ = positionZ2;
					mysekaiSiteHarvestResourceDrop.hp = hp;
					mysekaiSiteHarvestResourceDrop.seq = seq;
					mysekaiSiteHarvestResourceDrop.resourceId = item.resourceId;
					mysekaiSiteHarvestResourceDrop.resourceType = item.resourceType;
					mysekaiSiteHarvestResourceDrop.quantity = item.quantity;
					gatherMysekaiSiteHarvestResourceDrops.Add(mysekaiSiteHarvestResourceDrop);
				}
			}
			return userMysekaiSiteBulkHarvestRequest;
		}

		private bool ExistsCheckedSpawnedTarget(global::UnityEngine.Vector3 avatarPosition)
		{
			return BuildOrderedTargets(avatarPosition).Count > 0;
		}

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> CreateStaminaUsedList(StaminaData currentStamina)
		{
			StaminaData staminaData = currentStamina;
			int sumStamina = staminaData.SumStamina;
			int num = TotalConsumedStamina;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed>();
			global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed = new global::Sekai.ApiData.MysekaiStaminaUsed();
			mysekaiStaminaUsed.mysekaiStaminaType = "normal";
			mysekaiStaminaUsed.rest = staminaData.normal - ((num - ((num >= staminaData.boost) ? staminaData.boost : num) - ((num - ((num >= staminaData.boost) ? staminaData.boost : num) >= staminaData.enhance) ? staminaData.enhance : (num - ((num >= staminaData.boost) ? staminaData.boost : num))) >= staminaData.normal) ? staminaData.normal : (num - ((num >= staminaData.boost) ? staminaData.boost : num) - ((num - ((num >= staminaData.boost) ? staminaData.boost : num) >= staminaData.enhance) ? staminaData.enhance : (num - ((num >= staminaData.boost) ? staminaData.boost : num)))));
			list.Add(mysekaiStaminaUsed);
			global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed2 = new global::Sekai.ApiData.MysekaiStaminaUsed();
			mysekaiStaminaUsed2.mysekaiStaminaType = "enhance";
			mysekaiStaminaUsed2.rest = staminaData.enhance - ((num - ((num >= staminaData.boost) ? staminaData.boost : num) >= staminaData.enhance) ? staminaData.enhance : (num - ((num >= staminaData.boost) ? staminaData.boost : num)));
			list.Add(mysekaiStaminaUsed2);
			global::Sekai.ApiData.MysekaiStaminaUsed mysekaiStaminaUsed3 = new global::Sekai.ApiData.MysekaiStaminaUsed();
			mysekaiStaminaUsed3.mysekaiStaminaType = "boost";
			mysekaiStaminaUsed3.rest = staminaData.boost - ((num >= staminaData.boost) ? staminaData.boost : num);
			list.Add(mysekaiStaminaUsed3);
			return list;
		}

		public void LoadFromLocalSettings()
		{
			RefreshMasterCache();
			_checkedTargetIds.Clear();
			if (global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiOptionSettingData.BulkHarvestCheckedTargetIds.TryGetValue(SiteId, out var value))
			{
				_checkedTargetIds.UnionWith(value);
				return;
			}
			foreach (int key in _targetSeqs.Keys)
			{
				bool flag = _checkedTargetIds.Add(key);
			}
		}

		private void RefreshMasterCache()
		{
			_targetSeqs.Clear();
			_requiredToolIds.Clear();
			global::System.Collections.Generic.List<int> orderedTargetIds = BulkHarvestMasterUtility.GetOrderedTargetIds(SiteId);
			if (orderedTargetIds.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int num2 = orderedTargetIds[num];
				_targetSeqs[num2] = num;
				_requiredToolIds[num2] = BulkHarvestMasterUtility.GetRequiredToolId(num2);
				if (num + 1 >= orderedTargetIds.Count)
				{
					break;
				}
				num++;
			}
		}

		private int? GetRequiredToolId(int targetId)
		{
			int? value;
			return (!_requiredToolIds.TryGetValue(targetId, out value)) ? ((int?)null) : value;
		}

		private bool IsChecked(int targetId)
		{
			return _checkedTargetIds.Contains(targetId);
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget> BuildOrderedTargets(global::UnityEngine.Vector3 avatarPosition)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTarget>();
			if (_targetSeqs.Count != 0)
			{
				foreach (HarvestObjectPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HarvestObjectPresenter>)(global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.HarvestObjectPresenter>)HarvestObjectDataManager.Instance.GetHarvestObjectPresenters())
				{
					if (item == null)
					{
						continue;
					}
					HarvestObjectModel harvestObjectModel = item.HarvestObjectModel;
					if (harvestObjectModel != null && harvestObjectModel.SiteId == SiteId && harvestObjectModel.HarvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.spawned && !item.IsViewDestroyed)
					{
						int targetIdByHarvestFixtureId = BulkHarvestMasterUtility.GetTargetIdByHarvestFixtureId(harvestObjectModel.MysekaiSiteAreaFixtureId);
						if (_targetSeqs.TryGetValue(targetIdByHarvestFixtureId, out var value) && IsChecked(targetIdByHarvestFixtureId))
						{
							global::UnityEngine.Vector3 position = item.Position;
							global::UnityEngine.Vector3 position2 = item.Position;
							list.Add(new BulkHarvestTarget(item, targetIdByHarvestFixtureId, value, (position.x - avatarPosition.x) * (position.x - avatarPosition.x) + (position2.z - avatarPosition.z) * (position2.z - avatarPosition.z)));
						}
					}
				}
				list.Sort(CompareTarget);
			}
			return list;
		}

		private static int CalculateTotalToolHitCount(ToolDataModel tool)
		{
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = tool.MasterMysekaiTool;
			int durability = tool.Durability;
			int toolQuantity = tool.ToolQuantity;
			return durability + masterMysekaiTool.maxDurability * (toolQuantity + -1);
		}

		private static int CompareTarget(BulkHarvestTarget a, BulkHarvestTarget b)
		{
			int num = a.Seq.CompareTo(b.Seq);
			if (num == 0)
			{
				num = a.SqrDistance.CompareTo(b.SqrDistance);
			}
			return num;
		}
	}
}
