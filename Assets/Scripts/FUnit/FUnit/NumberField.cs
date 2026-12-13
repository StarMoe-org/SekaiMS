using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace FUnit
{
	public class NumberField<T>
	{
		public delegate bool TryParseFunc(string text, out T result);

		private class Parser
		{
			private readonly TryParseFunc tryParseFunc;

			private readonly global::System.Reflection.MethodInfo methodInfo;

			public Parser(TryParseFunc tryParseFunc)
			{
				if (tryParseFunc != null)
				{
					this.tryParseFunc = tryParseFunc;
				}
				else
				{
					methodInfo = _003C_002Ector_003Eg__FindTryParseFunc_007C0_0();
				}
			}

			public bool TryParse(string text, out T result)
			{
				T val = default;
				T val2 = default;
				TryParseFunc tryParseFunc = this.tryParseFunc;
				if (tryParseFunc != null)
				{
					return tryParseFunc(text, out result);
				}
				object[] array = new object[2] { text, null };
				object obj = methodInfo.Invoke(null, array);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				bool flag = (bool)obj;
				T val3 = default;
				T val4 = default;
				T referenceHolder = default;
				ref T reference = ref referenceHolder;
				if (flag)
				{
					val3 = (T)array[1];
					reference = ref val3;
				}
				else
				{
					val4 = default;
					reference = ref val4;
				}
				result = reference;
				return flag;
			}

			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			internal static global::System.Reflection.MethodInfo _003C_002Ector_003Eg__FindTryParseFunc_007C0_0()
			{
				global::System.Reflection.MethodInfo[] methods = typeof(T).GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public);
				global::System.Reflection.MethodInfo methodInfo;
				if (methods.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						methodInfo = methods[(nint)num];
						if (_003C_002Ector_003Eg__IsTryParseMethod_007C0_1(methodInfo))
						{
							break;
						}
						if (num + 1L < methods.Length)
						{
							num++;
							continue;
						}
						methodInfo = null;
						break;
					}
				}
				else
				{
					methodInfo = null;
				}
				return methodInfo;
			}

			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			internal static bool _003C_002Ector_003Eg__IsTryParseMethod_007C0_1(global::System.Reflection.MethodInfo method)
			{
				if (method.Name == "TryParse")
				{
					if (method.GetParameters().Length != 2)
					{
						return false;
					}
					return method.ReturnType == typeof(bool);
				}
				return false;
			}
		}

		private Parser parser;

		private string textValue;

		private T numericValue;

		public T Value
		{
			get
			{
				return numericValue;
			}
			set
			{
				numericValue = value;
				string text = numericValue.ToString();
				textValue = text;
			}
		}

		public NumberField(T initialValue = default(T), TryParseFunc tryParseFunc = null)
		{
			numericValue = initialValue;
			textValue = numericValue.ToString();
			parser = new Parser(tryParseFunc);
		}

		public void Do(global::UnityEngine.Rect position)
		{
			T result = default;
			string text = global::UnityEngine.GUI.TextField(position, textValue);
			if (!(text == textValue))
			{
				textValue = text;
				Parser parser = this.parser;
				ref string reference = ref textValue;
				if (parser == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (parser.TryParse(reference, out result))
				{
					numericValue = result;
				}
			}
		}
	}
}
