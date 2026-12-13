using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public static class NPCAvatarAITalkDataFactory
	{
		private const float CHARACTER_TARGET_MOVE_MIN_DISTANCE = 0.7f;

		private const float CHARACTER_TARGET_MOVE_MAX_DISTANCE = 2f;

		private static void SetTweetByTalkId(INPCAvatarAIModel model, int talkId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(talkId);
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				model.SetTweetId(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId);
			}
		}

		private static (bool isSucceed, global::UnityEngine.Vector3 position) GetTargetPosition(global::UnityEngine.Vector3 npcPosition, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, int index)
		{
			float z;
			float y2;
			float x2;
			bool item;
			if (masterTalk != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
				if (masterMysekaiCharacterTalkPreActionByTalkId != null)
				{
					if (masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId == 0 && !masterMysekaiCharacterTalkPreActionByTalkId.IsWaitWithCommunication)
					{
						(bool, global::UnityEngine.Vector3) littleFarPosition = GetLittleFarPosition(npcPosition, targetFixture);
						if (littleFarPosition.Item1)
						{
							float x = littleFarPosition.Item2.x;
							float y = littleFarPosition.Item2.y;
							z = littleFarPosition.Item2.z;
							y2 = y;
							x2 = x;
							item = true;
							goto IL_051f;
						}
						float x3 = npcPosition.x;
						float y3 = npcPosition.y;
						z = npcPosition.z;
						y2 = y3;
						x2 = x3;
						item = false;
					}
					else if (targetFixture.ActionPoints.Any())
					{
						global::UnityEngine.Vector3 position = targetFixture.ActionPoints[index].StartLoc.transform.position;
						ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetFixture.LocatedSiteType);
						if (site != null)
						{
							global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
							if (!global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
							{
								x = position.x,
								y = sitePosition.y,
								z = position.z
							}, out var _, 0.3f, -1))
							{
								float x4 = npcPosition.x;
								float y4 = npcPosition.y;
								z = npcPosition.z;
								y2 = y4;
								x2 = x4;
								item = false;
							}
							else
							{
								float x5 = position.x;
								float y5 = sitePosition.y;
								z = position.z;
								y2 = y5;
								x2 = x5;
								item = true;
							}
						}
						else
						{
							global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"siteType: {targetFixture.LocatedSiteType}に対応するサイトが存在しません");
							float x6 = npcPosition.x;
							float y6 = npcPosition.y;
							z = npcPosition.z;
							y2 = y6;
							x2 = x6;
							item = false;
						}
					}
					else
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "アクションポイントが存在しません,該当の家具を確認してください FixtureId:" + targetFixture.FixtureId);
						float x7 = npcPosition.x;
						float y7 = npcPosition.y;
						z = npcPosition.z;
						y2 = y7;
						x2 = x7;
						item = false;
					}
				}
				else
				{
					(bool, global::UnityEngine.Vector3) littleFarPosition2 = GetLittleFarPosition(npcPosition, targetFixture);
					if (littleFarPosition2.Item1)
					{
						float x8 = littleFarPosition2.Item2.x;
						float y8 = littleFarPosition2.Item2.y;
						z = littleFarPosition2.Item2.z;
						y2 = y8;
						x2 = x8;
						item = true;
						goto IL_051f;
					}
					item = false;
					x2 = 0f;
					y2 = 0f;
					z = 0f;
				}
			}
			else
			{
				item = false;
				x2 = 0f;
				y2 = 0f;
				z = 0f;
			}
			IL_051f:
			(bool, global::UnityEngine.Vector3) result = default;
			result = (item, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			});
			return result;
		}

		private static (bool isSuccess, global::UnityEngine.Vector3 position) GetLittleFarPosition(global::UnityEngine.Vector3 position, FixtureController targetFixture, int searchRange = 2)
		{
			global::Sekai.MysekaiSiteType locatedSiteType = targetFixture.LocatedSiteType;
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(locatedSiteType);
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			global::UnityEngine.Vector3 currentSiteOffset = new global::UnityEngine.Vector3
			{
				x = positionX,
				y = positionY,
				z = positionZ
			};
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			int x = global::UnityEngine.Vector3Int.one.x;
			int z = global::UnityEngine.Vector3Int.one.z;
			GridBound boundingBox = targetFixture.BoundingBox;
			GridBound boundingBox2 = targetFixture.BoundingBox;
			GridData gridData = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(locatedSiteType).SiteModel.GetGridData(MysekaiLayoutType.floor);
			global::System.Exception ex2;
			int num3;
			(bool, global::UnityEngine.Vector3) tuple;
			if (gridData != null)
			{
				GridPosition min = gridData.GridBound.Min;
				GridPosition max = gridData.GridBound.Max;
				for (int num = x - searchRange + boundingBox2.Min.X; num < searchRange + boundingBox.Max.X; num++)
				{
					for (int num2 = z - searchRange + boundingBox2.Min.Z; num2 < searchRange + boundingBox.Max.Z; num2++)
					{
						float r;
						float g;
						float b;
						float a;
						if (num >= boundingBox2.Min.X && num <= boundingBox.Max.X && num2 >= boundingBox2.Min.Z && num2 <= boundingBox.Max.Z)
						{
							GridPosition gridPosition = default;
							global::UnityEngine.Vector3 vector = new GridPosition(num, 0, num2).ToFieldPosition().ToVector3();
							r = 1f;
							g = 235f / 255f;
							b = 4f / 255f;
							a = 1f;
						}
						else
						{
							if (num <= max.X && num >= min.X && num2 <= max.Z && num2 >= min.Z)
							{
								GridPosition gridPosition2 = default;
								global::UnityEngine.Vector3 vector2 = new GridPosition(num, 0, num2).ToFieldPosition().ToVector3();
								MysekaiUtility.DrawRay(default, global::UnityEngine.Vector3.up, new global::UnityEngine.Color
								{
									g = 1f,
									a = 1f
								}, 100f);
								GridPosition gridPosition3 = default;
								list.Add(new GridPosition(num, 0, num2));
								continue;
							}
							GridPosition gridPosition4 = default;
							global::UnityEngine.Vector3 vector3 = new GridPosition(num, 0, num2).ToFieldPosition().ToVector3();
							r = 0f;
							g = 1f;
							b = 1f;
							a = 1f;
						}
						MysekaiUtility.DrawRay(default, default, new global::UnityEngine.Color
						{
							r = r,
							g = g,
							b = b,
							a = a
						}, 100f);
					}
				}
				global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridPosition> enumerator = list.OrderBy((GridPosition grid) =>
				{
					float x3 = position.x;
					float y2 = position.y;
					float z3 = position.z;
					global::UnityEngine.Vector3 vector6 = grid.ToFieldPosition().ToVector3();
					float x4 = currentSiteOffset.x;
					float y3 = currentSiteOffset.y;
					float z4 = currentSiteOffset.z;
					return (float)global::System.Math.Sqrt((z3 - (vector6.z + z4)) * (z3 - (vector6.z + z4)) + ((x3 - (vector6.x + x4)) * (x3 - (vector6.x + x4)) + (y2 - (vector6.y + y3)) * (y2 - (vector6.y + y3))));
				}).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GridPosition current = enumerator.Current;
						global::UnityEngine.Vector3 vector4 = current.ToFieldPosition().ToVector3();
						float x2 = currentSiteOffset.x;
						float y = currentSiteOffset.y;
						float z2 = currentSiteOffset.z;
						if (!global::UnityEngine.AI.NavMesh.SamplePosition(maxDistance: global::Sekai.ClientConfig.Mysekai.CharacterFixtureMoveOffset, sourcePosition: new global::UnityEngine.Vector3
						{
							x = vector4.x + x2 + 0.125f,
							y = vector4.y + y + 0f,
							z = vector4.z + z2 + 0.125f
						}, hit: out var hit, areaMask: -1))
						{
							continue;
						}
						global::UnityEngine.Vector3 vector5 = current.ToFieldPosition().ToVector3();
						MysekaiUtility.DrawRay(default, global::UnityEngine.Vector3.up, new global::UnityEngine.Color
						{
							r = 1f,
							b = 1f,
							a = 1f
						}, 100f);
						global::UnityEngine.Vector3 position2 = ((global::UnityEngine.AI.NavMeshHit)hit).position;
						tuple = default;
						tuple = (true, position2);
						goto IL_0840;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator != null)
					{
						tuple = default;
						num3 = 0;
						goto IL_08d5;
					}
					tuple = default;
					num3 = 0;
					goto IL_08e4;
				}
				if (enumerator != null)
				{
					tuple = default;
					num3 = 14;
					ex2 = null;
				}
				else
				{
					tuple = default;
					num3 = 14;
					ex2 = null;
					goto IL_08e4;
				}
				IL_08d5:
				enumerator.Dispose();
				goto IL_08e4;
				IL_0840:
				if (enumerator != null)
				{
					ex2 = null;
					num3 = 13;
					goto IL_08d5;
				}
				ex2 = null;
				num3 = 13;
				goto IL_08e4;
			}
			IL_0980:
			global::UnityEngine.Vector3 item = position;
			tuple = default;
			tuple = (false, item);
			return tuple;
			IL_08e4:
			if (ex2 == null)
			{
				if (num3 == 14)
				{
					item = position;
					tuple = default;
					tuple = (false, item);
				}
				else if (num3 != 13)
				{
					goto IL_0980;
				}
				return tuple;
			}
			throw ex2;
		}

		public static global::UnityEngine.Vector3 DecideGeneralTalkDestination(INPCAvatarAIModel aiModel, ITalkCharacter character)
		{
			(bool, global::UnityEngine.Vector3) nearOtherCharacterPosition = GetNearOtherCharacterPosition(aiModel, character.Position);
			float z;
			float y2;
			float x2;
			if (!nearOtherCharacterPosition.Item1)
			{
				global::UnityEngine.Vector3 randomPosition = GetRandomPosition(aiModel, character);
				float x = randomPosition.x;
				float y = randomPosition.y;
				z = randomPosition.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float x3 = nearOtherCharacterPosition.Item2.x;
				float y3 = nearOtherCharacterPosition.Item2.y;
				z = nearOtherCharacterPosition.Item2.z;
				y2 = y3;
				x2 = x3;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private static (bool isSucceed, global::UnityEngine.Vector3 position) GetNearOtherCharacterPosition(INPCAvatarAIModel aiModel, global::UnityEngine.Vector3 position)
		{
			NPCAvatarPresenter[] array = (from npc in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) =>
				{
					INPCAvatarAIModel iNPCAvatarAIModel = aiModel;
					return npc.CharacterUnitId != iNPCAvatarAIModel.CharacterUnitId;
				})
				where IsActiveNpcForDestination(npc)
				where npc.CurrentSiteType == aiModel.CurrentSiteType
				select npc).ToArray();
			bool item;
			global::UnityEngine.Vector3 item2;
			if (array.Any())
			{
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> nonOverlappingNpcPositions = GetNonOverlappingNpcPositions(aiModel.CharacterUnitId, array, array.Select((NPCAvatarPresenter npc) => npc.NavMeshAgent.destination).ToArray());
				if (nonOverlappingNpcPositions == null)
				{
					item = false;
					item2 = position;
				}
				else if (!nonOverlappingNpcPositions.Any())
				{
					item = false;
					item2 = position;
				}
				else
				{
					item2 = nonOverlappingNpcPositions.RandomPick();
					item = true;
				}
			}
			else
			{
				item = false;
				item2 = position;
			}
			(bool, global::UnityEngine.Vector3) tuple = default;
			return (isSucceed: item, position: item2);
		}

		private static bool IsActiveNpcForDestination(NPCAvatarPresenter npc)
		{
			NPCHFSMController hFSMController = npc.HFSMController;
			if (hFSMController != null)
			{
				if (hFSMController.CurrentPhase == HFSMPhase.Inactive)
				{
					return false;
				}
				if (npc.NavMeshAgent == null)
				{
					return false;
				}
				return npc.NavMeshAgent.isActiveAndEnabled;
			}
			return false;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetNonOverlappingNpcPositions(int mainCharacterUnitId, NPCAvatarPresenter[] npcs, global::UnityEngine.Vector3[] destinations)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(mainCharacterUnitId);
			if (nPCAvatarPresenter != null)
			{
				if (npcs.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int num2 = destinations.Length;
						if (num2 < 1)
						{
							list.AddRange(GetNearbyNavigablePositions(nPCAvatarPresenter, npcs[(nint)num]));
						}
						else
						{
							long num3 = 0L;
							uint num4 = (uint)num2;
							while (true)
							{
								if (num != num3)
								{
									if ((uint)num >= num4)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if ((uint)num3 >= num4)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									float x = destinations[(nint)num].x;
									float y = destinations[(nint)num].y;
									float z = destinations[(nint)num].z;
									float x2 = destinations[(nint)num3].x;
									float y2 = destinations[(nint)num3].y;
									float z2 = destinations[(nint)num3].z;
									if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) < 1f)
									{
										break;
									}
								}
								int num5 = destinations.Length;
								if (num3 + 1L >= num5)
								{
									list.AddRange(GetNearbyNavigablePositions(nPCAvatarPresenter, npcs[(nint)num]));
									break;
								}
								num3++;
								num4 = (uint)num5;
							}
						}
						if (num + 1L >= npcs.Length)
						{
							break;
						}
						num++;
					}
					return FilterValidNpcPositions(list, npcs);
				}
				return FilterValidNpcPositions(list, npcs);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"mainCharacterUnitId: {mainCharacterUnitId}に対応するNPCが存在しません");
			return null;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> FilterValidNpcPositions(global::System.Collections.Generic.List<global::UnityEngine.Vector3> positions, NPCAvatarPresenter[] npcs)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (positions.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Vector3 item = positions[num];
					if (npcs.Length < 1)
					{
						list.Add(item);
					}
					else
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							NPCAvatarPresenter nPCAvatarPresenter = npcs[(nint)num2];
							global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
							if ((float)global::System.Math.Sqrt((item.z - position.z) * (item.z - position.z) + ((item.x - position.x) * (item.x - position.x) + (item.y - position.y) * (item.y - position.y))) < 0.7f)
							{
								break;
							}
							NPCAvatarAITalkData talkData = nPCAvatarPresenter.TalkData;
							global::UnityEngine.Vector3? vector;
							bool flag;
							if (talkData != null)
							{
								global::UnityEngine.Vector3 targetPosition = talkData.TargetPosition;
								vector = null;
								vector = targetPosition;
								flag = vector.HasValue;
							}
							else
							{
								vector = null;
								flag = false;
							}
							if (flag)
							{
								global::UnityEngine.Vector3 value = vector.Value;
								if ((float)global::System.Math.Sqrt((item.z - value.z) * (item.z - value.z) + ((item.x - value.x) * (item.x - value.x) + (item.y - value.y) * (item.y - value.y))) < 0.7f)
								{
									break;
								}
							}
							if (num3 + 1 >= npcs.Length)
							{
								list.Add(item);
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
					}
					if (num + 1 >= positions.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetNearbyNavigablePositions(NPCAvatarPresenter SourceCharacter, NPCAvatarPresenter TargetCharacter)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = global::UnityEngine.Vector3.forward;
			if (1u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = global::UnityEngine.Vector3.back;
			if (2u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = global::UnityEngine.Vector3.left;
			int num = array.Length;
			if (3u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = global::UnityEngine.Vector3.right;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (TargetCharacter == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = array[(nint)num2].x;
					float y = array[(nint)num2].y;
					float z = array[(nint)num2].z;
					float num4 = 0.7f;
					while (true)
					{
						global::UnityEngine.Vector3 position = TargetCharacter.Position;
						if (!HasNPCWithinRange(new global::UnityEngine.Vector3
						{
							x = x * num4 + position.x,
							y = y * num4 + position.y,
							z = z * num4 + position.z
						}, 0.7f) && IsNavigable(SourceCharacter.Position, new global::UnityEngine.Vector3
						{
							x = x * num4 + position.x,
							y = y * num4 + position.y,
							z = z * num4 + position.z
						}))
						{
							list.Add(new global::UnityEngine.Vector3
							{
								x = x * num4 + position.x,
								y = num4 * y + position.y,
								z = num4 * z + position.z
							});
						}
						if (!(num4 + 0.5f <= 2f))
						{
							break;
						}
						num4 += 0.5f;
					}
					int num5 = array.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
				return list;
			}
			return list;
		}

		private static bool HasNPCWithinRange(global::UnityEngine.Vector3 pos, float distance)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					global::UnityEngine.Vector3 position = enumerator.Current.Position;
					if (!((float)global::System.Math.Sqrt((position.z - pos.z) * (position.z - pos.z) + ((position.x - pos.x) * (position.x - pos.x) + (position.y - pos.y) * (position.y - pos.y))) < distance))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private static bool IsNavigable(global::UnityEngine.Vector3 currentPosition, global::UnityEngine.Vector3 targetPosition)
		{
			bool flag = global::UnityEngine.AI.NavMesh.SamplePosition(targetPosition, out var hit, 0f, -1);
			global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
			if (navMeshHit.hit)
			{
				return global::UnityEngine.AI.NavMesh.CalculatePath(path: new global::UnityEngine.AI.NavMeshPath(), sourcePosition: currentPosition, targetPosition: navMeshHit.position, areaMask: -1);
			}
			return false;
		}

		public static NPCAvatarAITalkData CreateAITalkDataByTalkId(INPCAvatarAIModel aiModel, int talkId, ITalkCharacter character, FixtureController targetFixture)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (masterMysekaiCharacterTalk != null)
			{
				if (TryCreateFixtureActionSomeCharacterTalkData(aiModel, masterMysekaiCharacterTalk, targetFixture, character, out var result))
				{
					return result;
				}
				if (TryCreateWaitingWithCommunicationTalkData(masterMysekaiCharacterTalk, targetFixture, character, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(talkId), out var result2))
				{
					return result2;
				}
				if (!TryCreateFixtureActionTalkData(aiModel, masterMysekaiCharacterTalk, targetFixture, character, out var result3))
				{
					return LotteryAndCreateGeneralTalkData(aiModel, character);
				}
				return result3;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"talkId: {talkId}マスタが存在しませんでした, 通常会話を設定します");
			return LotteryAndCreateGeneralTalkData(aiModel, character);
		}

		private static NPCAvatarAITalkData LotteryAndCreateGeneralTalkData(INPCAvatarAIModel aiModel, ITalkCharacter character)
		{
			int num = MysekaiTalkUtility.LotteryGeneralTalkId(character);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
			if (masterMysekaiCharacterTalk != null)
			{
				return CreateGeneralTalkData(aiModel, masterMysekaiCharacterTalk, character);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"generalTalk: {num}マスタが存在しませんでした");
			return null;
		}

		public static bool TryCreateWaitingWithCommunicationTalkData(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterPreAction, out NPCAvatarAITalkData result)
		{
			result = null;
			if (masterPreAction != null)
			{
				if (!masterPreAction.IsWaitWithCommunication)
				{
					return false;
				}
				return TryCreateWaitingWithCommunicationTalkData(masterTalk, targetFixture, character, out result);
			}
			return false;
		}

		public static bool TryCreateWaitingWithCommunicationTalkData(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
		{
			result = null;
			if (targetFixture != null)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> source = from unitID in masterTalk.GetMysekaiGameCharacterUnitGroup().GameCharacterUnitIds
					select global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(unitID) into c
					where c != null
					select c;
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> enumerable = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataFprWhileDoingTalk(masterTalk, targetFixture, character);
				if (enumerable.Equals(null))
				{
					return false;
				}
				if (!enumerable.Any())
				{
					return false;
				}
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = enumerable.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData npc) => character.CharacterUnitId == npc.gameCharacterUnitId);
				global::UnityEngine.Vector3 position = targetFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.position;
				global::UnityEngine.Vector3 sitePosition = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetFixture.LocatedSiteType).SiteModel.SitePosition;
				float z;
				float y2;
				float x2;
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
				{
					x = position.x,
					y = sitePosition.y,
					z = position.z
				}, out var hit, 2f, -1))
				{
					float x = position.x;
					float y = sitePosition.y;
					z = position.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					global::UnityEngine.Vector3 position2 = ((global::UnityEngine.AI.NavMeshHit)hit).position;
					float x3 = position2.x;
					float y3 = position2.y;
					z = position2.z;
					y2 = y3;
					x2 = x3;
				}
				global::UnityEngine.Quaternion rotation = targetFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.rotation;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
				ITalkCharacter talkCharacter = character;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = source.ToList();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = enumerable.ToList();
				if (talkCharacter != null)
				{
					bool flag = talkCharacter is NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				result = NPCAvatarAITalkData.CreateWaitingWithCommunicationTalkData(NPCAvatarAITalkType.CommunicationWhileDoingWait, targetFixture, masterTalk, masterMysekaiCharacterTalkPreActionByTalkId, new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				}, rotation, talkCharacter as NPCAvatarPresenter, npcAvatarPresenters, fixtureNpcActionLocateDataList);
				return true;
			}
			return false;
		}

		private static bool TryCreateFixtureActionSomeCharacterTalkData(INPCAvatarAIModel aiModel, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
		{
			result = null;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline;
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				int mysekaiCharacterTalkFixtureTimelineGroupId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId;
				masterMysekaiCharacterTalkFixtureTimeline = ((mysekaiCharacterTalkFixtureTimelineGroupId != 0) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick() : null);
			}
			else
			{
				masterMysekaiCharacterTalkFixtureTimeline = null;
			}
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(masterTalk.mysekaiGameCharacterUnitGroupId);
			if (mysekaiGameCharacterUnitGroup != null)
			{
				if (masterMysekaiCharacterTalkFixtureTimeline != null)
				{
					if (mysekaiGameCharacterUnitGroup.GameCharacterUnitIds.Count((int id) => id != 0) < 2)
					{
						return false;
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetFixture, mysekaiGameCharacterUnitGroup.id, masterMysekaiCharacterTalkFixtureTimeline);
					if (list == null)
					{
						return false;
					}
					if (list.Count != 0)
					{
						(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position, masterTalk, targetFixture, list.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => character.CharacterUnitId == data.gameCharacterUnitId).index);
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = (from unitId in mysekaiGameCharacterUnitGroup.GameCharacterUnitIds
							where unitId != 0
							select global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(unitId)).ToList();
						ITalkCharacter talkCharacter = character;
						if (talkCharacter != null)
						{
							bool flag = talkCharacter is NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
						}
						result = NPCAvatarAITalkData.CreateCharacterTalkData(NPCAvatarAITalkType.MultipleCharacterFixture, targetFixture, masterTalk, targetPosition.Item2, masterMysekaiCharacterTalkPreActionByTalkId, masterMysekaiCharacterTalkFixtureTimeline, talkCharacter as NPCAvatarPresenter, npcAvatarPresenters, list, isImmediatelyPlayTimeline: false);
						return true;
					}
					result = null;
					return false;
				}
				return false;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"talkId: {masterTalk.id}に対応するMysekaiGameCharacterUnitGroupが存在しません");
			return false;
		}

		private static bool TryCreateFixtureActionTalkData(INPCAvatarAIModel aiModel, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
		{
			bool result2;
			if (targetFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline;
				if (masterMysekaiCharacterTalkPreActionByTalkId != null)
				{
					int mysekaiCharacterTalkFixtureTimelineGroupId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId;
					masterMysekaiCharacterTalkFixtureTimeline = ((mysekaiCharacterTalkFixtureTimelineGroupId != 0) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick() : null);
				}
				else
				{
					masterMysekaiCharacterTalkFixtureTimeline = null;
				}
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(masterTalk.mysekaiGameCharacterUnitGroupId);
				if (masterMysekaiCharacterTalkFixtureTimeline != null)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetFixture, mysekaiGameCharacterUnitGroup.id, masterMysekaiCharacterTalkFixtureTimeline);
					if (list.Count == 0)
					{
						result = null;
						result2 = false;
					}
					else
					{
						(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position, masterTalk, targetFixture, list.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => character.CharacterUnitId == data.gameCharacterUnitId).index);
						ITalkCharacter talkCharacter = character;
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
						ITalkCharacter talkCharacter2 = character;
						if (talkCharacter2 != null)
						{
							bool flag = talkCharacter2 is NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							NPCAvatarPresenter nPCAvatarPresenter = talkCharacter2 as NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
						}
						list2.Add(talkCharacter2 as NPCAvatarPresenter);
						if (talkCharacter != null)
						{
							bool flag2 = talkCharacter is NPCAvatarPresenter;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
							NPCAvatarPresenter nPCAvatarPresenter2 = talkCharacter as NPCAvatarPresenter;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
						}
						float x = targetPosition.Item2.x;
						float y = targetPosition.Item2.y;
						float z = targetPosition.Item2.z;
						result2 = targetPosition.Item1;
						float z2 = z;
						float y2 = y;
						float x2 = x;
						result = NPCAvatarAITalkData.CreateCharacterTalkData(NPCAvatarAITalkType.SingleCharacterFixture, targetFixture, masterTalk, new global::UnityEngine.Vector3
						{
							x = x2,
							y = y2,
							z = z2
						}, masterMysekaiCharacterTalkPreActionByTalkId, masterMysekaiCharacterTalkFixtureTimeline, (NPCAvatarPresenter)talkCharacter, list2, list, isImmediatelyPlayTimeline: false);
					}
				}
				else
				{
					(bool, global::UnityEngine.Vector3) targetPosition2 = GetTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position, masterTalk, targetFixture, 0);
					ITalkCharacter talkCharacter = character;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
					ITalkCharacter talkCharacter3 = character;
					if (talkCharacter3 != null)
					{
						bool flag3 = talkCharacter3 is NPCAvatarPresenter;
						if (!flag3)
						{
							throw new global::System.InvalidCastException();
						}
						NPCAvatarPresenter nPCAvatarPresenter3 = talkCharacter3 as NPCAvatarPresenter;
						if (!flag3)
						{
							throw new global::System.InvalidCastException();
						}
					}
					list2.Add(talkCharacter3 as NPCAvatarPresenter);
					if (talkCharacter != null)
					{
						bool flag4 = talkCharacter is NPCAvatarPresenter;
						if (!flag4)
						{
							throw new global::System.InvalidCastException();
						}
						NPCAvatarPresenter nPCAvatarPresenter4 = talkCharacter as NPCAvatarPresenter;
						if (!flag4)
						{
							throw new global::System.InvalidCastException();
						}
					}
					float x3 = targetPosition2.Item2.x;
					float y3 = targetPosition2.Item2.y;
					float z3 = targetPosition2.Item2.z;
					result2 = targetPosition2.Item1;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = null;
					masterMysekaiCharacterTalkFixtureTimeline = null;
					float z2 = z3;
					float y2 = y3;
					float x2 = x3;
					result = NPCAvatarAITalkData.CreateCharacterTalkData(NPCAvatarAITalkType.SingleCharacterFixture, targetFixture, masterTalk, new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					}, masterMysekaiCharacterTalkPreActionByTalkId, masterMysekaiCharacterTalkFixtureTimeline, (NPCAvatarPresenter)talkCharacter, list2, list, isImmediatelyPlayTimeline: false);
				}
			}
			else
			{
				result = null;
				result2 = false;
			}
			return result2;
		}

		public static NPCAvatarAITalkData CreateGeneralTalkData(INPCAvatarAIModel aiModel, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, ITalkCharacter character)
		{
			(bool, global::UnityEngine.Vector3) nearOtherCharacterPosition = GetNearOtherCharacterPosition(aiModel, character.Position);
			float z;
			float y2;
			float x2;
			if (!nearOtherCharacterPosition.Item1)
			{
				global::UnityEngine.Vector3 randomPosition = GetRandomPosition(aiModel, character);
				float x = randomPosition.x;
				float y = randomPosition.y;
				z = randomPosition.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float x3 = nearOtherCharacterPosition.Item2.x;
				float y3 = nearOtherCharacterPosition.Item2.y;
				z = nearOtherCharacterPosition.Item2.z;
				y2 = y3;
				x2 = x3;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (!(character is NPCAvatarPresenter))
			{
				throw new global::System.InvalidCastException();
			}
			NPCAvatarPresenter nPCAvatarPresenter = character as NPCAvatarPresenter;
			list.Add(nPCAvatarPresenter);
			return NPCAvatarAITalkData.CreateCharacterGeneralTalkData(NPCAvatarAITalkType.Common, masterTalk, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			}, masterMysekaiCharacterTalkPreActionByTalkId, nPCAvatarPresenter, list);
		}

		public static NPCAvatarAITalkData CreateSomeCharacterFixtureTimelineAITalkData(int characterUnitId, FixtureController targetFixture, int actionPointIndex, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, ITalkPreAction masterPreAction, NPCAvatarPresenter mainNpcAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk talk, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			int mysekaiCharacterTalkFixtureTimelineGroupId = masterPreAction.MysekaiCharacterTalkFixtureTimelineGroupId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick();
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetFixture.LocatedSiteType) != null)
			{
				global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).Position;
				if (mainNpcAvatarPresenter.TalkData == null)
				{
					return null;
				}
				(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(position, masterTalk, mainNpcAvatarPresenter.TalkData.TargetFixture, actionPointIndex);
				if (!targetPosition.Item1)
				{
					return null;
				}
				return NPCAvatarAITalkData.CreateSomeCharacterFixtureActionTalkData(locatorRotation: targetFixture.ActionPoints[actionPointIndex].StartLoc.transform.rotation, NpcAvatarAITalkType: NPCAvatarAITalkType.MultipleCharacterFixture, fixtureController: targetFixture, masterMysekaiCharacterTalk: masterTalk, targetPosition: targetPosition.Item2, preAction: masterPreAction, masterMysekaiCharacterTalkFixtureTimeline: masterMysekaiCharacterTalkFixtureTimeline, mainNpcAvatarPresenter: mainNpcAvatarPresenter, npcAvatarPresenters: npcAvatarPresenters, talk: talk, fixtureNpcActionLocateDataList: fixtureNpcActionLocateDataList);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"siteType: {targetFixture.LocatedSiteType}に対応するサイトが存在しません");
			return null;
		}

		public static NPCAvatarAITalkData CreateFixtureAITalkData(INPCAvatarAIModel aiModel, FixtureController targetFixture, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterPreAction, ITalkCharacter character, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool isImmediatelyPlayTimeline)
		{
			int mysekaiCharacterTalkFixtureTimelineGroupId = masterPreAction.mysekaiCharacterTalkFixtureTimelineGroupId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick();
			if (targetFixture.ActionPoints.Count != 0)
			{
				(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position, masterTalk, targetFixture, fixtureNpcActionLocateDataList.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => character.CharacterUnitId == data.gameCharacterUnitId).index);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = (from unitId in masterTalk.GetMysekaiGameCharacterUnitGroup().GameCharacterUnitIds
					where unitId != 0
					select global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(unitId)).ToList();
				int count = list.Count;
				ITalkCharacter talkCharacter = character;
				if (talkCharacter != null)
				{
					bool flag = talkCharacter is NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return NPCAvatarAITalkData.CreateCharacterTalkData((count >= 2) ? NPCAvatarAITalkType.MultipleCharacterFixture : NPCAvatarAITalkType.SingleCharacterFixture, targetFixture, masterTalk, targetPosition.Item2, masterPreAction, masterMysekaiCharacterTalkFixtureTimeline, talkCharacter as NPCAvatarPresenter, list, fixtureNpcActionLocateDataList, isImmediatelyPlayTimeline);
			}
			return CreateGeneralTalkData(aiModel, masterTalk, character);
		}

		public static NPCAvatarAITalkData CreateAITalkData(INPCAvatarAIModel aiModel, ITalkCharacter character, int fixtureCommonActionWeight)
		{
			int num = MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(character);
			if (num == 0)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(aiModel.DefaultTutorialTalkId);
					(bool, global::UnityEngine.Vector3) nearOtherCharacterPosition = GetNearOtherCharacterPosition(aiModel, character.Position);
					float z;
					float y2;
					float x2;
					if (!nearOtherCharacterPosition.Item1)
					{
						global::UnityEngine.Vector3 randomPosition = GetRandomPosition(aiModel, character);
						float x = randomPosition.x;
						float y = randomPosition.y;
						z = randomPosition.z;
						y2 = y;
						x2 = x;
					}
					else
					{
						float x3 = nearOtherCharacterPosition.Item2.x;
						float y3 = nearOtherCharacterPosition.Item2.y;
						z = nearOtherCharacterPosition.Item2.z;
						y2 = y3;
						x2 = x3;
					}
					return NPCAvatarAITalkData.CreateTutorialFreeWalkData(character, new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z
					}, masterMysekaiTutorialCharacterTalk);
				}
				num = MysekaiTalkUtility.LotteryReadTalkId(character);
				if (num != 0)
				{
					return CreateAITalkDataByTalkId(aiModel, num, character, MysekaiTalkUtility.GetRandomCharacterTalkFixture(num, character));
				}
				num = MysekaiTalkUtility.LotteryGeneralTalkId(character);
			}
			return CreateAITalkDataByTalkId(aiModel, num, character, MysekaiTalkUtility.GetRandomCharacterTalkFixture(num, character));
		}

		public static (bool isSuccess, NPCAvatarAITalkData data) CreateCommonFixtureActionAITalkData(INPCAvatarAIModel aiModel, ITalkCharacter character)
		{
			bool item;
			NPCAvatarAITalkData item2;
			if (character != null)
			{
				int id = ((!MysekaiTutorialManager.IsTutorial) ? MysekaiTalkUtility.LotteryGeneralTalkId(character) : aiModel.DefaultTutorialTalkId);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id);
				if (masterMysekaiCharacterTalk == null)
				{
					item = false;
					item2 = null;
				}
				else
				{
					FixtureController targetFixture = MysekaiTalkUtility.GetTargetCharacterTalkFixture(masterMysekaiCharacterTalk.id, character);
					if (targetFixture == null)
					{
						item = false;
						item2 = null;
					}
					else
					{
						global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> source = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(character.CharacterUnitId).Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon common) =>
						{
							int[] array = (from fixtureGroup in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(common.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId)
								select fixtureGroup.mysekaiFixtureId).ToArray();
							int num = array.Length;
							if (num < 1)
							{
								return num > 0;
							}
							bool result = num > 0;
							long num2 = 0L;
							int num3 = 0;
							while (true)
							{
								if ((uint)num3 >= (uint)num)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								FixtureController fixtureController = targetFixture;
								if (fixtureController == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (array[(nint)num2] == fixtureController.FixtureId)
								{
									return result;
								}
								num = array.Length;
								if (num3 + 1 >= num)
								{
									break;
								}
								int num4 = num3 + 1;
								ulong num5 = (uint)(num3 + 1);
								result = num3 + 1 < num;
								num2 = (long)num5;
								num3 = num4;
							}
							return num3 + 1 < num;
						});
						if (!source.Any())
						{
							item = false;
							item2 = null;
						}
						else
						{
							aiModel.SetTweetId(source.RandomPick().id);
							(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position, masterMysekaiCharacterTalk, targetFixture, 0);
							FixtureController targetFixture2 = targetFixture;
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
							if (!(character is NPCAvatarPresenter))
							{
								throw new global::System.InvalidCastException();
							}
							NPCAvatarPresenter nPCAvatarPresenter = character as NPCAvatarPresenter;
							list.Add(nPCAvatarPresenter);
							item2 = NPCAvatarAITalkData.CreateCharacterFixtureCommonTalkData(NPCAvatarAITalkType.CommonFixture, masterMysekaiCharacterTalk, targetFixture2, targetPosition.Item2, nPCAvatarPresenter, list);
							item = true;
						}
					}
				}
			}
			else
			{
				item = false;
				item2 = null;
			}
			(bool, NPCAvatarAITalkData) tuple = default;
			return (isSuccess: item, data: item2);
		}

		public static NPCAvatarAITalkData CreateGreetingTalkData(ITalkCharacter talkCharacter)
		{
			int num = MysekaiTalkUtility.LotteryGeneralTalkId(talkCharacter);
			if (num != 0)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
				if (talkCharacter != null)
				{
					bool flag = talkCharacter is NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return NPCAvatarAITalkData.CreateGreetingTalkData(masterMysekaiCharacterTalk, talkCharacter as NPCAvatarPresenter);
			}
			return null;
		}

		public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = MysekaiTalkUtility.LotteryMasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction(talkCharacter);
			if (masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction == null)
			{
				return null;
			}
			FixtureController targetNoTalkFixture = MysekaiTalkUtility.GetTargetNoTalkFixture(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction, talkCharacter);
			if (targetNoTalkFixture == null)
			{
				return null;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.mysekaiCharacterTalkFixtureTimelineGroupId).FirstOrDefault();
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup masterMysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroups().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup group) =>
			{
				ITalkCharacter talkCharacter3 = talkCharacter;
				return group.gameCharacterUnitId1 == talkCharacter3.CharacterUnitId;
			});
			if (masterMysekaiGameCharacterUnitGroup == null)
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetNoTalkFixture, masterMysekaiGameCharacterUnitGroup.id, masterTimeline);
			if (list != null)
			{
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = list.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => talkCharacter.CharacterUnitId == data.gameCharacterUnitId);
				global::UnityEngine.Vector3 position = targetNoTalkFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.position;
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetNoTalkFixture.LocatedSiteType);
				if (site != null)
				{
					global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
					global::UnityEngine.Quaternion rotation = targetNoTalkFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.rotation;
					int mysekaiCharacterTalkFixtureTimelineGroupId = masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.mysekaiCharacterTalkFixtureTimelineGroupId;
					global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).ToArray();
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>();
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = array[(nint)num];
							if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkActionPoint(masterMysekaiCharacterTalkFixtureTimeline.mysekaiCharacterTalkActionPointId) != null)
							{
								if (targetNoTalkFixture.IsPlayableActionPoints(fixtureNpcActionLocateData.index))
								{
									list2.Add(masterMysekaiCharacterTalkFixtureTimeline);
								}
							}
							else
							{
								global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"FixtureTimelinesに設定されているActionPointが見つかりませんでした fixtureTimelineId:{masterMysekaiCharacterTalkFixtureTimeline.id}");
							}
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					if (list2.Count == 0)
					{
						return null;
					}
					global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimelineId = list2.RandomPick();
					ITalkCharacter talkCharacter2 = talkCharacter;
					if (talkCharacter2 != null)
					{
						bool flag = talkCharacter2 is NPCAvatarPresenter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						NPCAvatarPresenter nPCAvatarPresenter = talkCharacter2 as NPCAvatarPresenter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					return NPCAvatarAITalkData.CreateNoneTalkData(NPCAvatarAITalkType.NoneTalk, targetNoTalkFixture, targetFixtureTimelineId, masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction, new global::UnityEngine.Vector3
					{
						x = position.x,
						y = sitePosition.y,
						z = position.z
					}, rotation, talkCharacter2 as NPCAvatarPresenter, list);
				}
				global::CP.LogUtility.LogError($"siteが見つかりませんでした, fixtureId:{targetNoTalkFixture.FixtureId}");
				return null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Concat("会話なしモーションの会話データを作成しようとしましたが、locatorデータの取得ができなかったため失敗しました fixture:", targetNoTalkFixture.Name, ", character_id:", talkCharacter.Name));
			return null;
		}

		public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter, int fixtureId)
		{
			int id = (from noneTalkAction in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction noneTalkAction) =>
				{
					ITalkCharacter talkCharacter3 = talkCharacter;
					return noneTalkAction.gameCharacterUnitId == talkCharacter3.CharacterUnitId;
				})
				where noneTalkAction.mysekaiFixtureId == fixtureId
				select noneTalkAction).RandomPick().id;
			if (id != 0)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction mysekaiCharacterTalkNoTalkMysekaiFixtureAction = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkNoTalkMysekaiFixtureAction(id);
				ITalkCharacter talkCharacter2 = talkCharacter;
				if (mysekaiCharacterTalkNoTalkMysekaiFixtureAction != null)
				{
					return CreateNoneTalkData(talkCharacter2, mysekaiCharacterTalkNoTalkMysekaiFixtureAction);
				}
				global::CP.LogUtility.LogError($"{talkCharacter2.CharacterUnitId}の会話なしモーションを取得するために talkMotionWithoutRelatedTalkId: {id}を検索しましたが存在しませんでした");
			}
			return null;
		}

		public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
		{
			FixtureController targetNoTalkFixture = MysekaiTalkUtility.GetTargetNoTalkFixture(actionData, talkCharacter);
			if (targetNoTalkFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(actionData.mysekaiCharacterTalkFixtureTimelineGroupId).FirstOrDefault();
				string formatMessage;
				if (masterMysekaiCharacterTalkFixtureTimeline != null)
				{
					global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup masterMysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroups().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup group) =>
					{
						ITalkCharacter talkCharacter3 = talkCharacter;
						return group.gameCharacterUnitId1 == talkCharacter3.CharacterUnitId;
					});
					if (masterMysekaiGameCharacterUnitGroup == null)
					{
						return null;
					}
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetNoTalkFixture, masterMysekaiGameCharacterUnitGroup.id, masterMysekaiCharacterTalkFixtureTimeline);
					global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = list.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => talkCharacter.CharacterUnitId == data.gameCharacterUnitId);
					global::UnityEngine.Vector3 position = targetNoTalkFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.position;
					ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetNoTalkFixture.LocatedSiteType);
					if (site != null)
					{
						global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
						global::UnityEngine.Quaternion rotation = targetNoTalkFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.rotation;
						int mysekaiCharacterTalkFixtureTimelineGroupId = actionData.mysekaiCharacterTalkFixtureTimelineGroupId;
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimelineId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick();
						ITalkCharacter talkCharacter2 = talkCharacter;
						if (talkCharacter2 != null)
						{
							bool flag = talkCharacter2 is NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							NPCAvatarPresenter nPCAvatarPresenter = talkCharacter2 as NPCAvatarPresenter;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
						}
						return NPCAvatarAITalkData.CreateNoneTalkData(NPCAvatarAITalkType.NoneTalk, targetNoTalkFixture, targetFixtureTimelineId, actionData, new global::UnityEngine.Vector3
						{
							x = position.x,
							y = sitePosition.y,
							z = position.z
						}, rotation, talkCharacter2 as NPCAvatarPresenter, list);
					}
					formatMessage = $"siteが見つかりませんでした, fixtureId:{targetNoTalkFixture.FixtureId}";
				}
				else
				{
					formatMessage = $"{talkCharacter.CharacterUnitId}の会話なしモーションを取得するために fixtureTimelineGroupId: {actionData.mysekaiCharacterTalkFixtureTimelineGroupId}を検索しましたが存在しませんでした";
				}
				global::CP.LogUtility.LogError(formatMessage);
			}
			else
			{
				global::CP.LogUtility.LogError("会話無しアクションを行う為の家具が見つかりませんでした");
			}
			return null;
		}

		public static NPCAvatarAITalkData CreateTutorialWaitingTalkData(ITalkCharacter character, int tutorialTalkId, NPCActionStateType nextType = NPCActionStateType.Idle, global::System.Action onOverwriteTalk = null, bool restoreRotate = true)
		{
			return NPCAvatarAITalkData.CreateTutorialWaitingTalkData(tutorialTalk: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(tutorialTalkId), position: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId).Position, character: character, tutorial: NPCAvatarAITalkType.TutorialWaiting, nextActionStateType: nextType, onOverwiteTalk: onOverwriteTalk, restoreRotate: restoreRotate);
		}

		public static NPCAvatarAITalkData CreateAfterEditTalkData(ITalkCharacter character, global::UnityEngine.Vector3 characterPosition)
		{
			return NPCAvatarAITalkData.CreateAfterEditTalkData(character, characterPosition);
		}

		public static NPCAvatarAITalkData CreateHighPriorityTalkData(INPCAvatarAIModel aiModel, NPCAvatarPresenter mainCharacter, global::Sekai.ApiData.MasterMysekaiCharacterTalk highPriorityTalk, FixtureController targetFixture)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(highPriorityTalk.id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterTimeline;
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				int mysekaiCharacterTalkFixtureTimelineGroupId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId;
				masterTimeline = ((mysekaiCharacterTalkFixtureTimelineGroupId != 0) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(mysekaiCharacterTalkFixtureTimelineGroupId).RandomPick() : null);
			}
			else
			{
				masterTimeline = null;
			}
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(highPriorityTalk.mysekaiGameCharacterUnitGroupId);
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(aiModel.CharacterUnitId).Position;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetFixture, mysekaiGameCharacterUnitGroup.id, masterTimeline);
			int index;
			if (list != null)
			{
				if (list.All((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => mainCharacter.CharacterUnitId != data.gameCharacterUnitId))
				{
					return null;
				}
				index = list.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => mainCharacter.CharacterUnitId == data.gameCharacterUnitId).index;
			}
			else
			{
				index = 0;
			}
			(bool, global::UnityEngine.Vector3) targetPosition = GetTargetPosition(position, highPriorityTalk, targetFixture, index);
			if (!targetPosition.Item1)
			{
				return null;
			}
			return NPCAvatarAITalkData.CreateHighPriorityTalkData(mainCharacter, targetPosition.Item2, highPriorityTalk, targetFixture);
		}

		public static NPCAvatarAITalkData CreateTutorialFreeWalkTalkData(NPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter, global::Sekai.ApiData.MasterMysekaiTutorialTalk tutorialTalk)
		{
			(bool, global::UnityEngine.Vector3) nearOtherCharacterPosition = GetNearOtherCharacterPosition(npcAvatarAIModel, talkCharacter.Position);
			float z;
			float y2;
			float x2;
			if (!nearOtherCharacterPosition.Item1)
			{
				global::UnityEngine.Vector3 randomPosition = GetRandomPosition(npcAvatarAIModel, talkCharacter);
				float x = randomPosition.x;
				float y = randomPosition.y;
				z = randomPosition.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float x3 = nearOtherCharacterPosition.Item2.x;
				float y3 = nearOtherCharacterPosition.Item2.y;
				z = nearOtherCharacterPosition.Item2.z;
				y2 = y3;
				x2 = x3;
			}
			return NPCAvatarAITalkData.CreateTutorialFreeWalkData(talkCharacter, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			}, tutorialTalk);
		}

		public static NPCAvatarAITalkData CreateRandomWalkBackTalkData(NPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter)
		{
			(bool, global::UnityEngine.Vector3) nearOtherCharacterPosition = GetNearOtherCharacterPosition(npcAvatarAIModel, talkCharacter.Position);
			float z;
			float y2;
			float x2;
			if (!nearOtherCharacterPosition.Item1)
			{
				global::UnityEngine.Vector3 randomPosition = GetRandomPosition(npcAvatarAIModel, talkCharacter);
				float x = randomPosition.x;
				float y = randomPosition.y;
				z = randomPosition.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float x3 = nearOtherCharacterPosition.Item2.x;
				float y3 = nearOtherCharacterPosition.Item2.y;
				z = nearOtherCharacterPosition.Item2.z;
				y2 = y3;
				x2 = x3;
			}
			return NPCAvatarAITalkData.CreateRandomWalkTalkData(talkCharacter, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			});
		}

		private static global::UnityEngine.Vector3 GetRandomPosition(INPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter)
		{
			NPCRandomMoveRange randomMoveDistance = talkCharacter.GetRandomMoveDistance();
			return global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(npcAvatarAIModel.CurrentSiteType).SiteModel.GetRandomNotPlacedFloorPosition(talkCharacter.Position, talkCharacter.CurrentSiteType, randomMoveDistance.MinDistance, randomMoveDistance.MaxDistance);
		}

		public static NPCAvatarAITalkData CreateEntrySiteTalkData(ITalkCharacter talkCharacter)
		{
			return NPCAvatarAITalkData.CreateEntrySiteTalkData(talkCharacter);
		}
	}
}
