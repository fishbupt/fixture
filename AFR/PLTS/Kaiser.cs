using System;

namespace PLTS
{
	// Token: 0x02000015 RID: 21
	public class Kaiser
	{
		// Token: 0x0600014A RID: 330 RVA: 0x000271B0 File Offset: 0x000253B0
		public static double[] CreateWindow(int length, double beta)
		{
			double[] array;
			for (;;)
			{
				array = new double[length];
				short num = (short)1601044482;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)315130663;
					short num3 = num;
					num = (short)1287553831;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_1C;
					default:
						goto IL_1C;
					}
					IL_06:
					num = (short)259784705;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C:
					num = (short)1488781312;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						int num4;
						if (num4 >= length)
						{
							num = (short)1146028035;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double num5 = 2.0 * (double)num4 / (double)(length - 1) - 1.0;
						array[num4] = Kaiser.smethod_0(0, beta * Math.Sqrt(1.0 - num5 * num5)) / Kaiser.smethod_0(0, beta);
						num4++;
						goto IL_06;
					}
					case 1:
					case 6:
						num = (short)1739390976;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1379532800;
						if (length == 1)
						{
							num = (short)2091712516;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)684982273;
						if (num == 0)
						{
						}
						int num4 = 0;
						num = (short)1114832902;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					case 5:
						return array;
					case 4:
						array[0] = 1.0;
						num = (short)1802764293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return array;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00027340 File Offset: 0x00025540
		private static double smethod_0(int int_0, double double_0)
		{
			short num = (short)329711616;
			switch (num)
			{
			}
			double num2;
			for (;;)
			{
				num2 = 0.0;
				double[] array = new double[]
				{
					1.0,
					3.5156229,
					3.0899424,
					1.2067492,
					0.2659732,
					0.0360768,
					0.0045813
				};
				double[] array2 = new double[]
				{
					0.5,
					0.87890594,
					0.51498869,
					0.15084934,
					0.02658773,
					0.00301532,
					0.00032411
				};
				double[] array3 = new double[]
				{
					0.39894228,
					0.01328592,
					0.00225319,
					-0.00157565,
					0.00916281,
					-0.02057706,
					0.02635537,
					-0.01647633,
					0.00392377
				};
				double[] array4 = new double[]
				{
					0.39894228,
					-0.03988024,
					-0.00362018,
					0.00163801,
					-0.01031555,
					0.02282967,
					-0.02895312,
					0.01787654,
					-0.00420059
				};
				num = (short)1266024489;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					double num9;
					switch (num3)
					{
					case 0:
						num2 = -num2;
						num = (short)110362639;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)1340604453;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_5BD;
					case 3:
					{
						if (num4 <= 0)
						{
							num = (short)1563361320;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num5;
						double num6;
						double num7;
						num2 = num5 + (double)num4 * num6 * num7;
						num5 = num7;
						num7 = num2;
						num = (short)1373110321;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 51:
						num = (short)876740625;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					case 16:
						num = (short)852295710;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						if (int_0 == 0)
						{
							num = (short)503316524;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num8 = num2;
						num = (short)2111766573;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						int_0 = -int_0;
						num = (short)774438962;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						if (double_0 < 0.0)
						{
							num = (short)207880216;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return num2;
					case 9:
						num2 = num2 * Math.Exp(num9) / Math.Sqrt(num9);
						num = (short)1607663639;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (num4 < 0)
						{
							num = (short)900071459;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6;
						num2 = num2 * num6 + array2[num4];
						num4--;
						num = (short)1203240991;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						return num2;
					case 12:
					case 19:
						goto IL_390;
					case 13:
						num = (short)1858142209;
						if (num == 0)
						{
							goto IL_5BD;
						}
						goto IL_5BD;
					case 14:
						num2 = num2 * Math.Exp(num9) / Math.Sqrt(num9);
						num = (short)2041839650;
						num3 = (int)((IntPtr)num);
						continue;
					case 15:
						return num2;
					case 17:
					{
						if (num4 < 0)
						{
							num = (short)1749614606;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6;
						num2 = num2 * num6 + array4[num4];
						num4--;
						num = (short)370868228;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					case 31:
						num = (short)766836746;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						double num6 = double_0 / 3.75 * (double_0 / 3.75);
						num2 = array[6];
						num4 = 5;
						num = (short)109182981;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						goto IL_96;
					case 22:
						num = (short)472973344;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
					case 32:
						goto IL_3DA;
					case 24:
						num = (short)1751121948;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
						if (int_0 != 1)
						{
							num = (short)540540929;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3DA;
					case 26:
					case 34:
						num = (short)145752103;
						num3 = (int)((IntPtr)num);
						continue;
					case 27:
					{
						num9 *= 1E-10;
						double num5;
						num5 *= 1E-10;
						double num7;
						num7 *= 1E-10;
						num = (short)1795751957;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						if (int_0 % 2 == 1)
						{
							num = (short)2106130432;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return num2;
					case 29:
						goto IL_C8;
					case 30:
					{
						if (num4 < 0)
						{
							num = (short)601882646;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6;
						num2 = num2 * num6 + array[num4];
						num4--;
						num = (short)448987152;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 33:
						num2 = -num2;
						num = (short)1394475060;
						num3 = (int)((IntPtr)num);
						continue;
					case 35:
					{
						num = (short)224683775;
						short num10 = num;
						num = (short)1552312063;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_390;
						default:
							num = (short)46071808;
							if (num == 0)
							{
							}
							num2 *= num9;
							num = (short)1364656154;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 36:
					{
						double num5;
						num9 = num5;
						num = (short)1736900637;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						if (num9 < 3.75)
						{
							num = (short)1179648020;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6 = 3.75 / num9;
						num2 = array3[8];
						num4 = 7;
						num = (short)817364994;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						goto IL_86D;
					case 39:
						if (double_0 < 0.0)
						{
							num = (short)192544801;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 40:
					{
						double num7;
						double num8;
						num2 = num9 * num8 / num7;
						num = (short)1274150920;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 41:
						if (int_0 < 0)
						{
							num = (short)1626275847;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4F;
					case 42:
					{
						if (double_0 == 0.0)
						{
							num = (short)1278148646;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6 = 2.0 / num9;
						num9 = 0.0;
						double num7 = 1.0;
						double num5 = 0.0;
						int num11 = int_0 + (int)Math.Sqrt(40.0 * (double)int_0);
						num11 = 2 * num11;
						num4 = num11;
						num = (short)224002060;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 43:
						if (int_0 == 1)
						{
							num = (short)1299382283;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1731723306;
						num3 = (int)((IntPtr)num);
						continue;
					case 44:
						return num2;
					case 45:
					{
						if (num9 < 3.75)
						{
							num = (short)469696558;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6 = 3.75 / num9;
						num2 = array4[8];
						num4 = 7;
						num = (short)892207155;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 46:
					{
						double num6 = double_0 / 3.75 * (double_0 / 3.75);
						num2 = array2[6];
						num4 = 5;
						num = (short)1259929618;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 47:
					{
						if (num4 < 0)
						{
							num = (short)2142830601;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num6;
						num2 = num2 * num6 + array3[num4];
						num4--;
						num = (short)1218248717;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 48:
						if (num4 == int_0)
						{
							num = (short)1700397092;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C8;
					case 49:
					{
						double num7;
						if (Math.Abs(num7) > 10000000000.0)
						{
							num = (short)1419968539;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_96;
					}
					case 50:
						goto IL_4F;
					case 52:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)2084962347;
					num3 = (int)((IntPtr)num);
					continue;
					IL_4F:
					num9 = Math.Abs(double_0);
					num = (short)430899225;
					num3 = (int)((IntPtr)num);
					continue;
					IL_96:
					num = (short)1510998064;
					num3 = (int)((IntPtr)num);
					continue;
					IL_C8:
					num4--;
					num = (short)1433272320;
					num = (short)1852506131;
					num3 = (int)((IntPtr)num);
					continue;
					IL_390:
					num = (short)188874755;
					num3 = (int)((IntPtr)num);
					continue;
					IL_3DA:
					num = (short)1215823878;
					num3 = (int)((IntPtr)num);
					continue;
					IL_5BD:
					num = (short)162594863;
					num3 = (int)((IntPtr)num);
				}
			}
			return num2;
			IL_86D:
			return 0.0;
		}
	}
}
