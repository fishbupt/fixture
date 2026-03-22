using System;

namespace PLTS
{
	// Token: 0x02000011 RID: 17
	public class ComplexData
	{
		// Token: 0x06000123 RID: 291 RVA: 0x0000223C File Offset: 0x0000043C
		public ComplexData()
		{
			this.myComplexStruct_0.Re = 0.0;
			this.myComplexStruct_0.Im = 0.0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000226C File Offset: 0x0000046C
		public ComplexData(double double_0, double double_1)
		{
			this.myComplexStruct_0.Re = double_0;
			this.myComplexStruct_0.Im = double_1;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0002566C File Offset: 0x0002386C
		protected override void Finalize()
		{
			short num;
			try
			{
				num = (short)686397656;
				short num2 = num;
				num = (short)2014615768;
				switch (num2 == num)
				{
				default:
					num = (short)941621249;
					if (num == 0)
					{
					}
					num = (short)2013724672;
					if (num == 0)
					{
					}
					break;
				}
			}
			finally
			{
				base.Finalize();
			}
			num = (short)632946688;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000256F0 File Offset: 0x000238F0
		public static ComplexData operator *(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)600529231;
			short num2 = num;
			num = (short)9197903;
			switch (num2 == num)
			{
			default:
				num = (short)224788481;
				if (num == 0)
				{
				}
				num = (short)1682636800;
				if (num == 0)
				{
				}
				num = (short)1643446272;
				return new ComplexData
				{
					Re = myData1.Re * myData2.Re - myData1.Im * myData2.Im,
					Im = myData1.Re * myData2.Im + myData1.Im * myData2.Re
				};
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000257A0 File Offset: 0x000239A0
		public static ComplexData operator /(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)1620591754;
			short num2 = num;
			num = (short)1749435530;
			switch (num2 == num)
			{
			default:
			{
				num = (short)859111425;
				if (num == 0)
				{
				}
				num = (short)1790771200;
				if (num == 0)
				{
				}
				num = (short)1791754240;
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

		// Token: 0x06000128 RID: 296 RVA: 0x00025890 File Offset: 0x00023A90
		public static ComplexData operator -(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)337551315;
			short num2 = num;
			num = (short)84254675;
			switch (num2 == num)
			{
			default:
				num = (short)1002635264;
				if (num == 0)
				{
				}
				num = (short)648413185;
				if (num == 0)
				{
				}
				num = (short)1087766528;
				return new ComplexData
				{
					Re = myData1.Re - myData2.Re,
					Im = myData1.Im - myData2.Im
				};
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00025924 File Offset: 0x00023B24
		public static ComplexData operator -(double myData1, ComplexData myData2)
		{
			short num = (short)1193476097;
			if (num == 0)
			{
			}
			num = (short)861329381;
			short num2 = num;
			num = (short)721278949;
			switch (num2 == num)
			{
			default:
				num = (short)1679360000;
				if (num == 0)
				{
				}
				num = (short)1074462720;
				return new ComplexData
				{
					Re = myData1 - myData2.Re,
					Im = -myData2.Im
				};
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000259B0 File Offset: 0x00023BB0
		public static ComplexData operator *(ComplexData myData1, double myData2)
		{
			short num = (short)1327603125;
			short num2 = num;
			num = (short)758357429;
			switch (num2 == num)
			{
			default:
				num = (short)1206190081;
				if (num == 0)
				{
				}
				num = (short)376832000;
				if (num == 0)
				{
				}
				num = (short)2013200384;
				return new ComplexData
				{
					Re = myData1.Re * myData2,
					Im = myData1.Im * myData2
				};
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00025A3C File Offset: 0x00023C3C
		public static ComplexData operator *(double myData1, ComplexData myData2)
		{
			short num = (short)1903550718;
			short num2 = num;
			num = (short)273539326;
			switch (num2 == num)
			{
			default:
				num = (short)447741953;
				if (num == 0)
				{
				}
				num = (short)768802816;
				if (num == 0)
				{
				}
				num = (short)1637548032;
				return new ComplexData
				{
					Re = myData2.Re * myData1,
					Im = myData2.Im * myData1
				};
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00025AC8 File Offset: 0x00023CC8
		public static ComplexData operator +(ComplexData myData1, ComplexData myData2)
		{
			short num = (short)2144765575;
			short num2 = num;
			num = (short)1304528519;
			switch (num2 == num)
			{
			default:
				num = (short)287506433;
				if (num == 0)
				{
				}
				num = (short)867762176;
				if (num == 0)
				{
				}
				num = (short)768999424;
				return new ComplexData
				{
					Re = myData1.Re + myData2.Re,
					Im = myData1.Im + myData2.Im
				};
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00025B5C File Offset: 0x00023D5C
		public static ComplexData operator +(double myData1, ComplexData myData2)
		{
			short num = (short)391628587;
			short num2 = num;
			num = (short)1152698155;
			switch (num2 == num)
			{
			default:
				num = (short)1086980097;
				if (num == 0)
				{
				}
				num = (short)1306394624;
				if (num == 0)
				{
				}
				num = (short)505872384;
				return new ComplexData
				{
					Re = myData1 + myData2.Re,
					Im = myData2.Im
				};
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00025BE4 File Offset: 0x00023DE4
		public static ComplexData operator /(int myData1, ComplexData myData2)
		{
			short num = (short)1297022977;
			if (num == 0)
			{
			}
			num = (short)322616467;
			short num2 = num;
			num = (short)1635302547;
			switch (num2 == num)
			{
			default:
				num = (short)1068892160;
				if (num == 0)
				{
				}
				num = (short)1199505408;
				return (double)myData1 / myData2;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00025C58 File Offset: 0x00023E58
		public static ComplexData operator /(double myData1, ComplexData myData2)
		{
			short num = (short)464257025;
			if (num == 0)
			{
			}
			num = (short)1588709256;
			short num2 = num;
			num = (short)545048456;
			switch (num2 == num)
			{
			default:
			{
				num = (short)77135872;
				if (num == 0)
				{
				}
				num = (short)669384704;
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

		// Token: 0x06000130 RID: 304 RVA: 0x00025D38 File Offset: 0x00023F38
		public double Mag()
		{
			short num = (short)2109214565;
			short num2 = num;
			num = (short)167382885;
			switch (num2 == num)
			{
			default:
				num = (short)671416321;
				if (num == 0)
				{
				}
				num = (short)432209920;
				if (num == 0)
				{
				}
				num = (short)1027735552;
				return Math.Sqrt(this.myComplexStruct_0.Re * this.myComplexStruct_0.Re + this.myComplexStruct_0.Im * this.myComplexStruct_0.Im);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00025DD8 File Offset: 0x00023FD8
		public double Phase()
		{
			short num = (short)1395438624;
			short num2 = num;
			num = (short)1717548064;
			switch (num2 == num)
			{
			default:
				num = (short)920584192;
				if (num == 0)
				{
				}
				num = (short)726532097;
				if (num == 0)
				{
				}
				num = (short)827719680;
				return Math.Atan2(this.myComplexStruct_0.Im, this.myComplexStruct_0.Re);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00025E5C File Offset: 0x0002405C
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00025ED0 File Offset: 0x000240D0
		public double Re
		{
			get
			{
				short num = (short)424580521;
				short num2 = num;
				num = (short)473732521;
				switch (num2 == num)
				{
				default:
					num = (short)1579941889;
					if (num == 0)
					{
					}
					num = (short)211550208;
					if (num == 0)
					{
					}
					num = (short)622854144;
					return this.myComplexStruct_0.Re;
				}
			}
			set
			{
				short num = (short)978784778;
				short num2 = num;
				num = (short)1469321738;
				switch (num2 == num)
				{
				default:
					num = (short)622985217;
					if (num == 0)
					{
					}
					num = (short)1634205696;
					if (num == 0)
					{
					}
					num = (short)1242103808;
					this.myComplexStruct_0.Re = value;
					return;
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00025F48 File Offset: 0x00024148
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00025FBC File Offset: 0x000241BC
		public double Im
		{
			get
			{
				short num = (short)1137552811;
				short num2 = num;
				num = (short)1960357291;
				switch (num2 == num)
				{
				default:
					num = (short)2124021760;
					if (num == 0)
					{
					}
					num = (short)779616257;
					if (num == 0)
					{
					}
					num = (short)258670592;
					return this.myComplexStruct_0.Im;
				}
			}
			set
			{
				short num = (short)2020147201;
				if (num == 0)
				{
				}
				num = (short)1859836665;
				short num2 = num;
				num = (short)1434311417;
				switch (num2 == num)
				{
				default:
					num = (short)360841216;
					if (num == 0)
					{
					}
					num = (short)419168256;
					this.myComplexStruct_0.Im = value;
					return;
				}
			}
		}

		// Token: 0x04000038 RID: 56
		private ComplexData.myComplexStruct myComplexStruct_0;

		// Token: 0x02000012 RID: 18
		[Serializable]
		private struct myComplexStruct
		{
			// Token: 0x04000039 RID: 57
			internal double Re;

			// Token: 0x0400003A RID: 58
			internal double Im;
		}
	}
}
