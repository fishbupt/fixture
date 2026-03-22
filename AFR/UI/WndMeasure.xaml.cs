using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000FD RID: 253
	[ComVisible(false)]
	public partial class WndMeasure : Window
	{
		// Token: 0x06001110 RID: 4368 RVA: 0x001221E4 File Offset: 0x001203E4
		public WndMeasure(AutoFixtureRemoval autoFixtureRemoval_0, FixtureNames fixName, StandardTypes stdType, UserControl illus)
		{
			this.theAFR = autoFixtureRemoval_0;
			this.thePNA = autoFixtureRemoval_0.thePna;
			this._fixtureName = fixName;
			this._standardType = stdType;
			this._uctrlIllustration = illus;
			this.InitializeComponent();
			base.Title = string.Format("Measure AFR Standard (CH {0})", this.theAFR.ChannelNumber);
			try
			{
				if (this._standardType == StandardTypes.StdFixturedDut && this.theAFR.IsMultiFixturesCharacterization)
				{
					this.InitMultiportUI();
					if (!this.InitMultiTestPorts())
					{
						return;
					}
				}
				else
				{
					if (!this.InitUI())
					{
						return;
					}
					if (!this.InitTestPorts())
					{
						return;
					}
				}
				if (this.CheckOptions())
				{
					if (this.AdequateToFacilitateAGoodAFRMeasurements())
					{
						this.ShowMessage();
					}
				}
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
				this.buttonMeasure.IsEnabled = false;
			}
			finally
			{
				this.ShowMessage();
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x001222EC File Offset: 0x001204EC
		private bool Is_SE_Reflect_Left
		{
			get
			{
				short num = (short)294125573;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1488715778;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_114;
					case 2:
						goto IL_C0;
					case 3:
					{
						num = (short)1161390190;
						short num3 = num;
						num = (short)44066926;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_C0;
						default:
							num = (short)1558839296;
							if (num == 0)
							{
							}
							num = (short)2094137348;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)1299578881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 5:
						num = (short)1921384448;
						break;
					}
					if (this.theAFR.IsSingleEnded)
					{
						num = (short)532807680;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
					IL_C0:
					if (!this._standardType.IsReflection())
					{
						return false;
					}
					num = (short)1472069635;
					num2 = (int)((IntPtr)num);
				}
				IL_114:
				num = (short)306315265;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x00122424 File Offset: 0x00120624
		private bool Is_SE_Reflect_Right
		{
			get
			{
				short num = (short)2015428613;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1349517313;
						if (num == 0)
						{
						}
						num = (short)1504182274;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return true;
					case 2:
						goto IL_C0;
					case 3:
					{
						num = (short)2041466982;
						short num3 = num;
						num = (short)1277382758;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_C0;
						default:
							num = (short)1044709376;
							if (num == 0)
							{
							}
							num = (short)2146304004;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)57802753;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 5:
						num = (short)583204864;
						break;
					}
					if (this.theAFR.IsSingleEnded)
					{
						num = (short)1870397440;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
					IL_C0:
					if (!this._standardType.IsReflection())
					{
						return false;
					}
					num = (short)1037697027;
					num2 = (int)((IntPtr)num);
				}
				return true;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0012255C File Offset: 0x0012075C
		private bool Is_SE_Thru
		{
			get
			{
				short num = (short)1648885763;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (this._standardType.IsReflection())
						{
							return false;
						}
						num = (short)1740136973;
						short num3 = num;
						num = (short)679502349;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1025048576;
							if (num == 0)
							{
							}
							num = (short)1719140353;
							if (num == 0)
							{
							}
							num = (short)2129592321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_DE;
					case 2:
						num = (short)1098973184;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_26:
					num = (short)1626144770;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (this.theAFR.IsSingleEnded)
					{
						goto IL_26;
					}
					return false;
				}
				IL_DE:
				num = (short)994836480;
				return true;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x00122654 File Offset: 0x00120854
		private bool Is_BAL_Reflect_Left
		{
			get
			{
				short num = (short)2131755013;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)415301634;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return true;
					case 2:
						goto IL_C0;
					case 3:
					{
						num = (short)891590681;
						short num3 = num;
						num = (short)425695257;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_C0;
						default:
							num = (short)782827520;
							if (num == 0)
							{
							}
							num = (short)1595146244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)1719664641;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 5:
						num = (short)1176961024;
						break;
					}
					if (this.theAFR.IsDifferential)
					{
						num = (short)1089208320;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
					IL_C0:
					num = (short)716242945;
					if (num == 0)
					{
					}
					if (!this._standardType.IsReflection())
					{
						return false;
					}
					num = (short)1561919491;
					num2 = (int)((IntPtr)num);
				}
				return true;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0012278C File Offset: 0x0012098C
		private bool Is_BAL_Reflect_Right
		{
			get
			{
				short num = (short)522321925;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)550305794;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return true;
					case 2:
						goto IL_D1;
					case 3:
					{
						num = (short)263861213;
						short num3 = num;
						num = (short)250164189;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D1;
						default:
							num = (short)427425792;
							if (num == 0)
							{
							}
							num = (short)990904324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						num = (short)1637875713;
						if (num == 0)
						{
						}
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)2094530561;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 5:
						num = (short)282132480;
						break;
					}
					if (this.theAFR.IsDifferential)
					{
						num = (short)724172800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
					IL_D1:
					if (!this._standardType.IsReflection())
					{
						return false;
					}
					num = (short)1671561219;
					num2 = (int)((IntPtr)num);
				}
				return true;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x001228C4 File Offset: 0x00120AC4
		private bool Is_BAL_Thru
		{
			get
			{
				short num = (short)486211587;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (this._standardType.IsReflection())
						{
							return false;
						}
						num = (short)1752134994;
						short num3 = num;
						num = (short)678851922;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1521745920;
							if (num == 0)
							{
							}
							num = (short)964362241;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_DB;
					case 2:
						num = (short)1459814401;
						if (num == 0)
						{
						}
						num = (short)116064256;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_26:
					num = (short)944308226;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (this.theAFR.IsDifferential)
					{
						goto IL_26;
					}
					return false;
				}
				IL_DB:
				num = (short)719978496;
				return true;
			}
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x001229B8 File Offset: 0x00120BB8
		private bool InitUI()
		{
			for (;;)
			{
				this.contentcontrolIllus.Content = this._uctrlIllustration;
				short num = (short)855638027;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
					case 15:
					case 18:
					case 19:
					case 22:
						num = (short)976551952;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					case 6:
						this.comboboxPna2ndPort.Visibility = Visibility.Collapsed;
						this.comboboxPna4thPort.Visibility = Visibility.Collapsed;
						num = (short)1060569092;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						this.textblockLeftPnaPort.Visibility = Visibility.Visible;
						this.textblockRightPnaPort.Visibility = Visibility.Collapsed;
						this.comboboxPna1stPort.Visibility = Visibility.Visible;
						this.comboboxPna2ndPort.Visibility = Visibility.Collapsed;
						this.comboboxPna3rdPort.Visibility = Visibility.Collapsed;
						this.comboboxPna4thPort.Visibility = Visibility.Collapsed;
						num = (short)1862795279;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return true;
					case 5:
					case 13:
						num = (short)1004077070;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						this.textblockLeftPnaPort.Visibility = Visibility.Visible;
						this.textblockRightPnaPort.Visibility = Visibility.Visible;
						this.comboboxPna1stPort.Visibility = Visibility.Visible;
						this.comboboxPna2ndPort.Visibility = Visibility.Visible;
						this.comboboxPna3rdPort.Visibility = Visibility.Collapsed;
						this.comboboxPna4thPort.Visibility = Visibility.Collapsed;
						num = (short)325058578;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)498270236;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 9:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1154547722;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxPna3rdPort.Visibility = Visibility.Collapsed;
						num = (short)201129990;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						this.comboboxPna3rdPort.Visibility = Visibility.Visible;
						num = (short)1670119425;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (this._standardType.IsReflection())
						{
							num = (short)715259929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockStandardName.Text = this._standardType.ToDisplayName(this.theAFR.IsRunningOnPNA);
						num = (short)1807810573;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						this.textblockLeftPnaPort.Visibility = Visibility.Visible;
						this.textblockRightPnaPort.Visibility = Visibility.Visible;
						this.comboboxPna1stPort.Visibility = Visibility.Visible;
						this.comboboxPna2ndPort.Visibility = Visibility.Visible;
						this.comboboxPna3rdPort.Visibility = Visibility.Visible;
						this.comboboxPna4thPort.Visibility = Visibility.Visible;
						num = (short)1964441619;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)544604186;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)102301723;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1896284189;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 17:
					{
						num = (short)1523890343;
						short num3 = num;
						num = (short)1269741735;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_EC;
						case 1:
							break;
						default:
							num = (short)510263296;
							break;
						}
						num = (short)861470720;
						if (num == 0)
						{
						}
						this.textblockLeftPnaPort.Visibility = Visibility.Visible;
						this.textblockRightPnaPort.Visibility = Visibility.Collapsed;
						this.comboboxPna1stPort.Visibility = Visibility.Visible;
						this.comboboxPna2ndPort.Visibility = Visibility.Collapsed;
						this.comboboxPna3rdPort.Visibility = Visibility.Visible;
						this.comboboxPna4thPort.Visibility = Visibility.Collapsed;
						num = (short)1517748246;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)2128609283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockLeftPnaPort.Visibility = Visibility.Collapsed;
						this.textblockRightPnaPort.Visibility = Visibility.Visible;
						this.comboboxPna1stPort.Visibility = Visibility.Collapsed;
						this.comboboxPna2ndPort.Visibility = Visibility.Visible;
						this.comboboxPna3rdPort.Visibility = Visibility.Collapsed;
						this.comboboxPna4thPort.Visibility = Visibility.Collapsed;
						num = (short)1073348608;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1588133889;
						if (num == 0)
						{
						}
						if (this._standardType.IsThru())
						{
							num = (short)473038855;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)150405140;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						this.textblockRightPnaPort.Visibility = Visibility.Collapsed;
						num = (short)738721801;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						if (this._standardType == StandardTypes.StdFixturedDut)
						{
							num = (short)688128023;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 25:
						this.textblockStandardName.Text = string.Format("{0} {1}", this._fixtureName.ToDisplayName(), this._standardType.ToDisplayName(this.theAFR.IsRunningOnPNA));
						num = (short)801767429;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						goto IL_EC;
					case 27:
						if (this._standardType.IsThru())
						{
							num = (short)346882060;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2120810526;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						num = (short)348717080;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						num = (short)304087048;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)56229905;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockLeftPnaPort.Visibility = Visibility.Collapsed;
						this.textblockRightPnaPort.Visibility = Visibility.Visible;
						this.comboboxPna1stPort.Visibility = Visibility.Collapsed;
						this.comboboxPna2ndPort.Visibility = Visibility.Visible;
						this.comboboxPna3rdPort.Visibility = Visibility.Collapsed;
						this.comboboxPna4thPort.Visibility = Visibility.Visible;
						num = (short)481427458;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_EC:
					num = (short)1928200213;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00123028 File Offset: 0x00121228
		private bool InitMultiportUI()
		{
			short num = (short)1473118208;
			switch (num)
			{
			}
			for (;;)
			{
				bool result = false;
				num = (short)1680343056;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					int num4;
					int num6;
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (!flag)
						{
							num = (short)1848770572;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						FixtureNames fixtureAName;
						illustrationFixtureThruPorts.fixtureAName = fixtureAName;
						FixtureNames fixtureBName;
						illustrationFixtureThruPorts.fixtureBName = fixtureBName;
						num = (short)1313865747;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						return true;
					case 2:
						return result;
					case 3:
						goto IL_3A5;
					case 4:
						num = (short)464191488;
						goto IL_3A5;
					case 5:
					{
						string value = string.Format("FixtureA{0}", num3 + 1);
						string value2 = string.Format("FixtureB{0}", num3 + 1);
						FixtureNames fixtureAName;
						bool flag2 = Enum.TryParse<FixtureNames>(value, out fixtureAName);
						FixtureNames fixtureBName;
						bool flag = Enum.TryParse<FixtureNames>(value2, out fixtureBName);
						if (flag2)
						{
							num = (short)1816199175;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_46C;
					}
					case 6:
						num4 = this.theAFR.NumOfMeasurementPorts / 2;
						goto IL_2C6;
					case 7:
					{
						num = (short)545105059;
						short num5 = num;
						num = (short)375694499;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_46C;
						default:
							num = (short)126418944;
							if (num == 0)
							{
							}
							num = (short)620625920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						num4 = this.theAFR.NumOfMeasurementPorts / 4;
						goto IL_2C6;
					case 9:
						if (num3 >= num6)
						{
							num = (short)483983362;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)113508370;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)1485570068;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)831258630;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					case 13:
					{
						int left1Id;
						int left2Id;
						int right1Id;
						int right2Id;
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = new IllustrationFixtureThruPorts(left1Id, left2Id, right1Id, right2Id);
						illustrationFixtureThruPorts.IsTwoPorts = !this.theAFR.IsDifferential;
						illustrationFixtureThruPorts.CorrectLength = this.theAFR.CorrectLength;
						illustrationFixtureThruPorts.CorrectMatch = this.theAFR.CorrectMatch;
						num = (short)125894661;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_46C;
					case 14:
					case 17:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.update();
						this.NPortRemapStackPanel.Children.Add(illustrationFixtureThruPorts);
						num3++;
						num = (short)197066756;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int left1Id = 4 * num3;
						int right1Id = 4 * num3 + 1;
						int left2Id = 4 * num3 + 2;
						int right2Id = 4 * num3 + 3;
						num = (short)182910989;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (!this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)1271070721;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockStandardName.Text = "Fixture DUT";
						this.LessPortsRemapBorder.Visibility = Visibility.Collapsed;
						this.NPortRemapStackPanel.Visibility = Visibility.Visible;
						this.NPortScrollViewer.Visibility = Visibility.Visible;
						num = (short)1228210186;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						if (this.theAFR.IsDifferential)
						{
							num = (short)1610940431;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int left1Id = 2 * num3;
						int left2Id = -1;
						int right1Id = 2 * num3 + 1;
						int right2Id = -1;
						num = (short)908853259;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						if (this.theAFR.IsDifferential)
						{
							num = (short)1613365269;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte1Index = 2 * num3;
						illustrationFixtureThruPorts.ComboBoxRight1Index = 2 * num3 + 1;
						num = (short)45940753;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						num = (short)1667956744;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte1Index = 4 * num3;
						illustrationFixtureThruPorts.ComboBoxRight1Index = 4 * num3 + 1;
						illustrationFixtureThruPorts.ComboBoxLefte2Index = 4 * num3 + 2;
						illustrationFixtureThruPorts.ComboBoxRight2Index = 4 * num3 + 3;
						num = (short)193069070;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_2C6:
					num6 = num4;
					num3 = 0;
					num = (short)1334902787;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A5:
					num = (short)862126089;
					num2 = (int)((IntPtr)num);
				}
			}
			return true;
			IL_46C:
			num = (short)826671105;
			if (num == 0)
			{
			}
			throw new Exception("Enum parsing of Multiport fixture name fails!");
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x001234C0 File Offset: 0x001216C0
		private int[] Get_Default_SE_PortNum_Index()
		{
			short num = (short)1560150016;
			switch (num)
			{
			default:
			{
				num = (short)135790618;
				int num2 = (int)((IntPtr)num);
				int fixtureNumber;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_4B5;
					case 1:
						if (this._standardType.IsReflection())
						{
							num = (short)1824653324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 2:
						num = (short)139198474;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_4C0;
					case 4:
						num = (short)828309535;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_4D3;
					case 6:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)1886650382;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 7:
						goto IL_4EE;
					case 8:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)572194819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 9:
						if (this.theAFR.IsDifferential)
						{
							num = (short)653197314;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 10:
					{
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)1439105029;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1635526595;
						short num3 = num;
						num = (short)375203779;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1431896064;
							if (num == 0)
							{
							}
							num = (short)1135869973;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 11:
						goto IL_4FF;
					case 12:
						num = (short)1374683137;
						if (num == 0)
						{
						}
						fixtureNumber = this._fixtureName.GetFixtureNumber();
						num = (short)493158422;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)1917583376;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_50A;
					case 15:
						if (this.theAFR.IsDifferential)
						{
							num = (short)484048909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 16:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)3735552;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)221249542;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						num = (short)1316683800;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)489947155;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 19:
						goto IL_519;
					case 20:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)1034813465;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1618608143;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)498401303;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_52D;
					case 22:
						if (fixtureNumber > 0)
						{
							num = (short)874250270;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)438566932;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						goto IL_534;
					case 24:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)789053447;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1240465416;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)1669464092;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						goto IL_E7;
					case 27:
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)1958477833;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 28:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)5439517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1937506322;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						goto IL_554;
					case 30:
						num = (short)919339035;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)439222283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_55B;
					default:
						goto IL_E7;
					}
					num = (short)45809681;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E7:
					if (this._standardType.IsThru())
					{
						num = (short)1704394756;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1034616833;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_4B5:
				return new int[]
				{
					0,
					2
				};
				IL_4C0:
				int num4 = (fixtureNumber - 1) * 2 + 1;
				return new int[]
				{
					num4
				};
				IL_4D3:
				int num5 = (fixtureNumber - 1) * 4;
				int num6 = num5 + 2;
				return new int[]
				{
					num5,
					num6
				};
				IL_4EE:
				int num7 = (fixtureNumber - 1) * 2;
				return new int[]
				{
					num7
				};
				IL_4FF:
				return new int[]
				{
					0,
					1
				};
				IL_50A:
				return new int[]
				{
					1,
					3
				};
				IL_519:
				num = (short)7798784;
				return new int[]
				{
					1
				};
				IL_52D:
				return new int[0];
				IL_534:
				int num8 = (fixtureNumber - 1) * 4 + 1;
				int num9 = num8 + 2;
				return new int[]
				{
					num8,
					num9
				};
				IL_554:
				return new int[1];
				IL_55B:
				return new int[]
				{
					0,
					1,
					2,
					3
				};
			}
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x00123A3C File Offset: 0x00121C3C
		private int MeasuringChanNum
		{
			get
			{
				short num = (short)660850578;
				short num2 = num;
				num = (short)1309656978;
				switch (num2 == num)
				{
				default:
					num = (short)962134016;
					break;
				case true:
					break;
				}
				num = (short)1766850561;
				if (num == 0)
				{
				}
				num = (short)102891520;
				if (num == 0)
				{
				}
				return this.theAFR.ChannelNumber;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x00123AB0 File Offset: 0x00121CB0
		// (set) Token: 0x0600111C RID: 4380 RVA: 0x00123B20 File Offset: 0x00121D20
		private int[] PnaTestPorts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)360947313;
				short num2 = num;
				num = (short)342204017;
				switch (num2 == num)
				{
				default:
					num = (short)1666318336;
					break;
				case true:
					break;
				}
				num = (short)1322516481;
				if (num == 0)
				{
				}
				num = (short)1762328576;
				if (num == 0)
				{
				}
				return this.<PnaTestPorts>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)974405442;
				short num2 = num;
				num = (short)1761361730;
				switch (num2 == num)
				{
				default:
					num = (short)44892160;
					break;
				case true:
					break;
				}
				num = (short)1337720833;
				if (num == 0)
				{
				}
				num = (short)1117388800;
				if (num == 0)
				{
				}
				this.<PnaTestPorts>k__BackingField = value;
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00123B90 File Offset: 0x00121D90
		private bool InitTestPorts()
		{
			short num = (short)1259274243;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_176;
				case 1:
					goto IL_11D;
				case 2:
				{
					if (this.MeasuringChanNum < 0)
					{
						num = (short)1604517888;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1801191425;
					if (num == 0)
					{
					}
					bool flag = this.InitTestPorts_Get_Available_Ports();
					num = (short)1060700164;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_7B;
				case 4:
				{
					bool flag;
					if (flag)
					{
						num = (short)33751048;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
				{
					bool flag;
					if (!flag)
					{
						num = (short)824705025;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				case 6:
					break;
				case 7:
					goto IL_191;
				case 8:
				{
					bool flag = this.InitTestPorts_Pre_Select_Ports();
					num = (short)12582918;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_7B;
				}
				num = (short)1130758149;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7B:
				if (this.thePNA == null)
				{
					num = (short)1639710727;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)891551746;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_11D:
			num = (short)1128405151;
			short num3 = num;
			num = (short)71702687;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_176:
				this.AddMessage("No active channel found;");
				this.buttonMeasure.IsEnabled = false;
				return false;
			case 1:
				break;
			default:
				num = (short)1863319552;
				break;
			}
			num = (short)968359936;
			if (num == 0)
			{
			}
			this.buttonMeasure.IsEnabled = false;
			return false;
			IL_191:
			this.AddMessage("VNA session not established yet;");
			this.buttonMeasure.IsEnabled = false;
			return false;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00123D48 File Offset: 0x00121F48
		private bool InitMultiTestPorts()
		{
			short num = (short)2045050883;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_173;
				case 1:
					goto IL_11A;
				case 2:
				{
					if (this.MeasuringChanNum < 0)
					{
						num = (short)1725956096;
						num2 = (int)((IntPtr)num);
						continue;
					}
					bool flag = this.InitTestMultiports_Get_Available_Ports();
					num = (short)838205444;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					goto IL_89;
				case 4:
				{
					bool flag;
					if (flag)
					{
						num = (short)1080623112;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
				{
					bool flag;
					if (!flag)
					{
						num = (short)839122945;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				}
				case 6:
					num = (short)1509031937;
					if (num == 0)
					{
					}
					break;
				case 7:
					goto IL_18E;
				case 8:
				{
					bool flag = this.InitTestMultiPorts_Pre_Select_Ports();
					num = (short)742981638;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_89;
				}
				num = (short)1252392965;
				num2 = (int)((IntPtr)num);
				continue;
				IL_89:
				if (this.thePNA == null)
				{
					num = (short)583663623;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1997930498;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_11A:
			num = (short)195407740;
			short num3 = num;
			num = (short)855945084;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_173:
				this.AddMessage("No active channel found;");
				this.buttonMeasure.IsEnabled = false;
				return false;
			case 1:
				break;
			default:
				num = (short)507641856;
				break;
			}
			num = (short)1827274752;
			if (num == 0)
			{
			}
			this.buttonMeasure.IsEnabled = false;
			return false;
			IL_18E:
			this.AddMessage("PNA session not established yet;");
			this.buttonMeasure.IsEnabled = false;
			return false;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00123EFC File Offset: 0x001220FC
		private bool CheckOptions()
		{
			short num = (short)1795948547;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
				{
					num = (short)523304960;
					num = (short)913973270;
					short num3 = num;
					num = (short)803086358;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4A;
					default:
						num = (short)455147520;
						if (num == 0)
						{
						}
						this.AddMessage("Warning: Fixturing is ON, you may need turn it off before measuring a standard.");
						num = (short)408420356;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					goto IL_4A;
				case 4:
					goto IL_FB;
				}
				if (this.thePNA == null)
				{
					num = (short)505610240;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1852964866;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4A:
				if (!this.thePNA.IsFixturingON(this.MeasuringChanNum))
				{
					goto IL_FB;
				}
				num = (short)600309761;
				num2 = (int)((IntPtr)num);
			}
			return true;
			IL_FB:
			num = (short)1386020865;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00124018 File Offset: 0x00122218
		private bool InitTestPorts_Get_Available_Ports()
		{
			short num = (short)1069613056;
			switch (num)
			{
			}
			for (;;)
			{
				bool flag = true;
				num = (short)1605047532;
				short num2 = num;
				num = (short)1075057900;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_543:
					if (this.theAFR.IsSingleEnded1PortAFR)
					{
						goto IL_21;
					}
					num = (short)1964310545;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_555;
				default:
					goto IL_555;
				}
				for (;;)
				{
					IL_4A3:
					switch (num3)
					{
					case 0:
					case 3:
					case 8:
					case 19:
					case 21:
					case 22:
					case 23:
					case 24:
						num = (short)600113158;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.thePNA.IsStandardChannel(this.MeasuringChanNum))
						{
							num = (short)774438924;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1835015;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						string string_ = string.Format("Channel {0} is NOT valid for AFR: can NOT use an IM spectrum application channel;", this.MeasuringChanNum);
						this.AddMessage(string_);
						flag = false;
						num = (short)1038680088;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)2106654747;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)1985085453;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!flag)
						{
							num = (short)726138894;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5B2;
					case 7:
						if (this.thePNA.IsFrequencyOffsetModeON(this.MeasuringChanNum))
						{
							num = (short)403046416;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)150732831;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						if (this.thePNA.IsIMSpectrumAppChannel(this.MeasuringChanNum))
						{
							num = (short)1463353346;
							num3 = (int)((IntPtr)num);
							continue;
						}
						Tuple<int, int> deviceInputOutputPortsOfAppChannel = this.thePNA.GetDeviceInputOutputPortsOfAppChannel(this.MeasuringChanNum);
						this.PnaTestPorts = new int[]
						{
							deviceInputOutputPortsOfAppChannel.Item1,
							deviceInputOutputPortsOfAppChannel.Item2
						};
						num = (short)1045168151;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						if (!this.theAFR.IsSingleEnded2PortAFR)
						{
							num = (short)906166277;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 11:
					{
						string string_2 = string.Format("Channel {0} is NOT valid for AFR: can NOT use a mixer/converter application channel;", this.MeasuringChanNum);
						this.AddMessage(string_2);
						flag = false;
						num = (short)1093206019;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						this.PnaTestPorts = this.thePNA.GetCalibratedPortsOfChannel(this.MeasuringChanNum);
						num = (short)12910614;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						if (this.theAFR.IsDifferential1PortAFR)
						{
							num = (short)112001052;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)901644308;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_5F8;
					case 15:
					{
						num = (short)336068608;
						List<int> list;
						this.PnaTestPorts = list.ToArray();
						this.AddMessage(string.Format("Channel {0} is NOT calibrated;", this.MeasuringChanNum));
						num = (short)2135228416;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						string string_3 = string.Format("Channel {0} is NOT valid for AFR: FOM is ON, please turn it OFF or use another channel;", this.MeasuringChanNum);
						this.AddMessage(string_3);
						flag = false;
						num = (short)179175432;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						num = (short)1357185034;
						num3 = (int)((IntPtr)num);
						continue;
					case 18:
					case 29:
						num = (short)1965228062;
						num3 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						if (this.thePNA.IsStandardChannel(this.MeasuringChanNum))
						{
							num = (short)998637593;
							num3 = (int)((IntPtr)num);
							continue;
						}
						string string_4 = string.Format("Channel {0} is NOT valid for AFR: 4 ports (2 differential ports) AFR can only be performed in a standard channel. Channel {0} is an application channel;", this.MeasuringChanNum);
						this.AddMessage(string_4);
						flag = false;
						num = (short)871170069;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 25:
						this.PnaTestPorts = this.thePNA.GetCalibratedPortsOfChannel(this.MeasuringChanNum);
						num = (short)2133721107;
						num3 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						if (this.thePNA.IsCalibrationON(this.MeasuringChanNum))
						{
							num = (short)1772552196;
							num3 = (int)((IntPtr)num);
							continue;
						}
						List<int> list = new List<int>();
						int num4 = 1;
						num = (short)1717960705;
						if (num == 0)
						{
						}
						num = (short)397344797;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						goto IL_543;
					case 28:
						goto IL_21;
					case 30:
					{
						int num4;
						if (num4 > this.thePNA.NumberOfPort)
						{
							num = (short)379715599;
							num3 = (int)((IntPtr)num);
							continue;
						}
						List<int> list;
						list.Add(num4);
						num4++;
						num = (short)1410662418;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 31:
						if (this.thePNA.IsMixerOrConverterAppChannel(this.MeasuringChanNum))
						{
							num = (short)1273102347;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1882062857;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				continue;
				IL_21:
				num = (short)47054849;
				num3 = (int)((IntPtr)num);
				goto IL_4A3;
				IL_555:
				num = (short)1965621248;
				if (num == 0)
				{
				}
				num = (short)1379991578;
				num3 = (int)((IntPtr)num);
				goto IL_4A3;
			}
			IL_5B2:
			this.comboboxPna1stPort.ItemsSource = this.PnaTestPorts;
			this.comboboxPna2ndPort.ItemsSource = this.PnaTestPorts;
			this.comboboxPna3rdPort.ItemsSource = this.PnaTestPorts;
			this.comboboxPna4thPort.ItemsSource = this.PnaTestPorts;
			return true;
			IL_5F8:
			this.buttonMeasure.IsEnabled = false;
			return false;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0012462C File Offset: 0x0012282C
		private bool InitTestPorts_Pre_Select_Ports()
		{
			short num = (short)332398592;
			switch (num)
			{
			}
			bool result;
			for (;;)
			{
				int[] default_SE_PortNum_Index = this.Get_Default_SE_PortNum_Index();
				int num2 = this.PnaTestPorts.Length;
				result = true;
				num = (short)1248919580;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					int num6;
					int num7;
					switch (num3)
					{
					case 0:
						num = (short)1769537585;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.Is_BAL_Reflect_Left)
						{
							num = (short)1151336458;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1398538284;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						int num4;
						this.comboboxPna2ndPort.SelectedIndex = num4;
						int num5;
						this.comboboxPna4thPort.SelectedIndex = num5;
						num = (short)1150812193;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					case 7:
					case 8:
					case 13:
					case 20:
					case 23:
					case 25:
					case 29:
					case 31:
					case 33:
					case 39:
					case 40:
					case 41:
						return result;
					case 4:
						this.comboboxPna1stPort.SelectedIndex = 0;
						this.comboboxPna2ndPort.SelectedIndex = 1;
						num = (short)632750100;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						this.AddMessage("Lack of test ports, at least need 2 ports to perform the measurement.");
						result = false;
						num = (short)205193239;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						this.comboboxPna1stPort.SelectedIndex = 0;
						this.comboboxPna2ndPort.SelectedIndex = 1;
						this.comboboxPna3rdPort.SelectedIndex = 2;
						this.comboboxPna4thPort.SelectedIndex = 3;
						num = (short)601751591;
						num3 = (int)((IntPtr)num);
						continue;
					case 9:
						if (!this.Is_SE_Thru)
						{
							num = (short)992280576;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 10:
						num6 = this.Get_Default_SE_PortNum_Index()[0];
						num7 = this.Get_Default_SE_PortNum_Index()[1];
						num = (short)1161101330;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						int num5;
						if (num5 < num2)
						{
							num = (short)1610350594;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_422;
					}
					case 12:
						if (this.Is_SE_Reflect_Right)
						{
							num = (short)873398296;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1300693014;
						num3 = (int)((IntPtr)num);
						continue;
					case 14:
						if (num2 < 2)
						{
							num = (short)194117666;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E7;
					case 15:
						num = (short)407765029;
						num3 = (int)((IntPtr)num);
						continue;
					case 16:
						if (num2 < 4)
						{
							num = (short)1841627178;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83;
					case 17:
						goto IL_2DC;
					case 18:
						if (num6 < num2)
						{
							num = (short)1703477283;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					case 19:
					{
						int num8;
						if (num8 < num2)
						{
							num = (short)212402219;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxPna1stPort.SelectedIndex = 0;
						num = (short)1444085791;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						int num4;
						if (num4 < num2)
						{
							num = (short)82378784;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_422;
					}
					case 22:
						if (this.Is_BAL_Thru)
						{
							num = (short)263389190;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1083703297;
						num3 = (int)((IntPtr)num);
						continue;
					case 24:
					{
						int num9 = default_SE_PortNum_Index[0];
						num = (short)1615921179;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 26:
						if (this.Is_SE_Thru)
						{
							num = (short)570556420;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1166475302;
						num3 = (int)((IntPtr)num);
						continue;
					case 27:
					{
						int num9;
						if (num9 < num2)
						{
							num = (short)1267531823;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxPna2ndPort.SelectedIndex = 0;
						num = (short)773324813;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 28:
						if (num2 < 1)
						{
							num = (short)431685677;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1999699982;
						num3 = (int)((IntPtr)num);
						continue;
					case 30:
					{
						num = (short)610217077;
						short num10 = num;
						num = (short)798108789;
						switch ((num10 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2DC;
						default:
						{
							num = (short)332791809;
							if (num == 0)
							{
							}
							num = (short)1557659648;
							if (num == 0)
							{
							}
							int num4 = this.Get_Default_SE_PortNum_Index()[0];
							int num5 = this.Get_Default_SE_PortNum_Index()[1];
							num = (short)1655373845;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 32:
						num = (short)336986123;
						num3 = (int)((IntPtr)num);
						continue;
					case 34:
						num = (short)1838088201;
						num3 = (int)((IntPtr)num);
						continue;
					case 35:
						num = (short)1758724142;
						num3 = (int)((IntPtr)num);
						continue;
					case 36:
					{
						int num8 = default_SE_PortNum_Index[0];
						num = (short)792854547;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						if (this.Is_BAL_Reflect_Right)
						{
							num = (short)1396375602;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E7;
					case 38:
						if (this.Is_SE_Reflect_Left)
						{
							num = (short)717357092;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)850395148;
						num3 = (int)((IntPtr)num);
						continue;
					case 42:
						num = (short)1472200752;
						num3 = (int)((IntPtr)num);
						continue;
					case 43:
					{
						int num8;
						this.comboboxPna1stPort.SelectedIndex = num8;
						num = (short)2107244569;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 44:
						num = (short)861929472;
						if (this.Is_BAL_Reflect_Right)
						{
							num = (short)1267531806;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 45:
						this.AddMessage("Lack of test ports, at least need 1 ports to perform the measurement.");
						result = false;
						num = (short)766902301;
						num3 = (int)((IntPtr)num);
						continue;
					case 46:
						if (num7 < num2)
						{
							num = (short)303955985;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					case 47:
					{
						int num9;
						this.comboboxPna2ndPort.SelectedIndex = num9;
						num = (short)1675821096;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 48:
						if (this.Is_BAL_Thru)
						{
							num = (short)1934950405;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83;
					case 49:
						if (!this.Is_BAL_Reflect_Left)
						{
							num = (short)327942159;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 50:
						goto IL_21;
					}
					break;
					IL_21:
					this.AddMessage("Lack of test ports, at least need 2 ports to perform the measurement.");
					result = false;
					num = (short)1054998531;
					num3 = (int)((IntPtr)num);
					continue;
					IL_83:
					num = (short)1387331610;
					num3 = (int)((IntPtr)num);
					continue;
					IL_DA:
					this.comboboxPna1stPort.SelectedIndex = 0;
					this.comboboxPna3rdPort.SelectedIndex = 1;
					num = (short)1996816425;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1E7:
					num = (short)254345232;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2DC:
					this.comboboxPna1stPort.SelectedIndex = num6;
					this.comboboxPna3rdPort.SelectedIndex = num7;
					num = (short)259325959;
					num3 = (int)((IntPtr)num);
					continue;
					IL_422:
					this.comboboxPna2ndPort.SelectedIndex = 0;
					this.comboboxPna4thPort.SelectedIndex = 1;
					num = (short)1804271624;
					num3 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00124DE0 File Offset: 0x00122FE0
		private bool AdequateToFacilitateAGoodAFRMeasurements()
		{
			short num = (short)1472069632;
			switch (num)
			{
			default:
			{
				num = (short)1618804739;
				int num2 = (int)((IntPtr)num);
				bool result;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						result = true;
						double startFrequency = this.thePNA.GetStartFrequency(this.MeasuringChanNum);
						double stopFrequency = this.thePNA.GetStopFrequency(this.MeasuringChanNum);
						int numOfSweepPoints = this.thePNA.GetNumOfSweepPoints(this.MeasuringChanNum);
						double num3 = (stopFrequency - startFrequency) / (double)(numOfSweepPoints - 1);
						num = (short)1581514753;
						if (num == 0)
						{
						}
						num = (short)972029954;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)1914372096;
						string string_ = "Measurement settings are not adequate to facilitate a good AFR measurement: start and step frequency are not equal;";
						this.AddMessage(string_);
						result = false;
						num = (short)1756430340;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						double startFrequency;
						double num3;
						if (startFrequency != num3)
						{
							num = (short)1282146305;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					case 3:
						goto IL_80;
					case 4:
					{
						num = (short)642642430;
						short num4 = num;
						num = (short)1557918206;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_69;
						}
						goto Block_1;
					}
					default:
						goto IL_80;
					}
					IL_69:
					num = (short)1228472320;
					num2 = (int)((IntPtr)num);
					continue;
					IL_80:
					if (!this.theAFR.IsBandLimitedDevice)
					{
						goto IL_69;
					}
					return true;
				}
				Block_1:
				num = (short)534904832;
				if (num == 0)
				{
				}
				return result;
			}
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00124F64 File Offset: 0x00123164
		private bool InitTestMultiports_Get_Available_Ports()
		{
			short num = (short)1178271744;
			switch (num)
			{
			}
			IEnumerator enumerator;
			for (;;)
			{
				num = (short)2086141953;
				if (num != 0)
				{
				}
				bool flag = true;
				num = (short)1009778696;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						List<int> list;
						this.PnaTestPorts = list.ToArray();
						this.AddMessage(string.Format("Channel {0} is NOT calibrated;", this.MeasuringChanNum));
						num = (short)1692598284;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)1864302597;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)591432230;
						short num3 = num;
						num = (short)863865382;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_184;
						default:
							num = (short)779026432;
							if (num == 0)
							{
							}
							num = (short)163708928;
							this.PnaTestPorts = this.thePNA.GetCalibratedPortsOfChannel(this.MeasuringChanNum);
							num = (short)892272647;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
					case 13:
						num = (short)223739914;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (!flag)
						{
							num = (short)1281622025;
							num2 = (int)((IntPtr)num);
							continue;
						}
						enumerator = this.NPortRemapStackPanel.Children.GetEnumerator();
						goto IL_184;
					case 5:
					{
						if (this.thePNA.IsStandardChannel(this.MeasuringChanNum))
						{
							num = (short)1352531970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string string_ = string.Format("Channel {0} is NOT valid for AFR;", this.MeasuringChanNum);
						this.AddMessage(string_);
						flag = false;
						num = (short)1868890123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_2B6;
					case 7:
					case 11:
					case 12:
						num = (short)11730948;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						if (this.thePNA.IsCalibrationON(this.MeasuringChanNum))
						{
							num = (short)1728380929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<int> list = new List<int>();
						int num4 = 1;
						num = (short)1660223491;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_441;
					case 10:
					{
						int num4;
						if (num4 > this.thePNA.NumberOfPort)
						{
							num = (short)1735327744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						List<int> list;
						list.Add(num4);
						num4++;
						num = (short)1775566861;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_184:
					num = (short)1967194118;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_2B6:
			try
			{
				num = (short)2022572037;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.comboBox_0.ItemsSource = this.PnaTestPorts;
						illustrationFixtureThruPorts.comboBox_1.ItemsSource = this.PnaTestPorts;
						illustrationFixtureThruPorts.comboBox_2.ItemsSource = this.PnaTestPorts;
						illustrationFixtureThruPorts.comboBox_3.ItemsSource = this.PnaTestPorts;
						num = (short)1362100230;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)82903042;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_3D8;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)105447425;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = enumerator.Current as IllustrationFixtureThruPorts;
						num = (short)1755971588;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts != null)
						{
							num = (short)1822621696;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					num = (short)2091384835;
					num2 = (int)((IntPtr)num);
				}
				IL_3D8:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = (short)75038721;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_43E;
						case 1:
							if (disposable != null)
							{
								num = (short)1587216386;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_43E;
						case 2:
							disposable.Dispose();
							num = (short)1763377152;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_43E:;
			}
			return true;
			IL_441:
			this.buttonMeasure.IsEnabled = false;
			return false;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x001253DC File Offset: 0x001235DC
		private bool InitTestMultiPorts_Pre_Select_Ports()
		{
			short num = (short)2081030144;
			switch (num)
			{
			default:
			{
				num = (short)449314823;
				int num2 = (int)((IntPtr)num);
				bool result;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					case 9:
					{
						num = (short)1926296673;
						short num3 = num;
						num = (short)1131213921;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4D;
						}
						goto Block_3;
					}
					case 1:
						this.AddMessage(string.Format("Lack of test ports, at least need {0} ports to perform the measurement.", this.theAFR.NumOfMeasurementPorts));
						result = false;
						num = (short)48562176;
						num = (short)1544355849;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 5:
						break;
					case 3:
					case 4:
						num = (short)1953628170;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1924530184;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)143327233;
						if (num == 0)
						{
							goto IL_188;
						}
						goto IL_188;
					case 8:
					{
						if (this.theAFR.IsDifferential)
						{
							num = (short)1425735691;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte1Index = 2 * num4;
						illustrationFixtureThruPorts.ComboBoxRight1Index = 2 * num4 + 1;
						num = (short)1042284546;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						int count;
						if (num4 >= count)
						{
							num = (short)1810497536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = this.NPortRemapStackPanel.Children[num4] as IllustrationFixtureThruPorts;
						num = (short)1716781068;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte1Index = 4 * num4;
						illustrationFixtureThruPorts.ComboBoxRight1Index = 4 * num4 + 1;
						illustrationFixtureThruPorts.ComboBoxLefte2Index = 4 * num4 + 2;
						illustrationFixtureThruPorts.ComboBoxRight2Index = 4 * num4 + 3;
						num = (short)686161925;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts != null)
						{
							num = (short)1534722054;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_188;
					}
					IL_4D:
					num4++;
					num = (short)2004221956;
					num2 = (int)((IntPtr)num);
					continue;
					IL_188:
					int num5 = this.PnaTestPorts.Length;
					result = true;
					if (num5 < this.theAFR.NumOfMeasurementPorts)
					{
						num = (short)1502281729;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						int count = this.NPortRemapStackPanel.Children.Count;
						num4 = 0;
						num = (short)766705667;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_3:
				num = (short)1820721152;
				if (num == 0)
				{
				}
				return result;
			}
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00125680 File Offset: 0x00123880
		private int GetMappedPNATestPort(int dutPhysicalPortNum)
		{
			short num = (short)1623261184;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1481441280;
				switch (num2)
				{
				case 1:
					num = (short)2070806530;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_F7;
				}
				for (;;)
				{
					switch (dutPhysicalPortNum)
					{
					case 1:
						goto IL_B3;
					case 2:
						goto IL_C4;
					case 3:
					{
						num = (short)1324388430;
						short num3 = num;
						num = (short)32084046;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_1;
					}
					case 4:
						goto IL_102;
					}
					break;
				}
				num = (short)442040321;
				if (num == 0)
				{
				}
				num = (short)419430401;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			goto IL_D5;
			IL_B3:
			return (int)this.comboboxPna1stPort.SelectedValue;
			IL_C4:
			return (int)this.comboboxPna2ndPort.SelectedValue;
			IL_D5:
			num = (short)1009516544;
			if (num == 0)
			{
			}
			return (int)this.comboboxPna3rdPort.SelectedValue;
			IL_F7:
			throw new ArgumentException("DUT port number can only be 1, 2, 3 or 4.");
			IL_102:
			return (int)this.comboboxPna4thPort.SelectedValue;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x001257A0 File Offset: 0x001239A0
		private int[] GetAllMultiportMappedPNATestPort()
		{
			short num = (short)931528704;
			switch (num)
			{
			}
			int[] array;
			for (;;)
			{
				array = new int[this.theAFR.NumOfMeasurementPorts];
				int count = this.NPortRemapStackPanel.Children.Count;
				int num2 = 0;
				num = (short)682098692;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)774176768;
						goto IL_FF;
					case 1:
						return array;
					case 2:
					case 4:
						num = (short)313327621;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_FF;
					case 5:
					{
						if (num2 >= count)
						{
							num = (short)1557331969;
							num3 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = this.NPortRemapStackPanel.Children[num2] as IllustrationFixtureThruPorts;
						num = (short)2080899079;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						num = (short)1955921921;
						if (num == 0)
						{
						}
						num = (short)873594888;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts != null)
						{
							num = (short)1780940806;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FF;
					}
					case 8:
					{
						num = (short)1240505361;
						short num4 = num;
						num = (short)739023889;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FF;
						default:
						{
							num = (short)671219712;
							if (num == 0)
							{
							}
							if (this.theAFR.IsDifferential)
							{
								num = (short)644743177;
								num3 = (int)((IntPtr)num);
								continue;
							}
							IllustrationFixtureThruPorts illustrationFixtureThruPorts;
							array[2 * num2] = illustrationFixtureThruPorts.ComboBoxLeft1SelectedNum;
							array[2 * num2 + 1] = illustrationFixtureThruPorts.ComboBoxRight1SelectedNum;
							num = (short)207028227;
							num3 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 9:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						array[4 * num2] = illustrationFixtureThruPorts.ComboBoxLeft1SelectedNum;
						array[4 * num2 + 1] = illustrationFixtureThruPorts.ComboBoxRight1SelectedNum;
						array[4 * num2 + 2] = illustrationFixtureThruPorts.ComboBoxLeft2SelectedNum;
						array[4 * num2 + 3] = illustrationFixtureThruPorts.ComboBoxRight2SelectedNum;
						num = (short)1210318848;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_FF:
					num2++;
					num = (short)795803650;
					num3 = (int)((IntPtr)num);
				}
			}
			return array;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x001259D4 File Offset: 0x00123BD4
		private void Measure_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)723058688;
				switch (num)
				{
				default:
				{
					num = (short)1692074046;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)740229171;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							int mappedPNATestPort = this.GetMappedPNATestPort(1);
							int mappedPNATestPort2 = this.GetMappedPNATestPort(2);
							FixtureNames fixName = this._fixtureName + 1;
							this.theAFR.Worker.MeasureStd(fixName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort,
								mappedPNATestPort2
							});
							num = (short)429916225;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
						case 8:
						case 9:
						case 21:
						case 22:
						case 23:
						case 27:
						case 33:
						case 41:
						case 43:
						case 47:
						case 49:
						case 58:
						case 60:
						case 61:
						case 65:
						case 66:
						case 67:
							num = (short)40894489;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)1412562973;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)121307155;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							int mappedPNATestPort3 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort4 = this.GetMappedPNATestPort(3);
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, new int[]
							{
								mappedPNATestPort3,
								mappedPNATestPort4
							});
							num = (short)395051051;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (this.theAFR.IsUseStdNPortsFixture)
							{
								num = (short)220790797;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_5D5;
						case 7:
							num = (short)631767094;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							if (this._standardType == StandardTypes.Std2xThru)
							{
								num = (short)1515913280;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1076953130;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						{
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)132579365;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int mappedPNATestPort5 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort6 = this.GetMappedPNATestPort(2);
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, new int[]
							{
								mappedPNATestPort5,
								mappedPNATestPort6
							});
							num = (short)984875010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
							num = (short)674758706;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
						{
							int mappedPNATestPort7 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort8 = this.GetMappedPNATestPort(2);
							int mappedPNATestPort9 = this.GetMappedPNATestPort(3);
							int mappedPNATestPort10 = this.GetMappedPNATestPort(4);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort7,
								mappedPNATestPort8,
								mappedPNATestPort9,
								mappedPNATestPort10
							});
							num = (short)742326321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 14:
						{
							int[] allMultiportMappedPNATestPort = this.GetAllMultiportMappedPNATestPort();
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, allMultiportMappedPNATestPort);
							num = (short)1904934959;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 15:
							if (this._standardType == StandardTypes.Std2nd2xThru)
							{
								num = (short)1032912900;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)225312786;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
						{
							int mappedPNATestPort11 = this.GetMappedPNATestPort(1);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort11
							});
							num = (short)1891237949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 17:
							num = (short)782499875;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (this._standardType == StandardTypes.StdFixturedDut)
							{
								num = (short)1456603139;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1635254311;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)2137063472;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_733;
						case 20:
							num = (short)1091829766;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
						{
							int mappedPNATestPort12 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort13 = this.GetMappedPNATestPort(2);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort12,
								mappedPNATestPort13
							});
							num = (short)1965686842;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 25:
							goto IL_D0C;
						case 26:
						{
							if (this._fixtureName.IsOnLeftSide())
							{
								num = (short)2106064912;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int mappedPNATestPort14 = this.GetMappedPNATestPort(2);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort14
							});
							num = (short)1045757985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 28:
							if (this.theAFR.IsUseStdNPortsFixture)
							{
								num = (short)2052456449;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_733;
						case 29:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)1454899234;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1917190155;
							num2 = (int)((IntPtr)num);
							continue;
						case 30:
							num = (short)142475290;
							num2 = (int)((IntPtr)num);
							continue;
						case 31:
						{
							int mappedPNATestPort15 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort16 = this.GetMappedPNATestPort(2);
							int mappedPNATestPort17 = this.GetMappedPNATestPort(3);
							int mappedPNATestPort18 = this.GetMappedPNATestPort(4);
							FixtureNames fixName2 = this._fixtureName + 1;
							this.theAFR.Worker.MeasureStd(fixName2, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort15,
								mappedPNATestPort16,
								mappedPNATestPort17,
								mappedPNATestPort18
							});
							num = (short)1739522070;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 32:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)1897070612;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_5D5;
						case 34:
						{
							int[] allMultiportMappedPNATestPort2 = this.GetAllMultiportMappedPNATestPort();
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, allMultiportMappedPNATestPort2);
							num = (short)1532756028;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 35:
							goto IL_D1A;
						case 36:
							num = (short)981205045;
							num2 = (int)((IntPtr)num);
							continue;
						case 37:
						{
							int mappedPNATestPort19 = this.GetMappedPNATestPort(1);
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, new int[]
							{
								mappedPNATestPort19
							});
							num = (short)120913986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 38:
							if (this._standardType == StandardTypes.StdFixturedDut)
							{
								num = (short)2104754188;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)742260780;
							num2 = (int)((IntPtr)num);
							continue;
						case 39:
							if (this._standardType.IsReflection())
							{
								num = (short)1134034974;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D0E;
						case 40:
						{
							int mappedPNATestPort20 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort21 = this.GetMappedPNATestPort(3);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort20,
								mappedPNATestPort21
							});
							num = (short)611450921;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 42:
							if (this._standardType == StandardTypes.Std2nd2xThru)
							{
								num = (short)170721332;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)931266598;
							num2 = (int)((IntPtr)num);
							continue;
						case 44:
							if (this._standardType.IsReflection())
							{
								num = (short)1191051327;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D14;
						case 45:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)2054553636;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2D2;
						case 46:
							num = (short)1684013113;
							num2 = (int)((IntPtr)num);
							continue;
						case 48:
							num = (short)478281756;
							num2 = (int)((IntPtr)num);
							continue;
						case 50:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)75628558;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1235812407;
							num2 = (int)((IntPtr)num);
							continue;
						case 51:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)629735470;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_163;
						case 52:
							num = (short)966393901;
							num2 = (int)((IntPtr)num);
							continue;
						case 53:
							if (this.theAFR.IsUseStdNPortsFixture)
							{
								num = (short)2112946207;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_2D2;
						case 54:
							if (this._standardType == StandardTypes.Std2xThru)
							{
								num = (short)418054144;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)696451087;
							num2 = (int)((IntPtr)num);
							continue;
						case 55:
						{
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)1606549509;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int mappedPNATestPort22 = this.GetMappedPNATestPort(1);
							int mappedPNATestPort23 = this.GetMappedPNATestPort(2);
							int mappedPNATestPort24 = this.GetMappedPNATestPort(3);
							int mappedPNATestPort25 = this.GetMappedPNATestPort(4);
							this.theAFR.Worker.MeasureStdFixturedDut(this.thePNA, new int[]
							{
								mappedPNATestPort22,
								mappedPNATestPort23,
								mappedPNATestPort24,
								mappedPNATestPort25
							});
							num = (short)1065091081;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 56:
							if (this.theAFR.IsSingleEnded)
							{
								num = (short)1272446983;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1222836234;
							num2 = (int)((IntPtr)num);
							continue;
						case 57:
							if (this.theAFR.IsUseStdNPortsFixture)
							{
								num = (short)1398931480;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_163;
						case 59:
						{
							if (this._fixtureName.IsOnLeftSide())
							{
								num = (short)1606549544;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int mappedPNATestPort26 = this.GetMappedPNATestPort(2);
							int mappedPNATestPort27 = this.GetMappedPNATestPort(4);
							this.theAFR.Worker.MeasureStd(this._fixtureName, this._standardType, this.thePNA, new int[]
							{
								mappedPNATestPort26,
								mappedPNATestPort27
							});
							num = (short)224329751;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 63:
							num = (short)1608581179;
							num2 = (int)((IntPtr)num);
							continue;
						case 64:
							num = (short)1850933280;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (this.Measuring)
						{
							num = (short)1230897169;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Cursor = Cursors.Wait;
						this.Measuring = true;
						num = (short)1654259768;
						num2 = (int)((IntPtr)num);
						continue;
						IL_163:
						int mappedPNATestPort28 = this.GetMappedPNATestPort(1);
						int mappedPNATestPort29 = this.GetMappedPNATestPort(2);
						this.theAFR.Worker.MeasureStd2XThru(this.thePNA, new int[]
						{
							mappedPNATestPort28,
							mappedPNATestPort29
						});
						num = (short)2037579784;
						num2 = (int)((IntPtr)num);
						continue;
						IL_2D2:
						int mappedPNATestPort30 = this.GetMappedPNATestPort(1);
						int mappedPNATestPort31 = this.GetMappedPNATestPort(2);
						int mappedPNATestPort32 = this.GetMappedPNATestPort(3);
						int mappedPNATestPort33 = this.GetMappedPNATestPort(4);
						this.theAFR.Worker.MeasureStdSecond2XThru(this.thePNA, new int[]
						{
							mappedPNATestPort30,
							mappedPNATestPort31,
							mappedPNATestPort32,
							mappedPNATestPort33
						});
						num = (short)711262275;
						num2 = (int)((IntPtr)num);
						continue;
						IL_5D5:
						int mappedPNATestPort34 = this.GetMappedPNATestPort(1);
						int mappedPNATestPort35 = this.GetMappedPNATestPort(2);
						int mappedPNATestPort36 = this.GetMappedPNATestPort(3);
						int mappedPNATestPort37 = this.GetMappedPNATestPort(4);
						this.theAFR.Worker.MeasureStd2XThru(this.thePNA, new int[]
						{
							mappedPNATestPort34,
							mappedPNATestPort35,
							mappedPNATestPort36,
							mappedPNATestPort37
						});
						num = (short)65563;
						num2 = (int)((IntPtr)num);
						continue;
						IL_733:
						int mappedPNATestPort38 = this.GetMappedPNATestPort(1);
						int mappedPNATestPort39 = this.GetMappedPNATestPort(2);
						this.theAFR.Worker.MeasureStdSecond2XThru(this.thePNA, new int[]
						{
							mappedPNATestPort38,
							mappedPNATestPort39
						});
						num = (short)238551061;
						num2 = (int)((IntPtr)num);
					}
					IL_D0C:
					break;
					IL_D0E:
					throw new NotImplementedException();
					IL_D14:
					throw new NotImplementedException();
					IL_D1A:
					return;
				}
				}
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
				return;
			}
			finally
			{
				this.Measuring = false;
				base.Cursor = Cursors.Arrow;
				this.ShowMessage();
			}
			num = (short)1825570816;
			num = (short)635502593;
			if (num == 0)
			{
			}
			num = (short)131394626;
			short num3 = num;
			num = (short)1386474562;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1095892992;
				if (num == 0)
				{
				}
				base.DialogResult = new bool?(true);
				base.Close();
				break;
			}
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x001267D8 File Offset: 0x001249D8
		private void ClearMessage()
		{
			short num = (short)1076822016;
			num = (short)234616897;
			short num2 = num;
			num = (short)1981347905;
			switch (num2 == num)
			{
			default:
				num = (short)1538850817;
				if (num == 0)
				{
				}
				num = (short)2127429632;
				if (num == 0)
				{
				}
				this.outputMsg.Clear();
				return;
			}
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0012684C File Offset: 0x00124A4C
		private void AddMessage(string string_0)
		{
			short num = (short)942407680;
			num = (short)1268221776;
			short num2 = num;
			num = (short)973768528;
			switch (num2 == num)
			{
			default:
				num = (short)1920532481;
				if (num == 0)
				{
				}
				num = (short)2020605952;
				if (num == 0)
				{
				}
				this.outputMsg.Add(string_0);
				return;
			}
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x001268C4 File Offset: 0x00124AC4
		private void ShowMessage()
		{
			short num = (short)857341954;
			int num2 = (int)((IntPtr)num);
			StringBuilder stringBuilder;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 5:
					num = (short)1171128324;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_18B;
				case 3:
					goto IL_1B9;
				case 4:
				{
					int num3;
					if (num3 >= this.outputMsg.Count)
					{
						num = (short)1142751235;
						num2 = (int)((IntPtr)num);
						continue;
					}
					string value = string.Format("{0}. {1}", num3 + 1, this.outputMsg[num3]).Trim();
					stringBuilder.AppendLine(value);
					num3++;
					num = (short)613416965;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					if (this.outputMsg.Count == 1)
					{
						num = (short)1090781191;
						num2 = (int)((IntPtr)num);
						continue;
					}
					stringBuilder = new StringBuilder();
					int num3 = 0;
					num = (short)876478464;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					goto IL_1CB;
				}
				num = (short)220087286;
				short num4 = num;
				num = (short)1071989750;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1869152256;
					num = (short)1951334400;
					if (num == 0)
					{
					}
					if (this.outputMsg.Count == 0)
					{
						num = (short)1736572929;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.zoneError.Visibility = Visibility.Visible;
					break;
				}
				num = (short)168165382;
				num2 = (int)((IntPtr)num);
			}
			IL_18B:
			num = (short)917438465;
			if (num == 0)
			{
			}
			this.textblockError.Text = string.Empty;
			this.zoneError.Visibility = Visibility.Collapsed;
			return;
			IL_1B9:
			this.textblockError.Text = stringBuilder.ToString();
			return;
			IL_1CB:
			this.textblockError.Text = this.outputMsg[0];
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00126AB4 File Offset: 0x00124CB4
		private void Combobox_Pna1stPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)1835991040;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)884998144;
				switch (num2)
				{
				case 1:
					if (this._ignoreComboboxEvents)
					{
						num = (short)129761283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1419968516;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
					return;
				case 4:
					goto IL_94;
				}
				if (!base.IsInitialized)
				{
					num = (short)670171138;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)535429121;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_94:
			num = (short)1198791464;
			short num3 = num;
			num = (short)1531255592;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)440336384;
				if (num == 0)
				{
				}
				try
				{
					for (;;)
					{
						this._ignoreComboboxEvents = true;
						num = (short)23527438;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num4;
								if ((int)this.comboboxPna3rdPort.SelectedItem == num4)
								{
									num = (short)1791164420;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_116;
							}
							case 1:
								goto IL_177;
							case 2:
							{
								int num5 = (int)e.RemovedItems[0];
								int num4 = (int)this.comboboxPna1stPort.SelectedItem;
								num = (short)1736900611;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								if (this.comboboxPna2ndPort.SelectedItem != null)
								{
									num = (short)894631948;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1B6;
							case 4:
							{
								int num5;
								this.comboboxPna3rdPort.SelectedItem = num5;
								num = (short)1821442056;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								num = (short)1696989190;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							{
								int num4;
								if ((int)this.comboboxPna4thPort.SelectedItem == num4)
								{
									num = (short)108462097;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_177;
							}
							case 7:
								if (this.comboboxPna4thPort.SelectedItem != null)
								{
									num = (short)697040901;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_177;
							case 8:
								goto IL_116;
							case 9:
								goto IL_3C2;
							case 10:
							{
								int num5;
								this.comboboxPna2ndPort.SelectedItem = num5;
								num = (short)2145058829;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
								num = (short)299237392;
								num2 = (int)((IntPtr)num);
								continue;
							case 12:
								num = (short)1312423951;
								num2 = (int)((IntPtr)num);
								continue;
							case 13:
								goto IL_1B6;
							case 14:
								if (e.RemovedItems.Count > 0)
								{
									num = (short)34406411;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_177;
							case 15:
							{
								int num4;
								if ((int)this.comboboxPna2ndPort.SelectedItem == num4)
								{
									num = (short)1739653130;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1B6;
							}
							case 16:
								if (e.AddedItems.Count > 0)
								{
									num = (short)2010185730;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_177;
							case 17:
							{
								int num5;
								this.comboboxPna4thPort.SelectedItem = num5;
								num = (short)1418854401;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 18:
								if (this.comboboxPna3rdPort.SelectedItem != null)
								{
									num = (short)1177092115;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_116;
							case 19:
								num = (short)595394560;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_116:
							num = (short)1584660487;
							num2 = (int)((IntPtr)num);
							continue;
							IL_177:
							num = (short)278659081;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1B6:
							num = (short)2118516754;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_3C2:;
				}
				finally
				{
					num = (short)1032060929;
					if (num == 0)
					{
					}
					this._ignoreComboboxEvents = false;
				}
				break;
			}
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00126EBC File Offset: 0x001250BC
		private void Combobox_Pna2ndPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)585433088;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (this._ignoreComboboxEvents)
					{
						num = (short)1462239235;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)194772993;
					if (num == 0)
					{
					}
					num = (short)1158610948;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
					return;
				case 4:
					goto IL_A5;
				}
				num = (short)641859584;
				if (!base.IsInitialized)
				{
					num = (short)1023475714;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1388642305;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A5:
			num = (short)102675569;
			short num3 = num;
			num = (short)1379185777;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)460521472;
				if (num == 0)
				{
				}
				try
				{
					for (;;)
					{
						this._ignoreComboboxEvents = true;
						num = (short)1034878990;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num4;
								if ((int)this.comboboxPna3rdPort.SelectedItem == num4)
								{
									num = (short)682426372;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_127;
							}
							case 1:
								goto IL_188;
							case 2:
							{
								int num5 = (int)e.RemovedItems[0];
								int num4 = (int)this.comboboxPna2ndPort.SelectedItem;
								num = (short)445906947;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 3:
								if (this.comboboxPna1stPort.SelectedItem != null)
								{
									num = (short)1593966604;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1C7;
							case 4:
							{
								int num5;
								this.comboboxPna3rdPort.SelectedItem = num5;
								num = (short)1757151240;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 5:
								num = (short)132644870;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							{
								int num4;
								if ((int)this.comboboxPna4thPort.SelectedItem == num4)
								{
									num = (short)579928081;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_188;
							}
							case 7:
								if (this.comboboxPna4thPort.SelectedItem != null)
								{
									num = (short)1798504453;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_188;
							case 8:
								goto IL_127;
							case 9:
								goto IL_3D3;
							case 10:
							{
								int num5;
								this.comboboxPna1stPort.SelectedItem = num5;
								num = (short)1023541261;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
								num = (short)591855632;
								num2 = (int)((IntPtr)num);
								continue;
							case 12:
								num = (short)1223491599;
								num2 = (int)((IntPtr)num);
								continue;
							case 13:
								goto IL_1C7;
							case 14:
								if (e.RemovedItems.Count > 0)
								{
									num = (short)1691942923;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_188;
							case 15:
							{
								int num4;
								if ((int)this.comboboxPna1stPort.SelectedItem == num4)
								{
									num = (short)1973878794;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1C7;
							}
							case 16:
								if (e.AddedItems.Count > 0)
								{
									num = (short)1726611458;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_188;
							case 17:
							{
								int num5;
								this.comboboxPna4thPort.SelectedItem = num5;
								num = (short)203751425;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 18:
								if (this.comboboxPna3rdPort.SelectedItem != null)
								{
									num = (short)1345519635;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_127;
							case 19:
								num = (short)508952576;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_127:
							num = (short)595787783;
							num2 = (int)((IntPtr)num);
							continue;
							IL_188:
							num = (short)745209865;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1C7:
							num = (short)1644757010;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_3D3:;
				}
				finally
				{
					this._ignoreComboboxEvents = false;
				}
				break;
			}
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x001272C4 File Offset: 0x001254C4
		private void Combobox_Pna3rdPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)1417543680;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_77;
				case 1:
					if (!this._ignoreComboboxEvents)
					{
						num = (short)270139396;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
					return;
				case 3:
					return;
				case 4:
				{
					num = (short)642696721;
					short num3 = num;
					num = (short)561956369;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_49;
					}
					goto Block_1;
				}
				default:
					goto IL_77;
				}
				IL_49:
				num = (short)2035286019;
				num2 = (int)((IntPtr)num);
				continue;
				IL_77:
				if (!base.IsInitialized)
				{
					num = (short)1387528194;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)72876033;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)506527744;
			num = (short)1161756673;
			if (num == 0)
			{
			}
			num = (short)959840256;
			if (num == 0)
			{
			}
			try
			{
				for (;;)
				{
					this._ignoreComboboxEvents = true;
					num = (short)1091895310;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num4;
							if ((int)this.comboboxPna2ndPort.SelectedItem == num4)
							{
								num = (short)2133000196;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12C;
						}
						case 1:
							goto IL_18D;
						case 2:
						{
							int num5 = (int)e.RemovedItems[0];
							int num4 = (int)this.comboboxPna3rdPort.SelectedItem;
							num = (short)87490563;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							if (this.comboboxPna1stPort.SelectedItem != null)
							{
								num = (short)1750401036;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CC;
						case 4:
						{
							int num5;
							this.comboboxPna2ndPort.SelectedItem = num5;
							num = (short)580255752;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							num = (short)181010438;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
						{
							int num4;
							if ((int)this.comboboxPna4thPort.SelectedItem == num4)
							{
								num = (short)1993474065;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18D;
						}
						case 7:
							if (this.comboboxPna4thPort.SelectedItem != null)
							{
								num = (short)251396101;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18D;
						case 8:
							goto IL_12C;
						case 9:
							goto IL_3D8;
						case 10:
						{
							int num5;
							this.comboboxPna1stPort.SelectedItem = num5;
							num = (short)1176698893;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
							num = (short)1043005456;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							num = (short)265027599;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							goto IL_1CC;
						case 14:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)234946571;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18D;
						case 15:
						{
							int num4;
							if ((int)this.comboboxPna1stPort.SelectedItem == num4)
							{
								num = (short)300941322;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CC;
						}
						case 16:
							if (e.AddedItems.Count > 0)
							{
								num = (short)1931411458;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_18D;
						case 17:
						{
							int num5;
							this.comboboxPna4thPort.SelectedItem = num5;
							num = (short)1973485569;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							if (this.comboboxPna2ndPort.SelectedItem != null)
							{
								num = (short)236519443;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12C;
						case 19:
							num = (short)286523392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_12C:
						num = (short)1058209799;
						num2 = (int)((IntPtr)num);
						continue;
						IL_18D:
						num = (short)1933639689;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1CC:
						num = (short)1263861778;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3D8:;
			}
			finally
			{
				this._ignoreComboboxEvents = false;
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x001276D0 File Offset: 0x001258D0
		private void Combobox_Pna4thPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)1431437312;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_77;
				case 1:
				{
					num = (short)2141074752;
					short num3 = num;
					num = (short)1194341696;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1E;
					case 1:
						goto IL_C8;
					}
					goto Block_1;
				}
				case 2:
					if (!this._ignoreComboboxEvents)
					{
						num = (short)303955969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 3:
					return;
				case 4:
					goto IL_3CB;
				default:
					goto IL_77;
				}
				IL_1E:
				num = (short)412745732;
				num2 = (int)((IntPtr)num);
				continue;
				IL_77:
				if (!base.IsInitialized)
				{
					num = (short)205914115;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1423376386;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)289800192;
			IL_C8:
			num = (short)346095616;
			if (num == 0)
			{
			}
			try
			{
				for (;;)
				{
					this._ignoreComboboxEvents = true;
					num = (short)1062273036;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.comboboxPna2ndPort.SelectedItem != null)
							{
								num = (short)206307345;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_25B;
						case 1:
							if (e.AddedItems.Count > 0)
							{
								num = (short)623050771;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1D2;
						case 2:
							goto IL_1D2;
						case 3:
						{
							int num4;
							this.comboboxPna3rdPort.SelectedItem = num4;
							num = (short)1812332546;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							goto IL_3BF;
						case 5:
						{
							int num5;
							if ((int)this.comboboxPna2ndPort.SelectedItem == num5)
							{
								num = (short)546439186;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_25B;
						}
						case 6:
							if (this.comboboxPna1stPort.SelectedItem != null)
							{
								num = (short)1159593994;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20C;
						case 7:
						{
							int num5;
							if ((int)this.comboboxPna1stPort.SelectedItem == num5)
							{
								num = (short)1625686032;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20C;
						}
						case 8:
							goto IL_25B;
						case 9:
							if (this.comboboxPna3rdPort.SelectedItem != null)
							{
								num = (short)1925775375;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1D2;
						case 10:
							num = (short)2099773447;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							goto IL_20C;
						case 12:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)559874062;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1D2;
						case 13:
						{
							int num5;
							if ((int)this.comboboxPna3rdPort.SelectedItem == num5)
							{
								num = (short)1266876419;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1D2;
						}
						case 14:
							num = (short)656277505;
							num2 = (int)((IntPtr)num);
							continue;
						case 15:
							num = (short)379650061;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
						{
							int num4;
							this.comboboxPna1stPort.SelectedItem = num4;
							num = (short)161349643;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 17:
							num = (short)1132134405;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
						{
							int num4;
							this.comboboxPna2ndPort.SelectedItem = num4;
							num = (short)1451360264;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 19:
						{
							int num4 = (int)e.RemovedItems[0];
							int num5 = (int)this.comboboxPna4thPort.SelectedItem;
							num = (short)656736262;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_1D2:
						num = (short)1821376516;
						num2 = (int)((IntPtr)num);
						continue;
						IL_20C:
						num = (short)1238302720;
						num2 = (int)((IntPtr)num);
						continue;
						IL_25B:
						num = (short)897777673;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3BF:;
			}
			finally
			{
				this._ignoreComboboxEvents = false;
			}
			return;
			IL_3CB:
			num = (short)73859073;
			if (num == 0)
			{
			}
		}

		// Token: 0x0400083B RID: 2107
		private readonly AutoFixtureRemoval theAFR;

		// Token: 0x0400083C RID: 2108
		private readonly PnaSession thePNA;

		// Token: 0x0400083D RID: 2109
		private readonly FixtureNames _fixtureName;

		// Token: 0x0400083E RID: 2110
		private readonly StandardTypes _standardType;

		// Token: 0x0400083F RID: 2111
		private readonly UserControl _uctrlIllustration;

		// Token: 0x04000841 RID: 2113
		private bool Measuring;

		// Token: 0x04000842 RID: 2114
		private readonly List<string> outputMsg = new List<string>();

		// Token: 0x04000843 RID: 2115
		private bool _ignoreComboboxEvents;
	}
}
