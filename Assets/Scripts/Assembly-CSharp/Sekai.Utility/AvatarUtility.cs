using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Constraint;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Avatar;
using Sekai.Core.VirtualLive;
using Sekai.Multiplay;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Utility
{
	public static class AvatarUtility
	{
		public static global::UnityEngine.GameObject CreateRenderAvatar(string bundleName, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName(bundleName), "audience"), parent);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> LoadOrDownloadAvatarObject(string bundleName, global::UnityEngine.Transform parent, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject original = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName(bundleName), "audience");
			return token.IsCancellationRequested ? null : UnityEngine.Object.Instantiate(original, parent);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Avatar.RenderAudienceAvatar> CreateRenderAudienceAvatarAsync(global::Sekai.Avatar.AvatarData data, global::UnityEngine.Transform parent, int layer, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject gameObject = await LoadOrDownloadAvatarObject("default", parent, token);
			global::Sekai.Avatar.RenderAudienceAvatar avatar = gameObject.AddComponent<global::Sekai.Avatar.RenderAudienceAvatar>();
			avatar.Setup(parent);
			global::CP.GameObjectUtility.ChangeLayer(gameObject, layer, includeChildren: true);
			global::Sekai.Avatar.RenderAudienceAvatar result;
			if (!(avatar == null))
			{
				await avatar.UpdateAvatarAsync(data, layer);
				if (!token.IsCancellationRequested)
				{
					result = avatar;
					return result;
				}
			}
			result = null;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Avatar.AudienceAvatar> CreateAudienceAvatarAsync(global::Sekai.Avatar.AvatarData data, global::UnityEngine.Transform parent, int layer, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject gameObject = await LoadOrDownloadAvatarObject("default", parent, token);
			global::Sekai.Avatar.AudienceAvatar avatar = gameObject.AddComponent<global::Sekai.Avatar.AudienceAvatar>();
			avatar.Setup(parent, data);
			global::UnityEngine.SkinnedMeshRenderer bodyMeshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			global::UnityEngine.Transform accessoryNode = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face");
			global::CP.GameObjectUtility.ChangeLayer(gameObject, layer, includeChildren: true);
			bodyMeshRenderer.enabled = false;
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) tuple = await CreateAssetAsync(bodyMeshRenderer.bones, accessoryNode, data, token);
			global::UnityEngine.Material item = tuple.Item2;
			global::UnityEngine.Mesh item2 = tuple.Item1;
			global::UnityEngine.Transform[] item3 = tuple.Item3;
			global::UnityEngine.Mesh sharedMesh = item2;
			global::UnityEngine.Material sharedMaterial = item;
			bodyMeshRenderer.enabled = true;
			global::Sekai.Avatar.AudienceAvatar result;
			if (!token.IsCancellationRequested)
			{
				bodyMeshRenderer.sharedMaterial = sharedMaterial;
				bodyMeshRenderer.sharedMesh = sharedMesh;
				bodyMeshRenderer.bones = item3;
				result = avatar;
			}
			else
			{
				result = null;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.PlayerAvatar> CreateMysekaiPlayerAvatarAsync(global::Sekai.Avatar.AvatarData data, global::UnityEngine.Transform parent, int layer, string userId, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject avatarObject = await LoadOrDownloadAvatarObject("default", parent, token);
			avatarObject.gameObject.SetActive(value: false);
			global::Sekai.Mysekai.PlayerAvatar result;
			if (!token.IsCancellationRequested)
			{
				global::Sekai.Mysekai.PlayerAvatar avatar = avatarObject.AddComponent<global::Sekai.Mysekai.PlayerAvatar>();
				avatar.Setup(parent, data, userId);
				global::UnityEngine.SkinnedMeshRenderer bodyMeshRenderer = avatarObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				global::UnityEngine.Transform accessoryNode = avatarObject.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face");
				global::CP.GameObjectUtility.ChangeLayer(avatarObject, layer, includeChildren: true);
				bodyMeshRenderer.enabled = false;
				(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) tuple = await CreateMysekaiAssetAsync(bodyMeshRenderer.bones, accessoryNode, data, token);
				global::UnityEngine.Material item = tuple.Item2;
				global::UnityEngine.Mesh item2 = tuple.Item1;
				global::UnityEngine.Transform[] item3 = tuple.Item3;
				global::UnityEngine.Mesh sharedMesh = item2;
				global::UnityEngine.Material sharedMaterial = item;
				if (!token.IsCancellationRequested)
				{
					bodyMeshRenderer.sharedMaterial = sharedMaterial;
					avatarObject.gameObject.SetActive(value: true);
					bodyMeshRenderer.enabled = true;
					bodyMeshRenderer.sharedMesh = sharedMesh;
					bodyMeshRenderer.bones = item3;
					result = avatar;
					return result;
				}
			}
			result = null;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupPlayerAvatarView(global::Sekai.Mysekai.PlayerAvatarView playerView, global::Sekai.Mysekai.MysekaiAudienceAvatarInfo info, global::System.Threading.CancellationToken ct)
		{
			SetupAvatarInfoOnValueChanged(info, playerView);
			await playerView.SetupAsync(global::System.Guid.NewGuid().ToString(), info, ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.PlayerAvatarView> DebugCreateAndSetupPlayerAvatarView(string path, global::UnityEngine.Transform transform, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.Mysekai.PlayerAvatarView playerView = global::CP.GameObjectUtility.Instantiate<global::Sekai.Mysekai.PlayerAvatarView>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(path), transform);
			global::Sekai.Mysekai.MysekaiAudienceAvatarInfo avatarInfo = MysekaiDebugCreateAudienceAvatarInfo();
			SetupAvatarInfoOnValueChanged(avatarInfo, playerView);
			await playerView.SetupAsync(global::System.Guid.NewGuid().ToString(), avatarInfo, ct);
			return playerView;
		}

		public static string GetNPCAvatarPath(int characterUnitId, int categoryId)
		{
			return "mysekai/character/" + global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId);
		}

		public static global::Sekai.Mysekai.NPCAvatarView CreateAndSetupNPCAvatarView(int characterUnitId, int categoryId, global::UnityEngine.Transform parent)
		{
			string nPCAvatarAssetBandleName = global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId);
			string text = "mysekai/character/" + nPCAvatarAssetBandleName;
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(text, nPCAvatarAssetBandleName + ".prefab");
			if (!(gameObject == null))
			{
				global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(gameObject.gameObject, new global::UnityEngine.Vector3
				{
					y = -10000f
				}, parent);
				global::Sekai.Mysekai.MysekaiUniqueID uid = new global::Sekai.Mysekai.MysekaiUniqueID();
				global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = gameObject2.GetComponent<global::Sekai.Mysekai.NPCAvatarView>();
				global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkMotion(characterUnitId);
				if (masterMysekaiCharacterTalkMotion != null)
				{
					nPCAvatarView.Setup(characterUnitId, uid, masterMysekaiCharacterTalkMotion.walkSpeed);
					if (global::UnityEngine.AI.NavMesh.SamplePosition(global::UnityEngine.Vector3.zero, out var hit, 0.1f, -1))
					{
						nPCAvatarView.NavMeshAgent.enabled = false;
						nPCAvatarView.NavMeshAgent.transform.position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
						nPCAvatarView.NavMeshAgent.enabled = true;
					}
					nPCAvatarView.gameObject.SetActive(value: false);
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"{characterUnitId}のモーションデータに合致するマスタ[MasterMysekaiCharacterTalkMotion]が見つかりませんでした");
					nPCAvatarView = null;
				}
				return nPCAvatarView;
			}
			global::CP.LogUtility.LogError("モデルPrefabのロードに失敗しました : path = " + text + "/" + nPCAvatarAssetBandleName + ".prefab");
			throw new global::Sekai.Mysekai.MysekaiCharacterNotFoundException();
		}

		private static global::Sekai.Mysekai.NPCAvatarView CreateNPCAvatarViewInstance(int characterUnitId, int categoryId, global::UnityEngine.Transform parent)
		{
			string nPCAvatarAssetBandleName = global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId);
			string text = "mysekai/character/" + nPCAvatarAssetBandleName;
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(text, nPCAvatarAssetBandleName + ".prefab");
			if (!(gameObject == null))
			{
				return global::CP.GameObjectUtility.Instantiate(gameObject.gameObject, new global::UnityEngine.Vector3
				{
					y = -10000f
				}, parent).GetComponent<global::Sekai.Mysekai.NPCAvatarView>();
			}
			global::CP.LogUtility.LogError("モデルPrefabのロードに失敗しました : path = " + text + "/" + nPCAvatarAssetBandleName + ".prefab");
			throw new global::Sekai.Mysekai.MysekaiCharacterNotFoundException();
		}

		public static void DisposeNPCAvatarAssetBundle(int characterUnitId)
		{
			global::Sekai.AssetBundleUtility.UnloadAssetBundle("mysekai/character/" + global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, 1));
		}

		public static global::Sekai.Mysekai.NPCAvatarView SetupNPCAvatarView(global::Sekai.Mysekai.NPCAvatarView npcAvatarView, global::UnityEngine.Transform parent, int characterUnitId)
		{
			global::Sekai.Mysekai.MysekaiUniqueID uid = new global::Sekai.Mysekai.MysekaiUniqueID();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkMotion(characterUnitId);
			if (masterMysekaiCharacterTalkMotion != null)
			{
				npcAvatarView.Setup(characterUnitId, uid, masterMysekaiCharacterTalkMotion.walkSpeed);
				return npcAvatarView;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"{characterUnitId}のモーションデータに合致するマスタ[MasterMysekaiCharacterTalkMotion]が見つかりませんでした");
			return null;
		}

		public static global::Sekai.Mysekai.MysekaiAudienceAvatarInfo CreateAudienceAvatarInfo(Sekai.Mysekai.Multi.RoomBase room, global::CP.Realtime.NetworkView networkView)
		{
			global::Sekai.Mysekai.MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = new global::Sekai.Mysekai.MysekaiAudienceAvatarInfo();
			global::CP.Realtime.Player player = room.GetPlayer(networkView.OwnerUserId);
			mysekaiAudienceAvatarInfo.AvatarData = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Avatar.AvatarData>.Create(new global::Sekai.Avatar.AvatarData(room.GetAvatarInfo(player)));
			mysekaiAudienceAvatarInfo.AvatarMotion = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MasterAvatarMotion>.Create(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion);
			mysekaiAudienceAvatarInfo.AnimationSpeed = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			mysekaiAudienceAvatarInfo.PlayerStatusIconType = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType>.Create((Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType)player.Property.Get("PLAYER_STATUS_ICON_TYPE", 0));
			mysekaiAudienceAvatarInfo.AnimationSpeed = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			mysekaiAudienceAvatarInfo.Alpha = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			mysekaiAudienceAvatarInfo.PlayerStatusIconType = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType>.Create((Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType)player.Property.Get("PLAYER_STATUS_ICON_TYPE", 0));
			mysekaiAudienceAvatarInfo.Place = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType>.Create((global::Sekai.MysekaiSiteType)player.Property.Get("PLACE", 0));
			mysekaiAudienceAvatarInfo.Setup(networkView, player);
			return mysekaiAudienceAvatarInfo;
		}

		public static global::Sekai.Mysekai.MysekaiAudienceAvatarInfo DebugCreateMysekaiAudienceAvatarInfo()
		{
			global::Sekai.Multiplay.VirtualLiveAvatarInfoData virtualLiveAvatarInfoData = new global::Sekai.Multiplay.VirtualLiveAvatarInfoData();
			virtualLiveAvatarInfoData.CostumeId = 1;
			virtualLiveAvatarInfoData.SkinColorId = 1;
			virtualLiveAvatarInfoData.AccessoryId = 1;
			virtualLiveAvatarInfoData.CoordinateId = 1;
			virtualLiveAvatarInfoData.PenlightId = 1;
			global::Sekai.Avatar.AvatarData value = new global::Sekai.Avatar.AvatarData(virtualLiveAvatarInfoData);
			global::Sekai.MasterPenlightColorModel masterPenlightColor = new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(1));
			global::Sekai.Mysekai.MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = new global::Sekai.Mysekai.MysekaiAudienceAvatarInfo();
			mysekaiAudienceAvatarInfo.AvatarData = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Avatar.AvatarData>.Create(value);
			mysekaiAudienceAvatarInfo.AvatarMotion = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MasterAvatarMotion>.Create(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion);
			mysekaiAudienceAvatarInfo.AnimationSpeed = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
			mysekaiAudienceAvatarInfo.RightPenlightColor = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData>.Create(new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor, null));
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData2 = default;
			mysekaiAudienceAvatarInfo.LeftPenlightColor = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData>.Create(new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor, null));
			mysekaiAudienceAvatarInfo.Alpha = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			mysekaiAudienceAvatarInfo.DebugSetup();
			return mysekaiAudienceAvatarInfo;
		}

		private static global::Sekai.Mysekai.MysekaiAudienceAvatarInfo MysekaiDebugCreateAudienceAvatarInfo()
		{
			global::Sekai.Multiplay.VirtualLiveAvatarInfoData virtualLiveAvatarInfoData = new global::Sekai.Multiplay.VirtualLiveAvatarInfoData();
			virtualLiveAvatarInfoData.CostumeId = 1;
			virtualLiveAvatarInfoData.SkinColorId = 1;
			virtualLiveAvatarInfoData.AccessoryId = 1;
			virtualLiveAvatarInfoData.CoordinateId = 1;
			virtualLiveAvatarInfoData.PenlightId = 1;
			global::Sekai.Avatar.AvatarData value = new global::Sekai.Avatar.AvatarData(virtualLiveAvatarInfoData);
			global::Sekai.MasterPenlightColorModel masterPenlightColor = new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(1));
			global::Sekai.Mysekai.MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = new global::Sekai.Mysekai.MysekaiAudienceAvatarInfo();
			mysekaiAudienceAvatarInfo.AvatarData = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Avatar.AvatarData>.Create(value);
			mysekaiAudienceAvatarInfo.AvatarMotion = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MasterAvatarMotion>.Create(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion);
			mysekaiAudienceAvatarInfo.AnimationSpeed = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
			mysekaiAudienceAvatarInfo.RightPenlightColor = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData>.Create(new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor, null));
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData2 = default;
			mysekaiAudienceAvatarInfo.LeftPenlightColor = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData>.Create(new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor, null));
			mysekaiAudienceAvatarInfo.Alpha = global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float>.Create(1f);
			mysekaiAudienceAvatarInfo.DebugSetup();
			return mysekaiAudienceAvatarInfo;
		}

		public static void SetupAvatarInfoOnValueChanged(global::Sekai.Avatar.AvatarInfoBase avatarInfo, global::Sekai.Mysekai.PlayerAvatarView playerView)
		{
			avatarInfo.AvatarData.OnValueChanged = (global::Sekai.Avatar.AvatarData x) =>
			{
				playerView.UpdateAvatar(x).Forget();
			};
			avatarInfo.AnimationSpeed.OnValueChanged = playerView.UpdateAnimationSpeed;
			avatarInfo.Alpha.OnValueChanged = playerView.SetAvatarAlpha;
			if (avatarInfo.IsMine)
			{
				avatarInfo.AvatarMotion.OnValueChanged = (global::Sekai.MasterAvatarMotion motion) =>
				{
					playerView.ChangeMotion(motion);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerActionState(motion.id);
				};
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(global::UnityEngine.Mesh mesh, global::UnityEngine.Material material, global::UnityEngine.Transform[] bones)> CreateMysekaiAssetAsync(global::UnityEngine.Transform[] defaultBones, global::UnityEngine.Transform accessoryNode, global::Sekai.Avatar.AvatarData data, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> bones = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			bones.AddRange(defaultBones);
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName("default"), "audience");
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) result;
			global::UnityEngine.SkinnedMeshRenderer avatarMeshRenderer;
			bool accessorySkinning;
			global::UnityEngine.Mesh accessoryMesh;
			global::UnityEngine.Texture accessoryTexture;
			if (token.IsCancellationRequested)
			{
				result = (null, null, null);
			}
			else
			{
				avatarMeshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				if (token.IsCancellationRequested)
				{
					result = (null, null, null);
				}
				else
				{
					accessorySkinning = false;
					global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = data.MasterAvatarCoordinate;
					string text;
					if (masterAvatarCoordinate != null)
					{
						text = masterAvatarCoordinate.accessoryAssetbundleName;
					}
					else
					{
						global::Sekai.MasterAvatarAccessory masterAvatarAccessory = data.MasterAvatarAccessory;
						if (masterAvatarAccessory == null)
						{
							goto IL_06d5;
						}
						text = masterAvatarAccessory.assetbundleName;
					}
					if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text)))
					{
						goto IL_06d5;
					}
					global::UnityEngine.GameObject gameObject2 = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text), text);
					if (!token.IsCancellationRequested)
					{
						global::UnityEngine.GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2);
						global::UnityEngine.MeshFilter componentInChildren = gameObject2.GetComponentInChildren<global::UnityEngine.MeshFilter>();
						global::UnityEngine.SkinnedMeshRenderer componentInChildren2 = gameObject2.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
						accessoryMesh = ((!(componentInChildren != null)) ? componentInChildren2.sharedMesh : componentInChildren.sharedMesh);
						if (componentInChildren2 != null)
						{
							accessorySkinning = true;
							global::UnityEngine.SkinnedMeshRenderer componentInChildren3 = gameObject3.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
							bones.AddRange(componentInChildren3.bones);
							global::UnityEngine.Transform rootBone = componentInChildren3.rootBone;
							rootBone.SetParent(accessoryNode, worldPositionStays: false);
							global::CP.Constraint.RotationConstraint[] componentsInChildren = rootBone.GetComponentsInChildren<global::CP.Constraint.RotationConstraint>();
							if (componentsInChildren.Length >= 1)
							{
								long num = 0L;
								int num2 = 0;
								while (true)
								{
									global::CP.Constraint.RotationConstraint rotationConstraint = componentsInChildren[(nint)num];
									string[] array = rotationConstraint.name.Split('_');
									int num3 = array.Length;
									if (num3 >= 2)
									{
										string targetNode = array[num3 + -2];
										rotationConstraint.sources = defaultBones.ToList().FindAll((global::UnityEngine.Transform x) => x.name == targetNode);
										rotationConstraint.isActive = true;
									}
									if (num2 + 1 >= componentsInChildren.Length)
									{
										break;
									}
									num = (uint)(num2 + 1);
									num2++;
								}
							}
						}
						accessoryTexture = gameObject3.GetComponentInChildren<global::UnityEngine.Renderer>()?.sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
						UnityEngine.Object.Destroy(gameObject3);
						goto IL_06e5;
					}
					result = (null, null, null);
				}
			}
			return result;
			IL_06e5:
			result = (CombineMesh(avatarMeshRenderer, accessoryMesh, accessorySkinning), await CreateMysekaiMaterialAsync(data, accessoryTexture), bones.ToArray());
			return result;
			IL_06d5:
			accessoryMesh = null;
			accessoryTexture = null;
			goto IL_06e5;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Material> CreateMysekaiMaterialAsync(global::Sekai.Avatar.AvatarData data, global::UnityEngine.Texture accessoryTexture)
		{
			global::UnityEngine.Material material = new global::UnityEngine.Material(await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Shader>("mysekai/shader", "Mysekai-Avatar"));
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = data.MasterAvatarCoordinate;
			string bundleName;
			if (masterAvatarCoordinate != null)
			{
				bundleName = masterAvatarCoordinate.costumeAssetbundleName;
			}
			else
			{
				global::Sekai.MasterAvatarCostume masterAvatarCostume = data.MasterAvatarCostume;
				bundleName = ((masterAvatarCostume != null) ? masterAvatarCostume.assetbundleName : "default");
			}
			material.SetTexture(value: await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(bundleName), "skin"), nameID: global::Sekai.ShaderPropertyID.SKIN_TEX_ID);
			global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor = data.MasterAvatarSkinColor;
			global::UnityEngine.Material material2 = material;
			float r;
			float g;
			float b;
			float a;
			if (masterAvatarSkinColor != null)
			{
				r = masterAvatarSkinColor.Color.r;
				g = masterAvatarSkinColor.Color.g;
				b = masterAvatarSkinColor.Color.b;
				a = masterAvatarSkinColor.Color.a;
			}
			else
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			material2.SetColor(global::Sekai.ShaderPropertyID.SKIN_COLOR_ID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			material.SetTexture(global::Sekai.ShaderPropertyID.ACCESSORY_TEX_ID, accessoryTexture);
			material.SetTexture(value: await GetDitherTexture(), nameID: global::Sekai.ShaderPropertyID.DITHER_TEX_ID);
			material.EnableKeyword("_USE_DITHER");
			material.SetInt(global::Sekai.ShaderPropertyID.DITHER_USE_ID, 1);
			global::Sekai.Mysekai.MysekaiMaterialBuilder mysekaiMaterialBuilder = new global::Sekai.Mysekai.MysekaiMaterialBuilder();
			global::UnityEngine.Material material3 = material;
			bool isShaderReplaced = false;
			mysekaiMaterialBuilder.BuildMaterial(material3, ref isShaderReplaced);
			return material;
		}

		private static void WarmUpWhenNotLoaded(global::UnityEngine.ShaderVariantCollection shaderVariantCollection)
		{
			if (!shaderVariantCollection.isWarmedUp)
			{
				shaderVariantCollection.WarmUp();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetDitherTexture()
		{
			UnityEngine.Object obj = await global::UnityEngine.Resources.LoadAsync<global::UnityEngine.Texture2D>("Mysekai/Textures/Character/dither");
			return (obj is null) ? null : (obj as global::UnityEngine.Texture2D);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(global::UnityEngine.Mesh mesh, global::UnityEngine.Material material, global::UnityEngine.Transform[] bones)> CreateAssetAsync(global::UnityEngine.Transform[] defaultBones, global::UnityEngine.Transform accessoryNode, global::Sekai.Avatar.AvatarData data, bool isHasPenlight, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> bones = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			bones.AddRange(defaultBones);
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName("default"), "audience");
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) result;
			global::UnityEngine.SkinnedMeshRenderer avatarMeshRenderer;
			global::UnityEngine.Texture2D skinTexture;
			global::UnityEngine.Mesh accessoryMesh;
			bool accessorySkinning;
			global::UnityEngine.Texture accessoryTexture;
			if (token.IsCancellationRequested)
			{
				result = (null, null, null);
			}
			else
			{
				avatarMeshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = data.MasterAvatarCoordinate;
				string bundleName;
				if (masterAvatarCoordinate != null)
				{
					bundleName = masterAvatarCoordinate.costumeAssetbundleName;
				}
				else
				{
					global::Sekai.MasterAvatarCostume masterAvatarCostume = data.MasterAvatarCostume;
					bundleName = ((masterAvatarCostume != null) ? masterAvatarCostume.assetbundleName : "default");
				}
				skinTexture = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(bundleName), "skin");
				if (!token.IsCancellationRequested)
				{
					accessoryMesh = null;
					accessorySkinning = false;
					accessoryTexture = null;
					global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate2 = data.MasterAvatarCoordinate;
					string text;
					if (masterAvatarCoordinate2 != null)
					{
						text = masterAvatarCoordinate2.accessoryAssetbundleName;
					}
					else
					{
						global::Sekai.MasterAvatarAccessory masterAvatarAccessory = data.MasterAvatarAccessory;
						if (masterAvatarAccessory == null)
						{
							goto IL_0853;
						}
						text = masterAvatarAccessory.assetbundleName;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text)))
					{
						global::UnityEngine.GameObject gameObject2 = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text), text);
						if (token.IsCancellationRequested)
						{
							result = (null, null, null);
							return result;
						}
						global::UnityEngine.GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2);
						global::UnityEngine.MeshFilter componentInChildren = gameObject2.GetComponentInChildren<global::UnityEngine.MeshFilter>();
						global::UnityEngine.SkinnedMeshRenderer componentInChildren2 = gameObject2.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
						accessoryMesh = ((!(componentInChildren != null)) ? componentInChildren2.sharedMesh : componentInChildren.sharedMesh);
						if (componentInChildren2 != null)
						{
							accessorySkinning = true;
							global::UnityEngine.SkinnedMeshRenderer componentInChildren3 = gameObject3.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
							bones.AddRange(componentInChildren3.bones);
							global::UnityEngine.Transform rootBone = componentInChildren3.rootBone;
							rootBone.SetParent(accessoryNode, worldPositionStays: false);
							global::CP.Constraint.RotationConstraint[] componentsInChildren = rootBone.GetComponentsInChildren<global::CP.Constraint.RotationConstraint>();
							if (componentsInChildren.Length >= 1)
							{
								long num = 0L;
								int num2 = 0;
								while (true)
								{
									global::CP.Constraint.RotationConstraint rotationConstraint = componentsInChildren[(nint)num];
									string[] array = rotationConstraint.name.Split('_');
									int num3 = array.Length;
									if (num3 >= 2)
									{
										string targetNode = array[num3 + -2];
										rotationConstraint.sources = defaultBones.ToList().FindAll((global::UnityEngine.Transform x) => x.name == targetNode);
										rotationConstraint.isActive = true;
									}
									if (num2 + 1 >= componentsInChildren.Length)
									{
										break;
									}
									num = (uint)(num2 + 1);
									num2++;
								}
							}
						}
						accessoryTexture = gameObject3.GetComponentInChildren<global::UnityEngine.Renderer>()?.sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
						UnityEngine.Object.Destroy(gameObject3);
					}
					goto IL_0853;
				}
				result = (null, null, null);
			}
			return result;
			IL_0853:
			if (isHasPenlight)
			{
				string assetbundleName = data.MasterPenlight.assetbundleName;
				global::UnityEngine.Mesh penlightBodyMesh;
				global::UnityEngine.Mesh penlightLightMesh;
				global::UnityEngine.Texture value;
				global::UnityEngine.Texture value2;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName)))
				{
					global::UnityEngine.GameObject gameObject4 = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName), assetbundleName);
					if (token.IsCancellationRequested)
					{
						result = (null, null, null);
						return result;
					}
					global::UnityEngine.Transform[] componentsInChildren2 = gameObject4.GetComponentsInChildren<global::UnityEngine.Transform>();
					global::UnityEngine.Transform transform = componentsInChildren2.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "body");
					global::UnityEngine.Transform transform2 = componentsInChildren2.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "light");
					penlightBodyMesh = transform.GetComponent<global::UnityEngine.MeshFilter>().sharedMesh;
					penlightLightMesh = transform2.GetComponent<global::UnityEngine.MeshFilter>().sharedMesh;
					value = transform.GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
					value2 = transform2.GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
				}
				else
				{
					value = null;
					value2 = null;
					penlightBodyMesh = null;
					penlightLightMesh = null;
				}
				global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/VirtualLive/Avatar"));
				material.SetTexture(global::Sekai.ShaderPropertyID.SKIN_TEX_ID, skinTexture);
				material.SetTexture(global::Sekai.ShaderPropertyID.ACCESSORY_TEX_ID, accessoryTexture);
				material.SetTexture(global::Sekai.ShaderPropertyID.PENLIGHT_BODY_TEX_ID, value);
				material.SetTexture(global::Sekai.ShaderPropertyID.PENLIGHT_LIGHT_TEX_ID, value2);
				global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor = data.MasterAvatarSkinColor;
				int sKIN_COLOR_ID = global::Sekai.ShaderPropertyID.SKIN_COLOR_ID;
				float r;
				float g;
				float b;
				float a;
				if (masterAvatarSkinColor != null)
				{
					r = masterAvatarSkinColor.Color.r;
					g = masterAvatarSkinColor.Color.g;
					b = masterAvatarSkinColor.Color.b;
					a = masterAvatarSkinColor.Color.a;
				}
				else
				{
					r = 1f;
					g = 1f;
					b = 1f;
					a = 1f;
				}
				material.SetColor(sKIN_COLOR_ID, new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
				global::Sekai.MasterPenlightColorModel masterPenlightColorModel = new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId));
				material.SetColor(value: masterPenlightColorModel.Color, nameID: global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_COLOR_ID);
				material.SetColor(value: masterPenlightColorModel.Color, nameID: global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_COLOR_ID);
				result = (CombineMesh(avatarMeshRenderer, accessoryMesh, penlightBodyMesh, penlightLightMesh, accessorySkinning), material, bones.ToArray());
			}
			else
			{
				global::UnityEngine.Material material2 = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/VirtualLive/Avatar"));
				material2.SetTexture(global::Sekai.ShaderPropertyID.SKIN_TEX_ID, skinTexture);
				material2.SetTexture(global::Sekai.ShaderPropertyID.ACCESSORY_TEX_ID, accessoryTexture);
				global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor2 = data.MasterAvatarSkinColor;
				int sKIN_COLOR_ID2 = global::Sekai.ShaderPropertyID.SKIN_COLOR_ID;
				float r2;
				float g2;
				float b2;
				float a2;
				if (masterAvatarSkinColor2 != null)
				{
					r2 = masterAvatarSkinColor2.Color.r;
					g2 = masterAvatarSkinColor2.Color.g;
					b2 = masterAvatarSkinColor2.Color.b;
					a2 = masterAvatarSkinColor2.Color.a;
				}
				else
				{
					r2 = 1f;
					g2 = 1f;
					b2 = 1f;
					a2 = 1f;
				}
				material2.SetColor(sKIN_COLOR_ID2, new global::UnityEngine.Color
				{
					r = r2,
					g = g2,
					b = b2,
					a = a2
				});
				global::Sekai.MasterPenlightColorModel masterPenlightColorModel2 = new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId));
				material2.SetColor(value: masterPenlightColorModel2.Color, nameID: global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_COLOR_ID);
				material2.SetColor(value: masterPenlightColorModel2.Color, nameID: global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_COLOR_ID);
				result = (CombineMesh(avatarMeshRenderer, accessoryMesh, accessorySkinning), material2, bones.ToArray());
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(global::UnityEngine.Mesh mesh, global::UnityEngine.Material material, global::UnityEngine.Transform[] bones)> CreateAssetAsync(global::UnityEngine.Transform[] defaultBones, global::UnityEngine.Transform accessoryNode, global::Sekai.Avatar.AvatarData data, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> bones = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			bones.AddRange(defaultBones);
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName("default"), "audience");
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) result;
			global::UnityEngine.SkinnedMeshRenderer avatarMeshRenderer;
			global::UnityEngine.Texture2D skinTexture;
			global::UnityEngine.Mesh accessoryMesh;
			bool accessorySkinning;
			global::UnityEngine.Texture accessoryTexture;
			if (token.IsCancellationRequested)
			{
				result = (null, null, null);
			}
			else
			{
				avatarMeshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = data.MasterAvatarCoordinate;
				string bundleName;
				if (masterAvatarCoordinate != null)
				{
					bundleName = masterAvatarCoordinate.costumeAssetbundleName;
				}
				else
				{
					global::Sekai.MasterAvatarCostume masterAvatarCostume = data.MasterAvatarCostume;
					bundleName = ((masterAvatarCostume != null) ? masterAvatarCostume.assetbundleName : "default");
				}
				skinTexture = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(bundleName), "skin");
				if (!token.IsCancellationRequested)
				{
					accessoryMesh = null;
					accessorySkinning = false;
					accessoryTexture = null;
					global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate2 = data.MasterAvatarCoordinate;
					string text;
					if (masterAvatarCoordinate2 != null)
					{
						text = masterAvatarCoordinate2.accessoryAssetbundleName;
					}
					else
					{
						global::Sekai.MasterAvatarAccessory masterAvatarAccessory = data.MasterAvatarAccessory;
						if (masterAvatarAccessory == null)
						{
							goto IL_0853;
						}
						text = masterAvatarAccessory.assetbundleName;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text)))
					{
						global::UnityEngine.GameObject gameObject2 = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text), text);
						if (token.IsCancellationRequested)
						{
							result = (null, null, null);
							return result;
						}
						global::UnityEngine.GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2);
						global::UnityEngine.MeshFilter componentInChildren = gameObject2.GetComponentInChildren<global::UnityEngine.MeshFilter>();
						global::UnityEngine.SkinnedMeshRenderer componentInChildren2 = gameObject2.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
						accessoryMesh = ((!(componentInChildren != null)) ? componentInChildren2.sharedMesh : componentInChildren.sharedMesh);
						if (componentInChildren2 != null)
						{
							accessorySkinning = true;
							global::UnityEngine.SkinnedMeshRenderer componentInChildren3 = gameObject3.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
							bones.AddRange(componentInChildren3.bones);
							global::UnityEngine.Transform rootBone = componentInChildren3.rootBone;
							rootBone.SetParent(accessoryNode, worldPositionStays: false);
							global::CP.Constraint.RotationConstraint[] componentsInChildren = rootBone.GetComponentsInChildren<global::CP.Constraint.RotationConstraint>();
							if (componentsInChildren.Length >= 1)
							{
								long num = 0L;
								int num2 = 0;
								while (true)
								{
									global::CP.Constraint.RotationConstraint rotationConstraint = componentsInChildren[(nint)num];
									string[] array = rotationConstraint.name.Split('_');
									int num3 = array.Length;
									if (num3 >= 2)
									{
										string targetNode = array[num3 + -2];
										rotationConstraint.sources = defaultBones.ToList().FindAll((global::UnityEngine.Transform x) => x.name == targetNode);
										rotationConstraint.isActive = true;
									}
									if (num2 + 1 >= componentsInChildren.Length)
									{
										break;
									}
									num = (uint)(num2 + 1);
									num2++;
								}
							}
						}
						accessoryTexture = gameObject3.GetComponentInChildren<global::UnityEngine.Renderer>()?.sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
						UnityEngine.Object.Destroy(gameObject3);
					}
					goto IL_0853;
				}
				result = (null, null, null);
			}
			return result;
			IL_0853:
			string assetbundleName = data.MasterPenlight.assetbundleName;
			global::UnityEngine.Mesh penlightBodyMesh;
			global::UnityEngine.Mesh penlightLightMesh;
			global::UnityEngine.Texture value;
			global::UnityEngine.Texture value2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName)))
			{
				global::UnityEngine.GameObject gameObject4 = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName), assetbundleName);
				if (token.IsCancellationRequested)
				{
					result = (null, null, null);
					return result;
				}
				global::UnityEngine.Transform[] componentsInChildren2 = gameObject4.GetComponentsInChildren<global::UnityEngine.Transform>();
				global::UnityEngine.Transform transform = componentsInChildren2.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "body");
				global::UnityEngine.Transform transform2 = componentsInChildren2.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "light");
				penlightBodyMesh = transform.GetComponent<global::UnityEngine.MeshFilter>().sharedMesh;
				penlightLightMesh = transform2.GetComponent<global::UnityEngine.MeshFilter>().sharedMesh;
				value = transform.GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
				value2 = transform2.GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
			}
			else
			{
				value = null;
				value2 = null;
				penlightBodyMesh = null;
				penlightLightMesh = null;
			}
			global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/VirtualLive/Avatar"));
			material.SetTexture(global::Sekai.ShaderPropertyID.SKIN_TEX_ID, skinTexture);
			material.SetTexture(global::Sekai.ShaderPropertyID.ACCESSORY_TEX_ID, accessoryTexture);
			material.SetTexture(global::Sekai.ShaderPropertyID.PENLIGHT_BODY_TEX_ID, value);
			material.SetTexture(global::Sekai.ShaderPropertyID.PENLIGHT_LIGHT_TEX_ID, value2);
			global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor = data.MasterAvatarSkinColor;
			int sKIN_COLOR_ID = global::Sekai.ShaderPropertyID.SKIN_COLOR_ID;
			float r;
			float g;
			float b;
			float a;
			if (masterAvatarSkinColor != null)
			{
				r = masterAvatarSkinColor.Color.r;
				g = masterAvatarSkinColor.Color.g;
				b = masterAvatarSkinColor.Color.b;
				a = masterAvatarSkinColor.Color.a;
			}
			else
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			material.SetColor(sKIN_COLOR_ID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = new global::Sekai.Core.VirtualLive.PenlightColorData(new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId)), null);
			material.SetColor(value: penlightColorData.MasterPenlightColor.Color, nameID: global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_COLOR_ID);
			material.SetColor(value: penlightColorData.MasterPenlightColor.Color, nameID: global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_COLOR_ID);
			result = (CombineMesh(avatarMeshRenderer, accessoryMesh, penlightBodyMesh, penlightLightMesh, accessorySkinning), material, bones.ToArray());
			return result;
		}

		public static global::UnityEngine.Mesh CombineMesh(global::UnityEngine.SkinnedMeshRenderer bodyRenderer, global::UnityEngine.Mesh accessoryMesh, bool accessorySkinning)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> list5 = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
			global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list6 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			int indexOffset = 0;
			global::UnityEngine.Mesh sharedMesh = bodyRenderer.sharedMesh;
			list2.AddRange(sharedMesh.vertices);
			list3.AddRange(sharedMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
			{
				x = x.x,
				y = x.y
			}));
			list4.AddRange(sharedMesh.GetTriangles(0));
			list5.AddRange(sharedMesh.boneWeights);
			list.AddRange(bodyRenderer.bones);
			list6.AddRange(sharedMesh.bindposes);
			global::UnityEngine.Transform[] componentsInChildren = bodyRenderer.transform.parent.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (accessoryMesh != null)
			{
				int headNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Head");
				global::UnityEngine.Vector3 accessoryNodeOffset = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face").position;
				indexOffset = list2.Count;
				list4.AddRange(from x in accessoryMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(accessoryMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 1f
				}));
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.BoneWeight> collection;
				if (accessorySkinning)
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) => x));
					int boneOffset = list.Count;
					list6.AddRange(accessoryMesh.bindposes);
					collection = accessoryMesh.boneWeights.Select((global::UnityEngine.BoneWeight x) =>
					{
						global::UnityEngine.BoneWeight result = x;
						int boneIndex = result.boneIndex0;
						result.boneIndex0 = boneOffset + boneIndex;
						int boneIndex2 = result.boneIndex1;
						result.boneIndex1 = boneOffset + boneIndex2;
						int boneIndex3 = result.boneIndex2;
						result.boneIndex2 = boneOffset + boneIndex3;
						int boneIndex4 = result.boneIndex3;
						result.boneIndex3 = boneOffset + boneIndex4;
						return result;
					});
				}
				else
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						float x2 = accessoryNodeOffset.x;
						float y = accessoryNodeOffset.y;
						float z = accessoryNodeOffset.z;
						return new global::UnityEngine.Vector3
						{
							x = x.x + x2,
							y = x.y + y,
							z = x.z + z
						};
					}));
					collection = accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						int boneIndex = headNodeIndex;
						return new global::UnityEngine.BoneWeight
						{
							boneIndex0 = boneIndex,
							weight0 = 1f
						};
					});
				}
				list5.AddRange(collection);
			}
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = list2.ToArray();
			mesh.SetUVs(0, list3.ToArray());
			mesh.boneWeights = list5.ToArray();
			mesh.subMeshCount = 1;
			mesh.triangles = list4.ToArray();
			mesh.bindposes = list6.ToArray();
			mesh.RecalculateBounds();
			return mesh;
		}

		public static global::UnityEngine.Mesh CombineMesh(global::UnityEngine.SkinnedMeshRenderer bodyRenderer, global::UnityEngine.Mesh accessoryMesh, global::UnityEngine.Mesh penlightBodyMesh, global::UnityEngine.Mesh penlightLightMesh, bool accessorySkinning)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> list5 = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
			global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list6 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			int indexOffset = 0;
			global::UnityEngine.Mesh sharedMesh = bodyRenderer.sharedMesh;
			list2.AddRange(sharedMesh.vertices);
			list3.AddRange(sharedMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
			{
				x = x.x,
				y = x.y
			}));
			list4.AddRange(sharedMesh.GetTriangles(0));
			list5.AddRange(sharedMesh.boneWeights);
			list.AddRange(bodyRenderer.bones);
			list6.AddRange(sharedMesh.bindposes);
			global::UnityEngine.Transform[] componentsInChildren = bodyRenderer.transform.parent.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (accessoryMesh != null)
			{
				int headNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Head");
				global::UnityEngine.Vector3 accessoryNodeOffset = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face").position;
				indexOffset = list2.Count;
				list4.AddRange(from x in accessoryMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(accessoryMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 1f
				}));
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.BoneWeight> collection;
				if (accessorySkinning)
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) => x));
					int boneOffset = list.Count;
					list6.AddRange(accessoryMesh.bindposes);
					collection = accessoryMesh.boneWeights.Select((global::UnityEngine.BoneWeight x) =>
					{
						global::UnityEngine.BoneWeight result = x;
						int boneIndex = result.boneIndex0;
						result.boneIndex0 = boneOffset + boneIndex;
						int boneIndex2 = result.boneIndex1;
						result.boneIndex1 = boneOffset + boneIndex2;
						int boneIndex3 = result.boneIndex2;
						result.boneIndex2 = boneOffset + boneIndex3;
						int boneIndex4 = result.boneIndex3;
						result.boneIndex3 = boneOffset + boneIndex4;
						return result;
					});
				}
				else
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						float x2 = accessoryNodeOffset.x;
						float y = accessoryNodeOffset.y;
						float z = accessoryNodeOffset.z;
						return new global::UnityEngine.Vector3
						{
							x = x.x + x2,
							y = x.y + y,
							z = x.z + z
						};
					}));
					collection = accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						int boneIndex = headNodeIndex;
						return new global::UnityEngine.BoneWeight
						{
							boneIndex0 = boneIndex,
							weight0 = 1f
						};
					});
				}
				list5.AddRange(collection);
			}
			if (penlightBodyMesh != null && penlightLightMesh != null)
			{
				int leftHandNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Penlight_L");
				global::UnityEngine.Transform leftPenlightNode = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_L");
				indexOffset = list2.Count;
				list2.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = leftPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = leftPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightBodyMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightBodyMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 2f
				}));
				list5.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = leftHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				indexOffset = list2.Count;
				list2.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = leftPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = leftPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightLightMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightLightMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 3f
				}));
				list5.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = leftHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				int rightHandNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Penlight_R");
				global::UnityEngine.Transform rightPenlightNode = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_R");
				indexOffset = list2.Count;
				list2.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = rightPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = rightPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightBodyMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightBodyMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 4f
				}));
				list5.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = rightHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				indexOffset = list2.Count;
				list2.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = rightPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = rightPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightLightMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightLightMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 5f
				}));
				list5.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = rightHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
			}
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = list2.ToArray();
			mesh.SetUVs(0, list3.ToArray());
			mesh.boneWeights = list5.ToArray();
			mesh.subMeshCount = 1;
			mesh.triangles = list4.ToArray();
			mesh.bindposes = list6.ToArray();
			mesh.RecalculateBounds();
			return mesh;
		}

		public static global::UnityEngine.GameObject CreateMysekaiAvatarItem(string assetBundleName, string fileName, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(LoadMysekaiAvatarItem(assetBundleName, fileName), parent);
			gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			gameObject.transform.localRotation = global::UnityEngine.Quaternion.identity;
			return gameObject;
		}

		public static global::UnityEngine.GameObject LoadMysekaiAvatarItem(string assetBundleName, string fileName)
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(assetBundleName + fileName, fileName + ".prefab");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ツールモデルのロードエラー AssetBundle" + assetBundleName + " FileName" + fileName);
				gameObject = null;
			}
			return gameObject;
		}
	}
}
