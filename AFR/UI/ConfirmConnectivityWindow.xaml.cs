using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000C3 RID: 195
	[ComVisible(false)]
	public partial class ConfirmConnectivityWindow : Window
	{
		// Token: 0x06000CF6 RID: 3318 RVA: 0x000D0C20 File Offset: 0x000CEE20
		public ConfirmConnectivityWindow(Window parent, string message)
		{
			this.InitializeComponent();
			base.Owner = parent;
			base.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			string text = "Please check that you have properly connected " + message + " to VNA test ports.";
			this.textMessage.Text = text;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000D0C64 File Offset: 0x000CEE64
		private void CheckBox_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1197211649;
			if (num == 0)
			{
			}
			num = (short)94733353;
			short num2 = num;
			num = (short)2055570473;
			switch (num2 == num)
			{
			default:
				num = (short)8192000;
				break;
			case true:
				break;
			}
			num = (short)1243676672;
			if (num == 0)
			{
			}
			ConfirmConnectivityWindow.NeedConfirm = false;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000D0CD4 File Offset: 0x000CEED4
		private void Continue_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)505217025;
			if (num == 0)
			{
			}
			num = (short)27564006;
			short num2 = num;
			num = (short)1935972326;
			switch (num2 == num)
			{
			default:
				num = (short)1647181824;
				break;
			case true:
				break;
			}
			num = (short)848887808;
			if (num == 0)
			{
			}
			base.DialogResult = new bool?(true);
			base.Close();
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000D0D50 File Offset: 0x000CEF50
		private void Cancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)46885722;
			short num2 = num;
			num = (short)822700890;
			switch (num2 == num)
			{
			default:
				num = (short)454033408;
				num = (short)1780023297;
				if (num == 0)
				{
				}
				num = (short)329449472;
				if (num == 0)
				{
				}
				base.DialogResult = new bool?(false);
				base.Close();
				return;
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000D0F84 File Offset: 0x000CF184
		// Note: this type is marked as 'beforefieldinit'.
		static ConfirmConnectivityWindow()
		{
			short num = (short)395198215;
			short num2 = num;
			num = (short)350306055;
			switch (num2 == num)
			{
			default:
				num = (short)1835859968;
				num = (short)2059927553;
				if (num == 0)
				{
				}
				num = (short)1353383936;
				if (num == 0)
				{
				}
				ConfirmConnectivityWindow.NeedConfirm = true;
				return;
			}
		}

		// Token: 0x040004A8 RID: 1192
		public static bool NeedConfirm;
	}
}
