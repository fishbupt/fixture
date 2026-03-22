using System;
using System.Runtime.InteropServices;
using PLTS;

namespace AFR
{
	// Token: 0x0200009F RID: 159
	[ComVisible(false)]
	public sealed class TDMath
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x000B81F0 File Offset: 0x000B63F0
		public static TDMath.div_t smethod_0(int numer, int denom)
		{
			short num = (short)1052957715;
			short num2 = num;
			num = (short)1639111699;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1360855040;
				num = (short)1904345089;
				if (num == 0)
				{
				}
				num = (short)1661272064;
				if (num == 0)
				{
				}
				TDMath.div_t result;
				result.quot = numer / denom;
				result.int_0 = numer % denom;
				return result;
			}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x000B8270 File Offset: 0x000B6470
		public static double[] GetWindowFunc(TimeDomainWindowMode windowMode, TimeDomainWindowType windowType, double[] freqs, double coeff)
		{
			short num = (short)208863232;
			switch (num)
			{
			default:
			{
				num = (short)582615084;
				int num2 = (int)((IntPtr)num);
				double[] array;
				for (;;)
				{
					int num4;
					double num7;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= num4)
						{
							num = (short)1937768481;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array2;
						array[num3] = array2[num4 + num3];
						num3++;
						num = (short)1242497087;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						int num5;
						if (Math.Abs(TDMath.double_2[num5] - freqs[num5]) > 5E-324)
						{
							num = (short)225902616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)1762066488;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 62:
						num = (short)886177798;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (windowType == TimeDomainWindowType.Exponential)
						{
							num = (short)1448673300;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)598933547;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)112984114;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						bool flag;
						if (!flag)
						{
							num = (short)1433337893;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28B;
					}
					case 6:
					{
						int num6;
						if (num6 >= num4)
						{
							num = (short)972947507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array3;
						array3[num6] = freqs[num6] / num7;
						num6++;
						num = (short)326500354;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 63:
						num = (short)2030239744;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (windowType == TimeDomainWindowType.Kaiser)
						{
							num = (short)1898184763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_996;
					case 9:
					case 15:
					case 29:
					case 45:
						goto IL_996;
					case 10:
						if (TDMath.nullable_0 != null)
						{
							num = (short)1496383541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 11:
					{
						double[] array3 = new double[num4];
						int num6 = 0;
						num = (short)1775239230;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						int num8;
						if (num8 >= num4)
						{
							num = (short)1340342306;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array4;
						array4[num8] = freqs[num8] / num7;
						num8++;
						num = (short)513343505;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						num = (short)2084434856;
						short num9 = num;
						num = (short)299561896;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4BA;
						default:
							num = (short)1460404224;
							if (num == 0)
							{
							}
							array = Kaiser.CreateWindow(num4, coeff);
							num = (short)2028208143;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
					{
						TimeDomainWindowType? timeDomainWindowType;
						if (timeDomainWindowType.GetValueOrDefault() == windowType & timeDomainWindowType != null)
						{
							num = (short)1196818436;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 16:
						if (TDMath.nullable_1 != null)
						{
							num = (short)936771615;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 17:
					case 58:
						num = (short)912457740;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (TDMath.double_2.Length == freqs.Length)
						{
							num = (short)877002777;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 19:
					case 40:
						num = (short)1645936676;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						num = (short)2100101120;
						double[] array4 = new double[num4];
						int num8 = 0;
						num = (short)169082938;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					case 38:
						num = (short)1392836631;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					case 61:
						num = (short)378535962;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)245235772;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 24:
					{
						bool flag2 = false;
						num = (short)1386872853;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						bool flag2 = true;
						int num10 = freqs.Length;
						int num5 = 0;
						num = (short)992739383;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						int num11;
						if (num11 >= num4)
						{
							num = (short)2076377140;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array4;
						double num12;
						double num13;
						array[num11] = Math.Exp(num12 * (array4[num11] - num13) * (array4[num11] - num13));
						num11++;
						num = (short)1905786902;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						if (num7 <= 5E-324)
						{
							goto IL_4BA;
						}
						num = (short)206766122;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						break;
					case 30:
						if (windowType == TimeDomainWindowType.Exponential)
						{
							num = (short)806158347;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)258801672;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						TimeDomainWindowType? timeDomainWindowType = TDMath.nullable_1;
						num = (short)1030553614;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						num = (short)1747124269;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						num = (short)33488905;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
					{
						double[] array4;
						double num13 = (array4[0] + array4[num4 - 1]) / 2.0;
						double num14 = num13 - array4[0];
						double num12 = -1.0 * Math.Log(Math.Sqrt(2.0)) / (num14 * num14 * coeff * coeff);
						int num11 = 0;
						num = (short)1501298749;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 35:
						num = (short)1509556242;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
					{
						int num15;
						if (num15 >= num4)
						{
							num = (short)1283391520;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array3;
						double num16;
						array[num15] = Math.Exp(num16 * array3[num15] * array3[num15]);
						num15++;
						num = (short)292487187;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						goto IL_98B;
					case 39:
					{
						bool flag = true;
						num = (short)991166474;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 41:
						num = (short)1012203569;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						if (windowMode == TimeDomainWindowMode.LowPass)
						{
							num = (short)1039794222;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1867841539;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						if (windowType == TimeDomainWindowType.Kaiser)
						{
							num = (short)362283021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_996;
					case 44:
						goto IL_26D;
					case 46:
						num = (short)1929510942;
						num2 = (int)((IntPtr)num);
						continue;
					case 47:
					{
						TimeDomainWindowMode? timeDomainWindowMode;
						if (timeDomainWindowMode.GetValueOrDefault() == windowMode & timeDomainWindowMode != null)
						{
							num = (short)1208025145;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 48:
					{
						int num5;
						int num10;
						if (num5 >= num10)
						{
							num = (short)1938161702;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1721171969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 49:
						if (TDMath.double_2 != null)
						{
							num = (short)98762787;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 50:
						if (Math.Abs(TDMath.double_3 - coeff) < 5E-324)
						{
							num = (short)287703081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 51:
					{
						double[] array3;
						double num16 = -1.0 * Math.Log(Math.Sqrt(2.0)) / (array3[num4 - 1] * array3[num4 - 1] * coeff * coeff);
						int num15 = 0;
						num = (short)2024472616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
						num = (short)1884422173;
						num2 = (int)((IntPtr)num);
						continue;
					case 53:
					{
						TimeDomainWindowMode? timeDomainWindowMode = TDMath.nullable_0;
						num = (short)1755185199;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 54:
						goto IL_9CA;
					case 55:
					case 56:
						num = (short)291242032;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
						num = (short)1625751553;
						if (num == 0)
						{
						}
						num = (short)389283856;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
					{
						double[] array2 = Kaiser.CreateWindow(2 * num4 + 1, coeff);
						int num3 = 0;
						num = (short)1075118087;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 60:
					{
						bool flag = false;
						num = (short)350486556;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_26D;
					}
					num = (short)38338565;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26D:
					if (TDMath.double_4 != null)
					{
						num = (short)201785383;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_28B:
					num4 = freqs.Length;
					array = new double[num4];
					num7 = freqs[1] - freqs[0];
					num = (short)743309339;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4BA:
					num = (short)164692022;
					num2 = (int)((IntPtr)num);
				}
				IL_98B:
				return co.a<double>(TDMath.double_4);
				IL_996:
				TDMath.double_4 = co.a<double>(array);
				TDMath.double_3 = coeff;
				TDMath.double_2 = co.a<double>(freqs);
				TDMath.nullable_1 = new TimeDomainWindowType?(windowType);
				TDMath.nullable_0 = new TimeDomainWindowMode?(windowMode);
				return array;
				IL_9CA:
				return null;
			}
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000B8C48 File Offset: 0x000B6E48
		public static int CalculateImpulseTime(TimeSetup setup, double[] freqs, ComplexDataArray spars, out ComplexDataArray timeData, bool convertToNs = true)
		{
			short num;
			if (setup.WindowMode == TimeDomainWindowMode.LowPass)
			{
				num = (short)1698037761;
				if (num == 0)
				{
				}
				num = (short)1586118189;
				short num2 = num;
				num = (short)805715501;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)723779584;
					if (num == 0)
					{
					}
					return TDMath.CalculateLowPassImpulseTime(setup, freqs, spars, out timeData, convertToNs);
				}
			}
			num = (short)281870336;
			return TDMath.CalculateBandPassImpulseTime(setup, freqs, spars, out timeData, convertToNs);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000B8CD0 File Offset: 0x000B6ED0
		private static int smethod_1(TimeSetup timeSetup_0, double[] double_5, double[] double_6, ComplexDataArray complexDataArray_0, ref ComplexDataArray complexDataArray_1, bool bool_0 = true)
		{
			short num = (short)127008768;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				double startCm = timeSetup_0.GetStartCm(true);
				double stopCm = timeSetup_0.GetStopCm(true);
				int num3 = double_5.Length;
				num = (short)1648295959;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						return 0;
					case 1:
					{
						if (num2 >= num3)
						{
							num = (short)579600388;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = complexDataArray_0[num2].Mag();
						double num6 = complexDataArray_0[num2].Phase();
						num6 *= 57.29577951308232;
						num5 *= double_6[num2];
						double num7;
						num6 += (double)(num2 + 1) * num7;
						double[] array;
						array[num2] = num5 * Math.Cos(num6 * 0.017453292519943295);
						double[] array2;
						array2[num2] = num5 * Math.Sin(num6 * 0.017453292519943295);
						num2++;
						num = (short)1299644427;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (bool_0)
						{
							num = (short)972161044;
							num4 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					case 3:
					case 12:
						num = (short)316801041;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						double num8;
						double double_7 = -1000000.0 * num8;
						double num9;
						double double_8 = 29979250000.0 / num9;
						double[] array;
						double[] array2;
						double[] array3;
						double[] array4;
						TDMath.smethod_6(ref array, ref array2, num3, num3, double_7, ref array3, ref array4, -1.0, double_8);
						double impulseDc = timeSetup_0.ImpulseDc;
						num2 = 0;
						num = (short)1777008643;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 6:
						num = (short)672792583;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						int length;
						if (num2 >= length)
						{
							num = (short)980418560;
							num4 = (int)((IntPtr)num);
							continue;
						}
						complexDataArray_1[num2] = new ComplexData(complexDataArray_1[num2].Re / timeSetup_0.CmPerNs, complexDataArray_1[num2].Im);
						num2++;
						num = (short)720175110;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 13:
						goto IL_2BC;
					case 9:
					{
						num = (short)779616256;
						num = (short)359478890;
						short num10 = num;
						num = (short)1902065258;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2BC;
						}
						goto Block_7;
					}
					case 10:
						return -2;
					case 11:
					case 18:
						num = (short)633208833;
						num4 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						double num8;
						if (num8 <= 5E-324)
						{
							num = (short)156303370;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num11 = 2.0;
						double num12 = (stopCm - startCm) / (double)(num3 - 1);
						double num13 = startCm * 2.0 / num11;
						double num9 = num12 * 2.0 / num11;
						num = (short)444006416;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						num2 = 0;
						num = (short)1616445458;
						num4 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						double num9;
						if (num9 <= 5E-324)
						{
							num = (short)60096533;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num8;
						double num14 = 360.0 * num8 * 1000000.0 / 29979250000.0;
						double num13;
						double num7 = num13 * num14;
						double num15 = 0.5;
						num2 = 0;
						num = (short)1000013832;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						if (num2 >= num3)
						{
							num = (short)67764243;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double[] array;
						double impulseDc;
						double num12;
						double num15;
						complexDataArray_1[num2] = new ComplexData(startCm + (double)num2 * num12, (array[num2] + impulseDc) / num15);
						num2++;
						num = (short)2061238273;
						if (num == 0)
						{
						}
						num = (short)1926430732;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						num = (short)204865538;
						num4 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						int length = complexDataArray_1.Length;
						num2 = 0;
						num = (short)846331909;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						return -3;
					case 22:
					{
						if (num2 >= num3)
						{
							num = (short)201785359;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num15;
						num15 += double_6[num2];
						num2++;
						num = (short)947912717;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						if (num3 <= 1)
						{
							num = (short)1618542601;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int num16 = (int)Math.Pow(2.0, (double)((int)(Math.Log10(2.0 * (double)num3) / Math.Log10(2.0) + 1.0)));
						double[] array = new double[num16];
						double[] array2 = new double[num16];
						double[] array3 = new double[num16];
						double[] array4 = new double[num16];
						double num8 = double_5[1] - double_5[0];
						num = (short)675086350;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_2BC:
					num = (short)559153174;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_7:
			num = (short)1416691712;
			if (num == 0)
			{
			}
			return -1;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000B924C File Offset: 0x000B744C
		public static int CalculateLowPassImpulseTime(TimeSetup setup, double[] freqs, ComplexDataArray sData, out ComplexDataArray timeData, bool convertToNs = true)
		{
			double[] windowFunc;
			for (;;)
			{
				timeData = new ComplexDataArray(freqs.Length);
				short num = (short)1459421187;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_BD:
					switch (num2)
					{
					case 0:
						return -1;
					case 1:
						return -1;
					case 2:
						num = (short)49479681;
						if (num == 0)
						{
						}
						if (windowFunc == null)
						{
							num = (short)431620097;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F4;
					case 3:
						while (freqs.Length > 1)
						{
							num = (short)122457956;
							short num3 = num;
							num = (short)317689700;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1176961024;
							if (num == 0)
							{
							}
							windowFunc = TDMath.GetWindowFunc(setup.WindowMode, setup.WindowType, freqs, setup.Filter);
							num = (short)1792344064;
							num = (short)713687042;
							num2 = (int)((IntPtr)num);
							goto IL_BD;
						}
						num = (short)108003328;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return -1;
			IL_F4:
			return TDMath.smethod_1(setup, freqs, windowFunc, sData, ref timeData, convertToNs);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x000B935C File Offset: 0x000B755C
		private static int smethod_2(TimeSetup timeSetup_0, double[] double_5, double[] double_6, ComplexDataArray complexDataArray_0, ref ComplexDataArray complexDataArray_1, bool bool_0 = true)
		{
			short num = (short)1735720960;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				double startCm = timeSetup_0.GetStartCm(true);
				double stopCm = timeSetup_0.GetStopCm(true);
				int num3 = double_5.Length;
				num = (short)256442391;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_548;
					case 1:
					{
						if (num2 >= num3)
						{
							num = (short)1736638468;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = complexDataArray_0[num2].Mag();
						double num6 = complexDataArray_0[num2].Phase();
						num6 *= 57.29577951308232;
						num5 *= double_6[num2];
						double num7;
						num6 += (double)(num2 + 1) * num7;
						double[] array;
						array[num2] = num5 * Math.Cos(num6 * 0.017453292519943295);
						double[] array2;
						array2[num2] = num5 * Math.Sin(num6 * 0.017453292519943295);
						num2++;
						num = (short)316997643;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (bool_0)
						{
							num = (short)1588658196;
							num4 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					case 3:
					case 12:
						num = (short)1427898385;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						double num8;
						double double_7 = -1000000.0 * num8;
						double num9;
						double double_8 = 29979250000.0 / num9;
						double[] array;
						double[] array2;
						double[] array3;
						double[] array4;
						TDMath.smethod_6(ref array, ref array2, num3, num3, double_7, ref array3, ref array4, -1.0, double_8);
						num2 = 0;
						num = (short)1503592451;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 6:
						num = (short)218431495;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						int length;
						if (num2 >= length)
						{
							num = (short)2097348608;
							num4 = (int)((IntPtr)num);
							continue;
						}
						complexDataArray_1[num2] = new ComplexData(complexDataArray_1[num2].Re / timeSetup_0.CmPerNs, complexDataArray_1[num2].Im);
						num2++;
						num = (short)2137391110;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 13:
						goto IL_2BA;
					case 9:
					{
						num = (short)337575936;
						num = (short)511381408;
						short num10 = num;
						num = (short)1557008288;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2BA;
						}
						goto Block_7;
					}
					case 10:
						return -2;
					case 11:
					case 18:
						num = (short)1753284609;
						num4 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						double num8;
						if (num8 <= 5E-324)
						{
							num = (short)1669660682;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num11 = 2.0;
						double num12 = (stopCm - startCm) / (double)(num3 - 1);
						double num13 = startCm * 2.0 / num11;
						double num9 = num12 * 2.0 / num11;
						num = (short)297926672;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						num2 = 0;
						num = (short)578813970;
						num4 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						double num9;
						if (num9 <= 5E-324)
						{
							num = (short)1869938709;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num8;
						double num14 = 360.0 * num8 * 1000000.0 / 29979250000.0;
						double num13;
						double num7 = num13 * num14;
						double num15 = 0.5;
						num2 = 0;
						num = (short)658571272;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						if (num2 >= num3)
						{
							num = (short)888799251;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double[] array;
						double[] array2;
						ComplexData complexData = new ComplexData(array[num2], array2[num2]);
						double num12;
						double num15;
						complexDataArray_1[num2] = new ComplexData(startCm + (double)num2 * num12, complexData.Mag() / num15);
						num2++;
						num = (short)1517355020;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						num = (short)1975386114;
						num4 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						int length = complexDataArray_1.Length;
						num2 = 0;
						num = (short)79953925;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						return -3;
					case 22:
					{
						if (num2 >= num3)
						{
							num = (short)1639448591;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num15;
						num15 += double_6[num2];
						num2++;
						num = (short)320536589;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						if (num3 <= 1)
						{
							num = (short)57606153;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int num16 = (int)Math.Pow(2.0, (double)((int)(Math.Log10(2.0 * (double)num3) / Math.Log10(2.0) + 1.0)));
						double[] array = new double[num16];
						double[] array2 = new double[num16];
						double[] array3 = new double[num16];
						double[] array4 = new double[num16];
						double num8 = double_5[1] - double_5[0];
						num = (short)1165819918;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_2BA:
					num = (short)1006764054;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_7:
			goto IL_55B;
			IL_548:
			num = (short)1219887105;
			if (num == 0)
			{
			}
			return 0;
			IL_55B:
			num = (short)1524432896;
			if (num == 0)
			{
			}
			return -1;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000B98DC File Offset: 0x000B7ADC
		public static int CalculateBandPassImpulseTime(TimeSetup setup, double[] freqs, ComplexDataArray sData, out ComplexDataArray timeData, bool convertToNs = true)
		{
			double[] windowFunc;
			for (;;)
			{
				timeData = new ComplexDataArray(freqs.Length);
				short num = (short)648609795;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return -1;
					case 1:
						return -1;
					case 2:
						if (windowFunc == null)
						{
							num = (short)1104740353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F6;
					case 3:
						for (;;)
						{
							num = (short)1986330625;
							if (num != 0)
							{
							}
							if (freqs.Length > 1)
							{
								num = (short)857241622;
								short num3 = num;
								num = (short)1521907734;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								goto Block_2;
							}
							break;
						}
						num = (short)990445568;
						num2 = (int)((IntPtr)num);
						continue;
						IL_65:
						num = (short)207421440;
						if (num == 0)
						{
						}
						num = (short)1503264768;
						windowFunc = TDMath.GetWindowFunc(setup.WindowMode, setup.WindowType, freqs, setup.Filter);
						num = (short)852819970;
						num2 = (int)((IntPtr)num);
						continue;
						Block_2:
						goto IL_65;
					}
					break;
				}
			}
			return -1;
			IL_F6:
			return TDMath.smethod_2(setup, freqs, windowFunc, sData, ref timeData, convertToNs);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000B99EC File Offset: 0x000B7BEC
		public static int CalculateFrequency(TimeSetup setup, double[] freqs, ComplexDataArray cdTimeData, out ComplexDataArray cdCalcSpars, bool TdrData)
		{
			double[] windowFunc;
			for (;;)
			{
				cdCalcSpars = new ComplexDataArray(freqs.Length);
				short num = (short)1017839619;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_BD:
					switch (num2)
					{
					case 0:
						return -1;
					case 1:
						return -1;
					case 2:
						if (windowFunc == null)
						{
							num = (short)1328611329;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F4;
					case 3:
						while (freqs.Length > 1)
						{
							num = (short)1895561396;
							short num3 = num;
							num = (short)851572916;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)522256385;
							if (num == 0)
							{
							}
							num = (short)905445376;
							if (num == 0)
							{
							}
							num = (short)1090387968;
							windowFunc = TDMath.GetWindowFunc(setup.WindowMode, setup.WindowType, freqs, setup.Filter);
							num = (short)1584726018;
							num2 = (int)((IntPtr)num);
							goto IL_BD;
						}
						num = (short)1968832512;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return -1;
			IL_F4:
			return TDMath.smethod_3(setup, freqs, windowFunc, cdTimeData, ref cdCalcSpars, TdrData);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x000B9AFC File Offset: 0x000B7CFC
		private static int smethod_3(TimeSetup timeSetup_0, double[] double_5, double[] double_6, ComplexDataArray complexDataArray_0, ref ComplexDataArray complexDataArray_1, bool bool_0)
		{
			short num = (short)1283981312;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = double_5.Length;
				num = (short)1598554125;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					double num5;
					double num6;
					double[] array3;
					double[] array4;
					int num16;
					switch (num3)
					{
					case 0:
						goto IL_258;
					case 1:
					case 28:
					{
						double[] array;
						array[num4] = num5 * Math.Cos(-num6);
						double[] array2;
						array2[num4] = num5 * Math.Sin(-num6);
						num4++;
						num = (short)128909332;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						if (num4 >= num2)
						{
							num = (short)1030291479;
							num3 = (int)((IntPtr)num);
							continue;
						}
						ComplexData complexData = new ComplexData(array3[num4], array4[num4]);
						num5 = complexData.Mag();
						num6 = complexData.Phase() * 57.29577951308232;
						num = (short)808124422;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						return -2;
					case 4:
					{
						double num7;
						num5 *= num7;
						num = (short)782303263;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						double num8;
						num6 = (num6 + num8 * (double)num4) * 0.017453292519943295;
						num = (short)975253895;
						short num9 = num;
						num = (short)38154631;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_181;
						case 1:
							break;
						default:
							num = (short)529793024;
							break;
						}
						num = (short)998572032;
						if (num == 0)
						{
						}
						num = (short)689242113;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						if (bool_0)
						{
							num = (short)302776324;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num7;
						num5 = num5 * num7 / double_6[num4];
						num = (short)518914073;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 30:
						num = (short)1491402761;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						double num10;
						double double_7 = -1.0 * num10 / 29979250000.0;
						double num11;
						double double_8 = 1E-06 / num11;
						double[] array5;
						double[] array6;
						TDMath.smethod_6(ref array3, ref array4, num4 + 1, num2, double_7, ref array5, ref array6, (double)0f, double_8);
						double num12;
						double num13;
						double num8 = num12 * num13;
						double[] array = new double[num2];
						double[] array2 = new double[num2];
						num4 = 0;
						num = (short)924450837;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						if (num4 >= num2)
						{
							num = (short)381550602;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double[] array;
						double[] array2;
						complexDataArray_1[num4] = new ComplexData(array[num4], array2[num4]);
						num4++;
						num = (short)1472528385;
						if (num == 0)
						{
						}
						num = (short)446758942;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						return 0;
					case 11:
					case 15:
						num = (short)586285068;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num14;
						if (num14 >= num2)
						{
							num = (short)2075262990;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num15;
						num15 += double_6[num14];
						num14++;
						num = (short)1405353999;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						if (num2 <= 1)
						{
							num = (short)1479016480;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double startCm = timeSetup_0.GetStartCm(true);
						double stopCm = timeSetup_0.GetStopCm(true);
						num = (short)1528889366;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						double num10;
						double num11;
						double num15;
						double num7 = num10 * 2000000.0 * num11 * num15 / 29979250000.0;
						num5 = 0.0;
						num6 = 0.0;
						num4 = -1;
						num16 = 0;
						num = (short)994312218;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						return -3;
					case 17:
					case 26:
						num = (short)326107160;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						if (bool_0)
						{
							num = (short)1962409989;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num8;
						num6 = (num6 + num8 * (double)(num4 + 1)) * 0.017453292519943295;
						num = (short)1887305756;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (bool_0)
						{
							num = (short)2120220699;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_258;
					case 20:
					case 21:
						num = (short)1835466754;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						double startCm;
						double stopCm;
						if (startCm >= stopCm)
						{
							goto IL_181;
						}
						double num17 = (stopCm - startCm) / (double)(num2 - 1);
						int num18 = (int)Math.Pow(2.0, (double)((int)(Math.Log10(2.0 * (double)num2) / Math.Log10(2.0) + 1.0)));
						array3 = new double[num18];
						array4 = new double[num18];
						double[] array5 = new double[num18];
						double[] array6 = new double[num18];
						double num19 = 2.0;
						double num12 = startCm * 2.0 / num19;
						double num10 = num17 * 2.0 / num19;
						num = (short)2091384861;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						double[] array;
						double[] array2;
						new ComplexData(array[0], array2[0]);
						num4 = 0;
						num = (short)966393863;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						if (num16 >= num2)
						{
							num = (short)1790967816;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num4++;
						num5 = complexDataArray_0[num16].Im;
						double num20;
						num6 = (double)num4 * num20 * 0.017453292519943295;
						num = (short)734003219;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					case 31:
						num = (short)1644232722;
						num3 = (int)((IntPtr)num);
						continue;
					case 27:
						num6 = 0.0;
						num = (short)1861550080;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
					{
						double num10;
						if (num10 <= 5E-324)
						{
							num = (short)1613365264;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num11 = double_5[1] - double_5[0];
						double num13 = 360.0 * num11 * 1000000.0 / 29979250000.0;
						double num20 = num10 * num13;
						double num15 = 0.5;
						int num14 = 0;
						num = (short)691601419;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						return -1;
					}
					break;
					IL_181:
					num = (short)285409283;
					num3 = (int)((IntPtr)num);
					continue;
					IL_258:
					array3[num4] = num5 * Math.Cos(num6);
					array4[num4] = num5 * Math.Sin(num6);
					num16++;
					num = (short)131268625;
					num3 = (int)((IntPtr)num);
				}
			}
			return -2;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000BA0E8 File Offset: 0x000B82E8
		public static int CalculateStepFromImpulse(TimeSetup setup, double[] freqs, ComplexDataArray impulseData, out ComplexDataArray stepData, bool convertToNs = false)
		{
			short num = (short)1479737344;
			switch (num)
			{
			}
			for (;;)
			{
				stepData = new ComplexDataArray(freqs.Length);
				num = (short)932904973;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return -1;
					case 1:
					{
						int num3;
						double[] array;
						if (num3 >= array.Length)
						{
							num = (short)960626703;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double num4 = array[num3] / setup.CmPerNs;
						double[] array2;
						stepData[num3] = new ComplexData(num4, array2[num3]);
						num3++;
						num = (short)1628307462;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return -2;
					case 3:
					case 17:
						num = (short)573308938;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 6:
						num = (short)402980865;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					case 11:
						num = (short)1326710798;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						ComplexDataArray complexDataArray;
						double num5;
						if (TDMath.Integrate(ref complexDataArray, false, ref num5) != 0)
						{
							num = (short)251985922;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1271857152;
						double im = complexDataArray[0].Im;
						setup.StepDc = im;
						double[] array = UtilityGroup.real(complexDataArray);
						double[] array2 = UtilityGroup.imag(complexDataArray);
						int num3 = 0;
						num = (short)1863254019;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						num = (short)8192007;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (convertToNs)
						{
							num = (short)712376336;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					case 10:
					{
						int num3;
						double[] array2;
						if (num3 < array2.Length)
						{
							double im;
							array2[num3] -= im;
							double[] array;
							stepData[num3] = new ComplexData(array[num3], array2[num3]);
							num3++;
							num = (short)1431044113;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)173533323;
						short num6 = num;
						num = (short)1026353291;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return -2;
						default:
							num = (short)1946419200;
							if (num == 0)
							{
							}
							num = (short)379846657;
							if (num == 0)
							{
							}
							num = (short)1988952076;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						num = (short)288292873;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						if (setup.WindowMode == TimeDomainWindowMode.BandPass)
						{
							num = (short)1364000768;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double start = setup.Start;
						double stop = setup.Stop;
						double num5 = TDMath.CalculateStepDcCal(new TimeSetup("S21")
						{
							Filter = setup.Filter,
							WindowMode = setup.WindowMode,
							WindowType = setup.WindowType,
							DCExtrapMethod = setup.DCExtrapMethod
						}, freqs);
						ComplexDataArray complexDataArray = new ComplexDataArray(impulseData.Length);
						int num3 = 0;
						num3 = 0;
						num = (short)76021765;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num3;
						ComplexDataArray complexDataArray;
						if (num3 >= complexDataArray.Length)
						{
							num = (short)365297672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						complexDataArray[num3] = impulseData[num3];
						num3++;
						num = (short)759627787;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						return 0;
					case 16:
					{
						int num3 = 0;
						num = (short)629669892;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			return -1;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000BA474 File Offset: 0x000B8674
		public static double CalculateStepDcCal(TimeSetup setup, double[] freqs)
		{
			short num = (short)1112211456;
			switch (num)
			{
			default:
			{
				num = (short)553779200;
				double result;
				for (;;)
				{
					double filter = setup.Filter;
					ComplexDataArray sData = new ComplexDataArray(freqs.Length);
					TDMath.smethod_4(0.0, ref sData, freqs);
					double impulseDc = TDMath.ExtrapolateDCValue(setup.DCExtrapMethod, setup.IsReflection, freqs, sData);
					num = (short)2115895298;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							ComplexDataArray complexDataArray;
							if (TDMath.Integrate(ref complexDataArray, true, ref result) != 0)
							{
								num = (short)2036858883;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return result;
						}
						case 1:
							goto IL_18E;
						case 2:
						{
							TimeSetup timeSetup = new TimeSetup(setup.Identifier);
							timeSetup.ImpulseDc = impulseDc;
							timeSetup.Filter = filter;
							timeSetup.WindowMode = setup.WindowMode;
							timeSetup.WindowType = setup.WindowType;
							timeSetup.Start = -2.75;
							timeSetup.Stop = 2.75;
							ComplexDataArray complexDataArray = null;
							if (TDMath.CalculateLowPassImpulseTime(timeSetup, freqs, sData, out complexDataArray, true) == 0)
							{
								result = 0.0;
								num = (short)893583360;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1413535557;
							short num3 = num;
							num = (short)363321157;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)850067457;
								if (num == 0)
								{
								}
								num = (short)2117926912;
								if (num == 0)
								{
								}
								num = (short)160497665;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_198;
						}
						break;
					}
				}
				return result;
				IL_18E:
				return -1.0;
				IL_198:
				return -2.0;
			}
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000BA624 File Offset: 0x000B8824
		public static int Integrate(ref ComplexDataArray srcVector, bool tdCal, ref double norf)
		{
			short num = (short)501547008;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				double num3 = 0.0;
				int num4 = 0;
				double num5 = 0.0;
				double num6 = 0.0;
				int length = srcVector.Length;
				double[] array = new double[length];
				double[] array2 = UtilityGroup.real(srcVector);
				double[] array3 = UtilityGroup.imag(srcVector);
				num = (short)775487515;
				int num7 = (int)((IntPtr)num);
				for (;;)
				{
					int num8;
					switch (num7)
					{
					case 0:
						array[length - 1] = array[length - 2];
						num = (short)1528365081;
						num7 = (int)((IntPtr)num);
						continue;
					case 1:
					case 20:
						num = (short)2075983875;
						num7 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1485832215;
						num7 = (int)((IntPtr)num);
						continue;
					case 3:
						if (num8 >= array.Length)
						{
							num = (short)329646084;
							num7 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1526857729;
						if (num == 0)
						{
						}
						array[num8] /= num6;
						num8++;
						num = (short)2093547540;
						num7 = (int)((IntPtr)num);
						continue;
					case 4:
						num8 = 0;
						num = (short)888143888;
						num7 = (int)((IntPtr)num);
						continue;
					case 5:
						if (num8 >= num2)
						{
							num = (short)1968111642;
							num7 = (int)((IntPtr)num);
							continue;
						}
						num = (short)244908050;
						num7 = (int)((IntPtr)num);
						continue;
					case 6:
					case 29:
						num3 += array3[num8] * (double)num4;
						array[num8] = num3;
						num8++;
						num = (short)1201537052;
						num7 = (int)((IntPtr)num);
						continue;
					case 7:
						if (tdCal)
						{
							num = (short)60358668;
							num7 = (int)((IntPtr)num);
							continue;
						}
						num6 = norf;
						num8 = 0;
						num = (short)1774321665;
						num7 = (int)((IntPtr)num);
						continue;
					case 8:
					case 14:
						return 0;
					case 9:
					case 24:
						num5 = array2[1] - array2[0];
						num8 = 0;
						num8 = 0;
						num = (short)963575829;
						num7 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (num8 >= length)
						{
							num = (short)1729888270;
							num7 = (int)((IntPtr)num);
							continue;
						}
						ComplexData value = new ComplexData(array2[num8], array[num8]);
						srcVector[num8] = value;
						num8++;
						num = (short)997392403;
						num7 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						num = (short)2014408843;
						short num9 = num;
						num = (short)907899019;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7F;
						default:
							num = (short)1222901760;
							if (num == 0)
							{
							}
							num = (short)1784872967;
							num7 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						norf = array[length - 1] - array[0];
						num = (short)747175944;
						num7 = (int)((IntPtr)num);
						continue;
					case 13:
						if (num8 >= array.Length)
						{
							num = (short)1774845963;
							num7 = (int)((IntPtr)num);
							continue;
						}
						array[num8] *= num5 / 2.0;
						num8++;
						num = (short)1103888399;
						num7 = (int)((IntPtr)num);
						continue;
					case 15:
					case 31:
						num = (short)1656029197;
						num7 = (int)((IntPtr)num);
						continue;
					case 16:
					case 19:
						num = (short)931856394;
						num7 = (int)((IntPtr)num);
						continue;
					case 17:
						if (num2 < length)
						{
							num = (short)1012858880;
							num7 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E4;
					case 18:
						if (num8 != 0)
						{
							num = (short)1722810370;
							num7 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					case 21:
					case 28:
						goto IL_7F;
					case 22:
						num2 = length - 1;
						num = (short)2109407256;
						num7 = (int)((IntPtr)num);
						continue;
					case 23:
						if (num8 == num2 - 1)
						{
							num = (short)1101266974;
							num7 = (int)((IntPtr)num);
							continue;
						}
						num4 = 2;
						num = (short)1718943744;
						num = (short)531496989;
						num7 = (int)((IntPtr)num);
						continue;
					case 25:
						goto IL_E4;
					case 26:
						num = (short)982188049;
						num7 = (int)((IntPtr)num);
						continue;
					case 27:
						if (length % 2 == 0)
						{
							num = (short)1578434582;
							num7 = (int)((IntPtr)num);
							continue;
						}
						num2 = length;
						num = (short)1925578761;
						num7 = (int)((IntPtr)num);
						continue;
					case 30:
						goto IL_38;
					}
					break;
					IL_38:
					num4 = 1;
					num = (short)813039622;
					num7 = (int)((IntPtr)num);
					continue;
					IL_7F:
					num = (short)1973288965;
					num7 = (int)((IntPtr)num);
					continue;
					IL_E4:
					num8 = 0;
					num = (short)1763180575;
					num7 = (int)((IntPtr)num);
				}
			}
			return 0;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000BAB3C File Offset: 0x000B8D3C
		private static void smethod_4(double double_5, ref ComplexDataArray complexDataArray_0, double[] double_6)
		{
			short num = (short)2090008576;
			switch (num)
			{
			default:
				num = (short)452263936;
				for (;;)
				{
					double num2 = 1.0;
					int num3 = double_6.Length;
					double num4 = -12.0083 * double_5 / 1000.0;
					int num5 = 0;
					num = (short)986007431;
					short num6 = num;
					num = (short)666453895;
					int num7;
					switch ((num6 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_C5:
						if (num5 >= num3)
						{
							num = (short)797900801;
							if (num == 0)
							{
							}
							num = (short)2146107392;
							num7 = (int)((IntPtr)num);
						}
						else
						{
							double num8 = num4 * double_6[num5];
							num8 *= 0.017453292519943295;
							complexDataArray_0[num5] = new ComplexData(num2 * Math.Cos(num8), num2 * Math.Sin(num8));
							num5++;
							num = (short)176750595;
							num7 = (int)((IntPtr)num);
						}
						break;
					case 1:
						goto IL_CF;
					default:
						goto IL_CF;
					}
					for (;;)
					{
						IL_87:
						switch (num7)
						{
						case 0:
							return;
						case 1:
							goto IL_C5;
						case 2:
						case 3:
							num = (short)1010040833;
							num7 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					continue;
					IL_CF:
					num = (short)1860108288;
					if (num == 0)
					{
					}
					num = (short)1625751554;
					num7 = (int)((IntPtr)num);
					goto IL_87;
				}
				return;
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000BACA4 File Offset: 0x000B8EA4
		public static int CalculateStepIntegrateAnalytically(TimeSetup setup, double[] freqs, ComplexDataArray impulseData, ComplexDataArray fdData, out ComplexDataArray stepData, bool convertToNs = false)
		{
			for (;;)
			{
				IL_00:
				short num = (short)212860928;
				switch (num)
				{
				}
				for (;;)
				{
					TimeDomainWindowMode windowMode = setup.WindowMode;
					TimeDomainWindowType windowType = setup.WindowType;
					double filter = setup.Filter;
					double impulseDc = setup.ImpulseDc;
					DCExtrapolationMethod dcextrapMethod = setup.DCExtrapMethod;
					stepData = new ComplexDataArray(freqs.Length);
					num = (short)605880331;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1909129224;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							int num3 = 0;
							num = (short)385482754;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						case 10:
							num = (short)2129133572;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							num = (short)2137754155;
							short num4 = num;
							num = (short)1436322347;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1804140544;
								if (num == 0)
								{
								}
								num = (short)910229504;
								if (fdData != null)
								{
									num = (short)675872768;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return 0;
							}
							break;
						}
						case 4:
						{
							int num3;
							double[] array;
							if (num3 >= array.Length)
							{
								num = (short)1961492493;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num5 = array[num3] / setup.CmPerNs;
							double[] array2;
							stepData[num3] = new ComplexData(num5, array2[num3]);
							num3++;
							num = (short)1537081354;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							num = (short)1728118798;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_EE;
						case 7:
							return -1;
						case 8:
						{
							TimeSetup timeSetup = new TimeSetup("S21");
							timeSetup.WindowMode = windowMode;
							timeSetup.Filter = filter;
							timeSetup.WindowType = windowType;
							timeSetup.ImpulseDc = impulseDc;
							timeSetup.DCExtrapMethod = dcextrapMethod;
							timeSetup.Start = impulseData[0].Re;
							timeSetup.Stop = impulseData[impulseData.Length - 1].Re;
							double num6 = TDMath.CalculateAnalyticalStepDc(timeSetup, freqs);
							double[] array = new double[freqs.Length];
							double[] array2 = new double[freqs.Length];
							if (TDMath.IntegrateAnalytically(timeSetup, freqs, fdData, false, ref num6, out array, out array2) != 0)
							{
								num = (short)62914572;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num7 = 0;
							num = (short)718536710;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
							num = (short)1537998849;
							if (num == 0)
							{
								goto IL_EE;
							}
							goto IL_EE;
						case 11:
							if (windowMode == TimeDomainWindowMode.BandPass)
							{
								num = (short)117637127;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)907673603;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							return -2;
						case 13:
							return 0;
						case 14:
							if (convertToNs)
							{
								num = (short)1663107073;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return 0;
						case 15:
						{
							double[] array2;
							int num7;
							if (num7 >= array2.Length)
							{
								num = (short)367329285;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double[] array;
							stepData[num7] = new ComplexData(array[num7], array2[num7]);
							num7++;
							num = (short)721747977;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_EE:
						num = (short)2087845903;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			return -1;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000BB008 File Offset: 0x000B9208
		public static int IntegrateAnalytically(TimeSetup setup, double[] freqsMHz, ComplexDataArray fdData, bool tdCal, ref double norf, out double[] stepResTime, out double[] stepResData)
		{
			short num = (short)295273345;
			short num2 = num;
			num = (short)1542161281;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_4D5:
				num = (short)1390542848;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)1448542208;
				if (num == 0)
				{
				}
				num = (short)315228160;
				switch (num)
				{
				case 0:
					goto IL_475;
				default:
					goto IL_475;
				}
				break;
			}
			double start;
			double impulseDc;
			int num12;
			double stop;
			double[] windowFunc;
			for (;;)
			{
				IL_63:
				switch (num3)
				{
				case 0:
				{
					int num4;
					int num5;
					if (num4 >= num5)
					{
						num = (short)1503002628;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num6;
					double[] array;
					num6 += array[num4];
					num4++;
					num = (short)901644291;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					return -1;
				case 2:
				{
					int num5;
					int num7;
					if (num7 >= num5)
					{
						num = (short)96141321;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num9;
					double num8 = start + (double)num7 * num9;
					stepResTime[num7] = num8;
					double num6;
					ComplexDataArray complexDataArray;
					stepResData[num7] = 2.0 * impulseDc * (num8 - start) / 1000000000.0 + 2.0 * num6 * (complexDataArray[num7].Im - complexDataArray[0].Im);
					num7++;
					num = (short)322895882;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				case 20:
					goto IL_4D5;
				case 4:
				{
					int num7 = 0;
					num = (short)788529169;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				case 11:
					num = (short)1075707911;
					num3 = (int)((IntPtr)num);
					continue;
				case 6:
				case 15:
					return 0;
				case 7:
				{
					int num10;
					if (num10 >= stepResData.Length)
					{
						num = (short)1543700495;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num11;
					stepResData[num10] /= num11;
					num10++;
					num = (short)1250492427;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 8:
				case 14:
					num = (short)1246691346;
					num3 = (int)((IntPtr)num);
					continue;
				case 9:
					num = (short)443547660;
					num3 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)1707474945;
					if (num != 0)
					{
						goto IL_1A8;
					}
					goto IL_1A8;
				case 12:
				{
					if (tdCal)
					{
						num = (short)173998099;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)444465152;
					double num11 = norf;
					int num10 = 0;
					num = (short)1078132741;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 13:
				{
					setup.ImpulseDc = 0.0;
					double[] array;
					ComplexDataArray complexDataArray;
					double[] array2;
					ComplexDataArray complexDataArray2;
					TDMath.smethod_1(setup, array2, array, complexDataArray2, ref complexDataArray, true);
					double num6 = 0.5;
					int num4 = 0;
					num = (short)869269524;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				{
					if (fdData.Length <= 2)
					{
						num = (short)809304065;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num5 = fdData.Length - num12;
					stepResTime = new double[num5];
					stepResData = new double[num5];
					double num9 = (stop - start) / (double)(num5 - 1);
					double myData = freqsMHz[1] - freqsMHz[0];
					double[] array = new double[num5];
					double[] array2 = new double[num5];
					ComplexDataArray complexDataArray2 = new ComplexDataArray(num5);
					ComplexDataArray complexDataArray = new ComplexDataArray(num5);
					int num13 = 0;
					num = (short)290062350;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 17:
					goto IL_1A8;
				case 18:
				{
					int num5;
					int num13;
					if (num13 >= num5)
					{
						num = (short)376635405;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array;
					array[num13] = windowFunc[num13 + num12];
					double[] array2;
					array2[num13] = freqsMHz[num13 + num12];
					ComplexDataArray complexDataArray2;
					double myData;
					complexDataArray2[num13] = fdData[num13 + num12] / (new ComplexData(0.0, 1.0) * (double)(num13 + 1) * myData * 1000000.0 * 2.0 * 3.141592653589793);
					num13++;
					num = (short)581763080;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 19:
				{
					int num5;
					norf = stepResData[num5 - 1] - stepResData[0];
					num = (short)1106771974;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_1A8:
				num = (short)472645634;
				num3 = (int)((IntPtr)num);
			}
			IL_475:
			start = setup.Start;
			stop = setup.Stop;
			impulseDc = setup.ImpulseDc;
			windowFunc = TDMath.GetWindowFunc(setup.WindowMode, setup.WindowType, freqsMHz, setup.Filter);
			stepResTime = null;
			stepResData = null;
			num12 = ((freqsMHz[0] < double.Epsilon > false) ? 1 : 0);
			num = (short)1455751184;
			num3 = (int)((IntPtr)num);
			goto IL_63;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000BB504 File Offset: 0x000B9704
		public static double CalculateAnalyticalStepDc(TimeSetup setup, double[] freqs)
		{
			double filter = setup.Filter;
			ComplexDataArray complexDataArray = new ComplexDataArray(freqs.Length);
			TDMath.smethod_4(0.0, ref complexDataArray, freqs);
			double impulseDc = TDMath.ExtrapolateDCValue(setup.DCExtrapMethod, setup.IsReflection, freqs, complexDataArray);
			TimeSetup timeSetup = new TimeSetup(setup.Identifier);
			timeSetup.ImpulseDc = impulseDc;
			timeSetup.Filter = filter;
			timeSetup.WindowMode = setup.WindowMode;
			timeSetup.WindowType = setup.WindowType;
			timeSetup.Start = -2.75;
			timeSetup.Stop = 2.75;
			double result = 0.0;
			double[] array = null;
			double[] array2 = null;
			if (TDMath.IntegrateAnalytically(timeSetup, freqs, complexDataArray, true, ref result, out array, out array2) != 0)
			{
				short num;
				for (;;)
				{
					num = (short)1113650715;
					short num2 = num;
					num = (short)473822747;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_D5;
					}
				}
				IL_D5:
				num = (short)2030305280;
				if (num == 0)
				{
				}
				num = (short)1996554241;
				if (num == 0)
				{
				}
				num = (short)400162816;
				return -2.0;
			}
			return result;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000BB61C File Offset: 0x000B981C
		private static double smethod_5(double[] double_5, ComplexDataArray complexDataArray_0)
		{
			short num = (short)784269312;
			switch (num)
			{
			}
			double num16;
			for (;;)
			{
				IL_6C5:
				num = (short)343080960;
				for (;;)
				{
					ComplexData complexData = complexDataArray_0[0];
					ComplexData complexData2 = complexDataArray_0[1];
					ComplexData complexData3 = complexDataArray_0[2];
					double num2 = 0.0;
					double value = 0.0;
					double re = complexData.Re;
					double im = complexData.Im;
					double re2 = complexData2.Re;
					double im2 = complexData2.Im;
					double re3 = complexData3.Re;
					double im3 = complexData3.Im;
					double num3 = Math.Abs(re - re2);
					double num4 = Math.Abs(re2 - re3);
					double num5 = Math.Abs(re3 - re);
					int num6 = 0;
					num = (short)384368642;
					int num7 = (int)((IntPtr)num);
					for (;;)
					{
						double num8;
						double num9;
						double num10;
						double num11;
						double num12;
						double num13;
						double num14;
						double num15;
						double num17;
						double num18;
						double num20;
						switch (num7)
						{
						case 0:
							goto IL_187;
						case 1:
						case 19:
							goto IL_A6;
						case 2:
							if (num3 < 0.002)
							{
								num = (short)1098514464;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_329;
						case 3:
							num6++;
							num = (short)811335700;
							num7 = (int)((IntPtr)num);
							continue;
						case 4:
						case 11:
							num = (short)542244888;
							num7 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_2BD;
						case 6:
							if (num8 - num9 == 0.0)
							{
								num = (short)1143668748;
								num7 = (int)((IntPtr)num);
								continue;
							}
							num2 = -num9 * (num10 + num11) + num8 * (num10 + num12) + num8 * num9 * (num13 - num14);
							num2 /= 2.0 * (num8 - num9);
							value = -(2.0 * num2 - num10 - num12) / (2.0 * num9) + (num15 + num13) / 2.0;
							num = (short)285212683;
							num7 = (int)((IntPtr)num);
							continue;
						case 7:
						case 14:
							goto IL_6D3;
						case 8:
							num16 = -1.0;
							num = (short)1863319566;
							num7 = (int)((IntPtr)num);
							continue;
						case 9:
						{
							if (Math.Cos(2.0 * num17 - num18) >= 0.0)
							{
								num = (short)1462501386;
								num7 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1151144522;
							short num19 = num;
							num = (short)277615178;
							switch ((num19 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6C5;
							default:
								num = (short)907542528;
								if (num == 0)
								{
								}
								num16 = num2 - num20;
								num = (short)1386479638;
								num7 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 10:
							num16 = num2 + num20;
							num = (short)1399455771;
							num7 = (int)((IntPtr)num);
							continue;
						case 12:
							num2 = 0.0;
							num = (short)486277124;
							num7 = (int)((IntPtr)num);
							continue;
						case 13:
							if (num5 < 0.002)
							{
								num = (short)626458627;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_340;
						case 15:
							num6++;
							num = (short)1582104592;
							num7 = (int)((IntPtr)num);
							continue;
						case 16:
							goto IL_45;
						case 17:
							num = (short)1817706530;
							num7 = (int)((IntPtr)num);
							continue;
						case 18:
							goto IL_115;
						case 20:
							goto IL_340;
						case 21:
							goto IL_329;
						case 22:
						case 27:
							num = (short)1422721052;
							num7 = (int)((IntPtr)num);
							continue;
						case 23:
							if (num6 > 1)
							{
								num = (short)1025245214;
								num7 = (int)((IntPtr)num);
								continue;
							}
							num11 = re;
							num14 = im;
							num10 = re2;
							num15 = im2;
							num12 = re3;
							num13 = im3;
							num = (short)545849375;
							num7 = (int)((IntPtr)num);
							continue;
						case 24:
							if (Math.Abs(num2) < 1.0)
							{
								num = (short)63111185;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2BD;
						case 25:
							num11 = re2;
							num14 = im2;
							num10 = re;
							num15 = im;
							num = (short)49741842;
							num7 = (int)((IntPtr)num);
							continue;
						case 26:
							if (num16 < -1.0)
							{
								num = (short)1746862088;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_6D3;
						case 28:
							if (num16 > 1.0)
							{
								num = (short)764280867;
								num7 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1800142874;
							num7 = (int)((IntPtr)num);
							continue;
						case 29:
							num = (short)1813446657;
							if (num == 0)
							{
							}
							num10 = re3;
							num15 = im3;
							num12 = re2;
							num13 = im2;
							num = (short)1645740032;
							num7 = (int)((IntPtr)num);
							continue;
						case 30:
							num2 = 0.0;
							num = (short)524615699;
							num7 = (int)((IntPtr)num);
							continue;
						case 31:
							if (num3 < 0.002)
							{
								num = (short)251199517;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_187;
						case 32:
							num6++;
							num = (short)1722155029;
							num7 = (int)((IntPtr)num);
							continue;
						case 33:
							if (num4 < 0.002)
							{
								num = (short)38731801;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_115;
						case 34:
							if (Math.Abs(value) > 1.0)
							{
								num = (short)782237701;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_A6;
						case 35:
							num16 = 1.0;
							num = (short)1955463175;
							num7 = (int)((IntPtr)num);
							continue;
						case 36:
							if (num4 < 0.002)
							{
								num = (short)439943183;
								num7 = (int)((IntPtr)num);
								continue;
							}
							goto IL_45;
						}
						break;
						IL_45:
						num = (short)1691353101;
						num7 = (int)((IntPtr)num);
						continue;
						IL_A6:
						num11 = re - num2;
						num10 = re2 - num2;
						num20 = Math.Sqrt(num11 * num11 + im * im);
						num17 = Math.Atan2(im, num11);
						num18 = Math.Atan2(im2, num10);
						num = (short)2113470473;
						num7 = (int)((IntPtr)num);
						continue;
						IL_115:
						num8 = (num15 - num14) / (num10 - num11);
						num9 = (num13 - num15) / (num12 - num10);
						num = (short)924647430;
						num7 = (int)((IntPtr)num);
						continue;
						IL_187:
						num = (short)468320289;
						num7 = (int)((IntPtr)num);
						continue;
						IL_2BD:
						num2 = 0.0;
						num = (short)1199308801;
						num7 = (int)((IntPtr)num);
						continue;
						IL_329:
						num = (short)732102692;
						num7 = (int)((IntPtr)num);
						continue;
						IL_340:
						num = (short)1010892823;
						num7 = (int)((IntPtr)num);
					}
				}
			}
			IL_6D3:
			return num16 / 2.0;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000BBD08 File Offset: 0x000B9F08
		public static double ExtrapolateDCValue(DCExtrapolationMethod dcMethod, bool isReflection, double[] freqs, ComplexDataArray sData)
		{
			short num = (short)1665204229;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)248018900;
				short num3 = num;
				num = (short)250312660;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_1A2;
				}
				num = (short)1550188544;
				if (num == 0)
				{
				}
				num = (short)2082013185;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					if (sData != null)
					{
						num = (short)754647047;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A2;
				case 1:
					if (freqs.Length != 0)
					{
						num = (short)284164102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A2;
				case 2:
					if (sData.Length > 0)
					{
						num = (short)1480327172;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A2;
				case 3:
					num = (short)1635188736;
					num = (short)1303707648;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_18B;
				case 6:
					num = (short)713228297;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)653524994;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)1478885377;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (Math.Abs(freqs[0]) <= 5E-324)
					{
						num = (short)892600323;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A2;
				}
				if (freqs == null)
				{
					goto IL_1A2;
				}
				num = (short)1621884936;
				num2 = (int)((IntPtr)num);
			}
			IL_18B:
			return sData[0].Mag() / 2.0;
			IL_1A2:
			Math.Abs(freqs[0]);
			Math.Abs(freqs[1] - freqs[0]);
			return TDMath.smethod_5(freqs, sData);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000BBED4 File Offset: 0x000BA0D4
		public static int GetAutoStartnStop(TimeSetup setup, double[] freqs, ComplexDataArray thruData)
		{
			double num3;
			double num4;
			for (;;)
			{
				IL_00:
				short num = (short)1644822528;
				switch (num)
				{
				default:
					num = (short)1524432896;
					for (;;)
					{
						bool isReflection = setup.IsReflection;
						double num2 = 0.0;
						num3 = 0.0;
						num4 = 0.0;
						int num5 = freqs.Length;
						double num6 = freqs[1] - freqs[0];
						double num7 = freqs[0];
						double num8 = 1.0 / (num6 * 1000000.0) * 1000000000.0 * 0.5;
						double num9 = freqs[num5 - 1];
						setup.Start = 0.0;
						setup.Stop = num8;
						ComplexDataArray riData = null;
						num = (short)400424980;
						int num10 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num10)
							{
							case 0:
								num = (short)1829765121;
								if (num != 0)
								{
									goto IL_7D;
								}
								goto IL_7D;
							case 1:
								if (num2 < 0.01)
								{
									num = (short)853803021;
									num10 = (int)((IntPtr)num);
									continue;
								}
								goto IL_4C6;
							case 2:
							case 4:
							case 12:
								goto IL_14A;
							case 3:
							{
								if (num7 < 25.0)
								{
									double num11;
									num4 = num8 - 6.0 * num11;
									num = (short)1919418380;
									num10 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1338967467;
								short num12 = num;
								num = (short)939263403;
								switch ((num12 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00;
								default:
									num = (short)36765696;
									if (num == 0)
									{
									}
									num = (short)1791426567;
									num10 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 5:
								if (!isReflection)
								{
									num = (short)676462601;
									num10 = (int)((IntPtr)num);
									continue;
								}
								num = (short)754581507;
								num10 = (int)((IntPtr)num);
								continue;
							case 6:
								num3 = 0.0;
								num4 = 4.0 * num2;
								num = (short)2140930069;
								num10 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								double num11;
								num4 = num8 - 3.0 * num11;
								num = (short)104792066;
								num10 = (int)((IntPtr)num);
								continue;
							}
							case 8:
								return -1;
							case 9:
								num4 = num8;
								num = (short)28180484;
								num10 = (int)((IntPtr)num);
								continue;
							case 10:
							case 18:
								num = (short)637009934;
								num10 = (int)((IntPtr)num);
								continue;
							case 11:
							{
								double[] data;
								int num13 = UtilityGroup.maxIndex(data);
								double[] array;
								num2 = array[num13];
								double num11 = 720.0 / num9;
								num = (short)486080529;
								num10 = (int)((IntPtr)num);
								continue;
							}
							case 13:
								num3 = 0.0;
								num4 = num8;
								num = (short)2125987862;
								num10 = (int)((IntPtr)num);
								continue;
							case 14:
							{
								double[] array;
								int num14;
								if (num14 >= array.Length)
								{
									num = (short)1643905035;
									num10 = (int)((IntPtr)num);
									continue;
								}
								array[num14] /= setup.CmPerNs;
								num14++;
								num = (short)70909962;
								num10 = (int)((IntPtr)num);
								continue;
							}
							case 15:
							{
								if (num7 >= 25.0)
								{
									num = (short)597622808;
									num10 = (int)((IntPtr)num);
									continue;
								}
								double num11;
								num3 = -6.0 * num11;
								num4 = 4.0 * num2;
								num = (short)1539506176;
								num10 = (int)((IntPtr)num);
								continue;
							}
							case 16:
								if (num4 - num3 > num8)
								{
									num = (short)237502487;
									num10 = (int)((IntPtr)num);
									continue;
								}
								goto IL_14A;
							case 17:
								if (!isReflection)
								{
									num = (short)307101702;
									num10 = (int)((IntPtr)num);
									continue;
								}
								num = (short)234291215;
								num10 = (int)((IntPtr)num);
								continue;
							case 19:
							case 21:
								goto IL_7D;
							case 20:
							{
								if (TDMath.CalculateLowPassImpulseTime(setup, freqs, thruData, out riData, false) != 0)
								{
									num = (short)756678664;
									num10 = (int)((IntPtr)num);
									continue;
								}
								double[] array = UtilityGroup.real(riData);
								double[] data = UtilityGroup.imag(riData);
								int num14 = 0;
								num = (short)398327826;
								num10 = (int)((IntPtr)num);
								continue;
							}
							case 22:
								goto IL_4C6;
							case 23:
								num = (short)2062417925;
								num10 = (int)((IntPtr)num);
								continue;
							case 24:
							{
								double num11;
								num3 = -6.0 * num11;
								num4 = 4.0 * num2 + num2 / 2.0;
								num = (short)1595998227;
								num10 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_7D:
							num = (short)1858863120;
							num10 = (int)((IntPtr)num);
							continue;
							IL_14A:
							num = (short)753532929;
							num10 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
			return -1;
			IL_4C6:
			setup.Start = num3;
			setup.Stop = num4;
			return 0;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000BC3B8 File Offset: 0x000BA5B8
		public static double GetThruLength(string thruPath, double[] freqs, ComplexDataArray spars, bool bBandPass = false)
		{
			short num = (short)1962016768;
			switch (num)
			{
			}
			ComplexDataArray complexDataArray;
			for (;;)
			{
				TimeSetup timeSetup = new TimeSetup(thruPath);
				double num2 = freqs[1] - freqs[0];
				num = (short)2949122;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1593977275;
					short num4 = num;
					num = (short)234301883;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1A5;
					}
					num = (short)1782841344;
					if (num == 0)
					{
					}
					switch (num3)
					{
					case 0:
						num = (short)458752000;
						if (TDMath.CalculateImpulseTime(timeSetup, freqs, spars, out complexDataArray, true) != 0)
						{
							num = (short)3407876;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A5;
					case 1:
						if (bBandPass)
						{
							num = (short)1904934918;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 2:
						num = (short)1155334145;
						if (num == 0)
						{
						}
						if (num2 < 1E-15)
						{
							num = (short)1966669829;
							num3 = (int)((IntPtr)num);
							continue;
						}
						timeSetup.Start = -0.2;
						timeSetup.Stop = 1000.0 / num2;
						num = (short)1320026113;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_109;
					case 4:
						goto IL_191;
					case 5:
						goto IL_19B;
					case 6:
						timeSetup.WindowMode = TimeDomainWindowMode.BandPass;
						num = (short)1809973251;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_109:
					complexDataArray = null;
					num = (short)330629120;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_191:
			return -1.0;
			IL_19B:
			return -1.0;
			IL_1A5:
			double[] real = complexDataArray.Real;
			int num5 = UtilityGroup.maxIndex(complexDataArray.Imag);
			return real[num5];
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000BC580 File Offset: 0x000BA780
		private static void smethod_6(ref double[] double_5, ref double[] double_6, int int_0, int int_1, double double_7, ref double[] double_8, ref double[] double_9, double double_10, double double_11)
		{
			short num = (short)1182793728;
			switch (num)
			{
			}
			double num6;
			double num7;
			double double_12;
			double double_13;
			double num10;
			double num11;
			double num12;
			double num13;
			for (;;)
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = (int)Math.Pow(2.0, (double)((int)(Math.Log10((double)(int_0 + int_1)) / Math.Log10(2.0) + 1.0)));
				int quot = TDMath.smethod_0(num4, 2).quot;
				int quot2 = TDMath.smethod_0(int_0 - int_1, 2).quot;
				int num5 = quot2 + 1;
				num6 = (double)((int)((double)quot2 - double_10));
				num7 = -6.283185307179586 * double_7 / double_11;
				double_12 = Math.Cos(num7);
				double_13 = Math.Sin(num7);
				Math.Cos(num7 / 2.0);
				Math.Sin(num7 / 2.0);
				double double_14 = Math.Cos(-1.0 * num7);
				double double_15 = Math.Sin(-1.0 * num7);
				double num8 = Math.Cos(-1.0 * num7 / 2.0);
				double num9 = Math.Sin(-1.0 * num7 / 2.0);
				num10 = num8;
				num11 = num9;
				num12 = 1.0;
				num13 = 0.0;
				TDMath.smethod_7(ref double_8, ref double_9, ref num10, ref num11, ref num12, ref num13, double_14, double_15, num4);
				TDMath.smethod_9(0, num4, ref double_8, ref double_9);
				double num14 = 1.0;
				double num15 = 0.0;
				double num16 = (double)(num5 * num5) / 2.0;
				double num17 = Math.Cos(num7 * num16);
				double num18 = Math.Sin(num7 * num16);
				double num19 = Math.Cos(num7 * (0.5 - (double)num5));
				double num20 = Math.Sin(num7 * (0.5 - (double)num5));
				num12 = num14 * num17 + num15 * num18;
				num13 = num14 * num18 - num15 * num17;
				num10 = num19;
				num11 = num20;
				TDMath.smethod_8(ref double_5, ref double_6, ref num10, ref num11, ref num12, ref num13, double_12, double_13, int_0);
				int num21 = int_0 + 1;
				num = (short)640548890;
				int num22 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num22)
					{
					case 0:
						if (quot2 > 0)
						{
							num = (short)1764556830;
							num22 = (int)((IntPtr)num);
							continue;
						}
						num21 = 0;
						num = (short)1343553552;
						num22 = (int)((IntPtr)num);
						continue;
					case 1:
						num3 += num4;
						num = (short)117768207;
						num22 = (int)((IntPtr)num);
						continue;
					case 2:
						TDMath.smethod_9(0, num4, ref double_5, ref double_6);
						num21 = 0;
						num = (short)30146580;
						num22 = (int)((IntPtr)num);
						continue;
					case 3:
						if (num3 < 1)
						{
							num = (short)1662713857;
							num22 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20C;
					case 4:
						num2 = num4 - num21;
						num = (short)899350557;
						num22 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_43;
					case 6:
						if (num21 >= num4)
						{
							num = (short)805437448;
							num22 = (int)((IntPtr)num);
							continue;
						}
						num = (short)749731857;
						num22 = (int)((IntPtr)num);
						continue;
					case 7:
						if (num21 >= int_1)
						{
							num = (short)1029636109;
							num22 = (int)((IntPtr)num);
							continue;
						}
						num2 = int_1 + 1 - num21;
						num3 = num2 + quot2;
						num = (short)1062928387;
						num22 = (int)((IntPtr)num);
						continue;
					case 8:
						TDMath.smethod_9(1, num4, ref double_5, ref double_6);
						num = (short)1808924682;
						num22 = (int)((IntPtr)num);
						continue;
					case 9:
						if (num2 > num4)
						{
							num = (short)458620950;
							num22 = (int)((IntPtr)num);
							continue;
						}
						goto IL_153;
					case 10:
						if (quot2 != 0)
						{
							num = (short)2126118939;
							num22 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69B;
					case 11:
					case 13:
						goto IL_69B;
					case 12:
						if (num21 >= num4)
						{
							num = (short)943980546;
							num22 = (int)((IntPtr)num);
							continue;
						}
						double_5[num21] = 0.0;
						double_6[num21] = 0.0;
						num21++;
						num = (short)82640921;
						num22 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)1607073803;
						num22 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_20C;
					case 16:
					case 18:
						num = (short)1204944903;
						num22 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						if (num21 > quot)
						{
							num = (short)148963332;
							num22 = (int)((IntPtr)num);
							continue;
						}
						num2 = num21;
						num = (short)1113350217;
						short num23 = num;
						num = (short)1114464329;
						switch ((num23 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_153;
						default:
							num = (short)145686528;
							if (num == 0)
							{
							}
							num = (short)982646789;
							num22 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 19:
						goto IL_153;
					case 20:
						goto IL_A5;
					case 21:
						if (num21 >= int_1)
						{
							num = (short)763166734;
							num22 = (int)((IntPtr)num);
							continue;
						}
						num2 = num21 + quot2;
						num = (short)263323657;
						num22 = (int)((IntPtr)num);
						continue;
					case 22:
						num2 -= num4;
						num = (short)720830483;
						num22 = (int)((IntPtr)num);
						continue;
					case 23:
					case 24:
						num = (short)1758593045;
						num22 = (int)((IntPtr)num);
						continue;
					case 25:
					case 26:
						num = (short)1656750092;
						num22 = (int)((IntPtr)num);
						continue;
					case 27:
						num = (short)220266496;
						num22 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)951582721;
						if (num == 0)
						{
							goto IL_A5;
						}
						goto IL_A5;
					case 29:
						num = (short)1138819072;
						goto IL_43;
					case 30:
						num21 = 0;
						num = (short)1702232088;
						num22 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_43:
					double num24 = double_5[num21] * double_8[num2] - double_6[num21] * double_9[num2];
					double_6[num21] = double_5[num21] * double_9[num2] + double_6[num21] * double_8[num2];
					double_5[num21] = num24;
					num21++;
					num = (short)1942749212;
					num22 = (int)((IntPtr)num);
					continue;
					IL_A5:
					num = (short)243859462;
					num22 = (int)((IntPtr)num);
					continue;
					IL_153:
					double_5[num21] = double_5[num2];
					double_6[num21] = double_6[num2];
					num21++;
					num = (short)131072023;
					num22 = (int)((IntPtr)num);
					continue;
					IL_20C:
					double_5[num2] = double_5[num3];
					double_6[num2] = double_6[num3];
					num21++;
					num = (short)1767833618;
					num22 = (int)((IntPtr)num);
				}
			}
			IL_69B:
			double num25 = 1.0;
			double num26 = (double)1f;
			double num27 = num25 * Math.Cos(num7 * (0.5 - num6));
			double num28 = num25 * Math.Sin(num7 * (0.5 - num6));
			double num29 = (double)1f * Math.Cos(num7 * (num6 - 0.5));
			double num30 = num26 * Math.Sin(num7 * (num6 - 0.5));
			num10 = num29;
			num11 = num30;
			num12 = num27;
			num13 = num28;
			TDMath.smethod_8(ref double_5, ref double_6, ref num10, ref num11, ref num12, ref num13, double_12, double_13, int_1);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000BCCE0 File Offset: 0x000BAEE0
		private static void smethod_7(ref double[] double_5, ref double[] double_6, ref double double_7, ref double double_8, ref double double_9, ref double double_10, double double_11, double double_12, int int_0)
		{
			short num = (short)343932928;
			num = (short)2046885888;
			switch (num)
			{
			}
			for (;;)
			{
				double_5[0] = 1.0;
				double_6[0] = 0.0;
				int num2 = TDMath.smethod_0(int_0, 2).quot + 1;
				int num3 = 1;
				num = (short)1768292355;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 3:
						num = (short)1558511617;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)1982595073;
						if (num == 0)
						{
						}
						if (num3 >= num2)
						{
							num = (short)48496642;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = double_9 * double_7 - double_10 * double_8;
						double_10 = double_9 * double_8 + double_10 * double_7;
						double_9 = num5;
						num5 = double_7 * double_11 - double_8 * double_12;
						double_8 = double_7 * double_12 + double_8 * double_11;
						double_7 = num5;
						double_5[num3] = double_9;
						double_6[num3] = double_10;
						int num6 = int_0 - num3;
						double_5[num6] = double_5[num3];
						double_6[num6] = double_6[num3];
						num3++;
						num = (short)684589056;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_13E;
					}
					break;
				}
			}
			for (;;)
			{
				IL_13E:
				num = (short)1012683176;
				short num7 = num;
				num = (short)1102795176;
				switch ((num7 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_16F;
				}
			}
			IL_16F:
			num = (short)1620049920;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000BCE70 File Offset: 0x000BB070
		private static void smethod_8(ref double[] double_5, ref double[] double_6, ref double double_7, ref double double_8, ref double double_9, ref double double_10, double double_11, double double_12, int int_0)
		{
			short num = (short)804519936;
			for (;;)
			{
				int num2 = 0;
				num = (short)2121465859;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1010887564;
					short num4 = num;
					num = (short)384232332;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_148;
					}
					num = (short)297992192;
					if (num == 0)
					{
					}
					switch (num3)
					{
					case 0:
					case 3:
						num = (short)2110128129;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (num2 > int_0)
						{
							num = (short)1811283970;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num5 = double_9 * double_7 - double_10 * double_8;
						double_10 = double_9 * double_8 + double_10 * double_7;
						double_9 = num5;
						num5 = double_7 * double_11 - double_8 * double_12;
						double_8 = double_7 * double_12 + double_8 * double_11;
						double_7 = num5;
						double num6 = double_5[num2] * double_9 - double_6[num2] * double_10;
						double_6[num2] = double_5[num2] * double_10 + double_6[num2] * double_9;
						double_5[num2] = num6;
						num2++;
						num = (short)1762721792;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_148;
					}
					break;
				}
			}
			IL_148:
			num = (short)2120089601;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000BCFD8 File Offset: 0x000BB1D8
		private static void smethod_9(int int_0, int int_1, ref double[] double_5, ref double[] double_6)
		{
			short num = (short)500105216;
			switch (num)
			{
			}
			for (;;)
			{
				num = (short)954335232;
				long num2 = 0L;
				long num3 = 0L;
				int num4 = 0;
				int num5 = 0;
				double num6 = 1.0 / Math.Sqrt(2.0);
				int num7 = (int)(Math.Log10((double)int_1) / Math.Log10(2.0));
				int num8 = (int)Math.Pow(2.0, (double)num7);
				int num9 = num7;
				num = (short)1910833171;
				int num10 = (int)((IntPtr)num);
				for (;;)
				{
					int num11;
					char[] array;
					switch (num10)
					{
					case 0:
						goto IL_8D;
					case 1:
						if (num11 >= num9)
						{
							num = (short)861011983;
							num10 = (int)((IntPtr)num);
							continue;
						}
						array[num11] = '0';
						num11++;
						num = (short)1725038621;
						num10 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_307;
					case 3:
						checked
						{
							double num12 = double_5[(int)((IntPtr)num2)];
							double_5[(int)((IntPtr)num2)] = double_5[(int)((IntPtr)num3)];
							double_5[(int)((IntPtr)num3)] = num12;
							double num13 = double_6[(int)((IntPtr)num2)];
							double_6[(int)((IntPtr)num2)] = double_6[(int)((IntPtr)num3)];
							double_6[(int)((IntPtr)num3)] = num13;
							num = (short)388497425;
						}
						num10 = (int)((IntPtr)num);
						continue;
					case 4:
						if (num2 >= (long)int_1)
						{
							num = (short)1612906501;
							num10 = (int)((IntPtr)num);
							continue;
						}
						checked
						{
							double_5[(int)((IntPtr)num2)] = double_5[(int)((IntPtr)num2)] / (double)int_1;
							double_6[(int)((IntPtr)num2)] = double_6[(int)((IntPtr)num2)] / (double)int_1;
						}
						num2 += 1L;
						num = (short)37158948;
						num10 = (int)((IntPtr)num);
						continue;
					case 5:
						return;
					case 6:
					{
						if (num3 >= (long)num8)
						{
							num = (short)199819280;
							num10 = (int)((IntPtr)num);
							continue;
						}
						string text = Convert.ToString(num3, 2);
						char[] array2 = text.ToCharArray();
						Array.Reverse(array2);
						text = new string(array2);
						string text2;
						text += text2.Substring(text.Length);
						num2 = Convert.ToInt64(text, 2);
						num = (short)88145927;
						num10 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (num2 < num3)
						{
							num = (short)1821769731;
							num10 = (int)((IntPtr)num);
							continue;
						}
						goto IL_368;
					case 8:
					case 34:
						num = (short)537264134;
						num10 = (int)((IntPtr)num);
						continue;
					case 9:
						if (num2 >= (long)int_1)
						{
							num = (short)1550123021;
							num10 = (int)((IntPtr)num);
							continue;
						}
						double_6[(int)(checked((IntPtr)num2))] = -double_6[(int)(checked((IntPtr)num2))];
						num2 += 1L;
						num = (short)783745045;
						num10 = (int)((IntPtr)num);
						continue;
					case 10:
					case 12:
						num = (short)1800339484;
						num10 = (int)((IntPtr)num);
						continue;
					case 11:
					case 36:
						num = (short)1796800516;
						num10 = (int)((IntPtr)num);
						continue;
					case 13:
						return;
					case 14:
						num2 = 0L;
						num = (short)1928855562;
						num10 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						string text2 = new string(array);
						num3 = 0L;
						num = (short)782368776;
						num10 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_2D6;
					case 17:
						goto IL_368;
					case 18:
						if (int_0 == 0)
						{
							num = (short)811139099;
							num10 = (int)((IntPtr)num);
							continue;
						}
						num2 = 0L;
						num = (short)1314062347;
						num10 = (int)((IntPtr)num);
						continue;
					case 19:
						if (int_0 == 0)
						{
							num = (short)1388314638;
							num10 = (int)((IntPtr)num);
							continue;
						}
						goto IL_307;
					case 20:
					case 29:
						num = (short)490274817;
						num10 = (int)((IntPtr)num);
						continue;
					case 21:
					case 31:
						num = (short)598540289;
						if (num == 0)
						{
						}
						num = (short)1504903177;
						num10 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						num = (short)552878656;
						short num14 = num;
						num = (short)1081950784;
						switch ((num14 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2D6;
						default:
							num = (short)968622080;
							if (num != 0)
							{
								goto IL_E0;
							}
							goto IL_E0;
						}
						break;
					}
					case 23:
						goto IL_269;
					case 24:
						if (num2 > 0L)
						{
							num = (short)237764645;
							num10 = (int)((IntPtr)num);
							continue;
						}
						goto IL_269;
					case 25:
						TDMath.smethod_11(int_1, ref double_5, ref double_6);
						num = (short)276299798;
						num10 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						if (num4 > num5)
						{
							num = (short)1558315008;
							num10 = (int)((IntPtr)num);
							continue;
						}
						int num15 = (int)Math.Pow(2.0, (double)(num9 - 3 * num4));
						int int_2 = 8 * num15;
						TDMath.smethod_10(num15, int_1, int_2, ref double_5, ref double_6);
						num4++;
						num = (short)981925918;
						num10 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						num2 = 0L;
						num = (short)795213855;
						num10 = (int)((IntPtr)num);
						continue;
					case 28:
						if (num2 >= (long)int_1)
						{
							num = (short)637272066;
							num10 = (int)((IntPtr)num);
							continue;
						}
						double_6[(int)(checked((IntPtr)num2))] *= -1.0;
						num2 += 1L;
						num = (short)1254424588;
						num10 = (int)((IntPtr)num);
						continue;
					case 30:
					case 32:
						num = (short)1148190746;
						num10 = (int)((IntPtr)num);
						continue;
					case 33:
						if (num2 == 0L)
						{
							num = (short)1843789849;
							num10 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E0;
					case 35:
						if (num5 > 0)
						{
							num = (short)1919025190;
							num10 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8D;
					case 37:
						TDMath.smethod_12(int_1, ref double_5, ref double_6);
						num = (short)839581719;
						num10 = (int)((IntPtr)num);
						continue;
					case 38:
						num4 = 1;
						num = (short)1828388896;
						num10 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_8D:
					num2 = (long)(num9 - 3 * num5 - 1);
					num = (short)413270049;
					num10 = (int)((IntPtr)num);
					continue;
					IL_E0:
					num = (short)2047737880;
					num10 = (int)((IntPtr)num);
					continue;
					IL_269:
					array = new char[num9];
					num11 = 0;
					num = (short)255524884;
					num10 = (int)((IntPtr)num);
					continue;
					IL_2D6:
					num = (short)1665466386;
					num10 = (int)((IntPtr)num);
					continue;
					IL_307:
					num5 = TDMath.smethod_0(num9, 3).quot;
					num = (short)1018495011;
					num10 = (int)((IntPtr)num);
					continue;
					IL_368:
					num3 += 1L;
					num = (short)1901199394;
					num10 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000BD6D4 File Offset: 0x000BB8D4
		private static void smethod_10(int int_0, int int_1, int int_2, ref double[] double_5, ref double[] double_6)
		{
			short num = (short)1071644672;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				double num17 = 0.0;
				double num18 = 0.0;
				double num19 = 0.0;
				double num20 = 0.0;
				double num21 = 0.0;
				double num22 = 0.0;
				double num23 = 0.0;
				double num24 = 0.0;
				double num25 = 0.0;
				double num26 = 0.0;
				double num27 = 0.0;
				double num28 = 0.0;
				double num29 = 0.0;
				double num30 = 0.0;
				double num31 = 0.0;
				double num32 = 0.0;
				double num33 = 0.0;
				double num34 = 0.0;
				double num35 = 0.0;
				double num36 = 0.0;
				double num37 = 0.0;
				double num38 = 0.0;
				double num39 = 0.0;
				double num40 = 6.283185307179586;
				double num41 = 1.0 / Math.Sqrt(2.0);
				double num42 = num40 / (double)int_2;
				int num43 = 1;
				num = (short)1675952131;
				int num44 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1875443713;
					if (num != 0)
					{
					}
					switch (num44)
					{
					case 0:
					{
						if (num2 >= int_1)
						{
							num = (short)2032926731;
							num44 = (int)((IntPtr)num);
							continue;
						}
						num3 = num2 + int_0;
						num4 = num3 + int_0;
						num5 = num4 + int_0;
						num6 = num5 + int_0;
						num7 = num6 + int_0;
						num8 = num7 + int_0;
						num9 = num8 + int_0;
						double num45 = double_5[num2] + double_5[num6];
						double num46 = double_6[num2] + double_6[num6];
						double num47 = double_5[num3] + double_5[num7];
						double num48 = double_6[num3] + double_6[num7];
						double num49 = double_5[num4] + double_5[num8];
						double num50 = double_6[num4] + double_6[num8];
						double num51 = double_5[num5] + double_5[num9];
						double num52 = double_6[num5] + double_6[num9];
						double num53 = double_5[num2] - double_5[num6];
						double num54 = double_6[num2] - double_6[num6];
						double num55 = double_5[num3] - double_5[num7];
						double num56 = double_6[num3] - double_6[num7];
						double num57 = double_5[num4] - double_5[num8];
						double num58 = double_6[num4] - double_6[num8];
						double num59 = double_5[num5] - double_5[num9];
						double num60 = double_6[num5] - double_6[num9];
						num24 = num45 + num49;
						num32 = num46 + num50;
						num25 = num47 + num51;
						num33 = num48 + num52;
						num26 = num45 - num49;
						num34 = num46 - num50;
						num27 = num47 - num51;
						num35 = num48 - num52;
						num28 = num53 - num58;
						num36 = num54 + num57;
						num29 = num55 - num60;
						num37 = num56 + num59;
						num30 = num53 + num58;
						num38 = num54 - num57;
						num31 = num55 + num60;
						num39 = num56 - num59;
						double_5[num2] = num24 + num25;
						double_6[num2] = num32 + num33;
						num = (short)1955856390;
						num44 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						double_5[num3] = num13 * (num24 - num25) - num20 * (num32 - num33);
						double_6[num3] = num13 * (num32 - num33) + num20 * (num24 - num25);
						double_5[num4] = num11 * (num26 - num35) - num18 * (num34 + num27);
						double_6[num4] = num11 * (num34 + num27) + num18 * (num26 - num35);
						double_5[num5] = num15 * (num26 + num35) - num22 * (num34 - num27);
						double_6[num5] = num15 * (num34 - num27) + num22 * (num26 + num35);
						double num61 = num41 * (num29 - num37);
						double num62 = num41 * (num29 + num37);
						double_5[num6] = num10 * (num28 + num61) - num17 * (num36 + num62);
						double_6[num6] = num10 * (num36 + num62) + num17 * (num28 + num61);
						double_5[num7] = num14 * (num28 - num61) - num21 * (num36 - num62);
						double_6[num7] = num14 * (num36 - num62) + num21 * (num28 - num61);
						num61 = -num41 * (num31 + num39);
						num62 = num41 * (num31 - num39);
						double_5[num8] = num12 * (num30 + num61) - num19 * (num38 + num62);
						double_6[num8] = num12 * (num38 + num62) + num19 * (num30 + num61);
						double_5[num9] = num16 * (num30 - num61) - num23 * (num38 - num62);
						double_6[num9] = num16 * (num38 - num62) + num23 * (num30 - num61);
						num = (short)1540161544;
						num44 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return;
					case 3:
					case 10:
						num = (short)113573892;
						num44 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (num43 > int_0)
						{
							num = (short)1201733634;
							num44 = (int)((IntPtr)num);
							continue;
						}
						double num63 = (double)(num43 - 1) * num42;
						num10 = Math.Cos(num63);
						num17 = Math.Sin(num63);
						num11 = num10 * num10 - num17 * num17;
						num18 = num10 * num17 + num10 * num17;
						num12 = num10 * num11 - num17 * num18;
						num19 = num11 * num17 + num18 * num10;
						num13 = num11 * num11 - num18 * num18;
						num20 = num11 * num18 + num11 * num18;
						num14 = num11 * num12 - num18 * num19;
						num21 = num12 * num18 + num19 * num11;
						num15 = num12 * num12 - num19 * num19;
						num22 = num12 * num19 + num12 * num19;
						num16 = num12 * num13 - num19 * num20;
						num23 = num13 * num19 + num20 * num12;
						num2 = num43 - 1;
						num = (short)981925895;
						num44 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						num = (short)163446784;
						goto IL_55D;
					case 6:
					{
						if (num43 > 1)
						{
							num = (short)781516801;
							num44 = (int)((IntPtr)num);
							continue;
						}
						double_5[num3] = num24 - num25;
						double_6[num3] = num32 - num33;
						double_5[num4] = num26 - num35;
						double_6[num4] = num34 + num27;
						double_5[num5] = num26 + num35;
						double_6[num5] = num34 - num27;
						double num61 = num41 * (num29 - num37);
						double num62 = num41 * (num29 + num37);
						double_5[num6] = num28 + num61;
						double_6[num6] = num36 + num62;
						double_5[num7] = num28 - num61;
						double_6[num7] = num36 - num62;
						num61 = -num41 * (num31 + num39);
						num62 = num41 * (num31 - num39);
						double_5[num8] = num30 + num61;
						double_6[num8] = num38 + num62;
						double_5[num9] = num30 - num61;
						double_6[num9] = num38 - num62;
						num = (short)616759305;
						num44 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_55D;
					case 8:
					case 9:
					{
						num2 += int_2;
						num = (short)1572859679;
						short num64 = num;
						num = (short)1870524191;
						switch ((num64 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5E2;
						default:
							num = (short)757137408;
							if (num == 0)
							{
							}
							num = (short)633864197;
							num44 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
						goto IL_5E2;
					}
					break;
					IL_55D:
					num = (short)2106851328;
					num44 = (int)((IntPtr)num);
					continue;
					IL_5E2:
					num43++;
					num = (short)156303370;
					num44 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000BDF50 File Offset: 0x000BC150
		private static void smethod_11(int int_0, ref double[] double_5, ref double[] double_6)
		{
			short num = (short)1953300480;
			num = (short)670367744;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				num = (short)807600131;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)80543745;
						if (num != 0)
						{
							goto IL_2A;
						}
						goto IL_2A;
					case 1:
					{
						if (num2 >= int_0)
						{
							num = (short)1361772546;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num4 = num2 + 1;
						double num5 = double_5[num2] + double_5[num4];
						double num6 = double_6[num2] + double_6[num4];
						double_5[num4] = double_5[num2] - double_5[num4];
						double_6[num4] = double_6[num2] - double_6[num4];
						double_5[num2] = num5;
						double_6[num2] = num6;
						num2 += 2;
						num = (short)1903820800;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_10B;
					case 3:
						goto IL_2A;
					}
					break;
					IL_2A:
					num = (short)1625292801;
					num3 = (int)((IntPtr)num);
				}
			}
			for (;;)
			{
				IL_10B:
				num = (short)1469814353;
				short num7 = num;
				num = (short)1275237969;
				switch ((num7 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_13C;
				}
			}
			IL_13C:
			num = (short)257294336;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000BE0AC File Offset: 0x000BC2AC
		private static void smethod_12(int int_0, ref double[] double_5, ref double[] double_6)
		{
			short num = (short)654573568;
			num = (short)388694016;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 0;
				num = (short)1786773507;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 3:
						num = (short)1152057345;
						if (num == 0)
						{
						}
						num = (short)1108213761;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (num2 >= int_0)
						{
							num = (short)456392706;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num4 = num2 + 1;
						int num5 = num4 + 1;
						int num6 = num5 + 1;
						double num7 = double_5[num2] + double_5[num5];
						double num8 = double_6[num2] + double_6[num5];
						double num9 = double_5[num2] - double_5[num5];
						double num10 = double_6[num2] - double_6[num5];
						double num11 = double_5[num4] + double_5[num6];
						double num12 = double_6[num4] + double_6[num6];
						double num13 = double_5[num4] - double_5[num6];
						double num14 = double_6[num4] - double_6[num6];
						double_5[num2] = num7 + num11;
						double_6[num2] = num8 + num12;
						double_5[num4] = num7 - num11;
						double_6[num4] = num8 - num12;
						double_5[num5] = num9 - num14;
						double_6[num5] = num10 + num13;
						double_5[num6] = num9 + num14;
						double_6[num6] = num10 - num13;
						num2 += 4;
						num = (short)1069613056;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_1BF;
					}
					break;
				}
			}
			for (;;)
			{
				IL_1BF:
				num = (short)1663172406;
				short num15 = num;
				num = (short)758251318;
				switch ((num15 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_1F0;
				}
			}
			IL_1F0:
			num = (short)135856128;
			if (num == 0)
			{
			}
		}

		// Token: 0x0400043D RID: 1085
		private const double double_0 = 3.141592653589793;

		// Token: 0x0400043E RID: 1086
		private const double double_1 = 29979250000.0;

		// Token: 0x0400043F RID: 1087
		private static TimeDomainWindowMode? nullable_0;

		// Token: 0x04000440 RID: 1088
		private static TimeDomainWindowType? nullable_1;

		// Token: 0x04000441 RID: 1089
		private static double[] double_2;

		// Token: 0x04000442 RID: 1090
		private static double double_3;

		// Token: 0x04000443 RID: 1091
		private static double[] double_4;

		// Token: 0x020000A0 RID: 160
		[ComVisible(false)]
		public struct div_t
		{
			// Token: 0x04000444 RID: 1092
			public int quot;

			// Token: 0x04000445 RID: 1093
			public int int_0;
		}
	}
}
