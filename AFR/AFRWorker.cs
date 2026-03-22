using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AFR.Data;
using AFR.UI;
using PLTS;

namespace AFR
{
	// Token: 0x02000058 RID: 88
	[ComVisible(false)]
	public abstract class AFRWorker
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x000023DF File Offset: 0x000005DF
		public AFRWorker(AutoFixtureRemoval parent)
		{
			this.theAFR = parent;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0005B77C File Offset: 0x0005997C
		protected bool DebugModeON
		{
			get
			{
				short num = (short)1888314252;
				short num2 = num;
				num = (short)2031838092;
				switch (num2 == num)
				{
				default:
					num = (short)1927020545;
					if (num == 0)
					{
					}
					num = (short)1500381184;
					if (num == 0)
					{
					}
					num = (short)166592512;
					return false;
				}
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0005B7E8 File Offset: 0x000599E8
		public bool AnyReflectionStandardUsed()
		{
			for (;;)
			{
				int count = this.StdCollection.Count;
				int num = 0;
				short num2 = (short)1468465157;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_B0;
					case 1:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.StandardType.IsReflection())
						{
							num2 = (short)833093638;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						goto IL_24;
					}
					case 2:
					{
						if (num >= count)
						{
							num2 = (short)1098121220;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						FixtureStandard fixtureStandard = this.StdCollection[num];
						num2 = (short)1744961537;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					case 3:
						return true;
					case 4:
						return false;
					case 5:
					{
						num2 = (short)1217020687;
						short num4 = num2;
						num2 = (short)319701775;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							return true;
						default:
							num2 = (short)722796544;
							num2 = (short)337313792;
							if (num2 == 0)
							{
								goto IL_B0;
							}
							goto IL_B0;
						}
						break;
					}
					case 6:
						num2 = (short)1922695169;
						if (num2 == 0)
						{
						}
						num2 = (short)470155271;
						num3 = (int)((IntPtr)num2);
						continue;
					case 7:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.IsUse())
						{
							num2 = (short)1487077379;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						goto IL_24;
					}
					}
					break;
					IL_24:
					num++;
					num2 = (short)1689190400;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_B0:
					num2 = (short)1179123714;
					num3 = (int)((IntPtr)num2);
				}
			}
			return false;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0005B95C File Offset: 0x00059B5C
		public bool ContainDCPoint(string filePath)
		{
			short num = (short)820521132;
			short num2 = num;
			num = (short)1643456684;
			switch (num2 == num)
			{
			default:
				num = (short)2076573697;
				if (num == 0)
				{
				}
				num = (short)2080636928;
				if (num == 0)
				{
				}
				num = (short)150405120;
				return SParameterDataSet.a(filePath, false, false, false).p();
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0005B9D4 File Offset: 0x00059BD4
		public bool Has_Any_Std_Been_Measured()
		{
			short num = (short)1929052174;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					if (this.StdCollection[num3].IsMeasured)
					{
						num = (short)88014857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 1:
					if (this.IsStdFixturedDutUsed)
					{
						num = (short)2092564495;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17A;
				case 2:
					num = (short)593625088;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.StdSecond2XThru.IsMeasured)
					{
						num = (short)1754202116;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BC;
				case 4:
					return true;
				case 5:
					if (this.Std2XThru.IsMeasured)
					{
						num = (short)442892294;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_12B;
				case 6:
					return true;
				case 7:
				case 19:
					num = (short)259719186;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_2CC;
				case 9:
					return true;
				case 10:
					if (this.IsStdSecond2XThruUsed)
					{
						num = (short)1583808525;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BC;
				case 11:
					goto IL_2D9;
				case 12:
					if (this.StdFixturedDut.IsMeasured)
					{
						num = (short)459472907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17A;
				case 13:
					num = (short)1348009987;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					goto IL_10D;
				case 15:
					num = (short)1669791756;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					num = (short)2007760901;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (this.StdCollection[num3].IsUse())
					{
						num = (short)1858285274;
						short num4 = num;
						num = (short)924331738;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2D9;
						default:
							num = (short)175308800;
							if (num == 0)
							{
							}
							num = (short)160956418;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					break;
				case 18:
					if (num3 >= count)
					{
						num = (short)873791496;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1577844753;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_10D;
				}
				num3++;
				num = (short)79101959;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10D:
				if (this.IsStd2XThruUsed)
				{
					num = (short)2112356368;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_12B:
				num = (short)1280311306;
				num2 = (int)((IntPtr)num);
				continue;
				IL_17A:
				count = this.StdCollection.Count;
				num3 = 0;
				num = (short)930676755;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1BC:
				num = (short)2026176513;
				num2 = (int)((IntPtr)num);
			}
			return true;
			IL_2CC:
			num = (short)734593024;
			return false;
			IL_2D9:
			num = (short)1498873857;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0005BCCC File Offset: 0x00059ECC
		private string method_0(FixtureStandard fixtureStandard_0)
		{
			short num;
			for (;;)
			{
				FixtureNames fixtureName = fixtureStandard_0.FixtureName;
				StandardTypes standardType = fixtureStandard_0.StandardType;
				string text = string.Format("_std{0}{1}", fixtureName.GetFixtureNumberString(), standardType.ToDisplayName(false));
				if (new Regex("^_std(A|B)\\d{0,2}(Open|Short)$", RegexOptions.IgnoreCase).Match(text).Success)
				{
					return text;
				}
				num = (short)566493184;
				num = (short)586849469;
				short num2 = num;
				num = (short)517971133;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_78;
				}
			}
			IL_78:
			num = (short)1407188992;
			if (num == 0)
			{
			}
			num = (short)1477050369;
			if (num == 0)
			{
			}
			return string.Empty;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0005BD7C File Offset: 0x00059F7C
		public string[] SaveMeasuredStandards_PeekFileNames(string string_0, string fileBaseName)
		{
			short num = (short)1473511424;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)1618411548;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureStandard fixtureStandard;
					int num3;
					int count;
					string text;
					switch (num2)
					{
					case 0:
						if (fixtureStandard.StandardType.IsReflection())
						{
							num = (short)1919483914;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_183;
					case 1:
					{
						num = (short)528220160;
						string str = "_stdSecond2XThru";
						num = (short)1199243297;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_FA;
					case 3:
						if (this.IsStdSecond2XThruUsed)
						{
							num = (short)1257701408;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_206;
					case 4:
						if (this.StdFixturedDut.IsMeasured)
						{
							num = (short)1121386502;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9E;
					case 5:
						goto IL_183;
					case 6:
					{
						string item = this.SaveMeasuredStandards_Thru_PeekFileName(string_0, fileBaseName + "_stdFixturedDUT", this.StdFixturedDut);
						list.Add(item);
						num = (short)1158873102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_206;
					case 8:
						num = (short)760348676;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)829030400;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_2EF;
					case 11:
						if (num3 >= count)
						{
							num = (short)483655695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureStandard = this.StdCollection[num3];
						num = (short)1491206168;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					case 16:
					{
						string str2;
						string item2 = this.SaveMeasuredStandards_Thru_PeekFileName(string_0, fileBaseName + str2, this.Std2XThru);
						list.Add(item2);
						num = (short)1494024194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					case 27:
						num = (short)289210379;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_9E;
					case 15:
						goto IL_56C;
					case 17:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)1542062100;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_183;
					case 18:
						if (this.Std2XThru.IsMeasured)
						{
							num = (short)421724186;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FA;
					case 19:
					{
						string str2 = "_std2XThru";
						num = (short)1174317111;
						short num4 = num;
						num = (short)1562552375;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2EF;
						default:
							num = (short)927268864;
							if (num == 0)
							{
							}
							num = (short)372637708;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 20:
					{
						string item3 = this.SaveMeasuredStandards_Reflect_PeekFileName(string_0, fileBaseName + text, fixtureStandard);
						list.Add(item3);
						num = (short)2058747909;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)113180691;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str2 = "_stdThru";
						num = (short)737542160;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						if (this.StdSecond2XThru.IsMeasured)
						{
							num = (short)3670041;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_206;
					case 23:
					{
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)200540161;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str = "_stdSecondThru";
						num = (short)841351197;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (fixtureStandard.IsUse())
						{
							num = (short)421855241;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_183;
					case 25:
					{
						string str = string.Empty;
						num = (short)789577751;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						string str2 = string.Empty;
						num = (short)1989607445;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						if (this.IsStd2XThruUsed)
						{
							num = (short)2140405790;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FA;
					case 29:
					case 33:
					{
						string str;
						string item4 = this.SaveMeasuredStandards_Thru_PeekFileName(string_0, fileBaseName + str, this.StdSecond2XThru);
						list.Add(item4);
						num = (short)1506410503;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						num = (short)645005330;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						num = (short)1828454401;
						if (num == 0)
						{
						}
						if (this.IsStdFixturedDutUsed)
						{
							num = (short)1475936264;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9E;
					case 32:
						num = (short)2112815126;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_9E:
					count = this.StdCollection.Count;
					num3 = 0;
					num = (short)447086605;
					num2 = (int)((IntPtr)num);
					continue;
					IL_FA:
					num = (short)712114179;
					num2 = (int)((IntPtr)num);
					continue;
					IL_183:
					num3++;
					num = (short)1082064923;
					num2 = (int)((IntPtr)num);
					continue;
					IL_206:
					num = (short)1702625311;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2EF:
					text = this.method_0(fixtureStandard);
					num = (short)1304494097;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_56C:
			return list.ToArray();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0005C2FC File Offset: 0x0005A4FC
		public string SaveMeasuredStandards_Thru_PeekFileName(string string_0, string fileName, FixtureStandard fixtureStandard_0)
		{
			short num = (short)1392377863;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)738918406;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)185335812;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_187;
				case 2:
					if (fixtureStandard_0 is FixtureDifferentialThruStandard)
					{
						num = (short)271908865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1842544640;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_1D6;
				case 4:
					num = (short)406978561;
					if (num == 0)
					{
					}
					if (fixtureStandard_0 is FixtureSingleEndedReflectStandard)
					{
						num = (short)1694171145;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1753874440;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_199;
				case 6:
					goto IL_1AB;
				case 8:
					if (fixtureStandard_0 is FixtureDifferentialReflectStandard)
					{
						num = (short)868089861;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E8;
				case 9:
					goto IL_1EE;
				}
				if (fixtureStandard_0 is FixtureSingleEndedThruStandard)
				{
					num = (short)144703488;
					num = (short)1384644611;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)53943209;
					short num3 = num;
					num = (short)870980521;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1D6;
					default:
						num = (short)1995440128;
						if (num == 0)
						{
						}
						num = (short)1508769794;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
			}
			IL_187:
			return string_0 + "\\" + fileName + ".s4p";
			IL_199:
			return string_0 + "\\" + fileName + ".s2p";
			IL_1AB:
			int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
			string str = string.Format("{0}.s{1}p", fileName, numOfMeasurementPorts);
			return string_0 + "\\" + str;
			IL_1D6:
			return string_0 + "\\" + fileName + ".s2p";
			IL_1E8:
			return string.Empty;
			IL_1EE:
			return string_0 + "\\" + fileName + ".s1p";
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0005C508 File Offset: 0x0005A708
		public string SaveMeasuredStandards_Reflect_PeekFileName(string string_0, string fileName, FixtureStandard fixtureStandard_0)
		{
			short num = (short)158662657;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_A1:
				switch (num2)
				{
				case 0:
					if (fixtureStandard_0 is FixtureDifferentialReflectStandard)
					{
						num = (short)1442250755;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B9;
				case 2:
					goto IL_D9;
				case 3:
					goto IL_EB;
				}
				while (!(fixtureStandard_0 is FixtureSingleEndedReflectStandard))
				{
					num = (short)1653903778;
					short num3 = num;
					num = (short)281579938;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)794951680;
					if (num == 0)
					{
					}
					num = (short)1981284352;
					num2 = (int)((IntPtr)num);
					goto IL_A1;
				}
				num = (short)1819213826;
				num2 = (int)((IntPtr)num);
			}
			IL_B9:
			num = (short)1161297920;
			num = (short)1972436993;
			if (num == 0)
			{
			}
			return string.Empty;
			IL_D9:
			return string_0 + "\\" + fileName + ".s1p";
			IL_EB:
			return string_0 + "\\" + fileName + ".s2p";
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0005C614 File Offset: 0x0005A814
		public string[] SaveMeasuredStandards(string string_0, string fileBaseName)
		{
			short num = (short)1582104576;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)1421279252;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int count;
					switch (num2)
					{
					case 0:
					case 5:
					{
						string str;
						string item = this.SaveMeasuredStandards_Thru(string_0, fileBaseName + str, this.StdSecond2XThru);
						list.Add(item);
						num = (short)580190211;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)1646657540;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1947009051;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str = "_stdSecondThru";
						num = (short)2024472576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_215;
					case 4:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.StandardType.IsReflection())
						{
							num = (short)46596110;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					}
					case 6:
					{
						string str2 = "_std2XThru";
						num = (short)552402965;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						FixtureStandard fixtureStandard;
						string text;
						string item2 = this.SaveMeasuredStandards_Reflect(string_0, fileBaseName + text, fixtureStandard);
						list.Add(item2);
						num = (short)884146208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 22:
						num = (short)1508638758;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_32A;
					case 10:
						if (this.Std2XThru.IsMeasured)
						{
							goto IL_1B7;
						}
						goto IL_32A;
					case 11:
					{
						string text;
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)1131347975;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					}
					case 12:
						goto IL_678;
					case 13:
					{
						string str2 = string.Empty;
						num = (short)1498611747;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						FixtureStandard fixtureStandard;
						string text = this.method_0(fixtureStandard);
						num = (short)1981415435;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1095893016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string item3 = this.SaveMeasuredStandards_Thru(string_0, fileBaseName + "_stdFixturedDUT", this.StdFixturedDut);
						list.Add(item3);
						num = (short)1285029924;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (this.IsStdFixturedDutUsed)
						{
							num = (short)2091581479;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BC;
					case 17:
						if (this.StdFixturedDut.IsMeasured)
						{
							num = (short)331284510;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BC;
					case 18:
						if (this.StdSecond2XThru.IsMeasured)
						{
							num = (short)813301793;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					case 19:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1331953701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)967704591;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (this.IsStd2XThruUsed)
						{
							num = (short)1368653858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_32A;
					case 21:
					case 23:
					{
						string str2;
						string item4 = this.SaveMeasuredStandards_Thru(string_0, fileBaseName + str2, this.Std2XThru);
						list.Add(item4);
						num = (short)550699017;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						string fileName = string.Format("{0}_stdFixturedDut_Reflect", fileBaseName);
						string item5 = this.SaveMeasuredStandards_Reflect(string_0, fileName, this.StdFixturedDut);
						list.Add(item5);
						num = (short)725483546;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.IsUse())
						{
							num = (short)1464860673;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					}
					case 26:
					case 31:
					case 36:
						goto IL_BC;
					case 27:
					{
						string str = "_stdSecond2XThru";
						num = (short)1988034565;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						num = (short)713293842;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						if (this.IsStdSecond2XThruUsed)
						{
							num = (short)1617559580;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					case 30:
						num = (short)464715777;
						if (num == 0)
						{
						}
						num = (short)516358163;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						goto IL_158;
					case 33:
					{
						string str = string.Empty;
						num = (short)1617166338;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						num = (short)1704722442;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
					{
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)831848454;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string str2 = "_stdThru";
						num = (short)1650130967;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						string item6 = this.SaveMeasurementStandards_ThruCollection(string_0, fileBaseName + "_stdFixturedDUT", this.StdFixturedDut);
						list.Add(item6);
						num = (short)1024655391;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
					{
						num = (short)359858176;
						if (num3 >= count)
						{
							num = (short)1626865676;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.StdCollection[num3];
						num = (short)1675100185;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 39:
						num = (short)324665361;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_BC:
					count = this.StdCollection.Count;
					num3 = 0;
					num = (short)2073624584;
					num2 = (int)((IntPtr)num);
					continue;
					IL_158:
					num3++;
					num = (short)2019566479;
					short num4 = num;
					num = (short)854336399;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_1B7:
						num = (short)2105671693;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)905248768;
						if (num == 0)
						{
						}
						num = (short)1125515286;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_215:
					num = (short)397410320;
					num2 = (int)((IntPtr)num);
					continue;
					IL_32A:
					num = (short)449445917;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_678:
			return list.ToArray();
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0005CCA0 File Offset: 0x0005AEA0
		public string SaveMeasuredStandards_Thru(string string_0, string fileName, FixtureStandard fixtureStandard_0)
		{
			short num = (short)2049179648;
			switch (num)
			{
			default:
			{
				num = (short)1151008776;
				int num2 = (int)((IntPtr)num);
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
				string text;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (fixtureStandard_0 is FixtureDifferentialThruStandard)
						{
							num = (short)1979908103;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20C;
					case 1:
						num = (short)1047330816;
						num = (short)871235589;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)655753222;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_212;
					case 4:
						goto IL_E4;
					case 5:
						if (fixtureDifferentialThruStandard.S43 != null)
						{
							num = (short)1076494339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DB;
					case 6:
						if (fixtureDifferentialThruStandard.S21 != null)
						{
							num = (short)1750794241;
							if (num == 0)
							{
							}
							num = (short)2002255883;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DB;
					case 7:
						fixtureDifferentialThruStandard = (fixtureStandard_0 as FixtureDifferentialThruStandard);
						text = string_0 + "\\" + fileName + ".s4p";
						num = (short)1180041220;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_290;
					case 10:
						if (fixtureDifferentialThruStandard.S33 != null)
						{
							num = (short)488112129;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DB;
					case 11:
						num = (short)1052377098;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1548505940;
					short num3 = num;
					num = (short)500388692;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_E4:
						if (fixtureDifferentialThruStandard.S11 == null)
						{
							goto IL_2DB;
						}
						num = (short)979238914;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)780468224;
						if (num == 0)
						{
						}
						if (fixtureStandard_0 is FixtureSingleEndedThruStandard)
						{
							num = (short)1033175049;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)2121138176;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_20C:
				return string.Empty;
				IL_212:
				AFRWorker.Save_ts10_SE_Port1234(text, fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S11, fixtureDifferentialThruStandard.S12, fixtureDifferentialThruStandard.S13, fixtureDifferentialThruStandard.S14, fixtureDifferentialThruStandard.S21, fixtureDifferentialThruStandard.S22, fixtureDifferentialThruStandard.S23, fixtureDifferentialThruStandard.S24, fixtureDifferentialThruStandard.S31, fixtureDifferentialThruStandard.S32, fixtureDifferentialThruStandard.S33, fixtureDifferentialThruStandard.S34, fixtureDifferentialThruStandard.S41, fixtureDifferentialThruStandard.S42, fixtureDifferentialThruStandard.S43, fixtureDifferentialThruStandard.S44, this.theAFR.SystemZ0, string.Empty);
				return text;
				IL_290:
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = fixtureStandard_0 as FixtureSingleEndedThruStandard;
				string text2 = string_0 + "\\" + fileName + ".s2p";
				this.Save_ts10_SE_Port12(text2, fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S11, fixtureSingleEndedThruStandard.S12, fixtureSingleEndedThruStandard.S21, fixtureSingleEndedThruStandard.S22, this.theAFR.SystemZ0);
				return text2;
				IL_2DB:
				this.method_18(text, fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd11, fixtureDifferentialThruStandard.Sdc11, fixtureDifferentialThruStandard.Sdd12, fixtureDifferentialThruStandard.Sdc12, fixtureDifferentialThruStandard.Scd11, fixtureDifferentialThruStandard.Scc11, fixtureDifferentialThruStandard.Scd12, fixtureDifferentialThruStandard.Scc12, fixtureDifferentialThruStandard.Sdd21, fixtureDifferentialThruStandard.Sdc21, fixtureDifferentialThruStandard.Sdd22, fixtureDifferentialThruStandard.Sdc22, fixtureDifferentialThruStandard.Scd21, fixtureDifferentialThruStandard.Scc21, fixtureDifferentialThruStandard.Scd22, fixtureDifferentialThruStandard.Scc22, this.theAFR.SystemZ0);
				return text;
			}
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0005D004 File Offset: 0x0005B204
		public string SaveMeasuredStandards_Reflect(string string_0, string fileName, FixtureStandard fixtureStandard_0)
		{
			short num = (short)408944640;
			switch (num)
			{
			default:
			{
				num = (short)1981874177;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (fixtureStandard_0 is FixtureDifferentialReflectStandard)
						{
							num = (short)96665603;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F5;
					case 1:
						num = (short)2009595904;
						break;
					case 2:
						goto IL_FB;
					case 3:
						goto IL_134;
					}
					num = (short)854661702;
					short num3 = num;
					num = (short)1261181510;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1761280001;
						if (num == 0)
						{
						}
						num = (short)1980825600;
						if (num == 0)
						{
						}
						if (fixtureStandard_0 is FixtureSingleEndedReflectStandard)
						{
							num = (short)618463234;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					num = (short)404094976;
					num2 = (int)((IntPtr)num);
				}
				IL_F5:
				return string.Empty;
				IL_FB:
				string text = string_0 + "\\" + fileName + ".s1p";
				FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = fixtureStandard_0 as FixtureSingleEndedReflectStandard;
				this.Save_ts10_SE_Port1(text, fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11, this.theAFR.SystemZ0);
				return text;
				IL_134:
				string text2 = string_0 + "\\" + fileName + ".s2p";
				FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = fixtureStandard_0 as FixtureDifferentialReflectStandard;
				this.method_17(text2, fixtureDifferentialReflectStandard.Freq, fixtureDifferentialReflectStandard.Sdd11, fixtureDifferentialReflectStandard.Sdc11, fixtureDifferentialReflectStandard.Scd11, fixtureDifferentialReflectStandard.Scc11, this.theAFR.SystemZ0);
				return text2;
			}
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0005D190 File Offset: 0x0005B390
		public string SaveMeasurementStandards_ThruCollection(string string_0, string fileName, FixtureStandard fixtureStandard_0)
		{
			short num = (short)437452800;
			switch (num)
			{
			}
			string text;
			for (;;)
			{
				text = string.Empty;
				num = (short)679280650;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						FixtureDifferentialMultiportStandarnd fixtureDifferentialMultiportStandarnd = fixtureStandard_0 as FixtureDifferentialMultiportStandarnd;
						int num3 = 4 * fixtureDifferentialMultiportStandarnd.FixStandardsCount;
						text = Path.Combine(string_0, string.Format("{0}.s{1}p", fileName, num3));
						int fixStandardsCount = fixtureDifferentialMultiportStandarnd.FixStandardsCount;
						List<BalThruDataArgs> list = new List<BalThruDataArgs>();
						int num4 = 0;
						num = (short)1554317321;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)573558285;
						short num5 = num;
						num = (short)969264653;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FA;
						default:
							num = (short)1637810176;
							if (num != 0)
							{
								goto IL_21;
							}
							goto IL_21;
						}
						break;
					}
					case 2:
					case 9:
						num = (short)1619853317;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						FixtureDifferentialMultiportStandarnd fixtureDifferentialMultiportStandarnd;
						List<BalThruDataArgs> list;
						this.method_19(text, fixtureDifferentialMultiportStandarnd[0].Freq, list, this.theAFR.SystemZ0);
						num = (short)260309005;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 13:
						return text;
					case 5:
					{
						int fixStandardsCount;
						int num4;
						if (num4 >= fixStandardsCount)
						{
							num = (short)603586563;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureDifferentialMultiportStandarnd fixtureDifferentialMultiportStandarnd;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = fixtureDifferentialMultiportStandarnd[num4] as FixtureDifferentialThruStandard;
						List<BalThruDataArgs> list;
						list.Add(new BalThruDataArgs
						{
							Sdd11 = fixtureDifferentialThruStandard.Sdd11,
							Sdc11 = fixtureDifferentialThruStandard.Sdc11,
							Sdd12 = fixtureDifferentialThruStandard.Sdd12,
							Sdc12 = fixtureDifferentialThruStandard.Sdc12,
							Scd11 = fixtureDifferentialThruStandard.Scd11,
							Scc11 = fixtureDifferentialThruStandard.Scc11,
							Scd12 = fixtureDifferentialThruStandard.Scd12,
							Scc12 = fixtureDifferentialThruStandard.Scc12,
							Sdd21 = fixtureDifferentialThruStandard.Sdd21,
							Sdc21 = fixtureDifferentialThruStandard.Sdc21,
							Sdd22 = fixtureDifferentialThruStandard.Sdd22,
							Sdc22 = fixtureDifferentialThruStandard.Sdc22,
							Scd21 = fixtureDifferentialThruStandard.Scd21,
							Scc21 = fixtureDifferentialThruStandard.Scc21,
							Scd22 = fixtureDifferentialThruStandard.Scd22,
							Scc22 = fixtureDifferentialThruStandard.Scc22
						});
						num4++;
						num = (short)1521745922;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						int num6;
						int fixStandardsCount2;
						if (num6 >= fixStandardsCount2)
						{
							num = (short)29884424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedMultiportStandard fixtureSingleEndedMultiportStandard;
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = fixtureSingleEndedMultiportStandard[num6] as FixtureSingleEndedThruStandard;
						List<SeThruDataArgs> list2;
						list2.Add(new SeThruDataArgs
						{
							S11 = fixtureSingleEndedThruStandard.S11,
							S12 = fixtureSingleEndedThruStandard.S12,
							S21 = fixtureSingleEndedThruStandard.S21,
							S22 = fixtureSingleEndedThruStandard.S22
						});
						num6++;
						num = (short)1374552065;
						if (num == 0)
						{
						}
						num = (short)1522139136;
						num = (short)1068105740;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1793851392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return text;
					case 8:
					{
						FixtureSingleEndedMultiportStandard fixtureSingleEndedMultiportStandard;
						List<SeThruDataArgs> list2;
						this.method_20(text, fixtureSingleEndedMultiportStandard[0].Freq, list2, this.theAFR.SystemZ0);
						goto IL_FA;
					}
					case 10:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)262078475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1039400967;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						FixtureSingleEndedMultiportStandard fixtureSingleEndedMultiportStandard = fixtureStandard_0 as FixtureSingleEndedMultiportStandard;
						int num7 = 2 * fixtureSingleEndedMultiportStandard.FixStandardsCount;
						text = Path.Combine(string_0, string.Format("{0}.s{1}p", fileName, num7));
						int fixStandardsCount2 = fixtureSingleEndedMultiportStandard.FixStandardsCount;
						List<SeThruDataArgs> list2 = new List<SeThruDataArgs>();
						int num6 = 0;
						num = (short)1962606593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1830486022;
					num2 = (int)((IntPtr)num);
					continue;
					IL_FA:
					num = (short)2113536004;
					num2 = (int)((IntPtr)num);
				}
			}
			return text;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0005D5E8 File Offset: 0x0005B7E8
		protected static bool NeedInterpolation(double[] freqs, bool isBandLimitedDevice)
		{
			short num = (short)782172164;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					double num3;
					if (Math.Abs(Math.Abs(freqs[1] - num3) - Math.Abs(num3)) <= 5E-324)
					{
						num = (short)310706177;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				case 1:
					return false;
				case 2:
				{
					double num3;
					if (Math.Abs(num3) <= 5E-324)
					{
						num = (short)581697539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1237450752;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_155;
				case 5:
				{
					if (freqs.Length < 2)
					{
						num = (short)332136456;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double num3 = freqs[0];
					num = (short)599654402;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					return false;
				case 7:
					if (freqs == null)
					{
						num = (short)1831796742;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)575995909;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_19B;
				case 9:
					return false;
				}
				num = (short)1276313601;
				if (num == 0)
				{
				}
				if (isBandLimitedDevice)
				{
					num = (short)134938633;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1452736519;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
			IL_155:
			num = (short)1401261;
			short num4 = num;
			num = (short)884761005;
			switch ((num4 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_19B:
				num = (short)710082560;
				return false;
			default:
				num = (short)1249771520;
				if (num == 0)
				{
				}
				return false;
			}
			return false;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0005D79C File Offset: 0x0005B99C
		protected static double[] Get_Interpolation_Freqs(double[] freqs)
		{
			short num = (short)1966014464;
			switch (num)
			{
			default:
			{
				num = (short)1612447750;
				int num2 = (int)((IntPtr)num);
				List<double> list;
				for (;;)
				{
					double num3;
					double num6;
					int num7;
					switch (num2)
					{
					case 0:
					{
						double num4;
						if (num3 > num4)
						{
							num = (short)864092169;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FD;
					}
					case 1:
					{
						double num4;
						int num5 = (int)(num4 / num6);
						if (num5 <= 100001)
						{
							list = new List<double>(num5);
							num7 = 1;
							num3 = num6 * (double)1f;
							num = (short)1883439109;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_254;
					}
					case 2:
						return freqs;
					case 3:
					{
						double num8;
						double value = freqs[1] - num8;
						int num9;
						double num4 = freqs[num9 - 1];
						if (Math.Abs(Math.Abs(value) - Math.Abs(num8)) <= 5E-324)
						{
							num = (short)2037448706;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num6 = num8;
						num = (short)1086980103;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 5:
						num = (short)1138753536;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_8E;
					case 7:
						if (num6 == 0.3)
						{
							num = (short)1027014666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 8:
						break;
					case 9:
						goto IL_261;
					case 10:
						num6 = 0.4;
						num = (short)1388576776;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						return freqs;
					default:
						goto IL_8E;
					}
					num = (short)41287681;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8E:
					if (Math.Abs(freqs[0]) > 5E-324)
					{
						num = (short)179699712;
						num = (short)1532755969;
						if (num == 0)
						{
						}
						int num9 = freqs.Length;
						double num8 = freqs[0];
						num = (short)1034944515;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)540011023;
					short num10 = num;
					num = (short)1425467919;
					switch ((num10 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1279262720;
						if (num == 0)
						{
						}
						num = (short)1234763787;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_FD:
					list.Add(num3);
					num7++;
					num3 = num6 * (double)num7;
					num = (short)983695364;
					num2 = (int)((IntPtr)num);
				}
				IL_254:
				throw new Exception("The number of interpolated points for AFR is out of range(100,001) due to synchronized start frequency and step size. To avoid this, simply adjust the start/stop frequency values to decrease the number of points.");
				IL_261:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0005DA14 File Offset: 0x0005BC14
		protected bool Need_Remap_SE_Dataset(RemapPortsArgs args)
		{
			DutPortsMapping fromPortsMap = args.FromPortsMap;
			DutPortsMapping toPortsMap = args.ToPortsMap;
			if (fromPortsMap.d(toPortsMap))
			{
				short num = (short)1593956430;
				short num2 = num;
				num = (short)98687054;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1635450881;
					if (num == 0)
					{
					}
					num = (short)1137377280;
					num = (short)1429667840;
					if (num == 0)
					{
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0005DA98 File Offset: 0x0005BC98
		protected SParameterDataSet Do_Remap_SE_Dataset(RemapPortsArgs args)
		{
			short num = (short)1344667649;
			if (num != 0)
			{
			}
			for (;;)
			{
				DutPortsMapping fromPortsMap = args.FromPortsMap;
				DutPortsMapping toPortsMap = args.ToPortsMap;
				num = (short)113836039;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (toPortsMap == null)
						{
							goto IL_172;
						}
						num = (short)1859097378;
						short num3 = num;
						num = (short)275878690;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_19;
						default:
							num = (short)1383071744;
							if (num == 0)
							{
							}
							num = (short)1187905537;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)1935147012;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_15A;
					case 3:
						num = (short)1881669632;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (fromPortsMap.e(toPortsMap))
						{
							num = (short)1013514242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_172;
					case 5:
						if (fromPortsMap != null)
						{
							num = (short)309067776;
							num = (short)1465647107;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_172;
					case 6:
						num = (short)73859077;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_19;
					}
					break;
					IL_19:
					if (!args.MapSingleEndedData)
					{
						goto IL_172;
					}
					num = (short)1583415302;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_15A:
			return args.OriginalDataset.b(args.FromPortsMap, args.ToPortsMap);
			IL_172:
			return null;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0005DC18 File Offset: 0x0005BE18
		protected bool Need_Remap_BAL_Dataset(RemapPortsArgs args)
		{
			DutPortsMapping fromPortsMap = args.FromPortsMap;
			DutPortsMapping toPortsMap = args.ToPortsMap;
			if (fromPortsMap.b(toPortsMap))
			{
				short num = (short)270907221;
				short num2 = num;
				num = (short)665696085;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1319632897;
					if (num == 0)
					{
					}
					num = (short)1829896192;
					num = (short)1954676736;
					if (num == 0)
					{
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0005DC9C File Offset: 0x0005BE9C
		protected SParameterDataSet Do_Remap_BAL_Dataset(RemapPortsArgs args)
		{
			for (;;)
			{
				DutPortsMapping fromPortsMap = args.FromPortsMap;
				DutPortsMapping toPortsMap = args.ToPortsMap;
				short num = (short)1907097607;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (toPortsMap == null)
						{
							goto IL_170;
						}
						num = (short)361338486;
						short num3 = num;
						num = (short)2060883574;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06;
						default:
							num = (short)340066304;
							if (num == 0)
							{
							}
							num = (short)130088961;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)705232900;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_158;
					case 3:
						num = (short)161218560;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (fromPortsMap.c(toPortsMap))
						{
							num = (short)1804730370;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_170;
					case 5:
						if (fromPortsMap != null)
						{
							num = (short)684916737;
							if (num == 0)
							{
							}
							num = (short)343867392;
							num = (short)1829371907;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_170;
					case 6:
						num = (short)124715013;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_06;
					}
					break;
					IL_06:
					if (!args.MapMixedModeData)
					{
						goto IL_170;
					}
					num = (short)955842566;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_158:
			return args.OriginalDataset.a(args.FromPortsMap, args.ToPortsMap);
			IL_170:
			return null;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0005DE1C File Offset: 0x0005C01C
		protected bool LoadThruStandard(string filePath, FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)807534592;
			switch (num)
			{
			}
			for (;;)
			{
				SParameterDataSet sparameterDataSet = SParameterDataSet.a(filePath, false, false, false);
				num = (short)96534558;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_40;
					case 1:
						if (!sparameterDataSet.e("S12"))
						{
							num = (short)545128453;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A9;
					case 2:
					{
						double num4;
						if (fixtureSingleEndedThruStandard_0.S21[num3].Magnitude < num4)
						{
							num = (short)396623899;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D8;
					}
					case 3:
						goto IL_1C9;
					case 4:
					{
						SParameterDataSet sparameterDataSet2;
						if (sparameterDataSet2 != null)
						{
							num = (short)1919287324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					}
					case 5:
						goto IL_66C;
					case 6:
						if (!sparameterDataSet.e("S11"))
						{
							num = (short)1739784214;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2028273665;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 33:
						num = (short)1818624012;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						double num4;
						if (fixtureSingleEndedThruStandard_0.S11[num3].Magnitude < num4)
						{
							num = (short)1653342223;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C0;
					}
					case 9:
					{
						if (!sparameterDataSet.e("S22"))
						{
							num = (short)1483145227;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureSingleEndedThruStandard_0.Freq = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
						fixtureSingleEndedThruStandard_0.S11 = sparameterDataSet.a("S11", true).p();
						fixtureSingleEndedThruStandard_0.S12 = sparameterDataSet.a("S12", true).p();
						fixtureSingleEndedThruStandard_0.S21 = sparameterDataSet.a("S21", true).p();
						fixtureSingleEndedThruStandard_0.S22 = sparameterDataSet.a("S22", true).p();
						fixtureSingleEndedThruStandard_0.DataState = FixtureStandardDataOption.Loaded;
						fixtureSingleEndedThruStandard_0.SetLoadedSystemZ0(sparameterDataSet.w());
						fixtureSingleEndedThruStandard_0.LoadedFilePath = filePath;
						this.Freqs = fixtureSingleEndedThruStandard_0.Freq;
						double num4 = 1E-30;
						num3 = 0;
						num = (short)1805975559;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						return false;
					case 11:
						goto IL_684;
					case 12:
						if (num3 >= fixtureSingleEndedThruStandard_0.S12.Length)
						{
							num = (short)143851549;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1924464648;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_69A;
					case 14:
						goto IL_3C0;
					case 15:
					{
						double num4;
						fixtureSingleEndedThruStandard_0.S11[num3] = Complex.FromPolarCoordinates(num4, fixtureSingleEndedThruStandard_0.S11[num3].Phase);
						num = (short)697095541;
						short num5 = num;
						num = (short)1129764213;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3A9;
						default:
							num = (short)1169031168;
							if (num == 0)
							{
							}
							num = (short)1255014414;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 16:
					{
						double num4;
						fixtureSingleEndedThruStandard_0.S12[num3] = Complex.FromPolarCoordinates(num4, fixtureSingleEndedThruStandard_0.S12[num3].Phase);
						num = (short)442564629;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						goto IL_109;
					case 18:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.IsAborted)
						{
							num = (short)1526136842;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)593690648;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						double num4;
						if (fixtureSingleEndedThruStandard_0.S12[num3].Magnitude < num4)
						{
							num = (short)1353646096;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_23B;
					}
					case 20:
						if (!sparameterDataSet.e("S21"))
						{
							num = (short)523304973;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1007484937;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						goto IL_23B;
					case 22:
						goto IL_6B0;
					case 23:
					{
						RemapPortsArgs remapPortsArgs = new RemapPortsArgs();
						remapPortsArgs.OriginalDataset = sparameterDataSet;
						remapPortsArgs.TargetDataset = fixtureSingleEndedThruStandard_0;
						funcRemapPorts(remapPortsArgs);
						num = (short)1838678034;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						RemapPortsArgs remapPortsArgs;
						if (this.Need_Remap_SE_Dataset(remapPortsArgs))
						{
							num = (short)904134682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					}
					case 25:
					{
						double num4;
						if (fixtureSingleEndedThruStandard_0.S22[num3].Magnitude < num4)
						{
							num = (short)1334902784;
							num = (short)2033188896;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1C9;
					}
					case 26:
					{
						RemapPortsArgs remapPortsArgs;
						SParameterDataSet sparameterDataSet2 = this.Do_Remap_SE_Dataset(remapPortsArgs);
						num = (short)1341194244;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						double num4;
						fixtureSingleEndedThruStandard_0.S21[num3] = Complex.FromPolarCoordinates(num4, fixtureSingleEndedThruStandard_0.S21[num3].Phase);
						num = (short)1979711519;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
					{
						SParameterDataSet sparameterDataSet2;
						sparameterDataSet = sparameterDataSet2;
						num = (short)839188497;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						return true;
					case 30:
						if (funcRemapPorts != null)
						{
							num = (short)1458110487;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 31:
						num = (short)1660747777;
						if (num == 0)
						{
							goto IL_D8;
						}
						goto IL_D8;
					case 32:
					{
						double num4;
						fixtureSingleEndedThruStandard_0.S22[num3] = Complex.FromPolarCoordinates(num4, fixtureSingleEndedThruStandard_0.S22[num3].Phase);
						num = (short)1788739587;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						sparameterDataSet.d();
						num = (short)211222528;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						if (!sparameterDataSet.e())
						{
							num = (short)890437666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					}
					break;
					IL_40:
					num = (short)997654534;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D8:
					num = (short)871235609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_109:
					num = (short)476119075;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C9:
					num3++;
					num = (short)1862795297;
					num2 = (int)((IntPtr)num);
					continue;
					IL_23B:
					num = (short)1619460098;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A9:
					num = (short)1093337108;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3C0:
					num = (short)605683731;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_66C:
			throw new Exception("Can NOT load S12 from file " + filePath + "!");
			IL_684:
			throw new Exception("Can NOT load S22 from file " + filePath + "!");
			IL_69A:
			throw new Exception("Can NOT load S21 from file " + filePath + "!");
			IL_6B0:
			throw new Exception("Can NOT load S11 from file " + filePath + "!");
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0005E4F0 File Offset: 0x0005C6F0
		protected void MeasureThruStandard(PnaSession pnaSession_0, int int_1, int int_2, FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0)
		{
			Tuple<double[], c6[]> tuple;
			for (;;)
			{
				int channelNumber = this.theAFR.ChannelNumber;
				tuple = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, int_1, int_2);
				fixtureSingleEndedThruStandard_0.Freq = tuple.Item1;
				short num = (short)422641667;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)64936433;
						short num3 = num;
						num = (short)1653529073;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3C;
						default:
							num = (short)337051648;
							if (num == 0)
							{
							}
							fixtureSingleEndedThruStandard_0.S12 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_1)).p();
							num = (short)1981284353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						fixtureSingleEndedThruStandard_0.S21 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_2)).p();
						num = (short)990380032;
						num = (short)1714618369;
						if (num == 0)
						{
						}
						num = (short)105644034;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_18D;
					case 3:
						fixtureSingleEndedThruStandard_0.S11 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_0)).p();
						goto IL_3C;
					}
					break;
					IL_3C:
					num = (short)1528758272;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_18D:
			fixtureSingleEndedThruStandard_0.S22 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_3)).p();
			fixtureSingleEndedThruStandard_0.DataState = FixtureStandardDataOption.Measured;
			fixtureSingleEndedThruStandard_0.LoadedFilePath = "Measured";
			this.Freqs = fixtureSingleEndedThruStandard_0.Freq;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0005E6E4 File Offset: 0x0005C8E4
		protected bool LoadThruStandard(string filePath, FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, Action<RemapPortsArgs> funcRemapPorts, bool SE2Diff = false)
		{
			short num = (short)1953824768;
			switch (num)
			{
			}
			for (;;)
			{
				SParameterDataSet sparameterDataSet = SParameterDataSet.a(filePath, false, false, false);
				num = (short)52494439;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					double num4;
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_1AE0;
					case 1:
						goto IL_2F5;
					case 2:
						if (fixtureDifferentialThruStandard_0.Scc21[num3].Magnitude < num4)
						{
							num = (short)1094058009;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1AE0;
					case 3:
						goto IL_EA3;
					case 4:
						if (sparameterDataSet.e("Scd11"))
						{
							num = (short)587923523;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 5:
					case 101:
						goto IL_19E;
					case 6:
						fixtureDifferentialThruStandard_0.S24[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S24[num3].Phase);
						num = (short)482607193;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						fixtureDifferentialThruStandard_0.Sdd11[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Sdd11[num3].Phase);
						num = (short)302579834;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_B88;
					case 9:
						fixtureDifferentialThruStandard_0.S12[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S12[num3].Phase);
						num = (short)397213741;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (!sparameterDataSet.e("Sdd21"))
						{
							num = (short)1613824119;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1432485973;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						return false;
					case 12:
						goto IL_BD1;
					case 13:
						if (funcRemapPorts != null)
						{
							num = (short)775225442;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_164;
					case 14:
					{
						SParameterDataSet sparameterDataSet2;
						sparameterDataSet = sparameterDataSet2;
						num = (short)518717580;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						if (fixtureDifferentialThruStandard_0.S44[num3].Magnitude < num4)
						{
							num = (short)1528627327;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B88;
					case 16:
						if (!sparameterDataSet.e("Sdd11"))
						{
							num = (short)156237873;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)546570386;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						num = (short)1056833609;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					case 136:
						goto IL_22D;
					case 19:
						if (fixtureDifferentialThruStandard_0.S22[num3].Magnitude < num4)
						{
							num = (short)1273364549;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_277;
					case 20:
						fixtureDifferentialThruStandard_0.S32[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S32[num3].Phase);
						num = (short)1994457119;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (!sparameterDataSet.e("Scc21"))
						{
							num = (short)411828283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)526450744;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_1D68;
					case 23:
						if (fixtureDifferentialThruStandard_0.Sdd11[num3].Magnitude < num4)
						{
							num = (short)660930567;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4CD;
					case 24:
						num = (short)48627713;
						if (num != 0)
						{
							goto IL_1705;
						}
						goto IL_1705;
					case 25:
						fixtureDifferentialThruStandard_0.Scc21[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Scc21[num3].Phase);
						num = (short)1290076160;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (sparameterDataSet.e("Sdc12"))
						{
							num = (short)578879538;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 27:
						if (fixtureDifferentialThruStandard_0.S41[num3].Magnitude < num4)
						{
							num = (short)753008719;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5C;
					case 28:
						goto IL_92;
					case 29:
						goto IL_1D7E;
					case 30:
						num = (short)994705412;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						goto IL_15E4;
					case 32:
						fixtureDifferentialThruStandard_0.S14[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S14[num3].Phase);
						num = (short)1728053288;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						if (fixtureDifferentialThruStandard_0.Scc11[num3].Magnitude < num4)
						{
							num = (short)792985655;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1705;
					case 34:
						fixtureDifferentialThruStandard_0.Scc12[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Scc12[num3].Phase);
						num = (short)741539878;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
					{
						int num5;
						double[] array;
						if (num5 >= array.Length)
						{
							num = (short)1442971708;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array2;
						array2[num5] = Complex.Zero;
						num5++;
						num = (short)1090125944;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
						if (fixtureDifferentialThruStandard_0.S12[num3].Magnitude < num4)
						{
							num = (short)1990393865;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_152E;
					case 37:
						fixtureDifferentialThruStandard_0.S23[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S23[num3].Phase);
						goto IL_1450;
					case 38:
						goto IL_1517;
					case 39:
						goto IL_A23;
					case 40:
						goto IL_111;
					case 41:
						if (fixtureDifferentialThruStandard_0.S32[num3].Magnitude < num4)
						{
							num = (short)2085355540;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_15E4;
					case 42:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.MapSingleEndedData)
						{
							num = (short)2049572990;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1415643193;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
						goto IL_1D94;
					case 44:
						fixtureDifferentialThruStandard_0.S34[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S34[num3].Phase);
						num = (short)1082064959;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						goto IL_152E;
					case 46:
						goto IL_5F3;
					case 47:
						if (fixtureDifferentialThruStandard_0.Scc12[num3].Magnitude < num4)
						{
							num = (short)729153570;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1517;
					case 48:
						fixtureDifferentialThruStandard_0.S31[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S31[num3].Phase);
						num = (short)1289945204;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						goto IL_1DAA;
					case 50:
						num = (short)639107158;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
						if (flag)
						{
							num = (short)1136263244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)452198504;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
					{
						num = (short)1158299771;
						short num6 = num;
						num = (short)1450197115;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1450;
						default:
							num = (short)485687296;
							if (num == 0)
							{
							}
							num = (short)1557397530;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 53:
						sparameterDataSet.a();
						num = (short)1766850588;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
					{
						double[] array = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
						c6 c = sparameterDataSet.a("S11", true);
						c6 c2 = sparameterDataSet.a("S12", true);
						c6 c3 = sparameterDataSet.a("S21", true);
						c6 c4 = sparameterDataSet.a("S22", true);
						Complex[] array2 = new Complex[array.Length];
						int num5 = 0;
						num = (short)63111282;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 55:
						fixtureDifferentialThruStandard_0.Scc11[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Scc11[num3].Phase);
						num = (short)1098055704;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						if (!sparameterDataSet.e("Scc22"))
						{
							num = (short)344916011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureDifferentialThruStandard_0.Freq = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
						fixtureDifferentialThruStandard_0.Sdd11 = sparameterDataSet.a("Sdd11", true).p();
						fixtureDifferentialThruStandard_0.Sdd12 = sparameterDataSet.a("Sdd12", true).p();
						fixtureDifferentialThruStandard_0.Sdd21 = sparameterDataSet.a("Sdd21", true).p();
						fixtureDifferentialThruStandard_0.Sdd22 = sparameterDataSet.a("Sdd22", true).p();
						fixtureDifferentialThruStandard_0.Scc11 = sparameterDataSet.a("Scc11", true).p();
						fixtureDifferentialThruStandard_0.Scc12 = sparameterDataSet.a("Scc12", true).p();
						fixtureDifferentialThruStandard_0.Scc21 = sparameterDataSet.a("Scc21", true).p();
						fixtureDifferentialThruStandard_0.Scc22 = sparameterDataSet.a("Scc22", true).p();
						num = (short)612237363;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.MapMixedModeData)
						{
							num = (short)1347944553;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19E;
					}
					case 58:
						goto IL_1DC0;
					case 59:
						goto IL_1DD6;
					case 60:
					{
						SParameterDataSet sparameterDataSet3 = new SParameterDataSet();
						sparameterDataSet3.c(new DutPortsMapping(4));
						double[] array;
						sparameterDataSet3.a(array, "MHz");
						sparameterDataSet3.a(sparameterDataSet.w());
						c6 c;
						sparameterDataSet3.a(new c6("S11", c.p()), false);
						c6 c2;
						sparameterDataSet3.a(new c6("S12", c2.p()), false);
						c6 c3;
						sparameterDataSet3.a(new c6("S21", c3.p()), false);
						c6 c4;
						sparameterDataSet3.a(new c6("S22", c4.p()), false);
						sparameterDataSet3.a(new c6("S33", c.p()), false);
						sparameterDataSet3.a(new c6("S34", c2.p()), false);
						sparameterDataSet3.a(new c6("S43", c3.p()), false);
						sparameterDataSet3.a(new c6("S44", c4.p()), false);
						Complex[] array2;
						sparameterDataSet3.a(new c6("S13", array2), false);
						sparameterDataSet3.a(new c6("S14", array2), false);
						sparameterDataSet3.a(new c6("S23", array2), false);
						sparameterDataSet3.a(new c6("S24", array2), false);
						sparameterDataSet3.a(new c6("S31", array2), false);
						sparameterDataSet3.a(new c6("S32", array2), false);
						sparameterDataSet3.a(new c6("S41", array2), false);
						sparameterDataSet3.a(new c6("S42", array2), false);
						sparameterDataSet = sparameterDataSet3;
						num = (short)1137049718;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 61:
						fixtureDifferentialThruStandard_0.S11[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S11[num3].Phase);
						num = (short)769327211;
						num2 = (int)((IntPtr)num);
						continue;
					case 62:
						if (sparameterDataSet.e("Scd21"))
						{
							num = (short)292159505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 63:
						goto IL_A94;
					case 64:
						goto IL_C14;
					case 65:
						flag2 = this.theAFR.GatingOnDutMeasurement;
						goto IL_646;
					case 66:
						fixtureDifferentialThruStandard_0.Sdd21[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Sdd21[num3].Phase);
						num = (short)1924268127;
						num2 = (int)((IntPtr)num);
						continue;
					case 67:
						num = (short)131006594;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
						flag = false;
						num = (short)1917714478;
						num2 = (int)((IntPtr)num);
						continue;
					case 69:
						fixtureDifferentialThruStandard_0.S22[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S22[num3].Phase);
						num = (short)238944391;
						num2 = (int)((IntPtr)num);
						continue;
					case 70:
						if (sparameterDataSet.e("Sdc22"))
						{
							num = (short)1697251358;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 71:
					case 93:
						num = (short)690749518;
						num2 = (int)((IntPtr)num);
						continue;
					case 72:
					{
						RemapPortsArgs remapPortsArgs;
						SParameterDataSet sparameterDataSet2 = this.Do_Remap_BAL_Dataset(remapPortsArgs);
						num = (short)1519911013;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 73:
						if (sparameterDataSet.e("Scd22"))
						{
							num = (short)837877856;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 74:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.IsAborted)
						{
							num = (short)1452670987;
							num2 = (int)((IntPtr)num);
							continue;
						}
						SParameterDataSet sparameterDataSet2 = null;
						num = (short)289472554;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 75:
						if (fixtureDifferentialThruStandard_0.Sdd22[num3].Magnitude < num4)
						{
							num = (short)771555471;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EA3;
					case 76:
						fixtureDifferentialThruStandard_0.S11 = sparameterDataSet.a("S11", true).p();
						fixtureDifferentialThruStandard_0.S12 = sparameterDataSet.a("S12", true).p();
						fixtureDifferentialThruStandard_0.S13 = sparameterDataSet.a("S13", true).p();
						fixtureDifferentialThruStandard_0.S14 = sparameterDataSet.a("S14", true).p();
						fixtureDifferentialThruStandard_0.S21 = sparameterDataSet.a("S21", true).p();
						fixtureDifferentialThruStandard_0.S22 = sparameterDataSet.a("S22", true).p();
						fixtureDifferentialThruStandard_0.S23 = sparameterDataSet.a("S23", true).p();
						fixtureDifferentialThruStandard_0.S24 = sparameterDataSet.a("S24", true).p();
						fixtureDifferentialThruStandard_0.S31 = sparameterDataSet.a("S31", true).p();
						fixtureDifferentialThruStandard_0.S32 = sparameterDataSet.a("S32", true).p();
						fixtureDifferentialThruStandard_0.S33 = sparameterDataSet.a("S33", true).p();
						fixtureDifferentialThruStandard_0.S34 = sparameterDataSet.a("S34", true).p();
						fixtureDifferentialThruStandard_0.S41 = sparameterDataSet.a("S41", true).p();
						fixtureDifferentialThruStandard_0.S42 = sparameterDataSet.a("S42", true).p();
						fixtureDifferentialThruStandard_0.S43 = sparameterDataSet.a("S43", true).p();
						fixtureDifferentialThruStandard_0.S44 = sparameterDataSet.a("S44", true).p();
						num = (short)1804664850;
						num2 = (int)((IntPtr)num);
						continue;
					case 77:
					{
						RemapPortsArgs remapPortsArgs;
						SParameterDataSet sparameterDataSet2 = this.Do_Remap_SE_Dataset(remapPortsArgs);
						num = (short)1399652357;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 78:
						if (num3 >= fixtureDifferentialThruStandard_0.Sdd11.Length)
						{
							num = (short)573636731;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)108789783;
						num2 = (int)((IntPtr)num);
						continue;
					case 79:
						fixtureDifferentialThruStandard_0.S41[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S41[num3].Phase);
						num = (short)1462567057;
						num2 = (int)((IntPtr)num);
						continue;
					case 80:
						num = (short)1080950913;
						num2 = (int)((IntPtr)num);
						continue;
					case 81:
						num = (short)821887038;
						num2 = (int)((IntPtr)num);
						continue;
					case 82:
						if (fixtureDifferentialThruStandard_0.S42[num3].Magnitude < num4)
						{
							num = (short)37355607;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C14;
					case 83:
						if (fixtureDifferentialThruStandard_0.S43[num3].Magnitude < num4)
						{
							num = (short)1418395789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BD1;
					case 84:
						num = (short)2098266112;
						if (fixtureDifferentialThruStandard_0.S11 != null)
						{
							num = (short)225378384;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B88;
					case 85:
						if (!sparameterDataSet.e("Sdd22"))
						{
							num = (short)2034958365;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1533804678;
						num2 = (int)((IntPtr)num);
						continue;
					case 86:
						if (sparameterDataSet.e("Sdc21"))
						{
							num = (short)1268908124;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 87:
						fixtureDifferentialThruStandard_0.S42[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S42[num3].Phase);
						num = (short)765853760;
						num2 = (int)((IntPtr)num);
						continue;
					case 88:
						goto IL_374;
					case 89:
						goto IL_7DA;
					case 90:
						num = (short)1744175169;
						num2 = (int)((IntPtr)num);
						continue;
					case 91:
						if (fixtureDifferentialThruStandard_0.S34[num3].Magnitude < num4)
						{
							num = (short)593166380;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A94;
					case 92:
						num = (short)716046406;
						num2 = (int)((IntPtr)num);
						continue;
					case 94:
						if (fixtureDifferentialThruStandard_0.S23[num3].Magnitude < num4)
						{
							num = (short)903413797;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A23;
					case 95:
						goto IL_853;
					case 96:
						sparameterDataSet.d();
						fixtureDifferentialThruStandard_0.S11 = sparameterDataSet.a("S11", true).p();
						fixtureDifferentialThruStandard_0.S12 = sparameterDataSet.a("S12", true).p();
						fixtureDifferentialThruStandard_0.S13 = sparameterDataSet.a("S13", true).p();
						fixtureDifferentialThruStandard_0.S14 = sparameterDataSet.a("S14", true).p();
						fixtureDifferentialThruStandard_0.S21 = sparameterDataSet.a("S21", true).p();
						fixtureDifferentialThruStandard_0.S22 = sparameterDataSet.a("S22", true).p();
						fixtureDifferentialThruStandard_0.S23 = sparameterDataSet.a("S23", true).p();
						fixtureDifferentialThruStandard_0.S24 = sparameterDataSet.a("S24", true).p();
						fixtureDifferentialThruStandard_0.S31 = sparameterDataSet.a("S31", true).p();
						fixtureDifferentialThruStandard_0.S32 = sparameterDataSet.a("S32", true).p();
						fixtureDifferentialThruStandard_0.S33 = sparameterDataSet.a("S33", true).p();
						fixtureDifferentialThruStandard_0.S34 = sparameterDataSet.a("S34", true).p();
						fixtureDifferentialThruStandard_0.S41 = sparameterDataSet.a("S41", true).p();
						fixtureDifferentialThruStandard_0.S42 = sparameterDataSet.a("S42", true).p();
						fixtureDifferentialThruStandard_0.S43 = sparameterDataSet.a("S43", true).p();
						fixtureDifferentialThruStandard_0.S44 = sparameterDataSet.a("S44", true).p();
						num = (short)972488840;
						num2 = (int)((IntPtr)num);
						continue;
					case 97:
						if (fixtureDifferentialThruStandard_0.Sdd21[num3].Magnitude < num4)
						{
							num = (short)232783938;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_853;
					case 98:
					{
						RemapPortsArgs remapPortsArgs = new RemapPortsArgs();
						remapPortsArgs.OriginalDataset = sparameterDataSet;
						remapPortsArgs.TargetDataset = fixtureDifferentialThruStandard_0;
						funcRemapPorts(remapPortsArgs);
						num = (short)318636106;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 99:
						if (fixtureDifferentialThruStandard_0.S24[num3].Magnitude < num4)
						{
							num = (short)938278918;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7DA;
					case 100:
						fixtureDifferentialThruStandard_0.S21[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S21[num3].Phase);
						num = (short)559546480;
						num2 = (int)((IntPtr)num);
						continue;
					case 102:
						goto IL_563;
					case 103:
						if (sparameterDataSet.y().a(false).Select(new Func<ct, int>(AFRWorker.<>c.<>9.method_4)).OrderBy(new Func<int, int>(AFRWorker.<>c.<>9.method_5)).ToArray<int>().Length == 2)
						{
							num = (short)1185284186;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1330643052;
						num2 = (int)((IntPtr)num);
						continue;
					case 104:
						if (sparameterDataSet.e("Sdc11"))
						{
							num = (short)1348337716;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 105:
						num = (short)1606680704;
						num2 = (int)((IntPtr)num);
						continue;
					case 106:
						if (fixtureDifferentialThruStandard_0.S21[num3].Magnitude < num4)
						{
							num = (short)1425932388;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5BD;
					case 107:
						goto IL_3DE;
					case 108:
						flag2 = false;
						goto IL_646;
					case 109:
						if (!sparameterDataSet.e("Scc12"))
						{
							num = (short)363987055;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2129657877;
						num2 = (int)((IntPtr)num);
						continue;
					case 110:
						if (!sparameterDataSet.e())
						{
							num = (short)555614276;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5F3;
					case 111:
						goto IL_1DEC;
					case 112:
						goto IL_5BD;
					case 113:
						goto IL_4B6;
					case 114:
					case 120:
						num = (short)1341390883;
						num2 = (int)((IntPtr)num);
						continue;
					case 115:
						if (fixtureDifferentialThruStandard_0.S31[num3].Magnitude < num4)
						{
							num = (short)1471021104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_57A;
					case 116:
						goto IL_57A;
					case 117:
						if (fixtureDifferentialThruStandard_0.S33[num3].Magnitude < num4)
						{
							num = (short)1621819530;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_563;
					case 118:
					case 140:
						goto IL_164;
					case 119:
						goto IL_1E02;
					case 121:
						fixtureDifferentialThruStandard_0.S13[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S13[num3].Phase);
						num = (short)1027276801;
						num2 = (int)((IntPtr)num);
						continue;
					case 122:
						goto IL_4CD;
					case 123:
						return true;
					case 124:
						if (fixtureDifferentialThruStandard_0.Sdd12[num3].Magnitude < num4)
						{
							num = (short)939786377;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4B6;
					case 125:
					{
						SParameterDataSet sparameterDataSet2;
						if (sparameterDataSet2 != null)
						{
							num = (short)1713569806;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_164;
					}
					case 126:
						num = (short)2028798091;
						num2 = (int)((IntPtr)num);
						continue;
					case 127:
						fixtureDifferentialThruStandard_0.S44[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S44[num3].Phase);
						num = (short)145686536;
						num2 = (int)((IntPtr)num);
						continue;
					case 128:
					{
						RemapPortsArgs remapPortsArgs;
						if (this.Need_Remap_BAL_Dataset(remapPortsArgs))
						{
							num = (short)1127481416;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19E;
					}
					case 129:
						if (fixtureDifferentialThruStandard_0.S11[num3].Magnitude < num4)
						{
							num = (short)109969469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3DE;
					case 130:
						if (sparameterDataSet.e("Scd12"))
						{
							num = (short)1355087953;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 131:
						if (fixtureDifferentialThruStandard_0.Scc22[num3].Magnitude < num4)
						{
							num = (short)1461190788;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_374;
					case 132:
						fixtureDifferentialThruStandard_0.Scc22[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Scc22[num3].Phase);
						num = (short)1314193496;
						num2 = (int)((IntPtr)num);
						continue;
					case 133:
						if (fixtureDifferentialThruStandard_0.S13[num3].Magnitude < num4)
						{
							num = (short)1108017273;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F5;
					case 134:
						if (!sparameterDataSet.e("Scc11"))
						{
							num = (short)1956970554;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)37421165;
						num2 = (int)((IntPtr)num);
						continue;
					case 135:
						goto IL_277;
					case 137:
						fixtureDifferentialThruStandard_0.Sdd12[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Sdd12[num3].Phase);
						num = (short)1678180465;
						num2 = (int)((IntPtr)num);
						continue;
					case 138:
						fixtureDifferentialThruStandard_0.S33[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S33[num3].Phase);
						num = (short)1864171622;
						num2 = (int)((IntPtr)num);
						continue;
					case 139:
					{
						RemapPortsArgs remapPortsArgs;
						if (this.Need_Remap_SE_Dataset(remapPortsArgs))
						{
							num = (short)1658781773;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19E;
					}
					case 141:
						fixtureDifferentialThruStandard_0.S43[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.S43[num3].Phase);
						num = (short)349437964;
						num2 = (int)((IntPtr)num);
						continue;
					case 142:
						if (fixtureDifferentialThruStandard_0.S14[num3].Magnitude < num4)
						{
							num = (short)137363488;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_111;
					case 143:
						fixtureDifferentialThruStandard_0.Sdd22[num3] = Complex.FromPolarCoordinates(num4, fixtureDifferentialThruStandard_0.Sdd22[num3].Phase);
						num = (short)1725431811;
						num2 = (int)((IntPtr)num);
						continue;
					case 144:
						if (!sparameterDataSet.c())
						{
							num = (short)350355509;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_92;
					case 145:
						goto IL_5C;
					case 146:
						if (!sparameterDataSet.e("Sdd12"))
						{
							num = (short)532873238;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)670433290;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_5C:
					num = (short)1180172370;
					num2 = (int)((IntPtr)num);
					continue;
					IL_92:
					num = (short)500957200;
					num2 = (int)((IntPtr)num);
					continue;
					IL_111:
					num = (short)1559298154;
					num2 = (int)((IntPtr)num);
					continue;
					IL_164:
					flag = true;
					num = (short)703201390;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19E:
					num = (short)521011325;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22D:
					fixtureDifferentialThruStandard_0.DataState = FixtureStandardDataOption.Loaded;
					fixtureDifferentialThruStandard_0.SetLoadedSystemZ0(sparameterDataSet.w());
					fixtureDifferentialThruStandard_0.LoadedFilePath = filePath;
					this.Freqs = fixtureDifferentialThruStandard_0.Freq;
					num4 = 1E-30;
					num3 = 0;
					num = (short)1375797341;
					num2 = (int)((IntPtr)num);
					continue;
					IL_277:
					num = (short)63176798;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F5:
					num = (short)920912014;
					num2 = (int)((IntPtr)num);
					continue;
					IL_374:
					num = (short)1187446868;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3DE:
					num = (short)1974140964;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4B6:
					num = (short)1585709153;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4CD:
					num = (short)1420230780;
					num2 = (int)((IntPtr)num);
					continue;
					IL_563:
					num = (short)55312475;
					num2 = (int)((IntPtr)num);
					continue;
					IL_57A:
					num = (short)1794834473;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5BD:
					num = (short)1110573075;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5F3:
					num = (short)1109196944;
					num2 = (int)((IntPtr)num);
					continue;
					IL_646:
					if (flag2 && SE2Diff)
					{
						num = (short)575471670;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)472645645;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7DA:
					num = (short)405274739;
					num2 = (int)((IntPtr)num);
					continue;
					IL_853:
					num = (short)50462795;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A23:
					num = (short)576258147;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A94:
					num = (short)232587291;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B88:
					num3++;
					num = (short)2122055751;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD1:
					num = (short)1939079183;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C14:
					num = (short)1704919123;
					num2 = (int)((IntPtr)num);
					continue;
					IL_EA3:
					num = (short)1421738017;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1450:
					num = (short)944111655;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1517:
					num = (short)1314914306;
					num2 = (int)((IntPtr)num);
					continue;
					IL_152E:
					num = (short)1742405765;
					num2 = (int)((IntPtr)num);
					continue;
					IL_15E4:
					num = (short)1620639861;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1705:
					num = (short)1540816943;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1AE0:
					num = (short)251920515;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
			IL_1D68:
			throw new Exception("Can NOT load Sdd12 from file " + filePath + "!");
			IL_1D7E:
			throw new Exception("Can NOT load S22 from file " + filePath + "!");
			IL_1D94:
			throw new Exception("Can NOT load Scc22 from file " + filePath + "!");
			IL_1DAA:
			throw new Exception("Can NOT load Sdd11 from file " + filePath + "!");
			IL_1DC0:
			throw new Exception("Can NOT load Scc11 from file " + filePath + "!");
			IL_1DD6:
			throw new Exception("Can NOT load Scc21 from file " + filePath + "!");
			IL_1DEC:
			throw new Exception("Can NOT load Scc12 from file " + filePath + "!");
			IL_1E02:
			throw new Exception("Can NOT load Sdd21 from file " + filePath + "!");
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0006050C File Offset: 0x0005E70C
		protected void MeasureThruStandard(PnaSession pnaSession_0, int p1positive, int p2positive, int p1negative, int p2negative, FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0)
		{
			for (;;)
			{
				int channelNumber = this.theAFR.ChannelNumber;
				Tuple<double[], c6[]> tuple = pnaSession_0.MeasureBalancedSParameter(channelNumber, p1positive, p2positive, p1negative, p2negative);
				fixtureDifferentialThruStandard_0.Freq = tuple.Item1;
				short num = (short)952303621;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S23 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_26)).p();
						num = (short)663617559;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						fixtureDifferentialThruStandard_0.Scc11 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_10)).p();
						num = (short)1456930840;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S13 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_22)).p();
						num = (short)1156448273;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						Tuple<double[], c6[]> tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1positive, p2positive);
						num = (short)1804009485;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S22 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_17)).p();
						tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1negative, p2negative);
						num = (short)1291517971;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						fixtureDifferentialThruStandard_0.Sdd11 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_6)).p();
						num = (short)2041577486;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S44 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_21)).p();
						num = (short)1288110091;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						num = (short)1132199937;
						if (num == 0)
						{
						}
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S34 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_19)).p();
						num = (short)1407189012;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						fixtureDifferentialThruStandard_0.Sdd22 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_9)).p();
						num = (short)539361281;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S41 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_25)).p();
						tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p2positive, p1negative);
						num = (short)983433216;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S14 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_24)).p();
						num = (short)2057437193;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)1680801804;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8EF;
					case 12:
					{
						Tuple<double[], c6[]> tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1positive, p1negative);
						num = (short)1904214018;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						num = (short)878701869;
						short num3 = num;
						num = (short)760343853;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							num = (short)1528496128;
							if (num == 0)
							{
							}
							Tuple<double[], c6[]> tuple2;
							fixtureDifferentialThruStandard_0.S11 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_14)).p();
							num = (short)1953300502;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 14:
						fixtureDifferentialThruStandard_0.Sdd12 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_7)).p();
						num = (short)1401225241;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S21 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_16)).p();
						num = (short)2120417284;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S42 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_29)).p();
						num = (short)1079836693;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S31 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_23)).p();
						tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1positive, p2negative);
						num = (short)245235722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						fixtureDifferentialThruStandard_0.Scc22 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_13)).p();
						num = (short)1516044316;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S33 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_18)).p();
						num = (short)1002176519;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S43 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_20)).p();
						num = (short)47775750;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						goto IL_8EF;
					case 22:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S12 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_15)).p();
						num = (short)1424097295;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S32 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_27)).p();
						tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p2positive, p2negative);
						num = (short)767098906;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						fixtureDifferentialThruStandard_0.Scc12 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_11)).p();
						num = (short)1649147904;
						num = (short)1563426843;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						fixtureDifferentialThruStandard_0.Sdd21 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_8)).p();
						num = (short)160497672;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						Tuple<double[], c6[]> tuple2;
						fixtureDifferentialThruStandard_0.S24 = tuple2.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_28)).p();
						num = (short)891355152;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						fixtureDifferentialThruStandard_0.Scc21 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_12)).p();
						num = (short)1185939474;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)40828931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8EF;
					}
					break;
				}
			}
			IL_8EF:
			fixtureDifferentialThruStandard_0.DataState = FixtureStandardDataOption.Measured;
			fixtureDifferentialThruStandard_0.LoadedFilePath = "Measured";
			this.Freqs = fixtureDifferentialThruStandard_0.Freq;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00060E2C File Offset: 0x0005F02C
		protected bool LoadReflectStandard(string filePath, FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_0, Action<RemapPortsArgs> funcRemapPorts)
		{
			SParameterDataSet sparameterDataSet;
			Complex[] s;
			for (;;)
			{
				IL_00:
				short num = (short)1646067712;
				num = (short)1928986624;
				switch (num)
				{
				}
				for (;;)
				{
					sparameterDataSet = SParameterDataSet.a(filePath, false, false, false);
					num = (short)1656225795;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (sparameterDataSet.i() == 1)
							{
								num = (short)1745158149;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2F2;
						case 1:
						{
							num = (short)1824001453;
							short num3 = num;
							num = (short)1307970989;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1833107457;
								if (num == 0)
								{
								}
								num = (short)2107441152;
								if (num == 0)
								{
								}
								s = sparameterDataSet.a("S11", true).p();
								num = (short)941293581;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 2:
							return false;
						case 3:
							if (funcRemapPorts != null)
							{
								num = (short)928055310;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_69;
						case 4:
						{
							RemapPortsArgs remapPortsArgs;
							if (remapPortsArgs.IsAborted)
							{
								num = (short)121634818;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1393229840;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							s = sparameterDataSet.b(true)[0].p();
							num = (short)224133128;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_69;
						case 7:
							goto IL_EE;
						case 8:
						case 13:
							goto IL_30A;
						case 9:
							if (sparameterDataSet.e("S11"))
							{
								num = (short)4063233;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)2003369984;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							SParameterDataSet sparameterDataSet2;
							if (sparameterDataSet2 != null)
							{
								num = (short)212795403;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_69;
						}
						case 11:
						{
							SParameterDataSet sparameterDataSet2;
							sparameterDataSet = sparameterDataSet2;
							num = (short)1033764870;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
							if (!sparameterDataSet.e())
							{
								num = (short)764346383;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_EE;
						case 14:
						{
							RemapPortsArgs remapPortsArgs = new RemapPortsArgs();
							remapPortsArgs.OriginalDataset = sparameterDataSet;
							remapPortsArgs.TargetDataset = fixtureSingleEndedReflectStandard_0;
							funcRemapPorts(remapPortsArgs);
							num = (short)1188757508;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 15:
							sparameterDataSet.d();
							num = (short)1928462343;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
						{
							RemapPortsArgs remapPortsArgs;
							if (this.Need_Remap_SE_Dataset(remapPortsArgs))
							{
								num = (short)131661841;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_69;
						}
						case 17:
						{
							RemapPortsArgs remapPortsArgs;
							SParameterDataSet sparameterDataSet2 = this.Do_Remap_SE_Dataset(remapPortsArgs);
							num = (short)759496714;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_69:
						num = (short)640417804;
						num2 = (int)((IntPtr)num);
						continue;
						IL_EE:
						s = null;
						num = (short)117506057;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			IL_2F2:
			throw new Exception("Can NOT load S11 from file " + filePath + "!");
			IL_30A:
			fixtureSingleEndedReflectStandard_0.Freq = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
			fixtureSingleEndedReflectStandard_0.S11 = s;
			fixtureSingleEndedReflectStandard_0.DataState = FixtureStandardDataOption.Loaded;
			fixtureSingleEndedReflectStandard_0.SetLoadedSystemZ0(sparameterDataSet.w());
			fixtureSingleEndedReflectStandard_0.LoadedFilePath = filePath;
			this.Freqs = fixtureSingleEndedReflectStandard_0.Freq;
			return true;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00061180 File Offset: 0x0005F380
		protected void MeasureReflectStandard(PnaSession pnaSession_0, int portNum, FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_0)
		{
			short num = (short)2098835384;
			short num2 = num;
			num = (short)901885880;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1605828609;
				if (num == 0)
				{
				}
				num = (short)872939520;
				if (num == 0)
				{
				}
				num = (short)719323136;
				int channelNumber = this.theAFR.ChannelNumber;
				Tuple<double[], c6> tuple = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, portNum);
				fixtureSingleEndedReflectStandard_0.Freq = tuple.Item1;
				fixtureSingleEndedReflectStandard_0.S11 = tuple.Item2.p();
				fixtureSingleEndedReflectStandard_0.DataState = FixtureStandardDataOption.Measured;
				fixtureSingleEndedReflectStandard_0.LoadedFilePath = "Measured";
				this.Freqs = fixtureSingleEndedReflectStandard_0.Freq;
				return;
			}
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0006123C File Offset: 0x0005F43C
		protected bool LoadReflectStandard(string filePath, FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1851195392;
			switch (num)
			{
			}
			SParameterDataSet sparameterDataSet;
			for (;;)
			{
				sparameterDataSet = SParameterDataSet.a(filePath, false, false, false);
				num = (short)880476174;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					DutPortsMapping dutPortsMapping;
					switch (num2)
					{
					case 0:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.IsAborted)
						{
							num = (short)1105985548;
							num2 = (int)((IntPtr)num);
							continue;
						}
						SParameterDataSet sparameterDataSet2 = null;
						num = (short)647767558;
						short num3 = num;
						num = (short)1741760006;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2B0;
						default:
							num = (short)2005794816;
							if (num == 0)
							{
							}
							num = (short)973275161;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (!dutPortsMapping.b())
						{
							num = (short)1688469517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E8;
					case 2:
					{
						num = (short)1195900928;
						RemapPortsArgs remapPortsArgs;
						SParameterDataSet sparameterDataSet2 = this.Do_Remap_BAL_Dataset(remapPortsArgs);
						num = (short)2032402433;
						if (num == 0)
						{
						}
						num = (short)706871316;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						fixtureDifferentialReflectStandard_0.S11 = sparameterDataSet.a("S11", true).p();
						fixtureDifferentialReflectStandard_0.S12 = sparameterDataSet.a("S12", true).p();
						fixtureDifferentialReflectStandard_0.S21 = sparameterDataSet.a("S21", true).p();
						fixtureDifferentialReflectStandard_0.S22 = sparameterDataSet.a("S22", true).p();
						num = (short)1610612764;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (!sparameterDataSet.e("Scc11"))
						{
							num = (short)485490722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureDifferentialReflectStandard_0.Freq = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
						fixtureDifferentialReflectStandard_0.Sdd11 = sparameterDataSet.a("Sdd11", true).p();
						fixtureDifferentialReflectStandard_0.Scc11 = sparameterDataSet.a("Scc11", true).p();
						num = (short)2022375434;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (sparameterDataSet.e("S21"))
						{
							num = (short)266928152;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_65B;
					case 6:
					{
						SParameterDataSet sparameterDataSet2;
						if (sparameterDataSet2 != null)
						{
							num = (short)776536093;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B1;
					}
					case 7:
					{
						RemapPortsArgs remapPortsArgs;
						SParameterDataSet sparameterDataSet2 = this.Do_Remap_SE_Dataset(remapPortsArgs);
						num = (short)1725366305;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.MapMixedModeData)
						{
							num = (short)142802960;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					}
					case 9:
						goto IL_83;
					case 10:
						if (sparameterDataSet.e("S11"))
						{
							num = (short)2124677141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_65B;
					case 11:
						goto IL_E8;
					case 12:
						return false;
					case 13:
					{
						ct[] array = dutPortsMapping.a(false);
						dutPortsMapping.a(array[0].i(), array[1].i(), 1);
						num = (short)1571618827;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (funcRemapPorts != null)
						{
							num = (short)1359609879;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B1;
					case 15:
						goto IL_2B0;
					case 16:
						num = (short)455737362;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (sparameterDataSet.e("S12"))
						{
							num = (short)1987641380;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_65B;
					case 18:
					{
						RemapPortsArgs remapPortsArgs;
						if (this.Need_Remap_BAL_Dataset(remapPortsArgs))
						{
							num = (short)1492123650;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					}
					case 19:
					{
						RemapPortsArgs remapPortsArgs;
						if (this.Need_Remap_SE_Dataset(remapPortsArgs))
						{
							num = (short)886308871;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					}
					case 20:
					case 33:
						goto IL_9A;
					case 21:
						num = (short)763756561;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						num = (short)328269825;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						RemapPortsArgs remapPortsArgs = new RemapPortsArgs();
						remapPortsArgs.OriginalDataset = sparameterDataSet;
						remapPortsArgs.TargetDataset = fixtureDifferentialReflectStandard_0;
						funcRemapPorts(remapPortsArgs);
						num = (short)11534336;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)227541018;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						RemapPortsArgs remapPortsArgs;
						if (remapPortsArgs.MapSingleEndedData)
						{
							num = (short)1768816667;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)532611080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						if (sparameterDataSet.e("S22"))
						{
							num = (short)1684930563;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_65B;
					case 27:
						num = (short)1215234067;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_65B;
					case 29:
					{
						SParameterDataSet sparameterDataSet2;
						sparameterDataSet2.a(sparameterDataSet.w());
						sparameterDataSet = sparameterDataSet2;
						num = (short)979828768;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						num = (short)1076101124;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						if (dutPortsMapping.r() == 2)
						{
							num = (short)941031446;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E8;
					case 32:
						goto IL_B1;
					case 34:
						goto IL_645;
					case 35:
						if (!sparameterDataSet.e("Sdd11"))
						{
							num = (short)1436549135;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83;
					case 36:
						num = (short)364314629;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						if (sparameterDataSet.e("Sdd11"))
						{
							num = (short)831520798;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_645;
					}
					break;
					IL_83:
					num = (short)350421029;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9A:
					num = (short)2045116422;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B1:
					num = (short)949878819;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E8:
					sparameterDataSet.a();
					num = (short)520749065;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B0:
					dutPortsMapping = sparameterDataSet.y();
					num = (short)1509818399;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
			IL_645:
			throw new Exception("Can NOT load Sdd11 from file " + filePath + "!");
			IL_65B:
			fixtureDifferentialReflectStandard_0.DataState = FixtureStandardDataOption.Loaded;
			fixtureDifferentialReflectStandard_0.SetLoadedSystemZ0(sparameterDataSet.w());
			fixtureDifferentialReflectStandard_0.LoadedFilePath = filePath;
			this.Freqs = fixtureDifferentialReflectStandard_0.Freq;
			return true;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000618CC File Offset: 0x0005FACC
		protected void MeasureReflectStandard(PnaSession pnaSession_0, int p1positive, int p1negative, FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0)
		{
			short num = (short)1386348544;
			switch (num)
			{
			}
			for (;;)
			{
				int channelNumber = this.theAFR.ChannelNumber;
				Tuple<double[], c6[]> tuple = pnaSession_0.MeasureBalancedSParameter(channelNumber, p1positive, p1negative);
				fixtureDifferentialReflectStandard_0.Freq = tuple.Item1;
				num = (short)1289355269;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_2C8;
					case 1:
					{
						Tuple<double[], c6> tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1positive);
						fixtureDifferentialReflectStandard_0.S11 = tuple2.Item2.p();
						tuple2 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1negative);
						fixtureDifferentialReflectStandard_0.S22 = tuple2.Item2.p();
						num = (short)1966145538;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)955383811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C8;
					case 3:
					{
						num = (short)27103580;
						short num3 = num;
						num = (short)1017418076;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)43974656;
							if (num == 0)
							{
							}
							Tuple<double[], c6[]> tuple3 = pnaSession_0.MeasureSingleEndedSParameter(channelNumber, p1positive, p1negative);
							num = (short)1734279174;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
					{
						Tuple<double[], c6[]> tuple3;
						fixtureDifferentialReflectStandard_0.S21 = tuple3.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_33)).p();
						num = (short)5963776;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						fixtureDifferentialReflectStandard_0.Sdd11 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_30)).p();
						num = (short)1605238791;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						Tuple<double[], c6[]> tuple3;
						fixtureDifferentialReflectStandard_0.S12 = tuple3.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_32)).p();
						num = (short)1984561152;
						num = (short)1409744900;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)1603665921;
						if (num == 0)
						{
						}
						fixtureDifferentialReflectStandard_0.Scc11 = tuple.Item2.First(new Func<c6, bool>(AFRWorker.<>c.<>9.method_31)).p();
						num = (short)1781858312;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)1628897281;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C8;
					}
					break;
				}
			}
			IL_2C8:
			fixtureDifferentialReflectStandard_0.DataState = FixtureStandardDataOption.Measured;
			fixtureDifferentialReflectStandard_0.LoadedFilePath = "Measured";
			this.Freqs = fixtureDifferentialReflectStandard_0.Freq;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00061BC4 File Offset: 0x0005FDC4
		public virtual FixtureStandard Std2XThru
		{
			get
			{
				short num = (short)1874595778;
				short num2 = num;
				num = (short)164696002;
				switch (num2 == num)
				{
				default:
					num = (short)847904769;
					if (num == 0)
					{
					}
					num = (short)1933705216;
					if (num == 0)
					{
					}
					num = (short)1731198976;
					return null;
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00061C30 File Offset: 0x0005FE30
		public bool IsStd2XThruUsed
		{
			get
			{
				if (this.Std2XThru == null)
				{
					short num = (short)131334145;
					if (num == 0)
					{
					}
					num = (short)1624719201;
					short num2 = num;
					num = (short)1232355169;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1562509312;
						if (num == 0)
						{
						}
						num = (short)2043609088;
						return false;
					}
				}
				return this.Std2XThru.IsUse();
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00061CB0 File Offset: 0x0005FEB0
		public double Measured2XThruLength
		{
			get
			{
				short num = (short)760355142;
				short num2 = num;
				num = (short)629283142;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_100:
					num = (short)1699741697;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1971519488;
					if (num == 0)
					{
					}
					num = (short)935788545;
					if (num != 0)
					{
						goto IL_BC;
					}
					goto IL_BC;
				}
				FixtureStandard fixtureStandard;
				FixtureStandard[] stds;
				for (;;)
				{
					IL_55:
					switch (num3)
					{
					case 0:
						goto IL_116;
					case 1:
						if (fixtureStandard != null)
						{
							num = (short)2016280576;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11D;
					case 2:
						goto IL_DA;
					case 3:
						if (stds != null)
						{
							num = (short)1933770752;
							num = (short)738394116;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11D;
					case 4:
						num = (short)1451950082;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				goto IL_BC;
				IL_DA:
				fixtureStandard = stds.First(new Func<FixtureStandard, bool>(AFRWorker.<>c.<>9.method_34));
				goto IL_100;
				IL_116:
				return fixtureStandard.Length;
				IL_11D:
				return 0.0;
				IL_BC:
				stds = this.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
				num = (short)1677590531;
				num3 = (int)((IntPtr)num);
				goto IL_55;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00061DE4 File Offset: 0x0005FFE4
		public virtual void LoadStd2XThru(string fileName, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1971974575;
			short num2 = num;
			num = (short)90763695;
			switch (num2 == num)
			{
			default:
				num = (short)261488641;
				if (num == 0)
				{
				}
				num = (short)1029505024;
				if (num == 0)
				{
				}
				num = (short)1150812160;
				return;
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00061E50 File Offset: 0x00060050
		public virtual void MeasureStd2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1302374513;
			short num2 = num;
			num = (short)818129009;
			switch (num2 == num)
			{
			default:
				num = (short)179306497;
				if (num == 0)
				{
				}
				num = (short)520290304;
				if (num == 0)
				{
				}
				num = (short)2068185088;
				return;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00061EBC File Offset: 0x000600BC
		public virtual FixtureStandard StdSecond2XThru
		{
			get
			{
				short num = (short)640304213;
				short num2 = num;
				num = (short)1514226773;
				switch (num2 == num)
				{
				default:
					num = (short)162136064;
					if (num == 0)
					{
					}
					num = (short)1946681345;
					if (num == 0)
					{
					}
					num = (short)1197277184;
					return null;
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00061F28 File Offset: 0x00060128
		public bool IsStdSecond2XThruUsed
		{
			get
			{
				if (this.StdSecond2XThru == null)
				{
					short num = (short)975262896;
					short num2 = num;
					num = (short)1701532848;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)9240576;
						if (num == 0)
						{
						}
						num = (short)24510465;
						if (num == 0)
						{
						}
						num = (short)904396800;
						return false;
					}
				}
				return this.StdSecond2XThru.IsUse();
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00061FA8 File Offset: 0x000601A8
		public double MeasuredSecond2XThruLength
		{
			get
			{
				short num = (short)645652552;
				short num2 = num;
				num = (short)960094280;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_F2:
					num = (short)1074462721;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1408368640;
					if (num != 0)
					{
						goto IL_AE;
					}
					goto IL_AE;
				}
				FixtureStandard fixtureStandard;
				FixtureStandard[] stds;
				for (;;)
				{
					IL_44:
					switch (num3)
					{
					case 0:
						goto IL_108;
					case 1:
						if (fixtureStandard != null)
						{
							num = (short)1744240640;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_120;
					case 2:
						goto IL_CC;
					case 3:
						if (stds != null)
						{
							num = (short)1259798532;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_120;
					case 4:
						num = (short)180748288;
						num = (short)1181286402;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				goto IL_AE;
				IL_CC:
				fixtureStandard = stds.First(new Func<FixtureStandard, bool>(AFRWorker.<>c.<>9.method_35));
				goto IL_F2;
				IL_108:
				num = (short)275251201;
				if (num == 0)
				{
				}
				return fixtureStandard.Length;
				IL_120:
				return 0.0;
				IL_AE:
				stds = this.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
				num = (short)1262354435;
				num3 = (int)((IntPtr)num);
				goto IL_44;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000620E0 File Offset: 0x000602E0
		public virtual void LoadStdSecond2XThru(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1665419543;
			short num2 = num;
			num = (short)1500465431;
			switch (num2 == num)
			{
			default:
				num = (short)845479936;
				if (num == 0)
				{
				}
				num = (short)731774977;
				if (num == 0)
				{
				}
				num = (short)2008678400;
				return;
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0006214C File Offset: 0x0006034C
		public virtual void MeasureStdSecond2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)288936104;
			short num2 = num;
			num = (short)1833619624;
			switch (num2 == num)
			{
			default:
				num = (short)1256390657;
				if (num == 0)
				{
				}
				num = (short)1867120640;
				if (num == 0)
				{
				}
				num = (short)1445527552;
				return;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x000621B8 File Offset: 0x000603B8
		public FixtureStandard StdAOpen
		{
			get
			{
				if (this.StdCollection.Contains(FixtureNames.FixtureA, StandardTypes.StdOpen))
				{
					short num = (short)1964505808;
					short num2 = num;
					num = (short)828766928;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)396886017;
						if (num == 0)
						{
						}
						num = (short)1337458688;
						if (num == 0)
						{
						}
						num = (short)947912704;
						return this.StdCollection.Find(FixtureNames.FixtureA, StandardTypes.StdOpen);
					}
				}
				return null;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00062240 File Offset: 0x00060440
		public bool IsStdAOpenUsed
		{
			get
			{
				if (this.StdAOpen == null)
				{
					short num = (short)950821214;
					short num2 = num;
					num = (short)1441816926;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)456523777;
						if (num == 0)
						{
						}
						num = (short)785907712;
						if (num == 0)
						{
						}
						num = (short)1593507840;
						return false;
					}
				}
				return this.StdAOpen.IsUse();
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000622C0 File Offset: 0x000604C0
		public virtual void MeasureStdAOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)2037235319;
			short num2 = num;
			num = (short)1826733687;
			switch (num2 == num)
			{
			default:
				num = (short)454033409;
				if (num == 0)
				{
				}
				num = (short)579993600;
				if (num == 0)
				{
				}
				num = (short)1964310528;
				return;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0006232C File Offset: 0x0006052C
		public FixtureStandard StdAShort
		{
			get
			{
				short num;
				if (this.StdCollection.Contains(FixtureNames.FixtureA, StandardTypes.StdShort))
				{
					num = (short)1702735809;
					short num2 = num;
					num = (short)2140712897;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)34668544;
						if (num == 0)
						{
						}
						return this.StdCollection.Find(FixtureNames.FixtureA, StandardTypes.StdShort);
					}
				}
				num = (short)2050097152;
				num = (short)1505558529;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x000623B4 File Offset: 0x000605B4
		public bool IsStdAShortUsed
		{
			get
			{
				if (this.StdAShort == null)
				{
					short num = (short)1373754382;
					short num2 = num;
					num = (short)2009060366;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)245366785;
						if (num == 0)
						{
						}
						num = (short)1500839936;
						if (num == 0)
						{
						}
						num = (short)1601044480;
						return false;
					}
				}
				return this.StdAShort.IsUse();
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00062434 File Offset: 0x00060634
		public virtual void MeasureStdAShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)2033789730;
			short num2 = num;
			num = (short)1202072354;
			switch (num2 == num)
			{
			default:
				num = (short)1148059649;
				if (num == 0)
				{
				}
				num = (short)2071789568;
				if (num == 0)
				{
				}
				num = (short)968491008;
				return;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x000624A0 File Offset: 0x000606A0
		public FixtureStandard StdBOpen
		{
			get
			{
				if (this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdOpen))
				{
					short num = (short)770574943;
					short num2 = num;
					num = (short)656280159;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1368195072;
						if (num == 0)
						{
						}
						num = (short)2009202689;
						if (num == 0)
						{
						}
						num = (short)234029056;
						return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdOpen);
					}
				}
				return null;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00062528 File Offset: 0x00060728
		public bool IsStdBOpenUsed
		{
			get
			{
				if (this.StdBOpen == null)
				{
					short num = (short)672333825;
					if (num == 0)
					{
					}
					num = (short)1895919046;
					short num2 = num;
					num = (short)1715760582;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1106640896;
						if (num == 0)
						{
						}
						num = (short)859963392;
						return false;
					}
				}
				return this.StdBOpen.IsUse();
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000625A8 File Offset: 0x000607A8
		public virtual void MeasureStdBOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1614885641;
			short num2 = num;
			num = (short)170406665;
			switch (num2 == num)
			{
			default:
				num = (short)144637953;
				if (num == 0)
				{
				}
				num = (short)1939275776;
				if (num == 0)
				{
				}
				num = (short)1730871296;
				return;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00062614 File Offset: 0x00060814
		public FixtureStandard StdBShort
		{
			get
			{
				if (this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdShort))
				{
					short num = (short)1445458899;
					short num2 = num;
					num = (short)2120414163;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)112328704;
						if (num == 0)
						{
						}
						num = (short)1529151489;
						if (num == 0)
						{
						}
						num = (short)1119289344;
						return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdShort);
					}
				}
				return null;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0006269C File Offset: 0x0006089C
		public bool IsStdBShortUsed
		{
			get
			{
				if (this.StdBShort == null)
				{
					short num = (short)835036200;
					short num2 = num;
					num = (short)1585947688;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1023410176;
						if (num == 0)
						{
						}
						num = (short)655818753;
						if (num == 0)
						{
						}
						num = (short)1092026368;
						return false;
					}
				}
				return this.StdBShort.IsUse();
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0006271C File Offset: 0x0006091C
		public virtual void MeasureStdBShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1870903870;
			short num2 = num;
			num = (short)18266686;
			switch (num2 == num)
			{
			default:
				num = (short)970522625;
				if (num == 0)
				{
				}
				num = (short)1142292480;
				if (num == 0)
				{
				}
				num = (short)637140992;
				return;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00062788 File Offset: 0x00060988
		public virtual FixtureStandard StdFixturedDut
		{
			get
			{
				short num = (short)96115060;
				short num2 = num;
				num = (short)1520933236;
				switch (num2 == num)
				{
				default:
					num = (short)121438208;
					if (num == 0)
					{
					}
					num = (short)1109721089;
					if (num == 0)
					{
					}
					num = (short)773849088;
					return null;
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000627F4 File Offset: 0x000609F4
		public bool IsStdFixturedDutUsed
		{
			get
			{
				if (this.StdFixturedDut == null)
				{
					short num = (short)708101699;
					short num2 = num;
					num = (short)1356056131;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1688272897;
						if (num == 0)
						{
						}
						num = (short)676986880;
						if (num == 0)
						{
						}
						num = (short)1723006976;
						return false;
					}
				}
				return this.StdFixturedDut.IsUse();
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00062874 File Offset: 0x00060A74
		protected double MeasuredFixturedDutLength
		{
			get
			{
				short num = (short)2141102777;
				short num2 = num;
				num = (short)700424889;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_10B:
					num = (short)986775553;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1131151360;
					if (num != 0)
					{
						goto IL_D2;
					}
					goto IL_D2;
				}
				FixtureStandard fixtureStandard;
				FixtureStandard[] stds;
				for (;;)
				{
					IL_4A:
					switch (num3)
					{
					case 0:
						goto IL_121;
					case 1:
						if (fixtureStandard != null)
						{
							num = (short)1081278464;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_128;
					case 2:
						goto IL_E5;
					case 3:
						if (stds != null)
						{
							num = (short)807337984;
							num = (short)456654852;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_128;
					case 4:
						num = (short)1236336642;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				goto IL_D2;
				IL_E5:
				fixtureStandard = stds.First(new Func<FixtureStandard, bool>(AFRWorker.<>c.<>9.method_36));
				goto IL_10B;
				IL_121:
				return fixtureStandard.Length;
				IL_128:
				return 0.0;
				IL_D2:
				num = (short)421265409;
				if (num != 0)
				{
				}
				stds = this.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
				num = (short)1140523011;
				num3 = (int)((IntPtr)num);
				goto IL_4A;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000629B4 File Offset: 0x00060BB4
		public virtual void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1012897791;
			short num2 = num;
			num = (short)1053399039;
			switch (num2 == num)
			{
			default:
				num = (short)384630785;
				if (num == 0)
				{
				}
				num = (short)1663238144;
				if (num == 0)
				{
				}
				num = (short)1070596096;
				return;
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00062A20 File Offset: 0x00060C20
		public virtual void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)576258049;
			if (num == 0)
			{
			}
			num = (short)1281144611;
			short num2 = num;
			num = (short)1056093987;
			switch (num2 == num)
			{
			default:
				num = (short)785776640;
				if (num == 0)
				{
				}
				num = (short)34799616;
				return;
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00062A8C File Offset: 0x00060C8C
		public virtual bool HaveAllStdsLoadedOrMeasured()
		{
			for (;;)
			{
				IL_00:
				short num = (short)1585577984;
				num = (short)323616773;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int count;
					switch (num2)
					{
					case 0:
						if (!this.StdFixturedDut.IsLoadedOrMeasured)
						{
							num = (short)1710030852;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E0;
					case 1:
						return false;
					case 2:
					case 9:
						num = (short)1804795914;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return false;
					case 4:
						return false;
					case 5:
						goto IL_245;
					case 6:
						if (!this.StdSecond2XThru.IsLoadedOrMeasured)
						{
							num = (short)1458176003;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_86;
					case 7:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.IsUse())
						{
							num = (short)1460207631;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						if (this.IsStdFixturedDutUsed)
						{
							num = (short)155123725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E0;
					case 10:
					{
						if (num3 >= count)
						{
							num = (short)424738827;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.StdCollection[num3];
						num = (short)508755975;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						return true;
					case 12:
						num = (short)2019885062;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						num = (short)1103674320;
						short num4 = num;
						num = (short)48544720;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1646067712;
							if (num == 0)
							{
							}
							num = (short)1654849536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
						if (!this.Std2XThru.IsLoadedOrMeasured)
						{
							num = (short)2107244561;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EB;
					case 15:
						num = (short)14221331;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						num = (short)1222574094;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						return false;
					case 18:
						if (this.IsStdSecond2XThruUsed)
						{
							num = (short)1883504652;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_86;
					case 19:
					{
						FixtureStandard fixtureStandard;
						if (!fixtureStandard.IsLoadedOrMeasured)
						{
							num = (short)1496121345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_245;
					}
					num = (short)2140798977;
					if (num == 0)
					{
					}
					num3++;
					num = (short)1104674818;
					num2 = (int)((IntPtr)num);
					continue;
					IL_86:
					num = (short)833421320;
					num2 = (int)((IntPtr)num);
					continue;
					IL_EB:
					num = (short)2048131090;
					num2 = (int)((IntPtr)num);
					continue;
					IL_245:
					if (this.IsStd2XThruUsed)
					{
						num = (short)541851664;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_EB;
					IL_1E0:
					count = this.StdCollection.Count;
					num3 = 0;
					num = (short)130482185;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00062D84 File Offset: 0x00060F84
		public void CalcFixtureCharsIfAllStandardsMeasured()
		{
			short num = (short)1852047369;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				FixtureNames[] allMeasuringFixturesNames;
				WizardWindow mainWnd;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					num = (short)1200095242;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)980357516;
					short num3 = num;
					num = (short)1340739980;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_100;
					default:
						num = (short)709296128;
						if (num == 0)
						{
						}
						if (allMeasuringFixturesNames != null)
						{
							num = (short)676986887;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 3:
					return;
				case 4:
					num = (short)1840250880;
					if (allMeasuringFixturesNames.Length > 4)
					{
						num = (short)122748929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 5:
					num = (short)950468614;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (mainWnd.IsVisible)
					{
						num = (short)287637516;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 7:
					num = (short)843579396;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_100;
				case 9:
					goto IL_DF;
				case 10:
					if (mainWnd != null)
					{
						num = (short)1267531781;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 11:
					new WndWaitWorkDone(mainWnd, new Func<string>(AFRWorker.<>c.<>9.method_37), new Func<string>(AFRWorker.<>c.<>9.method_38), new Action<object>(this.method_21), null).ShowDialog();
					num = (short)715718659;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					num = (short)1637875713;
					if (num == 0)
					{
					}
					num = (short)2099445771;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_DF;
				}
				this.method_1();
				num = (short)292945920;
				num2 = (int)((IntPtr)num);
				continue;
				IL_DF:
				if (this.HaveAllStdsLoadedOrMeasured())
				{
					num = (short)1527316488;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return;
				IL_100:
				allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				mainWnd = this.theAFR.MainWnd;
				num = (short)1631649794;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00062FE0 File Offset: 0x000611E0
		private void method_1()
		{
			short num;
			for (;;)
			{
				this.theAFR.CalculatedFixtureChars.Reset();
				try
				{
					this.ApplyEnforcement();
				}
				catch
				{
				}
				num = (short)1509914206;
				short num2 = num;
				num = (short)1325758046;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4C;
				}
			}
			IL_4C:
			num = (short)342491137;
			if (num == 0)
			{
			}
			num = (short)691142656;
			num = (short)1363935232;
			if (num == 0)
			{
			}
			this.CalculateStandardsLength();
			this.InitializePortZ();
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00063080 File Offset: 0x00061280
		protected virtual void ApplyEnforcement()
		{
			short num = (short)344326145;
			if (num == 0)
			{
			}
			num = (short)2038445409;
			short num2 = num;
			num = (short)1354315105;
			switch (num2 == num)
			{
			default:
				num = (short)419299328;
				break;
			case true:
				break;
			}
			num = (short)2134900736;
			if (num == 0)
			{
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x000630EC File Offset: 0x000612EC
		public virtual FixtureStandardCollection StdCollection
		{
			get
			{
				short num = (short)1400207603;
				short num2 = num;
				num = (short)211843315;
				switch (num2 == num)
				{
				default:
					num = (short)1869021184;
					num = (short)134152192;
					if (num == 0)
					{
					}
					num = (short)843382785;
					if (num == 0)
					{
					}
					throw new Exception("Concrete AFR worker needs implement StdCollection.");
				}
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00063160 File Offset: 0x00061360
		protected FixtureStandard GetStd(FixtureNames fixName, StandardTypes stdType)
		{
			while (this.StdCollection.Contains(fixName, stdType))
			{
				short num = (short)1876429012;
				short num2 = num;
				num = (short)796788948;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1202913280;
					if (num == 0)
					{
					}
					num = (short)1402667008;
					num = (short)15466497;
					if (num == 0)
					{
					}
					return this.StdCollection.Find(fixName, stdType);
				}
			}
			return null;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000631E8 File Offset: 0x000613E8
		public virtual void UseStds(Tuple<FixtureNames, StandardTypes>[] stds)
		{
			short num = (short)1812859745;
			short num2 = num;
			num = (short)489950049;
			switch (num2 == num)
			{
			default:
				num = (short)178192384;
				num = (short)1506410497;
				if (num == 0)
				{
				}
				num = (short)1764425728;
				if (num == 0)
				{
				}
				throw new Exception("Concrete afr worker needs implement UseStd().");
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0006325C File Offset: 0x0006145C
		public virtual void LoadStd(FixtureNames fixName, StandardTypes stdType, string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1825937525;
			short num2 = num;
			num = (short)793155701;
			switch (num2 == num)
			{
			default:
				num = (short)112263168;
				num = (short)880410624;
				if (num == 0)
				{
				}
				num = (short)117178369;
				if (num == 0)
				{
				}
				throw new Exception("Concrete afr worker needs implement LoadStd().");
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000632D0 File Offset: 0x000614D0
		public virtual void MeasureStd(FixtureNames fixName, StandardTypes stdType, PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)988863560;
			short num2 = num;
			num = (short)1591860296;
			switch (num2 == num)
			{
			default:
				num = (short)78643200;
				num = (short)520486913;
				if (num == 0)
				{
				}
				num = (short)25165824;
				if (num == 0)
				{
				}
				throw new Exception("Concrete afr worker needs implement MeasureStd().");
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00063344 File Offset: 0x00061544
		public virtual FixtureStandard[] GetStds(FixtureStandardDataOption status)
		{
			short num = (short)1053063260;
			short num2 = num;
			num = (short)325089372;
			switch (num2 == num)
			{
			default:
				num = (short)1730543616;
				num = (short)138018816;
				if (num == 0)
				{
				}
				num = (short)702545921;
				if (num == 0)
				{
				}
				throw new NotImplementedException("Derived class must implement GetLoadedOrMeasuredStds()!");
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000633B8 File Offset: 0x000615B8
		public virtual string[] Get_Warnings_Of_Stds()
		{
			short num = (short)1631322112;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				FixtureStandard[] stds = this.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
				num = (short)1852047367;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num6;
					switch (num2)
					{
					case 0:
						if (stds.Length != 0)
						{
							list = new List<string>();
							num = (short)955383809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_15D;
					case 1:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1259929618;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A0;
					case 2:
					case 4:
						num = (short)193462294;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						double[] freqs;
						if (freqs.Length > 1)
						{
							num = (short)2058944524;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A0;
					}
					case 5:
						goto IL_434;
					case 6:
						num = (short)1057030147;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (stds != null)
						{
							num = (short)784400404;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_434;
					case 8:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.IsLoadedOrMeasured)
						{
							num = (short)2105606157;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					}
					case 9:
						goto IL_5E;
					case 10:
					{
						FixtureStandard fixtureStandard;
						double num3;
						string item = string.Format("Measured {0} length is shorter than 4 times of rise time (Fixture Length {1:F3}ns and Rise Time {2:F3}ns);", fixtureStandard.FixtureName.ToDisplayName(), fixtureStandard.Length, num3);
						list.Add(item);
						num = (short)105185289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						double num4;
						double num5;
						list.Add(string.Format("Frequency start({0} MHz) is greater than frequency step({1} MHz);", num4, num5));
						num = (short)911605777;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						double[] freqs;
						double num4 = freqs[0];
						double num5 = freqs[1] - freqs[0];
						num = (short)1197801496;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						FixtureStandard fixtureStandard;
						double[] freq = fixtureStandard.Freq;
						num = (short)2091515925;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						double[] freqs;
						if (freqs != null)
						{
							num = (short)2077097990;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A0;
					}
					case 15:
					{
						double[] freq;
						if (freq.Length >= 1)
						{
							num = (short)361627671;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					}
					case 16:
						num = (short)2050293775;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						goto IL_A0;
					case 18:
					{
						double[] freqs = this.Freqs;
						num = (short)1262419982;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						goto IL_43B;
					case 20:
						num = (short)90963968;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					{
						double[] freq;
						if (freq != null)
						{
							num = (short)1439236112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					}
					case 22:
					{
						if (num6 >= stds.Length)
						{
							num = (short)825098259;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = stds[num6];
						num = (short)1751331295;
						short num7 = num;
						num = (short)677196255;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_15D;
						default:
							num = (short)155779072;
							if (num == 0)
							{
							}
							num = (short)369754120;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 23:
					{
						double[] freq;
						double num3 = OnePortCharGateStartStop.Get_Risetime(freq, this.GatingTransformMode);
						num = (short)1194983449;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						num = (short)2112225280;
						double num4;
						double num5;
						if (num4 > num5)
						{
							num = (short)1462763531;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A0;
					}
					case 25:
					{
						num = (short)1520304129;
						if (num == 0)
						{
						}
						FixtureStandard fixtureStandard;
						double num3;
						if (fixtureStandard.Length <= 4.0 * num3)
						{
							num = (short)878706698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					}
					}
					break;
					IL_5E:
					num6++;
					num = (short)29622276;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A0:
					num6 = 0;
					num = (short)1275265026;
					num2 = (int)((IntPtr)num);
					continue;
					IL_15D:
					num = (short)2106130437;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_434:
			return new string[0];
			IL_43B:
			return list.ToArray();
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00063808 File Offset: 0x00061A08
		protected TimeDomainTransformMode TDTransformMode
		{
			get
			{
				while (this.theAFR.IsBandLimitedDevice)
				{
					short num = (short)2075372258;
					short num2 = num;
					num = (short)1475717858;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)65142785;
						if (num == 0)
						{
						}
						num = (short)456851456;
						num = (short)761724928;
						if (num == 0)
						{
						}
						return TimeDomainTransformMode.BandPass;
					}
				}
				return TimeDomainTransformMode.LowPass_Impulse;
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00063884 File Offset: 0x00061A84
		protected double CalcLengthUsingThru(double[] freqs, Complex[] thru)
		{
			short num = (short)1889654257;
			short num2 = num;
			num = (short)179426801;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1048838144;
				num = (short)1266941953;
				if (num == 0)
				{
				}
				num = (short)104923136;
				if (num == 0)
				{
				}
				TimeDomain timeDomain = new TimeDomain();
				timeDomain.TransformMode = this.TDTransformMode;
				timeDomain.AutoSetupTimeSpanUsingThru(freqs, thru, 5, 4);
				Tuple<double, double>[] array = timeDomain.FD2TD(freqs, thru, TimeDomainWindowType.Exponential);
				int num3 = array.IndexOfTheMaxAbsItem2();
				double item = array[num3].Item1;
				timeDomain.StartTime = item * 0.5;
				timeDomain.StopTime = item * 1.5;
				Tuple<double, double>[] array2 = timeDomain.FD2TD(freqs, thru, TimeDomainWindowType.Exponential);
				num3 = array2.IndexOfTheMaxAbsItem2();
				return array2[num3].Item1;
			}
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0006395C File Offset: 0x00061B5C
		protected double CalcLengthUsingReflect(double[] freqs, Complex[] refl)
		{
			short num = (short)650869084;
			short num2 = num;
			num = (short)665680220;
			switch (num2 == num)
			{
			default:
			{
				num = (short)378601472;
				num = (short)510459905;
				if (num == 0)
				{
				}
				num = (short)635895808;
				if (num == 0)
				{
				}
				TimeDomain timeDomain = new TimeDomain();
				timeDomain.TransformMode = this.TDTransformMode;
				timeDomain.AutoSetupTimeSpanUsingOpenOrShort(freqs, refl, 5, 4);
				Tuple<double, double>[] array = timeDomain.FD2TD(freqs, refl, TimeDomainWindowType.Exponential);
				int num3 = array.IndexOfTheMaxAbsItem2();
				return array[num3].Item1 * 0.5;
			}
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00063A00 File Offset: 0x00061C00
		protected double CalcFixtureLengthUsingOpen(double[] freqs, Complex[] stdOpen)
		{
			short num = (short)834994176;
			switch (num)
			{
			}
			for (;;)
			{
				TimeDomain timeDomain = new TimeDomain();
				timeDomain.TransformMode = this.TDTransformMode;
				timeDomain.AutoSetupTimeSpanUsingOpenOrShort(freqs, stdOpen, 5, 4);
				Tuple<double, double>[] array = timeDomain.FD2TD(freqs, stdOpen, TimeDomainWindowType.Exponential);
				double spikeTolerantParameter = UserSettings.Instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter;
				for (;;)
				{
					IL_5C9:
					num = (short)931921930;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						double num3;
						int num5;
						double item;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						double item2;
						double num13;
						int num14;
						switch (num2)
						{
						case 0:
							goto IL_61B;
						case 1:
						case 8:
						case 23:
						{
							double result;
							return result;
						}
						case 2:
						{
							num = (short)1628045313;
							if (num == 0)
							{
							}
							double result = 0.0;
							num = (short)209125400;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						case 9:
							num = (short)1250295843;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						case 25:
							num = (short)1476984862;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							double num4;
							num3 = num4;
							int num6;
							num5 = num6;
							num6++;
							num = (short)221904905;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							num = (short)191037469;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
						case 16:
							num = (short)450625567;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							if (spikeTolerantParameter <= 1.0)
							{
								num = (short)482934784;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num7 = array.Length;
							item = array[0].Item2;
							num8 = 0;
							num9 = 1;
							num = (short)1396965396;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
							if (array[num9].Item2 > item)
							{
								num = (short)1994588186;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_157;
						case 12:
							goto IL_3B1;
						case 13:
						{
							double num4;
							if (num4 < num3)
							{
								num = (short)105250821;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2CE;
						}
						case 14:
						{
							if (num8 > num10)
							{
								num = (short)93388837;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double result = array[num10].Item1 * 0.5;
							num = (short)959250455;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 15:
							if (num11 > num12)
							{
								num = (short)2010447872;
								num = (short)681639942;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3B1;
						case 17:
						case 20:
							num = (short)422379548;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (item2 > num13)
							{
								num = (short)1058734101;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_13A;
						case 19:
						{
							double result = array[num8].Item1 * 0.5;
							num = (short)1380057089;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 21:
							num13 = item2;
							num10 = num11;
							num = (short)1909653537;
							num2 = (int)((IntPtr)num);
							continue;
						case 22:
							goto IL_2CE;
						case 24:
							if (item > spikeTolerantParameter * num13)
							{
								num = (short)1160839187;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)372768782;
							num2 = (int)((IntPtr)num);
							continue;
						case 26:
							item = array[num9].Item2;
							num8 = num9;
							num = (short)1654194208;
							num2 = (int)((IntPtr)num);
							continue;
						case 27:
						{
							double num4;
							num3 = num4;
							num12 = num14;
							num14--;
							num = (short)483000327;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 28:
						{
							int num7;
							if (num9 >= num7)
							{
								num = (short)1579614244;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1668022283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 29:
							if (num11 >= num5)
							{
								num = (short)155189260;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_13A;
						case 30:
						{
							int num7;
							if (num11 >= num7)
							{
								num = (short)980549634;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)454098959;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 31:
						{
							if (num14 < 0)
							{
								num = (short)785252386;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num4 = array[num14].Item2;
							num = (short)1529937958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 32:
							goto IL_157;
						case 33:
							goto IL_13A;
						case 34:
							goto IL_3E;
						case 35:
						{
							int num6;
							int num7;
							if (num6 >= num7)
							{
								num = (short)1919811606;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num4 = array[num6].Item2;
							num = (short)2021654541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 36:
						{
							num5 = num8;
							num3 = item;
							double num4 = item;
							int num6 = num8 + 1;
							num = (short)543293443;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 37:
						{
							double result = array[num8].Item1 * 0.5;
							num = (short)1109295461;
							short num15 = num;
							num = (short)1110147429;
							switch ((num15 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_5C9;
							default:
								num = (short)1131216896;
								if (num == 0)
								{
								}
								num = (short)1511522312;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 38:
						{
							double num4;
							if (num4 < num3)
							{
								num = (short)1678770203;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3E;
						}
						}
						goto Block_15;
						IL_3E:
						num13 = double.NegativeInfinity;
						num10 = num5;
						num11 = 0;
						num = (short)2105671705;
						num2 = (int)((IntPtr)num);
						continue;
						IL_13A:
						num11++;
						num = (short)6946820;
						num2 = (int)((IntPtr)num);
						continue;
						IL_157:
						num9++;
						num = (short)150405137;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2CE:
						num12 = num8;
						num3 = item;
						num14 = num8 - 1;
						num = (short)1033371664;
						num2 = (int)((IntPtr)num);
						continue;
						IL_3B1:
						item2 = array[num11].Item2;
						num = (short)563478546;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_15:;
			}
			IL_61B:
			return this.CalcLengthUsingReflect(freqs, stdOpen);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00064034 File Offset: 0x00062234
		protected double CalcFixtureLengthUsingShort(double[] freqs, Complex[] stdShort)
		{
			short num = (short)1589027063;
			short num2 = num;
			num = (short)366321911;
			switch (num2 == num)
			{
			default:
				num = (short)2083323904;
				num = (short)1244594177;
				if (num == 0)
				{
				}
				num = (short)1063714816;
				if (num == 0)
				{
				}
				return this.CalcLengthUsingReflect(freqs, stdShort);
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000640A8 File Offset: 0x000622A8
		public void CalculateStandardsLength()
		{
			short num = (short)1342900133;
			short num2 = num;
			num = (short)950601637;
			switch (num2 == num)
			{
			default:
				num = (short)60030976;
				num = (short)453115904;
				if (num == 0)
				{
				}
				num = (short)1198653441;
				if (num == 0)
				{
				}
				this.Do_CalculateStandardsLength();
				this.theAFR.StandardsLengthCalculated();
				return;
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00064124 File Offset: 0x00062324
		protected virtual void Do_CalculateStandardsLength()
		{
			short num = (short)711235665;
			short num2 = num;
			num = (short)786405457;
			switch (num2 == num)
			{
			default:
				num = (short)1842544640;
				num = (short)1595736065;
				if (num == 0)
				{
				}
				num = (short)323813376;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00064190 File Offset: 0x00062390
		protected void CalculateStandardsLength_FixtureA()
		{
			for (;;)
			{
				bool flag = this.AnyReflectionStandardUsed();
				short num = (short)275447813;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)273416193;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						if (this.IsStd2XThruUsed || !flag)
						{
							num = (short)85983236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)480269815;
						short num3 = num;
						num = (short)444159479;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_E5;
						default:
							num = (short)1631518720;
							if (num == 0)
							{
							}
							num = (short)1019805703;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_15A;
					case 2:
						goto IL_161;
					case 3:
						num = (short)2060451846;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.IsStd2XThruUsed && flag)
						{
							num = (short)1153564672;
							num = (short)1610219521;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_168;
					case 5:
						goto IL_E5;
					case 6:
						if (!flag)
						{
							num = (short)934281218;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_116;
					case 7:
						goto IL_173;
					}
					break;
					IL_E5:
					if (this.IsStd2XThruUsed)
					{
						num = (short)945225731;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_116:
					num = (short)1228996608;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_15A:
			this.method_11();
			return;
			IL_161:
			this.method_10();
			return;
			IL_168:
			throw new Exception("Can NOT determinate fixtures length.");
			IL_173:
			this.method_9();
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00064318 File Offset: 0x00062518
		protected void CalculateStandardsLength_FixtureAFixtureB()
		{
			for (;;)
			{
				bool flag = this.AnyReflectionStandardUsed();
				short num = (short)423559171;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag2;
					bool flag3;
					bool flag4;
					switch (num2)
					{
					case 0:
						if (this.IsStd2XThruUsed)
						{
							num = (short)1238171650;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_102;
					case 1:
						num = (short)1438973964;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1120337945;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						if (!this.IsStdFixturedDutUsed)
						{
							goto IL_267;
						}
						num = (short)750966783;
						short num3 = num;
						num = (short)1241896959;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21F;
						default:
							num = (short)1310720;
							if (num == 0)
							{
							}
							num = (short)467861517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						goto IL_440;
					case 5:
						if (!this.IsStd2XThruUsed)
						{
							num = (short)841089025;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1724645403;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_447;
					case 7:
						num = (short)588644374;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						return;
					case 9:
						if (this.IsStd2XThruUsed)
						{
							num = (short)1674838030;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1427374100;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_44F;
					case 11:
						if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)1690763283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_267;
					case 12:
						flag2 = !this.IsStdSecond2XThruUsed;
						goto IL_93;
					case 13:
						goto IL_21F;
					case 14:
						num = (short)1762394128;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (this.IsStd2XThruUsed)
						{
							num = (short)655884316;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					case 16:
						flag3 = !this.IsStdSecond2XThruUsed;
						goto IL_175;
					case 17:
						if (!flag)
						{
							num = (short)2049441796;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_102;
					case 18:
						this.method_6();
						num = (short)1426128904;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_456;
					case 20:
						flag3 = false;
						goto IL_175;
					case 21:
						num = (short)548798488;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (!flag)
						{
							num = (short)771751966;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					case 23:
						num = (short)1531969553;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						num = (short)681115648;
						flag4 = this.IsStdSecond2XThruUsed;
						goto IL_3B;
					case 25:
						if (this.IsStdSecond2XThruUsed)
						{
							num = (short)1112473623;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_102;
					case 26:
						if (this.IsStd2XThruUsed)
						{
							num = (short)1954676757;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1917190173;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						flag2 = false;
						goto IL_93;
					case 28:
						num = (short)447283201;
						if (num == 0)
						{
						}
						num = (short)1966866463;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						flag4 = false;
						goto IL_3B;
					case 30:
						goto IL_468;
					case 31:
						if (!this.IsStdSecond2XThruUsed)
						{
							num = (short)1120927751;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					}
					break;
					IL_24:
					num = (short)533790720;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3B:
					if (flag4 && flag)
					{
						num = (short)1034878986;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)907149317;
					num2 = (int)((IntPtr)num);
					continue;
					IL_93:
					if (flag2 && flag)
					{
						num = (short)1225457670;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_45D;
					IL_102:
					num = (short)1128595465;
					num2 = (int)((IntPtr)num);
					continue;
					IL_175:
					if (flag3 && flag)
					{
						num = (short)1661272082;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)182124570;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21F:
					num = (short)973078539;
					num2 = (int)((IntPtr)num);
					continue;
					IL_267:
					num = (short)663683087;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_440:
			this.method_5();
			return;
			IL_447:
			this.method_8();
			return;
			IL_44F:
			this.method_7();
			return;
			IL_456:
			this.CalculateStandardsLength_FixturedDUT();
			return;
			IL_45D:
			throw new Exception("Can NOT determinate fixtures length.");
			IL_468:
			this.method_4();
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00064794 File Offset: 0x00062994
		private double method_2()
		{
			double result;
			for (;;)
			{
				result = 0.0;
				short num = (short)1533018118;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					double num4;
					double num5;
					switch (num2)
					{
					case 0:
						if (!this.IsStdAShortUsed)
						{
							num = (short)1521876993;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FE;
					case 1:
						return result;
					case 2:
						if (this.IsStdAShortUsed)
						{
							num = (short)2039676935;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A2;
					case 3:
					{
						num = (short)2090935731;
						short num3 = num;
						num = (short)961095091;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_14;
						default:
							num = (short)759562240;
							if (num == 0)
							{
							}
							num4 = this.GetStd(FixtureNames.FixtureA, StandardTypes.StdOpen).Length;
							num = (short)1236664330;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						num = (short)992608257;
						if (num == 0)
						{
						}
						if (this.IsStdAOpenUsed)
						{
							num = (short)878051331;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_17E;
					case 5:
						if (this.IsStdAShortUsed)
						{
							num = (short)1379860504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 6:
						if (!this.IsStdAOpenUsed)
						{
							num = (short)1964310547;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FE;
					case 7:
						result = num5;
						num = (short)1861615628;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this.IsStdAOpenUsed)
						{
							num = (short)406913039;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12E;
					case 9:
					case 12:
					case 21:
						return result;
					case 10:
						goto IL_17E;
					case 11:
						num5 = this.GetStd(FixtureNames.FixtureA, StandardTypes.StdShort).Length;
						num = (short)276234263;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)1718222850;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (!this.IsStdAShortUsed)
						{
							num = (short)545456150;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12E;
					case 15:
						num = (short)1150156814;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (this.IsStdAShortUsed)
						{
							num = (short)1316945931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A;
					case 17:
						if (this.IsStdAOpenUsed)
						{
							num = (short)1619394580;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 18:
						if (!this.IsStdAOpenUsed)
						{
							num = (short)1949106189;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A2;
					case 19:
						num = (short)1808728064;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1017511941;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						result = num4;
						num = (short)987693065;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						goto IL_2A;
					case 24:
						result = (num4 + num5) / 2.0;
						goto IL_14;
					}
					break;
					IL_14:
					num = (short)1121255445;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2A:
					num = (short)1747189778;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A2:
					num = (short)1234567176;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12E:
					num = (short)1184104465;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17E:
					num = (short)843907072;
					num5 = 0.0;
					num = (short)858193936;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1FE:
					num4 = 0.0;
					num = (short)1849491460;
					num2 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00064B3C File Offset: 0x00062D3C
		private double method_3()
		{
			for (;;)
			{
				double result = 0.0;
				short num = (short)390987778;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					double num3;
					double num4;
					switch (num2)
					{
					case 0:
						if (this.IsStdBOpenUsed)
						{
							num = (short)203816984;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 1:
						if (!this.IsStdAOpenUsed)
						{
							num = (short)70975511;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_457;
					case 2:
						if (!this.IsStdBOpenUsed)
						{
							num = (short)985137164;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					case 3:
					case 22:
					case 26:
						return result;
					case 4:
						num = (short)1625423872;
						num3 = this.GetStd(FixtureNames.FixtureB, StandardTypes.StdShort).Length;
						num = (short)1298137115;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)1411448840;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (this.IsStdBOpenUsed)
						{
							num = (short)797442067;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_269;
					case 7:
						num = (short)670171137;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)10420231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 9:
						if (this.IsStdBShortUsed)
						{
							num = (short)1742340125;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7A;
					case 10:
						num = (short)1515716617;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_269;
					case 12:
						num = (short)96469022;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_457;
					case 14:
						if (this.IsStdBShortUsed)
						{
							num = (short)1398800405;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 15:
					{
						result = num4;
						num = (short)1265960419;
						short num5 = num;
						num = (short)993134051;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
							num = (short)2089549824;
							if (num == 0)
							{
							}
							num = (short)1604452353;
							if (num == 0)
							{
							}
							num = (short)288751619;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 16:
						if (this.IsStdBShortUsed)
						{
							num = (short)1608384516;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_90;
					case 17:
						if (!this.IsStdBShortUsed)
						{
							num = (short)1547763727;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C4;
					case 18:
						if (this.IsStdAShortUsed)
						{
							num = (short)378011661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 19:
						num4 = this.GetStd(FixtureNames.FixtureB, StandardTypes.StdOpen).Length;
						num = (short)617938955;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1097072657;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						result = (num4 + num3) / 2.0;
						num = (short)1316487190;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						num = (short)1130168338;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						num = (short)196870158;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						if (this.IsStdBOpenUsed)
						{
							num = (short)1511587860;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C4;
					case 27:
						goto IL_90;
					case 28:
						if (!this.IsStdBOpenUsed)
						{
							num = (short)656343050;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7A;
					case 29:
						result = num3;
						num = (short)1856569370;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						if (!this.IsStdBShortUsed)
						{
							num = (short)1673658373;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					}
					break;
					IL_24:
					num4 = 0.0;
					num = (short)1095761926;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7A:
					num = (short)1753939993;
					num2 = (int)((IntPtr)num);
					continue;
					IL_90:
					num = (short)396689436;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C4:
					num = (short)1910702080;
					num2 = (int)((IntPtr)num);
					continue;
					IL_269:
					num3 = 0.0;
					num = (short)439418896;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_457:
			return this.method_2();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00064FAC File Offset: 0x000631AC
		private void method_4()
		{
			double num3;
			for (;;)
			{
				for (;;)
				{
					short num = (short)1023087961;
					short num2 = num;
					num = (short)74192217;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)757530624;
					if (num == 0)
					{
					}
					num = (short)470417408;
					num3 = 0.0;
					num = (short)945553409;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_D3;
						case 1:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1017774082;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D3;
						case 2:
							num3 = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)218693633;
							if (num == 0)
							{
							}
							num = (short)374210560;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_D3:
			double num5 = (this.Measured2XThruLength - num3) / 2.0;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num5;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num3;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = this.Measured2XThruLength - num3 - num5;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000650E4 File Offset: 0x000632E4
		private void method_5()
		{
			double num3;
			for (;;)
			{
				for (;;)
				{
					short num = (short)812769998;
					short num2 = num;
					num = (short)14869198;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)266207232;
					if (num == 0)
					{
					}
					num = (short)342163456;
					num3 = 0.0;
					num = (short)1573060609;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_D3;
						case 1:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)34013186;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D3;
						case 2:
							num = (short)643563521;
							if (num == 0)
							{
							}
							num3 = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)1468006400;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_D3:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = (this.Measured2XThruLength - num3) / 2.0;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num3;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = (this.MeasuredSecond2XThruLength - num3) / 2.0;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00065220 File Offset: 0x00063420
		private void method_6()
		{
			short num = (short)336396288;
			switch (num)
			{
			}
			double num2;
			double num3;
			double num6;
			double num7;
			for (;;)
			{
				num2 = this.method_2();
				num3 = this.method_3();
				for (;;)
				{
					IL_325:
					num = (short)627507204;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_349;
						case 1:
							goto IL_390;
						case 2:
							num = (short)789708809;
							num4 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)1365704709;
							num4 = (int)((IntPtr)num);
							continue;
						case 4:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1674838026;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num = (short)62193678;
							num4 = (int)((IntPtr)num);
							continue;
						case 5:
							num = (short)536543232;
							if (num3 > 0.0)
							{
								num = (short)651624461;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_114;
						case 6:
							if (num2 > 0.0)
							{
								num = (short)768081922;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18F;
						case 7:
							goto IL_426;
						case 8:
						{
							num = (short)645177319;
							short num5 = num;
							num = (short)636329959;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_325;
							default:
								num = (short)1532428288;
								if (num == 0)
								{
								}
								if (num3 > 0.0)
								{
									num = (short)583401473;
									num4 = (int)((IntPtr)num);
									continue;
								}
								goto IL_48B;
							}
							break;
						}
						case 9:
							if (num3 <= 0.0)
							{
								num = (short)950075392;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18F;
						case 10:
							num6 = this.Measured2XThruLength - this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)1641676812;
							num4 = (int)((IntPtr)num);
							continue;
						case 11:
							num = (short)1249116168;
							num4 = (int)((IntPtr)num);
							continue;
						case 12:
							if (num2 > 0.0)
							{
								num = (short)2146041859;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_114;
						case 13:
							goto IL_3D7;
						case 14:
							if (num2 > 0.0)
							{
								num = (short)1702756367;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_426;
						case 15:
							num = (short)1432420368;
							num4 = (int)((IntPtr)num);
							continue;
						case 16:
							if (num3 <= 0.0)
							{
								num = (short)560201735;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num7 = this.Measured2XThruLength - num2 - num3;
							num = (short)175505427;
							num4 = (int)((IntPtr)num);
							continue;
						case 17:
							goto IL_431;
						case 18:
							if (num2 <= 0.0)
							{
								num = (short)584646667;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_48B;
						case 19:
							if (num7 < 0.0)
							{
								num = (short)1817247761;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_496;
						}
						goto Block_12;
						IL_114:
						num = (short)48103430;
						num4 = (int)((IntPtr)num);
						continue;
						IL_18F:
						num = (short)890503169;
						if (num == 0)
						{
						}
						num = (short)1390149650;
						num4 = (int)((IntPtr)num);
					}
				}
				Block_12:;
			}
			IL_349:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num2;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num6 - num2;
			return;
			IL_390:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num6 - num3;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num3;
			return;
			IL_3D7:
			double num8 = num2 / (num2 + num3) * num6;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num8;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num6 - num8;
			return;
			IL_426:
			throw new Exception("Both fixture A and B must have at least one reflection standard.");
			IL_431:
			double num9 = num2 / (num2 + num3) * this.Measured2XThruLength;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num9;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = 0.0;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = this.Measured2XThruLength - num9;
			return;
			IL_48B:
			throw new Exception("fFixture A or B must have at least one reflection standard.");
			IL_496:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num2;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num7;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num3;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00065700 File Offset: 0x00063900
		private void method_7()
		{
			double num2;
			double num3;
			double num6;
			for (;;)
			{
				IL_00:
				short num = (short)1619394561;
				if (num == 0)
				{
				}
				num = (short)1298792448;
				switch (num)
				{
				}
				for (;;)
				{
					num2 = this.method_2();
					num3 = this.method_3();
					num = (short)977993731;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						double num5;
						double num7;
						switch (num4)
						{
						case 0:
							num5 = 0.0;
							num2 = this.Measured2XThruLength / 2.0;
							num = (short)1649999881;
							num4 = (int)((IntPtr)num);
							continue;
						case 1:
							num = (short)1410465792;
							num6 = 0.0;
							num = (short)1072758789;
							num4 = (int)((IntPtr)num);
							continue;
						case 2:
							if (num5 < 0.0)
							{
								num = (short)385744896;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B1;
						case 3:
							if (num2 > 0.0)
							{
								num = (short)736755720;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_29C;
						case 4:
							if (num7 < 0.0)
							{
								num = (short)395968523;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15B;
						case 5:
							goto IL_2A7;
						case 6:
							goto IL_15B;
						case 7:
						{
							if (num6 >= 0.0)
							{
								goto IL_2A7;
							}
							num = (short)67599535;
							short num8 = num;
							num = (short)933395631;
							switch ((num8 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1008795648;
								if (num == 0)
								{
								}
								num = (short)1047330817;
								num4 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 8:
							num = (short)1941962764;
							num4 = (int)((IntPtr)num);
							continue;
						case 9:
							goto IL_B1;
						case 10:
							goto IL_29C;
						case 11:
							num7 = 0.0;
							num3 = this.MeasuredSecond2XThruLength / 2.0;
							num = (short)807010310;
							num4 = (int)((IntPtr)num);
							continue;
						case 12:
							if (num3 <= 0.0)
							{
								num = (short)1945632778;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num5 = this.Measured2XThruLength - 2.0 * num2;
							num = (short)1749024770;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_B1:
						num7 = this.MeasuredSecond2XThruLength - 2.0 * num3;
						num = (short)1676804100;
						num4 = (int)((IntPtr)num);
						continue;
						IL_15B:
						num6 = (num5 + num7) / 2.0;
						num = (short)305201159;
						num4 = (int)((IntPtr)num);
					}
				}
			}
			IL_29C:
			throw new Exception("Both fixture A and B must have at least one reflection standard.");
			IL_2A7:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num2;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num6;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num3;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000659F0 File Offset: 0x00063BF0
		private void method_8()
		{
			double num;
			double num2;
			short num3;
			for (;;)
			{
				num = this.method_2();
				num2 = this.method_3();
				num3 = (short)1825308672;
				int num4 = (int)((IntPtr)num3);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num > 0.0)
						{
							num3 = (short)763559938;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						goto IL_CB;
					case 1:
						goto IL_CB;
					case 2:
						num3 = (short)1453391872;
						num3 = (short)1398145027;
						num4 = (int)((IntPtr)num3);
						continue;
					case 3:
						while (num2 > 0.0)
						{
							num3 = (short)371929651;
							short num5 = num3;
							num3 = (short)1643721267;
							switch ((num5 == num3) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_1;
						}
						num3 = (short)2080571393;
						num4 = (int)((IntPtr)num3);
						continue;
					}
					break;
				}
			}
			Block_1:
			goto IL_D6;
			IL_CB:
			throw new Exception("Both fixture A and B must have at least one reflection standard.");
			IL_D6:
			num3 = (short)2090205184;
			if (num3 == 0)
			{
			}
			num3 = (short)1585709057;
			if (num3 == 0)
			{
			}
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = 0.0;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num2;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00065B38 File Offset: 0x00063D38
		private void method_9()
		{
			short num = (short)2035810304;
			num = (short)1253895475;
			short num2 = num;
			num = (short)1254681907;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1944322049;
				if (num == 0)
				{
				}
				num = (short)1959854080;
				if (num == 0)
				{
				}
				double calculatedFixturelength = this.method_2();
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = calculatedFixturelength;
				return;
			}
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00065BC0 File Offset: 0x00063DC0
		private void method_10()
		{
			double num3;
			for (;;)
			{
				for (;;)
				{
					short num = (short)693785987;
					short num2 = num;
					num = (short)2101237123;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)40763392;
					if (num == 0)
					{
					}
					num = (short)390987776;
					num3 = 0.0;
					num = (short)1557921793;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_D3;
						case 1:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)282198018;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D3;
						case 2:
							num3 = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)1309605889;
							if (num == 0)
							{
							}
							num = (short)119930880;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_D3:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = (this.Measured2XThruLength - num3) / 2.0;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num3;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00065CD4 File Offset: 0x00063ED4
		private void method_11()
		{
			double num;
			short num2;
			double num4;
			for (;;)
			{
				for (;;)
				{
					num = this.method_2();
					num2 = (short)1285292032;
					int num3 = (int)((IntPtr)num2);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num <= 0.0)
							{
								num2 = (short)1872625667;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							num4 = this.Measured2XThruLength - 2.0 * num;
							num2 = (short)1501364226;
							num3 = (int)((IntPtr)num2);
							continue;
						case 1:
							num4 = 0.0;
							num = this.Measured2XThruLength / 2.0;
							num2 = (short)1049559044;
							num3 = (int)((IntPtr)num2);
							continue;
						case 2:
							if (num4 < 0.0)
							{
								num2 = (short)2143944705;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							goto IL_12B;
						case 3:
							goto IL_CD;
						case 4:
							goto IL_12B;
						}
						break;
					}
				}
				IL_CD:
				num2 = (short)281346049;
				if (num2 == 0)
				{
				}
				num2 = (short)336504300;
				short num5 = num2;
				num2 = (short)2103944684;
				switch ((num5 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_10F;
				}
			}
			IL_10F:
			num2 = (short)1131872256;
			if (num2 == 0)
			{
			}
			throw new Exception("Fixture A must have at least one reflection standard.");
			IL_12B:
			num2 = (short)328531968;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num4;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00065E38 File Offset: 0x00064038
		protected virtual void CalculateStandardsLength_FixturedDUT()
		{
			short num = (short)1644101632;
			num = (short)319181571;
			short num2 = num;
			num = (short)821056259;
			switch (num2 == num)
			{
			default:
				num = (short)131989505;
				if (num == 0)
				{
				}
				num = (short)2105737216;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00065EA4 File Offset: 0x000640A4
		protected double CalculateStandardsLength_FixturedDUT(Tuple<double, double>[] thru, Tuple<double, double>[] thruDut)
		{
			short num = (short)399572992;
			switch (num)
			{
			default:
			{
				num = (short)2056323072;
				int num2 = (int)((IntPtr)num);
				int num6;
				for (;;)
				{
					int num4;
					int num7;
					double num9;
					int num10;
					double threshold;
					double num13;
					switch (num2)
					{
					case 0:
						goto IL_364;
					case 1:
					{
						int num3;
						if (num3 <= num4)
						{
							num = (short)20905999;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1023823605;
						short num5 = num;
						num = (short)965627637;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F0;
						default:
							num = (short)2113142784;
							if (num == 0)
							{
							}
							num = (short)1220673542;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						int num3;
						num6 = num3;
						num = (short)910295048;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)1127677953;
						if (num == 0)
						{
						}
						if (num7 >= thru.Length)
						{
							num = (short)882507796;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1918435345;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 11:
						num = (short)1447755779;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						int num8;
						if (thru[num8].Item1 < num9)
						{
							num = (short)556466190;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					case 8:
						num = (short)40304649;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						int num8;
						if (num8 >= thru.Length)
						{
							num = (short)400752666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1898512389;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (num6 < 0)
						{
							num = (short)1535442944;
							num = (short)760086541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4AE;
					case 10:
						num = (short)512950296;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (num10 >= 0)
						{
							num = (short)1276313610;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4A3;
					case 13:
						goto IL_498;
					case 14:
					{
						int num8;
						num4 = num8;
						num8++;
						num = (short)368443410;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int num3;
						double num11 = Math.Abs(thruDut[num3].Item2);
						double num12 = Math.Abs(thru[num3].Item2);
						if (Math.Abs(num11 - num12) >= threshold)
						{
							num = (short)9043970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3++;
						num = (short)1272315925;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num10 = num7;
						num = (short)1912340502;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (thru[num7].Item1 >= num13)
						{
							num = (short)751108112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F0;
					case 18:
					case 25:
						num = (short)690028551;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
					case 21:
						num = (short)1924530177;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					case 22:
					{
						int num8 = num10;
						num = (short)70713369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_4A3;
					case 24:
					{
						if (num4 < 0)
						{
							num = (short)1294270487;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num6 = -1;
						int num3 = num10;
						num = (short)2097545235;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						break;
					default:
						goto IL_364;
					}
					num = (short)1232470028;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F0:
					num7++;
					num = (short)1876951044;
					num2 = (int)((IntPtr)num);
					continue;
					IL_364:
					UserSettings instance = UserSettings.Instance;
					double num14 = instance.Tweaks.FixtureDutCharacterization.SearchStart;
					if (num14 < 0.0 || num14 >= 1.0)
					{
						num14 = 0.2;
					}
					num13 = this.MeasuredFixturedDutLength * num14 * 2.0;
					num14 = instance.Tweaks.FixtureDutCharacterization.SearchStop;
					if (num14 <= 0.0 || num14 > 1.0)
					{
						num14 = 0.8;
					}
					num9 = this.MeasuredFixturedDutLength * num14 * 2.0;
					threshold = instance.Tweaks.FixtureDutCharacterization.Threshold;
					num10 = -1;
					num4 = -1;
					num7 = 0;
					num = (short)1219362827;
					num2 = (int)((IntPtr)num);
				}
				IL_498:
				throw new Exception("Can NOT use Fixtured-DUT to determinate the fixtures length.");
				IL_4A3:
				throw new Exception("Can NOT determinate fixture length by fixtured DUT standards.");
				IL_4AE:
				return thru[num6].Item1;
			}
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00066368 File Offset: 0x00064568
		protected static DCExtrapolateMethod DCValueMethod
		{
			get
			{
				short num = (short)77922304;
				num = (short)208928769;
				if (num == 0)
				{
				}
				num = (short)408031346;
				short num2 = num;
				num = (short)711331954;
				switch (num2 == num)
				{
				default:
					num = (short)1175322624;
					if (num == 0)
					{
					}
					return DCExtrapolateMethod.PLTS;
				}
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000663D4 File Offset: 0x000645D4
		protected void DoCalculateNPortsThruLength()
		{
			short num = (short)883163136;
			for (;;)
			{
				FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				int num2 = 0;
				num = (short)2043478019;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 3:
						num = (short)2141192196;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
					case 6:
						num2++;
						num = (short)1048969216;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (num2 >= allMeasuringFixturesNames.Length)
						{
							num = (short)1196818433;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1550486833;
						short num4 = num;
						num = (short)2100071729;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)608501760;
							if (num == 0)
							{
							}
							FixtureNames fixtureNames_ = allMeasuringFixturesNames[num2];
							num = (short)1820524549;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 5:
					{
						if (this.theAFR.UseStdSecond2XThru)
						{
							num = (short)636878855;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames_;
						this.method_12(fixtureNames_);
						num = (short)1403060230;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						num = (short)630194177;
						if (num == 0)
						{
						}
						FixtureNames fixtureNames_;
						this.method_13(fixtureNames_);
						num = (short)1227948034;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00066544 File Offset: 0x00064744
		private void method_12(FixtureNames fixtureNames_0)
		{
			short num;
			double num3;
			UseFixtureNPortsStd useFixtureNPortsStd;
			for (;;)
			{
				num = (short)1648427008;
				switch (num)
				{
				default:
				{
					num = (short)490930177;
					if (num == 0)
					{
					}
					num = (short)539623424;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 1:
							num3 = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)14680068;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)400687105;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_132;
						case 3:
							goto IL_EF;
						case 4:
							goto IL_132;
						}
						if (fixtureNames_0.IsOnRightSide())
						{
							num = (short)628948995;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							useFixtureNPortsStd = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0];
							num3 = 0.0;
							num = (short)252248066;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_EF:
					num = (short)1243912416;
					short num4 = num;
					num = (short)1803196640;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_120;
					}
					break;
				}
				}
			}
			IL_120:
			num = (short)106364928;
			if (num == 0)
			{
			}
			return;
			IL_132:
			num = (short)887226368;
			double length = this.StdCollection.Find(fixtureNames_0, useFixtureNPortsStd.stdType).Length;
			double num5 = (length - num3) / 2.0;
			this.theAFR.CalculatedFixtureChars[fixtureNames_0].CalculatedFixturelength = num5;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num3;
			FixtureNames fixName = fixtureNames_0 + 1;
			this.theAFR.CalculatedFixtureChars[fixName].CalculatedFixturelength = length - num3 - num5;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000666F8 File Offset: 0x000648F8
		private void method_13(FixtureNames fixtureNames_0)
		{
			UseFixtureNPortsStd useFixtureNPortsStd;
			double num3;
			for (;;)
			{
				for (;;)
				{
					short num = (short)1268764347;
					short num2 = num;
					num = (short)1397018299;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)1837432832;
					if (num == 0)
					{
					}
					num = (short)256835584;
					useFixtureNPortsStd = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0];
					num3 = 0.0;
					num = (short)399704065;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_E5;
						case 1:
							num = (short)2025586689;
							if (num == 0)
							{
							}
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1413742594;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_E5;
						case 2:
							num3 = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
							num = (short)1552482304;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_E5:
			double calculatedFixturelength = (this.StdCollection.Find(fixtureNames_0, useFixtureNPortsStd.stdType).Length - num3) / 2.0;
			this.theAFR.CalculatedFixtureChars[fixtureNames_0].CalculatedFixturelength = calculatedFixturelength;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = num3;
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00066834 File Offset: 0x00064A34
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x000668A4 File Offset: 0x00064AA4
		public double[] Freqs
		{
			get
			{
				short num = (short)1108279296;
				num = (short)445305529;
				short num2 = num;
				num = (short)1969869497;
				switch (num2 == num)
				{
				default:
					num = (short)1668677633;
					if (num == 0)
					{
					}
					num = (short)122814464;
					if (num == 0)
					{
					}
					return this._freqMHz;
				}
			}
			protected set
			{
				short num;
				for (;;)
				{
					num = (short)1639120899;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_D6;
						case 1:
						case 6:
							num = (short)1961164810;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (this._freqMHz.Length != num3)
							{
								num = (short)1140719616;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 3:
							goto IL_116;
						case 4:
							if (this._freqMHz.Length == num3)
							{
								num = (short)1323958283;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						case 5:
							if (this._freqMHz != null)
							{
								num = (short)821952524;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D6;
						case 7:
							goto IL_1B2;
						case 8:
							goto IL_1F5;
						case 9:
							break;
						case 10:
						{
							int num4;
							if (num4 >= num3)
							{
								num = (short)1757151239;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1441988608;
							this._freqMHz[num4] = value[num4];
							num4++;
							num = (short)373882881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
						{
							int num4 = 0;
							num = (short)126812166;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
							num = (short)185270274;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							goto IL_116;
						}
						num = (short)1002373124;
						num2 = (int)((IntPtr)num);
						continue;
						IL_D6:
						this._freqMHz = new double[num3];
						num = (short)2026635273;
						num2 = (int)((IntPtr)num);
						continue;
						IL_116:
						if (value == null)
						{
							num = (short)327155720;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)691208193;
							if (num == 0)
							{
							}
							num3 = value.Length;
							num = (short)766705669;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_1B2:
					num = (short)994941767;
					short num5 = num;
					num = (short)1601280839;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_1E3;
					}
				}
				IL_1E3:
				num = (short)174850048;
				if (num == 0)
				{
				}
				return;
				IL_1F5:
				this._freqMHz = null;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00066AB0 File Offset: 0x00064CB0
		public GateTransformModeOption GatingTransformMode
		{
			get
			{
				short num = (short)1696235997;
				short num2 = num;
				num = (short)378241501;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return GateTransformModeOption.Lowpass;
				case 1:
					break;
				default:
					num = (short)637927424;
					break;
				}
				num = (short)762052608;
				if (num == 0)
				{
				}
				if (this.theAFR.IsBandLimitedDevice)
				{
					num = (short)433192961;
					if (num == 0)
					{
					}
					return GateTransformModeOption.Bandpass;
				}
				return GateTransformModeOption.Lowpass;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00066B2C File Offset: 0x00064D2C
		protected static double FindGateCenter(double double_0, double double_1, double[] freqsMHz, Complex[] complex_0, GateTransformModeOption transMode)
		{
			short num = (short)529006592;
			num = (short)2069649546;
			short num2 = num;
			num = (short)312039562;
			switch (num2 == num)
			{
			default:
				num = (short)287244289;
				if (num == 0)
				{
				}
				num = (short)487522304;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_0(double_0, double_1, freqsMHz, complex_0, transMode);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00066BA0 File Offset: 0x00064DA0
		public static Complex[] Gating_PNA(double gateStartNs, double gateStopNs, double[] freqsMHz, Complex[] gatingData, GateTypeOption gatetype, GateTransformModeOption transMode)
		{
			short num = (short)1748238336;
			num = (short)168669973;
			short num2 = num;
			num = (short)2048897813;
			switch (num2 == num)
			{
			default:
				num = (short)1505558529;
				if (num == 0)
				{
				}
				num = (short)183828480;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_1(gateStartNs, gateStopNs, freqsMHz, gatingData, gatetype, transMode);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00066C18 File Offset: 0x00064E18
		public static Complex[] Gating_PLTS(double gateStart, double gateStop, GateTypeOption gatetype, double[] freqsMHz, Complex[] gatingData, Complex[] thru)
		{
			short num = (short)1014693888;
			num = (short)1668153345;
			if (num == 0)
			{
			}
			num = (short)490805068;
			short num2 = num;
			num = (short)1448023884;
			switch (num2 == num)
			{
			default:
				num = (short)788135936;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_2(gateStart, gateStop, gatetype, freqsMHz, gatingData, thru);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00066C90 File Offset: 0x00064E90
		protected static Complex[] Calculate_theOther_reflectTerm_equalIL(Complex[] reflection, Complex[] gatedReflection, Complex[] transmission)
		{
			short num = (short)362414080;
			num = (short)2076901377;
			if (num == 0)
			{
			}
			num = (short)1326512069;
			short num2 = num;
			num = (short)705427397;
			switch (num2 == num)
			{
			default:
				num = (short)870645760;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_3(reflection, gatedReflection, transmission);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00066D04 File Offset: 0x00064F04
		protected static Complex[] Calculate_theOther_reflectTerm_proportionalIL(Complex[] reflection, Complex[] gatedReflection, Complex[] transmission, Complex[] insertionLossNumerator, Complex[] insertionLossDenominator)
		{
			short num = (short)1037369344;
			num = (short)1487188677;
			short num2 = num;
			num = (short)1859695301;
			switch (num2 == num)
			{
			default:
				num = (short)1096548353;
				if (num == 0)
				{
				}
				num = (short)2038431744;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_4(reflection, gatedReflection, transmission, insertionLossNumerator, insertionLossDenominator);
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00066D78 File Offset: 0x00064F78
		protected static Complex[] Calculate_transmissionTerm_equalIL(double[] freqs, Complex[] thru21, Complex[] gated22A, Complex[] gated11B)
		{
			short num = (short)340000768;
			num = (short)857997313;
			if (num == 0)
			{
			}
			num = (short)2094323839;
			short num2 = num;
			num = (short)1162729599;
			switch (num2 == num)
			{
			default:
				num = (short)1948123136;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_5(freqs, thru21, gated22A, gated11B);
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00066DEC File Offset: 0x00064FEC
		protected static Complex[] Calculate_transmissionTerm_proportionalIL(double ratio, Complex[] thru21)
		{
			short num = (short)1334181888;
			num = (short)1459208932;
			short num2 = num;
			num = (short)1305002724;
			switch (num2 == num)
			{
			default:
				num = (short)442761217;
				if (num == 0)
				{
				}
				num = (short)1147994112;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_6(ratio, thru21);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00066E5C File Offset: 0x0006505C
		protected static List<Complex[]> Characterize_Using_Reflect(OnePortCharacterizationArgs args)
		{
			short num = (short)1211301888;
			num = (short)1137794327;
			short num2 = num;
			num = (short)763256087;
			switch (num2 == num)
			{
			default:
				num = (short)691470336;
				if (num == 0)
				{
				}
				num = (short)824770561;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_11(args);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00066ECC File Offset: 0x000650CC
		protected static List<Complex[]> Characterize_UsingOpen(OnePortCharacterizationArgs args)
		{
			short num = (short)660930560;
			num = (short)1782282870;
			short num2 = num;
			num = (short)1134852726;
			switch (num2 == num)
			{
			default:
				num = (short)2035417089;
				if (num == 0)
				{
				}
				num = (short)557449216;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_12(args);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00066F3C File Offset: 0x0006513C
		protected static List<Complex[]> Characterize_UsingShort(OnePortCharacterizationArgs args)
		{
			short num = (short)1587347456;
			num = (short)151069379;
			short num2 = num;
			num = (short)1628840643;
			switch (num2 == num)
			{
			default:
				num = (short)756744193;
				if (num == 0)
				{
				}
				num = (short)1564278784;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_13(args);
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00066FAC File Offset: 0x000651AC
		protected static List<Complex[]> Characterize_UsingOpenShort(OnePortCharacterizationArgs openArgs, OnePortCharacterizationArgs shortArgs)
		{
			short num = (short)765132800;
			num = (short)1097210183;
			short num2 = num;
			num = (short)182524231;
			switch (num2 == num)
			{
			default:
				num = (short)220135424;
				if (num == 0)
				{
				}
				num = (short)1156644865;
				if (num == 0)
				{
				}
				return AFRWorker.smethod_14(openArgs, shortArgs);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0006701C File Offset: 0x0006521C
		public virtual CharacterizationMethod GetCharacterizationMethod()
		{
			short num = (short)1368064000;
			num = (short)1681560015;
			short num2 = num;
			num = (short)356291023;
			switch (num2 == num)
			{
			default:
				num = (short)1603207168;
				if (num == 0)
				{
				}
				num = (short)271122433;
				if (num == 0)
				{
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0006708C File Offset: 0x0006528C
		private double method_14(double double_0, string string_0)
		{
			double num;
			for (;;)
			{
				num = 1.0;
				string a = string_0.ToLower();
				short num2 = (short)1793458177;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 4:
					case 5:
					case 12:
					case 13:
					case 14:
						goto IL_29C;
					case 1:
						if (!(a == "hz"))
						{
							num2 = (short)1859584007;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)629276673;
						if (num2 == 0)
						{
						}
						num = 1.0;
						num2 = (short)1957560324;
						num3 = (int)((IntPtr)num2);
						continue;
					case 2:
						num = 1.0;
						num2 = (short)235143173;
						num3 = (int)((IntPtr)num2);
						continue;
					case 3:
						num2 = (short)321126402;
						num3 = (int)((IntPtr)num2);
						continue;
					case 6:
						if (!(a == "khz"))
						{
							num2 = (short)1877213200;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)462487552;
						num = 1000.0;
						num2 = (short)1055653901;
						num3 = (int)((IntPtr)num2);
						continue;
					case 7:
						goto IL_133;
					case 8:
					{
						if (a == "thz")
						{
							num = 1000000000000.0;
							num2 = (short)361299968;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1474375153;
						short num4 = num2;
						num2 = (short)1338584561;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_133;
						default:
							num2 = (short)719978496;
							if (num2 == 0)
							{
							}
							num2 = (short)882245635;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					case 9:
						num2 = (short)1939210248;
						num3 = (int)((IntPtr)num2);
						continue;
					case 10:
						if (!(a == "mhz"))
						{
							num2 = (short)1687879695;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num = 1000000.0;
						num2 = (short)719388684;
						num3 = (int)((IntPtr)num2);
						continue;
					case 11:
						if (!(a == "ghz"))
						{
							num2 = (short)1186660361;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num = 1000000000.0;
						num2 = (short)331874318;
						num3 = (int)((IntPtr)num2);
						continue;
					case 15:
						num2 = (short)385155083;
						num3 = (int)((IntPtr)num2);
						continue;
					case 16:
						num2 = (short)1210449930;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					break;
					IL_133:
					num2 = (short)1335885830;
					num3 = (int)((IntPtr)num2);
				}
			}
			IL_29C:
			return double_0 * num;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00067338 File Offset: 0x00065538
		public void Characterize()
		{
			short num = (short)1917779968;
			switch (num)
			{
			default:
			{
				num = (short)1377501185;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					CharacterizationMethod characterizationMethod;
					switch (num2)
					{
					case 0:
					case 9:
					case 11:
					case 15:
					case 19:
					case 21:
					case 23:
					case 32:
						break;
					case 1:
						goto IL_554;
					case 2:
						num = (short)1449787412;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.theAFR.UseStdFixturedDut)
						{
							num = (short)1943732248;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A2;
					case 4:
						num = (short)1672085510;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						switch (characterizationMethod)
						{
						case CharacterizationMethod.FixAB_OneThruEquIL:
						case CharacterizationMethod.FixA_OneThruEquIL:
							this.Characterize_OneThru_EqualIL();
							num = (short)1672151063;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixAB_OneThruPrpIL:
						case CharacterizationMethod.FixA_OneThruPrpIL:
							this.Characterize_OneThru_ProportionalIL();
							num = (short)1757347872;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixAB_TwoThruEquIL:
							this.Characterize_TwoThrus_EqualIL();
							num = (short)955187219;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixAB_TwoThruPrpIL:
							this.Characterize_TwoThrus_ProportionalIL();
							num = (short)1883045909;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixAB_RxAB:
							this.Characterize_ReflectsA_ReflectsB();
							num = (short)899350543;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixAB_RxA:
							this.Characterize_ReflectsA_BequalsA();
							num = (short)925499403;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixA_RxA:
							this.Characterize_ReflectsA();
							num = (short)1777598464;
							num2 = (int)((IntPtr)num);
							continue;
						case CharacterizationMethod.FixN_RxN:
							this.Characterize_ReflectsA1B16();
							num = (short)1204027401;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1229848578;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 6:
						if (this.ImpedanceIterationResetData)
						{
							num = (short)1631846430;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_359;
					case 7:
						goto IL_3A2;
					case 8:
						if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)2111504411;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 10:
						goto IL_359;
					case 12:
						num = (short)2134048768;
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)91226129;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 13:
					{
						double[] freq;
						FixtureStandard fixtureStandard;
						double double_;
						string freqUnit;
						double num3;
						if (Math.Abs(this.method_14(freq[0], fixtureStandard.FreqUnit) - this.method_14(double_, freqUnit)) <= num3)
						{
							num = (short)2138701857;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_643;
					}
					case 14:
						num = (short)710344716;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						return;
					case 17:
						num = (short)1164967937;
						if (num == 0)
						{
						}
						num = (short)1014431752;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (this.ImpedanceIterationIsOngoing)
						{
							num = (short)161611780;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18F;
					case 20:
						goto IL_637;
					case 22:
						return;
					case 24:
					{
						FixtureStandard[] stds = this.theAFR.Worker.GetStds(FixtureStandardDataOption.LoadedOrMeasured);
						double[] freq2 = stds[0].Freq;
						int num4 = freq2.Length;
						double double_2 = freq2[num4 - 1];
						double double_ = freq2[0];
						string freqUnit = stds[0].FreqUnit;
						double num3 = 1E-05;
						FixtureStandard[] array = stds;
						int num5 = 0;
						num = (short)2123497498;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						double[] freq;
						FixtureStandard fixtureStandard;
						string freqUnit;
						double num3;
						double double_2;
						int num6;
						if (Math.Abs(this.method_14(freq[num6 - 1], fixtureStandard.FreqUnit) - this.method_14(double_2, freqUnit)) > num3)
						{
							num = (short)1388118045;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5;
						num5++;
						num = (short)575799327;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					case 31:
						num = (short)1535639589;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						this.theAFR.Worker.FineTune();
						num = (short)1079705616;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_12C;
					case 29:
						goto IL_643;
					case 30:
						goto IL_18F;
					case 33:
						num = (short)126353433;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						this.SaveFixturesToTempFiles(null);
						num = (short)1527709724;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						if (!this.ImpedanceIterationIsOngoing)
						{
							num = (short)1704001570;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12C;
					case 36:
					{
						num = (short)1396853954;
						short num7 = num;
						num = (short)566119618;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)775618560;
							if (num == 0)
							{
							}
							if (!this.ImpedanceIterationIsOngoing)
							{
								num = (short)414777358;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						}
						break;
					}
					case 37:
					{
						FixtureStandard[] array;
						int num5;
						if (num5 >= array.Length)
						{
							num = (short)1369243655;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = array[num5];
						double[] freq = fixtureStandard.Freq;
						int num6 = freq.Length;
						num = (short)776994829;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_554;
					}
					this.PrepareFineTuningData();
					this.Characterize_ReplaceS11AS22B();
					this.FixtureLengthRotation(null);
					num = (short)1219100682;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12C:
					num = (short)1041367076;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18F:
					this.ResetExtractedFixturesData();
					characterizationMethod = this.GetCharacterizationMethod();
					num = (short)994443269;
					num2 = (int)((IntPtr)num);
					continue;
					IL_359:
					this.RenormalizePortZ(null);
					num = (short)542900259;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A2:
					num = (short)304021522;
					num2 = (int)((IntPtr)num);
					continue;
					IL_554:
					if (!this.theAFR.NeedReCharacterize)
					{
						num = (short)1107296278;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.theAFR.NeedReCharacterize = false;
						num = (short)727318531;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_637:
				throw new Exception("Can NOT determinate the characterization method.");
				IL_643:
				throw new Exception(string.Format(" Please check the frequency range of Fixture and Fixtured DUT. All standards MUST have same frequency range.", Array.Empty<object>()));
			}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x000679A0 File Offset: 0x00065BA0
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00067A70 File Offset: 0x00065C70
		public static FineTuner FineTunerObject
		{
			get
			{
				short num = (short)1268187137;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_BB;
					case 2:
					{
						num = (short)2040201216;
						num = (short)14598143;
						short num3 = num;
						num = (short)724287487;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_BB;
						default:
							num = (short)719257601;
							if (num == 0)
							{
							}
							num = (short)392953856;
							if (num == 0)
							{
							}
							AFRWorker.fineTuner_0 = new FineTuner();
							num = (short)1981087744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					if (AFRWorker.fineTuner_0 != null)
					{
						break;
					}
					num = (short)396886018;
					num2 = (int)((IntPtr)num);
				}
				IL_BB:
				return AFRWorker.fineTuner_0;
			}
			set
			{
				short num = (short)1319276911;
				short num2 = num;
				num = (short)1102680431;
				switch (num2 == num)
				{
				default:
					num = (short)56819712;
					break;
				case true:
					break;
				}
				num = (short)1424818176;
				if (num == 0)
				{
				}
				num = (short)18808833;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00067ADC File Offset: 0x00065CDC
		public void FineTune()
		{
			short num = (short)2138636288;
			switch (num)
			{
			default:
			{
				num = (short)846004244;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						num = (short)920911882;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.Freqs.Length >= 2)
						{
							num = (short)2131558414;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11B;
					case 2:
						num = (short)1639710720;
						num = (short)7340051;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						num = (short)1687533036;
						short num3 = num;
						num = (short)945665516;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)119406592;
							if (num == 0)
							{
							}
							num = (short)2047934465;
							if (num == 0)
							{
							}
							FixtureNames fixtureNames;
							List<Complex[]> list;
							List<Complex[]> list2;
							List<double> list3;
							this.FillFineTuningNormData(fixtureNames, out list, out list2, out list3);
							bool flag = fixtureNames.IsOnLeftSide();
							bool modeConversionOn = UserSettings.Instance.Tweaks.ModeConversionOn;
							AFRWorker.FineTunerObject.a(list.ToArray(), list2.ToArray(), list3.ToArray(), flag, modeConversionOn, true, false, true);
							this.SaveFineTuningNormData(fixtureNames, list2);
							num = (short)644022289;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
						num = (short)1660289040;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						FixtureNames[] array;
						if (num4 >= array.Length)
						{
							num = (short)1196949513;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames = array[num4];
						num = (short)88277004;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
						return;
					case 8:
						if (this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1410793478;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)135266305;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						return;
					case 10:
					{
						double num5;
						double num6;
						if (Math.Abs(num5 - num6) > 1E-05)
						{
							num = (short)150208533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11B;
					}
					case 11:
					case 13:
						num = (short)1263468549;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)1954152452;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB;
					case 14:
					{
						double num5 = this.Freqs[0];
						double num6 = this.Freqs[1] - num5;
						num = (short)642973711;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						double num5;
						if (Math.Abs(num5 - 0.0) > 1E-05)
						{
							num = (short)283377664;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11B;
					}
					case 16:
						if (this.theAFR.IsCPPFineTuningImplemented)
						{
							num = (short)1977942019;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB;
					case 17:
						goto IL_BB;
					case 18:
					{
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						int num7 = (this is AFRSingleEndedWorker) ? 2 : 4;
						AFRWorker.FineTunerObject.a(num7, this.Freqs.Length);
						FixtureNames[] array = allMeasuringFixturesNames;
						num4 = 0;
						num = (short)270204939;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)1175912455;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1244069896;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						return;
					}
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)1368195074;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_BB:
					num4++;
					num = (short)478412813;
					num2 = (int)((IntPtr)num);
					continue;
					IL_11B:
					this.PrepareFineTuningNormData();
					num = (short)1608056850;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00067E54 File Offset: 0x00066054
		protected virtual void Characterize_OneThru_EqualIL()
		{
			short num = (short)2038168627;
			short num2 = num;
			num = (short)18480179;
			switch (num2 == num)
			{
			default:
				num = (short)168427520;
				break;
			case true:
				break;
			}
			num = (short)1908539393;
			if (num == 0)
			{
			}
			num = (short)2075590656;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00067EC0 File Offset: 0x000660C0
		protected virtual void Characterize_OneThru_ProportionalIL()
		{
			short num = (short)770347920;
			short num2 = num;
			num = (short)462984080;
			switch (num2 == num)
			{
			default:
				num = (short)438960128;
				break;
			case true:
				break;
			}
			num = (short)1526071296;
			if (num == 0)
			{
			}
			num = (short)114294785;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00067F2C File Offset: 0x0006612C
		protected virtual void Characterize_TwoThrus_EqualIL()
		{
			short num = (short)1716295034;
			short num2 = num;
			num = (short)1781699962;
			switch (num2 == num)
			{
			default:
				num = (short)1536753664;
				break;
			case true:
				break;
			}
			num = (short)895942656;
			if (num == 0)
			{
			}
			num = (short)891027457;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00067F98 File Offset: 0x00066198
		protected virtual void Characterize_TwoThrus_ProportionalIL()
		{
			short num = (short)1608842307;
			short num2 = num;
			num = (short)1760754755;
			switch (num2 == num)
			{
			default:
				num = (short)1092354048;
				break;
			case true:
				break;
			}
			num = (short)99352576;
			if (num == 0)
			{
			}
			num = (short)189202433;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00068004 File Offset: 0x00066204
		protected virtual void Characterize_ReflectsA_ReflectsB()
		{
			short num = (short)518968992;
			short num2 = num;
			num = (short)404280992;
			switch (num2 == num)
			{
			default:
				num = (short)943652864;
				break;
			case true:
				break;
			}
			num = (short)1539112960;
			if (num == 0)
			{
			}
			num = (short)223936513;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00068070 File Offset: 0x00066270
		protected virtual void Characterize_ReflectsA_BequalsA()
		{
			short num = (short)878444545;
			if (num == 0)
			{
			}
			num = (short)2083389440;
			num = (short)22421037;
			short num2 = num;
			num = (short)585768493;
			switch (num2 == num)
			{
			default:
				num = (short)239534080;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000680DC File Offset: 0x000662DC
		protected virtual void Characterize_ReflectsA()
		{
			short num = (short)789643265;
			if (num == 0)
			{
			}
			num = (short)666828800;
			num = (short)356270833;
			short num2 = num;
			num = (short)1914520305;
			switch (num2 == num)
			{
			default:
				num = (short)964689920;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00068148 File Offset: 0x00066348
		protected virtual void Characterize_ReflectsA1B16()
		{
			short num = (short)472121345;
			if (num == 0)
			{
			}
			num = (short)1010630656;
			num = (short)896480859;
			short num2 = num;
			num = (short)1209742939;
			switch (num2 == num)
			{
			default:
				num = (short)541261824;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000681B4 File Offset: 0x000663B4
		protected virtual void PrepareFineTuningData()
		{
			short num = (short)199491585;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1599078400;
				switch (num2)
				{
				case 0:
				{
					bool isFineTuningEnabled = UserSettings.Instance.Tweaks.IsFineTuningEnabled;
					num = (short)571277314;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					return;
				}
				for (;;)
				{
					num = (short)86179841;
					if (num != 0)
					{
					}
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)662119769;
						short num3 = num;
						num = (short)142091609;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					return;
				}
				IL_6C:
				num = (short)2028994560;
				if (num == 0)
				{
				}
				num = (short)2139160576;
				num2 = (int)((IntPtr)num);
				continue;
				goto IL_6C;
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00068290 File Offset: 0x00066490
		protected virtual void PrepareFineTuningNormData()
		{
			short num = (short)2129002497;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_AE:
				num = (short)167313408;
				switch (num2)
				{
				case 0:
				{
					bool isFineTuningEnabled = UserSettings.Instance.Tweaks.IsFineTuningEnabled;
					num = (short)1903951874;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					return;
				}
				while (this.theAFR.GatingOnDutMeasurement)
				{
					num = (short)732291818;
					short num3 = num;
					num = (short)1986716394;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)1511784449;
					if (num == 0)
					{
					}
					num = (short)1403846656;
					if (num == 0)
					{
					}
					num = (short)1429602304;
					num2 = (int)((IntPtr)num);
					goto IL_AE;
				}
				break;
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0006836C File Offset: 0x0006656C
		protected virtual void FillFineTuningNormData(FixtureNames fixtureName, out List<Complex[]> fixtureDataNoDC, out List<Complex[]> fixDutFixtureDataNoDC, out List<double> freqDataNoDC)
		{
			for (;;)
			{
				fixtureDataNoDC = new List<Complex[]>();
				fixDutFixtureDataNoDC = new List<Complex[]>();
				freqDataNoDC = new List<double>();
				short num = (short)983040001;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						bool isFineTuningEnabled = UserSettings.Instance.Tweaks.IsFineTuningEnabled;
						num = (short)841809922;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)1620810351;
						short num3 = num;
						num = (short)1244961391;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)166068225;
							if (num == 0)
							{
							}
							num = (short)401014784;
							if (num == 0)
							{
							}
							if (this.theAFR.GatingOnDutMeasurement)
							{
								num = (short)1076887552;
								num = (short)1699938304;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						}
						break;
					}
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00068458 File Offset: 0x00066658
		protected virtual void SaveFineTuningNormData(FixtureNames fixtureName, List<Complex[]> fixDutFixtureDataNoDC)
		{
			short num = (short)588644353;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_AE:
				num = (short)1976434688;
				switch (num2)
				{
				case 0:
				{
					bool isFineTuningEnabled = UserSettings.Instance.Tweaks.IsFineTuningEnabled;
					num = (short)1050083330;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					return;
				}
				while (this.theAFR.GatingOnDutMeasurement)
				{
					num = (short)374098111;
					short num3 = num;
					num = (short)1290160319;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)1154809856;
					if (num == 0)
					{
					}
					num = (short)1278803969;
					if (num == 0)
					{
					}
					num = (short)1089142784;
					num2 = (int)((IntPtr)num);
					goto IL_AE;
				}
				break;
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00068534 File Offset: 0x00066734
		protected virtual void Characterize_ReplaceS11AS22B()
		{
			short num = (short)1956175996;
			short num2 = num;
			num = (short)86892668;
			switch (num2 == num)
			{
			default:
				num = (short)1470038016;
				break;
			case true:
				break;
			}
			num = (short)1783889921;
			if (num == 0)
			{
			}
			num = (short)132579328;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000685A0 File Offset: 0x000667A0
		protected virtual void Characterize_OneThru_EqualIL_RecalcAfterPortZTransformed()
		{
			short num = (short)18723497;
			short num2 = num;
			num = (short)458142377;
			switch (num2 == num)
			{
			default:
				num = (short)433061888;
				break;
			case true:
				break;
			}
			num = (short)1136918529;
			if (num == 0)
			{
			}
			num = (short)204472320;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0006860C File Offset: 0x0006680C
		public virtual ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
		{
			short num = (short)1654181437;
			short num2 = num;
			num = (short)936758845;
			switch (num2 == num)
			{
			default:
				num = (short)786432000;
				break;
			case true:
				break;
			}
			num = (short)1113915393;
			if (num == 0)
			{
			}
			num = (short)334299136;
			if (num == 0)
			{
			}
			throw new NotImplementedException("Concrete AFR worker need implement Get_ImpedanceProfile_MeasuredStd().");
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00068680 File Offset: 0x00066880
		public virtual ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
		{
			short num = (short)313748574;
			short num2 = num;
			num = (short)408054878;
			switch (num2 == num)
			{
			default:
				num = (short)1535180800;
				break;
			case true:
				break;
			}
			num = (short)1924071425;
			if (num == 0)
			{
			}
			num = (short)949616640;
			if (num == 0)
			{
			}
			throw new NotImplementedException("Concrete AFR worker need implement Get_ImpedanceProfile_MeasuredFixtureDut().");
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000686F4 File Offset: 0x000668F4
		public virtual ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd = false)
		{
			short num = (short)1999902324;
			short num2 = num;
			num = (short)947263092;
			switch (num2 == num)
			{
			default:
				num = (short)475267072;
				break;
			case true:
				break;
			}
			num = (short)335937537;
			if (num == 0)
			{
			}
			num = (short)731316224;
			if (num == 0)
			{
			}
			throw new NotImplementedException("Concrete AFR worker need implement Get_ImpedanceProfile_ExtractedFixture().");
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00068768 File Offset: 0x00066968
		protected void InitializeSystemZ0()
		{
			short num = (short)2126184448;
			switch (num)
			{
			}
			double num2;
			for (;;)
			{
				num2 = 50.0;
				num = (short)41484307;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)2040266093;
					short num4 = num;
					num = (short)1488452973;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					num = (short)2114846720;
					num = (short)1166213120;
					if (num == 0)
					{
					}
					FixtureStandard[] stds2;
					switch (num3)
					{
					case 0:
					{
						FixtureStandard[] stds;
						if (stds.Length != 0)
						{
							num = (short)1137967109;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					}
					case 1:
						if (!this.HaveAllStdsLoadedOrMeasured())
						{
							num = (short)1162543112;
							num3 = (int)((IntPtr)num);
							continue;
						}
						stds2 = this.GetStds(FixtureStandardDataOption.Loaded);
						num = (short)1967783938;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						if (stds2 != null)
						{
							num = (short)1956249604;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
					{
						int num5;
						if (num2 != stds2[num5].GetLoadedSystemZ0())
						{
							num = (short)668794893;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num5++;
						num = (short)2045247498;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)822542337;
						if (num == 0)
						{
						}
						num = (short)1683292178;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						return;
					case 6:
						goto IL_2B7;
					case 7:
						return;
					case 8:
						return;
					case 9:
						num2 = this.theAFR.thePna.SystemZ0;
						num = (short)877985798;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
					case 17:
						num = (short)993722384;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (num2 <= 0.0)
						{
							num = (short)1185546247;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 1;
						num = (short)2014445585;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						return;
					case 13:
						return;
					case 14:
						goto IL_341;
					case 15:
					{
						FixtureStandard[] stds;
						if (stds != null)
						{
							num = (short)756875284;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					}
					case 16:
					{
						int num5;
						if (num5 >= stds2.Length)
						{
							num = (short)1514209294;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1883766787;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						if (stds2.Length == 0)
						{
							num = (short)865665036;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard[] stds = this.GetStds(FixtureStandardDataOption.Measured);
						num = (short)1712914447;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (this.theAFR.thePna != null)
						{
							num = (short)1514078217;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B7;
					case 20:
						num = (short)1605369856;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1F7:
					num2 = stds2[0].GetLoadedSystemZ0();
					num = (short)1145569291;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2B7:
					this.theAFR.SystemZ0 = num2;
					num = (short)1535115265;
					num3 = (int)((IntPtr)num);
				}
			}
			return;
			IL_341:
			this.theAFR.SystemZ0 = num2;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00068AC4 File Offset: 0x00066CC4
		public void InitializePortZ()
		{
			short num = (short)1272119296;
			switch (num)
			{
			default:
				num = (short)342228993;
				if (num != 0)
				{
				}
				for (;;)
				{
					this.InitializeSystemZ0();
					double num2 = this.theAFR.SystemZ0;
					num = (short)1197604871;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						int num5;
						int count;
						double zse;
						double zdiff;
						double zcomn;
						switch (num3)
						{
						case 0:
						{
							num = (short)890316010;
							short num4 = num;
							num = (short)1157965034;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_13B;
							case 1:
								goto IL_1FC;
							}
							goto Block_5;
						}
						case 1:
						case 3:
							goto IL_13B;
						case 2:
							num2 = this.theAFR.SpecifiedZ0;
							num = (short)881328134;
							num3 = (int)((IntPtr)num);
							continue;
						case 4:
							if (this.theAFR.IsBandLimitedDevice)
							{
								num = (short)2008612864;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20E;
						case 5:
							num = (short)1983512580;
							num3 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_BA;
						case 7:
							if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
							{
								num = (short)2001076226;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_BA;
						case 8:
						{
							if (num5 >= count)
							{
								num = (short)296288261;
								num3 = (int)((IntPtr)num);
								continue;
							}
							CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[num5];
							calculatedFixtureCharacteristics.ZSe = zse;
							calculatedFixtureCharacteristics.ZDiff = zdiff;
							calculatedFixtureCharacteristics.Zcomn = zcomn;
							num5++;
							num = (short)43581441;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_BA:
						zse = num2;
						zdiff = num2 * 2.0;
						zcomn = num2 / 2.0;
						count = this.theAFR.CalculatedFixtureChars.Count;
						num5 = 0;
						num = (short)151388163;
						num3 = (int)((IntPtr)num);
						continue;
						IL_13B:
						num = (short)281739272;
						num3 = (int)((IntPtr)num);
					}
				}
				Block_5:
				num = (short)272171008;
				IL_1FC:
				num = (short)539295744;
				if (num == 0)
				{
				}
				return;
				IL_20E:
				this.Do_InitializePortZ();
				return;
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00068CE8 File Offset: 0x00066EE8
		protected virtual void Do_InitializePortZ()
		{
			short num = (short)186125927;
			short num2 = num;
			num = (short)1186926183;
			switch (num2 == num)
			{
			default:
				num = (short)617873408;
				break;
			case true:
				break;
			}
			num = (short)69337089;
			if (num == 0)
			{
			}
			num = (short)154271744;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00068D54 File Offset: 0x00066F54
		public ImpedanceProfile Transform2Impedance(double[] freqsMHz, Complex[] reflect, Complex[] thru)
		{
			short num = (short)1894583837;
			short num2 = num;
			num = (short)1296633373;
			switch (num2 == num)
			{
			default:
				num = (short)532742144;
				break;
			case true:
				break;
			}
			num = (short)459603969;
			if (num == 0)
			{
			}
			num = (short)1110245376;
			if (num == 0)
			{
			}
			return this.method_15(freqsMHz, reflect, thru);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00068DC8 File Offset: 0x00066FC8
		public ImpedanceProfile Transform2Impedance(double[] freqsMHz, Complex[] reflect, Complex[] thru, double refZ)
		{
			short num = (short)1968136851;
			short num2 = num;
			num = (short)1293836947;
			switch (num2 == num)
			{
			default:
				num = (short)1620574208;
				break;
			case true:
				break;
			}
			num = (short)1923809281;
			if (num == 0)
			{
			}
			num = (short)1961492480;
			if (num == 0)
			{
			}
			return this.method_16(freqsMHz, reflect, thru, refZ);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00068E3C File Offset: 0x0006703C
		protected virtual void RenormalizePortZ(object object_0 = null)
		{
			short num = (short)1937771086;
			short num2 = num;
			num = (short)1461258830;
			switch (num2 == num)
			{
			default:
				num = (short)1854930944;
				break;
			case true:
				break;
			}
			num = (short)1628045312;
			if (num == 0)
			{
			}
			num = (short)1882259457;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00068EA8 File Offset: 0x000670A8
		private static double smethod_0(double double_0, double double_1, double[] double_2, Complex[] complex_0, GateTransformModeOption gateTransformModeOption_0)
		{
			short num = (short)521142272;
			switch (num)
			{
			}
			double num3;
			double num4;
			int num6;
			int num5;
			double num8;
			double[] array3;
			for (;;)
			{
				TimeDomain timeDomain = new TimeDomain();
				timeDomain.SetFrequencies(double_2);
				num = (short)1445855254;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					double num7;
					int num10;
					int num11;
					double[] array;
					double[] array2;
					switch (num2)
					{
					case 0:
						if (num3 < num4)
						{
							num = (short)258473994;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B9;
					case 1:
						timeDomain.TransformMode = TimeDomainTransformMode.BandPass;
						num = (short)97976336;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num5 = num6;
						num = (short)1718812690;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 15:
						num = (short)1016463377;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num3 = num7 / 2.0;
						num5 = 0;
						num6 = 0;
						num = (short)635633673;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (num3 > num8)
						{
							num = (short)29097991;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B9;
					case 6:
						goto IL_153;
					case 7:
					{
						num = (short)124837122;
						short num9 = num;
						num = (short)1279843586;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_142;
						default:
							num = (short)293601280;
							if (num == 0)
							{
							}
							num = (short)989331456;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						if (num6 >= num10)
						{
							num = (short)992739341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)36306965;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					case 19:
						num = (short)364576776;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_3D1;
					case 11:
						goto IL_3F4;
					case 12:
						num5 = num6 + 1;
						num = (short)1110179860;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					case 18:
					case 20:
						goto IL_3FF;
					case 14:
						if (num3 == num4)
						{
							num = (short)331546636;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)54460421;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_142;
					case 17:
						if (num11 >= num10)
						{
							num = (short)1800601604;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num7 += array[num11] * array[num11];
						array2[num11] = num7;
						num11++;
						num = (short)1543438339;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (num6 == num10 - 1)
						{
							num = (short)1644167179;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num8 = array2[num6];
						num4 = array2[num6 + 1];
						num = (short)1832976407;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						num = (short)1513619456;
						if (gateTransformModeOption_0 == GateTransformModeOption.Bandpass)
						{
							num = (short)184614913;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeDomain.TransformMode = TimeDomainTransformMode.LowPass_Impulse;
						num = (short)770310150;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (num3 == num8)
						{
							num = (short)1061093378;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1996554254;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_153:
					timeDomain.StartTime = double_0;
					timeDomain.StopTime = double_1;
					Tuple<double, double>[] tdata = timeDomain.FD2TD(double_2, complex_0, TimeDomainWindowType.Exponential);
					array3 = tdata.ToItem1Array();
					array = tdata.ToItem2Array();
					num10 = array3.Length;
					array2 = new double[num10];
					num7 = 0.0;
					num11 = 0;
					num = (short)1411383311;
					num2 = (int)((IntPtr)num);
					continue;
					IL_142:
					num = (short)1632501761;
					if (num == 0)
					{
						goto IL_153;
					}
					goto IL_153;
					IL_2B9:
					num6++;
					num = (short)49479699;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_3D1:
			double num12 = array3[num6];
			double num13 = array3[num6 + 1];
			return (num3 - num8) / (num8 + num4) * (num12 - num13) + num12;
			IL_3F4:
			throw new Exception("Can not find gate center");
			IL_3FF:
			return array3[num5];
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000692B8 File Offset: 0x000674B8
		private static Complex[] smethod_1(double double_0, double double_1, double[] double_2, Complex[] complex_0, GateTypeOption gateTypeOption_0, GateTransformModeOption gateTransformModeOption_0)
		{
			bt bt;
			for (;;)
			{
				bt = new bt();
				bt.j(gateTypeOption_0);
				bt.j(gateTransformModeOption_0);
				bt.j(GateShapeOption.Normal);
				short num = (short)701890564;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1700331521;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						try
						{
							bt.j((GateShapeOption)UserSettings.Instance.Tweaks.ManualWindowCoefIndex);
							goto IL_159;
						}
						catch
						{
							goto IL_159;
						}
						goto IL_81;
					case 1:
					case 5:
						goto IL_16F;
					case 2:
						goto IL_81;
					case 3:
					{
						if (TimeDomain.TDWinBeta == null)
						{
							bt.j(-1f);
							num = (short)847118341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1647910807;
						short num3 = num;
						num = (short)2119770007;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_16F;
						default:
							num = (short)1316159488;
							if (num == 0)
							{
							}
							num = (short)1064108034;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						if (UserSettings.Instance.Tweaks.ManualWindowCoefOn)
						{
							num = (short)205324288;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_159;
					}
					break;
					IL_81:
					bt.j(TimeDomain.TDWinBeta.Value);
					num = (short)1604648960;
					num = (short)2041118721;
					num2 = (int)((IntPtr)num);
					continue;
					IL_159:
					num = (short)1280507907;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_16F:
			bt.m(double_0 * 1E-09);
			bt.l(double_1 * 1E-09);
			bt.k(double_2[0] * 1000000.0);
			bt.j(double_2[double_2.Length - 1] * 1000000.0);
			bt.j(double_2.Length);
			return bt.l(complex_0);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000694A0 File Offset: 0x000676A0
		private static Complex[] smethod_2(double double_0, double double_1, GateTypeOption gateTypeOption_0, double[] double_2, Complex[] complex_0, Complex[] complex_1)
		{
			TimeDomainGating timeDomainGating;
			for (;;)
			{
				timeDomainGating = new TimeDomainGating();
				short num = (short)169803782;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 7:
						goto IL_176;
					case 1:
						if (gateTypeOption_0 == GateTypeOption.Notch)
						{
							num = (short)2084306949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						timeDomainGating.GateType = GateTypeOption.Bandpass;
						num = (short)687144967;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 4:
						timeDomainGating.GateStart = double_0;
						timeDomainGating.GateStop = double_1;
						timeDomainGating.TransformMode = GateTransformModeOption.Lowpass;
						timeDomainGating.DCValueMethod = DCExtrapolateMethod.PLTS;
						num = (short)1526792193;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1225654272;
						timeDomainGating.AutoSetupTimeSpanUsingOpenOrShort(double_2, complex_0);
						goto IL_81;
					case 5:
						timeDomainGating.GateType = GateTypeOption.Notch;
						num = (short)1847590912;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						num = (short)551598013;
						short num3 = num;
						num = (short)999929789;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_81;
						default:
							num = (short)1512833024;
							if (num == 0)
							{
							}
							if (complex_1 == null)
							{
								num = (short)1022623747;
								num2 = (int)((IntPtr)num);
								continue;
							}
							timeDomainGating.AutoSetupTimeSpanUsingThru(double_2, complex_1);
							num = (short)1140064260;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_81:
					num = (short)1988427777;
					if (num == 0)
					{
					}
					num = (short)543293442;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_176:
			return timeDomainGating.Gate(double_2, complex_0);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0006962C File Offset: 0x0006782C
		private static Complex[] smethod_3(Complex[] complex_0, Complex[] complex_1, Complex[] complex_2)
		{
			Complex[] array;
			short num3;
			for (;;)
			{
				int num = complex_0.Length;
				array = new Complex[num];
				int num2 = 0;
				num3 = (short)771162114;
				int num4 = (int)((IntPtr)num3);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_F1;
					case 1:
					{
						if (num2 < num)
						{
							array[num2] = (complex_0[num2] - complex_1[num2]) / complex_2[num2];
							num2++;
							num3 = (short)1509818371;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						num3 = (short)44419696;
						short num5 = num3;
						num3 = (short)1620691568;
						switch ((num5 == num3) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C;
						default:
							num3 = (short)959381504;
							if (num3 == 0)
							{
							}
							num3 = (short)1419575296;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						break;
					}
					case 2:
						goto IL_1C;
					case 3:
						goto IL_06;
					}
					break;
					IL_06:
					num3 = (short)984350721;
					num4 = (int)((IntPtr)num3);
					continue;
					IL_1C:
					num3 = (short)1420623872;
					goto IL_06;
				}
			}
			IL_F1:
			num3 = (short)202768385;
			if (num3 == 0)
			{
			}
			return array;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0006973C File Offset: 0x0006793C
		private static Complex[] smethod_4(Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, Complex[] complex_4)
		{
			short num = (short)1364000769;
			if (num != 0)
			{
			}
			Complex[] array;
			for (;;)
			{
				int num2 = complex_0.Length;
				array = new Complex[num2];
				int num3 = 0;
				num = (short)2120024064;
				num = (short)1537736706;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						return array;
					case 1:
					{
						if (num3 < num2)
						{
							array[num3] = (complex_0[num3] - complex_1[num3]) / complex_2[num3] * (complex_3[num3] / complex_4[num3]);
							num3++;
							num = (short)495648771;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)832912444;
						short num5 = num;
						num = (short)1263746108;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_19;
						default:
							num = (short)2101542912;
							if (num == 0)
							{
							}
							num = (short)376504320;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					case 3:
						goto IL_19;
					}
					break;
					IL_19:
					num = (short)1026293761;
					num4 = (int)((IntPtr)num);
				}
			}
			return array;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00069868 File Offset: 0x00067A68
		private static Complex[] smethod_5(double[] double_0, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2)
		{
			short num = (short)1802502144;
			switch (num)
			{
			}
			Complex[] array2;
			for (;;)
			{
				int num2 = complex_0.Length;
				Complex[] array = new Complex[num2];
				int num3 = 0;
				num = (short)525795334;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						num = (short)190840833;
						if (num == 0)
						{
						}
						num = (short)679739392;
						num = (short)1797461021;
						short num5 = num;
						num = (short)1014436893;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1417347072;
							if (num != 0)
							{
								goto IL_11B;
							}
							goto IL_11B;
						}
						break;
					}
					case 1:
					case 6:
						num = (short)2131755015;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
						return array2;
					case 3:
						goto IL_11B;
					case 4:
					{
						Complex[] array3 = c1.a(double_0, array);
						array2 = new Complex[num2];
						int num6 = 0;
						num = (short)1128792064;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						Complex[] array3;
						int num6;
						if (num6 >= array3.Length)
						{
							num = (short)500367362;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array2[num6] = array3[num6];
						num6++;
						num = (short)144834563;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						if (num3 >= num2)
						{
							num = (short)1027997700;
							num4 = (int)((IntPtr)num);
							continue;
						}
						Complex complex = complex_0[num3] * (1 - complex_1[num3] * complex_2[num3]);
						array[num3] = complex;
						num3++;
						num = (short)1445986305;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_11B:
					num = (short)1772683269;
					num4 = (int)((IntPtr)num);
				}
			}
			return array2;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00069A4C File Offset: 0x00067C4C
		private static Complex[] smethod_6(double double_0, Complex[] complex_0)
		{
			short num = (short)1892220928;
			switch (num)
			{
			}
			Complex[] array;
			for (;;)
			{
				int num2 = complex_0.Length;
				array = new Complex[num2];
				List<Tuple<double, double>> list = c1.a(complex_0);
				int num3 = 0;
				num = (short)101646338;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)73671953;
					short num5 = num;
					num = (short)114107665;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_41;
					default:
						goto IL_41;
					}
					IL_21:
					num = (short)1859452928;
					num = (short)718405632;
					num4 = (int)((IntPtr)num);
					continue;
					IL_41:
					num = (short)1233518592;
					if (num == 0)
					{
					}
					num = (short)1011286017;
					if (num == 0)
					{
					}
					switch (num4)
					{
					case 0:
						return array;
					case 1:
						if (num3 < num2)
						{
							double magnitude = Math.Pow(list[num3].Item1, double_0);
							double phase = double_0 * list[num3].Item2;
							array[num3] = Complex.FromPolarCoordinates(magnitude, phase);
							num3++;
							num = (short)2117468163;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 2:
					case 3:
						num = (short)134414337;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return array;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00069B9C File Offset: 0x00067D9C
		public virtual bool IsLargeGatingSpanApplicable()
		{
			short num = (short)1802633222;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.GetCharacterizationMethod() == CharacterizationMethod.FixAB_TwoThruEquIL)
					{
						return true;
					}
					num = (short)813367859;
					short num3 = num;
					num = (short)97255987;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B4;
					default:
						num = (short)1594359808;
						if (num == 0)
						{
						}
						num = (short)2134638593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					goto IL_164;
				case 2:
					num = (short)1844445191;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_B4;
				case 4:
					num = (short)539426816;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.GetCharacterizationMethod() != CharacterizationMethod.FixAB_OneThruEquIL)
					{
						num = (short)1227620354;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				case 6:
					num = (short)1014628353;
					if (num == 0)
					{
					}
					break;
				case 7:
					if (this.GetCharacterizationMethod() != CharacterizationMethod.FixAB_OneThruPrpIL)
					{
						num = (short)1602224132;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				num = (short)92274688;
				if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
				{
					num = (short)345309187;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
				IL_B4:
				num = (short)284033029;
				num2 = (int)((IntPtr)num);
			}
			IL_164:
			return this.GetCharacterizationMethod() == CharacterizationMethod.FixAB_TwoThruPrpIL;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00069D1C File Offset: 0x00067F1C
		private static void smethod_7(int[] int_1, double[] double_0, out double double_1, out double double_2)
		{
			short num = (short)505806848;
			switch (num)
			{
			}
			int num2;
			double num3;
			double num4;
			double num5;
			double num6;
			for (;;)
			{
				num2 = int_1.Length;
				num3 = 0.0;
				num4 = 0.0;
				num5 = 0.0;
				num6 = 0.0;
				int num7 = 0;
				num = (short)1061552129;
				if (num != 0)
				{
				}
				num = (short)962854914;
				int num8 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)394416243;
					short num9 = num;
					num = (short)1545818227;
					switch ((num9 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_58;
					default:
						goto IL_58;
					}
					IL_38:
					num = (short)2110128128;
					num = (short)1177747456;
					num8 = (int)((IntPtr)num);
					continue;
					IL_58:
					num = (short)1778974720;
					if (num == 0)
					{
					}
					switch (num8)
					{
					case 0:
						goto IL_160;
					case 1:
						if (num7 < num2)
						{
							num3 += (double)int_1[num7];
							num4 += double_0[num7];
							num5 += (double)int_1[num7] * double_0[num7];
							num6 += (double)(int_1[num7] * int_1[num7]);
							num7++;
							num = (short)468582403;
							num8 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					case 2:
					case 3:
						num = (short)1239285761;
						num8 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_160:
			double num10 = (double)num2 * num6 - num3 * num3;
			double_1 = ((double)num2 * num5 - num3 * num4) / num10;
			double_2 = (num4 * num6 - num3 * num5) / num10;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00069EB0 File Offset: 0x000680B0
		private static void smethod_8(Complex[] complex_0)
		{
			short num = (short)809828352;
			switch (num)
			{
			default:
			{
				num = (short)1262026753;
				if (num == 0)
				{
				}
				num = (short)2098921492;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						int num5;
						if (num3 + num4 > num5)
						{
							num = (short)1673003016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)356122634;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						int[] int_;
						double[] array;
						double num6;
						double num7;
						AFRWorker.smethod_7(int_, array, out num6, out num7);
						double[] array2;
						double num8;
						double num9;
						AFRWorker.smethod_7(int_, array2, out num8, out num9);
						int num10 = 0;
						num = (short)1801912323;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						num = (short)1517747138;
						short num11 = num;
						num = (short)839449538;
						switch ((num11 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)1111883776;
							if (num == 0)
							{
							}
							num = (short)543424531;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
					case 6:
						num = (short)1824260105;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						double[] array2;
						c1.b(array2);
						int num3;
						int num4;
						int num5;
						int num12 = num5 - num3 - num4;
						int num13 = 0;
						num = (short)229900293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 18:
						num = (short)1174405131;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						return;
					case 8:
						return;
					case 9:
					{
						int num4;
						int num10;
						if (num10 >= num4)
						{
							num = (short)1253769233;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3;
						double num14 = (double)(num3 + num10);
						double num6;
						double num7;
						double magnitude = num6 * num14 + num7;
						double num8;
						double num9;
						double phase = num8 * num14 + num9;
						int num5;
						complex_0[num5 - num4 + num10] = Complex.FromPolarCoordinates(magnitude, phase);
						num10++;
						num = (short)547618822;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						int num3;
						if (num3 >= 2)
						{
							num = (short)1549467669;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 11:
					{
						int num3;
						int num13;
						if (num13 >= num3)
						{
							num = (short)828243969;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array;
						int num12;
						array[num13] = complex_0[num12 + num13].Magnitude;
						double[] array2;
						array2[num13] = array2[num12 + num13];
						num13++;
						num = (short)1361838098;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						int num5;
						int num15;
						if (num15 >= num5)
						{
							num = (short)785580036;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] array2;
						array2[num15] = complex_0[num15].Phase;
						num15++;
						num = (short)487653392;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						return;
					case 14:
					{
						int num4;
						if (num4 <= 0)
						{
							num = (short)1153171469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3;
						int[] int_ = Enumerable.Range(0, num3).ToArray<int>();
						double[] array = new double[num3];
						int num5;
						double[] array2 = new double[num5];
						int num15 = 0;
						num = (short)1491730447;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					case 16:
						num = (short)511508492;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						return;
					case 19:
					{
						num = (short)56426496;
						if (complex_0.Length < 2)
						{
							num = (short)1862074375;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = complex_0.Length;
						int num3 = (int)(0.003 * (double)num5);
						int num4 = (int)(0.0015 * (double)num5);
						num = (short)1032060928;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						num = (short)559415310;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (complex_0 == null)
					{
						return;
					}
					num = (short)1059127298;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0006A298 File Offset: 0x00068498
		protected static Tuple<Complex[], Complex[]> Characterize_S11AS22B(double[] freqs, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, double fixAGate, double fixBGate, bool correctMatch, bool isBandLimitedDevice, GateTransformModeOption transMode, CharacterizeUsingThruArgs args = null)
		{
			short num = (short)692125696;
			switch (num)
			{
			}
			Complex[] array8;
			Complex[] array7;
			for (;;)
			{
				double[] array = freqs;
				Complex[] array2 = complex_0;
				Complex[] array3 = complex_1;
				Complex[] array4 = complex_2;
				Complex[] array5 = complex_3;
				bool flag = false;
				num = (short)1851523089;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					bool flag2;
					double gateStartNs;
					double gateStartNs2;
					switch (num2)
					{
					case 0:
					{
						Tuple<double, double>[] array6;
						double num4;
						if (Math.Abs(array6[num3].Item2) > num4)
						{
							num = (short)2045837340;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_49A;
					}
					case 1:
						goto IL_BF1;
					case 2:
						try
						{
							num = (short)1159528451;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									num = (short)1560535795;
									short num5 = num;
									num = (short)1116398323;
									switch ((num5 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_BEC;
									default:
										num = (short)2145189888;
										if (num == 0)
										{
										}
										flag2 = true;
										num = (short)41222146;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 1:
									goto IL_BEC;
								case 2:
									goto IL_B65;
								}
								if (UserSettings.Instance.Tweaks.TwoPortsCharacterization.GateAlgorithm == GatingAlgorithm.plts)
								{
									num = (short)1211039744;
									num2 = (int)((IntPtr)num);
									continue;
								}
								IL_B65:
								num = (short)1693122561;
								num2 = (int)((IntPtr)num);
							}
							IL_BEC:
							goto IL_C41;
						}
						catch
						{
							goto IL_C41;
						}
						goto IL_BF1;
						IL_C41:
						num = (short)2107965461;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (args.IsLargeGatingSpanOnly)
						{
							num = (short)2122580004;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E1;
					case 4:
						args.IsLargeGatingSpanOnly = false;
						num = (short)1742143556;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)1896415232;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (args != null)
						{
							num = (short)1457848347;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					case 7:
						if (correctMatch)
						{
							num = (short)1896480823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array7 = co.a<Complex>(array8);
						num = (short)1980366899;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						Tuple<double, double>[] array6;
						double num6 = Math.Abs(array6[num3].Item2);
						num = (short)1641938955;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						array8 = c1.a(freqs, array8, array);
						array7 = c1.a(freqs, array7, array);
						num = (short)633077830;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1991835651;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_8DA;
					case 12:
						if (args.IsReflectionExtractionV2)
						{
							num = (short)1090453528;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E6;
					case 13:
						goto IL_90C;
					case 14:
						if (args != null)
						{
							num = (short)983171149;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_623;
					case 15:
					{
						double num4;
						double num6;
						if (num4 / num6 < 0.003)
						{
							num = (short)1295843332;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					}
					case 16:
						num = (short)1823014938;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (AFRWorker.NeedInterpolation(freqs, isBandLimitedDevice))
						{
							num = (short)1161887819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_44A;
					case 18:
						if (args != null)
						{
							num = (short)1182990396;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E6;
					case 19:
						if (flag)
						{
							num = (short)1507917833;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C7E;
					case 20:
					case 56:
					case 74:
						goto IL_1E6;
					case 21:
						if (isBandLimitedDevice)
						{
							num = (short)1147928605;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_90C;
					case 22:
					{
						Tuple<double, double>[] array6;
						double num6;
						if (Math.Abs(array6[num3].Item2) > num6)
						{
							num = (short)241369096;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8DA;
					}
					case 23:
						goto IL_3DF;
					case 24:
						num = (short)1248264245;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)947322880;
						array8 = AFRWorker.Gating_PLTS(fixAGate * 2.0, double.MaxValue, GateTypeOption.Notch, freqs, complex_0, complex_2);
						num = (short)1786314785;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (args.IsLargeGatingSpanCompensation)
						{
							num = (short)341442624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4D7;
					case 27:
						num = (short)214368321;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						Tuple<double, double>[] array6;
						double num4 = Math.Abs(array6[num3].Item2);
						num = (short)740425762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						flag2 = false;
						num = (short)1257242637;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						array7 = AFRWorker.Gating_PLTS(fixBGate * 2.0, double.MaxValue, GateTypeOption.Notch, freqs, complex_3, complex_1);
						num = (short)1758265418;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						num = (short)1144193038;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						goto IL_4D7;
					case 33:
						if (correctMatch)
						{
							num = (short)1546649630;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array7 = co.a<Complex>(array8);
						num = (short)899285012;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						goto IL_49A;
					case 35:
						goto IL_688;
					case 36:
						num = (short)1193476097;
						if (num == 0)
						{
						}
						num = (short)1213071427;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						if (args.IsLargeGatingSpanOnly)
						{
							num = (short)540868662;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3DF;
					case 38:
						if (args != null)
						{
							num = (short)1089273895;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4D7;
					case 39:
						num = (short)1924464697;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
					case 69:
						num = (short)2057568308;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						gateStartNs = -1.0 / (freqs[1] - freqs[0]) * 500.0;
						num = (short)37224510;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						if (args.IsFixturedDUT)
						{
							num = (short)268632109;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_688;
					case 43:
						num = (short)53936201;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						goto IL_623;
					case 45:
						num = (short)183107585;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
						if (isBandLimitedDevice)
						{
							num = (short)212467743;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_623;
					case 47:
						if (flag2)
						{
							num = (short)165871641;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)949944366;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						num = (short)1843920938;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						AFRWorker.smethod_8(array7);
						num = (short)1110835250;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
					case 51:
						goto IL_2E1;
					case 52:
					{
						Tuple<double, double>[] array6;
						if (num3 >= array6.Length)
						{
							num = (short)1437663308;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1194655766;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
						if (!args.IsLargeGatingSpanOnly)
						{
							num = (short)489947184;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E6;
					case 54:
						gateStartNs2 = -1.0 / (freqs[1] - freqs[0]) * 500.0;
						num = (short)1609760791;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
						gateStartNs2 = -fixBGate * 2.0;
						num = (short)1800011839;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
						if (args.IsLargeGatingSpanOnly)
						{
							num = (short)1963130896;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4D7;
					case 58:
					{
						Tuple<double, double>[] array6;
						if (array6[num3].Item1 < -fixAGate * 2.0)
						{
							num = (short)690290693;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_49A;
					}
					case 59:
						goto IL_44A;
					case 60:
						num = (short)1120927756;
						num2 = (int)((IntPtr)num);
						continue;
					case 61:
						if (args != null)
						{
							num = (short)1098514442;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E1;
					case 62:
						goto IL_21D;
					case 63:
						if (args != null)
						{
							num = (short)1269432392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3DF;
					case 64:
						AFRWorker.smethod_8(array8);
						num = (short)1023279136;
						num2 = (int)((IntPtr)num);
						continue;
					case 65:
						if (args.IsLargeGatingSpanOnly)
						{
							num = (short)209125442;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					case 66:
					{
						args.IsReflectionExtractionV2 = false;
						TimeDomain timeDomain = new TimeDomain();
						timeDomain.SetFrequencies(freqs);
						timeDomain.ExtrapolateDC(DCExtrapolateMethod.PNA, true, freqs, complex_0);
						timeDomain.StartTime = -1.0 / (freqs[1] - freqs[0]) * 500.0;
						timeDomain.StopTime = fixAGate * 2.0;
						Tuple<double, double>[] array6 = timeDomain.FD2TD(freqs, complex_0, TimeDomainWindowType.Kaiser);
						double num6 = 0.0;
						double num4 = 0.0;
						num3 = 0;
						num = (short)1614348357;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 67:
						if (args.IsLargeGatingSpanCompensation)
						{
							num = (short)1969422385;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E1;
					case 68:
						goto IL_29B;
					case 70:
						goto IL_C7E;
					case 71:
						if (args != null)
						{
							num = (short)230096939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21D;
					case 72:
						num = (short)1245315109;
						num2 = (int)((IntPtr)num);
						continue;
					case 73:
						if (args.IsLargeGatingSpanOnly)
						{
							num = (short)1359020073;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21D;
					case 75:
						freqs = AFRWorker.Get_Interpolation_Freqs(freqs);
						complex_0 = c1.a(array, array2, freqs);
						complex_1 = c1.a(array, array3, freqs);
						complex_2 = c1.a(array, array4, freqs);
						complex_3 = c1.a(array, array5, freqs);
						flag = true;
						num = (short)721158203;
						num2 = (int)((IntPtr)num);
						continue;
					case 76:
						num = (short)673251343;
						num2 = (int)((IntPtr)num);
						continue;
					case 77:
						args.IsLargeGatingSpanOnly = false;
						num = (short)1860567084;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1E6:
					num = (short)1018757139;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21D:
					double gateStopNs = fixAGate * 2.0;
					array8 = AFRWorker.Gating_PNA(gateStartNs, gateStopNs, freqs, complex_0, GateTypeOption.Bandpass, transMode);
					num = (short)186449958;
					num2 = (int)((IntPtr)num);
					continue;
					IL_29B:
					gateStartNs = -fixAGate * 2.0;
					num = (short)774176839;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E1:
					num = (short)255066130;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3DF:
					double gateStopNs2 = fixBGate * 2.0;
					array7 = AFRWorker.Gating_PNA(gateStartNs2, gateStopNs2, freqs, complex_3, GateTypeOption.Bandpass, transMode);
					num = (short)230359101;
					num2 = (int)((IntPtr)num);
					continue;
					IL_44A:
					array8 = null;
					array7 = null;
					flag2 = false;
					num = (short)2098266114;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49A:
					num3++;
					num = (short)2058420264;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4D7:
					num = (short)361627655;
					num2 = (int)((IntPtr)num);
					continue;
					IL_623:
					num = (short)363331590;
					num2 = (int)((IntPtr)num);
					continue;
					IL_688:
					num = (short)1437728824;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8DA:
					num = (short)965476410;
					num2 = (int)((IntPtr)num);
					continue;
					IL_90C:
					num = (short)1421672495;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BF1:
					if (args.Success)
					{
						goto IL_1E6;
					}
					num = (short)1469644835;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_C7E:
			return new Tuple<Complex[], Complex[]>(array8, array7);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0006AF3C File Offset: 0x0006913C
		public static ComplexData[] ConvertComplexData(Complex[] complexArr)
		{
			short num = (short)1866858496;
			switch (num)
			{
			}
			ComplexData[] array;
			for (;;)
			{
				int num2 = complexArr.Length;
				array = new ComplexData[num2];
				int num3 = 0;
				num = (short)1495990273;
				if (num != 0)
				{
				}
				num = (short)465698821;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 5:
						num = (short)1329659906;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						int num5 = 0;
						num = (short)868548612;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (num3 >= num2)
						{
							num = (short)1819213825;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array[num3] = new ComplexData();
						num3++;
						goto IL_9A;
					case 3:
					{
						int num5;
						if (num5 >= num2)
						{
							num = (short)1579679750;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array[num5].Re = complexArr[num5].Real;
						array[num5].Im = complexArr[num5].Imaginary;
						num5++;
						num = (short)877723655;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 7:
					{
						num = (short)2073481864;
						short num6 = num;
						num = (short)1085526664;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9A;
						case 1:
							break;
						default:
							num = (short)2088763392;
							break;
						}
						num = (short)1977352192;
						if (num == 0)
						{
						}
						num = (short)1298006019;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return array;
					}
					break;
					IL_9A:
					num = (short)333709312;
					num4 = (int)((IntPtr)num);
				}
			}
			return array;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0006B0F4 File Offset: 0x000692F4
		public static Complex[] ConvertToComplexArr(ComplexData[] complexDataArr)
		{
			Complex[] array;
			for (;;)
			{
				int num = complexDataArr.Length;
				array = new Complex[num];
				int num2 = 0;
				short num3 = (short)1919549443;
				int num4 = (int)((IntPtr)num3);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num2 < num)
						{
							array[num2] = new Complex(complexDataArr[num2].Re, complexDataArr[num2].Im);
							num2++;
							num3 = (short)731332393;
							short num5 = num3;
							num3 = (short)1126252329;
							switch ((num5 == num3) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num3 = (short)562823168;
								if (num3 == 0)
								{
								}
								num3 = (short)1047789569;
								num4 = (int)((IntPtr)num3);
								continue;
							}
						}
						num3 = (short)1850146817;
						if (num3 == 0)
						{
						}
						num3 = (short)1670840322;
						num4 = (int)((IntPtr)num3);
						continue;
					case 1:
						num3 = (short)1607073792;
						goto IL_06;
					case 2:
						return array;
					case 3:
						goto IL_06;
					}
					break;
					IL_06:
					num3 = (short)1923416064;
					num4 = (int)((IntPtr)num3);
				}
			}
			return array;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0006B1FC File Offset: 0x000693FC
		protected static List<Complex[]> Characterize_OneThru_EqualIL(CharacterizeUsingThruArgs args)
		{
			short num = (short)99352576;
			switch (num)
			{
			}
			double[] freqsMHz;
			Complex[] array3;
			Complex[] array5;
			Complex[] array6;
			Complex[] array7;
			Complex[] array8;
			for (;;)
			{
				freqsMHz = args.FreqsMHz;
				List<Complex[]> thruData = args.ThruData;
				double fixALen = args.FixALen;
				double fixBLen = args.FixBLen;
				bool correctMatch = args.CorrectMatch;
				bool isBandLimitedDevice = args.IsBandLimitedDevice;
				GateTransformModeOption gatingTransMode = args.GatingTransMode;
				Complex[] array = thruData[0];
				Complex[] array2 = thruData[1];
				array3 = thruData[2];
				Complex[] array4 = thruData[3];
				double fixAGate = args.FixAGate;
				double fixBGate = args.FixBGate;
				array5 = null;
				array6 = null;
				num = (short)223805453;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (fixALen == fixBLen)
						{
							num = (short)1464467462;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_156;
					case 1:
						num = (short)2002124815;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (fixAGate == fixBGate)
						{
							num = (short)1226506244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_156;
					case 3:
					case 5:
						array7 = AFRWorker.Calculate_theOther_reflectTerm_equalIL(array, array5, array3);
						array8 = AFRWorker.Calculate_theOther_reflectTerm_equalIL(array4, array6, array2);
						num = (short)1075773452;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)575602699;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)723058690;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_156;
					case 8:
					{
						num = (short)1166278657;
						if (num == 0)
						{
						}
						num = (short)642842624;
						Tuple<double, double> tuple = OnePortCharGateStartStop.Get_S22fix_Default(freqsMHz, fixALen, gatingTransMode);
						double item = tuple.Item1;
						double item2 = tuple.Item2;
						array7 = AFRWorker.Gating_PNA(item, item2, freqsMHz, array7, GateTypeOption.Bandpass, gatingTransMode);
						Tuple<double, double> tuple2 = OnePortCharGateStartStop.Get_S22fix_Default(freqsMHz, fixBLen, gatingTransMode);
						double item3 = tuple2.Item1;
						double item4 = tuple2.Item2;
						array8 = AFRWorker.Gating_PNA(item3, item4, freqsMHz, array8, GateTypeOption.Bandpass, gatingTransMode);
						num = (short)2065498121;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_394;
					case 10:
						array5 = co.a<Complex>(args.S11A);
						array6 = co.a<Complex>(args.S22B);
						num = (short)1652621317;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (fixALen == fixAGate)
						{
							num = (short)1884880897;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_156;
					case 12:
						if (UserSettings.Instance.Tweaks.TwoPortsCharacterization.Apply2ndGatingS22)
						{
							goto IL_F1;
						}
						goto IL_394;
					case 13:
					{
						if (!args.KnownS11AS22B)
						{
							num = (short)2020474880;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1834878412;
						short num3 = num;
						num = (short)933037516;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F1;
						default:
							num = (short)762183680;
							if (num == 0)
							{
							}
							num = (short)1826553866;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
						goto IL_52;
					case 15:
						if (Math.Abs(fixALen + fixBLen - args.ThruLen) > 5E-324)
						{
							num = (short)367919111;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52;
					}
					break;
					IL_52:
					Tuple<Complex[], Complex[]> tuple3 = AFRWorker.Characterize_S11AS22B(freqsMHz, array, array2, array3, array4, fixAGate, fixBGate, correctMatch, isBandLimitedDevice, gatingTransMode, args);
					array5 = tuple3.Item1;
					array6 = tuple3.Item2;
					num = (short)603127811;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F1:
					num = (short)1857093640;
					num2 = (int)((IntPtr)num);
					continue;
					IL_156:
					args.IsReflectionExtractionV2 = false;
					num = (short)179765262;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_394:
			Complex[] array9 = AFRWorker.Calculate_transmissionTerm_equalIL(freqsMHz, array3, array8, array7);
			Complex[] item5 = co.a<Complex>(array9);
			Complex[] item6 = co.a<Complex>(array9);
			Complex[] item7 = co.a<Complex>(array9);
			return new List<Complex[]>(8)
			{
				array5,
				item5,
				array9,
				array8,
				array7,
				item7,
				item6,
				array6
			};
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0006B60C File Offset: 0x0006980C
		protected static List<Complex[]> Characterize_OneThru_ProportionalIL(CharacterizeUsingThruArgs args)
		{
			short num = (short)1832321024;
			switch (num)
			{
			}
			Complex[] item3;
			Complex[] array10;
			Complex[] array11;
			Complex[] array9;
			Complex[] item4;
			Complex[] array13;
			Complex[] array14;
			Complex[] array12;
			for (;;)
			{
				double[] freqsMHz = args.FreqsMHz;
				List<Complex[]> thruData = args.ThruData;
				double thruLen = args.ThruLen;
				double fixALen = args.FixALen;
				double fixBLen = args.FixBLen;
				bool correctMatch = args.CorrectMatch;
				bool isBandLimitedDevice = args.IsBandLimitedDevice;
				GateTransformModeOption gatingTransMode = args.GatingTransMode;
				double[] array = freqsMHz;
				Complex[] array2 = thruData[0];
				Complex[] array3 = thruData[1];
				Complex[] array4 = thruData[2];
				Complex[] array5 = thruData[3];
				double fixAGate = thruLen / 2.0;
				double fixBGate = thruLen / 2.0;
				Tuple<Complex[], Complex[]> tuple = AFRWorker.Characterize_S11AS22B(array, array2, array3, array4, array5, fixAGate, fixBGate, true, isBandLimitedDevice, gatingTransMode, args);
				Complex[] item = tuple.Item1;
				Complex[] item2 = tuple.Item2;
				Complex[] array6 = AFRWorker.Calculate_theOther_reflectTerm_equalIL(array2, item, array4);
				Complex[] array7 = AFRWorker.Calculate_theOther_reflectTerm_equalIL(array5, item2, array3);
				int num2 = array.Length;
				Complex[] array8 = new Complex[num2];
				int num3 = 0;
				num = (short)1218772996;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 >= num2)
						{
							num = (short)1178664965;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array8[num3] = array4[num3] * (1 - array6[num3] * array7[num3]);
						num3++;
						goto IL_197;
					case 1:
					case 4:
						num = (short)319619072;
						num = (short)1259077632;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1628341657;
						short num5 = num;
						num = (short)1554613657;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_197;
						}
						goto Block_3;
					}
					case 3:
					{
						double num6;
						double delayNs = num6 / 2.0;
						array9 = AFRWorker.RotationOnPort2(delayNs, array, item3, array10, array11, array9)[3];
						array12 = AFRWorker.RotationOnPort2(delayNs, array, item4, array13, array14, array12)[3];
						num = (short)419233794;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						double ratio = fixALen / thruLen;
						double ratio2 = fixBLen / thruLen;
						array11 = AFRWorker.Calculate_transmissionTerm_proportionalIL(ratio, array8);
						array10 = co.a<Complex>(array11);
						array13 = AFRWorker.Calculate_transmissionTerm_proportionalIL(ratio2, array8);
						array14 = co.a<Complex>(array13);
						double fixAGate2 = args.FixAGate;
						double fixBGate2 = args.FixBGate;
						Tuple<Complex[], Complex[]> tuple2 = AFRWorker.Characterize_S11AS22B(array, array2, array3, array4, array5, fixAGate2, fixBGate2, correctMatch, isBandLimitedDevice, gatingTransMode, args);
						item3 = tuple2.Item1;
						item4 = tuple2.Item2;
						array9 = AFRWorker.Calculate_theOther_reflectTerm_proportionalIL(array5, item4, array3, array10, array13);
						array12 = AFRWorker.Calculate_theOther_reflectTerm_proportionalIL(array2, item3, array4, array13, array10);
						double num6 = thruLen - fixALen - fixBLen;
						num = (short)1391984646;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						double num6;
						if (num6 > 0.0)
						{
							num = (short)1046151171;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_330;
					}
					}
					break;
					IL_197:
					num = (short)2021392385;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_3:
			num = (short)842661889;
			if (num == 0)
			{
			}
			num = (short)1192230912;
			if (num == 0)
			{
			}
			IL_330:
			return new List<Complex[]>(8)
			{
				item3,
				array10,
				array11,
				array9,
				array12,
				array14,
				array13,
				item4
			};
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0006B990 File Offset: 0x00069B90
		private static Tuple<double, double> smethod_9(double[] double_0, Complex[] complex_0, double double_1, double double_2)
		{
			short num = (short)118685696;
			switch (num)
			{
			default:
			{
				num = (short)1920925708;
				int num2 = (int)((IntPtr)num);
				List<double> list;
				List<double> list2;
				for (;;)
				{
					int num4;
					int num5;
					int num7;
					switch (num2)
					{
					case 0:
						if (double_2 > 1.0)
						{
							num = (short)90505223;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20D;
					case 1:
					case 10:
						num = (short)1112211469;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1878295017;
						short num3 = num;
						num = (short)435716585;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_20D;
						default:
							num = (short)122552320;
							if (num == 0)
							{
								goto IL_20D;
							}
							goto IL_20D;
						}
						break;
					}
					case 3:
						if (num4 < num5)
						{
							num = (short)189071374;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C2;
					case 4:
						goto IL_E3;
					case 5:
						if (double_1 < 0.0)
						{
							num = (short)865402891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_172;
					case 6:
						goto IL_172;
					case 7:
						double_2 = 1.0;
						num = (short)461897730;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_2B1;
					case 9:
					{
						double num6 = double_1;
						double_1 = double_2;
						double_2 = num6;
						num = (short)1421934596;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						double_1 = 0.0;
						num = (short)946405382;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (num4 > num7)
						{
							num = (short)1900412936;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1253900288;
						num = (short)690749443;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						list.Add(Math.Log10(Math.Abs(20.0 * Math.Log10(complex_0[num4].Magnitude))));
						list2.Add(Math.Log10(double_0[num4]));
						num4++;
						num = (short)738197514;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (double_1 > double_2)
					{
						num = (short)1776222217;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_E3:
					num = (short)1873543173;
					num2 = (int)((IntPtr)num);
					continue;
					IL_172:
					num = (short)1861353472;
					num2 = (int)((IntPtr)num);
					continue;
					IL_20D:
					num5 = double_0.Length;
					int num8 = (int)(double_1 * (double)num5);
					num7 = (int)(double_2 * (double)num5);
					list = new List<double>(num7 - num8 + 1);
					list2 = new List<double>(num7 - num8 + 1);
					num4 = num8;
					num = (short)1883308033;
					num2 = (int)((IntPtr)num);
				}
				IL_2B1:
				num = (short)1593901057;
				if (num == 0)
				{
				}
				IL_2C2:
				double y = 0.0;
				double num9 = 1.0;
				c1.a(list2.ToArray(), list.ToArray(), ref y, ref num9);
				double item = Math.Pow(10.0, y);
				double item2 = num9;
				return new Tuple<double, double>(item, item2);
			}
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0006BCA8 File Offset: 0x00069EA8
		private static Complex[] smethod_10(double[] double_0, Complex[] complex_0, Complex[] complex_1)
		{
			short num = (short)1723990016;
			switch (num)
			{
			}
			Complex[] array;
			for (;;)
			{
				array = co.a<Complex>(complex_1);
				int num2 = double_0.Length;
				OnePortCharacterizationInsertionLossFitting ilfitting = UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting;
				double begin = ilfitting.LowFreqs.Begin;
				double end = ilfitting.LowFreqs.End;
				num = (short)526712849;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					int num4;
					int num7;
					int num8;
					double num6;
					double num9;
					int num10;
					double num11;
					double end2;
					double num12;
					int num13;
					double num14;
					double num15;
					double num16;
					bool flag;
					double num17;
					double num18;
					bool flag2;
					double num19;
					double begin2;
					int num21;
					double num20;
					double num22;
					switch (num3)
					{
					case 0:
					case 71:
						num = (short)642515011;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)142409791;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1485897742;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
					case 69:
						num = (short)307691539;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)2025783296;
						num = (short)54984746;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)206700559;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_8EA;
					case 7:
					{
						double item;
						if (!double.IsNaN(item))
						{
							num = (short)1019740215;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4BC;
					}
					case 8:
					case 48:
						num = (short)1264713784;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						num4 = num5;
						num = (short)660602932;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_624;
					case 11:
						num6 = 1.0 / (double)(num7 - num8);
						num9 = 1.0;
						num10 = num8;
						num = (short)1221984256;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
						if (num11 > 1.0)
						{
							num = (short)111411224;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9B2;
					case 13:
					{
						double item2;
						if (!double.IsNaN(item2))
						{
							num = (short)1518141501;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					}
					case 14:
						if (end2 > 0.0)
						{
							num = (short)1595211853;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return array;
					case 15:
					{
						double item3;
						if (!double.IsNaN(item3))
						{
							num = (short)879034372;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4BC;
					}
					case 16:
						num = (short)643432489;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
						if (begin >= 0.0)
						{
							num = (short)720961611;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27A;
					case 18:
						if (num4 >= num2)
						{
							num = (short)1882325052;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num12 = 20.0 * Math.Log10(complex_1[num4].Magnitude);
						num = (short)1999437862;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						if (num13 >= num5)
						{
							num = (short)438960137;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num14 = 20.0 * Math.Log10(complex_1[num13].Magnitude);
						num15 = num14;
						num = (short)1872625711;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						double item2;
						double item4;
						num16 = -1.0 * item4 * Math.Pow(double_0[num10], item2);
						num = (short)957612060;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						num = (short)1271857220;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_9B2;
					case 23:
					{
						Tuple<double, double> tuple = AFRWorker.smethod_9(double_0, complex_0, begin, end);
						double item4 = tuple.Item1;
						double item2 = tuple.Item2;
						flag = true;
						num = (short)802029644;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num11 = 1.0;
						num = (short)1767768086;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						double item;
						double item3;
						num15 = -1.0 * item * Math.Pow(double_0[num13], item3);
						num = (short)1841561610;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						goto IL_155;
					case 27:
					{
						double item2;
						if (double.IsInfinity(item2))
						{
							num = (short)817299509;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8EA;
					}
					case 28:
						goto IL_41C;
					case 29:
						goto IL_79A;
					case 30:
						num = (short)262996012;
						num3 = (int)((IntPtr)num);
						continue;
					case 31:
						if (num17 < 0.0)
						{
							num = (short)997982259;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_378;
					case 32:
						goto IL_817;
					case 33:
						if (begin < 1.0)
						{
							num = (short)1013973022;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27A;
					case 34:
					case 52:
						num = (short)1704656914;
						num3 = (int)((IntPtr)num);
						continue;
					case 35:
						if (end <= 1.0)
						{
							num = (short)1843068949;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27A;
					case 36:
						goto IL_C1;
					case 37:
						if (num18 < 0.0)
						{
							num = (short)352059446;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_817;
					case 38:
						if (flag2)
						{
							num = (short)1282998311;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_79A;
					case 39:
					{
						double item;
						double item3;
						num12 = -1.0 * item * Math.Pow(double_0[num4], item3);
						num = (short)1997078557;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 40:
						num19 = 1.0;
						num = (short)359071780;
						num3 = (int)((IntPtr)num);
						continue;
					case 41:
						if (begin2 < 1.0)
						{
							num = (short)1610809346;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return array;
					case 42:
					{
						double item3;
						if (double.IsInfinity(item3))
						{
							num = (short)393740333;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F3;
					}
					case 43:
						goto IL_9D;
					case 44:
						if (end > 0.0)
						{
							num = (short)1891434569;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27A;
					case 45:
						goto IL_4BC;
					case 46:
						num = (short)194052161;
						num3 = (int)((IntPtr)num);
						continue;
					case 47:
						if (flag2)
						{
							num = (short)1181876249;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_624;
					case 49:
						goto IL_27A;
					case 50:
					{
						double item2;
						double item4;
						num20 = -1.0 * item4 * Math.Pow(double_0[num21], item2);
						num = (short)1931935770;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 51:
						num17 = 0.0;
						num = (short)358809664;
						num3 = (int)((IntPtr)num);
						continue;
					case 53:
						goto IL_109;
					case 54:
						num18 = 0.0;
						num = (short)444923936;
						num3 = (int)((IntPtr)num);
						continue;
					case 55:
						num = (short)132644922;
						num3 = (int)((IntPtr)num);
						continue;
					case 56:
						if (num21 >= num8)
						{
							num = (short)1989607435;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num20 = 20.0 * Math.Log10(complex_1[num21].Magnitude);
						num = (short)946798666;
						num3 = (int)((IntPtr)num);
						continue;
					case 57:
						if (begin2 >= 0.0)
						{
							num = (short)1246756880;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return array;
					case 58:
					{
						double item;
						if (!double.IsInfinity(item))
						{
							num = (short)860946437;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4BC;
					}
					case 59:
						if (flag)
						{
							num = (short)1722810388;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_41C;
					case 60:
						return array;
					case 61:
						num = (short)886112283;
						num3 = (int)((IntPtr)num);
						continue;
					case 62:
						if (end2 <= 1.0)
						{
							num = (short)741474350;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return array;
					case 63:
					{
						double item4;
						if (!double.IsInfinity(item4))
						{
							num = (short)1695219784;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					}
					case 64:
						goto IL_378;
					case 65:
						if (Math.Abs(begin2 - end2) * (double)num2 >= 2.0)
						{
							num = (short)496173122;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return array;
					case 66:
					{
						num = (short)497745921;
						if (num == 0)
						{
						}
						Tuple<double, double> tuple2 = AFRWorker.smethod_9(double_0, complex_1, begin2, end2);
						double item = tuple2.Item1;
						double item3 = tuple2.Item2;
						flag2 = true;
						num = (short)706871303;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 67:
						if (num10 >= num7)
						{
							num = (short)1774649393;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num22 = 20.0 * Math.Log10(complex_1[num10].Magnitude);
						num16 = num22;
						num = (short)2066546747;
						num3 = (int)((IntPtr)num);
						continue;
					case 68:
						if (Math.Abs(begin - end) * (double)num2 >= 2.0)
						{
							num = (short)1735196695;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27A;
					case 70:
						goto IL_1F3;
					case 72:
						num = (short)300220429;
						num3 = (int)((IntPtr)num);
						continue;
					case 73:
						num = (short)1568342051;
						num3 = (int)((IntPtr)num);
						continue;
					case 74:
						if (flag)
						{
							num = (short)1817968690;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_155;
					case 75:
						num = (short)1917059105;
						num3 = (int)((IntPtr)num);
						continue;
					case 76:
					{
						double item4;
						if (double.IsNaN(item4))
						{
							goto IL_109;
						}
						num = (short)194483431;
						short num23 = num;
						num = (short)1739363559;
						switch ((num23 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9D;
						default:
							num = (short)1956577280;
							if (num == 0)
							{
							}
							num = (short)116588545;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 77:
						num = (short)904003646;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_9D:
					if (num19 > 1.0)
					{
						num = (short)667353128;
						num3 = (int)((IntPtr)num);
						continue;
					}
					IL_C1:
					int num24 = (int)(num18 * (double)num2);
					num5 = (int)(num19 * (double)num2);
					double num25 = 1.0 / (double)(num5 - num24);
					double num26 = 1.0;
					num13 = num24;
					num = (short)1124663365;
					num3 = (int)((IntPtr)num);
					continue;
					IL_109:
					flag = false;
					num = (short)236191750;
					num3 = (int)((IntPtr)num);
					continue;
					IL_155:
					double magnitude = Math.Pow(10.0, num20 / 20.0);
					double phase = complex_1[num21].Phase;
					Complex complex = Complex.FromPolarCoordinates(magnitude, phase);
					array[num21] = complex;
					num21++;
					num = (short)339935240;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1F3:
					double mergePoint = ilfitting.HighFreqs.MergePoint;
					double mergeSpan = ilfitting.HighFreqs.MergeSpan;
					num18 = mergePoint - mergeSpan / 2.0;
					num = (short)1461780517;
					num3 = (int)((IntPtr)num);
					continue;
					IL_27A:
					begin2 = ilfitting.HighFreqs.Begin;
					end2 = ilfitting.HighFreqs.End;
					num = (short)1919680569;
					num3 = (int)((IntPtr)num);
					continue;
					IL_378:
					double mergePoint2;
					double mergeSpan2;
					num11 = mergePoint2 + mergeSpan2 / 2.0;
					num = (short)868548620;
					num3 = (int)((IntPtr)num);
					continue;
					IL_41C:
					double magnitude2 = Math.Pow(10.0, (num16 * (1.0 - num6 * num9) + num22 * (num6 * num9)) / 20.0);
					double phase2 = complex_1[num10].Phase;
					Complex complex2 = Complex.FromPolarCoordinates(magnitude2, phase2);
					array[num10] = complex2;
					num9 += 1.0;
					num10++;
					num = (short)1241579591;
					num3 = (int)((IntPtr)num);
					continue;
					IL_4BC:
					flag2 = false;
					num = (short)1612644422;
					num3 = (int)((IntPtr)num);
					continue;
					IL_624:
					double magnitude3 = Math.Pow(10.0, (num15 * (num25 * num26) + num14 * (1.0 - num25 * num26)) / 20.0);
					double phase3 = complex_1[num13].Phase;
					Complex complex3 = Complex.FromPolarCoordinates(magnitude3, phase3);
					array[num13] = complex3;
					num26 += 1.0;
					num13++;
					num = (short)345505795;
					num3 = (int)((IntPtr)num);
					continue;
					IL_79A:
					double magnitude4 = Math.Pow(10.0, num12 / 20.0);
					double phase4 = complex_1[num4].Phase;
					Complex complex4 = Complex.FromPolarCoordinates(magnitude4, phase4);
					array[num4] = complex4;
					num4++;
					num = (short)2081423394;
					num3 = (int)((IntPtr)num);
					continue;
					IL_817:
					num19 = mergePoint + mergeSpan / 2.0;
					num = (short)754188331;
					num3 = (int)((IntPtr)num);
					continue;
					IL_8EA:
					mergePoint2 = ilfitting.LowFreqs.MergePoint;
					mergeSpan2 = ilfitting.LowFreqs.MergeSpan;
					num17 = mergePoint2 - mergeSpan2 / 2.0;
					num = (short)366936095;
					num3 = (int)((IntPtr)num);
					continue;
					IL_9B2:
					num8 = (int)(num17 * (double)num2);
					num7 = (int)(num11 * (double)num2);
					num21 = 0;
					num = (short)1304887344;
					num3 = (int)((IntPtr)num);
				}
			}
			return array;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0006CAA8 File Offset: 0x0006ACA8
		private static List<Complex[]> smethod_11(OnePortCharacterizationArgs onePortCharacterizationArgs_0)
		{
			short num = (short)1415905280;
			switch (num)
			{
			default:
			{
				num = (short)188874753;
				if (num != 0)
				{
				}
				Complex[] array;
				Complex[] array4;
				Complex[] array5;
				Complex[] array6;
				for (;;)
				{
					num = (short)1139856474;
					short num2 = num;
					num = (short)1925239898;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_2D8:
						num = (short)944111619;
						num3 = (int)((IntPtr)num);
						break;
					case 1:
						goto IL_2EC;
					default:
						goto IL_2EC;
					}
					double[] array2;
					double[] array3;
					Complex[] array7;
					bool flag;
					int num4;
					int num5;
					Complex[] array8;
					for (;;)
					{
						IL_277:
						double gamma;
						GateTransformModeOption gatingTransformMode;
						switch (num3)
						{
						case 0:
							array = c1.a(array2, array, array3);
							array4 = c1.a(array2, array4, array3);
							array5 = c1.a(array2, array5, array3);
							array6 = c1.a(array2, array6, array3);
							num = (short)1331232768;
							num = (short)1627455497;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_2B4;
						case 2:
						case 3:
							num = (short)1968308231;
							num3 = (int)((IntPtr)num);
							continue;
						case 4:
							cp.b(array7, -1.0);
							num = (short)1780613121;
							num3 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_5A;
						case 6:
							if (flag)
							{
								num = (short)1976827904;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_359;
						case 7:
							if (num4 >= num5)
							{
								num = (short)397475848;
								num3 = (int)((IntPtr)num);
								continue;
							}
							array6[num4] = (1 - array7[num4] * gamma / (array8[num4] - array[num4])) * gamma;
							num4++;
							num = (short)357695490;
							num3 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							double gateS22Start = onePortCharacterizationArgs_0.GateS22Start;
							double gateS22Stop = onePortCharacterizationArgs_0.GateS22Stop;
							array6 = AFRWorker.Gating_PNA(gateS22Start, gateS22Stop, array2, array6, GateTypeOption.Bandpass, gatingTransformMode);
							num = (short)1156579334;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 9:
							goto IL_359;
						case 10:
							if (gamma < 0.0)
							{
								num = (short)1645084676;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2B4;
						case 11:
							array2 = AFRWorker.Get_Interpolation_Freqs(array2);
							array8 = c1.a(array3, array8, array2);
							flag = true;
							num = (short)1580859397;
							num3 = (int)((IntPtr)num);
							continue;
						case 12:
							if (AFRWorker.NeedInterpolation(array2, onePortCharacterizationArgs_0.IsBandLimitDevice))
							{
								num = (short)1054015499;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_5A;
						}
						break;
						IL_5A:
						gamma = onePortCharacterizationArgs_0.Gamma;
						gatingTransformMode = onePortCharacterizationArgs_0.GatingTransformMode;
						array = null;
						array4 = null;
						array5 = null;
						array6 = null;
						double gateS11Start = onePortCharacterizationArgs_0.GateS11Start;
						double gateS11Stop = onePortCharacterizationArgs_0.GateS11Stop;
						array = AFRWorker.Gating_PNA(gateS11Start, gateS11Stop, array2, array8, GateTypeOption.Bandpass, gatingTransformMode);
						double gateS21Start = onePortCharacterizationArgs_0.GateS21Start;
						double gateS21Stop = onePortCharacterizationArgs_0.GateS21Stop;
						array7 = AFRWorker.Gating_PNA(gateS21Start, gateS21Stop, array2, array8, GateTypeOption.Bandpass, gatingTransformMode);
						array7 = AFRWorker.smethod_10(array2, array8, array7);
						num = (short)442892298;
						num3 = (int)((IntPtr)num);
					}
					continue;
					IL_2B4:
					array4 = c1.a(array2, array7);
					array5 = co.a<Complex>(array4);
					num5 = array2.Length;
					array6 = new Complex[num5];
					num4 = 0;
					goto IL_2D8;
					IL_2EC:
					num = (short)1722548224;
					if (num == 0)
					{
					}
					array2 = onePortCharacterizationArgs_0.FreqsMHz;
					array3 = array2;
					array8 = onePortCharacterizationArgs_0.S11;
					flag = false;
					num = (short)1482752012;
					num3 = (int)((IntPtr)num);
					goto IL_277;
				}
				IL_359:
				return new List<Complex[]>
				{
					array,
					array4,
					array5,
					array6
				};
			}
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0006CE34 File Offset: 0x0006B034
		private static List<Complex[]> smethod_12(OnePortCharacterizationArgs onePortCharacterizationArgs_0)
		{
			short num = (short)2093007209;
			short num2 = num;
			num = (short)469942633;
			switch (num2 == num)
			{
			default:
				num = (short)840761344;
				if (num == 0)
				{
				}
				num = (short)250478592;
				num = (short)374276097;
				if (num == 0)
				{
				}
				return AFRWorker.Characterize_Using_Reflect(onePortCharacterizationArgs_0);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0006CEA4 File Offset: 0x0006B0A4
		private static List<Complex[]> smethod_13(OnePortCharacterizationArgs onePortCharacterizationArgs_0)
		{
			short num = (short)574000492;
			short num2 = num;
			num = (short)391286124;
			switch (num2 == num)
			{
			default:
				num = (short)1195245569;
				if (num == 0)
				{
				}
				num = (short)1526333440;
				num = (short)1216282624;
				if (num == 0)
				{
				}
				return AFRWorker.Characterize_Using_Reflect(onePortCharacterizationArgs_0);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0006CF14 File Offset: 0x0006B114
		private static List<Complex[]> smethod_14(OnePortCharacterizationArgs onePortCharacterizationArgs_0, OnePortCharacterizationArgs onePortCharacterizationArgs_1)
		{
			short num = (short)566883733;
			short num2 = num;
			num = (short)94500245;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1068105729;
				if (num == 0)
				{
				}
				num = (short)2144206848;
				num = (short)1041498112;
				if (num == 0)
				{
				}
				List<Complex[]> list = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs_0);
				List<Complex[]> list2 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs_1);
				Complex[] item = c1.a(list[0], list2[0], 0.0);
				Complex[] item2 = c1.a(list[1], list2[1], 0.0);
				Complex[] item3 = c1.a(list[2], list2[2], 0.0);
				Complex[] item4 = c1.a(list[3], list2[3], 0.0);
				return new List<Complex[]>
				{
					item,
					item2,
					item3,
					item4
				};
			}
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0006D02C File Offset: 0x0006B22C
		protected virtual void ResetExtractedFixturesData()
		{
			short num = (short)266600449;
			if (num == 0)
			{
			}
			num = (short)2018781300;
			short num2 = num;
			num = (short)1710041204;
			switch (num2 == num)
			{
			default:
				num = (short)788594688;
				num = (short)879493120;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0006D098 File Offset: 0x0006B298
		private ImpedanceProfile method_15(double[] double_0, Complex[] complex_0, Complex[] complex_1)
		{
			short num = (short)939136087;
			short num2 = num;
			num = (short)1984894039;
			switch (num2 == num)
			{
			default:
			{
				num = (short)871170049;
				if (num == 0)
				{
				}
				num = (short)1253507072;
				num = (short)1112539136;
				if (num == 0)
				{
				}
				double systemZ = this.theAFR.SystemZ0;
				return this.method_16(double_0, complex_0, complex_1, systemZ);
			}
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0006D118 File Offset: 0x0006B318
		private ImpedanceProfile method_16(double[] double_0, Complex[] complex_0, Complex[] complex_1, double double_1)
		{
			short num = (short)394919936;
			switch (num)
			{
			}
			Tuple<double, double>[] tdata;
			for (;;)
			{
				double[] array = double_0;
				Complex[] array2 = complex_0;
				Complex[] array3 = complex_1;
				num = (short)2065432580;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					TimeDomain timeDomain;
					switch (num2)
					{
					case 0:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1413808141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_283;
					case 1:
						tdata = timeDomain.FD2TD(double_0, complex_0, TimeDomainWindowType.Exponential);
						num = (short)795279381;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (this.ImpedanceIterationIsOngoing)
						{
							num = (short)557711368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DE;
					case 3:
					case 5:
					case 9:
					case 18:
						timeDomain.RefImpedance = double_1;
						tdata = null;
						num = (short)501153815;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (AFRWorker.NeedInterpolation(double_0, this.theAFR.IsBandLimitedDevice))
						{
							num = (short)710803484;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_171;
					case 6:
						goto IL_1B2;
					case 7:
						if (this.ImpedanceIterationProcessFarEnd)
						{
							num = (short)426311707;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_150;
					case 8:
						num = (short)475004940;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (complex_1 != null)
						{
							num = (short)90832907;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_171;
					case 11:
						complex_1 = c1.a(array, array3, double_0);
						num = (short)52494356;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.ImpedanceIterationProcessFarEnd)
						{
							num = (short)819593242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DE;
					case 13:
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, double_0, complex_0);
						num = (short)362610702;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_283;
					case 15:
					case 21:
						goto IL_498;
					case 16:
						if (array3 == null)
						{
							num = (short)1425014809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)885981206;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						num = (short)858561017;
						short num3 = num;
						num = (short)1955240441;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_177;
						default:
							num = (short)367263744;
							if (num == 0)
							{
							}
							timeDomain.TransformMode = TimeDomainTransformMode.BandPass;
							num = (short)1657339910;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 19:
						if (this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1549729809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B2;
					case 20:
						goto IL_171;
					case 22:
						if (this.ImpedanceIterationIsOngoing)
						{
							num = (short)372637720;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_150;
					case 23:
						if (this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1343684609;
							num2 = (int)((IntPtr)num);
							continue;
						}
						tdata = timeDomain.FD2TD_Impedance(double_0, complex_0);
						num = (short)1874395151;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						num = (short)1203896327;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)158728194;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						timeDomain.AutoSetupTimeSpanUsingOpenOrShort(array, array2, this.ImpedanceIterationThruLengthMultiplier + 1, this.ImpedanceIterationThruLengthMultiplier);
						num = (short)1550712841;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						num = (short)290979840;
						timeDomain.AutoSetupTimeSpanUsingThru(array, array3, this.ImpedanceIterationThruLengthMultiplier + 1, this.ImpedanceIterationThruLengthMultiplier);
						num = (short)616628227;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						double_0 = AFRWorker.Get_Interpolation_Freqs(double_0);
						complex_0 = c1.a(array, array2, double_0);
						num = (short)950730753;
						if (num == 0)
						{
						}
						num = (short)1805058058;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_150:
					timeDomain.AutoSetupTimeSpanUsingThru(array, array3, 5, 4);
					num = (short)1567555602;
					num2 = (int)((IntPtr)num);
					continue;
					IL_177:
					num = (short)234356755;
					num2 = (int)((IntPtr)num);
					continue;
					IL_171:
					timeDomain = new TimeDomain();
					goto IL_177;
					IL_1B2:
					timeDomain.SetFrequencies(double_0);
					num = (short)1972633600;
					num2 = (int)((IntPtr)num);
					continue;
					IL_283:
					num = (short)369950736;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DE:
					timeDomain.AutoSetupTimeSpanUsingOpenOrShort(array, array2, 5, 4);
					num = (short)1767768069;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_498:
			return new ImpedanceProfile
			{
				XData = tdata.ToItem1Array(),
				YData = tdata.ToItem2Array()
			};
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0006D5DC File Offset: 0x0006B7DC
		public static void PortZ1Transform(double zbefore, double zafter, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3)
		{
			short num;
			if (Math.Abs(zbefore - zafter) <= 5E-324)
			{
				num = (short)1998090265;
				short num2 = num;
				num = (short)1509584921;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)742457344;
					if (num == 0)
					{
					}
					num = (short)184090624;
					break;
				}
				return;
			}
			num = (short)1576861697;
			if (num == 0)
			{
			}
			RenormalizePortImpedance renormalizePortImpedance = new RenormalizePortImpedance(2);
			renormalizePortImpedance.SetSParameter(1, 1, complex_0);
			renormalizePortImpedance.SetSParameter(1, 2, complex_1);
			renormalizePortImpedance.SetSParameter(2, 1, complex_2);
			renormalizePortImpedance.SetSParameter(2, 2, complex_3);
			renormalizePortImpedance.SetPortImpedanceTransform(1, zafter, zbefore);
			renormalizePortImpedance.SetPortImpedanceTransform(2, zbefore, zbefore);
			renormalizePortImpedance.Normalize();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0006D6B0 File Offset: 0x0006B8B0
		public static void PortZ2Transform(double zbefore, double zafter, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3)
		{
			if (Math.Abs(zbefore - zafter) <= 5E-324)
			{
				short num = (short)1095256842;
				short num2 = num;
				num = (short)1863928586;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)915144705;
					if (num == 0)
					{
					}
					num = (short)1954873344;
					num = (short)101122048;
					if (num == 0)
					{
					}
					break;
				}
				return;
			}
			RenormalizePortImpedance renormalizePortImpedance = new RenormalizePortImpedance(2);
			renormalizePortImpedance.SetSParameter(1, 1, complex_0);
			renormalizePortImpedance.SetSParameter(1, 2, complex_1);
			renormalizePortImpedance.SetSParameter(2, 1, complex_2);
			renormalizePortImpedance.SetSParameter(2, 2, complex_3);
			renormalizePortImpedance.SetPortImpedanceTransform(1, zbefore, zbefore);
			renormalizePortImpedance.SetPortImpedanceTransform(2, zafter, zbefore);
			renormalizePortImpedance.Normalize();
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0006D784 File Offset: 0x0006B984
		protected virtual void FixtureLengthRotation(object object_0 = null)
		{
			short num = (short)753542512;
			short num2 = num;
			num = (short)230630768;
			switch (num2 == num)
			{
			default:
				num = (short)1547894785;
				if (num == 0)
				{
				}
				num = (short)1252458496;
				num = (short)1362100224;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0006D7F0 File Offset: 0x0006B9F0
		public static List<Complex[]> RotationOnPort2(double delayNs, double[] freqsMHz, Complex[] S11A, Complex[] S12A, Complex[] S21A, Complex[] S22A)
		{
			short num = (short)698947453;
			short num2 = num;
			num = (short)2050299773;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1608450049;
				if (num == 0)
				{
				}
				num = (short)393216000;
				num = (short)5111808;
				if (num == 0)
				{
				}
				SParameterDataSet sparameterDataSet = new SParameterDataSet();
				sparameterDataSet.c(new DutPortsMapping(2));
				sparameterDataSet.a(freqsMHz, "MHz");
				sparameterDataSet.a(new c6("S11", S11A), false);
				sparameterDataSet.a(new c6("S12", S12A), false);
				sparameterDataSet.a(new c6("S21", S21A), false);
				sparameterDataSet.a(new c6("S22", S22A), false);
				SParameterDataSet sparameterDataSet2 = PortRotation.RotateAllPortsOnRight(sparameterDataSet, delayNs);
				return new List<Complex[]>(4)
				{
					sparameterDataSet2.a("S11", true).p(),
					sparameterDataSet2.a("S12", true).p(),
					sparameterDataSet2.a("S21", true).p(),
					sparameterDataSet2.a("S22", true).p()
				};
			}
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0006D92C File Offset: 0x0006BB2C
		public static List<Complex[]> RotationOnPort1(double delayNs, double[] freqsMHz, Complex[] S11A, Complex[] S12A, Complex[] S21A, Complex[] S22A)
		{
			short num = (short)69750613;
			short num2 = num;
			num = (short)2641749;
			switch (num2 == num)
			{
			default:
			{
				num = (short)836042752;
				if (num == 0)
				{
				}
				num = (short)1846083584;
				num = (short)779223041;
				if (num == 0)
				{
				}
				List<Complex[]> list = AFRWorker.RotationOnPort2(delayNs, freqsMHz, S22A, S21A, S12A, S11A);
				list.Reverse();
				return list;
			}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0006D9A8 File Offset: 0x0006BBA8
		public static List<Complex[]> RotationOnPort2(double delayNs, double[] freqsMHz, Complex[] sdd11, Complex[] sdd12, Complex[] sdd21, Complex[] sdd22, Complex[] scc11, Complex[] scc12, Complex[] scc21, Complex[] scc22)
		{
			short num = (short)1806368768;
			num = (short)375717888;
			switch (num)
			{
			}
			Complex[] array;
			for (;;)
			{
				int num2 = freqsMHz.Length;
				array = new Complex[num2];
				int num3 = 0;
				num = (short)1780809731;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 >= num2)
						{
							num = (short)1474101249;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array[num3] = Complex.Zero;
						num3++;
						num = (short)1526595586;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_E5;
					case 2:
					case 3:
						num = (short)1301676032;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			for (;;)
			{
				IL_E5:
				num = (short)1182466049;
				if (num != 0)
				{
				}
				num = (short)70818581;
				short num5 = num;
				num = (short)1544198933;
				switch ((num5 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			num = (short)227868672;
			if (num == 0)
			{
			}
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.c(new DutPortsMapping(4));
			sparameterDataSet.a(freqsMHz, "MHz");
			sparameterDataSet.a(new c6("Sdd11", sdd11), false);
			sparameterDataSet.a(new c6("Sdd12", sdd12), false);
			sparameterDataSet.a(new c6("Sdd21", sdd21), false);
			sparameterDataSet.a(new c6("Sdd22", sdd22), false);
			sparameterDataSet.a(new c6("Scc11", scc11), false);
			sparameterDataSet.a(new c6("Scc12", scc12), false);
			sparameterDataSet.a(new c6("Scc21", scc21), false);
			sparameterDataSet.a(new c6("Scc22", scc22), false);
			sparameterDataSet.a(new c6("Sdc11", array), false);
			sparameterDataSet.a(new c6("Sdc12", array), false);
			sparameterDataSet.a(new c6("Sdc21", array), false);
			sparameterDataSet.a(new c6("Sdc22", array), false);
			sparameterDataSet.a(new c6("Scd11", array), false);
			sparameterDataSet.a(new c6("Scd12", array), false);
			sparameterDataSet.a(new c6("Scd21", array), false);
			sparameterDataSet.a(new c6("Scd22", array), false);
			sparameterDataSet.d();
			SParameterDataSet sparameterDataSet2 = PortRotation.RotateAllPortsOnRight(sparameterDataSet, delayNs);
			Complex[] item = sparameterDataSet2.a("S11", true).p();
			Complex[] item2 = sparameterDataSet2.a("S12", true).p();
			Complex[] item3 = sparameterDataSet2.a("S13", true).p();
			Complex[] item4 = sparameterDataSet2.a("S14", true).p();
			Complex[] item5 = sparameterDataSet2.a("S21", true).p();
			Complex[] item6 = sparameterDataSet2.a("S22", true).p();
			Complex[] item7 = sparameterDataSet2.a("S23", true).p();
			Complex[] item8 = sparameterDataSet2.a("S24", true).p();
			Complex[] item9 = sparameterDataSet2.a("S31", true).p();
			Complex[] item10 = sparameterDataSet2.a("S32", true).p();
			Complex[] item11 = sparameterDataSet2.a("S33", true).p();
			Complex[] item12 = sparameterDataSet2.a("S34", true).p();
			Complex[] item13 = sparameterDataSet2.a("S41", true).p();
			Complex[] item14 = sparameterDataSet2.a("S42", true).p();
			Complex[] item15 = sparameterDataSet2.a("S43", true).p();
			Complex[] item16 = sparameterDataSet2.a("S44", true).p();
			return new List<Complex[]>(16)
			{
				item,
				item2,
				item3,
				item4,
				item5,
				item6,
				item7,
				item8,
				item9,
				item10,
				item11,
				item12,
				item13,
				item14,
				item15,
				item16
			};
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0006DDC0 File Offset: 0x0006BFC0
		public static List<Complex[]> RotationOnPort1(double delayNs, double[] freqsMHz, Complex[] sdd11, Complex[] sdd12, Complex[] sdd21, Complex[] sdd22, Complex[] scc11, Complex[] scc12, Complex[] scc21, Complex[] scc22)
		{
			short num = (short)1032553224;
			short num2 = num;
			num = (short)287408904;
			switch (num2 == num)
			{
			default:
			{
				num = (short)48431105;
				if (num == 0)
				{
				}
				num = (short)1420754944;
				num = (short)906297344;
				if (num == 0)
				{
				}
				List<Complex[]> list = AFRWorker.RotationOnPort2(delayNs, freqsMHz, sdd22, sdd21, sdd12, sdd11, scc22, scc21, scc12, scc11);
				return new List<Complex[]>(16)
				{
					list[5],
					list[4],
					list[7],
					list[6],
					list[1],
					list[0],
					list[3],
					list[2],
					list[13],
					list[12],
					list[15],
					list[14],
					list[9],
					list[8],
					list[11],
					list[10]
				};
			}
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0006DF20 File Offset: 0x0006C120
		public virtual void DeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)2089287681;
			if (num == 0)
			{
			}
			num = (short)1444390863;
			short num2 = num;
			num = (short)763471823;
			switch (num2 == num)
			{
			default:
				num = (short)162267136;
				num = (short)979042304;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0006DF8C File Offset: 0x0006C18C
		public virtual void UndoDeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)675387808;
			short num2 = num;
			num = (short)811243936;
			switch (num2 == num)
			{
			default:
				num = (short)1430716417;
				if (num == 0)
				{
				}
				num = (short)940703744;
				num = (short)808910848;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0006DFF8 File Offset: 0x0006C1F8
		public virtual void DeembedCalSet(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)2055733249;
			if (num == 0)
			{
			}
			if (!this.theAFR.IsSingleEnded)
			{
				num = (short)1271302465;
				short num2 = num;
				num = (short)351570241;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)219217920;
					num = (short)1620115456;
					if (num == 0)
					{
					}
					break;
				}
				throw new Exception("Only support deembedding s2p from a Cal Set.");
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000684 RID: 1668
		// (set) Token: 0x06000685 RID: 1669
		public abstract string ThruStdFileExtension { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000686 RID: 1670
		public abstract string ThruStdFileFilter { get; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000687 RID: 1671
		// (set) Token: 0x06000688 RID: 1672
		public abstract string ReflectStdFileExtension { get; set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000689 RID: 1673
		public abstract string ReflectStdFileFilter { get; }

		// Token: 0x0600068A RID: 1674 RVA: 0x0006E07C File Offset: 0x0006C27C
		public string GetTemporaryFilePathOf(FixtureNames fixName, string suffix = "")
		{
			short num;
			string text;
			for (;;)
			{
				IL_00:
				num = (short)698155008;
				for (;;)
				{
					text = "s2p";
					num = (short)1668462711;
					short num2 = num;
					num = (short)1964030071;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					}
					num = (short)40763392;
					if (num == 0)
					{
					}
					num = (short)1962278914;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							text = "s4p";
							num = (short)916848641;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_B4;
						case 2:
							if (!this.theAFR.IsSingleEnded)
							{
								num = (short)2051014656;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B4;
						}
						break;
					}
				}
			}
			IL_B4:
			num = (short)4718593;
			if (num == 0)
			{
			}
			return this.theAFR.GetLocalDataFolder() + string.Format("\\afrChan{0}_{1}{2}.{3}", new object[]
			{
				this.theAFR.ChannelNumber,
				fixName.ToString(),
				suffix,
				text
			});
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0006E19C File Offset: 0x0006C39C
		public virtual void SaveFixturesToTempFiles(object object_0 = null)
		{
			short num = (short)1588190380;
			short num2 = num;
			num = (short)821091500;
			switch (num2 == num)
			{
			default:
				num = (short)1644429312;
				break;
			case true:
				break;
			}
			num = (short)22282240;
			if (num == 0)
			{
			}
			num = (short)93782017;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0006E208 File Offset: 0x0006C408
		public void ReverseS2P(string fromS2PFileName, string destS2PFileName)
		{
			short num = (short)1999314659;
			short num2 = num;
			num = (short)803020515;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_FB:
				num = (short)134217729;
				num3 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_3A;
			default:
				num = (short)2105606144;
				goto IL_3A;
			}
			string text2;
			for (;;)
			{
				IL_D5:
				switch (num3)
				{
				case 1:
					goto IL_10F;
				case 2:
					goto IL_EE;
				case 3:
					num = (short)1821573122;
					num3 = (int)((IntPtr)num);
					continue;
				}
				string text = Path.GetExtension(fromS2PFileName).ToUpper();
				text2 = Path.GetExtension(destS2PFileName).ToUpper();
				if (!text.Contains("S2P"))
				{
					goto IL_10F;
				}
				num = (short)878772227;
				num3 = (int)((IntPtr)num);
			}
			IL_EE:
			if (!text2.Contains("S2P"))
			{
				goto IL_FB;
			}
			SParameterDataSet sparameterDataSet = SParameterDataSet.a(fromS2PFileName, false, false, false);
			int num4 = sparameterDataSet.y().k(2);
			int num5 = sparameterDataSet.y().k(1);
			DutPortsMapping dutPortsMapping = new DutPortsMapping(2);
			dutPortsMapping.b(1, num4);
			dutPortsMapping.b(2, num5);
			sparameterDataSet.b(dutPortsMapping);
			this.SaveFixtureFiles_ts10(destS2PFileName, sparameterDataSet, FDYDataFormats.RI);
			return;
			IL_10F:
			throw new ArgumentException("Function ReverseS2P(string, string) can ONLY reverse .s2p file.");
			IL_3A:
			num = (short)615383041;
			if (num == 0)
			{
			}
			num = (short)4587520;
			if (num == 0)
			{
			}
			num = (short)1981874176;
			switch (num)
			{
			default:
				num = (short)884080640;
				num3 = (int)((IntPtr)num);
				goto IL_D5;
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0006E380 File Offset: 0x0006C580
		public string GetFixtureFileExtension()
		{
			short num = (short)493027329;
			if (num == 0)
			{
			}
			num = (short)1728905216;
			num = (short)2074825661;
			short num2 = num;
			num = (short)1996641213;
			switch (num2 == num)
			{
			default:
				num = (short)1367015424;
				if (num == 0)
				{
				}
				return this.GetFixtureFileExtension(this.theAFR.FixtureFileType);
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0006E3FC File Offset: 0x0006C5FC
		public string GetFixtureFileExtension(DataFileTypes dataFormat)
		{
			short num = (short)938147840;
			num = (short)1312227329;
			if (num != 0)
			{
			}
			string result;
			for (;;)
			{
				result = string.Empty;
				num = (short)97845251;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 1:
					case 6:
						return result;
					case 2:
						result = ".cti";
						num = (short)1594359809;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (dataFormat == DataFileTypes.Citifile)
						{
							num = (short)2109407234;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1990131716;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)346030085;
							num2 = (int)((IntPtr)num);
							continue;
						}
						result = ".s4p";
						num = (short)238747648;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						num = (short)2015561397;
						short num3 = num;
						num = (short)323356341;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)1492844544;
							if (num == 0)
							{
							}
							result = ".s2p";
							num = (short)409534470;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0006E53C File Offset: 0x0006C73C
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0006E5AC File Offset: 0x0006C7AC
		public bool NormalizePortZWhenSavingFixtureFiles
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1166025278;
				short num2 = num;
				num = (short)411312702;
				switch (num2 == num)
				{
				default:
					num = (short)538902528;
					break;
				case true:
					break;
				}
				num = (short)159055872;
				if (num == 0)
				{
				}
				num = (short)1727791105;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1003421767;
				short num2 = num;
				num = (short)1553924167;
				switch (num2 == num)
				{
				default:
					num = (short)873922560;
					break;
				case true:
					break;
				}
				num = (short)85458944;
				if (num == 0)
				{
				}
				num = (short)800718849;
				if (num == 0)
				{
				}
				this.bool_0 = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0006E61C File Offset: 0x0006C81C
		public bool PortZSameAsSystemZ0ForAllPorts
		{
			get
			{
				short num = (short)1889861632;
				num = (short)1431633924;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1002897413;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return true;
					case 2:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1684733952;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 3:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)1636630535;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 4:
						goto IL_A7;
					case 5:
					{
						double specifiedZ = this.theAFR.SpecifiedZ0;
						double systemZ = this.theAFR.SystemZ0;
						if (specifiedZ == systemZ)
						{
							num = (short)1835393206;
							short num3 = num;
							num = (short)1898045622;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)1386151936;
								if (num == 0)
								{
								}
								num = (short)1168965638;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						break;
					}
					case 6:
						return true;
					case 7:
						goto IL_15E;
					default:
						goto IL_A7;
					}
					num = (short)933822467;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A7:
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
					{
						num = (short)1657208833;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1228865538;
						num2 = (int)((IntPtr)num);
					}
				}
				return true;
				IL_15E:
				num = (short)299958273;
				if (num == 0)
				{
				}
				return this.MeasuredPortZSameAsSystemZ0ForAllPorts;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0006E7A0 File Offset: 0x0006C9A0
		protected virtual bool MeasuredPortZSameAsSystemZ0ForAllPorts
		{
			get
			{
				short num = (short)415170561;
				if (num == 0)
				{
				}
				num = (short)1315110912;
				num = (short)151079420;
				short num2 = num;
				num = (short)21514748;
				switch (num2 == num)
				{
				default:
					num = (short)356712448;
					if (num == 0)
					{
					}
					return false;
				}
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0006E80C File Offset: 0x0006CA0C
		public string GetFixtureFilePath(FixtureNames fixName, string folder, string baseName, DataFileTypes dataFormat)
		{
			short num = (short)1819364605;
			short num2 = num;
			num = (short)1071598845;
			string str;
			string fixtureFileExtension;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)378929152;
				if (num != 0)
				{
				}
				for (;;)
				{
					str = folder.Trim().TrimEnd(new char[]
					{
						'\\',
						'/'
					}) + "\\" + baseName.Trim();
					fixtureFileExtension = this.GetFixtureFileExtension(dataFormat);
					FixturesNumberOption fixturesNumber = this.theAFR.FixturesNumber;
					num = (short)1081016321;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num = (short)1474691074;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							switch (fixturesNumber)
							{
							case FixturesNumberOption.FixtureA:
								goto IL_123;
							case FixturesNumberOption.FixtureAB:
								num = (short)1646723072;
								num = (short)460783620;
								num3 = (int)((IntPtr)num);
								continue;
							case FixturesNumberOption.FixtureA1B16:
								goto IL_12B;
							default:
								num = (short)617349120;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 2:
							goto IL_13E;
						case 3:
							goto IL_162;
						case 4:
							if (fixName == FixtureNames.FixtureA)
							{
								num = (short)1394933763;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_144;
						}
						break;
					}
				}
				IL_123:
				return str + fixtureFileExtension;
				IL_12B:
				return str + "_" + fixName.GetFixtureNumberString() + fixtureFileExtension;
				IL_13E:
				throw new NotImplementedException();
				IL_144:
				num = (short)1860435969;
				if (num == 0)
				{
				}
				return str + "_2" + fixtureFileExtension;
			}
			IL_162:
			return str + "_1" + fixtureFileExtension;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0006E988 File Offset: 0x0006CB88
		public string GetFixtureAFilePath(string folder, string baseName, DataFileTypes dataFormat)
		{
			short num = (short)1012006281;
			short num2 = num;
			num = (short)365624713;
			switch (num2 == num)
			{
			default:
				num = (short)992083968;
				break;
			case true:
				break;
			}
			num = (short)1360986112;
			if (num == 0)
			{
			}
			num = (short)1857617921;
			if (num == 0)
			{
			}
			return this.GetFixtureFilePath(FixtureNames.FixtureA, folder, baseName, dataFormat);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0006E9FC File Offset: 0x0006CBFC
		public string GetFixtureBFilePath(string folder, string baseName, DataFileTypes dataFormat)
		{
			short num = (short)873914401;
			short num2 = num;
			num = (short)1958862881;
			switch (num2 == num)
			{
			default:
				num = (short)834994176;
				break;
			case true:
				break;
			}
			num = (short)752025601;
			if (num == 0)
			{
			}
			num = (short)1938030592;
			if (num == 0)
			{
			}
			return this.GetFixtureFilePath(FixtureNames.FixtureB, folder, baseName, dataFormat);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0006EA70 File Offset: 0x0006CC70
		public virtual string[] SaveFixtureFiles(string folder, string baseName, DataFileTypes fileType, FDYDataFormats dataFmt, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)66031380;
			short num2 = num;
			num = (short)1592561428;
			switch (num2 == num)
			{
			default:
				num = (short)794427392;
				break;
			case true:
				break;
			}
			num = (short)1349320704;
			if (num == 0)
			{
			}
			num = (short)1469710337;
			if (num == 0)
			{
			}
			throw new Exception("Concrete AFR worker must override.");
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0006EAE4 File Offset: 0x0006CCE4
		public virtual string SaveFixtureAFile(string folder, string baseName, DataFileTypes dataFormat, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)642082449;
			short num2 = num;
			num = (short)2141677201;
			switch (num2 == num)
			{
			default:
				num = (short)1591934976;
				break;
			case true:
				break;
			}
			num = (short)472121344;
			if (num == 0)
			{
			}
			num = (short)1236008961;
			if (num == 0)
			{
			}
			return string.Empty;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0006EB54 File Offset: 0x0006CD54
		public virtual string SaveFixtureBFile(string folder, string baseName, DataFileTypes dataFormat, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)781684954;
			short num2 = num;
			num = (short)302747866;
			switch (num2 == num)
			{
			default:
				num = (short)1850474496;
				break;
			case true:
				break;
			}
			num = (short)521142272;
			if (num == 0)
			{
			}
			num = (short)367984641;
			if (num == 0)
			{
			}
			return string.Empty;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0006EBC4 File Offset: 0x0006CDC4
		protected void SaveFixtureFile(string filePath, SParameterDataSet data, DataFileTypes fileType, FDYDataFormats dataFmt)
		{
			short num;
			switch (fileType)
			{
			case DataFileTypes.TouchStone:
			{
				num = (short)1506442115;
				short num2 = num;
				num = (short)483818371;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2031616001;
					if (num == 0)
					{
					}
					num = (short)793903104;
					if (num == 0)
					{
					}
					this.SaveFixtureFiles_ts10(filePath, data, dataFmt);
					return;
				}
				break;
			}
			case DataFileTypes.TouchStone2:
				this.SaveFixtureFiles_ts20(filePath, data, dataFmt);
				return;
			case DataFileTypes.Citifile:
				this.SaveFixtureFiles_ct(filePath, data, dataFmt);
				return;
			}
			num = (short)1358626816;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0006EC64 File Offset: 0x0006CE64
		protected void SaveFixtureFiles_ts10(string filePath, SParameterDataSet data, FDYDataFormats fdydataFormats_0)
		{
			short num = (short)223739904;
			switch (num)
			{
			default:
			{
				num = (short)123338756;
				int num2 = (int)((IntPtr)num);
				dc dc;
				List<string> list;
				for (;;)
				{
					string text;
					string item;
					int num4;
					double num5;
					switch (num2)
					{
					case 0:
						num = (short)1912012825;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)640483338;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1564803091;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1678901253;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_3F1;
					case 5:
					{
						num = (short)138448898;
						short num3 = num;
						num = (short)1339199490;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_10;
					}
					case 6:
						text = "ZA";
						goto IL_20E;
					case 7:
						fdydataFormats_0 = FDYDataFormats.RI;
						num = (short)1939931156;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 14:
						dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
						dc.i(fdydataFormats_0);
						dc.j(this.theAFR.theIDN);
						list = new List<string>();
						item = string.Format("Automatic Fixture Removal (AFR)", Array.Empty<object>());
						num = (short)869335067;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)1274544154;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (fdydataFormats_0 != FDYDataFormats.DB)
						{
							num = (short)1558052886;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E0;
					case 11:
						if (fdydataFormats_0 != FDYDataFormats.MA)
						{
							num = (short)86310919;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E0;
					case 12:
						goto IL_B9;
					case 13:
						num = (short)935657501;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						list.Add("Warning: Port Z not the same for all ports");
						num = (short)1876754448;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_503;
					case 17:
						num = (short)891027484;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)1384644610;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)319291398;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						text = "Diff. ZA";
						goto IL_20E;
					case 20:
						goto IL_1E0;
					case 21:
						if (!this.PortZSameAsSystemZ0ForAllPorts)
						{
							num = (short)1218379789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_503;
					case 22:
						num = (short)635961355;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (num4 != 2)
						{
							num = (short)601292809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						dc.i(c2.f());
						num = (short)2096037902;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						num5 = this.theAFR.CalculatedFixtureChars[0].ZSe;
						break;
					case 25:
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)82706449;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)895418392;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (num4 != 4)
						{
							num = (short)894369795;
							num2 = (int)((IntPtr)num);
							continue;
						}
						dc.i(c2.e());
						num = (short)431226888;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (this.theAFR.IsOnePortCharacterization)
						{
							num = (short)1715929088;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B9;
					case 28:
						num5 = this.theAFR.CalculatedFixtureChars[0].ZDiff;
						break;
					case 29:
						num = (short)265420801;
						if (num == 0)
						{
						}
						if (!this.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)1152122895;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_503;
					default:
						goto IL_3F1;
					}
					double num6 = num5;
					num = (short)1258553362;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B9:
					list.Add(item);
					num = (short)437321749;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E0:
					dc = new dc();
					num4 = data.y().r();
					num = (short)261095447;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3F1:
					if (fdydataFormats_0 != FDYDataFormats.RI)
					{
						num = (short)1326841857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E0;
					IL_20E:
					string arg = text;
					item = string.Format("Automatic Fixture Removal (AFR) {0}:{1}, Gate Position:{2}", arg, num6, this.theAFR.CalculatedFixtureChars[0].GateStopA11 / 2.0);
					num = (short)686161932;
					num2 = (int)((IntPtr)num);
				}
				Block_10:
				num = (short)730791936;
				num = (short)2083258368;
				if (num == 0)
				{
				}
				throw new Exception("Failed to save touchstone 1.0 file: cannot know ports number.");
				IL_503:
				dc.i(list.ToArray());
				dc.i(filePath, data);
				return;
			}
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0006F188 File Offset: 0x0006D388
		protected void SaveFixtureFiles_ts20(string filePath, SParameterDataSet data, FDYDataFormats fdydataFormats_0)
		{
			short num = (short)1699151872;
			int num2 = (int)((IntPtr)num);
			da da;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_1AE;
				case 1:
				case 8:
					goto IL_211;
				case 2:
					num = (short)602406925;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					break;
				case 4:
				{
					num = (short)699021836;
					short num3 = num;
					num = (short)1799109132;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A9;
					default:
						num = (short)1759969280;
						if (num == 0)
						{
						}
						num = (short)1244200966;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
					if (num4 != 2)
					{
						num = (short)1336737796;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1178664961;
					if (num == 0)
					{
					}
					da.j(c2.f());
					num = (short)249167880;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (num4 != 4)
					{
						num = (short)169476103;
						num2 = (int)((IntPtr)num);
						continue;
					}
					da.j(c2.e());
					num = (short)993918977;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_A9;
				case 9:
					fdydataFormats_0 = FDYDataFormats.RI;
					num = (short)156631043;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)1203896331;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (fdydataFormats_0 != FDYDataFormats.DB)
					{
						num = (short)343736322;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 12:
					goto IL_206;
				case 13:
					if (fdydataFormats_0 != FDYDataFormats.MA)
					{
						num = (short)1932328969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_1AE;
				}
				IL_2F:
				num = (short)1234763776;
				da = new da();
				num4 = data.y().r();
				num = (short)594477061;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A9:
				num = (short)1892220940;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1AE:
				if (fdydataFormats_0 == FDYDataFormats.RI)
				{
					goto IL_2F;
				}
				num = (short)146669578;
				num2 = (int)((IntPtr)num);
			}
			IL_206:
			throw new Exception("Failed to save touchstone 2.0 file: cannot know ports number.");
			IL_211:
			da.j(SParameterFrequencyUnit.MHz);
			da.j(fdydataFormats_0);
			da.k(this.theAFR.theIDN);
			da.j(new string[]
			{
				"Automatic Fixture Removal (AFR)"
			});
			da.j(filePath, data);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0006F3E4 File Offset: 0x0006D5E4
		protected void SaveFixtureFiles_ct(string filePath, SParameterDataSet data, FDYDataFormats fdydataFormats_0)
		{
			short num = (short)1708149939;
			short num2 = num;
			num = (short)1210404019;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_F8:
				num = (short)645136388;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)2054029312;
				if (num == 0)
				{
				}
				num = (short)1328152579;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_F8;
				case 1:
					if (fdydataFormats_0 != FDYDataFormats.DB)
					{
						num = (short)98172928;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_114;
				case 2:
					num = (short)2147287041;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
					if (fdydataFormats_0 != FDYDataFormats.MA)
					{
						num = (short)1627062277;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_114;
				case 5:
					fdydataFormats_0 = FDYDataFormats.RI;
					num = (short)528089094;
					num3 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_10B;
				}
				num = (short)1600454657;
				if (num == 0)
				{
				}
				if (fdydataFormats_0 == FDYDataFormats.RI)
				{
					goto IL_114;
				}
				num = (short)634191874;
				num3 = (int)((IntPtr)num);
			}
			IL_10B:
			num = (short)1460928512;
			IL_114:
			c0 c = new c0();
			c.d("AFR");
			c.e(this.theAFR.theIDN);
			c.d(new List<string>
			{
				"Automatic Fixture Removal (AFR)"
			}.ToArray());
			c.d(filePath, data);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0006F54C File Offset: 0x0006D74C
		protected void Save_ts10_SE_Port1(string filePath, double[] freqs, Complex[] complex_0, double double_0)
		{
			short num = (short)210883878;
			short num2 = num;
			num = (short)1868354854;
			switch (num2 == num)
			{
			default:
				num = (short)1017053184;
				break;
			case true:
				break;
			}
			num = (short)1093533696;
			if (num == 0)
			{
			}
			num = (short)430374913;
			if (num == 0)
			{
			}
			AFRWorker.Save_ts10_SE_Port1(filePath, freqs, complex_0, double_0, this.theAFR.theIDN);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0006F5CC File Offset: 0x0006D7CC
		protected static void Save_ts10_SE_Port1(string filePath, double[] freqs, Complex[] complex_0, double double_0, string string_0)
		{
			dc dc;
			for (;;)
			{
				IL_00:
				short num = (short)768016384;
				for (;;)
				{
					num = (short)545128449;
					if (num != 0)
					{
					}
					dc = new dc();
					dc.i(c2.g());
					dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
					dc.i(FDYDataFormats.RI);
					num = (short)2136151225;
					short num2 = num;
					num = (short)1087313081;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					default:
					{
						num = (short)1344471040;
						if (num == 0)
						{
						}
						num = (short)1635123200;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (string.IsNullOrWhiteSpace(string_0))
								{
									num = (short)1030488066;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_EF;
							case 1:
								goto IL_EF;
							case 2:
								string_0 = "Keysight Technologies,N00000,MY00000000,A.00.00.00";
								num = (short)1618935809;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						break;
					}
					}
				}
			}
			IL_EF:
			dc.j(string_0);
			dc.i(new string[]
			{
				"Automatic Fixture Removal (AFR)"
			});
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(double_0);
			sparameterDataSet.a(freqs, "MHz");
			sparameterDataSet.a(new c6("S11", complex_0), false);
			dc.i(filePath, sparameterDataSet);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0006F718 File Offset: 0x0006D918
		protected void Save_ts10_SE_Port12(string filePath, double[] freqsMHz, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, double double_0)
		{
			short num = (short)1702474894;
			short num2 = num;
			num = (short)992851086;
			switch (num2 == num)
			{
			default:
				num = (short)1574699008;
				break;
			case true:
				break;
			}
			num = (short)327417857;
			if (num == 0)
			{
			}
			num = (short)1970143232;
			if (num == 0)
			{
			}
			AFRWorker.Save_ts10_SE_Port12(filePath, freqsMHz, complex_0, complex_1, complex_2, complex_3, double_0, this.theAFR.theIDN);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0006F79C File Offset: 0x0006D99C
		protected static void Save_ts10_SE_Port12(string filePath, double[] freqsMHz, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, double double_0, string string_0)
		{
			dc dc;
			for (;;)
			{
				IL_00:
				short num = (short)547356672;
				for (;;)
				{
					dc = new dc();
					dc.i(c2.f());
					dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
					dc.i(FDYDataFormats.RI);
					num = (short)470616895;
					short num2 = num;
					num = (short)2134313791;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					}
					num = (short)1106771968;
					if (num == 0)
					{
					}
					num = (short)1591869440;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (string.IsNullOrWhiteSpace(string_0))
							{
								num = (short)1446576129;
								if (num == 0)
								{
								}
								num = (short)1629880322;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_EC;
						case 1:
							goto IL_EC;
						case 2:
							string_0 = "Keysight Technologies,N00000,MY00000000,A.00.00.00";
							num = (short)979566593;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_EC:
			dc.j(string_0);
			dc.i(new string[]
			{
				"Automatic Fixture Removal (AFR)"
			});
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(double_0);
			sparameterDataSet.a(freqsMHz, "MHz");
			sparameterDataSet.a(new c6("S11", complex_0), false);
			sparameterDataSet.a(new c6("S12", complex_1), false);
			sparameterDataSet.a(new c6("S21", complex_2), false);
			sparameterDataSet.a(new c6("S22", complex_3), false);
			dc.i(filePath, sparameterDataSet);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0006F920 File Offset: 0x0006DB20
		protected static void Save_ts10_SE_Port1234(string filePath, double[] freqsMHz, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, Complex[] complex_4, Complex[] complex_5, Complex[] complex_6, Complex[] complex_7, Complex[] complex_8, Complex[] complex_9, Complex[] complex_10, Complex[] complex_11, Complex[] complex_12, Complex[] complex_13, Complex[] complex_14, Complex[] complex_15, double double_0, string string_0)
		{
			short num;
			dc dc;
			for (;;)
			{
				IL_00:
				num = (short)294846464;
				for (;;)
				{
					dc = new dc();
					dc.i(c2.e());
					dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
					dc.i(FDYDataFormats.RI);
					num = (short)1756896707;
					short num2 = num;
					num = (short)849681859;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					}
					num = (short)682819584;
					if (num == 0)
					{
					}
					num = (short)174194688;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (string.IsNullOrWhiteSpace(string_0))
							{
								num = (short)862978050;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_DB;
						case 1:
							goto IL_DB;
						case 2:
							string_0 = "Keysight Technologies,N00000,MY00000000,A.00.00.00";
							num = (short)1126367233;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
			}
			IL_DB:
			num = (short)1823539201;
			if (num == 0)
			{
			}
			dc.j(string_0);
			dc.i(new string[]
			{
				"Automatic Fixture Removal (AFR)"
			});
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(double_0);
			sparameterDataSet.a(freqsMHz, "MHz");
			sparameterDataSet.a(new c6("S11", complex_0), false);
			sparameterDataSet.a(new c6("S12", complex_1), false);
			sparameterDataSet.a(new c6("S13", complex_2), false);
			sparameterDataSet.a(new c6("S14", complex_3), false);
			sparameterDataSet.a(new c6("S21", complex_4), false);
			sparameterDataSet.a(new c6("S22", complex_5), false);
			sparameterDataSet.a(new c6("S23", complex_6), false);
			sparameterDataSet.a(new c6("S24", complex_7), false);
			sparameterDataSet.a(new c6("S31", complex_8), false);
			sparameterDataSet.a(new c6("S32", complex_9), false);
			sparameterDataSet.a(new c6("S33", complex_10), false);
			sparameterDataSet.a(new c6("S34", complex_11), false);
			sparameterDataSet.a(new c6("S41", complex_12), false);
			sparameterDataSet.a(new c6("S42", complex_13), false);
			sparameterDataSet.a(new c6("S43", complex_14), false);
			sparameterDataSet.a(new c6("S44", complex_15), false);
			dc.i(filePath, sparameterDataSet);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0006FB88 File Offset: 0x0006DD88
		private void method_17(string string_0, double[] double_0, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, double double_1)
		{
			short num = (short)819789825;
			if (num == 0)
			{
			}
			num = (short)2035154944;
			num = (short)1283086934;
			short num2 = num;
			num = (short)1355373142;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1114112;
				if (num == 0)
				{
				}
				dc dc = new dc();
				dc.i(c2.d());
				dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
				dc.i(FDYDataFormats.RI);
				dc.j(this.theAFR.theIDN);
				dc.i(new string[]
				{
					"Automatic Fixture Removal (AFR)",
					"Balanced Topology: BBAL"
				});
				SParameterDataSet sparameterDataSet = new SParameterDataSet();
				sparameterDataSet.a(double_1);
				sparameterDataSet.a(double_0, "MHz");
				sparameterDataSet.a(new c6("Sdd11", complex_0), false);
				sparameterDataSet.a(new c6("Sdc11", complex_1), false);
				sparameterDataSet.a(new c6("Scd11", complex_2), false);
				sparameterDataSet.a(new c6("Scc11", complex_3), false);
				dc.i(string_0, sparameterDataSet);
				return;
			}
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0006FCB8 File Offset: 0x0006DEB8
		private void method_18(string string_0, double[] double_0, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, Complex[] complex_4, Complex[] complex_5, Complex[] complex_6, Complex[] complex_7, Complex[] complex_8, Complex[] complex_9, Complex[] complex_10, Complex[] complex_11, Complex[] complex_12, Complex[] complex_13, Complex[] complex_14, Complex[] complex_15, double double_1)
		{
			short num = (short)304345393;
			short num2 = num;
			num = (short)1926623537;
			switch (num2 == num)
			{
			default:
				num = (short)1201209344;
				break;
			case true:
				break;
			}
			num = (short)466550785;
			if (num == 0)
			{
			}
			num = (short)198639616;
			if (num == 0)
			{
			}
			dc dc = new dc();
			dc.i(c2.c());
			dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
			dc.i(FDYDataFormats.RI);
			dc.j(this.theAFR.theIDN);
			dc.i(new string[]
			{
				"Automatic Fixture Removal (AFR)",
				"Balanced Topology: BBAL"
			});
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(double_1);
			sparameterDataSet.a(double_0, "MHz");
			sparameterDataSet.a(new c6("Sdd11", complex_0), false);
			sparameterDataSet.a(new c6("Sdc11", complex_1), false);
			sparameterDataSet.a(new c6("Sdd12", complex_2), false);
			sparameterDataSet.a(new c6("Sdc12", complex_3), false);
			sparameterDataSet.a(new c6("Scd11", complex_4), false);
			sparameterDataSet.a(new c6("Scc11", complex_5), false);
			sparameterDataSet.a(new c6("Scd12", complex_6), false);
			sparameterDataSet.a(new c6("Scc12", complex_7), false);
			sparameterDataSet.a(new c6("Sdd21", complex_8), false);
			sparameterDataSet.a(new c6("Sdc21", complex_9), false);
			sparameterDataSet.a(new c6("Sdd22", complex_10), false);
			sparameterDataSet.a(new c6("Sdc22", complex_11), false);
			sparameterDataSet.a(new c6("Scd21", complex_12), false);
			sparameterDataSet.a(new c6("Scc21", complex_13), false);
			sparameterDataSet.a(new c6("Scd22", complex_14), false);
			sparameterDataSet.a(new c6("Scc22", complex_15), false);
			dc.i(string_0, sparameterDataSet);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0006FECC File Offset: 0x0006E0CC
		private void method_19(string string_0, double[] double_0, List<BalThruDataArgs> list_0, double double_1)
		{
			short num = (short)158400512;
			switch (num)
			{
			default:
			{
				num = (short)519176192;
				dc dc;
				SParameterDataSet sparameterDataSet;
				for (;;)
				{
					int count = list_0.Count;
					int num2 = 2 * count;
					dc = new dc();
					dc.i(c2.i(num2));
					dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
					dc.i(FDYDataFormats.RI);
					string text = this.theAFR.theIDN;
					num = (short)1172832256;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)1789788161;
						if (num != 0)
						{
						}
						int num4;
						int num5;
						int num6;
						int num8;
						Complex[] array;
						switch (num3)
						{
						case 0:
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)1522925579;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_827;
						case 1:
							goto IL_4FC;
						case 2:
						case 13:
							num = (short)890175489;
							num3 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_94E;
						case 4:
						{
							Complex[] sdd = list_0[num4].Sdd11;
							Complex[] sdd2 = list_0[num4].Sdd12;
							Complex[] sdc = list_0[num4].Sdc11;
							Complex[] sdc2 = list_0[num4].Sdc12;
							Complex[] sdd3 = list_0[num4].Sdd21;
							Complex[] sdd4 = list_0[num4].Sdd22;
							Complex[] sdc3 = list_0[num4].Sdc21;
							Complex[] sdc4 = list_0[num4].Sdc22;
							Complex[] scd = list_0[num4].Scd11;
							Complex[] scd2 = list_0[num4].Scd12;
							Complex[] scc = list_0[num4].Scc11;
							Complex[] scc2 = list_0[num4].Scc12;
							Complex[] scd3 = list_0[num4].Scd21;
							Complex[] scd4 = list_0[num4].Scd22;
							Complex[] scc3 = list_0[num4].Scc21;
							Complex[] scc4 = list_0[num4].Scc22;
							string text2 = string.Format("Sdd{0}{1}", num5, num5);
							string text3 = string.Format("Sdc{0}{1}", num5, num5);
							string text4 = string.Format("Sdd{0}{1}", num5, num6);
							string text5 = string.Format("Sdc{0}{1}", num5, num6);
							string text6 = string.Format("Sdd{0}{1}", num6, num5);
							string text7 = string.Format("Sdc{0}{1}", num6, num5);
							string text8 = string.Format("Sdc{0}{1}", num6, num6);
							string text9 = string.Format("Sdd{0}{1}", num6, num6);
							string text10 = string.Format("Scd{0}{1}", num5, num5);
							string text11 = string.Format("Scc{0}{1}", num5, num5);
							string text12 = string.Format("Scc{0}{1}", num5, num6);
							string text13 = string.Format("Scd{0}{1}", num5, num6);
							string text14 = string.Format("Scd{0}{1}", num6, num5);
							string text15 = string.Format("Scc{0}{1}", num6, num5);
							string text16 = string.Format("Scd{0}{1}", num6, num6);
							string text17 = string.Format("Scc{0}{1}", num6, num6);
							sparameterDataSet.a(new c6(text2, sdd), false);
							sparameterDataSet.a(new c6(text3, sdc), false);
							sparameterDataSet.a(new c6(text4, sdd2), false);
							sparameterDataSet.a(new c6(text5, sdc2), false);
							sparameterDataSet.a(new c6(text6, sdd3), false);
							sparameterDataSet.a(new c6(text7, sdc3), false);
							sparameterDataSet.a(new c6(text9, sdd4), false);
							sparameterDataSet.a(new c6(text8, sdc4), false);
							sparameterDataSet.a(new c6(text10, scd), false);
							sparameterDataSet.a(new c6(text11, scc), false);
							sparameterDataSet.a(new c6(text13, scd2), false);
							sparameterDataSet.a(new c6(text12, scc2), false);
							sparameterDataSet.a(new c6(text14, scd3), false);
							sparameterDataSet.a(new c6(text15, scc3), false);
							sparameterDataSet.a(new c6(text16, scd4), false);
							sparameterDataSet.a(new c6(text17, scc4), false);
							num4++;
							num = (short)908066830;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 5:
						{
							int num7 = num6 + 1;
							num = (short)1733689351;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (num4 >= count)
							{
								num = (short)352911363;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num5 = 2 * num4 + 1;
							num6 = num5 + 1;
							num8 = 1;
							num = (short)1568538626;
							num3 = (int)((IntPtr)num);
							continue;
						case 7:
						{
							num = (short)2034167468;
							short num9 = num;
							num = (short)1311305388;
							switch ((num9 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_4FC;
							default:
								num = (short)1699282944;
								if (num != 0)
								{
									goto IL_8A2;
								}
								goto IL_8A2;
							}
							break;
						}
						case 8:
						case 14:
							num = (short)172032006;
							num3 = (int)((IntPtr)num);
							continue;
						case 9:
						{
							int num7;
							if (num7 > num2)
							{
								num = (short)1966342148;
								num3 = (int)((IntPtr)num);
								continue;
							}
							int num10 = num7;
							string text18 = string.Format("Sdd{0}{1}", num5, num10);
							string text19 = string.Format("Sdc{0}{1}", num5, num10);
							string text20 = string.Format("Sdd{0}{1}", num6, num10);
							string text21 = string.Format("Sdc{0}{1}", num6, num10);
							string text22 = string.Format("Scd{0}{1}", num5, num10);
							string text23 = string.Format("Scc{0}{1}", num5, num10);
							string text24 = string.Format("Scd{0}{1}", num6, num10);
							string text25 = string.Format("Scc{0}{1}", num6, num10);
							sparameterDataSet.a(new c6(text18, array), false);
							sparameterDataSet.a(new c6(text19, array), false);
							sparameterDataSet.a(new c6(text20, array), false);
							sparameterDataSet.a(new c6(text21, array), false);
							sparameterDataSet.a(new c6(text22, array), false);
							sparameterDataSet.a(new c6(text23, array), false);
							sparameterDataSet.a(new c6(text24, array), false);
							sparameterDataSet.a(new c6(text25, array), false);
							num7++;
							num = (short)1704067084;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 10:
							goto IL_827;
						case 11:
							text = "Keysight Technologies,N00000,MY00000000,A.00.00.00";
							num = (short)1247805450;
							num3 = (int)((IntPtr)num);
							continue;
						case 12:
							goto IL_8A2;
						}
						break;
						IL_4FC:
						if (num8 >= num5)
						{
							num = (short)1628241925;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num11 = num8;
						string text26 = string.Format("Sdd{0}{1}", num5, num11);
						string text27 = string.Format("Sdc{0}{1}", num5, num11);
						string text28 = string.Format("Sdd{0}{1}", num6, num11);
						string text29 = string.Format("Sdc{0}{1}", num6, num11);
						string text30 = string.Format("Scd{0}{1}", num5, num11);
						string text31 = string.Format("Scc{0}{1}", num5, num11);
						string text32 = string.Format("Scd{0}{1}", num6, num11);
						string text33 = string.Format("Scc{0}{1}", num6, num11);
						sparameterDataSet.a(new c6(text26, array), false);
						sparameterDataSet.a(new c6(text27, array), false);
						sparameterDataSet.a(new c6(text28, array), false);
						sparameterDataSet.a(new c6(text29, array), false);
						sparameterDataSet.a(new c6(text30, array), false);
						sparameterDataSet.a(new c6(text31, array), false);
						sparameterDataSet.a(new c6(text32, array), false);
						sparameterDataSet.a(new c6(text33, array), false);
						num8++;
						num = (short)1897463821;
						num3 = (int)((IntPtr)num);
						continue;
						IL_827:
						dc.j(text);
						dc.i(new string[]
						{
							"Automatic Fixture Removal (AFR)",
							"Balanced Topology: BBAL"
						});
						sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.a(double_1);
						sparameterDataSet.a(double_0, "MHz");
						array = new Complex[double_0.Length];
						num4 = 0;
						num = (short)1990393864;
						num3 = (int)((IntPtr)num);
						continue;
						IL_8A2:
						num = (short)256114697;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_94E:
				dc.i(string_0, sparameterDataSet);
				return;
			}
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00070830 File Offset: 0x0006EA30
		private void method_20(string string_0, double[] double_0, List<SeThruDataArgs> list_0, double double_1)
		{
			short num = (short)677380096;
			switch (num)
			{
			default:
			{
				num = (short)1938161664;
				dc dc;
				SParameterDataSet sparameterDataSet;
				for (;;)
				{
					dc = new dc();
					dc.i(c2.f());
					dc.i(UserSettings.Instance.SaveFixture.FixtureFileFrequencyUnit);
					dc.i(FDYDataFormats.RI);
					string text = this.theAFR.theIDN;
					num = (short)1605173248;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num3;
						int num4;
						int count;
						int num7;
						int num9;
						Complex[] array;
						switch (num2)
						{
						case 0:
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)1944453131;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_8C;
						case 1:
							goto IL_1CD;
						case 2:
						case 13:
							num = (short)1179516929;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_47F;
						case 4:
						{
							Complex[] s = list_0[num3].S11;
							Complex[] s2 = list_0[num3].S12;
							Complex[] s3 = list_0[num3].S21;
							Complex[] s4 = list_0[num3].S22;
							string text2 = string.Format("S{0}{1}", num4, num4);
							int num5;
							string text3 = string.Format("S{0}{1}", num4, num5);
							string text4 = string.Format("S{0}{1}", num5, num4);
							string text5 = string.Format("S{0}{1}", num5, num5);
							sparameterDataSet.a(new c6(text2, s), false);
							sparameterDataSet.a(new c6(text3, s2), false);
							sparameterDataSet.a(new c6(text4, s3), false);
							sparameterDataSet.a(new c6(text5, s4), false);
							num3++;
							num = (short)479592462;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
						{
							int num5;
							int num6 = num5 + 1;
							num = (short)1985150983;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							if (num3 >= count)
							{
								num = (short)866058243;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)638320641;
							if (num == 0)
							{
							}
							num4 = 2 * num3 + 1;
							int num5 = num4 + 1;
							num7 = 1;
							num = (short)361889794;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
						{
							num = (short)1493896596;
							short num8 = num;
							num = (short)2015628692;
							switch ((num8 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1CD;
							default:
								num = (short)1844772864;
								if (num != 0)
								{
									goto IL_58;
								}
								goto IL_58;
							}
							break;
						}
						case 8:
						case 14:
							num = (short)1970143238;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
						{
							int num6;
							if (num6 > num9)
							{
								num = (short)572719108;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num10 = num6;
							string text6 = string.Format("S{0}{1}", num4, num10);
							int num5;
							string text7 = string.Format("S{0}{1}", num5, num10);
							sparameterDataSet.a(new c6(text6, array), false);
							sparameterDataSet.a(new c6(text7, array), false);
							num6++;
							num = (short)556335116;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 10:
							goto IL_8C;
						case 11:
							text = "Keysight Technologies,N00000,MY00000000,A.00.00.00";
							num = (short)1141637130;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							goto IL_58;
						}
						break;
						IL_58:
						num = (short)2049179657;
						num2 = (int)((IntPtr)num);
						continue;
						IL_8C:
						dc.j(text);
						dc.i(new string[]
						{
							"Automatic Fixture Removal (AFR)"
						});
						sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.a(double_1);
						sparameterDataSet.a(double_0, "MHz");
						count = list_0.Count;
						num9 = 2 * count;
						array = new Complex[double_0.Length];
						num3 = 0;
						num = (short)982188040;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1CD:
						if (num7 >= num4)
						{
							num = (short)865861637;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							int num11 = num7;
							string text8 = string.Format("S{0}{1}", num4, num11);
							int num5;
							string text9 = string.Format("S{0}{1}", num5, num11);
							sparameterDataSet.a(new c6(text8, array), false);
							sparameterDataSet.a(new c6(text9, array), false);
							num7++;
							num = (short)378667021;
							num2 = (int)((IntPtr)num);
						}
					}
				}
				IL_47F:
				dc.i(string_0, sparameterDataSet);
				return;
			}
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00070CC4 File Offset: 0x0006EEC4
		// Note: this type is marked as 'beforefieldinit'.
		static AFRWorker()
		{
			short num = (short)1519124481;
			if (num == 0)
			{
			}
			num = (short)1847590912;
			num = (short)2019406558;
			short num2 = num;
			num = (short)1398387422;
			switch (num2 == num)
			{
			default:
				num = (short)2086010880;
				if (num == 0)
				{
				}
				AFRWorker.fineTuner_0 = null;
				AFRWorker.FINE_TUNING_FIXTURE_FILE_SUFFIX = "_wo_dut_meas";
				return;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00070D40 File Offset: 0x0006EF40
		[CompilerGenerated]
		private void method_21(object object_0)
		{
			short num = (short)1460712797;
			short num2 = num;
			num = (short)336377181;
			switch (num2 == num)
			{
			default:
				num = (short)442826752;
				break;
			case true:
				break;
			}
			num = (short)309526528;
			if (num == 0)
			{
			}
			num = (short)17956865;
			if (num == 0)
			{
			}
			this.method_1();
		}

		// Token: 0x040001CA RID: 458
		private const int int_0 = 100001;

		// Token: 0x040001CB RID: 459
		protected readonly AutoFixtureRemoval theAFR;

		// Token: 0x040001CC RID: 460
		public double[] _freqMHz;

		// Token: 0x040001CD RID: 461
		private static FineTuner fineTuner_0;

		// Token: 0x040001CE RID: 462
		protected static string FINE_TUNING_FIXTURE_FILE_SUFFIX;

		// Token: 0x040001CF RID: 463
		public bool ImpedanceIterationIsOngoing;

		// Token: 0x040001D0 RID: 464
		public int ImpedanceIterationCount;

		// Token: 0x040001D1 RID: 465
		public FixtureNames ImpedanceIterationFixtureName = FixtureNames.FixtureA1;

		// Token: 0x040001D2 RID: 466
		public bool ImpedanceIterationResetData;

		// Token: 0x040001D3 RID: 467
		public bool ImpedanceIterationProcessFarEnd;

		// Token: 0x040001D4 RID: 468
		public int ImpedanceIterationThruLengthMultiplier = 10;

		// Token: 0x040001D5 RID: 469
		[CompilerGenerated]
		private bool bool_0;
	}
}
