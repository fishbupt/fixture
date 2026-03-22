using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000EB RID: 235
	[ComVisible(false)]
	public partial class WizardTab2 : UserControl
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x000F97E0 File Offset: 0x000F79E0
		private WizardWindow theWindow
		{
			get
			{
				short num = (short)1989634923;
				short num2 = num;
				num = (short)788425579;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_C0;
				case 1:
					break;
				default:
					num = (short)675020800;
					break;
				}
				num = (short)1462829057;
				if (num == 0)
				{
				}
				num = (short)1941831680;
				if (num == 0)
				{
				}
				num = (short)1462632448;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 1:
						goto IL_C0;
					case 2:
						this._window = (Window.GetWindow(this) as WizardWindow);
						num = (short)1695285249;
						num3 = (int)((IntPtr)num);
						continue;
					}
					if (this._window != null)
					{
						break;
					}
					num = (short)161742850;
					num3 = (int)((IntPtr)num);
				}
				IL_C0:
				return this._window;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x000F98B4 File Offset: 0x000F7AB4
		private AutoFixtureRemoval theAFR
		{
			get
			{
				short num = (short)2071789569;
				if (num == 0)
				{
				}
				num = (short)388814331;
				short num2 = num;
				num = (short)149149179;
				switch (num2 == num)
				{
				default:
					num = (short)261292032;
					num = (short)766771200;
					if (num == 0)
					{
					}
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x000028CA File Offset: 0x00000ACA
		public WizardTab2()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x000F9928 File Offset: 0x000F7B28
		public void Selected()
		{
			short num = (short)1763952430;
			short num2 = num;
			num = (short)1483654958;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_BE;
			case 1:
				break;
			default:
				num = (short)240713728;
				break;
			}
			num = (short)824901632;
			if (num == 0)
			{
			}
			num = (short)1157038080;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 1:
					goto IL_BE;
				case 2:
					this.LoadPreviousSettings();
					num = (short)314114049;
					num3 = (int)((IntPtr)num);
					continue;
				}
				num = (short)163119105;
				if (num == 0)
				{
				}
				if (UserSettings.Instance.Tweaks.EnableUserPreset)
				{
					break;
				}
				num = (short)1453981698;
				num3 = (int)((IntPtr)num);
			}
			IL_BE:
			this.theAFR.ValidateSelectedStandards();
			this.UpdateCmdUI();
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x000F9A04 File Offset: 0x000F7C04
		public void Deselected()
		{
			short num = (short)470242437;
			short num2 = num;
			num = (short)1320768645;
			switch (num2 == num)
			{
			default:
				num = (short)1775763457;
				if (num == 0)
				{
				}
				num = (short)752812032;
				num = (short)925761536;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000F9A70 File Offset: 0x000F7C70
		public void GoingForward()
		{
			short num = (short)1950627712;
			short num2 = num;
			num = (short)564868992;
			switch (num2 == num)
			{
			default:
				num = (short)1993146369;
				if (num == 0)
				{
				}
				num = (short)914817024;
				num = (short)1227554816;
				if (num == 0)
				{
				}
				this.theAFR.ValidateSelectedStandards();
				return;
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x000F9AE4 File Offset: 0x000F7CE4
		public void Closing()
		{
			short num = (short)1168834561;
			if (num == 0)
			{
			}
			num = (short)1154785765;
			short num2 = num;
			num = (short)1035968997;
			switch (num2 == num)
			{
			default:
				num = (short)1876885504;
				num = (short)476381184;
				if (num == 0)
				{
				}
				this.SaveSettings();
				return;
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000F9B54 File Offset: 0x000F7D54
		private void LoadPreviousSettings()
		{
			short num;
			for (;;)
			{
				num = (short)363986945;
				if (num == 0)
				{
				}
				num = (short)99418112;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_A3;
					case 2:
						goto IL_64;
					}
					if (this.previousSettingsLoaded)
					{
						num = (short)126418946;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1823014913;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_64:
				num = (short)1196818432;
				num = (short)322176495;
				short num3 = num;
				num = (short)555353583;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_173;
			IL_A3:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					num = (short)802619394;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 4:
							num = (short)54132739;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							UserSettingsSpecifyStandards specifyStandards = UserSettings.Instance.SpecifyStandards;
							this.expanderAdvancedSettings.IsExpanded = specifyStandards.AdvancedSettingsExpanded;
							num = (short)683540484;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
							{
								num = (short)439681025;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.expanderAdvancedSettings.IsExpanded = false;
							num = (short)1903427584;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_15E;
						}
						break;
					}
				}
				IL_15E:;
			}
			catch
			{
			}
			finally
			{
				this.previousSettingsLoaded = true;
				this._ignoreUIEvents = false;
			}
			return;
			IL_173:
			num = (short)1069285376;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000F9D04 File Offset: 0x000F7F04
		private void SaveSettings()
		{
			short num;
			try
			{
				num = (short)1248919552;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)116770512;
					short num3 = num;
					num = (short)2000996048;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_189;
					}
					num = (short)2105999360;
					if (num == 0)
					{
					}
					switch (num2)
					{
					default:
						if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
						{
							num = (short)1708851206;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 1:
					{
						UserSettingsSpecifyStandards specifyStandards;
						if (specifyStandards.AdvancedSettingsExpanded != this.expanderAdvancedSettings.IsExpanded)
						{
							num = (short)1603993603;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_142;
					}
					case 2:
					{
						bool flag;
						if (flag)
						{
							num = (short)1177747460;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
					{
						UserSettingsSpecifyStandards specifyStandards;
						specifyStandards.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						bool flag = true;
						num = (short)679149576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						num = (short)1052114945;
						if (num == 0)
						{
						}
						UserSettings instance;
						instance.Flush();
						num = (short)2038104069;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						break;
					case 6:
					{
						UserSettings instance = UserSettings.Instance;
						UserSettingsSpecifyStandards specifyStandards = instance.SpecifyStandards;
						bool flag = false;
						num = (short)16252929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_189;
					case 8:
						goto IL_142;
					}
					num = (short)155189255;
					num2 = (int)((IntPtr)num);
					continue;
					IL_142:
					num = (short)1569652738;
					num2 = (int)((IntPtr)num);
				}
				IL_189:;
			}
			catch
			{
			}
			num = (short)460259328;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000F9EC4 File Offset: 0x000F80C4
		private void UpdateCmdUI()
		{
			short num = (short)990657702;
			short num2 = num;
			num = (short)2127445158;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)750321664;
				if (num == 0)
				{
				}
				num = (short)1640169473;
				if (num == 0)
				{
				}
				num = (short)755630080;
				bool ignoreUIEvents = this._ignoreUIEvents;
				try
				{
					this._ignoreUIEvents = true;
					this.UpdateCmdUI_FixtureAB();
					this.UpdateCMDUI_NPorts();
				}
				finally
				{
					this._ignoreUIEvents = ignoreUIEvents;
				}
				break;
			}
			}
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000F9F64 File Offset: 0x000F8164
		private void UpdateCmdUI_FixtureAB()
		{
			short num = (short)1210056715;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					break;
				case 1:
					if (this.stackpanelFixtureAReflects.Visibility == Visibility.Visible)
					{
						num = (short)2083455001;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_244;
				case 2:
					goto IL_58C;
				case 3:
					num = (short)1361313800;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (this.theAFR.CorrectLength)
					{
						num = (short)666304544;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_408;
				case 5:
					if (this.theAFR.CorrectMatch)
					{
						num = (short)776667176;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_FB;
				case 6:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
					{
						num = (short)1069940750;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)512753713;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					this.checkbox2ndThru.IsChecked = new bool?(this.theAFR.UseStdSecond2XThru);
					num = (short)599392283;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (this.theAFR.UseStdFixturedDut)
					{
						num = (short)458293274;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelFixtureAReflects.Visibility = Visibility.Visible;
					num = (short)441516076;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)1489502241;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.illusStdFixtureDut.IsOnePort = false;
					num = (short)1082327093;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)936902695;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_978;
				case 12:
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)61472827;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_14A;
				case 13:
				case 53:
					this.illusStdFixtureDut.Update();
					num = (short)2072444929;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					goto IL_C9E;
				case 15:
					goto IL_1D5;
				case 16:
					num = (short)1762983953;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					if (this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures)
					{
						num = (short)1488977930;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2D5;
				case 18:
					this.checkboxOpenFixtureB.IsChecked = new bool?(this.theAFR.UseStdOpenFixtureB);
					this.checkboxShortFixtureB.IsChecked = new bool?(this.theAFR.UseStdShortFixtureB);
					num = (short)1788674048;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					this.illusStdFixtureDut.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureDut.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusStdFixtureDut.CorrectLength = this.theAFR.CorrectLength;
					this.illusStdFixtureDut.IsAAPrime = true;
					num = (short)1123090441;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
				case 45:
				case 47:
					goto IL_2D5;
				case 21:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)1478950915;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.illusStd2XThru.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStd2XThru.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusStd2XThru.CorrectLength = this.theAFR.CorrectLength;
					this.illusStd2XThru.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
					this.illusStd2XThru.IsAAPrime = this.theAFR.UseStdSecond2XThru;
					this.illusStd2XThru.Update();
					this.illusStdFixtureBTB.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureBTB.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusStdFixtureBTB.CorrectLength = this.theAFR.CorrectLength;
					this.illusStdFixtureBTB.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
					this.illusStdFixtureBTB.Update();
					this.illusStdFixtureDut.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureDut.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusStdFixtureDut.CorrectLength = this.theAFR.CorrectLength;
					this.illusStdFixtureDut.Update();
					this.illusStdFixtureA.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureA.Update();
					this.illusStdFixtureB.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureB.CorrectMatch = this.theAFR.CorrectMatch;
					this.illusStdFixtureB.CorrectLength = this.theAFR.CorrectLength;
					this.illusStdFixtureB.Update();
					this.checkbox1stThru.Visibility = Visibility.Visible;
					num = (short)199163967;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					if (this.theAFR.UseStdSecond2XThru)
					{
						num = (short)1431437372;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2D5;
				case 23:
					this.stackpanelFixtureAReflects.Visibility = (this.theAFR.GatingOnDutMeasurement ? Visibility.Visible : Visibility.Hidden);
					num = (short)1626538008;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
				case 44:
					num = (short)133103652;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					this.illusStdFixtureA.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureA.Update();
					num = (short)474873904;
					num2 = (int)((IntPtr)num);
					continue;
				case 26:
					num = (short)2087780353;
					if (num == 0)
					{
					}
					this.checkboxFixturedDut.Visibility = Visibility.Visible;
					num = (short)895156274;
					num2 = (int)((IntPtr)num);
					continue;
				case 27:
					goto IL_38B;
				case 28:
					goto IL_CB0;
				case 29:
				case 48:
					goto IL_244;
				case 30:
					if (!this.theAFR.CorrectLength)
					{
						num = (short)293601338;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3A1;
				case 31:
					if (this.stackpanelFixtureAReflects.Visibility == Visibility.Visible)
					{
						num = (short)1651376165;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_58C;
				case 32:
					this.checkbox2ndThru.Visibility = Visibility.Visible;
					num = (short)111542310;
					num2 = (int)((IntPtr)num);
					continue;
				case 33:
					this.illusStdFixtureDut.IsOnePort = true;
					num = (short)1312620557;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					num = (short)954597398;
					num2 = (int)((IntPtr)num);
					continue;
				case 35:
					goto IL_CC2;
				case 36:
				{
					if (this.theAFR.UseStdFixturedDut)
					{
						num = (short)1767309312;
						num = (short)2949139;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.illusStdFixtureA.IsSingleEnded = this.theAFR.IsSingleEnded;
					this.illusStdFixtureA.Update();
					num = (short)326081878;
					short num3 = num;
					num = (short)1353686358;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1D5;
					default:
						num = (short)976420864;
						if (num == 0)
						{
						}
						num = (short)1080426525;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 37:
					this.checkboxOpenFixtureA.IsChecked = new bool?(this.theAFR.UseStdOpenFixtureA);
					this.checkboxShortFixtureA.IsChecked = new bool?(this.theAFR.UseStdShortFixtureA);
					num = (short)74842114;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					goto IL_408;
				case 39:
					if (this.theAFR.CorrectLength)
					{
						num = (short)427032610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
					num = (short)1617625135;
					num2 = (int)((IntPtr)num);
					continue;
				case 40:
					goto IL_3A1;
				case 41:
				case 52:
				case 55:
					goto IL_14A;
				case 42:
					if (this.checkbox2ndThru.Visibility == Visibility.Visible)
					{
						num = (short)174063623;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_38B;
				case 43:
					this.checkboxFixturedDut.Visibility = Visibility.Visible;
					num = (short)1872363575;
					num2 = (int)((IntPtr)num);
					continue;
				case 46:
					if (this.theAFR.UseStd2XThru)
					{
						num = (short)366346256;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
					num = (short)1449066516;
					num2 = (int)((IntPtr)num);
					continue;
				case 49:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						num = (short)174719004;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_CD4;
				case 50:
					this.rbUnknownThruUseDut.Visibility = (this.theAFR.GatingOnDutMeasurement ? Visibility.Hidden : Visibility.Visible);
					num = (short)1135476759;
					num2 = (int)((IntPtr)num);
					continue;
				case 51:
					if (this.checkbox1stThru.Visibility == Visibility.Visible)
					{
						num = (short)668860470;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1D5;
				case 54:
					this.checkbox1stThru.IsChecked = new bool?(this.theAFR.UseStd2XThru);
					num = (short)273350671;
					num2 = (int)((IntPtr)num);
					continue;
				case 56:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.KnownThru)
					{
						num = (short)825163811;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1859387398;
					num2 = (int)((IntPtr)num);
					continue;
				case 57:
					goto IL_FB;
				case 58:
					num = (short)314179589;
					num2 = (int)((IntPtr)num);
					continue;
				case 59:
					this.checkboxFixturedDut.Visibility = Visibility.Visible;
					num = (short)1852440617;
					num2 = (int)((IntPtr)num);
					continue;
				case 60:
					this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
					num = (short)2037121069;
					num2 = (int)((IntPtr)num);
					continue;
				case 61:
					if (this.stackpanelFixtureBReflects.Visibility == Visibility.Visible)
					{
						num = (short)31391762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 62:
					goto IL_CE6;
				case 63:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						num = (short)1236074539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelFixtureAReflects.Visibility = Visibility.Visible;
					num = (short)1924661252;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_978;
				}
				this.stackpanelAssumptions.Visibility = Visibility.Visible;
				num = (short)1203044398;
				num2 = (int)((IntPtr)num);
				continue;
				IL_FB:
				num = (short)1397293068;
				num2 = (int)((IntPtr)num);
				continue;
				IL_14A:
				num = (short)1758855219;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1D5:
				num = (short)1727856682;
				num2 = (int)((IntPtr)num);
				continue;
				IL_244:
				this.illusStd2XThru.IsSingleEnded = this.theAFR.IsSingleEnded;
				this.illusStd2XThru.CorrectMatch = this.theAFR.CorrectMatch;
				this.illusStd2XThru.CorrectLength = this.theAFR.CorrectLength;
				this.illusStd2XThru.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
				this.illusStd2XThru.IsAAPrime = true;
				this.illusStd2XThru.Update();
				this.checkbox1stThru.Visibility = Visibility.Visible;
				num = (short)814481460;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2D5:
				num = (short)786890808;
				num2 = (int)((IntPtr)num);
				continue;
				IL_38B:
				num = (short)1527971871;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3A1:
				this.stackpanelFixtureBReflects.Visibility = Visibility.Visible;
				num = (short)1016332345;
				num2 = (int)((IntPtr)num);
				continue;
				IL_408:
				num = (short)354025502;
				num2 = (int)((IntPtr)num);
				continue;
				IL_58C:
				num = (short)882114621;
				num2 = (int)((IntPtr)num);
				continue;
				IL_978:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)1418723390;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.gridFixtureAB.Visibility = Visibility.Visible;
					this.checkbox1stThru.Visibility = Visibility.Collapsed;
					this.checkbox2ndThru.Visibility = Visibility.Collapsed;
					this.checkboxFixturedDut.Visibility = Visibility.Collapsed;
					this.stackpanelFixtureAReflects.Visibility = Visibility.Collapsed;
					this.stackpanelFixtureBReflects.Visibility = Visibility.Collapsed;
					this.rbUnknownThruUseDut.Visibility = Visibility.Visible;
					this.illusStdFixtureDut.IsOnePort = false;
					num = (short)1845952533;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_C9E:
			this.rbUnknownThruUseReflects.IsChecked = new bool?(true);
			return;
			IL_CB0:
			this.rbUnknownThruUseDut.IsChecked = new bool?(true);
			return;
			IL_CC2:
			this.rbKnownThru.IsChecked = new bool?(true);
			return;
			IL_CD4:
			this.rbKnownThru.IsChecked = new bool?(true);
			return;
			IL_CE6:
			this.gridFixtureAB.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000FAC64 File Offset: 0x000F8E64
		private void Checkbox_A_Open_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1178206211;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_93;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)63832064;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)543096832;
					num = (short)1784086529;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1615069188;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1312620546;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_93:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdOpenFixtureA = true;
					num = (short)1662124052;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)1354629139;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 1:
							num = (short)1131413504;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (!this.theAFR.CorrectLength)
							{
								num = (short)593625095;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 3:
							num = (short)1816526850;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (this.theAFR.UseStdSecond2XThru)
							{
								num = (short)743112721;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C1;
						case 5:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1846738945;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 6:
						{
							if (!this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								goto IL_12E;
							}
							num = (short)794499543;
							short num3 = num;
							num = (short)1387928023;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_BD;
							default:
								num = (short)193658880;
								if (num == 0)
								{
								}
								num = (short)774569995;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							num = (short)615186441;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)127270917;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (!this.theAFR.UseStdSecond2XThru)
							{
								num = (short)1800208405;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 10:
						case 13:
						case 16:
							goto IL_12E;
						case 11:
							this.theAFR.UseStd2XThru = false;
							num = (short)48562192;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							num = (short)1507065857;
							if (num == 0)
							{
							}
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1766391823;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C1;
						case 14:
							goto IL_3ED;
						case 15:
							this.theAFR.UseStdSecond2XThru = false;
							num = (short)847052810;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							num = (short)668467212;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)1494220803;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 19:
							this.theAFR.UseStd2XThru = false;
							num = (short)492306445;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							if (this.theAFR.IsOnlyOneFixture)
							{
								goto IL_BD;
							}
							num = (short)284360708;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							num = (short)1400766470;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_BD:
						num = (short)1509097480;
						num2 = (int)((IntPtr)num);
						continue;
						IL_12E:
						this.theAFR.ValidateSelectedStandards();
						this.UpdateCmdUI();
						num = (short)1938620430;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1C1:
						num = (short)1495531538;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3ED:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x000FB088 File Offset: 0x000F9288
		private void Checkbox_A_Open_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)614203395;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_A7;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)441581568;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2144534529;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)429391872;
					break;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)769851396;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1949040641;
					if (num == 0)
					{
					}
					num = (short)1300627458;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A7:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdOpenFixtureA = false;
					num = (short)7208968;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
							{
								num = (short)166002689;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 1:
							this.theAFR.UseStdShortFixtureA = true;
							num = (short)1961820169;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.theAFR.UseStdShortFixtureA = true;
							num = (short)1431306243;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						case 4:
							goto IL_10A;
						case 5:
							goto IL_259;
						case 6:
							this.theAFR.UseStdShortFixtureA = true;
							num = (short)418381828;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (this.theAFR.UseStd2XThru)
							{
								goto IL_10A;
							}
							goto IL_173;
						case 8:
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)403111938;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)904331264;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							goto IL_AE;
						}
						break;
						IL_AE:
						num = (short)1603207175;
						num2 = (int)((IntPtr)num);
						continue;
						IL_10A:
						num = (short)1024002295;
						short num3 = num;
						num = (short)157157623;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_173:
							num = (short)1019478022;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)877068288;
							if (num == 0)
							{
							}
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)453443589;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
				IL_259:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x000FB318 File Offset: 0x000F9518
		private void Checkbox_A_Short_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)835518467;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_93;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)957874176;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)535035905;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)1427570688;
					break;
				case 4:
					goto IL_3E7;
				}
				if (!base.IsInitialized)
				{
					num = (short)542179332;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)809631746;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_93:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdShortFixtureA = true;
					num = (short)1566441492;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)1745223699;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 1:
							num = (short)378208256;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)1560346631;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 3:
							num = (short)207028226;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1590951953;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1B0;
						case 5:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)991166465;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 6:
						{
							if (!this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								goto IL_12E;
							}
							num = (short)961389466;
							short num3 = num;
							num = (short)297313178;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_BD;
							default:
								num = (short)903479296;
								if (num == 0)
								{
								}
								num = (short)387514379;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							num = (short)742195209;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)2139750405;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (!this.theAFR.UseStdSecond2XThru)
							{
								num = (short)1703739413;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 10:
						case 13:
						case 16:
							goto IL_12E;
						case 11:
							this.theAFR.UseStd2XThru = false;
							num = (short)1753808912;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							if (this.theAFR.UseStdSecond2XThru)
							{
								num = (short)1782054927;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1B0;
						case 14:
							goto IL_3DC;
						case 15:
							this.theAFR.UseStdSecond2XThru = false;
							num = (short)780992522;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
							num = (short)254935052;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (!this.theAFR.CorrectLength)
							{
								num = (short)1947402243;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12E;
						case 19:
							this.theAFR.UseStd2XThru = false;
							num = (short)1457258509;
							num2 = (int)((IntPtr)num);
							continue;
						case 20:
							if (this.theAFR.IsOnlyOneFixture)
							{
								goto IL_BD;
							}
							num = (short)1062141956;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							num = (short)118226950;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_BD:
						num = (short)1338441736;
						num2 = (int)((IntPtr)num);
						continue;
						IL_12E:
						this.theAFR.ValidateSelectedStandards();
						this.UpdateCmdUI();
						num = (short)1557069838;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1B0:
						num = (short)1048707090;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3DC:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
			return;
			IL_3E7:
			num = (short)59113473;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000FB73C File Offset: 0x000F993C
		private void Checkbox_A_Short_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)246087683;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_A7;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)1749549056;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)220266497;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)341311488;
					break;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)646643713;
					if (num == 0)
					{
					}
					num = (short)937558020;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1670774786;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A7:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdShortFixtureA = false;
					num = (short)1258487816;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
							{
								num = (short)1615921153;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 1:
							this.theAFR.UseStdOpenFixtureA = true;
							num = (short)214237193;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.theAFR.UseStdOpenFixtureA = true;
							num = (short)1216741379;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
						case 4:
							goto IL_10A;
						case 5:
							goto IL_259;
						case 6:
							this.theAFR.UseStdOpenFixtureA = true;
							num = (short)1012072452;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (this.theAFR.UseStd2XThru)
							{
								goto IL_10A;
							}
							goto IL_173;
						case 8:
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)736296962;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1070661632;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							goto IL_AE;
						}
						break;
						IL_AE:
						num = (short)1587806215;
						num2 = (int)((IntPtr)num);
						continue;
						IL_10A:
						num = (short)2067744924;
						short num3 = num;
						num = (short)1883195548;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_173:
							num = (short)242417670;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)1264320512;
							if (num == 0)
							{
							}
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1683685381;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
				IL_259:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000FB9CC File Offset: 0x000F9BCC
		private void Checkbox_B_Open_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)2106195971;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_A4;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)6422528;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)542507009;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)2050359296;
					num = (short)651624449;
					if (num == 0)
					{
					}
					break;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1790967812;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1491795970;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A4:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdOpenFixtureB = true;
					num = (short)1824653325;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.theAFR.UseStd2XThru = false;
							num = (short)16384006;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							num = (short)943128583;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.theAFR.UseStdSecond2XThru = false;
							num = (short)65273870;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_2FB;
						case 4:
							num = (short)964427787;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (!this.theAFR.UseStdSecond2XThru)
							{
								num = (short)56164364;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AB;
						case 6:
						case 14:
							goto IL_AB;
						case 7:
							if (!this.theAFR.CorrectLength)
							{
								num = (short)1496514569;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AB;
						case 8:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)548601857;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AB;
						case 9:
						{
							num = (short)2047967483;
							short num3 = num;
							num = (short)96108795;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)1101266944;
								if (num == 0)
								{
								}
								num = (short)140181509;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 10:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)526123008;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AB;
						case 11:
							if (this.theAFR.UseStdSecond2XThru)
							{
								num = (short)1063452674;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F5;
						case 12:
							num = (short)2088960010;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)597098500;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F5;
						}
						break;
						IL_AB:
						this.theAFR.ValidateSelectedStandards();
						this.UpdateCmdUI();
						num = (short)51183619;
						num2 = (int)((IntPtr)num);
						continue;
						IL_F5:
						num = (short)1740505096;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2FB:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x000FBCFC File Offset: 0x000F9EFC
		private void Checkbox_B_Open_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)867172355;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_92;
				case 1:
					goto IL_A4;
				case 2:
					if (this._ignoreUIEvents)
					{
						num = (short)907935744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1944780801;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)550436864;
					break;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1888223236;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1928462338;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_92:
			num = (short)40828929;
			if (num == 0)
			{
			}
			return;
			IL_A4:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdOpenFixtureB = false;
					num = (short)638189575;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!this.theAFR.UseStd2XThru)
							{
								num = (short)278396929;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_103;
						case 1:
							this.theAFR.UseStdShortFixtureB = true;
							num = (short)904134660;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_233;
						case 3:
							num = (short)1208614918;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_103;
						case 5:
							this.theAFR.UseStdShortFixtureB = true;
							num = (short)1596588040;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
							{
								num = (short)608763909;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AB;
						case 7:
							if (!this.theAFR.IsOnlyOneFixture)
							{
								num = (short)1285292035;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_103;
						case 8:
							goto IL_AB;
						}
						break;
						IL_AB:
						num = (short)668072520;
						short num3 = num;
						num = (short)2129066568;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_103:
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1870659586;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)1610874880;
							if (num == 0)
							{
							}
							num = (short)571211776;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
				IL_233:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000FBF64 File Offset: 0x000FA164
		private void Checkbox_B_Short_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)2012938243;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_A7;
				case 2:
					num = (short)19267585;
					if (num == 0)
					{
					}
					if (this._ignoreUIEvents)
					{
						num = (short)1961164800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1524695041;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)2012217344;
					break;
				case 4:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)2030370820;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)600047618;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A7:
			try
			{
				for (;;)
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdShortFixtureB = true;
					num = (short)65339405;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.theAFR.UseStd2XThru = false;
							num = (short)1947009030;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							num = (short)129368071;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.theAFR.UseStdSecond2XThru = false;
							num = (short)1359413262;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_2FE;
						case 4:
							num = (short)1439629323;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (!this.theAFR.UseStdSecond2XThru)
							{
								num = (short)953417740;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 6:
						case 14:
							goto IL_AE;
						case 7:
							if (this.theAFR.UseStd2XThru)
							{
								num = (short)683147273;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 8:
							if (!this.theAFR.CorrectLength)
							{
								num = (short)848297985;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 9:
						{
							num = (short)1410292143;
							short num3 = num;
							num = (short)1200052655;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)460193792;
								if (num == 0)
								{
								}
								num = (short)228196357;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 10:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)1804468224;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_AE;
						case 11:
							if (this.theAFR.UseStdSecond2XThru)
							{
								num = (short)50003970;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						case 12:
							num = (short)1551237130;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
							{
								num = (short)382861316;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						}
						break;
						IL_AE:
						this.theAFR.ValidateSelectedStandards();
						this.UpdateCmdUI();
						num = (short)1181351939;
						num2 = (int)((IntPtr)num);
						continue;
						IL_F8:
						num = (short)1916731400;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_2FE:;
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x000FC298 File Offset: 0x000FA498
		private void Checkbox_B_Short_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)58261505;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					goto IL_E7;
				case 3:
					num = (short)786235393;
					if (num == 0)
					{
					}
					if (this._ignoreUIEvents)
					{
						num = (short)1464532996;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)292356098;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_9B;
				}
				if (!base.IsInitialized)
				{
					num = (short)645398528;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)571604995;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_9B:
			num = (short)1153813462;
			short num3 = num;
			num = (short)970705878;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						this.theAFR.UseStdShortFixtureB = false;
						num = (short)2002386944;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (!this.theAFR.IsOnlyOneFixture)
								{
									num = (short)466878469;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_111;
							case 1:
								if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
								{
									num = (short)1799749639;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_16D;
							case 2:
								goto IL_111;
							case 3:
								this.theAFR.UseStdOpenFixtureB = true;
								num = (short)569049090;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_16D;
							case 5:
								num = (short)1739980801;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
								goto IL_231;
							case 7:
								this.theAFR.UseStdOpenFixtureB = true;
								num = (short)1145503748;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
								if (!this.theAFR.UseStd2XThru)
								{
									num = (short)526647299;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_111;
							}
							break;
							IL_111:
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1831731206;
							num2 = (int)((IntPtr)num);
							continue;
							IL_16D:
							num = (short)1639972872;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_231:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)1742274560;
				if (num == 0)
				{
				}
				num = (short)1092222976;
				return;
			}
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x000FC4FC File Offset: 0x000FA6FC
		private void CheckBox_1stThru_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)58785793;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					num = (short)316276737;
					if (num == 0)
					{
					}
					break;
				case 2:
					goto IL_E7;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)1443430404;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1552809986;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_9B;
				}
				if (!base.IsInitialized)
				{
					num = (short)220725248;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)75169795;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_9B:
			num = (short)405880812;
			short num3 = num;
			num = (short)1966948332;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						this.theAFR.UseStd2XThru = true;
						num = (short)665518080;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (this.theAFR.IsOnlyOneFixture)
								{
									num = (short)618725378;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_149;
							case 1:
								if (this.theAFR.IsKnownThruBetweenLeftRightFixtures)
								{
									num = (short)364118022;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_149;
							case 2:
								num = (short)1982332929;
								num2 = (int)((IntPtr)num);
								continue;
							case 3:
								if (this.theAFR.UseStdShortFixtureA)
								{
									num = (short)332201994;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_149;
							case 4:
								goto IL_133;
							case 5:
								this.theAFR.UseStdOpenFixtureA = false;
								num = (short)799145988;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
								num = (short)1110245384;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
								goto IL_149;
							case 8:
								if (this.theAFR.UseStdOpenFixtureA)
								{
									num = (short)314834949;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_133;
							case 9:
								goto IL_274;
							case 10:
								this.theAFR.UseStdShortFixtureA = false;
								num = (short)1776943111;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_133:
							num = (short)841744387;
							num2 = (int)((IntPtr)num);
							continue;
							IL_149:
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1180565513;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_274:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)1696333824;
				num = (short)1997668352;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x000FC7A4 File Offset: 0x000FA9A4
		private void CheckBox_1stThru_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)715456513;
			if (num == 0)
			{
			}
			num = (short)547749889;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					goto IL_E7;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)886571012;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)77725698;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_9B;
				}
				if (!base.IsInitialized)
				{
					num = (short)513671168;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1909653507;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_9B:
			num = (short)1499599522;
			short num3 = num;
			num = (short)1025249954;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						this.theAFR.UseStd2XThru = false;
						this.theAFR.UseStdSecond2XThru = false;
						num = (short)1939537921;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (!this.theAFR.UseAnyStd)
								{
									num = (short)2132869126;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_145;
							case 1:
								if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
								{
									num = (short)4194307;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_110;
							case 2:
								goto IL_145;
							case 3:
								this.theAFR.ThruTypeBetweenLeftRightFixtures = ThruTypesBetweenFixtures.UnknownThruUseReflects;
								num = (short)1324285956;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_110;
							case 5:
								goto IL_1FC;
							case 6:
								this.theAFR.UseStdOpenFixtureA = true;
								num = (short)1888878594;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_110:
							num = (short)823787520;
							num2 = (int)((IntPtr)num);
							continue;
							IL_145:
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1387724805;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_1FC:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)1312948224;
				num = (short)1381367808;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000FC9D4 File Offset: 0x000FABD4
		private void CheckBox_2ndThru_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1539047425;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_89;
				case 2:
					goto IL_E7;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)320471044;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)174129154;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_9B;
				}
				if (!base.IsInitialized)
				{
					num = (short)80412672;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1050345475;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_89:
			num = (short)93585409;
			if (num == 0)
			{
			}
			return;
			IL_9B:
			num = (short)793219243;
			short num3 = num;
			num = (short)527667371;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					this._ignoreUIEvents = true;
					this.theAFR.UseStdSecond2XThru = true;
					this.theAFR.UseStd2XThru = true;
					this.theAFR.ValidateSelectedStandards();
					this.UpdateCmdUI();
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)6225920;
				num = (short)940441600;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000FCB14 File Offset: 0x000FAD14
		private void CheckBox_2ndThru_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)983041;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					goto IL_E7;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)1384644612;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)158400514;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_8A;
				}
				if (!base.IsInitialized)
				{
					num = (short)1728315392;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1021509635;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_8A:
			num = (short)745877846;
			short num3 = num;
			num = (short)1300771158;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						this.theAFR.UseStdSecond2XThru = false;
						num = (short)853671938;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_139;
							case 1:
								num = (short)1019019268;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								if (this.theAFR.CorrectLength)
								{
									num = (short)460914689;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_139;
							case 3:
								goto IL_1D2;
							case 4:
								if (!this.theAFR.UseAnyReflectStd)
								{
									num = (short)387252229;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_139;
							case 5:
								this.theAFR.UseStdOpenFixtureA = true;
								this.theAFR.UseStdOpenFixtureB = true;
								num = (short)1410859008;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_139:
							this.theAFR.ValidateSelectedStandards();
							this.UpdateCmdUI();
							num = (short)1842741251;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_1D2:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)751632385;
				if (num == 0)
				{
				}
				num = (short)542507008;
				num = (short)847380480;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000FCD10 File Offset: 0x000FAF10
		private void RadioButton_KnownThru_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)450232321;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					goto IL_E7;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)900726788;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2063400962;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_8A;
				}
				if (!base.IsInitialized)
				{
					num = (short)1068564480;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)174981123;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_8A:
			num = (short)2126891898;
			short num3 = num;
			num = (short)59951994;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E7:
				try
				{
					this._ignoreUIEvents = true;
					this.theAFR.ThruTypeBetweenLeftRightFixtures = ThruTypesBetweenFixtures.KnownThru;
					this.theAFR.UseStd2XThru = true;
					this.theAFR.ValidateSelectedStandards();
					this.UpdateCmdUI();
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)1147338752;
				if (num == 0)
				{
				}
				num = (short)1460862976;
				num = (short)215678977;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x000FCE50 File Offset: 0x000FB050
		private void TextBox_KnownThru_ClearErrors()
		{
			for (;;)
			{
				BindingExpression bindingExpression = this.t2TbKnownThru.GetBindingExpression(TextBox.TextProperty);
				short num = (short)1464926209;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1774418207;
					short num3 = num;
					num = (short)1342863647;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_33;
					default:
						goto IL_33;
					}
					IL_06:
					bindingExpression.UpdateTarget();
					num = (short)413073409;
					if (num == 0)
					{
					}
					num = (short)1283719171;
					num2 = (int)((IntPtr)num);
					continue;
					IL_33:
					num = (short)994246656;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						num = (short)1855258628;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (bindingExpression != null)
						{
							num = (short)2014117888;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
						num = (short)575733760;
						goto IL_06;
					case 3:
						return;
					case 4:
						if (bindingExpression.HasError)
						{
							num = (short)94044162;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x000FCF70 File Offset: 0x000FB170
		private void RadioButton_UnknownThruUseReflects_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)2079129601;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					goto IL_D3;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)1561198596;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.TextBox_KnownThru_ClearErrors();
					num = (short)1304887298;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_90;
				}
				if (!base.IsInitialized)
				{
					num = (short)89128960;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)866844675;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_90:
			num = (short)150418583;
			short num3 = num;
			num = (short)1473131671;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_D3:
				num = (short)1283522560;
				try
				{
					this._ignoreUIEvents = true;
					this.theAFR.ThruTypeBetweenLeftRightFixtures = ThruTypesBetweenFixtures.UnknownThruUseReflects;
					this.theAFR.UseStd2XThru = true;
					this.theAFR.ValidateSelectedStandards();
					this.UpdateCmdUI();
				}
				finally
				{
					num = (short)1742798849;
					if (num == 0)
					{
					}
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)759431168;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000FD0B4 File Offset: 0x000FB2B4
		private void RadioButton_UnknownThruUseDut_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)973340673;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_8F;
				case 2:
					goto IL_ED;
				case 3:
					if (this._ignoreUIEvents)
					{
						num = (short)531693572;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.TextBox_KnownThru_ClearErrors();
					num = (short)1965752322;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_A1;
				}
				if (!base.IsInitialized)
				{
					num = (short)1259798528;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)33816579;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_8F:
			num = (short)740163585;
			if (num == 0)
			{
			}
			return;
			IL_A1:
			num = (short)2043964926;
			short num3 = num;
			num = (short)768699902;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_ED:
				try
				{
					this._ignoreUIEvents = true;
					this.theAFR.ThruTypeBetweenLeftRightFixtures = ThruTypesBetweenFixtures.UnknownThruUseDut;
					this.theAFR.UseStd2XThru = true;
					this.theAFR.ValidateSelectedStandards();
					this.UpdateCmdUI();
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			default:
				num = (short)1806761984;
				if (num == 0)
				{
				}
				num = (short)743964672;
				return;
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000FD1FC File Offset: 0x000FB3FC
		public void UpdateCMDUI_NPorts()
		{
			short num = (short)245153845;
			short num2 = num;
			num = (short)1654374453;
			switch (num2 == num)
			{
			default:
				num = (short)1403912192;
				break;
			case true:
				break;
			}
			num = (short)1938948096;
			if (num == 0)
			{
			}
			num = (short)1690632193;
			if (num == 0)
			{
			}
			this.tabControlNports.Visibility = Visibility.Collapsed;
			this.UpdateCmdUI_FixtureA1B16();
			this.UpdateCmdUI_NportsThrus();
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000FD280 File Offset: 0x000FB480
		private void UpdateCmdUI_NportsThrus()
		{
			short num = (short)160890891;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 1:
				case 6:
					break;
				case 2:
					if (this.theAFR.CorrectLength)
					{
						num = (short)1670184980;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
					num = (short)891748358;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.theAFR.UseStd2XThru)
					{
						num = (short)966852616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
					num = (short)1389166592;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_384;
				case 5:
					goto IL_396;
				case 7:
					num = (short)1024196609;
					if (num == 0)
					{
					}
					num = (short)1511850005;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)146735123;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.KnownThru)
					{
						num = (short)401801232;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_132;
				case 10:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						num = (short)1636237316;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3A8;
				case 11:
					goto IL_1F8;
				case 12:
					if (this.theAFR.UseStdSecond2XThru)
					{
						num = (short)318373905;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 13:
					num = (short)1425932290;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					this.tabControlNports.SelectedIndex = 1;
					this.tabControlNports.Visibility = Visibility.Visible;
					this.checkboxNportOneGroupTHRUs.Visibility = Visibility.Visible;
					num = (short)555417618;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
					{
						num = (short)1896611845;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2086731786;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_3BA;
				case 17:
				{
					num = (short)1156946671;
					short num3 = num;
					num = (short)553622255;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_132;
					default:
						num = (short)307822592;
						if (num == 0)
						{
						}
						this.stackpanelAssumptions.Visibility = Visibility.Collapsed;
						num = (short)1359151105;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 18:
					this.stackPanelMutiPortFixturedDutNportThrus.Visibility = Visibility.Collapsed;
					this.UpdateCmdUI_NportsThrus_CreateAvailableStandards();
					this.UpdateFixtureDUTUI_FixtureNports();
					this.stackpanelAssumptions.Visibility = Visibility.Visible;
					num = (short)287244291;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					if (this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures)
					{
						num = (short)1965424653;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 20:
					num = (short)996671488;
					num = (short)2130247692;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					if (this.theAFR.IsUseStdNPortsFixture)
					{
						num = (short)1590624270;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3CC;
				default:
					goto IL_1F8;
				}
				num = (short)2042298377;
				num2 = (int)((IntPtr)num);
				continue;
				IL_132:
				num = (short)1692860431;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1F8:
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					goto IL_3CC;
				}
				num = (short)1757413383;
				num2 = (int)((IntPtr)num);
			}
			IL_384:
			this.rbUnknownThruUseDutNports.IsChecked = new bool?(true);
			return;
			IL_396:
			this.rbUnknownThruUseReflectsNports.IsChecked = new bool?(true);
			return;
			IL_3A8:
			this.rbKnownThruNPorts.IsChecked = new bool?(true);
			return;
			IL_3BA:
			this.rbKnownThruNPorts.IsChecked = new bool?(true);
			return;
			IL_3CC:
			this.checkboxNportOneGroupTHRUs.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000FD668 File Offset: 0x000FB868
		private void UpdateCmdUI_NportsThrus_CreateAvailableStandards()
		{
			IEnumerator enumerator;
			for (;;)
			{
				IL_00:
				short num = (short)649854976;
				switch (num)
				{
				}
				for (;;)
				{
					UIElementCollection children = this.uniformgridFixtureNportsThrus.Children;
					children.Clear();
					int num2 = this.theAFR.GetAllMeasuringFixturesNames().Length / 2;
					int num3 = 0;
					num = (short)577241089;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							enumerator = children.GetEnumerator();
							num = (short)1608253442;
							num4 = (int)((IntPtr)num);
							continue;
						case 1:
						case 4:
						{
							num = (short)1975294899;
							short num5 = num;
							num = (short)1873845171;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1886257152;
								if (num == 0)
								{
								}
								num = (short)1636761606;
								num4 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 2:
							goto IL_1D6;
						case 3:
						{
							UCtrlNPortsSelectedStds uctrlNPortsSelectedStds;
							uctrlNPortsSelectedStds.Visibility = Visibility.Collapsed;
							num = (short)1953038343;
							num4 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							if (num3 > 0)
							{
								num = (short)1216675843;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_65;
						case 6:
						{
							if (num3 >= num2)
							{
								num = (short)1402994688;
								num4 = (int)((IntPtr)num);
								continue;
							}
							UCtrlNPortsSelectedStds uctrlNPortsSelectedStds = new UCtrlNPortsSelectedStds(this.theAFR, num3 + 1);
							children.Add(uctrlNPortsSelectedStds);
							num = (short)1664024584;
							num4 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							goto IL_65;
						case 8:
							if (this.theAFR.UseOneGroupTHRUs)
							{
								num = (short)792330240;
								num = (short)1873215497;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_65;
						case 9:
							num = (short)693043205;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_65:
						num3++;
						num = (short)849412100;
						num4 = (int)((IntPtr)num);
					}
				}
			}
			IL_1D6:
			try
			{
				short num = (short)1635647489;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)667484166;
							num4 = (int)((IntPtr)num);
							continue;
						}
						UCtrlNPortsSelectedStds uctrlNPortsSelectedStds2 = enumerator.Current as UCtrlNPortsSelectedStds;
						num = (short)1997537283;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						UCtrlNPortsSelectedStds uctrlNPortsSelectedStds2;
						uctrlNPortsSelectedStds2.UpdateGUI();
						num = (short)1790377988;
						num4 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						UCtrlNPortsSelectedStds uctrlNPortsSelectedStds2;
						if (uctrlNPortsSelectedStds2 != null)
						{
							num = (short)1889730562;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						goto IL_2B1;
					case 6:
						num = (short)1358299141;
						num4 = (int)((IntPtr)num);
						continue;
					}
					num = (short)955842560;
					num4 = (int)((IntPtr)num);
				}
				IL_2B1:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					short num = (short)79757312;
					int num4 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (disposable != null)
							{
								num = (short)484179969;
								num4 = (int)((IntPtr)num);
								continue;
							}
							goto IL_328;
						case 1:
							disposable.Dispose();
							num = (short)229113857;
							if (num == 0)
							{
							}
							num = (short)1908277250;
							num4 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_328;
						}
						break;
					}
				}
				IL_328:;
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000FD9B0 File Offset: 0x000FBBB0
		private void UpdateFixtureDUTUI_FixtureNports()
		{
			short num = (short)198770689;
			if (num == 0)
			{
			}
			num = (short)1491992578;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						goto IL_9E;
					}
					goto IL_117;
				case 1:
					num = (short)237568000;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_B1;
				case 3:
					goto IL_124;
				case 4:
					break;
				case 5:
					num = (short)1029701635;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_B1;
				}
				IL_3D:
				num = (short)2138888541;
				short num3 = num;
				num = (short)1472321885;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_9E:
					num = (short)1348993028;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					num = (short)1491664896;
					if (num == 0)
					{
					}
					this.stackPanelMutiPortFixturedDutNportThrus.Visibility = Visibility.Visible;
					num = (short)1093926917;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_B1:
				if (this.theAFR.GatingOnDutMeasurement)
				{
					goto IL_3D;
				}
				num = (short)2083061761;
				num2 = (int)((IntPtr)num);
			}
			IL_117:
			this.stackPanelMutiPortFixturedDutNportThrus.Visibility = Visibility.Hidden;
			return;
			IL_124:
			try
			{
				IllustrationFixturedMeasurement illustrationFixturedMeasurement = this.illustrationFixtureDUTNportThrus;
				illustrationFixturedMeasurement.IsSingleEnded = this.theAFR.IsSingleEnded;
				illustrationFixturedMeasurement.IsOnePort = this.theAFR.IsOnlyOneFixture;
				illustrationFixturedMeasurement.NumOfPorts = this.theAFR.NumOfMeasurementPorts;
				illustrationFixturedMeasurement.CorrectMatch = this.theAFR.CorrectMatch;
				illustrationFixturedMeasurement.CorrectLength = this.theAFR.CorrectLength;
				illustrationFixturedMeasurement.fixNames = this.theAFR.GetAllMeasuringFixturesNames();
				illustrationFixturedMeasurement.Update();
			}
			catch
			{
				throw new Exception("Mutiport fxitureDut's configuration is not right.");
			}
			num = (short)2143223808;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x000FDB7C File Offset: 0x000FBD7C
		private void UpdateCmdUI_FixtureA1B16()
		{
			short num = (short)173867008;
			switch (num)
			{
			default:
			{
				num = (short)499646465;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)968097793;
					if (num != 0)
					{
					}
					int num3;
					switch (num2)
					{
					case 0:
					{
						num = (short)1001193472;
						this.UpdateCmdUI_FixtureA1B16_CreateAvailableStandards();
						this.UpdateNoCorrectLength_FixtureA1B16();
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						num3 = 0;
						num = (short)538312713;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 9:
					{
						num = (short)1566599037;
						short num4 = num;
						num = (short)1582524285;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_20A;
						default:
							num = (short)2143354880;
							if (num == 0)
							{
							}
							num = (short)2017394695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						goto IL_20A;
					case 4:
						this.tabControlNports.SelectedIndex = 0;
						this.tabControlNports.Visibility = Visibility.Visible;
						num = (short)1269497856;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						UCtrlSelectStd uctrlSelectStd;
						FixtureNames fixtureName = uctrlSelectStd.FixtureName;
						UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName];
						uctrlSelectStd.UseOpenStd = useFixtureOpenShortStd.UseOpenStd;
						uctrlSelectStd.UseShortStd = useFixtureOpenShortStd.UseShortStd;
						num = (short)1943994376;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						UCtrlSelectStd uctrlSelectStd;
						if (uctrlSelectStd.Visibility == Visibility.Visible)
						{
							num = (short)534315013;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_199;
					}
					case 7:
					{
						UCtrlSelectStd[] userControlOpenShortFixtureA1B;
						if (num3 >= userControlOpenShortFixtureA1B.Length)
						{
							num = (short)2134769674;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num3];
						num = (short)1202257926;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						goto IL_199;
					case 10:
						goto IL_256;
					case 11:
						if (!this.theAFR.IsUseStdNPortsFixture)
						{
							num = (short)1133838340;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1436549123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_199:
					num3++;
					num = (short)1844576258;
					num2 = (int)((IntPtr)num);
					continue;
					IL_20A:
					num = (short)2002059275;
					num2 = (int)((IntPtr)num);
				}
				IL_256:
				this.checkboxAllOpens.IsChecked = new bool?(this.theAFR.UseStdOpenShortFixtureA1B16.UsingAllOpenStds);
				this.checkboxAllShorts.IsChecked = new bool?(this.theAFR.UseStdOpenShortFixtureA1B16.UsingAllShortStds);
				this.UpdateFixtureDUTUI_FixtureA1B16();
				return;
			}
			}
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000FDE28 File Offset: 0x000FC028
		private void UpdateCmdUI_FixtureA1B16_CreateAvailableStandards()
		{
			short num = (short)1619656704;
			switch (num)
			{
			}
			IEnumerator enumerator;
			for (;;)
			{
				bool flag = true;
				FixtureNames[] allMeasuringFixturesNames = this.theAFR.GetAllMeasuringFixturesNames();
				UIElementCollection children = this.uniformgridFixtureA1B16.Children;
				num = (short)424345600;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (children.Count > 0)
						{
							num = (short)2032205837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_135;
					case 1:
						num = (short)1217331210;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1674641411;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (num3 == children.Count)
						{
							num = (short)279445516;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_135;
					case 4:
						if (num3 < children.Count)
						{
							num = (short)1523056640;
							num = (short)280494098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101;
					case 5:
					{
						num3++;
						num = (short)955755857;
						short num4 = num;
						num = (short)1676062033;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_118;
						default:
							num = (short)1298202624;
							if (num == 0)
							{
							}
							num = (short)723648533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						goto IL_101;
					case 7:
					case 9:
						num = (short)557121547;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_135;
					case 10:
					{
						FixtureNames fixtureNames;
						UCtrlSelectStd uctrlSelectStd;
						if (fixtureNames == uctrlSelectStd.FixtureName)
						{
							num = (short)261292037;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101;
					}
					case 11:
					{
						int num5;
						if (num5 >= allMeasuringFixturesNames.Length)
						{
							num = (short)167313427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						children.Add(new UCtrlSelectStd(allMeasuringFixturesNames[num5])
						{
							Margin = new Thickness(2.0)
						});
						num5++;
						num = (short)615776265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						flag = false;
						num = (short)1469972488;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num3 = 0;
						num = (short)70713360;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (flag)
						{
							num = (short)1859584022;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A2;
					case 15:
						goto IL_118;
					case 16:
					case 21:
						num = (short)1951531031;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						UCtrlSelectStd uctrlSelectStd;
						if (uctrlSelectStd != null)
						{
							num = (short)1545928705;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101;
					}
					case 18:
					{
						UCtrlSelectStd uctrlSelectStd = children[num3] as UCtrlSelectStd;
						num = (short)158662673;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						goto IL_A2;
					case 20:
						goto IL_3BF;
					case 22:
					{
						children.Clear();
						int num5 = 0;
						num = (short)541196295;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					{
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)809435142;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)596049921;
						if (num == 0)
						{
						}
						FixtureNames fixtureNames = allMeasuringFixturesNames[num3];
						num = (short)764149764;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_A2:
					enumerator = children.GetEnumerator();
					num = (short)801112084;
					num2 = (int)((IntPtr)num);
					continue;
					IL_101:
					num = (short)201129999;
					num2 = (int)((IntPtr)num);
					continue;
					IL_118:
					if (num3 == allMeasuringFixturesNames.Length)
					{
						num = (short)1361313794;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_135:
					num = (short)720961550;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_3BF:
			try
			{
				num = (short)1884749825;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 2:
						num = (short)1861484549;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)301858818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlSelectStd uctrlSelectStd2 = enumerator.Current as UCtrlSelectStd;
						num = (short)90963974;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						UCtrlSelectStd uctrlSelectStd2;
						uctrlSelectStd2.IsSingleEnded = this.theAFR.IsSingleEnded;
						uctrlSelectStd2.Update();
						num = (short)410910720;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_4AC;
					case 6:
					{
						UCtrlSelectStd uctrlSelectStd2;
						if (uctrlSelectStd2 != null)
						{
							num = (short)1110179844;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					num = (short)320667651;
					num2 = (int)((IntPtr)num);
				}
				IL_4AC:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = (short)540540928;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (disposable != null)
							{
								num = (short)1146421249;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_512;
						case 1:
							disposable.Dispose();
							num = (short)1068367874;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_512;
						}
						break;
					}
				}
				IL_512:;
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000FE358 File Offset: 0x000FC558
		private UCtrlSelectStd[] GetUserControlOpenShortFixtureA1B16()
		{
			List<UCtrlSelectStd> list;
			IEnumerator enumerator;
			for (;;)
			{
				IL_00:
				short num = (short)1453850624;
				switch (num)
				{
				}
				for (;;)
				{
					list = new List<UCtrlSelectStd>(32);
					num = (short)619249665;
					if (num != 0)
					{
					}
					num = (short)705822720;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1814626304;
							num = (short)942282887;
							short num3 = num;
							num = (short)2136807559;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)119734272;
								if (num == 0)
								{
								}
								if (base.IsInitialized)
								{
									num = (short)944242689;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_230;
							}
							break;
						}
						case 1:
							enumerator = this.uniformgridFixtureA1B16.Children.GetEnumerator();
							num = (short)1900085250;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_F9;
						}
						break;
					}
				}
			}
			IL_F9:
			try
			{
				short num = (short)705363969;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						UCtrlSelectStd uctrlSelectStd;
						if (uctrlSelectStd != null)
						{
							num = (short)334823430;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						num = (short)219938821;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)915537922;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlSelectStd uctrlSelectStd = enumerator.Current as UCtrlSelectStd;
						num = (short)1484324864;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_1CD;
					case 6:
					{
						UCtrlSelectStd uctrlSelectStd;
						list.Add(uctrlSelectStd);
						num = (short)493420548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1937375235;
					num2 = (int)((IntPtr)num);
				}
				IL_1CD:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					short num = (short)609550336;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (disposable != null)
							{
								num = (short)1252720641;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_22F;
						case 1:
							disposable.Dispose();
							num = (short)2110128130;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_22F;
						}
						break;
					}
				}
				IL_22F:;
			}
			IL_230:
			return list.ToArray();
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x000FE5AC File Offset: 0x000FC7AC
		private void UpdateFixtureDUTUI_FixtureA1B16()
		{
			short num = (short)1186020408;
			short num2 = num;
			num = (short)66337848;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_AD:
				num = (short)1288241153;
				num3 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_3A;
			default:
				num = (short)1701380096;
				goto IL_3A;
			}
			for (;;)
			{
				IL_99:
				switch (num3)
				{
				case 1:
					goto IL_C0;
				case 2:
					goto IL_CD;
				}
				num = (short)1750597633;
				if (num == 0)
				{
				}
				if (!this.theAFR.GatingOnDutMeasurement)
				{
					goto IL_AD;
				}
				this.stackPanelMutiPortFixturedDut.Visibility = Visibility.Visible;
				num = (short)1657733122;
				num3 = (int)((IntPtr)num);
			}
			IL_C0:
			this.stackPanelMutiPortFixturedDut.Visibility = Visibility.Hidden;
			return;
			IL_CD:
			try
			{
				IllustrationFixturedMeasurement illustrationFixturedMeasurement = this.illustrationFixtureDUT;
				illustrationFixturedMeasurement.IsSingleEnded = this.theAFR.IsSingleEnded;
				illustrationFixturedMeasurement.IsOnePort = this.theAFR.IsOnlyOneFixture;
				illustrationFixturedMeasurement.NumOfPorts = this.theAFR.NumOfMeasurementPorts;
				illustrationFixturedMeasurement.CorrectMatch = this.theAFR.CorrectMatch;
				illustrationFixturedMeasurement.CorrectLength = this.theAFR.CorrectLength;
				illustrationFixturedMeasurement.fixNames = this.theAFR.GetAllMeasuringFixturesNames();
				illustrationFixturedMeasurement.Update();
			}
			catch
			{
				throw new Exception("Mutiport fxitureDut's configuration is not right.");
			}
			return;
			IL_3A:
			num = (short)1989214208;
			if (num == 0)
			{
			}
			num = (short)602537984;
			num3 = (int)((IntPtr)num);
			goto IL_99;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x000FE718 File Offset: 0x000FC918
		private void UpdateNoCorrectLength_FixtureA1B16()
		{
			short num = (short)175374336;
			switch (num)
			{
			default:
			{
				num = (short)22806532;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					UCtrlSelectStd[] array;
					Visibility visibility;
					UCtrlSelectStd[] userControlOpenShortFixtureA1B;
					Visibility visibility2;
					switch (num2)
					{
					case 0:
						if (num3 >= array.Length)
						{
							num = (short)1083441154;
							num2 = (int)((IntPtr)num);
							continue;
						}
						array[num3].Visibility = visibility;
						num3++;
						num = (short)2136211457;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 9:
						num = (short)474677248;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						userControlOpenShortFixtureA1B[0].Visibility = Visibility.Visible;
						num = (short)871038979;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (userControlOpenShortFixtureA1B.Length > 1)
						{
							num = (short)692584455;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						goto IL_137;
					case 5:
						num = (short)719585281;
						if (num == 0)
						{
						}
						visibility2 = Visibility.Collapsed;
						goto IL_F4;
					case 6:
						visibility2 = Visibility.Visible;
						goto IL_F4;
					case 7:
						num = (short)1970274304;
						num = (short)473890824;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						num = (short)239809924;
						short num4 = num;
						num = (short)1696281988;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)308674560;
							if (num == 0)
							{
							}
							userControlOpenShortFixtureA1B[1].Visibility = (this.theAFR.CorrectMatch ? Visibility.Visible : Visibility.Collapsed);
							num = (short)1042677771;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 10:
						break;
					case 11:
						return;
					default:
						goto IL_137;
					}
					num = (short)813105157;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F4:
					visibility = visibility2;
					this.stackPanelMultiportAllStd.Visibility = visibility;
					userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
					array = userControlOpenShortFixtureA1B;
					num3 = 0;
					num = (short)604045321;
					num2 = (int)((IntPtr)num);
					continue;
					IL_137:
					if (!this.theAFR.CorrectLength)
					{
						num = (short)212795402;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1305411590;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x000FE944 File Offset: 0x000FCB44
		private void CheckBox_AllOpens_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)371458048;
			switch (num)
			{
			default:
			{
				num = (short)1112801283;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_10B;
					case 2:
						return;
					case 4:
						if (this._ignoreUIEvents)
						{
							num = (short)1073681604;
							short num3 = num;
							num = (short)1187779780;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)894500865;
								if (num == 0)
								{
								}
								num = (short)1043267584;
								if (num == 0)
								{
								}
								num = (short)2145124352;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						num = (short)1062600704;
						num = (short)301203457;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)144572418;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1936130052;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_10B:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						int num4 = 0;
						num = (short)883490822;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_131;
							case 1:
							case 6:
								num = (short)1592393730;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								if (num4 >= userControlOpenShortFixtureA1B.Length)
								{
									num = (short)1626669061;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num4];
								num = (short)585695239;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								goto IL_235;
							case 4:
							{
								UCtrlSelectStd uctrlSelectStd;
								FixtureNames fixtureName = uctrlSelectStd.FixtureName;
								this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseOpenStd = true;
								num = (short)245366784;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								this.theAFR.ValidateSelectedStandards();
								this.UpdateCmdUI();
								num = (short)1169358851;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								UCtrlSelectStd uctrlSelectStd;
								if (uctrlSelectStd.Visibility == Visibility.Visible)
								{
									num = (short)113704964;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_131;
							}
							}
							break;
							IL_131:
							num4++;
							num = (short)552075265;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_235:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			}
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x000FEBB0 File Offset: 0x000FCDB0
		private void CheckBox_AllOpens_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)709558272;
			switch (num)
			{
			default:
			{
				num = (short)374996995;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_10B;
					case 2:
						return;
					case 4:
						num = (short)694026241;
						if (num == 0)
						{
						}
						if (this._ignoreUIEvents)
						{
							num = (short)580916767;
							short num3 = num;
							num = (short)1540953631;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1381236736;
								if (num == 0)
								{
								}
								num = (short)438173696;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						num = (short)1730281472;
						num = (short)1161101313;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)1318518786;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)274268164;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_10B:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						int num4 = 0;
						num = (short)135528454;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_131;
							case 1:
							case 6:
								num = (short)829620226;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								if (num4 >= userControlOpenShortFixtureA1B.Length)
								{
									num = (short)163840005;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num4];
								num = (short)96534535;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								goto IL_23C;
							case 4:
							{
								UCtrlSelectStd uctrlSelectStd;
								FixtureNames fixtureName = uctrlSelectStd.FixtureName;
								UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName];
								useFixtureOpenShortStd.UseOpenStd = false;
								useFixtureOpenShortStd.UseShortStd = true;
								num = (short)912654336;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								this.theAFR.ValidateSelectedStandards();
								this.UpdateCmdUI();
								num = (short)1593638915;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								UCtrlSelectStd uctrlSelectStd;
								if (uctrlSelectStd.Visibility == Visibility.Visible)
								{
									num = (short)2072641540;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_131;
							}
							}
							break;
							IL_131:
							num4++;
							num = (short)1065615361;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_23C:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			}
			}
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x000FEE20 File Offset: 0x000FD020
		private void CheckBox_OpenFixtureA123_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1695744007;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this._ignoreUIEvents)
					{
						num = (short)962723844;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UCtrlSelectStd uctrlSelectStd = sender as UCtrlSelectStd;
					num = (short)1025966081;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd != null)
					{
						num = (short)1355087875;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 2:
					goto IL_106;
				case 3:
					num = (short)2004942853;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd.Visibility != Visibility.Visible)
					{
						num = (short)715325448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)550961158;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_15B;
				case 8:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1756692482;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1383530496;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_106:
			num = (short)2082925528;
			short num3 = num;
			num = (short)145026008;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)285933568;
				if (num == 0)
				{
				}
				num = (short)1754791937;
				if (num == 0)
				{
				}
				break;
			}
			return;
			IL_15B:
			num = (short)729677824;
			try
			{
				this._ignoreUIEvents = true;
				UCtrlSelectStd uctrlSelectStd;
				FixtureNames fixtureName = uctrlSelectStd.FixtureName;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseOpenStd = true;
				this.CheckBox_Multiport_NoCorrectLength_AllUpdate();
				this.theAFR.ValidateSelectedStandards();
				this.UpdateCmdUI();
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x000FEFE8 File Offset: 0x000FD1E8
		private void CheckBox_OpenFixtureA123_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)1835663367;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this._ignoreUIEvents)
					{
						num = (short)206962692;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UCtrlSelectStd uctrlSelectStd = sender as UCtrlSelectStd;
					num = (short)2078277633;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd != null)
					{
						num = (short)271187971;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 2:
					goto IL_117;
				case 3:
					num = (short)1525678085;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				case 5:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd.Visibility != Visibility.Visible)
					{
						num = (short)1424752648;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1246494726;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_15B;
				case 7:
					num = (short)2033844225;
					if (num == 0)
					{
					}
					break;
				case 8:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)106823682;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1628110848;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_117:
			num = (short)208450889;
			short num3 = num;
			num = (short)1126872393;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1347223552;
				if (num == 0)
				{
				}
				break;
			}
			return;
			IL_15B:
			num = (short)1402142720;
			try
			{
				this._ignoreUIEvents = true;
				UCtrlSelectStd uctrlSelectStd;
				FixtureNames fixtureName = uctrlSelectStd.FixtureName;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseOpenStd = false;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseShortStd = true;
				this.CheckBox_Multiport_NoCorrectLength_AllUpdate();
				this.theAFR.ValidateSelectedStandards();
				this.UpdateCmdUI();
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000FF1C8 File Offset: 0x000FD3C8
		public void CheckOpenShortFixturesNPort(string[] openFixtures, string[] shortFixtures)
		{
			short num = (short)1129840640;
			switch (num)
			{
			default:
			{
				num = (short)752353283;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_F1;
					case 2:
						return;
					case 4:
						if (this._ignoreUIEvents)
						{
							num = (short)6017801;
							short num3 = num;
							num = (short)139514633;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1534525440;
								if (num == 0)
								{
								}
								num = (short)774963200;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						num = (short)488439809;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)1213071362;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)450887684;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_F1:
				num = (short)289079296;
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						int num4 = 0;
						num = (short)1762656263;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								UCtrlSelectStd uctrlSelectStd;
								if (uctrlSelectStd.Visibility == Visibility.Visible)
								{
									num = (short)612958218;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_100;
							}
							case 1:
							case 4:
								num = (short)129105928;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_326;
							case 3:
								this.theAFR.ValidateSelectedStandards();
								this.UpdateCmdUI();
								num = (short)623247362;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
							case 7:
								num = (short)887095309;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							case 14:
								goto IL_100;
							case 8:
							{
								FixtureNames fixtureName;
								if (shortFixtures.Contains(fixtureName.ToString()))
								{
									num = (short)569442316;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								useFixtureOpenShortStd.UseShortStd = false;
								num = (short)1910898702;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 9:
							{
								FixtureNames fixtureName;
								if (openFixtures.Contains(fixtureName.ToString()))
								{
									num = (short)857014283;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								useFixtureOpenShortStd.UseOpenStd = false;
								num = (short)709427201;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 10:
							{
								UCtrlSelectStd uctrlSelectStd;
								FixtureNames fixtureName = uctrlSelectStd.FixtureName;
								UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName];
								num = (short)2012676105;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								useFixtureOpenShortStd.UseOpenStd = true;
								num = (short)266076164;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 12:
							{
								UseFixtureOpenShortStd useFixtureOpenShortStd;
								useFixtureOpenShortStd.UseShortStd = true;
								num = (short)1999568902;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 13:
							{
								if (num4 >= userControlOpenShortFixtureA1B.Length)
								{
									num = (short)1077215235;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num4];
								num = (short)322699264;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_100:
							num4++;
							num = (short)150536197;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_326:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				num = (short)249495553;
				if (num == 0)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x000FF534 File Offset: 0x000FD734
		private void CheckBox_AllShorts_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)2015297536;
			switch (num)
			{
			default:
			{
				num = (short)905510915;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_10B;
					case 2:
						return;
					case 3:
						num = (short)1573584897;
						if (num == 0)
						{
						}
						break;
					case 4:
						if (this._ignoreUIEvents)
						{
							num = (short)664572834;
							short num3 = num;
							num = (short)1911788450;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)318832640;
								if (num == 0)
								{
								}
								num = (short)2004156416;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						num = (short)826408960;
						num = (short)1811087361;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)1740701698;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)255787012;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_10B:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						int num4 = 0;
						num = (short)1943404550;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_131;
							case 1:
							case 6:
								num = (short)1355481090;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								if (num4 >= userControlOpenShortFixtureA1B.Length)
								{
									num = (short)760414213;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num4];
								num = (short)2133262343;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								goto IL_235;
							case 4:
							{
								UCtrlSelectStd uctrlSelectStd;
								FixtureNames fixtureName = uctrlSelectStd.FixtureName;
								this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseShortStd = true;
								num = (short)162660352;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								this.theAFR.ValidateSelectedStandards();
								this.UpdateCmdUI();
								num = (short)4915203;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								UCtrlSelectStd uctrlSelectStd;
								if (uctrlSelectStd.Visibility == Visibility.Visible)
								{
									num = (short)1008205828;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_131;
							}
							}
							break;
							IL_131:
							num4++;
							num = (short)340787201;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_235:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			}
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x000FF7A0 File Offset: 0x000FD9A0
		private void CheckBox_AllShorts_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)423952384;
			switch (num)
			{
			default:
			{
				num = (short)209125379;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_10B;
					case 2:
						return;
					case 4:
						if (this._ignoreUIEvents)
						{
							num = (short)1597248016;
							short num3 = num;
							num = (short)113316368;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)767426561;
								if (num == 0)
								{
								}
								num = (short)1746403328;
								if (num == 0)
								{
								}
								num = (short)1340342272;
								num2 = (int)((IntPtr)num);
								continue;
							}
						}
						num = (short)1616838656;
						num = (short)2109931521;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)1698627586;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)258211844;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_10B:
				try
				{
					for (;;)
					{
						this._ignoreUIEvents = true;
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						int num4 = 0;
						num = (short)584056838;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_131;
							case 1:
							case 6:
								num = (short)454230018;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							{
								if (num4 >= userControlOpenShortFixtureA1B.Length)
								{
									num = (short)926744581;
									num2 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = userControlOpenShortFixtureA1B[num4];
								num = (short)152109063;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								goto IL_23C;
							case 4:
							{
								UCtrlSelectStd uctrlSelectStd;
								FixtureNames fixtureName = uctrlSelectStd.FixtureName;
								UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName];
								useFixtureOpenShortStd.UseOpenStd = true;
								useFixtureOpenShortStd.UseShortStd = false;
								num = (short)117768192;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								this.theAFR.ValidateSelectedStandards();
								this.UpdateCmdUI();
								num = (short)562429955;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								UCtrlSelectStd uctrlSelectStd;
								if (uctrlSelectStd.Visibility == Visibility.Visible)
								{
									num = (short)1190264836;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_131;
							}
							}
							break;
							IL_131:
							num4++;
							num = (short)1990131713;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_23C:;
				}
				finally
				{
					this._ignoreUIEvents = false;
				}
				return;
			}
			}
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x000FFA10 File Offset: 0x000FDC10
		private void CheckBox_ShortFixtureA123_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1933049863;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this._ignoreUIEvents)
					{
						num = (short)731643908;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UCtrlSelectStd uctrlSelectStd = sender as UCtrlSelectStd;
					num = (short)502792193;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd != null)
					{
						num = (short)626982915;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 2:
					goto IL_10B;
				case 3:
					num = (short)649265152;
					num = (short)417792005;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_14E;
				case 5:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd.Visibility != Visibility.Visible)
					{
						num = 8;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)14811142;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_160;
				case 8:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1803878402;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1193345024;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_10B:
			num = (short)272542701;
			short num3 = num;
			num = (short)1600105453;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)59506688;
				if (num == 0)
				{
				}
				break;
			}
			return;
			IL_14E:
			num = (short)1930100737;
			if (num == 0)
			{
			}
			return;
			IL_160:
			try
			{
				this._ignoreUIEvents = true;
				UCtrlSelectStd uctrlSelectStd;
				FixtureNames fixtureName = uctrlSelectStd.FixtureName;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseShortStd = true;
				this.CheckBox_Multiport_NoCorrectLength_AllUpdate();
				this.theAFR.ValidateSelectedStandards();
				this.UpdateCmdUI();
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x000FFBD8 File Offset: 0x000FDDD8
		private void CheckBox_ShortFixtureA123_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)2105212935;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this._ignoreUIEvents)
					{
						num = (short)348913668;
						num2 = (int)((IntPtr)num);
						continue;
					}
					UCtrlSelectStd uctrlSelectStd = sender as UCtrlSelectStd;
					num = (short)1022558209;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd != null)
					{
						num = (short)1977679875;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 2:
					goto IL_10F;
				case 3:
					num = (short)1421541376;
					num = (short)159121413;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_152;
				case 5:
				{
					UCtrlSelectStd uctrlSelectStd;
					if (uctrlSelectStd.Visibility != Visibility.Visible)
					{
						num = (short)7012360;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)378601478;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
					goto IL_164;
				case 8:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1563492354;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1542914048;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_10F:
			num = (short)125345487;
			short num3 = num;
			num = (short)2122424015;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1560674304;
				if (num == 0)
				{
				}
				break;
			}
			return;
			IL_152:
			num = (short)1130299393;
			if (num == 0)
			{
			}
			return;
			IL_164:
			try
			{
				this._ignoreUIEvents = true;
				UCtrlSelectStd uctrlSelectStd;
				FixtureNames fixtureName = uctrlSelectStd.FixtureName;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseOpenStd = true;
				this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseShortStd = false;
				this.CheckBox_Multiport_NoCorrectLength_AllUpdate();
				this.theAFR.ValidateSelectedStandards();
				this.UpdateCmdUI();
			}
			finally
			{
				this._ignoreUIEvents = false;
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x000FFDB8 File Offset: 0x000FDFB8
		private void CheckBox_Multiport_NoCorrectLength_AllUpdate()
		{
			short num = (short)863371264;
			switch (num)
			{
			default:
			{
				num = (short)234618884;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)340081882;
						short num3 = num;
						num = (short)1395735770;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)651755520;
							if (num == 0)
							{
							}
							UCtrlSelectStd[] userControlOpenShortFixtureA1B;
							if (userControlOpenShortFixtureA1B.Length < 1)
							{
								num = (short)1962147842;
								num2 = (int)((IntPtr)num);
								continue;
							}
							UseFixtureOpenShortStd useFixtureOpenShortStd = this.theAFR.UseStdOpenShortFixtureA1B16[userControlOpenShortFixtureA1B[0].FixtureName];
							bool useOpenStd = useFixtureOpenShortStd.UseOpenStd;
							bool useShortStd = useFixtureOpenShortStd.UseShortStd;
							UCtrlSelectStd[] array = userControlOpenShortFixtureA1B;
							int num4 = 0;
							num = (short)1508900869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 1:
					{
						UCtrlSelectStd[] array;
						int num4;
						if (num4 >= array.Length)
						{
							num = (short)1617100811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlSelectStd uctrlSelectStd = array[num4];
						bool useOpenStd;
						uctrlSelectStd.UseOpenStd = useOpenStd;
						bool useShortStd;
						uctrlSelectStd.UseShortStd = useShortStd;
						FixtureNames fixtureName = uctrlSelectStd.FixtureName;
						this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseOpenStd = uctrlSelectStd.UseOpenStd;
						this.theAFR.UseStdOpenShortFixtureA1B16[fixtureName].UseShortStd = uctrlSelectStd.UseShortStd;
						num4++;
						num = (short)725876742;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return;
					case 3:
						if (!this.theAFR.CorrectLength)
						{
							num = (short)1373044743;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						goto IL_BA;
					case 5:
					case 6:
						break;
					case 7:
						num = (short)1231880201;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						return;
					case 9:
					{
						if (this.theAFR.CorrectMatch)
						{
							num = (short)204341256;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
						num = (short)1224671232;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						num = (short)189595651;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_285;
					default:
						goto IL_BA;
					}
					num = (short)667025409;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BA:
					num = (short)648871937;
					if (num == 0)
					{
					}
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						return;
					}
					num = (short)760741898;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_285:
				num = (short)189923328;
				return;
			}
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00100054 File Offset: 0x000FE254
		private void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1038680065;
			if (num == 0)
			{
			}
			num = (short)919569249;
			short num2 = num;
			num = (short)1513784161;
			switch (num2 == num)
			{
			default:
				num = (short)628097024;
				num = (short)1318846464;
				if (num == 0)
				{
				}
				this.theWindow.ButtonBack_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x001000CC File Offset: 0x000FE2CC
		private void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)600038357;
			short num2 = num;
			num = (short)938007509;
			switch (num2 == num)
			{
			default:
				num = (short)281673729;
				if (num == 0)
				{
				}
				num = (short)2106851328;
				num = (short)734265344;
				if (num == 0)
				{
				}
				this.theWindow.ButtonNext_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00100144 File Offset: 0x000FE344
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)72431747;
			short num2 = num;
			num = (short)1222195331;
			switch (num2 == num)
			{
			default:
				num = (short)1615790081;
				if (num == 0)
				{
				}
				num = (short)1355087872;
				num = (short)1484783616;
				if (num == 0)
				{
				}
				this.theWindow.ButtonExit_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x001001BC File Offset: 0x000FE3BC
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2038824963;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)797535915;
					short num3 = num;
					num = (short)431779499;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_50;
					case 1:
						break;
					default:
						num = (short)1309474816;
						break;
					}
					num = (short)1829044224;
					if (num == 0)
					{
					}
					if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
					{
						num = (short)1120665601;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 1:
					goto IL_50;
				case 2:
					goto IL_10C;
				case 4:
					return;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)1430978562;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)11272192;
				num2 = (int)((IntPtr)num);
				continue;
				IL_50:
				num = (short)373096449;
				if (num == 0)
				{
				}
				this.theWindow.Button_Help_Click(502);
				num = (short)193462276;
				num2 = (int)((IntPtr)num);
			}
			IL_10C:
			this.theWindow.Button_Help_Click(426);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x001002E8 File Offset: 0x000FE4E8
		private void t2TbKnownThru_KeyUp(object sender, KeyEventArgs e)
		{
			short num = (short)777781251;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				BindingExpression bindingExpression;
				BindingExpression bindingExpression2;
				TextBox textBox;
				switch (num2)
				{
				case 0:
					if (bindingExpression != null)
					{
						num = (short)506920962;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 1:
					return;
				case 2:
					bindingExpression.UpdateSource();
					num = (short)1395392513;
					if (num == 0)
					{
					}
					num = (short)827850756;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_11F;
				case 4:
					if (!bindingExpression.HasError)
					{
						num = (short)1925840904;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 5:
					num = (short)250675206;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					num = (short)1735065600;
					bindingExpression2 = null;
					goto IL_CB;
				case 7:
					bindingExpression2 = textBox.GetBindingExpression(TextBox.TextProperty);
					goto IL_CB;
				case 8:
					this.UpdateCmdUI();
					num = (short)693370881;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					break;
				case 10:
				{
					if (textBox == null)
					{
						num = (short)2005925893;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)987145162;
					short num3 = num;
					num = (short)1816175562;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1141964800;
						if (num == 0)
						{
						}
						num = (short)791019527;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_11F;
				}
				textBox = (sender as TextBox);
				num = (short)5636106;
				num2 = (int)((IntPtr)num);
				continue;
				IL_CB:
				bindingExpression = bindingExpression2;
				num = (short)503971840;
				num2 = (int)((IntPtr)num);
				continue;
				IL_11F:
				if (e.Key != Key.Return)
				{
					break;
				}
				num = (short)1812135945;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x001004A8 File Offset: 0x000FE6A8
		private void CheckboxNportOneGroupTHRUs_Checked_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)1351647875;
			short num2 = num;
			num = (short)2051637891;
			switch (num2 == num)
			{
			default:
				num = (short)774111233;
				if (num == 0)
				{
				}
				num = (short)1964048384;
				num = (short)1168703488;
				if (num == 0)
				{
				}
				this.UpdateCmdUI();
				return;
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00100518 File Offset: 0x000FE718
		public void SaveUserPresetSettings()
		{
			for (;;)
			{
				UserPresetSpecifyStandards specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
				short num = (short)505741339;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool? isChecked;
					switch (num2)
					{
					case 0:
					{
						bool useShortA = specifyStandards.UseShortA1;
						isChecked = this.checkboxShortFixtureA.IsChecked;
						if (!(useShortA == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)510328837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_30A;
					}
					case 1:
						num = (short)1708720206;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_B69;
					case 3:
					{
						bool useOneGroupThrus = specifyStandards.UseOneGroupThrus;
						isChecked = this.checkboxNportOneGroupTHRUs.IsChecked;
						if (!(useOneGroupThrus == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)965476446;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					}
					case 4:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.KnownThru)
						{
							num = (short)73859151;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_626;
					case 5:
						num = (short)1774452737;
						if (num == 0)
						{
						}
						num = (short)1657798713;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_8AD;
					case 7:
					{
						bool flag;
						if (flag)
						{
							num = (short)731054123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 8:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards = specifyStandards;
						isChecked = this.checkbox2ndThru.IsChecked;
						bool use2nd2XThru;
						if (isChecked == null)
						{
							use2nd2XThru = false;
						}
						else
						{
							isChecked = this.checkbox2ndThru.IsChecked;
							use2nd2XThru = isChecked.Value;
						}
						userPresetSpecifyStandards.Use2nd2XThru = use2nd2XThru;
						bool flag = true;
						num = (short)2145583159;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)2011758595;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						return;
					case 11:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards2 = specifyStandards;
						isChecked = this.checkboxShortFixtureB.IsChecked;
						bool useShortB;
						if (isChecked == null)
						{
							useShortB = false;
						}
						else
						{
							isChecked = this.checkboxShortFixtureB.IsChecked;
							useShortB = isChecked.Value;
						}
						userPresetSpecifyStandards2.UseShortB1 = useShortB;
						bool flag = true;
						num = (short)1337327622;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						num = (short)48562256;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						isChecked = this.rbKnownThru.IsChecked;
						num = (short)1185153085;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (isChecked != null)
						{
							num = (short)1295974413;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_419;
					case 15:
						goto IL_5DB;
					case 16:
						isChecked = this.rbUnknownThruUseDutNports.IsChecked;
						num = (short)706347047;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						bool use2nd2XThru2 = specifyStandards.Use2nd2XThru;
						isChecked = this.checkbox2ndThru.IsChecked;
						if (!(use2nd2XThru2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)428146769;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83A;
					}
					case 18:
					{
						specifyStandards.NPortOpenFixtureNames = this.GetNPortOpenFixtureString();
						bool flag = true;
						num = (short)1652948994;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						goto IL_626;
					case 20:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards3 = specifyStandards;
						isChecked = this.checkboxFixturedDut.IsChecked;
						bool useFixturedDut;
						if (isChecked == null)
						{
							useFixturedDut = false;
						}
						else
						{
							isChecked = this.checkboxFixturedDut.IsChecked;
							useFixturedDut = isChecked.Value;
						}
						userPresetSpecifyStandards3.UseFixturedDut = useFixturedDut;
						bool flag = true;
						num = (short)1128464457;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						num = (short)2130968674;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_78C;
					case 23:
						num = (short)1128923212;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_9AA;
					case 25:
						if (isChecked != null)
						{
							num = (short)1391329296;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_479;
					case 26:
						if (isChecked != null)
						{
							num = (short)142540831;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78C;
					case 27:
					{
						if (specifyStandards == null)
						{
							num = (short)1484193802;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag = false;
						num = (short)1541275704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						if (isChecked != null)
						{
							num = (short)2017067091;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_626;
					case 29:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.UnknownThruUseReflects)
						{
							num = (short)1256783976;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 30:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.UnknownThruUseReflects)
						{
							num = (short)498204767;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78C;
					case 31:
						isChecked = this.rbUnknownThruUseReflectsNports.IsChecked;
						num = (short)1742733372;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num = (short)1526333444;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
					{
						if (!this.NeedSaveNPortOpenFixtures())
						{
							goto IL_B69;
						}
						num = (short)1389335106;
						short num3 = num;
						num = (short)1482986050;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5A0;
						default:
							num = (short)478674944;
							if (num == 0)
							{
							}
							num = (short)1490747410;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 34:
						goto IL_57;
					case 35:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.UnknownThruUseDut;
						bool flag = true;
						num = (short)1252851778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.UnknownThruUseDut;
						bool flag = true;
						num = (short)3932244;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						num = (short)376242276;
						num2 = (int)((IntPtr)num);
						continue;
					case 38:
						num = (short)45023303;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						if (isChecked.Value)
						{
							num = (short)602537985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_479;
					case 40:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards4 = specifyStandards;
						isChecked = this.checkboxOpenFixtureB.IsChecked;
						bool useOpenB;
						if (isChecked == null)
						{
							useOpenB = false;
						}
						else
						{
							isChecked = this.checkboxOpenFixtureB.IsChecked;
							useOpenB = isChecked.Value;
						}
						userPresetSpecifyStandards4.UseOpenB1 = useOpenB;
						bool flag = true;
						num = (short)133234722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 41:
						num = (short)1486684171;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
					{
						bool useAllOpens = specifyStandards.UseAllOpens;
						isChecked = this.checkboxAllOpens.IsChecked;
						if (!(useAllOpens == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)1148977244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7A2;
					}
					case 43:
						AFRUserPreset.Instance.Flush();
						num = (short)1709506663;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						if (this.NeedSaveNPortShortFixtures())
						{
							num = (short)1989476429;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9AA;
					case 45:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards5 = specifyStandards;
						isChecked = this.checkbox1stThru.IsChecked;
						bool use2XThru;
						if (isChecked == null)
						{
							use2XThru = false;
						}
						else
						{
							isChecked = this.checkbox1stThru.IsChecked;
							use2XThru = isChecked.Value;
						}
						userPresetSpecifyStandards5.Use2XThru = use2XThru;
						bool flag = true;
						num = (short)669777935;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
						if (specifyStandards.InFixtureThruLen != this.theAFR.UserSetThruLengthBetweenLeftRightFixtures)
						{
							num = (short)490537025;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_320;
					case 47:
						goto IL_683;
					case 48:
					{
						bool useAllShorts = specifyStandards.UseAllShorts;
						isChecked = this.checkboxAllShorts.IsChecked;
						if (!(useAllShorts == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)495648791;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D2;
					}
					case 49:
					case 58:
						goto IL_202;
					case 50:
						goto IL_419;
					case 51:
						num = (short)894304285;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
						goto IL_D4;
					case 53:
					{
						bool useShortB2 = specifyStandards.UseShortB1;
						isChecked = this.checkboxShortFixtureB.IsChecked;
						if (!(useShortB2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)2059010089;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8AD;
					}
					case 54:
						if (isChecked != null)
						{
							num = (short)1968373834;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 55:
						goto IL_83A;
					case 56:
						if (this.gridFixtureAB.Visibility == Visibility.Visible)
						{
							num = (short)1806499877;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)19464288;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards6 = specifyStandards;
						isChecked = this.checkboxShortFixtureA.IsChecked;
						bool useShortA2;
						if (isChecked == null)
						{
							useShortA2 = false;
						}
						else
						{
							isChecked = this.checkboxShortFixtureA.IsChecked;
							useShortA2 = isChecked.Value;
						}
						userPresetSpecifyStandards6.UseShortA1 = useShortA2;
						bool flag = true;
						num = (short)1132527704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 59:
						goto IL_7A2;
					case 60:
						if (isChecked.Value)
						{
							num = (short)849805381;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78C;
					case 61:
						if (isChecked.Value)
						{
							num = (short)1289748492;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_419;
					case 62:
						if (isChecked != null)
						{
							num = (short)1298858070;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 63:
					{
						specifyStandards.AdvancedSettingsNPortExpanded = this.expanderAdvancedSettingsNport.IsExpanded;
						bool flag = true;
						num = (short)937885748;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 64:
					{
						bool useFixturedDut2 = specifyStandards.UseFixturedDut;
						isChecked = this.checkboxFixturedDut.IsChecked;
						if (!(useFixturedDut2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)204210265;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_533;
					}
					case 65:
					{
						specifyStandards.InFixtureThruLen = this.theAFR.UserSetThruLengthBetweenLeftRightFixtures;
						bool flag = true;
						num = (short)1483472983;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 66:
						goto IL_479;
					case 67:
					{
						bool useOpenA = specifyStandards.UseOpenA1;
						isChecked = this.checkboxOpenFixtureA.IsChecked;
						if (!(useOpenA == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)883621909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_683;
					}
					case 68:
						if (isChecked.Value)
						{
							num = (short)1579941920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_626;
					case 69:
						num = (short)1151533086;
						num2 = (int)((IntPtr)num);
						continue;
					case 70:
						goto IL_5A0;
					case 71:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)79036452;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 72:
					{
						specifyStandards.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						bool flag = true;
						num = (short)1292894283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 73:
						goto IL_533;
					case 74:
						isChecked = this.rbUnknownThruUseReflects.IsChecked;
						num = (short)1053818962;
						num2 = (int)((IntPtr)num);
						continue;
					case 75:
						goto IL_154;
					case 76:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards7 = specifyStandards;
						isChecked = this.checkboxAllShorts.IsChecked;
						bool useAllShorts2;
						if (isChecked == null)
						{
							useAllShorts2 = false;
						}
						else
						{
							isChecked = this.checkboxAllShorts.IsChecked;
							useAllShorts2 = isChecked.Value;
						}
						userPresetSpecifyStandards7.UseAllShorts = useAllShorts2;
						bool flag = true;
						num = (short)1279328346;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 77:
					{
						num = (short)1385955328;
						specifyStandards.NPortShortFixtureNames = this.GetNPortShortFixtureString();
						bool flag = true;
						num = (short)1907425304;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 78:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)1874526243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_479;
					case 79:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.KnownThru;
						bool flag = true;
						num = (short)1614282771;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 80:
						if (specifyStandards.InFixtureThruType != PresetThruTypesBetweenFixtures.KnownThru)
						{
							num = (short)1704067177;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_419;
					case 81:
						num = (short)1178075144;
						num2 = (int)((IntPtr)num);
						continue;
					case 82:
						if (isChecked.Value)
						{
							num = (short)1645543475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 83:
						isChecked = this.rbKnownThruNPorts.IsChecked;
						num = (short)486604868;
						num2 = (int)((IntPtr)num);
						continue;
					case 84:
						goto IL_109;
					case 85:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards8 = specifyStandards;
						isChecked = this.checkboxNportOneGroupTHRUs.IsChecked;
						bool useOneGroupThrus2;
						if (isChecked == null)
						{
							useOneGroupThrus2 = false;
						}
						else
						{
							isChecked = this.checkboxNportOneGroupTHRUs.IsChecked;
							useOneGroupThrus2 = isChecked.Value;
						}
						userPresetSpecifyStandards8.UseOneGroupThrus = useOneGroupThrus2;
						bool flag = true;
						num = (short)200802362;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 86:
						isChecked = this.rbUnknownThruUseDut.IsChecked;
						num = (short)594673765;
						num2 = (int)((IntPtr)num);
						continue;
					case 87:
						goto IL_320;
					case 88:
						goto IL_30A;
					case 89:
						num = (short)776470548;
						num2 = (int)((IntPtr)num);
						continue;
					case 90:
						goto IL_2D2;
					case 91:
						if (this.checkboxNportOneGroupTHRUs.Visibility == Visibility.Visible)
						{
							num = (short)158138377;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 92:
						num = (short)1564868701;
						num2 = (int)((IntPtr)num);
						continue;
					case 93:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards9 = specifyStandards;
						isChecked = this.checkboxAllOpens.IsChecked;
						bool useAllOpens2;
						if (isChecked == null)
						{
							useAllOpens2 = false;
						}
						else
						{
							isChecked = this.checkboxAllOpens.IsChecked;
							useAllOpens2 = isChecked.Value;
						}
						userPresetSpecifyStandards9.UseAllOpens = useAllOpens2;
						bool flag = true;
						num = (short)699400251;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 94:
						num = (short)259719253;
						num2 = (int)((IntPtr)num);
						continue;
					case 95:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.UnknownThruUseReflects;
						bool flag = true;
						num = (short)97124374;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 96:
						if (this.tabControlNports.Visibility == Visibility.Visible)
						{
							num = (short)378077291;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_202;
					case 97:
						num = (short)1047199784;
						num2 = (int)((IntPtr)num);
						continue;
					case 98:
					{
						UserPresetSpecifyStandards userPresetSpecifyStandards10 = specifyStandards;
						isChecked = this.checkboxOpenFixtureA.IsChecked;
						bool useOpenA2;
						if (isChecked == null)
						{
							useOpenA2 = false;
						}
						else
						{
							isChecked = this.checkboxOpenFixtureA.IsChecked;
							useOpenA2 = isChecked.Value;
						}
						userPresetSpecifyStandards10.UseOpenA1 = useOpenA2;
						bool flag = true;
						num = (short)1599012911;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 99:
						num = (short)364904493;
						num2 = (int)((IntPtr)num);
						continue;
					case 100:
						if (specifyStandards.AdvancedSettingsExpanded != this.expanderAdvancedSettings.IsExpanded)
						{
							num = (short)980680776;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_154;
					case 101:
						if (isChecked.Value)
						{
							num = (short)257622054;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 102:
						if (specifyStandards.AdvancedSettingsNPortExpanded != this.expanderAdvancedSettingsNport.IsExpanded)
						{
							num = (short)1701380159;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					case 103:
						return;
					case 104:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.UnknownThruUseReflects;
						bool flag = true;
						num = (short)1479737393;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 105:
					{
						specifyStandards.InFixtureThruType = PresetThruTypesBetweenFixtures.KnownThru;
						bool flag = true;
						num = (short)1526071346;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 106:
					{
						bool useOpenB2 = specifyStandards.UseOpenB1;
						isChecked = this.checkboxOpenFixtureB.IsChecked;
						if (!(useOpenB2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)316932193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_57;
					}
					case 107:
						num = (short)959512678;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_57:
					num = (short)939720704;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D4:
					num = (short)588316705;
					num2 = (int)((IntPtr)num);
					continue;
					IL_109:
					isChecked = this.rbUnknownThruUseReflects.IsChecked;
					num = (short)1181679670;
					num2 = (int)((IntPtr)num);
					continue;
					IL_154:
					num = (short)2091581507;
					num2 = (int)((IntPtr)num);
					continue;
					IL_202:
					num = (short)196654;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D2:
					isChecked = this.rbKnownThruNPorts.IsChecked;
					num = (short)1594163228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_30A:
					num = (short)598147125;
					num2 = (int)((IntPtr)num);
					continue;
					IL_320:
					num = (short)156434439;
					num2 = (int)((IntPtr)num);
					continue;
					IL_419:
					isChecked = this.rbUnknownThruUseDut.IsChecked;
					num = (short)77660222;
					num2 = (int)((IntPtr)num);
					continue;
					IL_479:
					isChecked = this.rbUnknownThruUseReflectsNports.IsChecked;
					num = (short)551223322;
					num2 = (int)((IntPtr)num);
					continue;
					IL_533:
					isChecked = this.rbKnownThru.IsChecked;
					num = (short)223019022;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5A0:
					bool use2XThru2 = specifyStandards.Use2XThru;
					isChecked = this.checkbox1stThru.IsChecked;
					if (!(use2XThru2 == isChecked.GetValueOrDefault() & isChecked != null))
					{
						num = (short)786694243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_5DB:
					num = (short)798883857;
					num2 = (int)((IntPtr)num);
					continue;
					IL_626:
					isChecked = this.rbUnknownThruUseDutNports.IsChecked;
					num = (short)1879572505;
					num2 = (int)((IntPtr)num);
					continue;
					IL_683:
					num = (short)808583274;
					num2 = (int)((IntPtr)num);
					continue;
					IL_78C:
					num = (short)1164771419;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7A2:
					num = (short)1656094768;
					num2 = (int)((IntPtr)num);
					continue;
					IL_83A:
					num = (short)1403322432;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8AD:
					num = (short)1748500550;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9AA:
					num = (short)212860970;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B69:
					num = (short)693829676;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00101678 File Offset: 0x000FF878
		public bool NeedSaveNPortOpenFixtures()
		{
			short num = (short)339607552;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
				num = (short)1654456328;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					UserPresetSpecifyStandards specifyStandards;
					switch (num2)
					{
					case 0:
					{
						string nportOpenFixtureNames;
						FixtureNames fixtureName;
						if (!nportOpenFixtureNames.Contains(fixtureName.ToString()))
						{
							num = (short)43974661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					}
					case 1:
					{
						string nportOpenFixtureNames;
						FixtureNames fixtureName;
						if (nportOpenFixtureNames.Contains(fixtureName.ToString()))
						{
							num = (short)487718915;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					}
					case 2:
						num = (short)471662592;
						num = (short)1715404800;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						num = (short)748136878;
						short num3 = num;
						num = (short)865905070;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_101;
						default:
						{
							num = (short)672989184;
							if (num == 0)
							{
							}
							bool result = true;
							num = (short)1885798411;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
					case 11:
					case 15:
					{
						bool result;
						return result;
					}
					case 5:
					{
						bool result = true;
						num = (short)744030223;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 12:
						num = (short)2100232201;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						return false;
					case 8:
						goto IL_101;
					case 9:
					{
						UCtrlSelectStd[] array;
						if (num4 >= array.Length)
						{
							num = (short)908132356;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)141819905;
						if (num == 0)
						{
						}
						num = (short)37814286;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						if (specifyStandards == null)
						{
							num = (short)361234445;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string nportOpenFixtureNames = specifyStandards.NPortOpenFixtureNames;
						bool result = false;
						UCtrlSelectStd[] array = userControlOpenShortFixtureA1B;
						num4 = 0;
						num = (short)471007244;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						return false;
					case 14:
					{
						UCtrlSelectStd[] array;
						UCtrlSelectStd uctrlSelectStd = array[num4];
						FixtureNames fixtureName = uctrlSelectStd.FixtureName;
						if (uctrlSelectStd.UseOpenStd)
						{
							num = (short)1298989058;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1292566529;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_101:
					if (userControlOpenShortFixtureA1B.Length < 1)
					{
						num = (short)2017853447;
						num2 = (int)((IntPtr)num);
						continue;
					}
					specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
					num = (short)1406533642;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1FA:
					num4++;
					num = (short)1658716166;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00101928 File Offset: 0x000FFB28
		public bool NeedSaveNPortShortFixtures()
		{
			short num = (short)815136768;
			switch (num)
			{
			}
			for (;;)
			{
				UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
				num = (short)1242038280;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					UserPresetSpecifyStandards specifyStandards;
					switch (num2)
					{
					case 0:
					{
						string nportShortFixtureNames;
						FixtureNames fixtureName;
						if (!nportShortFixtureNames.Contains(fixtureName.ToString()))
						{
							num = (short)337444869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					}
					case 1:
					{
						string nportShortFixtureNames;
						FixtureNames fixtureName;
						if (nportShortFixtureNames.Contains(fixtureName.ToString()))
						{
							num = (short)1583153155;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F7;
					}
					case 2:
						num = (short)780009472;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						num = (short)1215102976;
						num = (short)1468306704;
						short num3 = num;
						num = (short)84382992;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F0;
						default:
						{
							num = (short)1462829056;
							if (num == 0)
							{
							}
							bool result = true;
							num = (short)1784217611;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 4:
					case 11:
					case 15:
					{
						bool result;
						return result;
					}
					case 5:
					{
						bool result = true;
						num = (short)1118830607;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					case 12:
						num = (short)946667529;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						return false;
					case 8:
						goto IL_F0;
					case 9:
					{
						UCtrlSelectStd[] array;
						if (num4 >= array.Length)
						{
							num = (short)789905412;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1092288526;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						if (specifyStandards == null)
						{
							num = (short)2019688461;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string nportShortFixtureNames = specifyStandards.NPortShortFixtureNames;
						bool result = false;
						UCtrlSelectStd[] array = userControlOpenShortFixtureA1B;
						num4 = 0;
						num = (short)1444478988;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
						return false;
					case 14:
					{
						UCtrlSelectStd[] array;
						UCtrlSelectStd uctrlSelectStd = array[num4];
						FixtureNames fixtureName = uctrlSelectStd.FixtureName;
						if (uctrlSelectStd.UseShortStd)
						{
							num = (short)1683095554;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2110128129;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_F0:
					if (userControlOpenShortFixtureA1B.Length < 1)
					{
						num = (short)1645019137;
						if (num == 0)
						{
						}
						num = (short)1184890887;
						num2 = (int)((IntPtr)num);
						continue;
					}
					specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
					num = (short)1633288202;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F7:
					num4++;
					num = (short)1666383878;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00101BD4 File Offset: 0x000FFDD4
		public string GetNPortShortFixtureString()
		{
			short num = (short)1925971968;
			switch (num)
			{
			default:
			{
				num = (short)1183514625;
				if (num != 0)
				{
				}
				StringBuilder stringBuilder;
				for (;;)
				{
					UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
					bool flag = true;
					stringBuilder = new StringBuilder();
					UCtrlSelectStd[] array = userControlOpenShortFixtureA1B;
					int num2 = 0;
					num = (short)296026114;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)2145517568;
						switch (num3)
						{
						case 0:
						case 2:
							num = (short)1639448579;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							UCtrlSelectStd uctrlSelectStd;
							if (uctrlSelectStd.UseShortStd)
							{
								num = (short)1680539655;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_DC;
						}
						case 3:
						{
							num = (short)293719312;
							short num4 = num;
							num = (short)1555614992;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_AE;
							default:
							{
								num = (short)937230336;
								if (num == 0)
								{
								}
								if (num2 >= array.Length)
								{
									num = (short)522911750;
									num3 = (int)((IntPtr)num);
									continue;
								}
								UCtrlSelectStd uctrlSelectStd = array[num2];
								num = (short)1869676545;
								num3 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						case 4:
						case 5:
							goto IL_DC;
						case 6:
							goto IL_1FB;
						case 7:
							num = (short)1009385480;
							num3 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							if (flag)
							{
								num = (short)1083441161;
								num3 = (int)((IntPtr)num);
								continue;
							}
							stringBuilder.Append(",");
							UCtrlSelectStd uctrlSelectStd;
							stringBuilder.Append(uctrlSelectStd.FixtureName.ToString());
							goto IL_AE;
						}
						case 9:
						{
							UCtrlSelectStd uctrlSelectStd;
							stringBuilder.Append(uctrlSelectStd.FixtureName.ToString());
							flag = false;
							num = (short)882638852;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_AE:
						num = (short)2067070981;
						num3 = (int)((IntPtr)num);
						continue;
						IL_DC:
						num2++;
						num = (short)1264779264;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_1FB:
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00101DE4 File Offset: 0x000FFFE4
		public string GetNPortOpenFixtureString()
		{
			short num = (short)95617024;
			switch (num)
			{
			default:
			{
				num = (short)312752661;
				short num2 = num;
				num = (short)1989229077;
				StringBuilder stringBuilder;
				UCtrlSelectStd uctrlSelectStd;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_1CB:
					stringBuilder.Append(",");
					stringBuilder.Append(uctrlSelectStd.FixtureName.ToString());
					num = (short)242089990;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1521745920;
					if (num != 0)
					{
						goto IL_1A3;
					}
					goto IL_1A3;
				}
				bool flag;
				int num4;
				UCtrlSelectStd[] array;
				for (;;)
				{
					IL_66:
					switch (num3)
					{
					case 0:
					case 5:
						num = (short)1333395463;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						stringBuilder.Append(uctrlSelectStd.FixtureName.ToString());
						flag = false;
						num = (short)2014904329;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						if (flag)
						{
							num = (short)433061889;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1CB;
					case 3:
						if (uctrlSelectStd.UseOpenStd)
						{
							num = (short)837353480;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9A;
					case 4:
						goto IL_20B;
					case 6:
					case 9:
						goto IL_9A;
					case 7:
						if (num4 >= array.Length)
						{
							num = (short)966393860;
							num3 = (int)((IntPtr)num);
							continue;
						}
						uctrlSelectStd = array[num4];
						num = (short)401211395;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)439681024;
						num = (short)863043585;
						if (num == 0)
						{
						}
						num = (short)1828978690;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_9A:
					num4++;
					num = (short)723189760;
					num3 = (int)((IntPtr)num);
				}
				goto IL_1A3;
				IL_20B:
				return stringBuilder.ToString();
				IL_1A3:
				UCtrlSelectStd[] userControlOpenShortFixtureA1B = this.GetUserControlOpenShortFixtureA1B16();
				flag = true;
				stringBuilder = new StringBuilder();
				array = userControlOpenShortFixtureA1B;
				num4 = 0;
				num = (short)1445003269;
				num3 = (int)((IntPtr)num);
				goto IL_66;
			}
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00102004 File Offset: 0x00100204
		public void LoadUserPresetSettings()
		{
			short num = (short)654770176;
			switch (num)
			{
			default:
			{
				num = (short)167837723;
				int num2 = (int)((IntPtr)num);
				UserPresetSpecifyStandards specifyStandards;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 5:
					case 17:
					case 19:
					case 29:
					case 30:
						goto IL_600;
					case 1:
						num = (short)188350478;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.KnownThru)
						{
							num = (short)1115357202;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2022768665;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.UnknownThruUseReflects)
						{
							num = (short)646184967;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_600;
					case 4:
					{
						string[] openFixtures = specifyStandards.NPortOpenFixtureNames.Split(new char[]
						{
							','
						});
						string[] shortFixtures = specifyStandards.NPortShortFixtureNames.Split(new char[]
						{
							','
						});
						this.CheckOpenShortFixturesNPort(openFixtures, shortFixtures);
						this.checkboxAllOpens.IsChecked = new bool?(specifyStandards.UseAllOpens);
						this.checkboxAllShorts.IsChecked = new bool?(specifyStandards.UseAllShorts);
						num = (short)1568473110;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						this.rbUnknownThruUseDut.IsChecked = new bool?(true);
						num = (short)1787953157;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						this.rbUnknownThruUseReflects.IsChecked = new bool?(true);
						num = (short)405143582;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						this.expanderAdvancedSettings.IsExpanded = specifyStandards.AdvancedSettingsExpanded;
						this.checkboxOpenFixtureA.IsChecked = new bool?(specifyStandards.UseOpenA1);
						this.checkboxOpenFixtureB.IsChecked = new bool?(specifyStandards.UseOpenB1);
						this.checkboxShortFixtureA.IsChecked = new bool?(specifyStandards.UseShortA1);
						this.checkboxShortFixtureB.IsChecked = new bool?(specifyStandards.UseShortB1);
						this.checkbox1stThru.IsChecked = new bool?(specifyStandards.Use2XThru);
						this.checkbox2ndThru.IsChecked = new bool?(specifyStandards.Use2nd2XThru);
						this.checkboxFixturedDut.IsChecked = new bool?(specifyStandards.UseFixturedDut);
						num = (short)1547239426;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						this.expanderAdvancedSettingsNport.IsExpanded = specifyStandards.AdvancedSettingsNPortExpanded;
						num = (short)1610154005;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.UnknownThruUseReflects)
						{
							num = (short)1714421786;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_600;
					case 11:
						if (specifyStandards != null)
						{
							num = (short)250347521;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 12:
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)1073414175;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)959971338;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (this.tabControlNports.Visibility == Visibility.Visible)
						{
							num = (short)599195657;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_600;
					case 14:
					{
						UserPresetDescribeFixture describeFixture;
						if (describeFixture == null)
						{
							num = (short)667549724;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.UpdateCmdUI();
						num = (short)1732313111;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						return;
					case 16:
						this.rbKnownThruNPorts.IsChecked = new bool?(true);
						num = (short)1666056209;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						this.rbKnownThru.IsChecked = new bool?(true);
						break;
					case 20:
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.KnownThru)
						{
							num = (short)650182672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)6815756;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					{
						UserPresetDescribeFixture describeFixture;
						if (!describeFixture.UseThrus)
						{
							num = (short)1705312260;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.checkboxNportOneGroupTHRUs.IsChecked = new bool?(specifyStandards.UseOneGroupThrus);
						num = (short)60751896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
					case 24:
						num = (short)1490747412;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (this.gridFixtureAB.Visibility == Visibility.Visible)
						{
							num = (short)1992097800;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2101411853;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)2101346305;
						if (num == 0)
						{
						}
						if (specifyStandards.InFixtureThruType == PresetThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)387448838;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1775173635;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						this.rbUnknownThruUseReflectsNports.IsChecked = new bool?(true);
						num = (short)890175507;
						num2 = (int)((IntPtr)num);
						continue;
					case 27:
						goto IL_B4;
					case 28:
						goto IL_5F6;
					case 31:
					{
						num = (short)800656000;
						short num3 = num;
						num = (short)1320880768;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)653131776;
							if (num == 0)
							{
							}
							this.rbUnknownThruUseDutNports.IsChecked = new bool?(true);
							num = (short)1584463872;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_B4;
					}
					num = (short)805568541;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B4:
					if (!base.IsInitialized)
					{
						num = (short)569835535;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						specifyStandards = AFRUserPreset.Instance.SpecifyStandards;
						UserPresetDescribeFixture describeFixture = AFRUserPreset.Instance.DescribeFixture;
						num = (short)1725497355;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_5F6:
				num = (short)2026176512;
				return;
				IL_600:
				this.theAFR.UserSetThruLengthBetweenLeftRightFixtures = specifyStandards.InFixtureThruLen;
				return;
			}
			}
		}

		// Token: 0x04000721 RID: 1825
		private WizardWindow _window;

		// Token: 0x04000722 RID: 1826
		private bool previousSettingsLoaded;

		// Token: 0x04000723 RID: 1827
		private bool _ignoreUIEvents;
	}
}
