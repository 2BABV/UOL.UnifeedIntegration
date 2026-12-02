namespace UOL.SharedCode.WebService
{
	using System;
	using System.Net.Http;

	internal static class HttpClientHelpers
	{
		private static readonly HttpClient Client = new HttpClient();

		internal static TimeSpan DefaultTimeOut => TimeSpan.FromSeconds(100);

		internal static HttpClient GetHttpClient() => Client;

		internal static void SetTimeout(TimeSpan timeSpan)
		{
			Client.Timeout = timeSpan;
		}

		internal static void ResetTimeout()
		{
			SetTimeout(DefaultTimeOut);
		}
	}
}
