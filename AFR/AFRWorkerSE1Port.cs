using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000065 RID: 101
	[ComVisible(false)]
	public class AFRWorkerSE1Port : AFRSingleEndedWorker
	{
		// Token: 0x06000894 RID: 2196 RVA: 0x00002214 File Offset: 0x00000414
		public AFRWorkerSE1Port(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0008938C File Offset: 0x0008758C
		public override FixtureStandard StdFixturedDut
		{
			get
			{
				short num = (short)1040842753;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1575017118;
					short num3 = num;
					num = (short)937089694;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_26;
					default:
						goto IL_26;
					}
					IL_13:
					num = (short)1058013184;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26:
					num = (short)1175715840;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_BA;
					default:
						num = (short)1296629761;
						if (num == 0)
						{
						}
						if (this._stdOnePortFixutreDut != null)
						{
							goto IL_C3;
						}
						num = (short)979566594;
						num2 = (int)((IntPtr)num);
						break;
					case 2:
						this._stdOnePortFixutreDut = new FixtureSingleEndedReflectStandard(FixtureNames.FixtureA, StandardTypes.StdOpen);
						goto IL_13;
					}
				}
				IL_BA:
				num = (short)1807417344;
				IL_C3:
				return this._stdOnePortFixutreDut;
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00089464 File Offset: 0x00087664
		public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			short num = (short)39023926;
			short num2 = num;
			num = (short)1955362102;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)137756672;
				break;
			}
			num = (short)236191745;
			if (num == 0)
			{
			}
			num = (short)161480704;
			if (num == 0)
			{
			}
			FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = this.StdFixturedDut as FixtureSingleEndedReflectStandard;
			if (base.LoadReflectStandard(filePath, fixtureSingleEndedReflectStandard, funcRemapPorts))
			{
				fixtureSingleEndedReflectStandard.Length = base.CalcLengthUsingReflect(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00089504 File Offset: 0x00087704
		public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1375076352;
			num = (short)766049203;
			short num2 = num;
			num = (short)217447347;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2119303168;
				if (num == 0)
				{
				}
				num = (short)321585153;
				if (num == 0)
				{
				}
				FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard = this.StdFixturedDut as FixtureSingleEndedReflectStandard;
				int portNum = pnaTestPorts[0];
				base.MeasureReflectStandard(pnaSession_0, portNum, fixtureSingleEndedReflectStandard);
				fixtureSingleEndedReflectStandard.Length = base.CalcFixtureLengthUsingOpen(fixtureSingleEndedReflectStandard.Freq, fixtureSingleEndedReflectStandard.S11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000895A4 File Offset: 0x000877A4
		protected override void Do_CalculateStandardsLength()
		{
			short num = (short)981532672;
			num = (short)923361662;
			short num2 = num;
			num = (short)1117610366;
			switch (num2 == num)
			{
			default:
				num = (short)1300430848;
				if (num == 0)
				{
				}
				num = (short)132644865;
				if (num == 0)
				{
				}
				base.CalculateStandardsLength_FixtureA();
				return;
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00089614 File Offset: 0x00087814
		public override CharacterizationMethod GetCharacterizationMethod()
		{
			short num = (short)596049920;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)967573504;
					break;
				case 1:
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)1457651714;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_80;
				case 2:
					return CharacterizationMethod.FixA_OneThruEquIL;
				case 3:
					num = (short)2088828929;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsStd2XThruUsed)
				{
					return CharacterizationMethod.FixA_RxA;
				}
				num = (short)504823811;
				num2 = (int)((IntPtr)num);
			}
			IL_80:
			num = (short)1137314623;
			short num3 = num;
			num = (short)374344511;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return CharacterizationMethod.FixA_RxA;
			default:
				num = (short)1400832001;
				if (num == 0)
				{
				}
				num = (short)1822228480;
				if (num == 0)
				{
				}
				return CharacterizationMethod.FixA_OneThruPrpIL;
			}
			return CharacterizationMethod.FixA_OneThruEquIL;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000896FC File Offset: 0x000878FC
		protected override void Characterize_OneThru_EqualIL()
		{
			short num = (short)2064646144;
			num = (short)937866760;
			short num2 = num;
			num = (short)872199688;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1261961216;
				if (num == 0)
				{
				}
				num = (short)517144577;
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
				List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				return;
			}
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0008980C File Offset: 0x00087A0C
		protected override void Characterize_OneThru_ProportionalIL()
		{
			short num = (short)495714304;
			num = (short)141411021;
			short num2 = num;
			num = (short)864076493;
			switch (num2 == num)
			{
			default:
			{
				num = (short)184156161;
				if (num == 0)
				{
				}
				num = (short)1710882816;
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
				List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
				base.S11A = list[0];
				base.S12A = list[1];
				base.S21A = list[2];
				base.S22A = list[3];
				return;
			}
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0008991C File Offset: 0x00087B1C
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
		{
			short num = (short)1825701888;
			int num2 = (int)((IntPtr)num);
			ImpedanceProfile impedanceProfile;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_B6;
				case 1:
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)2114060290;
						num2 = (int)((IntPtr)num);
						continue;
					}
					impedanceProfile = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureA);
					num = (short)38535173;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					break;
				case 3:
				case 5:
				{
					num = (short)622692207;
					short num3 = num;
					num = (short)1882818415;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4C;
					case 1:
						goto IL_F5;
					}
					goto Block_1;
				}
				case 4:
					impedanceProfile = null;
					num = (short)1385365505;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_B6;
				}
				IL_4C:
				impedanceProfile = base.GetImpedanceProfile_StdA_OpenOrShort();
				num = (short)1962672131;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B6:
				if (fixName != FixtureNames.FixtureA)
				{
					goto IL_EA;
				}
				num = (short)1456078852;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)662831104;
			goto IL_F5;
			IL_EA:
			return null;
			IL_F5:
			num = (short)1440350209;
			if (num == 0)
			{
			}
			num = (short)1932066816;
			if (num == 0)
			{
			}
			return new ImpedanceProfile[]
			{
				impedanceProfile
			};
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00089A4C File Offset: 0x00087C4C
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
		{
			short num = (short)1083811565;
			short num2 = num;
			num = (short)299738861;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_69;
			case 1:
				break;
			default:
				num = (short)384172032;
				break;
			}
			num = (short)845545473;
			if (num == 0)
			{
			}
			num = (short)714211328;
			if (num == 0)
			{
			}
			ImpedanceProfile impedanceProfile_FixDut = base.GetImpedanceProfile_FixDut(fixName);
			if (impedanceProfile_FixDut == null)
			{
				return null;
			}
			IL_69:
			return new ImpedanceProfile[]
			{
				impedanceProfile_FixDut
			};
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00089ACC File Offset: 0x00087CCC
		public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
		{
			short num = (short)888584021;
			short num2 = num;
			num = (short)404600661;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_7C;
			case 1:
				break;
			default:
				num = (short)1136001024;
				break;
			}
			num = (short)2146107392;
			if (num == 0)
			{
			}
			num = (short)1429602305;
			if (num == 0)
			{
			}
			if (fixName != FixtureNames.FixtureA)
			{
				throw new Exception("Cannot get impedance profile of extracted fixture " + fixName.ToString());
			}
			IL_7C:
			ImpedanceProfile impedanceProfile_Fixture_Extracted = base.GetImpedanceProfile_Fixture_Extracted(FixtureNames.FixtureA, base.GetTemporaryFilePathOf(FixtureNames.FixtureA, ""), theFarEnd);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Fixture_Extracted
			};
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00089B74 File Offset: 0x00087D74
		protected override void Characterize_ReplaceS11AS22B()
		{
			short num = (short)478806016;
			switch (num)
			{
			default:
			{
				num = (short)850853891;
				int num2 = (int)((IntPtr)num);
				Complex[] s11A;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							num = (short)1995309056;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_225;
								case 1:
									goto IL_211;
								case 2:
								{
									num = (short)1925886957;
									short num3 = num;
									num = (short)1482798061;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_1CA;
									}
									goto Block_8;
								}
								case 3:
								{
									bool flag = true;
									break;
								}
								default:
									goto IL_225;
								}
								IL_1CA:
								num = (short)2036531201;
								num2 = (int)((IntPtr)num);
								continue;
								IL_211:
								num = (short)1376518146;
								num2 = (int)((IntPtr)num);
								continue;
								IL_225:
								if (UserSettings.Instance.Tweaks.OnePortCharacterization.GateAlgorithm != GatingAlgorithm.const_1)
								{
									goto IL_211;
								}
								num = (short)2041970691;
								num2 = (int)((IntPtr)num);
							}
							Block_8:
							num = (short)1452802048;
							if (num == 0)
							{
							}
						}
						catch
						{
						}
						s11A = null;
						num = (short)2132672514;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 10:
						goto IL_2AA;
					case 2:
					{
						bool flag;
						if (flag)
						{
							num = (short)358678537;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double gateS11Start;
						double gateS11Stop;
						double[] freq;
						Complex[] s;
						s11A = AFRWorker.Gating_PLTS(gateS11Start, gateS11Stop, GateTypeOption.Bandpass, freq, s, null);
						num = (short)1155072001;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)1567490048;
						num = (short)1828913157;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)96337928;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureSingleEndedReflectStandard stdOnePortFixutreDut = this._stdOnePortFixutreDut;
						num = (short)298057735;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
					{
						FixtureSingleEndedReflectStandard stdOnePortFixutreDut;
						if (stdOnePortFixutreDut == null)
						{
							num = (short)1239547910;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] freq = stdOnePortFixutreDut.Freq;
						Complex[] s = stdOnePortFixutreDut.S11;
						OnePortCharacterizationArgs onePortCharacterizationArgs = this.theAFR.method_15(FixtureNames.FixtureA);
						double gateS11Start = onePortCharacterizationArgs.GateS11Start;
						double gateS11Stop = onePortCharacterizationArgs.GateS11Stop;
						bool flag = false;
						num = (short)1650524160;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_298;
					case 9:
					{
						double gateS11Start;
						double gateS11Stop;
						double[] freq;
						Complex[] s;
						s11A = AFRWorker.Gating_PNA(gateS11Start, gateS11Stop, freq, s, GateTypeOption.Bandpass, base.GatingTransformMode);
						num = (short)438173706;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (!this.theAFR.IsOnlyOneFixture)
					{
						goto IL_298;
					}
					num = (short)2020868100;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_298:
				num = (short)1129512961;
				if (num == 0)
				{
				}
				return;
				IL_2AA:
				base.S11A = s11A;
				return;
			}
			}
		}
	}
}
