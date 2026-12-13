using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FUnit.StringQueueExtensions;
using UnityEngine;

namespace FUnit
{
	public static class SpringSetupComponentDefiners
	{
		public class ComponentDefiner
		{
			protected readonly global::System.Type componentType;

			public ComponentDefiner(global::System.Type newType)
			{
				componentType = newType;
			}

			public bool TryToAppendDefinition(global::System.Text.StringBuilder builder, global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.Component component = rootObject.GetComponent(componentType);
				bool flag = component != null;
				if (flag)
				{
					AppendDefinition(builder, component);
				}
				return flag;
			}

			public void AppendDefinition(global::System.Text.StringBuilder builder, global::UnityEngine.Component component)
			{
				AppendRecordItem(builder, GetTypeToken());
				AppendProperties(builder, component);
			}

			public global::UnityEngine.Component BuildFromDefinition(global::UnityEngine.GameObject owner, global::System.Collections.Generic.Queue<string> definitionItems)
			{
				if (definitionItems.Peek() != GetTypeToken())
				{
					return null;
				}
				string text = definitionItems.Dequeue();
				try
				{
					return InternalBuildFromDefinition(owner, definitionItems);
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"{GetTypeToken()} 読み込みエラー\n\n{arg}");
					return null;
				}
			}

			protected virtual string GetTypeToken()
			{
				return componentType.ToString();
			}

			protected virtual void AppendProperties(global::System.Text.StringBuilder builder, global::UnityEngine.Component component)
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append(string.Join(",", UnityComponentStringListBuilder.BuildBuilderStringList(component).ToArray()));
				builder.Append(",");
			}

			protected static void AppendRecordItem<T>(global::System.Text.StringBuilder builder, T item, char separator = ',')
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append(item);
				builder.Append(separator);
			}

			protected static string GetComponentName(global::UnityEngine.Component component)
			{
				if (component != null)
				{
					return component.name;
				}
				return "";
			}

			protected virtual global::UnityEngine.Component InternalBuildFromDefinition(global::UnityEngine.GameObject owner, global::System.Collections.Generic.Queue<string> definitionItems)
			{
				return global::FUnit.StringQueueExtensions.ObjectBuilder.DequeueComponent(rootObject: owner.transform.root.gameObject, queue: definitionItems, type: componentType);
			}
		}

		public static global::System.Collections.Generic.IList<global::FUnit.SpringSetupComponentDefiners.ComponentDefiner> GetComponentDefiners()
		{
			return new ComponentDefiner[3]
			{
				new ComponentDefiner(typeof(HighLeg)),
				new ComponentDefiner(typeof(LookAt)),
				new ComponentDefiner(typeof(MatchVectorToObjects))
			};
		}
	}
}
