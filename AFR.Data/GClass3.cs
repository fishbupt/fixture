using System;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR.Data;
using MathNet.Numerics.LinearAlgebra.Complex;

// Token: 0x02000006 RID: 6
[ComVisible(false)]
public class GClass3
{
	// Token: 0x0600002B RID: 43 RVA: 0x000050DC File Offset: 0x000032DC
	public static void smethod_0(string string_1, string string_2, string string_3, string string_4)
	{
		short num = (short)1679884288;
		switch (num)
		{
		}
		SParameterDataSet sparameterDataSet_;
		SParameterDataSet sparameterDataSet;
		SParameterDataSet sparameterDataSet_2;
		SParameterDataSet sparameterDataSet2;
		for (;;)
		{
			sparameterDataSet_ = null;
			sparameterDataSet = null;
			sparameterDataSet_2 = null;
			sparameterDataSet2 = null;
			num = (short)2135621636;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					sparameterDataSet2 = sparameterDataSet.method_0();
					num = (short)211222536;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					if (!File.Exists(string_2))
					{
						goto IL_289;
					}
					num = (short)557021439;
					short num3 = num;
					num = (short)2096331007;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_8C;
					default:
						num = (short)1119223808;
						if (num == 0)
						{
						}
						num = (short)2113208330;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					num = (short)1422393357;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (!string.IsNullOrWhiteSpace(string_3))
					{
						num = (short)687603717;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_108;
				case 4:
					if (!string.IsNullOrWhiteSpace(string_1))
					{
						num = (short)1815740418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_53;
				case 5:
					num = (short)951713801;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					sparameterDataSet_2 = SParameterDataSet.smethod_0(string_3, false, false, false);
					num = (short)58458119;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_108;
				case 8:
					goto IL_2BC;
				case 9:
					if (File.Exists(string_3))
					{
						num = (short)1371734022;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_29A;
				case 10:
					sparameterDataSet = SParameterDataSet.smethod_0(string_2, false, false, false);
					num = (short)765460480;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					num = (short)1351352321;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					goto IL_8C;
				case 13:
					if (File.Exists(string_1))
					{
						num = (short)1487929359;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2AB;
				case 14:
					goto IL_53;
				case 15:
					sparameterDataSet_ = SParameterDataSet.smethod_0(string_1, false, false, false);
					num = (short)1438187521;
					if (num == 0)
					{
					}
					num = (short)2063335438;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_53:
				num = (short)921894915;
				num2 = (int)((IntPtr)num);
				continue;
				IL_8C:
				if (!string.IsNullOrWhiteSpace(string_2))
				{
					num = (short)1952055307;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_2BC;
				IL_108:
				num = (short)1516634124;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_289:
		throw new Exception("File of DUT does not exist: " + string_2);
		IL_29A:
		throw new Exception("File of right side network does not exist: " + string_3);
		IL_2AB:
		throw new Exception("File of left side network does not exist: " + string_1);
		IL_2BC:
		num = (short)1406402560;
		GClass3.smethod_1(sparameterDataSet_, sparameterDataSet, sparameterDataSet_2, sparameterDataSet2);
		GClass3.smethod_8(string_4, sparameterDataSet2);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000053C0 File Offset: 0x000035C0
	public static void smethod_1(SParameterDataSet sparameterDataSet_0, SParameterDataSet sparameterDataSet_1, SParameterDataSet sparameterDataSet_2, SParameterDataSet sparameterDataSet_3)
	{
		short num = (short)460632746;
		short num2 = num;
		num = (short)22917802;
		switch (num2 == num)
		{
		default:
			num = (short)491585536;
			if (num == 0)
			{
			}
			num = (short)812843009;
			if (num == 0)
			{
			}
			num = (short)1760428032;
			GClass3.smethod_3(sparameterDataSet_0, sparameterDataSet_1, sparameterDataSet_2, sparameterDataSet_3, true);
			return;
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00005434 File Offset: 0x00003634
	public static void smethod_2(SParameterDataSet sparameterDataSet_0, SParameterDataSet sparameterDataSet_1, SParameterDataSet sparameterDataSet_2, SParameterDataSet sparameterDataSet_3)
	{
		short num = (short)1869444088;
		short num2 = num;
		num = (short)250508280;
		switch (num2 == num)
		{
		default:
			num = (short)2084044801;
			if (num == 0)
			{
			}
			num = (short)593559552;
			if (num == 0)
			{
			}
			num = (short)643301376;
			GClass3.smethod_3(sparameterDataSet_0, sparameterDataSet_1, sparameterDataSet_2, sparameterDataSet_3, false);
			return;
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000054A8 File Offset: 0x000036A8
	private static void smethod_3(SParameterDataSet sparameterDataSet_0, SParameterDataSet sparameterDataSet_1, SParameterDataSet sparameterDataSet_2, SParameterDataSet sparameterDataSet_3, bool bool_0)
	{
		short num = (short)2011365376;
		switch (num)
		{
		}
		for (;;)
		{
			int numOfSingleEndedPorts = sparameterDataSet_1.DutPortsCfg.NumOfSingleEndedPorts;
			bool flag = true;
			num = (short)1645805590;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				DenseMatrix denseMatrix;
				bool flag2;
				DenseMatrix denseMatrix3;
				DenseMatrix denseMatrix_;
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
				{
					if (bool_0)
					{
						num = (short)384630804;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DenseMatrix denseMatrix2;
					denseMatrix = denseMatrix2;
					num = (short)55836675;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					if (!flag && flag2)
					{
						num = (short)890044418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1238695969;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					denseMatrix_ = denseMatrix3 * denseMatrix;
					num = (short)827785226;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				case 24:
					goto IL_151;
				case 4:
				{
					DenseMatrix denseMatrix4;
					denseMatrix_ = denseMatrix4 * denseMatrix3;
					num = (short)878444576;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					if (flag)
					{
						num = (short)1661534214;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_86;
				case 6:
				{
					DenseMatrix denseMatrix5 = GClass3.smethod_10(GClass3.smethod_4(sparameterDataSet_0, num3));
					num = (short)669909022;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					return;
				case 8:
				{
					if (num3 >= num4)
					{
						num = (short)1094647815;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DenseMatrix denseMatrix4 = null;
					num = (short)771489797;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
					if (flag)
					{
						num = (short)137494546;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2F6;
				case 10:
				case 17:
				case 29:
				case 32:
					GClass3.smethod_5(GClass3.smethod_11(denseMatrix_), sparameterDataSet_3, num3);
					num3++;
					num = (short)1098645516;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_1B8;
				case 12:
				case 26:
					num = (short)1499136008;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (!flag2)
					{
						num = (short)653590532;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2F6;
				case 14:
				case 31:
					goto IL_86;
				case 15:
				{
					DenseMatrix denseMatrix2 = GClass3.smethod_10(GClass3.smethod_4(sparameterDataSet_2, num3));
					num = (short)1912471552;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 16:
					if (flag2)
					{
						num = (short)1995243535;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_151;
				case 18:
					num = (short)1167654925;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
				{
					DenseMatrix denseMatrix4;
					denseMatrix_ = denseMatrix4 * denseMatrix3 * denseMatrix;
					num = (short)646774801;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 20:
				{
					num = (short)692190073;
					short num5 = num;
					num = (short)707918713;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_19E;
					default:
					{
						num = (short)1690501120;
						if (num == 0)
						{
						}
						DenseMatrix denseMatrix2;
						denseMatrix = DenseMatrix.OfMatrix(denseMatrix2.Inverse());
						num = (short)1105199128;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 21:
					flag = false;
					num = (short)495124491;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					goto IL_19E;
				case 23:
				{
					DenseMatrix denseMatrix5;
					DenseMatrix denseMatrix4 = DenseMatrix.OfMatrix(denseMatrix5.Inverse());
					num = (short)1050345486;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 25:
					if (sparameterDataSet_2 == null)
					{
						num = (short)218234907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E7;
				case 27:
					flag2 = false;
					num = (short)1107492892;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					goto IL_E7;
				case 30:
				{
					num = (short)279117825;
					if (num == 0)
					{
					}
					if (bool_0)
					{
						num = (short)770899991;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DenseMatrix denseMatrix5;
					DenseMatrix denseMatrix4 = denseMatrix5;
					num = (short)1112145951;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 33:
					if (flag && flag2)
					{
						num = (short)1164902419;
						num2 = (int)((IntPtr)num);
						continue;
					}
					denseMatrix_ = DenseMatrix.OfMatrix(denseMatrix3);
					num = (short)770703389;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_86:
				denseMatrix = null;
				num = (short)1523712016;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E7:
				num4 = sparameterDataSet_1.method_13();
				num3 = 0;
				num = (short)1857421338;
				num2 = (int)((IntPtr)num);
				continue;
				IL_151:
				denseMatrix3 = GClass3.smethod_10(GClass3.smethod_4(sparameterDataSet_1, num3));
				denseMatrix_ = null;
				num = (short)1796472841;
				num2 = (int)((IntPtr)num);
				continue;
				IL_19E:
				if (sparameterDataSet_0 == null)
				{
					num = (short)1866792981;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_1B8:
				flag2 = true;
				num = (short)738066432;
				num = (short)1828716569;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2F6:
				num = (short)903020545;
				num2 = (int)((IntPtr)num);
			}
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x000059A4 File Offset: 0x00003BA4
	public static DenseMatrix smethod_4(SParameterDataSet sparameterDataSet_0, int int_0)
	{
		short num = (short)113049600;
		switch (num)
		{
		}
		DenseMatrix denseMatrix;
		for (;;)
		{
			int numOfSingleEndedPorts = sparameterDataSet_0.DutPortsCfg.NumOfSingleEndedPorts;
			denseMatrix = new DenseMatrix(numOfSingleEndedPorts);
			int num2 = 1;
			num = (short)757071874;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num2++;
					num = (short)2034958337;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
				case 2:
					num = (short)742129671;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				case 5:
					num = (short)1048248326;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					num = (short)1492817909;
					short num4 = num;
					num = (short)2052298741;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_59;
					}
					goto Block_3;
				}
				case 6:
				{
					int num5;
					if (num5 > numOfSingleEndedPorts)
					{
						goto IL_59;
					}
					Complex complex = GClass3.smethod_6(sparameterDataSet_0, num2, num5, int_0);
					denseMatrix.At(num2 - 1, num5 - 1, complex);
					num5++;
					num = (short)1197539329;
					if (num == 0)
					{
					}
					num = (short)2073100291;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				{
					if (num2 > numOfSingleEndedPorts)
					{
						num = (short)989790212;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num5 = 1;
					num = (short)315686917;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_59:
				num = (short)522256384;
				num = (short)1752432640;
				num3 = (int)((IntPtr)num);
			}
		}
		Block_3:
		num = (short)2144796672;
		if (num == 0)
		{
		}
		return denseMatrix;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00005B40 File Offset: 0x00003D40
	public static void smethod_5(DenseMatrix denseMatrix_1, SParameterDataSet sparameterDataSet_0, int int_0)
	{
		short num = (short)1510670336;
		switch (num)
		{
		}
		for (;;)
		{
			int rowCount = denseMatrix_1.RowCount;
			int num2 = 0;
			num = (short)2144534530;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num2++;
					num = (short)1234698241;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
				case 2:
					num = (short)587988999;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				case 5:
					num = (short)307757062;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					num = (short)53659081;
					short num4 = num;
					num = (short)177456585;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_59;
					}
					goto Block_3;
				}
				case 6:
				{
					int num5;
					if (num5 >= rowCount)
					{
						goto IL_59;
					}
					Complex complex_ = denseMatrix_1.At(num2, num5);
					int int_ = num2 + 1;
					int int_2 = num5 + 1;
					GClass3.smethod_7(complex_, sparameterDataSet_0, int_, int_2, int_0);
					num5++;
					num = (short)1365114883;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				{
					if (num2 >= rowCount)
					{
						num = (short)1025900548;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num5 = 0;
					num = (short)1177550853;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_59:
				num = (short)628359168;
				num = (short)398000128;
				num3 = (int)((IntPtr)num);
			}
		}
		Block_3:
		num = (short)344326145;
		if (num == 0)
		{
		}
		num = (short)1708851200;
		if (num == 0)
		{
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00005CD0 File Offset: 0x00003ED0
	public static Complex smethod_6(SParameterDataSet sparameterDataSet_0, int int_0, int int_1, int int_2)
	{
		short num = (short)1309671425;
		if (num == 0)
		{
		}
		num = (short)241115248;
		short num2 = num;
		num = (short)1698570352;
		switch (num2 == num)
		{
		default:
			num = (short)674496512;
			if (num == 0)
			{
			}
			num = (short)1677524992;
			return sparameterDataSet_0.method_23(int_0, int_1, true).method_8(int_2);
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00005D50 File Offset: 0x00003F50
	public static void smethod_7(Complex complex_0, SParameterDataSet sparameterDataSet_0, int int_0, int int_1, int int_2)
	{
		short num = (short)354462691;
		short num2 = num;
		num = (short)6466531;
		switch (num2 == num)
		{
		default:
			num = (short)609878017;
			if (num == 0)
			{
			}
			num = (short)1347551232;
			if (num == 0)
			{
			}
			num = (short)613810176;
			sparameterDataSet_0.method_23(int_0, int_1, true).method_9(complex_0, int_2);
			return;
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00005DD0 File Offset: 0x00003FD0
	public static void smethod_8(string string_1, SParameterDataSet sparameterDataSet_0)
	{
		if (sparameterDataSet_0 != null)
		{
			short num = (short)510853120;
			num = (short)132916744;
			short num2 = num;
			num = (short)173286920;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)753795072;
				if (num == 0)
				{
				}
				num = (short)16384001;
				if (num != 0)
				{
				}
				GClass24 gclass = new GClass24();
				gclass.method_1(GClass14.smethod_3(sparameterDataSet_0.DutPortsCfg.NumOfSingleEndedPorts));
				gclass.method_7(SParameterFrequencyUnit.MHz);
				gclass.method_9(FDYDataFormats.RI);
				gclass.method_3(new string[]
				{
					"Deembedding Applied"
				});
				gclass.method_16(string_1, sparameterDataSet_0);
				return;
			}
			}
		}
		throw new Exception("No de-embedded DUT data.");
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00005E90 File Offset: 0x00004090
	private static DenseMatrix smethod_9(int int_0)
	{
		for (;;)
		{
			bool flag = false;
			short num = (short)1038745601;
			if (num != 0)
			{
			}
			num = (short)1322450944;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (GClass3.denseMatrix_0 == null)
					{
						num = (short)215875589;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)240779267;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (flag)
					{
						num = (short)1351483401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B7;
				case 2:
					goto IL_111;
				case 3:
					if (GClass3.denseMatrix_0.RowCount == int_0)
					{
						num = (short)142409735;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_111;
				case 4:
					if (GClass3.denseMatrix_0.ColumnCount != int_0)
					{
						num = (short)1678049282;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_46;
				case 5:
					goto IL_B6;
				case 6:
				{
					num = (short)456256366;
					short num3 = num;
					num = (short)245230446;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B6;
					default:
						num = (short)187695104;
						if (num != 0)
						{
							goto IL_46;
						}
						goto IL_46;
					}
					break;
				}
				case 7:
					num = (short)476053508;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_46;
				case 9:
					num = (short)953090048;
					GClass3.denseMatrix_0 = DenseMatrix.Identity(int_0);
					num = (short)2025979914;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					goto IL_1B7;
				}
				break;
				IL_46:
				num = (short)633864193;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B6:
				flag = true;
				num = (short)749928456;
				num2 = (int)((IntPtr)num);
				continue;
				IL_111:
				flag = true;
				num = (short)77463558;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_1B7:
		return GClass3.denseMatrix_0;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0000605C File Offset: 0x0000425C
	public static DenseMatrix smethod_10(DenseMatrix denseMatrix_1)
	{
		short num = (short)1995440128;
		switch (num)
		{
		}
		DenseMatrix denseMatrix2;
		DenseMatrix denseMatrix3;
		for (;;)
		{
			int rowCount = denseMatrix_1.RowCount;
			DenseMatrix denseMatrix = GClass3.smethod_9(rowCount);
			denseMatrix2 = new DenseMatrix(rowCount);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			num = (short)137691138;
			int num5 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num5)
				{
				case 0:
				case 2:
				{
					num = (short)2110999846;
					short num6 = num;
					num = (short)599412006;
					switch ((num6 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_21;
					default:
						num = (short)872611840;
						if (num == 0)
						{
						}
						num = (short)1320615940;
						num5 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					num = (short)1673134081;
					if (num != 0)
					{
						goto IL_21;
					}
					goto IL_21;
				case 3:
				{
					denseMatrix3 = new DenseMatrix(rowCount);
					num2 = 1;
					num3 = 1;
					int num7 = 0;
					num = (short)1948385280;
					num = (short)412221446;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					if (num2 >= rowCount)
					{
						num = (short)914096131;
						num5 = (int)((IntPtr)num);
						continue;
					}
					denseMatrix2.SetRow(num4, denseMatrix.Row(num3));
					num4++;
					denseMatrix2.SetRow(num4, denseMatrix_1.Row(num2));
					num4++;
					num2 += 2;
					num3 += 2;
					num = (short)1100939264;
					num5 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					if (num2 >= rowCount)
					{
						num = (short)1368850439;
						num5 = (int)((IntPtr)num);
						continue;
					}
					int num7;
					denseMatrix3.SetRow(num7, denseMatrix_1.Row(num2));
					num7++;
					denseMatrix3.SetRow(num7, denseMatrix.Row(num3));
					num7++;
					num2 += 2;
					num3 += 2;
					num = (short)1763704833;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_21;
				case 7:
					goto IL_1FC;
				}
				break;
				IL_21:
				num = (short)737148933;
				num5 = (int)((IntPtr)num);
			}
		}
		IL_1FC:
		DenseMatrix denseMatrix4 = DenseMatrix.OfMatrix(denseMatrix3.Inverse());
		return denseMatrix2 * denseMatrix4;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0000627C File Offset: 0x0000447C
	public static DenseMatrix smethod_11(DenseMatrix denseMatrix_1)
	{
		short num = (short)1096810496;
		switch (num)
		{
		}
		DenseMatrix denseMatrix2;
		DenseMatrix denseMatrix3;
		for (;;)
		{
			int rowCount = denseMatrix_1.RowCount;
			DenseMatrix denseMatrix = GClass3.smethod_9(rowCount);
			denseMatrix2 = new DenseMatrix(rowCount);
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			num = (short)16777218;
			int num5 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num5)
				{
				case 0:
					goto IL_146;
				case 1:
				case 6:
					goto IL_21;
				case 2:
					num = (short)846856193;
					if (num == 0)
					{
						goto IL_146;
					}
					goto IL_146;
				case 3:
				{
					denseMatrix3 = new DenseMatrix(rowCount);
					num2 = 0;
					num3 = 1;
					int num6 = 0;
					num = (short)682295296;
					num = (short)918421510;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					if (num2 >= rowCount)
					{
						num = (short)632291331;
						num5 = (int)((IntPtr)num);
						continue;
					}
					denseMatrix2.SetRow(num4, denseMatrix_1.Row(num2));
					num4++;
					denseMatrix2.SetRow(num4, denseMatrix.Row(num3));
					num4++;
					num2 += 2;
					num3 += 2;
					num = (short)1589706752;
					num5 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					if (num2 >= rowCount)
					{
						num = (short)17825799;
						num5 = (int)((IntPtr)num);
						continue;
					}
					int num6;
					denseMatrix3.SetRow(num6, denseMatrix_1.Row(num2));
					num6++;
					denseMatrix3.SetRow(num6, denseMatrix.Row(num3));
					num6++;
					num2 += 2;
					num3 += 2;
					num = (short)1303379969;
					num5 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					goto IL_1F2;
				}
				break;
				IL_21:
				num = (short)1716125701;
				num5 = (int)((IntPtr)num);
				continue;
				IL_146:
				num = (short)553852627;
				short num7 = num;
				num = (short)517021395;
				switch ((num7 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_21;
				default:
					num = (short)1104936960;
					if (num == 0)
					{
					}
					num = (short)923336708;
					num5 = (int)((IntPtr)num);
					break;
				}
			}
		}
		IL_1F2:
		DenseMatrix denseMatrix4 = DenseMatrix.OfMatrix(denseMatrix3.Inverse());
		return denseMatrix2 * denseMatrix4;
	}

	// Token: 0x0400000A RID: 10
	private static DenseMatrix denseMatrix_0;

	// Token: 0x0400000B RID: 11
	[NonSerialized]
	string string_0 = 32;
}
