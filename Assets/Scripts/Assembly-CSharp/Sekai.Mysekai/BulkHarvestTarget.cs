namespace Sekai.Mysekai
{
	public struct BulkHarvestTarget
	{
		private HarvestObjectPresenter _HarvestObjectPresenter;

		private int _MysekaiSiteBulkHarvestTargetId;

		private int _Seq;

		private float _SqrDistance;

		private int _ConsumedStamina;

		public HarvestObjectPresenter HarvestObjectPresenter => _HarvestObjectPresenter;

		public int MysekaiSiteBulkHarvestTargetId => _MysekaiSiteBulkHarvestTargetId;

		public int Seq => _Seq;

		public float SqrDistance => _SqrDistance;

		public int ConsumedStamina => _ConsumedStamina;

		public BulkHarvestTarget(HarvestObjectPresenter harvestObjectPresenter, int mysekaiSiteBulkHarvestTargetId, int seq, float sqrDistance, int consumedStamina = 0)
		{
			this._HarvestObjectPresenter = harvestObjectPresenter;
			this._MysekaiSiteBulkHarvestTargetId = mysekaiSiteBulkHarvestTargetId;
			this._Seq = seq;
			this._SqrDistance = sqrDistance;
			this._ConsumedStamina = consumedStamina;
		}

		public BulkHarvestTarget WithConsumedStamina(int consumedStamina)
		{
			HarvestObjectPresenter harvestObjectPresenter = _HarvestObjectPresenter;
			int mysekaiSiteBulkHarvestTargetId = _MysekaiSiteBulkHarvestTargetId;
			int seq = _Seq;
			float sqrDistance = _SqrDistance;
			return new BulkHarvestTarget
			{
				_HarvestObjectPresenter = harvestObjectPresenter,
				_MysekaiSiteBulkHarvestTargetId = mysekaiSiteBulkHarvestTargetId,
				_Seq = seq,
				_SqrDistance = sqrDistance,
				_ConsumedStamina = consumedStamina
			};
		}
	}
}
