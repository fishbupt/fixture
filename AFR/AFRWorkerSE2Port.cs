using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000066 RID: 102
	[ComVisible(false)]
	public class AFRWorkerSE2Port : AFRSingleEndedWorker
	{
		// Token: 0x060008A0 RID: 2208 RVA: 0x00002214 File Offset: 0x00000414
		public AFRWorkerSE2Port(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00089E44 File Offset: 0x00088044
		public override FixtureStandard StdSecond2XThru
		{
			get
			{
				short num = (short)588054529;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)641696007;
					short num3 = num;
					num = (short)1090158855;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_37;
					default:
						goto IL_37;
					}
					IL_13:
					num = (short)550043649;
					if (num == 0)
					{
					}
					num = (short)1212940288;
					num2 = (int)((IntPtr)num);
					continue;
					IL_37:
					num = (short)811008000;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_B7;
					default:
						if (this._stdSecond2XThru != null)
						{
							goto IL_C0;
						}
						num = (short)997982210;
						num2 = (int)((IntPtr)num);
						break;
					case 2:
						this._stdSecond2XThru = new FixtureSingleEndedThruStandard(FixtureNames.Thru, StandardTypes.Std2nd2xThru);
						goto IL_13;
					}
				}
				IL_B7:
				num = (short)453050368;
				IL_C0:
				return this._stdSecond2XThru;
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00089F18 File Offset: 0x00088118
		public override void LoadStdSecond2XThru(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)1172927762;
			short num2 = num;
			num = (short)1356821778;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)1409351680;
				break;
			}
			num = (short)829751296;
			if (num == 0)
			{
			}
			num = (short)101449729;
			if (num == 0)
			{
			}
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdSecond2XThru as FixtureSingleEndedThruStandard;
			if (base.LoadThruStandard(filePath, fixtureSingleEndedThruStandard, funcRemapPorts))
			{
				fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00089FB8 File Offset: 0x000881B8
		public override void MeasureStdSecond2XThru(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1070792704;
			num = (short)682114217;
			short num2 = num;
			num = (short)1295793321;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2089811969;
				if (num == 0)
				{
				}
				num = (short)158990336;
				if (num == 0)
				{
				}
				int int_ = pnaTestPorts[0];
				int int_2 = pnaTestPorts[1];
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.StdSecond2XThru as FixtureSingleEndedThruStandard;
				base.MeasureThruStandard(pnaSession_0, int_, int_2, fixtureSingleEndedThruStandard);
				fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0008A060 File Offset: 0x00088260
		protected FixtureSingleEndedReflectStandard GetStdBOpen()
		{
			short num = (short)534294679;
			short num2 = num;
			num = (short)1770762391;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_6D;
			case 1:
				break;
			default:
				num = (short)1056964608;
				break;
			}
			num = (short)1733951489;
			if (num == 0)
			{
			}
			num = (short)1288372224;
			if (num == 0)
			{
			}
			if (!this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdOpen))
			{
				return null;
			}
			IL_6D:
			return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdOpen) as FixtureSingleEndedReflectStandard;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0008A0EC File Offset: 0x000882EC
		public override void MeasureStdBOpen(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1150615552;
			num = (short)2058529779;
			short num2 = num;
			num = (short)511224819;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1020592129;
				if (num == 0)
				{
				}
				num = (short)1325727744;
				if (num == 0)
				{
				}
				int portNum = pnaTestPorts[0];
				FixtureSingleEndedReflectStandard stdBOpen = this.GetStdBOpen();
				base.MeasureReflectStandard(pnaSession_0, portNum, stdBOpen);
				stdBOpen.Length = base.CalcFixtureLengthUsingOpen(stdBOpen.Freq, stdBOpen.S11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0008A188 File Offset: 0x00088388
		protected FixtureSingleEndedReflectStandard GetStdBShort()
		{
			short num = (short)161477473;
			short num2 = num;
			num = (short)215085921;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_5C;
			case 1:
				break;
			default:
				num = (short)126943232;
				break;
			}
			num = (short)73334784;
			if (num == 0)
			{
			}
			if (!this.StdCollection.Contains(FixtureNames.FixtureB, StandardTypes.StdShort))
			{
				return null;
			}
			IL_5C:
			num = (short)1357447169;
			if (num == 0)
			{
			}
			return this.StdCollection.Find(FixtureNames.FixtureB, StandardTypes.StdShort) as FixtureSingleEndedReflectStandard;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0008A214 File Offset: 0x00088414
		public override void MeasureStdBShort(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)157286400;
			num = (short)1355212969;
			short num2 = num;
			num = (short)1145170089;
			switch (num2 == num)
			{
			default:
			{
				num = (short)279379969;
				if (num == 0)
				{
				}
				num = (short)1940586496;
				if (num == 0)
				{
				}
				int portNum = pnaTestPorts[0];
				FixtureSingleEndedReflectStandard stdBShort = this.GetStdBShort();
				base.MeasureReflectStandard(pnaSession_0, portNum, stdBShort);
				stdBShort.Length = base.CalcFixtureLengthUsingShort(stdBShort.Freq, stdBShort.S11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0008A2B0 File Offset: 0x000884B0
		protected override void Do_CalculateStandardsLength()
		{
			short num = (short)714801152;
			num = (short)1847027594;
			short num2 = num;
			num = (short)381904778;
			switch (num2 == num)
			{
			default:
				num = (short)379912193;
				if (num == 0)
				{
				}
				num = (short)1718550528;
				if (num == 0)
				{
				}
				base.CalculateStandardsLength_FixtureAFixtureB();
				return;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0008A320 File Offset: 0x00088520
		protected override void CalculateStandardsLength_FixturedDUT()
		{
			short num = (short)1038090240;
			switch (num)
			{
			}
			double num4;
			double num5;
			for (;;)
			{
				num = (short)227016704;
				double[] array = this.Std2XThru.Freq;
				Complex[] array2 = (this.Std2XThru as FixtureSingleEndedThruStandard).S11;
				Complex[] array3 = (this.StdFixturedDut as FixtureSingleEndedThruStandard).S11;
				Complex[] array4 = (this.Std2XThru as FixtureSingleEndedThruStandard).S22;
				Complex[] array5 = (this.StdFixturedDut as FixtureSingleEndedThruStandard).S22;
				Complex[] array6 = (this.Std2XThru as FixtureSingleEndedThruStandard).S21;
				Complex[] array7 = (this.StdFixturedDut as FixtureSingleEndedThruStandard).S21;
				num = (short)549912576;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)235119763;
						short num3 = num;
						num = (short)1737270419;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_DE;
						default:
							num = (short)1407385601;
							if (num == 0)
							{
							}
							num = (short)2121269248;
							if (num == 0)
							{
							}
							if (AFRWorker.NeedInterpolation(array, this.theAFR.IsBandLimitedDevice))
							{
								num = (short)1904934915;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_DE;
						}
						break;
					}
					case 1:
						goto IL_325;
					case 2:
						goto IL_DE;
					case 3:
						array = AFRWorker.Get_Interpolation_Freqs(array);
						array2 = c1.a(this.Std2XThru.Freq, array2, array);
						array3 = c1.a(this.Std2XThru.Freq, array3, array);
						array4 = c1.a(this.Std2XThru.Freq, array4, array);
						array5 = c1.a(this.Std2XThru.Freq, array5, array);
						array6 = c1.a(this.Std2XThru.Freq, array6, array);
						array7 = c1.a(this.Std2XThru.Freq, array7, array);
						num = (short)1332805634;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (num4 + num5 > base.Measured2XThruLength)
						{
							num = (short)2084831233;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_382;
					}
					break;
					IL_DE:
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
					num = (short)1619132420;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_325:
			double num6 = base.Measured2XThruLength * (num4 / (num4 + num5));
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num6;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = 0.0;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = base.Measured2XThruLength - num6;
			return;
			IL_382:
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].CalculatedFixturelength = num4;
			this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = base.Measured2XThruLength - num4 - num5;
			this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].CalculatedFixturelength = num5;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0008A6F8 File Offset: 0x000888F8
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x0008A774 File Offset: 0x00088974
		public Complex[] S11B
		{
			get
			{
				short num = (short)542310400;
				num = (short)1442423314;
				short num2 = num;
				num = (short)62628370;
				switch (num2 == num)
				{
				default:
					num = (short)1772421121;
					if (num == 0)
					{
					}
					num = (short)681639936;
					if (num == 0)
					{
					}
					return base.ExtractedFixturesData[FixtureNames.FixtureB].S11;
				}
			}
			protected set
			{
				short num = (short)291831808;
				num = (short)789585037;
				short num2 = num;
				num = (short)941038733;
				switch (num2 == num)
				{
				default:
					num = (short)2078474240;
					if (num == 0)
					{
					}
					num = (short)655491073;
					if (num == 0)
					{
					}
					base.ExtractedFixturesData[FixtureNames.FixtureB].S11 = value;
					return;
				}
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0008A7F0 File Offset: 0x000889F0
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x0008A86C File Offset: 0x00088A6C
		public Complex[] S12B
		{
			get
			{
				short num = (short)581107712;
				num = (short)1932470193;
				short num2 = num;
				num = (short)319956913;
				switch (num2 == num)
				{
				default:
					num = (short)926482433;
					if (num == 0)
					{
					}
					num = (short)1515782144;
					if (num == 0)
					{
					}
					return base.ExtractedFixturesData[FixtureNames.FixtureB].S12;
				}
			}
			protected set
			{
				short num = (short)39780352;
				num = (short)1549936822;
				short num2 = num;
				num = (short)773335222;
				switch (num2 == num)
				{
				default:
					num = (short)215023616;
					if (num == 0)
					{
					}
					num = (short)1459159041;
					if (num == 0)
					{
					}
					base.ExtractedFixturesData[FixtureNames.FixtureB].S12 = value;
					return;
				}
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0008A8E8 File Offset: 0x00088AE8
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x0008A964 File Offset: 0x00088B64
		public Complex[] S21B
		{
			get
			{
				short num = (short)820576256;
				num = (short)1053476168;
				short num2 = num;
				num = (short)1892664648;
				switch (num2 == num)
				{
				default:
					num = (short)23724033;
					if (num == 0)
					{
					}
					num = (short)703594496;
					if (num == 0)
					{
					}
					return base.ExtractedFixturesData[FixtureNames.FixtureB].S21;
				}
			}
			protected set
			{
				short num = (short)1237778432;
				num = (short)1880097408;
				short num2 = num;
				num = (short)115409536;
				switch (num2 == num)
				{
				default:
					num = (short)1961951233;
					if (num == 0)
					{
					}
					num = (short)26476544;
					if (num == 0)
					{
					}
					base.ExtractedFixturesData[FixtureNames.FixtureB].S21 = value;
					return;
				}
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0008A9E0 File Offset: 0x00088BE0
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x0008AA5C File Offset: 0x00088C5C
		public Complex[] S22B
		{
			get
			{
				short num = (short)1870397440;
				num = (short)302472224;
				short num2 = num;
				num = (short)2095995936;
				switch (num2 == num)
				{
				default:
					num = (short)623443969;
					if (num == 0)
					{
					}
					num = (short)1041170432;
					if (num == 0)
					{
					}
					return base.ExtractedFixturesData[FixtureNames.FixtureB].S22;
				}
			}
			protected set
			{
				short num = (short)116850688;
				num = (short)1406009345;
				if (num == 0)
				{
				}
				num = (short)47261833;
				short num2 = num;
				num = (short)1856186505;
				switch (num2 == num)
				{
				default:
					num = (short)181403648;
					if (num == 0)
					{
					}
					base.ExtractedFixturesData[FixtureNames.FixtureB].S22 = value;
					return;
				}
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0008AAD8 File Offset: 0x00088CD8
		public override CharacterizationMethod GetCharacterizationMethod()
		{
			short num = (short)64618520;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (base.IsStdAShortUsed)
					{
						num = (short)1790771233;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 1:
					num = (short)1267793947;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return CharacterizationMethod.FixAB_OneThruEquIL;
				case 3:
					if (!base.IsStd2XThruUsed)
					{
						num = (short)797900801;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 4:
					num = (short)717225984;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)1811283985;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					num = (short)176095240;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)637468697;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (base.IsStdSecond2XThruUsed)
					{
						num = (short)2048655374;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_388;
				case 9:
					if (!base.IsStdAOpenUsed)
					{
						num = (short)1505689604;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6C;
				case 10:
					num = (short)441188378;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (base.IsStd2XThruUsed)
					{
						num = (short)2002124806;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_388;
				case 12:
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)367132674;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B0;
				case 13:
					num = (short)1783758877;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					num = (short)1116602383;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)993722396;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_TwoThruPrpIL;
				case 16:
					if (!base.IsStdBShortUsed)
					{
						num = (short)767164453;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 17:
					if (!base.IsStdSecond2XThruUsed)
					{
						num = (short)1867513863;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E4;
				case 18:
					num = (short)1794179092;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					num = (short)134152204;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					if (Math.Abs(this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures) <= 5E-324)
					{
						num = (short)1230897174;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_OneThruPrpIL;
				case 21:
					num = (short)138346527;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					return CharacterizationMethod.FixAB_OneThruEquIL;
				case 23:
					if (Math.Abs(this.theAFR.EditedFixtureALength - this.theAFR.EditedFixtureBLength) <= 5E-324)
					{
						num = (short)1458503698;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_OneThruPrpIL;
				case 24:
					goto IL_1C6;
				case 25:
					num = (short)1780416513;
					if (num == 0)
					{
					}
					if (!this.theAFR.CorrectLength)
					{
						num = (short)458031123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B0;
				case 26:
					if (base.IsStdBShortUsed)
					{
						num = (short)1752301600;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E2;
				case 27:
					if (!base.IsStdSecond2XThruUsed)
					{
						num = (short)1076494349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 28:
					return CharacterizationMethod.FixAB_TwoThruEquIL;
				case 29:
					if (!base.IsStdAOpenUsed)
					{
						num = (short)1877999637;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 30:
					if (!base.IsStdBOpenUsed)
					{
						num = (short)690880522;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.FixAB_RxAB;
				case 31:
				{
					if (!base.IsStdAShortUsed)
					{
						goto IL_E2;
					}
					num = (short)1760072563;
					short num3 = num;
					num = (short)1245418355;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return CharacterizationMethod.FixAB_OneThruEquIL;
					default:
						num = (short)435224576;
						if (num == 0)
						{
						}
						num = (short)777650212;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 32:
					return CharacterizationMethod.FixAB_RxAB;
				case 33:
					goto IL_6C;
				case 34:
					if (!base.IsStdBOpenUsed)
					{
						num = (short)983367715;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return CharacterizationMethod.Unknown;
				case 35:
					num = (short)377356288;
					num = (short)88014864;
					num2 = (int)((IntPtr)num);
					continue;
				case 36:
					break;
				case 37:
					return CharacterizationMethod.FixAB_RxA;
				default:
					goto IL_1C6;
				}
				num = (short)2113667102;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6C:
				num = (short)362414114;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E2:
				num = (short)203292681;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1B0:
				num = (short)1997209623;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1C6:
				if (base.IsStd2XThruUsed)
				{
					num = (short)1751580677;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_1E4:
				num = (short)1203372043;
				num2 = (int)((IntPtr)num);
				continue;
				IL_388:
				num = (short)527433731;
				num2 = (int)((IntPtr)num);
			}
			return CharacterizationMethod.FixAB_OneThruEquIL;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0008B028 File Offset: 0x00089228
		protected override void Characterize_OneThru_EqualIL()
		{
			short num = (short)659161088;
			num = (short)1265518213;
			short num2 = num;
			num = (short)1335314053;
			switch (num2 == num)
			{
			default:
			{
				num = (short)755892225;
				if (num == 0)
				{
				}
				num = (short)765591552;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				this.S11B = list[4];
				this.S12B = list[5];
				this.S21B = list[6];
				this.S22B = list[7];
				return;
			}
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0008B180 File Offset: 0x00089380
		protected override void Characterize_OneThru_EqualIL_RecalcAfterPortZTransformed()
		{
			short num = (short)150274048;
			num = (short)355729409;
			if (num == 0)
			{
			}
			num = (short)422770483;
			short num2 = num;
			num = (short)1581119283;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1941766144;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				characterizeUsingThruArgs.KnownS11AS22B = true;
				characterizeUsingThruArgs.S11A = base.S11A;
				characterizeUsingThruArgs.S22B = this.S22B;
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				this.S11B = list[4];
				this.S12B = list[5];
				this.S21B = list[6];
				this.S22B = list[7];
				return;
			}
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0008B2E4 File Offset: 0x000894E4
		protected override void Characterize_TwoThrus_EqualIL()
		{
			short num = (short)555941888;
			num = (short)691339265;
			if (num == 0)
			{
			}
			num = (short)2055966840;
			short num2 = num;
			num = (short)1653903480;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1784217600;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				double editedFixtureALength = this.theAFR.EditedFixtureALength;
				double num3 = this.theAFR.method_17(FixtureNames.FixtureA);
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
				characterizeUsingThruArgs.FixALen = editedFixtureALength;
				characterizeUsingThruArgs.FixBLen = editedFixtureALength;
				characterizeUsingThruArgs.FixAGate = num3;
				characterizeUsingThruArgs.FixBGate = num3;
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
				double num4 = this.theAFR.method_17(FixtureNames.FixtureB);
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
				characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs2.ThruData = new List<Complex[]>
				{
					this._stdSecond2XThru.S11,
					this._stdSecond2XThru.S12,
					this._stdSecond2XThru.S21,
					this._stdSecond2XThru.S22
				};
				characterizeUsingThruArgs2.ThruLen = base.MeasuredSecond2XThruLength;
				characterizeUsingThruArgs2.FixALen = editedFixtureBLength;
				characterizeUsingThruArgs2.FixBLen = editedFixtureBLength;
				characterizeUsingThruArgs2.FixAGate = num4;
				characterizeUsingThruArgs2.FixBGate = num4;
				List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
				this.S11B = list2[4];
				this.S12B = list2[5];
				this.S21B = list2[6];
				this.S22B = list2[7];
				return;
			}
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0008B538 File Offset: 0x00089738
		protected override void Characterize_OneThru_ProportionalIL()
		{
			short num = (short)462946304;
			num = (short)1066413000;
			short num2 = num;
			num = (short)35007432;
			switch (num2 == num)
			{
			default:
			{
				num = (short)852688897;
				if (num == 0)
				{
				}
				num = (short)2051735552;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.ThruData = new List<Complex[]>
				{
					this._std2XThru.S11,
					this._std2XThru.S12,
					this._std2XThru.S21,
					this._std2XThru.S22
				};
				List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				this.S11B = list[4];
				this.S12B = list[5];
				this.S21B = list[6];
				this.S22B = list[7];
				return;
			}
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0008B690 File Offset: 0x00089890
		protected override void Characterize_TwoThrus_ProportionalIL()
		{
			short num = (short)1927198351;
			short num2 = num;
			num = (short)1740617359;
			switch (num2 == num)
			{
			default:
				num = (short)660799488;
				break;
			case true:
				break;
			}
			num = (short)1782185985;
			if (num == 0)
			{
			}
			num = (short)185073664;
			if (num == 0)
			{
			}
			base.Freqs = this._std2XThru.Freq;
			double editedFixtureALength = this.theAFR.EditedFixtureALength;
			double num3 = this.theAFR.method_17(FixtureNames.FixtureA);
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				this._std2XThru.S11,
				this._std2XThru.S12,
				this._std2XThru.S21,
				this._std2XThru.S22
			};
			characterizeUsingThruArgs.ThruLen = base.Measured2XThruLength;
			characterizeUsingThruArgs.FixALen = editedFixtureALength;
			characterizeUsingThruArgs.FixBLen = editedFixtureALength;
			characterizeUsingThruArgs.FixAGate = num3;
			characterizeUsingThruArgs.FixBGate = num3;
			List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
			base.S11A = list[0];
			base.S12A = list[1];
			base.S21A = list[2];
			base.S22A = list[3];
			double editedFixtureBLength = this.theAFR.EditedFixtureBLength;
			double num4 = this.theAFR.method_17(FixtureNames.FixtureB);
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				this._stdSecond2XThru.S11,
				this._stdSecond2XThru.S12,
				this._stdSecond2XThru.S21,
				this._stdSecond2XThru.S22
			};
			characterizeUsingThruArgs2.ThruLen = base.MeasuredSecond2XThruLength;
			characterizeUsingThruArgs2.FixALen = editedFixtureBLength;
			characterizeUsingThruArgs2.FixBLen = editedFixtureBLength;
			characterizeUsingThruArgs2.FixAGate = num4;
			characterizeUsingThruArgs2.FixBGate = num4;
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
			this.S11B = list2[4];
			this.S12B = list2[5];
			this.S21B = list2[6];
			this.S22B = list2[7];
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0008B8E4 File Offset: 0x00089AE4
		protected override void Characterize_ReflectsA_ReflectsB()
		{
			short num = (short)903713350;
			short num2 = num;
			num = (short)1590268486;
			switch (num2 == num)
			{
			default:
				num = (short)1263730688;
				break;
			case true:
				break;
			}
			num = (short)120455168;
			if (num == 0)
			{
			}
			num = (short)2080112641;
			if (num == 0)
			{
			}
			this.Characterize_ReflectsA();
			FixtureSingleEndedReflectStandard stdBOpen = this.GetStdBOpen();
			FixtureSingleEndedReflectStandard stdBShort = this.GetStdBShort();
			List<Complex[]> list = base.Characterize_Reflects(FixtureNames.FixtureB, stdBOpen, stdBShort);
			this.S11B = list[3];
			this.S12B = list[2];
			this.S21B = list[1];
			this.S22B = list[0];
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0008B9A0 File Offset: 0x00089BA0
		protected override void Characterize_ReflectsA_BequalsA()
		{
			short num = (short)1635146221;
			short num2 = num;
			num = (short)2906605;
			switch (num2 == num)
			{
			default:
				num = (short)1202061312;
				break;
			case true:
				break;
			}
			num = (short)1377632256;
			if (num == 0)
			{
			}
			num = (short)1345847297;
			if (num == 0)
			{
			}
			this.Characterize_ReflectsA();
			this.S11B = co.a<Complex>(base.S22A);
			this.S12B = co.a<Complex>(base.S21A);
			this.S21B = co.a<Complex>(base.S12A);
			this.S22B = co.a<Complex>(base.S11A);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0008BA54 File Offset: 0x00089C54
		protected override void Characterize_ReplaceS11AS22B()
		{
			short num = (short)12058624;
			switch (num)
			{
			default:
			{
				num = (short)266272776;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureSingleEndedThruStandard stdFixturedDut;
					Tuple<Complex[], Complex[]> tuple;
					switch (num2)
					{
					case 0:
						goto IL_2D9;
					case 1:
						return;
					case 2:
						if (!this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1754005511;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 3:
						goto IL_2EF;
					case 4:
					{
						if (stdFixturedDut == null)
						{
							num = (short)1358299137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] freq = stdFixturedDut.Freq;
						Complex[] s = stdFixturedDut.S11;
						Complex[] s2 = stdFixturedDut.S12;
						Complex[] s3 = stdFixturedDut.S21;
						Complex[] s4 = stdFixturedDut.S22;
						double fixAGate = this.theAFR.method_17(FixtureNames.FixtureA);
						double fixBGate = this.theAFR.method_17(FixtureNames.FixtureB);
						CharacterizeUsingThruArgs characterizeUsingThruArgs = new CharacterizeUsingThruArgs();
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						tuple = AFRWorker.Characterize_S11AS22B(freq, s, s2, s3, s4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
						ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, tuple.Item1, base.S21A, this.theAFR.SystemZ0);
						ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, tuple.Item2, this.S12B, this.theAFR.SystemZ0);
						num = (short)699531264;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						ImpedanceProfile impedanceProfile;
						AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSe0, impedanceProfile.YData.Last<double>(), base.S11A, base.S12A, base.S21A, base.S22A);
						ImpedanceProfile impedanceProfile2;
						AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSe0, impedanceProfile2.YData.Last<double>(), this.S11B, this.S12B, this.S21B, this.S22B);
						num = (short)2039742467;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
					{
						ImpedanceProfile impedanceProfile;
						AFRWorker.PortZ2Transform(impedanceProfile.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSe0, base.S11A, base.S12A, base.S21A, base.S22A);
						ImpedanceProfile impedanceProfile2;
						AFRWorker.PortZ1Transform(impedanceProfile2.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSe0, this.S11B, this.S12B, this.S21B, this.S22B);
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureA].ZSeDUT = impedanceProfile.YData.Last<double>();
						this.theAFR.CalculatedFixtureChars[FixtureNames.FixtureB].ZSeDUT = impedanceProfile2.YData.Last<double>();
						num = (short)1309671433;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_3C8;
					}
					if (!this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)713097222;
						num2 = (int)((IntPtr)num);
						continue;
					}
					stdFixturedDut = this._stdFixturedDut;
					num = (short)1643249668;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2EF:
					base.S11A = tuple.Item1;
					this.S22B = tuple.Item2;
					num = (short)600393745;
					short num3 = num;
					num = (short)178538513;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_2D9:
						num = (short)120389632;
						if (this.theAFR.IsBandLimitedDevice)
						{
							goto IL_2EF;
						}
						num = (short)923009029;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)205783040;
						if (num == 0)
						{
						}
						num = (short)94502914;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				return;
				IL_3C8:
				num = (short)976224257;
				if (num == 0)
				{
				}
				return;
			}
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0008BE3C File Offset: 0x0008A03C
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
		{
			short num = (short)1644494850;
			int num2 = (int)((IntPtr)num);
			ImpedanceProfile impedanceProfile;
			ImpedanceProfile impedanceProfile2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 5:
					goto IL_294;
				case 1:
				case 3:
				case 11:
				case 12:
					goto IL_2BC;
				case 2:
					goto IL_21D;
				case 4:
					impedanceProfile = null;
					num = (short)389480448;
					num = (short)170786825;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)1917321233;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1265389348;
					short num3 = num;
					num = (short)1502039844;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)333316096;
						if (num == 0)
						{
						}
						num = (short)676724750;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 7:
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)1015021583;
						num2 = (int)((IntPtr)num);
						continue;
					}
					impedanceProfile2 = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureA);
					num = (short)1082589184;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					impedanceProfile = this.GetImpedanceProfile_Second2XThru(FixtureNames.FixtureB);
					num = (short)1018494988;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (this.theAFR.Use_A_ReflectsOnly_B_isIdentical_with_A)
					{
						num = (short)2036727821;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1886322694;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					if (fixName == FixtureNames.FixtureB)
					{
						num = (short)958857220;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_29F;
				case 13:
					break;
				case 14:
					if (base.IsStdSecond2XThruUsed)
					{
						num = (short)113377288;
						num2 = (int)((IntPtr)num);
						continue;
					}
					impedanceProfile = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureB);
					num = (short)856948747;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					impedanceProfile2 = base.GetImpedanceProfile_StdA_OpenOrShort();
					num = (short)1653342213;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					num = (short)1885208577;
					if (num == 0)
					{
					}
					impedanceProfile2 = null;
					num = (short)575275015;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					impedanceProfile = this.GetImpedanceProfile_BOpen_or_BShort();
					num = (short)858783745;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_21D;
				}
				impedanceProfile = base.GetImpedanceProfile_StdA_OpenOrShort();
				num = (short)1254883331;
				num2 = (int)((IntPtr)num);
				continue;
				IL_21D:
				if (fixName == FixtureNames.FixtureA)
				{
					num = (short)1219821584;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)236388362;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_294:
			return new ImpedanceProfile[]
			{
				impedanceProfile2
			};
			IL_29F:
			throw new Exception("Cannot get impedance profile of " + fixName.ToString());
			IL_2BC:
			return new ImpedanceProfile[]
			{
				impedanceProfile
			};
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0008C110 File Offset: 0x0008A310
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
		{
			ImpedanceProfile impedanceProfile_FixDut = base.GetImpedanceProfile_FixDut(fixName);
			if (impedanceProfile_FixDut != null)
			{
				short num;
				for (;;)
				{
					num = (short)746782721;
					if (num != 0)
					{
					}
					num = (short)598407103;
					short num2 = num;
					num = (short)1780217791;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						goto IL_5C;
					}
					break;
				}
				num = (short)1928265728;
				IL_5C:
				num = (short)1987248128;
				if (num == 0)
				{
				}
				return new ImpedanceProfile[]
				{
					impedanceProfile_FixDut
				};
			}
			return null;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0008C198 File Offset: 0x0008A398
		public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
		{
			short num = (short)990314498;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)813579802;
				short num3 = num;
				num = (short)1204239898;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_2D;
				default:
					goto IL_2D;
				}
				IL_13:
				if (fixName == FixtureNames.FixtureB)
				{
					num = (short)1701249027;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_ED;
				IL_2D:
				num = (short)1900019712;
				num = (short)760152064;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_13;
				case 1:
					goto IL_BA;
				default:
					if (fixName == FixtureNames.FixtureA)
					{
						num = (short)834011137;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1459421184;
						num2 = (int)((IntPtr)num);
					}
					break;
				case 3:
					goto IL_DA;
				}
			}
			IL_BA:
			ImpedanceProfile impedanceProfile_Fixture_Extracted = base.GetImpedanceProfile_Fixture_Extracted(FixtureNames.FixtureA, base.GetTemporaryFilePathOf(FixtureNames.FixtureA, ""), theFarEnd);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Fixture_Extracted
			};
			IL_DA:
			num = (short)383975425;
			if (num != 0)
			{
			}
			ImpedanceProfile impedanceProfile_Fixture_Extracted2 = base.GetImpedanceProfile_Fixture_Extracted(FixtureNames.FixtureB, base.GetTemporaryFilePathOf(FixtureNames.FixtureB, ""), theFarEnd);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Fixture_Extracted2
			};
			IL_ED:
			throw new Exception("Cannot get impedance profile of extracted fixture " + fixName.ToString());
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0008C2D0 File Offset: 0x0008A4D0
		protected ImpedanceProfile GetImpedanceProfile_Second2XThru(FixtureNames fixName)
		{
			ImpedanceProfile impedanceProfile_Thru;
			for (;;)
			{
				IL_00:
				short num = (short)860225540;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						goto IL_139;
					case 1:
						goto IL_12E;
					case 3:
						if (this.theAFR.IsRunningOnPNA)
						{
							num = (short)754712581;
							num2 = (int)((IntPtr)num);
							continue;
						}
						impedanceProfile_Thru.NameOfStd = "2nd 2X Thru";
						num = (short)1529937922;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						impedanceProfile_Thru.NameOfStd = "2nd Thru";
						num = (short)2087452672;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1165033473;
					if (num == 0)
					{
					}
					if (this._stdSecond2XThru == null)
					{
						num = (short)295384824;
						short num3 = num;
						num = (short)1919891192;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1461518336;
							if (num == 0)
							{
							}
							num = (short)278265856;
							num = (short)958595073;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						impedanceProfile_Thru = base.GetImpedanceProfile_Thru(this._stdSecond2XThru, fixName);
						num = (short)1556807683;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			IL_12E:
			throw new Exception("Second Thru Standard is not measured yet.");
			IL_139:
			impedanceProfile_Thru.NameOfFixture = fixName;
			return impedanceProfile_Thru;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0008C420 File Offset: 0x0008A620
		protected ImpedanceProfile GetImpedanceProfile_BOpen_or_BShort()
		{
			short num = (short)1869611009;
			if (num == 0)
			{
			}
			num = (short)2113339392;
			num = (short)1784301530;
			short num2 = num;
			num = (short)497502170;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2003369984;
				if (num == 0)
				{
				}
				FixtureSingleEndedReflectStandard stdBOpen = this.GetStdBOpen();
				FixtureSingleEndedReflectStandard stdBShort = this.GetStdBShort();
				return base.GetImpedanceProfile_Std_OpenOrShort(FixtureNames.FixtureB, stdBOpen, stdBShort);
			}
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0008C4A0 File Offset: 0x0008A6A0
		protected override void ApplyEnforcement()
		{
			short num = (short)254017536;
			switch (num)
			{
			}
			string text2;
			for (;;)
			{
				AdvancedTwoPortsThruCharacterization twoPortsCharacterization = UserSettings.Instance.Tweaks.TwoPortsCharacterization;
				num = (short)209190916;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					SParameterDataSet sparameterDataSet;
					string text;
					a0 a;
					Complex[][] complex_;
					Complex[][] complex_2;
					switch (num2)
					{
					case 0:
						if (twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)324075526;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12E;
					case 1:
						goto IL_117;
					case 2:
						if (!twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)1335754779;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EF;
					case 3:
						return;
					case 4:
						if (!twoPortsCharacterization.IntegrityEnforcement)
						{
							num = (short)1976959004;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)126418944;
						num = (short)145555458;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						if (!twoPortsCharacterization.RecallEnforcedFDut)
						{
							num = (short)1297022984;
							num2 = (int)((IntPtr)num);
							continue;
						}
						sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.a(this.theAFR.SystemZ0);
						double[] freq;
						sparameterDataSet.a(freq, "MHz");
						Complex[] s;
						sparameterDataSet.a(new c6("S11", s), false);
						Complex[] s2;
						sparameterDataSet.a(new c6("S12", s2), false);
						Complex[] s3;
						sparameterDataSet.a(new c6("S21", s3), false);
						Complex[] s4;
						sparameterDataSet.a(new c6("S22", s4), false);
						string loadedFilePath = this._stdFixturedDut.LoadedFilePath;
						text = "Fixture_Dut";
						num = (short)1915420697;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						a.a(complex_, 2);
						num = (short)2085748758;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_390;
					case 8:
						return;
					case 9:
						a.b(complex_2, 2);
						num = (short)2074935297;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						if (!base.IsStdFixturedDutUsed)
						{
							num = (short)1311113219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1807351942;
						short num3 = num;
						num = (short)1294205062;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_390;
						default:
						{
							num = (short)1352663040;
							if (num == 0)
							{
							}
							FixtureSingleEndedThruStandard stdFixturedDut = this._stdFixturedDut;
							num = (short)1521352725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 11:
						if (twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)2024865799;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_32;
					case 12:
						if (twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)1192099866;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B8;
					case 13:
						goto IL_2B8;
					case 14:
						goto IL_A1;
					case 15:
					{
						string loadedFilePath;
						text = Path.GetFileNameWithoutExtension(loadedFilePath);
						num = (short)546701326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_5CE;
					case 17:
						return;
					case 18:
						goto IL_5DD;
					case 19:
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)425721872;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1657995282;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (!twoPortsCharacterization.ReciprocityEnforcement)
						{
							num = (short)1312489489;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EF;
					case 21:
					{
						FixtureSingleEndedThruStandard stdFixturedDut;
						if (stdFixturedDut == null)
						{
							num = (short)1952710680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<Complex[]> list = new List<Complex[]>();
						double[] freq = stdFixturedDut.Freq;
						Complex[] s = stdFixturedDut.S11;
						Complex[] s2 = stdFixturedDut.S12;
						Complex[] s3 = stdFixturedDut.S21;
						Complex[] s4 = stdFixturedDut.S22;
						list.Add(s);
						list.Add(s2);
						list.Add(s3);
						list.Add(s4);
						complex_ = list.ToArray();
						num = (short)161021952;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						goto IL_12E;
					case 23:
						if (twoPortsCharacterization.PassivityEnforcement)
						{
							num = (short)802160649;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_117;
					case 24:
						return;
					case 25:
					{
						string loadedFilePath;
						if (!string.IsNullOrEmpty(loadedFilePath))
						{
							num = (short)1386938383;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A1;
					}
					case 26:
						a.a(complex_2, 2);
						num = (short)505020429;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						num = (short)992083988;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						return;
					case 29:
						num = (short)124780545;
						if (num == 0)
						{
							goto IL_32;
						}
						goto IL_32;
					}
					break;
					IL_32:
					num = (short)178126853;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A1:
					text = string.Format("{0}_Enforced_{1}.s2p", text, DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss"));
					text2 = Path.Combine(this.theAFR.GetLocalDataFolder(), text);
					base.SaveFixtureFiles_ts10(text2, sparameterDataSet, FDYDataFormats.RI);
					num = (short)662896659;
					num2 = (int)((IntPtr)num);
					continue;
					IL_117:
					num = (short)1477115914;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12E:
					num = (short)559349771;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1EF:
					List<Complex[]> list2 = new List<Complex[]>();
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.Std2XThru as FixtureSingleEndedThruStandard;
					Complex[] s5 = fixtureSingleEndedThruStandard.S11;
					Complex[] s6 = fixtureSingleEndedThruStandard.S12;
					Complex[] s7 = fixtureSingleEndedThruStandard.S21;
					Complex[] s8 = fixtureSingleEndedThruStandard.S22;
					list2.Add(s5);
					list2.Add(s6);
					list2.Add(s7);
					list2.Add(s8);
					complex_2 = list2.ToArray();
					a = new a0();
					num = (short)1851654156;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B8:
					num = (short)1698496535;
					num2 = (int)((IntPtr)num);
					continue;
					IL_390:
					a.b(complex_, 2);
					num = (short)1535049757;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_5CE:
			this.theAFR.ImportFixtureDutFile(text2);
			return;
			IL_5DD:
			try
			{
				this.theAFR.thePna.RecallFile(text2);
			}
			catch
			{
			}
		}
	}
}
