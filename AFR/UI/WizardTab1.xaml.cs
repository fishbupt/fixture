using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using AFR.Data;

namespace AFR.UI
{
	// Token: 0x020000EA RID: 234
	[ComVisible(false)]
	public partial class WizardTab1 : UserControl
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x000F52A4 File Offset: 0x000F34A4
		private WizardWindow theWindow
		{
			get
			{
				short num = (short)1130739872;
				short num2 = num;
				num = (short)522303648;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_B6:
					if (this._window != null)
					{
						goto IL_BE;
					}
					num = (short)2000683008;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)991494145;
					if (num == 0)
					{
					}
					num = (short)1821966336;
					if (num == 0)
					{
					}
					num = (short)1285881856;
					num = (short)758251521;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this._window = (Window.GetWindow(this) as WizardWindow);
						num = (short)1015087106;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_B6;
					case 2:
						goto IL_BE;
					}
				}
				IL_BE:
				return this._window;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x000F5378 File Offset: 0x000F3578
		private AutoFixtureRemoval theAFR
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)2137765083;
				short num2 = num;
				num = (short)1141355739;
				switch (num2 == num)
				{
				default:
					num = (short)854523904;
					if (num == 0)
					{
					}
					num = (short)964886529;
					if (num == 0)
					{
					}
					num = (short)2109014016;
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x000028BC File Offset: 0x00000ABC
		public WizardTab1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000F53EC File Offset: 0x000F35EC
		public void Selected()
		{
			short num = (short)905641984;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_170;
				case 1:
					num = (short)1019740161;
					if (num == 0)
					{
					}
					if (!UserSettings.Instance.Tweaks.EnableUserPreset)
					{
						num = (short)239403008;
						num = (short)1352466434;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1BA;
				case 2:
					this.LoadPreviousSettings();
					num = (short)1344471048;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				case 4:
					goto IL_106;
				case 5:
					if (!this.theAFR.Fencing)
					{
						this.ckBoxNPortsThrus.IsEnabled = true;
						this.ckBoxNPortsThrus.ToolTip = "N Port 2X Thru AFR";
						num = (short)790036483;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 6:
					this.ckBoxNPortsThrus.IsChecked = new bool?(false);
					this.ckBoxNPortsThrus.IsEnabled = false;
					this.ckBoxNPortsThrus.ToolTip = "License for N Port 2X Thru AFR is invalid.";
					num = (short)1632829444;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					num = (short)1464511539;
					short num3 = num;
					num = (short)1238412339;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)752943104;
						if (num == 0)
						{
						}
						num = (short)188874757;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 8:
					goto IL_1BA;
				default:
					goto IL_170;
				}
				num = (short)785055750;
				num2 = (int)((IntPtr)num);
				continue;
				IL_106:
				num = (short)1637220353;
				num2 = (int)((IntPtr)num);
				continue;
				IL_170:
				if (!this.theAFR.IsRunningOnPNA)
				{
					goto IL_106;
				}
				num = (short)1193017351;
				num2 = (int)((IntPtr)num);
			}
			IL_1BA:
			this.UpdateCmdUI();
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x000F55BC File Offset: 0x000F37BC
		public void Deselected()
		{
			short num = (short)1629841803;
			short num2 = num;
			num = (short)1252092299;
			switch (num2 == num)
			{
			default:
				num = (short)1885929472;
				break;
			case true:
				break;
			}
			num = (short)1396768769;
			if (num == 0)
			{
			}
			num = (short)1058406400;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000F5628 File Offset: 0x000F3828
		public void GoingForward()
		{
			short num = (short)367919106;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					this.theAFR.CorrectLength = false;
					num = (short)1381761024;
					num = (short)1319311851;
					short num3 = num;
					num = (short)975903211;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)568918017;
						if (num == 0)
						{
						}
						num = (short)1265172480;
						if (num == 0)
						{
						}
						num = (short)1622605824;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					goto IL_16;
				default:
					goto IL_16;
				}
				IL_26:
				num = (short)2046754817;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				if (this.theAFR.IsOnlyOneFixture)
				{
					goto IL_26;
				}
				break;
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000F5700 File Offset: 0x000F3900
		public void Closing()
		{
			short num = (short)724567968;
			short num2 = num;
			num = (short)931465120;
			switch (num2 == num)
			{
			default:
				num = (short)1771438080;
				break;
			case true:
				break;
			}
			num = (short)2048393217;
			if (num == 0)
			{
			}
			num = (short)912326656;
			if (num == 0)
			{
			}
			this.SaveSettings();
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000F5770 File Offset: 0x000F3970
		private void LoadPreviousSettings()
		{
			short num = (short)1050345476;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (this.previousSettingsLoaded)
					{
						num = (short)280100867;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1875902466;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_8A;
				case 3:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1978859520;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1761017857;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_8A:
			num = (short)370081793;
			if (num == 0)
			{
			}
			try
			{
				for (;;)
				{
					this.ignoringUIEvents = true;
					num = (short)1034027029;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.thePna != null)
							{
								num = (short)1148911625;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1E0;
						case 1:
							if (this.theAFR.thePna.NumberOfPort >= 4)
							{
								num = (short)1109852182;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_244;
						case 2:
							if (this.theAFR.thePna != null)
							{
								num = (short)637599759;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_286;
						case 3:
						case 6:
						case 7:
						case 13:
						case 23:
						{
							UserSettingsDescribeFixture describeFixture;
							this.expanderAdvancedSettings.IsExpanded = describeFixture.AdvancedSettingsExpanded;
							this.theAFR.CalRefZ0Option = describeFixture.CalRefZ0Option;
							this.theAFR.CorrectMatch = describeFixture.CorrectMatch;
							this.theAFR.CorrectLength = describeFixture.CorrectLength;
							this.theAFR.IsBandLimitedDevice = describeFixture.BandLimitedDevice;
							num = (short)1075052556;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
						{
							UserSettingsDescribeFixture describeFixture = UserSettings.Instance.DescribeFixture;
							this.theAFR.FixInputsOption = describeFixture.FixInputsOption;
							num = (short)407306248;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
						{
							if (this.theAFR.thePna.NumberOfPort < 8)
							{
								num = (short)235470865;
								num2 = (int)((IntPtr)num);
								continue;
							}
							UserSettingsDescribeFixture describeFixture;
							this.theAFR.FixturesNumber = describeFixture.NumOfFixtures;
							num = (short)261619725;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
							if (this.theAFR.IsSingleEnded)
							{
								num = (short)1923678227;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)574160898;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							num = (short)20971531;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							num = (short)861798405;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						{
							if (this.theAFR.thePna.NumberOfPort < 4)
							{
								num = (short)1390477332;
								num2 = (int)((IntPtr)num);
								continue;
							}
							UserSettingsDescribeFixture describeFixture;
							this.theAFR.FixturesNumber = describeFixture.NumOfFixtures;
							num = (short)308215811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
						case 18:
							num = (short)831651854;
							num2 = (int)((IntPtr)num);
							continue;
						case 14:
							goto IL_4DF;
						case 15:
							num = (short)1016725505;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
							goto IL_286;
						case 17:
							goto IL_130;
						case 19:
							num = (short)628752384;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							goto IL_1E0;
						case 21:
							if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
							{
								num = (short)337510404;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.theAFR.FixInputsOption = SignalingModes.SingleEnded;
							this.theAFR.FixturesNumber = FixturesNumberOption.FixtureAB;
							this.expanderAdvancedSettings.IsExpanded = false;
							this.theAFR.CalRefZ0Option = CalibrationReferenceZ0Option.SystemZ0;
							this.theAFR.CorrectMatch = true;
							this.theAFR.CorrectLength = false;
							this.theAFR.IsBandLimitedDevice = false;
							num = (short)1333592082;
							num2 = (int)((IntPtr)num);
							continue;
						case 22:
							if (this.theAFR.thePna != null)
							{
								num = (short)1486553098;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_130;
						}
						break;
						IL_130:
						this.theAFR.FixturesNumber = FixturesNumberOption.FixtureAB;
						num = (short)476971015;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1E0:
						this.theAFR.FixturesNumber = FixturesNumberOption.FixtureAB;
						num = (short)487509969;
						short num3 = num;
						num = (short)670814161;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_244:
							num = (short)1252392976;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)973012992;
							if (num == 0)
							{
							}
							num = (short)644612102;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IL_286:
						this.theAFR.FixturesNumber = FixturesNumberOption.FixtureA;
						num = (short)771555351;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_4DF:;
			}
			catch
			{
			}
			finally
			{
				this.previousSettingsLoaded = true;
				this.ignoringUIEvents = false;
			}
			num = (short)861011968;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000F5CB0 File Offset: 0x000F3EB0
		private void SaveSettings()
		{
			short num;
			try
			{
				num = (short)260505613;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1993261296;
						short num3 = num;
						num = (short)342409456;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2B2;
						default:
						{
							num = (short)699924480;
							if (num == 0)
							{
							}
							UserSettingsDescribeFixture describeFixture;
							if (describeFixture.FixInputsOption != this.theAFR.FixInputsOption)
							{
								num = (short)1179189259;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_19F;
						}
						}
						break;
					}
					case 1:
					{
						bool flag;
						if (flag)
						{
							num = (short)281477126;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EF;
					}
					case 2:
					{
						UserSettingsDescribeFixture describeFixture;
						if (describeFixture.NumOfFixtures != this.theAFR.FixturesNumber)
						{
							num = (short)519766038;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B5;
					}
					case 3:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.CorrectLength = this.theAFR.CorrectLength;
						bool flag = true;
						num = (short)825491471;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						UserSettingsDescribeFixture describeFixture;
						if (this.expanderAdvancedSettings.IsExpanded != describeFixture.AdvancedSettingsExpanded)
						{
							num = (short)2113273876;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_160;
					}
					case 5:
					{
						UserSettingsDescribeFixture describeFixture;
						if (this.theAFR.IsBandLimitedDevice != describeFixture.BandLimitedDevice)
						{
							goto IL_2B2;
						}
						goto IL_B9;
					}
					case 6:
					{
						UserSettings instance;
						instance.Flush();
						num = (short)2051932168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.CalRefZ0Option = this.theAFR.CalRefZ0Option;
						bool flag = true;
						num = (short)862257170;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_1EF;
					case 9:
						goto IL_442;
					case 10:
						break;
					case 11:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.FixInputsOption = this.theAFR.FixInputsOption;
						bool flag = true;
						num = (short)1304166416;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.BandLimitedDevice = this.theAFR.IsBandLimitedDevice;
						bool flag = true;
						num = (short)1679556631;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						goto IL_1CB;
					case 14:
						goto IL_1B5;
					case 15:
						goto IL_121;
					case 16:
						goto IL_19F;
					case 17:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.CorrectMatch = this.theAFR.CorrectMatch;
						bool flag = true;
						num = (short)1047134218;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						goto IL_7E;
					case 19:
						goto IL_160;
					case 20:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						bool flag = true;
						num = (short)403636243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						UserSettingsDescribeFixture describeFixture;
						if (this.theAFR.CorrectLength != describeFixture.CorrectLength)
						{
							num = (short)454295555;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_121;
					}
					case 22:
					{
						UserSettingsDescribeFixture describeFixture;
						describeFixture.NumOfFixtures = this.theAFR.FixturesNumber;
						bool flag = true;
						num = (short)95485966;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_B9;
					case 24:
					{
						UserSettings instance = UserSettings.Instance;
						UserSettingsDescribeFixture describeFixture = instance.DescribeFixture;
						bool flag = false;
						num = (short)1156775936;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						UserSettingsDescribeFixture describeFixture;
						if (describeFixture.CalRefZ0Option != this.theAFR.CalRefZ0Option)
						{
							num = (short)1944649735;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7E;
					}
					case 26:
					{
						UserSettingsDescribeFixture describeFixture;
						if (this.theAFR.CorrectMatch != describeFixture.CorrectMatch)
						{
							num = (short)1420754961;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_1CB;
					}
					num = (short)155254805;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7E:
					num = (short)1152712730;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B9:
					num = (short)593559553;
					num2 = (int)((IntPtr)num);
					continue;
					IL_121:
					num = (short)1441797;
					num2 = (int)((IntPtr)num);
					continue;
					IL_160:
					num = (short)83099673;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19F:
					num = (short)136577026;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B5:
					num = (short)1698955268;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1CB:
					if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
					{
						num = (short)1608187928;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_1EF:
					num = (short)585105417;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2B2:
					num = (short)747503628;
					num2 = (int)((IntPtr)num);
				}
				IL_442:;
			}
			catch
			{
			}
			num = (short)556728321;
			if (num == 0)
			{
			}
			num = (short)1110245376;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x000F613C File Offset: 0x000F433C
		private void UpdateCmdUI()
		{
			short num = (short)207159298;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_B0;
				case 1:
					goto IL_5C;
				}
				if (this.ignoringUIEvents)
				{
					num = (short)1595998209;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)63242240;
					num = (short)1575026688;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5C:
			num = (short)1577779201;
			if (num == 0)
			{
			}
			num = (short)230616429;
			short num3 = num;
			num = (short)529919341;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_B0:
				try
				{
					this.ignoringUIEvents = true;
					this.UpdateCmdUI_MyMeasurementIs();
					this.UpdateCmdUI_Illustration();
					this.UpdateCmdUI_Assumptions();
					this.UpdateCmdUI_AdvancedSetting();
				}
				finally
				{
					this.ignoringUIEvents = false;
				}
				return;
			default:
				num = (short)1128529920;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x000F6234 File Offset: 0x000F4434
		private void UpdateCmdUI_MyMeasurementIs()
		{
			short num = (short)1557528578;
			int num2 = (int)((IntPtr)num);
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5A;
				case 1:
					goto IL_2A0;
				}
				if (!base.IsInitialized)
				{
					num = (short)1475674113;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					flag = this.ignoringUIEvents;
					num = (short)2004221952;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5A:
			try
			{
				for (;;)
				{
					this.ignoringUIEvents = true;
					num = (short)1344012297;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_28C;
						case 1:
							goto IL_1CD;
						case 2:
							if (this.theAFR.IsSingleEnded)
							{
								num = (short)433061898;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.t1CbSupportedSingleEndedMultiPorts.Visibility = Visibility.Hidden;
							this.t1CbSupportedDifferentialMultiPorts.Visibility = Visibility.Visible;
							num = (short)270860294;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						case 6:
							num = (short)962985989;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						case 8:
							num = (short)327286786;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							num = (short)287785302;
							short num3 = num;
							num = (short)1481064790;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1200160768;
								if (num == 0)
								{
								}
								if (this.theAFR.FixturesNumber != FixturesNumberOption.FixtureA1B16)
								{
									goto IL_1CD;
								}
								break;
							}
							num = (short)1829175303;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							this.ckBoxNPortsThrus.IsChecked = new bool?(this.theAFR.IsUseStdNPortsFixture);
							num = (short)269221889;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (this.theAFR.IsSingleEnded)
							{
								num = (short)970326027;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.radiobuttonMeasurement1Port.Content = "2 Ports";
							this.radiobuttonMeasurement2Ports.Content = "4 Ports";
							num = (short)947126276;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							this.t1CbSupportedSingleEndedMultiPorts.Visibility = Visibility.Visible;
							this.t1CbSupportedDifferentialMultiPorts.Visibility = Visibility.Hidden;
							num = (short)1512243203;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							this.radiobuttonMeasurement1Port.Content = "1 Port";
							this.radiobuttonMeasurement2Ports.Content = "2 Ports";
							num = (short)402259976;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_1CD:
						num = (short)1614282752;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_28C:;
			}
			finally
			{
				this.ignoringUIEvents = flag;
			}
			num = (short)1812529152;
			return;
			IL_2A0:
			num = (short)1692467201;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000F6510 File Offset: 0x000F4710
		private void UpdateCmdUI_Illustration()
		{
			short num = (short)799014912;
			switch (num)
			{
			default:
			{
				num = (short)1541734402;
				int num2 = (int)((IntPtr)num);
				bool flag;
				for (;;)
				{
					num = (short)1379074049;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_94;
					case 1:
						return;
					default:
						if (!base.IsInitialized)
						{
							num = (short)1566572544;
							num = (short)745668609;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							flag = this.ignoringUIEvents;
							num = (short)667811840;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_94:
				try
				{
					for (;;)
					{
						this.ignoringUIEvents = true;
						IllustrationFixturedMeasurement illustrationFixturedMeasurement = this.illustrationFixturedMeasurement;
						illustrationFixturedMeasurement.IsSingleEnded = this.theAFR.IsSingleEnded;
						illustrationFixturedMeasurement.IsOnePort = this.theAFR.IsOnlyOneFixture;
						illustrationFixturedMeasurement.NumOfPorts = this.theAFR.NumOfMeasurementPorts;
						illustrationFixturedMeasurement.CorrectMatch = this.theAFR.CorrectMatch;
						illustrationFixturedMeasurement.CorrectLength = this.theAFR.CorrectLength;
						FixturesNumberOption fixturesNumber = this.theAFR.FixturesNumber;
						num = (short)688324621;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num3 = 8;
								int num4 = 12;
								num = (short)1365639172;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
							case 3:
							case 7:
							case 8:
							case 14:
							case 15:
								goto IL_9B;
							case 2:
								illustrationFixturedMeasurement.FixtureName1 = FixtureNames.FixtureA1;
								illustrationFixturedMeasurement.FixtureName2 = FixtureNames.FixtureB1;
								illustrationFixturedMeasurement.FixtureName5 = FixtureNames.FixtureA2;
								illustrationFixturedMeasurement.FixtureName6 = FixtureNames.FixtureB2;
								num = (short)737280007;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_263;
							case 5:
								goto IL_3E3;
							case 6:
								num = (short)1217527822;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
								if (this.theAFR.IsDifferential)
								{
									num = (short)1958412288;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_263;
							case 10:
								illustrationFixturedMeasurement.FixtureName1 = FixtureNames.FixtureA1;
								illustrationFixturedMeasurement.FixtureName2 = FixtureNames.FixtureB1;
								illustrationFixturedMeasurement.FixtureName3 = FixtureNames.FixtureA2;
								illustrationFixturedMeasurement.FixtureName4 = FixtureNames.FixtureB2;
								illustrationFixturedMeasurement.FixtureName5 = FixtureNames.FixtureA3;
								illustrationFixturedMeasurement.FixtureName6 = FixtureNames.FixtureB3;
								num = (short)1905393667;
								num2 = (int)((IntPtr)num);
								continue;
							case 11:
							{
								int num3;
								int numOfMeasurementPorts;
								if (numOfMeasurementPorts == num3)
								{
									num = (short)2055995394;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1686175756;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 12:
							{
								int num4;
								int numOfMeasurementPorts;
								if (numOfMeasurementPorts == num4)
								{
									num = (short)2078605322;
									num2 = (int)((IntPtr)num);
									continue;
								}
								FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
								int num5 = allMeasuringFixturesNames.Length;
								illustrationFixturedMeasurement.FixtureName1 = FixtureNames.FixtureA1;
								illustrationFixturedMeasurement.FixtureName2 = FixtureNames.FixtureB1;
								illustrationFixturedMeasurement.FixtureName3 = FixtureNames.FixtureAn;
								illustrationFixturedMeasurement.FixtureName4 = FixtureNames.FixtureBn;
								illustrationFixturedMeasurement.FixtureName5 = allMeasuringFixturesNames[num5 - 2];
								illustrationFixturedMeasurement.FixtureName6 = allMeasuringFixturesNames[num5 - 1];
								num = (short)1888681985;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 13:
								switch (fixturesNumber)
								{
								case FixturesNumberOption.FixtureA:
									illustrationFixturedMeasurement.FixtureName1 = FixtureNames.FixtureA;
									num = (short)932053007;
									num2 = (int)((IntPtr)num);
									continue;
								case FixturesNumberOption.FixtureAB:
									illustrationFixturedMeasurement.FixtureName1 = FixtureNames.FixtureA;
									illustrationFixturedMeasurement.FixtureName2 = FixtureNames.FixtureB;
									num = (short)1538064392;
									num2 = (int)((IntPtr)num);
									continue;
								case FixturesNumberOption.FixtureA1B16:
								{
									int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
									int num3 = 4;
									int num4 = 6;
									num = (short)548405257;
									num2 = (int)((IntPtr)num);
									continue;
								}
								default:
									num = (short)30539782;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							break;
							IL_9B:
							illustrationFixturedMeasurement.Update();
							num = (short)606404613;
							num2 = (int)((IntPtr)num);
							continue;
							IL_263:
							num = (short)846236311;
							short num6 = num;
							num = (short)1999211159;
							switch ((num6 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_9B;
							default:
								num = (short)2007433216;
								if (num == 0)
								{
								}
								num = (short)111214603;
								num2 = (int)((IntPtr)num);
								break;
							}
						}
					}
					IL_3E3:;
				}
				finally
				{
					this.ignoringUIEvents = flag;
				}
				return;
			}
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x000F6928 File Offset: 0x000F4B28
		private void UpdateCmdUI_Assumptions()
		{
			short num = (short)1434517520;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 15:
					num = (short)557580300;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					this.textblockZ0Assumption.Text = string.Empty;
					num = (short)1363410957;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_32F;
				case 3:
				case 13:
				case 14:
				case 18:
					num = (short)1904345099;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_1B9;
				case 5:
				{
					CalibrationReferenceZ0Option calRefZ0Option;
					switch (calRefZ0Option)
					{
					case CalibrationReferenceZ0Option.SystemZ0:
						this.textblockZ0Assumption.Text = "DUT Z0: will be set to System Z0";
						num = (short)908460046;
						num2 = (int)((IntPtr)num);
						continue;
					case CalibrationReferenceZ0Option.MeasuredFixtureZ0:
						this.textblockZ0Assumption.Text = "DUT Z0: will be set to Fixture Z0";
						num = (short)45023250;
						num2 = (int)((IntPtr)num);
						continue;
					case CalibrationReferenceZ0Option.SpecifiedZ0:
						this.textblockZ0Assumption.Text = string.Format("DUT Z0: will be converted to {0} Ohms", this.theAFR.SpecifiedZ0);
						num = (short)117309440;
						num = (short)1630732291;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)860422153;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 6:
				case 17:
				{
					CalibrationReferenceZ0Option calRefZ0Option = this.theAFR.CalRefZ0Option;
					num = (short)1125056517;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					return;
				case 8:
					this.textblockLengthAssumption.Text = "Fixture Length: A ≠ B";
					num = (short)134676497;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					num = (short)1629764038;
					short num3 = num;
					num = (short)398539206;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1B9;
					default:
						num = (short)875429889;
						if (num == 0)
						{
						}
						num = (short)1552351232;
						if (num == 0)
						{
						}
						num = (short)2036334593;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					if (this.theAFR.CorrectMatch)
					{
						num = (short)1368457220;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textblockMatchAssumption.Text = "Fixture Match : A = B";
					num = (short)318504960;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)157941762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_349;
				case 12:
					if (this.theAFR.CorrectLength)
					{
						num = (short)528678920;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textblockLengthAssumption.Text = "Fixture Length: A = B";
					num = (short)721551366;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1084882951;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1673068554;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1B9:
				this.textblockMatchAssumption.Text = "Fixture Match : A ≠ B";
				num = (short)2110914575;
				num2 = (int)((IntPtr)num);
			}
			IL_32F:
			this.textblockMatchAssumption.Visibility = Visibility.Collapsed;
			this.textblockLengthAssumption.Visibility = Visibility.Collapsed;
			return;
			IL_349:
			this.textblockMatchAssumption.Visibility = Visibility.Visible;
			this.textblockLengthAssumption.Visibility = Visibility.Visible;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000F6C98 File Offset: 0x000F4E98
		private void UpdateCmdUI_AdvancedSetting()
		{
			short num = (short)2069037061;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)367853574;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UIElement uielement = this.checkboxCorrectMatch;
					this.checkboxCorrectLength.Visibility = Visibility.Visible;
					uielement.Visibility = Visibility.Visible;
					num = (short)43057156;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					goto IL_144;
				case 2:
				{
					num = (short)793294224;
					short num3 = num;
					num = (short)1240839568;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)157417472;
						if (num != 0)
						{
							goto IL_6A;
						}
						goto IL_6A;
					}
					break;
				}
				case 3:
					num = (short)1978925057;
					if (num == 0)
					{
					}
					if (this.theAFR.IsBandLimitedDevice)
					{
						num = (short)233504769;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_151;
				case 4:
					goto IL_6A;
				case 5:
					goto IL_3A;
				case 6:
				{
					UIElement uielement2 = this.checkboxCorrectMatch;
					this.checkboxCorrectLength.Visibility = Visibility.Collapsed;
					uielement2.Visibility = Visibility.Collapsed;
					num = (short)72810498;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					return;
				default:
					goto IL_3A;
				}
				IL_42:
				num = (short)1954873351;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3A:
				if (!base.IsInitialized)
				{
					goto IL_42;
				}
				num = (short)1066598400;
				num = (short)1576140800;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6A:
				num = (short)1895759875;
				num2 = (int)((IntPtr)num);
			}
			IL_144:
			this.radiobuttonCalRefMeasuredFixtureZ0.Visibility = Visibility.Collapsed;
			return;
			IL_151:
			this.radiobuttonCalRefMeasuredFixtureZ0.Visibility = Visibility.Visible;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x000F6E04 File Offset: 0x000F5004
		private void RadioButton_FixtureInputs_SingleEnded_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)366280707;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)440059285;
					short num3 = num;
					num = (short)428000661;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_31;
					}
					goto Block_3;
				}
				case 2:
					num = (short)555352065;
					if (num == 0)
					{
					}
					if (this.ignoringUIEvents)
					{
						num = (short)1608646657;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D1;
				}
				if (!base.IsInitialized)
				{
					num = (short)2103705600;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_31:
				num = (short)968491010;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)2140602368;
			if (num == 0)
			{
			}
			return;
			IL_D1:
			num = (short)2097086464;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.ResetDeembeddingSettings();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x000F6F08 File Offset: 0x000F5108
		private void RadioButton_FixtureInputs_Differential_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1148846083;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)462984939;
					short num3 = num;
					num = (short)1350342379;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_42;
					}
					goto Block_3;
				}
				case 2:
					if (this.ignoringUIEvents)
					{
						num = (short)1338572801;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D1;
				}
				if (!base.IsInitialized)
				{
					num = (short)1089863681;
					if (num == 0)
					{
					}
					num = (short)1138294784;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_42:
				num = (short)1439170562;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)1564409856;
			if (num == 0)
			{
			}
			return;
			IL_D1:
			num = (short)717619200;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.ResetDeembeddingSettings();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000F700C File Offset: 0x000F520C
		private void RadioButton_Measurement_1Port_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)598736899;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)941408314;
					short num3 = num;
					num = (short)1287307322;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_31;
					}
					goto Block_3;
				}
				case 2:
					num = (short)24117249;
					if (num == 0)
					{
					}
					if (this.ignoringUIEvents)
					{
						num = (short)797245441;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D1;
				}
				if (!base.IsInitialized)
				{
					num = (short)1321730048;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_31:
				num = (short)315293698;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)86704128;
			if (num == 0)
			{
			}
			return;
			IL_D1:
			num = (short)1754660864;
			this.theAFR.IsUseStdNPortsFixture = false;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.ResetDeembeddingSettings();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000F711C File Offset: 0x000F531C
		private void RadioButton_Measurement_2Ports_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)455933955;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)1330682355;
					short num3 = num;
					num = (short)1201576435;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_31;
					}
					goto Block_3;
				}
				case 2:
					num = (short)916652033;
					if (num == 0)
					{
					}
					if (this.ignoringUIEvents)
					{
						num = (short)1820590081;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_D1;
				}
				if (!base.IsInitialized)
				{
					num = (short)626262016;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_31:
				num = (short)1050607618;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)1038155776;
			if (num == 0)
			{
			}
			return;
			IL_D1:
			num = (short)37552128;
			this.theAFR.IsUseStdNPortsFixture = false;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.ResetDeembeddingSettings();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x000F722C File Offset: 0x000F542C
		private void RadioButton_Measurement_MultiPorts_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)205258757;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					return;
				case 2:
					num = (short)1198260224;
					if (this.ignoringUIEvents)
					{
						num = (short)186580992;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1091567622;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if ((e.OriginalSource as CheckBox).Name == this.ckBoxNPortsThrus.Name)
					{
						num = (short)1427046401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16A;
				case 4:
					num = (short)472317955;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (e.OriginalSource is CheckBox)
					{
						num = (short)1194393604;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16A;
				case 7:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)427008240;
					short num3 = num;
					num = (short)1460838640;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)635371521;
						if (num == 0)
						{
						}
						num = (short)1582497792;
						if (num == 0)
						{
						}
						num = (short)682754055;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				else
				{
					num = (short)1752301570;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_16A:
			this.theAFR.ResetSelectedStandards();
			this.theAFR.ResetDeembeddingSettings();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x000F73C0 File Offset: 0x000F55C0
		private void ComboBoxMeasurementMultiPorts_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)680067076;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)912982017;
					if (num == 0)
					{
					}
					if (e.AddedItems.Count > 0)
					{
						num = (short)2686978;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					return;
				case 2:
				{
					num = (short)1212088320;
					this.theAFR.ResetSelectedStandards();
					this.theAFR.ResetDeembeddingSettings();
					this.UpdateCmdUI();
					num = (short)1429138111;
					short num3 = num;
					num = (short)685042367;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)422641664;
						if (num == 0)
						{
						}
						num = (short)227213313;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					return;
				case 5:
					if (this.ignoringUIEvents)
					{
						num = (short)1545469955;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1173880832;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)701104134;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1665990661;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000F7520 File Offset: 0x000F5720
		private void RadioButton_CalRefSystemZ0_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1951072260;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					BindingExpression bindingExpression;
					if (bindingExpression.HasError)
					{
						num = (short)1802043394;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_12E;
				}
				case 1:
				{
					BindingExpression bindingExpression;
					if (bindingExpression == null)
					{
						goto IL_12E;
					}
					num = (short)1023410176;
					num = (short)655678797;
					short num3 = num;
					num = (short)84991309;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1836711936;
						if (num == 0)
						{
						}
						num = (short)87228421;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				{
					BindingExpression bindingExpression;
					bindingExpression.UpdateTarget();
					num = (short)207880195;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_12E;
				case 5:
					num = (short)359137280;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_135;
				}
				if (!base.IsInitialized)
				{
					num = (short)1630404614;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					BindingExpression bindingExpression = this.t1TbSpecifiedZ0.GetBindingExpression(TextBox.TextProperty);
					num = (short)1309081601;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_12E:
			this.UpdateCmdUI_Assumptions();
			return;
			IL_135:
			num = (short)679477249;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x000F7674 File Offset: 0x000F5874
		private void RadioButton_CalRefMeasuredFixtureZ0_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1434124292;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					BindingExpression bindingExpression;
					if (bindingExpression.HasError)
					{
						num = (short)328335362;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_13F;
				}
				case 1:
				{
					num = (short)2054750208;
					BindingExpression bindingExpression;
					if (bindingExpression == null)
					{
						goto IL_13F;
					}
					num = (short)1616461918;
					short num3 = num;
					num = (short)1808285790;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1368064000;
						if (num == 0)
						{
						}
						num = (short)561709061;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				{
					BindingExpression bindingExpression;
					bindingExpression.UpdateTarget();
					num = (short)1741946883;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_13F;
				case 4:
					num = (short)630521857;
					if (num == 0)
					{
					}
					break;
				case 5:
					num = (short)1783365632;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)897187846;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					BindingExpression bindingExpression = this.t1TbSpecifiedZ0.GetBindingExpression(TextBox.TextProperty);
					num = (short)708247553;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_13F:
			this.UpdateCmdUI_Assumptions();
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x000F77C8 File Offset: 0x000F59C8
		private void RadioButton_CalRefSpecifiedZ0_Checked(object sender, RoutedEventArgs e)
		{
			if (!base.IsInitialized)
			{
				short num = (short)1855450313;
				short num2 = num;
				num = (short)2140335305;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1799684097;
					if (num == 0)
					{
					}
					num = (short)1459159040;
					if (num == 0)
					{
					}
					num = (short)514916352;
					return;
				}
			}
			this.UpdateCmdUI_Assumptions();
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000F7840 File Offset: 0x000F5A40
		private void CheckBox_CorrectMatch_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)258605057;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_A6:
				num = (short)302317568;
				switch (num2)
				{
				case 0:
					goto IL_C7;
				case 2:
					return;
				case 3:
					if (this.ignoringUIEvents)
					{
						num = (short)1443823616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DA;
				}
				while (!base.IsInitialized)
				{
					num = (short)213873902;
					short num3 = num;
					num = (short)2010215662;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)930414592;
					if (num == 0)
					{
					}
					num = (short)1360330754;
					num2 = (int)((IntPtr)num);
					goto IL_A6;
				}
				num = (short)1669726211;
				num2 = (int)((IntPtr)num);
			}
			IL_C7:
			num = (short)21626881;
			if (num == 0)
			{
			}
			return;
			IL_DA:
			bool gatingOnDutMeasurement = this.theAFR.GatingOnDutMeasurement;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.GatingOnDutMeasurement = gatingOnDutMeasurement;
			this.UpdateCmdUI();
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000F7950 File Offset: 0x000F5B50
		private void CheckBox_CorrectLength_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)360644609;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_BA:
				num = (short)1822949376;
				switch (num2)
				{
				case 0:
					return;
				case 2:
					return;
				case 3:
					if (this.ignoringUIEvents)
					{
						num = (short)1893138432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DD;
				}
				while (!base.IsInitialized)
				{
					num = (short)944871825;
					short num3 = num;
					num = (short)171153809;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)966393856;
					if (num == 0)
					{
					}
					num = (short)849739777;
					if (num == 0)
					{
					}
					num = (short)662306818;
					num2 = (int)((IntPtr)num);
					goto IL_BA;
				}
				num = (short)2024669187;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_DD:
			bool gatingOnDutMeasurement = this.theAFR.GatingOnDutMeasurement;
			this.theAFR.ResetSelectedStandards();
			this.theAFR.GatingOnDutMeasurement = gatingOnDutMeasurement;
			this.UpdateCmdUI();
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x000F7A64 File Offset: 0x000F5C64
		private void CheckBox_BandPassMode_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1843265537;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1220739073;
					if (num == 0)
					{
					}
					num = (short)1164040416;
					short num3 = num;
					num = (short)1026021600;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4E;
					}
					goto Block_3;
				}
				case 1:
					num = (short)553582592;
					goto IL_9E;
				case 2:
					if (this.ignoringUIEvents)
					{
						num = (short)494993413;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1234436099;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.theAFR.CalRefZ0Option != CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						goto IL_148;
					}
					break;
				case 4:
					return;
				case 5:
					return;
				case 6:
					this.radiobuttonCalRefSystemZ0.IsChecked = new bool?(true);
					num = (short)892272640;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_9E;
				}
				IL_4E:
				num = (short)2112421894;
				num2 = (int)((IntPtr)num);
				continue;
				IL_9E:
				if (!base.IsInitialized)
				{
					num = (short)1124990980;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1891565570;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			num = (short)1308491776;
			if (num == 0)
			{
			}
			IL_148:
			this.UpdateCmdUI_AdvancedSetting();
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000F7BC4 File Offset: 0x000F5DC4
		private void CheckBox_BandPassMode_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)503578625;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_BA:
				num = (short)673710080;
				switch (num2)
				{
				case 0:
					return;
				case 2:
					return;
				case 3:
					if (this.ignoringUIEvents)
					{
						num = (short)1681522688;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DD;
				}
				while (!base.IsInitialized)
				{
					num = (short)1007806612;
					short num3 = num;
					num = (short)1712646292;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)78446592;
					if (num == 0)
					{
					}
					num = (short)1048707073;
					if (num == 0)
					{
					}
					num = (short)1092157442;
					num2 = (int)((IntPtr)num);
					goto IL_BA;
				}
				num = (short)1671561219;
				num2 = (int)((IntPtr)num);
			}
			return;
			IL_DD:
			this.UpdateCmdUI_AdvancedSetting();
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000F7CB4 File Offset: 0x000F5EB4
		private void CheckBox_GatingDutMeas_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)145489921;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				IL_A6:
				num = (short)1021837312;
				switch (num2)
				{
				case 0:
					goto IL_C7;
				case 2:
					return;
				case 3:
					if (this.ignoringUIEvents)
					{
						num = (short)1299316736;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_DA;
				}
				while (!base.IsInitialized)
				{
					num = (short)1539980325;
					short num3 = num;
					num = (short)1954167845;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					num = (short)136904704;
					if (num == 0)
					{
					}
					num = (short)1051328514;
					num2 = (int)((IntPtr)num);
					goto IL_A6;
				}
				num = (short)923729923;
				num2 = (int)((IntPtr)num);
			}
			IL_C7:
			num = (short)1704787969;
			if (num == 0)
			{
			}
			return;
			IL_DA:
			bool valueOrDefault = this.checkboxGatingOnDutMeasurement.IsChecked.GetValueOrDefault();
			this.theAFR.ResetSelectedStandards();
			this.theAFR.GatingOnDutMeasurement = valueOrDefault;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000F7DC8 File Offset: 0x000F5FC8
		private void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1580947121;
			short num2 = num;
			num = (short)142169777;
			switch (num2 == num)
			{
			default:
				num = (short)1034223617;
				if (num == 0)
				{
				}
				num = (short)94109696;
				num = (short)298385408;
				if (num == 0)
				{
				}
				this.theWindow.ButtonNext_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x000F7E40 File Offset: 0x000F6040
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1679360001;
			if (num == 0)
			{
			}
			num = (short)1483115609;
			short num2 = num;
			num = (short)385649753;
			switch (num2 == num)
			{
			default:
				num = (short)1305083904;
				num = (short)479264768;
				if (num == 0)
				{
				}
				this.theWindow.ButtonExit_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x000F7EB8 File Offset: 0x000F60B8
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1968242690;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
					{
						num = (short)1941504003;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					goto IL_103;
				case 3:
				{
					num = (short)1956413295;
					short num3 = num;
					num = (short)1446805359;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_103;
					case 1:
						break;
					default:
						num = (short)1790771200;
						break;
					}
					num = (short)1027735552;
					if (num == 0)
					{
					}
					this.theWindow.Button_Help_Click(501);
					num = (short)118226948;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					return;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)880082945;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1561264129;
					if (num == 0)
					{
					}
					num = (short)2030239744;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_103:
			this.theWindow.Button_Help_Click(425);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000F7FDC File Offset: 0x000F61DC
		private void t1TbSpecifiedZ0_KeyUp(object sender, KeyEventArgs e)
		{
			short num = (short)1641742336;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)614170912;
				short num3 = num;
				num = (short)1785692448;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				num = (short)1273298944;
				if (num == 0)
				{
				}
				BindingExpression bindingExpression;
				BindingExpression bindingExpression2;
				switch (num2)
				{
				default:
					if (e.Key == Key.Return)
					{
						num = (short)196608006;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					num = (short)2032533504;
					num = (short)1775370244;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
				{
					TextBox textBox;
					bindingExpression = textBox.GetBindingExpression(TextBox.TextProperty);
					break;
				}
				case 4:
					num = (short)1213399041;
					if (num == 0)
					{
					}
					bindingExpression = null;
					break;
				case 5:
					if (bindingExpression2 != null)
					{
						num = (short)46989319;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 6:
				{
					TextBox textBox = sender as TextBox;
					num = (short)309264392;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					bindingExpression2.UpdateSource();
					num = (short)1905917954;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					TextBox textBox;
					if (textBox == null)
					{
						num = (short)1149698049;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)145162243;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				bindingExpression2 = bindingExpression;
				num = (short)1848508421;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000F8158 File Offset: 0x000F6358
		private void CkBoxNPortsThrus_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)618397696;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)433516455;
					short num3 = num;
					num = (short)556199847;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4F;
					default:
						num = (short)1962409984;
						if (num == 0)
						{
							goto IL_13B;
						}
						goto IL_13B;
					}
					break;
				}
				case 1:
					return;
				case 2:
					if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA1B16)
					{
						num = (short)1120927745;
						if (num == 0)
						{
						}
						num = (short)703397892;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 3:
					return;
				case 4:
					num = (short)839122944;
					this.theAFR.IsUseStdNPortsFixture = true;
					this.theAFR.ResetSelectedStandards();
					this.UpdateCmdUI_AdvancedSetting();
					num = (short)692781059;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.theAFR.IsRunningOnPNA)
					{
						num = (short)2125660167;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 6:
					return;
				case 7:
					goto IL_4F;
				case 8:
					if (this.theAFR.Fencing)
					{
						num = (short)915144705;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_13B;
				}
				num = (short)1737359362;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4F:
				num = (short)501415944;
				num2 = (int)((IntPtr)num);
				continue;
				IL_13B:
				if (!base.IsInitialized)
				{
					num = (short)1009778694;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1272709125;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000F82FC File Offset: 0x000F64FC
		private void CkBoxNPortsThrus_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)819462146;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA1B16)
					{
						num = (short)1932656643;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					goto IL_FA;
				case 3:
				{
					num = (short)1197998080;
					num = (short)815963667;
					short num3 = num;
					num = (short)31825427;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_FA;
					default:
						num = (short)581238784;
						if (num == 0)
						{
						}
						this.theAFR.IsUseStdNPortsFixture = false;
						this.theAFR.ResetSelectedStandards();
						this.UpdateCmdUI_AdvancedSetting();
						num = (short)540606468;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1934557185;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1299513344;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_FA:
			num = (short)33619969;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000F8418 File Offset: 0x000F6618
		public void SaveUserPresetSettings()
		{
			short num = (short)1258487808;
			switch (num)
			{
			}
			for (;;)
			{
				AFRUserPreset instance = AFRUserPreset.Instance;
				bool flag = false;
				UserPresetDescribeFixture describeFixture = instance.DescribeFixture;
				num = (short)526909483;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag2;
					bool? isChecked;
					bool flag3;
					switch (num2)
					{
					case 0:
						num = (short)541065260;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (describeFixture.NumOfFixtures != 2)
						{
							num = (short)1122304049;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 2:
						if (describeFixture.UseFixturedDut != this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)421462034;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D9;
					case 3:
						describeFixture.UseThrus = flag2;
						flag = true;
						num = (short)1021968430;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 23:
					case 27:
					case 58:
						goto IL_21;
					case 5:
						if (describeFixture.CorrectLength != this.theAFR.CorrectLength)
						{
							num = (short)736559144;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_314;
					case 6:
						goto IL_15B;
					case 7:
						if (describeFixture.CorrectMatch != this.theAFR.CorrectMatch)
						{
							num = (short)636157961;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_288;
					case 8:
						goto IL_396;
					case 9:
						describeFixture.CorrectMatch = this.theAFR.CorrectMatch;
						flag = true;
						num = (short)1660354605;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (describeFixture.NumOfFixtures * 2 != this.theAFR.SelectedDifferentialMultiPortsMeasurements)
						{
							num = (short)630063159;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 11:
						describeFixture.NumOfFixtures = this.theAFR.SelectedSingleEndedMultiPortsMeasurements;
						flag = true;
						num = (short)743833623;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						num = (short)974061569;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						describeFixture.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						flag = true;
						num = (short)118751260;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (describeFixture.FixInputsOption == SignalingModes.SingleEnded)
						{
							num = (short)1688403968;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)425263114;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA)
						{
							num = (short)1052049430;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1158217729;
						if (num == 0)
						{
						}
						num = (short)1456275477;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						instance.Flush();
						num = (short)365494307;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						if (describeFixture.NumOfFixtures != 1)
						{
							num = (short)378142744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 18:
						describeFixture.UseFixturedDut = this.theAFR.GatingOnDutMeasurement;
						flag = true;
						num = (short)1961295922;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_7B;
					case 20:
						goto IL_3E3;
					case 21:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)1208811532;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)937623581;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						num = (short)308805649;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						describeFixture.NumOfFixtures = 1;
						flag = true;
						num = (short)192741403;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						describeFixture.SetSysZ = this.theAFR.DoSetSystemZ0ToCalRefZ0;
						flag = true;
						num = (short)2017263635;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (isChecked == null)
						{
							num = (short)826605610;
							num2 = (int)((IntPtr)num);
							continue;
						}
						isChecked = this.ckBoxNPortsThrus.IsChecked;
						num = (short)1292632101;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						goto IL_1A5;
					case 29:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA1B16)
						{
							num = (short)638582823;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 30:
						describeFixture.FixInputsOption = this.theAFR.FixInputsOption;
						flag = true;
						num = (short)1315241990;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						if (describeFixture.BandLimitedDevice != this.theAFR.IsBandLimitedDevice)
						{
							num = (short)1677328431;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3FA;
					case 32:
						if (describeFixture.UseThrus != flag2)
						{
							num = (short)1960181763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_271;
					case 33:
						return;
					case 34:
						goto IL_3FA;
					case 35:
						return;
					case 36:
						if (describeFixture.FixtureRefZValue != this.theAFR.SpecifiedZ0)
						{
							num = (short)1433665584;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3E3;
					case 37:
						flag3 = isChecked.Value;
						goto IL_39;
					case 38:
						if (describeFixture.CalRefZ0Option != (PresetCalRefZ0Option)this.theAFR.CalRefZ0Option)
						{
							num = (short)7536692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_396;
					case 39:
						num = (short)1706754062;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						describeFixture.CorrectLength = this.theAFR.CorrectLength;
						flag = true;
						num = (short)2133196841;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						goto IL_314;
					case 42:
						num = (short)967639097;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						if (describeFixture == null)
						{
							num = (short)563150881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)707657782;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						if (describeFixture.NumOfFixtures != this.theAFR.SelectedSingleEndedMultiPortsMeasurements)
						{
							num = (short)14942219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 45:
						goto IL_288;
					case 46:
						goto IL_271;
					case 47:
						describeFixture.BandLimitedDevice = this.theAFR.IsBandLimitedDevice;
						flag = true;
						num = (short)1609957410;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						describeFixture.FixtureRefZValue = this.theAFR.SpecifiedZ0;
						flag = true;
						num = (short)2094202900;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						describeFixture.NumOfFixtures = 2;
						flag = true;
						num = (short)809697284;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						goto IL_1D9;
					case 51:
						if (flag)
						{
							num = (short)149815312;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 52:
						goto IL_12D;
					case 53:
						if (describeFixture.AdvancedSettingsExpanded != this.expanderAdvancedSettings.IsExpanded)
						{
							num = (short)1735786509;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A5;
					case 54:
					{
						if (describeFixture.FixInputsOption == this.theAFR.FixInputsOption)
						{
							goto IL_15B;
						}
						num = (short)648469554;
						short num3 = num;
						num = (short)1424481330;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_12D;
						default:
							num = (short)741867520;
							if (num == 0)
							{
							}
							num = (short)1498480670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 55:
						describeFixture.NumOfFixtures = this.theAFR.SelectedDifferentialMultiPortsMeasurements / 2;
						flag = true;
						num = (short)1426063418;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
						if (describeFixture.SetSysZ != this.theAFR.DoSetSystemZ0ToCalRefZ0)
						{
							num = (short)1131610137;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7B;
					case 57:
						flag3 = false;
						goto IL_39;
					}
					break;
					IL_21:
					num = (short)1726218293;
					num2 = (int)((IntPtr)num);
					continue;
					IL_39:
					flag2 = flag3;
					num = (short)837615648;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7B:
					num = (short)709689395;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12D:
					int calRefZ0Option = (int)this.theAFR.CalRefZ0Option;
					describeFixture.CalRefZ0Option = (PresetCalRefZ0Option)calRefZ0Option;
					flag = true;
					num = (short)1981743112;
					num2 = (int)((IntPtr)num);
					continue;
					IL_15B:
					num = (short)430637056;
					num = (short)1141309455;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A5:
					num = (short)1260781606;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D9:
					isChecked = this.ckBoxNPortsThrus.IsChecked;
					num = (short)1253376026;
					num2 = (int)((IntPtr)num);
					continue;
					IL_271:
					num = (short)1208090680;
					num2 = (int)((IntPtr)num);
					continue;
					IL_288:
					num = (short)1866661893;
					num2 = (int)((IntPtr)num);
					continue;
					IL_314:
					num = (short)704249887;
					num2 = (int)((IntPtr)num);
					continue;
					IL_396:
					num = (short)302055431;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E3:
					num = (short)1110376450;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3FA:
					num = (short)1991573540;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x000F8D50 File Offset: 0x000F6F50
		public void LoadUserPresetSettings()
		{
			short num = (short)1855258625;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						for (;;)
						{
							this.ignoringUIEvents = true;
							UserPresetDescribeFixture describeFixture = AFRUserPreset.Instance.DescribeFixture;
							num = (short)718864395;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)1803091987;
									num2 = (int)((IntPtr)num);
									continue;
								case 1:
									if (this.theAFR.FixturesNumber != FixturesNumberOption.FixtureA1B16)
									{
										num = (short)986906624;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)207093775;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_514;
								case 3:
									this.theAFR.SelectedSingleEndedMultiPortsMeasurements = describeFixture.NumOfFixtures;
									num = (short)39845904;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
								case 23:
								case 25:
									num = (short)1008074753;
									num2 = (int)((IntPtr)num);
									continue;
								case 5:
								case 16:
								case 18:
								case 20:
								case 22:
								case 24:
								{
									this.theAFR.ResetSelectedStandards();
									this.theAFR.ResetDeembeddingSettings();
									this.UpdateCmdUI();
									this.expanderAdvancedSettings.IsExpanded = describeFixture.AdvancedSettingsExpanded;
									int calRefZ0Option = (int)describeFixture.CalRefZ0Option;
									this.theAFR.CalRefZ0Option = (CalibrationReferenceZ0Option)calRefZ0Option;
									this.theAFR.SpecifiedZ0 = describeFixture.FixtureRefZValue;
									this.theAFR.CorrectMatch = describeFixture.CorrectMatch;
									this.theAFR.CorrectLength = describeFixture.CorrectLength;
									this.theAFR.IsBandLimitedDevice = describeFixture.BandLimitedDevice;
									this.theAFR.GatingOnDutMeasurement = describeFixture.UseFixturedDut;
									this.ckBoxNPortsThrus.IsChecked = new bool?(describeFixture.UseThrus);
									this.theAFR.DoSetSystemZ0ToCalRefZ0 = describeFixture.SetSysZ;
									num = (short)616955906;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									this.theAFR.FixturesNumber = FixturesNumberOption.FixtureAB;
									num = (short)441384985;
									num2 = (int)((IntPtr)num);
									continue;
								case 7:
									this.theAFR.FixturesNumber = FixturesNumberOption.FixtureA;
									num = (short)1650130948;
									num2 = (int)((IntPtr)num);
									continue;
								case 8:
									num = (short)1005125658;
									num2 = (int)((IntPtr)num);
									continue;
								case 9:
									this.theAFR.SelectedDifferentialMultiPortsMeasurements = 8;
									num = (short)1334837272;
									num2 = (int)((IntPtr)num);
									continue;
								case 10:
									this.theAFR.SelectedDifferentialMultiPortsMeasurements = describeFixture.NumOfFixtures * 2;
									num = (short)1339162646;
									num2 = (int)((IntPtr)num);
									continue;
								case 11:
								{
									if (describeFixture == null)
									{
										num = (short)664535048;
										num2 = (int)((IntPtr)num);
										continue;
									}
									this.theAFR.FixInputsOption = describeFixture.FixInputsOption;
									int numOfFixtures = describeFixture.NumOfFixtures;
									num = (short)1911488526;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 12:
								{
									int numOfFixtures;
									if (numOfFixtures == 2)
									{
										num = (short)752353286;
										num2 = (int)((IntPtr)num);
										continue;
									}
									this.theAFR.FixturesNumber = FixturesNumberOption.FixtureA1B16;
									num = (short)2124349463;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 13:
									num = (short)1527054353;
									num2 = (int)((IntPtr)num);
									continue;
								case 14:
								{
									int numOfFixtures;
									if (numOfFixtures == 1)
									{
										num = (short)1682636807;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1437663244;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 15:
									if (this.theAFR.FixInputsOption == SignalingModes.Differential)
									{
										num = (short)1116798989;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1820196885;
									num2 = (int)((IntPtr)num);
									continue;
								case 17:
									if (this.theAFR.SupportedDifferentialMultiPortsMeasurements.Contains(describeFixture.NumOfFixtures * 2))
									{
										num = (short)1961426954;
										num2 = (int)((IntPtr)num);
										continue;
									}
									this.theAFR.SelectedDifferentialMultiPortsMeasurements = 8;
									num = (short)241631252;
									num2 = (int)((IntPtr)num);
									continue;
								case 19:
									if (this.theAFR.FixInputsOption == SignalingModes.Differential)
									{
										num = (short)1947664393;
										num2 = (int)((IntPtr)num);
										continue;
									}
									this.theAFR.SelectedSingleEndedMultiPortsMeasurements = 4;
									num = (short)1852440581;
									num2 = (int)((IntPtr)num);
									continue;
								case 21:
									if (this.theAFR.SupportedSingleEndedMultiPortsMeasurements.Contains(describeFixture.NumOfFixtures))
									{
										num = (short)704249859;
										num2 = (int)((IntPtr)num);
										continue;
									}
									this.theAFR.SelectedSingleEndedMultiPortsMeasurements = 4;
									num = (short)20185106;
									num2 = (int)((IntPtr)num);
									continue;
								case 26:
									goto IL_516;
								}
								break;
							}
						}
						IL_514:
						goto IL_520;
						IL_516:
						return;
					}
					finally
					{
						this.ignoringUIEvents = false;
					}
					IL_520:
					num = (short)1182007297;
					if (num == 0)
					{
					}
					this.UpdateCmdUI();
					num = (short)830472195;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)577461784;
					short num3 = num;
					num = (short)967138840;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1767636992;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				case 2:
					return;
				case 3:
					return;
				}
				num = (short)229179392;
				if (!base.IsInitialized)
				{
					num = (short)1419444226;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1616379904;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x0400070B RID: 1803
		private WizardWindow _window;

		// Token: 0x0400070C RID: 1804
		private bool previousSettingsLoaded;

		// Token: 0x0400070D RID: 1805
		private bool ignoringUIEvents;
	}
}
