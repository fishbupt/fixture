using System;
using System.Collections.Generic;
using System.Text;
using AFR.Data;

// Token: 0x02000011 RID: 17
public class GClass14
{
	// Token: 0x060000AD RID: 173 RVA: 0x0000FEFC File Offset: 0x0000E0FC
	public void method_0(int int_0, int int_1)
	{
		for (;;)
		{
			int num = 0;
			short num2 = (short)1667432449;
			if (num2 != 0)
			{
			}
			num2 = (short)463985501;
			short num3 = num2;
			num2 = (short)258399069;
			List<string> list;
			int num4;
			switch ((num3 == num2) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_115:
				num2 = (short)1695875072;
				this.list_0.Add(list);
				num++;
				num2 = (short)1499070469;
				num4 = (int)((IntPtr)num2);
				break;
			default:
				num2 = (short)1113456640;
				if (num2 == 0)
				{
				}
				num2 = (short)810811399;
				num4 = (int)((IntPtr)num2);
				break;
			}
			for (;;)
			{
				switch (num4)
				{
				case 0:
				{
					if (num >= int_0)
					{
						num2 = (short)930873346;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					list = new List<string>();
					int num5 = 0;
					num2 = (short)1199964164;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				case 1:
				case 4:
					num2 = (short)1828061187;
					num4 = (int)((IntPtr)num2);
					continue;
				case 2:
					return;
				case 3:
				{
					int num5;
					if (num5 >= int_1)
					{
						num2 = (short)480772102;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					list.Add(string.Empty);
					num5++;
					num2 = (short)637796353;
					num4 = (int)((IntPtr)num2);
					continue;
				}
				case 5:
				case 7:
					num2 = (short)1366032384;
					num4 = (int)((IntPtr)num2);
					continue;
				case 6:
					goto IL_115;
				}
				break;
			}
		}
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00010068 File Offset: 0x0000E268
	public int method_1()
	{
		short num = (short)685954413;
		short num2 = num;
		num = (short)1251202413;
		switch (num2 == num)
		{
		default:
			num = (short)874774528;
			num = (short)954531840;
			if (num == 0)
			{
			}
			num = (short)785645569;
			if (num == 0)
			{
			}
			return this.list_0.Count;
		}
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000100DC File Offset: 0x0000E2DC
	public int method_2()
	{
		short num = (short)365297665;
		if (num == 0)
		{
		}
		num = (short)1975476569;
		short num2 = num;
		num = (short)793207129;
		switch (num2 == num)
		{
		default:
			num = (short)512950272;
			break;
		case true:
			break;
		}
		num = (short)358744064;
		if (num == 0)
		{
		}
		return this.list_0[0].Count;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00010158 File Offset: 0x0000E358
	public void method_3(int int_0, int int_1, string string_1)
	{
		short num = (short)718568305;
		short num2 = num;
		num = (short)1738242929;
		switch (num2 == num)
		{
		default:
			num = (short)1982791680;
			num = (short)700841985;
			if (num == 0)
			{
			}
			num = (short)654704640;
			if (num == 0)
			{
			}
			this.list_0[int_0][int_1] = string_1;
			return;
		}
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000101D4 File Offset: 0x0000E3D4
	public string method_4(int int_0, int int_1)
	{
		short num = (short)281365609;
		short num2 = num;
		num = (short)619465833;
		switch (num2 == num)
		{
		default:
			num = (short)395968512;
			num = (short)1508179969;
			if (num == 0)
			{
			}
			num = (short)540409856;
			if (num == 0)
			{
			}
			return this.list_0[int_0][int_1];
		}
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00010250 File Offset: 0x0000E450
	public string method_5(int int_0)
	{
		string text;
		short num2;
		for (;;)
		{
			List<string> list = this.list_0[int_0];
			text = list[0];
			int num = 1;
			num2 = (short)803471363;
			int num3 = (int)((IntPtr)num2);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					num2 = (short)206115971;
					short num4 = num2;
					num2 = (short)1012667523;
					switch ((num4 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_06;
					}
					goto Block_2;
				}
				case 1:
				case 3:
					goto IL_06;
				case 2:
					if (num >= list.Count)
					{
						num2 = (short)1473773568;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					text = text + "," + list[num];
					num++;
					num2 = (short)38469632;
					num2 = (short)1281687553;
					num3 = (int)((IntPtr)num2);
					continue;
				}
				break;
				IL_06:
				num2 = (short)1850998785;
				if (num2 == 0)
				{
				}
				num2 = (short)474611714;
				num3 = (int)((IntPtr)num2);
			}
		}
		Block_2:
		num2 = (short)1853882368;
		if (num2 == 0)
		{
		}
		return text;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00010360 File Offset: 0x0000E560
	public string method_6(DutPortsMapping dutPortsMapping_0)
	{
		short num = (short)2060779520;
		switch (num)
		{
		default:
		{
			num = (short)1172045833;
			int num2 = (int)((IntPtr)num);
			StringBuilder stringBuilder;
			for (;;)
			{
				int[] array;
				int item3;
				switch (num2)
				{
				case 0:
				case 2:
					num = (short)420085774;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					if (array.Length != 2)
					{
						num = (short)1206124550;
						num2 = (int)((IntPtr)num);
						continue;
					}
					string text;
					stringBuilder.Append(string.Format(" {0}{1},{2}", text, array[0], array[1]));
					num = (short)275841034;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					num = (short)43581441;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				case 16:
					num = (short)1630666764;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					string text;
					if (text == "S")
					{
						num = (short)268369933;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_53B;
				}
				case 6:
					goto IL_541;
				case 7:
					goto IL_547;
				case 8:
					if (array != null)
					{
						num = (short)604700675;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_541;
				case 9:
					goto IL_3E7;
				case 10:
				case 21:
				{
					int num3;
					num3++;
					num = (short)1694433282;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					num = (short)1521221649;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
				{
					int num4;
					int count;
					if (num4 >= count)
					{
						num = (short)998440980;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					Tuple<string, int, int> tuple = GClass19.smethod_15(list[num4]);
					string item = tuple.Item1.Substring(1);
					int item2 = tuple.Item3;
					Tuple<string, int>[] array2;
					array2[num4] = new Tuple<string, int>(item, item2);
					num4++;
					num = (short)1836384272;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 13:
				{
					string text;
					stringBuilder.Append(string.Format(" {0}{1}", text, item3));
					num = (short)142802965;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num = (short)1205927954;
						num2 = (int)((IntPtr)num);
						continue;
					}
					Tuple<string, int>[] array2;
					Tuple<string, int> tuple2 = array2[num3];
					string text = tuple2.Item1.ToUpper();
					item3 = tuple2.Item2;
					num = (short)1765867539;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 15:
				{
					if (this.list_0[0].Count == 0)
					{
						num = (short)1910964231;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<string> list = this.list_0[0];
					List<string>.Enumerator enumerator = list.GetEnumerator();
					num = (short)1948516374;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 17:
				{
					string text;
					if (text == "C")
					{
						num = (short)1642332183;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)891879424;
					num = (short)766902277;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 18:
					goto IL_54D;
				case 19:
				{
					string text;
					if (!(text == "D"))
					{
						num = (short)1650196491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 20:
				{
					stringBuilder = new StringBuilder();
					int num3 = 0;
					num = (short)1795686401;
					if (num == 0)
					{
					}
					num = (short)1807876096;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 22:
				{
					try
					{
						num = (short)1174274054;
						num2 = (int)((IntPtr)num);
						string empty;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_187;
							case 1:
							{
								List<string>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = (short)51118082;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)528744452;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 2:
								num = (short)692191232;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								goto IL_189;
							case 4:
							{
								List<string>.Enumerator enumerator;
								if (!GClass19.smethod_0(enumerator.Current))
								{
									num = (short)2117140485;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 5:
								empty = string.Empty;
								num = (short)1334378499;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)751510387;
							short num5 = num;
							num = (short)2119508851;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1822621696;
								if (num == 0)
								{
								}
								num = (short)1576927233;
								num2 = (int)((IntPtr)num);
								break;
							}
						}
						IL_187:
						goto IL_19C;
						IL_189:
						return empty;
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					IL_19C:
					List<string> list;
					int count = list.Count;
					Tuple<string, int>[] array2 = new Tuple<string, int>[count];
					int num4 = 0;
					num = (short)2004484100;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 23:
					break;
				case 24:
					num = (short)1997799439;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_3E7;
				}
				array = dutPortsMapping_0.method_18(item3);
				num = (short)217579528;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3E7:
				if (this.list_0.Count == 0)
				{
					goto IL_547;
				}
				num = (short)896008216;
				num2 = (int)((IntPtr)num);
			}
			IL_53B:
			return string.Empty;
			IL_541:
			return string.Empty;
			IL_547:
			return string.Empty;
			IL_54D:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000108E0 File Offset: 0x0000EAE0
	public static GClass14 smethod_0()
	{
		short num = (short)492902410;
		short num2 = num;
		num = (short)728373258;
		switch (num2 == num)
		{
		default:
		{
			num = (short)386203648;
			num = (short)468385793;
			if (num == 0)
			{
			}
			num = (short)277807104;
			if (num == 0)
			{
			}
			GClass14 gclass = new GClass14();
			gclass.method_0(1, 1);
			gclass.method_3(0, 0, "S11");
			return gclass;
		}
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00010964 File Offset: 0x0000EB64
	public static GClass14 smethod_1()
	{
		short num = (short)1191181196;
		short num2 = num;
		num = (short)332594060;
		switch (num2 == num)
		{
		default:
		{
			num = (short)424673280;
			num = (short)1265893377;
			if (num == 0)
			{
			}
			num = (short)719847424;
			if (num == 0)
			{
			}
			GClass14 gclass = new GClass14();
			gclass.method_0(1, 4);
			gclass.method_3(0, 0, "S11");
			gclass.method_3(0, 1, "S21");
			gclass.method_3(0, 2, "S12");
			gclass.method_3(0, 3, "S22");
			return gclass;
		}
		}
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00010A10 File Offset: 0x0000EC10
	public static GClass14 smethod_2()
	{
		short num = (short)1867954536;
		short num2 = num;
		num = (short)785365352;
		switch (num2 == num)
		{
		default:
			num = (short)713359360;
			num = (short)1909719041;
			if (num == 0)
			{
			}
			num = (short)1669988352;
			if (num == 0)
			{
			}
			return GClass14.smethod_3(4);
		}
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00010A80 File Offset: 0x0000EC80
	public static GClass14 smethod_3(int int_0)
	{
		short num = (short)570490880;
		switch (num)
		{
		default:
		{
			num = (short)613744656;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				GClass14 gclass;
				int num4;
				string string_;
				switch (num2)
				{
				case 0:
				case 1:
					num = (short)1966473229;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				case 10:
					num = (short)1228210188;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_29C;
				case 4:
					goto IL_81;
				case 5:
					if (num3 <= 9)
					{
						num = (short)68354054;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E2;
				case 6:
					num = (short)135659534;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_1E2;
				case 8:
					return gclass;
				case 9:
					if (int_0 == 2)
					{
						num = (short)1805516815;
						num2 = (int)((IntPtr)num);
						continue;
					}
					gclass = new GClass14();
					gclass.method_0(int_0, int_0);
					num3 = 1;
					num = (short)1135149058;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					num3++;
					num = (short)279445514;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (num3 > int_0)
					{
						num = (short)2144010248;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)754188288;
					num4 = 1;
					num = (short)345767936;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
				{
					if (num4 > int_0)
					{
						num = (short)1820983307;
						num2 = (int)((IntPtr)num);
						continue;
					}
					string_ = string.Format("S{0}{1}", num3, num4);
					num = (short)304746729;
					short num5 = num;
					num = (short)2084835561;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_65;
					default:
						num = (short)1621688320;
						if (num == 0)
						{
						}
						num = (short)1672478725;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 14:
					goto IL_65;
				case 15:
					goto IL_2A4;
				}
				if (int_0 == 1)
				{
					num = (short)2043215875;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1403977737;
				num2 = (int)((IntPtr)num);
				continue;
				IL_65:
				if (num4 > 9)
				{
					num = (short)1803747335;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_81:
				gclass.method_3(num3 - 1, num4 - 1, string_);
				num4++;
				num = (short)343801857;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1E2:
				string_ = string.Format("S{0}_{1}", num3, num4);
				num = (short)1499791364;
				num2 = (int)((IntPtr)num);
			}
			IL_29C:
			return GClass14.smethod_0();
			IL_2A4:
			num = (short)159383553;
			if (num == 0)
			{
			}
			return GClass14.smethod_1();
		}
		}
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00010D48 File Offset: 0x0000EF48
	public static GClass14 smethod_4()
	{
		short num = (short)1029451509;
		short num2 = num;
		num = (short)1870933749;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1479081984;
			num = (short)500301824;
			if (num == 0)
			{
			}
			num = (short)1985347585;
			if (num == 0)
			{
			}
			GClass14 gclass = new GClass14();
			gclass.method_0(1, 4);
			gclass.method_3(0, 0, "Sdd11");
			gclass.method_3(0, 1, "Sdc11");
			gclass.method_3(0, 2, "Scd11");
			gclass.method_3(0, 3, "Scc11");
			return gclass;
		}
		}
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00010DF4 File Offset: 0x0000EFF4
	public static GClass14 smethod_5()
	{
		short num = (short)1459713099;
		short num2 = num;
		num = (short)1748989003;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1286864896;
			num = (short)865468417;
			if (num == 0)
			{
			}
			num = (short)764215296;
			if (num == 0)
			{
			}
			GClass14 gclass = new GClass14();
			gclass.method_0(4, 4);
			gclass.method_3(0, 0, "Sdd11");
			gclass.method_3(0, 1, "Sdc11");
			gclass.method_3(0, 2, "Sdd12");
			gclass.method_3(0, 3, "Sdc12");
			gclass.method_3(1, 0, "Scd11");
			gclass.method_3(1, 1, "Scc11");
			gclass.method_3(1, 2, "Scd12");
			gclass.method_3(1, 3, "Scc12");
			gclass.method_3(2, 0, "Sdd21");
			gclass.method_3(2, 1, "Sdc21");
			gclass.method_3(2, 2, "Sdd22");
			gclass.method_3(2, 3, "Sdc22");
			gclass.method_3(3, 0, "Scd21");
			gclass.method_3(3, 1, "Scc21");
			gclass.method_3(3, 2, "Scd22");
			gclass.method_3(3, 3, "Scc22");
			return gclass;
		}
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00010F3C File Offset: 0x0000F13C
	public static GClass14 smethod_6(int int_0)
	{
		short num = (short)1096417280;
		switch (num)
		{
		default:
		{
			num = (short)1942814720;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_46A;
				case 1:
				{
					int num3;
					if (num3 > int_0)
					{
						num = (short)1990852612;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num4;
					list.Add(GClass18.smethod_2(num4, num3, MixedModeTags.DC));
					num3++;
					num = (short)533266439;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 10:
					num = (short)1307181070;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				case 34:
					num = (short)1807810568;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					int num4;
					num4++;
					num = (short)1965555746;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				case 20:
					num = (short)1423769611;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					int num5;
					if (num5 <= int_0)
					{
						List<string> list;
						int num6;
						list.Add(GClass18.smethod_2(num6, num5, MixedModeTags.CD));
						num5++;
						num = (short)1014824981;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 7:
				case 18:
					num = (short)1095696385;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					int num4;
					if (num4 > int_0)
					{
						num = (short)241041431;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num7 = 1;
					num = (short)1704394762;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
					goto IL_530;
				case 11:
				{
					num = (short)1856045057;
					if (num == 0)
					{
					}
					int num8;
					if (num8 > int_0)
					{
						num = (short)278003728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num6;
					list.Add(GClass18.smethod_2(num6, num8, MixedModeTags.CC));
					num8++;
					num = (short)667877396;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
				case 21:
					num = (short)1527447558;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
				{
					int num6;
					if (num6 > int_0)
					{
						num = (short)1371734047;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num5 = 1;
					num = (short)1421606924;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
				{
					num = (short)342793538;
					short num9 = num;
					num = (short)473013570;
					switch ((num9 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1270218752;
						if (num == 0)
						{
						}
						int num7;
						if (num7 > int_0)
						{
							num = (short)1645281304;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<string> list;
						int num4;
						list.Add(GClass18.smethod_2(num4, num7, MixedModeTags.DD));
						num7++;
						num = (short)1172439042;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 15:
				{
					num = (short)2056585216;
					int num10;
					num10++;
					num = (short)166789152;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				{
					int num6;
					num6++;
					num = (short)193265697;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 17:
				case 32:
					num = (short)22741018;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
				case 29:
					num = (short)934674454;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
				{
					int num11;
					int num12;
					if (num11 >= num12)
					{
						num = (short)1567031311;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num13;
					string string_ = list[num13];
					num13++;
					int num10;
					GClass14 gclass;
					gclass.method_3(num10, num11, string_);
					num11++;
					num = (short)233766941;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 23:
				{
					int num6 = 1;
					num = (short)1095630873;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 24:
				{
					int num3 = 1;
					num = (short)1529282578;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 25:
				case 33:
					num = (short)100663309;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
				{
					int num10;
					int num12;
					if (num10 >= num12)
					{
						num = (short)1751842843;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num11 = 0;
					num = (short)2084700179;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 27:
				{
					GClass14 gclass;
					return gclass;
				}
				case 28:
				{
					int num8 = 1;
					num = (short)127533061;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 30:
				{
					if (int_0 == 2)
					{
						num = (short)1250361353;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num12 = int_0 * 2;
					List<string> list = new List<string>(num12 * num12);
					int num4 = 1;
					num = (short)1799421955;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 31:
				{
					GClass14 gclass = new GClass14();
					int num12;
					gclass.method_0(num12, num12);
					int num13 = 0;
					int num10 = 0;
					num = (short)1837432849;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 35:
					goto IL_538;
				default:
					goto IL_46A;
				}
				num = (short)547291164;
				num2 = (int)((IntPtr)num);
				continue;
				IL_46A:
				if (int_0 == 1)
				{
					num = (short)1641283619;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)398786590;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_530:
			return GClass14.smethod_5();
			IL_538:
			return GClass14.smethod_4();
		}
		}
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00011488 File Offset: 0x0000F688
	public static GClass14 smethod_7(int int_0)
	{
		short num = (short)1946681344;
		switch (num)
		{
		}
		int num2;
		for (;;)
		{
			num2 = int_0 / 2;
			num = (short)1676607491;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				int num8;
				switch (num3)
				{
				case 0:
					num = (short)153812992;
					goto IL_139;
				case 1:
					goto IL_2E8;
				case 2:
				case 14:
					num = (short)1289224231;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					if (int_0 % 2 == 0)
					{
						num = (short)721485850;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num4 = num2 + 1;
					List<string> list = new List<string>(int_0 * int_0);
					int num5 = 1;
					num = (short)2131099668;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 22:
					num = (short)968622081;
					num3 = (int)((IntPtr)num);
					continue;
				case 5:
				case 27:
				{
					num = (short)650490836;
					short num6 = num;
					num = (short)1953608660;
					switch ((num6 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2E8;
					default:
						num = (short)117309440;
						if (num == 0)
						{
						}
						num = (short)1927217182;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 6:
				case 25:
					num = (short)1013317673;
					num3 = (int)((IntPtr)num);
					continue;
				case 7:
				case 33:
					num = (short)780206099;
					num3 = (int)((IntPtr)num);
					continue;
				case 8:
				case 24:
					num = (short)1120534568;
					num3 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					int num5;
					if (num5 > num2)
					{
						num = (short)1725562891;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num7 = 1;
					num = (short)973013000;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				case 32:
					num = (short)1575288845;
					num3 = (int)((IntPtr)num);
					continue;
				case 11:
					num8 = 1;
					num = (short)480247812;
					num3 = (int)((IntPtr)num);
					continue;
				case 12:
				case 20:
					num = (short)1977483273;
					num3 = (int)((IntPtr)num);
					continue;
				case 13:
				{
					int num9;
					if (num9 > num2)
					{
						num = (short)1272053797;
						num3 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					list.Add(GClass18.smethod_2(num8, num9, MixedModeTags.CD));
					num9++;
					num = (short)760086560;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 15:
				{
					int num10;
					if (num10 > num2)
					{
						num = (short)2087714844;
						num3 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					list.Add(GClass18.smethod_2(num8, num10, MixedModeTags.CC));
					num10++;
					num = (short)244580375;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				{
					int num11;
					num11++;
					num = (short)932118533;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 17:
				{
					int num12 = 1;
					num = (short)1733754916;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 18:
				{
					int num13 = 1;
					num = (short)98172934;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 19:
				{
					int num14;
					if (num14 > num2)
					{
						num = (short)527564821;
						num3 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num5;
					list.Add(GClass18.smethod_2(num5, num14, MixedModeTags.DC));
					num14++;
					num = (short)1231159303;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 21:
				{
					int num4;
					List<string> list;
					int num5;
					list.Add(GClass18.smethod_2(num5, num4, MixedModeTags.DS));
					num5++;
					num = (short)2091188236;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 23:
				case 38:
					num = (short)1101987855;
					num3 = (int)((IntPtr)num);
					continue;
				case 26:
					goto IL_647;
				case 28:
				{
					int num4;
					List<string> list;
					list.Add(GClass18.smethod_2(num8, num4, MixedModeTags.CS));
					num8++;
					num = (short)575340566;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 29:
				{
					num = (short)1323237377;
					if (num == 0)
					{
					}
					int num4;
					List<string> list;
					list.Add(GClass18.smethod_2(num4, num4, MixedModeTags.SS));
					GClass14 gclass = new GClass14();
					gclass.method_0(int_0, int_0);
					int num15 = 0;
					int num11 = 0;
					num = (short)429981723;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 30:
				{
					int num11;
					if (num11 >= int_0)
					{
						num = (short)858980387;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num16 = 0;
					num = (short)2131558402;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 31:
				{
					int num12;
					if (num12 > num2)
					{
						num = (short)134479901;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num4;
					List<string> list;
					list.Add(GClass18.smethod_2(num4, num12, MixedModeTags.SC));
					num12++;
					num = (short)1665597440;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 34:
				{
					int num14 = 1;
					num = (short)1629093921;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 35:
				{
					GClass14 gclass;
					return gclass;
				}
				case 36:
					goto IL_139;
				case 37:
				{
					int num10 = 1;
					num = (short)1914241062;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 39:
				{
					int num16;
					if (num16 >= int_0)
					{
						num = (short)710475792;
						num3 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num15;
					string string_ = list[num15];
					num15++;
					int num11;
					GClass14 gclass;
					gclass.method_3(num11, num16, string_);
					num16++;
					num = (short)462880782;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 40:
				{
					int num7;
					if (num7 > num2)
					{
						num = (short)432996386;
						num3 = (int)((IntPtr)num);
						continue;
					}
					List<string> list;
					int num5;
					list.Add(GClass18.smethod_2(num5, num7, MixedModeTags.DD));
					num7++;
					num = (short)529006616;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 41:
				{
					int num13;
					if (num13 > num2)
					{
						num = (short)1464336401;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int num4;
					List<string> list;
					list.Add(GClass18.smethod_2(num4, num13, MixedModeTags.SD));
					num13++;
					num = (short)161611801;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_139:
				num = (short)775421983;
				num3 = (int)((IntPtr)num);
				continue;
				IL_2E8:
				if (num8 > num2)
				{
					num = (short)1728184338;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					int num9 = 1;
					num = (short)1535049738;
					num3 = (int)((IntPtr)num);
				}
			}
		}
		IL_647:
		return GClass14.smethod_6(num2);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00011AE8 File Offset: 0x0000FCE8
	public static GClass14 smethod_8(int int_0, MixedModeTags mixedModeTags_0)
	{
		short num = (short)2081751040;
		switch (num)
		{
		default:
		{
			num = (short)1243086848;
			GClass14 gclass;
			for (;;)
			{
				List<string> list = new List<string>(int_0 * int_0);
				int num2 = 1;
				num = (short)1878589458;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 > int_0)
						{
							num = (short)560463875;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num4 = 1;
						num = (short)892862471;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						int num4;
						if (num4 > int_0)
						{
							num = (short)1661337616;
							num3 = (int)((IntPtr)num);
							continue;
						}
						list.Add(GClass18.smethod_2(num2, num4, mixedModeTags_0));
						num4++;
						num = (short)291110924;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						int num5;
						int num6;
						if (num5 >= num6)
						{
							num = (short)1457586191;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num7;
						string string_ = list[num7];
						num7++;
						int num8;
						gclass.method_3(num8, num5, string_);
						num5++;
						num = (short)1784217604;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						gclass = new GClass14();
						int num9 = int_0;
						int num6 = int_0;
						num = (short)505217037;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 11:
						num = (short)1802305537;
						if (num == 0)
						{
						}
						num = (short)93192194;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_E7;
					case 6:
					case 9:
						num = (short)1750597649;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					case 12:
						num = (short)1295450113;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						return gclass;
					case 10:
					case 18:
						num = (short)1218641920;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						if (int_0 == 2)
						{
							num = (short)767688718;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E7;
					case 14:
					{
						int num9 = 1;
						int num6 = 4;
						num = (short)1587150853;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int num8;
						num8++;
						num = (short)424607753;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num2++;
						num = (short)742916106;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						int num8;
						int num9;
						if (num8 >= num9)
						{
							num = (short)196280328;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 0;
						num = (short)1824718859;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_E7:
					num = (short)379783630;
					short num10 = num;
					num = (short)451480014;
					switch ((num10 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return gclass;
					default:
					{
						num = (short)449576960;
						if (num == 0)
						{
						}
						int num6;
						int num9;
						gclass.method_0(num9, num6);
						int num7 = 0;
						int num8 = 0;
						num = (short)1788215302;
						num3 = (int)((IntPtr)num);
						break;
					}
					}
				}
			}
			return gclass;
		}
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00011DF4 File Offset: 0x0000FFF4
	public static GClass14 smethod_9(int int_0)
	{
		short num = (short)1801256960;
		switch (num)
		{
		}
		GClass14 gclass;
		for (;;)
		{
			int num2 = int_0 + 1;
			gclass = new GClass14();
			gclass.method_0(1, int_0);
			int num3 = 1;
			num = (short)1070137344;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				string string_;
				switch (num4)
				{
				case 0:
					goto IL_7C;
				case 1:
					return gclass;
				case 2:
				{
					if (num3 <= int_0)
					{
						num = (short)2021720064;
						string_ = string.Format("SDS{0}{1}", num3, num2);
						num = (short)917176328;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)78409199;
					short num5 = num;
					num = (short)2131521007;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_AF;
					default:
						num = (short)2077687808;
						if (num == 0)
						{
						}
						num = (short)1817051137;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_AF;
				case 4:
					num = (short)1059782661;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
					if (num2 > 9)
					{
						num = (short)817889286;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_AF;
				case 6:
					goto IL_3D;
				case 7:
					num = (short)1455161345;
					if (num == 0)
					{
						goto IL_7C;
					}
					goto IL_7C;
				case 8:
					if (num3 <= 9)
					{
						num = (short)1903886340;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3D;
				}
				break;
				IL_3D:
				string_ = string.Format("SDS{0}_{1}", num3, num2);
				num = (short)628097027;
				num4 = (int)((IntPtr)num);
				continue;
				IL_7C:
				num = (short)574029826;
				num4 = (int)((IntPtr)num);
				continue;
				IL_AF:
				gclass.method_3(0, num3 - 1, string_);
				num3++;
				num = (short)92340231;
				num4 = (int)((IntPtr)num);
			}
		}
		return gclass;
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00011FD0 File Offset: 0x000101D0
	public static GClass14 smethod_10(int int_0)
	{
		short num = (short)1238827008;
		switch (num)
		{
		}
		GClass14 gclass;
		for (;;)
		{
			int num2 = int_0 + 1;
			gclass = new GClass14();
			gclass.method_0(1, int_0);
			int num3 = 1;
			num = (short)1129381888;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				string string_;
				switch (num4)
				{
				case 0:
				case 7:
					num = (short)331350018;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					return gclass;
				case 2:
				{
					if (num3 <= int_0)
					{
						num = (short)1799553024;
						string_ = string.Format("SCS{0}{1}", num3, num2);
						num = (short)628359176;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)168284785;
					short num5 = num;
					num = (short)456184433;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_9E;
					default:
						num = (short)931004416;
						if (num == 0)
						{
						}
						num = (short)1588985857;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_9E;
				case 4:
					num = (short)1915551749;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
					if (num2 > 9)
					{
						num = (short)1967849478;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9E;
				case 6:
					goto IL_3D;
				case 8:
					if (num3 <= 9)
					{
						num = (short)1075838980;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3D;
				}
				break;
				IL_3D:
				string_ = string.Format("SCS{0}_{1}", num3, num2);
				num = (short)1056833539;
				num4 = (int)((IntPtr)num);
				continue;
				IL_9E:
				num = (short)1512701953;
				if (num == 0)
				{
				}
				gclass.method_3(0, num3 - 1, string_);
				num3++;
				num = (short)650182663;
				num4 = (int)((IntPtr)num);
			}
		}
		return gclass;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000121AC File Offset: 0x000103AC
	public static GClass14 smethod_11(int int_0)
	{
		short num = (short)680067072;
		switch (num)
		{
		}
		GClass14 gclass;
		for (;;)
		{
			int num2 = int_0 + 1;
			gclass = new GClass14();
			gclass.method_0(1, int_0);
			int num3 = 1;
			num = (short)1831010304;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				string string_;
				switch (num4)
				{
				case 0:
				case 7:
					num = (short)1873543170;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					return gclass;
				case 2:
				{
					if (num3 <= int_0)
					{
						string_ = string.Format("SSD{0}{1}", num2, num3);
						num = (short)210042880;
						num = (short)1599078408;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)652588044;
					short num5 = num;
					num = (short)1686942732;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_9E;
					default:
						num = (short)1252524033;
						if (num == 0)
						{
						}
						num = (short)35913728;
						if (num == 0)
						{
						}
						num = (short)304807937;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_9E;
				case 4:
					num = (short)1839988741;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
					if (num2 > 9)
					{
						num = (short)1406861318;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9E;
				case 6:
					goto IL_3D;
				case 8:
					if (num3 <= 9)
					{
						num = (short)371720196;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3D;
				}
				break;
				IL_3D:
				string_ = string.Format("SSD{0}_{1}", num2, num3);
				num = (short)1150943235;
				num4 = (int)((IntPtr)num);
				continue;
				IL_9E:
				gclass.method_3(0, num3 - 1, string_);
				num3++;
				num = (short)1770782727;
				num4 = (int)((IntPtr)num);
			}
		}
		return gclass;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00012388 File Offset: 0x00010588
	public static GClass14 smethod_12(int int_0)
	{
		short num = (short)1475805184;
		switch (num)
		{
		}
		GClass14 gclass;
		for (;;)
		{
			int num2 = int_0 + 1;
			gclass = new GClass14();
			gclass.method_0(1, int_0);
			int num3 = 1;
			num = (short)635764736;
			int num4 = (int)((IntPtr)num);
			for (;;)
			{
				string string_;
				switch (num4)
				{
				case 0:
				case 7:
					num = (short)2142109698;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					return gclass;
				case 2:
				{
					if (num3 <= int_0)
					{
						string_ = string.Format("SSC{0}{1}", num2, num3);
						num = (short)1370357760;
						num = (short)342163457;
						if (num == 0)
						{
						}
						num = (short)887750664;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1488121210;
					short num5 = num;
					num = (short)1194978682;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_9E;
					default:
						num = (short)1793327104;
						if (num == 0)
						{
						}
						num = (short)1800863745;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_9E;
				case 4:
					num = (short)492961797;
					num4 = (int)((IntPtr)num);
					continue;
				case 5:
					if (num2 > 9)
					{
						num = (short)1185021958;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9E;
				case 6:
					goto IL_3D;
				case 8:
					if (num3 <= 9)
					{
						num = (short)2083454980;
						num4 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3D;
				}
				break;
				IL_3D:
				string_ = string.Format("SSC{0}_{1}", num2, num3);
				num = (short)1267531779;
				num4 = (int)((IntPtr)num);
				continue;
				IL_9E:
				gclass.method_3(0, num3 - 1, string_);
				num3++;
				num = (short)396230663;
				num4 = (int)((IntPtr)num);
			}
		}
		return gclass;
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00012564 File Offset: 0x00010764
	private static GClass14 smethod_13(GClass14 gclass14_0, GClass14 gclass14_1)
	{
		short num = (short)1820262400;
		switch (num)
		{
		}
		GClass14 gclass;
		for (;;)
		{
			num = (short)349940323;
			short num2 = num;
			num = (short)499296867;
			int num3;
			int num4;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_20A:
				num3 = 0;
				num = (short)1955659790;
				num4 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_221;
			default:
				goto IL_221;
			}
			int num5;
			int num6;
			int num8;
			int num9;
			for (;;)
			{
				IL_1C1:
				switch (num4)
				{
				case 0:
				case 5:
					num = (short)112394255;
					num4 = (int)((IntPtr)num);
					continue;
				case 1:
					num = (short)2116026369;
					if (num == 0)
					{
					}
					num3++;
					num = (short)1353580556;
					num4 = (int)((IntPtr)num);
					continue;
				case 2:
					return gclass;
				case 3:
				{
					if (num5 >= num6)
					{
						num = (short)1161101323;
						num4 = (int)((IntPtr)num);
						continue;
					}
					int num7 = 0;
					num = (short)1367605256;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 13:
					num = (short)1137967107;
					num4 = (int)((IntPtr)num);
					continue;
				case 6:
				case 8:
					num = (short)2107244551;
					num4 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					int num7;
					if (num7 >= num8)
					{
						num = (short)494075913;
						num4 = (int)((IntPtr)num);
						continue;
					}
					gclass.method_3(num5, num7, gclass14_0.method_4(num5, num7));
					num7++;
					num = (short)381288454;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 9:
					num5++;
					num = (short)1675231245;
					num4 = (int)((IntPtr)num);
					continue;
				case 10:
				{
					if (num3 >= num9)
					{
						num = (short)1133641730;
						num4 = (int)((IntPtr)num);
						continue;
					}
					int num10 = 0;
					num = (short)75300869;
					num4 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					goto IL_20A;
				case 12:
				case 14:
					num = (short)523763722;
					num4 = (int)((IntPtr)num);
					continue;
				case 15:
				{
					int num10;
					if (num10 >= num8)
					{
						num = (short)379518977;
						num4 = (int)((IntPtr)num);
						continue;
					}
					gclass.method_3(num6 + num3, num10, gclass14_1.method_4(num3, num10));
					num10++;
					num = (short)1522532352;
					num4 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
			}
			continue;
			IL_221:
			num = (short)1662189568;
			if (num == 0)
			{
			}
			num = (short)1533280256;
			gclass = new GClass14();
			num6 = gclass14_0.method_1();
			num9 = gclass14_1.method_1();
			int int_ = num6 + num9;
			num8 = gclass14_0.method_2();
			gclass.method_0(int_, num8);
			num5 = 0;
			num = (short)578093060;
			num4 = (int)((IntPtr)num);
			goto IL_1C1;
		}
		return gclass;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00012828 File Offset: 0x00010A28
	public static GClass14 smethod_14(int int_0)
	{
		short num;
		for (;;)
		{
			num = (short)1007484930;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_73;
				case 1:
					if (int_0 == 2)
					{
						num = (short)1024720896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_BB;
				case 3:
					goto IL_D1;
				}
				if (int_0 == 1)
				{
					num = (short)2049638403;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)561774592;
					num = (short)1741094913;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_73:
			num = (short)1424640417;
			short num3 = num;
			num = (short)1510033825;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_A4;
			}
		}
		IL_A4:
		num = (short)2060386304;
		if (num == 0)
		{
		}
		return GClass14.smethod_1();
		IL_BB:
		GClass14 gclass14_ = GClass14.smethod_3(int_0);
		GClass14 gclass14_2 = GClass14.smethod_6(int_0 / 2);
		return GClass14.smethod_13(gclass14_, gclass14_2);
		IL_D1:
		num = (short)721616897;
		if (num == 0)
		{
		}
		return GClass14.smethod_0();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0001291C File Offset: 0x00010B1C
	public static GClass14 smethod_15(int int_0, SignalingModes signalingModes_0)
	{
		short num = (short)468647937;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_CA;
			case 2:
			{
				num = (short)1570100574;
				short num3 = num;
				num = (short)546952542;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)944701440;
					if (num == 0)
					{
					}
					num = (short)720437248;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			}
			switch (signalingModes_0)
			{
			case SignalingModes.SingleEnded:
				goto IL_DD;
			case SignalingModes.Differential:
			case SignalingModes.CommonMode:
				goto IL_E4;
			case SignalingModes.MixedMode:
				goto IL_E6;
			case SignalingModes.All:
				goto IL_ED;
			case SignalingModes.SDD:
				goto IL_F4;
			case SignalingModes.SDC:
				goto IL_FC;
			case SignalingModes.SCD:
				goto IL_104;
			case SignalingModes.SCC:
				goto IL_10C;
			case SignalingModes.SDS:
				goto IL_114;
			case SignalingModes.SSD:
				goto IL_11B;
			case SignalingModes.SCS:
				goto IL_122;
			case SignalingModes.SSC:
				goto IL_132;
			default:
				num = (short)760217602;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		IL_CA:
		num = (short)867041281;
		if (num != 0)
		{
			goto IL_E4;
		}
		goto IL_E4;
		IL_DD:
		return GClass14.smethod_3(int_0);
		IL_E4:
		return null;
		IL_E6:
		return GClass14.smethod_6(int_0);
		IL_ED:
		return GClass14.smethod_14(int_0);
		IL_F4:
		return GClass14.smethod_8(int_0, MixedModeTags.DD);
		IL_FC:
		return GClass14.smethod_8(int_0, MixedModeTags.DC);
		IL_104:
		return GClass14.smethod_8(int_0, MixedModeTags.CD);
		IL_10C:
		return GClass14.smethod_8(int_0, MixedModeTags.CC);
		IL_114:
		return GClass14.smethod_9(int_0);
		IL_11B:
		return GClass14.smethod_11(int_0);
		IL_122:
		num = (short)1457586176;
		return GClass14.smethod_10(int_0);
		IL_132:
		return GClass14.smethod_12(int_0);
	}

	// Token: 0x04000037 RID: 55
	private List<List<string>> list_0 = new List<List<string>>();

	// Token: 0x04000038 RID: 56
	[NonSerialized]
	string string_0 = 32;
}
