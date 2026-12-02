namespace UOL.SharedCode.Web
{
	using System;
	using System.Net;
	using System.Text;
	using System.Threading.Tasks;

	public class LoopbackHttpListener : IDisposable
	{
		private const int DefaultTimeout = 60 * 5; // 5 mins (in seconds)

		private readonly TaskCompletionSource<string> source = new TaskCompletionSource<string>();
		private readonly string listenerPrefix;
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Code Quality", "IDE0069:Disposable fields should be disposed", Justification = "Close is used")]
		private HttpListener listener;

		public LoopbackHttpListener(string listenerPrefix)
		{
			this.listenerPrefix = listenerPrefix;
		}

		public async void Start()
		{
			listener = new HttpListener();
			listener.Prefixes.Add(listenerPrefix);
			listener.Start();

			// wait for the authorization response.
			var context = await listener.GetContextAsync().ConfigureAwait(false);
			SetResult(context.Request.Url.ToString(), context);
			listener.Stop();
		}

		public void Dispose()
		{
			Task.Run(async () =>
			{
				await Task.Delay(500);
				listener.Close();
			});
		}

		internal Task<string> WaitForCallbackAsync(int timeoutInSeconds = DefaultTimeout)
		{
			Task.Run(async () =>
			{
				await Task.Delay(timeoutInSeconds * 1000);
				source.TrySetCanceled();
			});

			return source.Task;
		}

		private void SetResult(string value, HttpListenerContext ctx)
		{
			try
			{
				ctx.Response.StatusCode = 200;
				ctx.Response.ContentType = "text/html";
				string responseString = string.Format("<html><head><meta http-equiv='refresh' content='20;url=https://www.2ba.nl/uob'></head><body><strong>Authenticatie geslaagd. U kunt dit scherm sluiten en terugkeren naar de applicatie!</strong></body></html>");
				var buffer = Encoding.UTF8.GetBytes(responseString);
				ctx.Response.ContentLength64 = buffer.Length;
				var responseOutput = ctx.Response.OutputStream;
				responseOutput.Write(buffer, 0, buffer.Length);
				responseOutput.Close();

				source.TrySetResult(value);
			}
			catch
			{
				ctx.Response.StatusCode = 400;
				ctx.Response.ContentType = "text/html";
				string responseString = string.Format("<h1>Invalid request.</h1>");
				var buffer = Encoding.UTF8.GetBytes(responseString);
				ctx.Response.ContentLength64 = buffer.Length;
				var responseOutput = ctx.Response.OutputStream;
				responseOutput.Write(buffer, 0, buffer.Length);
				responseOutput.Close();
			}
		}
	}
}