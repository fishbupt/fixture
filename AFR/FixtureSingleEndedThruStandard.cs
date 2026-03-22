using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000085 RID: 133
	[ComVisible(false)]
	public class FixtureSingleEndedThruStandard : FixtureStandard
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x000024EE File Offset: 0x000006EE
		public FixtureSingleEndedThruStandard(FixtureNames fixName, StandardTypes stdType) : base(fixName, stdType)
		{
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00093380 File Offset: 0x00091580
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x000933F0 File Offset: 0x000915F0
		public Complex[] S11
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1997015033;
				short num2 = num;
				num = (short)1292568569;
				switch (num2 == num)
				{
				default:
					num = (short)1174863873;
					if (num == 0)
					{
					}
					num = (short)2038628352;
					num = (short)620560384;
					if (num == 0)
					{
					}
					return this.complex_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2120723600;
				short num2 = num;
				num = (short)289451152;
				switch (num2 == num)
				{
				default:
					num = (short)881262592;
					if (num == 0)
					{
					}
					num = (short)657915904;
					num = (short)1062797313;
					if (num == 0)
					{
					}
					this.complex_0 = value;
					return;
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00093460 File Offset: 0x00091660
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x000934D0 File Offset: 0x000916D0
		public Complex[] S12
		{
			[CompilerGenerated]
			get
			{
				short num = (short)259574782;
				short num2 = num;
				num = (short)1573112830;
				switch (num2 == num)
				{
				default:
					num = (short)2107375616;
					if (num == 0)
					{
					}
					num = (short)1164247040;
					num = (short)810352641;
					if (num == 0)
					{
					}
					return this.complex_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1102562668;
				short num2 = num;
				num = (short)1293337964;
				switch (num2 == num)
				{
				default:
					num = (short)75431936;
					if (num == 0)
					{
					}
					num = (short)308019200;
					num = (short)38010881;
					if (num == 0)
					{
					}
					this.complex_1 = value;
					return;
				}
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00093540 File Offset: 0x00091740
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x000935B0 File Offset: 0x000917B0
		public Complex[] S21
		{
			[CompilerGenerated]
			get
			{
				short num = (short)388639558;
				short num2 = num;
				num = (short)1629956934;
				switch (num2 == num)
				{
				default:
					num = (short)1845035009;
					if (num == 0)
					{
					}
					num = (short)1257046016;
					num = (short)812187648;
					if (num == 0)
					{
					}
					return this.complex_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1106469733;
				short num2 = num;
				num = (short)727212901;
				switch (num2 == num)
				{
				default:
					num = (short)9371649;
					if (num == 0)
					{
					}
					num = (short)1846018048;
					num = (short)586088448;
					if (num == 0)
					{
					}
					this.complex_2 = value;
					return;
				}
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00093620 File Offset: 0x00091820
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00093690 File Offset: 0x00091890
		public Complex[] S22
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2112680324;
				short num2 = num;
				num = (short)1818751364;
				switch (num2 == num)
				{
				default:
					num = (short)1224212480;
					if (num == 0)
					{
					}
					num = (short)322306048;
					num = (short)978386945;
					if (num == 0)
					{
					}
					return this.complex_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)473188380;
				short num2 = num;
				num = (short)2085242908;
				switch (num2 == num)
				{
				default:
					num = (short)1699151873;
					if (num == 0)
					{
					}
					num = (short)2066546688;
					num = (short)743374848;
					if (num == 0)
					{
					}
					this.complex_3 = value;
					return;
				}
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00093700 File Offset: 0x00091900
		public override bool? IsSingleEndedParamersAvailable()
		{
			short num = (short)2066947394;
			short num2 = num;
			num = (short)1195187522;
			switch (num2 == num)
			{
			default:
				num = (short)572325889;
				if (num == 0)
				{
				}
				num = (short)362348544;
				num = (short)1463484416;
				if (num == 0)
				{
				}
				return new bool?(this.S11 != null);
			}
		}

		// Token: 0x04000358 RID: 856
		[CompilerGenerated]
		private Complex[] complex_0;

		// Token: 0x04000359 RID: 857
		[CompilerGenerated]
		private Complex[] complex_1;

		// Token: 0x0400035A RID: 858
		[CompilerGenerated]
		private Complex[] complex_2;

		// Token: 0x0400035B RID: 859
		[CompilerGenerated]
		private Complex[] complex_3;
	}
}
