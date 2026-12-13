using MagicaCloth;

namespace Sekai.Mysekai
{
	public class MysekaiMagicaClothManager : MysekaiSingletonMonoBehaviour<MysekaiMagicaClothManager>
	{
		private bool _isSuspend;

		private int _suspendRemainCount;

		public void RequestReset()
		{
			_isSuspend = true;
			_suspendRemainCount = 2;
		}

		public void RequestSuspend(int frame = 1)
		{
			_isSuspend = true;
			_suspendRemainCount = frame;
		}

		private void Update()
		{
			UpdateSuspend();
		}

		private void UpdateSuspend()
		{
			if (_isSuspend)
			{
				int suspendRemainCount = _suspendRemainCount;
				global::MagicaCloth.MagicaPhysicsManager magicaPhysicsManager = global::MagicaCloth.CreateSingleton<global::MagicaCloth.MagicaPhysicsManager>.Instance;
				if (suspendRemainCount > 0)
				{
					magicaPhysicsManager.enabled = false;
				}
				else
				{
					magicaPhysicsManager.enabled = true;
					_isSuspend = false;
				}
				_suspendRemainCount += -1;
			}
		}
	}
}
