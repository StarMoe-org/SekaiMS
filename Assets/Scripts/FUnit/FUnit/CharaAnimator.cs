using System;
using FUnit.BoneCollisionReactions;
using FUnit.SpringBoneJobs;
using UnityEngine;

namespace FUnit
{
	public class CharaAnimator : global::UnityEngine.MonoBehaviour
	{
		private ConstraintController constraintController;

		private bool hasConstraintController;

		private SpringManager springManager;

		private bool hasSpringManager;

		private DrivenKeyController drivenKeyController;

		private bool hasDrivenKeyController;

		private global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour boneCollisionReactor;

		private bool hasBoneCollisionReactor;

		private MultiEyeHighlightCollisionChecker eyeHighlightCollisionChecker;

		public void CacheComponents()
		{
			hasConstraintController = TryGetComponent<ConstraintController>(out constraintController);
			if (hasSpringManager = TryGetComponent<SpringManager>(out springManager))
			{
				springManager.automaticUpdates = false;
			}
			hasDrivenKeyController = TryGetComponent<DrivenKeyController>(out drivenKeyController);
			hasBoneCollisionReactor = TryGetComponent<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour>(out boneCollisionReactor);
		}

		public void InitializeComponents()
		{
			CacheComponents();
			if (hasConstraintController)
			{
				constraintController.InitializeConstraints();
			}
			if (hasSpringManager)
			{
				springManager.Initialize();
			}
			if (hasDrivenKeyController)
			{
				drivenKeyController.InitializeKeys();
			}
			if (TryGetComponent<EyeLookNew>(out var component))
			{
				MultiEyeHighlightCollisionChecker listener = eyeHighlightCollisionChecker;
				component.RemovePostUpdateListener(listener);
				eyeHighlightCollisionChecker = MultiEyeHighlightCollisionChecker.Build(gameObject);
				MultiEyeHighlightCollisionChecker multiEyeHighlightCollisionChecker = eyeHighlightCollisionChecker;
				if (multiEyeHighlightCollisionChecker != null)
				{
					component.AddPostUpdateListener(multiEyeHighlightCollisionChecker);
				}
			}
		}

		private void Awake()
		{
			CacheComponents();
		}

		private void Start()
		{
			InitializeComponents();
			global::UnityEngine.GameObject gameObject = base.gameObject;
			global::UnityEngine.Renderer[] array;
			if (!OffsetShadowCastersLocator.TryGetInstance(out var outInstance))
			{
				array = null;
			}
			else
			{
				array = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				outInstance.RegisterCharacter(gameObject, array);
			}
			if (!SceneSilhouetteRenderers.TryGetInstance(out var renderers))
			{
				return;
			}
			if (array == null)
			{
				array = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (renderers is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Renderer newRenderer = array[(nint)num2];
				renderers.AddSilhouetteRenderer(newRenderer);
				int num4 = array.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void OnDestroy()
		{
			if (OffsetShadowCastersLocator.TryGetInstance(out var outInstance))
			{
				global::UnityEngine.GameObject rootObject = gameObject;
				outInstance.UnregisterCharacter(rootObject);
			}
			if (!SceneSilhouetteRenderers.TryGetInstance(out var renderers))
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			int num = componentsInChildren.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (renderers is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Renderer rendererToRemove = componentsInChildren[(nint)num2];
				renderers.RemoveRenderer(rendererToRemove);
				int num4 = componentsInChildren.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void LateUpdate()
		{
			if (hasConstraintController && constraintController.enabled)
			{
				constraintController.UpdateConstraints();
			}
			if (hasDrivenKeyController && drivenKeyController.enabled)
			{
				drivenKeyController.Apply();
			}
			if (hasSpringManager && springManager.enabled && (!global::FUnit.SpringBoneJobs.SpringBoneJobManager.TryGetInstance(out var managerInstance) || !managerInstance.isActiveAndEnabled))
			{
				springManager.UpdateDynamics();
				if (hasBoneCollisionReactor)
				{
					global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour boneCollisionReactorBehaviour = boneCollisionReactor;
					boneCollisionReactorBehaviour.updateAutomatically = false;
					boneCollisionReactorBehaviour.Apply(global::UnityEngine.Time.deltaTime);
				}
			}
		}
	}
}
