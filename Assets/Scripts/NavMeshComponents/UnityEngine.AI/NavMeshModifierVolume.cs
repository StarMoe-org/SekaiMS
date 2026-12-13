using System.Collections.Generic;

namespace UnityEngine.AI
{
	[global::UnityEngine.AddComponentMenu("Navigation/NavMeshModifierVolume", 31)]
	[global::UnityEngine.HelpURLAttribute("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
	[global::UnityEngine.ExecuteInEditMode]
	public class NavMeshModifierVolume : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Size;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Center;

		[global::UnityEngine.SerializeField]
		private int m_Area;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<int> m_AffectedAgents;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifierVolume> s_NavMeshModifiers = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifierVolume>();

		public global::UnityEngine.Vector3 size
		{
			get
			{
				return m_Size;
			}
			set
			{
				m_Size = value;
			}
		}

		public global::UnityEngine.Vector3 center
		{
			get
			{
				return m_Center;
			}
			set
			{
				m_Center = value;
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

		public static global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifierVolume> activeModifiers => s_NavMeshModifiers;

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

		public NavMeshModifierVolume()
		{
			m_Size.x = 4f;
			m_Size.y = 3f;
			m_Size.z = 4f;
			m_Center.x = 0f;
			m_Center.y = 1f;
			m_Center.z = 0f;
			m_AffectedAgents = new global::System.Collections.Generic.List<int>(new int[1] { -1 });
		}
	}
}
