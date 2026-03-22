using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000007 RID: 7
	[ComVisible(false)]
	public class AFRSingleEndedWorker : AFRWorker
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000221D File Offset: 0x0000041D
		public AFRSingleEndedWorker(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0001D204 File Offset: 0x0001B404
		public override FixtureStandard Std2XThru
		{
			get
			{
				short num = (short)817627138;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)379387904;
					switch (num2)
					{
					case 0:
						goto IL_C6;
					case 1:
						this._std2XThru = new FixtureSingleEndedThruStandard(FixtureNames.Thru, StandardTypes.Std2xThru);
						goto IL_84;
					}
					num = (short)1738058338;
					short num3 = num;
					num = (short)1686088290;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_84:
						num = (short)685047808;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)717422593;
						if (num == 0)
						{
						}
						num = (short)1436745728;
						if (num == 0)
						{
						}
						if (this._std2XThru != null)
						{
							goto IL_C6;
						}
						num = (short)907345921;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_C6:
				return this._std2XThru;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0001D2E0 File Offset: 0x0001B4E0
		public override void LoadStd2XThru(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.Std2XThru as FixtureSingleEndedThruStandard;
			if (!base.LoadThruStandard(filePath, fixtureSingleEndedThruStandard, funcRemapPorts))
			{
				short num = (short)1003378346;
				short num2 = num;
				num = (short)1661097642;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1593311233;
					if (num == 0)
					{
					}
					num = (short)38993920;
					if (num == 0)
					{
					}
					num = (short)603586560;
					return;
				}
			}
			fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0001D380 File Offset: 0x0001B580
		public override void MeasureStd2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1246061537;
			short num2 = num;
			num = (short)964518881;
			switch (num2 == num)
			{
			default:
			{
				num = (short)270532608;
				num = (short)1760821248;
				if (num == 0)
				{
				}
				num = (short)791019521;
				if (num == 0)
				{
				}
				int int_ = pnaTestPorts[0];
				int int_2 = pnaTestPorts[1];
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.Std2XThru as FixtureSingleEndedThruStandard;
				base.MeasureThruStandard(pnaSession_0, int_, int_2, fixtureSingleEndedThruStandard);
				fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0001D428 File Offset: 0x0001B628
		protected FixtureSingleEndedReflectStandard Get_SingleEnded_Std(FixtureNames fixName, StandardTypes stdType)
		{
			FixtureStandard std = base.GetStd(fixName, stdType);
			short num;
			if (std != null)
			{
				num = (short)1040950332;
				short num2 = num;
				num = (short)1780524092;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1959919616;
					if (num == 0)
					{
					}
					return std as FixtureSingleEndedReflectStandard;
				}
			}
			num = (short)732954624;
			num = (short)243859457;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		protected FixtureSingleEndedReflectStandard GetStdAOpen()
		{
			short num = (short)753463530;
			short num2 = num;
			num = (short)1383526634;
			switch (num2 == num)
			{
			default:
				num = (short)486277120;
				num = (short)922222593;
				if (num == 0)
				{
				}
				num = (short)1443430400;
				if (num == 0)
				{
				}
				return this.Get_SingleEnded_Std(FixtureNames.FixtureA, StandardTypes.StdOpen);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0001D51C File Offset: 0x0001B71C
		public override void MeasureStdAOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1049307503;
			short num2 = num;
			num = (short)1463298415;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2041184256;
				num = (short)1725562880;
				if (num == 0)
				{
				}
				num = (short)1855848449;
				if (num == 0)
				{
				}
				int portNum = pnaTestPorts[0];
				FixtureSingleEndedReflectStandard stdAOpen = this.GetStdAOpen();
				base.MeasureReflectStandard(pnaSession_0, portNum, stdAOpen);
				stdAOpen.Length = base.CalcFixtureLengthUsingOpen(stdAOpen.Freq, stdAOpen.S11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0001D5B8 File Offset: 0x0001B7B8
		public override void MeasureStd(FixtureNames fixName, StandardTypes stdType, PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1842282496;
			switch (num)
			{
			default:
			{
				num = (short)1610022918;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num = (short)1632829447;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = this.StdCollection[num3] as FixtureSingleEndedReflectStandard;
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard2;
						fixtureSingleEndedReflectStandard.Freq = fixtureSingleEndedReflectStandard2.Freq;
						fixtureSingleEndedReflectStandard.S11 = fixtureSingleEndedReflectStandard2.S11;
						num = (short)1869770139;
						short num4 = num;
						num = (short)402484635;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_496;
						default:
							num = (short)1716322304;
							if (num == 0)
							{
							}
							num = (short)677314585;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
					{
						FixtureNames fixName2 = fixName + 1;
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdCollection.Find(fixName2, StandardTypes.Std2xThru) as FixtureSingleEndedThruStandard;
						goto IL_496;
					}
					case 2:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1045495821;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D1;
					case 3:
					case 4:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
						fixtureSingleEndedReflectStandard.DataState = FixtureStandardDataOption.Measured;
						fixtureSingleEndedReflectStandard.LoadedFilePath = "Measured";
						int num3;
						num3++;
						num = (short)1657929743;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)2063204353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D8;
					case 6:
						goto IL_3D6;
					case 7:
						goto IL_5D1;
					case 8:
					{
						int count = this.StdCollection.Count;
						int num3 = 1;
						num = (short)1635778582;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						this.method_25(fixtureSingleEndedThruStandard);
						num = (short)346095626;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						goto IL_5D8;
					case 11:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						this.method_25(fixtureSingleEndedThruStandard2);
						num = (short)817692688;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						if (fixtureSingleEndedThruStandard != null)
						{
							num = (short)1400045595;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D8;
					}
					case 13:
						num = (short)4325394;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						return;
					case 15:
					case 22:
						num = (short)1720385536;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_2BE;
					case 17:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2 = this.StdCollection.Find(fixName, stdType) as FixtureSingleEndedThruStandard;
						num = (short)2015494168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)789250056;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D1;
					case 19:
						num = (short)201457687;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)309985281;
						if (num == 0)
						{
						}
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)598802443;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2BE;
					case 21:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
						fixtureSingleEndedReflectStandard.Length = base.CalcFixtureLengthUsingShort(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
						num = (short)1337720835;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						if (this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)669122577;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 24:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						if (fixtureSingleEndedThruStandard2 == null)
						{
							num = (short)717094940;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int int_ = pnaTestPorts[0];
						int int_2 = pnaTestPorts[1];
						base.MeasureThruStandard(pnaSession_0, int_, int_2, fixtureSingleEndedThruStandard2);
						fixtureSingleEndedThruStandard2.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard2.Freq, fixtureSingleEndedThruStandard2.S21);
						num = (short)769654784;
						num = (short)775553044;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
						if (fixtureSingleEndedReflectStandard.StandardType == StandardTypes.StdShort)
						{
							num = (short)1940062229;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureSingleEndedReflectStandard.Length = base.CalcFixtureLengthUsingOpen(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
						num = (short)1858600964;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)1198260233;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5D8;
					case 27:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						fixtureSingleEndedThruStandard.Freq = fixtureSingleEndedThruStandard2.Freq;
						fixtureSingleEndedThruStandard.S11 = fixtureSingleEndedThruStandard2.S11;
						fixtureSingleEndedThruStandard.S12 = fixtureSingleEndedThruStandard2.S12;
						fixtureSingleEndedThruStandard.S21 = fixtureSingleEndedThruStandard2.S21;
						fixtureSingleEndedThruStandard.S22 = fixtureSingleEndedThruStandard2.S22;
						fixtureSingleEndedThruStandard.LoadedFilePath = "Measured";
						fixtureSingleEndedThruStandard.DataState = fixtureSingleEndedThruStandard2.DataState;
						fixtureSingleEndedThruStandard.SetLoadedSystemZ0(fixtureSingleEndedThruStandard2.GetLoadedSystemZ0());
						fixtureSingleEndedThruStandard.Length = fixtureSingleEndedThruStandard2.Length;
						num = (short)1539571738;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						return;
					case 29:
					{
						if (!stdType.IsReflection())
						{
							num = (short)1499070478;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int portNum = pnaTestPorts[0];
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard2 = this.Get_SingleEnded_Std(fixName, stdType);
						base.MeasureReflectStandard(pnaSession_0, portNum, fixtureSingleEndedReflectStandard2);
						fixtureSingleEndedReflectStandard2.Length = base.CalcLengthUsingReflect(fixtureSingleEndedReflectStandard2.Freq, fixtureSingleEndedReflectStandard2.S11);
						num = (short)1280901122;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_3D6;
					}
					IL_229:
					num = (short)1690828829;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3D6:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1818427411;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_229;
					IL_2BE:
					num = (short)1176764421;
					num2 = (int)((IntPtr)num);
					continue;
					IL_496:
					num = (short)1215692812;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_5D1:
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
				IL_5D8:
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0001DBA4 File Offset: 0x0001BDA4
		protected FixtureSingleEndedReflectStandard GetStdAShort()
		{
			if (this.StdCollection.Contains(FixtureNames.FixtureA, StandardTypes.StdShort))
			{
				short num = (short)45701687;
				short num2 = num;
				num = (short)1846303287;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1593180161;
					if (num == 0)
					{
					}
					num = (short)57409536;
					if (num == 0)
					{
					}
					num = (short)305725440;
					return this.StdCollection.Find(FixtureNames.FixtureA, StandardTypes.StdShort) as FixtureSingleEndedReflectStandard;
				}
			}
			return null;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0001DC30 File Offset: 0x0001BE30
		public override void MeasureStdAShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1795817473;
			if (num == 0)
			{
			}
			num = (short)1099242502;
			short num2 = num;
			num = (short)440605702;
			switch (num2 == num)
			{
			default:
				num = (short)1950482432;
				break;
			case true:
				break;
			}
			num = (short)101253120;
			if (num == 0)
			{
			}
			int portNum = pnaTestPorts[0];
			FixtureSingleEndedReflectStandard stdAShort = this.GetStdAShort();
			base.MeasureReflectStandard(pnaSession_0, portNum, stdAShort);
			stdAShort.Length = base.CalcFixtureLengthUsingShort(stdAShort.Freq, stdAShort.S11);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0001DCCC File Offset: 0x0001BECC
		public override FixtureStandardCollection StdCollection
		{
			get
			{
				short num = (short)314245122;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)809435136;
					switch (num2)
					{
					case 0:
						goto IL_CA;
					case 1:
						this.fixtureStandardCollection_0 = new FixtureStandardCollection(this.theAFR);
						goto IL_84;
					}
					num = (short)1141033326;
					short num3 = num;
					num = (short)1545652590;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_84:
						num = (short)733937664;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)2126970880;
						if (num == 0)
						{
						}
						if (this.fixtureStandardCollection_0 != null)
						{
							goto IL_CA;
						}
						num = (short)575930369;
						if (num == 0)
						{
						}
						num = (short)1640235009;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_CA:
				return this.fixtureStandardCollection_0;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		public override void UseStds(Tuple<FixtureNames, StandardTypes>[] stds)
		{
			short num = (short)1228996608;
			switch (num)
			{
			default:
			{
				num = (short)1591476233;
				int num2 = (int)((IntPtr)num);
				List<FixtureSingleEndedThruStandard>.Enumerator enumerator2;
				for (;;)
				{
					int num3;
					Tuple<FixtureNames, StandardTypes>[] array;
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
					List<FixtureSingleEndedReflectStandard> list;
					List<FixtureSingleEndedThruStandard> list2;
					switch (num2)
					{
					case 0:
					{
						FixtureNames item;
						StandardTypes item2;
						if (this.StdCollection.Contains(item, item2))
						{
							num = (short)872480785;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = new FixtureSingleEndedReflectStandard(item, item2);
						num = (short)1078657043;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						if (num3 >= array.Length)
						{
							num = (short)1365311491;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<FixtureNames, StandardTypes> tuple = array[num3];
						FixtureNames item = tuple.Item1;
						StandardTypes item2 = tuple.Item2;
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = null;
						num = (short)1335689216;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						FixtureNames item3;
						StandardTypes item4;
						fixtureSingleEndedThruStandard = (this.StdCollection.Find(item3, item4) as FixtureSingleEndedThruStandard);
						num = (short)1236795397;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						this.StdCollection.Clear();
						List<FixtureSingleEndedReflectStandard>.Enumerator enumerator = list.GetEnumerator();
						num = (short)1454440461;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					case 16:
						num = (short)1171456001;
						if (num == 0)
						{
						}
						num = (short)610533390;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_1FC;
					case 6:
						num = (short)1719336960;
						goto IL_1FC;
					case 7:
					case 19:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
						fixtureSingleEndedReflectStandard.SetUse(true);
						list.Add(fixtureSingleEndedReflectStandard);
						num3++;
						num = (short)802619402;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					case 10:
						num = (short)1072300033;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_35F;
					case 12:
						list2 = new List<FixtureSingleEndedThruStandard>(stds.Length);
						array = stds;
						num3 = 0;
						num = (short)533397508;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_45A;
					case 14:
					{
						if (num3 >= array.Length)
						{
							num = (short)271187986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Tuple<FixtureNames, StandardTypes> tuple2 = array[num3];
						FixtureNames item3 = tuple2.Item1;
						StandardTypes item4 = tuple2.Item2;
						fixtureSingleEndedThruStandard = null;
						num = (short)2097217551;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						FixtureNames item3;
						StandardTypes item4;
						if (this.StdCollection.Contains(item3, item4))
						{
							num = (short)193003522;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureSingleEndedThruStandard = new FixtureSingleEndedThruStandard(item3, item4);
						num = (short)1178992646;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
					{
						FixtureNames item;
						StandardTypes item2;
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = this.StdCollection.Find(item, item2) as FixtureSingleEndedReflectStandard;
						num = (short)140247047;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						this.StdCollection.Clear();
						enumerator2 = list2.GetEnumerator();
						num = (short)2013003787;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)555483148;
						num2 = (int)((IntPtr)num);
						continue;
					}
					list = new List<FixtureSingleEndedReflectStandard>(stds.Length);
					array = stds;
					num3 = 0;
					num = (short)64290824;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1FC:
					fixtureSingleEndedThruStandard.SetUse(true);
					list2.Add(fixtureSingleEndedThruStandard);
					num3++;
					num = (short)1331429392;
					num2 = (int)((IntPtr)num);
				}
				IL_35F:
				try
				{
					num = (short)302907396;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!enumerator2.MoveNext())
							{
								num = (short)454098947;
								num2 = (int)((IntPtr)num);
								continue;
							}
							FixtureSingleEndedThruStandard fixtureStandard_ = enumerator2.Current;
							this.StdCollection.Add(fixtureStandard_);
							num = (short)1363345409;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_449;
						case 3:
						{
							num = (short)1925840605;
							short num4 = num;
							num = (short)1384513245;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)520093696;
								if (num == 0)
								{
								}
								num = (short)441712642;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						num = (short)575537152;
						num2 = (int)((IntPtr)num);
					}
					IL_449:;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				return;
				IL_45A:
				try
				{
					num = (short)866975748;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							List<FixtureSingleEndedReflectStandard>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = (short)293928963;
								num2 = (int)((IntPtr)num);
								continue;
							}
							FixtureSingleEndedReflectStandard fixtureStandard_2 = enumerator.Current;
							this.StdCollection.Add(fixtureStandard_2);
							num = (short)232259585;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_4FC;
						case 3:
							num = (short)402259970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1089601536;
						num2 = (int)((IntPtr)num);
					}
					IL_4FC:;
				}
				finally
				{
					List<FixtureSingleEndedReflectStandard>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		public override void LoadStd(FixtureNames fixName, StandardTypes stdType, string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1036255238;
			int num2 = (int)((IntPtr)num);
			FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_24C;
				case 1:
				{
					num = (short)917432086;
					short num3 = num;
					num = (short)1069147926;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1000341504;
						if (num == 0)
						{
						}
						if (this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)2089615362;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FD;
					}
					break;
				}
				case 2:
					goto IL_22C;
				case 3:
					if (!stdType.IsReflection())
					{
						num = (short)1994915844;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureSingleEndedReflectStandard = (this.StdCollection.Find(fixName, stdType) as FixtureSingleEndedReflectStandard);
					num = (short)267452421;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_238;
				case 5:
					if (fixtureSingleEndedReflectStandard == null)
					{
						num = (short)587137036;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1768751113;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_DA;
				case 7:
					if (stdType == StandardTypes.StdOpen)
					{
						num = (short)1332674570;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureSingleEndedReflectStandard.Length = base.CalcLengthUsingReflect(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
					num = (short)991100936;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_243;
				case 9:
					if (base.LoadReflectStandard(filePath, fixtureSingleEndedReflectStandard, funcRemapPorts))
					{
						num = (short)734593031;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 10:
					fixtureSingleEndedReflectStandard.Length = base.CalcFixtureLengthUsingOpen(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
					num = (short)2143092736;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					return;
				case 12:
					goto IL_25A;
				case 13:
					num = (short)1626996737;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_DA;
				}
				num = (short)1671299083;
				num2 = (int)((IntPtr)num);
				continue;
				IL_DA:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)73859085;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_FD:
				num = (short)1677459459;
				num2 = (int)((IntPtr)num);
			}
			IL_22C:
			this.method_24(fixName, stdType, filePath, funcRemapPorts);
			return;
			IL_238:
			throw new Exception("Method LoadStd() only support OPEN/SHORT standards.");
			IL_243:
			num = (short)1699151872;
			IL_24C:
			this.method_22(fixtureSingleEndedReflectStandard);
			base.CalcFixtureCharsIfAllStandardsMeasured();
			return;
			IL_25A:
			num = (short)845807617;
			if (num == 0)
			{
			}
			throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0001E568 File Offset: 0x0001C768
		private void method_22(FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_0)
		{
			short num = (short)506331136;
			switch (num)
			{
			default:
			{
				num = (short)1617035271;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					FixtureNames fixtureNames;
					StandardTypes standardType;
					int num3;
					FixtureNames fixtureName;
					switch (num2)
					{
					case 0:
						flag = false;
						goto IL_2F8;
					case 1:
						goto IL_425;
					case 2:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = this.StdCollection.Find(fixtureNames, standardType) as FixtureSingleEndedReflectStandard;
						num = (short)50528283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						return;
					case 4:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)1247019022;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames2 = allMeasuringFixturesNames[num3];
						num = (short)1907359759;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (fixtureName.IsOnLeftSide())
						{
							num = (short)264372253;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)552861696;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						flag = fixtureNames.IsOnLeftSide();
						goto IL_2F8;
					case 7:
						goto IL_18D;
					case 8:
					case 26:
						num = (short)1021837316;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						break;
					case 10:
						return;
					case 11:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)1598816287;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 12:
						if (this.theAFR.CorrectMatch)
						{
							num = (short)1557659668;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 13:
					{
						FixtureNames fixtureNames2;
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard2 = this.StdCollection.Find(fixtureNames2, standardType) as FixtureSingleEndedReflectStandard;
						num = (short)46923795;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						return;
					case 15:
					{
						FixtureNames fixtureNames2;
						if (fixtureNames2 != fixtureName)
						{
							num = (short)323944449;
							if (num == 0)
							{
							}
							num = (short)310902797;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_250;
					}
					case 16:
					case 30:
						num = (short)1078722592;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						goto IL_250;
					case 18:
						goto IL_432;
					case 19:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard2;
						if (fixtureSingleEndedReflectStandard2 == null)
						{
							num = (short)1022492673;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_23(fixtureSingleEndedReflectStandard_0, fixtureSingleEndedReflectStandard2);
						num = (short)1983643665;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						num = (short)1423507456;
						num = (short)864682009;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)911540235;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (!this.theAFR.CorrectMatch)
						{
							num = (short)724631573;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 23:
					{
						num = (short)651457213;
						short num4 = num;
						num = (short)1388343997;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_18D;
						default:
						{
							num = (short)23920640;
							if (num == 0)
							{
							}
							FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
							num3 = 0;
							num = (short)707788830;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 24:
						if (fixtureNames != fixtureName)
						{
							num = (short)245891100;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 25:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)1931804695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 27:
					{
						FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
						if (fixtureSingleEndedReflectStandard == null)
						{
							num = (short)118161426;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_23(fixtureSingleEndedReflectStandard_0, fixtureSingleEndedReflectStandard);
						num = (short)1540620297;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						num = (short)110952453;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						num = (short)1551892486;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						num3 = 0;
						num = (short)795934728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)158531587;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = allMeasuringFixturesNames[num3];
						num = (short)373358616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_18D;
					}
					IL_122:
					num3++;
					num = (short)1228406800;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F8:
					if (flag | (fixtureName.IsOnRightSide() && fixtureNames.IsOnRightSide()))
					{
						num = (short)1371930626;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_122;
					IL_18D:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)253231114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureName = fixtureSingleEndedReflectStandard_0.FixtureName;
					standardType = fixtureSingleEndedReflectStandard_0.StandardType;
					num = (short)1441726486;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E8:
					num = (short)1507196940;
					num2 = (int)((IntPtr)num);
					continue;
					IL_250:
					num3++;
					num = (short)1636106266;
					num2 = (int)((IntPtr)num);
				}
				IL_425:
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
				IL_432:
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
			}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0001E9B4 File Offset: 0x0001CBB4
		private void method_23(FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_0, FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_1)
		{
			short num = (short)234910802;
			short num2 = num;
			num = (short)1405514834;
			switch (num2 == num)
			{
			default:
				num = (short)1639907329;
				if (num == 0)
				{
				}
				num = (short)345505792;
				num = (short)2145255424;
				if (num == 0)
				{
				}
				fixtureSingleEndedReflectStandard_1.Freq = fixtureSingleEndedReflectStandard_0.Freq;
				fixtureSingleEndedReflectStandard_1.S11 = fixtureSingleEndedReflectStandard_0.S11;
				fixtureSingleEndedReflectStandard_1.DataState = fixtureSingleEndedReflectStandard_0.DataState;
				fixtureSingleEndedReflectStandard_1.SetLoadedSystemZ0(fixtureSingleEndedReflectStandard_0.GetLoadedSystemZ0());
				fixtureSingleEndedReflectStandard_1.LoadedFilePath = fixtureSingleEndedReflectStandard_0.LoadedFilePath;
				fixtureSingleEndedReflectStandard_1.Length = fixtureSingleEndedReflectStandard_0.Length;
				return;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0001EA68 File Offset: 0x0001CC68
		private void method_24(FixtureNames fixtureNames_0, StandardTypes standardTypes_0, string string_2, Action<RemapPortsArgs> action_0)
		{
			for (;;)
			{
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdCollection.Find(fixtureNames_0, standardTypes_0) as FixtureSingleEndedThruStandard;
				short num = (short)1821114371;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)37289997;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_146;
					case 1:
						return;
					case 2:
						if (!base.LoadThruStandard(string_2, fixtureSingleEndedThruStandard, action_0))
						{
							num = (short)1695154181;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
						num = (short)573898752;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (fixtureSingleEndedThruStandard == null)
						{
							num = (short)303955969;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1217724418;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (this.theAFR.CorrectLength)
						{
							goto IL_2BE;
						}
						num = (short)1275187161;
						short num3 = num;
						num = (short)1000394713;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)811859968;
							if (num == 0)
							{
							}
							num = (short)714670088;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						return;
					case 6:
						goto IL_146;
					case 7:
					{
						num = (short)1764491265;
						if (num == 0)
						{
						}
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						fixtureSingleEndedThruStandard2.Freq = fixtureSingleEndedThruStandard.Freq;
						fixtureSingleEndedThruStandard2.S11 = fixtureSingleEndedThruStandard.S11;
						fixtureSingleEndedThruStandard2.S12 = fixtureSingleEndedThruStandard.S12;
						fixtureSingleEndedThruStandard2.S21 = fixtureSingleEndedThruStandard.S21;
						fixtureSingleEndedThruStandard2.S22 = fixtureSingleEndedThruStandard.S22;
						fixtureSingleEndedThruStandard2.DataState = fixtureSingleEndedThruStandard.DataState;
						fixtureSingleEndedThruStandard2.SetLoadedSystemZ0(fixtureSingleEndedThruStandard.GetLoadedSystemZ0());
						fixtureSingleEndedThruStandard2.LoadedFilePath = string_2;
						fixtureSingleEndedThruStandard2.Length = fixtureSingleEndedThruStandard.Length;
						num = (short)700383243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						FixtureNames fixName = fixtureNames_0 + 1;
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2 = this.StdCollection.Find(fixName, StandardTypes.Std2xThru) as FixtureSingleEndedThruStandard;
						num = (short)1138884620;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_2BE;
					case 10:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						this.method_25(fixtureSingleEndedThruStandard2);
						num = (short)2060845065;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						if (this.theAFR.UseOneGroupTHRUs)
						{
							num = (short)915406858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2BE;
					case 12:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
						if (fixtureSingleEndedThruStandard2 != null)
						{
							num = (short)54198279;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2BE;
					}
					case 13:
						num = (short)820772864;
						this.method_25(fixtureSingleEndedThruStandard);
						num = (short)1597308934;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_146:
					num = (short)1686241284;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_2BE:
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		private void method_25(FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0)
		{
			short num = (short)1351024640;
			switch (num)
			{
			default:
			{
				num = (short)209911813;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureNames fixtureNames;
					StandardTypes standardType;
					bool flag;
					int num3;
					FixtureNames[] allMeasuringFixturesNames;
					FixtureNames fixtureName;
					switch (num2)
					{
					case 0:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdCollection.Find(fixtureNames, standardType) as FixtureSingleEndedThruStandard;
						num = (short)1748697100;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)446496782;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					case 3:
						flag = false;
						goto IL_92;
					case 4:
						goto IL_228;
					case 5:
						goto IL_15F;
					case 6:
						goto IL_236;
					case 7:
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)480116740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = allMeasuringFixturesNames[num3];
						num = (short)304742410;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					case 9:
						num = (short)1375600647;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						break;
					case 11:
						num = (short)415825933;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
						if (fixtureSingleEndedThruStandard == null)
						{
							num = (short)300285958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.method_26(fixtureSingleEndedThruStandard_0, fixtureSingleEndedThruStandard);
						num = (short)1585512463;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						if (fixtureName.IsOnLeftSide())
						{
							num = (short)107741185;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1760231427;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						flag = fixtureNames.IsOnLeftSide();
						goto IL_92;
					case 15:
						goto IL_2D;
					default:
						goto IL_15F;
					}
					IL_26:
					if (fixtureNames != fixtureName)
					{
						num = (short)798818315;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_2D:
					num = (short)1027897566;
					short num4 = num;
					num = (short)279083230;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_26;
					default:
						num = (short)2055340032;
						if (num == 0)
						{
						}
						num = (short)940048384;
						num3++;
						num = (short)1207959561;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_15F:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)860684290;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureName = fixtureSingleEndedThruStandard_0.FixtureName;
					standardType = fixtureSingleEndedThruStandard_0.StandardType;
					allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
					num3 = 0;
					num = (short)2027749384;
					num2 = (int)((IntPtr)num);
					continue;
					IL_92:
					if (!(flag | (fixtureName.IsOnRightSide() && fixtureNames.IsOnRightSide())))
					{
						goto IL_2D;
					}
					num = (short)1493565440;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_228:
				num = (short)1758593025;
				if (num != 0)
				{
				}
				return;
				IL_236:
				throw new Exception("Unknown fixture standard, please re-select measurement standards, and try again.");
			}
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0001EF8C File Offset: 0x0001D18C
		private void method_26(FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0, FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_1)
		{
			short num = (short)303769789;
			short num2 = num;
			num = (short)188819645;
			switch (num2 == num)
			{
			default:
				num = (short)1363476481;
				if (num == 0)
				{
				}
				num = (short)168886272;
				num = (short)1031274496;
				if (num == 0)
				{
				}
				fixtureSingleEndedThruStandard_1.Freq = fixtureSingleEndedThruStandard_0.Freq;
				fixtureSingleEndedThruStandard_1.S11 = fixtureSingleEndedThruStandard_0.S11;
				fixtureSingleEndedThruStandard_1.S12 = fixtureSingleEndedThruStandard_0.S12;
				fixtureSingleEndedThruStandard_1.S21 = fixtureSingleEndedThruStandard_0.S21;
				fixtureSingleEndedThruStandard_1.S22 = fixtureSingleEndedThruStandard_0.S22;
				fixtureSingleEndedThruStandard_1.DataState = fixtureSingleEndedThruStandard_0.DataState;
				fixtureSingleEndedThruStandard_1.SetLoadedSystemZ0(fixtureSingleEndedThruStandard_0.GetLoadedSystemZ0());
				fixtureSingleEndedThruStandard_1.LoadedFilePath = fixtureSingleEndedThruStandard_0.LoadedFilePath;
				fixtureSingleEndedThruStandard_1.Length = fixtureSingleEndedThruStandard_0.Length;
				return;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0001F064 File Offset: 0x0001D264
		public override FixtureStandard StdFixturedDut
		{
			get
			{
				short num = (short)1378941375;
				short num2 = num;
				num = (short)1130494399;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1743585281;
					if (num == 0)
					{
					}
					num = (short)1076428800;
					if (num == 0)
					{
					}
					num = (short)291831809;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this._stdFixturedDut = new FixtureSingleEndedThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
						num = (short)1877082114;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_B3;
					}
					if (this._stdFixturedDut != null)
					{
						goto IL_BC;
					}
					num = (short)1731592192;
					num3 = (int)((IntPtr)num);
				}
				IL_B3:
				num = (short)1347682304;
				IL_BC:
				return this._stdFixturedDut;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0001F134 File Offset: 0x0001D334
		public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdFixturedDut as FixtureSingleEndedThruStandard;
			if (!base.LoadThruStandard(filePath, fixtureSingleEndedThruStandard, funcRemapPorts))
			{
				short num;
				for (;;)
				{
					num = (short)701591743;
					short num2 = num;
					num = (short)1442476223;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_48;
					}
				}
				IL_48:
				num = (short)660733953;
				if (num == 0)
				{
				}
				num = (short)1054605312;
				if (num == 0)
				{
				}
				num = (short)1159725056;
				return;
			}
			fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0001F1D4 File Offset: 0x0001D3D4
		public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)2073470018;
			short num2 = num;
			num = (short)576627778;
			switch (num2 == num)
			{
			default:
			{
				num = (short)599261184;
				if (num == 0)
				{
				}
				num = (short)2124283904;
				num = (short)941621249;
				if (num == 0)
				{
				}
				int int_ = pnaTestPorts[0];
				int int_2 = pnaTestPorts[1];
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdFixturedDut as FixtureSingleEndedThruStandard;
				base.MeasureThruStandard(pnaSession_0, int_, int_2, fixtureSingleEndedThruStandard);
				fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0001F27C File Offset: 0x0001D47C
		protected ImpedanceProfile GetImpedanceProfile_Thru(FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0, FixtureNames fixName)
		{
			short num = (short)799801346;
			int num2 = (int)((IntPtr)num);
			double[] freq;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (fixName.IsOnLeftSide())
					{
						num = (short)446627843;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_CB;
				case 1:
				{
					num = (short)1203362885;
					short num3 = num;
					num = (short)1255005253;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_2;
				}
				case 3:
					goto IL_10A;
				}
				IL_16:
				num = (short)494993408;
				if (fixtureSingleEndedThruStandard_0 == null)
				{
					num = (short)172097537;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					freq = fixtureSingleEndedThruStandard_0.Freq;
					num = (short)668336129;
					if (num == 0)
					{
					}
					num = (short)1171193856;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			goto IL_EE;
			IL_CB:
			Complex[] thru = fixtureSingleEndedThruStandard_0.S12;
			Complex[] reflect = fixtureSingleEndedThruStandard_0.S22;
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, reflect, thru);
			impedanceProfile.NameOfParameter = "T22";
			return impedanceProfile;
			IL_EE:
			num = (short)1827143680;
			if (num == 0)
			{
			}
			throw new Exception("Thru Standard is not measured yet.");
			IL_10A:
			thru = fixtureSingleEndedThruStandard_0.S21;
			reflect = fixtureSingleEndedThruStandard_0.S11;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, reflect, thru);
			impedanceProfile2.NameOfParameter = "T11";
			return impedanceProfile2;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0001F3B8 File Offset: 0x0001D5B8
		protected ImpedanceProfile GetImpedanceProfile_Reflect(FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard_0, FixtureNames fixName)
		{
			short num = (short)1118961666;
			int num2 = (int)((IntPtr)num);
			double[] freq;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (fixName.IsOnLeftSide())
					{
						num = (short)1325858819;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C9;
				case 1:
				{
					num = (short)804770869;
					short num3 = num;
					num = (short)1330828341;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_2;
				}
				case 3:
					goto IL_E7;
				}
				IL_16:
				num = (short)1675231232;
				num = (short)333840385;
				if (num == 0)
				{
				}
				if (fixtureSingleEndedReflectStandard_0 == null)
				{
					num = (short)115867649;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					freq = fixtureSingleEndedReflectStandard_0.Freq;
					num = (short)420806656;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			goto IL_CB;
			IL_C9:
			return null;
			IL_CB:
			num = (short)877002752;
			if (num == 0)
			{
			}
			throw new Exception("Thru Standard is not measured yet.");
			IL_E7:
			Complex[] s = fixtureSingleEndedReflectStandard_0.S11;
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, s, null);
			impedanceProfile.NameOfParameter = "T11";
			return impedanceProfile;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0001F4C8 File Offset: 0x0001D6C8
		protected ImpedanceProfile GetImpedanceProfile_2XThru(FixtureNames fixName)
		{
			ImpedanceProfile impedanceProfile_Thru;
			short num;
			for (;;)
			{
				impedanceProfile_Thru = this.GetImpedanceProfile_Thru(this._std2XThru, fixName);
				num = (short)20119552;
				num = (short)1893597186;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_F8;
					case 1:
						impedanceProfile_Thru.NameOfStd = "Thru";
						num = (short)636485635;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (this.theAFR.IsRunningOnPNA)
						{
							num = (short)1715142657;
							num2 = (int)((IntPtr)num);
							continue;
						}
						impedanceProfile_Thru.NameOfStd = "2X Thru";
						num = (short)358612992;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						num = (short)733282305;
						if (num == 0)
						{
						}
						num = (short)1810697319;
						short num3 = num;
						num = (short)587598951;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_1;
					}
					}
					break;
				}
			}
			Block_1:
			num = (short)26607616;
			if (num == 0)
			{
			}
			IL_F8:
			impedanceProfile_Thru.NameOfFixture = fixName;
			return impedanceProfile_Thru;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
		protected ImpedanceProfile GetImpedanceProfile_FixDut(FixtureNames fixName)
		{
			short num = (short)524812292;
			int num2 = (int)((IntPtr)num);
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)547160070;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_25D;
				case 2:
					goto IL_27D;
				case 3:
				{
					string text = fixName.ToString();
					string oldValue = "FixtureA";
					num3 = -1;
					if (text.Contains("FixtureB"))
					{
						oldValue = "FixtureB";
					}
					if (!int.TryParse(text.Replace(oldValue, ""), out num3))
					{
						goto IL_193;
					}
					goto IL_29D;
				}
				case 4:
					goto IL_1A6;
				case 5:
				{
					num = (short)1911780627;
					short num4 = num;
					num = (short)330528019;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_193;
					default:
						num = (short)1177616384;
						if (num == 0)
						{
						}
						num = (short)976027657;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 6:
					if (this._stdFixturedDut.IsLoadedOrMeasured)
					{
						num = (short)2017591308;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_125;
				case 7:
					num = (short)282591245;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (this._stdOnePortFixutreDut != null)
					{
						num = (short)1931870215;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 9:
					if (this._stdMultiportFixtureDut.IsLoadedOrMeasured)
					{
						num = (short)1364590602;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2CC;
				case 10:
					num = (short)457179139;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (this._stdMultiportFixtureDut != null)
					{
						num = (short)6422533;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2CC;
				case 12:
					num = (short)1016791042;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (this._stdOnePortFixutreDut.IsLoadedOrMeasured)
					{
						num = (short)909770752;
						num = (short)1040121857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 14:
					goto IL_2CE;
				default:
					goto IL_1A6;
				}
				num = (short)579600395;
				num2 = (int)((IntPtr)num);
				continue;
				IL_125:
				num = (short)1059127304;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1A6:
				if (this._stdFixturedDut != null)
				{
					num = (short)186122240;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_125;
				IL_193:
				num = (short)206307342;
				num2 = (int)((IntPtr)num);
			}
			IL_25D:
			ImpedanceProfile impedanceProfile_Reflect = this.GetImpedanceProfile_Reflect(this._stdOnePortFixutreDut, fixName);
			impedanceProfile_Reflect.NameOfStd = "Fixtured DUT";
			impedanceProfile_Reflect.NameOfFixture = fixName;
			return impedanceProfile_Reflect;
			IL_27D:
			ImpedanceProfile impedanceProfile_Thru = this.GetImpedanceProfile_Thru(this._stdFixturedDut, fixName);
			impedanceProfile_Thru.NameOfStd = "Fixtured DUT";
			impedanceProfile_Thru.NameOfFixture = fixName;
			return impedanceProfile_Thru;
			IL_29D:
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_ = this._stdMultiportFixtureDut.getStandardByIndex(num3 - 1) as FixtureSingleEndedThruStandard;
			ImpedanceProfile impedanceProfile_Thru2 = this.GetImpedanceProfile_Thru(fixtureSingleEndedThruStandard_, fixName);
			impedanceProfile_Thru2.NameOfStd = "Fixtured DUT";
			impedanceProfile_Thru2.NameOfFixture = fixName;
			return impedanceProfile_Thru2;
			IL_2CC:
			return null;
			IL_2CE:
			num = (short)840892417;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0001F8C8 File Offset: 0x0001DAC8
		protected ImpedanceProfile GetImpedanceProfile_StdA_OpenOrShort()
		{
			short num = (short)1246671599;
			short num2 = num;
			num = (short)1779413743;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1023213569;
				if (num == 0)
				{
				}
				num = (short)2144468992;
				num = (short)1201340416;
				if (num == 0)
				{
				}
				FixtureSingleEndedReflectStandard stdAOpen = this.GetStdAOpen();
				FixtureSingleEndedReflectStandard stdAShort = this.GetStdAShort();
				return this.GetImpedanceProfile_Std_OpenOrShort(FixtureNames.FixtureA, stdAOpen, stdAShort);
			}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0001F948 File Offset: 0x0001DB48
		protected ImpedanceProfile GetImpedanceProfile_Std_OpenOrShort(FixtureNames fixName, FixtureSingleEndedReflectStandard openStd, FixtureSingleEndedReflectStandard shortStd)
		{
			short num = (short)2003369986;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1208680449;
				if (num != 0)
				{
				}
				switch (num2)
				{
				case 0:
					if (shortStd != null)
					{
						num = (short)2058944515;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_BA;
				case 1:
				{
					num = (short)2007953151;
					short num3 = num;
					num = (short)1874980607;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_3;
				}
				case 3:
					goto IL_110;
				}
				if (openStd != null)
				{
					num = (short)389545985;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)900464640;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			goto IL_C5;
			IL_BA:
			throw new Exception("OPEN/SHORT Standard is not measured yet.");
			IL_C5:
			num = (short)953483264;
			if (num == 0)
			{
			}
			num = (short)1039925248;
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(openStd.Freq, openStd.S11, null);
			impedanceProfile.NameOfParameter = "T11";
			impedanceProfile.NameOfStd = "Open";
			impedanceProfile.NameOfFixture = fixName;
			return impedanceProfile;
			IL_110:
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(shortStd.Freq, shortStd.S11, null);
			impedanceProfile2.NameOfParameter = "T11";
			impedanceProfile2.NameOfStd = "Short";
			impedanceProfile2.NameOfFixture = fixName;
			return impedanceProfile2;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0001FA98 File Offset: 0x0001DC98
		protected ImpedanceProfile GetImpedanceProfile_Fixture_Extracted(FixtureNames fixName, string fixTempFileName, bool theFarEnd)
		{
			short num = (short)1974009856;
			switch (num)
			{
			}
			ImpedanceProfile impedanceProfile;
			for (;;)
			{
				SingleEndedFixtureData singleEndedFixtureData = this.ExtractedFixturesData[fixName];
				double[] freqs = base.Freqs;
				double refZ = this.theAFR.SystemZ0;
				num = (short)1278803972;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)670171142;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						Complex[] reflect = singleEndedFixtureData.S11N;
						Complex[] thru = singleEndedFixtureData.S21N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru);
						impedanceProfile.NameOfParameter = "T11";
						num = (short)1719074819;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (theFarEnd)
						{
							num = (short)1007222798;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1125646349;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 5:
					case 8:
					case 11:
						goto IL_2FB;
					case 4:
						if (theFarEnd)
						{
							num = (short)32243712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B1;
					case 6:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)2113863692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B1;
					case 7:
						goto IL_1B1;
					case 9:
					{
						if (fixName.IsOnLeftSide())
						{
							num = (short)978649098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1376183346;
						short num3 = num;
						num = (short)813032498;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1B1;
						default:
						{
							num = (short)1348534272;
							if (num == 0)
							{
							}
							Complex[] reflect = singleEndedFixtureData.S11N;
							Complex[] thru = singleEndedFixtureData.S21N;
							impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
							impedanceProfile.NameOfParameter = "T11";
							num = (short)260505611;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 10:
					{
						Complex[] reflect = singleEndedFixtureData.S22N;
						Complex[] thru = singleEndedFixtureData.S12N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru, refZ);
						impedanceProfile.NameOfParameter = "T22";
						num = (short)1963327489;
						if (num == 0)
						{
						}
						num = (short)997261320;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						refZ = this.theAFR.SpecifiedZ0;
						num = (short)480641031;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						if (fixName.IsOnLeftSide())
						{
							num = (short)1049886721;
							num2 = (int)((IntPtr)num);
							continue;
						}
						Complex[] reflect = singleEndedFixtureData.S22N;
						Complex[] thru = singleEndedFixtureData.S12N;
						impedanceProfile = base.Transform2Impedance(freqs, reflect, thru);
						impedanceProfile.NameOfParameter = "T22";
						num = (short)183828480;
						num = (short)919404549;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						num = (short)1673658377;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_1B1:
					impedanceProfile = null;
					num = (short)1537212418;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_2FB:
			impedanceProfile.NameOfStd = "Fixture";
			impedanceProfile.NameOfFixture = fixName;
			return impedanceProfile;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0001FDB8 File Offset: 0x0001DFB8
		public override FixtureStandard[] GetStds(FixtureStandardDataOption status)
		{
			short num = (short)173867008;
			switch (num)
			{
			}
			List<FixtureStandard> list;
			for (;;)
			{
				list = new List<FixtureStandard>();
				num = (short)89587724;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					case 26:
					case 33:
					case 46:
						num = (short)1156710422;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 25:
					case 39:
					case 44:
						goto IL_AE;
					case 2:
						if (this.fixtureStandardCollection_0 != null)
						{
							num = (short)789577756;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_73C;
					case 3:
					case 4:
					case 9:
					case 15:
						num = (short)1415249950;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							bool flag = this._stdSecond2XThru.IsLoaded;
							num = (short)992935939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							bool flag = this._stdSecond2XThru.IsMeasured;
							num = (short)1422000143;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							bool flag = this._stdSecond2XThru.IsLoadedOrMeasured;
							num = (short)1914896388;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)12255252;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 6:
					case 21:
					case 32:
					case 48:
						num = (short)853934090;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						list.Add(this._std2XThru);
						num = (short)1510932514;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_56B;
					case 10:
					{
						bool flag2;
						if (flag2)
						{
							num = (short)1607401491;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56B;
					}
					case 11:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							bool flag3 = this._std2XThru.IsLoaded;
							num = (short)7798784;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							bool flag3 = this._std2XThru.IsMeasured;
							num = (short)483655726;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							bool flag3 = this._std2XThru.IsLoadedOrMeasured;
							num = (short)1796669466;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)91357198;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 12:
						if (this._std2XThru != null)
						{
							num = (short)744357912;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_207;
					case 13:
					{
						num = (short)1609997492;
						short num3 = num;
						num = (short)1718918324;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_AE;
						default:
							num = (short)112852993;
							if (num == 0)
							{
							}
							num = (short)669712384;
							if (num == 0)
							{
							}
							num = (short)61931545;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 14:
						num = (short)950272033;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						bool flag4 = false;
						num = (short)1821573149;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						if (this.fixtureStandardCollection_0.Count > 0)
						{
							num = (short)2015363099;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_73C;
					case 18:
					{
						if (num4 >= this.fixtureStandardCollection_0.Count)
						{
							num = (short)1050542116;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.fixtureStandardCollection_0[num4];
						bool flag2 = false;
						num = (short)1663959082;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						FixtureStandard fixtureStandard;
						list.Add(fixtureStandard);
						num = (short)1629224968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						num = (short)1401094153;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						bool flag3;
						if (flag3)
						{
							num = (short)907083776;
							num = (short)1672216583;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_207;
					}
					case 23:
						goto IL_97;
					case 24:
					{
						bool flag3 = false;
						num = (short)2112421899;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						num4 = 0;
						num = (short)642514981;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)1549664273;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							bool flag4 = this._stdFixturedDut.IsLoaded;
							num = (short)781123585;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							bool flag4 = this._stdFixturedDut.IsMeasured;
							num = (short)517603367;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							bool flag4 = this._stdFixturedDut.IsLoadedOrMeasured;
							num = (short)1003814956;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1910505485;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 30:
					{
						bool flag;
						if (flag)
						{
							num = (short)1940062251;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F0;
					}
					case 31:
						goto IL_1F0;
					case 34:
						goto IL_207;
					case 35:
						if (this._stdSecond2XThru != null)
						{
							num = (short)1408958502;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F0;
					case 36:
						goto IL_73C;
					case 37:
					case 49:
						num = (short)746913810;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
					{
						bool flag = false;
						num = (short)1210580997;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 40:
						if (this._stdFixturedDut != null)
						{
							num = (short)874577936;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_97;
					case 41:
						list.Add(this._stdFixturedDut);
						num = (short)1018888215;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						switch (status)
						{
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsLoaded;
							num = (short)946667568;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsMeasured;
							num = (short)1558249493;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.LoadedOrMeasured:
						{
							FixtureStandard fixtureStandard;
							bool flag2 = fixtureStandard.IsLoadedOrMeasured;
							num = (short)1507393568;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)778502191;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 43:
						list.Add(this._stdSecond2XThru);
						num = (short)1496317983;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						bool flag4;
						if (flag4)
						{
							num = (short)1326579753;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_97;
					}
					case 47:
						num = (short)31129606;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_97:
					num = (short)471924738;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AE:
					num = (short)299499565;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F0:
					num = (short)1467351080;
					num2 = (int)((IntPtr)num);
					continue;
					IL_207:
					num = (short)2068709411;
					num2 = (int)((IntPtr)num);
					continue;
					IL_56B:
					num4++;
					num = (short)1200226353;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_73C:
			return list.ToArray();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00020508 File Offset: 0x0001E708
		public override string[] Get_Warnings_Of_Stds()
		{
			short num = (short)1427767296;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				string[] warnings_Of_Stds = base.Get_Warnings_Of_Stds();
				int num2 = 0;
				num = (short)315904991;
				short num3 = num;
				num = (short)789533663;
				int num4;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_3D5:
					num = (short)105644040;
					num4 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_3E9;
				default:
					goto IL_3E9;
				}
				int num5;
				for (;;)
				{
					IL_3A6:
					num = (short)549388289;
					if (num != 0)
					{
					}
					switch (num4)
					{
					case 0:
					{
						double[] freq;
						string item = string.Format("The Second 2X Thru S11 has more loss than S21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq[num5]);
						num = (short)761659404;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						double[] freq2;
						if (num5 < freq2.Length)
						{
							num = (short)1915420682;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BF;
					}
					case 2:
						if (num5 > 0)
						{
							num = (short)445382669;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_450;
					case 3:
					case 20:
						num = (short)1365311495;
						num4 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_450;
					case 5:
						goto IL_3BF;
					case 6:
					{
						double[] freq2;
						string item2 = string.Format("The 2X Thru S11 has more loss than S21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq2[num5]);
						num = (short)1718812689;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						if (num2 >= warnings_Of_Stds.Length)
						{
							num = (short)158662675;
							num4 = (int)((IntPtr)num);
							continue;
						}
						string item3 = warnings_Of_Stds[num2];
						list.Add(item3);
						num2++;
						num = (short)1419771924;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (num5 >= 0)
						{
							num = (short)1440940057;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_450;
					case 9:
						num = (short)1647575041;
						num4 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						string item2 = string.Empty;
						num = (short)1817051158;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					case 12:
					{
						string item;
						list.Add(item);
						num = (short)901840900;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						num = (short)1067188239;
						num4 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						string item = string.Empty;
						num = (short)985268245;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						double[] freq;
						if (num5 < freq.Length)
						{
							num = (short)39256078;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_450;
					}
					case 16:
						if (num5 >= 0)
						{
							num = (short)610402327;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BF;
					case 17:
					case 18:
					{
						string item2;
						list.Add(item2);
						num = (short)1587085317;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						num5 = this.Get_Index_Where_MagS11_MoreLossyThan_MagS21(this._std2XThru);
						num = (short)1207238672;
						num4 = (int)((IntPtr)num);
						continue;
					case 21:
					{
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)669908992;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double[] freq;
						string item = string.Format("The Second Thru S11 has more loss than S21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq[num5]);
						num = (short)60489739;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 22:
					{
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)1405485062;
							num4 = (int)((IntPtr)num);
							continue;
						}
						double[] freq2;
						string item2 = string.Format("The Thru S11 has more loss than S21 at {0} MHz, so AFR results above that frequency may not be accurate;", freq2[num5]);
						num = (short)477233170;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						double[] freq2 = this._std2XThru.Freq;
						num = (short)194510872;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (num5 > 0)
						{
							num = (short)346947593;
							num4 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BF;
					case 25:
					{
						double[] freq = this._stdSecond2XThru.Freq;
						num = (short)1907032066;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				continue;
				IL_3BF:
				num = (short)567738368;
				num5 = this.Get_Index_Where_MagS11_MoreLossyThan_MagS21(this._stdSecond2XThru);
				goto IL_3D5;
				IL_3E9:
				num = (short)1756364800;
				if (num == 0)
				{
				}
				num = (short)259850243;
				num4 = (int)((IntPtr)num);
				goto IL_3A6;
			}
			IL_450:
			return list.ToArray();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0002096C File Offset: 0x0001EB6C
		protected int Get_Index_Where_MagS11_MoreLossyThan_MagS21(FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard_0)
		{
			short num = (short)1275330560;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_155;
				case 1:
					num = (short)1620180993;
					if (num != 0)
					{
					}
					break;
				case 2:
				{
					double[] array;
					int num3;
					double[] array2;
					if (array[num3] > array2[num3])
					{
						num = (short)618332160;
						num = (short)116916231;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3++;
					num = (short)1617428481;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					return -1;
				case 4:
					goto IL_6E;
				case 5:
				{
					double[] array;
					int num3;
					if (num3 >= array.Length)
					{
						num = (short)1845755907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2116681730;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					if (fixtureSingleEndedThruStandard_0.IsLoadedOrMeasured)
					{
						num = (short)1757151236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return -1;
				case 7:
				{
					int num3;
					return num3;
				}
				case 8:
					num = (short)1322778630;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					break;
				default:
					goto IL_155;
				}
				num = (short)1809031198;
				short num4 = num;
				num = (short)1144889374;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_6E:
					double[] array = cp.f(fixtureSingleEndedThruStandard_0.S11);
					double[] array2 = cp.f(fixtureSingleEndedThruStandard_0.S21);
					int num3 = 0;
					num = (short)1104543753;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					num = (short)1711931392;
					if (num == 0)
					{
					}
					num = (short)292749317;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_155:
				if (fixtureSingleEndedThruStandard_0 == null)
				{
					break;
				}
				num = (short)1776287752;
				num2 = (int)((IntPtr)num);
			}
			return -1;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00020B18 File Offset: 0x0001ED18
		public SingleEndedFixtureDataCollection ExtractedFixturesData
		{
			get
			{
				short num = (short)963354144;
				short num2 = num;
				num = (short)233610784;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1634795521;
					if (num == 0)
					{
					}
					num = (short)1802240000;
					if (num == 0)
					{
					}
					num = (short)424607745;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this._extractedFixturesData = new SingleEndedFixtureDataCollection(this.theAFR);
						num = (short)1896808450;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_B7;
					}
					if (this._extractedFixturesData != null)
					{
						goto IL_C0;
					}
					num = (short)2132344832;
					num3 = (int)((IntPtr)num);
				}
				IL_B7:
				num = (short)930086912;
				IL_C0:
				return this._extractedFixturesData;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00020BEC File Offset: 0x0001EDEC
		protected override void ResetExtractedFixturesData()
		{
			short num = (short)74647138;
			short num2 = num;
			num = (short)44828258;
			switch (num2 == num)
			{
			default:
				num = (short)450887680;
				if (num == 0)
				{
				}
				num = (short)243597313;
				if (num == 0)
				{
				}
				num = (short)535298048;
				this.ExtractedFixturesData.Reset(this.theAFR.GetAllMeasuringFixturesNames());
				return;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00020C6C File Offset: 0x0001EE6C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00020CE8 File Offset: 0x0001EEE8
		public Complex[] S11A
		{
			get
			{
				short num = (short)1583253746;
				short num2 = num;
				num = (short)1515423986;
				switch (num2 == num)
				{
				default:
					num = (short)1598488576;
					if (num == 0)
					{
					}
					num = (short)1689518081;
					if (num == 0)
					{
					}
					num = (short)1248395264;
					return this.ExtractedFixturesData[FixtureNames.FixtureA].S11;
				}
			}
			protected set
			{
				short num = (short)689819967;
				short num2 = num;
				num = (short)887476543;
				switch (num2 == num)
				{
				default:
					num = (short)515112961;
					if (num == 0)
					{
					}
					num = (short)483065856;
					if (num == 0)
					{
					}
					num = (short)89980928;
					this.ExtractedFixturesData[FixtureNames.FixtureA].S11 = value;
					return;
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00020D64 File Offset: 0x0001EF64
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00020DE0 File Offset: 0x0001EFE0
		public Complex[] S12A
		{
			get
			{
				short num = (short)161955178;
				short num2 = num;
				num = (short)1018576234;
				switch (num2 == num)
				{
				default:
					num = (short)293339136;
					if (num == 0)
					{
					}
					num = (short)106692609;
					if (num == 0)
					{
					}
					num = (short)1083441152;
					return this.ExtractedFixturesData[FixtureNames.FixtureA].S12;
				}
			}
			protected set
			{
				short num = (short)563544581;
				short num2 = num;
				num = (short)495124997;
				switch (num2 == num)
				{
				default:
					num = (short)696713217;
					if (num == 0)
					{
					}
					num = (short)1220673536;
					if (num == 0)
					{
					}
					num = (short)2032992256;
					this.ExtractedFixturesData[FixtureNames.FixtureA].S12 = value;
					return;
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00020E5C File Offset: 0x0001F05C
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		public Complex[] S21A
		{
			get
			{
				short num = (short)178566835;
				short num2 = num;
				num = (short)349550259;
				switch (num2 == num)
				{
				default:
					num = (short)409731072;
					if (num == 0)
					{
					}
					num = (short)54525953;
					if (num == 0)
					{
					}
					num = (short)440074240;
					return this.ExtractedFixturesData[FixtureNames.FixtureA].S21;
				}
			}
			protected set
			{
				short num = (short)1786249217;
				if (num == 0)
				{
				}
				num = (short)930445707;
				short num2 = num;
				num = (short)348289419;
				switch (num2 == num)
				{
				default:
					num = (short)1752236032;
					if (num == 0)
					{
					}
					num = (short)1189216256;
					this.ExtractedFixturesData[FixtureNames.FixtureA].S21 = value;
					return;
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00020F54 File Offset: 0x0001F154
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00020FD0 File Offset: 0x0001F1D0
		public Complex[] S22A
		{
			get
			{
				short num = (short)816581769;
				short num2 = num;
				num = (short)692849801;
				switch (num2 == num)
				{
				default:
					num = (short)79167489;
					if (num == 0)
					{
					}
					num = (short)1878917120;
					if (num == 0)
					{
					}
					num = (short)101842944;
					return this.ExtractedFixturesData[FixtureNames.FixtureA].S22;
				}
			}
			protected set
			{
				short num = (short)818935369;
				short num2 = num;
				num = (short)1590228553;
				switch (num2 == num)
				{
				default:
					num = (short)972947457;
					if (num == 0)
					{
					}
					num = (short)1612316672;
					if (num == 0)
					{
					}
					num = (short)979697664;
					this.ExtractedFixturesData[FixtureNames.FixtureA].S22 = value;
					return;
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0002104C File Offset: 0x0001F24C
		protected override void Characterize_ReflectsA()
		{
			short num = (short)1561729514;
			short num2 = num;
			num = (short)1838619114;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1276248064;
				if (num == 0)
				{
				}
				num = (short)790364161;
				if (num == 0)
				{
				}
				num = (short)1782710272;
				FixtureSingleEndedReflectStandard stdAOpen = this.GetStdAOpen();
				FixtureSingleEndedReflectStandard stdAShort = this.GetStdAShort();
				List<Complex[]> list = this.Characterize_Reflects(FixtureNames.FixtureA, stdAOpen, stdAShort);
				this.S11A = list[0];
				this.S12A = list[1];
				this.S21A = list[2];
				this.S22A = list[3];
				return;
			}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00021104 File Offset: 0x0001F304
		protected List<Complex[]> Characterize_Reflects(FixtureNames fixName, FixtureSingleEndedReflectStandard openStd, FixtureSingleEndedReflectStandard shortStd)
		{
			short num = (short)167837696;
			switch (num)
			{
			}
			List<Complex[]> list;
			for (;;)
			{
				bool flag = false;
				num = (short)213319682;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					OnePortCharacterizationArgs onePortCharacterizationArgs;
					bool flag2;
					OnePortCharacterizationArgs onePortCharacterizationArgs2;
					switch (num2)
					{
					case 0:
						num = (short)1698103296;
						onePortCharacterizationArgs.S11 = openStd.S11;
						num = (short)1210843137;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_14F;
					case 2:
						if (openStd != null)
						{
							num = (short)1109000196;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_39E;
					case 3:
						goto IL_39E;
					case 4:
						flag = openStd.IsUse();
						num = (short)673054723;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						base.Freqs = openStd.Freq;
						num = (short)1373503508;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						list = AFRWorker.Characterize_UsingOpen(onePortCharacterizationArgs);
						goto IL_2B3;
					case 7:
						if (!flag && flag2)
						{
							num = (short)1287520285;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)468123671;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_1A8;
					case 9:
					case 16:
					case 22:
						goto IL_4AA;
					case 10:
						if (flag && flag2)
						{
							num = (short)1727070219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)768081927;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						list = AFRWorker.Characterize_UsingOpenShort(onePortCharacterizationArgs, onePortCharacterizationArgs2);
						num = (short)84606985;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						num = (short)1310883857;
						short num3 = num;
						num = (short)1416134673;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2B3;
						default:
							num = (short)302710784;
							if (num == 0)
							{
							}
							num = (short)1933967390;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 13:
						if (flag)
						{
							num = (short)554237957;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Freqs = shortStd.Freq;
						num = (short)367329308;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (!flag)
						{
							num = (short)766378011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11E;
					case 15:
						onePortCharacterizationArgs2.S11 = shortStd.S11;
						num = (short)1444282393;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						flag2 = shortStd.IsUse();
						num = (short)2123956232;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (shortStd != null)
						{
							num = (short)1143930897;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A8;
					case 19:
						if (flag)
						{
							num = (short)1516765184;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14F;
					case 20:
					case 28:
						onePortCharacterizationArgs = this.theAFR.method_15(fixName);
						onePortCharacterizationArgs.FreqsMHz = base.Freqs;
						num = (short)749535251;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (!flag2)
						{
							num = (short)1586888728;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11E;
					case 23:
						if (flag)
						{
							num = (short)1353842700;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4AA;
					case 24:
						goto IL_49F;
					case 25:
						goto IL_BE;
					case 26:
						if (flag2)
						{
							num = (short)1879179279;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BE;
					case 27:
						num = (short)530317333;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						list = AFRWorker.Characterize_UsingShort(onePortCharacterizationArgs2);
						num = (short)267976720;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						if (!flag2)
						{
							num = (short)2132213766;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4AA;
					}
					break;
					IL_BE:
					onePortCharacterizationArgs2.Gamma = -1.0;
					list = null;
					num = (short)444858378;
					num2 = (int)((IntPtr)num);
					continue;
					IL_11E:
					num = (short)1524826125;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14F:
					onePortCharacterizationArgs.Gamma = 1.0;
					onePortCharacterizationArgs2 = this.theAFR.method_15(fixName);
					onePortCharacterizationArgs2.FreqsMHz = base.Freqs;
					num = (short)2055143450;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A8:
					num = (short)1666449422;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B3:
					num = (short)187170838;
					num2 = (int)((IntPtr)num);
					continue;
					IL_39E:
					flag2 = false;
					num = (short)732889089;
					if (num == 0)
					{
					}
					num = (short)1016463378;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_49F:
			throw new Exception("Fixture must have at least one OPEN or SHORT standard.");
			IL_4AA:
			Complex[] item = list[0];
			Complex[] item2 = list[1];
			Complex[] item3 = list[2];
			Complex[] item4 = list[3];
			return new List<Complex[]>(4)
			{
				item,
				item2,
				item3,
				item4
			};
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0002160C File Offset: 0x0001F80C
		protected override void Do_InitializePortZ()
		{
			short num = (short)2069889024;
			switch (num)
			{
			}
			for (;;)
			{
				IL_2DF:
				num = (short)146145280;
				num = (short)1156841472;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)249733641;
					short num3 = num;
					num = (short)2144641545;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2DF;
					}
					num = (short)400293888;
					if (num == 0)
					{
					}
					int num5;
					switch (num2)
					{
					default:
					{
						if (!this.HaveAllStdsLoadedOrMeasured())
						{
							num = (short)1637023746;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						int num4 = allMeasuringFixturesNames.Length;
						num5 = 0;
						num = (short)134217731;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return;
					case 2:
						return;
					case 3:
					case 5:
						num = (short)945094667;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						int num4;
						if (num5 < num4)
						{
							num = (short)1188626445;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 6:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1237319688;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
					{
						FixtureNames fixtureNames;
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZSeDUT = this.method_28(fixtureNames);
						num = (short)1663041548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						FixtureNames fixtureNames2;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZSeDUT = this.method_28(fixtureNames2);
						num = (short)1038942218;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1657929735;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 10:
						break;
					case 11:
					{
						int num4;
						if (num5 >= num4)
						{
							num = (short)1977090049;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						FixtureNames fixtureNames = allMeasuringFixturesNames[num5];
						double num6 = this.method_27(fixtureNames);
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe = num6;
						this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe0 = num6;
						num = (short)1155203081;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_22D;
					case 13:
					{
						FixtureNames[] allMeasuringFixturesNames;
						FixtureNames fixtureNames2 = allMeasuringFixturesNames[num5];
						double num7 = this.method_27(fixtureNames2);
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZSe = num7;
						this.theAFR.CalculatedFixtureChars[fixtureNames2].ZSe0 = num7;
						num = (short)1179582465;
						if (num == 0)
						{
						}
						num = (short)176553990;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num5++;
					num = (short)352911365;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22D:
					num5++;
					num = (short)1425801220;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00021918 File Offset: 0x0001FB18
		private double method_27(FixtureNames fixtureNames_0)
		{
			short num = (short)1535574016;
			num = (short)1223918615;
			short num2 = num;
			num = (short)1715635223;
			double result;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_152:
				result = this.theAFR.SystemZ0;
				num = (short)47185926;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)869728256;
				if (num != 0)
				{
					goto IL_11D;
				}
				goto IL_11D;
			}
			ImpedanceProfile[] array;
			for (;;)
			{
				IL_53:
				switch (num3)
				{
				case 0:
					result = this.theAFR.SpecifiedZ0;
					num = (short)243793922;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
					num = (short)1378549764;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					return result;
				case 3:
					if (array != null)
					{
						num = (short)412614657;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_152;
				case 4:
					if (array.Length != 0)
					{
						num = (short)1404698629;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_152;
				case 5:
					goto IL_174;
				case 6:
					num = (short)1882980353;
					if (num == 0)
					{
					}
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
					{
						num = (short)1339359232;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return result;
				}
				break;
			}
			goto IL_11D;
			IL_174:
			double default_MarkerPosition_FixtureZ;
			return array[0].GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			IL_11D:
			default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
			array = this.Get_ImpedanceProfile_MeasuredStd(fixtureNames_0);
			num = (short)1845100547;
			num3 = (int)((IntPtr)num);
			goto IL_53;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00021AAC File Offset: 0x0001FCAC
		private double method_28(FixtureNames fixtureNames_0)
		{
			short num = (short)1164312576;
			num = (short)1881265183;
			short num2 = num;
			num = (short)620287007;
			double result;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_152:
				result = this.theAFR.SystemZ0;
				num = (short)1613889542;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)227803136;
				if (num != 0)
				{
					goto IL_11D;
				}
				goto IL_11D;
			}
			ImpedanceProfile[] array;
			for (;;)
			{
				IL_53:
				switch (num3)
				{
				case 0:
					result = this.theAFR.SpecifiedZ0;
					num = (short)1370554370;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
					num = (short)2058551300;
					num3 = (int)((IntPtr)num);
					continue;
				case 2:
					return result;
				case 3:
					num = (short)1143799809;
					if (num == 0)
					{
					}
					if (array != null)
					{
						num = (short)1419640833;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_152;
				case 4:
					if (array.Length != 0)
					{
						num = (short)1199833093;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_152;
				case 5:
					goto IL_174;
				case 6:
					if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
					{
						num = (short)1043726336;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return result;
				}
				break;
			}
			goto IL_11D;
			IL_174:
			double default_MarkerPosition_FixtureZ;
			return array[0].GetXYData().GetItem2WhereItem1Equals(default_MarkerPosition_FixtureZ);
			IL_11D:
			default_MarkerPosition_FixtureZ = this.theAFR.CalculatedFixtureChars[fixtureNames_0].Get_Default_MarkerPosition_FixtureZ0();
			array = this.Get_ImpedanceProfile_MeasuredFixtureDut(fixtureNames_0);
			num = (short)1285816323;
			num3 = (int)((IntPtr)num);
			goto IL_53;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00021C40 File Offset: 0x0001FE40
		protected override void PrepareFineTuningData()
		{
			short num = (short)94568448;
			switch (num)
			{
			default:
			{
				num = (short)1608908800;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_251;
					case 1:
					case 4:
						num = (short)2037383173;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						FixtureNames fixName;
						this._fineTuningFixturesData[fixName].S11 = co.a<Complex>(this.ExtractedFixturesData[fixName].S11);
						this._fineTuningFixturesData[fixName].S12 = co.a<Complex>(this.ExtractedFixturesData[fixName].S12);
						this._fineTuningFixturesData[fixName].S21 = co.a<Complex>(this.ExtractedFixturesData[fixName].S21);
						this._fineTuningFixturesData[fixName].S22 = co.a<Complex>(this.ExtractedFixturesData[fixName].S22);
						num = (short)1029177347;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						break;
					case 5:
					{
						num = (short)354484224;
						FixtureNames[] array;
						if (num3 >= array.Length)
						{
							num = (short)2096234502;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixName = array[num3];
						num = (short)166199306;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
						num = (short)1336213512;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)993787905;
							if (num == 0)
							{
							}
							num = (short)1190133769;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this._fineTuningFixturesData = new SingleEndedFixtureDataCollection(this.theAFR);
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						this._fineTuningFixturesData.Reset(allMeasuringFixturesNames);
						FixtureNames[] array = allMeasuringFixturesNames;
						num3 = 0;
						num = (short)1566900228;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						return;
					case 10:
					{
						FixtureNames fixName;
						if (this.ExtractedFixturesData.Contains(fixName))
						{
							num = (short)435139870;
							short num4 = num;
							num = (short)1424340254;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)1535770624;
								if (num == 0)
								{
								}
								num = (short)470024194;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						break;
					}
					default:
						goto IL_251;
					}
					num3++;
					num = (short)339738625;
					num2 = (int)((IntPtr)num);
					continue;
					IL_251:
					if (!this.theAFR.GatingOnDutMeasurement)
					{
						return;
					}
					num = (short)101056519;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00021EF4 File Offset: 0x000200F4
		protected override void PrepareFineTuningNormData()
		{
			short num = (short)1235850753;
			short num2 = num;
			num = (short)1933678081;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_FC;
			case 1:
				break;
			default:
				num = (short)1619591168;
				break;
			}
			num = (short)1243873280;
			if (num == 0)
			{
			}
			num = (short)2121400320;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 1:
					goto IL_FC;
				case 2:
					if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
					{
						num = (short)1535246337;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_CB;
				case 3:
					num = (short)1958805506;
					num3 = (int)((IntPtr)num);
					continue;
				}
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					goto IL_FC;
				}
				num = (short)1378811907;
				num3 = (int)((IntPtr)num);
			}
			IL_CB:
			this.theAFR.GetAllMeasuringFixturesNames();
			this.FixtureLengthRotation(this._fineTuningFixturesData);
			this.RenormalizePortZ(this._fineTuningFixturesData);
			this.SaveFixturesToTempFiles(this._fineTuningFixturesData);
			return;
			IL_FC:
			num = (short)40763393;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00022010 File Offset: 0x00020210
		protected override void FillFineTuningNormData(FixtureNames fixtureName, out List<Complex[]> fixtureDataNoDC, out List<Complex[]> fixDutFixtureDataNoDC, out List<double> freqDataNoDC)
		{
			short num;
			for (;;)
			{
				fixtureDataNoDC = new List<Complex[]>();
				fixDutFixtureDataNoDC = new List<Complex[]>();
				freqDataNoDC = new List<double>();
				num = (short)1987706880;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1338048514;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 1:
						if (this.theAFR.CalculatedFixtureChars.Contains(fixtureName))
						{
							num = (short)136380424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20A;
					case 2:
						num = (short)1002373124;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 10:
						num = (short)1315962885;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
						{
							num = (short)213909517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)928645121;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						int num3;
						if (num3 >= base.Freqs.Length)
						{
							num = (short)1326841862;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)297592213;
						short num4 = num;
						num = (short)253552021;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_20A;
						default:
							num = (short)2122317824;
							if (num == 0)
							{
							}
							freqDataNoDC.Add(base.Freqs[num3] * 1000000.0);
							num3++;
							num = (short)108396545;
							if (num == 0)
							{
							}
							num = (short)1992622090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						return;
					case 7:
						return;
					case 8:
						if (!this._fineTuningFixturesData.Contains(fixtureName))
						{
							num = (short)20447243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1920991241;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						if (!this.ExtractedFixturesData.Contains(fixtureName))
						{
							num = (short)95223815;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S11N);
						fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S12N);
						fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S21N);
						fixtureDataNoDC.Add(this._fineTuningFixturesData[fixtureName].S22N);
						fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S11N);
						fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S12N);
						fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S21N);
						fixDutFixtureDataNoDC.Add(this.ExtractedFixturesData[fixtureName].S22N);
						freqDataNoDC = new List<double>(base.Freqs.Length);
						int num3 = 0;
						num = (short)1223753731;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						goto IL_31A;
					case 12:
						return;
					case 13:
						return;
					}
					break;
					IL_20A:
					num = (short)2064908300;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_31A:
			num = (short)153485312;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00022344 File Offset: 0x00020544
		protected override void SaveFineTuningNormData(FixtureNames fixtureName, List<Complex[]> fixDutFixtureDataNoDC)
		{
			short num = (short)1751318528;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num = (short)1969750017;
					if (num == 0)
					{
					}
					if (!this.theAFR.CalculatedFixtureChars.Contains(fixtureName))
					{
						num = (short)1250557954;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)432078851;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
					if (!this._fineTuningFixturesData.Contains(fixtureName))
					{
						num = (short)1018757129;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)679411719;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
					{
						num = (short)270991365;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1024131073;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					return;
				case 6:
					num = (short)1686700032;
					num = (short)1281622020;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					if (this.ExtractedFixturesData.Contains(fixtureName))
					{
						goto IL_1A9;
					}
					num = (short)1329384042;
					short num3 = num;
					num = (short)1156893290;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						num = (short)690814976;
						if (num == 0)
						{
						}
						num = (short)825360392;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 8:
					return;
				case 9:
					return;
				}
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					return;
				}
				num = (short)956694534;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_1A9:
			SParameterDataSet sparameterDataSet = new SParameterDataSet();
			sparameterDataSet.a(this.theAFR.SystemZ0);
			sparameterDataSet.c(new DutPortsMapping(2));
			sparameterDataSet.a(base.Freqs, "MHz");
			sparameterDataSet.a(new c6("S11", fixDutFixtureDataNoDC[0]), false);
			sparameterDataSet.a(new c6("S12", fixDutFixtureDataNoDC[1]), false);
			sparameterDataSet.a(new c6("S21", fixDutFixtureDataNoDC[2]), false);
			sparameterDataSet.a(new c6("S22", fixDutFixtureDataNoDC[3]), false);
			string temporaryFilePathOf = base.GetTemporaryFilePathOf(fixtureName, "");
			base.SaveFixtureFiles_ts10(temporaryFilePathOf, sparameterDataSet, FDYDataFormats.RI);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000225A8 File Offset: 0x000207A8
		protected override void RenormalizePortZ(object object_0 = null)
		{
			short num = (short)639762432;
			switch (num)
			{
			}
			for (;;)
			{
				double num2 = this.theAFR.SystemZ0;
				num = (short)791281674;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureNames fixtureNames;
					int num4;
					SingleEndedFixtureData singleEndedFixtureData;
					double zse;
					Complex[] s11N;
					Complex[] s12N;
					Complex[] s21N;
					Complex[] s22N;
					switch (num3)
					{
					case 0:
					case 17:
						goto IL_429;
					case 1:
						num = (short)1243152392;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_82A;
					case 3:
					case 15:
					case 28:
					case 30:
					case 32:
					case 40:
						goto IL_19F;
					case 4:
					case 27:
						num = (short)1242300427;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_63;
					case 6:
						if (this.theAFR.Worker.ImpedanceIterationIsOngoing)
						{
							num = (short)434176001;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 7:
						if (fixtureNames.IsOnRightSide())
						{
							num = (short)538050599;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F;
					case 8:
						if (this.theAFR.Worker.ImpedanceIterationFixtureName == fixtureNames)
						{
							num = (short)1933049902;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F;
					case 9:
					{
						FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
						SingleEndedFixtureDataCollection singleEndedFixtureDataCollection = ((SingleEndedFixtureDataCollection)object_0) ?? this.ExtractedFixturesData;
						FixtureNames[] array = allMeasuringFixturesNames;
						num4 = 0;
						num = (short)1564868635;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
						{
							num = (short)653131792;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1385758757;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						FixtureNames[] array;
						if (num4 >= array.Length)
						{
							num = (short)320995330;
							num3 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = array[num4];
						num = (short)550240262;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)489881605;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F;
					case 13:
					{
						SingleEndedFixtureDataCollection singleEndedFixtureDataCollection;
						singleEndedFixtureData = singleEndedFixtureDataCollection[fixtureNames];
						singleEndedFixtureData.S11N = co.a<Complex>(singleEndedFixtureData.S11);
						singleEndedFixtureData.S12N = co.a<Complex>(singleEndedFixtureData.S12);
						singleEndedFixtureData.S21N = co.a<Complex>(singleEndedFixtureData.S21);
						singleEndedFixtureData.S22N = co.a<Complex>(singleEndedFixtureData.S22);
						num = (short)1746075670;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						num = (short)320405530;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
						num2 = this.theAFR.SystemZ0;
						num = (short)850067479;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						if (fixtureNames.IsOnLeftSide())
						{
							num = (short)1003487252;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1951399943;
						num3 = (int)((IntPtr)num);
						continue;
					case 19:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)346226732;
							num3 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ1Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)212271136;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)785645589;
						num3 = (int)((IntPtr)num);
						continue;
					case 21:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1178796066;
							num3 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ2Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)1144520707;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)1731657742;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_429;
					case 23:
					case 33:
						goto IL_22E;
					case 24:
						AFRWorker.PortZ2Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)446955550;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
						if (UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							num = (short)1224015915;
							num3 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ1Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)2088960015;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1535377439;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2 = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSeDUT;
						num = (short)1054277632;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
						if (this.theAFR.CalculatedFixtureChars.Contains(fixtureNames))
						{
							num = (short)591921188;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F;
					case 31:
						num2 = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe;
						num = (short)591790097;
						num3 = (int)((IntPtr)num);
						continue;
					case 34:
					{
						double zse2 = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe0;
						double zseDUT = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSeDUT;
						num = (short)461504550;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 35:
					{
						SingleEndedFixtureDataCollection singleEndedFixtureDataCollection;
						if (singleEndedFixtureDataCollection.Contains(fixtureNames))
						{
							num = (short)532873229;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19F;
					}
					case 36:
						num = (short)60882979;
						num3 = (int)((IntPtr)num);
						continue;
					case 37:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)174915625;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22E;
					case 38:
						if (UserSettings.Instance.Tweaks.MeasuredDUTFixtureIMC)
						{
							num = (short)1745813528;
							num3 = (int)((IntPtr)num);
							continue;
						}
						AFRWorker.PortZ2Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)34668572;
						num3 = (int)((IntPtr)num);
						continue;
					case 39:
						goto IL_165;
					case 41:
						num2 = this.theAFR.SpecifiedZ0;
						num = (short)1355808801;
						num3 = (int)((IntPtr)num);
						continue;
					case 42:
					{
						num = (short)895974173;
						short num5 = num;
						num = (short)1130396445;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_165;
						default:
							num = (short)1081081856;
							if (num == 0)
							{
							}
							num = (short)1247281164;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 43:
						AFRWorker.PortZ1Transform(zse, num2, s11N, s12N, s21N, s22N);
						num = (short)675479592;
						num3 = (int)((IntPtr)num);
						continue;
					case 44:
					{
						double zse3 = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe0;
						double zseDUT2 = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSeDUT;
						num = (short)1441005593;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 45:
						if (Math.Abs(zse - num2) <= 5E-324)
						{
							num = (short)1916207146;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63;
					case 46:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1865285661;
					num3 = (int)((IntPtr)num);
					continue;
					IL_63:
					s11N = singleEndedFixtureData.S11N;
					s12N = singleEndedFixtureData.S12N;
					s21N = singleEndedFixtureData.S21N;
					s22N = singleEndedFixtureData.S22N;
					num = (short)2060451858;
					num3 = (int)((IntPtr)num);
					continue;
					IL_165:
					num = (short)599588883;
					num3 = (int)((IntPtr)num);
					continue;
					IL_19F:
					num4++;
					num = (short)1410400260;
					num3 = (int)((IntPtr)num);
					continue;
					IL_22E:
					num = (short)1009909769;
					num3 = (int)((IntPtr)num);
					continue;
					IL_429:
					zse = this.theAFR.CalculatedFixtureChars[fixtureNames].ZSe;
					num = (short)2123431936;
					num = (short)610402349;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_82A:
			num = (short)1301020673;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00022DF0 File Offset: 0x00020FF0
		protected override void FixtureLengthRotation(object object_0 = null)
		{
			short num = (short)768278528;
			switch (num)
			{
			default:
			{
				num = (short)1829779370;
				short num2 = num;
				num = (short)1669281706;
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
				FixtureNames fixtureName;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_2F8:
					fixtureName = calculatedFixtureCharacteristics.FixtureName;
					num = (short)1061814274;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1485766656;
					if (num != 0)
					{
						goto IL_2CE;
					}
					goto IL_2CE;
				}
				int num5;
				CalculatedFixtureCharacteristics[] array;
				for (;;)
				{
					IL_66:
					SingleEndedFixtureData singleEndedFixtureData;
					List<Complex[]> data;
					SingleEndedFixtureData singleEndedFixtureData2;
					switch (num3)
					{
					case 0:
					case 15:
						singleEndedFixtureData.SetData(data);
						num = (short)394461191;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (calculatedFixtureCharacteristics.FixtureLengthChanged)
						{
							num = (short)2088566795;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F3;
					case 2:
					{
						SingleEndedFixtureDataCollection singleEndedFixtureDataCollection = (SingleEndedFixtureDataCollection)object_0;
						if (singleEndedFixtureDataCollection == null)
						{
							num = (short)2032664584;
							num3 = (int)((IntPtr)num);
							continue;
						}
						if ((singleEndedFixtureData2 = singleEndedFixtureDataCollection[fixtureName]) == null)
						{
							goto IL_1D2;
						}
						goto IL_1B5;
					}
					case 3:
					{
						double num4;
						if (Math.Abs(num4) > 5E-324)
						{
							num = (short)1660551174;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F3;
					}
					case 4:
					case 13:
						num = (short)1273167884;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						double num4;
						data = AFRWorker.RotationOnPort1(num4, base.Freqs, singleEndedFixtureData.S11, singleEndedFixtureData.S12, singleEndedFixtureData.S21, singleEndedFixtureData.S22);
						num = (short)1921253391;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_2F8;
					case 7:
						num = (short)1183580160;
						goto IL_1F3;
					case 8:
						goto IL_1D2;
					case 9:
						singleEndedFixtureData2 = this.ExtractedFixturesData[fixtureName];
						goto IL_1B5;
					case 10:
						goto IL_317;
					case 11:
					{
						double calculatedFixturelength = calculatedFixtureCharacteristics.CalculatedFixturelength;
						double editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
						double num4 = calculatedFixturelength - editedFixtureLength;
						num = (short)665649155;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						if (num5 >= array.Length)
						{
							num = (short)1780940810;
							num3 = (int)((IntPtr)num);
							continue;
						}
						calculatedFixtureCharacteristics = array[num5];
						num = (short)24969217;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						if (fixtureName == FixtureNames.FixtureB)
						{
							num = (short)645464069;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double num4;
						data = AFRWorker.RotationOnPort2(num4, base.Freqs, singleEndedFixtureData.S11, singleEndedFixtureData.S12, singleEndedFixtureData.S21, singleEndedFixtureData.S22);
						num = (short)503316480;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_1B5:
					singleEndedFixtureData = singleEndedFixtureData2;
					data = null;
					num = (short)311361550;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1D2:
					num = (short)940965897;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1F3:
					num5++;
					num = (short)416153613;
					num3 = (int)((IntPtr)num);
				}
				goto IL_2CE;
				IL_317:
				num = (short)327221249;
				if (num == 0)
				{
				}
				return;
				IL_2CE:
				array = this.theAFR.CalculatedFixtureChars.ToArray();
				num5 = 0;
				num = (short)2065760260;
				num3 = (int)((IntPtr)num);
				goto IL_66;
			}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00023128 File Offset: 0x00021328
		public override void DeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)1928462336;
			num = (short)1082639971;
			short num2 = num;
			num = (short)935708259;
			switch (num2 == num)
			{
			default:
				num = (short)1424162817;
				if (num == 0)
				{
				}
				num = (short)242221056;
				if (num == 0)
				{
				}
				pnaSession_0.DeembedChannelS2P(args);
				return;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00023198 File Offset: 0x00021398
		public override void UndoDeembedChannels(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)520028160;
			num = (short)1846784694;
			short num2 = num;
			num = (short)214479542;
			switch (num2 == num)
			{
			default:
				num = (short)806682624;
				if (num == 0)
				{
				}
				num = (short)1954807809;
				if (num == 0)
				{
				}
				pnaSession_0.UndoDeembedChannelS2P(args);
				return;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00023208 File Offset: 0x00021408
		public override void DeembedCalSet(PnaSession pnaSession_0, DeembedArgs args)
		{
			short num = (short)1380057088;
			switch (num)
			{
			default:
			{
				num = (short)1859584004;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					case 2:
						num = (short)2106130435;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 3:
					{
						num = (short)1369288957;
						short num3 = num;
						num = (short)339325181;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							num = (short)204668928;
							if (num == 0)
							{
							}
							DeembedPorts[] portsConfig;
							if (num4 >= portsConfig.Length)
							{
								num = (short)1698693121;
								if (num == 0)
								{
								}
								num = (short)1615921160;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPorts deembedPorts = portsConfig[num4];
							num = (short)475201541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
						goto IL_C7;
					case 5:
					{
						DeembedPorts deembedPorts;
						if (deembedPorts.Enable2)
						{
							num = (short)1169489927;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						break;
					case 7:
					{
						DeembedPorts deembedPorts;
						string network2FilePath = deembedPorts.Network2FilePath;
						string extension = Path.GetExtension(network2FilePath);
						string text = network2FilePath.Substring(0, network2FilePath.Length - extension.Length) + "_reversed" + extension;
						base.ReverseS2P(network2FilePath, text);
						deembedPorts.Network2FilePath = text;
						num = (short)1819475974;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_1CE;
					default:
						goto IL_C7;
					}
					num4++;
					num = (short)1218052098;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C7:
					if (args.PortsConfig == null)
					{
						num = (short)231997441;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						DeembedPorts[] portsConfig = args.PortsConfig;
						num4 = 0;
						num = (short)1296302080;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_1CE:
				num = (short)450166784;
				pnaSession_0.DeembedCalSetS2P(args);
				return;
			}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000233F4 File Offset: 0x000215F4
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00023464 File Offset: 0x00021664
		public override string ThruStdFileExtension
		{
			get
			{
				short num = (short)284819456;
				num = (short)1548870205;
				short num2 = num;
				num = (short)533193277;
				switch (num2 == num)
				{
				default:
					num = (short)1102249985;
					if (num == 0)
					{
					}
					num = (short)733347840;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			set
			{
				short num = (short)1417674752;
				num = (short)823645740;
				short num2 = num;
				num = (short)271504940;
				switch (num2 == num)
				{
				default:
					num = (short)1399848961;
					if (num == 0)
					{
					}
					num = (short)22740992;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000234D4 File Offset: 0x000216D4
		public override string ThruStdFileFilter
		{
			get
			{
				short num = (short)1608122368;
				num = (short)147409474;
				short num2 = num;
				num = (short)1294027330;
				switch (num2 == num)
				{
				default:
					num = (short)942866433;
					if (num == 0)
					{
					}
					num = (short)453509120;
					if (num == 0)
					{
					}
					return "S2P Files (*.s2p)|*.s2p|Citifile Files (*.cti;*.cit)|*.cti;*.cit|TS Files(*.ts)|*.ts|SNP Files (*.s*p)|*.s*p";
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00023544 File Offset: 0x00021744
		// (set) Token: 0x06000117 RID: 279 RVA: 0x000235B4 File Offset: 0x000217B4
		public override string ReflectStdFileExtension
		{
			get
			{
				short num = (short)1677787136;
				num = (short)1536224973;
				short num2 = num;
				num = (short)1786769101;
				switch (num2 == num)
				{
				default:
					num = (short)195559425;
					if (num == 0)
					{
					}
					num = (short)1817640960;
					if (num == 0)
					{
					}
					return this.string_1;
				}
			}
			set
			{
				short num = (short)645660672;
				num = (short)1767436621;
				short num2 = num;
				num = (short)1077539149;
				switch (num2 == num)
				{
				default:
					num = (short)2000420865;
					if (num == 0)
					{
					}
					num = (short)2142568448;
					if (num == 0)
					{
					}
					this.string_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00023624 File Offset: 0x00021824
		public override string ReflectStdFileFilter
		{
			get
			{
				short num = (short)939524096;
				num = (short)36504042;
				short num2 = num;
				num = (short)1597702634;
				switch (num2 == num)
				{
				default:
					num = (short)284033025;
					if (num == 0)
					{
					}
					num = (short)1671168000;
					if (num == 0)
					{
					}
					return "S1P Files (*.s1p)|*.s1p|Citifile Files (*.cti;*.cit)|*.cti;*.cit|TS Files(*.ts)|*.ts|SNP Files (*.s*p)|*.s*p";
				}
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00023694 File Offset: 0x00021894
		public override void SaveFixturesToTempFiles(object object_0 = null)
		{
			short num = (short)734658560;
			switch (num)
			{
			default:
			{
				num = (short)2036155708;
				short num2 = num;
				num = (short)1175471420;
				SingleEndedFixtureDataCollection singleEndedFixtureDataCollection;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_3C8:
					singleEndedFixtureDataCollection = (SingleEndedFixtureDataCollection)object_0;
					num = (short)1177157635;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)286261248;
					if (num != 0)
					{
						goto IL_3A3;
					}
					goto IL_3A3;
				}
				int num4;
				FixtureNames[] allMeasuringFixturesNames;
				for (;;)
				{
					IL_66:
					SingleEndedFixtureData singleEndedFixtureData;
					SingleEndedFixtureData singleEndedFixtureData2;
					switch (num3)
					{
					case 0:
					{
						List<Complex> list = singleEndedFixtureData.S11.Where(new Func<Complex, bool>(AFRSingleEndedWorker.<>c.<>9.method_0)).ToList<Complex>();
						list.AddRange(singleEndedFixtureData.S12.Where(new Func<Complex, bool>(AFRSingleEndedWorker.<>c.<>9.method_1)).ToList<Complex>());
						if (list.Count<Complex>() > 0)
						{
							num = (short)1221525520;
							num3 = (int)((IntPtr)num);
							continue;
						}
						SParameterDataSet sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.a(this.theAFR.SystemZ0);
						sparameterDataSet.a(base.Freqs, "MHz");
						sparameterDataSet.a(new c6("S11", singleEndedFixtureData.S11N), false);
						sparameterDataSet.a(new c6("S12", singleEndedFixtureData.S12N), false);
						sparameterDataSet.a(new c6("S21", singleEndedFixtureData.S21N), false);
						sparameterDataSet.a(new c6("S22", singleEndedFixtureData.S22N), false);
						num = (short)1257046017;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						FixtureNames fixtureNames;
						string temporaryFilePathOf = base.GetTemporaryFilePathOf(fixtureNames, (singleEndedFixtureDataCollection != null) ? AFRWorker.FINE_TUNING_FIXTURE_FILE_SUFFIX : "");
						SParameterDataSet sparameterDataSet;
						base.SaveFixtureFiles_ts10(temporaryFilePathOf, sparameterDataSet, FDYDataFormats.RI);
						num = (short)2076180480;
						num = (short)369754122;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (this.theAFR.Worker.ImpedanceIterationIsOngoing)
						{
							num = (short)565837836;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C8;
					case 3:
						if (singleEndedFixtureDataCollection == null)
						{
							num = (short)1606746120;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1329790991;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						FixtureNames fixtureNames;
						if (this.theAFR.Worker.ImpedanceIterationFixtureName == fixtureNames)
						{
							num = (short)676790279;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_154;
					}
					case 5:
					case 14:
						num = (short)312410125;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						FixtureNames fixtureNames;
						singleEndedFixtureData2 = this.ExtractedFixturesData[fixtureNames];
						goto IL_D5;
					}
					case 7:
						goto IL_3C8;
					case 8:
						num = (short)1893990401;
						if (num == 0)
						{
						}
						num = (short)1805254665;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_C0;
					case 10:
						goto IL_154;
					case 11:
						return;
					case 12:
						num = (short)828702724;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
					{
						if (num4 >= allMeasuringFixturesNames.Length)
						{
							num = (short)2013659147;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames = allMeasuringFixturesNames[num4];
						num = (short)1624834050;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						FixtureNames fixtureNames;
						if ((singleEndedFixtureData2 = singleEndedFixtureDataCollection[fixtureNames]) == null)
						{
							goto IL_C0;
						}
						goto IL_D5;
					}
					case 16:
						goto IL_3E6;
					}
					break;
					IL_C0:
					num = (short)176619526;
					num3 = (int)((IntPtr)num);
					continue;
					IL_D5:
					singleEndedFixtureData = singleEndedFixtureData2;
					num = (short)2128019456;
					num3 = (int)((IntPtr)num);
					continue;
					IL_154:
					num4++;
					num = (short)563675150;
					num3 = (int)((IntPtr)num);
				}
				goto IL_3A3;
				IL_3E6:
				throw new Exception("Failed to generate valid AFR results. Please check the loaded data or measurements.");
				IL_3A3:
				allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				num4 = 0;
				num = (short)180813829;
				num3 = (int)((IntPtr)num);
				goto IL_66;
			}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00023A94 File Offset: 0x00021C94
		protected override bool MeasuredPortZSameAsSystemZ0ForAllPorts
		{
			get
			{
				for (;;)
				{
					double systemZ = this.theAFR.SystemZ0;
					CalculatedFixtureCharacteristicsCollection calculatedFixtureChars = this.theAFR.CalculatedFixtureChars;
					int num = 0;
					short num2 = (short)1189531879;
					short num3 = num2;
					num2 = (short)1274073319;
					int num4;
					switch ((num3 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_B0:
						num2 = (short)452853763;
						num4 = (int)((IntPtr)num2);
						break;
					case 1:
						goto IL_C3;
					default:
						goto IL_C3;
					}
					for (;;)
					{
						IL_90:
						switch (num4)
						{
						case 0:
							return true;
						case 1:
							num2 = (short)1830223873;
							if (num2 != 0)
							{
								goto IL_6A;
							}
							goto IL_6A;
						case 2:
							goto IL_6A;
						case 3:
							return false;
						case 4:
							if (Math.Abs(systemZ - calculatedFixtureChars[num].ZSe) <= 5E-324)
							{
								num++;
								num2 = (short)25952258;
								num4 = (int)((IntPtr)num2);
								continue;
							}
							goto IL_B0;
						case 5:
							if (num >= calculatedFixtureChars.Count)
							{
								num2 = (short)154271744;
								num4 = (int)((IntPtr)num2);
								continue;
							}
							num2 = (short)1878917124;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						break;
						IL_6A:
						num2 = (short)1568407557;
						num4 = (int)((IntPtr)num2);
					}
					continue;
					IL_C3:
					num2 = (short)1716453376;
					num2 = (short)1699086336;
					if (num2 == 0)
					{
					}
					num2 = (short)935264257;
					num4 = (int)((IntPtr)num2);
					goto IL_90;
				}
				return true;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00023BE4 File Offset: 0x00021DE4
		public override string[] SaveFixtureFiles(string folder, string baseName, DataFileTypes fileType, FDYDataFormats dataFmt, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)542113792;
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
				num = (short)1727332367;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					double num4;
					FixtureNames fixName;
					double num5;
					SParameterDataSet sparameterDataSet;
					switch (num3)
					{
					case 0:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)985399321;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_194;
					case 1:
						num4 = this.theAFR.SpecifiedZ0;
						num = (short)537067539;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					case 27:
						goto IL_194;
					case 3:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixName, num5, sparameterDataSet);
						num5 = this.theAFR.SystemZ0;
						num = (short)449380363;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_1DB;
					case 5:
					case 15:
						num = (short)1499594760;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)674103312;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
						switch (portOrientation)
						{
						case FixtureFilePortOrientationOption.PLTS:
						case FixtureFilePortOrientationOption.ADS:
							goto IL_2E2;
						case FixtureFilePortOrientationOption.PNA:
						{
							DutPortsMapping dutPortsMapping = new DutPortsMapping(2);
							dutPortsMapping.b(1, 2);
							dutPortsMapping.b(2, 1);
							sparameterDataSet.b(dutPortsMapping);
							double num6 = num4;
							num5 = num4;
							num4 = num6;
							num = (short)288423945;
							num3 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)674365446;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 8:
						if (num2 >= array.Length)
						{
							num = (short)2042429461;
							num3 = (int)((IntPtr)num);
							continue;
						}
						fixName = array[num2];
						sparameterDataSet = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixName, ""), false, false, false);
						sparameterDataSet.a(this.theAFR.SystemZ0);
						num4 = this.theAFR.SystemZ0;
						num5 = this.theAFR.SystemZ0;
						num = (short)552337438;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
					case 16:
						goto IL_2E2;
					case 10:
					case 22:
						num2++;
						num = (short)855244805;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_98;
					case 12:
						num = (short)2046623775;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)139722752;
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)973799436;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_98;
					case 14:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)2009071640;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)962986004;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
					case 19:
						goto IL_29C;
					case 18:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixName, num4, sparameterDataSet);
						num4 = this.theAFR.SystemZ0;
						num = (short)925958148;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)215941121;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29C;
					case 21:
						goto IL_5F1;
					case 23:
						num = (short)767623197;
						num3 = (int)((IntPtr)num);
						continue;
					case 24:
						num4 = this.theAFR.CalculatedFixtureChars[fixName].ZSe;
						num = (short)1944125457;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
						num5 = this.theAFR.SpecifiedZ0;
						num = (short)718077979;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)250150930;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DB;
					case 28:
						num5 = this.theAFR.CalculatedFixtureChars[fixName].ZSe;
						num = (short)1468530690;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)130875420;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1299578880;
						num3 = (int)((IntPtr)num);
						continue;
					case 30:
						if (fixName.IsOnLeftSide())
						{
							num = (short)1135018007;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1710161934;
						num3 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						num = (short)2037450328;
						short num7 = num;
						num = (short)1827210840;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)1323433984;
							if (num == 0)
							{
							}
							if (Math.Abs(this.theAFR.SystemZ0 - num5) > 5E-324)
							{
								num = (short)1866858499;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_98;
						}
						break;
					}
					}
					break;
					IL_98:
					sparameterDataSet.a(new c4[]
					{
						new c4(1, num4),
						new c4(2, num5)
					});
					string fixtureFilePath = base.GetFixtureFilePath(fixName, folder, baseName, fileType);
					base.SaveFixtureFile(fixtureFilePath, sparameterDataSet, fileType, dataFmt);
					list.Add(fixtureFilePath);
					num = (short)592838666;
					num3 = (int)((IntPtr)num);
					continue;
					IL_194:
					num = (short)627638273;
					if (num == 0)
					{
					}
					num = (short)21823501;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1DB:
					num = (short)246087687;
					num3 = (int)((IntPtr)num);
					continue;
					IL_29C:
					num = (short)658898970;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2E2:
					sparameterDataSet.a(new c4[]
					{
						new c4(1, num4),
						new c4(2, num5)
					});
					string fixtureFilePath2 = base.GetFixtureFilePath(fixName, folder, baseName, fileType);
					base.SaveFixtureFile(fixtureFilePath2, sparameterDataSet, fileType, dataFmt);
					list.Add(fixtureFilePath2);
					num = (short)801308694;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_5F1:
			return list.ToArray();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000241E8 File Offset: 0x000223E8
		protected void Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(FixtureNames fixName, double zbefore, SParameterDataSet data)
		{
			short num = (short)700907520;
			switch (num)
			{
			}
			Complex[] array;
			Complex[] array2;
			Complex[] array3;
			Complex[] array4;
			for (;;)
			{
				array = data.a("S11", true).p();
				array2 = data.a("S12", true).p();
				array3 = data.a("S21", true).p();
				array4 = data.a("S22", true).p();
				for (;;)
				{
					num = (short)865337344;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (fixName.IsOnLeftSide())
							{
								num = (short)889651202;
								num2 = (int)((IntPtr)num);
								continue;
							}
							AFRWorker.PortZ1Transform(zbefore, this.theAFR.SystemZ0, array, array2, array3, array4);
							num = (short)1279655939;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						case 3:
							goto IL_AF;
						case 2:
							num = (short)941228032;
							AFRWorker.PortZ2Transform(zbefore, this.theAFR.SystemZ0, array, array2, array3, array4);
							num = (short)723189761;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto Block_3;
					}
					IL_AF:
					num = (short)321747944;
					short num3 = num;
					num = (short)396786664;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_4;
				}
				Block_3:;
			}
			Block_4:
			num = (short)177143809;
			if (num == 0)
			{
			}
			num = (short)1876033536;
			if (num == 0)
			{
			}
			data.a("S11", true).j(array);
			data.a("S12", true).j(array2);
			data.a("S21", true).j(array3);
			data.a("S22", true).j(array4);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000243A0 File Offset: 0x000225A0
		public string[] SaveFixtureFiles_As4Ports(string folder, string baseName, DataFileTypes fileType, FDYDataFormats dataFmt, FixtureFilePortOrientationOption portOrientation)
		{
			short num = (short)1713438720;
			switch (num)
			{
			default:
			{
				num = (short)458293305;
				int num2 = (int)((IntPtr)num);
				string text;
				string text2;
				for (;;)
				{
					FixtureNames? fixtureNames;
					double num3;
					FixtureNames? fixtureNames2;
					SParameterDataSet sparameterDataSet;
					double num4;
					double num5;
					double num6;
					SParameterDataSet sparameterDataSet2;
					SParameterDataSet sparameterDataSet3;
					FixtureNames? fixtureNames3;
					FixtureNames[] allMeasuringFixturesNames;
					FixtureNames? fixtureNames4;
					SParameterDataSet sparameterDataSet4;
					SParameterDataSet sparameterDataSet5;
					FixturesNumberOption fixturesNumber;
					SParameterDataSet sparameterDataSet6;
					switch (num2)
					{
					case 0:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)1133051904;
							num = (short)760807434;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1017970701;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_22E;
					case 2:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)169934899;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_593;
					case 3:
						if (fixtureNames != null)
						{
							num = (short)1387724820;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_668;
					case 4:
						num3 = this.theAFR.CalculatedFixtureChars[fixtureNames.Value].ZSe;
						num = (short)1994915908;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						sparameterDataSet = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixtureNames2.Value, ""), false, false, false);
						num = (short)1526857768;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (portOrientation - FixtureFilePortOrientationOption.PNA <= 1)
						{
							num = (short)1353318472;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_105;
					case 7:
						goto IL_87D;
					case 8:
						goto IL_DB4;
					case 9:
						text = text.Substring(0, text.Length - 3) + "s4p";
						num = (short)1029242926;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num4 = this.theAFR.CalculatedFixtureChars[fixtureNames2.Value].ZSe;
						num = (short)1619132440;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					case 60:
					case 66:
						goto IL_252;
					case 12:
					case 22:
					case 39:
						num4 = this.theAFR.SystemZ0;
						num3 = this.theAFR.SystemZ0;
						num5 = this.theAFR.SystemZ0;
						num6 = this.theAFR.SystemZ0;
						sparameterDataSet2 = null;
						sparameterDataSet3 = null;
						text = string.Empty;
						num = (short)38404099;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
						{
							num = (short)1076756530;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_252;
					case 14:
						goto IL_DAC;
					case 15:
					case 65:
						num = (short)931201024;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_4A5;
					case 17:
						num5 = this.theAFR.CalculatedFixtureChars[fixtureNames3.Value].ZSe;
						num = (short)621674556;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (allMeasuringFixturesNames.Length != 2)
						{
							num = (short)1066401844;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = new FixtureNames?(allMeasuringFixturesNames[0]);
						fixtureNames2 = new FixtureNames?(allMeasuringFixturesNames[1]);
						num = (short)1441792039;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)999489594;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 20:
						sparameterDataSet2 = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixtureNames.Value, ""), false, false, false);
						num = (short)204734508;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						goto IL_DAE;
					case 23:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixtureNames4.Value, num6, sparameterDataSet3);
						num = (short)361234473;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						if (fixtureNames3 != null)
						{
							num = (short)796327953;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num5 = num4;
						num = (short)931463234;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						switch (portOrientation)
						{
						case FixtureFilePortOrientationOption.PLTS:
							goto IL_167;
						case FixtureFilePortOrientationOption.PNA:
						{
							DutPortsMapping dutPortsMapping = new DutPortsMapping(4);
							dutPortsMapping.b(1, 3);
							dutPortsMapping.b(2, 1);
							dutPortsMapping.b(3, 4);
							dutPortsMapping.b(4, 2);
							sparameterDataSet4.b(dutPortsMapping);
							double num7 = num4;
							double num8 = num3;
							double num9 = num5;
							double num10 = num6;
							num4 = num8;
							num3 = num10;
							num5 = num7;
							num6 = num9;
							num = (short)325845061;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureFilePortOrientationOption.ADS:
						{
							DutPortsMapping dutPortsMapping2 = new DutPortsMapping(4);
							dutPortsMapping2.b(1, 1);
							dutPortsMapping2.b(2, 3);
							dutPortsMapping2.b(3, 2);
							dutPortsMapping2.b(4, 4);
							sparameterDataSet4.b(dutPortsMapping2);
							double num11 = num5;
							num5 = num3;
							num3 = num11;
							num = (short)2135687199;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							num = (short)1644494904;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 26:
						sparameterDataSet5 = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixtureNames3.Value, ""), false, false, false);
						goto IL_46F;
					case 27:
					case 64:
						num = (short)142737456;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					case 45:
					case 49:
						goto IL_593;
					case 29:
						if (fixtureNames3 != null)
						{
							num = (short)1232273470;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87D;
					case 30:
						num = (short)1060831269;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					case 35:
					case 69:
						goto IL_167;
					case 32:
						if (text.ToLower().EndsWith("s2p"))
						{
							num = (short)1331363849;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_609;
					case 33:
						num = (short)1019674625;
						if (num == 0)
						{
						}
						switch (fixturesNumber)
						{
						case FixturesNumberOption.FixtureA:
							num = (short)1443627079;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureAB:
							num = (short)839909394;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureA1B16:
							num = (short)1346175035;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)154009630;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 34:
						goto IL_DB0;
					case 36:
						if (fixtureNames4 != null)
						{
							num = (short)1842872343;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_68C;
					case 37:
						goto IL_DB2;
					case 38:
						sparameterDataSet3 = SParameterDataSet.a(base.GetTemporaryFilePathOf(fixtureNames4.Value, ""), false, false, false);
						num = (short)1049165851;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						if (fixtureNames3 != null)
						{
							num = (short)1305542682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet5 = sparameterDataSet;
						num = (short)650379279;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						goto IL_68C;
					case 42:
						goto IL_105;
					case 43:
						goto IL_668;
					case 44:
						if (fixtureNames4 != null)
						{
							num = (short)176488486;
							num2 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet3 = sparameterDataSet2;
						num = (short)1560936512;
						num2 = (int)((IntPtr)num);
						continue;
					case 46:
						goto IL_609;
					case 47:
						if (fixtureNames2 != null)
						{
							num = (short)1463353349;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DB4;
					case 48:
						if (this.theAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
						{
							num = (short)815333380;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)127139842;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						num4 = this.theAFR.SpecifiedZ0;
						num5 = this.theAFR.SpecifiedZ0;
						num = (short)489553931;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
						num3 = this.theAFR.SpecifiedZ0;
						num6 = this.theAFR.SpecifiedZ0;
						num = (short)718602268;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
						goto IL_DC5;
					case 53:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixtureNames.Value, num3, sparameterDataSet2);
						num3 = this.theAFR.SystemZ0;
						num = (short)289996836;
						num2 = (int)((IntPtr)num);
						continue;
					case 54:
						text2 = text2.Substring(0, text2.Length - 3) + "s4p";
						num = (short)1425342465;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
						if (base.NormalizePortZWhenSavingFixtureFiles)
						{
							num = (short)2020868149;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4A5;
					case 56:
					{
						num = (short)940321613;
						short num12 = num;
						num = (short)557329229;
						switch ((num12 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_46F;
						default:
							num = (short)298385408;
							if (num == 0)
							{
							}
							num = (short)483065891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 57:
						goto IL_3A1;
					case 58:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixtureNames2.Value, num4, sparameterDataSet);
						num4 = this.theAFR.SystemZ0;
						num = (short)21954589;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						if (allMeasuringFixturesNames.Length != 4)
						{
							num = (short)389087266;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = new FixtureNames?(allMeasuringFixturesNames[0]);
						fixtureNames2 = new FixtureNames?(allMeasuringFixturesNames[1]);
						fixtureNames4 = new FixtureNames?(allMeasuringFixturesNames[2]);
						fixtureNames3 = new FixtureNames?(allMeasuringFixturesNames[3]);
						num = (short)1422786582;
						num2 = (int)((IntPtr)num);
						continue;
					case 61:
						num6 = this.theAFR.CalculatedFixtureChars[fixtureNames4.Value].ZSe;
						num = (short)501350449;
						num2 = (int)((IntPtr)num);
						continue;
					case 62:
						this.Normalize_PortZ_to_SystemZ0_WhenSavingFixtureFiles(fixtureNames3.Value, num5, sparameterDataSet5);
						num = (short)299106311;
						num2 = (int)((IntPtr)num);
						continue;
					case 63:
						num = (short)463405062;
						num2 = (int)((IntPtr)num);
						continue;
					case 67:
						if (text2.ToLower().EndsWith("s2p"))
						{
							num = (short)1551368246;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22E;
					case 68:
						if (fixtureNames4 != null)
						{
							num = (short)492765245;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num6 = num3;
						num = (short)955514925;
						num2 = (int)((IntPtr)num);
						continue;
					case 70:
						if (portOrientation != FixtureFilePortOrientationOption.PLTS)
						{
							num = (short)2092236863;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_105;
					case 71:
						if (allMeasuringFixturesNames.Length != 1)
						{
							num = (short)1436811278;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixtureNames = new FixtureNames?(allMeasuringFixturesNames[0]);
						num = (short)1068695564;
						num2 = (int)((IntPtr)num);
						continue;
					case 72:
					{
						DutPortsMapping dutPortsMapping3 = new DutPortsMapping(4);
						dutPortsMapping3.b(1, 1);
						dutPortsMapping3.b(2, 3);
						dutPortsMapping3.b(3, 2);
						dutPortsMapping3.b(4, 4);
						sparameterDataSet6.b(dutPortsMapping3);
						double num13 = num5;
						num5 = num3;
						num3 = num13;
						num = (short)565968938;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 73:
						break;
					default:
						goto IL_3A1;
					}
					sparameterDataSet4 = this.method_29(sparameterDataSet, sparameterDataSet5);
					num = (short)701628441;
					num2 = (int)((IntPtr)num);
					continue;
					IL_105:
					sparameterDataSet6.a(new c4[]
					{
						new c4(1, num4),
						new c4(2, num3),
						new c4(3, num5),
						new c4(4, num6)
					});
					text = base.GetFixtureFilePath(fixtureNames.Value, folder, baseName, fileType);
					num = (short)542113824;
					num2 = (int)((IntPtr)num);
					continue;
					IL_167:
					sparameterDataSet4.a(new c4[]
					{
						new c4(1, num4),
						new c4(2, num3),
						new c4(3, num5),
						new c4(4, num6)
					});
					text2 = base.GetFixtureFilePath(fixtureNames2.Value, folder, baseName, fileType);
					num = (short)656670787;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22E:
					base.SaveFixtureFile(text2, sparameterDataSet4, fileType, dataFmt);
					num = (short)2088828936;
					num2 = (int)((IntPtr)num);
					continue;
					IL_252:
					num = (short)530317331;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A1:
					if (!this.theAFR.IsSingleEnded)
					{
						num = (short)1368719381;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureNames = null;
					fixtureNames2 = null;
					fixtureNames4 = null;
					fixtureNames3 = null;
					allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
					fixturesNumber = this.theAFR.FixturesNumber;
					num = (short)727515169;
					num2 = (int)((IntPtr)num);
					continue;
					IL_46F:
					num = (short)980484161;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4A5:
					sparameterDataSet6 = this.method_29(sparameterDataSet2, sparameterDataSet3);
					num = (short)374145094;
					num2 = (int)((IntPtr)num);
					continue;
					IL_593:
					num = (short)1772552247;
					num2 = (int)((IntPtr)num);
					continue;
					IL_609:
					base.SaveFixtureFile(text, sparameterDataSet6, fileType, dataFmt);
					num = (short)461111339;
					num2 = (int)((IntPtr)num);
					continue;
					IL_668:
					sparameterDataSet = null;
					sparameterDataSet5 = null;
					text2 = string.Empty;
					num = (short)2107703343;
					num2 = (int)((IntPtr)num);
					continue;
					IL_68C:
					num6 = this.theAFR.SystemZ0;
					num = (short)1856045072;
					num2 = (int)((IntPtr)num);
					continue;
					IL_87D:
					num5 = this.theAFR.SystemZ0;
					num = (short)1435500617;
					num2 = (int)((IntPtr)num);
				}
				IL_DAC:
				return null;
				IL_DAE:
				return null;
				IL_DB0:
				return null;
				IL_DB2:
				return null;
				IL_DB4:
				return new string[]
				{
					text,
					text2
				};
				IL_DC5:
				return null;
			}
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00025174 File Offset: 0x00023374
		private SParameterDataSet method_29(SParameterDataSet sparameterDataSet_0, SParameterDataSet sparameterDataSet_1)
		{
			short num = (short)824442880;
			switch (num)
			{
			default:
			{
				num = (short)1325662208;
				double[] array;
				Complex[] array2;
				for (;;)
				{
					array = sparameterDataSet_0.a(SParameterFrequencyUnit.MHz);
					array2 = new Complex[array.Length];
					int num2 = 0;
					num = (short)293601281;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 >= array.Length)
							{
								num = (short)754843651;
								num3 = (int)((IntPtr)num);
								continue;
							}
							array2[num2] = Complex.Zero;
							num2++;
							num = (short)1733689346;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
						case 2:
						{
							num = (short)965671035;
							short num4 = num;
							num = (short)701560955;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_110;
							default:
								num = (short)21561344;
								if (num == 0)
								{
								}
								num = (short)903610368;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_FF;
						}
						break;
					}
				}
				IL_FF:
				num = (short)264568833;
				if (num == 0)
				{
				}
				IL_110:
				c6 c = new c6("S11", sparameterDataSet_0.a("S11", true).p());
				c6 c2 = new c6("S12", sparameterDataSet_0.a("S12", true).p());
				c6 c3 = new c6("S13", array2);
				c6 c4 = new c6("S14", array2);
				c6 c5 = new c6("S21", sparameterDataSet_0.a("S21", true).p());
				c6 c6 = new c6("S22", sparameterDataSet_0.a("S22", true).p());
				c6 c7 = new c6("S23", array2);
				c6 c8 = new c6("S24", array2);
				c6 c9 = new c6("S31", array2);
				c6 c10 = new c6("S32", array2);
				c6 c11 = new c6("S33", sparameterDataSet_1.a("S11", true).p());
				c6 c12 = new c6("S34", sparameterDataSet_1.a("S12", true).p());
				c6 c13 = new c6("S41", array2);
				c6 c14 = new c6("S42", array2);
				c6 c15 = new c6("S43", sparameterDataSet_1.a("S21", true).p());
				c6 c16 = new c6("S44", sparameterDataSet_1.a("S22", true).p());
				SParameterDataSet sparameterDataSet = new SParameterDataSet();
				sparameterDataSet.c(new DutPortsMapping(4));
				sparameterDataSet.a(array, "MHz", new c6[]
				{
					c,
					c2,
					c3,
					c4,
					c5,
					c6,
					c7,
					c8,
					c9,
					c10,
					c11,
					c12,
					c13,
					c14,
					c15,
					c16
				});
				sparameterDataSet.a(this.theAFR.SystemZ0);
				Complex complex = sparameterDataSet_0.v()[0].c();
				Complex complex2 = sparameterDataSet_0.v()[1].c();
				Complex complex3 = sparameterDataSet_1.v()[0].c();
				Complex complex4 = sparameterDataSet_1.v()[1].c();
				sparameterDataSet.a(new c4[]
				{
					new c4(1, complex),
					new c4(2, complex2),
					new c4(3, complex3),
					new c4(4, complex4)
				});
				return sparameterDataSet;
			}
			}
		}

		// Token: 0x0400001F RID: 31
		protected FixtureSingleEndedThruStandard _std2XThru;

		// Token: 0x04000020 RID: 32
		protected FixtureSingleEndedThruStandard _stdSecond2XThru;

		// Token: 0x04000021 RID: 33
		private FixtureStandardCollection fixtureStandardCollection_0;

		// Token: 0x04000022 RID: 34
		protected FixtureSingleEndedThruStandard _stdFixturedDut;

		// Token: 0x04000023 RID: 35
		protected FixtureSingleEndedReflectStandard _stdOnePortFixutreDut;

		// Token: 0x04000024 RID: 36
		protected FixtureSingleEndedMultiportStandard _stdMultiportFixtureDut;

		// Token: 0x04000025 RID: 37
		protected SingleEndedFixtureDataCollection _extractedFixturesData;

		// Token: 0x04000026 RID: 38
		protected SingleEndedFixtureDataCollection _fineTuningFixturesData;

		// Token: 0x04000027 RID: 39
		private string string_0 = "*.s2p";

		// Token: 0x04000028 RID: 40
		private string string_1 = "*.s1p";
	}
}
