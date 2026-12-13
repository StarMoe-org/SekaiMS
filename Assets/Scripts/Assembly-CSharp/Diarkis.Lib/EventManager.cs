using System;
using System.Collections.Generic;
using System.Threading;

namespace Diarkis.Lib
{
	public class EventManager
	{
		private global::System.Collections.Generic.Queue<global::System.Action> _queue = new global::System.Collections.Generic.Queue<global::System.Action>();

		public void Add(global::System.Action action)
		{
			global::System.Collections.Generic.Queue<global::System.Action> queue = _queue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(queue, ref lockTaken);
				_queue.Enqueue(action);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(queue);
				}
			}
		}

		public void Reset()
		{
			global::System.Collections.Generic.Queue<global::System.Action> queue = _queue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(queue, ref lockTaken);
				Dispatch();
				_queue.Clear();
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(queue);
				}
			}
		}

		public void Dispatch()
		{
			bool lockTaken = default;
			while (true)
			{
				global::System.Collections.Generic.Queue<global::System.Action> queue = _queue;
				global::System.Action action;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(queue, ref lockTaken);
					global::System.Collections.Generic.Queue<global::System.Action> queue2 = _queue;
					action = ((queue2.Count >= 1) ? queue2.Dequeue() : null);
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(queue);
					}
				}
				if (action == null)
				{
					break;
				}
				action();
			}
		}
	}
}
