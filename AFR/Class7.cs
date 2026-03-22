using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using AFR;
using AFR.Data;

// Token: 0x02000003 RID: 3
[ComVisible(false)]
internal class Class7 : AFRDifferentialWorker
{
	// Token: 0x06000007 RID: 7 RVA: 0x000021E4 File Offset: 0x000003E4
	public Class7(AutoFixtureRemoval autoFixtureRemoval_0) : base(autoFixtureRemoval_0)
	{
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002C44 File Offset: 0x00000E44
	public override bool HaveAllStdsLoadedOrMeasured()
	{
		short num = (short)537853961;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				return true;
			case 1:
				if (this.StdFixturedDut.IsUse())
				{
					num = (short)474677249;
					if (num == 0)
					{
					}
					num = (short)302186499;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_77;
			case 2:
			{
				if (num3 < this.StdCollection.Count)
				{
					num = (short)169148427;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1029341335;
				short num4 = num;
				num = (short)356024471;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_C8;
				default:
					num = (short)136314880;
					if (num == 0)
					{
					}
					num = (short)1656094720;
					num = (short)2093547520;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 3:
				num = (short)283705351;
				num2 = (int)((IntPtr)num);
				continue;
			case 4:
			case 5:
				goto IL_C8;
			case 6:
				return false;
			case 7:
				if (!this.StdFixturedDut.IsLoadedOrMeasured)
				{
					num = (short)801898502;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_77;
			case 8:
				num = (short)1603010561;
				num2 = (int)((IntPtr)num);
				continue;
			case 10:
				return false;
			case 11:
				if (!this.StdCollection[num3].IsLoadedOrMeasured)
				{
					num = (short)1520041994;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num3++;
				num = (short)887226373;
				num2 = (int)((IntPtr)num);
				continue;
			}
			if (this.StdFixturedDut != null)
			{
				num = (short)92078088;
				num2 = (int)((IntPtr)num);
				continue;
			}
			IL_77:
			num3 = 0;
			num = (short)1552875524;
			num2 = (int)((IntPtr)num);
			continue;
			IL_C8:
			num = (short)1417216002;
			num2 = (int)((IntPtr)num);
		}
		return true;
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000009 RID: 9 RVA: 0x00002E38 File Offset: 0x00001038
	public override FixtureStandard StdFixturedDut
	{
		get
		{
			short num = (short)2017394690;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)776352209;
					short num3 = num;
					num = (short)732180945;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)838860800;
						if (num == 0)
						{
						}
						break;
					}
					this._stdMultiportFixtureDut = new FixtureDifferentialMultiportStandarnd(FixtureNames.Thru, StandardTypes.StdFixturedDut, this.theAFR.NumOfMeasurementPorts);
					num = (short)1694105600;
					num = (short)1664024577;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					goto IL_BF;
				}
				if (this._stdMultiportFixtureDut != null)
				{
					goto IL_D0;
				}
				num = (short)507969536;
				num2 = (int)((IntPtr)num);
			}
			IL_BF:
			num = (short)1384775681;
			if (num == 0)
			{
			}
			IL_D0:
			return this._stdMultiportFixtureDut;
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002F1C File Offset: 0x0000111C
	public override void LoadStdFixturedDut(string filePath, Action<RemapPortsArgs> funcRemapPorts)
	{
		int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
		if (!this.method_32(filePath, this.StdFixturedDut, funcRemapPorts))
		{
			short num = (short)369580540;
			short num2 = num;
			num = (short)1027103228;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1296236545;
				if (num == 0)
				{
				}
				num = (short)2062352384;
				num = (short)1227161600;
				if (num == 0)
				{
				}
				break;
			}
			return;
		}
		base.CalcFixtureCharsIfAllStandardsMeasured();
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002FA8 File Offset: 0x000011A8
	protected bool method_32(string string_3, FixtureStandard fixtureStandard_0, Action<RemapPortsArgs> action_0)
	{
		short num = (short)775880704;
		switch (num)
		{
		}
		FixtureDifferentialMultiportStandarnd fixtureDifferentialMultiportStandarnd;
		SParameterDataSet sparameterDataSet2;
		for (;;)
		{
			fixtureDifferentialMultiportStandarnd = (fixtureStandard_0 as FixtureDifferentialMultiportStandarnd);
			num = (short)270729224;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				RemapPortsArgs remapPortsArgs;
				switch (num2)
				{
				case 0:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet != null)
					{
						num = (short)1024131074;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F3;
				}
				case 1:
					goto IL_1F3;
				case 2:
				{
					SParameterDataSet sparameterDataSet;
					sparameterDataSet2 = sparameterDataSet;
					num = (short)32768001;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_A3;
				case 4:
					if (remapPortsArgs.IsAborted)
					{
						num = (short)844431369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1884422154;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (action_0 != null)
					{
						num = (short)537001987;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F3;
				case 6:
				{
					SParameterDataSet sparameterDataSet = base.Do_Remap_SE_Dataset(remapPortsArgs);
					num = (short)761135104;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					goto IL_1E6;
				case 8:
				{
					if (fixtureDifferentialMultiportStandarnd != null)
					{
						sparameterDataSet2 = SParameterDataSet.a(string_3, false, false, false);
						num = (short)1753743365;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)5855150;
					short num3 = num;
					num = (short)1813600174;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A3;
					default:
						num = (short)444006400;
						if (num == 0)
						{
						}
						num = (short)110166023;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 9:
					return false;
				case 10:
					if (base.Need_Remap_SE_Dataset(remapPortsArgs))
					{
						num = (short)366018566;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F3;
				}
				break;
				IL_A3:
				num = (short)249561089;
				if (num == 0)
				{
				}
				remapPortsArgs = new RemapPortsArgs();
				remapPortsArgs.OriginalDataset = sparameterDataSet2;
				remapPortsArgs.TargetDataset = fixtureDifferentialMultiportStandarnd;
				action_0(remapPortsArgs);
				num = (short)1383268356;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_1E6:
		num = (short)1069744128;
		return false;
		IL_1F3:
		fixtureDifferentialMultiportStandarnd.fillMultiportThruCollection(sparameterDataSet2);
		fixtureDifferentialMultiportStandarnd.Freq = sparameterDataSet2.a(SParameterFrequencyUnit.MHz);
		fixtureDifferentialMultiportStandarnd.DataState = FixtureStandardDataOption.Loaded;
		fixtureDifferentialMultiportStandarnd.SetLoadedSystemZ0(sparameterDataSet2.w());
		fixtureDifferentialMultiportStandarnd.LoadedFilePath = string_3;
		base.Freqs = fixtureDifferentialMultiportStandarnd.Freq;
		return true;
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000031E4 File Offset: 0x000013E4
	public override void MeasureStdFixturedDut(PnaSession pnaSession_0, params int[] pnaTestPorts)
	{
		short num = (short)840892416;
		switch (num)
		{
		}
		FixtureDifferentialMultiportStandarnd fixtureDifferentialMultiportStandarnd;
		for (;;)
		{
			fixtureDifferentialMultiportStandarnd = (this.StdFixturedDut as FixtureDifferentialMultiportStandarnd);
			num = (short)834469896;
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
						num = (short)708182016;
						num = (short)758448129;
						if (num == 0)
						{
						}
						num = (short)1416626178;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard = new FixtureDifferentialThruStandard(FixtureNames.Thru, StandardTypes.StdFixturedDut);
					int p1positive = pnaTestPorts[4 * num3];
					int p2positive = pnaTestPorts[4 * num3 + 1];
					int p1negative = pnaTestPorts[4 * num3 + 2];
					int p2negative = pnaTestPorts[4 * num3 + 3];
					base.MeasureThruStandard(pnaSession_0, p1positive, p2positive, p1negative, p2negative, fixtureDifferentialThruStandard);
					fixtureDifferentialThruStandard.Length = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.Sdd21);
					fixtureDifferentialMultiportStandarnd.addSEThru(fixtureDifferentialThruStandard);
					num = (short)862126086;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					goto IL_23A;
				case 2:
					goto IL_250;
				case 3:
					goto IL_B2;
				case 4:
				case 9:
					num = (short)1367539712;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					fixtureDifferentialMultiportStandarnd.Freq = fixtureDifferentialThruStandard.Freq;
					num = (short)1373044746;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					if (num3 == 0)
					{
						num = (short)1713897477;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_21;
				case 7:
					goto IL_245;
				case 8:
				{
					if (fixtureDifferentialMultiportStandarnd != null)
					{
						num = (short)1549926403;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)127130960;
					short num5 = num;
					num = (short)612490576;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_B2;
					default:
						num = (short)818479104;
						if (num == 0)
						{
						}
						num = (short)771096583;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					goto IL_21;
				}
				break;
				IL_21:
				num3++;
				num = (short)1339424772;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B2:
				if (fixtureDifferentialMultiportStandarnd.PortsCount != pnaTestPorts.Length)
				{
					num = (short)581304321;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					int num4 = pnaTestPorts.Length / 4;
					num3 = 0;
					num = (short)337641481;
					num2 = (int)((IntPtr)num);
				}
			}
		}
		IL_23A:
		throw new Exception("FixturedDut's ports number is not right.");
		IL_245:
		throw new Exception("FixturedDut is not multiport differential standard.");
		IL_250:
		fixtureDifferentialMultiportStandarnd.DataState = FixtureStandardDataOption.Measured;
		fixtureDifferentialMultiportStandarnd.LoadedFilePath = "Measured";
		base.CalcFixtureCharsIfAllStandardsMeasured();
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000345C File Offset: 0x0000165C
	protected override void Do_CalculateStandardsLength()
	{
		short num = (short)268763136;
		switch (num)
		{
		default:
		{
			num = (short)1582759943;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int num4;
				FixtureNames[] allMeasuringFixturesNames;
				switch (num2)
				{
				case 0:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (!useFixtureOpenShortStd.UseOpenStd)
					{
						goto IL_1E8;
					}
					num = (short)1665210299;
					short num3 = num;
					num = (short)1211373499;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_157;
					default:
						num = (short)757137408;
						if (num == 0)
						{
						}
						num = (short)913571840;
						num = (short)130678792;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseShortStd)
					{
						num = (short)359530512;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				case 5:
				case 13:
					break;
				case 3:
				{
					FixtureNames fixName;
					double length = this.StdCollection.Find(fixName, StandardTypes.StdOpen).Length;
					double length2 = this.StdCollection.Find(fixName, StandardTypes.StdShort).Length;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					calculatedFixtureCharacteristics.CalculatedFixturelength = (length + length2) / 2.0;
					num = (short)216203266;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				case 12:
					num = (short)720764939;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseShortStd)
					{
						num = (short)664207363;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E8;
				}
				case 7:
					num = (short)536543233;
					if (num == 0)
					{
						goto IL_17F;
					}
					goto IL_17F;
				case 8:
					goto IL_157;
				case 9:
					return;
				case 10:
				{
					FixtureNames fixName;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					calculatedFixtureCharacteristics.CalculatedFixturelength = this.StdCollection.Find(fixName, StandardTypes.StdOpen).Length;
					num = (short)288423949;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 11:
				{
					if (num4 >= allMeasuringFixturesNames.Length)
					{
						num = (short)708444169;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixName = allMeasuringFixturesNames[num4];
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixName];
					UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixName];
					num = (short)1872560128;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					goto IL_32D;
				case 15:
				{
					UseFixtureOpenShortStd useFixtureOpenShortStd;
					if (useFixtureOpenShortStd.UseOpenStd)
					{
						num = (short)1658257418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1518731265;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				{
					FixtureNames fixName;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					calculatedFixtureCharacteristics.CalculatedFixturelength = this.StdCollection.Find(fixName, StandardTypes.StdShort).Length;
					num = (short)1163788293;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_17F;
				}
				num4++;
				num = (short)1804599300;
				num2 = (int)((IntPtr)num);
				continue;
				IL_157:
				num = (short)1332412422;
				num2 = (int)((IntPtr)num);
				continue;
				IL_17F:
				if (this.theAFR.IsUseStdNPortsFixture)
				{
					num = (short)1463287822;
					num2 = (int)((IntPtr)num);
					continue;
				}
				allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				num4 = 0;
				num = (short)1031208972;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1E8:
				num = (short)634978319;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_32D:
			base.DoCalculateNPortsThruLength();
			return;
		}
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000379C File Offset: 0x0000199C
	public override CharacterizationMethod GetCharacterizationMethod()
	{
		short num = (short)650991586;
		short num2 = num;
		num = (short)1734498274;
		switch (num2 == num)
		{
		default:
			num = (short)402456577;
			if (num == 0)
			{
			}
			num = (short)1601765376;
			num = (short)1388118016;
			if (num == 0)
			{
			}
			return CharacterizationMethod.FixN_RxN;
		}
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00003808 File Offset: 0x00001A08
	protected override void Characterize_ReflectsA1B16()
	{
		short num = (short)2008875008;
		switch (num)
		{
		}
		for (;;)
		{
			FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
			int num2 = 0;
			num = (short)527302664;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					FixtureNames fixtureNames;
					this.method_39(fixtureNames);
					num = (short)1418330118;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					num = (short)1302986752;
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)980418560;
						num3 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixtureNames;
					FixtureDifferentialReflectStandard openStd = this.method_33(fixtureNames);
					FixtureDifferentialReflectStandard shortStd = this.method_34(fixtureNames);
					List<Complex[]> list = base.Characterize_Reflects(fixtureNames, openStd, shortStd);
					DifferentialFixtureData differentialFixtureData = base.ExtractedFixturesData[fixtureNames];
					num = (short)351076356;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					goto IL_DC;
				case 3:
					return;
				case 4:
				{
					FixtureNames fixtureNames;
					if (fixtureNames.IsOnLeftSide())
					{
						num = (short)1069875209;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1881092842;
					short num4 = num;
					num = (short)753611498;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_F9;
					default:
					{
						num = (short)1402863616;
						if (num == 0)
						{
						}
						List<Complex[]> list;
						DifferentialFixtureData differentialFixtureData;
						differentialFixtureData.Sdd11 = list[3];
						differentialFixtureData.Sdd12 = list[2];
						differentialFixtureData.Sdd21 = list[1];
						differentialFixtureData.Sdd22 = list[0];
						differentialFixtureData.Scc11 = list[7];
						differentialFixtureData.Scc12 = list[6];
						differentialFixtureData.Scc21 = list[5];
						differentialFixtureData.Scc22 = list[4];
						num = (short)1719664647;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 5:
				{
					if (num2 >= allMeasuringFixturesNames.Length)
					{
						goto IL_F9;
					}
					FixtureNames fixtureNames = allMeasuringFixturesNames[num2];
					num = (short)2022375425;
					num3 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				case 7:
				case 10:
					num2++;
					num = (short)1494155266;
					num3 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)860356609;
					if (num == 0)
					{
						goto IL_DC;
					}
					goto IL_DC;
				case 9:
				{
					List<Complex[]> list;
					DifferentialFixtureData differentialFixtureData;
					differentialFixtureData.Sdd11 = list[0];
					differentialFixtureData.Sdd12 = list[1];
					differentialFixtureData.Sdd21 = list[2];
					differentialFixtureData.Sdd22 = list[3];
					differentialFixtureData.Scc11 = list[4];
					differentialFixtureData.Scc12 = list[5];
					differentialFixtureData.Scc21 = list[6];
					differentialFixtureData.Scc22 = list[7];
					num = (short)1133314058;
					num3 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_DC:
				num = (short)1036582917;
				num3 = (int)((IntPtr)num);
				continue;
				IL_F9:
				num = (short)1103036419;
				num3 = (int)((IntPtr)num);
			}
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00003B08 File Offset: 0x00001D08
	public override bool IsLargeGatingSpanApplicable()
	{
		short num = (short)39976965;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.method_36() != CharacterizationMethod.FixAB_OneThruEquIL)
				{
					num = (short)1814757380;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			case 1:
				if (this.method_36() != CharacterizationMethod.FixAB_OneThruPrpIL)
				{
					num = (short)832831494;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			case 2:
				goto IL_158;
			case 3:
				if (this.method_36() != CharacterizationMethod.FixAB_TwoThruEquIL)
				{
					num = (short)1803747330;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
			case 4:
			{
				num = (short)1912564964;
				short num3 = num;
				num = (short)150498532;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)541392896;
					if (num == 0)
					{
					}
					num = (short)1409744897;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 6:
				num = (short)253952003;
				num2 = (int)((IntPtr)num);
				continue;
			case 7:
				num = (short)765853697;
				if (num == 0)
				{
				}
				num = (short)1655439360;
				num2 = (int)((IntPtr)num);
				continue;
			}
			if (!UserSettings.Instance.Tweaks.IsFineTuningEnabled)
			{
				return false;
			}
			num = (short)572588032;
			num = (short)836567047;
			num2 = (int)((IntPtr)num);
		}
		IL_158:
		return this.method_36() == CharacterizationMethod.FixAB_TwoThruPrpIL;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00003C7C File Offset: 0x00001E7C
	protected override void Characterize_ReplaceS11AS22B()
	{
		short num = (short)924844032;
		switch (num)
		{
		default:
		{
			num = (short)60227618;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				DifferentialFixtureData differentialFixtureData;
				double[] freq;
				DifferentialFixtureData differentialFixtureData2;
				int num6;
				FixtureDifferentialMultiportStandarnd stdMultiportFixtureDut;
				CharacterizeUsingThruArgs characterizeUsingThruArgs;
				double fixAGate;
				double fixBGate;
				ImpedanceProfile impedanceProfile7;
				ImpedanceProfile impedanceProfile8;
				Complex[] sdd;
				Complex[] sdd2;
				Complex[] sdd3;
				Complex[] sdd4;
				Complex[] scc;
				Complex[] scc2;
				Complex[] scc3;
				Complex[] scc4;
				ImpedanceProfile impedanceProfile11;
				ImpedanceProfile impedanceProfile12;
				switch (num2)
				{
				case 0:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)2052587534;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E77;
				case 1:
				{
					double systemZ;
					ImpedanceProfile impedanceProfile;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_D1S4_FDUT_FA_PortS4 = (this.theAFR.IsBandLimitedDevice ? systemZ : impedanceProfile.YData.Last<double>());
					double num3 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(freq, differentialFixtureData2.S_D1S4_22, differentialFixtureData2.S_D1S4_12, num3);
					num = (short)54198295;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				{
					double systemZ2;
					ImpedanceProfile impedanceProfile3;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_D1S2_FDUT_FA_PortS2 = (this.theAFR.IsBandLimitedDevice ? systemZ2 : impedanceProfile3.YData.Last<double>());
					double num4 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(freq, differentialFixtureData2.S_D1S2_22, differentialFixtureData2.S_D1S2_12, num4);
					num = (short)904134669;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_E77;
				case 4:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)304283685;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BD;
				case 5:
				{
					double num5;
					ImpedanceProfile impedanceProfile5;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S3D2_FDUT_FA_PortD2 = (this.theAFR.IsBandLimitedDevice ? num5 : impedanceProfile5.YData.Last<double>());
					double systemZ3 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(freq, differentialFixtureData2.S_S3D2_22, differentialFixtureData2.S_S3D2_12, systemZ3);
					num = (short)356319253;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					num = (short)115539985;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					int fixStandardsCount;
					if (num6 >= fixStandardsCount)
					{
						num = (short)1703870475;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard = stdMultiportFixtureDut.getStandardByIndex(num6) as FixtureDifferentialThruStandard;
					num = (short)1069482024;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
					goto IL_C73;
				case 9:
					num = (short)176881692;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					if (UserSettings.Instance.Tweaks.ModeConversionOn)
					{
						num = (short)698220553;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_42C;
				case 11:
					return;
				case 12:
					num = (short)1293287424;
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)958464029;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C73;
				case 13:
				{
					double num4;
					ImpedanceProfile impedanceProfile4;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_D1S2_FDUT_FB_PortD1 = (this.theAFR.IsBandLimitedDevice ? num4 : impedanceProfile4.YData.Last<double>());
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					Tuple<Complex[], Complex[]> tuple = AFRWorker.Characterize_S11AS22B(freq, fixtureDifferentialThruStandard.S_D1S4_11, fixtureDifferentialThruStandard.S_D1S4_12, fixtureDifferentialThruStandard.S_D1S4_21, fixtureDifferentialThruStandard.S_D1S4_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
					differentialFixtureData.S_D1S4_11 = tuple.Item1;
					differentialFixtureData2.S_D1S4_22 = tuple.Item2;
					double systemZ = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(freq, differentialFixtureData.S_D1S4_11, differentialFixtureData.S_D1S4_21, systemZ);
					num = (short)881655809;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZDiff0, impedanceProfile7.YData.Last<double>(), differentialFixtureData.Sdd11, differentialFixtureData.Sdd12, differentialFixtureData.Sdd21, differentialFixtureData.Sdd22);
					AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZDiff0, impedanceProfile8.YData.Last<double>(), differentialFixtureData2.Sdd11, differentialFixtureData2.Sdd12, differentialFixtureData2.Sdd21, differentialFixtureData2.Sdd22);
					num = (short)1155268611;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					return;
				case 16:
				{
					double num7;
					ImpedanceProfile impedanceProfile9;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S1D2_FDUT_FA_PortD2 = (this.theAFR.IsBandLimitedDevice ? num7 : impedanceProfile9.YData.Last<double>());
					double systemZ4 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile10 = base.Transform2Impedance(freq, differentialFixtureData2.S_S1D2_22, differentialFixtureData2.S_S1D2_12, systemZ4);
					num = (short)38338596;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 17:
				{
					string value;
					FixtureNames fixName;
					if (!Enum.TryParse<FixtureNames>(value, out fixName))
					{
						num = (short)1433927712;
						num2 = (int)((IntPtr)num);
						continue;
					}
					FixtureNames fixName2;
					differentialFixtureData = base.ExtractedFixturesData[fixName2];
					differentialFixtureData2 = base.ExtractedFixturesData[fixName];
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					freq = fixtureDifferentialThruStandard.Freq;
					sdd = fixtureDifferentialThruStandard.Sdd11;
					sdd2 = fixtureDifferentialThruStandard.Sdd12;
					sdd3 = fixtureDifferentialThruStandard.Sdd21;
					sdd4 = fixtureDifferentialThruStandard.Sdd22;
					scc = fixtureDifferentialThruStandard.Scc11;
					scc2 = fixtureDifferentialThruStandard.Scc12;
					scc3 = fixtureDifferentialThruStandard.Scc21;
					scc4 = fixtureDifferentialThruStandard.Scc22;
					fixAGate = this.theAFR.method_15(differentialFixtureData.FixtureName).GateS11Stop / 2.0;
					fixBGate = this.theAFR.method_15(differentialFixtureData2.FixtureName).GateS11Stop / 2.0;
					goto IL_6E0;
				}
				case 18:
					num = (short)975110163;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
				{
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					if (fixtureDifferentialThruStandard.S_D1S2_11 != null)
					{
						num = (short)352387110;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_42C;
				}
				case 20:
					return;
				case 21:
				{
					double systemZ3;
					ImpedanceProfile impedanceProfile6;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_S3D2_FDUT_FB_PortS3 = (this.theAFR.IsBandLimitedDevice ? systemZ3 : impedanceProfile6.YData.Last<double>());
					num = (short)2036727843;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 22:
					goto IL_742;
				case 23:
				{
					double num3;
					ImpedanceProfile impedanceProfile2;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_D1S4_FDUT_FB_PortD1 = (this.theAFR.IsBandLimitedDevice ? num3 : impedanceProfile2.YData.Last<double>());
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					Tuple<Complex[], Complex[]> tuple2 = AFRWorker.Characterize_S11AS22B(freq, fixtureDifferentialThruStandard.S_S1D2_11, fixtureDifferentialThruStandard.S_S1D2_12, fixtureDifferentialThruStandard.S_S1D2_21, fixtureDifferentialThruStandard.S_S1D2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
					differentialFixtureData.S_S1D2_11 = tuple2.Item1;
					differentialFixtureData2.S_S1D2_22 = tuple2.Item2;
					double num7 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile9 = base.Transform2Impedance(freq, differentialFixtureData.S_S1D2_11, differentialFixtureData.S_S1D2_21, num7);
					num = (short)1200095248;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 24:
				{
					num = (short)1438253057;
					if (num == 0)
					{
					}
					CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_38(differentialFixtureData.FixtureName);
					CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.method_38(differentialFixtureData2.FixtureName);
					fixAGate = characterizeUsingThruArgs2.FixAGate;
					fixBGate = characterizeUsingThruArgs3.FixBGate;
					num = (short)2133590058;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 25:
					num = (short)1967521822;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
				{
					if (stdMultiportFixtureDut == null)
					{
						num = (short)1724776463;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int fixStandardsCount = stdMultiportFixtureDut.FixStandardsCount;
					num6 = 0;
					num = (short)1630470185;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 27:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						num = (short)321912865;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_742;
				case 28:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)1756299289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_42C;
				case 29:
				{
					num = (short)337104675;
					short num8 = num;
					num = (short)423350051;
					switch ((num8 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_6E0;
					default:
						num = (short)1510801408;
						if (num == 0)
						{
						}
						AFRWorker.PortZ2Transform(impedanceProfile7.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZDiff0, differentialFixtureData.Sdd11, differentialFixtureData.Sdd12, differentialFixtureData.Sdd21, differentialFixtureData.Sdd22);
						AFRWorker.PortZ1Transform(impedanceProfile8.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZDiff0, differentialFixtureData2.Sdd11, differentialFixtureData2.Sdd12, differentialFixtureData2.Sdd21, differentialFixtureData2.Sdd22);
						this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZDiffFDUT = impedanceProfile7.YData.Last<double>();
						this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZDiffFDUT = impedanceProfile8.YData.Last<double>();
						num = (short)1041367048;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 30:
					if (differentialFixtureData.S_D1S2_11 != null)
					{
						num = (short)1453064210;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_42C;
				case 31:
				case 41:
					num = (short)136577031;
					num2 = (int)((IntPtr)num);
					continue;
				case 32:
					return;
				case 33:
					AFRWorker.PortZ2Transform(impedanceProfile11.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZComn0, differentialFixtureData.Scc11, differentialFixtureData.Scc12, differentialFixtureData.Scc21, differentialFixtureData.Scc22);
					AFRWorker.PortZ1Transform(impedanceProfile12.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZComn0, differentialFixtureData2.Scc11, differentialFixtureData2.Scc12, differentialFixtureData2.Scc21, differentialFixtureData2.Scc22);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZComFDUT = impedanceProfile11.YData.Last<double>();
					this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZComFDUT = impedanceProfile12.YData.Last<double>();
					num = (short)869335062;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					goto IL_447;
				case 35:
					goto IL_42C;
				case 36:
				{
					double systemZ4;
					ImpedanceProfile impedanceProfile10;
					this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_S1D2_FDUT_FB_PortS1 = (this.theAFR.IsBandLimitedDevice ? systemZ4 : impedanceProfile10.YData.Last<double>());
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					Tuple<Complex[], Complex[]> tuple3 = AFRWorker.Characterize_S11AS22B(freq, fixtureDifferentialThruStandard.S_S3D2_11, fixtureDifferentialThruStandard.S_S3D2_12, fixtureDifferentialThruStandard.S_S3D2_21, fixtureDifferentialThruStandard.S_S3D2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
					differentialFixtureData.S_S3D2_11 = tuple3.Item1;
					differentialFixtureData2.S_S3D2_22 = tuple3.Item2;
					double num5 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(freq, differentialFixtureData.S_S3D2_11, differentialFixtureData.S_S3D2_21, num5);
					num = (short)2116157445;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 37:
					AFRWorker.PortZ2Transform(this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZComn0, impedanceProfile11.YData.Last<double>(), differentialFixtureData.Scc11, differentialFixtureData.Scc12, differentialFixtureData.Scc21, differentialFixtureData.Scc22);
					AFRWorker.PortZ1Transform(this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZComn0, impedanceProfile12.YData.Last<double>(), differentialFixtureData2.Scc11, differentialFixtureData2.Scc12, differentialFixtureData2.Scc21, differentialFixtureData2.Scc22);
					num = (short)1448149031;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
				{
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
					Tuple<Complex[], Complex[]> tuple4 = AFRWorker.Characterize_S11AS22B(freq, fixtureDifferentialThruStandard.S_D1S2_11, fixtureDifferentialThruStandard.S_D1S2_12, fixtureDifferentialThruStandard.S_D1S2_21, fixtureDifferentialThruStandard.S_D1S2_22, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
					differentialFixtureData.S_D1S2_11 = tuple4.Item1;
					differentialFixtureData2.S_D1S2_22 = tuple4.Item2;
					double systemZ2 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(freq, differentialFixtureData.S_D1S2_11, differentialFixtureData.S_D1S2_21, systemZ2);
					num = (short)911867906;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 39:
					goto IL_1BD;
				case 40:
				{
					string value2 = string.Format("FixtureA{0}", num6 + 1);
					string value = string.Format("FixtureB{0}", num6 + 1);
					FixtureNames fixName2;
					if (Enum.TryParse<FixtureNames>(value2, out fixName2))
					{
						num = (short)2019688454;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 42:
					break;
				case 43:
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)1567227928;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_447;
				}
				characterizeUsingThruArgs = this.method_38(differentialFixtureData.FixtureName);
				characterizeUsingThruArgs.IsFixturedDUT = true;
				characterizeUsingThruArgs.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs.Success = differentialFixtureData.S_DD_Success;
				characterizeUsingThruArgs.SuccessN = differentialFixtureData.S_DD_SuccessN;
				characterizeUsingThruArgs.Gamma = differentialFixtureData.S_DD_Gamma;
				characterizeUsingThruArgs.GammaN = differentialFixtureData.S_DD_GammaN;
				Tuple<Complex[], Complex[]> tuple5 = AFRWorker.Characterize_S11AS22B(freq, sdd, sdd2, sdd3, sdd4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs);
				impedanceProfile7 = base.Transform2Impedance(freq, tuple5.Item1, differentialFixtureData.Sdd21, 2.0 * this.theAFR.SystemZ0);
				impedanceProfile8 = base.Transform2Impedance(freq, tuple5.Item2, differentialFixtureData2.Sdd12, 2.0 * this.theAFR.SystemZ0);
				num = (short)893583360;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1BD:
				Tuple<Complex[], Complex[]> tuple6;
				differentialFixtureData.Scc11 = tuple6.Item1;
				differentialFixtureData2.Scc22 = tuple6.Item2;
				num = (short)518520859;
				num2 = (int)((IntPtr)num);
				continue;
				IL_42C:
				num6++;
				num = (short)2004942879;
				num2 = (int)((IntPtr)num);
				continue;
				IL_447:
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					num = (short)229572628;
					num2 = (int)((IntPtr)num);
					continue;
				}
				stdMultiportFixtureDut = this._stdMultiportFixtureDut;
				num = (short)828112922;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6E0:
				num = (short)368246827;
				num2 = (int)((IntPtr)num);
				continue;
				IL_742:
				num = (short)1037172746;
				num2 = (int)((IntPtr)num);
				continue;
				IL_C73:
				CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.method_38(differentialFixtureData.FixtureName);
				characterizeUsingThruArgs4.IsFixturedDUT = true;
				characterizeUsingThruArgs4.IsGammaExtractionOnly = false;
				characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				tuple6 = AFRWorker.Characterize_S11AS22B(freq, scc, scc2, scc3, scc4, fixAGate, fixBGate, true, this.theAFR.IsBandLimitedDevice, base.GatingTransformMode, characterizeUsingThruArgs4);
				impedanceProfile11 = base.Transform2Impedance(freq, tuple6.Item1, differentialFixtureData.Scc21, this.theAFR.SystemZ0 / 2.0);
				impedanceProfile12 = base.Transform2Impedance(freq, tuple6.Item2, differentialFixtureData2.Scc12, this.theAFR.SystemZ0 / 2.0);
				num = (short)820117508;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E77:
				differentialFixtureData.Sdd11 = tuple5.Item1;
				differentialFixtureData2.Sdd22 = tuple5.Item2;
				num = (short)1735720972;
				num2 = (int)((IntPtr)num);
			}
			return;
		}
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00004D14 File Offset: 0x00002F14
	public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredStd(FixtureNames fixName)
	{
		short num = (short)842399747;
		int num2 = (int)((IntPtr)num);
		FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard;
		FixtureDifferentialReflectStandard fixtureDifferentialReflectStandard2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (fixtureDifferentialReflectStandard == null)
				{
					num = (short)1083244546;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_121;
			case 1:
			{
				if (fixtureDifferentialReflectStandard2 != null)
				{
					goto IL_121;
				}
				num = (short)1597522884;
				short num3 = num;
				num = (short)1362838468;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_68;
				default:
					num = (short)106102785;
					if (num == 0)
					{
					}
					num = (short)473890816;
					if (num == 0)
					{
					}
					num = (short)673841156;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 2:
				goto IL_12B;
			case 4:
				num = (short)1761017856;
				num2 = (int)((IntPtr)num);
				continue;
			case 5:
				goto IL_141;
			}
			if (this.theAFR.IsUseStdNPortsFixture)
			{
				num = (short)1906638853;
				num2 = (int)((IntPtr)num);
				continue;
			}
			num = (short)916783104;
			fixtureDifferentialReflectStandard2 = this.method_33(fixName);
			fixtureDifferentialReflectStandard = this.method_34(fixName);
			IL_68:
			num = (short)1418461185;
			num2 = (int)((IntPtr)num);
		}
		IL_121:
		return base.GetImpedanceProfile_Std_OpenOrShort(fixName, fixtureDifferentialReflectStandard2, fixtureDifferentialReflectStandard);
		IL_12B:
		throw new Exception(string.Format("{0} need at least one OPEN or SHORT measured.", fixName.ToDisplayName()));
		IL_141:
		return this.method_35(fixName);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00004E6C File Offset: 0x0000306C
	public override ImpedanceProfile[] Get_ImpedanceProfile_MeasuredFixtureDut(FixtureNames fixName)
	{
		short num = (short)1626910882;
		short num2 = num;
		num = (short)669560994;
		switch (num2 == num)
		{
		default:
			num = (short)208076801;
			if (num == 0)
			{
			}
			num = (short)1606090752;
			num = (short)436535296;
			if (num == 0)
			{
			}
			return base.GetImpedanceProfile_FixtureDut(fixName);
		}
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00004EDC File Offset: 0x000030DC
	public override ImpedanceProfile[] Get_ImpedanceProfile_ExtractedFixture(FixtureNames fixName, bool theFarEnd)
	{
		short num = (short)223150846;
		short num2 = num;
		num = (short)371000062;
		switch (num2 == num)
		{
		default:
			num = (short)1267466241;
			if (num == 0)
			{
			}
			num = (short)253034496;
			num = (short)591396864;
			if (num == 0)
			{
			}
			return base.GetImpedanceProfile_Fix_Extracted(fixName, base.GetTemporaryFilePathOf(fixName, ""), theFarEnd);
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00004F5C File Offset: 0x0000315C
	private FixtureDifferentialReflectStandard method_33(FixtureNames fixtureNames_0)
	{
		FixtureDifferentialReflectStandard result;
		for (;;)
		{
			short num = (short)1315766272;
			result = null;
			num = (short)671023106;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					for (;;)
					{
						num = (short)1569190947;
						short num3 = num;
						num = (short)1539830819;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_5C;
						}
					}
					IL_5C:
					num = (short)338362368;
					if (num == 0)
					{
					}
					num = (short)419430401;
					if (num == 0)
					{
					}
					result = (this.StdCollection.Find(fixtureNames_0, StandardTypes.StdOpen) as FixtureDifferentialReflectStandard);
					num = (short)1303773185;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					return result;
				case 2:
					if (this.StdCollection.Contains(fixtureNames_0, StandardTypes.StdOpen))
					{
						num = (short)1008140288;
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

	// Token: 0x06000016 RID: 22 RVA: 0x0000503C File Offset: 0x0000323C
	private FixtureDifferentialReflectStandard method_34(FixtureNames fixtureNames_0)
	{
		FixtureDifferentialReflectStandard result;
		for (;;)
		{
			short num = (short)1158414336;
			result = null;
			num = (short)305070082;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					for (;;)
					{
						num = (short)1474820549;
						short num3 = num;
						num = (short)1684863429;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_5C;
						}
					}
					IL_5C:
					num = (short)990445569;
					if (num == 0)
					{
					}
					num = (short)1840840704;
					if (num == 0)
					{
					}
					result = (this.StdCollection.Find(fixtureNames_0, StandardTypes.StdShort) as FixtureDifferentialReflectStandard);
					num = (short)2016018433;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					return result;
				case 2:
					if (this.StdCollection.Contains(fixtureNames_0, StandardTypes.StdShort))
					{
						num = (short)1776746496;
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

	// Token: 0x06000017 RID: 23 RVA: 0x0000511C File Offset: 0x0000331C
	private ImpedanceProfile[] method_35(FixtureNames fixtureNames_0)
	{
		short num = (short)1549664264;
		int num2 = (int)((IntPtr)num);
		FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
		for (;;)
		{
			StandardTypes standardTypes;
			StandardTypes standardTypes_;
			switch (num2)
			{
			case 0:
				standardTypes = StandardTypes.Std2nd2xThru;
				goto IL_15F;
			case 1:
				standardTypes = StandardTypes.Std2xThru;
				goto IL_15F;
			case 2:
				if (!this.theAFR.CorrectLength)
				{
					num = (short)1941962756;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 3:
			{
				num = (short)1787416393;
				short num3 = num;
				num = (short)314363721;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_C6;
				}
				goto Block_4;
			}
			case 4:
				num = (short)824442881;
				if (num == 0)
				{
				}
				standardTypes_ = StandardTypes.Std2xThru;
				num = (short)611254281;
				num2 = (int)((IntPtr)num);
				continue;
			case 5:
				goto IL_C6;
			case 6:
				num = (short)845348864;
				num2 = (int)((IntPtr)num);
				continue;
			case 7:
				goto IL_1D0;
			case 8:
				goto IL_6E;
			case 9:
				break;
			case 10:
				if (!fixtureNames_0.IsOnLeftSide())
				{
					num = (short)139591686;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1530200065;
				num2 = (int)((IntPtr)num);
				continue;
			default:
				goto IL_6E;
			}
			fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, standardTypes_) as FixtureDifferentialThruStandard);
			num = (short)502792197;
			num2 = (int)((IntPtr)num);
			continue;
			IL_6E:
			if (!this.theAFR.IsUseStdNPortsFixture)
			{
				num = (short)670892039;
				num2 = (int)((IntPtr)num);
				continue;
			}
			num = (short)129499136;
			num = (short)1556742154;
			num2 = (int)((IntPtr)num);
			continue;
			IL_C6:
			if (fixtureDifferentialThruStandard == null)
			{
				num = (short)917110787;
				num2 = (int)((IntPtr)num);
				continue;
			}
			goto IL_1C0;
			IL_15F:
			standardTypes_ = standardTypes;
			num = (short)566362114;
			num2 = (int)((IntPtr)num);
		}
		Block_4:
		num = (short)455606272;
		if (num == 0)
		{
		}
		return null;
		IL_1C0:
		fixtureNames_0.IsOnLeftSide();
		return base.GetImpedanceProfile_Thru(fixtureNames_0, fixtureDifferentialThruStandard);
		IL_1D0:
		return null;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000052FC File Offset: 0x000034FC
	public CharacterizationMethod method_36()
	{
		short num = (short)568393729;
		if (num == 0)
		{
		}
		num = (short)1284964362;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num = (short)1144389644;
				num2 = (int)((IntPtr)num);
				continue;
			case 1:
				num = (short)1953824776;
				num2 = (int)((IntPtr)num);
				continue;
			case 2:
				if (Math.Abs(this.theAFR.EditedFixtureALength - this.theAFR.EditedFixtureBLength) <= 5E-324)
				{
					num = (short)354549767;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_OneThruPrpIL;
			case 3:
				if (Math.Abs(this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures) <= 5E-324)
				{
					num = (short)1491730436;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_OneThruPrpIL;
			case 4:
				return CharacterizationMethod.FixAB_OneThruEquIL;
			case 5:
				num = (short)1234960393;
				num2 = (int)((IntPtr)num);
				continue;
			case 6:
				num = (short)100728851;
				num2 = (int)((IntPtr)num);
				continue;
			case 7:
				num = (short)1713176579;
				num2 = (int)((IntPtr)num);
				continue;
			case 8:
			{
				num = (short)849717107;
				short num3 = num;
				num = (short)183805811;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_69;
				default:
					num = (short)1351352320;
					if (num == 0)
					{
					}
					if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
					{
						num = (short)942276619;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_EB;
				}
				break;
			}
			case 9:
				if (this.theAFR.UseStdSecond2XThru)
				{
					num = (short)249430016;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.Unknown;
			case 10:
				goto IL_127;
			case 11:
				return CharacterizationMethod.FixAB_OneThruEquIL;
			case 12:
				if (this.theAFR.IsZeroThruBetweenLeftRightFixtures)
				{
					num = (short)1646592013;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.FixAB_TwoThruPrpIL;
			case 13:
				return CharacterizationMethod.FixAB_TwoThruEquIL;
			case 14:
				if (!this.theAFR.CorrectLength)
				{
					num = (short)217513985;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_EB;
			case 15:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)769916934;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			case 16:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)834338821;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return CharacterizationMethod.Unknown;
			case 17:
				return CharacterizationMethod.Unknown;
			case 18:
				num = (short)533463040;
				goto IL_69;
			case 19:
				if (!this.theAFR.UseStdSecond2XThru)
				{
					num = (short)1720582162;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			default:
				goto IL_127;
			}
			num = (short)263716880;
			num2 = (int)((IntPtr)num);
			continue;
			IL_69:
			num = (short)1934229518;
			num2 = (int)((IntPtr)num);
			continue;
			IL_EB:
			num = (short)1431568386;
			num2 = (int)((IntPtr)num);
			continue;
			IL_127:
			if (!this.theAFR.IsMultiFixturesCharacterization)
			{
				num = (short)709558289;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				num = (short)164429839;
				num2 = (int)((IntPtr)num);
			}
		}
		return CharacterizationMethod.FixAB_OneThruPrpIL;
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00005634 File Offset: 0x00003834
	private CharacterizeUsingThruArgs method_37(FixtureNames fixtureNames_0)
	{
		short num = (short)1936392192;
		switch (num)
		{
		}
		FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
		double num5;
		double editedFixtureLength;
		double fixAGate;
		double editedFixtureLength2;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard2 = this.method_48(fixtureNames_0 + 1, stdType) as FixtureDifferentialThruStandard;
			num = (short)653590533;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics2;
				double num4;
				switch (num2)
				{
				case 0:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					if (calculatedFixtureCharacteristics.GatingChanged)
					{
						num = (short)26935302;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5E;
				}
				case 1:
					num = (short)1647575040;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					num = (short)1864826881;
					if (num == 0)
					{
					}
					if (calculatedFixtureCharacteristics2 != null)
					{
						num = (short)576782347;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2BB;
				case 3:
					num = (short)38862858;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_5E;
				case 5:
					if (fixtureDifferentialThruStandard != null)
					{
						num = (short)1284505603;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2B9;
				case 6:
				{
					num = (short)2097091992;
					short num3 = num;
					num = (short)1040782744;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_5E;
					default:
					{
						num = (short)1302790144;
						if (num == 0)
						{
						}
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						num4 = calculatedFixtureCharacteristics.GateStopA11 / 2.0;
						num = (short)1161887748;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 7:
					goto IL_2BB;
				case 8:
					num = (short)1715208192;
					num5 = calculatedFixtureCharacteristics2.GateStopA11 / 2.0;
					num = (short)2144731143;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_2B9;
				case 10:
				{
					if (fixtureDifferentialThruStandard2 == null)
					{
						num = (short)703922185;
						num2 = (int)((IntPtr)num);
						continue;
					}
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixtureNames_0];
					editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
					num4 = editedFixtureLength;
					num = (short)582221836;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					num = (short)841678861;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					if (calculatedFixtureCharacteristics != null)
					{
						num = (short)985530369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5E;
				}
				case 13:
					if (calculatedFixtureCharacteristics2.GatingChanged)
					{
						num = (short)1372913672;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2BB;
				}
				break;
				IL_5E:
				fixAGate = num4;
				FixtureNames fixName = fixtureNames_0 + 1;
				calculatedFixtureCharacteristics2 = this.theAFR.CalculatedFixtureChars[fixName];
				editedFixtureLength2 = calculatedFixtureCharacteristics2.EditedFixtureLength;
				num5 = editedFixtureLength2;
				num = (short)2023424002;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_2B9:
		return null;
		IL_2BB:
		double fixBGate = num5;
		return new CharacterizeUsingThruArgs
		{
			FreqsMHz = fixtureDifferentialThruStandard.Freq,
			ThruLen = fixtureDifferentialThruStandard.Length,
			FixALen = editedFixtureLength,
			FixAGate = fixAGate,
			FixBLen = editedFixtureLength2,
			FixBGate = fixBGate,
			CorrectMatch = this.theAFR.CorrectMatch,
			IsBandLimitedDevice = this.theAFR.IsBandLimitedDevice,
			GatingTransMode = base.GatingTransformMode
		};
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0000596C File Offset: 0x00003B6C
	private CharacterizeUsingThruArgs method_38(FixtureNames fixtureNames_0)
	{
		short num = (short)864681984;
		switch (num)
		{
		}
		FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
		double editedFixtureLength;
		double num3;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
			for (;;)
			{
				num = (short)1634533376;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)1907687428;
							num2 = (int)((IntPtr)num);
							continue;
						}
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.theAFR.CalculatedFixtureChars[fixtureNames_0];
						editedFixtureLength = calculatedFixtureCharacteristics.EditedFixtureLength;
						num3 = editedFixtureLength;
						num = (short)1689255942;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_115;
					case 2:
					{
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						num3 = calculatedFixtureCharacteristics.GateStopA11 / 2.0;
						num = (short)73924609;
						if (num == 0)
						{
						}
						num = (short)1793064961;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						if (calculatedFixtureCharacteristics.GatingChanged)
						{
							num = (short)1905721346;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_115;
					}
					case 4:
						goto IL_183;
					case 5:
						num = (short)1799159811;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						if (calculatedFixtureCharacteristics != null)
						{
							num = (short)2042626053;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_115;
					}
					}
					goto Block_5;
				}
				IL_115:
				num = (short)853401029;
				short num4 = num;
				num = (short)1777851845;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				case 1:
					goto IL_18E;
				}
				goto Block_6;
			}
			Block_5:;
		}
		Block_6:
		num = (short)1888944128;
		goto IL_18E;
		IL_183:
		return null;
		IL_18E:
		num = (short)1310064640;
		if (num == 0)
		{
		}
		double num5 = num3;
		return new CharacterizeUsingThruArgs
		{
			FreqsMHz = fixtureDifferentialThruStandard.Freq,
			ThruLen = fixtureDifferentialThruStandard.Length,
			FixALen = editedFixtureLength,
			FixAGate = num5,
			FixBLen = editedFixtureLength,
			FixBGate = num5,
			CorrectMatch = this.theAFR.CorrectMatch,
			IsBandLimitedDevice = this.theAFR.IsBandLimitedDevice,
			GatingTransMode = base.GatingTransformMode
		};
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00005B88 File Offset: 0x00003D88
	private void method_39(FixtureNames fixtureNames_0)
	{
		short num;
		for (;;)
		{
			CharacterizationMethod characterizationMethod = this.method_36();
			for (;;)
			{
				IL_12E:
				num = (short)1859715072;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (characterizationMethod == CharacterizationMethod.FixAB_OneThruEquIL)
						{
							num = (short)1399455750;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)673710083;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_179;
					case 2:
						if (characterizationMethod == CharacterizationMethod.FixAB_OneThruPrpIL)
						{
							num = (short)1128923141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1158610951;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (characterizationMethod == CharacterizationMethod.FixAB_TwoThruEquIL)
						{
							num = (short)1737162760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1491927042;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)330063673;
						short num3 = num;
						num = (short)1588223801;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_12E;
						default:
							num = (short)140640256;
							if (num == 0)
							{
							}
							this.method_46(fixtureNames_0);
							this.method_47(fixtureNames_0);
							num = (short)1818951681;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						goto IL_14A;
					case 6:
						goto IL_16A;
					case 7:
						if (characterizationMethod == CharacterizationMethod.FixAB_TwoThruPrpIL)
						{
							num = (short)568590340;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_179;
					case 8:
						goto IL_183;
					}
					goto Block_5;
				}
			}
			Block_5:;
		}
		IL_14A:
		num = (short)1875312641;
		if (num == 0)
		{
		}
		this.method_44(fixtureNames_0);
		this.method_45(fixtureNames_0);
		return;
		IL_16A:
		this.method_40(fixtureNames_0);
		this.method_41(fixtureNames_0);
		return;
		IL_179:
		num = (short)280952832;
		return;
		IL_183:
		this.method_42(fixtureNames_0);
		this.method_43(fixtureNames_0);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00005D28 File Offset: 0x00003F28
	protected void method_40(FixtureNames fixtureNames_0)
	{
		short num = (short)1765670912;
		switch (num)
		{
		default:
		{
			num = (short)811794436;
			int num2 = (int)((IntPtr)num);
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			DifferentialFixtureData differentialFixtureData;
			DifferentialFixtureData differentialFixtureData2;
			for (;;)
			{
				FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
				switch (num2)
				{
				case 0:
					goto IL_57E;
				case 1:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs;
					if (!characterizeUsingThruArgs.IsGammaExtractionOnly)
					{
						num = (short)1444610058;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4A2;
				}
				case 2:
					return;
				case 3:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs;
					if (characterizeUsingThruArgs.Success)
					{
						num = (short)315949061;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4A2;
				}
				case 4:
					goto IL_40C;
				case 5:
				{
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData.Sdd11, differentialFixtureData.Sdd21, 2.0 * this.theAFR.SystemZ0);
					ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData2.Sdd22, differentialFixtureData2.Sdd12, 2.0 * this.theAFR.SystemZ0);
					AFRWorker.PortZ2Transform(impedanceProfile.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].ZDiff0, differentialFixtureData.Sdd11, differentialFixtureData.Sdd12, differentialFixtureData.Sdd21, differentialFixtureData.Sdd22);
					AFRWorker.PortZ1Transform(impedanceProfile2.YData.Last<double>(), this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].ZDiff0, differentialFixtureData2.Sdd11, differentialFixtureData2.Sdd12, differentialFixtureData2.Sdd21, differentialFixtureData2.Sdd22);
					num = (short)774569991;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs;
					if (characterizeUsingThruArgs.IsReflectionExtractionV2)
					{
						num = (short)1019019273;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4A2;
				}
				case 7:
					goto IL_4A2;
				case 8:
					if (fixtureDifferentialThruStandard != null)
					{
						num = (short)1091764236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_57E;
				case 9:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs;
					differentialFixtureData.S_DD_Success = characterizeUsingThruArgs.Success;
					differentialFixtureData.S_DD_SuccessN = characterizeUsingThruArgs.SuccessN;
					differentialFixtureData.S_DD_Gamma = characterizeUsingThruArgs.Gamma;
					differentialFixtureData.S_DD_GammaN = characterizeUsingThruArgs.GammaN;
					differentialFixtureData2.S_DD_Success = characterizeUsingThruArgs.Success;
					differentialFixtureData2.S_DD_SuccessN = characterizeUsingThruArgs.SuccessN;
					differentialFixtureData2.S_DD_Gamma = characterizeUsingThruArgs.Gamma;
					differentialFixtureData2.S_DD_GammaN = characterizeUsingThruArgs.GammaN;
					num = (short)524943361;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
					num = (short)1441595395;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
				{
					num = (short)1033502720;
					if (fixtureDifferentialThruStandard2 == null)
					{
						num = (short)353304576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					base.Freqs = fixtureDifferentialThruStandard.Freq;
					CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_37(fixtureNames_0);
					characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs.IsGammaExtractionOnly = false;
					characterizeUsingThruArgs.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard.Sdd11,
						fixtureDifferentialThruStandard.Sdd12,
						fixtureDifferentialThruStandard.Sdd21,
						fixtureDifferentialThruStandard.Sdd22
					};
					List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
					differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
					differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
					differentialFixtureData.Sdd11 = list[0];
					differentialFixtureData.Sdd12 = list[1];
					differentialFixtureData.Sdd21 = list[2];
					differentialFixtureData.Sdd22 = list[3];
					differentialFixtureData2.Sdd11 = list[4];
					differentialFixtureData2.Sdd12 = list[5];
					differentialFixtureData2.Sdd21 = list[6];
					differentialFixtureData2.Sdd22 = list[7];
					differentialFixtureData.S_DD_ReflectionExtractionV2 = characterizeUsingThruArgs.IsReflectionExtractionV2;
					differentialFixtureData2.S_DD_ReflectionExtractionV2 = characterizeUsingThruArgs.IsReflectionExtractionV2;
					num = (short)1497694214;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
				{
					num = (short)1964311764;
					short num3 = num;
					num = (short)714278100;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)562364416;
						if (num == 0)
						{
						}
						num = (short)539099147;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_40C;
				}
				IL_8C:
				StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
				fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
				fixtureDifferentialThruStandard2 = (this.method_48(fixtureNames_0 + 1, stdType) as FixtureDifferentialThruStandard);
				num = (short)799801352;
				num2 = (int)((IntPtr)num);
				continue;
				IL_40C:
				if (!fixtureNames_0.IsOnRightSide())
				{
					goto IL_8C;
				}
				num = (short)589299714;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_4A2:
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.Scc11,
				fixtureDifferentialThruStandard.Scc12,
				fixtureDifferentialThruStandard.Scc21,
				fixtureDifferentialThruStandard.Scc22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
			differentialFixtureData.Scc11 = list2[0];
			differentialFixtureData.Scc12 = list2[1];
			differentialFixtureData.Scc21 = list2[2];
			differentialFixtureData.Scc22 = list2[3];
			differentialFixtureData2.Scc11 = list2[4];
			differentialFixtureData2.Scc12 = list2[5];
			differentialFixtureData2.Scc21 = list2[6];
			differentialFixtureData2.Scc22 = list2[7];
			return;
			IL_57E:
			num = (short)343867393;
			if (num == 0)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x000062C4 File Offset: 0x000044C4
	protected void method_41(FixtureNames fixtureNames_0)
	{
		short num = (short)2002911232;
		switch (num)
		{
		default:
		{
			num = (short)1569062913;
			int num2 = (int)((IntPtr)num);
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)383067254;
					short num3 = num;
					num = (short)1307845750;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_90;
					}
					goto Block_6;
				}
				case 1:
					num = (short)1607860224;
					goto IL_103;
				case 2:
					return;
				case 3:
					goto IL_1E3;
				case 4:
					if (fixtureDifferentialThruStandard.S_D1S2_21 != null)
					{
						num = (short)1818951683;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9BF;
				case 5:
					if (fixtureDifferentialThruStandard == null)
					{
						num = (short)52887561;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1879048200;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					break;
				case 7:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)635043846;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9BF;
				case 8:
					if (fixtureDifferentialThruStandard.S11 == null)
					{
						num = (short)1193934848;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1771569159;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return;
				default:
					goto IL_103;
				}
				IL_90:
				num = (short)1017053188;
				num2 = (int)((IntPtr)num);
				continue;
				IL_103:
				if (fixtureNames_0.IsOnRightSide())
				{
					num = (short)1949958146;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
					fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
					num = (short)999227393;
					if (num == 0)
					{
					}
					num = (short)693174277;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_6:
			num = (short)272302080;
			if (num == 0)
			{
			}
			return;
			IL_1E3:
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			double num4 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S_D1S2_21);
			characterizeUsingThruArgs.ThruLen = num4;
			characterizeUsingThruArgs.FixALen = num4 / 2.0;
			characterizeUsingThruArgs.FixAGate = num4 / 2.0;
			characterizeUsingThruArgs.FixBLen = characterizeUsingThruArgs.FixALen;
			characterizeUsingThruArgs.FixBGate = characterizeUsingThruArgs.FixAGate;
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_D1S2_11,
				fixtureDifferentialThruStandard.S_D1S2_12,
				fixtureDifferentialThruStandard.S_D1S2_21,
				fixtureDifferentialThruStandard.S_D1S2_22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
			DifferentialFixtureData differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData.S_D1S2_11 = list[0];
			differentialFixtureData.S_D1S2_12 = list[1];
			differentialFixtureData.S_D1S2_21 = list[2];
			differentialFixtureData.S_D1S2_22 = list[3];
			double systemZ = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData.S_D1S2_11, differentialFixtureData.S_D1S2_21, systemZ);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData2.S_D1S2_11 = list[4];
			differentialFixtureData2.S_D1S2_12 = list[5];
			differentialFixtureData2.S_D1S2_21 = list[6];
			differentialFixtureData2.S_D1S2_22 = list[7];
			double refZ = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData2.S_D1S2_22, differentialFixtureData2.S_D1S2_12, refZ);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_D1S2_FB_PortD1 = impedanceProfile2.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			double num5 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S_D1S4_21);
			characterizeUsingThruArgs2.ThruLen = num5;
			characterizeUsingThruArgs2.FixALen = num5 / 2.0;
			characterizeUsingThruArgs2.FixAGate = num5 / 2.0;
			characterizeUsingThruArgs2.FixBLen = characterizeUsingThruArgs2.FixALen;
			characterizeUsingThruArgs2.FixBGate = characterizeUsingThruArgs2.FixAGate;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_D1S4_11,
				fixtureDifferentialThruStandard.S_D1S4_12,
				fixtureDifferentialThruStandard.S_D1S4_21,
				fixtureDifferentialThruStandard.S_D1S4_22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
			DifferentialFixtureData differentialFixtureData3 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData3.S_D1S4_11 = list2[0];
			differentialFixtureData3.S_D1S4_12 = list2[1];
			differentialFixtureData3.S_D1S4_21 = list2[2];
			differentialFixtureData3.S_D1S4_22 = list2[3];
			double systemZ2 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData3.S_D1S4_11, differentialFixtureData3.S_D1S4_21, systemZ2);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S4_FA_PortS4 = impedanceProfile3.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData4 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData4.S_D1S4_11 = list2[4];
			differentialFixtureData4.S_D1S4_12 = list2[5];
			differentialFixtureData4.S_D1S4_21 = list2[6];
			differentialFixtureData4.S_D1S4_22 = list2[7];
			double refZ2 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData4.S_D1S4_22, differentialFixtureData4.S_D1S4_12, refZ2);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S4_FB_PortD1 = impedanceProfile4.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			double num6 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S_S1D2_21);
			characterizeUsingThruArgs3.ThruLen = num6;
			characterizeUsingThruArgs3.FixALen = num6 / 2.0;
			characterizeUsingThruArgs3.FixAGate = num6 / 2.0;
			characterizeUsingThruArgs3.FixBLen = characterizeUsingThruArgs3.FixALen;
			characterizeUsingThruArgs3.FixBGate = characterizeUsingThruArgs3.FixAGate;
			characterizeUsingThruArgs3.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_S1D2_11,
				fixtureDifferentialThruStandard.S_S1D2_12,
				fixtureDifferentialThruStandard.S_S1D2_21,
				fixtureDifferentialThruStandard.S_S1D2_22
			};
			List<Complex[]> list3 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs3);
			DifferentialFixtureData differentialFixtureData5 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData5.S_S1D2_11 = list3[0];
			differentialFixtureData5.S_S1D2_12 = list3[1];
			differentialFixtureData5.S_S1D2_21 = list3[2];
			differentialFixtureData5.S_S1D2_22 = list3[3];
			double refZ3 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData5.S_S1D2_11, differentialFixtureData5.S_S1D2_21, refZ3);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S1D2_FA_PortD2 = impedanceProfile5.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData6 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData6.S_S1D2_11 = list3[4];
			differentialFixtureData6.S_S1D2_12 = list3[5];
			differentialFixtureData6.S_S1D2_21 = list3[6];
			differentialFixtureData6.S_S1D2_22 = list3[7];
			double systemZ3 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData6.S_S1D2_22, differentialFixtureData6.S_S1D2_12, systemZ3);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData6.FixtureName].Z_S1D2_FB_PortS1 = impedanceProfile6.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			double num7 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S_S3D2_21);
			characterizeUsingThruArgs4.ThruLen = num7;
			characterizeUsingThruArgs4.FixALen = num7 / 2.0;
			characterizeUsingThruArgs4.FixAGate = num7 / 2.0;
			characterizeUsingThruArgs4.FixBLen = characterizeUsingThruArgs4.FixALen;
			characterizeUsingThruArgs4.FixBGate = characterizeUsingThruArgs4.FixAGate;
			characterizeUsingThruArgs4.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_S3D2_11,
				fixtureDifferentialThruStandard.S_S3D2_12,
				fixtureDifferentialThruStandard.S_S3D2_21,
				fixtureDifferentialThruStandard.S_S3D2_22
			};
			List<Complex[]> list4 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs4);
			DifferentialFixtureData differentialFixtureData7 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData7.S_S3D2_11 = list4[0];
			differentialFixtureData7.S_S3D2_12 = list4[1];
			differentialFixtureData7.S_S3D2_21 = list4[2];
			differentialFixtureData7.S_S3D2_22 = list4[3];
			double refZ4 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData7.S_S3D2_11, differentialFixtureData7.S_S3D2_21, refZ4);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData7.FixtureName].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData8 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData8.S_S3D2_11 = list4[4];
			differentialFixtureData8.S_S3D2_12 = list4[5];
			differentialFixtureData8.S_S3D2_21 = list4[6];
			differentialFixtureData8.S_S3D2_22 = list4[7];
			double systemZ4 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData8.S_S3D2_22, differentialFixtureData8.S_S3D2_12, systemZ4);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData8.FixtureName].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
			return;
			IL_9BF:
			double num8 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S21);
			CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs5.ThruLen = num8;
			characterizeUsingThruArgs5.FixALen = num8 / 2.0;
			characterizeUsingThruArgs5.FixAGate = num8 / 2.0;
			characterizeUsingThruArgs5.FixBLen = characterizeUsingThruArgs5.FixALen;
			characterizeUsingThruArgs5.FixBGate = characterizeUsingThruArgs5.FixAGate;
			characterizeUsingThruArgs5.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S11,
				fixtureDifferentialThruStandard.S12,
				fixtureDifferentialThruStandard.S21,
				fixtureDifferentialThruStandard.S22
			};
			List<Complex[]> list5 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs5);
			DifferentialFixtureData differentialFixtureData9 = base.ExtractedFixturesData[fixtureNames_0];
			DifferentialFixtureData differentialFixtureData10 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData9.SE11 = list5[0];
			differentialFixtureData9.SE12 = list5[1];
			differentialFixtureData9.SE21 = list5[2];
			differentialFixtureData9.SE22 = list5[3];
			differentialFixtureData10.SE11 = list5[4];
			differentialFixtureData10.SE12 = list5[5];
			differentialFixtureData10.SE21 = list5[6];
			differentialFixtureData10.SE22 = list5[7];
			num8 = base.CalcLengthUsingThru(fixtureDifferentialThruStandard.Freq, fixtureDifferentialThruStandard.S43);
			CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs6.ThruLen = num8;
			characterizeUsingThruArgs6.FixALen = num8 / 2.0;
			characterizeUsingThruArgs6.FixAGate = num8 / 2.0;
			characterizeUsingThruArgs6.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S33,
				fixtureDifferentialThruStandard.S34,
				fixtureDifferentialThruStandard.S43,
				fixtureDifferentialThruStandard.S44
			};
			List<Complex[]> list6 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs6);
			differentialFixtureData9.SE33 = list6[0];
			differentialFixtureData9.SE34 = list6[1];
			differentialFixtureData9.SE43 = list6[2];
			differentialFixtureData9.SE44 = list6[3];
			differentialFixtureData10.SE33 = list6[4];
			differentialFixtureData10.SE34 = list6[5];
			differentialFixtureData10.SE43 = list6[6];
			differentialFixtureData10.SE44 = list6[7];
			return;
		}
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00006EC0 File Offset: 0x000050C0
	protected void method_42(FixtureNames fixtureNames_0)
	{
		short num = (short)1269825536;
		switch (num)
		{
		}
		List<Complex[]> list;
		List<Complex[]> list2;
		DifferentialFixtureData differentialFixtureData;
		for (;;)
		{
			num = (short)1116798976;
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard;
			num = (short)201654273;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)125176135;
					short num3 = num;
					num = (short)376113479;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2C;
					default:
					{
						num = (short)1925513216;
						if (num == 0)
						{
						}
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)1101922304;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Freqs = fixtureDifferentialThruStandard.Freq;
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_38(fixtureNames_0);
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.IsGammaExtractionOnly = false;
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							fixtureDifferentialThruStandard.Sdd11,
							fixtureDifferentialThruStandard.Sdd12,
							fixtureDifferentialThruStandard.Sdd21,
							fixtureDifferentialThruStandard.Sdd22
						};
						list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
						CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_38(fixtureNames_0);
						characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
						characterizeUsingThruArgs2.ThruData = new List<Complex[]>
						{
							fixtureDifferentialThruStandard.Scc11,
							fixtureDifferentialThruStandard.Scc12,
							fixtureDifferentialThruStandard.Scc21,
							fixtureDifferentialThruStandard.Scc22
						};
						list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
						differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
						num = (short)572325891;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 2:
					goto IL_1FA;
				case 3:
					if (fixtureNames_0.IsOnLeftSide())
					{
						goto IL_2C;
					}
					goto IL_26B;
				}
				break;
				IL_2C:
				num = (short)16318465;
				if (num == 0)
				{
				}
				num = (short)473890818;
				num2 = (int)((IntPtr)num);
			}
		}
		return;
		IL_1FA:
		differentialFixtureData.Sdd11 = list[0];
		differentialFixtureData.Sdd12 = list[1];
		differentialFixtureData.Sdd21 = list[2];
		differentialFixtureData.Sdd22 = list[3];
		differentialFixtureData.Scc11 = list2[0];
		differentialFixtureData.Scc12 = list2[1];
		differentialFixtureData.Scc21 = list2[2];
		differentialFixtureData.Scc22 = list2[3];
		return;
		IL_26B:
		differentialFixtureData.Sdd11 = list[4];
		differentialFixtureData.Sdd12 = list[5];
		differentialFixtureData.Sdd21 = list[6];
		differentialFixtureData.Sdd22 = list[7];
		differentialFixtureData.Scc11 = list2[4];
		differentialFixtureData.Scc12 = list2[5];
		differentialFixtureData.Scc21 = list2[6];
		differentialFixtureData.Scc22 = list2[7];
	}

	// Token: 0x0600001F RID: 31 RVA: 0x000071A8 File Offset: 0x000053A8
	protected void method_43(FixtureNames fixtureNames_0)
	{
		short num = (short)292880384;
		switch (num)
		{
		}
		FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
		DifferentialFixtureData differentialFixtureData2;
		List<Complex[]> list3;
		List<Complex[]> list6;
		DifferentialFixtureData differentialFixtureData5;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard;
			num = (short)688390151;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				DifferentialFixtureData differentialFixtureData;
				List<Complex[]> list;
				switch (num2)
				{
				case 0:
					goto IL_9D8;
				case 1:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)653328405;
						num2 = (int)((IntPtr)num);
						continue;
					}
					differentialFixtureData.S_S1D2_11 = list[4];
					differentialFixtureData.S_S1D2_12 = list[5];
					differentialFixtureData.S_S1D2_21 = list[6];
					differentialFixtureData.S_S1D2_22 = list[7];
					double systemZ = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData.S_S1D2_22, differentialFixtureData.S_S1D2_12, systemZ);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S1D2_FB_PortS1 = impedanceProfile.YData.Last<double>();
					num = (short)613220376;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					num = (short)1851392001;
					if (num != 0)
					{
						goto IL_16D;
					}
					goto IL_16D;
				case 3:
					if (fixtureDifferentialThruStandard2.S_D1S2_11 != null)
					{
						num = (short)1603010570;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_822;
				case 4:
				{
					if (!this.theAFR.IsModeConversionV2)
					{
						goto IL_822;
					}
					num = (short)1712506504;
					short num3 = num;
					num = (short)1387841160;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A72;
					default:
						num = (short)327483392;
						if (num == 0)
						{
						}
						num = (short)341508115;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S11,
						fixtureDifferentialThruStandard2.S12,
						fixtureDifferentialThruStandard2.S21,
						fixtureDifferentialThruStandard2.S22
					};
					List<Complex[]> list2 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
					differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0];
					if (fixtureNames_0.IsOnLeftSide())
					{
						differentialFixtureData2.SE11 = list2[0];
						differentialFixtureData2.SE12 = list2[1];
						differentialFixtureData2.SE21 = list2[2];
						differentialFixtureData2.SE22 = list2[3];
					}
					else
					{
						differentialFixtureData2.SE12 = list2[5];
						differentialFixtureData2.SE11 = list2[4];
						differentialFixtureData2.SE21 = list2[6];
						differentialFixtureData2.SE22 = list2[7];
					}
					this.method_38(fixtureNames_0).ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S33,
						fixtureDifferentialThruStandard2.S34,
						fixtureDifferentialThruStandard2.S43,
						fixtureDifferentialThruStandard2.S44
					};
					list3 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs);
					num = (short)1431502868;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					DifferentialFixtureData differentialFixtureData3;
					List<Complex[]> list4;
					differentialFixtureData3.S_D1S4_11 = list4[0];
					differentialFixtureData3.S_D1S4_12 = list4[1];
					differentialFixtureData3.S_D1S4_21 = list4[2];
					differentialFixtureData3.S_D1S4_22 = list4[3];
					double systemZ2 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData3.S_D1S4_11, differentialFixtureData3.S_D1S4_21, systemZ2);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S4_FA_PortS4 = impedanceProfile2.YData.Last<double>();
					num = (short)1243545602;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					if (fixtureDifferentialThruStandard == null)
					{
						num = (short)1153761292;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureDifferentialThruStandard2 = fixtureDifferentialThruStandard;
					num = (short)1840578578;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)938934272;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A72;
				case 9:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)1496514566;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DifferentialFixtureData differentialFixtureData3;
					List<Complex[]> list4;
					differentialFixtureData3.S_D1S4_11 = list4[4];
					differentialFixtureData3.S_D1S4_12 = list4[5];
					differentialFixtureData3.S_D1S4_21 = list4[6];
					differentialFixtureData3.S_D1S4_22 = list4[7];
					double refZ = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData3.S_D1S4_22, differentialFixtureData3.S_D1S4_12, refZ);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S4_FB_PortD1 = impedanceProfile3.YData.Last<double>();
					num = (short)1063452694;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				{
					num = (short)917766144;
					CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs2.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S_D1S2_11,
						fixtureDifferentialThruStandard2.S_D1S2_12,
						fixtureDifferentialThruStandard2.S_D1S2_21,
						fixtureDifferentialThruStandard2.S_D1S2_22
					};
					List<Complex[]> list5 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs2);
					DifferentialFixtureData differentialFixtureData4 = base.ExtractedFixturesData[fixtureNames_0];
					num = (short)1428684823;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 11:
					goto IL_B02;
				case 12:
					return;
				case 13:
				case 24:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs3.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S_S3D2_11,
						fixtureDifferentialThruStandard2.S_S3D2_12,
						fixtureDifferentialThruStandard2.S_S3D2_21,
						fixtureDifferentialThruStandard2.S_S3D2_22
					};
					list6 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs3);
					differentialFixtureData5 = base.ExtractedFixturesData[fixtureNames_0];
					num = (short)1232601096;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					return;
				case 15:
				{
					List<Complex[]> list5;
					DifferentialFixtureData differentialFixtureData4;
					differentialFixtureData4.S_D1S2_11 = list5[0];
					differentialFixtureData4.S_D1S2_12 = list5[1];
					differentialFixtureData4.S_D1S2_21 = list5[2];
					differentialFixtureData4.S_D1S2_22 = list5[3];
					double systemZ3 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData4.S_D1S2_11, differentialFixtureData4.S_D1S2_21, systemZ3);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S2_FA_PortS2 = impedanceProfile4.YData.Last<double>();
					num = (short)838336528;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 16:
				case 17:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs4.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S_D1S4_11,
						fixtureDifferentialThruStandard2.S_D1S4_12,
						fixtureDifferentialThruStandard2.S_D1S4_21,
						fixtureDifferentialThruStandard2.S_D1S4_22
					};
					List<Complex[]> list4 = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs4);
					DifferentialFixtureData differentialFixtureData3 = base.ExtractedFixturesData[fixtureNames_0];
					num = (short)541065225;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 18:
					if (fixtureDifferentialThruStandard2.S11 == null)
					{
						num = (short)952172558;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1903493124;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					num = (short)2059337731;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)1677852683;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B41;
				case 21:
				{
					differentialFixtureData.S_S1D2_11 = list[0];
					differentialFixtureData.S_S1D2_12 = list[1];
					differentialFixtureData.S_S1D2_21 = list[2];
					differentialFixtureData.S_S1D2_22 = list[3];
					double refZ2 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData.S_S1D2_11, differentialFixtureData.S_S1D2_21, refZ2);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S1D2_FA_PortD2 = impedanceProfile5.YData.Last<double>();
					num = (short)806027277;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 22:
					goto IL_16D;
				case 23:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)634388495;
						num2 = (int)((IntPtr)num);
						continue;
					}
					List<Complex[]> list5;
					DifferentialFixtureData differentialFixtureData4;
					differentialFixtureData4.S_D1S2_11 = list5[4];
					differentialFixtureData4.S_D1S2_12 = list5[5];
					differentialFixtureData4.S_D1S2_21 = list5[6];
					differentialFixtureData4.S_D1S2_22 = list5[7];
					double refZ3 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData4.S_D1S2_22, differentialFixtureData4.S_D1S2_12, refZ3);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S2_FB_PortD1 = impedanceProfile6.YData.Last<double>();
					num = (short)41943057;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				break;
				IL_16D:
				CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.method_38(fixtureNames_0);
				characterizeUsingThruArgs5.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs5.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs5.ThruData = new List<Complex[]>
				{
					fixtureDifferentialThruStandard2.S_S1D2_11,
					fixtureDifferentialThruStandard2.S_S1D2_12,
					fixtureDifferentialThruStandard2.S_S1D2_21,
					fixtureDifferentialThruStandard2.S_S1D2_22
				};
				list = AFRWorker.Characterize_OneThru_EqualIL(characterizeUsingThruArgs5);
				differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
				num = (short)225640449;
				num2 = (int)((IntPtr)num);
				continue;
				IL_822:
				num = (short)122355717;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_9D8:
		differentialFixtureData5.S_S3D2_11 = list6[0];
		differentialFixtureData5.S_S3D2_12 = list6[1];
		differentialFixtureData5.S_S3D2_21 = list6[2];
		differentialFixtureData5.S_S3D2_22 = list6[3];
		double refZ4 = 2.0 * this.theAFR.SystemZ0;
		ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData5.S_S3D2_11, differentialFixtureData5.S_S3D2_21, refZ4);
		this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
		return;
		IL_A72:
		differentialFixtureData5.S_S3D2_11 = list6[4];
		differentialFixtureData5.S_S3D2_12 = list6[5];
		differentialFixtureData5.S_S3D2_21 = list6[6];
		differentialFixtureData5.S_S3D2_22 = list6[7];
		double systemZ4 = this.theAFR.SystemZ0;
		ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData5.S_S3D2_22, differentialFixtureData5.S_S3D2_12, systemZ4);
		this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
		return;
		IL_B02:
		differentialFixtureData2.SE33 = list3[0];
		differentialFixtureData2.SE34 = list3[1];
		differentialFixtureData2.SE43 = list3[2];
		differentialFixtureData2.SE44 = list3[3];
		return;
		IL_B41:
		differentialFixtureData2.SE33 = list3[4];
		differentialFixtureData2.SE34 = list3[5];
		differentialFixtureData2.SE43 = list3[6];
		differentialFixtureData2.SE44 = list3[7];
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00007D34 File Offset: 0x00005F34
	protected void method_44(FixtureNames fixtureNames_0)
	{
		short num = (short)1811152896;
		switch (num)
		{
		default:
		{
			num = (short)1310855465;
			short num2 = num;
			num = (short)1534726441;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_ED:
				num = (short)269418499;
				num3 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_56;
			default:
				num = (short)1969094656;
				goto IL_56;
			}
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			for (;;)
			{
				IL_AF:
				switch (num3)
				{
				case 0:
					return;
				case 2:
					goto IL_102;
				case 3:
					if (fixtureDifferentialThruStandard == null)
					{
						num = (short)1529610242;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_114;
				}
				if (!fixtureNames_0.IsOnRightSide())
				{
					break;
				}
				num = (short)1054998528;
				num3 = (int)((IntPtr)num);
			}
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
			goto IL_ED;
			IL_102:
			num = (short)1238695937;
			if (num == 0)
			{
			}
			return;
			IL_114:
			base.Freqs = fixtureDifferentialThruStandard.Freq;
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.Sdd11,
				fixtureDifferentialThruStandard.Sdd12,
				fixtureDifferentialThruStandard.Sdd21,
				fixtureDifferentialThruStandard.Sdd22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
			DifferentialFixtureData differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
			DifferentialFixtureData differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData.Sdd11 = list[0];
			differentialFixtureData.Sdd12 = list[1];
			differentialFixtureData.Sdd21 = list[2];
			differentialFixtureData.Sdd22 = list[3];
			differentialFixtureData2.Sdd11 = list[4];
			differentialFixtureData2.Sdd12 = list[5];
			differentialFixtureData2.Sdd21 = list[6];
			differentialFixtureData2.Sdd22 = list[7];
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.Scc11,
				fixtureDifferentialThruStandard.Scc12,
				fixtureDifferentialThruStandard.Scc21,
				fixtureDifferentialThruStandard.Scc22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
			differentialFixtureData.Scc11 = list2[0];
			differentialFixtureData.Scc12 = list2[1];
			differentialFixtureData.Scc21 = list2[2];
			differentialFixtureData.Scc22 = list2[3];
			differentialFixtureData2.Scc11 = list2[4];
			differentialFixtureData2.Scc12 = list2[5];
			differentialFixtureData2.Scc21 = list2[6];
			differentialFixtureData2.Scc22 = list2[7];
			return;
			IL_56:
			num = (short)1945108480;
			if (num == 0)
			{
			}
			num = (short)590413825;
			num3 = (int)((IntPtr)num);
			goto IL_AF;
		}
		}
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00008018 File Offset: 0x00006218
	protected void method_45(FixtureNames fixtureNames_0)
	{
		short num = (short)1471152128;
		switch (num)
		{
		default:
		{
			num = (short)584056833;
			int num2 = (int)((IntPtr)num);
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)2059068957;
					short num3 = num;
					num = (short)916383261;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_90;
					}
					goto Block_6;
				}
				case 1:
					num = (short)999751680;
					goto IL_103;
				case 2:
					return;
				case 3:
					goto IL_1D2;
				case 4:
					if (fixtureDifferentialThruStandard.S_D1S2_21 != null)
					{
						num = (short)1512308739;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_85B;
				case 5:
					if (fixtureDifferentialThruStandard == null)
					{
						num = (short)428146697;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)816447496;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					break;
				case 7:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)1219493894;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_85B;
				case 8:
					if (fixtureDifferentialThruStandard.S11 == null)
					{
						num = (short)1530003456;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)773914631;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return;
				default:
					goto IL_103;
				}
				IL_90:
				num = (short)1276968964;
				num2 = (int)((IntPtr)num);
				continue;
				IL_103:
				if (fixtureNames_0.IsOnRightSide())
				{
					num = (short)1495990274;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
					fixtureDifferentialThruStandard = (this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard);
					num = (short)1552547845;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_6:
			num = (short)1095368704;
			if (num == 0)
			{
			}
			return;
			IL_1D2:
			num = (short)1265434625;
			if (num == 0)
			{
			}
			CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_D1S2_11,
				fixtureDifferentialThruStandard.S_D1S2_12,
				fixtureDifferentialThruStandard.S_D1S2_21,
				fixtureDifferentialThruStandard.S_D1S2_22
			};
			List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
			DifferentialFixtureData differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData.S_D1S2_11 = list[0];
			differentialFixtureData.S_D1S2_12 = list[1];
			differentialFixtureData.S_D1S2_21 = list[2];
			differentialFixtureData.S_D1S2_22 = list[3];
			double systemZ = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData.S_D1S2_11, differentialFixtureData.S_D1S2_21, systemZ);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_D1S2_FA_PortS2 = impedanceProfile.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData2.S_D1S2_11 = list[4];
			differentialFixtureData2.S_D1S2_12 = list[5];
			differentialFixtureData2.S_D1S2_21 = list[6];
			differentialFixtureData2.S_D1S2_22 = list[7];
			double refZ = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData2.S_D1S2_22, differentialFixtureData2.S_D1S2_12, refZ);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData2.FixtureName].Z_D1S2_FB_PortD1 = impedanceProfile2.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs2.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_D1S4_11,
				fixtureDifferentialThruStandard.S_D1S4_12,
				fixtureDifferentialThruStandard.S_D1S4_21,
				fixtureDifferentialThruStandard.S_D1S4_22
			};
			List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
			DifferentialFixtureData differentialFixtureData3 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData3.S_D1S4_11 = list2[0];
			differentialFixtureData3.S_D1S4_12 = list2[1];
			differentialFixtureData3.S_D1S4_21 = list2[2];
			differentialFixtureData3.S_D1S4_22 = list2[3];
			double systemZ2 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData3.S_D1S4_11, differentialFixtureData3.S_D1S4_21, systemZ2);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S4_FA_PortS4 = impedanceProfile3.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData4 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData4.S_D1S4_11 = list2[4];
			differentialFixtureData4.S_D1S4_12 = list2[5];
			differentialFixtureData4.S_D1S4_21 = list2[6];
			differentialFixtureData4.S_D1S4_22 = list2[7];
			double refZ2 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData4.S_D1S4_22, differentialFixtureData4.S_D1S4_12, refZ2);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S4_FB_PortD1 = impedanceProfile4.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs3.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_S1D2_11,
				fixtureDifferentialThruStandard.S_S1D2_12,
				fixtureDifferentialThruStandard.S_S1D2_21,
				fixtureDifferentialThruStandard.S_S1D2_22
			};
			List<Complex[]> list3 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs3);
			DifferentialFixtureData differentialFixtureData5 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData5.S_S1D2_11 = list3[0];
			differentialFixtureData5.S_S1D2_12 = list3[1];
			differentialFixtureData5.S_S1D2_21 = list3[2];
			differentialFixtureData5.S_S1D2_22 = list3[3];
			double refZ3 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData5.S_S1D2_11, differentialFixtureData5.S_S1D2_21, refZ3);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S1D2_FA_PortD2 = impedanceProfile5.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData6 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData6.S_S1D2_11 = list3[4];
			differentialFixtureData6.S_S1D2_12 = list3[5];
			differentialFixtureData6.S_S1D2_21 = list3[6];
			differentialFixtureData6.S_S1D2_22 = list3[7];
			double systemZ3 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData6.S_S1D2_22, differentialFixtureData6.S_S1D2_12, systemZ3);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData6.FixtureName].Z_S1D2_FB_PortS1 = impedanceProfile6.YData.Last<double>();
			CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
			characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
			characterizeUsingThruArgs4.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S_S3D2_11,
				fixtureDifferentialThruStandard.S_S3D2_12,
				fixtureDifferentialThruStandard.S_S3D2_21,
				fixtureDifferentialThruStandard.S_S3D2_22
			};
			List<Complex[]> list4 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs4);
			DifferentialFixtureData differentialFixtureData7 = base.ExtractedFixturesData[fixtureNames_0];
			differentialFixtureData7.S_S3D2_11 = list4[0];
			differentialFixtureData7.S_S3D2_12 = list4[1];
			differentialFixtureData7.S_S3D2_21 = list4[2];
			differentialFixtureData7.S_S3D2_22 = list4[3];
			double refZ4 = 2.0 * this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData7.S_S3D2_11, differentialFixtureData7.S_S3D2_21, refZ4);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData7.FixtureName].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
			DifferentialFixtureData differentialFixtureData8 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData8.S_S3D2_11 = list4[4];
			differentialFixtureData8.S_S3D2_12 = list4[5];
			differentialFixtureData8.S_S3D2_21 = list4[6];
			differentialFixtureData8.S_S3D2_22 = list4[7];
			double systemZ4 = this.theAFR.SystemZ0;
			ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(fixtureDifferentialThruStandard.Freq, differentialFixtureData8.S_S3D2_22, differentialFixtureData8.S_S3D2_12, systemZ4);
			this.theAFR.CalculatedFixtureChars[differentialFixtureData8.FixtureName].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
			return;
			IL_85B:
			CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs5.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S11,
				fixtureDifferentialThruStandard.S12,
				fixtureDifferentialThruStandard.S21,
				fixtureDifferentialThruStandard.S22
			};
			List<Complex[]> list5 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs5);
			DifferentialFixtureData differentialFixtureData9 = base.ExtractedFixturesData[fixtureNames_0];
			DifferentialFixtureData differentialFixtureData10 = base.ExtractedFixturesData[fixtureNames_0 + 1];
			differentialFixtureData9.SE11 = list5[0];
			differentialFixtureData9.SE12 = list5[1];
			differentialFixtureData9.SE21 = list5[2];
			differentialFixtureData9.SE22 = list5[3];
			differentialFixtureData10.SE11 = list5[4];
			differentialFixtureData10.SE12 = list5[5];
			differentialFixtureData10.SE21 = list5[6];
			differentialFixtureData10.SE22 = list5[7];
			CharacterizeUsingThruArgs characterizeUsingThruArgs6 = this.method_37(fixtureNames_0);
			characterizeUsingThruArgs6.ThruData = new List<Complex[]>
			{
				fixtureDifferentialThruStandard.S33,
				fixtureDifferentialThruStandard.S34,
				fixtureDifferentialThruStandard.S43,
				fixtureDifferentialThruStandard.S44
			};
			List<Complex[]> list6 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs6);
			differentialFixtureData9.SE33 = list6[0];
			differentialFixtureData9.SE34 = list6[1];
			differentialFixtureData9.SE43 = list6[2];
			differentialFixtureData9.SE44 = list6[3];
			differentialFixtureData10.SE33 = list6[4];
			differentialFixtureData10.SE34 = list6[5];
			differentialFixtureData10.SE43 = list6[6];
			differentialFixtureData10.SE44 = list6[7];
			return;
		}
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00008A18 File Offset: 0x00006C18
	protected void method_46(FixtureNames fixtureNames_0)
	{
		short num = (short)976420864;
		switch (num)
		{
		}
		List<Complex[]> list;
		List<Complex[]> list2;
		DifferentialFixtureData differentialFixtureData;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard;
			for (;;)
			{
				IL_1B1:
				num = (short)444006400;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1660026880;
					switch (num2)
					{
					case 0:
					{
						if (fixtureDifferentialThruStandard == null)
						{
							num = (short)283443203;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Freqs = fixtureDifferentialThruStandard.Freq;
						CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_38(fixtureNames_0);
						characterizeUsingThruArgs.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs.IsGammaExtractionOnly = false;
						characterizeUsingThruArgs.ThruData = new List<Complex[]>
						{
							fixtureDifferentialThruStandard.Sdd11,
							fixtureDifferentialThruStandard.Sdd12,
							fixtureDifferentialThruStandard.Sdd21,
							fixtureDifferentialThruStandard.Sdd22
						};
						list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
						CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_38(fixtureNames_0);
						characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
						characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
						characterizeUsingThruArgs2.IsGammaExtractionOnly = false;
						characterizeUsingThruArgs2.ThruData = new List<Complex[]>
						{
							fixtureDifferentialThruStandard.Scc11,
							fixtureDifferentialThruStandard.Scc12,
							fixtureDifferentialThruStandard.Scc21,
							fixtureDifferentialThruStandard.Scc22
						};
						list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
						differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
						num = (short)1073348609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)432572227;
						short num3 = num;
						num = (short)1299941187;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1B1;
						default:
							num = (short)1042153472;
							if (num == 0)
							{
							}
							if (fixtureNames_0.IsOnLeftSide())
							{
								num = (short)2065498114;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1EC;
						}
						break;
					}
					case 2:
						goto IL_26E;
					case 3:
						return;
					}
					goto Block_4;
				}
			}
			Block_4:;
		}
		IL_1EC:
		num = (short)1457192961;
		if (num == 0)
		{
		}
		differentialFixtureData.Sdd11 = list[4];
		differentialFixtureData.Sdd12 = list[5];
		differentialFixtureData.Sdd21 = list[6];
		differentialFixtureData.Sdd22 = list[7];
		differentialFixtureData.Scc11 = list2[4];
		differentialFixtureData.Scc12 = list2[5];
		differentialFixtureData.Scc21 = list2[6];
		differentialFixtureData.Scc22 = list2[7];
		return;
		IL_26E:
		differentialFixtureData.Sdd11 = list[0];
		differentialFixtureData.Sdd12 = list[1];
		differentialFixtureData.Sdd21 = list[2];
		differentialFixtureData.Sdd22 = list[3];
		differentialFixtureData.Scc11 = list2[0];
		differentialFixtureData.Scc12 = list2[1];
		differentialFixtureData.Scc21 = list2[2];
		differentialFixtureData.Scc22 = list2[3];
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00008D04 File Offset: 0x00006F04
	protected void method_47(FixtureNames fixtureNames_0)
	{
		short num = (short)866648064;
		switch (num)
		{
		}
		FixtureDifferentialThruStandard fixtureDifferentialThruStandard2;
		DifferentialFixtureData differentialFixtureData2;
		List<Complex[]> list3;
		List<Complex[]> list6;
		DifferentialFixtureData differentialFixtureData5;
		for (;;)
		{
			StandardTypes stdType = this.theAFR.UseStdNPortsFixtureCollection[fixtureNames_0].stdType;
			FixtureDifferentialThruStandard fixtureDifferentialThruStandard = this.method_48(fixtureNames_0, stdType) as FixtureDifferentialThruStandard;
			num = (short)677052427;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				DifferentialFixtureData differentialFixtureData4;
				List<Complex[]> list5;
				switch (num2)
				{
				case 0:
					goto IL_9D8;
				case 1:
				{
					DifferentialFixtureData differentialFixtureData;
					List<Complex[]> list;
					differentialFixtureData.S_S1D2_11 = list[0];
					differentialFixtureData.S_S1D2_12 = list[1];
					differentialFixtureData.S_S1D2_21 = list[2];
					differentialFixtureData.S_S1D2_22 = list[3];
					double refZ = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData.S_S1D2_11, differentialFixtureData.S_S1D2_21, refZ);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S1D2_FA_PortD2 = impedanceProfile.YData.Last<double>();
					num = (short)1919025176;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)759496705;
						if (num == 0)
						{
						}
						num = (short)1007484929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DifferentialFixtureData differentialFixtureData;
					List<Complex[]> list;
					differentialFixtureData.S_S1D2_11 = list[4];
					differentialFixtureData.S_S1D2_12 = list[5];
					differentialFixtureData.S_S1D2_21 = list[6];
					differentialFixtureData.S_S1D2_22 = list[7];
					double systemZ = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile2 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData.S_S1D2_22, differentialFixtureData.S_S1D2_12, systemZ);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData.FixtureName].Z_S1D2_FB_PortS1 = impedanceProfile2.YData.Last<double>();
					num = (short)1824129032;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S11,
						fixtureDifferentialThruStandard2.S12,
						fixtureDifferentialThruStandard2.S21,
						fixtureDifferentialThruStandard2.S22
					};
					List<Complex[]> list2 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
					differentialFixtureData2 = base.ExtractedFixturesData[fixtureNames_0];
					if (fixtureNames_0.IsOnLeftSide())
					{
						differentialFixtureData2.SE11 = list2[0];
						differentialFixtureData2.SE12 = list2[1];
						differentialFixtureData2.SE21 = list2[2];
						differentialFixtureData2.SE22 = list2[3];
					}
					else
					{
						differentialFixtureData2.SE12 = list2[5];
						differentialFixtureData2.SE11 = list2[4];
						differentialFixtureData2.SE21 = list2[6];
						differentialFixtureData2.SE22 = list2[7];
					}
					this.method_38(fixtureNames_0).ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S33,
						fixtureDifferentialThruStandard2.S34,
						fixtureDifferentialThruStandard2.S43,
						fixtureDifferentialThruStandard2.S44
					};
					list3 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs);
					num = (short)378732558;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					return;
				case 5:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)2111569940;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DifferentialFixtureData differentialFixtureData3;
					List<Complex[]> list4;
					differentialFixtureData3.S_D1S2_11 = list4[4];
					differentialFixtureData3.S_D1S2_12 = list4[5];
					differentialFixtureData3.S_D1S2_21 = list4[6];
					differentialFixtureData3.S_D1S2_22 = list4[7];
					double refZ2 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile3 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData3.S_D1S2_22, differentialFixtureData3.S_D1S2_12, refZ2);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S2_FB_PortD1 = impedanceProfile3.YData.Last<double>();
					num = (short)31195143;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)545914880;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A73;
				case 7:
				{
					num = (short)603663386;
					short num3 = num;
					num = (short)59452442;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)61997056;
						if (num != 0)
						{
							goto IL_4A8;
						}
						goto IL_4A8;
					}
					break;
				}
				case 8:
					goto IL_2A;
				case 9:
					num = (short)2011758610;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					goto IL_4A8;
				case 11:
					if (fixtureDifferentialThruStandard == null)
					{
						num = (short)279183377;
						num2 = (int)((IntPtr)num);
						continue;
					}
					fixtureDifferentialThruStandard2 = fixtureDifferentialThruStandard;
					num = (short)958398480;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
				case 13:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs2 = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs2.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs2.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs2.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S_S1D2_11,
						fixtureDifferentialThruStandard2.S_S1D2_12,
						fixtureDifferentialThruStandard2.S_S1D2_21,
						fixtureDifferentialThruStandard2.S_S1D2_22
					};
					List<Complex[]> list = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs2);
					DifferentialFixtureData differentialFixtureData = base.ExtractedFixturesData[fixtureNames_0];
					num = (short)1525743618;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)1131675669;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B03;
				case 15:
					if (this.theAFR.IsModeConversionV2)
					{
						num = (short)918552585;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_361;
				case 16:
					if (fixtureDifferentialThruStandard2.S11 == null)
					{
						num = (short)55443460;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)143523855;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					return;
				case 18:
					if (fixtureDifferentialThruStandard2.S_D1S2_21 != null)
					{
						num = (short)203751447;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_361;
				case 19:
				{
					differentialFixtureData4.S_D1S4_11 = list5[0];
					differentialFixtureData4.S_D1S4_12 = list5[1];
					differentialFixtureData4.S_D1S4_21 = list5[2];
					differentialFixtureData4.S_D1S4_22 = list5[3];
					double systemZ2 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile4 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData4.S_D1S4_11, differentialFixtureData4.S_D1S4_21, systemZ2);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S4_FA_PortS4 = impedanceProfile4.YData.Last<double>();
					num = (short)1836580876;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 20:
				{
					DifferentialFixtureData differentialFixtureData3;
					List<Complex[]> list4;
					differentialFixtureData3.S_D1S2_11 = list4[0];
					differentialFixtureData3.S_D1S2_12 = list4[1];
					differentialFixtureData3.S_D1S2_21 = list4[2];
					differentialFixtureData3.S_D1S2_22 = list4[3];
					double systemZ3 = this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile5 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData3.S_D1S2_11, differentialFixtureData3.S_D1S2_21, systemZ3);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData3.FixtureName].Z_D1S2_FA_PortS2 = impedanceProfile5.YData.Last<double>();
					num = (short)576847882;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 21:
					goto IL_B41;
				case 22:
				{
					if (fixtureNames_0.IsOnLeftSide())
					{
						num = (short)394985491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					differentialFixtureData4.S_D1S4_11 = list5[4];
					differentialFixtureData4.S_D1S4_12 = list5[5];
					differentialFixtureData4.S_D1S4_21 = list5[6];
					differentialFixtureData4.S_D1S4_22 = list5[7];
					double refZ3 = 2.0 * this.theAFR.SystemZ0;
					ImpedanceProfile impedanceProfile6 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData4.S_D1S4_22, differentialFixtureData4.S_D1S4_12, refZ3);
					this.theAFR.CalculatedFixtureChars[differentialFixtureData4.FixtureName].Z_D1S4_FB_PortD1 = impedanceProfile6.YData.Last<double>();
					num = (short)901513229;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 23:
				{
					CharacterizeUsingThruArgs characterizeUsingThruArgs3 = this.method_38(fixtureNames_0);
					characterizeUsingThruArgs3.IsReflectionExtractionV2 = false;
					characterizeUsingThruArgs3.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
					characterizeUsingThruArgs3.ThruData = new List<Complex[]>
					{
						fixtureDifferentialThruStandard2.S_D1S2_11,
						fixtureDifferentialThruStandard2.S_D1S2_12,
						fixtureDifferentialThruStandard2.S_D1S2_21,
						fixtureDifferentialThruStandard2.S_D1S2_22
					};
					List<Complex[]> list4 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs3);
					DifferentialFixtureData differentialFixtureData3 = base.ExtractedFixturesData[fixtureNames_0];
					num = (short)492437509;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 24:
					num = (short)239206400;
					goto IL_2A;
				}
				break;
				IL_2A:
				CharacterizeUsingThruArgs characterizeUsingThruArgs4 = this.method_38(fixtureNames_0);
				characterizeUsingThruArgs4.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs4.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs4.ThruData = new List<Complex[]>
				{
					fixtureDifferentialThruStandard2.S_S3D2_11,
					fixtureDifferentialThruStandard2.S_S3D2_12,
					fixtureDifferentialThruStandard2.S_S3D2_21,
					fixtureDifferentialThruStandard2.S_S3D2_22
				};
				list6 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs4);
				differentialFixtureData5 = base.ExtractedFixturesData[fixtureNames_0];
				num = (short)1876688902;
				num2 = (int)((IntPtr)num);
				continue;
				IL_361:
				num = (short)43974659;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4A8:
				CharacterizeUsingThruArgs characterizeUsingThruArgs5 = this.method_38(fixtureNames_0);
				characterizeUsingThruArgs5.IsReflectionExtractionV2 = false;
				characterizeUsingThruArgs5.IsLargeGatingSpanOnly = this.IsLargeGatingSpanApplicable();
				characterizeUsingThruArgs5.ThruData = new List<Complex[]>
				{
					fixtureDifferentialThruStandard2.S_D1S4_11,
					fixtureDifferentialThruStandard2.S_D1S4_12,
					fixtureDifferentialThruStandard2.S_D1S4_21,
					fixtureDifferentialThruStandard2.S_D1S4_22
				};
				list5 = AFRWorker.Characterize_OneThru_ProportionalIL(characterizeUsingThruArgs5);
				differentialFixtureData4 = base.ExtractedFixturesData[fixtureNames_0];
				num = (short)51445782;
				num2 = (int)((IntPtr)num);
			}
		}
		IL_9D8:
		differentialFixtureData5.S_S3D2_11 = list6[0];
		differentialFixtureData5.S_S3D2_12 = list6[1];
		differentialFixtureData5.S_S3D2_21 = list6[2];
		differentialFixtureData5.S_S3D2_22 = list6[3];
		double refZ4 = 2.0 * this.theAFR.SystemZ0;
		ImpedanceProfile impedanceProfile7 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData5.S_S3D2_11, differentialFixtureData5.S_S3D2_21, refZ4);
		this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S3D2_FA_PortD2 = impedanceProfile7.YData.Last<double>();
		return;
		IL_A73:
		differentialFixtureData5.S_S3D2_11 = list6[4];
		differentialFixtureData5.S_S3D2_12 = list6[5];
		differentialFixtureData5.S_S3D2_21 = list6[6];
		differentialFixtureData5.S_S3D2_22 = list6[7];
		double systemZ4 = this.theAFR.SystemZ0;
		ImpedanceProfile impedanceProfile8 = base.Transform2Impedance(fixtureDifferentialThruStandard2.Freq, differentialFixtureData5.S_S3D2_22, differentialFixtureData5.S_S3D2_12, systemZ4);
		this.theAFR.CalculatedFixtureChars[differentialFixtureData5.FixtureName].Z_S3D2_FB_PortS3 = impedanceProfile8.YData.Last<double>();
		return;
		IL_B03:
		differentialFixtureData2.SE33 = list3[4];
		differentialFixtureData2.SE34 = list3[5];
		differentialFixtureData2.SE43 = list3[6];
		differentialFixtureData2.SE44 = list3[7];
		return;
		IL_B41:
		differentialFixtureData2.SE33 = list3[0];
		differentialFixtureData2.SE34 = list3[1];
		differentialFixtureData2.SE43 = list3[2];
		differentialFixtureData2.SE44 = list3[3];
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00009890 File Offset: 0x00007A90
	private FixtureStandard method_48(FixtureNames fixtureNames_0, StandardTypes standardTypes_0)
	{
		FixtureStandard result;
		short num;
		for (;;)
		{
			result = null;
			num = (short)496304129;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_63;
				case 1:
					num = (short)1825374208;
					if (this.StdCollection.Contains(fixtureNames_0, standardTypes_0))
					{
						num = (short)626065410;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_63;
				case 2:
					goto IL_06;
				}
				break;
				IL_06:
				result = this.StdCollection.Find(fixtureNames_0, standardTypes_0);
				num = (short)1391919105;
				if (num == 0)
				{
				}
				num = (short)189136896;
				num2 = (int)((IntPtr)num);
				continue;
				IL_63:
				num = (short)514030683;
				short num3 = num;
				num = (short)1935834203;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_06;
				}
				goto Block_2;
			}
		}
		Block_2:
		num = (short)1928724480;
		if (num == 0)
		{
		}
		return result;
	}
}
