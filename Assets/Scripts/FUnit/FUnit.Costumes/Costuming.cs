using System;
using System.Collections.Generic;
using FUnit.Blush;
using FUnit.EyeSockets;
using FUnit.GameAssetLoading;
using FUnit.GameObjectExtensions;
using FUnit.TearSweat;
using UnityEngine;

namespace FUnit.Costumes
{
	public static class Costuming
	{
		public enum DuplicateNameHandling
		{
			AlwaysAddPrefix,
			AddPrefixIfDuplicatesFound
		}

		public static void AddToCostume(global::UnityEngine.GameObject mainCostumeRoot, global::UnityEngine.GameObject newCostumePart, DuplicateNameHandling duplicateNameHandling = DuplicateNameHandling.AddPrefixIfDuplicatesFound, string duplicateNamePrefix = null)
		{
			if (!(mainCostumeRoot == null) && !(newCostumePart == null))
			{
				FixDuplicateNames(newCostumePart, mainCostumeRoot.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true), newCostumePart.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true), duplicateNameHandling, duplicateNamePrefix);
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = newCostumePart.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
				global::FUnit.SpringBone[] componentsInChildren2 = newCostumePart.GetComponentsInChildren<global::FUnit.SpringBone>(includeInactive: true);
				GameObjectMerging.MergeUnityConstraints(newCostumePart, mainCostumeRoot);
				GameObjectMerging.MergeHierarchy(newCostumePart.transform, mainCostumeRoot.transform);
				GameObjectMerging.FixUpBones(componentsInChildren, newCostumePart.transform, mainCostumeRoot.transform);
				GameObjectMerging.FixUpSpringBones(mainCostumeRoot, componentsInChildren2);
				GameObjectMerging.MergeControllerConstraints(newCostumePart, mainCostumeRoot);
				global::FUnit.EyeLineController.InitializeControllers(mainCostumeRoot);
				DestroyGameObject(newCostumePart);
			}
		}

		private static void FixDuplicateNames(UnityEngine.Object newRootObject, global::System.Collections.Generic.IList<global::UnityEngine.Object> oldObjects, global::System.Collections.Generic.IList<global::UnityEngine.Object> newObjects, DuplicateNameHandling duplicateNameHandling = DuplicateNameHandling.AddPrefixIfDuplicatesFound, string duplicateNamePrefix = null)
		{
			string[] oldNames = CacheNames(oldObjects);
			string[] array = CacheNames(newObjects);
			if (duplicateNameHandling == DuplicateNameHandling.AddPrefixIfDuplicatesFound && !HasDuplicates(oldNames, array))
			{
				return;
			}
			string text = TryBuildPrefix(newRootObject, oldNames, duplicateNamePrefix);
			int count = newObjects.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				newObjects[num].name = text + array[(nint)num2];
				if (num2 + 1L == (uint)count)
				{
					break;
				}
				num++;
				num2++;
			}
			static string[] CacheNames(global::System.Collections.Generic.IList<global::UnityEngine.Object> sourceObjects)
			{
				int count2 = sourceObjects.Count;
				string[] array2Local2 = new string[count2];
				if (count2 >= 1)
				{
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						array2Local2[(nint)num4] = sourceObjects[num3].name;
						if (num4 + 1L == (uint)count2)
						{
							break;
						}
						num3++;
						num4++;
					}
					return array2Local2;
				}
				return array2Local2;
			}
			static bool HasDuplicates(string[] array2, string[] newNames)
			{
				int num3 = newNames.Length;
				if (num3 < 1)
				{
					return num3 > 0;
				}
				bool result = num3 > 0;
				long num4 = 0L;
				int num5;
				while (true)
				{
					if (global::System.Array.IndexOf(array2, newNames[(nint)num4]) != -1)
					{
						return result;
					}
					num5 = newNames.Length;
					if (num4 + 1L >= num5)
					{
						break;
					}
					long num6 = num4 + 1L;
					result = num4 + 1L < num5;
					num4 = num6;
				}
				return num4 + 1L < num5;
			}
			static bool IsPrefixValid(string[] array2, string prefix)
			{
				return !global::System.Array.Exists(array2, (string oldName) => oldName.StartsWith(prefix));
			}
			static string TryBuildPrefix(UnityEngine.Object obj, string[] oldNames2, string prefix, int attemptCount = 10)
			{
				string text2 = (string.IsNullOrEmpty(prefix) ? (obj.name + ":") : prefix);
				if (!IsPrefixValid(oldNames2, text2))
				{
					int num3 = 0;
					while (true)
					{
						if ((attemptCount & ~((int)((uint)attemptCount >> 31 << 31) >> 31)) == num3)
						{
							string text3 = $"{(global::System.Guid.NewGuid())}:";
							object[] array2Local3 = new object[4];
							string text4;
							if ("FixDuplicateNames" != null)
							{
								if (!("FixDuplicateNames" is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								text4 = "FixDuplicateNames";
							}
							else
							{
								text4 = null;
							}
							array2Local3[0] = text4;
							if (text2 != null && !(text2 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2Local3[1] = text2;
							object obj3 = attemptCount;
							if (obj3 != null && !(obj3 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2Local3[2] = obj3;
							if (text3 == null)
							{
								array2Local3[3] = text3;
								global::UnityEngine.Debug.LogWarning(string.Format("<b>{0}</b> : Unable to find unique variant of <b>{1}</b> after <b>{2}</b> attempts! New prefix: <b>{3}</b>", array2Local3));
								text2 = text3;
								break;
							}
							if (text3 is object)
							{
								array2Local3[3] = text3;
								global::UnityEngine.Debug.LogWarning(string.Format("<b>{0}</b> : Unable to find unique variant of <b>{1}</b> after <b>{2}</b> attempts! New prefix: <b>{3}</b>", array2Local3));
								text2 = text3;
								break;
							}
							throw new global::System.ArrayTypeMismatchException();
						}
						string text5 = $"{text2}_{num3 + 1}:";
						if (IsPrefixValid(oldNames2, text5))
						{
							text2 = text5;
							break;
						}
						num3++;
					}
				}
				return text2;
			}
		}

		public static global::UnityEngine.Transform FindHeadBone(global::UnityEngine.GameObject bodyRoot)
		{
			global::UnityEngine.Transform transform = bodyRoot.transform.Find("Reference/Hips/Spine/Spine1/Spine2/Spine3/Neck/Head");
			if (transform != null)
			{
				return transform;
			}
			return bodyRoot.FindBoneBySubstring("Head");
		}

		public static global::UnityEngine.GameObject ApplyCostume(global::UnityEngine.GameObject headRoot, global::UnityEngine.GameObject bodyRoot, global::UnityEngine.GameObject hairstyleRoot = null)
		{
			if (!(headRoot == null))
			{
				if (bodyRoot == null)
				{
					global::UnityEngine.Debug.LogError("ApplyCostume: Error: head or body is null");
					return null;
				}
				global::UnityEngine.Transform transform = FindModelParent(bodyRoot);
				if (transform == null)
				{
					return null;
				}
				global::UnityEngine.Transform transform2 = FindHeadBone(bodyRoot);
				if (transform2 == null)
				{
					if (!(transform2 == null))
					{
						return null;
					}
					global::UnityEngine.Debug.LogError($"<b>{bodyRoot}</b> : Head bone not found", bodyRoot);
					return null;
				}
				ApplyFangConstraint(headRoot, transform2, bodyRoot);
				AttachHeadToBody(headRoot, bodyRoot, transform2, transform);
				if (hairstyleRoot != null)
				{
					Hairstyling.ApplyHairstyle(bodyRoot, hairstyleRoot);
				}
				ApplyCharaScaler(headRoot, bodyRoot);
				ReparentEyeLookController(headRoot, bodyRoot);
				ApplyEyeLookData(headRoot, bodyRoot);
				InitializeEyeHighlightCollisions(bodyRoot);
				ApplyBlendShapeSetters(bodyRoot);
				TransferNamidaMaterialHolder(headRoot, bodyRoot);
				TransferTearSweatDataHolder(headRoot, bodyRoot);
				BuildBlushController(headRoot, bodyRoot);
				global::FUnit.EyeLineController.InitializeControllers(bodyRoot);
				InitializeEyeSocketControllers(headRoot, bodyRoot);
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = bodyRoot.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[(nint)num];
						skinnedMeshRenderer.updateWhenOffscreen = true;
						if (skinnedMeshRenderer.sharedMesh != null)
						{
							skinnedMeshRenderer.sharedMesh.UploadMeshData(markNoLongerReadable: false);
						}
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (bodyRoot.TryGetComponent<global::FUnit.CharaAnimator>(out var component))
				{
					component.CacheComponents();
				}
				bodyRoot.name = headRoot.name;
				DestroyGameObject(headRoot);
				return bodyRoot;
			}
			global::UnityEngine.Debug.LogError("ApplyCostume: Error: head or body is null");
			return null;
			static void ApplyBlendShapeSetters(global::UnityEngine.GameObject gameObject)
			{
				global::FUnit.BlendShapeSetter[] componentsInChildren2 = gameObject.GetComponentsInChildren<global::FUnit.BlendShapeSetter>(includeInactive: true);
				if (componentsInChildren2.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						componentsInChildren2[(nint)num3].AcquireTargets(gameObject);
						if (num4 + 1 >= componentsInChildren2.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
			}
			static void ApplyCharaScaler(global::UnityEngine.GameObject gameObject2, global::UnityEngine.GameObject gameObject)
			{
				global::FUnit.CharaScaler charaScaler = gameObject.AcquireComponent<global::FUnit.CharaScaler>(createIfNotFound: true);
				if (gameObject2.TryGetComponent<global::FUnit.CharaScalerDataHolder>(out var component2))
				{
					charaScaler.SetScalerData(component2.charaScalerData);
				}
			}
			static void ApplyEyeLookData(global::UnityEngine.GameObject gameObject2, global::UnityEngine.GameObject gameObject)
			{
				if (gameObject.TryGetComponent<global::FUnit.EyeLookNew>(out var component2Local2))
				{
					if (gameObject2.TryGetComponent<global::FUnit.EyeLookDataHolder>(out var component3))
					{
						global::FUnit.EyeLookData eyeLookData = component3.eyeLookData;
						component2Local2.eyeLookData = eyeLookData;
					}
					component2Local2.Initialize();
				}
				global::FUnit.AutoLookAtTargetToggle autoLookAtTargetToggle;
				global::FUnit.AutoLookAtTargetToggle autoLookAtTargetToggle2;
				if (gameObject.TryGetComponent<global::FUnit.AutoLookAtTargetToggle>(out var component4))
				{
					autoLookAtTargetToggle = component4;
					autoLookAtTargetToggle2 = component4;
				}
				else
				{
					autoLookAtTargetToggle = gameObject.AddComponent<global::FUnit.AutoLookAtTargetToggle>();
					autoLookAtTargetToggle2 = autoLookAtTargetToggle;
				}
				if (autoLookAtTargetToggle != null && !autoLookAtTargetToggle2.AutoAssignComponents())
				{
					autoLookAtTargetToggle2.enabled = false;
				}
			}
			static void ApplyFangConstraint(global::UnityEngine.GameObject gameObject, global::UnityEngine.Transform headBone, global::UnityEngine.GameObject gameObject2)
			{
				if (gameObject.TryGetComponent<global::FUnit.FangConstraint>(out var component2Local3))
				{
					bool flag = gameObject2.TryGetComponent<global::FUnit.FangMarker>(out var component3Local2);
					global::UnityEngine.Transform[] fangs = component2Local3.Fangs;
					if (flag)
					{
						if (fangs.Length >= 1)
						{
							long num3Local2 = 0L;
							int num4Local2 = 0;
							while (true)
							{
								global::UnityEngine.Transform transform3 = fangs[(nint)num3Local2];
								transform3.gameObject.SetActive(value: true);
								if (transform3.TryGetComponent<global::UnityEngine.Renderer>(out var component4Local2))
								{
									component4Local2.enabled = true;
								}
								transform3.parent = headBone;
								if (num4Local2 + 1 >= fangs.Length)
								{
									break;
								}
								num3Local2 = (uint)(num4Local2 + 1);
								num4Local2++;
							}
						}
						gameObject2.AddComponent<global::FUnit.FangConstraint>().Initialize(component2Local3.MouthRenderer, component2Local3.Fangs);
						DestroyObject(component3Local2);
					}
					else if (fangs.Length >= 1)
					{
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							fangs[(nint)num5].gameObject.SetActive(value: false);
							if (num6 + 1 >= fangs.Length)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
						}
					}
				}
			}
			static void AssignHeadBoneToRenderers(global::UnityEngine.GameObject gameObject, global::UnityEngine.Transform headBone, global::UnityEngine.Renderer[] headRenderers)
			{
				global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[1];
				if (headBone is not null && !(headBone is global::UnityEngine.Transform))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = headBone;
				bool flag = gameObject.TryGetComponent<FaceMeshesAreSkinnedToken>(out var _);
				if (headRenderers.Length >= 1)
				{
					global::FUnit.LocalOrientation localOrientation = default;
					long num3Local3 = 0L;
					while (true)
					{
						global::UnityEngine.Renderer renderer = headRenderers[(nint)num3Local3];
						global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2 = ((renderer is null || !(renderer is global::UnityEngine.SkinnedMeshRenderer)) ? null : (renderer as global::UnityEngine.SkinnedMeshRenderer));
						if (!(skinnedMeshRenderer2 == null))
						{
							global::UnityEngine.Transform transform3 = renderer.transform;
							localOrientation = new global::FUnit.LocalOrientation(transform3);
							skinnedMeshRenderer2.bones = array;
							skinnedMeshRenderer2.rootBone = headBone;
							localOrientation.ApplyToTransform(transform3);
							global::UnityEngine.Mesh sharedMesh = skinnedMeshRenderer2.sharedMesh;
							if (!flag)
							{
								skinnedMeshRenderer2.sharedMesh = RebuildMesh(sharedMesh);
							}
						}
						if (num3Local3 + 1L >= headRenderers.Length)
						{
							break;
						}
						num3Local3++;
					}
				}
			}
			static void AttachHeadToBody(global::UnityEngine.GameObject gameObject, global::UnityEngine.GameObject gameObject2, global::UnityEngine.Transform bodyHeadBone, global::UnityEngine.Transform bodyModelRoot)
			{
				global::UnityEngine.Renderer[] componentsInChildren2Local2 = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
				global::UnityEngine.Renderer[] arrayLocal2 = ConvertPlainMeshRenderersToSkinnedMeshRenderers(componentsInChildren2Local2);
				if (FindHeadBone(gameObject) != null)
				{
					AttachSkinnedHeadToBody(gameObject.transform, gameObject2.transform);
				}
				else
				{
					AssignHeadBoneToRenderers(gameObject, bodyHeadBone, componentsInChildren2Local2);
				}
				ReparentObjectsToCostume(bodyModelRoot, componentsInChildren2Local2);
			}
			static void AttachSkinnedHeadToBody(global::UnityEngine.Transform transform3, global::UnityEngine.Transform destinationRoot)
			{
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren2Local3 = transform3.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
				GameObjectMerging.MergeHierarchy(transform3, destinationRoot);
				GameObjectMerging.FixUpBones(componentsInChildren2Local3, transform3, destinationRoot);
			}
			static void BuildBlushController(global::UnityEngine.GameObject gameObject, global::UnityEngine.GameObject gameObject2)
			{
				if (gameObject.TryGetComponent<global::FUnit.Blush.BlushToken>(out var _))
				{
					gameObject2.AddComponent<global::FUnit.Blush.BlushController>().Initialize(forceFindBlushRenderers: true);
					gameObject2.AddComponent<global::FUnit.Blush.BlushRigger>().BuildRig(gameObject2);
				}
			}
			static global::UnityEngine.Renderer[] ConvertPlainMeshRenderersToSkinnedMeshRenderers(global::UnityEngine.Renderer[] headRenderers)
			{
				int num3Local4 = headRenderers.Length;
				if (num3Local4 >= 1)
				{
					if ((long)(uint)num3Local4 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num4Local3 = 0L;
					while (true)
					{
						global::UnityEngine.Renderer renderer = headRenderers[(nint)num4Local3];
						global::UnityEngine.MeshRenderer meshRenderer = ((renderer is null || !(renderer is global::UnityEngine.MeshRenderer)) ? null : (renderer as global::UnityEngine.MeshRenderer));
						if (meshRenderer != null)
						{
							global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2 = global::FUnit.MeshToSkinnedRenderer.ConvertToSkinnedMeshRenderer(meshRenderer);
							if (skinnedMeshRenderer2 is not null)
							{
								object obj = skinnedMeshRenderer2;
								if (((!headRenderers.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							headRenderers[(nint)num4Local3] = skinnedMeshRenderer2;
						}
						if ((uint)num3Local4 + -1L == num4Local3)
						{
							return headRenderers;
						}
						if ((uint)(num4Local3 + 1L) >= (uint)headRenderers.Length)
						{
							break;
						}
						num4Local3++;
					}
					throw new global::System.IndexOutOfRangeException();
				}
				return headRenderers;
			}
			static global::UnityEngine.Transform FindImmediateChild(global::UnityEngine.Transform parent, string childName)
			{
				int childCount = parent.childCount;
				global::UnityEngine.Transform transform3;
				if (childCount >= 1)
				{
					int num3Local5 = 0;
					while (true)
					{
						transform3 = parent.GetChild(num3Local5);
						if (transform3.name == childName)
						{
							break;
						}
						if (childCount == num3Local5 + 1)
						{
							transform3 = null;
							break;
						}
						num3Local5++;
					}
				}
				else
				{
					transform3 = null;
				}
				return transform3;
			}
			static global::UnityEngine.Transform FindModelParent(global::UnityEngine.GameObject gameObject)
			{
				global::UnityEngine.Transform transform3 = FindImmediateChild(gameObject.transform, "MODEL");
				if (transform3 == null)
				{
					global::UnityEngine.Debug.LogError(string.Format("<b>{0}</b> : Model parent not found: <b>{1}</b>", gameObject, "MODEL"), gameObject);
				}
				return transform3;
			}
			static void InitializeEyeHighlightCollisions(global::UnityEngine.GameObject gameObject)
			{
				global::FUnit.EyeHighlightCollision[] componentsInChildren2Local4 = gameObject.GetComponentsInChildren<global::FUnit.EyeHighlightCollision>(includeInactive: true);
				if (componentsInChildren2Local4.Length >= 1)
				{
					long num3Local6 = 0L;
					int num4Local4 = 0;
					while (true)
					{
						componentsInChildren2Local4[(nint)num3Local6].Initialize();
						if (num4Local4 + 1 >= componentsInChildren2Local4.Length)
						{
							break;
						}
						num3Local6 = (uint)(num4Local4 + 1);
						num4Local4++;
					}
				}
			}
			static void InitializeEyeSocketControllers(global::UnityEngine.GameObject gameObject, global::UnityEngine.GameObject gameObject2)
			{
				if (gameObject.TryGetComponent<global::FUnit.EyeSockets.EyeSocketController>(out var component2Local6))
				{
					global::FUnit.EyeSockets.EyeSocketController eyeSocketController = gameObject2.AddComponent<global::FUnit.EyeSockets.EyeSocketController>();
					component2Local6.CopyFieldsTo(eyeSocketController);
					bool flag = eyeSocketController.Initialize();
				}
			}
			static global::UnityEngine.Mesh RebuildMesh(global::UnityEngine.Mesh oldMesh)
			{
				global::UnityEngine.Mesh mesh = UnityEngine.Object.Instantiate(oldMesh);
				global::UnityEngine.BoneWeight[] arrayLocal3 = new global::UnityEngine.BoneWeight[mesh.vertexCount];
				int num3Local7 = arrayLocal3.Length;
				if (num3Local7 >= 1)
				{
					if ((long)(uint)num3Local7 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num4Local5 = 0L;
					while (true)
					{
						arrayLocal3[(nint)num4Local5].boneIndex0 = 0;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].boneIndex1 = 0;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].boneIndex2 = 0;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].boneIndex3 = 0;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].weight0 = 1f;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].weight1 = 0f;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].weight2 = 0f;
						if ((uint)num4Local5 >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						arrayLocal3[(nint)num4Local5].weight3 = 0f;
						if ((uint)num3Local7 + -1L == num4Local5)
						{
							break;
						}
						if ((uint)(num4Local5 + 1L) >= (uint)arrayLocal3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4Local5++;
					}
				}
				mesh.boneWeights = arrayLocal3;
				global::UnityEngine.Matrix4x4[] array2 = new global::UnityEngine.Matrix4x4[1];
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[0] = identity;
				mesh.bindposes = array2;
				mesh.UploadMeshData(markNoLongerReadable: false);
				return mesh;
			}
			static void ReparentController(global::UnityEngine.GameObject root, global::UnityEngine.GameObject gameObject, string controllerName)
			{
				global::UnityEngine.Transform transform3 = gameObject.FindChildByName(controllerName);
				if (transform3 != null)
				{
					DestroyGameObject(transform3.gameObject);
				}
				global::UnityEngine.Transform transform4 = root.FindChildByName(controllerName);
				if (transform4 != null)
				{
					transform4.parent = gameObject.transform;
				}
			}
			static void ReparentEyeLookController(global::UnityEngine.GameObject gameObject2, global::UnityEngine.GameObject gameObject)
			{
				if (!(gameObject.FindChildByName("H_3_LookGrp") != null) || !(gameObject.FindChildByName("C_3_FaceLookLocator") != null))
				{
					bool flag = gameObject2.FindChildByName("H_3_LookGrp") == null;
					ReparentController(gameObject2, gameObject, "H_3_LookGrp");
					ReparentController(gameObject2, gameObject, "C_3_FaceLookLocator");
				}
			}
			static void ReparentObjectsToCostume(global::UnityEngine.Transform bodyModelRoot, global::UnityEngine.Renderer[] headRenderers)
			{
				if (headRenderers.Length >= 1)
				{
					int num3Local8 = 0;
					global::FUnit.LocalOrientation localOrientation = default;
					long num4Local6 = 0L;
					while (true)
					{
						global::UnityEngine.Transform transform3 = headRenderers[(nint)num4Local6].transform;
						localOrientation = new global::FUnit.LocalOrientation(transform3);
						transform3.parent = bodyModelRoot;
						localOrientation.ApplyToTransform(transform3);
						if (num3Local8 + 1 >= headRenderers.Length)
						{
							break;
						}
						num4Local6 = (uint)(num3Local8 + 1);
						num3Local8++;
					}
				}
			}
			static void TransferNamidaMaterialHolder(global::UnityEngine.GameObject gameObject, global::UnityEngine.GameObject gameObject2)
			{
				if (gameObject.TryGetComponent<global::FUnit.NamidaMaterialHolder>(out var component2Local7))
				{
					global::UnityEngine.Material namidaMaterial = component2Local7.namidaMaterial;
					global::FUnit.NamidaMaterialHolder[] components = gameObject2.GetComponents<global::FUnit.NamidaMaterialHolder>();
					if (components.Length >= 1)
					{
						long num3Local9 = 0L;
						int num4Local7 = 0;
						while (true)
						{
							components[(nint)num3Local9].namidaMaterial = namidaMaterial;
							if (num4Local7 + 1 >= components.Length)
							{
								break;
							}
							num3Local9++;
							num4Local7++;
						}
					}
					else
					{
						gameObject2.AddComponent<global::FUnit.NamidaMaterialHolder>().namidaMaterial = namidaMaterial;
					}
				}
			}
			static void TransferTearSweatDataHolder(global::UnityEngine.GameObject gameObject, global::UnityEngine.GameObject gameObject2)
			{
				if (gameObject.TryGetComponent<global::FUnit.TearSweat.TearSweatDataHolder>(out var component2Local8))
				{
					global::FUnit.TearSweat.TearSweatDataHolder tearSweatDataHolder = gameObject2.AddComponent<global::FUnit.TearSweat.TearSweatDataHolder>();
					tearSweatDataHolder.MaterialSwitchers = component2Local8.MaterialSwitchers;
					tearSweatDataHolder.CustomCoordTextures = component2Local8.CustomCoordTextures;
				}
			}
		}

		public static void DestroyGameObject(global::UnityEngine.GameObject objectToDestroy)
		{
			if (!(objectToDestroy == null))
			{
				objectToDestroy.transform.parent = null;
				DestroyObject(objectToDestroy);
			}
		}

		public static global::UnityEngine.GameObject LoadDefaultCostumedCharacter(string characterName)
		{
			global::UnityEngine.GameObject gameObject = ApplyCostume(UnityEngine.Object.Instantiate(global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.GameObject>("Prefab/Chara/" + characterName + "/Base/" + characterName)), UnityEngine.Object.Instantiate(global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.GameObject>("Prefab/Chara/" + characterName + "/Costume/Default/Default")));
			gameObject.name = characterName;
			return gameObject;
		}

		private static void DestroyObject(UnityEngine.Object objectToDestroy)
		{
			UnityEngine.Object.Destroy(objectToDestroy);
		}
	}
}
