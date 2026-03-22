using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using AFR.Data;

// Token: 0x0200000E RID: 14
public class GClass11
{
	// Token: 0x06000087 RID: 135 RVA: 0x0000BC60 File Offset: 0x00009E60
	public static SParameterDataSet smethod_0(string string_3, bool bool_0 = false)
	{
		SParameterDataSet sparameterDataSet;
		for (;;)
		{
			GClass11 gclass = new GClass11(string_3);
			gclass.method_10();
			for (;;)
			{
				IL_12B:
				short num = (short)384040962;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (gclass.method_8() != null)
						{
							num = (short)205193219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return sparameterDataSet;
					case 1:
						gclass.method_11();
						num = (short)1952579589;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (bool_0)
						{
							goto IL_0F;
						}
						num = (short)517800127;
						short num3 = num;
						num = (short)1616249023;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_12B;
						default:
							num = (short)1265631232;
							if (num == 0)
							{
							}
							num = (short)1604780033;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						num = (short)740884481;
						if (num == 0)
						{
						}
						sparameterDataSet.DutPortsCfg = gclass.method_8();
						num = (short)1747124228;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return sparameterDataSet;
					case 5:
						num = (short)1486684160;
						goto IL_0F;
					}
					goto Block_3;
					IL_0F:
					gclass.method_3("Hz");
					sparameterDataSet = new SParameterDataSet();
					sparameterDataSet.method_15(gclass.list_1, gclass.method_2(), gclass.list_0);
					num = (short)973668352;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:;
		}
		return sparameterDataSet;
	}

	// Token: 0x06000088 RID: 136 RVA: 0x0000BDBC File Offset: 0x00009FBC
	[CompilerGenerated]
	private string method_0()
	{
		short num = (short)2145732960;
		short num2 = num;
		num = (short)355879264;
		switch (num2 == num)
		{
		default:
			num = (short)270532608;
			num = (short)1438908417;
			if (num == 0)
			{
			}
			num = (short)279117824;
			if (num == 0)
			{
			}
			return this.string_0;
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x0000BE2C File Offset: 0x0000A02C
	[CompilerGenerated]
	private void method_1(string string_3)
	{
		short num = (short)1272840193;
		if (num == 0)
		{
		}
		num = (short)1762083166;
		short num2 = num;
		num = (short)928465246;
		switch (num2 == num)
		{
		default:
			num = (short)1577975808;
			break;
		case true:
			break;
		}
		num = (short)30408704;
		if (num == 0)
		{
		}
		this.string_0 = string_3;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00002142 File Offset: 0x00000342
	private GClass11(string string_3)
	{
		this.method_1(string_3);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000BE9C File Offset: 0x0000A09C
	[CompilerGenerated]
	private string method_2()
	{
		short num = (short)1664276498;
		short num2 = num;
		num = (short)532862994;
		switch (num2 == num)
		{
		default:
			num = (short)97386496;
			num = (short)1089863681;
			if (num == 0)
			{
			}
			num = (short)1741029376;
			if (num == 0)
			{
			}
			return this.string_1;
		}
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0000BF0C File Offset: 0x0000A10C
	[CompilerGenerated]
	private void method_3(string string_3)
	{
		short num = (short)1322647553;
		if (num == 0)
		{
		}
		num = (short)1561446205;
		short num2 = num;
		num = (short)1544210237;
		switch (num2 == num)
		{
		default:
			num = (short)705363968;
			break;
		case true:
			break;
		}
		num = (short)1849884672;
		if (num == 0)
		{
		}
		this.string_1 = string_3;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x0000BF7C File Offset: 0x0000A17C
	[CompilerGenerated]
	private int method_4()
	{
		short num = (short)930516661;
		short num2 = num;
		num = (short)716410549;
		switch (num2 == num)
		{
		default:
			num = (short)1582628864;
			num = (short)1087307777;
			if (num == 0)
			{
			}
			num = (short)1129512960;
			if (num == 0)
			{
			}
			return this.int_0;
		}
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0000BFEC File Offset: 0x0000A1EC
	[CompilerGenerated]
	private void method_5(int int_1)
	{
		short num = (short)518982940;
		short num2 = num;
		num = (short)1044581660;
		switch (num2 == num)
		{
		default:
			num = (short)1227816960;
			num = (short)576913409;
			if (num == 0)
			{
			}
			num = (short)453967872;
			if (num == 0)
			{
			}
			this.int_0 = int_1;
			return;
		}
	}

	// Token: 0x0600008F RID: 143 RVA: 0x0000C05C File Offset: 0x0000A25C
	[CompilerGenerated]
	private FDYDataFormats method_6()
	{
		short num = (short)129525754;
		short num2 = num;
		num = (short)1823434746;
		switch (num2 == num)
		{
		default:
			num = (short)1787559936;
			num = (short)2010972161;
			if (num == 0)
			{
			}
			num = (short)2016804864;
			if (num == 0)
			{
			}
			return this.fdydataFormats_0;
		}
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0000C0CC File Offset: 0x0000A2CC
	[CompilerGenerated]
	private void method_7(FDYDataFormats fdydataFormats_1)
	{
		short num = (short)574619649;
		if (num == 0)
		{
		}
		num = (short)1170986739;
		short num2 = num;
		num = (short)1252644595;
		switch (num2 == num)
		{
		default:
			num = (short)1253769216;
			break;
		case true:
			break;
		}
		num = (short)2046951424;
		if (num == 0)
		{
		}
		this.fdydataFormats_0 = fdydataFormats_1;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000C13C File Offset: 0x0000A33C
	[CompilerGenerated]
	private DutPortsMapping method_8()
	{
		short num = (short)1127602997;
		short num2 = num;
		num = (short)73390901;
		switch (num2 == num)
		{
		default:
			num = (short)670760960;
			num = (short)1373503488;
			if (num == 0)
			{
			}
			num = (short)864026625;
			if (num == 0)
			{
			}
			return this.dutPortsMapping_0;
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000C1AC File Offset: 0x0000A3AC
	[CompilerGenerated]
	private void method_9(DutPortsMapping dutPortsMapping_1)
	{
		short num = (short)533400491;
		short num2 = num;
		num = (short)1040059307;
		switch (num2 == num)
		{
		default:
			num = (short)1995636736;
			num = (short)198246401;
			if (num == 0)
			{
			}
			num = (short)1754136576;
			if (num == 0)
			{
			}
			this.dutPortsMapping_0 = dutPortsMapping_1;
			return;
		}
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0000C21C File Offset: 0x0000A41C
	private void method_10()
	{
		short num;
		for (;;)
		{
			num = (short)95092736;
			num = (short)199753728;
			switch (num)
			{
			default:
			{
				num = (short)1967239843;
				short num2 = num;
				num = (short)1411363491;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_56;
				}
				break;
			}
			}
		}
		IL_56:
		num = (short)2099838977;
		if (num == 0)
		{
		}
		num = (short)79888384;
		if (num == 0)
		{
		}
		StreamReader streamReader = new StreamReader(this.method_0());
		try
		{
			string text;
			for (;;)
			{
				text = streamReader.ReadLine();
				num = (short)142868488;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)347996192;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 8:
						num = (short)1867055131;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_416;
					case 3:
					{
						string[] array2;
						string[] array = array2[1].Split(new char[]
						{
							'[',
							',',
							']'
						});
						int int_ = int.Parse(array[1]);
						int int_2 = int.Parse(array[2]);
						this.list_0.Add(new GClass18(int_, int_2, ""));
						num = (short)1688797217;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 14:
					case 18:
						goto IL_146;
					case 5:
						goto IL_5A5;
					case 6:
						this.method_7(FDYDataFormats.MA);
						num = (short)1554972676;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						string[] array3 = text.Split(new char[]
						{
							' '
						}, StringSplitOptions.RemoveEmptyEntries);
						num = (short)975896587;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (!text.Equals("VAR_LIST_BEGIN"))
						{
							num = (short)1760034846;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_416;
					case 10:
						if (text == null)
						{
							num = (short)603521029;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1627258901;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						string[] array3;
						if (array3.Length != 4)
						{
							num = (short)752156696;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.method_5(int.Parse(array3[3]));
						num = (short)566165532;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						string a;
						if (a == "DB")
						{
							num = (short)2135752719;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1508704285;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						num = (short)559808538;
						num3 = (int)((IntPtr)num);
						continue;
					case 15:
						this.method_7(FDYDataFormats.DB);
						num = (short)1857159182;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_5CC;
					case 17:
					{
						string[] array2;
						if (array2[1].Contains("S"))
						{
							num = (short)309198848;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_146;
					}
					case 19:
						if (text.Contains("VAR"))
						{
							num = (short)1468858381;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BE;
					case 20:
					{
						string[] array2 = text.Split(new char[]
						{
							' '
						}, StringSplitOptions.RemoveEmptyEntries);
						num = (short)243793937;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						if (this.method_4() <= 0)
						{
							num = (short)1783627799;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1309016080;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
					case 33:
					{
						string[] array2;
						string a = array2[2].ToUpper().Substring(0, 2);
						num = (short)1582694412;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_5B0;
					case 24:
						goto IL_5BB;
					case 25:
						if (text.Contains("MAG"))
						{
							num = (short)1592918023;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BE;
					case 26:
						if (text.Contains("FREQ"))
						{
							num = (short)864878626;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BE;
					case 27:
						if (text == null)
						{
							num = (short)472449026;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = text.ToUpper().Trim();
						num = (short)1551630355;
						num3 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_1BE;
					case 29:
					{
						string a;
						if (a == "MA")
						{
							num = (short)1795424262;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.method_7(FDYDataFormats.RI);
						num = (short)1939341330;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						text = streamReader.ReadLine();
						num = (short)729350145;
						num3 = (int)((IntPtr)num);
						continue;
					case 31:
						if (text.StartsWith("DATA "))
						{
							num = (short)203030548;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_146;
					case 32:
					{
						string[] array2;
						if (array2[1].Contains(","))
						{
							num = (short)507904003;
							num3 = (int)((IntPtr)num);
							continue;
						}
						string string_ = array2[1].Trim();
						this.list_0.Add(new GClass18(string_));
						num = (short)1422065686;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						num = (short)2133393433;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_146:
					num = (short)1076363273;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1BE:
					num = (short)1791885343;
					num3 = (int)((IntPtr)num);
					continue;
					IL_416:
					num = (short)635305994;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_5A5:
			throw new Exception("Can not find keyword \"VAR_LIST_BEGIN\".");
			IL_5B0:
			throw new Exception("Can not get number of frequency points.");
			IL_5BB:
			throw new Exception("Can not parse line : " + text);
			IL_5CC:;
		}
		finally
		{
			num = (short)450494465;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					((IDisposable)streamReader).Dispose();
					num = (short)232914946;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_626;
				}
				if (streamReader == null)
				{
					break;
				}
				num = (short)1266483200;
				num3 = (int)((IntPtr)num);
			}
			IL_626:;
		}
		this.method_9(DutPortsMapping.smethod_9(this.method_0()));
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0000C880 File Offset: 0x0000AA80
	private void method_11()
	{
		short num;
		for (;;)
		{
			num = (short)806682624;
			num = (short)1906966528;
			switch (num)
			{
			default:
			{
				num = (short)573977686;
				short num2 = num;
				num = (short)52900950;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_56;
				}
				break;
			}
			}
		}
		IL_56:
		num = (short)128385024;
		if (num == 0)
		{
		}
		StreamReader streamReader = new StreamReader(this.method_0());
		try
		{
			int num4;
			int num5;
			for (;;)
			{
				string text = streamReader.ReadLine();
				num = (short)540344321;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)2019819534;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 51:
						num = (short)1414922274;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1168834565;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
					case 35:
						num = (short)977600519;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						if (text != null)
						{
							num = (short)198049794;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_97D;
					case 5:
						if (!text.Equals("VAR_LIST_BEGIN"))
						{
							num = (short)801374267;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5DF;
					case 6:
						goto IL_988;
					case 7:
						if (text == null)
						{
							num = (short)1751646246;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = text.Trim().ToUpper();
						num = (short)1038942220;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						if (num4 != this.method_4())
						{
							num = (short)1531707442;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)704315418;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						if (this.list_1.Count != this.method_4())
						{
							num = (short)1513816121;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num5 = 0;
						num = (short)1869545483;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_5DF;
					case 11:
					case 26:
						num = (short)80347164;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
						if (!(text == "BEGIN"))
						{
							num = (short)1866334235;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_297;
					case 13:
						if (!text.StartsWith("#"))
						{
							num = (short)1607925760;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5DF;
					case 14:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)1996816413;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5DF;
					case 15:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)1777205293;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_280;
					case 16:
					case 40:
						goto IL_280;
					case 17:
						num = (short)1533280269;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						num = (short)573702159;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
					case 36:
					case 53:
					case 55:
					{
						Complex complex_;
						this.list_0[num5].method_7(complex_);
						num = (short)815792144;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (!text.StartsWith("!"))
						{
							num = (short)971702289;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5DF;
					case 21:
						if (text == null)
						{
							num = (short)699400222;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = streamReader.ReadLine();
						num = (short)84934712;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						num = (short)1642397727;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
						goto IL_8E4;
					case 24:
						if (text == null)
						{
							num = (short)1143210023;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = streamReader.ReadLine();
						num = (short)1627717686;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						FDYDataFormats fdydataFormats;
						switch (fdydataFormats)
						{
						case FDYDataFormats.MA:
						{
							double num6 = num6 * 3.141592653589793 / 180.0;
							double num7;
							Complex complex_ = Complex.FromPolarCoordinates(num7, num6);
							num = (short)587923492;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case FDYDataFormats.DB:
						{
							double num7 = Math.Pow(10.0, num7 / 20.0);
							double num6 = num6 * 3.141592653589793 / 180.0;
							Complex complex_ = Complex.FromPolarCoordinates(num7, num6);
							num = (short)2073034771;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case FDYDataFormats.RI:
						{
							double num6;
							double num7;
							Complex complex_ = new Complex(num7, num6);
							num = (short)175570997;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1045430330;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 27:
						text = streamReader.ReadLine();
						num = (short)1517355043;
						num3 = (int)((IntPtr)num);
						continue;
					case 28:
						if (num5 >= this.list_0.Count)
						{
							num = (short)1498218542;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = streamReader.ReadLine();
						num = (short)480641027;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
						this.list_1.Add(double.Parse(text));
						num = (short)1988755466;
						num3 = (int)((IntPtr)num);
						continue;
					case 30:
						goto IL_363;
					case 31:
						if (!text.StartsWith("!"))
						{
							num = (short)1945239584;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_280;
					case 32:
						num = (short)2555946;
						num3 = (int)((IntPtr)num);
						continue;
					case 33:
						if (!text.Equals("VAR_LIST_END"))
						{
							num = (short)1476722740;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_363;
					case 34:
						if (text == null)
						{
							num = (short)992608299;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = text.Trim().ToUpper();
						num = (short)1192034351;
						num3 = (int)((IntPtr)num);
						continue;
					case 37:
						if (text != "BEGIN")
						{
							num = (short)1011548183;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num4 = 0;
						num = (short)256639016;
						num3 = (int)((IntPtr)num);
						continue;
					case 38:
						goto IL_297;
					case 39:
						goto IL_245;
					case 41:
						goto IL_90A;
					case 42:
						if (!text.StartsWith("#"))
						{
							num = (short)1932722194;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_280;
					case 43:
						goto IL_1A4;
					case 44:
						if (!(text == "END"))
						{
							num = (short)1158807574;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_245;
					case 45:
					{
						num4++;
						string[] array = text.Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries);
						double num7 = double.Parse(array[0]);
						double num6 = double.Parse(array[1]);
						Complex complex_ = Complex.One;
						FDYDataFormats fdydataFormats = this.method_6();
						num = (short)1920008217;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 46:
						num = (short)99483654;
						num3 = (int)((IntPtr)num);
						continue;
					case 47:
						if (!text.Equals("VAR_LIST_BEGIN"))
						{
							num = (short)439746608;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A4;
					case 48:
						text = streamReader.ReadLine();
						num = (short)459014195;
						num3 = (int)((IntPtr)num);
						continue;
					case 49:
						goto IL_915;
					case 50:
						goto IL_93B;
					case 52:
						num = (short)821362708;
						num3 = (int)((IntPtr)num);
						continue;
					case 54:
						if (text == null)
						{
							num = (short)580583473;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = text.Trim().ToUpper();
						num = (short)1651048492;
						num3 = (int)((IntPtr)num);
						continue;
					case 56:
						if (text == null)
						{
							num = (short)860684329;
							num3 = (int)((IntPtr)num);
							continue;
						}
						text = text.Trim().ToUpper();
						num = (short)2013659169;
						num3 = (int)((IntPtr)num);
						continue;
					case 57:
						goto IL_972;
					case 58:
						num = (short)1283260471;
						num3 = (int)((IntPtr)num);
						continue;
					case 59:
						goto IL_97D;
					}
					break;
					IL_1A4:
					num = (short)1816526852;
					num3 = (int)((IntPtr)num);
					continue;
					IL_245:
					num = (short)1672937480;
					num3 = (int)((IntPtr)num);
					continue;
					IL_280:
					num = (short)1819344920;
					num3 = (int)((IntPtr)num);
					continue;
					IL_297:
					num = (short)277020709;
					num3 = (int)((IntPtr)num);
					continue;
					IL_363:
					num = (short)391839753;
					num3 = (int)((IntPtr)num);
					continue;
					IL_5DF:
					num = (short)1305739285;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_8E4:
			throw new Exception("Can not find BEGIN of data for parameter " + this.list_0[num5].String_0 + ".");
			IL_90A:
			throw new Exception("Can not find keyword \"VAR_LIST_END\".");
			IL_915:
			throw new Exception("Can not find END of data for parameter " + this.list_0[num5].String_0 + ".");
			IL_93B:
			throw new Exception(string.Format("Lack of data for parameter {0}, only read {} points which should be {} points." + this.list_0[num5].String_0, num4, this.method_4()));
			IL_972:
			throw new Exception("Frequency data dose not match number of frequency points.");
			IL_97D:
			throw new Exception("Can not find keyword \"VAR_LIST_BEGIN\".");
			IL_988:;
		}
		finally
		{
			num = (short)1189806081;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					((IDisposable)streamReader).Dispose();
					num = (short)2146500610;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_9E2;
				}
				if (streamReader == null)
				{
					break;
				}
				num = (short)1380712448;
				num3 = (int)((IntPtr)num);
			}
			IL_9E2:;
		}
		num = (short)1496907777;
		if (num == 0)
		{
		}
	}

	// Token: 0x04000025 RID: 37
	private const double double_0 = 3.141592653589793;

	// Token: 0x04000026 RID: 38
	[CompilerGenerated]
	private string string_0;

	// Token: 0x04000027 RID: 39
	[CompilerGenerated]
	private string string_1;

	// Token: 0x04000028 RID: 40
	private List<GClass18> list_0 = new List<GClass18>();

	// Token: 0x04000029 RID: 41
	[CompilerGenerated]
	private int int_0;

	// Token: 0x0400002A RID: 42
	private List<double> list_1 = new List<double>();

	// Token: 0x0400002B RID: 43
	[CompilerGenerated]
	private FDYDataFormats fdydataFormats_0;

	// Token: 0x0400002C RID: 44
	[CompilerGenerated]
	private DutPortsMapping dutPortsMapping_0;

	// Token: 0x0400002D RID: 45
	[NonSerialized]
	string string_2 = 32;
}
