using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200008C RID: 140
	[ComVisible(false)]
	public struct PnaChannel
	{
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0009B6B4 File Offset: 0x000998B4
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0009B724 File Offset: 0x00099924
		public int ChanNum
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1784298120;
				short num2 = num;
				num = (short)2068527752;
				switch (num2 == num)
				{
				default:
					num = (short)920715265;
					if (num == 0)
					{
					}
					num = (short)700383232;
					if (num == 0)
					{
					}
					num = (short)311754752;
					return this.int_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)57868289;
				if (num == 0)
				{
				}
				num = (short)1612302367;
				short num2 = num;
				num = (short)2139080735;
				switch (num2 == num)
				{
				default:
					num = (short)129368064;
					if (num == 0)
					{
					}
					num = (short)671678464;
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0009B794 File Offset: 0x00099994
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x0009B804 File Offset: 0x00099A04
		public string MeasurementClass
		{
			[CompilerGenerated]
			get
			{
				short num = (short)72115862;
				short num2 = num;
				num = (short)655648406;
				switch (num2 == num)
				{
				default:
					num = (short)478740481;
					if (num == 0)
					{
					}
					num = (short)28966912;
					if (num == 0)
					{
					}
					num = (short)759889920;
					return this.string_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)921553109;
				short num2 = num;
				num = (short)931973333;
				switch (num2 == num)
				{
				default:
					num = (short)1499660289;
					if (num == 0)
					{
					}
					num = (short)1053687808;
					if (num == 0)
					{
					}
					num = (short)413794304;
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x04000395 RID: 917
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04000396 RID: 918
		[CompilerGenerated]
		private string string_0;
	}
}
