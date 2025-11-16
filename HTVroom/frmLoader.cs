using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using HT.CC;
using HTSharedResources;

namespace HTVroom;

public class frmLoader : Form
{
	[CompilerGenerated]
	private static UserLicense userLicense_0;

	private string string_0 = "";

	private IContainer icontainer_0;

	private ListBox lstLicenses;

	private Button cmdOK;

	private Button cmdCancel;

	private Panel panel1;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel2;

	public static UserLicense userLicense
	{
		[CompilerGenerated]
		get
		{
			return userLicense_0;
		}
		[CompilerGenerated]
		set
		{
			userLicense_0 = value;
		}
	}

	public frmLoader()
	{
		InitializeComponent();
		base.Width = (int)((double)Screen.PrimaryScreen.Bounds.Width / 4.0);
		base.Height = (int)((double)Screen.PrimaryScreen.Bounds.Height / 4.0);
	}

	private void frmLoader_Load(object sender, EventArgs e)
	{
		string_0 = RegUtil.GetValue("AppKey")?.ToString();
		if (string.IsNullOrWhiteSpace(string_0))
		{
			if (new frmGetAppKey().ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(frmGetAppKey.appKey))
			{
				Environment.Exit(1);
			}
			string_0 = frmGetAppKey.appKey.Trim();
		}
		List<UserLicense> vINs = WebInt.GetVINs(string_0);
		if (vINs != null && vINs.Count > 0)
		{
			if (!RegUtil.SetValue("AppKey", string_0))
			{
				MessageBox.Show("Error saving AppKey!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		else
		{
			string_0 = "";
			if (MessageBox.Show("App Key not valid! Would you like to erase the old App Key and enter a new one?", Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes && RegUtil.DeleteValue("AppKey"))
			{
				MessageBox.Show("App Key Erased! Please relaunch the application.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			Environment.Exit(1);
		}
		lstLicenses.DataSource = vINs;
		lstLicenses.Focus();
		lstLicenses.Select();
	}

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		if (lstLicenses.SelectedItem != null)
		{
			userLicense = (UserLicense)lstLicenses.SelectedItem;
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HTVroom.frmLoader));
		this.lstLicenses = new System.Windows.Forms.ListBox();
		this.cmdOK = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.panel1 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel1.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		this.lstLicenses.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstLicenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstLicenses.FormattingEnabled = true;
		this.lstLicenses.HorizontalScrollbar = true;
		this.lstLicenses.ItemHeight = 16;
		this.lstLicenses.Location = new System.Drawing.Point(0, 0);
		this.lstLicenses.Name = "lstLicenses";
		this.lstLicenses.Size = new System.Drawing.Size(413, 179);
		this.lstLicenses.TabIndex = 0;
		this.cmdOK.AutoSize = true;
		this.cmdOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdOK.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmdOK.Location = new System.Drawing.Point(209, 3);
		this.cmdOK.Name = "cmdOK";
		this.cmdOK.Size = new System.Drawing.Size(201, 94);
		this.cmdOK.TabIndex = 1;
		this.cmdOK.Text = "OK";
		this.cmdOK.UseVisualStyleBackColor = true;
		this.cmdOK.Click += new System.EventHandler(cmdOK_Click);
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmdCancel.Location = new System.Drawing.Point(3, 3);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(200, 94);
		this.cmdCancel.TabIndex = 2;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdCancel_Click);
		this.panel1.Controls.Add(this.tableLayoutPanel1);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new System.Drawing.Point(0, 179);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(413, 100);
		this.panel1.TabIndex = 3;
		this.tableLayoutPanel1.AutoSize = true;
		this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Controls.Add(this.cmdCancel, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdOK, 1, 0);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(413, 100);
		this.tableLayoutPanel1.TabIndex = 7;
		this.panel2.Controls.Add(this.lstLicenses);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel2.Location = new System.Drawing.Point(0, 0);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(413, 179);
		this.panel2.TabIndex = 4;
		base.AcceptButton = this.cmdOK;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(413, 279);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(0, 300);
		base.Name = "frmLoader";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Select a License...";
		base.TopMost = true;
		base.Load += new System.EventHandler(frmLoader_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
