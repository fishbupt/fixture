using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x02000109 RID: 265
	public partial class WndUserPreset : Window
	{
		// Token: 0x060011D9 RID: 4569 RVA: 0x001382B8 File Offset: 0x001364B8
		public WndUserPreset(WizardWindow wzdWindow)
		{
			this.InitializeComponent();
			this.wzdWindow = wzdWindow;
			UserSettingsTweaks tweaks = UserSettings.Instance.Tweaks;
			this.checkBox_0.IsChecked = new bool?(tweaks.EnableUserPreset);
			if (File.Exists(AFRUserPreset.Instance.FilePath))
			{
				this.textBlock_0.Text = AFRUserPreset.Instance.FilePath;
				return;
			}
			this.textBlock_0.Text = string.Empty;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00138330 File Offset: 0x00136530
		private void ButtonOK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)695099522;
			short num2 = num;
			num = (short)176316546;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1342373888;
				if (num == 0)
				{
				}
				num = (short)894828545;
				if (num == 0)
				{
				}
				num = (short)1040777216;
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.EnableUserPreset = (this.checkBox_0.IsChecked != null && this.checkBox_0.IsChecked.Value);
				instance.Flush();
				base.Close();
				return;
			}
			}
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x001383E0 File Offset: 0x001365E0
		private void ButtonCancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)970766127;
			short num2 = num;
			num = (short)1928902447;
			switch (num2 == num)
			{
			default:
				num = (short)1466761217;
				if (num == 0)
				{
				}
				num = (short)1404174336;
				if (num == 0)
				{
				}
				num = (short)379322368;
				base.Close();
				return;
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00138450 File Offset: 0x00136650
		private void ButtonHelp_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)102891521;
			if (num == 0)
			{
			}
			num = (short)1517336344;
			short num2 = num;
			num = (short)1742911256;
			switch (num2 == num)
			{
			default:
				num = (short)164102144;
				if (num == 0)
				{
				}
				num = (short)1228668928;
				return;
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x001384BC File Offset: 0x001366BC
		private void BtnSaveUserPreset_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)473153701;
			short num2 = num;
			num = (short)1530708133;
			switch (num2 == num)
			{
			default:
				num = (short)1252982785;
				if (num == 0)
				{
				}
				num = (short)1862664192;
				if (num == 0)
				{
				}
				num = (short)1757937664;
				this.wzdWindow.tab1.SaveUserPresetSettings();
				this.wzdWindow.tab2.SaveUserPresetSettings();
				this.wzdWindow.tab4.SaveUserPresetSettings();
				this.wzdWindow.tab5.SaveUserPresetSettings();
				UserSettings.Instance.Tweaks.SaveUserPresetSettings();
				this.textBlock_0.Text = AFRUserPreset.Instance.FilePath;
				this.checkBox_0.IsChecked = new bool?(true);
				return;
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x0013859C File Offset: 0x0013679C
		private void BtnLoadUserPreset_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.CheckFileExists = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.Filter = "AFR User Preset Files (*.xml) | *.xml";
			if (openFileDialog.ShowDialog(this.GetWin32Window()) == System.Windows.Forms.DialogResult.OK)
			{
				short num = (short)1192339462;
				short num2 = num;
				num = (short)698853382;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)839712768;
					num = (short)314507265;
					if (num == 0)
					{
					}
					num = (short)555483136;
					if (num == 0)
					{
					}
					AFRUserPreset.Instance.LoadDocFromFile(openFileDialog.FileName);
					this.wzdWindow.tab1.LoadUserPresetSettings();
					this.wzdWindow.tab2.LoadUserPresetSettings();
					this.wzdWindow.tab4.LoadUserPresetSettings();
					this.wzdWindow.tab5.LoadUserPresetSettings();
					UserSettings instance = UserSettings.Instance;
					instance.Tweaks.LoadUserPresetSettings(instance);
					this.textBlock_0.Text = openFileDialog.FileName;
					this.checkBox_0.IsChecked = new bool?(true);
					this.wzdWindow.SelectTab(2);
					return;
				}
				}
			}
			this.textBlock_0.Text = string.Empty;
		}

		// Token: 0x040008B7 RID: 2231
		private readonly WizardWindow wzdWindow;
	}
}
