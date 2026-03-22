using System;
using System.IO;
using System.Text.RegularExpressions;
using AFR.Data;

// Token: 0x0200000A RID: 10
public static class GClass7
{
	// Token: 0x0600006C RID: 108 RVA: 0x00008B78 File Offset: 0x00006D78
	public static string smethod_0(this DataFileTypes dataFileTypes_0)
	{
		short num = (short)658767873;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_FF;
			case 2:
			{
				num = (short)1737625842;
				short num3 = num;
				num = (short)2089029874;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_74;
				case 1:
					break;
				default:
					num = (short)404422656;
					break;
				}
				num = (short)1898119168;
				if (num == 0)
				{
				}
				num = (short)628228096;
				num2 = (int)((IntPtr)num);
				continue;
			}
			}
			IL_74:
			switch (dataFileTypes_0)
			{
			case DataFileTypes.Indeterminate:
				goto IL_DB;
			case DataFileTypes.TouchStone:
				goto IL_E1;
			case DataFileTypes.TouchStone2:
				goto IL_E7;
			case DataFileTypes.Citifile:
				goto IL_ED;
			case DataFileTypes.TextTabDelimited:
				goto IL_F3;
			case DataFileTypes.TextCommaDelimited:
				goto IL_F9;
			case DataFileTypes.Dut:
			case DataFileTypes.DutState:
				goto IL_FF;
			case DataFileTypes.ADS:
				goto IL_105;
			case DataFileTypes.HSPICE:
				goto IL_10B;
			case DataFileTypes.TDAMeasureXtractor:
				goto IL_111;
			case DataFileTypes.CadenceAllegroPCBSI630:
				goto IL_117;
			case DataFileTypes.ToClipboard:
				goto IL_11D;
			case DataFileTypes.BMP:
				goto IL_123;
			case DataFileTypes.JPEG:
				goto IL_129;
			default:
				num = (short)629342210;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		IL_DB:
		return "Indeterminate";
		IL_E1:
		return "Touchstone 1.0";
		IL_E7:
		return "Touchstone 2.0";
		IL_ED:
		return "Citifile";
		IL_F3:
		return "Text(tab delimited)";
		IL_F9:
		return "Text(comma delimited)";
		IL_FF:
		throw new NotImplementedException();
		IL_105:
		return "ADS";
		IL_10B:
		return "HSPICE";
		IL_111:
		return "TDA MeasureXtractor";
		IL_117:
		return "Cadence Allegro PCB SI 630";
		IL_11D:
		return "to Clipboard";
		IL_123:
		return "Windows Bitmap (BMP)";
		IL_129:
		num = (short)1813839873;
		if (num == 0)
		{
		}
		return "JPEG Bitmap (JPEG)";
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00008CC4 File Offset: 0x00006EC4
	public static DataFileTypes smethod_1(string string_1)
	{
		short num;
		for (;;)
		{
			string text = string_1.ToLower();
			num = (short)1400832047;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text.Contains("comma"))
					{
						num = (short)495386663;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_15F;
				case 1:
					if (text.Contains("clipboard"))
					{
						num = (short)965935160;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_54F;
				case 2:
					if (text.Contains("bmp"))
					{
						num = (short)1796669467;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_326;
				case 3:
					return DataFileTypes.TouchStone;
				case 4:
					num = (short)222560265;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (text.Contains("2"))
					{
						num = (short)512884758;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_272;
				case 6:
					if (text.Contains("measurextractor"))
					{
						num = (short)505086011;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_35F;
				case 7:
					num = (short)426115115;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (text.Contains("text"))
					{
						num = (short)854523953;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_223;
				case 9:
					if (text.Contains("bitmap"))
					{
						num = (short)470614060;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B1;
				case 10:
					if (text.Contains("touchstone"))
					{
						num = (short)1594228752;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_29;
				case 11:
					if (text.Contains("cadence"))
					{
						num = (short)1268908039;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 12:
					if (text.Contains("tab"))
					{
						num = (short)291110949;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_223;
				case 13:
					if (text.Contains("to"))
					{
						num = (short)249298979;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_54F;
				case 14:
					if (text == "touchstone")
					{
						num = (short)1018757150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)704315430;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					num = (short)1986527238;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					num = (short)318570554;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (text.Contains("jpeg"))
					{
						num = (short)294780932;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B1;
				case 18:
					if (text.Contains("text"))
					{
						num = (short)2062614582;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_15F;
				case 19:
				{
					if (text == "touchstone2")
					{
						num = (short)1416495146;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1043850048;
					short num3 = num;
					num = (short)1197400896;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2ED;
					default:
						num = (short)1382612992;
						if (num == 0)
						{
						}
						num = (short)1225981980;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 20:
					num = (short)1349451799;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					if (text.Contains("bitmap"))
					{
						num = (short)1776484407;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_326;
				case 22:
					return DataFileTypes.TouchStone2;
				case 23:
					if (text.Contains("630"))
					{
						num = (short)247398434;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 24:
					return DataFileTypes.ADS;
				case 25:
					goto IL_815;
				case 26:
					num = (short)2007760917;
					num2 = (int)((IntPtr)num);
					continue;
				case 27:
					return DataFileTypes.BMP;
				case 28:
					if (text.Contains("tda"))
					{
						num = (short)1930952719;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_35F;
				case 29:
					if (text.Contains("windows"))
					{
						num = (short)19791898;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_326;
				case 30:
					return DataFileTypes.TouchStone;
				case 31:
					return DataFileTypes.HSPICE;
				case 32:
					if (text == "ads")
					{
						num = (short)1090125848;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2ED;
				case 33:
					num = (short)1866203193;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					return DataFileTypes.CadenceAllegroPCBSI630;
				case 35:
					num = (short)592183297;
					num2 = (int)((IntPtr)num);
					continue;
				case 36:
					return DataFileTypes.TextTabDelimited;
				case 37:
					num = (short)1879179304;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					if (text.Contains("touchstone"))
					{
						num = (short)498991145;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_272;
				case 39:
					num = (short)2041577520;
					num2 = (int)((IntPtr)num);
					continue;
				case 40:
					if (text.Contains("delimited"))
					{
						num = (short)1150943268;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_223;
				case 41:
					num = (short)1854930949;
					num2 = (int)((IntPtr)num);
					continue;
				case 42:
					goto IL_82D;
				case 43:
					if (text.Contains("allegro"))
					{
						num = (short)428343329;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 44:
					return DataFileTypes.JPEG;
				case 45:
					num = (short)1318060084;
					num2 = (int)((IntPtr)num);
					continue;
				case 46:
					return DataFileTypes.TextCommaDelimited;
				case 47:
					if (text.Contains("indeterminate"))
					{
						num = (short)1138819097;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1642070066;
					num2 = (int)((IntPtr)num);
					continue;
				case 48:
					if (text.Contains("delimited"))
					{
						num = (short)1075380270;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_15F;
				case 49:
					num = (short)602996748;
					num2 = (int)((IntPtr)num);
					continue;
				case 50:
					if (text.Contains("citifile"))
					{
						num = (short)284229685;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1710489608;
					num2 = (int)((IntPtr)num);
					continue;
				case 51:
					if (text == "hspice")
					{
						num = (short)1489240095;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_845;
				case 52:
					if (text.Contains("si"))
					{
						num = (short)81330196;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 53:
					return DataFileTypes.Citifile;
				case 54:
					num = (short)904921088;
					num2 = (int)((IntPtr)num);
					continue;
				case 55:
					num = (short)502595586;
					num2 = (int)((IntPtr)num);
					continue;
				case 56:
					return DataFileTypes.ToClipboard;
				case 57:
					if (text.Contains("pcb"))
					{
						num = (short)1525743661;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 58:
					if (text.Contains("1"))
					{
						num = (short)1505296387;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_29;
				case 59:
					return DataFileTypes.TDAMeasureXtractor;
				}
				break;
				IL_29:
				num = (short)1631256590;
				num2 = (int)((IntPtr)num);
				continue;
				IL_62:
				num = (short)1395523597;
				num2 = (int)((IntPtr)num);
				continue;
				IL_15F:
				num = (short)1828257802;
				num2 = (int)((IntPtr)num);
				continue;
				IL_223:
				num = (short)947388434;
				num2 = (int)((IntPtr)num);
				continue;
				IL_272:
				num = (short)2138439699;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2ED:
				num = (short)1328283699;
				num2 = (int)((IntPtr)num);
				continue;
				IL_326:
				num = (short)2066546705;
				num2 = (int)((IntPtr)num);
				continue;
				IL_35F:
				num = (short)648871947;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4B1:
				num = (short)271777824;
				num2 = (int)((IntPtr)num);
				continue;
				IL_54F:
				num = (short)1215692829;
				num2 = (int)((IntPtr)num);
			}
		}
		return DataFileTypes.TouchStone;
		IL_815:
		num = (short)1688862720;
		return DataFileTypes.Indeterminate;
		IL_82D:
		num = (short)1377828865;
		if (num == 0)
		{
		}
		return DataFileTypes.TouchStone2;
		IL_845:
		throw new Exception(string.Format("Unrecognizable data file type \"{0}\"", string_1));
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00009530 File Offset: 0x00007730
	public static bool smethod_2(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.TouchStone)
		{
			short num = (short)1362064085;
			short num2 = num;
			num = (short)2016572117;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1558183937;
				if (num == 0)
				{
				}
				num = (short)2000027648;
				num = (short)1600847872;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600006F RID: 111 RVA: 0x000095A0 File Offset: 0x000077A0
	public static bool smethod_3(string string_1)
	{
		for (;;)
		{
			short num = (short)294912001;
			if (num != 0)
			{
			}
			string input = Path.GetExtension(string_1).Trim();
			num = (short)853409795;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1753874433;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)640024576;
					num = (short)477390953;
					short num3 = num;
					num = (short)571041897;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1248985088;
						if (num == 0)
						{
						}
						if (!string.IsNullOrWhiteSpace(GClass7.smethod_6(string_1)))
						{
							return false;
						}
						break;
					}
					num = (short)1695088642;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					return true;
				case 3:
					if (new Regex("s\\d+p", RegexOptions.IgnoreCase).Match(input).Success)
					{
						num = (short)634847232;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				break;
			}
		}
		return true;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000096B4 File Offset: 0x000078B4
	public static bool smethod_4(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.TouchStone2)
		{
			short num = (short)206820502;
			short num2 = num;
			num = (short)1414845590;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1354694656;
				if (num == 0)
				{
				}
				num = (short)684916736;
				num = (short)69599233;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00009724 File Offset: 0x00007924
	public static bool smethod_5(string string_1)
	{
		for (;;)
		{
			short num = (short)808845313;
			if (num != 0)
			{
			}
			string text = Path.GetExtension(string_1).Trim();
			for (;;)
			{
				IL_121:
				num = (short)1788018693;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text.ToLower().Equals(".ts"))
						{
							num = (short)366215170;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 1:
					{
						num = (short)1714165460;
						short num3 = num;
						num = (short)1037047508;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_121;
						default:
							num = (short)1961689088;
							if (num == 0)
							{
							}
							num = (short)649527299;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						return true;
					case 3:
						if (GClass7.smethod_6(string_1).Equals("2.0"))
						{
							num = (short)1615069188;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_45;
					case 4:
						return true;
					case 5:
						if (new Regex("s\\d+p", RegexOptions.IgnoreCase).Match(text).Success)
						{
							num = (short)122552321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_45;
					}
					goto Block_4;
					IL_45:
					num = (short)1561657344;
					num = (short)1175257088;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:;
		}
		return false;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00009884 File Offset: 0x00007A84
	private static string smethod_6(string string_1)
	{
		short num = (short)1607139328;
		switch (num)
		{
		default:
		{
			num = (short)1742012420;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_3B4;
				case 1:
					break;
				case 2:
					goto IL_3C5;
				case 3:
					num = (short)1453064193;
					if (num == 0)
					{
					}
					try
					{
						for (;;)
						{
							StreamReader streamReader;
							string text = streamReader.ReadLine();
							num = (short)402391056;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)1777795075;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									goto IL_154;
								case 2:
									if (!text.StartsWith("!"))
									{
										num = (short)1492647948;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_255;
								case 3:
									if (text.Contains("[Version]"))
									{
										goto IL_205;
									}
									goto IL_255;
								case 4:
									goto IL_255;
								case 5:
									goto IL_31C;
								case 6:
								case 16:
									num = (short)749076491;
									num2 = (int)((IntPtr)num);
									continue;
								case 7:
									if (!text.StartsWith("#"))
									{
										num = (short)228196361;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_255;
								case 8:
									num = (short)1665990670;
									num2 = (int)((IntPtr)num);
									continue;
								case 9:
								{
									num = (short)1333380242;
									short num3 = num;
									num = (short)318358674;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_205;
									default:
										num = (short)1304559616;
										if (num == 0)
										{
										}
										num = (short)201523210;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 10:
								{
									Regex regex;
									if (regex.Match(text).Success)
									{
										num = (short)482869248;
										num2 = (int)((IntPtr)num);
										continue;
									}
									int num4;
									num4++;
									num = (short)813694980;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 11:
									if (text != null)
									{
										num = (short)1415839752;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_154;
								case 12:
									num = (short)1610612743;
									num2 = (int)((IntPtr)num);
									continue;
								case 13:
									text2 = text.Replace("[Version]", "").Trim();
									num = (short)1025572869;
									num2 = (int)((IntPtr)num);
									continue;
								case 14:
								{
									int num4;
									if (num4 >= 3)
									{
										num = (short)600834049;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)858390530;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 15:
									goto IL_31E;
								}
								break;
								IL_154:
								num = (short)745996303;
								num2 = (int)((IntPtr)num);
								continue;
								IL_205:
								num = (short)1285423117;
								num2 = (int)((IntPtr)num);
								continue;
								IL_255:
								text = streamReader.ReadLine();
								num = (short)1338245126;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_31C:
						IL_31E:
						goto IL_39D;
					}
					finally
					{
						num = (short)1532231682;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StreamReader streamReader;
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num = (short)1355415553;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								goto IL_378;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)684916736;
							num2 = (int)((IntPtr)num);
						}
						IL_378:;
					}
					break;
					IL_39D:
					num = (short)1807351809;
					num2 = (int)((IntPtr)num);
					continue;
				default:
				{
					if (!File.Exists(string_1))
					{
						num = (short)1434189824;
						num2 = (int)((IntPtr)num);
						continue;
					}
					text2 = string.Empty;
					Regex regex = new Regex("\\[[a-zA-Z]{1,}\\]");
					int num4 = 0;
					StreamReader streamReader = new StreamReader(string_1);
					num = (short)1910702083;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (!text2.StartsWith("2.0"))
				{
					return text2;
				}
				num = (short)395313154;
				num2 = (int)((IntPtr)num);
			}
			IL_3B4:
			num = (short)1360723968;
			return string.Empty;
			IL_3C5:
			return "2.0";
		}
		}
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00009C78 File Offset: 0x00007E78
	public static bool smethod_7(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.Citifile)
		{
			short num = (short)146810045;
			short num2 = num;
			num = (short)547103933;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1858666497;
				if (num == 0)
				{
				}
				num = (short)818544640;
				num = (short)196608000;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00009CE8 File Offset: 0x00007EE8
	public static bool smethod_8(string string_1)
	{
		short num;
		for (;;)
		{
			string text = Path.GetExtension(string_1).Trim().ToLower();
			num = (short)1318387715;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1014235137;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)1831474891;
					short num3 = num;
					num = (short)302061259;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_63;
					default:
						num = (short)195952640;
						goto IL_63;
					}
					IL_81:
					num = (short)1430323202;
					num2 = (int)((IntPtr)num);
					continue;
					IL_63:
					num = (short)864616448;
					if (num == 0)
					{
					}
					if (text.Equals(".cit"))
					{
						goto IL_81;
					}
					return false;
				}
				case 2:
					goto IL_E1;
				case 3:
					if (!text.Equals(".cti"))
					{
						num = (short)1177747456;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				break;
			}
		}
		return false;
		IL_E1:
		num = (short)1506344961;
		if (num == 0)
		{
		}
		return true;
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00009DE8 File Offset: 0x00007FE8
	public static bool smethod_9(this DataFileTypes dataFileTypes_0)
	{
		short num = (short)1445330947;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return true;
			case 1:
			{
				num = (short)1358954497;
				if (num == 0)
				{
				}
				if (!dataFileTypes_0.smethod_12())
				{
					return false;
				}
				num = (short)314179584;
				num = (short)38877547;
				short num3 = num;
				num = (short)1511471467;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				default:
					num = (short)1566900224;
					if (num == 0)
					{
					}
					num = (short)1473839106;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 2:
				return true;
			}
			if (dataFileTypes_0.smethod_10())
			{
				num = (short)1046872064;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)1786773505;
				num2 = (int)((IntPtr)num);
			}
		}
		return true;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00009ED4 File Offset: 0x000080D4
	public static bool smethod_10(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.TextTabDelimited)
		{
			short num = (short)156189358;
			short num2 = num;
			num = (short)1136607918;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1421737985;
				if (num == 0)
				{
				}
				num = (short)1650327552;
				num = (short)1561001984;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00009F44 File Offset: 0x00008144
	public static bool smethod_11(string string_1)
	{
		if (Path.GetExtension(string_1).Trim().ToLower().Equals(".txt"))
		{
			short num = (short)2034031390;
			short num2 = num;
			num = (short)1360648990;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1900412928;
				if (num == 0)
				{
				}
				num = (short)329711616;
				num = (short)818282497;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00009FCC File Offset: 0x000081CC
	public static bool smethod_12(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.TextCommaDelimited)
		{
			short num = (short)1523851680;
			short num2 = num;
			num = (short)212869536;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1972043776;
				if (num == 0)
				{
				}
				num = (short)1135345664;
				num = (short)349765633;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000A03C File Offset: 0x0000823C
	public static bool smethod_13(string string_1)
	{
		if (Path.GetExtension(string_1).Trim().ToLower().Equals(".csv"))
		{
			short num = (short)579207169;
			if (num == 0)
			{
			}
			num = (short)139234158;
			short num2 = num;
			num = (short)1206291310;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)479002624;
				num = (short)1540816896;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x0000A0C4 File Offset: 0x000082C4
	public static bool smethod_14(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.Dut)
		{
			short num = (short)945221373;
			short num2 = num;
			num = (short)554299133;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)712114176;
				if (num == 0)
				{
				}
				num = (short)2111176704;
				num = (short)1724317697;
				if (num == 0)
				{
				}
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000A134 File Offset: 0x00008334
	public static bool smethod_15(string string_1)
	{
		for (;;)
		{
			string extension = Path.GetExtension(string_1);
			short num = (short)1664090115;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)546766849;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)785176258;
					short num3 = num;
					num = (short)1669191362;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_61;
					default:
						num = (short)984547328;
						goto IL_61;
					}
					IL_91:
					num = (short)1931345922;
					num2 = (int)((IntPtr)num);
					continue;
					IL_61:
					num = (short)2111832065;
					if (num == 0)
					{
					}
					num = (short)2039480320;
					if (num == 0)
					{
					}
					if (string.Compare(extension, ".dut", true) == 0)
					{
						goto IL_91;
					}
					return false;
				}
				case 2:
					return true;
				case 3:
					if (!string.IsNullOrWhiteSpace(extension))
					{
						num = (short)417988608;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				break;
			}
		}
		return true;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x0000A22C File Offset: 0x0000842C
	public static bool smethod_16(this DataFileTypes dataFileTypes_0)
	{
		if (dataFileTypes_0 == DataFileTypes.DutState)
		{
			short num = (short)114279700;
			short num2 = num;
			num = (short)2039268628;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1699676160;
				if (num == 0)
				{
				}
				num = (short)723845120;
				break;
			}
			num = (short)1569980417;
			if (num == 0)
			{
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x0000A29C File Offset: 0x0000849C
	public static bool smethod_17(string string_1)
	{
		short num;
		for (;;)
		{
			string extension = Path.GetExtension(string_1);
			num = (short)1650065411;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)2024669185;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)2047525772;
					short num3 = num;
					num = (short)756532108;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_5E;
					default:
						num = (short)69926912;
						goto IL_5E;
					}
					IL_7D:
					num = (short)1144389634;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5E:
					num = (short)933560320;
					if (num == 0)
					{
					}
					if (string.Compare(extension, ".dsta", true) == 0)
					{
						goto IL_7D;
					}
					return false;
				}
				case 2:
					goto IL_D1;
				case 3:
					if (!string.IsNullOrWhiteSpace(extension))
					{
						num = (short)1885077504;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				break;
			}
		}
		IL_D1:
		num = (short)779354113;
		if (num == 0)
		{
		}
		return true;
	}

	// Token: 0x04000020 RID: 32
	public const int int_0 = 3;

	// Token: 0x04000021 RID: 33
	[NonSerialized]
	string string_0 = 32;
}
