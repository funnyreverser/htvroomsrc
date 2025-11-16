using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using HTSharedResources;
using HTSharedResources.CommTools;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.FlashProtocols;

namespace HTVroom;

public class frmSettings : Form
{
	private J2534Device j2534Device_0;

	[CompilerGenerated]
	private IFlashProtocol iflashProtocol_0;

	private static frmSettings frmSettings_0;

	private IContainer icontainer_0;

	private Label label1;

	private ComboBox cboDevice;

	private Button cmdOK;

	private Button cmdCancel;

	private Panel panel1;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel2;

	private TableLayoutPanel tableLayoutPanel2;

	private Button cmdClearAppKey;

	private CheckBox chkSlowTransmit;

	public J2534Device SelectedDevice
	{
		get
		{
			if (j2534Device_0 == null)
			{
				return method_3();
			}
			return j2534Device_0;
		}
		set
		{
			j2534Device_0 = value;
		}
	}

	public bool SlowTransmitMode
	{
		get
		{
			object value = RegUtil.GetValue(IFlashProtocol.SLOW_TRANSMIT_REGNAME);
			object obj;
			if (value == null)
			{
				obj = null;
			}
			else
			{
				obj = value.ToString();
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			obj = "false";
			goto IL_001f;
			IL_001f:
			return bool.Parse((string)obj);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private IFlashProtocol method_0()
	{
		return iflashProtocol_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(IFlashProtocol iflashProtocol_1)
	{
		iflashProtocol_0 = iflashProtocol_1;
	}

	public static frmSettings GetInstace(IFlashProtocol iflashProtocol_1)
	{
		if (frmSettings_0 == null)
		{
			frmSettings_0 = new frmSettings(iflashProtocol_1);
		}
		return frmSettings_0;
	}

	private frmSettings(IFlashProtocol iflashProtocol_1)
	{
		InitializeComponent();
		base.Width = (int)((double)Screen.PrimaryScreen.Bounds.Width / 4.0);
		base.Height = (int)((double)Screen.PrimaryScreen.Bounds.Height / 6.0);
		method_1(iflashProtocol_1);
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		if (cboDevice.SelectedItem != null && (!chkSlowTransmit.Checked || MessageBox.Show("Slow transmit mode is enabled. Are you sure you want to proceed?", Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes))
		{
			SelectedDevice = (J2534Device)cboDevice.SelectedItem;
			if (SelectedDevice != null)
			{
				RegUtil.SetValue("DeviceName", SelectedDevice.Name);
				RegUtil.SetValue(IFlashProtocol.SLOW_TRANSMIT_REGNAME, chkSlowTransmit.Checked);
			}
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void frmSettings_Load(object sender, EventArgs e)
	{
		cboDevice.DataSource = DiCEJ2534.GetAvailableDevices(method_0());
		cboDevice.DisplayMember = "Name";
		cboDevice.ValueMember = "Name";
		cboDevice.Width = method_2(cboDevice);
		PerformAutoScale();
		J2534Device j2534Device_0 = method_3();
		if (j2534Device_0 != null && cboDevice.DataSource != null && cboDevice.Items.OfType<J2534Device>().Any((J2534Device cbItem) => cbItem.Name == j2534Device_0.Name))
		{
			cboDevice.SelectedValue = j2534Device_0.Name;
		}
		CheckBox checkBox = chkSlowTransmit;
		object value = RegUtil.GetValue(IFlashProtocol.SLOW_TRANSMIT_REGNAME);
		object obj;
		if (value == null)
		{
			obj = null;
		}
		else
		{
			obj = value.ToString();
			if (obj != null)
			{
				goto IL_00d8;
			}
		}
		obj = "false";
		goto IL_00d8;
		IL_00d8:
		checkBox.Checked = bool.Parse((string)obj);
		chkSlowTransmit.Padding = new Padding(0);
		chkSlowTransmit.Padding = new Padding((int)((double)base.Width / 2.0 - (double)chkSlowTransmit.Width / 2.0), 0, 0, 0);
	}

	private int method_2(ComboBox comboBox_0)
	{
		int num = 0;
		foreach (object item in comboBox_0.Items)
		{
			int num2 = TextRenderer.MeasureText(item.ToString(), comboBox_0.Font).Width;
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	private J2534Device method_3()
	{
		J2534Device j2534Device = null;
		string text = RegUtil.GetValue("DeviceName")?.ToString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			foreach (J2534Device availableDevice in DiCEJ2534.GetAvailableDevices(method_0()))
			{
				if (availableDevice.Name == text)
				{
					j2534Device = availableDevice;
					break;
				}
			}
		}
		else
		{
			using (List<J2534Device>.Enumerator enumerator = DiCEJ2534.GetAvailableDevices(method_0()).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					j2534Device = enumerator.Current;
				}
			}
			if (j2534Device != null)
			{
				RegUtil.SetValue("DeviceName", j2534Device.Name);
			}
		}
		return j2534Device;
	}

	private void cmdClearAppKey_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Are you sure you want to erase the app key? This will close HTVroom.", Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
		{
			return;
		}
		if (!RegUtil.DeleteValue("AppKey"))
		{
			MessageBox.Show("Error removing AppKey!", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		try
		{
			Environment.Exit(0);
		}
		catch (Exception)
		{
			Environment.Exit(0);
		}
	}

	private void frmSettings_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (cboDevice.SelectedItem != null)
		{
			SelectedDevice = (J2534Device)cboDevice.SelectedItem;
			if (SelectedDevice != null && string.IsNullOrWhiteSpace(RegUtil.GetValue("DeviceName").ToString()))
			{
				RegUtil.SetValue("DeviceName", SelectedDevice.Name);
				base.DialogResult = DialogResult.OK;
			}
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
		this.label1 = new System.Windows.Forms.Label();
		this.cboDevice = new System.Windows.Forms.ComboBox();
		this.cmdOK = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.panel1 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.cmdClearAppKey = new System.Windows.Forms.Button();
		this.chkSlowTransmit = new System.Windows.Forms.CheckBox();
		this.panel1.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.tableLayoutPanel2.SuspendLayout();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.label1.Location = new System.Drawing.Point(3, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(556, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Available Devices:";
		this.cboDevice.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cboDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDevice.FormattingEnabled = true;
		this.cboDevice.Location = new System.Drawing.Point(3, 16);
		this.cboDevice.Name = "cboDevice";
		this.cboDevice.Size = new System.Drawing.Size(556, 21);
		this.cboDevice.TabIndex = 1;
		this.cmdOK.AutoSize = true;
		this.cmdOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdOK.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdOK.Location = new System.Drawing.Point(284, 3);
		this.cmdOK.Name = "cmdOK";
		this.cmdOK.Size = new System.Drawing.Size(275, 94);
		this.cmdOK.TabIndex = 2;
		this.cmdOK.Text = "OK";
		this.cmdOK.UseVisualStyleBackColor = true;
		this.cmdOK.Click += new System.EventHandler(cmdOK_Click);
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdCancel.Location = new System.Drawing.Point(3, 3);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(275, 94);
		this.cmdCancel.TabIndex = 3;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdCancel_Click);
		this.panel1.Controls.Add(this.tableLayoutPanel1);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new System.Drawing.Point(0, 162);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(562, 100);
		this.panel1.TabIndex = 4;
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
		this.tableLayoutPanel1.Size = new System.Drawing.Size(562, 100);
		this.tableLayoutPanel1.TabIndex = 0;
		this.panel2.Controls.Add(this.tableLayoutPanel2);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel2.Location = new System.Drawing.Point(0, 0);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(562, 162);
		this.panel2.TabIndex = 5;
		this.tableLayoutPanel2.AutoSize = true;
		this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.tableLayoutPanel2.ColumnCount = 1;
		this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tableLayoutPanel2.Controls.Add(this.cboDevice, 0, 1);
		this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
		this.tableLayoutPanel2.Controls.Add(this.cmdClearAppKey, 0, 2);
		this.tableLayoutPanel2.Controls.Add(this.chkSlowTransmit, 0, 3);
		this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel2.Name = "tableLayoutPanel2";
		this.tableLayoutPanel2.RowCount = 4;
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.tableLayoutPanel2.Size = new System.Drawing.Size(562, 162);
		this.tableLayoutPanel2.TabIndex = 0;
		this.cmdClearAppKey.AutoSize = true;
		this.cmdClearAppKey.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.cmdClearAppKey.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdClearAppKey.Location = new System.Drawing.Point(3, 43);
		this.cmdClearAppKey.Name = "cmdClearAppKey";
		this.cmdClearAppKey.Size = new System.Drawing.Size(556, 93);
		this.cmdClearAppKey.TabIndex = 2;
		this.cmdClearAppKey.Text = "Clear App Key...";
		this.cmdClearAppKey.UseVisualStyleBackColor = true;
		this.cmdClearAppKey.Click += new System.EventHandler(cmdClearAppKey_Click);
		this.chkSlowTransmit.AutoSize = true;
		this.chkSlowTransmit.Location = new System.Drawing.Point(3, 142);
		this.chkSlowTransmit.Name = "chkSlowTransmit";
		this.chkSlowTransmit.Size = new System.Drawing.Size(122, 17);
		this.chkSlowTransmit.TabIndex = 3;
		this.chkSlowTransmit.Text = "Slow Transmit Mode";
		this.chkSlowTransmit.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cmdOK;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(562, 262);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(0, 300);
		base.Name = "frmSettings";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Device...";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmSettings_FormClosing);
		base.Load += new System.EventHandler(frmSettings_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		this.tableLayoutPanel2.ResumeLayout(false);
		this.tableLayoutPanel2.PerformLayout();
		base.ResumeLayout(false);
	}
}
