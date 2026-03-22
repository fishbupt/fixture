using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AFR.Data;

// Token: 0x02000019 RID: 25
public class GClass21
{
	// Token: 0x06000123 RID: 291 RVA: 0x00016C50 File Offset: 0x00014E50
	public static SParameterDataSet smethod_0(string string_4, bool bool_1 = false, bool bool_2 = false)
	{
		GClass21 gclass;
		SParameterDataSet sparameterDataSet;
		for (;;)
		{
			short num = (short)449904641;
			if (num != 0)
			{
			}
			gclass = new GClass21(string_4);
			gclass.method_20();
			num = (short)961216517;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (gclass.method_18() != null)
					{
						num = (short)1555759106;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_132;
				case 1:
					gclass.method_21(bool_1);
					num = (short)1403060227;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					for (;;)
					{
						num = (short)1343439047;
						short num3 = num;
						num = (short)1364672711;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_8F;
						}
					}
					IL_8F:
					num = (short)1741029376;
					num = (short)932446208;
					if (num == 0)
					{
					}
					sparameterDataSet.DutPortsCfg = gclass.method_18();
					num = (short)1350893572;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_42;
				case 4:
					goto IL_132;
				case 5:
					if (!bool_2)
					{
						num = (short)855113729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_42;
				}
				break;
				IL_42:
				sparameterDataSet = new SParameterDataSet();
				num = (short)2037448704;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_132:
		sparameterDataSet.method_15(gclass.list_0, gclass.method_10(), gclass.list_1);
		sparameterDataSet.SystemZ0 = gclass.method_14();
		sparameterDataSet.PortsZ0 = gclass.method_16();
		return sparameterDataSet;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00016DC0 File Offset: 0x00014FC0
	public static bool smethod_1(string string_4)
	{
		short num;
		bool result;
		try
		{
			num = (short)1511325707;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				GClass16[] array;
				switch (num2)
				{
				case 0:
					goto IL_1B0;
				case 1:
				{
					IEnumerable<GClass16> enumerable;
					if (enumerable.Count<GClass16>() > 1)
					{
						goto IL_B6;
					}
					goto IL_10D;
				}
				case 2:
					goto IL_1B2;
				case 3:
				{
					if (array == null)
					{
						num = (short)110952455;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IEnumerable<GClass16> enumerable = array.Distinct<GClass16>();
					num = (short)1113522182;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					goto IL_1B4;
				case 5:
					result = false;
					num = (short)1088159754;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					IEnumerable<GClass16> enumerable;
					if (enumerable != null)
					{
						num = (short)855048200;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_10D;
				}
				case 7:
					result = true;
					num = (short)647823360;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)1787625473;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					result = true;
					num = (short)972975786;
					short num3 = num;
					num = (short)92368554;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B6;
					default:
						num = (short)2128871424;
						if (num == 0)
						{
						}
						num = (short)1521090562;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					goto IL_1B6;
				}
				if (!File.Exists(string_4))
				{
					num = (short)1121976329;
					num2 = (int)((IntPtr)num);
					continue;
				}
				GClass21 gclass = new GClass21(string_4);
				gclass.method_20();
				array = gclass.method_16();
				num = (short)242089987;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B6:
				num = (short)1819672581;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10D:
				result = true;
				num = (short)979304452;
				num2 = (int)((IntPtr)num);
			}
			IL_1B0:
			IL_1B2:
			IL_1B4:
			IL_1B6:;
		}
		catch
		{
			result = true;
		}
		num = (short)366215169;
		if (num == 0)
		{
		}
		num = (short)87949312;
		return result;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00016FC4 File Offset: 0x000151C4
	public static bool smethod_2(string string_4, int[] int_2)
	{
		for (;;)
		{
			double[] array = GClass21.smethod_3(string_4, int_2);
			short num = (short)200278021;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return false;
				case 1:
					return true;
				case 2:
				{
					IEnumerable<double> enumerable;
					if (enumerable != null)
					{
						goto IL_CD;
					}
					return true;
				}
				case 3:
				{
					num = (short)1077936129;
					if (num == 0)
					{
					}
					num = (short)72348026;
					short num3 = num;
					num = (short)758247802;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_CD;
					default:
						num = (short)1073283072;
						if (num == 0)
						{
						}
						num = (short)1693908992;
						num = (short)914292740;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
				{
					IEnumerable<double> enumerable;
					if (enumerable.Count<double>() > 0)
					{
						num = (short)506462208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				case 5:
				{
					if (array == null)
					{
						num = (short)1225064449;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IEnumerable<double> enumerable = array.Distinct<double>();
					num = (short)2070216706;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_CD:
				num = (short)992935939;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000170F4 File Offset: 0x000152F4
	public static double[] smethod_3(string string_4, int[] int_2)
	{
		short num;
		double[] result;
		try
		{
			num = (short)548208640;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = int_2.Length;
				double[] array = new double[num2];
				array.smethod_0(0.0);
				GClass21 gclass = new GClass21(string_4);
				gclass.method_20();
				GClass16[] array2 = gclass.method_16();
				int num3 = 0;
				num = (short)1094975497;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (num3 >= num2)
						{
							num = (short)1657339909;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int num5 = int_2[num3] - 1;
						goto IL_129;
					}
					case 1:
					{
						int num5;
						if (num5 < 0)
						{
							goto IL_B3;
						}
						num = (short)1090000448;
						short num6 = num;
						num = (short)1031083584;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_129;
						default:
							num = (short)1738604544;
							if (num == 0)
							{
							}
							num = (short)438108168;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_1CF;
					case 3:
						goto IL_B3;
					case 4:
					{
						int num5;
						if (num5 < array2.Length)
						{
							num = (short)1550581766;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B3;
					}
					case 5:
						result = array;
						num = (short)1892220930;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						int num5;
						array[num3] = array2[num5].Complex_0.Real;
						num = (short)1759117315;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 9:
						num = (short)319160320;
						num4 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)1918369796;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_B3:
					num3++;
					num = (short)1969684487;
					num4 = (int)((IntPtr)num);
					continue;
					IL_129:
					num = (short)242548737;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_1CF:;
		}
		catch
		{
			result = null;
		}
		num = (short)516227073;
		if (num == 0)
		{
		}
		num = (short)386727936;
		return result;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x0000223A File Offset: 0x0000043A
	private GClass21(string string_4)
	{
		this.string_0 = string_4;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00017310 File Offset: 0x00015510
	[CompilerGenerated]
	private int method_0()
	{
		short num = (short)1934446328;
		short num2 = num;
		num = (short)425348856;
		switch (num2 == num)
		{
		default:
			num = (short)788398081;
			if (num == 0)
			{
			}
			num = (short)717881344;
			num = (short)1955594240;
			if (num == 0)
			{
			}
			return this.int_0;
		}
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00017380 File Offset: 0x00015580
	[CompilerGenerated]
	private void method_1(int int_2)
	{
		short num = (short)2111796454;
		short num2 = num;
		num = (short)1004238054;
		switch (num2 == num)
		{
		default:
			num = (short)1662124032;
			if (num == 0)
			{
			}
			num = (short)797048832;
			num = (short)595984385;
			if (num == 0)
			{
			}
			this.int_0 = int_2;
			return;
		}
	}

	// Token: 0x0600012A RID: 298 RVA: 0x000173F0 File Offset: 0x000155F0
	[CompilerGenerated]
	private bool method_2()
	{
		short num = (short)1854317555;
		short num2 = num;
		num = (short)386769907;
		switch (num2 == num)
		{
		default:
			num = (short)2014380033;
			if (num == 0)
			{
			}
			num = (short)817823744;
			num = (short)1209729024;
			if (num == 0)
			{
			}
			return this.bool_0;
		}
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00017460 File Offset: 0x00015660
	[CompilerGenerated]
	private void method_3(bool bool_1)
	{
		short num = (short)550066180;
		short num2 = num;
		num = (short)428169220;
		switch (num2 == num)
		{
		default:
			num = (short)624558081;
			if (num == 0)
			{
			}
			num = (short)2140471296;
			num = (short)1992818688;
			if (num == 0)
			{
			}
			this.bool_0 = bool_1;
			return;
		}
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000174D0 File Offset: 0x000156D0
	[CompilerGenerated]
	private string method_4()
	{
		short num = (short)1560022136;
		short num2 = num;
		num = (short)561187960;
		switch (num2 == num)
		{
		default:
			num = (short)1072234497;
			if (num == 0)
			{
			}
			num = (short)900988928;
			num = (short)584777728;
			if (num == 0)
			{
			}
			return this.string_1;
		}
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00017540 File Offset: 0x00015740
	[CompilerGenerated]
	private void method_5(string string_4)
	{
		short num = (short)596164523;
		short num2 = num;
		num = (short)1238155179;
		switch (num2 == num)
		{
		default:
			num = (short)1621884929;
			if (num == 0)
			{
			}
			num = (short)1493762048;
			num = (short)1435893760;
			if (num == 0)
			{
			}
			this.string_1 = string_4;
			return;
		}
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000175B0 File Offset: 0x000157B0
	[CompilerGenerated]
	private int method_6()
	{
		short num = (short)638416383;
		short num2 = num;
		num = (short)919827967;
		switch (num2 == num)
		{
		default:
			num = (short)1426456576;
			if (num == 0)
			{
			}
			num = (short)491978752;
			num = (short)2104492033;
			if (num == 0)
			{
			}
			return this.int_1;
		}
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00017620 File Offset: 0x00015820
	[CompilerGenerated]
	private void method_7(int int_2)
	{
		short num = (short)978166608;
		short num2 = num;
		num = (short)1749001040;
		switch (num2 == num)
		{
		default:
			num = (short)364118017;
			if (num == 0)
			{
			}
			num = (short)602734592;
			num = (short)1897857024;
			if (num == 0)
			{
			}
			this.int_1 = int_2;
			return;
		}
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00017690 File Offset: 0x00015890
	[CompilerGenerated]
	private TouchstoneMatrixFormat method_8()
	{
		short num = (short)2109855804;
		short num2 = num;
		num = (short)2046482492;
		switch (num2 == num)
		{
		default:
			num = (short)534118401;
			if (num == 0)
			{
			}
			num = (short)1178075136;
			num = (short)2094596096;
			if (num == 0)
			{
			}
			return this.touchstoneMatrixFormat_0;
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00017700 File Offset: 0x00015900
	[CompilerGenerated]
	private void method_9(TouchstoneMatrixFormat touchstoneMatrixFormat_1)
	{
		short num = (short)1006764033;
		if (num == 0)
		{
		}
		num = (short)538779428;
		short num2 = num;
		num = (short)1097539364;
		switch (num2 == num)
		{
		default:
			num = (short)1924792320;
			num = (short)948043776;
			if (num == 0)
			{
			}
			this.touchstoneMatrixFormat_0 = touchstoneMatrixFormat_1;
			return;
		}
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00017770 File Offset: 0x00015970
	[CompilerGenerated]
	private string method_10()
	{
		short num = (short)1363148801;
		if (num == 0)
		{
		}
		num = (short)456526204;
		short num2 = num;
		num = (short)1310919036;
		switch (num2 == num)
		{
		default:
			num = (short)465174528;
			num = (short)1943339008;
			if (num == 0)
			{
			}
			return this.string_2;
		}
	}

	// Token: 0x06000133 RID: 307 RVA: 0x000177E0 File Offset: 0x000159E0
	[CompilerGenerated]
	private void method_11(string string_4)
	{
		short num = (short)160746060;
		short num2 = num;
		num = (short)17943116;
		switch (num2 == num)
		{
		default:
			num = (short)1861025793;
			if (num == 0)
			{
			}
			num = (short)279707648;
			num = (short)943849472;
			if (num == 0)
			{
			}
			this.string_2 = string_4;
			return;
		}
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00017850 File Offset: 0x00015A50
	[CompilerGenerated]
	private FDYDataFormats method_12()
	{
		short num = (short)479276506;
		short num2 = num;
		num = (short)1160064474;
		switch (num2 == num)
		{
		default:
			num = (short)155451393;
			if (num == 0)
			{
			}
			num = (short)1151270912;
			num = (short)1827930112;
			if (num == 0)
			{
			}
			return this.fdydataFormats_0;
		}
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000178C0 File Offset: 0x00015AC0
	[CompilerGenerated]
	private void method_13(FDYDataFormats fdydataFormats_1)
	{
		short num = (short)325750873;
		short num2 = num;
		num = (short)2033946713;
		switch (num2 == num)
		{
		default:
			num = (short)948830209;
			if (num == 0)
			{
			}
			num = (short)216334336;
			num = (short)1981284352;
			if (num == 0)
			{
			}
			this.fdydataFormats_0 = fdydataFormats_1;
			return;
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00017930 File Offset: 0x00015B30
	[CompilerGenerated]
	private double method_14()
	{
		short num = (short)1438253057;
		if (num == 0)
		{
		}
		num = (short)1799823406;
		short num2 = num;
		num = (short)518004782;
		switch (num2 == num)
		{
		default:
			num = (short)1800667136;
			num = (short)226951168;
			if (num == 0)
			{
			}
			return this.double_1;
		}
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000179A0 File Offset: 0x00015BA0
	[CompilerGenerated]
	private void method_15(double double_2)
	{
		short num = (short)624867881;
		short num2 = num;
		num = (short)1170127401;
		switch (num2 == num)
		{
		default:
			num = (short)879624192;
			if (num == 0)
			{
			}
			num = (short)1325924352;
			num = (short)576323585;
			if (num == 0)
			{
			}
			this.double_1 = double_2;
			return;
		}
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00017A10 File Offset: 0x00015C10
	[CompilerGenerated]
	private GClass16[] method_16()
	{
		short num = (short)1584322233;
		short num2 = num;
		num = (short)165205689;
		switch (num2 == num)
		{
		default:
			num = (short)1274216449;
			if (num == 0)
			{
			}
			num = (short)210698240;
			num = (short)1722220544;
			if (num == 0)
			{
			}
			return this.gclass16_0;
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00017A80 File Offset: 0x00015C80
	[CompilerGenerated]
	private void method_17(GClass16[] gclass16_1)
	{
		short num = (short)1820786689;
		if (num == 0)
		{
		}
		num = (short)374455656;
		short num2 = num;
		num = (short)426622312;
		switch (num2 == num)
		{
		default:
			num = (short)1057882112;
			num = (short)1229848576;
			if (num == 0)
			{
			}
			this.gclass16_0 = gclass16_1;
			return;
		}
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00017AF0 File Offset: 0x00015CF0
	[CompilerGenerated]
	private DutPortsMapping method_18()
	{
		short num = (short)1711445783;
		short num2 = num;
		num = (short)1599969047;
		switch (num2 == num)
		{
		default:
			num = (short)1739653120;
			if (num == 0)
			{
			}
			num = (short)280625152;
			num = (short)1339686913;
			if (num == 0)
			{
			}
			return this.dutPortsMapping_0;
		}
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00017B60 File Offset: 0x00015D60
	[CompilerGenerated]
	private void method_19(DutPortsMapping dutPortsMapping_1)
	{
		short num = (short)1651727961;
		short num2 = num;
		num = (short)773414489;
		switch (num2 == num)
		{
		default:
			num = (short)341835777;
			if (num == 0)
			{
			}
			num = (short)621805568;
			num = (short)408354816;
			if (num == 0)
			{
			}
			this.dutPortsMapping_0 = dutPortsMapping_1;
			return;
		}
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00017BD0 File Offset: 0x00015DD0
	private void method_20()
	{
		short num = (short)1754464256;
		switch (num)
		{
		}
		for (;;)
		{
			Regex regex = new Regex("S[SDC]?[SDC]?\\d+_?\\d*", RegexOptions.IgnoreCase);
			Regex regex2 = new Regex("^!\\s*freq.*S[SDC]?[SDC]?\\d+_?\\d*", RegexOptions.IgnoreCase);
			StreamReader streamReader = new StreamReader(this.string_0);
			num = (short)881852495;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num4;
				int num5;
				int num7;
				char item;
				int item2;
				string text2;
				char item3;
				int item4;
				int num13;
				int num14;
				switch (num2)
				{
				case 0:
					if (this.method_16().Length < this.method_0())
					{
						num = (short)2044788804;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B3F;
				case 1:
				{
					string text;
					if (text.Contains('S'))
					{
						num = (short)229441614;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B29;
				}
				case 2:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int>[] array = array2;
					int num3 = 0;
					num = (short)912588826;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple;
					array2[num4] = new Tuple<char, string, int>(tuple.Item1, tuple.Item2, num5);
					num = (short)960561233;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 52:
				case 74:
				{
					int num6;
					num6++;
					num = (short)647168054;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					num = (short)2112225342;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				case 41:
					num = (short)1097400408;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple;
					array2[num4] = new Tuple<char, string, int>(tuple.Item1, tuple.Item2, num5);
					num7 = num4 + 1;
					num = (short)226426903;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
					this.list_1.Add(new GClass18("S11"));
					num = (short)609222706;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					num = (short)1804271707;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
				case 92:
					num = (short)594477092;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
				{
					int num8;
					int num9;
					if (num8 >= num9)
					{
						num = (short)1795751996;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple2 = array2[num8];
					item = tuple2.Item1;
					item2 = tuple2.Item3;
					text2 = string.Empty;
					num = (short)400293916;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
				case 55:
					num = (short)990314565;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					num = (short)2097171;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
				{
					Tuple<char, string, int> tuple;
					if (tuple.Item3 <= 0)
					{
						num = (short)108396617;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D6;
				}
				case 15:
				{
					Tuple<char, string, int> tuple3;
					if (tuple3.Item1 == 'D')
					{
						num = (short)870383633;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_187;
				}
				case 16:
					goto IL_1B3F;
				case 17:
					num = (short)976617523;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
				case 24:
					num = (short)901971990;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					if (item2 > 9)
					{
						num = (short)1408565314;
						num2 = (int)((IntPtr)num);
						continue;
					}
					text2 = string.Format("S{0}{1}{2}{3}", new object[]
					{
						item3,
						item,
						item4,
						item2
					});
					num = (short)1842675811;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
				{
					Tuple<char, string, int> tuple;
					if (tuple.Item1 == 'S')
					{
						num = (short)1320878083;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1AD;
				}
				case 21:
				{
					Tuple<char, string, int> tuple;
					if (tuple.Item1 == 'D')
					{
						num = (short)718077959;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2032664648;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 22:
				{
					int num10;
					if (num10 > this.method_0())
					{
						num = (short)363593804;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num11 = 1;
					num = (short)813957161;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 23:
				case 33:
					num = (short)1251999833;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
				{
					Tuple<char, string, int>[] array;
					int num3;
					if (array[num3].Item3 < 1)
					{
						num = (short)55640102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)1253900315;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 26:
				case 27:
					num = (short)868810848;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					if (item4 <= 9)
					{
						num = (short)1365180429;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_110D;
				case 29:
				{
					int num9;
					int num12;
					if (num12 >= num9)
					{
						num = (short)1245315143;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple4 = array2[num12];
					item3 = tuple4.Item1;
					item4 = tuple4.Item3;
					int num8 = 0;
					num = (short)785055811;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 30:
					num = (short)325058650;
					num2 = (int)((IntPtr)num);
					continue;
				case 31:
					if (!string.IsNullOrWhiteSpace(this.method_4()))
					{
						num = (short)1677918295;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)45678686;
					num2 = (int)((IntPtr)num);
					continue;
				case 32:
				{
					Tuple<char, string, int> tuple5;
					if (tuple5.Item1 == 'C')
					{
						num = (short)659554401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_11EC;
				}
				case 34:
				case 67:
					num = (short)1235943435;
					num2 = (int)((IntPtr)num);
					continue;
				case 35:
				case 59:
				case 81:
				case 83:
				case 90:
					goto IL_1AD;
				case 36:
				{
					int num9;
					if (num4 >= num9)
					{
						num = (short)453705730;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple = array2[num4];
					num = (short)1632043022;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 37:
				{
					int num9;
					if (num13 >= num9)
					{
						num = (short)310050902;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple3 = array2[num13];
					num = (short)372310031;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 38:
					goto IL_1B34;
				case 39:
				{
					Tuple<char, string, int> tuple5;
					if (tuple5.Item3 <= 0)
					{
						num = (short)1850343429;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_11EC;
				}
				case 40:
				case 48:
					this.list_1.Add(new GClass18("S22"));
					num = (short)1210581053;
					num2 = (int)((IntPtr)num);
					continue;
				case 42:
				{
					int num6;
					int num9;
					if (num6 >= num9)
					{
						num = (short)1370292308;
						num2 = (int)((IntPtr)num);
						continue;
					}
					string[] array3;
					string text = array3[num6];
					num = (short)1820131426;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 43:
				case 61:
				case 76:
					goto IL_FC3;
				case 44:
					num = (short)1698299904;
					num2 = (int)((IntPtr)num);
					continue;
				case 45:
				{
					string text;
					Tuple<char, string, int>[] array2;
					int num6;
					array2[num6] = new Tuple<char, string, int>('C', text.Substring(1), 0);
					num = (short)65994804;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 46:
				case 75:
					num = (short)1650262053;
					num2 = (int)((IntPtr)num);
					continue;
				case 47:
				{
					string text;
					if (text.Contains('C'))
					{
						num = (short)194379821;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)975437825;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 49:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple;
					array2[num4] = new Tuple<char, string, int>(tuple.Item1, tuple.Item2, num5);
					num13 = num4 + 1;
					num = (short)506855499;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 50:
					if (this.method_2())
					{
						num = (short)1529151568;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.list_1.Add(new GClass18("S21"));
					this.list_1.Add(new GClass18("S12"));
					num = (short)592969768;
					num2 = (int)((IntPtr)num);
					continue;
				case 51:
				{
					Tuple<char, string, int> tuple3;
					if (tuple3.Item3 <= 0)
					{
						num = (short)1151467529;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_187;
				}
				case 53:
				{
					string text;
					Tuple<char, string, int>[] array2;
					int num6;
					array2[num6] = new Tuple<char, string, int>('D', text.Substring(1), 0);
					num = (short)1917845508;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 54:
				case 77:
					num = (short)1420296234;
					num2 = (int)((IntPtr)num);
					continue;
				case 56:
				case 93:
					num = (short)3866653;
					num2 = (int)((IntPtr)num);
					continue;
				case 57:
					if (this.list_1.Count == 0)
					{
						num = (short)1866465345;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_FC3;
				case 58:
					if (this.method_16() != null)
					{
						num = (short)1930362924;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_10CB;
				case 60:
				{
					int num12;
					num12++;
					num = (short)525205597;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 62:
				{
					Tuple<char, string, int> tuple;
					Tuple<char, string, int> tuple5;
					if (tuple.Item2 == tuple5.Item2)
					{
						num = (short)2143748181;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_11EC;
				}
				case 63:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple3;
					array2[num13] = new Tuple<char, string, int>(tuple3.Item1, tuple3.Item2, num5);
					num = (short)55705683;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 64:
				{
					int num12 = 0;
					num = (short)430964792;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 65:
					num = (short)1134559263;
					num2 = (int)((IntPtr)num);
					continue;
				case 66:
					goto IL_110D;
				case 68:
					goto IL_10CB;
				case 69:
					if (num14 >= this.method_0())
					{
						num = (short)485621776;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.method_16()[num14] = new GClass16(num14 + 1, this.method_14());
					num14++;
					num = (short)1598750732;
					num2 = (int)((IntPtr)num);
					continue;
				case 70:
				case 99:
				{
					this.list_1.Add(new GClass18(text2));
					int num8;
					num8++;
					num = (short)1978990626;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 71:
					num = (short)515506219;
					num2 = (int)((IntPtr)num);
					continue;
				case 72:
				{
					Tuple<char, string, int> tuple;
					if (tuple.Item1 == 'C')
					{
						num = (short)899940401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1020985364;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 73:
					num = (short)966721557;
					num2 = (int)((IntPtr)num);
					continue;
				case 78:
				{
					string text;
					Tuple<char, string, int>[] array2;
					int num6;
					array2[num6] = new Tuple<char, string, int>('S', text.Substring(1), 0);
					num = (short)1148846154;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 79:
					try
					{
						string text3;
						for (;;)
						{
							List<string>.Enumerator enumerator;
							for (;;)
							{
								text3 = streamReader.ReadLine();
								num = (short)1805582357;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									int num3;
									List<string> list;
									switch (num2)
									{
									case 0:
										goto IL_7ED;
									case 1:
									{
										string[] array4 = text3.ToUpper().Split(new char[]
										{
											'!',
											' ',
											'\t'
										}, StringSplitOptions.RemoveEmptyEntries);
										num3 = 0;
										num = (short)141426728;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 2:
									{
										int startIndex = text3.IndexOf(']') + 1;
										this.method_5(text3.Substring(startIndex));
										num = (short)698810368;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 3:
										goto IL_9A2;
									case 4:
										goto IL_552;
									case 5:
										if (text3.ToLower().Contains("[end]"))
										{
											num = (short)125829136;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)525598738;
										num2 = (int)((IntPtr)num);
										continue;
									case 6:
									{
										string text4;
										Match match = regex.Match(text4);
										if (match.Success)
										{
											string value = match.Value;
											num = (short)995950604;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_EED;
									}
									case 7:
										goto IL_A59;
									case 8:
										goto IL_F03;
									case 9:
										if (text3.ToLower().Contains("[mixed-mode order]"))
										{
											num = (short)495779842;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_7ED;
									case 10:
										if (text3.TrimStart(Array.Empty<char>()).StartsWith("!"))
										{
											num = (short)1445003265;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_383;
									case 11:
										if (list.Count < this.method_0() * this.method_0())
										{
											num = (short)624623650;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3E2;
									case 12:
									{
										string value;
										if (!list.Contains(value))
										{
											num = (short)1455816719;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_552;
									}
									case 13:
										goto IL_F0E;
									case 14:
										if (text3.ToLower().Contains("[number of ports]"))
										{
											num = (short)180813855;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)2114977818;
										num2 = (int)((IntPtr)num);
										continue;
									case 15:
									{
										string value;
										list.Add(value);
										num = (short)368443396;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 16:
										num = (short)1310130189;
										num2 = (int)((IntPtr)num);
										continue;
									case 17:
										if (regex2.Match(text3.TrimStart(Array.Empty<char>())).Success)
										{
											num = (short)548470806;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 18:
										if (text3.Trim().StartsWith("#"))
										{
											num = (short)541851668;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)220921870;
										num2 = (int)((IntPtr)num);
										continue;
									case 19:
										num = (short)570228741;
										num2 = (int)((IntPtr)num);
										continue;
									case 20:
										goto IL_B23;
									case 21:
										if (text3 == null)
										{
											num = (short)1437990920;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)718667813;
										num2 = (int)((IntPtr)num);
										continue;
									case 22:
										list = new List<string>();
										num = (short)230228007;
										num2 = (int)((IntPtr)num);
										continue;
									case 23:
										if (text3.ToLower().Contains("[reference]"))
										{
											num = (short)131006505;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)2088173604;
										num2 = (int)((IntPtr)num);
										continue;
									case 24:
										goto IL_B8B;
									case 25:
									case 39:
										num = (short)1434910758;
										num2 = (int)((IntPtr)num);
										continue;
									case 26:
										if (text3.ToLower().Contains("[two-port data order]"))
										{
											num = (short)642252807;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)584974371;
										num2 = (int)((IntPtr)num);
										continue;
									case 27:
										goto IL_CBA;
									case 28:
									{
										string text4;
										if (!(text4 == "FREQ"))
										{
											num = (short)110166049;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_552;
									}
									case 29:
										num = (short)671219722;
										num2 = (int)((IntPtr)num);
										continue;
									case 30:
									{
										string[] array4;
										if (num3 >= array4.Length)
										{
											num = (short)267190314;
											num2 = (int)((IntPtr)num);
											continue;
										}
										string text4 = array4[num3];
										num = (short)1628569628;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 31:
										goto IL_CEF;
									case 32:
									case 40:
										num = (short)660996126;
										num2 = (int)((IntPtr)num);
										continue;
									case 33:
										num = (short)1968766982;
										num2 = (int)((IntPtr)num);
										continue;
									case 34:
										text3 = streamReader.ReadLine();
										num = (short)1780023321;
										num2 = (int)((IntPtr)num);
										continue;
									case 35:
										if (text3.ToLower().Contains("[number of frequencies]"))
										{
											num = (short)1771896859;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1882128407;
										num2 = (int)((IntPtr)num);
										continue;
									case 36:
										if (text3.ToLower().Contains("[matrix format]"))
										{
											num = (short)105840664;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1022558217;
										num2 = (int)((IntPtr)num);
										continue;
									case 37:
										if (!string.IsNullOrWhiteSpace(text3))
										{
											num = (short)727515155;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 38:
										if (text3 != null)
										{
											num = (short)308019229;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3E2;
									case 41:
										goto IL_D24;
									case 42:
										goto IL_383;
									}
									break;
									IL_383:
									num = (short)615514123;
									num2 = (int)((IntPtr)num);
									continue;
									IL_3E2:
									enumerator = list.GetEnumerator();
									num = (short)1952448515;
									num2 = (int)((IntPtr)num);
									continue;
									IL_552:
									num3++;
									num = (short)580845600;
									num2 = (int)((IntPtr)num);
									continue;
									IL_7ED:
									num = (short)881000465;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_9A2:
							try
							{
								num = (short)344719363;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num = (short)1947205634;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
										goto IL_A46;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											num = (short)15269888;
											num2 = (int)((IntPtr)num);
											continue;
										}
										string text5 = enumerator.Current;
										this.list_1.Add(new GClass18(text5));
										num = (short)1989935105;
										num2 = (int)((IntPtr)num);
										continue;
									}
									}
									num = (short)336134148;
									num2 = (int)((IntPtr)num);
								}
								IL_A46:
								continue;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							IL_A59:
							try
							{
								num = (short)2064384003;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
									case 1:
										num = (short)921763842;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
										goto IL_B12;
									case 4:
										this.method_3(true);
										num = (short)1223950336;
										num2 = (int)((IntPtr)num);
										continue;
									}
									if (text3.Split(new char[]
									{
										']'
									}, StringSplitOptions.RemoveEmptyEntries)[1].Trim() == "12_21")
									{
										num = (short)1906180100;
										num2 = (int)((IntPtr)num);
									}
									else
									{
										this.method_3(false);
										num = (short)282656769;
										num2 = (int)((IntPtr)num);
									}
								}
								IL_B12:
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse [Number of Ports]");
							}
							IL_B23:
							try
							{
								string[] array5 = text3.Split(new char[]
								{
									'#',
									' ',
									'\t'
								}, StringSplitOptions.RemoveEmptyEntries);
								this.method_11(array5[0]);
								this.method_13((FDYDataFormats)Enum.Parse(typeof(FDYDataFormats), array5[2].ToUpper()));
								this.method_15(double.Parse(array5[4]));
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse option line.");
							}
							IL_B8B:
							try
							{
								for (;;)
								{
									string a = text3.Split(new char[]
									{
										']'
									}, StringSplitOptions.RemoveEmptyEntries)[1].ToLower();
									num = (short)104726532;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
											this.method_9(TouchstoneMatrixFormat.Upper);
											num = (short)2059272197;
											num2 = (int)((IntPtr)num);
											continue;
										case 1:
										case 5:
										case 7:
											num = (short)423034882;
											num2 = (int)((IntPtr)num);
											continue;
										case 2:
											goto IL_CA9;
										case 3:
											if (a == "upper")
											{
												num = (short)1484914688;
												num2 = (int)((IntPtr)num);
												continue;
											}
											this.method_9(TouchstoneMatrixFormat.Full);
											num = (short)1613168647;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											if (a == "lower")
											{
												num = (short)86900742;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)830930947;
											num2 = (int)((IntPtr)num);
											continue;
										case 6:
											this.method_9(TouchstoneMatrixFormat.Full);
											num = (short)712441857;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
								}
								IL_CA9:
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse [Matrix Format]");
							}
							IL_CBA:
							try
							{
								string s = text3.Split(new char[]
								{
									']'
								}, StringSplitOptions.RemoveEmptyEntries)[1];
								this.method_7(int.Parse(s));
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse [Number of Frequencies]");
							}
							IL_CEF:
							try
							{
								string s2 = text3.Split(new char[]
								{
									']'
								}, StringSplitOptions.RemoveEmptyEntries)[1];
								this.method_1(int.Parse(s2));
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse [Number of Ports]");
							}
							IL_D24:
							try
							{
								for (;;)
								{
									string[] array6 = text3.Split(new char[]
									{
										']'
									}, StringSplitOptions.RemoveEmptyEntries);
									string text6 = string.Empty;
									num = (short)257949701;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
										case 2:
											num = (short)951255046;
											num2 = (int)((IntPtr)num);
											continue;
										case 1:
											goto IL_EDC;
										case 3:
										case 4:
										{
											string[] array7 = text6.Split(new char[]
											{
												' ',
												'\t'
											}, StringSplitOptions.RemoveEmptyEntries);
											List<GClass16> list2 = new List<GClass16>();
											int num15 = 0;
											num = (short)420675586;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 5:
											if (array6.Length == 1)
											{
												num = (short)169410567;
												num2 = (int)((IntPtr)num);
												continue;
											}
											text6 = array6[1];
											num = (short)1529610243;
											num2 = (int)((IntPtr)num);
											continue;
										case 6:
										{
											string[] array7;
											int num15;
											if (num15 >= array7.Length)
											{
												num = (short)87949320;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)735565900;
											short num16 = num;
											num = (short)989845580;
											switch ((num16 == num) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_D38;
											default:
											{
												num = (short)149749760;
												if (num == 0)
												{
												}
												List<GClass16> list2;
												list2.Add(new GClass16(num15 + 1, double.Parse(array7[num15])));
												num15++;
												num = (short)1016791040;
												num2 = (int)((IntPtr)num);
												continue;
											}
											}
											break;
										}
										case 7:
											text6 = streamReader.ReadLine();
											num = (short)1606680580;
											num2 = (int)((IntPtr)num);
											continue;
										case 8:
										{
											List<GClass16> list2;
											this.method_17(list2.ToArray());
											goto IL_D38;
										}
										}
										break;
										IL_D38:
										num = (short)1697251329;
										num2 = (int)((IntPtr)num);
									}
								}
								IL_EDC:
								continue;
							}
							catch
							{
								throw new Exception("Invalid tochstone2.0 file format : can not parse [Reference]");
							}
							break;
						}
						IL_EED:
						throw new Exception("Invalid tochstone2.0 file format : can not parse line + \"" + text3 + "\".");
						IL_F03:
						throw new Exception("Invalid tochstone2.0 file format : unexpected file end.");
						IL_F0E:;
					}
					finally
					{
						num = (short)742522881;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_F68;
							case 2:
								((IDisposable)streamReader).Dispose();
								num = (short)2077949952;
								num2 = (int)((IntPtr)num);
								continue;
							}
							if (streamReader == null)
							{
								break;
							}
							num = (short)402980866;
							num2 = (int)((IntPtr)num);
						}
						IL_F68:;
					}
					num = (short)1903165497;
					num2 = (int)((IntPtr)num);
					continue;
				case 80:
					this.list_1.Add(new GClass18("S12"));
					this.list_1.Add(new GClass18("S21"));
					num = (short)1499594800;
					num2 = (int)((IntPtr)num);
					continue;
				case 82:
				{
					int num10;
					num10++;
					num = (short)978124818;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 84:
					num5 = 1;
					num4 = 0;
					num = (short)502333532;
					num2 = (int)((IntPtr)num);
					continue;
				case 85:
				{
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple5;
					array2[num7] = new Tuple<char, string, int>(tuple5.Item1, tuple5.Item2, num5);
					num = (short)577699875;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 86:
					num = (short)2014707771;
					num2 = (int)((IntPtr)num);
					continue;
				case 87:
				{
					num = (short)685965313;
					if (num == 0)
					{
					}
					string[] array3 = this.method_4().ToUpper().Split(new char[]
					{
						' ',
						'\t'
					}, StringSplitOptions.RemoveEmptyEntries);
					int num9 = array3.Length;
					Tuple<char, string, int>[] array2 = new Tuple<char, string, int>[num9];
					int num6 = 0;
					num = (short)1445462093;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 88:
				{
					int num11;
					if (num11 > this.method_0())
					{
						num = (short)812449874;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num10;
					this.list_1.Add(new GClass18(num10, num11, ""));
					num11++;
					num = (short)130678790;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 89:
				{
					int num9;
					if (num7 >= num9)
					{
						num = (short)1438842910;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<char, string, int>[] array2;
					Tuple<char, string, int> tuple5 = array2[num7];
					num = (short)965607456;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 91:
				{
					Tuple<char, string, int> tuple;
					Tuple<char, string, int> tuple3;
					if (tuple.Item2 == tuple3.Item2)
					{
						num = (short)1469448255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_187;
				}
				case 94:
				{
					if (this.method_0() == 2)
					{
						num = (short)568328200;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num10 = 1;
					num = (short)1120600088;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 95:
					goto IL_D6;
				case 96:
				{
					Tuple<char, string, int>[] array;
					int num3;
					if (num3 >= array.Length)
					{
						num = (short)694288448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)232456217;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 97:
					num = (short)1699938343;
					num2 = (int)((IntPtr)num);
					continue;
				case 98:
				{
					string text;
					if (text.Contains('D'))
					{
						num = (short)369557557;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)455147567;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_D6:
				num4++;
				num = (short)392429578;
				num2 = (int)((IntPtr)num);
				continue;
				IL_187:
				num13++;
				num = (short)585236480;
				num = (short)1697579054;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1AD:
				num5++;
				num = (short)1075445855;
				num2 = (int)((IntPtr)num);
				continue;
				IL_FC3:
				num = (short)1520042042;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10CB:
				this.method_17(new GClass16[this.method_0()]);
				num14 = 0;
				num = (short)1837760567;
				num2 = (int)((IntPtr)num);
				continue;
				IL_110D:
				text2 = string.Format("S{0}{1}{2}_{3}", new object[]
				{
					item3,
					item,
					item4,
					item2
				});
				num = (short)876740678;
				num2 = (int)((IntPtr)num);
				continue;
				IL_11EC:
				num7++;
				num = (short)1757806625;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_1B29:
		throw new Exception("Invalid [Mixed-Mode Order]");
		IL_1B34:
		throw new Exception("Invalid [Mixed-Mode Order]");
		IL_1B3F:
		this.method_19(DutPortsMapping.smethod_9(this.string_0));
	}

	// Token: 0x0600013D RID: 317 RVA: 0x000197F4 File Offset: 0x000179F4
	private void method_21(bool bool_1 = false)
	{
		short num = (short)892731392;
		switch (num)
		{
		default:
		{
			StreamReader streamReader = new StreamReader(this.string_0);
			try
			{
				for (;;)
				{
					for (;;)
					{
						string text = streamReader.ReadLine();
						num = (short)637206556;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							int num3;
							int num4;
							int num7;
							int num9;
							int num13;
							int num19;
							switch (num2)
							{
							case 0:
							{
								List<double> list;
								this.list_0.Add(list[num3]);
								num3++;
								num = (short)919928903;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
							case 10:
							case 36:
							case 38:
							{
								Complex complex_;
								this.list_1[num4].method_7(complex_);
								num3 += 2;
								num4++;
								num = (short)196018241;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 2:
							{
								int num5 = 0;
								num = (short)10289243;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
							{
								int num6;
								if (num6 >= this.method_0())
								{
									num = (short)934150189;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num7 = 0;
								num = (short)97779719;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 4:
							{
								List<double> list;
								if (num3 >= list.Count)
								{
									num = (short)51052555;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)439418904;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
							{
								double[,] array;
								int num8;
								double num10;
								array[num8, num9] = num10;
								int num11;
								num11++;
								num = (short)1556414557;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 6:
							case 41:
								num = (short)410189875;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							case 79:
								num = (short)539426835;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
								num = (short)75890766;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
							{
								int num12;
								if (num12 >= this.method_0())
								{
									num = (short)2069758006;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num13 = 0;
								num = (short)546439216;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
								num = (short)1678377013;
								num2 = (int)((IntPtr)num);
								continue;
							case 12:
							{
								double[,] array;
								int num12;
								double num14;
								array[num12, num13] = num14;
								int num11;
								num11++;
								num = (short)2049441864;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 13:
							{
								if (num13 >= this.method_0())
								{
									num = (short)1705115704;
									num2 = (int)((IntPtr)num);
									continue;
								}
								List<double> list;
								int num11;
								double num14 = list[num11];
								num = (short)1748041778;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 14:
							{
								if (this.method_8() == TouchstoneMatrixFormat.Lower)
								{
									num = (short)592511043;
									num2 = (int)((IntPtr)num);
									continue;
								}
								int num8 = 0;
								num = (short)19398677;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 15:
							case 77:
								num = (short)1806237727;
								num2 = (int)((IntPtr)num);
								continue;
							case 16:
								text = text.Split(new char[]
								{
									'!'
								})[0];
								num = (short)373358609;
								num2 = (int)((IntPtr)num);
								continue;
							case 17:
								goto IL_31F;
							case 18:
								num = (short)324927575;
								num2 = (int)((IntPtr)num);
								continue;
							case 19:
								if (num7 >= this.method_0())
								{
									num = (short)1960771607;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)192020520;
								num2 = (int)((IntPtr)num);
								continue;
							case 20:
							case 82:
							{
								List<double> list;
								list.Clear();
								double item;
								list.Add(item);
								int num15 = 0;
								num = (short)524288041;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 21:
							case 30:
								num = (short)1121452115;
								num2 = (int)((IntPtr)num);
								continue;
							case 22:
								if (!string.IsNullOrWhiteSpace(text))
								{
									num = (short)631570440;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 23:
							{
								int num6;
								num6++;
								num = (short)300875837;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 24:
							{
								if (num3 == 0)
								{
									num = (short)173211648;
									num2 = (int)((IntPtr)num);
									continue;
								}
								List<double> list;
								double num16 = list[num3];
								double num17 = list[num3 + 1];
								Complex complex_ = Complex.One;
								FDYDataFormats fdydataFormats = this.method_12();
								num = (short)1974599746;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 25:
							case 80:
								goto IL_279;
							case 26:
							{
								int num18;
								if (num18 >= this.method_0())
								{
									num = (short)788398154;
									num2 = (int)((IntPtr)num);
									continue;
								}
								List<double> list;
								double[,] array;
								int num15;
								list.Add(array[num15, num18]);
								num18++;
								num = (short)625868895;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 27:
							case 29:
								num = (short)217120777;
								num2 = (int)((IntPtr)num);
								continue;
							case 28:
								if (text == null)
								{
									num = (short)2096300092;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)618004502;
								num2 = (int)((IntPtr)num);
								continue;
							case 31:
								if (num19 >= this.method_0())
								{
									num = (short)138543188;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)112984108;
								num2 = (int)((IntPtr)num);
								continue;
							case 32:
							case 43:
								num = (short)1284309073;
								num2 = (int)((IntPtr)num);
								continue;
							case 33:
							{
								int num5;
								if (num5 >= this.method_0())
								{
									num = (short)1157300244;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num19 = 0;
								num = (short)339935309;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 34:
								try
								{
									for (;;)
									{
										string[] array2 = text.Split(new char[]
										{
											' ',
											'\t'
										}, StringSplitOptions.RemoveEmptyEntries);
										int num20 = 0;
										for (;;)
										{
											IL_A19:
											num = (short)434241541;
											num2 = (int)((IntPtr)num);
											for (;;)
											{
												switch (num2)
												{
												case 0:
												case 4:
													goto IL_8CA;
												case 1:
												{
													string text2;
													if (text2.Contains("#INF"))
													{
														num = (short)1910702092;
														num2 = (int)((IntPtr)num);
														continue;
													}
													double item2 = double.Parse(text2);
													List<double> list;
													list.Add(item2);
													num = (short)1279655936;
													num2 = (int)((IntPtr)num);
													continue;
												}
												case 2:
												{
													string text2;
													if (text2.Contains("-1"))
													{
														num = (short)1181089795;
														num2 = (int)((IntPtr)num);
														continue;
													}
													List<double> list;
													list.Add(double.PositiveInfinity);
													num = (short)1188429831;
													num2 = (int)((IntPtr)num);
													continue;
												}
												case 3:
												{
													List<double> list;
													list.Add(double.NegativeInfinity);
													num = (short)567541764;
													num2 = (int)((IntPtr)num);
													continue;
												}
												case 5:
												case 8:
													num = (short)625999878;
													num2 = (int)((IntPtr)num);
													continue;
												case 6:
												{
													if (num20 >= array2.Length)
													{
														num = (short)1542848526;
														num2 = (int)((IntPtr)num);
														continue;
													}
													string text2 = array2[num20];
													num = (short)1116995585;
													num2 = (int)((IntPtr)num);
													continue;
												}
												case 7:
												{
													num = (short)1593749631;
													short num21 = num;
													num = (short)331067519;
													switch ((num21 == num) ? 1 : 0)
													{
													case 0:
													case 2:
														goto IL_A19;
													default:
														num = (short)1285095424;
														if (num == 0)
														{
															goto IL_8CA;
														}
														goto IL_8CA;
													}
													break;
												}
												case 9:
												{
													List<double> list;
													int num22;
													if (list.Count == num22)
													{
														num = (short)1763770378;
														num2 = (int)((IntPtr)num);
														continue;
													}
													text = streamReader.ReadLine();
													num = (short)2019295243;
													num2 = (int)((IntPtr)num);
													continue;
												}
												case 10:
													num = (short)2140012557;
													num2 = (int)((IntPtr)num);
													continue;
												case 11:
													goto IL_A4B;
												case 12:
													num = (short)990773250;
													num2 = (int)((IntPtr)num);
													continue;
												case 13:
													goto IL_A50;
												case 14:
													num = (short)476446729;
													num2 = (int)((IntPtr)num);
													continue;
												}
												goto Block_37;
												IL_8CA:
												num20++;
												num = (short)1526202376;
												num2 = (int)((IntPtr)num);
											}
										}
										Block_37:;
									}
									IL_A4B:
									goto IL_279;
									IL_A50:;
								}
								catch
								{
									throw new Exception("Invalid tochstone2.0 file format : can not parse line \"" + text + "\"");
								}
								num = (short)240779354;
								num2 = (int)((IntPtr)num);
								continue;
							case 35:
							case 91:
								num = (short)373227553;
								num2 = (int)((IntPtr)num);
								continue;
							case 37:
							{
								List<double> list;
								if (Math.Abs(list[0]) >= 5E-324)
								{
									num = (short)83558494;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 39:
							case 48:
								num = (short)868220941;
								num2 = (int)((IntPtr)num);
								continue;
							case 40:
							{
								int num6;
								if (num6 < num7)
								{
									num = (short)31719471;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_563;
							}
							case 42:
							{
								int num5;
								double[,] array;
								array[num5, num19] = array[num19, num5];
								num = (short)97714246;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 44:
							{
								int num5;
								if (num5 > num19)
								{
									num = (short)875626538;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_3BB;
							}
							case 45:
								num = (short)1170604114;
								num2 = (int)((IntPtr)num);
								continue;
							case 46:
							case 95:
								num = (short)1559560218;
								num2 = (int)((IntPtr)num);
								continue;
							case 47:
							{
								int num6;
								double[,] array;
								array[num6, num7] = array[num7, num6];
								num = (short)598343739;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 49:
								if (!text.TrimStart(Array.Empty<char>()).StartsWith("["))
								{
									num = (short)1711669312;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 50:
							{
								int num12;
								if (num12 >= num13)
								{
									num = (short)1675821068;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_387;
							}
							case 51:
							{
								int num15;
								if (num15 >= this.method_0())
								{
									num = (short)806420549;
									num2 = (int)((IntPtr)num);
									continue;
								}
								int num18 = 0;
								num = (short)2024734766;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 52:
							case 65:
							case 71:
								num = (short)711589892;
								num2 = (int)((IntPtr)num);
								continue;
							case 54:
							{
								int num6 = 0;
								num = (short)1440743482;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 55:
								if (bool_1)
								{
									num = (short)587071561;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_45;
							case 56:
							{
								int num12;
								num12++;
								num = (short)539623453;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 57:
							{
								int num22 = this.method_0() * this.method_0() * 2 + 1;
								num = (short)175636505;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 58:
							case 61:
								num = (short)653066243;
								num2 = (int)((IntPtr)num);
								continue;
							case 59:
								goto IL_563;
							case 60:
								goto IL_103B;
							case 62:
								num = (short)1415118936;
								num2 = (int)((IntPtr)num);
								continue;
							case 63:
								num = (short)267845681;
								num2 = (int)((IntPtr)num);
								continue;
							case 64:
							{
								List<double> list = new List<double>();
								int num22 = 0;
								num = (short)303235161;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 66:
							{
								FDYDataFormats fdydataFormats;
								switch (fdydataFormats)
								{
								case FDYDataFormats.MA:
								{
									double num17 = num17 * 3.141592653589793 / 180.0;
									double num16;
									Complex complex_ = Complex.FromPolarCoordinates(num16, num17);
									num = (short)1949827108;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case FDYDataFormats.DB:
								{
									double num16 = Math.Pow(10.0, num16 / 20.0);
									double num17 = num17 * 3.141592653589793 / 180.0;
									Complex complex_ = Complex.FromPolarCoordinates(num16, num17);
									num = (short)249823233;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case FDYDataFormats.RI:
								{
									double num16;
									double num17;
									Complex complex_ = new Complex(num16, num17);
									num = (short)1969029130;
									num2 = (int)((IntPtr)num);
									continue;
								}
								default:
									num = (short)521011286;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 67:
							{
								int num12 = 0;
								num = (short)1354104859;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 68:
								if (!text.TrimStart(Array.Empty<char>()).StartsWith("!"))
								{
									num = (short)1487667262;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 69:
								goto IL_EB;
							case 70:
								goto IL_3BB;
							case 72:
								goto IL_387;
							case 73:
								num = (short)46071845;
								num2 = (int)((IntPtr)num);
								continue;
							case 74:
							{
								int num15;
								num15++;
								num = (short)391118854;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 75:
							{
								int num8;
								num8++;
								num = (short)545587230;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 76:
								if (text.Contains('!'))
								{
									num = (short)1104281616;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_31F;
							case 78:
								if (text.ToLower().Contains("[end]"))
								{
									num = (short)1255211026;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1101660228;
								num2 = (int)((IntPtr)num);
								continue;
							case 81:
							{
								if (num9 >= this.method_0())
								{
									num = (short)1135083595;
									num2 = (int)((IntPtr)num);
									continue;
								}
								List<double> list;
								int num11;
								double num10 = list[num11];
								num = (short)730464341;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 83:
							{
								int num8;
								if (num8 >= this.method_0())
								{
									num = (short)248905730;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num9 = 0;
								num = (short)1236533280;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 84:
							{
								int num5;
								num5++;
								num = (short)1078591523;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 85:
							{
								int num8;
								if (num8 <= num9)
								{
									num = (short)1452539909;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_62;
							}
							case 86:
								num = (short)630718502;
								num2 = (int)((IntPtr)num);
								continue;
							case 87:
								goto IL_1046;
							case 88:
								if (!text.TrimStart(Array.Empty<char>()).StartsWith("#"))
								{
									num = (short)1699217471;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 89:
							{
								if (this.method_8() == TouchstoneMatrixFormat.Full)
								{
									num = (short)34734137;
									num2 = (int)((IntPtr)num);
									continue;
								}
								int num22 = this.method_0() * this.method_0() + this.method_0() + 1;
								num = (short)967639120;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 90:
								if (this.method_8() != TouchstoneMatrixFormat.Full)
								{
									num = (short)1190789212;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_EB;
							case 92:
							{
								double[,] array = new double[this.method_0(), this.method_0()];
								List<double> list;
								double item = list[0];
								int num11 = 1;
								num = (short)166395918;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 93:
								goto IL_62;
							case 94:
								goto IL_45;
							}
							break;
							IL_45:
							num3 = 0;
							num4 = 0;
							num = (short)998309940;
							num2 = (int)((IntPtr)num);
							continue;
							IL_62:
							num9++;
							num = (short)1023017003;
							num2 = (int)((IntPtr)num);
							continue;
							IL_EB:
							num = (short)848429111;
							num2 = (int)((IntPtr)num);
							continue;
							IL_279:
							num = (short)58064972;
							num2 = (int)((IntPtr)num);
							continue;
							IL_31F:
							num = (short)2031747106;
							num2 = (int)((IntPtr)num);
							continue;
							IL_387:
							num13++;
							num = (short)872480807;
							num2 = (int)((IntPtr)num);
							continue;
							IL_3BB:
							num19++;
							num = (short)31653903;
							num2 = (int)((IntPtr)num);
							continue;
							IL_563:
							num7++;
							num = (short)620429391;
							num2 = (int)((IntPtr)num);
						}
					}
				}
				IL_103B:
				throw new Exception("File format error");
				IL_1046:;
			}
			finally
			{
				num = (short)662700033;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_10B1;
					case 2:
						num = (short)215613441;
						if (num == 0)
						{
						}
						((IDisposable)streamReader).Dispose();
						num = (short)1411514368;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (streamReader == null)
					{
						break;
					}
					num = (short)1091108866;
					num2 = (int)((IntPtr)num);
				}
				IL_10B1:;
			}
			num = (short)1965162496;
			return;
		}
		}
	}

	// Token: 0x04000057 RID: 87
	private const double double_0 = 3.141592653589793;

	// Token: 0x04000058 RID: 88
	private readonly string string_0 = string.Empty;

	// Token: 0x04000059 RID: 89
	[CompilerGenerated]
	private int int_0;

	// Token: 0x0400005A RID: 90
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x0400005B RID: 91
	[CompilerGenerated]
	private string string_1;

	// Token: 0x0400005C RID: 92
	[CompilerGenerated]
	private int int_1;

	// Token: 0x0400005D RID: 93
	[CompilerGenerated]
	private TouchstoneMatrixFormat touchstoneMatrixFormat_0;

	// Token: 0x0400005E RID: 94
	private List<double> list_0 = new List<double>();

	// Token: 0x0400005F RID: 95
	private List<GClass18> list_1 = new List<GClass18>();

	// Token: 0x04000060 RID: 96
	[CompilerGenerated]
	private string string_2;

	// Token: 0x04000061 RID: 97
	[CompilerGenerated]
	private FDYDataFormats fdydataFormats_0;

	// Token: 0x04000062 RID: 98
	[CompilerGenerated]
	private double double_1;

	// Token: 0x04000063 RID: 99
	[CompilerGenerated]
	private GClass16[] gclass16_0;

	// Token: 0x04000064 RID: 100
	[CompilerGenerated]
	private DutPortsMapping dutPortsMapping_0;

	// Token: 0x04000065 RID: 101
	[NonSerialized]
	string string_3 = 32;
}
