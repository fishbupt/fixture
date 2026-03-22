using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000F8 RID: 248
	[ComVisible(false)]
	public partial class WndBrowseCalSet : Window
	{
		// Token: 0x060010ED RID: 4333 RVA: 0x00120178 File Offset: 0x0011E378
		public WndBrowseCalSet(PnaCalSet[] sets)
		{
			this.InitializeComponent();
			this.CalSets = sets;
			foreach (PnaCalSet pnaCalSet in sets)
			{
				this.items.Add(new DeembedCalSetItem
				{
					Name = pnaCalSet.Name,
					Ports = pnaCalSet.Ports
				});
			}
			this.datagridCalSets.ItemsSource = this.items;
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x001201F8 File Offset: 0x0011E3F8
		public DeembedCalSetItem[] GetSelectedCalSets()
		{
			short num = (short)881917954;
			int num2 = (int)((IntPtr)num);
			IEnumerable<DeembedCalSetItem> enumerable;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (enumerable == null)
					{
						num = (short)1372651521;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_CF;
				case 1:
					goto IL_D6;
				case 2:
				{
					num = (short)442395805;
					short num3 = num;
					num = (short)327642269;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_D6;
					default:
						num = (short)296157184;
						if (num == 0)
						{
						}
						num = (short)1410400257;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				}
				enumerable = this.items.Where(delegate(DeembedCalSetItem deembedCalSetItem_0)
				{
					short num4 = (short)783884252;
					short num5 = num4;
					num4 = (short)482746332;
					switch (num5 == num4)
					{
					default:
						num4 = (short)1605697536;
						num4 = (short)1349386241;
						if (num4 == 0)
						{
						}
						num4 = (short)895549440;
						if (num4 == 0)
						{
						}
						return deembedCalSetItem_0.Selected;
					}
				});
				num = (short)144703488;
				num2 = (int)((IntPtr)num);
			}
			IL_CF:
			return enumerable.ToArray<DeembedCalSetItem>();
			IL_D6:
			num = (short)715522048;
			return new DeembedCalSetItem[0];
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x001202EC File Offset: 0x0011E4EC
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1679440061;
			short num2 = num;
			num = (short)266025149;
			switch (num2 == num)
			{
			default:
				num = (short)365756416;
				num = (short)1714028545;
				if (num == 0)
				{
				}
				num = (short)1493499904;
				if (num == 0)
				{
				}
				base.DialogResult = new bool?(true);
				base.Close();
				return;
			}
		}

		// Token: 0x04000811 RID: 2065
		private readonly PnaCalSet[] CalSets;

		// Token: 0x04000812 RID: 2066
		private List<DeembedCalSetItem> items = new List<DeembedCalSetItem>();
	}
}
