using System;
using UnityEngine;

namespace FUnit.CharaErrorCheck
{
	[global::System.SerializableAttribute]
	public class ReportItem
	{
		[global::UnityEngine.SerializeField]
		private string message;

		[global::UnityEngine.SerializeField]
		private UnityEngine.Object context;

		public string Message
		{
			get
			{
				return message;
			}
			set
			{
				message = value;
			}
		}

		public UnityEngine.Object Context
		{
			get
			{
				return context;
			}
			set
			{
				context = value;
			}
		}

		public ReportItem()
		{
			message = "";
			context = null;
		}

		public ReportItem(UnityEngine.Object unityObject)
		{
			message = "<b><color=yellow>" + unityObject.name + "</color></b>";
			context = unityObject;
		}

		public ReportItem(string message, UnityEngine.Object unityObject = null)
		{
			this.message = message;
			context = unityObject;
		}

		public void SelectContext()
		{
		}

		public override string ToString()
		{
			return message;
		}
	}
}
