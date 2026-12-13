using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteAlways]
	public class LookAtControllerJobExecutor : global::UnityEngine.MonoBehaviour
	{
		private LookAtControllerJobManager jobManager;

		public static void InitializeSceneJobExecutor(LookAtControllerJobManager jobManager)
		{
			LookAtControllerJobExecutor[] array = global::UnityEngine.Object.FindObjectsOfType<LookAtControllerJobExecutor>(includeInactive: true);
			int num = array.Length;
			if (num != 0)
			{
				AssignJobManagerToExecutor(array[0], jobManager);
				if (num < 2)
				{
					return;
				}
				long num2 = 1L;
				int num3 = 1;
				while (true)
				{
					LookAtControllerJobExecutor lookAtControllerJobExecutor = array[(nint)num2];
					global::UnityEngine.Debug.LogWarning(string.Format("シーンに複数の<b>{0}</b>が存在します: <b>{1}</b>", "LookAtControllerJobExecutor", lookAtControllerJobExecutor), lookAtControllerJobExecutor.gameObject);
					lookAtControllerJobExecutor.jobManager = null;
					lookAtControllerJobExecutor.enabled = false;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				AssignJobManagerToExecutor(new global::UnityEngine.GameObject("LookAtControllerJobExecutor", typeof(LookAtControllerJobExecutor)).GetComponent<LookAtControllerJobExecutor>(), jobManager);
			}
			static void AssignJobManagerToExecutor(LookAtControllerJobExecutor executor, LookAtControllerJobManager manager)
			{
				if (executor.jobManager != manager)
				{
					executor.jobManager = manager;
				}
				executor.enabled = true;
			}
		}

		private void Awake()
		{
			InitializeSceneJobExecutor(LookAtControllerJobManager.Instance);
		}

		private void LateUpdate()
		{
			jobManager?.Execute(global::UnityEngine.Time.deltaTime);
		}
	}
}
