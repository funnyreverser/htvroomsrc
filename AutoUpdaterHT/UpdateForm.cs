using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using AutoUpdaterHT.Properties;
using Microsoft.Win32;

namespace AutoUpdaterHT;

internal class UpdateForm : Form
{
	private IContainer components;

	private Button buttonRemindLater;

	private Button buttonUpdate;

	private Button buttonSkip;

	private WebBrowser webBrowser;

	private Label labelUpdate;

	private Label labelDescription;

	private Label labelReleaseNotes;

	private PictureBox pictureBoxIcon;

	private Panel panel1;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel2;

	private Panel panel4;

	private TableLayoutPanel tableLayoutPanel2;

	private Panel panel3;

	private bool HideReleaseNotes { get; set; }

	public sealed override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	public UpdateForm()
	{
		InitializeComponent();
		base.Width = (int)((double)Screen.PrimaryScreen.Bounds.Width / 2.0);
		base.Height = (int)((double)Screen.PrimaryScreen.Bounds.Height / 2.0);
		labelDescription.MaximumSize = new Size((int)((double)base.Width / 1.5), 0);
		UseLatestIE();
		buttonSkip.Visible = AutoUpdater.ShowSkipButton;
		buttonRemindLater.Visible = AutoUpdater.ShowRemindLaterButton;
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(UpdateForm));
		Text = string.Format(componentResourceManager.GetString("$this.Text", CultureInfo.CurrentCulture), AutoUpdater.AppTitle, AutoUpdater.CurrentVersion);
		labelUpdate.Text = string.Format(componentResourceManager.GetString("labelUpdate.Text", CultureInfo.CurrentCulture), AutoUpdater.AppTitle);
		labelDescription.Text = string.Format(componentResourceManager.GetString("labelDescription.Text", CultureInfo.CurrentCulture), AutoUpdater.AppTitle, AutoUpdater.CurrentVersion, AutoUpdater.InstalledVersion);
		if (string.IsNullOrEmpty(AutoUpdater.ChangelogURL))
		{
			HideReleaseNotes = true;
			int num = labelReleaseNotes.Height + webBrowser.Height;
			labelReleaseNotes.Hide();
			webBrowser.Hide();
			base.Height -= num;
			buttonSkip.Location = new Point(buttonSkip.Location.X, buttonSkip.Location.Y - num);
			buttonRemindLater.Location = new Point(buttonRemindLater.Location.X, buttonRemindLater.Location.Y - num);
			buttonUpdate.Location = new Point(buttonUpdate.Location.X, buttonUpdate.Location.Y - num);
		}
	}

	private void UseLatestIE()
	{
		int num = 0;
		switch (webBrowser.Version.Major)
		{
		case 7:
			num = 7000;
			break;
		case 8:
			num = 8888;
			break;
		case 9:
			num = 9999;
			break;
		case 10:
			num = 10001;
			break;
		case 11:
			num = 11001;
			break;
		}
		if (num != 0)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_BROWSER_EMULATION", writable: true))
			{
				registryKey?.SetValue(Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName), num, RegistryValueKind.DWord);
			}
		}
	}

	private void UpdateFormLoad(object sender, EventArgs e)
	{
		if (!HideReleaseNotes)
		{
			webBrowser.Navigate(AutoUpdater.ChangelogURL);
		}
	}

	private void ButtonUpdateClick(object sender, EventArgs e)
	{
		if (AutoUpdater.OpenDownloadPage)
		{
			Process.Start(new ProcessStartInfo(AutoUpdater.string_0));
			base.DialogResult = DialogResult.OK;
		}
		else if (AutoUpdater.DownloadUpdate())
		{
			base.DialogResult = DialogResult.OK;
		}
	}

	private void ButtonSkipClick(object sender, EventArgs e)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AutoUpdater.RegistryLocation);
		if (registryKey != null)
		{
			registryKey.SetValue("version", AutoUpdater.CurrentVersion.ToString());
			registryKey.SetValue("skip", 1);
		}
	}

	private void ButtonRemindLaterClick(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void UpdateForm_FormClosed(object sender, FormClosedEventArgs e)
	{
		AutoUpdater.Running = false;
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
		System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(AutoUpdaterHT.UpdateForm));
		this.webBrowser = new System.Windows.Forms.WebBrowser();
		this.labelUpdate = new System.Windows.Forms.Label();
		this.labelDescription = new System.Windows.Forms.Label();
		this.labelReleaseNotes = new System.Windows.Forms.Label();
		this.buttonUpdate = new System.Windows.Forms.Button();
		this.buttonRemindLater = new System.Windows.Forms.Button();
		this.pictureBoxIcon = new System.Windows.Forms.PictureBox();
		this.buttonSkip = new System.Windows.Forms.Button();
		this.panel1 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel4 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.panel3 = new System.Windows.Forms.Panel();
		((System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).BeginInit();
		this.panel1.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel4.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		this.panel3.SuspendLayout();
		base.SuspendLayout();
		componentResourceManager.ApplyResources(this.webBrowser, "webBrowser");
		this.webBrowser.Name = "webBrowser";
		componentResourceManager.ApplyResources(this.labelUpdate, "labelUpdate");
		this.labelUpdate.Name = "labelUpdate";
		componentResourceManager.ApplyResources(this.labelDescription, "labelDescription");
		this.labelDescription.Name = "labelDescription";
		componentResourceManager.ApplyResources(this.labelReleaseNotes, "labelReleaseNotes");
		this.labelReleaseNotes.Name = "labelReleaseNotes";
		componentResourceManager.ApplyResources(this.buttonUpdate, "buttonUpdate");
		this.buttonUpdate.Name = "buttonUpdate";
		this.buttonUpdate.UseVisualStyleBackColor = true;
		this.buttonUpdate.Click += new System.EventHandler(ButtonUpdateClick);
		componentResourceManager.ApplyResources(this.buttonRemindLater, "buttonRemindLater");
		this.buttonRemindLater.Name = "buttonRemindLater";
		this.buttonRemindLater.UseVisualStyleBackColor = true;
		this.buttonRemindLater.Click += new System.EventHandler(ButtonRemindLaterClick);
		componentResourceManager.ApplyResources(this.pictureBoxIcon, "pictureBoxIcon");
		this.pictureBoxIcon.Image = AutoUpdaterHT.Properties.Resources.update;
		this.pictureBoxIcon.Name = "pictureBoxIcon";
		this.pictureBoxIcon.TabStop = false;
		this.buttonSkip.DialogResult = System.Windows.Forms.DialogResult.Abort;
		componentResourceManager.ApplyResources(this.buttonSkip, "buttonSkip");
		this.buttonSkip.Name = "buttonSkip";
		this.buttonSkip.UseVisualStyleBackColor = true;
		this.buttonSkip.Click += new System.EventHandler(ButtonSkipClick);
		this.panel1.Controls.Add(this.tableLayoutPanel1);
		componentResourceManager.ApplyResources(this.panel1, "panel1");
		this.panel1.Name = "panel1";
		componentResourceManager.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
		this.tableLayoutPanel1.Controls.Add(this.buttonSkip, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.buttonRemindLater, 1, 0);
		this.tableLayoutPanel1.Controls.Add(this.buttonUpdate, 3, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.panel2.Controls.Add(this.panel4);
		this.panel2.Controls.Add(this.panel3);
		componentResourceManager.ApplyResources(this.panel2, "panel2");
		this.panel2.Name = "panel2";
		this.panel4.Controls.Add(this.tableLayoutPanel2);
		componentResourceManager.ApplyResources(this.panel4, "panel4");
		this.panel4.Name = "panel4";
		componentResourceManager.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
		this.tableLayoutPanel2.Controls.Add(this.labelUpdate, 0, 0);
		this.tableLayoutPanel2.Controls.Add(this.labelDescription, 0, 1);
		this.tableLayoutPanel2.Controls.Add(this.webBrowser, 0, 3);
		this.tableLayoutPanel2.Controls.Add(this.labelReleaseNotes, 0, 2);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.panel3.Controls.Add(this.pictureBoxIcon);
		componentResourceManager.ApplyResources(this.panel3, "panel3");
		this.panel3.Name = "panel3";
		base.AcceptButton = this.buttonUpdate;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		componentResourceManager.ApplyResources(this, "$this");
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "UpdateForm";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(UpdateForm_FormClosed);
		base.Load += new System.EventHandler(UpdateFormLoad);
		((System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).EndInit();
		this.panel1.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		this.panel3.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
