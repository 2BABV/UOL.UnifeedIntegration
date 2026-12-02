namespace UOL.SharedCode.Authentication
{
	using System.Net.Http;
	using System.Text;

	using Newtonsoft.Json;

	public static class TokenService
	{
		public static OAuthToken RetrieveToken(string autorizeServer, string postMessage)
		{
			using (var content = new StringContent(postMessage, Encoding.UTF8, "application/x-www-form-urlencoded"))
			using (var response = WebService.HttpClientHelpers.GetHttpClient().PostAsync(autorizeServer, content).ConfigureAwait(false).GetAwaiter().GetResult())
			{
				response.EnsureSuccessStatusCode();
				var responseString = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
				return JsonConvert.DeserializeObject<OAuthToken>(responseString);
			}
		}
	}
}
