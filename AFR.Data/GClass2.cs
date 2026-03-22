using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000005 RID: 5
[ComVisible(false)]
public static class GClass2
{
	// Token: 0x0600001B RID: 27 RVA: 0x00003ACC File Offset: 0x00001CCC
	public static int smethod_0(this double[] double_1)
	{
		short num = (short)881917952;
		switch (num)
		{
		}
		int result;
		for (;;)
		{
			num = (short)861324222;
			short num2 = num;
			num = (short)12829630;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_C7:
				num = (short)767819780;
				num3 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_DB;
			default:
				goto IL_DB;
			}
			double num4;
			int num6;
			for (;;)
			{
				IL_A2:
				switch (num3)
				{
				case 0:
				case 3:
					num = (short)601948162;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					double num5;
					num4 = num5;
					result = num6;
					num = (short)346292230;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					if (num6 < double_1.Length)
					{
						double num5 = double_1[num6];
						num = (short)1042415621;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C7;
				case 4:
					goto IL_13B;
				case 5:
				{
					double num5;
					if (num5 > num4)
					{
						num = (short)2053898240;
						num = (short)414777345;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				}
				case 6:
					goto IL_21;
				}
				break;
				IL_21:
				num6++;
				num = (short)1633746944;
				num3 = (int)((IntPtr)num);
			}
			continue;
			IL_DB:
			num = (short)1531510784;
			if (num == 0)
			{
			}
			num4 = double_1[0];
			result = 0;
			num6 = 1;
			num = (short)1600520195;
			num3 = (int)((IntPtr)num);
			goto IL_A2;
		}
		IL_13B:
		num = (short)698023937;
		if (num == 0)
		{
		}
		return result;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00003C28 File Offset: 0x00001E28
	public static void smethod_1(this double[] double_1, double double_2)
	{
		for (;;)
		{
			int num = 0;
			short num2 = (short)1720975360;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)1904934912;
				switch (num3)
				{
				case 0:
				case 2:
					num2 = (short)1133969409;
					if (num2 == 0)
					{
					}
					num2 = (short)992477187;
					num3 = (int)((IntPtr)num2);
					continue;
				case 1:
					return;
				case 3:
				{
					if (num >= double_1.Length)
					{
						num2 = (short)1441988609;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					num2 = (short)1615990609;
					short num4 = num2;
					num2 = (short)602607441;
					switch ((num4 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						num2 = (short)1319567360;
						if (num2 == 0)
						{
						}
						double num5 = double_1[num] + double_2;
						double_1[num] = num5;
						num++;
						num2 = (short)1919156226;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					}
					break;
				}
				}
				break;
			}
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00003D10 File Offset: 0x00001F10
	public static void smethod_2(this double[] double_1, double double_2)
	{
		short num2;
		for (;;)
		{
			int num = 0;
			num2 = (short)1407451136;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)1126498304;
				switch (num3)
				{
				case 0:
				case 2:
					num2 = (short)1808531459;
					num3 = (int)((IntPtr)num2);
					continue;
				case 1:
					goto IL_C7;
				case 3:
				{
					if (num >= double_1.Length)
					{
						num2 = (short)1221328897;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					num2 = (short)1778256962;
					short num4 = num2;
					num2 = (short)2128415810;
					switch ((num4 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						num2 = (short)1110769664;
						if (num2 == 0)
						{
						}
						double num5 = double_1[num] * double_2;
						double_1[num] = num5;
						num++;
						num2 = (short)924516354;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					}
					break;
				}
				}
				break;
			}
		}
		IL_C7:
		num2 = (short)892141569;
		if (num2 == 0)
		{
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00003DF8 File Offset: 0x00001FF8
	public static void smethod_3(this double[] double_1, double double_2)
	{
		short num = (short)1618739202;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			num = (short)77110484;
			short num3 = num;
			num = (short)2138807508;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_3D;
			default:
				num = (short)813760512;
				goto IL_3D;
			}
			IL_16:
			num = (short)369688577;
			if (num == 0)
			{
			}
			num = (short)1163591685;
			num2 = (int)((IntPtr)num);
			continue;
			IL_3D:
			num = (short)907542528;
			if (num == 0)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_122;
			case 1:
			{
				int num4;
				if (num4 >= double_1.Length)
				{
					num = (short)636289027;
					num2 = (int)((IntPtr)num);
					continue;
				}
				double num5 = double_1[num4] / double_2;
				double_1[num4] = num5;
				num4++;
				goto IL_16;
			}
			case 3:
				return;
			case 4:
			case 5:
				num = (short)1296302081;
				num2 = (int)((IntPtr)num);
				continue;
			}
			if (double_2 == 0.0)
			{
				num = (short)2056388608;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				int num4 = 0;
				num = (short)85196804;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_122:
		throw new Exception("DoubleArrayExtMethods.Divide() cannot divide zero.");
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00003F34 File Offset: 0x00002134
	public static bool smethod_4(this double[] double_1, double[] double_2)
	{
		short num = (short)1280245770;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (double_2 == null)
				{
					num = (short)2053177348;
					num2 = (int)((IntPtr)num);
					continue;
				}
				int num3 = double_1.Length;
				num = (short)1693515784;
				num2 = (int)((IntPtr)num);
				continue;
			}
			case 1:
				return false;
			case 2:
				return true;
			case 3:
				if (double_1 != null)
				{
					num = (short)2064777229;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 4:
				return false;
			case 5:
			{
				int num5;
				double num4 = double_1[num5];
				double num6 = double_2[num5];
				if (Math.Abs(num4 - num6) > 5E-324)
				{
					num = (short)401408000;
					num = (short)1055916041;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num5++;
				num = (short)888143883;
				num2 = (int)((IntPtr)num);
				continue;
			}
			case 6:
			{
				int num3;
				int num5;
				if (num5 >= num3)
				{
					num = (short)2093940748;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1159856133;
				num2 = (int)((IntPtr)num);
				continue;
			}
			case 7:
			case 11:
			{
				num = (short)1187119105;
				if (num == 0)
				{
				}
				num = (short)878762675;
				short num7 = num;
				num = (short)915593907;
				switch ((num7 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1576140800;
					if (num == 0)
					{
					}
					num = (short)235601926;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 8:
			{
				int num3;
				if (num3 == double_2.Length)
				{
					int num5 = 0;
					num = (short)410189831;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 9:
				return false;
			case 10:
				goto IL_AB;
			case 12:
				return true;
			case 13:
				num = (short)74317824;
				num2 = (int)((IntPtr)num);
				continue;
			default:
				goto IL_AB;
			}
			num = (short)1068433409;
			num2 = (int)((IntPtr)num);
			continue;
			IL_AB:
			if (double_1 == double_2)
			{
				num = (short)672006146;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)432734211;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00004148 File Offset: 0x00002348
	public static void smethod_5(this double[] double_1)
	{
		short num3;
		for (;;)
		{
			int num = double_1.Length;
			int num2 = 0;
			num3 = (short)168099843;
			int num4 = (int)((IntPtr)num3);
			for (;;)
			{
				double num5;
				switch (num4)
				{
				case 0:
				case 3:
					goto IL_75;
				case 1:
					num3 = (short)1087504385;
					if (num3 == 0)
					{
					}
					num5 = 1E-16;
					num3 = (short)2023030790;
					num4 = (int)((IntPtr)num3);
					continue;
				case 2:
					if (num2 >= num)
					{
						num3 = (short)1909129220;
						num4 = (int)((IntPtr)num3);
						continue;
					}
					num5 = Math.Abs(double_1[num2]);
					num3 = (short)94371845;
					num4 = (int)((IntPtr)num3);
					continue;
				case 4:
					goto IL_147;
				case 5:
					if (num5 < 1E-16)
					{
						num3 = (short)205062145;
						num4 = (int)((IntPtr)num3);
						continue;
					}
					goto IL_06;
				case 6:
					goto IL_06;
				}
				break;
				IL_06:
				double_1[num2] = 20.0 * Math.Log10(num5);
				num2++;
				num3 = (short)802197928;
				short num6 = num3;
				num3 = (short)1373802920;
				switch ((num6 == num3) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_75:
					num3 = (short)196345858;
					num4 = (int)((IntPtr)num3);
					break;
				default:
					num3 = (short)1669726208;
					if (num3 == 0)
					{
					}
					num3 = (short)807337984;
					num4 = (int)((IntPtr)num3);
					break;
				}
			}
		}
		IL_147:
		num3 = (short)1555431424;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x000042A8 File Offset: 0x000024A8
	public static void smethod_6(this double[] double_1)
	{
		short num3;
		for (;;)
		{
			int num = double_1.Length;
			int num2 = 0;
			num3 = (short)1633746948;
			int num4 = (int)((IntPtr)num3);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_167;
				case 1:
				case 7:
					num2++;
					num3 = (short)1273888771;
					num4 = (int)((IntPtr)num3);
					continue;
				case 2:
				{
					num3 = (short)214368257;
					if (num3 == 0)
					{
					}
					num3 = (short)1460059847;
					short num5 = num3;
					num3 = (short)765181639;
					switch ((num5 == num3) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_20;
					default:
					{
						num3 = (short)41287680;
						if (num3 == 0)
						{
						}
						if (num2 >= num)
						{
							num3 = (short)2065039360;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						double num6 = double_1[num2];
						num3 = (short)752222213;
						num4 = (int)((IntPtr)num3);
						continue;
					}
					}
					break;
				}
				case 3:
				case 4:
					num3 = (short)2042036226;
					num4 = (int)((IntPtr)num3);
					continue;
				case 5:
				{
					double num6;
					if (num6 <= -300.0)
					{
						num3 = (short)570687494;
						num4 = (int)((IntPtr)num3);
						continue;
					}
					double_1[num2] = Math.Pow(10.0, num6 / 20.0);
					num3 = (short)845414407;
					num4 = (int)((IntPtr)num3);
					continue;
				}
				case 6:
					goto IL_20;
				}
				break;
				IL_20:
				double_1[num2] = 0.0;
				num3 = (short)472252417;
				num4 = (int)((IntPtr)num3);
			}
		}
		IL_167:
		num3 = (short)230555648;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00004428 File Offset: 0x00002628
	public static void smethod_7(this double[] double_1)
	{
		short num = (short)1428094976;
		switch (num)
		{
		}
		for (;;)
		{
			double num2 = 3.141592653589793;
			double num3 = 6.283185307179586;
			double[] array = double_1.Clone() as double[];
			double num4 = 0.0;
			int num5 = 0;
			num = (short)1253638153;
			int num6 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num6)
				{
				case 0:
				case 9:
					num = (short)1048379402;
					num6 = (int)((IntPtr)num);
					continue;
				case 1:
				case 3:
					goto IL_D9;
				case 2:
				{
					num = (short)1417101722;
					short num7 = num;
					num = (short)921321882;
					switch ((num7 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_131;
					default:
						num = (short)30015488;
						if (num == 0)
						{
						}
						num4 += num3;
						num = (short)69402625;
						num6 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
				{
					double num8;
					if (num8 > num2)
					{
						num = (short)346357766;
						num6 = (int)((IntPtr)num);
						continue;
					}
					num = (short)941948936;
					num6 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					return;
				case 6:
					num4 -= num3;
					goto IL_131;
				case 7:
				{
					double num8 = array[num5] - array[num5 - 1];
					num = (short)411172876;
					num6 = (int)((IntPtr)num);
					continue;
				}
				case 8:
				{
					double num8;
					if (num8 < -num2)
					{
						num = (short)1663762434;
						num6 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D9;
				}
				case 10:
				{
					if (num5 >= double_1.Length)
					{
						num = (short)529530885;
						num6 = (int)((IntPtr)num);
						continue;
					}
					double num8 = 0.0;
					num = (short)2123104267;
					num6 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					if (num5 > 0)
					{
						num = (short)2133000193;
						if (num == 0)
						{
						}
						num = (short)1949040647;
						num6 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				case 12:
					goto IL_21;
				}
				break;
				IL_21:
				num = (short)305987588;
				num6 = (int)((IntPtr)num);
				continue;
				IL_D9:
				num = (short)953417728;
				double_1[num5] = array[num5] + num4;
				num5++;
				num = (short)267321344;
				num6 = (int)((IntPtr)num);
				continue;
				IL_131:
				num = (short)449904643;
				num6 = (int)((IntPtr)num);
			}
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00004680 File Offset: 0x00002880
	public static void smethod_8(this double[] double_1)
	{
		short num = (short)1281163264;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_1.Length;
			int num3 = 0;
			num = (short)1352400900;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)1565627469;
					short num5 = num;
					num = (short)1721013325;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)200343552;
						if (num != 0)
						{
							goto IL_32;
						}
						goto IL_32;
					}
					break;
				}
				case 2:
				{
					if (num3 >= num2)
					{
						num = (short)1789263872;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double num6 = Math.Floor(double_1[num3] / 6.283185307179586);
					double num7 = double_1[num3] - num6 * 6.283185307179586;
					num = (short)114098181;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				case 4:
					num = (short)694222850;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					double num7;
					if (num7 > 3.141592653589793)
					{
						num = (short)1382023174;
						num4 = (int)((IntPtr)num);
						continue;
					}
					double_1[num3] = num7;
					num = (short)1077477383;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					double num7;
					double_1[num3] = num7 - 6.283185307179586;
					num = (short)955056129;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					num = (short)21495809;
					if (num == 0)
					{
						goto IL_32;
					}
					goto IL_32;
				}
				break;
				IL_32:
				num = (short)1056702464;
				num3++;
				num = (short)1323696131;
				num4 = (int)((IntPtr)num);
			}
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000483C File Offset: 0x00002A3C
	public static void smethod_9(this double[] double_1)
	{
		short num = (short)719395852;
		short num2 = num;
		num = (short)1763646476;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1458110465;
			if (num == 0)
			{
			}
			num = (short)1829175296;
			num = (short)1890975744;
			if (num == 0)
			{
			}
			double double_2 = 57.29577951308232;
			double_1.smethod_2(double_2);
			return;
		}
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000048B8 File Offset: 0x00002AB8
	public static void smethod_10(this double[] double_1)
	{
		short num = (short)629909651;
		short num2 = num;
		num = (short)11905171;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1309343745;
			if (num == 0)
			{
			}
			num = (short)168493056;
			num = (short)1189019648;
			if (num == 0)
			{
			}
			double double_2 = 0.017453292519943295;
			double_1.smethod_2(double_2);
			return;
		}
		}
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00004934 File Offset: 0x00002B34
	public static bool smethod_11(this double[] double_1)
	{
		short num2;
		for (;;)
		{
			int num = double_1.Length;
			num2 = (short)1253441542;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return true;
				case 1:
				{
					int num4;
					if (num4 >= num - 1)
					{
						num2 = (short)225181696;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					num2 = (short)1112342531;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				case 2:
				case 4:
					num2 = (short)283836417;
					num3 = (int)((IntPtr)num2);
					continue;
				case 3:
				{
					int num4;
					double num5;
					if (Math.Abs(double_1[num4] - double_1[num4 - 1] - num5) > 0.0001)
					{
						num2 = (short)524222473;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					num4++;
					num2 = (short)1706229764;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				case 5:
				{
					num2 = (short)624626219;
					short num6 = num2;
					num2 = (short)370543147;
					switch ((num6 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4D;
					}
					goto Block_2;
				}
				case 6:
					num2 = (short)411500544;
					if (num < 2)
					{
						goto IL_4D;
					}
					num2 = (short)535822343;
					num3 = (int)((IntPtr)num2);
					continue;
				case 7:
				{
					if (num == 2)
					{
						num2 = (short)1805254664;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					double num5 = double_1[1] - double_1[0];
					int num4 = 2;
					num2 = (short)1972174850;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				case 8:
					return true;
				case 9:
					return false;
				}
				break;
				IL_4D:
				num2 = (short)1995767813;
				num3 = (int)((IntPtr)num2);
			}
		}
		Block_2:
		num2 = (short)1100087297;
		if (num2 == 0)
		{
		}
		num2 = (short)1475674112;
		if (num2 == 0)
		{
		}
		return false;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00004AE0 File Offset: 0x00002CE0
	public static bool smethod_12(this double[] double_1)
	{
		short num = (short)1744306176;
		switch (num)
		{
		}
		List<double> list;
		for (;;)
		{
			int num2 = double_1.Length;
			num = (short)1531510788;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return true;
				case 1:
				{
					num = (short)391408973;
					short num4 = num;
					num = (short)1359441229;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_192;
					default:
						num = (short)143261696;
						if (num != 0)
						{
							goto IL_21;
						}
						goto IL_21;
					}
					break;
				}
				case 2:
				{
					if (num2 == 2)
					{
						num = (short)165216256;
						num3 = (int)((IntPtr)num);
						continue;
					}
					list = new List<double>();
					int num5 = 1;
					num = (short)524419073;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					return false;
				case 4:
					if (num2 < 2)
					{
						num = (short)150667264;
						num = (short)468647939;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)964231170;
					num3 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					int num5;
					if (num5 >= num2 - 1)
					{
						num = (short)1059848198;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num6 = double_1[num5] - double_1[num5 - 1];
					num6 = Math.Log10(num6);
					list.Add(num6);
					num5++;
					num = (short)693370887;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_192;
				case 7:
					goto IL_21;
				}
				break;
				IL_21:
				num = (short)1671495681;
				if (num == 0)
				{
				}
				num = (short)587988997;
				num3 = (int)((IntPtr)num);
			}
		}
		return true;
		IL_192:
		return list.ToArray().smethod_11();
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00004C8C File Offset: 0x00002E8C
	public static bool smethod_13(this double[] double_1)
	{
		short num;
		for (;;)
		{
			num = (short)1755906048;
			int num2 = double_1.Length;
			num = (short)2072969216;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 < 2)
					{
						num = (short)544079875;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1802305537;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
					if (num2 == 2)
					{
						goto IL_39;
					}
					return false;
				case 2:
				{
					num = (short)191658229;
					short num4 = num;
					num = (short)1281652981;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_39;
					}
					goto Block_1;
				}
				case 3:
					return false;
				}
				break;
				IL_39:
				num = (short)1200881666;
				num3 = (int)((IntPtr)num);
			}
		}
		Block_1:
		num = (short)965279745;
		if (num == 0)
		{
		}
		num = (short)1142292480;
		if (num == 0)
		{
		}
		return true;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00004D70 File Offset: 0x00002F70
	public static bool smethod_14(this double[] double_1)
	{
		short num = (short)982712321;
		if (num == 0)
		{
		}
		num = (short)1953837443;
		short num2 = num;
		num = (short)142225795;
		switch (num2 == num)
		{
		default:
			num = (short)1127415808;
			if (num == 0)
			{
			}
			num = (short)2026504192;
			return false;
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00004DDC File Offset: 0x00002FDC
	public static void smethod_15(this double[] double_1, int int_0)
	{
		short num = (short)1853947904;
		switch (num)
		{
		default:
		{
			num = (short)1056374791;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				int num5;
				double num6;
				int num7;
				switch (num2)
				{
				case 0:
				{
					int num4;
					if (num3 >= num4 - 1)
					{
						num = (short)2103443468;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num5 = 2 * num3;
					num = (short)1920466961;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					double_1[num3] = num6 / (double)num7;
					num3++;
					num = (short)50003982;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (num5 < 1)
					{
						num = (short)826671117;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_168;
				case 3:
					return;
				case 4:
				case 14:
					num = (short)1968898048;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				case 11:
					num = (short)882114566;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_194;
				case 7:
					goto IL_1F1;
				case 8:
				{
					num = (short)934657630;
					short num8 = num;
					num = (short)2120597086;
					switch ((num8 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_194;
					default:
						num = (short)1697251328;
						if (num == 0)
						{
							goto IL_168;
						}
						goto IL_168;
					}
					break;
				}
				case 9:
				{
					int num4;
					if (num3 + num5 / 2 >= num4)
					{
						num = (short)249888778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_65;
				}
				case 10:
				{
					int num4;
					num5 = 2 * (num4 - 1 - num3);
					num = (short)1206779920;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
					return;
				case 13:
					num5 = 1;
					num = (short)297598976;
					num = (short)1431961608;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					num5 = int_0;
					num = (short)79560722;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_65;
				case 17:
					if (num5 > int_0)
					{
						num = (short)2089943055;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 18:
					break;
				default:
					goto IL_1F1;
				}
				num = (short)478412809;
				num2 = (int)((IntPtr)num);
				continue;
				IL_65:
				num = (short)1566048258;
				num2 = (int)((IntPtr)num);
				continue;
				IL_168:
				num6 = 0.0;
				num7 = 0;
				int num9 = num3 - num5 / 2;
				num = (short)897449995;
				num2 = (int)((IntPtr)num);
				continue;
				IL_194:
				if (num9 > num3 + num5 / 2)
				{
					num = (short)93847553;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1359151105;
				if (num == 0)
				{
				}
				num7++;
				double[] array;
				num6 += array[num9];
				num9++;
				num = (short)1886912517;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1F1:
				if (int_0 <= 1)
				{
					num = (short)1074135043;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					array = double_1.smethod_1<double>();
					int num4 = array.Length;
					num3 = 1;
					num = (short)640090116;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
		}
		}
	}

	// Token: 0x04000008 RID: 8
	private const double double_0 = 3.141592653589793;

	// Token: 0x04000009 RID: 9
	[NonSerialized]
	string string_0 = 32;
}
