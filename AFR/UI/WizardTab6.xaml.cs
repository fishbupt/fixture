using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using AFR.Data;

namespace AFR.UI
{
	// Token: 0x020000D7 RID: 215
	public partial class WizardTab6 : System.Windows.Controls.UserControl
	{
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x000E5124 File Offset: 0x000E3324
		private WizardWindow theWindow
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1694892034;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_C3;
					case 1:
						goto IL_8D;
					case 2:
					{
						num = (short)213298576;
						short num3 = num;
						num = (short)1395371408;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_8D;
						default:
							num = (short)261488640;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					num = (short)2101673985;
					if (num == 0)
					{
					}
					num = (short)1181745152;
					if (this.wizardWindow_0 == null)
					{
						num = (short)1422721025;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_8D:
					this.wizardWindow_0 = (Window.GetWindow(this) as WizardWindow);
					num = (short)837287936;
					num2 = (int)((IntPtr)num);
				}
				IL_C3:
				return this.wizardWindow_0;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x000E51FC File Offset: 0x000E33FC
		private AutoFixtureRemoval theAFR
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1589332194;
				short num2 = num;
				num = (short)1161251042;
				switch (num2 == num)
				{
				default:
					num = (short)1061027841;
					if (num == 0)
					{
					}
					num = (short)1740570624;
					if (num == 0)
					{
					}
					num = (short)1283653632;
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00002790 File Offset: 0x00000990
		public WizardTab6()
		{
			this.InitializeComponent();
			this.FixturedDUTFiles = new ObservableCollection<AFRBatchFixturedDUTFile>();
			this.dataGrid_0.ItemsSource = this.FixturedDUTFiles;
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000E5270 File Offset: 0x000E3470
		public void UpdateUI()
		{
			short num = (short)1978007596;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					this.textBlock_7.Text = string.Format("PNA Format", Array.Empty<object>());
					num = (short)2124414991;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this.theAFR.UseStdShortFixtureB)
					{
						num = (short)1316093969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_F5;
				case 2:
					if (this.theAFR.UseStdOpenFixtureB)
					{
						num = (short)69861421;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_528;
				case 3:
					this.illustrationFixturedDut_0.IsAAPrime = true;
					num = (short)1768226863;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					text += "+";
					num = (short)962789428;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.KnownThru)
					{
						num = (short)715718676;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1852768284;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					this.textBlock_6.Text = "Touchstone";
					num = (short)424804391;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					this.textBlock_6.Text = "Citifile";
					num = (short)1710030860;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					if (this.theAFR.FixtureFilePortOrientation == FixtureFilePortOrientationOption.PNA)
					{
						num = (short)1645019136;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)546832400;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (this.theAFR.UseStdOpenFixtureA)
					{
						num = (short)733151268;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_56E;
				case 10:
					goto IL_2B2;
				case 11:
				case 22:
					text = string.Empty;
					num = (short)641990704;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
				case 39:
				case 58:
					break;
				case 13:
					this.textBlock_3.Text = "Computed using fixtured DUT measurements";
					num = (short)1794441245;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						num = (short)742064141;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1F4;
				case 15:
					goto IL_A1E;
				case 16:
					if (this.theAFR.FixtureFilePortOrientation == FixtureFilePortOrientationOption.PLTS)
					{
						num = (short)1841102874;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textBlock_7.Text = string.Format("ADS Format", Array.Empty<object>());
					num = (short)1986330677;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					num = (short)773849130;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					if (this.theAFR.IsDifferential)
					{
						num = (short)975765523;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textBlock_1.Text = "Single-Ended";
					num = (short)192806934;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					this.textBlock_1.Text = "Differential";
					num = (short)1999634443;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					this.textBlock_3.Text = string.Format("Known thru length = {0}", this.theAFR.UserSetThruLengthBetweenLeftRightFixtures);
					num = (short)551747619;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					if (this.theAFR.FixtureFileType == DataFileTypes.TouchStone)
					{
						num = (short)1696727046;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2147090463;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					goto IL_56E;
				case 24:
				case 37:
					this.textBlock_0.Text = string.Format("{0} Ports", this.theAFR.NumOfMeasurementPorts);
					num = (short)23986194;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					goto IL_73;
				case 26:
					this.textBlock_7.Text = string.Format("PLTS Format", Array.Empty<object>());
					num = (short)890699835;
					num2 = (int)((IntPtr)num);
					continue;
				case 27:
					goto IL_528;
				case 28:
					if (this.theAFR.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseReflects)
					{
						num = (short)1985806382;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1592131598;
					num2 = (int)((IntPtr)num);
					continue;
				case 29:
				case 35:
				case 51:
					goto IL_1F4;
				case 30:
					this.textBlock_6.Text = "Touchstone 2";
					num = (short)1660420154;
					num2 = (int)((IntPtr)num);
					continue;
				case 31:
					if (this.theAFR.FixtureFileType == DataFileTypes.TouchStone2)
					{
						num = (short)1490223134;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1546387519;
					num2 = (int)((IntPtr)num);
					continue;
				case 32:
					goto IL_46C;
				case 33:
					if (!string.IsNullOrEmpty(text))
					{
						num = (short)1277755435;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_46C;
				case 34:
					if (!string.IsNullOrEmpty(text))
					{
						num = (short)1597636612;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1D2;
				case 36:
					num = (short)2146631713;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					text += "+";
					num = (short)2105147453;
					num2 = (int)((IntPtr)num);
					continue;
				case 40:
					goto IL_174;
				case 41:
					text += "+";
					num = (short)1192034344;
					num2 = (int)((IntPtr)num);
					continue;
				case 42:
					if (!string.IsNullOrEmpty(text))
					{
						num = (short)361431078;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_89;
				case 43:
					text += "+";
					num = (short)516751392;
					num2 = (int)((IntPtr)num);
					continue;
				case 44:
					goto IL_304;
				case 45:
					num = (short)1262485538;
					num2 = (int)((IntPtr)num);
					continue;
				case 46:
					this.textBlock_3.Text = "Computed using reflects";
					goto IL_2D8;
				case 47:
					goto IL_24C;
				case 48:
					if (this.theAFR.UseStd2XThru)
					{
						num = (short)54591545;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2B2;
				case 49:
					num = (short)1014825015;
					num2 = (int)((IntPtr)num);
					continue;
				case 50:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)1772814339;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_24C;
				case 52:
					goto IL_1D2;
				case 53:
				case 59:
					goto IL_A2F;
				case 54:
					this.illustrationFixturedDut_0.IsOnePort = (this.theAFR.IsOnlyOneFixture && this.theAFR.GatingOnDutMeasurement);
					num = (short)927334450;
					num2 = (int)((IntPtr)num);
					continue;
				case 55:
					num = (short)1670905856;
					if (!string.IsNullOrEmpty(text))
					{
						num = (short)1440546857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_174;
				case 56:
					goto IL_F5;
				case 57:
					text = "2X-Thru";
					num = (short)675020810;
					num2 = (int)((IntPtr)num);
					continue;
				case 60:
					this.viewbox_0.Visibility = Visibility.Visible;
					this.button_6.Visibility = Visibility.Collapsed;
					num = (short)1669464088;
					num2 = (int)((IntPtr)num);
					continue;
				case 61:
					goto IL_89;
				case 62:
					if (this.theAFR.UseStdShortFixtureA)
					{
						num = (short)1003749425;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_73;
				case 63:
					if (this.theAFR.FixtureFileType == DataFileTypes.ADS)
					{
						num = (short)1515585543;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_304;
				}
				num = (short)159055880;
				num2 = (int)((IntPtr)num);
				continue;
				IL_73:
				num = (short)2136473601;
				num2 = (int)((IntPtr)num);
				continue;
				IL_89:
				text += "Short B";
				num = (short)87228472;
				num2 = (int)((IntPtr)num);
				continue;
				IL_F5:
				this.illustrationFixturedDut_0.IsSingleEnded = this.theAFR.IsSingleEnded;
				this.illustrationFixturedDut_0.CorrectMatch = this.theAFR.CorrectMatch;
				this.illustrationFixturedDut_0.CorrectLength = this.theAFR.CorrectLength;
				num = (short)1286471734;
				num2 = (int)((IntPtr)num);
				continue;
				IL_174:
				text += "Short A";
				num = (short)1268711449;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1D2:
				text += "Open B";
				num = (short)598933531;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1F4:
				this.checkBox_0.IsChecked = new bool?(UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set);
				num = (short)1005191189;
				num2 = (int)((IntPtr)num);
				continue;
				IL_24C:
				this.illustrationFixturedDut_0.Update();
				this.textBlock_2.Text = text;
				num = (short)493944837;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2B2:
				num = (short)616235017;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2D8:
				num = (short)535887923;
				num2 = (int)((IntPtr)num);
				continue;
				IL_56E:
				num = (short)943089489;
				short num3 = num;
				num = (short)677472081;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_2D8;
				default:
					num = (short)1475739648;
					if (num == 0)
					{
					}
					num = (short)1887895554;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_304:
				if (this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)488702012;
					num2 = (int)((IntPtr)num);
					continue;
				}
				this.viewbox_0.Visibility = Visibility.Collapsed;
				this.button_6.Visibility = Visibility.Visible;
				num = (short)881328165;
				num2 = (int)((IntPtr)num);
				continue;
				IL_46C:
				text += "Open A";
				num = (short)1031208983;
				num2 = (int)((IntPtr)num);
				continue;
				IL_528:
				num = (short)2102591550;
				num2 = (int)((IntPtr)num);
			}
			IL_A1E:
			num = (short)736362497;
			if (num == 0)
			{
			}
			IL_A2F:
			this.method_0();
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000E5CB4 File Offset: 0x000E3EB4
		public void Selected()
		{
			short num = (short)1225107014;
			short num2 = num;
			num = (short)500016710;
			switch (num2 == num)
			{
			default:
				num = (short)540278785;
				if (num == 0)
				{
				}
				num = (short)185401344;
				if (num == 0)
				{
				}
				num = (short)119668736;
				this.UpdateUI();
				return;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000E5D24 File Offset: 0x000E3F24
		private void method_0()
		{
			for (;;)
			{
				this.dockPanel_0.Visibility = Visibility.Collapsed;
				this.dockPanel_1.Visibility = Visibility.Collapsed;
				this.dockPanel_2.Visibility = Visibility.Collapsed;
				this.dockPanel_3.Visibility = Visibility.Collapsed;
				this.dockPanel_4.Visibility = Visibility.Collapsed;
				this.dockPanel_5.Visibility = Visibility.Collapsed;
				short num = (short)1496055818;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					AFRWorker worker;
					switch (num2)
					{
					case 0:
					case 14:
						this.illustration2XThru_0.Update();
						num = (short)1596784661;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_461;
					case 2:
						goto IL_29;
					case 3:
						this.theAFR.CreateWorker();
						num = (short)339804162;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						FixtureStandard stdSecond2XThru = worker.StdSecond2XThru;
						this.dockPanel_1.Visibility = Visibility.Visible;
						this.illustrationFixtureBTB_0.IsSingleEnded = this.theAFR.IsSingleEnded;
						this.illustrationFixtureBTB_0.CorrectMatch = this.theAFR.CorrectMatch;
						this.illustrationFixtureBTB_0.CorrectLength = this.theAFR.CorrectLength;
						this.illustrationFixtureBTB_0.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
						this.illustrationFixtureBTB_0.Update();
						num = (short)1144782849;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_D1;
					case 6:
						goto IL_66D;
					case 7:
					{
						FixtureStandard std2XThru = worker.Std2XThru;
						this.dockPanel_0.Visibility = Visibility.Visible;
						this.illustration2XThru_0.IsSingleEnded = this.theAFR.IsSingleEnded;
						this.illustration2XThru_0.CorrectMatch = this.theAFR.CorrectMatch;
						this.illustration2XThru_0.CorrectLength = this.theAFR.CorrectLength;
						this.illustration2XThru_0.IsZeroThru = this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures;
						num = (short)697368595;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (worker.IsStdSecond2XThruUsed)
						{
							num = (short)204996609;
							if (num == 0)
							{
							}
							num = (short)245956612;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_461;
					case 9:
						if (worker.IsStdBOpenUsed)
						{
							num = (short)1809514514;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A3;
					case 10:
						if (this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1080885274;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1155989529;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						this.illustration2XThru_0.IsAAPrime = true;
						num = (short)1499594752;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_3A3;
					case 13:
					{
						num = (short)1838346582;
						short num3 = num;
						num = (short)473624918;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F2;
						default:
						{
							num = (short)1866137600;
							if (num == 0)
							{
							}
							FixtureStandard stdAOpen = worker.StdAOpen;
							this.dockPanel_2.Visibility = Visibility.Visible;
							this.illustrationFixtureA_0.IsSingleEnded = this.theAFR.IsSingleEnded;
							this.illustrationFixtureA_0.IsShort = false;
							this.illustrationFixtureA_0.IsOpen = true;
							this.illustrationFixtureA_0.Update();
							num = (short)2095054865;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 15:
					{
						FixtureStandard stdBShort = worker.StdBShort;
						this.dockPanel_5.Visibility = Visibility.Visible;
						this.illustrationFixtureB_1.IsSingleEnded = this.theAFR.IsSingleEnded;
						this.illustrationFixtureB_1.CorrectMatch = this.theAFR.CorrectMatch;
						this.illustrationFixtureB_1.CorrectLength = this.theAFR.CorrectLength;
						this.illustrationFixtureB_1.IsShort = true;
						this.illustrationFixtureB_0.IsOpen = false;
						this.illustrationFixtureB_1.Update();
						num = (short)32112646;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						FixtureStandard stdAShort = worker.StdAShort;
						this.dockPanel_3.Visibility = Visibility.Visible;
						this.illustrationFixtureA_1.IsSingleEnded = this.theAFR.IsSingleEnded;
						this.illustrationFixtureA_1.IsShort = true;
						this.illustrationFixtureA_1.IsOpen = false;
						this.illustrationFixtureA_1.Update();
						num = (short)1123549189;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						goto IL_69;
					case 18:
					{
						num = (short)1727332352;
						FixtureStandard stdBOpen = worker.StdBOpen;
						this.dockPanel_4.Visibility = Visibility.Visible;
						this.illustrationFixtureB_0.IsSingleEnded = this.theAFR.IsSingleEnded;
						this.illustrationFixtureB_0.CorrectMatch = this.theAFR.CorrectMatch;
						this.illustrationFixtureB_0.CorrectLength = this.theAFR.CorrectLength;
						this.illustrationFixtureB_0.IsShort = false;
						this.illustrationFixtureB_0.IsOpen = true;
						this.illustrationFixtureB_0.Update();
						num = (short)1974927372;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1926234123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.illustration2XThru_0.IsAAPrime = this.theAFR.UseStdSecond2XThru;
						num = (short)1641938958;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (worker.IsStdBShortUsed)
						{
							goto IL_F2;
						}
						goto IL_66D;
					case 21:
						goto IL_9D;
					case 22:
						if (worker.IsStdAShortUsed)
						{
							num = (short)683409424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D1;
					case 23:
						if (worker.IsStd2XThruUsed)
						{
							num = (short)1873870855;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9D;
					case 24:
						if (worker.IsStdAOpenUsed)
						{
							num = (short)1530003469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 25:
						if (this.theAFR.Worker == null)
						{
							num = (short)1084817411;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					case 26:
						goto IL_674;
					}
					break;
					IL_29:
					worker = this.theAFR.Worker;
					num = (short)1296498711;
					num2 = (int)((IntPtr)num);
					continue;
					IL_69:
					num = (short)1403322390;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9D:
					num = (short)915734536;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D1:
					num = (short)769523721;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F2:
					num = (short)1053229071;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A3:
					num = (short)879099924;
					num2 = (int)((IntPtr)num);
					continue;
					IL_461:
					num = (short)674103320;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_66D:
			this.method_1();
			return;
			IL_674:
			this.dockPanel_0.Visibility = Visibility.Visible;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000E63B4 File Offset: 0x000E45B4
		private void method_1()
		{
			short num = (short)110362624;
			switch (num)
			{
			default:
			{
				num = (short)152502307;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						num = (short)1884749838;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						this.image_4.Visibility = Visibility.Hidden;
						num = (short)1235091474;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 24:
					case 43:
					case 64:
						num = (short)1424556058;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1083047998;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					case 29:
					case 30:
					case 68:
						num = (short)36700225;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 38:
					case 40:
					case 51:
						num = (short)403898420;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						this.image_0.Visibility = Visibility.Hidden;
						num = (short)665649209;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)1112604687;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						this.image_3.Visibility = Visibility.Hidden;
						num = (short)67895332;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					case 15:
					case 20:
					case 69:
						break;
					case 11:
					{
						AFRWorker worker;
						FixtureStandard stdSecond2XThru = worker.StdSecond2XThru;
						FixtureStandardDataOption dataState = stdSecond2XThru.DataState;
						num = (short)518127675;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						AFRWorker worker;
						FixtureStandard stdAOpen = worker.StdAOpen;
						FixtureStandardDataOption dataState = stdAOpen.DataState;
						num = (short)1241186349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					case 17:
						goto IL_163;
					case 14:
					case 28:
					case 47:
					case 58:
						num = (short)1162674207;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_5.Text = string.Empty;
							num = (short)443613190;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdBShort;
							this.textBox_5.Text = stdBShort.LoadedFilePath;
							num = (short)922353715;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_5.Text = "Measured";
							num = (short)545194022;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)604962869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 18:
					case 54:
						goto IL_3BA;
					case 19:
					{
						FixtureStandard stdAOpen;
						if (stdAOpen.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)564002860;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_2.Visibility = Visibility.Visible;
						num = (short)2022965280;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						AFRWorker worker;
						if (worker.IsStdAShortUsed)
						{
							num = (short)1211891739;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_621;
					}
					case 22:
					case 56:
					case 62:
					case 63:
						num = (short)1808662599;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					case 36:
						goto IL_621;
					case 25:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_3.Text = string.Empty;
							num = (short)158859286;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdAShort;
							this.textBox_3.Text = stdAShort.LoadedFilePath;
							num = (short)675807288;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_3.Text = "Measured";
							num = (short)1970864191;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1250033668;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 26:
					{
						FixtureStandard stdBOpen;
						if (stdBOpen.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)2079391746;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_4.Visibility = Visibility.Visible;
						num = (short)2101411894;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
					{
						AFRWorker worker;
						FixtureStandard stdAShort = worker.StdAShort;
						FixtureStandardDataOption dataState = stdAShort.DataState;
						num = (short)1933574169;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 31:
					{
						FixtureStandard stdSecond2XThru;
						if (stdSecond2XThru.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1167130672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_1.Visibility = Visibility.Visible;
						num = (short)2106851341;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
					case 55:
						goto IL_22E;
					case 33:
					{
						AFRWorker worker;
						if (worker.IsStdBShortUsed)
						{
							num = (short)1010106409;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 34:
					{
						AFRWorker worker;
						if (worker.IsStdBOpenUsed)
						{
							num = (short)19202094;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BA;
					}
					case 35:
						goto IL_638;
					case 37:
					{
						num = (short)1546606306;
						short num3 = num;
						num = (short)1031296738;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)95617024;
							if (num != 0)
							{
								goto IL_3A3;
							}
							goto IL_3A3;
						}
						break;
					}
					case 39:
						goto IL_B2B;
					case 41:
					{
						AFRWorker worker;
						FixtureStandard stdBShort = worker.StdBShort;
						FixtureStandardDataOption dataState = stdBShort.DataState;
						num = (short)206438416;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 42:
						num = (short)423952413;
						num2 = (int)((IntPtr)num);
						continue;
					case 44:
						this.image_2.Visibility = Visibility.Hidden;
						num = (short)2010382391;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							num = (short)1013776385;
							if (num == 0)
							{
							}
							this.textBox_2.Text = string.Empty;
							num = (short)1811218452;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdAOpen;
							this.textBox_2.Text = stdAOpen.LoadedFilePath;
							num = (short)224460869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_2.Text = "Measured";
							num = (short)765526026;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)234225672;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 46:
					{
						AFRWorker worker;
						FixtureStandard stdBOpen = worker.StdBOpen;
						FixtureStandardDataOption dataState = stdBOpen.DataState;
						num = (short)1325531208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
						this.image_1.Visibility = Visibility.Hidden;
						num = (short)37158929;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						num = (short)95158296;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
					{
						AFRWorker worker;
						if (worker.IsStd2XThruUsed)
						{
							num = (short)1201864770;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A3;
					}
					case 52:
					{
						FixtureStandard stdBShort;
						if (stdBShort.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)549126183;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_5.Visibility = Visibility.Visible;
						num = (short)791412806;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
						num = (short)420741160;
						num2 = (int)((IntPtr)num);
						continue;
					case 57:
						goto IL_3A3;
					case 59:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_1.Text = string.Empty;
							num = (short)672530479;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdSecond2XThru;
							this.textBox_1.Text = stdSecond2XThru.LoadedFilePath;
							num = (short)2065563676;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							num = (short)954138624;
							this.textBox_1.Text = "Measured";
							num = (short)1847132218;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)201326593;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 60:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_0.Text = string.Empty;
							num = (short)1587609605;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard std2XThru;
							this.textBox_0.Text = std2XThru.LoadedFilePath;
							num = (short)219938846;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_0.Text = "Measured";
							num = (short)1441333316;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1494155306;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 61:
					{
						AFRWorker worker;
						if (worker.IsStdAOpenUsed)
						{
							num = (short)1786314764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22E;
					}
					case 65:
					{
						FixtureStandard std2XThru;
						if (std2XThru.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)601948167;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_0.Visibility = Visibility.Visible;
						num = (short)2004156453;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 66:
					{
						AFRWorker worker;
						FixtureStandard std2XThru = worker.Std2XThru;
						FixtureStandardDataOption dataState = std2XThru.DataState;
						num = (short)683540540;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 67:
					{
						AFRWorker worker;
						if (worker.IsStdSecond2XThruUsed)
						{
							num = (short)932380683;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_163;
					}
					case 70:
						return;
					case 71:
					{
						FixtureStandard stdAShort;
						if (stdAShort.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)735117321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.image_3.Visibility = Visibility.Visible;
						num = (short)905248791;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 72:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_4.Text = string.Empty;
							num = (short)691535936;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard stdBOpen;
							this.textBox_4.Text = stdBOpen.LoadedFilePath;
							num = (short)1662582827;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_4.Text = "Measured";
							num = (short)290717699;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)727515185;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_638;
					}
					num = (short)1394606099;
					num2 = (int)((IntPtr)num);
					continue;
					IL_163:
					num = (short)585695293;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22E:
					num = (short)671023125;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A3:
					num = (short)1080492099;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3BA:
					num = (short)1924005921;
					num2 = (int)((IntPtr)num);
					continue;
					IL_621:
					num = (short)1753808930;
					num2 = (int)((IntPtr)num);
					continue;
					IL_638:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1535049728;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						AFRWorker worker = this.theAFR.Worker;
						num = (short)1342242866;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_B2B:
				this.image_5.Visibility = Visibility.Hidden;
				return;
			}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x000E6EFC File Offset: 0x000E50FC
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x000E6F6C File Offset: 0x000E516C
		public ObservableCollection<AFRBatchFixturedDUTFile> FixturedDUTFiles
		{
			[CompilerGenerated]
			get
			{
				short num = (short)174123623;
				short num2 = num;
				num = (short)2048715367;
				switch (num2 == num)
				{
				default:
					num = (short)723189760;
					num = (short)894697473;
					if (num == 0)
					{
					}
					num = (short)217972736;
					if (num == 0)
					{
					}
					return this.observableCollection_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)241434625;
				if (num == 0)
				{
				}
				num = (short)1180574349;
				short num2 = num;
				num = (short)1033314957;
				switch (num2 == num)
				{
				default:
					num = (short)300941312;
					break;
				case true:
					break;
				}
				num = (short)766181376;
				if (num == 0)
				{
				}
				this.observableCollection_0 = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x000E6FDC File Offset: 0x000E51DC
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x000E704C File Offset: 0x000E524C
		private AFRBatchFixtureStandardFile FixtureStandardFile
		{
			[CompilerGenerated]
			get
			{
				short num = (short)402255533;
				short num2 = num;
				num = (short)1101196973;
				switch (num2 == num)
				{
				default:
					num = (short)1484849152;
					num = (short)1074135040;
					if (num == 0)
					{
					}
					num = (short)496369665;
					if (num == 0)
					{
					}
					return this.afrbatchFixtureStandardFile_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1855873210;
				short num2 = num;
				num = (short)388718778;
				switch (num2 == num)
				{
				default:
					num = (short)642580480;
					num = (short)719912961;
					if (num == 0)
					{
					}
					num = (short)1160445952;
					if (num == 0)
					{
					}
					this.afrbatchFixtureStandardFile_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x000E70BC File Offset: 0x000E52BC
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			for (;;)
			{
				this.method_5();
				short num = (short)283770889;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string title;
					OpenFileDialog openFileDialog;
					switch (num2)
					{
					case 0:
						goto IL_24;
					case 1:
					{
						num = (short)926694133;
						short num3 = num;
						num = (short)440285941;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_AC;
						default:
							num = (short)865927168;
							if (num == 0)
							{
							}
							num = (short)1218969601;
							if (num != 0)
							{
								goto IL_AC;
							}
							goto IL_AC;
						}
						break;
					}
					case 2:
						num = (short)1530134528;
						title = "Load 2X Thru Standard Data";
						num = (short)747634689;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1683881986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						title = "Load Thru Standard Data";
						num = (short)658636805;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return;
					case 5:
						goto IL_AC;
					case 6:
						this.FixtureStandardFile = new AFRBatchFixtureStandardFile();
						num = (short)572129280;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (openFileDialog.ShowDialog() == DialogResult.OK)
						{
							num = (short)2047541256;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 8:
					{
						string fileName = openFileDialog.FileName;
						this.FixtureStandardFile.Thru2x_FileA = fileName;
						num = (short)2018836484;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.FixtureStandardFile == null)
						{
							num = (short)1360592902;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24;
					}
					break;
					IL_24:
					title = string.Empty;
					num = (short)1488519171;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AC:
					openFileDialog = new OpenFileDialog();
					openFileDialog.CheckFileExists = true;
					openFileDialog.CheckPathExists = true;
					openFileDialog.Title = title;
					openFileDialog.Multiselect = true;
					openFileDialog.Filter = string.Format("*.s{0}p|*.s{0}p", this.theAFR.NumOfMeasurementPorts);
					num = (short)512884743;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000E72D0 File Offset: 0x000E54D0
		private void Button_FixturedDUT_Load_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)979369984;
			switch (num)
			{
			}
			for (;;)
			{
				this.FixturedDUTFiles.Clear();
				this.method_5();
				string title = string.Empty;
				num = (short)143654922;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					OpenFileDialog openFileDialog;
					switch (num2)
					{
					case 0:
					case 2:
						goto IL_199;
					case 1:
						return;
					case 3:
						this.method_16(this.FixturedDUTFiles[0].FilePath);
						num = (short)1122304001;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					case 9:
						num = (short)1349779461;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						int num3;
						string[] fileNames;
						if (num3 >= fileNames.Length)
						{
							num = (short)717357059;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)906419795;
						short num4 = num;
						num = (short)634248787;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_199;
						default:
						{
							num = (short)509345792;
							if (num == 0)
							{
							}
							string filePath = fileNames[num3];
							AFRBatchFixturedDUTFile afrbatchFixturedDUTFile = new AFRBatchFixturedDUTFile();
							afrbatchFixturedDUTFile.FilePath = filePath;
							int num5;
							afrbatchFixturedDUTFile.FileID = num5;
							num5++;
							this.FixturedDUTFiles.Add(afrbatchFixturedDUTFile);
							num3++;
							num = (short)912261124;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 6:
					{
						num = (short)1110114305;
						if (num == 0)
						{
						}
						int num5 = 0;
						string[] fileNames = openFileDialog.FileNames;
						int num3 = 0;
						num = (short)1624178697;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						title = "Load 2X Thru Standard Data";
						num = (short)641073152;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (openFileDialog.ShowDialog() == DialogResult.OK)
						{
							num = (short)1144717318;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 10:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1119420423;
							num2 = (int)((IntPtr)num);
							continue;
						}
						title = "Load Thru Standard Data";
						num = (short)1216610306;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_199:
					openFileDialog = new OpenFileDialog();
					openFileDialog.CheckFileExists = true;
					openFileDialog.CheckPathExists = true;
					openFileDialog.Title = title;
					openFileDialog.Multiselect = true;
					openFileDialog.Filter = string.Format("*.s{0}p|*.s{0}p", this.theAFR.NumOfMeasurementPorts);
					num = (short)502661120;
					num = (short)1222508552;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x000E755C File Offset: 0x000E575C
		private void Button_FixturedDUT_Del_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)902758400;
			switch (num)
			{
			default:
			{
				num = (short)650969091;
				int num2 = (int)((IntPtr)num);
				List<AFRBatchFixturedDUTFile>.Enumerator enumerator2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_213;
					case 1:
					{
						List<AFRBatchFixturedDUTFile> list;
						try
						{
							num = (short)1181941766;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									AFRBatchFixturedDUTFile afrbatchFixturedDUTFile;
									if (afrbatchFixturedDUTFile != null)
									{
										num = (short)1501429761;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 1:
								{
									AFRBatchFixturedDUTFile afrbatchFixturedDUTFile;
									list.Add(afrbatchFixturedDUTFile);
									num = (short)1761542146;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 3:
									goto IL_17A;
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)1122631685;
										num2 = (int)((IntPtr)num);
										continue;
									}
									AFRBatchFixturedDUTFile afrbatchFixturedDUTFile = enumerator.Current as AFRBatchFixturedDUTFile;
									num = (short)972095488;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
									num = (short)1124663299;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1349648388;
								num2 = (int)((IntPtr)num);
							}
							IL_17A:;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = (short)144572418;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num = (short)1456275457;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										goto IL_1DC;
									case 2:
										if (disposable != null)
										{
											num = (short)461570048;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_1DC;
									}
									break;
								}
							}
							IL_1DC:;
						}
						enumerator2 = list.GetEnumerator();
						num = (short)58523648;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return;
					case 3:
						num = (short)148963329;
						if (num == 0)
						{
						}
						break;
					}
					if (this.FixturedDUTFiles.Count < 1)
					{
						num = (short)721747968;
						num = (short)870055938;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						List<AFRBatchFixturedDUTFile> list = new List<AFRBatchFixturedDUTFile>();
						IEnumerator enumerator = this.dataGrid_0.SelectedItems.GetEnumerator();
						num = (short)553123841;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_213:
				try
				{
					num = (short)1397489668;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_2A1;
						case 1:
							goto IL_2FE;
						case 3:
						{
							if (enumerator2.MoveNext())
							{
								AFRBatchFixturedDUTFile item = enumerator2.Current;
								this.FixturedDUTFiles.Remove(item);
								num = (short)1051590658;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1692866355;
							short num3 = num;
							num = (short)1398675251;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_2A1;
							default:
								num = (short)462028800;
								if (num == 0)
								{
								}
								num = (short)1932591104;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						num = (short)1350303747;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2A1:
						num = (short)1381498881;
						num2 = (int)((IntPtr)num);
					}
					IL_2FE:;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000E7894 File Offset: 0x000E5A94
		private void Button_FixturedDUT_Add_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)72089600;
			switch (num)
			{
			}
			for (;;)
			{
				string title = string.Empty;
				num = (short)1405222924;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					OpenFileDialog openFileDialog;
					int num3;
					string[] fileNames;
					int num4;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					case 11:
						openFileDialog = new OpenFileDialog();
						openFileDialog.CheckFileExists = true;
						openFileDialog.CheckPathExists = true;
						openFileDialog.Title = title;
						openFileDialog.Multiselect = true;
						openFileDialog.Filter = string.Format("*.s{0}p|*.s{0}p", this.theAFR.NumOfFixturePorts);
						num = (short)786563077;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_B5;
					case 3:
						if (this.FixturedDUTFiles.Count > 0)
						{
							num = (short)1016201222;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_127;
					case 4:
					{
						if (num3 >= fileNames.Length)
						{
							num = (short)1893269504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string filePath = fileNames[num3];
						AFRBatchFixturedDUTFile afrbatchFixturedDUTFile = new AFRBatchFixturedDUTFile();
						afrbatchFixturedDUTFile.FilePath = filePath;
						afrbatchFixturedDUTFile.FileID = num4;
						num4++;
						this.FixturedDUTFiles.Add(afrbatchFixturedDUTFile);
						num3++;
						num = (short)1072824327;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						if (openFileDialog.ShowDialog() == DialogResult.OK)
						{
							num = (short)969015298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 6:
						num4 = this.FixturedDUTFiles[this.FixturedDUTFiles.Count - 1].FileID + 1;
						num = (short)1242365962;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 9:
						num = (short)350552064;
						num = (short)854261764;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						title = "Load 2X Thru Standard Data";
						num = (short)511836161;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_127;
					case 12:
					{
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)72220680;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)251118593;
						short num5 = num;
						num = (short)46187521;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_B5;
						default:
							num = (short)2039676929;
							if (num == 0)
							{
							}
							num = (short)509018112;
							if (num == 0)
							{
							}
							title = "Load Thru Standard Data";
							num = (short)1173225483;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_B5:
					num4 = 0;
					num = (short)999882755;
					num2 = (int)((IntPtr)num);
					continue;
					IL_127:
					fileNames = openFileDialog.FileNames;
					num3 = 0;
					num = (short)283639817;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000E7B5C File Offset: 0x000E5D5C
		private void Button_Batch_Run_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)238321347;
			short num2 = num;
			num = (short)1408707;
			switch (num2 == num)
			{
			default:
			{
				num = (short)394985472;
				num = (short)267517953;
				if (num == 0)
				{
				}
				num = (short)2009923584;
				if (num == 0)
				{
				}
				WizardTab6.<Button_Batch_Run_Click>d__23 <Button_Batch_Run_Click>d__;
				<Button_Batch_Run_Click>d__.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				<Button_Batch_Run_Click>d__.wizardTab6_0 = this;
				<Button_Batch_Run_Click>d__.int_0 = -1;
				<Button_Batch_Run_Click>d__.asyncVoidMethodBuilder_0.Start<WizardTab6.<Button_Batch_Run_Click>d__23>(ref <Button_Batch_Run_Click>d__);
				return;
			}
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000E7BF0 File Offset: 0x000E5DF0
		private void method_2()
		{
			short num = (short)895156224;
			switch (num)
			{
			default:
			{
				num = (short)906493952;
				AFRWorker worker = this.theAFR.Worker;
				int num2 = 0;
				IEnumerator<AFRBatchFixturedDUTFile> enumerator = this.FixturedDUTFiles.GetEnumerator();
				try
				{
					num = (short)651886596;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)65536002;
								num3 = (int)((IntPtr)num);
								continue;
							}
							AFRBatchFixturedDUTFile afrbatchFixturedDUTFile = enumerator.Current;
							Console.WriteLine(afrbatchFixturedDUTFile.FilePath);
							this.theAFR.NeedReCharacterize = true;
							this.theAFR.GatingOnDutMeasurement = true;
							Tuple<string, string> tuple = this.method_6(afrbatchFixturedDUTFile.FilePath);
							string text = this.method_4(afrbatchFixturedDUTFile.FilePath, "DUT");
							object obj = WizardTab6.object_0;
							bool flag = false;
							num = (short)1954414593;
							if (num == 0)
							{
							}
							num = (short)1036517379;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_42B;
						case 2:
							goto IL_360;
						case 3:
						{
							num = (short)1010891298;
							short num4 = num;
							num = (short)2050161186;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)1610219520;
								if (num == 0)
								{
								}
								try
								{
									for (;;)
									{
										object obj;
										bool flag;
										Monitor.Enter(obj, ref flag);
										AFRBatchFixturedDUTFile afrbatchFixturedDUTFile;
										worker.LoadStdFixturedDut(afrbatchFixturedDUTFile.FilePath, new Action<RemapPortsArgs>(this.method_9));
										num = (short)1353383947;
										num3 = (int)((IntPtr)num);
										for (;;)
										{
											switch (num3)
											{
											case 0:
												goto IL_112;
											case 1:
												goto IL_300;
											case 2:
											{
												string fixtureBFilePath;
												if (!string.IsNullOrWhiteSpace(fixtureBFilePath))
												{
													num = (short)991297542;
													num3 = (int)((IntPtr)num);
													continue;
												}
												goto IL_112;
											}
											case 3:
												num = (short)1412956167;
												num3 = (int)((IntPtr)num);
												continue;
											case 4:
											case 9:
											{
												Tuple<string, string> tuple;
												worker.SaveFixtureFiles(tuple.Item1, tuple.Item2, this.theAFR.FixtureFileType, FDYDataFormats.RI, this.theAFR.FixtureFilePortOrientation);
												string fixtureAFilePath = worker.GetFixtureAFilePath(tuple.Item1, tuple.Item2, this.theAFR.FixtureFileType);
												string fixtureBFilePath = worker.GetFixtureBFilePath(tuple.Item1, tuple.Item2, this.theAFR.FixtureFileType);
												num = (short)69533706;
												num3 = (int)((IntPtr)num);
												continue;
											}
											case 5:
												num = (short)762183682;
												num3 = (int)((IntPtr)num);
												continue;
											case 6:
											{
												string text;
												string fixtureBFilePath;
												string fixtureAFilePath;
												cr.a(fixtureAFilePath, afrbatchFixturedDUTFile.FilePath, fixtureBFilePath, text);
												num = (short)1778581504;
												num3 = (int)((IntPtr)num);
												continue;
											}
											case 7:
											{
												string fixtureAFilePath;
												if (File.Exists(fixtureAFilePath))
												{
													num = (short)1405157381;
													num3 = (int)((IntPtr)num);
													continue;
												}
												goto IL_112;
											}
											case 8:
											{
												ImpedanceIteratorHelper impedanceIteratorHelper = new ImpedanceIteratorHelper(true, this.theAFR);
												WndMeasureImpedance.IterateAll(this.theAFR, impedanceIteratorHelper.FixtureCharacterList.ToArray(), new Action(impedanceIteratorHelper.SetImpedanceBack));
												num = (short)1050279940;
												num3 = (int)((IntPtr)num);
												continue;
											}
											case 10:
											{
												string text;
												if (!string.IsNullOrWhiteSpace(text))
												{
													num = (short)1348141059;
													num3 = (int)((IntPtr)num);
													continue;
												}
												goto IL_112;
											}
											case 11:
												if (this.bool_0)
												{
													num = (short)1024196616;
													num3 = (int)((IntPtr)num);
													continue;
												}
												worker.Characterize();
												num = (short)1471283209;
												num3 = (int)((IntPtr)num);
												continue;
											}
											break;
											IL_112:
											num2++;
											this.method_3(num2);
											afrbatchFixturedDUTFile.IsApplied = true;
											num = (short)1255866369;
											num3 = (int)((IntPtr)num);
										}
									}
									IL_300:
									break;
								}
								finally
								{
									num = (short)166789122;
									num3 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num3)
										{
										case 0:
										{
											object obj;
											Monitor.Exit(obj);
											num = (short)2007695361;
											num3 = (int)((IntPtr)num);
											continue;
										}
										case 1:
											goto IL_35F;
										}
										bool flag;
										if (!flag)
										{
											break;
										}
										num = (short)1071185920;
										num3 = (int)((IntPtr)num);
									}
									IL_35F:;
								}
								goto IL_360;
							}
							break;
						}
						}
						num = (short)1464991744;
						num3 = (int)((IntPtr)num);
						continue;
						IL_360:
						num = (short)714670081;
						num3 = (int)((IntPtr)num);
					}
					IL_42B:;
				}
				finally
				{
					num = (short)446889986;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							enumerator.Dispose();
							num = (short)175702017;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_485;
						}
						if (enumerator == null)
						{
							break;
						}
						num = (short)136970240;
						num3 = (int)((IntPtr)num);
					}
					IL_485:;
				}
				return;
			}
			}
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000E80B8 File Offset: 0x000E62B8
		private void method_3(int int_0)
		{
			short num = (short)765394945;
			if (num == 0)
			{
			}
			num = (short)1712488211;
			short num2 = num;
			num = (short)689274643;
			switch (num2 == num)
			{
			default:
			{
				num = (short)932315136;
				num = (short)1189543936;
				if (num == 0)
				{
				}
				WizardTab6.<>c__DisplayClass26_0 CS$<>8__locals1 = new WizardTab6.<>c__DisplayClass26_0();
				CS$<>8__locals1.int_0 = int_0;
				CS$<>8__locals1.wizardTab6_0 = this;
				base.Dispatcher.Invoke(new Action(CS$<>8__locals1.method_0));
				return;
			}
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000E814C File Offset: 0x000E634C
		private string method_4(string string_0, string string_1 = "DUT")
		{
			short num = (short)896195765;
			short num2 = num;
			num = (short)1525275829;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1754726400;
				if (num == 0)
				{
				}
				num = (short)516096000;
				num = (short)123011073;
				if (num == 0)
				{
				}
				string path = string.Empty;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_0);
				string extension = Path.GetExtension(string_0);
				string directoryName = Path.GetDirectoryName(string_0);
				path = string.Format("{0}_afr_{2}{1}", fileNameWithoutExtension, extension, string_1);
				return Path.Combine(directoryName, path);
			}
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000E81E8 File Offset: 0x000E63E8
		private void method_5()
		{
			short num = (short)1002290696;
			short num2 = num;
			num = (short)1054588424;
			switch (num2 == num)
			{
			default:
				num = (short)1885929473;
				if (num == 0)
				{
				}
				num = (short)1549074432;
				num = (short)88539136;
				if (num == 0)
				{
				}
				this.progressBar_0.Visibility = Visibility.Hidden;
				this.progressBar_0.Value = 0.0;
				return;
			}
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000E8274 File Offset: 0x000E6474
		private Tuple<string, string> method_6(string string_0)
		{
			short num = (short)499095003;
			short num2 = num;
			num = (short)1328387547;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2144206849;
				if (num == 0)
				{
				}
				num = (short)1969618944;
				num = (short)602406912;
				if (num == 0)
				{
				}
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_0);
				Path.GetExtension(string_0);
				string directoryName = Path.GetDirectoryName(string_0);
				string item = string.Format("{0}_afr", fileNameWithoutExtension);
				return new Tuple<string, string>(directoryName, item);
			}
			}
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000E8304 File Offset: 0x000E6504
		private void Button_Load_2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)701890560;
			switch (num)
			{
			}
			string text;
			for (;;)
			{
				text = string.Empty;
				num = (short)263585795;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						num = (short)2014052353;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D7;
					case 3:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)866254852;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text = "Load Thru Standard Data";
						num = (short)953155586;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1588920320;
						text = "Load 2X Thru Standard Data";
						num = (short)1998979073;
						if (num == 0)
						{
						}
						num = (short)2003566592;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_D7:
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text2 = this.theWindow.OpenFile(text, worker.ThruStdFileExtension, worker.ThruStdFileFilter);
					num = (short)298385410;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_1B9;
						case 1:
							goto IL_1BB;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)77070339;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_7(text2);
							num = (short)2082670221;
							short num3 = num;
							num = (short)159319693;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_DE;
							default:
								num = (short)1766326272;
								if (num == 0)
								{
								}
								num = (short)179503105;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_DE;
						}
						break;
						IL_DE:
						num = (short)1756495872;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1B9:
				IL_1BB:;
			}
			catch (Exception ex)
			{
				string message = text + " Failed: " + ex.Message;
				MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000E851C File Offset: 0x000E671C
		private void method_7(string string_0)
		{
			short num = (short)2124508422;
			short num2 = num;
			num = (short)776039686;
			switch (num2 == num)
			{
			default:
			{
				num = (short)190775296;
				if (num == 0)
				{
				}
				num = (short)366280704;
				num = (short)1058471937;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ThruStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2xThru);
				this.LoadingFixtureIllustration = this.illustration2XThru_0.Clone();
				worker.LoadStd2XThru(string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x000E85E0 File Offset: 0x000E67E0
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x000E8650 File Offset: 0x000E6850
		private FixtureNames? LoadingFixtureName
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1010719335;
				short num2 = num;
				num = (short)1230658151;
				switch (num2 == num)
				{
				default:
					num = (short)1264254977;
					if (num == 0)
					{
					}
					num = (short)1313210368;
					num = (short)159055872;
					if (num == 0)
					{
					}
					return this.nullable_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)909522374;
				short num2 = num;
				num = (short)1579431366;
				switch (num2 == num)
				{
				default:
					num = (short)355467265;
					if (num == 0)
					{
					}
					num = (short)1376845824;
					num = (short)984416256;
					if (num == 0)
					{
					}
					this.nullable_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x000E86C0 File Offset: 0x000E68C0
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x000E8730 File Offset: 0x000E6930
		private StandardTypes? LoadingFixtureStandardType
		{
			[CompilerGenerated]
			get
			{
				short num = (short)745734580;
				short num2 = num;
				num = (short)1362952628;
				switch (num2 == num)
				{
				default:
					num = (short)2073624576;
					if (num == 0)
					{
					}
					num = (short)320733184;
					num = (short)181272577;
					if (num == 0)
					{
					}
					return this.nullable_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)273523592;
				short num2 = num;
				num = (short)1192993672;
				switch (num2 == num)
				{
				default:
					num = (short)1883897857;
					if (num == 0)
					{
					}
					num = (short)1843986432;
					num = (short)1115029504;
					if (num == 0)
					{
					}
					this.nullable_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x000E87A0 File Offset: 0x000E69A0
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x000E8810 File Offset: 0x000E6A10
		private System.Windows.Controls.UserControl LoadingFixtureIllustration
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1013602536;
				short num2 = num;
				num = (short)676419816;
				switch (num2 == num)
				{
				default:
					num = (short)1861287937;
					if (num == 0)
					{
					}
					num = (short)1066860544;
					num = (short)714014720;
					if (num == 0)
					{
					}
					return this.userControl_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2108981561;
				short num2 = num;
				num = (short)1205895481;
				switch (num2 == num)
				{
				default:
					num = (short)526123009;
					if (num == 0)
					{
					}
					num = (short)1887567872;
					num = (short)1722089472;
					if (num == 0)
					{
					}
					this.userControl_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000E8880 File Offset: 0x000E6A80
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x000E88F0 File Offset: 0x000E6AF0
		public RemapPortsArgs FixturedDUtRemapPortArgs
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1166868481;
				if (num == 0)
				{
				}
				num = (short)1597011433;
				short num2 = num;
				num = (short)1703048681;
				switch (num2 == num)
				{
				default:
					num = (short)50003968;
					num = (short)1061355520;
					if (num == 0)
					{
					}
					return this.remapPortsArgs_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1314513276;
				short num2 = num;
				num = (short)2058871164;
				switch (num2 == num)
				{
				default:
					num = (short)1374093313;
					if (num == 0)
					{
					}
					num = (short)1736245248;
					num = (short)1253834752;
					if (num == 0)
					{
					}
					this.remapPortsArgs_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000E8960 File Offset: 0x000E6B60
		private void method_8(RemapPortsArgs remapPortsArgs_1)
		{
			short num = (short)976027648;
			switch (num)
			{
			}
			WndRemapPorts wndRemapPorts;
			System.Windows.Input.Cursor cursor;
			for (;;)
			{
				SParameterDataSet originalDataset = remapPortsArgs_1.OriginalDataset;
				FixtureNames? loadingFixtureName = this.LoadingFixtureName;
				num = (short)1505099790;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
					{
						if (this.LoadingFixtureIllustration == null)
						{
							num = (short)1124990977;
							num2 = (int)((IntPtr)num);
							continue;
						}
						AutoFixtureRemoval theAFR = this.theAFR;
						loadingFixtureName = this.LoadingFixtureName;
						FixtureNames value = loadingFixtureName.Value;
						StandardTypes? loadingFixtureStandardType = this.LoadingFixtureStandardType;
						wndRemapPorts = new WndRemapPorts(theAFR, value, loadingFixtureStandardType.Value, originalDataset, this.LoadingFixtureIllustration, remapPortsArgs_1.TargetDataset);
						wndRemapPorts.Owner = Window.GetWindow(this);
						wndRemapPorts.SetupRemap();
						flag = true;
						cursor = Window.GetWindow(wndRemapPorts).Cursor;
						num = (short)538509319;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_32F;
					case 2:
						remapPortsArgs_1.MapSingleEndedData = wndRemapPorts.MapSingleEndedPorts;
						remapPortsArgs_1.MapMixedModeData = wndRemapPorts.MapMixedModePorts;
						remapPortsArgs_1.FromPortsMap = wndRemapPorts.FromPortsMap;
						remapPortsArgs_1.ToPortsMap = wndRemapPorts.ToPortsMap;
						remapPortsArgs_1.IsAborted = false;
						this.FixturedDUtRemapPortArgs = remapPortsArgs_1;
						num = (short)680198149;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (!flag)
						{
							remapPortsArgs_1.IsAborted = true;
							num = (short)434176008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_EA;
					case 4:
						goto IL_33A;
					case 5:
					case 8:
						goto IL_350;
					case 6:
						if (cursor == System.Windows.Input.Cursors.Wait)
						{
							num = (short)2070413323;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101;
					case 7:
						num = (short)822804480;
						if (wndRemapPorts.NeedShowWindow)
						{
							num = (short)1974665225;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14F;
					case 9:
						num = (short)868352006;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_14F;
					case 11:
						Window.GetWindow(wndRemapPorts).Cursor = System.Windows.Input.Cursors.Arrow;
						num = (short)363855884;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_101;
					case 13:
						goto IL_345;
					case 14:
					{
						if (loadingFixtureName == null)
						{
							num = (short)168951812;
							num2 = (int)((IntPtr)num);
							continue;
						}
						StandardTypes? loadingFixtureStandardType = this.LoadingFixtureStandardType;
						num = (short)2063146734;
						short num3 = num;
						num = (short)606805742;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_EA;
						default:
							num = (short)961675265;
							if (num == 0)
							{
							}
							num = (short)180289536;
							if (num == 0)
							{
							}
							num = (short)1798897679;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 15:
					{
						StandardTypes? loadingFixtureStandardType;
						if (loadingFixtureStandardType == null)
						{
							num = (short)274595853;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)645005312;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_EA:
					num = (short)1657733122;
					num2 = (int)((IntPtr)num);
					continue;
					IL_101:
					flag = wndRemapPorts.ShowDialog().GetValueOrDefault();
					num = (short)1298399242;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14F:
					num = (short)86769667;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_32F:
			throw new Exception("Can NOT remap ports because unknown fixture topology.");
			IL_33A:
			throw new Exception("Can NOT remap ports because unknown fixture name.");
			IL_345:
			throw new Exception("Can NOT remap ports because unknown fixture standard type.");
			IL_350:
			Window.GetWindow(wndRemapPorts).Cursor = cursor;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x000E8CCC File Offset: 0x000E6ECC
		private void method_9(RemapPortsArgs remapPortsArgs_1)
		{
			short num = (short)702100476;
			short num2 = num;
			num = (short)1359426556;
			switch (num2 == num)
			{
			default:
				num = (short)1737621505;
				if (num == 0)
				{
				}
				num = (short)479133696;
				num = (short)1215168512;
				if (num == 0)
				{
				}
				remapPortsArgs_1.MapSingleEndedData = this.FixturedDUtRemapPortArgs.MapSingleEndedData;
				remapPortsArgs_1.MapMixedModeData = this.FixturedDUtRemapPortArgs.MapMixedModeData;
				remapPortsArgs_1.FromPortsMap = this.FixturedDUtRemapPortArgs.FromPortsMap;
				remapPortsArgs_1.ToPortsMap = this.FixturedDUtRemapPortArgs.ToPortsMap;
				remapPortsArgs_1.IsAborted = this.FixturedDUtRemapPortArgs.IsAborted;
				return;
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000E8D8C File Offset: 0x000E6F8C
		private void method_10(System.Windows.Controls.UserControl userControl_1 = null)
		{
			short num = (short)501481473;
			if (num == 0)
			{
			}
			num = (short)760376488;
			short num2 = num;
			num = (short)667708584;
			switch (num2 == num)
			{
			default:
				num = (short)1897267200;
				num = (short)1731133440;
				if (num == 0)
				{
				}
				this.theAFR.CharSettingsChanged();
				this.method_1();
				return;
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000E8E08 File Offset: 0x000E7008
		private void Button_Load_2nd2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)793903104;
			switch (num)
			{
			}
			string text;
			for (;;)
			{
				text = string.Empty;
				num = (short)1804271619;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						num = (short)20774913;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D7;
					case 3:
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1507000324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						text = "Load Second Thru Standard Data";
						num = (short)347406338;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)74383360;
						num = (short)1727004673;
						if (num == 0)
						{
						}
						text = "Load Second 2X Thru Standard Data";
						num = (short)967573504;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_D7:
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text2 = this.theWindow.OpenFile(text, worker.ThruStdFileExtension, worker.ThruStdFileFilter);
					num = (short)200278018;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_1CA;
						case 1:
							goto IL_1CC;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								num = (short)188547075;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string extension = Path.GetExtension(text2);
							worker.ThruStdFileExtension = extension;
							this.method_11(text2);
							num = (short)14652720;
							short num3 = num;
							num = (short)722048304;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_DE;
							default:
								num = (short)545718272;
								if (num == 0)
								{
								}
								num = (short)164429825;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_DE;
						}
						break;
						IL_DE:
						num = (short)1109000192;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1CA:
				IL_1CC:;
			}
			catch (Exception ex)
			{
				string message = text + " Failed: " + ex.Message;
				MessageBoxEx.Show(Window.GetWindow(this), message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x000E9034 File Offset: 0x000E7234
		private void method_11(string string_0)
		{
			short num = (short)1236052552;
			short num2 = num;
			num = (short)1300146760;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1160380417;
				if (num == 0)
				{
				}
				num = (short)1688535040;
				num = (short)1247150080;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ThruStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.Std2nd2xThru);
				this.LoadingFixtureIllustration = this.illustrationFixtureBTB_0.Clone();
				worker.LoadStdSecond2XThru(string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x000E90F8 File Offset: 0x000E72F8
		private void Button_Load_AOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture A Open Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1765474306;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_E0;
						case 1:
							goto IL_E2;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)119275523;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_12(text);
							num = (short)774912082;
							short num3 = num;
							num = (short)1799436370;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)2132803584;
								if (num == 0)
								{
								}
								num = (short)2140405761;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)1705377792;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E0:
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)261357569;
			if (num == 0)
			{
			}
			num = (short)1177354240;
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x000E924C File Offset: 0x000E744C
		private void method_12(string string_0)
		{
			short num = (short)1383641685;
			short num2 = num;
			num = (short)1923592789;
			switch (num2 == num)
			{
			default:
			{
				num = (short)921370625;
				if (num == 0)
				{
				}
				num = (short)1392312320;
				num = (short)871301120;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdOpen);
				this.LoadingFixtureIllustration = this.illustrationFixtureA_0.Clone();
				worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdOpen, string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x000E9314 File Offset: 0x000E7514
		private void Button_Load_AShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture A Short Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1945567234;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)1520762881;
						if (num != 0)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_FE;
						case 1:
							goto IL_100;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)407109635;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_13(text);
							num = (short)552109055;
							short num3 = num;
							num = (short)166626303;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_98;
							default:
								num = (short)1663369216;
								if (num == 0)
								{
								}
								num = (short)1526661121;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_98;
						}
						break;
						IL_98:
						num = (short)141754368;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_FE:
				IL_100:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture A Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1184301056;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000E9484 File Offset: 0x000E7684
		private void method_13(string string_0)
		{
			short num = (short)361926683;
			short num2 = num;
			num = (short)721326107;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1445265408;
				if (num == 0)
				{
				}
				num = (short)825491456;
				num = (short)123011073;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdShort);
				this.LoadingFixtureIllustration = this.illustrationFixtureA_1.Clone();
				worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdShort, string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000E954C File Offset: 0x000E774C
		private void Button_Load_BOpen_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture B Open Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)1748893698;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_E0;
						case 1:
							goto IL_E2;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)1688272899;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_14(text);
							num = (short)130942443;
							short num3 = num;
							num = (short)2121663979;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)286916608;
								if (num == 0)
								{
								}
								num = (short)1176436737;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)1634074624;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E0:
				IL_E2:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture B Open Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)2117337089;
			if (num == 0)
			{
			}
			num = (short)1415512064;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x000E96A0 File Offset: 0x000E78A0
		private void method_14(string string_0)
		{
			short num = (short)220118819;
			short num2 = num;
			num = (short)1127464739;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1251868673;
				if (num == 0)
				{
				}
				num = (short)633470976;
				num = (short)1926299648;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureB);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdOpen);
				this.LoadingFixtureIllustration = this.illustrationFixtureB_0.Clone();
				worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdOpen, string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000E9768 File Offset: 0x000E7968
		private void Button_Load_BShort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string text = this.theWindow.OpenFile("Load Fixture B Short Standard Data", worker.ReflectStdFileExtension, worker.ReflectStdFileFilter);
					num = (short)99418114;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_E0;
						case 1:
							goto IL_E2;
						case 2:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)1732902915;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_15(text);
							num = (short)1646183006;
							short num3 = num;
							num = (short)1442103902;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)994836480;
								if (num == 0)
								{
								}
								num = (short)175177729;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)1360986112;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_E0:
				goto IL_12E;
				IL_E2:
				num = (short)891158529;
				if (num == 0)
				{
				}
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Fixture B Short Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			IL_12E:
			num = (short)1802371072;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x000E98BC File Offset: 0x000E7ABC
		private void method_15(string string_0)
		{
			short num = (short)2030961735;
			short num2 = num;
			num = (short)1352860743;
			switch (num2 == num)
			{
			default:
			{
				num = (short)883425280;
				if (num == 0)
				{
				}
				num = (short)55246848;
				num = (short)726794241;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ReflectStdFileExtension = extension;
				this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureB);
				this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdShort);
				this.LoadingFixtureIllustration = this.illustrationFixtureB_1.Clone();
				worker.LoadStd(FixtureNames.FixtureB, StandardTypes.StdShort, string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000E9984 File Offset: 0x000E7B84
		private void Button_Load_AttachedDUT_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1144651776;
				switch (num)
				{
				}
				for (;;)
				{
					AFRWorker worker = this.theAFR.Worker;
					string filter = string.Empty;
					string defaultExt = string.Empty;
					num = (short)357761038;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 5:
							num = (short)1294729223;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_290;
						case 2:
							goto IL_292;
						case 3:
						case 10:
						{
							string text = this.theWindow.OpenFile("Load Attached DUT Standard Data", defaultExt, filter);
							num = (short)1099825167;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							num = (short)1995374604;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (this.theAFR.GatingOnDutMeasurement)
							{
								num = (short)1802436619;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1BB;
						case 7:
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)1064960009;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1BB;
						case 8:
							filter = worker.ReflectStdFileFilter;
							num = (short)1335099397;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							num = (short)2047016966;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							defaultExt = worker.ReflectStdFileExtension;
							num = (short)2015428611;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							if (this.theAFR.GatingOnDutMeasurement)
							{
								num = (short)308019208;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C4;
						case 13:
							num = (short)675545090;
							num2 = (int)((IntPtr)num);
							continue;
						case 14:
						{
							if (!this.theAFR.IsOnlyOneFixture)
							{
								goto IL_C4;
							}
							num = (short)774699109;
							short num3 = num;
							num = (short)2074343525;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)479133696;
								if (num == 0)
								{
								}
								num = (short)2059534340;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 15:
						{
							string text;
							if (string.IsNullOrWhiteSpace(text))
							{
								num = (short)238813197;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_16(text);
							num = (short)1316487169;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_C4:
						filter = worker.ThruStdFileFilter;
						num = (short)1140523008;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1BB:
						defaultExt = worker.ThruStdFileExtension;
						num = (short)1659633674;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_290:
				IL_292:;
			}
			catch (Exception ex)
			{
				MessageBoxEx.Show(Window.GetWindow(this), "Load Attached DUT Standard Data Failed: " + ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			}
			num = (short)1334378497;
			if (num == 0)
			{
			}
			num = (short)1789919232;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x000E9C98 File Offset: 0x000E7E98
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x000E9D08 File Offset: 0x000E7F08
		public PortRemapSetting PortRemap2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2115478567;
				short num2 = num;
				num = (short)1762567207;
				switch (num2 == num)
				{
				default:
					num = (short)861929473;
					if (num == 0)
					{
					}
					num = (short)1583218688;
					num = (short)1298595840;
					if (num == 0)
					{
					}
					return this.portRemapSetting_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)87621633;
				if (num == 0)
				{
				}
				num = (short)1335164476;
				short num2 = num;
				num = (short)1051721276;
				switch (num2 == num)
				{
				default:
					num = (short)1085014016;
					num = (short)197787648;
					if (num == 0)
					{
					}
					this.portRemapSetting_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000E9D78 File Offset: 0x000E7F78
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000E9DE8 File Offset: 0x000E7FE8
		public PortRemapSetting PortRemap2nd2XThru
		{
			[CompilerGenerated]
			get
			{
				short num = (short)791686277;
				short num2 = num;
				num = (short)1340288133;
				switch (num2 == num)
				{
				default:
					num = (short)1106378752;
					if (num == 0)
					{
					}
					num = (short)1443299328;
					num = (short)503119873;
					if (num == 0)
					{
					}
					return this.portRemapSetting_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1220788874;
				short num2 = num;
				num = (short)139903626;
				switch (num2 == num)
				{
				default:
					num = (short)567541761;
					if (num == 0)
					{
					}
					num = (short)212992000;
					num = (short)1538195456;
					if (num == 0)
					{
					}
					this.portRemapSetting_1 = value;
					return;
				}
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000E9E58 File Offset: 0x000E8058
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x000E9EC8 File Offset: 0x000E80C8
		public PortRemapSetting PortRemapFixturedDut
		{
			[CompilerGenerated]
			get
			{
				short num = (short)788144470;
				short num2 = num;
				num = (short)1745822038;
				switch (num2 == num)
				{
				default:
					num = (short)1128398849;
					if (num == 0)
					{
					}
					num = (short)303562752;
					num = (short)995360768;
					if (num == 0)
					{
					}
					return this.portRemapSetting_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1045101675;
				short num2 = num;
				num = (short)1439235179;
				switch (num2 == num)
				{
				default:
					num = (short)1852833793;
					if (num == 0)
					{
					}
					num = (short)1273757696;
					num = (short)1620967424;
					if (num == 0)
					{
					}
					this.portRemapSetting_2 = value;
					return;
				}
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x000E9F38 File Offset: 0x000E8138
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x000E9FA8 File Offset: 0x000E81A8
		public PortRemapSetting PortRemapOpenA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)160647578;
				short num2 = num;
				num = (short)724715930;
				switch (num2 == num)
				{
				default:
					num = (short)1328611328;
					if (num == 0)
					{
					}
					num = (short)1692205056;
					num = (short)1382547457;
					if (num == 0)
					{
					}
					return this.portRemapSetting_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)449819308;
				short num2 = num;
				num = (short)2146349740;
				switch (num2 == num)
				{
				default:
					num = (short)1654718465;
					if (num == 0)
					{
					}
					num = (short)1713831936;
					num = (short)426639360;
					if (num == 0)
					{
					}
					this.portRemapSetting_3 = value;
					return;
				}
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000EA018 File Offset: 0x000E8218
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000EA088 File Offset: 0x000E8288
		public PortRemapSetting PortRemapOpenB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1462362825;
				short num2 = num;
				num = (short)1349378761;
				switch (num2 == num)
				{
				default:
					num = (short)1880031232;
					if (num == 0)
					{
					}
					num = (short)1340473344;
					num = (short)953876481;
					if (num == 0)
					{
					}
					return this.portRemapSetting_4;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)722075649;
				if (num == 0)
				{
				}
				num = (short)559081204;
				short num2 = num;
				num = (short)1512957684;
				switch (num2 == num)
				{
				default:
					num = (short)359858176;
					num = (short)1040842752;
					if (num == 0)
					{
					}
					this.portRemapSetting_4 = value;
					return;
				}
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000EA0F8 File Offset: 0x000E82F8
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000EA168 File Offset: 0x000E8368
		public PortRemapSetting PortRemapShortA1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1504130097;
				short num2 = num;
				num = (short)666907697;
				switch (num2 == num)
				{
				default:
					num = (short)1072168961;
					if (num == 0)
					{
					}
					num = (short)1414463488;
					num = (short)1435762688;
					if (num == 0)
					{
					}
					return this.portRemapSetting_5;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)451756170;
				short num2 = num;
				num = (short)656687242;
				switch (num2 == num)
				{
				default:
					num = (short)583467008;
					if (num == 0)
					{
					}
					num = (short)1982398464;
					num = (short)849936385;
					if (num == 0)
					{
					}
					this.portRemapSetting_5 = value;
					return;
				}
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000EA1D8 File Offset: 0x000E83D8
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x000EA248 File Offset: 0x000E8448
		public PortRemapSetting PortRemapShortB1
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2076044922;
				short num2 = num;
				num = (short)1726869114;
				switch (num2 == num)
				{
				default:
					num = (short)269877249;
					if (num == 0)
					{
					}
					num = (short)589430784;
					num = (short)694878208;
					if (num == 0)
					{
					}
					return this.portRemapSetting_6;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)739520906;
				short num2 = num;
				num = (short)1628844426;
				switch (num2 == num)
				{
				default:
					num = (short)8912897;
					if (num == 0)
					{
					}
					num = (short)1009582080;
					num = (short)1316683776;
					if (num == 0)
					{
					}
					this.portRemapSetting_6 = value;
					return;
				}
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x000EA2B8 File Offset: 0x000E84B8
		private void method_16(string string_0)
		{
			short num = (short)308412417;
			if (num == 0)
			{
			}
			num = (short)630695057;
			short num2 = num;
			num = (short)476357777;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1354563584;
				num = (short)1213923328;
				if (num == 0)
				{
				}
				AFRWorker worker = this.theAFR.Worker;
				string extension = Path.GetExtension(string_0);
				worker.ThruStdFileExtension = extension;
				if (this.theAFR.IsOnlyOneFixture && this.theAFR.GatingOnDutMeasurement)
				{
					this.LoadingFixtureName = new FixtureNames?(FixtureNames.FixtureA);
					this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdFixturedDut);
				}
				else
				{
					this.LoadingFixtureName = new FixtureNames?(FixtureNames.Thru);
					this.LoadingFixtureStandardType = new StandardTypes?(StandardTypes.StdFixturedDut);
				}
				this.LoadingFixtureIllustration = this.illustrationFixturedDut_0.Clone();
				worker.LoadStdFixturedDut(string_0, new Action<RemapPortsArgs>(this.method_8));
				this.method_10(null);
				return;
			}
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000EA3B0 File Offset: 0x000E85B0
		private void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)223038925;
			short num2 = num;
			num = (short)866078157;
			switch (num2 == num)
			{
			default:
				num = (short)1473642496;
				if (num == 0)
				{
				}
				num = (short)1850474496;
				num = (short)1524432897;
				if (num == 0)
				{
				}
				this.theWindow.ButtonBack_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000EA428 File Offset: 0x000E8628
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1517355009;
			if (num == 0)
			{
			}
			num = (short)456064505;
			short num2 = num;
			num = (short)1603993081;
			switch (num2 == num)
			{
			default:
				num = (short)283770880;
				num = (short)20054016;
				if (num == 0)
				{
				}
				this.theWindow.ButtonExit_Click(sender, e);
				return;
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000EA4A0 File Offset: 0x000E86A0
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)596836353;
			if (num == 0)
			{
			}
			num = (short)1014497283;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)920387584;
					num = (short)1795582254;
					short num3 = num;
					num = (short)2146003246;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_10D;
					default:
						num = (short)754843648;
						if (num == 0)
						{
						}
						if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
						{
							num = (short)1717436418;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					break;
				}
				case 1:
					return;
				case 2:
					this.theWindow.Button_Help_Click(520);
					num = (short)2064580609;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_10D;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)1816854532;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1302003712;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_10D:
			this.theWindow.Button_Help_Click(429);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x000EA658 File Offset: 0x000E8858
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal Delegate method_17(Type type_0, string string_0)
		{
			short num = (short)213191984;
			short num2 = num;
			num = (short)1518734640;
			switch (num2 == num)
			{
			default:
				num = (short)1489240065;
				if (num == 0)
				{
				}
				num = (short)958398464;
				num = (short)749273088;
				if (num == 0)
				{
				}
				return Delegate.CreateDelegate(type_0, this, string_0);
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000EAC44 File Offset: 0x000E8E44
		// Note: this type is marked as 'beforefieldinit'.
		static WizardTab6()
		{
			short num = (short)228984568;
			short num2 = num;
			num = (short)955582200;
			switch (num2 == num)
			{
			default:
				num = (short)1524760576;
				if (num == 0)
				{
				}
				num = (short)1527578624;
				num = (short)1061552129;
				if (num == 0)
				{
				}
				WizardTab6.object_0 = new object();
				return;
			}
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x000EACB8 File Offset: 0x000E8EB8
		[CompilerGenerated]
		private void method_18()
		{
			short num = (short)824209835;
			short num2 = num;
			num = (short)1947824555;
			switch (num2 == num)
			{
			default:
				num = (short)933953537;
				if (num == 0)
				{
				}
				num = (short)1686437888;
				num = (short)1519845376;
				if (num == 0)
				{
				}
				this.method_2();
				return;
			}
		}

		// Token: 0x040005F5 RID: 1525
		private WizardWindow wizardWindow_0;

		// Token: 0x040005F6 RID: 1526
		[CompilerGenerated]
		private ObservableCollection<AFRBatchFixturedDUTFile> observableCollection_0;

		// Token: 0x040005F7 RID: 1527
		[CompilerGenerated]
		private AFRBatchFixtureStandardFile afrbatchFixtureStandardFile_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly object object_0;

		// Token: 0x040005F9 RID: 1529
		private bool bool_0 = true;

		// Token: 0x040005FA RID: 1530
		[CompilerGenerated]
		private FixtureNames? nullable_0;

		// Token: 0x040005FB RID: 1531
		[CompilerGenerated]
		private StandardTypes? nullable_1;

		// Token: 0x040005FC RID: 1532
		[CompilerGenerated]
		private System.Windows.Controls.UserControl userControl_0;

		// Token: 0x040005FD RID: 1533
		[CompilerGenerated]
		private RemapPortsArgs remapPortsArgs_0;

		// Token: 0x040005FE RID: 1534
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_0;

		// Token: 0x040005FF RID: 1535
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_1;

		// Token: 0x04000600 RID: 1536
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_2;

		// Token: 0x04000601 RID: 1537
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_3;

		// Token: 0x04000602 RID: 1538
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_4;

		// Token: 0x04000603 RID: 1539
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_5;

		// Token: 0x04000604 RID: 1540
		[CompilerGenerated]
		private PortRemapSetting portRemapSetting_6;
	}
}
