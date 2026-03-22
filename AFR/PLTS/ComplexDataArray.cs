using System;

namespace PLTS
{
	// Token: 0x02000013 RID: 19
	public class ComplexDataArray
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00026034 File Offset: 0x00024234
		public ComplexDataArray(int size)
		{
			this.size = size;
			this.complexData_0 = new ComplexData[this.size];
			for (int i = 0; i < this.size; i++)
			{
				this.complexData_0[i] = new ComplexData();
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00026080 File Offset: 0x00024280
		protected override void Finalize()
		{
			short num;
			try
			{
				num = (short)1222014746;
				short num2 = num;
				num = (short)15365914;
				switch (num2 == num)
				{
				default:
					num = (short)276496384;
					if (num == 0)
					{
					}
					this.size = 0;
					this.complexData_0 = null;
					break;
				}
			}
			finally
			{
				base.Finalize();
			}
			num = (short)762904577;
			if (num == 0)
			{
			}
			num = (short)1196621824;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00026110 File Offset: 0x00024310
		public static ComplexDataArray operator +(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)1754660868;
			int num2 = (int)((IntPtr)num);
			ComplexDataArray complexDataArray;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 1:
					num = (short)2098987011;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_127;
				case 3:
				{
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)1417936898;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] + myData2[num3];
					num3++;
					num = (short)1568669697;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					goto IL_13A;
				}
				if (myData1.Length != myData2.Length)
				{
					num = (short)947453957;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)189202432;
					num = (short)159129251;
					short num4 = num;
					num = (short)1056775843;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)605618176;
						if (num == 0)
						{
						}
						complexDataArray = new ComplexDataArray(myData1.Length);
						int num3 = 0;
						num = (short)1696595968;
						num2 = (int)((IntPtr)num);
						break;
					}
					}
				}
			}
			IL_127:
			num = (short)1909981185;
			if (num == 0)
			{
			}
			return complexDataArray;
			IL_13A:
			return null;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00026258 File Offset: 0x00024458
		public static ComplexDataArray operator -(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)1311703041;
			int num2 = (int)((IntPtr)num);
			ComplexDataArray complexDataArray;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return complexDataArray;
				case 2:
				case 5:
					num = (short)1907752964;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_140;
				case 4:
				{
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)355860481;
						if (num == 0)
						{
						}
						num = (short)1206321152;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] - myData2[num3];
					num3++;
					num = (short)898564098;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (myData1.Length != myData2.Length)
				{
					num = (short)1014890499;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)685244416;
					num = (short)1834193264;
					short num4 = num;
					num = (short)1711509872;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)649658368;
						if (num == 0)
						{
						}
						complexDataArray = new ComplexDataArray(myData1.Length);
						int num3 = 0;
						num = (short)1657929733;
						num2 = (int)((IntPtr)num);
						break;
					}
					}
				}
			}
			return complexDataArray;
			IL_140:
			return null;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000263A8 File Offset: 0x000245A8
		public static ComplexDataArray operator *(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)541261825;
			int num2 = (int)((IntPtr)num);
			ComplexDataArray complexDataArray;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return complexDataArray;
				case 1:
					goto IL_8A;
				case 2:
					num = (short)165019648;
					break;
				case 3:
					goto IL_131;
				case 4:
				{
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)1442512896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] * myData2[num3];
					num3++;
					num = (short)227868674;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					break;
				default:
					goto IL_8A;
				}
				num = (short)1829699588;
				num2 = (int)((IntPtr)num);
				continue;
				IL_8A:
				if (myData1.Length != myData2.Length)
				{
					num = (short)1781792771;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1977400044;
					short num4 = num;
					num = (short)202357484;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1031340032;
						if (num == 0)
						{
						}
						complexDataArray = new ComplexDataArray(myData1.Length);
						int num3 = 0;
						num = (short)1588527109;
						num2 = (int)((IntPtr)num);
						break;
					}
					}
				}
			}
			return complexDataArray;
			IL_131:
			num = (short)2003238913;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000264F8 File Offset: 0x000246F8
		public static ComplexDataArray operator /(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)2037317633;
			int num2 = (int)((IntPtr)num);
			ComplexDataArray complexDataArray;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return complexDataArray;
				case 1:
					goto IL_90;
				case 2:
					break;
				case 3:
					goto IL_140;
				case 4:
				{
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)1429929984;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] / myData2[num3];
					num3++;
					num = (short)273743874;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					num = (short)1616052225;
					if (num == 0)
					{
					}
					break;
				default:
					goto IL_90;
				}
				num = (short)683540484;
				num2 = (int)((IntPtr)num);
				continue;
				IL_90:
				if (myData1.Length != myData2.Length)
				{
					num = (short)2044133379;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)253689856;
					num = (short)1075212010;
					short num4 = num;
					num = (short)1618833130;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)615645184;
						if (num == 0)
						{
						}
						complexDataArray = new ComplexDataArray(myData1.Length);
						int num3 = 0;
						num = (short)624492549;
						num2 = (int)((IntPtr)num);
						break;
					}
					}
				}
			}
			return complexDataArray;
			IL_140:
			return null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00026648 File Offset: 0x00024848
		public static ComplexDataArray operator -(int myData1, ComplexDataArray myData2)
		{
			short num = (short)49283072;
			num = (short)1108697428;
			short num2 = num;
			num = (short)2124833108;
			switch (num2 == num)
			{
			default:
				num = (short)1792671744;
				if (num == 0)
				{
				}
				num = (short)2102198273;
				if (num == 0)
				{
				}
				return (double)myData1 - myData2;
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000266BC File Offset: 0x000248BC
		public static ComplexDataArray operator -(double myData1, ComplexDataArray myData2)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num = 0;
				short num2 = (short)433848321;
				if (num2 != 0)
				{
				}
				num2 = (short)1334444033;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_71;
					case 1:
						goto IL_5E;
					case 2:
					{
						num2 = (short)1672520993;
						short num4 = num2;
						num2 = (short)1161078049;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_71;
						default:
							num2 = (short)954335232;
							if (num2 == 0)
							{
								goto IL_5E;
							}
							goto IL_5E;
						}
						break;
					}
					case 3:
						return complexDataArray;
					}
					break;
					IL_5E:
					num2 = (short)110952448;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_71:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)1653800963;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						num2 = (short)2064973824;
						complexDataArray[num] = myData1 - myData2[num];
						num++;
						num2 = (short)759234562;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			return complexDataArray;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000267C8 File Offset: 0x000249C8
		public static ComplexDataArray operator /(int myData1, ComplexDataArray myData2)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num = 0;
				short num2 = (short)1952251905;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					num2 = (short)25493505;
					if (num2 != 0)
					{
					}
					switch (num3)
					{
					case 0:
						goto IL_76;
					case 1:
						goto IL_63;
					case 2:
					{
						num2 = (short)1268918083;
						short num4 = num2;
						num2 = (short)782903107;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_76;
						default:
							num2 = (short)486539264;
							if (num2 == 0)
							{
								goto IL_63;
							}
							goto IL_63;
						}
						break;
					}
					case 3:
						return complexDataArray;
					}
					break;
					IL_63:
					num2 = (short)173277184;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_76:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)1120993283;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						num2 = (short)940965888;
						complexDataArray[num] = myData1 / myData2[num];
						num++;
						num2 = (short)1546584066;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			return complexDataArray;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000268D4 File Offset: 0x00024AD4
		public static ComplexDataArray operator *(ComplexDataArray myData1, int myData2)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num = 0;
				short num2 = (short)243924993;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_6C;
					case 1:
						goto IL_59;
					case 2:
					{
						num2 = (short)533331969;
						if (num2 == 0)
						{
						}
						num2 = (short)851359222;
						short num4 = num2;
						num2 = (short)795719158;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_6C;
						default:
							num2 = (short)1045430272;
							if (num2 == 0)
							{
								goto IL_59;
							}
							goto IL_59;
						}
						break;
					}
					case 3:
						return complexDataArray;
					}
					break;
					IL_59:
					num2 = (short)1568735232;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_6C:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)1169227779;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						complexDataArray[num] = myData1[num] * (double)myData2;
						num++;
						num2 = (short)1354235904;
						num2 = (short)1183973378;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			return complexDataArray;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000269D4 File Offset: 0x00024BD4
		public static ComplexDataArray operator *(ComplexDataArray myData1, double myData2)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num = 0;
				short num2 = (short)1000538113;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_5B;
					case 1:
						num2 = (short)1566441473;
						if (num2 != 0)
						{
							goto IL_48;
						}
						goto IL_48;
					case 2:
					{
						num2 = (short)163514521;
						short num4 = num2;
						num2 = (short)585500825;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5B;
						default:
							num2 = (short)1449984000;
							if (num2 == 0)
							{
								goto IL_48;
							}
							goto IL_48;
						}
						break;
					}
					case 3:
						return complexDataArray;
					}
					break;
					IL_48:
					num2 = (short)1614610432;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_5B:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)816185347;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						num2 = (short)1083768832;
						complexDataArray[num] = myData1[num] * myData2;
						num++;
						num2 = (short)1475543042;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			return complexDataArray;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00026AD8 File Offset: 0x00024CD8
		public static ComplexDataArray operator /(ComplexDataArray myData1, double myData2)
		{
			ComplexDataArray complexDataArray;
			short num2;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num = 0;
				num2 = (short)819396609;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_5B;
					case 1:
						goto IL_48;
					case 2:
					{
						num2 = (short)833798300;
						short num4 = num2;
						num2 = (short)999407772;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5B;
						default:
							num2 = (short)592314368;
							if (num2 == 0)
							{
								goto IL_48;
							}
							goto IL_48;
						}
						break;
					}
					case 3:
						goto IL_EA;
					}
					break;
					IL_48:
					num2 = (short)1237123072;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_5B:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)471728131;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						num2 = (short)2143027200;
						complexDataArray[num] = myData1[num] * (1.0 / myData2);
						num++;
						num2 = (short)905052162;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			IL_EA:
			num2 = (short)1421869057;
			if (num2 == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00026BE4 File Offset: 0x00024DE4
		public static ComplexDataArray operator /(double myData1, ComplexDataArray myData2)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num = 0;
				short num2 = (short)1734803457;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_5B;
					case 1:
						goto IL_48;
					case 2:
					{
						num2 = (short)259453329;
						short num4 = num2;
						num2 = (short)1655501201;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5B;
						default:
							num2 = (short)1113849856;
							if (num2 == 0)
							{
								goto IL_48;
							}
							goto IL_48;
						}
						break;
					}
					case 3:
						return complexDataArray;
					}
					break;
					IL_48:
					num2 = (short)1518731264;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_5B:
					if (num >= complexDataArray.Length)
					{
						num2 = (short)1419313155;
						num3 = (int)((IntPtr)num2);
					}
					else
					{
						num2 = (short)705101825;
						if (num2 == 0)
						{
						}
						num2 = (short)229507072;
						complexDataArray[num] = myData1 / myData2[num];
						num++;
						num2 = (short)2142633986;
						num3 = (int)((IntPtr)num2);
					}
				}
			}
			return complexDataArray;
		}

		// Token: 0x1700003D RID: 61
		public ComplexData this[int index]
		{
			get
			{
				short num = (short)1772748800;
				num = (short)969769744;
				short num2 = num;
				num = (short)615547664;
				switch (num2 == num)
				{
				default:
					num = (short)793313281;
					if (num == 0)
					{
					}
					num = (short)846725120;
					if (num == 0)
					{
					}
					return this.complexData_0[index];
				}
			}
			set
			{
				short num = (short)1427046400;
				num = (short)24302721;
				short num2 = num;
				num = (short)1023792257;
				switch (num2 == num)
				{
				default:
					num = (short)1330577409;
					if (num == 0)
					{
					}
					num = (short)1474953216;
					if (num == 0)
					{
					}
					this.complexData_0[index] = value;
					return;
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00026DCC File Offset: 0x00024FCC
		public int Length
		{
			get
			{
				short num = (short)844824576;
				num = (short)2019622913;
				if (num == 0)
				{
				}
				num = (short)52764394;
				short num2 = num;
				num = (short)349118186;
				switch (num2 == num)
				{
				default:
					num = (short)1335033856;
					if (num == 0)
					{
					}
					return this.size;
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00026E3C File Offset: 0x0002503C
		public double[] Real
		{
			get
			{
				double[] array;
				for (;;)
				{
					array = new double[this.size];
					int num = 0;
					short num2 = (short)611647489;
					int num3 = (int)((IntPtr)num2);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_5B;
						case 1:
							goto IL_48;
						case 2:
						{
							num2 = (short)701322253;
							short num4 = num2;
							num2 = (short)308565005;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_5B;
							default:
								num2 = (short)633733120;
								if (num2 == 0)
								{
									goto IL_48;
								}
								goto IL_48;
							}
							break;
						}
						case 3:
							return array;
						}
						break;
						IL_48:
						num2 = (short)607387648;
						num3 = (int)((IntPtr)num2);
						continue;
						IL_5B:
						num2 = (short)17235969;
						if (num2 == 0)
						{
						}
						if (num >= this.size)
						{
							num2 = (short)892469251;
							num3 = (int)((IntPtr)num2);
						}
						else
						{
							num2 = (short)492306432;
							array[num] = this.complexData_0[num].Re;
							num++;
							num2 = (short)1554841602;
							num3 = (int)((IntPtr)num2);
						}
					}
				}
				return array;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00026F38 File Offset: 0x00025138
		public double[] Imag
		{
			get
			{
				double[] array;
				for (;;)
				{
					array = new double[this.size];
					int num = 0;
					short num2 = (short)1220542465;
					int num3 = (int)((IntPtr)num2);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_6C;
						case 1:
							goto IL_59;
						case 2:
						{
							num2 = (short)1095351465;
							short num4 = num2;
							num2 = (short)238075049;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6C;
							default:
								num2 = (short)1786118144;
								if (num2 == 0)
								{
								}
								num2 = (short)757071873;
								if (num2 == 0)
								{
									goto IL_59;
								}
								goto IL_59;
							}
							break;
						}
						case 3:
							return array;
						}
						break;
						IL_59:
						num2 = (short)425721856;
						num3 = (int)((IntPtr)num2);
						continue;
						IL_6C:
						if (num >= this.size)
						{
							num2 = (short)870383619;
							num3 = (int)((IntPtr)num2);
						}
						else
						{
							array[num] = this.complexData_0[num].Im;
							num++;
							num2 = (short)1738145792;
							num2 = (short)2059927554;
							num3 = (int)((IntPtr)num2);
						}
					}
				}
				return array;
			}
		}

		// Token: 0x0400003B RID: 59
		private int size;

		// Token: 0x0400003C RID: 60
		private ComplexData[] complexData_0;
	}
}
