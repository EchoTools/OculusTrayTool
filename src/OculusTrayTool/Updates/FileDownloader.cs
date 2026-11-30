using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace OculusTrayTool;

public class FileDownloader : IDisposable
{
	private const int DEFAULT_DECIMALS = 2;

	private const int DEFAULT_SPEED_SAMPLES = 10;

	private CancellationTokenSource m_cancellation;

	private List<DownloadFileNode> m_downloadFileList;

	private int m_fileIndex;

	private long m_totalBytesReceived;

	private long m_totalBytesToReceive;

	private long m_lastBytesReceived;

	private Stopwatch m_speedStopwatch;

	private int m_speedSampleIndex;

	private double[] m_speedSampleArray;

	private double m_downloadSpeed;

	private bool m_disposed;

	public int FileIndex => m_fileIndex;

	public int FileCount => m_downloadFileList.Count;

	public double DownloadSpeed => m_downloadSpeed;

	public event EventHandler<FileDownloadProgressChangedEventArgs> FileDownloadProgressChanged;

	public event EventHandler<FileDownloadErrorEventArgs> FileDownloadError;

	public event EventHandler<FileDownloadEventArgs> FileDownloadStarted;

	public event EventHandler<FileDownloadEventArgs> FileDownloadCancelled;

	public event EventHandler<FileDownloadEventArgs> FileDownloadCompleted;

	public event EventHandler<EventArgs> AllFilesDownloadCompleted;

	public FileDownloader(List<DownloadFileNode> downloadFileList)
	{
		m_speedStopwatch = new Stopwatch();
		m_speedSampleArray = new double[11];
		m_downloadFileList = new List<DownloadFileNode>();
		m_downloadFileList.AddRange(downloadFileList);
		foreach (DownloadFileNode downloadFile in downloadFileList)
		{
			long contentLength = 0L;
			if (TryGetUrlContentLength(downloadFile, ref contentLength))
			{
				downloadFile.TotalBytes = contentLength;
				m_totalBytesToReceive += contentLength;
			}
		}
	}

	public bool Start()
	{
		if (AreAllFileDownloadCompleted())
		{
			return false;
		}
		m_cancellation = new CancellationTokenSource();
		CancellationToken token = m_cancellation.Token;
		Task.Run(() => DownloadAllAsync(token));
		return true;
	}

	public bool Cancel()
	{
		lock (m_downloadFileList)
		{
			if (m_cancellation == null)
			{
				return false;
			}
			m_cancellation.Cancel();
			m_downloadFileList.Clear();
		}
		return true;
	}

	private async Task DownloadAllAsync(CancellationToken cancellationToken)
	{
		while (true)
		{
			DownloadFileNode downloadFileNode;
			lock (m_downloadFileList)
			{
				if (AreAllFileDownloadCompleted())
				{
					break;
				}
				downloadFileNode = m_downloadFileList[m_fileIndex];
			}
			await DownloadFileAsync(downloadFileNode, cancellationToken).ConfigureAwait(false);
			m_totalBytesReceived += downloadFileNode.TotalBytes;
			m_fileIndex++;
		}
		AllFilesDownloadCompleted?.Invoke(this, EventArgs.Empty);
	}

