using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AFR.UI
{
	// Token: 0x02000103 RID: 259
	public class ImpedanceIteratorHelper
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0012F1C8 File Offset: 0x0012D3C8
		public List<AdvancedFixtureCharacterizationConfig> FixtureCharacterList
		{
			get
			{
				short num = (short)645922817;
				if (num == 0)
				{
				}
				num = (short)1234763776;
				num = (short)397955125;
				short num2 = num;
				num = (short)463949877;
				switch (num2 == num)
				{
				default:
					num = (short)717684736;
					if (num == 0)
					{
					}
					return this.list_0;
				}
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0012F238 File Offset: 0x0012D438
		public ImpedanceIteratorHelper(bool showOneWay, AutoFixtureRemoval theSameAFR)
		{
			this.showOneWay = showOneWay;
			this.theSameAFR = theSameAFR;
			this.list_0 = this.ResetAdvFixCharsCfgs(this.theSameAFR);
			this.observableCollection_0 = new ObservableCollection<AdvancedFixtureCharacterizationConfig>();
			foreach (AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig in this.list_0)
			{
				if (!advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GatingChanged)
				{
					advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GateStopA11 = 2.0 * advancedFixtureCharacterizationConfig.MarkerPositionGatingS11FixtureOn1PortStandard;
				}
				advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GatingChanged = true;
				this.observableCollection_0.Add(advancedFixtureCharacterizationConfig);
			}
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0012F2F8 File Offset: 0x0012D4F8
		public List<AdvancedFixtureCharacterizationConfig> ResetAdvFixCharsCfgs(AutoFixtureRemoval _theAFR)
		{
			short num = (short)1393098752;
			switch (num)
			{
			}
			List<AdvancedFixtureCharacterizationConfig> list;
			for (;;)
			{
				FixtureNames[] allMeasuringFixturesNames = _theAFR.GetAllMeasuringFixturesNames();
				list = new List<AdvancedFixtureCharacterizationConfig>(allMeasuringFixturesNames.Length);
				FixtureNames[] array = allMeasuringFixturesNames;
				int num2 = 0;
				num = (short)583532586;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					ImpedanceProfile[] array2;
					int num4;
					AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
					ImpedanceProfile impedanceProfile;
					ImpedanceProfile zprofileDut;
					string text;
					ImpedanceProfile[] impedanceProfileOfMeasuredStd;
					FixtureNames fixName;
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					double num7;
					double num8;
					double num9;
					switch (num3)
					{
					case 0:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						array2 = impedanceProfileOfMeasuredFixtureDut;
						num4 = 0;
						num = (short)1388380193;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					case 40:
						goto IL_84;
					case 2:
					case 10:
					case 11:
						advancedFixtureCharacterizationConfig.PlotTitle = impedanceProfile.NameOfParameter;
						num = (short)915734533;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)426508288;
						goto IL_2AC;
					case 4:
						if (impedanceProfile.NameOfStd.ToLower().Contains("thru"))
						{
							num = (short)1115553798;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_66E;
					case 5:
						if (!string.IsNullOrWhiteSpace(impedanceProfile.NameOfStd))
						{
							num = (short)2075459628;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_66E;
					case 6:
						advancedFixtureCharacterizationConfig.TraceName = string.Format("{0} of {1}", impedanceProfile.NameOfParameter, impedanceProfile.NameOfStd);
						num = (short)1805320199;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_4C6;
					case 8:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						ImpedanceProfile[] array3 = impedanceProfileOfMeasuredFixtureDut;
						int num5 = 0;
						num = (short)1853030438;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					case 15:
						num = (short)586022951;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_55D;
					case 13:
						num2++;
						num = (short)180224028;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)601030687;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						num = (short)2122892670;
						short num6 = num;
						num = (short)1494009214;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_55D;
						default:
							num = (short)1918107648;
							if (num == 0)
							{
								goto IL_4C6;
							}
							goto IL_4C6;
						}
						break;
					}
					case 17:
						if (num4 >= array2.Length)
						{
							num = (short)811204621;
							num3 = (int)((IntPtr)num);
							continue;
						}
						impedanceProfile = array2[num4];
						zprofileDut = null;
						num = (short)783745042;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
						if (_theAFR.GatingOnDutMeasurement)
						{
							num = (short)1615724558;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					case 19:
						if (impedanceProfile.IsTCC)
						{
							num = (short)1939669004;
							num3 = (int)((IntPtr)num);
							continue;
						}
						advancedFixtureCharacterizationConfig.Name = text;
						num = (short)1068367882;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
					case 33:
						num = (short)1622868002;
						num3 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)555155486;
						num3 = (int)((IntPtr)num);
						continue;
					case 22:
						array2 = impedanceProfileOfMeasuredStd;
						num4 = 0;
						num = (short)505937929;
						num3 = (int)((IntPtr)num);
						continue;
					case 23:
						if (this.showOneWay)
						{
							num = (short)291635222;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					case 24:
					case 38:
						num = (short)757661722;
						num3 = (int)((IntPtr)num);
						continue;
					case 25:
						advancedFixtureCharacterizationConfig.Name = "Diff. " + text;
						num = (short)1600192514;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						ImpedanceProfile[] array3;
						int num5;
						if (num5 >= array3.Length)
						{
							num = (short)289800232;
							num3 = (int)((IntPtr)num);
							continue;
						}
						ImpedanceProfile impedanceProfile2 = array3[num5];
						num = (short)795803684;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						if (impedanceProfile.IsTDD)
						{
							num = (short)526975001;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1227423763;
						num3 = (int)((IntPtr)num);
						continue;
					case 28:
					case 42:
						num = (short)332202016;
						num3 = (int)((IntPtr)num);
						continue;
					case 29:
						return list;
					case 30:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						if (impedanceProfileOfMeasuredFixtureDut != null)
						{
							num = (short)1498021888;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2AC;
					}
					case 31:
					{
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut;
						if (impedanceProfileOfMeasuredFixtureDut != null)
						{
							num = (short)1123155976;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_84;
					}
					case 32:
					{
						if (num2 >= array.Length)
						{
							num = (short)1644429341;
							num3 = (int)((IntPtr)num);
							continue;
						}
						fixName = array[num2];
						calculatedFixtureCharacteristics = _theAFR.CalculatedFixtureChars[fixName];
						impedanceProfileOfMeasuredStd = calculatedFixtureCharacteristics.GetImpedanceProfileOfMeasuredStd();
						ImpedanceProfile[] impedanceProfileOfMeasuredFixtureDut = calculatedFixtureCharacteristics.GetImpedanceProfileOfMeasuredFixtureDut();
						num7 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_FixtureZ0();
						num8 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_Gate();
						num9 = calculatedFixtureCharacteristics.Get_Default_MarkerPosition_FixtureLength();
						num = (short)210567191;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 34:
						if (num4 >= array2.Length)
						{
							num = (short)70909955;
							num3 = (int)((IntPtr)num);
							continue;
						}
						array2[num4].IsOneWayData = true;
						num4++;
						num = (short)589627412;
						num3 = (int)((IntPtr)num);
						continue;
					case 35:
					{
						ImpedanceProfile impedanceProfile2;
						zprofileDut = impedanceProfile2;
						num = (short)1622999041;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 36:
					{
						ImpedanceProfile impedanceProfile2;
						if (string.Compare(impedanceProfile.NameOfParameter, impedanceProfile2.NameOfParameter, true) == 0)
						{
							num = (short)423297059;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num5;
						num5++;
						num = (short)969211928;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						num = (short)1744371713;
						if (num != 0)
						{
							goto IL_6D;
						}
						goto IL_6D;
					case 39:
						if (num4 >= array2.Length)
						{
							num = (short)1196425237;
							num3 = (int)((IntPtr)num);
							continue;
						}
						array2[num4].IsOneWayData = true;
						num4++;
						num = (short)2109800463;
						num3 = (int)((IntPtr)num);
						continue;
					case 41:
						goto IL_6D;
					case 43:
						goto IL_38;
					case 44:
						num = (short)591527940;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_38:
					array2 = impedanceProfileOfMeasuredStd;
					num4 = 0;
					num = (short)568918053;
					num3 = (int)((IntPtr)num);
					continue;
					IL_6D:
					num = (short)1952841745;
					num3 = (int)((IntPtr)num);
					continue;
					IL_84:
					advancedFixtureCharacterizationConfig = new AdvancedFixtureCharacterizationConfig(calculatedFixtureCharacteristics, impedanceProfile, zprofileDut);
					text = fixName.ToString().Replace("Fixture", "Z");
					num = (short)1097990171;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2AC:
					num7 /= 2.0;
					num8 /= 2.0;
					num9 /= 2.0;
					num = (short)75563051;
					num3 = (int)((IntPtr)num);
					continue;
					IL_4C6:
					advancedFixtureCharacterizationConfig.DefaultMarkerPositionMeasuringFixtureZ0 = num7;
					advancedFixtureCharacterizationConfig.MarkerPositionMeasuringFixtureZ0 = num7;
					impedanceProfile.GetXYData().GetItem2WhereItem1Equals(num7);
					advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = impedanceProfile.GetXYData().GetItem2WhereItem1Equals(num7);
					advancedFixtureCharacterizationConfig.MarkerPositionGatingS11FixtureOn1PortStandard = num8;
					advancedFixtureCharacterizationConfig.DefaultMarkerPositionGatingS11FixtureOn1PortStandard = num8;
					advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.GateStopA11 = num8 * 2.0;
					advancedFixtureCharacterizationConfig.MarkerPositionSettingDesiredFixtureLength = num9;
					advancedFixtureCharacterizationConfig.DefaultMarkerPositionSettingDesiredFixtureLength = num9;
					list.Add(advancedFixtureCharacterizationConfig);
					num4++;
					num = (short)1906245673;
					num3 = (int)((IntPtr)num);
					continue;
					IL_55D:
					advancedFixtureCharacterizationConfig.Name = "Comm. " + text;
					num = (short)890175499;
					num3 = (int)((IntPtr)num);
					continue;
					IL_66E:
					advancedFixtureCharacterizationConfig.TraceName = string.Format("{0} of {1} {2}", impedanceProfile.NameOfParameter, impedanceProfile.NameOfFixture, impedanceProfile.NameOfStd);
					num = (short)778960912;
					num3 = (int)((IntPtr)num);
				}
			}
			return list;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0012FAEC File Offset: 0x0012DCEC
		public void SetImpedanceBack()
		{
			short num = (short)550944134;
			short num2 = num;
			num = (short)992132486;
			switch (num2 == num)
			{
			default:
				num = (short)1562771456;
				break;
			case true:
				break;
			}
			num = (short)1852243969;
			if (num == 0)
			{
			}
			num = (short)336461824;
			if (num == 0)
			{
			}
			this.method_0();
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0012FB5C File Offset: 0x0012DD5C
		private void method_0()
		{
			short num = (short)1605894144;
			int num2 = (int)((IntPtr)num);
			IEnumerator<AdvancedFixtureCharacterizationConfig> enumerator;
			for (;;)
			{
				num = (short)223739905;
				if (num != 0)
				{
				}
				switch (num2)
				{
				default:
					if (this.theSameAFR.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)1013645314;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						enumerator = this.observableCollection_0.GetEnumerator();
						num = (short)669384705;
						num2 = (int)((IntPtr)num);
					}
					break;
				case 1:
					goto IL_76;
				case 2:
					return;
				}
			}
			IL_76:
			try
			{
				num = (short)2088173584;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theSameAFR.IsDifferential)
						{
							num = (short)395444231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1804861448;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTDD)
						{
							num = (short)1514733571;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theSameAFR.CharSettingsChanged();
						num = (short)1073807378;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)373161995;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_34E;
					case 5:
						num = (short)312475652;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)1595539470;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZSe - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)215547906;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theSameAFR.CharSettingsChanged();
						num = (short)1496055825;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff = advancedFixtureCharacterizationConfig.MeasuredFixtureZ0;
						this.theSameAFR.CharSettingsChanged();
						num = (short)302776326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.ZDiff - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)1083375626;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (Math.Abs(advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.Zcomn - advancedFixtureCharacterizationConfig.MeasuredFixtureZ0) > 5E-324)
						{
							num = (short)454950921;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FC;
					}
					case 13:
						num = (short)1784021004;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
						if (advancedFixtureCharacterizationConfig.IsTCC)
						{
							num = (short)500105229;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FC;
					}
					case 15:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)532021253;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig = enumerator.Current;
						num = (short)1365049344;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1548877839;
					num2 = (int)((IntPtr)num);
					continue;
					IL_FC:
					num = (short)807665665;
					num2 = (int)((IntPtr)num);
				}
				IL_34E:;
			}
			finally
			{
				num = (short)1272184832;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_3A4;
					case 2:
						enumerator.Dispose();
						num = (short)1027145729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)908722178;
					num2 = (int)((IntPtr)num);
				}
				IL_3A4:;
			}
			num = (short)983259012;
			short num3 = num;
			num = (short)1233803140;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)2004353024;
				break;
			}
			num = (short)455475200;
			if (num == 0)
			{
			}
		}

		// Token: 0x04000882 RID: 2178
		private bool showOneWay;

		// Token: 0x04000883 RID: 2179
		private AutoFixtureRemoval theSameAFR;

		// Token: 0x04000884 RID: 2180
		private ObservableCollection<AdvancedFixtureCharacterizationConfig> observableCollection_0;

		// Token: 0x04000885 RID: 2181
		private List<AdvancedFixtureCharacterizationConfig> list_0;
	}
}
