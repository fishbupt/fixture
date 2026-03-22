using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000030 RID: 48
	[ComVisible(false)]
	public static class OnePortCharGateStartStop
	{
		// Token: 0x06000409 RID: 1033 RVA: 0x00049BFC File Offset: 0x00047DFC
		public static double Get_Risetime(double[] freqsMHz, GateTransformModeOption transMode)
		{
			double result;
			short num2;
			for (;;)
			{
				double num = freqsMHz[freqsMHz.Length - 1];
				result = 980.0 / num;
				for (;;)
				{
					IL_B0:
					num2 = (short)675414017;
					int num3 = (int)((IntPtr)num2);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							num2 = (short)1592918017;
							if (num2 == 0)
							{
							}
							num2 = (short)735315533;
							short num4 = num2;
							num2 = (short)1303119437;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_B0;
							default:
								num2 = (short)770965504;
								if (num2 == 0)
								{
								}
								num = freqsMHz[freqsMHz.Length - 1] - freqsMHz[0];
								result = 1950.0 / num;
								num2 = (short)2075721730;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							break;
						}
						case 1:
							if (transMode == GateTransformModeOption.Bandpass)
							{
								num2 = (short)906493952;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							return result;
						case 2:
							goto IL_D9;
						}
						goto Block_2;
					}
				}
				Block_2:;
			}
			IL_D9:
			num2 = (short)1389166592;
			return result;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00049CEC File Offset: 0x00047EEC
		public static double Get_N_Risetime(double[] freqsMHz, GateTransformModeOption transMode)
		{
			short num = (short)1646657536;
			num = (short)1483210753;
			if (num == 0)
			{
			}
			num = (short)606071196;
			short num2 = num;
			num = (short)504752540;
			switch (num2 == num)
			{
			default:
			{
				num = (short)587268096;
				if (num == 0)
				{
				}
				double n = UserSettings.Instance.Tweaks.OnePortCharacterization.Gating.N;
				double num3 = OnePortCharGateStartStop.Get_Risetime(freqsMHz, transMode);
				return n * num3;
			}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00049D78 File Offset: 0x00047F78
		public static Tuple<double, double> Get_S11fix_Default(double[] freqsMHz, double fixLenNs, GateTransformModeOption transMode)
		{
			short num = (short)2044788736;
			switch (num)
			{
			}
			double num2;
			double num3;
			for (;;)
			{
				OnePortCharacterizationGating gating = UserSettings.Instance.Tweaks.OnePortCharacterization.Gating;
				num2 = -fixLenNs;
				num3 = fixLenNs;
				OnePortAfrGatingPositionMode mode = gating.Mode;
				num = (short)247332865;
				if (num != 0)
				{
				}
				num = (short)1364393990;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						num = (short)2131230723;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						double position;
						num3 = position;
						double num5 = 0.0;
						num2 = num5 - (num3 - num5);
						num = (short)476708873;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						double num6;
						if (fixLenNs > num6)
						{
							num = (short)755826700;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					}
					case 3:
					{
						double position;
						if (position <= 2.0 * fixLenNs)
						{
							num = (short)1188560897;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A5;
					}
					case 4:
						goto IL_191;
					case 5:
					{
						num = (short)1633489913;
						short num7 = num;
						num = (short)877007865;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_191;
						default:
						{
							num = (short)401473536;
							if (num == 0)
							{
							}
							double position;
							if (position >= fixLenNs)
							{
								num = (short)594608128;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2A5;
						}
						}
						break;
					}
					case 6:
						switch (mode)
						{
						case OnePortAfrGatingPositionMode.normal:
							goto IL_2A5;
						case OnePortAfrGatingPositionMode.minimum:
						{
							double num6 = OnePortCharGateStartStop.Get_N_Risetime(freqsMHz, transMode);
							num = (short)920518658;
							num4 = (int)((IntPtr)num);
							continue;
						}
						case OnePortAfrGatingPositionMode.custom:
						{
							double position = gating.Position1;
							num = (short)631046149;
							num4 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1897005060;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
					case 9:
					case 10:
						goto IL_2A5;
					case 8:
						num2 = -fixLenNs;
						num = (short)58851335;
						num4 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_84;
					case 12:
					{
						double num6;
						num3 = 2.0 * fixLenNs - num6;
						num = (short)1804795915;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						if (num2 > 0.0)
						{
							num = (short)1003225096;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A5;
					}
					break;
					IL_84:
					double num8 = 0.0;
					num2 = num8 - (num3 - num8);
					num = (short)1009254413;
					num4 = (int)((IntPtr)num);
					continue;
					IL_191:
					num = (short)620101632;
					num = (short)1171324938;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_2A5:
			return new Tuple<double, double>(num2, num3);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0004A034 File Offset: 0x00048234
		public static Tuple<double, double> Get_S21fix_Default(double[] freqsMHz, double fixLenNs, GateTransformModeOption transMode)
		{
			short num = (short)635043840;
			switch (num)
			{
			}
			double item;
			double item2;
			for (;;)
			{
				OnePortCharacterizationGating gating = UserSettings.Instance.Tweaks.OnePortCharacterization.Gating;
				item = fixLenNs;
				item2 = fixLenNs * 3.0;
				OnePortAfrGatingPositionMode mode = gating.Mode;
				num = (short)1112342534;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						double position;
						item2 = 2.0 * fixLenNs + (2.0 * fixLenNs - position);
						num = (short)1879113729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					case 3:
					case 10:
					case 11:
						goto IL_2B2;
					case 2:
					{
						double position;
						item = position;
						double position2 = gating.Position2;
						num = (short)835256325;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)1344798720;
						num = (short)365625347;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						num = (short)734490857;
						short num3 = num;
						num = (short)1056534761;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2B2;
						default:
						{
							num = (short)935198720;
							if (num == 0)
							{
							}
							double position2;
							if (position2 <= 2.0 * fixLenNs)
							{
								num = (short)1328807936;
								num2 = (int)((IntPtr)num);
								continue;
							}
							item2 = position2;
							num = (short)310771722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 6:
						switch (mode)
						{
						case OnePortAfrGatingPositionMode.normal:
							goto IL_2B2;
						case OnePortAfrGatingPositionMode.minimum:
						{
							double num4 = OnePortCharGateStartStop.Get_N_Risetime(freqsMHz, transMode);
							num = (short)468910092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case OnePortAfrGatingPositionMode.custom:
						{
							double position = gating.Position1;
							num = (short)857604097;
							if (num == 0)
							{
							}
							num = (short)403243021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)672137220;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
					{
						double position;
						if (position <= 2.0 * fixLenNs)
						{
							num = (short)1349976066;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B2;
					}
					case 8:
						num = (short)598278151;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						double num4;
						item = 2.0 * fixLenNs - num4;
						item2 = 2.0 * fixLenNs + num4;
						num = (short)454754315;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						double num4;
						if (fixLenNs > num4)
						{
							num = (short)603258889;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B2;
					}
					case 13:
					{
						double position;
						if (position >= fixLenNs)
						{
							num = (short)810090504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B2;
					}
					}
					break;
				}
			}
			IL_2B2:
			return new Tuple<double, double>(item, item2);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0004A2FC File Offset: 0x000484FC
		public static Tuple<double, double> Get_S22fix_Default(double[] freqsMHz, double fixLenNs, GateTransformModeOption transMode)
		{
			short num = (short)1427111937;
			if (num == 0)
			{
			}
			num = (short)1868562432;
			switch (num)
			{
			}
			double num3;
			double item;
			for (;;)
			{
				num = (short)514073813;
				short num2 = num;
				num = (short)1305748693;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_10B;
				case 1:
					break;
				default:
					num = (short)97320960;
					break;
				}
				num = (short)1273561088;
				if (num == 0)
				{
				}
				OnePortCharacterizationGating gating = UserSettings.Instance.Tweaks.OnePortCharacterization.Gating;
				num3 = fixLenNs;
				item = fixLenNs * 3.0;
				double num4 = OnePortCharGateStartStop.Get_Risetime(freqsMHz, transMode) * gating.NForS22;
				num = (short)1709506561;
				int num5 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num5)
					{
					case 0:
						num3 = num4;
						num = (short)969408514;
						num5 = (int)((IntPtr)num);
						continue;
					case 1:
						if (fixLenNs > num4)
						{
							num = (short)806092800;
							num5 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					case 2:
						goto IL_10B;
					}
					break;
				}
			}
			IL_10B:
			double num6 = fixLenNs * 2.0;
			item = num6 + (num6 - num3);
			return new Tuple<double, double>(num3, item);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0004A42C File Offset: 0x0004862C
		public static Tuple<double, double> Get_S11fix(double gateStopNs, double fixLenNs)
		{
			short num = (short)543014753;
			short num2 = num;
			num = (short)1386266465;
			switch (num2 == num)
			{
			default:
				num = (short)983040;
				break;
			case true:
				break;
			}
			num = (short)1439891457;
			if (num == 0)
			{
			}
			num = (short)401604608;
			if (num == 0)
			{
			}
			double num3 = 0.0;
			return new Tuple<double, double>(num3 - (gateStopNs - num3), gateStopNs);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0004A4AC File Offset: 0x000486AC
		public static Tuple<double, double> Get_S21fix(double gateStartNs, double fixLenNs)
		{
			short num = (short)260131913;
			short num2 = num;
			num = (short)1097813065;
			switch (num2 == num)
			{
			default:
				num = (short)243269632;
				break;
			case true:
				break;
			}
			num = (short)2026831872;
			if (num == 0)
			{
			}
			num = (short)414711809;
			if (num == 0)
			{
			}
			double num3 = 2.0 * fixLenNs;
			double item = num3 + (num3 - gateStartNs);
			return new Tuple<double, double>(gateStartNs, item);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0004A52C File Offset: 0x0004872C
		public static Tuple<double, double> Get_S22fix(double[] freqsMHz, double fixLenNs, GateTransformModeOption transMode)
		{
			short num = (short)201164164;
			short num2 = num;
			num = (short)107447684;
			switch (num2 == num)
			{
			default:
				num = (short)1651441664;
				break;
			case true:
				break;
			}
			num = (short)363003905;
			if (num == 0)
			{
			}
			num = (short)1463746560;
			if (num == 0)
			{
			}
			return OnePortCharGateStartStop.Get_S22fix_Default(freqsMHz, fixLenNs, transMode);
		}
	}
}
