using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000FA RID: 250
	[ComVisible(false)]
	public partial class WndBrowseFolderAndFileBaseName : Window
	{
		// Token: 0x060010F5 RID: 4341 RVA: 0x001205FC File Offset: 0x0011E7FC
		public WndBrowseFolderAndFileBaseName(AutoFixtureRemoval autoFixtureRemoval_0)
		{
			this.theAFR = autoFixtureRemoval_0;
			this.theAFR.MeasurementsFileFolder = UserSettings.Instance.MeasureStandards.InitialDir;
			this.theAFR.MeasurementsFileBaseName = UserSettings.Instance.MeasureStandards.MeasurementFileBaseName;
			base.DataContext = autoFixtureRemoval_0;
			this.InitializeComponent();
			if (this.textblockNote != null && this.theAFR != null)
			{
				if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA1B16)
				{
					this.textblockNote.Text = "Note: Suffix 'stdA1Open', 'stdA1Short', etc. will be appended to the base file name for different standards.";
					return;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
				{
					this.textblockNote.Text = "Note: Suffix 'std2XThru', 'stdAOpen', 'stdAShort', etc. will be appended to the base file name for different standards.";
					return;
				}
				this.textblockNote.Text = "Note: Suffix 'stdThru', 'stdAOpen', 'stdAShort', etc. will be appended to the base file name for different standards.";
			}
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x001206B4 File Offset: 0x0011E8B4
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			string measurementsFileFolder;
			short num;
			string measurementsFileBaseName;
			for (;;)
			{
				measurementsFileFolder = this.theAFR.MeasurementsFileFolder;
				num = (short)1853554691;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (string.IsNullOrWhiteSpace(measurementsFileBaseName))
						{
							num = (short)948371457;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DC;
					case 1:
						goto IL_111;
					case 2:
						goto IL_138;
					case 3:
					{
						if (!Directory.Exists(measurementsFileFolder))
						{
							num = (short)807993346;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)587373929;
						short num3 = num;
						num = (short)1997380969;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1303248896;
							if (num == 0)
							{
							}
							measurementsFileBaseName = this.theAFR.MeasurementsFileBaseName;
							break;
						}
						num = (short)1573781504;
						num = (short)1263927296;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			IL_DC:
			UserSettings instance = UserSettings.Instance;
			instance.MeasureStandards.InitialDir = measurementsFileFolder;
			instance.MeasureStandards.MeasurementFileBaseName = measurementsFileBaseName;
			instance.Flush();
			base.DialogResult = new bool?(true);
			base.Close();
			return;
			IL_111:
			MessageBoxEx.Show(this, "Please input a base name.", "Save All Measurements", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			return;
			IL_138:
			num = (short)621281281;
			if (num == 0)
			{
			}
			MessageBoxEx.Show(this, "Please browse to select a directory.", "Save All Measurements", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00120830 File Offset: 0x0011EA30
		private void Button_Cancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1562321295;
			short num2 = num;
			num = (short)1882333583;
			switch (num2 == num)
			{
			default:
				num = (short)115081216;
				num = (short)1601961985;
				if (num == 0)
				{
				}
				num = (short)1710751744;
				if (num == 0)
				{
				}
				base.DialogResult = new bool?(false);
				base.Close();
				return;
			}
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x001208AC File Offset: 0x0011EAAC
		private void Browse_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)452067328;
				switch (num)
				{
				default:
				{
					num = (short)2129969355;
					short num2 = num;
					num = (short)1561575627;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1403715584;
						if (num == 0)
						{
						}
						num = (short)849149956;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_27B;
							case 1:
								num = (short)1171587077;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_277;
							case 3:
							{
								SaveFileDialog saveFileDialog;
								if (saveFileDialog.ShowDialog(this.GetWin32Window()) != System.Windows.Forms.DialogResult.OK)
								{
									num = (short)1614020609;
									num3 = (int)((IntPtr)num);
									continue;
								}
								string fileName = saveFileDialog.FileName;
								string directoryName = Path.GetDirectoryName(fileName);
								string text = Path.GetFileNameWithoutExtension(fileName);
								text = text.Trim();
								text = text.Replace("_std2XThru", "");
								text = text.Replace("_stdSecond2XThru", "");
								text = text.Replace("_stdAOpen", "");
								text = text.Replace("_stdAShort", "");
								text = text.Replace("_stdBOpen", "");
								text = text.Replace("_stdBShort", "");
								text = text.Replace("_stdFixturedDUT", "");
								this.theAFR.MeasurementsFileFolder = directoryName;
								this.theAFR.MeasurementsFileBaseName = text;
								num = (short)1335885826;
								num3 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								goto IL_279;
							case 6:
								MessageBoxEx.Show(this, "Please measure your standards first.", "Save Measurements", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
								num = (short)564789248;
								num3 = (int)((IntPtr)num);
								continue;
							}
							if (this.theAFR.Worker == null)
							{
								num = (short)1537343494;
								num3 = (int)((IntPtr)num);
							}
							else
							{
								string title = "Save All Measurements";
								string filter = "Touchstone Files (*.s*p)|*.s*p";
								SaveFileDialog saveFileDialog = new SaveFileDialog();
								saveFileDialog.CheckPathExists = true;
								saveFileDialog.Title = title;
								saveFileDialog.InitialDirectory = this.theAFR.MeasurementsFileFolder;
								saveFileDialog.DefaultExt = "";
								saveFileDialog.Filter = filter;
								saveFileDialog.FileName = this.theAFR.MeasurementsFileBaseName;
								saveFileDialog.OverwritePrompt = false;
								num = (short)1842544643;
								num3 = (int)((IntPtr)num);
							}
						}
						IL_277:
						IL_279:
						break;
					}
					}
					IL_27B:
					break;
				}
				}
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Browse fixture file name failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)24379393;
			if (num == 0)
			{
			}
			num = (short)206831616;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00120BA8 File Offset: 0x0011EDA8
		private void Button_KeyPad_Click(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				WndKeyPad wndKeyPad = new WndKeyPad(this.theAFR.MeasurementsFileBaseName);
				wndKeyPad.Owner = Window.GetWindow(this);
				wndKeyPad.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				bool? flag = wndKeyPad.ShowDialog();
				num = (short)721747970;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1057334670;
						short num3 = num;
						num = (short)1226614158;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_E2;
						default:
							num = (short)1220280320;
							num = (short)120717312;
							if (num == 0)
							{
							}
							this.theAFR.MeasurementsFileBaseName = wndKeyPad.theText;
							num = (short)1081868289;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_E2;
					case 2:
						if (flag.GetValueOrDefault())
						{
							num = (short)1587019776;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E2;
					}
					break;
				}
			}
			IL_E2:
			num = (short)1372848129;
			if (num == 0)
			{
			}
		}

		// Token: 0x04000817 RID: 2071
		private readonly AutoFixtureRemoval theAFR;
	}
}
