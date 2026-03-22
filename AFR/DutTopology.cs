using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000070 RID: 112
	[ComVisible(false)]
	public class DutTopology
	{
		// Token: 0x06000910 RID: 2320 RVA: 0x000902A8 File Offset: 0x0008E4A8
		public DutTopology(int dutPorts, int pnaPorts)
		{
			this.dictionary_0 = new Dictionary<int, DutPnaPortMap>(dutPorts);
			for (int i = 1; i <= dutPorts; i++)
			{
				DutPnaPortMap dutPnaPortMap = new DutPnaPortMap
				{
					DutPhysicalPortNum = i,
					DutLogicalPortNum = i
				};
				if (i <= pnaPorts)
				{
					dutPnaPortMap.PnaTestPortNum = i;
				}
				this.dictionary_0.Add(i, dutPnaPortMap);
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00090300 File Offset: 0x0008E500
		public int NumOfDutPorts
		{
			get
			{
				short num = (short)706469882;
				short num2 = num;
				num = (short)1199824890;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_137;
				case 1:
					break;
				default:
					num = (short)2138898432;
					break;
				}
				num = (short)2082865152;
				if (num == 0)
				{
				}
				int num3 = 0;
				using (Dictionary<int, DutPnaPortMap>.ValueCollection.Enumerator enumerator = this.dictionary_0.Values.GetEnumerator())
				{
					num = (short)704249859;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (enumerator.Current.DutLogicalPortNum > 0)
							{
								num = (short)670236673;
								num4 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 1:
							num3++;
							num = (short)1079377924;
							num4 = (int)((IntPtr)num);
							continue;
						case 2:
							num = (short)1187119110;
							num4 = (int)((IntPtr)num);
							continue;
						case 5:
							if (!enumerator.MoveNext())
							{
								num = (short)1609564162;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1243938816;
							num4 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_127;
						}
						num = (short)248905733;
						num4 = (int)((IntPtr)num);
					}
					IL_127:;
				}
				IL_137:
				num = (short)164495361;
				if (num == 0)
				{
				}
				return num3;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00090468 File Offset: 0x0008E668
		public int NumOfPnaPorts
		{
			get
			{
				short num = (short)1308884624;
				short num2 = num;
				num = (short)1682636432;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return num3;
				case 1:
					break;
				default:
					num = (short)1153105920;
					break;
				}
				num = (short)1634926593;
				if (num == 0)
				{
				}
				num = (short)1919025152;
				if (num == 0)
				{
				}
				num3 = 0;
				using (Dictionary<int, DutPnaPortMap>.ValueCollection.Enumerator enumerator = this.dictionary_0.Values.GetEnumerator())
				{
					num = (short)980353027;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (enumerator.Current.PnaTestPortNum > 0)
							{
								num = (short)714342401;
								num4 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 1:
							num3++;
							num = (short)798490628;
							num4 = (int)((IntPtr)num);
							continue;
						case 2:
							num = (short)1154875398;
							num4 = (int)((IntPtr)num);
							continue;
						case 5:
							if (!enumerator.MoveNext())
							{
								num = (short)1450901506;
								num4 = (int)((IntPtr)num);
								continue;
							}
							num = (short)973537280;
							num4 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_138;
						}
						num = (short)1890516997;
						num4 = (int)((IntPtr)num);
					}
					IL_138:;
				}
				return num3;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x000905D0 File Offset: 0x0008E7D0
		public bool IsDifferentialOnePort
		{
			get
			{
				short num = (short)89391106;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						if (this.ToDutLogicalPort(1) > 0)
						{
							num = (short)72351749;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_A8;
					case 3:
					{
						if (this.ToDutLogicalPort(3) <= 0)
						{
							return false;
						}
						num = (short)1028653056;
						num = (short)1498159978;
						short num3 = num;
						num = (short)389684074;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)653918208;
							if (num == 0)
							{
							}
							num = (short)758710276;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						return true;
					case 5:
						break;
					default:
						goto IL_A8;
					}
					num = (short)536608769;
					if (num == 0)
					{
					}
					num = (short)1498021891;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A8:
					if (this.NumOfDutPorts != 2)
					{
						num = (short)200409088;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1929052161;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000906F4 File Offset: 0x0008E8F4
		public bool IsSingleEndedOnePort
		{
			get
			{
				short num = (short)816951631;
				short num2 = num;
				num = (short)401453391;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1707343872;
					num = (short)1510670337;
					if (num == 0)
					{
					}
					num = (short)1809580032;
					if (num == 0)
					{
					}
					if (this.NumOfDutPorts != 1)
					{
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0009076C File Offset: 0x0008E96C
		public void SetPortsMap(int dutPhysicalPortId, int dutLogicalPort, int pnaTestPort, bool autoSwap = false)
		{
			short num = (short)2144403456;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = -1;
				Dictionary<int, DutPnaPortMap>.ValueCollection.Enumerator enumerator = this.dictionary_0.Values.GetEnumerator();
				num = (short)1876099076;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1596522501;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						int dutLogicalPortNum;
						this.dictionary_0[num2].DutLogicalPortNum = dutLogicalPortNum;
						num = (short)61341702;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						int num4;
						if (num4 >= 0)
						{
							num = (short)116391936;
							num = (short)269680648;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 3:
						if (autoSwap)
						{
							num = (short)1833697280;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
					{
						try
						{
							num = (short)196673539;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1117782017;
										num3 = (int)((IntPtr)num);
										continue;
									}
									DutPnaPortMap dutPnaPortMap = enumerator.Current;
									num = (short)264699909;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 1:
									num = (short)1091239942;
									num3 = (int)((IntPtr)num);
									continue;
								case 2:
								{
									DutPnaPortMap dutPnaPortMap;
									num2 = dutPnaPortMap.DutPhysicalPortNum;
									num = (short)1780350980;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									goto IL_2BE;
								case 5:
								{
									DutPnaPortMap dutPnaPortMap;
									if (dutPnaPortMap.DutLogicalPortNum == dutLogicalPort)
									{
										num = (short)2146762754;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 6:
									goto IL_2C0;
								}
								num = (short)1117454336;
								num3 = (int)((IntPtr)num);
							}
							IL_2BE:
							IL_2C0:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						int dutLogicalPortNum = this.dictionary_0[dutPhysicalPortId].DutLogicalPortNum;
						int num4 = -1;
						enumerator = this.dictionary_0.Values.GetEnumerator();
						num = (short)793051143;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (num2 >= 0)
						{
							num = (short)1990197249;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_170;
					case 6:
						goto IL_170;
					case 7:
						try
						{
							num = (short)1484980227;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
								{
									DutPnaPortMap dutPnaPortMap2;
									if (dutPnaPortMap2.PnaTestPortNum == pnaTestPort)
									{
										num = (short)1219821569;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 1:
								{
									DutPnaPortMap dutPnaPortMap2;
									int num4 = dutPnaPortMap2.DutPhysicalPortNum;
									num = (short)139460613;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1232863236;
										num3 = (int)((IntPtr)num);
										continue;
									}
									DutPnaPortMap dutPnaPortMap2 = enumerator.Current;
									num = (short)1774845952;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									num = (short)626589702;
									num3 = (int)((IntPtr)num);
									continue;
								case 5:
									goto IL_158;
								case 6:
									goto IL_15D;
								}
								num = (short)1210843138;
								num3 = (int)((IntPtr)num);
							}
							IL_158:
							IL_15D:
							goto IL_392;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_170;
					case 8:
					{
						int num4;
						int pnaTestPortNum;
						this.dictionary_0[num4].PnaTestPortNum = pnaTestPortNum;
						num = (short)31522825;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_40A;
					}
					break;
					IL_170:
					num = (short)924215545;
					short num5 = num;
					num = (short)1125214457;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_392:
						int pnaTestPortNum = this.dictionary_0[dutPhysicalPortId].PnaTestPortNum;
						this.dictionary_0[dutPhysicalPortId].DutLogicalPortNum = dutLogicalPort;
						this.dictionary_0[dutPhysicalPortId].PnaTestPortNum = pnaTestPort;
						num = (short)347996163;
						num3 = (int)((IntPtr)num);
						break;
					}
					default:
						num = (short)1958543360;
						if (num == 0)
						{
						}
						num = (short)223936514;
						num3 = (int)((IntPtr)num);
						break;
					}
				}
			}
			IL_40A:
			num = (short)510459905;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00090BB0 File Offset: 0x0008EDB0
		public int ToPnaTestPort(int dutPhysicalPortId)
		{
			short num = (short)170983425;
			if (num == 0)
			{
			}
			num = (short)1673986050;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1480589313;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this.dictionary_0.Count == 0)
					{
						num = (short)122028037;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
					goto IL_AE;
				case 3:
				{
					if (!this.dictionary_0.Keys.Contains(dutPhysicalPortId))
					{
						return 0;
					}
					num = (short)1619656704;
					num = (short)920306493;
					short num3 = num;
					num = (short)1507967805;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1690304512;
						if (num == 0)
						{
						}
						num = (short)892403716;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					goto IL_11C;
				case 5:
					return 0;
				default:
					goto IL_AE;
				}
				num = (short)1442775043;
				num2 = (int)((IntPtr)num);
				continue;
				IL_AE:
				if (this.dictionary_0 == null)
				{
					return 0;
				}
				num = (short)609091584;
				num2 = (int)((IntPtr)num);
			}
			return 0;
			IL_11C:
			return this.dictionary_0[dutPhysicalPortId].PnaTestPortNum;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00090CEC File Offset: 0x0008EEEC
		public int ToDutLogicalPort(int dutPhysicalPortId)
		{
			short num = (short)1293811714;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1163460609;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this.dictionary_0.Count == 0)
					{
						num = (short)330104837;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
					goto IL_AE;
				case 3:
					if (this.dictionary_0.Keys.Contains(dutPhysicalPortId))
					{
						num = (short)732165585;
						short num3 = num;
						num = (short)1596257745;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9B;
						case 1:
							break;
						default:
							num = (short)283443200;
							break;
						}
						num = (short)2045181952;
						if (num == 0)
						{
						}
						num = (short)2104819713;
						if (num == 0)
						{
						}
						num = (short)957677572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return 0;
				case 4:
					goto IL_11C;
				case 5:
					return 0;
				default:
					goto IL_AE;
				}
				IL_9B:
				num = (short)1251540995;
				num2 = (int)((IntPtr)num);
				continue;
				IL_AE:
				if (this.dictionary_0 == null)
				{
					return 0;
				}
				num = (short)2052194304;
				num2 = (int)((IntPtr)num);
			}
			return 0;
			IL_11C:
			return this.dictionary_0[dutPhysicalPortId].DutLogicalPortNum;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00090E28 File Offset: 0x0008F028
		public string ToPnaSingleEndedSParameter(int outputDutPhysicalPortId, int inputDutPhysicalPortId)
		{
			int num;
			int num2;
			short num3;
			for (;;)
			{
				num = this.ToPnaTestPort(outputDutPhysicalPortId);
				num2 = this.ToPnaTestPort(inputDutPhysicalPortId);
				num3 = (short)1691811840;
				int num4 = (int)((IntPtr)num3);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num <= 9)
						{
							num3 = (short)1103888385;
							if (num3 == 0)
							{
							}
							num3 = (short)42598402;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						goto IL_ED;
					case 1:
					{
						num3 = (short)1234336268;
						short num5 = num3;
						num3 = (short)153647628;
						switch ((num5 == num3) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06;
						default:
							num3 = (short)405274624;
							if (num3 == 0)
							{
							}
							if (num2 > 9)
							{
								num3 = (short)186122243;
								num4 = (int)((IntPtr)num3);
								continue;
							}
							goto IL_D6;
						}
						break;
					}
					case 2:
						goto IL_06;
					case 3:
						goto IL_ED;
					}
					break;
					IL_06:
					num3 = (short)1360855041;
					num4 = (int)((IntPtr)num3);
				}
			}
			IL_D6:
			return string.Format("S{0}{1}", num, num2);
			IL_ED:
			num3 = (short)223412224;
			return string.Format("S{0}_{1}", num, num2);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00090F44 File Offset: 0x0008F144
		public string ToDutLogicalSingleEndedSParameter(int outputDutPhysicalPortId, int inputDutPhysicalPortId)
		{
			int num;
			int num2;
			short num3;
			for (;;)
			{
				num = this.ToDutLogicalPort(outputDutPhysicalPortId);
				num2 = this.ToDutLogicalPort(inputDutPhysicalPortId);
				num3 = (short)291176448;
				int num4 = (int)((IntPtr)num3);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num <= 9)
						{
							num3 = (short)367656962;
							num4 = (int)((IntPtr)num3);
							continue;
						}
						goto IL_F3;
					case 1:
					{
						num3 = (short)1688769730;
						short num5 = num3;
						num3 = (short)68195522;
						switch ((num5 == num3) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06;
						default:
							num3 = (short)443154432;
							if (num3 == 0)
							{
							}
							if (num2 > 9)
							{
								num3 = (short)1255145475;
								num4 = (int)((IntPtr)num3);
								continue;
							}
							goto IL_CB;
						}
						break;
					}
					case 2:
						goto IL_06;
					case 3:
						goto IL_E2;
					}
					break;
					IL_06:
					num3 = (short)994246656;
					num3 = (short)319422465;
					num4 = (int)((IntPtr)num3);
				}
			}
			IL_CB:
			return string.Format("S{0}{1}", num, num2);
			IL_E2:
			num3 = (short)266731521;
			if (num3 == 0)
			{
			}
			IL_F3:
			return string.Format("S{0}_{1}", num, num2);
		}

		// Token: 0x040002CE RID: 718
		private readonly Dictionary<int, DutPnaPortMap> dictionary_0;
	}
}
