using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using AutoUpdaterHT.Properties;

namespace AutoUpdaterHT;

internal class DownloadUpdateDialog : Form
{
	private readonly string _downloadURL;

	private string _tempFile;

	private MyWebClient _webClient;

	private DateTime _startedAt;

	private IContainer components;

	private PictureBox pictureBoxIcon;

	private ProgressBar progressBar;

	private Label labelInformation;

	private Label labelSize;

	private Panel panel1;

	private Panel panel2;

	private TableLayoutPanel tableLayoutPanel1;

	private TableLayoutPanel tableLayoutPanel2;

	public DownloadUpdateDialog(string string_0)
	{
		InitializeComponent();
		base.Width = (int)((double)Screen.PrimaryScreen.Bounds.Width / 4.0);
		base.Height = (int)((double)Screen.PrimaryScreen.Bounds.Height / 5.0);
		_downloadURL = string_0;
	}

	private void DownloadUpdateDialogLoad(object sender, EventArgs e)
	{
		_webClient = new MyWebClient
		{
			CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore)
		};
		if (AutoUpdater.Proxy != null)
		{
			_webClient.Proxy = AutoUpdater.Proxy;
		}
		Uri address = new Uri(_downloadURL);
		if (string.IsNullOrEmpty(AutoUpdater.DownloadPath))
		{
			_tempFile = Path.GetTempFileName();
		}
		else
		{
			_tempFile = Path.Combine(AutoUpdater.DownloadPath, $"{Guid.NewGuid()}.tmp");
			if (!Directory.Exists(AutoUpdater.DownloadPath))
			{
				Directory.CreateDirectory(AutoUpdater.DownloadPath);
			}
		}
		_webClient.DownloadProgressChanged += OnDownloadProgressChanged;
		_webClient.DownloadFileCompleted += WebClientOnDownloadFileCompleted;
		_webClient.DownloadFileAsync(address, _tempFile);
	}

	private void OnDownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
	{
		if (_startedAt == default(DateTime))
		{
			_startedAt = DateTime.Now;
		}
		else
		{
			long num = (long)(DateTime.Now - _startedAt).TotalSeconds;
			if (num > 0L)
			{
				long byteCount = e.BytesReceived / num;
				labelInformation.Text = $"Downloading at {BytesToString(byteCount)}/s";
			}
		}
		labelSize.Text = BytesToString(e.BytesReceived) + " / " + BytesToString(e.TotalBytesToReceive);
		progressBar.Value = e.ProgressPercentage;
	}

	private void WebClientOnDownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
	{
		if (e.Cancelled)
		{
			return;
		}
		if (e.Error != null)
		{
			MessageBox.Show(e.Error.Message, e.Error.GetType().ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_webClient = null;
			Close();
			return;
		}
		if (!string.IsNullOrEmpty(AutoUpdater.Checksum) && !CompareChecksum(_tempFile, AutoUpdater.Checksum))
		{
			_webClient = null;
			Close();
			return;
		}
		string text = _webClient.ResponseHeaders["Content-Disposition"] ?? string.Empty;
		string text2;
		if (string.IsNullOrEmpty(text))
		{
			text2 = Path.GetFileName(_webClient.ResponseUri.LocalPath);
		}
		else
		{
			text2 = TryToFindFileName(text, "filename=");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = TryToFindFileName(text, "filename*=UTF-8''");
			}
		}
		string text3 = Path.Combine(string.IsNullOrEmpty(AutoUpdater.DownloadPath) ? Path.GetTempPath() : AutoUpdater.DownloadPath, text2);
		try
		{
			if (File.Exists(text3))
			{
				File.Delete(text3);
			}
			File.Move(_tempFile, text3);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, ex.GetType().ToString(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_webClient = null;
			Close();
			return;
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = text3,
			UseShellExecute = true,
			Arguments = AutoUpdater.InstallerArgs.Replace("%path%", Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName))
		};
		string extension = Path.GetExtension(text3);
		if (extension.Equals(".zip", StringComparison.OrdinalIgnoreCase))
		{
			string text4 = Path.Combine(Path.GetDirectoryName(text3), "ZipExtractor.exe");
			File.WriteAllBytes(text4, Resources.ZipExtractor);
			StringBuilder stringBuilder = new StringBuilder("\"" + text3 + "\" \"" + Process.GetCurrentProcess().MainModule.FileName + "\"");
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				if (i.Equals(1))
				{
					stringBuilder.Append(" \"");
				}
				stringBuilder.Append(commandLineArgs[i]);
				stringBuilder.Append(i.Equals(commandLineArgs.Length - 1) ? "\"" : " ");
			}
			processStartInfo = new ProcessStartInfo
			{
				FileName = text4,
				UseShellExecute = true,
				Arguments = stringBuilder.ToString()
			};
		}
		else if (extension.Equals(".msi", StringComparison.OrdinalIgnoreCase))
		{
			processStartInfo = new ProcessStartInfo
			{
				FileName = "msiexec",
				Arguments = "/i \"" + text3 + "\""
			};
			if (!string.IsNullOrEmpty(AutoUpdater.InstallerArgs))
			{
				ProcessStartInfo processStartInfo2 = processStartInfo;
				processStartInfo2.Arguments = processStartInfo2.Arguments + " " + AutoUpdater.InstallerArgs;
			}
		}
		if (AutoUpdater.RunUpdateAsAdmin)
		{
			processStartInfo.Verb = "runas";
		}
		try
		{
			Process.Start(processStartInfo);
		}
		catch (Win32Exception ex2)
		{
			_webClient = null;
			if (ex2.NativeErrorCode != 1223)
			{
				throw;
			}
		}
		Close();
	}

	private static string BytesToString(long byteCount)
	{
		string[] array = new string[7] { "B", "KB", "MB", "GB", "TB", "PB", "EB" };
		if (byteCount == 0L)
		{
			return "0" + array[0];
		}
		long num = Math.Abs(byteCount);
		int num2 = Convert.ToInt32(Math.Floor(Math.Log(num, 1024.0)));
		double num3 = Math.Round((double)num / Math.Pow(1024.0, num2), 1);
		return ((double)Math.Sign(byteCount) * num3).ToString(CultureInfo.InvariantCulture) + " " + array[num2];
	}

	private static string TryToFindFileName(string contentDisposition, string lookForFileName)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(contentDisposition))
		{
			int num = contentDisposition.IndexOf(lookForFileName, StringComparison.CurrentCultureIgnoreCase);
			if (num >= 0)
			{
				text = contentDisposition.Substring(num + lookForFileName.Length);
			}
			if (text.StartsWith("\""))
			{
				string text2 = text.Substring(1, text.Length - 1);
				int num2 = text2.IndexOf("\"", StringComparison.CurrentCultureIgnoreCase);
				if (num2 != -1)
				{
					text = text2.Substring(0, num2);
				}
			}
		}
		return text;
	}

	private static bool CompareChecksum(string fileName, string checksum)
	{
		using HashAlgorithm hashAlgorithm = HashAlgorithm.Create(AutoUpdater.HashingAlgorithm);
		using FileStream inputStream = File.OpenRead(fileName);
		if (hashAlgorithm != null)
		{
			if (BitConverter.ToString(hashAlgorithm.ComputeHash(inputStream)).Replace("-", string.Empty).ToLowerInvariant() == checksum.ToLower())
			{
				return true;
			}
			MessageBox.Show("File integrity check failed and reported some errors.", "Checksum differs", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (AutoUpdater.ReportErrors)
		{
			MessageBox.Show("Hash algorithm provided in the XML file is not supported.", "Unsupported Hash Algorithm", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		return false;
	}

	private void DownloadUpdateDialog_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (_webClient == null)
		{
			base.DialogResult = DialogResult.Cancel;
		}
		else if (_webClient.IsBusy)
		{
			_webClient.CancelAsync();
			base.DialogResult = DialogResult.Cancel;
		}
		else
		{
			base.DialogResult = DialogResult.OK;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(AutoUpdaterHT.DownloadUpdateDialog));
		this.pictureBoxIcon = new System.Windows.Forms.PictureBox();
		this.progressBar = new System.Windows.Forms.ProgressBar();
		this.labelInformation = new System.Windows.Forms.Label();
		this.labelSize = new System.Windows.Forms.Label();
		this.panel1 = new System.Windows.Forms.Panel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		((System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).BeginInit();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		base.SuspendLayout();
		componentResourceManager.ApplyResources(this.pictureBoxIcon, "pictureBoxIcon");
		this.pictureBoxIcon.Image = AutoUpdaterHT.Properties.Resources.download_32;
		this.pictureBoxIcon.Name = "pictureBoxIcon";
		this.pictureBoxIcon.TabStop = false;
		componentResourceManager.ApplyResources(this.progressBar, "progressBar");
		this.progressBar.Name = "progressBar";
		componentResourceManager.ApplyResources(this.labelInformation, "labelInformation");
		this.labelInformation.Name = "labelInformation";
		componentResourceManager.ApplyResources(this.labelSize, "labelSize");
		this.labelSize.Name = "labelSize";
		this.panel1.Controls.Add(this.pictureBoxIcon);
		componentResourceManager.ApplyResources(this.panel1, "panel1");
		this.panel1.Name = "panel1";
		this.panel2.Controls.Add(this.tableLayoutPanel1);
		componentResourceManager.ApplyResources(this.panel2, "panel2");
		this.panel2.Name = "panel2";
		componentResourceManager.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
		this.tableLayoutPanel1.Controls.Add(this.progressBar, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		componentResourceManager.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
		this.tableLayoutPanel2.Controls.Add(this.labelInformation, 0, 0);
		this.tableLayoutPanel2.Controls.Add(this.labelSize, 1, 0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		componentResourceManager.ApplyResources(this, "$this");
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DownloadUpdateDialog";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(DownloadUpdateDialog_FormClosing);
		base.Load += new System.EventHandler(DownloadUpdateDialogLoad);
		((System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).EndInit();
		this.panel1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		base.ResumeLayout(false);
	}
}
