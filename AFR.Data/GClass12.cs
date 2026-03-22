using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using AFR.Data;

// Token: 0x0200000F RID: 15
public class GClass12
{
	// Token: 0x06000095 RID: 149 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
	[CompilerGenerated]
	public string[] method_0()
	{
		short num = (short)300447025;
		short num2 = num;
		num = (short)1433630001;
		switch (num2 == num)
		{
		default:
			num = (short)1683881984;
			num = (short)1639186433;
			if (num == 0)
			{
			}
			num = (short)979763200;
			if (num == 0)
			{
			}
			return this.string_0;
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000D310 File Offset: 0x0000B510
	[CompilerGenerated]
	public void method_1(string[] string_4)
	{
		short num = (short)2065208871;
		short num2 = num;
		num = (short)1036752423;
		switch (num2 == num)
		{
		default:
			num = (short)447938560;
			num = (short)64815105;
			if (num == 0)
			{
			}
			num = (short)1789984768;
			if (num == 0)
			{
			}
			this.string_0 = string_4;
			return;
		}
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0000D380 File Offset: 0x0000B580
	[CompilerGenerated]
	public string method_2()
	{
		short num = (short)450997131;
		short num2 = num;
		num = (short)275688331;
		switch (num2 == num)
		{
		default:
			num = (short)686358528;
			num = (short)1462370305;
			if (num == 0)
			{
			}
			num = (short)1253048320;
			if (num == 0)
			{
			}
			return this.string_1;
		}
	}

	// Token: 0x06000098 RID: 152 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
	[CompilerGenerated]
	public void method_3(string string_4)
	{
		short num = (short)725483521;
		if (num == 0)
		{
		}
		num = (short)2023047288;
		short num2 = num;
		num = (short)92946552;
		switch (num2 == num)
		{
		default:
			num = (short)208011264;
			break;
		case true:
			break;
		}
		num = (short)1786642432;
		if (num == 0)
		{
		}
		this.string_1 = string_4;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x0000D460 File Offset: 0x0000B660
	[CompilerGenerated]
	public string method_4()
	{
		short num = (short)29144619;
		short num2 = num;
		num = (short)1106228779;
		switch (num2 == num)
		{
		default:
			num = (short)966656000;
			if (num == 0)
			{
			}
			num = (short)326238208;
			num = (short)1008336897;
			if (num == 0)
			{
			}
			return this.string_2;
		}
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
	[CompilerGenerated]
	public void method_5(string string_4)
	{
		short num = (short)1129406644;
		short num2 = num;
		num = (short)998531252;
		switch (num2 == num)
		{
		default:
			num = (short)2131492865;
			if (num == 0)
			{
			}
			num = (short)205324288;
			num = (short)529203200;
			if (num == 0)
			{
			}
			this.string_2 = string_4;
			return;
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000D540 File Offset: 0x0000B740
	public void method_6(string string_4, SParameterDataSet sparameterDataSet_0)
	{
		short num = (short)94699520;
		switch (num)
		{
		default:
		{
			num = (short)1505951745;
			if (num == 0)
			{
			}
			num = (short)297533440;
			StreamWriter streamWriter = new StreamWriter(string_4);
			try
			{
				for (;;)
				{
					string value = string.Empty;
					double[] array = sparameterDataSet_0.method_7(SParameterFrequencyUnit.MHz);
					GClass18[] array2 = sparameterDataSet_0.method_22(true);
					num = (short)1339031576;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text;
						int num6;
						int num10;
						int num11;
						Complex complex_;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 >= sparameterDataSet_0.PortsZ0.Length)
							{
								num = (short)112721954;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass16 gclass = sparameterDataSet_0.PortsZ0[num3];
							value = string.Format("DATA PortZ[{0}] {1}", gclass.Int32_0, text);
							streamWriter.WriteLine(value);
							num3++;
							num = (short)742195230;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							value = "!" + this.method_2();
							streamWriter.WriteLine(value);
							num = (short)1765998614;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_275;
						case 3:
						{
							int num4;
							double[] array3;
							if (num4 >= array3.Length)
							{
								num = (short)1929510928;
								num2 = (int)((IntPtr)num);
								continue;
							}
							double num5 = array3[num4];
							streamWriter.WriteLine(num5 * 1000000.0);
							num4++;
							num = (short)2139095076;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							if (!string.IsNullOrWhiteSpace(this.method_2()))
							{
								num = (short)1676279809;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_28C;
						case 5:
						{
							int num3 = 0;
							num = (short)1186594824;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							if (num6 >= array2.Length)
							{
								num = (short)1994981381;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass18 gclass2 = array2[num6];
							value = string.Format("Data S[{0},{1}] {2}", gclass2.Int32_0, gclass2.Int32_1, text);
							streamWriter.WriteLine(value);
							num6++;
							num = (short)1796407334;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
						{
							streamWriter.WriteLine("END");
							int num4;
							num4++;
							num = (short)1496776733;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
						case 30:
							num = (short)668925952;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
						case 35:
							num = (short)1983905832;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							int num4;
							GClass18[] array4;
							if (num4 >= array4.Length)
							{
								num = (short)1968439314;
								num2 = (int)((IntPtr)num);
								continue;
							}
							GClass18 gclass3 = array4[num4];
							streamWriter.WriteLine("BEGIN");
							Complex[] array5 = gclass3.method_6();
							int num7 = 0;
							num = (short)1495990283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
						case 12:
							num = (short)1654718477;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
						{
							Complex[] array5;
							int num7;
							if (num7 >= array5.Length)
							{
								num = (short)1650458631;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)789000802;
							short num8 = num;
							num = (short)2046308962;
							switch ((num8 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_300;
							default:
							{
								num = (short)849674240;
								if (num == 0)
								{
								}
								Complex complex = array5[num7];
								double real = complex.Real;
								double imaginary = complex.Imaginary;
								value = string.Format("{0,24}, {1,24}", real, imaginary);
								streamWriter.WriteLine(value);
								num7++;
								num = (short)798294028;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 14:
						{
							int num4;
							string[] array6;
							if (num4 >= array6.Length)
							{
								num = (short)1747517442;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string str = array6[num4];
							streamWriter.WriteLine("!" + str);
							num4++;
							num = (short)579665952;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 15:
							num = (short)549584917;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
						{
							streamWriter.WriteLine("VAR_LIST_END");
							GClass18[] array4 = array2;
							int num4 = 0;
							num = (short)1015414807;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 17:
						case 38:
							num = (short)1109524486;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
						{
							int num9 = array.Length;
							num10 = 0;
							num = (short)288948263;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 19:
						case 39:
							num = (short)243204116;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							if (num10 >= sparameterDataSet_0.PortsZ0.Length)
							{
								num = (short)1883963407;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_300;
						case 21:
							goto IL_79C;
						case 22:
							goto IL_28C;
						case 23:
						case 29:
							num = (short)2051407882;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
							if (this.method_0() != null)
							{
								num = (short)1209139231;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_275;
						case 25:
							if (string.IsNullOrWhiteSpace(this.method_4()))
							{
								num = (short)1932591130;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12B;
						case 26:
							this.method_5("MyMeas");
							num = (short)1522794529;
							num2 = (int)((IntPtr)num);
							continue;
						case 27:
						case 32:
							num = (short)1188167694;
							num2 = (int)((IntPtr)num);
							continue;
						case 28:
							streamWriter.WriteLine("END");
							num10++;
							num = (short)33488915;
							num2 = (int)((IntPtr)num);
							continue;
						case 31:
						{
							string[] array6 = this.method_0();
							int num4 = 0;
							num = (short)447414299;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 33:
							goto IL_12B;
						case 34:
						{
							streamWriter.WriteLine("VAR_LIST_BEGIN");
							double[] array3 = array;
							int num4 = 0;
							num = (short)2068381733;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 36:
						case 37:
							num = (short)970129411;
							num2 = (int)((IntPtr)num);
							continue;
						case 40:
						{
							int num9;
							if (num11 >= num9)
							{
								num = (short)1348403228;
								num2 = (int)((IntPtr)num);
								continue;
							}
							value = string.Format("{0,24}, {1,24}", complex_.Real, complex_.Imaginary);
							streamWriter.WriteLine(value);
							num11++;
							num = (short)1932263433;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_12B:
						streamWriter.WriteLine("NAME " + this.method_4());
						streamWriter.WriteLine("VAR FREQ MAG " + array.Length.ToString());
						text = "RI";
						num6 = 0;
						num = (short)1710751761;
						num2 = (int)((IntPtr)num);
						continue;
						IL_275:
						num = (short)335544324;
						num2 = (int)((IntPtr)num);
						continue;
						IL_28C:
						value = "!Date: " + DateTime.Now.ToString("dddd, MMMM dd, yyyy, hh:mm:ss", CultureInfo.CreateSpecificCulture("en-US"));
						streamWriter.WriteLine(value);
						streamWriter.WriteLine("CITIFILE A.01.00");
						num = (short)908001305;
						num2 = (int)((IntPtr)num);
						continue;
						IL_300:
						streamWriter.WriteLine("BEGIN");
						complex_ = sparameterDataSet_0.PortsZ0[num10].Complex_0;
						num11 = 0;
						num = (short)711917603;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_79C:;
			}
			finally
			{
				num = (short)790429698;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)streamWriter).Dispose();
						num = (short)230359041;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_7F6;
					}
					if (streamWriter == null)
					{
						break;
					}
					num = (short)1060962304;
					num2 = (int)((IntPtr)num);
				}
				IL_7F6:;
			}
			return;
		}
		}
	}

	// Token: 0x0400002E RID: 46
	private const double double_0 = 3.141592653589793;

	// Token: 0x0400002F RID: 47
	[CompilerGenerated]
	private string[] string_0;

	// Token: 0x04000030 RID: 48
	[CompilerGenerated]
	private string string_1;

	// Token: 0x04000031 RID: 49
	[CompilerGenerated]
	private string string_2;

	// Token: 0x04000032 RID: 50
	[NonSerialized]
	string string_3 = 32;
}
