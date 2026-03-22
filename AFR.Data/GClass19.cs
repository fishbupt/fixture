using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

// Token: 0x02000017 RID: 23
[ComVisible(false)]
public static class GClass19
{
	// Token: 0x06000106 RID: 262 RVA: 0x000154C0 File Offset: 0x000136C0
	public static bool smethod_0(string string_1)
	{
		short num = (short)1835859968;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_C8;
			case 1:
				goto IL_FF;
			case 2:
				return false;
			case 3:
			{
				num = (short)663896178;
				short num3 = num;
				num = (short)60244082;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1843920896;
					num = (short)757268480;
					if (num == 0)
					{
					}
					GClass19.regex_0 = new Regex("(SS|SD|SC|DS|CS|DD|DC|CD|CC)", RegexOptions.IgnoreCase);
					num = (short)2061959169;
					if (num == 0)
					{
					}
					num = (short)1002897409;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 4:
				if (GClass19.regex_0 == null)
				{
					num = (short)568655875;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_FF;
			default:
				goto IL_C8;
			}
			IL_B5:
			num = (short)1619722242;
			num2 = (int)((IntPtr)num);
			continue;
			IL_C8:
			if (string.IsNullOrWhiteSpace(string_1))
			{
				goto IL_B5;
			}
			num = (short)438829060;
			num2 = (int)((IntPtr)num);
		}
		return false;
		IL_FF:
		return GClass19.regex_0.Match(string_1).Success;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x000155DC File Offset: 0x000137DC
	public static bool smethod_1(string string_1)
	{
		short num = (short)1403256832;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_D0;
			case 2:
				if (string_1.ToUpper().Contains("DD"))
				{
					num = (short)2058223619;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 3:
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)1008580776;
				short num3 = num;
				num = (short)1738586280;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)1876688896;
					if (num == 0)
					{
					}
					num = (short)325189632;
					num = (short)1667366913;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			else
			{
				num = (short)1565655042;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_D0:
		num = (short)92078081;
		if (num == 0)
		{
		}
		return false;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000156D0 File Offset: 0x000138D0
	public static bool smethod_2(string string_1)
	{
		short num = (short)1086324736;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return false;
			case 2:
				if (string_1.ToUpper().Contains("DC"))
				{
					num = (short)1131479043;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 3:
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)560967372;
				short num3 = num;
				num = (short)2065542860;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)1927872513;
					if (num == 0)
					{
					}
					num = (short)1655635968;
					num = (short)1485045760;
					if (num == 0)
					{
					}
					num = (short)897974273;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			else
			{
				num = (short)1171980290;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x000157C8 File Offset: 0x000139C8
	public static bool smethod_3(string string_1)
	{
		short num = (short)954793984;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_D0;
			case 2:
				if (string_1.ToUpper().Contains("CD"))
				{
					num = (short)523763715;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 3:
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)223062960;
				short num3 = num;
				num = (short)2001710000;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)407437312;
					if (num == 0)
					{
					}
					num = (short)1579155456;
					num = (short)62652417;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			else
			{
				num = (short)592904194;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_D0:
		num = (short)818216961;
		if (num == 0)
		{
		}
		return false;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000158BC File Offset: 0x00013ABC
	public static bool smethod_4(string string_1)
	{
		short num = (short)54919168;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return false;
			case 2:
				if (string_1.ToUpper().Contains("CC"))
				{
					num = (short)1828651011;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 3:
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)833975189;
				short num3 = num;
				num = (short)1801024405;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)426311680;
					if (num == 0)
					{
					}
					num = (short)318963712;
					num = (short)306905089;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			else
			{
				num = (short)979632129;
				if (num == 0)
				{
				}
				num = (short)861405186;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000159B4 File Offset: 0x00013BB4
	public static bool smethod_5(string string_1)
	{
		short num = (short)943128577;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return false;
			case 1:
				num = (short)537460737;
				if (num == 0)
				{
				}
				num = (short)1737883648;
				break;
			case 2:
				return true;
			case 3:
			{
				num = (short)1653770847;
				short num3 = num;
				num = (short)759401055;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)1126498304;
					if (num == 0)
					{
					}
					if (string_1.Contains("ds"))
					{
						num = (short)849018882;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				break;
			}
			case 4:
				num = (short)1573388291;
				num2 = (int)((IntPtr)num);
				continue;
			case 5:
				if (!string_1.Contains("DS"))
				{
					num = (short)329187332;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)1537212416;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)1656750085;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00015AE0 File Offset: 0x00013CE0
	public static bool smethod_6(string string_1)
	{
		short num = (short)1126039553;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				return false;
			case 1:
				goto IL_E5;
			case 2:
				return true;
			case 3:
				if (!text.Contains("DS"))
				{
					num = (short)1120993282;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 4:
			{
				num = (short)166330369;
				if (num == 0)
				{
				}
				num = (short)220518475;
				short num3 = num;
				num = (short)1869535307;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)476643328;
					num = (short)1725497344;
					if (num == 0)
					{
					}
					num = (short)955252739;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 5:
				if (text.Contains("SD"))
				{
					num = (short)1269104644;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			default:
				goto IL_E5;
			}
			IL_AB:
			text = string_1.ToUpper();
			num = (short)1618411525;
			num2 = (int)((IntPtr)num);
			continue;
			IL_E5:
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				goto IL_AB;
			}
			num = (short)2122448896;
			num2 = (int)((IntPtr)num);
		}
		return false;
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00015C10 File Offset: 0x00013E10
	public static bool smethod_7(string string_1)
	{
		short num = (short)403636225;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			num = (short)2020540416;
			switch (num2)
			{
			case 0:
				return false;
			case 2:
				return true;
			case 3:
			{
				num = (short)1769904112;
				short num3 = num;
				num = (short)1612814320;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)1900937216;
					if (num == 0)
					{
					}
					if (string_1.Contains("cs"))
					{
						num = (short)84344834;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				break;
			}
			case 4:
				num = (short)931397635;
				num2 = (int)((IntPtr)num);
				continue;
			case 5:
				if (!string_1.Contains("CS"))
				{
					num = (short)1920335876;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			}
			if (string.IsNullOrWhiteSpace(string_1))
			{
				num = (short)782893057;
				if (num == 0)
				{
				}
				num = (short)1500643328;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)244383749;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00015D3C File Offset: 0x00013F3C
	public static bool smethod_8(string string_1)
	{
		short num = (short)1421606913;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				return false;
			case 1:
				goto IL_E5;
			case 2:
				return true;
			case 3:
				num = (short)2099707905;
				if (num == 0)
				{
				}
				if (!text.Contains("CS"))
				{
					num = (short)1582956546;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 4:
			{
				num = (short)1889544461;
				short num3 = num;
				num = (short)1084827917;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1930100736;
					num = (short)461242368;
					if (num == 0)
					{
					}
					num = (short)1588199427;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 5:
				if (text.Contains("SC"))
				{
					num = (short)1808596996;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			default:
				goto IL_E5;
			}
			IL_9A:
			text = string_1.ToUpper();
			num = (short)559087621;
			num2 = (int)((IntPtr)num);
			continue;
			IL_E5:
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				goto IL_9A;
			}
			num = (short)13107200;
			num2 = (int)((IntPtr)num);
		}
		return false;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00015E6C File Offset: 0x0001406C
	public static bool smethod_9(string string_1)
	{
		short num = (short)1649147905;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				return false;
			case 1:
				goto IL_E5;
			case 2:
				return true;
			case 3:
				if (text.Contains("TSS"))
				{
					num = (short)1434648578;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 4:
			{
				num = (short)116260865;
				if (num == 0)
				{
				}
				num = (short)1307366926;
				short num3 = num;
				num = (short)172152334;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)408879104;
					num = (short)466485248;
					if (num == 0)
					{
					}
					num = (short)884604931;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 5:
				if (!text.Contains("SSS"))
				{
					num = (short)1336541188;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			default:
				goto IL_E5;
			}
			IL_AB:
			text = string_1.ToUpper();
			num = (short)1098514437;
			num2 = (int)((IntPtr)num);
			continue;
			IL_E5:
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				goto IL_AB;
			}
			num = (short)1754071040;
			num2 = (int)((IntPtr)num);
		}
		return false;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00015F9C File Offset: 0x0001419C
	public static string smethod_10(string string_1)
	{
		short num = (short)2086659285;
		short num2 = num;
		num = (short)1938941141;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)2100035585;
			if (num == 0)
			{
			}
			num = (short)1382154240;
			if (num == 0)
			{
			}
			num = (short)956366848;
			if (!string_1.Contains(":"))
			{
				return string_1;
			}
			break;
		}
		return string_1.Split(new char[]
		{
			':',
			' '
		}, StringSplitOptions.RemoveEmptyEntries)[1];
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00016030 File Offset: 0x00014230
	public static string smethod_11(string string_1)
	{
		string result;
		for (;;)
		{
			for (;;)
			{
				short num = (short)1982070785;
				if (num != 0)
				{
				}
				result = string_1;
				num = (short)2135602187;
				short num2 = num;
				num = (short)1882436619;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)639369216;
					num = (short)198901760;
					if (num == 0)
					{
					}
					num = (short)243728384;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (string_1.StartsWith("T", StringComparison.OrdinalIgnoreCase))
							{
								num = (short)1807679489;
								num3 = (int)((IntPtr)num);
								continue;
							}
							return result;
						case 1:
							result = "S" + string_1.Substring(1);
							num = (short)452591618;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							return result;
						}
						break;
					}
					break;
				}
				}
			}
		}
		return result;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00016114 File Offset: 0x00014314
	public static string smethod_12(string string_1)
	{
		string text;
		for (;;)
		{
			for (;;)
			{
				short num = (short)764936193;
				if (num != 0)
				{
				}
				text = string_1.ToUpper();
				num = (short)875944893;
				short num2 = num;
				num = (short)1299110845;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)1435500544;
					num = (short)795869184;
					if (num == 0)
					{
					}
					num = (short)455802880;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (text.StartsWith("S"))
							{
								num = (short)457703425;
								num3 = (int)((IntPtr)num);
								continue;
							}
							return text;
						case 1:
							text = "T" + text.Substring(1);
							num = (short)1194131458;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							return text;
						}
						break;
					}
					break;
				}
				}
			}
		}
		return text;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x000161FC File Offset: 0x000143FC
	public static bool smethod_13(string string_1)
	{
		short num = (short)2132795777;
		short num2 = num;
		num = (short)887546241;
		int num3;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)2079457280;
			if (num == 0)
			{
			}
			num = (short)344653824;
			num3 = (int)((IntPtr)num);
			break;
		}
		for (;;)
		{
			num = (short)694026240;
			switch (num3)
			{
			case 1:
				GClass19.regex_1 = new Regex("^\\s*T[SDC]?[SDC]?\\d+_?\\d*\\s*$", RegexOptions.IgnoreCase);
				num = (short)838991874;
				num3 = (int)((IntPtr)num);
				continue;
			case 2:
				goto IL_AD;
			}
			if (GClass19.regex_1 != null)
			{
				break;
			}
			num = (short)1107034113;
			num3 = (int)((IntPtr)num);
		}
		IL_AD:
		num = (short)371982337;
		if (num == 0)
		{
		}
		return GClass19.regex_1.Match(string_1).Success;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000162D8 File Offset: 0x000144D8
	public static bool smethod_14(string string_1)
	{
		short num = (short)1225487384;
		short num2 = num;
		num = (short)1978496024;
		int num3;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)1306198017;
			if (num == 0)
			{
			}
			num = (short)1766064128;
			if (num == 0)
			{
			}
			num = (short)1213202432;
			num3 = (int)((IntPtr)num);
			break;
		}
		for (;;)
		{
			switch (num3)
			{
			case 0:
				num = (short)809500672;
				break;
			case 1:
				GClass19.regex_2 = new Regex("^\\s*S[SDC]?[SDC]?\\d+_?\\d*\\s*$", RegexOptions.IgnoreCase);
				num = (short)380370946;
				num3 = (int)((IntPtr)num);
				continue;
			case 2:
				goto IL_BE;
			}
			if (GClass19.regex_2 != null)
			{
				break;
			}
			num = (short)261619713;
			num3 = (int)((IntPtr)num);
		}
		IL_BE:
		return GClass19.regex_2.Match(string_1).Success;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x000163B4 File Offset: 0x000145B4
	public static Tuple<string, int, int> smethod_15(string string_1)
	{
		short num = (short)403177472;
		switch (num)
		{
		}
		string item;
		int item2;
		int item3;
		for (;;)
		{
			num = (short)1516987456;
			short num2 = num;
			num = (short)225928256;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_1F3;
			}
			num = (short)142606336;
			if (num == 0)
			{
			}
			item = string.Empty;
			item2 = -1;
			item3 = -1;
			num = (short)87752708;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					string text;
					if (GClass19.smethod_0(text))
					{
						num = (short)755761160;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_151;
				}
				case 1:
					goto IL_1F1;
				case 2:
					goto IL_151;
				case 3:
				case 6:
					goto IL_1F3;
				case 4:
				{
					if (!GClass19.smethod_14(string_1))
					{
						num = (short)1593769985;
						num3 = (int)((IntPtr)num);
						continue;
					}
					string text = string_1.Trim().Substring(1);
					num = (short)1528299520;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					num = (short)140836864;
					string text;
					string[] array = text.Split(new char[]
					{
						'_'
					});
					item2 = Convert.ToInt32(array[0]);
					item3 = Convert.ToInt32(array[1]);
					num = (short)2072248323;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				{
					string text;
					if (text.Contains('_'))
					{
						num = (short)834404357;
						num3 = (int)((IntPtr)num);
						continue;
					}
					item2 = Convert.ToInt32(text.Substring(0, 1));
					item3 = Convert.ToInt32(text.Substring(1, 1));
					num = (short)593035270;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 8:
				{
					string text;
					item = text.Substring(0, 2).ToUpper();
					text = text.Remove(0, 2);
					num = (short)235012098;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_151:
				num = (short)231342081;
				if (num == 0)
				{
				}
				num = (short)1502216199;
				num3 = (int)((IntPtr)num);
			}
		}
		IL_1F1:
		return null;
		IL_1F3:
		return new Tuple<string, int, int>(item, item2, item3);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000165BC File Offset: 0x000147BC
	public static bool smethod_16(string string_1)
	{
		for (;;)
		{
			Tuple<string, int, int> tuple = GClass19.smethod_15(GClass19.smethod_11(string_1));
			short num = (short)276103168;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)188650783;
					short num3 = num;
					num = (short)1708234015;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						num = (short)301400064;
						if (num == 0)
						{
						}
						num = (short)2122252288;
						if (tuple != null)
						{
							num = (short)613089281;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					break;
				}
				case 1:
					num = (short)1106706434;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (tuple.Item2 == tuple.Item3)
					{
						num = (short)1723203585;
						if (num == 0)
						{
						}
						num = (short)1686503427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 3:
					return true;
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x000166B0 File Offset: 0x000148B0
	public static bool smethod_17(string string_1)
	{
		for (;;)
		{
			string a = string_1.ToUpper().Trim();
			short num = (short)1926561793;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					num = (short)1950679040;
					if (a == "UPPER STD DEV")
					{
						num = (short)1396506624;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)553779205;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return true;
				case 3:
				{
					num = (short)959958935;
					short num3 = num;
					num = (short)703844247;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						num = (short)310902784;
						if (num == 0)
						{
						}
						num = (short)1492320257;
						if (num == 0)
						{
						}
						if (a == "LOWER STD DEV")
						{
							num = (short)130547714;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					break;
				}
				case 4:
					return true;
				case 5:
					if (a == "MEAN")
					{
						num = (short)939720708;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1848901635;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
		}
		return true;
	}

	// Token: 0x0400004D RID: 77
	private static Regex regex_0;

	// Token: 0x0400004E RID: 78
	private static Regex regex_1;

	// Token: 0x0400004F RID: 79
	private static Regex regex_2;

	// Token: 0x04000050 RID: 80
	[NonSerialized]
	string string_0 = 32;
}
