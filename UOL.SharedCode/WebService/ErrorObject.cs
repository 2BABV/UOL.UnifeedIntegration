namespace UOL.SharedCode.WebService
{
	using Newtonsoft.Json;

	internal class ErrorObject
	{
		// Disable warning 649 as private fields are filled by JSON deserialization
	#pragma warning disable 649
		[JsonProperty("IsError")]
#pragma warning disable IDE0044 // Add readonly modifier
		private bool isError;
#pragma warning restore IDE0044 // Add readonly modifier

		[JsonProperty("ErrorMessage")]
#pragma warning disable IDE0044 // Add readonly modifier
		private string errorMessage;
#pragma warning restore IDE0044 // Add readonly modifier

		[JsonProperty("Status")]
#pragma warning disable IDE0044 // Add readonly modifier
		private string status;
#pragma warning restore IDE0044 // Add readonly modifier
#pragma warning restore 649

		public bool IsError
		{
			get { return this.isError; }
		}

		public string ErrorMessage
		{
			get { return this.errorMessage; }
		}

		public string Status
		{
			get { return this.status; }
		}
	}
}
