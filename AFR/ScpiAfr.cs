using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using AFR.Data;
using AFR.UI;

namespace AFR
{
	// Token: 0x02000098 RID: 152
	[ComVisible(false)]
	public class ScpiAfr
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x000A91FC File Offset: 0x000A73FC
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x000A926C File Offset: 0x000A746C
		public string IDN
		{
			[CompilerGenerated]
			get
			{
				short num = (short)177733633;
				if (num == 0)
				{
				}
				num = (short)621132261;
				short num2 = num;
				num = (short)174701029;
				switch (num2 == num)
				{
				default:
					num = (short)1977876480;
					if (num == 0)
					{
					}
					num = (short)1455620096;
					return this.string_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)994843281;
				short num2 = num;
				num = (short)1463949969;
				switch (num2 == num)
				{
				default:
					num = (short)2007433217;
					if (num == 0)
					{
					}
					num = (short)2018181120;
					if (num == 0)
					{
					}
					num = (short)385089536;
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000A92DC File Offset: 0x000A74DC
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x000A934C File Offset: 0x000A754C
		public AutoFixtureRemoval AutoFixtureRemoval_0
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1340928712;
				short num2 = num;
				num = (short)1403843272;
				switch (num2 == num)
				{
				default:
					num = (short)721354752;
					if (num == 0)
					{
					}
					num = (short)198639617;
					if (num == 0)
					{
					}
					num = (short)646447104;
					return this.autoFixtureRemoval_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1431835272;
				short num2 = num;
				num = (short)807998088;
				switch (num2 == num)
				{
				default:
					num = (short)2038824961;
					if (num == 0)
					{
					}
					num = (short)979566592;
					if (num == 0)
					{
					}
					num = (short)1017446400;
					this.autoFixtureRemoval_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000A93BC File Offset: 0x000A75BC
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x000A942C File Offset: 0x000A762C
		public string VisaAddress
		{
			[CompilerGenerated]
			get
			{
				short num = (short)946365296;
				short num2 = num;
				num = (short)934962032;
				switch (num2 == num)
				{
				default:
					num = (short)2136539137;
					if (num == 0)
					{
					}
					num = (short)768737280;
					if (num == 0)
					{
					}
					num = (short)1935278080;
					return this.string_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)823098557;
				short num2 = num;
				num = (short)1306819773;
				switch (num2 == num)
				{
				default:
					num = (short)1006436353;
					if (num == 0)
					{
					}
					num = (short)978386944;
					if (num == 0)
					{
					}
					num = (short)1183055872;
					this.string_1 = value;
					return;
				}
			}
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x000A949C File Offset: 0x000A769C
		public void Init()
		{
			for (;;)
			{
				this.AutoFixtureRemoval_0 = null;
				this.FixtureInputs = SignalingModes.SingleEnded;
				this.FixtureCount = 2;
				this.FixtureRefZ = CalibrationReferenceZ0Option.SystemZ0;
				this.FixtureRefZValue = 50.0;
				this.FixtureCorrectMatch = true;
				this.FixtureCorrectLength = false;
				this.FixtureBandLimited = false;
				this.FixtureUseDut = false;
				this.Tab1UseThrus = false;
				this.SetSysZ = false;
				this.useFixtureOpenShortStdCollection_0 = null;
				this.UseOpenA1 = false;
				this.UseOpenB1 = false;
				this.UseShortA1 = false;
				this.UseShortB1 = false;
				this.Use2XThru = false;
				this.Use2nd2XThru = false;
				this.UseFixturedDut = false;
				this.InFixtureThruType = ThruTypesBetweenFixtures.KnownThru;
				this.InFixtureThruLen = 0.0;
				this.File2XThru = string.Empty;
				this.File2nd2XThru = string.Empty;
				this.FileFixturedDut = string.Empty;
				this.FileOpenA1 = string.Empty;
				this.FileOpenB1 = string.Empty;
				this.FileShortA1 = string.Empty;
				this.FileShortB1 = string.Empty;
				this.PortRemap2XThru = null;
				this.PortRemap2nd2XThru = null;
				this.PortRemapFixturedDut = null;
				this.PortRemapOpenA1 = null;
				this.PortRemapOpenB1 = null;
				this.PortRemapShortA1 = null;
				this.PortRemapShortB1 = null;
				this.ZASingleEnded = 50.0;
				this.ZBSingleEnded = 50.0;
				this.ZADifferential = 100.0;
				this.ZBDifferential = 100.0;
				this.ZACommonMode = 25.0;
				this.ZBCommonMode = 25.0;
				this.ImMethod = ImpedanceMethod.Default;
				short num = (short)1668808706;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_2CD;
					case 1:
						for (;;)
						{
							this.ImMethod = ImpedanceMethod.Auto;
							num = (short)2065043885;
							short num3 = num;
							num = (short)278925741;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							case 1:
								goto IL_FD;
							}
							goto Block_2;
						}
						IL_FD:
						num = (short)1032454144;
						if (num == 0)
						{
						}
						num = (short)1914634243;
						num2 = (int)((IntPtr)num);
						continue;
						Block_2:
						num = (short)1329528832;
						goto IL_FD;
					case 2:
						if (UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set)
						{
							num = (short)433979393;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_17;
					case 3:
						num = (short)92798977;
						if (num == 0)
						{
							goto IL_17;
						}
						goto IL_17;
					}
					break;
					IL_17:
					this.ZMakerXValue = null;
					this.FixtureAGate = null;
					this.FixtureBGate = null;
					this.FixtureALength = null;
					this.FixtureBLength = null;
					this.FixtureAFile = string.Empty;
					this.FixtureBFile = string.Empty;
					this.SaveFileType = DataFileTypes.TouchStone;
					num = (short)1345060864;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_2CD:
			this.SaveFilePortsOrient = ((AutoFixtureRemoval._runningMode == RunningModeOption.OnPLTS) ? FixtureFilePortOrientationOption.PLTS : FixtureFilePortOrientationOption.PNA);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000A9788 File Offset: 0x000A7988
		public void LoadAfrSettingsFromFile(string filePath)
		{
			short num = (short)559546368;
			switch (num)
			{
			}
			UserPresetSaveFixture saveFixture;
			for (;;)
			{
				AFRUserPreset.Instance.LoadDocFromFile(filePath);
				UserPresetDescribeFixture describeFixture = AFRUserPreset.Instance.DescribeFixture;
				num = (short)1902641154;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					PresetDataFileTypes saveFileType;
					switch (num2)
					{
					case 0:
						goto IL_363;
					case 1:
						return;
					case 2:
					{
						if (describeFixture == null)
						{
							num = (short)126943243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.FixtureInputs = describeFixture.FixInputsOption;
						this.FixtureCount = describeFixture.NumOfFixtures;
						int calRefZ0Option = (int)describeFixture.CalRefZ0Option;
						this.FixtureRefZ = (CalibrationReferenceZ0Option)calRefZ0Option;
						this.FixtureRefZValue = describeFixture.FixtureRefZValue;
						this.FixtureCorrectMatch = describeFixture.CorrectMatch;
						this.FixtureCorrectLength = describeFixture.CorrectLength;
						this.FixtureBandLimited = describeFixture.BandLimitedDevice;
						this.FixtureUseDut = describeFixture.UseFixturedDut;
						this.Tab1UseThrus = describeFixture.UseThrus;
						this.SetSysZ = describeFixture.SetSysZ;
						UserPresetSpecifyStandards specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
						num = (short)305135622;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						this.FixtureBFile = this.GetFixtureFilePath(FixtureNames.FixtureB, saveFixture.FixtureFileFolder, saveFixture.FixtureFileBaseName, saveFixture.SaveFileType);
						num = (short)199819274;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)776667136;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						switch (saveFileType)
						{
						case PresetDataFileTypes.TouchStone:
							this.SaveFileType = DataFileTypes.TouchStone;
							num = (short)1707016199;
							num2 = (int)((IntPtr)num);
							continue;
						case PresetDataFileTypes.TouchStone2:
							this.SaveFileType = DataFileTypes.TouchStone2;
							num = (short)405733384;
							num2 = (int)((IntPtr)num);
							continue;
						case PresetDataFileTypes.Citifile:
							this.SaveFileType = DataFileTypes.Citifile;
							num = (short)1245052940;
							num2 = (int)((IntPtr)num);
							continue;
						default:
						{
							num = (short)1175015390;
							short num3 = num;
							num = (short)229986270;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_21;
							default:
								num = (short)813105152;
								if (num == 0)
								{
								}
								num = (short)80740356;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
					case 6:
					{
						UserPresetSpecifyStandards specifyStandards;
						if (specifyStandards == null)
						{
							num = (short)1172176896;
							num = (short)269156353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.UseOpenA1 = specifyStandards.UseOpenA1;
						this.UseOpenB1 = specifyStandards.UseOpenB1;
						this.UseShortA1 = specifyStandards.UseShortA1;
						this.UseShortB1 = specifyStandards.UseShortB1;
						this.Use2XThru = specifyStandards.Use2XThru;
						this.Use2nd2XThru = specifyStandards.Use2nd2XThru;
						this.UseFixturedDut = specifyStandards.UseFixturedDut;
						int inFixtureThruType = (int)specifyStandards.InFixtureThruType;
						this.InFixtureThruType = (ThruTypesBetweenFixtures)inFixtureThruType;
						this.InFixtureThruLen = specifyStandards.InFixtureThruLen;
						saveFixture = AFRUserPreset.Instance.SaveFixture;
						this.FixtureAFile = this.GetFixtureFilePath(FixtureNames.FixtureA, saveFixture.FixtureFileFolder, saveFixture.FixtureFileBaseName, saveFixture.SaveFileType);
						num = (short)1128005641;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					case 8:
					case 12:
						goto IL_378;
					case 9:
						if (this.FixtureCount > 1)
						{
							num = (short)2115371011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 10:
						goto IL_21;
					case 11:
						return;
					}
					break;
					IL_21:
					saveFileType = saveFixture.SaveFileType;
					num = (short)1933443077;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_363:
			num = (short)433455105;
			if (num != 0)
			{
			}
			IL_378:
			int saveFilePortsOrient = (int)saveFixture.SaveFilePortsOrient;
			this.SaveFilePortsOrient = (FixtureFilePortOrientationOption)saveFilePortsOrient;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x000A9B20 File Offset: 0x000A7D20
		public string GetFixtureFilePath(FixtureNames fixtName, string folder, string baseName, PresetDataFileTypes dataFormat)
		{
			string str;
			string fixtureFileExtension;
			short num;
			for (;;)
			{
				str = folder.Trim().TrimEnd(new char[]
				{
					'\\',
					'/'
				}) + "\\" + baseName.Trim();
				fixtureFileExtension = this.GetFixtureFileExtension(dataFormat);
				num = (short)13631494;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (fixtName == FixtureNames.FixtureA)
						{
							num = (short)411893765;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)36580584;
						short num3 = num;
						num = (short)1277177064;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F;
						}
						goto Block_4;
					}
					case 1:
						if (this.FixtureCount == 2)
						{
							num = (short)1252589568;
							num = (short)1933705217;
							if (num == 0)
							{
							}
							num = (short)2090467331;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1316749316;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_191;
					case 3:
						num = (short)2044395520;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.FixtureCount > 2)
						{
							num = (short)514457607;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_199;
					case 5:
						goto IL_19F;
					case 6:
						if (this.FixtureCount == 1)
						{
							goto IL_0F;
						}
						num = (short)431947777;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_1AC;
					}
					break;
					IL_0F:
					num = (short)1634795522;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)1039532032;
			if (num == 0)
			{
			}
			return str + "_2" + fixtureFileExtension;
			IL_191:
			return str + fixtureFileExtension;
			IL_199:
			throw new NotImplementedException();
			IL_19F:
			return str + "_1" + fixtureFileExtension;
			IL_1AC:
			return str + "_" + fixtName.GetFixtureNumberString() + fixtureFileExtension;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x000A9CEC File Offset: 0x000A7EEC
		public string GetFixtureFileExtension(PresetDataFileTypes dataFormat)
		{
			string result;
			short num;
			for (;;)
			{
				result = string.Empty;
				num = (short)587268097;
				if (num != 0)
				{
				}
				num = (short)1278410757;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						result = ".cti";
						num = (short)163250182;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 6:
						return result;
					case 2:
						goto IL_133;
					case 3:
						if (this.FixtureInputs == SignalingModes.SingleEnded)
						{
							num = (short)329777156;
							num2 = (int)((IntPtr)num);
							continue;
						}
						result = ".s4p";
						num = (short)1998782465;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)1912341187;
						short num3 = num;
						num = (short)2013725379;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_133;
						default:
							num = (short)849936384;
							if (num == 0)
							{
							}
							result = ".s2p";
							num = (short)487325698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						if (dataFormat == PresetDataFileTypes.Citifile)
						{
							num = (short)348454912;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)686620675;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_133:
			num = (short)1009647616;
			return result;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000A9E38 File Offset: 0x000A8038
		public void SaveAfrSettingsToFile(string filePath)
		{
			short num = (short)699531264;
			switch (num)
			{
			}
			UserPresetSaveFixture saveFixture;
			for (;;)
			{
				num = (short)1685018475;
				short num2 = num;
				num = (short)1059346283;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_3B1:
					num = (short)1374945280;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_3C8;
				default:
					goto IL_3C8;
				}
				UserPresetDescribeFixture describeFixture;
				string fileName;
				for (;;)
				{
					IL_340:
					switch (num3)
					{
					case 0:
					case 2:
						goto IL_42E;
					case 1:
					{
						if (describeFixture == null)
						{
							num = (short)404291584;
							num = (short)699727888;
							num3 = (int)((IntPtr)num);
							continue;
						}
						describeFixture.FixInputsOption = this.FixtureInputs;
						describeFixture.NumOfFixtures = this.FixtureCount;
						int fixtureRefZ = (int)this.FixtureRefZ;
						describeFixture.CalRefZ0Option = (PresetCalRefZ0Option)fixtureRefZ;
						describeFixture.FixtureRefZValue = this.FixtureRefZValue;
						describeFixture.CorrectMatch = this.FixtureCorrectMatch;
						describeFixture.CorrectLength = this.FixtureCorrectLength;
						describeFixture.BandLimitedDevice = this.FixtureBandLimited;
						describeFixture.UseFixturedDut = this.FixtureUseDut;
						describeFixture.UseThrus = this.Tab1UseThrus;
						describeFixture.SetSysZ = this.SetSysZ;
						UserPresetSpecifyStandards specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
						num = (short)990511114;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (this.FixtureCount == 2)
						{
							num = (short)175570952;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42E;
					case 4:
						num = (short)544800771;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						return;
					case 6:
					{
						DataFileTypes saveFileType;
						switch (saveFileType)
						{
						case DataFileTypes.TouchStone:
							saveFixture.SaveFileType = PresetDataFileTypes.TouchStone;
							num = (short)4259853;
							num3 = (int)((IntPtr)num);
							continue;
						case DataFileTypes.TouchStone2:
							saveFixture.SaveFileType = PresetDataFileTypes.TouchStone2;
							num = (short)976224268;
							num3 = (int)((IntPtr)num);
							continue;
						case DataFileTypes.Citifile:
							saveFixture.SaveFileType = PresetDataFileTypes.Citifile;
							num = (short)1221001223;
							num3 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1669267457;
							if (num == 0)
							{
							}
							num = (short)1100611601;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
					case 9:
					case 12:
					case 13:
						num = (short)200343563;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_C9;
					case 10:
					{
						UserPresetSpecifyStandards specifyStandards;
						if (specifyStandards == null)
						{
							num = (short)633470981;
							num3 = (int)((IntPtr)num);
							continue;
						}
						specifyStandards.UseOpenA1 = this.UseOpenA1;
						specifyStandards.UseOpenB1 = this.UseOpenB1;
						specifyStandards.UseShortA1 = this.UseShortA1;
						specifyStandards.UseShortB1 = this.UseShortB1;
						specifyStandards.Use2XThru = this.Use2XThru;
						specifyStandards.Use2nd2XThru = this.Use2nd2XThru;
						specifyStandards.UseFixturedDut = this.UseFixturedDut;
						int inFixtureThruType = (int)this.InFixtureThruType;
						specifyStandards.InFixtureThruType = (PresetThruTypesBetweenFixtures)inFixtureThruType;
						specifyStandards.InFixtureThruLen = this.InFixtureThruLen;
						saveFixture = AFRUserPreset.Instance.SaveFixture;
						DataFileTypes saveFileType = this.SaveFileType;
						num = (short)262275078;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						if (this.FixtureCount != 1)
						{
							num = (short)903282692;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C9;
					case 14:
					{
						string[] array = fileName.Split(new char[]
						{
							'.'
						}, StringSplitOptions.None);
						saveFixture.FixtureFileBaseName = array[0];
						num = (short)2107179010;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						if (this.FixtureCount == 1)
						{
							num = (short)975896590;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_391;
					case 16:
						return;
					case 17:
						num = (short)600113161;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_C9:
					saveFixture.FixtureFileFolder = Path.GetDirectoryName(this.FixtureAFile);
					fileName = Path.GetFileName(this.FixtureAFile);
					num = (short)2089353231;
					num3 = (int)((IntPtr)num);
				}
				continue;
				IL_391:
				string[] array2 = fileName.Split(new char[]
				{
					'_'
				}, StringSplitOptions.None);
				saveFixture.FixtureFileBaseName = array2[0];
				goto IL_3B1;
				IL_3C8:
				num = (short)2104688640;
				if (num == 0)
				{
				}
				describeFixture = AFRUserPreset.Instance.DescribeFixture;
				num = (short)1256062977;
				num3 = (int)((IntPtr)num);
				goto IL_340;
			}
			IL_42E:
			int saveFilePortsOrient = (int)this.SaveFilePortsOrient;
			saveFixture.SaveFilePortsOrient = (PresetFixturePortOrientation)saveFilePortsOrient;
			AFRUserPreset.Instance.SaveSettingsToFile(filePath);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000AA294 File Offset: 0x000A8494
		private void method_0()
		{
			short num = (short)1287061507;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 6:
				case 11:
					num = (short)1689255940;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)666155627;
					short num3 = num;
					num = (short)223591019;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_194;
					default:
						num = (short)1111556096;
						if (num == 0)
						{
						}
						this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureA;
						num = (short)355860491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					num = (short)1196883969;
					if (num == 0)
					{
						goto IL_194;
					}
					goto IL_194;
				case 3:
					goto IL_162;
				case 4:
					if (this.signalingModes_0 == SignalingModes.Differential)
					{
						num = (short)814546952;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.AutoFixtureRemoval_0.SelectedSingleEndedMultiPortsMeasurements = this.FixtureCount;
					num = (short)1248854029;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				case 13:
					goto IL_255;
				case 7:
					if (this.int_0 == 1)
					{
						num = (short)161546241;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1945763850;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					this.AutoFixtureRemoval_0.SelectedDifferentialMultiPortsMeasurements = this.FixtureCount * 2;
					num = (short)1482620933;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					break;
				case 10:
					if (this.int_0 == 2)
					{
						num = (short)541458434;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureA1B16;
					num = (short)1743978502;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					num = (short)1279590400;
					this.AutoFixtureRemoval_0 = new AutoFixtureRemoval();
					num = (short)1646723081;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_162;
				}
				IL_97:
				this.AutoFixtureRemoval_0.FixInputsOption = this.FixtureInputs;
				num = (short)265945095;
				num2 = (int)((IntPtr)num);
				continue;
				IL_162:
				if (this.AutoFixtureRemoval_0 == null)
				{
					num = (short)1990852620;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_97;
				IL_194:
				this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureAB;
				num = (short)1787822080;
				num2 = (int)((IntPtr)num);
			}
			IL_255:
			this.AutoFixtureRemoval_0.ResetSelectedStandards();
			this.AutoFixtureRemoval_0.ResetDeembeddingSettings();
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x000AA50C File Offset: 0x000A870C
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x000AA57C File Offset: 0x000A877C
		public SignalingModes FixtureInputs
		{
			get
			{
				short num = (short)1575920947;
				short num2 = num;
				num = (short)541304115;
				switch (num2 == num)
				{
				default:
					num = (short)1689518080;
					if (num == 0)
					{
					}
					num = (short)1534066689;
					if (num == 0)
					{
					}
					num = (short)1312555008;
					return this.signalingModes_0;
				}
			}
			set
			{
				short num = (short)281938755;
				short num2 = num;
				num = (short)1346177859;
				switch (num2 == num)
				{
				default:
					num = (short)2089091073;
					if (num == 0)
					{
					}
					num = (short)866320384;
					if (num == 0)
					{
					}
					num = (short)203948032;
					this.signalingModes_0 = value;
					this.method_0();
					return;
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x000AA5F4 File Offset: 0x000A87F4
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x000AA664 File Offset: 0x000A8864
		public int FixtureCount
		{
			get
			{
				short num = (short)2067039069;
				short num2 = num;
				num = (short)853312349;
				switch (num2 == num)
				{
				default:
					num = (short)48627713;
					if (num == 0)
					{
					}
					num = (short)1370816512;
					if (num == 0)
					{
					}
					num = (short)1827274752;
					return this.int_0;
				}
			}
			set
			{
				short num = (short)1889998622;
				short num2 = num;
				num = (short)1653479198;
				switch (num2 == num)
				{
				default:
					num = (short)1387790336;
					if (num == 0)
					{
					}
					num = (short)461176833;
					if (num == 0)
					{
					}
					num = (short)1530134528;
					this.int_0 = value;
					this.method_0();
					return;
				}
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x000AA6DC File Offset: 0x000A88DC
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x000AA74C File Offset: 0x000A894C
		public bool FixtureCorrectMatch
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1449053842;
				short num2 = num;
				num = (short)622710418;
				switch (num2 == num)
				{
				default:
					num = (short)208863233;
					if (num == 0)
					{
					}
					num = (short)1026097152;
					if (num == 0)
					{
					}
					num = (short)344850432;
					return this.bool_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)525230487;
				short num2 = num;
				num = (short)1450467735;
				switch (num2 == num)
				{
				default:
					num = (short)1470103553;
					if (num == 0)
					{
					}
					num = (short)586219520;
					if (num == 0)
					{
					}
					num = (short)401276928;
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x000AA7BC File Offset: 0x000A89BC
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x000AA82C File Offset: 0x000A8A2C
		public bool FixtureCorrectLength
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1805189121;
				if (num == 0)
				{
				}
				num = (short)530903167;
				short num2 = num;
				num = (short)706015359;
				switch (num2 == num)
				{
				default:
					num = (short)2126577664;
					if (num == 0)
					{
					}
					num = (short)233570304;
					return this.bool_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)112863909;
				short num2 = num;
				num = (short)1229269669;
				switch (num2 == num)
				{
				default:
					num = (short)1282015232;
					if (num == 0)
					{
					}
					num = (short)1414266881;
					if (num == 0)
					{
					}
					num = (short)133693440;
					this.bool_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x000AA89C File Offset: 0x000A8A9C
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x000AA90C File Offset: 0x000A8B0C
		public bool FixtureBandLimited
		{
			[CompilerGenerated]
			get
			{
				short num = (short)834604797;
				short num2 = num;
				num = (short)1834815229;
				switch (num2 == num)
				{
				default:
					num = (short)620036097;
					if (num == 0)
					{
					}
					num = (short)1759444992;
					if (num == 0)
					{
					}
					num = (short)1134034944;
					return this.bool_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1929289492;
				short num2 = num;
				num = (short)1161010964;
				switch (num2 == num)
				{
				default:
					num = (short)1736245249;
					if (num == 0)
					{
					}
					num = (short)205127680;
					if (num == 0)
					{
					}
					num = (short)1274806272;
					this.bool_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x000AA97C File Offset: 0x000A8B7C
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x000AA9EC File Offset: 0x000A8BEC
		public bool FixtureUseDut
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2123132871;
				short num2 = num;
				num = (short)1602449351;
				switch (num2 == num)
				{
				default:
					num = (short)335544321;
					if (num == 0)
					{
					}
					num = (short)452526080;
					if (num == 0)
					{
					}
					num = (short)1608450048;
					return this.bool_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)193245991;
				short num2 = num;
				num = (short)615691047;
				switch (num2 == num)
				{
				default:
					num = (short)1114439681;
					if (num == 0)
					{
					}
					num = (short)239075328;
					if (num == 0)
					{
					}
					num = (short)1295056896;
					this.bool_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000AAA5C File Offset: 0x000A8C5C
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x000AAACC File Offset: 0x000A8CCC
		public CalibrationReferenceZ0Option FixtureRefZ
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1867840511;
				short num2 = num;
				num = (short)761658367;
				switch (num2 == num)
				{
				default:
					num = (short)634650625;
					if (num == 0)
					{
					}
					num = (short)957612032;
					if (num == 0)
					{
					}
					num = (short)1925251072;
					return this.calibrationReferenceZ0Option_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1171521537;
				if (num == 0)
				{
				}
				num = (short)1846857660;
				short num2 = num;
				num = (short)279171004;
				switch (num2 == num)
				{
				default:
					num = (short)374931456;
					if (num == 0)
					{
					}
					num = (short)2054946816;
					this.calibrationReferenceZ0Option_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x000AAB3C File Offset: 0x000A8D3C
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x000AABAC File Offset: 0x000A8DAC
		public double FixtureRefZValue
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1924292143;
				short num2 = num;
				num = (short)570056239;
				switch (num2 == num)
				{
				default:
					num = (short)2080833537;
					if (num == 0)
					{
					}
					num = (short)1242234880;
					if (num == 0)
					{
					}
					num = (short)1872560128;
					return this.double_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1069623444;
				short num2 = num;
				num = (short)1060907156;
				switch (num2 == num)
				{
				default:
					num = (short)1129644033;
					if (num == 0)
					{
					}
					num = (short)1856634880;
					if (num == 0)
					{
					}
					num = (short)860618752;
					this.double_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x000AAC1C File Offset: 0x000A8E1C
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x000AAC8C File Offset: 0x000A8E8C
		public bool Tab1UseThrus
		{
			get
			{
				short num = (short)482213889;
				if (num == 0)
				{
				}
				num = (short)157866768;
				short num2 = num;
				num = (short)546495248;
				switch (num2 == num)
				{
				default:
					num = (short)493289472;
					if (num == 0)
					{
					}
					num = (short)899481600;
					return this.bool_4;
				}
			}
			set
			{
				short num = (short)1403781121;
				if (num == 0)
				{
				}
				num = (short)1086172808;
				short num2 = num;
				num = (short)1369681544;
				switch (num2 == num)
				{
				default:
					num = (short)1643315200;
					if (num == 0)
					{
					}
					num = (short)1543438336;
					this.bool_4 = value;
					this.method_0();
					this.AutoFixtureRemoval_0.IsUseStdNPortsFixture = value;
					this.AutoFixtureRemoval_0.ResetSelectedStandards();
					return;
				}
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x000AAD1C File Offset: 0x000A8F1C
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x000AAD8C File Offset: 0x000A8F8C
		public bool SetSysZ
		{
			[CompilerGenerated]
			get
			{
				short num = (short)677050268;
				short num2 = num;
				num = (short)1638987676;
				switch (num2 == num)
				{
				default:
					num = (short)1748500481;
					if (num == 0)
					{
					}
					num = (short)2015494144;
					if (num == 0)
					{
					}
					num = (short)2026962944;
					return this.bool_5;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)498728961;
				if (num == 0)
				{
				}
				num = (short)1007515013;
				short num2 = num;
				num = (short)2012968325;
				switch (num2 == num)
				{
				default:
					num = (short)791216128;
					if (num == 0)
					{
					}
					num = (short)1442185216;
					this.bool_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x000AADFC File Offset: 0x000A8FFC
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x000AAE6C File Offset: 0x000A906C
		public bool Use2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)184722064;
				short num2 = num;
				num = (short)1868538512;
				switch (num2 == num)
				{
				default:
					num = (short)95617025;
					if (num == 0)
					{
					}
					num = (short)1528233984;
					if (num == 0)
					{
					}
					num = (short)1177550848;
					return this.bool_6;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1109721089;
				if (num == 0)
				{
				}
				num = (short)1523614460;
				short num2 = num;
				num = (short)1337426684;
				switch (num2 == num)
				{
				default:
					num = (short)858324992;
					if (num == 0)
					{
					}
					num = (short)393019392;
					this.bool_6 = value;
					return;
				}
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x000AAEDC File Offset: 0x000A90DC
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x000AAF4C File Offset: 0x000A914C
		public bool Use2nd2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)57971998;
				short num2 = num;
				num = (short)121083166;
				switch (num2 == num)
				{
				default:
					num = (short)1907294209;
					if (num == 0)
					{
					}
					num = (short)160628736;
					if (num == 0)
					{
					}
					num = (short)767754240;
					return this.bool_7;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2119544069;
				short num2 = num;
				num = (short)1312926981;
				switch (num2 == num)
				{
				default:
					num = (short)1048838145;
					if (num == 0)
					{
					}
					num = (short)1254162432;
					if (num == 0)
					{
					}
					num = (short)65208320;
					this.bool_7 = value;
					return;
				}
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x000AAFBC File Offset: 0x000A91BC
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x000AB02C File Offset: 0x000A922C
		public bool UseFixturedDut
		{
			[CompilerGenerated]
			get
			{
				short num = (short)85875159;
				short num2 = num;
				num = (short)1561352663;
				switch (num2 == num)
				{
				default:
					num = (short)471793665;
					if (num == 0)
					{
					}
					num = (short)253820928;
					if (num == 0)
					{
					}
					num = (short)1991901184;
					return this.bool_8;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)487392871;
				short num2 = num;
				num = (short)1777927783;
				switch (num2 == num)
				{
				default:
					num = (short)990445569;
					if (num == 0)
					{
					}
					num = (short)272498688;
					if (num == 0)
					{
					}
					num = (short)2010185728;
					this.bool_8 = value;
					return;
				}
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x000AB09C File Offset: 0x000A929C
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x000AB10C File Offset: 0x000A930C
		public bool UseOpenA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1752956929;
				if (num == 0)
				{
				}
				num = (short)685139361;
				short num2 = num;
				num = (short)415917473;
				switch (num2 == num)
				{
				default:
					num = (short)718798848;
					if (num == 0)
					{
					}
					num = (short)1756364800;
					return this.bool_9;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1192040875;
				short num2 = num;
				num = (short)785127851;
				switch (num2 == num)
				{
				default:
					num = (short)1913716737;
					if (num == 0)
					{
					}
					num = (short)1207828480;
					if (num == 0)
					{
					}
					num = (short)172949504;
					this.bool_9 = value;
					return;
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000AB17C File Offset: 0x000A937C
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x000AB1EC File Offset: 0x000A93EC
		public bool UseOpenB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)998654230;
				short num2 = num;
				num = (short)720191766;
				switch (num2 == num)
				{
				default:
					num = (short)1992294401;
					if (num == 0)
					{
					}
					num = (short)1759838208;
					if (num == 0)
					{
					}
					num = (short)619642880;
					return this.bool_10;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1146822436;
				short num2 = num;
				num = (short)204414756;
				switch (num2 == num)
				{
				default:
					num = (short)1546059776;
					if (num == 0)
					{
					}
					num = (short)1404698625;
					if (num == 0)
					{
					}
					num = (short)12320768;
					this.bool_10 = value;
					return;
				}
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x000AB25C File Offset: 0x000A945C
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x000AB2CC File Offset: 0x000A94CC
		public bool UseShortA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)346291165;
				short num2 = num;
				num = (short)1635908573;
				switch (num2 == num)
				{
				default:
					num = (short)2113994752;
					if (num == 0)
					{
					}
					num = (short)524812289;
					if (num == 0)
					{
					}
					num = (short)213450752;
					return this.bool_11;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)334157995;
				short num2 = num;
				num = (short)527816875;
				switch (num2 == num)
				{
				default:
					num = (short)361168897;
					if (num == 0)
					{
					}
					num = (short)296353792;
					if (num == 0)
					{
					}
					num = (short)1562574848;
					this.bool_11 = value;
					return;
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000AB33C File Offset: 0x000A953C
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x000AB3AC File Offset: 0x000A95AC
		public bool UseShortB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1562601298;
				short num2 = num;
				num = (short)93677394;
				switch (num2 == num)
				{
				default:
					num = (short)1987903489;
					if (num == 0)
					{
					}
					num = (short)1842872320;
					if (num == 0)
					{
					}
					num = (short)1613758464;
					return this.bool_12;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)234271630;
				short num2 = num;
				num = (short)676574094;
				switch (num2 == num)
				{
				default:
					num = (short)50003969;
					if (num == 0)
					{
					}
					num = (short)1422983168;
					if (num == 0)
					{
					}
					num = (short)659095552;
					this.bool_12 = value;
					return;
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x000AB41C File Offset: 0x000A961C
		public UseFixtureOpenShortStdCollection UseStdOpenShortFixtureA1B16
		{
			get
			{
				short num = (short)1457469708;
				short num2 = num;
				num = (short)630798604;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_DE:
					if (this.useFixtureOpenShortStdCollection_0 != null)
					{
						goto IL_E9;
					}
					num = (short)659750913;
					if (num == 0)
					{
					}
					num = (short)614465536;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)304021504;
					if (num == 0)
					{
					}
					num = (short)509542401;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.useFixtureOpenShortStdCollection_0 = new UseFixtureOpenShortStdCollection(this.AutoFixtureRemoval_0);
						this.AutoFixtureRemoval_0.InitializeStdOpenShortFixtureA1B16();
						this.useFixtureOpenShortStdCollection_0.Reset(this.AutoFixtureRemoval_0.UseStdOpenShortFixtureA1B16.GetAllFixtureNames());
						num = (short)882835458;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D5;
					case 2:
						goto IL_E9;
					}
					break;
				}
				goto IL_DE;
				IL_D5:
				num = (short)1224081408;
				goto IL_DE;
				IL_E9:
				return this.useFixtureOpenShortStdCollection_0;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x000AB518 File Offset: 0x000A9718
		public UseFixtureNPortsStdCollection UseStdNPortsFixtureCollection
		{
			get
			{
				short num = (short)987471016;
				short num2 = num;
				num = (short)717855912;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_CC:
					if (this.useFixtureNPortsStdCollection_0 != null)
					{
						goto IL_D4;
					}
					num = (short)769196032;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1251147776;
					if (num == 0)
					{
					}
					num = (short)1861353473;
					if (num == 0)
					{
					}
					num = (short)1756364800;
					num = (short)1039400961;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.useFixtureNPortsStdCollection_0 = new UseFixtureNPortsStdCollection(this.AutoFixtureRemoval_0);
						this.useFixtureNPortsStdCollection_0.Reset(this.AutoFixtureRemoval_0.GetAllMeasuringFixturesNames());
						num = (short)131923970;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_CC;
					case 2:
						goto IL_D4;
					}
				}
				IL_D4:
				return this.useFixtureNPortsStdCollection_0;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x000AB600 File Offset: 0x000A9800
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x000AB670 File Offset: 0x000A9870
		public ThruTypesBetweenFixtures InFixtureThruType
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1045198990;
				short num2 = num;
				num = (short)1935636622;
				switch (num2 == num)
				{
				default:
					num = (short)369491969;
					if (num == 0)
					{
					}
					num = (short)529465344;
					if (num == 0)
					{
					}
					num = (short)1548484608;
					return this.thruTypesBetweenFixtures_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2043130945;
				short num2 = num;
				num = (short)1767027777;
				switch (num2 == num)
				{
				default:
					num = (short)607059969;
					if (num == 0)
					{
					}
					num = (short)884342784;
					if (num == 0)
					{
					}
					num = (short)1632174080;
					this.thruTypesBetweenFixtures_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x000AB6E0 File Offset: 0x000A98E0
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x000AB750 File Offset: 0x000A9950
		public double InFixtureThruLen
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2043987846;
				short num2 = num;
				num = (short)244369286;
				switch (num2 == num)
				{
				default:
					num = (short)1800208385;
					if (num == 0)
					{
					}
					num = (short)297926656;
					if (num == 0)
					{
					}
					num = (short)2113732608;
					return this.double_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)488817319;
				short num2 = num;
				num = (short)1782694567;
				switch (num2 == num)
				{
				default:
					num = (short)1173094401;
					if (num == 0)
					{
					}
					num = (short)1851129856;
					if (num == 0)
					{
					}
					num = (short)1129775104;
					this.double_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x000AB7C0 File Offset: 0x000A99C0
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x000AB830 File Offset: 0x000A9A30
		public string File2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)931856385;
				if (num == 0)
				{
				}
				num = (short)556169816;
				short num2 = num;
				num = (short)459831896;
				switch (num2 == num)
				{
				default:
					num = (short)982188032;
					if (num == 0)
					{
					}
					num = (short)48955392;
					return this.string_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1128821065;
				short num2 = num;
				num = (short)823161161;
				switch (num2 == num)
				{
				default:
					num = (short)400228353;
					if (num == 0)
					{
					}
					num = (short)1238761472;
					if (num == 0)
					{
					}
					num = (short)63504384;
					this.string_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000AB8A0 File Offset: 0x000A9AA0
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x000AB910 File Offset: 0x000A9B10
		public string File2nd2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)774378657;
				short num2 = num;
				num = (short)313201825;
				switch (num2 == num)
				{
				default:
					num = (short)2130968577;
					if (num == 0)
					{
					}
					num = (short)1374879744;
					if (num == 0)
					{
					}
					num = (short)2044723200;
					return this.string_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1271208656;
				short num2 = num;
				num = (short)926882512;
				switch (num2 == num)
				{
				default:
					num = (short)77856769;
					if (num == 0)
					{
					}
					num = (short)1126629376;
					if (num == 0)
					{
					}
					num = (short)2067857408;
					this.string_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000AB980 File Offset: 0x000A9B80
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x000AB9F0 File Offset: 0x000A9BF0
		public string FileFixturedDut
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1636936394;
				short num2 = num;
				num = (short)727034570;
				switch (num2 == num)
				{
				default:
					num = (short)183435265;
					if (num == 0)
					{
					}
					num = (short)2123759616;
					if (num == 0)
					{
					}
					num = (short)1174536192;
					return this.string_4;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)748961696;
				short num2 = num;
				num = (short)1248280480;
				switch (num2 == num)
				{
				default:
					num = (short)241303553;
					if (num == 0)
					{
					}
					num = (short)1514602496;
					if (num == 0)
					{
					}
					num = (short)1538719744;
					this.string_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x000ABA60 File Offset: 0x000A9C60
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x000ABAD0 File Offset: 0x000A9CD0
		public string FileOpenA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)882644616;
				short num2 = num;
				num = (short)110433928;
				switch (num2 == num)
				{
				default:
					num = (short)1663238145;
					if (num == 0)
					{
					}
					num = (short)1016856576;
					if (num == 0)
					{
					}
					num = (short)1343422464;
					return this.string_5;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)356619187;
				short num2 = num;
				num = (short)1674286003;
				switch (num2 == num)
				{
				default:
					num = (short)1368457217;
					if (num == 0)
					{
					}
					num = (short)2104098816;
					if (num == 0)
					{
					}
					num = (short)1245380608;
					this.string_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x000ABB40 File Offset: 0x000A9D40
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x000ABBB0 File Offset: 0x000A9DB0
		public string FileOpenB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)427294721;
				if (num == 0)
				{
				}
				num = (short)2127896206;
				short num2 = num;
				num = (short)1220419214;
				switch (num2 == num)
				{
				default:
					num = (short)1625423872;
					if (num == 0)
					{
					}
					num = (short)2134441984;
					return this.string_6;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1092413721;
				short num2 = num;
				num = (short)1081338137;
				switch (num2 == num)
				{
				default:
					num = (short)1968635905;
					if (num == 0)
					{
					}
					num = (short)126877696;
					num = (short)1493893120;
					if (num == 0)
					{
					}
					this.string_6 = value;
					return;
				}
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x000ABC20 File Offset: 0x000A9E20
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x000ABC90 File Offset: 0x000A9E90
		public string FileShortA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1299543245;
				short num2 = num;
				num = (short)1440904397;
				switch (num2 == num)
				{
				default:
					num = (short)1111949313;
					if (num == 0)
					{
					}
					num = (short)1197539328;
					num = (short)530776064;
					if (num == 0)
					{
					}
					return this.string_7;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)736460383;
				short num2 = num;
				num = (short)578846303;
				switch (num2 == num)
				{
				default:
					num = (short)1554120705;
					if (num == 0)
					{
					}
					num = (short)1644101632;
					num = (short)509739008;
					if (num == 0)
					{
					}
					this.string_7 = value;
					return;
				}
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x000ABD00 File Offset: 0x000A9F00
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x000ABD70 File Offset: 0x000A9F70
		public string FileShortB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1828850471;
				short num2 = num;
				num = (short)606538535;
				switch (num2 == num)
				{
				default:
					num = (short)1397686273;
					if (num == 0)
					{
					}
					num = (short)1060503552;
					num = (short)74448896;
					if (num == 0)
					{
					}
					return this.string_8;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1395319270;
				short num2 = num;
				num = (short)1999167974;
				switch (num2 == num)
				{
				default:
					num = (short)1393885185;
					if (num == 0)
					{
					}
					num = (short)1413218304;
					num = (short)1270677504;
					if (num == 0)
					{
					}
					this.string_8 = value;
					return;
				}
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x000ABDE0 File Offset: 0x000A9FE0
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x000ABE50 File Offset: 0x000AA050
		public int Port1Num
		{
			[CompilerGenerated]
			get
			{
				short num = (short)540999681;
				if (num == 0)
				{
				}
				num = (short)1140725723;
				short num2 = num;
				num = (short)1618876379;
				switch (num2 == num)
				{
				default:
					num = (short)1610088448;
					num = (short)1923809280;
					if (num == 0)
					{
					}
					return this.int_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1591091766;
				short num2 = num;
				num = (short)75964982;
				switch (num2 == num)
				{
				default:
					num = (short)1290207232;
					if (num == 0)
					{
					}
					num = (short)984154112;
					num = (short)321454081;
					if (num == 0)
					{
					}
					this.int_1 = value;
					return;
				}
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x000ABEC0 File Offset: 0x000AA0C0
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x000ABF30 File Offset: 0x000AA130
		public int Port2Num
		{
			[CompilerGenerated]
			get
			{
				short num = (short)471627301;
				short num2 = num;
				num = (short)1529968165;
				switch (num2 == num)
				{
				default:
					num = (short)379650049;
					if (num == 0)
					{
					}
					num = (short)1252458496;
					num = (short)1299120128;
					if (num == 0)
					{
					}
					return this.int_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1973802583;
				short num2 = num;
				num = (short)1647236695;
				switch (num2 == num)
				{
				default:
					num = (short)1059717121;
					if (num == 0)
					{
					}
					num = (short)507772928;
					num = (short)360448000;
					if (num == 0)
					{
					}
					this.int_2 = value;
					return;
				}
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x000ABFA0 File Offset: 0x000AA1A0
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x000AC010 File Offset: 0x000AA210
		public int Port3Num
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1183628614;
				short num2 = num;
				num = (short)116833606;
				switch (num2 == num)
				{
				default:
					num = (short)716177409;
					if (num == 0)
					{
					}
					num = (short)1231945728;
					num = (short)2066087936;
					if (num == 0)
					{
					}
					return this.int_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)537708586;
				short num2 = num;
				num = (short)1079363626;
				switch (num2 == num)
				{
				default:
					num = (short)1772421121;
					if (num == 0)
					{
					}
					num = (short)1628766208;
					num = (short)56229888;
					if (num == 0)
					{
					}
					this.int_3 = value;
					return;
				}
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x000AC080 File Offset: 0x000AA280
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x000AC0F0 File Offset: 0x000AA2F0
		public int Port4Num
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1294138358;
				short num2 = num;
				num = (short)2035284982;
				switch (num2 == num)
				{
				default:
					num = (short)450822145;
					if (num == 0)
					{
					}
					num = (short)1441857536;
					num = (short)572063744;
					if (num == 0)
					{
					}
					return this.int_4;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1452332756;
				short num2 = num;
				num = (short)1140446932;
				switch (num2 == num)
				{
				default:
					num = (short)1239351297;
					if (num == 0)
					{
					}
					num = (short)78446592;
					num = (short)1548943360;
					if (num == 0)
					{
					}
					this.int_4 = value;
					return;
				}
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x000AC160 File Offset: 0x000AA360
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x000AC1D0 File Offset: 0x000AA3D0
		public double ZASingleEnded
		{
			get
			{
				short num = (short)1402399119;
				short num2 = num;
				num = (short)595847567;
				switch (num2 == num)
				{
				default:
					num = (short)1373700097;
					if (num == 0)
					{
					}
					num = (short)378667008;
					num = (short)1674969088;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			set
			{
				short num = (short)393539544;
				short num2 = num;
				num = (short)1969024984;
				switch (num2 == num)
				{
				default:
					num = (short)1711865857;
					if (num == 0)
					{
					}
					num = (short)2116943872;
					num = (short)673972224;
					if (num == 0)
					{
					}
					this.double_2 = value;
					return;
				}
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x000AC240 File Offset: 0x000AA440
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x000AC2B0 File Offset: 0x000AA4B0
		public double ZBSingleEnded
		{
			get
			{
				short num = (short)868197174;
				short num2 = num;
				num = (short)641442614;
				switch (num2 == num)
				{
				default:
					num = (short)1399193601;
					if (num == 0)
					{
					}
					num = (short)2129788928;
					num = (short)302120960;
					if (num == 0)
					{
					}
					return this.double_3;
				}
			}
			set
			{
				short num = (short)1322227483;
				short num2 = num;
				num = (short)1961465627;
				switch (num2 == num)
				{
				default:
					num = (short)1235746816;
					if (num == 0)
					{
					}
					num = (short)1992359936;
					num = (short)720764929;
					if (num == 0)
					{
					}
					this.double_3 = value;
					return;
				}
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x000AC320 File Offset: 0x000AA520
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x000AC390 File Offset: 0x000AA590
		public double ZADifferential
		{
			get
			{
				short num = (short)1063996373;
				short num2 = num;
				num = (short)1657424853;
				switch (num2 == num)
				{
				default:
					num = (short)453115905;
					if (num == 0)
					{
					}
					num = (short)243859456;
					num = (short)371064832;
					if (num == 0)
					{
					}
					return this.double_4;
				}
			}
			set
			{
				short num = (short)59179009;
				if (num == 0)
				{
				}
				num = (short)2002667632;
				short num2 = num;
				num = (short)924338288;
				switch (num2 == num)
				{
				default:
					num = (short)1053753344;
					num = (short)599064576;
					if (num == 0)
					{
					}
					this.double_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x000AC400 File Offset: 0x000AA600
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x000AC470 File Offset: 0x000AA670
		public double ZBDifferential
		{
			get
			{
				short num = (short)1796380336;
				short num2 = num;
				num = (short)2000656048;
				switch (num2 == num)
				{
				default:
					num = (short)1357971457;
					if (num == 0)
					{
					}
					num = (short)1692598272;
					num = (short)184614912;
					if (num == 0)
					{
					}
					return this.double_5;
				}
			}
			set
			{
				short num = (short)202031495;
				short num2 = num;
				num = (short)1144242567;
				switch (num2 == num)
				{
				default:
					num = (short)750518272;
					if (num == 0)
					{
					}
					num = (short)39256064;
					num = (short)1988427777;
					if (num == 0)
					{
					}
					this.double_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x000AC4E0 File Offset: 0x000AA6E0
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x000AC550 File Offset: 0x000AA750
		public double ZACommonMode
		{
			get
			{
				short num = (short)819724289;
				if (num == 0)
				{
				}
				num = (short)338472966;
				short num2 = num;
				num = (short)28487686;
				switch (num2 == num)
				{
				default:
					num = (short)2142306304;
					num = (short)23199744;
					if (num == 0)
					{
					}
					return this.double_6;
				}
			}
			set
			{
				short num = (short)929900238;
				short num2 = num;
				num = (short)1660888782;
				switch (num2 == num)
				{
				default:
					num = (short)927727617;
					if (num == 0)
					{
					}
					num = (short)351731712;
					num = (short)2055077888;
					if (num == 0)
					{
					}
					this.double_6 = value;
					return;
				}
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x000AC5C0 File Offset: 0x000AA7C0
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x000AC630 File Offset: 0x000AA830
		public double ZBCommonMode
		{
			get
			{
				short num = (short)323086082;
				short num2 = num;
				num = (short)1358358274;
				switch (num2 == num)
				{
				default:
					num = (short)2139029505;
					if (num == 0)
					{
					}
					num = (short)1478492160;
					num = (short)1214578688;
					if (num == 0)
					{
					}
					return this.double_7;
				}
			}
			set
			{
				short num = (short)1773600769;
				if (num == 0)
				{
				}
				num = (short)1328231669;
				short num2 = num;
				num = (short)2050962677;
				switch (num2 == num)
				{
				default:
					num = (short)244056064;
					num = (short)6750208;
					if (num == 0)
					{
					}
					this.double_7 = value;
					return;
				}
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x000AC6A0 File Offset: 0x000AA8A0
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x000AC710 File Offset: 0x000AA910
		public ImpedanceMethod ImMethod
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1229258753;
				if (num == 0)
				{
				}
				num = (short)1334770476;
				short num2 = num;
				num = (short)321125164;
				switch (num2 == num)
				{
				default:
					num = (short)1868955648;
					num = (short)1698234368;
					if (num == 0)
					{
					}
					return this.impedanceMethod_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)612970822;
				short num2 = num;
				num = (short)2039820614;
				switch (num2 == num)
				{
				default:
					num = (short)583204865;
					if (num == 0)
					{
					}
					num = (short)1494679552;
					num = (short)486146048;
					if (num == 0)
					{
					}
					this.impedanceMethod_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x000AC780 File Offset: 0x000AA980
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x000AC7F0 File Offset: 0x000AA9F0
		public double? FixtureAGate
		{
			get
			{
				short num = (short)1595371099;
				short num2 = num;
				num = (short)605318747;
				switch (num2 == num)
				{
				default:
					num = (short)1437270017;
					if (num == 0)
					{
					}
					num = (short)545849344;
					num = (short)1887043584;
					if (num == 0)
					{
					}
					return this.nullable_0;
				}
			}
			set
			{
				short num = (short)1850702413;
				short num2 = num;
				num = (short)943553101;
				switch (num2 == num)
				{
				default:
					num = (short)1406205953;
					if (num == 0)
					{
					}
					num = (short)150405120;
					num = (short)881786880;
					if (num == 0)
					{
					}
					this.nullable_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x000AC860 File Offset: 0x000AAA60
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x000AC8D0 File Offset: 0x000AAAD0
		public double? FixtureBGate
		{
			get
			{
				short num = (short)559874619;
				short num2 = num;
				num = (short)1222574651;
				switch (num2 == num)
				{
				default:
					num = (short)734003200;
					if (num == 0)
					{
					}
					num = (short)1541799936;
					num = (short)1048577;
					if (num == 0)
					{
					}
					return this.nullable_1;
				}
			}
			set
			{
				short num = (short)2127174198;
				short num2 = num;
				num = (short)942479926;
				switch (num2 == num)
				{
				default:
					num = (short)338100224;
					if (num == 0)
					{
					}
					num = (short)440664064;
					num = (short)1589706753;
					if (num == 0)
					{
					}
					this.nullable_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x000AC940 File Offset: 0x000AAB40
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x000AC9B0 File Offset: 0x000AABB0
		public double? FixtureALength
		{
			get
			{
				short num = (short)348848129;
				if (num == 0)
				{
				}
				num = (short)906293214;
				short num2 = num;
				num = (short)485355486;
				switch (num2 == num)
				{
				default:
					num = (short)1622999040;
					num = (short)831389696;
					if (num == 0)
					{
					}
					return this.nullable_2;
				}
			}
			set
			{
				short num = (short)659083757;
				short num2 = num;
				num = (short)479580653;
				switch (num2 == num)
				{
				default:
					num = (short)666697729;
					if (num == 0)
					{
					}
					num = (short)126156800;
					num = (short)227016704;
					if (num == 0)
					{
					}
					this.nullable_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x000ACA20 File Offset: 0x000AAC20
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x000ACA90 File Offset: 0x000AAC90
		public double? FixtureBLength
		{
			get
			{
				short num = (short)2135751452;
				short num2 = num;
				num = (short)389348124;
				switch (num2 == num)
				{
				default:
					num = (short)1397686273;
					if (num == 0)
					{
					}
					num = (short)1414529024;
					num = (short)1259208704;
					if (num == 0)
					{
					}
					return this.nullable_3;
				}
			}
			set
			{
				short num = (short)1386086401;
				if (num == 0)
				{
				}
				num = (short)1048532989;
				short num2 = num;
				num = (short)1878677501;
				switch (num2 == num)
				{
				default:
					num = (short)1210974208;
					num = (short)231276544;
					if (num == 0)
					{
					}
					this.nullable_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x000ACB00 File Offset: 0x000AAD00
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x000ACB70 File Offset: 0x000AAD70
		public double? ZMakerXValue
		{
			get
			{
				short num = (short)2023205462;
				short num2 = num;
				num = (short)345418326;
				switch (num2 == num)
				{
				default:
					num = (short)1318453249;
					if (num == 0)
					{
					}
					num = (short)526647296;
					num = (short)514392064;
					if (num == 0)
					{
					}
					return this.nullable_4;
				}
			}
			set
			{
				short num = (short)338263422;
				short num2 = num;
				num = (short)1655471486;
				switch (num2 == num)
				{
				default:
					num = (short)264306689;
					if (num == 0)
					{
					}
					num = (short)581304320;
					num = (short)1591803904;
					if (num == 0)
					{
					}
					this.nullable_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x000ACBE0 File Offset: 0x000AADE0
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x000ACC50 File Offset: 0x000AAE50
		public string FixtureAFile
		{
			[CompilerGenerated]
			get
			{
				short num = (short)745196932;
				short num2 = num;
				num = (short)1157549444;
				switch (num2 == num)
				{
				default:
					num = (short)262340608;
					if (num == 0)
					{
					}
					num = (short)1181417472;
					num = (short)694157313;
					if (num == 0)
					{
					}
					return this.string_9;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)166954348;
				short num2 = num;
				num = (short)1434223980;
				switch (num2 == num)
				{
				default:
					num = (short)85262337;
					if (num == 0)
					{
					}
					num = (short)1724710912;
					num = (short)1147011072;
					if (num == 0)
					{
					}
					this.string_9 = value;
					return;
				}
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x000ACCC0 File Offset: 0x000AAEC0
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x000ACD30 File Offset: 0x000AAF30
		public string FixtureBFile
		{
			[CompilerGenerated]
			get
			{
				short num = (short)578591667;
				short num2 = num;
				num = (short)1695652787;
				switch (num2 == num)
				{
				default:
					num = (short)714014721;
					if (num == 0)
					{
					}
					num = (short)2013265920;
					num = (short)300679168;
					if (num == 0)
					{
					}
					return this.string_10;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)316151509;
				short num2 = num;
				num = (short)1453922005;
				switch (num2 == num)
				{
				default:
					num = (short)1370882049;
					if (num == 0)
					{
					}
					num = (short)1436286976;
					num = (short)133496832;
					if (num == 0)
					{
					}
					this.string_10 = value;
					return;
				}
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x000ACDA0 File Offset: 0x000AAFA0
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x000ACE10 File Offset: 0x000AB010
		public DataFileTypes SaveFileType
		{
			[CompilerGenerated]
			get
			{
				short num = (short)372975234;
				short num2 = num;
				num = (short)558966402;
				switch (num2 == num)
				{
				default:
					num = (short)1511260160;
					if (num == 0)
					{
					}
					num = (short)1674510336;
					num = (short)1034747905;
					if (num == 0)
					{
					}
					return this.dataFileTypes_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2102788097;
				if (num == 0)
				{
				}
				num = (short)1293787702;
				short num2 = num;
				num = (short)1774428726;
				switch (num2 == num)
				{
				default:
					num = (short)739377152;
					num = (short)1020002304;
					if (num == 0)
					{
					}
					this.dataFileTypes_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000ACE80 File Offset: 0x000AB080
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000ACEF0 File Offset: 0x000AB0F0
		public FixtureFilePortOrientationOption SaveFilePortsOrient
		{
			[CompilerGenerated]
			get
			{
				short num = (short)713619194;
				short num2 = num;
				num = (short)1911027450;
				switch (num2 == num)
				{
				default:
					num = (short)2096431105;
					if (num == 0)
					{
					}
					num = (short)562036736;
					num = (short)986644480;
					if (num == 0)
					{
					}
					return this.fixtureFilePortOrientationOption_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1828519937;
				if (num == 0)
				{
				}
				num = (short)1626668891;
				short num2 = num;
				num = (short)1685913435;
				switch (num2 == num)
				{
				default:
					num = (short)917241856;
					num = (short)1184169984;
					if (num == 0)
					{
					}
					this.fixtureFilePortOrientationOption_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x000ACF60 File Offset: 0x000AB160
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x000ACFD0 File Offset: 0x000AB1D0
		public bool NormalizePortZ
		{
			get
			{
				short num = (short)420660913;
				short num2 = num;
				num = (short)728221361;
				switch (num2 == num)
				{
				default:
					num = (short)465698816;
					if (num == 0)
					{
					}
					num = (short)1232994304;
					num = (short)524289;
					if (num == 0)
					{
					}
					return this.bool_13;
				}
			}
			set
			{
				short num = (short)1917559684;
				short num2 = num;
				num = (short)6267780;
				switch (num2 == num)
				{
				default:
					num = (short)943194113;
					if (num == 0)
					{
					}
					num = (short)1860567040;
					num = (short)896729088;
					if (num == 0)
					{
					}
					this.bool_13 = value;
					return;
				}
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x000AD040 File Offset: 0x000AB240
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x000AD0B0 File Offset: 0x000AB2B0
		public PortRemapSetting PortRemap2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1163429818;
				short num2 = num;
				num = (short)2032502714;
				switch (num2 == num)
				{
				default:
					num = (short)1029636096;
					if (num == 0)
					{
					}
					num = (short)1785659392;
					num = (short)861798401;
					if (num == 0)
					{
					}
					return this.portRemapSetting_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1642669256;
				short num2 = num;
				num = (short)1948460232;
				switch (num2 == num)
				{
				default:
					num = (short)1907163136;
					if (num == 0)
					{
					}
					num = (short)1817968640;
					num = (short)999489537;
					if (num == 0)
					{
					}
					this.portRemapSetting_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x000AD120 File Offset: 0x000AB320
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x000AD190 File Offset: 0x000AB390
		public PortRemapSetting PortRemap2nd2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)357498881;
				if (num == 0)
				{
				}
				num = (short)1831040922;
				short num2 = num;
				num = (short)2087614362;
				switch (num2 == num)
				{
				default:
					num = (short)1124859904;
					num = (short)786104320;
					if (num == 0)
					{
					}
					return this.portRemapSetting_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1197085614;
				short num2 = num;
				num = (short)1747850158;
				switch (num2 == num)
				{
				default:
					num = (short)2108686337;
					if (num == 0)
					{
					}
					num = (short)977010688;
					num = (short)1331757056;
					if (num == 0)
					{
					}
					this.portRemapSetting_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x000AD200 File Offset: 0x000AB400
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x000AD270 File Offset: 0x000AB470
		public PortRemapSetting PortRemapFixturedDut
		{
			[CompilerGenerated]
			get
			{
				short num = (short)630125515;
				short num2 = num;
				num = (short)28963787;
				switch (num2 == num)
				{
				default:
					num = (short)1799553025;
					if (num == 0)
					{
					}
					num = (short)1349779456;
					num = (short)1044643840;
					if (num == 0)
					{
					}
					return this.portRemapSetting_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)308858391;
				short num2 = num;
				num = (short)1074056727;
				switch (num2 == num)
				{
				default:
					num = (short)1288110081;
					if (num == 0)
					{
					}
					num = (short)1552941056;
					num = (short)229703680;
					if (num == 0)
					{
					}
					this.portRemapSetting_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000AD2E0 File Offset: 0x000AB4E0
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x000AD350 File Offset: 0x000AB550
		public PortRemapSetting PortRemapOpenA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)523304961;
				if (num == 0)
				{
				}
				num = (short)1785920771;
				short num2 = num;
				num = (short)1792408835;
				switch (num2 == num)
				{
				default:
					num = (short)1427046400;
					num = (short)699465728;
					if (num == 0)
					{
					}
					return this.portRemapSetting_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2146000134;
				short num2 = num;
				num = (short)1466916102;
				switch (num2 == num)
				{
				default:
					num = (short)382468097;
					if (num == 0)
					{
					}
					num = (short)323026944;
					num = (short)367984640;
					if (num == 0)
					{
					}
					this.portRemapSetting_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x000AD3C0 File Offset: 0x000AB5C0
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x000AD430 File Offset: 0x000AB630
		public PortRemapSetting PortRemapOpenB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1031485714;
				short num2 = num;
				num = (short)470300946;
				switch (num2 == num)
				{
				default:
					num = (short)1772748801;
					if (num == 0)
					{
					}
					num = (short)1456340992;
					num = (short)107282432;
					if (num == 0)
					{
					}
					return this.portRemapSetting_4;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)273612801;
				if (num == 0)
				{
				}
				num = (short)650202622;
				short num2 = num;
				num = (short)1639665150;
				switch (num2 == num)
				{
				default:
					num = (short)1249443840;
					num = (short)698351616;
					if (num == 0)
					{
					}
					this.portRemapSetting_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x000AD4A0 File Offset: 0x000AB6A0
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x000AD510 File Offset: 0x000AB710
		public PortRemapSetting PortRemapShortA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1867317249;
				if (num == 0)
				{
				}
				num = (short)678795101;
				short num2 = num;
				num = (short)2071172957;
				switch (num2 == num)
				{
				default:
					num = (short)1451163648;
					num = (short)704905216;
					if (num == 0)
					{
					}
					return this.portRemapSetting_5;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)470865457;
				short num2 = num;
				num = (short)2021971505;
				switch (num2 == num)
				{
				default:
					num = (short)160956417;
					if (num == 0)
					{
					}
					num = (short)603586560;
					num = (short)914423808;
					if (num == 0)
					{
					}
					this.portRemapSetting_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x000AD580 File Offset: 0x000AB780
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x000AD5F0 File Offset: 0x000AB7F0
		public PortRemapSetting PortRemapShortB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1033955002;
				short num2 = num;
				num = (short)826861242;
				switch (num2 == num)
				{
				default:
					num = (short)1321402369;
					if (num == 0)
					{
					}
					num = (short)1897463808;
					num = (short)1260650496;
					if (num == 0)
					{
					}
					return this.portRemapSetting_6;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)323413652;
				short num2 = num;
				num = (short)1793189524;
				switch (num2 == num)
				{
				default:
					num = (short)195887105;
					if (num == 0)
					{
					}
					num = (short)437059584;
					num = (short)1528954880;
					if (num == 0)
					{
					}
					this.portRemapSetting_6 = value;
					return;
				}
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000AD660 File Offset: 0x000AB860
		private void method_1(StandardNames standardNames_0, int int_5)
		{
			short num = (short)1353757658;
			short num2 = num;
			num = (short)120828890;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)2076573696;
				if (num == 0)
				{
				}
				num = (short)1622212611;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_1E2;
					case 2:
						goto IL_2FD;
					case 4:
						if (standardNames_0 == StandardNames.StdOpenB1)
						{
							num = (short)1207762946;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1815347210;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)933298177;
						if (num == 0)
						{
						}
						if (standardNames_0 == StandardNames.StdOpenA1)
						{
							num = (short)1000538120;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)35192832;
						num = (short)1921777668;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (standardNames_0 == StandardNames.StdShortB1)
						{
							num = (short)153944073;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 7:
						goto IL_241;
					case 8:
						goto IL_29F;
					case 9:
						this.PortRemapShortB1 = new PortRemapSetting();
						this.PortRemapShortB1.FromPortsMap = new DutPortsMapping(1);
						this.PortRemapShortB1.FromPortsMap.b(1, int_5);
						this.PortRemapShortB1.ToPortsMap = new DutPortsMapping(1);
						this.PortRemapShortB1.ToPortsMap.b(1, 1);
						this.PortRemapShortB1.MapSingleEndedPorts = true;
						num = (short)447021056;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						if (standardNames_0 == StandardNames.StdShortA1)
						{
							num = (short)1423835137;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1634271238;
						num3 = (int)((IntPtr)num);
						continue;
					}
					if (standardNames_0 == StandardNames.StdFixturedDut)
					{
						num = (short)1405288455;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)316080133;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_1E2:
				this.PortRemapShortA1 = new PortRemapSetting();
				this.PortRemapShortA1.FromPortsMap = new DutPortsMapping(1);
				this.PortRemapShortA1.FromPortsMap.b(1, int_5);
				this.PortRemapShortA1.ToPortsMap = new DutPortsMapping(1);
				this.PortRemapShortA1.ToPortsMap.b(1, 1);
				this.PortRemapShortA1.MapSingleEndedPorts = true;
				return;
				IL_241:
				this.PortRemapFixturedDut = new PortRemapSetting();
				this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(1);
				this.PortRemapFixturedDut.FromPortsMap.b(1, int_5);
				this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(1);
				this.PortRemapFixturedDut.ToPortsMap.b(1, 1);
				this.PortRemapFixturedDut.MapSingleEndedPorts = true;
				return;
				IL_29F:
				this.PortRemapOpenA1 = new PortRemapSetting();
				this.PortRemapOpenA1.FromPortsMap = new DutPortsMapping(1);
				this.PortRemapOpenA1.FromPortsMap.b(1, int_5);
				this.PortRemapOpenA1.ToPortsMap = new DutPortsMapping(1);
				this.PortRemapOpenA1.ToPortsMap.b(1, 1);
				this.PortRemapOpenA1.MapSingleEndedPorts = true;
				return;
			}
			}
			IL_2FD:
			this.PortRemapOpenB1 = new PortRemapSetting();
			this.PortRemapOpenB1.FromPortsMap = new DutPortsMapping(1);
			this.PortRemapOpenB1.FromPortsMap.b(1, int_5);
			this.PortRemapOpenB1.ToPortsMap = new DutPortsMapping(1);
			this.PortRemapOpenB1.ToPortsMap.b(1, 1);
			this.PortRemapOpenB1.MapSingleEndedPorts = true;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000AD9C8 File Offset: 0x000ABBC8
		private void method_2(StandardNames standardNames_0, int int_5, int int_6)
		{
			short num = (short)557580291;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)81591255;
					short num3 = num;
					num = (short)676854743;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)725942272;
						num = (short)908722176;
						if (num == 0)
						{
						}
						if (standardNames_0 == StandardNames.StdFixturedDut)
						{
							num = (short)2041380869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					break;
				}
				case 1:
					if (standardNames_0 == StandardNames.Std2nd2XThru)
					{
						num = (short)1209663490;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)16646144;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_190;
				case 3:
					goto IL_AD;
				case 4:
					goto IL_212;
				case 5:
					this.PortRemapFixturedDut = new PortRemapSetting();
					this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(2);
					this.PortRemapFixturedDut.FromPortsMap.b(1, int_5);
					this.PortRemapFixturedDut.FromPortsMap.b(2, int_6);
					this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(2);
					this.PortRemapFixturedDut.ToPortsMap.b(1, 1);
					this.PortRemapFixturedDut.ToPortsMap.b(2, 2);
					this.PortRemapFixturedDut.MapSingleEndedPorts = true;
					num = (short)1218707462;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				default:
					goto IL_AD;
				}
				IL_B0:
				num = (short)1550647300;
				num2 = (int)((IntPtr)num);
				continue;
				IL_AD:
				if (standardNames_0 == StandardNames.Std2XThru)
				{
					goto IL_B0;
				}
				num = (short)2070085633;
				num2 = (int)((IntPtr)num);
			}
			IL_190:
			this.PortRemap2nd2XThru = new PortRemapSetting();
			this.PortRemap2nd2XThru.FromPortsMap = new DutPortsMapping(2);
			this.PortRemap2nd2XThru.FromPortsMap.b(1, int_5);
			this.PortRemap2nd2XThru.FromPortsMap.b(2, int_6);
			this.PortRemap2nd2XThru.ToPortsMap = new DutPortsMapping(2);
			this.PortRemap2nd2XThru.ToPortsMap.b(1, 1);
			this.PortRemap2nd2XThru.ToPortsMap.b(2, 2);
			this.PortRemap2nd2XThru.MapSingleEndedPorts = true;
			return;
			IL_212:
			num = (short)889978881;
			if (num == 0)
			{
			}
			this.PortRemap2XThru = new PortRemapSetting();
			this.PortRemap2XThru.FromPortsMap = new DutPortsMapping(2);
			this.PortRemap2XThru.FromPortsMap.b(1, int_5);
			this.PortRemap2XThru.FromPortsMap.b(2, int_6);
			this.PortRemap2XThru.ToPortsMap = new DutPortsMapping(2);
			this.PortRemap2XThru.ToPortsMap.b(1, 1);
			this.PortRemap2XThru.ToPortsMap.b(2, 2);
			this.PortRemap2XThru.MapSingleEndedPorts = true;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000ADC7C File Offset: 0x000ABE7C
		private void method_3(StandardNames standardNames_0, int int_5, int int_6)
		{
			short num = (short)1954844;
			short num2 = num;
			num = (short)949802012;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)661651456;
				if (num == 0)
				{
				}
				num = (short)1116209155;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_206;
					case 2:
						goto IL_38D;
					case 4:
						if (standardNames_0 == StandardNames.StdOpenB1)
						{
							num = (short)2017984514;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1508179978;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						if (standardNames_0 == StandardNames.StdOpenA1)
						{
							num = (short)1039597569;
							if (num == 0)
							{
							}
							num = (short)261488648;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)794427392;
						num = (short)2029453316;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (standardNames_0 == StandardNames.StdShortB1)
						{
							num = (short)319815689;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 7:
						goto IL_289;
					case 8:
						goto IL_30B;
					case 9:
						this.PortRemapShortB1 = new PortRemapSetting();
						this.PortRemapShortB1.FromPortsMap = new DutPortsMapping(2);
						this.PortRemapShortB1.FromPortsMap.b(1, int_5);
						this.PortRemapShortB1.FromPortsMap.b(2, int_6);
						this.PortRemapShortB1.ToPortsMap = new DutPortsMapping(2);
						this.PortRemapShortB1.ToPortsMap.b(1, 1);
						this.PortRemapShortB1.ToPortsMap.b(2, 2);
						this.PortRemapShortB1.MapSingleEndedPorts = true;
						num = (short)1222901760;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						if (standardNames_0 == StandardNames.StdShortA1)
						{
							num = (short)1740177409;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)268763142;
						num3 = (int)((IntPtr)num);
						continue;
					}
					if (standardNames_0 == StandardNames.StdFixturedDut)
					{
						num = (short)16449543;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1033633797;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_206:
				this.PortRemapShortA1 = new PortRemapSetting();
				this.PortRemapShortA1.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapShortA1.FromPortsMap.b(1, int_5);
				this.PortRemapShortA1.FromPortsMap.b(2, int_6);
				this.PortRemapShortA1.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapShortA1.ToPortsMap.b(1, 1);
				this.PortRemapShortA1.ToPortsMap.b(2, 2);
				this.PortRemapShortA1.MapSingleEndedPorts = true;
				return;
				IL_289:
				this.PortRemapFixturedDut = new PortRemapSetting();
				this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapFixturedDut.FromPortsMap.b(1, int_5);
				this.PortRemapFixturedDut.FromPortsMap.b(2, int_6);
				this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapFixturedDut.ToPortsMap.b(1, 1);
				this.PortRemapFixturedDut.ToPortsMap.b(2, 2);
				this.PortRemapFixturedDut.MapSingleEndedPorts = true;
				return;
				IL_30B:
				this.PortRemapOpenA1 = new PortRemapSetting();
				this.PortRemapOpenA1.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapOpenA1.FromPortsMap.b(1, int_5);
				this.PortRemapOpenA1.FromPortsMap.b(2, int_6);
				this.PortRemapOpenA1.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapOpenA1.ToPortsMap.b(1, 1);
				this.PortRemapOpenA1.ToPortsMap.b(2, 2);
				this.PortRemapOpenA1.MapSingleEndedPorts = true;
				return;
			}
			}
			IL_38D:
			this.PortRemapOpenB1 = new PortRemapSetting();
			this.PortRemapOpenB1.FromPortsMap = new DutPortsMapping(2);
			this.PortRemapOpenB1.FromPortsMap.b(1, int_5);
			this.PortRemapOpenB1.FromPortsMap.b(2, int_6);
			this.PortRemapOpenB1.ToPortsMap = new DutPortsMapping(2);
			this.PortRemapOpenB1.ToPortsMap.b(1, 1);
			this.PortRemapOpenB1.ToPortsMap.b(2, 2);
			this.PortRemapOpenB1.MapSingleEndedPorts = true;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000AE098 File Offset: 0x000AC298
		private void method_4(StandardNames standardNames_0, int int_5)
		{
			short num = (short)1102095120;
			short num2 = num;
			num = (short)1149608720;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1538719744;
				if (num == 0)
				{
				}
				num = (short)694026243;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_1E4;
					case 2:
						goto IL_305;
					case 4:
						if (standardNames_0 == StandardNames.StdOpenB1)
						{
							num = (short)1341784066;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)932184074;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)148832257;
						if (num == 0)
						{
						}
						if (standardNames_0 == StandardNames.StdOpenA1)
						{
							num = (short)1160380424;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)507052032;
						num = (short)1416757252;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (standardNames_0 == StandardNames.StdShortB1)
						{
							num = (short)1961754633;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 7:
						goto IL_245;
					case 8:
						goto IL_2A5;
					case 9:
						this.PortRemapShortB1 = new PortRemapSetting();
						this.PortRemapShortB1.FromPortsMap = new DutPortsMapping(2);
						this.PortRemapShortB1.FromPortsMap.a(1, 2, int_5);
						this.PortRemapShortB1.ToPortsMap = new DutPortsMapping(2);
						this.PortRemapShortB1.ToPortsMap.a(1, 2, 1);
						this.PortRemapShortB1.MapMixedModePorts = true;
						num = (short)2490368;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
						if (standardNames_0 == StandardNames.StdShortA1)
						{
							num = (short)880738305;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)398917638;
						num3 = (int)((IntPtr)num);
						continue;
					}
					if (standardNames_0 == StandardNames.StdFixturedDut)
					{
						num = (short)2075197447;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1023344645;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_1E4:
				this.PortRemapShortA1 = new PortRemapSetting();
				this.PortRemapShortA1.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapShortA1.FromPortsMap.a(1, 2, int_5);
				this.PortRemapShortA1.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapShortA1.ToPortsMap.a(1, 2, 1);
				this.PortRemapShortA1.MapMixedModePorts = true;
				return;
				IL_245:
				this.PortRemapFixturedDut = new PortRemapSetting();
				this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapFixturedDut.FromPortsMap.a(1, 2, int_5);
				this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapFixturedDut.ToPortsMap.a(1, 2, 1);
				this.PortRemapFixturedDut.MapMixedModePorts = true;
				return;
				IL_2A5:
				this.PortRemapOpenA1 = new PortRemapSetting();
				this.PortRemapOpenA1.FromPortsMap = new DutPortsMapping(2);
				this.PortRemapOpenA1.FromPortsMap.a(1, 2, int_5);
				this.PortRemapOpenA1.ToPortsMap = new DutPortsMapping(2);
				this.PortRemapOpenA1.ToPortsMap.a(1, 2, 1);
				this.PortRemapOpenA1.MapMixedModePorts = true;
				return;
			}
			}
			IL_305:
			this.PortRemapOpenB1 = new PortRemapSetting();
			this.PortRemapOpenB1.FromPortsMap = new DutPortsMapping(2);
			this.PortRemapOpenB1.FromPortsMap.a(1, 2, int_5);
			this.PortRemapOpenB1.ToPortsMap = new DutPortsMapping(2);
			this.PortRemapOpenB1.ToPortsMap.a(1, 2, 1);
			this.PortRemapOpenB1.MapMixedModePorts = true;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000AE40C File Offset: 0x000AC60C
		private void method_5(StandardNames standardNames_0, int int_5, int int_6, int int_7, int int_8)
		{
			short num = (short)1302986753;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (standardNames_0 == StandardNames.Std2nd2XThru)
					{
						num = (short)822804486;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1290731524;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					this.PortRemapFixturedDut = new PortRemapSetting();
					this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(4);
					this.PortRemapFixturedDut.FromPortsMap.b(1, int_5);
					this.PortRemapFixturedDut.FromPortsMap.b(2, int_6);
					this.PortRemapFixturedDut.FromPortsMap.b(3, int_7);
					this.PortRemapFixturedDut.FromPortsMap.b(4, int_8);
					this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(4);
					this.PortRemapFixturedDut.ToPortsMap.b(1, 1);
					this.PortRemapFixturedDut.ToPortsMap.b(2, 2);
					this.PortRemapFixturedDut.ToPortsMap.b(3, 3);
					this.PortRemapFixturedDut.ToPortsMap.b(4, 4);
					this.PortRemapFixturedDut.MapSingleEndedPorts = true;
					num = (short)207355907;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_186;
				case 4:
					if (standardNames_0 == StandardNames.StdFixturedDut)
					{
						num = (short)1800208386;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 5:
					goto IL_190;
				case 6:
					goto IL_2AF;
				}
				if (standardNames_0 == StandardNames.Std2XThru)
				{
					num = (short)1611464709;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1592918016;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_186:
			num = (short)1891106816;
			return;
			IL_190:
			num = (short)765122635;
			short num3 = num;
			num = (short)937744459;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_2AF:
				this.PortRemap2nd2XThru = new PortRemapSetting();
				this.PortRemap2nd2XThru.FromPortsMap = new DutPortsMapping(4);
				this.PortRemap2nd2XThru.FromPortsMap.b(1, int_5);
				this.PortRemap2nd2XThru.FromPortsMap.b(2, int_6);
				this.PortRemap2nd2XThru.FromPortsMap.b(3, int_7);
				this.PortRemap2nd2XThru.FromPortsMap.b(4, int_8);
				this.PortRemap2nd2XThru.ToPortsMap = new DutPortsMapping(4);
				this.PortRemap2nd2XThru.ToPortsMap.b(1, 1);
				this.PortRemap2nd2XThru.ToPortsMap.b(2, 2);
				this.PortRemap2nd2XThru.ToPortsMap.b(3, 3);
				this.PortRemap2nd2XThru.ToPortsMap.b(4, 4);
				this.PortRemap2nd2XThru.MapSingleEndedPorts = true;
				return;
			default:
				num = (short)2073952257;
				if (num == 0)
				{
				}
				num = (short)107085824;
				if (num == 0)
				{
				}
				this.PortRemap2XThru = new PortRemapSetting();
				this.PortRemap2XThru.FromPortsMap = new DutPortsMapping(4);
				this.PortRemap2XThru.FromPortsMap.b(1, int_5);
				this.PortRemap2XThru.FromPortsMap.b(2, int_6);
				this.PortRemap2XThru.FromPortsMap.b(3, int_7);
				this.PortRemap2XThru.FromPortsMap.b(4, int_8);
				this.PortRemap2XThru.ToPortsMap = new DutPortsMapping(4);
				this.PortRemap2XThru.ToPortsMap.b(1, 1);
				this.PortRemap2XThru.ToPortsMap.b(2, 2);
				this.PortRemap2XThru.ToPortsMap.b(3, 3);
				this.PortRemap2XThru.ToPortsMap.b(4, 4);
				this.PortRemap2XThru.MapSingleEndedPorts = true;
				return;
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000AE794 File Offset: 0x000AC994
		private void method_6(StandardNames standardNames_0, int int_5, int int_6)
		{
			short num = (short)2001469441;
			if (num == 0)
			{
			}
			num = (short)1112866817;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (standardNames_0 == StandardNames.Std2nd2XThru)
					{
						num = (short)1879310342;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1060569092;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					this.PortRemapFixturedDut = new PortRemapSetting();
					this.PortRemapFixturedDut.FromPortsMap = new DutPortsMapping(4);
					this.PortRemapFixturedDut.FromPortsMap.a(1, 3, int_5);
					this.PortRemapFixturedDut.FromPortsMap.a(2, 4, int_6);
					this.PortRemapFixturedDut.ToPortsMap = new DutPortsMapping(4);
					this.PortRemapFixturedDut.ToPortsMap.a(1, 3, 1);
					this.PortRemapFixturedDut.ToPortsMap.a(2, 4, 2);
					this.PortRemapFixturedDut.MapMixedModePorts = true;
					num = (short)1485570051;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_151;
				case 4:
					if (standardNames_0 == StandardNames.StdFixturedDut)
					{
						num = (short)255262722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 5:
					goto IL_15B;
				case 6:
					goto IL_223;
				}
				if (standardNames_0 == StandardNames.Std2XThru)
				{
					num = (short)375128069;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1660682240;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_151:
			num = (short)1053818880;
			return;
			IL_15B:
			num = (short)522463753;
			short num3 = num;
			num = (short)1056385545;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_223:
				this.PortRemap2nd2XThru = new PortRemapSetting();
				this.PortRemap2nd2XThru.FromPortsMap = new DutPortsMapping(4);
				this.PortRemap2nd2XThru.FromPortsMap.a(1, 3, int_5);
				this.PortRemap2nd2XThru.FromPortsMap.a(2, 4, int_6);
				this.PortRemap2nd2XThru.ToPortsMap = new DutPortsMapping(4);
				this.PortRemap2nd2XThru.ToPortsMap.a(1, 3, 1);
				this.PortRemap2nd2XThru.ToPortsMap.a(2, 4, 2);
				this.PortRemap2nd2XThru.MapMixedModePorts = true;
				return;
			default:
				num = (short)828833792;
				if (num == 0)
				{
				}
				this.PortRemap2XThru = new PortRemapSetting();
				this.PortRemap2XThru.FromPortsMap = new DutPortsMapping(4);
				this.PortRemap2XThru.FromPortsMap.a(1, 3, int_5);
				this.PortRemap2XThru.FromPortsMap.a(2, 4, int_6);
				this.PortRemap2XThru.ToPortsMap = new DutPortsMapping(4);
				this.PortRemap2XThru.ToPortsMap.a(1, 3, 1);
				this.PortRemap2XThru.ToPortsMap.a(2, 4, 2);
				this.PortRemap2XThru.MapMixedModePorts = true;
				return;
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000AEA4C File Offset: 0x000ACC4C
		public void SetupRemap(StandardNames standarName, string filePath, int int_5, int int_6, int int_7, int int_8)
		{
			short num = (short)835780634;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (int_6 != 0)
					{
						num = (short)6422536;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					return;
				case 4:
					num = (short)152633376;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)9895963;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet == null)
					{
						num = (short)1547829268;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1892614216;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					if (int_8 == 0)
					{
						num = (short)636747815;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_977;
				case 8:
					num = (short)511246398;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (int_5 != 0)
					{
						num = (short)1661272082;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 10:
					switch (standarName)
					{
					case StandardNames.Std2XThru:
					case StandardNames.Std2nd2XThru:
						num = (short)768606244;
						num2 = (int)((IntPtr)num);
						continue;
					case StandardNames.StdFixturedDut:
						num = (short)1790181434;
						num2 = (int)((IntPtr)num);
						continue;
					case StandardNames.StdOpenA1:
					case StandardNames.StdOpenB1:
					case StandardNames.StdShortA1:
					case StandardNames.StdShortB1:
						num = (short)509935670;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)944635954;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 11:
				{
					num = (short)1964563383;
					short num3 = num;
					num = (short)1712970679;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1497759744;
						if (num == 0)
						{
						}
						num = (short)1885077511;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 12:
					num = (short)319619136;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (int_5 != 0)
					{
						num = (short)645267490;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 14:
					num = (short)1051525171;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					return;
				case 16:
					num = (short)1293221928;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (int_6 == 0)
					{
						num = (short)1530396716;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_987;
				case 18:
					num = (short)537198667;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					return;
				case 20:
					return;
				case 21:
					if (int_5 != 0)
					{
						num = (short)592838725;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 22:
					if (int_5 == 0)
					{
						num = (short)1810432025;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_994;
				case 23:
					return;
				case 24:
					if (this.AutoFixtureRemoval_0.GatingOnDutMeasurement)
					{
						num = (short)919666717;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 25:
					return;
				case 26:
					goto IL_58F;
				case 27:
					if (int_8 == 0)
					{
						num = (short)983695388;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_99F;
				case 28:
					return;
				case 29:
					num = (short)1938292812;
					num2 = (int)((IntPtr)num);
					continue;
				case 30:
					if (int_5 == 0)
					{
						num = (short)837484612;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9AE;
				case 31:
					if (int_7 != 0)
					{
						num = (short)1261633547;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 32:
					if (int_5 == 0)
					{
						num = (short)269549587;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9B7;
				case 33:
					goto IL_9C0;
				case 34:
					num = (short)586809411;
					num2 = (int)((IntPtr)num);
					continue;
				case 35:
				{
					if (this.AutoFixtureRemoval_0 == null)
					{
						num = (short)1942749258;
						num2 = (int)((IntPtr)num);
						continue;
					}
					SParameterDataSet sparameterDataSet = SParameterDataSet.a(filePath, false, false, false);
					num = (short)1556283398;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 36:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet.e())
					{
						num = (short)157810731;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)806617143;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 37:
					if (this.AutoFixtureRemoval_0.GatingOnDutMeasurement)
					{
						num = (short)487391236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_391;
				case 38:
					if (int_5 == 0)
					{
						num = (short)753139745;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9D2;
				case 39:
					return;
				case 40:
					if (int_5 != 0)
					{
						num = (short)361103416;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 41:
					if (int_5 != 0)
					{
						num = (short)1096548423;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9E4;
				case 42:
					num = (short)1628962840;
					num2 = (int)((IntPtr)num);
					continue;
				case 43:
					num = (short)685768713;
					num2 = (int)((IntPtr)num);
					continue;
				case 44:
					return;
				case 45:
					if (int_5 != 0)
					{
						num = (short)480772108;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 46:
					num = (short)1551564831;
					num2 = (int)((IntPtr)num);
					continue;
				case 47:
					goto IL_9DB;
				case 48:
					if (this.AutoFixtureRemoval_0.IsOnlyOneFixture)
					{
						num = (short)1572405301;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_391;
				case 49:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet.e())
					{
						num = (short)1591738384;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)187170861;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 50:
					return;
				case 51:
					switch (standarName)
					{
					case StandardNames.Std2XThru:
					case StandardNames.Std2nd2XThru:
						num = (short)320208917;
						num2 = (int)((IntPtr)num);
						continue;
					case StandardNames.StdFixturedDut:
						num = (short)1511784496;
						num2 = (int)((IntPtr)num);
						continue;
					case StandardNames.StdOpenA1:
					case StandardNames.StdOpenB1:
					case StandardNames.StdShortA1:
					case StandardNames.StdShortB1:
						num = (short)1777598486;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)1868955700;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 52:
					return;
				case 53:
					num = (short)605683749;
					num2 = (int)((IntPtr)num);
					continue;
				case 54:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet.e())
					{
						num = (short)2095972418;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)275841062;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 55:
					if (int_5 != 0)
					{
						num = (short)208535609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 56:
					num = (short)1875443713;
					num2 = (int)((IntPtr)num);
					continue;
				case 57:
					num = (short)1934295057;
					num2 = (int)((IntPtr)num);
					continue;
				case 58:
					if (this.AutoFixtureRemoval_0.IsOnlyOneFixture)
					{
						num = (short)521076778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 59:
					num = (short)1094385729;
					num2 = (int)((IntPtr)num);
					continue;
				case 60:
					if (int_6 == 0)
					{
						num = (short)2039676930;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9F2;
				case 61:
					if (int_6 == 0)
					{
						num = (short)985595927;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_9FD;
				case 62:
					if (int_7 != 0)
					{
						num = (short)694026245;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 63:
					num = (short)1054408764;
					num2 = (int)((IntPtr)num);
					continue;
				case 64:
					if (int_6 == 0)
					{
						num = (short)2090729545;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.method_6(standarName, int_5, int_6);
					num = (short)410714127;
					num2 = (int)((IntPtr)num);
					continue;
				case 65:
					if (int_5 != 0)
					{
						num = (short)1069678655;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 66:
					num = (short)1219100685;
					num2 = (int)((IntPtr)num);
					continue;
				case 67:
					if (int_6 == 0)
					{
						num = (short)277282816;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A0A;
				case 68:
					return;
				case 69:
					num = (short)553386045;
					num2 = (int)((IntPtr)num);
					continue;
				case 70:
					if (int_6 == 0)
					{
						num = (short)851509295;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 71:
					num = (short)1599930438;
					num2 = (int)((IntPtr)num);
					continue;
				case 72:
					if (this.AutoFixtureRemoval_0.IsSingleEnded)
					{
						num = (short)119734286;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1003749386;
					num2 = (int)((IntPtr)num);
					continue;
				case 73:
					return;
				case 74:
					return;
				case 75:
					if (int_6 != 0)
					{
						num = (short)1305804846;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 76:
				{
					SParameterDataSet sparameterDataSet;
					if (sparameterDataSet.e())
					{
						num = (short)276365371;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)193265694;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_58F;
				}
				num = (short)1728184369;
				num2 = (int)((IntPtr)num);
				continue;
				IL_391:
				num = (short)153223209;
				num2 = (int)((IntPtr)num);
				continue;
				IL_58F:
				if (string.IsNullOrWhiteSpace(filePath))
				{
					num = (short)723124227;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1598160931;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_977:
			this.method_5(standarName, int_5, int_6, int_7, int_8);
			return;
			IL_987:
			this.method_6(standarName, int_5, int_6);
			return;
			IL_994:
			this.method_1(standarName, int_5);
			return;
			IL_99F:
			this.method_5(standarName, int_5, int_6, int_7, int_8);
			return;
			IL_9AE:
			this.method_4(standarName, int_5);
			return;
			IL_9B7:
			this.method_1(standarName, int_5);
			return;
			IL_9C0:
			num = (short)1523056641;
			if (num == 0)
			{
			}
			return;
			IL_9D2:
			this.method_4(standarName, int_5);
			return;
			IL_9DB:
			num = (short)902627328;
			IL_9E4:
			this.method_2(standarName, int_5, int_6);
			return;
			IL_9F2:
			this.method_3(standarName, int_5, int_6);
			return;
			IL_9FD:
			this.method_2(standarName, int_5, int_6);
			return;
			IL_A0A:
			this.method_3(standarName, int_5, int_6);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000AF474 File Offset: 0x000AD674
		private void method_7(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)2069168128;
			if (this.PortRemap2XThru == null)
			{
				for (;;)
				{
					num = (short)572494225;
					short num2 = num;
					num = (short)1716031889;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_42;
					}
				}
				IL_42:
				num = (short)1466433537;
				if (num == 0)
				{
				}
				num = (short)971374592;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemap2XThru.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemap2XThru.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemap2XThru.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemap2XThru.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000AF534 File Offset: 0x000AD734
		private void method_8(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)888930304;
			if (this.PortRemap2nd2XThru == null)
			{
				for (;;)
				{
					num = (short)423773570;
					short num2 = num;
					num = (short)267011458;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_42;
					}
				}
				IL_42:
				num = (short)1965096961;
				if (num == 0)
				{
				}
				num = (short)1831141376;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemap2nd2XThru.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemap2nd2XThru.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemap2nd2XThru.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemap2nd2XThru.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000AF5F4 File Offset: 0x000AD7F4
		private void method_9(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)502333440;
			num = (short)1061945345;
			if (num == 0)
			{
			}
			if (this.PortRemapFixturedDut == null)
			{
				for (;;)
				{
					num = (short)2009212344;
					short num2 = num;
					num = (short)1186932152;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_53;
					}
				}
				IL_53:
				num = (short)662568960;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemapFixturedDut.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemapFixturedDut.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemapFixturedDut.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemapFixturedDut.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000AF6B4 File Offset: 0x000AD8B4
		private void method_10(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)607518720;
			num = (short)314245121;
			if (num == 0)
			{
			}
			if (this.PortRemapOpenA1 == null)
			{
				for (;;)
				{
					num = (short)690997654;
					short num2 = num;
					num = (short)291096982;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_53;
					}
				}
				IL_53:
				num = (short)1626406912;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemapOpenA1.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemapOpenA1.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemapOpenA1.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemapOpenA1.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000AF774 File Offset: 0x000AD974
		private void method_11(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)842530816;
			if (this.PortRemapOpenB1 == null)
			{
				for (;;)
				{
					num = (short)1358546536;
					short num2 = num;
					num = (short)868861544;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_42;
					}
				}
				IL_42:
				num = (short)1237057536;
				if (num == 0)
				{
				}
				num = (short)2071592961;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemapOpenB1.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemapOpenB1.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemapOpenB1.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemapOpenB1.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000AF834 File Offset: 0x000ADA34
		private void method_12(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)380043264;
			if (this.PortRemapShortA1 == null)
			{
				for (;;)
				{
					num = (short)60861629;
					short num2 = num;
					num = (short)1647357117;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_42;
					}
				}
				IL_42:
				num = (short)1661599745;
				if (num == 0)
				{
				}
				num = (short)570687488;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemapShortA1.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemapShortA1.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemapShortA1.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemapShortA1.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000AF8F4 File Offset: 0x000ADAF4
		private void method_13(RemapPortsArgs remapPortsArgs_0)
		{
			short num = (short)1158283264;
			if (this.PortRemapShortB1 == null)
			{
				for (;;)
				{
					num = (short)1714257882;
					short num2 = num;
					num = (short)1754038234;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_42;
					}
				}
				IL_42:
				num = (short)1151270912;
				if (num == 0)
				{
				}
				num = (short)1230569473;
				if (num == 0)
				{
				}
				return;
			}
			remapPortsArgs_0.FromPortsMap = this.PortRemapShortB1.FromPortsMap;
			remapPortsArgs_0.ToPortsMap = this.PortRemapShortB1.ToPortsMap;
			remapPortsArgs_0.MapSingleEndedData = this.PortRemapShortB1.MapSingleEndedPorts;
			remapPortsArgs_0.MapMixedModeData = this.PortRemapShortB1.MapMixedModePorts;
			remapPortsArgs_0.IsAborted = false;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000AF9B4 File Offset: 0x000ADBB4
		public void Characterize()
		{
			short num = (short)2037317632;
			switch (num)
			{
			default:
			{
				num = (short)1021902849;
				if (num != 0)
				{
				}
				int num3;
				object obj;
				bool flag;
				for (;;)
				{
					num = (short)1539899399;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 3:
							goto IL_2DA;
						case 1:
							num = (short)297467904;
							goto IL_2DA;
						case 2:
							this.AutoFixtureRemoval_0 = new AutoFixtureRemoval();
							num = (short)1222836229;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_3BD;
						case 5:
							goto IL_272;
						case 6:
							if (this.AutoFixtureRemoval_0.CalRefZ0Option == CalibrationReferenceZ0Option.SpecifiedZ0)
							{
								num = (short)1546846218;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_69;
						case 7:
							if (this.AutoFixtureRemoval_0 == null)
							{
								num = (short)504233986;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_272;
						case 8:
							num = (short)766771214;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (num3 != 2)
							{
								num = (short)629997576;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureAB;
							num = (short)844234753;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							this.AutoFixtureRemoval_0.SpecifiedZ0 = this.FixtureRefZValue;
							num = (short)357564429;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							if (num3 != 1)
							{
								num = (short)620560396;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureA;
							num = (short)464846848;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							num = (short)518389769;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							goto IL_69;
						case 14:
							this.AutoFixtureRemoval_0.FixturesNumber = FixturesNumberOption.FixtureA1B16;
							this.AutoFixtureRemoval_0.IsUseStdNPortsFixture = this.Tab1UseThrus;
							num = (short)90439683;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_69:
						this.AutoFixtureRemoval_0.DoSetSystemZ0ToCalRefZ0 = this.SetSysZ;
						this.AutoFixtureRemoval_0.IsBandLimitedDevice = this.FixtureBandLimited;
						this.AutoFixtureRemoval_0.GatingOnDutMeasurement = this.FixtureUseDut;
						this.AutoFixtureRemoval_0.ThruTypeBetweenLeftRightFixtures = this.InFixtureThruType;
						this.AutoFixtureRemoval_0.UserSetThruLengthBetweenLeftRightFixtures = this.InFixtureThruLen;
						this.AutoFixtureRemoval_0.UseStd2XThru = this.Use2XThru;
						this.AutoFixtureRemoval_0.UseStdSecond2XThru = this.Use2nd2XThru;
						this.AutoFixtureRemoval_0.UseStdOpenFixtureA = this.UseOpenA1;
						this.AutoFixtureRemoval_0.UseStdOpenFixtureB = this.UseOpenB1;
						this.AutoFixtureRemoval_0.UseStdShortFixtureA = this.UseShortA1;
						this.AutoFixtureRemoval_0.UseStdShortFixtureB = this.UseShortB1;
						this.AutoFixtureRemoval_0.theIDN = this.IDN;
						this.AutoFixtureRemoval_0.FixtureFilePortOrientation = this.SaveFilePortsOrient;
						this.AutoFixtureRemoval_0.FixtureFileType = this.SaveFileType;
						this.AutoFixtureRemoval_0.CreateWorker();
						obj = ScpiAfr.object_0;
						flag = false;
						num = (short)487784452;
						num2 = (int)((IntPtr)num);
						continue;
						IL_272:
						this.AutoFixtureRemoval_0.CheckOption();
						ScpiAfr.smethod_0(this);
						this.AutoFixtureRemoval_0.FixInputsOption = this.FixtureInputs;
						num3 = this.FixtureCount;
						num = (short)1581383691;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2DA:
						this.AutoFixtureRemoval_0.ResetSelectedStandards();
						this.AutoFixtureRemoval_0.ResetDeembeddingSettings();
						this.AutoFixtureRemoval_0.CorrectMatch = this.FixtureCorrectMatch;
						this.AutoFixtureRemoval_0.CorrectLength = this.FixtureCorrectLength;
						this.AutoFixtureRemoval_0.CalRefZ0Option = this.FixtureRefZ;
						num = (short)2136145926;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3BD:
				try
				{
					for (;;)
					{
						Monitor.Enter(obj, ref flag);
						num = (short)1064370183;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							double? num4;
							bool flag2;
							CalculatedFixtureCharacteristics calculatedFixtureCharacteristics2;
							FixtureNames fixtureName;
							string filePath;
							CalculatedFixtureCharacteristics[] array;
							CalculatedFixtureCharacteristics calculatedFixtureCharacteristics3;
							CalculatedFixtureCharacteristics[] array2;
							CalculatedFixtureCharacteristics calculatedFixtureCharacteristics4;
							bool flag3;
							switch (num2)
							{
							case 0:
							case 46:
								goto IL_14A1;
							case 1:
								if (num4 != null)
								{
									num = (short)833683536;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_112F;
							case 2:
								num = (short)951386112;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								num = (short)123142153;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_1CEB;
							case 5:
							case 19:
							case 67:
								goto IL_112F;
							case 6:
								try
								{
									num = (short)406585344;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_1CCD;
										case 2:
										case 3:
											num = (short)112459777;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdShort, this.FileShortA1, null);
											num = (short)1339686915;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemapShortA1 == null)
										{
											num = (short)1081409540;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdShort, this.FileShortA1, new Action<RemapPortsArgs>(this.method_12));
											num = (short)1623654402;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_1CCD:
									goto IL_1211;
								}
								catch (Exception ex)
								{
									throw new Exception(string.Format("Import ASHort standard file failed. {0}", ex.Message));
								}
								goto IL_1CEB;
							case 7:
								if (this.Use2XThru)
								{
									num = (short)1755316266;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1661;
							case 8:
							case 29:
								num = (short)1500250183;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								if (!string.IsNullOrWhiteSpace(useFixtureOpenShortStd.OpenFilePath))
								{
									num = (short)797245508;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_DA8;
							}
							case 10:
								goto IL_1EFB;
							case 11:
							{
								FixtureNames[] allFixtureNames;
								if (num3 >= allFixtureNames.Length)
								{
									num = (short)703004718;
									num2 = (int)((IntPtr)num);
									continue;
								}
								FixtureNames fixName = allFixtureNames[num3];
								UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
								UseFixtureOpenShortStd useFixtureOpenShortStd = useStdOpenShortFixtureA1B[fixName];
								num = (short)217579604;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 12:
							case 75:
								num = (short)1190133825;
								num2 = (int)((IntPtr)num);
								continue;
							case 13:
								if (num4 != null)
								{
									num = (short)660799565;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1308;
							case 14:
							case 78:
								num = (short)1325596683;
								num2 = (int)((IntPtr)num);
								continue;
							case 15:
								num = (short)1399849010;
								num2 = (int)((IntPtr)num);
								continue;
							case 16:
								num = (short)423886875;
								num2 = (int)((IntPtr)num);
								continue;
							case 17:
								num = (short)1398145072;
								num2 = (int)((IntPtr)num);
								continue;
							case 18:
							{
								flag2 = true;
								CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = calculatedFixtureCharacteristics2;
								double num5 = 2.0;
								num4 = this.FixtureAGate;
								calculatedFixtureCharacteristics.GateStopA11 = num5 * num4.Value;
								calculatedFixtureCharacteristics2.GatingChanged = true;
								this.AutoFixtureRemoval_0.CharSettingsChanged();
								num = (short)1413939219;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 20:
								num = (short)2054619157;
								num2 = (int)((IntPtr)num);
								continue;
							case 21:
								if (this.FileFixturedDut == string.Empty)
								{
									num = (short)1074790485;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1A69;
							case 22:
								if (this.FixtureUseDut)
								{
									num = (short)802357285;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1A69;
							case 23:
								if (this.ImMethod == ImpedanceMethod.Auto)
								{
									num = (short)166920233;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1A33;
							case 24:
								if (fixtureName != FixtureNames.FixtureB)
								{
									num = (short)826671121;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num4 = this.FixtureBLength;
								num = (short)1475870733;
								num2 = (int)((IntPtr)num);
								continue;
							case 25:
							case 35:
								num = (short)1817509946;
								num2 = (int)((IntPtr)num);
								continue;
							case 26:
								if (this.UseShortB1)
								{
									num = (short)346030169;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_CFE;
							case 27:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								if (!string.IsNullOrWhiteSpace(useFixtureOpenShortStd.ShortFilePath))
								{
									num = (short)441909279;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_DDF;
							}
							case 28:
							case 52:
							case 56:
								num3++;
								num = (short)1952120840;
								num2 = (int)((IntPtr)num);
								continue;
							case 30:
								goto IL_191D;
							case 31:
								try
								{
									UseFixtureOpenShortStd useFixtureOpenShortStd;
									FixtureNames fixName;
									this.AutoFixtureRemoval_0.Worker.LoadStd(fixName, StandardTypes.StdShort, useFixtureOpenShortStd.ShortFilePath, null);
									goto IL_DDF;
								}
								catch (Exception ex2)
								{
									throw new Exception(string.Format("Import multi-port short standard file failed. {0}", ex2.Message));
								}
								goto IL_191D;
							case 32:
								goto IL_188A;
							case 33:
							case 48:
							case 60:
								goto IL_1308;
							case 34:
								try
								{
									num = (short)1984954368;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_17FF;
										case 1:
											goto IL_186C;
										case 2:
											goto IL_17EB;
										case 3:
										{
											num = (short)306551556;
											short num6 = num;
											num = (short)614636292;
											switch ((num6 == num) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												num = (short)1085276160;
												if (num == 0)
												{
													goto IL_17EB;
												}
												goto IL_17EB;
											}
											break;
										}
										case 4:
											break;
										default:
											goto IL_17FF;
										}
										this.AutoFixtureRemoval_0.Worker.LoadStdSecond2XThru(this.File2nd2XThru, null);
										num = (short)1826947074;
										num2 = (int)((IntPtr)num);
										continue;
										IL_17EB:
										num = (short)678625281;
										num2 = (int)((IntPtr)num);
										continue;
										IL_17FF:
										if (this.PortRemap2nd2XThru == null)
										{
											num = (short)259784708;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStdSecond2XThru(this.File2nd2XThru, new Action<RemapPortsArgs>(this.method_8));
											num = (short)898760707;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_186C:
									goto IL_1342;
								}
								catch (Exception ex3)
								{
									throw new Exception(string.Format("Import second THRU standard file failed. {0}", ex3.Message));
								}
								goto IL_188A;
							case 36:
								if (fixtureName != FixtureNames.FixtureA)
								{
									num = (short)576979006;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num4 = this.FixtureAGate;
								num = (short)1160708170;
								num2 = (int)((IntPtr)num);
								continue;
							case 37:
								num = (short)2070806616;
								num2 = (int)((IntPtr)num);
								continue;
							case 38:
								if (this.UseOpenB1)
								{
									num = (short)1744371793;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_EF4;
							case 39:
								if (num4 != null)
								{
									num = (short)1837826101;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1308;
							case 40:
								if (this.AutoFixtureRemoval_0.IsMultiFixturesCharacterization)
								{
									num = (short)2121596975;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_14A1;
							case 41:
								num = (short)1303511044;
								num2 = (int)((IntPtr)num);
								continue;
							case 42:
								try
								{
									num = (short)940572672;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_1646;
										case 2:
										case 3:
											num = (short)1317339137;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStd2XThru(this.File2XThru, null);
											num = (short)860291075;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemap2XThru == null)
										{
											num = (short)704184324;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStd2XThru(this.File2XThru, new Action<RemapPortsArgs>(this.method_7));
											num = (short)1477312514;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_1646:;
								}
								catch (Exception ex4)
								{
									throw new Exception(string.Format("Import THRU standard file failed. {0}", ex4.Message));
								}
								goto IL_1661;
							case 43:
							{
								if (this.AutoFixtureRemoval_0.IsUseStdNPortsFixture)
								{
									num = (short)2009137245;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B = this.UseStdOpenShortFixtureA1B16;
								FixtureNames[] allFixtureNames = useStdOpenShortFixtureA1B.GetAllFixtureNames();
								num3 = 0;
								num = (short)283574286;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 44:
								if (this.ImMethod == ImpedanceMethod.User)
								{
									num = (short)612892736;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_A9C;
							case 45:
								if (fixtureName != FixtureNames.FixtureB)
								{
									num = (short)186122322;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num4 = this.FixtureBGate;
								num = (short)894828545;
								num2 = (int)((IntPtr)num);
								continue;
							case 47:
								num = (short)1484062763;
								num2 = (int)((IntPtr)num);
								continue;
							case 49:
								if (!this.UseOpenA1)
								{
									num = (short)1957429335;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1161;
							case 50:
								if (this.InFixtureThruType == ThruTypesBetweenFixtures.UnknownThruUseDut)
								{
									num = (short)1030488115;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1037;
							case 51:
								goto IL_11DB;
							case 53:
								goto IL_1405;
							case 54:
								try
								{
									FixtureNames fixName2;
									StandardTypes stdType;
									this.AutoFixtureRemoval_0.Worker.LoadStd(fixName2, stdType, filePath, null);
									goto IL_C00;
								}
								catch (Exception ex5)
								{
									throw new Exception(string.Format("Import multi-port thru standard file failed. {0}", ex5.Message));
								}
								goto IL_1405;
							case 55:
								goto IL_A9C;
							case 57:
								num = (short)990380062;
								num2 = (int)((IntPtr)num);
								continue;
							case 58:
								if (num3 >= array.Length)
								{
									num = (short)1444347999;
									num2 = (int)((IntPtr)num);
									continue;
								}
								calculatedFixtureCharacteristics3 = array[num3];
								fixtureName = calculatedFixtureCharacteristics3.FixtureName;
								num = (short)1452212310;
								num2 = (int)((IntPtr)num);
								continue;
							case 59:
								if (this.Use2nd2XThru)
								{
									num = (short)1611268130;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1342;
							case 61:
								num = (short)1426587700;
								num2 = (int)((IntPtr)num);
								continue;
							case 62:
								num = (short)654508077;
								num2 = (int)((IntPtr)num);
								continue;
							case 63:
								num = (short)355663896;
								num2 = (int)((IntPtr)num);
								continue;
							case 64:
								array = array2;
								num3 = 0;
								num = (short)46465053;
								num2 = (int)((IntPtr)num);
								continue;
							case 65:
								goto IL_1262;
							case 66:
							case 92:
								num = (short)1514143820;
								num2 = (int)((IntPtr)num);
								continue;
							case 68:
								try
								{
									UseFixtureOpenShortStd useFixtureOpenShortStd;
									FixtureNames fixName;
									this.AutoFixtureRemoval_0.Worker.LoadStd(fixName, StandardTypes.StdOpen, useFixtureOpenShortStd.OpenFilePath, null);
									goto IL_DA8;
								}
								catch (Exception ex6)
								{
									throw new Exception(string.Format("Import multi-port open standard file failed. {0}", ex6.Message));
								}
								goto IL_1262;
							case 69:
								if (this.UseShortA1)
								{
									num = (short)1384579078;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1211;
							case 70:
								if (!this.UseFixturedDut)
								{
									num = (short)1550450703;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_11DB;
							case 71:
								if (num3 >= array.Length)
								{
									num = (short)1038155831;
									num2 = (int)((IntPtr)num);
									continue;
								}
								calculatedFixtureCharacteristics4 = array[num3];
								fixtureName = calculatedFixtureCharacteristics4.FixtureName;
								num = (short)2120351776;
								num2 = (int)((IntPtr)num);
								continue;
							case 72:
								goto IL_1161;
							case 73:
								num = (short)1367474199;
								num2 = (int)((IntPtr)num);
								continue;
							case 74:
								if (num4 != null)
								{
									num = (short)151191570;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_112F;
							case 76:
							{
								FixtureNames[] allFixtureNames;
								if (num3 >= allFixtureNames.Length)
								{
									num = (short)887226370;
									num2 = (int)((IntPtr)num);
									continue;
								}
								FixtureNames fixName2 = allFixtureNames[num3];
								UseFixtureNPortsStdCollection useStdNPortsFixtureCollection;
								UseFixtureNPortsStd useFixtureNPortsStd = useStdNPortsFixtureCollection[fixName2];
								StandardTypes stdType = useFixtureNPortsStd.stdType;
								filePath = useFixtureNPortsStd.FilePath;
								num = (short)2138636378;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 77:
							{
								CalculatedFixtureCharacteristics calculatedFixtureCharacteristics5 = calculatedFixtureCharacteristics3;
								num4 = this.FixtureBLength;
								calculatedFixtureCharacteristics5.EditedFixtureLength = num4.Value;
								calculatedFixtureCharacteristics3.FixtureLengthChanged = true;
								this.AutoFixtureRemoval_0.CharSettingsChanged();
								num = (short)130940961;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 79:
								try
								{
									num = (short)146210816;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_101C;
										case 2:
										case 3:
											num = (short)957546497;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStdFixturedDut(this.FileFixturedDut, null);
											num = (short)643039235;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemapFixturedDut == null)
										{
											num = (short)747896836;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStdFixturedDut(this.FileFixturedDut, new Action<RemapPortsArgs>(this.method_9));
											num = (short)664469506;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_101C:;
								}
								catch (Exception ex7)
								{
									throw new Exception(string.Format("Import Fixture DUT standard file failed. {0}", ex7.Message));
								}
								goto IL_1037;
							case 80:
							{
								flag3 = true;
								CalculatedFixtureCharacteristics calculatedFixtureCharacteristics6 = calculatedFixtureCharacteristics2;
								double num7 = 2.0;
								num4 = this.FixtureBGate;
								calculatedFixtureCharacteristics6.GateStopA11 = num7 * num4.Value;
								calculatedFixtureCharacteristics2.GatingChanged = true;
								this.AutoFixtureRemoval_0.CharSettingsChanged();
								num = (short)2066481219;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 81:
								try
								{
									num = (short)1478557696;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_ED9;
										case 2:
										case 3:
											num = (short)806682625;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdOpen, this.FileOpenB1, null);
											num = (short)492175363;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemapOpenB1 == null)
										{
											num = (short)525008900;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdOpen, this.FileOpenB1, new Action<RemapPortsArgs>(this.method_11));
											num = (short)1942552578;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_ED9:;
								}
								catch (Exception ex8)
								{
									throw new Exception(string.Format("Import BOPen standard file failed. {0}", ex8.Message));
								}
								goto IL_EF4;
							case 82:
								num = (short)197853189;
								num2 = (int)((IntPtr)num);
								continue;
							case 83:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								if (useFixtureOpenShortStd.UseShortStd)
								{
									num = (short)818479120;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_DDF;
							}
							case 84:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								if (useFixtureOpenShortStd.UseOpenStd)
								{
									num = (short)10354691;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_DA8;
							}
							case 85:
								goto IL_1F27;
							case 86:
								if (fixtureName != FixtureNames.FixtureA)
								{
									num = (short)1064960063;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num4 = this.FixtureALength;
								num = (short)803930151;
								num2 = (int)((IntPtr)num);
								continue;
							case 87:
								num = (short)529858656;
								num2 = (int)((IntPtr)num);
								continue;
							case 88:
								if (this.UseFixturedDut)
								{
									num = (short)865140756;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1F27;
							case 89:
								try
								{
									num = (short)1641414656;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_CE3;
										case 2:
										case 3:
											num = (short)78643201;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdShort, this.FileShortB1, null);
											num = (short)1692336131;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemapShortB1 == null)
										{
											num = (short)920518660;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdShort, this.FileShortB1, new Action<RemapPortsArgs>(this.method_13));
											num = (short)1288175618;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_CE3:;
								}
								catch (Exception ex9)
								{
									throw new Exception(string.Format("Import BSHort standard file failed. {0}", ex9.Message));
								}
								goto IL_CFE;
							case 90:
								goto IL_BE0;
							case 91:
								try
								{
									num = (short)976945152;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_BC2;
										case 2:
										case 3:
											num = (short)411172865;
											num2 = (int)((IntPtr)num);
											continue;
										case 4:
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdOpen, this.FileOpenA1, null);
											num = (short)185663491;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (this.PortRemapOpenA1 == null)
										{
											num = (short)1240137732;
											num2 = (int)((IntPtr)num);
										}
										else
										{
											this.AutoFixtureRemoval_0.Worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdOpen, this.FileOpenA1, new Action<RemapPortsArgs>(this.method_10));
											num = (short)936378370;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_BC2:
									goto IL_3E4;
								}
								catch (Exception ex10)
								{
									throw new Exception(string.Format("Import AOPen standard file failed. {0}", ex10.Message));
								}
								goto IL_BE0;
							case 93:
							{
								UseFixtureNPortsStdCollection useStdNPortsFixtureCollection = this.UseStdNPortsFixtureCollection;
								FixtureNames[] allFixtureNames = useStdNPortsFixtureCollection.GetAllFixtureNames();
								num3 = 0;
								num = (short)190644290;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 94:
								try
								{
									for (;;)
									{
										ImpedanceIteratorHelper impedanceIteratorHelper = new ImpedanceIteratorHelper(true, this.AutoFixtureRemoval_0);
										num = (short)925827075;
										num2 = (int)((IntPtr)num);
										for (;;)
										{
											switch (num2)
											{
											case 0:
												num = (short)1704132610;
												num2 = (int)((IntPtr)num);
												continue;
											case 1:
											{
												if (fixtureName != FixtureNames.FixtureB)
												{
													num = (short)1167261696;
													num2 = (int)((IntPtr)num);
													continue;
												}
												CalculatedFixtureCharacteristics calculatedFixtureCharacteristics7;
												this.ZBSingleEnded = calculatedFixtureCharacteristics7.ZSe;
												this.ZBDifferential = calculatedFixtureCharacteristics7.ZDiff;
												this.ZBCommonMode = calculatedFixtureCharacteristics7.Zcomn;
												num = (short)2143813640;
												num2 = (int)((IntPtr)num);
												continue;
											}
											case 2:
											case 6:
											case 8:
												num3++;
												num = (short)2004287499;
												num2 = (int)((IntPtr)num);
												continue;
											case 3:
												if (flag2 || flag3)
												{
													num = (short)693829646;
													num2 = (int)((IntPtr)num);
													continue;
												}
												goto IL_8B3;
											case 4:
											{
												if (num3 >= array.Length)
												{
													num = (short)468058122;
													num2 = (int)((IntPtr)num);
													continue;
												}
												CalculatedFixtureCharacteristics calculatedFixtureCharacteristics7 = array[num3];
												fixtureName = calculatedFixtureCharacteristics7.FixtureName;
												num = (short)379650061;
												num2 = (int)((IntPtr)num);
												continue;
											}
											case 5:
												goto IL_A81;
											case 7:
											case 11:
												num = (short)1906966532;
												num2 = (int)((IntPtr)num);
												continue;
											case 9:
												num = (short)964362241;
												num2 = (int)((IntPtr)num);
												continue;
											case 10:
												num = (short)173867013;
												num2 = (int)((IntPtr)num);
												continue;
											case 12:
												try
												{
													num = (short)1370423313;
													num2 = (int)((IntPtr)num);
													for (;;)
													{
														int num8;
														double[] xdata;
														AdvancedFixtureCharacterizationConfig advancedFixtureCharacterizationConfig;
														int num10;
														switch (num2)
														{
														case 0:
															if (num8 < xdata.Length)
															{
																num = (short)1436024836;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_6EC;
														case 1:
															goto IL_8A3;
														case 2:
															num = (short)231866396;
															num2 = (int)((IntPtr)num);
															continue;
														case 3:
															num = (short)1815740430;
															num2 = (int)((IntPtr)num);
															continue;
														case 4:
															num = (short)1759248393;
															num2 = (int)((IntPtr)num);
															continue;
														case 5:
															num = (short)1133445132;
															num2 = (int)((IntPtr)num);
															continue;
														case 6:
														case 17:
														case 18:
															goto IL_602;
														case 7:
															if (num4 != null)
															{
																num = (short)679804949;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_538;
														case 8:
														case 23:
															num = (short)1004404736;
															num2 = (int)((IntPtr)num);
															continue;
														case 9:
														{
															double num9;
															if (xdata[num8] >= num9)
															{
																num = (short)1147797515;
																num2 = (int)((IntPtr)num);
																continue;
															}
															num8++;
															num = (short)1338114056;
															num2 = (int)((IntPtr)num);
															continue;
														}
														case 10:
														{
															List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator;
															if (!enumerator.MoveNext())
															{
																num = (short)444334102;
																num2 = (int)((IntPtr)num);
																continue;
															}
															advancedFixtureCharacterizationConfig = enumerator.Current;
															num = (short)1348730899;
															num2 = (int)((IntPtr)num);
															continue;
														}
														case 11:
															goto IL_6EC;
														case 12:
															if (advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.FixtureName == FixtureNames.FixtureA)
															{
																num = (short)846594072;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_634;
														case 13:
														case 15:
															num = (short)1399717915;
															num2 = (int)((IntPtr)num);
															continue;
														case 14:
															if (advancedFixtureCharacterizationConfig.CalculatedParentFixtureChars.FixtureName == FixtureNames.FixtureB)
															{
																num = (short)144048144;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_602;
														case 16:
														{
															num4 = this.FixtureBGate;
															double value = num4.Value;
															double[] xdata2 = advancedFixtureCharacterizationConfig.MeasuredStdImpedance.XData;
															num10 = 0;
															num = (short)115867661;
															num2 = (int)((IntPtr)num);
															continue;
														}
														case 19:
															if (flag2)
															{
																num = (short)917635077;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_634;
														case 20:
															if (flag3)
															{
																num = (short)594214915;
																num2 = (int)((IntPtr)num);
																continue;
															}
															goto IL_602;
														case 21:
														{
															num4 = this.ZMakerXValue;
															double num9 = num4.Value;
															num = (short)464453658;
															num2 = (int)((IntPtr)num);
															continue;
														}
														case 22:
															num = (short)529989633;
															num2 = (int)((IntPtr)num);
															continue;
														case 24:
														{
															num4 = this.FixtureAGate;
															double num9 = num4.Value;
															num4 = this.ZMakerXValue;
															num = (short)492765191;
															num2 = (int)((IntPtr)num);
															continue;
														}
														case 25:
															break;
														case 26:
															goto IL_538;
														case 27:
														{
															double[] xdata2;
															if (num10 < xdata2.Length)
															{
																num = (short)1010565122;
																num2 = (int)((IntPtr)num);
																continue;
															}
															break;
														}
														case 28:
														{
															double value;
															double[] xdata2;
															if (xdata2[num10] >= value)
															{
																num = (short)754384921;
																num2 = (int)((IntPtr)num);
																continue;
															}
															num10++;
															num = (short)963641359;
															num2 = (int)((IntPtr)num);
															continue;
														}
														default:
															goto IL_602;
														}
														advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = advancedFixtureCharacterizationConfig.MeasuredStdImpedance.YData[num10];
														num = (short)2093350930;
														num2 = (int)((IntPtr)num);
														continue;
														IL_538:
														xdata = advancedFixtureCharacterizationConfig.MeasuredStdImpedance.XData;
														num8 = 0;
														num = (short)938737687;
														num2 = (int)((IntPtr)num);
														continue;
														IL_602:
														num = (short)262471690;
														num2 = (int)((IntPtr)num);
														continue;
														IL_634:
														num = (short)390660116;
														num2 = (int)((IntPtr)num);
														continue;
														IL_6EC:
														advancedFixtureCharacterizationConfig.MeasuredFixtureZ0 = advancedFixtureCharacterizationConfig.MeasuredStdImpedance.YData[num8];
														num = (short)1583546374;
														num2 = (int)((IntPtr)num);
													}
													IL_8A3:;
												}
												finally
												{
													List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator;
													((IDisposable)enumerator).Dispose();
												}
												goto IL_8B3;
											case 13:
											{
												if (fixtureName != FixtureNames.FixtureA)
												{
													num = (short)1259143177;
													num2 = (int)((IntPtr)num);
													continue;
												}
												CalculatedFixtureCharacteristics calculatedFixtureCharacteristics7;
												this.ZASingleEnded = calculatedFixtureCharacteristics7.ZSe;
												this.ZADifferential = calculatedFixtureCharacteristics7.ZDiff;
												this.ZACommonMode = calculatedFixtureCharacteristics7.Zcomn;
												num = (short)190906374;
												num2 = (int)((IntPtr)num);
												continue;
											}
											case 14:
											{
												List<AdvancedFixtureCharacterizationConfig>.Enumerator enumerator = impedanceIteratorHelper.FixtureCharacterList.GetEnumerator();
												num = (short)590020620;
												num2 = (int)((IntPtr)num);
												continue;
											}
											}
											break;
											IL_8B3:
											WndMeasureImpedance.IterateAll(this.AutoFixtureRemoval_0, impedanceIteratorHelper.FixtureCharacterList.ToArray(), new Action(impedanceIteratorHelper.SetImpedanceBack));
											array = array2;
											num3 = 0;
											num = (short)1160839175;
											num2 = (int)((IntPtr)num);
										}
									}
									IL_A81:;
								}
								catch (Exception ex11)
								{
									throw new Exception(string.Format("Fixture impedance auto iteration failed. {0}", ex11.Message));
								}
								goto IL_A9C;
							case 95:
								num = (short)1811152906;
								num2 = (int)((IntPtr)num);
								continue;
							case 96:
								if (this.InFixtureThruType == ThruTypesBetweenFixtures.UnknownThruUseReflects)
								{
									num = (short)383647816;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_3E4;
							}
							break;
							IL_3E4:
							num = (short)636485670;
							num2 = (int)((IntPtr)num);
							continue;
							IL_A9C:
							array = array2;
							num3 = 0;
							num = (short)823263257;
							num2 = (int)((IntPtr)num);
							continue;
							IL_BE0:
							if (!string.IsNullOrWhiteSpace(filePath))
							{
								num = (short)1618411574;
								num2 = (int)((IntPtr)num);
								continue;
							}
							IL_C00:
							num3++;
							num = (short)1426784348;
							num2 = (int)((IntPtr)num);
							continue;
							IL_CFE:
							num = (short)1648295976;
							num2 = (int)((IntPtr)num);
							continue;
							IL_DA8:
							num = (short)1101004883;
							num2 = (int)((IntPtr)num);
							continue;
							IL_DDF:
							num3++;
							num = (short)27000910;
							num2 = (int)((IntPtr)num);
							continue;
							IL_EF4:
							num = (short)133627973;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1037:
							num = (short)442105905;
							num2 = (int)((IntPtr)num);
							continue;
							IL_112F:
							num3++;
							num = (short)1799356428;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1161:
							num = (short)1376911451;
							num2 = (int)((IntPtr)num);
							continue;
							IL_11DB:
							num = (short)702152783;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1211:
							num = (short)1338703898;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1262:
							if (num3 >= array.Length)
							{
								num = (short)243793993;
								num2 = (int)((IntPtr)num);
								continue;
							}
							calculatedFixtureCharacteristics2 = array[num3];
							fixtureName = calculatedFixtureCharacteristics2.FixtureName;
							num = (short)357629988;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1308:
							num3++;
							num = (short)571146275;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1342:
							num = (short)82116630;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1405:
							CalculatedFixtureCharacteristics calculatedFixtureCharacteristics8 = calculatedFixtureCharacteristics3;
							num4 = this.FixtureALength;
							calculatedFixtureCharacteristics8.EditedFixtureLength = num4.Value;
							calculatedFixtureCharacteristics3.FixtureLengthChanged = true;
							this.AutoFixtureRemoval_0.CharSettingsChanged();
							num = (short)25559100;
							num2 = (int)((IntPtr)num);
							continue;
							IL_14A1:
							array2 = this.AutoFixtureRemoval_0.CalculatedFixtureChars.ToArray();
							flag2 = false;
							flag3 = false;
							array = array2;
							num3 = 0;
							num = (short)231211083;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1661:
							num = (short)897187899;
							num2 = (int)((IntPtr)num);
							continue;
							IL_188A:
							if (fixtureName != FixtureNames.FixtureA)
							{
								num = (short)1554907193;
								num2 = (int)((IntPtr)num);
								continue;
							}
							calculatedFixtureCharacteristics4.ZSe = this.ZASingleEnded;
							calculatedFixtureCharacteristics4.ZDiff = this.ZADifferential;
							calculatedFixtureCharacteristics4.Zcomn = this.ZACommonMode;
							num = (short)2122711068;
							num2 = (int)((IntPtr)num);
							continue;
							IL_191D:
							if (fixtureName != FixtureNames.FixtureB)
							{
								num = (short)2067660861;
								num2 = (int)((IntPtr)num);
								continue;
							}
							calculatedFixtureCharacteristics4.ZSe = this.ZBSingleEnded;
							calculatedFixtureCharacteristics4.ZDiff = this.ZBDifferential;
							calculatedFixtureCharacteristics4.Zcomn = this.ZBCommonMode;
							num = (short)99090488;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1A33:
							num = (short)1277231148;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1CEB:
							if (this.FixtureRefZ != CalibrationReferenceZ0Option.MeasuredFixtureZ0)
							{
								num = (short)902168670;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1A33;
							IL_1A69:
							num = (short)9764934;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_1EFB:
					try
					{
						this.AutoFixtureRemoval_0.Worker.Characterize();
						return;
					}
					catch (Exception ex12)
					{
						throw new Exception(string.Format("Fixture characterization failed. {0}", ex12.Message));
					}
					IL_1F27:
					throw new Exception("The Fixture DUT standard not used, but Fixture DUT correction state is ON.");
				}
				finally
				{
					num = (short)43253762;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							Monitor.Exit(obj);
							num = (short)1589903361;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_1F8A;
						}
						if (!flag)
						{
							break;
						}
						num = (short)1816461312;
						num2 = (int)((IntPtr)num);
					}
					IL_1F8A:;
				}
				return;
			}
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000B1AA0 File Offset: 0x000AFCA0
		public void FixtureImpedanceIterate()
		{
			short num = (short)1730740225;
			if (num == 0)
			{
			}
			num = (short)900595716;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_DF;
				case 1:
					goto IL_4E;
				case 2:
					if (this.AutoFixtureRemoval_0.Worker == null)
					{
						num = (short)1658912769;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DF;
				case 3:
				{
					num = (short)1168379344;
					short num3 = num;
					num = (short)999427536;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						num = (short)884211712;
						if (num == 0)
						{
						}
						num = (short)1847132162;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
					goto IL_113;
				}
				num = (short)1749155840;
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)1703346179;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_4E:
				this.Characterize();
				num = (short)1524629504;
				num2 = (int)((IntPtr)num);
				continue;
				IL_DF:
				num = (short)1174077445;
				num2 = (int)((IntPtr)num);
			}
			IL_113:
			try
			{
				ImpedanceIteratorHelper impedanceIteratorHelper = new ImpedanceIteratorHelper(true, this.AutoFixtureRemoval_0);
				WndMeasureImpedance.IterateAll(this.AutoFixtureRemoval_0, impedanceIteratorHelper.FixtureCharacterList.ToArray(), new Action(impedanceIteratorHelper.SetImpedanceBack));
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Fixture impedance auto iteration failed. {0}", ex.Message));
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000B1C1C File Offset: 0x000AFE1C
		public void SaveFixtureFiles()
		{
			short num = (short)1499987968;
			switch (num)
			{
			default:
			{
				num = (short)587137028;
				int num2 = (int)((IntPtr)num);
				object obj;
				bool flag;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_B8;
					case 1:
						IL_69:
						this.Characterize();
						num = (short)314900480;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)600309761;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B8;
					case 3:
						num = (short)1143734274;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)872087552;
						break;
					case 5:
						goto IL_F6;
					}
					num = (short)562429953;
					if (num == 0)
					{
					}
					if (this.AutoFixtureRemoval_0 != null)
					{
						num = (short)171048963;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_69;
					IL_B8:
					obj = ScpiAfr.object_0;
					flag = false;
					num = (short)645398533;
					num2 = (int)((IntPtr)num);
				}
				IL_F6:
				try
				{
					Monitor.Enter(obj, ref flag);
					this.AutoFixtureRemoval_0.Worker.NormalizePortZWhenSavingFixtureFiles = this.bool_13;
					this.AutoFixtureRemoval_0.FixtureFileFolder = this.AutoFixtureRemoval_0.GetLocalDataFolder();
					this.AutoFixtureRemoval_0.FixtureFileBaseName = "Scpi_Fixture_Temp";
					string[] array = this.AutoFixtureRemoval_0.SaveFixtureFiles();
					try
					{
						for (;;)
						{
							num = (short)916258834;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								int num3;
								string[] array2;
								string fileNameWithoutExtension;
								string directoryName;
								switch (num2)
								{
								case 0:
									if (num3 >= array2.Length)
									{
										num = (short)2049376259;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_35F;
								case 1:
								case 6:
									goto IL_16A;
								case 2:
								{
									string fixtureAFile = this.FixtureAFile;
									num = (short)103481358;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 3:
									num = (short)1130627078;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
								case 11:
									num = (short)1595801600;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
								{
									string fixtureAFile2 = this.FixtureAFile;
									num = (short)1120153556;
									short num4 = num;
									num = (short)531640276;
									switch ((num4 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_35F;
									default:
										num = (short)1985806336;
										if (num == 0)
										{
										}
										num = (short)1429340167;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 7:
								{
									string fixtureAFile2;
									if (!string.IsNullOrWhiteSpace(fixtureAFile2))
									{
										num = (short)1958019081;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_16A;
								}
								case 8:
									if (array.Length != 0)
									{
										num = (short)1905655810;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_23E;
								case 9:
								{
									string fixtureAFile2;
									fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fixtureAFile2);
									directoryName = Path.GetDirectoryName(fixtureAFile2);
									array2 = array;
									num3 = 0;
									num = (short)1698758667;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 10:
									goto IL_23E;
								case 12:
								{
									string fixtureBFile;
									File.Copy(array[1], fixtureBFile, true);
									num = (short)1451163649;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 13:
									goto IL_45C;
								case 14:
								{
									string fixtureAFile;
									if (!string.IsNullOrWhiteSpace(fixtureAFile))
									{
										num = (short)1172045839;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_23E;
								}
								case 15:
								{
									string fixtureAFile;
									File.Copy(array[0], fixtureAFile, true);
									num = (short)1784610826;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 16:
								{
									string fixtureBFile = this.FixtureBFile;
									num = (short)117899281;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 17:
								{
									string fixtureBFile;
									if (!string.IsNullOrWhiteSpace(fixtureBFile))
									{
										num = (short)1758920716;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_16A;
								}
								case 18:
									if (this.AutoFixtureRemoval_0.FixturesNumber == FixturesNumberOption.FixtureA1B16)
									{
										num = (short)483131397;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)108396552;
									num2 = (int)((IntPtr)num);
									continue;
								case 19:
									if (array.Length > 1)
									{
										num = (short)1055260688;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_16A;
								}
								break;
								IL_16A:
								num = (short)1731264525;
								num2 = (int)((IntPtr)num);
								continue;
								IL_23E:
								num = (short)830734355;
								num2 = (int)((IntPtr)num);
								continue;
								IL_35F:
								string text = array2[num3];
								string path = Path.GetFileName(text).Replace("Scpi_Fixture_Temp", fileNameWithoutExtension);
								string destFileName = Path.Combine(directoryName, path);
								File.Copy(text, destFileName, true);
								num3++;
								num = (short)211943428;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_45C:;
					}
					catch (Exception ex)
					{
						throw new Exception(string.Format("Copy fixture files failed. {0}", ex.Message));
					}
				}
				finally
				{
					num = (short)375193601;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_4CF;
						case 2:
							Monitor.Exit(obj);
							num = (short)1195704320;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (!flag)
						{
							break;
						}
						num = (short)2143682562;
						num2 = (int)((IntPtr)num);
					}
					IL_4CF:;
				}
				return;
			}
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000B2130 File Offset: 0x000B0330
		private static void smethod_0(ScpiAfr scpiAfr_0)
		{
			short num = (short)1398407208;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_58E;
				case 1:
					if (!File.Exists(scpiAfr_0.FileShortA1))
					{
						num = (short)477626384;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B1;
				case 2:
					goto IL_599;
				case 3:
					goto IL_5A4;
				case 4:
					num = (short)1405550633;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_5AF;
				case 6:
					goto IL_5BA;
				case 7:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.File2nd2XThru))
					{
						num = (short)274071561;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2077622296;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.FileOpenA1))
					{
						num = (short)1948844035;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)421330978;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_5C5;
				case 10:
					goto IL_5D0;
				case 11:
					if (scpiAfr_0.UseShortB1)
					{
						num = (short)320667676;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 12:
					goto IL_252;
				case 13:
					goto IL_5DB;
				case 14:
					goto IL_5E6;
				case 15:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.FileOpenB1))
					{
						num = (short)2023358482;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)100335637;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_5F1;
				case 17:
					num = (short)1317404687;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					goto IL_5FC;
				case 19:
					if (!File.Exists(scpiAfr_0.FileShortB1))
					{
						num = (short)586088461;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 20:
					goto IL_607;
				case 21:
					if (!File.Exists(scpiAfr_0.FileOpenB1))
					{
						num = (short)1660289038;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E5;
				case 22:
					goto IL_612;
				case 23:
					num = (short)1872232487;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
					if (!File.Exists(scpiAfr_0.File2nd2XThru))
					{
						num = (short)1681784842;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_317;
				case 25:
					num = (short)1610940423;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
					if (scpiAfr_0.Use2nd2XThru)
					{
						num = (short)1598357529;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_317;
				case 27:
					if (!File.Exists(scpiAfr_0.File2XThru))
					{
						num = (short)1674838038;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D;
				case 28:
					num = (short)1188626468;
					num2 = (int)((IntPtr)num);
					continue;
				case 29:
					if (scpiAfr_0.UseFixturedDut)
					{
						num = (short)477560855;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_144;
				case 30:
				{
					num = (short)2023483302;
					short num3 = num;
					num = (short)1917708198;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_252;
					}
					goto Block_10;
				}
				case 31:
					if (scpiAfr_0.UseOpenA1)
					{
						num = (short)1049165862;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17D;
				case 32:
					if (scpiAfr_0.UseOpenB1)
					{
						num = (short)1748500497;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E5;
				case 33:
					if (scpiAfr_0.UseShortA1)
					{
						num = (short)309067780;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1B1;
				case 34:
					if (!File.Exists(scpiAfr_0.FileOpenA1))
					{
						num = (short)132120606;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17D;
				case 35:
					if (!File.Exists(scpiAfr_0.FileFixturedDut))
					{
						num = (short)649003028;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_144;
				case 36:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.FileShortB1))
					{
						num = (short)252641285;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)736493587;
					num2 = (int)((IntPtr)num);
					continue;
				case 37:
					num = (short)1879834636;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					num = (short)1306132488;
					num2 = (int)((IntPtr)num);
					continue;
				case 39:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.FileFixturedDut))
					{
						num = (short)223870982;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1779630115;
					num2 = (int)((IntPtr)num);
					continue;
				case 41:
					if (string.IsNullOrWhiteSpace(scpiAfr_0.FileShortA1))
					{
						num = (short)937558018;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)681574401;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (scpiAfr_0.Use2XThru)
				{
					num = (short)2119499813;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_6D:
				num = (short)773783578;
				num2 = (int)((IntPtr)num);
				continue;
				IL_144:
				num = (short)960823327;
				num2 = (int)((IntPtr)num);
				continue;
				IL_17D:
				num = (short)901054496;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1B1:
				num = (short)703660043;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1E5:
				num = (short)85917729;
				num2 = (int)((IntPtr)num);
				continue;
				IL_252:
				num = (short)872939521;
				if (num == 0)
				{
				}
				if (string.IsNullOrWhiteSpace(scpiAfr_0.File2XThru))
				{
					num = (short)1990918144;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)471138331;
				num2 = (int)((IntPtr)num);
				continue;
				IL_317:
				num = (short)2044985344;
				num = (short)1734279197;
				num2 = (int)((IntPtr)num);
			}
			Block_10:
			goto IL_61D;
			IL_58E:
			throw new Exception("The THRU standard file has not been specified.");
			IL_599:
			throw new Exception("The ASHort standard file has not been specified.");
			IL_5A4:
			throw new Exception("The AOPen standard file has not been specified.");
			IL_5AF:
			throw new Exception("The BSHort standard file has not been specified.");
			IL_5BA:
			throw new Exception("The Fixture DUT standard file has not been specified.");
			IL_5C5:
			throw new Exception("The second THRU standard file has not been specified.");
			IL_5D0:
			throw new Exception("The second THRU standard file does not exist.");
			IL_5DB:
			throw new Exception("The BSHort standard file does not exist.");
			IL_5E6:
			throw new Exception("The BOPen standard file does not exist.");
			IL_5F1:
			throw new Exception("The ASHort standard file does not exist.");
			IL_5FC:
			throw new Exception("The BOPen standard file has not been specified.");
			IL_607:
			throw new Exception("The Fixture DUT standard file does not exist.");
			IL_612:
			throw new Exception("The THRU standard file does not exist.");
			IL_61D:
			num = (short)9240576;
			if (num == 0)
			{
			}
			throw new Exception("The AOPen standard file does not exist.");
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000B2778 File Offset: 0x000B0978
		public static void CheckOption()
		{
			short num = (short)209780742;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_162:
				num = (short)332267521;
				if (num != 0)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (ScpiAfr.CallbackVNAOPT != null)
					{
						num = (short)1135411204;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17C;
				case 2:
					num = (short)829816835;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (ScpiAfr.CallbackPLTSOPT() == "5AC7A044-42BF-4BFA-9988-4B35A30D58EF")
					{
						num = (short)536150016;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_151;
				case 4:
					num = (short)814678021;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (ScpiAfr.CallbackVNAOPT() == "2CB74BC8-081C-4F0B-8D16-C5485CCD0FFD")
					{
						num = (short)127729671;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_17C;
				case 7:
					return;
				}
				while (ScpiAfr.CallbackPLTSOPT != null)
				{
					num = (short)734228036;
					short num3 = num;
					num = (short)2005298756;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						break;
					default:
						num = (short)1252065280;
						break;
					}
					num = (short)598802432;
					if (num == 0)
					{
					}
					num = (short)200802306;
					num2 = (int)((IntPtr)num);
					goto IL_162;
				}
				IL_151:
				num = (short)434896897;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_17C:
			throw new Exception("No AFR license");
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000B290C File Offset: 0x000B0B0C
		private ImpedanceProfile method_14(ImpedanceProfile[] impedanceProfile_0, int int_5)
		{
			ImpedanceProfile impedanceProfile;
			for (;;)
			{
				impedanceProfile = null;
				short num = (short)1311244317;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (impedanceProfile_0[0].SignalMode == PortsOutputInputSignalModes.DD)
						{
							num = (short)281608204;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B6;
					case 1:
						if (impedanceProfile_0.Length == 1)
						{
							num = (short)1676017677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 2:
						if (impedanceProfile_0[0].SignalMode == PortsOutputInputSignalModes.CC)
						{
							num = (short)1582825483;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_284;
					case 3:
						num = (short)321060891;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (impedanceProfile_0.Length == 2)
						{
							num = (short)575340559;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 5:
						goto IL_2B6;
					case 6:
					case 14:
					case 17:
					case 21:
						goto IL_D0;
					case 7:
						impedanceProfile = impedanceProfile_0[0];
						num = (short)1421017109;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (impedanceProfile_0.Length == 2)
						{
							num = (short)2113929236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_284;
					case 9:
						if (impedanceProfile_0.Length == 2)
						{
							num = (short)1202520094;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2B6;
					case 10:
						goto IL_284;
					case 11:
						impedanceProfile = impedanceProfile_0[0];
						num = (short)72351754;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						impedanceProfile = impedanceProfile_0[0];
						num = (short)1551826949;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_172;
					case 15:
						num = (short)604438550;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						num = (short)826277889;
						if (num == 0)
						{
						}
						if (impedanceProfile_0[0].SignalMode == PortsOutputInputSignalModes.SS)
						{
							num = (short)365428743;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 18:
						return impedanceProfile;
					case 19:
						if (impedanceProfile != null)
						{
							num = (short)1212088348;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return impedanceProfile;
					case 20:
						num = (short)562626562;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (impedanceProfile_0[1].SignalMode == PortsOutputInputSignalModes.DD)
						{
							num = (short)1845297177;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 23:
						if (impedanceProfile_0.Length == 2)
						{
							num = (short)889782275;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 24:
					{
						num = (short)532830120;
						short num3 = num;
						num = (short)1405638568;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_172;
						default:
							num = (short)1787428864;
							if (num == 0)
							{
							}
							impedanceProfile = impedanceProfile_0[1];
							num = (short)1291714577;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 25:
						impedanceProfile = impedanceProfile_0[1];
						num = (short)281018374;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						num = (short)1243807758;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (impedanceProfile_0[1].SignalMode == PortsOutputInputSignalModes.CC)
						{
							num = (short)1134231576;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					case 28:
						impedanceProfile.IsOneWayData = true;
						num = (short)593952786;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						switch (int_5)
						{
						case 0:
						case 1:
							num = (short)2070609921;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						case 3:
							num = (short)362217481;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						case 5:
							num = (short)1192427528;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)2077949978;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 30:
						num = (short)1503330304;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_D0:
					num = (short)598933523;
					num2 = (int)((IntPtr)num);
					continue;
					IL_172:
					num = (short)1994915840;
					num = (short)1307508752;
					num2 = (int)((IntPtr)num);
					continue;
					IL_284:
					num = (short)253689879;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B6:
					num = (short)1027342340;
					num2 = (int)((IntPtr)num);
				}
			}
			return impedanceProfile;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000B2D44 File Offset: 0x000B0F44
		private void method_15(double[] double_8, double[] double_9, ref float[] float_0)
		{
			for (;;)
			{
				int num = double_8.Length;
				float_0 = new float[double_8.Length * 2];
				int num2 = 0;
				int num3 = 0;
				short num4 = (short)131639692;
				short num5 = num4;
				num4 = (short)1924966796;
				switch ((num5 == num4) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_8F;
				default:
					goto IL_8F;
				}
				int num6;
				for (;;)
				{
					IL_77:
					switch (num6)
					{
					case 0:
					case 2:
						num4 = (short)1016659971;
						num6 = (int)((IntPtr)num4);
						continue;
					case 1:
						return;
					case 3:
						num4 = (short)1616707584;
						num4 = (short)1104347137;
						if (num4 == 0)
						{
						}
						if (num3 >= num)
						{
							num4 = (short)1431240705;
							num6 = (int)((IntPtr)num4);
							continue;
						}
						float_0[num2] = (float)double_8[num3];
						num2++;
						float_0[num2] = (float)double_9[num3];
						num2++;
						num3++;
						num4 = (short)533987328;
						num6 = (int)((IntPtr)num4);
						continue;
					}
					break;
				}
				continue;
				IL_8F:
				num4 = (short)698023936;
				if (num4 == 0)
				{
				}
				num4 = (short)622985218;
				num6 = (int)((IntPtr)num4);
				goto IL_77;
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000B2E4C File Offset: 0x000B104C
		private double method_16(double[] double_8, double[] double_9, double double_10)
		{
			short num = (short)1091960832;
			switch (num)
			{
			}
			int num2;
			double num5;
			double num6;
			double num7;
			double num8;
			int num9;
			for (;;)
			{
				num2 = double_8.Length;
				num = (short)1974009873;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (double_8[num4] < double_10)
						{
							num = (short)2008416258;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					case 1:
						goto IL_253;
					case 2:
						num = (short)932708370;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1726283777;
						if (num == 0)
						{
							goto IL_253;
						}
						goto IL_253;
					case 4:
						num5 = double_8[num4];
						num6 = double_9[num4];
						num7 = double_8[num4 + 1];
						num8 = double_9[num4 + 1];
						num = (short)2069561360;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					case 8:
						goto IL_83;
					case 6:
						if (num4 >= num2 - 1)
						{
							num = (short)1490616331;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1042219008;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
						if (num9 >= num2 - 1)
						{
							num = (short)624689162;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1059127310;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_302;
					case 10:
						num5 = 1.0;
						num6 = 1.0;
						num7 = -1.0;
						num8 = -1.0;
						num4 = 0;
						num = (short)164495368;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					case 16:
						goto IL_311;
					case 12:
						goto IL_306;
					case 13:
						if (double_10 >= double_8[num2 - 1])
						{
							num = (short)2119630860;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1570308096;
						num9 = 0;
						num = (short)893124611;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						if (double_8[num9] == double_10)
						{
							num = (short)1976369167;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num9++;
						num = (short)1961164801;
						num3 = (int)((IntPtr)num);
						continue;
					case 15:
						goto IL_30C;
					case 17:
						if (double_10 <= double_8[0])
						{
							num = (short)1776615433;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)755499021;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						if (double_8[num4 + 1] <= double_10)
						{
							goto IL_9A;
						}
						num = (short)159730067;
						short num10 = num;
						num = (short)823675283;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_83;
						default:
							num = (short)1765605376;
							if (num == 0)
							{
							}
							num = (short)98697220;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_83:
					num = (short)983760902;
					num3 = (int)((IntPtr)num);
					continue;
					IL_9A:
					num4++;
					num = (short)698875909;
					num3 = (int)((IntPtr)num);
					continue;
					IL_253:
					num = (short)282066951;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_302:
			return double_9[0];
			IL_306:
			return double_9[num2 - 1];
			IL_30C:
			return double_9[num9];
			IL_311:
			return num6 + (double_10 - num5) * (num8 - num6) / (num7 - num5);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000B3178 File Offset: 0x000B1378
		private FixtureNames method_17(int int_5)
		{
			FixtureNames result;
			for (;;)
			{
				short num = (short)628556467;
				short num2 = num;
				num = (short)548799155;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_B0:
					result = FixtureNames.FixtureB;
					num = (short)232783876;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_C5;
				default:
					goto IL_C5;
				}
				for (;;)
				{
					IL_83:
					num = (short)588120064;
					switch (num3)
					{
					case 0:
						num = (short)1816657926;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)486146050;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						if (int_5 != 3)
						{
							num = (short)463798272;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 3:
						goto IL_B0;
					case 4:
						return result;
					case 5:
						if (int_5 != 1)
						{
							num = (short)189005825;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B0;
					case 6:
						num = (short)137756673;
						if (num == 0)
						{
						}
						if (int_5 == 5)
						{
							num = (short)2094858243;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					break;
				}
				continue;
				IL_C5:
				num = (short)1566638080;
				if (num == 0)
				{
				}
				result = FixtureNames.FixtureA;
				num = (short)1534853125;
				num3 = (int)((IntPtr)num);
				goto IL_83;
			}
			return result;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000B32A4 File Offset: 0x000B14A4
		private string method_18(int int_5)
		{
			short num = (short)1481179146;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (int_5 == 5)
					{
						num = (short)2105344005;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_199;
				case 1:
					goto IL_1A1;
				case 2:
				{
					num = (short)1137045132;
					short num3 = num;
					num = (short)1211231884;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A0;
					}
					goto Block_6;
				}
				case 3:
					if (int_5 == 4)
					{
						num = (short)1593376774;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)734068736;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (int_5 == 1)
					{
						num = (short)921370624;
						num = (short)251265026;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1780547591;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_1BE;
				case 6:
					goto IL_1C4;
				case 7:
					if (int_5 == 2)
					{
						num = (short)886177800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A0;
				case 8:
					goto IL_1CA;
				case 9:
					if (int_5 == 3)
					{
						num = (short)1032912907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1417871363;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_1D0;
				}
				if (int_5 == 0)
				{
					num = (short)1596719105;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)113180673;
				if (num == 0)
				{
				}
				num = (short)952172548;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A0:
				num = (short)1266024457;
				num2 = (int)((IntPtr)num);
			}
			Block_6:
			goto IL_1A7;
			IL_199:
			return int_5.ToString();
			IL_1A1:
			return "ASENded";
			IL_1A7:
			num = (short)1204224000;
			if (num == 0)
			{
			}
			return "BSENded";
			IL_1BE:
			return "BCOMm";
			IL_1C4:
			return "ACOMm";
			IL_1CA:
			return "ADIFf";
			IL_1D0:
			return "BDIFf";
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000B3488 File Offset: 0x000B1688
		private void method_19(int int_5, int int_6, ref ImpedanceProfile impedanceProfile_0)
		{
			short num = (short)1725890571;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				ImpedanceProfile[] array;
				FixtureNames fixName;
				switch (num2)
				{
				case 0:
					break;
				case 1:
					num = (short)1773142028;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_220;
				case 3:
					if (array == null)
					{
						num = (short)1997996034;
						num2 = (int)((IntPtr)num);
						continue;
					}
					impedanceProfile_0 = this.method_14(array, int_6);
					num = (short)594280458;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				case 7:
					num = (short)1902706691;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)471334913;
					if (num == 0)
					{
					}
					array = this.AutoFixtureRemoval_0.Worker.Get_ImpedanceProfile_MeasuredFixtureDut(fixName);
					num = (short)653721607;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_80;
				case 8:
					if (int_5 == 2)
					{
						num = (short)1901461509;
						num2 = (int)((IntPtr)num);
						continue;
					}
					array = this.AutoFixtureRemoval_0.Worker.Get_ImpedanceProfile_MeasuredStd(fixName);
					num = (short)1001193476;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_209;
				case 10:
				{
					if (impedanceProfile_0 != null)
					{
						return;
					}
					num = (short)1120609899;
					short num3 = num;
					num = (short)952378987;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_220;
					default:
						num = (short)520093696;
						if (num == 0)
						{
						}
						num = (short)1626996745;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 11:
					goto IL_59;
				case 12:
					if (this.AutoFixtureRemoval_0.Worker == null)
					{
						num = (short)589430790;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_59;
				}
				fixName = this.method_17(int_6);
				array = null;
				num = (short)1125515272;
				num2 = (int)((IntPtr)num);
				continue;
				IL_59:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)1335885824;
					num = (short)49020929;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_80:
				this.Characterize();
				num = (short)360513536;
				num2 = (int)((IntPtr)num);
			}
			IL_209:
			throw new Exception(string.Format("Cannot get impedance profile with arg '{0}'.", this.method_18(int_6)));
			IL_220:
			throw new Exception("Cannot get any impedance profiles.");
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000B36C0 File Offset: 0x000B18C0
		private void method_20(int int_5, ref ImpedanceProfile impedanceProfile_0)
		{
			short num = (short)157941767;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				ImpedanceProfile[] array;
				switch (num2)
				{
				case 0:
					goto IL_D2;
				case 1:
					num = (short)1661337603;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)835649537;
					if (num == 0)
					{
					}
					num = (short)334635463;
					short num3 = num;
					num = (short)1736319431;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_19;
					}
					goto Block_4;
				}
				case 3:
					if (this.AutoFixtureRemoval_0.Worker == null)
					{
						num = (short)691208192;
						num = (short)1059979268;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D2;
				case 4:
					goto IL_6D;
				case 5:
					goto IL_1A0;
				case 6:
					if (impedanceProfile_0 == null)
					{
						num = (short)45744133;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 7:
					goto IL_4F;
				case 8:
					if (array != null)
					{
						impedanceProfile_0 = this.method_14(array, int_5);
						num = (short)1553465350;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_4F;
				}
				IL_19:
				num = (short)241762306;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4F:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)1868496897;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_6D:
				this.Characterize();
				num = (short)314507264;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D2:
				FixtureNames fixName = this.method_17(int_5);
				array = this.AutoFixtureRemoval_0.Worker.Get_ImpedanceProfile_ExtractedFixture(fixName, false);
				num = (short)944111624;
				num2 = (int)((IntPtr)num);
			}
			Block_4:
			num = (short)1822687232;
			if (num == 0)
			{
			}
			throw new Exception("Cannot get any fixture preview impedance profiles.");
			IL_1A0:
			throw new Exception(string.Format("Cannot get fixture preview impedance profile with arg '{0}'.", this.method_18(int_5)));
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000B3884 File Offset: 0x000B1A84
		public double AFR_FIXTure_PREView_LENGth_q(int stan)
		{
			short num = (short)596181001;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_E4;
				case 1:
					num = (short)2015821825;
					if (num != 0)
					{
						goto IL_6D;
					}
					goto IL_6D;
				case 2:
					num = (short)29097994;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (stan == 1)
					{
						num = (short)768802824;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1836056576;
					num = (short)904069120;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_1A7;
				case 5:
					goto IL_1B3;
				case 6:
				{
					if (stan != 0)
					{
						num = (short)2105212931;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1757074665;
					short num3 = num;
					num = (short)1378866409;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_E4;
					default:
						num = (short)1847001088;
						if (num == 0)
						{
						}
						num = (short)2112356356;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 7:
					break;
				case 8:
					goto IL_1D5;
				case 9:
					goto IL_4F;
				case 10:
					if (this.AutoFixtureRemoval_0.Worker == null)
					{
						num = (short)1920139265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_4F;
				}
				num = (short)1921974278;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4F:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)1250820098;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_6D:
				this.Characterize();
				num = (short)1130889223;
				num2 = (int)((IntPtr)num);
				continue;
				IL_E4:
				if (stan != 2)
				{
					goto IL_1BF;
				}
				num = (short)177340421;
				num2 = (int)((IntPtr)num);
			}
			IL_1A7:
			return this.AutoFixtureRemoval_0.EditedFixtureALength;
			IL_1B3:
			return this.AutoFixtureRemoval_0.CalculatedThruLengthBetweenLeftRightFixtures;
			IL_1BF:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_1D5:
			return this.AutoFixtureRemoval_0.EditedFixtureBLength;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000B3A74 File Offset: 0x000B1C74
		public double AFR_FIXTure_PREView_Impedance_q(int stan)
		{
			short num = (short)406978561;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_121;
				case 1:
					goto IL_F5;
				case 2:
					num = (short)424017926;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)541196288;
					break;
				case 4:
					goto IL_164;
				case 5:
					if (stan == 0)
					{
						num = (short)1078722564;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)999948296;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					num = (short)1418108437;
					short num3 = num;
					num = (short)69312021;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_164;
					default:
						num = (short)1430847488;
						if (num == 0)
						{
						}
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)1409089536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 7:
					goto IL_186;
				case 8:
					if (stan == 1)
					{
						num = (short)1266483207;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_170;
				default:
					goto IL_F5;
				}
				num = (short)1959329797;
				num2 = (int)((IntPtr)num);
				continue;
				IL_F5:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)247267329;
					if (num == 0)
					{
					}
					num = (short)1585971202;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_121:
				this.Characterize();
				num = (short)1035796483;
				num2 = (int)((IntPtr)num);
			}
			IL_164:
			return this.AutoFixtureRemoval_0.ZfixA;
			IL_170:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_186:
			return this.AutoFixtureRemoval_0.ZfixB;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000B3C14 File Offset: 0x000B1E14
		public void AFR_STANdard_DATA_IMPedance_q(int stan, int name, ref float[] xyPairs)
		{
			short num = (short)990183424;
			num = (short)149298922;
			short num2 = num;
			num = (short)1982996202;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1490681856;
				if (num == 0)
				{
				}
				num = (short)149815297;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile = null;
				this.method_19(stan, name, ref impedanceProfile);
				this.method_15(impedanceProfile.XData, impedanceProfile.YData, ref xyPairs);
				return;
			}
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000B3C9C File Offset: 0x000B1E9C
		public void AFR_FIXTure_PREView_DATA_IMPedance_q(int name, ref float[] xyPairs)
		{
			short num = (short)1750794240;
			num = (short)1149394007;
			short num2 = num;
			num = (short)266558551;
			switch (num2 == num)
			{
			default:
			{
				num = (short)726335489;
				if (num == 0)
				{
				}
				num = (short)1279655936;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile = null;
				this.method_20(name, ref impedanceProfile);
				this.method_15(impedanceProfile.XData, impedanceProfile.YData, ref xyPairs);
				return;
			}
			}
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000B3D24 File Offset: 0x000B1F24
		public double AFR_STANdard_DATA_IMPedance_MARKer_Y_q(int stan, int name, double double_8)
		{
			short num = (short)1390936064;
			num = (short)1988879904;
			short num2 = num;
			num = (short)1231283744;
			switch (num2 == num)
			{
			default:
			{
				num = (short)431816705;
				if (num == 0)
				{
				}
				num = (short)866516992;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile = null;
				this.method_19(stan, name, ref impedanceProfile);
				return this.method_16(impedanceProfile.XData, impedanceProfile.YData, double_8);
			}
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000B3DAC File Offset: 0x000B1FAC
		public double AFR_FIXTure_PREView_DATA_IMPedance_MARKer_Y_q(int name, double double_8)
		{
			short num = (short)1918959616;
			num = (short)2008807250;
			short num2 = num;
			num = (short)1328084818;
			switch (num2 == num)
			{
			default:
			{
				num = (short)85655553;
				if (num == 0)
				{
				}
				num = (short)1400832000;
				if (num == 0)
				{
				}
				ImpedanceProfile impedanceProfile = null;
				this.method_20(name, ref impedanceProfile);
				return this.method_16(impedanceProfile.XData, impedanceProfile.YData, double_8);
			}
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000B3E34 File Offset: 0x000B2034
		public double AFR_STANdard_EDIT_GATE_q(int stan)
		{
			FixtureNames fixtureNames;
			CharacterizeUsingThruArgs characterizeUsingThruArgs;
			for (;;)
			{
				fixtureNames = FixtureNames.FixtureA;
				short num = (short)1442054147;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						fixtureNames = FixtureNames.FixtureB;
						num = (short)155648002;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)1291976718;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_16A;
					case 3:
						if (stan == 0)
						{
							num = (short)1022230528;
							num = (short)863633415;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1043922953;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)1586798258;
						short num3 = num;
						num = (short)2005507762;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_CA;
						default:
							num = (short)810090496;
							if (num == 0)
							{
								goto IL_16A;
							}
							goto IL_16A;
						}
						break;
					}
					case 5:
						num = (short)1507917825;
						if (num != 0)
						{
							goto IL_29;
						}
						goto IL_29;
					case 6:
						goto IL_CA;
					case 7:
						fixtureNames = FixtureNames.FixtureA;
						num = (short)1109917700;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_22C;
					case 9:
						if (stan == 1)
						{
							num = (short)2146631680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_248;
					case 10:
						if (fixtureNames != FixtureNames.FixtureA)
						{
							num = (short)1348534283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_25E;
					case 11:
						goto IL_265;
					case 12:
						if (this.AutoFixtureRemoval_0 != null)
						{
							num = (short)1187643393;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3F;
					case 13:
						goto IL_3F;
					case 14:
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)443088909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					}
					break;
					IL_29:
					num = (short)330301446;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3F:
					this.Characterize();
					num = (short)579076101;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CA:
					if (this.AutoFixtureRemoval_0.IsOnePortCharacterization)
					{
						num = (short)1965293576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					characterizeUsingThruArgs = this.AutoFixtureRemoval_0.method_16();
					num = (short)1839661066;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16A:
					num = (short)597491724;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_22C:
			return this.AutoFixtureRemoval_0.method_15(fixtureNames).GateS11Stop / 2.0;
			IL_248:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_25E:
			return characterizeUsingThruArgs.FixAGate;
			IL_265:
			return characterizeUsingThruArgs.FixBGate;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x000B40AC File Offset: 0x000B22AC
		public double AFR_STANdard_EDIT_FLENgth_q(int stan)
		{
			short num = (short)1369178113;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_10D;
				case 1:
					goto IL_F2;
				case 2:
					num = (short)492437510;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)1074659328;
					break;
				case 4:
					goto IL_150;
				case 5:
					if (stan == 0)
					{
						num = (short)85524484;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1174536200;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					num = (short)1167439134;
					short num3 = num;
					num = (short)1855239454;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_150;
					default:
						num = (short)447021056;
						if (num == 0)
						{
						}
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)1377304576;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 7:
					goto IL_15C;
				case 8:
					if (stan == 1)
					{
						num = (short)221577223;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16F;
				default:
					goto IL_F2;
				}
				num = (short)387383301;
				num2 = (int)((IntPtr)num);
				continue;
				IL_F2:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)831586306;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_10D:
				this.Characterize();
				num = (short)1968177155;
				num2 = (int)((IntPtr)num);
			}
			IL_150:
			return this.AutoFixtureRemoval_0.EditedFixtureALength;
			IL_15C:
			num = (short)492568577;
			if (num != 0)
			{
			}
			return this.AutoFixtureRemoval_0.EditedFixtureBLength;
			IL_16F:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000B424C File Offset: 0x000B244C
		public void AFR_STANdard_CALCulate_FLENgth(int stan, double double_8)
		{
			short num = (short)986251265;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_11E;
				case 1:
					goto IL_103;
				case 2:
					num = (short)1761804294;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)507248640;
					break;
				case 4:
					goto IL_161;
				case 5:
					if (stan == 0)
					{
						num = (short)1602224132;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)788922376;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					num = (short)933782267;
					short num3 = num;
					num = (short)1883071227;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_161;
					default:
						num = (short)1786707968;
						if (num == 0)
						{
						}
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)498532352;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 7:
					goto IL_1DD;
				case 8:
					num = (short)402128897;
					if (num == 0)
					{
					}
					if (stan == 1)
					{
						num = (short)1189937159;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1C7;
				default:
					goto IL_103;
				}
				num = (short)233242629;
				num2 = (int)((IntPtr)num);
				continue;
				IL_103:
				if (this.AutoFixtureRemoval_0 != null)
				{
					num = (short)1639514114;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_11E:
				this.Characterize();
				num = (short)907935747;
				num2 = (int)((IntPtr)num);
			}
			IL_161:
			this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength = double_8;
			this.AutoFixtureRemoval_0.CalculatedFixtureALengthChanged(FixtureNames.FixtureA);
			this.FixtureALength = new double?(this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength);
			this.FixtureBLength = new double?(this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength);
			return;
			IL_1C7:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_1DD:
			this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength = double_8;
			this.AutoFixtureRemoval_0.CalculatedFixtureBLengthChanged(FixtureNames.FixtureB);
			this.FixtureALength = new double?(this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength);
			this.FixtureBLength = new double?(this.AutoFixtureRemoval_0.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000B449C File Offset: 0x000B269C
		private void method_21(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			short num = (short)1070202880;
			num = (short)1646209707;
			short num2 = num;
			num = (short)183446187;
			switch (num2 == num)
			{
			default:
				num = (short)1341325313;
				if (num == 0)
				{
				}
				num = (short)1962934272;
				if (num == 0)
				{
				}
				autoFixtureRemoval_1.UseStd2XThru = this.Use2XThru;
				autoFixtureRemoval_1.UseStdSecond2XThru = this.Use2nd2XThru;
				autoFixtureRemoval_1.UseStdOpenFixtureA = this.UseOpenA1;
				autoFixtureRemoval_1.UseStdOpenFixtureB = this.UseOpenB1;
				autoFixtureRemoval_1.UseStdShortFixtureA = this.UseShortA1;
				autoFixtureRemoval_1.UseStdShortFixtureB = this.UseShortB1;
				return;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000B4550 File Offset: 0x000B2750
		public void MeasureAfrStandard(FixtureNames fixtName, StandardTypes afrStandard, params int[] pnaTestPorts)
		{
			short num = (short)32768000;
			switch (num)
			{
			default:
			{
				num = (short)920256530;
				int num2 = (int)((IntPtr)num);
				string text;
				AFRWorker worker;
				string localAppDataFolder;
				string str;
				string text2;
				PnaSession thePna;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1903820803;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_6EC;
					case 2:
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)820052007;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_53C;
					case 3:
						if (this.AutoFixtureRemoval_0.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)565641232;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text = "_stdSecondThru";
						num = (short)485490712;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						text2 = worker.SaveMeasuredStandards_Reflect(localAppDataFolder, str + "_stdFixturedDut_Reflect", worker.StdFixturedDut);
						num = (short)989659163;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					case 24:
						goto IL_726;
					case 6:
					case 27:
					case 35:
						this.FileFixturedDut = text2;
						num = (short)137822250;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)437125145;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_53C;
					case 9:
					case 13:
						goto IL_6FE;
					case 10:
						this.AutoFixtureRemoval_0 = new AutoFixtureRemoval();
						num = (short)2095317012;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_6F5;
					case 12:
						if (afrStandard == StandardTypes.Std2xThru)
						{
							num = (short)2125070368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)645791744;
						num = (short)1011220521;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (fixtName == FixtureNames.FixtureB)
						{
							num = (short)1760624666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 15:
						if (this.AutoFixtureRemoval_0.IsMultiFixturesCharacterization)
						{
							num = (short)1176502308;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)5898277;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						text = "_stdSecond2XThru";
						num = (short)230490117;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						worker.MeasureStdFixturedDut(thePna, pnaTestPorts);
						num = (short)295567375;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						goto IL_42C;
					case 19:
						num = (short)212926494;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						goto IL_3BA;
					case 21:
					{
						num = (short)958058010;
						short num3 = num;
						num = (short)1898892826;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_32F;
						default:
							num = (short)202244096;
							if (num == 0)
							{
							}
							num = (short)1814560808;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 22:
						goto IL_32F;
					case 23:
						if (afrStandard == StandardTypes.StdFixturedDut)
						{
							num = (short)1630404625;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 25:
						if (afrStandard == StandardTypes.StdShort)
						{
							num = (short)1688731677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1016791052;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						goto IL_74E;
					case 28:
						if (this.AutoFixtureRemoval_0.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)27197483;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text = "_stdThru";
						num = (short)985858057;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						break;
					case 30:
						if (fixtName == FixtureNames.FixtureA)
						{
							num = (short)815333377;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1120469006;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						if (afrStandard != StandardTypes.StdOpen)
						{
							num = (short)995295239;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 32:
						num = (short)532414492;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						if (afrStandard == StandardTypes.StdShort)
						{
							num = (short)826605589;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 34:
						goto IL_757;
					case 36:
						text2 = worker.SaveMeasurementStandards_ThruCollection(localAppDataFolder, str + "_stdFixturedDUT", worker.StdFixturedDut);
						num = (short)1665728518;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						if (this.AutoFixtureRemoval_0.IsOnlyOneFixture)
						{
							num = (short)151519236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text2 = worker.SaveMeasuredStandards_Thru(localAppDataFolder, str + "_stdFixturedDUT", worker.StdFixturedDut);
						num = (short)2029649955;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						if (fixtName == FixtureNames.FixtureB)
						{
							num = (short)1537605633;
							if (num == 0)
							{
							}
							num = (short)2114912290;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 39:
						this.AutoFixtureRemoval_0.CreateWorker();
						num = (short)1362755592;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						if (fixtName == FixtureNames.FixtureA)
						{
							num = (short)1037631499;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2131361830;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						if (afrStandard == StandardTypes.Std2nd2xThru)
						{
							num = (short)1877934080;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2073165847;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						return;
					case 43:
						text = "_std2XThru";
						num = (short)69926925;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_42C;
					}
					worker.MeasureStd(fixtName, afrStandard, thePna, pnaTestPorts);
					text = string.Format("_std{0}{1}", fixtName.GetFixtureNumberString(), afrStandard.ToDisplayName(false));
					bool success = new Regex("^_std(A|B)\\d{0,2}(Open|Short)$", RegexOptions.IgnoreCase).Match(text).Success;
					FixtureStandard fixtureStandard_ = worker.StdCollection.Find(fixtName, afrStandard);
					text2 = worker.SaveMeasuredStandards_Reflect(localAppDataFolder, str + text, fixtureStandard_);
					num = (short)2030370838;
					num2 = (int)((IntPtr)num);
					continue;
					IL_32F:
					if (afrStandard == StandardTypes.StdOpen)
					{
						num = (short)627769363;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1861156897;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3BA:
					this.AutoFixtureRemoval_0.VisaAddress = this.VisaAddress;
					this.AutoFixtureRemoval_0.ConnectPNA("");
					this.AutoFixtureRemoval_0.PNAConnected();
					thePna = this.AutoFixtureRemoval_0.thePna;
					this.method_21(this.AutoFixtureRemoval_0);
					num = (short)1046282242;
					num2 = (int)((IntPtr)num);
					continue;
					IL_42C:
					if (this.AutoFixtureRemoval_0 == null)
					{
						num = (short)1291780106;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3BA;
					IL_53C:
					worker = this.AutoFixtureRemoval_0.Worker;
					str = "AfrMeasureScpi";
					text = string.Empty;
					text2 = string.Empty;
					localAppDataFolder = AutoFixtureRemoval.LocalAppDataFolder;
					num = (short)434176031;
					num2 = (int)((IntPtr)num);
				}
				IL_6EC:
				this.FileOpenA1 = text2;
				return;
				IL_6F5:
				this.FileShortA1 = text2;
				return;
				IL_6FE:
				worker.MeasureStd2XThru(thePna, pnaTestPorts);
				text2 = worker.SaveMeasuredStandards_Thru(localAppDataFolder, str + text, worker.Std2XThru);
				this.File2XThru = text2;
				return;
				IL_726:
				worker.MeasureStdSecond2XThru(thePna, pnaTestPorts);
				text2 = worker.SaveMeasuredStandards_Thru(localAppDataFolder, str + text, worker.StdSecond2XThru);
				this.File2nd2XThru = text2;
				return;
				IL_74E:
				this.FileOpenB1 = text2;
				return;
				IL_757:
				this.FileShortB1 = text2;
				return;
			}
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x000B4CC0 File Offset: 0x000B2EC0
		public void AFR_STANdard_MEASure(StandardNames stdName, int int_5, int int_6, int int_7, int int_8)
		{
			short num = (short)30998528;
			switch (num)
			{
			}
			FixtureNames fixtName;
			StandardTypes afrStandard;
			for (;;)
			{
				fixtName = FixtureNames.FixtureA;
				afrStandard = StandardTypes.Std2xThru;
				num = (short)1371340821;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1049165826;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_51C;
					case 2:
						if (this.FixtureCount == 1)
						{
							num = (short)948305958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4CD;
					case 3:
					case 4:
					case 19:
					case 30:
					case 33:
					case 34:
					case 40:
						goto IL_83;
					case 5:
						if (stdName == StandardNames.StdOpenB1)
						{
							num = (short)168886287;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)120586277;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (stdName != StandardNames.Std2XThru)
						{
							num = (short)1220804630;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_51C;
					case 7:
						if (stdName == StandardNames.StdOpenA1)
						{
							num = (short)1319764014;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1520238597;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						num = (short)1167283178;
						short num3 = num;
						num = (short)457135082;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2BD;
						default:
							num = (short)830996480;
							if (num == 0)
							{
							}
							num = (short)1089667090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
						if (this.FixtureInputs == SignalingModes.SingleEnded)
						{
							num = (short)540934156;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1716256796;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (stdName == StandardNames.StdFixturedDut)
						{
							num = (short)1222377472;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_54B;
					case 11:
						if (int_8 == 0)
						{
							num = (short)1448607760;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_57A;
					case 12:
						num = (short)1884487686;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_2BD;
					case 14:
						if (stdName == StandardNames.StdFixturedDut)
						{
							num = (short)1332084744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5CB;
					case 15:
						afrStandard = StandardTypes.StdOpen;
						fixtName = FixtureNames.FixtureB;
						num = (short)1952317474;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_5EA;
					case 17:
						num = (short)1351352329;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (this.FixtureCount == 1)
						{
							num = (short)148242471;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62A;
					case 20:
						if (stdName == StandardNames.Std2nd2XThru)
						{
							num = (short)403505187;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)435814410;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (stdName == StandardNames.Std2XThru)
						{
							num = (short)1181024269;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1784938539;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						num = (short)1215234073;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (stdName == StandardNames.StdShortB1)
						{
							num = (short)592183337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83;
					case 24:
						if (int_5 == 0)
						{
							num = (short)1221394449;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)930480155;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						if (stdName == StandardNames.Std2nd2XThru)
						{
							num = (short)1121910785;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1362100238;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						afrStandard = StandardTypes.StdFixturedDut;
						num = (short)983433249;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						if (int_6 == 0)
						{
							num = (short)784531501;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1710686239;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						if (stdName != StandardNames.Std2XThru)
						{
							num = (short)1790246944;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_659;
					case 29:
						if (stdName == StandardNames.StdFixturedDut)
						{
							num = (short)429457434;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1844510727;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						if (int_7 == 0)
						{
							num = (short)1817903105;
							if (num == 0)
							{
							}
							num = (short)848429100;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1400111115;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num = (short)2013593620;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						goto IL_659;
					case 36:
						afrStandard = StandardTypes.StdShort;
						fixtName = FixtureNames.FixtureA;
						num = (short)2065956904;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						if (stdName == StandardNames.StdShortA1)
						{
							num = (short)132448292;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)113442839;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						goto IL_6A8;
					case 39:
						goto IL_6D7;
					case 41:
						afrStandard = StandardTypes.StdShort;
						fixtName = FixtureNames.FixtureB;
						num = (short)371392531;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						afrStandard = StandardTypes.Std2nd2xThru;
						num = (short)546832388;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						if (stdName == StandardNames.Std2nd2XThru)
						{
							num = (short)689045546;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1042546717;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						goto IL_6F6;
					case 45:
						goto IL_725;
					case 46:
						num = (short)1875116032;
						afrStandard = StandardTypes.StdOpen;
						fixtName = FixtureNames.FixtureA;
						num = (short)1583284254;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_83:
					this.Port1Num = 0;
					this.Port2Num = 0;
					this.Port3Num = 0;
					this.Port4Num = 0;
					num = (short)905248792;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2BD:
					afrStandard = StandardTypes.Std2xThru;
					num = (short)133169155;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_4CD:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.Port3Num = 3;
			this.Port4Num = 4;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num,
				this.Port3Num,
				this.Port4Num
			});
			return;
			IL_51C:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num
			});
			return;
			IL_54B:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num
			});
			return;
			IL_57A:
			this.Port1Num = int_5;
			this.Port2Num = int_6;
			this.Port3Num = int_7;
			this.Port4Num = int_8;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num,
				this.Port3Num,
				this.Port4Num
			});
			return;
			IL_5CB:
			this.Port1Num = 1;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num
			});
			return;
			IL_5EA:
			this.Port1Num = int_5;
			this.Port2Num = int_6;
			this.Port3Num = int_7;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num,
				this.Port3Num
			});
			return;
			IL_62A:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num
			});
			return;
			IL_659:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.Port3Num = 3;
			this.Port4Num = 4;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num,
				this.Port3Num,
				this.Port4Num
			});
			return;
			IL_6A8:
			this.Port1Num = 1;
			this.Port2Num = 2;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num
			});
			return;
			IL_6D7:
			this.Port1Num = 1;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num
			});
			return;
			IL_6F6:
			this.Port1Num = int_5;
			this.Port2Num = int_6;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num,
				this.Port2Num
			});
			return;
			IL_725:
			this.Port1Num = int_5;
			this.MeasureAfrStandard(fixtName, afrStandard, new int[]
			{
				this.Port1Num
			});
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x000B5410 File Offset: 0x000B3610
		public string MeasureNPortStandard(FixtureNames fixtName, StandardTypes afrStandard, params int[] pnaTestPorts)
		{
			short num = (short)1044381696;
			switch (num)
			{
			default:
			{
				num = (short)1956184066;
				int num2 = (int)((IntPtr)num);
				PnaSession thePna;
				for (;;)
				{
					num = (short)1873618703;
					short num3 = num;
					num = (short)1839933199;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_5E;
					default:
						goto IL_5E;
					}
					IL_33:
					num = (short)534446080;
					this.AutoFixtureRemoval_0 = new AutoFixtureRemoval();
					num = (short)1486946312;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5E:
					num = (short)1847066624;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						if (afrStandard != StandardTypes.StdShort)
						{
							num = (short)345571335;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FD;
					case 1:
						if (this.AutoFixtureRemoval_0.Worker == null)
						{
							num = (short)2069102601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_213;
					case 3:
						num = (short)1612447744;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_213;
					case 5:
						num = (short)1093533697;
						if (num == 0)
						{
						}
						if (this.AutoFixtureRemoval_0 == null)
						{
							num = (short)1703942;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					case 6:
						goto IL_33;
					case 7:
						goto IL_203;
					case 8:
						goto IL_158;
					case 9:
						this.AutoFixtureRemoval_0.CreateWorker();
						num = (short)419561476;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (afrStandard != StandardTypes.StdOpen)
					{
						num = (short)1479081987;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_FD:
					num = (short)693895173;
					num2 = (int)((IntPtr)num);
					continue;
					IL_158:
					this.AutoFixtureRemoval_0.VisaAddress = this.VisaAddress;
					this.AutoFixtureRemoval_0.ConnectPNA("");
					this.AutoFixtureRemoval_0.PNAConnected();
					thePna = this.AutoFixtureRemoval_0.thePna;
					this.method_21(this.AutoFixtureRemoval_0);
					num = (short)1462435841;
					num2 = (int)((IntPtr)num);
				}
				IL_203:
				throw new ArgumentException("Only StdOpen or StdShort is supported.", "afrStandard");
				IL_213:
				AFRWorker worker = this.AutoFixtureRemoval_0.Worker;
				string str = "AfrMeasureScpi";
				string text = string.Format("_std{0}{1}", fixtName.GetFixtureNumberString(), afrStandard.ToDisplayName(false));
				bool success = new Regex("^_std(A|B)\\d{0,2}(Open|Short)$", RegexOptions.IgnoreCase).Match(text).Success;
				string localAppDataFolder = AutoFixtureRemoval.LocalAppDataFolder;
				worker.MeasureStd(fixtName, afrStandard, thePna, pnaTestPorts);
				FixtureStandard fixtureStandard_ = worker.StdCollection.Find(fixtName, afrStandard);
				return worker.SaveMeasuredStandards_Reflect(localAppDataFolder, str + text, fixtureStandard_);
			}
			}
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000B5714 File Offset: 0x000B3914
		// Note: this type is marked as 'beforefieldinit'.
		static ScpiAfr()
		{
			short num = (short)28417191;
			short num2 = num;
			num = (short)873438375;
			switch (num2 == num)
			{
			default:
				num = (short)613285888;
				break;
			case true:
				break;
			}
			num = (short)84279296;
			if (num == 0)
			{
			}
			num = (short)405012481;
			if (num == 0)
			{
			}
			ScpiAfr.object_0 = new object();
			ScpiAfr.CallbackPLTSOPT = null;
			ScpiAfr.CallbackVNAOPT = null;
		}

		// Token: 0x040003DC RID: 988
		[CompilerGenerated]
		private string string_0;

		// Token: 0x040003DD RID: 989
		[CompilerGenerated]
		private AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040003DE RID: 990
		[CompilerGenerated]
		private string string_1;

		// Token: 0x040003DF RID: 991
		private SignalingModes signalingModes_0;

		// Token: 0x040003E0 RID: 992
		private int int_0 = 1;

		// Token: 0x040003E1 RID: 993
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040003E2 RID: 994
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x040003E3 RID: 995
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x040003E4 RID: 996
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x040003E5 RID: 997
		[CompilerGenerated]
		private CalibrationReferenceZ0Option calibrationReferenceZ0Option_0;

		// Token: 0x040003E6 RID: 998
		[CompilerGenerated]
		private double double_0;

		// Token: 0x040003E7 RID: 999
		private bool bool_4;

		// Token: 0x040003E8 RID: 1000
		[CompilerGenerated]
		private bool bool_5;

		// Token: 0x040003E9 RID: 1001
		[CompilerGenerated]
		private bool bool_6;

		// Token: 0x040003EA RID: 1002
		[CompilerGenerated]
		private bool bool_7;

		// Token: 0x040003EB RID: 1003
		[CompilerGenerated]
		private bool bool_8;

		// Token: 0x040003EC RID: 1004
		[CompilerGenerated]
		private bool bool_9;

		// Token: 0x040003ED RID: 1005
		[CompilerGenerated]
		private bool bool_10;

		// Token: 0x040003EE RID: 1006
		[CompilerGenerated]
		private bool bool_11;

		// Token: 0x040003EF RID: 1007
		[CompilerGenerated]
		private bool bool_12;

		// Token: 0x040003F0 RID: 1008
		private UseFixtureOpenShortStdCollection useFixtureOpenShortStdCollection_0;

		// Token: 0x040003F1 RID: 1009
		private UseFixtureNPortsStdCollection useFixtureNPortsStdCollection_0;

		// Token: 0x040003F2 RID: 1010
		[CompilerGenerated]
		private ThruTypesBetweenFixtures thruTypesBetweenFixtures_0;

		// Token: 0x040003F3 RID: 1011
		[CompilerGenerated]
		private double double_1;

		// Token: 0x040003F4 RID: 1012
		[CompilerGenerated]
		private string string_2;

		// Token: 0x040003F5 RID: 1013
		[CompilerGenerated]
		private string string_3;

		// Token: 0x040003F6 RID: 1014
		[CompilerGenerated]
		private string string_4;

		// Token: 0x040003F7 RID: 1015
		[CompilerGenerated]
		private string string_5;

		// Token: 0x040003F8 RID: 1016
		[CompilerGenerated]
		private string string_6;

		// Token: 0x040003F9 RID: 1017
		[CompilerGenerated]
		private string string_7;

		// Token: 0x040003FA RID: 1018
		[CompilerGenerated]
		private string string_8;

		// Token: 0x040003FB RID: 1019
		[CompilerGenerated]
		private int int_1;

		// Token: 0x040003FC RID: 1020
		[CompilerGenerated]
		private int int_2;

		// Token: 0x040003FD RID: 1021
		[CompilerGenerated]
		private int int_3;

		// Token: 0x040003FE RID: 1022
		[CompilerGenerated]
		private int int_4;

		// Token: 0x040003FF RID: 1023
		private double double_2 = 50.0;

		// Token: 0x04000400 RID: 1024
		private double double_3 = 50.0;

		// Token: 0x04000401 RID: 1025
		private double double_4 = 100.0;

		// Token: 0x04000402 RID: 1026
		private double double_5 = 100.0;

		// Token: 0x04000403 RID: 1027
		private double double_6 = 25.0;

		// Token: 0x04000404 RID: 1028
		private double double_7 = 25.0;

		// Token: 0x04000405 RID: 1029
		[CompilerGenerated]
		private ImpedanceMethod impedanceMethod_0;

		// Token: 0x04000406 RID: 1030
		private double? nullable_0;

		// Token: 0x04000407 RID: 1031
		private double? nullable_1;

		// Token: 0x04000408 RID: 1032
		private double? nullable_2;

		// Token: 0x04000409 RID: 1033
		private double? nullable_3;

		// Token: 0x0400040A RID: 1034
		private double? nullable_4;

		// Token: 0x0400040B RID: 1035
		[CompilerGenerated]
		private string string_9;

		// Token: 0x0400040C RID: 1036
		[CompilerGenerated]
		private string string_10;

		// Token: 0x0400040D RID: 1037
		[CompilerGenerated]
		private DataFileTypes dataFileTypes_0;

		// Token: 0x0400040E RID: 1038
		[CompilerGenerated]
		private FixtureFilePortOrientationOption fixtureFilePortOrientationOption_0;

		// Token: 0x0400040F RID: 1039
		private bool bool_13;

		// Token: 0x04000410 RID: 1040
		private static object object_0;

		// Token: 0x04000411 RID: 1041
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_0;

		// Token: 0x04000412 RID: 1042
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_1;

		// Token: 0x04000413 RID: 1043
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_2;

		// Token: 0x04000414 RID: 1044
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_3;

		// Token: 0x04000415 RID: 1045
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_4;

		// Token: 0x04000416 RID: 1046
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_5;

		// Token: 0x04000417 RID: 1047
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_6;

		// Token: 0x04000418 RID: 1048
		public static Func<string> CallbackPLTSOPT;

		// Token: 0x04000419 RID: 1049
		public static Func<string> CallbackVNAOPT;
	}
}
