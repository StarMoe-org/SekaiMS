using System;
using Sekai.Mysekai;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Site;
using Unity.Jobs;
using UnityEngine;

internal class __JobReflectionRegistrationOutput__2866662409
{
	public static void CreateJobReflectionData()
	{
		try
		{
			global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Sekai.Mysekai.TreeFixtureDitherCalculation.RayOBBJob>();
		}
		catch (global::System.Exception ex)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(global::Sekai.Mysekai.TreeFixtureDitherCalculation.RayOBBJob));
		}
		try
		{
			global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Sekai.Mysekai.TreeFixtureDitherCalculation.CalcViewPositionJob>();
		}
		catch (global::System.Exception ex2)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(global::Sekai.Mysekai.TreeFixtureDitherCalculation.CalcViewPositionJob));
		}
		try
		{
			global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Sekai.Mysekai.Site.SiteObjectDitherCalculation.RayOBBJob>();
		}
		catch (global::System.Exception ex3)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(global::Sekai.Mysekai.Site.SiteObjectDitherCalculation.RayOBBJob));
		}
		try
		{
			global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Sekai.Mysekai.Site.SiteObjectDitherCalculation.CalcViewPositionJob>();
		}
		catch (global::System.Exception ex4)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(global::Sekai.Mysekai.Site.SiteObjectDitherCalculation.CalcViewPositionJob));
		}
		try
		{
			global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Sekai.Mysekai.HUD.Grid2DFaceUber.CopyColorJob>();
		}
		catch (global::System.Exception ex5)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex5, typeof(global::Sekai.Mysekai.HUD.Grid2DFaceUber.CopyColorJob));
		}
	}

	[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