	private async Task DownloadFileAsync(DownloadFileNode downloadFileNode, CancellationToken cancellationToken)
	{
		try
		{
			m_lastBytesReceived = 0L;
			m_speedStopwatch.Restart();
			Task<byte[]> download = Http.GetBytesAsync(downloadFileNode.SourceUrl, (DownloadProgress progress) => OnDownloadProgressChanged(downloadFileNode, progress), cancellationToken);
			FileDownloadStarted?.Invoke(this, new FileDownloadEventArgs(downloadFileNode));
			byte[] data = await download.ConfigureAwait(false);
			if (!Directory.Exists(downloadFileNode.DestinationFolder))
			{
				Directory.CreateDirectory(downloadFileNode.DestinationFolder);
			}
			string text = Path.Combine(downloadFileNode.DestinationFolder, downloadFileNode.FileName);
			File.WriteAllBytes(text, data);
			if (new FileInfo(text).Length == 0)
			{
				File.Delete(text);
			}
			else
			{
				FileDownloadCompleted?.Invoke(this, new FileDownloadEventArgs(downloadFileNode));
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			FileDownloadCancelled?.Invoke(this, new FileDownloadEventArgs(downloadFileNode));
		}
		catch (Exception ex)
		{
			FileDownloadError?.Invoke(this, new FileDownloadErrorEventArgs(downloadFileNode, ex));
		}
	}

	private bool AreAllFileDownloadCompleted()
	{
		lock (m_downloadFileList)
		{
			return m_downloadFileList.Count == 0 || m_fileIndex >= m_downloadFileList.Count;
		}
	}

	private void UpdateDownloadSpeed(long bytesReceived)
	{
		m_speedStopwatch.Stop();
		double num = Math.Max(m_speedStopwatch.Elapsed.TotalMilliseconds, 1.0);
		long num2 = bytesReceived - m_lastBytesReceived;
		m_lastBytesReceived = bytesReceived;
		double num3 = (double)num2 / (num / 1000.0);
		m_speedSampleArray[m_speedSampleIndex % 10] = num3;
		m_speedSampleIndex++;
		double num4 = 0.0;
		for (int i = 0; i < m_speedSampleArray.Length; i++)
		{
			num4 += m_speedSampleArray[i];
		}
		m_downloadSpeed = num4 / (double)m_speedSampleArray.Length;
		m_speedStopwatch.Reset();
		m_speedStopwatch.Start();
	}

	private bool TryGetUrlContentLength(DownloadFileNode downloadFileNode, ref long contentLength)
	{
		contentLength = 0L;
		try
		{
			contentLength = Http.GetContentLength(downloadFileNode.SourceUrl) ?? -1;
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void OnDownloadProgressChanged(DownloadFileNode downloadFileNode, DownloadProgress progress)
	{
		if (downloadFileNode.TotalBytes == 0)
		{
			downloadFileNode.TotalBytes = progress.TotalBytes;
			m_totalBytesToReceive += progress.TotalBytes;
		}
		UpdateDownloadSpeed(progress.BytesReceived);
		FileDownloadProgressChangedEventArgs e = new FileDownloadProgressChangedEventArgs(downloadFileNode);
		e.CurrentBytesReceived = progress.BytesReceived;
		e.CurrentTotalBytesToReceive = progress.TotalBytes;
		e.CurrentProgressPercentage = progress.Percentage;
		e.TotalBytesReceived = m_totalBytesReceived + progress.BytesReceived;
		e.TotalBytesToReceive = m_totalBytesToReceive;
		e.TotalProgressPercentage = MathTools.Clamp((int)Math.Round((double)e.TotalBytesReceived / (double)m_totalBytesToReceive * 100.0), 0, 100);
		e.DownloadSpeed = m_downloadSpeed;
		FileDownloadProgressChanged?.Invoke(this, e);
	}

	public static string FormatSizeBinary(long size)
	{
		return FormatSizeBinary(size, 2);
	}

	public static string FormatSizeBinary(long size, int decimals)
	{
		string[] array = new string[9] { "B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB", "ZiB", "YiB" };
		double num = size;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length)
		{
			num /= 1024.0;
			num2 = (num2 + 1);
		}
		return $"{Math.Round(num, decimals)} {array[num2]}";
	}

	public static string FormatSizeDecimal(long size)
	{
		return FormatSizeDecimal(size, 2);
	}

	public static string FormatSizeDecimal(long size, int decimals)
	{
		string[] array = new string[9] { "B", "kB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };
		double num = size;
		int num2 = 0;
		while (num >= 1000.0 && num2 < array.Length)
		{
			num /= 1000.0;
			num2 = (num2 + 1);
		}
		return $"{Math.Round(num, decimals)} {array[num2]}";
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		this.Dispose();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_disposed && disposing)
		{
			Cancel();
		}
		m_disposed = true;
	}
}
