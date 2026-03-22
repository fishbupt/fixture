using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000088 RID: 136
	[ComVisible(false)]
	public class FixtureDifferentialReflectStandard : FixtureStandard
	{
		// Token: 0x060009BD RID: 2493 RVA: 0x000024EE File Offset: 0x000006EE
		public FixtureDifferentialReflectStandard(FixtureNames fixName, StandardTypes stdType) : base(fixName, stdType)
		{
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00098814 File Offset: 0x00096A14
		public Complex[] Zeros
		{
			get
			{
				short num = (short)1913126917;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					case 9:
						num = (short)1479671809;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_116;
					case 2:
						goto IL_1BC;
					case 3:
						num = (short)423034888;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)775170526;
						short num3 = num;
						num = (short)752036318;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_116;
						default:
							num = (short)823918592;
							num = (short)1263337472;
							if (num == 0)
							{
							}
							num = (short)1261371398;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (this.Sdd11 != null)
						{
							num = (short)859570179;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B1;
					case 7:
						goto IL_1B1;
					case 8:
						if (this.Sdd11.Length == 0)
						{
							num = (short)2040856583;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.complex_0 = new Complex[this.Sdd11.Length];
						num4 = 0;
						num = (short)1499791360;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.complex_0 == null)
					{
						num = (short)872546308;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BC;
					IL_116:
					if (num4 >= this.Sdd11.Length)
					{
						num = (short)981860354;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.complex_0[num4] = Complex.Zero;
						num4++;
						num = (short)1124728833;
						if (num == 0)
						{
						}
						num = (short)269942793;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1B1:
				throw new Exception("Please load or measure Sdd11 of differential thru standard first.");
				IL_1BC:
				return this.complex_0;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x000989E4 File Offset: 0x00096BE4
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00098A54 File Offset: 0x00096C54
		public Complex[] Sdd11
		{
			get
			{
				short num = (short)526549045;
				short num2 = num;
				num = (short)1115979829;
				switch (num2 == num)
				{
				default:
					num = (short)449708033;
					if (num == 0)
					{
					}
					num = (short)1367015424;
					if (num == 0)
					{
					}
					num = (short)525533184;
					return this.complex_1;
				}
			}
			set
			{
				short num = (short)13531141;
				short num2 = num;
				num = (short)1935439877;
				switch (num2 == num)
				{
				default:
					num = (short)1276379137;
					if (num == 0)
					{
					}
					num = (short)1819607040;
					if (num == 0)
					{
					}
					num = (short)624623616;
					this.complex_1 = value;
					this.method_0();
					return;
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00098ACC File Offset: 0x00096CCC
		public Complex[] Sdc11
		{
			get
			{
				short num = (short)208979116;
				short num2 = num;
				num = (short)1867433132;
				switch (num2 == num)
				{
				default:
					num = (short)604438528;
					if (num == 0)
					{
					}
					num = (short)981270529;
					if (num == 0)
					{
					}
					num = (short)828702720;
					return this.Zeros;
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00098B3C File Offset: 0x00096D3C
		public Complex[] Scd11
		{
			get
			{
				short num = (short)1327629064;
				short num2 = num;
				num = (short)166986504;
				switch (num2 == num)
				{
				default:
					num = (short)982646785;
					if (num == 0)
					{
					}
					num = (short)1604648960;
					if (num == 0)
					{
					}
					num = (short)1272250368;
					return this.Zeros;
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x00098BAC File Offset: 0x00096DAC
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x00098C1C File Offset: 0x00096E1C
		public Complex[] Scc11
		{
			get
			{
				short num = (short)1695549502;
				short num2 = num;
				num = (short)270272574;
				switch (num2 == num)
				{
				default:
					num = (short)1748959232;
					if (num == 0)
					{
					}
					num = (short)1336213505;
					if (num == 0)
					{
					}
					num = (short)661913600;
					return this.complex_2;
				}
			}
			set
			{
				short num = (short)133762354;
				short num2 = num;
				num = (short)2093026610;
				switch (num2 == num)
				{
				default:
					num = (short)271712256;
					if (num == 0)
					{
					}
					num = (short)115605505;
					if (num == 0)
					{
					}
					num = (short)1606418432;
					this.complex_2 = value;
					this.method_0();
					return;
				}
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00098C94 File Offset: 0x00096E94
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00098D04 File Offset: 0x00096F04
		public Complex[] S11
		{
			[CompilerGenerated]
			get
			{
				short num = (short)403758712;
				short num2 = num;
				num = (short)315088504;
				switch (num2 == num)
				{
				default:
					num = (short)313655297;
					if (num == 0)
					{
					}
					num = (short)396296192;
					if (num == 0)
					{
					}
					num = (short)532676608;
					return this.complex_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1741553665;
				if (num == 0)
				{
				}
				num = (short)1753363716;
				short num2 = num;
				num = (short)1414935812;
				switch (num2 == num)
				{
				default:
					num = (short)1292763136;
					if (num == 0)
					{
					}
					num = (short)408616960;
					this.complex_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00098D74 File Offset: 0x00096F74
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00098DE4 File Offset: 0x00096FE4
		public Complex[] S12
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2075722555;
				short num2 = num;
				num = (short)1575682875;
				switch (num2 == num)
				{
				default:
					num = (short)1145634817;
					if (num == 0)
					{
					}
					num = (short)2104295424;
					if (num == 0)
					{
					}
					num = (short)1731395584;
					return this.complex_4;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)242812570;
				short num2 = num;
				num = (short)803473050;
				switch (num2 == num)
				{
				default:
					num = (short)1150615552;
					if (num == 0)
					{
					}
					num = (short)656408577;
					if (num == 0)
					{
					}
					num = (short)1213333504;
					this.complex_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00098E54 File Offset: 0x00097054
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00098EC4 File Offset: 0x000970C4
		public Complex[] S21
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1735972590;
				short num2 = num;
				num = (short)33609454;
				switch (num2 == num)
				{
				default:
					num = (short)652804097;
					if (num == 0)
					{
					}
					num = (short)1309212672;
					if (num == 0)
					{
					}
					num = (short)1215168512;
					return this.complex_5;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1489700782;
				short num2 = num;
				num = (short)1405355950;
				switch (num2 == num)
				{
				default:
					num = (short)1670905856;
					if (num == 0)
					{
					}
					num = (short)897318913;
					if (num == 0)
					{
					}
					num = (short)1304625152;
					this.complex_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00098F34 File Offset: 0x00097134
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00098FA4 File Offset: 0x000971A4
		public Complex[] S22
		{
			[CompilerGenerated]
			get
			{
				short num = (short)160104449;
				if (num == 0)
				{
				}
				num = (short)812786759;
				short num2 = num;
				num = (short)1969366087;
				switch (num2 == num)
				{
				default:
					num = (short)712572928;
					if (num == 0)
					{
					}
					num = (short)592773120;
					return this.complex_6;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)322414712;
				short num2 = num;
				num = (short)936618104;
				switch (num2 == num)
				{
				default:
					num = (short)580911104;
					if (num == 0)
					{
					}
					num = (short)508821505;
					if (num == 0)
					{
					}
					num = (short)1985085440;
					this.complex_6 = value;
					return;
				}
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00099014 File Offset: 0x00097214
		private void method_0()
		{
			short num = (short)1023578228;
			short num2 = num;
			num = (short)1212649588;
			switch (num2 == num)
			{
			default:
				num = (short)727908353;
				if (num == 0)
				{
				}
				num = (short)308215808;
				if (num == 0)
				{
				}
				num = (short)359923712;
				this.S11 = null;
				this.S12 = null;
				this.S21 = null;
				this.S22 = null;
				return;
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0009909C File Offset: 0x0009729C
		private void method_1()
		{
			SParameterDataSet sparameterDataSet;
			for (;;)
			{
				short num = (short)2146238465;
				if (num != 0)
				{
				}
				Complex[] array = new Complex[this.Sdd11.Length];
				int num2 = 0;
				num = (short)300271560;
				short num3 = num;
				num = (short)1955907528;
				int num4;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_23D:
					num = (short)702349322;
					num4 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1060241408;
					if (num == 0)
					{
					}
					num = (short)2055602177;
					num4 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_22B;
					case 1:
					case 6:
						num = (short)1143734280;
						num4 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)376897536;
						sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.c(new DutPortsMapping(2));
						sparameterDataSet.a(new c6("Sdd11", this.Sdd11), false);
						sparameterDataSet.a(new c6("Scc11", this.Scc11), false);
						num = (short)206962697;
						num4 = (int)((IntPtr)num);
						continue;
					case 3:
					case 4:
						goto IL_269;
					case 5:
						sparameterDataSet.a(new c6("Scd11", array), false);
						num = (short)1548353539;
						num4 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this.Scd11 == null)
						{
							num = (short)529399813;
							num4 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet.a(new c6("Scd11", this.Scd11), false);
						num = (short)1311244292;
						num4 = (int)((IntPtr)num);
						continue;
					case 8:
						if (num2 >= this.Sdd11.Length)
						{
							num = (short)633405442;
							num4 = (int)((IntPtr)num);
							continue;
						}
						array[num2] = Complex.Zero;
						num2++;
						num = (short)2100953094;
						num4 = (int)((IntPtr)num);
						continue;
					case 9:
						if (this.Sdc11 == null)
						{
							num = (short)1115029504;
							num4 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet.a(new c6("Sdc11", this.Sdc11), false);
						num = (short)1980301323;
						num4 = (int)((IntPtr)num);
						continue;
					case 10:
					case 11:
						num = (short)76283911;
						num4 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				continue;
				IL_22B:
				sparameterDataSet.a(new c6("Sdc11", array), false);
				goto IL_23D;
			}
			IL_269:
			sparameterDataSet.d();
			this.S11 = sparameterDataSet.a("S11", true).p();
			this.S12 = sparameterDataSet.a("S12", true).p();
			this.S21 = sparameterDataSet.a("S21", true).p();
			this.S22 = sparameterDataSet.a("S22", true).p();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00099374 File Offset: 0x00097574
		public Complex[] GetSingleEndedParameter(string name)
		{
			short num = (short)200867841;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				string a;
				switch (num2)
				{
				case 0:
					break;
				case 1:
					goto IL_17D;
				case 2:
					goto IL_163;
				case 3:
					if (!(a == "S12"))
					{
						num = (short)875823114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1CE;
				case 4:
					if (!(a == "S21"))
					{
						num = (short)1473970182;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1D5;
				case 5:
					goto IL_1DC;
				case 6:
					num = (short)63438849;
					if (num == 0)
					{
					}
					num = (short)848953353;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					this.method_1();
					num = (short)1888747522;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)748552195;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					if (!(a == "S22"))
					{
						num = (short)240975872;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)22128782;
					short num3 = num;
					num = (short)1944955022;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_AB;
					}
					goto Block_3;
				}
				case 10:
					num = (short)1370292228;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (!(a == "S11"))
					{
						num = (short)1602551816;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_205;
				default:
					goto IL_17D;
				}
				IL_AB:
				num = (short)1121976320;
				num = (short)1154940933;
				num2 = (int)((IntPtr)num);
				continue;
				IL_163:
				a = name.ToUpper();
				num = (short)192741387;
				num2 = (int)((IntPtr)num);
				continue;
				IL_17D:
				if (this.S11 != null)
				{
					goto IL_163;
				}
				num = (short)1313275911;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			goto IL_1ED;
			IL_1CE:
			return this.S12;
			IL_1D5:
			return this.S21;
			IL_1DC:
			throw new Exception(string.Format("Can NOT get {0} from differential reflection standard.", name));
			IL_1ED:
			num = (short)1729953792;
			if (num == 0)
			{
			}
			return this.S22;
			IL_205:
			return this.S11;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0009958C File Offset: 0x0009778C
		public override bool? IsSingleEndedParamersAvailable()
		{
			short num = (short)839687416;
			short num2 = num;
			num = (short)822975736;
			switch (num2 == num)
			{
			default:
				num = (short)754581504;
				if (num == 0)
				{
				}
				num = (short)328466433;
				if (num == 0)
				{
				}
				num = (short)234422272;
				return new bool?(this.S11 != null);
			}
		}

		// Token: 0x04000387 RID: 903
		private Complex[] complex_0;

		// Token: 0x04000388 RID: 904
		private Complex[] complex_1;

		// Token: 0x04000389 RID: 905
		private Complex[] complex_2;

		// Token: 0x0400038A RID: 906
		[CompilerGenerated]
		private Complex[] complex_3;

		// Token: 0x0400038B RID: 907
		[CompilerGenerated]
		private Complex[] complex_4;

		// Token: 0x0400038C RID: 908
		[CompilerGenerated]
		private Complex[] complex_5;

		// Token: 0x0400038D RID: 909
		[CompilerGenerated]
		private Complex[] complex_6;
	}
}
