using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public static class NPCCommonSomeCharacterTalkUtility
	{
		private const float PAIR_STAND_DISTANCE = 1f;

		private static global::UnityEngine.AI.NavMeshPath _reachabilityPath;

		private const float CENTER_SAMPLE_RADIUS = 2f;

		private const float STAND_SAMPLE_RADIUS = 1f;

		private const int GATHER_POSITION_MAX_ATTEMPTS = 5;

		public static bool TryDecideGatherPositions(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> standPositions, global::System.Collections.Generic.HashSet<int> reachabilityDeferredUnitIds = null)
		{
			standPositions = null;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> enumerator;
			global::System.Exception ex2;
			int num;
			if (characters != null)
			{
				if (characters.Count < 2)
				{
					return false;
				}
				if (characters.Count > 5)
				{
					return false;
				}
				enumerator = characters.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							goto IL_012f;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						num = 0;
						goto IL_01a0;
					}
					num = 0;
					goto IL_01af;
				}
				if (enumerator != null)
				{
					ex2 = null;
					num = 8;
					goto IL_01a0;
				}
				ex2 = null;
				num = 8;
			}
			else
			{
				return false;
			}
			IL_01af:
			if (ex2 == null)
			{
				if ((num | 8) != 8)
				{
					return false;
				}
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Vector3 center2;
					global::UnityEngine.Vector3 center3;
					if (num2 != 0)
					{
						if (TryDecideRandomWalkableCenter(characters[0], out var center))
						{
							center2 = center;
							goto IL_02a3;
						}
					}
					else if (TryDecideGatherCenter(characters, out center3))
					{
						center2 = center3;
						goto IL_02a3;
					}
					IL_0316:
					if (num2 + 1 == 5)
					{
						break;
					}
					num2++;
					continue;
					IL_02a3:
					if (!TryDecideCirclePositions(characters, center2, out var standPositions2) || !IsAllReachable(characters, standPositions2, reachabilityDeferredUnitIds))
					{
						goto IL_0316;
					}
					standPositions = standPositions2;
					return true;
				}
				return false;
			}
			throw ex2;
			IL_01a0:
			enumerator.Dispose();
			goto IL_01af;
			IL_012f:
			if (enumerator != null)
			{
				ex2 = null;
				num = 7;
				goto IL_01a0;
			}
			ex2 = null;
			num = 7;
			goto IL_01af;
		}

		private static bool TryDecideCirclePositions(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::UnityEngine.Vector3 center, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> standPositions)
		{
			standPositions = null;
			int count = characters.Count;
			float num = global::ReSekai.Decompiler.NativeImports.sinf((float)3.141592653589793 / (float)count);
			float[] bearings = new float[count];
			if (count >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3 position = characters[num2].Position;
					bearings[(nint)num3] = global::ReSekai.Decompiler.NativeImports.atan2f(position.z - center.z, position.x - center.x);
					if (num3 + 1L == (uint)count)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(count);
			if (count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					list.Add(num4);
					if (count == num4 + 1)
					{
						break;
					}
					num4++;
				}
			}
			list.Sort((int a, int b) =>
			{
				float[] array3 = bearings;
				int num8 = array3.Length;
				if ((uint)b >= (uint)num8)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)a >= (uint)num8)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float value = array3[b];
				return array3[a].CompareTo(value);
			});
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[count];
			float[] array2 = bearings;
			int num5 = list[0];
			if ((uint)num5 >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (count >= 1)
			{
				float num6 = array2[num5];
				int num7 = 0;
				float sine = default;
				float cosine = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf(num6 + (float)num7 * ((float)3.141592653589793 * 2f) / (float)count, ref sine, ref cosine);
					if (!TrySampleNavMesh(new global::UnityEngine.Vector3
					{
						x = center.x + 1f / (num + num) * cosine,
						y = center.y + 1f / (num + num) * 0f,
						z = center.z + 1f / (num + num) * sine
					}, 1f, out var result))
					{
						break;
					}
					if (global::UnityEngine.AI.NavMesh.Raycast(center, result, out var _, -1))
					{
						return false;
					}
					array[list[num7]] = result;
					if (count != num7 + 1)
					{
						num7++;
						continue;
					}
					standPositions = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array);
					return true;
				}
				return false;
			}
			standPositions = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array);
			return true;
		}

		private static bool IsAllReachable(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::System.Collections.Generic.List<global::UnityEngine.Vector3> standPositions, global::System.Collections.Generic.HashSet<int> reachabilityDeferredUnitIds)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = characters.Count;
				if (num >= count)
				{
					break;
				}
				if ((reachabilityDeferredUnitIds == null || !reachabilityDeferredUnitIds.Contains(characters[num].CharacterUnitId)) && !IsReachable(characters[num], standPositions[num]))
				{
					return num >= count;
				}
				num++;
			}
			return num >= count;
		}

		public static bool IsAllMembersWithinImmediateDistance(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> characters)
		{
			int num = 0;
			int count;
			while (true)
			{
				count = characters.Count;
				if (num >= count)
				{
					break;
				}
				for (int num2 = num + 1; num2 < characters.Count; num2++)
				{
					global::UnityEngine.Vector3 position = characters[num].Position;
					global::UnityEngine.Vector3 position2 = characters[num2].Position;
					float nPC_GATHERING_ARRIVAL_DISTANCE = MysekaiConstants.NPC_GATHERING_ARRIVAL_DISTANCE;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > nPC_GATHERING_ARRIVAL_DISTANCE)
					{
						goto end_IL_000f;
					}
				}
				num++;
				continue;
				end_IL_000f:
				break;
			}
			return num >= count;
		}

		public static bool TryRecruitMember(NPCAvatarPresenter member, NPCAvatarAITalkData memberTalkData, NPCAvatarAITalkData mainPlanTalkData)
		{
			NPCHFSMController hFSMController = member.HFSMController;
			if (hFSMController == null)
			{
				return false;
			}
			if (hFSMController.CanBeRecruited)
			{
				if (NPCTalkReservationUtility.IsHoldingOtherPlanReservation(member, mainPlanTalkData))
				{
					return false;
				}
				if (!member.HFSMController.TryCancel())
				{
					return false;
				}
				NPCTalkReservationUtility.DiscardReservationForPlan(member, mainPlanTalkData);
				StartGatheringMove(member, memberTalkData, mainPlanTalkData);
				return true;
			}
			return false;
		}

		public static bool TryStartGatheringFromReservation(NPCAvatarPresenter member, NPCTalkReservation reservation, out string failReason)
		{
			failReason = null;
			if (member != null)
			{
				if (reservation == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				if (member.HFSMController == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				NPCAvatarAITalkData memberTalkData = reservation.MemberTalkData;
				if (memberTalkData == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				if (!IsReachable(member, memberTalkData.TargetPosition))
				{
					failReason = "経路なし";
					return false;
				}
				StartGatheringMove(mainPlanTalkData: reservation.MainPlanTalkData, member: member, memberTalkData: reservation.MemberTalkData);
				return true;
			}
			failReason = "予約データ不正";
			return false;
		}

		private static void StartGatheringMove(NPCAvatarPresenter member, NPCAvatarAITalkData memberTalkData, NPCAvatarAITalkData mainPlanTalkData)
		{
			NPCAvatarPresenter nPCAvatarPresenter = member;
			NPCTweetUtility.HideTweet(nPCAvatarPresenter, nPCAvatarPresenter.Model);
			member.ResetFacial();
			member.Model.AIModel.SetAITalkDataDirectly(memberTalkData);
			NPCAvatarPresenter nPCAvatarPresenter2 = member;
			MoveToPositionUpperState moveToPositionUpperState = new MoveToPositionUpperState(nPCAvatarPresenter2, nPCAvatarPresenter2.Model, memberTalkData.TargetPosition);
			moveToPositionUpperState.CanBeRecruited = false;
			member.HFSMController.ForceInterruptWithUpperState(moveToPositionUpperState, (NPCUpperStateResult result) =>
			{
				NPCAvatarPresenter nPCAvatarPresenter3 = member;
				return new SubCommonSomeCharacterWaitLowerState(nPCAvatarPresenter3, nPCAvatarPresenter3.Model, result, mainPlanTalkData);
			});
		}

		private static bool IsGatherPositionsConnectedDirectly(global::UnityEngine.Vector3 positionA, global::UnityEngine.Vector3 positionB)
		{
			global::UnityEngine.AI.NavMeshHit hit;
			return !global::UnityEngine.AI.NavMesh.Raycast(positionA, positionB, out hit, -1);
		}

		public static bool CanVerifyReachability(NPCAvatarPresenter character)
		{
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = character?.NavMeshAgent;
			if (!(navMeshAgent == null))
			{
				if (!navMeshAgent.isActiveAndEnabled)
				{
					return false;
				}
				return navMeshAgent.isOnNavMesh;
			}
			return false;
		}

		public static bool IsReachable(NPCAvatarPresenter character, global::UnityEngine.Vector3 destination)
		{
			if (CanVerifyReachability(character))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = character.NavMeshAgent;
				if (_reachabilityPath == null)
				{
					_reachabilityPath = new global::UnityEngine.AI.NavMeshPath();
				}
				if (!navMeshAgent.CalculatePath(destination, _reachabilityPath))
				{
					return false;
				}
				return _reachabilityPath.status == global::UnityEngine.AI.NavMeshPathStatus.PathComplete;
			}
			return false;
		}

		private static bool TryDecideGatherCenter(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> characters, out global::UnityEngine.Vector3 center)
		{
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			foreach (NPCAvatarPresenter character in characters)
			{
				global::UnityEngine.Vector3 position = character.Position;
				float num4 = num + position.x;
				float num5 = num2 + position.y;
				num3 += position.z;
				num2 = num5;
				num = num4;
			}
			int count = characters.Count;
			if (TrySampleNavMesh(new global::UnityEngine.Vector3
			{
				x = num / (float)count,
				y = num2 / (float)count,
				z = num3 / (float)count
			}, 2f, out center))
			{
				return true;
			}
			return TryDecideRandomWalkableCenter(characters[0], out center);
		}

		private static bool TryDecideRandomWalkableCenter(NPCAvatarPresenter character, out global::UnityEngine.Vector3 center)
		{
			center = default;
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(character.CurrentSiteType);
			if (site == null)
			{
				return false;
			}
			MysekaiSiteModel siteModel = site.SiteModel;
			if (siteModel == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteModel.WalkableGridPositionList;
			if (walkableGridPositionList == null)
			{
				return false;
			}
			if (walkableGridPositionList.Count != 0)
			{
				return TrySampleNavMesh(walkableGridPositionList.RandomPick().ToFieldPosition().ToVector3(), 2f, out center);
			}
			return false;
		}

		private static bool TrySampleNavMesh(global::UnityEngine.Vector3 position, float radius, out global::UnityEngine.Vector3 result)
		{
			bool flag = global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, radius, -1);
			if (flag)
			{
				result = ((global::UnityEngine.AI.NavMeshHit)hit).position;
			}
			else
			{
				result = default;
			}
			return flag;
		}
	}
}
