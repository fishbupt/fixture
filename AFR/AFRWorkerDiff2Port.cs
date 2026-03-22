using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000060 RID: 96
	[ComVisible(false)]
	public class AFRWorkerDiff2Port : AFRDifferentialWorker
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x000021E4 File Offset: 0x000003E4
		public AFRWorkerDiff2Port(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00075EE4 File Offset: 0x000740E4
		public override FixtureStandard StdSecond2XThru
		{
			get
			{
				short num = (short)543096832;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_83;
					case 1:
						num = (short)584318977;
						if (num == 0)
						{
							goto IL_50;
						}
						goto IL_50;
					case 2:
						this._stdSecond2XThru = new FixtureDifferentialThruStandard(FixtureNames.Thru, StandardTypes.Std2nd2xThru);
						break;
					default:
						goto IL_83;
					}
					IL_23:
					num = (short)2005860352;
					num = (short)1730871297;
					num2 = (int)((IntPtr)num);
					continue;
					IL_83:
					if (this._stdSecond2XThru == null)
					{
						num = (short)1972633602;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_50:
					num = (short)309549557;
					short num3 = num;
					num = (short)424368629;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_23;
					}
					break;
				}
				num = (short)1290272768;
				if (num == 0)
				{
				}
				return this._stdSecond2XThru;
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00075FB8 File Offset: 0x000741B8
		public override void LoadStdSecond2XThru(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			short num;
			for (;;)
			{
				fixtureDifferentialThruStandard = (this.StdSecond2XThru as FixtureDifferentialThruStandard);
				if (base.LoadThruStandard(filePath, fixtureDifferentialThruStandard, funcRemapPorts, true))
				{
					goto IL_6C;
				}
				num = (short)9641727;
				short num2 = num;
				num = (short)440606463;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_49;
				}
			}
			IL_49:
			num = (short)38666241;
			if (num == 0)
			{
			}
			num = (short)1834745856;
			if (num == 0)
			{
			}
			return;
			IL_6C:
			num = (short)1919680512;
			fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00076058 File Offset: 0x00074258
		public override void MeasureStdSecond2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1359282176;
			num = (short)829620225;
			if (num == 0)
			{
			}
			num = (short)216348905;
			short num2 = num;
			num = (short)185940201;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1507721216;
				if (num == 0)
				{
				}
				int p1positive = pnaTestPorts[0];
				int p2positive = pnaTestPorts[1];
				int p1negative = pnaTestPorts[2];
				int p2negative = pnaTestPorts[3];
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.StdSecond2XThru as FixtureDifferentialThruStandard;
				base.MeasureThruStandard(pnaSession_0, p1positive, p2positive, p1negative, p2negative, fixtureDifferentialThruStandard);
				fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0007610C File Offset: 0x0007430C
		public FixtureDifferentialReflectStandard GetStdBOpen()
		{
			short num;
			while (this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdOpen))
			{
				num = (short)397355738;
				short num2 = num;
				num = (short)473574106;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1962934272;
					if (num == 0)
					{
					}
					num = (short)1504575489;
					if (num == 0)
					{
					}
					return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdOpen) as FixtureDifferentialReflectStandard;
				}
			}
			num = (short)1291386880;
			return null;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00076198 File Offset: 0x00074398
		public override void MeasureStdBOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1449984000;
			num = (short)1421133520;
			short num2 = num;
			num = (short)1289209552;
			switch (num2 == num)
			{
			default:
			{
				num = (short)509476865;
				if (num == 0)
				{
				}
				num = (short)297205760;
				if (num == 0)
				{
				}
				int p1positive = pnaTestPorts[0];
				int p1negative = pnaTestPorts[1];
				FixtureDifferentialReflectStandard stdBOpen = this.GetStdBOpen();
				base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, stdBOpen);
				stdBOpen.Length = base.CalcFixtureLengthUsingOpen(stdBOpen.Freq, stdBOpen.Sdd11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00076238 File Offset: 0x00074438
		public FixtureDifferentialReflectStandard GetStdBShort()
		{
			short num;
			while (this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdShort))
			{
				num = (short)1704077577;
				short num2 = num;
				num = (short)164178185;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)93257729;
					if (num == 0)
					{
					}
					num = (short)1878392832;
					if (num == 0)
					{
					}
					return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdShort) as FixtureDifferentialReflectStandard;
				}
			}
			num = (short)2125004800;
			return null;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000762C4 File Offset: 0x000744C4
		public override void MeasureStdBShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1497497600;
			num = (short)316276737;
			if (num == 0)
			{
			}
			num = (short)1856401620;
			short num2 = num;
			num = (short)1990422740;
			switch (num2 == num)
			{
			default:
			{
				num = (short)947257344;
				if (num == 0)
				{
				}
				int p1positive = pnaTestPorts[0];
				int p1negative = pnaTestPorts[1];
				FixtureDifferentialReflectStandard stdBShort = this.GetStdBShort();
				base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, stdBShort);
				stdBShort.Length = base.CalcFixtureLengthUsingShort(stdBShort.Freq, stdBShort.Sdd11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00076364 File Offset: 0x00074564
		protected override void Do_CalculateStandardsLength()
		{
			short num = (short)346357760;
			num = (short)1859059713;
			if (num == 0)
			{
			}
			num = (short)135625219;
			short num2 = num;
			num = (short)1959098883;
			switch (num2 == num)
			{
			default:
				num = (short)572456960;
				if (num == 0)
				{
				}
				base.CalculateStandardsLength_FixtureAFixtureB();
				return;
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000763D4 File Offset: 0x000745D4
		protected override void CalculateStandardsLength_FixturedDUT()
		{
			short num = (short)329711616;
			switch (num)
			{
			default:
			{
				num = (short)2092695553;
				if (num != 0)
				{
				}
				double num4;
				double num5;
				for (;;)
				{
					double[] array = this.Std2XThru.Freq;
					Complex[] array2 = (this.Std2XThru as FixtureDifferentialThruStandard).Sdd11;
					Complex[] array3 = (this.StdFixturedDut as FixtureDifferentialThruStandard).Sdd11;
					Complex[] array4 = (this.Std2XThru as FixtureDifferentialThruStandard).Sdd22;
					Complex[] array5 = (this.StdFixturedDut as FixtureDifferentialThruStandard).Sdd22;
					Complex[] array6 = (this.Std2XThru as FixtureDifferentialThruStandard).Sdd21;
					Complex[] array7 = (this.StdFixturedDut as FixtureDifferentialThruStandard).Sdd21;
					num = (short)701759488;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!AFRWorker.NeedInterpolation(array, this.theAFR.IsBandLimitedDevice))
							{
								goto IL_35;
							}
							num = (short)370085184;
							short num3 = num;
							num = (short)1836125504;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_154;
							default:
								num = (short)777125888;
								num = (short)735903744;
								if (num == 0)
								{
								}
								num = (short)2014642178;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
							if (num4 + num5 > base.Measured2XThruLength)
							{
								num = (short)333643780;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_328;
						case 2:
							goto IL_154;
						case 3:
							goto IL_35;
						case 4:
							goto IL_370;
						}
						break;
						IL_35:
						TimeDomain timeDomain = new TimeDomain();
						timeDomain.TransformMode = base.TDTransformMode;
						timeDomain.SetFrequencies(array[0], array[array.Length - 1], array.Length);
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array6);
						timeDomain.AutoSetupTimeSpanUsingThru(array, array6, 5, 4);
						double stopTime = timeDomain.StopTime;
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array7);
						timeDomain.AutoSetupTimeSpanUsingThru(array, array7, 5, 4);
						double stopTime2 = timeDomain.StopTime;
						timeDomain.StopTime = Math.Max(stopTime, stopTime2);
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array2);
						Tuple<double, double>[] thru = timeDomain.FD2TD(array, array2, TimeDomainWindowType.Exponential);
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array3);
						Tuple<double, double>[] thruDut = timeDomain.FD2TD(array, array3, TimeDomainWindowType.Exponential);
						num4 = base.CalculateStandardsLength_FixturedDUT(thru, thruDut) * 0.5;
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array4);
						Tuple<double, double>[] thru2 = timeDomain.FD2TD(array, array4, TimeDomainWindowType.Exponential);
						timeDomain.ExtrapolateDC(AFRWorker.DCValueMethod, true, array, array5);
						Tuple<double, double>[] thruDut2 = timeDomain.FD2TD(array, array5, TimeDomainWindowType.Exponential);
						num5 = base.CalculateStandardsLength_FixturedDUT(thru2, thruDut2) * 0.5;
						num = (short)699006977;
						num2 = (int)((IntPtr)num);
						continue;
						IL_154:
						array = AFRWorker.Get_Interpolation_Freqs(array);
						array2 = c1.a(this.Std2XThru.Freq, array2, array);
						array3 = c1.a(this.Std2XThru.Freq, array3, array);
						array4 = c1.a(this.Std2XThru.Freq, array4, array);
						array5 = c1.a(this.Std2XThru.Freq, array5, array);
						array6 = c1.a(this.Std2XThru.Freq, array6, array);
						array7 = c1.a(this.Std2XThru.Freq, array7, array);
						num = (short)866385923;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_328:
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num4;
				this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = base.Measured2XThruLength - num4 - num5;
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num5;
				return;
				IL_370:
				double num6 = base.Measured2XThruLength * (num4 / (num4 + num5));
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num6;
				this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = 0.0;
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = base.Measured2XThruLength - num6;
				return;
			}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000767B0 File Offset: 0x000749B0
		private DifferentialFixtureData FixtureBData
		{
			get
			{
				short num = (short)1745682432;
				num = (short)1004865938;
				short num2 = num;
				num = (short)1048316306;
				switch (num2 == num)
				{
				default:
					num = (short)1918435329;
					if (num == 0)
					{
					}
					num = (short)610271232;
					if (num == 0)
					{
					}
					return base.ExtractedFixturesData[FixtureNames.FixtureB];
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00076828 File Offset: 0x00074A28
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x0007689C File Offset: 0x00074A9C
		public Complex[] Sdd11B
		{
			get
			{
				short num = (short)2015625216;
				num = (short)248499026;
				short num2 = num;
				num = (short)953076562;
				switch (num2 == num)
				{
				default:
					num = (short)1037041665;
					if (num == 0)
					{
					}
					num = (short)2121728000;
					if (num == 0)
					{
					}
					return this.FixtureBData.Sdd11;
				}
			}
			protected set
			{
				short num = (short)339542016;
				num = (short)1613318660;
				short num2 = num;
				num = (short)72239620;
				switch (num2 == num)
				{
				default:
					num = (short)1306853377;
					if (num == 0)
					{
					}
					num = (short)1150222336;
					if (num == 0)
					{
					}
					this.FixtureBData.Sdd11 = value;
					return;
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00076914 File Offset: 0x00074B14
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00076988 File Offset: 0x00074B88
		public Complex[] Sdd12B
		{
			get
			{
				short num = (short)1309278208;
				num = (short)507178555;
				short num2 = num;
				num = (short)1536028219;
				switch (num2 == num)
				{
				default:
					num = (short)2125463553;
					if (num == 0)
					{
					}
					num = (short)631832576;
					if (num == 0)
					{
					}
					return this.FixtureBData.Sdd12;
				}
			}
			protected set
			{
				short num = (short)774438913;
				if (num == 0)
				{
				}
				num = (short)811838254;
				short num2 = num;
				num = (short)1317841710;
				switch (num2 == num)
				{
				default:
					num = (short)319094784;
					num = (short)1168703488;
					if (num == 0)
					{
					}
					this.FixtureBData.Sdd12 = value;
					return;
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00076A00 File Offset: 0x00074C00
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00076A74 File Offset: 0x00074C74
		public Complex[] Sdd21B
		{
			get
			{
				short num = (short)1054305578;
				short num2 = num;
				num = (short)1614900522;
				switch (num2 == num)
				{
				default:
					num = (short)1287454721;
					if (num == 0)
					{
					}
					num = (short)1628504064;
					num = (short)1474560000;
					if (num == 0)
					{
					}
					return this.FixtureBData.Sdd21;
				}
			}
			protected set
			{
				short num = (short)622814014;
				short num2 = num;
				num = (short)602628926;
				switch (num2 == num)
				{
				default:
					num = (short)614400001;
					if (num == 0)
					{
					}
					num = (short)1446838272;
					num = (short)861011968;
					if (num == 0)
					{
					}
					this.FixtureBData.Sdd21 = value;
					return;
				}
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00076AEC File Offset: 0x00074CEC
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00076B60 File Offset: 0x00074D60
		public Complex[] Sdd22B
		{
			get
			{
				short num = (short)1259994417;
				short num2 = num;
				num = (short)130743601;
				switch (num2 == num)
				{
				default:
					num = (short)774963201;
					if (num == 0)
					{
					}
					num = (short)2142633984;
					num = (short)762839040;
					if (num == 0)
					{
					}
					return this.FixtureBData.Sdd22;
				}
			}
			protected set
			{
				short num = (short)1626734593;
				if (num == 0)
				{
				}
				num = (short)1728858056;
				short num2 = num;
				num = (short)677332936;
				switch (num2 == num)
				{
				default:
					num = (short)561577984;
					num = (short)469434368;
					if (num == 0)
					{
					}
					this.FixtureBData.Sdd22 = value;
					return;
				}
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00076BD8 File Offset: 0x00074DD8
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00076C4C File Offset: 0x00074E4C
		public Complex[] Scc11B
		{
			get
			{
				short num = (short)136280858;
				short num2 = num;
				num = (short)687569690;
				switch (num2 == num)
				{
				default:
					num = (short)906231809;
					if (num == 0)
					{
					}
					num = (short)2022637568;
					num = (short)889716736;
					if (num == 0)
					{
					}
					return this.FixtureBData.Scc11;
				}
			}
			protected set
			{
				short num = (short)998735836;
				short num2 = num;
				num = (short)1497006044;
				switch (num2 == num)
				{
				default:
					num = (short)185860097;
					if (num == 0)
					{
					}
					num = (short)1792016384;
					num = (short)472776704;
					if (num == 0)
					{
					}
					this.FixtureBData.Scc11 = value;
					return;
				}
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00076CC4 File Offset: 0x00074EC4
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00076D38 File Offset: 0x00074F38
		public Complex[] Scc12B
		{
			get
			{
				short num = (short)842342809;
				short num2 = num;
				num = (short)2136023449;
				switch (num2 == num)
				{
				default:
					num = (short)39714817;
					if (num == 0)
					{
					}
					num = (short)989790208;
					num = (short)138084352;
					if (num == 0)
					{
					}
					return this.FixtureBData.Scc12;
				}
			}
			protected set
			{
				short num = (short)271697874;
				short num2 = num;
				num = (short)552716242;
				switch (num2 == num)
				{
				default:
					num = (short)1130102785;
					if (num == 0)
					{
					}
					num = (short)934412288;
					num = (short)733675520;
					if (num == 0)
					{
					}
					this.FixtureBData.Scc12 = value;
					return;
				}
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00076DB0 File Offset: 0x00074FB0
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x00076E24 File Offset: 0x00075024
		public Complex[] Scc21B
		{
			get
			{
				short num = (short)367734840;
				short num2 = num;
				num = (short)43855928;
				switch (num2 == num)
				{
				default:
					num = (short)311885825;
					if (num == 0)
					{
					}
					num = (short)2063204352;
					num = (short)291569664;
					if (num == 0)
					{
					}
					return this.FixtureBData.Scc21;
				}
			}
			protected set
			{
				short num = (short)178257921;
				if (num == 0)
				{
				}
				num = (short)153011916;
				short num2 = num;
				num = (short)480233164;
				switch (num2 == num)
				{
				default:
					num = (short)729874432;
					num = (short)1507852288;
					if (num == 0)
					{
					}
					this.FixtureBData.Scc21 = value;
					return;
				}
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00076E9C File Offset: 0x0007509C
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00076F10 File Offset: 0x00075110
		public Complex[] Scc22B
		{
			get
			{
				short num = (short)342051809;
				short num2 = num;
				num = (short)1801341921;
				switch (num2 == num)
				{
				default:
					num = (short)2081161217;
					if (num == 0)
					{
					}
					num = (short)587792384;
					num = (short)810811392;
					if (num == 0)
					{
					}
					return this.FixtureBData.Scc22;
				}
			}
			protected set
			{
				short num = (short)646484363;
				short num2 = num;
				num = (short)402166155;
				switch (num2 == num)
				{
				default:
					num = (short)1142947841;
					if (num == 0)
					{
					}
					num = (short)1809973248;
					num = (short)498794496;
					if (num == 0)
					{
					}
					this.FixtureBData.Scc22 = value;
					return;
				}
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00076F88 File Offset: 0x00075188
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00076FFC File Offset: 0x000751FC
		public Complex[] SE11B
		{
			get
			{
				short num = (short)880803841;
				if (num == 0)
				{
				}
				num = (short)1799639055;
				short num2 = num;
				num = (short)1146179599;
				switch (num2 == num)
				{
				default:
					num = (short)1488584704;
					num = (short)1052049408;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE11;
				}
			}
			protected set
			{
				short num = (short)1596447554;
				short num2 = num;
				num = (short)1554373442;
				switch (num2 == num)
				{
				default:
					num = (short)1568014336;
					if (num == 0)
					{
					}
					num = (short)709492736;
					num = (short)1679884289;
					if (num == 0)
					{
					}
					this.FixtureBData.SE11 = value;
					return;
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00077074 File Offset: 0x00075274
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x000770E8 File Offset: 0x000752E8
		public Complex[] SE12B
		{
			get
			{
				short num = (short)417035482;
				short num2 = num;
				num = (short)2037806298;
				switch (num2 == num)
				{
				default:
					num = (short)1987772416;
					if (num == 0)
					{
					}
					num = (short)1996423168;
					num = (short)152436737;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE12;
				}
			}
			protected set
			{
				short num = (short)1964849783;
				short num2 = num;
				num = (short)1418934903;
				switch (num2 == num)
				{
				default:
					num = (short)1523712001;
					if (num == 0)
					{
					}
					num = (short)6291456;
					num = (short)104792064;
					if (num == 0)
					{
					}
					this.FixtureBData.SE12 = value;
					return;
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00077160 File Offset: 0x00075360
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x000771D4 File Offset: 0x000753D4
		public Complex[] SE21B
		{
			get
			{
				short num = (short)1946560749;
				short num2 = num;
				num = (short)1194207469;
				switch (num2 == num)
				{
				default:
					num = (short)715653121;
					if (num == 0)
					{
					}
					num = (short)170262528;
					num = (short)19660800;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE21;
				}
			}
			protected set
			{
				short num = (short)950149562;
				short num2 = num;
				num = (short)1825513914;
				switch (num2 == num)
				{
				default:
					num = (short)691339265;
					if (num == 0)
					{
					}
					num = (short)407896064;
					num = (short)744095744;
					if (num == 0)
					{
					}
					this.FixtureBData.SE21 = value;
					return;
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0007724C File Offset: 0x0007544C
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x000772C0 File Offset: 0x000754C0
		public Complex[] SE22B
		{
			get
			{
				short num = (short)487294556;
				short num2 = num;
				num = (short)59344476;
				switch (num2 == num)
				{
				default:
					num = (short)825950208;
					if (num == 0)
					{
					}
					num = (short)797704192;
					num = (short)90636289;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE22;
				}
			}
			protected set
			{
				short num = (short)1012516161;
				short num2 = num;
				num = (short)1508164929;
				switch (num2 == num)
				{
				default:
					num = (short)1951662081;
					if (num == 0)
					{
					}
					num = (short)1675755520;
					num = (short)1588396032;
					if (num == 0)
					{
					}
					this.FixtureBData.SE22 = value;
					return;
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00077338 File Offset: 0x00075538
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x000773AC File Offset: 0x000755AC
		public Complex[] SE33B
		{
			get
			{
				short num = (short)1615866254;
				short num2 = num;
				num = (short)464398734;
				switch (num2 == num)
				{
				default:
					num = (short)478740480;
					if (num == 0)
					{
					}
					num = (short)249626624;
					num = (short)1727070209;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE33;
				}
			}
			protected set
			{
				short num = (short)130875393;
				if (num == 0)
				{
				}
				num = (short)1287785489;
				short num2 = num;
				num = (short)574229521;
				switch (num2 == num)
				{
				default:
					num = (short)527368192;
					num = (short)2011103232;
					if (num == 0)
					{
					}
					this.FixtureBData.SE33 = value;
					return;
				}
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00077424 File Offset: 0x00075624
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x00077498 File Offset: 0x00075698
		public Complex[] SE34B
		{
			get
			{
				short num = (short)1813234523;
				short num2 = num;
				num = (short)1686684507;
				switch (num2 == num)
				{
				default:
					num = (short)497549313;
					if (num == 0)
					{
					}
					num = (short)581632000;
					num = (short)577568768;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE34;
				}
			}
			protected set
			{
				short num = (short)605290497;
				if (num == 0)
				{
				}
				num = (short)1276847747;
				short num2 = num;
				num = (short)489367171;
				switch (num2 == num)
				{
				default:
					num = (short)1349058560;
					num = (short)2125398016;
					if (num == 0)
					{
					}
					this.FixtureBData.SE34 = value;
					return;
				}
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00077510 File Offset: 0x00075710
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00077584 File Offset: 0x00075784
		public Complex[] SE43B
		{
			get
			{
				short num = (short)433973526;
				short num2 = num;
				num = (short)629860630;
				switch (num2 == num)
				{
				default:
					num = (short)890961921;
					if (num == 0)
					{
					}
					num = (short)91095040;
					num = (short)178323456;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE43;
				}
			}
			protected set
			{
				short num = (short)1695486413;
				short num2 = num;
				num = (short)1095438797;
				switch (num2 == num)
				{
				default:
					num = (short)344981505;
					if (num == 0)
					{
					}
					num = (short)1209729024;
					num = (short)1262354432;
					if (num == 0)
					{
					}
					this.FixtureBData.SE43 = value;
					return;
				}
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000775FC File Offset: 0x000757FC
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x00077670 File Offset: 0x00075870
		public Complex[] SE44B
		{
			get
			{
				short num = (short)258562633;
				short num2 = num;
				num = (short)1376803401;
				switch (num2 == num)
				{
				default:
					num = (short)432734209;
					if (num == 0)
					{
					}
					num = (short)560922624;
					num = (short)530579456;
					if (num == 0)
					{
					}
					return this.FixtureBData.SE44;
				}
			}
			protected set
			{
				short num = (short)970734133;
				short num2 = num;
				num = (short)160053813;
				switch (num2 == num)
				{
				default:
					num = (short)91357185;
					if (num == 0)
					{
					}
					num = (short)182255616;
					num = (short)150994944;
					if (num == 0)
					{
					}
					this.FixtureBData.SE44 = value;
					return;
				}
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000776E8 File Offset: 0x000758E8
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0007775C File Offset: 0x0007595C
		public Complex[] S_D1S2_11_B
		{
			get
			{
				short num = (short)1589164340;
				short num2 = num;
				num = (short)147568948;
				switch (num2 == num)
				{
				default:
					num = (short)734855169;
					if (num == 0)
					{
					}
					num = (short)760283136;
					num = (short)1122631680;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S2_11;
				}
			}
			protected set
			{
				short num = (short)830720751;
				short num2 = num;
				num = (short)543738607;
				switch (num2 == num)
				{
				default:
					num = (short)1849425921;
					if (num == 0)
					{
					}
					num = (short)1386086400;
					num = (short)994050048;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S2_11 = value;
					return;
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x000777D4 File Offset: 0x000759D4
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00077848 File Offset: 0x00075A48
		public Complex[] S_D1S2_12_B
		{
			get
			{
				short num = (short)1813315585;
				if (num == 0)
				{
				}
				num = (short)1838555910;
				short num2 = num;
				num = (short)1195320070;
				switch (num2 == num)
				{
				default:
					num = (short)1484980224;
					num = (short)796524544;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S2_12;
				}
			}
			protected set
			{
				short num = (short)255300200;
				short num2 = num;
				num = (short)1319080552;
				switch (num2 == num)
				{
				default:
					num = (short)1380122624;
					if (num == 0)
					{
					}
					num = (short)2110717952;
					num = (short)2139750401;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S2_12 = value;
					return;
				}
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000778C0 File Offset: 0x00075AC0
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00077934 File Offset: 0x00075B34
		public Complex[] S_D1S2_21_B
		{
			get
			{
				short num = (short)1032519681;
				if (num == 0)
				{
				}
				num = (short)659614685;
				short num2 = num;
				num = (short)1761078237;
				switch (num2 == num)
				{
				default:
					num = (short)162201600;
					num = (short)1134755840;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S2_21;
				}
			}
			protected set
			{
				short num = (short)36033453;
				short num2 = num;
				num = (short)910152621;
				switch (num2 == num)
				{
				default:
					num = (short)981794817;
					if (num == 0)
					{
					}
					num = (short)1485176832;
					num = (short)2113667072;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S2_21 = value;
					return;
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x000779AC File Offset: 0x00075BAC
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00077A20 File Offset: 0x00075C20
		public Complex[] S_D1S2_22_B
		{
			get
			{
				short num = (short)604050286;
				short num2 = num;
				num = (short)98964334;
				switch (num2 == num)
				{
				default:
					num = (short)1466499073;
					if (num == 0)
					{
					}
					num = (short)12386304;
					num = (short)1719205888;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S2_22;
				}
			}
			protected set
			{
				short num = (short)1499449724;
				short num2 = num;
				num = (short)1453181308;
				switch (num2 == num)
				{
				default:
					num = (short)1927938048;
					if (num == 0)
					{
					}
					num = (short)856686592;
					num = (short)950730753;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S2_22 = value;
					return;
				}
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00077A98 File Offset: 0x00075C98
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00077B0C File Offset: 0x00075D0C
		public Complex[] S_D1S4_11_B
		{
			get
			{
				short num = (short)1608647951;
				short num2 = num;
				num = (short)502465807;
				switch (num2 == num)
				{
				default:
					num = (short)1532100609;
					if (num == 0)
					{
					}
					num = (short)1122172928;
					num = (short)457834496;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S4_11;
				}
			}
			protected set
			{
				short num = (short)1301178320;
				short num2 = num;
				num = (short)930047952;
				switch (num2 == num)
				{
				default:
					num = (short)8060929;
					if (num == 0)
					{
					}
					num = (short)1272971264;
					num = (short)958398464;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S4_11 = value;
					return;
				}
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00077B84 File Offset: 0x00075D84
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x00077BF8 File Offset: 0x00075DF8
		public Complex[] S_D1S4_12_B
		{
			get
			{
				short num = (short)1476964498;
				short num2 = num;
				num = (short)1837478034;
				switch (num2 == num)
				{
				default:
					num = (short)1981677569;
					if (num == 0)
					{
					}
					num = (short)649592832;
					num = (short)127860736;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S4_12;
				}
			}
			protected set
			{
				short num = (short)1126467483;
				short num2 = num;
				num = (short)1946322843;
				switch (num2 == num)
				{
				default:
					num = (short)372572161;
					if (num == 0)
					{
					}
					num = (short)2015887360;
					num = (short)1618542592;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S4_12 = value;
					return;
				}
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00077C70 File Offset: 0x00075E70
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x00077CE4 File Offset: 0x00075EE4
		public Complex[] S_D1S4_21_B
		{
			get
			{
				short num = (short)2032112319;
				short num2 = num;
				num = (short)1349096127;
				switch (num2 == num)
				{
				default:
					num = (short)1408303104;
					if (num == 0)
					{
					}
					num = (short)1831206912;
					num = (short)1861222401;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S4_21;
				}
			}
			protected set
			{
				short num = (short)1262260770;
				short num2 = num;
				num = (short)1547473442;
				switch (num2 == num)
				{
				default:
					num = (short)234946561;
					if (num == 0)
					{
					}
					num = (short)1502937088;
					num = (short)1868234752;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S4_21 = value;
					return;
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00077D5C File Offset: 0x00075F5C
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x00077DD0 File Offset: 0x00075FD0
		public Complex[] S_D1S4_22_B
		{
			get
			{
				short num = (short)2115366599;
				short num2 = num;
				num = (short)1008201415;
				switch (num2 == num)
				{
				default:
					num = (short)1592000513;
					if (num == 0)
					{
					}
					num = (short)874577920;
					num = (short)2131099648;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_D1S4_22;
				}
			}
			protected set
			{
				short num = (short)1442381825;
				if (num == 0)
				{
				}
				num = (short)1061515805;
				short num2 = num;
				num = (short)1756721693;
				switch (num2 == num)
				{
				default:
					num = (short)1939996672;
					num = (short)1944911872;
					if (num == 0)
					{
					}
					this.FixtureBData.S_D1S4_22 = value;
					return;
				}
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00077E48 File Offset: 0x00076048
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00077EBC File Offset: 0x000760BC
		public Complex[] S_S1D2_11_B
		{
			get
			{
				short num = (short)632545016;
				short num2 = num;
				num = (short)632938232;
				switch (num2 == num)
				{
				default:
					num = (short)355401729;
					if (num == 0)
					{
					}
					num = (short)1029701632;
					num = (short)684982272;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S1D2_11;
				}
			}
			protected set
			{
				short num = (short)939275588;
				short num2 = num;
				num = (short)1059665220;
				switch (num2 == num)
				{
				default:
					num = (short)408420353;
					if (num == 0)
					{
					}
					num = (short)2046296064;
					num = (short)1621819392;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S1D2_11 = value;
					return;
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00077F34 File Offset: 0x00076134
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00077FA8 File Offset: 0x000761A8
		public Complex[] S_S1D2_12_B
		{
			get
			{
				short num = (short)27252986;
				short num2 = num;
				num = (short)1687410938;
				switch (num2 == num)
				{
				default:
					num = (short)271843329;
					if (num == 0)
					{
					}
					num = (short)1865809920;
					num = (short)1569456128;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S1D2_12;
				}
			}
			protected set
			{
				short num = (short)1331926417;
				short num2 = num;
				num = (short)974493073;
				switch (num2 == num)
				{
				default:
					num = (short)1121124353;
					if (num == 0)
					{
					}
					num = (short)796917760;
					num = (short)1354170368;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S1D2_12 = value;
					return;
				}
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00078020 File Offset: 0x00076220
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00078094 File Offset: 0x00076294
		public Complex[] S_S1D2_21_B
		{
			get
			{
				short num = (short)1367409960;
				short num2 = num;
				num = (short)424412456;
				switch (num2 == num)
				{
				default:
					num = (short)2071003137;
					if (num == 0)
					{
					}
					num = (short)1001455616;
					num = (short)1848770560;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S1D2_21;
				}
			}
			protected set
			{
				short num = (short)2101203656;
				short num2 = num;
				num = (short)859230920;
				switch (num2 == num)
				{
				default:
					num = (short)142999553;
					if (num == 0)
					{
					}
					num = (short)48300032;
					num = (short)1802436608;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S1D2_21 = value;
					return;
				}
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0007810C File Offset: 0x0007630C
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00078180 File Offset: 0x00076380
		public Complex[] S_S1D2_22_B
		{
			get
			{
				short num = (short)738713765;
				short num2 = num;
				num = (short)223469733;
				switch (num2 == num)
				{
				default:
					num = (short)222822401;
					if (num == 0)
					{
					}
					num = (short)1943207936;
					num = (short)1705902080;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S1D2_22;
				}
			}
			protected set
			{
				short num = (short)1760536984;
				short num2 = num;
				num = (short)52079000;
				switch (num2 == num)
				{
				default:
					num = (short)742457345;
					if (num == 0)
					{
					}
					num = (short)947585024;
					num = (short)1834614784;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S1D2_22 = value;
					return;
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x000781F8 File Offset: 0x000763F8
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0007826C File Offset: 0x0007646C
		public Complex[] S_S3D2_11_B
		{
			get
			{
				short num = (short)703251367;
				short num2 = num;
				num = (short)235586471;
				switch (num2 == num)
				{
				default:
					num = (short)1888550913;
					if (num == 0)
					{
					}
					num = (short)866713600;
					num = (short)686030848;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S3D2_11;
				}
			}
			protected set
			{
				short num = (short)2062428410;
				short num2 = num;
				num = (short)2076584186;
				switch (num2 == num)
				{
				default:
					num = (short)1188560896;
					if (num == 0)
					{
					}
					num = (short)656932864;
					num = (short)118751233;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S3D2_11 = value;
					return;
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x000782E4 File Offset: 0x000764E4
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00078358 File Offset: 0x00076558
		public Complex[] S_S3D2_12_B
		{
			get
			{
				short num = (short)1444512159;
				short num2 = num;
				num = (short)1546944927;
				switch (num2 == num)
				{
				default:
					num = (short)936247297;
					if (num == 0)
					{
					}
					num = (short)1598095360;
					num = (short)698089472;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S3D2_12;
				}
			}
			protected set
			{
				short num = (short)2092105729;
				if (num == 0)
				{
				}
				num = (short)885809432;
				short num2 = num;
				num = (short)434397464;
				switch (num2 == num)
				{
				default:
					num = (short)1238433792;
					num = (short)1318125568;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S3D2_12 = value;
					return;
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x000783D0 File Offset: 0x000765D0
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x00078444 File Offset: 0x00076644
		public Complex[] S_S3D2_21_B
		{
			get
			{
				short num = (short)1019781091;
				short num2 = num;
				num = (short)1886101475;
				switch (num2 == num)
				{
				default:
					num = (short)2133852161;
					if (num == 0)
					{
					}
					num = (short)956760064;
					num = (short)317718528;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S3D2_21;
				}
			}
			protected set
			{
				short num = (short)2103957166;
				short num2 = num;
				num = (short)730388142;
				switch (num2 == num)
				{
				default:
					num = (short)2135097345;
					if (num == 0)
					{
					}
					num = (short)1119617024;
					num = (short)1162674176;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S3D2_21 = value;
					return;
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x000784BC File Offset: 0x000766BC
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00078530 File Offset: 0x00076730
		public Complex[] S_S3D2_22_B
		{
			get
			{
				short num = (short)384655026;
				short num2 = num;
				num = (short)2029018802;
				switch (num2 == num)
				{
				default:
					num = (short)776470529;
					if (num == 0)
					{
					}
					num = (short)772603904;
					num = (short)1160708096;
					if (num == 0)
					{
					}
					return this.FixtureBData.S_S3D2_22;
				}
			}
			protected set
			{
				short num = (short)570845517;
				short num2 = num;
				num = (short)6580557;
				switch (num2 == num)
				{
				default:
					num = (short)1122172928;
					if (num == 0)
					{
					}
					num = (short)15532032;
					num = (short)1876885505;
					if (num == 0)
					{
					}
					this.FixtureBData.S_S3D2_22 = value;
					return;
				}
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x000785A8 File Offset: 0x000767A8
		public override CharacterizationMethod GetCharacterizationMethod()
		{
			short num = (short)561381396;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (base.IsStdBShortUsed)
					{
						num = (short)385351713;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_454;
				case 1:
					if (base.IsStdAShortUsed)
					{
						num = (short)1117192208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_454;
				case 2:
					return CharacterizationMethod.FixAB_OneThruEquIL;
				case 3:
					if (!base.IsStdAOpenUsed)
					{
						num = (short)777584655;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2BC;
				case 4:
					goto IL_525;
				case 5:
					num = (short)1433468960;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (!base.IsStdBShortUsed)
					{
						num = (short)1474494490;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 7:
					num = (short)101187607;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)304939012;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_TwoThruPrpIL;
				case 9:
					num = (short)1185415171;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
				{
					num = (short)1368794514;
					short num3 = num;
					num = (short)1032267154;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_113;
					default:
						num = (short)1649672192;
						if (num == 0)
						{
						}
						num = (short)559480863;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 11:
					if (base.IsStdAShortUsed)
					{
						num = (short)1437597709;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 12:
					num = (short)1940979749;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					goto IL_22D;
				case 14:
					if (base.IsStd2XThruUsed)
					{
						num = (short)1493499911;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F9;
				case 15:
					num = (short)606273537;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_2BC;
				case 17:
					if (!base.IsStdBOpenUsed)
					{
						num = (short)469827614;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_RxAB;
				case 18:
					if (!base.IsStdBOpenUsed)
					{
						num = (short)65994777;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 19:
					num = (short)2093088779;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					goto IL_243;
				case 21:
					if (!base.IsStdAOpenUsed)
					{
						num = (short)93716499;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_22D;
				case 22:
					return CharacterizationMethod.FixAB_OneThruEquIL;
				case 23:
					if (base.IsStdSecond2XThruUsed)
					{
						num = (short)1170014243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F9;
				case 24:
					if (!base.IsStd2XThruUsed)
					{
						num = (short)1709834252;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 25:
					num = (short)1684537350;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
					return CharacterizationMethod.FixAB_RxA;
				case 27:
					num = (short)704512036;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					num = (short)1841168413;
					num2 = (int)((IntPtr)num);
					continue;
				case 29:
					if (!this.theAFR.CorrectLength)
					{
						num = (short)121765893;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 30:
					num = (short)1993998336;
					num2 = (int)((IntPtr)num);
					continue;
				case 31:
					if (!base.IsStdSecond2XThruUsed)
					{
						goto IL_113;
					}
					goto IL_129;
				case 32:
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)1522139138;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 33:
					return CharacterizationMethod.FixAB_RxAB;
				case 34:
					if (Math.Abs(this.theAFR.EditedFixtureALength - this.theAFR.EditedFixtureBLength) <= 5E-324)
					{
						num = (short)813563931;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_OneThruPrpIL;
				case 35:
					num = (short)1629487112;
					num2 = (int)((IntPtr)num);
					continue;
				case 36:
					if (Math.Abs(this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures) <= 5E-324)
					{
						num = (short)81133590;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_OneThruPrpIL;
				case 37:
					num = (short)61669377;
					if (num == 0)
					{
					}
					if (!base.IsStdSecond2XThruUsed)
					{
						num = (short)1865809929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				default:
					goto IL_243;
				}
				num = (short)307953698;
				num2 = (int)((IntPtr)num);
				continue;
				IL_113:
				num = (short)745078812;
				num2 = (int)((IntPtr)num);
				continue;
				IL_129:
				num = (short)1665073166;
				num2 = (int)((IntPtr)num);
				continue;
				IL_243:
				if (base.IsStd2XThruUsed)
				{
					num = (short)1216020490;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_129;
				IL_1F9:
				num = (short)608436248;
				num2 = (int)((IntPtr)num);
				continue;
				IL_22D:
				num = (short)1357119506;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2BC:
				num = (short)1919942673;
				num2 = (int)((IntPtr)num);
				continue;
				IL_454:
				num = (short)1091829781;
				num2 = (int)((IntPtr)num);
			}
			return CharacterizationMethod.FixAB_OneThruEquIL;
			IL_525:
			num = (short)359464960;
			return CharacterizationMethod.FixAB_TwoThruEquIL;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00078AF0 File Offset: 0x00076CF0
		protected override void Characterize_OneThru_EqualIL()
		{
			short num = (short)319815680;
			switch (num)
			{
			}
			for (;;)
			{
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.Sdd11,
					this._std2XThru.Sdd12,
					this._std2XThru.Sdd21,
					this._std2XThru.Sdd22
				};
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.Sdd11A = list[0];
				base.Sdd12A = list[1];
				base.Sdd21A = list[2];
				base.Sdd22A = list[3];
				this.Sdd11B = list[4];
				this.Sdd12B = list[5];
				this.Sdd21B = list[6];
				this.Sdd22B = list[7];
				base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_ReflectionExtractionV2 = characterizeUsingThruArgs.IsReflectionExtractionV2;
				base.ExtractedFixturesData[FixtureNames.FixtureB].S_DD_ReflectionExtractionV2 = characterizeUsingThruArgs.IsReflectionExtractionV2;
				for (;;)
				{
					IL_2C6:
					num = (short)496828421;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_402;
						case 1:
						{
							num = (short)1180624739;
							short num3 = num;
							num = (short)548530019;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_2C6;
							default:
							{
								num = (short)1901199360;
								if (num == 0)
								{
								}
								ImpedanceProfile impedanceProfile = base.Transform2Impedance(this._std2XThru.Freq, base.Sdd11A, base.Sdd21A, 2.0 * this.theAFR.SystemZ0);
								ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(this._std2XThru.Freq, this.Sdd22B, this.Sdd12B, 2.0 * this.theAFR.SystemZ0);
								AFRWorker.PortZ2Transform(impedanceProfile.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZDiff0, base.Sdd11A, base.Sdd12A, base.Sdd21A, base.Sdd22A);
								AFRWorker.PortZ1Transform(impedanceProfile2.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZDiff0, this.Sdd11B, this.Sdd12B, this.Sdd21B, this.Sdd22B);
								num = (short)617152512;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 2:
							if (characterizeUsingThruArgs.Success)
							{
								num = (short)499712001;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_41C;
						case 3:
							base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_Success = characterizeUsingThruArgs.Success;
							base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_SuccessN = characterizeUsingThruArgs.SuccessN;
							base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_Gamma = characterizeUsingThruArgs.Gamma;
							base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_GammaN = characterizeUsingThruArgs.GammaN;
							base.ExtractedFixturesData[FixtureNames.FixtureB].S_DD_Success = characterizeUsingThruArgs.Success;
							base.ExtractedFixturesData[FixtureNames.FixtureB].S_DD_SuccessN = characterizeUsingThruArgs.SuccessN;
							base.ExtractedFixturesData[FixtureNames.FixtureB].S_DD_Gamma = characterizeUsingThruArgs.Gamma;
							base.ExtractedFixturesData[FixtureNames.FixtureB].S_DD_GammaN = characterizeUsingThruArgs.GammaN;
							num = (short)2115895302;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)817496066;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (characterizeUsingThruArgs.IsReflectionExtractionV2)
							{
								num = (short)1820459011;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_41C;
						case 6:
							if (!characterizeUsingThruArgs.IsGammaExtractionOnly)
							{
								num = (short)682754052;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_41C;
						}
						goto Block_5;
					}
				}
				Block_5:;
			}
			IL_402:
			num = (short)1152778241;
			if (num == 0)
			{
			}
			num = (short)659881984;
			IL_41C:
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				this._std2XThru.Scc11,
				this._std2XThru.Scc12,
				this._std2XThru.Scc21,
				this._std2XThru.Scc22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
			base.Scc11A = list2[0];
			base.Scc12A = list2[1];
			base.Scc21A = list2[2];
			base.Scc22A = list2[3];
			this.Scc11B = list2[4];
			this.Scc12B = list2[5];
			this.Scc21B = list2[6];
			this.Scc22B = list2[7];
			this.Charaterize_OneThru_EqualIL_ModeConversion();
			this.method_32();
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00079008 File Offset: 0x00077208
		protected void Charaterize_OneThru_EqualIL_ModeConversion()
		{
			short num = (short)709885952;
			switch (num)
			{
			default:
			{
				num = (short)150994950;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_189;
					case 1:
						return;
					case 2:
						if (this._std2XThru.S11 == null)
						{
							num = (short)1515126785;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1696137216;
						num = (short)667025415;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this._std2XThru.S_D1S2_21 != null)
						{
							num = (short)760086528;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_93B;
					case 4:
						return;
					case 5:
						num = (short)719060995;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)454230021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_93B;
					}
					if (!UserSettings.Instance.Tweaks.ModeConversionOn)
					{
						num = (short)781913757;
						short num3 = num;
						num = (short)608964253;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)1702821888;
							if (num == 0)
							{
							}
							num = (short)46923780;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						num = (short)466354177;
						if (num == 0)
						{
						}
						num = (short)842399746;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_189:
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				double num4 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S_D1S2_21);
				characterizeUsingThruArgs.ThruLen = num4;
				characterizeUsingThruArgs.FixALen = num4 / 2.0;
				characterizeUsingThruArgs.FixAGate = num4 / 2.0;
				characterizeUsingThruArgs.FixBLen = characterizeUsingThruArgs.FixALen;
				characterizeUsingThruArgs.FixBGate = characterizeUsingThruArgs.FixAGate;
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_D1S2_11,
					this._std2XThru.S_D1S2_12,
					this._std2XThru.S_D1S2_21,
					this._std2XThru.S_D1S2_22
				};
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.S_D1S2_11_A = list[0];
				base.S_D1S2_12_A = list[1];
				base.S_D1S2_21_A = list[2];
				base.S_D1S2_22_A = list[3];
				double systemZ = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S2_11_A, base.S_D1S2_21_A, systemZ);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
				this.S_D1S2_11_B = list[4];
				this.S_D1S2_12_B = list[5];
				this.S_D1S2_21_B = list[6];
				this.S_D1S2_22_B = list[7];
				double refZ = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(this._std2XThru.Freq, this.S_D1S2_22_B, this.S_D1S2_12_B, refZ);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S2_FB_PortD1 = impedanceProfile2.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
				characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				double num5 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S_D1S4_21);
				characterizeUsingThruArgs2.ThruLen = num5;
				characterizeUsingThruArgs2.FixALen = num5 / 2.0;
				characterizeUsingThruArgs2.FixAGate = num5 / 2.0;
				characterizeUsingThruArgs2.FixBLen = characterizeUsingThruArgs2.FixALen;
				characterizeUsingThruArgs2.FixBGate = characterizeUsingThruArgs2.FixAGate;
				characterizeUsingThruArgs2.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_D1S4_11,
					this._std2XThru.S_D1S4_12,
					this._std2XThru.S_D1S4_21,
					this._std2XThru.S_D1S4_22
				};
				List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
				base.S_D1S4_11_A = list2[0];
				base.S_D1S4_12_A = list2[1];
				base.S_D1S4_21_A = list2[2];
				base.S_D1S4_22_A = list2[3];
				double systemZ2 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S4_11_A, base.S_D1S4_21_A, systemZ2);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S4_FA_PortS4 = impedanceProfile3.YData.Last<double>();
				this.S_D1S4_11_B = list2[4];
				this.S_D1S4_12_B = list2[5];
				this.S_D1S4_21_B = list2[6];
				this.S_D1S4_22_B = list2[7];
				double refZ2 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(this._std2XThru.Freq, this.S_D1S4_22_B, this.S_D1S4_12_B, refZ2);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S4_FB_PortD1 = impedanceProfile4.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
				characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				double num6 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S_S1D2_21);
				characterizeUsingThruArgs3.ThruLen = num6;
				characterizeUsingThruArgs3.FixALen = num6 / 2.0;
				characterizeUsingThruArgs3.FixAGate = num6 / 2.0;
				characterizeUsingThruArgs3.FixBLen = characterizeUsingThruArgs3.FixALen;
				characterizeUsingThruArgs3.FixBGate = characterizeUsingThruArgs3.FixAGate;
				characterizeUsingThruArgs3.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_S1D2_11,
					this._std2XThru.S_S1D2_12,
					this._std2XThru.S_S1D2_21,
					this._std2XThru.S_S1D2_22
				};
				List<Complex[]> list3 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs3);
				base.S_S1D2_11_A = list3[0];
				base.S_S1D2_12_A = list3[1];
				base.S_S1D2_21_A = list3[2];
				base.S_S1D2_22_A = list3[3];
				double refZ3 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S1D2_11_A, base.S_S1D2_21_A, refZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S1D2_FA_PortD2 = impedanceProfile5.YData.Last<double>();
				this.S_S1D2_11_B = list3[4];
				this.S_S1D2_12_B = list3[5];
				this.S_S1D2_21_B = list3[6];
				this.S_S1D2_22_B = list3[7];
				double systemZ3 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(this._std2XThru.Freq, this.S_S1D2_22_B, this.S_S1D2_12_B, systemZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S1D2_FB_PortS1 = impedanceProfile6.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
				characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				double num7 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S_S3D2_21);
				characterizeUsingThruArgs4.ThruLen = num7;
				characterizeUsingThruArgs4.FixALen = num7 / 2.0;
				characterizeUsingThruArgs4.FixAGate = num7 / 2.0;
				characterizeUsingThruArgs4.FixBLen = characterizeUsingThruArgs4.FixALen;
				characterizeUsingThruArgs4.FixBGate = characterizeUsingThruArgs4.FixAGate;
				characterizeUsingThruArgs4.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_S3D2_11,
					this._std2XThru.S_S3D2_12,
					this._std2XThru.S_S3D2_21,
					this._std2XThru.S_S3D2_22
				};
				List<Complex[]> list4 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs4);
				base.S_S3D2_11_A = list4[0];
				base.S_S3D2_12_A = list4[1];
				base.S_S3D2_21_A = list4[2];
				base.S_S3D2_22_A = list4[3];
				double refZ4 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S3D2_11_A, base.S_S3D2_21_A, refZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
				this.S_S3D2_11_B = list4[4];
				this.S_S3D2_12_B = list4[5];
				this.S_S3D2_21_B = list4[6];
				this.S_S3D2_22_B = list4[7];
				double systemZ4 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(this._std2XThru.Freq, this.S_S3D2_22_B, this.S_S3D2_12_B, systemZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
				return;
				IL_93B:
				double num8 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S21);
				CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.theAFR.method_16();
				characterizeUsingThruArgs5.ThruLen = num8;
				characterizeUsingThruArgs5.FixALen = num8 / 2.0;
				characterizeUsingThruArgs5.FixAGate = num8 / 2.0;
				characterizeUsingThruArgs5.FixBLen = characterizeUsingThruArgs5.FixALen;
				characterizeUsingThruArgs5.FixBGate = characterizeUsingThruArgs5.FixAGate;
				characterizeUsingThruArgs5.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				List<Complex[]> list5 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs5);
				base.SE11A = list5[0];
				base.SE12A = list5[1];
				base.SE21A = list5[2];
				base.SE22A = list5[3];
				double systemZ5 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(this._std2XThru.Freq, base.SE11A, base.SE21A, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort2FA = impedanceProfile9.YData.Last<double>();
				this.SE11B = list5[4];
				this.SE12B = list5[5];
				this.SE21B = list5[6];
				this.SE22B = list5[7];
				ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(this._std2XThru.Freq, this.SE22B, this.SE12B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort1FB = impedanceProfile10.YData.Last<double>();
				num8 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S43);
				CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.theAFR.method_16();
				characterizeUsingThruArgs6.ThruLen = num8;
				characterizeUsingThruArgs6.FixALen = num8 / 2.0;
				characterizeUsingThruArgs6.FixAGate = num8 / 2.0;
				characterizeUsingThruArgs6.ThruData = new List<Complex[]>
				{
					this._std2XThru.S33,
					this._std2XThru.S34,
					this._std2XThru.S43,
					this._std2XThru.S44
				};
				List<Complex[]> list6 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs6);
				base.SE33A = list6[0];
				base.SE34A = list6[1];
				base.SE43A = list6[2];
				base.SE44A = list6[3];
				ImpedanceProfile impedanceProfile11 = base.Transform2Impedance(this._std2XThru.Freq, base.SE33A, base.SE43A, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort4FA = impedanceProfile11.YData.Last<double>();
				this.SE33B = list6[4];
				this.SE34B = list6[5];
				this.SE43B = list6[6];
				this.SE44B = list6[7];
				ImpedanceProfile impedanceProfile12 = base.Transform2Impedance(this._std2XThru.Freq, this.SE44B, this.SE34B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort3FB = impedanceProfile12.YData.Last<double>();
				return;
			}
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00079CB8 File Offset: 0x00077EB8
		private void method_32()
		{
			short num = (short)1890385920;
			switch (num)
			{
			}
			string text2;
			string text3;
			for (;;)
			{
				num = (short)2106195969;
				if (num != 0)
				{
				}
				string text = "C:\\inv_gating_on_fixDUT.txt";
				num = (short)37552130;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					StreamReader streamReader;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						num = (short)619210057;
						short num3 = num;
						num = (short)2123130185;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_29B;
						}
						goto Block_4;
					}
					case 2:
						if (!File.Exists(text))
						{
							num = (short)32833536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29B;
					case 3:
					{
						try
						{
							for (;;)
							{
								text2 = streamReader.ReadLine();
								num = (short)2114191369;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_18F;
									case 1:
										if (!File.Exists(text3))
										{
											num = (short)1069875210;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1759707138;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
										goto IL_194;
									case 3:
										goto IL_7B;
									case 4:
										num = (short)1580269574;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
										if (!string.IsNullOrWhiteSpace(text3))
										{
											num = (short)1941045255;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_45;
									case 6:
										if (!File.Exists(text2))
										{
											num = (short)1308426243;
											num2 = (int)((IntPtr)num);
											continue;
										}
										text3 = streamReader.ReadLine();
										num = (short)785973253;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
										num = (short)1309278209;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
										goto IL_196;
									case 9:
										if (!string.IsNullOrWhiteSpace(text2))
										{
											num = (short)1545469956;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_7B;
									case 10:
										goto IL_45;
									}
									break;
									IL_45:
									num = (short)1792540672;
									num2 = (int)((IntPtr)num);
									continue;
									IL_7B:
									num = (short)334364680;
									num2 = (int)((IntPtr)num);
								}
							}
							IL_18F:
							return;
							IL_194:
							goto IL_1F4;
							IL_196:
							return;
						}
						finally
						{
							num = (short)2092761089;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)streamReader).Dispose();
									num = (short)387645442;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_1F3;
								}
								if (streamReader == null)
								{
									break;
								}
								num = (short)927006720;
								num2 = (int)((IntPtr)num);
							}
							IL_1F3:;
						}
						IL_1F4:
						num = (short)519045120;
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine("NOTE: You are using an unfinished AFR characterization method!");
						stringBuilder.AppendLine(" ");
						stringBuilder.AppendLine("Differential 2X Thru is:");
						stringBuilder.AppendLine(text2);
						stringBuilder.AppendLine("Differential Fixture + DUT is:");
						stringBuilder.AppendLine(text3);
						stringBuilder.AppendLine(" ");
						stringBuilder.AppendLine("If you want to turn this off, please remove file " + text);
						MessageBox.Show(stringBuilder.ToString());
						num = (short)1206845441;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_29B:
					text2 = string.Empty;
					text3 = string.Empty;
					streamReader = new StreamReader(text);
					num = (short)55246851;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1741684736;
			if (num == 0)
			{
			}
			try
			{
				this.method_36(text2, text3);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0007A048 File Offset: 0x00078248
		private void method_33()
		{
			short num = (short)1015480320;
			switch (num)
			{
			}
			SParameterDataSet sparameterDataSet;
			for (;;)
			{
				bool flag = false;
				num = (short)563413000;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!flag)
						{
							num = (short)1187971074;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string text;
						sparameterDataSet = SParameterDataSet.a(text, false, false, false);
						num = (short)727449606;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						flag = true;
						num = (short)640483335;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					case 3:
						num = (short)1164574724;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						string text;
						if (File.Exists(text))
						{
							num = (short)160956417;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4A;
					}
					case 5:
					{
						num = (short)778305536;
						sparameterDataSet.a();
						num = (short)1042392005;
						short num3 = num;
						num = (short)804037573;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4A;
						default:
							num = (short)150601728;
							if (num == 0)
							{
							}
							num = (short)922550281;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (!sparameterDataSet.c())
						{
							num = (short)1474691077;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BD;
					case 7:
						num = (short)545456129;
						if (num != 0)
						{
							goto IL_4A;
						}
						goto IL_4A;
					case 8:
					{
						string path = "C:\\Users\\yapzhang\\wsPLTS\\AFR\\Cases\\FaradyTech_AFR_Trial\\AFR_S-para\\remapped\\AFR2xThru_intepolated.s4p";
						string text = "C:\\Users\\yapzhang\\wsPLTS\\AFR\\Cases\\FaradyTech_AFR_Trial\\AFR_S-para\\remapped\\AFR_EvaDut_intepolated.s4p";
						if (File.Exists(path))
						{
							num = (short)791085059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4A;
					}
					case 9:
						goto IL_1BD;
					}
					break;
					IL_4A:
					num = (short)501219328;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_1BD:
			double[] array = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
			Complex[] array2 = sparameterDataSet.a("Sdd11", true).p();
			Complex[] complex_ = sparameterDataSet.a("Sdd12", true).p();
			Complex[] array3 = sparameterDataSet.a("Sdd21", true).p();
			Complex[] array4 = sparameterDataSet.a("Sdd22", true).p();
			Complex[] array5 = sparameterDataSet.a("Scc11", true).p();
			Complex[] complex_2 = sparameterDataSet.a("Scc12", true).p();
			Complex[] complex_3 = sparameterDataSet.a("Scc21", true).p();
			Complex[] array6 = sparameterDataSet.a("Scc22", true).p();
			double editedFixtureALength = this.theAFR.EditedFixtureALength;
			double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
			double double_ = base.CalcLengthUsingThru(array, array3);
			Complex[] array7 = co.a<Complex>(base.Sdd21A);
			Complex[] sdd11A;
			Complex[] sdd22A;
			this.method_34(array, array2, array3, array4, array7, editedFixtureALength, double_, out sdd11A, out sdd22A);
			base.Sdd11A = sdd11A;
			base.Sdd12A = array7;
			base.Sdd21A = array7;
			base.Sdd22A = sdd22A;
			Complex[] array8 = co.a<Complex>(this.Sdd21B);
			Complex[] sdd22B;
			Complex[] sdd11B;
			this.method_34(array, array4, complex_, array2, array8, editedFixtureBLength, double_, out sdd22B, out sdd11B);
			this.Sdd11B = sdd11B;
			this.Sdd12B = array8;
			this.Sdd21B = array8;
			this.Sdd22B = sdd22B;
			Complex[] array9 = co.a<Complex>(base.Scc21A);
			Complex[] scc11A;
			Complex[] scc22A;
			this.method_34(array, array5, complex_3, array6, array9, editedFixtureALength, double_, out scc11A, out scc22A);
			base.Scc11A = scc11A;
			base.Scc12A = array9;
			base.Scc21A = array9;
			base.Scc22A = scc22A;
			Complex[] array10 = co.a<Complex>(this.Scc21B);
			Complex[] scc22B;
			Complex[] scc11B;
			this.method_34(array, array6, complex_2, array5, array10, editedFixtureBLength, double_, out scc22B, out scc11B);
			this.Scc11B = scc11B;
			this.Scc12B = array10;
			this.Scc21B = array10;
			this.Scc22B = scc22B;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0007A3E8 File Offset: 0x000785E8
		private void method_34(double[] double_0, Complex[] complex_0, Complex[] complex_1, Complex[] complex_2, Complex[] complex_3, double double_1, double double_2, out Complex[] complex_4, out Complex[] complex_5)
		{
			short num = (short)271712256;
			switch (num)
			{
			}
			for (;;)
			{
				complex_4 = AFRWorker.Gating_PLTS(double_1 * 2.0, double.MaxValue, GateTypeOption.Notch, double_0, complex_0, complex_1);
				Complex[] array = AFRWorker.Gating_PLTS((double_2 - double_1) * 2.0, double.MaxValue, GateTypeOption.Notch, double_0, complex_2, complex_1);
				Complex[] array2 = new Complex[double_0.Length];
				int num2 = 0;
				num = (short)79757318;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 6:
						num = (short)1114046471;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
					{
						int num4;
						if (num4 < double_0.Length)
						{
							complex_5[num4] = (complex_2[num4] - array[num4]) * complex_3[num4] / (complex_1[num4] * array2[num4]);
							num4++;
							num = (short)508428288;
							num = (short)1322319876;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B6;
					}
					case 3:
						goto IL_119;
					case 4:
						num = (short)849477633;
						if (num == 0)
						{
							goto IL_119;
						}
						goto IL_119;
					case 5:
					{
						complex_5 = new Complex[double_0.Length];
						int num4 = 0;
						num = (short)1814757379;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						if (num2 >= double_0.Length)
						{
							num = (short)978255877;
							num3 = (int)((IntPtr)num);
							continue;
						}
						array2[num2] = complex_1[num2] / complex_3[num2];
						num2++;
						num = (short)10074489;
						short num5 = num;
						num = (short)400669049;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_B6;
						default:
							num = (short)1317863424;
							if (num == 0)
							{
							}
							num = (short)600375296;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_B6:
					num = (short)1669267457;
					num3 = (int)((IntPtr)num);
					continue;
					IL_119:
					num = (short)1689059330;
					num3 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0007A618 File Offset: 0x00078818
		private void method_35()
		{
			short num = (short)264437760;
			switch (num)
			{
			}
			SParameterDataSet sparameterDataSet2;
			double[] array;
			Complex[] gatingData;
			Complex[] thru;
			Complex[] thru2;
			Complex[] gatingData2;
			Complex[] gatingData3;
			Complex[] thru3;
			Complex[] thru4;
			Complex[] gatingData4;
			for (;;)
			{
				bool flag = false;
				string text = "C:\\Users\\yapzhang\\wsPLTS\\AFR\\Cases\\FaradyTech_AFR_Trial\\AFR_S-para\\remapped\\AFR2xThru_intepolated.s4p";
				string text2 = "C:\\Users\\yapzhang\\wsPLTS\\AFR\\Cases\\FaradyTech_AFR_Trial\\AFR_S-para\\remapped\\AFR_EvaDut_intepolated.s4p";
				num = (short)1876951051;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					SParameterDataSet sparameterDataSet;
					switch (num2)
					{
					case 0:
					{
						num = (short)82486702;
						short num3 = num;
						num = (short)1735304622;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						case 1:
							break;
						default:
							num = (short)1498611712;
							break;
						}
						num = (short)1409613824;
						if (num == 0)
						{
						}
						flag = true;
						num = (short)1545076744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_2D3;
					case 2:
						sparameterDataSet.a();
						num = (short)2124611590;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)611057669;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return;
					case 5:
						if (File.Exists(text2))
						{
							num = (short)30867456;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					case 6:
						goto IL_E0;
					case 7:
						if (!sparameterDataSet2.c())
						{
							num = (short)382533644;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D3;
					case 8:
						goto IL_5E;
					case 9:
						if (!sparameterDataSet.c())
						{
							num = (short)1499987970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E0;
					case 10:
						if (!flag)
						{
							num = (short)170852356;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)54591489;
						if (num == 0)
						{
						}
						sparameterDataSet = SParameterDataSet.a(text2, false, false, false);
						num = (short)1101332489;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (File.Exists(text))
						{
							num = (short)507510787;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E;
					case 12:
						goto IL_21;
					}
					break;
					IL_21:
					sparameterDataSet2.a();
					num = (short)1428488193;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5E:
					num = (short)1768030218;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E0:
					array = sparameterDataSet.a(SParameterFrequencyUnit.MHz);
					gatingData = sparameterDataSet.a("Sdd11", true).p();
					thru = sparameterDataSet.a("Sdd12", true).p();
					thru2 = sparameterDataSet.a("Sdd21", true).p();
					gatingData2 = sparameterDataSet.a("Sdd22", true).p();
					gatingData3 = sparameterDataSet.a("Scc11", true).p();
					thru3 = sparameterDataSet.a("Scc12", true).p();
					thru4 = sparameterDataSet.a("Scc21", true).p();
					gatingData4 = sparameterDataSet.a("Scc22", true).p();
					sparameterDataSet2 = SParameterDataSet.a(text, false, false, false);
					num = (short)59572231;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_2D3:
			Complex[] reflection = sparameterDataSet2.a("Sdd11", true).p();
			Complex[] transmission = sparameterDataSet2.a("Sdd12", true).p();
			Complex[] transmission2 = sparameterDataSet2.a("Sdd21", true).p();
			Complex[] reflection2 = sparameterDataSet2.a("Sdd22", true).p();
			Complex[] reflection3 = sparameterDataSet2.a("Scc11", true).p();
			Complex[] transmission3 = sparameterDataSet2.a("Scc12", true).p();
			Complex[] transmission4 = sparameterDataSet2.a("Scc21", true).p();
			Complex[] reflection4 = sparameterDataSet2.a("Scc22", true).p();
			double editedFixtureALength = this.theAFR.EditedFixtureALength;
			double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
			base.CalcLengthUsingThru(array, thru2);
			Complex[] array2 = AFRWorker.Gating_PLTS(editedFixtureALength * 2.0, double.MaxValue, GateTypeOption.Notch, array, gatingData, thru2);
			Complex[] array3 = AFRWorker.Gating_PLTS(editedFixtureALength * 2.0, double.MaxValue, GateTypeOption.Notch, array, gatingData3, thru4);
			base.Sdd11A = array2;
			base.Scc11A = array3;
			Complex[] array4 = AFRWorker.Gating_PLTS(editedFixtureBLength * 2.0, double.MaxValue, GateTypeOption.Notch, array, gatingData2, thru);
			Complex[] array5 = AFRWorker.Gating_PLTS(editedFixtureBLength * 2.0, double.MaxValue, GateTypeOption.Notch, array, gatingData4, thru3);
			this.Sdd22B = array4;
			this.Scc22B = array5;
			Complex[] sdd22A = AFRWorker.Calculate_theOther_reflectTerm_equalIL(reflection2, array4, transmission);
			base.Sdd22A = sdd22A;
			Complex[] scc22A = AFRWorker.Calculate_theOther_reflectTerm_equalIL(reflection4, array5, transmission3);
			base.Scc22A = scc22A;
			Complex[] sdd11B = AFRWorker.Calculate_theOther_reflectTerm_equalIL(reflection, array2, transmission2);
			this.Sdd11B = sdd11B;
			Complex[] scc11B = AFRWorker.Calculate_theOther_reflectTerm_equalIL(reflection3, array3, transmission4);
			this.Scc11B = scc11B;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0007AAB0 File Offset: 0x00078CB0
		private void method_36(string string_3, string string_4)
		{
			short num = (short)703036513;
			short num2 = num;
			num = (short)1950514273;
			switch (num2 == num)
			{
			default:
				num = (short)1777139712;
				break;
			case true:
				break;
			}
			num = (short)1440808961;
			if (num == 0)
			{
			}
			num = (short)2077229056;
			if (num == 0)
			{
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0007AB1C File Offset: 0x00078D1C
		protected override void Characterize_TwoThrus_EqualIL()
		{
			short num = (short)292997076;
			short num2 = num;
			num = (short)1460651988;
			switch (num2 == num)
			{
			default:
				num = (short)304742400;
				break;
			case true:
				break;
			}
			num = (short)508821504;
			if (num == 0)
			{
			}
			num = (short)21168129;
			if (num == 0)
			{
			}
			base.Freqs = this._std2XThru.Freq;
			double editedFixtureALength = this.theAFR.EditedFixtureALength;
			double num3 = this.theAFR.method_17(FixtureNames.FixtureA);
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.IsLargeGatingSpanCompensation = true;
			characterizeUsingThruArgs.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				this._std2XThru.Sdd11,
				this._std2XThru.Sdd12,
				this._std2XThru.Sdd21,
				this._std2XThru.Sdd22
			};
			characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
			characterizeUsingThruArgs.FixALen = editedFixtureALength;
			characterizeUsingThruArgs.FixBLen = editedFixtureALength;
			characterizeUsingThruArgs.FixAGate = num3;
			characterizeUsingThruArgs.FixBGate = num3;
			List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
			base.Sdd11A = list[0];
			base.Sdd12A = list[1];
			base.Sdd21A = list[2];
			base.Sdd22A = list[3];
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.IsLargeGatingSpanCompensation = true;
			characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				this._std2XThru.Scc11,
				this._std2XThru.Scc12,
				this._std2XThru.Scc21,
				this._std2XThru.Scc22
			};
			characterizeUsingThruArgs2.ThruLen = base.Measured2XThruLength;
			characterizeUsingThruArgs2.FixALen = editedFixtureALength;
			characterizeUsingThruArgs2.FixBLen = editedFixtureALength;
			characterizeUsingThruArgs2.FixAGate = num3;
			characterizeUsingThruArgs2.FixBGate = num3;
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
			base.Scc11A = list2[0];
			base.Scc12A = list2[1];
			base.Scc21A = list2[2];
			base.Scc22A = list2[3];
			double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
			double num4 = this.theAFR.method_17(FixtureNames.FixtureB);
			CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
			characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs3.IsLargeGatingSpanCompensation = true;
			characterizeUsingThruArgs3.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs3.ThruData = new List<Complex[]>
			{
				this._stdSecond2XThru.Sdd11,
				this._stdSecond2XThru.Sdd12,
				this._stdSecond2XThru.Sdd21,
				this._stdSecond2XThru.Sdd22
			};
			characterizeUsingThruArgs3.ThruLen = base.MeasuredSecond2XThruLength;
			characterizeUsingThruArgs3.FixALen = editedFixtureBLength;
			characterizeUsingThruArgs3.FixBLen = editedFixtureBLength;
			characterizeUsingThruArgs3.FixAGate = num4;
			characterizeUsingThruArgs3.FixBGate = num4;
			List<Complex[]> list3 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs3);
			this.Sdd11B = list3[4];
			this.Sdd12B = list3[5];
			this.Sdd21B = list3[6];
			this.Sdd22B = list3[7];
			CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
			characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs4.IsLargeGatingSpanCompensation = true;
			characterizeUsingThruArgs4.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs4.ThruData = new List<Complex[]>
			{
				this._stdSecond2XThru.Scc11,
				this._stdSecond2XThru.Scc12,
				this._stdSecond2XThru.Scc21,
				this._stdSecond2XThru.Scc22
			};
			characterizeUsingThruArgs4.ThruLen = base.MeasuredSecond2XThruLength;
			characterizeUsingThruArgs4.FixALen = editedFixtureBLength;
			characterizeUsingThruArgs4.FixBLen = editedFixtureBLength;
			characterizeUsingThruArgs4.FixAGate = num4;
			characterizeUsingThruArgs4.FixBGate = num4;
			List<Complex[]> list4 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs4);
			this.Scc11B = list4[4];
			this.Scc12B = list4[5];
			this.Scc21B = list4[6];
			this.Scc22B = list4[7];
			this.Charaterize_TwoThrus_EqualIL_ModeConversion();
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0007AF60 File Offset: 0x00079160
		protected void Charaterize_TwoThrus_EqualIL_ModeConversion()
		{
			short num = (short)828178432;
			switch (num)
			{
			default:
			{
				num = (short)498860046;
				int num2 = (int)((IntPtr)num);
				double editedFixtureBLength;
				double num4;
				for (;;)
				{
					double editedFixtureALength;
					double num3;
					switch (num2)
					{
					case 0:
					{
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs.FixALen = editedFixtureALength;
						characterizeUsingThruArgs.FixAGate = num3;
						characterizeUsingThruArgs.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs.FixBGate = num3;
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_D1S2_11,
							this._std2XThru.S_D1S2_12,
							this._std2XThru.S_D1S2_21,
							this._std2XThru.S_D1S2_22
						};
						List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
						base.S_D1S2_11_A = list[0];
						base.S_D1S2_12_A = list[1];
						base.S_D1S2_21_A = list[2];
						base.S_D1S2_22_A = list[3];
						double systemZ = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S2_11_A, base.S_D1S2_21_A, systemZ);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
						characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs2.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs2.FixALen = editedFixtureALength;
						characterizeUsingThruArgs2.FixAGate = num3;
						characterizeUsingThruArgs2.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs2.FixBGate = num3;
						characterizeUsingThruArgs2.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_D1S4_11,
							this._std2XThru.S_D1S4_12,
							this._std2XThru.S_D1S4_21,
							this._std2XThru.S_D1S4_22
						};
						List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
						base.S_D1S4_11_A = list2[0];
						base.S_D1S4_12_A = list2[1];
						base.S_D1S4_21_A = list2[2];
						base.S_D1S4_22_A = list2[3];
						double systemZ2 = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S4_11_A, base.S_D1S4_21_A, systemZ2);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S4_FA_PortS4 = impedanceProfile2.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
						characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs3.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs3.FixALen = editedFixtureALength;
						characterizeUsingThruArgs3.FixAGate = num3;
						characterizeUsingThruArgs3.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs3.FixBGate = num3;
						characterizeUsingThruArgs3.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_S1D2_11,
							this._std2XThru.S_S1D2_12,
							this._std2XThru.S_S1D2_21,
							this._std2XThru.S_S1D2_22
						};
						List<Complex[]> list3 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs3);
						base.S_S1D2_11_A = list3[0];
						base.S_S1D2_12_A = list3[1];
						base.S_S1D2_21_A = list3[2];
						base.S_S1D2_22_A = list3[3];
						double refZ = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S1D2_11_A, base.S_S1D2_21_A, refZ);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S1D2_FA_PortD2 = impedanceProfile3.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
						characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs4.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs4.FixALen = editedFixtureALength;
						characterizeUsingThruArgs4.FixAGate = num3;
						characterizeUsingThruArgs4.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs4.FixBGate = num3;
						characterizeUsingThruArgs4.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_S3D2_11,
							this._std2XThru.S_S3D2_12,
							this._std2XThru.S_S3D2_21,
							this._std2XThru.S_S3D2_22
						};
						List<Complex[]> list4 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs4);
						base.S_S3D2_11_A = list4[0];
						base.S_S3D2_12_A = list4[1];
						base.S_S3D2_21_A = list4[2];
						base.S_S3D2_22_A = list4[3];
						double refZ2 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S3D2_11_A, base.S_S3D2_21_A, refZ2);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S3D2_FA_PortD2 = impedanceProfile4.YData.Last<double>();
						num = (short)1703542791;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)997720079;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_985;
					case 2:
						if (this._std2XThru.S_D1S2_11 != null)
						{
							goto IL_389;
						}
						goto IL_B6;
					case 3:
					case 7:
						num = (short)1352335371;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return;
					case 5:
						return;
					case 6:
						return;
					case 8:
						num = (short)1195573250;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (this._stdSecond2XThru.S_D1S2_11 != null)
						{
							num = (short)268828682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_985;
					case 10:
						goto IL_BA3;
					case 11:
						if (this._stdSecond2XThru.S11 == null)
						{
							num = (short)1404960772;
							num2 = (int)((IntPtr)num);
							continue;
						}
						editedFixtureBLength = this.theAFR.EditedFixtureBLength;
						num4 = this.theAFR.method_17(FixtureNames.FixtureB);
						num = (short)879296513;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
					{
						if (this._std2XThru.S11 == null)
						{
							num = (short)1047068677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						editedFixtureALength = this.theAFR.EditedFixtureALength;
						num3 = this.theAFR.method_17(FixtureNames.FixtureA);
						num = (short)1125034846;
						short num5 = num;
						num = (short)556575582;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_389;
						default:
							num = (short)900399104;
							if (num == 0)
							{
							}
							num = (short)2056454145;
							if (num == 0)
							{
							}
							num = (short)734920717;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 13:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)1356136456;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B6;
					case 15:
						num = (short)1324810240;
						num = (short)1181941769;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!UserSettings.Instance.Tweaks.ModeConversionOn)
					{
						num = (short)807141382;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1709309964;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B6:
					CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.theAFR.method_16();
					characterizeUsingThruArgs5.ThruData = new List<Complex[]>
					{
						this._std2XThru.S11,
						this._std2XThru.S12,
						this._std2XThru.S21,
						this._std2XThru.S22
					};
					characterizeUsingThruArgs5.ThruLen = base.Measured2XThruLength;
					characterizeUsingThruArgs5.FixALen = editedFixtureALength;
					characterizeUsingThruArgs5.FixBLen = editedFixtureALength;
					characterizeUsingThruArgs5.FixAGate = num3;
					characterizeUsingThruArgs5.FixBGate = num3;
					List<Complex[]> list5 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs5);
					base.SE11A = list5[0];
					base.SE12A = list5[1];
					base.SE21A = list5[2];
					base.SE22A = list5[3];
					double systemZ3 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(this._std2XThru.Freq, base.SE11A, base.SE21A, systemZ3);
					this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort2FA = impedanceProfile5.YData.Last<double>();
					CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.theAFR.method_16();
					characterizeUsingThruArgs6.ThruData = new List<Complex[]>
					{
						this._std2XThru.S33,
						this._std2XThru.S34,
						this._std2XThru.S43,
						this._std2XThru.S44
					};
					characterizeUsingThruArgs6.ThruLen = base.Measured2XThruLength;
					characterizeUsingThruArgs6.FixALen = editedFixtureALength;
					characterizeUsingThruArgs6.FixBLen = editedFixtureALength;
					characterizeUsingThruArgs6.FixAGate = num3;
					characterizeUsingThruArgs6.FixBGate = num3;
					List<Complex[]> list6 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs5);
					base.SE33A = list6[0];
					base.SE34A = list6[1];
					base.SE43A = list6[2];
					base.SE44A = list6[3];
					ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(this._std2XThru.Freq, base.SE33A, base.SE43A, systemZ3);
					this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort4FA = impedanceProfile6.YData.Last<double>();
					num = (short)1507983363;
					num2 = (int)((IntPtr)num);
					continue;
					IL_389:
					num = (short)1655701504;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_985:
				CharacterizeUsingThruArgs characterizeUsingThruArgs7 = this.theAFR.method_16();
				characterizeUsingThruArgs7.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S11,
					this._stdSecond2XThru.S12,
					this._stdSecond2XThru.S21,
					this._stdSecond2XThru.S22
				};
				characterizeUsingThruArgs7.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs7.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs7.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs7.FixAGate = num4;
				characterizeUsingThruArgs7.FixBGate = num4;
				List<Complex[]> list7 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs7);
				this.SE11B = list7[4];
				this.SE12B = list7[5];
				this.SE21B = list7[6];
				this.SE22B = list7[7];
				double systemZ4 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.SE22B, this.SE12B, systemZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort1FB = impedanceProfile7.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs8 = this.theAFR.method_16();
				characterizeUsingThruArgs8.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S33,
					this._stdSecond2XThru.S34,
					this._stdSecond2XThru.S43,
					this._stdSecond2XThru.S44
				};
				characterizeUsingThruArgs8.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs8.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs8.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs8.FixAGate = num4;
				characterizeUsingThruArgs8.FixBGate = num4;
				List<Complex[]> list8 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs8);
				this.SE33B = list8[4];
				this.SE34B = list8[5];
				this.SE43B = list8[6];
				this.SE44B = list8[7];
				ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.SE44B, this.SE34B, systemZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort3FB = impedanceProfile8.YData.Last<double>();
				return;
				IL_BA3:
				CharacterizeUsingThruArgs characterizeUsingThruArgs9 = this.theAFR.method_16();
				characterizeUsingThruArgs9.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs9.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs9.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs9.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs9.FixAGate = num4;
				characterizeUsingThruArgs9.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs9.FixBGate = num4;
				characterizeUsingThruArgs9.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_D1S2_11,
					this._stdSecond2XThru.S_D1S2_12,
					this._stdSecond2XThru.S_D1S2_21,
					this._stdSecond2XThru.S_D1S2_22
				};
				List<Complex[]> list9 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs9);
				this.S_D1S2_11_B = list9[4];
				this.S_D1S2_12_B = list9[5];
				this.S_D1S2_21_B = list9[6];
				this.S_D1S2_22_B = list9[7];
				double refZ3 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_D1S2_22_B, this.S_D1S2_12_B, refZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S2_FB_PortD1 = impedanceProfile9.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs10 = this.theAFR.method_16();
				characterizeUsingThruArgs10.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs10.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs10.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs10.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs10.FixAGate = num4;
				characterizeUsingThruArgs10.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs10.FixBGate = num4;
				characterizeUsingThruArgs10.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_D1S4_11,
					this._stdSecond2XThru.S_D1S4_12,
					this._stdSecond2XThru.S_D1S4_21,
					this._stdSecond2XThru.S_D1S4_22
				};
				List<Complex[]> list10 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs10);
				this.S_D1S4_11_B = list10[4];
				this.S_D1S4_12_B = list10[5];
				this.S_D1S4_21_B = list10[6];
				this.S_D1S4_22_B = list10[7];
				double refZ4 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_D1S4_22_B, this.S_D1S4_12_B, refZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S4_FB_PortD1 = impedanceProfile10.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs11 = this.theAFR.method_16();
				characterizeUsingThruArgs11.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs11.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs11.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs11.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs11.FixAGate = num4;
				characterizeUsingThruArgs11.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs11.FixBGate = num4;
				characterizeUsingThruArgs11.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_S1D2_11,
					this._stdSecond2XThru.S_S1D2_12,
					this._stdSecond2XThru.S_S1D2_21,
					this._stdSecond2XThru.S_S1D2_22
				};
				List<Complex[]> list11 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs11);
				this.S_S1D2_11_B = list11[4];
				this.S_S1D2_12_B = list11[5];
				this.S_S1D2_21_B = list11[6];
				this.S_S1D2_22_B = list11[7];
				double systemZ5 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile11 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_S1D2_22_B, this.S_S1D2_12_B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S1D2_FB_PortS1 = impedanceProfile11.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs12 = this.theAFR.method_16();
				characterizeUsingThruArgs12.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs12.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs12.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs12.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs12.FixAGate = num4;
				characterizeUsingThruArgs12.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs12.FixBGate = num4;
				characterizeUsingThruArgs12.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_S3D2_11,
					this._stdSecond2XThru.S_S3D2_12,
					this._stdSecond2XThru.S_S3D2_21,
					this._stdSecond2XThru.S_S3D2_22
				};
				List<Complex[]> list12 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs12);
				this.S_S3D2_11_B = list12[4];
				this.S_S3D2_12_B = list12[5];
				this.S_S3D2_21_B = list12[6];
				this.S_S3D2_22_B = list12[7];
				double systemZ6 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile12 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_S3D2_22_B, this.S_S3D2_12_B, systemZ6);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S3D2_FB_PortS3 = impedanceProfile12.YData.Last<double>();
				return;
			}
			}
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0007BFC4 File Offset: 0x0007A1C4
		protected override void Characterize_OneThru_ProportionalIL()
		{
			short num = (short)947139944;
			short num2 = num;
			num = (short)194917736;
			switch (num2 == num)
			{
			default:
				num = (short)827326464;
				break;
			case true:
				break;
			}
			num = (short)120258561;
			if (num == 0)
			{
			}
			num = (short)81330176;
			if (num == 0)
			{
			}
			base.Freqs = this._std2XThru.Freq;
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				this._std2XThru.Sdd11,
				this._std2XThru.Sdd12,
				this._std2XThru.Sdd21,
				this._std2XThru.Sdd22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
			base.Sdd11A = list[0];
			base.Sdd12A = list[1];
			base.Sdd21A = list[2];
			base.Sdd22A = list[3];
			this.Sdd11B = list[4];
			this.Sdd12B = list[5];
			this.Sdd21B = list[6];
			this.Sdd22B = list[7];
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				this._std2XThru.Scc11,
				this._std2XThru.Scc12,
				this._std2XThru.Scc21,
				this._std2XThru.Scc22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
			base.Scc11A = list2[0];
			base.Scc12A = list2[1];
			base.Scc21A = list2[2];
			base.Scc22A = list2[3];
			this.Scc11B = list2[4];
			this.Scc12B = list2[5];
			this.Scc21B = list2[6];
			this.Scc22B = list2[7];
			this.Charaterize_OneThru_ProportionalIL_ModeConversion();
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0007C208 File Offset: 0x0007A408
		protected void Charaterize_OneThru_ProportionalIL_ModeConversion()
		{
			short num = (short)749469696;
			switch (num)
			{
			default:
			{
				num = (short)1319567364;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)11321628;
						short num3 = num;
						num = (short)1197195548;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_33;
						}
						goto Block_4;
					}
					case 1:
						if (this._std2XThru.S_D1S2_21 != null)
						{
							num = (short)539820032;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_763;
					case 2:
						return;
					case 3:
						num = (short)1631191041;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_63;
					case 5:
						break;
					default:
						goto IL_63;
					}
					IL_33:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)1212874752;
						num = (short)362217475;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_763;
					IL_63:
					if (this._std2XThru.S11 == null)
					{
						num = (short)799342594;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1760165893;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_4:
				num = (short)181403648;
				if (num == 0)
				{
				}
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_D1S2_11,
					this._std2XThru.S_D1S2_12,
					this._std2XThru.S_D1S2_21,
					this._std2XThru.S_D1S2_22
				};
				List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
				base.S_D1S2_11_A = list[0];
				base.S_D1S2_12_A = list[1];
				base.S_D1S2_21_A = list[2];
				base.S_D1S2_22_A = list[3];
				double systemZ = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S2_11_A, base.S_D1S2_21_A, systemZ);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
				this.S_D1S2_11_B = list[4];
				this.S_D1S2_12_B = list[5];
				this.S_D1S2_21_B = list[6];
				this.S_D1S2_22_B = list[7];
				double refZ = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(this._std2XThru.Freq, this.S_D1S2_22_B, this.S_D1S2_12_B, refZ);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S2_FB_PortD1 = impedanceProfile2.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
				characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs2.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_D1S4_11,
					this._std2XThru.S_D1S4_12,
					this._std2XThru.S_D1S4_21,
					this._std2XThru.S_D1S4_22
				};
				List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
				base.S_D1S4_11_A = list2[0];
				base.S_D1S4_12_A = list2[1];
				base.S_D1S4_21_A = list2[2];
				base.S_D1S4_22_A = list2[3];
				double systemZ2 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S4_11_A, base.S_D1S4_21_A, systemZ2);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S4_FA_PortS4 = impedanceProfile3.YData.Last<double>();
				this.S_D1S4_11_B = list2[4];
				this.S_D1S4_12_B = list2[5];
				this.S_D1S4_21_B = list2[6];
				this.S_D1S4_22_B = list2[7];
				double refZ2 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(this._std2XThru.Freq, this.S_D1S4_22_B, this.S_D1S4_12_B, refZ2);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S4_FB_PortD1 = impedanceProfile4.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
				characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs3.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_S1D2_11,
					this._std2XThru.S_S1D2_12,
					this._std2XThru.S_S1D2_21,
					this._std2XThru.S_S1D2_22
				};
				List<Complex[]> list3 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs3);
				base.S_S1D2_11_A = list3[0];
				base.S_S1D2_12_A = list3[1];
				base.S_S1D2_21_A = list3[2];
				base.S_S1D2_22_A = list3[3];
				double refZ3 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S1D2_11_A, base.S_S1D2_21_A, refZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S1D2_FA_PortD2 = impedanceProfile5.YData.Last<double>();
				this.S_S1D2_11_B = list3[4];
				this.S_S1D2_12_B = list3[5];
				this.S_S1D2_21_B = list3[6];
				this.S_S1D2_22_B = list3[7];
				double systemZ3 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(this._std2XThru.Freq, this.S_S1D2_22_B, this.S_S1D2_12_B, systemZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S1D2_FB_PortS1 = impedanceProfile6.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
				characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs4.ThruData = new List<Complex[]>
				{
					this._std2XThru.S_S3D2_11,
					this._std2XThru.S_S3D2_12,
					this._std2XThru.S_S3D2_21,
					this._std2XThru.S_S3D2_22
				};
				List<Complex[]> list4 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs4);
				base.S_S3D2_11_A = list4[0];
				base.S_S3D2_12_A = list4[1];
				base.S_S3D2_21_A = list4[2];
				base.S_S3D2_22_A = list4[3];
				double refZ4 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S3D2_11_A, base.S_S3D2_21_A, refZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
				this.S_S3D2_11_B = list4[4];
				this.S_S3D2_12_B = list4[5];
				this.S_S3D2_21_B = list4[6];
				this.S_S3D2_22_B = list4[7];
				double systemZ4 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(this._std2XThru.Freq, this.S_S3D2_22_B, this.S_S3D2_12_B, systemZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
				return;
				IL_763:
				num = (short)1571684353;
				if (num == 0)
				{
				}
				CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.theAFR.method_16();
				characterizeUsingThruArgs5.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				List<Complex[]> list5 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs5);
				base.SE11A = list5[0];
				base.SE12A = list5[1];
				base.SE21A = list5[2];
				base.SE22A = list5[3];
				this.SE11B = list5[4];
				this.SE12B = list5[5];
				this.SE21B = list5[6];
				this.SE22B = list5[7];
				double systemZ5 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(this._std2XThru.Freq, base.SE11A, base.SE21A, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort2FA = impedanceProfile9.YData.Last<double>();
				ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(this._std2XThru.Freq, this.SE22B, this.SE12B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort1FB = impedanceProfile10.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.theAFR.method_16();
				characterizeUsingThruArgs6.ThruData = new List<Complex[]>
				{
					this._std2XThru.S33,
					this._std2XThru.S34,
					this._std2XThru.S43,
					this._std2XThru.S44
				};
				List<Complex[]> list6 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs6);
				base.SE33A = list6[0];
				base.SE34A = list6[1];
				base.SE43A = list6[2];
				base.SE44A = list6[3];
				this.SE33B = list6[4];
				this.SE34B = list6[5];
				this.SE43B = list6[6];
				this.SE44B = list6[7];
				ImpedanceProfile impedanceProfile11 = base.Transform2Impedance(this._std2XThru.Freq, base.SE33A, base.SE43A, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort4FA = impedanceProfile11.YData.Last<double>();
				ImpedanceProfile impedanceProfile12 = base.Transform2Impedance(this._std2XThru.Freq, this.SE44B, this.SE34B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort3FB = impedanceProfile12.YData.Last<double>();
				return;
			}
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0007CC44 File Offset: 0x0007AE44
		protected override void Characterize_TwoThrus_ProportionalIL()
		{
			short num = (short)1517973799;
			short num2 = num;
			num = (short)572748071;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1722941440;
				if (num == 0)
				{
				}
				num = (short)129630208;
				num = (short)1349779457;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				double editedFixtureALength = this.theAFR.EditedFixtureALength;
				double num3 = this.theAFR.method_17(FixtureNames.FixtureA);
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.Sdd11,
					this._std2XThru.Sdd12,
					this._std2XThru.Sdd21,
					this._std2XThru.Sdd22
				};
				characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
				characterizeUsingThruArgs.FixALen = editedFixtureALength;
				characterizeUsingThruArgs.FixBLen = editedFixtureALength;
				characterizeUsingThruArgs.FixAGate = num3;
				characterizeUsingThruArgs.FixBGate = num3;
				List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
				base.Sdd11A = list[0];
				base.Sdd12A = list[1];
				base.Sdd21A = list[2];
				base.Sdd22A = list[3];
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
				characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs2.ThruData = new List<Complex[]>
				{
					this._std2XThru.Scc11,
					this._std2XThru.Scc12,
					this._std2XThru.Scc21,
					this._std2XThru.Scc22
				};
				characterizeUsingThruArgs2.ThruLen = base.Measured2XThruLength;
				characterizeUsingThruArgs2.FixALen = editedFixtureALength;
				characterizeUsingThruArgs2.FixBLen = editedFixtureALength;
				characterizeUsingThruArgs2.FixAGate = num3;
				characterizeUsingThruArgs2.FixBGate = num3;
				List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
				base.Scc11A = list2[0];
				base.Scc12A = list2[1];
				base.Scc21A = list2[2];
				base.Scc22A = list2[3];
				double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
				double num4 = this.theAFR.method_17(FixtureNames.FixtureB);
				CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
				characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs3.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs3.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.Sdd11,
					this._stdSecond2XThru.Sdd12,
					this._stdSecond2XThru.Sdd21,
					this._stdSecond2XThru.Sdd22
				};
				characterizeUsingThruArgs3.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs3.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs3.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs3.FixAGate = num4;
				characterizeUsingThruArgs3.FixBGate = num4;
				List<Complex[]> list3 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs3);
				this.Sdd11B = list3[4];
				this.Sdd12B = list3[5];
				this.Sdd21B = list3[6];
				this.Sdd22B = list3[7];
				CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
				characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs4.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs4.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.Scc11,
					this._stdSecond2XThru.Scc12,
					this._stdSecond2XThru.Scc21,
					this._stdSecond2XThru.Scc22
				};
				characterizeUsingThruArgs4.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs4.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs4.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs4.FixAGate = num4;
				characterizeUsingThruArgs4.FixBGate = num4;
				List<Complex[]> list4 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs4);
				this.Scc11B = list4[4];
				this.Scc12B = list4[5];
				this.Scc21B = list4[6];
				this.Scc22B = list4[7];
				this.Charaterize_TwoThrus_ProportionalIL_ModeConversion();
				return;
			}
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0007D064 File Offset: 0x0007B264
		protected void Charaterize_TwoThrus_ProportionalIL_ModeConversion()
		{
			short num = (short)2125922304;
			switch (num)
			{
			default:
			{
				num = (short)1862533125;
				int num2 = (int)((IntPtr)num);
				double editedFixtureBLength;
				double num5;
				for (;;)
				{
					double editedFixtureALength;
					double num3;
					switch (num2)
					{
					case 0:
					{
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs.FixALen = editedFixtureALength;
						characterizeUsingThruArgs.FixAGate = num3;
						characterizeUsingThruArgs.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs.FixBGate = num3;
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_D1S2_11,
							this._std2XThru.S_D1S2_12,
							this._std2XThru.S_D1S2_21,
							this._std2XThru.S_D1S2_22
						};
						List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
						base.S_D1S2_11_A = list[0];
						base.S_D1S2_12_A = list[1];
						base.S_D1S2_21_A = list[2];
						base.S_D1S2_22_A = list[3];
						double systemZ = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S2_11_A, base.S_D1S2_21_A, systemZ);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
						characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs2.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs2.FixALen = editedFixtureALength;
						characterizeUsingThruArgs2.FixAGate = num3;
						characterizeUsingThruArgs2.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs2.FixBGate = num3;
						characterizeUsingThruArgs2.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_D1S4_11,
							this._std2XThru.S_D1S4_12,
							this._std2XThru.S_D1S4_21,
							this._std2XThru.S_D1S4_22
						};
						List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
						base.S_D1S4_11_A = list2[0];
						base.S_D1S4_12_A = list2[1];
						base.S_D1S4_21_A = list2[2];
						base.S_D1S4_22_A = list2[3];
						double systemZ2 = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(this._std2XThru.Freq, base.S_D1S4_11_A, base.S_D1S4_21_A, systemZ2);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S4_FA_PortS4 = impedanceProfile2.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.theAFR.method_16();
						characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs3.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs3.FixALen = editedFixtureALength;
						characterizeUsingThruArgs3.FixAGate = num3;
						characterizeUsingThruArgs3.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs3.FixBGate = num3;
						characterizeUsingThruArgs3.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_S1D2_11,
							this._std2XThru.S_S1D2_12,
							this._std2XThru.S_S1D2_21,
							this._std2XThru.S_S1D2_22
						};
						List<Complex[]> list3 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs3);
						base.S_S1D2_11_A = list3[0];
						base.S_S1D2_12_A = list3[1];
						base.S_S1D2_21_A = list3[2];
						base.S_S1D2_22_A = list3[3];
						double refZ = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S1D2_11_A, base.S_S1D2_21_A, refZ);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S1D2_FA_PortD2 = impedanceProfile3.YData.Last<double>();
						CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.theAFR.method_16();
						characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs4.ThruLen = base.Measured2XThruLength;
						characterizeUsingThruArgs4.FixALen = editedFixtureALength;
						characterizeUsingThruArgs4.FixAGate = num3;
						characterizeUsingThruArgs4.FixBLen = editedFixtureALength;
						characterizeUsingThruArgs4.FixBGate = num3;
						characterizeUsingThruArgs4.ThruData = new List<Complex[]>
						{
							this._std2XThru.S_S3D2_11,
							this._std2XThru.S_S3D2_12,
							this._std2XThru.S_S3D2_21,
							this._std2XThru.S_S3D2_22
						};
						List<Complex[]> list4 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs4);
						base.S_S3D2_11_A = list4[0];
						base.S_S3D2_12_A = list4[1];
						base.S_S3D2_21_A = list4[2];
						base.S_S3D2_22_A = list4[3];
						double refZ2 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(this._std2XThru.Freq, base.S_S3D2_11_A, base.S_S3D2_21_A, refZ2);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S3D2_FA_PortD2 = impedanceProfile4.YData.Last<double>();
						num = (short)1337327625;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return;
					case 2:
						if (this._std2XThru.S_D1S2_11 != null)
						{
							num = (short)1932591104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E4;
					case 3:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)1134231558;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E4;
					case 4:
					{
						num = (short)998637249;
						short num4 = num;
						num = (short)2037382849;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_33;
						}
						goto Block_5;
					}
					case 5:
						goto IL_125;
					case 6:
						num = (short)1741029378;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this._stdSecond2XThru.S11 == null)
						{
							num = (short)882049028;
							num2 = (int)((IntPtr)num);
							continue;
						}
						editedFixtureBLength = this.theAFR.EditedFixtureBLength;
						num5 = this.theAFR.method_17(FixtureNames.FixtureB);
						num = (short)1253310477;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)1321795594;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					case 11:
						num = (short)1732771840;
						num = (short)434634759;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (this._stdSecond2XThru.S_D1S2_11 != null)
						{
							num = (short)1001783308;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DF2;
					case 12:
						goto IL_93D;
					case 13:
						break;
					default:
						goto IL_125;
					}
					IL_33:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)1807220744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DF2;
					IL_125:
					if (this._std2XThru.S11 == null)
					{
						num = (short)1928265729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)805437441;
					if (num == 0)
					{
					}
					editedFixtureALength = this.theAFR.EditedFixtureALength;
					num3 = this.theAFR.method_17(FixtureNames.FixtureA);
					num = (short)550371331;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E4:
					CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.theAFR.method_16();
					characterizeUsingThruArgs5.ThruData = new List<Complex[]>
					{
						this._std2XThru.S11,
						this._std2XThru.S12,
						this._std2XThru.S21,
						this._std2XThru.S22
					};
					characterizeUsingThruArgs5.ThruLen = base.Measured2XThruLength;
					characterizeUsingThruArgs5.FixALen = editedFixtureALength;
					characterizeUsingThruArgs5.FixBLen = editedFixtureALength;
					characterizeUsingThruArgs5.FixAGate = num3;
					characterizeUsingThruArgs5.FixBGate = num3;
					List<Complex[]> list5 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs5);
					base.SE11A = list5[0];
					base.SE12A = list5[1];
					base.SE21A = list5[2];
					base.SE22A = list5[3];
					double systemZ3 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(this._std2XThru.Freq, base.SE11A, base.SE21A, systemZ3);
					this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort2FA = impedanceProfile5.YData.Last<double>();
					CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.theAFR.method_16();
					characterizeUsingThruArgs6.ThruData = new List<Complex[]>
					{
						this._std2XThru.S33,
						this._std2XThru.S34,
						this._std2XThru.S43,
						this._std2XThru.S44
					};
					characterizeUsingThruArgs6.ThruLen = base.Measured2XThruLength;
					characterizeUsingThruArgs6.FixALen = editedFixtureALength;
					characterizeUsingThruArgs6.FixBLen = editedFixtureALength;
					characterizeUsingThruArgs6.FixAGate = num3;
					characterizeUsingThruArgs6.FixBGate = num3;
					List<Complex[]> list6 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs5);
					base.SE33A = list6[0];
					base.SE34A = list6[1];
					base.SE43A = list6[2];
					base.SE44A = list6[3];
					ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(this._std2XThru.Freq, base.SE33A, base.SE43A, systemZ3);
					this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort4FA = impedanceProfile6.YData.Last<double>();
					num = (short)246480907;
					num2 = (int)((IntPtr)num);
				}
				Block_5:
				num = (short)258342912;
				if (num == 0)
				{
				}
				return;
				IL_93D:
				CharacterizeUsingThruArgs characterizeUsingThruArgs7 = this.theAFR.method_16();
				characterizeUsingThruArgs7.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs7.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs7.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs7.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs7.FixAGate = num5;
				characterizeUsingThruArgs7.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs7.FixBGate = num5;
				characterizeUsingThruArgs7.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_D1S2_11,
					this._stdSecond2XThru.S_D1S2_12,
					this._stdSecond2XThru.S_D1S2_21,
					this._stdSecond2XThru.S_D1S2_22
				};
				List<Complex[]> list7 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs7);
				this.S_D1S2_11_B = list7[4];
				this.S_D1S2_12_B = list7[5];
				this.S_D1S2_21_B = list7[6];
				this.S_D1S2_22_B = list7[7];
				double refZ3 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_D1S2_22_B, this.S_D1S2_12_B, refZ3);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S2_FB_PortD1 = impedanceProfile7.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs8 = this.theAFR.method_16();
				characterizeUsingThruArgs8.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs8.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs8.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs8.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs8.FixAGate = num5;
				characterizeUsingThruArgs8.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs8.FixBGate = num5;
				characterizeUsingThruArgs8.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_D1S4_11,
					this._stdSecond2XThru.S_D1S4_12,
					this._stdSecond2XThru.S_D1S4_21,
					this._stdSecond2XThru.S_D1S4_22
				};
				List<Complex[]> list8 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs8);
				this.S_D1S4_11_B = list8[4];
				this.S_D1S4_12_B = list8[5];
				this.S_D1S4_21_B = list8[6];
				this.S_D1S4_22_B = list8[7];
				double refZ4 = 2.0 * this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_D1S4_22_B, this.S_D1S4_12_B, refZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S4_FB_PortD1 = impedanceProfile8.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs9 = this.theAFR.method_16();
				characterizeUsingThruArgs9.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs9.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs9.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs9.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs9.FixAGate = num5;
				characterizeUsingThruArgs9.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs9.FixBGate = num5;
				characterizeUsingThruArgs9.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_S1D2_11,
					this._stdSecond2XThru.S_S1D2_12,
					this._stdSecond2XThru.S_S1D2_21,
					this._stdSecond2XThru.S_S1D2_22
				};
				List<Complex[]> list9 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs9);
				this.S_S1D2_11_B = list9[4];
				this.S_S1D2_12_B = list9[5];
				this.S_S1D2_21_B = list9[6];
				this.S_S1D2_22_B = list9[7];
				double systemZ4 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_S1D2_22_B, this.S_S1D2_12_B, systemZ4);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S1D2_FB_PortS1 = impedanceProfile9.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs10 = this.theAFR.method_16();
				characterizeUsingThruArgs10.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs10.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs10.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs10.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs10.FixAGate = num5;
				characterizeUsingThruArgs10.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs10.FixBGate = num5;
				characterizeUsingThruArgs10.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S_S3D2_11,
					this._stdSecond2XThru.S_S3D2_12,
					this._stdSecond2XThru.S_S3D2_21,
					this._stdSecond2XThru.S_S3D2_22
				};
				List<Complex[]> list10 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs10);
				this.S_S3D2_11_B = list10[4];
				this.S_S3D2_12_B = list10[5];
				this.S_S3D2_21_B = list10[6];
				this.S_S3D2_22_B = list10[7];
				double systemZ5 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.S_S3D2_22_B, this.S_S3D2_12_B, systemZ5);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S3D2_FB_PortS3 = impedanceProfile10.YData.Last<double>();
				return;
				IL_DF2:
				CharacterizeUsingThruArgs characterizeUsingThruArgs11 = this.theAFR.method_16();
				characterizeUsingThruArgs11.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S11,
					this._stdSecond2XThru.S12,
					this._stdSecond2XThru.S21,
					this._stdSecond2XThru.S22
				};
				characterizeUsingThruArgs11.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs11.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs11.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs11.FixAGate = num5;
				characterizeUsingThruArgs11.FixBGate = num5;
				List<Complex[]> list11 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs11);
				this.SE11B = list11[4];
				this.SE12B = list11[5];
				this.SE21B = list11[6];
				this.SE22B = list11[7];
				double systemZ6 = this.theAFR.SystemZ0;
				ImpedanceProfile impedanceProfile11 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.SE22B, this.SE12B, systemZ6);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort1FB = impedanceProfile11.YData.Last<double>();
				CharacterizeUsingThruArgs characterizeUsingThruArgs12 = this.theAFR.method_16();
				characterizeUsingThruArgs12.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S33,
					this._stdSecond2XThru.S34,
					this._stdSecond2XThru.S43,
					this._stdSecond2XThru.S44
				};
				characterizeUsingThruArgs12.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs12.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs12.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs12.FixAGate = num5;
				characterizeUsingThruArgs12.FixBGate = num5;
				List<Complex[]> list12 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs12);
				this.SE33B = list12[4];
				this.SE34B = list12[5];
				this.SE43B = list12[6];
				this.SE44B = list12[7];
				ImpedanceProfile impedanceProfile12 = base.Transform2Impedance(this._stdSecond2XThru.Freq, this.SE44B, this.SE34B, systemZ6);
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort3FB = impedanceProfile12.YData.Last<double>();
				return;
			}
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0007E080 File Offset: 0x0007C280
		protected override void Characterize_ReflectsA_ReflectsB()
		{
			List<Complex[]> list2;
			List<Complex[]> list3;
			for (;;)
			{
				this.Characterize_ReflectsA();
				List<Complex[]> list = base.Characterize_Reflects(FixtureNames.FixtureB, this.GetStdBOpen(), this.GetStdBShort());
				this.Sdd11B = list[3];
				this.Sdd12B = list[2];
				this.Sdd21B = list[1];
				this.Sdd22B = list[0];
				this.Scc11B = list[7];
				this.Scc12B = list[6];
				this.Scc21B = list[5];
				this.Scc22B = list[4];
				short num = (short)720044035;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1520710274;
						short num3 = num;
						num = (short)420688514;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4A;
						default:
							num = (short)1952317440;
							if (num == 0)
							{
							}
							if (list2 == null)
							{
								num = (short)1305608193;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1BC;
						}
						break;
					}
					case 1:
						return;
					case 2:
						if (list3 == null)
						{
							num = (short)1560018948;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_295;
					case 3:
						goto IL_4A;
					case 4:
						return;
					case 5:
						num = (short)1472135168;
						list2 = base.ModeConversion_Reflects_V2(FixtureNames.FixtureB, this.GetStdBOpen(), this.GetStdBShort());
						num = (short)1558904833;
						if (num == 0)
						{
						}
						num = (short)1854013440;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_4A:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)45678597;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						list3 = base.ModeConversion_Reflects(FixtureNames.FixtureB, this.GetStdBOpen(), this.GetStdBShort());
						num = (short)1096089602;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			IL_1BC:
			this.S_D1S2_11_B = list2[3];
			this.S_D1S2_12_B = list2[2];
			this.S_D1S2_21_B = list2[1];
			this.S_D1S2_22_B = list2[0];
			this.S_D1S4_11_B = list2[7];
			this.S_D1S4_12_B = list2[6];
			this.S_D1S4_21_B = list2[5];
			this.S_D1S4_22_B = list2[4];
			this.S_S1D2_11_B = list2[11];
			this.S_S1D2_12_B = list2[10];
			this.S_S1D2_21_B = list2[9];
			this.S_S1D2_22_B = list2[8];
			this.S_S3D2_11_B = list2[15];
			this.S_S3D2_12_B = list2[14];
			this.S_S3D2_21_B = list2[13];
			this.S_S3D2_22_B = list2[12];
			return;
			IL_295:
			this.SE11B = list3[3];
			this.SE12B = list3[2];
			this.SE21B = list3[1];
			this.SE22B = list3[0];
			this.SE33B = list3[7];
			this.SE34B = list3[6];
			this.SE43B = list3[5];
			this.SE44B = list3[4];
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0007E38C File Offset: 0x0007C58C
		protected override void Characterize_ReflectsA_BequalsA()
		{
			short num = (short)365232128;
			this.Characterize_ReflectsA();
			this.Sdd11B = co.a<Complex>(base.Sdd22A);
			this.Sdd12B = co.a<Complex>(base.Sdd21A);
			this.Sdd21B = co.a<Complex>(base.Sdd12A);
			this.Sdd22B = co.a<Complex>(base.Sdd11A);
			this.Scc11B = co.a<Complex>(base.Scc22A);
			this.Scc12B = co.a<Complex>(base.Scc21A);
			this.Scc21B = co.a<Complex>(base.Scc12A);
			this.Scc22B = co.a<Complex>(base.Scc11A);
			if (this.theAFR.IsModeConversionV2)
			{
				num = (short)1672910700;
				short num2 = num;
				num = (short)506566508;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2027421697;
					if (num == 0)
					{
					}
					num = (short)256966656;
					if (num == 0)
					{
					}
					this.S_D1S2_11_B = base.S_D1S2_11_A;
					this.S_D1S2_12_B = base.S_D1S2_12_A;
					this.S_D1S2_21_B = base.S_D1S2_21_A;
					this.S_D1S2_22_B = base.S_D1S2_22_A;
					this.S_D1S4_11_B = base.S_D1S4_11_A;
					this.S_D1S4_12_B = base.S_D1S4_12_A;
					this.S_D1S4_21_B = base.S_D1S4_21_A;
					this.S_D1S4_22_B = base.S_D1S4_22_A;
					this.S_S1D2_11_B = base.S_S1D2_11_A;
					this.S_S1D2_12_B = base.S_S1D2_12_A;
					this.S_S1D2_21_B = base.S_S1D2_21_A;
					this.S_S1D2_22_B = base.S_S1D2_22_A;
					this.S_S3D2_11_B = base.S_S3D2_11_A;
					this.S_S3D2_12_B = base.S_S3D2_12_A;
					this.S_S3D2_21_B = base.S_S3D2_21_A;
					this.S_S3D2_22_B = base.S_S3D2_22_A;
					return;
				}
			}
			this.SE11B = base.SE11A;
			this.SE12B = base.SE12A;
			this.SE21B = base.SE21A;
			this.SE22B = base.SE22A;
			this.SE33B = base.SE33A;
			this.SE34B = base.SE34A;
			this.SE43B = base.SE43A;
			this.SE44B = base.SE44A;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0007E5B4 File Offset: 0x0007C7B4
		protected override void Characterize_ReplaceS11AS22B()
		{
			short num = (short)394395648;
			switch (num)
			{
			default:
			{
				num = (short)1225392130;
				int num2 = (int)((IntPtr)num);
				double systemZ2;
				ImpedanceProfile impedanceProfile7;
				for (;;)
				{
					double[] freq;
					ImpedanceProfile impedanceProfile3;
					ImpedanceProfile impedanceProfile4;
					double fixAGate;
					double fixBGate;
					Complex[] scc;
					Complex[] scc2;
					Complex[] scc3;
					Complex[] scc4;
					Tuple<Complex[], Complex[]> tuple6;
					switch (num2)
					{
					case 0:
						num = (short)1305083905;
						if (num == 0)
						{
						}
						num = (short)832897047;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)929759236;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_E75;
					case 3:
						if (base.S_D1S2_11_A != null)
						{
							num = (short)680984577;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_512;
					case 4:
					{
						FixtureDifferentialThruStandard stdFixturedDut;
						if (stdFixturedDut.S_D1S2_11 != null)
						{
							num = (short)1925578764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_512;
					}
					case 5:
					{
						double num3;
						ImpedanceProfile impedanceProfile;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S1D2_FDUT_FA_PortD2 = (this.theAFR.IsBandLimitedDevice ? num3 : impedanceProfile.YData.Last<double>());
						double systemZ = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, this.S_S1D2_22_B, this.S_S1D2_12_B, systemZ);
						num = (short)548667407;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZComn0, impedanceProfile3.YData.Last<double>(), base.Scc11A, base.Scc12A, base.Scc21A, base.Scc22A);
						AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZComn0, impedanceProfile4.YData.Last<double>(), this.Scc11B, this.Scc12B, this.Scc21B, this.Scc22B);
						num = (short)160104448;
						num = (short)1083310109;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							goto IL_D0E;
						}
						goto IL_2BE;
					case 8:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1711996946;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_572;
					case 9:
						AFRWorker.PortZ2Transform(impedanceProfile3.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZComn0, base.Scc11A, base.Scc12A, base.Scc21A, base.Scc22A);
						AFRWorker.PortZ1Transform(impedanceProfile4.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZComn0, this.Scc11B, this.Scc12B, this.Scc21B, this.Scc22B);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZComFDUT = impedanceProfile3.YData.Last<double>();
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZComFDUT = impedanceProfile4.YData.Last<double>();
						num = (short)383123484;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						double num4;
						ImpedanceProfile impedanceProfile5;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S4_FDUT_FB_PortD1 = (this.theAFR.IsBandLimitedDevice ? num4 : impedanceProfile5.YData.Last<double>());
						CharacterizeUsingThruArgs characterizeUsingThruArgs;
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						FixtureDifferentialThruStandard stdFixturedDut;
						Tuple<Complex[], Complex[]> tuple = AFRWorker.Characterize_S11AS22B(freq, stdFixturedDut.S_S1D2_11, stdFixturedDut.S_S1D2_12, stdFixturedDut.S_S1D2_21, stdFixturedDut.S_S1D2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						base.S_S1D2_11_A = tuple.Item1;
						this.S_S1D2_22_B = tuple.Item2;
						double num3 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, base.S_S1D2_11_A, base.S_S1D2_21_A, num3);
						num = (short)1277558789;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						double num5;
						ImpedanceProfile impedanceProfile6;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_S3D2_FDUT_FA_PortD2 = (this.theAFR.IsBandLimitedDevice ? num5 : impedanceProfile6.YData.Last<double>());
						systemZ2 = this.theAFR.SystemZ0;
						impedanceProfile7 = base.Transform2Impedance(freq, this.S_S3D2_22_B, this.S_S3D2_12_B, systemZ2);
						num = (short)542834705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						CharacterizeUsingThruArgs characterizeUsingThruArgs;
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.IsLargeGatingSpanCompensation = false;
						FixtureDifferentialThruStandard stdFixturedDut;
						Tuple<Complex[], Complex[]> tuple2 = AFRWorker.Characterize_S11AS22B(freq, stdFixturedDut.S_D1S2_11, stdFixturedDut.S_D1S2_12, stdFixturedDut.S_D1S2_21, stdFixturedDut.S_D1S2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						base.S_D1S2_11_A = tuple2.Item1;
						this.S_D1S2_22_B = tuple2.Item2;
						double systemZ3 = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(freq, base.S_D1S2_11_A, base.S_D1S2_21_A, systemZ3);
						num = (short)1485439009;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						if (UserSettings.Instance.Tweaks.ModeConversionOn)
						{
							num = (short)276496384;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 14:
						return;
					case 15:
					{
						double systemZ;
						ImpedanceProfile impedanceProfile2;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S1D2_FDUT_FB_PortS1 = (this.theAFR.IsBandLimitedDevice ? systemZ : impedanceProfile2.YData.Last<double>());
						CharacterizeUsingThruArgs characterizeUsingThruArgs;
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						FixtureDifferentialThruStandard stdFixturedDut;
						Tuple<Complex[], Complex[]> tuple3 = AFRWorker.Characterize_S11AS22B(freq, stdFixturedDut.S_S3D2_11, stdFixturedDut.S_S3D2_12, stdFixturedDut.S_S3D2_21, stdFixturedDut.S_S3D2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						base.S_S3D2_11_A = tuple3.Item1;
						this.S_S3D2_22_B = tuple3.Item2;
						double num5 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(freq, base.S_S3D2_11_A, base.S_S3D2_21_A, num5);
						num = (short)1606615051;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						return;
					case 17:
						goto IL_FC3;
					case 18:
					{
						ImpedanceProfile impedanceProfile9;
						AFRWorker.PortZ2Transform(impedanceProfile9.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZDiff0, base.Sdd11A, base.Sdd12A, base.Sdd21A, base.Sdd22A);
						ImpedanceProfile impedanceProfile10;
						AFRWorker.PortZ1Transform(impedanceProfile10.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZDiff0, this.Sdd11B, this.Sdd12B, this.Sdd21B, this.Sdd22B);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZDiffFDUT = impedanceProfile9.YData.Last<double>();
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZDiffFDUT = impedanceProfile10.YData.Last<double>();
						num = (short)381354004;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						FixtureDifferentialThruStandard stdFixturedDut;
						Complex[] s = stdFixturedDut.S11;
						Complex[] s2 = stdFixturedDut.S12;
						Complex[] s3 = stdFixturedDut.S21;
						Complex[] s4 = stdFixturedDut.S22;
						Tuple<Complex[], Complex[]> tuple4 = AFRWorker.Characterize_S11AS22B(freq, s, s2, s3, s4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, null);
						base.SE11A = tuple4.Item1;
						this.SE22B = tuple4.Item2;
						ImpedanceProfile impedanceProfile11 = base.Transform2Impedance(freq, base.SE11A, base.SE21A, this.theAFR.SystemZ0);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort2DutFA = impedanceProfile11.YData.Last<double>();
						ImpedanceProfile impedanceProfile12 = base.Transform2Impedance(freq, this.SE22B, this.SE12B, this.theAFR.SystemZ0);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort1DutFB = impedanceProfile12.YData.Last<double>();
						Complex[] s5 = stdFixturedDut.S33;
						Complex[] s6 = stdFixturedDut.S34;
						Complex[] s7 = stdFixturedDut.S43;
						Complex[] s8 = stdFixturedDut.S44;
						Tuple<Complex[], Complex[]> tuple5 = AFRWorker.Characterize_S11AS22B(freq, s5, s6, s7, s8, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, null);
						base.SE33A = tuple5.Item1;
						this.SE44B = tuple5.Item2;
						ImpedanceProfile impedanceProfile13 = base.Transform2Impedance(freq, base.SE33A, base.SE43A, this.theAFR.SystemZ0);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSePort4DutFA = impedanceProfile13.YData.Last<double>();
						ImpedanceProfile impedanceProfile14 = base.Transform2Impedance(freq, this.SE44B, this.SE34B, this.theAFR.SystemZ0);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSePort3DutFB = impedanceProfile14.YData.Last<double>();
						num = (short)1484455952;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						goto IL_572;
					case 21:
					{
						FixtureDifferentialThruStandard stdFixturedDut;
						if (stdFixturedDut.S11 != null)
						{
							num = (short)605028371;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 22:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1035403273;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2EF;
					case 23:
						if (this.theAFR.IsModeConversionV2)
						{
							num = (short)127008795;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_512;
					case 24:
					{
						FixtureDifferentialThruStandard stdFixturedDut;
						if (stdFixturedDut == null)
						{
							num = (short)531496974;
							num2 = (int)((IntPtr)num);
							continue;
						}
						freq = stdFixturedDut.Freq;
						Complex[] sdd = stdFixturedDut.Sdd11;
						Complex[] sdd2 = stdFixturedDut.Sdd12;
						Complex[] sdd3 = stdFixturedDut.Sdd21;
						Complex[] sdd4 = stdFixturedDut.Sdd22;
						scc = stdFixturedDut.Scc11;
						scc2 = stdFixturedDut.Scc12;
						scc3 = stdFixturedDut.Scc21;
						scc4 = stdFixturedDut.Scc22;
						fixAGate = this.theAFR.method_17(FixtureNames.FixtureA);
						fixBGate = this.theAFR.method_17(FixtureNames.FixtureB);
						CharacterizeUsingThruArgs characterizeUsingThruArgs = new CharacterizeUsingThruArgs();
						characterizeUsingThruArgs.IsFixturedDUT = true;
						characterizeUsingThruArgs.IsGammaExtractionOnly = false;
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.IsLargeGatingSpanCompensation = (this.GetCharacterizationMethod() == CharacterizationMethod.FixAB_TwoThruEquIL);
						characterizeUsingThruArgs.Success = base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_Success;
						characterizeUsingThruArgs.SuccessN = base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_SuccessN;
						characterizeUsingThruArgs.Gamma = base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_Gamma;
						characterizeUsingThruArgs.GammaN = base.ExtractedFixturesData[FixtureNames.FixtureA].S_DD_GammaN;
						tuple6 = AFRWorker.Characterize_S11AS22B(freq, sdd, sdd2, sdd3, sdd4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(freq, tuple6.Item1, base.Sdd21A, 2.0 * this.theAFR.SystemZ0);
						ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(freq, tuple6.Item2, this.Sdd12B, 2.0 * this.theAFR.SystemZ0);
						num = (short)30801945;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)336461858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 26:
						return;
					case 27:
						num = (short)289472515;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_2EF;
					case 29:
						goto IL_2BE;
					case 30:
					{
						double systemZ4;
						ImpedanceProfile impedanceProfile15;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S4_FDUT_FA_PortS4 = (this.theAFR.IsBandLimitedDevice ? systemZ4 : impedanceProfile15.YData.Last<double>());
						double num4 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(freq, this.S_D1S4_22_B, this.S_D1S4_12_B, num4);
						num = (short)1583022090;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 31:
					{
						double num6;
						ImpedanceProfile impedanceProfile16;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_D1S2_FDUT_FB_PortD1 = (this.theAFR.IsBandLimitedDevice ? num6 : impedanceProfile16.YData.Last<double>());
						CharacterizeUsingThruArgs characterizeUsingThruArgs;
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						FixtureDifferentialThruStandard stdFixturedDut;
						Tuple<Complex[], Complex[]> tuple7 = AFRWorker.Characterize_S11AS22B(freq, stdFixturedDut.S_D1S4_11, stdFixturedDut.S_D1S4_12, stdFixturedDut.S_D1S4_21, stdFixturedDut.S_D1S4_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						base.S_D1S4_11_A = tuple7.Item1;
						this.S_D1S4_22_B = tuple7.Item2;
						double systemZ4 = this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile15 = base.Transform2Impedance(freq, base.S_D1S4_11_A, base.S_D1S4_21_A, systemZ4);
						num = (short)34537502;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						break;
					case 33:
					{
						double systemZ3;
						ImpedanceProfile impedanceProfile8;
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].Z_D1S2_FDUT_FA_PortS2 = (this.theAFR.IsBandLimitedDevice ? systemZ3 : impedanceProfile8.YData.Last<double>());
						double num6 = 2.0 * this.theAFR.SystemZ0;
						ImpedanceProfile impedanceProfile16 = base.Transform2Impedance(freq, this.S_D1S2_22_B, this.S_D1S2_12_B, num6);
						num = (short)1242955807;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 34:
					{
						ImpedanceProfile impedanceProfile9;
						AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZDiff0, impedanceProfile9.YData.Last<double>(), base.Sdd11A, base.Sdd12A, base.Sdd21A, base.Sdd22A);
						ImpedanceProfile impedanceProfile10;
						AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZDiff0, impedanceProfile10.YData.Last<double>(), this.Sdd11B, this.Sdd12B, this.Sdd21B, this.Sdd22B);
						num = (short)85458976;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_E75;
					}
					base.Sdd11A = tuple6.Item1;
					this.Sdd22B = tuple6.Item2;
					num = (short)1302724616;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2BE:
					Tuple<Complex[], Complex[]> tuple8;
					base.Scc11A = tuple8.Item1;
					this.Scc22B = tuple8.Item2;
					num = (short)1308688406;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2EF:
					num = (short)1845559309;
					num2 = (int)((IntPtr)num);
					continue;
					IL_512:
					num = (short)1724055573;
					num2 = (int)((IntPtr)num);
					continue;
					IL_572:
					CharacterizeUsingThruArgs characterizeUsingThruArgs2 = new CharacterizeUsingThruArgs();
					characterizeUsingThruArgs2.IsFixturedDUT = true;
					characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
					characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs2.IsLargeGatingSpanCompensation = (this.GetCharacterizationMethod() == CharacterizationMethod.FixAB_TwoThruEquIL);
					tuple8 = AFRWorker.Characterize_S11AS22B(freq, scc, scc2, scc3, scc4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs2);
					impedanceProfile3 = base.Transform2Impedance(freq, tuple8.Item1, base.Scc21A, this.theAFR.SystemZ0 / 2.0);
					impedanceProfile4 = base.Transform2Impedance(freq, tuple8.Item2, this.Scc12B, this.theAFR.SystemZ0 / 2.0);
					num = (short)1429340167;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D0E:
					num = (short)614268934;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E75:
					num = (short)609885514;
					short num7 = num;
					num = (short)1906580810;
					switch ((num7 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_D0E;
					default:
						num = (short)1639448576;
						if (num == 0)
						{
						}
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1052246042;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							FixtureDifferentialThruStandard stdFixturedDut = this._stdFixturedDut;
							num = (short)1277755416;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				return;
				IL_FC3:
				this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].Z_S3D2_FDUT_FB_PortS3 = (this.theAFR.IsBandLimitedDevice ? systemZ2 : impedanceProfile7.YData.Last<double>());
				return;
			}
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0007F5BC File Offset: 0x0007D7BC
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
		{
			short num = (short)591462409;
			int num2 = (int)((IntPtr)num);
			ImpedanceProfile[] result;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 3:
				case 4:
				case 11:
					return result;
				case 1:
					if (base.IsStdSecond2XThruUsed)
					{
						num = (short)1804402705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					result = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureB);
					num = (short)733347851;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					result = base.GetImpedanceProfile_StdA_OpenOrShort();
					num = (short)2065891331;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					num = (short)76828989;
					short num3 = num;
					num = (short)439308605;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1132396544;
						if (num == 0)
						{
						}
						ImpedanceProfile[] result2 = base.GetImpedanceProfile_StdA_OpenOrShort();
						num = (short)66453514;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 6:
					result = this.method_38();
					num = (short)1072037892;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (this.theAFR.Use_A_ReflectsOnly_B_isIdentical_with_A)
					{
						num = (short)319684610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)797900816;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					num = (short)1237319681;
					if (num == 0)
					{
					}
					ImpedanceProfile[] result2 = null;
					num = (short)1696989197;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
					goto IL_EC;
				case 10:
				case 12:
				{
					ImpedanceProfile[] result2;
					return result2;
				}
				case 13:
				{
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)445710341;
						num2 = (int)((IntPtr)num);
						continue;
					}
					ImpedanceProfile[] result2 = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureA);
					num = (short)1648099340;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					if (fixName == FixtureNames.FixtureB)
					{
						num = (short)696057871;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_299;
				case 15:
					result = null;
					num = (short)156893184;
					num = (short)1373044743;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)578813958;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1416298497;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					result = this.method_37(FixtureNames.FixtureB);
					break;
				default:
					goto IL_EC;
				}
				num = (short)1386151936;
				num2 = (int)((IntPtr)num);
				continue;
				IL_EC:
				if (fixName == FixtureNames.FixtureA)
				{
					num = (short)1277689864;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)32702478;
					num2 = (int)((IntPtr)num);
				}
			}
			return result;
			IL_299:
			throw new Exception("Cannot get impedance profile of " + fixName.ToString());
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0007F880 File Offset: 0x0007DA80
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
		{
			short num = (short)667568010;
			short num2 = num;
			num = (short)1146832778;
			switch (num2 == num)
			{
			default:
				num = (short)1300037633;
				if (num == 0)
				{
				}
				num = (short)1065287680;
				num = (short)1391788032;
				if (num == 0)
				{
				}
				return base.GetImpedanceProfile_FixtureDut(fixName);
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0007F8F0 File Offset: 0x0007DAF0
		public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
		{
			short num = (short)755826691;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_B8;
				case 1:
				{
					num = (short)796832721;
					short num3 = num;
					num = (short)679195601;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_3;
				}
				case 2:
					if (fixName == FixtureNames.FixtureB)
					{
						num = (short)1501233153;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E0;
				}
				IL_16:
				if (fixName == FixtureNames.FixtureA)
				{
					num = (short)1613365248;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1617362945;
					if (num == 0)
					{
					}
					num = (short)1605435394;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			goto IL_CD;
			IL_B8:
			return base.GetImpedanceProfile_Fix_Extracted(FixtureNames.FixtureA, base.GetTemporaryFilePathOf(FixtureNames.FixtureA, ""), theFarEnd);
			IL_CD:
			num = (short)325582848;
			if (num != 0)
			{
			}
			return base.GetImpedanceProfile_Fix_Extracted(FixtureNames.FixtureB, base.GetTemporaryFilePathOf(FixtureNames.FixtureB, ""), theFarEnd);
			IL_E0:
			num = (short)1831600128;
			throw new Exception("Cannot get impedance profile of extracted fixture " + fixName.ToString());
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0007FA18 File Offset: 0x0007DC18
		private ImpedanceProfile[] method_37(FixtureNames fixtureNames_0)
		{
			for (;;)
			{
				IL_00:
				short num = (short)835518464;
				switch (num)
				{
				default:
				{
					num = (short)25427969;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						ImpedanceProfile impedanceProfile;
						int num4;
						switch (num2)
						{
						case 0:
						case 3:
							num = (short)1017577478;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_162;
						case 2:
							break;
						case 4:
						{
							num = (short)875378899;
							short num3 = num;
							num = (short)1611938003;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)852033537;
								if (num == 0)
								{
								}
								num = (short)321454080;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						case 5:
							if (this.theAFR.IsRunningOnPNA)
							{
								num = (short)1700790279;
								num2 = (int)((IntPtr)num);
								continue;
							}
							impedanceProfile.NameOfStd = "2nd 2X Thru";
							num = (short)1135869956;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
						{
							num = (short)2078867456;
							ImpedanceProfile[] array;
							if (num4 >= array.Length)
							{
								num = (short)322109448;
								num2 = (int)((IntPtr)num);
								continue;
							}
							impedanceProfile = array[num4];
							num = (short)1524891653;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							impedanceProfile.NameOfStd = "2nd Thru";
							num = (short)1317535746;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							ImpedanceProfile[] impedanceProfile_Thru;
							return impedanceProfile_Thru;
						}
						case 9:
							goto IL_1D3;
						default:
							goto IL_162;
						}
						impedanceProfile.NameOfFixture = fixtureNames_0;
						num4++;
						num = (short)465043456;
						num2 = (int)((IntPtr)num);
						continue;
						IL_162:
						if (this._stdSecond2XThru == null)
						{
							num = (short)1660616713;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							ImpedanceProfile[] impedanceProfile_Thru = base.GetImpedanceProfile_Thru(fixtureNames_0, this._stdSecond2XThru);
							ImpedanceProfile[] array = impedanceProfile_Thru;
							num4 = 0;
							num = (short)988413955;
							num2 = (int)((IntPtr)num);
						}
					}
					break;
				}
				}
			}
			IL_1D3:
			throw new Exception("Second Thru Standard is not measured yet.");
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0007FC04 File Offset: 0x0007DE04
		private ImpedanceProfile[] method_38()
		{
			short num = (short)505529527;
			short num2 = num;
			num = (short)822723767;
			switch (num2 == num)
			{
			default:
				num = (short)1954873345;
				if (num == 0)
				{
				}
				num = (short)1697316864;
				num = (short)1950351360;
				if (num == 0)
				{
				}
				return base.GetImpedanceProfile_Std_OpenOrShort(FixtureNames.FixtureB, this.GetStdBOpen(), this.GetStdBShort());
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0007FC80 File Offset: 0x0007DE80
		protected override void ApplyEnforcement()
		{
			short num = (short)538247168;
			switch (num)
			{
			}
			string text2;
			for (;;)
			{
				AdvancedTwoPortsThruCharacterization twoPortsCharacterization = UserSettings.Instance.Tweaks.TwoPortsCharacterization;
				num = (short)1911291905;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					FixtureDifferentialThruStandard stdFixturedDut;
					a0 a;
					Complex[][] complex_2;
					Complex[] s;
					Complex[] s2;
					Complex[] s3;
					Complex[] s4;
					Complex[] s5;
					Complex[] s6;
					Complex[] s7;
					Complex[] s8;
					Complex[] s9;
					Complex[] s10;
					Complex[] s11;
					Complex[] s12;
					Complex[] s13;
					Complex[] s14;
					Complex[] s15;
					Complex[] s16;
					switch (num2)
					{
					case 0:
					{
						if (!twoPortsCharacterization.RecallEnforcedFDut)
						{
							num = (short)344391704;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string loadedFilePath = this._stdFixturedDut.LoadedFilePath;
						text = "Fixture_Dut";
						num = (short)1277755398;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						if (!twoPortsCharacterization.IntegrityEnforcement)
						{
							num = (short)2026831893;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)327286788;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)119406600;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6E6;
					case 3:
						return;
					case 4:
						if (!twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)2129264659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B4;
					case 5:
						goto IL_71C;
					case 6:
					{
						string loadedFilePath;
						if (!string.IsNullOrEmpty(loadedFilePath))
						{
							num = (short)535167004;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					}
					case 7:
						if (!this.theAFR.UseStdFixturedDut)
						{
							num = (short)680919043;
							num2 = (int)((IntPtr)num);
							continue;
						}
						stdFixturedDut = this._stdFixturedDut;
						num = (short)1766391834;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						Complex[][] complex_;
						a.a(complex_, 4);
						num = (short)615055374;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_B96;
					case 10:
						goto IL_BAF;
					case 11:
						a.a(complex_2, 4);
						num = (short)1317863446;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)1768947739;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_71C;
					case 13:
						goto IL_BB9;
					case 14:
						goto IL_6E6;
					case 15:
						if (!twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)1956642817;
							if (num == 0)
							{
							}
							num = (short)2033713162;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B4;
					case 16:
						goto IL_52D;
					case 17:
						goto IL_212;
					case 18:
						a.b(complex_2, 4);
						num = (short)1205272593;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)16384015;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)649265163;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47D;
					case 21:
						return;
					case 22:
						goto IL_47D;
					case 23:
						if (twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)897253394;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_212;
					case 24:
						return;
					case 25:
						return;
					case 26:
					{
						if (stdFixturedDut == null)
						{
							goto IL_A1;
						}
						double[] freq = stdFixturedDut.Freq;
						s = stdFixturedDut.S11;
						s2 = stdFixturedDut.S12;
						s3 = stdFixturedDut.S13;
						s4 = stdFixturedDut.S14;
						s5 = stdFixturedDut.S21;
						s6 = stdFixturedDut.S22;
						s7 = stdFixturedDut.S23;
						s8 = stdFixturedDut.S24;
						s9 = stdFixturedDut.S31;
						s10 = stdFixturedDut.S32;
						s11 = stdFixturedDut.S33;
						s12 = stdFixturedDut.S34;
						s13 = stdFixturedDut.S41;
						s14 = stdFixturedDut.S42;
						s15 = stdFixturedDut.S43;
						s16 = stdFixturedDut.S44;
						Complex[][] complex_ = new List<Complex[]>
						{
							s,
							s2,
							s3,
							s4,
							s5,
							s6,
							s7,
							s8,
							s9,
							s10,
							s11,
							s12,
							s13,
							s14,
							s15,
							s16
						}.ToArray();
						num = (short)1712259074;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						Complex[][] complex_;
						a.b(complex_, 4);
						num = (short)589037573;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
					{
						string loadedFilePath;
						text = Path.GetFileNameWithoutExtension(loadedFilePath);
						num = (short)30146576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)1886584845;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)593100809;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_A1:
					num = (short)1181089817;
					num2 = (int)((IntPtr)num);
					continue;
					IL_47D:
					num = (short)1218262285;
					short num3 = num;
					num = (short)1376007437;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A1;
					default:
						num = (short)1032126464;
						if (num == 0)
						{
						}
						num = (short)934412311;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_212:
					SParameterDataSet sparameterDataSet = new SParameterDataSet();
					sparameterDataSet.a(this.theAFR.SystemZ0);
					sparameterDataSet.c(new DutPortsMapping(4));
					sparameterDataSet.a(base.Freqs, "MHz");
					Complex[] s17;
					sparameterDataSet.a(new c6("S11", s17), false);
					Complex[] s18;
					sparameterDataSet.a(new c6("S12", s18), false);
					Complex[] s19;
					sparameterDataSet.a(new c6("S13", s19), false);
					Complex[] s20;
					sparameterDataSet.a(new c6("S14", s20), false);
					Complex[] s21;
					sparameterDataSet.a(new c6("S21", s21), false);
					Complex[] s22;
					sparameterDataSet.a(new c6("S22", s22), false);
					Complex[] s23;
					sparameterDataSet.a(new c6("S23", s23), false);
					Complex[] s24;
					sparameterDataSet.a(new c6("S24", s24), false);
					Complex[] s25;
					sparameterDataSet.a(new c6("S31", s25), false);
					Complex[] s26;
					sparameterDataSet.a(new c6("S32", s26), false);
					Complex[] s27;
					sparameterDataSet.a(new c6("S33", s27), false);
					Complex[] s28;
					sparameterDataSet.a(new c6("S34", s28), false);
					Complex[] s29;
					sparameterDataSet.a(new c6("S41", s29), false);
					Complex[] s30;
					sparameterDataSet.a(new c6("S42", s30), false);
					Complex[] s31;
					sparameterDataSet.a(new c6("S43", s31), false);
					Complex[] s32;
					sparameterDataSet.a(new c6("S44", s32), false);
					sparameterDataSet.a();
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					bool needToClear = fixtureDifferentialThruStandard.NeedToClear;
					fixtureDifferentialThruStandard.NeedToClear = false;
					fixtureDifferentialThruStandard.Sdd11 = sparameterDataSet.a("Sdd11", false).p();
					fixtureDifferentialThruStandard.Sdd12 = sparameterDataSet.a("Sdd12", false).p();
					fixtureDifferentialThruStandard.Sdd21 = sparameterDataSet.a("Sdd21", false).p();
					fixtureDifferentialThruStandard.Sdd22 = sparameterDataSet.a("Sdd22", false).p();
					fixtureDifferentialThruStandard.Scc11 = sparameterDataSet.a("Scc11", false).p();
					fixtureDifferentialThruStandard.Scc12 = sparameterDataSet.a("Scc12", false).p();
					fixtureDifferentialThruStandard.Scc21 = sparameterDataSet.a("Scc21", false).p();
					fixtureDifferentialThruStandard.Scc22 = sparameterDataSet.a("Scc22", false).p();
					fixtureDifferentialThruStandard.NeedToClear = needToClear;
					num = (short)1682440199;
					num2 = (int)((IntPtr)num);
					continue;
					IL_52D:
					text = string.Format("{0}_Enforced_{1}.s4p", text, DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss"));
					text2 = Path.Combine(this.theAFR.GetLocalDataFolder(), text);
					SParameterDataSet sparameterDataSet2;
					base.SaveFixtureFiles_ts10(text2, sparameterDataSet2, FDYDataFormats.RI);
					num = (short)951844893;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5B4:
					List<Complex[]> list = new List<Complex[]>();
					fixtureDifferentialThruStandard = (this.Std2XThru as FixtureDifferentialThruStandard);
					s17 = fixtureDifferentialThruStandard.S11;
					s18 = fixtureDifferentialThruStandard.S12;
					s19 = fixtureDifferentialThruStandard.S13;
					s20 = fixtureDifferentialThruStandard.S14;
					s21 = fixtureDifferentialThruStandard.S21;
					s22 = fixtureDifferentialThruStandard.S22;
					s23 = fixtureDifferentialThruStandard.S23;
					s24 = fixtureDifferentialThruStandard.S24;
					s25 = fixtureDifferentialThruStandard.S31;
					s26 = fixtureDifferentialThruStandard.S32;
					s27 = fixtureDifferentialThruStandard.S33;
					s28 = fixtureDifferentialThruStandard.S34;
					s29 = fixtureDifferentialThruStandard.S41;
					s30 = fixtureDifferentialThruStandard.S42;
					s31 = fixtureDifferentialThruStandard.S43;
					s32 = fixtureDifferentialThruStandard.S44;
					list.Add(s17);
					list.Add(s18);
					list.Add(s19);
					list.Add(s20);
					list.Add(s21);
					list.Add(s22);
					list.Add(s23);
					list.Add(s24);
					list.Add(s25);
					list.Add(s26);
					list.Add(s27);
					list.Add(s28);
					list.Add(s29);
					list.Add(s30);
					list.Add(s31);
					list.Add(s32);
					complex_2 = list.ToArray();
					a = new a0();
					num = (short)304480276;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6E6:
					num = (short)487260172;
					num2 = (int)((IntPtr)num);
					continue;
					IL_71C:
					sparameterDataSet2 = new SParameterDataSet();
					sparameterDataSet2.a(this.theAFR.SystemZ0);
					sparameterDataSet2.c(new DutPortsMapping(4));
					sparameterDataSet2.a(base.Freqs, "MHz");
					sparameterDataSet2.a(new c6("S11", s), false);
					sparameterDataSet2.a(new c6("S12", s2), false);
					sparameterDataSet2.a(new c6("S13", s3), false);
					sparameterDataSet2.a(new c6("S14", s4), false);
					sparameterDataSet2.a(new c6("S21", s5), false);
					sparameterDataSet2.a(new c6("S22", s6), false);
					sparameterDataSet2.a(new c6("S23", s7), false);
					sparameterDataSet2.a(new c6("S24", s8), false);
					sparameterDataSet2.a(new c6("S31", s9), false);
					sparameterDataSet2.a(new c6("S32", s10), false);
					sparameterDataSet2.a(new c6("S33", s11), false);
					sparameterDataSet2.a(new c6("S34", s12), false);
					sparameterDataSet2.a(new c6("S41", s13), false);
					sparameterDataSet2.a(new c6("S42", s14), false);
					sparameterDataSet2.a(new c6("S43", s15), false);
					sparameterDataSet2.a(new c6("S44", s16), false);
					sparameterDataSet2.a();
					needToClear = stdFixturedDut.NeedToClear;
					stdFixturedDut.NeedToClear = false;
					stdFixturedDut.Sdd11 = sparameterDataSet2.a("Sdd11", false).p();
					stdFixturedDut.Sdd12 = sparameterDataSet2.a("Sdd12", false).p();
					stdFixturedDut.Sdd21 = sparameterDataSet2.a("Sdd21", false).p();
					stdFixturedDut.Sdd22 = sparameterDataSet2.a("Sdd22", false).p();
					stdFixturedDut.Scc11 = sparameterDataSet2.a("Scc11", false).p();
					stdFixturedDut.Scc12 = sparameterDataSet2.a("Scc12", false).p();
					stdFixturedDut.Scc21 = sparameterDataSet2.a("Scc21", false).p();
					stdFixturedDut.Scc22 = sparameterDataSet2.a("Scc22", false).p();
					stdFixturedDut.NeedToClear = needToClear;
					num = (short)201457664;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_B96:
			try
			{
				this.theAFR.thePna.RecallFile(text2);
			}
			catch
			{
			}
			return;
			IL_BAF:
			num = (short)1834876928;
			return;
			IL_BB9:
			this.theAFR.ImportFixtureDutFile(text2);
		}
	}
}
