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
	// Token: 0x02000108 RID: 264
	[ComVisible(false)]
	public partial class WndTransPortZBeforeSaveFixtureFiles : Window
	{
		// Token: 0x060011CF RID: 4559 RVA: 0x000029AD File Offset: 0x00000BAD
		public WndTransPortZBeforeSaveFixtureFiles(Window parent)
		{
			this.InitializeComponent();
			this.Choice = MessageBoxResult.Yes;
			base.Owner = parent;
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x00137DC0 File Offset: 0x00135FC0
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x00137E30 File Offset: 0x00136030
		public MessageBoxResult Choice
		{
			[CompilerGenerated]
			get
			{
				short num = (short)127270913;
				if (num == 0)
				{
				}
				num = (short)173015040;
				num = (short)698550096;
				short num2 = num;
				num = (short)152962896;
				switch (num2 == num)
				{
				default:
					num = (short)949092352;
					if (num == 0)
					{
					}
					return this.<Choice>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)279642113;
				if (num == 0)
				{
				}
				num = (short)802635870;
				short num2 = num;
				num = (short)2145468510;
				switch (num2 == num)
				{
				default:
					num = (short)254345216;
					if (num == 0)
					{
					}
					num = (short)2146172928;
					this.<Choice>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00137EA0 File Offset: 0x001360A0
		private void RadioButton_Yes_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2085289133;
			short num2 = num;
			num = (short)592772269;
			switch (num2 == num)
			{
			default:
				num = (short)711786497;
				if (num == 0)
				{
				}
				num = (short)1014235136;
				if (num == 0)
				{
				}
				num = (short)1952579584;
				this.Choice = MessageBoxResult.Yes;
				return;
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00137F10 File Offset: 0x00136110
		private void RadioButton_No_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2025248947;
			short num2 = num;
			num = (short)1901320371;
			switch (num2 == num)
			{
			default:
				num = (short)107741185;
				if (num == 0)
				{
				}
				num = (short)1434386432;
				if (num == 0)
				{
				}
				num = (short)377946112;
				this.Choice = MessageBoxResult.No;
				return;
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00137F80 File Offset: 0x00136180
		private void RadioButton_Cancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)402867605;
			short num2 = num;
			num = (short)297158037;
			switch (num2 == num)
			{
			default:
				num = (short)728891392;
				if (num == 0)
				{
				}
				num = (short)119275521;
				if (num == 0)
				{
				}
				num = (short)479002624;
				this.Choice = MessageBoxResult.Cancel;
				return;
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00137FF0 File Offset: 0x001361F0
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)76150789;
			short num2 = num;
			num = (short)646772741;
			switch (num2 == num)
			{
			default:
				num = (short)1168834560;
				if (num == 0)
				{
				}
				num = (short)981204993;
				if (num == 0)
				{
				}
				num = (short)1661075456;
				base.Close();
				return;
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00138060 File Offset: 0x00136260
		private void Button_Cancel_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)6873337;
			short num2 = num;
			num = (short)761520377;
			switch (num2 == num)
			{
			default:
				num = (short)2062876673;
				if (num == 0)
				{
				}
				num = (short)1256718336;
				if (num == 0)
				{
				}
				num = (short)851509248;
				this.Choice = MessageBoxResult.Cancel;
				base.Close();
				return;
			}
		}
	}
}
