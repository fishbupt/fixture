using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace AFR.UI
{
	// Token: 0x020000CC RID: 204
	[ComVisible(false)]
	public partial class IllustrationFixtureATA : UserControl
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x000026C8 File Offset: 0x000008C8
		public IllustrationFixtureATA()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000DB7C8 File Offset: 0x000D99C8
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x000DB838 File Offset: 0x000D9A38
		public bool IsSingleEnded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)365625344;
				num = (short)1484193793;
				if (num == 0)
				{
				}
				num = (short)80096839;
				short num2 = num;
				num = (short)413347399;
				switch (num2 == num)
				{
				default:
					num = (short)923140096;
					if (num == 0)
					{
					}
					return this.<IsSingleEnded>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)335478784;
				num = (short)1151843406;
				short num2 = num;
				num = (short)1490730062;
				switch (num2 == num)
				{
				default:
					num = (short)1781202945;
					if (num == 0)
					{
					}
					num = (short)78184448;
					if (num == 0)
					{
					}
					this.<IsSingleEnded>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000DB8A8 File Offset: 0x000D9AA8
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x000DB918 File Offset: 0x000D9B18
		public bool IsZeroThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)909836288;
				num = (short)190671452;
				short num2 = num;
				num = (short)811100764;
				switch (num2 == num)
				{
				default:
					num = (short)40894465;
					if (num == 0)
					{
					}
					num = (short)1668284416;
					if (num == 0)
					{
					}
					return this.<IsZeroThru>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)249430016;
				num = (short)398097265;
				short num2 = num;
				num = (short)1955822449;
				switch (num2 == num)
				{
				default:
					num = (short)489750529;
					if (num == 0)
					{
					}
					num = (short)1789788160;
					if (num == 0)
					{
					}
					this.<IsZeroThru>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000DB988 File Offset: 0x000D9B88
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000DB9F8 File Offset: 0x000D9BF8
		public bool CorrectMatch
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1497825280;
				num = (short)91007264;
				short num2 = num;
				num = (short)1662101792;
				switch (num2 == num)
				{
				default:
					num = (short)1447231488;
					if (num == 0)
					{
					}
					num = (short)121962497;
					if (num == 0)
					{
					}
					return this.<CorrectMatch>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2017067008;
				num = (short)1515917316;
				short num2 = num;
				num = (short)1411977220;
				switch (num2 == num)
				{
				default:
					num = (short)127401984;
					if (num == 0)
					{
					}
					num = (short)238813185;
					if (num == 0)
					{
					}
					this.<CorrectMatch>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000DBA68 File Offset: 0x000D9C68
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x000DBAD8 File Offset: 0x000D9CD8
		public int MultiPortIndex
		{
			get
			{
				short num = (short)1408368640;
				num = (short)245079624;
				short num2 = num;
				num = (short)1465687624;
				switch (num2 == num)
				{
				default:
					num = (short)1687355393;
					if (num == 0)
					{
					}
					num = (short)739835904;
					if (num == 0)
					{
					}
					return this._multiportIndex;
				}
			}
			set
			{
				short num = (short)328335360;
				num = (short)17284801;
				short num2 = num;
				num = (short)2123480769;
				switch (num2 == num)
				{
				default:
					num = (short)454688768;
					if (num == 0)
					{
					}
					num = (short)1645543425;
					if (num == 0)
					{
					}
					this._multiportIndex = value;
					return;
				}
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x000DBB48 File Offset: 0x000D9D48
		public void Update()
		{
			short num = (short)2030632960;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					this.zeroThru.Visibility = Visibility.Visible;
					this.nonZeroThru.Visibility = Visibility.Collapsed;
					num = (short)1328807940;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				case 4:
					goto IL_112;
				case 3:
					if (this.IsZeroThru)
					{
						num = (short)1518206977;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.zeroThru.Visibility = Visibility.Collapsed;
					this.nonZeroThru.Visibility = Visibility.Visible;
					num = (short)1048576002;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					return;
				}
				num = (short)1136918528;
				if (!base.IsInitialized)
				{
					num = (short)1416364037;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.fixtureA.IsSingleEnded = this.IsSingleEnded;
					this.fixtureA.MultiPortIndex = this.MultiPortIndex;
					this.fixtureA.Update();
					num = (short)2081030147;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_112:
			num = (short)1774780417;
			if (num == 0)
			{
			}
			num = (short)2059002938;
			short num3 = num;
			num = (short)1143792698;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				num = (short)1661403136;
				if (num == 0)
				{
				}
				this.fixtureA2.IsSingleEnded = this.IsSingleEnded;
				this.fixtureA2.CorrectMatch = this.CorrectMatch;
				this.fixtureA2.MultiPortIndex = this.MultiPortIndex;
				this.fixtureA2.Update();
				return;
			}
		}

		// Token: 0x0400055E RID: 1374
		private int _multiportIndex = -1;
	}
}
