using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000004 RID: 4
	[ComVisible(false)]
	public class AFRDifferentialWorker : AFRWorker
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000021ED File Offset: 0x000003ED
		public AFRDifferentialWorker(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000996C File Offset: 0x00007B6C
		public override FixtureStandard Std2XThru
		{
			get
			{
				short num = (short)574291969;
				if (num == 0)
				{
				}
				num = (short)1440743425;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_BF;
					case 2:
						num = (short)1255014400;
						this._std2XThru = new FixtureDifferentialThruStandard(FixtureNames.Thru, StandardTypes.Std2xThru);
						num = (short)222167040;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this._std2XThru != null)
					{
						break;
					}
					num = (short)1369695852;
					short num3 = num;
					num = (short)1890051692;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_BF;
					default:
						num = (short)1762525184;
						if (num == 0)
						{
						}
						num = (short)1959264258;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_BF:
				return this._std2XThru;
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00009A40 File Offset: 0x00007C40
		public override void LoadStd2XThru(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			short num;
			for (;;)
			{
				fixtureDifferentialThruStandard = (this.Std2XThru as FixtureDifferentialThruStandard);
				if (base.LoadThruStandard(filePath, fixtureDifferentialThruStandard, funcRemapPorts, true))
				{
					num = (short)804514378;
					short num2 = num;
					num = (short)1825630794;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_4B;
			}
			goto IL_66;
			IL_4B:
			num = (short)292552705;
			if (num == 0)
			{
			}
			num = (short)1525743616;
			return;
			IL_66:
			num = (short)1438580736;
			if (num == 0)
			{
			}
			fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00009AE4 File Offset: 0x00007CE4
		public override void MeasureStd2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1657239918;
			short num2 = num;
			num = (short)1441102190;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1657208832;
				if (num == 0)
				{
				}
				num = (short)264306689;
				if (num == 0)
				{
				}
				num = (short)1821245440;
				int p1positive = pnaTestPorts[0];
				int p2positive = pnaTestPorts[1];
				int p1negative = pnaTestPorts[2];
				int p2negative = pnaTestPorts[3];
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.Std2XThru as FixtureDifferentialThruStandard;
				base.MeasureThruStandard(pnaSession_0, p1positive, p2positive, p1negative, p2negative, fixtureDifferentialThruStandard);
				fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00009B98 File Offset: 0x00007D98
		protected FixtureDifferentialReflectStandard Get_Differential_Std(FixtureNames fixName, StandardTypes stdType)
		{
			FixtureStandard std;
			short num;
			for (;;)
			{
				std = base.GetStd(fixName, stdType);
				if (std == null)
				{
					num = (short)1760231424;
					num = (short)1647968257;
					if (num == 0)
					{
					}
					num = (short)1865207488;
					short num2 = num;
					num = (short)1243598528;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_59;
			}
			goto IL_60;
			IL_59:
			return std as FixtureDifferentialReflectStandard;
			IL_60:
			num = (short)473825280;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00009C18 File Offset: 0x00007E18
		protected FixtureDifferentialReflectStandard GetStdAOpen()
		{
			short num = (short)1491059427;
			short num2 = num;
			num = (short)1970717411;
			switch (num2 == num)
			{
			default:
				num = (short)1306984449;
				if (num == 0)
				{
				}
				num = (short)1455030272;
				if (num == 0)
				{
				}
				num = (short)2054356992;
				return this.Get_Differential_Std(FixtureNames.FixtureA, StandardTypes.StdOpen);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00009C8C File Offset: 0x00007E8C
		public override void MeasureStdAOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)2135970317;
			short num2 = num;
			num = (short)2006012429;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1342898177;
				if (num == 0)
				{
				}
				num = (short)292093952;
				if (num == 0)
				{
				}
				num = (short)400490496;
				int p1positive = pnaTestPorts[0];
				int p1negative = pnaTestPorts[1];
				FixtureDifferentialReflectStandard stdAOpen = this.GetStdAOpen();
				base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, stdAOpen);
				stdAOpen.Length = base.CalcFixtureLengthUsingOpen(stdAOpen.Freq, stdAOpen.Sdd11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00009D2C File Offset: 0x00007F2C
		public override void MeasureStd(FixtureNames fixName, StandardTypes stdType, PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1559822336;
			switch (num)
			{
			default:
			{
				num = (short)655753233;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)729612289;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_645;
					case 1:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num = (short)2019295232;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)515112960;
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = this.StdCollection[num3] as FixtureDifferentialReflectStandard;
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard2;
						fixtureDifferentialReflectStandard.Freq = fixtureDifferentialReflectStandard2.Freq;
						fixtureDifferentialReflectStandard.Sdd11 = fixtureDifferentialReflectStandard2.Sdd11;
						fixtureDifferentialReflectStandard.Scc11 = fixtureDifferentialReflectStandard2.Scc11;
						fixtureDifferentialReflectStandard.DataState = FixtureStandardDataOption.Measured;
						fixtureDifferentialReflectStandard.LoadedFilePath = "Measured";
						num3++;
						num = (short)1180958743;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						fixtureDifferentialThruStandard.Freq = fixtureDifferentialThruStandard2.Freq;
						fixtureDifferentialThruStandard.Sdd11 = fixtureDifferentialThruStandard2.Sdd11;
						fixtureDifferentialThruStandard.Sdd12 = fixtureDifferentialThruStandard2.Sdd12;
						fixtureDifferentialThruStandard.Sdd21 = fixtureDifferentialThruStandard2.Sdd21;
						fixtureDifferentialThruStandard.Sdd22 = fixtureDifferentialThruStandard2.Sdd22;
						fixtureDifferentialThruStandard.Scc11 = fixtureDifferentialThruStandard2.Scc11;
						fixtureDifferentialThruStandard.Scc12 = fixtureDifferentialThruStandard2.Scc12;
						fixtureDifferentialThruStandard.Scc21 = fixtureDifferentialThruStandard2.Scc21;
						fixtureDifferentialThruStandard.Scc22 = fixtureDifferentialThruStandard2.Scc22;
						fixtureDifferentialThruStandard.S11 = fixtureDifferentialThruStandard2.S11;
						fixtureDifferentialThruStandard.S12 = fixtureDifferentialThruStandard2.S12;
						fixtureDifferentialThruStandard.S13 = fixtureDifferentialThruStandard2.S13;
						fixtureDifferentialThruStandard.S14 = fixtureDifferentialThruStandard2.S14;
						fixtureDifferentialThruStandard.S21 = fixtureDifferentialThruStandard2.S21;
						fixtureDifferentialThruStandard.S22 = fixtureDifferentialThruStandard2.S22;
						fixtureDifferentialThruStandard.S23 = fixtureDifferentialThruStandard2.S23;
						fixtureDifferentialThruStandard.S24 = fixtureDifferentialThruStandard2.S24;
						fixtureDifferentialThruStandard.S31 = fixtureDifferentialThruStandard2.S31;
						fixtureDifferentialThruStandard.S32 = fixtureDifferentialThruStandard2.S32;
						fixtureDifferentialThruStandard.S33 = fixtureDifferentialThruStandard2.S33;
						fixtureDifferentialThruStandard.S34 = fixtureDifferentialThruStandard2.S34;
						fixtureDifferentialThruStandard.S41 = fixtureDifferentialThruStandard2.S41;
						fixtureDifferentialThruStandard.S42 = fixtureDifferentialThruStandard2.S42;
						fixtureDifferentialThruStandard.S43 = fixtureDifferentialThruStandard2.S43;
						fixtureDifferentialThruStandard.S44 = fixtureDifferentialThruStandard2.S44;
						fixtureDifferentialThruStandard.DataState = fixtureDifferentialThruStandard2.DataState;
						fixtureDifferentialThruStandard.SetLoadedSystemZ0(fixtureDifferentialThruStandard2.GetLoadedSystemZ0());
						fixtureDifferentialThruStandard.LoadedFilePath = fixtureDifferentialThruStandard2.LoadedFilePath;
						fixtureDifferentialThruStandard.Length = fixtureDifferentialThruStandard2.Length;
						num = (short)1694367768;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					case 23:
						num = (short)1401552897;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						break;
					case 5:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)257622030;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 6:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
						this.method_25(fixtureDifferentialThruStandard);
						num = (short)234291208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_63E;
					case 9:
					{
						if (!stdType.IsReflection())
						{
							num = (short)790954002;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int p1positive = pnaTestPorts[0];
						int p1negative = pnaTestPorts[1];
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard2 = this.Get_Differential_Std(fixName, stdType);
						base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, fixtureDifferentialReflectStandard2);
						fixtureDifferentialReflectStandard2.Length = base.CalcLengthUsingReflect(fixtureDifferentialReflectStandard2.Freq, fixtureDifferentialReflectStandard2.Sdd11);
						num = (short)256966667;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
						if (fixtureDifferentialThruStandard != null)
						{
							num = (short)1553006594;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63E;
					}
					case 11:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)557711380;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_645;
					case 12:
					{
						FixtureNames fixName2 = fixName + 1;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdCollection.Find(fixName2, StandardTypes.Std2xThru) as FixtureDifferentialThruStandard;
						num = (short)322961418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						num = (short)1755492949;
						short num4 = num;
						num = (short)1359065685;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_46F;
						default:
						{
							num = (short)1295384576;
							if (num == 0)
							{
							}
							FixtureDifferentialThruStandard fixtureDifferentialThruStandard2 = this.StdCollection.Find(fixName, stdType) as FixtureDifferentialThruStandard;
							num = (short)41680918;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 14:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						this.method_25(fixtureDifferentialThruStandard2);
						goto IL_46F;
					}
					case 15:
						if (this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)1721892877;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4F5;
					case 16:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)2112880652;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63E;
					case 17:
						goto IL_4D1;
					case 18:
						return;
					case 19:
					{
						int count = this.StdCollection.Count;
						int num3 = 1;
						num = (short)2009595907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						num = (short)421658649;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1427308559;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						if (fixtureDifferentialThruStandard2 == null)
						{
							num = (short)1468989447;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int p1positive2 = pnaTestPorts[0];
						int p2positive = pnaTestPorts[1];
						int p1negative2 = pnaTestPorts[2];
						int p2negative = pnaTestPorts[3];
						base.MeasureThruStandard(pnaSession_0, p1positive2, p2positive, p1negative2, p2negative, fixtureDifferentialThruStandard2);
						fixtureDifferentialThruStandard2.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard2.Freq, fixtureDifferentialThruStandard2.Sdd21);
						num = (short)58916869;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)337969158;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63E;
					case 25:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)791347219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_645;
					default:
						goto IL_4D1;
					}
					num = (short)1293746192;
					num2 = (int)((IntPtr)num);
					continue;
					IL_46F:
					num = (short)869335044;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4D1:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1794768917;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_4F5:
					num = (short)383778825;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_63E:
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
				IL_645:
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000A384 File Offset: 0x00008584
		public FixtureDifferentialReflectStandard GetStdAShort()
		{
			while (!this.StdCollection.Contains(FixtureNames.FixtureA, StandardTypes.StdShort))
			{
				short num = (short)1491140608;
				num = (short)1926179225;
				short num2 = num;
				num = (short)1768171929;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				num = (short)1097465857;
				if (num == 0)
				{
				}
				num = (short)2121728000;
				if (num == 0)
				{
				}
				return null;
			}
			return this.StdCollection.Find(FixtureNames.FixtureA, StandardTypes.StdShort) as FixtureDifferentialReflectStandard;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000A414 File Offset: 0x00008614
		public override void MeasureStdAShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)977874529;
			short num2 = num;
			num = (short)1139486305;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2038562816;
				if (num == 0)
				{
				}
				num = (short)1058603009;
				if (num == 0)
				{
				}
				num = (short)824442880;
				int p1positive = pnaTestPorts[0];
				int p1negative = pnaTestPorts[1];
				FixtureDifferentialReflectStandard stdAShort = this.GetStdAShort();
				base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, stdAShort);
				stdAShort.Length = base.CalcFixtureLengthUsingShort(stdAShort.Freq, stdAShort.Sdd11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000A4B4 File Offset: 0x000086B4
		public override FixtureStandardCollection StdCollection
		{
			get
			{
				short num = (short)839974913;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_B2;
					case 2:
						this.fixtureStandardCollection_0 = new FixtureStandardCollection(this.theAFR);
						num = (short)1917386752;
						num = (short)1677328384;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.fixtureStandardCollection_0 != null)
					{
						goto IL_C3;
					}
					num = (short)1410533661;
					short num3 = num;
					num = (short)198248733;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C3;
					default:
						num = (short)1083703296;
						if (num == 0)
						{
						}
						num = (short)1199439874;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_B2:
				num = (short)399310849;
				if (num == 0)
				{
				}
				IL_C3:
				return this.fixtureStandardCollection_0;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000A58C File Offset: 0x0000878C
		public override void UseStds(Tuple<FixtureNames, StandardTypes>[] stds)
		{
			short num = (short)1458307072;
			switch (num)
			{
			default:
			{
				num = (short)2119761931;
				int num2 = (int)((IntPtr)num);
				List<FixtureDifferentialThruStandard>.Enumerator enumerator;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 13:
						num = (short)217776140;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						FixtureNames item;
						StandardTypes item2;
						if (this.StdCollection.Contains(item, item2))
						{
							num = (short)983236613;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = new FixtureDifferentialThruStandard(item, item2);
						num = (short)1702625287;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						this.StdCollection.Clear();
						List<FixtureDifferentialThruStandard> list;
						enumerator = list.GetEnumerator();
						num = (short)1273233418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					case 16:
						num = (short)2136801294;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						FixtureNames item3;
						StandardTypes item4;
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = this.StdCollection.Find(item3, item4) as FixtureDifferentialReflectStandard;
						num = (short)402128905;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						FixtureNames item;
						StandardTypes item2;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdCollection.Find(item, item2) as FixtureDifferentialThruStandard;
						num = (short)1121779730;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						FixtureNames item3;
						StandardTypes item4;
						if (this.StdCollection.Contains(item3, item4))
						{
							num = (short)683474948;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = new FixtureDifferentialReflectStandard(item3, item4);
						num = (short)1801256968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 18:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
						fixtureDifferentialThruStandard.SetUse(true);
						List<FixtureDifferentialThruStandard> list;
						list.Add(fixtureDifferentialThruStandard);
						int num3;
						num3++;
						num = (short)1241448461;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 9:
					{
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard;
						fixtureDifferentialReflectStandard.SetUse(true);
						List<FixtureDifferentialReflectStandard> list2;
						list2.Add(fixtureDifferentialReflectStandard);
						int num3;
						num3++;
						num = (short)1730281475;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_34E;
					case 12:
					{
						int num3;
						Tuple<FixtureNames, StandardTypes>[] array;
						if (num3 >= array.Length)
						{
							num = (short)929038338;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<FixtureNames, StandardTypes> tuple = array[num3];
						FixtureNames item = tuple.Item1;
						StandardTypes item2 = tuple.Item2;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = null;
						num = (short)364707841;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						int num3;
						Tuple<FixtureNames, StandardTypes>[] array;
						if (num3 >= array.Length)
						{
							num = (short)422903825;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<FixtureNames, StandardTypes> tuple2 = array[num3];
						FixtureNames item3 = tuple2.Item1;
						StandardTypes item4 = tuple2.Item2;
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = null;
						num = (short)733675520;
						num = (short)908460038;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						List<FixtureDifferentialThruStandard> list = new List<FixtureDifferentialThruStandard>(stds.Length);
						Tuple<FixtureNames, StandardTypes>[] array = stds;
						int num3 = 0;
						num = (short)1211498496;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						this.StdCollection.Clear();
						List<FixtureDifferentialReflectStandard> list2;
						List<FixtureDifferentialReflectStandard>.Enumerator enumerator2 = list2.GetEnumerator();
						num = (short)1172504595;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						goto IL_45E;
					}
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)1094582287;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						List<FixtureDifferentialReflectStandard> list2 = new List<FixtureDifferentialReflectStandard>(stds.Length);
						Tuple<FixtureNames, StandardTypes>[] array = stds;
						int num3 = 0;
						num = (short)1871052816;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_34E:
				num = (short)625868801;
				if (num == 0)
				{
				}
				try
				{
					num = (short)2135228417;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_44D;
						case 1:
						{
							num = (short)1415399237;
							short num4 = num;
							num = (short)1168000837;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)171638784;
								if (num != 0)
								{
								}
								break;
							}
							break;
						}
						case 2:
							num = (short)565903360;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1209860098;
								num2 = (int)((IntPtr)num);
								continue;
							}
							FixtureDifferentialThruStandard fixtureStandard_ = enumerator.Current;
							this.StdCollection.Add(fixtureStandard_);
							num = (short)1198981123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						num = (short)473890820;
						num2 = (int)((IntPtr)num);
					}
					IL_44D:;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				return;
				IL_45E:
				try
				{
					num = (short)1981349889;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_4FD;
						case 2:
							num = (short)48431104;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						{
							List<FixtureDifferentialReflectStandard>.Enumerator enumerator2;
							if (!enumerator2.MoveNext())
							{
								num = (short)1155792898;
								num2 = (int)((IntPtr)num);
								continue;
							}
							FixtureDifferentialReflectStandard fixtureStandard_2 = enumerator2.Current;
							this.StdCollection.Add(fixtureStandard_2);
							num = (short)1381498883;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						num = (short)1313144836;
						num2 = (int)((IntPtr)num);
					}
					IL_4FD:;
				}
				finally
				{
					List<FixtureDifferentialReflectStandard>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		public override void LoadStd(FixtureNames fixName, StandardTypes stdType, string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)2046492681;
			int num2 = (int)((IntPtr)num);
			FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!stdType.IsReflection())
					{
						num = (short)1621295110;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureDifferentialReflectStandard = (this.StdCollection.Find(fixName, stdType) as FixtureDifferentialReflectStandard);
					num = (short)1170276355;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					num = (short)373293057;
					if (num == 0)
					{
					}
					num = (short)2123694088;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					fixtureDifferentialReflectStandard.Length = base.CalcFixtureLengthUsingOpen(fixtureDifferentialReflectStandard.Freq, fixtureDifferentialReflectStandard.Sdd11);
					num = (short)497745930;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (fixtureDifferentialReflectStandard == null)
					{
						num = (short)1670447109;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)446889991;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
					goto IL_23D;
				case 6:
					goto IL_248;
				case 7:
					if (!base.LoadReflectStandard(filePath, fixtureDifferentialReflectStandard, funcRemapPorts))
					{
						num = (short)722796548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)835387392;
					num = (short)1445593100;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)168165387;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C3;
				case 10:
				case 13:
					goto IL_260;
				case 11:
					goto IL_254;
				case 12:
					if (stdType == StandardTypes.StdOpen)
					{
						num = (short)1672282114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureDifferentialReflectStandard.Length = base.CalcLengthUsingReflect(fixtureDifferentialReflectStandard.Freq, fixtureDifferentialReflectStandard.Sdd11);
					num = (short)949485581;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1814127112;
					short num3 = num;
					num = (short)1813733896;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1636892672;
						if (num == 0)
						{
						}
						num = (short)1151598593;
						num2 = (int)((IntPtr)num);
						continue;
					}
				}
				IL_C3:
				num = (short)1212743680;
				num2 = (int)((IntPtr)num);
			}
			IL_23D:
			throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
			IL_248:
			throw new Exception("Method LoadStd() only support OPEN/SHORT standards.");
			IL_254:
			this.method_24(fixName, stdType, filePath, funcRemapPorts);
			return;
			IL_260:
			this.method_22(fixtureDifferentialReflectStandard);
			Console.Write(stdType.ToString());
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000AD50 File Offset: 0x00008F50
		private void method_22(FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0)
		{
			short num = (short)883556352;
			switch (num)
			{
			default:
			{
				num = (short)331153432;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureNames fixtureNames;
					bool flag;
					StandardTypes standardType;
					FixtureNames fixtureName;
					int num4;
					FixtureNames[] allMeasuringFixturesNames;
					switch (num2)
					{
					case 0:
						goto IL_428;
					case 1:
						goto IL_129;
					case 2:
						flag = fixtureNames.IsOnLeftSide();
						goto IL_36A;
					case 3:
						flag = false;
						goto IL_36A;
					case 4:
						if (this.theAFR.CorrectMatch)
						{
							num = (short)626065423;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 5:
						num = (short)1082130434;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						FixtureNames fixtureNames2;
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = this.StdCollection.Find(fixtureNames2, standardType) as FixtureDifferentialReflectStandard;
						num = (short)1426718728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						return;
					case 8:
					{
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard;
						if (fixtureDifferentialReflectStandard == null)
						{
							num = (short)940179456;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_23(fixtureDifferentialReflectStandard_0, fixtureDifferentialReflectStandard);
						num = (short)1013710878;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						FixtureNames fixtureNames2;
						if (fixtureNames2 != fixtureName)
						{
							num = (short)1180827654;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
						num = (short)606994443;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)2124349461;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8D;
					case 12:
					{
						num = (short)2001709915;
						short num3 = num;
						num = (short)1067756379;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_14C;
						default:
							num = (short)908328960;
							if (num == 0)
							{
							}
							num = (short)1669791763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 13:
					{
						if (num4 >= allMeasuringFixturesNames.Length)
						{
							num = (short)1880031239;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames2 = allMeasuringFixturesNames[num4];
						num = (short)1105854473;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
					{
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard2;
						if (fixtureDifferentialReflectStandard2 == null)
						{
							num = (short)1683226641;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_23(fixtureDifferentialReflectStandard_0, fixtureDifferentialReflectStandard2);
						num = (short)1560805377;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						num = (short)1915420704;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						return;
					case 17:
						goto IL_434;
					case 18:
					{
						FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard2 = this.StdCollection.Find(fixtureNames, standardType) as FixtureDifferentialReflectStandard;
						num = (short)951189518;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (fixtureName.IsOnLeftSide())
						{
							num = (short)2110849029;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2013593603;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (num4 >= allMeasuringFixturesNames.Length)
						{
							num = (short)1672609808;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = allMeasuringFixturesNames[num4];
						num = (short)1473183766;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1707343873;
						if (num == 0)
						{
							goto IL_14C;
						}
						goto IL_14C;
					case 22:
						if (fixtureNames != fixtureName)
						{
							num = (short)786759692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_129;
					case 23:
						return;
					case 24:
						goto IL_D6;
					case 25:
						allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						num4 = 0;
						num = (short)2139553818;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
					case 27:
						num = (short)1551630356;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (!this.theAFR.CorrectMatch)
						{
							num = (short)164364298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8D;
					case 29:
					case 31:
						num = (short)670957581;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						break;
					case 32:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)1830420505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					default:
						goto IL_D6;
					}
					num4++;
					num = (short)651690015;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8D:
					num = (short)882311168;
					num = (short)1190264836;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D6:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1605632023;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureName = fixtureDifferentialReflectStandard_0.FixtureName;
					standardType = fixtureDifferentialReflectStandard_0.StandardType;
					num = (short)1717043228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_129:
					num4++;
					num = (short)2015887387;
					num2 = (int)((IntPtr)num);
					continue;
					IL_36A:
					if (flag | (fixtureName.IsOnRightSide() && fixtureNames.IsOnRightSide()))
					{
						num = (short)1485570066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_129;
					IL_14C:
					allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
					num4 = 0;
					num = (short)2038497309;
					num2 = (int)((IntPtr)num);
				}
				IL_428:
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
				IL_434:
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
			}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000B1A0 File Offset: 0x000093A0
		private void method_23(FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0, FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_1)
		{
			short num = (short)351306628;
			short num2 = num;
			num = (short)1463976836;
			switch (num2 == num)
			{
			default:
				num = (short)451805184;
				if (num == 0)
				{
				}
				num = (short)1038811137;
				if (num == 0)
				{
				}
				num = (short)1085603840;
				fixtureDifferentialReflectStandard_1.Freq = fixtureDifferentialReflectStandard_0.Freq;
				fixtureDifferentialReflectStandard_1.Sdd11 = fixtureDifferentialReflectStandard_0.Sdd11;
				fixtureDifferentialReflectStandard_1.Scc11 = fixtureDifferentialReflectStandard_0.Scc11;
				fixtureDifferentialReflectStandard_1.S11 = fixtureDifferentialReflectStandard_0.S11;
				fixtureDifferentialReflectStandard_1.S12 = fixtureDifferentialReflectStandard_0.S12;
				fixtureDifferentialReflectStandard_1.S21 = fixtureDifferentialReflectStandard_0.S21;
				fixtureDifferentialReflectStandard_1.S22 = fixtureDifferentialReflectStandard_0.S22;
				fixtureDifferentialReflectStandard_1.DataState = fixtureDifferentialReflectStandard_0.DataState;
				fixtureDifferentialReflectStandard_1.SetLoadedSystemZ0(fixtureDifferentialReflectStandard_0.GetLoadedSystemZ0());
				fixtureDifferentialReflectStandard_1.LoadedFilePath = fixtureDifferentialReflectStandard_0.LoadedFilePath;
				fixtureDifferentialReflectStandard_1.Length = fixtureDifferentialReflectStandard_0.Length;
				return;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000B290 File Offset: 0x00009490
		private void method_24(FixtureNames fixtureNames_0, StandardTypes standardTypes_0, string string_3, Action<RemapPortsArgs> action_0)
		{
			short num;
			for (;;)
			{
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdCollection.Find(fixtureNames_0, standardTypes_0) as FixtureDifferentialThruStandard;
				num = (short)936640521;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						FixtureNames fixName = fixtureNames_0 + 1;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2 = this.StdCollection.Find(fixName, StandardTypes.Std2xThru) as FixtureDifferentialThruStandard;
						num = (short)1459093514;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return;
					case 2:
						goto IL_39B;
					case 3:
					{
						num = (short)1866006528;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						this.method_25(fixtureDifferentialThruStandard2);
						num = (short)326959110;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						this.method_25(fixtureDifferentialThruStandard);
						num = (short)1109196811;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)2054750208;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					case 6:
						goto IL_29;
					case 7:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)237633540;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C6;
					case 8:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						fixtureDifferentialThruStandard2.Freq = fixtureDifferentialThruStandard.Freq;
						fixtureDifferentialThruStandard2.Sdd11 = fixtureDifferentialThruStandard.Sdd11;
						fixtureDifferentialThruStandard2.Sdd12 = fixtureDifferentialThruStandard.Sdd12;
						fixtureDifferentialThruStandard2.Sdd21 = fixtureDifferentialThruStandard.Sdd21;
						fixtureDifferentialThruStandard2.Sdd22 = fixtureDifferentialThruStandard.Sdd22;
						fixtureDifferentialThruStandard2.Scc11 = fixtureDifferentialThruStandard.Scc11;
						fixtureDifferentialThruStandard2.Scc12 = fixtureDifferentialThruStandard.Scc12;
						fixtureDifferentialThruStandard2.Scc21 = fixtureDifferentialThruStandard.Scc21;
						fixtureDifferentialThruStandard2.Scc22 = fixtureDifferentialThruStandard.Scc22;
						fixtureDifferentialThruStandard2.S11 = fixtureDifferentialThruStandard.S11;
						fixtureDifferentialThruStandard2.S12 = fixtureDifferentialThruStandard.S12;
						fixtureDifferentialThruStandard2.S13 = fixtureDifferentialThruStandard.S13;
						fixtureDifferentialThruStandard2.S14 = fixtureDifferentialThruStandard.S14;
						fixtureDifferentialThruStandard2.S21 = fixtureDifferentialThruStandard.S21;
						fixtureDifferentialThruStandard2.S22 = fixtureDifferentialThruStandard.S22;
						fixtureDifferentialThruStandard2.S23 = fixtureDifferentialThruStandard.S23;
						fixtureDifferentialThruStandard2.S24 = fixtureDifferentialThruStandard.S24;
						fixtureDifferentialThruStandard2.S31 = fixtureDifferentialThruStandard.S31;
						fixtureDifferentialThruStandard2.S32 = fixtureDifferentialThruStandard.S32;
						fixtureDifferentialThruStandard2.S33 = fixtureDifferentialThruStandard.S33;
						fixtureDifferentialThruStandard2.S34 = fixtureDifferentialThruStandard.S34;
						fixtureDifferentialThruStandard2.S41 = fixtureDifferentialThruStandard.S41;
						fixtureDifferentialThruStandard2.S42 = fixtureDifferentialThruStandard.S42;
						fixtureDifferentialThruStandard2.S43 = fixtureDifferentialThruStandard.S43;
						fixtureDifferentialThruStandard2.S44 = fixtureDifferentialThruStandard.S44;
						fixtureDifferentialThruStandard2.DataState = fixtureDifferentialThruStandard.DataState;
						fixtureDifferentialThruStandard2.SetLoadedSystemZ0(fixtureDifferentialThruStandard.GetLoadedSystemZ0());
						fixtureDifferentialThruStandard2.LoadedFilePath = fixtureDifferentialThruStandard.LoadedFilePath;
						fixtureDifferentialThruStandard2.Length = fixtureDifferentialThruStandard.Length;
						num = (short)648871949;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)649789441;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1695940620;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
						if (fixtureDifferentialThruStandard2 != null)
						{
							goto IL_5F;
						}
						goto IL_29;
					}
					case 11:
						goto IL_C6;
					case 12:
						if (!base.LoadThruStandard(string_3, fixtureDifferentialThruStandard, action_0, true))
						{
							num = (short)625803266;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
						num = (short)1209860103;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)2026438659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					}
					break;
					IL_5F:
					num = (short)512819208;
					num2 = (int)((IntPtr)num);
					continue;
					IL_29:
					num = (short)1545111933;
					short num3 = num;
					num = (short)899516797;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_5F;
					}
					goto Block_2;
					IL_C6:
					num = (short)1013776389;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			goto IL_3AD;
			IL_39B:
			num = (short)1214447617;
			if (num == 0)
			{
			}
			return;
			IL_3AD:
			num = (short)1716453376;
			if (num == 0)
			{
			}
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000B664 File Offset: 0x00009864
		private void method_25(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0)
		{
			short num = (short)410648576;
			switch (num)
			{
			default:
			{
				num = (short)1466040327;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					FixtureNames fixtureNames;
					FixtureNames fixtureName;
					int num3;
					switch (num2)
					{
					case 0:
						break;
					case 1:
						flag = false;
						goto IL_DE;
					case 2:
					{
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)858456068;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_26(fixtureDifferentialThruStandard_0, fixtureDifferentialThruStandard);
						num = (short)1844969472;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (fixtureNames != fixtureName)
						{
							num = (short)187432965;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						goto IL_221;
					case 5:
						num = (short)689176591;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)890961932;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_12A;
					case 8:
					{
						StandardTypes standardType;
						FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdCollection.Find(fixtureNames, standardType) as FixtureDifferentialThruStandard;
						num = (short)760807426;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						return;
					case 10:
					case 13:
						num = (short)1901658126;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_233;
					case 12:
						flag = fixtureNames.IsOnLeftSide();
						goto IL_DE;
					case 14:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)109379593;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = allMeasuringFixturesNames[num3];
						num = (short)207749123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						num = (short)133090904;
						short num4 = num;
						num = (short)336252504;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)44367872;
							if (num == 0)
							{
							}
							if (fixtureName.IsOnLeftSide())
							{
								num = (short)1767964678;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1919352833;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_12A;
					}
					IL_84:
					num3++;
					num = (short)1194983434;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DE:
					if (flag | (fixtureName.IsOnRightSide() && fixtureNames.IsOnRightSide()))
					{
						num = (short)1952645128;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_84;
					IL_12A:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)600309771;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						fixtureName = fixtureDifferentialThruStandard_0.FixtureName;
						StandardTypes standardType = fixtureDifferentialThruStandard_0.StandardType;
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						num3 = 0;
						num = (short)889061389;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_221:
				num = (short)396034048;
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
				IL_233:
				num = (short)788529153;
				if (num == 0)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000B8B0 File Offset: 0x00009AB0
		private void method_26(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, FixtureDifferentialThruStandard fixtureDifferentialThruStandard_1)
		{
			short num = (short)1578706303;
			short num2 = num;
			num = (short)1021519231;
			switch (num2 == num)
			{
			default:
				num = (short)831389697;
				if (num == 0)
				{
				}
				num = (short)1705312256;
				if (num == 0)
				{
				}
				num = (short)1005191168;
				fixtureDifferentialThruStandard_1.Freq = fixtureDifferentialThruStandard_0.Freq;
				fixtureDifferentialThruStandard_1.Sdd11 = fixtureDifferentialThruStandard_0.Sdd11;
				fixtureDifferentialThruStandard_1.Sdd12 = fixtureDifferentialThruStandard_0.Sdd12;
				fixtureDifferentialThruStandard_1.Sdd21 = fixtureDifferentialThruStandard_0.Sdd21;
				fixtureDifferentialThruStandard_1.Sdd22 = fixtureDifferentialThruStandard_0.Sdd22;
				fixtureDifferentialThruStandard_1.Scc11 = fixtureDifferentialThruStandard_0.Scc11;
				fixtureDifferentialThruStandard_1.Scc12 = fixtureDifferentialThruStandard_0.Scc12;
				fixtureDifferentialThruStandard_1.Scc21 = fixtureDifferentialThruStandard_0.Scc21;
				fixtureDifferentialThruStandard_1.Scc22 = fixtureDifferentialThruStandard_0.Scc22;
				fixtureDifferentialThruStandard_1.S11 = fixtureDifferentialThruStandard_0.S11;
				fixtureDifferentialThruStandard_1.S12 = fixtureDifferentialThruStandard_0.S12;
				fixtureDifferentialThruStandard_1.S13 = fixtureDifferentialThruStandard_0.S13;
				fixtureDifferentialThruStandard_1.S14 = fixtureDifferentialThruStandard_0.S14;
				fixtureDifferentialThruStandard_1.S21 = fixtureDifferentialThruStandard_0.S21;
				fixtureDifferentialThruStandard_1.S22 = fixtureDifferentialThruStandard_0.S22;
				fixtureDifferentialThruStandard_1.S23 = fixtureDifferentialThruStandard_0.S23;
				fixtureDifferentialThruStandard_1.S24 = fixtureDifferentialThruStandard_0.S24;
				fixtureDifferentialThruStandard_1.S31 = fixtureDifferentialThruStandard_0.S31;
				fixtureDifferentialThruStandard_1.S32 = fixtureDifferentialThruStandard_0.S32;
				fixtureDifferentialThruStandard_1.S33 = fixtureDifferentialThruStandard_0.S33;
				fixtureDifferentialThruStandard_1.S34 = fixtureDifferentialThruStandard_0.S34;
				fixtureDifferentialThruStandard_1.S41 = fixtureDifferentialThruStandard_0.S41;
				fixtureDifferentialThruStandard_1.S42 = fixtureDifferentialThruStandard_0.S42;
				fixtureDifferentialThruStandard_1.S43 = fixtureDifferentialThruStandard_0.S43;
				fixtureDifferentialThruStandard_1.S44 = fixtureDifferentialThruStandard_0.S44;
				fixtureDifferentialThruStandard_1.DataState = fixtureDifferentialThruStandard_0.DataState;
				fixtureDifferentialThruStandard_1.SetLoadedSystemZ0(fixtureDifferentialThruStandard_0.GetLoadedSystemZ0());
				fixtureDifferentialThruStandard_1.LoadedFilePath = fixtureDifferentialThruStandard_0.LoadedFilePath;
				fixtureDifferentialThruStandard_1.Length = fixtureDifferentialThruStandard_0.Length;
				return;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000BA78 File Offset: 0x00009C78
		public override FixtureStandard StdFixturedDut
		{
			get
			{
				short num = (short)40239105;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_AE;
					case 2:
						this._stdFixturedDut = new FixtureDifferentialThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
						num = (short)1464729600;
						num = (short)305725440;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this._stdFixturedDut != null)
					{
						goto IL_BF;
					}
					num = (short)1236963222;
					short num3 = num;
					num = (short)2069139350;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_BF;
					default:
						num = (short)1597898752;
						if (num == 0)
						{
						}
						num = (short)1991966722;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_AE:
				num = (short)1564278785;
				if (num == 0)
				{
				}
				IL_BF:
				return this._stdFixturedDut;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000BB4C File Offset: 0x00009D4C
		public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			short num;
			for (;;)
			{
				fixtureDifferentialThruStandard = (this.StdFixturedDut as FixtureDifferentialThruStandard);
				if (base.LoadThruStandard(filePath, fixtureDifferentialThruStandard, funcRemapPorts, false))
				{
					num = (short)1329987584;
					num = (short)759651480;
					short num2 = num;
					num = (short)937647256;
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
			num = (short)1740374017;
			if (num == 0)
			{
			}
			num = (short)1429012480;
			if (num == 0)
			{
			}
			fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000BBF0 File Offset: 0x00009DF0
		public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)2063257021;
			short num2 = num;
			num = (short)1175702973;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1122631681;
				if (num == 0)
				{
				}
				num = (short)2013265920;
				if (num == 0)
				{
				}
				num = (short)451805184;
				int p1positive = pnaTestPorts[0];
				int p2positive = pnaTestPorts[1];
				int p1negative = pnaTestPorts[2];
				int p2negative = pnaTestPorts[3];
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdFixturedDut as FixtureDifferentialThruStandard;
				base.MeasureThruStandard(pnaSession_0, p1positive, p2positive, p1negative, p2negative, fixtureDifferentialThruStandard);
				fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000BCA4 File Offset: 0x00009EA4
		public override FixtureStandard[] GetStds(FixtureStandardDataOption status)
		{
			short num = (short)1724383232;
			switch (num)
			{
			}
			List<FixtureStandard> list;
			for (;;)
			{
				list = new List<FixtureStandard>();
				num = (short)460914706;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					bool flag3;
					switch (num2)
					{
					case 0:
					case 36:
					case 38:
						goto IL_17D;
					case 1:
						num = (short)1108672525;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 6:
					case 8:
					case 12:
						num = (short)652148771;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							bool flag = this._stdFixturedDut.IsLoaded;
							num = (short)1825964047;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							bool flag = this._stdFixturedDut.IsMeasured;
							num = (short)1004273698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							bool flag = this._stdFixturedDut.IsLoadedOrMeasured;
							num = (short)164954126;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1418657793;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						num = (short)452788260;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					case 17:
					case 19:
					case 39:
						num = (short)2013528111;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (num3 >= this.fixtureStandardCollection_0.Count)
						{
							num = (short)281739308;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.fixtureStandardCollection_0[num3];
						bool flag2 = false;
						num = (short)1378287643;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					case 26:
						num = (short)1875902471;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1453719560;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						FixtureStandard fixtureStandard;
						list.Add(fixtureStandard);
						num = (short)513277981;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					case 14:
					case 15:
					case 34:
						num = (short)1436745760;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						list.Add(this._stdFixturedDut);
						num = (short)1082785822;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (this._std2XThru != null)
						{
							num = (short)1417805865;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_194;
					case 20:
						flag3 = false;
						num = (short)1529741312;
						num = (short)406913045;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
							goto IL_3E0;
						case FixtureStandardDataOption.Measured:
							flag3 = this._stdSecond2XThru.IsMeasured;
							num = (short)51380263;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.LoadedOrMeasured:
							flag3 = this._stdSecond2XThru.IsLoadedOrMeasured;
							num = (short)690946065;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1876164631;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 22:
					{
						bool flag = false;
						num = (short)1207762947;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						num = (short)253952005;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						num = (short)1452038601;
						short num4 = num;
						num = (short)802380233;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3E0;
						default:
							num = (short)950927360;
							if (num != 0)
							{
								goto IL_17D;
							}
							goto IL_17D;
						}
						break;
					}
					case 25:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							bool flag4 = this._std2XThru.IsLoaded;
							num = (short)849805314;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							bool flag4 = this._std2XThru.IsMeasured;
							num = (short)1513553932;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							bool flag4 = this._std2XThru.IsLoadedOrMeasured;
							num = (short)1228800006;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)797114378;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 27:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsLoaded;
							num = (short)26869760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsMeasured;
							num = (short)1571487782;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsLoadedOrMeasured;
							num = (short)1416953880;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1220149252;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 28:
						if (this.fixtureStandardCollection_0 != null)
						{
							num = (short)470548526;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_744;
					case 29:
						goto IL_3C;
					case 30:
						goto IL_10E;
					case 31:
						list.Add(this._std2XThru);
						num = (short)756154405;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
					{
						bool flag;
						if (flag)
						{
							num = (short)758186000;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10E;
					}
					case 33:
						if (this._stdSecond2XThru != null)
						{
							num = (short)300220436;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A7;
					case 35:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)1114636319;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_194;
					}
					case 37:
						goto IL_194;
					case 40:
						if (this.fixtureStandardCollection_0.Count > 0)
						{
							num = (short)1067319341;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_744;
					case 41:
					{
						bool flag4 = false;
						num = (short)461307929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 42:
						goto IL_A7;
					case 43:
						if (this._stdFixturedDut != null)
						{
							num = (short)64618518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10E;
					case 44:
						goto IL_744;
					case 45:
						num3 = 0;
						num = (short)855310345;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
						num = (short)1248329768;
						num2 = (int)((IntPtr)num);
						continue;
					case 47:
						num = (short)1140588545;
						if (num == 0)
						{
						}
						if (flag3)
						{
							num = (short)1860370480;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A7;
					case 48:
						list.Add(this._stdSecond2XThru);
						num = (short)979173418;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)940441611;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					}
					}
					break;
					IL_3C:
					num3++;
					num = (short)1178009626;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A7:
					num = (short)1810825259;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10E:
					num = (short)914948124;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17D:
					num = (short)1347485745;
					num2 = (int)((IntPtr)num);
					continue;
					IL_194:
					num = (short)2060779553;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E0:
					flag3 = this._stdSecond2XThru.IsLoaded;
					num = (short)242090003;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_744:
			return list.ToArray();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000C3FC File Offset: 0x0000A5FC
		public override string[] Get_Warnings_Of_Stds()
		{
			short num = (short)1174667264;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				string[] warnings_Of_Stds = base.Get_Warnings_Of_Stds();
				int num2 = 0;
				num = (short)1975451652;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					string item3;
					int num5;
					double[] freq2;
					switch (num3)
					{
					case 0:
					{
						if (num2 >= warnings_Of_Stds.Length)
						{
							num = (short)1865547795;
							num3 = (int)((IntPtr)num);
							continue;
						}
						string item = warnings_Of_Stds[num2];
						list.Add(item);
						num2++;
						num = (short)336199704;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_261;
					case 2:
					case 17:
					{
						string item2;
						list.Add(item2);
						num = (short)799539207;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_13E;
					case 4:
					case 24:
						num = (short)1681326080;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						string item2 = string.Empty;
						num = (short)712769544;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 13:
					{
						num = (short)321953120;
						short num4 = num;
						num = (short)1092918624;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_261;
						default:
							num = (short)1391919104;
							if (num == 0)
							{
							}
							list.Add(item3);
							num = (short)1860239363;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						goto IL_447;
					case 8:
					{
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)744292352;
							num = (short)1338966030;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double[] freq;
						string item2 = string.Format("The second Thru SDD11 has more loss than SDD21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq[num5]);
						num = (short)1413021713;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (num5 < freq2.Length)
						{
							num = (short)231931920;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13E;
					case 10:
						if (num5 >= 0)
						{
							num = (short)1930231823;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13E;
					case 11:
					{
						double[] freq;
						if (num5 < freq.Length)
						{
							num = (short)1602158597;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_447;
					}
					case 12:
						num = (short)1816920073;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						double[] freq;
						string item2 = string.Format("The Second 2X Thru SDD11 has more loss than SDD21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq[num5]);
						num = (short)344522754;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						num = (short)178061313;
						if (num == 0)
						{
						}
						freq2 = this._std2XThru.Freq;
						num = (short)1523712018;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
						item3 = string.Empty;
						num = (short)1287585813;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						if (num5 > 0)
						{
							num = (short)1431633932;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13E;
					case 19:
						num5 = this.Get_Index_Where_MagSDD11_MoreLossyThan_MagSDD21(this._std2XThru);
						num = (short)363528202;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)161218571;
						num3 = (int)((IntPtr)num);
						continue;
					case 21:
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)198246401;
							num3 = (int)((IntPtr)num);
							continue;
						}
						item3 = string.Format("The Thru SDD11 has more loss than SDD21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq2[num5]);
						num = (short)2098724877;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						double[] freq = this._stdSecond2XThru.Freq;
						num = (short)698023961;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						if (num5 >= 0)
						{
							num = (short)1828782102;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_447;
					case 25:
						if (num5 > 0)
						{
							num = (short)1140326420;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_447;
					}
					break;
					IL_13E:
					num5 = this.Get_Index_Where_MagSDD11_MoreLossyThan_MagSDD21(this._stdSecond2XThru);
					num = (short)1304231959;
					num3 = (int)((IntPtr)num);
					continue;
					IL_261:
					item3 = string.Format("The 2X Thru SDD11 has more loss than SDD21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq2[num5]);
					num = (short)2022309894;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_447:
			return list.ToArray();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000C858 File Offset: 0x0000AA58
		protected int Get_Index_Where_MagSDD11_MoreLossyThan_MagSDD21(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0)
		{
			short num = (short)1548091394;
			int num2 = (int)((IntPtr)num);
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_185;
				case 1:
				case 6:
					num = (short)1103429640;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_141;
				case 3:
					num = (short)1427439621;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return -1;
				case 5:
					if (fixtureDifferentialThruStandard_0.IsLoadedOrMeasured)
					{
						num = (short)1762918407;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return -1;
				case 7:
				{
					double[] array = cp.f(fixtureDifferentialThruStandard_0.Sdd11);
					double[] array2 = cp.f(fixtureDifferentialThruStandard_0.Sdd21);
					num3 = 0;
					num = (short)1520041985;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
				{
					double[] array;
					if (num3 < array.Length)
					{
						num = (short)163708937;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 9:
				{
					double[] array;
					double[] array2;
					if (array[num3] > array2[num3])
					{
						num = (short)1081475072;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)1054678920;
					short num4 = num;
					num = (short)1249517448;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)2086600704;
						if (num == 0)
						{
						}
						num = (short)1019019265;
						if (num == 0)
						{
						}
						num = (short)2084569094;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_141;
				}
				num = (short)1383989252;
				num2 = (int)((IntPtr)num);
				continue;
				IL_141:
				if (fixtureDifferentialThruStandard_0 == null)
				{
					return -1;
				}
				num = (short)580583427;
				num2 = (int)((IntPtr)num);
			}
			IL_185:
			num = (short)1712717824;
			return num3;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		public DifferentialFixtureDataCollection ExtractedFixturesData
		{
			get
			{
				short num = (short)314769408;
				num = (short)1419837440;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_C3;
					case 2:
						this._extractedFixturesData = new DifferentialFixtureDataCollection(this.theAFR);
						num = (short)571801601;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this._extractedFixturesData != null)
					{
						break;
					}
					num = (short)1464612976;
					short num3 = num;
					num = (short)1501706352;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C3;
					default:
						num = (short)446365697;
						if (num == 0)
						{
						}
						num = (short)1454571520;
						if (num == 0)
						{
						}
						num = (short)1826553858;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_C3:
				return this._extractedFixturesData;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		protected override void ResetExtractedFixturesData()
		{
			short num = (short)474268902;
			short num2 = num;
			num = (short)1553712358;
			switch (num2 == num)
			{
			default:
				num = (short)1597898753;
				if (num == 0)
				{
				}
				num = (short)284426240;
				if (num == 0)
				{
				}
				num = (short)388300800;
				this.ExtractedFixturesData.Reset(this.theAFR.GetAllMeasuringFixturesNames());
				return;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000CB50 File Offset: 0x0000AD50
		private DifferentialFixtureData FixtureAData
		{
			get
			{
				short num = (short)1828320888;
				short num2 = num;
				num = (short)1194784376;
				switch (num2 == num)
				{
				default:
					num = (short)1040842753;
					if (num == 0)
					{
					}
					num = (short)1548746752;
					if (num == 0)
					{
					}
					num = (short)2030305280;
					return this.ExtractedFixturesData[FixtureNames.FixtureA];
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000CC3C File Offset: 0x0000AE3C
		public Complex[] Sdd11A
		{
			get
			{
				short num = (short)152627763;
				short num2 = num;
				num = (short)1434970675;
				switch (num2 == num)
				{
				default:
					num = (short)2113142784;
					if (num == 0)
					{
					}
					num = (short)529727489;
					if (num == 0)
					{
					}
					num = (short)1982398464;
					return this.FixtureAData.Sdd11;
				}
			}
			protected set
			{
				short num = (short)87966670;
				short num2 = num;
				num = (short)668287950;
				switch (num2 == num)
				{
				default:
					num = (short)275316737;
					if (num == 0)
					{
					}
					num = (short)1345126400;
					if (num == 0)
					{
					}
					num = (short)605028352;
					this.FixtureAData.Sdd11 = value;
					return;
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000CCB4 File Offset: 0x0000AEB4
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public Complex[] Sdd12A
		{
			get
			{
				short num = (short)2118799013;
				short num2 = num;
				num = (short)1423265445;
				switch (num2 == num)
				{
				default:
					num = (short)685113345;
					if (num == 0)
					{
					}
					num = (short)165347328;
					if (num == 0)
					{
					}
					num = (short)1166671872;
					return this.FixtureAData.Sdd12;
				}
			}
			protected set
			{
				short num = (short)1585090339;
				short num2 = num;
				num = (short)1060343587;
				switch (num2 == num)
				{
				default:
					num = (short)1550647297;
					if (num == 0)
					{
					}
					num = (short)143327232;
					if (num == 0)
					{
					}
					num = (short)550174720;
					this.FixtureAData.Sdd12 = value;
					return;
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000CDA0 File Offset: 0x0000AFA0
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000CE14 File Offset: 0x0000B014
		public Complex[] Sdd21A
		{
			get
			{
				short num = (short)1030400737;
				short num2 = num;
				num = (short)1941416673;
				switch (num2 == num)
				{
				default:
					num = (short)1791098880;
					if (num == 0)
					{
					}
					num = (short)36372481;
					if (num == 0)
					{
					}
					num = (short)887619584;
					return this.FixtureAData.Sdd21;
				}
			}
			protected set
			{
				short num = (short)2027434105;
				short num2 = num;
				num = (short)1383018617;
				switch (num2 == num)
				{
				default:
					num = (short)393216001;
					if (num == 0)
					{
					}
					num = (short)1138032640;
					if (num == 0)
					{
					}
					num = (short)1958412288;
					this.FixtureAData.Sdd21 = value;
					return;
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000CE8C File Offset: 0x0000B08C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x0000CF00 File Offset: 0x0000B100
		public Complex[] Sdd22A
		{
			get
			{
				short num = (short)1413898459;
				short num2 = num;
				num = (short)278814939;
				switch (num2 == num)
				{
				default:
					num = (short)637861889;
					if (num == 0)
					{
					}
					num = (short)126943232;
					if (num == 0)
					{
					}
					num = (short)1797062656;
					return this.FixtureAData.Sdd22;
				}
			}
			protected set
			{
				short num = (short)1983099478;
				short num2 = num;
				num = (short)20492886;
				switch (num2 == num)
				{
				default:
					num = (short)1870725121;
					if (num == 0)
					{
					}
					num = (short)2040135680;
					if (num == 0)
					{
					}
					num = (short)2048786432;
					this.FixtureAData.Sdd22 = value;
					return;
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000CF78 File Offset: 0x0000B178
		// (set) Token: 0x06000049 RID: 73 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		public Complex[] Scc11A
		{
			get
			{
				short num = (short)1829578801;
				short num2 = num;
				num = (short)701376561;
				switch (num2 == num)
				{
				default:
					num = (short)946077697;
					if (num == 0)
					{
					}
					num = (short)314245120;
					if (num == 0)
					{
					}
					num = (short)798556160;
					return this.FixtureAData.Scc11;
				}
			}
			protected set
			{
				short num = (short)345406207;
				short num2 = num;
				num = (short)64256767;
				switch (num2 == num)
				{
				default:
					num = (short)1457389568;
					if (num == 0)
					{
					}
					num = (short)84475905;
					if (num == 0)
					{
					}
					num = (short)344064000;
					this.FixtureAData.Scc11 = value;
					return;
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000D064 File Offset: 0x0000B264
		// (set) Token: 0x0600004B RID: 75 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		public Complex[] Scc12A
		{
			get
			{
				short num = (short)638331478;
				short num2 = num;
				num = (short)527968854;
				switch (num2 == num)
				{
				default:
					num = (short)1552482305;
					if (num == 0)
					{
					}
					num = (short)656736256;
					if (num == 0)
					{
					}
					num = (short)894828544;
					return this.FixtureAData.Scc12;
				}
			}
			protected set
			{
				short num = (short)490072760;
				short num2 = num;
				num = (short)1729161912;
				switch (num2 == num)
				{
				default:
					num = (short)1966669824;
					if (num == 0)
					{
					}
					num = (short)2006777857;
					if (num == 0)
					{
					}
					num = (short)962330624;
					this.FixtureAData.Scc12 = value;
					return;
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000D150 File Offset: 0x0000B350
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
		public Complex[] Scc21A
		{
			get
			{
				short num = (short)1640693761;
				if (num == 0)
				{
				}
				num = (short)1847517898;
				short num2 = num;
				num = (short)901374666;
				switch (num2 == num)
				{
				default:
					num = (short)1932460032;
					if (num == 0)
					{
					}
					num = (short)826212352;
					return this.FixtureAData.Scc21;
				}
			}
			protected set
			{
				short num = (short)754854484;
				short num2 = num;
				num = (short)826550868;
				switch (num2 == num)
				{
				default:
					num = (short)1202520065;
					if (num == 0)
					{
					}
					num = (short)126091264;
					if (num == 0)
					{
					}
					num = (short)1511129088;
					this.FixtureAData.Scc21 = value;
					return;
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000D23C File Offset: 0x0000B43C
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		public Complex[] Scc22A
		{
			get
			{
				short num = (short)1508513151;
				short num2 = num;
				num = (short)1090852223;
				switch (num2 == num)
				{
				default:
					num = (short)1215889409;
					if (num == 0)
					{
					}
					num = (short)1096548352;
					if (num == 0)
					{
					}
					num = (short)1180762112;
					return this.FixtureAData.Scc22;
				}
			}
			protected set
			{
				short num = (short)1197310405;
				short num2 = num;
				num = (short)646742469;
				switch (num2 == num)
				{
				default:
					num = (short)1943011329;
					if (num == 0)
					{
					}
					num = (short)1135411200;
					if (num == 0)
					{
					}
					num = (short)1564016640;
					this.FixtureAData.Scc22 = value;
					return;
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000D328 File Offset: 0x0000B528
		// (set) Token: 0x06000051 RID: 81 RVA: 0x0000D39C File Offset: 0x0000B59C
		public Complex[] SE11A
		{
			get
			{
				short num = (short)306644743;
				short num2 = num;
				num = (short)920782599;
				switch (num2 == num)
				{
				default:
					num = (short)707592193;
					if (num == 0)
					{
					}
					num = (short)1229717504;
					if (num == 0)
					{
					}
					num = (short)1309802496;
					return this.FixtureAData.SE11;
				}
			}
			protected set
			{
				short num = (short)939655169;
				if (num == 0)
				{
				}
				num = (short)2139469822;
				short num2 = num;
				num = (short)904968190;
				switch (num2 == num)
				{
				default:
					num = (short)1796669440;
					if (num == 0)
					{
					}
					num = (short)509542400;
					this.FixtureAData.SE11 = value;
					return;
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000D414 File Offset: 0x0000B614
		// (set) Token: 0x06000053 RID: 83 RVA: 0x0000D488 File Offset: 0x0000B688
		public Complex[] SE12A
		{
			get
			{
				short num = (short)1046151169;
				if (num == 0)
				{
				}
				num = (short)1643981281;
				short num2 = num;
				num = (short)816130529;
				switch (num2 == num)
				{
				default:
					num = (short)426115072;
					if (num == 0)
					{
					}
					num = (short)1531641856;
					return this.FixtureAData.SE12;
				}
			}
			protected set
			{
				short num = (short)81199105;
				if (num == 0)
				{
				}
				num = (short)16948408;
				short num2 = num;
				num = (short)224042168;
				switch (num2 == num)
				{
				default:
					num = (short)2100428800;
					if (num == 0)
					{
					}
					num = (short)1082064896;
					this.FixtureAData.SE12 = value;
					return;
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000D500 File Offset: 0x0000B700
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000D574 File Offset: 0x0000B774
		public Complex[] SE21A
		{
			get
			{
				short num = (short)27690790;
				short num2 = num;
				num = (short)2037352230;
				switch (num2 == num)
				{
				default:
					num = (short)1896742913;
					if (num == 0)
					{
					}
					num = (short)1881735168;
					if (num == 0)
					{
					}
					num = (short)1815674880;
					return this.FixtureAData.SE21;
				}
			}
			protected set
			{
				short num = (short)880284647;
				short num2 = num;
				num = (short)574362599;
				switch (num2 == num)
				{
				default:
					num = (short)1796538368;
					if (num == 0)
					{
					}
					num = (short)332464129;
					if (num == 0)
					{
					}
					num = (short)480509952;
					this.FixtureAData.SE21 = value;
					return;
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000D660 File Offset: 0x0000B860
		public Complex[] SE22A
		{
			get
			{
				short num = (short)1732050945;
				if (num == 0)
				{
				}
				num = (short)1595380684;
				short num2 = num;
				num = (short)1010537420;
				switch (num2 == num)
				{
				default:
					num = (short)1518206976;
					if (num == 0)
					{
					}
					num = (short)1571684352;
					return this.FixtureAData.SE22;
				}
			}
			protected set
			{
				short num = (short)81494756;
				short num2 = num;
				num = (short)786006756;
				switch (num2 == num)
				{
				default:
					num = (short)1002242048;
					if (num == 0)
					{
					}
					num = (short)300154881;
					if (num == 0)
					{
					}
					num = (short)575668224;
					this.FixtureAData.SE22 = value;
					return;
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000D74C File Offset: 0x0000B94C
		public Complex[] SE33A
		{
			get
			{
				short num = (short)173089290;
				short num2 = num;
				num = (short)285942282;
				switch (num2 == num)
				{
				default:
					num = (short)846987265;
					if (num == 0)
					{
					}
					num = (short)1778122752;
					if (num == 0)
					{
					}
					num = (short)138543104;
					return this.FixtureAData.SE33;
				}
			}
			protected set
			{
				short num = (short)1971201082;
				short num2 = num;
				num = (short)1460151354;
				switch (num2 == num)
				{
				default:
					num = (short)1655373825;
					if (num == 0)
					{
					}
					num = (short)1184235520;
					if (num == 0)
					{
					}
					num = (short)1222180864;
					this.FixtureAData.SE33 = value;
					return;
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000D7C4 File Offset: 0x0000B9C4
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000D838 File Offset: 0x0000BA38
		public Complex[] SE34A
		{
			get
			{
				short num = (short)1885658171;
				short num2 = num;
				num = (short)1595726907;
				switch (num2 == num)
				{
				default:
					num = (short)879755265;
					if (num == 0)
					{
					}
					num = (short)1255669760;
					if (num == 0)
					{
					}
					num = (short)1417543680;
					return this.FixtureAData.SE34;
				}
			}
			protected set
			{
				short num = (short)326760186;
				short num2 = num;
				num = (short)147715834;
				switch (num2 == num)
				{
				default:
					num = (short)1854668800;
					if (num == 0)
					{
					}
					num = (short)829882369;
					if (num == 0)
					{
					}
					num = (short)527761408;
					this.FixtureAData.SE34 = value;
					return;
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000D8B0 File Offset: 0x0000BAB0
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000D924 File Offset: 0x0000BB24
		public Complex[] SE43A
		{
			get
			{
				short num = (short)1411570500;
				short num2 = num;
				num = (short)1075108676;
				switch (num2 == num)
				{
				default:
					num = (short)769130496;
					if (num == 0)
					{
					}
					num = (short)417267713;
					if (num == 0)
					{
					}
					num = (short)1233125376;
					return this.FixtureAData.SE43;
				}
			}
			protected set
			{
				short num = (short)736512268;
				short num2 = num;
				num = (short)626608396;
				switch (num2 == num)
				{
				default:
					num = (short)468910080;
					if (num == 0)
					{
					}
					num = (short)68419585;
					if (num == 0)
					{
					}
					num = (short)1889009664;
					this.FixtureAData.SE43 = value;
					return;
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000D99C File Offset: 0x0000BB9C
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000DA10 File Offset: 0x0000BC10
		public Complex[] SE44A
		{
			get
			{
				short num = (short)173591233;
				short num2 = num;
				num = (short)512871105;
				switch (num2 == num)
				{
				default:
					num = (short)2113011712;
					if (num == 0)
					{
					}
					num = (short)745799681;
					if (num == 0)
					{
					}
					num = (short)1829699584;
					return this.FixtureAData.SE44;
				}
			}
			protected set
			{
				short num = (short)1939292413;
				short num2 = num;
				num = (short)673923325;
				switch (num2 == num)
				{
				default:
					num = (short)250675201;
					if (num == 0)
					{
					}
					num = (short)518586368;
					if (num == 0)
					{
					}
					num = (short)953876480;
					this.FixtureAData.SE44 = value;
					return;
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000DA88 File Offset: 0x0000BC88
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public Complex[] S_D1S2_11_A
		{
			get
			{
				short num = (short)440535514;
				short num2 = num;
				num = (short)1390545370;
				switch (num2 == num)
				{
				default:
					num = (short)358678529;
					if (num == 0)
					{
					}
					num = (short)1545666560;
					if (num == 0)
					{
					}
					num = (short)1277952000;
					return this.FixtureAData.S_D1S2_11;
				}
			}
			protected set
			{
				short num = (short)126405739;
				short num2 = num;
				num = (short)2021969003;
				switch (num2 == num)
				{
				default:
					num = (short)628162560;
					if (num == 0)
					{
					}
					num = (short)1908211713;
					if (num == 0)
					{
					}
					num = (short)321781760;
					this.FixtureAData.S_D1S2_11 = value;
					return;
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000DB74 File Offset: 0x0000BD74
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		public Complex[] S_D1S2_12_A
		{
			get
			{
				short num = (short)2074896346;
				short num2 = num;
				num = (short)354248666;
				switch (num2 == num)
				{
				default:
					num = (short)1223163905;
					if (num == 0)
					{
					}
					num = (short)918683648;
					if (num == 0)
					{
					}
					num = (short)1637154816;
					return this.FixtureAData.S_D1S2_12;
				}
			}
			protected set
			{
				short num = (short)773811847;
				short num2 = num;
				num = (short)113471111;
				switch (num2 == num)
				{
				default:
					num = (short)1565196289;
					if (num == 0)
					{
					}
					num = (short)1101660160;
					if (num == 0)
					{
					}
					num = (short)1156644864;
					this.FixtureAData.S_D1S2_12 = value;
					return;
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000DC60 File Offset: 0x0000BE60
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public Complex[] S_D1S2_21_A
		{
			get
			{
				short num = (short)1718672115;
				short num2 = num;
				num = (short)1250351859;
				switch (num2 == num)
				{
				default:
					num = (short)1038876673;
					if (num == 0)
					{
					}
					num = (short)1834287104;
					if (num == 0)
					{
					}
					num = (short)224198656;
					return this.FixtureAData.S_D1S2_21;
				}
			}
			protected set
			{
				short num = (short)1735565117;
				short num2 = num;
				num = (short)1669242685;
				switch (num2 == num)
				{
				default:
					num = (short)525598721;
					if (num == 0)
					{
					}
					num = (short)826933248;
					if (num == 0)
					{
					}
					num = (short)988545024;
					this.FixtureAData.S_D1S2_21 = value;
					return;
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
		public Complex[] S_D1S2_22_A
		{
			get
			{
				short num = (short)639589948;
				short num2 = num;
				num = (short)429678140;
				switch (num2 == num)
				{
				default:
					num = (short)268566528;
					if (num == 0)
					{
					}
					num = (short)2034040833;
					if (num == 0)
					{
					}
					num = (short)2033451008;
					return this.FixtureAData.S_D1S2_22;
				}
			}
			protected set
			{
				short num = (short)1227161601;
				if (num == 0)
				{
				}
				num = (short)1059329740;
				short num2 = num;
				num = (short)1229723340;
				switch (num2 == num)
				{
				default:
					num = (short)787808256;
					if (num == 0)
					{
					}
					num = (short)63963136;
					this.FixtureAData.S_D1S2_22 = value;
					return;
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000DE38 File Offset: 0x0000C038
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0000DEAC File Offset: 0x0000C0AC
		public Complex[] S_D1S4_11_A
		{
			get
			{
				short num = (short)116392237;
				short num2 = num;
				num = (short)1479737645;
				switch (num2 == num)
				{
				default:
					num = (short)2140209153;
					if (num == 0)
					{
					}
					num = (short)292683776;
					if (num == 0)
					{
					}
					num = (short)1458700288;
					return this.FixtureAData.S_D1S4_11;
				}
			}
			protected set
			{
				short num = (short)144570628;
				short num2 = num;
				num = (short)171702532;
				switch (num2 == num)
				{
				default:
					num = (short)428670976;
					if (num == 0)
					{
					}
					num = (short)326303745;
					if (num == 0)
					{
					}
					num = (short)454819840;
					this.FixtureAData.S_D1S4_11 = value;
					return;
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000DF24 File Offset: 0x0000C124
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000DF98 File Offset: 0x0000C198
		public Complex[] S_D1S4_12_A
		{
			get
			{
				short num = (short)1724448769;
				if (num == 0)
				{
				}
				num = (short)66411347;
				short num2 = num;
				num = (short)613768019;
				switch (num2 == num)
				{
				default:
					num = (short)2135359488;
					if (num == 0)
					{
					}
					num = (short)1504575488;
					return this.FixtureAData.S_D1S4_12;
				}
			}
			protected set
			{
				short num = (short)1989086846;
				short num2 = num;
				num = (short)1857818238;
				switch (num2 == num)
				{
				default:
					num = (short)339017729;
					if (num == 0)
					{
					}
					num = (short)272760832;
					if (num == 0)
					{
					}
					num = (short)1361707008;
					this.FixtureAData.S_D1S4_12 = value;
					return;
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000E010 File Offset: 0x0000C210
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000E084 File Offset: 0x0000C284
		public Complex[] S_D1S4_21_A
		{
			get
			{
				short num = (short)1359127554;
				short num2 = num;
				num = (short)812753922;
				switch (num2 == num)
				{
				default:
					num = (short)615251968;
					if (num == 0)
					{
					}
					num = (short)153026561;
					if (num == 0)
					{
					}
					num = (short)1115815936;
					return this.FixtureAData.S_D1S4_21;
				}
			}
			protected set
			{
				short num = (short)2146777799;
				short num2 = num;
				num = (short)8534727;
				switch (num2 == num)
				{
				default:
					num = (short)1476788225;
					if (num == 0)
					{
					}
					num = (short)285736960;
					if (num == 0)
					{
					}
					num = (short)2074148864;
					this.FixtureAData.S_D1S4_21 = value;
					return;
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000E0FC File Offset: 0x0000C2FC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000E170 File Offset: 0x0000C370
		public Complex[] S_D1S4_22_A
		{
			get
			{
				short num = (short)668314828;
				short num2 = num;
				num = (short)1349299404;
				switch (num2 == num)
				{
				default:
					num = (short)1261043712;
					if (num == 0)
					{
					}
					num = (short)53608449;
					if (num == 0)
					{
					}
					num = (short)630718464;
					return this.FixtureAData.S_D1S4_22;
				}
			}
			protected set
			{
				short num = (short)1080832580;
				short num2 = num;
				num = (short)581382724;
				switch (num2 == num)
				{
				default:
					num = (short)1534918657;
					if (num == 0)
					{
					}
					num = (short)516358144;
					if (num == 0)
					{
					}
					num = (short)164036608;
					this.FixtureAData.S_D1S4_22 = value;
					return;
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000E1E8 File Offset: 0x0000C3E8
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000E25C File Offset: 0x0000C45C
		public Complex[] S_S1D2_11_A
		{
			get
			{
				short num = (short)1419556925;
				short num2 = num;
				num = (short)709212221;
				switch (num2 == num)
				{
				default:
					num = (short)2009858048;
					if (num == 0)
					{
					}
					num = (short)625213441;
					if (num == 0)
					{
					}
					num = (short)2140405760;
					return this.FixtureAData.S_S1D2_11;
				}
			}
			protected set
			{
				short num = (short)1837039617;
				if (num == 0)
				{
				}
				num = (short)922867715;
				short num2 = num;
				num = (short)693164035;
				switch (num2 == num)
				{
				default:
					num = (short)1191182336;
					if (num == 0)
					{
					}
					num = (short)57147392;
					this.FixtureAData.S_S1D2_11 = value;
					return;
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		// (set) Token: 0x06000073 RID: 115 RVA: 0x0000E348 File Offset: 0x0000C548
		public Complex[] S_S1D2_12_A
		{
			get
			{
				short num = (short)1886688856;
				short num2 = num;
				num = (short)943232600;
				switch (num2 == num)
				{
				default:
					num = (short)1658322944;
					if (num == 0)
					{
					}
					num = (short)947716097;
					if (num == 0)
					{
					}
					num = (short)1933508608;
					return this.FixtureAData.S_S1D2_12;
				}
			}
			protected set
			{
				short num = (short)1827760009;
				short num2 = num;
				num = (short)2007984009;
				switch (num2 == num)
				{
				default:
					num = (short)582680577;
					if (num == 0)
					{
					}
					num = (short)2051080192;
					if (num == 0)
					{
					}
					num = (short)2038497280;
					this.FixtureAData.S_S1D2_12 = value;
					return;
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000E3C0 File Offset: 0x0000C5C0
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000E434 File Offset: 0x0000C634
		public Complex[] S_S1D2_21_A
		{
			get
			{
				short num = (short)1174605455;
				short num2 = num;
				num = (short)1739132559;
				switch (num2 == num)
				{
				default:
					num = (short)749207553;
					if (num == 0)
					{
					}
					num = (short)786563072;
					if (num == 0)
					{
					}
					num = (short)354549760;
					return this.FixtureAData.S_S1D2_21;
				}
			}
			protected set
			{
				short num = (short)441384961;
				if (num == 0)
				{
				}
				num = (short)1088366638;
				short num2 = num;
				num = (short)297281582;
				switch (num2 == num)
				{
				default:
					num = (short)44040192;
					if (num == 0)
					{
					}
					num = (short)1659961344;
					this.FixtureAData.S_S1D2_21 = value;
					return;
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000E4AC File Offset: 0x0000C6AC
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000E520 File Offset: 0x0000C720
		public Complex[] S_S1D2_22_A
		{
			get
			{
				short num = (short)759590737;
				short num2 = num;
				num = (short)681930577;
				switch (num2 == num)
				{
				default:
					num = (short)622854144;
					if (num == 0)
					{
					}
					num = (short)1817313281;
					if (num == 0)
					{
					}
					num = (short)1829240832;
					return this.FixtureAData.S_S1D2_22;
				}
			}
			protected set
			{
				short num = (short)261816321;
				if (num == 0)
				{
				}
				num = (short)54318668;
				short num2 = num;
				num = (short)6542924;
				switch (num2 == num)
				{
				default:
					num = (short)1704263680;
					if (num == 0)
					{
					}
					num = (short)493682688;
					this.FixtureAData.S_S1D2_22 = value;
					return;
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000E598 File Offset: 0x0000C798
		// (set) Token: 0x06000079 RID: 121 RVA: 0x0000E60C File Offset: 0x0000C80C
		public Complex[] S_S3D2_11_A
		{
			get
			{
				short num = (short)108638209;
				short num2 = num;
				num = (short)1600106497;
				switch (num2 == num)
				{
				default:
					num = (short)1086324737;
					if (num == 0)
					{
					}
					num = (short)2082537472;
					if (num == 0)
					{
					}
					num = (short)1781465088;
					return this.FixtureAData.S_S3D2_11;
				}
			}
			protected set
			{
				short num = (short)567004096;
				short num2 = num;
				num = (short)233425856;
				switch (num2 == num)
				{
				default:
					num = (short)1764425729;
					if (num == 0)
					{
					}
					num = (short)1554710528;
					if (num == 0)
					{
					}
					num = (short)1925054464;
					this.FixtureAData.S_S3D2_11 = value;
					return;
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000E684 File Offset: 0x0000C884
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
		public Complex[] S_S3D2_12_A
		{
			get
			{
				short num = (short)427360257;
				if (num == 0)
				{
				}
				num = (short)231435545;
				short num2 = num;
				num = (short)285109529;
				switch (num2 == num)
				{
				default:
					num = (short)1695612928;
					if (num == 0)
					{
					}
					num = (short)37617664;
					return this.FixtureAData.S_S3D2_12;
				}
			}
			protected set
			{
				short num = (short)1080395431;
				short num2 = num;
				num = (short)700221095;
				switch (num2 == num)
				{
				default:
					num = (short)113377281;
					if (num == 0)
					{
					}
					num = (short)1109721088;
					if (num == 0)
					{
					}
					num = (short)782434304;
					this.FixtureAData.S_S3D2_12 = value;
					return;
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600007C RID: 124 RVA: 0x0000E770 File Offset: 0x0000C970
		// (set) Token: 0x0600007D RID: 125 RVA: 0x0000E7E4 File Offset: 0x0000C9E4
		public Complex[] S_S3D2_21_A
		{
			get
			{
				short num = (short)2142393405;
				short num2 = num;
				num = (short)1176065085;
				switch (num2 == num)
				{
				default:
					num = (short)525402112;
					if (num == 0)
					{
					}
					num = (short)34668545;
					if (num == 0)
					{
					}
					num = (short)633274368;
					return this.FixtureAData.S_S3D2_21;
				}
			}
			protected set
			{
				short num = (short)634153440;
				short num2 = num;
				num = (short)533096928;
				switch (num2 == num)
				{
				default:
					num = (short)699269120;
					if (num == 0)
					{
					}
					num = (short)314638337;
					if (num == 0)
					{
					}
					num = (short)2124414976;
					this.FixtureAData.S_S3D2_21 = value;
					return;
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000E85C File Offset: 0x0000CA5C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		public Complex[] S_S3D2_22_A
		{
			get
			{
				short num = (short)1467864850;
				short num2 = num;
				num = (short)1809635090;
				switch (num2 == num)
				{
				default:
					num = (short)685309953;
					if (num == 0)
					{
					}
					num = (short)318636032;
					if (num == 0)
					{
					}
					num = (short)1275461632;
					return this.FixtureAData.S_S3D2_22;
				}
			}
			protected set
			{
				short num = (short)941547301;
				short num2 = num;
				num = (short)1561583397;
				switch (num2 == num)
				{
				default:
					num = (short)1184890880;
					if (num == 0)
					{
					}
					num = (short)2050293761;
					if (num == 0)
					{
					}
					num = (short)1698234368;
					this.FixtureAData.S_S3D2_22 = value;
					return;
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000E948 File Offset: 0x0000CB48
		protected override void Characterize_ReflectsA()
		{
			short num;
			List<Complex[]> list2;
			List<Complex[]> list3;
			for (;;)
			{
				List<Complex[]> list = this.Characterize_Reflects(FixtureNames.FixtureA, this.GetStdAOpen(), this.GetStdAShort());
				this.Sdd11A = list[0];
				this.Sdd12A = list[1];
				this.Sdd21A = list[2];
				this.Sdd22A = list[3];
				this.Scc11A = list[4];
				this.Scc12A = list[5];
				this.Scc21A = list[6];
				this.Scc22A = list[7];
				num = (short)166395905;
				if (num != 0)
				{
				}
				num = (short)830799875;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						list2 = this.ModeConversion_Reflects_V2(FixtureNames.FixtureA, this.GetStdAOpen(), this.GetStdAShort());
						goto IL_DD;
					case 1:
						return;
					case 2:
					{
						num = (short)1479127101;
						short num3 = num;
						num = (short)1516154941;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_DD;
						}
						goto Block_4;
					}
					case 3:
						num = (short)750256128;
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)621871104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						list3 = this.ModeConversion_Reflects(FixtureNames.FixtureA, this.GetStdAOpen(), this.GetStdAShort());
						num = (short)42860548;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (list3 == null)
						{
							num = (short)2091450369;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CC;
					case 5:
						if (list2 == null)
						{
							num = (short)915275778;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_235;
					}
					break;
					IL_DD:
					num = (short)203882501;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1099169792;
			if (num == 0)
			{
			}
			return;
			IL_1CC:
			this.SE11A = list3[0];
			this.SE12A = list3[1];
			this.SE21A = list3[2];
			this.SE22A = list3[3];
			this.SE33A = list3[4];
			this.SE34A = list3[5];
			this.SE43A = list3[6];
			this.SE44A = list3[7];
			return;
			IL_235:
			this.S_D1S2_11_A = list2[0];
			this.S_D1S2_12_A = list2[1];
			this.S_D1S2_21_A = list2[2];
			this.S_D1S2_22_A = list2[3];
			this.S_D1S4_11_A = list2[4];
			this.S_D1S4_12_A = list2[5];
			this.S_D1S4_21_A = list2[6];
			this.S_D1S4_22_A = list2[7];
			this.S_S1D2_11_A = list2[8];
			this.S_S1D2_12_A = list2[9];
			this.S_S1D2_21_A = list2[10];
			this.S_S1D2_22_A = list2[11];
			this.S_S3D2_11_A = list2[12];
			this.S_S3D2_12_A = list2[13];
			this.S_S3D2_21_A = list2[14];
			this.S_S3D2_22_A = list2[15];
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000EC64 File Offset: 0x0000CE64
		protected List<Complex[]> Characterize_Reflects(FixtureNames fixName, FixtureDifferentialReflectStandard openStd, FixtureDifferentialReflectStandard shortStd)
		{
			short num = (short)1619656704;
			switch (num)
			{
			}
			Complex[] item;
			Complex[] item2;
			Complex[] item3;
			Complex[] item4;
			Complex[] item5;
			Complex[] item6;
			Complex[] item7;
			Complex[] item8;
			for (;;)
			{
				bool flag = false;
				num = (short)351469572;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag2;
					switch (num2)
					{
					case 0:
						if (!flag2)
						{
							num = (short)1932853265;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_439;
					case 1:
						num = (short)2008154113;
						if (num == 0)
						{
						}
						num = (short)2062811136;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (!flag)
						{
							num = (short)1040973825;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_439;
					case 3:
						if (!flag2)
						{
							num = (short)978780170;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					case 4:
						if (openStd != null)
						{
							num = (short)183173138;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D;
					case 5:
						goto IL_AF;
					case 6:
						if (!flag && flag2)
						{
							num = (short)1839267853;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1579876367;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 12:
					case 20:
						goto IL_519;
					case 8:
					{
						num = (short)1707147264;
						base.Freqs = openStd.Freq;
						OnePortCharacterizationArgs onePortCharacterizationArgs = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs.Gamma = 1.0;
						OnePortCharacterizationArgs onePortCharacterizationArgs2 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs2.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs2.Gamma = -1.0;
						onePortCharacterizationArgs.S11 = openStd.Sdd11;
						onePortCharacterizationArgs2.S11 = shortStd.Sdd11;
						List<Complex[]> list = AFRWorker.Characterize_UsingOpenShort(onePortCharacterizationArgs, onePortCharacterizationArgs2);
						item = list[0];
						item2 = list[1];
						item3 = list[2];
						item4 = list[3];
						onePortCharacterizationArgs.S11 = openStd.Scc11;
						onePortCharacterizationArgs2.S11 = shortStd.Scc11;
						List<Complex[]> list2 = AFRWorker.Characterize_UsingOpenShort(onePortCharacterizationArgs, onePortCharacterizationArgs2);
						item5 = list2[0];
						item6 = list2[1];
						item7 = list2[2];
						item8 = list2[3];
						num = (short)1679556615;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (flag)
						{
							num = (short)1005584395;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					case 10:
					{
						base.Freqs = openStd.Freq;
						OnePortCharacterizationArgs onePortCharacterizationArgs3 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs3.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs3.Gamma = 1.0;
						onePortCharacterizationArgs3.S11 = openStd.Sdd11;
						List<Complex[]> list3 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs3);
						item = list3[0];
						item2 = list3[1];
						item3 = list3[2];
						item4 = list3[3];
						onePortCharacterizationArgs3.S11 = openStd.Scc11;
						List<Complex[]> list4 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs3);
						item5 = list4[0];
						item6 = list4[1];
						item7 = list4[2];
						item8 = list4[3];
						num = (short)1960312844;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						num = (short)1562181635;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						for (;;)
						{
							base.Freqs = shortStd.Freq;
							OnePortCharacterizationArgs onePortCharacterizationArgs4 = this.theAFR.method_15(fixName);
							onePortCharacterizationArgs4.FreqsMHz = base.Freqs;
							onePortCharacterizationArgs4.Gamma = -1.0;
							onePortCharacterizationArgs4.S11 = shortStd.Sdd11;
							List<Complex[]> list5 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs4);
							item = list5[0];
							item2 = list5[1];
							item3 = list5[2];
							item4 = list5[3];
							onePortCharacterizationArgs4.S11 = shortStd.Scc11;
							List<Complex[]> list6 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs4);
							item5 = list6[0];
							item6 = list6[1];
							item7 = list6[2];
							item8 = list6[3];
							num = (short)908978520;
							short num3 = num;
							num = (short)1569974616;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_191;
							}
						}
						IL_191:
						num = (short)427950080;
						if (num == 0)
						{
						}
						num = (short)303562772;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (shortStd != null)
						{
							num = (short)1894514707;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AF;
					case 15:
						if (flag && flag2)
						{
							num = (short)410058760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_519;
					case 16:
						goto IL_5D;
					case 17:
						goto IL_50E;
					case 18:
						flag = openStd.IsUse();
						num = (short)405471248;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						flag2 = shortStd.IsUse();
						num = (short)807534597;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_5D:
					flag2 = false;
					num = (short)1331363854;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AF:
					num = (short)435552258;
					num2 = (int)((IntPtr)num);
					continue;
					IL_29B:
					num = (short)1455554566;
					num2 = (int)((IntPtr)num);
					continue;
					IL_439:
					item = null;
					item2 = null;
					item3 = null;
					item4 = null;
					item5 = null;
					item6 = null;
					item7 = null;
					item8 = null;
					num = (short)232849417;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_50E:
			throw new Exception("Fixture A must have at least one reflection standard.");
			IL_519:
			return new List<Complex[]>
			{
				item,
				item2,
				item3,
				item4,
				item5,
				item6,
				item7,
				item8
			};
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
		protected List<Complex[]> ModeConversion_Reflects(FixtureNames fixName, FixtureDifferentialReflectStandard openStd, FixtureDifferentialReflectStandard shortStd)
		{
			short num = (short)79298560;
			switch (num)
			{
			}
			Complex[] item;
			Complex[] item2;
			Complex[] item3;
			Complex[] item4;
			Complex[] item5;
			Complex[] item6;
			Complex[] item7;
			Complex[] item8;
			for (;;)
			{
				bool flag = false;
				num = (short)1385365513;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag2;
					switch (num2)
					{
					case 0:
					{
						num = (short)1091756254;
						short num3 = num;
						num = (short)1772151006;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3B;
						case 1:
							goto IL_626;
						}
						goto Block_14;
					}
					case 1:
						if (!flag && flag2)
						{
							num = (short)1241513994;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)258408473;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (openStd.S11 == null)
						{
							num = (short)420937756;
							num2 = (int)((IntPtr)num);
							continue;
						}
						OnePortCharacterizationArgs onePortCharacterizationArgs;
						onePortCharacterizationArgs.S11 = openStd.S11;
						List<Complex[]> list = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						item = list[0];
						item2 = list[1];
						item3 = list[2];
						item4 = list[3];
						onePortCharacterizationArgs.S11 = openStd.S22;
						List<Complex[]> list2 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						item5 = list2[0];
						item6 = list2[1];
						item7 = list2[2];
						item8 = list2[3];
						num = (short)1474560005;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_644;
					case 4:
						goto IL_639;
					case 5:
					case 12:
					case 22:
						goto IL_646;
					case 6:
						if (shortStd != null)
						{
							num = (short)36962324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26C;
					case 7:
						num = (short)2114846743;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_437;
					case 9:
						if (openStd != null)
						{
							num = (short)498335770;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_437;
					case 10:
					{
						base.Freqs = shortStd.Freq;
						OnePortCharacterizationArgs onePortCharacterizationArgs2 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs2.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs2.Gamma = -1.0;
						num = (short)1240334351;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						if (!flag)
						{
							num = (short)1481834517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1C6;
					case 13:
						if (shortStd.S11 != null)
						{
							num = (short)560267271;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_644;
					case 14:
						if (flag)
						{
							num = (short)361824280;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B;
					case 15:
					{
						if (shortStd.S11 == null)
						{
							num = (short)1909653504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						OnePortCharacterizationArgs onePortCharacterizationArgs2;
						onePortCharacterizationArgs2.S11 = shortStd.S11;
						List<Complex[]> list3 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						item = list3[0];
						item2 = list3[1];
						item3 = list3[2];
						item4 = list3[3];
						onePortCharacterizationArgs2.S11 = shortStd.S22;
						List<Complex[]> list4 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						item5 = list4[0];
						item6 = list4[1];
						item7 = list4[2];
						item8 = list4[3];
						num = (short)508559372;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						base.Freqs = openStd.Freq;
						OnePortCharacterizationArgs onePortCharacterizationArgs = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs.Gamma = 1.0;
						num = (short)646578178;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						goto IL_26C;
					case 18:
					{
						base.Freqs = openStd.Freq;
						OnePortCharacterizationArgs onePortCharacterizationArgs3 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs3.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs3.Gamma = 1.0;
						OnePortCharacterizationArgs onePortCharacterizationArgs4 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs4.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs4.Gamma = -1.0;
						num = (short)1439825933;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (!flag2)
						{
							num = (short)1452867588;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1C6;
					case 20:
						flag2 = shortStd.IsUse();
						num = (short)1113980945;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1163853843;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						if (openStd.S11 == null)
						{
							num = (short)1636171779;
							num2 = (int)((IntPtr)num);
							continue;
						}
						OnePortCharacterizationArgs onePortCharacterizationArgs3;
						onePortCharacterizationArgs3.S11 = openStd.S11;
						OnePortCharacterizationArgs onePortCharacterizationArgs4;
						onePortCharacterizationArgs4.S11 = shortStd.S11;
						List<Complex[]> list5 = AFRWorker.Characterize_UsingOpenShort(onePortCharacterizationArgs3, onePortCharacterizationArgs4);
						item = list5[0];
						item2 = list5[1];
						item3 = list5[2];
						item4 = list5[3];
						onePortCharacterizationArgs3.S11 = openStd.S22;
						onePortCharacterizationArgs4.S11 = shortStd.S22;
						List<Complex[]> list6 = AFRWorker.Characterize_UsingOpenShort(onePortCharacterizationArgs3, onePortCharacterizationArgs4);
						item5 = list6[0];
						item6 = list6[1];
						item7 = list6[2];
						item8 = list6[3];
						num = (short)547487766;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)1278410779;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						if (flag && flag2)
						{
							num = (short)282329089;
							if (num == 0)
							{
							}
							num = (short)968491026;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_646;
					case 26:
						flag = openStd.IsUse();
						num = (short)226295816;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (!flag2)
						{
							num = (short)828243984;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B;
					case 28:
						goto IL_68A;
					}
					break;
					IL_3B:
					num = (short)737280001;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C6:
					item = null;
					item2 = null;
					item3 = null;
					item4 = null;
					item5 = null;
					item6 = null;
					item7 = null;
					item8 = null;
					num = (short)2122776590;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26C:
					num = (short)1813053451;
					num2 = (int)((IntPtr)num);
					continue;
					IL_437:
					flag2 = false;
					num = (short)1900675078;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_14:
			num = (short)41549824;
			IL_626:
			num = (short)289800192;
			if (num == 0)
			{
			}
			return null;
			IL_639:
			throw new Exception("Fixture A must have at least one reflection standard.");
			IL_644:
			return null;
			IL_646:
			return new List<Complex[]>
			{
				item,
				item2,
				item3,
				item4,
				item5,
				item6,
				item7,
				item8
			};
			IL_68A:
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000F868 File Offset: 0x0000DA68
		protected List<Complex[]> ModeConversion_Reflects_V2(FixtureNames fixName, FixtureDifferentialReflectStandard openStd, FixtureDifferentialReflectStandard shortStd)
		{
			short num = (short)1381957632;
			switch (num)
			{
			}
			Complex[] array19;
			Complex[] array20;
			Complex[] array21;
			Complex[] array22;
			Complex[] array33;
			Complex[] array34;
			Complex[] array35;
			Complex[] array36;
			Complex[] array42;
			Complex[] array43;
			Complex[] array44;
			Complex[] array45;
			Complex[] array46;
			Complex[] array47;
			Complex[] array48;
			Complex[] array49;
			for (;;)
			{
				bool flag = false;
				num = (short)974717015;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					OnePortCharacterizationArgs onePortCharacterizationArgs;
					OnePortCharacterizationArgs onePortCharacterizationArgs2;
					Complex[] s;
					Complex[] array;
					Complex[] array4;
					Complex[] s2;
					Complex[] array5;
					Complex[] array8;
					int num3;
					Complex[] array9;
					OnePortCharacterizationArgs onePortCharacterizationArgs3;
					Complex[] array11;
					Complex[] array12;
					Complex[] array13;
					Complex[] array14;
					Complex[] array15;
					Complex[] array16;
					Complex[] array17;
					int num5;
					Complex[] array18;
					Complex[] array23;
					Complex[] array24;
					Complex[] array25;
					Complex[] array26;
					Complex[] array27;
					int num7;
					Complex[] s3;
					int num8;
					Complex[] array29;
					OnePortCharacterizationArgs onePortCharacterizationArgs4;
					Complex[] array31;
					Complex[] s4;
					Complex[] array37;
					Complex[] array38;
					int num10;
					Complex[] array39;
					Complex[] array40;
					Complex[] array41;
					int num13;
					int num14;
					Complex[] array50;
					int num16;
					Complex[] array51;
					Complex[] array52;
					Complex[] array53;
					Complex[] array54;
					bool flag5;
					Complex[] array55;
					Complex[] array56;
					Complex[] array57;
					int num18;
					Complex[] array58;
					Complex[] array59;
					Complex[] array60;
					Complex[] array61;
					Complex[] array62;
					Complex[] array63;
					int num22;
					Complex[] array64;
					int num25;
					int num26;
					Complex[] array65;
					int num27;
					int num28;
					Complex[] array66;
					Complex[] array67;
					Complex[] array68;
					int num33;
					Complex[] array69;
					Complex[] array70;
					Complex[] array71;
					Complex[] array72;
					Complex[] array73;
					Complex[] array74;
					Complex[] array75;
					Complex[] array76;
					Complex[] array77;
					Complex[] array78;
					Complex[] array79;
					Complex[] array80;
					int num35;
					switch (num2)
					{
					case 0:
					{
						onePortCharacterizationArgs.FreqsMHz = AFRWorker.Get_Interpolation_Freqs(base.Freqs);
						onePortCharacterizationArgs2.FreqsMHz = onePortCharacterizationArgs.FreqsMHz;
						bool flag2 = true;
						s = c1.a(base.Freqs, openStd.Sdd11, onePortCharacterizationArgs.FreqsMHz);
						array = c1.a(base.Freqs, openStd.S11, onePortCharacterizationArgs.FreqsMHz);
						Complex[] array2 = c1.a(base.Freqs, openStd.S12, onePortCharacterizationArgs.FreqsMHz);
						Complex[] array3 = c1.a(base.Freqs, openStd.S21, onePortCharacterizationArgs.FreqsMHz);
						array4 = c1.a(base.Freqs, openStd.S22, onePortCharacterizationArgs.FreqsMHz);
						s2 = c1.a(base.Freqs, shortStd.Sdd11, onePortCharacterizationArgs2.FreqsMHz);
						array5 = c1.a(base.Freqs, shortStd.S11, onePortCharacterizationArgs2.FreqsMHz);
						Complex[] array6 = c1.a(base.Freqs, shortStd.S12, onePortCharacterizationArgs2.FreqsMHz);
						Complex[] array7 = c1.a(base.Freqs, shortStd.S21, onePortCharacterizationArgs2.FreqsMHz);
						array8 = c1.a(base.Freqs, shortStd.S22, onePortCharacterizationArgs2.FreqsMHz);
						num = (short)1429078127;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)1380319313;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C22;
					}
					case 2:
					{
						if (num3 >= array9.Length)
						{
							num = (short)1195442358;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array10;
						onePortCharacterizationArgs3.S11[num3] = -array10[num3] + array11[num3];
						num3++;
						num = (short)32571548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)1573650531;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_BD2;
					case 5:
					{
						double gateS22Start = onePortCharacterizationArgs.GateS22Start;
						double gateS22Stop = onePortCharacterizationArgs.GateS22Stop;
						array12 = AFRWorker.Gating_PNA(gateS22Start, gateS22Stop, onePortCharacterizationArgs.FreqsMHz, array12, GateTypeOption.Bandpass, onePortCharacterizationArgs.GatingTransformMode);
						num = (short)2490403;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 172:
						num = (short)810025158;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (openStd.S11 == null)
						{
							num = (short)496959655;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag2 = false;
						s = openStd.Sdd11;
						array = openStd.S11;
						Complex[] array2 = openStd.S12;
						Complex[] array3 = openStd.S21;
						array4 = openStd.S22;
						s2 = shortStd.Sdd11;
						array5 = shortStd.S11;
						Complex[] array6 = shortStd.S12;
						Complex[] array7 = shortStd.S21;
						array8 = shortStd.S22;
						num = (short)2101280779;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)603586712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D3A;
					}
					case 9:
					{
						int num4;
						if (num4 >= array5.Length)
						{
							num = (short)1925054605;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array13[num4] = (1 - array14[num4] * array15[num4] * onePortCharacterizationArgs2.Gamma / (array16[num4] - array17[num4])) * onePortCharacterizationArgs2.Gamma;
						array14[num4] /= Math.Sqrt(2.0);
						array15[num4] /= Math.Sqrt(2.0);
						num4++;
						num = (short)2122580153;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_2708;
					case 11:
						if (AFRWorker.NeedInterpolation(base.Freqs, onePortCharacterizationArgs.IsBandLimitDevice))
						{
							num = (short)1002831872;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DDE;
					case 12:
					{
						bool flag3;
						if (flag3)
						{
							num = (short)1237319740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35F;
					}
					case 13:
						goto IL_3B7F;
					case 14:
					{
						if (num5 >= array.Length)
						{
							num = (short)974323748;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array3;
						onePortCharacterizationArgs.S11[num5] = array[num5] - array3[num5];
						num5++;
						num = (short)1977942064;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					case 39:
						num = (short)2035941493;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					case 109:
						num = (short)367394934;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						double gateS22Start2 = onePortCharacterizationArgs.GateS22Start;
						double gateS22Stop2 = onePortCharacterizationArgs.GateS22Stop;
						array18 = AFRWorker.Gating_PNA(gateS22Start2, gateS22Stop2, onePortCharacterizationArgs.FreqsMHz, array18, GateTypeOption.Bandpass, onePortCharacterizationArgs.GatingTransformMode);
						num = (short)311296176;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						array19 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array19, base.Freqs);
						array20 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array20, base.Freqs);
						array21 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array21, base.Freqs);
						array22 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array22, base.Freqs);
						num = (short)1582694404;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_796;
					case 20:
					{
						int num6;
						if (num6 >= array.Length)
						{
							num = (short)116588708;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array23[num6] = (1 - array24[num6] * array25[num6] * onePortCharacterizationArgs.Gamma / (array26[num6] - array27[num6])) * onePortCharacterizationArgs.Gamma;
						array24[num6] /= Math.Sqrt(2.0);
						array25[num6] /= Math.Sqrt(2.0);
						num6++;
						num = (short)1932656785;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					case 192:
						num = (short)1114767486;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (flag)
						{
							num = (short)1329397763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20F7;
					case 23:
						if (shortStd != null)
						{
							num = (short)933691589;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E75;
					case 24:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)1470431324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B90;
					}
					case 25:
					{
						if (num7 >= array5.Length)
						{
							num = (short)1724186682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array7;
						onePortCharacterizationArgs2.S11[num7] = array5[num7] - array7[num7];
						num7++;
						num = (short)1684930689;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)1307246752;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E52;
					}
					case 27:
					case 178:
						num = (short)998047883;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						bool flag3;
						if (flag3)
						{
							num = (short)1290076228;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B90;
					}
					case 29:
					case 69:
						num = (short)1175978141;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
					case 153:
						num = (short)1069940829;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					case 169:
						num = (short)2074476669;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
					{
						onePortCharacterizationArgs3.FreqsMHz = AFRWorker.Get_Interpolation_Freqs(base.Freqs);
						bool flag3 = true;
						s3 = c1.a(base.Freqs, shortStd.Sdd11, onePortCharacterizationArgs3.FreqsMHz);
						array9 = c1.a(base.Freqs, shortStd.S11, onePortCharacterizationArgs3.FreqsMHz);
						Complex[] array10 = c1.a(base.Freqs, shortStd.S12, onePortCharacterizationArgs3.FreqsMHz);
						Complex[] array28 = c1.a(base.Freqs, shortStd.S21, onePortCharacterizationArgs3.FreqsMHz);
						array11 = c1.a(base.Freqs, shortStd.S22, onePortCharacterizationArgs3.FreqsMHz);
						num = (short)959447059;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 33:
					case 128:
						num = (short)971636852;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
					{
						if (num8 >= array29.Length)
						{
							num = (short)2066153649;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array30;
						onePortCharacterizationArgs4.S11[num8] = -array30[num8] + array31[num8];
						num8++;
						num = (short)1855848583;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 35:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)2075984075;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F5E;
					}
					case 36:
					{
						num = (short)153485312;
						List<Complex[]> list = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						array24 = list[1];
						array25 = list[2];
						array23 = new Complex[array.Length];
						int num6 = 0;
						num = (short)389087286;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						if (openStd.S11 == null)
						{
							num = (short)1645674601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag4 = false;
						s4 = openStd.Sdd11;
						array29 = openStd.S11;
						Complex[] array32 = openStd.S12;
						Complex[] array30 = openStd.S21;
						array31 = openStd.S22;
						num = (short)2085683386;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
					case 148:
						num = (short)48365733;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
					{
						bool flag3;
						if (flag3)
						{
							num = (short)946864193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1AA3;
					}
					case 41:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)2094465069;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_88D;
					}
					case 42:
					{
						double gateS22Start3 = onePortCharacterizationArgs3.GateS22Start;
						double gateS22Stop3 = onePortCharacterizationArgs3.GateS22Stop;
						array33 = AFRWorker.Gating_PNA(gateS22Start3, gateS22Stop3, onePortCharacterizationArgs3.FreqsMHz, array33, GateTypeOption.Bandpass, onePortCharacterizationArgs3.GatingTransformMode);
						num = (short)296747020;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
						goto IL_2E52;
					case 44:
					case 132:
						num = (short)1547632823;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						array34 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array34, base.Freqs);
						array35 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array35, base.Freqs);
						array36 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array36, base.Freqs);
						array33 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array33, base.Freqs);
						num = (short)546832568;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
					{
						List<Complex[]> list2 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						array37 = list2[1];
						array38 = list2[2];
						array18 = new Complex[array.Length];
						int num9 = 0;
						num = (short)470876229;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
					{
						if (num10 >= array9.Length)
						{
							num = (short)286130303;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array28;
						onePortCharacterizationArgs3.S11[num10] = array9[num10] - array28[num10];
						num10++;
						num = (short)1372651630;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
					case 180:
						num = (short)822476814;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						num = (short)1824325842;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
					case 66:
					case 194:
						goto IL_3B90;
					case 51:
					{
						List<Complex[]> list3 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						array39 = list3[1];
						array40 = list3[2];
						array41 = new Complex[array.Length];
						int num11 = 0;
						num = (short)479133734;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
					case 155:
						num = (short)410124382;
						num2 = (int)((IntPtr)num);
						continue;
					case 53:
					case 209:
						num = (short)894828698;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
					case 145:
						num = (short)1846018068;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
					{
						List<Complex[]> list4 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4);
						array42 = list4[1];
						array43 = list4[2];
						array44 = new Complex[array29.Length];
						int num12 = 0;
						num = (short)749863018;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
					case 135:
						num = (short)1966866466;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						if (shortStd.S11 == null)
						{
							num = (short)958332941;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag3 = false;
						s3 = shortStd.Sdd11;
						array9 = shortStd.S11;
						Complex[] array10 = shortStd.S12;
						Complex[] array28 = shortStd.S21;
						array11 = shortStd.S22;
						num = (short)1654390972;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 58:
					{
						List<Complex[]> list5 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						array14 = list5[1];
						array15 = list5[2];
						array13 = new Complex[array5.Length];
						int num4 = 0;
						num = (short)1638989967;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 59:
						goto IL_2184;
					case 60:
						array34 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array34, base.Freqs);
						array35 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array35, base.Freqs);
						array36 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array36, base.Freqs);
						array33 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array33, base.Freqs);
						num = (short)2066940106;
						num2 = (int)((IntPtr)num);
						continue;
					case 61:
					{
						if (num13 >= array29.Length)
						{
							num = (short)202375367;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array32;
						onePortCharacterizationArgs4.S11[num13] = array29[num13] - array32[num13];
						num13++;
						num = (short)1238564931;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 62:
					case 170:
						num = (short)563413134;
						num2 = (int)((IntPtr)num);
						continue;
					case 63:
					case 200:
						num = (short)491520090;
						num2 = (int)((IntPtr)num);
						continue;
					case 64:
						goto IL_3B81;
					case 65:
						array45 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array45, base.Freqs);
						array42 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array42, base.Freqs);
						array43 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array43, base.Freqs);
						array44 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array44, base.Freqs);
						num = (short)1714028665;
						num2 = (int)((IntPtr)num);
						continue;
					case 67:
					case 101:
						num = (short)1788543037;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
						array46 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array46, base.Freqs);
						array47 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array47, base.Freqs);
						array48 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array48, base.Freqs);
						array49 = c1.a(onePortCharacterizationArgs3.FreqsMHz, array49, base.Freqs);
						num = (short)2042822706;
						num2 = (int)((IntPtr)num);
						continue;
					case 70:
					{
						if (num14 >= array29.Length)
						{
							num = (short)924778685;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array32;
						onePortCharacterizationArgs4.S11[num14] = -array32[num14] + array31[num14];
						num14++;
						num = (short)1739456671;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 71:
					case 156:
						num = (short)1861025794;
						num2 = (int)((IntPtr)num);
						continue;
					case 72:
						if (shortStd.S11 != null)
						{
							num = (short)907018402;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B8E;
					case 73:
						base.Freqs = openStd.Freq;
						onePortCharacterizationArgs = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs.Gamma = 1.0;
						onePortCharacterizationArgs2 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs2.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs2.Gamma = -1.0;
						num = (short)40763464;
						num2 = (int)((IntPtr)num);
						continue;
					case 74:
					case 129:
						num = (short)1428684825;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
					{
						int num15;
						if (num15 >= array29.Length)
						{
							num = (short)1795096716;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array33[num15] = (1 - array35[num15] * array36[num15] * onePortCharacterizationArgs4.Gamma / (array50[num15] - array34[num15])) * onePortCharacterizationArgs4.Gamma;
						array35[num15] /= Math.Sqrt(2.0);
						array36[num15] /= Math.Sqrt(2.0);
						num15++;
						num = (short)2091515999;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 76:
						goto IL_1766;
					case 77:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)440336565;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1421;
					}
					case 78:
					{
						if (num16 >= array.Length)
						{
							num = (short)1583611955;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array2;
						onePortCharacterizationArgs.S11[num16] = -array2[num16] + array4[num16];
						num16++;
						num = (short)883556489;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 79:
						array19 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array19, base.Freqs);
						array20 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array20, base.Freqs);
						array21 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array21, base.Freqs);
						array22 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array22, base.Freqs);
						num = (short)1182269441;
						if (num == 0)
						{
						}
						num = (short)1948123195;
						num2 = (int)((IntPtr)num);
						continue;
					case 80:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)2147221711;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2708;
					}
					case 81:
						array51 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array51, base.Freqs);
						array52 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array52, base.Freqs);
						array53 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array53, base.Freqs);
						array54 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array54, base.Freqs);
						num = (short)1592983725;
						num2 = (int)((IntPtr)num);
						continue;
					case 82:
					case 112:
						num = (short)2085748882;
						num2 = (int)((IntPtr)num);
						continue;
					case 83:
						if (!flag && flag5)
						{
							num = (short)1526333544;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)535822443;
						num2 = (int)((IntPtr)num);
						continue;
					case 84:
					case 134:
						num = (short)221315194;
						num2 = (int)((IntPtr)num);
						continue;
					case 85:
					case 137:
						num = (short)63569998;
						num2 = (int)((IntPtr)num);
						continue;
					case 86:
					{
						List<Complex[]> list6 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						array55 = list6[1];
						array56 = list6[2];
						array57 = new Complex[array5.Length];
						int num17 = 0;
						num = (short)1549008902;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 87:
						if (openStd != null)
						{
							num = (short)373358730;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CF4;
					case 88:
					{
						if (num18 >= array.Length)
						{
							num = (short)223150178;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array2;
						onePortCharacterizationArgs.S11[num18] = array[num18] - array2[num18];
						num18++;
						num = (short)1491075265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 89:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)1276182723;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F5A;
					}
					case 90:
					{
						int num19;
						if (num19 >= array9.Length)
						{
							num = (short)1637941438;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array22[num19] = (1 - array20[num19] * array21[num19] * onePortCharacterizationArgs3.Gamma / (array58[num19] - array19[num19])) * onePortCharacterizationArgs3.Gamma;
						array20[num19] /= Math.Sqrt(2.0);
						array21[num19] /= Math.Sqrt(2.0);
						num19++;
						num = (short)389087432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 91:
					{
						double gateS22Start4 = onePortCharacterizationArgs3.GateS22Start;
						double gateS22Stop4 = onePortCharacterizationArgs3.GateS22Stop;
						array49 = AFRWorker.Gating_PNA(gateS22Start4, gateS22Stop4, onePortCharacterizationArgs3.FreqsMHz, array49, GateTypeOption.Bandpass, onePortCharacterizationArgs3.GatingTransformMode);
						num = (short)556204060;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 92:
						array46 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array46, base.Freqs);
						array47 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array47, base.Freqs);
						array48 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array48, base.Freqs);
						array49 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array49, base.Freqs);
						num = (short)508231874;
						num2 = (int)((IntPtr)num);
						continue;
					case 93:
					{
						int num20;
						if (num20 >= array29.Length)
						{
							num = (short)917373091;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array22[num20] = (1 - array20[num20] * array21[num20] * onePortCharacterizationArgs4.Gamma / (array59[num20] - array19[num20])) * onePortCharacterizationArgs4.Gamma;
						array20[num20] /= Math.Sqrt(2.0);
						array21[num20] /= Math.Sqrt(2.0);
						num20++;
						num = (short)72482846;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 94:
					{
						int num21;
						if (num21 >= array.Length)
						{
							num = (short)1240793093;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array12[num21] = (1 - array60[num21] * array61[num21] * onePortCharacterizationArgs.Gamma / (array62[num21] - array63[num21])) * onePortCharacterizationArgs.Gamma;
						array60[num21] /= Math.Sqrt(2.0);
						array61[num21] /= Math.Sqrt(2.0);
						num21++;
						num = (short)2072510619;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 95:
					case 100:
						num = (short)549912651;
						num2 = (int)((IntPtr)num);
						continue;
					case 96:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)74645583;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2184;
					}
					case 97:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)274858159;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F2;
					}
					case 98:
					{
						List<Complex[]> list7 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						array60 = list7[1];
						array61 = list7[2];
						array12 = new Complex[array.Length];
						int num21 = 0;
						num = (short)247005236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 99:
						if (!flag5)
						{
							num = (short)57147539;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20F7;
					case 102:
						goto IL_1F5A;
					case 103:
					{
						if (num22 >= array29.Length)
						{
							num = (short)1483800631;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array30;
						onePortCharacterizationArgs4.S11[num22] = array29[num22] - array30[num22];
						num22++;
						num = (short)1104937093;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 104:
						base.Freqs = shortStd.Freq;
						onePortCharacterizationArgs3 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs3.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs3.Gamma = -1.0;
						num = (short)221708345;
						num2 = (int)((IntPtr)num);
						continue;
					case 105:
						goto IL_3B8C;
					case 106:
					case 151:
						num = (short)1315111108;
						num2 = (int)((IntPtr)num);
						continue;
					case 107:
						if (flag && flag5)
						{
							num = (short)396230729;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B90;
					case 108:
						goto IL_1E75;
					case 110:
					case 124:
						num = (short)1638137903;
						num2 = (int)((IntPtr)num);
						continue;
					case 111:
						goto IL_1DDE;
					case 113:
					{
						List<Complex[]> list8 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3);
						array47 = list8[1];
						array48 = list8[2];
						array49 = new Complex[array9.Length];
						int num23 = 0;
						num = (short)1296826450;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 114:
					case 166:
						num = (short)430112979;
						num2 = (int)((IntPtr)num);
						continue;
					case 115:
						goto IL_1D3A;
					case 116:
					{
						int num24;
						if (num24 >= array5.Length)
						{
							num = (short)2075001011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array54[num24] = (1 - array52[num24] * array53[num24] * onePortCharacterizationArgs2.Gamma / (array64[num24] - array51[num24])) * onePortCharacterizationArgs2.Gamma;
						array52[num24] /= Math.Sqrt(2.0);
						array53[num24] /= Math.Sqrt(2.0);
						num24++;
						num = (short)1951662113;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 117:
					{
						if (num25 >= array5.Length)
						{
							num = (short)1973813334;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array7;
						onePortCharacterizationArgs2.S11[num25] = -array7[num25] + array8[num25];
						num25++;
						num = (short)472711183;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 118:
					{
						if (num26 >= array.Length)
						{
							num = (short)927334446;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array3;
						onePortCharacterizationArgs.S11[num26] = -array3[num26] + array4[num26];
						num26++;
						num = (short)33947757;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 119:
					{
						double gateS22Start5 = onePortCharacterizationArgs4.GateS22Start;
						double gateS22Stop5 = onePortCharacterizationArgs4.GateS22Stop;
						array49 = AFRWorker.Gating_PNA(gateS22Start5, gateS22Stop5, onePortCharacterizationArgs4.FreqsMHz, array49, GateTypeOption.Bandpass, onePortCharacterizationArgs4.GatingTransformMode);
						num = (short)315949080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 120:
					{
						double gateS22Start6 = onePortCharacterizationArgs2.GateS22Start;
						double gateS22Stop6 = onePortCharacterizationArgs2.GateS22Stop;
						array65 = AFRWorker.Gating_PNA(gateS22Start6, gateS22Stop6, onePortCharacterizationArgs2.FreqsMHz, array65, GateTypeOption.Bandpass, onePortCharacterizationArgs2.GatingTransformMode);
						num = (short)1135149064;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 121:
						goto IL_1AA3;
					case 122:
					{
						if (num27 >= array5.Length)
						{
							num = (short)848560258;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array6;
						onePortCharacterizationArgs2.S11[num27] = array5[num27] - array6[num27];
						num27++;
						num = (short)1127940230;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 123:
						goto IL_19F2;
					case 125:
					{
						if (num28 >= array5.Length)
						{
							num = (short)1596850337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array6;
						onePortCharacterizationArgs2.S11[num28] = -array6[num28] + array8[num28];
						num28++;
						num = (short)1073152031;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 126:
					{
						int num29;
						if (num29 >= array29.Length)
						{
							num = (short)9502839;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array49[num29] = (1 - array47[num29] * array48[num29] * onePortCharacterizationArgs4.Gamma / (array66[num29] - array46[num29])) * onePortCharacterizationArgs4.Gamma;
						array47[num29] /= Math.Sqrt(2.0);
						array48[num29] /= Math.Sqrt(2.0);
						num29++;
						num = (short)708050965;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 127:
					{
						List<Complex[]> list9 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3);
						array42 = list9[1];
						array43 = list9[2];
						array44 = new Complex[array9.Length];
						int num30 = 0;
						num = (short)1410990212;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 130:
					{
						List<Complex[]> list10 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						array52 = list10[1];
						array53 = list10[2];
						array54 = new Complex[array5.Length];
						int num24 = 0;
						num = (short)2140668032;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 131:
					{
						double gateS22Start7 = onePortCharacterizationArgs2.GateS22Start;
						double gateS22Stop7 = onePortCharacterizationArgs2.GateS22Stop;
						array57 = AFRWorker.Gating_PNA(gateS22Start7, gateS22Stop7, onePortCharacterizationArgs2.FreqsMHz, array57, GateTypeOption.Bandpass, onePortCharacterizationArgs2.GatingTransformMode);
						num = (short)1671102553;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 133:
					{
						num = (short)123606623;
						short num31 = num;
						num = (short)1241323103;
						switch ((num31 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)683671552;
							if (num == 0)
							{
								goto IL_1766;
							}
							goto IL_1766;
						}
						break;
					}
					case 136:
						array67 = c1.a(onePortCharacterizationArgs.FreqsMHz, array67, base.Freqs);
						array37 = c1.a(onePortCharacterizationArgs.FreqsMHz, array37, base.Freqs);
						array38 = c1.a(onePortCharacterizationArgs.FreqsMHz, array38, base.Freqs);
						array18 = c1.a(onePortCharacterizationArgs.FreqsMHz, array18, base.Freqs);
						num = (short)853541068;
						num2 = (int)((IntPtr)num);
						continue;
					case 138:
						flag = openStd.IsUse();
						num = (short)1513685160;
						num2 = (int)((IntPtr)num);
						continue;
					case 139:
					{
						int num32;
						if (num32 >= array9.Length)
						{
							num = (short)1918828586;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array33[num32] = (1 - array35[num32] * array36[num32] * onePortCharacterizationArgs3.Gamma / (array68[num32] - array34[num32])) * onePortCharacterizationArgs3.Gamma;
						array35[num32] /= Math.Sqrt(2.0);
						array36[num32] /= Math.Sqrt(2.0);
						num32++;
						num = (short)329449650;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 140:
					{
						double gateS22Start8 = onePortCharacterizationArgs4.GateS22Start;
						double gateS22Stop8 = onePortCharacterizationArgs4.GateS22Stop;
						array33 = AFRWorker.Gating_PNA(gateS22Start8, gateS22Stop8, onePortCharacterizationArgs4.FreqsMHz, array33, GateTypeOption.Bandpass, onePortCharacterizationArgs4.GatingTransformMode);
						num = (short)1266745385;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 141:
					{
						double gateS22Start9 = onePortCharacterizationArgs2.GateS22Start;
						double gateS22Stop9 = onePortCharacterizationArgs2.GateS22Stop;
						array13 = AFRWorker.Gating_PNA(gateS22Start9, gateS22Stop9, onePortCharacterizationArgs2.FreqsMHz, array13, GateTypeOption.Bandpass, onePortCharacterizationArgs2.GatingTransformMode);
						num = (short)1107165281;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 142:
					{
						if (num33 >= array9.Length)
						{
							num = (short)1647837297;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array28;
						onePortCharacterizationArgs3.S11[num33] = -array28[num33] + array11[num33];
						num33++;
						num = (short)2044067902;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 143:
					case 185:
						num = (short)179830793;
						num2 = (int)((IntPtr)num);
						continue;
					case 144:
						goto IL_1421;
					case 146:
					{
						int num23;
						if (num23 >= array9.Length)
						{
							num = (short)1672216667;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array49[num23] = (1 - array47[num23] * array48[num23] * onePortCharacterizationArgs3.Gamma / (array69[num23] - array46[num23])) * onePortCharacterizationArgs3.Gamma;
						array47[num23] /= Math.Sqrt(2.0);
						array48[num23] /= Math.Sqrt(2.0);
						num23++;
						num = (short)1341325424;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 147:
						base.Freqs = openStd.Freq;
						onePortCharacterizationArgs4 = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs4.FreqsMHz = base.Freqs;
						onePortCharacterizationArgs4.Gamma = 1.0;
						num = (short)2087976997;
						num2 = (int)((IntPtr)num);
						continue;
					case 149:
					{
						double gateS22Start10 = onePortCharacterizationArgs3.GateS22Start;
						double gateS22Stop10 = onePortCharacterizationArgs3.GateS22Stop;
						array44 = AFRWorker.Gating_PNA(gateS22Start10, gateS22Stop10, onePortCharacterizationArgs3.FreqsMHz, array44, GateTypeOption.Bandpass, onePortCharacterizationArgs3.GatingTransformMode);
						num = (short)698875944;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 150:
						goto IL_827;
					case 152:
						array70 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array70, base.Freqs);
						array71 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array71, base.Freqs);
						array72 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array72, base.Freqs);
						array65 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array65, base.Freqs);
						num = (short)344326259;
						num2 = (int)((IntPtr)num);
						continue;
					case 154:
					{
						int num34;
						if (num34 >= array5.Length)
						{
							num = (short)656343160;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array65[num34] = (1 - array71[num34] * array72[num34] * onePortCharacterizationArgs2.Gamma / (array73[num34] - array70[num34])) * onePortCharacterizationArgs2.Gamma;
						array71[num34] /= Math.Sqrt(2.0);
						array72[num34] /= Math.Sqrt(2.0);
						num34++;
						num = (short)235274293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 157:
					{
						int num9;
						if (num9 >= array.Length)
						{
							num = (short)1637351441;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array18[num9] = (1 - array37[num9] * array38[num9] * onePortCharacterizationArgs.Gamma / (array74[num9] - array67[num9])) * onePortCharacterizationArgs.Gamma;
						array37[num9] /= Math.Sqrt(2.0);
						array38[num9] /= Math.Sqrt(2.0);
						num9++;
						num = (short)1755840541;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 158:
						goto IL_F5E;
					case 159:
					case 187:
						num = (short)306380870;
						num2 = (int)((IntPtr)num);
						continue;
					case 160:
						array45 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array45, base.Freqs);
						array42 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array42, base.Freqs);
						array43 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array43, base.Freqs);
						array44 = c1.a(onePortCharacterizationArgs4.FreqsMHz, array44, base.Freqs);
						num = (short)1589379115;
						num2 = (int)((IntPtr)num);
						continue;
					case 161:
					{
						List<Complex[]> list11 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						array71 = list11[1];
						array72 = list11[2];
						array65 = new Complex[array5.Length];
						int num34 = 0;
						num = (short)1054081233;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 162:
						num = (short)1006960647;
						num2 = (int)((IntPtr)num);
						continue;
					case 163:
					{
						double gateS22Start11 = onePortCharacterizationArgs4.GateS22Start;
						double gateS22Stop11 = onePortCharacterizationArgs4.GateS22Stop;
						array22 = AFRWorker.Gating_PNA(gateS22Start11, gateS22Stop11, onePortCharacterizationArgs4.FreqsMHz, array22, GateTypeOption.Bandpass, onePortCharacterizationArgs4.GatingTransformMode);
						num = (short)121897056;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 164:
					{
						double gateS22Start12 = onePortCharacterizationArgs.GateS22Start;
						double gateS22Stop12 = onePortCharacterizationArgs.GateS22Stop;
						array23 = AFRWorker.Gating_PNA(gateS22Start12, gateS22Stop12, onePortCharacterizationArgs.FreqsMHz, array23, GateTypeOption.Bandpass, onePortCharacterizationArgs.GatingTransformMode);
						num = (short)674627664;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 165:
					{
						int num11;
						if (num11 >= array.Length)
						{
							num = (short)1361576127;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array41[num11] = (1 - array39[num11] * array40[num11] * onePortCharacterizationArgs.Gamma / (array75[num11] - array76[num11])) * onePortCharacterizationArgs.Gamma;
						array39[num11] /= Math.Sqrt(2.0);
						array40[num11] /= Math.Sqrt(2.0);
						num11++;
						num = (short)1346896020;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 167:
						goto IL_3B8E;
					case 168:
						goto IL_CF4;
					case 171:
					{
						List<Complex[]> list12 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3);
						array20 = list12[1];
						array21 = list12[2];
						array22 = new Complex[array9.Length];
						int num19 = 0;
						num = (short)2106916927;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 173:
						goto IL_C22;
					case 174:
					{
						bool flag3;
						if (flag3)
						{
							num = (short)86245394;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BD2;
					}
					case 175:
						array17 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array17, base.Freqs);
						array14 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array14, base.Freqs);
						array15 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array15, base.Freqs);
						array13 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array13, base.Freqs);
						num = (short)920846459;
						num2 = (int)((IntPtr)num);
						continue;
					case 176:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)1465516168;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_270;
					}
					case 177:
					{
						List<Complex[]> list13 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4);
						array47 = list13[1];
						array48 = list13[2];
						array49 = new Complex[array29.Length];
						int num29 = 0;
						num = (short)217383104;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 179:
					{
						double gateS22Start13 = onePortCharacterizationArgs2.GateS22Start;
						double gateS22Stop13 = onePortCharacterizationArgs2.GateS22Stop;
						array54 = AFRWorker.Gating_PNA(gateS22Start13, gateS22Stop13, onePortCharacterizationArgs2.FreqsMHz, array54, GateTypeOption.Bandpass, onePortCharacterizationArgs2.GatingTransformMode);
						num = (short)336396289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 181:
						array76 = c1.a(onePortCharacterizationArgs.FreqsMHz, array76, base.Freqs);
						array39 = c1.a(onePortCharacterizationArgs.FreqsMHz, array39, base.Freqs);
						array40 = c1.a(onePortCharacterizationArgs.FreqsMHz, array40, base.Freqs);
						array41 = c1.a(onePortCharacterizationArgs.FreqsMHz, array41, base.Freqs);
						num = (short)1787822224;
						num2 = (int)((IntPtr)num);
						continue;
					case 182:
					{
						List<Complex[]> list14 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3);
						array35 = list14[1];
						array36 = list14[2];
						array33 = new Complex[array9.Length];
						int num32 = 0;
						num = (short)263061531;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 183:
					{
						int num30;
						if (num30 >= array9.Length)
						{
							num = (short)699924629;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array44[num30] = (1 - array42[num30] * array43[num30] * onePortCharacterizationArgs3.Gamma / (array77[num30] - array45[num30])) * onePortCharacterizationArgs3.Gamma;
						array42[num30] /= Math.Sqrt(2.0);
						array43[num30] /= Math.Sqrt(2.0);
						num30++;
						num = (short)1891958828;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 184:
						goto IL_88D;
					case 186:
						if (AFRWorker.NeedInterpolation(base.Freqs, onePortCharacterizationArgs4.IsBandLimitDevice))
						{
							num = (short)2013200589;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_827;
					case 188:
						if (AFRWorker.NeedInterpolation(base.Freqs, onePortCharacterizationArgs3.IsBandLimitDevice))
						{
							num = (short)903282720;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_796;
					case 189:
					{
						List<Complex[]> list15 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4);
						array35 = list15[1];
						array36 = list15[2];
						array33 = new Complex[array29.Length];
						int num15 = 0;
						num = (short)293339236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 190:
					{
						double gateS22Start14 = onePortCharacterizationArgs3.GateS22Start;
						double gateS22Stop14 = onePortCharacterizationArgs3.GateS22Stop;
						array22 = AFRWorker.Gating_PNA(gateS22Start14, gateS22Stop14, onePortCharacterizationArgs3.FreqsMHz, array22, GateTypeOption.Bandpass, onePortCharacterizationArgs3.GatingTransformMode);
						num = (short)496173230;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 191:
					{
						double gateS22Start15 = onePortCharacterizationArgs.GateS22Start;
						double gateS22Stop15 = onePortCharacterizationArgs.GateS22Stop;
						array41 = AFRWorker.Gating_PNA(gateS22Start15, gateS22Stop15, onePortCharacterizationArgs.FreqsMHz, array41, GateTypeOption.Bandpass, onePortCharacterizationArgs.GatingTransformMode);
						num = (short)1708392525;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 193:
					case 201:
						num = (short)367067224;
						num2 = (int)((IntPtr)num);
						continue;
					case 195:
						array78 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array78, base.Freqs);
						array55 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array55, base.Freqs);
						array56 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array56, base.Freqs);
						array57 = c1.a(onePortCharacterizationArgs2.FreqsMHz, array57, base.Freqs);
						num = (short)570294374;
						num2 = (int)((IntPtr)num);
						continue;
					case 196:
					{
						int num12;
						if (num12 >= array29.Length)
						{
							num = (short)1361969358;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array44[num12] = (1 - array42[num12] * array43[num12] * onePortCharacterizationArgs4.Gamma / (array79[num12] - array45[num12])) * onePortCharacterizationArgs4.Gamma;
						array42[num12] /= Math.Sqrt(2.0);
						array43[num12] /= Math.Sqrt(2.0);
						num12++;
						num = (short)381616279;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 197:
						flag5 = shortStd.IsUse();
						num = (short)248250476;
						num2 = (int)((IntPtr)num);
						continue;
					case 198:
					{
						int num17;
						if (num17 >= array5.Length)
						{
							num = (short)1007091843;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array57[num17] = (1 - array55[num17] * array56[num17] * onePortCharacterizationArgs2.Gamma / (array80[num17] - array78[num17])) * onePortCharacterizationArgs2.Gamma;
						array55[num17] /= Math.Sqrt(2.0);
						array56[num17] /= Math.Sqrt(2.0);
						num17++;
						num = (short)1855783084;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 199:
					{
						List<Complex[]> list16 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4);
						array20 = list16[1];
						array21 = list16[2];
						array22 = new Complex[array29.Length];
						int num20 = 0;
						num = (short)1302266009;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 202:
						goto IL_35F;
					case 203:
						array63 = c1.a(onePortCharacterizationArgs.FreqsMHz, array63, base.Freqs);
						array60 = c1.a(onePortCharacterizationArgs.FreqsMHz, array60, base.Freqs);
						array61 = c1.a(onePortCharacterizationArgs.FreqsMHz, array61, base.Freqs);
						array12 = c1.a(onePortCharacterizationArgs.FreqsMHz, array12, base.Freqs);
						num = (short)96665758;
						num2 = (int)((IntPtr)num);
						continue;
					case 204:
						goto IL_270;
					case 205:
					{
						onePortCharacterizationArgs4.FreqsMHz = AFRWorker.Get_Interpolation_Freqs(base.Freqs);
						bool flag4 = true;
						s4 = c1.a(base.Freqs, openStd.Sdd11, onePortCharacterizationArgs4.FreqsMHz);
						array29 = c1.a(base.Freqs, openStd.S11, onePortCharacterizationArgs4.FreqsMHz);
						Complex[] array32 = c1.a(base.Freqs, openStd.S12, onePortCharacterizationArgs4.FreqsMHz);
						Complex[] array30 = c1.a(base.Freqs, openStd.S21, onePortCharacterizationArgs4.FreqsMHz);
						array31 = c1.a(base.Freqs, openStd.S22, onePortCharacterizationArgs4.FreqsMHz);
						num = (short)1241776278;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 206:
					{
						double gateS22Start16 = onePortCharacterizationArgs4.GateS22Start;
						double gateS22Stop16 = onePortCharacterizationArgs4.GateS22Stop;
						array44 = AFRWorker.Gating_PNA(gateS22Start16, gateS22Stop16, onePortCharacterizationArgs4.FreqsMHz, array44, GateTypeOption.Bandpass, onePortCharacterizationArgs4.GatingTransformMode);
						num = (short)1963655194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 207:
						array27 = c1.a(onePortCharacterizationArgs.FreqsMHz, array27, base.Freqs);
						array24 = c1.a(onePortCharacterizationArgs.FreqsMHz, array24, base.Freqs);
						array25 = c1.a(onePortCharacterizationArgs.FreqsMHz, array25, base.Freqs);
						array23 = c1.a(onePortCharacterizationArgs.FreqsMHz, array23, base.Freqs);
						num = (short)689176586;
						num2 = (int)((IntPtr)num);
						continue;
					case 208:
						if (!flag)
						{
							num = (short)566951985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9C;
					case 210:
						if (!flag5)
						{
							num = (short)1318256704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9C;
					case 211:
					{
						if (num35 >= array9.Length)
						{
							num = (short)1078591659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] array10;
						onePortCharacterizationArgs3.S11[num35] = array9[num35] - array10[num35];
						num35++;
						num = (short)1826619506;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_9C:
					array45 = null;
					array42 = null;
					array43 = null;
					array44 = null;
					array34 = null;
					array35 = null;
					array36 = null;
					array33 = null;
					array19 = null;
					array20 = null;
					array21 = null;
					array22 = null;
					array46 = null;
					array47 = null;
					array48 = null;
					array49 = null;
					num = (short)1064894486;
					num2 = (int)((IntPtr)num);
					continue;
					IL_270:
					array17 = null;
					array14 = null;
					array15 = null;
					array13 = null;
					array70 = null;
					array71 = null;
					array72 = null;
					array65 = null;
					array51 = null;
					array52 = null;
					array53 = null;
					array54 = null;
					array78 = null;
					array55 = null;
					array56 = null;
					array57 = null;
					onePortCharacterizationArgs2.S11 = s2;
					array17 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2)[0];
					array16 = co.a<Complex>(onePortCharacterizationArgs2.S11);
					onePortCharacterizationArgs2.S11 = new Complex[array5.Length];
					num7 = 0;
					num = (short)1227292746;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35F:
					onePortCharacterizationArgs3.S11 = array9;
					array19 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3)[0];
					array58 = co.a<Complex>(onePortCharacterizationArgs3.S11);
					onePortCharacterizationArgs3.S11 = new Complex[array9.Length];
					num35 = 0;
					num = (short)76087462;
					num2 = (int)((IntPtr)num);
					continue;
					IL_796:
					onePortCharacterizationArgs3.S11 = s3;
					array45 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3)[0];
					array77 = co.a<Complex>(onePortCharacterizationArgs3.S11);
					onePortCharacterizationArgs3.S11 = new Complex[array9.Length];
					num10 = 0;
					num = (short)957743228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_827:
					onePortCharacterizationArgs4.S11 = s4;
					array45 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4)[0];
					array79 = co.a<Complex>(onePortCharacterizationArgs4.S11);
					onePortCharacterizationArgs4.S11 = new Complex[array29.Length];
					num22 = 0;
					num = (short)1460797516;
					num2 = (int)((IntPtr)num);
					continue;
					IL_88D:
					onePortCharacterizationArgs4.S11 = array29;
					array19 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4)[0];
					array59 = co.a<Complex>(onePortCharacterizationArgs4.S11);
					onePortCharacterizationArgs4.S11 = new Complex[array29.Length];
					num13 = 0;
					num = (short)1369768037;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD2:
					onePortCharacterizationArgs3.S11 = array11;
					array46 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3)[0];
					array69 = co.a<Complex>(onePortCharacterizationArgs3.S11);
					onePortCharacterizationArgs3.S11 = new Complex[array9.Length];
					num33 = 0;
					num = (short)525336746;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C22:
					onePortCharacterizationArgs2.S11 = array8;
					array78 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2)[0];
					array80 = co.a<Complex>(onePortCharacterizationArgs2.S11);
					onePortCharacterizationArgs2.S11 = new Complex[array5.Length];
					num25 = 0;
					num = (short)423231527;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CF4:
					flag5 = false;
					num = (short)389480471;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F5E:
					onePortCharacterizationArgs.S11 = array4;
					array67 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs)[0];
					array74 = co.a<Complex>(onePortCharacterizationArgs.S11);
					onePortCharacterizationArgs.S11 = new Complex[array.Length];
					num26 = 0;
					num = (short)919601168;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1421:
					onePortCharacterizationArgs.S11 = array;
					array63 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs)[0];
					array62 = co.a<Complex>(onePortCharacterizationArgs.S11);
					onePortCharacterizationArgs.S11 = new Complex[array.Length];
					num18 = 0;
					num = (short)1587806409;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1766:
					num = (short)1895956583;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19F2:
					onePortCharacterizationArgs2.S11 = s2;
					array70 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2)[0];
					array73 = co.a<Complex>(onePortCharacterizationArgs2.S11);
					onePortCharacterizationArgs2.S11 = new Complex[array5.Length];
					num28 = 0;
					num = (short)97190057;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1AA3:
					onePortCharacterizationArgs3.S11 = s3;
					array34 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs3)[0];
					array68 = co.a<Complex>(onePortCharacterizationArgs3.S11);
					onePortCharacterizationArgs3.S11 = new Complex[array9.Length];
					num3 = 0;
					num = (short)1677525063;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D3A:
					onePortCharacterizationArgs2.S11 = array5;
					array51 = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2)[0];
					array64 = co.a<Complex>(onePortCharacterizationArgs2.S11);
					onePortCharacterizationArgs2.S11 = new Complex[array5.Length];
					num27 = 0;
					num = (short)427360340;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1DDE:
					array27 = null;
					array24 = null;
					array25 = null;
					array23 = null;
					array76 = null;
					array39 = null;
					array40 = null;
					array41 = null;
					array63 = null;
					array60 = null;
					array61 = null;
					array12 = null;
					array67 = null;
					array37 = null;
					array38 = null;
					array18 = null;
					onePortCharacterizationArgs.S11 = s;
					array27 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs)[0];
					array26 = co.a<Complex>(onePortCharacterizationArgs.S11);
					onePortCharacterizationArgs.S11 = new Complex[array.Length];
					num5 = 0;
					num = (short)99156148;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E75:
					num = (short)2055209168;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F5A:
					array45 = c1.a(array27, array17, 0.0);
					array42 = c1.a(array24, array14, 0.0);
					array43 = c1.a(array25, array15, 0.0);
					array44 = c1.a(array23, array13, 0.0);
					array34 = c1.a(array76, array70, 0.0);
					array35 = c1.a(array39, array71, 0.0);
					array36 = c1.a(array40, array72, 0.0);
					array33 = c1.a(array41, array65, 0.0);
					array19 = c1.a(array63, array51, 0.0);
					array20 = c1.a(array60, array52, 0.0);
					array21 = c1.a(array61, array53, 0.0);
					array22 = c1.a(array12, array54, 0.0);
					array46 = c1.a(array67, array78, 0.0);
					array47 = c1.a(array37, array55, 0.0);
					array48 = c1.a(array38, array56, 0.0);
					array49 = c1.a(array18, array57, 0.0);
					num = (short)1767243842;
					num2 = (int)((IntPtr)num);
					continue;
					IL_20F7:
					num = (short)463208531;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2184:
					onePortCharacterizationArgs4.S11 = array31;
					array46 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4)[0];
					array66 = co.a<Complex>(onePortCharacterizationArgs4.S11);
					onePortCharacterizationArgs4.S11 = new Complex[array29.Length];
					num8 = 0;
					num = (short)360841272;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2708:
					onePortCharacterizationArgs.S11 = s;
					array76 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs)[0];
					array75 = co.a<Complex>(onePortCharacterizationArgs.S11);
					onePortCharacterizationArgs.S11 = new Complex[array.Length];
					num16 = 0;
					num = (short)1163657301;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E52:
					onePortCharacterizationArgs4.S11 = s4;
					array34 = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs4)[0];
					array50 = co.a<Complex>(onePortCharacterizationArgs4.S11);
					onePortCharacterizationArgs4.S11 = new Complex[array29.Length];
					num14 = 0;
					num = (short)181403835;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_3B7F:
			return null;
			IL_3B81:
			throw new Exception("Fixture A must have at least one reflection standard.");
			IL_3B8C:
			return null;
			IL_3B8E:
			return null;
			IL_3B90:
			return new List<Complex[]>
			{
				array45,
				array42,
				array43,
				array44,
				array34,
				array35,
				array36,
				array33,
				array19,
				array20,
				array21,
				array22,
				array46,
				array47,
				array48,
				array49
			};
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00013488 File Offset: 0x00011688
		protected override void Do_InitializePortZ()
		{
			short num = (short)1082720256;
			switch (num)
			{
			default:
			{
				num = (short)49938442;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
					{
						double num3;
						double zdiffFDUT = num3;
						double num4;
						double zcomFDUT = num4;
						FixtureNames fixtureNames;
						this.method_29(fixtureNames, ref zdiffFDUT, ref zcomFDUT);
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZDiffFDUT = zdiffFDUT;
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZComFDUT = zcomFDUT;
						num = (short)146931721;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)1164902402;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						FixtureNames fixtureNames = allMeasuringFixturesNames[num5];
						double num3;
						double num6 = num3;
						double num4;
						double num7 = num4;
						this.method_27(fixtureNames, ref num6, ref num7);
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZDiff = num6;
						this.theAFR.CalculatedFixtureChars[fixtureNames].Zcomn = num7;
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZDiff0 = num6;
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZComn0 = num7;
						num = (short)683868176;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						FixtureNames[] allMeasuringFixturesNames;
						FixtureNames fixtureNames2 = allMeasuringFixturesNames[num5];
						double num3;
						double num8 = num3;
						double num4;
						double num9 = num4;
						this.method_27(fixtureNames2, ref num8, ref num9);
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZDiff = num8;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].Zcomn = num9;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZDiff0 = num8;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZComn0 = num9;
						num = (short)1303052291;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)983302148;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
					{
						double num3;
						double zdiffFDUT2 = num3;
						double num4;
						double zcomFDUT2 = num4;
						FixtureNames fixtureNames2;
						this.method_29(fixtureNames2, ref zdiffFDUT2, ref zcomFDUT2);
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZDiffFDUT = zdiffFDUT2;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZComFDUT = zcomFDUT2;
						num = (short)1314979863;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						int num10;
						if (num5 < num10)
						{
							num = (short)7733255;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 6:
					case 8:
						goto IL_165;
					case 7:
						num = (short)484835329;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					case 23:
						break;
					case 10:
						goto IL_3DE;
					case 11:
					case 21:
						num = (short)855572492;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						int num10;
						if (num5 >= num10)
						{
							num = (short)1885274130;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						FixtureNames fixtureNames3 = allMeasuringFixturesNames[num5];
						double num3 = 2.0 * this.theAFR.SystemZ0;
						double num4 = this.theAFR.SystemZ0 / 2.0;
						num = (short)227213326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)631963670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_165;
					case 14:
					{
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)758972433;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double num3;
						double num4;
						FixtureNames fixtureNames3;
						this.method_27(fixtureNames3, ref num3, ref num4);
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiff = num3;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].Zcomn = num4;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiff0 = num3;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZComn0 = num4;
						num = (short)474415123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						double zdiffFDUT3 = 2.0 * this.theAFR.SystemZ0;
						double zcomFDUT3 = this.theAFR.SystemZ0 / 2.0;
						FixtureNames fixtureNames3;
						this.method_29(fixtureNames3, ref zdiffFDUT3, ref zcomFDUT3);
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiffFDUT = zdiffFDUT3;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZComFDUT = zcomFDUT3;
						num = (short)28573702;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)908263424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 17:
					{
						double num3;
						double num4;
						FixtureNames fixtureNames3;
						this.method_27(fixtureNames3, ref num3, ref num4);
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiff = num3;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].Zcomn = num4;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiff0 = num3;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZComn0 = num4;
						num = (short)675151885;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						return;
					case 19:
					{
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							goto IL_165;
						}
						num = (short)1239138937;
						short num11 = num;
						num = (short)968868473;
						switch ((num11 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_165;
						default:
							num = (short)472711168;
							num = (short)1050017792;
							if (num == 0)
							{
							}
							num = (short)344064015;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 20:
						return;
					case 22:
					{
						double zdiffFDUT4 = 2.0 * this.theAFR.SystemZ0;
						double zcomFDUT4 = this.theAFR.SystemZ0 / 2.0;
						FixtureNames fixtureNames3;
						this.method_29(fixtureNames3, ref zdiffFDUT4, ref zcomFDUT4);
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZDiffFDUT = zdiffFDUT4;
						this.theAFR.CalculatedFixtureChars[fixtureNames3].ZComFDUT = zcomFDUT4;
						num = (short)783745032;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_3DE;
					}
					num = (short)1956380673;
					if (num == 0)
					{
					}
					num5++;
					num = (short)2055012363;
					num2 = (int)((IntPtr)num);
					continue;
					IL_165:
					num5++;
					num = (short)921632773;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3DE:
					if (!this.HaveAllStdsLoadedOrMeasured())
					{
						num = (short)1976369172;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						int num10 = allMeasuringFixturesNames.Length;
						num5 = 0;
						num = (short)1495007253;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00013B88 File Offset: 0x00011D88
		private void method_27(FixtureNames fixtureNames_0, ref double double_0, ref double double_1)
		{
			short num = (short)1742143488;
			switch (num)
			{
			}
			double default_MarkerPosition_FixtureZ;
			ImpedanceProfile[] array;
			double item2WhereItem1Equals;
			double num3;
			for (;;)
			{
				default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
				array = this.Get_ImpedanceProfile_MeasuredStd(fixtureNames_0);
				num = (short)2076442629;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1E8;
					case 1:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1874722823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 2:
						num = (short)910491654;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_205;
					case 4:
						if (array.Length > 1)
						{
							num = (short)2080964610;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_119;
					case 5:
						if (array != null)
						{
							num = (short)960167944;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_119;
					case 6:
						num = (short)1141374977;
						if (num == 0)
						{
						}
						item2WhereItem1Equals = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_0)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						goto IL_83;
					case 7:
						num3 = this.theAFR.SpecifiedZ0;
						num = (short)480575488;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						num = (short)963182592;
						num = (short)1486661367;
						short num4 = num;
						num = (short)688498423;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_83;
						default:
							num = (short)1355415552;
							if (num == 0)
							{
							}
							num = (short)1733754884;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_83:
					num = (short)189267971;
					num2 = (int)((IntPtr)num);
					continue;
					IL_119:
					num3 = this.theAFR.SystemZ0;
					num = (short)1752498177;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1E8:
			double_0 = num3 * 2.0;
			double_1 = num3 / 2.0;
			return;
			IL_205:
			double item2WhereItem1Equals2 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_1)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			double_0 = item2WhereItem1Equals;
			double_1 = item2WhereItem1Equals2;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00013DD4 File Offset: 0x00011FD4
		private void method_28(FixtureNames fixtureNames_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
		{
			short num = (short)950140928;
			switch (num)
			{
			}
			double num4;
			double item2WhereItem1Equals5;
			double item2WhereItem1Equals6;
			for (;;)
			{
				double default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
				ImpedanceProfile[] array = this.Get_ImpedanceProfile_MeasuredStd(fixtureNames_0);
				num = (short)614334476;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 8:
						goto IL_3E5;
					case 1:
					{
						num = (short)1369351890;
						short num3 = num;
						num = (short)430024402;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_18A;
						default:
						{
							num = (short)855244800;
							if (num == 0)
							{
							}
							double item2WhereItem1Equals = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_5)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
							double item2WhereItem1Equals2;
							double_2 = item2WhereItem1Equals2;
							double_3 = item2WhereItem1Equals;
							num = (short)1342504968;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						num4 = this.theAFR.SpecifiedZ0;
						num = (short)842203149;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						double item2WhereItem1Equals3 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_7)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						double item2WhereItem1Equals4;
						double_2 = item2WhereItem1Equals4;
						double_3 = item2WhereItem1Equals3;
						num = (short)1155858432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (fixtureNames_0.IsOnLeftSide())
						{
							num = (short)2096037894;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)270008335;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1163657218;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3EC;
					case 6:
						num = (short)2143223819;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)1521221633;
						if (num == 0)
						{
						}
						if (array.Length > 1)
						{
							num = (short)2075262985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 9:
						num = (short)1663303690;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						item2WhereItem1Equals5 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_2)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						goto IL_18A;
					case 11:
					{
						double item2WhereItem1Equals2 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_4)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)2017001473;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (array != null)
						{
							num = (short)792789008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 13:
						goto IL_3EC;
					case 14:
						item2WhereItem1Equals6 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_3)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)1125449732;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						double item2WhereItem1Equals4 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_6)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)274792451;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num = (short)525008903;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_E3:
					num = (short)1240203264;
					num4 = this.theAFR.SystemZ0;
					num = (short)1598095365;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18A:
					num = (short)705560590;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_3E5:
			double_0 = item2WhereItem1Equals5;
			double_1 = item2WhereItem1Equals6;
			return;
			IL_3EC:
			double_0 = num4 * 2.0;
			double_1 = num4 / 2.0;
			double_2 = num4;
			double_3 = num4;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000141F4 File Offset: 0x000123F4
		private void method_29(FixtureNames fixtureNames_0, ref double double_0, ref double double_1)
		{
			short num = (short)33619968;
			switch (num)
			{
			}
			double default_MarkerPosition_FixtureZ;
			ImpedanceProfile[] array;
			double item2WhereItem1Equals;
			double num3;
			for (;;)
			{
				default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
				array = this.Get_ImpedanceProfile_MeasuredFixtureDut(fixtureNames_0);
				num = (short)983045;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1D7;
					case 1:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)16384007;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D7;
					case 2:
						num = (short)211681286;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_205;
					case 4:
						if (array.Length > 1)
						{
							num = (short)1343291394;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_108;
					case 5:
						if (array != null)
						{
							num = (short)1579810824;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_108;
					case 6:
						item2WhereItem1Equals = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_8)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						goto IL_83;
					case 7:
						num3 = this.theAFR.SpecifiedZ0;
						num = (short)1110835200;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						num = (short)898918346;
						short num4 = num;
						num = (short)725051338;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_83;
						case 1:
							break;
						default:
							num = (short)841416704;
							break;
						}
						num = (short)1361313792;
						if (num == 0)
						{
						}
						num = (short)1353121796;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_83:
					num = (short)1910898691;
					num2 = (int)((IntPtr)num);
					continue;
					IL_108:
					num3 = this.theAFR.SystemZ0;
					num = (short)521273345;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1D7:
			num = (short)1387397121;
			if (num == 0)
			{
			}
			double_0 = num3 * 2.0;
			double_1 = num3 / 2.0;
			return;
			IL_205:
			double item2WhereItem1Equals2 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_9)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			double_0 = item2WhereItem1Equals;
			double_1 = item2WhereItem1Equals2;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00014440 File Offset: 0x00012640
		private void method_30(FixtureNames fixtureNames_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
		{
			short num = (short)1591476224;
			switch (num)
			{
			}
			double default_MarkerPosition_FixtureZ;
			ImpedanceProfile[] array;
			double item2WhereItem1Equals2;
			double num3;
			double item2WhereItem1Equals3;
			for (;;)
			{
				default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
				array = this.Get_ImpedanceProfile_MeasuredFixtureDut(fixtureNames_0);
				num = (short)1442381835;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						double item2WhereItem1Equals = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_10)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)1009254412;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						item2WhereItem1Equals2 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_14)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)1304494090;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_337;
					case 3:
						num3 = this.theAFR.SpecifiedZ0;
						num = (short)444071938;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)331415555;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_337;
					case 5:
					{
						num = (short)2062113218;
						short num4 = num;
						num = (short)1455512002;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						default:
							num = (short)331743232;
							if (num == 0)
							{
							}
							num = (short)1303707654;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						item2WhereItem1Equals3 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_12)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						num = (short)26607629;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (array.Length > 1)
						{
							num = (short)755302408;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BA;
					case 8:
						num = (short)1916141568;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (fixtureNames_0.IsOnLeftSide())
						{
							num = (short)1049886725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)550699009;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_354;
					case 11:
						if (array != null)
						{
							num = (short)663355406;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BA;
					case 12:
					{
						double item2WhereItem1Equals4 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_11)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
						double item2WhereItem1Equals;
						double_0 = item2WhereItem1Equals;
						double_1 = item2WhereItem1Equals4;
						num = (short)79626249;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						goto IL_391;
					case 14:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1614610433;
					if (num == 0)
					{
					}
					num = (short)1956708352;
					num = (short)426377223;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BA:
					num3 = this.theAFR.SystemZ0;
					num = (short)591396868;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_337:
			double_0 = num3 * 2.0;
			double_1 = num3 / 2.0;
			return;
			IL_354:
			double item2WhereItem1Equals5 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_15)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			double_2 = item2WhereItem1Equals2;
			double_3 = item2WhereItem1Equals5;
			return;
			IL_391:
			double item2WhereItem1Equals6 = array.First(new Func<ImpedanceProfile, bool>(AFRDifferentialWorker.<>c.<>9.method_13)).GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			double_2 = item2WhereItem1Equals3;
			double_3 = item2WhereItem1Equals6;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0001481C File Offset: 0x00012A1C
		protected ImpedanceProfile[] GetImpedanceProfile_2XThru(FixtureNames fixName)
		{
			short num = (short)1398472704;
			switch (num)
			{
			default:
			{
				num = (short)1589837825;
				if (num != 0)
				{
				}
				ImpedanceProfile[] impedanceProfile_Thru;
				for (;;)
				{
					impedanceProfile_Thru = this.GetImpedanceProfile_Thru(fixName, this._std2XThru);
					ImpedanceProfile[] array = impedanceProfile_Thru;
					int num2 = 0;
					num = (short)1831206919;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						case 7:
							num = (short)579534850;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							if (this.theAFR.IsRunningOnPNA)
							{
								num = (short)820248582;
								num3 = (int)((IntPtr)num);
								continue;
							}
							ImpedanceProfile impedanceProfile;
							impedanceProfile.NameOfStd = "2X Thru";
							num = (short)1304100869;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_CF;
						case 3:
						{
							num = (short)802750464;
							num = (short)991892245;
							short num4 = num;
							num = (short)883299093;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_CF;
							}
							goto Block_2;
						}
						case 4:
						case 5:
						{
							ImpedanceProfile impedanceProfile;
							impedanceProfile.NameOfFixture = fixName;
							num2++;
							num = (short)1955594240;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							ImpedanceProfile impedanceProfile;
							impedanceProfile.NameOfStd = "Thru";
							num = (short)304021508;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_CF:
						if (num2 >= array.Length)
						{
							num = (short)1565458435;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							ImpedanceProfile impedanceProfile = array[num2];
							num = (short)1498415105;
							num3 = (int)((IntPtr)num);
						}
					}
				}
				Block_2:
				num = (short)63700992;
				if (num == 0)
				{
				}
				return impedanceProfile_Thru;
			}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000149C8 File Offset: 0x00012BC8
		protected ImpedanceProfile[] GetImpedanceProfile_FixtureDut(FixtureNames fixName)
		{
			short num = (short)672858112;
			switch (num)
			{
			default:
			{
				num = (short)882245642;
				int num2 = (int)((IntPtr)num);
				ImpedanceProfile impedanceProfile_Reflects_DD;
				ImpedanceProfile impedanceProfile_Reflects_CC;
				ImpedanceProfile[] impedanceProfile_Thru;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this._stdFixturedDut.IsLoadedOrMeasured)
						{
							num = (short)1349124104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A7;
					case 1:
						if (this._stdOnePoretFixtureDut.IsLoadedOrMeasured)
						{
							num = (short)8978434;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22C;
					case 2:
						impedanceProfile_Reflects_DD = this.GetImpedanceProfile_Reflects_DD(this._stdOnePoretFixtureDut);
						impedanceProfile_Reflects_DD.NameOfStd = "Open";
						impedanceProfile_Reflects_DD.NameOfFixture = fixName;
						impedanceProfile_Reflects_CC = this.GetImpedanceProfile_Reflects_CC(this._stdOnePoretFixtureDut);
						impedanceProfile_Reflects_CC.NameOfStd = "Open";
						impedanceProfile_Reflects_CC.NameOfFixture = fixName;
						num = (short)1882783753;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return impedanceProfile_Thru;
					case 4:
						num = (short)893779969;
						if (num == 0)
						{
						}
						if (this._stdMultiportFixtureDut != null)
						{
							num = (short)1978990604;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_45D;
					case 5:
						num = (short)438501394;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_449;
					case 7:
						num = (short)408354816;
						goto IL_243;
					case 8:
					{
						ImpedanceProfile[] impedanceProfile_Thru2 = this.GetImpedanceProfile_Thru(fixName, this._stdFixturedDut);
						ImpedanceProfile[] array = impedanceProfile_Thru2;
						int num3 = 0;
						num = (short)857473040;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_44B;
					case 10:
						goto IL_288;
					case 11:
						num = (short)1289093143;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)1661272086;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_243;
					case 14:
						if (this._stdOnePoretFixtureDut != null)
						{
							num = (short)14745617;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22C;
					case 15:
					{
						ImpedanceProfile[] array;
						int num3;
						if (num3 >= array.Length)
						{
							num = (short)764411909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						ImpedanceProfile impedanceProfile = array[num3];
						impedanceProfile.NameOfStd = "Fixtured DUT";
						impedanceProfile.NameOfFixture = fixName;
						num3++;
						num = (short)1078788115;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					case 19:
						num = (short)1595670543;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						break;
					case 18:
					{
						ImpedanceProfile[] impedanceProfile_Thru2;
						return impedanceProfile_Thru2;
					}
					case 20:
						num = (short)691863552;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					{
						ImpedanceProfile[] array;
						int num3;
						if (num3 >= array.Length)
						{
							num = (short)600768515;
							num2 = (int)((IntPtr)num);
							continue;
						}
						ImpedanceProfile impedanceProfile2 = array[num3];
						impedanceProfile2.NameOfStd = "Fixtured DUT";
						impedanceProfile2.NameOfFixture = fixName;
						num3++;
						num = (short)126917514;
						short num4 = num;
						num = (short)2117573514;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)737542144;
							if (num == 0)
							{
							}
							num = (short)1376714765;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 22:
						if (this._stdMultiportFixtureDut.IsLoadedOrMeasured)
						{
							num = (short)1382481931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_45D;
					case 23:
					{
						string text = fixName.ToString();
						string oldValue = "FixtureA";
						int num5 = -1;
						if (text.Contains("FixtureB"))
						{
							oldValue = "FixtureB";
						}
						if (!int.TryParse(text.Replace(oldValue, ""), out num5))
						{
							num = (short)2117533702;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureDifferentialThruStandard thruStd = this._stdMultiportFixtureDut.getStandardByIndex(num5 - 1) as FixtureDifferentialThruStandard;
						impedanceProfile_Thru = this.GetImpedanceProfile_Thru(fixName, thruStd);
						ImpedanceProfile[] array = impedanceProfile_Thru;
						int num3 = 0;
						num = (short)2076114951;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_288;
					}
					num = (short)154861569;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22C:
					num = (short)1957036036;
					num2 = (int)((IntPtr)num);
					continue;
					IL_243:
					num = (short)227147797;
					num2 = (int)((IntPtr)num);
					continue;
					IL_288:
					if (this._stdFixturedDut != null)
					{
						num = (short)2115895316;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_2A7:
					num = (short)1951334414;
					num2 = (int)((IntPtr)num);
				}
				return impedanceProfile_Thru;
				IL_449:
				return null;
				IL_44B:
				return new ImpedanceProfile[]
				{
					impedanceProfile_Reflects_DD,
					impedanceProfile_Reflects_CC
				};
				IL_45D:
				return null;
			}
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00014E34 File Offset: 0x00013034
		protected ImpedanceProfile[] GetImpedanceProfile_Thru(FixtureNames fixName, FixtureDifferentialThruStandard thruStd)
		{
			short num = (short)643665442;
			short num2 = num;
			num = (short)928878114;
			switch (num2 == num)
			{
			default:
			{
				num = (short)654376961;
				if (num == 0)
				{
				}
				num = (short)1297874944;
				num = (short)1586298880;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile_Thru_DD = this.GetImpedanceProfile_Thru_DD(thruStd, fixName);
				ImpedanceProfile impedanceProfile_Thru_CC = this.GetImpedanceProfile_Thru_CC(thruStd, fixName);
				return new ImpedanceProfile[]
				{
					impedanceProfile_Thru_DD,
					impedanceProfile_Thru_CC
				};
			}
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00014EC0 File Offset: 0x000130C0
		protected ImpedanceProfile GetImpedanceProfile_Thru_DD(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, FixtureNames fixName)
		{
			double refZ = this.theAFR.SystemZ0 * 2.0;
			double[] freq = fixtureDifferentialThruStandard_0.Freq;
			Complex[] reflect;
			Complex[] thru;
			if (fixName.IsOnLeftSide())
			{
				short num = (short)1929248768;
				num = (short)872462483;
				short num2 = num;
				num = (short)756791443;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)644546560;
					if (num == 0)
					{
					}
					num = (short)502202369;
					if (num == 0)
					{
					}
					reflect = fixtureDifferentialThruStandard_0.Sdd11;
					thru = fixtureDifferentialThruStandard_0.Sdd21;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, reflect, thru, refZ);
					impedanceProfile.NameOfParameter = "TDD11";
					return impedanceProfile;
				}
				}
			}
			reflect = fixtureDifferentialThruStandard_0.Sdd22;
			thru = fixtureDifferentialThruStandard_0.Sdd12;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, reflect, thru, refZ);
			impedanceProfile2.NameOfParameter = "TDD22";
			return impedanceProfile2;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00014F9C File Offset: 0x0001319C
		protected ImpedanceProfile GetImpedanceProfile_Thru_CC(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, FixtureNames fixName)
		{
			double refZ = this.theAFR.SystemZ0 / 2.0;
			double[] freq = fixtureDifferentialThruStandard_0.Freq;
			Complex[] reflect;
			Complex[] thru;
			if (fixName.IsOnLeftSide())
			{
				short num = (short)136773632;
				num = (short)1823638862;
				short num2 = num;
				num = (short)1617986894;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)873922561;
					if (num == 0)
					{
					}
					num = (short)1044054016;
					if (num == 0)
					{
					}
					reflect = fixtureDifferentialThruStandard_0.Scc11;
					thru = fixtureDifferentialThruStandard_0.Scc21;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, reflect, thru, refZ);
					impedanceProfile.NameOfParameter = "TCC11";
					return impedanceProfile;
				}
				}
			}
			reflect = fixtureDifferentialThruStandard_0.Scc22;
			thru = fixtureDifferentialThruStandard_0.Scc12;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, reflect, thru, refZ);
			impedanceProfile2.NameOfParameter = "TCC22";
			return impedanceProfile2;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00015078 File Offset: 0x00013278
		protected ImpedanceProfile GetImpedanceProfile_Thru_SE_p1p2(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, FixtureNames fixName)
		{
			short num = (short)917307393;
			if (num == 0)
			{
			}
			num = (short)1190658048;
			double systemZ = this.theAFR.SystemZ0;
			double[] freq = fixtureDifferentialThruStandard_0.Freq;
			Complex[] reflect;
			Complex[] thru;
			if (fixName.IsOnLeftSide())
			{
				num = (short)1100340962;
				short num2 = num;
				num = (short)292544226;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)415760384;
					if (num == 0)
					{
					}
					reflect = fixtureDifferentialThruStandard_0.S11;
					thru = fixtureDifferentialThruStandard_0.S21;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, reflect, thru, systemZ);
					impedanceProfile.NameOfParameter = "T11";
					return impedanceProfile;
				}
				}
			}
			reflect = fixtureDifferentialThruStandard_0.S22;
			thru = fixtureDifferentialThruStandard_0.S12;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, reflect, thru, systemZ);
			impedanceProfile2.NameOfParameter = "T22";
			return impedanceProfile2;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00015148 File Offset: 0x00013348
		protected ImpedanceProfile GetImpedanceProfile_Thru_SE_p3p4(FixtureDifferentialThruStandard fixtureDifferentialThruStandard_0, FixtureNames fixName)
		{
			short num = (short)2088960000;
			switch (num)
			{
			}
			double systemZ;
			double[] freq;
			Complex[] array;
			Complex[] array2;
			for (;;)
			{
				systemZ = this.theAFR.SystemZ0;
				freq = fixtureDifferentialThruStandard_0.Freq;
				array = null;
				array2 = null;
				num = (short)321323014;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1FF;
					case 1:
						if (array != null)
						{
							num = (short)719126535;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E7;
					case 2:
						if (array2 == null)
						{
							num = (short)377421824;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D1;
					case 3:
						goto IL_1E7;
					case 4:
						num = (short)437780482;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (array2 == null)
						{
							num = (short)4980739;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E9;
					case 6:
						if (fixName.IsOnLeftSide())
						{
							num = (short)1500768067;
							short num3 = num;
							num = (short)674424643;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1FF;
							case 1:
								break;
							default:
								num = (short)1668677632;
								break;
							}
							num = (short)282656768;
							if (num == 0)
							{
							}
							num = (short)1636433929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array = fixtureDifferentialThruStandard_0.S44;
						array2 = fixtureDifferentialThruStandard_0.S34;
						num = (short)1028259841;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)480182277;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (array != null)
						{
							num = (short)1540816900;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FF;
					case 9:
						num = (short)773980161;
						if (num == 0)
						{
						}
						array = fixtureDifferentialThruStandard_0.S33;
						array2 = fixtureDifferentialThruStandard_0.S43;
						num = (short)159842312;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_1D1:
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, array, array2, systemZ);
			impedanceProfile.NameOfParameter = "T33";
			return impedanceProfile;
			IL_1E7:
			return null;
			IL_1E9:
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, array, array2, systemZ);
			impedanceProfile2.NameOfParameter = "T44";
			return impedanceProfile2;
			IL_1FF:
			return null;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00015358 File Offset: 0x00013558
		protected ImpedanceProfile[] GetImpedanceProfile_StdA_OpenOrShort()
		{
			short num = (short)2064742253;
			short num2 = num;
			num = (short)94599021;
			switch (num2 == num)
			{
			default:
				num = (short)910426113;
				if (num == 0)
				{
				}
				num = (short)1584267264;
				num = (short)1272119296;
				if (num == 0)
				{
				}
				return this.GetImpedanceProfile_Std_OpenOrShort(FixtureNames.FixtureA, this.GetStdAOpen(), this.GetStdAShort());
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000153D4 File Offset: 0x000135D4
		protected ImpedanceProfile[] GetImpedanceProfile_Std_OpenOrShort(FixtureNames fixName, FixtureDifferentialReflectStandard openStd, FixtureDifferentialReflectStandard shortStd)
		{
			short num = (short)177405952;
			switch (num)
			{
			default:
			{
				num = (short)1439301633;
				if (num == 0)
				{
				}
				num = (short)710541315;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1266876416;
						num = (short)195996151;
						short num3 = num;
						num = (short)458205687;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_47;
						}
						goto Block_2;
					}
					case 1:
						goto IL_140;
					case 2:
						if (shortStd != null)
						{
							num = (short)15859713;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_135;
					case 3:
						goto IL_44;
					default:
						goto IL_44;
					}
					IL_47:
					num = (short)503513088;
					num2 = (int)((IntPtr)num);
					continue;
					IL_44:
					if (openStd != null)
					{
						goto IL_47;
					}
					num = (short)2133917698;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				num = (short)1092157440;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile_Reflects_DD = this.GetImpedanceProfile_Reflects_DD(openStd);
				impedanceProfile_Reflects_DD.NameOfStd = "Open";
				impedanceProfile_Reflects_DD.NameOfFixture = fixName;
				ImpedanceProfile impedanceProfile_Reflects_CC = this.GetImpedanceProfile_Reflects_CC(openStd);
				impedanceProfile_Reflects_CC.NameOfStd = "Open";
				impedanceProfile_Reflects_CC.NameOfFixture = fixName;
				return new ImpedanceProfile[]
				{
					impedanceProfile_Reflects_DD,
					impedanceProfile_Reflects_CC
				};
				IL_135:
				throw new Exception("OPEN/SHORT Standard is not measured yet.");
				IL_140:
				ImpedanceProfile impedanceProfile_Reflects_DD2 = this.GetImpedanceProfile_Reflects_DD(shortStd);
				impedanceProfile_Reflects_DD2.NameOfStd = "Short";
				impedanceProfile_Reflects_DD2.NameOfFixture = fixName;
				ImpedanceProfile impedanceProfile_Reflects_CC2 = this.GetImpedanceProfile_Reflects_CC(shortStd);
				impedanceProfile_Reflects_CC2.NameOfStd = "Short";
				impedanceProfile_Reflects_CC2.NameOfFixture = fixName;
				return new ImpedanceProfile[]
				{
					impedanceProfile_Reflects_DD2,
					impedanceProfile_Reflects_CC2
				};
			}
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00015564 File Offset: 0x00013764
		protected ImpedanceProfile GetImpedanceProfile_Reflects_DD(FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0)
		{
			short num = (short)1856192188;
			short num2 = num;
			num = (short)843792060;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1035927552;
				if (num == 0)
				{
				}
				num = (short)955318272;
				num = (short)1833238529;
				if (num == 0)
				{
				}
				double[] freq = fixtureDifferentialReflectStandard_0.Freq;
				Complex[] sdd = fixtureDifferentialReflectStandard_0.Sdd11;
				double refZ = this.theAFR.SystemZ0 * 2.0;
				ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, sdd, null, refZ);
				impedanceProfile.NameOfParameter = "TDD11";
				return impedanceProfile;
			}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00015608 File Offset: 0x00013808
		protected ImpedanceProfile GetImpedanceProfile_Reflects_CC(FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard_0)
		{
			short num = (short)2065433408;
			short num2 = num;
			num = (short)1450967872;
			switch (num2 == num)
			{
			default:
			{
				num = (short)862781440;
				if (num == 0)
				{
				}
				num = (short)707461120;
				num = (short)1495924737;
				if (num == 0)
				{
				}
				double[] freq = fixtureDifferentialReflectStandard_0.Freq;
				Complex[] scc = fixtureDifferentialReflectStandard_0.Scc11;
				double refZ = this.theAFR.SystemZ0 / 2.0;
				ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, scc, null, refZ);
				impedanceProfile.NameOfParameter = "TCC11";
				return impedanceProfile;
			}
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000156AC File Offset: 0x000138AC
		protected ImpedanceProfile[] GetImpedanceProfile_Fix_Extracted(FixtureNames fixName, string fixTempFileName, bool theFarEnd = false)
		{
			short num = (short)273612800;
			switch (num)
			{
			}
			ImpedanceProfile impedanceProfile;
			ImpedanceProfile impedanceProfile2;
			for (;;)
			{
				DifferentialFixtureData differentialFixtureData = this.ExtractedFixturesData[fixName];
				double[] freqs = base.Freqs;
				double refZ = this.theAFR.SystemZ0 * 2.0;
				num = (short)1498939408;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					Complex[] reflect;
					Complex[] thru;
					switch (num2)
					{
					case 0:
						if (fixName.IsOnLeftSide())
						{
							num = (short)714539028;
							num2 = (int)((IntPtr)num);
							continue;
						}
						reflect = differentialFixtureData.Sdd11N;
						thru = differentialFixtureData.Sdd21N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
						impedanceProfile.NameOfParameter = "TDD11";
						num = (short)588054546;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (fixName.IsOnLeftSide())
						{
							num = (short)880082954;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] reflect2 = differentialFixtureData.Scc22N;
						Complex[] thru2 = differentialFixtureData.Scc12N;
						double refZ2;
						impedanceProfile2 = base.Transform2Impedance(freqs, reflect2, thru2, refZ2);
						impedanceProfile2.NameOfParameter = "TCC22";
						num = (short)1771896838;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						reflect = differentialFixtureData.Sdd11N;
						thru = differentialFixtureData.Sdd21N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
						impedanceProfile.NameOfParameter = "TDD11";
						num = (short)2121990145;
						if (num == 0)
						{
						}
						num = (short)427884569;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)514326533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C2;
					case 4:
					{
						if (fixName.IsOnLeftSide())
						{
							num = (short)1553661981;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] reflect2 = differentialFixtureData.Scc11N;
						Complex[] thru2 = differentialFixtureData.Scc21N;
						double refZ2;
						impedanceProfile2 = base.Transform2Impedance(freqs, reflect2, thru2, refZ2);
						impedanceProfile2.NameOfParameter = "TCC11";
						num = (short)586219542;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						double refZ2 = this.theAFR.SpecifiedZ0 / 2.0;
						num = (short)2135883785;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 11:
					case 21:
					case 22:
						goto IL_5CD;
					case 7:
						num = (short)718929923;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_222;
					case 9:
						goto IL_2C2;
					case 10:
					{
						Complex[] reflect2 = differentialFixtureData.Scc11N;
						Complex[] thru2 = differentialFixtureData.Scc21N;
						double refZ2;
						impedanceProfile2 = base.Transform2Impedance(freqs, reflect2, thru2, refZ2);
						impedanceProfile2.NameOfParameter = "TCC11";
						num = (short)641925131;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						num = (short)738459648;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (theFarEnd)
						{
							num = (short)1539833863;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C2;
					case 14:
					case 18:
					case 24:
					case 25:
					{
						impedanceProfile.NameOfStd = "Fixture";
						impedanceProfile.NameOfFixture = fixName;
						double refZ2 = this.theAFR.SystemZ0 / 2.0;
						num = (short)2024472589;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						num = (short)492240896;
						num = (short)1904410628;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (theFarEnd)
						{
							num = (short)1615331354;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_222;
					case 17:
						refZ = this.theAFR.SpecifiedZ0 * 2.0;
						num = (short)965345288;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)125042705;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_222;
					case 20:
						goto IL_A5;
					case 23:
						if (theFarEnd)
						{
							num = (short)2085224460;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)290193436;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						num = (short)111345683;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (theFarEnd)
						{
							num = (short)364052495;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1156317185;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (fixName.IsOnLeftSide())
						{
							num = (short)1751121922;
							num2 = (int)((IntPtr)num);
							continue;
						}
						reflect = differentialFixtureData.Sdd22N;
						thru = differentialFixtureData.Sdd12N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
						impedanceProfile.NameOfParameter = "TDD22";
						num = (short)526581774;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
					{
						Complex[] reflect2 = differentialFixtureData.Scc22N;
						Complex[] thru2 = differentialFixtureData.Scc12N;
						double refZ2;
						impedanceProfile2 = base.Transform2Impedance(freqs, reflect2, thru2, refZ2);
						impedanceProfile2.NameOfParameter = "TCC22";
						num = (short)2146808499;
						short num3 = num;
						num = (short)1424601779;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_A5;
						default:
							num = (short)1403781120;
							if (num == 0)
							{
							}
							num = (short)1491271701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_A5:
					reflect = differentialFixtureData.Sdd22N;
					thru = differentialFixtureData.Sdd12N;
					impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
					impedanceProfile.NameOfParameter = "TDD22";
					num = (short)1826816024;
					num2 = (int)((IntPtr)num);
					continue;
					IL_222:
					impedanceProfile = null;
					num = (short)161742871;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2C2:
					impedanceProfile2 = null;
					num = (short)2132803611;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5CD:
			impedanceProfile2.NameOfStd = "Fixture";
			impedanceProfile2.NameOfFixture = fixName;
			return new ImpedanceProfile[]
			{
				impedanceProfile,
				impedanceProfile2
			};
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00015CAC File Offset: 0x00013EAC
		protected override void PrepareFineTuningData()
		{
			short num = (short)51576832;
			switch (num)
			{
			default:
			{
				num = (short)294060041;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						FixtureNames fixName;
						this._fineTuningFixturesData[fixName].Sdd11 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdd11);
						this._fineTuningFixturesData[fixName].Sdd12 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdd12);
						this._fineTuningFixturesData[fixName].Sdd21 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdd21);
						this._fineTuningFixturesData[fixName].Sdd22 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdd22);
						this._fineTuningFixturesData[fixName].Scc11 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scc11);
						this._fineTuningFixturesData[fixName].Scc12 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scc12);
						this._fineTuningFixturesData[fixName].Scc21 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scc21);
						this._fineTuningFixturesData[fixName].Scc22 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scc22);
						num = (short)1016922114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)176685056;
						FixtureNames fixName;
						if (this.ExtractedFixturesData.Contains(fixName))
						{
							goto IL_351;
						}
						goto IL_3A0;
					}
					case 2:
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)474742794;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A0;
					case 3:
						goto IL_33A;
					case 4:
					{
						if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)905183243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this._fineTuningFixturesData = new DifferentialFixtureDataCollection(this.theAFR);
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						this._fineTuningFixturesData.Reset(allMeasuringFixturesNames);
						FixtureNames[] array = allMeasuringFixturesNames;
						num3 = 0;
						num = (short)130220035;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_5FB;
					case 6:
						goto IL_3A0;
					case 7:
					{
						FixtureNames[] array;
						if (num3 >= array.Length)
						{
							num = (short)1048707077;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixName = array[num3];
						num = (short)373686273;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						num = (short)309289784;
						short num4 = num;
						num = (short)381641528;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_351;
						default:
							num = (short)580976640;
							if (num == 0)
							{
								goto IL_33A;
							}
							goto IL_33A;
						}
						break;
					}
					case 10:
					{
						FixtureNames fixName;
						this._fineTuningFixturesData[fixName].SE11 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE11);
						this._fineTuningFixturesData[fixName].SE12 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE12);
						this._fineTuningFixturesData[fixName].SE21 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE21);
						this._fineTuningFixturesData[fixName].SE22 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE22);
						this._fineTuningFixturesData[fixName].SE33 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE33);
						this._fineTuningFixturesData[fixName].SE34 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE34);
						this._fineTuningFixturesData[fixName].SE43 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE43);
						this._fineTuningFixturesData[fixName].SE44 = co.a<Complex>(this.ExtractedFixturesData[fixName].SE44);
						this._fineTuningFixturesData[fixName].Sdc11 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdc11);
						this._fineTuningFixturesData[fixName].Sdc12 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdc12);
						this._fineTuningFixturesData[fixName].Sdc21 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdc21);
						this._fineTuningFixturesData[fixName].Sdc22 = co.a<Complex>(this.ExtractedFixturesData[fixName].Sdc22);
						this._fineTuningFixturesData[fixName].Scd11 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scd11);
						this._fineTuningFixturesData[fixName].Scd12 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scd12);
						this._fineTuningFixturesData[fixName].Scd21 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scd21);
						this._fineTuningFixturesData[fixName].Scd22 = co.a<Complex>(this.ExtractedFixturesData[fixName].Scd22);
						num = (short)907345926;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						return;
					case 12:
						num = (short)662962180;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)1958674444;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_33A:
					num = (short)1297547271;
					num2 = (int)((IntPtr)num);
					continue;
					IL_351:
					num = (short)40304640;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A0:
					num3++;
					num = (short)1239547912;
					num2 = (int)((IntPtr)num);
				}
				IL_5FB:
				num = (short)556793857;
				if (num == 0)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000162C8 File Offset: 0x000144C8
		protected override void PrepareFineTuningNormData()
		{
			short num = (short)999030784;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_A2;
				case 1:
					num = (short)2061303809;
					if (num == 0)
					{
					}
					if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
					{
						goto IL_DB;
					}
					break;
				case 2:
					goto IL_2C;
				case 3:
					num = (short)1377632257;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_A2;
				}
				IL_62:
				num = (short)63111168;
				num = (short)590610434;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2C:
				num = (short)513553006;
				short num3 = num;
				num = (short)1917465198;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_62;
				}
				break;
				IL_A2:
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					goto IL_2C;
				}
				num = (short)2072248323;
				num2 = (int)((IntPtr)num);
			}
			goto IL_10C;
			IL_DB:
			this.theAFR.GetAllMeasuringFixturesNames();
			this.FixtureLengthRotation(this._fineTuningFixturesData);
			this.RenormalizePortZ(this._fineTuningFixturesData);
			this.SaveFixturesToTempFiles(this._fineTuningFixturesData);
			return;
			IL_10C:
			num = (short)71434240;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000163F4 File Offset: 0x000145F4
		protected override void FillFineTuningNormData(FixtureNames fixtureName, out List<Complex[]> fixtureDataNoDC, out List<Complex[]> fixDutFixtureDataNoDC, out List<double> freqDataNoDC)
		{
			for (;;)
			{
				fixtureDataNoDC = new List<Complex[]>();
				fixDutFixtureDataNoDC = new List<Complex[]>();
				freqDataNoDC = new List<double>();
				short num = (short)1211170819;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_3FF;
					case 1:
						return;
					case 2:
						return;
					case 3:
						num = (short)587268097;
						if (num == 0)
						{
						}
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1596325892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						num = (short)249757696;
						num = (short)1778581509;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)1582956551;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1699872776;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						return;
					case 7:
						return;
					case 8:
						if (!this.theAFR.CalculatedFixtureChars.Contains(fixtureName))
						{
							num = (short)1176633345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)341966848;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					case 12:
						num = (short)1082851341;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						num = (short)340844971;
						short num3 = num;
						num = (short)1055383979;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3FF;
						default:
						{
							num = (short)446824448;
							if (num == 0)
							{
							}
							if (!this.ExtractedFixturesData.Contains(fixtureName))
							{
								num = (short)1847984139;
								num2 = (int)((IntPtr)num);
								continue;
							}
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S11);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S12);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S13);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S14);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S21);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S22);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S23);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S24);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S31);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S32);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S33);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S34);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S41);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S42);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S43);
							fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S44);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S11);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S12);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S13);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S14);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S21);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S22);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S23);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S24);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S31);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S32);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S33);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S34);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S41);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S42);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S43);
							fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S44);
							freqDataNoDC = new List<double>(base.Freqs.Length);
							int num4 = 0;
							num = (short)2129395724;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 11:
						return;
					case 13:
					{
						int num4;
						if (num4 >= base.Freqs.Length)
						{
							num = (short)1352466434;
							num2 = (int)((IntPtr)num);
							continue;
						}
						freqDataNoDC.Add(base.Freqs[num4] * 1000000.0);
						num4++;
						num = (short)637992969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_3FF:
					if (!this._fineTuningFixturesData.Contains(fixtureName))
					{
						num = (short)354746374;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)2144010250;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00016968 File Offset: 0x00014B68
		protected override void SaveFineTuningNormData(FixtureNames fixtureName, List<Complex[]> fixDutFixtureDataNoDC)
		{
			short num = (short)2134376448;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
					return;
				case 3:
					if (!this._fineTuningFixturesData.Contains(fixtureName))
					{
						num = (short)1206714376;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)71761924;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (!this.ExtractedFixturesData.Contains(fixtureName))
					{
						num = (short)630718465;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_197;
				case 5:
					num = (short)1193148425;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (!this.theAFR.CalculatedFixtureChars.Contains(fixtureName))
					{
						num = (short)1086128135;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)59572227;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					return;
				case 8:
					return;
				case 9:
				{
					if (UserSettings.Instance.Tweaks.IsFineTuningEnabled)
					{
						num = (short)1370750982;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1799314714;
					short num3 = num;
					num = (short)1220369690;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1036779520;
						num = (short)1220018176;
						if (num == 0)
						{
						}
						num = (short)134283266;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					break;
				}
				num = (short)1015545861;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_197:
			num = (short)1676148737;
			if (num == 0)
			{
			}
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(this.theAFR.SystemZ0);
			sparameterDataSet.c(new DutPortsMapping(4));
			sparameterDataSet.a(base.Freqs, "MHz");
			sparameterDataSet.a(new c6("S11", fixDutFixtureDataNoDC[0]), false);
			sparameterDataSet.a(new c6("S12", fixDutFixtureDataNoDC[1]), false);
			sparameterDataSet.a(new c6("S13", fixDutFixtureDataNoDC[2]), false);
			sparameterDataSet.a(new c6("S14", fixDutFixtureDataNoDC[3]), false);
			sparameterDataSet.a(new c6("S21", fixDutFixtureDataNoDC[4]), false);
			sparameterDataSet.a(new c6("S22", fixDutFixtureDataNoDC[5]), false);
			sparameterDataSet.a(new c6("S23", fixDutFixtureDataNoDC[6]), false);
			sparameterDataSet.a(new c6("S24", fixDutFixtureDataNoDC[7]), false);
			sparameterDataSet.a(new c6("S31", fixDutFixtureDataNoDC[8]), false);
			sparameterDataSet.a(new c6("S32", fixDutFixtureDataNoDC[9]), false);
			sparameterDataSet.a(new c6("S33", fixDutFixtureDataNoDC[10]), false);
			sparameterDataSet.a(new c6("S34", fixDutFixtureDataNoDC[11]), false);
			sparameterDataSet.a(new c6("S41", fixDutFixtureDataNoDC[12]), false);
			sparameterDataSet.a(new c6("S42", fixDutFixtureDataNoDC[13]), false);
			sparameterDataSet.a(new c6("S43", fixDutFixtureDataNoDC[14]), false);
			sparameterDataSet.a(new c6("S44", fixDutFixtureDataNoDC[15]), false);
			string temporaryFilePathOf = base.GetTemporaryFilePathOf(fixtureName, "");
			base.SaveFixtureFiles_ts10(temporaryFilePathOf, sparameterDataSet, FDYDataFormats.RI);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00016CF4 File Offset: 0x00014EF4
		protected override void RenormalizePortZ(object object_0 = null)
		{
			short num = (short)1879179264;
			switch (num)
			{
			default:
			{
				num = (short)1222246403;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					FixtureNames[] array;
					DifferentialFixtureDataCollection differentialFixtureDataCollection;
					switch (num2)
					{
					case 0:
					{
						if (num3 >= array.Length)
						{
							num = (short)115998726;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames = array[num3];
						num = (short)1918173194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_D6;
					case 2:
					{
						FixtureNames fixtureNames;
						DifferentialFixtureData differentialFixtureData = differentialFixtureDataCollection[fixtureNames];
						differentialFixtureData.Sdd11N = co.a<Complex>(differentialFixtureData.Sdd11);
						differentialFixtureData.Sdd12N = co.a<Complex>(differentialFixtureData.Sdd12);
						differentialFixtureData.Sdd21N = co.a<Complex>(differentialFixtureData.Sdd21);
						differentialFixtureData.Sdd22N = co.a<Complex>(differentialFixtureData.Sdd22);
						differentialFixtureData.Scc11N = co.a<Complex>(differentialFixtureData.Scc11);
						differentialFixtureData.Scc12N = co.a<Complex>(differentialFixtureData.Scc12);
						differentialFixtureData.Scc21N = co.a<Complex>(differentialFixtureData.Scc21);
						differentialFixtureData.Scc22N = co.a<Complex>(differentialFixtureData.Scc22);
						this.RenormalizePortZ_MixMode(differentialFixtureDataCollection, fixtureNames);
						num = (short)220069892;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_1A9;
					case 4:
						break;
					case 5:
						goto IL_189;
					case 6:
						return;
					case 7:
					case 12:
						num = (short)1630076928;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						FixtureNames fixtureNames;
						if (this.theAFR.Worker.ImpedanceIterationFixtureName == fixtureNames)
						{
							num = (short)1217565069;
							short num4 = num;
							num = (short)1002213773;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_189;
							default:
								num = (short)1027604480;
								if (num == 0)
								{
								}
								num = (short)1670709249;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						break;
					}
					case 9:
					{
						FixtureNames fixtureNames;
						if (this.theAFR.CalculatedFixtureChars.Contains(fixtureNames))
						{
							num = (short)1166213125;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
						if (this.theAFR.Worker.ImpedanceIterationIsOngoing)
						{
							num = (short)1416364043;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D6;
					case 11:
						num = (short)507314184;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						num = (short)359923713;
						if (num == 0)
						{
						}
						FixtureNames fixtureNames;
						if (differentialFixtureDataCollection.Contains(fixtureNames))
						{
							num = (short)100990978;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_1A9;
					}
					num3++;
					num = (short)682229772;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D6:
					num = (short)755105801;
					num2 = (int)((IntPtr)num);
					continue;
					IL_189:
					num = (short)1895301120;
					num = (short)1467416589;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A9:
					FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
					differentialFixtureDataCollection = (((DifferentialFixtureDataCollection)object_0) ?? this.ExtractedFixturesData);
					array = allMeasuringFixturesNames;
					num3 = 0;
					num = (short)834469895;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00017000 File Offset: 0x00015200
		protected void RenormalizePortZ_MixMode(DifferentialFixtureDataCollection fixturesData, FixtureNames fname)
		{
			short num = (short)113770496;
			switch (num)
			{
			default:
			{
				num = (short)190971904;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						num = (short)874643457;
						if (num == 0)
						{
						}
						if (!fixturesData.Contains(fname))
						{
							num = (short)1519190018;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_107;
					case 2:
						return;
					case 3:
						return;
					}
					if (!this.theAFR.CalculatedFixtureChars.Contains(fname))
					{
						num = (short)1459159043;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)2010037894;
						short num3 = num;
						num = (short)1513406086;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)442433536;
							if (num == 0)
							{
							}
							num = (short)874708992;
							num = (short)439812097;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
				IL_107:
				DifferentialFixtureData differentialFixtureData = fixturesData[fname];
				Complex[] sdd11N = differentialFixtureData.Sdd11N;
				Complex[] sdd12N = differentialFixtureData.Sdd12N;
				Complex[] sdd21N = differentialFixtureData.Sdd21N;
				Complex[] sdd22N = differentialFixtureData.Sdd22N;
				Complex[] scc11N = differentialFixtureData.Scc11N;
				Complex[] scc12N = differentialFixtureData.Scc12N;
				Complex[] scc21N = differentialFixtureData.Scc21N;
				Complex[] scc22N = differentialFixtureData.Scc22N;
				this.RenormalizePortZ_MixMode(fname, sdd11N, sdd12N, sdd21N, sdd22N, scc11N, scc12N, scc21N, scc22N);
				return;
			}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0001716C File Offset: 0x0001536C
		protected void RenormalizePortZ_MixMode(FixtureNames fname, Complex[] dd11, Complex[] dd12, Complex[] dd21, Complex[] dd22, Complex[] cc11, Complex[] cc12, Complex[] cc21, Complex[] cc22)
		{
			short num = (short)945487872;
			switch (num)
			{
			}
			double num2;
			for (;;)
			{
				num2 = this.theAFR.SystemZ0;
				num = (short)1748762624;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
						{
							num = (short)1729888261;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1829044228;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						num2 = this.theAFR.SpecifiedZ0;
						num = (short)1825701896;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					case 3:
					case 8:
					case 9:
						goto IL_268;
					case 4:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1335230465;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1782382598;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num2 = this.theAFR.SystemZ0;
						num = (short)1315307529;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						num = (short)127533057;
						if (num == 0)
						{
						}
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1840840711;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double zdiffFDUT = this.theAFR.CalculatedFixtureChars[fname].ZDiffFDUT;
						double zcomFDUT = this.theAFR.CalculatedFixtureChars[fname].ZComFDUT;
						num2 = (zdiffFDUT / 2.0 + zcomFDUT * 2.0) / 2.0;
						num = (short)317591347;
						short num4 = num;
						num = (short)292294451;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)689569792;
							if (num == 0)
							{
							}
							num = (short)1821966336;
							num = (short)1804075010;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					{
						double zdiff = this.theAFR.CalculatedFixtureChars[fname].ZDiff;
						double zcomn = this.theAFR.CalculatedFixtureChars[fname].Zcomn;
						num2 = (zdiff / 2.0 + zcomn * 2.0) / 2.0;
						num = (short)1438973955;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			IL_268:
			double zDDafter = num2 * 2.0;
			double zCCafter = num2 / 2.0;
			this.RenormalizePortZ_MixMode(fname, zDDafter, dd11, dd12, dd21, dd22, zCCafter, cc11, cc12, cc21, cc22);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00017410 File Offset: 0x00015610
		protected void RenormalizePortZ_MixMode0(FixtureNames fname, double zDDafter, Complex[] dd11, Complex[] dd12, Complex[] dd21, Complex[] dd22, double zCCafter, Complex[] cc11, Complex[] cc12, Complex[] cc21, Complex[] cc22)
		{
			double zcomn;
			for (;;)
			{
				double zdiff = this.theAFR.CalculatedFixtureChars[fname].ZDiff;
				short num = (short)445317124;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (Math.Abs(zcomn - zCCafter) <= 5E-324)
						{
							return;
						}
						num = (short)1581265443;
						short num3 = num;
						num = (short)56963619;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_10F;
						default:
							num = (short)222298113;
							if (num == 0)
							{
							}
							num = (short)1414266880;
							if (num == 0)
							{
							}
							num = (short)696844298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						AFRWorker.PortZ2Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)1238499336;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (fname.IsOnLeftSide())
						{
							num = (short)619839495;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1549860877;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
						if (Math.Abs(zdiff - zDDafter) > 5E-324)
						{
							num = (short)1746599941;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9D;
					case 5:
						goto IL_10F;
					case 6:
					case 8:
						goto IL_9D;
					case 7:
						goto IL_28D;
					case 9:
						num = (short)1510146048;
						AFRWorker.PortZ1Transform(zcomn, zCCafter, cc11, cc12, cc21, cc22);
						num = (short)1349648387;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)438370306;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (fname.IsOnRightSide())
						{
							num = (short)2025848844;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9D;
					case 12:
						AFRWorker.PortZ1Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)1660747782;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (fname.IsOnRightSide())
						{
							num = (short)1136066569;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 14:
						if (fname.IsOnLeftSide())
						{
							num = (short)164691969;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)823394315;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_9D:
					zcomn = this.theAFR.CalculatedFixtureChars[fname].Zcomn;
					num = (short)1271529472;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10F:
					num = (short)1260126222;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_28D:
			AFRWorker.PortZ2Transform(zcomn, zCCafter, cc11, cc12, cc21, cc22);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000176BC File Offset: 0x000158BC
		protected void RenormalizePortZ_MixMode(FixtureNames fname, double zDDafter, Complex[] dd11, Complex[] dd12, Complex[] dd21, Complex[] dd22, double zCCafter, Complex[] cc11, Complex[] cc12, Complex[] cc21, Complex[] cc22)
		{
			double zcomn2;
			for (;;)
			{
				double zdiff = this.theAFR.CalculatedFixtureChars[fname].ZDiff;
				short num = (short)1650655241;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 5:
					case 10:
					case 19:
					case 30:
					case 38:
						goto IL_06;
					case 1:
						num = (short)216793124;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_48F;
					case 3:
						if (fname.IsOnLeftSide())
						{
							num = (short)2114322450;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)301203464;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						AFRWorker.PortZ1Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)1931608094;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)978190338;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 7:
					{
						double zcomn = this.theAFR.CalculatedFixtureChars[fname].ZComn0;
						double zcomFDUT = this.theAFR.CalculatedFixtureChars[fname].ZComFDUT;
						num = (short)1288372255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (fname.IsOnRightSide())
						{
							num = (short)198311960;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 9:
						if (Math.Abs(zdiff - zDDafter) <= 5E-324)
						{
							num = (short)608763921;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8B;
					case 11:
						if (Math.Abs(zcomn2 - zCCafter) <= 5E-324)
						{
							num = (short)313655330;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_48F;
					case 12:
						if (fname.IsOnRightSide())
						{
							num = (short)758906881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_06;
					case 13:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)44236823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_688;
					case 14:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)818282516;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ2Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)1483079680;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_699;
					case 16:
						if (UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							num = (short)1572732932;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ1Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)2051538949;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						num = (short)187039765;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						num = (short)703660045;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						double zdiff2 = this.theAFR.CalculatedFixtureChars[fname].ZDiff0;
						double zdiffFDUT = this.theAFR.CalculatedFixtureChars[fname].ZDiffFDUT;
						num = (short)350879773;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)670498851;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_06;
					case 22:
						if (fname.IsOnLeftSide())
						{
							num = (short)665911323;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1579417612;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					{
						double zcomn3 = this.theAFR.CalculatedFixtureChars[fname].ZComn0;
						double zcomFDUT2 = this.theAFR.CalculatedFixtureChars[fname].ZComFDUT;
						num = (short)1068892186;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num = (short)561119260;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						AFRWorker.PortZ2Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)1454374950;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							num = (short)1254096928;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6AA;
					case 27:
						num = (short)1040711694;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)27787271;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1597833216;
						AFRWorker.PortZ1Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
						num = (short)1524891685;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						if (UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							num = (short)1061486617;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ2Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)19464211;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						if (!UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							goto IL_6BB;
						}
						num = (short)637196181;
						short num3 = num;
						num = (short)1617876885;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)184745984;
							if (num == 0)
							{
							}
							num = (short)1577320463;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 32:
						goto IL_6CC;
					case 33:
					{
						double zdiff3 = this.theAFR.CalculatedFixtureChars[fname].ZDiff0;
						double zdiffFDUT2 = this.theAFR.CalculatedFixtureChars[fname].ZDiffFDUT;
						num = (short)530776080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						num = (short)196345862;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						num = (short)709951489;
						if (num == 0)
						{
							goto IL_8B;
						}
						goto IL_8B;
					case 36:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1861091361;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ1Transform(zdiff, zDDafter, dd11, dd12, dd21, dd22);
						num = (short)793903114;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						return;
					}
					break;
					IL_06:
					zcomn2 = this.theAFR.CalculatedFixtureChars[fname].Zcomn;
					num = (short)1231749131;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8B:
					num = (short)663224342;
					num2 = (int)((IntPtr)num);
					continue;
					IL_48F:
					num = (short)939851779;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_688:
			AFRWorker.PortZ2Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
			return;
			IL_699:
			AFRWorker.PortZ1Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
			return;
			IL_6AA:
			AFRWorker.PortZ2Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
			return;
			IL_6BB:
			AFRWorker.PortZ1Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
			return;
			IL_6CC:
			AFRWorker.PortZ2Transform(zcomn2, zCCafter, cc11, cc12, cc21, cc22);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00017DA8 File Offset: 0x00015FA8
		protected override void FixtureLengthRotation(object object_0 = null)
		{
			short num = (short)1955971726;
			short num2 = num;
			num = (short)904577678;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_346:
				num = (short)2129133574;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)843579392;
				if (num == 0)
				{
				}
				num = (short)1687158784;
				switch (num)
				{
				case 0:
					goto IL_318;
				default:
					goto IL_318;
				}
				break;
			}
			CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
			int num5;
			CalculatedFixtureCharacteristics[] array;
			for (;;)
			{
				IL_63:
				num = (short)192282625;
				if (num == 0)
				{
				}
				DifferentialFixtureData differentialFixtureData;
				List<Complex[]> singleEndedData;
				DifferentialFixtureData differentialFixtureData2;
				switch (num3)
				{
				case 0:
				case 2:
					num = (short)1728708617;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
				case 8:
					differentialFixtureData.SetSingleEndedData(singleEndedData);
					num = (short)1290862597;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					double calculatedFixturelength = calculatedFixtureCharacteristics.CalculatedFixturelength;
					double editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
					double num4 = calculatedFixturelength - editedFixtureLength;
					num = (short)1196163083;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				{
					double num4;
					singleEndedData = AFRWorker.RotationOnPort1(num4, base.Freqs, differentialFixtureData.Sdd11, differentialFixtureData.Sdd12, differentialFixtureData.Sdd21, differentialFixtureData.Sdd22, differentialFixtureData.Scc11, differentialFixtureData.Scc12, differentialFixtureData.Scc21, differentialFixtureData.Scc22);
					num = (short)80347137;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					goto IL_211;
				case 6:
					if (calculatedFixtureCharacteristics.FixtureLengthChanged)
					{
						num = (short)1645477891;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_211;
				case 7:
				{
					FixtureNames fixtureName = calculatedFixtureCharacteristics.FixtureName;
					num = (short)1210515470;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 9:
					if (num5 >= array.Length)
					{
						num = (short)2134835210;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_342;
				case 10:
					return;
				case 11:
				{
					num = (short)1087963136;
					double num4;
					if (Math.Abs(num4) > 5E-324)
					{
						num = (short)277217287;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_211;
				}
				case 12:
					goto IL_2D7;
				case 13:
				{
					FixtureNames fixtureName;
					if (fixtureName == FixtureNames.FixtureB)
					{
						num = (short)2021457924;
						num3 = (int)((IntPtr)num);
						continue;
					}
					double num4;
					singleEndedData = AFRWorker.RotationOnPort2(num4, base.Freqs, differentialFixtureData.Sdd11, differentialFixtureData.Sdd12, differentialFixtureData.Sdd21, differentialFixtureData.Sdd22, differentialFixtureData.Scc11, differentialFixtureData.Scc12, differentialFixtureData.Scc21, differentialFixtureData.Scc22);
					num = (short)89194504;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 14:
				{
					DifferentialFixtureDataCollection differentialFixtureDataCollection = (DifferentialFixtureDataCollection)object_0;
					if (differentialFixtureDataCollection == null)
					{
						num = (short)121110540;
						num3 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixtureName;
					if ((differentialFixtureData2 = differentialFixtureDataCollection[fixtureName]) == null)
					{
						goto IL_2D7;
					}
					goto IL_2FC;
				}
				case 15:
				{
					FixtureNames fixtureName;
					differentialFixtureData2 = this.ExtractedFixturesData[fixtureName];
					goto IL_2FC;
				}
				}
				break;
				IL_211:
				num5++;
				num = (short)1994522624;
				num3 = (int)((IntPtr)num);
				continue;
				IL_2D7:
				num = (short)1072758799;
				num3 = (int)((IntPtr)num);
				continue;
				IL_2FC:
				differentialFixtureData = differentialFixtureData2;
				singleEndedData = null;
				num = (short)480903181;
				num3 = (int)((IntPtr)num);
			}
			goto IL_318;
			IL_342:
			calculatedFixtureCharacteristics = array[num5];
			goto IL_346;
			IL_318:
			array = this.theAFR.CalculatedFixtureChars.ToArray();
			num5 = 0;
			num = (short)435159042;
			num3 = (int)((IntPtr)num);
			goto IL_63;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00018114 File Offset: 0x00016314
		public override void DeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)1788319565;
			short num2 = num;
			num = (short)1807718221;
			switch (num2 == num)
			{
			default:
				num = (short)1222770688;
				if (num == 0)
				{
				}
				num = (short)673972225;
				if (num == 0)
				{
				}
				num = (short)271712256;
				pnaSession_0.DeembedChannelS4P(args);
				return;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00018184 File Offset: 0x00016384
		public override void UndoDeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)305209842;
			short num2 = num;
			num = (short)748560882;
			switch (num2 == num)
			{
			default:
				num = (short)1645543425;
				if (num == 0)
				{
				}
				num = (short)693239808;
				if (num == 0)
				{
				}
				num = (short)123666432;
				pnaSession_0.UndoDeembedChannelS4P(args);
				return;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000181F4 File Offset: 0x000163F4
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00018264 File Offset: 0x00016464
		public override string ThruStdFileExtension
		{
			get
			{
				short num = (short)1520173057;
				if (num == 0)
				{
				}
				num = (short)2135260206;
				short num2 = num;
				num = (short)652311598;
				switch (num2 == num)
				{
				default:
					num = (short)757661696;
					if (num == 0)
					{
					}
					num = (short)1327824896;
					return this.string_0;
				}
			}
			set
			{
				short num = (short)1725193792;
				short num2 = num;
				num = (short)1979473472;
				switch (num2 == num)
				{
				default:
					num = (short)746389505;
					if (num == 0)
					{
					}
					num = (short)576258048;
					if (num == 0)
					{
					}
					num = (short)1092091904;
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000182D4 File Offset: 0x000164D4
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00018344 File Offset: 0x00016544
		public static string PrevThruStdFileExtension
		{
			get
			{
				short num = (short)1430126593;
				if (num == 0)
				{
				}
				num = (short)2106243753;
				short num2 = num;
				num = (short)534887081;
				switch (num2 == num)
				{
				default:
					num = (short)1022951424;
					if (num == 0)
					{
					}
					num = (short)625999872;
					return AFRDifferentialWorker.string_1;
				}
			}
			set
			{
				short num = (short)758536680;
				short num2 = num;
				num = (short)1479694824;
				switch (num2 == num)
				{
				default:
					num = (short)666763265;
					if (num == 0)
					{
					}
					num = (short)181927936;
					if (num == 0)
					{
					}
					num = (short)151257088;
					AFRDifferentialWorker.string_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000183B4 File Offset: 0x000165B4
		public override string ThruStdFileFilter
		{
			get
			{
				short num = (short)1194694252;
				short num2 = num;
				num = (short)1709545068;
				switch (num2 == num)
				{
				default:
					num = (short)1112145920;
					if (num == 0)
					{
					}
					num = (short)1224802305;
					if (num == 0)
					{
					}
					num = (short)1865613312;
					return "S4P Files (*.s4p)|*.s4p|Citifile Files (*.cti;*.cit)|*.cti;*.cit|TS Files(*.ts)|*.ts|SNP Files (*.s*p)|*.s*p";
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00018424 File Offset: 0x00016624
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00018494 File Offset: 0x00016694
		public override string ReflectStdFileExtension
		{
			get
			{
				short num = (short)133132234;
				short num2 = num;
				num = (short)680685514;
				switch (num2 == num)
				{
				default:
					num = (short)991952896;
					if (num == 0)
					{
					}
					num = (short)447545345;
					if (num == 0)
					{
					}
					num = (short)697368576;
					return this.string_2;
				}
			}
			set
			{
				short num = (short)138547525;
				short num2 = num;
				num = (short)1964052805;
				switch (num2 == num)
				{
				default:
					num = (short)53805057;
					if (num == 0)
					{
					}
					num = (short)2071265280;
					if (num == 0)
					{
					}
					num = (short)2129526784;
					this.string_2 = value;
					return;
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00018504 File Offset: 0x00016704
		public override string ReflectStdFileFilter
		{
			get
			{
				short num = (short)1612788017;
				short num2 = num;
				num = (short)1136144689;
				switch (num2 == num)
				{
				default:
					num = (short)911081472;
					if (num == 0)
					{
					}
					num = (short)299499521;
					if (num == 0)
					{
					}
					num = (short)1745289216;
					return "S2P Files (*.s2p)|*.s2p|Citifile Files (*.cti;*.cit)|*.cti;*.cit|TS Files(*.ts)|*.ts|SNP Files (*.s*p)|*.s*p";
				}
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00018574 File Offset: 0x00016774
		public override void SaveFixturesToTempFiles(object object_0 = null)
		{
			short num = (short)779943937;
			if (num == 0)
			{
			}
			num = (short)1255550606;
			short num2 = num;
			num = (short)747449998;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_504:
				num = (short)950009863;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)1345257472;
				if (num == 0)
				{
				}
				num = (short)160628736;
				switch (num)
				{
				case 0:
					goto IL_4DB;
				default:
					goto IL_4DB;
				}
				break;
			}
			FixtureNames fixtureNames;
			int num4;
			FixtureNames[] allMeasuringFixturesNames;
			for (;;)
			{
				IL_74:
				DifferentialFixtureData differentialFixtureData;
				DifferentialFixtureData differentialFixtureData2;
				DifferentialFixtureDataCollection differentialFixtureDataCollection;
				switch (num3)
				{
				case 0:
					differentialFixtureData = this.ExtractedFixturesData[fixtureNames];
					goto IL_F8;
				case 1:
				case 2:
					num = (short)1886846989;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					List<Complex> list = differentialFixtureData2.S11.Where(new Func<Complex, bool>(AFRDifferentialWorker.<>c.<>9.method_16)).ToList<Complex>();
					list.AddRange(differentialFixtureData2.S12.Where(new Func<Complex, bool>(AFRDifferentialWorker.<>c.<>9.method_17)).ToList<Complex>());
					if (list.Count<Complex>() > 0)
					{
						num = (short)2003173382;
						num3 = (int)((IntPtr)num);
						continue;
					}
					SParameterDataSet sparameterDataSet = new SParameterDataSet();
					sparameterDataSet.a(this.theAFR.SystemZ0);
					sparameterDataSet.c(new DutPortsMapping(4));
					sparameterDataSet.a(base.Freqs, "MHz");
					sparameterDataSet.a(new c6("S11", differentialFixtureData2.S11), false);
					sparameterDataSet.a(new c6("S12", differentialFixtureData2.S12), false);
					sparameterDataSet.a(new c6("S13", differentialFixtureData2.S13), false);
					sparameterDataSet.a(new c6("S14", differentialFixtureData2.S14), false);
					sparameterDataSet.a(new c6("S21", differentialFixtureData2.S21), false);
					sparameterDataSet.a(new c6("S22", differentialFixtureData2.S22), false);
					sparameterDataSet.a(new c6("S23", differentialFixtureData2.S23), false);
					sparameterDataSet.a(new c6("S24", differentialFixtureData2.S24), false);
					sparameterDataSet.a(new c6("S31", differentialFixtureData2.S31), false);
					sparameterDataSet.a(new c6("S32", differentialFixtureData2.S32), false);
					sparameterDataSet.a(new c6("S33", differentialFixtureData2.S33), false);
					sparameterDataSet.a(new c6("S34", differentialFixtureData2.S34), false);
					sparameterDataSet.a(new c6("S41", differentialFixtureData2.S41), false);
					sparameterDataSet.a(new c6("S42", differentialFixtureData2.S42), false);
					sparameterDataSet.a(new c6("S43", differentialFixtureData2.S43), false);
					sparameterDataSet.a(new c6("S44", differentialFixtureData2.S44), false);
					num = (short)323944457;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					if (differentialFixtureDataCollection == null)
					{
						num = (short)2047672335;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)505413646;
					num3 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)675086348;
					num3 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_51B;
				case 7:
					if (this.theAFR.Worker.ImpedanceIterationIsOngoing)
					{
						num = (short)275185669;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1C0;
				case 8:
					goto IL_1C0;
				case 9:
				{
					string temporaryFilePathOf = base.GetTemporaryFilePathOf(fixtureNames, (differentialFixtureDataCollection != null) ? AFRWorker.FINE_TUNING_FIXTURE_FILE_SUFFIX : "");
					SParameterDataSet sparameterDataSet;
					base.SaveFixtureFiles_ts10(temporaryFilePathOf, sparameterDataSet, FDYDataFormats.RI);
					num = (short)881721354;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 10:
					goto IL_16B;
				case 11:
					return;
				case 12:
					if (this.theAFR.Worker.ImpedanceIterationFixtureName == fixtureNames)
					{
						num = (short)1586429952;
						num = (short)962265096;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16B;
				case 13:
					if (num4 >= allMeasuringFixturesNames.Length)
					{
						num = (short)680198155;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_500;
				case 14:
					if ((differentialFixtureData = differentialFixtureDataCollection[fixtureNames]) != null)
					{
						goto IL_F8;
					}
					goto IL_C5;
				case 15:
					num = (short)1841430544;
					num3 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_C5;
				}
				break;
				IL_C5:
				num = (short)872284160;
				num3 = (int)((IntPtr)num);
				continue;
				IL_F8:
				differentialFixtureData2 = differentialFixtureData;
				differentialFixtureData2.MixMode2SingleEnded();
				num = (short)126091267;
				num3 = (int)((IntPtr)num);
				continue;
				IL_16B:
				num4++;
				num = (short)1419378690;
				num3 = (int)((IntPtr)num);
				continue;
				IL_1C0:
				differentialFixtureDataCollection = (DifferentialFixtureDataCollection)object_0;
				num = (short)1923743748;
				num3 = (int)((IntPtr)num);
			}
			goto IL_4DB;
			IL_500:
			fixtureNames = allMeasuringFixturesNames[num4];
			goto IL_504;
			IL_51B:
			throw new Exception("Failed to generate valid AFR results. Please check the loaded data or measurements.");
			IL_4DB:
			allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
			num4 = 0;
			num = (short)645398529;
			num3 = (int)((IntPtr)num);
			goto IL_74;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00018AA8 File Offset: 0x00016CA8
		protected override bool MeasuredPortZSameAsSystemZ0ForAllPorts
		{
			get
			{
				short num = (short)1919221760;
				switch (num)
				{
				}
				for (;;)
				{
					double systemZ = this.theAFR.SystemZ0;
					double num2 = systemZ * 2.0;
					double num3 = systemZ / 2.0;
					CalculatedFixtureCharacteristicsCollection calculatedFixtureChars = this.theAFR.CalculatedFixtureChars;
					int num4 = 0;
					num = (short)458883078;
					int num5 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num5)
						{
						case 0:
							return true;
						case 1:
							return false;
						case 2:
							goto IL_69;
						case 3:
							if (Math.Abs(num3 - calculatedFixtureChars[num4].Zcomn) > 5E-324)
							{
								num = (short)1364131841;
								num5 = (int)((IntPtr)num);
								continue;
							}
							num4++;
							num = (short)716242946;
							num5 = (int)((IntPtr)num);
							continue;
						case 4:
							return false;
						case 5:
							goto IL_C2;
						case 6:
							num = (short)257359873;
							if (num == 0)
							{
								goto IL_69;
							}
							goto IL_69;
						case 7:
							if (num4 >= calculatedFixtureChars.Count)
							{
								num = (short)1531838464;
								num5 = (int)((IntPtr)num);
								continue;
							}
							num = (short)714801157;
							num5 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_69:
						num = (short)850988486;
						short num6 = num;
						num = (short)1081347526;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_C2:
							if (Math.Abs(num2 - calculatedFixtureChars[num4].ZDiff) > 5E-324)
							{
								num = (short)629604352;
								num = (short)1046806532;
								num5 = (int)((IntPtr)num);
							}
							else
							{
								num = (short)46071811;
								num5 = (int)((IntPtr)num);
							}
							break;
						default:
							num = (short)2041577472;
							if (num == 0)
							{
							}
							num = (short)1570963463;
							num5 = (int)((IntPtr)num);
							break;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00018C80 File Offset: 0x00016E80
		public override string[] SaveFixtureFiles(string folder, string baseName, DataFileTypes fileType, FDYDataFormats dataFmt, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)461635584;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				list = new List<string>(allMeasuringFixturesNames.Length);
				FixtureNames[] array = allMeasuringFixturesNames;
				int num2 = 0;
				num = (short)690552847;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureNames fixName;
					SParameterDataSet sparameterDataSet;
					double num5;
					double num7;
					double num9;
					double num11;
					switch (num3)
					{
					case 0:
						if (fixName.IsOnLeftSide())
						{
							num = (short)1914175518;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1313144857;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						switch (portOrientation)
						{
						case FixtureFilePortOrientationOption.PLTS:
							goto IL_D4;
						case FixtureFilePortOrientationOption.PNA:
						{
							DutPortsMapping dutPortsMapping = new DutPortsMapping(4);
							dutPortsMapping.b(3, 1);
							dutPortsMapping.b(1, 2);
							dutPortsMapping.b(4, 3);
							dutPortsMapping.b(2, 4);
							sparameterDataSet.b(dutPortsMapping);
							double num4 = num5;
							double num6 = num7;
							double num8 = num9;
							double num10 = num11;
							num5 = num6;
							num7 = num10;
							num9 = num4;
							num11 = num8;
							num = (short)2105147425;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case FixtureFilePortOrientationOption.ADS:
						{
							DutPortsMapping dutPortsMapping2 = new DutPortsMapping(4);
							dutPortsMapping2.b(1, 1);
							dutPortsMapping2.b(2, 3);
							dutPortsMapping2.b(3, 2);
							dutPortsMapping2.b(4, 4);
							sparameterDataSet.b(dutPortsMapping2);
							double num12 = num9;
							num9 = num7;
							num7 = num12;
							num = (short)48562188;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)471531526;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 2:
						goto IL_424;
					case 3:
						num = (short)670564383;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_567;
					case 5:
					{
						DutPortsMapping dutPortsMapping3 = new DutPortsMapping(4);
						dutPortsMapping3.b(1, 1);
						dutPortsMapping3.b(2, 3);
						dutPortsMapping3.b(3, 2);
						dutPortsMapping3.b(4, 4);
						sparameterDataSet.b(dutPortsMapping3);
						double num13 = num9;
						num9 = num7;
						num7 = num13;
						num = (short)1893924899;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						num = (short)1900806176;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					case 15:
						num = (short)419364886;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						c4[] c4_ = new c4[]
						{
							new c4(1, num5),
							new c4(2, num7),
							new c4(3, num9),
							new c4(4, num11)
						};
						this.method_31(sparameterDataSet, c4_);
						num5 = this.theAFR.SystemZ0;
						num9 = this.theAFR.SystemZ0;
						num = (short)1620901890;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					case 11:
						goto IL_17B;
					case 10:
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)291373084;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_567;
					case 12:
					case 32:
					case 33:
						goto IL_D4;
					case 13:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)1603010584;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1373962269;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_83E;
					case 16:
					case 26:
						goto IL_1EF;
					case 17:
					{
						double zdiff = this.theAFR.CalculatedFixtureChars[fixName].ZDiff;
						double zcomn = this.theAFR.CalculatedFixtureChars[fixName].Zcomn;
						num5 = (num9 = (zdiff / 2.0 + zcomn * 2.0) / 2.0);
						num = (short)1871380489;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						if (portOrientation != FixtureFilePortOrientationOption.PLTS)
						{
							num = (short)1901854723;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63;
					case 19:
						num7 = this.theAFR.SpecifiedZ0;
						num11 = this.theAFR.SpecifiedZ0;
						num = (short)228458522;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)376438792;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_424;
					case 21:
						num5 = this.theAFR.SpecifiedZ0;
						num9 = this.theAFR.SpecifiedZ0;
						num = (short)392101899;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						if (num2 >= array.Length)
						{
							num = (short)821493774;
							num3 = (int)((IntPtr)num);
							continue;
						}
						fixName = array[num2];
						sparameterDataSet = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixName, ""), false, false, false);
						sparameterDataSet.a(this.theAFR.SystemZ0);
						num5 = this.theAFR.SystemZ0;
						num7 = this.theAFR.SystemZ0;
						num9 = this.theAFR.SystemZ0;
						num11 = this.theAFR.SystemZ0;
						num = (short)389283840;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
					case 27:
						num2++;
						num = (short)1335099399;
						num3 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						double zdiff2 = this.theAFR.CalculatedFixtureChars[fixName].ZDiff;
						double zcomn2 = this.theAFR.CalculatedFixtureChars[fixName].Zcomn;
						num7 = (num11 = (zdiff2 / 2.0 + zcomn2 * 2.0) / 2.0);
						num = (short)1108672528;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)674037777;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1854013474;
						num3 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						num = (short)1108017152;
						c4[] c4_2 = new c4[]
						{
							new c4(1, num5),
							new c4(2, num7),
							new c4(3, num9),
							new c4(4, num11)
						};
						this.method_31(sparameterDataSet, c4_2);
						num7 = this.theAFR.SystemZ0;
						num11 = this.theAFR.SystemZ0;
						num = (short)915996676;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1374158867;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EF;
					case 30:
						num = (short)1064239117;
						num3 = (int)((IntPtr)num);
						continue;
					case 31:
						if (portOrientation - FixtureFilePortOrientationOption.PNA <= 1)
						{
							num = (short)767426565;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63;
					case 34:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)53280789;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_17B;
					case 35:
					{
						num = (short)1244855161;
						short num14 = num;
						num = (short)1979513721;
						switch ((num14 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D4;
						default:
							num = (short)652738560;
							if (num == 0)
							{
								goto IL_63;
							}
							goto IL_63;
						}
						break;
					}
					}
					break;
					IL_63:
					sparameterDataSet.a(new c4[]
					{
						new c4(1, num5),
						new c4(2, num7),
						new c4(3, num9),
						new c4(4, num11)
					});
					string fixtureFilePath = base.GetFixtureFilePath(fixName, folder, baseName, fileType);
					base.SaveFixtureFile(fixtureFilePath, sparameterDataSet, fileType, dataFmt);
					list.Add(fixtureFilePath);
					num = (short)705363991;
					num3 = (int)((IntPtr)num);
					continue;
					IL_D4:
					sparameterDataSet.a(new c4[]
					{
						new c4(1, num5),
						new c4(2, num7),
						new c4(3, num9),
						new c4(4, num11)
					});
					string fixtureFilePath2 = base.GetFixtureFilePath(fixName, folder, baseName, fileType);
					base.SaveFixtureFile(fixtureFilePath2, sparameterDataSet, fileType, dataFmt);
					list.Add(fixtureFilePath2);
					num = (short)733085697;
					if (num == 0)
					{
					}
					num = (short)160104475;
					num3 = (int)((IntPtr)num);
					continue;
					IL_17B:
					num = (short)763691028;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1EF:
					num = (short)1452146698;
					num3 = (int)((IntPtr)num);
					continue;
					IL_424:
					num = (short)730267649;
					num3 = (int)((IntPtr)num);
					continue;
					IL_567:
					num = (short)971440146;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_83E:
			return list.ToArray();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000194D4 File Offset: 0x000176D4
		private void method_31(SParameterDataSet sparameterDataSet_0, c4[] c4_0)
		{
			short num = (short)1172147364;
			short num2 = num;
			num = (short)1998425252;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1774649345;
				if (num == 0)
				{
				}
				num = (short)1880096768;
				num = (short)1057357824;
				if (num == 0)
				{
				}
				Complex[] array = sparameterDataSet_0.a("S11", true).p();
				Complex[] array2 = sparameterDataSet_0.a("S12", true).p();
				Complex[] array3 = sparameterDataSet_0.a("S13", true).p();
				Complex[] array4 = sparameterDataSet_0.a("S14", true).p();
				Complex[] array5 = sparameterDataSet_0.a("S21", true).p();
				Complex[] array6 = sparameterDataSet_0.a("S22", true).p();
				Complex[] array7 = sparameterDataSet_0.a("S23", true).p();
				Complex[] array8 = sparameterDataSet_0.a("S24", true).p();
				Complex[] array9 = sparameterDataSet_0.a("S31", true).p();
				Complex[] array10 = sparameterDataSet_0.a("S32", true).p();
				Complex[] array11 = sparameterDataSet_0.a("S33", true).p();
				Complex[] array12 = sparameterDataSet_0.a("S34", true).p();
				Complex[] array13 = sparameterDataSet_0.a("S41", true).p();
				Complex[] array14 = sparameterDataSet_0.a("S42", true).p();
				Complex[] array15 = sparameterDataSet_0.a("S43", true).p();
				Complex[] array16 = sparameterDataSet_0.a("S44", true).p();
				RenormalizePortImpedance renormalizePortImpedance = new RenormalizePortImpedance(4);
				renormalizePortImpedance.SetSParameter(1, 1, array);
				renormalizePortImpedance.SetSParameter(1, 2, array2);
				renormalizePortImpedance.SetSParameter(1, 3, array3);
				renormalizePortImpedance.SetSParameter(1, 4, array4);
				renormalizePortImpedance.SetSParameter(2, 1, array5);
				renormalizePortImpedance.SetSParameter(2, 2, array6);
				renormalizePortImpedance.SetSParameter(2, 3, array7);
				renormalizePortImpedance.SetSParameter(2, 4, array8);
				renormalizePortImpedance.SetSParameter(3, 1, array9);
				renormalizePortImpedance.SetSParameter(3, 2, array10);
				renormalizePortImpedance.SetSParameter(3, 3, array11);
				renormalizePortImpedance.SetSParameter(3, 4, array12);
				renormalizePortImpedance.SetSParameter(4, 1, array13);
				renormalizePortImpedance.SetSParameter(4, 2, array14);
				renormalizePortImpedance.SetSParameter(4, 3, array15);
				renormalizePortImpedance.SetSParameter(4, 4, array16);
				renormalizePortImpedance.SetPortImpedanceTransform(1, this.theAFR.SystemZ0, c4_0[0].c());
				renormalizePortImpedance.SetPortImpedanceTransform(2, this.theAFR.SystemZ0, c4_0[1].c());
				renormalizePortImpedance.SetPortImpedanceTransform(3, this.theAFR.SystemZ0, c4_0[2].c());
				renormalizePortImpedance.SetPortImpedanceTransform(4, this.theAFR.SystemZ0, c4_0[3].c());
				renormalizePortImpedance.Normalize();
				sparameterDataSet_0.a("S11", true).j(array);
				sparameterDataSet_0.a("S12", true).j(array2);
				sparameterDataSet_0.a("S13", true).j(array3);
				sparameterDataSet_0.a("S14", true).j(array4);
				sparameterDataSet_0.a("S21", true).j(array5);
				sparameterDataSet_0.a("S22", true).j(array6);
				sparameterDataSet_0.a("S23", true).j(array7);
				sparameterDataSet_0.a("S24", true).j(array8);
				sparameterDataSet_0.a("S31", true).j(array9);
				sparameterDataSet_0.a("S32", true).j(array10);
				sparameterDataSet_0.a("S33", true).j(array11);
				sparameterDataSet_0.a("S34", true).j(array12);
				sparameterDataSet_0.a("S41", true).j(array13);
				sparameterDataSet_0.a("S42", true).j(array14);
				sparameterDataSet_0.a("S43", true).j(array15);
				sparameterDataSet_0.a("S44", true).j(array16);
				return;
			}
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000198B8 File Offset: 0x00017AB8
		// Note: this type is marked as 'beforefieldinit'.
		static AFRDifferentialWorker()
		{
			short num = (short)106619182;
			short num2 = num;
			num = (short)615833902;
			switch (num2 == num)
			{
			default:
				num = (short)1959723009;
				if (num == 0)
				{
				}
				num = (short)2037907456;
				num = (short)154730496;
				if (num == 0)
				{
				}
				AFRDifferentialWorker.string_1 = "*.s4p";
				return;
			}
		}

		// Token: 0x04000001 RID: 1
		protected FixtureDifferentialThruStandard _std2XThru;

		// Token: 0x04000002 RID: 2
		protected FixtureDifferentialThruStandard _stdSecond2XThru;

		// Token: 0x04000003 RID: 3
		private FixtureStandardCollection fixtureStandardCollection_0;

		// Token: 0x04000004 RID: 4
		protected FixtureDifferentialThruStandard _stdFixturedDut;

		// Token: 0x04000005 RID: 5
		protected FixtureDifferentialReflectStandard _stdOnePoretFixtureDut;

		// Token: 0x04000006 RID: 6
		protected FixtureDifferentialMultiportStandarnd _stdMultiportFixtureDut;

		// Token: 0x04000007 RID: 7
		protected DifferentialFixtureDataCollection _extractedFixturesData;

		// Token: 0x04000008 RID: 8
		protected DifferentialFixtureDataCollection _fineTuningFixturesData;

		// Token: 0x04000009 RID: 9
		private string string_0 = "*.s4p";

		// Token: 0x0400000A RID: 10
		private static string string_1;

		// Token: 0x0400000B RID: 11
		private string string_2 = "*.s2p";
	}
}
