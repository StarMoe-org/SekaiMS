using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public struct BulkHarvestExecuteResult
	{
		private global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse _Response;

		private string _ErrorCode;

		public global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse Response => _Response;

		public string ErrorCode => _ErrorCode;

		public bool IsSuccess => _Response != null;

		public bool IsPassInvalid => _ErrorCode == "mysekai_colorful_pass_invalid";

		public BulkHarvestExecuteResult(global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse response, string errorCode)
		{
			this._Response = response;
			this._ErrorCode = errorCode;
		}
	}
}
