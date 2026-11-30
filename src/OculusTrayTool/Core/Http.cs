using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace OculusTrayTool;

public struct DownloadProgress
{
	public long BytesReceived;

	public long TotalBytes;

	public int Percentage => TotalBytes > 0 ? (int)Math.Min(100L, BytesReceived * 100 / TotalBytes) : 0;
}

internal static class Http
{
	private static readonly HttpClient Client = CreateClient();

	private static HttpClient CreateClient()
	{
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		HttpClient client = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(100)
		};
		client.DefaultRequestHeaders.UserAgent.ParseAdd("OculusTrayTool/" + Globals.AppVersion);
		return client;
	}

	public static async Task<(HttpStatusCode Status, string Body)> GetStringAsync(string url, string accept = null, CancellationToken cancellationToken = default)
	{
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
		if (accept != null)
		{
			request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
		}
		using HttpResponseMessage response = await Client.SendAsync(request, cancellationToken).ConfigureAwait(false);
		string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
		return (response.StatusCode, body);
	}

	public static async Task<byte[]> GetBytesAsync(string url, Action<DownloadProgress> progress = null, CancellationToken cancellationToken = default)
	{
		using MemoryStream buffer = new MemoryStream();
		await CopyToAsync(url, buffer, progress, cancellationToken).ConfigureAwait(false);
		return buffer.ToArray();
	}

	public static async Task DownloadFileAsync(string url, string path, Action<DownloadProgress> progress = null, CancellationToken cancellationToken = default)
	{
		using FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
		await CopyToAsync(url, file, progress, cancellationToken).ConfigureAwait(false);
	}

	public static async Task<HttpStatusCode> GetStatusAsync(string url, CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
		return response.StatusCode;
	}

	public static async Task<long?> GetContentLengthAsync(string url, CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
		response.EnsureSuccessStatusCode();
		return response.Content.Headers.ContentLength;
	}

	private static async Task CopyToAsync(string url, Stream destination, Action<DownloadProgress> progress, CancellationToken cancellationToken)
	{
		using HttpResponseMessage response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
		response.EnsureSuccessStatusCode();
		DownloadProgress state = new DownloadProgress
		{
			TotalBytes = response.Content.Headers.ContentLength ?? -1
		};
		using Stream source = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
		byte[] chunk = new byte[81920];
		int read;
		while ((read = await source.ReadAsync(chunk, 0, chunk.Length, cancellationToken).ConfigureAwait(false)) > 0)
		{
			await destination.WriteAsync(chunk, 0, read, cancellationToken).ConfigureAwait(false);
			state.BytesReceived += read;
			progress?.Invoke(state);
		}
	}

	public static (HttpStatusCode Status, string Body) GetString(string url, string accept = null)
	{
		return Task.Run(() => GetStringAsync(url, accept)).GetAwaiter().GetResult();
	}

	public static HttpStatusCode GetStatus(string url)
	{
		return Task.Run(() => GetStatusAsync(url)).GetAwaiter().GetResult();
	}

	public static long? GetContentLength(string url)
	{
		return Task.Run(() => GetContentLengthAsync(url)).GetAwaiter().GetResult();
	}

	public static byte[] GetBytes(string url, Action<DownloadProgress> progress = null)
	{
		return Task.Run(() => GetBytesAsync(url, progress)).GetAwaiter().GetResult();
	}

	public static void DownloadFile(string url, string path, Action<DownloadProgress> progress = null)
	{
		Task.Run(() => DownloadFileAsync(url, path, progress)).GetAwaiter().GetResult();
	}
}
