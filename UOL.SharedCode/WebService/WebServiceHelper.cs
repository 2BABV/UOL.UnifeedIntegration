namespace UOL.SharedCode.WebService
{
	using System.IO;
	using System.Net.Http;
	using System.Net.Http.Headers;
	using System.Text;
	using System.Threading.Tasks;

	public class WebServiceHelper
	{
		public static string GetJson(string url, string accessToken)
		{
			using var request = new HttpRequestMessage(HttpMethod.Get, url);
			request.Headers.Add("Authorization", $"Bearer {accessToken}");

			using var response = HttpClientHelpers.GetHttpClient().Send(request);
			response.EnsureSuccessStatusCode();
			using var reader = new StreamReader(response.Content.ReadAsStream());
			return reader.ReadToEnd();
		}

		public static async Task<string> PostJson(string url, string accessToken, string jsonData)
		{
			using (var request = new HttpRequestMessage(HttpMethod.Post, url))
			{
				request.Content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				if (!string.IsNullOrEmpty(accessToken))
				{
					request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
				}

				using (var response = await HttpClientHelpers.GetHttpClient().SendAsync(request))
				{
					return await response.Content.ReadAsStringAsync();
				}
			}
		}
	}
}
