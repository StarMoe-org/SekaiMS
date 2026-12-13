using System;
using System.Collections.Generic;

namespace UnityEngine.AI
{
	[global::UnityEngine.HelpURLAttribute("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
	[global::UnityEngine.DefaultExecutionOrder(-101)]
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.AddComponentMenu("Navigation/NavMeshLink", 33)]
	public class NavMeshLink : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private int m_AgentTypeID;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_StartPoint;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_EndPoint;

		[global::UnityEngine.SerializeField]
		private float m_Width;

		[global::UnityEngine.SerializeField]
		private int m_CostModifier = -1;

		[global::UnityEngine.SerializeField]
		private bool m_Bidirectional = true;

		[global::UnityEngine.SerializeField]
		private bool m_AutoUpdatePosition;

		[global::UnityEngine.SerializeField]
		private int m_Area;

		private NavMeshLinkInstance m_LinkInstance;

		private global::UnityEngine.Vector3 m_LastPosition;

		private global::UnityEngine.Quaternion m_LastRotation;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshLink> s_Tracked = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshLink>();

		public int agentTypeID
		{
			get
			{
				return m_AgentTypeID;
			}
			set
			{
				m_AgentTypeID = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public global::UnityEngine.Vector3 startPoint
		{
			get
			{
				return m_StartPoint;
			}
			set
			{
				m_StartPoint = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public global::UnityEngine.Vector3 endPoint
		{
			get
			{
				return m_EndPoint;
			}
			set
			{
				m_EndPoint = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public float width
		{
			get
			{
				return m_Width;
			}
			set
			{
				m_Width = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public int costModifier
		{
			get
			{
				return m_CostModifier;
			}
			set
			{
				m_CostModifier = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public bool bidirectional
		{
			get
			{
				return m_Bidirectional;
			}
			set
			{
				m_Bidirectional = value;
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		public bool autoUpdate
		{
			get
			{
				return m_AutoUpdatePosition;
			}
			set
			{
				SetAutoUpdate(value);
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
				m_LinkInstance.Remove();
				AddLink();
			}
		}

		private void OnEnable()
		{
			AddLink();
			if (m_AutoUpdatePosition && m_LinkInstance.valid)
			{
				AddTracking(this);
			}
		}

		private void OnDisable()
		{
			RemoveTracking(this);
			m_LinkInstance.Remove();
		}

		public void UpdateLink()
		{
			m_LinkInstance.Remove();
			AddLink();
		}

		private static void AddTracking(NavMeshLink link)
		{
			if (s_Tracked.Count == 0)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(UpdateTrackedInstances));
				if (obj is not null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
				if ((NavMesh.onPreUpdate = obj as NavMesh.OnNavMeshPreUpdate) != null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
			}
			s_Tracked.Add(link);
		}

		private static void RemoveTracking(NavMeshLink link)
		{
			bool flag = s_Tracked.Remove(link);
			if (s_Tracked.Count == 0)
			{
				global::System.Delegate obj = global::System.Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(UpdateTrackedInstances));
				if (obj is not null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
				if ((NavMesh.onPreUpdate = obj as NavMesh.OnNavMeshPreUpdate) != null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
			}
		}

		private void SetAutoUpdate(bool value)
		{
			if (m_AutoUpdatePosition != value)
			{
				m_AutoUpdatePosition = value;
				if (value)
				{
					AddTracking(this);
				}
				else
				{
					RemoveTracking(this);
				}
			}
		}

		private void AddLink()
		{
			global::UnityEngine.Vector3 startPosition = m_StartPoint;
			m_LinkInstance = NavMesh.AddLink(new NavMeshLinkData
			{
				startPosition = startPosition,
				endPosition = m_EndPoint,
				width = m_Width,
				costModifier = m_CostModifier,
				bidirectional = m_Bidirectional,
				area = m_Area,
				agentTypeID = m_AgentTypeID
			}, transform.position, transform.rotation);
			if (m_LinkInstance.valid)
			{
				m_LinkInstance.owner = this;
			}
			m_LastPosition = transform.position;
			m_LastRotation = transform.rotation;
		}

		private bool HasTransformChanged()
		{
			float x = m_LastPosition.x;
			float y = m_LastPosition.y;
			float z = m_LastPosition.z;
			global::UnityEngine.Vector3 position = transform.position;
			if (!((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)) < 9.9999994E-11f))
			{
				return true;
			}
			float x2 = m_LastRotation.x;
			float y2 = m_LastRotation.y;
			float z2 = m_LastRotation.z;
			float w = m_LastRotation.w;
			global::UnityEngine.Quaternion rotation = transform.rotation;
			return !(w * rotation.w + (z2 * rotation.z + (x2 * rotation.x + y2 * rotation.y)) > 0.999999f);
		}

		private void OnDidApplyAnimationProperties()
		{
			m_LinkInstance.Remove();
			AddLink();
		}

		private static void UpdateTrackedInstances()
		{
			foreach (NavMeshLink item in s_Tracked)
			{
				if (item.HasTransformChanged())
				{
					item.m_LinkInstance.Remove();
					item.AddLink();
				}
			}
		}

		public NavMeshLink()
		{
			m_StartPoint.x = 0f;
			m_StartPoint.y = 0f;
			m_StartPoint.z = -2.5f;
			m_EndPoint.x = 0f;
			m_EndPoint.y = 0f;
			m_EndPoint.z = 2.5f;
			m_LastPosition = global::UnityEngine.Vector3.zero;
			m_LastRotation = global::UnityEngine.Quaternion.identity;
		}
	}
}
