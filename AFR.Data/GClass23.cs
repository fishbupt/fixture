using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AFR.Data;

// Token: 0x0200001B RID: 27
public class GClass23
{
	// Token: 0x06000155 RID: 341 RVA: 0x0001C4CC File Offset: 0x0001A6CC
	public static SParameterDataSet smethod_0(string string_3, bool bool_0, bool bool_1 = false, bool bool_2 = false)
	{
		SParameterDataSet sparameterDataSet;
		for (;;)
		{
			GClass23 gclass = new GClass23(string_3);
			gclass.method_22(bool_0);
			short num = (short)482607109;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					sparameterDataSet.DutPortsCfg = gclass.method_10();
					num = (short)1158348801;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				case 6:
					return sparameterDataSet;
				case 2:
				{
					if (gclass.method_10() != null)
					{
						num = (short)1717698560;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)922449604;
					short num3 = num;
					num = (short)1851160260;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_70;
					default:
						num = (short)257753088;
						if (num == 0)
						{
						}
						num = (short)1456537600;
						sparameterDataSet.method_3();
						num = (short)699072518;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_30;
				case 4:
					goto IL_70;
				case 5:
					num = (short)376635393;
					if (num == 0)
					{
					}
					if (!bool_2)
					{
						num = (short)1780416516;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_30;
				}
				break;
				IL_30:
				sparameterDataSet = new SParameterDataSet();
				sparameterDataSet.method_15(gclass.list_1, gclass.method_4(), gclass.list_0);
				sparameterDataSet.SystemZ0 = gclass.method_12();
				num = (short)193200130;
				num2 = (int)((IntPtr)num);
				continue;
				IL_70:
				gclass.method_33(bool_1);
				num = (short)79167491;
				num2 = (int)((IntPtr)num);
			}
		}
		return sparameterDataSet;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0001C64C File Offset: 0x0001A84C
	public int method_0()
	{
		short num = (short)1262682113;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			num = (short)1718903134;
			short num3 = num;
			num = (short)538992990;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_57;
			default:
				goto IL_57;
			}
			IL_16:
			string extension = Path.GetExtension(this.method_1());
			Regex regex = new Regex("\\d+");
			this.int_0 = int.Parse(regex.Match(extension).Value);
			num = (short)1174405122;
			num2 = (int)((IntPtr)num);
			continue;
			IL_57:
			num = (short)1934295040;
			if (num == 0)
			{
			}
			num = (short)683540481;
			if (num == 0)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_16;
			default:
				if (this.int_0 != 0)
				{
					goto IL_E0;
				}
				num = (short)1519255552;
				num2 = (int)((IntPtr)num);
				break;
			case 2:
				goto IL_D7;
			}
		}
		IL_D7:
		num = (short)608632832;
		IL_E0:
		return this.int_0;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0001C740 File Offset: 0x0001A940
	[CompilerGenerated]
	private string method_1()
	{
		short num = (short)99066324;
		short num2 = num;
		num = (short)225092052;
		switch (num2 == num)
		{
		default:
			num = (short)981401600;
			break;
		case true:
			break;
		}
		num = (short)1293484033;
		if (num == 0)
		{
		}
		num = (short)1901199360;
		if (num == 0)
		{
		}
		return this.string_0;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0001C7B0 File Offset: 0x0001A9B0
	[CompilerGenerated]
	private void method_2(string string_3)
	{
		short num = (short)836698113;
		if (num == 0)
		{
		}
		num = (short)703660032;
		num = (short)1210678351;
		short num2 = num;
		num = (short)814644303;
		switch (num2 == num)
		{
		default:
			num = (short)67108864;
			if (num == 0)
			{
			}
			this.string_0 = string_3;
			return;
		}
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000226A File Offset: 0x0000046A
	public GClass23(string string_3)
	{
		this.method_2(string_3);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0001C820 File Offset: 0x0001AA20
	public GClass18[] method_3()
	{
		short num = (short)996136704;
		short num2 = num;
		num = (short)2093602560;
		switch (num2 == num)
		{
		default:
			num = (short)34013184;
			break;
		case true:
			break;
		}
		num = (short)1378156545;
		if (num == 0)
		{
		}
		num = (short)1791885312;
		if (num == 0)
		{
		}
		return this.list_0.ToArray();
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0001C894 File Offset: 0x0001AA94
	[CompilerGenerated]
	public string method_4()
	{
		short num = (short)898654334;
		short num2 = num;
		num = (short)1991860350;
		switch (num2 == num)
		{
		default:
			num = (short)304087040;
			break;
		case true:
			break;
		}
		num = (short)894959617;
		if (num == 0)
		{
		}
		num = (short)1051000832;
		if (num == 0)
		{
		}
		return this.string_1;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0001C904 File Offset: 0x0001AB04
	[CompilerGenerated]
	private void method_5(string string_3)
	{
		short num = (short)2060648449;
		if (num == 0)
		{
		}
		num = (short)1990852608;
		num = (short)961965643;
		short num2 = num;
		num = (short)1245802059;
		switch (num2 == num)
		{
		default:
			num = (short)1425866752;
			if (num == 0)
			{
			}
			this.string_1 = string_3;
			return;
		}
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0001C974 File Offset: 0x0001AB74
	public double[] method_6()
	{
		short num = (short)958628703;
		short num2 = num;
		num = (short)1334018911;
		switch (num2 == num)
		{
		default:
			num = (short)1012006912;
			break;
		case true:
			break;
		}
		num = (short)1736376320;
		if (num == 0)
		{
		}
		num = (short)1189740545;
		if (num == 0)
		{
		}
		return this.list_1.ToArray();
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
	[CompilerGenerated]
	public FDYDataFormats method_7()
	{
		short num = (short)733206418;
		short num2 = num;
		num = (short)1019205522;
		switch (num2 == num)
		{
		default:
			num = (short)1480654848;
			break;
		case true:
			break;
		}
		num = (short)1353646081;
		if (num == 0)
		{
		}
		num = (short)1702690816;
		if (num == 0)
		{
		}
		return this.fdydataFormats_0;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0001CA58 File Offset: 0x0001AC58
	[CompilerGenerated]
	private void method_8(FDYDataFormats fdydataFormats_1)
	{
		short num = (short)213750561;
		short num2 = num;
		num = (short)1446548257;
		switch (num2 == num)
		{
		default:
			num = (short)548274176;
			break;
		case true:
			break;
		}
		num = (short)82378752;
		if (num == 0)
		{
		}
		num = (short)418119681;
		if (num == 0)
		{
		}
		this.fdydataFormats_0 = fdydataFormats_1;
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0001CAC8 File Offset: 0x0001ACC8
	public void method_9(FDYDataFormats fdydataFormats_1)
	{
		short num = (short)888356340;
		short num2 = num;
		num = (short)133840372;
		switch (num2 == num)
		{
		default:
			num = (short)1957494784;
			break;
		case true:
			break;
		}
		num = (short)181927937;
		if (num == 0)
		{
		}
		num = (short)2093940736;
		if (num == 0)
		{
		}
		this.method_8(fdydataFormats_1);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0001CB38 File Offset: 0x0001AD38
	[CompilerGenerated]
	public DutPortsMapping method_10()
	{
		short num = (short)1368825465;
		short num2 = num;
		num = (short)55811705;
		switch (num2 == num)
		{
		default:
			num = (short)1320288256;
			break;
		case true:
			break;
		}
		num = (short)999948289;
		if (num == 0)
		{
		}
		num = (short)1898119168;
		if (num == 0)
		{
		}
		return this.dutPortsMapping_0;
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0001CBA8 File Offset: 0x0001ADA8
	[CompilerGenerated]
	private void method_11(DutPortsMapping dutPortsMapping_1)
	{
		short num = (short)1591120800;
		short num2 = num;
		num = (short)1551274912;
		switch (num2 == num)
		{
		default:
			num = (short)1061158912;
			break;
		case true:
			break;
		}
		num = (short)1296171009;
		if (num == 0)
		{
		}
		num = (short)2050228224;
		if (num == 0)
		{
		}
		this.dutPortsMapping_0 = dutPortsMapping_1;
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0001CC18 File Offset: 0x0001AE18
	[CompilerGenerated]
	public double method_12()
	{
		short num = (short)649136242;
		short num2 = num;
		num = (short)243140722;
		switch (num2 == num)
		{
		default:
			num = (short)533463040;
			break;
		case true:
			break;
		}
		num = (short)802684928;
		if (num == 0)
		{
		}
		num = (short)451543041;
		if (num == 0)
		{
		}
		return this.double_1;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0001CC88 File Offset: 0x0001AE88
	[CompilerGenerated]
	private void method_13(double double_2)
	{
		short num = (short)166240953;
		short num2 = num;
		num = (short)748790457;
		switch (num2 == num)
		{
		default:
			num = (short)1377239040;
			break;
		case true:
			break;
		}
		num = (short)920322049;
		if (num == 0)
		{
		}
		num = (short)343474176;
		if (num == 0)
		{
		}
		this.double_1 = double_2;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0001CCF8 File Offset: 0x0001AEF8
	public bool method_14()
	{
		short num = (short)106168320;
		switch (num)
		{
		default:
		{
			num = (short)170196996;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					Regex regex = new Regex("\\[[a-zA-Z]{1,}\\]");
					int num3 = 0;
					StreamReader streamReader = new StreamReader(this.method_1());
					break;
				}
				case 1:
					if (this.nullable_0 == null)
					{
						num = (short)1809973250;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4F;
				case 2:
					goto IL_34A;
				case 3:
					try
					{
						for (;;)
						{
							StreamReader streamReader;
							string text = streamReader.ReadLine();
							num = (short)1507917839;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_2E7;
								case 1:
									goto IL_2EC;
								case 2:
									num = (short)1045823497;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									int num3;
									num3++;
									num = (short)158072838;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									Regex regex;
									if (!regex.Match(text).Success)
									{
										num = (short)886243331;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_136;
								}
								case 5:
									if (text != null)
									{
										num = (short)982581258;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_FB;
								case 6:
									goto IL_136;
								case 7:
									this.nullable_0 = new bool?(true);
									num = (short)1166278657;
									num2 = (int)((IntPtr)num);
									continue;
								case 8:
								{
									int num3;
									if (num3 >= 3)
									{
										num = (short)1088880654;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)6815755;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 9:
									if (this.method_31(text))
									{
										num = (short)1584594951;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_136;
								case 10:
									num = (short)779616264;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
									if (text.StartsWith("!"))
									{
										num = (short)389349378;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1510998028;
									num2 = (int)((IntPtr)num);
									continue;
								case 12:
									if (!text.StartsWith("#"))
									{
										num = (short)1427111952;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_136;
								case 13:
								case 15:
									num = (short)835584005;
									num2 = (int)((IntPtr)num);
									continue;
								case 14:
									goto IL_FB;
								case 16:
									num = (short)374931460;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
								IL_FB:
								num = (short)1399586816;
								num2 = (int)((IntPtr)num);
								continue;
								IL_136:
								text = streamReader.ReadLine();
								num = (short)1080819725;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_2E7:
						IL_2EC:
						goto IL_3C3;
					}
					finally
					{
						num = (short)896139265;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StreamReader streamReader;
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num = (short)2007891970;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_349;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)210173952;
							num2 = (int)((IntPtr)num);
						}
						IL_349:;
					}
					goto IL_34A;
					IL_3C3:
					num = (short)176619521;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_A2;
				case 5:
					goto IL_4F;
				default:
					goto IL_A2;
				}
				IL_8E:
				num = (short)1249771523;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4F:
				num = (short)370212864;
				num = (short)2072450785;
				short num4 = num;
				num = (short)2099320545;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_8E;
				}
				break;
				IL_34A:
				this.nullable_0 = new bool?(false);
				num = (short)1273036801;
				if (num == 0)
				{
				}
				num = (short)1207566341;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A2:
				if (this.nullable_0 != null)
				{
					goto IL_4F;
				}
				num = (short)642646016;
				num2 = (int)((IntPtr)num);
			}
			num = (short)1055784960;
			if (num == 0)
			{
			}
			return this.nullable_0.Value;
		}
		}
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0001D118 File Offset: 0x0001B318
	public bool method_15()
	{
		short num = (short)942014464;
		switch (num)
		{
		default:
		{
			num = (short)595001348;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					Regex regex = new Regex("\\[[a-zA-Z]{1,}\\]");
					int num3 = 0;
					StreamReader streamReader = new StreamReader(this.method_1());
					break;
				}
				case 1:
					if (this.nullable_1 == null)
					{
						num = (short)1111162882;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4F;
				case 2:
					goto IL_4EE;
				case 3:
					try
					{
						for (;;)
						{
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							StreamReader streamReader;
							string text = streamReader.ReadLine();
							num = (short)1157890075;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (text.StartsWith("!"))
									{
										num = (short)249692176;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1010106370;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									if (text.Contains("$DIFF_PORT_MAP:"))
									{
										num = (short)1812725779;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_30A;
								case 2:
									if (!text.StartsWith("#"))
									{
										num = (short)1378746378;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_1F4;
								case 3:
									flag = true;
									num = (short)1378615317;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
									goto IL_185;
								case 5:
									flag4 = true;
									num = (short)1066467354;
									num2 = (int)((IntPtr)num);
									continue;
								case 6:
									goto IL_149;
								case 7:
									num = (short)840630287;
									num2 = (int)((IntPtr)num);
									continue;
								case 8:
									goto IL_30A;
								case 9:
								{
									Regex regex;
									if (!regex.Match(text).Success)
									{
										num = (short)281214998;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_1F4;
								}
								case 10:
									num = (short)1222967305;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
									goto IL_48B;
								case 12:
								case 27:
									num = (short)1458700313;
									num2 = (int)((IntPtr)num);
									continue;
								case 13:
									if (text.Contains("$PORT_MAP:"))
									{
										num = (short)823328773;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_117;
								case 14:
									flag2 = true;
									num = (short)559742980;
									num2 = (int)((IntPtr)num);
									continue;
								case 15:
								{
									int num3;
									if (num3 >= 3)
									{
										num = (short)1200685062;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)2074673152;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 16:
									text = text.ToUpper();
									num = (short)1015152668;
									num2 = (int)((IntPtr)num);
									continue;
								case 17:
									if (flag && flag2 && flag3 && flag4)
									{
										num = (short)981925911;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_1F4;
								case 18:
									goto IL_1F4;
								case 19:
									flag3 = true;
									num = (short)26542088;
									num2 = (int)((IntPtr)num);
									continue;
								case 20:
									goto IL_490;
								case 21:
									goto IL_E9;
								case 22:
								{
									int num3;
									num3++;
									num = (short)857604114;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 23:
									this.nullable_1 = new bool?(true);
									num = (short)22282251;
									num2 = (int)((IntPtr)num);
									continue;
								case 24:
									if (text.Contains("$NUMBER_PORTS:"))
									{
										num = (short)488243214;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_185;
								case 25:
									if (text != null)
									{
										num = (short)549519367;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_149;
								case 26:
									goto IL_117;
								case 28:
									if (text.Contains("$DUT_CFG_DESC:"))
									{
										num = (short)613220355;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_E9;
								}
								break;
								IL_E9:
								num = (short)44761112;
								num2 = (int)((IntPtr)num);
								continue;
								IL_117:
								num = (short)1816330257;
								num2 = (int)((IntPtr)num);
								continue;
								IL_149:
								num = (short)415957012;
								num2 = (int)((IntPtr)num);
								continue;
								IL_185:
								num = (short)1357578241;
								num2 = (int)((IntPtr)num);
								continue;
								IL_1F4:
								text = streamReader.ReadLine();
								num = (short)1111556108;
								num2 = (int)((IntPtr)num);
								continue;
								IL_30A:
								num = (short)85917709;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_48B:
						IL_490:
						goto IL_556;
					}
					finally
					{
						num = (short)1563099137;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StreamReader streamReader;
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num = (short)419102722;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_4ED;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)830799872;
							num2 = (int)((IntPtr)num);
						}
						IL_4ED:;
					}
					goto IL_4EE;
					IL_556:
					num = (short)2144993281;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_99;
				case 5:
					goto IL_4F;
				default:
					goto IL_99;
				}
				IL_85:
				num = (short)1693450243;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4F:
				num = (short)1030826963;
				short num4 = num;
				num = (short)603466707;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_85;
				case 1:
					goto IL_576;
				}
				break;
				IL_4EE:
				this.nullable_1 = new bool?(false);
				num = (short)1297350661;
				num2 = (int)((IntPtr)num);
				continue;
				IL_99:
				if (this.nullable_1 != null)
				{
					goto IL_4F;
				}
				num = (short)1726349312;
				num2 = (int)((IntPtr)num);
			}
			num = (short)1870528512;
			IL_576:
			num = (short)418971649;
			if (num == 0)
			{
			}
			num = (short)1823014912;
			if (num == 0)
			{
			}
			return this.nullable_1.Value;
		}
		}
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
	public bool method_16()
	{
		short num = (short)1680211968;
		switch (num)
		{
		default:
		{
			num = (short)1126694916;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					Regex regex = new Regex("\\[[a-zA-Z]{1,}\\]");
					int num3 = 0;
					StreamReader streamReader = new StreamReader(this.method_1());
					goto IL_391;
				}
				case 1:
				{
					num = (short)1845006736;
					short num4 = num;
					num = (short)507285904;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_391;
					default:
						num = (short)335413248;
						if (num == 0)
						{
						}
						if (this.nullable_2 == null)
						{
							num = (short)523042818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3E3;
					}
					break;
				}
				case 2:
					goto IL_308;
				case 3:
					try
					{
						for (;;)
						{
							StreamReader streamReader;
							string text = streamReader.ReadLine();
							num = (short)1089994767;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_2A5;
								case 1:
									goto IL_2AA;
								case 2:
									num = (short)1098252297;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									int num3;
									num3++;
									num = (short)469041158;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									Regex regex;
									if (!regex.Match(text).Success)
									{
										num = (short)86573059;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_F4;
								}
								case 5:
									if (text != null)
									{
										num = (short)605224970;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_B9;
								case 6:
									goto IL_F4;
								case 7:
									this.nullable_2 = new bool?(true);
									num = (short)1880555521;
									num2 = (int)((IntPtr)num);
									continue;
								case 8:
								{
									int num3;
									if (num3 >= 3)
									{
										num = (short)1790509070;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)629997579;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 9:
									if (this.method_32(text))
									{
										num = (short)1119223815;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_F4;
								case 10:
									num = (short)1131937800;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
									if (text.StartsWith("!"))
									{
										num = (short)259653634;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1991180300;
									num2 = (int)((IntPtr)num);
									continue;
								case 12:
									if (!text.StartsWith("#"))
									{
										num = (short)234225680;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_F4;
								case 13:
								case 15:
									num = (short)858128389;
									num2 = (int)((IntPtr)num);
									continue;
								case 14:
									goto IL_B9;
								case 16:
									num = (short)1215168516;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
								IL_B9:
								num = (short)1564672000;
								num2 = (int)((IntPtr)num);
								continue;
								IL_F4:
								text = streamReader.ReadLine();
								num = (short)1868955661;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_2A5:
						IL_2AA:
						goto IL_3C3;
					}
					finally
					{
						num = (short)33685505;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StreamReader streamReader;
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num = (short)1907490818;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_307;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)1510408192;
							num2 = (int)((IntPtr)num);
						}
						IL_307:;
					}
					goto IL_308;
					IL_3C3:
					num = (short)719912960;
					num = (short)2029649921;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)1345781761;
					if (num == 0)
					{
					}
					break;
				case 5:
					goto IL_3E3;
				}
				if (this.nullable_2 == null)
				{
					num = (short)37289984;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_308:
				this.nullable_2 = new bool?(false);
				num = (short)1674444805;
				num2 = (int)((IntPtr)num);
				continue;
				IL_391:
				num = (short)7274499;
				num2 = (int)((IntPtr)num);
			}
			IL_3E3:
			return this.nullable_2.Value;
		}
		}
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0001DAFC File Offset: 0x0001BCFC
	public bool method_17()
	{
		short num = (short)1944977408;
		switch (num)
		{
		default:
		{
			num = (short)1684865025;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.nullable_3 = new bool?(false);
					num = (short)1755643907;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_382;
				case 2:
				{
					Regex regex = new Regex("\\[[a-zA-Z]{1,}\\]");
					int num3 = 0;
					StreamReader streamReader = new StreamReader(this.method_1());
					goto IL_350;
				}
				case 3:
					goto IL_3E0;
				case 4:
					break;
				case 5:
					try
					{
						for (;;)
						{
							StreamReader streamReader;
							string text = streamReader.ReadLine();
							num = (short)1475805196;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									int num3;
									if (num3 >= 3)
									{
										num = (short)1930362887;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1511522310;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 1:
									this.nullable_3 = new bool?(true);
									num = (short)1131085826;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_27B;
								case 3:
									if (text != null)
									{
										num = (short)602341384;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_123;
								case 4:
								{
									int num3;
									num3++;
									num = (short)654311438;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
									if (!text.StartsWith("#"))
									{
										num = (short)1859715082;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_9B;
								case 6:
									if (text.StartsWith("!"))
									{
										num = (short)1192034320;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1518927877;
									num2 = (int)((IntPtr)num);
									continue;
								case 7:
									goto IL_123;
								case 8:
									num = (short)1265893376;
									num2 = (int)((IntPtr)num);
									continue;
								case 9:
								case 12:
									num = (short)943718403;
									num2 = (int)((IntPtr)num);
									continue;
								case 10:
									num = (short)1438056461;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
									goto IL_280;
								case 13:
								{
									Regex regex;
									if (!regex.Match(text).Success)
									{
										num = (short)1812135940;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_9B;
								}
								case 14:
									goto IL_9B;
								case 15:
									if (text.Contains("SKRF"))
									{
										num = (short)936968193;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_9B;
								case 16:
									text = text.ToUpper();
									num = (short)1715798031;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
								IL_9B:
								text = streamReader.ReadLine();
								num = (short)2050359305;
								num2 = (int)((IntPtr)num);
								continue;
								IL_123:
								num = (short)1691877387;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_27B:
						IL_280:
						goto IL_3C9;
					}
					finally
					{
						num = (short)115933185;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StreamReader streamReader;
							switch (num2)
							{
							case 0:
								((IDisposable)streamReader).Dispose();
								num = (short)1524826114;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_2DD;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)879427584;
							num2 = (int)((IntPtr)num);
						}
						IL_2DD:;
					}
					break;
					IL_3C9:
					num = (short)1471873028;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_382;
				}
				num = (short)395247616;
				num = (short)464659516;
				short num4 = num;
				num = (short)2035491900;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_350:
					num = (short)1800339461;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					num = (short)558563328;
					if (num == 0)
					{
					}
					if (this.nullable_3 == null)
					{
						num = (short)799014912;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3E0;
				}
				IL_382:
				if (this.nullable_3 != null)
				{
					break;
				}
				num = (short)1446969346;
				num2 = (int)((IntPtr)num);
			}
			IL_3E0:
			num = (short)1144324097;
			if (num == 0)
			{
			}
			return this.nullable_3.Value;
		}
		}
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0001DF24 File Offset: 0x0001C124
	public bool method_18()
	{
		short num = (short)910884864;
		switch (num)
		{
		default:
		{
			num = (short)1379139589;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				string[] array;
				List<string> list;
				string[] array2;
				switch (num2)
				{
				case 0:
					if (array.Length == 3)
					{
						num = (short)448856071;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 1:
				case 2:
					goto IL_1EF;
				case 3:
					if (list.Count != 2)
					{
						num = (short)568131593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_137;
				case 4:
				{
					num = (short)1338039512;
					short num3 = num;
					num = (short)2037701848;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_137;
					}
					goto Block_3;
				}
				case 5:
					goto IL_BE;
				case 6:
					if (array2.Length == 3)
					{
						num = (short)1696268296;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 7:
					num = (short)1267400710;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					this.nullable_4 = new bool?(true);
					num = (short)861339650;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return false;
				default:
					goto IL_BE;
				}
				num = (short)461963265;
				if (num == 0)
				{
				}
				this.nullable_4 = new bool?(false);
				num = (short)1172307969;
				num2 = (int)((IntPtr)num);
				continue;
				IL_BE:
				if (this.nullable_4 != null)
				{
					num = (short)1001521156;
					num2 = (int)((IntPtr)num);
					continue;
				}
				list = this.method_34(2);
				num = (short)1192493059;
				num2 = (int)((IntPtr)num);
				continue;
				IL_137:
				num = (short)252706816;
				char[] separator = new char[]
				{
					' ',
					'\t'
				};
				array = list[0].Split(separator, StringSplitOptions.RemoveEmptyEntries);
				array2 = list[1].Split(separator, StringSplitOptions.RemoveEmptyEntries);
				num = (short)946536448;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			goto IL_1FB;
			IL_1EF:
			return this.nullable_4.Value;
			IL_1FB:
			num = (short)602865664;
			if (num == 0)
			{
			}
			return this.nullable_4.Value;
		}
		}
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0001E14C File Offset: 0x0001C34C
	public bool method_19()
	{
		short num = (short)2069037056;
		switch (num)
		{
		default:
		{
			num = (short)1384841221;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				string[] array;
				List<string> list;
				string[] array2;
				switch (num2)
				{
				case 0:
					if (array.Length == 9)
					{
						num = (short)1052573703;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 1:
				case 2:
					goto IL_1F1;
				case 3:
					if (list.Count != 2)
					{
						num = (short)328138761;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_141;
				case 4:
				{
					num = (short)278462465;
					if (num == 0)
					{
					}
					num = (short)2139259713;
					short num3 = num;
					num = (short)2042331969;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_141;
					}
					goto Block_3;
				}
				case 5:
					goto IL_B7;
				case 6:
					if (array2.Length == 9)
					{
						num = (short)558497800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 7:
					num = (short)1235484678;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)387973120;
					this.nullable_5 = new bool?(true);
					num = (short)940900354;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return false;
				default:
					goto IL_B7;
				}
				this.nullable_5 = new bool?(false);
				num = (short)582549505;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B7:
				if (this.nullable_5 != null)
				{
					num = (short)1129512964;
					num2 = (int)((IntPtr)num);
					continue;
				}
				list = this.method_34(2);
				num = (short)639696899;
				num2 = (int)((IntPtr)num);
				continue;
				IL_141:
				char[] separator = new char[]
				{
					' ',
					'\t'
				};
				array = list[0].Split(separator, StringSplitOptions.RemoveEmptyEntries);
				array2 = list[1].Split(separator, StringSplitOptions.RemoveEmptyEntries);
				num = (short)695730176;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			goto IL_1FD;
			IL_1F1:
			return this.nullable_5.Value;
			IL_1FD:
			num = (short)1303379968;
			if (num == 0)
			{
			}
			return this.nullable_5.Value;
		}
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0001E374 File Offset: 0x0001C574
	public bool method_20()
	{
		short num = (short)1234632704;
		switch (num)
		{
		default:
		{
			num = (short)1780285451;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1943470089;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_1BB;
				case 2:
					return false;
				case 3:
					num = (short)1849819142;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)1844903937;
					if (num == 0)
					{
					}
					num = (short)140181517;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				case 7:
					goto IL_2E9;
				case 6:
				{
					string[] array;
					if (array.Length == 9)
					{
						num = (short)182386689;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 8:
					goto IL_2F5;
				case 9:
				{
					string[] array2;
					if (array2.Length == 8)
					{
						num = (short)1838415882;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					num = (short)403111948;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_155;
				case 12:
				{
					string[] array3;
					if (array3.Length == 8)
					{
						num = (short)1818689540;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 13:
				{
					string[] array4;
					if (array4.Length == 8)
					{
						num = (short)1828061187;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 14:
				{
					List<string> list;
					if (list.Count != 5)
					{
						num = (short)2094727170;
						num2 = (int)((IntPtr)num);
						continue;
					}
					char[] separator = new char[]
					{
						' ',
						'\t'
					};
					string[] array5 = list[0].Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = list[1].Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array3 = list[2].Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array4 = list[3].Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array = list[4].Split(separator, StringSplitOptions.RemoveEmptyEntries);
					num = (short)167903247;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 15:
				{
					string[] array5;
					if (array5.Length == 9)
					{
						num = (short)1040777216;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_155;
				}
				this.nullable_6 = new bool?(false);
				num = (short)30998528;
				num = (short)1064960005;
				num2 = (int)((IntPtr)num);
				continue;
				IL_155:
				if (this.nullable_6 == null)
				{
					List<string> list = this.method_34(5);
					num = (short)1720254478;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1926785347;
				short num3 = num;
				num = (short)326396227;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)364052480;
					if (num == 0)
					{
					}
					num = (short)2129920008;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_1BB:
				this.nullable_6 = new bool?(true);
				num = (short)657522695;
				num2 = (int)((IntPtr)num);
			}
			return false;
			IL_2E9:
			return this.nullable_6.Value;
			IL_2F5:
			return this.nullable_6.Value;
		}
		}
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0001E684 File Offset: 0x0001C884
	public int method_21()
	{
		short num = (short)1012924416;
		switch (num)
		{
		}
		int num3;
		for (;;)
		{
			int num2 = 0;
			num3 = 0;
			StreamReader streamReader = new StreamReader(this.method_1());
			num = (short)886112257;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					if ((num3 - 1) % 2 != 0)
					{
						num = (short)630063106;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_358;
				case 1:
					for (;;)
					{
						try
						{
							for (;;)
							{
								for (;;)
								{
									string text = streamReader.ReadLine();
									num = (short)1752891403;
									num4 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num4)
										{
										case 0:
											if (!text.StartsWith("#"))
											{
												num = (short)170524681;
												num4 = (int)((IntPtr)num);
												continue;
											}
											break;
										case 1:
											num = (short)443285504;
											num4 = (int)((IntPtr)num);
											continue;
										case 2:
										{
											string[] array = text.Split(new char[]
											{
												' ',
												'\t'
											}, StringSplitOptions.RemoveEmptyEntries);
											num = (short)1518403589;
											num4 = (int)((IntPtr)num);
											continue;
										}
										case 3:
											num = (short)1825243140;
											num4 = (int)((IntPtr)num);
											continue;
										case 4:
											goto IL_255;
										case 5:
											if (num2 == 0)
											{
												num = (short)1045757967;
												num4 = (int)((IntPtr)num);
												continue;
											}
											num = (short)20709389;
											num4 = (int)((IntPtr)num);
											continue;
										case 6:
											if (!(text == string.Empty))
											{
												num = (short)934608897;
												num4 = (int)((IntPtr)num);
												continue;
											}
											break;
										case 7:
											goto IL_25A;
										case 8:
											num = (short)1225588743;
											num4 = (int)((IntPtr)num);
											continue;
										case 9:
											num = (short)971833358;
											num4 = (int)((IntPtr)num);
											continue;
										case 11:
											if (text == null)
											{
												num = (short)32702472;
												num4 = (int)((IntPtr)num);
												continue;
											}
											text = text.Trim();
											num = (short)300351494;
											num4 = (int)((IntPtr)num);
											continue;
										case 13:
										{
											string[] array;
											if (array.Length == num2)
											{
												num = (short)485425155;
												num4 = (int)((IntPtr)num);
												continue;
											}
											num3 += array.Length;
											num = (short)765460490;
											num4 = (int)((IntPtr)num);
											continue;
										}
										case 14:
											if (!text.StartsWith("!"))
											{
												num = (short)289275906;
												num4 = (int)((IntPtr)num);
												continue;
											}
											break;
										case 15:
										{
											string[] array;
											num2 = array.Length;
											num3 = array.Length;
											num = (short)1885339660;
											num4 = (int)((IntPtr)num);
											continue;
										}
										}
										break;
									}
								}
							}
							IL_255:
							IL_25A:
							goto IL_2FE;
						}
						finally
						{
							num = (short)50724865;
							num4 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num4)
								{
								case 0:
									((IDisposable)streamReader).Dispose();
									num = (short)1438253058;
									num4 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_2B7;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)730726400;
								num4 = (int)((IntPtr)num);
							}
							IL_2B7:;
						}
						break;
						IL_2FE:
						num = (short)1944938351;
						short num5 = num;
						num = (short)1879140207;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					IL_2B8:
					num = (short)1165295616;
					if (num == 0)
					{
					}
					num = (short)1939668992;
					num4 = (int)((IntPtr)num);
					continue;
					goto IL_2B8;
				case 2:
					goto IL_376;
				}
				break;
			}
		}
		IL_358:
		num = (short)1923088385;
		if (num == 0)
		{
		}
		return (int)Math.Sqrt((double)((num3 - 1) / 2));
		IL_376:
		num = (short)1437401088;
		return 0;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0001EA30 File Offset: 0x0001CC30
	public void method_22(bool bool_0)
	{
		short num = (short)257884161;
		if (num != 0)
		{
		}
		for (;;)
		{
			bool flag = true;
			num = (short)746979334;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (!bool_0)
					{
						num = (short)1587871751;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4FA;
				case 1:
					this.method_11(DutPortsMapping.smethod_9(this.method_1()));
					num = (short)2114125832;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (!flag)
					{
						num = (short)2057306115;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B8;
				case 3:
					num3 = this.method_21();
					num = (short)1875247109;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_B8;
				case 5:
					goto IL_420;
				case 6:
					try
					{
						num = (short)1740767247;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								this.method_24();
								num = (short)1015742489;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								if (this.method_18())
								{
									num = (short)73269257;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1882652676;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								this.method_26();
								num = (short)713883660;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
							case 5:
							case 6:
							case 7:
							case 10:
							case 12:
							case 19:
							case 20:
							case 25:
								num = (short)891289608;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								if (this.method_19())
								{
									num = (short)659095565;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)517013521;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
								goto IL_413;
							case 9:
								this.method_28(1);
								num = (short)395902979;
								num2 = (int)((IntPtr)num);
								continue;
							case 11:
								if (this.method_16())
								{
									num = (short)260571159;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1542455297;
								num2 = (int)((IntPtr)num);
								continue;
							case 13:
								this.method_27();
								num = (short)1906638868;
								num2 = (int)((IntPtr)num);
								continue;
							case 14:
								this.method_23();
								flag = this.method_29();
								num = (short)1337917450;
								num2 = (int)((IntPtr)num);
								continue;
							case 16:
								if (this.method_14())
								{
									num = (short)89522190;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)298778646;
								num2 = (int)((IntPtr)num);
								continue;
							case 17:
								if (this.method_20())
								{
									num = (short)871956498;
									num2 = (int)((IntPtr)num);
									continue;
								}
								flag = false;
								num = (short)524484615;
								num2 = (int)((IntPtr)num);
								continue;
							case 18:
								this.method_28(4);
								num = (short)725024787;
								num2 = (int)((IntPtr)num);
								continue;
							case 21:
								flag = false;
								num = (short)760479749;
								num2 = (int)((IntPtr)num);
								continue;
							case 22:
								if (this.method_15())
								{
									num = (short)676265984;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1364918296;
								num2 = (int)((IntPtr)num);
								continue;
							case 23:
								this.method_25();
								num = (short)1333526534;
								num2 = (int)((IntPtr)num);
								continue;
							case 24:
								if (this.method_17())
								{
									num = (short)1486815234;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1192689675;
								num2 = (int)((IntPtr)num);
								continue;
							}
							if (bool_0)
							{
								num = (short)1305018389;
								num2 = (int)((IntPtr)num);
							}
							else
							{
								num = (short)333578256;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_413:
						goto IL_4B6;
					}
					catch (Exception)
					{
						flag = false;
						goto IL_4B6;
					}
					goto IL_420;
					IL_4B6:
					num = (short)664666114;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)1878917129;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_4FA;
				case 9:
					if (this.method_10() == null)
					{
						num = (short)1290600449;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4FA;
				case 10:
				{
					num = (short)814760841;
					short num4 = num;
					num = (short)344146825;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B8;
					default:
						num = (short)678887424;
						if (num == 0)
						{
						}
						this.method_28(num3);
						num = (short)680722432;
						num = (short)479985668;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				break;
				IL_B8:
				num = (short)1636106240;
				num2 = (int)((IntPtr)num);
				continue;
				IL_420:
				if (num3 <= 0)
				{
					goto IL_4E4;
				}
				num = (short)1933639690;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_4E4:
		throw new Exception(string.Format("Can NOT recognize the header of file {0}", this.method_1()));
		IL_4FA:
		this.method_30();
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0001EF5C File Offset: 0x0001D15C
	private void method_23()
	{
		short num = (short)343670784;
		switch (num)
		{
		default:
			for (;;)
			{
				this.list_0.Clear();
				int num2 = 1;
				num = (short)287113223;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					StreamReader streamReader;
					List<string> list;
					switch (num3)
					{
					case 0:
						goto IL_226;
					case 1:
					{
						try
						{
							for (;;)
							{
								string text = streamReader.ReadLine();
								num = (short)983367695;
								num3 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_4CF;
									case 1:
									{
										list.Add(text);
										int num4 = 1;
										num = (short)307953677;
										num3 = (int)((IntPtr)num);
										continue;
									}
									case 2:
										num = (short)667287555;
										num3 = (int)((IntPtr)num);
										continue;
									case 3:
									{
										if (!text.Contains('>'))
										{
											num = (short)517734410;
											num3 = (int)((IntPtr)num);
											continue;
										}
										list.Add(text);
										int num4;
										num4++;
										num = (short)312672275;
										num3 = (int)((IntPtr)num);
										continue;
									}
									case 4:
										if (text.Contains('<'))
										{
											num = (short)153026562;
											num3 = (int)((IntPtr)num);
											continue;
										}
										goto IL_31F;
									case 5:
										if (text.Contains('#'))
										{
											num = (short)1123745810;
											num3 = (int)((IntPtr)num);
											continue;
										}
										num = (short)378470404;
										num3 = (int)((IntPtr)num);
										continue;
									case 6:
										num = (short)889061383;
										num3 = (int)((IntPtr)num);
										continue;
									case 7:
										goto IL_4D1;
									case 8:
										goto IL_4D3;
									case 9:
										goto IL_4D5;
									case 10:
										num = (short)1823014912;
										num3 = (int)((IntPtr)num);
										continue;
									case 11:
										if (text == null)
										{
											num = (short)984875020;
											num3 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1247739920;
										num3 = (int)((IntPtr)num);
										continue;
									case 12:
										goto IL_31F;
									case 13:
									case 19:
										num = (short)1994260494;
										num3 = (int)((IntPtr)num);
										continue;
									case 14:
									{
										int num4;
										if (num4 >= num2)
										{
											num = (short)1454964742;
											num3 = (int)((IntPtr)num);
											continue;
										}
										text = streamReader.ReadLine();
										num = (short)1750335493;
										num3 = (int)((IntPtr)num);
										continue;
									}
									case 15:
									case 17:
										num = (short)1045037067;
										num3 = (int)((IntPtr)num);
										continue;
									case 16:
										if (this.method_31(text))
										{
											num = (short)1746993153;
											num3 = (int)((IntPtr)num);
											continue;
										}
										text = streamReader.ReadLine();
										num = (short)1833566225;
										num3 = (int)((IntPtr)num);
										continue;
									case 18:
										num = (short)505282568;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
									IL_31F:
									num = (short)721485833;
									num3 = (int)((IntPtr)num);
								}
							}
							IL_4CF:
							IL_4D1:
							IL_4D3:
							IL_4D5:;
						}
						finally
						{
							num = (short)61669377;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
									((IDisposable)streamReader).Dispose();
									num = (short)1884487682;
									num3 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_52F;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)280494080;
								num3 = (int)((IntPtr)num);
							}
							IL_52F:;
						}
						int num5 = 0;
						num = (short)267124740;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num2 = this.method_0();
						num = (short)2035023881;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
						num = (short)1306787841;
						if (num == 0)
						{
							goto IL_226;
						}
						goto IL_226;
					case 5:
					case 10:
						num = (short)516620294;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						int num6;
						string[] array;
						if (num6 >= array.Length)
						{
							num = (short)1006960648;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2026635264;
						string text2 = array[num6];
						this.list_0.Add(new GClass18(text2.Trim()));
						num6++;
						num = (short)1186529285;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (this.method_0() > 2)
						{
							num = (short)482476034;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_135;
					case 8:
					{
						int num5;
						num5++;
						num = (short)955318272;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_135;
					case 11:
					{
						int num5;
						if (num5 >= list.Count)
						{
							num = (short)1456013315;
							num3 = (int)((IntPtr)num);
							continue;
						}
						string[] array2 = list[num5].Replace("Log Frequency Sweep", string.Empty).Split(new char[]
						{
							':'
						}, StringSplitOptions.RemoveEmptyEntries);
						string[] array = array2[array2.Length - 1].Split(new char[]
						{
							' ',
							'!',
							'<',
							',',
							'>'
						}, StringSplitOptions.RemoveEmptyEntries);
						int num6 = 0;
						num = (short)1864936811;
						short num7 = num;
						num = (short)1699458411;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_135;
						default:
							num = (short)1685520384;
							if (num == 0)
							{
							}
							num = (short)2067070986;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_135:
					list = new List<string>();
					streamReader = new StreamReader(this.method_1());
					num = (short)572129281;
					num3 = (int)((IntPtr)num);
					continue;
					IL_226:
					num = (short)559349771;
					num3 = (int)((IntPtr)num);
				}
			}
			return;
		}
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0001F4D0 File Offset: 0x0001D6D0
	private void method_24()
	{
		short num = (short)1233715200;
		switch (num)
		{
		default:
		{
			Dictionary<string, string> dictionary;
			List<string>.Enumerator enumerator2;
			for (;;)
			{
				this.list_0.Clear();
				dictionary = new Dictionary<string, string>();
				StreamReader streamReader = new StreamReader(this.method_1());
				num = (short)135200776;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					List<string> list;
					StreamReader streamReader2;
					List<string> list2;
					switch (num2)
					{
					case 0:
						if (list.Count == 0)
						{
							num = (short)1045102595;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 1:
					{
						int num3 = this.method_0();
						int num4 = this.method_0() / 4;
						if (this.method_0() % 4 > 0)
						{
							num4++;
						}
						int num5 = num3 * num4;
						num = (short)1201995788;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						Dictionary<string, string>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
						num = (short)1432420357;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_9D0;
					case 4:
						goto IL_A97;
					case 5:
						try
						{
							num = (short)1507328004;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)1688535043;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
								{
									Dictionary<string, string>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)272498688;
										num2 = (int)((IntPtr)num);
										continue;
									}
									string item = enumerator.Current;
									list.Add(item);
									num = (short)1241710593;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 3:
									goto IL_9BD;
								}
								num = (short)2012348418;
								num2 = (int)((IntPtr)num);
							}
							IL_9BD:
							goto IL_D0;
						}
						finally
						{
							Dictionary<string, string>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_9D0;
					case 6:
						goto IL_909;
					case 7:
						try
						{
							for (;;)
							{
								string text = streamReader2.ReadLine();
								num = (short)234749958;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num = (short)2088304657;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
									case 4:
										num = (short)1493237767;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
										if (!text.StartsWith("!"))
										{
											num = (short)1963851791;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_6F8;
									case 3:
									{
										list2.Add(text);
										int num6 = 1;
										num = (short)856424449;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 5:
										if (text.ToUpper().Contains("FREQ"))
										{
											num = (short)1674838019;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text = streamReader2.ReadLine();
										num = (short)2088239115;
										num2 = (int)((IntPtr)num);
										continue;
									case 6:
									case 11:
										num = (short)1927282701;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
									{
										int num5;
										int num6;
										if (num6 >= num5)
										{
											num = (short)2104492048;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text = streamReader2.ReadLine();
										list2.Add(text);
										num6++;
										num = (short)57147396;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 8:
										goto IL_89F;
									case 9:
										if (text != string.Empty)
										{
											num = (short)1105788942;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_6F8;
									case 10:
										if (!text.StartsWith("#"))
										{
											num = (short)669450258;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_6F8;
									case 12:
										goto IL_8A4;
									case 13:
										if (text == null)
										{
											num = (short)860553216;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text = text.Trim();
										num = (short)2101149705;
										num2 = (int)((IntPtr)num);
										continue;
									case 14:
										num = (short)803340298;
										num2 = (int)((IntPtr)num);
										continue;
									case 15:
										num = (short)631504904;
										num2 = (int)((IntPtr)num);
										continue;
									case 16:
										num = (short)26279948;
										num2 = (int)((IntPtr)num);
										continue;
									case 17:
										goto IL_8A9;
									case 18:
										num = (short)100204546;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
									IL_6F8:
									num = (short)929693701;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_89F:
							IL_8A4:
							IL_8A9:
							goto IL_A69;
						}
						finally
						{
							num = (short)1070727170;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)streamReader2).Dispose();
									num = (short)1392705537;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									goto IL_908;
								}
								if (streamReader2 == null)
								{
									break;
								}
								num = (short)1392443392;
								num2 = (int)((IntPtr)num);
							}
							IL_908:;
						}
						goto IL_909;
						IL_A69:
						list = new List<string>();
						enumerator2 = list2.GetEnumerator();
						num = (short)1913126912;
						num = (short)1554186250;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						try
						{
							for (;;)
							{
								string text2 = streamReader.ReadLine();
								num = (short)329908230;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num = (short)1627783171;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										if (text2 != string.Empty)
										{
											num = (short)1608712199;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3D1;
									case 2:
									{
										string[] array;
										if (array != null)
										{
											num = (short)118226959;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3FF;
									}
									case 3:
										if (!text2.StartsWith("!"))
										{
											num = (short)851050508;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3D1;
									case 4:
										num = (short)1995636753;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
									{
										string[] array = text2.Split(new char[]
										{
											'!',
											' ',
											'\t',
											'='
										}, StringSplitOptions.RemoveEmptyEntries);
										num = (short)1180958722;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 6:
									case 18:
										num = (short)578486288;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
										num = (short)526516237;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
										if (text2.Contains("="))
										{
											num = (short)2128740357;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3FF;
									case 9:
									{
										string[] array;
										if (array.Length == 2)
										{
											num = (short)302120974;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3FF;
									}
									case 10:
										goto IL_3FF;
									case 11:
										goto IL_5A6;
									case 12:
										num = (short)2057240587;
										num2 = (int)((IntPtr)num);
										continue;
									case 13:
										if (!text2.StartsWith("#"))
										{
											num = (short)69140480;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3D1;
									case 14:
									{
										string[] array;
										dictionary.Add(array[0], array[1]);
										num = (short)386072586;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 15:
										num = (short)2010447881;
										num2 = (int)((IntPtr)num);
										continue;
									case 16:
										if (text2 == null)
										{
											num = (short)1904607236;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text2 = text2.Trim();
										num = (short)424673281;
										num2 = (int)((IntPtr)num);
										continue;
									case 17:
										goto IL_5A8;
									}
									break;
									IL_3D1:
									num = (short)40239112;
									num2 = (int)((IntPtr)num);
									continue;
									IL_3FF:
									text2 = streamReader.ReadLine();
									num = (short)51249170;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_5A6:
							IL_5A8:;
						}
						finally
						{
							num = (short)800849922;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)streamReader).Dispose();
									num = (short)1880817665;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									goto IL_604;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)1487667200;
								num2 = (int)((IntPtr)num);
							}
							IL_604:;
						}
						int num5 = 1;
						num = (short)1866072073;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.method_0() > 2)
						{
							num = (short)1248657409;
							if (num == 0)
							{
							}
							num = (short)1557069830;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_89;
					case 10:
						try
						{
							num = (short)1668939782;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								int num7;
								switch (num2)
								{
								case 0:
								case 9:
									num = (short)246939658;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
								{
									if (!enumerator2.MoveNext())
									{
										num = (short)730726408;
										num2 = (int)((IntPtr)num);
										continue;
									}
									string[] array2 = enumerator2.Current.ToUpper().Split(new char[]
									{
										'!',
										' ',
										'\t'
									}, StringSplitOptions.RemoveEmptyEntries);
									num7 = 0;
									goto IL_229;
								}
								case 2:
								case 6:
									goto IL_1B4;
								case 3:
									goto IL_2BC;
								case 4:
								{
									string text3;
									list.Add(text3);
									num = (short)451266049;
									short num8 = num;
									num = (short)1942472193;
									switch ((num8 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_229;
									default:
										num = (short)952893440;
										if (num == 0)
										{
										}
										num = (short)1330905093;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 5:
									break;
								case 7:
								{
									string text3;
									if (!(text3 == "FREQ"))
									{
										num = (short)103088132;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 8:
									num = (short)549912579;
									num2 = (int)((IntPtr)num);
									continue;
								case 10:
								{
									string[] array2;
									if (num7 >= array2.Length)
									{
										num = (short)1257701378;
										num2 = (int)((IntPtr)num);
										continue;
									}
									string text3 = array2[num7];
									num = (short)797704199;
									num2 = (int)((IntPtr)num);
									continue;
								}
								default:
									goto IL_1B4;
								}
								num7++;
								num = (short)253886464;
								num2 = (int)((IntPtr)num);
								continue;
								IL_1B4:
								num = (short)1640497153;
								num2 = (int)((IntPtr)num);
								continue;
								IL_229:
								num = (short)652017673;
								num2 = (int)((IntPtr)num);
							}
							IL_2BC:;
						}
						finally
						{
							((IDisposable)enumerator2).Dispose();
						}
						num = (short)1646067712;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (dictionary.Count > 0)
						{
							num = (short)704839682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 12:
						goto IL_89;
					}
					break;
					IL_89:
					list2 = new List<string>();
					streamReader2 = new StreamReader(this.method_1());
					num = (short)745930759;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D0:
					enumerator2 = list.GetEnumerator();
					num = (short)1049362436;
					num2 = (int)((IntPtr)num);
					continue;
					IL_909:
					num = (short)198967297;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9D0:
					num = (short)1488846859;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_A97:
			try
			{
				num = (short)261160970;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string text4;
					string text6;
					switch (num2)
					{
					case 0:
						if (text4.EndsWith("_(TDS)", StringComparison.OrdinalIgnoreCase))
						{
							num = (short)422051841;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B7E;
					case 1:
					{
						int length = text4.Length - 6;
						text4 = text4.Substring(0, length);
						num = (short)881983497;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						string text5;
						text4 = dictionary[text5];
						num = (short)150732800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_CB3;
					case 4:
					case 10:
						goto IL_B67;
					case 5:
						num = (short)1628569614;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1173356547;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (!GClass19.smethod_0(text6))
						{
							num = (short)31195141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 8:
						num = (short)646119431;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_B7E;
					case 11:
						if (dictionary.Count > 0)
						{
							num = (short)1676083208;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 12:
					{
						if (!enumerator2.MoveNext())
						{
							num = (short)1591017478;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string text5 = enumerator2.Current;
						text6 = text5;
						num = (short)383254539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						break;
					case 14:
					{
						string text5;
						if (GClass19.smethod_0(dictionary[text5]))
						{
							num = (short)684654594;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_B67;
					}
					this.list_0.Add(new GClass18(text6.Trim()));
					num = (short)428539908;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B67:
					num = (short)2015559692;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B7E:
					text6 = text4;
					num = (short)326107149;
					num2 = (int)((IntPtr)num);
				}
				IL_CB3:;
			}
			finally
			{
				((IDisposable)enumerator2).Dispose();
			}
			return;
		}
		}
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0002021C File Offset: 0x0001E41C
	private void method_25()
	{
		short num = (short)1346895872;
		switch (num)
		{
		default:
		{
			num = (short)1839267841;
			if (num == 0)
			{
			}
			List<string>.Enumerator enumerator;
			for (;;)
			{
				this.list_0.Clear();
				List<string> list = new List<string>();
				StreamReader streamReader = new StreamReader(this.method_1());
				num = (short)471662594;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					List<string> list2;
					switch (num2)
					{
					case 0:
						goto IL_598;
					case 1:
						goto IL_319;
					case 2:
						try
						{
							for (;;)
							{
								string text = streamReader.ReadLine();
								num = (short)1728577541;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										list.Add(text);
										num = (short)1131020292;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										if (list.Count > 0)
										{
											num = (short)59310090;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1BE;
									case 2:
										if (text != string.Empty)
										{
											num = (short)1554841611;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_14C;
									case 3:
										num = (short)1800601616;
										num2 = (int)((IntPtr)num);
										continue;
									case 4:
										goto IL_1BE;
									case 5:
									case 13:
										num = (short)573964300;
										num2 = (int)((IntPtr)num);
										continue;
									case 6:
										goto IL_2B1;
									case 7:
										if (this.method_32(text))
										{
											num = (short)2126053376;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)932446209;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
										if (!text.StartsWith("!"))
										{
											num = (short)1865547790;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_14C;
									case 9:
										if (!text.StartsWith("#"))
										{
											num = (short)281083921;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_14C;
									case 10:
										num = (short)280494095;
										num2 = (int)((IntPtr)num);
										continue;
									case 11:
										num = (short)927334408;
										num2 = (int)((IntPtr)num);
										continue;
									case 12:
										if (text == null)
										{
											num = (short)573505539;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text = text.Trim().ToLower();
										num = (short)1695023106;
										num2 = (int)((IntPtr)num);
										continue;
									case 14:
										num = (short)254148617;
										num2 = (int)((IntPtr)num);
										continue;
									case 15:
										goto IL_2B6;
									case 16:
										goto IL_2BB;
									case 17:
										num = (short)750911494;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
									IL_14C:
									num = (short)367067143;
									num2 = (int)((IntPtr)num);
									continue;
									IL_1BE:
									text = streamReader.ReadLine();
									num = (short)935067661;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_2B1:
							IL_2B6:
							IL_2BB:
							goto IL_573;
						}
						finally
						{
							num = (short)445120514;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)streamReader).Dispose();
									num = (short)1622999041;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									goto IL_318;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)1212350464;
								num2 = (int)((IntPtr)num);
							}
							IL_318:;
						}
						goto IL_319;
						IL_573:
						list2 = new List<string>();
						enumerator = list.GetEnumerator();
						num = (short)2114715649;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_319:
					try
					{
						num = (short)1728512006;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							int num3;
							switch (num2)
							{
							case 0:
							{
								string[] array;
								if (num3 >= array.Length)
								{
									num = (short)790364167;
									num2 = (int)((IntPtr)num);
									continue;
								}
								string text2 = array[num3];
								num = (short)495058948;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
								num = (short)1643184138;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								string item;
								if (!list2.Contains(item))
								{
									num = (short)888930315;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 3:
							case 14:
								num = (short)2555904;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
							{
								string text2;
								if (!(text2 == "freq"))
								{
									num = (short)1905590273;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 5:
								num = (short)493748237;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							case 7:
								goto IL_43F;
							case 8:
							{
								if (!enumerator.MoveNext())
								{
									num = (short)133890053;
									num2 = (int)((IntPtr)num);
									continue;
								}
								string[] array = enumerator.Current.Split(new char[]
								{
									'!',
									' ',
									'\t'
								}, StringSplitOptions.RemoveEmptyEntries);
								num3 = 0;
								num = (short)117243907;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 9:
							{
								string text2;
								string item = text2.Trim().TrimStart(new char[]
								{
									'r',
									'e',
									'i',
									'm',
									'a',
									'g',
									'n',
									'd',
									'b'
								}).ToUpper();
								num = (short)1832648706;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 10:
							{
								string text2;
								if (!(text2 == "frequency"))
								{
									num = (short)1813970953;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 11:
							{
								string item;
								list2.Add(item);
								num = (short)1961230348;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 12:
								break;
							case 13:
								goto IL_544;
							default:
								goto IL_43F;
							}
							num3++;
							num = (short)1636565006;
							num2 = (int)((IntPtr)num);
							continue;
							IL_43F:
							num = (short)1709047816;
							num2 = (int)((IntPtr)num);
						}
						IL_544:;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					enumerator = list2.GetEnumerator();
					num = (short)1348665344;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_598:
			num = (short)413204480;
			try
			{
				num = (short)1931214852;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1394278403;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)326434816;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1232569748;
						short num4 = num;
						num = (short)1436845460;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)2091646976;
							if (num == 0)
							{
							}
							string string_ = enumerator.Current;
							this.list_0.Add(new GClass18(string_));
							num = (short)702021633;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 3:
						goto IL_692;
					}
					num = (short)548536322;
					num2 = (int)((IntPtr)num);
				}
				IL_692:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			return;
		}
		}
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00020918 File Offset: 0x0001EB18
	private void method_26()
	{
		short num = (short)1337131008;
		switch (num)
		{
		default:
		{
			this.list_0.Clear();
			List<string> list = new List<string>();
			StreamReader streamReader = new StreamReader(this.method_1());
			try
			{
				for (;;)
				{
					string text = streamReader.ReadLine();
					num = (short)2053439494;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1903427598;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_238;
						case 2:
							num = (short)1269891073;
							if (num != 0)
							{
								goto IL_15C;
							}
							goto IL_15C;
						case 3:
							list.Add(text);
							num = (short)1637613575;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)453181441;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							num = (short)63766541;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_15C;
						case 7:
							goto IL_C1;
						case 8:
							if (text == null)
							{
								num = (short)206831621;
								num2 = (int)((IntPtr)num);
								continue;
							}
							text = text.Trim().ToLower();
							num = (short)173998092;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (!text.StartsWith("#"))
							{
								num = (short)1874788356;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_64;
						case 10:
							num = (short)1860173833;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							if (this.method_32(text))
							{
								num = (short)2013134851;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C1;
						case 12:
							if (text != string.Empty)
							{
								num = (short)819134464;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_64;
						case 13:
							goto IL_23A;
						case 14:
							if (!text.StartsWith("!"))
							{
								num = (short)970981386;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_64;
						}
						break;
						IL_64:
						num = (short)1654587403;
						num2 = (int)((IntPtr)num);
						continue;
						IL_C1:
						text = streamReader.ReadLine();
						num = (short)1994063874;
						num2 = (int)((IntPtr)num);
						continue;
						IL_15C:
						num = (short)287899656;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_238:
				IL_23A:;
			}
			finally
			{
				num = (short)1946746882;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)streamReader).Dispose();
						num = (short)1641218049;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_294;
					}
					if (streamReader == null)
					{
						break;
					}
					num = (short)1553006592;
					num2 = (int)((IntPtr)num);
				}
				IL_294:;
			}
			num = (short)2027159552;
			List<string> list2 = new List<string>();
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				num = (short)595722246;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string item;
					int num4;
					switch (num2)
					{
					case 0:
					{
						string text2;
						if (!(text2 == "frequency"))
						{
							num = (short)80740359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_387;
					}
					case 1:
						list2.Add(item);
						num = (short)1578827779;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)525426665;
						short num3 = num;
						num = (short)1335975913;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3F7;
						default:
						{
							num = (short)746651648;
							if (num == 0)
							{
							}
							string[] array;
							if (num4 >= array.Length)
							{
								num = (short)948240395;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string text2 = array[num4];
							num = (short)2013528072;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 3:
						goto IL_387;
					case 4:
						goto IL_3F7;
					case 5:
						num = (short)1746862080;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						string text2;
						item = text2.Trim().TrimStart(new char[]
						{
							'r',
							'e',
							'i',
							'm',
							'a',
							'g',
							'n',
							'd',
							'b'
						}).ToUpper();
						num = (short)603521028;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						string text2;
						if (!(text2 == "freq"))
						{
							num = (short)1678376965;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_387;
					}
					case 9:
						num = (short)1113653261;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1479344137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string[] array = enumerator.Current.Split(new char[]
						{
							'!',
							' ',
							'\t'
						}, StringSplitOptions.RemoveEmptyEntries);
						num4 = 0;
						num = (short)2090795020;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					case 14:
						num = (short)1656487938;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_518;
					}
					num = (short)1717829642;
					num2 = (int)((IntPtr)num);
					continue;
					IL_387:
					num4++;
					num = (short)1510932494;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3F7:
					if (list2.Contains(item))
					{
						goto IL_387;
					}
					num = (short)345571329;
					num2 = (int)((IntPtr)num);
				}
				IL_518:;
			}
			string text3 = list2[list2.Count<string>() - 1];
			int int_ = Convert.ToInt32(text3.Substring(text3.Length - 1));
			this.method_28(int_);
			return;
		}
		}
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00020EAC File Offset: 0x0001F0AC
	private void method_27()
	{
		short num = (short)165800781;
		short num2 = num;
		num = (short)230681421;
		switch (num2 == num)
		{
		default:
			num = (short)350027776;
			if (num == 0)
			{
			}
			num = (short)1104019456;
			num = (short)2059337729;
			if (num == 0)
			{
			}
			this.list_0.Clear();
			this.list_0.Add(new GClass18("S11"));
			this.list_0.Add(new GClass18("S21"));
			this.list_0.Add(new GClass18("S12"));
			this.list_0.Add(new GClass18("S22"));
			return;
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00020F74 File Offset: 0x0001F174
	private void method_28(int int_1)
	{
		for (;;)
		{
			this.list_0.Clear();
			int num = 1;
			short num2 = (short)2052849668;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				int num4;
				string string_;
				switch (num3)
				{
				case 0:
					if (num <= 9)
					{
						num2 = (short)216727558;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					goto IL_4D;
				case 1:
					num2 = (short)1252589569;
					if (num2 != 0)
					{
						goto IL_EC;
					}
					goto IL_EC;
				case 2:
					goto IL_133;
				case 3:
					if (num > int_1)
					{
						num2 = (short)154337280;
						num2 = (short)398524425;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					num4 = 1;
					num2 = (short)408158215;
					num3 = (int)((IntPtr)num2);
					continue;
				case 4:
				case 10:
					num2 = (short)1919090691;
					num3 = (int)((IntPtr)num2);
					continue;
				case 5:
					if (num4 > 9)
					{
						num2 = (short)929103883;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					goto IL_133;
				case 6:
					num2 = (short)428277765;
					num3 = (int)((IntPtr)num2);
					continue;
				case 7:
				{
					num2 = (short)343696320;
					short num5 = num2;
					num2 = (short)273900480;
					switch ((num5 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4D;
					default:
						num2 = (short)1786707968;
						if (num2 == 0)
						{
							goto IL_EC;
						}
						goto IL_EC;
					}
					break;
				}
				case 8:
					num++;
					num2 = (short)1365966858;
					num3 = (int)((IntPtr)num2);
					continue;
				case 9:
					return;
				case 11:
					goto IL_4D;
				case 12:
					if (num4 > int_1)
					{
						num2 = (short)786825224;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					string_ = string.Format("S{0}{1}", num, num4);
					num2 = (short)824508416;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				break;
				IL_4D:
				string_ = string.Format("S{0}_{1}", num, num4);
				num2 = (short)434569218;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_EC:
				num2 = (short)212008972;
				num3 = (int)((IntPtr)num2);
				continue;
				IL_133:
				this.list_0.Add(new GClass18(string_));
				num4++;
				num2 = (short)1357447169;
				num3 = (int)((IntPtr)num2);
			}
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x000211A0 File Offset: 0x0001F3A0
	private bool method_29()
	{
		short num = (short)1305214976;
		switch (num)
		{
		default:
		{
			num = (short)1947205632;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)636485632;
					goto IL_D8;
				case 1:
					if (this.list_0.Count != 0)
					{
						num = (short)505872387;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
				{
					num = (short)1950613505;
					if (num == 0)
					{
					}
					num = (short)1298346664;
					short num3 = num;
					num = (short)1031615144;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1591279616;
						if (num == 0)
						{
						}
						num = (short)273612801;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_112;
				case 4:
					return false;
				default:
					goto IL_D8;
				}
				num = (short)203423748;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D8:
				if (this.list_0 == null)
				{
					return false;
				}
				num = (short)1216610306;
				num2 = (int)((IntPtr)num);
			}
			IL_112:
			try
			{
				num = (short)74252299;
				num2 = (int)((IntPtr)num);
				bool result;
				for (;;)
				{
					int num4;
					int[] source;
					int num5;
					switch (num2)
					{
					case 0:
						try
						{
							num = (short)131334146;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									List<GClass18>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)1942224899;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1275789313;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 1:
								{
									List<GClass18>.Enumerator enumerator;
									if (!GClass19.smethod_0(enumerator.Current.String_0))
									{
										num = (short)978780165;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 3:
								case 4:
									num = (short)1112801286;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
								{
									bool flag = false;
									num = (short)1394737156;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									goto IL_3D9;
								}
								num = (short)165150720;
								num2 = (int)((IntPtr)num);
							}
							IL_3D9:;
						}
						finally
						{
							List<GClass18>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						num = (short)483459077;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						result = false;
						num = (short)1642987522;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_447;
					case 3:
						num4 /= 2;
						num = (short)155385870;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (num4 <= 0)
						{
							num = (short)1858076673;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag = true;
						List<GClass18>.Enumerator enumerator = this.list_0.GetEnumerator();
						num = (short)966459392;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						bool flag;
						if (flag)
						{
							num = (short)1204551683;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					case 8:
						num = (short)1242234892;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_449;
					case 9:
						if (!source.Contains(num5))
						{
							num = (short)564527117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)1971519494;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)563478543;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_190;
					case 12:
						if (num5 > num4)
						{
							num = (short)125566986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1153695753;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						result = false;
						num = (short)719388679;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						break;
					case 15:
						goto IL_44B;
					default:
						goto IL_190;
					}
					num5 = 1;
					num = (short)1671692296;
					num2 = (int)((IntPtr)num);
					continue;
					IL_190:
					source = this.list_0.Select(new Func<GClass18, int>(GClass23.<>c.<>9.method_0)).Distinct<int>().OrderBy(new Func<int, int>(GClass23.<>c.<>9.method_1)).ToArray<int>();
					num4 = this.method_21();
					num = (short)787742724;
					num2 = (int)((IntPtr)num);
				}
				IL_447:
				IL_449:
				return result;
				IL_44B:;
			}
			catch
			{
				return false;
			}
			return true;
		}
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00021638 File Offset: 0x0001F838
	private void method_30()
	{
		short num = (short)1312287631;
		short num2 = num;
		num = (short)939912079;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			num = (short)334168064;
			if (num == 0)
			{
			}
			num = (short)282591232;
			StreamReader streamReader = new StreamReader(this.method_1());
			try
			{
				for (;;)
				{
					string text = streamReader.ReadLine();
					num = (short)1056374787;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_194;
						case 1:
						case 3:
							num = (short)658636806;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							if (text.Trim().StartsWith("#"))
							{
								num = (short)419954693;
								num3 = (int)((IntPtr)num);
								continue;
							}
							text = streamReader.ReadLine();
							num = (short)324337665;
							num3 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)297271303;
							num3 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							string[] array = text.Split(new char[]
							{
								'#',
								' ',
								'\t'
							}, StringSplitOptions.RemoveEmptyEntries);
							this.method_5(array[0]);
							this.method_8((FDYDataFormats)Enum.Parse(typeof(FDYDataFormats), array[2].ToUpper()));
							this.method_13(double.Parse(array[4]));
							num = (short)1187250176;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (text == null)
							{
								num = (short)1522401284;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1178992642;
							num3 = (int)((IntPtr)num);
							continue;
						case 7:
							goto IL_196;
						}
						break;
					}
				}
				IL_194:
				IL_196:;
			}
			finally
			{
				num = (short)90177536;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 1:
						((IDisposable)streamReader).Dispose();
						num = (short)937492482;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_1EC;
					}
					if (streamReader == null)
					{
						break;
					}
					num = (short)1918435329;
					num3 = (int)((IntPtr)num);
				}
				IL_1EC:;
			}
			break;
		}
		}
		num = (short)601817089;
		if (num == 0)
		{
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00021860 File Offset: 0x0001FA60
	private bool method_31(string string_3)
	{
		short num = (short)104857600;
		num = (short)2069223344;
		short num2 = num;
		num = (short)490788784;
		switch (num2 == num)
		{
		default:
			num = (short)407437312;
			if (num == 0)
			{
			}
			num = (short)1563164673;
			if (num == 0)
			{
			}
			return new Regex("^\\s*!\\s*S\\d+P\\s+File:\\s+Measurement[s]?:", RegexOptions.IgnoreCase).Match(string_3).Success;
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x000218E0 File Offset: 0x0001FAE0
	private bool method_32(string string_3)
	{
		short num = (short)1115815949;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return false;
			case 1:
			{
				string text;
				if (!text.Contains("1"))
				{
					num = (short)1304494100;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 2:
			{
				string text;
				if (!text.Contains("9"))
				{
					num = (short)1826750464;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 3:
				num = (short)1277886481;
				num2 = (int)((IntPtr)num);
				continue;
			case 4:
				return true;
			case 5:
				num = (short)1473249295;
				num2 = (int)((IntPtr)num);
				continue;
			case 6:
			{
				string text;
				if (text.Contains("ims"))
				{
					num = (short)1483210776;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_19C;
			}
			case 7:
			{
				string text;
				if (!text.Contains("3"))
				{
					num = (short)39714844;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 8:
				num = (short)1765146631;
				num2 = (int)((IntPtr)num);
				continue;
			case 9:
			{
				string text;
				if (!text.StartsWith("!"))
				{
					num = (short)1656422414;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)916783138;
				num2 = (int)((IntPtr)num);
				continue;
			}
			case 10:
			{
				string text;
				if (text.Contains("angs"))
				{
					num = (short)1220935684;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			}
			case 11:
				num = (short)1325072413;
				num2 = (int)((IntPtr)num);
				continue;
			case 12:
				return true;
			case 13:
				goto IL_2FA;
			case 14:
				return false;
			case 15:
			{
				string text;
				if (!text.Contains("5"))
				{
					num = (short)788463632;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 16:
				num = (short)1259536402;
				num2 = (int)((IntPtr)num);
				continue;
			case 17:
			{
				string text;
				if (text.Contains("angs"))
				{
					num = (short)516751372;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 18:
			{
				string text;
				if (!text.Contains("6"))
				{
					num = (short)1649999883;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 19:
			{
				num = (short)955609344;
				short num3 = num;
				num = (short)781021440;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				default:
					num = (short)206110720;
					if (num == 0)
					{
					}
					num = (short)1260060673;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 20:
				num = (short)1196884001;
				num2 = (int)((IntPtr)num);
				continue;
			case 21:
				num = (short)701104138;
				num2 = (int)((IntPtr)num);
				continue;
			case 22:
				num = (short)1689190402;
				num2 = (int)((IntPtr)num);
				continue;
			case 23:
			{
				string text;
				if (!text.Contains("8"))
				{
					num = (short)1978531862;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 24:
				return true;
			case 25:
			{
				num = (short)2034892800;
				string text;
				if (text.Contains("res"))
				{
					num = (short)851705883;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_19C;
			}
			case 26:
			{
				string text;
				if (!text.Contains("4"))
				{
					num = (short)1737031685;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 27:
				num = (short)85721094;
				num2 = (int)((IntPtr)num);
				continue;
			case 28:
				num = (short)2128281626;
				num2 = (int)((IntPtr)num);
				continue;
			case 29:
			{
				string text;
				if (!text.Contains("7"))
				{
					num = (short)717029408;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 30:
			{
				string text;
				if (text.Contains("dbs"))
				{
					num = (short)426180629;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			}
			case 31:
				return false;
			case 32:
				num = (short)1826881537;
				if (num == 0)
				{
				}
				num = (short)328794135;
				num2 = (int)((IntPtr)num);
				continue;
			case 33:
			{
				string text;
				if (!text.Contains("2"))
				{
					num = (short)1041235976;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 34:
			{
				string text;
				if (!text.Contains("0"))
				{
					num = (short)329318419;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_72;
			}
			case 35:
			{
				string text;
				if (text.Contains("mags"))
				{
					num = (short)590807043;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			default:
				goto IL_2FA;
			}
			num = (short)488243230;
			num2 = (int)((IntPtr)num);
			continue;
			IL_72:
			num = (short)1143930905;
			num2 = (int)((IntPtr)num);
			continue;
			IL_19C:
			num = (short)1525481507;
			num2 = (int)((IntPtr)num);
			continue;
			IL_2FA:
			if (string.IsNullOrWhiteSpace(string_3))
			{
				num = (short)617611295;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				string text = string_3.Trim().ToLower();
				num = (short)2045050889;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00021E10 File Offset: 0x00020010
	public void method_33(bool bool_0 = false)
	{
		short num = (short)1686437888;
		switch (num)
		{
		default:
		{
			num = (short)1348009984;
			int num2 = (int)((IntPtr)num);
			StreamReader streamReader;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					num = (short)1787634876;
					short num3 = num;
					num = (short)1873945788;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1780940800;
						if (num != 0)
						{
							goto IL_E1;
						}
						goto IL_E1;
					}
					break;
				}
				case 2:
					num = (short)1732247555;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					this.method_0();
					int num4 = this.method_0() / 4;
					if (this.method_0() % 4 > 0)
					{
						num4++;
					}
					num = (short)2017067009;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					goto IL_125;
				}
				if (this.method_0() > 2)
				{
					num = (short)1985675266;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_E1:
				num = (short)984481792;
				streamReader = new StreamReader(this.method_1());
				num = (short)1167327236;
				num2 = (int)((IntPtr)num);
			}
			IL_125:
			num = (short)1252261889;
			if (num == 0)
			{
			}
			try
			{
				for (;;)
				{
					new List<string>();
					List<double> list = new List<double>();
					num = (short)495976459;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num5;
						int num6;
						string text;
						switch (num2)
						{
						case 0:
						case 11:
						case 39:
							goto IL_174;
						case 1:
						case 2:
						case 40:
						case 41:
						{
							Complex complex_;
							this.list_0[num5].method_7(complex_);
							num6 += 2;
							num5++;
							num = (short)310837266;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							if (!text.StartsWith("!"))
							{
								num = (short)848887837;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_174;
						case 4:
							this.list_1.Add(list[num6]);
							num6++;
							num = (short)752353308;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						case 9:
							num = (short)1271201819;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							list.Clear();
							num = (short)1281097767;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
						{
							string text2;
							if (text2.Contains("-1"))
							{
								num = (short)1855127578;
								num2 = (int)((IntPtr)num);
								continue;
							}
							list.Add(double.PositiveInfinity);
							num = (short)1705836566;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
							num = (short)395640857;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							if (num6 == 0)
							{
								num = (short)2058092548;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num7 = list[num6];
							double num8 = list[num6 + 1];
							Complex complex_ = Complex.One;
							FDYDataFormats fdydataFormats = this.method_7();
							num = (short)2084175910;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
						case 22:
						case 37:
						{
							int num9;
							num9++;
							num = (short)158662665;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 13:
							if (list.Count >= this.list_0.Count * 2 + 1)
							{
								num = (short)103284757;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_174;
						case 14:
							if (text == null)
							{
								num = (short)526188561;
								num2 = (int)((IntPtr)num);
								continue;
							}
							text = text.Trim();
							num = (short)1135542306;
							num2 = (int)((IntPtr)num);
							continue;
						case 15:
							if (bool_0)
							{
								num = (short)148832289;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B9;
						case 16:
							list.Clear();
							num = (short)1902116864;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							num = (short)2030764063;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
						case 28:
						case 35:
							num = (short)2096758816;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
							num = (short)478806017;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							num = (short)78446595;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							num = (short)1627914255;
							num2 = (int)((IntPtr)num);
							continue;
						case 23:
							num = (short)176291847;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
							num = (short)1073938445;
							num2 = (int)((IntPtr)num);
							continue;
						case 25:
							if (!text.StartsWith("#"))
							{
								num = (short)1676869652;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_174;
						case 26:
							list.Add(double.NegativeInfinity);
							num = (short)1262878732;
							num2 = (int)((IntPtr)num);
							continue;
						case 27:
						{
							int num9;
							string[] array;
							if (num9 >= array.Length)
							{
								num = (short)305791000;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string text2 = array[num9];
							num = (short)1360723998;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 29:
						{
							string[] array = text.Split(new char[]
							{
								' ',
								'\t'
							}, StringSplitOptions.RemoveEmptyEntries);
							int num9 = 0;
							num = (short)1236598789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 30:
						{
							string text2;
							if (text2.Contains("#INF"))
							{
								num = (short)800718871;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double item = double.Parse(text2);
							list.Add(item);
							num = (short)1476526117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 31:
							goto IL_7A2;
						case 32:
							if (num6 >= list.Count)
							{
								num = (short)2112618512;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1094909962;
							num2 = (int)((IntPtr)num);
							continue;
						case 33:
							num = (short)1593835556;
							num2 = (int)((IntPtr)num);
							continue;
						case 34:
							if (!(text == string.Empty))
							{
								num = (short)1363869704;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_174;
						case 36:
							if (Math.Abs(list[0]) < 5E-324)
							{
								num = (short)697827334;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B9;
						case 38:
						{
							FDYDataFormats fdydataFormats;
							switch (fdydataFormats)
							{
							case FDYDataFormats.MA:
							{
								double num8 = num8 * 3.141592653589793 / 180.0;
								double num7;
								Complex complex_ = Complex.FromPolarCoordinates(num7, num8);
								num = (short)1226113026;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case FDYDataFormats.DB:
							{
								double num7 = Math.Pow(10.0, num7 / 20.0);
								double num8 = num8 * 3.141592653589793 / 180.0;
								Complex complex_ = Complex.FromPolarCoordinates(num7, num8);
								num = (short)1886388265;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case FDYDataFormats.RI:
							{
								double num7;
								double num8;
								Complex complex_ = new Complex(num7, num8);
								num = (short)1406140456;
								num2 = (int)((IntPtr)num);
								continue;
							}
							default:
								num = (short)594083859;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
						IL_174:
						text = streamReader.ReadLine();
						num = (short)51380238;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2B9:
						num6 = 0;
						num5 = 0;
						num = (short)1240465443;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_7A2:;
			}
			finally
			{
				num = (short)438435840;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						((IDisposable)streamReader).Dispose();
						num = (short)314572802;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_7FC;
					}
					if (streamReader == null)
					{
						break;
					}
					num = (short)200409089;
					num2 = (int)((IntPtr)num);
				}
				IL_7FC:;
			}
			return;
		}
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00022638 File Offset: 0x00020838
	private List<string> method_34(int int_1)
	{
		short num = (short)1535202285;
		short num2 = num;
		num = (short)1074680813;
		List<string> list;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			num = (short)899219456;
			if (num == 0)
			{
			}
			num = (short)1404043264;
			list = new List<string>();
			StreamReader streamReader = new StreamReader(this.method_1());
			try
			{
				for (;;)
				{
					for (;;)
					{
						string text = streamReader.ReadLine();
						num = (short)22085639;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (!text.StartsWith("!"))
								{
									num = (short)2005467144;
									num3 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 1:
								num = (short)1826095108;
								num3 = (int)((IntPtr)num);
								continue;
							case 2:
								num = (short)1545404416;
								num3 = (int)((IntPtr)num);
								continue;
							case 3:
								if (list.Count == int_1)
								{
									num = (short)1695940618;
									num3 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 4:
								goto IL_1E1;
							case 5:
								if (!(text == string.Empty))
								{
									num = (short)1896546313;
									num3 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 6:
								if (!text.StartsWith("#"))
								{
									num = (short)1894711298;
									num3 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 7:
								if (text == null)
								{
									num = (short)680984577;
									num3 = (int)((IntPtr)num);
									continue;
								}
								text = text.Trim();
								num = (short)1377370117;
								num3 = (int)((IntPtr)num);
								continue;
							case 8:
								list.Add(text);
								num = (short)718864387;
								num3 = (int)((IntPtr)num);
								continue;
							case 9:
								num = (short)168493062;
								num3 = (int)((IntPtr)num);
								continue;
							case 10:
								num = (short)690814987;
								num3 = (int)((IntPtr)num);
								continue;
							case 11:
								goto IL_1E3;
							}
							break;
						}
					}
				}
				IL_1E1:
				IL_1E3:;
			}
			finally
			{
				num = (short)1340080128;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 1:
						((IDisposable)streamReader).Dispose();
						num = (short)1968046082;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_239;
					}
					if (streamReader == null)
					{
						break;
					}
					num = (short)351010817;
					num3 = (int)((IntPtr)num);
				}
				IL_239:;
			}
			break;
		}
		}
		num = (short)527826945;
		if (num == 0)
		{
		}
		return list;
	}

	// Token: 0x04000071 RID: 113
	private const double double_0 = 3.141592653589793;

	// Token: 0x04000072 RID: 114
	private int int_0;

	// Token: 0x04000073 RID: 115
	[CompilerGenerated]
	private string string_0;

	// Token: 0x04000074 RID: 116
	private List<GClass18> list_0 = new List<GClass18>();

	// Token: 0x04000075 RID: 117
	[CompilerGenerated]
	private string string_1;

	// Token: 0x04000076 RID: 118
	private List<double> list_1 = new List<double>();

	// Token: 0x04000077 RID: 119
	[CompilerGenerated]
	private FDYDataFormats fdydataFormats_0;

	// Token: 0x04000078 RID: 120
	[CompilerGenerated]
	private DutPortsMapping dutPortsMapping_0;

	// Token: 0x04000079 RID: 121
	[CompilerGenerated]
	private double double_1;

	// Token: 0x0400007A RID: 122
	private bool? nullable_0;

	// Token: 0x0400007B RID: 123
	private bool? nullable_1;

	// Token: 0x0400007C RID: 124
	private bool? nullable_2;

	// Token: 0x0400007D RID: 125
	private bool? nullable_3;

	// Token: 0x0400007E RID: 126
	private bool? nullable_4;

	// Token: 0x0400007F RID: 127
	private bool? nullable_5;

	// Token: 0x04000080 RID: 128
	private bool? nullable_6;

	// Token: 0x04000081 RID: 129
	[NonSerialized]
	string string_2 = 32;
}
