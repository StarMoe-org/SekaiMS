using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTutorialStaminaLimited
	{
		private global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> _staminaLimits;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> _localStaminaUsed;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> _currentLimit = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>();

		public int CurrentLimitGroupId { get; private set; }

		public void Initialize(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits)
		{
			_localStaminaUsed = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>();
			_staminaLimits = ((staminaLimits == null) ? new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>() : staminaLimits);
		}

		public void SetSection(int limitGroupId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> currentLimit = _currentLimit;
			CurrentLimitGroupId = limitGroupId;
			int count = currentLimit.Count;
			currentLimit.Clear();
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> masterMysekaiTutorialMysekaiStaminaLimits = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialMysekaiStaminaLimits();
			if (masterMysekaiTutorialMysekaiStaminaLimits == null)
			{
				return;
			}
			foreach (global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit item in masterMysekaiTutorialMysekaiStaminaLimits)
			{
				if (item.groupId == limitGroupId)
				{
					_currentLimit.Add(item);
				}
			}
		}

		public void Reset()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits = _staminaLimits;
			int count = staminaLimits.Count;
			staminaLimits.Clear();
			ClearLocalUsed();
		}

		public void ClearLocalUsed()
		{
			_localStaminaUsed.Clear();
		}

		public void Update(global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit staminaLimit)
		{
			ClearLocalUsed();
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit>.Enumerator enumerator = _staminaLimits.GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (staminaLimit == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00a7;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00a7:
				if (enumerator.Current.mysekaiTutorialMysekaiStaminaLimitId != staminaLimit.mysekaiTutorialMysekaiStaminaLimitId)
				{
					continue;
				}
				int usedStamina = staminaLimit.usedStamina;
				enumerator.Current.usedStamina = usedStamina;
				enumerator.Dispose();
				return;
			}
			_staminaLimits.Add(staminaLimit);
		}

		public void AddLocalUsedStamina(int mysekaiSiteHarvestFixtureId, int stamina)
		{
			int staminaLimitId = GetStaminaLimitId(mysekaiSiteHarvestFixtureId);
			if (!_localStaminaUsed.ContainsKey(staminaLimitId))
			{
				_localStaminaUsed.Add(staminaLimitId, new global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit());
				_localStaminaUsed[staminaLimitId].mysekaiTutorialMysekaiStaminaLimitId = staminaLimitId;
				_localStaminaUsed[staminaLimitId].usedStamina = 0;
			}
			global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit userMysekaiTutorialMysekaiStaminaLimit = _localStaminaUsed[staminaLimitId];
			userMysekaiTutorialMysekaiStaminaLimit.usedStamina += stamina;
		}

		public bool CanHarvest(int mysekaiSiteHarvestFixtureId, int stamina)
		{
			if (stamina >= 1)
			{
				int staminaLimitId = GetStaminaLimitId(mysekaiSiteHarvestFixtureId);
				int userdStamina = GetUserdStamina(mysekaiSiteHarvestFixtureId);
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit masterMysekaiTutorialMysekaiStaminaLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialMysekaiStaminaLimit(staminaLimitId);
				if (masterMysekaiTutorialMysekaiStaminaLimit != null)
				{
					return userdStamina + stamina <= masterMysekaiTutorialMysekaiStaminaLimit.staminaLimit;
				}
				global::UnityEngine.Debug.LogError($"mysekaiSiteHarvestFixtureId:{mysekaiSiteHarvestFixtureId}に対するMasterMysekaiTutorialMysekaiStaminaLimitが取得できません");
				return false;
			}
			return true;
		}

		public int GetUserdStamina(int mysekaiSiteHarvestFixtureId)
		{
			int staminaLimitId;
			int key = (staminaLimitId = GetStaminaLimitId(mysekaiSiteHarvestFixtureId));
			int num = (_localStaminaUsed.ContainsKey(key) ? _localStaminaUsed[staminaLimitId].usedStamina : 0);
			return (_staminaLimits.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit x) => x.mysekaiTutorialMysekaiStaminaLimitId == staminaLimitId)?.usedStamina ?? 0) + num;
		}

		public int GetStaminaLimitId(int mysekaiSiteHarvestFixtureId)
		{
			int result;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>.Enumerator enumerator = _currentLimit.GetEnumerator())
			{
				int num;
				do
				{
					if (!enumerator.MoveNext())
					{
						result = 0;
						break;
					}
					global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit current = enumerator.Current;
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>.Enumerator enumerator2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTutorialMysekaiSiteHarvestFixtureGroups(current.mysekaiTutorialMysekaiSiteHarvestFixtureGroupId).GetEnumerator();
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							if (enumerator2.MoveNext())
							{
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00fd;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							num = 0;
							result = 0;
							break;
						}
						ex2 = null;
						num = 2;
						result = 0;
						break;
						IL_00fd:
						if (enumerator2.Current.mysekaiSiteHarvestFixtureId != mysekaiSiteHarvestFixtureId)
						{
							continue;
						}
						result = current.id;
						ex2 = null;
						num = 6;
						break;
					}
					enumerator2.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				while ((num | 2) == 2);
			}
			return result;
		}
	}
}
