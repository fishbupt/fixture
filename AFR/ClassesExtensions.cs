using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000080 RID: 128
	[ComVisible(false)]
	public static class ClassesExtensions
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x00091640 File Offset: 0x0008F840
		public static int IndexOfTheMaxValue(this double[] data)
		{
			short num = (short)1460273152;
			switch (num)
			{
			}
			int result;
			for (;;)
			{
				result = 0;
				double num2 = double.NegativeInfinity;
				int num3 = 0;
				num = (short)864681984;
				num = (short)35848197;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						double num5;
						if (num5 > num2)
						{
							num = (short)1418067969;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_81;
					}
					case 1:
					{
						num = (short)701423362;
						short num6 = num;
						num = (short)270262018;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
						{
							num = (short)944177152;
							if (num == 0)
							{
							}
							double num5;
							num2 = num5;
							result = num3;
							num = (short)2011037698;
							num4 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						goto IL_81;
					case 3:
					case 5:
						num = (short)830930950;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						return result;
					case 6:
					{
						if (num3 >= data.Length)
						{
							num = (short)682885121;
							if (num == 0)
							{
							}
							num = (short)1266352132;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = data[num3];
						num = (short)994246656;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_81:
					num3++;
					num = (short)483917827;
					num4 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000917A8 File Offset: 0x0008F9A8
		public static int IndexOfTheMinValue(this double[] data)
		{
			short num = (short)2015559680;
			switch (num)
			{
			}
			int result;
			for (;;)
			{
				result = 0;
				double num2 = double.PositiveInfinity;
				int num3 = 0;
				num = (short)363593728;
				num = (short)775618565;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						double num5;
						if (num5 < num2)
						{
							num = (short)1623457793;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_70;
					}
					case 1:
					{
						num = (short)2098783877;
						short num6 = num;
						num = (short)2076960389;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
						{
							num = (short)965017600;
							if (num == 0)
							{
							}
							num = (short)842006529;
							if (num == 0)
							{
							}
							double num5;
							num2 = num5;
							result = num3;
							num = (short)361955330;
							num4 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						goto IL_70;
					case 3:
					case 5:
						num = (short)1318912006;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						return result;
					case 6:
					{
						if (num3 >= data.Length)
						{
							num = (short)1359806468;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = data[num3];
						num = (short)1511391232;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_70:
					num3++;
					num = (short)453509123;
					num4 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00091914 File Offset: 0x0008FB14
		public static int IndexOfTheMaxMagnitude(this double[] data)
		{
			short num = (short)1286340608;
			switch (num)
			{
			}
			int result;
			for (;;)
			{
				result = 0;
				double num2 = double.NegativeInfinity;
				int num3 = 0;
				num = (short)1830551552;
				num = (short)289931269;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						double num5;
						if (num5 > num2)
						{
							num = (short)1524367361;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_86;
					}
					case 1:
					{
						num = (short)212385455;
						short num6 = num;
						num = (short)638238383;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
						{
							num = (short)1517027328;
							if (num == 0)
							{
							}
							double num5;
							num2 = num5;
							result = num3;
							num = (short)120455170;
							num4 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						num = (short)1753808897;
						if (num == 0)
						{
							goto IL_86;
						}
						goto IL_86;
					case 3:
					case 5:
						num = (short)1657012230;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						return result;
					case 6:
					{
						if (num3 >= data.Length)
						{
							num = (short)935133188;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = Math.Abs(data[num3]);
						num = (short)1358888960;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_86:
					num3++;
					num = (short)893911043;
					num4 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00091A80 File Offset: 0x0008FC80
		public static int IndexOfTheMaxAbsItem2(this Tuple<double, double>[] tdata)
		{
			short num = (short)1351155712;
			switch (num)
			{
			}
			int result;
			for (;;)
			{
				result = 0;
				double num2 = double.NegativeInfinity;
				int num3 = 0;
				num = (short)2099773440;
				num = (short)1233584133;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						double num5;
						if (num5 > num2)
						{
							num = (short)106430465;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8B;
					}
					case 1:
					{
						num = (short)1065574790;
						short num6 = num;
						num = (short)160326022;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
						{
							num = (short)1487798272;
							if (num == 0)
							{
							}
							result = num3;
							double num5;
							num2 = num5;
							num = (short)1199374338;
							num4 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						goto IL_8B;
					case 3:
					case 5:
						num = (short)2101805062;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						return result;
					case 6:
					{
						num = (short)2138046465;
						if (num == 0)
						{
						}
						if (num3 >= tdata.Length)
						{
							num = (short)1845100548;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double num5 = Math.Abs(tdata[num3].Item2);
						num = (short)471990272;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_8B:
					num3++;
					num = (short)1499529219;
					num4 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00091BF0 File Offset: 0x0008FDF0
		public static double[] ToItem1Array(this Tuple<double, double>[] tdata)
		{
			double[] array;
			for (;;)
			{
				array = new double[tdata.Length];
				int num = 0;
				short num2 = (short)968881814;
				short num3 = num2;
				num2 = (short)2053502614;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_76:
					num2 = (short)491061248;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_89;
				default:
					goto IL_89;
				}
				for (;;)
				{
					IL_63:
					num2 = (short)183042049;
					if (num2 != 0)
					{
					}
					switch (num4)
					{
					case 0:
						if (num >= tdata.Length)
						{
							num2 = (short)1345585155;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)2096824320;
						array[num] = tdata[num].Item1;
						num++;
						num2 = (short)152961025;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
					case 2:
						goto IL_76;
					case 3:
						return array;
					}
					break;
				}
				continue;
				IL_89:
				num2 = (short)898433024;
				if (num2 == 0)
				{
				}
				num2 = (short)1469186050;
				num4 = (int)((IntPtr)num2);
				goto IL_63;
			}
			return array;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00091CEC File Offset: 0x0008FEEC
		public static double[] ToItem2Array(this Tuple<double, double>[] tdata)
		{
			double[] array;
			for (;;)
			{
				array = new double[tdata.Length];
				int num = 0;
				short num2 = (short)1455714009;
				short num3 = num2;
				num2 = (short)1134325465;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_60:
					num2 = (short)2096496640;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_73;
				default:
					goto IL_73;
				}
				for (;;)
				{
					IL_48:
					switch (num4)
					{
					case 0:
						if (num >= tdata.Length)
						{
							num2 = (short)753598467;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1955135488;
						array[num] = tdata[num].Item2;
						num++;
						num2 = (short)686358529;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
					case 2:
						goto IL_60;
					case 3:
						return array;
					}
					break;
				}
				continue;
				IL_73:
				num2 = (short)1580072960;
				if (num2 == 0)
				{
				}
				num2 = (short)1551826945;
				if (num2 == 0)
				{
				}
				num2 = (short)448135170;
				num4 = (int)((IntPtr)num2);
				goto IL_48;
			}
			return array;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00091DE0 File Offset: 0x0008FFE0
		public static Complex[] ToComplexArray(this Tuple<double, double>[] tdata)
		{
			Complex[] array;
			for (;;)
			{
				int num = tdata.Length;
				array = new Complex[num];
				int num2 = 0;
				short num3 = (short)610919760;
				short num4 = num3;
				num3 = (short)863167824;
				int num5;
				switch ((num4 == num3) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_6F:
					num3 = (short)1010499584;
					num5 = (int)((IntPtr)num3);
					break;
				case 1:
					goto IL_82;
				default:
					goto IL_82;
				}
				for (;;)
				{
					IL_57:
					switch (num5)
					{
					case 0:
						if (num2 >= num)
						{
							num3 = (short)768868355;
							num5 = (int)((IntPtr)num3);
							continue;
						}
						num3 = (short)1581252608;
						array[num2] = new Complex(tdata[num2].Item1, tdata[num2].Item2);
						num2++;
						num3 = (short)424542209;
						num5 = (int)((IntPtr)num3);
						continue;
					case 1:
					case 2:
						goto IL_6F;
					case 3:
						return array;
					}
					break;
				}
				continue;
				IL_82:
				num3 = (short)2146828289;
				if (num3 == 0)
				{
				}
				num3 = (short)1288175616;
				if (num3 == 0)
				{
				}
				num3 = (short)1696137218;
				num5 = (int)((IntPtr)num3);
				goto IL_57;
			}
			return array;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00091EE8 File Offset: 0x000900E8
		public static double GetItem2WhereItem1Equals(this Tuple<double, double>[] tdata, double item1)
		{
			short num = (short)1238827008;
			switch (num)
			{
			}
			int num2;
			Tuple<double, double> tuple;
			Tuple<double, double> tuple2;
			for (;;)
			{
				num2 = tdata.Length;
				int num3 = 0;
				num = (short)1074462734;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						num = (short)1153302531;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_3C4;
					case 2:
					case 14:
						num = (short)1045889047;
						num4 = (int)((IntPtr)num);
						continue;
					case 3:
						if (tdata[0].Item1 < tdata[num2 - 1].Item1)
						{
							num = (short)1077215244;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)382271501;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_3CB;
					case 5:
						goto IL_3D6;
					case 6:
						num = (short)2145648665;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
						if (tuple.Item1 < item1)
						{
							num = (short)1200422918;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A5;
					case 8:
						goto IL_2A5;
					case 9:
						goto IL_3DF;
					case 10:
						goto IL_3F3;
					case 11:
						goto IL_40D;
					case 12:
						num = (short)1683226645;
						num4 = (int)((IntPtr)num);
						continue;
					case 13:
						if (item1 > tdata[0].Item1)
						{
							num = (short)1299185669;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)596049942;
						num4 = (int)((IntPtr)num);
						continue;
					case 15:
						if (item1 == tuple.Item1)
						{
							num = (short)1713897473;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)524681235;
						num4 = (int)((IntPtr)num);
						continue;
					case 16:
						if (tuple.Item1 > item1)
						{
							num = (short)540213268;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CC;
					case 17:
						goto IL_3FC;
					case 18:
						if (item1 > tuple2.Item1)
						{
							num = (short)414646283;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CC;
					case 19:
						if (item1 == tuple2.Item1)
						{
							num = (short)1362100241;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)167641095;
						num4 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1037107201;
						if (num == 0)
						{
						}
						num = (short)856752146;
						num4 = (int)((IntPtr)num);
						continue;
					case 21:
						if (item1 < tdata[0].Item1)
						{
							num = (short)1614675978;
							num4 = (int)((IntPtr)num);
							continue;
						}
						num = (short)863633432;
						num4 = (int)((IntPtr)num);
						continue;
					case 22:
						if (item1 < tdata[num2 - 1].Item1)
						{
							num = (short)521338889;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_403;
					case 23:
						if (num3 >= num2 - 1)
						{
							num = (short)1929117696;
							num4 = (int)((IntPtr)num);
							continue;
						}
						tuple = tdata[num3];
						tuple2 = tdata[num3 + 1];
						goto IL_86;
					case 24:
						if (item1 > tdata[num2 - 1].Item1)
						{
							num = (short)157679620;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_403;
					case 25:
					{
						if (item1 < tuple2.Item1)
						{
							goto IL_40D;
						}
						num = (short)387425164;
						short num5 = num;
						num = (short)365536140;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_86;
						default:
							num = (short)366084096;
							if (num == 0)
							{
							}
							num = (short)1551826952;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_86:
					num = (short)2108882959;
					num4 = (int)((IntPtr)num);
					continue;
					IL_1CC:
					num3++;
					num = (short)716046338;
					num4 = (int)((IntPtr)num);
					continue;
					IL_2A5:
					num = (short)2124742672;
					num4 = (int)((IntPtr)num);
				}
			}
			IL_3C4:
			return tuple.Item2;
			IL_3CB:
			return tdata[num2 - 1].Item2;
			IL_3D6:
			return tdata[0].Item2;
			IL_3DF:
			num = (short)1268645888;
			return tdata[num2 - 1].Item2;
			IL_3F3:
			return tdata[0].Item2;
			IL_3FC:
			return tuple2.Item2;
			IL_403:
			return 0.0;
			IL_40D:
			double num6 = (item1 - tuple.Item1) / (tuple2.Item1 - tuple.Item1);
			return (tuple2.Item2 - tuple.Item2) * num6 + tuple.Item2;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00092334 File Offset: 0x00090534
		public static ComplexDataArray ToComplexDataArray(this Complex[] data)
		{
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(data.Length);
				int num = 0;
				short num2 = (short)1652922358;
				short num3 = num2;
				num2 = (short)1107073014;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_79:
					num2 = (short)732889088;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_8C;
				default:
					goto IL_8C;
				}
				for (;;)
				{
					IL_61:
					switch (num4)
					{
					case 0:
						if (num >= data.Length)
						{
							num2 = (short)423559171;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)424214528;
						complexDataArray[num] = new ComplexData(data[num].Real, data[num].Imaginary);
						num++;
						num2 = (short)1779564545;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
					case 2:
						goto IL_79;
					case 3:
						return complexDataArray;
					}
					break;
				}
				continue;
				IL_8C:
				num2 = (short)471072769;
				if (num2 == 0)
				{
				}
				num2 = (short)413335552;
				if (num2 == 0)
				{
				}
				num2 = (short)1250885634;
				num4 = (int)((IntPtr)num2);
				goto IL_61;
			}
			return complexDataArray;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00092444 File Offset: 0x00090644
		public static Tuple<double, double>[] ToTupleArray(this ComplexDataArray data)
		{
			List<Tuple<double, double>> list;
			for (;;)
			{
				list = new List<Tuple<double, double>>(data.Length);
				int num = 0;
				short num2 = (short)300782187;
				short num3 = num2;
				num2 = (short)1091080811;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_7B:
					num2 = (short)1829961728;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_8E;
				default:
					goto IL_8E;
				}
				for (;;)
				{
					IL_63:
					switch (num4)
					{
					case 0:
						if (num >= data.Length)
						{
							num2 = (short)1974927363;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1529151488;
						list.Add(new Tuple<double, double>(data[num].Re, data[num].Im));
						num++;
						num2 = (short)1796734977;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
					case 2:
						goto IL_7B;
					case 3:
						goto IL_104;
					}
					break;
				}
				continue;
				IL_8E:
				num2 = (short)1007878145;
				if (num2 == 0)
				{
				}
				num2 = (short)359268352;
				if (num2 == 0)
				{
				}
				num2 = (short)1862729730;
				num4 = (int)((IntPtr)num2);
				goto IL_63;
			}
			IL_104:
			return list.ToArray();
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0009255C File Offset: 0x0009075C
		public static Complex[] ToComplexArray(this ComplexDataArray data)
		{
			List<Complex> list;
			for (;;)
			{
				list = new List<Complex>(data.Length);
				int num = 0;
				short num2 = (short)1651869832;
				short num3 = num2;
				num2 = (short)654215304;
				int num4;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_8C:
					num2 = (short)1401356288;
					num4 = (int)((IntPtr)num2);
					break;
				case 1:
					goto IL_9F;
				default:
					goto IL_9F;
				}
				for (;;)
				{
					IL_63:
					switch (num4)
					{
					case 0:
						if (num >= data.Length)
						{
							num2 = (short)630063107;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)495321088;
						list.Add(new Complex(data[num].Re, data[num].Im));
						num++;
						num2 = (short)171376641;
						num4 = (int)((IntPtr)num2);
						continue;
					case 1:
						goto IL_8C;
					case 2:
						goto IL_7B;
					case 3:
						goto IL_104;
					}
					break;
				}
				continue;
				IL_7B:
				num2 = (short)1720713217;
				if (num2 == 0)
				{
					goto IL_8C;
				}
				goto IL_8C;
				IL_9F:
				num2 = (short)342556672;
				if (num2 == 0)
				{
				}
				num2 = (short)1701511170;
				num4 = (int)((IntPtr)num2);
				goto IL_63;
			}
			IL_104:
			return list.ToArray();
		}
	}
}
