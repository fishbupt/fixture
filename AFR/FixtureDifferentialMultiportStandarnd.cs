using System;
using System.Collections.Generic;
using AFR.Data;

namespace AFR
{
	// Token: 0x0200008A RID: 138
	public class FixtureDifferentialMultiportStandarnd : FixtureStandard
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x00002525 File Offset: 0x00000725
		public FixtureDifferentialMultiportStandarnd(FixtureNames fixName, StandardTypes stdType, int portsNum) : base(fixName, stdType)
		{
			this.portsNum = portsNum;
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0009A058 File Offset: 0x00098258
		public int PortsCount
		{
			get
			{
				short num = (short)1047844666;
				short num2 = num;
				num = (short)355260218;
				switch (num2 == num)
				{
				default:
					num = (short)1603534849;
					if (num == 0)
					{
					}
					num = (short)614072320;
					if (num == 0)
					{
					}
					num = (short)919535616;
					return this.portsNum;
				}
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0009A0C8 File Offset: 0x000982C8
		public void fillMultiportThruCollection(SParameterDataSet sparameterDataSet_0)
		{
			short num = (short)1968308224;
			switch (num)
			{
			}
			string text5;
			string text8;
			string text9;
			string text10;
			string text11;
			string text12;
			string text13;
			string text14;
			for (;;)
			{
				int num2 = this.PortsCount / 4;
				this.list_0.Clear();
				int num3 = 0;
				num = (short)1447166015;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					int num5;
					object obj;
					string text2;
					int num6;
					string text3;
					string text4;
					int num7;
					int num8;
					int num9;
					string text6;
					string text7;
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					int num11;
					int num10;
					string text15;
					string text16;
					string text17;
					object obj2;
					object obj3;
					string text18;
					switch (num4)
					{
					case 0:
						num = (short)1671757864;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_811;
					case 2:
						text = "";
						goto IL_352;
					case 3:
						goto IL_B80;
					case 4:
						if (!sparameterDataSet_0.e())
						{
							num = (short)1976500236;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA7;
					case 5:
						num = (short)1548353608;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
						obj = num5;
						goto IL_854;
					case 7:
						text2 = "_";
						goto IL_D72;
					case 8:
						if (num6 <= 9)
						{
							num = (short)1661337618;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)31064142;
						num4 = (int)((IntPtr)num);
						continue;
					case 9:
						text3 = "_";
						goto IL_26;
					case 10:
						text4 = "";
						goto IL_7B8;
					case 11:
						num5 = 4 * num3 + 1;
						num7 = 4 * num3 + 2;
						num8 = 4 * num3 + 3;
						num9 = 4 * num3 + 4;
						num = (short)1639776271;
						num4 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						bool flag = false;
						num = (short)1203109904;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						goto IL_1098;
					case 14:
						if (!sparameterDataSet_0.e(text5))
						{
							num = (short)738066459;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)474873885;
						num4 = (int)((IntPtr)num);
						continue;
					case 15:
						if (num5 <= 9)
						{
							num = (short)339017728;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1299578948;
						num4 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_DA7;
					case 17:
						text2 = "";
						goto IL_D72;
					case 18:
						num = (short)277872685;
						num4 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)38142006;
						num4 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)2043936770;
						num4 = (int)((IntPtr)num);
						continue;
					case 21:
						text6 = "_";
						goto IL_63E;
					case 22:
						if (num9 <= 9)
						{
							num = (short)191561747;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1821835285;
						num4 = (int)((IntPtr)num);
						continue;
					case 23:
						text7 = "_";
						goto IL_B2C;
					case 24:
						if (!sparameterDataSet_0.e(text8))
						{
							num = (short)1390346266;
							num4 = (int)((IntPtr)num);
							continue;
						}
						fixtureDifferentialThruStandard.Freq = sparameterDataSet_0.a(SParameterFrequencyUnit.MHz);
						fixtureDifferentialThruStandard.Sdd11 = sparameterDataSet_0.a(text9, true).p();
						fixtureDifferentialThruStandard.Sdd12 = sparameterDataSet_0.a(text10, true).p();
						fixtureDifferentialThruStandard.Sdd21 = sparameterDataSet_0.a(text11, true).p();
						fixtureDifferentialThruStandard.Sdd22 = sparameterDataSet_0.a(text5, true).p();
						fixtureDifferentialThruStandard.Scc11 = sparameterDataSet_0.a(text12, true).p();
						fixtureDifferentialThruStandard.Scc12 = sparameterDataSet_0.a(text13, true).p();
						fixtureDifferentialThruStandard.Scc21 = sparameterDataSet_0.a(text14, true).p();
						fixtureDifferentialThruStandard.Scc22 = sparameterDataSet_0.a(text8, true).p();
						num = (short)1424359475;
						num4 = (int)((IntPtr)num);
						continue;
					case 25:
						goto IL_A6C;
					case 26:
						goto IL_10AA;
					case 27:
						goto IL_10BC;
					case 28:
						num = (short)701628448;
						num4 = (int)((IntPtr)num);
						continue;
					case 29:
						if (!sparameterDataSet_0.e(text12))
						{
							num = (short)324927523;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1858469931;
						num4 = (int)((IntPtr)num);
						continue;
					case 30:
						num10 = num11;
						goto IL_186;
					case 31:
						if (!sparameterDataSet_0.c())
						{
							num = (short)334037058;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B80;
					case 32:
						text7 = "";
						goto IL_B2C;
					case 33:
						if (!sparameterDataSet_0.e(text11))
						{
							num = (short)497025071;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1703673870;
						num4 = (int)((IntPtr)num);
						continue;
					case 34:
						if (!sparameterDataSet_0.e(text9))
						{
							num = (short)1497235469;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)975110201;
						num4 = (int)((IntPtr)num);
						continue;
					case 35:
						goto IL_10CE;
					case 36:
						if (num5 <= num7)
						{
							num = (short)186515523;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)880607238;
						num4 = (int)((IntPtr)num);
						continue;
					case 37:
						return;
					case 38:
					{
						if (num3 >= num2)
						{
							num = (short)1472266277;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)73992331;
						short num12 = num;
						num = (short)1845430411;
						switch ((num12 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_A6C;
						default:
							num = (short)515244032;
							if (num == 0)
							{
							}
							fixtureDifferentialThruStandard = new FixtureDifferentialThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
							num = (short)284950589;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 39:
						num = (short)785383479;
						num4 = (int)((IntPtr)num);
						continue;
					case 40:
						text15 = "";
						goto IL_2E4;
					case 41:
						text16 = "";
						goto IL_541;
					case 42:
						num = (short)422051870;
						num4 = (int)((IntPtr)num);
						continue;
					case 43:
						if (!sparameterDataSet_0.e(text13))
						{
							num = (short)664141900;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)954597445;
						num4 = (int)((IntPtr)num);
						continue;
					case 44:
						if (num7 <= num8)
						{
							num = (short)869007385;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)846135342;
						num4 = (int)((IntPtr)num);
						continue;
					case 45:
						text17 = "";
						goto IL_FF;
					case 46:
						obj2 = num7;
						goto IL_41E;
					case 47:
						goto IL_10E1;
					case 48:
						obj = num7;
						goto IL_854;
					case 49:
						return;
					case 50:
						obj3 = num8;
						goto IL_578;
					case 51:
					{
						bool flag;
						if (flag)
						{
							num = (short)293339147;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_811;
					}
					case 52:
						text18 = "_";
						goto IL_1FA;
					case 53:
						text4 = "_";
						goto IL_7B8;
					case 54:
						text6 = "";
						goto IL_63E;
					case 55:
						obj3 = num9;
						goto IL_578;
					case 56:
						text16 = "_";
						goto IL_541;
					case 57:
						if (!sparameterDataSet_0.e(text10))
						{
							num = (short)754253899;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)296747041;
						num4 = (int)((IntPtr)num);
						continue;
					case 58:
						num = (short)1976041489;
						num4 = (int)((IntPtr)num);
						continue;
					case 59:
						obj2 = num8;
						goto IL_41E;
					case 60:
						num = (short)696451082;
						num4 = (int)((IntPtr)num);
						continue;
					case 61:
					{
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)524812337;
							num4 = (int)((IntPtr)num);
							continue;
						}
						bool flag = true;
						num = (short)812449796;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 62:
						if (num11 <= 9)
						{
							num = (short)238551045;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1113980980;
						num4 = (int)((IntPtr)num);
						continue;
					case 63:
					case 80:
						num = (short)120782886;
						num4 = (int)((IntPtr)num);
						continue;
					case 64:
						num = (short)2033582162;
						num4 = (int)((IntPtr)num);
						continue;
					case 65:
						text = "_";
						goto IL_352;
					case 66:
						sparameterDataSet_0.a();
						num = (short)1467809795;
						num4 = (int)((IntPtr)num);
						continue;
					case 67:
						num = (short)1924333616;
						num4 = (int)((IntPtr)num);
						continue;
					case 68:
						num = (short)518914049;
						if (num == 0)
						{
						}
						text15 = "_";
						goto IL_2E4;
					case 69:
						if (!sparameterDataSet_0.e(text14))
						{
							num = (short)1583480911;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1661992984;
						num4 = (int)((IntPtr)num);
						continue;
					case 70:
						num = (short)1086652457;
						num4 = (int)((IntPtr)num);
						continue;
					case 71:
						if (num7 <= 9)
						{
							num = (short)1529610268;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2072838167;
						num4 = (int)((IntPtr)num);
						continue;
					case 72:
						num = (short)1273823232;
						text18 = "";
						goto IL_1FA;
					case 73:
						if (num8 <= 9)
						{
							num = (short)1537736762;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)361037831;
						num4 = (int)((IntPtr)num);
						continue;
					case 74:
						num10 = num6;
						goto IL_186;
					case 75:
						goto IL_10F3;
					case 76:
						goto IL_1105;
					case 77:
						if (num6 <= num11)
						{
							num = (short)1788411946;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2094137418;
						num4 = (int)((IntPtr)num);
						continue;
					case 78:
						text17 = "_";
						goto IL_FF;
					case 79:
						goto IL_1117;
					case 81:
						if (num8 <= num9)
						{
							num = (short)1236729895;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1723990066;
						num4 = (int)((IntPtr)num);
						continue;
					case 82:
						text3 = "";
						goto IL_26;
					}
					break;
					IL_26:
					string arg = text3;
					text10 = string.Format("Sdd{0}{1}{2}", num6, arg, num11);
					text13 = string.Format("Scc{0}{1}{2}", num6, arg, num11);
					text11 = string.Format("Sdd{0}{1}{2}", num11, arg, num6);
					text14 = string.Format("Scc{0}{1}{2}", num11, arg, num6);
					num = (short)1380384802;
					num4 = (int)((IntPtr)num);
					continue;
					IL_FF:
					arg = text17;
					text9 = string.Format("Sdd{0}{1}{2}", num6, arg, num6);
					text12 = string.Format("Scc{0}{1}{2}", num6, arg, num6);
					num = (short)102498366;
					num4 = (int)((IntPtr)num);
					continue;
					IL_186:
					if (num10 <= 9)
					{
						num = (short)1452277824;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)845807625;
					num4 = (int)((IntPtr)num);
					continue;
					IL_1FA:
					arg = text18;
					text5 = string.Format("Sdd{0}{1}{2}", num11, arg, num11);
					text8 = string.Format("Scc{0}{1}{2}", num11, arg, num11);
					num = (short)1805189197;
					num4 = (int)((IntPtr)num);
					continue;
					IL_2E4:
					arg = text15;
					string text19 = string.Format("S{0}{1}{2}", num5, arg, num5);
					num = (short)413401124;
					num4 = (int)((IntPtr)num);
					continue;
					IL_352:
					arg = text;
					string text20 = string.Format("S{0}{1}{2}", num8, arg, num7);
					num = (short)1883963465;
					num4 = (int)((IntPtr)num);
					continue;
					IL_41E:
					object obj4 = obj2;
					arg = ((obj4 > 9) ? "_" : "");
					string text21 = string.Format("S{0}{1}{2}", num7, arg, num8);
					int num13 = (num7 > num9) ? num7 : num9;
					arg = ((num13 > 9) ? "_" : "");
					string text22 = string.Format("S{0}{1}{2}", num7, arg, num9);
					int num14;
					arg = ((num14 > 9) ? "_" : "");
					string text23 = string.Format("S{0}{1}{2}", num8, arg, num5);
					if (obj4 <= 9)
					{
						num = (short)1445265428;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)867172417;
					num4 = (int)((IntPtr)num);
					continue;
					IL_541:
					arg = text16;
					string text24 = string.Format("S{0}{1}{2}", num7, arg, num5);
					num = (short)1989804103;
					num4 = (int)((IntPtr)num);
					continue;
					IL_578:
					object obj5 = obj3;
					arg = ((obj5 > 9) ? "_" : "");
					string text25 = string.Format("S{0}{1}{2}", num8, arg, num9);
					int num15;
					arg = ((num15 > 9) ? "_" : "");
					string text26 = string.Format("S{0}{1}{2}", num9, arg, num5);
					arg = ((num13 > 9) ? "_" : "");
					string text27 = string.Format("S{0}{1}{2}", num9, arg, num7);
					if (obj5 <= 9)
					{
						num = (short)719913020;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)221839413;
					num4 = (int)((IntPtr)num);
					continue;
					IL_63E:
					arg = text6;
					string text28 = string.Format("S{0}{1}{2}", num9, arg, num9);
					fixtureDifferentialThruStandard.S11 = sparameterDataSet_0.a(text19, true).p();
					string text29;
					fixtureDifferentialThruStandard.S12 = sparameterDataSet_0.a(text29, true).p();
					string text30;
					fixtureDifferentialThruStandard.S13 = sparameterDataSet_0.a(text30, true).p();
					string text31;
					fixtureDifferentialThruStandard.S14 = sparameterDataSet_0.a(text31, true).p();
					fixtureDifferentialThruStandard.S21 = sparameterDataSet_0.a(text24, true).p();
					string text32;
					fixtureDifferentialThruStandard.S22 = sparameterDataSet_0.a(text32, true).p();
					fixtureDifferentialThruStandard.S23 = sparameterDataSet_0.a(text21, true).p();
					fixtureDifferentialThruStandard.S24 = sparameterDataSet_0.a(text22, true).p();
					fixtureDifferentialThruStandard.S31 = sparameterDataSet_0.a(text23, true).p();
					fixtureDifferentialThruStandard.S32 = sparameterDataSet_0.a(text20, true).p();
					string text33;
					fixtureDifferentialThruStandard.S33 = sparameterDataSet_0.a(text33, true).p();
					fixtureDifferentialThruStandard.S34 = sparameterDataSet_0.a(text25, true).p();
					fixtureDifferentialThruStandard.S41 = sparameterDataSet_0.a(text26, true).p();
					fixtureDifferentialThruStandard.S42 = sparameterDataSet_0.a(text27, true).p();
					string text34;
					fixtureDifferentialThruStandard.S43 = sparameterDataSet_0.a(text34, true).p();
					fixtureDifferentialThruStandard.S44 = sparameterDataSet_0.a(text28, true).p();
					num = (short)2143289345;
					num4 = (int)((IntPtr)num);
					continue;
					IL_7B8:
					arg = text4;
					text34 = string.Format("S{0}{1}{2}", num9, arg, num8);
					num = (short)746389526;
					num4 = (int)((IntPtr)num);
					continue;
					IL_811:
					fixtureDifferentialThruStandard.DataState = FixtureStandardDataOption.Loaded;
					fixtureDifferentialThruStandard.SetLoadedSystemZ0(sparameterDataSet_0.w());
					this.list_0.Add(fixtureDifferentialThruStandard);
					num3++;
					num = (short)1113194576;
					num4 = (int)((IntPtr)num);
					continue;
					IL_854:
					object obj6 = obj;
					arg = ((obj6 > 9) ? "_" : "");
					text29 = string.Format("S{0}{1}{2}", num5, arg, num7);
					num14 = ((num5 > num8) ? num5 : num8);
					arg = ((num14 > 9) ? "_" : "");
					text30 = string.Format("S{0}{1}{2}", num5, arg, num8);
					num15 = ((num5 > num9) ? num5 : num9);
					arg = ((num15 > 9) ? "_" : "");
					text31 = string.Format("S{0}{1}{2}", num5, arg, num9);
					if (obj6 <= 9)
					{
						num = (short)982450246;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2110652472;
					num4 = (int)((IntPtr)num);
					continue;
					IL_A6C:
					num = (short)633339963;
					num4 = (int)((IntPtr)num);
					continue;
					IL_B2C:
					arg = text7;
					text32 = string.Format("S{0}{1}{2}", num7, arg, num7);
					num = (short)2095185964;
					num4 = (int)((IntPtr)num);
					continue;
					IL_B80:
					num6 = 2 * num3 + 1;
					num11 = 2 * num3 + 2;
					num = (short)205062152;
					num4 = (int)((IntPtr)num);
					continue;
					IL_D72:
					arg = text2;
					text33 = string.Format("S{0}{1}{2}", num8, arg, num8);
					num = (short)945094737;
					num4 = (int)((IntPtr)num);
					continue;
					IL_DA7:
					num = (short)151978015;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_1098:
			throw new Exception(string.Format("can not load {0}!", text9));
			IL_10AA:
			throw new Exception(string.Format("can not load {0}!", text8));
			IL_10BC:
			throw new Exception(string.Format("can not load {0}!", text5));
			IL_10CE:
			throw new Exception(string.Format("can not load {0}!", text12));
			IL_10E1:
			throw new Exception(string.Format("can not load {0}!", text11));
			IL_10F3:
			throw new Exception(string.Format("can not load {0}!", text10));
			IL_1105:
			throw new Exception(string.Format("can not load {0}!", text13));
			IL_1117:
			throw new Exception(string.Format("can not load {0}!", text14));
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0009B200 File Offset: 0x00099400
		public void clearAll()
		{
			short num = (short)1425978731;
			short num2 = num;
			num = (short)2124133739;
			switch (num2 == num)
			{
			default:
				num = (short)2128019457;
				if (num == 0)
				{
				}
				num = (short)1700790272;
				if (num == 0)
				{
				}
				num = (short)2107441152;
				this.list_0.Clear();
				return;
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0009B274 File Offset: 0x00099474
		public void addSEThru(FixtureDifferentialThruStandard stdNew)
		{
			short num = (short)1577075333;
			short num2 = num;
			num = (short)1214464645;
			switch (num2 == num)
			{
			default:
				num = (short)487981056;
				if (num == 0)
				{
				}
				num = (short)1798242305;
				if (num == 0)
				{
				}
				num = (short)740753408;
				this.list_0.Add(stdNew);
				return;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0009B2EC File Offset: 0x000994EC
		public int FixStandardsCount
		{
			get
			{
				short num = (short)62208639;
				short num2 = num;
				num = (short)1094204031;
				switch (num2 == num)
				{
				default:
					num = (short)1797455873;
					if (num == 0)
					{
					}
					num = (short)1842413568;
					if (num == 0)
					{
					}
					num = (short)74907648;
					return this.list_0.Count;
				}
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0009B360 File Offset: 0x00099560
		public FixtureStandard getStandardByIndex(int index)
		{
			short num;
			while (index >= this.FixStandardsCount)
			{
				num = (short)107999577;
				short num2 = num;
				num = (short)1989013849;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				num = (short)1782906881;
				if (num == 0)
				{
				}
				num = (short)1090715648;
				if (num == 0)
				{
				}
				return null;
			}
			num = (short)759300096;
			return this.list_0[index];
		}

		// Token: 0x1700031C RID: 796
		public FixtureStandard this[int int_0]
		{
			get
			{
				short num;
				while (int_0 >= this.FixStandardsCount)
				{
					num = (short)1372854048;
					short num2 = num;
					num = (short)337909536;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)961806336;
					if (num == 0)
					{
					}
					return null;
				}
				num = (short)763232256;
				num = (short)780271617;
				if (num == 0)
				{
				}
				return this.list_0[int_0];
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0009B468 File Offset: 0x00099668
		public override bool? IsSingleEndedParamersAvailable()
		{
			short num;
			bool value;
			for (;;)
			{
				num = (short)1948254208;
				num = (short)832307200;
				switch (num)
				{
				}
				for (;;)
				{
					value = true;
					num = (short)200278016;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (this.list_0.Count < 1)
							{
								num = (short)525664258;
								num2 = (int)((IntPtr)num);
								continue;
							}
							List<FixtureStandard>.Enumerator enumerator = this.list_0.GetEnumerator();
							num = (short)1701183489;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_C6;
						case 2:
							goto IL_90;
						}
						break;
					}
				}
				IL_90:
				num = (short)525720584;
				short num3 = num;
				num = (short)540072968;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_209;
			IL_C6:
			try
			{
				num = (short)1265238019;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)445972484;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<FixtureStandard>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)778174471;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool? flag = enumerator.Current.IsSingleEndedParamersAvailable();
						num = (short)256376838;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						break;
					case 3:
						goto IL_14B;
					case 4:
					{
						bool? flag;
						if (!flag.Value)
						{
							num = (short)1420689410;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14B;
					}
					case 5:
						goto IL_1DF;
					case 6:
					{
						bool? flag;
						if (flag != null)
						{
							num = (short)786169856;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						num = (short)2012086277;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_1F2;
					default:
						goto IL_14B;
					}
					value = false;
					num = (short)1642463240;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14B:
					num = (short)612564993;
					num2 = (int)((IntPtr)num);
				}
				IL_1DF:
				num = (short)1081933825;
				if (num == 0)
				{
				}
				IL_1F2:;
			}
			finally
			{
				List<FixtureStandard>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return new bool?(value);
			IL_209:
			num = (short)1835991040;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x04000390 RID: 912
		private int portsNum;

		// Token: 0x04000391 RID: 913
		private readonly List<FixtureStandard> list_0 = new List<FixtureStandard>();
	}
}
