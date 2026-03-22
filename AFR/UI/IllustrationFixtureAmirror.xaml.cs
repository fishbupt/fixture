using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AFR.UI
{
	// Token: 0x020000CB RID: 203
	[ComVisible(false)]
	public partial class IllustrationFixtureAmirror : UserControl
	{
		// Token: 0x06000D6B RID: 3435 RVA: 0x000026B3 File Offset: 0x000008B3
		public IllustrationFixtureAmirror()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x000DB0DC File Offset: 0x000D92DC
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x000DB14C File Offset: 0x000D934C
		public bool IsSingleEnded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)756219904;
				num = (short)191849644;
				short num2 = num;
				num = (short)641623212;
				switch (num2 == num)
				{
				default:
					num = (short)976027648;
					if (num == 0)
					{
					}
					num = (short)555876353;
					if (num == 0)
					{
					}
					return this.<IsSingleEnded>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)450428928;
				num = (short)407240705;
				if (num == 0)
				{
				}
				num = (short)940765159;
				short num2 = num;
				num = (short)727576551;
				switch (num2 == num)
				{
				default:
					num = (short)846528512;
					if (num == 0)
					{
					}
					this.<IsSingleEnded>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x000DB1BC File Offset: 0x000D93BC
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x000DB22C File Offset: 0x000D942C
		public bool CorrectMatch
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1874132992;
				num = (short)2129193005;
				short num2 = num;
				num = (short)1036576813;
				switch (num2 == num)
				{
				default:
					num = (short)141819905;
					if (num == 0)
					{
					}
					num = (short)1671364608;
					if (num == 0)
					{
					}
					return this.<CorrectMatch>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)127008768;
				num = (short)2108252107;
				short num2 = num;
				num = (short)937844683;
				switch (num2 == num)
				{
				default:
					num = (short)1859125248;
					if (num == 0)
					{
					}
					num = (short)1947664385;
					if (num == 0)
					{
					}
					this.<CorrectMatch>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x000DB29C File Offset: 0x000D949C
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x000DB30C File Offset: 0x000D950C
		public int MultiPortIndex
		{
			get
			{
				short num = (short)1882849280;
				num = (short)2099857045;
				short num2 = num;
				num = (short)734021269;
				switch (num2 == num)
				{
				default:
					num = (short)755302400;
					if (num == 0)
					{
					}
					num = (short)616300545;
					if (num == 0)
					{
					}
					return this._multiportIndex;
				}
			}
			set
			{
				short num = (short)788791296;
				num = (short)2050794080;
				short num2 = num;
				num = (short)611689056;
				switch (num2 == num)
				{
				default:
					num = (short)2141257729;
					if (num == 0)
					{
					}
					num = (short)1796866048;
					if (num == 0)
					{
					}
					this._multiportIndex = value;
					return;
				}
			}
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x000DB37C File Offset: 0x000D957C
		public void Update()
		{
			short num = (short)904200199;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				SolidColorBrush fill;
				switch (num2)
				{
				case 0:
					if (this._multiportIndex > 0)
					{
						num = (short)220069898;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					this.differentialPort.Visibility = Visibility.Hidden;
					this.singleEndedPort.Visibility = Visibility.Visible;
					num = (short)1124597765;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				case 3:
					this.diffPortPositive.Fill = fill;
					this.diffPortNegative.Fill = fill;
					this.singleEndedPort.Fill = fill;
					num = (short)905838593;
					if (num == 0)
					{
					}
					num = (short)1572143104;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
				{
					num = (short)2063771038;
					short num3 = num;
					num = (short)1063167390;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)755236864;
						if (num != 0)
						{
						}
						break;
					}
					break;
				}
				case 6:
					fill = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 146, 208, 80));
					num = (short)1054539779;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_10C;
				case 8:
					return;
				case 9:
					break;
				case 10:
					this.textblockFixtureName.Text = string.Format("Fixture A{0}'", this.MultiPortIndex);
					num = (short)1216086024;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (this.IsSingleEnded)
					{
						num = (short)911998977;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.differentialPort.Visibility = Visibility.Visible;
					this.singleEndedPort.Visibility = Visibility.Hidden;
					num = (short)1066532873;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (this.CorrectMatch)
					{
						num = (short)1150156800;
						num = (short)1276051462;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fill = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 142, 180, 227));
					num = (short)501022722;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_10C;
				}
				fill = null;
				num = (short)984743948;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10C:
				if (!base.IsInitialized)
				{
					num = (short)1498611716;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)182190091;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x04000554 RID: 1364
		private int _multiportIndex = -1;
	}
}
