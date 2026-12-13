using System;
using CP;

namespace Sekai.Mysekai
{
	public abstract class MysekaiSingletonMonoBehaviour<T> : global::CP.SingletonMonoBehaviour<T> where T : global::CP.SingletonMonoBehaviour<T>
	{
		public override void OnInitialize()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.OnInitialize();
			MysekaiSingletonDictionary.Dictionary.Add(this);
		}
	}
}
