using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR;
using AFR.Data;

// Token: 0x02000006 RID: 6
[ComVisible(false)]
internal class Class8 : AFRSingleEndedWorker
{
	// Token: 0x060000C2 RID: 194 RVA: 0x00002214 File Offset: 0x00000414
	public Class8(AutoFixtureRemoval autoFixtureRemoval_0) : base(autoFixtureRemoval_0)
	{
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0001A210 File Offset: 0x00018410
	public override bool HaveAllStdsLoadedOrMeasured()
	{
		short num = (short)1173880842;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (!this.StdCollection[num3].IsLoadedOrMeasured)
				{
					num = (short)1226178565;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num3++;
				num = (short)1504182276;
				num2 = (int)((IntPtr)num);
				continue;
			case 1:
				goto IL_112;
			case 2:
				num = (short)638582785;
				if (num == 0)
				{
				}
				if (this.StdFixturedDut.IsUse())
				{
					num = (short)853213195;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_4A;
			case 3:
				return true;
			case 4:
			{
				num = (short)1531534915;
				short num4 = num;
				num = (short)1927896643;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_112;
				default:
					num = (short)1154220032;
					if (num != 0)
					{
						goto IL_62;
					}
					goto IL_62;
				}
				break;
			}
			case 5:
				return false;
			case 6:
				if (num3 >= this.StdCollection.Count)
				{
					num = (short)1578369027;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1310982144;
				num2 = (int)((IntPtr)num);
				continue;
			case 7:
				return false;
			case 8:
				num = (short)1896022018;
				num2 = (int)((IntPtr)num);
				continue;
			case 9:
				goto IL_62;
			case 11:
				num = (short)201261057;
				num2 = (int)((IntPtr)num);
				continue;
			}
			if (this.StdFixturedDut != null)
			{
				num = (short)1850277896;
				num2 = (int)((IntPtr)num);
				continue;
			}
			IL_4A:
			num3 = 0;
			num = (short)13828105;
			num2 = (int)((IntPtr)num);
			continue;
			IL_112:
			num = (short)746651648;
			if (!this.StdFixturedDut.IsLoadedOrMeasured)
			{
				num = (short)2018115591;
				num2 = (int)((IntPtr)num);
				continue;
			}
			goto IL_4A;
			IL_62:
			num = (short)1303117830;
			num2 = (int)((IntPtr)num);
		}
		return true;
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060000C4 RID: 196 RVA: 0x0001A40C File Offset: 0x0001860C
	public override FixtureStandard StdFixturedDut
	{
		get
		{
			short num = (short)9109505;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_8D;
				case 2:
					goto IL_CD;
				}
				num = (short)353239040;
				num = (short)963914200;
				short num3 = num;
				num = (short)1274030552;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_8D:
					this._stdMultiportFixtureDut = new FixtureSingleEndedMultiportStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut, this.theAFR.NumOfMeasurementPorts);
					num = (short)270270466;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1309147137;
					if (num == 0)
					{
					}
					num = (short)278331392;
					if (num == 0)
					{
					}
					if (this._stdMultiportFixtureDut != null)
					{
						goto IL_CD;
					}
					num = (short)1301676032;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_CD:
			return this._stdMultiportFixtureDut;
		}
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x0001A4EC File Offset: 0x000186EC
	public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
	{
		int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
		if (!this.method_30(filePath, this.StdFixturedDut, funcRemapPorts))
		{
			short num;
			for (;;)
			{
				num = (short)995614257;
				short num2 = num;
				num = (short)1754193457;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4D;
				}
			}
			IL_4D:
			num = (short)498532352;
			num = (short)508035073;
			if (num == 0)
			{
			}
			num = (short)1736245248;
			if (num == 0)
			{
			}
			return;
		}
		base.CalcFixtureCharsIfAllStandardsMeasured();
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0001A578 File Offset: 0x00018778
	protected bool method_30(string string_2, FixtureStandard fixtureStandard_0, Action<RemapPortsArgs> action_0)
	{
		short num = (short)1465290690;
		short num2 = num;
		num = (short)1511559106;
		RemapPortsArgs remapPortsArgs;
		SParameterDataSet sparameterDataSet;
		int num3;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_203:
			sparameterDataSet = base.Do_Remap_SE_Dataset(remapPortsArgs);
			num = (short)119078912;
			num = (short)1459486725;
			num3 = (int)((IntPtr)num);
			break;
		default:
			num = (short)2082799616;
			if (num == 0)
			{
			}
			num = (short)1090060288;
			switch (num)
			{
			case 0:
				goto IL_1DB;
			default:
				goto IL_1DB;
			}
			break;
		}
		SParameterDataSet sparameterDataSet2;
		FixtureSingleEndedMultiportStandard fixtureSingleEndedMultiportStandard;
		for (;;)
		{
			IL_63:
			switch (num3)
			{
			case 0:
				goto IL_E1;
			case 1:
				sparameterDataSet2 = sparameterDataSet;
				num = (short)794492928;
				num3 = (int)((IntPtr)num);
				continue;
			case 2:
				if (!sparameterDataSet2.e())
				{
					num = (short)1190068235;
					num3 = (int)((IntPtr)num);
					continue;
				}
				goto IL_22D;
			case 3:
				return false;
			case 4:
				if (base.Need_Remap_SE_Dataset(remapPortsArgs))
				{
					num = (short)1844314121;
					num3 = (int)((IntPtr)num);
					continue;
				}
				goto IL_E1;
			case 5:
				if (sparameterDataSet != null)
				{
					num = (short)1280966657;
					num3 = (int)((IntPtr)num);
					continue;
				}
				goto IL_E1;
			case 6:
				if (remapPortsArgs.IsAborted)
				{
					num = (short)395509763;
					num3 = (int)((IntPtr)num);
					continue;
				}
				num = (short)720306180;
				num3 = (int)((IntPtr)num);
				continue;
			case 7:
				goto IL_22D;
			case 8:
				remapPortsArgs = new RemapPortsArgs();
				remapPortsArgs.OriginalDataset = sparameterDataSet2;
				remapPortsArgs.TargetDataset = fixtureSingleEndedMultiportStandard;
				action_0(remapPortsArgs);
				num = (short)732954630;
				num3 = (int)((IntPtr)num);
				continue;
			case 9:
				goto IL_203;
			case 10:
				num = (short)642056193;
				if (num == 0)
				{
				}
				if (action_0 != null)
				{
					num = (short)1342439432;
					num3 = (int)((IntPtr)num);
					continue;
				}
				goto IL_E1;
			case 11:
				sparameterDataSet2.d();
				num = (short)1832583175;
				num3 = (int)((IntPtr)num);
				continue;
			}
			break;
			IL_E1:
			num = (short)1707212802;
			num3 = (int)((IntPtr)num);
		}
		goto IL_1DB;
		IL_22D:
		fixtureSingleEndedMultiportStandard.fillMultiportThruCollection(sparameterDataSet2);
		fixtureSingleEndedMultiportStandard.Freq = sparameterDataSet2.a(SParameterFrequencyUnit.MHz);
		fixtureSingleEndedMultiportStandard.DataState = FixtureStandardDataOption.Loaded;
		fixtureSingleEndedMultiportStandard.SetLoadedSystemZ0(sparameterDataSet2.w());
		fixtureSingleEndedMultiportStandard.LoadedFilePath = string_2;
		base.Freqs = fixtureSingleEndedMultiportStandard.Freq;
		return true;
		IL_1DB:
		fixtureSingleEndedMultiportStandard = (fixtureStandard_0 as FixtureSingleEndedMultiportStandard);
		sparameterDataSet2 = SParameterDataSet.a(string_2, false, false, false);
		num = (short)559611914;
		num3 = (int)((IntPtr)num);
		goto IL_63;
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x0001A7F0 File Offset: 0x000189F0
	public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
	{
		short num = (short)1608122368;
		switch (num)
		{
		}
		FixtureSingleEndedMultiportStandard fixtureSingleEndedMultiportStandard;
		for (;;)
		{
			fixtureSingleEndedMultiportStandard = (this.StdFixturedDut as FixtureSingleEndedMultiportStandard);
			num = (short)597032961;
			if (num != 0)
			{
			}
			num = (short)1475739657;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					int num4;
					if (num3 >= num4)
					{
						num = (short)471990282;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = new FixtureSingleEndedThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
					int int_ = pnaTestPorts[2 * num3];
					int int_2 = pnaTestPorts[2 * num3 + 1];
					base.MeasureThruStandard(pnaSession_0, int_, int_2, fixtureSingleEndedThruStandard);
					fixtureSingleEndedThruStandard.Length = base.CalcLengthUsingThru(fixtureSingleEndedThruStandard.Freq, fixtureSingleEndedThruStandard.S21);
					fixtureSingleEndedMultiportStandard.addSEThru(fixtureSingleEndedThruStandard);
					num = (short)240975873;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					num = (short)812711936;
					if (num3 == 0)
					{
						num = (short)158269442;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_F7;
				case 2:
				{
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
					fixtureSingleEndedMultiportStandard.Freq = fixtureSingleEndedThruStandard.Freq;
					num = (short)273350660;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				case 8:
					num = (short)2059075584;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_F7;
				case 5:
				{
					num = (short)1438312397;
					short num5 = num;
					num = (short)1865082829;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_F7;
					}
					goto Block_4;
				}
				case 6:
				{
					if (fixtureSingleEndedMultiportStandard.PortsCount != pnaTestPorts.Length)
					{
						num = (short)1891565573;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num4 = pnaTestPorts.Length / 2;
					num3 = 0;
					num = (short)2127167496;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					goto IL_236;
				case 9:
					if (fixtureSingleEndedMultiportStandard == null)
					{
						num = (short)369164295;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)551223302;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					goto IL_241;
				}
				break;
				IL_F7:
				num3++;
				num = (short)150339587;
				num2 = (int)((IntPtr)num);
			}
		}
		Block_4:
		num = (short)875823104;
		if (num == 0)
		{
		}
		throw new Exception("FixturedDut's ports number is not right.");
		IL_236:
		throw new Exception("FixturedDut is not multiport single-ended standard.");
		IL_241:
		fixtureSingleEndedMultiportStandard.DataState = FixtureStandardDataOption.Measured;
		fixtureSingleEndedMultiportStandard.LoadedFilePath = "Measured";
		base.CalcFixtureCharsIfAllStandardsMeasured();
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0001AA58 File Offset: 0x00018C58
	protected override void Do_CalculateStandardsLength()
	{
		short num = (short)397541376;
		switch (num)
		{
		default:
		{
			num = (short)449118209;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (!useFixtureOpenShortStd.UseOpenStd)
					{
						num = (short)960757773;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_13B;
				}
				case 1:
					goto IL_274;
				case 2:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					FixtureNames fixName;
					calculatedFixtureCharacteristics.CalculatedFixturelength = this.StdCollection.Find(fixName, StandardTypes.StdShort).Length;
					num = (short)217710600;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				case 14:
					break;
				case 4:
					goto IL_124;
				case 5:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					FixtureNames fixName;
					calculatedFixtureCharacteristics.CalculatedFixturelength = this.StdCollection.Find(fixName, StandardTypes.StdOpen).Length;
					num = (short)1743716366;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseOpenStd)
					{
						num = (short)870842384;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_172;
				}
				case 7:
				{
					FixtureNames fixName;
					double length = this.StdCollection.Find(fixName, StandardTypes.StdOpen).Length;
					double length2 = this.StdCollection.Find(fixName, StandardTypes.StdShort).Length;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					calculatedFixtureCharacteristics.CalculatedFixturelength = (length + length2) / 2.0;
					num = (short)2019950595;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
					num = (short)1823670273;
					if (num != 0)
					{
					}
					break;
				case 9:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseShortStd)
					{
						num = (short)2028994567;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_172;
				}
				case 10:
				{
					num = (short)1810258096;
					short num3 = num;
					num = (short)818895024;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_13B;
					default:
						num = (short)2073624576;
						if (num == 0)
						{
							goto IL_124;
						}
						goto IL_124;
					}
					break;
				}
				case 11:
					return;
				case 12:
				{
					FixtureNames[] allMeasuringFixturesNames;
					if (num4 >= allMeasuringFixturesNames.Length)
					{
						num = (short)1918369803;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixName = allMeasuringFixturesNames[num4];
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixName];
					UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixName];
					num = (short)1125777414;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 13:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseShortStd)
					{
						num = (short)1681063938;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 15:
					goto IL_326;
				case 16:
					num = (short)1280114697;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_274;
				}
				num4++;
				num = (short)443678724;
				num2 = (int)((IntPtr)num);
				continue;
				IL_124:
				num = (short)1120206860;
				num2 = (int)((IntPtr)num);
				continue;
				IL_13B:
				num = (short)678100997;
				num2 = (int)((IntPtr)num);
				continue;
				IL_172:
				num = (short)512163840;
				num2 = (int)((IntPtr)num);
				continue;
				IL_274:
				if (this.theAFR.IsUseStdNPortsFixture)
				{
					num = (short)2011561999;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
					num4 = 0;
					num = (short)68419594;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_326:
			num = (short)1877147648;
			base.DoCalculateNPortsThruLength();
			return;
		}
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0001AD9C File Offset: 0x00018F9C
	public override CharacterizationMethod GetCharacterizationMethod()
	{
		short num = (short)1214192277;
		short num2 = num;
		num = (short)1323768469;
		switch (num2 == num)
		{
		default:
			num = (short)818216960;
			break;
		case true:
			break;
		}
		num = (short)638844928;
		if (num == 0)
		{
		}
		num = (short)1670840321;
		if (num == 0)
		{
		}
		return CharacterizationMethod.FixN_RxN;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x0001AE08 File Offset: 0x00019008
	public CharacterizationMethod method_31()
	{
		short num = (short)1312948226;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!this.theAFR.UseStdSecond2XThru)
				{
					num = (short)601554947;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_124;
			case 1:
				if (this.theAFR.UseStdSecond2XThru)
				{
					num = (short)1983709203;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.Unknown;
			case 2:
				goto IL_24B;
			case 3:
				num = (short)1786314756;
				num2 = (int)((IntPtr)num);
				continue;
			case 4:
				IL_18D:
				if (!this.theAFR.CorrectLength)
				{
					num = (short)264765454;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 5:
				if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
				{
					num = (short)1597505549;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_TwoThruPrpIL;
			case 6:
				num = (short)626786304;
				num2 = (int)((IntPtr)num);
				continue;
			case 7:
				num = (short)678166528;
				if (Math.Abs(this.theAFR.EditedFixtureALength - this.theAFR.EditedFixtureBLength) <= 5E-324)
				{
					num = (short)1251868687;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_OneThruPrpIL;
			case 8:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1194196998;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_124;
			case 9:
				if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
				{
					num = (short)186646545;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 10:
				num = (short)1738997761;
				num2 = (int)((IntPtr)num);
				continue;
			case 11:
				return CharacterizationMethod.FixAB_OneThruEquIL;
			case 12:
				if (Math.Abs(this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures) <= 5E-324)
				{
					num = (short)524812299;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_OneThruPrpIL;
			case 13:
				return CharacterizationMethod.FixAB_TwoThruEquIL;
			case 14:
				num = (short)688783369;
				num2 = (int)((IntPtr)num);
				continue;
			case 15:
				num = (short)1081606156;
				num2 = (int)((IntPtr)num);
				continue;
			case 16:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1378746378;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.Unknown;
			case 17:
				return CharacterizationMethod.FixAB_OneThruEquIL;
			case 18:
				return CharacterizationMethod.Unknown;
			case 19:
				num = (short)1567686661;
				num2 = (int)((IntPtr)num);
				continue;
			default:
				goto IL_24B;
			}
			num = (short)739442695;
			num2 = (int)((IntPtr)num);
			continue;
			IL_124:
			num = (short)678690817;
			if (num == 0)
			{
			}
			num = (short)1812078024;
			short num3 = num;
			num = (short)1387470280;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_18D;
			default:
				num = (short)713883648;
				if (num == 0)
				{
				}
				num = (short)844759056;
				num2 = (int)((IntPtr)num);
				continue;
			}
			IL_24B:
			if (!this.theAFR.IsMultiFixturesCharacterization)
			{
				num = (short)173342738;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)37093384;
				num2 = (int)((IntPtr)num);
			}
		}
		return CharacterizationMethod.FixAB_TwoThruPrpIL;
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0001B140 File Offset: 0x00019340
	public override bool IsLargeGatingSpanApplicable()
	{
		short num = (short)1120862214;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.method_31() != CharacterizationMethod.FixAB_OneThruEquIL)
				{
					num = (short)2062745605;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 1:
				IL_6B:
				num = (short)632094720;
				num2 = (int)((IntPtr)num);
				continue;
			case 2:
				goto IL_14F;
			case 3:
				if (this.method_31() != CharacterizationMethod.FixAB_TwoThruEquIL)
				{
					num = (short)165281794;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 4:
				num = (short)616431617;
				if (num == 0)
				{
				}
				num = (short)1070006272;
				num = (short)1922760707;
				num2 = (int)((IntPtr)num);
				continue;
			case 5:
				num = (short)533069831;
				num2 = (int)((IntPtr)num);
				continue;
			case 6:
				goto IL_81;
			case 7:
				if (this.method_31() != CharacterizationMethod.FixAB_OneThruPrpIL)
				{
					num = (short)2008219652;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			default:
				goto IL_81;
			}
			num = (short)81067379;
			short num3 = num;
			num = (short)845741427;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_6B;
			}
			break;
			IL_81:
			if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
			{
				return false;
			}
			num = (short)386531329;
			num2 = (int)((IntPtr)num);
		}
		goto IL_15B;
		IL_14F:
		return this.method_31() == CharacterizationMethod.FixAB_TwoThruPrpIL;
		IL_15B:
		num = (short)410845184;
		if (num == 0)
		{
		}
		return true;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x0001B2BC File Offset: 0x000194BC
	protected override void Characterize_ReflectsA1B16()
	{
		short num = (short)1880948736;
		switch (num)
		{
		}
		for (;;)
		{
			FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
			int num2 = 0;
			num = (short)611319817;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					FixtureNames fixtureNames;
					this.method_32(fixtureNames);
					num = (short)710017025;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					num = (short)1887502336;
					goto IL_9C;
				case 2:
				{
					if (num2 >= allMeasuringFixturesNames.Length)
					{
						num = (short)292225030;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)496377785;
					short num4 = num;
					num = (short)846405561;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_85;
					default:
					{
						num = (short)1240137728;
						if (num == 0)
						{
						}
						FixtureNames fixtureNames = allMeasuringFixturesNames[num2];
						num = (short)434700293;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 3:
				{
					FixtureNames fixtureNames;
					if (fixtureNames.IsOnLeftSide())
					{
						num = (short)268697608;
						num3 = (int)((IntPtr)num);
						continue;
					}
					SingleEndedFixtureData singleEndedFixtureData;
					List<Complex[]> list;
					singleEndedFixtureData.S11 = list[3];
					singleEndedFixtureData.S12 = list[2];
					singleEndedFixtureData.S21 = list[1];
					singleEndedFixtureData.S22 = list[0];
					num = (short)52953095;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 7:
					goto IL_9C;
				case 5:
				{
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)1531510784;
						num3 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixtureNames;
					FixtureSingleEndedReflectStandard openStd = this.method_40(fixtureNames);
					FixtureSingleEndedReflectStandard shortStd = this.method_41(fixtureNames);
					List<Complex[]> list = base.Characterize_Reflects(fixtureNames, openStd, shortStd);
					SingleEndedFixtureData singleEndedFixtureData = base.ExtractedFixturesData[fixtureNames];
					num = (short)878968835;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					return;
				case 8:
				{
					SingleEndedFixtureData singleEndedFixtureData;
					List<Complex[]> list;
					singleEndedFixtureData.S11 = list[0];
					singleEndedFixtureData.S12 = list[1];
					singleEndedFixtureData.S21 = list[2];
					singleEndedFixtureData.S22 = list[3];
					goto IL_85;
				}
				case 9:
				case 10:
					num = (short)1211629569;
					if (num == 0)
					{
					}
					num = (short)345178114;
					num3 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_85:
				num = (short)2071068676;
				num3 = (int)((IntPtr)num);
				continue;
				IL_9C:
				num2++;
				num = (short)1418919946;
				num3 = (int)((IntPtr)num);
			}
		}
	}

	// Token: 0x060000CD RID: 205 RVA: 0x0001B54C File Offset: 0x0001974C
	private void method_32(FixtureNames fixtureNames_0)
	{
		short num;
		for (;;)
		{
			CharacterizationMethod characterizationMethod = this.method_31();
			num = (short)1990656007;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_89;
				case 1:
					if (characterizationMethod == CharacterizationMethod.FixAB_TwoThruPrpIL)
					{
						num = (short)660996102;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					goto IL_139;
				case 3:
					if (characterizationMethod == CharacterizationMethod.FixAB_TwoThruEquIL)
					{
						num = (short)1852375042;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)160694272;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					num = (short)1797490566;
					short num3 = num;
					num = (short)160532358;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_89;
					}
					goto Block_2;
				}
				case 5:
					goto IL_163;
				case 6:
					this.method_38(fixtureNames_0);
					num = (short)1591083016;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (characterizationMethod == CharacterizationMethod.FixAB_OneThruEquIL)
					{
						num = (short)76152837;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1561591811;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					return;
				}
				break;
				IL_89:
				if (characterizationMethod == CharacterizationMethod.FixAB_OneThruPrpIL)
				{
					num = (short)836632580;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)2103508993;
					num2 = (int)((IntPtr)num);
				}
			}
		}
		Block_2:
		goto IL_141;
		IL_139:
		this.method_36(fixtureNames_0);
		return;
		IL_141:
		num = (short)1615593472;
		if (num == 0)
		{
		}
		num = (short)871235584;
		this.method_37(fixtureNames_0);
		return;
		IL_163:
		num = (short)1785004033;
		if (num == 0)
		{
		}
		this.method_35(fixtureNames_0);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0001B6D8 File Offset: 0x000198D8
	private CharacterizeUsingThruArgs method_33(FixtureNames fixtureNames_0)
	{
		short num = (short)1231421440;
		switch (num)
		{
		default:
		{
			num = (short)2003959822;
			int num2 = (int)((IntPtr)num);
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
			double num4;
			double editedFixtureLength;
			double fixAGate;
			double editedFixtureLength2;
			for (;;)
			{
				double num3;
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics2;
				FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard2;
				switch (num2)
				{
				case 0:
					if (fixtureSingleEndedThruStandard != null)
					{
						num = (short)1373372423;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_36C;
				case 1:
					goto IL_2F3;
				case 2:
					num = (short)1983315979;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_1EE;
				case 4:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					if (calculatedFixtureCharacteristics.GatingChanged)
					{
						num = (short)1702363145;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1EE;
				}
				case 5:
					goto IL_2E8;
				case 6:
					num = (short)1043529732;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)83034127;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					if (calculatedFixtureCharacteristics != null)
					{
						num = (short)1699348486;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1EE;
				}
				case 9:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					num3 = calculatedFixtureCharacteristics.GateStopA11 / 2.0;
					num = (short)651821059;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
					num4 = calculatedFixtureCharacteristics2.GateStopA11 / 2.0;
					num = (short)1576402945;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
				{
					if (!calculatedFixtureCharacteristics2.GatingChanged)
					{
						goto IL_2F3;
					}
					num = (short)432265801;
					short num5 = num;
					num = (short)407755337;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_E7;
					default:
						num = (short)1451098112;
						if (num == 0)
						{
						}
						num = (short)442564618;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 12:
					if (calculatedFixtureCharacteristics2 != null)
					{
						num = (short)2095316994;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2F3;
				case 13:
					goto IL_363;
				case 15:
				{
					if (fixtureSingleEndedThruStandard2 == null)
					{
						num = (short)655818765;
						num2 = (int)((IntPtr)num);
						continue;
					}
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixtureNames_0];
					editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
					num3 = editedFixtureLength;
					num = (short)1821310984;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (fixtureNames_0.IsOnRightSide())
				{
					num = (short)1580204033;
					if (num == 0)
					{
					}
					num = (short)302252037;
					num2 = (int)((IntPtr)num);
					continue;
				}
				StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
				fixtureSingleEndedThruStandard = (this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard);
				fixtureSingleEndedThruStandard2 = (this.method_42(fixtureNames_0 + 1, stdType) as FixtureSingleEndedThruStandard);
				IL_E7:
				num = (short)1566572544;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1EE:
				fixAGate = num3;
				FixtureNames fixName = fixtureNames_0 + 1;
				calculatedFixtureCharacteristics2 = this.theAFR.CalculatedFixtureChars[fixName];
				editedFixtureLength2 = calculatedFixtureCharacteristics2.EditedFixtureLength;
				num4 = editedFixtureLength2;
				num = (short)150863884;
				num2 = (int)((IntPtr)num);
			}
			IL_2E8:
			throw new Exception("Fixture Name should not be on the right.");
			IL_2F3:
			double fixBGate = num4;
			return new CharacterizeUsingThruArgs
			{
				FreqsMHz = fixtureSingleEndedThruStandard.Freq,
				ThruLen = fixtureSingleEndedThruStandard.Length,
				FixALen = editedFixtureLength,
				FixAGate = fixAGate,
				FixBLen = editedFixtureLength2,
				FixBGate = fixBGate,
				CorrectMatch = this.theAFR.CorrectMatch,
				IsBandLimitedDevice = this.theAFR.IsBandLimitedDevice,
				GatingTransMode = base.GatingTransformMode
			};
			IL_363:
			num = (short)1454833664;
			IL_36C:
			return null;
		}
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0001BA54 File Offset: 0x00019C54
	private CharacterizeUsingThruArgs method_34(FixtureNames fixtureNames_0)
	{
		short num = (short)209453056;
		switch (num)
		{
		}
		FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
		double num3;
		double editedFixtureLength;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			fixtureSingleEndedThruStandard = (this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard);
			num = (short)801505286;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)2093547523;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_19A;
				case 2:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					num3 = calculatedFixtureCharacteristics.GateStopA11 / 2.0;
					num = (short)1067843588;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					num = (short)817544720;
					short num4 = num;
					num = (short)922533392;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_19A;
					default:
					{
						num = (short)1586757632;
						if (num == 0)
						{
						}
						num = (short)136773632;
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						if (calculatedFixtureCharacteristics.GatingChanged)
						{
							num = (short)1626603522;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19C;
					}
					}
					break;
				}
				case 4:
					goto IL_19C;
				case 5:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					if (calculatedFixtureCharacteristics != null)
					{
						num = (short)2075656192;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_19C;
				}
				case 6:
				{
					if (fixtureSingleEndedThruStandard == null)
					{
						num = (short)852754433;
						num2 = (int)((IntPtr)num);
						continue;
					}
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixtureNames_0];
					editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
					num3 = editedFixtureLength;
					num = (short)1649410049;
					if (num == 0)
					{
					}
					num = (short)345571333;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
			}
		}
		IL_19A:
		return null;
		IL_19C:
		double num5 = num3;
		return new CharacterizeUsingThruArgs
		{
			FreqsMHz = fixtureSingleEndedThruStandard.Freq,
			ThruLen = fixtureSingleEndedThruStandard.Length,
			FixALen = editedFixtureLength,
			FixAGate = num5,
			FixBLen = editedFixtureLength,
			FixBGate = num5,
			CorrectMatch = this.theAFR.CorrectMatch,
			IsBandLimitedDevice = this.theAFR.IsBandLimitedDevice,
			GatingTransMode = base.GatingTransformMode
		};
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x0001BC6C File Offset: 0x00019E6C
	protected void method_35(FixtureNames fixtureNames_0)
	{
		short num = (short)1017643008;
		switch (num)
		{
		default:
		{
			num = (short)1351483395;
			int num2 = (int)((IntPtr)num);
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					return;
				case 2:
					if (fixtureSingleEndedThruStandard == null)
					{
						num = (short)622198785;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_11B;
				case 3:
					IL_6F:
					num = (short)1331429377;
					if (num != 0)
					{
					}
					break;
				}
				num = (short)1874722816;
				num = (short)1252937093;
				short num3 = num;
				num = (short)258166149;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_6F;
				}
				num = (short)743243776;
				if (num == 0)
				{
				}
				if (fixtureNames_0.IsOnRightSide())
				{
					num = (short)1342701568;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
					fixtureSingleEndedThruStandard = (this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard);
					num = (short)1319895042;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_11B:
			base.Freqs = fixtureSingleEndedThruStandard.Freq;
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_33(fixtureNames_0);
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				fixtureSingleEndedThruStandard.S11,
				fixtureSingleEndedThruStandard.S12,
				fixtureSingleEndedThruStandard.S21,
				fixtureSingleEndedThruStandard.S22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
			SingleEndedFixtureData singleEndedFixtureData = base.ExtractedFixturesData[fixtureNames_0];
			SingleEndedFixtureData singleEndedFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			singleEndedFixtureData.S11 = list[0];
			singleEndedFixtureData.S12 = list[1];
			singleEndedFixtureData.S21 = list[2];
			singleEndedFixtureData.S22 = list[3];
			singleEndedFixtureData2.S11 = list[4];
			singleEndedFixtureData2.S12 = list[5];
			singleEndedFixtureData2.S21 = list[6];
			singleEndedFixtureData2.S22 = list[7];
			return;
		}
		}
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x0001BE80 File Offset: 0x0001A080
	protected void method_36(FixtureNames fixtureNames_0)
	{
		short num = (short)545718273;
		if (num == 0)
		{
		}
		num = (short)769458176;
		switch (num)
		{
		}
		List<Complex[]> list;
		SingleEndedFixtureData singleEndedFixtureData;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard;
			num = (short)1203306499;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_183;
				case 1:
					goto IL_18D;
				case 2:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)753074177;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1C2;
				case 3:
				{
					num = (short)866439933;
					short num3 = num;
					num = (short)318231293;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1602813952;
						if (num == 0)
						{
						}
						if (fixtureSingleEndedThruStandard == null)
						{
							num = (short)1917255680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Freqs = fixtureSingleEndedThruStandard.Freq;
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_34(fixtureNames_0);
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							fixtureSingleEndedThruStandard.S11,
							fixtureSingleEndedThruStandard.S12,
							fixtureSingleEndedThruStandard.S21,
							fixtureSingleEndedThruStandard.S22
						};
						list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
						singleEndedFixtureData = base.ExtractedFixturesData[fixtureNames_0];
						num = (short)1111752706;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				}
				break;
			}
		}
		IL_183:
		num = (short)1233846272;
		return;
		IL_18D:
		singleEndedFixtureData.S11 = list[0];
		singleEndedFixtureData.S12 = list[1];
		singleEndedFixtureData.S21 = list[2];
		singleEndedFixtureData.S22 = list[3];
		return;
		IL_1C2:
		singleEndedFixtureData.S11 = list[4];
		singleEndedFixtureData.S12 = list[5];
		singleEndedFixtureData.S21 = list[6];
		singleEndedFixtureData.S22 = list[7];
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x0001C084 File Offset: 0x0001A284
	protected void method_37(FixtureNames fixtureNames_0)
	{
		short num = (short)1490157568;
		switch (num)
		{
		default:
		{
			num = (short)603193347;
			int num2 = (int)((IntPtr)num);
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					return;
				case 2:
					if (fixtureSingleEndedThruStandard == null)
					{
						num = (short)320077825;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_118;
				}
				for (;;)
				{
					num = (short)681352245;
					short num3 = num;
					num = (short)1024433205;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						goto IL_6E;
					}
					goto Block_1;
				}
				IL_6E:
				num = (short)1548156928;
				if (num == 0)
				{
				}
				num = (short)1039663105;
				if (num == 0)
				{
				}
				if (fixtureNames_0.IsOnRightSide())
				{
					num = (short)1234829312;
					num2 = (int)((IntPtr)num);
					continue;
				}
				StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
				fixtureSingleEndedThruStandard = (this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard);
				num = (short)1832321026;
				num2 = (int)((IntPtr)num);
				continue;
				Block_1:
				num = (short)1345978368;
				goto IL_6E;
			}
			return;
			IL_118:
			base.Freqs = fixtureSingleEndedThruStandard.Freq;
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_33(fixtureNames_0);
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				fixtureSingleEndedThruStandard.S11,
				fixtureSingleEndedThruStandard.S12,
				fixtureSingleEndedThruStandard.S21,
				fixtureSingleEndedThruStandard.S22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
			SingleEndedFixtureData singleEndedFixtureData = base.ExtractedFixturesData[fixtureNames_0];
			SingleEndedFixtureData singleEndedFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			singleEndedFixtureData.S11 = list[0];
			singleEndedFixtureData.S12 = list[1];
			singleEndedFixtureData.S21 = list[2];
			singleEndedFixtureData.S22 = list[3];
			singleEndedFixtureData2.S11 = list[4];
			singleEndedFixtureData2.S12 = list[5];
			singleEndedFixtureData2.S21 = list[6];
			singleEndedFixtureData2.S22 = list[7];
			return;
		}
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0001C294 File Offset: 0x0001A494
	protected void method_38(FixtureNames fixtureNames_0)
	{
		short num = (short)245104640;
		switch (num)
		{
		}
		List<Complex[]> list;
		SingleEndedFixtureData singleEndedFixtureData;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = this.method_42(fixtureNames_0, stdType) as FixtureSingleEndedThruStandard;
			num = (short)1737752579;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_172;
				case 1:
					goto IL_18D;
				case 2:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)848625665;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1C2;
				case 3:
				{
					num = (short)2011039935;
					short num3 = num;
					num = (short)673319103;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						num = (short)1395523584;
						if (num == 0)
						{
						}
						if (fixtureSingleEndedThruStandard == null)
						{
							num = (short)1534132224;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Freqs = fixtureSingleEndedThruStandard.Freq;
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_34(fixtureNames_0);
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							fixtureSingleEndedThruStandard.S11,
							fixtureSingleEndedThruStandard.S12,
							fixtureSingleEndedThruStandard.S21,
							fixtureSingleEndedThruStandard.S22
						};
						list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
						singleEndedFixtureData = base.ExtractedFixturesData[fixtureNames_0];
						num = (short)550961154;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				}
				break;
			}
		}
		IL_172:
		num = (short)1248788481;
		if (num == 0)
		{
		}
		num = (short)924188672;
		return;
		IL_18D:
		singleEndedFixtureData.S11 = list[0];
		singleEndedFixtureData.S12 = list[1];
		singleEndedFixtureData.S21 = list[2];
		singleEndedFixtureData.S22 = list[3];
		return;
		IL_1C2:
		singleEndedFixtureData.S11 = list[4];
		singleEndedFixtureData.S12 = list[5];
		singleEndedFixtureData.S21 = list[6];
		singleEndedFixtureData.S22 = list[7];
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0001C498 File Offset: 0x0001A698
	protected override void Characterize_ReplaceS11AS22B()
	{
		short num = (short)1155858432;
		switch (num)
		{
		default:
		{
			num = (short)1875640329;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				SingleEndedFixtureData singleEndedFixtureData;
				SingleEndedFixtureData singleEndedFixtureData2;
				Tuple<Complex[], Complex[]> tuple;
				int num3;
				switch (num2)
				{
				case 0:
				{
					string value;
					FixtureNames fixName;
					if (!Enum.TryParse<FixtureNames>(value, out fixName))
					{
						num = (short)1780219921;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixName2;
					singleEndedFixtureData = base.ExtractedFixturesData[fixName2];
					singleEndedFixtureData2 = base.ExtractedFixturesData[fixName];
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
					double[] freq = fixtureSingleEndedThruStandard.Freq;
					Complex[] s = fixtureSingleEndedThruStandard.S11;
					Complex[] s2 = fixtureSingleEndedThruStandard.S12;
					Complex[] s3 = fixtureSingleEndedThruStandard.S21;
					Complex[] s4 = fixtureSingleEndedThruStandard.S22;
					double fixAGate = this.theAFR.method_15(singleEndedFixtureData.FixtureName).GateS11Stop / 2.0;
					double fixBGate = this.theAFR.method_15(singleEndedFixtureData2.FixtureName).GateS11Stop / 2.0;
					CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_34(singleEndedFixtureData.FixtureName);
					characterizeUsingThruArgs.IsFixturedDUT = true;
					characterizeUsingThruArgs.IsGammaExtractionOnly = false;
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					tuple = AFRWorker.Characterize_S11AS22B(freq, s, s2, s3, s4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, tuple.Item1, singleEndedFixtureData.S21, this.theAFR.SystemZ0);
					ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, tuple.Item2, singleEndedFixtureData2.S12, this.theAFR.SystemZ0);
					num = (short)438042627;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					return;
				case 2:
				{
					ImpedanceProfile impedanceProfile;
					AFRWorker.PortZ2Transform(impedanceProfile.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[singleEndedFixtureData.FixtureName].ZSe0, singleEndedFixtureData.S11, singleEndedFixtureData2.S12, singleEndedFixtureData.S21, singleEndedFixtureData2.S22);
					ImpedanceProfile impedanceProfile2;
					AFRWorker.PortZ1Transform(impedanceProfile2.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[singleEndedFixtureData2.FixtureName].ZSe0, singleEndedFixtureData2.S11, singleEndedFixtureData2.S12, singleEndedFixtureData2.S21, singleEndedFixtureData2.S22);
					this.theAFR.CalculatedFixtureChars[singleEndedFixtureData.FixtureName].ZSeDUT = impedanceProfile.YData.Last<double>();
					this.theAFR.CalculatedFixtureChars[singleEndedFixtureData2.FixtureName].ZSeDUT = impedanceProfile2.YData.Last<double>();
					num = (short)611188744;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)1655898117;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 4:
				{
					int fixStandardsCount;
					if (fixStandardsCount * 2 != this.StdCollection.Count)
					{
						num = (short)2045968384;
						num = (short)1914306574;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3 = 0;
					num = (short)912392202;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					ImpedanceProfile impedanceProfile;
					AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[singleEndedFixtureData.FixtureName].ZSe0, impedanceProfile.YData.Last<double>(), singleEndedFixtureData.S11, singleEndedFixtureData.S12, singleEndedFixtureData.S21, singleEndedFixtureData.S22);
					ImpedanceProfile impedanceProfile2;
					AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[singleEndedFixtureData2.FixtureName].ZSe0, impedanceProfile2.YData.Last<double>(), singleEndedFixtureData2.S11, singleEndedFixtureData2.S12, singleEndedFixtureData2.S21, singleEndedFixtureData2.S22);
					num = (short)2055208979;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					FixtureSingleEndedMultiportStandard stdMultiportFixtureDut;
					if (stdMultiportFixtureDut == null)
					{
						num = (short)1719336961;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int fixStandardsCount = stdMultiportFixtureDut.FixStandardsCount;
					num = (short)29425668;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				{
					int fixStandardsCount;
					if (num3 >= fixStandardsCount)
					{
						num = (short)875233296;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)319553537;
					if (num == 0)
					{
					}
					FixtureSingleEndedMultiportStandard stdMultiportFixtureDut;
					FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard = stdMultiportFixtureDut.getStandardByIndex(num3) as FixtureSingleEndedThruStandard;
					num = (short)1020198925;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
					goto IL_E3;
				case 9:
					goto IL_15E;
				case 10:
				case 18:
				{
					num = (short)856971751;
					short num4 = num;
					num = (short)1053186535;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1460731904;
						if (num == 0)
						{
						}
						num = (short)1487536135;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 11:
					num = (short)1984036864;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					return;
				case 13:
				{
					string value2 = string.Format("FixtureA{0}", num3 + 1);
					string value = string.Format("FixtureB{0}", num3 + 1);
					FixtureNames fixName2;
					if (Enum.TryParse<FixtureNames>(value2, out fixName2))
					{
						num = (short)663879691;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 14:
					goto IL_5FB;
				case 15:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)1093337090;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E3;
				case 16:
					return;
				case 17:
					return;
				case 19:
					break;
				default:
					goto IL_15E;
				}
				singleEndedFixtureData.S11 = tuple.Item1;
				singleEndedFixtureData2.S22 = tuple.Item2;
				num = (short)1835270159;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E3:
				num3++;
				num = (short)264372242;
				num2 = (int)((IntPtr)num);
				continue;
				IL_15E:
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					num = (short)2130903052;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					FixtureSingleEndedMultiportStandard stdMultiportFixtureDut = this._stdMultiportFixtureDut;
					num = (short)1443233798;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_5FB:
			throw new Exception("Fixtured dut's port is not equal to Fixture's");
		}
		}
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0001CAAC File Offset: 0x0001ACAC
	public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
	{
		short num = (short)300417029;
		int num2 = (int)((IntPtr)num);
		FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard;
		FixtureSingleEndedReflectStandard fixtureSingleEndedReflectStandard2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (fixtureSingleEndedReflectStandard == null)
				{
					num = (short)1017511939;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_115;
			case 1:
				num = (short)567410689;
				if (num == 0)
				{
				}
				if (fixtureSingleEndedReflectStandard2 == null)
				{
					num = (short)1663434752;
					num = (short)306642948;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_115;
			case 2:
				goto IL_140;
			case 3:
				num = (short)277807105;
				num2 = (int)((IntPtr)num);
				continue;
			case 4:
				goto IL_12A;
			}
			if (!this.theAFR.IsUseStdNPortsFixture)
			{
				num = (short)1960483395;
				short num3 = num;
				num = (short)2146605635;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1997799424;
					if (num == 0)
					{
					}
					fixtureSingleEndedReflectStandard = this.method_40(fixName);
					fixtureSingleEndedReflectStandard2 = this.method_41(fixName);
					num = (short)1969815552;
					num2 = (int)((IntPtr)num);
					continue;
				}
			}
			num = (short)1323565058;
			num2 = (int)((IntPtr)num);
		}
		IL_115:
		ImpedanceProfile impedanceProfile_Std_OpenOrShort = base.GetImpedanceProfile_Std_OpenOrShort(fixName, fixtureSingleEndedReflectStandard, fixtureSingleEndedReflectStandard2);
		return new ImpedanceProfile[]
		{
			impedanceProfile_Std_OpenOrShort
		};
		IL_12A:
		throw new Exception(string.Format("{0} need at least one OPEN or SHORT measured.", fixName.ToDisplayName()));
		IL_140:
		return this.method_39(fixName);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0001CC00 File Offset: 0x0001AE00
	private ImpedanceProfile[] method_39(FixtureNames fixtureNames_0)
	{
		short num = (short)19005440;
		switch (num)
		{
		default:
		{
			num = (short)1496121349;
			int num2 = (int)((IntPtr)num);
			FixtureSingleEndedThruStandard fixtureSingleEndedThruStandard;
			for (;;)
			{
				StandardTypes standardTypes;
				StandardTypes standardTypes_;
				switch (num2)
				{
				case 0:
					standardTypes = StandardTypes.Std2nd2xThru;
					break;
				case 1:
					goto IL_104;
				case 2:
					if (!fixtureNames_0.IsOnLeftSide())
					{
						num = (short)610074628;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)759169035;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (fixtureSingleEndedThruStandard == null)
					{
						num = (short)336658440;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1902313481;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)947650560;
					goto IL_C9;
				case 5:
					goto IL_129;
				case 6:
					if (!this.theAFR.CorrectLength)
					{
						num = (short)850395146;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_104;
				case 7:
					goto IL_210;
				case 8:
					goto IL_226;
				case 9:
				{
					if (!fixtureNames_0.IsOnLeftSide())
					{
						goto IL_228;
					}
					num = (short)379778043;
					short num3 = num;
					num = (short)579335163;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C9;
					default:
						num = (short)433389568;
						if (num == 0)
						{
						}
						num = (short)241106951;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					standardTypes_ = StandardTypes.Std2xThru;
					num = (short)1967259649;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					standardTypes = StandardTypes.Std2xThru;
					break;
				case 12:
					goto IL_24F;
				default:
					goto IL_129;
				}
				standardTypes_ = standardTypes;
				num = (short)205324294;
				num2 = (int)((IntPtr)num);
				continue;
				IL_C9:
				num = (short)510722048;
				num2 = (int)((IntPtr)num);
				continue;
				IL_104:
				fixtureSingleEndedThruStandard = (this.method_42(fixtureNames_0, standardTypes_) as FixtureSingleEndedThruStandard);
				num = (short)424411139;
				num2 = (int)((IntPtr)num);
				continue;
				IL_129:
				if (!this.theAFR.IsUseStdNPortsFixture)
				{
					num = (short)755761164;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)410714114;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_210:
			ImpedanceProfile impedanceProfile_Thru = base.GetImpedanceProfile_Thru(fixtureSingleEndedThruStandard, fixtureNames_0);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Thru
			};
			IL_226:
			return null;
			IL_228:
			num = (short)114884609;
			if (num == 0)
			{
			}
			ImpedanceProfile impedanceProfile_Thru2 = base.GetImpedanceProfile_Thru(fixtureSingleEndedThruStandard, fixtureNames_0);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Thru2
			};
			IL_24F:
			return null;
		}
		}
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x0001CE60 File Offset: 0x0001B060
	public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
	{
		ImpedanceProfile impedanceProfile_FixDut = base.GetImpedanceProfile_FixDut(fixName);
		if (impedanceProfile_FixDut != null)
		{
			short num = (short)1547722856;
			short num2 = num;
			num = (short)2060935272;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1783234561;
				if (num == 0)
				{
				}
				num = (short)1668612096;
				if (num == 0)
				{
				}
				num = (short)714539008;
				return new ImpedanceProfile[]
				{
					impedanceProfile_FixDut
				};
			}
		}
		return null;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x0001CEE0 File Offset: 0x0001B0E0
	public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
	{
		short num = (short)1463926818;
		short num2 = num;
		num = (short)600883234;
		switch (num2 == num)
		{
		default:
		{
			num = (short)1227292672;
			num = (short)778829825;
			if (num == 0)
			{
			}
			num = (short)560070656;
			if (num == 0)
			{
			}
			ImpedanceProfile impedanceProfile_Fixture_Extracted = base.GetImpedanceProfile_Fixture_Extracted(fixName, base.GetTemporaryFilePathOf(fixName, ""), theFarEnd);
			return new ImpedanceProfile[]
			{
				impedanceProfile_Fixture_Extracted
			};
		}
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x0001CF68 File Offset: 0x0001B168
	private FixtureSingleEndedReflectStandard method_40(FixtureNames fixtureNames_0)
	{
		FixtureSingleEndedReflectStandard result;
		for (;;)
		{
			result = null;
			short num = (short)1116536834;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return result;
				case 1:
				{
					result = (this.StdCollection.Find(fixtureNames_0, StandardTypes.StdOpen) as FixtureSingleEndedReflectStandard);
					num = (short)1000153973;
					short num3 = num;
					num = (short)439493493;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return result;
					default:
						num = (short)1754791936;
						if (num == 0)
						{
						}
						num = (short)1997471744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					num = (short)1619394560;
					if (this.StdCollection.Contains(fixtureNames_0, StandardTypes.StdOpen))
					{
						num = (short)455868417;
						if (num == 0)
						{
						}
						num = (short)446627841;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return result;
				}
				break;
			}
		}
		return result;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x0001D048 File Offset: 0x0001B248
	private FixtureSingleEndedReflectStandard method_41(FixtureNames fixtureNames_0)
	{
		FixtureSingleEndedReflectStandard result;
		for (;;)
		{
			result = null;
			short num = (short)107741186;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return result;
				case 1:
				{
					result = (this.StdCollection.Find(fixtureNames_0, StandardTypes.StdShort) as FixtureSingleEndedReflectStandard);
					num = (short)1370051903;
					short num3 = num;
					num = (short)146298175;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return result;
					default:
						num = (short)399966209;
						if (num == 0)
						{
						}
						num = (short)181600256;
						if (num == 0)
						{
						}
						num = (short)1823080448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					num = (short)1417084928;
					if (this.StdCollection.Contains(fixtureNames_0, StandardTypes.StdShort))
					{
						num = (short)1544028161;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return result;
				}
				break;
			}
		}
		return result;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0001D128 File Offset: 0x0001B328
	private FixtureStandard method_42(FixtureNames fixtureNames_0, StandardTypes standardTypes_0)
	{
		FixtureStandard result;
		short num;
		for (;;)
		{
			result = null;
			num = (short)1199964162;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_BC;
				case 1:
				{
					result = this.StdCollection.Find(fixtureNames_0, standardTypes_0);
					num = (short)916569731;
					short num3 = num;
					num = (short)108248707;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_BC;
					default:
						num = (short)2075918336;
						if (num == 0)
						{
						}
						num = (short)510459904;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					num = (short)639107072;
					if (this.StdCollection.Contains(fixtureNames_0, standardTypes_0))
					{
						num = (short)773652481;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return result;
				}
				break;
			}
		}
		IL_BC:
		num = (short)499122177;
		if (num == 0)
		{
		}
		return result;
	}
}
