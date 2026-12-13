using System.Collections.Generic;

namespace UnityEngine.AI
{
	[global::UnityEngine.AddComponentMenu("Navigation/NavMeshModifier", 32)]
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.HelpURLAttribute("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
	public class NavMeshModifier : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private bool m_OverrideArea;

		[global::UnityEngine.SerializeField]
		private int m_Area;

		[global::UnityEngine.SerializeField]
		private bool m_IgnoreFromBuild;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<int> m_AffectedAgents = new global::System.Collections.Generic.List<int>(new int[1] { -1 });

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifier> s_NavMeshModifiers = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifier>();

		public bool overrideArea
		{
			get
			{
				return m_OverrideArea;
			}
			set
			{
				m_OverrideArea = value;
			}
		}

		public int area
		{
			get
			{
				return m_Area;
			}
			set
			{
				m_Area = value;
			}
		}

		public bool ignoreFromBuild
		{
			get
			{
				return m_IgnoreFromBuild;
			}
			set
			{
				m_IgnoreFromBuild = value;
			}
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifier> activeModifiers => s_NavMeshModifiers;

		private void OnEnable()
		{
			if (!s_NavMeshModifiers.Contains(this))
			{
				s_NavMeshModifiers.Add(this);
			}
		}

		private void OnDisable()
		{
			s_NavMeshModifiers.Remove(this);
		}

		public bool AffectsAgentType(int agentTypeID)
		{
			global::System.Collections.Generic.List<int> affectedAgents = m_AffectedAgents;
			if (affectedAgents.Count != 0)
			{
				if (affectedAgents[0] != -1)
				{
					return m_AffectedAgents.IndexOf(agentTypeID) != -1;
				}
				return true;
			}
			return false;
		}
	}
}
