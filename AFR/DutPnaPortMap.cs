using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200006F RID: 111
	[ComVisible(false)]
	public class DutPnaPortMap
	{
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00090008 File Offset: 0x0008E208
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x00090078 File Offset: 0x0008E278
		public int DutPhysicalPortNum
		{
			get
			{
				short num = (short)1099482448;
				short num2 = num;
				num = (short)2136851792;
				switch (num2 == num)
				{
				default:
					num = (short)705953793;
					if (num == 0)
					{
					}
					num = (short)1485504512;
					num = (short)1996685312;
					if (num == 0)
					{
					}
					return this.int_0;
				}
			}
			set
			{
				short num = (short)1240508118;
				short num2 = num;
				num = (short)803972822;
				switch (num2 == num)
				{
				default:
					num = (short)2108686337;
					if (num == 0)
					{
					}
					num = (short)1936457728;
					num = (short)1539506176;
					if (num == 0)
					{
					}
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x000900E8 File Offset: 0x0008E2E8
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x00090158 File Offset: 0x0008E358
		public int DutLogicalPortNum
		{
			get
			{
				short num = (short)1711800321;
				if (num == 0)
				{
				}
				num = (short)1825268859;
				short num2 = num;
				num = (short)1422484603;
				switch (num2 == num)
				{
				default:
					num = (short)1634140160;
					num = (short)2092957696;
					if (num == 0)
					{
					}
					return this.int_1;
				}
			}
			set
			{
				short num = (short)1587236848;
				short num2 = num;
				num = (short)1522028528;
				switch (num2 == num)
				{
				default:
					num = (short)1677262849;
					if (num == 0)
					{
					}
					num = (short)124583936;
					num = (short)1238040576;
					if (num == 0)
					{
					}
					this.int_1 = value;
					return;
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x000901C8 File Offset: 0x0008E3C8
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00090238 File Offset: 0x0008E438
		public int PnaTestPortNum
		{
			get
			{
				short num = (short)559284225;
				if (num == 0)
				{
				}
				num = (short)529257908;
				short num2 = num;
				num = (short)1721161140;
				switch (num2 == num)
				{
				default:
					num = (short)1359609856;
					num = (short)2090991616;
					if (num == 0)
					{
					}
					return this.int_2;
				}
			}
			set
			{
				short num = (short)1411850190;
				short num2 = num;
				num = (short)242556878;
				switch (num2 == num)
				{
				default:
					num = (short)944701440;
					if (num == 0)
					{
					}
					num = (short)1102708736;
					num = (short)1552678913;
					if (num == 0)
					{
					}
					this.int_2 = value;
					return;
				}
			}
		}

		// Token: 0x040002CB RID: 715
		private int int_0 = -1;

		// Token: 0x040002CC RID: 716
		private int int_1 = -1;

		// Token: 0x040002CD RID: 717
		private int int_2 = -1;
	}
}
