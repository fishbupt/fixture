using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using AFR.Data;

namespace AFR.UI
{
	// Token: 0x020000F3 RID: 243
	[ComVisible(false)]
	public partial class WizardTab5 : UserControl
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x001177F4 File Offset: 0x001159F4
		private WizardWindow theWindow
		{
			get
			{
				short num = (short)445773320;
				short num2 = num;
				num = (short)1724184072;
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
					num = (short)1042153472;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1566965760;
					if (num == 0)
					{
					}
					num = (short)1086717953;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1133051904;
						this._window = (Window.GetWindow(this) as WizardWindow);
						num = (short)2089811969;
						if (num == 0)
						{
						}
						num = (short)2127626242;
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

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x001178C8 File Offset: 0x00115AC8
		private AutoFixtureRemoval theAFR
		{
			get
			{
				short num = (short)815529984;
				num = (short)1465384711;
				short num2 = num;
				num = (short)2007039751;
				switch (num2 == num)
				{
				default:
					num = (short)1425145857;
					if (num == 0)
					{
					}
					num = (short)37814272;
					if (num == 0)
					{
					}
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00002971 File Offset: 0x00000B71
		public WizardTab5()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0011793C File Offset: 0x00115B3C
		public void Selected()
		{
			short num = (short)2101346305;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.LoadPreviousSettings();
					num = (short)1614938118;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_11F;
				case 2:
					goto IL_100;
				case 3:
					goto IL_ED;
				case 4:
				{
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						goto IL_100;
					}
					num = (short)1323997330;
					short num3 = num;
					num = (short)560896146;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_ED;
					default:
						num = (short)121176064;
						if (num == 0)
						{
						}
						num = (short)1239547907;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
					if (!this.theAFR.UseStdFixturedDut)
					{
						num = (short)1065549826;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.btnBatch.IsEnabled = true;
					num = (short)45613056;
					num = (short)1640235016;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					num = (short)957677569;
					if (num == 0)
					{
					}
					break;
				case 7:
				case 8:
					goto IL_189;
				default:
					goto IL_11F;
				}
				IL_27:
				num = (short)1983643652;
				num2 = (int)((IntPtr)num);
				continue;
				IL_ED:
				num = (short)1369702405;
				num2 = (int)((IntPtr)num);
				continue;
				IL_100:
				this.btnBatch.IsEnabled = false;
				num = (short)1188691975;
				num2 = (int)((IntPtr)num);
				continue;
				IL_11F:
				if (UserSettings.Instance.Tweaks.EnableUserPreset)
				{
					goto IL_27;
				}
				num = (short)756744192;
				num2 = (int)((IntPtr)num);
			}
			IL_189:
			this.UpdateCmdUI();
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x00117AD8 File Offset: 0x00115CD8
		public void Deselected()
		{
			short num = (short)995033088;
			num = (short)1570552773;
			short num2 = num;
			num = (short)18267077;
			switch (num2 == num)
			{
			default:
				num = (short)905052161;
				if (num == 0)
				{
				}
				num = (short)1147469824;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00117B44 File Offset: 0x00115D44
		public void GoingForward()
		{
			short num = (short)1861091328;
			num = (short)1509599181;
			short num2 = num;
			num = (short)1958782925;
			switch (num2 == num)
			{
			default:
				num = (short)2086207489;
				if (num == 0)
				{
				}
				num = (short)156106752;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00117BB0 File Offset: 0x00115DB0
		public void Closing()
		{
			short num = (short)424667332;
			short num2 = num;
			num = (short)194504900;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_AB:
				if (!this.previousSettingsLoaded)
				{
					return;
				}
				num = (short)1724448768;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)1338638336;
				if (num == 0)
				{
				}
				num = (short)787873793;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = (short)633733120;
					num = (short)1556938753;
					if (num == 0)
					{
					}
					this.SaveSettings();
					num = (short)1898774530;
					num3 = (int)((IntPtr)num);
					break;
				default:
					goto IL_AB;
				case 2:
					return;
				}
			}
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00117C70 File Offset: 0x00115E70
		private void LoadPreviousSettings()
		{
			short num;
			for (;;)
			{
				num = (short)32571393;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_53;
					case 2:
						goto IL_B0;
					}
					if (this.previousSettingsLoaded)
					{
						num = (short)1809973248;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)2125398018;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_53:
				num = (short)845128873;
				short num3 = num;
				num = (short)967419049;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_84;
				}
			}
			IL_84:
			num = (short)566034433;
			if (num == 0)
			{
			}
			num = (short)1971453952;
			num = (short)1170735104;
			if (num == 0)
			{
			}
			return;
			IL_B0:
			try
			{
				for (;;)
				{
					UserSettingsSaveFixture saveFixture = UserSettings.Instance.SaveFixture;
					this.theAFR.FixtureFileFolder = saveFixture.FixtureFilesFolder;
					this.theAFR.FixtureFileBaseName = saveFixture.FixtureFilesBaseName;
					this.theAFR.FixtureFileType = DataFileTypes.TouchStone;
					num = (short)1813643264;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
							{
								num = (short)414187523;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.theAFR.FixtureFilePortOrientation = FixtureFilePortOrientationOption.PNA;
							num = (short)1926627332;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_18C;
						case 2:
						case 4:
							num = (short)801832961;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							this.theAFR.FixtureFilePortOrientation = FixtureFilePortOrientationOption.PLTS;
							num = (short)1084096514;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_18C:;
			}
			catch
			{
			}
			finally
			{
				this.previousSettingsLoaded = true;
			}
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00117E34 File Offset: 0x00116034
		private void SaveSettings()
		{
			short num;
			try
			{
				for (;;)
				{
					UserSettings instance = UserSettings.Instance;
					UserSettingsSaveFixture saveFixture = instance.SaveFixture;
					bool flag = false;
					num = (short)1379074048;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.FixtureFileFolder != saveFixture.FixtureFilesFolder)
							{
								num = (short)507510786;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_A2;
						case 1:
							instance.Flush();
							num = (short)185794567;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							saveFixture.FixtureFilesFolder = this.theAFR.FixtureFileFolder;
							flag = true;
							num = (short)1407607356;
							short num3 = num;
							num = (short)863134268;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)410648576;
								if (num == 0)
								{
								}
								num = (short)1037172739;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_A2;
						case 4:
							goto IL_1B5;
						case 5:
							saveFixture.FixtureFilesBaseName = this.theAFR.FixtureFileBaseName;
							flag = true;
							num = (short)951844870;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_34;
						case 7:
							goto IL_63;
						case 8:
							if (flag)
							{
								num = (short)38076417;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_63;
						case 9:
							if (this.theAFR.FixtureFileBaseName != saveFixture.FixtureFilesBaseName)
							{
								num = (short)1765146629;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_34;
						}
						break;
						IL_34:
						num = (short)378863624;
						num2 = (int)((IntPtr)num);
						continue;
						IL_63:
						num = (short)603914244;
						num2 = (int)((IntPtr)num);
						continue;
						IL_A2:
						num = (short)2051080201;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1B5:;
			}
			catch
			{
			}
			num = (short)1370882048;
			num = (short)1664090113;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00118034 File Offset: 0x00116234
		private void UpdateCmdUI()
		{
			short num = (short)1739194368;
			if (!base.IsInitialized)
			{
				for (;;)
				{
					num = (short)291079738;
					short num2 = num;
					num = (short)1888192058;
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
				num = (short)1319370753;
				if (num == 0)
				{
				}
				num = (short)555417600;
				if (num == 0)
				{
				}
				return;
			}
			this.UpdateCmdUI_MakeS4pUsingS2p();
			this.UpdateCmdUI_PortsOrientation();
			this.UpdateCmdUI_NoteText();
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x001180B8 File Offset: 0x001162B8
		private void UpdateCmdUI_MakeS4pUsingS2p()
		{
			short num;
			for (;;)
			{
				bool flag = false;
				num = (short)659161090;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 1:
					case 7:
						goto IL_42;
					case 2:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)1352007683;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42;
					case 3:
						num = (short)853999625;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						flag = true;
						num = (short)409010177;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						flag = true;
						num = (short)1660485632;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)1097400325;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2136080397;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (flag)
						{
							num = (short)958201856;
							num = (short)65404939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21D;
					case 9:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA)
						{
							num = (short)1919418372;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)750387206;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						num = (short)504396640;
						short num3 = num;
						num = (short)2000124768;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)967639040;
							if (num == 0)
							{
							}
							num = (short)1966407692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
						goto IL_23B;
					case 12:
						if (this.theAFR.GetAllMeasuringFixturesNames().Length == 4)
						{
							num = (short)568983566;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42;
					case 13:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA1B16)
						{
							num = (short)1182990346;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42;
					case 14:
						flag = true;
						num = (short)1793523719;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_42:
					num = (short)190906376;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_21D:
			num = (short)1458569217;
			if (num == 0)
			{
			}
			this.checkBoxMake4PortFixture.Visibility = Visibility.Collapsed;
			return;
			IL_23B:
			this.checkBoxMake4PortFixture.Visibility = Visibility.Visible;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0011830C File Offset: 0x0011650C
		private void UpdateCmdUI_PortsOrientation()
		{
			short num = (short)602865664;
			num = (short)1087242241;
			if (num == 0)
			{
			}
			if (!base.IsInitialized)
			{
				for (;;)
				{
					num = (short)146115465;
					short num2 = num;
					num = (short)737381257;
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
				num = (short)265420800;
				if (num == 0)
				{
				}
				return;
			}
			this.illusPortOrientation.IsSingleEnded = this.theAFR.IsSingleEnded;
			this.illusPortOrientation.IsOnePort = this.theAFR.IsOnlyOneFixture;
			this.illusPortOrientation.CorrectMatch = this.theAFR.CorrectMatch;
			this.illusPortOrientation.CorrectLength = this.theAFR.CorrectLength;
			this.illusPortOrientation.PortOrientation = this.theAFR.FixtureFilePortOrientation;
			this.illusPortOrientation.Update();
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x001183F8 File Offset: 0x001165F8
		private void UpdateCmdUI_NoteText()
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)1503592450;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)775684099;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F5;
					case 1:
						goto IL_10F;
					case 3:
						goto IL_12C;
					}
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)1214447617;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.textblockBaseFileName.Text = "with a base file name:";
						this.textblockNote.Visibility = Visibility.Visible;
						num = (short)1762225472;
						short num3 = num;
						num = (short)1138978112;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1617887232;
							if (num == 0)
							{
							}
							num = (short)1656619009;
							if (num == 0)
							{
							}
							num = (short)242548736;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
			}
			IL_F5:
			num = (short)572653568;
			this.textblockNote.Text = "Note: Suffix 'A1', 'B1', 'A2', 'B2' and etc. will be appended to the base file name for the fixtures.";
			return;
			IL_10F:
			this.textblockBaseFileName.Text = "with a file name:";
			this.textblockNote.Visibility = Visibility.Hidden;
			return;
			IL_12C:
			this.textblockNote.Text = "Note: Suffix '1' and '2' will be appended to the base file name for the two fixtures.";
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00118544 File Offset: 0x00116744
		private void RadioButton_PLTSFormat_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1525809152;
			if (!base.IsInitialized)
			{
				for (;;)
				{
					num = (short)1838550824;
					short num2 = num;
					num = (short)1989087016;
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
				num = (short)2078867457;
				if (num == 0)
				{
				}
				num = (short)1074200576;
				if (num == 0)
				{
				}
				return;
			}
			this.UpdateCmdUI_PortsOrientation();
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x001185BC File Offset: 0x001167BC
		private void RadioButton_PNAFormat_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)543621120;
			if (!base.IsInitialized)
			{
				for (;;)
				{
					num = (short)501832046;
					short num2 = num;
					num = (short)985422190;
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
				num = (short)585039873;
				if (num == 0)
				{
				}
				num = (short)1761607680;
				if (num == 0)
				{
				}
				return;
			}
			this.UpdateCmdUI_PortsOrientation();
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00118634 File Offset: 0x00116834
		private void RadioButton_ADSFormat_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1745027072;
			if (!base.IsInitialized)
			{
				for (;;)
				{
					num = (short)2104229889;
					if (num != 0)
					{
					}
					num = (short)1522978944;
					short num2 = num;
					num = (short)1965871232;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				num = (short)1099169792;
				if (num == 0)
				{
				}
				return;
			}
			this.UpdateCmdUI_PortsOrientation();
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x001186B4 File Offset: 0x001168B4
		private void Browse_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1688731648;
				switch (num)
				{
				default:
				{
					num = (short)384303104;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text;
						string directoryName;
						switch (num2)
						{
						case 0:
							goto IL_1E3;
						case 1:
							goto IL_2B3;
						case 2:
							num = (short)45023237;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (text.EndsWith("_2"))
							{
								num = (short)1359937546;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_125;
						case 4:
							MessageBoxEx.Show(this.theWindow, "Please characterize your fixture first.", "Save Fixture File", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							num = (short)1406468104;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_2B5;
						case 6:
							goto IL_125;
						case 7:
							num = (short)938737667;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							num = (short)2114810873;
							short num3 = num;
							num = (short)1081963513;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_33;
							}
							goto Block_4;
						}
						case 9:
						{
							string empty;
							if (string.IsNullOrWhiteSpace(empty))
							{
								num = (short)247463938;
								num2 = (int)((IntPtr)num);
								continue;
							}
							directoryName = Path.GetDirectoryName(empty);
							text = Path.GetFileNameWithoutExtension(empty);
							text = text.Trim();
							num = (short)1349255179;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 10:
							goto IL_58;
						case 11:
							break;
						default:
							goto IL_1E3;
						}
						IL_33:
						if (!text.EndsWith("_1"))
						{
							num = (short)460914695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IL_58:
						text = text.TrimEnd(new char[]
						{
							'_',
							'1',
							'2'
						});
						num = (short)867172358;
						num2 = (int)((IntPtr)num);
						continue;
						IL_125:
						this.theAFR.FixtureFileFolder = directoryName;
						this.theAFR.FixtureFileBaseName = text;
						FDYDataFormats fixtureFileDataFmt;
						this.theAFR.FixtureFileDataFmt = fixtureFileDataFmt;
						num = (short)232390657;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1E3:
						if (this.theAFR.Worker == null)
						{
							num = (short)2112290820;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)748945409;
							if (num == 0)
							{
							}
							string fixtureFileExtension = this.theAFR.Worker.GetFixtureFileExtension();
							string filter = string.Format("Fixture File|*{0}", fixtureFileExtension);
							string empty = string.Empty;
							fixtureFileDataFmt = this.theAFR.FixtureFileDataFmt;
							this.theWindow.SaveSParamFile("Save Fixture File", this.theAFR.FixtureFileBaseName, fixtureFileExtension, filter, out empty, ref fixtureFileDataFmt);
							num = (short)920977417;
							num2 = (int)((IntPtr)num);
						}
					}
					Block_4:
					goto IL_2B7;
					IL_2B3:
					IL_2B5:
					break;
					IL_2B7:
					num = (short)1422589952;
					if (num == 0)
					{
					}
					break;
				}
				}
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Browse fixture file name failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1541931008;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x001189EC File Offset: 0x00116BEC
		private void Button_KeyPad_Click(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				for (;;)
				{
					num = (short)758841345;
					if (num != 0)
					{
					}
					WndKeyPad wndKeyPad = new WndKeyPad(this.theAFR.FixtureFileBaseName);
					wndKeyPad.Owner = Window.GetWindow(this);
					wndKeyPad.WindowStartupLocation = WindowStartupLocation.CenterOwner;
					bool? flag = wndKeyPad.ShowDialog();
					num = (short)1998192641;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.theAFR.FixtureFileBaseName = wndKeyPad.theText;
							num = (short)354746370;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (flag.GetValueOrDefault())
							{
								num = (short)1038811136;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return;
						case 2:
							goto IL_B0;
						}
						break;
					}
				}
				IL_B0:
				num = (short)348387183;
				short num3 = num;
				num = (short)1597831023;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_E1;
				}
			}
			IL_E1:
			num = (short)759365632;
			num = (short)1160249344;
			if (num == 0)
			{
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00118AF4 File Offset: 0x00116CF4
		private void SaveFixtureFiles_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1809186816;
			switch (num)
			{
			default:
			{
				num = (short)635240460;
				int num2 = (int)((IntPtr)num);
				int num3;
				int num4;
				StringBuilder stringBuilder;
				for (;;)
				{
					string[] array;
					int num5;
					switch (num2)
					{
					case 0:
						num3 += (array.Length - 2) * 18;
						num = (short)1590099990;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						string value;
						if (!string.IsNullOrWhiteSpace(value))
						{
							num = (short)483328023;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BA;
					}
					case 2:
						if (this.theAFR.FixtureFilesExist())
						{
							num = (short)1511718939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F7;
					case 3:
						goto IL_5E6;
					case 4:
						if (this.theAFR.NeedReCharacterize)
						{
							num = (short)1134690315;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1772355610;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (array.Length > 2)
						{
							num = (short)1268383745;
							if (num == 0)
							{
							}
							num = (short)56819712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21F;
					case 6:
						num = (short)1789067277;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num4 = 740;
						num3 = 188;
						num = (short)409075717;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this.theAFR.FixtureFileType == DataFileTypes.TouchStone)
						{
							num = (short)2097610777;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_16A;
					case 9:
						num = (short)675610632;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						string[] array2;
						if (num5 >= array2.Length)
						{
							num = (short)522977287;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string value = array2[num5];
						num = (short)346161153;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						goto IL_58C;
					case 12:
						goto IL_3BD;
					case 13:
						goto IL_39F;
					case 14:
						return;
					case 15:
						try
						{
							base.Cursor = Cursors.Wait;
							array = this.theAFR.SaveFixtureFiles();
							goto IL_575;
						}
						catch (Exception ex)
						{
							MessageBoxEx.Show(Window.GetWindow(this), ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							goto IL_575;
						}
						finally
						{
							base.Cursor = Cursors.Arrow;
						}
						goto IL_39F;
						IL_575:
						num = (short)1206059024;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (array != null)
						{
							num = (short)1453195270;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B9;
					case 17:
						return;
					case 18:
						num = (short)153878532;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (MessageBoxEx.Show(Window.GetWindow(this), "Fixture file already exists. Do you want to replace it?", "AFR Save Fixture", MessageBoxButton.YesNo, MessageBoxImage.Question, -1.0, -1.0) != MessageBoxResult.Yes)
						{
							num = (short)721682449;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2F7;
					case 20:
					{
						num = (short)30463649;
						short num6 = num;
						num = (short)1751111329;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1319698432;
							if (num == 0)
							{
							}
							stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("Fixture files have been saved to:");
							stringBuilder.AppendLine("");
							string[] array2 = array;
							num5 = 0;
							num = (short)4456469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 21:
					case 29:
						num = (short)1896939530;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_21F;
					case 23:
					{
						num = (short)1067646976;
						string value;
						stringBuilder.AppendLine(value);
						num = (short)386072607;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						num3 = 640;
						num = (short)207486979;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)1680801820;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (!this.theAFR.Worker.PortZSameAsSystemZ0ForAllPorts)
						{
							num = (short)1979187209;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_16A;
					case 27:
						num = (short)190119955;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						WndTransPortZBeforeSaveFixtureFiles wndTransPortZBeforeSaveFixtureFiles = new WndTransPortZBeforeSaveFixtureFiles(Window.GetWindow(this));
						wndTransPortZBeforeSaveFixtureFiles.ShowDialog();
						MessageBoxResult choice = wndTransPortZBeforeSaveFixtureFiles.Choice;
						if (choice == MessageBoxResult.Yes)
						{
							this.theAFR.Worker.NormalizePortZWhenSavingFixtureFiles = true;
						}
						else
						{
							this.theAFR.Worker.NormalizePortZWhenSavingFixtureFiles = false;
						}
						if (choice == MessageBoxResult.Cancel)
						{
							num = (short)3538958;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_16A;
					}
					case 30:
						if (num3 > 640)
						{
							num = (short)166723608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5E6;
					case 31:
						goto IL_BA;
					default:
						goto IL_3BD;
					}
					IL_C0:
					num = (short)285933597;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BA:
					num5++;
					goto IL_C0;
					IL_16A:
					num = (short)2065563650;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21F:
					num = (short)250347550;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2F7:
					array = null;
					num = (short)806420495;
					num2 = (int)((IntPtr)num);
					continue;
					IL_39F:
					if (array.Length != 0)
					{
						num = (short)459931668;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5B9;
					IL_3BD:
					if (this.theAFR.Worker == null)
					{
						break;
					}
					num = (short)768344082;
					num2 = (int)((IntPtr)num);
				}
				IL_58C:
				MessageBoxEx.Show(this.theWindow, "Please characterize your fixture first.", "Save Fixture File", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
				return;
				IL_5B9:
				MessageBoxEx.Show(Window.GetWindow(this), "Save fixture files failed.", "AFR Save Fixture", MessageBoxButton.OK, MessageBoxImage.Hand, -1.0, -1.0);
				return;
				IL_5E6:
				MessageBoxEx.Show(Window.GetWindow(this), stringBuilder.ToString(), "AFR Save Fixture", MessageBoxButton.OK, MessageBoxImage.Asterisk, (double)num4, (double)num3);
				return;
			}
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00119124 File Offset: 0x00117324
		private void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1427767296;
			num = (short)487828114;
			short num2 = num;
			num = (short)352758418;
			switch (num2 == num)
			{
			default:
				num = (short)1018822657;
				if (num == 0)
				{
				}
				num = (short)1098776576;
				if (num == 0)
				{
				}
				this.theWindow.ButtonBack_Click(sender, e);
				return;
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0011919C File Offset: 0x0011739C
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1611923456;
			num = (short)1944481712;
			short num2 = num;
			num = (short)1805545392;
			switch (num2 == num)
			{
			default:
				num = (short)1163395073;
				if (num == 0)
				{
				}
				num = (short)1739259904;
				if (num == 0)
				{
				}
				this.theWindow.ButtonExit_Click(sender, e);
				return;
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00119214 File Offset: 0x00117414
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)546373632;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1047330817;
					if (num == 0)
					{
					}
					break;
				case 1:
				{
					num = (short)621012550;
					short num3 = num;
					num = (short)1190258246;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_109;
					default:
						num = (short)256573440;
						if (num == 0)
						{
						}
						num = (short)1528954880;
						this.theWindow.Button_Help_Click(505);
						num = (short)859176962;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					return;
				case 3:
					goto IL_109;
				case 4:
					if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
					{
						num = (short)1776222209;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)1041235971;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)340852740;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_109:
			this.theWindow.Button_Help_Click(429);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0011933C File Offset: 0x0011753C
		public void SaveUserPresetSettings()
		{
			short num = (short)1814167552;
			switch (num)
			{
			}
			for (;;)
			{
				AFRUserPreset instance = AFRUserPreset.Instance;
				bool flag = false;
				UserPresetSaveFixture saveFixture = instance.SaveFixture;
				AFRWorker worker = this.theAFR.Worker;
				DataFileTypes fixtureFileType = this.theAFR.FixtureFileType;
				num = (short)1385758725;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)398492519;
					short num3 = num;
					num = (short)783909735;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_38;
					default:
						goto IL_38;
					}
					IL_21:
					num = (short)1796603933;
					num2 = (int)((IntPtr)num);
					continue;
					IL_38:
					num = (short)1392050176;
					if (num == 0)
					{
					}
					FixtureFilePortOrientationOption fixtureFilePortOrientation;
					switch (num2)
					{
					case 0:
						saveFixture.FixtureFileFolder = this.theAFR.FixtureFileFolder;
						flag = true;
						goto IL_21;
					case 1:
						if (saveFixture.SaveFileType != PresetDataFileTypes.TouchStone)
						{
							num = (short)1190723618;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_524;
					case 2:
						if (saveFixture.SaveFileType != PresetDataFileTypes.TouchStone2)
						{
							num = (short)1873608735;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_524;
					case 3:
						return;
					case 4:
						goto IL_3D1;
					case 5:
						switch (fixtureFileType)
						{
						case DataFileTypes.TouchStone:
							num = (short)265748481;
							num2 = (int)((IntPtr)num);
							continue;
						case DataFileTypes.TouchStone2:
							num = (short)1012989954;
							num2 = (int)((IntPtr)num);
							continue;
						case DataFileTypes.Citifile:
							num = (short)1933377544;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)467599392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 6:
						goto IL_35B;
					case 7:
						saveFixture.FixtureFileBaseName = this.theAFR.FixtureFileBaseName;
						flag = true;
						num = (short)216924164;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (saveFixture.SaveFileType != PresetDataFileTypes.Citifile)
						{
							num = (short)911671313;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_524;
					case 9:
						switch (fixtureFilePortOrientation)
						{
						case FixtureFilePortOrientationOption.PLTS:
							num = (short)1532755979;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureFilePortOrientationOption.PNA:
							num = (short)1882652698;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureFilePortOrientationOption.ADS:
							num = (short)1695678486;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)2058223641;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 10:
						saveFixture.SaveFilePortsOrient = PresetFixturePortOrientation.PNA;
						flag = true;
						num = (short)723779584;
						num = (short)1310130196;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (saveFixture.SaveFilePortsOrient != PresetFixturePortOrientation.PLTS)
						{
							num = (short)859504667;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47C;
					case 12:
						if (flag)
						{
							num = (short)735510556;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 13:
					case 14:
					case 19:
					case 35:
						goto IL_524;
					case 15:
						saveFixture.Make4pFrom2pData = this.theAFR.Make4PortFixtureFrom2PortCharacterization;
						flag = true;
						num = (short)1866989574;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					case 20:
					case 21:
					case 30:
						goto IL_47C;
					case 17:
						saveFixture.SaveFileType = PresetDataFileTypes.Citifile;
						flag = true;
						num = (short)1024393230;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						num = (short)1388183553;
						if (num == 0)
						{
						}
						if (saveFixture.Make4pFrom2pData != this.theAFR.Make4PortFixtureFrom2PortCharacterization)
						{
							num = (short)489947151;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35B;
					case 22:
						if (saveFixture.SaveFilePortsOrient != PresetFixturePortOrientation.ADS)
						{
							num = (short)824901656;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47C;
					case 23:
						if (saveFixture.FixtureFileBaseName != this.theAFR.FixtureFileBaseName)
						{
							num = (short)1260650503;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3D1;
					case 24:
						saveFixture.SaveFilePortsOrient = PresetFixturePortOrientation.ADS;
						flag = true;
						num = (short)715587614;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)912982037;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (saveFixture.SaveFilePortsOrient != PresetFixturePortOrientation.PNA)
						{
							num = (short)1237450762;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47C;
					case 27:
						saveFixture.SaveFilePortsOrient = PresetFixturePortOrientation.PLTS;
						flag = true;
						num = (short)1159528464;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						instance.Flush();
						num = (short)36634627;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						goto IL_4F3;
					case 31:
						saveFixture.SaveFileType = PresetDataFileTypes.TouchStone2;
						flag = true;
						num = (short)206569507;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num = (short)1927544845;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						if (saveFixture.FixtureFileFolder != this.theAFR.FixtureFileFolder)
						{
							num = (short)1426194432;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4F3;
					case 34:
						saveFixture.SaveFileType = PresetDataFileTypes.TouchStone;
						flag = true;
						num = (short)1077805075;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_35B:
					fixtureFilePortOrientation = this.theAFR.FixtureFilePortOrientation;
					num = (short)911998985;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3D1:
					num = (short)801505292;
					num2 = (int)((IntPtr)num);
					continue;
					IL_47C:
					num = (short)575275041;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4F3:
					num = (short)341377047;
					num2 = (int)((IntPtr)num);
					continue;
					IL_524:
					num = (short)1075314706;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x001198F0 File Offset: 0x00117AF0
		public void LoadUserPresetSettings()
		{
			UserPresetSaveFixture saveFixture;
			for (;;)
			{
				saveFixture = AFRUserPreset.Instance.SaveFixture;
				PresetDataFileTypes saveFileType = saveFixture.SaveFileType;
				short num = (short)1363738632;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						PresetFixturePortOrientation saveFilePortsOrient;
						switch (saveFilePortsOrient)
						{
						case PresetFixturePortOrientation.PLTS:
							this.theAFR.FixtureFilePortOrientation = FixtureFilePortOrientationOption.PLTS;
							num = (short)1754791937;
							num2 = (int)((IntPtr)num);
							continue;
						case PresetFixturePortOrientation.PNA:
							this.theAFR.FixtureFilePortOrientation = FixtureFilePortOrientationOption.PNA;
							num = (short)13697033;
							num2 = (int)((IntPtr)num);
							continue;
						case PresetFixturePortOrientation.ADS:
							this.theAFR.FixtureFilePortOrientation = FixtureFilePortOrientationOption.ADS;
							num = (short)1662255109;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1925382147;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
					case 2:
					case 5:
					case 9:
						goto IL_225;
					case 3:
						num = (short)769392641;
						if (num == 0)
						{
						}
						num = (short)1172307970;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 6:
					case 7:
					case 10:
					{
						this.theAFR.Make4PortFixtureFrom2PortCharacterization = saveFixture.Make4pFrom2pData;
						PresetFixturePortOrientation saveFilePortsOrient = saveFixture.SaveFilePortsOrient;
						num = (short)406716416;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						switch (saveFileType)
						{
						case PresetDataFileTypes.TouchStone:
						{
							num = (short)312391917;
							short num3 = num;
							num = (short)1009039597;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)290717696;
								if (num == 0)
								{
								}
								this.theAFR.FixtureFileType = DataFileTypes.TouchStone;
								num = (short)1849491463;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case PresetDataFileTypes.TouchStone2:
							break;
						case PresetDataFileTypes.Citifile:
							this.theAFR.FixtureFileType = DataFileTypes.Citifile;
							num = (short)1696202762;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)249167883;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)606142464;
						this.theAFR.FixtureFileType = DataFileTypes.TouchStone2;
						num = (short)1759051780;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)675872774;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_225:
			this.theAFR.FixtureFileFolder = saveFixture.FixtureFileFolder;
			this.theAFR.FixtureFileBaseName = saveFixture.FixtureFileBaseName;
			this.UpdateCmdUI();
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00119B4C File Offset: 0x00117D4C
		private void ButtonBatch_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2137409553;
			short num2 = num;
			num = (short)1916160017;
			switch (num2 == num)
			{
			default:
				num = (short)2115502080;
				break;
			case true:
				break;
			}
			num = (short)840368129;
			if (num == 0)
			{
			}
			num = (short)1654980608;
			if (num == 0)
			{
			}
			this.theWindow.ButtonNext_Click(sender, e);
		}

		// Token: 0x040007DE RID: 2014
		private WizardWindow _window;

		// Token: 0x040007DF RID: 2015
		private bool previousSettingsLoaded;
	}
}
