using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace AFR.Data
{
	// Token: 0x02000023 RID: 35
	public class DutPortsMapping
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00024668 File Offset: 0x00022868
		// (set) Token: 0x06000195 RID: 405 RVA: 0x000246D8 File Offset: 0x000228D8
		public bool IsTdrConfig
		{
			get
			{
				short num = (short)945652898;
				short num2 = num;
				num = (short)967935138;
				switch (num2 == num)
				{
				default:
					num = (short)851968000;
					if (num == 0)
					{
					}
					num = (short)430309376;
					num = (short)671219713;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			set
			{
				short num = (short)1022812424;
				short num2 = num;
				num = (short)1518788872;
				switch (num2 == num)
				{
				default:
					num = (short)554827777;
					if (num == 0)
					{
					}
					num = (short)698613760;
					num = (short)1463156736;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00024748 File Offset: 0x00022948
		public string method_0(int int_1)
		{
			string result;
			short num;
			for (;;)
			{
				result = "0";
				num = (short)270794752;
				num = (short)45875202;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 5:
					case 6:
					case 10:
						return result;
					case 1:
						goto IL_1D9;
					case 2:
						if (int_1 > 0)
						{
							num = (short)892796936;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 3:
					{
						int num3 = int_1 / 4 + 1;
						int num4 = int_1 % 4;
						num = (short)316669959;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)227934213;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						int num4;
						switch (num4)
						{
						case 0:
						{
							int num3;
							result = string.Format("{0}D", num3 - 1);
							num = (short)6328974;
							short num5 = num;
							num = (short)284856974;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1D9;
							default:
								num = (short)1232732160;
								if (num == 0)
								{
								}
								num = (short)1944649738;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
						{
							int num3;
							result = string.Format("{0}A", num3);
							num = (short)571080704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							int num3;
							result = string.Format("{0}B", num3);
							num = (short)2038300678;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							int num3;
							result = string.Format("{0}C", num3);
							num = (short)43253761;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)841351172;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						num = (short)826408969;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (int_1 <= 32)
						{
							num = (short)537067523;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					break;
				}
			}
			IL_1D9:
			num = (short)1976631297;
			if (num == 0)
			{
			}
			return result;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00024940 File Offset: 0x00022B40
		public string[] method_1(SignalingModes signalingModes_0)
		{
			short num = (short)1320484864;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				int numOfSingleEndedPorts = this.NumOfSingleEndedPorts;
				list = new List<string>(numOfSingleEndedPorts * numOfSingleEndedPorts);
				num = (short)70451232;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int num4;
					string item;
					Tuple<char, int> tuple;
					int num5;
					List<Tuple<char, int>> list4;
					bool flag;
					int num7;
					Tuple<char, int> tuple2;
					int num8;
					string item3;
					switch (num2)
					{
					case 0:
						goto IL_5FE;
					case 1:
						num3++;
						num = (short)810156125;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (num4 > numOfSingleEndedPorts)
						{
							num = (short)867893249;
							num2 = (int)((IntPtr)num);
							continue;
						}
						item = string.Empty;
						num = (short)1120796687;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 17:
						num = (short)1510670372;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 24:
						goto IL_7AD;
					case 5:
					case 12:
					case 41:
					case 42:
					case 65:
					case 67:
					case 85:
					case 89:
						goto IL_ED;
					case 6:
					case 7:
						num = (short)703791134;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (num3 > numOfSingleEndedPorts)
						{
							num = (short)1151336542;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num4 = 1;
						num = (short)956760101;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)726138937;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)966459457;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (signalingModes_0 == SignalingModes.SingleEnded)
						{
							num = (short)1800208464;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<int> list2 = new List<int>(numOfSingleEndedPorts / 2);
						List<int> list3 = new List<int>(numOfSingleEndedPorts);
						List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator();
						num = (short)989331478;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					case 25:
						num = (short)1637417022;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_6F6;
					case 15:
						if (num3 <= 9)
						{
							num = (short)507379747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CE8;
					case 16:
						if (tuple.Item1 == 'S')
						{
							num = (short)82116686;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 18:
						num5++;
						num = (short)978452487;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)457637929;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					case 47:
						list.Add(item);
						num4++;
						num = (short)1732182039;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						goto IL_CE8;
					case 22:
					{
						List<int> list2;
						List<int> list3;
						try
						{
							num = (short)1924464644;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)46596103;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
								{
									List<GClass6>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)229376000;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass6 gclass = enumerator.Current;
									num = (short)414121987;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 3:
								{
									GClass6 gclass;
									if (gclass.Boolean_0)
									{
										num = (short)835518469;
										num2 = (int)((IntPtr)num);
										continue;
									}
									list3.Add(gclass.Int32_0);
									num = (short)1492320262;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
								{
									GClass6 gclass;
									list2.Add(gclass.Int32_0);
									num = (short)1333985282;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 7:
									goto IL_C9B;
								}
								num = (short)174325761;
								num2 = (int)((IntPtr)num);
							}
							IL_C9B:;
						}
						finally
						{
							List<GClass6>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						list4 = new List<Tuple<char, int>>(numOfSingleEndedPorts);
						List<Tuple<char, int>> list5 = new List<Tuple<char, int>>();
						flag = false;
						int num6 = list2.Count + list3.Count;
						num7 = 1;
						num = (short)1064173593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					case 37:
						num = (short)1807220738;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (tuple.Item1 != 'C')
						{
							num = (short)1556873260;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 27:
						num = (short)245760068;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						List<int> list2;
						if (list2.Contains(num7))
						{
							num = (short)1544093786;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1109524530;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						num = (short)919994451;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						if (num5 >= list4.Count)
						{
							num = (short)577503283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						tuple2 = list4[num5];
						num8 = 0;
						num = (short)1928527875;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						try
						{
							num = (short)255000577;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									List<Tuple<char, int>>.Enumerator enumerator2;
									if (enumerator2.MoveNext())
									{
										Tuple<char, int> item2 = enumerator2.Current;
										list4.Add(item2);
										num = (short)26083331;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_A03;
								}
								case 2:
									num = (short)1858404356;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									num = (short)1893099440;
									short num9 = num;
									num = (short)646604720;
									switch ((num9 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_A03;
									default:
										num = (short)281608192;
										if (num == 0)
										{
										}
										break;
									}
									break;
								}
								case 4:
									goto IL_A78;
								}
								num = (short)938737664;
								num2 = (int)((IntPtr)num);
								continue;
								IL_A03:
								num = (short)1885536258;
								num2 = (int)((IntPtr)num);
							}
							IL_A78:;
						}
						finally
						{
							List<Tuple<char, int>>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						List<Tuple<char, int>> list5;
						list5.Clear();
						num = (short)233177102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						if (signalingModes_0 == SignalingModes.All)
						{
							num = (short)836632657;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)579534859;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						if (tuple2.Item1 == 'S')
						{
							num = (short)834404386;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 34:
						num = (short)876085319;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						num = (short)1993343068;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						if (num8 >= list4.Count)
						{
							num = (short)641400850;
							num2 = (int)((IntPtr)num);
							continue;
						}
						tuple = list4[num8];
						num = (short)281935941;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						num = (short)335347738;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						if (tuple2.Item1 == 'S')
						{
							num = (short)247988294;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 40:
						num = (short)1762918448;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
					case 53:
						list.Add(item3);
						num = (short)1486749785;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						num = (short)1897136140;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						num = (short)309264479;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
					{
						List<Tuple<char, int>> list5;
						List<Tuple<char, int>>.Enumerator enumerator2 = list5.GetEnumerator();
						num = (short)1581711448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
					case 78:
						goto IL_246;
					case 49:
						if (tuple.Item1 != 'D')
						{
							num = (short)49152019;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 50:
					{
						List<int> list3;
						if (list3.Contains(num7))
						{
							num = (short)1526399021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7AD;
					}
					case 51:
						goto IL_1065;
					case 52:
						num = (short)1221132337;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
						num = (short)454426666;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
						num = (short)276365388;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						num = (short)1156382802;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						List<Tuple<char, int>> list5;
						if (list5.Count > 0)
						{
							num = (short)2128740418;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6F6;
					}
					case 58:
						num = (short)1905983555;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						num = (short)989331457;
						if (num == 0)
						{
						}
						if (tuple2.Item1 == 'C')
						{
							num = (short)2017919031;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 60:
						if (tuple2.Item1 == 'D')
						{
							num = (short)320471112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 61:
						if (tuple2.Item2 <= 9)
						{
							num = (short)1447166008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5FE;
					case 62:
					{
						int num6;
						if (num7 > num6)
						{
							num = (short)489619465;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)302710812;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 63:
						goto IL_3C;
					case 64:
						if (tuple2.Item1 == 'D')
						{
							num = (short)582942747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 66:
					{
						num = (short)1592459264;
						List<Tuple<char, int>> list5;
						List<Tuple<char, int>>.Enumerator enumerator2 = list5.GetEnumerator();
						num = (short)1329856543;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 68:
						if (tuple.Item1 != 'S')
						{
							num = (short)834469898;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 69:
						switch (signalingModes_0)
						{
						case SignalingModes.SDD:
							num = (short)422445116;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SDC:
							num = (short)1314914379;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SCD:
							num = (short)2133000283;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SCC:
							num = (short)279838779;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SDS:
							num = (short)2072641600;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SSD:
							num = (short)1819148321;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SCS:
							num = (short)844562511;
							num2 = (int)((IntPtr)num);
							continue;
						case SignalingModes.SSC:
							num = (short)1956249639;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1979449384;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 70:
						num = (short)194314313;
						num2 = (int)((IntPtr)num);
						continue;
					case 71:
						if (tuple.Item1 != 'D')
						{
							num = (short)137560118;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 72:
						num = (short)1623392342;
						num2 = (int)((IntPtr)num);
						continue;
					case 73:
						if (tuple.Item1 != 'C')
						{
							num = (short)1645543511;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 74:
					case 93:
						num = (short)1648295944;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
						if (tuple2.Item1 == 'D')
						{
							num = (short)69992486;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 76:
						if (tuple.Item1 != 'C')
						{
							num = (short)564396090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 77:
						num = (short)61341701;
						num2 = (int)((IntPtr)num);
						continue;
					case 79:
						if (tuple2.Item1 == 'C')
						{
							num = (short)518651988;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 80:
						num3 = 1;
						num = (short)1592328266;
						num2 = (int)((IntPtr)num);
						continue;
					case 81:
						goto IL_106C;
					case 82:
						if (tuple.Item2 > 9)
						{
							num = (short)847380480;
							num2 = (int)((IntPtr)num);
							continue;
						}
						item3 = string.Format("S{0}{1}{2}{3}", new object[]
						{
							tuple2.Item1,
							tuple.Item1,
							tuple2.Item2,
							tuple.Item2
						});
						num = (short)2105344043;
						num2 = (int)((IntPtr)num);
						continue;
					case 83:
					{
						List<Tuple<char, int>> list5;
						if (list5.Count > 0)
						{
							num = (short)916652078;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					case 84:
						num = (short)1761345552;
						num2 = (int)((IntPtr)num);
						continue;
					case 86:
						if (tuple.Item1 != 'D')
						{
							num = (short)60817485;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_246;
					case 87:
						num = (short)1493565525;
						num2 = (int)((IntPtr)num);
						continue;
					case 88:
					{
						try
						{
							num = (short)1053294593;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)1032781828;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									List<Tuple<char, int>>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = (short)925368320;
										num2 = (int)((IntPtr)num);
										continue;
									}
									Tuple<char, int> item4 = enumerator2.Current;
									list4.Add(item4);
									num = (short)1696661506;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									goto IL_1DF;
								}
								num = (short)705822723;
								num2 = (int)((IntPtr)num);
							}
							IL_1DF:;
						}
						finally
						{
							List<Tuple<char, int>>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						List<Tuple<char, int>> list5;
						list5.Clear();
						num = (short)39780415;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 90:
					{
						list4.Add(new Tuple<char, int>('D', num7));
						List<Tuple<char, int>> list5;
						list5.Add(new Tuple<char, int>('C', num7));
						flag = true;
						num = (short)2132541464;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 91:
						if (tuple2.Item1 == 'C')
						{
							num = (short)1644232756;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					case 92:
						if (num4 > 9)
						{
							num = (short)643825685;
							num2 = (int)((IntPtr)num);
							continue;
						}
						item = string.Format("S{0}{1}", num3, num4);
						num = (short)699793455;
						num2 = (int)((IntPtr)num);
						continue;
					case 94:
						goto IL_10A1;
					case 95:
						if (flag)
						{
							num = (short)841941021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					break;
					IL_3C:
					list4.Add(new Tuple<char, int>('S', num7));
					flag = false;
					num = (short)1591148548;
					num2 = (int)((IntPtr)num);
					continue;
					IL_ED:
					num8++;
					num = (short)1304690705;
					num2 = (int)((IntPtr)num);
					continue;
					IL_246:
					item3 = string.Empty;
					num = (short)1270874173;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5FE:
					item3 = string.Format("S{0}{1}{2}_{3}", new object[]
					{
						tuple2.Item1,
						tuple.Item1,
						tuple2.Item2,
						tuple.Item2
					});
					num = (short)145227829;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6F6:
					num5 = 0;
					num = (short)2057502726;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7AD:
					num7++;
					num = (short)1990918157;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CE8:
					item = string.Format("S{0}_{1}", num3, num4);
					num = (short)461242388;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1065:
			return list.ToArray();
			IL_106C:
			string[] array = this.method_1(SignalingModes.SingleEnded);
			string[] array2 = this.method_1(SignalingModes.MixedMode);
			string[] array3 = new string[array.Length + array2.Length];
			array.CopyTo(array3, 0);
			array2.CopyTo(array3, array.Length);
			return array3;
			IL_10A1:
			return list.ToArray();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00025A40 File Offset: 0x00023C40
		public string[] method_2(SignalingModes signalingModes_0)
		{
			short num = (short)677969920;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				string[] array = this.method_1(signalingModes_0);
				list = new List<string>(array.Length);
				string[] array2 = array;
				int num2 = 0;
				num = (short)183107585;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_11D;
					case 1:
					case 3:
						goto IL_21;
					case 2:
					{
						if (num2 < array2.Length)
						{
							string text = array2[num2];
							list.Add(string.Format("T{0}", text.Substring(1)));
							num2++;
							num = (short)1045692419;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)656469458;
						short num4 = num;
						num = (short)673181138;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)576585728;
							num = (short)1749417984;
							if (num == 0)
							{
							}
							num = (short)1455685633;
							if (num == 0)
							{
							}
							num = (short)141688832;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_21:
					num = (short)2136473602;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_11D:
			return list.ToArray();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00025B70 File Offset: 0x00023D70
		public string[] method_3(SignalingModes signalingModes_0)
		{
			short num = (short)80412672;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)983891975;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (signalingModes_0 != SignalingModes.MixedMode)
						{
							num = (short)1658322948;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator();
						num = (short)1163526146;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						List<GClass6>.Enumerator enumerator;
						try
						{
							num = (short)187367427;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)676724742;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)560267264;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass6 gclass = enumerator.Current;
									num = (short)1820065796;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									GClass6 gclass;
									if (gclass.Boolean_0)
									{
										num = (short)733675525;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 5:
								{
									GClass6 gclass;
									int int32_ = gclass.Int32_0;
									list.Add(GClass18.smethod_2(int32_, int32_, MixedModeTags.DC));
									num = (short)1665204225;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									goto IL_51E;
								}
								num = (short)1204224002;
								num2 = (int)((IntPtr)num);
							}
							IL_51E:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						num = (short)1794441216;
						enumerator = this.list_1.GetEnumerator();
						num = (short)2070151178;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						List<GClass6>.Enumerator enumerator;
						try
						{
							num = (short)287244291;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)718012422;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)436273152;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass6 gclass2 = enumerator.Current;
									num = (short)1184104452;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									GClass6 gclass2;
									if (gclass2.Boolean_0)
									{
										num = (short)14155781;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 5:
								{
									GClass6 gclass2;
									int int32_2 = gclass2.Int32_0;
									list.Add(GClass18.smethod_2(int32_2, int32_2, MixedModeTags.DD));
									num = (short)1288634369;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									goto IL_401;
								}
								num = (short)1539244034;
								num2 = (int)((IntPtr)num);
							}
							IL_401:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						enumerator = this.list_1.GetEnumerator();
						num = (short)1366228993;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)637796352;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1736179718;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						List<GClass6>.Enumerator enumerator;
						try
						{
							num = (short)93716483;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)874971142;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1988493312;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass6 gclass3 = enumerator.Current;
									num = (short)247332868;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									GClass6 gclass3;
									if (gclass3.Boolean_0)
									{
										num = (short)61014021;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 5:
								{
									GClass6 gclass3;
									int int32_3 = gclass3.Int32_0;
									list.Add(GClass18.smethod_2(int32_3, int32_3, MixedModeTags.CC));
									num = (short)914882561;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									goto IL_2B6;
								}
								num = (short)1269301250;
								num2 = (int)((IntPtr)num);
							}
							IL_2B6:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						enumerator = this.list_1.GetEnumerator();
						num = (short)886046729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_5DA;
					case 7:
					{
						if (signalingModes_0 != SignalingModes.SingleEnded)
						{
							num = (short)1483276291;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<GClass5>.Enumerator enumerator2 = this.list_0.GetEnumerator();
						num = (short)559022088;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_5F3;
					case 9:
						goto IL_6A9;
					case 10:
					{
						List<GClass6>.Enumerator enumerator;
						try
						{
							num = (short)1116930051;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								GClass6 gclass4;
								switch (num2)
								{
								case 1:
								{
									num = (short)394947916;
									short num3 = num;
									num = (short)807759180;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_A7;
									default:
										num = (short)309329920;
										if (num == 0)
										{
										}
										if (gclass4.Boolean_0)
										{
											num = (short)1749483522;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
									break;
								}
								case 2:
									goto IL_A7;
								case 4:
									if (!enumerator.MoveNext())
									{
										num = (short)1766260741;
										num2 = (int)((IntPtr)num);
										continue;
									}
									gclass4 = enumerator.Current;
									num = (short)734068737;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
									num = (short)823984134;
									num2 = (int)((IntPtr)num);
									continue;
								case 6:
									goto IL_15C;
								}
								num = (short)1785790468;
								num2 = (int)((IntPtr)num);
								continue;
								IL_A7:
								int int32_4 = gclass4.Int32_0;
								list.Add(GClass18.smethod_2(int32_4, int32_4, MixedModeTags.CD));
								num = (short)1767768064;
								num2 = (int)((IntPtr)num);
							}
							IL_15C:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						enumerator = this.list_1.GetEnumerator();
						num = (short)163315717;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			IL_5DA:
			num = (short)1274478593;
			if (num != 0)
			{
				goto IL_7A3;
			}
			goto IL_7A3;
			IL_5F3:
			try
			{
				num = (short)2070675457;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)326696964;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						List<GClass5>.Enumerator enumerator2;
						if (!enumerator2.MoveNext())
						{
							num = (short)1384841216;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int int32_5 = enumerator2.Current.Int32_1;
						list.Add(GClass18.smethod_1(int32_5, int32_5));
						num = (short)1696530434;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_696;
					}
					num = (short)1099300867;
					num2 = (int)((IntPtr)num);
				}
				IL_696:
				goto IL_7A3;
			}
			finally
			{
				List<GClass5>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			IL_6A9:
			try
			{
				num = (short)2059665411;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						List<GClass6>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)44695554;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass5 = enumerator.Current;
						num = (short)1448607748;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)315228166;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						GClass6 gclass5;
						if (!gclass5.Boolean_0)
						{
							num = (short)495910917;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						GClass6 gclass5;
						int int32_6 = gclass5.Int32_0;
						list.Add(GClass18.smethod_2(int32_6, int32_6, MixedModeTags.SS));
						num = (short)2112094208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_793;
					}
					num = (short)1668677633;
					num2 = (int)((IntPtr)num);
				}
				IL_793:;
			}
			finally
			{
				List<GClass6>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_7A3:
			return list.ToArray();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000263BC File Offset: 0x000245BC
		public string[] method_4(SignalingModes signalingModes_0)
		{
			short num = (short)998375424;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)2091778061;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1715142657;
						if (num == 0)
						{
						}
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num = (short)176160770;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<int, int> tuple = this.method_26(num3);
						int item = tuple.Item1;
						int item2 = tuple.Item2;
						list.Add(GClass18.smethod_1(item, item2));
						list.Add(GClass18.smethod_1(item2, item));
						num3++;
						num = (short)1704198156;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					case 9:
					case 11:
						goto IL_3A0;
					case 2:
						num = (short)940507145;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						num = (short)1143047195;
						short num5 = num;
						num = (short)1033077787;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1407516672;
							num = (short)1907949568;
							if (num == 0)
							{
							}
							break;
						}
						Tuple<int, int> tuple2 = this.method_45();
						num = (short)1471348750;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 12:
						num = (short)2032402432;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)111280135;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						int num6;
						int num7;
						if (num6 >= num7)
						{
							num = (short)531169283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<int, int> tuple3 = this.method_43(num6);
						int item3 = tuple3.Item1;
						int item4 = tuple3.Item2;
						list.Add(GClass18.smethod_2(item3, item4, MixedModeTags.DD));
						list.Add(GClass18.smethod_2(item4, item3, MixedModeTags.DD));
						list.Add(GClass18.smethod_2(item3, item4, MixedModeTags.DC));
						list.Add(GClass18.smethod_2(item4, item3, MixedModeTags.DC));
						list.Add(GClass18.smethod_2(item3, item4, MixedModeTags.CD));
						list.Add(GClass18.smethod_2(item4, item3, MixedModeTags.CD));
						list.Add(GClass18.smethod_2(item3, item4, MixedModeTags.CC));
						list.Add(GClass18.smethod_2(item4, item3, MixedModeTags.CC));
						num6++;
						num = (short)2068316168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						if (signalingModes_0 != SignalingModes.MixedMode)
						{
							num = (short)958660618;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num7 = this.method_42();
						int num6 = 0;
						num = (short)1515454480;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 16:
						num = (short)25624582;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1684078603;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						if (signalingModes_0 != SignalingModes.SingleEnded)
						{
							num = (short)1737818117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num4 = this.method_25();
						int num3 = 0;
						num = (short)1856831492;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						Tuple<int, int> tuple2;
						if (tuple2 != null)
						{
							num = (short)797310991;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A0;
					}
					case 15:
					{
						Tuple<int, int> tuple2;
						int item5 = tuple2.Item1;
						int item6 = tuple2.Item2;
						list.Add(GClass18.smethod_2(item5, item6, MixedModeTags.DS));
						list.Add(GClass18.smethod_2(item5, item6, MixedModeTags.CS));
						list.Add(GClass18.smethod_2(item6, item5, MixedModeTags.SD));
						list.Add(GClass18.smethod_2(item6, item5, MixedModeTags.SC));
						num = (short)1044643841;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			IL_3A0:
			return list.ToArray();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00026770 File Offset: 0x00024970
		public string[] method_5()
		{
			short num = (short)1411208577;
			short num2 = num;
			num = (short)1899844993;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1272840192;
				num = (short)1412628480;
				if (num == 0)
				{
				}
				num = (short)1928986624;
				switch (num)
				{
				}
				break;
			}
			num = (short)469106689;
			if (num == 0)
			{
			}
			List<string> list = new List<string>();
			using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				num = (short)71172099;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						GClass6 gclass;
						int int32_ = gclass.Int32_0;
						list.Add(GClass18.smethod_2(int32_, int32_, MixedModeTags.DD));
						num = (short)2063138822;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						GClass6 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)192479232;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)305397765;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass = enumerator.Current;
						num = (short)1587478529;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_170;
					case 5:
						num = (short)543948804;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1833172994;
					num3 = (int)((IntPtr)num);
				}
				IL_170:;
			}
			return list.ToArray();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00026914 File Offset: 0x00024B14
		public string[] method_6()
		{
			short num = (short)1223360512;
			num = (short)1682243585;
			if (num == 0)
			{
			}
			num = (short)874577920;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				int num2 = this.method_42();
				int num3 = 0;
				num = (short)567017472;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						num = (short)1046771956;
						short num5 = num;
						num = (short)1904703732;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_52;
						default:
							num = (short)1417019392;
							if (num != 0)
							{
								goto IL_3B;
							}
							goto IL_3B;
						}
						break;
					}
					case 1:
						goto IL_52;
					case 2:
						goto IL_3B;
					case 3:
						goto IL_13C;
					}
					break;
					IL_3B:
					num = (short)413925377;
					num4 = (int)((IntPtr)num);
					continue;
					IL_52:
					if (num3 >= num2)
					{
						num = (short)1682636803;
						num4 = (int)((IntPtr)num);
					}
					else
					{
						Tuple<int, int> tuple = this.method_43(num3);
						int item = tuple.Item1;
						int item2 = tuple.Item2;
						list.Add(GClass18.smethod_2(item, item2, MixedModeTags.DD));
						list.Add(GClass18.smethod_2(item2, item, MixedModeTags.DD));
						num3++;
						num = (short)1960574978;
						num4 = (int)((IntPtr)num);
					}
				}
			}
			IL_13C:
			return list.ToArray();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00026A64 File Offset: 0x00024C64
		public string[] method_7(SignalingModes signalingModes_0)
		{
			short num = (short)1295581184;
			num = (short)141819904;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				string[] array = this.method_3(signalingModes_0);
				list = new List<string>(array.Length);
				string[] array2 = array;
				int num2 = 0;
				num = (short)983957504;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						num = (short)865019281;
						short num4 = num;
						num = (short)974529937;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_52;
						default:
							num = (short)1274937344;
							if (num != 0)
							{
								goto IL_3B;
							}
							goto IL_3B;
						}
						break;
					}
					case 1:
						goto IL_52;
					case 2:
						num = (short)526450689;
						if (num == 0)
						{
							goto IL_3B;
						}
						goto IL_3B;
					case 3:
						goto IL_127;
					}
					break;
					IL_3B:
					num = (short)224788481;
					num3 = (int)((IntPtr)num);
					continue;
					IL_52:
					if (num2 >= array2.Length)
					{
						num = (short)1756692483;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						string text = array2[num2];
						list.Add(string.Format("T{0}", text.Substring(1)));
						num2++;
						num = (short)1010302978;
						num3 = (int)((IntPtr)num);
					}
				}
			}
			IL_127:
			return list.ToArray();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00026BA0 File Offset: 0x00024DA0
		public string[] method_8(SignalingModes signalingModes_0)
		{
			short num = (short)1499856896;
			num = (short)729808896;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				string[] array = this.method_4(signalingModes_0);
				list = new List<string>(array.Length);
				string[] array2 = array;
				int num2 = 0;
				num = (short)1630863360;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						num = (short)876025463;
						short num4 = num;
						num = (short)710940279;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_41;
						default:
							num = (short)350486528;
							if (num != 0)
							{
								goto IL_2A;
							}
							goto IL_2A;
						}
						break;
					}
					case 1:
						goto IL_41;
					case 2:
						goto IL_2A;
					case 3:
						goto IL_127;
					}
					break;
					IL_2A:
					num = (short)163840001;
					num3 = (int)((IntPtr)num);
					continue;
					IL_41:
					if (num2 >= array2.Length)
					{
						num = (short)1185873921;
						if (num == 0)
						{
						}
						num = (short)167903235;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						string text = array2[num2];
						list.Add(string.Format("T{0}", text.Substring(1)));
						num2++;
						num = (short)1556086786;
						num3 = (int)((IntPtr)num);
					}
				}
			}
			IL_127:
			return list.ToArray();
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00026CDC File Offset: 0x00024EDC
		public string[] method_9()
		{
			short num = (short)1701576704;
			num = (short)2146893824;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				string[] array = this.method_5();
				list = new List<string>(array.Length);
				string[] array2 = array;
				int num2 = 0;
				num = (short)209256448;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						num = (short)1831548067;
						short num4 = num;
						num = (short)449721507;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_41;
						default:
							num = (short)1135738881;
							if (num == 0)
							{
							}
							num = (short)1099235328;
							if (num != 0)
							{
								goto IL_2A;
							}
							goto IL_2A;
						}
						break;
					}
					case 1:
						goto IL_41;
					case 2:
						goto IL_2A;
					case 3:
						goto IL_129;
					}
					break;
					IL_2A:
					num = (short)1219952641;
					num3 = (int)((IntPtr)num);
					continue;
					IL_41:
					if (num2 >= array2.Length)
					{
						num = (short)497680387;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						string text = array2[num2];
						list.Add(string.Format("T{0}", text.Substring(1)));
						num2++;
						num = (short)1048576002;
						num3 = (int)((IntPtr)num);
					}
				}
			}
			IL_129:
			return list.ToArray();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00026E18 File Offset: 0x00025018
		public string[] method_10()
		{
			short num = (short)1218248704;
			num = (short)1219821568;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				string[] array = this.method_6();
				list = new List<string>(array.Length);
				string[] array2 = array;
				int num2 = 0;
				num = (short)1621229568;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1386086401;
					if (num != 0)
					{
					}
					switch (num3)
					{
					case 0:
					{
						num = (short)1832262448;
						short num4 = num;
						num = (short)1288772400;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_8A;
						default:
							num = (short)485163008;
							if (num != 0)
							{
								goto IL_D7;
							}
							goto IL_D7;
						}
						break;
					}
					case 1:
						goto IL_8A;
					case 2:
						goto IL_D7;
					case 3:
						goto IL_128;
					}
					break;
					IL_8A:
					if (num2 >= array2.Length)
					{
						num = (short)1689255939;
						num3 = (int)((IntPtr)num);
						continue;
					}
					string text = array2[num2];
					list.Add(string.Format("T{0}", text.Substring(1)));
					num2++;
					num = (short)1411973122;
					num3 = (int)((IntPtr)num);
					continue;
					IL_D7:
					num = (short)1545797633;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_128:
			return list.ToArray();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00026F54 File Offset: 0x00025154
		public string[] method_11(SignalingModes signalingModes_0)
		{
			short num = (short)1423048704;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)500629521;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int num11;
					int[] array4;
					switch (num2)
					{
					case 0:
					{
						int num4;
						if (num3 >= num4)
						{
							num = (short)1910767650;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B5;
					}
					case 1:
					{
						int num5;
						int num6;
						if (num5 >= num6 - 1)
						{
							num = (short)1440808986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num7 = num5 + 1;
						num = (short)1387200531;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 23:
						goto IL_5F3;
					case 3:
					{
						int num8;
						int num9;
						if (num8 >= num9 - 1)
						{
							num = (short)410845193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num10 = num8 + 1;
						num = (short)1015087114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						int[] array = this.method_21();
						int num9 = array.Length;
						int num8 = 0;
						num = (short)20643865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 25:
						num = (short)366739459;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 11:
						num = (short)677314590;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (signalingModes_0 == SignalingModes.MixedMode)
						{
							num = (short)921829391;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5F1;
					case 8:
					case 31:
						num = (short)755040272;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						int[] array2 = this.method_22();
						int num6 = array2.Length;
						int num5 = 0;
						num = (short)977600530;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_6C;
					case 12:
					case 21:
						num = (short)141885453;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						int num4;
						if (num11 >= num4 - 1)
						{
							num = (short)156762140;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = num11 + 1;
						num = (short)1199046683;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num6;
						int num7;
						if (num7 >= num6)
						{
							num = (short)2087190564;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5;
						int[] array2;
						list.Add(GClass18.smethod_1(array2[num5], array2[num7]));
						list.Add(GClass18.smethod_1(array2[num7], array2[num5]));
						num7++;
						num = (short)216924180;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int[] array3 = this.method_35();
						int num12 = array3.Length;
						int num13 = 0;
						num = (short)1877803039;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						int num12;
						int num13;
						if (num13 >= num12 - 1)
						{
							num = (short)282198045;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num14 = num13 + 1;
						num = (short)29294598;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						if (signalingModes_0 == SignalingModes.SingleEnded)
						{
							num = (short)1879965700;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1245380615;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						num = (short)1391385777;
						short num15 = num;
						num = (short)619633841;
						switch ((num15 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2B5;
						default:
							num = (short)649789440;
							if (num != 0)
							{
								goto IL_BD;
							}
							goto IL_BD;
						}
						break;
					}
					case 19:
					case 20:
						num = (short)901251072;
						num = (short)1052442638;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					case 27:
						num = (short)1230831616;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						int num9;
						int num10;
						if (num10 >= num9)
						{
							num = (short)1162936353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num8;
						int[] array;
						list.Add(GClass18.smethod_1(array[num8], array[num10]));
						list.Add(GClass18.smethod_1(array[num10], array[num8]));
						num10++;
						num = (short)142344227;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						num = (short)371982338;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)636157975;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
					{
						array4 = this.method_36();
						int num4 = array4.Length;
						num11 = 0;
						num = (short)622788629;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
					{
						int num12;
						int num14;
						if (num14 >= num12)
						{
							num = (short)992673829;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array3;
						int num13;
						list.Add(GClass18.smethod_2(array3[num13], array3[num14], MixedModeTags.DD));
						list.Add(GClass18.smethod_2(array3[num14], array3[num13], MixedModeTags.DD));
						num14++;
						num = (short)1005191179;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						goto IL_BD;
					case 33:
					{
						int num8;
						num8++;
						num = (short)1107820549;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						num11++;
						num = (short)456196108;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						num = (short)591069185;
						if (num == 0)
						{
							goto IL_6C;
						}
						goto IL_6C;
					case 36:
					{
						int num5;
						num5++;
						num = (short)2114519072;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						int num13;
						num13++;
						num = (short)299892744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_6C:
					num = (short)671547416;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD:
					num = (short)1765998593;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B5:
					list.Add(GClass18.smethod_2(array4[num11], array4[num3], MixedModeTags.DD));
					list.Add(GClass18.smethod_2(array4[num3], array4[num11], MixedModeTags.DD));
					num3++;
					num = (short)1508507670;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5F1:
			return null;
			IL_5F3:
			return list.ToArray();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0002755C File Offset: 0x0002575C
		public string[] method_12(SignalingModes signalingModes_0)
		{
			short num = (short)366084096;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				num = (short)427491335;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					int num7;
					int num9;
					switch (num2)
					{
					case 0:
						goto IL_336;
					case 1:
					{
						int num3;
						num3++;
						num = (short)1822162969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num = (short)1576009744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num5 = 0;
						num = (short)1378091035;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)521207826;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						int num3;
						if (num5 != num3)
						{
							num = (short)454230039;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_336;
					}
					case 5:
					case 24:
						num = (short)1144455177;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						int[] array = this.method_21();
						int[] array2 = this.method_22();
						int num4 = array.Length;
						int num6 = array2.Length;
						int num3 = 0;
						num = (short)2114519050;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						if (signalingModes_0 == SignalingModes.SingleEnded)
						{
							num = (short)117506054;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1602945045;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_160;
					case 9:
					{
						int num8;
						if (num7 >= num8)
						{
							num = (short)1281818627;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num9 = 0;
						num = (short)2015690752;
						num = (short)1570832395;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					case 25:
						num = (short)598474754;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					case 19:
						num = (short)982581274;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					case 27:
						num = (short)991821844;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					case 18:
						goto IL_440;
					case 14:
						if (num9 != num7)
						{
							num = (short)1259405327;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E6;
					case 15:
					{
						int[] array3;
						int[] array4;
						list.Add(GClass18.smethod_2(array3[num7], array4[num9], MixedModeTags.DD));
						list.Add(GClass18.smethod_2(array4[num9], array3[num7], MixedModeTags.DD));
						num = (short)1109065745;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num = (short)1485111309;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						goto IL_1E6;
					case 20:
					{
						int num6;
						if (num5 >= num6)
						{
							num = (short)971505665;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1969946628;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						if (signalingModes_0 == SignalingModes.MixedMode)
						{
							num = (short)1413677078;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_447;
					case 22:
					{
						num = (short)763595768;
						short num10 = num;
						num = (short)206605304;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_160;
						default:
						{
							num = (short)388038656;
							if (num == 0)
							{
							}
							int[] array3 = this.method_35();
							int[] array4 = this.method_36();
							int num8 = array3.Length;
							int num11 = array4.Length;
							num7 = 0;
							num = (short)1895890949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 23:
					{
						int num3;
						int[] array;
						int[] array2;
						list.Add(GClass18.smethod_1(array[num3], array2[num5]));
						list.Add(GClass18.smethod_1(array2[num5], array[num3]));
						num = (short)1164378112;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						num = (short)431030273;
						if (num == 0)
						{
						}
						int num11;
						if (num9 >= num11)
						{
							num = (short)1955921928;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1496055822;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_160:
					num7++;
					num = (short)378077208;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E6:
					num9++;
					num = (short)1761214483;
					num2 = (int)((IntPtr)num);
					continue;
					IL_336:
					num5++;
					num = (short)1843920908;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_440:
			return list.ToArray();
			IL_447:
			return null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000279B4 File Offset: 0x00025BB4
		public bool method_13(string string_2)
		{
			short num = (short)25690112;
			switch (num)
			{
			default:
			{
				num = (short)1341849605;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string strA;
						if (!GClass19.smethod_14(strA))
						{
							num = (short)1161560070;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string[] array = null;
						num = (short)1748566027;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					case 4:
						num = (short)2052849666;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						int num3;
						string[] array2;
						if (num3 >= array2.Length)
						{
							num = (short)2050490375;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string strB = array2[num3];
						num = (short)1727987722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						num = (short)641392960;
						short num4 = num;
						num = (short)944955712;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_94;
						}
						goto Block_4;
					}
					case 5:
						goto IL_E8;
					case 6:
						return false;
					case 7:
						goto IL_244;
					case 8:
					case 13:
					{
						string[] array;
						string[] array2 = array;
						int num3 = 0;
						num = (short)703725572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						return true;
					case 10:
					{
						string strA;
						string strB;
						if (string.Compare(strA, strB, true) == 0)
						{
							num = (short)1912012809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3;
						num3++;
						num = (short)447283201;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						if (GClass19.smethod_0(string_2))
						{
							num = (short)1804468236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string[] array = this.method_4(SignalingModes.SingleEnded);
						break;
					}
					case 12:
					{
						string[] array = this.method_4(SignalingModes.MixedMode);
						num = (short)404094989;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_E8;
					}
					IL_94:
					num = (short)525795336;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E8:
					if (string.IsNullOrWhiteSpace(string_2))
					{
						num = (short)1762066435;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						string strA = GClass19.smethod_11(string_2.Trim());
						num = (short)1832452096;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_4:
				num = (short)1853423616;
				if (num == 0)
				{
				}
				num = (short)220069889;
				if (num == 0)
				{
				}
				return false;
				IL_244:
				num = (short)1955397632;
				return false;
			}
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00027C14 File Offset: 0x00025E14
		public GClass5[] method_14(bool bool_1 = false)
		{
			short num = (short)1370454686;
			short num2 = num;
			num = (short)400128670;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_169;
			case 1:
				break;
			default:
				num = (short)1705574400;
				break;
			}
			num = (short)159907840;
			if (num == 0)
			{
			}
			List<GClass5> list = new List<GClass5>(this.list_0.Count);
			using (List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator())
			{
				num = (short)1595342849;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						GClass5 gclass;
						list.Add(gclass);
						num = (short)1851523077;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1498349571;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass = enumerator.Current;
						num = (short)1394671620;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)498532358;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (bool_1)
						{
							num = (short)599982080;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass;
						list.Add(gclass.method_0());
						num = (short)1746534407;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_159;
					}
					num = (short)630194178;
					num3 = (int)((IntPtr)num);
				}
				IL_159:;
			}
			IL_169:
			num = (short)1691222017;
			if (num == 0)
			{
			}
			return list.OrderBy(new Func<GClass5, int>(DutPortsMapping.<>c.<>9.method_0)).ToArray<GClass5>();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00027DD8 File Offset: 0x00025FD8
		public GClass5 method_15(int int_1, bool bool_1 = false)
		{
			short num = (short)479854592;
			GClass5 gclass;
			for (;;)
			{
				DutPortsMapping.Class1 @class = new DutPortsMapping.Class1();
				@class.int_0 = int_1;
				gclass = this.list_0.Find(new Predicate<GClass5>(@class.method_0));
				num = (short)1300430848;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)439746561;
						if (num == 0)
						{
						}
						if (gclass == null)
						{
							goto IL_F2;
						}
						num = (short)47041580;
						short num3 = num;
						num = (short)705154092;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F6;
						default:
							num = (short)1328545792;
							if (num == 0)
							{
							}
							num = (short)1572865;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)2003697667;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						return gclass;
					case 3:
						if (bool_1)
						{
							num = (short)1065549826;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F6;
					}
					break;
				}
			}
			IL_F2:
			return null;
			IL_F6:
			return gclass.method_0();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00027EE4 File Offset: 0x000260E4
		public int[] method_16()
		{
			short num = (short)788638613;
			short num2 = num;
			num = (short)1399040917;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_15F;
			case 1:
				break;
			default:
				num = (short)1398669312;
				break;
			}
			num = (short)531824641;
			if (num == 0)
			{
			}
			num = (short)1391132672;
			if (num == 0)
			{
			}
			List<int> list = new List<int>(this.list_0.Count);
			using (List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator())
			{
				num = (short)1918828547;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						GClass5 gclass;
						list.Add(gclass.Int32_0);
						num = (short)504627206;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						GClass5 gclass;
						if (gclass.Int32_1 > 0)
						{
							num = (short)1235484672;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)848625669;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass = enumerator.Current;
						num = (short)81264641;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_14F;
					case 5:
						num = (short)1150353412;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)414187522;
					num3 = (int)((IntPtr)num);
				}
				IL_14F:;
			}
			IL_15F:
			list.Sort();
			return list.ToArray();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0002806C File Offset: 0x0002626C
		public int[] method_17(int int_1)
		{
			GClass6 gclass;
			short num;
			for (;;)
			{
				gclass = this.method_32(int_1, true);
				num = (short)780730374;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1325425054;
						short num3 = num;
						num = (short)1416389022;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_116;
						default:
							num = (short)848822272;
							if (num == 0)
							{
							}
							num = (short)640483336;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_20E;
					case 2:
						goto IL_233;
					case 3:
						goto IL_24C;
					case 4:
						if (gclass.GClass5_1 == null)
						{
							num = (short)54460419;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F;
					case 5:
						num = (short)1887895559;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (gclass != null)
						{
							goto IL_116;
						}
						goto IL_26D;
					case 7:
						if (gclass.GClass5_1 != null)
						{
							num = (short)414842882;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26D;
					case 8:
						if (gclass.GClass5_0 != null)
						{
							num = (short)1344143369;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B;
					case 9:
						num = (short)294256652;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)2112421892;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (gclass.GClass5_0 != null)
						{
							num = (short)895942666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F;
					case 12:
						if (gclass.GClass5_1 != null)
						{
							num = (short)190316557;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B;
					case 13:
						num = (short)238419969;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (gclass.GClass5_0 == null)
						{
							num = (short)397869061;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26D;
					}
					break;
					IL_5B:
					num = (short)1987969035;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8F:
					num = (short)783876110;
					num2 = (int)((IntPtr)num);
					continue;
					IL_116:
					num = (short)860946432;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_20E:
			int[] array = new int[2];
			int num4 = gclass.method_0();
			int num5 = gclass.method_3();
			if (num4 > num5)
			{
				int num6 = num4;
				num4 = num5;
				num5 = num6;
			}
			array[0] = num4;
			array[1] = num5;
			return array;
			IL_233:
			num = (short)204537856;
			return new int[]
			{
				gclass.method_3()
			};
			IL_24C:
			num = (short)346161153;
			if (num == 0)
			{
			}
			return new int[]
			{
				gclass.method_0()
			};
			IL_26D:
			return new int[0];
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000282EC File Offset: 0x000264EC
		public int[] method_18(int int_1)
		{
			int[] array;
			short num;
			for (;;)
			{
				array = this.method_17(int_1);
				num = (short)256376832;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (array != null)
						{
							num = (short)1148846081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22;
					case 1:
						goto IL_55;
					case 2:
						goto IL_22;
					case 3:
						if (array.Length != 2)
						{
							num = (short)546570242;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					}
					break;
					IL_55:
					num = (short)959250435;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22:
					num = (short)1983307223;
					short num3 = num;
					num = (short)74767831;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_55;
					}
					goto Block_2;
				}
			}
			Block_2:
			num = (short)988020736;
			num = (short)1840447489;
			if (num == 0)
			{
			}
			num = (short)1664221184;
			if (num == 0)
			{
			}
			return array;
			IL_DA:
			int int_2 = array[0];
			int int_3 = array[1];
			array[0] = this.method_20(int_2);
			array[1] = this.method_20(int_3);
			return array;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000283F0 File Offset: 0x000265F0
		public int method_19(int int_1)
		{
			short num = (short)963857272;
			short num2 = num;
			num = (short)2130267000;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return -1;
			case 1:
				break;
			default:
				num = (short)538640384;
				break;
			}
			num = (short)1974534144;
			if (num == 0)
			{
			}
			List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
			int int32_;
			try
			{
				num = (short)141623299;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1342439428;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1748369408;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass = enumerator.Current;
						num = (short)800456706;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						GClass5 gclass;
						if (gclass.Int32_1 == int_1)
						{
							num = (short)1367605253;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						goto IL_125;
					case 5:
					{
						GClass5 gclass;
						int32_ = gclass.Int32_0;
						num = (short)2139619334;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_127;
					}
					num = (short)1629028353;
					num3 = (int)((IntPtr)num);
				}
				IL_125:
				return -1;
				IL_127:;
			}
			finally
			{
				num = (short)1525940225;
				if (num == 0)
				{
				}
				((IDisposable)enumerator).Dispose();
			}
			return int32_;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00028558 File Offset: 0x00026758
		public int method_20(int int_1)
		{
			short num = (short)64919105;
			short num2 = num;
			num = (short)2039060033;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)421724160;
				num = (short)750190593;
				if (num == 0)
				{
				}
				num = (short)464912384;
				if (num == 0)
				{
				}
				int int32_;
				using (List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					num = (short)1862533123;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num = (short)389152772;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)171835392;
								num3 = (int)((IntPtr)num);
								continue;
							}
							GClass5 gclass = enumerator.Current;
							num = (short)1572929538;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							GClass5 gclass;
							if (gclass.Int32_0 == int_1)
							{
								num = (short)454164485;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 4:
							goto IL_136;
						case 5:
						{
							GClass5 gclass;
							int32_ = gclass.Int32_1;
							num = (short)405667846;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							goto IL_138;
						}
						num = (short)83951617;
						num3 = (int)((IntPtr)num);
					}
					IL_136:
					break;
					IL_138:;
				}
				return int32_;
			}
			}
			return -1;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000286C0 File Offset: 0x000268C0
		public int[] method_21()
		{
			List<int> list;
			for (;;)
			{
				list = new List<int>(this.NumOfSingleEndedPorts / 2 + 1);
				int num = 1;
				short num2 = (short)274726912;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 2:
						num2 = (short)205586433;
						num3 = (int)((IntPtr)num2);
						continue;
					case 1:
					{
						if (num <= this.NumOfSingleEndedPorts)
						{
							int item = this.method_20(num);
							list.Add(item);
							num += 2;
							num2 = (short)275316737;
							if (num2 == 0)
							{
							}
							num2 = (short)1419509762;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1591403543;
						short num4 = num2;
						num2 = (short)500032535;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F3;
						default:
							num2 = (short)500891648;
							num2 = (short)817627136;
							if (num2 == 0)
							{
							}
							num2 = (short)1602289667;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					case 3:
						goto IL_F3;
					}
					break;
				}
			}
			IL_F3:
			return list.ToArray();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000287C8 File Offset: 0x000269C8
		public int[] method_22()
		{
			List<int> list;
			for (;;)
			{
				list = new List<int>(this.NumOfSingleEndedPorts / 2 + 1);
				int num = 2;
				short num2 = (short)1611595777;
				if (num2 != 0)
				{
				}
				num2 = (short)1510539264;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 2:
						num2 = (short)1756037121;
						num3 = (int)((IntPtr)num2);
						continue;
					case 1:
					{
						if (num > this.NumOfSingleEndedPorts)
						{
							num2 = (short)1278624879;
							short num4 = num2;
							num2 = (short)29312111;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_FE;
							case 1:
								break;
							default:
								num2 = (short)671744000;
								break;
							}
							num2 = (short)912130048;
							if (num2 == 0)
							{
							}
							num2 = (short)542048259;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						int item = this.method_20(num);
						list.Add(item);
						num += 2;
						num2 = (short)1332805634;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					case 3:
						goto IL_FE;
					}
					break;
				}
			}
			IL_FE:
			return list.ToArray();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000288DC File Offset: 0x00026ADC
		public bool method_23(DutPortsMapping dutPortsMapping_0)
		{
			short num = (short)547815299;
			short num2 = num;
			num = (short)1687027587;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1950416896;
				num = (short)560398336;
				if (num == 0)
				{
				}
				num = (short)110231553;
				if (num == 0)
				{
				}
				if (this.list_0.Count == dutPortsMapping_0.list_0.Count)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00028964 File Offset: 0x00026B64
		public bool method_24(DutPortsMapping dutPortsMapping_0)
		{
			short num = (short)1825243136;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_71;
				case 2:
					goto IL_BE;
				}
				num = (short)330563585;
				if (num == 0)
				{
				}
				if (!this.method_23(dutPortsMapping_0))
				{
					num = (short)90374145;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
					num = (short)316276738;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_71:
			num = (short)686508950;
			short num3 = num;
			num = (short)1287670678;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			case 1:
				break;
			default:
				num = (short)781582336;
				break;
			}
			num = (short)416415744;
			if (num == 0)
			{
			}
			return false;
			IL_BE:
			try
			{
				num = (short)255393795;
				num2 = (int)((IntPtr)num);
				bool result;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1522794500;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<GClass5>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)2082275328;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass = enumerator.Current;
						num = (short)1273757701;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_193;
					case 4:
						goto IL_195;
					case 5:
					{
						GClass5 gclass;
						if (dutPortsMapping_0.method_20(gclass.Int32_0) != gclass.Int32_1)
						{
							num = (short)1625292806;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						result = false;
						num = (short)1185153026;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)390266881;
					num2 = (int)((IntPtr)num);
				}
				IL_193:
				return result;
				IL_195:;
			}
			finally
			{
				List<GClass5>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return true;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00028B2C File Offset: 0x00026D2C
		public int method_25()
		{
			short num = (short)200015875;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					num = (short)2021261320;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					if (this.IsOnly1DifferentialPort)
					{
						num = (short)268238853;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3 = 0;
					num4 = 1;
					num = (short)34603008;
					num = (short)1418248177;
					short num5 = num;
					num = (short)6340593;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1542193152;
						if (num == 0)
						{
						}
						num = (short)1087963145;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					return 0;
				case 3:
					goto IL_D6;
				case 4:
				{
					int num6 = this.method_20(num4);
					num4++;
					int num7 = this.method_20(num4);
					num4++;
					if (num6 > 0)
					{
						num = (short)449642496;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B;
				}
				case 5:
					return 0;
				case 6:
				{
					num = (short)597360641;
					if (num == 0)
					{
					}
					int num3;
					num3++;
					num = (short)1223819271;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				case 9:
					goto IL_4B;
				case 8:
				{
					int num7;
					if (num7 > 0)
					{
						num = (short)724172806;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B;
				}
				case 10:
				{
					int num3;
					return num3;
				}
				case 11:
					break;
				default:
					goto IL_D6;
				}
				if (num4 > this.NumOfSingleEndedPorts)
				{
					num = (short)748486666;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)978911236;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4B:
				num = (short)1429078027;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D6:
				if (this.NumOfSingleEndedPorts < 2)
				{
					num = (short)2142502914;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)299302913;
					num2 = (int)((IntPtr)num);
				}
			}
			return 0;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00028D14 File Offset: 0x00026F14
		public Tuple<int, int> method_26(int int_1)
		{
			short num = (short)1969750016;
			switch (num)
			{
			}
			int num5;
			int num6;
			for (;;)
			{
				int num2 = -1;
				int num3 = 1;
				num = (short)625475591;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_1CF;
					case 1:
						num2++;
						num = (short)660078601;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_1B9;
					case 3:
						if (num5 > 0)
						{
							num = (short)661585921;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 4:
						num = (short)162791425;
						if (num == 0)
						{
						}
						if (num6 > 0)
						{
							num = (short)599392261;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 5:
						num = (short)1923874819;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1375404032;
						if (num2 == int_1)
						{
							num = (short)222756864;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87;
					case 7:
						goto IL_87;
					case 8:
						if (num3 > this.NumOfSingleEndedPorts)
						{
							num = (short)527302658;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num6 = this.method_20(num3);
						num3++;
						num5 = this.method_20(num3);
						num3++;
						num = (short)1223557124;
						num4 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1955397638;
					num4 = (int)((IntPtr)num);
					continue;
					IL_87:
					num = (short)1647065228;
					short num7 = num;
					num = (short)154482828;
					switch ((num7 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)457048064;
						if (num == 0)
						{
						}
						num = (short)1768685576;
						num4 = (int)((IntPtr)num);
						break;
					}
				}
			}
			IL_1B9:
			throw new Exception(string.Format("Cannot get ports of thru path {0}: index out of range.", int_1));
			IL_1CF:
			return new Tuple<int, int>(num6, num5);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00028EF8 File Offset: 0x000270F8
		public int method_27(int int_1)
		{
			short num = (short)1691680771;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (int_1 % 2 > 0)
					{
						num = (short)1338441729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C5;
				case 1:
					goto IL_C9;
				case 2:
					goto IL_CD;
				}
				num = (short)122817019;
				short num3 = num;
				num = (short)299895291;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2135490561;
					if (num == 0)
					{
					}
					num = (short)137035776;
					if (num == 0)
					{
					}
					if (int_1 <= 0)
					{
						num = (short)1133641730;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1415905280;
						num2 = (int)((IntPtr)num);
					}
					break;
				}
			}
			IL_C5:
			return int_1 - 1;
			IL_C9:
			return int_1 + 1;
			IL_CD:
			num = (short)1667104768;
			return -1;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00028FDC File Offset: 0x000271DC
		public int method_28(int int_1)
		{
			int num = this.method_19(int_1);
			if (num <= 0)
			{
				short num2 = (short)1241055233;
				if (num2 == 0)
				{
				}
				num2 = (short)1920002847;
				short num3 = num2;
				num2 = (short)1121446687;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num2 = (short)1748631552;
					num2 = (short)1633943552;
					if (num2 == 0)
					{
					}
					return -1;
				}
			}
			int int_2 = this.method_27(num);
			return this.method_20(int_2);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00029064 File Offset: 0x00027264
		public GClass6[] method_29(bool bool_1 = false, bool bool_2 = false)
		{
			List<GClass6> list = new List<GClass6>(this.list_1.Count);
			short num;
			using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				num = (short)191299593;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)735051777;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						GClass6 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)906428419;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78;
					}
					case 2:
						goto IL_1CC;
					case 3:
						break;
					case 4:
					{
						GClass6 gclass;
						list.Add(gclass);
						num = (short)2066584672;
						short num3 = num;
						num = (short)197366880;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_CB;
						default:
							num = (short)317259776;
							if (num == 0)
							{
							}
							num = (short)864550920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						goto IL_CB;
					case 6:
					case 8:
					case 9:
						goto IL_78;
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1272053770;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass = enumerator.Current;
						num = (short)148701195;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						num = (short)1507983362;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (bool_2)
						{
							num = (short)1067122688;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_78;
					}
					num = (short)963641349;
					num2 = (int)((IntPtr)num);
					continue;
					IL_78:
					num = (short)1771765767;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CB:
					if (bool_1)
					{
						num = (short)1698365444;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						GClass6 gclass;
						list.Add(gclass.method_6());
						num = (short)1488125958;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1CC:;
			}
			num = (short)311820289;
			if (num == 0)
			{
			}
			num = (short)1316093952;
			return list.OrderBy(new Func<GClass6, int>(DutPortsMapping.<>c.<>9.method_1)).ToArray<GClass6>();
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000292B0 File Offset: 0x000274B0
		public GClass6 method_30(int int_1, int int_2, bool bool_1 = false)
		{
			short num = (short)159318016;
			switch (num)
			{
			default:
				using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
				{
					num = (short)95223821;
					int num2 = (int)((IntPtr)num);
					GClass6 result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)52428814;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_181;
						case 2:
							num = (short)132055044;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_255;
						case 4:
						{
							int num3;
							if (num3 != int_2)
							{
								num = (short)1707409409;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_71;
						}
						case 5:
							goto IL_268;
						case 6:
						{
							int num4;
							if (num4 == int_1)
							{
								num = (short)1532493826;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_181;
						}
						case 7:
						{
							int num4;
							if (num4 == int_2)
							{
								num = (short)570097664;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 8:
						{
							num = (short)1787096714;
							short num5 = num;
							num = (short)364703370;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_181;
							default:
							{
								num = (short)678690816;
								if (num == 0)
								{
								}
								GClass6 gclass;
								result = gclass;
								num = (short)1483800579;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 9:
						{
							if (bool_1)
							{
								num = (short)170852360;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass6 gclass;
							result = gclass.method_6();
							num = (short)1024393231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 10:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1009647627;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass6 gclass = enumerator.Current;
							int num4 = gclass.method_0();
							int num3 = gclass.method_3();
							num = (short)706871302;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
							num = (short)696385541;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							goto IL_71;
						case 14:
						{
							int num3;
							if (num3 == int_1)
							{
								num = (short)1953562636;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 15:
							goto IL_26A;
						}
						num = (short)1926365194;
						num2 = (int)((IntPtr)num);
						continue;
						IL_71:
						num = (short)773914633;
						num2 = (int)((IntPtr)num);
						continue;
						IL_181:
						num = (short)664403975;
						num2 = (int)((IntPtr)num);
					}
					IL_255:
					num = (short)1387986945;
					if (num == 0)
					{
					}
					return result;
					IL_268:
					goto IL_27A;
					IL_26A:
					return result;
				}
				IL_27A:
				num = (short)791543808;
				return null;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00029560 File Offset: 0x00027760
		public GClass6 method_31(int int_1, bool bool_1 = false)
		{
			short num;
			GClass6 result;
			using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				num = (short)1076690953;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						GClass6 gclass;
						if (gclass.method_0() != int_1)
						{
							num = (short)938082310;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_75;
					}
					case 1:
					{
						GClass6 gclass;
						result = gclass;
						num = (short)880345095;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_1CC;
					case 3:
					{
						num = (short)782827521;
						if (num == 0)
						{
						}
						GClass6 gclass;
						if (gclass.method_3() != int_1)
						{
							goto IL_5F;
						}
						num = (short)1749678927;
						short num3 = num;
						num = (short)218037071;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1218904064;
							if (num == 0)
							{
							}
							num = (short)1823735816;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
					{
						if (bool_1)
						{
							num = (short)1400373249;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass;
						result = gclass.method_6();
						num = (short)1909456907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						num = (short)1288437762;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)974258179;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_1CE;
					case 8:
						goto IL_75;
					case 9:
						goto IL_5F;
					case 10:
						if (enumerator.MoveNext())
						{
							GClass6 gclass = enumerator.Current;
							num = (short)587595776;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 11:
						goto IL_1D0;
					default:
						goto IL_5F;
					}
					num = (short)320864261;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5F:
					num = (short)489947146;
					num2 = (int)((IntPtr)num);
					continue;
					IL_75:
					num = (short)1133314052;
					num2 = (int)((IntPtr)num);
				}
				IL_1CC:
				goto IL_1E0;
				IL_1CE:
				IL_1D0:
				goto IL_1E2;
			}
			IL_1E0:
			return null;
			IL_1E2:
			num = (short)1948516352;
			return result;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00029778 File Offset: 0x00027978
		public GClass6 method_32(int int_1, bool bool_1 = false)
		{
			GClass6 gclass;
			for (;;)
			{
				DutPortsMapping.Class2 @class = new DutPortsMapping.Class2();
				@class.int_0 = int_1;
				gclass = this.list_1.Find(new Predicate<GClass6>(@class.method_0));
				short num = (short)472383491;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!bool_1)
						{
							goto IL_F0;
						}
						num = (short)1242458686;
						short num3 = num;
						num = (short)1229941310;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)849018880;
							if (num == 0)
							{
							}
							num = (short)382533632;
							num = (short)1870790657;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						return gclass;
					case 2:
						goto IL_F9;
					case 3:
						num = (short)20643841;
						if (num == 0)
						{
						}
						if (gclass == null)
						{
							num = (short)494338050;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1263534080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_F0:
			return gclass.method_6();
			IL_F9:
			return null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00029880 File Offset: 0x00027A80
		public int method_33(int int_1, int int_2)
		{
			GClass6 gclass = this.method_30(int_1, int_2, true);
			if (gclass != null)
			{
				short num = (short)1530167126;
				short num2 = num;
				num = (short)352878422;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)716177409;
					if (num == 0)
					{
					}
					num = (short)96600064;
					num = (short)995819520;
					if (num == 0)
					{
					}
					return gclass.Int32_0;
				}
			}
			return -1;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00029900 File Offset: 0x00027B00
		public int method_34(int int_1)
		{
			GClass6 gclass = this.method_31(int_1, true);
			if (gclass != null)
			{
				short num = (short)200205373;
				short num2 = num;
				num = (short)2042881085;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1561133057;
					if (num == 0)
					{
					}
					num = (short)67305472;
					num = (short)583663616;
					if (num == 0)
					{
					}
					return gclass.Int32_0;
				}
			}
			return -1;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00029980 File Offset: 0x00027B80
		public int[] method_35()
		{
			short num = (short)603324416;
			switch (num)
			{
			}
			List<int> list;
			for (;;)
			{
				num = (short)855048192;
				list = new List<int>(this.NumOfSingleEndedPorts / 4 + 1);
				int num2 = 1;
				num = (short)68747270;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int int_;
						int int_2;
						int item = this.method_33(int_, int_2);
						list.Add(item);
						num2 += 4;
						num = (short)826802179;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						if (num2 > this.NumOfSingleEndedPorts)
						{
							num = (short)816709636;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int int_ = num2;
						int int_2 = num2 + 2;
						num = (short)1624834053;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 3:
					case 6:
						num = (short)1064697857;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_172;
					case 5:
					{
						int int_;
						int int_2;
						if (!this.method_37(int_, int_2))
						{
							num2 += 2;
							num = (short)1373962242;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1967425429;
						short num4 = num;
						num = (short)1491240853;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_172;
						default:
							num = (short)49938433;
							if (num == 0)
							{
							}
							num = (short)1990066176;
							if (num == 0)
							{
							}
							num = (short)522387456;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
				}
			}
			IL_172:
			return list.ToArray();
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00029B08 File Offset: 0x00027D08
		public int[] method_36()
		{
			short num = (short)1464860672;
			switch (num)
			{
			default:
			{
				num = (short)760610817;
				if (num != 0)
				{
				}
				List<int> list;
				for (;;)
				{
					list = new List<int>(this.NumOfSingleEndedPorts / 4 + 1);
					int num2 = 2;
					num = (short)412942342;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)2051473408;
						switch (num3)
						{
						case 0:
						{
							int int_;
							int int_2;
							int item = this.method_33(int_, int_2);
							list.Add(item);
							num2 += 4;
							num = (short)2121334787;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						{
							if (num2 > this.NumOfSingleEndedPorts)
							{
								num = (short)1507332;
								num3 = (int)((IntPtr)num);
								continue;
							}
							int int_ = num2;
							int int_2 = num2 + 2;
							num = (short)439746565;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						case 3:
						case 6:
							num = (short)445972481;
							num3 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_175;
						case 5:
						{
							int int_;
							int int_2;
							if (!this.method_37(int_, int_2))
							{
								num2 += 2;
								num = (short)1713635330;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)572282543;
							short num4 = num;
							num = (short)1530484399;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_175;
							default:
								num = (short)1167523840;
								if (num == 0)
								{
								}
								num = (short)653000704;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				IL_175:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00029C90 File Offset: 0x00027E90
		public bool method_37(int int_1, int int_2)
		{
			if (this.method_33(int_1, int_2) > 0)
			{
				short num = (short)192610305;
				if (num == 0)
				{
				}
				num = (short)1011167912;
				short num2 = num;
				num = (short)1164128936;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1566244864;
					num = (short)1019084800;
					if (num == 0)
					{
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00029D08 File Offset: 0x00027F08
		private bool method_38(int int_1)
		{
			short num;
			bool result;
			using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				num = (short)1372323848;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						GClass6 gclass;
						if (gclass.method_0() == int_1)
						{
							num = (short)1546911747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_125;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1735655428;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass = enumerator.Current;
						num = (short)1940193285;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						result = true;
						num = (short)1066336257;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1338834950;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						GClass6 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)203948039;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						goto IL_169;
					case 7:
						num = (short)714735616;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_22;
					default:
						goto IL_22;
					}
					IL_33:
					num = (short)214564866;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22:
					num = (short)516816897;
					if (num == 0)
					{
						goto IL_33;
					}
					goto IL_33;
				}
				IL_125:
				num = (short)1890756458;
				short num3 = num;
				num = (short)683452266;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_169:
					break;
				default:
					num = (short)2088304640;
					if (num == 0)
					{
					}
					goto IL_17B;
				}
			}
			return false;
			IL_17B:
			num = (short)1565523968;
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00029EB8 File Offset: 0x000280B8
		private bool method_39(int int_1)
		{
			List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator();
			short num;
			bool result;
			try
			{
				num = (short)724697096;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						GClass6 gclass;
						if (gclass.method_3() == int_1)
						{
							num = (short)473759747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_114;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)562954244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass = enumerator.Current;
						num = (short)522780677;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						result = true;
						num = (short)1074266113;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)986906630;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						GClass6 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)217579527;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						goto IL_158;
					case 7:
						num = (short)788004864;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1785987074;
					num2 = (int)((IntPtr)num);
				}
				IL_114:
				num = (short)1764134859;
				short num3 = num;
				num = (short)823431115;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_158:
					break;
				default:
					num = (short)1005387776;
					if (num == 0)
					{
					}
					goto IL_17B;
				}
			}
			finally
			{
				num = (short)517210113;
				if (num == 0)
				{
				}
				((IDisposable)enumerator).Dispose();
			}
			return false;
			IL_17B:
			num = (short)47841280;
			return result;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0002A068 File Offset: 0x00028268
		public bool method_40(DutPortsMapping dutPortsMapping_0)
		{
			short num = (short)985661441;
			if (num == 0)
			{
			}
			if (this.list_1.Count != dutPortsMapping_0.list_1.Count)
			{
				num = (short)1551619938;
				short num2 = num;
				num = (short)1537791842;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1606615040;
					num = (short)1253244928;
					if (num == 0)
					{
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0002A0EC File Offset: 0x000282EC
		public bool method_41(DutPortsMapping dutPortsMapping_0)
		{
			short num = (short)1712324608;
			switch (num)
			{
			default:
			{
				num = (short)914948098;
				int num2 = (int)((IntPtr)num);
				List<GClass6>.Enumerator enumerator;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_89;
					case 1:
						goto IL_1D6;
					}
					if (!this.method_40(dutPortsMapping_0))
					{
						num = (short)1675100161;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)629014528;
						enumerator = this.list_1.GetEnumerator();
						num = (short)305070080;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_89:
				try
				{
					num = (short)969277446;
					num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int int_;
							int int_2;
							GClass6 gclass;
							if (dutPortsMapping_0.method_33(int_, int_2) != gclass.Int32_0)
							{
								num = (short)814026503;
								short num3 = num;
								num = (short)1330843399;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_1BF;
								default:
									num = (short)1959723008;
									if (num == 0)
									{
									}
									num = (short)1176240129;
									num2 = (int)((IntPtr)num);
									continue;
								}
							}
							break;
						}
						case 1:
							result = false;
							num = (short)1475739653;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1670840323;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass6 gclass = enumerator.Current;
							int int_ = gclass.method_0();
							int int_2 = gclass.method_3();
							num = (short)1299382272;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							num = (short)2130182148;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_1BF;
						case 5:
							goto IL_1C1;
						}
						num = (short)1504509954;
						num2 = (int)((IntPtr)num);
					}
					IL_1BF:
					return true;
					IL_1C1:
					return result;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				return true;
				IL_1D6:
				num = (short)1183186945;
				if (num == 0)
				{
				}
				return false;
			}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0002A300 File Offset: 0x00028500
		public int method_42()
		{
			short num = (short)1759313920;
			switch (num)
			{
			}
			int num6;
			for (;;)
			{
				num = (short)1823512812;
				short num2 = num;
				num = (short)884578540;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_142:
					int int_;
					int int_2;
					if (this.method_33(int_, int_2) <= 0)
					{
						goto IL_21;
					}
					num = (short)1526333446;
					num3 = (int)((IntPtr)num);
					break;
				}
				case 1:
					goto IL_153;
				default:
					goto IL_153;
				}
				int num4;
				for (;;)
				{
					IL_101:
					switch (num3)
					{
					case 0:
					case 8:
					{
						int int_ = num4 + 1;
						int int_3 = num4 + 2;
						int int_2 = num4 + 3;
						int num5 = num4 + 4;
						num = (short)74842119;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)1489436675;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_21;
					case 3:
						goto IL_142;
					case 4:
					{
						int int_3;
						int num5;
						if (this.method_33(int_3, num5) > 0)
						{
							num = (short)772079621;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					}
					case 5:
						num = (short)1476263937;
						if (num == 0)
						{
						}
						num = (short)1953497088;
						num6++;
						num = (short)889520130;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)875692036;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						int num5;
						if (num5 <= this.NumOfSingleEndedPorts)
						{
							num = (short)1156907009;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return num6;
					}
					}
					break;
				}
				continue;
				IL_21:
				num4 += 4;
				num = (short)1434648576;
				num3 = (int)((IntPtr)num);
				goto IL_101;
				IL_153:
				num = (short)2068578304;
				if (num == 0)
				{
				}
				num6 = 0;
				num4 = 0;
				num = (short)1291583496;
				num3 = (int)((IntPtr)num);
				goto IL_101;
			}
			return num6;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0002A4C0 File Offset: 0x000286C0
		public Tuple<int, int> method_43(int int_1)
		{
			short num = (short)1896415232;
			switch (num)
			{
			}
			int num5;
			int num6;
			for (;;)
			{
				int num2 = -1;
				int num3 = 0;
				num = (short)2057502728;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					int int_2;
					int int_3;
					int int_4;
					int num7;
					switch (num4)
					{
					case 0:
						num2++;
						num = (short)883228678;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_205;
					case 2:
						num5 = this.method_33(int_2, int_3);
						num6 = this.method_33(int_4, num7);
						num = (short)1283260419;
						num4 = (int)((IntPtr)num);
						continue;
					case 3:
						if (num5 > 0)
						{
							num = (short)247529481;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F5;
					case 4:
						if (num7 <= this.NumOfSingleEndedPorts)
						{
							num = (short)331284482;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1ED;
					case 5:
					case 8:
						goto IL_6E;
					case 6:
						num = (short)142409729;
						if (num != 0)
						{
							goto IL_F5;
						}
						goto IL_F5;
					case 7:
					{
						num = (short)1353648811;
						short num8 = num;
						num = (short)1435830955;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_6E;
						default:
							num = (short)303038464;
							if (num == 0)
							{
							}
							if (num6 > 0)
							{
								num = (short)1098317824;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F5;
						}
						break;
					}
					case 9:
						num = (short)1366556679;
						num4 = (int)((IntPtr)num);
						continue;
					case 10:
						if (num2 == int_1)
						{
							num = (short)1116405761;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num3 += 4;
						num = (short)1552482309;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_6E:
					int_2 = num3 + 1;
					int_4 = num3 + 2;
					int_3 = num3 + 3;
					num7 = num3 + 4;
					num = (short)904724484;
					num4 = (int)((IntPtr)num);
					continue;
					IL_F5:
					num = (short)1494679552;
					num = (short)268632074;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_1ED:
			throw new Exception(string.Format("Cannot get logical ports of differential thru path {0} : index out of range.", int_1 + 1));
			IL_205:
			return new Tuple<int, int>(num5, num6);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0002A6DC File Offset: 0x000288DC
		public int method_44(int int_1)
		{
			DutPortsMapping.Class3 @class = new DutPortsMapping.Class3();
			@class.int_0 = int_1;
			GClass6 gclass = this.list_1.Find(new Predicate<GClass6>(@class.method_0));
			if (gclass == null)
			{
				short num = (short)525026462;
				short num2 = num;
				num = (short)1175012510;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)224395265;
					if (num == 0)
					{
					}
					num = (short)1530396672;
					num = (short)1541865472;
					if (num == 0)
					{
					}
					return -1;
				}
			}
			int int_2 = gclass.method_0();
			int int_3 = gclass.method_3();
			int int_4 = this.method_27(int_2);
			int int_5 = this.method_27(int_3);
			return this.method_33(int_4, int_5);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0002A79C File Offset: 0x0002899C
		public Tuple<int, int> method_45()
		{
			short num = (short)1710292992;
			switch (num)
			{
			default:
			{
				num = (short)1424490501;
				int num2 = (int)((IntPtr)num);
				int num3;
				int num5;
				for (;;)
				{
					num = (short)1034354689;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_152;
					case 1:
						if (num3 > 0)
						{
							num = (short)1516961795;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_166;
					case 2:
						goto IL_164;
					case 3:
					{
						num = (short)111184191;
						short num4 = num;
						num = (short)1326942527;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_127;
						default:
							num = (short)60686336;
							if (num == 0)
							{
							}
							num = (short)1299251204;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						if (num5 > 0)
						{
							num = (short)524681216;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_166;
					}
					if (this.NumOfSingleEndedPorts % 4 != 3)
					{
						num = (short)1749942274;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int numOfSingleEndedPorts = this.NumOfSingleEndedPorts;
					int num6 = numOfSingleEndedPorts - 1;
					int int_ = num6 - 1;
					num3 = this.method_33(int_, numOfSingleEndedPorts);
					num5 = this.method_34(num6);
					IL_127:
					num = (short)1437466625;
					num2 = (int)((IntPtr)num);
				}
				IL_152:
				num = (short)1000669184;
				return new Tuple<int, int>(num3, num5);
				IL_164:
				return null;
				IL_166:
				return null;
			}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0002A910 File Offset: 0x00028B10
		public int NumOfSingleEndedPorts
		{
			get
			{
				short num = (short)840957953;
				if (num == 0)
				{
				}
				num = (short)1261633536;
				num = (short)2007123469;
				short num2 = num;
				num = (short)1201882637;
				switch (num2 == num)
				{
				default:
					num = (short)317849600;
					if (num == 0)
					{
					}
					return this.list_0.Count;
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0002A984 File Offset: 0x00028B84
		public int NumOfDifferentialPorts
		{
			get
			{
				short num = (short)1490223105;
				if (num == 0)
				{
				}
				num = (short)1221132288;
				num = (short)209928114;
				short num2 = num;
				num = (short)1088044978;
				switch (num2 == num)
				{
				default:
					num = (short)159711232;
					if (num == 0)
					{
					}
					return this.list_1.Count;
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0002A9F8 File Offset: 0x00028BF8
		public int NumOfTrueDifferentialPorts
		{
			get
			{
				short num = (short)1943994369;
				if (num == 0)
				{
				}
				int num2 = 0;
				using (List<GClass6>.Enumerator enumerator = this.list_1.GetEnumerator())
				{
					num = (short)137428995;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num = (short)1416822785;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)796773928;
							short num4 = num;
							num = (short)1630457384;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_8B;
							}
							goto Block_5;
						}
						case 2:
							num2++;
							num = (short)1951334404;
							num3 = (int)((IntPtr)num);
							continue;
						case 5:
							if (enumerator.Current.Boolean_0)
							{
								num = (short)810287106;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 6:
							if (!enumerator.MoveNext())
							{
								num = (short)2029518848;
								num3 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1564475397;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IL_8B:
						num = (short)1621360646;
						num3 = (int)((IntPtr)num);
					}
					Block_5:
					num = (short)1810366464;
					if (num == 0)
					{
					}
				}
				num = (short)790298624;
				return num2;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000228F File Offset: 0x0000048F
		public DutPortsMapping()
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0002AB6C File Offset: 0x00028D6C
		public DutPortsMapping(int int_1)
		{
			string string_ = this.method_48(int_1);
			string string_2 = this.method_49(int_1);
			DutPortsMapping dutPortsMapping_ = DutPortsMapping.smethod_1(string_, string_2);
			this.method_47(dutPortsMapping_);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0002ABC0 File Offset: 0x00028DC0
		public DutPortsMapping method_46()
		{
			short num = (short)866686749;
			short num2 = num;
			num = (short)186554141;
			switch (num2 == num)
			{
			default:
				num = (short)1969618944;
				break;
			case true:
				break;
			}
			num = (short)1824784384;
			if (num == 0)
			{
			}
			num = (short)1076756481;
			if (num == 0)
			{
			}
			DutPortsMapping dutPortsMapping = new DutPortsMapping();
			dutPortsMapping.method_47(this);
			return dutPortsMapping;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0002AC38 File Offset: 0x00028E38
		private void method_47(DutPortsMapping dutPortsMapping_0)
		{
			short num = (short)350748672;
			switch (num)
			{
			default:
				this.string_0 = dutPortsMapping_0.string_0;
				this.list_0.Clear();
				using (List<GClass5>.Enumerator enumerator = dutPortsMapping_0.list_0.GetEnumerator())
				{
					num = (short)2048065539;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1500774404;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass5 gclass = enumerator.Current;
							this.list_0.Add(gclass.method_0());
							num = (short)114098178;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_141;
						case 2:
						{
							num = (short)1215235162;
							short num3 = num;
							num = (short)1936262234;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1300365312;
								if (num != 0)
								{
									goto IL_6D;
								}
								goto IL_6D;
							}
							break;
						}
						case 3:
							goto IL_6D;
						case 4:
							break;
						default:
							goto IL_6D;
						}
						num = (short)1175584769;
						num2 = (int)((IntPtr)num);
						continue;
						IL_6D:
						num = (short)1783693313;
						if (num == 0)
						{
						}
						num = (short)1901199360;
						num2 = (int)((IntPtr)num);
					}
					IL_141:;
				}
				this.list_1.Clear();
				using (List<GClass6>.Enumerator enumerator2 = dutPortsMapping_0.list_1.GetEnumerator())
				{
					num = (short)944898051;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!enumerator2.MoveNext())
							{
								num = (short)1676607492;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass6 gclass2 = enumerator2.Current;
							this.list_1.Add(gclass2.method_6());
							num = (short)1161560066;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_209;
						case 4:
							num = (short)1403060225;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)690749440;
						num2 = (int)((IntPtr)num);
					}
					IL_209:;
				}
				num = (short)773455872;
				this.IsTdrConfig = dutPortsMapping_0.IsTdrConfig;
				return;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0002AEA8 File Offset: 0x000290A8
		private string method_48(int int_1)
		{
			short num = (short)1412825088;
			switch (num)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 1;
				num = (short)465305604;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					switch (num3)
					{
					case 0:
						num = (short)1027211265;
						if (num == 0)
						{
						}
						if (num2 % 2 == 0)
						{
							num = (short)667287554;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)219348997;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 4:
						num = (short)962330630;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1808334855;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_18D;
					case 5:
						num = (short)166592512;
						text = "<<<<<<";
						goto IL_26;
					case 6:
						if (num2 <= int_1)
						{
							num = (short)2121465856;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4;
					case 7:
						text = ">>>>>>";
						goto IL_26;
					}
					break;
					IL_26:
					string arg = text;
					string value = string.Format("{0}|{1}|{2}|", num2, num2, arg);
					stringBuilder.Append(value);
					num2++;
					num = (short)638822705;
					short num4 = num;
					num = (short)1821419825;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_A4:
						num = (short)945225731;
						num3 = (int)((IntPtr)num);
						break;
					default:
						num = (short)931659776;
						if (num == 0)
						{
						}
						num = (short)377749505;
						num3 = (int)((IntPtr)num);
						break;
					}
				}
			}
			IL_18D:
			return stringBuilder.ToString();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0002B048 File Offset: 0x00029248
		private string method_49(int int_1)
		{
			short num = (short)369426432;
			switch (num)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 1;
				int num3 = 0;
				num = (short)1961951241;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						num = (short)428877006;
						short num5 = num;
						num = (short)361899214;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_178;
						}
						goto Block_6;
					}
					case 1:
						if (num3 + 4 <= int_1)
						{
							num = (short)319553541;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1162280970;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_B9;
					case 3:
					case 4:
					case 12:
						goto IL_2A3;
					case 5:
					{
						int num6 = num2;
						int num7 = num2 + 1;
						string value = string.Format("{0}|2P|{1}|2P|0|UC|0|UC|", num6, num7);
						num2 += 2;
						num3 += 4;
						stringBuilder.Append(value);
						num = (short)156434434;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (num3 >= int_1)
						{
							num = (short)1166606348;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_178;
					case 7:
					{
						int num8 = num2;
						int num9 = num2 + 1;
						string value2 = string.Format("{0}|1P|{1}|1P|", num8, num9);
						stringBuilder.Append(value2);
						num = (short)352059395;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						int num10 = num2;
						int num11 = num2 + 1;
						string value3 = string.Format("{0}|2P|{1}|1P|0|UC|", num10, num11);
						stringBuilder.Append(value3);
						num = (short)406913024;
						num = (short)1526661120;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)417988609;
						if (num == 0)
						{
							goto IL_B9;
						}
						goto IL_B9;
					case 10:
						if (num3 + 3 == int_1)
						{
							num = (short)505872392;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1886584843;
						num4 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (num3 + 2 == int_1)
						{
							num = (short)1901592583;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int num12 = num2;
						string value4 = string.Format("{0}|1P|", num12);
						stringBuilder.Append(value4);
						num = (short)595591172;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_B9:
					num = (short)902561798;
					num4 = (int)((IntPtr)num);
					continue;
					IL_178:
					num = (short)254214145;
					num4 = (int)((IntPtr)num);
				}
			}
			Block_6:
			num = (short)859832320;
			if (num == 0)
			{
			}
			IL_2A3:
			return stringBuilder.ToString();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0002B300 File Offset: 0x00029500
		public void method_50(string string_2)
		{
			short num = (short)961427753;
			short num2 = num;
			num = (short)2009741609;
			switch (num2 == num)
			{
			default:
				num = (short)562692096;
				break;
			case true:
				break;
			}
			num = (short)662044673;
			if (num == 0)
			{
			}
			num = (short)992411648;
			if (num == 0)
			{
			}
			this.string_0 = string_2;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0002B370 File Offset: 0x00029570
		public string method_51()
		{
			short num = (short)945750017;
			if (num == 0)
			{
			}
			if (string.IsNullOrWhiteSpace(this.string_0))
			{
				num = (short)558825472;
				num = (short)2051754694;
				short num2 = num;
				num = (short)1441876678;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)952631296;
					if (num == 0)
					{
					}
					return string.Format("Default {0}-Port Configuration", this.NumOfSingleEndedPorts);
				}
			}
			return this.string_0;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0002B404 File Offset: 0x00029604
		public string method_52()
		{
			short num = (short)845021184;
			switch (num)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 1;
				num = (short)1162936327;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						num = (short)1423814262;
						short num4 = num;
						num = (short)1647554166;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_B1;
						default:
							num = (short)2136080384;
							if (num != 0)
							{
								goto IL_14F;
							}
							goto IL_14F;
						}
						break;
					}
					case 1:
						goto IL_1FA;
					case 2:
					{
						GClass5 gclass;
						if (gclass != null)
						{
							num = (short)2144075781;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14F;
					}
					case 3:
					{
						if (this.IsTdrConfig)
						{
							num = (short)620036100;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass;
						string arg = gclass.Int32_2.ToString();
						num = (short)1068105737;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						num = (short)1946812416;
						GClass5 gclass;
						string arg = this.method_0(gclass.Int32_2);
						num = (short)1231552518;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_B1;
					case 6:
					case 9:
					{
						GClass5 gclass;
						string arg;
						stringBuilder.Append(string.Format("{0}|{1}|{2}|", arg, gclass.Int32_1, gclass.String_0));
						num = (short)1868234752;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 8:
						num = (short)965869578;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (num2 > DutPortsMapping.int_0)
						{
							num = (short)1574043649;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 gclass = this.method_15(num2, false);
						num = (short)1764294658;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_B1:
					num = (short)1836974083;
					num3 = (int)((IntPtr)num);
					continue;
					IL_14F:
					num2++;
					num = (short)314769416;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_1FA:
			num = (short)770768897;
			if (num == 0)
			{
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0002B624 File Offset: 0x00029824
		public string method_53()
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num = 1;
				short num2 = (short)1400045577;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						num2 = (short)411303936;
						if (!this.method_39(num))
						{
							GClass6 gclass;
							stringBuilder.Append(string.Format("{0}|1P|", gclass.Int32_0));
							num2 = (short)1200947203;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1193157440;
						short num4 = num2;
						num2 = (short)1709187904;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_C5;
						default:
							num2 = (short)1310261248;
							if (num2 == 0)
							{
							}
							num2 = (short)141295626;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					case 1:
					{
						GClass6 gclass;
						if (gclass != null)
						{
							num2 = (short)1528102917;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						goto IL_06;
					}
					case 2:
					{
						GClass6 gclass;
						stringBuilder.Append(string.Format("{0}|2P|", gclass.Int32_0));
						num2 = (short)873594888;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					case 3:
					case 8:
					case 11:
						goto IL_06;
					case 4:
					case 9:
						num2 = (short)1484849158;
						num3 = (int)((IntPtr)num2);
						continue;
					case 5:
						num2 = (short)58851335;
						num3 = (int)((IntPtr)num2);
						continue;
					case 6:
					{
						if (num > DutPortsMapping.int_0)
						{
							num2 = (short)1539899404;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						GClass6 gclass = this.method_31(num, true);
						goto IL_C5;
					}
					case 7:
						if (this.method_38(num))
						{
							num2 = (short)2106327042;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1433337856;
						num3 = (int)((IntPtr)num2);
						continue;
					case 10:
						stringBuilder.Append("0|UC|");
						num2 = (short)1386151947;
						num3 = (int)((IntPtr)num2);
						continue;
					case 12:
						goto IL_228;
					}
					break;
					IL_06:
					num++;
					num2 = (short)1562181633;
					if (num2 == 0)
					{
					}
					num2 = (short)848494596;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_C5:
					num2 = (short)2091909121;
					num3 = (int)((IntPtr)num2);
				}
			}
			IL_228:
			return stringBuilder.ToString();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0002B860 File Offset: 0x00029A60
		public static int smethod_0(string string_2)
		{
			int num;
			int num2;
			short num3;
			for (;;)
			{
				num = int.Parse(string_2.Substring(0, 1));
				string text = string_2.Substring(1, 1).ToUpper();
				num2 = 0;
				num3 = (short)1704324687;
				short num4 = num3;
				num3 = (short)17493583;
				int num5;
				switch ((num4 == num3) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_10D:
					num3 = (short)761004036;
					num5 = (int)((IntPtr)num3);
					break;
				case 1:
					goto IL_120;
				default:
					goto IL_120;
				}
				for (;;)
				{
					IL_DB:
					switch (num5)
					{
					case 0:
						num2 = 2;
						num3 = (short)2048065539;
						num5 = (int)((IntPtr)num3);
						continue;
					case 1:
						if (text.Equals("B"))
						{
							num3 = (short)579534848;
							num5 = (int)((IntPtr)num3);
							continue;
						}
						num3 = (short)1971781639;
						num5 = (int)((IntPtr)num3);
						continue;
					case 2:
					case 3:
					case 4:
						goto IL_1A6;
					case 5:
						goto IL_10B;
					case 6:
						if (text.Equals("A"))
						{
							num3 = (short)717684736;
							num3 = (short)414580744;
							num5 = (int)((IntPtr)num3);
							continue;
						}
						num3 = (short)75825153;
						num5 = (int)((IntPtr)num3);
						continue;
					case 7:
						if (text.Equals("C"))
						{
							num3 = (short)175308805;
							num5 = (int)((IntPtr)num3);
							continue;
						}
						num2 = 4;
						num3 = (short)2125135874;
						num5 = (int)((IntPtr)num3);
						continue;
					case 8:
						num2 = 1;
						num3 = (short)2127888393;
						num5 = (int)((IntPtr)num3);
						continue;
					case 9:
						goto IL_195;
					}
					break;
				}
				continue;
				IL_10B:
				num2 = 3;
				goto IL_10D;
				IL_120:
				num3 = (short)1047527424;
				if (num3 == 0)
				{
				}
				num3 = (short)880345094;
				num5 = (int)((IntPtr)num3);
				goto IL_DB;
			}
			IL_195:
			num3 = (short)776601601;
			if (num3 == 0)
			{
			}
			IL_1A6:
			return 4 * (num - 1) + num2;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0002BA1C File Offset: 0x00029C1C
		public static DutPortsMapping smethod_1(string string_2, string string_3)
		{
			short num = (short)899088384;
			switch (num)
			{
			}
			DutPortsMapping dutPortsMapping;
			Tuple<int, int, int, string> tuple_;
			Tuple<int, int, int, string> tuple_2;
			Tuple<int, int, string> tuple;
			Tuple<int, int, string> tuple2;
			Tuple<int, int, int, string> tuple_5;
			Tuple<int, int, string> tuple3;
			for (;;)
			{
				string[] array = string_2.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				int num2 = 0;
				num = (short)466681884;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					string text;
					string[] array3;
					int num8;
					int num9;
					int num11;
					int num13;
					int num14;
					switch (num3)
					{
					case 0:
						num = (short)1873215498;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 46:
					case 47:
						num4++;
						num = (short)2115633174;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						if (!text.Contains("PNA"))
						{
							num = (short)64159757;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_48E;
					case 3:
					{
						num = (short)502866358;
						short num5 = num;
						num = (short)623714742;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_925;
						default:
						{
							num = (short)1393557504;
							if (num == 0)
							{
							}
							int num6;
							if (num6 % 3 != 0)
							{
								num = (short)2118778884;
								num3 = (int)((IntPtr)num);
								continue;
							}
							array3 = string_3.Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
							int num7 = array3.Length;
							num = (short)771620888;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
						goto IL_913;
					case 5:
						text = array[num8].ToUpper();
						num = (short)251592706;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						DutPortsMapping.smethod_4(dutPortsMapping, tuple_, tuple_2, tuple, tuple2);
						num9 += 2;
						num = (short)972816433;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					case 33:
					case 49:
					{
						int num10 = num9 + 1;
						num11 = num10 + 1;
						int item = num11 + 1;
						num = (short)869204004;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						int num10;
						int num12;
						if (num10 == num12)
						{
							num = (short)1665859600;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1525809182;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)133693463;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						string text2;
						if (text2 != "2P")
						{
							num = (short)567607302;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_337;
					}
					case 11:
					case 28:
						num = (short)1903951914;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num6;
						if (num6 != 0)
						{
							num = (short)206241817;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_913;
					}
					case 13:
						num = (short)1564672037;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_945;
					case 15:
						if (!text.Contains("C"))
						{
							num = (short)340918312;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DF;
					case 16:
						goto IL_925;
					case 17:
						num = (short)827260963;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						num = (short)354877483;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_937;
					case 20:
					{
						int num12;
						if (num4 >= num12)
						{
							num = (short)625475605;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num8 = num4 + num4 * 2;
						num = (short)1589248044;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						goto IL_9A;
					case 22:
					case 45:
						num = (short)1158807572;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						int num6;
						int num7;
						if (num7 / 2 != num6 / 3)
						{
							num = (short)1195704334;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num12 = num6 / 3;
						dutPortsMapping = new DutPortsMapping();
						num4 = 0;
						num = (short)605814829;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						int num7;
						if (num7 != 0)
						{
							num = (short)1664811025;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_945;
					}
					case 25:
						num = (short)1462173699;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						int num12;
						if (num9 == num12)
						{
							num = (short)1125777427;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int item2 = int.Parse(array[num13]);
						num13++;
						int item3 = int.Parse(array[num13]);
						num13++;
						string item4 = array[num13];
						num13++;
						int item5 = int.Parse(array3[num14]);
						num14++;
						string text2 = array3[num14].ToUpper();
						num14++;
						int num10;
						tuple_2 = new Tuple<int, int, int, string>(num10, item3, item2, item4);
						tuple2 = new Tuple<int, int, string>(num10, item5, text2);
						num = (short)1869086728;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						goto IL_48E;
					case 29:
					{
						int num12;
						if (num11 == num12)
						{
							num = (short)580124720;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int item6 = int.Parse(array[num13]);
						num13++;
						int item7 = int.Parse(array[num13]);
						num13++;
						string item8 = array[num13];
						num13++;
						int item9 = int.Parse(array3[num14]);
						num14++;
						string item10 = array3[num14].ToUpper();
						num14++;
						int item;
						Tuple<int, int, int, string> tuple_3 = new Tuple<int, int, int, string>(item, item7, item6, item8);
						Tuple<int, int, string> tuple_4 = new Tuple<int, int, string>(item, item9, item10);
						DutPortsMapping.smethod_2(dutPortsMapping, tuple_, tuple_2, tuple_5, tuple_3, tuple, tuple2, tuple3, tuple_4);
						num9 += 4;
						num = (short)1102053383;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 30:
					{
						string text3;
						if (text3 != "2P")
						{
							num = (short)2113732609;
							if (num == 0)
							{
							}
							num = (short)362938368;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_337;
					}
					case 31:
						if (!text.Contains("A"))
						{
							num = (short)640745490;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DF;
					case 32:
						if (text.Contains("D"))
						{
							num = (short)1975386146;
							num3 = (int)((IntPtr)num);
							continue;
						}
						dutPortsMapping.IsTdrConfig = false;
						num = (short)1673527343;
						num3 = (int)((IntPtr)num);
						continue;
					case 34:
						goto IL_DF;
					case 35:
					{
						int num7;
						if (num7 % 2 == 0)
						{
							num = (short)447283209;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_945;
					}
					case 36:
					{
						int num12;
						if (num9 <= num12)
						{
							num = (short)650313769;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return dutPortsMapping;
					}
					case 37:
						if (text.Contains("TS"))
						{
							num = (short)142868507;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1551761439;
						num3 = (int)((IntPtr)num);
						continue;
					case 38:
						num = (short)2020737039;
						num3 = (int)((IntPtr)num);
						continue;
					case 39:
					{
						int num6 = array.Length;
						num = (short)1118502924;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 40:
						num = (short)1268842528;
						num3 = (int)((IntPtr)num);
						continue;
					case 41:
					{
						int item11 = int.Parse(array[num13]);
						num13++;
						int item12 = int.Parse(array[num13]);
						num13++;
						string item13 = array[num13];
						num13++;
						int item14 = int.Parse(array3[num14]);
						num14++;
						string text3 = array3[num14].ToUpper();
						num14++;
						tuple_ = new Tuple<int, int, int, string>(num9, item12, item11, item13);
						tuple = new Tuple<int, int, string>(num9, item14, text3);
						num = (short)419102746;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 42:
						if (num2 >= array2.Length)
						{
							num = (short)693567527;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2++;
						num = (short)1631387659;
						num3 = (int)((IntPtr)num);
						continue;
					case 43:
						if (!text.Contains("B"))
						{
							num = (short)1204027430;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DF;
					case 44:
					{
						int num6;
						if (num8 < num6)
						{
							num = (short)1052246021;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					}
					case 48:
						goto IL_963;
					}
					break;
					IL_9A:
					num13 = 0;
					num14 = 0;
					num9 = 1;
					num = (short)1949892641;
					num3 = (int)((IntPtr)num);
					continue;
					IL_DF:
					string[] array4 = array;
					int num15 = num8;
					num2 = DutPortsMapping.smethod_0(text);
					array4[num15] = num2.ToString();
					dutPortsMapping.IsTdrConfig = true;
					num = (short)1280180270;
					num3 = (int)((IntPtr)num);
					continue;
					IL_337:
					int item15 = int.Parse(array[num13]);
					num13++;
					int item16 = int.Parse(array[num13]);
					num13++;
					string item17 = array[num13];
					num13++;
					int item18 = int.Parse(array3[num14]);
					num14++;
					string item19 = array3[num14].ToUpper();
					num14++;
					tuple_5 = new Tuple<int, int, int, string>(num11, item16, item15, item17);
					tuple3 = new Tuple<int, int, string>(num11, item18, item19);
					num = (short)1818296349;
					num3 = (int)((IntPtr)num);
					continue;
					IL_48E:
					string[] array5 = array;
					int num16 = num8;
					num2 = num4 + 1;
					array5[num16] = num2.ToString();
					num = (short)1125974017;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_913:
			throw new Exception(string.Format("Cannot parse ports mapping string : {0}, {1}", string_2, string_3));
			IL_925:
			DutPortsMapping.smethod_4(dutPortsMapping, tuple_, tuple_2, tuple, tuple2);
			return dutPortsMapping;
			IL_937:
			DutPortsMapping.smethod_5(dutPortsMapping, tuple_, tuple);
			return dutPortsMapping;
			IL_945:
			num = (short)1558511616;
			throw new Exception(string.Format("Cannot parse ports mapping string : {0}, {1}", string_2, string_3));
			IL_963:
			DutPortsMapping.smethod_3(dutPortsMapping, tuple_, tuple_2, tuple_5, tuple, tuple2, tuple3);
			return dutPortsMapping;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0002C3A4 File Offset: 0x0002A5A4
		private static void smethod_2(DutPortsMapping dutPortsMapping_0, Tuple<int, int, int, string> tuple_0, Tuple<int, int, int, string> tuple_1, Tuple<int, int, int, string> tuple_2, Tuple<int, int, int, string> tuple_3, Tuple<int, int, string> tuple_4, Tuple<int, int, string> tuple_5, Tuple<int, int, string> tuple_6, Tuple<int, int, string> tuple_7)
		{
			short num = (short)1207369728;
			switch (num)
			{
			}
			for (;;)
			{
				int item = tuple_0.Item1;
				int item2 = tuple_0.Item2;
				int item3 = tuple_0.Item3;
				string item4 = tuple_0.Item4;
				int item5 = tuple_1.Item1;
				int item6 = tuple_1.Item2;
				int item7 = tuple_1.Item3;
				string item8 = tuple_1.Item4;
				int item9 = tuple_2.Item1;
				int item10 = tuple_2.Item2;
				int item11 = tuple_2.Item3;
				string item12 = tuple_2.Item4;
				int item13 = tuple_3.Item1;
				int item14 = tuple_3.Item2;
				int item15 = tuple_3.Item3;
				string item16 = tuple_3.Item4;
				dutPortsMapping_0.method_55(item, item2, item3, item4);
				dutPortsMapping_0.method_55(item5, item6, item7, item8);
				dutPortsMapping_0.method_55(item9, item10, item11, item12);
				dutPortsMapping_0.method_55(item13, item14, item15, item16);
				int item17 = tuple_4.Item2;
				string a = tuple_4.Item3.ToUpper();
				int item18 = tuple_5.Item2;
				string a2 = tuple_5.Item3.ToUpper();
				int item19 = tuple_6.Item2;
				string a3 = tuple_6.Item3.ToUpper();
				int item20 = tuple_7.Item2;
				string a4 = tuple_7.Item3.ToUpper();
				num = (short)1932001293;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_9D;
					case 1:
						goto IL_28F;
					case 2:
						if (a3 == "1P")
						{
							num = (short)1638596609;
							if (num == 0)
							{
							}
							num = (short)1614610453;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28F;
					case 3:
						num = (short)1141243906;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						dutPortsMapping_0.method_57(item5, item13, item18);
						num = (short)2030174218;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (!(a3 == "2P"))
						{
							num = (short)348520451;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28F;
					case 6:
						num = (short)959774720;
						dutPortsMapping_0.method_56(item13, item20);
						num = (short)482869256;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (!(a4 == "2P"))
						{
							num = (short)1176633355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 8:
						return;
					case 9:
						if (a == "1P")
						{
							num = (short)678756368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42;
					case 10:
					case 12:
						goto IL_14D;
					case 11:
						num = (short)391905280;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (a == "2P")
						{
							num = (short)567410706;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)552927241;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (a2 == "2P")
						{
							num = (short)547356676;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)778633231;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (a2 == "1P")
						{
							num = (short)1554972689;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14D;
					case 16:
						dutPortsMapping_0.method_56(item, item17);
						num = (short)1474756628;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						dutPortsMapping_0.method_56(item5, item18);
						num = (short)2062876684;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						dutPortsMapping_0.method_57(item, item9, item17);
						num = (short)1309802515;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
					{
						num = (short)1181140010;
						short num3 = num;
						num = (short)1261487146;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9D;
						default:
							num = (short)2123497472;
							if (num != 0)
							{
								goto IL_42;
							}
							goto IL_42;
						}
						break;
					}
					case 20:
						goto IL_42;
					case 21:
						dutPortsMapping_0.method_56(item9, item19);
						num = (short)213843969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_42:
					num = (short)1010106382;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9D:
					if (a4 == "1P")
					{
						num = (short)1664352262;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_14D:
					num = (short)908853253;
					num2 = (int)((IntPtr)num);
					continue;
					IL_28F:
					num = (short)1826619399;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0002C840 File Offset: 0x0002AA40
		private static void smethod_3(DutPortsMapping dutPortsMapping_0, Tuple<int, int, int, string> tuple_0, Tuple<int, int, int, string> tuple_1, Tuple<int, int, int, string> tuple_2, Tuple<int, int, string> tuple_3, Tuple<int, int, string> tuple_4, Tuple<int, int, string> tuple_5)
		{
			short num = (short)297074688;
			switch (num)
			{
			}
			for (;;)
			{
				int item = tuple_0.Item1;
				int item2 = tuple_0.Item2;
				int item3 = tuple_0.Item3;
				string item4 = tuple_0.Item4;
				int item5 = tuple_1.Item1;
				int item6 = tuple_1.Item2;
				int item7 = tuple_1.Item3;
				string item8 = tuple_1.Item4;
				int item9 = tuple_2.Item1;
				int item10 = tuple_2.Item2;
				int item11 = tuple_2.Item3;
				string item12 = tuple_2.Item4;
				dutPortsMapping_0.method_55(item, item2, item3, item4);
				dutPortsMapping_0.method_55(item5, item6, item7, item8);
				dutPortsMapping_0.method_55(item9, item10, item11, item12);
				int item13 = tuple_3.Item2;
				num = (short)2004615171;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_A7;
					case 1:
					{
						int item14;
						dutPortsMapping_0.method_56(item5, item14);
						num = (short)607329525;
						short num3 = num;
						num = (short)662314229;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)1551106049;
							if (num == 0)
							{
							}
							num = (short)2084700160;
							if (num == 0)
							{
							}
							num = (short)2022965253;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						string a;
						if (a == "1P")
						{
							num = (short)1989738497;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 3:
					{
						string a2 = tuple_3.Item3.ToUpper();
						int item14 = tuple_4.Item2;
						string a = tuple_4.Item3.ToUpper();
						int item15 = tuple_5.Item2;
						tuple_5.Item3.ToUpper();
						if (a2 == "2P")
						{
							num = (short)1452081152;
							num = (short)1914765316;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A7;
					}
					case 4:
						goto IL_21;
					case 5:
						return;
					}
					break;
					IL_21:
					dutPortsMapping_0.method_57(item, item9, item13);
					num = (short)521338880;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A7:
					num = (short)2050424834;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0002CA60 File Offset: 0x0002AC60
		private static void smethod_4(DutPortsMapping dutPortsMapping_0, Tuple<int, int, int, string> tuple_0, Tuple<int, int, int, string> tuple_1, Tuple<int, int, string> tuple_2, Tuple<int, int, string> tuple_3)
		{
			short num = (short)1404633088;
			switch (num)
			{
			}
			int item;
			int item2;
			int item3;
			string item4;
			int item5;
			int item6;
			int item7;
			string item8;
			int item9;
			for (;;)
			{
				item = tuple_0.Item1;
				item2 = tuple_0.Item2;
				item3 = tuple_0.Item3;
				item4 = tuple_0.Item4;
				item5 = tuple_1.Item1;
				item6 = tuple_1.Item2;
				item7 = tuple_1.Item3;
				item8 = tuple_1.Item4;
				item9 = tuple_2.Item2;
				string a = tuple_2.Item3.ToUpper();
				int item10 = tuple_3.Item2;
				string a2 = tuple_3.Item3.ToUpper();
				num = (short)1644494851;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (a == "1P")
						{
							num = (short)571801604;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						if (a2 == "1P")
						{
							num = (short)5505024;
							num = (short)628424710;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
					{
						num = (short)1344499448;
						short num3 = num;
						num = (short)244477688;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)272105472;
							if (num == 0)
							{
							}
							num = (short)372113409;
							if (num == 0)
							{
							}
							if (a == "2P")
							{
								num = (short)1164771333;
								num2 = (int)((IntPtr)num);
								continue;
							}
							dutPortsMapping_0.method_55(item, item2, item3, item4);
							dutPortsMapping_0.method_55(item5, item6, item7, item8);
							num = (short)2084700160;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						num = (short)719912962;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_1F7;
					case 6:
						dutPortsMapping_0.method_56(item, item9);
						dutPortsMapping_0.method_56(item5, item10);
						num = (short)1963720705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_1F7:
			int num4 = item5 + 1;
			dutPortsMapping_0.method_55(item, item2, item3, item4);
			dutPortsMapping_0.method_55(num4, item6, item7, item8);
			dutPortsMapping_0.method_57(item, num4, item9);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0002CC90 File Offset: 0x0002AE90
		private static void smethod_5(DutPortsMapping dutPortsMapping_0, Tuple<int, int, int, string> tuple_0, Tuple<int, int, string> tuple_1)
		{
			short num = (short)1192361984;
			switch (num)
			{
			default:
			{
				num = (short)1832204913;
				short num2 = num;
				num = (short)1715157617;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_109:
					num = (short)2026045441;
					if (num != 0)
					{
					}
					num = (short)757661696;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)138084352;
					if (num != 0)
					{
						goto IL_BC;
					}
					goto IL_BC;
				}
				int item;
				int item2;
				int item3;
				string item4;
				for (;;)
				{
					IL_72:
					switch (num3)
					{
					case 0:
						return;
					case 1:
					{
						string a = tuple_1.Item3.ToUpper();
						dutPortsMapping_0.method_55(item, item2, item3, item4);
						if (a == "1P")
						{
							num = (short)1451163650;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 2:
						goto IL_100;
					}
					break;
				}
				goto IL_BC;
				IL_100:
				int item5;
				dutPortsMapping_0.method_56(item, item5);
				goto IL_109;
				IL_BC:
				num = (short)1480720384;
				item = tuple_0.Item1;
				item2 = tuple_0.Item2;
				item3 = tuple_0.Item3;
				item4 = tuple_0.Item4;
				item5 = tuple_1.Item2;
				num = (short)1292894209;
				num3 = (int)((IntPtr)num);
				goto IL_72;
			}
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
		public static DutPortsMapping smethod_6()
		{
			short num = (short)932938263;
			short num2 = num;
			num = (short)855671319;
			switch (num2 == num)
			{
			default:
				num = (short)1684078592;
				break;
			case true:
				break;
			}
			num = (short)912785409;
			if (num == 0)
			{
			}
			num = (short)1418002432;
			if (num == 0)
			{
			}
			GClass5 gclass = new GClass5();
			gclass.Int32_0 = 1;
			gclass.Int32_1 = 1;
			GClass5 gclass2 = new GClass5();
			gclass2.Int32_0 = 2;
			gclass2.Int32_1 = 2;
			return new DutPortsMapping
			{
				string_0 = "2-Port Cfg Thru 1-2",
				list_0 = 
				{
					gclass,
					gclass2
				}
			};
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0002CE7C File Offset: 0x0002B07C
		public static DutPortsMapping smethod_7()
		{
			short num = (short)1708017177;
			short num2 = num;
			num = (short)838223385;
			switch (num2 == num)
			{
			default:
				num = (short)250478592;
				break;
			case true:
				break;
			}
			num = (short)1360461824;
			if (num == 0)
			{
			}
			num = (short)1303052289;
			if (num == 0)
			{
			}
			GClass5 gclass = new GClass5();
			gclass.Int32_0 = 1;
			gclass.Int32_1 = 1;
			GClass5 gclass2 = new GClass5();
			gclass2.Int32_0 = 2;
			gclass2.Int32_1 = 3;
			GClass5 gclass3 = new GClass5();
			gclass3.Int32_0 = 3;
			gclass3.Int32_1 = 2;
			GClass5 gclass4 = new GClass5();
			gclass4.Int32_0 = 4;
			gclass4.Int32_1 = 4;
			GClass6 gclass5 = new GClass6();
			gclass5.Int32_0 = 1;
			gclass5.GClass5_0 = gclass;
			gclass5.GClass5_1 = gclass3;
			GClass6 gclass6 = new GClass6();
			gclass6.Int32_0 = 2;
			gclass6.GClass5_0 = gclass2;
			gclass6.GClass5_1 = gclass4;
			return new DutPortsMapping
			{
				string_0 = "4-Port Cfg Thru 1-3 Thru 2-4",
				list_0 = 
				{
					gclass,
					gclass2,
					gclass3,
					gclass4
				},
				list_1 = 
				{
					gclass5,
					gclass6
				}
			};
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
		public void method_54(int int_1, int int_2)
		{
			short num = (short)304291809;
			short num2 = num;
			num = (short)423632865;
			switch (num2 == num)
			{
			default:
				num = (short)752091136;
				break;
			case true:
				break;
			}
			num = (short)113770496;
			if (num == 0)
			{
			}
			num = (short)242024449;
			if (num == 0)
			{
			}
			this.method_55(int_1, int_2, int_2, null);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0002D048 File Offset: 0x0002B248
		public void method_55(int int_1, int int_2, int int_3, string string_2 = null)
		{
			short num = (short)86704128;
			switch (num)
			{
			}
			GClass5 gclass2;
			int num5;
			for (;;)
			{
				bool flag = false;
				List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
				num = (short)426901505;
				if (num != 0)
				{
				}
				num = (short)1432944645;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (num3 >= this.list_0.Count)
						{
							num = (short)1685323778;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)268501004;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 6:
						num = (short)1687617540;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_411;
					case 4:
						goto IL_34E;
					case 5:
						try
						{
							num = (short)1518338048;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_27E;
								case 1:
									num = (short)1010696197;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									if (!enumerator.MoveNext())
									{
										num = (short)556335105;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_23F;
								case 3:
								{
									GClass5 gclass;
									gclass.String_0 = string_2;
									num = (short)388890632;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									GClass5 gclass;
									gclass.Int32_1 = int_2;
									gclass.Int32_2 = int_3;
									num = (short)1099825161;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
									goto IL_336;
								case 6:
								{
									GClass5 gclass;
									if (gclass.Int32_0 == int_1)
									{
										num = (short)407437316;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_27E;
								}
								case 7:
									goto IL_33B;
								case 8:
									break;
								case 9:
									if (string_2 != null)
									{
										num = (short)1685716995;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								default:
									goto IL_27E;
								}
								flag = true;
								num = (short)530674291;
								short num4 = num;
								num = (short)1178366579;
								switch ((num4 == num) ? 1 : 0)
								{
								case 0:
								case 2:
								{
									IL_23F:
									GClass5 gclass = enumerator.Current;
									num = (short)439549958;
									num2 = (int)((IntPtr)num);
									continue;
								}
								default:
									num = (short)1173618688;
									if (num == 0)
									{
									}
									num = (short)197459975;
									num2 = (int)((IntPtr)num);
									continue;
								}
								IL_27E:
								num = (short)850067458;
								num2 = (int)((IntPtr)num);
							}
							IL_336:
							IL_33B:
							goto IL_3CA;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_34E;
						IL_3CA:
						num = (short)2103771136;
						num = (short)1169621001;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 14:
						num = (short)967770113;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_C6;
					case 9:
						if (!flag)
						{
							num = (short)862126091;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 10:
						gclass2.String_0 = string_2;
						num = (short)192217096;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						gclass2 = new GClass5();
						gclass2.Int32_0 = int_1;
						gclass2.Int32_1 = int_2;
						gclass2.Int32_2 = int_3;
						num = (short)958267405;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.list_0[num3].Int32_0 > int_1)
						{
							num = (short)2042232847;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3++;
						num = (short)2031616007;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (string_2 != null)
						{
							num = (short)1745092618;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C6;
					case 15:
						num5 = num3;
						num = (short)542769158;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_C6:
					num5 = -1;
					num3 = 0;
					num = (short)1559166990;
					num2 = (int)((IntPtr)num);
					continue;
					IL_34E:
					if (num5 >= 0)
					{
						num = (short)843841539;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.list_0.Add(gclass2);
						num = (short)1454374912;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			IL_411:
			this.list_0.Insert(num5, gclass2);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0002D494 File Offset: 0x0002B694
		public void method_56(int int_1, int int_2)
		{
			short num = (short)692584448;
			switch (num)
			{
			}
			GClass5 gclass;
			GClass6 gclass3;
			for (;;)
			{
				DutPortsMapping.Class4 @class = new DutPortsMapping.Class4();
				@class.int_0 = int_2;
				gclass = null;
				List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
				num = (short)576651266;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_269;
					case 1:
						goto IL_27F;
					case 2:
						try
						{
							num = (short)1643511808;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_20E;
								case 2:
								{
									GClass5 gclass2;
									if (gclass2.Int32_0 == int_1)
									{
										num = (short)1217396740;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)244187142;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass5 gclass2 = enumerator.Current;
									num = (short)734003202;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									GClass5 gclass2;
									gclass = gclass2;
									num = (short)932642821;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
									goto IL_210;
								case 6:
								{
									num = (short)389549218;
									short num3 = num;
									num = (short)996543650;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										num = (short)1028194304;
										if (num == 0)
										{
										}
										num = (short)1124139009;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								}
								num = (short)1577910275;
								num2 = (int)((IntPtr)num);
							}
							IL_20E:
							IL_210:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						num = (short)485752836;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						gclass3 = new GClass6();
						gclass3.Int32_0 = @class.int_0;
						this.list_1.Add(gclass3);
						num = (short)2079129601;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (gclass == null)
						{
							num = (short)1424162816;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass3 = this.list_1.Find(new Predicate<GClass6>(@class.method_0));
						num = (short)1213464581;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (gclass3 == null)
						{
							num = (short)1760165889;
							if (num == 0)
							{
							}
							num = (short)1221394432;
							num = (short)1032978435;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27F;
					}
					break;
				}
			}
			IL_269:
			throw new Exception(string.Format("Can NOT map port-{0}.", int_1));
			IL_27F:
			gclass3.GClass5_0 = gclass;
			gclass3.GClass5_1 = null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0002D74C File Offset: 0x0002B94C
		public void method_57(int int_1, int int_2, int int_3)
		{
			short num = (short)1105264640;
			switch (num)
			{
			}
			DutPortsMapping.Class5 @class;
			GClass5 gclass;
			GClass5 gclass2;
			GClass6 gclass4;
			for (;;)
			{
				@class = new DutPortsMapping.Class5();
				@class.int_0 = int_3;
				gclass = null;
				gclass2 = null;
				List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
				num = (short)1367146496;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							num = (short)1746337796;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									GClass5 gclass3;
									if (gclass3.Int32_0 == int_2)
									{
										num = (short)782958605;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_20B;
								}
								case 1:
									if (gclass != null)
									{
										num = (short)400162819;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_294;
								case 2:
									goto IL_27D;
								case 3:
									num = (short)1381171202;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
								{
									num = (short)320470275;
									short num3 = num;
									num = (short)1875377411;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_27D;
									default:
										num = (short)24182784;
										if (num != 0)
										{
											goto IL_294;
										}
										goto IL_294;
									}
									break;
								}
								case 5:
									num = (short)430702598;
									num2 = (int)((IntPtr)num);
									continue;
								case 6:
									goto IL_33A;
								case 7:
									goto IL_20B;
								case 8:
									goto IL_33C;
								case 9:
								{
									GClass5 gclass3;
									gclass = gclass3;
									num = (short)37421067;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 10:
									num = (short)567934984;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
									break;
								case 12:
								{
									GClass5 gclass3;
									if (gclass3.Int32_0 == int_1)
									{
										num = (short)758906889;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 13:
								{
									GClass5 gclass3;
									gclass2 = gclass3;
									num = (short)221839367;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 14:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)473825290;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass5 gclass3 = enumerator.Current;
									num = (short)258277388;
									num2 = (int)((IntPtr)num);
									continue;
								}
								default:
									goto IL_294;
								}
								num = (short)1213267968;
								num2 = (int)((IntPtr)num);
								continue;
								IL_20B:
								num = (short)1559363585;
								num2 = (int)((IntPtr)num);
								continue;
								IL_27D:
								if (gclass2 != null)
								{
									num = (short)1092419589;
									num2 = (int)((IntPtr)num);
									continue;
								}
								IL_294:
								num = (short)1422065678;
								num2 = (int)((IntPtr)num);
							}
							IL_33A:
							IL_33C:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						num = (short)46268421;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_3BF;
					case 2:
						gclass4 = new GClass6();
						gclass4.Int32_0 = @class.int_0;
						this.list_1.Add(gclass4);
						num = (short)733282305;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1053687812;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (gclass2 == null)
						{
							num = (short)492503047;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass4 = this.list_1.Find(new Predicate<GClass6>(@class.method_0));
						num = (short)898957318;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)1935212544;
						if (gclass != null)
						{
							num = (short)1071448067;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_398;
					case 6:
						num = (short)2049835009;
						if (num == 0)
						{
						}
						if (gclass4 == null)
						{
							num = (short)431620098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BF;
					case 7:
						goto IL_398;
					}
					break;
				}
			}
			IL_398:
			throw new Exception(string.Format("Can NOT map differential port-{0} from single-ended ports {1},{2}", @class.int_0, int_1, int_2));
			IL_3BF:
			gclass4.GClass5_0 = gclass;
			gclass4.GClass5_1 = gclass2;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0002DB44 File Offset: 0x0002BD44
		public void method_58()
		{
			short num = (short)1453060873;
			short num2 = num;
			num = (short)1330967305;
			switch (num2 == num)
			{
			default:
				num = (short)1048051713;
				if (num == 0)
				{
				}
				num = (short)1547042816;
				if (num == 0)
				{
				}
				num = (short)132120576;
				this.list_1.Clear();
				return;
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0002DBB8 File Offset: 0x0002BDB8
		public bool method_59()
		{
			short num = (short)1556938752;
			switch (num)
			{
			}
			for (;;)
			{
				int numOfSingleEndedPorts = this.NumOfSingleEndedPorts;
				List<int> list = new List<int>();
				List<GClass5>.Enumerator enumerator = this.list_0.GetEnumerator();
				num = (short)1867513857;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						try
						{
							num = (short)2024407041;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_398;
								case 3:
									num = (short)2078212096;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1094385667;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass5 gclass = enumerator.Current;
									list.Add(gclass.Int32_0);
									num = (short)1472659458;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)301006852;
								num2 = (int)((IntPtr)num);
							}
							IL_398:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						num = (short)1851195399;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (list.Distinct<int>().Count<int>() != numOfSingleEndedPorts)
						{
							goto IL_2D1;
						}
						goto IL_414;
					case 3:
					{
						num = (short)437745021;
						short num3 = num;
						num = (short)501839229;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2D1;
						case 1:
							goto IL_430;
						}
						goto Block_6;
					}
					case 4:
						try
						{
							num = (short)381943809;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_274;
								case 2:
									num = (short)1698955264;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)82771970;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass5 gclass2 = enumerator.Current;
									list.Add(gclass2.Int32_1);
									num = (short)1998716932;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)1248198659;
								num2 = (int)((IntPtr)num);
							}
							IL_274:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						num = (short)35389448;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						try
						{
							num = (short)1232863232;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_1AB;
								case 2:
								{
									List<GClass6>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = (short)1435566084;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass6 gclass3 = enumerator2.Current;
									int item = gclass3.method_0();
									list.Add(item);
									int num4 = gclass3.method_3();
									num = (short)1263468547;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 3:
								{
									int num4;
									if (num4 > 0)
									{
										num = (short)288555014;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 4:
									num = (short)83361793;
									num2 = (int)((IntPtr)num);
									continue;
								case 6:
								{
									int num4;
									list.Add(num4);
									num = (short)519634949;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)742850562;
								num2 = (int)((IntPtr)num);
							}
							IL_1AB:;
						}
						finally
						{
							List<GClass6>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						num = (short)1903034370;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						return false;
					case 7:
						if (list.Distinct<int>().Count<int>() != numOfSingleEndedPorts)
						{
							num = (short)713228294;
							num2 = (int)((IntPtr)num);
							continue;
						}
						list.Clear();
						enumerator = this.list_0.GetEnumerator();
						num = (short)2022178820;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						if (list.Distinct<int>().Count<int>() != numOfSingleEndedPorts)
						{
							num = (short)1497169920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						list.Clear();
						List<GClass6>.Enumerator enumerator2 = this.list_1.GetEnumerator();
						num = (short)741277701;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_2D1:
					num = (short)573898755;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_6:
			num = (short)1633484800;
			goto IL_430;
			IL_414:
			num = (short)1614479361;
			if (num == 0)
			{
			}
			return true;
			IL_430:
			num = (short)883425280;
			if (num == 0)
			{
			}
			return false;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0002E034 File Offset: 0x0002C234
		public bool method_60(string string_2)
		{
			short num = (short)1417936896;
			switch (num)
			{
			}
			for (;;)
			{
				Tuple<string, int, int> tuple = GClass19.smethod_15(GClass19.smethod_11(string_2));
				num = (short)1450967085;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string item;
					switch (num2)
					{
					case 0:
						if (!(item == "CD"))
						{
							num = (short)1589379092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 1:
					{
						GClass6 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)68485175;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<int> list;
						list.Add(gclass.Int32_0);
						num = (short)1097793577;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						List<int> list;
						int item2;
						if (list.Contains(item2))
						{
							num = (short)1038024762;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 3:
					{
						char c = item[0];
						num = (short)382730274;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 9:
					case 50:
						return false;
					case 5:
						num = (short)1351221255;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1245970458;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						List<int> list2;
						int item3;
						if (list2.Contains(item3))
						{
							num = (short)476840000;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 8:
						num = (short)1471545406;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (!string.IsNullOrWhiteSpace(item))
						{
							num = (short)492503097;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1944387600;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)1739915299;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					case 48:
						num = (short)348913677;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						int num3;
						GClass6[] array;
						if (num3 >= array.Length)
						{
							num = (short)753008646;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass6 gclass = array[num3];
						num = (short)847970305;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						return true;
					case 15:
					case 41:
					{
						int num3;
						num3++;
						num = (short)998506544;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						int[] source = this.method_14(true).Select(new Func<GClass5, int>(DutPortsMapping.<>c.<>9.method_2)).ToArray<int>();
						num = (short)1481703448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						int num3;
						if (num3 == 2)
						{
							num = (short)600834051;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 18:
						num = (short)483655684;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)1110835253;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1326186521;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)633536521;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						int num3 = item.Length;
						num = (short)488767505;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						char c;
						if (c != 'D')
						{
							num = (short)516685878;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1234698268;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						int item2;
						int[] source;
						if (source.Contains(item2))
						{
							num = (short)1348010016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 25:
						if (!(item == "CC"))
						{
							num = (short)688324664;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 26:
						if (item != null)
						{
							num = (short)1707802646;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 27:
						if (!(item == "SS"))
						{
							num = (short)18022411;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)364511234;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_15D;
					case 29:
					{
						List<int> list;
						int item2;
						if (list.Contains(item2))
						{
							num = (short)839188518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 30:
						if (!(item == "SC"))
						{
							num = (short)486408229;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_329;
					case 31:
					{
						int item2;
						List<int> list2;
						if (list2.Contains(item2))
						{
							num = (short)389808172;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 32:
						num = (short)1246822447;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						return true;
					case 34:
					{
						char c;
						if (c != 'C')
						{
							num = (short)1796014120;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1254948864;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 35:
						goto IL_92E;
					case 36:
						return true;
					case 37:
						num = (short)1357512731;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						num = (short)1100939303;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
					{
						List<int> list2;
						int item3;
						if (list2.Contains(item3))
						{
							num = (short)1749942286;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 40:
						num = (short)261881856;
						num = (short)560463895;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
					{
						int item2;
						List<int> list2;
						if (list2.Contains(item2))
						{
							num = (short)96993285;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 43:
						if (!(item == "SD"))
						{
							num = (short)623050812;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_329;
					case 44:
						num = (short)1619984447;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						if (tuple == null)
						{
							num = (short)2039218228;
							num2 = (int)((IntPtr)num);
							continue;
						}
						item = tuple.Item1;
						int item2 = tuple.Item2;
						int item3 = tuple.Item3;
						num = (short)628490250;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
						if (!(item == "CS"))
						{
							num = (short)1159594005;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FB;
					case 47:
					{
						int item3;
						int[] source;
						if (source.Contains(item3))
						{
							num = (short)2038169633;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 49:
						return true;
					case 51:
					{
						char c;
						if (c != 'S')
						{
							num = (short)1380319250;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1132920875;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
						return false;
					case 53:
						if (!(item == "DS"))
						{
							num = (short)1967390779;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FB;
					case 54:
						num = (short)496173107;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
					{
						GClass6 gclass;
						List<int> list2;
						list2.Add(gclass.Int32_0);
						num = (short)1073872911;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
						num = (short)714473518;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						num = (short)65239276;
						short num4 = num;
						num = (short)389708012;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_15D;
						default:
						{
							num = (short)1362165760;
							if (num == 0)
							{
							}
							GClass6[] array2 = this.method_29(true, false);
							List<int> list2 = new List<int>();
							List<int> list = new List<int>();
							GClass6[] array = array2;
							int num3 = 0;
							num = (short)622329868;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 58:
						num = (short)720175165;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						num = (short)1349779506;
						num2 = (int)((IntPtr)num);
						continue;
					case 60:
						num = (short)1702363166;
						num2 = (int)((IntPtr)num);
						continue;
					case 61:
					{
						List<int> list;
						int item3;
						if (list.Contains(item3))
						{
							num = (short)94109745;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 62:
						if (!(item == "DC"))
						{
							num = (short)284622867;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 63:
					{
						List<int> list;
						int item3;
						if (list.Contains(item3))
						{
							num = (short)1555496996;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					case 64:
						return true;
					}
					break;
					IL_69:
					num = (short)1872232490;
					num2 = (int)((IntPtr)num);
					continue;
					IL_15D:
					if (!(item == "DD"))
					{
						num = (short)2002714632;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_69;
					IL_1FB:
					num = (short)2088960031;
					num2 = (int)((IntPtr)num);
					continue;
					IL_329:
					num = (short)644874269;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
			IL_92E:
			num = (short)1928986625;
			if (num != 0)
			{
				return false;
			}
			return false;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0002E98C File Offset: 0x0002CB8C
		public string method_61()
		{
			short num = (short)1469430323;
			short num2 = num;
			num = (short)1165015603;
			switch (num2 == num)
			{
			default:
				num = (short)1056309248;
				if (num == 0)
				{
				}
				num = (short)1861156865;
				if (num == 0)
				{
				}
				num = (short)1922433024;
				return string.Format("$DUT_CFG_DESC: {0}", this.method_51());
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0002EA08 File Offset: 0x0002CC08
		public string method_62()
		{
			short num = (short)283790859;
			short num2 = num;
			num = (short)129912331;
			switch (num2 == num)
			{
			default:
				num = (short)425263105;
				if (num == 0)
				{
				}
				num = (short)575340544;
				if (num == 0)
				{
				}
				num = (short)912064512;
				return string.Format("$NUMBER_PORTS: {0}", this.NumOfSingleEndedPorts);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0002EA88 File Offset: 0x0002CC88
		public string method_63()
		{
			short num = (short)322663445;
			short num2 = num;
			num = (short)790524949;
			switch (num2 == num)
			{
			default:
				num = (short)1702363137;
				if (num == 0)
				{
				}
				num = (short)600965120;
				if (num == 0)
				{
				}
				num = (short)1338572800;
				return string.Format("$DIFF_PORT_MAP: {0}", this.method_53());
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0002EB04 File Offset: 0x0002CD04
		public string method_64()
		{
			short num = (short)939820857;
			short num2 = num;
			num = (short)624441;
			switch (num2 == num)
			{
			default:
				num = (short)1226440705;
				if (num == 0)
				{
				}
				num = (short)661127168;
				if (num == 0)
				{
				}
				num = (short)348913664;
				return string.Format("$PORT_MAP: {0}", this.method_52());
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0002EB80 File Offset: 0x0002CD80
		public bool IsSingleEndedPorts13OnLeft24OnRight
		{
			get
			{
				short num = (short)943718401;
				if (num == 0)
				{
				}
				num = (short)163774464;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return false;
					case 2:
						if (this.method_20(3) != 3)
						{
							num = (short)2131034113;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)300285955;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.method_20(4) != 4)
						{
							num = (short)1111752712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 4:
					{
						if (this.method_20(1) != 1)
						{
							num = (short)1992556553;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)353632256;
						num = (short)369707819;
						short num3 = num;
						num = (short)1791249195;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							num = (short)1329004544;
							if (num == 0)
							{
							}
							num = (short)970588167;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						return false;
					case 6:
						return false;
					case 7:
						if (this.method_20(2) != 2)
						{
							num = (short)1062731781;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1301086210;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						return false;
					case 9:
						return false;
					}
					if (this.NumOfSingleEndedPorts != 4)
					{
						num = (short)1893793798;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)598278148;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0002ED20 File Offset: 0x0002CF20
		public bool IsOnly1DifferentialPort
		{
			get
			{
				short num = (short)1497169920;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_111;
					case 1:
						return true;
					case 2:
						num = (short)1532035079;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						break;
					case 4:
						num = (short)421986305;
						if (num == 0)
						{
						}
						num = (short)619905029;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						if (this.method_20(1) <= 0)
						{
							return false;
						}
						num = (short)2053781955;
						short num3 = num;
						num = (short)1353136579;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)2118057984;
							if (num == 0)
							{
							}
							num = (short)1954021379;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (this.method_20(2) <= 0)
						{
							num = (short)22544386;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 7:
						if (this.method_20(3) > 0)
						{
							num = (short)914030593;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					default:
						goto IL_111;
					}
					num = (short)1006960640;
					num = (short)1988886534;
					num2 = (int)((IntPtr)num);
					continue;
					IL_111:
					if (this.NumOfSingleEndedPorts != 2)
					{
						return false;
					}
					num = (short)1271332868;
					num2 = (int)((IntPtr)num);
				}
				return true;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0002EE84 File Offset: 0x0002D084
		public bool IsOnly2SingleEndedPorts
		{
			get
			{
				short num = (short)370737152;
				num = (short)1483258597;
				short num2 = num;
				num = (short)9091813;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2133458944;
					if (num == 0)
					{
					}
					if (this.NumOfSingleEndedPorts != 2)
					{
						num = (short)896401409;
						if (num == 0)
						{
						}
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0002EEFC File Offset: 0x0002D0FC
		public void method_65(BinaryWriter binaryWriter_0)
		{
			short num = (short)2004025344;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = 3;
				binaryWriter_0.Write(3);
				num = (short)1766391827;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					GClass6 gclass;
					switch (num3)
					{
					case 0:
					case 3:
						num = (short)9109513;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
					{
						int num4;
						int count;
						if (num4 >= count)
						{
							num = (short)1684013081;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_1[num4].method_7(binaryWriter_0);
						num4++;
						num = (short)1172570124;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						int num5;
						int count2;
						if (num5 >= count2)
						{
							num = (short)1071120413;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_0[num5].method_1(binaryWriter_0);
						num5++;
						num = (short)1328021532;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					case 13:
						num = (short)1424031771;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						return;
					case 7:
						flag = false;
						num = (short)49545238;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						flag = true;
						num = (short)792592398;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						int num6;
						int count3;
						if (num6 >= count3)
						{
							num = (short)1055391750;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_1[num6].method_7(binaryWriter_0);
						num6++;
						num = (short)1616248835;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					case 28:
						num = (short)268304388;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						int num7;
						int count4;
						if (num7 >= count4)
						{
							num = (short)1108606977;
							if (num == 0)
							{
							}
							num = (short)271712263;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_1[num7].method_7(binaryWriter_0);
						num7++;
						num = (short)163643416;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					case 16:
						num = (short)780795906;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_18B;
					case 15:
						if (flag)
						{
							num = (short)220987423;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 17:
					{
						int num8;
						int count5;
						if (num8 >= count5)
						{
							num = (short)1564868628;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_0[num8].method_1(binaryWriter_0);
						num8++;
						num = (short)1036976158;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					case 24:
						num = (short)46006283;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						switch (num2)
						{
						case 1:
						{
							int count6 = this.list_0.Count;
							binaryWriter_0.Write(count6);
							int num9 = 0;
							num = (short)1313800205;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							gclass = null;
							int count5 = this.list_0.Count;
							binaryWriter_0.Write(count5);
							int num8 = 0;
							num = (short)1769537559;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							int count2 = this.list_0.Count;
							binaryWriter_0.Write(count2);
							int num5 = 0;
							num = (short)508493824;
							num = (short)837943306;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1938358273;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 20:
					{
						int count4 = this.list_1.Count;
						binaryWriter_0.Write(count4);
						int num7 = 0;
						num = (short)1132134418;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						return;
					case 22:
						if (gclass != null)
						{
							num = (short)385482760;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18B;
					case 23:
					case 30:
						num = (short)1802371089;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
						return;
					case 26:
					{
						int count3 = this.list_1.Count;
						binaryWriter_0.Write(count3);
						int num6 = 0;
						num = (short)1988427776;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						int count6;
						int num9;
						if (num9 >= count6)
						{
							num = (short)1961689114;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1815593558;
						short num10 = num;
						num = (short)983024214;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)1202061312;
							if (num == 0)
							{
							}
							this.list_0[num9].method_1(binaryWriter_0);
							num9++;
							num = (short)1762656261;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 29:
					{
						int count = this.list_1.Count;
						binaryWriter_0.Write(count);
						int num4 = 0;
						num = (short)648085520;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 31:
						goto IL_21;
					}
					break;
					IL_21:
					gclass.method_7(binaryWriter_0);
					num = (short)173932565;
					num3 = (int)((IntPtr)num);
					continue;
					IL_18B:
					binaryWriter_0.Write(flag);
					num = (short)132055055;
					num3 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0002F464 File Offset: 0x0002D664
		public static DutPortsMapping smethod_8(BinaryReader binaryReader_0)
		{
			short num = (short)933036032;
			switch (num)
			{
			}
			DutPortsMapping dutPortsMapping3;
			for (;;)
			{
				int num2 = binaryReader_0.ReadInt32();
				num = (short)1986920477;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					int num6;
					int num14;
					switch (num3)
					{
					case 0:
					case 28:
						num = (short)2072182805;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_4AF;
					case 2:
					{
						if (num4 > 0)
						{
							num = (short)1682767884;
							num3 = (int)((IntPtr)num);
							continue;
						}
						DutPortsMapping dutPortsMapping;
						return dutPortsMapping;
					}
					case 3:
					{
						DutPortsMapping dutPortsMapping2;
						dutPortsMapping2.list_1.Clear();
						int num5 = 0;
						num = (short)1255014400;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 5:
						num = (short)118226985;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (num6 > 0)
						{
							num = (short)95485955;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2EE;
					case 7:
					{
						dutPortsMapping3.list_1.Clear();
						int num7 = 0;
						num = (short)1169424424;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						int num8;
						if (num8 > 0)
						{
							num = (short)750321703;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_475;
					}
					case 9:
					{
						DutPortsMapping dutPortsMapping2;
						dutPortsMapping2.list_0.Clear();
						int num9 = 0;
						num = (short)1924530196;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						int num10;
						if (num10 > 0)
						{
							num = (short)2005205022;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CF;
					}
					case 11:
					case 31:
						num = (short)1988493346;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						DutPortsMapping dutPortsMapping;
						dutPortsMapping.list_1.Clear();
						int num11 = 0;
						num = (short)1785462788;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						int num12;
						if (num12 > 0)
						{
							num = (short)1458044937;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4AF;
					}
					case 14:
						goto IL_475;
					case 15:
					{
						int num10;
						int num13;
						if (num13 >= num10)
						{
							num = (short)1490747417;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 item = GClass5.smethod_0(binaryReader_0);
						dutPortsMapping3.list_0.Add(item);
						num13++;
						num = (short)1401356321;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						int num7;
						if (num7 >= num14)
						{
							num = (short)571015187;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass6 item2 = GClass6.smethod_0(binaryReader_0);
						dutPortsMapping3.list_1.Add(item2);
						num7++;
						num = (short)650969114;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						num = (short)170000407;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						goto IL_39F;
					case 19:
						return dutPortsMapping3;
					case 20:
					{
						num = (short)1216707043;
						short num15 = num;
						num = (short)1229421027;
						switch ((num15 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_39F;
						default:
							num = (short)1779105792;
							if (num != 0)
							{
								goto IL_2B8;
							}
							goto IL_2B8;
						}
						break;
					}
					case 21:
					{
						int num5;
						if (num5 >= num6)
						{
							num = (short)2066743320;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass6 item3 = GClass6.smethod_0(binaryReader_0);
						DutPortsMapping dutPortsMapping2;
						dutPortsMapping2.list_1.Add(item3);
						num5++;
						num = (short)1479737372;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 22:
					{
						DutPortsMapping dutPortsMapping2;
						return dutPortsMapping2;
					}
					case 23:
						goto IL_6B5;
					case 24:
						goto IL_2EE;
					case 25:
						goto IL_2CF;
					case 26:
					case 40:
						num = (short)1139933200;
						num3 = (int)((IntPtr)num);
						continue;
					case 27:
						goto IL_2B8;
					case 29:
						switch (num2)
						{
						case 1:
						{
							dutPortsMapping3 = new DutPortsMapping();
							int num10 = binaryReader_0.ReadInt32();
							num = (short)542113802;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						{
							DutPortsMapping dutPortsMapping2 = new DutPortsMapping();
							int num12 = binaryReader_0.ReadInt32();
							num = (short)1713504269;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							DutPortsMapping dutPortsMapping = new DutPortsMapping();
							int num8 = binaryReader_0.ReadInt32();
							num = (short)2146500616;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1807941649;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 30:
					{
						dutPortsMapping3.list_0.Clear();
						int num13 = 0;
						num = (short)1493696548;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 32:
					{
						num = (short)650706944;
						int num9;
						int num12;
						if (num9 >= num12)
						{
							num = (short)906887169;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 item4 = GClass5.smethod_0(binaryReader_0);
						DutPortsMapping dutPortsMapping2;
						dutPortsMapping2.list_0.Add(item4);
						num9++;
						num = (short)1642004507;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 33:
					case 36:
						num = (short)1375535119;
						num3 = (int)((IntPtr)num);
						continue;
					case 34:
					{
						int num8;
						int num16;
						if (num16 >= num8)
						{
							num = (short)976158734;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass5 item5 = GClass5.smethod_0(binaryReader_0);
						DutPortsMapping dutPortsMapping;
						dutPortsMapping.list_0.Add(item5);
						num16++;
						num = (short)372965387;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 35:
					{
						if (binaryReader_0.ReadBoolean())
						{
							num = (short)79036454;
							num3 = (int)((IntPtr)num);
							continue;
						}
						DutPortsMapping dutPortsMapping2;
						return dutPortsMapping2;
					}
					case 37:
					{
						DutPortsMapping dutPortsMapping;
						return dutPortsMapping;
					}
					case 38:
					{
						num = (short)1061355521;
						if (num == 0)
						{
						}
						GClass6 item6 = GClass6.smethod_0(binaryReader_0);
						DutPortsMapping dutPortsMapping2;
						dutPortsMapping2.list_1.Add(item6);
						num = (short)1164378134;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 39:
					{
						DutPortsMapping dutPortsMapping;
						dutPortsMapping.list_0.Clear();
						int num16 = 0;
						num = (short)749535263;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 41:
					{
						int num11;
						if (num11 >= num4)
						{
							num = (short)227868709;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass6 item7 = GClass6.smethod_0(binaryReader_0);
						DutPortsMapping dutPortsMapping;
						dutPortsMapping.list_1.Add(item7);
						num11++;
						num = (short)2025390085;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_2B8:
					num = (short)1166278688;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2CF:
					num14 = binaryReader_0.ReadInt32();
					num = (short)1982988306;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2EE:
					num = (short)631242787;
					num3 = (int)((IntPtr)num);
					continue;
					IL_39F:
					if (num14 > 0)
					{
						num = (short)1348272135;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return dutPortsMapping3;
					IL_475:
					num4 = binaryReader_0.ReadInt32();
					num = (short)897384450;
					num3 = (int)((IntPtr)num);
					continue;
					IL_4AF:
					num6 = binaryReader_0.ReadInt32();
					num = (short)370343942;
					num3 = (int)((IntPtr)num);
				}
			}
			return dutPortsMapping3;
			IL_6B5:
			return null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0002FB2C File Offset: 0x0002DD2C
		public static DutPortsMapping smethod_9(string string_2)
		{
			short num = (short)1191575552;
			switch (num)
			{
			default:
			{
				num = (short)451608576;
				int num2 = (int)((IntPtr)num);
				string text;
				string text2;
				string string_3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_6FF;
					case 1:
						goto IL_785;
					case 2:
						num = (short)1849688070;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)1529544706;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						if (!string.IsNullOrWhiteSpace(text2))
						{
							num = (short)1840906250;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_796;
					case 5:
						goto IL_787;
					case 6:
						if (text.Replace("0|UC|", "") == string.Empty)
						{
							num = (short)1745551367;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
					{
						int int_;
						text = new DutPortsMapping(int_).method_53();
						num = (short)1619918857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						try
						{
							for (;;)
							{
								StreamReader streamReader;
								string text3 = streamReader.ReadLine();
								num = (short)1261502487;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num = (short)1479868432;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
									case 17:
									case 23:
										num = (short)1983905803;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
									{
										string[] array;
										text2 = array[1].Trim();
										num = (short)818413594;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 3:
										num = (short)1116078104;
										num2 = (int)((IntPtr)num);
										continue;
									case 4:
									{
										string text4;
										if (text4.Contains("$NUMBER_PORTS:"))
										{
											num = (short)1176829961;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_218;
									}
									case 5:
									{
										string[] array2;
										int int_ = int.Parse(array2[1].Trim());
										num = (short)832372754;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 6:
										num = (short)947519523;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
									{
										string[] array;
										if (array != null)
										{
											num = (short)786956288;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1B1;
									}
									case 8:
										goto IL_104;
									case 9:
									{
										string[] array2 = text3.Split(new char[]
										{
											':'
										}, StringSplitOptions.RemoveEmptyEntries);
										num = (short)1183055899;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 10:
									{
										string[] array3;
										string_3 = array3[1].Trim();
										num = (short)715063325;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 11:
										if (text3 == null)
										{
											num = (short)277610509;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text3.Trim();
										num = (short)25034771;
										num2 = (int)((IntPtr)num);
										continue;
									case 12:
									{
										string text4;
										if (text4.Contains("$DUT_CFG_DESC:"))
										{
											num = (short)729350176;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1C8;
									}
									case 13:
										num = (short)356515871;
										num2 = (int)((IntPtr)num);
										continue;
									case 14:
									{
										string[] array3;
										if (array3 != null)
										{
											num = (short)1000603682;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1C8;
									}
									case 15:
										text3 = streamReader.ReadLine();
										num = (short)1396113409;
										num2 = (int)((IntPtr)num);
										continue;
									case 16:
									{
										string[] array;
										if (array.Length == 2)
										{
											num = (short)1067057154;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1B1;
									}
									case 18:
										goto IL_218;
									case 19:
									{
										if (!text3.StartsWith("!"))
										{
											num = (short)2082078735;
											num2 = (int)((IntPtr)num);
											continue;
										}
										string text4 = text3.ToUpper();
										num = (short)1915748364;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 20:
									{
										string[] array3;
										if (array3.Length == 2)
										{
											num = (short)386072586;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1C8;
									}
									case 21:
									{
										string[] array = text3.Split(new char[]
										{
											':'
										}, StringSplitOptions.RemoveEmptyEntries);
										num = (short)1853095943;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 22:
									{
										string[] array4;
										text = array4[1].Trim();
										num = (short)876937224;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 24:
									{
										string[] array2;
										if (array2.Length == 2)
										{
											num = (short)58064901;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_218;
									}
									case 25:
									{
										string[] array4 = text3.Split(new char[]
										{
											':'
										}, StringSplitOptions.RemoveEmptyEntries);
										num = (short)115474460;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 26:
										goto IL_1B1;
									case 27:
									{
										string[] array2;
										if (array2 != null)
										{
											num = (short)38797315;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_218;
									}
									case 28:
									{
										string[] array4;
										if (array4 != null)
										{
											num = (short)2122383366;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_104;
									}
									case 29:
										goto IL_1C8;
									case 30:
									{
										string text4;
										if (text4.Contains("$PORT_MAP:"))
										{
											num = (short)320536597;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1B1;
									}
									case 31:
										goto IL_5E0;
									case 32:
									{
										string[] array3 = text3.Split(new char[]
										{
											':'
										}, StringSplitOptions.RemoveEmptyEntries);
										num = (short)531300366;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 33:
									{
										string text4;
										if (text4.Contains("$DIFF_PORT_MAP:"))
										{
											num = (short)1662648345;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_104;
									}
									case 34:
										num = (short)1277493268;
										num2 = (int)((IntPtr)num);
										continue;
									case 35:
									{
										string[] array4;
										if (array4.Length == 2)
										{
											num = (short)1312423958;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_104;
									}
									}
									break;
									IL_104:
									text3 = streamReader.ReadLine();
									num = (short)28180497;
									num2 = (int)((IntPtr)num);
									continue;
									IL_1B1:
									num = (short)78381089;
									num2 = (int)((IntPtr)num);
									continue;
									IL_1C8:
									num = (short)1745354756;
									num2 = (int)((IntPtr)num);
									continue;
									IL_218:
									num = (short)117899294;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_5E0:;
						}
						finally
						{
							num = (short)1418985473;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								StreamReader streamReader;
								switch (num2)
								{
								case 0:
									goto IL_63C;
								case 2:
									((IDisposable)streamReader).Dispose();
									num = (short)700514304;
									num2 = (int)((IntPtr)num);
									continue;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)2025979906;
								num2 = (int)((IntPtr)num);
							}
							IL_63C:;
						}
						num = (short)748027907;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						num = (short)643823834;
						short num3 = num;
						num = (short)2023749850;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_787;
						default:
							num = (short)1950220288;
							num = (short)1661206528;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 10:
						num = (short)1408434177;
						if (num == 0)
						{
						}
						num = (short)748421131;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)461635589;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_796;
					default:
						goto IL_6FF;
					}
					num = (short)2041774084;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6FF:
					if (!File.Exists(string_2))
					{
						num = (short)1627586561;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						string_3 = string.Empty;
						int int_ = 0;
						text2 = string.Empty;
						text = string.Empty;
						StreamReader streamReader = new StreamReader(string_2);
						num = (short)2091646984;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_785:
				return null;
				IL_787:
				DutPortsMapping dutPortsMapping = DutPortsMapping.smethod_1(text2, text);
				dutPortsMapping.method_50(string_3);
				return dutPortsMapping;
				IL_796:
				return null;
			}
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000302EC File Offset: 0x0002E4EC
		// Note: this type is marked as 'beforefieldinit'.
		static DutPortsMapping()
		{
			short num = (short)204996608;
			num = (short)1483094995;
			short num2 = num;
			num = (short)1066613715;
			switch (num2 == num)
			{
			default:
				num = (short)1055195137;
				if (num == 0)
				{
				}
				num = (short)1546780672;
				if (num == 0)
				{
				}
				DutPortsMapping.int_0 = 64;
				return;
			}
		}

		// Token: 0x04000098 RID: 152
		public static readonly int int_0;

		// Token: 0x04000099 RID: 153
		private bool bool_0;

		// Token: 0x0400009A RID: 154
		private readonly List<GClass5> list_0 = new List<GClass5>();

		// Token: 0x0400009B RID: 155
		private readonly List<GClass6> list_1 = new List<GClass6>();

		// Token: 0x0400009C RID: 156
		private string string_0 = string.Empty;

		// Token: 0x0400009D RID: 157
		[NonSerialized]
		string string_1 = 32;

		// Token: 0x02000025 RID: 37
		[CompilerGenerated]
		private sealed class Class1
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x00030524 File Offset: 0x0002E724
			internal bool method_0(GClass5 gclass5_0)
			{
				short num = (short)1243348992;
				num = (short)1821966337;
				if (num == 0)
				{
				}
				num = (short)2018783508;
				short num2 = num;
				num = (short)1527787796;
				switch (num2 == num)
				{
				default:
					num = (short)831324160;
					if (num == 0)
					{
					}
					return gclass5_0.Int32_0 == this.int_0;
				}
			}

			// Token: 0x040000A3 RID: 163
			public int int_0;

			// Token: 0x040000A4 RID: 164
			[NonSerialized]
			string string_0 = 32;
		}

		// Token: 0x02000026 RID: 38
		[CompilerGenerated]
		private sealed class Class2
		{
			// Token: 0x060001F3 RID: 499 RVA: 0x0003059C File Offset: 0x0002E79C
			internal bool method_0(GClass6 gclass6_0)
			{
				short num = (short)2029387776;
				num = (short)636171407;
				short num2 = num;
				num = (short)1829909647;
				switch (num2 == num)
				{
				default:
					num = (short)1123155968;
					if (num == 0)
					{
					}
					num = (short)2036924417;
					if (num == 0)
					{
					}
					return gclass6_0.Int32_0 == this.int_0;
				}
			}

			// Token: 0x040000A5 RID: 165
			public int int_0;

			// Token: 0x040000A6 RID: 166
			[NonSerialized]
			string string_0 = 32;
		}

		// Token: 0x02000027 RID: 39
		[CompilerGenerated]
		private sealed class Class3
		{
			// Token: 0x060001F5 RID: 501 RVA: 0x00030614 File Offset: 0x0002E814
			internal bool method_0(GClass6 gclass6_0)
			{
				short num = (short)1966669824;
				num = (short)1113339334;
				short num2 = num;
				num = (short)2072786374;
				switch (num2 == num)
				{
				default:
					num = (short)1795293185;
					if (num == 0)
					{
					}
					num = (short)1353777152;
					if (num == 0)
					{
					}
					return gclass6_0.Int32_0 == this.int_0;
				}
			}

			// Token: 0x040000A7 RID: 167
			public int int_0;

			// Token: 0x040000A8 RID: 168
			[NonSerialized]
			string string_0 = 32;
		}

		// Token: 0x02000028 RID: 40
		[CompilerGenerated]
		private sealed class Class4
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x0003068C File Offset: 0x0002E88C
			internal bool method_0(GClass6 gclass6_0)
			{
				short num = (short)2028666880;
				num = (short)1385653332;
				short num2 = num;
				num = (short)446850132;
				switch (num2 == num)
				{
				default:
					num = (short)951648256;
					if (num == 0)
					{
					}
					num = (short)1625948161;
					if (num == 0)
					{
					}
					return gclass6_0.Int32_0 == this.int_0;
				}
			}

			// Token: 0x040000A9 RID: 169
			public int int_0;

			// Token: 0x040000AA RID: 170
			[NonSerialized]
			string string_0 = 32;
		}

		// Token: 0x02000029 RID: 41
		[CompilerGenerated]
		private sealed class Class5
		{
			// Token: 0x060001F9 RID: 505 RVA: 0x00030704 File Offset: 0x0002E904
			internal bool method_0(GClass6 gclass6_0)
			{
				short num = (short)1277034496;
				num = (short)683436128;
				short num2 = num;
				num = (short)1422813280;
				switch (num2 == num)
				{
				default:
					num = (short)565641217;
					if (num == 0)
					{
					}
					num = (short)340656128;
					if (num == 0)
					{
					}
					return gclass6_0.Int32_0 == this.int_0;
				}
			}

			// Token: 0x040000AB RID: 171
			public int int_0;

			// Token: 0x040000AC RID: 172
			[NonSerialized]
			string string_0 = 32;
		}
	}
}
