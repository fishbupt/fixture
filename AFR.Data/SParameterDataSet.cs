using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace AFR.Data
{
	// Token: 0x02000032 RID: 50
	public class SParameterDataSet
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0003077C File Offset: 0x0002E97C
		public static SParameterDataSet smethod_0(string string_1, bool bool_3 = false, bool bool_4 = false, bool bool_5 = false)
		{
			short num;
			SParameterDataSet result;
			try
			{
				num = (short)1862008832;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (GClass7.smethod_5(string_1))
						{
							num = (short)126222340;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)15663106;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (GClass7.smethod_3(string_1))
						{
							num = (short)1550319625;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1428684808;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_12B;
					case 4:
						result = GClass21.smethod_0(string_1, bool_4, bool_5);
						num = (short)1817051139;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						result = GClass11.smethod_0(string_1, bool_5);
						num = (short)1853423622;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_12D;
					case 7:
						goto IL_12F;
					case 8:
						goto IL_131;
					case 9:
						result = GClass23.smethod_0(string_1, bool_3, bool_4, bool_5);
						num = (short)398786567;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (GClass7.smethod_8(string_1))
					{
						num = (short)819789829;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)971374593;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_12B:
				IL_12D:
				IL_12F:
				goto IL_18B;
				IL_131:;
			}
			catch
			{
			}
			num = (short)768480170;
			short num3 = num;
			num = (short)1919751082;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_18B:
				num = (short)1745158144;
				return result;
			default:
				num = (short)1547894785;
				if (num == 0)
				{
				}
				num = (short)1977483264;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000022B8 File Offset: 0x000004B8
		public SParameterDataSet()
		{
			this.list_1 = new List<GClass18>();
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0003093C File Offset: 0x0002EB3C
		public SParameterDataSet method_0()
		{
			short num = (short)1388707841;
			if (num == 0)
			{
			}
			num = (short)489980963;
			short num2 = num;
			num = (short)2048820259;
			switch (num2 == num)
			{
			default:
				num = (short)1267990528;
				break;
			case true:
				break;
			}
			num = (short)1932656640;
			if (num == 0)
			{
			}
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.method_1(this);
			return sparameterDataSet;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000309B4 File Offset: 0x0002EBB4
		public void method_1(SParameterDataSet sparameterDataSet_0)
		{
			short num = (short)700383232;
			switch (num)
			{
			default:
			{
				num = (short)1597177862;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						if (sparameterDataSet_0.dutPortsMapping_0 != null)
						{
							num = (short)160563209;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A6;
					case 1:
						if (sparameterDataSet_0.list_0 != null)
						{
							num = (short)2039742464;
							num = (short)1285750795;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D0;
					case 2:
					case 16:
						num = (short)1997537300;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 21:
						num = (short)1649213450;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (sparameterDataSet_0.list_1 != null)
						{
							num = (short)7274515;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 5:
						return;
					case 6:
						goto IL_2F3;
					case 7:
						goto IL_2D0;
					case 8:
						return;
					case 9:
						this.dutPortsMapping_0 = sparameterDataSet_0.dutPortsMapping_0.method_46();
						num = (short)1535639566;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num = (short)675676165;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = sparameterDataSet_0.list_1[num3].method_0();
						gclass.SParameterDataSet_0 = this;
						this.list_1.Add(gclass);
						num3++;
						num = (short)1746534403;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						int count2 = sparameterDataSet_0.list_0.Count;
						this.list_0 = new List<double>(count2);
						int num4 = 0;
						num = (short)75038722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_F4;
					case 13:
						if (num5 >= num6)
						{
							num = (short)2006712342;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.gclass16_0[num5] = sparameterDataSet_0.gclass16_0[num5].method_0();
						num5++;
						num = (short)1108148239;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_1A6;
					case 15:
					case 18:
						num = (short)101974029;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (sparameterDataSet_0.gclass16_0 != null)
						{
							num = (short)209911820;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 19:
					{
						int count = sparameterDataSet_0.list_1.Count;
						this.list_1 = new List<GClass18>(count);
						int num3 = 0;
						num = (short)965804053;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						int count2;
						int num4;
						if (num4 >= count2)
						{
							num = (short)1644560391;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)238240672;
						short num7 = num;
						num = (short)2085241760;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F4;
						default:
						{
							num = (short)1276248064;
							if (num == 0)
							{
							}
							double item = sparameterDataSet_0.list_0[num4];
							this.list_0.Add(item);
							num4++;
							num = (short)229703696;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 22:
						break;
					default:
						goto IL_2F3;
					}
					num = (short)1606877185;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F4:
					num6 = sparameterDataSet_0.gclass16_0.Length;
					this.gclass16_0 = new GClass16[num6];
					num5 = 0;
					num = (short)225706002;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A6:
					this.double_0 = sparameterDataSet_0.double_0;
					num = (short)1617100817;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D0:
					this.bool_0 = sparameterDataSet_0.bool_0;
					num = (short)623509508;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F3:
					if (this == sparameterDataSet_0)
					{
						num = (short)522256392;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1854013441;
						if (num == 0)
						{
						}
						num = (short)1095630848;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00030DC4 File Offset: 0x0002EFC4
		public void method_2(GClass20 gclass20_0)
		{
			short num = (short)1175257088;
			switch (num)
			{
			}
			for (;;)
			{
				SParameterDataSet sparameterDataSet = gclass20_0.method_0();
				num = (short)2101280783;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)683999232;
					int num5;
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num = (short)454361141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double item = sparameterDataSet.list_0[num3];
						this.list_0.Add(item);
						num3++;
						num = (short)608370692;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						this.double_0 = sparameterDataSet.double_0;
						num = (short)2033385477;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1066795033;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_446;
					case 4:
					case 12:
						num = (short)1978793984;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (sparameterDataSet.gclass16_0 != null)
						{
							num = (short)176947234;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_362;
					case 6:
					{
						int count2 = sparameterDataSet.list_1.Count;
						num = (short)1791950861;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						return;
					case 8:
					{
						int count2;
						this.list_1 = new List<GClass18>(count2);
						num = (short)364838930;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						return;
					case 10:
						num = (short)1087635502;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_362;
					case 13:
						if (this.list_1 == null)
						{
							num = (short)677249032;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_559;
					case 14:
					case 19:
						num = (short)1680408621;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (this == sparameterDataSet)
						{
							goto IL_573;
						}
						num = (short)1444151338;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (sparameterDataSet.list_1 != null)
						{
							num = (short)47906818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 17:
						num = (short)1651769393;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						num = (short)516666682;
						short num4 = num;
						num = (short)1941615930;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_573;
						default:
							num = (short)513081344;
							if (num == 0)
							{
								goto IL_559;
							}
							goto IL_559;
						}
						break;
					}
					case 20:
						if (this.gclass16_0.Length != num5)
						{
							num = (short)1544421379;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A7;
					case 21:
						goto IL_1A4;
					case 22:
					case 32:
						num6++;
						num = (short)2039742483;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (sparameterDataSet.dutPortsMapping_0 != this.dutPortsMapping_0)
						{
							num = (short)602275869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A4;
					case 24:
						return;
					case 25:
						if (sparameterDataSet.list_1 != this.list_1)
						{
							num = (short)1507524614;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 26:
					case 35:
						num = (short)2113863728;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (gclass20_0.method_8())
						{
							num = (short)1312686117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 28:
						if (this.gclass16_0 != null)
						{
							num = (short)1625358383;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_446;
					case 29:
						this.dutPortsMapping_0 = sparameterDataSet.dutPortsMapping_0.method_46();
						num = (short)1041235989;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						goto IL_FB;
					case 31:
						if (gclass20_0.method_4())
						{
							num = (short)1943142401;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_362;
					case 33:
						goto IL_3A7;
					case 34:
						num = (short)2061369380;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						if (sparameterDataSet.gclass16_0 != this.gclass16_0)
						{
							num = (short)1758724137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_362;
					case 37:
						num = (short)1440874512;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
					{
						GClass18 gclass;
						GClass18 gclass2;
						gclass.method_5(gclass2.method_6());
						num = (short)832176150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 39:
						if (sparameterDataSet.list_0 != this.list_0)
						{
							num = (short)186908723;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FB;
					case 40:
						if (gclass20_0.method_2())
						{
							num = (short)1043202058;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A4;
					case 41:
						num5 = sparameterDataSet.gclass16_0.Length;
						num = (short)299958300;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						if (sparameterDataSet == null)
						{
							num = (short)79167497;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)302383144;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						num = (short)446693399;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						if (gclass20_0.method_6())
						{
							num = (short)2140667921;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FB;
					case 45:
					{
						int count2;
						if (num6 >= count2)
						{
							num = (short)242614296;
							num2 = (int)((IntPtr)num);
							continue;
						}
						SParameterDataSet.Class8 @class = new SParameterDataSet.Class8();
						GClass18 gclass2 = sparameterDataSet.list_1[num6];
						@class.string_0 = gclass2.String_0;
						GClass18 gclass = this.list_1.Find(new Predicate<GClass18>(@class.method_0));
						num = (short)356450356;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
						if (sparameterDataSet.dutPortsMapping_0 != null)
						{
							num = (short)2079785003;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A4;
					case 47:
						num = (short)124518420;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						num = (short)742916097;
						if (num == 0)
						{
						}
						if (num7 >= num5)
						{
							num = (short)1627193355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.gclass16_0[num7] = sparameterDataSet.gclass16_0[num7].method_0();
						num7++;
						num = (short)2040725530;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						if (sparameterDataSet.list_0 != null)
						{
							num = (short)1964703794;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FB;
					case 50:
						num = (short)1220935719;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
					{
						int count = sparameterDataSet.list_0.Count;
						this.list_0 = new List<double>(count);
						int num3 = 0;
						num = (short)627507212;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
					{
						GClass18 gclass;
						if (gclass != null)
						{
							num = (short)1182662694;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass2;
						gclass2.method_0();
						gclass2.SParameterDataSet_0 = this;
						this.list_1.Add(gclass2);
						num = (short)692715552;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
						this.bool_0 = sparameterDataSet.bool_0;
						num = (short)1446707230;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_FB:
					num = (short)248840219;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A4:
					num = (short)1157824543;
					num2 = (int)((IntPtr)num);
					continue;
					IL_362:
					num = (short)314245164;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A7:
					num7 = 0;
					num = (short)343932963;
					num2 = (int)((IntPtr)num);
					continue;
					IL_446:
					this.gclass16_0 = new GClass16[num5];
					num = (short)821297185;
					num2 = (int)((IntPtr)num);
					continue;
					IL_559:
					num6 = 0;
					num = (short)424280078;
					num2 = (int)((IntPtr)num);
					continue;
					IL_573:
					num = (short)1762525191;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000315F4 File Offset: 0x0002F7F4
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000316C8 File Offset: 0x0002F8C8
		public DutPortsMapping DutPortsCfg
		{
			get
			{
				short num = (short)1706426369;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1196294144;
					num = (short)1658650625;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_C0;
					case 1:
					{
						num = (short)904470536;
						short num3 = num;
						num = (short)132915208;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1006895104;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 2:
						this.method_3();
						num = (short)909967360;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.dutPortsMapping_0 != null)
					{
						break;
					}
					num = (short)808452098;
					num2 = (int)((IntPtr)num);
				}
				IL_C0:
				return this.dutPortsMapping_0;
			}
			set
			{
				short num = (short)599326721;
				if (num == 0)
				{
				}
				num = (short)246047869;
				short num2 = num;
				num = (short)584082557;
				switch (num2 == num)
				{
				default:
					num = (short)1412628480;
					break;
				case true:
					break;
				}
				num = (short)984547328;
				if (num == 0)
				{
				}
				this.dutPortsMapping_0 = value;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00031738 File Offset: 0x0002F938
		public void method_3()
		{
			short num = (short)2077556736;
			switch (num)
			{
			}
			DutPortsMapping dutPortsMapping;
			for (;;)
			{
				dutPortsMapping = null;
				int[] array = this.method_29();
				int[] array2 = this.method_30();
				int num2 = array.Length;
				int num3 = array2.Length;
				num = (short)1870790693;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_A3B;
					case 1:
					case 47:
					case 60:
						goto IL_252;
					case 2:
					case 75:
						num = (short)1871839237;
						num4 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						int num5;
						if (num5 >= num2)
						{
							num = (short)1925513288;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int int_ = num5 + 1;
						int int_2 = array[num5];
						dutPortsMapping.method_54(int_, int_2);
						num5++;
						num = (short)664600620;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						int num6;
						int int_3 = num6 + 1;
						int int_4 = num6 + 2;
						int int_5 = num6 + 3;
						int int_6 = num6 + 4;
						int num7;
						int int_7 = array2[num7];
						int int_8 = array2[num7 + 1];
						dutPortsMapping.method_57(int_3, int_5, int_7);
						dutPortsMapping.method_57(int_4, int_6, int_8);
						num7 += 2;
						num6 += 4;
						num = (short)1698562111;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						int num8;
						if (num8 >= num2)
						{
							num = (short)2122252343;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int int_9 = num8 + 1;
						int int_10 = array[num8];
						dutPortsMapping.method_54(int_9, int_10);
						num8++;
						num = (short)1237123147;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						int num6;
						if (num6 + 3 < num2)
						{
							num = (short)529334276;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)949682191;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						int num9;
						if (num9 + 3 < num2)
						{
							num = (short)615317575;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)62717961;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 12:
					case 18:
					case 20:
					case 22:
					case 39:
					case 52:
					case 58:
					case 68:
						goto IL_A59;
					case 9:
					{
						int num9;
						if (num9 + 3 == num2)
						{
							num = (short)17301563;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)923467826;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						num = (short)1588068392;
						num4 = (int)((IntPtr)num);
						continue;
					case 11:
					case 17:
					case 63:
						goto IL_205;
					case 13:
					{
						int num10;
						int int_11 = array[num10];
						int int_12 = array[num10 + 1];
						int int_13 = array[num10 + 2];
						int int_14 = array[num10 + 3];
						int num11;
						int int_15 = array2[num11];
						int int_16 = array2[num11 + 1];
						dutPortsMapping.method_57(int_11, int_13, int_15);
						dutPortsMapping.method_57(int_12, int_14, int_16);
						num11 += 2;
						num10 += 4;
						num = (short)1199439873;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num6;
						if (num6 >= num2)
						{
							num = (short)1959198747;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)203948038;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int num6;
						if (num6 + 2 < num2)
						{
							num = (short)1977745429;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_205;
					}
					case 16:
					{
						int num10;
						if (num10 + 1 < num2)
						{
							num = (short)301858886;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_252;
					}
					case 19:
						if (num3 > 0)
						{
							num = (short)900268075;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4E9;
					case 21:
					{
						int num6;
						int int_17 = num6 + 1;
						int int_18 = num6 + 3;
						int num7;
						int int_19 = array2[num7];
						dutPortsMapping.method_57(int_17, int_18, int_19);
						num7++;
						num6 += 2;
						num = (short)780075019;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						dutPortsMapping = new DutPortsMapping(num2);
						dutPortsMapping.method_55(1, 1, array[0], null);
						dutPortsMapping.method_56(1, 1);
						num = (short)1023213601;
						num4 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						dutPortsMapping = new DutPortsMapping(num2);
						int num5 = 0;
						num = (short)751042602;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						if (num2 > 0)
						{
							num = (short)102432800;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4E;
					case 26:
					{
						int num9;
						int int_20 = num9 + 1;
						int int_21 = num9 + 2;
						int num12;
						dutPortsMapping.method_56(int_20, num12);
						num12++;
						dutPortsMapping.method_56(int_21, num12);
						num12++;
						num = (short)978583572;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						num = (short)1163722791;
						num4 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						int num10;
						if (num10 + 3 < num2)
						{
							num = (short)1535639565;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1761607696;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						goto IL_33A;
					case 30:
						num = (short)1708064790;
						num4 = (int)((IntPtr)num);
						continue;
					case 31:
						if (num2 == 0)
						{
							num = (short)1433600038;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_401;
					case 32:
						num = (short)1037762633;
						num4 = (int)((IntPtr)num);
						continue;
					case 33:
						if (this.list_1 != null)
						{
							num = (short)505479178;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A59;
					case 34:
						this.list_1[0].method_4(1, 1, MixedModeTags.Empty);
						num = (short)241238084;
						num4 = (int)((IntPtr)num);
						continue;
					case 35:
						if (num2 == 0)
						{
							num = (short)1568669749;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4E9;
					case 36:
					{
						int num10;
						if (num10 >= num2)
						{
							num = (short)1409417280;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)26214428;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						if (num2 == 1)
						{
							num = (short)48824349;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CE;
					case 38:
						num = (short)708444205;
						num4 = (int)((IntPtr)num);
						continue;
					case 40:
						if (this.list_1.Count > 0)
						{
							num = (short)866844706;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A59;
					case 41:
						if (num3 == 0)
						{
							num = (short)2051145752;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B2;
					case 42:
					case 44:
						num = (short)581632003;
						num4 = (int)((IntPtr)num);
						continue;
					case 43:
					{
						num2 = num3 * 2;
						dutPortsMapping = new DutPortsMapping(num2);
						int num6 = 0;
						int num7 = 0;
						num = (short)1481768977;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 45:
						if (num3 == 1)
						{
							num = (short)991690817;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_401;
					case 46:
					{
						int num9;
						if (num9 >= num2)
						{
							num = (short)1990787102;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1778712627;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 48:
					case 76:
						num = (short)1308295214;
						num4 = (int)((IntPtr)num);
						continue;
					case 49:
						if (num2 > 0)
						{
							num = (short)1547763769;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B2;
					case 50:
					{
						int num9;
						if (num9 + 2 == num2)
						{
							num = (short)718929946;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)906690622;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 51:
						if (num2 == 1)
						{
							num = (short)1015152701;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1464926275;
						num4 = (int)((IntPtr)num);
						continue;
					case 53:
					{
						num = (short)1898950037;
						short num13 = num;
						num = (short)1888529813;
						switch ((num13 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_33A;
						default:
							num = (short)1231683584;
							if (num == 0)
							{
							}
							num = (short)2098855955;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 54:
						goto IL_A46;
					case 55:
					{
						int num10 = 0;
						int num11 = 0;
						num = (short)1090191420;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 56:
						if (num3 == 0)
						{
							num = (short)444792855;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CE;
					case 57:
						num = (short)544014377;
						num4 = (int)((IntPtr)num);
						continue;
					case 59:
					{
						int num9;
						int int_22 = num9 + 1;
						int int_23 = num9 + 2;
						int int_24 = num9 + 3;
						int num12;
						dutPortsMapping.method_57(int_22, int_24, num12);
						num12++;
						dutPortsMapping.method_56(int_23, num12);
						num12++;
						num = (short)818151442;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 61:
					{
						int num12;
						dutPortsMapping.method_56(1, num12);
						num12++;
						num = (short)59310088;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 62:
					{
						int num9;
						if (num9 + 1 == num2)
						{
							num = (short)1901920325;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A59;
					}
					case 64:
						num = (short)555089974;
						num4 = (int)((IntPtr)num);
						continue;
					case 65:
					{
						dutPortsMapping = new DutPortsMapping(2);
						int int_25 = array2[0];
						dutPortsMapping.method_57(1, 2, int_25);
						num = (short)612761652;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 66:
					{
						num = (short)1465122817;
						if (num == 0)
						{
						}
						int num12;
						dutPortsMapping.method_56(1, num12);
						num12++;
						dutPortsMapping.method_56(2, num12);
						num12++;
						num = (short)739115066;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 67:
						if (num2 == 2)
						{
							num = (short)1201602626;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1785135111;
						num4 = (int)((IntPtr)num);
						continue;
					case 69:
					{
						int num9;
						int int_26 = num9 + 1;
						int num12;
						dutPortsMapping.method_56(int_26, num12);
						num12++;
						num = (short)1322254348;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 70:
					{
						int num10;
						int int_27 = array[num10];
						int int_28 = array[num10 + 1];
						int num11;
						int int_29 = array2[num11];
						dutPortsMapping.method_57(int_27, int_28, int_29);
						num11++;
						num10 += 2;
						num = (short)1878523951;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 71:
					{
						int num9;
						int int_30 = num9 + 1;
						int int_31 = num9 + 2;
						int int_32 = num9 + 3;
						int int_33 = num9 + 4;
						int num12;
						dutPortsMapping.method_57(int_30, int_32, num12);
						num12++;
						dutPortsMapping.method_57(int_31, int_33, num12);
						num12++;
						num9 += 4;
						num = (short)200867888;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 72:
					{
						int num9 = 0;
						int num12 = 1;
						num = (short)548995148;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 73:
						if (num3 > 0)
						{
							num = (short)847118410;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4E;
					case 74:
						num = (short)1667694669;
						num4 = (int)((IntPtr)num);
						continue;
					case 77:
					{
						if (num2 != num3 * 2)
						{
							num = (short)1991573504;
							num4 = (int)((IntPtr)num);
							continue;
						}
						dutPortsMapping = new DutPortsMapping(num2);
						int num8 = 0;
						num = (short)449839106;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_205:
					num = (short)198443022;
					num4 = (int)((IntPtr)num);
					continue;
					IL_252:
					num = (short)904986660;
					num4 = (int)((IntPtr)num);
					continue;
					IL_2CE:
					num = (short)622657585;
					num4 = (int)((IntPtr)num);
					continue;
					IL_33A:
					num = (short)496435256;
					num4 = (int)((IntPtr)num);
					continue;
					IL_3B2:
					num = (short)279248927;
					num4 = (int)((IntPtr)num);
					continue;
					IL_401:
					num = (short)594870307;
					num4 = (int)((IntPtr)num);
					continue;
					IL_4E9:
					num = (short)1852833817;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_A3B:
			throw new Exception("Can NOT determinate port mapping.");
			IL_A46:
			num = (short)1595670528;
			goto IL_A59;
			IL_A4E:
			throw new Exception("Can NOT determinate port mapping.");
			IL_A59:
			this.DutPortsCfg = dutPortsMapping;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000202 RID: 514 RVA: 0x000321A8 File Offset: 0x000303A8
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00032218 File Offset: 0x00030418
		public double SystemZ0
		{
			get
			{
				short num = (short)1911816193;
				if (num == 0)
				{
				}
				num = (short)503358634;
				short num2 = num;
				num = (short)1541121194;
				switch (num2 == num)
				{
				default:
					num = (short)92274688;
					break;
				case true:
					break;
				}
				num = (short)2003173376;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			set
			{
				short num = (short)1798874094;
				short num2 = num;
				num = (short)754885614;
				switch (num2 == num)
				{
				default:
					num = (short)2126839808;
					num = (short)661454849;
					if (num == 0)
					{
					}
					num = (short)698941440;
					if (num == 0)
					{
					}
					this.double_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00032288 File Offset: 0x00030488
		// (set) Token: 0x06000205 RID: 517 RVA: 0x000323D8 File Offset: 0x000305D8
		public GClass16[] PortsZ0
		{
			get
			{
				short num = (short)171507715;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_EC;
					case 1:
						num = (short)730857473;
						if (num == 0)
						{
							goto IL_EC;
						}
						goto IL_EC;
					case 2:
					{
						int num3;
						int numOfSingleEndedPorts;
						if (num3 >= numOfSingleEndedPorts)
						{
							num = (short)821100549;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.gclass16_0[num3] = new GClass16(num3 + 1, this.SystemZ0);
						num3++;
						num = (short)1823539201;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_7C;
					case 4:
					{
						int numOfSingleEndedPorts = this.DutPortsCfg.NumOfSingleEndedPorts;
						this.gclass16_0 = new GClass16[numOfSingleEndedPorts];
						int num3 = 0;
						num = (short)1828454400;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						break;
					default:
						goto IL_7C;
					}
					IL_16:
					num = (short)1851796209;
					short num4 = num;
					num = (short)1758210801;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
					IL_7C:
					if (this.gclass16_0 == null)
					{
						num = (short)1389101060;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16;
					IL_EC:
					num = (short)1079246850;
					num2 = (int)((IntPtr)num);
				}
				num = (short)1230110720;
				if (num == 0)
				{
				}
				num = (short)616693760;
				return this.gclass16_0;
			}
			set
			{
				short num = (short)2026242049;
				if (num == 0)
				{
				}
				num = (short)1267510622;
				short num2 = num;
				num = (short)158969182;
				switch (num2 == num)
				{
				default:
					num = (short)1721303040;
					break;
				case true:
					break;
				}
				num = (short)1245315072;
				if (num == 0)
				{
				}
				this.gclass16_0 = value;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00032448 File Offset: 0x00030648
		public bool method_4()
		{
			short num = (short)1107230725;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5E;
				case 1:
				{
					GClass16[] array = this.gclass16_0;
					int num3 = 0;
					num = (short)1851457539;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				{
					GClass16[] array;
					int num3;
					if (array[num3].Complex_0 != this.double_0)
					{
						num = (short)156106756;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)2078081030;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				case 6:
					num = (short)938344455;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_138;
				case 7:
				{
					GClass16[] array;
					int num3;
					if (num3 >= array.Length)
					{
						num = (short)697565184;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1609367554;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				IL_94:
				if (this.gclass16_0 != null)
				{
					num = (short)282722305;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_5E:
				num = (short)1163021387;
				short num4 = num;
				num = (short)1864256587;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_94;
				}
				break;
			}
			goto IL_143;
			IL_138:
			num = (short)959315968;
			return false;
			IL_143:
			num = (short)541392896;
			if (num == 0)
			{
			}
			num = (short)1322844161;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000325BC File Offset: 0x000307BC
		public void method_5(IEnumerable<double> ienumerable_0, string string_1)
		{
			short num = (short)1969750017;
			if (num == 0)
			{
			}
			num = (short)260440064;
			num = (short)255459330;
			int num2 = (int)((IntPtr)num);
			IEnumerator<double> enumerator;
			for (;;)
			{
				num = (short)693230921;
				short num3 = num;
				num = (short)1233050953;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_43;
				default:
					goto IL_43;
				}
				IL_30:
				num = (short)1449525251;
				num2 = (int)((IntPtr)num);
				continue;
				IL_43:
				num = (short)1128464384;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					this.list_0 = new List<double>();
					num = (short)1085014017;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					break;
				case 2:
					goto IL_8A;
				case 3:
					goto IL_F2;
				default:
					goto IL_8A;
				}
				IL_A5:
				this.list_0.Clear();
				enumerator = ienumerable_0.GetEnumerator();
				goto IL_30;
				IL_8A:
				if (this.list_0 != null)
				{
					goto IL_A5;
				}
				num = (short)1954545664;
				num2 = (int)((IntPtr)num);
			}
			IL_F2:
			try
			{
				num = (short)1898119170;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)953679876;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double item = enumerator.Current;
						this.list_0.Add(item);
						num = (short)858390531;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_187;
					case 4:
						num = (short)1593901057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)879296512;
					num2 = (int)((IntPtr)num);
				}
				IL_187:;
			}
			finally
			{
				num = (short)1721040896;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						enumerator.Dispose();
						num = (short)142016514;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_1DD;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)692060161;
					num2 = (int)((IntPtr)num);
				}
				IL_1DD:;
			}
			this.method_6(this.list_0, string_1);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000327C4 File Offset: 0x000309C4
		private void method_6(List<double> list_2, string string_1)
		{
			short num = (short)1936719872;
			switch (num)
			{
			}
			for (;;)
			{
				double num2 = 1.0;
				string a = string_1.ToLower();
				num = (short)118292491;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1011613700;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					case 10:
						num = (short)430374924;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					case 5:
					case 6:
					case 20:
					case 21:
						num = (short)249167879;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1233322003;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						if (!(a == "mhz"))
						{
							num = (short)2037710857;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2 = 1.0;
						num = (short)93585409;
						if (num == 0)
						{
						}
						num = (short)339214342;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (num2 == 1.0)
						{
							num = (short)1293287441;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num4 = 0;
						num = (short)1704460298;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						num = (short)334885715;
						short num5 = num;
						num = (short)125498195;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FD;
						default:
							num = (short)562888704;
							if (num == 0)
							{
							}
							num = (short)352518158;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
						num = (short)413663248;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						if (!(a == "hz"))
						{
							num = (short)396230664;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2 = 1E-06;
						num = (short)1855193090;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num4;
						if (num4 >= list_2.Count)
						{
							num = (short)1826816015;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int index = num4;
						list_2[index] *= num2;
						num4++;
						num = (short)60817408;
						num = (short)908460033;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						goto IL_37B;
					case 14:
						if (!(a == "khz"))
						{
							num = (short)1917714432;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FD;
					case 15:
						return;
					case 16:
						if (!(a == "ghz"))
						{
							num = (short)1092878339;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2 = 1000.0;
						num = (short)504692741;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
						return;
					case 18:
						num = (short)1516830733;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						if (!(a == "thz"))
						{
							num = (short)188219410;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2 = 1000000.0;
						num = (short)333971477;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_FD:
					num2 = 0.001;
					num = (short)367132692;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_37B:
			throw new Exception("SParameterDataSet.SetFrequencies has an invalid input frequency unit.");
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00032B58 File Offset: 0x00030D58
		public double[] method_7(SParameterFrequencyUnit sparameterFrequencyUnit_0 = SParameterFrequencyUnit.MHz)
		{
			short num = (short)1992753154;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1887109127;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_16F;
				case 2:
				{
					num = (short)1343239538;
					short num3 = num;
					num = (short)780744050;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1869938688;
						if (num == 0)
						{
							goto IL_107;
						}
						goto IL_107;
					}
					break;
				}
				case 3:
					if (this.list_0.Count == 0)
					{
						num = (short)93913094;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1411645444;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (sparameterFrequencyUnit_0 == SParameterFrequencyUnit.Hz)
					{
						num = (short)833159168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)769785864;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)1966800899;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_19F;
				case 7:
					goto IL_1A1;
				case 8:
					break;
				case 9:
					num = (short)1187577857;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_107;
				}
				if (sparameterFrequencyUnit_0 == SParameterFrequencyUnit.GHz)
				{
					num = (short)311230473;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_1D1;
				IL_107:
				num = (short)2133917696;
				if (this.list_0 == null)
				{
					goto IL_19F;
				}
				num = (short)1912799237;
				num2 = (int)((IntPtr)num);
			}
			IL_16F:
			return this.list_0.Select(new Func<double, double>(SParameterDataSet.<>c.<>9.method_1)).ToArray<double>();
			IL_19F:
			return null;
			IL_1A1:
			return this.list_0.Select(new Func<double, double>(SParameterDataSet.<>c.<>9.method_0)).ToArray<double>();
			IL_1D1:
			num = (short)1886322689;
			if (num == 0)
			{
			}
			return this.list_0.ToArray();
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00032D54 File Offset: 0x00030F54
		public double method_8()
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)498860033;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1987575810;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)429599547;
						short num3 = num;
						num = (short)512502587;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1021837312;
							num = (short)889716736;
							if (num == 0)
							{
							}
							if (this.list_0.Count > 0)
							{
								num = (short)803799043;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C6;
						}
						break;
					}
					case 3:
						goto IL_E1;
					}
					if (this.list_0 == null)
					{
						goto IL_C6;
					}
					num = (short)1460207616;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_C6:
			num = (short)1687420929;
			if (num == 0)
			{
			}
			return 0.0;
			IL_E1:
			return this.list_0[0];
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00032E50 File Offset: 0x00031050
		public double method_9()
		{
			for (;;)
			{
				IL_00:
				short num = (short)902692865;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)78118914;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)1043070977;
						if (num == 0)
						{
						}
						break;
					case 2:
					{
						num = (short)674626537;
						short num3 = num;
						num = (short)1859255273;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						case 1:
							break;
						default:
							num = (short)1545404416;
							break;
						}
						num = (short)1034682368;
						if (num == 0)
						{
						}
						if (this.list_0.Count > 1)
						{
							num = (short)872677379;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D7;
					}
					case 3:
						goto IL_E1;
					}
					if (this.list_0 == null)
					{
						goto IL_D7;
					}
					num = (short)101253120;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_D7:
			return 0.0;
			IL_E1:
			double num4 = this.list_0[1];
			double num5 = this.list_0[0];
			return num4 - num5;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00032F5C File Offset: 0x0003115C
		public double method_10()
		{
			for (;;)
			{
				IL_00:
				short num = (short)371916801;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)243138561;
						if (num == 0)
						{
						}
						num = (short)1996619778;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)256029794;
						short num3 = num;
						num = (short)1987163234;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						case 1:
							break;
						default:
							num = (short)2027094016;
							break;
						}
						num = (short)141426688;
						if (num == 0)
						{
						}
						if (this.list_0.Count > 0)
						{
							num = (short)1023672323;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D7;
					}
					case 3:
						goto IL_E1;
					}
					if (this.list_0 == null)
					{
						goto IL_D7;
					}
					num = (short)19070976;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_D7:
			return 0.0;
			IL_E1:
			int count = this.list_0.Count;
			return this.list_0[count - 1];
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00033064 File Offset: 0x00031264
		public int method_11()
		{
			short num = (short)14625605;
			short num2 = num;
			num = (short)1855204165;
			switch (num2 == num)
			{
			default:
				num = (short)19922944;
				break;
			case true:
				break;
			}
			num = (short)1258815489;
			if (num == 0)
			{
			}
			num = (short)1561985024;
			if (num == 0)
			{
			}
			return this.method_13();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000330D4 File Offset: 0x000312D4
		public bool method_12()
		{
			bool result;
			for (;;)
			{
				result = false;
				short num = (short)1537524577;
				short num2 = num;
				num = (short)207536993;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_CD:
					num = (short)1920532483;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_E0;
				default:
					goto IL_E0;
				}
				for (;;)
				{
					IL_8A:
					switch (num3)
					{
					case 0:
						return result;
					case 1:
						goto IL_AE;
					case 2:
						if (this.list_0 != null)
						{
							num = (short)1374748672;
							num = (short)1990131716;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 3:
						result = true;
						num = (short)131072000;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)515178501;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.list_0.Count > 0)
						{
							num = (short)1088684038;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 6:
						num = (short)1865482241;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				continue;
				IL_AE:
				if (Math.Abs(this.list_0[0]) < 5E-324)
				{
					goto IL_CD;
				}
				break;
				IL_E0:
				num = (short)837943297;
				if (num == 0)
				{
				}
				num = (short)429326336;
				if (num == 0)
				{
				}
				num = (short)261554178;
				num3 = (int)((IntPtr)num);
				goto IL_8A;
			}
			return result;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00033230 File Offset: 0x00031430
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000332A0 File Offset: 0x000314A0
		public bool LogSweep
		{
			get
			{
				short num = (short)18181995;
				short num2 = num;
				num = (short)596209515;
				switch (num2 == num)
				{
				default:
					num = (short)1960509440;
					break;
				case true:
					break;
				}
				num = (short)904921088;
				if (num == 0)
				{
				}
				num = (short)1327169537;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			set
			{
				short num = (short)12108302;
				short num2 = num;
				num = (short)993378830;
				switch (num2 == num)
				{
				default:
					num = (short)1408106496;
					break;
				case true:
					break;
				}
				num = (short)1460797440;
				if (num == 0)
				{
				}
				num = (short)411631617;
				if (num == 0)
				{
				}
				this.bool_0 = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00033310 File Offset: 0x00031510
		// (set) Token: 0x06000212 RID: 530 RVA: 0x00033380 File Offset: 0x00031580
		public bool LogYSweep
		{
			get
			{
				short num = (short)1157121814;
				short num2 = num;
				num = (short)128206614;
				switch (num2 == num)
				{
				default:
					num = (short)1267335168;
					break;
				case true:
					break;
				}
				num = (short)1032323072;
				if (num == 0)
				{
				}
				num = (short)545914881;
				if (num == 0)
				{
				}
				return this.bool_1;
			}
			set
			{
				short num = (short)1486564091;
				short num2 = num;
				num = (short)572861179;
				switch (num2 == num)
				{
				default:
					num = (short)21037056;
					break;
				case true:
					break;
				}
				num = (short)449773569;
				if (num == 0)
				{
				}
				num = (short)788463616;
				if (num == 0)
				{
				}
				this.bool_1 = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000333F0 File Offset: 0x000315F0
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00033460 File Offset: 0x00031660
		public bool LCLineDisplay
		{
			get
			{
				short num = (short)2125445483;
				short num2 = num;
				num = (short)739096939;
				switch (num2 == num)
				{
				default:
					num = (short)1789722624;
					break;
				case true:
					break;
				}
				num = (short)47775745;
				if (num == 0)
				{
				}
				num = (short)288489472;
				if (num == 0)
				{
				}
				return this.bool_2;
			}
			set
			{
				short num = (short)578160552;
				short num2 = num;
				num = (short)64423848;
				switch (num2 == num)
				{
				default:
					num = (short)1841102848;
					break;
				case true:
					break;
				}
				num = (short)1244135424;
				if (num == 0)
				{
				}
				num = (short)1738407937;
				if (num == 0)
				{
				}
				this.bool_2 = value;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000334D0 File Offset: 0x000316D0
		public int method_13()
		{
			short num = (short)297467905;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.list_1.Count > 0)
					{
						num = (short)305397762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				case 1:
				{
					num = (short)1666270681;
					short num3 = num;
					num = (short)542262745;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)513605632;
						if (num == 0)
						{
							goto IL_8F;
						}
						goto IL_8F;
					}
					break;
				}
				case 2:
					goto IL_105;
				case 3:
					goto IL_117;
				case 4:
					break;
				case 5:
					num = (short)97320960;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_8F;
				}
				if (this.list_1 != null)
				{
					num = (short)1905524741;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return 0;
				IL_8F:
				if (this.list_0 != null)
				{
					num = (short)915275779;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1587675136;
					num = (short)1610612740;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_105:
			return this.list_1[0].Int32_2;
			IL_117:
			num = (short)510001153;
			if (num == 0)
			{
			}
			return this.list_0.Count;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00033614 File Offset: 0x00031814
		public void method_14(double[] double_1, string string_1, GClass18[] gclass18_0)
		{
			short num = (short)667090944;
			switch (num)
			{
			default:
			{
				num = (short)1480851457;
				int num2 = (int)((IntPtr)num);
				List<double> list;
				List<GClass18> list2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1FF;
					case 1:
						goto IL_1B1;
					case 2:
					case 9:
						num = (short)739049478;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_205;
					case 4:
					{
						num = (short)1889992705;
						if (num == 0)
						{
						}
						if (gclass18_0 == null)
						{
							num = (short)1552220160;
							num2 = (int)((IntPtr)num);
							continue;
						}
						list = new List<double>();
						int num3 = 0;
						num = (short)1059717131;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						list2 = new List<GClass18>();
						int num3 = 0;
						num = (short)1278410761;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						num = (short)1617100800;
						int num3;
						if (num3 < gclass18_0.Length)
						{
							GClass18 item = gclass18_0[num3];
							list2.Add(item);
							num3++;
							num = (short)1327104002;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1062436649;
						short num4 = num;
						num = (short)528711465;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)251265024;
							if (num == 0)
							{
							}
							num = (short)722993155;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						num = (short)1440219140;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						int num3;
						if (num3 < double_1.Length)
						{
							double item2 = double_1[num3];
							list.Add(item2);
							num3++;
							num = (short)689831946;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
					case 11:
						num = (short)1462304776;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_1B1;
					}
					num = (short)1124728837;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B1:
					if (double_1 == null)
					{
						break;
					}
					num = (short)1825439751;
					num2 = (int)((IntPtr)num);
				}
				IL_1FF:
				throw new ArgumentNullException();
				IL_205:
				this.method_15(list, string_1, list2);
				return;
			}
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00033830 File Offset: 0x00031A30
		public void method_15(List<double> list_2, string string_1, List<GClass18> list_3)
		{
			for (;;)
			{
				IL_00:
				short num = (short)1007419393;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)275316738;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)322495081;
						short num3 = num;
						num = (short)303358569;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						case 1:
							break;
						default:
							num = (short)479920128;
							break;
						}
						num = (short)1773797376;
						if (num == 0)
						{
						}
						if (list_3 == null)
						{
							num = (short)538771459;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CD;
					}
					case 3:
						goto IL_C7;
					}
					num = (short)1412300801;
					if (num == 0)
					{
					}
					if (list_2 == null)
					{
						goto IL_C7;
					}
					num = (short)59244544;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_C7:
			throw new ArgumentNullException();
			IL_CD:
			this.method_6(list_2, string_1);
			this.list_0 = list_2;
			this.list_1 = list_3;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00033920 File Offset: 0x00031B20
		public void method_16(GClass18 gclass18_0, bool bool_3 = false)
		{
			short num = (short)1717960705;
			if (num == 0)
			{
			}
			num = (short)1267990528;
			switch (num)
			{
			}
			SParameterDataSet.Class6 @class;
			GClass18 gclass;
			int num4;
			for (;;)
			{
				@class = new SParameterDataSet.Class6();
				@class.gclass18_0 = gclass18_0;
				gclass = this.list_1.Find(new Predicate<GClass18>(@class.method_0));
				num = (short)274726913;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)795980971;
					short num3 = num;
					num = (short)1090499755;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_49;
					default:
						goto IL_49;
					}
					IL_32:
					num = (short)165281801;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49:
					num = (short)1257177088;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						if (num4 >= this.list_1.Count)
						{
							num = (short)1955921922;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_32;
					case 1:
						if (gclass == null)
						{
							num = (short)1203699719;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1669201930;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_250;
					case 3:
						goto IL_209;
					case 4:
					case 5:
						num = (short)1858142208;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (bool_3)
						{
							num = (short)904069123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_232;
					case 7:
						num = (short)887291910;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num4++;
						num = (short)1624768517;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (this.list_1[num4] != gclass)
						{
							num = (short)848691208;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_250;
					case 10:
						if (bool_3)
						{
							num = (short)1374224395;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num4 = 0;
						num = (short)890175492;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_26F;
					}
					break;
				}
			}
			IL_209:
			num = (short)647168000;
			GClass18 gclass2 = @class.gclass18_0.method_0();
			gclass2.SParameterDataSet_0 = this;
			this.list_1.Add(gclass2);
			return;
			IL_232:
			@class.gclass18_0.SParameterDataSet_0 = this;
			this.list_1.Add(@class.gclass18_0);
			return;
			IL_250:
			this.list_1.RemoveAt(num4);
			this.list_1.Insert(num4, @class.gclass18_0);
			return;
			IL_26F:
			gclass.method_5(@class.gclass18_0.method_6());
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00033BB0 File Offset: 0x00031DB0
		public void method_17(string string_1)
		{
			for (;;)
			{
				SParameterDataSet.Class7 @class = new SParameterDataSet.Class7();
				short num = (short)1514799106;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						GClass18 gclass;
						if (gclass != null)
						{
							num = (short)173080577;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 1:
					{
						num = (short)1631715328;
						num = (short)317456385;
						if (num == 0)
						{
						}
						GClass18 gclass;
						this.list_1.Remove(gclass);
						num = (short)829751302;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (this.list_1 != null)
						{
							num = (short)2018312196;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
					{
						num = (short)786733118;
						short num3 = num;
						num = (short)1859819582;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)100466688;
							if (num == 0)
							{
							}
							if (string.IsNullOrWhiteSpace(string_1))
							{
								num = (short)629276677;
								num2 = (int)((IntPtr)num);
								continue;
							}
							@class.string_0 = GClass19.smethod_11(string_1);
							GClass18 gclass = this.list_1.Find(new Predicate<GClass18>(@class.method_0));
							num = (short)498860032;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
						num = (short)271122435;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						return;
					case 6:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00033D18 File Offset: 0x00031F18
		public void method_18()
		{
			short num = (short)432668676;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					GClass18 gclass;
					this.list_1.Remove(gclass);
					num = (short)1163132936;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				{
					if (num3 < 0)
					{
						num = (short)158466048;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)623183824;
					short num4 = num;
					num = (short)830474192;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						num = (short)125698048;
						num = (short)1306656768;
						if (num == 0)
						{
						}
						GClass18 gclass = this.list_1[num3];
						num = (short)1384579075;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 3:
				{
					GClass18 gclass;
					if (gclass.Boolean_1)
					{
						num = (short)935657473;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					goto IL_46;
				case 5:
				case 7:
					num = (short)819789826;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				case 8:
					break;
				default:
					goto IL_46;
				}
				num3--;
				num = (short)748879877;
				num2 = (int)((IntPtr)num);
				continue;
				IL_46:
				num = (short)589561857;
				if (num == 0)
				{
				}
				if (this.list_1 == null)
				{
					num = (short)1914306566;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num3 = this.list_1.Count - 1;
					num = (short)48037895;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00033EB4 File Offset: 0x000320B4
		public int method_19()
		{
			while (this.list_1 == null)
			{
				short num = (short)1083813968;
				short num2 = num;
				num = (short)555528272;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)908591104;
					num = (short)1746731008;
					if (num == 0)
					{
					}
					num = (short)1767440385;
					if (num == 0)
					{
					}
					return 0;
				}
			}
			return this.list_1.Count;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00033F34 File Offset: 0x00032134
		public GClass18[] method_20(bool bool_3 = true)
		{
			short num = (short)151912448;
			int num2 = (int)((IntPtr)num);
			List<GClass18> list;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5C;
				case 1:
				{
					num = (short)1693340462;
					short num3 = num;
					num = (short)2103923502;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_49;
					}
					goto Block_1;
				}
				case 2:
					goto IL_DC;
				default:
					goto IL_5C;
				}
				IL_49:
				num = (short)996212738;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5C:
				if (this.list_1 != null)
				{
					list = new List<GClass18>(this.list_1.Count);
					List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
					goto IL_49;
				}
				num = (short)1370423297;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)725352448;
			num = (short)1347747841;
			if (num == 0)
			{
			}
			num = (short)1479278592;
			if (num == 0)
			{
			}
			return new GClass18[0];
			IL_DC:
			try
			{
				num = (short)1574895619;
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
							num = (short)2097807361;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = enumerator.Current;
						num = (short)579403781;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)671023111;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						GClass18 gclass;
						list.Add(gclass);
						num = (short)1201995782;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						if (bool_3)
						{
							num = (short)1163001858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass;
						list.Add(gclass.method_0());
						num = (short)1872822276;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_1CE;
					}
					num = (short)330956800;
					num2 = (int)((IntPtr)num);
				}
				IL_1CE:;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return list.ToArray();
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00034138 File Offset: 0x00032338
		public int method_21()
		{
			short num = (short)2054160384;
			int num2 = (int)((IntPtr)num);
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_59;
				case 1:
				{
					num = (short)178516811;
					short num3 = num;
					num = (short)1288696651;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_46;
					}
					goto Block_1;
				}
				case 2:
					goto IL_AB;
				default:
					goto IL_59;
				}
				IL_46:
				num = (short)1844510722;
				num2 = (int)((IntPtr)num);
				continue;
				IL_59:
				if (this.list_1 != null)
				{
					num4 = 0;
					List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
					goto IL_46;
				}
				num = (short)665649153;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)1116143616;
			if (num == 0)
			{
			}
			return 0;
			IL_AB:
			num = (short)471334912;
			try
			{
				num = (short)1105854466;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num4++;
						num = (short)1743585285;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)1840119811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)895418372;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)29556737;
						if (num == 0)
						{
						}
						num = (short)1430061062;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						List<GClass18>.Enumerator enumerator;
						if (enumerator.Current.Boolean_0)
						{
							num = (short)2005532672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						goto IL_190;
					}
					num = (short)170262529;
					num2 = (int)((IntPtr)num);
				}
				IL_190:;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return num4;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000342F8 File Offset: 0x000324F8
		public GClass18[] method_22(bool bool_3 = true)
		{
			short num = (short)1704591360;
			int num2 = (int)((IntPtr)num);
			List<GClass18> list;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_59;
				case 1:
				{
					num = (short)1303760153;
					short num3 = num;
					num = (short)1445448985;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_46;
					}
					goto Block_1;
				}
				case 2:
					goto IL_B4;
				default:
					goto IL_59;
				}
				IL_46:
				num = (short)1693712386;
				num2 = (int)((IntPtr)num);
				continue;
				IL_59:
				if (this.list_1 != null)
				{
					list = new List<GClass18>();
					List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
					goto IL_46;
				}
				num = (short)1006829569;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)1736441856;
			if (num == 0)
			{
			}
			return new GClass18[0];
			IL_B4:
			num = (short)1514209280;
			try
			{
				num = (short)86507522;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1048585;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)1064173568;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = enumerator.Current;
						num = (short)969932805;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						GClass18 gclass;
						if (gclass.Boolean_0)
						{
							num = (short)1283850247;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					{
						num = (short)1996226561;
						if (num == 0)
						{
						}
						if (bool_3)
						{
							num = (short)364380168;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass;
						list.Add(gclass.method_0());
						num = (short)679018497;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)1777860614;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						GClass18 gclass;
						list.Add(gclass);
						num = (short)146079747;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_1F8;
					}
					num = (short)1631125508;
					num2 = (int)((IntPtr)num);
				}
				IL_1F8:;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return list.ToArray();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00034530 File Offset: 0x00032730
		public GClass18 method_23(int int_0, int int_1, bool bool_3 = false)
		{
			short num = (short)667222017;
			if (num == 0)
			{
			}
			num = (short)1559166976;
			num = (short)230869424;
			short num2 = num;
			num = (short)87607728;
			switch (num2 == num)
			{
			default:
			{
				num = (short)888995840;
				if (num == 0)
				{
				}
				int int_2 = this.DutPortsCfg.method_20(int_0);
				int int_3 = this.DutPortsCfg.method_20(int_1);
				string string_ = GClass18.smethod_1(int_2, int_3);
				return this.method_28(string_, bool_3);
			}
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000345C4 File Offset: 0x000327C4
		public int method_24()
		{
			short num = (short)1933836288;
			int num2 = (int)((IntPtr)num);
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5C;
				case 1:
				{
					num = (short)1002277688;
					short num3 = num;
					num = (short)809732920;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_49;
					case 1:
						goto IL_B5;
					}
					goto Block_1;
				}
				case 2:
					goto IL_C8;
				default:
					goto IL_5C;
				}
				IL_49:
				num = (short)1322844162;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5C:
				if (this.list_1 != null)
				{
					num4 = 0;
					List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
					goto IL_49;
				}
				num = (short)996343809;
				if (num == 0)
				{
				}
				num = (short)276168705;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)400162816;
			IL_B5:
			num = (short)748290048;
			if (num == 0)
			{
			}
			return 0;
			IL_C8:
			try
			{
				num = (short)740425730;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num4++;
						num = (short)2147155973;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)1366818819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1343946756;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)1219690502;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						List<GClass18>.Enumerator enumerator;
						if (enumerator.Current.Boolean_1)
						{
							num = (short)784793600;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						goto IL_191;
					}
					num = (short)1618149377;
					num2 = (int)((IntPtr)num);
				}
				IL_191:;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return num4;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00034784 File Offset: 0x00032984
		public GClass18[] method_25(bool bool_3 = true)
		{
			short num = (short)720502784;
			int num2 = (int)((IntPtr)num);
			List<GClass18> list;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5C;
				case 1:
				{
					num = (short)531929248;
					short num3 = num;
					num = (short)1366988960;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_49;
					case 1:
						goto IL_B9;
					}
					goto Block_1;
				}
				case 2:
					goto IL_D1;
				default:
					goto IL_5C;
				}
				IL_49:
				num = (short)1504247810;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5C:
				num = (short)1520959489;
				if (num == 0)
				{
				}
				if (this.list_1 != null)
				{
					list = new List<GClass18>();
					List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
					goto IL_49;
				}
				num = (short)950468609;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)1702625280;
			IL_B9:
			num = (short)1563688960;
			if (num == 0)
			{
			}
			return new GClass18[0];
			IL_D1:
			try
			{
				num = (short)1498021890;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1555955721;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)2022506496;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = enumerator.Current;
						num = (short)215482373;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						GClass18 gclass;
						if (gclass.Boolean_1)
						{
							num = (short)495255559;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
					{
						if (bool_3)
						{
							num = (short)120324104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass;
						list.Add(gclass.method_0());
						num = (short)234029057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)1487601670;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						GClass18 gclass;
						list.Add(gclass);
						num = (short)222822403;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_1FC;
					}
					num = (short)601227268;
					num2 = (int)((IntPtr)num);
				}
				IL_1FC:;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return list.ToArray();
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000349C0 File Offset: 0x00032BC0
		public bool method_26(string[] string_1)
		{
			for (;;)
			{
				int num = 0;
				short num2 = (short)1009797710;
				short num3 = num2;
				num2 = (short)529549902;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_A1:
					num2 = (short)1595801602;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_B4;
				default:
					goto IL_B4;
				}
				for (;;)
				{
					IL_81:
					switch (num4)
					{
					case 0:
					{
						num2 = (short)503971841;
						if (num2 == 0)
						{
						}
						string string_2;
						if (this.method_27(string_2))
						{
							num++;
							num2 = (short)1863450624;
							num2 = (short)327352323;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						goto IL_A1;
					}
					case 1:
					case 3:
						num2 = (short)958529540;
						num4 = (int)((IntPtr)num2);
						continue;
					case 2:
						return false;
					case 4:
					{
						if (num >= string_1.Length)
						{
							num2 = (short)1748107269;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						string string_2 = string_1[num];
						num2 = (short)1760821248;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					case 5:
						return true;
					}
					break;
				}
				continue;
				IL_B4:
				num2 = (short)1793982464;
				if (num2 == 0)
				{
				}
				num2 = (short)1624244225;
				num4 = (int)((IntPtr)num2);
				goto IL_81;
			}
			return false;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00034AE0 File Offset: 0x00032CE0
		public bool method_27(string string_1)
		{
			short num;
			for (;;)
			{
				SParameterDataSet.Class9 @class = new SParameterDataSet.Class9();
				@class.string_0 = string_1;
				if (this.list_1.Find(new Predicate<GClass18>(@class.method_0)) == null)
				{
					return false;
				}
				num = (short)62979610;
				short num2 = num;
				num = (short)10944026;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_57;
				}
			}
			IL_57:
			num = (short)647888896;
			num = (short)2128871425;
			if (num == 0)
			{
			}
			num = (short)1888944128;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00034B74 File Offset: 0x00032D74
		public GClass18 method_28(string string_1, bool bool_3 = false)
		{
			GClass18 gclass;
			for (;;)
			{
				short num = (short)1793785857;
				if (num != 0)
				{
				}
				SParameterDataSet.Class10 @class = new SParameterDataSet.Class10();
				@class.string_0 = string_1;
				num = (short)103677954;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!bool_3)
						{
							goto IL_235;
						}
						num = (short)1741737706;
						short num3 = num;
						num = (short)694144746;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_15D;
						default:
							num = (short)1944059904;
							if (num == 0)
							{
							}
							num = (short)84082698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (gclass != null)
						{
							num = (short)2025979909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_23C;
					case 2:
						num = (short)1833762816;
						if (string.IsNullOrWhiteSpace(@class.string_0))
						{
							num = (short)449642504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass = this.list_1.Find(new Predicate<GClass18>(@class.method_0));
						goto IL_15D;
					case 3:
					case 12:
						gclass = this.list_1.Find(new Predicate<GClass18>(@class.method_1));
						num = (short)803143686;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (gclass == null)
						{
							num = (short)542179335;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					case 5:
						num = (short)613416960;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_D4;
					case 7:
						num = (short)1054277641;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_23E;
					case 9:
						if (GClass19.smethod_0(@class.string_0))
						{
							num = (short)394592267;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_34(@class.string_0);
						num = (short)2031628;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						return gclass;
					case 11:
						this.method_44(@class.string_0);
						num = (short)1387003907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_D4:
					num = (short)2082734081;
					num2 = (int)((IntPtr)num);
					continue;
					IL_15D:
					num = (short)1812791300;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_235:
			return gclass.method_0();
			IL_23C:
			return null;
			IL_23E:
			return null;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00034DC4 File Offset: 0x00032FC4
		public int[] method_29()
		{
			short num = (short)1355612160;
			switch (num)
			{
			default:
			{
				num = (short)260046848;
				List<int> list;
				for (;;)
				{
					num = (short)1445003265;
					if (num != 0)
					{
					}
					list = new List<int>();
					GClass18[] array = this.method_22(true);
					int num2 = 0;
					num = (short)1587609602;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						case 2:
							num = (short)1057554440;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_165;
						case 3:
						{
							int int32_;
							if (!list.Contains(int32_))
							{
								num = (short)1008664582;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_165;
						}
						case 4:
							goto IL_1D3;
						case 5:
						{
							int int32_2;
							if (!list.Contains(int32_2))
							{
								num = (short)222953481;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B5;
						}
						case 6:
						{
							int int32_;
							list.Add(int32_);
							num = (short)905707521;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							goto IL_B5;
						case 8:
						{
							if (num2 >= array.Length)
							{
								num = (short)1344405508;
								num3 = (int)((IntPtr)num);
								continue;
							}
							GClass18 gclass = array[num2];
							int int32_ = gclass.Int32_1;
							int int32_2 = gclass.Int32_0;
							num = (short)608174083;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 9:
						{
							int int32_2;
							list.Add(int32_2);
							num = (short)1314783239;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_B5:
						num = (short)2137515633;
						short num4 = num;
						num = (short)107079281;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)67633152;
							if (num == 0)
							{
							}
							num2++;
							num = (short)1746796544;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IL_165:
						num = (short)1028784133;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_1D3:
				list.Sort();
				return list.ToArray();
			}
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00034FB0 File Offset: 0x000331B0
		public int[] method_30()
		{
			short num = (short)2093613056;
			switch (num)
			{
			default:
			{
				num = (short)890306560;
				List<int> list;
				for (;;)
				{
					list = new List<int>();
					GClass18[] array = this.method_25(true);
					int num2 = 0;
					num = (short)621936642;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num = (short)1356136449;
							if (num != 0)
							{
								goto IL_158;
							}
							goto IL_158;
						case 1:
							goto IL_144;
						case 2:
							goto IL_158;
						case 3:
						{
							int int32_;
							if (!list.Contains(int32_))
							{
								num = (short)502792198;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_144;
						}
						case 4:
							goto IL_1D2;
						case 5:
						{
							int int32_2;
							if (!list.Contains(int32_2))
							{
								num = (short)411172873;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_8E;
						}
						case 6:
						{
							int int32_;
							list.Add(int32_);
							num = (short)286588929;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							goto IL_8E;
						case 8:
						{
							if (num2 >= array.Length)
							{
								num = (short)1213399044;
								num3 = (int)((IntPtr)num);
								continue;
							}
							GClass18 gclass = array[num2];
							int int32_ = gclass.Int32_1;
							int int32_2 = gclass.Int32_0;
							num = (short)1271988227;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 9:
						{
							int int32_2;
							list.Add(int32_2);
							num = (short)281935879;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_8E:
						num = (short)860794202;
						short num4 = num;
						num = (short)1613737306;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)1211760640;
							if (num == 0)
							{
							}
							num2++;
							num = (short)1425473536;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IL_144:
						num = (short)2065301509;
						num3 = (int)((IntPtr)num);
						continue;
						IL_158:
						num = (short)440205320;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_1D2:
				list.Sort();
				return list.ToArray();
			}
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0003519C File Offset: 0x0003339C
		public string[] method_31(string string_1)
		{
			short num = (short)1745747968;
			switch (num)
			{
			}
			DutPortsMapping dutPortsCfg;
			int num7;
			int num8;
			string[] array;
			for (;;)
			{
				Tuple<string, int, int> tuple = GClass19.smethod_15(string_1);
				dutPortsCfg = this.DutPortsCfg;
				int item = tuple.Item2;
				int item2 = tuple.Item3;
				int int_ = dutPortsCfg.method_19(item);
				GClass6 gclass = dutPortsCfg.method_31(int_, true);
				num = (short)285081609;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					bool flag;
					int num6;
					bool flag2;
					bool flag3;
					bool flag4;
					int num10;
					int num11;
					bool flag5;
					bool flag6;
					int num12;
					int num13;
					bool flag7;
					bool flag8;
					bool flag9;
					bool flag10;
					bool flag11;
					bool flag12;
					bool flag13;
					bool flag14;
					bool flag15;
					bool flag16;
					switch (num2)
					{
					case 0:
					case 20:
					case 23:
					case 24:
					case 33:
					case 36:
					case 50:
					case 53:
					case 57:
					case 60:
					case 62:
					case 64:
					case 66:
					case 67:
					case 70:
					case 71:
						goto IL_12B;
					case 1:
						if (item2 == num3)
						{
							num = (short)122421260;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2027421699;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_7E6;
					case 3:
						if (item2 == num4)
						{
							num = (short)1980497960;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1961754638;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (item2 == num5)
						{
							num = (short)551747601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0E;
					case 5:
						flag = true;
						num = (short)957939783;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (item2 == num6)
						{
							num = (short)111476788;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1266745374;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_B1F;
					case 8:
						if (item2 == num6)
						{
							num = (short)1483210773;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)698351620;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (gclass == null)
						{
							num = (short)1170997255;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num7 = gclass.method_0();
						num8 = gclass.method_3();
						int_ = dutPortsCfg.method_19(item2);
						gclass = dutPortsCfg.method_31(int_, true);
						num = (short)506200091;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						flag2 = true;
						num = (short)1452933190;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (item2 == num3)
						{
							num = (short)515964938;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1227554851;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						flag3 = true;
						num = (short)1973217938;
						short num9 = num;
						num = (short)728623762;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7E6;
						default:
							num = (short)1174732800;
							if (num == 0)
							{
							}
							num = (short)338559029;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 13:
						goto IL_B26;
					case 14:
						if (item2 == num6)
						{
							num = (short)1015808056;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)308740137;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						num = (short)2106589233;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (item2 == num4)
						{
							num = (short)261095453;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)883949576;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						flag4 = true;
						num = (short)1666973763;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					case 59:
					case 75:
						return array;
					case 19:
						array[0] = GClass18.smethod_2(num10, num11, MixedModeTags.DD);
						array[1] = GClass18.smethod_2(num10, num11, MixedModeTags.CD);
						array[2] = GClass18.smethod_2(num10, num11, MixedModeTags.DC);
						array[3] = GClass18.smethod_2(num10, num11, MixedModeTags.CC);
						num = (short)857145403;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						flag5 = true;
						num = (short)952959038;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (item == num3)
						{
							num = (short)980484096;
							num = (short)940638263;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1886978121;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						flag6 = true;
						num = (short)1714028577;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						num = (short)197525576;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (gclass == null)
						{
							num = (short)1073872909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num12 = gclass.method_0();
						num13 = gclass.method_3();
						num = (short)227409968;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						array[0] = GClass18.smethod_2(num11, num11, MixedModeTags.DD);
						array[1] = GClass18.smethod_2(num11, num11, MixedModeTags.CD);
						array[2] = GClass18.smethod_2(num11, num11, MixedModeTags.DC);
						array[3] = GClass18.smethod_2(num11, num11, MixedModeTags.CC);
						num = (short)543883315;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						flag7 = true;
						num = (short)267911218;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						if (item2 == num5)
						{
							num = (short)956301349;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B2D;
					case 31:
						if (item2 == num6)
						{
							num = (short)1306329126;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1681784879;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						flag8 = true;
						num = (short)3735616;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						array[0] = GClass18.smethod_2(num10, num10, MixedModeTags.DD);
						array[1] = GClass18.smethod_2(num10, num10, MixedModeTags.CD);
						array[2] = GClass18.smethod_2(num10, num10, MixedModeTags.DC);
						array[3] = GClass18.smethod_2(num10, num10, MixedModeTags.CC);
						num = (short)1404698642;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						if (item2 == num4)
						{
							num = (short)1480327200;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1650720799;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						flag9 = true;
						num = (short)376700994;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						flag10 = true;
						num = (short)1128529980;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						num = (short)351666177;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						flag11 = true;
						num = (short)498270265;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						if (item2 == num5)
						{
							num = (short)1699676203;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B3E;
					case 42:
						if (flag6 || flag10 || flag5 || flag2)
						{
							num = (short)1658322972;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1919746116;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						flag12 = true;
						num = (short)901316608;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						if (item == num5)
						{
							num = (short)2050424871;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12B;
					case 45:
						if (flag13 || flag12 || flag9 || flag11)
						{
							num = (short)1052442658;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B4F;
					case 46:
						goto IL_B60;
					case 47:
						if (item2 == num5)
						{
							num = (short)1574502405;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB9;
					case 48:
						if (num7 == num12)
						{
							num = (short)533135386;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4;
					case 49:
						if (item2 == num3)
						{
							num = (short)103481405;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)635502666;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
						goto IL_BCA;
					case 52:
						flag14 = true;
						num = (short)115343383;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
						if (flag15 || flag16 || flag14 || flag3)
						{
							num = (short)1457848339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)598933549;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
						num = (short)1415512129;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						flag16 = true;
						num = (short)419364900;
						num2 = (int)((IntPtr)num);
						continue;
					case 58:
						array[0] = GClass18.smethod_2(num11, num10, MixedModeTags.DD);
						array[1] = GClass18.smethod_2(num11, num10, MixedModeTags.CD);
						array[2] = GClass18.smethod_2(num11, num10, MixedModeTags.DC);
						array[3] = GClass18.smethod_2(num11, num10, MixedModeTags.CC);
						num = (short)1893793867;
						num2 = (int)((IntPtr)num);
						continue;
					case 61:
						flag15 = true;
						num = (short)107610132;
						num2 = (int)((IntPtr)num);
						continue;
					case 63:
						if (item == num6)
						{
							num = (short)1294532677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1246887980;
						num2 = (int)((IntPtr)num);
						continue;
					case 65:
						if (item2 == num3)
						{
							num = (short)2071068697;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2138570768;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
						if (flag7 || flag || flag4 || flag8)
						{
							num = (short)44826682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1280049206;
						num2 = (int)((IntPtr)num);
						continue;
					case 69:
						num = (short)1020919819;
						num2 = (int)((IntPtr)num);
						continue;
					case 72:
						if (num8 == num13)
						{
							num = (short)1806630958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4;
					case 73:
						if (item == num4)
						{
							num = (short)477298703;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1406599231;
						num2 = (int)((IntPtr)num);
						continue;
					case 74:
						if (item2 == num4)
						{
							num = (short)1733820418;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1060765702;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_A4:
					num11 = dutPortsCfg.method_33(num7, num8);
					num10 = dutPortsCfg.method_33(num12, num13);
					num3 = dutPortsCfg.method_20(num7);
					num4 = dutPortsCfg.method_20(num12);
					num6 = dutPortsCfg.method_20(num8);
					num5 = dutPortsCfg.method_20(num13);
					flag6 = false;
					flag7 = false;
					flag15 = false;
					flag13 = false;
					flag10 = false;
					flag = false;
					flag16 = false;
					flag12 = false;
					flag5 = false;
					flag4 = false;
					flag14 = false;
					flag9 = false;
					flag2 = false;
					flag8 = false;
					flag3 = false;
					flag11 = false;
					num = (short)398065686;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12B:
					array = new string[4];
					num = (short)352190506;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7E6:
					flag13 = true;
					num = (short)917831704;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_B0E:
			throw new Exception("Cannot transform parameter: " + string_1);
			IL_B1F:
			return new string[0];
			IL_B26:
			return new string[0];
			IL_B2D:
			throw new Exception("Cannot transform parameter: " + string_1);
			IL_B3E:
			throw new Exception("Cannot transform parameter: " + string_1);
			IL_B4F:
			throw new Exception("Cannot transform parameter: " + string_1);
			IL_B60:
			int num14 = dutPortsCfg.method_33(num7, num8);
			dutPortsCfg.method_20(num7);
			dutPortsCfg.method_20(num8);
			return new string[]
			{
				GClass18.smethod_2(num14, num14, MixedModeTags.DD),
				GClass18.smethod_2(num14, num14, MixedModeTags.CD),
				GClass18.smethod_2(num14, num14, MixedModeTags.DC),
				GClass18.smethod_2(num14, num14, MixedModeTags.CC)
			};
			IL_BB9:
			throw new Exception("Cannot transform parameter: " + string_1);
			IL_BCA:
			num = (short)893321217;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00035D88 File Offset: 0x00033F88
		public bool method_32()
		{
			short num;
			for (;;)
			{
				num = (short)132251648;
				if (this.method_21() <= 0)
				{
					num = (short)1826413761;
					short num2 = num;
					num = (short)1878514881;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				return true;
			}
			num = (short)910557184;
			if (num == 0)
			{
			}
			num = (short)758448129;
			if (num == 0)
			{
			}
			return false;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00035E00 File Offset: 0x00034000
		public void method_33()
		{
			short num = (short)1009516544;
			switch (num)
			{
			default:
			{
				num = (short)1374945280;
				int int_2;
				int int_3;
				int int_4;
				for (;;)
				{
					num = (short)1578500097;
					if (num != 0)
					{
					}
					int[] array = this.DutPortsCfg.method_16();
					int num2 = array.Length;
					int num3 = 0;
					num = (short)1398210561;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (num3 < num2)
							{
								num = (short)1975582728;
								num4 = (int)((IntPtr)num);
								continue;
							}
							return;
						case 1:
							goto IL_C9;
						case 2:
						{
							if (num3 == num2)
							{
								num = (short)588644356;
								num4 = (int)((IntPtr)num);
								continue;
							}
							int int_ = array[num3];
							num3++;
							this.method_35(int_2, int_3, int_4, int_);
							num = (short)1575550982;
							num4 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							goto IL_1BA;
						case 4:
						{
							num = (short)891615428;
							short num5 = num;
							num = (short)561510596;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_3;
						}
						case 5:
							return;
						case 6:
							if (num3 >= num2)
							{
								num = (short)269811717;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C9;
						case 7:
							if (num3 == num2)
							{
								num = (short)115408899;
								num4 = (int)((IntPtr)num);
								continue;
							}
							int_4 = array[num3];
							num3++;
							num = (short)634388482;
							num4 = (int)((IntPtr)num);
							continue;
						case 8:
							int_3 = array[num3];
							num3++;
							num = (short)2123300871;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_C9:
						int_2 = array[num3];
						num3++;
						num = (short)345636864;
						num4 = (int)((IntPtr)num);
					}
				}
				Block_3:
				goto IL_1C4;
				IL_1BA:
				this.method_37(int_2, int_3);
				return;
				IL_1C4:
				num = (short)537460736;
				if (num == 0)
				{
				}
				this.method_36(int_2, int_3, int_4);
				return;
			}
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00035FF0 File Offset: 0x000341F0
		public void method_34(string string_1)
		{
			short num = (short)2123825152;
			switch (num)
			{
			default:
			{
				num = (short)1595211776;
				string message;
				for (;;)
				{
					Tuple<string, int, int> tuple = GClass19.smethod_15(string_1);
					DutPortsMapping dutPortsCfg = this.DutPortsCfg;
					int item = tuple.Item2;
					int item2 = tuple.Item3;
					int int_ = dutPortsCfg.method_19(item);
					GClass6 gclass = dutPortsCfg.method_31(int_, true);
					int num2 = gclass.method_0();
					int num3 = gclass.method_3();
					int_ = dutPortsCfg.method_19(item2);
					GClass6 gclass2 = dutPortsCfg.method_31(int_, true);
					int num4 = gclass2.method_0();
					int num5 = gclass2.method_3();
					Tuple<string, Complex[]>[] array = null;
					num = (short)1085276163;
					int num6 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num6)
						{
						case 0:
						case 6:
							num = (short)59310081;
							num6 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							int num7;
							Tuple<string, Complex[]>[] array2;
							if (num7 >= array2.Length)
							{
								num = (short)289669133;
								num6 = (int)((IntPtr)num);
								continue;
							}
							Tuple<string, Complex[]> tuple2 = array2[num7];
							this.method_16(new GClass18(tuple2.Item1, tuple2.Item2), false);
							num7++;
							num = (short)312934400;
							num6 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						case 14:
							num = (short)670105605;
							num6 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							num = (short)38400386;
							short num8 = num;
							num = (short)1736241538;
							switch ((num8 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_156;
							default:
								num = (short)340852737;
								if (num == 0)
								{
								}
								num = (short)701759488;
								if (num == 0)
								{
								}
								if (num2 == num4)
								{
									num = (short)845021191;
									num6 = (int)((IntPtr)num);
									continue;
								}
								goto IL_5E;
							}
							break;
						}
						case 4:
							goto IL_355;
						case 5:
						{
							if (array == null)
							{
								num = (short)1926365192;
								num6 = (int)((IntPtr)num);
								continue;
							}
							Tuple<string, Complex[]>[] array2 = array;
							int num7 = 0;
							num = (short)1978925062;
							num6 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							num = (short)1433468940;
							num6 = (int)((IntPtr)num);
							continue;
						case 8:
							goto IL_156;
						case 9:
						{
							int int_2 = dutPortsCfg.method_33(num2, num3);
							int int_3 = dutPortsCfg.method_20(num2);
							int int_4 = dutPortsCfg.method_20(num3);
							array = this.method_38(int_2, int_3, int_4, string_1);
							num = (short)633733134;
							num6 = (int)((IntPtr)num);
							continue;
						}
						case 10:
							message = string.Format("Cannot transform single-ended parameter {0} from mixed-mode parameters.", string_1);
							num = (short)525598724;
							num6 = (int)((IntPtr)num);
							continue;
						case 11:
							if (!string.IsNullOrWhiteSpace(string_1))
							{
								num = (short)1934753802;
								num6 = (int)((IntPtr)num);
								continue;
							}
							goto IL_355;
						case 12:
							if (num3 == num5)
							{
								num = (short)289603593;
								num6 = (int)((IntPtr)num);
								continue;
							}
							goto IL_5E;
						case 13:
							return;
						}
						break;
						IL_5E:
						int int_5 = dutPortsCfg.method_33(num2, num3);
						int int_6 = dutPortsCfg.method_33(num4, num5);
						int int_7 = dutPortsCfg.method_20(num2);
						int int_8 = dutPortsCfg.method_20(num4);
						int int_9 = dutPortsCfg.method_20(num3);
						int int_10 = dutPortsCfg.method_20(num5);
						array = this.method_39(int_5, int_6, int_7, int_8, int_9, int_10, string_1);
						num = (short)1134362626;
						num6 = (int)((IntPtr)num);
						continue;
						IL_156:
						message = "Cannot transform single-ended parameters from mixed-mode parameters.";
						num = (short)306511883;
						num6 = (int)((IntPtr)num);
					}
				}
				IL_355:
				throw new Exception(message);
			}
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0003635C File Offset: 0x0003455C
		private void method_35(int int_0, int int_1, int int_2, int int_3)
		{
			short num = (short)1361641472;
			switch (num)
			{
			default:
				num = (short)1002831872;
				for (;;)
				{
					DutPortsMapping dutPortsCfg = this.DutPortsCfg;
					num = (short)1303117824;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1665629849;
							short num3 = num;
							num = (short)1725464217;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_2DD;
							default:
								num = (short)995688448;
								if (num == 0)
								{
								}
								if (dutPortsCfg.method_37(int_0, int_2))
								{
									num = (short)663224324;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_208;
							}
							break;
						}
						case 1:
							if (dutPortsCfg.method_37(int_1, int_3))
							{
								num = (short)1666318346;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_208;
						case 2:
							return;
						case 3:
							num = (short)547815433;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)859242497;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_2DD;
						case 6:
						case 11:
							num = (short)2044919820;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (!dutPortsCfg.method_37(int_0, int_2))
							{
								num = (short)1623654414;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						case 8:
							if (dutPortsCfg.method_37(int_0, int_2))
							{
								num = (short)152633347;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15F;
						case 9:
							if (!dutPortsCfg.method_37(int_1, int_3))
							{
								num = (short)1343815685;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15F;
						case 10:
						{
							int int_4 = dutPortsCfg.method_33(int_0, int_2);
							int int_5 = dutPortsCfg.method_33(int_1, int_3);
							int int_6 = dutPortsCfg.method_20(int_0);
							int int_7 = dutPortsCfg.method_20(int_1);
							int int_8 = dutPortsCfg.method_20(int_2);
							int int_9 = dutPortsCfg.method_20(int_3);
							Tuple<string, Complex[]>[] array = this.method_39(int_4, int_5, int_6, int_7, int_8, int_9, null);
							int num4 = 0;
							num = (short)1897725963;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
						{
							Tuple<string, Complex[]>[] array;
							int num4;
							if (num4 >= array.Length)
							{
								num = (short)547487746;
								num2 = (int)((IntPtr)num);
								continue;
							}
							Tuple<string, Complex[]> tuple = array[num4];
							this.method_16(new GClass18(tuple.Item1, tuple.Item2), false);
							num4++;
							num = (short)844562438;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 13:
							goto IL_2F4;
						case 14:
							num = (short)38731791;
							num2 = (int)((IntPtr)num);
							continue;
						case 15:
							if (dutPortsCfg.method_37(int_1, int_3))
							{
								num = (short)715522061;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						}
						break;
						IL_15F:
						num = (short)76087303;
						num2 = (int)((IntPtr)num);
						continue;
						IL_208:
						num = (short)2031026184;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_2DD:
				num = (short)1458438145;
				if (num == 0)
				{
				}
				throw new NotImplementedException();
				IL_2F4:
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00036664 File Offset: 0x00034864
		private void method_36(int int_0, int int_1, int int_2)
		{
			short num;
			for (;;)
			{
				num = (short)942735360;
				if (this.DutPortsCfg.method_37(int_0, int_2))
				{
					num = (short)548122754;
					short num2 = num;
					num = (short)1150267522;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				return;
			}
			num = (short)2010316801;
			if (num == 0)
			{
			}
			num = (short)726466560;
			if (num == 0)
			{
			}
			this.method_37(int_0, int_2);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000366E8 File Offset: 0x000348E8
		private void method_37(int int_0, int int_1)
		{
			short num = (short)1617166336;
			switch (num)
			{
			}
			for (;;)
			{
				DutPortsMapping dutPortsCfg = this.DutPortsCfg;
				num = (short)590348289;
				if (num != 0)
				{
				}
				num = (short)1351024640;
				num = (short)413728773;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						int num3;
						Tuple<string, Complex[]>[] array;
						if (num3 >= array.Length)
						{
							num = (short)1626996740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<string, Complex[]> tuple = array[num3];
						this.method_16(new GClass18(tuple.Item1, tuple.Item2), false);
						num3++;
						num = (short)1446248450;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 3:
						num = (short)238551041;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return;
					case 5:
					{
						num = (short)2108417431;
						short num4 = num;
						num = (short)1700849047;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)629735424;
							if (num == 0)
							{
							}
							if (dutPortsCfg.method_37(int_0, int_1))
							{
								int int_2 = dutPortsCfg.method_33(int_0, int_1);
								int int_3 = dutPortsCfg.method_20(int_0);
								int int_4 = dutPortsCfg.method_20(int_1);
								Tuple<string, Complex[]>[] array = this.method_38(int_2, int_3, int_4, null);
								int num3 = 0;
								num = (short)1867186179;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						num = (short)665452544;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0003687C File Offset: 0x00034A7C
		private Tuple<string, Complex[]>[] method_38(int int_0, int int_1, int int_2, string string_1 = null)
		{
			short num = (short)1130758144;
			switch (num)
			{
			}
			List<Tuple<string, Complex[]>> list;
			for (;;)
			{
				string text = string.Format("Sdd{0}{1}", int_0, int_0);
				num = (short)1090256961;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string text2;
					string text3;
					string text4;
					bool flag;
					string text5;
					bool flag2;
					string text6;
					bool flag3;
					string text7;
					bool flag4;
					string text8;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_757;
					case 1:
					{
						if (!this.method_26(new string[]
						{
							text,
							text2,
							text3,
							text4
						}))
						{
							num = (short)73924636;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = this.method_28(text, true);
						GClass18 gclass2 = this.method_28(text2, true);
						GClass18 gclass3 = this.method_28(text3, true);
						GClass18 gclass4 = this.method_28(text4, true);
						int int32_ = gclass.Int32_2;
						Complex[] array = null;
						Complex[] array2 = null;
						Complex[] array3 = null;
						Complex[] array4 = null;
						num = (short)215875609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)687013902;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						flag = true;
						num = (short)1303248958;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						string a = string_1.ToUpper().Trim();
						if (a == text5)
						{
							flag2 = true;
						}
						if (a == text6)
						{
							flag3 = true;
						}
						if (a == text7)
						{
							flag4 = true;
						}
						if (a == text8)
						{
							num = (short)1651441667;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_396;
					}
					case 5:
						if (flag)
						{
							num = (short)366018592;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D1F;
					case 6:
						goto IL_8F7;
					case 7:
						num = (short)488964130;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (int_2 <= 9)
						{
							num = (short)859701293;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84D;
					case 9:
						goto IL_51D;
					case 10:
					case 62:
						goto IL_396;
					case 11:
					{
						Complex[] array2;
						list.Add(new Tuple<string, Complex[]>(text6, array2));
						num = (short)1669136410;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (flag3)
						{
							num = (short)2031635;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E1;
					case 13:
					{
						Complex[] array3;
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array3[num3] = (-complex + right - right2 + right3) * 0.5;
						num = (short)1286864896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (int_2 > 9)
						{
							num = (short)74448927;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28D;
					case 15:
						goto IL_3D;
					case 16:
						goto IL_81E;
					case 17:
						goto IL_168;
					case 18:
						goto IL_421;
					case 19:
					{
						Complex[] array2;
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array2[num3] = (-complex - right + right2 + right3) * 0.5;
						num = (short)1357905989;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (flag2)
						{
							num = (short)1844903999;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_17F;
					case 21:
						goto IL_D1;
					case 22:
					{
						int int32_;
						Complex[] array = new Complex[int32_];
						num = (short)1191444536;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_D1F;
					case 24:
						if (flag4)
						{
							num = (short)1832255532;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F7;
					case 25:
					{
						num = (short)687718325;
						short num4 = num;
						num = (short)544063413;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_51D;
						default:
							num = (short)1278476288;
							if (num == 0)
							{
							}
							if (flag2)
							{
								num = (short)1939341334;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_48A;
						}
						break;
					}
					case 26:
						goto IL_606;
					case 27:
						goto IL_2D8;
					case 28:
						goto IL_D27;
					case 29:
						goto IL_84D;
					case 30:
						if (int_1 > 9)
						{
							num = (short)1580859421;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_81E;
					case 31:
						goto IL_25E;
					case 32:
					{
						Complex[] array4;
						list.Add(new Tuple<string, Complex[]>(text8, array4));
						num = (short)1685651479;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 33:
						text3 = string.Format("Sdc{0}_{1}", int_0, int_0);
						num = (short)1730740264;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						if (int_2 > 9)
						{
							num = (short)245694514;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_76E;
					case 35:
					case 58:
						num = (short)1696530487;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						goto IL_76E;
					case 37:
						if (flag4)
						{
							num = (short)352583693;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_757;
					case 38:
						text = string.Format("Sdd{0}_{1}", int_0, int_0);
						num = (short)2114715675;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						if (flag2)
						{
							num = (short)1123352628;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_61D;
					case 40:
						goto IL_88;
					case 41:
						goto IL_332;
					case 42:
						goto IL_3E8;
					case 43:
					{
						int int32_;
						Complex[] array2 = new Complex[int32_];
						num = (short)814284817;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 44:
					{
						int int32_;
						Complex[] array3 = new Complex[int32_];
						num = (short)1440743430;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 45:
						num = (short)2143354910;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
						if (string.IsNullOrWhiteSpace(string_1))
						{
							num = (short)680591417;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1496907780;
						num2 = (int)((IntPtr)num);
						continue;
					case 47:
						text4 = string.Format("Scc{0}_{1}", int_0, int_0);
						num = (short)149618706;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						goto IL_61D;
					case 49:
						if (flag3)
						{
							num = (short)1150877707;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_606;
					case 50:
						goto IL_567;
					case 51:
						text2 = string.Format("Scd{0}_{1}", int_0, int_0);
						num = (short)1079181321;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
					{
						Complex[] array;
						list.Add(new Tuple<string, Complex[]>(text5, array));
						num = (short)952369200;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
						if (int_2 <= 9)
						{
							num = (short)1081802759;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_567;
					case 54:
						if (int_0 > 9)
						{
							num = (short)1520238643;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_51D;
					case 55:
					{
						int int32_;
						if (num3 >= int32_)
						{
							num = (short)1830289482;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass;
						Complex complex = gclass.method_8(num3);
						GClass18 gclass2;
						Complex right = gclass2.method_8(num3);
						GClass18 gclass3;
						Complex right2 = gclass3.method_8(num3);
						GClass18 gclass4;
						Complex right3 = gclass4.method_8(num3);
						num = (short)746913812;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
						goto IL_48A;
					case 57:
						flag2 = true;
						flag3 = true;
						flag4 = true;
						flag = true;
						num = (short)1829044234;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						if (int_0 > 9)
						{
							num = (short)1643184175;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_421;
					case 60:
						if (flag)
						{
							num = (short)1767047236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3E8;
					case 61:
					{
						int int32_;
						Complex[] array4 = new Complex[int32_];
						num = (short)1722220585;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 63:
					{
						Complex[] array;
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array[num3] = (complex + right + right2 + right3) * 0.5;
						num = (short)1980170312;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 64:
						num = (short)446627841;
						if (num == 0)
						{
						}
						if (flag)
						{
							num = (short)990314557;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_332;
					case 65:
						if (int_0 > 9)
						{
							num = (short)1428815910;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D8;
					case 66:
						goto IL_28D;
					case 67:
						if (int_1 <= 9)
						{
							num = (short)691404802;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_25E;
					case 68:
					{
						Complex[] array4;
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array4[num3] = (complex - right - right2 + right3) * 0.5;
						num = (short)1617100842;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 69:
						goto IL_1E1;
					case 70:
						goto IL_1B2;
					case 71:
						if (int_1 > 9)
						{
							num = (short)1389887503;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B2;
					case 72:
						goto IL_17F;
					case 73:
						if (flag3)
						{
							num = (short)959053867;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_168;
					case 74:
						list = new List<Tuple<string, Complex[]>>();
						num = (short)442826791;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
						num = (short)2113601607;
						num2 = (int)((IntPtr)num);
						continue;
					case 76:
					{
						Complex[] array3;
						list.Add(new Tuple<string, Complex[]>(text7, array3));
						num = (short)855179285;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 77:
						if (flag4)
						{
							num = (short)1436090444;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D1;
					case 78:
						if (int_0 > 9)
						{
							num = (short)1263861793;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_88;
					case 79:
						if (int_1 <= 9)
						{
							num = (short)1665531979;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3D;
					}
					break;
					IL_3D:
					text5 = string.Format("S{0}_{1}", int_1, int_1);
					num = (short)1835532358;
					num2 = (int)((IntPtr)num);
					continue;
					IL_88:
					text4 = string.Format("Scc{0}{1}", int_0, int_0);
					num = (short)1688141883;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D1:
					num = (short)2074214400;
					num = (short)589299717;
					num2 = (int)((IntPtr)num);
					continue;
					IL_168:
					num = (short)1881210904;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17F:
					num = (short)322109452;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B2:
					text6 = string.Format("S{0}{1}", int_1, int_2);
					num = (short)1825177667;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E1:
					num = (short)501547045;
					num2 = (int)((IntPtr)num);
					continue;
					IL_25E:
					text6 = string.Format("S{0}_{1}", int_1, int_2);
					num = (short)384499778;
					num2 = (int)((IntPtr)num);
					continue;
					IL_28D:
					text7 = string.Format("S{0}{1}", int_2, int_1);
					num = (short)1526661128;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D8:
					text2 = string.Format("Scd{0}{1}", int_0, int_0);
					num = (short)1982922806;
					num2 = (int)((IntPtr)num);
					continue;
					IL_332:
					num3 = 0;
					num = (short)2071593018;
					num2 = (int)((IntPtr)num);
					continue;
					IL_396:
					num = (short)2098987009;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E8:
					num3++;
					num = (short)349241379;
					num2 = (int)((IntPtr)num);
					continue;
					IL_421:
					text5 = string.Format("S{0}{1}", int_1, int_1);
					num = (short)478412879;
					num2 = (int)((IntPtr)num);
					continue;
					IL_48A:
					num = (short)155254857;
					num2 = (int)((IntPtr)num);
					continue;
					IL_51D:
					text3 = string.Format("Sdc{0}{1}", int_0, int_0);
					num = (short)1074528334;
					num2 = (int)((IntPtr)num);
					continue;
					IL_567:
					text8 = string.Format("S{0}_{1}", int_2, int_2);
					num = (short)162529316;
					num2 = (int)((IntPtr)num);
					continue;
					IL_606:
					num = (short)965541965;
					num2 = (int)((IntPtr)num);
					continue;
					IL_61D:
					num = (short)1336606769;
					num2 = (int)((IntPtr)num);
					continue;
					IL_757:
					num = (short)406978620;
					num2 = (int)((IntPtr)num);
					continue;
					IL_76E:
					flag2 = false;
					flag3 = false;
					flag4 = false;
					flag = false;
					num = (short)1193148462;
					num2 = (int)((IntPtr)num);
					continue;
					IL_81E:
					text8 = string.Format("S{0}{1}", int_2, int_2);
					num = (short)1862271029;
					num2 = (int)((IntPtr)num);
					continue;
					IL_84D:
					text7 = string.Format("S{0}_{1}", int_2, int_1);
					num = (short)173604880;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8F7:
					num = (short)1685979200;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_D1F:
			return list.ToArray();
			IL_D27:
			return null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000375B4 File Offset: 0x000357B4
		private Tuple<string, Complex[]>[] method_39(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, string string_1 = null)
		{
			short num = (short)626655232;
			switch (num)
			{
			}
			List<Tuple<string, Complex[]>> list;
			for (;;)
			{
				string text = string.Format("Sdd{0}{1}", int_0, int_0);
				num = (short)2020933840;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					int num3;
					Complex[] array;
					bool flag2;
					bool flag3;
					bool flag4;
					Complex[] array2;
					int num4;
					bool flag5;
					bool flag6;
					Complex[] array3;
					bool flag7;
					Complex[] array4;
					string text2;
					string text3;
					string text4;
					Complex[] array5;
					bool flag8;
					bool flag9;
					string text5;
					Complex[] array6;
					GClass18 gclass;
					GClass18 gclass2;
					GClass18 gclass3;
					GClass18 gclass4;
					bool flag10;
					string text6;
					Complex[] array7;
					bool flag11;
					string text7;
					bool flag12;
					bool flag13;
					string text8;
					Complex[] array8;
					bool flag14;
					bool flag15;
					string text9;
					Complex[] array9;
					string text10;
					bool flag16;
					string text11;
					Complex[] array10;
					string text12;
					string text13;
					string text14;
					string text15;
					string text16;
					Complex[] array11;
					Complex[] array12;
					string text17;
					string text18;
					string text19;
					string text20;
					string text21;
					string text22;
					GClass18 gclass5;
					GClass18 gclass6;
					GClass18 gclass7;
					GClass18 gclass8;
					Complex[] array13;
					Complex[] array14;
					GClass18 gclass9;
					GClass18 gclass10;
					GClass18 gclass11;
					GClass18 gclass12;
					string text23;
					string text24;
					string text25;
					string text26;
					Complex[] array15;
					Complex[] array16;
					string text27;
					string text28;
					string text29;
					string text30;
					GClass18 gclass13;
					GClass18 gclass14;
					GClass18 gclass15;
					GClass18 gclass16;
					string text31;
					string text32;
					switch (num2)
					{
					case 0:
						if (int_2 > 9)
						{
							num = (short)156434760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_136B;
					case 1:
						if (flag)
						{
							num = (short)967180490;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D04;
					case 2:
						goto IL_56C;
					case 3:
						if (int_3 > 9)
						{
							num = (short)332923079;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1811;
					case 4:
						if (int_5 > 9)
						{
							num = (short)653787341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E4;
					case 5:
						if (int_4 > 9)
						{
							num = (short)1218511148;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_226D;
					case 6:
						if (int_2 <= 9)
						{
							num = (short)663945539;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1930;
					case 7:
						goto IL_82B;
					case 8:
						goto IL_28E3;
					case 9:
						array = new Complex[num3];
						num = (short)646643762;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_2506;
					case 11:
						if (int_3 > 9)
						{
							num = (short)529858854;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2083;
					case 12:
						goto IL_18EA;
					case 13:
						goto IL_2CC0;
					case 14:
						num = (short)1646199050;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_32DB;
					case 16:
						goto IL_2C81;
					case 17:
						flag2 = true;
						num = (short)801833248;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (flag3)
						{
							num = (short)1298006388;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19C;
					case 19:
						if (flag4)
						{
							num = (short)778633282;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_265F;
					case 20:
					{
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array2[num4] = (-complex - right + right2 + right3) * 0.5;
						num = (short)1094582591;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						if (int_0 <= 9)
						{
							num = (short)923402545;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CF1;
					case 22:
						if (flag4 || flag2 || flag5 || flag6)
						{
							num = (short)1638269126;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_161F;
					case 23:
						if (flag3)
						{
							num = (short)1403781237;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E14;
					case 24:
						array3 = new Complex[num3];
						num = (short)955908360;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						goto IL_85D;
					case 26:
						num = (short)1492058113;
						if (num != 0)
						{
							goto IL_1B5A;
						}
						goto IL_1B5A;
					case 27:
						num = (short)942145723;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (flag7)
						{
							num = (short)1510080707;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_32DB;
					case 29:
						if (flag5)
						{
							num = (short)1316683939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AB;
					case 30:
						if (int_3 <= 9)
						{
							num = (short)1455358304;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DE3;
					case 31:
						goto IL_29F2;
					case 32:
						goto IL_2A76;
					case 33:
						if (flag)
						{
							num = (short)750649513;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27BE;
					case 34:
					{
						Complex complex2;
						Complex right4;
						Complex right5;
						Complex right6;
						array4[num4] = (complex2 - right4 - right5 + right6) * 0.5;
						num = (short)636813408;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 35:
						goto IL_17D3;
					case 36:
						num = (short)1735393471;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
					{
						string b;
						if (text2 == b)
						{
							num = (short)429916458;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2648;
					}
					case 38:
						if (int_4 <= 9)
						{
							num = (short)1727725807;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_274B;
					case 39:
					{
						string b;
						if (text3 == b)
						{
							num = (short)1127219511;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1509;
					}
					case 40:
						num = (short)722141550;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						goto IL_214A;
					case 42:
						if (int_0 > 9)
						{
							num = (short)2024669248;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6B3;
					case 43:
						goto IL_197B;
					case 44:
						if (int_4 <= 9)
						{
							num = (short)749207753;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E16;
					case 45:
						num = (short)748683268;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
					case 254:
						goto IL_1509;
					case 47:
						num = (short)492044464;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						goto IL_2BEE;
					case 49:
						list.Add(new Tuple<string, Complex[]>(text4, array5));
						num = (short)1733296285;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						goto IL_2DCC;
					case 51:
						if (flag8)
						{
							num = (short)275513611;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F29;
					case 52:
						if (flag9)
						{
							num = (short)1113588009;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F12;
					case 53:
						if (int_4 > 9)
						{
							num = (short)1644560392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1577;
					case 54:
						goto IL_1CB6;
					case 55:
						flag5 = true;
						num = (short)154992642;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						if (flag2)
						{
							num = (short)524222826;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_139C;
					case 57:
						goto IL_19C6;
					case 58:
						num = (short)2002911450;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						if (int_2 <= 9)
						{
							num = (short)1945043002;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2988;
					case 60:
						goto IL_621;
					case 61:
						goto IL_FD3;
					case 62:
						if (int_0 <= 9)
						{
							num = (short)587596139;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D5C;
					case 63:
						goto IL_256D;
					case 64:
						goto IL_2873;
					case 65:
						if (int_1 > 9)
						{
							num = (short)479527192;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7E1;
					case 66:
						list.Add(new Tuple<string, Complex[]>(text5, array6));
						num = (short)1662058634;
						num2 = (int)((IntPtr)num);
						continue;
					case 67:
						num = (short)1834876981;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
					{
						string b;
						if (text5 == b)
						{
							num = (short)805699901;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2840;
					}
					case 69:
						goto IL_2E66;
					case 70:
					{
						Complex complex3 = gclass.method_8(num4);
						Complex right7 = gclass2.method_8(num4);
						Complex right8 = gclass3.method_8(num4);
						Complex right9 = gclass4.method_8(num4);
						num = (short)248053970;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 71:
						goto IL_2F29;
					case 72:
						goto IL_2F12;
					case 73:
						flag10 = true;
						num = (short)1757151528;
						num2 = (int)((IntPtr)num);
						continue;
					case 74:
						list.Add(new Tuple<string, Complex[]>(text6, array7));
						num = (short)944963931;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
						if (int_5 > 9)
						{
							num = (short)1105658240;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F74;
					case 76:
						flag11 = true;
						num = (short)1783300368;
						num2 = (int)((IntPtr)num);
						continue;
					case 77:
						goto IL_D85;
					case 78:
						goto IL_9FC;
					case 79:
						if (int_4 > 9)
						{
							num = (short)1059455059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E66;
					case 80:
						if (flag8)
						{
							num = (short)1375600837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18B1;
					case 81:
						goto IL_732;
					case 82:
						goto IL_2E14;
					case 83:
						goto IL_2DE3;
					case 84:
						if (flag5)
						{
							num = (short)571801609;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DCC;
					case 85:
						goto IL_259F;
					case 86:
						list.Add(new Tuple<string, Complex[]>(text7, array2));
						num = (short)275972157;
						num2 = (int)((IntPtr)num);
						continue;
					case 87:
						goto IL_2D5C;
					case 88:
						if (flag12)
						{
							num = (short)1134166231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BA7;
					case 89:
						if (int_1 <= 9)
						{
							num = (short)1467547840;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2913;
					case 90:
						goto IL_185;
					case 91:
						goto IL_2CF1;
					case 92:
						if (int_2 > 9)
						{
							num = (short)1704853635;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CC0;
					case 93:
						if (flag3 || flag10 || flag || flag13)
						{
							num = (short)2073886747;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C81;
					case 94:
						if (int_1 <= 9)
						{
							num = (short)1682375012;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D9C;
					case 95:
					case 258:
						num = (short)391970957;
						num2 = (int)((IntPtr)num);
						continue;
					case 96:
						goto IL_24F;
					case 97:
						goto IL_166E;
					case 98:
						if (int_4 <= 9)
						{
							num = (short)379322413;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BDC;
					case 99:
						if (int_3 <= 9)
						{
							num = (short)754188497;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2BEE;
					case 100:
					{
						Complex complex3;
						Complex right7;
						Complex right8;
						Complex right9;
						array7[num4] = (complex3 + right7 + right8 + right9) * 0.5;
						num = (short)1815478298;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 101:
						num = (short)1807352037;
						num2 = (int)((IntPtr)num);
						continue;
					case 102:
						if (int_3 <= 9)
						{
							num = (short)95420627;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D1B;
					case 103:
						if (flag7)
						{
							num = (short)727056619;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C44;
					case 104:
						list.Add(new Tuple<string, Complex[]>(text8, array8));
						num = (short)595460181;
						num2 = (int)((IntPtr)num);
						continue;
					case 105:
						if (flag14)
						{
							num = (short)522387764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4B2;
					case 106:
						if (flag8 || flag9 || flag11 || flag12)
						{
							num = (short)8782137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BA7;
					case 107:
						if (int_1 > 9)
						{
							num = (short)1684078894;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26D7;
					case 108:
						if (int_2 > 9)
						{
							num = (short)1215496240;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A76;
					case 109:
						flag = true;
						num = (short)1679622492;
						num2 = (int)((IntPtr)num);
						continue;
					case 110:
						if (int_1 > 9)
						{
							num = (short)1389559923;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27D5;
					case 111:
						if (int_0 <= 9)
						{
							num = (short)745996335;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29F2;
					case 112:
						goto IL_1F2D;
					case 113:
						if (flag15)
						{
							num = (short)1901068362;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6F9;
					case 114:
						goto IL_2988;
					case 115:
						goto IL_A6D;
					case 116:
						if (int_1 <= 9)
						{
							num = (short)1633746958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1901;
					case 117:
						list.Add(new Tuple<string, Complex[]>(text9, array9));
						num = (short)1495597138;
						num2 = (int)((IntPtr)num);
						continue;
					case 118:
						goto IL_2913;
					case 119:
						if (int_2 <= 9)
						{
							num = (short)1264779331;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28E3;
					case 120:
					{
						string b;
						if (text10 == b)
						{
							num = (short)1781006353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FEA;
					}
					case 121:
						if (int_1 <= 9)
						{
							num = (short)1528955108;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2873;
					case 122:
						goto IL_2840;
					case 123:
						goto IL_21E9;
					case 124:
						if (flag16)
						{
							num = (short)1539375336;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_152F;
					case 125:
						if (flag9)
						{
							num = (short)204013617;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_244F;
					case 126:
						goto IL_27D5;
					case 127:
						goto IL_27BE;
					case 128:
						goto IL_161F;
					case 129:
						if (flag6)
						{
							num = (short)260440355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2676;
					case 130:
					{
						string b;
						if (text11 == b)
						{
							num = (short)1634337019;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_23C7;
					}
					case 131:
						goto IL_274B;
					case 132:
						array10 = new Complex[num3];
						num = (short)191365419;
						num2 = (int)((IntPtr)num);
						continue;
					case 133:
					{
						string b;
						if (text4 == b)
						{
							num = (short)878903670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_64F;
					}
					case 134:
						goto IL_26D7;
					case 135:
						if (flag3 || flag10 || flag || flag13)
						{
							num = (short)55312668;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12C2;
					case 136:
						array7 = new Complex[num3];
						num = (short)2121990498;
						num2 = (int)((IntPtr)num);
						continue;
					case 137:
						goto IL_2676;
					case 138:
						goto IL_265F;
					case 139:
						goto IL_2648;
					case 140:
						array8 = new Complex[num3];
						num = (short)423428261;
						num2 = (int)((IntPtr)num);
						continue;
					case 141:
						if (num4 >= num3)
						{
							num = (short)770572463;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)428867690;
						num2 = (int)((IntPtr)num);
						continue;
					case 142:
						if (flag6)
						{
							num = (short)1897464140;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B92;
					case 143:
						goto IL_912;
					case 144:
						goto IL_101D;
					case 145:
						if (int_3 > 9)
						{
							num = (short)888733967;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2321;
					case 146:
						if (flag10)
						{
							num = (short)1986986088;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_259F;
					case 147:
						goto IL_171E;
					case 148:
						goto IL_1ECB;
					case 149:
					{
						string b;
						if (text12 == b)
						{
							num = (short)827982054;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_256D;
					}
					case 150:
						goto IL_B31;
					case 151:
						num = (short)539492690;
						num2 = (int)((IntPtr)num);
						continue;
					case 152:
						num = (short)79953931;
						num2 = (int)((IntPtr)num);
						continue;
					case 153:
						if (flag12)
						{
							num = (short)1146487118;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2506;
					case 154:
						if (!this.method_26(new string[]
						{
							text13,
							text14,
							text15,
							text16
						}))
						{
							num = (short)1825964368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass = this.method_28(text13, true);
						gclass2 = this.method_28(text14, true);
						gclass3 = this.method_28(text15, true);
						gclass4 = this.method_28(text16, true);
						num3 = gclass.Int32_2;
						num = (short)1343095098;
						num2 = (int)((IntPtr)num);
						continue;
					case 155:
						goto IL_DE7;
					case 156:
						goto IL_1789;
					case 157:
						goto IL_244F;
					case 158:
					{
						Complex complex4;
						Complex right10;
						Complex right11;
						Complex right12;
						array9[num4] = (complex4 + right10 + right11 + right12) * 0.5;
						num = (short)1607074034;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 159:
						goto IL_8B0;
					case 160:
						if (flag15 || flag7 || flag14 || flag16)
						{
							num = (short)1815019888;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BDE;
					case 161:
						goto IL_23C7;
					case 162:
						if (flag8 || flag9 || flag11 || flag12)
						{
							num = (short)370737368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F2B;
					case 163:
					{
						Complex complex2;
						Complex right4;
						Complex right5;
						Complex right6;
						array[num4] = (-complex2 - right4 + right5 + right6) * 0.5;
						num = (short)1280967039;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 164:
						goto IL_2321;
					case 165:
						goto IL_13FF;
					case 166:
						goto IL_1470;
					case 167:
						flag12 = true;
						num = (short)1255801136;
						num2 = (int)((IntPtr)num);
						continue;
					case 168:
						flag15 = true;
						num = (short)767033356;
						num2 = (int)((IntPtr)num);
						continue;
					case 169:
					{
						Complex complex4;
						Complex right10;
						Complex right11;
						Complex right12;
						array11[num4] = (-complex4 - right10 + right11 + right12) * 0.5;
						num = (short)864616575;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 170:
						goto IL_226D;
					case 171:
					{
						Complex complex2;
						Complex right4;
						Complex right5;
						Complex right6;
						array12[num4] = (-complex2 + right4 - right5 + right6) * 0.5;
						num = (short)1528889472;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 172:
						goto IL_3B8E;
					case 173:
						if (flag13)
						{
							num = (short)1048904047;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12C2;
					case 174:
						if (flag10)
						{
							num = (short)733938008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21E9;
					case 175:
						list = new List<Tuple<string, Complex[]>>();
						num = (short)714539059;
						num2 = (int)((IntPtr)num);
						continue;
					case 176:
						if (int_1 > 9)
						{
							num = (short)691011615;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_116E;
					case 177:
						if (flag4 || flag2 || flag5 || flag6)
						{
							num = (short)913965237;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_214A;
					case 178:
						goto IL_3B90;
					case 179:
						num = (short)1192624463;
						num2 = (int)((IntPtr)num);
						continue;
					case 180:
						list.Add(new Tuple<string, Complex[]>(text17, array));
						num = (short)220332276;
						num2 = (int)((IntPtr)num);
						continue;
					case 181:
						num = (short)612303052;
						num2 = (int)((IntPtr)num);
						continue;
					case 182:
						if (flag3)
						{
							num = (short)2116223134;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1685;
					case 183:
						goto IL_2083;
					case 184:
					{
						string b;
						if (text18 == b)
						{
							num = (short)1927741750;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B3;
					}
					case 185:
						goto IL_3B92;
					case 186:
						num = (short)2083455121;
						num2 = (int)((IntPtr)num);
						continue;
					case 187:
						if (!this.method_26(new string[]
						{
							text19,
							text20,
							text21,
							text22
						}))
						{
							num = (short)34537644;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass5 = this.method_28(text19, true);
						gclass6 = this.method_28(text20, true);
						gclass7 = this.method_28(text21, true);
						gclass8 = this.method_28(text22, true);
						num3 = gclass5.Int32_2;
						num = (short)139001872;
						num2 = (int)((IntPtr)num);
						continue;
					case 188:
						goto IL_3C;
					case 189:
						if (flag16)
						{
							num = (short)370016620;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CB6;
					case 190:
						goto IL_1F74;
					case 191:
						if (int_3 > 9)
						{
							num = (short)1033503044;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F2D;
					case 192:
						num = (short)1757479138;
						num2 = (int)((IntPtr)num);
						continue;
					case 193:
						if (int_0 > 9)
						{
							num = (short)1826488407;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1ECB;
					case 194:
					{
						string b;
						if (text8 == b)
						{
							num = (short)1400373321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EC2;
					}
					case 195:
					{
						num = (short)1678719227;
						short num5 = num;
						num = (short)665139451;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_A31;
						default:
						{
							num = (short)2129199104;
							if (num == 0)
							{
							}
							Complex complex3;
							Complex right7;
							Complex right8;
							Complex right9;
							array13[num4] = (complex3 - right7 - right8 + right9) * 0.5;
							num = (short)1174536207;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 196:
					{
						string b;
						if (text7 == b)
						{
							num = (short)147849292;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12AB;
					}
					case 197:
					{
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array14[num4] = (complex + right + right2 + right3) * 0.5;
						num = (short)196346081;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 198:
					{
						Complex complex2 = gclass9.method_8(num4);
						Complex right4 = gclass10.method_8(num4);
						Complex right5 = gclass11.method_8(num4);
						Complex right6 = gclass12.method_8(num4);
						num = (short)202047791;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 199:
						goto IL_1D1B;
					case 200:
						goto IL_1D04;
					case 201:
						num = (short)1466171397;
						num2 = (int)((IntPtr)num);
						continue;
					case 202:
						array11 = new Complex[num3];
						num = (short)1191641288;
						num2 = (int)((IntPtr)num);
						continue;
					case 203:
						if (flag15 || flag7 || flag14 || flag16)
						{
							num = (short)1663303750;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CB6;
					case 204:
						if (!this.method_26(new string[]
						{
							text23,
							text24,
							text25,
							text26
						}))
						{
							num = (short)2114650428;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass9 = this.method_28(text23, true);
						gclass10 = this.method_28(text24, true);
						gclass11 = this.method_28(text25, true);
						gclass12 = this.method_28(text26, true);
						num3 = gclass9.Int32_2;
						num = (short)2097086505;
						num2 = (int)((IntPtr)num);
						continue;
					case 205:
						goto IL_1BDC;
					case 206:
						if (flag13)
						{
							num = (short)1422065796;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E47;
					case 207:
						goto IL_1BA7;
					case 208:
						if (int_0 <= 9)
						{
							num = (short)2098266419;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_127D;
					case 209:
						num = (short)208076908;
						num2 = (int)((IntPtr)num);
						continue;
					case 210:
						if (flag15)
						{
							num = (short)88277092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B5A;
					case 211:
						num = (short)1261371395;
						num2 = (int)((IntPtr)num);
						continue;
					case 212:
						num = (short)761200926;
						num2 = (int)((IntPtr)num);
						continue;
					case 213:
						num = (short)964427886;
						num2 = (int)((IntPtr)num);
						continue;
					case 214:
						if (flag5)
						{
							num = (short)1982660788;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_163C;
					case 215:
					{
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array15[num4] = (-complex + right - right2 + right3) * 0.5;
						num = (short)193462479;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 216:
						num = (short)1408827677;
						num2 = (int)((IntPtr)num);
						continue;
					case 217:
						flag8 = true;
						num = (short)653852732;
						num2 = (int)((IntPtr)num);
						continue;
					case 218:
						if (int_5 > 9)
						{
							num = (short)516948082;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13B3;
					case 219:
					{
						if (string.IsNullOrWhiteSpace(string_1))
						{
							num = (short)1801650557;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string b = string_1.ToUpper().Trim();
						num = (short)1221067105;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 220:
						if (int_5 <= 9)
						{
							num = (short)56492365;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19C6;
					case 221:
						if (int_0 > 9)
						{
							num = (short)1739391249;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_197B;
					case 222:
						goto IL_1930;
					case 223:
						goto IL_1901;
					case 224:
					{
						string b;
						if (text6 == b)
						{
							num = (short)117440680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18EA;
					}
					case 225:
						goto IL_18B1;
					case 226:
						if (int_0 > 9)
						{
							num = (short)1529086070;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_16B3;
					case 227:
						goto IL_DD;
					case 228:
						num = (short)145621034;
						num2 = (int)((IntPtr)num);
						continue;
					case 229:
						if (int_0 > 9)
						{
							num = (short)1470824595;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B5;
					case 230:
						flag16 = true;
						num = (short)825688127;
						num2 = (int)((IntPtr)num);
						continue;
					case 231:
						goto IL_1811;
					case 232:
						list.Add(new Tuple<string, Complex[]>(text12, array16));
						num = (short)784597245;
						num2 = (int)((IntPtr)num);
						continue;
					case 233:
						if (flag9)
						{
							num = (short)1572471123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_17D3;
					case 234:
						if (int_1 <= 9)
						{
							num = (short)1626865947;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1789;
					case 235:
						array13 = new Complex[num3];
						num = (short)1815937336;
						num2 = (int)((IntPtr)num);
						continue;
					case 236:
						if (int_1 <= 9)
						{
							num = (short)721420389;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_171E;
					case 237:
						array2 = new Complex[num3];
						num = (short)1435435345;
						num2 = (int)((IntPtr)num);
						continue;
					case 238:
						goto IL_16B3;
					case 239:
						num = (short)861667420;
						num2 = (int)((IntPtr)num);
						continue;
					case 240:
						goto IL_F14;
					case 241:
						goto IL_133C;
					case 242:
						goto IL_1685;
					case 243:
						if (flag2)
						{
							num = (short)1105658135;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_166E;
					case 244:
						goto IL_163C;
					case 245:
						if (flag6)
						{
							num = (short)1022886059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_161F;
					case 246:
						if (flag11)
						{
							num = (short)706085101;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8DF;
					case 247:
						goto IL_F8A;
					case 248:
						array14 = new Complex[num3];
						num = (short)2037973142;
						num2 = (int)((IntPtr)num);
						continue;
					case 249:
						if (int_0 > 9)
						{
							num = (short)976683099;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13B;
					case 250:
						goto IL_1577;
					case 251:
						flag13 = true;
						num = (short)555745441;
						num2 = (int)((IntPtr)num);
						continue;
					case 252:
						num = (short)1533280331;
						num2 = (int)((IntPtr)num);
						continue;
					case 253:
						goto IL_152F;
					case 255:
					{
						Complex complex2;
						Complex right4;
						Complex right5;
						Complex right6;
						array6[num4] = (complex2 + right4 + right5 + right6) * 0.5;
						num = (short)2112749645;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 256:
						array6 = new Complex[num3];
						num = (short)1340735495;
						num2 = (int)((IntPtr)num);
						continue;
					case 257:
						if (int_1 <= 9)
						{
							num = (short)1700593704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1470;
					case 259:
						list.Add(new Tuple<string, Complex[]>(text11, array10));
						num = (short)879231054;
						num2 = (int)((IntPtr)num);
						continue;
					case 260:
						goto IL_D23;
					case 261:
						if (flag10)
						{
							num = (short)1590558860;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13FF;
					case 262:
						goto IL_13B3;
					case 263:
						goto IL_139C;
					case 264:
						goto IL_533;
					case 265:
						goto IL_136B;
					case 266:
						if (int_1 > 9)
						{
							num = (short)680067295;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_133C;
					case 267:
						list.Add(new Tuple<string, Complex[]>(text27, array14));
						num = (short)60686407;
						num2 = (int)((IntPtr)num);
						continue;
					case 268:
						goto IL_113F;
					case 269:
						if (int_4 > 9)
						{
							num = (short)1540751417;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_120F;
					case 270:
						goto IL_12C2;
					case 271:
						goto IL_3E2;
					case 272:
						goto IL_12AB;
					case 273:
						goto IL_127D;
					case 274:
						if (flag11)
						{
							num = (short)1438253076;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B48;
					case 275:
						goto IL_AE6;
					case 276:
						if (int_1 > 9)
						{
							num = (short)2117664924;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_286;
					case 277:
						goto IL_120F;
					case 278:
						if (int_0 <= 9)
						{
							num = (short)628359490;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_119D;
					case 279:
						list.Add(new Tuple<string, Complex[]>(text10, array4));
						num = (short)1140981857;
						num2 = (int)((IntPtr)num);
						continue;
					case 280:
						goto IL_119D;
					case 281:
						goto IL_116E;
					case 282:
						if (int_0 <= 9)
						{
							num = (short)1670840532;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_113F;
					case 283:
						num = (short)1710489876;
						num2 = (int)((IntPtr)num);
						continue;
					case 284:
					{
						Complex complex4 = gclass5.method_8(num4);
						Complex right10 = gclass6.method_8(num4);
						Complex right11 = gclass7.method_8(num4);
						Complex right12 = gclass8.method_8(num4);
						num = (short)63439030;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 285:
						if (!this.method_26(new string[]
						{
							text,
							text28,
							text29,
							text30
						}))
						{
							num = (short)1586430130;
							num2 = (int)((IntPtr)num);
							continue;
						}
						gclass13 = this.method_28(text, true);
						gclass14 = this.method_28(text28, true);
						gclass15 = this.method_28(text29, true);
						gclass16 = this.method_28(text30, true);
						num3 = gclass13.Int32_2;
						num = (short)1583874340;
						num2 = (int)((IntPtr)num);
						continue;
					case 286:
						if (int_1 > 9)
						{
							num = (short)797769996;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101D;
					case 287:
						goto IL_766;
					case 288:
						goto IL_FEA;
					case 289:
						if (flag11)
						{
							num = (short)2081488982;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FD3;
					case 290:
						if (int_0 <= 9)
						{
							num = (short)1195442355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F8A;
					case 291:
						array12 = new Complex[num3];
						num = (short)1971323017;
						num2 = (int)((IntPtr)num);
						continue;
					case 292:
						goto IL_F2B;
					case 293:
						if (flag7)
						{
							num = (short)38470008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F14;
					case 294:
						goto IL_BAD;
					case 295:
						if (int_3 <= 9)
						{
							num = (short)272892156;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7A;
					case 296:
						goto IL_EC2;
					case 297:
					{
						Complex complex;
						Complex right;
						Complex right2;
						Complex right3;
						array5[num4] = (complex - right - right2 + right3) * 0.5;
						num = (short)1251737672;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 298:
						flag7 = true;
						num = (short)381878411;
						num2 = (int)((IntPtr)num);
						continue;
					case 299:
						goto IL_E47;
					case 300:
						goto IL_E16;
					case 301:
						if (int_0 <= 9)
						{
							num = (short)1884946583;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DE7;
					case 302:
						goto IL_D9C;
					case 303:
						if (flag4)
						{
							num = (short)933167359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D85;
					case 304:
						goto IL_CB1;
					case 305:
						num = (short)1645215993;
						num2 = (int)((IntPtr)num);
						continue;
					case 306:
						if (int_5 > 9)
						{
							num = (short)1869021471;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D23;
					case 307:
						num = (short)999686365;
						num2 = (int)((IntPtr)num);
						continue;
					case 308:
						list.Add(new Tuple<string, Complex[]>(text18, array3));
						num = (short)348389736;
						num2 = (int)((IntPtr)num);
						continue;
					case 309:
					{
						string b;
						if (text31 == b)
						{
							num = (short)1177485479;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CB1;
					}
					case 310:
						flag14 = true;
						num = (short)135332217;
						num2 = (int)((IntPtr)num);
						continue;
					case 311:
						flag6 = true;
						num = (short)2026373374;
						num2 = (int)((IntPtr)num);
						continue;
					case 312:
						goto IL_C44;
					case 313:
					{
						Complex complex = gclass13.method_8(num4);
						Complex right = gclass14.method_8(num4);
						Complex right2 = gclass15.method_8(num4);
						Complex right3 = gclass16.method_8(num4);
						num = (short)948502608;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 314:
						goto IL_BDE;
					case 315:
						if (int_4 <= 9)
						{
							num = (short)1557463192;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BAD;
					case 316:
						goto IL_3B9A;
					case 317:
						flag4 = true;
						num = (short)724107386;
						num2 = (int)((IntPtr)num);
						continue;
					case 318:
						num = (short)2066874368;
						num2 = (int)((IntPtr)num);
						continue;
					case 319:
						goto IL_B48;
					case 320:
						if (flag8)
						{
							num = (short)812253432;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B31;
					case 321:
						if (int_2 > 9)
						{
							num = (short)1146880222;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AE6;
					case 322:
						num = (short)796459073;
						num2 = (int)((IntPtr)num);
						continue;
					case 323:
						num = (short)21758273;
						num2 = (int)((IntPtr)num);
						continue;
					case 324:
						goto IL_5B7;
					case 325:
						if (int_1 <= 9)
						{
							num = (short)1352138965;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A6D;
					case 326:
						goto IL_A31;
					case 327:
						if (flag15)
						{
							num = (short)615186568;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E8;
					case 328:
						goto IL_683;
					case 329:
						if (flag13)
						{
							num = (short)749011203;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9FC;
					case 330:
						num = (short)545194290;
						num2 = (int)((IntPtr)num);
						continue;
					case 331:
					{
						string b;
						if (text32 == b)
						{
							num = (short)1876361325;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6E2;
					}
					case 332:
						list.Add(new Tuple<string, Complex[]>(text3, array12));
						num = (short)193527993;
						num2 = (int)((IntPtr)num);
						continue;
					case 333:
						num = (short)1361576205;
						num2 = (int)((IntPtr)num);
						continue;
					case 334:
						list.Add(new Tuple<string, Complex[]>(text31, array15));
						num = (short)638255114;
						num2 = (int)((IntPtr)num);
						continue;
					case 335:
						if (int_0 > 9)
						{
							num = (short)2087583991;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_912;
					case 336:
						goto IL_3B9C;
					case 337:
						goto IL_8DF;
					case 338:
						if (int_1 > 9)
						{
							num = (short)459931803;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8B0;
					case 339:
						array5 = new Complex[num3];
						num = (short)1055784995;
						num2 = (int)((IntPtr)num);
						continue;
					case 340:
						goto IL_397;
					case 341:
						if (flag14)
						{
							num = (short)652673383;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_85D;
					case 342:
						if (flag4)
						{
							num = (short)1474691328;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_82B;
					case 343:
						goto IL_7E1;
					case 344:
					{
						Complex complex4;
						Complex right10;
						Complex right11;
						Complex right12;
						array8[num4] = (complex4 - right10 - right11 + right12) * 0.5;
						num = (short)927858811;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 345:
						if (int_5 <= 9)
						{
							num = (short)579993930;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_766;
					case 346:
					{
						string b;
						if (text9 == b)
						{
							num = (short)2127561065;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_732;
					}
					case 347:
						goto IL_6F9;
					case 348:
						goto IL_6E2;
					case 349:
						goto IL_6B3;
					case 350:
						if (int_5 <= 9)
						{
							num = (short)784859454;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_683;
					case 351:
						goto IL_64F;
					case 352:
						num = (short)1078067279;
						num2 = (int)((IntPtr)num);
						continue;
					case 353:
					{
						string b;
						if (text27 == b)
						{
							num = (short)1991901401;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_621;
					}
					case 354:
						goto IL_5E8;
					case 355:
						if (int_5 <= 9)
						{
							num = (short)870645796;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B7;
					case 356:
						num = (short)979173483;
						num2 = (int)((IntPtr)num);
						continue;
					case 357:
					{
						string b;
						if (text17 == b)
						{
							num = (short)1747583031;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56C;
					}
					case 358:
						if (flag14)
						{
							num = (short)1590951960;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_533;
					case 359:
					{
						Complex complex3;
						Complex right7;
						Complex right8;
						Complex right9;
						array3[num4] = (-complex3 - right7 + right8 + right9) * 0.5;
						num = (short)368967705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 360:
						goto IL_4B2;
					case 361:
						flag3 = true;
						num = (short)1669988433;
						num2 = (int)((IntPtr)num);
						continue;
					case 362:
						array4 = new Complex[num3];
						num = (short)1534787847;
						num2 = (int)((IntPtr)num);
						continue;
					case 363:
						num = (short)2093809857;
						num2 = (int)((IntPtr)num);
						continue;
					case 364:
					{
						Complex complex3;
						Complex right7;
						Complex right8;
						Complex right9;
						array16[num4] = (-complex3 + right7 - right8 + right9) * 0.5;
						num = (short)635830326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 365:
						if (int_2 <= 9)
						{
							num = (short)1029046458;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3E2;
					case 366:
						if (int_0 > 9)
						{
							num = (short)1932066982;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_397;
					case 367:
					{
						Complex complex4;
						Complex right10;
						Complex right11;
						Complex right12;
						array10[num4] = (-complex4 + right10 - right11 + right12) * 0.5;
						num = (short)332333326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 368:
						num = (short)1675559066;
						num2 = (int)((IntPtr)num);
						continue;
					case 369:
						goto IL_2E4;
					case 370:
						goto IL_2B5;
					case 371:
						goto IL_286;
					case 372:
						array9 = new Complex[num3];
						num = (short)621216122;
						num2 = (int)((IntPtr)num);
						continue;
					case 373:
						if (flag2)
						{
							num = (short)845348898;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24F;
					case 374:
						flag9 = true;
						num = (short)67830111;
						num2 = (int)((IntPtr)num);
						continue;
					case 375:
						array15 = new Complex[num3];
						num = (short)1681850595;
						num2 = (int)((IntPtr)num);
						continue;
					case 376:
						num = (short)2068840448;
						list.Add(new Tuple<string, Complex[]>(text2, array13));
						num = (short)642384112;
						num2 = (int)((IntPtr)num);
						continue;
					case 377:
						goto IL_1B3;
					case 378:
						goto IL_19C;
					case 379:
						if (flag)
						{
							num = (short)22282625;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_185;
					case 380:
						goto IL_13B;
					case 381:
						flag8 = true;
						flag15 = true;
						flag3 = true;
						flag4 = true;
						flag9 = true;
						flag7 = true;
						flag10 = true;
						flag2 = true;
						flag11 = true;
						flag14 = true;
						flag = true;
						flag5 = true;
						flag12 = true;
						flag16 = true;
						flag13 = true;
						flag6 = true;
						num = (short)978255918;
						num2 = (int)((IntPtr)num);
						continue;
					case 382:
						if (flag12)
						{
							num = (short)1090322807;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DD;
					case 383:
						goto IL_AB;
					case 384:
						goto IL_7A;
					case 385:
						list.Add(new Tuple<string, Complex[]>(text32, array11));
						num = (short)1013317722;
						num2 = (int)((IntPtr)num);
						continue;
					case 386:
						if (flag16)
						{
							num = (short)53805382;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					break;
					IL_3C:
					num = (short)1596981454;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7A:
					text17 = string.Format("S{0}_{1}", int_3, int_5);
					num = (short)611844286;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AB:
					num = (short)1988231413;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DD:
					num = (short)1988166018;
					num2 = (int)((IntPtr)num);
					continue;
					IL_13B:
					text13 = string.Format("Sdd{0}{1}", int_0, int_1);
					num = (short)1240465519;
					num2 = (int)((IntPtr)num);
					continue;
					IL_185:
					num = (short)165413078;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19C:
					num = (short)1815478614;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B3:
					num = (short)1317994827;
					num2 = (int)((IntPtr)num);
					continue;
					IL_24F:
					num = (short)156565533;
					num2 = (int)((IntPtr)num);
					continue;
					IL_286:
					text27 = string.Format("S{0}{1}", int_2, int_2);
					num = (short)1361575942;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B5:
					text21 = string.Format("Sdc{0}{1}", int_1, int_0);
					num = (short)1123090521;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E4:
					text8 = string.Format("S{0}{1}", int_5, int_4);
					num = (short)2055733468;
					num2 = (int)((IntPtr)num);
					continue;
					IL_397:
					text20 = string.Format("Scd{0}{1}", int_1, int_0);
					num = (short)2012479724;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E2:
					text6 = string.Format("S{0}_{1}", int_2, int_3);
					num = (short)2103902372;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4B2:
					num = (short)616366459;
					num2 = (int)((IntPtr)num);
					continue;
					IL_533:
					num = (short)1833631745;
					num2 = (int)((IntPtr)num);
					continue;
					IL_56C:
					num = (short)528023861;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5B7:
					text3 = string.Format("S{0}_{1}", int_5, int_3);
					num = (short)402325616;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5E8:
					num = (short)1233715218;
					num2 = (int)((IntPtr)num);
					continue;
					IL_621:
					num = (short)365494496;
					num2 = (int)((IntPtr)num);
					continue;
					IL_64F:
					num = (short)1000800293;
					num2 = (int)((IntPtr)num);
					continue;
					IL_683:
					text11 = string.Format("S{0}_{1}", int_5, int_2);
					num = (short)1682047241;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6B3:
					text23 = string.Format("Sdd{0}{1}", int_1, int_1);
					num = (short)858128500;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6E2:
					num = (short)877134181;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6F9:
					num = (short)350093335;
					num2 = (int)((IntPtr)num);
					continue;
					IL_732:
					num = (short)938803268;
					num2 = (int)((IntPtr)num);
					continue;
					IL_766:
					text10 = string.Format("S{0}_{1}", int_5, int_5);
					num = (short)1288306948;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7E1:
					text19 = string.Format("Sdd{0}{1}", int_1, int_0);
					num = (short)1248854273;
					num2 = (int)((IntPtr)num);
					continue;
					IL_82B:
					num = (short)1738342633;
					num2 = (int)((IntPtr)num);
					continue;
					IL_85D:
					num = (short)1249444029;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8B0:
					text16 = string.Format("Scc{0}{1}", int_0, int_1);
					num = (short)1952842006;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8DF:
					num = (short)334102886;
					num2 = (int)((IntPtr)num);
					continue;
					IL_912:
					text30 = string.Format("Scc{0}{1}", int_0, int_0);
					num = (short)1759313941;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9FC:
					num = (short)23003278;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A31:
					array16 = new Complex[num3];
					num = (short)208470204;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A6D:
					text24 = string.Format("Scd{0}_{1}", int_1, int_1);
					num = (short)1358299262;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AE6:
					text6 = string.Format("S{0}{1}", int_2, int_3);
					num = (short)1280967021;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B31:
					num = (short)1401684295;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B48:
					num = (short)1384906840;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BAD:
					text12 = string.Format("S{0}_{1}", int_4, int_3);
					num = (short)1892286647;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BDE:
					gclass5 = null;
					gclass6 = null;
					gclass7 = null;
					gclass8 = null;
					num = (short)1393426525;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C44:
					num = (short)973275397;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CB1:
					num = (short)1623523477;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D23:
					text7 = string.Format("S{0}{1}", int_2, int_4);
					num = (short)813236343;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D85:
					num = (short)1069613429;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D9C:
					text25 = string.Format("Sdc{0}_{1}", int_1, int_1);
					num = (short)391381126;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DE7:
					text15 = string.Format("Sdc{0}_{1}", int_0, int_1);
					num = (short)1183907999;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E16:
					text4 = string.Format("S{0}_{1}", int_4, int_4);
					num = (short)1604124842;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E47:
					num = (short)135921793;
					num2 = (int)((IntPtr)num);
					continue;
					IL_EC2:
					num = (short)1070071928;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F14:
					num = (short)2008219794;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F2B:
					gclass = null;
					gclass2 = null;
					gclass3 = null;
					gclass4 = null;
					num = (short)1863385248;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F8A:
					text29 = string.Format("Sdc{0}_{1}", int_0, int_0);
					num = (short)1046806671;
					num2 = (int)((IntPtr)num);
					continue;
					IL_FD3:
					num = (short)1785528425;
					num2 = (int)((IntPtr)num);
					continue;
					IL_FEA:
					num = (short)1241710788;
					num2 = (int)((IntPtr)num);
					continue;
					IL_101D:
					text15 = string.Format("Sdc{0}{1}", int_0, int_1);
					num = (short)29032749;
					num2 = (int)((IntPtr)num);
					continue;
					IL_113F:
					text14 = string.Format("Scd{0}_{1}", int_0, int_1);
					num = (short)19202192;
					num2 = (int)((IntPtr)num);
					continue;
					IL_116E:
					text14 = string.Format("Scd{0}{1}", int_0, int_1);
					num = (short)286982426;
					num2 = (int)((IntPtr)num);
					continue;
					IL_119D:
					text16 = string.Format("Scc{0}_{1}", int_0, int_1);
					num = (short)1846083927;
					num2 = (int)((IntPtr)num);
					continue;
					IL_120F:
					text10 = string.Format("S{0}{1}", int_5, int_5);
					num = (short)339280217;
					num2 = (int)((IntPtr)num);
					continue;
					IL_127D:
					text = string.Format("Sdd{0}_{1}", int_0, int_0);
					num = (short)654704683;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12AB:
					num = (short)2114584760;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12C2:
					num = (short)1721040918;
					num2 = (int)((IntPtr)num);
					continue;
					IL_133C:
					text24 = string.Format("Scd{0}{1}", int_1, int_1);
					num = (short)851181893;
					num2 = (int)((IntPtr)num);
					continue;
					IL_136B:
					text3 = string.Format("S{0}{1}", int_5, int_3);
					num = (short)522453347;
					num2 = (int)((IntPtr)num);
					continue;
					IL_139C:
					num = (short)1960444150;
					num2 = (int)((IntPtr)num);
					continue;
					IL_13B3:
					text32 = string.Format("S{0}{1}", int_3, int_4);
					num = (short)1910767646;
					num2 = (int)((IntPtr)num);
					continue;
					IL_13FF:
					num = (short)1197735992;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1470:
					text19 = string.Format("Sdd{0}_{1}", int_1, int_0);
					num = (short)1259340116;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1509:
					num3 = 0;
					gclass13 = null;
					gclass14 = null;
					gclass15 = null;
					gclass16 = null;
					num = (short)167379106;
					num2 = (int)((IntPtr)num);
					continue;
					IL_152F:
					num = (short)1593180489;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1577:
					text18 = string.Format("S{0}{1}", int_2, int_5);
					num = (short)331546683;
					num2 = (int)((IntPtr)num);
					continue;
					IL_161F:
					num4++;
					num = (short)206373122;
					num2 = (int)((IntPtr)num);
					continue;
					IL_163C:
					num = (short)23658649;
					num2 = (int)((IntPtr)num);
					continue;
					IL_166E:
					num = (short)200474913;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1685:
					num = (short)1748697262;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16B3:
					text22 = string.Format("Scc{0}{1}", int_1, int_0);
					num = (short)83296377;
					num2 = (int)((IntPtr)num);
					continue;
					IL_171E:
					text14 = string.Format("Scd{0}_{1}", int_1, int_0);
					num = (short)2118582642;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1789:
					text26 = string.Format("Scc{0}_{1}", int_1, int_1);
					num = (short)1501823347;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17D3:
					num = (short)154271847;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1811:
					text4 = string.Format("S{0}{1}", int_4, int_4);
					num = (short)2052653100;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18B1:
					num = (short)650379316;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18EA:
					num = (short)1802764634;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1901:
					text23 = string.Format("Sdd{0}_{1}", int_1, int_1);
					num = (short)1737097457;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1930:
					text27 = string.Format("S{0}_{1}", int_2, int_2);
					num = (short)352911635;
					num2 = (int)((IntPtr)num);
					continue;
					IL_197B:
					text28 = string.Format("Scd{0}{1}", int_0, int_0);
					num = (short)718864446;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19C6:
					text8 = string.Format("S{0}_{1}", int_5, int_4);
					num = (short)981270805;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B5A:
					num = (short)1693384732;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1BA7:
					num = (short)894894283;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1BDC:
					text2 = string.Format("S{0}_{1}", int_4, int_5);
					num = (short)1268646257;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1CB6:
					num = (short)510066823;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D04:
					num = (short)1239547988;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D1B:
					text5 = string.Format("S{0}_{1}", int_3, int_3);
					num = (short)1640956135;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1ECB:
					text29 = string.Format("Sdc{0}{1}", int_0, int_0);
					num = (short)1075904802;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F2D:
					flag8 = false;
					flag15 = false;
					flag3 = false;
					flag4 = false;
					flag9 = false;
					flag7 = false;
					flag10 = false;
					flag2 = false;
					flag11 = false;
					flag14 = false;
					flag = false;
					flag5 = false;
					flag12 = false;
					flag16 = false;
					flag13 = false;
					flag6 = false;
					num = (short)1549402331;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F74:
					text31 = string.Format("S{0}{1}", int_4, int_2);
					num = (short)778698790;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2083:
					text11 = string.Format("S{0}{1}", int_5, int_2);
					num = (short)120324446;
					num2 = (int)((IntPtr)num);
					continue;
					IL_214A:
					array14 = null;
					array7 = null;
					array9 = null;
					array6 = null;
					array5 = null;
					array13 = null;
					array8 = null;
					array4 = null;
					array2 = null;
					array3 = null;
					array11 = null;
					array = null;
					array15 = null;
					array16 = null;
					array10 = null;
					array12 = null;
					num = (short)1613496640;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21E9:
					num = (short)178257953;
					num2 = (int)((IntPtr)num);
					continue;
					IL_226D:
					text2 = string.Format("S{0}{1}", int_4, int_5);
					num = (short)138215522;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2321:
					text9 = string.Format("S{0}{1}", int_3, int_2);
					num = (short)1728184419;
					num2 = (int)((IntPtr)num);
					continue;
					IL_23C7:
					num = (short)1887174695;
					num2 = (int)((IntPtr)num);
					continue;
					IL_244F:
					num = (short)1522729253;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2506:
					num = (short)586219644;
					num2 = (int)((IntPtr)num);
					continue;
					IL_256D:
					num = (short)1436942466;
					num2 = (int)((IntPtr)num);
					continue;
					IL_259F:
					num = (short)1159201011;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2648:
					num = (short)550109378;
					num2 = (int)((IntPtr)num);
					continue;
					IL_265F:
					num = (short)1171783805;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2676:
					num4 = 0;
					num = (short)827392095;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26D7:
					text26 = string.Format("Scc{0}{1}", int_1, int_1);
					num = (short)889192682;
					num2 = (int)((IntPtr)num);
					continue;
					IL_274B:
					text31 = string.Format("S{0}_{1}", int_4, int_2);
					num = (short)528941069;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27BE:
					num = (short)1802567853;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27D5:
					text25 = string.Format("Sdc{0}{1}", int_1, int_1);
					num = (short)901054558;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2840:
					num = (short)1108344965;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2873:
					text22 = string.Format("Scc{0}_{1}", int_1, int_0);
					num = (short)485884253;
					num2 = (int)((IntPtr)num);
					continue;
					IL_28E3:
					text7 = string.Format("S{0}_{1}", int_2, int_4);
					num = (short)270663930;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2913:
					text21 = string.Format("Sdc{0}_{1}", int_1, int_0);
					num = (short)1116209390;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2988:
					text18 = string.Format("S{0}_{1}", int_2, int_5);
					num = (short)1555955974;
					num2 = (int)((IntPtr)num);
					continue;
					IL_29F2:
					text13 = string.Format("Sdd{0}_{1}", int_0, int_1);
					num = (short)1259602201;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2A76:
					text5 = string.Format("S{0}{1}", int_3, int_3);
					num = (short)445710438;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2BEE:
					text9 = string.Format("S{0}_{1}", int_3, int_2);
					num = (short)685834272;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2C81:
					gclass9 = null;
					gclass10 = null;
					gclass11 = null;
					gclass12 = null;
					num = (short)1409810609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2CC0:
					text12 = string.Format("S{0}{1}", int_4, int_3);
					num = (short)435814715;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2CF1:
					text30 = string.Format("Scc{0}_{1}", int_0, int_0);
					num = (short)1595670908;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D5C:
					text28 = string.Format("Scd{0}_{1}", int_0, int_0);
					num = (short)830079124;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DCC:
					num = (short)2083783038;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DE3:
					text32 = string.Format("S{0}_{1}", int_3, int_4);
					num = (short)1768620101;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E14:
					num = (short)537198611;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E66:
					text17 = string.Format("S{0}{1}", int_3, int_5);
					num = (short)460587303;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F12:
					num = (short)1779171602;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F29:
					num = (short)577044593;
					num2 = (int)((IntPtr)num);
					continue;
					IL_32DB:
					num = (short)1611202901;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_3B8E:
			return null;
			IL_3B90:
			return null;
			IL_3B92:
			return list.ToArray();
			IL_3B9A:
			return null;
			IL_3B9C:
			return null;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0003B160 File Offset: 0x00039360
		public string[] method_40(string string_1)
		{
			short num = (short)230359040;
			switch (num)
			{
			}
			string[] result;
			for (;;)
			{
				Tuple<string, int, int> tuple = GClass19.smethod_15(string_1);
				MixedModeTags mixedModeTags = (MixedModeTags)Enum.Parse(typeof(MixedModeTags), tuple.Item1.ToUpper());
				int int_ = tuple.Item2;
				int int_2 = tuple.Item3;
				result = null;
				DutPortsMapping dutPortsCfg = this.DutPortsCfg;
				num = (short)1617952784;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (mixedModeTags == MixedModeTags.SC)
						{
							num = (short)616693766;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)240910356;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)1344667667;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (mixedModeTags == MixedModeTags.CC)
						{
							num = (short)677380100;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1128005647;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (mixedModeTags != MixedModeTags.CD)
						{
							num = (short)1572667404;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5A;
					case 4:
						goto IL_5A;
					case 5:
						goto IL_1B2;
					case 6:
						goto IL_260;
					case 7:
						if (mixedModeTags == MixedModeTags.CS)
						{
							num = (short)1014038533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1453457421;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 9:
					case 10:
					case 21:
						return result;
					case 11:
					{
						num = (short)65917374;
						short num3 = num;
						num = (short)1933955518;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_217;
						default:
							num = (short)860028928;
							if (num == 0)
							{
							}
							num = (short)1298464768;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						num = (short)100204546;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (mixedModeTags != MixedModeTags.SD)
						{
							num = (short)189923339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					case 14:
						num = (short)398917635;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (mixedModeTags != MixedModeTags.DS)
						{
							num = (short)1387462673;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B2;
					case 16:
						if (mixedModeTags != MixedModeTags.DD)
						{
							num = (short)2046427137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5A;
					case 17:
						num = (short)1791098887;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						int[] array = dutPortsCfg.method_17(int_);
						int[] array2 = dutPortsCfg.method_17(int_2);
						int int_3 = array[0];
						int int_4 = array2[0];
						int int_5 = dutPortsCfg.method_20(int_3);
						int int_6 = dutPortsCfg.method_20(int_4);
						result = new string[]
						{
							GClass18.smethod_1(int_5, int_6)
						};
						num = (short)1209335829;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (mixedModeTags != MixedModeTags.DC)
						{
							num = (short)627900430;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5A;
					case 20:
						if (mixedModeTags == MixedModeTags.SS)
						{
							num = (short)1066532882;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					break;
					IL_5A:
					int[] array3 = dutPortsCfg.method_17(int_);
					int int_7 = array3[0];
					int int_8 = array3[1];
					int[] array4 = dutPortsCfg.method_17(int_2);
					int int_9 = array4[0];
					int int_10 = array4[1];
					int int_11 = dutPortsCfg.method_20(int_7);
					int int_12 = dutPortsCfg.method_20(int_9);
					int int_13 = dutPortsCfg.method_20(int_8);
					int int_14 = dutPortsCfg.method_20(int_10);
					result = new string[]
					{
						GClass18.smethod_1(int_11, int_12),
						GClass18.smethod_1(int_11, int_14),
						GClass18.smethod_1(int_13, int_12),
						GClass18.smethod_1(int_13, int_14)
					};
					num = (short)2079391744;
					num = (short)1829699593;
					num2 = (int)((IntPtr)num);
					continue;
					IL_217:
					num = (short)424345608;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B2:
					int[] array5 = dutPortsCfg.method_17(int_);
					int[] array6 = dutPortsCfg.method_17(int_2);
					int int_15 = array5[0];
					int int_16 = array5[1];
					int int_17 = array6[0];
					int int_18 = dutPortsCfg.method_20(int_15);
					int int_19 = dutPortsCfg.method_20(int_17);
					int int_20 = dutPortsCfg.method_20(int_16);
					result = new string[]
					{
						GClass18.smethod_1(int_18, int_19),
						GClass18.smethod_1(int_20, int_19)
					};
					goto IL_217;
					IL_260:
					num = (short)175374337;
					if (num == 0)
					{
					}
					int_ = tuple.Item3;
					int_2 = tuple.Item2;
					int[] array7 = dutPortsCfg.method_17(int_);
					int[] array8 = dutPortsCfg.method_17(int_2);
					int int_21 = array7[0];
					int int_22 = array7[1];
					int int_23 = array8[0];
					int int_24 = dutPortsCfg.method_20(int_21);
					int int_25 = dutPortsCfg.method_20(int_23);
					int int_26 = dutPortsCfg.method_20(int_22);
					result = new string[]
					{
						GClass18.smethod_1(int_25, int_24),
						GClass18.smethod_1(int_25, int_26)
					};
					num = (short)868810762;
					num2 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0003B648 File Offset: 0x00039848
		public bool method_41()
		{
			short num = (short)454320171;
			short num2 = num;
			num = (short)854614059;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)960954369;
				if (num == 0)
				{
				}
				num = (short)463405056;
				if (num == 0)
				{
				}
				num = (short)1471741952;
				if (this.method_24() > 0)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0003B6C0 File Offset: 0x000398C0
		public void method_42()
		{
			short num = (short)589758464;
			switch (num)
			{
			default:
			{
				num = (short)27590656;
				num = (short)314769409;
				if (num == 0)
				{
				}
				num = (short)1221722112;
				int num2 = (int)((IntPtr)num);
				List<string>.Enumerator enumerator2;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_235;
					case 2:
						return;
					case 3:
						try
						{
							num = (short)1967194113;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									num = (short)1344098716;
									short num3 = num;
									num = (short)993153436;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
									{
										num = (short)1775370240;
										if (num == 0)
										{
										}
										List<string> list;
										GClass18 gclass;
										list.Add(gclass.String_0);
										num = (short)356909059;
										num2 = (int)((IntPtr)num);
										continue;
									}
									}
									break;
								}
								case 2:
									num = (short)2127036420;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
									goto IL_1B0;
								case 5:
								{
									GClass18 gclass;
									if (gclass.Boolean_1)
									{
										num = (short)250413056;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 6:
								{
									List<GClass18>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)99745794;
										num2 = (int)((IntPtr)num);
										continue;
									}
									GClass18 gclass = enumerator.Current;
									num = (short)1522860037;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)2023292934;
								num2 = (int)((IntPtr)num);
							}
							IL_1B0:;
						}
						finally
						{
							List<GClass18>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						num = (short)1866989573;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return;
					case 5:
					{
						List<string> list;
						if (list.Count == 0)
						{
							num = (short)881524738;
							num2 = (int)((IntPtr)num);
							continue;
						}
						enumerator2 = list.GetEnumerator();
						num = (short)702873601;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (this.list_1 == null)
					{
						num = (short)1618935812;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						List<string> list = new List<string>();
						List<GClass18>.Enumerator enumerator = this.list_1.GetEnumerator();
						num = (short)2045444099;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_235:
				try
				{
					num = (short)1267007489;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_2D2;
						case 2:
							num = (short)725221376;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						{
							if (!enumerator2.MoveNext())
							{
								num = (short)409534466;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string string_ = enumerator2.Current;
							this.method_44(string_);
							num = (short)2109407236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						num = (short)1443889155;
						num2 = (int)((IntPtr)num);
					}
					IL_2D2:;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0003B9E8 File Offset: 0x00039BE8
		public void method_43()
		{
			short num = (short)1304100864;
			switch (num)
			{
			}
			int int_;
			int int_2;
			int int_4;
			for (;;)
			{
				int[] array = this.DutPortsCfg.method_16();
				int num2 = array.Length;
				int num3 = 0;
				num = (short)954662915;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 >= num2)
						{
							num = (short)2040070148;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_117;
					case 1:
						if (num3 < num2)
						{
							num = (short)1560346631;
							num4 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
						goto IL_1B5;
					case 3:
					{
						num = (short)2023570700;
						short num5 = num;
						num = (short)1808284940;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7C;
						default:
							num = (short)647430144;
							if (num == 0)
							{
								goto IL_117;
							}
							goto IL_117;
						}
						break;
					}
					case 4:
						goto IL_1BF;
					case 5:
						goto IL_7C;
					case 6:
						goto IL_1C9;
					case 7:
						int_ = array[num3];
						num3++;
						num = (short)654639112;
						num4 = (int)((IntPtr)num);
						continue;
					case 8:
						if (num3 == num2)
						{
							num = (short)1819607042;
							num4 = (int)((IntPtr)num);
							continue;
						}
						int_2 = array[num3];
						num3++;
						num = (short)897777669;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_7C:
					if (num3 == num2)
					{
						num = (short)789774342;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1866924033;
					if (num == 0)
					{
					}
					int int_3 = array[num3];
					num3++;
					this.method_45(int_4, int_, int_2, int_3);
					num = (short)1981480960;
					num4 = (int)((IntPtr)num);
					continue;
					IL_117:
					int_4 = array[num3];
					num3++;
					num = (short)49938433;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_1B5:
			this.method_47(int_4, int_);
			return;
			IL_1BF:
			num = (short)527433728;
			return;
			IL_1C9:
			this.method_46(int_4, int_, int_2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0003BBCC File Offset: 0x00039DCC
		public void method_44(string string_1)
		{
			short num = (short)1673396224;
			switch (num)
			{
			}
			Tuple<string, Complex[]> tuple3;
			Tuple<string, Complex[]> tuple4;
			for (;;)
			{
				Tuple<string, int, int> tuple = GClass19.smethod_15(string_1);
				MixedModeTags mixedModeTags = (MixedModeTags)Enum.Parse(typeof(MixedModeTags), tuple.Item1.ToUpper());
				int num2 = tuple.Item2;
				int int_ = tuple.Item3;
				DutPortsMapping dutPortsCfg = this.DutPortsCfg;
				num = (short)1028390923;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1623785484;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_3FF;
					case 2:
						goto IL_409;
					case 3:
					{
						int num4;
						Tuple<string, Complex[]>[] array;
						if (num4 < array.Length)
						{
							Tuple<string, Complex[]> tuple2 = array[num4];
							this.method_16(new GClass18(tuple2.Item1, tuple2.Item2), false);
							num4++;
							num = (short)1904934917;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_260;
					}
					case 4:
						num = (short)1869938703;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					case 14:
						num = (short)183566339;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (tuple3 == null)
						{
							num = (short)1286733825;
							if (num == 0)
							{
							}
							num = (short)1315504138;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_41A;
					case 7:
						goto IL_5A;
					case 8:
					{
						int int_2;
						int int_3;
						int int_4;
						int int_5;
						Tuple<string, Complex[]>[] array2 = this.method_48(num2, int_, int_2, int_3, int_4, int_5, mixedModeTags);
						if (array2 != null)
						{
							Tuple<string, Complex[]>[] array = array2;
							int num4 = 0;
							num = (short)349569038;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_435;
					}
					case 9:
						if (mixedModeTags != MixedModeTags.SD)
						{
							num = (short)1045102596;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DC;
					case 10:
						goto IL_446;
					case 11:
						switch (mixedModeTags)
						{
						case MixedModeTags.DD:
						case MixedModeTags.DC:
						case MixedModeTags.CD:
						case MixedModeTags.CC:
						{
							int[] array3 = dutPortsCfg.method_17(num2);
							int[] array4 = dutPortsCfg.method_17(int_);
							int int_6 = array3[0];
							int int_7 = array3[1];
							int int_8 = array4[0];
							int int_9 = array4[1];
							int int_2 = dutPortsCfg.method_20(int_6);
							int int_4 = dutPortsCfg.method_20(int_7);
							int int_3 = dutPortsCfg.method_20(int_8);
							int int_5 = dutPortsCfg.method_20(int_9);
							num = (short)303366152;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case MixedModeTags.SS:
						{
							int[] array5 = dutPortsCfg.method_17(num2);
							int[] array6 = dutPortsCfg.method_17(int_);
							int int_10 = array5[0];
							int int_11 = array6[0];
							int int_12 = dutPortsCfg.method_20(int_10);
							int int_13 = dutPortsCfg.method_20(int_11);
							tuple3 = this.method_49(num2, int_, int_12, int_13, -1, mixedModeTags);
							num = (short)1995440134;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case MixedModeTags.SD:
						case MixedModeTags.DS:
						case MixedModeTags.SC:
						case MixedModeTags.CS:
						{
							num = (short)1484724389;
							short num5 = num;
							num = (short)834279589;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_260;
							default:
								num = (short)867172352;
								if (num == 0)
								{
								}
								num = (short)10682377;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						default:
							num = (short)2018836480;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 12:
						goto IL_457;
					case 13:
						goto IL_DC;
					case 15:
						if (mixedModeTags == MixedModeTags.SC)
						{
							num = (short)403243021;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5A;
					case 16:
						if (tuple4 == null)
						{
							num = (short)113442818;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_468;
					}
					break;
					IL_5A:
					int[] array7 = dutPortsCfg.method_17(num2);
					int[] array8 = dutPortsCfg.method_17(int_);
					int int_14 = array7[0];
					int int_15 = array7[1];
					int int_16 = array8[0];
					int int_17 = dutPortsCfg.method_20(int_14);
					int int_18 = dutPortsCfg.method_20(int_16);
					int int_19 = dutPortsCfg.method_20(int_15);
					tuple4 = this.method_49(num2, int_, int_17, int_18, int_19, mixedModeTags);
					num = (short)1500971024;
					num3 = (int)((IntPtr)num);
					continue;
					IL_DC:
					num2 = tuple.Item3;
					int_ = tuple.Item2;
					num = (short)1623261191;
					num3 = (int)((IntPtr)num);
					continue;
					IL_260:
					num = (short)1857814529;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_3FF:
			num = (short)1957953536;
			return;
			IL_409:
			throw new Exception(string.Format("Cannot transform {0} form single-ended paramters", string_1));
			IL_41A:
			this.method_16(new GClass18(tuple3.Item1, tuple3.Item2), false);
			return;
			IL_435:
			throw new Exception(string.Format("Cannot transform {0} form single-ended paramters", string_1));
			IL_446:
			throw new Exception(string.Format("Cannot transform {0} form single-ended paramters", string_1));
			IL_457:
			throw new Exception(string.Format("Cannot transform {0} form single-ended paramters", string_1));
			IL_468:
			this.method_16(new GClass18(tuple4.Item1, tuple4.Item2), false);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0003C05C File Offset: 0x0003A25C
		private void method_45(int int_0, int int_1, int int_2, int int_3)
		{
			short num = (short)247988224;
			switch (num)
			{
			}
			for (;;)
			{
				num = (short)2083913728;
				DutPortsMapping dutPortsCfg = this.DutPortsCfg;
				num = (short)2034696217;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					Tuple<string, Complex[]>[] array;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num2)
					{
					case 0:
						dutPortsCfg.method_37(int_1, int_3);
						num = (short)64290834;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_565;
					case 2:
					case 19:
						num = (short)1455423514;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
					{
						if (num3 < array.Length)
						{
							Tuple<string, Complex[]> tuple = array[num3];
							this.method_16(new GClass18(tuple.Item1, tuple.Item2), false);
							num3++;
							num = (short)1657077777;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1597569998;
						short num4 = num;
						num = (short)914750414;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_18B;
						default:
							num = (short)795344896;
							if (num == 0)
							{
							}
							num = (short)1228996632;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						if (num3 >= array.Length)
						{
							num = (short)1713176579;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<string, Complex[]> tuple2 = array[num3];
						this.method_16(new GClass18(tuple2.Item1, tuple2.Item2), false);
						num3++;
						num = (short)1726939148;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 17:
						num = (short)1658060804;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						array = this.method_48(num5, num5, num6, num6, num7, num7, MixedModeTags.Empty);
						num3 = 0;
						num = (short)99549192;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 12:
						num = (short)567017477;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						if (num3 >= array.Length)
						{
							num = (short)1030946823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<string, Complex[]> tuple3 = array[num3];
						this.method_16(new GClass18(tuple3.Item1, tuple3.Item2), false);
						num3++;
						num = (short)1243283477;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_56C;
					case 11:
						if (!dutPortsCfg.method_37(int_1, int_3))
						{
							num = (short)732168193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4;
					case 13:
						num = (short)782237707;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)1217134593;
						if (num == 0)
						{
						}
						num = (short)1529151510;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (dutPortsCfg.method_37(int_1, int_3))
						{
							num = (short)594935818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26B;
					case 16:
						if (!dutPortsCfg.method_37(int_0, int_2))
						{
							num = (short)1413087255;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26B;
					case 18:
						return;
					case 20:
						array = this.method_48(num5, num8, num6, num9, num7, num10, MixedModeTags.Empty);
						num3 = 0;
						num = (short)975765532;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					case 28:
						num = (short)467795977;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (dutPortsCfg.method_37(int_1, int_3))
						{
							num = (short)224133150;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_174;
					case 23:
						num = (short)483065871;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_18B;
					case 25:
						if (dutPortsCfg.method_37(int_0, int_2))
						{
							num = (short)1837957134;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_174;
					case 26:
					{
						if (num3 >= array.Length)
						{
							num = (short)465436692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<string, Complex[]> tuple4 = array[num3];
						this.method_16(new GClass18(tuple4.Item1, tuple4.Item2), false);
						num3++;
						num = (short)587464723;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						if (!dutPortsCfg.method_37(int_0, int_2))
						{
							num = (short)1151074304;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 29:
						if (dutPortsCfg.method_37(int_0, int_2))
						{
							num = (short)289734669;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A4;
					case 30:
						num8 = dutPortsCfg.method_33(int_0, int_2);
						num5 = dutPortsCfg.method_33(int_1, int_3);
						num9 = dutPortsCfg.method_20(int_0);
						num6 = dutPortsCfg.method_20(int_1);
						num10 = dutPortsCfg.method_20(int_2);
						num7 = dutPortsCfg.method_20(int_3);
						array = this.method_48(num8, num8, num9, num9, num10, num10, MixedModeTags.Empty);
						num3 = 0;
						num = (short)1077018630;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_A4:
					num = (short)510001168;
					num2 = (int)((IntPtr)num);
					continue;
					IL_174:
					num = (short)1784414237;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18B:
					array = this.method_48(num8, num5, num9, num6, num10, num7, MixedModeTags.Empty);
					num3 = 0;
					num = (short)2031550466;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26B:
					num = (short)1115619355;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_565:
			throw new NotImplementedException();
			IL_56C:
			throw new NotImplementedException();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0003C5DC File Offset: 0x0003A7DC
		private void method_46(int int_0, int int_1, int int_2)
		{
			while (this.DutPortsCfg.method_37(int_0, int_2))
			{
				short num = (short)152770655;
				short num2 = num;
				num = (short)1424365663;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				case 1:
					break;
				default:
					num = (short)1851457536;
					break;
				}
				num = (short)1037828097;
				if (num == 0)
				{
				}
				num = (short)135200768;
				if (num == 0)
				{
				}
				this.method_47(int_0, int_2);
				return;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0003C660 File Offset: 0x0003A860
		private void method_47(int int_0, int int_1)
		{
			short num = (short)1131544576;
			switch (num)
			{
			}
			for (;;)
			{
				DutPortsMapping dutPortsCfg = this.DutPortsCfg;
				num = (short)1652948992;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!dutPortsCfg.method_37(int_0, int_1))
						{
							num = (short)1190395907;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3 = dutPortsCfg.method_33(int_0, int_1);
						int num4 = dutPortsCfg.method_20(int_0);
						int num5 = dutPortsCfg.method_20(int_1);
						Tuple<string, Complex[]>[] array = this.method_48(num3, num3, num4, num4, num5, num5, MixedModeTags.Empty);
						int num6 = 0;
						goto IL_AD;
					}
					case 1:
						return;
					case 2:
					{
						Tuple<string, Complex[]>[] array;
						int num6;
						if (num6 < array.Length)
						{
							Tuple<string, Complex[]> tuple = array[num6];
							this.method_16(new GClass18(tuple.Item1, tuple.Item2), false);
							num6++;
							num = (short)691535877;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)675225251;
						short num7 = num;
						num = (short)307306147;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_AD;
						default:
							num = (short)1350172673;
							if (num == 0)
							{
							}
							num = (short)51314688;
							if (num == 0)
							{
							}
							num = (short)1933901825;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						goto IL_188;
					case 4:
					case 5:
						num = (short)589627394;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_AD:
					num = (short)965214212;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_188:
			num = (short)329515008;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0003C800 File Offset: 0x0003AA00
		private Tuple<string, Complex[]>[] method_48(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, MixedModeTags mixedModeTags_0 = MixedModeTags.Empty)
		{
			short num = (short)1965555712;
			switch (num)
			{
			}
			List<Tuple<string, Complex[]>> list;
			for (;;)
			{
				string string_ = string.Format("S{0}{1}", int_2, int_3);
				num = (short)1941569604;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					Complex[] array;
					bool flag2;
					string item;
					bool flag3;
					bool flag4;
					int num4;
					GClass18 gclass;
					GClass18 gclass2;
					GClass18 gclass3;
					GClass18 gclass4;
					Complex[] array2;
					Complex[] array3;
					Complex[] array4;
					string item2;
					string item3;
					string item4;
					switch (num2)
					{
					case 0:
						num = (short)2041380948;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (flag)
						{
							num = (short)162856997;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A18;
					case 2:
						goto IL_B41;
					case 3:
						goto IL_80D;
					case 4:
						goto IL_A6E;
					case 5:
					{
						int int32_;
						array = new Complex[int32_];
						num = (short)632684546;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (flag2)
						{
							num = (short)945487954;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DD5;
					case 7:
						if (int_1 > 9)
						{
							num = (short)2121138239;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6E0;
					case 8:
						goto IL_B78;
					case 9:
						num = (short)2056847378;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (int_3 > 9)
						{
							num = (short)2075787287;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B78;
					case 11:
						goto IL_DD5;
					case 12:
						if (flag2)
						{
							num = (short)23724037;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B41;
					case 13:
					{
						item = string.Format("Scd{0}{1}", int_0, int_1);
						num = (short)213397099;
						short num3 = num;
						num = (short)1053830763;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_A6E;
						default:
							num = (short)1656291328;
							if (num == 0)
							{
							}
							num = (short)1840250939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
						if (int_4 <= 9)
						{
							num = (short)1046937657;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_515;
					case 15:
						goto IL_180;
					case 16:
						if (int_1 > 9)
						{
							num = (short)1229062184;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A6E;
					case 17:
						goto IL_83F;
					case 18:
						flag3 = true;
						flag4 = true;
						flag = true;
						flag2 = true;
						num = (short)1365770320;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_A18;
					case 20:
						goto IL_B9;
					case 21:
					{
						int int32_;
						if (num4 >= int32_)
						{
							num = (short)1775304743;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex left = gclass.method_8(num4);
						Complex right = gclass2.method_8(num4);
						Complex right2 = gclass3.method_8(num4);
						Complex right3 = gclass4.method_8(num4);
						num = (short)1217724438;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						if (flag3)
						{
							num = (short)30277703;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_755;
					case 23:
						goto IL_353;
					case 24:
						if (int_5 > 9)
						{
							num = (short)1793720353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_289;
					case 25:
						goto IL_3E9;
					case 26:
						goto IL_646;
					case 27:
					{
						int int32_;
						array2 = new Complex[int32_];
						num = (short)1431568425;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						switch (mixedModeTags_0)
						{
						case MixedModeTags.DD:
							flag3 = true;
							num = (short)716963915;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.DC:
							flag4 = true;
							num = (short)1765736535;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.CD:
							flag = true;
							num = (short)2135359566;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.CC:
							flag2 = true;
							num = (short)498270284;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1520762889;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 29:
						goto IL_678;
					case 30:
						if (flag4)
						{
							num = (short)1046347853;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_303;
					case 31:
						num = (short)783220746;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num = (short)1586888720;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						goto IL_105;
					case 34:
					{
						int int32_;
						array3 = new Complex[int32_];
						num = (short)1322975276;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 35:
						if (flag4)
						{
							num = (short)1589444669;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83F;
					case 36:
						if (flag)
						{
							num = (short)755302413;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_80D;
					case 37:
					{
						Complex left;
						Complex right;
						Complex right2;
						Complex right3;
						array2[num4] = (left - right + right2 - right3) * 0.5;
						num = (short)465960979;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						if (flag2)
						{
							num = (short)987627587;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_31A;
					case 39:
						list = new List<Tuple<string, Complex[]>>();
						num = (short)1595539507;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						goto IL_1CC;
					case 41:
						goto IL_4B4;
					case 42:
						goto IL_755;
					case 43:
						num = (short)1330053176;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						goto IL_6AA;
					case 45:
						num = (short)1370095640;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
					{
						int int32_;
						array4 = new Complex[int32_];
						num = (short)1279655962;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
						goto IL_6E0;
					case 48:
						if (int_0 <= 9)
						{
							num = (short)820903989;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_46A;
					case 49:
					case 86:
						num = (short)1281228821;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						if (flag4)
						{
							num = (short)1559035938;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6AA;
					case 51:
						if (flag3)
						{
							num = (short)849543223;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_678;
					case 52:
						if (flag3)
						{
							num = (short)1606287406;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_646;
					case 53:
						num = (short)888012807;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
						if (int_0 <= 9)
						{
							num = (short)1584398401;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6D;
					case 55:
						item2 = string.Format("Sdd{0}{1}", int_0, int_1);
						num = (short)2049114160;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						if (int_1 > 9)
						{
							num = (short)2038693946;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22A;
					case 57:
						num = (short)2119368770;
						num2 = (int)((IntPtr)num);
						continue;
					case 58:
						goto IL_561;
					case 59:
						if (int_0 <= 9)
						{
							num = (short)2141192235;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_561;
					case 60:
						goto IL_515;
					case 61:
					{
						Complex left;
						Complex right;
						Complex right2;
						Complex right3;
						array3[num4] = (left + right - right2 - right3) * 0.5;
						num = (short)301072401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 62:
						if (flag)
						{
							num = (short)41746459;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4B4;
					case 63:
						goto IL_46A;
					case 64:
						if (int_1 > 9)
						{
							num = (short)1883963477;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_262;
					case 65:
						num = (short)1696399424;
						num2 = (int)((IntPtr)num);
						continue;
					case 66:
						if (int_5 > 9)
						{
							num = (short)382664764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3E9;
					case 67:
					{
						Complex left;
						Complex right;
						Complex right2;
						Complex right3;
						array[num4] = (left + right + right2 + right3) * 0.5;
						num = (short)377487429;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 68:
						if (int_2 <= 9)
						{
							num = (short)1408368671;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_353;
					case 69:
						goto IL_31A;
					case 70:
						goto IL_303;
					case 71:
					{
						Complex left;
						Complex right;
						Complex right2;
						Complex right3;
						array4[num4] = (left - right - right2 + right3) * 0.5;
						num = (short)1935999018;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 72:
						goto IL_289;
					case 73:
						goto IL_262;
					case 74:
						goto IL_22A;
					case 75:
					case 76:
					case 78:
					case 80:
					case 87:
					{
						num = (short)680263680;
						int int32_ = gclass.Int32_2;
						array4 = null;
						array3 = null;
						array2 = null;
						array = null;
						num = (short)357695540;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 77:
						item3 = string.Format("Sdc{0}{1}", int_0, int_1);
						num = (short)1097662518;
						num2 = (int)((IntPtr)num);
						continue;
					case 79:
						if (int_0 <= 9)
						{
							num = (short)1796210720;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CC;
					case 81:
						if (int_4 <= 9)
						{
							num = (short)1979842560;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_180;
					case 82:
						item4 = string.Format("Scc{0}{1}", int_0, int_1);
						num = (short)1498611791;
						num2 = (int)((IntPtr)num);
						continue;
					case 83:
						if (int_2 <= 9)
						{
							num = (short)1043660845;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_105;
					case 84:
						if (int_3 > 9)
						{
							num = (short)116850703;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B9;
					case 85:
						goto IL_6D;
					}
					break;
					IL_6D:
					item3 = string.Format("Sdc{0}_{1}", int_0, int_1);
					num = (short)1930690633;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B9:
					string string_2 = string.Format("S{0}{1}", int_4, int_5);
					num = (short)607125518;
					num2 = (int)((IntPtr)num);
					continue;
					IL_105:
					string string_3 = string.Format("S{0}_{1}", int_2, int_5);
					num = (short)2069168200;
					num2 = (int)((IntPtr)num);
					continue;
					IL_180:
					string string_4 = string.Format("S{0}_{1}", int_4, int_3);
					num = (short)429719572;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1CC:
					item4 = string.Format("Scc{0}_{1}", int_0, int_1);
					num = (short)2050490372;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22A:
					num = (short)413925377;
					if (num == 0)
					{
					}
					list.Add(new Tuple<string, Complex[]>(item, array2));
					num = (short)181796867;
					num2 = (int)((IntPtr)num);
					continue;
					IL_262:
					list.Add(new Tuple<string, Complex[]>(item3, array3));
					num = (short)1045168198;
					num2 = (int)((IntPtr)num);
					continue;
					IL_289:
					string_4 = string.Format("S{0}{1}", int_4, int_3);
					num = (short)1360920657;
					num2 = (int)((IntPtr)num);
					continue;
					IL_303:
					num = (short)34668580;
					num2 = (int)((IntPtr)num);
					continue;
					IL_31A:
					num4++;
					num = (short)1769013297;
					num2 = (int)((IntPtr)num);
					continue;
					IL_353:
					string_ = string.Format("S{0}_{1}", int_2, int_3);
					num = (short)1213595656;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E9:
					gclass = this.method_28(string_, true);
					gclass2 = this.method_28(string_3, true);
					gclass3 = this.method_28(string_4, true);
					gclass4 = this.method_28(string_2, true);
					flag3 = false;
					flag4 = false;
					flag = false;
					flag2 = false;
					num = (short)2085945372;
					num2 = (int)((IntPtr)num);
					continue;
					IL_46A:
					item2 = string.Format("Sdd{0}_{1}", int_0, int_1);
					num = (short)1174339631;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4B4:
					num = (short)194904076;
					num2 = (int)((IntPtr)num);
					continue;
					IL_515:
					string_2 = string.Format("S{0}_{1}", int_4, int_5);
					num = (short)1186463769;
					num2 = (int)((IntPtr)num);
					continue;
					IL_561:
					item = string.Format("Scd{0}_{1}", int_0, int_1);
					num = (short)1387266122;
					num2 = (int)((IntPtr)num);
					continue;
					IL_646:
					num = (short)1778057266;
					num2 = (int)((IntPtr)num);
					continue;
					IL_678:
					num = (short)313131038;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6AA:
					num = (short)1663565886;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6E0:
					list.Add(new Tuple<string, Complex[]>(item2, array4));
					num = (short)820183069;
					num2 = (int)((IntPtr)num);
					continue;
					IL_755:
					num = (short)648151075;
					num2 = (int)((IntPtr)num);
					continue;
					IL_80D:
					num = (short)1817444358;
					num2 = (int)((IntPtr)num);
					continue;
					IL_83F:
					num = (short)742391809;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A18:
					num = (short)707067942;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A6E:
					list.Add(new Tuple<string, Complex[]>(item4, array));
					num = (short)1791557643;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B41:
					num4 = 0;
					num = (short)430440534;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B78:
					string_3 = string.Format("S{0}{1}", int_2, int_5);
					num = (short)2048852051;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_DD5:
			return list.ToArray();
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0003D5EC File Offset: 0x0003B7EC
		private Tuple<string, Complex[]> method_49(int int_0, int int_1, int int_2, int int_3, int int_4, MixedModeTags mixedModeTags_0 = MixedModeTags.Empty)
		{
			short num = (short)1556152320;
			switch (num)
			{
			}
			string item;
			Complex[] array5;
			for (;;)
			{
				string text = string.Format("S{0}{1}", int_2, int_3);
				num = (short)1558315077;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					Complex[] array;
					string text2;
					Complex[] array2;
					Complex[] array3;
					string text3;
					string text4;
					int num6;
					int int32_4;
					GClass18 gclass7;
					GClass18 gclass8;
					Complex[] array6;
					switch (num2)
					{
					case 0:
						if (int_3 > 9)
						{
							num = (short)942932027;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_85E;
					case 1:
						string.Format("S{0}_{1}", int_3, int_3);
						num = (short)1296302155;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						int num3;
						int int32_;
						if (num3 >= int32_)
						{
							num = (short)1045954575;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass;
						Complex left = gclass.method_8(num3);
						GClass18 gclass2;
						Complex right = gclass2.method_8(num3);
						array[num3] = (left + right) / Math.Sqrt(2.0);
						num3++;
						num = (short)1284636727;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (int_0 <= 9)
						{
							num = (short)39059533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_928;
					case 4:
						if (int_2 <= 9)
						{
							num = (short)1139802163;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_43D;
					case 5:
						if (int_3 > 9)
						{
							num = (short)1863450642;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6A0;
					case 6:
						item = string.Format("SCS{0}{1}", int_0, int_1);
						num = (short)1986330634;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 31:
						num = (short)591724606;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)1400438784;
						if (int_3 > 9)
						{
							num = (short)1571225601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9F;
					case 9:
					{
						if (!this.method_26(new string[]
						{
							text,
							text2
						}))
						{
							num = (short)462094400;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass3 = this.method_28(text, true);
						GClass18 gclass4 = this.method_28(text2, true);
						int int32_2 = gclass3.Int32_2;
						array2 = new Complex[int32_2];
						int num4 = 0;
						num = (short)1632239627;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						if (int_0 <= 9)
						{
							num = (short)2139684934;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_957;
					case 11:
					case 29:
						num = (short)390266945;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)296091687;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)1748959237;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (int_1 > 9)
						{
							num = (short)1819934739;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_88E;
					case 15:
						item = string.Format("SSC{0}{1}", int_1, int_0);
						num = (short)1966080003;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						if (!this.method_26(new string[]
						{
							text,
							text2
						}))
						{
							num = (short)1716584515;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass5 = this.method_28(text, true);
						GClass18 gclass6 = this.method_28(text2, true);
						int int32_3 = gclass5.Int32_2;
						array3 = new Complex[int32_3];
						int num5 = 0;
						num = (short)1929838670;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					case 22:
					case 27:
					case 41:
					case 74:
						num = (short)2065432652;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						goto IL_6EC;
					case 19:
						goto IL_957;
					case 20:
						goto IL_49F;
					case 21:
						goto IL_928;
					case 23:
					{
						Complex[] array4 = this.method_28(text, true).method_6();
						item = string.Format("SSS{0}{1}", int_0, int_1);
						if (int_0 > 9 || int_1 > 9)
						{
							item = string.Format("SSS{0}_{1}", int_0, int_1);
						}
						array5 = array4;
						num = (short)1144520778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (int_1 > 9)
						{
							num = (short)538181653;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_55E;
					case 25:
						goto IL_88E;
					case 26:
						goto IL_85E;
					case 28:
						goto IL_278;
					case 30:
						num = (short)664338503;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						if (int_0 <= 9)
						{
							num = (short)1134559262;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_500;
					case 33:
						if (int_4 <= 9)
						{
							num = (short)507510819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_198;
					case 34:
						goto IL_596;
					case 35:
						num = (short)149618749;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						switch (mixedModeTags_0)
						{
						case MixedModeTags.SS:
							num = (short)1279983656;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.SD:
							num = (short)1144782876;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.DS:
							num = (short)1896022032;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.SC:
							num = (short)63635499;
							num2 = (int)((IntPtr)num);
							continue;
						case MixedModeTags.CS:
							num = (short)1371275273;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1861550092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 37:
						if (int_4 <= 9)
						{
							num = (short)1576468493;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6EC;
					case 38:
						goto IL_6A0;
					case 39:
						num = (short)1151467562;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						if (!this.method_27(text))
						{
							num = (short)1502871609;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)405143575;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						goto IL_DEA;
					case 43:
					{
						if (!this.method_26(new string[]
						{
							text3,
							text4
						}))
						{
							num = (short)1436876853;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = this.method_28(text3, true);
						GClass18 gclass2 = this.method_28(text4, true);
						int int32_ = gclass.Int32_2;
						array = new Complex[int32_];
						int num3 = 0;
						num = (short)298909740;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 44:
					case 55:
						num = (short)1845559298;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						goto IL_393;
					case 46:
						if (int_0 <= 9)
						{
							num = (short)548798543;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4BA;
					case 47:
						if (int_3 > 9)
						{
							num = (short)836632632;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_596;
					case 48:
						goto IL_55E;
					case 49:
						item = string.Format("SDS{0}{1}", int_0, int_1);
						num = (short)139984928;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						goto IL_500;
					case 51:
						num = (short)774176815;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
						goto IL_4BA;
					case 53:
						goto IL_DEC;
					case 54:
						if (int_1 > 9)
						{
							num = (short)151912500;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_49F;
					case 56:
						goto IL_43D;
					case 57:
						goto IL_DEE;
					case 58:
					{
						int int32_3;
						int num5;
						if (num5 >= int32_3)
						{
							num = (short)1625751601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass5;
						Complex left2 = gclass5.method_8(num5);
						GClass18 gclass6;
						Complex right2 = gclass6.method_8(num5);
						array3[num5] = (left2 - right2) / Math.Sqrt(2.0);
						num5++;
						num = (short)1066139720;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 59:
						goto IL_169;
					case 60:
						goto IL_DF0;
					case 61:
						if (int_3 > 9)
						{
							num = (short)2077360196;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_393;
					case 62:
					{
						if (num6 >= int32_4)
						{
							num = (short)1117847625;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex left3 = gclass7.method_8(num6);
						Complex right3 = gclass8.method_8(num6);
						array6[num6] = (left3 - right3) / Math.Sqrt(2.0);
						num6++;
						num = (short)1205469215;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 63:
						num = (short)1801846784;
						num2 = (int)((IntPtr)num);
						continue;
					case 64:
					{
						num = (short)1495450176;
						short num7 = num;
						num = (short)1732756032;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_278;
						}
						goto Block_6;
					}
					case 65:
					{
						int int32_2;
						int num4;
						if (num4 >= int32_2)
						{
							num = (short)608960518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass3;
						Complex left4 = gclass3.method_8(num4);
						GClass18 gclass4;
						Complex right4 = gclass4.method_8(num4);
						array2[num4] = (left4 + right4) / Math.Sqrt(2.0);
						num4++;
						num = (short)77201437;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 66:
						goto IL_E05;
					case 67:
						goto IL_E07;
					case 68:
						goto IL_198;
					case 69:
						if (int_2 <= 9)
						{
							num = (short)915013695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_169;
					case 70:
						num = (short)2108358670;
						num2 = (int)((IntPtr)num);
						continue;
					case 71:
						if (int_1 > 9)
						{
							num = (short)1069809714;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 72:
					case 78:
						num = (short)685047866;
						num2 = (int)((IntPtr)num);
						continue;
					case 73:
						item = string.Format("SSD{0}{1}", int_1, int_0);
						num = (short)470745134;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
						goto IL_9F;
					case 76:
						if (array5 == null)
						{
							num = (short)2027159612;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E09;
					case 77:
						num = (short)808910872;
						num2 = (int)((IntPtr)num);
						continue;
					case 79:
						num = (short)1443627062;
						num2 = (int)((IntPtr)num);
						continue;
					case 80:
						goto IL_21;
					}
					break;
					IL_21:
					array5 = array3;
					num = (short)1687683099;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9F:
					item = string.Empty;
					array5 = null;
					num = (short)742457345;
					if (num == 0)
					{
					}
					num = (short)2106654756;
					num2 = (int)((IntPtr)num);
					continue;
					IL_169:
					text = string.Format("S{0}_{1}", int_2, int_3);
					num = (short)1098776602;
					num2 = (int)((IntPtr)num);
					continue;
					IL_198:
					text4 = string.Format("S{0}_{1}", int_3, int_4);
					num = (short)806617133;
					num2 = (int)((IntPtr)num);
					continue;
					IL_278:
					if (!this.method_26(new string[]
					{
						text3,
						text4
					}))
					{
						num = (short)1177878594;
						num2 = (int)((IntPtr)num);
						continue;
					}
					gclass7 = this.method_28(text3, true);
					gclass8 = this.method_28(text4, true);
					int32_4 = gclass7.Int32_2;
					array6 = new Complex[int32_4];
					num6 = 0;
					num = (short)1603928071;
					num2 = (int)((IntPtr)num);
					continue;
					IL_393:
					string.Format("S{0}{1}", int_3, int_3);
					num = (short)1577582600;
					num2 = (int)((IntPtr)num);
					continue;
					IL_43D:
					text3 = string.Format("S{0}_{1}", int_3, int_2);
					num = (short)2066415650;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49F:
					array5 = array6;
					num = (short)2119106577;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4BA:
					item = string.Format("SSD{0}_{1}", int_1, int_0);
					num = (short)965476372;
					num2 = (int)((IntPtr)num);
					continue;
					IL_500:
					item = string.Format("SDS{0}_{1}", int_0, int_1);
					num = (short)1682571344;
					num2 = (int)((IntPtr)num);
					continue;
					IL_55E:
					array5 = array;
					num = (short)1271332905;
					num2 = (int)((IntPtr)num);
					continue;
					IL_596:
					text4 = string.Format("S{0}{1}", int_3, int_4);
					num = (short)591790113;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6A0:
					text3 = string.Format("S{0}{1}", int_3, int_2);
					num = (short)902037508;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6EC:
					text2 = string.Format("S{0}_{1}", int_4, int_3);
					num = (short)128516134;
					num2 = (int)((IntPtr)num);
					continue;
					IL_85E:
					text2 = string.Format("S{0}{1}", int_4, int_3);
					num = (short)93454373;
					num2 = (int)((IntPtr)num);
					continue;
					IL_88E:
					array5 = array2;
					num = (short)451084310;
					num2 = (int)((IntPtr)num);
					continue;
					IL_928:
					item = string.Format("SSC{0}_{1}", int_1, int_0);
					num = (short)1002635312;
					num2 = (int)((IntPtr)num);
					continue;
					IL_957:
					item = string.Format("SCS{0}_{1}", int_0, int_1);
					num = (short)828506137;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_6:
			goto IL_DF2;
			IL_DEA:
			return null;
			IL_DEC:
			return null;
			IL_DEE:
			return null;
			IL_DF0:
			return null;
			IL_DF2:
			num = (short)2050555904;
			if (num == 0)
			{
			}
			return null;
			IL_E05:
			return null;
			IL_E07:
			return null;
			IL_E09:
			return new Tuple<string, Complex[]>(item, array5);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0003E40C File Offset: 0x0003C60C
		public void method_50(DutPortsMapping dutPortsMapping_1)
		{
			short num = (short)926285824;
			switch (num)
			{
			default:
			{
				num = (short)765329412;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 6:
						num = (short)1780482050;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_1AE;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num = (short)1954676739;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass5[] array;
						int int32_ = array[num3].Int32_0;
						GClass5[] array2;
						int int32_2 = array2[num3].Int32_1;
						this.DutPortsCfg.method_54(int32_, int32_2);
						num3++;
						num = (short)981073920;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_1B9;
					case 5:
					{
						num = (short)1129185281;
						if (num == 0)
						{
						}
						GClass5[] array2 = dutPortsMapping_1.method_14(false);
						this.method_51(array2);
						GClass5[] array = this.DutPortsCfg.method_14(false);
						int num4 = array.Length;
						int num3 = 0;
						num = (short)141230086;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						num = (short)808972098;
						short num5 = num;
						num = (short)1808199490;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1491599360;
							if (num == 0)
							{
							}
							if (this.method_32())
							{
								num = (short)448397317;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C2;
						}
						break;
					}
					}
					if (!this.DutPortsCfg.method_23(dutPortsMapping_1))
					{
						num = (short)2106064897;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)442564615;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1AE:
				throw new Exception("Can NOT re-map ports because ports topologies are not same.");
				IL_1B9:
				num = (short)631767040;
				IL_1C2:
				this.method_41();
				return;
			}
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0003E5E4 File Offset: 0x0003C7E4
		public void method_51(GClass5[] gclass5_0)
		{
			short num = (short)1058406400;
			switch (num)
			{
			}
			for (;;)
			{
				GClass5[] array = this.DutPortsCfg.method_14(false);
				num = (short)932577297;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num6;
					int num7;
					int num8;
					switch (num2)
					{
					case 0:
					case 22:
						num = (short)1472528407;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						List<GClass18> list;
						List<GClass18>.Enumerator enumerator = list.GetEnumerator();
						num = (short)1162084373;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 27:
						num = (short)1557987331;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num = (short)2072182790;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1384120332;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						GClass18 gclass;
						int int32_;
						gclass.Int32_0 = int32_;
						int int32_2;
						gclass.Int32_1 = int32_2;
						List<GClass18> list;
						list.Add(gclass);
						num = (short)1812632242;
						short num5 = num;
						num = (short)1325830834;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_130;
						default:
							num = (short)555483136;
							if (num == 0)
							{
							}
							num = (short)1305739280;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						if (num6 < 0)
						{
							num = (short)521142273;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass2 = this.list_1[num6];
						num = (short)683999256;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						List<GClass18> list = new List<GClass18>();
						num7 = 0;
						num = (short)1951989768;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num6 = this.list_1.Count - 1;
						num = (short)1587347467;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 9:
						num = (short)561840142;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_A6;
					case 11:
					case 26:
						num = (short)1644298245;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num3;
						if (array[num3].Int32_0 != gclass5_0[num3].Int32_0)
						{
							num = (short)831913985;
							if (num == 0)
							{
							}
							num = (short)327705;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3++;
						num = (short)595329026;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						int[] array2 = gclass5_0.Select(new Func<GClass5, int>(SParameterDataSet.<>c.<>9.method_3)).ToArray<int>();
						num = (short)1289879580;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num4;
						if (num7 >= num4)
						{
							num = (short)1506672647;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array3;
						int int32_ = array3[num7];
						int[] array2;
						int int_ = array2[num7];
						num8 = 0;
						num = (short)502267926;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						GClass18 gclass2;
						this.list_1.Remove(gclass2);
						num = (short)1848639498;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_168;
					case 17:
					{
						int[] array3 = array.Select(new Func<GClass5, int>(SParameterDataSet.<>c.<>9.method_2)).ToArray<int>();
						int num4 = array3.Length;
						num = (short)1312096269;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						goto IL_4C5;
					case 19:
					{
						GClass18 gclass;
						if (gclass != null)
						{
							num = (short)1668743172;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_168;
					}
					case 20:
						goto IL_130;
					case 21:
						goto IL_4D9;
					case 23:
					{
						int num4;
						if (num8 >= num4)
						{
							num = (short)1923285012;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array3;
						int int32_2 = array3[num8];
						int[] array2;
						int int_2 = array2[num8];
						int int_;
						string string_ = GClass18.smethod_2(int_, int_2, MixedModeTags.Empty);
						GClass18 gclass = this.method_28(string_, false);
						num = (short)696057875;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
					{
						GClass18 gclass2;
						if (gclass2.Boolean_0)
						{
							num = (short)1955790863;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A6;
					}
					case 25:
						goto IL_593;
					case 28:
					{
						int num4;
						int[] array2;
						if (array2.Length != num4)
						{
							num = (short)543752210;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3 = 0;
						num = (short)681705499;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_A6:
					num6--;
					num = (short)2118647834;
					num2 = (int)((IntPtr)num);
					continue;
					IL_130:
					num7++;
					num = (short)895156233;
					num2 = (int)((IntPtr)num);
					continue;
					IL_168:
					num8++;
					num = (short)900268032;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_4C5:
			num = (short)1874001920;
			throw new Exception("Can NOT remap single ended port, because ports numbers are not same.");
			IL_4D9:
			try
			{
				num = (short)924909569;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)1763246082;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass3 = enumerator.Current;
						gclass3.SParameterDataSet_0 = this;
						this.list_1.Add(gclass3);
						num = (short)1668415491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)1214775300;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_583;
					}
					num = (short)1370947584;
					num2 = (int)((IntPtr)num);
				}
				IL_583:
				return;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_593:
			throw new Exception("Can NOT remap single ended port, because ports topologies are not same.");
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0003EBA0 File Offset: 0x0003CDA0
		public void method_52(GClass6[] gclass6_0)
		{
			short num = (short)191430656;
			switch (num)
			{
			}
			for (;;)
			{
				GClass6[] array = this.DutPortsCfg.method_29(false, false);
				num = (short)1425670180;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					bool flag;
					int num9;
					switch (num2)
					{
					case 0:
					case 3:
						num = (short)1426259975;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						GClass6 gclass;
						if (gclass.GClass5_0 != null)
						{
							num = (short)489095187;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					}
					case 2:
					{
						GClass6 gclass;
						GClass6 gclass2;
						if (gclass2.method_3() != gclass.method_3())
						{
							num = (short)613154826;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					}
					case 4:
					case 38:
						num = (short)1806303258;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						GClass6 gclass2;
						if (gclass2.GClass5_0 != null)
						{
							num = (short)417136670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					}
					case 6:
					{
						GClass6 gclass;
						GClass6 gclass2;
						if (gclass2.method_0() == gclass.method_0())
						{
							num = (short)602472457;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_521;
					}
					case 7:
					{
						if (num3 < 0)
						{
							num = (short)1417674765;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass3 = this.list_1[num3];
						num = (short)1765736491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						if (!flag)
						{
							num = (short)471662617;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num4;
						num4++;
						num = (short)1738801190;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)2074476546;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_521;
					case 11:
					case 47:
						goto IL_21;
					case 12:
					case 39:
						num = (short)991428630;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						List<GClass18> list;
						List<GClass18>.Enumerator enumerator = list.GetEnumerator();
						num = (short)447414299;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num5;
						num5++;
						num = (short)468516893;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						MixedModeTags[] array2 = new MixedModeTags[]
						{
							MixedModeTags.DD,
							MixedModeTags.DC,
							MixedModeTags.CD,
							MixedModeTags.CC
						};
						List<GClass18> list = new List<GClass18>();
						int num6 = 0;
						num = (short)362807340;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_758;
					case 17:
						num = (short)378929153;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						int[] array3;
						int num7;
						if (array3.Length == num7)
						{
							int num4 = 0;
							num = (short)127860740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)387687821;
						short num8 = num;
						num = (short)1190241677;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_26B;
						default:
							num = (short)247332864;
							if (num == 0)
							{
							}
							num = (short)300285986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 19:
						num = (short)1391263784;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						GClass18 gclass4;
						int int32_;
						gclass4.Int32_0 = int32_;
						int int32_2;
						gclass4.Int32_1 = int32_2;
						List<GClass18> list;
						list.Add(gclass4);
						num = (short)518848553;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						goto IL_D8;
					case 22:
					{
						MixedModeTags[] array4;
						if (num9 >= array4.Length)
						{
							num = (short)288620558;
							num2 = (int)((IntPtr)num);
							continue;
						}
						MixedModeTags mixedModeTags_ = array4[num9];
						int int_;
						int int_2;
						string string_ = GClass18.smethod_2(int_, int_2, mixedModeTags_);
						GClass18 gclass4 = this.method_28(string_, false);
						num = (short)2094333987;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						num3 = this.list_1.Count - 1;
						num = (short)468123649;
						if (num == 0)
						{
						}
						num = (short)534642688;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						int num6;
						int num7;
						if (num6 >= num7)
						{
							num = (short)1920008215;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array5;
						int int32_ = array5[num6];
						int[] array3;
						int int_ = array3[num6];
						int num5 = 0;
						num = (short)960364572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						num = (short)542310416;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						int num4;
						int num7;
						if (num4 >= num7)
						{
							num = (short)340459535;
							num2 = (int)((IntPtr)num);
							continue;
						}
						flag = true;
						GClass6 gclass2 = array[num4];
						GClass6 gclass = gclass6_0[num4];
						num = (short)711393285;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						goto IL_763;
					case 28:
					case 29:
						num = (short)874053677;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						num = (short)1167261733;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						goto IL_A1;
					case 32:
					{
						GClass18 gclass3;
						this.list_1.Remove(gclass3);
						goto IL_26B;
					}
					case 33:
					{
						int num6;
						num6++;
						num = (short)799866911;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						goto IL_81D;
					case 35:
					{
						GClass18 gclass4;
						if (gclass4 != null)
						{
							num = (short)125435924;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_137;
					}
					case 36:
					{
						int[] array5 = array.Select(new Func<GClass6, int>(SParameterDataSet.<>c.<>9.method_4)).ToArray<int>();
						int num7 = array5.Length;
						num = (short)196804650;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						GClass6 gclass2;
						if (gclass2.GClass5_1 != null)
						{
							num = (short)1051328529;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					}
					case 40:
					{
						GClass6 gclass;
						if (gclass.GClass5_1 == null)
						{
							num = (short)409141294;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1032519686;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 41:
						goto IL_137;
					case 42:
					{
						int[] array3 = gclass6_0.Select(new Func<GClass6, int>(SParameterDataSet.<>c.<>9.method_5)).ToArray<int>();
						num = (short)1066532882;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
					{
						GClass18 gclass3;
						if (gclass3.Boolean_1)
						{
							num = (short)2143551520;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D8;
					}
					case 44:
						num = (short)128253952;
						goto IL_A1;
					case 45:
					{
						int num5;
						int num7;
						if (num5 >= num7)
						{
							num = (short)1018626081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array5;
						int int32_2 = array5[num5];
						int[] array3;
						int int_2 = array3[num5];
						MixedModeTags[] array2;
						MixedModeTags[] array4 = array2;
						num9 = 0;
						num = (short)889978919;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
						goto IL_38;
					}
					break;
					IL_21:
					num = (short)1890648072;
					num2 = (int)((IntPtr)num);
					continue;
					IL_38:
					flag = false;
					num = (short)2116681739;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A1:
					num = (short)1357185048;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D8:
					num3--;
					num = (short)1587347459;
					num2 = (int)((IntPtr)num);
					continue;
					IL_137:
					num9++;
					num = (short)1977745420;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26B:
					num = (short)1410596885;
					num2 = (int)((IntPtr)num);
					continue;
					IL_521:
					flag = false;
					num = (short)970260527;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_758:
			throw new Exception("Can NOT remap balanced port, because ports topologies are not same.");
			IL_763:
			try
			{
				num = (short)1804140545;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						List<GClass18>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)236126210;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass5 = enumerator.Current;
						gclass5.SParameterDataSet_0 = this;
						this.list_1.Add(gclass5);
						num = (short)1797128195;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)1000013828;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_80D;
					}
					num = (short)420216832;
					num2 = (int)((IntPtr)num);
				}
				IL_80D:
				return;
			}
			finally
			{
				List<GClass18>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			IL_81D:
			throw new Exception("Can NOT remap balanced port, because ports numbers are not same.");
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0003F3E8 File Offset: 0x0003D5E8
		public SParameterDataSet method_53(DutPortsMapping dutPortsMapping_1, DutPortsMapping dutPortsMapping_2)
		{
			short num = (short)2011955200;
			switch (num)
			{
			default:
			{
				num = (short)1619525649;
				int num2 = (int)((IntPtr)num);
				SParameterDataSet sparameterDataSet;
				for (;;)
				{
					num = (short)1786223610;
					short num3 = num;
					num = (short)825727994;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_77;
					default:
						goto IL_77;
					}
					IL_33:
					int num4;
					int num5;
					if (num4 >= num5)
					{
						num = (short)286785549;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int[] array;
					int int_ = array[num4];
					int[] array2;
					int int32_ = array2[num4];
					int num6 = 0;
					num = (short)814940168;
					num2 = (int)((IntPtr)num);
					continue;
					IL_77:
					num = (short)2065039360;
					num = (short)1879441408;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						if (num5 != array2.Length)
						{
							num = (short)1622278147;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num7 = 0;
						num = (short)1351483412;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_436;
					case 2:
					{
						GClass5[] array3;
						array = array3.Select(new Func<GClass5, int>(SParameterDataSet.<>c.<>9.method_6)).ToArray<int>();
						GClass5[] array4 = dutPortsMapping_2.method_14(false);
						num = (short)547094544;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_441;
					case 4:
					case 20:
						num = (short)1752039429;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						int num7;
						if (num7 >= num5)
						{
							num = (short)398065688;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)161873938;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_33;
					case 7:
						goto IL_44C;
					case 8:
					case 10:
						num = (short)500957195;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_457;
					case 11:
					{
						if (num6 >= num5)
						{
							num = (short)1154416661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int int_2 = array[num6];
						int int32_2 = array2[num6];
						string string_ = GClass18.smethod_1(int_, int_2);
						GClass18 gclass = this.method_28(string_, false);
						num = (short)1214251031;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						GClass18 gclass;
						gclass.Int32_0 = int32_;
						int int32_2;
						gclass.Int32_1 = int32_2;
						sparameterDataSet.method_16(gclass, false);
						num = (short)592183315;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						goto IL_462;
					case 14:
					case 22:
						num = (short)725680134;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						if (!dutPortsMapping_1.method_23(dutPortsMapping_2))
						{
							num = (short)1899954177;
							num2 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet = new SParameterDataSet();
						GClass5[] array3 = dutPortsMapping_1.method_14(false);
						num = (short)2098987010;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						GClass5[] array4;
						array2 = array4.Select(new Func<GClass5, int>(SParameterDataSet.<>c.<>9.method_7)).ToArray<int>();
						num5 = array.Length;
						num = (short)830537728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						int num7;
						GClass5[] array3;
						GClass5[] array4;
						if (array3[num7].Int32_0 != array4[num7].Int32_0)
						{
							num = (short)713687047;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num7++;
						num = (short)522321924;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						goto IL_3D1;
					case 21:
						num4++;
						num = (short)1445724182;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						GClass18 gclass;
						if (gclass != null)
						{
							num = (short)942211073;
							if (num == 0)
							{
							}
							num = (short)140967948;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3D1;
					}
					case 24:
						num4 = 0;
						num = (short)53346318;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!this.method_32())
					{
						num = (short)991887369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)463405071;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3D1:
					num6++;
					num = (short)320667658;
					num2 = (int)((IntPtr)num);
				}
				IL_436:
				throw new Exception("Can NOT build a new S-Parameters Dataset, because ports topologies are not same.");
				IL_441:
				throw new Exception("Can NOT build single ended dataset, because ports numbers are not same.");
				IL_44C:
				throw new Exception("Can NOT build single ended dataset, because ports topologies are not same.");
				IL_457:
				throw new Exception("Can NOT build single ended data set because there is no existing S.E. parameters.");
				IL_462:
				sparameterDataSet.SystemZ0 = this.SystemZ0;
				sparameterDataSet.method_5(this.method_7(SParameterFrequencyUnit.MHz), "MHz");
				sparameterDataSet.DutPortsCfg = dutPortsMapping_2.method_46();
				return sparameterDataSet;
			}
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0003F884 File Offset: 0x0003DA84
		public SParameterDataSet method_54(DutPortsMapping dutPortsMapping_1, DutPortsMapping dutPortsMapping_2)
		{
			short num = (short)1303904256;
			switch (num)
			{
			default:
			{
				num = (short)1782317074;
				int num2 = (int)((IntPtr)num);
				SParameterDataSet sparameterDataSet;
				for (;;)
				{
					int num7;
					switch (num2)
					{
					case 0:
					{
						int[] array = dutPortsMapping_1.method_29(false, false).Select(new Func<GClass6, int>(SParameterDataSet.<>c.<>9.method_8)).ToArray<int>();
						num = (short)623509518;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_457;
					case 2:
						goto IL_462;
					case 3:
						goto IL_1CD;
					case 4:
					{
						int num3;
						int[] array2;
						if (num3 != array2.Length)
						{
							num = (short)1665400847;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num4 = 0;
						num = (short)2134900744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						int num5;
						num5++;
						num = (short)314966027;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (!dutPortsMapping_1.method_40(dutPortsMapping_2))
						{
							num = (short)432406530;
							num2 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet = new SParameterDataSet();
						num = (short)493813760;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						num = (short)2032074752;
						num = (short)709069338;
						short num6 = num;
						num = (short)1835436570;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							num = (short)1171128320;
							if (num == 0)
							{
							}
							int num3;
							int num4;
							if (num4 >= num3)
							{
								num = (short)418250769;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int[] array;
							int int_ = array[num4];
							int[] array2;
							int int32_ = array2[num4];
							int num5 = 0;
							num = (short)1226178570;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 8:
					case 23:
						num = (short)1985347591;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						MixedModeTags mixedModeTags;
						if (mixedModeTags != MixedModeTags.DD)
						{
							num = (short)73728024;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
					case 11:
						num = (short)1743257622;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					case 19:
						num = (short)1788411924;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						int num4;
						num4++;
						num = (short)1021509655;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int[] array2 = dutPortsMapping_2.method_29(false, false).Select(new Func<GClass6, int>(SParameterDataSet.<>c.<>9.method_9)).ToArray<int>();
						int[] array;
						int num3 = array.Length;
						num = (short)164495364;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						goto IL_46D;
					case 16:
					{
						GClass18 gclass;
						if (gclass != null)
						{
							num = (short)1865220117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CD;
					}
					case 17:
						goto IL_478;
					case 18:
						goto IL_17C;
					case 20:
					{
						MixedModeTags[] array3;
						if (num7 >= array3.Length)
						{
							num = (short)1642070021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						MixedModeTags mixedModeTags = array3[num7];
						int int_;
						int int_2;
						string string_ = GClass18.smethod_2(int_, int_2, mixedModeTags);
						GClass18 gclass = this.method_28(string_, false);
						num = (short)1662976009;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						int int32_;
						GClass18 gclass;
						gclass.Int32_0 = int32_;
						int int32_2;
						gclass.Int32_1 = int32_2;
						sparameterDataSet.method_16(gclass, false);
						num = (short)2103640067;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
					{
						int num3;
						int num5;
						if (num5 >= num3)
						{
							num = (short)1277427725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int[] array;
						int int_2 = array[num5];
						int[] array2;
						int int32_2 = array2[num5];
						MixedModeTags[] array3 = new MixedModeTags[]
						{
							MixedModeTags.DD,
							MixedModeTags.DC,
							MixedModeTags.CD,
							MixedModeTags.CC
						};
						num7 = 0;
						num = (short)1202323457;
						if (num == 0)
						{
						}
						num = (short)209190931;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)1826684953;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						break;
					default:
						goto IL_17C;
					}
					num = (short)1245773840;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17C:
					if (!this.method_41())
					{
						num = (short)89391105;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)97058822;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1CD:
					num7++;
					num = (short)335282188;
					num2 = (int)((IntPtr)num);
				}
				IL_457:
				throw new Exception("Can NOT build mixed mode data set because there is no existing mixed mode parameters.");
				IL_462:
				throw new Exception("Can NOT build a new S-Parameters Dataset, because ports topologies are not same.");
				IL_46D:
				throw new Exception("Can NOT build a new S-Parameters Dataset, because number of differential ports are not same.");
				IL_478:
				sparameterDataSet.SystemZ0 = this.SystemZ0;
				sparameterDataSet.method_5(this.method_7(SParameterFrequencyUnit.MHz), "MHz");
				sparameterDataSet.DutPortsCfg = dutPortsMapping_2.method_46();
				return sparameterDataSet;
			}
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0003FD34 File Offset: 0x0003DF34
		public void method_55(DutPortsMapping dutPortsMapping_1)
		{
			short num = (short)1392902144;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = this.method_7(SParameterFrequencyUnit.MHz).Length;
				Complex[] array = new Complex[num2];
				Complex[] array2 = new Complex[num2];
				int num3 = 0;
				num = (short)1461977092;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 9:
						num = (short)697761800;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						int num5;
						string[] array3;
						if (num5 >= array3.Length)
						{
							num = (short)1793261579;
							num4 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass = new GClass18(array3[num5]);
						gclass.SParameterDataSet_0 = this;
						gclass.method_5(array2);
						this.method_16(gclass, false);
						num5++;
						num = (short)1401159690;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						string[] array3 = dutPortsMapping_1.method_4(SignalingModes.SingleEnded);
						int num5 = 0;
						num = (short)454492166;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						string[] array3 = dutPortsMapping_1.method_1(SignalingModes.SingleEnded);
						int num5 = 0;
						num = (short)1995702272;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 5:
						num = (short)879558663;
						num4 = (int)((IntPtr)num);
						continue;
					case 6:
					case 10:
						num = (short)1481441281;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						num = (short)1609629704;
						short num6 = num;
						num = (short)2078998536;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_28A;
						default:
							num = (short)445841408;
							if (num == 0)
							{
							}
							if (num3 >= num2)
							{
								num = (short)404488195;
								num4 = (int)((IntPtr)num);
								continue;
							}
							array[num3] = new Complex(0.0, 0.0);
							array2[num3] = new Complex(1.0, 0.0);
							num3++;
							num = (short)1835532293;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
					{
						num = (short)806813697;
						if (num == 0)
						{
						}
						int num5;
						string[] array3;
						if (num5 >= array3.Length)
						{
							num = (short)1847394306;
							num4 = (int)((IntPtr)num);
							continue;
						}
						GClass18 gclass2 = new GClass18(array3[num5]);
						gclass2.SParameterDataSet_0 = this;
						gclass2.method_5(array);
						this.method_16(gclass2, false);
						num5++;
						num = (short)1146421257;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						goto IL_28A;
					}
					break;
				}
			}
			IL_28A:
			num = (short)1806368768;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0003FFD4 File Offset: 0x0003E1D4
		public void method_56(BinaryWriter binaryWriter_0)
		{
			short num = (short)971597912;
			short num2 = num;
			num = (short)2002085976;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1254162433;
				if (num == 0)
				{
				}
				num = (short)414187520;
				if (num == 0)
				{
				}
				num = (short)1134755840;
				binaryWriter_0.Write(1);
				break;
			}
			this.method_57(binaryWriter_0);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00040034 File Offset: 0x0003E234
		public static SParameterDataSet smethod_1(BinaryReader binaryReader_0)
		{
			short num = (short)133063050;
			short num2 = num;
			num = (short)80830858;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1698496513;
				if (num == 0)
				{
				}
				num = (short)552206336;
				if (num == 0)
				{
				}
				num = (short)993460224;
				if (binaryReader_0.ReadInt32() != 1)
				{
					return null;
				}
				break;
			}
			return SParameterDataSet.smethod_2(binaryReader_0);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000400B0 File Offset: 0x0003E2B0
		private void method_57(BinaryWriter binaryWriter_0)
		{
			short num = (short)930480128;
			switch (num)
			{
			}
			for (;;)
			{
				bool flag = false;
				num = (short)1601713;
				short num2 = num;
				num = (short)1309831345;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_3C7:
					binaryWriter_0.Write(flag);
					num = (short)2020409351;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_3E5;
				default:
					goto IL_3E5;
				}
				for (;;)
				{
					IL_352:
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)683016217;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_91;
					case 3:
						flag = true;
						num = (short)1163853832;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_2C2;
					case 5:
						goto IL_114;
					case 6:
						if (num4 >= num5)
						{
							num = (short)452067354;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.list_1[num4].method_20(binaryWriter_0);
						num4++;
						num = (short)784597007;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
						if (flag)
						{
							num = (short)1392640018;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C2;
					case 8:
						goto IL_3C7;
					case 9:
						num5 = 0;
						num = (short)40894488;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_26E;
					case 11:
						if (this.list_0 != null)
						{
							num = (short)328663062;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26E;
					case 12:
						if (num6 >= num7)
						{
							num = (short)406257673;
							num3 = (int)((IntPtr)num);
							continue;
						}
						binaryWriter_0.Write(this.list_0[num6]);
						num6++;
						num = (short)1432944660;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						binaryWriter_0.Write(this.bool_0);
						num7 = 0;
						num = (short)2121924619;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)903217153;
						if (num != 0)
						{
							goto IL_1B4;
						}
						goto IL_1B4;
					case 15:
						goto IL_1B4;
					case 16:
					case 20:
						num = (short)1554579468;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
						num5 = this.list_1.Count;
						num = (short)2045706242;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						this.dutPortsMapping_0.method_65(binaryWriter_0);
						num = (short)748158980;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						if (this.dutPortsMapping_0 != null)
						{
							num = (short)940834819;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C7;
					case 21:
						if (this.gclass16_0 != null)
						{
							num = (short)907935767;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_114;
					case 22:
						num7 = this.list_0.Count;
						num = (short)752091146;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
						num8 = this.gclass16_0.Length;
						num = (short)958070789;
						num3 = (int)((IntPtr)num);
						continue;
					case 24:
						if (this.list_1 != null)
						{
							num = (short)213450752;
							num = (short)28180497;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_91;
					case 25:
						if (num9 >= num8)
						{
							num = (short)980615181;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.gclass16_0[num9].method_1(binaryWriter_0);
						num9++;
						num = (short)1728643072;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
						return;
					}
					break;
					IL_91:
					binaryWriter_0.Write(num5);
					num4 = 0;
					num = (short)47906830;
					num3 = (int)((IntPtr)num);
					continue;
					IL_114:
					binaryWriter_0.Write(num8);
					num9 = 0;
					num = (short)851181569;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1B4:
					num = (short)1925316614;
					num3 = (int)((IntPtr)num);
					continue;
					IL_26E:
					binaryWriter_0.Write(num7);
					num6 = 0;
					num = (short)430309392;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2C2:
					binaryWriter_0.Write(this.double_0);
					num8 = 0;
					num = (short)133431317;
					num3 = (int)((IntPtr)num);
				}
				continue;
				IL_3E5:
				num = (short)1279262720;
				if (num == 0)
				{
				}
				num = (short)2036596755;
				num3 = (int)((IntPtr)num);
				goto IL_352;
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00040500 File Offset: 0x0003E700
		private static SParameterDataSet smethod_2(BinaryReader binaryReader_0)
		{
			short num = (short)655491072;
			switch (num)
			{
			}
			SParameterDataSet sparameterDataSet;
			for (;;)
			{
				sparameterDataSet = new SParameterDataSet();
				num = (short)281746369;
				short num2 = num;
				num = (short)1046420417;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_336:
					num = (short)1710424069;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_34A;
				default:
					goto IL_34A;
				}
				for (;;)
				{
					IL_2D9:
					int num5;
					int num7;
					int num8;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 < num5)
						{
							GClass18 gclass = GClass18.smethod_7(binaryReader_0);
							gclass.SParameterDataSet_0 = sparameterDataSet;
							sparameterDataSet.list_1.Add(gclass);
							num4++;
							num = (short)1231814668;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_336;
					}
					case 1:
					case 12:
						num = (short)993525760;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)2019885057;
						if (num != 0)
						{
							goto IL_F3;
						}
						goto IL_F3;
					case 3:
					{
						int num6;
						if (num6 >= num7)
						{
							num = (short)1884749826;
							num3 = (int)((IntPtr)num);
							continue;
						}
						GClass16 gclass2 = GClass16.smethod_0(binaryReader_0);
						sparameterDataSet.gclass16_0[num6] = gclass2;
						num6++;
						num = (short)923074567;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (num5 > 0)
						{
							num = (short)889913359;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return sparameterDataSet;
					case 5:
						return sparameterDataSet;
					case 6:
						sparameterDataSet.dutPortsMapping_0 = DutPortsMapping.smethod_8(binaryReader_0);
						num = (short)603521042;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					case 17:
						num = (short)456261635;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
					case 19:
						num = (short)1700003851;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						sparameterDataSet.list_0 = new List<double>(num8);
						int num9 = 0;
						num = (short)2107310088;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						sparameterDataSet.gclass16_0 = new GClass16[num7];
						int num6 = 0;
						num = (short)161087505;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						int num9;
						if (num9 >= num8)
						{
							num = (short)274530320;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double item = binaryReader_0.ReadDouble();
						sparameterDataSet.list_0.Add(item);
						num9++;
						num = (short)1869479936;
						num = (short)1209073683;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						if (binaryReader_0.ReadBoolean())
						{
							num = (short)91226118;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_71;
					case 14:
						if (num7 > 0)
						{
							num = (short)1880686602;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F3;
					case 15:
					{
						sparameterDataSet.list_1 = new List<GClass18>(num5);
						int num4 = 0;
						num = (short)34537473;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_3C;
					case 18:
						goto IL_71;
					case 20:
						if (num8 > 0)
						{
							num = (short)544014345;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					break;
					IL_3C:
					num5 = binaryReader_0.ReadInt32();
					num = (short)341770244;
					num3 = (int)((IntPtr)num);
					continue;
					IL_71:
					sparameterDataSet.double_0 = binaryReader_0.ReadDouble();
					num7 = binaryReader_0.ReadInt32();
					num = (short)2087714830;
					num3 = (int)((IntPtr)num);
					continue;
					IL_F3:
					sparameterDataSet.bool_0 = binaryReader_0.ReadBoolean();
					num8 = binaryReader_0.ReadInt32();
					num = (short)695140372;
					num3 = (int)((IntPtr)num);
				}
				continue;
				IL_34A:
				num = (short)120389632;
				if (num == 0)
				{
				}
				num = (short)1971716109;
				num3 = (int)((IntPtr)num);
				goto IL_2D9;
			}
			return sparameterDataSet;
		}

		// Token: 0x04000180 RID: 384
		private DutPortsMapping dutPortsMapping_0;

		// Token: 0x04000181 RID: 385
		private double double_0 = 50.0;

		// Token: 0x04000182 RID: 386
		private GClass16[] gclass16_0;

		// Token: 0x04000183 RID: 387
		private List<double> list_0;

		// Token: 0x04000184 RID: 388
		private bool bool_0;

		// Token: 0x04000185 RID: 389
		private bool bool_1;

		// Token: 0x04000186 RID: 390
		private bool bool_2;

		// Token: 0x04000187 RID: 391
		private List<GClass18> list_1;

		// Token: 0x04000188 RID: 392
		[NonSerialized]
		string string_0 = 32;

		// Token: 0x02000034 RID: 52
		[CompilerGenerated]
		private sealed class Class6
		{
			// Token: 0x06000251 RID: 593 RVA: 0x00040D98 File Offset: 0x0003EF98
			internal bool method_0(GClass18 gclass18_1)
			{
				short num = (short)1745407763;
				short num2 = num;
				num = (short)454217491;
				switch (num2 == num)
				{
				default:
					num = (short)1766588416;
					break;
				case true:
					break;
				}
				num = (short)468058112;
				if (num == 0)
				{
				}
				num = (short)854851585;
				if (num == 0)
				{
				}
				return gclass18_1.String_0.ToLower() == this.gclass18_0.String_0.ToLower();
			}

			// Token: 0x04000195 RID: 405
			public GClass18 gclass18_0;

			// Token: 0x04000196 RID: 406
			[NonSerialized]
			string string_0 = 32;
		}

		// Token: 0x02000035 RID: 53
		[CompilerGenerated]
		private sealed class Class7
		{
			// Token: 0x06000253 RID: 595 RVA: 0x00040E24 File Offset: 0x0003F024
			internal bool method_0(GClass18 gclass18_0)
			{
				short num = (short)345692296;
				short num2 = num;
				num = (short)874961032;
				switch (num2 == num)
				{
				default:
					num = (short)1796341760;
					break;
				case true:
					break;
				}
				num = (short)1981415425;
				if (num == 0)
				{
				}
				num = (short)1218445312;
				if (num == 0)
				{
				}
				return string.Compare(gclass18_0.String_0, this.string_0, true) == 0;
			}

			// Token: 0x04000197 RID: 407
			public string string_0;

			// Token: 0x04000198 RID: 408
			[NonSerialized]
			string string_1 = 32;
		}

		// Token: 0x02000036 RID: 54
		[CompilerGenerated]
		private sealed class Class8
		{
			// Token: 0x06000255 RID: 597 RVA: 0x00040EA4 File Offset: 0x0003F0A4
			internal bool method_0(GClass18 gclass18_0)
			{
				short num = (short)1890373332;
				short num2 = num;
				num = (short)246468308;
				switch (num2 == num)
				{
				default:
					num = (short)1047461888;
					break;
				case true:
					break;
				}
				num = (short)1047789568;
				if (num == 0)
				{
				}
				num = (short)794624001;
				if (num == 0)
				{
				}
				return string.Compare(gclass18_0.String_0, this.string_0, true) == 0;
			}

			// Token: 0x04000199 RID: 409
			public string string_0;

			// Token: 0x0400019A RID: 410
			[NonSerialized]
			string string_1 = 32;
		}

		// Token: 0x02000037 RID: 55
		[CompilerGenerated]
		private sealed class Class9
		{
			// Token: 0x06000257 RID: 599 RVA: 0x00040F24 File Offset: 0x0003F124
			internal bool method_0(GClass18 gclass18_0)
			{
				short num = (short)1196613266;
				short num2 = num;
				num = (short)542367378;
				switch (num2 == num)
				{
				default:
					num = (short)896860160;
					break;
				case true:
					break;
				}
				num = (short)1496514560;
				if (num == 0)
				{
				}
				num = (short)1633746945;
				if (num == 0)
				{
				}
				return string.Compare(gclass18_0.String_0, this.string_0, true) == 0;
			}

			// Token: 0x0400019B RID: 411
			public string string_0;

			// Token: 0x0400019C RID: 412
			[NonSerialized]
			string string_1 = 32;
		}

		// Token: 0x02000038 RID: 56
		[CompilerGenerated]
		private sealed class Class10
		{
			// Token: 0x06000259 RID: 601 RVA: 0x00040FA4 File Offset: 0x0003F1A4
			internal bool method_0(GClass18 gclass18_0)
			{
				short num = (short)1989800706;
				short num2 = num;
				num = (short)1198781186;
				switch (num2 == num)
				{
				default:
					num = (short)1589379072;
					break;
				case true:
					break;
				}
				num = (short)132775937;
				if (num == 0)
				{
				}
				num = (short)2070085632;
				if (num == 0)
				{
				}
				return string.Compare(gclass18_0.String_0, this.string_0, true) == 0;
			}

			// Token: 0x0600025A RID: 602 RVA: 0x00041024 File Offset: 0x0003F224
			internal bool method_1(GClass18 gclass18_0)
			{
				short num = (short)1497866671;
				short num2 = num;
				num = (short)1999282607;
				switch (num2 == num)
				{
				default:
					num = (short)946339840;
					break;
				case true:
					break;
				}
				num = (short)864419841;
				if (num == 0)
				{
				}
				num = (short)1167589376;
				if (num == 0)
				{
				}
				return string.Compare(gclass18_0.String_0, this.string_0, true) == 0;
			}

			// Token: 0x0400019D RID: 413
			public string string_0;

			// Token: 0x0400019E RID: 414
			[NonSerialized]
			string string_1 = 32;
		}
	}
}
