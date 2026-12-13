using System;
using FUnit.SpringBoneJobs;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

internal class __JobReflectionRegistrationOutput__2850964786
{
	public static void CreateJobReflectionData()
	{
		try
		{
			global::UnityEngine.Jobs.IJobParallelForTransformExtensions.EarlyJobInit<global::FUnit.SpringBoneJobs.ColliderInfo.CacheColliderTransformJob>();
		}
		catch (global::System.Exception ex)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(global::FUnit.SpringBoneJobs.ColliderInfo.CacheColliderTransformJob));
		}
		try
		{
			global::UnityEngine.Jobs.IJobParallelForTransformExtensions.EarlyJobInit<global::FUnit.SpringBoneJobs.SpringBoneApplyToTransformJobWrapper.ApplyToTransformJob>();
		}
		catch (global::System.Exception ex2)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(global::FUnit.SpringBoneJobs.SpringBoneApplyToTransformJobWrapper.ApplyToTransformJob));
		}
		try
		{
			global::UnityEngine.Jobs.IJobParallelForTransformExtensions.EarlyJobInit<global::FUnit.SpringBoneJobs.SpringBoneCacheTransformJobWrapper.CacheTransformJob>();
		}
		catch (global::System.Exception ex3)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(global::FUnit.SpringBoneJobs.SpringBoneCacheTransformJobWrapper.CacheTransformJob));
		}
		try
		{
			global::Unity.Jobs.IJobExtensions.EarlyJobInit<global::FUnit.SpringBoneJobs.SpringBoneUpdateJob>();
		}
		catch (global::System.Exception ex4)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(global::FUnit.SpringBoneJobs.SpringBoneUpdateJob));
		}
	}

	[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
