using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000D6 RID: 214
	[ComVisible(false)]
	public partial class MessageBoxEx : Window
	{
		// Token: 0x06000E38 RID: 3640 RVA: 0x000E4628 File Offset: 0x000E2828
		public static MessageBoxResult Show(Window owner, string message, string caption = "", MessageBoxButton button = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.Asterisk, double msgBoxWidth = -1.0, double msgBoxHeight = -1.0)
		{
			short num = (short)3735563;
			int num2 = (int)((IntPtr)num);
			MessageBoxEx messageBoxEx;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_94;
				case 1:
					num = (short)635240455;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (msgBoxHeight > 0.0)
					{
						num = (short)1617428481;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_25D;
				case 3:
				case 6:
					goto IL_14E;
				case 4:
					num = (short)1609957376;
					if (msgBoxWidth > 0.0)
					{
						num = (short)701759493;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_14E;
				case 5:
				{
					num = (short)2075259636;
					short num3 = num;
					num = (short)998306548;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_127;
					default:
						num = (short)1193869312;
						if (num == 0)
						{
						}
						num = (short)973602829;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 7:
					if (msgBoxHeight > owner.Height)
					{
						num = (short)681574414;
						num2 = (int)((IntPtr)num);
						continue;
					}
					messageBoxEx.Height = msgBoxHeight;
					goto IL_127;
				case 8:
				case 12:
					goto IL_25D;
				case 9:
					caption = owner.Title;
					num = (short)1232666624;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					messageBoxEx.Width = owner.Width;
					num = (short)1311834118;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (msgBoxWidth > owner.Width)
					{
						num = (short)1943273482;
						num2 = (int)((IntPtr)num);
						continue;
					}
					messageBoxEx.Width = msgBoxWidth;
					num = (short)1717633027;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					messageBoxEx.Height = owner.Height;
					num = (short)145686536;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (string.IsNullOrWhiteSpace(caption))
				{
					num = (short)410320905;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_94:
				messageBoxEx = new MessageBoxEx(owner, message, caption, button, image, null);
				num = (short)459800580;
				num2 = (int)((IntPtr)num);
				continue;
				IL_127:
				num = (short)418447361;
				if (num == 0)
				{
				}
				num = (short)530317324;
				num2 = (int)((IntPtr)num);
				continue;
				IL_14E:
				num = (short)1649344514;
				num2 = (int)((IntPtr)num);
			}
			IL_25D:
			messageBoxEx.ShowDialog();
			return messageBoxEx.MessageResult;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000E48A0 File Offset: 0x000E2AA0
		public MessageBoxEx(Window owner, string message, string caption, MessageBoxButton button, MessageBoxImage image, bool? doNotShowAgain)
		{
			this.InitializeComponent();
			base.Owner = owner;
			base.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			this.textMessage.Text = message;
			base.Title = caption;
			switch (button)
			{
			case MessageBoxButton.OK:
				this.buttonOK.Visibility = Visibility.Visible;
				this.buttonOK.IsDefault = true;
				break;
			case MessageBoxButton.OKCancel:
				this.buttonOK.Visibility = Visibility.Visible;
				this.buttonOK.IsDefault = true;
				this.buttonCancel.Visibility = Visibility.Visible;
				break;
			case MessageBoxButton.YesNoCancel:
				this.buttonYes.Visibility = Visibility.Visible;
				this.buttonYes.IsDefault = true;
				this.buttonNo.Visibility = Visibility.Visible;
				this.buttonCancel.Visibility = Visibility.Visible;
				break;
			case MessageBoxButton.YesNo:
				this.buttonYes.Visibility = Visibility.Visible;
				this.buttonYes.IsDefault = true;
				this.buttonNo.Visibility = Visibility.Visible;
				break;
			}
			if (image <= MessageBoxImage.Question)
			{
				if (image == MessageBoxImage.Hand)
				{
					this.imgStop.Visibility = Visibility.Visible;
					goto IL_147;
				}
				if (image == MessageBoxImage.Question)
				{
					this.imgQuestion.Visibility = Visibility.Visible;
					goto IL_147;
				}
			}
			else
			{
				if (image == MessageBoxImage.Exclamation)
				{
					this.imgWarning.Visibility = Visibility.Visible;
					goto IL_147;
				}
				if (image == MessageBoxImage.Asterisk)
				{
					this.imgInformation.Visibility = Visibility.Visible;
					goto IL_147;
				}
			}
			this.imgInformation.Visibility = Visibility.Visible;
			IL_147:
			if (doNotShowAgain == null)
			{
				this.checkboxDoNotShowAgain.Visibility = Visibility.Collapsed;
				return;
			}
			this.checkboxDoNotShowAgain.Visibility = Visibility.Visible;
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x000E4A18 File Offset: 0x000E2C18
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x000E4A88 File Offset: 0x000E2C88
		public MessageBoxResult MessageResult
		{
			[CompilerGenerated]
			get
			{
				short num = (short)281958687;
				short num2 = num;
				num = (short)496523551;
				switch (num2 == num)
				{
				default:
					num = (short)1535574017;
					if (num == 0)
					{
					}
					num = (short)1495334912;
					if (num == 0)
					{
					}
					num = (short)163905536;
					return this.<MessageResult>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1525604125;
				short num2 = num;
				num = (short)1079631645;
				switch (num2 == num)
				{
				default:
					num = (short)96272384;
					if (num == 0)
					{
					}
					num = (short)1747451905;
					if (num == 0)
					{
					}
					num = (short)889520128;
					this.<MessageResult>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x000E4AF8 File Offset: 0x000E2CF8
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x000E4B68 File Offset: 0x000E2D68
		public bool DoNotShowAgain
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1188355216;
				short num2 = num;
				num = (short)2110839952;
				switch (num2 == num)
				{
				default:
					num = (short)1478688769;
					if (num == 0)
					{
					}
					num = (short)1176043520;
					if (num == 0)
					{
					}
					num = (short)1356791808;
					return this.<DoNotShowAgain>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2012103608;
				short num2 = num;
				num = (short)581125048;
				switch (num2 == num)
				{
				default:
					num = (short)383254528;
					if (num == 0)
					{
					}
					num = (short)1649475585;
					if (num == 0)
					{
					}
					num = (short)1498480640;
					this.<DoNotShowAgain>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000E4BD8 File Offset: 0x000E2DD8
		private void ButtonOK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)421627532;
			short num2 = num;
			num = (short)768378508;
			switch (num2 == num)
			{
			default:
				num = (short)1844117504;
				if (num == 0)
				{
				}
				num = (short)1250492417;
				if (num == 0)
				{
				}
				num = (short)692781056;
				this.MessageResult = MessageBoxResult.OK;
				base.Close();
				return;
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000E4C50 File Offset: 0x000E2E50
		private void buttonYes_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)310485017;
			short num2 = num;
			num = (short)2143592473;
			switch (num2 == num)
			{
			default:
				num = (short)1643380737;
				if (num == 0)
				{
				}
				num = (short)1500512256;
				if (num == 0)
				{
				}
				num = (short)89915392;
				this.MessageResult = MessageBoxResult.Yes;
				base.Close();
				return;
			}
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000E4CC8 File Offset: 0x000E2EC8
		private void buttonNo_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1405744781;
			short num2 = num;
			num = (short)295827085;
			switch (num2 == num)
			{
			default:
				num = (short)1478623232;
				if (num == 0)
				{
				}
				num = (short)721354753;
				if (num == 0)
				{
				}
				num = (short)237633536;
				this.MessageResult = MessageBoxResult.No;
				base.Close();
				return;
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x000E4D40 File Offset: 0x000E2F40
		private void buttonCancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)260688046;
			short num2 = num;
			num = (short)852609198;
			switch (num2 == num)
			{
			default:
				num = (short)328335361;
				if (num == 0)
				{
				}
				num = (short)321191936;
				if (num == 0)
				{
				}
				num = (short)1935867904;
				this.MessageResult = MessageBoxResult.Cancel;
				base.Close();
				return;
			}
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000E4DB8 File Offset: 0x000E2FB8
		private void Checkbox_DoNotShowAgain_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)148410209;
			short num2 = num;
			num = (short)215584609;
			switch (num2 == num)
			{
			default:
				num = (short)1768357888;
				if (num == 0)
				{
				}
				num = (short)385024001;
				if (num == 0)
				{
				}
				num = (short)123797504;
				this.DoNotShowAgain = true;
				return;
			}
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000E4E28 File Offset: 0x000E3028
		private void Checkbox_DoNotShowAgain_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)1121845249;
			if (num == 0)
			{
			}
			num = (short)1106354385;
			short num2 = num;
			num = (short)678273233;
			switch (num2 == num)
			{
			default:
				num = (short)712114176;
				if (num == 0)
				{
				}
				num = (short)1731788800;
				this.DoNotShowAgain = false;
				return;
			}
		}
	}
}
