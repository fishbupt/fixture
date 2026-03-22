using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200005F RID: 95
	[ComVisible(false)]
	public class AFRWorkerDiff1Port : AFRDifferentialWorker
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x000021E4 File Offset: 0x000003E4
		public AFRWorkerDiff1Port(AutoFixtureRemoval parent) : base(parent)
		{
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0007515C File Offset: 0x0007335C
		public override FixtureStandard StdFixturedDut
		{
			get
			{
				short num = (short)201195520;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_72;
					case 1:
						goto IL_3F;
					case 2:
						num = (short)1441660928;
						this._stdOnePoretFixtureDut = new FixtureDifferentialReflectStandard(FixtureNames.FixtureA, StandardTypes.StdOpen);
						break;
					default:
						goto IL_72;
					}
					IL_2C:
					num = (short)1990131713;
					num2 = (int)((IntPtr)num);
					continue;
					IL_72:
					num = (short)536936449;
					if (num == 0)
					{
					}
					if (this._stdOnePoretFixtureDut == null)
					{
						num = (short)1888354306;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_3F:
					num = (short)897897601;
					short num3 = num;
					num = (short)827577473;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2C;
					}
					break;
				}
				num = (short)357695488;
				if (num == 0)
				{
				}
				return this._stdOnePoretFixtureDut;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00075230 File Offset: 0x00073430
		public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
		{
			FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard;
			short num;
			for (;;)
			{
				fixtureDifferentialReflectStandard = (this.StdFixturedDut as FixtureDifferentialReflectStandard);
				if (base.LoadReflectStandard(filePath, fixtureDifferentialReflectStandard, funcRemapPorts))
				{
					goto IL_6B;
				}
				num = (short)833547865;
				short num2 = num;
				num = (short)454291033;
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
			num = (short)726007808;
			if (num == 0)
			{
			}
			num = (short)814546945;
			if (num == 0)
			{
			}
			return;
			IL_6B:
			num = (short)483000320;
			fixtureDifferentialReflectStandard.Length = base.CalcLengthUsingReflect(fixtureDifferentialReflectStandard.Freq, fixtureDifferentialReflectStandard.Sdd11);
			base.CalcFixtureCharsIfAllStandardsMeasured();
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000752D0 File Offset: 0x000734D0
		public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
		{
			short num = (short)1509752832;
			num = (short)986897516;
			short num2 = num;
			num = (short)1628298348;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1434451969;
				if (num == 0)
				{
				}
				num = (short)35586048;
				if (num == 0)
				{
				}
				FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard = this.StdFixturedDut as FixtureDifferentialReflectStandard;
				int p1positive = pnaTestPorts[0];
				int p1negative = pnaTestPorts[1];
				base.MeasureReflectStandard(pnaSession_0, p1positive, p1negative, fixtureDifferentialReflectStandard);
				fixtureDifferentialReflectStandard.Length = base.CalcFixtureLengthUsingOpen(fixtureDifferentialReflectStandard.Freq, fixtureDifferentialReflectStandard.Sdd11);
				base.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00075378 File Offset: 0x00073578
		protected override void Do_CalculateStandardsLength()
		{
			short num = (short)490536960;
			num = (short)1631771161;
			short num2 = num;
			num = (short)985455129;
			switch (num2 == num)
			{
			default:
				num = (short)722731009;
				if (num == 0)
				{
				}
				num = (short)1341128704;
				if (num == 0)
				{
				}
				base.CalculateStandardsLength_FixtureA();
				return;
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000753E8 File Offset: 0x000735E8
		public override CharacterizationMethod GetCharacterizationMethod()
		{
			short num = (short)1065877505;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					break;
				case 1:
					goto IL_A5;
				case 2:
					return CharacterizationMethod.FixA_OneThruEquIL;
				case 3:
				{
					num = (short)421560027;
					short num3 = num;
					num = (short)1784315611;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)748683265;
						if (num == 0)
						{
						}
						num = (short)1376190464;
						if (num == 0)
						{
						}
						num = (short)140050432;
						if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
						{
							num = (short)66846722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return CharacterizationMethod.FixA_OneThruPrpIL;
					}
					break;
				}
				default:
					goto IL_A5;
				}
				num = (short)308412419;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A5:
				if (!base.IsStd2XThruUsed)
				{
					break;
				}
				num = (short)202702848;
				num2 = (int)((IntPtr)num);
			}
			return CharacterizationMethod.FixA_RxA;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000754D4 File Offset: 0x000736D4
		protected override void Characterize_OneThru_EqualIL()
		{
			short num = (short)1746206720;
			num = (short)1027768472;
			short num2 = num;
			num = (short)247759000;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1028259841;
				if (num == 0)
				{
				}
				num = (short)401276928;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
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
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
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
				this.Charaterize_SE_ModeConversion();
				return;
			}
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0007567C File Offset: 0x0007387C
		protected void Charaterize_SE_ModeConversion()
		{
			short num;
			while (this._std2XThru.S11 == null)
			{
				num = (short)307637434;
				short num2 = num;
				num = (short)1778986170;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1088356353;
					if (num == 0)
					{
					}
					num = (short)1840971776;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)1273495552;
			double num3 = base.CalcLengthUsingThru(this._std2XThru.Freq, this._std2XThru.S21);
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
			characterizeUsingThruArgs.ThruLen = num3;
			characterizeUsingThruArgs.FixALen = num3 / 2.0;
			characterizeUsingThruArgs.FixAGate = num3 / 2.0;
			characterizeUsingThruArgs.FixBLen = characterizeUsingThruArgs.FixALen;
			characterizeUsingThruArgs.FixBGate = characterizeUsingThruArgs.FixAGate;
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				this._std2XThru.S11,
				this._std2XThru.S12,
				this._std2XThru.S21,
				this._std2XThru.S22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
			base.SE11A = list[0];
			base.SE12A = list[1];
			base.SE21A = list[2];
			base.SE22A = list[3];
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				this._std2XThru.S33,
				this._std2XThru.S34,
				this._std2XThru.S43,
				this._std2XThru.S44
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
			base.SE33A = list2[0];
			base.SE34A = list2[1];
			base.SE43A = list2[2];
			base.SE44A = list2[3];
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0007587C File Offset: 0x00073A7C
		protected override void Characterize_OneThru_ProportionalIL()
		{
			short num = (short)765263872;
			num = (short)676069952;
			short num2 = num;
			num = (short)1174078016;
			switch (num2 == num)
			{
			default:
			{
				num = (short)902758400;
				if (num == 0)
				{
				}
				num = (short)1244004353;
				if (num == 0)
				{
				}
				base.Freqs = this._std2XThru.Freq;
				CharacterizeUsingThruArgs characterizeUsingThruArgs = this.theAFR.method_16();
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
				CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.theAFR.method_16();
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
				return;
			}
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00075A20 File Offset: 0x00073C20
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
		{
			short num = (short)1305214976;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_A0;
				case 1:
				{
					num = (short)165937152;
					ImpedanceProfile[] result = base.GetImpedanceProfile_StdA_OpenOrShort();
					num = (short)628686853;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 5:
				{
					ImpedanceProfile[] result;
					return result;
				}
				case 3:
				{
					ImpedanceProfile[] result = null;
					num = (short)1711538180;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				{
					if (this.theAFR.IsOnePortCharacterization)
					{
						num = (short)1772486657;
						num2 = (int)((IntPtr)num);
						continue;
					}
					ImpedanceProfile[] result = base.GetImpedanceProfile_2XThru(FixtureNames.FixtureA);
					break;
				}
				default:
					goto IL_A0;
				}
				IL_41:
				num = (short)1325793281;
				if (num == 0)
				{
				}
				num = (short)1825374210;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A0:
				if (fixName != FixtureNames.FixtureA)
				{
					num = (short)1052290968;
					short num3 = num;
					num = (short)988721048;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_41;
					}
					break;
				}
				num = (short)1411514371;
				num2 = (int)((IntPtr)num);
			}
			num = (short)448135168;
			if (num == 0)
			{
			}
			return null;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00075B4C File Offset: 0x00073D4C
		public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
		{
			short num = (short)1091371008;
			num = (short)1207107585;
			if (num == 0)
			{
			}
			num = (short)2027563949;
			short num2 = num;
			num = (short)1220160429;
			switch (num2 == num)
			{
			default:
				num = (short)818020352;
				if (num == 0)
				{
				}
				return base.GetImpedanceProfile_FixtureDut(fixName);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00075BBC File Offset: 0x00073DBC
		public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
		{
			short num;
			while (fixName == FixtureNames.FixtureA)
			{
				num = (short)1323960184;
				short num2 = num;
				num = (short)1141639032;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1232994304;
					if (num == 0)
					{
					}
					num = (short)1020002305;
					if (num != 0)
					{
					}
					return base.GetImpedanceProfile_Fix_Extracted(FixtureNames.FixtureA, base.GetTemporaryFilePathOf(FixtureNames.FixtureA, ""), theFarEnd);
				}
			}
			num = (short)1478950912;
			throw new Exception("Cannot get impedance profile of extracted fixture " + fixName.ToString());
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00075C5C File Offset: 0x00073E5C
		protected override void Characterize_ReplaceS11AS22B()
		{
			short num = (short)2490368;
			switch (num)
			{
			default:
			{
				num = (short)2120482819;
				int num2 = (int)((IntPtr)num);
				Complex[] sdd11A;
				Complex[] scc11A;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 6:
						break;
					case 1:
						num = (short)1523449860;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						FixtureDifferentialReflectStandard stdOnePoretFixtureDut;
						if (stdOnePoretFixtureDut == null)
						{
							num = (short)829489161;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double[] freq = stdOnePoretFixtureDut.Freq;
						Complex[] sdd = stdOnePoretFixtureDut.Sdd11;
						Complex[] scc = stdOnePoretFixtureDut.Scc11;
						OnePortCharacterizationArgs onePortCharacterizationArgs = this.theAFR.method_15(FixtureNames.FixtureA);
						double gateS11Start = onePortCharacterizationArgs.GateS11Start;
						double gateS11Stop = onePortCharacterizationArgs.GateS11Stop;
						num = (short)848232455;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_17F;
					case 4:
					{
						if (!this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)617218058;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)753139712;
						FixtureDifferentialReflectStandard stdOnePoretFixtureDut = this._stdOnePoretFixtureDut;
						num = (short)1816395778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						sdd11A = null;
						scc11A = null;
						double[] freq;
						Complex[] sdd;
						double gateS11Start;
						double gateS11Stop;
						sdd11A = AFRWorker.Gating_PLTS(gateS11Start, gateS11Stop, GateTypeOption.Bandpass, freq, sdd, null);
						Complex[] scc;
						scc11A = AFRWorker.Gating_PLTS(gateS11Start, gateS11Stop, GateTypeOption.Bandpass, freq, scc, null);
						num = (short)2136014848;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						try
						{
							GatingAlgorithm gateAlgorithm = UserSettings.Instance.Tweaks.OnePortCharacterization.GateAlgorithm;
							goto IL_21E;
						}
						catch
						{
							goto IL_21E;
						}
						break;
						IL_21E:
						num = (short)1634992133;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						double[] freq;
						Complex[] sdd;
						double gateS11Start;
						double gateS11Stop;
						sdd11A = AFRWorker.Gating_PNA(gateS11Start, gateS11Stop, freq, sdd, GateTypeOption.Bandpass, base.GatingTransformMode);
						Complex[] scc;
						scc11A = AFRWorker.Gating_PNA(gateS11Start, gateS11Stop, freq, scc, GateTypeOption.Bandpass, base.GatingTransformMode);
						num = (short)225771526;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						return;
					case 10:
						return;
					default:
						goto IL_17F;
					}
					num = (short)1590539352;
					short num3 = num;
					num = (short)377730136;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
					IL_17F:
					if (!this.theAFR.IsOnlyOneFixture)
					{
						return;
					}
					num = (short)1253441537;
					num2 = (int)((IntPtr)num);
				}
				num = (short)305463297;
				if (num == 0)
				{
				}
				num = (short)721485824;
				if (num == 0)
				{
				}
				base.Sdd11A = sdd11A;
				base.Scc11A = scc11A;
				return;
			}
			}
		}
	}
}
