using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000AE RID: 174
	[ComVisible(false)]
	public sealed class UtilityGroup
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x000C364C File Offset: 0x000C184C
		public static double[] real(ComplexDataArray riData)
		{
			short num;
			double[] array;
			for (;;)
			{
				num = (short)789315584;
				int length = riData.Length;
				array = new double[length];
				int num2 = 0;
				num = (short)324075520;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1612316675;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1902475157;
						short num4 = num;
						num = (short)1967552405;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1B;
						}
						goto Block_1;
					}
					case 3:
						num = (short)669057025;
						if (num == 0)
						{
						}
						if (num2 >= length)
						{
							goto IL_1B;
						}
						array[num2] = riData[num2].Re;
						num2++;
						num = (short)29491201;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1B:
					num = (short)276889602;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)454623232;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000C3748 File Offset: 0x000C1948
		public static double[] imag(ComplexDataArray riData)
		{
			short num = (short)1976369153;
			if (num != 0)
			{
			}
			double[] array;
			for (;;)
			{
				int length = riData.Length;
				array = new double[length];
				int num2 = 0;
				num = (short)987103232;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)641007616;
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1609367555;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)478966714;
						short num4 = num;
						num = (short)735343546;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1D;
						}
						goto Block_2;
					}
					case 3:
						if (num2 >= length)
						{
							goto IL_1D;
						}
						array[num2] = riData[num2].Im;
						num2++;
						num = (short)1458307073;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1D:
					num = (short)1130627074;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)1388314624;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000C3844 File Offset: 0x000C1A44
		public static double[] smethod_0(ComplexDataArray riData)
		{
			short num;
			double[] array;
			for (;;)
			{
				num = (short)290390016;
				num = (short)1753415681;
				if (num != 0)
				{
				}
				int length = riData.Length;
				array = new double[length];
				int num2 = 0;
				num = (short)771751936;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)946405379;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1291435601;
						short num4 = num;
						num = (short)374718033;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_30;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= length)
						{
							goto IL_30;
						}
						array[num2] = riData[num2].Mag();
						num2++;
						num = (short)1141374977;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_30:
					num = (short)1362886658;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)1498152960;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000C3948 File Offset: 0x000C1B48
		public static double[] smethod_1(ComplexDataArray riData)
		{
			short num;
			double[] array;
			for (;;)
			{
				num = (short)388104192;
				int length = riData.Length;
				array = new double[length];
				int num2 = 0;
				num = (short)1300627456;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)934215683;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1399040055;
						short num4 = num;
						num = (short)666150967;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0A;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= length)
						{
							goto IL_0A;
						}
						array[num2] = riData[num2].Phase();
						num2++;
						num = (short)1094582273;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_0A:
					num = (short)173539330;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)452460545;
			if (num == 0)
			{
			}
			num = (short)1001324544;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000C3A44 File Offset: 0x000C1C44
		public static int FindExactIndex(double[] double_0, double double_1)
		{
			short num;
			int num3;
			for (;;)
			{
				num = (short)129826816;
				int num2 = double_0.Length;
				num3 = 0;
				num = (short)1609826305;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 1:
						num = (short)1906049028;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1750265046;
						short num5 = num;
						num = (short)1755704534;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_3;
					}
					case 3:
						goto IL_FA;
					case 4:
						if (num3 >= num2)
						{
							num = (short)427360259;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1664811013;
						num4 = (int)((IntPtr)num);
						continue;
					case 5:
						if (double_0[num3] == double_1)
						{
							num = (short)563478530;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num3++;
						num = (short)849608704;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			Block_3:
			num = (short)385875968;
			if (num == 0)
			{
			}
			return num3;
			IL_FA:
			num = (short)154533889;
			if (num == 0)
			{
			}
			return -1;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x000C3B60 File Offset: 0x000C1D60
		public static int FindLastIndexLessThan(double[] double_0, double double_1)
		{
			short num = (short)994770946;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (double_0[num3] >= double_1)
					{
						num = (short)119668746;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)1413873673;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				case 4:
				{
					int result;
					return result;
				}
				case 2:
					goto IL_101;
				case 3:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num = (short)1520173057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
				case 9:
					num = (short)764739587;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return -1;
				case 7:
				{
					num = (short)2091128546;
					short num5 = num;
					num = (short)516757218;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)641728513;
						if (num == 0)
						{
						}
						num = (short)315097088;
						if (num == 0)
						{
						}
						num = (short)379060224;
						int num3 = 1;
						num = (short)1972633605;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 8:
				{
					int num4;
					if (num4 > 1)
					{
						num = (short)217055239;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int result;
					return result;
				}
				case 10:
				{
					int num3;
					int result = num3 - 1;
					num = (short)516030468;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_101;
				}
				num = (short)163971072;
				num2 = (int)((IntPtr)num);
				continue;
				IL_101:
				if (double_0[0] >= double_1)
				{
					num = (short)2033516550;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					int result = 0;
					int num4 = double_0.Length;
					num = (short)53280776;
					num2 = (int)((IntPtr)num);
				}
			}
			return -1;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x000C3D08 File Offset: 0x000C1F08
		public static int FindFirstIndexGreaterThan(double[] double_0, double double_1)
		{
			short num;
			int num3;
			for (;;)
			{
				num = (short)792985600;
				int num2 = double_0.Length;
				num3 = 0;
				num = (short)173998081;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 1:
						num = (short)1003290628;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1183683758;
						short num5 = num;
						num = (short)1516278958;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_3;
					}
					case 3:
						return -1;
					case 4:
						if (num3 >= num2)
						{
							num = (short)576716803;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)800980997;
						num4 = (int)((IntPtr)num);
						continue;
					case 5:
						if (double_0[num3] > double_1)
						{
							num = (short)1553596418;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num3++;
						num = (short)972423168;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			Block_3:
			num = (short)1036517376;
			if (num == 0)
			{
			}
			num = (short)430178305;
			if (num == 0)
			{
			}
			return num3;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x000C3E24 File Offset: 0x000C2024
		public static double InterpolateBetweenTwoPts(double double_0, double double_1, double double_2, double double_3, double double_4)
		{
			short num = (short)884277248;
			num = (short)1933405427;
			short num2 = num;
			num = (short)338062579;
			switch (num2 == num)
			{
			default:
				num = (short)515702784;
				if (num == 0)
				{
				}
				num = (short)1887240193;
				if (num == 0)
				{
				}
				return (double_3 - double_1) * (double_4 - double_0) / (double_2 - double_0) + double_1;
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000C3E9C File Offset: 0x000C209C
		private static int smethod_2(double double_0)
		{
			short num = (short)1022558209;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)796524544;
				num = (short)969162601;
				short num3 = num;
				num = (short)169623401;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return 0;
				}
				num = (short)1091633153;
				if (num == 0)
				{
				}
				num = (short)1602879488;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					num = (short)668729348;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return -1;
				case 3:
					return 0;
				case 4:
					if (double_0 < 1E-15)
					{
						num = (short)371523587;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A9;
				case 5:
					if (double_0 < 0.0)
					{
						num = (short)463208450;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 1;
				}
				if (double_0 > -1E-15)
				{
					num = (short)741867520;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_A9:
				num = (short)660340741;
				num2 = (int)((IntPtr)num);
			}
			return -1;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x000C3FC8 File Offset: 0x000C21C8
		public static void Unwrap_ang(double[] wrapAng, out double[] unwrapAng)
		{
			short num = (short)470024192;
			switch (num)
			{
			default:
				num = (short)133038081;
				if (num != 0)
				{
				}
				for (;;)
				{
					int num2 = wrapAng.Length;
					unwrapAng = new double[num2];
					wrapAng.CopyTo(unwrapAng, 0);
					int num3 = 180;
					double num4 = unwrapAng[0];
					int num5 = 2;
					num = (short)1929183234;
					int num6 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)1584370422;
						short num7 = num;
						num = (short)1622643446;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						}
						num = (short)785252352;
						if (num == 0)
						{
						}
						switch (num6)
						{
						case 0:
							goto IL_F6;
						case 1:
						case 2:
							num = (short)2092498944;
							num = (short)1861353477;
							num6 = (int)((IntPtr)num);
							continue;
						case 3:
							return;
						case 4:
							if (Math.Abs(unwrapAng[num5] - num4) <= (double)num3)
							{
								num = (short)1170276358;
								num6 = (int)((IntPtr)num);
								continue;
							}
							unwrapAng[num5] -= (double)(2 * num3 * UtilityGroup.smethod_2(unwrapAng[num5] - num4));
							num = (short)949354496;
							num6 = (int)((IntPtr)num);
							continue;
						case 5:
							if (num5 >= num2)
							{
								num = (short)124846083;
								num6 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F6;
						case 6:
							num4 = unwrapAng[num5];
							num5++;
							num = (short)357498881;
							num6 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_F6:
						num = (short)744030212;
						num6 = (int)((IntPtr)num);
					}
				}
				return;
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000C4168 File Offset: 0x000C2368
		public static int maxIndex(double[] data)
		{
			short num = (short)639172608;
			switch (num)
			{
			}
			int result;
			for (;;)
			{
				num = (short)1033814888;
				short num2 = num;
				num = (short)783729512;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return result;
				}
				num = (short)337903616;
				if (num == 0)
				{
				}
				result = 0;
				double num3 = data[0];
				int num4 = data.Length;
				num = (short)1963851777;
				int num5 = (int)((IntPtr)num);
				for (;;)
				{
					int num6;
					switch (num5)
					{
					case 0:
					case 6:
						num = (short)1609236485;
						num5 = (int)((IntPtr)num);
						continue;
					case 1:
						if (num4 > 1)
						{
							num = (short)360054788;
							num5 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 2:
						return result;
					case 3:
						num3 = data[num6];
						result = num6;
						num = (short)1913782280;
						num5 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1348337664;
						num6 = 1;
						num = (short)894763014;
						num5 = (int)((IntPtr)num);
						continue;
					case 5:
						if (num6 >= num4)
						{
							num = (short)1904410625;
							if (num == 0)
							{
							}
							num = (short)510263298;
							num5 = (int)((IntPtr)num);
							continue;
						}
						num = (short)441253895;
						num5 = (int)((IntPtr)num);
						continue;
					case 7:
						if (data[num6] > num3)
						{
							num = (short)564396035;
							num5 = (int)((IntPtr)num);
							continue;
						}
						goto IL_53;
					case 8:
						goto IL_53;
					}
					break;
					IL_53:
					num6++;
					num = (short)1808531456;
					num5 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000C4308 File Offset: 0x000C2508
		public static void SplitTag(string string_0, ref int port1, ref int port2, ref bool bFreqDomain, ref string szDiffString)
		{
			short num = (short)562626585;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_53D;
				case 1:
					szDiffString = "SS";
					num = (short)1400766493;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				case 3:
				case 7:
				case 10:
				case 12:
				case 13:
				case 20:
				case 21:
				case 29:
				case 30:
				{
					int count = string_0.IndexOfAny(new char[]
					{
						'1',
						'2',
						'3',
						'4',
						'5',
						'6',
						'7',
						'8',
						'9'
					});
					string_0 = string_0.Remove(0, count);
					num = (short)1111752721;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 27:
					string_0 = string_0.Replace("[CVD]_", "");
					string_0 = string_0.Replace("_(TD)_STEP", "");
					string_0 = string_0.Replace("_(TD)", "");
					string_0 = string_0.Remove(0, 1);
					num = (short)1004077064;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (string_0.Contains("SD"))
					{
						num = (short)2076835846;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1749155873;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					szDiffString = "SD";
					num = (short)496042004;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (string_0.Contains("DD"))
					{
						num = (short)1354563610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)499646473;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (string_0.Contains("DC"))
					{
						num = (short)1909063704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2078408732;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					bFreqDomain = true;
					num = (short)1018036251;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					szDiffString = "CC";
					num = (short)802816010;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					if (string_0.Contains("CC"))
					{
						num = (short)1799356430;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2046492691;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					szDiffString = "CS";
					num = (short)1468399646;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (string_0.Contains("_"))
					{
						num = (short)808386560;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_510;
				case 18:
					szDiffString = "SC";
					num = (short)1043857420;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					if (string_0.Contains("SS"))
					{
						num = (short)1546715137;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)266207237;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					if (string_0.Contains("SC"))
					{
						num = (short)729612306;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)34930719;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					szDiffString = "DS";
					num = (short)2087649293;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
					szDiffString = "DC";
					num = (short)1694892035;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
					szDiffString = "DD";
					num = (short)767164418;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					if (string_0.Contains("CD"))
					{
						num = (short)1983774752;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2038300673;
					if (num == 0)
					{
					}
					num = (short)1736572943;
					num2 = (int)((IntPtr)num);
					continue;
				case 31:
					if (string_0.Contains("CS"))
					{
						num = (short)575275024;
						num2 = (int)((IntPtr)num);
						continue;
					}
					szDiffString = "";
					num = (short)557187079;
					num2 = (int)((IntPtr)num);
					continue;
				case 32:
					szDiffString = "CD";
					num = (short)1629552661;
					num2 = (int)((IntPtr)num);
					continue;
				case 33:
				{
					if (string_0.Contains("DS"))
					{
						num = (short)1263665175;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1692467200;
					num = (short)586537740;
					short num3 = num;
					num = (short)1469307660;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_53D;
					default:
						num = (short)339673088;
						if (num == 0)
						{
						}
						num = (short)956760086;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				if (string_0[0] == 'S')
				{
					num = (short)719388683;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					bFreqDomain = false;
					num = (short)749731844;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_510:
			port1 = int.Parse(string_0[0].ToString());
			port2 = int.Parse(string_0[1].ToString());
			return;
			IL_53D:
			string[] array = string_0.Split(new char[]
			{
				'_'
			});
			port1 = int.Parse(array[0]);
			port2 = int.Parse(array[1]);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000C4878 File Offset: 0x000C2A78
		public static bool IsReflection(string param)
		{
			short num = (short)1471545345;
			if (num == 0)
			{
			}
			num = (short)579862528;
			num = (short)959709184;
			switch (num)
			{
			default:
			{
				num = (short)1263796224;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return false;
					case 2:
					{
						int num3;
						int num4;
						if (num3 == num4)
						{
							num = (short)714801155;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 3:
						goto IL_C5;
					}
					if (string.IsNullOrWhiteSpace(param))
					{
						num = (short)1648623617;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						int num3 = 0;
						int num4 = 0;
						bool flag = true;
						string empty = string.Empty;
						UtilityGroup.SplitTag(param, ref num3, ref num4, ref flag, ref empty);
						num = (short)877199362;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
				IL_C5:
				num = (short)2081047616;
				short num5 = num;
				num = (short)925713472;
				switch ((num5 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)312082432;
					if (num == 0)
					{
					}
					return true;
				}
				break;
			}
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x000C4990 File Offset: 0x000C2B90
		public static bool IsBalancedParameter(string string_0)
		{
			short num = (short)959774729;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1485111307;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (!string_0.Contains("DC"))
					{
						num = (short)1822752784;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				case 2:
					num = (short)1109983232;
					num = (short)1010368515;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (!string_0.Contains("CC"))
					{
						num = (short)1376256010;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				case 4:
					num = (short)402653185;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)1781334031;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					num = (short)2044067854;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)1189347336;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (!string_0.Contains("DS"))
					{
						num = (short)2098855936;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				case 9:
					goto IL_144;
				case 10:
					num = (short)2075197457;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (!string_0.Contains("CS"))
					{
						return false;
					}
					break;
				case 12:
					goto IL_2AA;
				case 13:
					if (!string_0.Contains("CD"))
					{
						num = (short)1635581954;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				case 14:
					if (!string_0.Contains("SD"))
					{
						num = (short)1249247237;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				case 15:
				{
					if (string_0.Contains("SC"))
					{
						goto IL_2AA;
					}
					num = (short)782848378;
					short num3 = num;
					num = (short)473321850;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1931739136;
						if (num == 0)
						{
						}
						num = (short)1547501575;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 16:
					num = (short)871890957;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (!string_0.Contains("SS"))
					{
						num = (short)1231421446;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AA;
				default:
					goto IL_144;
				}
				num = (short)257163276;
				num2 = (int)((IntPtr)num);
				continue;
				IL_144:
				if (string_0.Contains("DD"))
				{
					goto IL_2AA;
				}
				num = (short)22937604;
				num2 = (int)((IntPtr)num);
			}
			return false;
			IL_2AA:
			num = (short)1745551361;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x000C4C5C File Offset: 0x000C2E5C
		public static string StrReverse(string oldstr)
		{
			string text;
			for (;;)
			{
				text = "";
				int num = oldstr.Length - 1;
				short num2 = (short)1694862752;
				short num3 = num2;
				num2 = (short)1378258336;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_78:
					if (num < 0)
					{
						num2 = (short)2014445570;
						num4 = (int)((IntPtr)num2);
					}
					else
					{
						text += oldstr[num].ToString();
						num--;
						num2 = (short)405929987;
						num4 = (int)((IntPtr)num2);
					}
					break;
				case 1:
					goto IL_7E;
				default:
					goto IL_7E;
				}
				for (;;)
				{
					IL_4D:
					switch (num4)
					{
					case 0:
					case 3:
						num2 = (short)1169162240;
						num2 = (short)1406992385;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
						goto IL_78;
					case 2:
						return text;
					}
					break;
				}
				continue;
				IL_7E:
				num2 = (short)555352064;
				if (num2 == 0)
				{
				}
				num2 = (short)1584463873;
				if (num2 == 0)
				{
				}
				num2 = (short)1953497088;
				num4 = (int)((IntPtr)num2);
				goto IL_4D;
			}
			return text;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000C4D60 File Offset: 0x000C2F60
		public static void FormatTimeDataToImpedance(double nominalImpedance, ComplexDataArray stepRealTimeData, out ComplexDataArray impedanceData)
		{
			short num = (short)1309016064;
			switch (num)
			{
			}
			for (;;)
			{
				double[] array = UtilityGroup.real(stepRealTimeData);
				double[] array2 = UtilityGroup.imag(stepRealTimeData);
				impedanceData = new ComplexDataArray(array.Length);
				int num2 = 0;
				num = (short)1880358912;
				num = (short)180224001;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (array2[num2] > 1.0)
						{
							num = (short)1667825667;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_55;
					case 1:
					case 6:
						goto IL_E1;
					case 2:
						goto IL_11D;
					case 3:
						array2[num2] = 0.999;
						num = (short)20905991;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						array2[num2] = 5000.0;
						num = (short)2080964610;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						if (array2[num2] > 5000.0)
						{
							num = (short)753139716;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11D;
					case 7:
						goto IL_55;
					case 8:
						if (num2 >= array2.Length)
						{
							num = (short)2024079369;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1411383296;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						return;
					}
					break;
					IL_55:
					num = (short)485006349;
					short num4 = num;
					num = (short)1466735629;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_E1:
						num = (short)741933064;
						num3 = (int)((IntPtr)num);
						continue;
					default:
					{
						num = (short)2094661632;
						if (num == 0)
						{
						}
						double num5 = (1.0 + array2[num2]) / (1.0 - array2[num2]);
						array2[num2] = num5 * nominalImpedance;
						num = (short)1745551361;
						if (num == 0)
						{
						}
						num = (short)1262682117;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					IL_11D:
					impedanceData[num2] = new ComplexData(array[num2], array2[num2]);
					num2++;
					num = (short)1639514118;
					num3 = (int)((IntPtr)num);
				}
			}
		}
	}
}
