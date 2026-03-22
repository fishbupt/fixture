using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AFR.Data;

// Token: 0x02000015 RID: 21
[ComVisible(false)]
public class GClass18
{
	// Token: 0x060000D2 RID: 210 RVA: 0x00012F14 File Offset: 0x00011114
	public GClass18(string string_3)
	{
		if (!GClass19.smethod_14(string_3))
		{
			throw new ArgumentException("Invalid s-parameter name.");
		}
		Tuple<string, int, int> tuple = GClass19.smethod_15(string_3.Trim());
		this.string_1 = tuple.Item1;
		this.int_0 = tuple.Item2;
		this.int_1 = tuple.Item3;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x000021FC File Offset: 0x000003FC
	public GClass18(int int_2, int int_3, string string_3 = "")
	{
		this.int_0 = int_2;
		this.int_1 = int_3;
		this.string_1 = string_3;
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00012F8C File Offset: 0x0001118C
	public GClass18(string string_3, Complex[] complex_0)
	{
		if (!GClass19.smethod_14(string_3))
		{
			throw new ArgumentException("Invalid S-param Name.");
		}
		Tuple<string, int, int> tuple = GClass19.smethod_15(string_3.Trim());
		this.string_1 = tuple.Item1;
		this.int_0 = tuple.Item2;
		this.int_1 = tuple.Item3;
		this.method_5(complex_0);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0001300C File Offset: 0x0001120C
	public GClass18 method_0()
	{
		GClass18 gclass = new GClass18(this.String_0);
		List<Complex>.Enumerator enumerator = this.list_0.GetEnumerator();
		short num;
		try
		{
			for (;;)
			{
				IL_18:
				num = (short)1731461123;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_FB;
					case 1:
						num = (short)1824260096;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1817293151;
						short num3 = num;
						num = (short)1692381535;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_18;
						default:
							num = (short)958857216;
							if (num != 0)
							{
							}
							break;
						}
						break;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)16252929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex item = enumerator.Current;
						gclass.list_0.Add(item);
						num = (short)1745092610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)359333892;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_FB:;
		}
		finally
		{
			num = (short)2129526785;
			if (num == 0)
			{
			}
			((IDisposable)enumerator).Dispose();
		}
		num = (short)436338688;
		return gclass;
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00013150 File Offset: 0x00011350
	public GClass18 method_1(string string_3)
	{
		GClass18 gclass = new GClass18(string_3);
		short num;
		using (List<Complex>.Enumerator enumerator = this.list_0.GetEnumerator())
		{
			for (;;)
			{
				IL_13:
				num = (short)1449394179;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_107;
					case 1:
						num = (short)926613504;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1112521417;
						short num3 = num;
						num = (short)27507401;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_13;
						default:
							num = (short)1694498816;
							if (num != 0)
							{
							}
							break;
						}
						break;
					}
					case 3:
						num = (short)21757953;
						if (num == 0)
						{
						}
						break;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)708706305;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex item = enumerator.Current;
						gclass.list_0.Add(item);
						num = (short)1697120258;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)327811076;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_107:;
		}
		num = (short)870318080;
		return gclass;
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000D7 RID: 215 RVA: 0x00013290 File Offset: 0x00011490
	// (set) Token: 0x060000D8 RID: 216 RVA: 0x00013300 File Offset: 0x00011500
	public SParameterDataSet SParameterDataSet_0
	{
		private get
		{
			short num = (short)1991366173;
			short num2 = num;
			num = (short)1215616541;
			switch (num2 == num)
			{
			default:
				num = (short)423493633;
				if (num == 0)
				{
				}
				num = (short)949747712;
				if (num == 0)
				{
				}
				num = (short)979238912;
				return this.sparameterDataSet_0;
			}
		}
		set
		{
			short num = (short)254664479;
			short num2 = num;
			num = (short)1027923743;
			switch (num2 == num)
			{
			default:
				num = (short)1948057601;
				if (num == 0)
				{
				}
				num = (short)1556152320;
				if (num == 0)
				{
				}
				num = (short)413859840;
				this.sparameterDataSet_0 = value;
				return;
			}
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00013370 File Offset: 0x00011570
	public double[] method_2(SParameterFrequencyUnit sparameterFrequencyUnit_0)
	{
		short num = (short)660013056;
		if (this.sparameterDataSet_0 != null)
		{
			num = (short)1688025786;
			short num2 = num;
			num = (short)1537817274;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1338310656;
				if (num == 0)
				{
				}
				num = (short)2007171073;
				if (num != 0)
				{
				}
				return this.sparameterDataSet_0.method_7(sparameterFrequencyUnit_0);
			}
		}
		throw new Exception(string.Format("Cannot get frequencies of S-Parameter {0}: parent data set is nullptr!", this.String_0));
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00013408 File Offset: 0x00011608
	private void method_3()
	{
		short num = (short)1508900865;
		if (num == 0)
		{
		}
		num = (short)1915491402;
		short num2 = num;
		num = (short)337974346;
		switch (num2 == num)
		{
		default:
			num = (short)941621248;
			if (num == 0)
			{
			}
			num = (short)587202560;
			this.string_0 = string.Empty;
			return;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060000DB RID: 219 RVA: 0x0001347C File Offset: 0x0001167C
	public string String_0
	{
		get
		{
			short num = (short)1119879172;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_16B;
				case 1:
					if (!string.IsNullOrWhiteSpace(this.string_1))
					{
						MixedModeTags mixedModeTags_ = (MixedModeTags)Enum.Parse(typeof(MixedModeTags), this.string_1);
						this.string_0 = GClass18.smethod_2(this.int_0, this.int_1, mixedModeTags_);
						num = (short)815202304;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
					this.string_0 = GClass18.smethod_1(this.int_0, this.int_1);
					num = (short)1248985093;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_139;
				case 4:
					goto IL_62;
				case 5:
				{
					num = (short)1340939742;
					short num3 = num;
					num = (short)534191582;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4C;
					}
					goto Block_1;
				}
				default:
					goto IL_62;
				}
				IL_4C:
				num = (short)932642818;
				num2 = (int)((IntPtr)num);
				continue;
				IL_62:
				if (!string.IsNullOrWhiteSpace(this.string_0))
				{
					num = (short)863764483;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)273219585;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			goto IL_149;
			IL_139:
			num = (short)1704067072;
			return this.string_0;
			IL_149:
			num = (short)1360003072;
			if (num == 0)
			{
			}
			num = (short)1695744001;
			if (num == 0)
			{
			}
			IL_16B:
			return this.string_0;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000DC RID: 220 RVA: 0x000135FC File Offset: 0x000117FC
	// (set) Token: 0x060000DD RID: 221 RVA: 0x0001366C File Offset: 0x0001186C
	public int Int32_0
	{
		get
		{
			short num = (short)1100669219;
			short num2 = num;
			num = (short)423878947;
			switch (num2 == num)
			{
			default:
				num = (short)1846149121;
				if (num == 0)
				{
				}
				num = (short)1443758080;
				if (num == 0)
				{
				}
				num = (short)716636160;
				return this.int_0;
			}
		}
		set
		{
			short num = (short)1045642834;
			short num2 = num;
			num = (short)1868643922;
			switch (num2 == num)
			{
			default:
				num = (short)2005336064;
				if (num == 0)
				{
				}
				num = (short)1189216257;
				if (num == 0)
				{
				}
				num = (short)1892941824;
				this.int_0 = value;
				this.method_3();
				return;
			}
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060000DE RID: 222 RVA: 0x000136E4 File Offset: 0x000118E4
	// (set) Token: 0x060000DF RID: 223 RVA: 0x00013754 File Offset: 0x00011954
	public int Int32_1
	{
		get
		{
			short num = (short)851379249;
			short num2 = num;
			num = (short)2050425905;
			switch (num2 == num)
			{
			default:
				num = (short)947453953;
				if (num == 0)
				{
				}
				num = (short)1673920512;
				if (num == 0)
				{
				}
				num = (short)1694695424;
				return this.int_1;
			}
		}
		set
		{
			short num = (short)2082714264;
			short num2 = num;
			num = (short)1790685848;
			switch (num2 == num)
			{
			default:
				num = (short)1914109953;
				if (num == 0)
				{
				}
				num = (short)1392771072;
				if (num == 0)
				{
				}
				num = (short)871038976;
				this.int_1 = value;
				this.method_3();
				return;
			}
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060000E0 RID: 224 RVA: 0x000137CC File Offset: 0x000119CC
	// (set) Token: 0x060000E1 RID: 225 RVA: 0x0001383C File Offset: 0x00011A3C
	public string String_1
	{
		get
		{
			short num = (short)608264217;
			short num2 = num;
			num = (short)1327849497;
			switch (num2 == num)
			{
			default:
				num = (short)368967681;
				if (num == 0)
				{
				}
				num = (short)1499594752;
				if (num == 0)
				{
				}
				num = (short)1305870336;
				return this.string_1;
			}
		}
		private set
		{
			short num = (short)760587141;
			short num2 = num;
			num = (short)1493410693;
			switch (num2 == num)
			{
			default:
				num = (short)1814036480;
				if (num == 0)
				{
				}
				num = (short)2070413313;
				if (num == 0)
				{
				}
				num = (short)1246756864;
				this.string_1 = value;
				this.method_3();
				return;
			}
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000138B4 File Offset: 0x00011AB4
	public void method_4(int int_2, int int_3, MixedModeTags mixedModeTags_0)
	{
		short num = (short)474742784;
		this.method_3();
		this.Int32_0 = int_2;
		this.Int32_1 = int_3;
		if (mixedModeTags_0 != MixedModeTags.Empty)
		{
			num = (short)1026492044;
			short num2 = num;
			num = (short)855049868;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)88932352;
				if (num == 0)
				{
				}
				num = (short)1342177281;
				if (num == 0)
				{
				}
				this.String_1 = mixedModeTags_0.ToString();
				return;
			}
		}
		this.String_1 = string.Empty;
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000E3 RID: 227 RVA: 0x00013954 File Offset: 0x00011B54
	public bool Boolean_0
	{
		get
		{
			short num = (short)800784384;
			if (!string.IsNullOrWhiteSpace(this.String_1))
			{
				num = (short)2012086273;
				if (num == 0)
				{
				}
				num = (short)2003867571;
				short num2 = num;
				num = (short)535402419;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)344719360;
					if (num == 0)
					{
					}
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x000139D0 File Offset: 0x00011BD0
	public bool Boolean_1
	{
		get
		{
			short num = (short)8585216;
			num = (short)628686849;
			if (num == 0)
			{
			}
			if (!string.IsNullOrWhiteSpace(this.String_1))
			{
				num = (short)1168506302;
				short num2 = num;
				num = (short)980155838;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1765933056;
					if (num == 0)
					{
					}
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060000E5 RID: 229 RVA: 0x00013A4C File Offset: 0x00011C4C
	public bool Boolean_2
	{
		get
		{
			short num = (short)1304166400;
			if (this.int_0 != this.int_1)
			{
				num = (short)1891471148;
				short num2 = num;
				num = (short)1070960428;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1105920000;
					if (num == 0)
					{
					}
					num = (short)687931393;
					if (num == 0)
					{
					}
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00013AC8 File Offset: 0x00011CC8
	public void method_5(IEnumerable<Complex> ienumerable_0)
	{
		short num = (short)1761738753;
		if (num == 0)
		{
		}
		this.list_0.Clear();
		this.list_0.Capacity = ienumerable_0.Count<Complex>();
		IEnumerator<Complex> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			for (;;)
			{
				IL_34:
				num = (short)722665475;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_115;
					case 1:
						num = (short)420610048;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)269017290;
						short num3 = num;
						num = (short)1775296714;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_34;
						default:
							num = (short)1309605888;
							if (num != 0)
							{
							}
							break;
						}
						break;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)564789249;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex item = enumerator.Current;
						this.list_0.Add(item);
						num = (short)1644232706;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1258356740;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_115:;
		}
		finally
		{
			num = (short)710606849;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_16B;
				case 2:
					enumerator.Dispose();
					num = (short)1033043968;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (enumerator == null)
				{
					break;
				}
				num = (short)1870004226;
				num2 = (int)((IntPtr)num);
			}
			IL_16B:;
		}
		num = (short)269680640;
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00013C5C File Offset: 0x00011E5C
	public Complex[] method_6()
	{
		short num = (short)1749549056;
		if (this.list_0 != null)
		{
			num = (short)1423991506;
			short num2 = num;
			num = (short)225469138;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)225968129;
				if (num == 0)
				{
				}
				num = (short)567607296;
				if (num == 0)
				{
				}
				return this.list_0.ToArray();
			}
		}
		return null;
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x00013CDC File Offset: 0x00011EDC
	public int Int32_2
	{
		get
		{
			short num = (short)684210715;
			short num2 = num;
			num = (short)1282226715;
			switch (num2 == num)
			{
			default:
				num = (short)1754136577;
				if (num == 0)
				{
				}
				num = (short)1098383360;
				if (num == 0)
				{
				}
				num = (short)532807680;
				return this.list_0.Count;
			}
		}
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00013D50 File Offset: 0x00011F50
	public void method_7(Complex complex_0)
	{
		short num = (short)1369257799;
		short num2 = num;
		num = (short)1191982919;
		switch (num2 == num)
		{
		default:
			num = (short)667680768;
			if (num == 0)
			{
			}
			num = (short)777191425;
			if (num == 0)
			{
			}
			num = (short)1835991040;
			this.list_0.Add(complex_0);
			return;
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00013DC8 File Offset: 0x00011FC8
	public Complex method_8(int int_2)
	{
		short num = (short)1675100161;
		if (num == 0)
		{
		}
		num = (short)1114380655;
		short num2 = num;
		num = (short)1596201327;
		switch (num2 == num)
		{
		default:
			num = (short)1255997440;
			if (num == 0)
			{
			}
			num = (short)788987904;
			return this.list_0[int_2];
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00013E40 File Offset: 0x00012040
	public void method_9(Complex complex_0, int int_2)
	{
		short num = (short)121475516;
		short num2 = num;
		num = (short)342069692;
		switch (num2 == num)
		{
		default:
			num = (short)411369473;
			if (num == 0)
			{
			}
			num = (short)279838720;
			if (num == 0)
			{
			}
			num = (short)898170880;
			this.list_0[int_2] = complex_0;
			return;
		}
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00013EB8 File Offset: 0x000120B8
	public void method_10(double[] double_0)
	{
		short num = (short)1925054464;
		num = (short)1640562689;
		if (num == 0)
		{
		}
		if (double_0.Length == this.list_0.Count)
		{
			num = (short)1582301199;
			short num2 = num;
			num = (short)1542717455;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)811925504;
				if (num != 0)
				{
				}
				double[] array = double_0.smethod_1<double>();
				array.smethod_6();
				this.method_12(array);
				return;
			}
			}
		}
		throw new Exception("AFR.Data.SetLogMag pass in array length != number of points");
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00013F54 File Offset: 0x00012154
	public double[] method_11()
	{
		short num = (short)1053425665;
		if (num == 0)
		{
		}
		num = (short)1731066441;
		short num2 = num;
		num = (short)1931672137;
		switch (num2 == num)
		{
		default:
			num = (short)1909391360;
			if (num == 0)
			{
			}
			num = (short)597098496;
			return this.list_0.Select(new Func<Complex, double>(GClass18.<>c.<>9.method_0)).ToArray<double>();
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00013FEC File Offset: 0x000121EC
	public void method_12(double[] double_0)
	{
		short num = (short)668860416;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_0.Length;
			num = (short)2143551492;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
				case 5:
					num = (short)1658388482;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)974782464;
					int num4;
					if (num4 >= num2)
					{
						num = (short)1331953664;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array;
					Complex complex_ = Complex.FromPolarCoordinates(double_0[num4], array[num4]);
					this.method_9(complex_, num4);
					num4++;
					num = (short)1636958213;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_E3;
				case 4:
				{
					if (num2 != this.list_0.Count)
					{
						num = (short)1499725827;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array = this.method_15();
					int num4 = 0;
					num = (short)1526988801;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
			}
			continue;
			IL_E3:
			num = (short)1286964911;
			short num5 = num;
			num = (short)931628719;
			switch ((num5 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			break;
		}
		num = (short)579076096;
		if (num == 0)
		{
		}
		num = (short)1236074497;
		if (num == 0)
		{
		}
		throw new Exception("AFR.Data.SetMagnitude pass in array length != number of points");
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00014154 File Offset: 0x00012354
	public double[] method_13()
	{
		short num = (short)1456668673;
		if (num == 0)
		{
		}
		num = (short)2101950604;
		short num2 = num;
		num = (short)758855820;
		switch (num2 == num)
		{
		default:
			num = (short)67371008;
			if (num == 0)
			{
			}
			num = (short)1032126464;
			return this.list_0.Select(new Func<Complex, double>(GClass18.<>c.<>9.method_1)).ToArray<double>();
		}
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000141EC File Offset: 0x000123EC
	public void method_14(double[] double_0)
	{
		short num = (short)2145452032;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_0.Length;
			num = (short)979501057;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_14C;
				case 1:
				{
					if (num2 != this.list_0.Count)
					{
						num = (short)2125856768;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1900545;
					if (num == 0)
					{
					}
					double[] array = this.method_13();
					int num4 = 0;
					num = (short)1418133504;
					num = (short)344915970;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 3:
					num = (short)2074673157;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
				{
					int num4;
					if (num4 >= num2)
					{
						num = (short)1598029828;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array;
					Complex complex_ = Complex.FromPolarCoordinates(array[num4], double_0[num4]);
					this.method_9(complex_, num4);
					num4++;
					num = (short)831601756;
					short num5 = num;
					num = (short)889535580;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)991363072;
						if (num == 0)
						{
						}
						num = (short)1569718275;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				break;
			}
		}
		IL_14C:
		throw new Exception("AFR.Data.SetPhase pass in array length != number of points");
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00014350 File Offset: 0x00012550
	public double[] method_15()
	{
		short num = (short)2053242880;
		num = (short)1315504129;
		if (num == 0)
		{
		}
		num = (short)1010003211;
		short num2 = num;
		num = (short)223898891;
		switch (num2 == num)
		{
		default:
			num = (short)1488977920;
			if (num == 0)
			{
			}
			return this.list_0.Select(new Func<Complex, double>(GClass18.<>c.<>9.method_2)).ToArray<double>();
		}
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000143E8 File Offset: 0x000125E8
	public void method_16(double[] double_0)
	{
		short num = (short)729808896;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_0.Length;
			num = (short)88211457;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_13E;
				case 1:
				{
					if (num2 != this.list_0.Count)
					{
						num = (short)704577536;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array = this.method_19();
					int num4 = 0;
					num = (short)1587281922;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					num = (short)346226688;
					goto IL_AB;
				case 3:
					goto IL_AB;
				case 4:
					goto IL_149;
				case 5:
				{
					int num4;
					if (num4 >= num2)
					{
						num = (short)1058209796;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array;
					Complex complex_ = new Complex(double_0[num4], array[num4]);
					this.method_9(complex_, num4);
					num4++;
					num = (short)956946961;
					short num5 = num;
					num = (short)690412049;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_149;
					default:
						num = (short)1966080000;
						if (num == 0)
						{
						}
						num = (short)978583555;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				break;
				IL_AB:
				num = (short)1583153157;
				num3 = (int)((IntPtr)num);
			}
		}
		IL_13E:
		throw new Exception("AFR.Data.SetReal pass in array length != number of points");
		IL_149:
		num = (short)1658322945;
		if (num == 0)
		{
		}
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00014550 File Offset: 0x00012750
	public double[] method_17()
	{
		short num = (short)1980104704;
		num = (short)164560897;
		if (num == 0)
		{
		}
		num = (short)116748049;
		short num2 = num;
		num = (short)887385873;
		switch (num2 == num)
		{
		default:
			num = (short)1720909824;
			if (num == 0)
			{
			}
			return this.list_0.Select(new Func<Complex, double>(GClass18.<>c.<>9.method_3)).ToArray<double>();
		}
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x000145E8 File Offset: 0x000127E8
	public void method_18(double[] double_0)
	{
		short num = (short)1282146304;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = double_0.Length;
			num = (short)1031208961;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_14D;
				case 1:
				{
					if (num2 != this.list_0.Count)
					{
						num = (short)2029584384;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array = this.method_17();
					int num4 = 0;
					num = (short)1025966080;
					num = (short)827719682;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					goto IL_BC;
				case 3:
					num = (short)281870337;
					if (num == 0)
					{
						goto IL_BC;
					}
					goto IL_BC;
				case 4:
					return;
				case 5:
				{
					int num4;
					if (num4 >= num2)
					{
						num = (short)952893444;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double[] array;
					Complex complex_ = new Complex(array[num4], double_0[num4]);
					this.method_9(complex_, num4);
					num4++;
					num = (short)2077418240;
					short num5 = num;
					num = (short)1823531776;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1885274112;
						if (num == 0)
						{
						}
						num = (short)1463091203;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				break;
				IL_BC:
				num = (short)880803845;
				num3 = (int)((IntPtr)num);
			}
		}
		IL_14D:
		throw new Exception("AFR.Data.SetImaginary pass in array length != number of points");
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00014750 File Offset: 0x00012950
	public double[] method_19()
	{
		short num = (short)1143013376;
		num = (short)936706049;
		if (num == 0)
		{
		}
		num = (short)1149914222;
		short num2 = num;
		num = (short)537283694;
		switch (num2 == num)
		{
		default:
			num = (short)91815936;
			if (num == 0)
			{
			}
			return this.list_0.Select(new Func<Complex, double>(GClass18.<>c.<>9.method_4)).ToArray<double>();
		}
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000147E8 File Offset: 0x000129E8
	public static string[] smethod_0(int[] int_2)
	{
		short num = (short)145752064;
		switch (num)
		{
		}
		List<string> list;
		for (;;)
		{
			num = (short)327286784;
			list = new List<string>();
			int num2 = 0;
			num = (short)37027843;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				case 6:
					num = (short)2040856578;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
				case 3:
				{
					num = (short)662970210;
					short num4 = num;
					num = (short)208543586;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_53;
					default:
						num = (short)2079391745;
						if (num == 0)
						{
						}
						num = (short)1029242880;
						if (num == 0)
						{
						}
						num = (short)747700228;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				{
					int num5;
					if (num5 >= int_2.Length)
					{
						num = (short)1508900869;
						num3 = (int)((IntPtr)num);
						continue;
					}
					int int_3 = int_2[num5];
					int int_4;
					list.Add(GClass18.smethod_1(int_4, int_3));
					num5++;
					num = (short)1312555014;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					goto IL_53;
				case 5:
					num2++;
					num = (short)1257570305;
					num3 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_18F;
				}
				break;
				IL_53:
				if (num2 >= int_2.Length)
				{
					num = (short)135069703;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					int int_4 = int_2[num2];
					int num5 = 0;
					num = (short)1486618624;
					num3 = (int)((IntPtr)num);
				}
			}
		}
		IL_18F:
		return list.ToArray();
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x0001498C File Offset: 0x00012B8C
	public static string smethod_1(int int_2, int int_3)
	{
		short num = (short)86245376;
		num = (short)863355627;
		short num2 = num;
		num = (short)1062650603;
		switch (num2 == num)
		{
		default:
			num = (short)1586036737;
			if (num == 0)
			{
			}
			num = (short)651493376;
			if (num == 0)
			{
			}
			return GClass18.smethod_2(int_2, int_3, MixedModeTags.Empty);
		}
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00014A00 File Offset: 0x00012C00
	public static string smethod_2(int int_2, int int_3, MixedModeTags mixedModeTags_0)
	{
		string arg;
		short num;
		for (;;)
		{
			arg = string.Empty;
			num = (short)1386414082;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1023016960;
					if (int_2 <= 9)
					{
						num = (short)470417414;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_149;
				case 1:
					arg = mixedModeTags_0.ToString();
					num = (short)347602949;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (mixedModeTags_0 != MixedModeTags.Empty)
					{
						num = (short)1745420289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1C;
				case 3:
				{
					if (int_3 <= 9)
					{
						goto IL_120;
					}
					num = (short)1290461817;
					short num3 = num;
					num = (short)997122681;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_120;
					default:
						num = (short)1069744128;
						if (num == 0)
						{
						}
						num = (short)1190002692;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					goto IL_138;
				case 5:
					goto IL_1C;
				case 6:
					num = (short)218824707;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_1C:
				num = (short)1858076672;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_120:
		return string.Format("S{0}{1}{2}", arg, int_2, int_3);
		IL_138:
		num = (short)286195713;
		if (num == 0)
		{
		}
		IL_149:
		return string.Format("S{0}{1}_{2}", arg, int_2, int_3);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00014B70 File Offset: 0x00012D70
	public static string smethod_3(int int_2, int int_3, string string_3)
	{
		short num = (short)1654447542;
		short num2 = num;
		num = (short)2052119990;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)104595456;
			if (num == 0)
			{
			}
			num = (short)1207304193;
			if (num == 0)
			{
			}
			num = (short)909508608;
			if (!string.IsNullOrWhiteSpace(string_3))
			{
				MixedModeTags mixedModeTags_ = (MixedModeTags)Enum.Parse(typeof(MixedModeTags), string_3);
				return GClass18.smethod_2(int_2, int_3, mixedModeTags_);
			}
			break;
		}
		return GClass18.smethod_1(int_2, int_3);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00014C08 File Offset: 0x00012E08
	public static bool smethod_4(string string_3)
	{
		short num = (short)156303360;
		num = (short)1465723567;
		short num2 = num;
		num = (short)1459038895;
		switch (num2 == num)
		{
		default:
			num = (short)1963130880;
			if (num == 0)
			{
			}
			num = (short)235536385;
			if (num == 0)
			{
			}
			return new Regex("^S\\d+_?\\d+$", RegexOptions.IgnoreCase).Match(string_3).Success;
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00014C88 File Offset: 0x00012E88
	public static bool smethod_5(string string_3)
	{
		for (;;)
		{
			IL_00:
			short num = (short)121765888;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num = (short)189136898;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)671101749;
					short num3 = num;
					num = (short)2138190645;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					default:
						num = (short)964624384;
						if (num == 0)
						{
						}
						num = (short)238813185;
						if (num == 0)
						{
						}
						if (GClass19.smethod_0(string_3))
						{
							num = (short)361168899;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					}
					break;
				}
				case 3:
					return true;
				}
				num = (short)1385299968;
				if (!GClass19.smethod_14(string_3))
				{
					return false;
				}
				num = (short)95617025;
				num2 = (int)((IntPtr)num);
			}
		}
		return false;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00014D6C File Offset: 0x00012F6C
	public static string smethod_6(string string_3)
	{
		short num = (short)455540736;
		switch (num)
		{
		}
		string item;
		int item2;
		int item3;
		for (;;)
		{
			num = (short)1973272103;
			short num2 = num;
			num = (short)1655684647;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			num = (short)427622400;
			if (num == 0)
			{
			}
			num = (short)1752039425;
			if (num == 0)
			{
			}
			Tuple<string, int, int> tuple = GClass19.smethod_15(string_3);
			num = (short)378732544;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = (short)288817152;
					if (tuple == null)
					{
						num = (short)1770192897;
						num3 = (int)((IntPtr)num);
						continue;
					}
					item = tuple.Item1;
					item2 = tuple.Item2;
					item3 = tuple.Item3;
					num = (short)899350530;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_117;
				case 2:
					if (string.IsNullOrWhiteSpace(item))
					{
						num = (short)2006908931;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_119;
				case 3:
					goto IL_15E;
				}
				break;
			}
		}
		IL_117:
		return null;
		IL_119:
		char c = item[0];
		char c2 = item[1];
		MixedModeTags mixedModeTags_ = (MixedModeTags)Enum.Parse(typeof(MixedModeTags), c2.ToString() + c.ToString());
		return GClass18.smethod_2(item3, item2, mixedModeTags_);
		IL_15E:
		return GClass18.smethod_1(item3, item2);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00014EE0 File Offset: 0x000130E0
	public void method_20(BinaryWriter binaryWriter_0)
	{
		short num = (short)500891648;
		switch (num)
		{
		}
		for (;;)
		{
			int num2 = 1;
			binaryWriter_0.Write(1);
			num = (short)1478426625;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					binaryWriter_0.Write(this.int_0);
					binaryWriter_0.Write(this.int_1);
					binaryWriter_0.Write(this.string_1);
					int count = this.list_0.Count;
					binaryWriter_0.Write(count);
					int num4 = 0;
					num = (short)1729167364;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					if (num2 == 1)
					{
						num = (short)561643520;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					goto IL_17F;
				case 3:
				{
					num = (short)382375469;
					short num5 = num;
					num = (short)1710003757;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						num = (short)420610048;
						if (num == 0)
						{
						}
						int count;
						int num4;
						if (num4 >= count)
						{
							num = (short)239468546;
							num3 = (int)((IntPtr)num);
							continue;
						}
						Complex complex = this.list_0[num4];
						binaryWriter_0.Write(complex.Real);
						binaryWriter_0.Write(complex.Imaginary);
						num4++;
						num = (short)1364983808;
						num = (short)728498181;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 4:
				case 5:
					num = (short)568328195;
					num3 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
		}
		IL_17F:
		num = (short)1213988865;
		if (num == 0)
		{
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00015080 File Offset: 0x00013280
	public static GClass18 smethod_7(BinaryReader binaryReader_0)
	{
		short num = (short)1018298368;
		switch (num)
		{
		default:
		{
			num = (short)2083127297;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1984167936;
				GClass18 gclass;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					break;
				case 1:
					num = (short)1491730433;
					if (num == 0)
					{
						goto IL_135;
					}
					goto IL_135;
				case 2:
					return gclass;
				case 3:
				{
					num = (short)547753046;
					short num3 = num;
					num = (short)1726549078;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)284426240;
						if (num == 0)
						{
						}
						if (num4 >= num5)
						{
							num = (short)1155923970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double real = binaryReader_0.ReadDouble();
						double imaginary = binaryReader_0.ReadDouble();
						Complex item = new Complex(real, imaginary);
						gclass.list_0.Add(item);
						num4++;
						num = (short)106692613;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 4:
				case 5:
					num = (short)667025411;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_135;
				}
				int int_ = binaryReader_0.ReadInt32();
				int int_2 = binaryReader_0.ReadInt32();
				string string_ = binaryReader_0.ReadString();
				gclass = new GClass18(int_, int_2, string_);
				num5 = binaryReader_0.ReadInt32();
				num4 = 0;
				num = (short)196673540;
				num2 = (int)((IntPtr)num);
				continue;
				IL_135:
				if (binaryReader_0.ReadInt32() != 1)
				{
					break;
				}
				num = (short)901709824;
				num2 = (int)((IntPtr)num);
			}
			return null;
		}
		}
	}

	// Token: 0x0400003F RID: 63
	private SParameterDataSet sparameterDataSet_0;

	// Token: 0x04000040 RID: 64
	private string string_0 = string.Empty;

	// Token: 0x04000041 RID: 65
	private int int_0;

	// Token: 0x04000042 RID: 66
	private int int_1;

	// Token: 0x04000043 RID: 67
	private string string_1 = string.Empty;

	// Token: 0x04000044 RID: 68
	private readonly List<Complex> list_0 = new List<Complex>();

	// Token: 0x04000045 RID: 69
	[NonSerialized]
	string string_2 = 32;
}
