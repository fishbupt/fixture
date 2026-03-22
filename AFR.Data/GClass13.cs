using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x02000010 RID: 16
[ComVisible(false)]
public class GClass13
{
	// Token: 0x0600009D RID: 157 RVA: 0x0000DD60 File Offset: 0x0000BF60
	public static Complex[] smethod_0(double[] double_3, Complex[] complex_0)
	{
		short num = (short)150994944;
		switch (num)
		{
		}
		Complex[] array5;
		for (;;)
		{
			double num2 = GClass13.double_0 - GClass13.double_1;
			double num3 = GClass13.double_0 + GClass13.double_1;
			double[] array = new double[complex_0.Length];
			double[] array2 = new double[complex_0.Length];
			double[] array3 = new double[complex_0.Length];
			double[] array4 = new double[complex_0.Length];
			array5 = new Complex[complex_0.Length];
			int num4 = 0;
			num = (short)747307024;
			int num5 = (int)((IntPtr)num);
			for (;;)
			{
				int num11;
				switch (num5)
				{
				case 0:
				case 11:
					num = (short)2018574340;
					num5 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					double num6 = GClass13.double_2;
					num = (short)1359872002;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 14:
					goto IL_25B;
				case 3:
				case 24:
					goto IL_A3;
				case 4:
				{
					int num7;
					if (num7 >= complex_0.Length)
					{
						num = (short)175374353;
						num5 = (int)((IntPtr)num);
						continue;
					}
					double[] array6;
					array4[num7] = array3[num7] - array6[num7];
					num7++;
					num = (short)600834048;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					num = (short)247595009;
					if (num == 0)
					{
					}
					if (array4[0] <= num2)
					{
						num = (short)488112149;
						num5 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1459748873;
					num5 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_1D9;
				case 7:
				{
					array3 = GClass13.smethod_1(array2);
					double num9;
					double num8 = GClass13.smethod_3(array3, double_3, out num9);
					double[] array6 = GClass13.smethod_4(double_3, num8);
					array6 = GClass13.smethod_2(array6);
					array6 = GClass13.smethod_1(array6);
					int num7 = 0;
					num = (short)419233803;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 8:
				case 13:
					num = (short)1529610259;
					num5 = (int)((IntPtr)num);
					continue;
				case 9:
					if (array4[0] >= num3)
					{
						num = (short)1395654657;
						num5 = (int)((IntPtr)num);
						continue;
					}
					goto IL_25B;
				case 10:
				{
					double[] array7 = GClass13.smethod_2(array7);
					int num10 = 0;
					num = (short)1978531853;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 12:
				{
					if (num11 >= complex_0.Length)
					{
						num = (short)59310095;
						num5 = (int)((IntPtr)num);
						continue;
					}
					double num6;
					array4[num11] += num6;
					num11++;
					num = (short)781451267;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 15:
				{
					num = (short)385810432;
					double num8;
					double[] array7 = GClass13.smethod_4(double_3, num8 / 2.0);
					array7 = GClass13.smethod_2(array7);
					array7 = GClass13.smethod_1(array7);
					int num12 = 0;
					num = (short)2129002514;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				case 23:
					num = (short)246284313;
					num5 = (int)((IntPtr)num);
					continue;
				case 17:
				{
					double num6 = 0.0;
					num = (short)1692270597;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 18:
				{
					num = (short)1272120471;
					short num13 = num;
					num = (short)1372259479;
					switch ((num13 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A3;
					default:
						num = (short)772341760;
						if (num == 0)
						{
							goto IL_1D9;
						}
						goto IL_1D9;
					}
					break;
				}
				case 19:
				{
					int num10;
					if (num10 >= complex_0.Length)
					{
						num = (short)1966604310;
						num5 = (int)((IntPtr)num);
						continue;
					}
					double[] array7;
					array5[num10] = Complex.FromPolarCoordinates(array[num10], array7[num10]);
					num10++;
					num = (short)1942945800;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 20:
				{
					int num12;
					if (num12 >= complex_0.Length)
					{
						num = (short)978518026;
						num5 = (int)((IntPtr)num);
						continue;
					}
					double[] array7;
					array7[num12] += array4[num12] / 2.0;
					num12++;
					num = (short)2006581254;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 21:
				{
					double num6 = -GClass13.double_2;
					num = (short)23199758;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 22:
					return array5;
				case 25:
					if (num4 >= complex_0.Length)
					{
						num = (short)904593415;
						num5 = (int)((IntPtr)num);
						continue;
					}
					array[num4] = Math.Sqrt(complex_0[num4].Magnitude);
					array2[num4] = complex_0[num4].Phase;
					Math.Atan2(complex_0[num4].Imaginary, complex_0[num4].Real);
					num4++;
					num = (short)144703511;
					num5 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_A3:
				num = (short)2113601548;
				num5 = (int)((IntPtr)num);
				continue;
				IL_1D9:
				num = (short)1786511380;
				num5 = (int)((IntPtr)num);
				continue;
				IL_25B:
				num11 = 0;
				num = (short)1538916376;
				num5 = (int)((IntPtr)num);
			}
		}
		return array5;
	}

	// Token: 0x0600009E RID: 158 RVA: 0x0000E258 File Offset: 0x0000C458
	public static double[] smethod_1(double[] double_3)
	{
		short num = (short)294780928;
		switch (num)
		{
		}
		double[] array;
		for (;;)
		{
			double num2 = 0.0;
			array = new double[double_3.Length];
			int num3 = 0;
			num = (short)1688797191;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				double num5;
				double num6;
				double num8;
				switch (num4)
				{
				case 0:
					goto IL_158;
				case 1:
					if (num5 >= -GClass13.double_1)
					{
						num = (short)1336213507;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1338114053;
					num4 = (int)((IntPtr)num);
					continue;
				case 2:
					num = (short)2052194305;
					num4 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)1056636932;
					num4 = (int)((IntPtr)num);
					continue;
				case 4:
					num6 = num2;
					goto IL_49;
				case 5:
					num6 = num2 + GClass13.double_2;
					goto IL_49;
				case 6:
					if (num3 != 0)
					{
						num = (short)1544945673;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)197066760;
					num4 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					num = (short)555374172;
					short num7 = num;
					num = (short)269964892;
					switch ((num7 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_21;
					default:
						num = (short)2000355328;
						if (num == 0)
						{
							goto IL_158;
						}
						goto IL_158;
					}
					break;
				}
				case 8:
					num8 = 0.0;
					goto IL_2A;
				case 9:
					num = (short)380633102;
					num4 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)1099890688;
					if (num5 <= GClass13.double_1)
					{
						num = (short)1847394306;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)606666753;
					if (num == 0)
					{
					}
					num = (short)1562574861;
					num4 = (int)((IntPtr)num);
					continue;
				case 11:
					if (num3 >= double_3.Length)
					{
						num = (short)1614413836;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1189150726;
					num4 = (int)((IntPtr)num);
					continue;
				case 12:
					return array;
				case 13:
					num6 = num2 - GClass13.double_2;
					goto IL_49;
				case 14:
					goto IL_21;
				}
				break;
				IL_2A:
				num5 = num8;
				num = (short)1020657674;
				num4 = (int)((IntPtr)num);
				continue;
				IL_21:
				num8 = double_3[num3] - double_3[num3 - 1];
				goto IL_2A;
				IL_49:
				num2 = num6;
				array[num3] = double_3[num3] + num2;
				num3++;
				num = (short)1678311424;
				num4 = (int)((IntPtr)num);
				continue;
				IL_158:
				num = (short)2010841099;
				num4 = (int)((IntPtr)num);
			}
		}
		return array;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x0000E4D8 File Offset: 0x0000C6D8
	public static double[] smethod_2(double[] double_3)
	{
		short num = (short)2063794176;
		switch (num)
		{
		}
		double[] array;
		for (;;)
		{
			array = new double[double_3.Length];
			int num2 = 0;
			num = (short)709427206;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					num = (short)1651048382;
					short num4 = num;
					num = (short)130154430;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4B;
					}
					goto Block_4;
				}
				case 1:
				case 2:
					num2++;
					num = (short)1696464903;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					if (num2 >= double_3.Length)
					{
						num = (short)1074462720;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num5 = Math.Floor(double_3[num2] / GClass13.double_2);
					double num6 = double_3[num2] - num5 * GClass13.double_2;
					num = (short)2073231364;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				{
					double num6;
					if (num6 > GClass13.double_1)
					{
						num = (short)1943207941;
						num3 = (int)((IntPtr)num);
						continue;
					}
					array[num2] = num6;
					num = (short)1148256257;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					double num6;
					array[num2] = num6 - GClass13.double_2;
					goto IL_4B;
				}
				case 6:
					goto IL_2A;
				case 7:
					num = (short)1535901696;
					goto IL_2A;
				}
				break;
				IL_2A:
				num = (short)1877016579;
				num3 = (int)((IntPtr)num);
				continue;
				IL_4B:
				num = (short)1952055298;
				num3 = (int)((IntPtr)num);
			}
		}
		Block_4:
		num = (short)1101594625;
		if (num == 0)
		{
		}
		num = (short)377683968;
		if (num == 0)
		{
		}
		return array;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0000E680 File Offset: 0x0000C880
	public static double smethod_3(double[] double_3, double[] double_4, out double double_5)
	{
		short num = (short)554134528;
		short num2 = num;
		num = (short)493775872;
		switch (num2 == num)
		{
		default:
		{
			num = (short)871301121;
			if (num == 0)
			{
			}
			num = (short)1761738752;
			num = (short)1407713280;
			if (num == 0)
			{
			}
			double num3;
			double num4;
			GClass13.smethod_5(double_4, double_3, out num3, out num4);
			double result = -num4 / GClass13.double_2;
			double_5 = num3;
			return result;
		}
		}
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000E700 File Offset: 0x0000C900
	public static double[] smethod_4(double[] double_3, double double_4)
	{
		double[] array;
		for (;;)
		{
			short num = (short)1802174465;
			if (num != 0)
			{
			}
			array = new double[double_3.Length];
			int num2 = 0;
			num = (short)1505099779;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return array;
				case 1:
					if (num2 >= double_3.Length)
					{
						num = (short)543817728;
						num3 = (int)((IntPtr)num);
						continue;
					}
					array[num2] = -double_4 * double_3[num2] * GClass13.double_2;
					num2++;
					num = (short)303431680;
					num = (short)1341063170;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_69;
				case 3:
				{
					num = (short)1395618050;
					short num4 = num;
					num = (short)619671810;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						num = (short)1228996608;
						if (num == 0)
						{
							goto IL_69;
						}
						goto IL_69;
					}
					break;
				}
				}
				break;
				IL_69:
				num = (short)1656160257;
				num3 = (int)((IntPtr)num);
			}
		}
		return array;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x0000E800 File Offset: 0x0000CA00
	public static bool smethod_5(double[] double_3, double[] double_4, out double double_5, out double double_6)
	{
		short num = (short)1804075008;
		switch (num)
		{
		}
		double num2;
		double num3;
		double num8;
		double num9;
		for (;;)
		{
			num2 = 0.0;
			num3 = 0.0;
			int num4 = 0;
			num = (short)831979528;
			int num5 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num5)
				{
				case 0:
				case 4:
					num = (short)1601961985;
					num5 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					int num6;
					if (num6 >= double_4.Length)
					{
						num = (short)2143801978;
						short num7 = num;
						num = (short)1600115322;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1334509568;
							if (num == 0)
							{
							}
							num = (short)445186057;
							num5 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						num8 += (double_3[num6] - num2) * (double_4[num6] - num3);
						num9 += Math.Pow(double_3[num6] - num2, 2.0);
						num6++;
					}
					num = (short)623706116;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					goto IL_226;
				case 3:
					if (num4 >= double_4.Length)
					{
						num = (short)621215750;
						num5 = (int)((IntPtr)num);
						continue;
					}
					num2 += double_3[num4];
					num3 += double_4[num4];
					num4++;
					num = (short)829030407;
					num5 = (int)((IntPtr)num);
					continue;
				case 5:
					if (Math.Abs(num9) <= 5E-324)
					{
						num = (short)1425670146;
						num5 = (int)((IntPtr)num);
						continue;
					}
					goto IL_23E;
				case 6:
				{
					num = (short)1250361345;
					if (num == 0)
					{
					}
					num2 /= (double)double_4.Length;
					num3 /= (double)double_4.Length;
					num8 = 0.0;
					num9 = 0.0;
					int num6 = 0;
					num = (short)1069416448;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				case 8:
					num = (short)1552023555;
					num5 = (int)((IntPtr)num);
					continue;
				case 9:
					num = (short)115474432;
					num = (short)2077687813;
					num5 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
		}
		IL_226:
		double_6 = double.PositiveInfinity;
		double_5 = double.NegativeInfinity;
		return false;
		IL_23E:
		double_6 = num8 / num9;
		double_5 = num3 - double_6 * num2;
		return true;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0000EA5C File Offset: 0x0000CC5C
	public static double smethod_6(double[] double_3, double[] double_4, double double_5)
	{
		short num = (short)2133327872;
		switch (num)
		{
		default:
		{
			num = (short)39190532;
			int num2 = (int)((IntPtr)num);
			double num4;
			double num6;
			double num7;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (num3 >= double_4.Length)
					{
						num = (short)1206452225;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num4 += double_4[num3];
					num3++;
					goto IL_D2;
				case 1:
				{
					num = (short)663879681;
					if (num == 0)
					{
					}
					num = (short)1095662295;
					short num5 = num;
					num = (short)2042067671;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_D2;
					case 1:
						goto IL_139;
					}
					goto Block_2;
				}
				case 2:
				case 3:
					num = (short)2039152640;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_153;
				}
				if (GClass13.smethod_5(double_3, double_4, out num6, out num7))
				{
					num = (short)1987248133;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num4 = 0.0;
				num3 = 0;
				num = (short)653918211;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D2:
				num = (short)1781268482;
				num2 = (int)((IntPtr)num);
			}
			Block_2:
			num = (short)792920064;
			IL_139:
			num = (short)370802688;
			if (num == 0)
			{
			}
			num4 /= (double)double_4.Length;
			return num4;
			IL_153:
			return num6 + double_5 * num7;
		}
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000EBC4 File Offset: 0x0000CDC4
	public static double smethod_7(double[] double_3, double[] double_4, double double_5)
	{
		short num = (short)1281111286;
		short num2 = num;
		num = (short)1969304822;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1256914944;
			if (num == 0)
			{
			}
			num = (short)1411514368;
			num = (short)1077346305;
			if (num == 0)
			{
			}
			double num3 = (double_5 - double_3[2]) / (double_3[1] - double_3[2]);
			double[] array = new double[]
			{
				(3.0 - 2.0 * num3) * num3 * num3,
				num3 * num3 * (double_5 - double_3[1]) / (double_3[2] - double_3[0]),
				(1.0 - num3) * (1.0 - num3) * (double_5 - double_3[2]) / (double_3[3] - double_3[1])
			};
			return array[0] * double_4[1] + (1.0 - array[0]) * double_4[2] + array[1] * (double_4[2] - double_4[0]) + array[2] * (double_4[3] - double_4[1]);
		}
		}
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0000ECCC File Offset: 0x0000CECC
	public static double smethod_8(double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		if (Math.Abs(double_4 - double_3) <= 5E-324)
		{
			short num;
			for (;;)
			{
				num = (short)390508946;
				short num2 = num;
				num = (short)618312082;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_44;
				}
			}
			IL_44:
			num = (short)752156673;
			if (num == 0)
			{
			}
			num = (short)87228416;
			if (num == 0)
			{
			}
			num = (short)740753408;
			throw new Exception("Cannot linear fit data, because x2 == x1.");
		}
		return (double_7 - double_3) * (double_6 - double_5) / (double_4 - double_3) + double_5;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x0000ED64 File Offset: 0x0000CF64
	public static Complex[] smethod_9(Complex[] complex_0, Complex[] complex_1, double double_3 = 0.0)
	{
		short num = (short)1282080768;
		switch (num)
		{
		default:
		{
			num = (short)1082458113;
			if (num != 0)
			{
			}
			Complex[] array5;
			for (;;)
			{
				double[] array = complex_0.smethod_15();
				double[] double_4 = complex_0.smethod_16();
				double[] array2 = complex_1.smethod_15();
				double[] double_5 = complex_1.smethod_16();
				double[] array3 = GClass13.smethod_1(double_4);
				double[] array4 = GClass13.smethod_1(double_5);
				int num2 = complex_0.Length;
				array5 = new Complex[num2];
				int num3 = 0;
				num = (short)145620995;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						return array5;
					case 1:
						if (num3 < num2)
						{
							double magnitude = Math.Sqrt(array[num3] * array2[num3]);
							double phase = (array3[num3] + (array4[num3] - double_3)) / 2.0;
							array5[num3] = Complex.FromPolarCoordinates(magnitude, phase);
							num3++;
							num = (short)685637634;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_99;
					case 2:
					{
						num = (short)751737082;
						short num5 = num;
						num = (short)811112698;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_99;
						default:
							num = (short)418578432;
							if (num != 0)
							{
								goto IL_3E;
							}
							goto IL_3E;
						}
						break;
					}
					case 3:
						num = (short)892862464;
						goto IL_3E;
					}
					break;
					IL_3E:
					num = (short)1262419969;
					num4 = (int)((IntPtr)num);
					continue;
					IL_99:
					num = (short)1783234560;
					num4 = (int)((IntPtr)num);
				}
			}
			return array5;
		}
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
	public static List<Tuple<double, double>> smethod_10(Complex[] complex_0)
	{
		short num = (short)1826619392;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = complex_0.Length;
			num = (short)1473970182;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				int num4;
				List<Tuple<double, double>> list;
				double num7;
				switch (num3)
				{
				case 0:
					if (num4 > 0)
					{
						num = (short)1828913154;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				case 1:
					if (num4 >= num2)
					{
						num = (short)451346443;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1751711744;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)282742458;
					short num5 = num;
					num = (short)1173966522;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_69;
					default:
					{
						num = (short)639959040;
						if (num == 0)
						{
						}
						double num6 = complex_0[num4].Phase - complex_0[num4 - 1].Phase;
						num = (short)1885601796;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 3:
				case 13:
					goto IL_21;
				case 4:
				{
					double num6;
					if (num6 > GClass13.double_1)
					{
						num = (short)1967063049;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)279838727;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				case 8:
					num = (short)1942159361;
					num3 = (int)((IntPtr)num);
					continue;
				case 6:
					num = (short)1427505152;
					if (num2 < 2)
					{
						num = (short)354942988;
						num3 = (int)((IntPtr)num);
						continue;
					}
					list = new List<Tuple<double, double>>();
					num7 = 0.0;
					num4 = 0;
					num = (short)1608253441;
					if (num == 0)
					{
					}
					num = (short)1673134085;
					num3 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					double num6;
					if (num6 < -1.0 * GClass13.double_1)
					{
						num = (short)1061945354;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				}
				case 9:
					num7 -= GClass13.double_2;
					num = (short)1549795341;
					num3 = (int)((IntPtr)num);
					continue;
				case 10:
					num7 += GClass13.double_2;
					goto IL_69;
				case 11:
					return list;
				case 12:
					goto IL_287;
				}
				break;
				IL_21:
				list.Add(new Tuple<double, double>(complex_0[num4].Magnitude, complex_0[num4].Phase + num7));
				num4++;
				num = (short)58982408;
				num3 = (int)((IntPtr)num);
				continue;
				IL_69:
				num = (short)1225523203;
				num3 = (int)((IntPtr)num);
			}
		}
		IL_287:
		throw new ArgumentException("Cannot unwrapped phase of a complex array which length is less than 2.");
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0000F180 File Offset: 0x0000D380
	public static Complex[] smethod_11(double[] double_3, Complex[] complex_0, double[] double_4)
	{
		short num = (short)215023616;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_3.Length;
			int num3 = double_4.Length;
			num = (short)637206536;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				double num5;
				List<double> list;
				List<double> list2;
				Complex[] array2;
				int num8;
				int num9;
				double[] array4;
				double[] array5;
				switch (num4)
				{
				case 0:
				case 7:
					num = (short)794886154;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_1AD;
				case 2:
					if (num5 > double_3[num2 - 1])
					{
						num = (short)407568393;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BE;
				case 3:
				{
					int num6;
					if (num6 >= num2)
					{
						num = (short)1352794117;
						num4 = (int)((IntPtr)num);
						continue;
					}
					Complex complex = complex_0[num6];
					list.Add(complex.Magnitude);
					list2.Add(complex.Phase);
					num6++;
					num = (short)953942027;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 11:
					num = (short)1759576067;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					double[] array = GClass13.smethod_1(list2.ToArray());
					double num7 = double_4[0];
					num = (short)1255211020;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					return array2;
				case 8:
				{
					if (complex_0.Length != num2)
					{
						num = (short)1957036046;
						num4 = (int)((IntPtr)num);
						continue;
					}
					list = new List<double>(num2 + 2);
					list2 = new List<double>(num2 + 2);
					int num6 = 0;
					num = (short)1435435012;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 9:
				{
					double double_5 = double_3[num2 - 2];
					double double_6 = list[num2 - 2];
					double[] array;
					double double_7 = array[num2 - 2];
					double double_8 = double_3[num2 - 1];
					double double_9 = list[num2 - 1];
					double double_10 = array[num2 - 1];
					double item = GClass13.smethod_8(double_5, double_8, double_6, double_9, num5);
					double item2 = GClass13.smethod_8(double_5, double_8, double_7, double_10, num5);
					list.Add(item);
					list2.Add(item2);
					double[] array3 = new double[1 + double_3.Length];
					double_3.CopyTo(array3, 0);
					array3[array3.Length - 1] = num5;
					double_3 = array3;
					num = (short)1410596865;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				{
					if (num8 >= num9)
					{
						num = (short)1738211334;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double magnitude = array4[num8];
					double phase = array5[num8];
					Complex complex2 = Complex.FromPolarCoordinates(magnitude, phase);
					array2[num8] = complex2;
					num8++;
					num = (short)2010330436;
					short num10 = num;
					num = (short)624440644;
					switch ((num10 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1AD;
					default:
						num = (short)233897984;
						if (num == 0)
						{
						}
						num = (short)1625423879;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 12:
				{
					double num7;
					if (num7 < double_3[0])
					{
						num = (short)1334640640;
						num = (short)707592205;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				}
				case 13:
				{
					double double_11 = double_3[0];
					double double_12 = list[0];
					double[] array;
					double double_13 = array[0];
					double double_14 = double_3[1];
					double double_15 = list[1];
					double double_16 = array[1];
					double num7;
					double item3 = GClass13.smethod_8(double_11, double_14, double_12, double_15, num7);
					double item4 = GClass13.smethod_8(double_11, double_14, double_13, double_16, num7);
					list.Insert(0, item3);
					list2.Insert(0, item4);
					double[] array6 = new double[1 + double_3.Length];
					array6[0] = num7;
					double_3.CopyTo(array6, 1);
					double_3 = array6;
					num = (short)2127233039;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					goto IL_411;
				case 15:
					goto IL_21;
				}
				break;
				IL_21:
				num5 = double_4[num3 - 1];
				num2 = double_3.Length;
				num = (short)1816854530;
				num4 = (int)((IntPtr)num);
				continue;
				IL_1BE:
				double[] double_17 = list.ToArray();
				double[] double_18 = GClass13.smethod_1(list2.ToArray());
				array4 = GClass13.smethod_12(double_3, double_17, double_4);
				array5 = GClass13.smethod_12(double_3, double_18, double_4);
				num9 = array4.Length;
				array2 = new Complex[num9];
				num8 = 0;
				num = (short)1104674816;
				num4 = (int)((IntPtr)num);
				continue;
				IL_1AD:
				num = (short)2061893633;
				if (num == 0)
				{
					goto IL_1BE;
				}
				goto IL_1BE;
			}
		}
		IL_411:
		throw new Exception("Interpolate_with_Extrapolate_1_Point_at_Each_End(): cannot interpolate frequency data, because number of frequency points does not equal to number of measurement data.");
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0000F5AC File Offset: 0x0000D7AC
	public static double[] smethod_12(double[] double_3, double[] double_4, double[] double_5)
	{
		short num = (short)2009464832;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_3.Length;
			int num3 = double_5.Length;
			num = (short)126222356;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				int num5;
				switch (num4)
				{
				case 0:
					num5 = num2 - 1;
					num = (short)1068236803;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					double num6;
					if (num6 == double_3[num5])
					{
						num = (short)198377481;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1749614599;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 13:
					num = (short)1588002832;
					num4 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_1A2;
				case 4:
				{
					double[] array;
					return array;
				}
				case 5:
				{
					double[] double_6 = new double[]
					{
						double_3[0],
						double_3[1],
						double_3[2],
						double_3[3]
					};
					double[] double_7 = new double[]
					{
						double_4[0],
						double_4[1],
						double_4[2],
						double_4[3]
					};
					double num6;
					double[] array;
					int num7;
					array[num7] = GClass13.smethod_6(double_6, double_7, num6);
					num = (short)1382678556;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_317;
				case 7:
					if (num5 < 1)
					{
						num = (short)329646080;
						num = (short)1597505541;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1300561926;
					num4 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					num = (short)1199369768;
					short num8 = num;
					num = (short)1655238184;
					switch ((num8 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_317;
					default:
						num = (short)246153216;
						if (num == 0)
						{
						}
						num = (short)102498305;
						if (num != 0)
						{
							goto IL_1A2;
						}
						goto IL_1A2;
					}
					break;
				}
				case 9:
				{
					double[] array;
					int num7;
					array[num7] = double_4[num5];
					num = (short)1552744473;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				{
					double num6;
					double num9;
					if (num6 >= num9)
					{
						num = (short)555024401;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_266;
				}
				case 11:
					goto IL_266;
				case 12:
				{
					double num6;
					double num10;
					if (num6 >= num10)
					{
						num = (short)720175115;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_117;
				}
				case 14:
				{
					double[] double_8 = new double[]
					{
						double_3[num2 - 4],
						double_3[num2 - 3],
						double_3[num2 - 2],
						double_3[num2 - 1]
					};
					double[] double_9 = new double[]
					{
						double_4[num2 - 4],
						double_4[num2 - 3],
						double_4[num2 - 2],
						double_4[num2 - 1]
					};
					double num6;
					double[] array;
					int num7;
					array[num7] = GClass13.smethod_6(double_8, double_9, num6);
					num = (short)1836515357;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 15:
					if (num5 > num2 - 1)
					{
						num = (short)725024768;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A2;
				case 16:
				{
					if (num5 >= num2 - 1)
					{
						num = (short)1203765266;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double num9 = double_3[num5];
					double num10 = double_3[num5 + 1];
					num = (short)269287434;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 17:
					num = (short)359202828;
					num4 = (int)((IntPtr)num);
					continue;
				case 18:
					goto IL_117;
				case 19:
				case 27:
					num = (short)1141571608;
					num4 = (int)((IntPtr)num);
					continue;
				case 20:
				{
					if (num2 < 4)
					{
						num = (short)37486614;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double[] array = new double[num3];
					num5 = 0;
					int num7 = 0;
					num = (short)1783693339;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 21:
				case 25:
				case 28:
				case 29:
				{
					int num7;
					num7++;
					num = (short)1554907155;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 22:
					goto IL_529;
				case 23:
					if (num5 < 0)
					{
						num = (short)1213857818;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)696844303;
					num4 = (int)((IntPtr)num);
					continue;
				case 24:
				{
					int num7;
					if (num7 >= num3)
					{
						num = (short)721223684;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double num6 = double_5[num7];
					num = (short)1659830274;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 26:
					num5 = 0;
					num = (short)673251336;
					num4 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_117:
				num = (short)640352279;
				num4 = (int)((IntPtr)num);
				continue;
				IL_1A2:
				num = (short)1843593217;
				num4 = (int)((IntPtr)num);
				continue;
				IL_266:
				num5++;
				num = (short)842596365;
				num4 = (int)((IntPtr)num);
				continue;
				IL_317:
				if (num5 + 3 > num2 - 1)
				{
					num = (short)1060503566;
					num4 = (int)((IntPtr)num);
				}
				else
				{
					double[] double_10 = new double[]
					{
						double_3[num5 - 1],
						double_3[num5],
						double_3[num5 + 1],
						double_3[num5 + 2]
					};
					double[] double_11 = new double[]
					{
						double_4[num5 - 1],
						double_4[num5],
						double_4[num5 + 1],
						double_4[num5 + 2]
					};
					double num6;
					double[] array;
					int num7;
					array[num7] = GClass13.smethod_7(double_10, double_11, num6);
					num = (short)1664614421;
					num4 = (int)((IntPtr)num);
				}
			}
		}
		IL_529:
		throw new Exception("AFR.MathUtility.Interpolate(): cannot extrapolate frequency data, data length must be greater than 4.");
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
	public static Complex[] smethod_13(double[] double_3, double[] double_4, Complex[] complex_0, bool bool_0, int int_0 = 7)
	{
		short num = (short)1752170496;
		switch (num)
		{
		}
		Complex[] array6;
		for (;;)
		{
			double[] array = complex_0.smethod_15();
			double[] array2 = complex_0.smethod_16();
			array2.smethod_7();
			double[] double_5 = double_4;
			double[] double_6 = array;
			double[] double_7 = array2;
			num = (short)1646264337;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num8;
				int num9;
				switch (num2)
				{
				case 0:
				{
					double[] array3 = new double[int_0];
					double[] array4 = new double[int_0];
					double[] array5 = new double[int_0];
					num = (short)1389821960;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num = (short)2025586704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double[] array3;
					int num5;
					array3[num5] = double_4[num3];
					double[] array4;
					array4[num5] = array[num3];
					double[] array5;
					array5[num5] = array2[num3];
					num5++;
					num3++;
					num = (short)904275138;
					short num6 = num;
					num = (short)1450714306;
					switch ((num6 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_3F;
					default:
						num = (short)2073690112;
						if (num == 0)
						{
						}
						num = (short)1143341071;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				{
					int num7;
					if (num7 >= int_0)
					{
						num = (short)1729953795;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double[] array3;
					array3[num7] = double_4[num7];
					double[] array4;
					array4[num7] = array[num7];
					double[] array5;
					array5[num7] = array2[num7];
					num7++;
					num = (short)1429143559;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					num = (short)1756102665;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_3F;
				case 5:
					num = (short)95223809;
					if (num != 0)
					{
						goto IL_122;
					}
					goto IL_122;
				case 6:
				case 15:
					num = (short)195231745;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				case 10:
					num = (short)1805385730;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					if (bool_0)
					{
						num = (short)495058958;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num4 = double_4.Length;
					int num5 = 0;
					int num3 = num4 - int_0;
					num = (short)372899846;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
				case 16:
				{
					double[] array3;
					double_5 = array3;
					double[] array4;
					double_6 = array4;
					double[] array5;
					double_7 = array5;
					num = (short)360644612;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					goto IL_122;
				case 12:
				{
					if (num8 >= num9)
					{
						num = (short)554303501;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double double_8 = double_3[num8];
					double magnitude = GClass13.smethod_6(double_5, double_6, double_8);
					double phase = GClass13.smethod_6(double_5, double_7, double_8);
					array6[num8] = Complex.FromPolarCoordinates(magnitude, phase);
					num8++;
					num = (short)1153892363;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 13:
					goto IL_357;
				case 14:
				{
					int num7 = 0;
					num = (short)1793589258;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 17:
					if (array.Length > int_0)
					{
						num = (short)925958144;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3F;
				}
				break;
				IL_3F:
				num9 = double_3.Length;
				array6 = new Complex[num9];
				num8 = 0;
				num = (short)1414463493;
				num2 = (int)((IntPtr)num);
				continue;
				IL_122:
				num = (short)1328873484;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_357:
		num = (short)1091239936;
		return array6;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x0000FE60 File Offset: 0x0000E060
	// Note: this type is marked as 'beforefieldinit'.
	static GClass13()
	{
		short num = (short)884473857;
		if (num == 0)
		{
		}
		num = (short)1507902418;
		short num2 = num;
		num = (short)174310354;
		switch (num2 == num)
		{
		default:
			num = (short)462880768;
			break;
		case true:
			break;
		}
		num = (short)1014759424;
		if (num == 0)
		{
		}
		GClass13.double_0 = 0.0;
		GClass13.double_1 = 3.141592653589793;
		GClass13.double_2 = 2.0 * GClass13.double_1;
	}

	// Token: 0x04000033 RID: 51
	private static double double_0;

	// Token: 0x04000034 RID: 52
	private static double double_1;

	// Token: 0x04000035 RID: 53
	private static double double_2;

	// Token: 0x04000036 RID: 54
	[NonSerialized]
	string string_0 = 32;
}
