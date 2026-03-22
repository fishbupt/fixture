using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using PLTS.CmnPlot;

namespace AFR.UI
{
	// Token: 0x020000EF RID: 239
	[ComVisible(false)]
	public class AdvancedFixtureCharacterizationConfig : INotifyPropertyChanged
	{
		// Token: 0x14000021 RID: 33
		// (add) Token: 0x0600102B RID: 4139 RVA: 0x00111008 File Offset: 0x0010F208
		// (remove) Token: 0x0600102C RID: 4140 RVA: 0x001110E8 File Offset: 0x0010F2E8
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					IL_00:
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						short num = (short)1960706050;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num2)
							{
							case 0:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)284557313;
									if (num == 0)
									{
									}
									num = (short)1939341313;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							case 1:
								return;
							case 2:
								goto IL_06;
							}
							break;
							IL_06:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)1816460013;
							short num3 = num;
							num = (short)1906768621;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)167706624;
								if (num == 0)
								{
								}
								num = (short)264241152;
								num = (short)1381367808;
								num2 = (int)((IntPtr)num);
								break;
							}
						}
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					IL_00:
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						short num = (short)175505410;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num2)
							{
							case 0:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)230162433;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							case 1:
								return;
							case 2:
								goto IL_06;
							}
							break;
							IL_06:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)2102067201;
							if (num == 0)
							{
							}
							num = (short)844614209;
							short num3 = num;
							num = (short)402311745;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)333643776;
								num = (short)1872429056;
								if (num == 0)
								{
								}
								num = (short)310444032;
								num2 = (int)((IntPtr)num);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x001111CC File Offset: 0x0010F3CC
		private void OnPropertyChanged(string info)
		{
			short num = (short)1580992279;
			short num2 = num;
			num = (short)2117011223;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_9C:
				this.PropertyChanged(this, new PropertyChangedEventArgs(info));
				num = (short)1838546945;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)2105475072;
				if (num == 0)
				{
				}
				num = (short)139001856;
				num = (short)584318978;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				num = (short)9961473;
				if (num != 0)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_9C;
				case 1:
					return;
				default:
					if (this.PropertyChanged == null)
					{
						return;
					}
					num = (short)1374093312;
					num3 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0011129C File Offset: 0x0010F49C
		internal AdvancedFixtureCharacterizationConfig(CalculatedFixtureCharacteristics parent, ImpedanceProfile zprofileStd, ImpedanceProfile zprofileDut)
		{
			this._calculatedParentFixtureChars = parent;
			this._measuredStdImpedance = zprofileStd;
			this._measuredFixDutImpedance = zprofileDut;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x001112F4 File Offset: 0x0010F4F4
		public bool BelongToSameFixture(AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig_0)
		{
			short num = (short)2012348417;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					break;
				case 1:
					goto IL_BC;
				case 2:
					return true;
				case 3:
					return true;
				case 4:
					num = (short)1494089729;
					if (num == 0)
					{
					}
					if (this._calculatedParentFixtureChars.FixtureName == advancedFixtureCharacterizationConfig_0._calculatedParentFixtureChars.FixtureName)
					{
						num = (short)1761804291;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_108;
				case 5:
				{
					num = (short)1226875403;
					short num3 = num;
					num = (short)861512203;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4C;
					}
					goto Block_1;
				}
				default:
					goto IL_BC;
				}
				IL_4C:
				if (this._calculatedParentFixtureChars == advancedFixtureCharacterizationConfig_0._calculatedParentFixtureChars)
				{
					num = (short)1055260674;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)262209540;
				num2 = (int)((IntPtr)num);
				continue;
				IL_BC:
				if (this == advancedFixtureCharacterizationConfig_0)
				{
					num = (short)1109327877;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1396506624;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			goto IL_113;
			IL_108:
			num = (short)1892548608;
			return false;
			IL_113:
			num = (short)16515072;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00111428 File Offset: 0x0010F628
		public CalculatedFixtureCharacteristics CalculatedParentFixtureChars
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1441792001;
				if (num == 0)
				{
				}
				num = (short)2017001364;
				short num2 = num;
				num = (short)1148256148;
				switch (num2 == num)
				{
				default:
					num = (short)933888000;
					if (num == 0)
					{
					}
					num = (short)75825152;
					return this._calculatedParentFixtureChars;
				}
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x00111498 File Offset: 0x0010F698
		public ImpedanceProfile MeasuredStdImpedance
		{
			get
			{
				short num = (short)391567238;
				short num2 = num;
				num = (short)589682566;
				switch (num2 == num)
				{
				default:
					num = (short)1356398593;
					if (num == 0)
					{
					}
					num = (short)2034892800;
					if (num == 0)
					{
					}
					num = (short)1371078656;
					return this._measuredStdImpedance;
				}
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x00111508 File Offset: 0x0010F708
		public ImpedanceProfile MeasuredFixDutImpedance
		{
			get
			{
				short num = (short)266391782;
				short num2 = num;
				num = (short)1168167142;
				switch (num2 == num)
				{
				default:
					num = (short)874184705;
					if (num == 0)
					{
					}
					num = (short)1049034752;
					if (num == 0)
					{
					}
					num = (short)1238433792;
					return this._measuredFixDutImpedance;
				}
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00111578 File Offset: 0x0010F778
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x001115E8 File Offset: 0x0010F7E8
		public string Name
		{
			get
			{
				short num = (short)783679489;
				if (num == 0)
				{
				}
				num = (short)766195078;
				short num2 = num;
				num = (short)220870022;
				switch (num2 == num)
				{
				default:
					num = (short)1794441216;
					if (num == 0)
					{
					}
					num = (short)1924268032;
					return this._name;
				}
			}
			set
			{
				short num = (short)1578722768;
				short num2 = num;
				num = (short)957310416;
				switch (num2 == num)
				{
				default:
					num = (short)1758658561;
					if (num == 0)
					{
					}
					num = (short)687210496;
					if (num == 0)
					{
					}
					num = (short)91160576;
					this._name = value;
					this.OnPropertyChanged("Name");
					return;
				}
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00111664 File Offset: 0x0010F864
		public PortsOutputInputSignalModes SignalMode
		{
			get
			{
				short num = (short)472663226;
				short num2 = num;
				num = (short)1998931130;
				switch (num2 == num)
				{
				default:
					num = (short)1208942592;
					if (num == 0)
					{
					}
					num = (short)955580417;
					if (num == 0)
					{
					}
					num = (short)1078657024;
					return this._measuredStdImpedance.SignalMode;
				}
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x001116D8 File Offset: 0x0010F8D8
		public bool IsSingleEnded
		{
			get
			{
				short num = (short)726007809;
				if (num == 0)
				{
				}
				num = (short)322926168;
				short num2 = num;
				num = (short)618821208;
				switch (num2 == num)
				{
				default:
					num = (short)1038221312;
					if (num == 0)
					{
					}
					num = (short)479657984;
					return this._measuredStdImpedance.IsSingleEnded;
				}
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0011174C File Offset: 0x0010F94C
		public bool IsTDD
		{
			get
			{
				short num = (short)203678763;
				short num2 = num;
				num = (short)1043129387;
				switch (num2 == num)
				{
				default:
					num = (short)133431297;
					if (num == 0)
					{
					}
					num = (short)1742667776;
					if (num == 0)
					{
					}
					num = (short)1791164416;
					return this._measuredStdImpedance.IsTDD;
				}
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x001117C0 File Offset: 0x0010F9C0
		public bool IsTCC
		{
			get
			{
				short num = (short)498363509;
				short num2 = num;
				num = (short)1333423221;
				switch (num2 == num)
				{
				default:
					num = (short)652869633;
					if (num == 0)
					{
					}
					num = (short)1516371968;
					if (num == 0)
					{
					}
					num = (short)772997120;
					return this._measuredStdImpedance.IsTCC;
				}
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00111834 File Offset: 0x0010FA34
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x001118A4 File Offset: 0x0010FAA4
		public string TraceName
		{
			get
			{
				short num = (short)1473569768;
				short num2 = num;
				num = (short)737141736;
				switch (num2 == num)
				{
				default:
					num = (short)1936785408;
					if (num == 0)
					{
					}
					num = (short)1177485313;
					if (num == 0)
					{
					}
					num = (short)852557824;
					return this._traceName;
				}
			}
			set
			{
				short num = (short)147652609;
				if (num == 0)
				{
				}
				num = (short)434897036;
				short num2 = num;
				num = (short)628228236;
				switch (num2 == num)
				{
				default:
					num = (short)2108293120;
					if (num == 0)
					{
					}
					num = (short)1658912768;
					this._traceName = value;
					this.OnPropertyChanged("TraceName");
					return;
				}
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00111920 File Offset: 0x0010FB20
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x00111990 File Offset: 0x0010FB90
		public string PlotTitle
		{
			get
			{
				short num = (short)590855003;
				short num2 = num;
				num = (short)175946587;
				switch (num2 == num)
				{
				default:
					num = (short)1333264385;
					if (num == 0)
					{
					}
					num = (short)951386112;
					if (num == 0)
					{
					}
					num = (short)2126512128;
					return this._plotTitle;
				}
			}
			set
			{
				short num = (short)1625621632;
				short num2 = num;
				num = (short)508560512;
				switch (num2 == num)
				{
				default:
					num = (short)100925440;
					if (num == 0)
					{
					}
					num = (short)1291714561;
					if (num == 0)
					{
					}
					num = (short)226230272;
					this._plotTitle = value;
					this.OnPropertyChanged("PlotTitle");
					return;
				}
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x00111A0C File Offset: 0x0010FC0C
		// (set) Token: 0x0600103E RID: 4158 RVA: 0x00111A7C File Offset: 0x0010FC7C
		public XYScale PriorPlotScale
		{
			[CompilerGenerated]
			get
			{
				short num = (short)140376141;
				short num2 = num;
				num = (short)1238497357;
				switch (num2 == num)
				{
				default:
					num = (short)1579089921;
					if (num == 0)
					{
					}
					num = (short)1371144192;
					if (num == 0)
					{
					}
					num = (short)1151270912;
					return this.<PriorPlotScale>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)476553595;
				short num2 = num;
				num = (short)1968021883;
				switch (num2 == num)
				{
				default:
					num = (short)264241153;
					if (num == 0)
					{
					}
					num = (short)1432944640;
					if (num == 0)
					{
					}
					num = (short)47448064;
					this.<PriorPlotScale>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x00111AEC File Offset: 0x0010FCEC
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x00111B5C File Offset: 0x0010FD5C
		public double MarkerPositionMeasuringFixtureZ0
		{
			get
			{
				short num = (short)612127876;
				short num2 = num;
				num = (short)617501828;
				switch (num2 == num)
				{
				default:
					num = (short)237502464;
					if (num == 0)
					{
					}
					num = (short)362217473;
					if (num == 0)
					{
					}
					num = (short)950861824;
					return this._markerPositionMeasuringFixtureZ0;
				}
			}
			set
			{
				short num = (short)1839237457;
				short num2 = num;
				num = (short)1830455633;
				switch (num2 == num)
				{
				default:
					num = (short)1279590401;
					if (num == 0)
					{
					}
					num = (short)680263680;
					if (num == 0)
					{
					}
					num = (short)914423808;
					this._markerPositionMeasuringFixtureZ0 = value;
					this.OnPropertyChanged("MarkerPositionMeasuringFixtureZ0");
					return;
				}
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00111BD8 File Offset: 0x0010FDD8
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x00111C48 File Offset: 0x0010FE48
		public double DefaultMarkerPositionMeasuringFixtureZ0
		{
			get
			{
				short num = (short)1366201534;
				short num2 = num;
				num = (short)1522963646;
				switch (num2 == num)
				{
				default:
					num = (short)1827995649;
					if (num == 0)
					{
					}
					num = (short)2119761920;
					if (num == 0)
					{
					}
					num = (short)734855168;
					return this._defaultMarkerPositionMeasuringFixtureZ0;
				}
			}
			set
			{
				short num = (short)139644780;
				short num2 = num;
				num = (short)1789316972;
				switch (num2 == num)
				{
				default:
					num = (short)939720705;
					if (num == 0)
					{
					}
					num = (short)1210187776;
					if (num == 0)
					{
					}
					num = (short)499187712;
					this._defaultMarkerPositionMeasuringFixtureZ0 = value;
					this.OnPropertyChanged("DefaultMarkerPositionMeasuringFixtureZ0");
					return;
				}
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00111CC4 File Offset: 0x0010FEC4
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x00111D34 File Offset: 0x0010FF34
		public double MeasuredFixtureZ0
		{
			get
			{
				short num = (short)209717398;
				short num2 = num;
				num = (short)2021460118;
				switch (num2 == num)
				{
				default:
					num = (short)2024407041;
					if (num == 0)
					{
					}
					num = (short)679346176;
					if (num == 0)
					{
					}
					num = (short)1692925952;
					return this._measuredFixtureZ0;
				}
			}
			set
			{
				short num = (short)706151828;
				short num2 = num;
				num = (short)968820116;
				switch (num2 == num)
				{
				default:
					num = (short)1884225537;
					if (num == 0)
					{
					}
					num = (short)1255473152;
					if (num == 0)
					{
					}
					num = (short)588251136;
					this._measuredFixtureZ0 = value;
					this.OnPropertyChanged("MeasuredFixtureZ0");
					return;
				}
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00111DB0 File Offset: 0x0010FFB0
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x00111E20 File Offset: 0x00110020
		public double MarkerPositionGatingS11FixtureOn1PortStandard
		{
			get
			{
				short num = (short)881634737;
				short num2 = num;
				num = (short)1125625265;
				switch (num2 == num)
				{
				default:
					num = (short)697106432;
					if (num == 0)
					{
					}
					num = (short)750583809;
					if (num == 0)
					{
					}
					num = (short)927662080;
					return this._markerPositionGatingS11FixtureOn1PortStandard;
				}
			}
			set
			{
				short num = (short)1427570689;
				if (num == 0)
				{
				}
				num = (short)1919576548;
				short num2 = num;
				num = (short)1207265764;
				switch (num2 == num)
				{
				default:
					num = (short)2063007744;
					if (num == 0)
					{
					}
					num = (short)468910080;
					this._markerPositionGatingS11FixtureOn1PortStandard = value;
					this.OnPropertyChanged("MarkerPositionGatingS11FixtureOn1PortStandard");
					return;
				}
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00111E9C File Offset: 0x0011009C
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x00111F0C File Offset: 0x0011010C
		public double DefaultMarkerPositionGatingS11FixtureOn1PortStandard
		{
			get
			{
				short num = (short)434884312;
				short num2 = num;
				num = (short)1830473432;
				switch (num2 == num)
				{
				default:
					num = (short)556662785;
					if (num == 0)
					{
					}
					num = (short)1220411392;
					if (num == 0)
					{
					}
					num = (short)131792896;
					return this._defaultMarkerPositionGatingS11FixtureOn1PortStandard;
				}
			}
			set
			{
				short num = (short)1037636173;
				short num2 = num;
				num = (short)220205645;
				switch (num2 == num)
				{
				default:
					num = (short)1144586241;
					if (num == 0)
					{
					}
					num = (short)269287424;
					if (num == 0)
					{
					}
					num = (short)699465728;
					this._defaultMarkerPositionGatingS11FixtureOn1PortStandard = value;
					this.OnPropertyChanged("DefaultMarkerPositionGatingS11FixtureOn1PortStandard");
					return;
				}
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00111F88 File Offset: 0x00110188
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x00111FF8 File Offset: 0x001101F8
		public double MarkerPositionSettingDesiredFixtureLength
		{
			get
			{
				short num = (short)1894387824;
				short num2 = num;
				num = (short)1119686768;
				switch (num2 == num)
				{
				default:
					num = (short)123076609;
					if (num == 0)
					{
					}
					num = (short)1330839552;
					if (num == 0)
					{
					}
					num = (short)904724480;
					return this._markerPositionSettingDesiredFixtureLength;
				}
			}
			set
			{
				short num = (short)1529613501;
				short num2 = num;
				num = (short)213716157;
				switch (num2 == num)
				{
				default:
					num = (short)1823932417;
					if (num == 0)
					{
					}
					num = (short)1310720;
					if (num == 0)
					{
					}
					num = (short)163577856;
					this._markerPositionSettingDesiredFixtureLength = value;
					this.OnPropertyChanged("MarkerPositionSettingDesiredFixtureLength");
					return;
				}
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00112074 File Offset: 0x00110274
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x001120E4 File Offset: 0x001102E4
		public double DefaultMarkerPositionSettingDesiredFixtureLength
		{
			get
			{
				short num = (short)2015861449;
				short num2 = num;
				num = (short)2053151433;
				switch (num2 == num)
				{
				default:
					num = (short)1157955585;
					if (num == 0)
					{
					}
					num = (short)101449728;
					if (num == 0)
					{
					}
					num = (short)1843527680;
					return this._defaultMarkerPositionSettingDesiredFixtureLength;
				}
			}
			set
			{
				short num = (short)1725734822;
				short num2 = num;
				num = (short)1334747046;
				switch (num2 == num)
				{
				default:
					num = (short)497680384;
					if (num == 0)
					{
					}
					num = (short)1345519617;
					if (num == 0)
					{
					}
					num = (short)1140981760;
					this._defaultMarkerPositionSettingDesiredFixtureLength = value;
					this.OnPropertyChanged("DefaultMarkerPositionSettingDesiredFixtureLength");
					return;
				}
			}
		}

		// Token: 0x040007A4 RID: 1956
		private readonly CalculatedFixtureCharacteristics _calculatedParentFixtureChars;

		// Token: 0x040007A5 RID: 1957
		private readonly ImpedanceProfile _measuredStdImpedance;

		// Token: 0x040007A6 RID: 1958
		private readonly ImpedanceProfile _measuredFixDutImpedance;

		// Token: 0x040007A7 RID: 1959
		private string _name = string.Empty;

		// Token: 0x040007A8 RID: 1960
		private string _traceName = string.Empty;

		// Token: 0x040007A9 RID: 1961
		private string _plotTitle = string.Empty;

		// Token: 0x040007AB RID: 1963
		private double _markerPositionMeasuringFixtureZ0;

		// Token: 0x040007AC RID: 1964
		private double _defaultMarkerPositionMeasuringFixtureZ0;

		// Token: 0x040007AD RID: 1965
		private double _measuredFixtureZ0 = 50.0;

		// Token: 0x040007AE RID: 1966
		private double _markerPositionGatingS11FixtureOn1PortStandard;

		// Token: 0x040007AF RID: 1967
		private double _defaultMarkerPositionGatingS11FixtureOn1PortStandard;

		// Token: 0x040007B0 RID: 1968
		private double _markerPositionSettingDesiredFixtureLength;

		// Token: 0x040007B1 RID: 1969
		private double _defaultMarkerPositionSettingDesiredFixtureLength;
	}
}
