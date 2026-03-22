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
	// Token: 0x020000CF RID: 207
	[ComVisible(false)]
	public partial class IllustrationFixtureBmirror : UserControl
	{
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00002712 File Offset: 0x00000912
		public IllustrationFixtureBmirror()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x000DD470 File Offset: 0x000DB670
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x000DD4E0 File Offset: 0x000DB6E0
		public bool IsSingleEnded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)608567297;
				if (num == 0)
				{
				}
				num = (short)1613556856;
				short num2 = num;
				num = (short)1434446968;
				switch (num2 == num)
				{
				default:
					num = (short)887947264;
					break;
				case true:
					break;
				}
				num = (short)1586167808;
				if (num == 0)
				{
				}
				return this.<IsSingleEnded>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)328597505;
				if (num == 0)
				{
				}
				num = (short)1664588372;
				short num2 = num;
				num = (short)1643616852;
				switch (num2 == num)
				{
				default:
					num = (short)625737728;
					break;
				case true:
					break;
				}
				num = (short)889126912;
				if (num == 0)
				{
				}
				this.<IsSingleEnded>k__BackingField = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x000DD550 File Offset: 0x000DB750
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x000DD5C0 File Offset: 0x000DB7C0
		public bool CorrectMatch
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1550828557;
				short num2 = num;
				num = (short)1109181453;
				switch (num2 == num)
				{
				default:
					num = (short)768212992;
					num = (short)120061953;
					if (num == 0)
					{
					}
					num = (short)1516765184;
					if (num == 0)
					{
					}
					return this.<CorrectMatch>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1852987664;
				short num2 = num;
				num = (short)1589467408;
				switch (num2 == num)
				{
				default:
					num = (short)1147994112;
					num = (short)1976434689;
					if (num == 0)
					{
					}
					num = (short)1685716992;
					if (num == 0)
					{
					}
					this.<CorrectMatch>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x000DD630 File Offset: 0x000DB830
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x000DD6A0 File Offset: 0x000DB8A0
		public int MultiPortIndex
		{
			get
			{
				short num = (short)224911353;
				short num2 = num;
				num = (short)825483257;
				switch (num2 == num)
				{
				default:
					num = (short)1751515136;
					num = (short)1123287041;
					if (num == 0)
					{
					}
					num = (short)1615986688;
					if (num == 0)
					{
					}
					return this._multiportIndex;
				}
			}
			set
			{
				short num = (short)1931416401;
				short num2 = num;
				num = (short)656020305;
				switch (num2 == num)
				{
				default:
					num = (short)508821504;
					num = (short)1296105473;
					if (num == 0)
					{
					}
					num = (short)652935168;
					if (num == 0)
					{
					}
					this._multiportIndex = value;
					return;
				}
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x000DD710 File Offset: 0x000DB910
		public void Update()
		{
			short num = (short)33751050;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				SolidColorBrush solidColorBrush;
				SolidColorBrush fill;
				SolidColorBrush solidColorBrush2;
				switch (num2)
				{
				case 0:
					if (this.CorrectMatch)
					{
						num = (short)1177485317;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fill = solidColorBrush;
					num = (short)1265696771;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this._multiportIndex > 0)
					{
						num = (short)792002572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					this.differentialPort.Visibility = Visibility.Hidden;
					this.singleEndedPort.Visibility = Visibility.Visible;
					num = (short)176685060;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_14E;
				case 4:
				case 8:
					break;
				case 5:
					fill = solidColorBrush2;
					num = (short)408092681;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (this.IsSingleEnded)
					{
						num = (short)1909850114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.differentialPort.Visibility = Visibility.Visible;
					this.singleEndedPort.Visibility = Visibility.Hidden;
					num = (short)1444872200;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					return;
				case 9:
					num = (short)2087911424;
					goto IL_14E;
				case 10:
					goto IL_111;
				case 11:
					return;
				case 12:
				{
					num = (short)2101067645;
					short num3 = num;
					num = (short)897957757;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1032978432;
						if (num == 0)
						{
						}
						this.textblockFixtureName.Text = string.Format("Fixture B{0}'", this.MultiPortIndex);
						num = (short)285736967;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_111;
				}
				num = (short)312082433;
				if (num == 0)
				{
				}
				new SolidColorBrush(Color.FromArgb(byte.MaxValue, 142, 180, 227));
				solidColorBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 147, 205, 221));
				solidColorBrush2 = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 146, 208, 80));
				fill = null;
				num = (short)118620160;
				num2 = (int)((IntPtr)num);
				continue;
				IL_111:
				if (!base.IsInitialized)
				{
					num = (short)854654987;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1810759686;
				num2 = (int)((IntPtr)num);
				continue;
				IL_14E:
				this.diffPortPositive.Fill = fill;
				this.diffPortNegative.Fill = fill;
				this.singleEndedPort.Fill = fill;
				num = (short)527171585;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x04000580 RID: 1408
		private int _multiportIndex = -1;
	}
}
