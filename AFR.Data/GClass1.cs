using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x02000003 RID: 3
[ComVisible(false)]
public static class GClass1
{
	// Token: 0x06000003 RID: 3 RVA: 0x00002534 File Offset: 0x00000734
	public static void smethod_0(this Complex[] complex_0, double double_1)
	{
		short num = (short)294623889;
		short num2 = num;
		num = (short)1207802513;
		switch (num2 == num)
		{
		default:
			num = (short)781320193;
			if (num == 0)
			{
			}
			num = (short)999686144;
			if (num == 0)
			{
			}
			num = (short)984875008;
			complex_0.smethod_1(new Complex(double_1, 0.0));
			return;
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000025B4 File Offset: 0x000007B4
	public static void smethod_1(this Complex[] complex_0, Complex complex_1)
	{
		short num2;
		for (;;)
		{
			int num = 0;
			num2 = (short)672137219;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)1733803854;
				short num4 = num2;
				num2 = (short)2119417678;
				switch ((num4 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_4C;
				default:
					goto IL_4C;
				}
				IL_06:
				if (num >= complex_0.Length)
				{
					num2 = (short)923860994;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				Complex complex = complex_0[num] + complex_1;
				complex_0[num] = complex;
				num++;
				num2 = (short)160366593;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_4C:
				num2 = (short)1094254593;
				if (num2 == 0)
				{
				}
				num2 = (short)1690632192;
				if (num2 == 0)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_06;
				case 1:
				case 3:
					num2 = (short)2090991616;
					num3 = (int)((IntPtr)num2);
					continue;
				case 2:
					goto IL_DF;
				}
				break;
			}
		}
		IL_DF:
		num2 = (short)1375404032;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000026AC File Offset: 0x000008AC
	public static Complex[] smethod_2(this Complex[] complex_0, Complex[] complex_1)
	{
		for (;;)
		{
			int num = complex_0.Length;
			short num2 = (short)977132772;
			short num3 = num2;
			num2 = (short)1921440996;
			switch ((num3 == num2) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			num2 = (short)616497153;
			if (num2 == 0)
			{
			}
			num2 = (short)1462239232;
			if (num2 == 0)
			{
			}
			num2 = (short)319881221;
			int num4 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					num2 = (short)2066022400;
					goto IL_BE;
				case 1:
				{
					Complex[] array;
					return array;
				}
				case 2:
					goto IL_BE;
				case 3:
					goto IL_134;
				case 4:
				{
					int num5;
					if (num5 >= num)
					{
						num2 = (short)1594163201;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					Complex[] array;
					array[num5] = complex_0[num5] + complex_1[num5];
					num5++;
					num2 = (short)864616448;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				case 5:
				{
					if (num != complex_1.Length)
					{
						num2 = (short)825556995;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					Complex[] array = new Complex[num];
					int num5 = 0;
					num2 = (short)2141388802;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				}
				break;
				IL_BE:
				num2 = (short)951713796;
				num4 = (int)((IntPtr)num2);
			}
		}
		IL_134:
		throw new Exception("Cannot add two complex arrays because their lengths are different.");
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000027FC File Offset: 0x000009FC
	public static void smethod_3(this Complex[] complex_0, double double_1)
	{
		short num = (short)2029509348;
		short num2 = num;
		num = (short)1181080292;
		switch (num2 == num)
		{
		default:
			num = (short)945291265;
			if (num == 0)
			{
			}
			num = (short)1612054528;
			if (num == 0)
			{
			}
			num = (short)235536384;
			complex_0.smethod_4(new Complex(double_1, 0.0));
			return;
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000287C File Offset: 0x00000A7C
	public static void smethod_4(this Complex[] complex_0, Complex complex_1)
	{
		short num2;
		for (;;)
		{
			int num = 0;
			num2 = (short)2095513603;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)570161306;
				short num4 = num2;
				num2 = (short)30734490;
				switch ((num4 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_4C;
				default:
					goto IL_4C;
				}
				IL_06:
				if (num >= complex_0.Length)
				{
					num2 = (short)21430274;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				Complex complex = complex_0[num] - complex_1;
				complex_0[num] = complex;
				num++;
				num2 = (short)2023686145;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_4C:
				num2 = (short)963510272;
				if (num2 == 0)
				{
				}
				num2 = (short)2040463361;
				if (num2 == 0)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_06;
				case 1:
				case 3:
					num2 = (short)1250295808;
					num3 = (int)((IntPtr)num2);
					continue;
				case 2:
					goto IL_DF;
				}
				break;
			}
		}
		IL_DF:
		num2 = (short)892338176;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002974 File Offset: 0x00000B74
	public static Complex[] smethod_5(this Complex[] complex_0, Complex[] complex_1)
	{
		for (;;)
		{
			int num = complex_0.Length;
			short num2 = (short)1710159072;
			short num3 = num2;
			num2 = (short)816772320;
			switch ((num3 == num2) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			num2 = (short)898826240;
			if (num2 == 0)
			{
			}
			num2 = (short)2052784133;
			int num4 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num4)
				{
				case 0:
				case 2:
					num2 = (short)165085185;
					if (num2 == 0)
					{
					}
					num2 = (short)449642500;
					num4 = (int)((IntPtr)num2);
					continue;
				case 1:
				{
					Complex[] array;
					return array;
				}
				case 3:
					goto IL_130;
				case 4:
				{
					int num5;
					if (num5 >= num)
					{
						num2 = (short)341704705;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					Complex[] array;
					array[num5] = complex_0[num5] - complex_1[num5];
					num5++;
					num2 = (short)64094208;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				case 5:
				{
					if (num != complex_1.Length)
					{
						num2 = (short)270925827;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					num2 = (short)749535232;
					Complex[] array = new Complex[num];
					int num5 = 0;
					num2 = (short)644481026;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				}
				break;
			}
		}
		IL_130:
		throw new Exception("Cannot subtract two complex arrays because their lengths are different.");
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002AC0 File Offset: 0x00000CC0
	public static void smethod_6(this Complex[] complex_0, double double_1)
	{
		short num = (short)804275351;
		short num2 = num;
		num = (short)866337943;
		switch (num2 == num)
		{
		default:
			num = (short)1600913409;
			if (num == 0)
			{
			}
			num = (short)1170407424;
			if (num == 0)
			{
			}
			num = (short)1576206336;
			complex_0.smethod_7(new Complex(double_1, 0.0));
			return;
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002B40 File Offset: 0x00000D40
	public static void smethod_7(this Complex[] complex_0, Complex complex_1)
	{
		for (;;)
		{
			int num = 0;
			short num2 = (short)1412038659;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)1434493527;
				short num4 = num2;
				num2 = (short)1032036951;
				switch ((num4 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_58;
				default:
					goto IL_58;
				}
				IL_06:
				if (num >= complex_0.Length)
				{
					num2 = (short)635961346;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				num2 = (short)1001259008;
				Complex complex = complex_0[num] * complex_1;
				complex_0[num] = complex;
				num++;
				num2 = (short)1503985665;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_58:
				num2 = (short)490078208;
				if (num2 == 0)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_06;
				case 1:
					num2 = (short)1921515521;
					if (num2 == 0)
					{
						goto IL_92;
					}
					goto IL_92;
				case 2:
					return;
				case 3:
					goto IL_92;
				}
				break;
				IL_92:
				num2 = (short)912195584;
				num3 = (int)((IntPtr)num2);
			}
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002C38 File Offset: 0x00000E38
	public static void smethod_8(this Complex[] complex_0, Complex[] complex_1)
	{
		for (;;)
		{
			int num = complex_0.Length;
			short num2 = (short)885983825;
			short num3 = num2;
			num2 = (short)544672337;
			switch ((num3 == num2) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			num2 = (short)1254424576;
			if (num2 == 0)
			{
			}
			num2 = (short)285736965;
			int num4 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					num2 = (short)1682309120;
					goto IL_B6;
				case 1:
					return;
				case 2:
					goto IL_B6;
				case 3:
					goto IL_12C;
				case 4:
				{
					int num5;
					if (num5 >= num)
					{
						num2 = (short)974454785;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					Complex complex = complex_0[num5] * complex_1[num5];
					complex_0[num5] = complex;
					num5++;
					num2 = (short)1189740544;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				case 5:
				{
					if (num != complex_1.Length)
					{
						num2 = (short)1328939009;
						if (num2 == 0)
						{
						}
						num2 = (short)354287619;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					int num5 = 0;
					num2 = (short)2045837314;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				}
				break;
				IL_B6:
				num2 = (short)989134852;
				num4 = (int)((IntPtr)num2);
			}
		}
		IL_12C:
		throw new Exception("ClassExtensionComplexArray.Divide() failed: lengths of denominator and numerator are not equal.");
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002D7C File Offset: 0x00000F7C
	public static void smethod_9(this Complex[] complex_0)
	{
		for (;;)
		{
			int num = 0;
			short num2 = (short)310312963;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				num2 = (short)1809764032;
				short num4 = num2;
				num2 = (short)862441152;
				switch ((num4 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_76;
				default:
					goto IL_76;
				}
				IL_06:
				if (num >= complex_0.Length)
				{
					num2 = (short)1779040258;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				num2 = (short)757071872;
				Complex complex = 1.0 / complex_0[num];
				complex_0[num] = complex;
				num++;
				num2 = (short)401866753;
				if (num2 == 0)
				{
				}
				num2 = (short)193724417;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_76:
				num2 = (short)2015821824;
				if (num2 == 0)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_06;
				case 1:
				case 3:
					num2 = (short)2071920640;
					num3 = (int)((IntPtr)num2);
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002E84 File Offset: 0x00001084
	public static void smethod_10(this Complex[] complex_0, double double_1)
	{
		short num = (short)377444209;
		short num2 = num;
		num = (short)768956273;
		switch (num2 == num)
		{
		default:
			num = (short)1430323201;
			if (num == 0)
			{
			}
			num = (short)1847197696;
			if (num == 0)
			{
			}
			num = (short)813891584;
			complex_0.smethod_11(new Complex(double_1, 0.0));
			return;
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002F04 File Offset: 0x00001104
	public static void smethod_11(this Complex[] complex_0, Complex complex_1)
	{
		short num = (short)652410885;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
			case 2:
			{
				num = (short)1472772059;
				short num3 = num;
				num = (short)1375057883;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					num = (short)183959553;
					if (num == 0)
					{
					}
					num = (short)1711603712;
					if (num == 0)
					{
					}
					num = (short)230359044;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 1:
				return;
			case 3:
				goto IL_121;
			case 4:
			{
				int num4;
				if (num4 >= complex_0.Length)
				{
					num = (short)786235393;
					num2 = (int)((IntPtr)num);
					continue;
				}
				Complex complex = complex_0[num4] / complex_1;
				complex_0[num4] = complex;
				num4++;
				num = (short)1373372416;
				num2 = (int)((IntPtr)num);
				continue;
			}
			}
			if (complex_1 == Complex.Zero)
			{
				num = (short)710017027;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				int num4 = 0;
				num = (short)1470169090;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_121:
		num = (short)2138046464;
		throw new Exception("ClassExtensionComplexArray.Divide() failed: divided by zero.");
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00003048 File Offset: 0x00001248
	public static void smethod_12(this Complex[] complex_0, double[] double_1, double[] double_2)
	{
		short num = (short)1330380800;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = complex_0.Length;
			num = (short)356253706;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				double[] array;
				double[] array2;
				double[] array3;
				int num4;
				double num5;
				switch (num3)
				{
				case 0:
					return;
				case 1:
					if (double_2.Length != num2)
					{
						num = (short)1204486147;
						num3 = (int)((IntPtr)num);
						continue;
					}
					array = complex_0.smethod_15();
					array2 = complex_0.smethod_16();
					array2.smethod_7();
					array3 = double_2.smethod_1<double>();
					array3.smethod_7();
					num4 = 0;
					num = (short)513146886;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					num = (short)1789919233;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_223;
				case 4:
					num = (short)1001652225;
					if (num == 0)
					{
					}
					if (num4 >= num2)
					{
						num = (short)1140129792;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num5 = double_1[num4];
					goto IL_109;
				case 5:
					goto IL_85;
				case 6:
				case 9:
					num = (short)1612120068;
					num3 = (int)((IntPtr)num);
					continue;
				case 7:
					num5 = 1E-12;
					num = (short)1438515205;
					num3 = (int)((IntPtr)num);
					continue;
				case 8:
					if (num5 == 0.0)
					{
						num = (short)663814151;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_85;
				case 10:
					if (double_1.Length == num2)
					{
						num = (short)1680670720;
						num = (short)868941826;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_223;
				}
				break;
				IL_85:
				double magnitude = array[num4] / num5;
				double phase = array2[num4] - array3[num4];
				Complex complex = Complex.FromPolarCoordinates(magnitude, phase);
				complex_0[num4] = complex;
				num4++;
				num = (short)787903342;
				short num6 = num;
				num = (short)538211182;
				switch ((num6 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_109:
					num = (short)1704656904;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)584581120;
					if (num == 0)
					{
					}
					num = (short)1113325577;
					num3 = (int)((IntPtr)num);
					break;
				}
			}
		}
		IL_223:
		throw new Exception("ClassExtensionComplexArray.DivideMagRadians() failed: argurments are not equal lenght.");
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00003284 File Offset: 0x00001484
	public static void smethod_13(this Complex[] complex_0, Complex[] complex_1)
	{
		short num2;
		for (;;)
		{
			int num = complex_0.Length;
			num2 = (short)684654599;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					Complex complex;
					if (complex == Complex.Zero)
					{
						num2 = (short)1971912705;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					int num4;
					complex_0[num4] = complex;
					num4++;
					num2 = (short)1207173125;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				case 1:
					goto IL_158;
				case 2:
					goto IL_163;
				case 3:
				case 5:
					num2 = (short)198967300;
					num3 = (int)((IntPtr)num2);
					continue;
				case 4:
				{
					int num4;
					if (num4 >= num)
					{
						num2 = (short)240517126;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					Complex complex = complex_0[num4] / complex_1[num4];
					num2 = (short)863633408;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				case 6:
					return;
				case 7:
				{
					num2 = (short)782671269;
					short num5 = num2;
					num2 = (short)1152032165;
					switch ((num5 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16C;
					default:
					{
						num2 = (short)715849729;
						if (num2 == 0)
						{
						}
						num2 = (short)2031222784;
						if (num2 == 0)
						{
						}
						if (num != complex_1.Length)
						{
							num2 = (short)870842370;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						int num4 = 0;
						num2 = (short)1049755651;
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
		IL_158:
		throw new Exception("ClassExtensionComplexArray.Divide() failed: divided by zero.");
		IL_163:
		num2 = (short)1339686912;
		IL_16C:
		throw new Exception("ClassExtensionComplexArray.Divide() failed: lengths of denominator and numerator are not equal.");
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00003408 File Offset: 0x00001608
	public static double[] smethod_14(this Complex[] complex_0)
	{
		short num = (short)1753939968;
		switch (num)
		{
		}
		double[] array;
		for (;;)
		{
			int num2 = complex_0.Length;
			array = new double[num2];
			int num3 = 0;
			for (;;)
			{
				IL_163:
				num = (short)1262682118;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					double num5;
					switch (num4)
					{
					case 0:
						num5 = 1E-16;
						num = (short)2096234499;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)269484032;
						if (num5 < 1E-16)
						{
							num = (short)524943360;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B9;
					case 2:
						return array;
					case 3:
						goto IL_B9;
					case 4:
						goto IL_63;
					case 5:
						if (num3 >= num2)
						{
							num = (short)2116222978;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num5 = complex_0[num3].Magnitude;
						num = (short)356712449;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						num = (short)332525836;
						short num6 = num;
						num = (short)699724044;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_163;
						default:
							num = (short)583335936;
							if (num == 0)
							{
								goto IL_63;
							}
							goto IL_63;
						}
						break;
					}
					}
					goto Block_4;
					IL_63:
					num = (short)1962278917;
					num4 = (int)((IntPtr)num);
					continue;
					IL_B9:
					double num7 = 20.0 * Math.Log10(num5);
					array[num3] = num7;
					num3++;
					num = (short)774373377;
					if (num == 0)
					{
					}
					num = (short)613679108;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_4:;
		}
		return array;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000359C File Offset: 0x0000179C
	public static double[] smethod_15(this Complex[] complex_0)
	{
		short num = (short)1673265152;
		switch (num)
		{
		}
		double[] array;
		for (;;)
		{
			int num2 = complex_0.Length;
			array = new double[num2];
			int num3 = 0;
			num = (short)290062336;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)2099773440;
				switch (num4)
				{
				case 0:
				case 2:
					num = (short)1708392449;
					if (num == 0)
					{
					}
					num = (short)1897660419;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					return array;
				case 3:
					if (num3 >= num2)
					{
						num = (short)693501953;
						num4 = (int)((IntPtr)num);
						continue;
					}
					for (;;)
					{
						double magnitude = complex_0[num3].Magnitude;
						array[num3] = magnitude;
						num3++;
						num = (short)1216469064;
						short num5 = num;
						num = (short)1553061960;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_82;
						}
					}
					IL_82:
					num = (short)1442643968;
					if (num == 0)
					{
					}
					num = (short)1254227970;
					num4 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000036B8 File Offset: 0x000018B8
	public static double[] smethod_16(this Complex[] complex_0)
	{
		short num = (short)1620901888;
		switch (num)
		{
		}
		double[] array;
		for (;;)
		{
			int num2 = complex_0.Length;
			array = new double[num2];
			int num3 = 0;
			num = (short)1248591872;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)679346176;
				switch (num4)
				{
				case 0:
				case 2:
					num = (short)1484783619;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_F7;
				case 3:
					if (num3 >= num2)
					{
						num = (short)932446209;
						num4 = (int)((IntPtr)num);
						continue;
					}
					for (;;)
					{
						double phase = complex_0[num3].Phase;
						array[num3] = phase;
						num3++;
						num = (short)282780426;
						short num5 = num;
						num = (short)687006474;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_7F;
						}
					}
					IL_7F:
					num = (short)798294016;
					if (num == 0)
					{
					}
					num = (short)654442498;
					num4 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
		}
		IL_F7:
		num = (short)1444610049;
		if (num == 0)
		{
		}
		return array;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000037D0 File Offset: 0x000019D0
	public static double[] smethod_17(this Complex[] complex_0)
	{
		short num = (short)1789939799;
		short num2 = num;
		num = (short)1212764247;
		switch (num2 == num)
		{
		default:
		{
			num = (short)269549569;
			if (num == 0)
			{
			}
			num = (short)1630601216;
			num = (short)298188800;
			if (num == 0)
			{
			}
			double[] array = complex_0.smethod_16();
			double double_ = 57.29577951308232;
			array.smethod_2(double_);
			return array;
		}
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00003850 File Offset: 0x00001A50
	public static double[] smethod_18(this Complex[] complex_0)
	{
		short num = (short)700371582;
		short num2 = num;
		num = (short)1133630078;
		switch (num2 == num)
		{
		default:
			num = (short)1294925825;
			if (num == 0)
			{
			}
			num = (short)1771307008;
			num = (short)2137260032;
			if (num == 0)
			{
			}
			return complex_0.Select(new Func<Complex, double>(GClass1.<>c.<>9.method_0)).ToArray<double>();
		}
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000038E4 File Offset: 0x00001AE4
	public static double[] smethod_19(this Complex[] complex_0)
	{
		short num = (short)1123550572;
		short num2 = num;
		num = (short)1277494636;
		switch (num2 == num)
		{
		default:
			num = (short)1876361217;
			if (num == 0)
			{
			}
			num = (short)624689152;
			num = (short)465502208;
			if (num == 0)
			{
			}
			return complex_0.Select(new Func<Complex, double>(GClass1.<>c.<>9.method_1)).ToArray<double>();
		}
	}

	// Token: 0x04000002 RID: 2
	private const double double_0 = 3.141592653589793;

	// Token: 0x04000003 RID: 3
	[NonSerialized]
	string string_0 = 32;
}
