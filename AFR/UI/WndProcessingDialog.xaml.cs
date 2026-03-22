using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;

namespace AFR.UI
{
	// Token: 0x020000DA RID: 218
	public partial class WndProcessingDialog : Window
	{
		// Token: 0x06000E8E RID: 3726 RVA: 0x000EB1C0 File Offset: 0x000E93C0
		public WndProcessingDialog()
		{
			this.InitializeComponent();
			this.progressBar_0.Maximum = (double)this.int_2;
			this.progressBar_0.Value = 0.0;
			this.int_0 = 0;
			this.int_1 = 1;
			this.progressBar_0.Value = 0.2;
			this.dispatcherTimer_0 = new DispatcherTimer();
			this.dispatcherTimer_0.Interval = TimeSpan.FromMilliseconds((double)this.int_3);
			this.dispatcherTimer_0.Tick += this.Tick;
			this.dispatcherTimer_0.Start();
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000EB278 File Offset: 0x000E9478
		private void Tick(object sender, EventArgs e)
		{
			short num = (short)1653295053;
			short num2 = num;
			num = (short)1206142925;
			switch (num2 == num)
			{
			default:
				num = (short)1343422464;
				num = (short)1373241345;
				if (num == 0)
				{
				}
				num = (short)1009123328;
				if (num == 0)
				{
				}
				this.int_0 += this.int_1;
				this.progressBar_0.Value = (double)(this.int_0 % this.int_2);
				return;
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000EB310 File Offset: 0x000E9510
		private void Window_Closed(object sender, EventArgs e)
		{
			short num = (short)1180039956;
			short num2 = num;
			num = (short)1227094804;
			switch (num2 == num)
			{
			default:
				num = (short)2047213568;
				num = (short)1668087808;
				if (num == 0)
				{
				}
				num = (short)957612033;
				if (num == 0)
				{
				}
				this.dispatcherTimer_0.IsEnabled = false;
				return;
			}
		}

		// Token: 0x0400063F RID: 1599
		private DispatcherTimer dispatcherTimer_0;

		// Token: 0x04000640 RID: 1600
		private int int_0;

		// Token: 0x04000641 RID: 1601
		private int int_1;

		// Token: 0x04000642 RID: 1602
		private int int_2 = 10;

		// Token: 0x04000643 RID: 1603
		private int int_3 = 30;
	}
}
