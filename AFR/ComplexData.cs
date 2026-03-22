using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000AC RID: 172
	[ComVisible(false)]
	public class ComplexData
	{
		// Token: 0x06000C07 RID: 3079 RVA: 0x000025CE File Offset: 0x000007CE
		public ComplexData()
		{
			this.myComplexStruct_0.Re = 0.0;
			this.myComplexStruct_0.Im = 0.0;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000025FE File Offset: 0x000007FE
		public ComplexData(double double_0, double double_1)
		{
			this.myComplexStruct_0.Re = double_0;
			this.myComplexStruct_0.Im = double_1;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000C2C84 File Offset: 0x000C0E84
		protected override void Finalize()
		{
			short num;
			try
			{
				num = (short)949307851;
				short num2 = num;
				num = (short)1858161099;
				switch (num2 == num)
				{
				default:
					num = (short)518389760;
					if (num == 0)
					{
					}
					break;
				}
			}
			finally
			{
				num = (short)209125377;
				if (num == 0)
				{
				}
				base.Finalize();
			}
			num = (short)1814429696;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x000C2D08 File Offset: 0x000C0F08
		public static ComplexData operator *(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)1747714048;
			num = (short)2079721389;
			short num2 = num;
			num = (short)512493485;
			switch (num2 == num)
			{
			default:
				num = (short)862257153;
				if (num == 0)
				{
				}
				num = (short)1139212288;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1.Re * myData2.Re - myData1.Im * myData2.Im,
					Im = myData1.Re * myData2.Im + myData1.Im * myData2.Re
				};
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000C2DB8 File Offset: 0x000C0FB8
		public static ComplexData operator /(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)1036255232;
			num = (short)61800449;
			if (num == 0)
			{
			}
			num = (short)360222999;
			short num2 = num;
			num = (short)1270649111;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2045509632;
				if (num == 0)
				{
				}
				ComplexData complexData = new ComplexData();
				ComplexData complexData2 = new ComplexData();
				complexData2.Re = myData2.Re;
				complexData2.Im = -myData2.Im;
				double num3 = myData2.Re * complexData2.Re - myData2.Im * complexData2.Im;
				complexData.Re = (myData1.Re * complexData2.Re - myData1.Im * complexData2.Im) / num3;
				complexData.Im = (myData1.Re * complexData2.Im + myData1.Im * complexData2.Re) / num3;
				return complexData;
			}
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000C2EA8 File Offset: 0x000C10A8
		public static ComplexData operator -(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)2123431936;
			num = (short)1442512897;
			if (num == 0)
			{
			}
			num = (short)1403857776;
			short num2 = num;
			num = (short)1373580144;
			switch (num2 == num)
			{
			default:
				num = (short)1771044864;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1.Re - myData2.Re,
					Im = myData1.Im - myData2.Im
				};
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000C2F3C File Offset: 0x000C113C
		public static ComplexData operator -(double myData1, ComplexData myData2)
		{
			short num = (short)1571422208;
			num = (short)1219712413;
			short num2 = num;
			num = (short)1545229725;
			switch (num2 == num)
			{
			default:
				num = (short)31391745;
				if (num == 0)
				{
				}
				num = (short)1921646592;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1 - myData2.Re,
					Im = -myData2.Im
				};
			}
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000C2FC8 File Offset: 0x000C11C8
		public static ComplexData operator *(ComplexData myData1, double myData2)
		{
			short num = (short)173539328;
			num = (short)2090774458;
			short num2 = num;
			num = (short)1614917562;
			switch (num2 == num)
			{
			default:
				num = (short)1732640769;
				if (num == 0)
				{
				}
				num = (short)852426752;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1.Re * myData2,
					Im = myData1.Im * myData2
				};
			}
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000C3054 File Offset: 0x000C1254
		public static ComplexData operator *(double myData1, ComplexData myData2)
		{
			short num = (short)1063256064;
			num = (short)83996924;
			short num2 = num;
			num = (short)1628549372;
			switch (num2 == num)
			{
			default:
				num = (short)127336448;
				if (num == 0)
				{
				}
				num = (short)262145;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData2.Re * myData1,
					Im = myData2.Im * myData1
				};
			}
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000C30E0 File Offset: 0x000C12E0
		public static ComplexData operator +(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)60948480;
			num = (short)1006343575;
			short num2 = num;
			num = (short)192845207;
			switch (num2 == num)
			{
			default:
				num = (short)539230209;
				if (num == 0)
				{
				}
				num = (short)540737536;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1.Re + myData2.Re,
					Im = myData1.Im + myData2.Im
				};
			}
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000C3174 File Offset: 0x000C1374
		public static ComplexData operator +(double myData1, ComplexData myData2)
		{
			short num = (short)248971264;
			num = (short)742326273;
			if (num == 0)
			{
			}
			num = (short)264847339;
			short num2 = num;
			num = (short)1241399275;
			switch (num2 == num)
			{
			default:
				num = (short)1433665536;
				if (num == 0)
				{
				}
				return new ComplexData
				{
					Re = myData1 + myData2.Re,
					Im = myData2.Im
				};
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x000C31FC File Offset: 0x000C13FC
		public static ComplexData operator /(int myData1, ComplexData myData2)
		{
			short num = (short)1997012992;
			num = (short)27188499;
			short num2 = num;
			num = (short)103210259;
			switch (num2 == num)
			{
			default:
				num = (short)2096955392;
				if (num == 0)
				{
				}
				num = (short)1894776833;
				if (num == 0)
				{
				}
				return (double)myData1 / myData2;
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x000C3270 File Offset: 0x000C1470
		public static ComplexData operator /(double myData1, ComplexData myData2)
		{
			short num = (short)38207488;
			num = (short)1203306497;
			if (num == 0)
			{
			}
			num = (short)1395665759;
			short num2 = num;
			num = (short)1399073631;
			switch (num2 == num)
			{
			default:
			{
				num = (short)259981312;
				if (num == 0)
				{
				}
				ComplexData complexData = new ComplexData();
				ComplexData complexData2 = new ComplexData();
				complexData2.Re = myData2.Re;
				complexData2.Im = -myData2.Im;
				double num3 = myData2.Re * complexData2.Re - myData2.Im * complexData2.Im;
				if (num3 == 0.0)
				{
					num3 = double.Epsilon;
				}
				complexData.Re = myData1 * complexData2.Re / num3;
				complexData.Im = myData1 * complexData2.Im / num3;
				return complexData;
			}
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x000C3350 File Offset: 0x000C1550
		public double Mag()
		{
			short num = (short)1484652544;
			num = (short)1302134785;
			if (num == 0)
			{
			}
			num = (short)1882335508;
			short num2 = num;
			num = (short)1378167060;
			switch (num2 == num)
			{
			default:
				num = (short)1617690624;
				if (num == 0)
				{
				}
				return Math.Sqrt(this.myComplexStruct_0.Re * this.myComplexStruct_0.Re + this.myComplexStruct_0.Im * this.myComplexStruct_0.Im);
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x000C33F0 File Offset: 0x000C15F0
		public double Phase()
		{
			short num = (short)1178927104;
			num = (short)1046844777;
			short num2 = num;
			num = (short)820876649;
			switch (num2 == num)
			{
			default:
				num = (short)1621032961;
				if (num == 0)
				{
				}
				num = (short)1317666816;
				if (num == 0)
				{
				}
				return Math.Atan2(this.myComplexStruct_0.Im, this.myComplexStruct_0.Re);
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x000C3474 File Offset: 0x000C1674
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x000C34E8 File Offset: 0x000C16E8
		public double Re
		{
			get
			{
				short num = (short)1992294400;
				num = (short)487585707;
				short num2 = num;
				num = (short)36566955;
				switch (num2 == num)
				{
				default:
					num = (short)992542720;
					if (num == 0)
					{
					}
					num = (short)2078212097;
					if (num == 0)
					{
					}
					return this.myComplexStruct_0.Re;
				}
			}
			set
			{
				short num = (short)1179910144;
				num = (short)1212547073;
				if (num == 0)
				{
				}
				num = (short)1419838919;
				short num2 = num;
				num = (short)364774855;
				switch (num2 == num)
				{
				default:
					num = (short)878706688;
					if (num == 0)
					{
					}
					this.myComplexStruct_0.Re = value;
					return;
				}
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x000C3560 File Offset: 0x000C1760
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x000C35D4 File Offset: 0x000C17D4
		public double Im
		{
			get
			{
				short num = (short)2043740160;
				num = (short)1052716158;
				short num2 = num;
				num = (short)1863789694;
				switch (num2 == num)
				{
				default:
					num = (short)67764225;
					if (num == 0)
					{
					}
					num = (short)1296433152;
					if (num == 0)
					{
					}
					return this.myComplexStruct_0.Im;
				}
			}
			set
			{
				short num = (short)1932853248;
				num = (short)1819065176;
				short num2 = num;
				num = (short)1589558104;
				switch (num2 == num)
				{
				default:
					num = (short)1457782784;
					if (num == 0)
					{
					}
					num = (short)41091073;
					if (num == 0)
					{
					}
					this.myComplexStruct_0.Im = value;
					return;
				}
			}
		}

		// Token: 0x04000481 RID: 1153
		private ComplexData.myComplexStruct myComplexStruct_0;

		// Token: 0x020000AD RID: 173
		[ComVisible(false)]
		[Serializable]
		public struct myComplexStruct
		{
			// Token: 0x04000482 RID: 1154
			public double Re;

			// Token: 0x04000483 RID: 1155
			public double Im;
		}
	}
}
