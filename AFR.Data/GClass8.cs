using System;
using AFR.Data;

// Token: 0x0200000B RID: 11
public static class GClass8
{
	// Token: 0x0600007E RID: 126 RVA: 0x0000A390 File Offset: 0x00008590
	public static string smethod_0(this FDYDataFormats fdydataFormats_0)
	{
		short num = (short)1123287042;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num = (short)1616379905;
				num2 = (int)((IntPtr)num);
				continue;
			case 1:
				goto IL_96;
			case 2:
				num = (short)1220345856;
				break;
			}
			switch (fdydataFormats_0)
			{
			case FDYDataFormats.MA:
				goto IL_AC;
			case FDYDataFormats.DB:
				goto IL_B2;
			case FDYDataFormats.RI:
				goto IL_B8;
			case FDYDataFormats.LogMag:
				goto IL_BE;
			case FDYDataFormats.Linear:
				goto IL_C4;
			case FDYDataFormats.Phase:
				goto IL_CA;
			case FDYDataFormats.UnWrappedPhase:
				goto IL_D0;
			case FDYDataFormats.GroupDelay:
				goto IL_D6;
			case FDYDataFormats.VSWR:
				goto IL_DC;
			case FDYDataFormats.ImpedanceReal:
				goto IL_E2;
			case FDYDataFormats.ImpedanceImag:
				goto IL_E8;
			case FDYDataFormats.MDIF:
				goto IL_130;
			case FDYDataFormats.ML2CTLModel:
				goto IL_136;
			case FDYDataFormats.WElement:
				goto IL_13C;
			case FDYDataFormats.WElementTabular:
				goto IL_142;
			default:
				num = (short)1421606912;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		IL_96:
		throw new Exception(string.Format("Unrecognizable s-parameter data format \"{0}\"", fdydataFormats_0));
		IL_AC:
		return "Magnitude, Angle";
		IL_B2:
		return "dB, Angle";
		IL_B8:
		return "Real, Imaginary";
		IL_BE:
		return "Log Magnitude";
		IL_C4:
		return "Linear";
		IL_CA:
		return "Phase";
		IL_D0:
		return "Unwrapped Phase";
		IL_D6:
		return "Group Delay";
		IL_DC:
		return "VSWR";
		IL_E2:
		return "Impedance Real";
		IL_E8:
		num = (short)992502603;
		short num3 = num;
		num = (short)2134795083;
		switch ((num3 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_142:
			num = (short)2013659137;
			if (num == 0)
			{
			}
			return "W Element Tabular";
		default:
			num = (short)1364393984;
			if (num == 0)
			{
			}
			return "Impedance Imaginary";
		}
		IL_130:
		return "MDIF";
		IL_136:
		return "ML2CTL Model";
		IL_13C:
		return "W-Element";
	}

	// Token: 0x0600007F RID: 127 RVA: 0x0000A4F8 File Offset: 0x000086F8
	public static FDYDataFormats smethod_1(string string_1)
	{
		for (;;)
		{
			string text = string_1.ToLower();
			short num = (short)1815347256;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return FDYDataFormats.UnWrappedPhase;
				case 1:
					if (text.Contains("real"))
					{
						num = (short)1461125150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_282;
				case 2:
					return FDYDataFormats.MA;
				case 3:
					num = (short)446365742;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return FDYDataFormats.DB;
				case 5:
					if (text.Contains("ml2ctl"))
					{
						num = (short)2135097353;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_30A;
				case 6:
					return FDYDataFormats.WElementTabular;
				case 7:
					if (text == "linear")
					{
						num = (short)707395636;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)447807538;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (text.Contains("angle"))
					{
						num = (short)205848596;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_50;
				case 9:
					num = (short)1071448099;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					if (text.Contains("element"))
					{
						num = (short)962658345;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_7F8;
				case 11:
					if (text == "vswr")
					{
						num = (short)462094385;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)973275157;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (text.Contains("log"))
					{
						goto IL_172;
					}
					goto IL_489;
				case 13:
					return FDYDataFormats.MDIF;
				case 14:
					return FDYDataFormats.LogMag;
				case 15:
					return FDYDataFormats.Phase;
				case 16:
					if (text.Contains("group"))
					{
						num = (short)977272868;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3B5;
				case 17:
					if (text.Contains("angle"))
					{
						num = (short)1884094468;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D8;
				case 18:
					num = (short)1229389834;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					if (text.Contains("impedance"))
					{
						num = (short)1602224150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9F;
				case 20:
					return FDYDataFormats.MA;
				case 21:
					if (text.Contains("impedance"))
					{
						num = (short)1048772662;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E4;
				case 22:
					num = (short)2118058037;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					if (text.Contains("unwrapped"))
					{
						num = (short)1074331651;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1AB;
				case 24:
					num = (short)1504313370;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					return FDYDataFormats.RI;
				case 26:
					if (text.Contains("mag"))
					{
						num = (short)1784152078;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_489;
				case 27:
					if (text.Contains("tabular"))
					{
						num = (short)1912668166;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_7F8;
				case 28:
					if (text == "mdif")
					{
						num = (short)344457229;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)417005573;
					num2 = (int)((IntPtr)num);
					continue;
				case 29:
					if (text.Contains("w"))
					{
						num = (short)1490550802;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_7F8;
				case 30:
					num = (short)1877868584;
					num2 = (int)((IntPtr)num);
					continue;
				case 31:
					if (text.Contains("delay"))
					{
						num = (short)1461846071;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3B5;
				case 32:
					return FDYDataFormats.ML2CTLModel;
				case 33:
					if (text == "ri")
					{
						num = (short)1907949593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)967639052;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					if (text == "ma")
					{
						num = (short)1225129986;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1386086451;
					num2 = (int)((IntPtr)num);
					continue;
				case 35:
					if (text.Contains("model"))
					{
						num = (short)1631846432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_30A;
				case 36:
					num = (short)1033633823;
					num2 = (int)((IntPtr)num);
					continue;
				case 37:
					if (text == "db")
					{
						num = (short)979238956;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)806551553;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					return FDYDataFormats.WElement;
				case 39:
					return FDYDataFormats.ImpedanceReal;
				case 40:
					if (text.Contains("imaginary"))
					{
						num = (short)151060527;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_282;
				case 41:
					num = (short)18284571;
					num2 = (int)((IntPtr)num);
					continue;
				case 42:
					if (text == "w-element")
					{
						num = (short)587530278;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)643956765;
					num2 = (int)((IntPtr)num);
					continue;
				case 43:
					num = (short)1772421137;
					num2 = (int)((IntPtr)num);
					continue;
				case 44:
					return FDYDataFormats.DB;
				case 45:
					if (text.Contains("real"))
					{
						num = (short)819462183;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E4;
				case 46:
					if (text.Contains("phase"))
					{
						num = (short)1357381632;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1AB;
				case 47:
					return FDYDataFormats.RI;
				case 48:
					return FDYDataFormats.ImpedanceImag;
				case 49:
					return FDYDataFormats.VSWR;
				case 50:
				{
					num = (short)1741547900;
					short num3 = num;
					num = (short)196602236;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_172;
					case 1:
						break;
					default:
						num = (short)1619001344;
						break;
					}
					num = (short)224329728;
					if (num == 0)
					{
					}
					if (text == "phase")
					{
						num = (short)1591083023;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)451084311;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 51:
					if (text.Contains("db"))
					{
						num = (short)906625067;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D8;
				case 52:
					return FDYDataFormats.Linear;
				case 53:
					if (text.Contains("imag"))
					{
						num = (short)1963262000;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9F;
				case 54:
					num = (short)1181745197;
					num2 = (int)((IntPtr)num);
					continue;
				case 55:
					return FDYDataFormats.GroupDelay;
				case 56:
					if (text.Contains("magnitude"))
					{
						num = (short)898236417;
						if (num == 0)
						{
						}
						num = (short)1850605625;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_50;
				case 57:
					num = (short)394657800;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_50:
				num = (short)1616379938;
				num2 = (int)((IntPtr)num);
				continue;
				IL_9F:
				num = (short)1072758812;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D8:
				num = (short)1480458277;
				num2 = (int)((IntPtr)num);
				continue;
				IL_172:
				num = (short)908787736;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1AB:
				num = (short)1071710224;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1E4:
				num = (short)1072824339;
				num2 = (int)((IntPtr)num);
				continue;
				IL_282:
				num = (short)1685913633;
				num2 = (int)((IntPtr)num);
				continue;
				IL_30A:
				num = (short)653656106;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3B5:
				num = (short)417005579;
				num2 = (int)((IntPtr)num);
				continue;
				IL_489:
				num = (short)1137573895;
				num2 = (int)((IntPtr)num);
			}
		}
		return FDYDataFormats.UnWrappedPhase;
		IL_7F8:
		throw new Exception(string.Format("Unrecognizable s-parameter data format \"{0}\"", string_1));
	}

	// Token: 0x04000022 RID: 34
	[NonSerialized]
	string string_0 = 32;
}
