using System;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class SlideNoticeRelationController<V> where V : NoticeViewDataBase
	{
		private ISlideNoticeController[] _relationControllers;

		public void SetRelationNoticeContoller(ISlideNoticeController[] relationContollers)
		{
			_relationControllers = relationContollers;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Enqueue(int index, global::System.Action<int> OnEnqueue)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !IsRelationControllerPlaying(index));
			OnEnqueue?.Invoke(index);
		}

		private bool IsRelationControllerPlaying(int currentIndex)
		{
			ISlideNoticeController[] relationControllers = _relationControllers;
			if (relationControllers != null)
			{
				long num = 0L;
				int num2;
				while (true)
				{
					num2 = relationControllers.Length;
					if (num >= num2)
					{
						return false;
					}
					if (num != (uint)currentIndex)
					{
						if (relationControllers[(nint)num].IsPlaying())
						{
							break;
						}
						relationControllers = _relationControllers;
					}
					num++;
				}
				return num < num2;
			}
			return false;
		}
	}
}
