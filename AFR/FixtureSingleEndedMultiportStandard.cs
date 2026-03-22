using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000089 RID: 137
	[ComVisible(false)]
	public class FixtureSingleEndedMultiportStandard : FixtureStandard
	{
		// Token: 0x060009D1 RID: 2513 RVA: 0x00002509 File Offset: 0x00000709
		public FixtureSingleEndedMultiportStandard(FixtureNames fixName, StandardTypes stdType, int portsNum) : base(fixName, stdType)
		{
			this.portsNum = portsNum;
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00099604 File Offset: 0x00097804
		public int PortsCount
		{
			get
			{
				short num = (short)1964459992;
				short num2 = num;
				num = (short)1452296152;
				switch (num2 == num)
				{
				default:
					num = (short)2088173569;
					if (num == 0)
					{
					}
					num = (short)1316159488;
					if (num == 0)
					{
					}
					num = (short)905641984;
					return this.portsNum;
				}
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00099674 File Offset: 0x00097874
		public void fillMultiportThruCollection(SParameterDataSet sparameterDataSet_0)
		{
			short num = (short)1030291456;
			switch (num)
			{
			}
			string text2;
			string text3;
			string text4;
			string text5;
			for (;;)
			{
				this.list_0.Clear();
				int num2 = 0;
				num = (short)870907912;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					int num5;
					string text;
					string text6;
					string text7;
					switch (num3)
					{
					case 0:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						if (fixtureSingleEndedThruStandard == null)
						{
							num = (short)1961754626;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num4 = num2 + 1;
						num5 = num2 + 2;
						num = (short)1784610830;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)403439643;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					case 3:
						text = "_";
						goto IL_7F;
					case 4:
						goto IL_4E5;
					case 5:
						num = (short)1084030998;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!sparameterDataSet_0.e(text2))
						{
							num = (short)808714253;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2043084807;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (!sparameterDataSet_0.e(text3))
						{
							num = (short)1310064658;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						fixtureSingleEndedThruStandard.Freq = sparameterDataSet_0.a(SParameterFrequencyUnit.MHz);
						fixtureSingleEndedThruStandard.S11 = sparameterDataSet_0.a(text4, true).p();
						fixtureSingleEndedThruStandard.S12 = sparameterDataSet_0.a(text5, true).p();
						fixtureSingleEndedThruStandard.S21 = sparameterDataSet_0.a(text2, true).p();
						fixtureSingleEndedThruStandard.S22 = sparameterDataSet_0.a(text3, true).p();
						fixtureSingleEndedThruStandard.DataState = FixtureStandardDataOption.Loaded;
						fixtureSingleEndedThruStandard.SetLoadedSystemZ0(sparameterDataSet_0.w());
						this.list_0.Add(fixtureSingleEndedThruStandard);
						num2 += 2;
						num = (short)2007564297;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 9:
						num = (short)2112684049;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_1C4;
					case 11:
						if (num5 <= 9)
						{
							num = (short)1271529473;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					case 12:
						if (num5 <= 9)
						{
							num = (short)1446510597;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1457389584;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_4F7;
					case 14:
						if (num4 <= 9)
						{
							num = (short)676265994;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1045430275;
						num3 = (int)((IntPtr)num);
						continue;
					case 15:
						return;
					case 16:
						text6 = "_";
						goto IL_EF;
					case 17:
					{
						if (num2 >= this.PortsCount)
						{
							num = (short)1760231439;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = new FixtureSingleEndedThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
						num = (short)530644992;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						goto IL_509;
					case 19:
						if (num4 <= 9)
						{
							num = (short)163708948;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					case 20:
					{
						num = (short)1158092938;
						short num6 = num;
						num = (short)273422474;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C4;
						default:
							num = (short)1640300545;
							if (num == 0)
							{
							}
							num = (short)689569792;
							if (num == 0)
							{
							}
							num = (short)1152843787;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 21:
						if (!sparameterDataSet_0.e(text4))
						{
							num = (short)2090532888;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)472973335;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						text6 = "";
						goto IL_EF;
					case 23:
						if (!sparameterDataSet_0.e(text5))
						{
							num = (short)762380292;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1557463046;
						num3 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_51B;
					case 25:
						text = "";
						goto IL_7F;
					case 26:
						text7 = "_";
						goto IL_26;
					case 27:
						text7 = "";
						goto IL_26;
					}
					break;
					IL_26:
					string arg = text7;
					text5 = string.Format("S{0}{1}{2}", num4, arg, num5);
					text2 = string.Format("S{0}{1}{2}", num5, arg, num4);
					num = (short)2007695372;
					num3 = (int)((IntPtr)num);
					continue;
					IL_7F:
					arg = text;
					text4 = string.Format("S{0}{1}{2}", num4, arg, num4);
					num = (short)1631125523;
					num3 = (int)((IntPtr)num);
					continue;
					IL_EF:
					arg = text6;
					text3 = string.Format("S{0}{1}{2}", num5, arg, num5);
					num = (short)1709244437;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1C4:
					num = (short)438173721;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1F7:
					num = (short)1961689088;
					num = (short)1293615130;
					num3 = (int)((IntPtr)num);
				}
			}
			return;
			IL_4E5:
			throw new Exception(string.Format("Can NOT load {0}!", text5));
			IL_4F7:
			throw new Exception(string.Format("Can NOT load {0}!", text2));
			IL_509:
			throw new Exception(string.Format("Can NOT load {0}!", text3));
			IL_51B:
			throw new Exception(string.Format("Can NOT load {0}!", text4));
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00099BB0 File Offset: 0x00097DB0
		public void clearAll()
		{
			short num = (short)1545145517;
			short num2 = num;
			num = (short)2021002413;
			switch (num2 == num)
			{
			default:
				num = (short)1379139584;
				if (num == 0)
				{
				}
				num = (short)274989057;
				if (num == 0)
				{
				}
				num = (short)95092736;
				this.list_0.Clear();
				return;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00099C24 File Offset: 0x00097E24
		public void addSEThru(FixtureSingleEndedThruStandard stdNew)
		{
			short num = (short)572893621;
			short num2 = num;
			num = (short)663988661;
			switch (num2 == num)
			{
			default:
				num = (short)1903099905;
				if (num == 0)
				{
				}
				num = (short)425000960;
				if (num == 0)
				{
				}
				num = (short)805240832;
				this.list_0.Add(stdNew);
				return;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00099C9C File Offset: 0x00097E9C
		public int FixStandardsCount
		{
			get
			{
				short num = (short)1770727284;
				short num2 = num;
				num = (short)110634868;
				switch (num2 == num)
				{
				default:
					num = (short)603586561;
					if (num == 0)
					{
					}
					num = (short)2003763200;
					if (num == 0)
					{
					}
					num = (short)1811939328;
					return this.list_0.Count;
				}
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00099D10 File Offset: 0x00097F10
		public FixtureStandard getStandardByIndex(int index)
		{
			short num = (short)1599613759;
			short num2 = num;
			num = (short)906767167;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_72;
			case 1:
				break;
			default:
				num = (short)276234240;
				break;
			}
			num = (short)1853030400;
			if (num == 0)
			{
			}
			num = (short)1281359873;
			if (num == 0)
			{
			}
			if (index < this.FixStandardsCount)
			{
				return this.list_0[index];
			}
			IL_72:
			return null;
		}

		// Token: 0x17000319 RID: 793
		public FixtureStandard this[int int_0]
		{
			get
			{
				short num = (short)1295511264;
				short num2 = num;
				num = (short)2087382752;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_72;
				case 1:
					break;
				default:
					num = (short)1282080768;
					break;
				}
				num = (short)1562705921;
				if (num == 0)
				{
				}
				num = (short)1403256832;
				if (num == 0)
				{
				}
				if (int_0 < this.FixStandardsCount)
				{
					return this.list_0[int_0];
				}
				IL_72:
				return null;
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00099E10 File Offset: 0x00098010
		public override bool? IsSingleEndedParamersAvailable()
		{
			short num = (short)375390208;
			switch (num)
			{
			}
			bool value;
			List<FixtureStandard>.Enumerator enumerator;
			for (;;)
			{
				value = true;
				num = (short)1863843842;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_87;
					case 1:
						goto IL_1FB;
					case 2:
						if (this.list_0.Count < 1)
						{
							num = (short)1011679233;
							num2 = (int)((IntPtr)num);
							continue;
						}
						enumerator = this.list_0.GetEnumerator();
						num = (short)236453888;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_87:
			try
			{
				num = (short)620429316;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1E2;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1160249347;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool? flag = enumerator.Current.IsSingleEndedParamersAvailable();
						num = (short)509673474;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						bool? flag;
						if (flag != null)
						{
							num = (short)639041544;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_ED;
					}
					case 3:
						goto IL_145;
					case 5:
						goto IL_1E4;
					case 6:
						goto IL_ED;
					case 7:
					{
						bool? flag;
						if (!flag.Value)
						{
							num = (short)1428488198;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						num = (short)2060255239;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1662255105;
					num2 = (int)((IntPtr)num);
					continue;
					IL_ED:
					num = (short)1500419186;
					short num3 = num;
					num = (short)347116658;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_145:
						num = (short)2001076229;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)133824512;
						if (num == 0)
						{
						}
						value = false;
						num = (short)898695168;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_1E2:
				IL_1E4:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			return new bool?(value);
			IL_1FB:
			num = (short)1995898880;
			num = (short)1305608193;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x0400038E RID: 910
		private int portsNum;

		// Token: 0x0400038F RID: 911
		private readonly List<FixtureStandard> list_0 = new List<FixtureStandard>();
	}
}
