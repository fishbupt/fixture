using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using AFR.Data;

namespace AFR.UI
{
	// Token: 0x02000106 RID: 262
	[ComVisible(false)]
	public partial class WndRemapPorts : Window
	{
		// Token: 0x0600118D RID: 4493 RVA: 0x00130CD4 File Offset: 0x0012EED4
		public WndRemapPorts(AutoFixtureRemoval autoFixtureRemoval_0, FixtureNames fixName, StandardTypes stdType, SParameterDataSet stdDatset, UserControl illus, FixtureStandard fixtureStd)
		{
			this.theAFR = autoFixtureRemoval_0;
			this._fixtureName = fixName;
			this._standardType = stdType;
			this._standard = fixtureStd;
			this._dataset = stdDatset;
			this._uctrlIllustration = illus;
			this.InitializeComponent();
			try
			{
				if (stdType == StandardTypes.StdFixturedDut && this.theAFR.IsMultiFixturesCharacterization)
				{
					this.InitMultiportUI();
				}
				else if (this.InitUI())
				{
					if (this.InitPorts())
					{
						if (this.AdequateToFacilitateAGoodAFRMeasurements())
						{
							this.SetupRemapInternal();
							this.ShowMessage();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
				this.buttonLoad.IsEnabled = false;
			}
			finally
			{
				this.ShowMessage();
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x00130DB8 File Offset: 0x0012EFB8
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x00130E28 File Offset: 0x0012F028
		public bool NeedShowWindow
		{
			get
			{
				short num = (short)38567150;
				short num2 = num;
				num = (short)73039086;
				switch (num2 == num)
				{
				default:
					num = (short)1973551105;
					if (num == 0)
					{
					}
					num = (short)1060569088;
					num = (short)2095316992;
					if (num == 0)
					{
					}
					return this._needShowWindow;
				}
			}
			private set
			{
				short num = (short)1742471169;
				if (num == 0)
				{
				}
				num = (short)1267174538;
				short num2 = num;
				num = (short)1653771402;
				switch (num2 == num)
				{
				default:
					num = (short)1750401024;
					num = (short)895418368;
					if (num == 0)
					{
					}
					this._needShowWindow = value;
					return;
				}
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x00130E98 File Offset: 0x0012F098
		private bool Is_SE_Reflect_Left
		{
			get
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)634257412;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)322651367;
							short num3 = num;
							num = (short)959268071;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1764884480;
								if (num == 0)
								{
								}
								if (this._standardType.IsReflection())
								{
									num = (short)1885208579;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return false;
							}
							break;
						}
						case 1:
							goto IL_11C;
						case 2:
							num = (short)606994432;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)2098528261;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							num = (short)28901377;
							if (num == 0)
							{
							}
							if (this._fixtureName.IsOnLeftSide())
							{
								num = (short)2144993281;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						}
						if (!this.theAFR.IsSingleEnded)
						{
							return false;
						}
						num = (short)1186136066;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_11C:
				num = (short)396951552;
				return true;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00130FD0 File Offset: 0x0012F1D0
		private bool Is_SE_Reflect_Right
		{
			get
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)1719730180;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1132552200;
							short num3 = num;
							num = (short)42557448;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1103364096;
								if (num == 0)
								{
								}
								if (this._standardType.IsReflection())
								{
									num = (short)429522947;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return false;
							}
							break;
						}
						case 1:
							goto IL_11C;
						case 2:
							num = (short)1895497728;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)1663041541;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)1449394177;
							if (num == 0)
							{
							}
							break;
						case 5:
							if (this._fixtureName.IsOnRightSide())
							{
								num = (short)1417543681;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						}
						if (!this.theAFR.IsSingleEnded)
						{
							return false;
						}
						num = (short)1028259842;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_11C:
				num = (short)901840896;
				return true;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x00131108 File Offset: 0x0012F308
		private bool Is_SE_Thru
		{
			get
			{
				if (this._standard is FixtureSingleEndedThruStandard)
				{
					short num = (short)1608384513;
					if (num == 0)
					{
					}
					num = (short)712851553;
					short num2 = num;
					num = (short)1002455137;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)565116928;
						if (num == 0)
						{
						}
						num = (short)1396899840;
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00131184 File Offset: 0x0012F384
		private bool Is_BAL_Reflect_Left
		{
			get
			{
				for (;;)
				{
					IL_00:
					short num = (short)190709764;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)364234568;
							short num3 = num;
							num = (short)1693960008;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)765853696;
								if (num == 0)
								{
								}
								num = (short)1925840897;
								if (num == 0)
								{
								}
								if (this._standardType.IsReflection())
								{
									num = (short)1670381571;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return false;
							}
							break;
						}
						case 1:
							return true;
						case 2:
							num = (short)1577648128;
							num = (short)45088768;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)33816581;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (this._fixtureName.IsOnLeftSide())
							{
								num = (short)1353580545;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						}
						if (!this.theAFR.IsDifferential)
						{
							return false;
						}
						num = (short)1364000770;
						num2 = (int)((IntPtr)num);
					}
				}
				return true;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x001312BC File Offset: 0x0012F4BC
		private bool Is_BAL_Reflect_Right
		{
			get
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)2031419396;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)2055930264;
							short num3 = num;
							num = (short)1594753432;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)653590528;
								if (num == 0)
								{
								}
								if (this._standardType.IsReflection())
								{
									num = (short)1057357827;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return false;
							}
							break;
						}
						case 1:
							goto IL_11F;
						case 2:
							num = (short)482672641;
							if (num == 0)
							{
							}
							num = (short)791478272;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)670892037;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (this._fixtureName.IsOnRightSide())
							{
								num = (short)1417871361;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						}
						if (!this.theAFR.IsDifferential)
						{
							return false;
						}
						num = (short)1101922306;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_11F:
				num = (short)1369178112;
				return true;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x001313F4 File Offset: 0x0012F5F4
		private bool Is_BAL_Thru
		{
			get
			{
				if (this._standard is FixtureDifferentialThruStandard)
				{
					short num = (short)1268400604;
					short num2 = num;
					num = (short)2092646876;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)233242625;
						if (num == 0)
						{
						}
						num = (short)617152512;
						if (num == 0)
						{
						}
						num = (short)2012872704;
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x00131470 File Offset: 0x0012F670
		private bool Is_SE_Dataset
		{
			get
			{
				if (this._dataset.e())
				{
					short num = (short)681836545;
					if (num == 0)
					{
					}
					num = (short)1021427293;
					short num2 = num;
					num = (short)1824964189;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)956825600;
						if (num == 0)
						{
						}
						num = (short)973996032;
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x001314EC File Offset: 0x0012F6EC
		private bool Is_MixedMode_Dataset
		{
			get
			{
				if (this._dataset.c())
				{
					short num = (short)1059906168;
					short num2 = num;
					num = (short)387244664;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)897187841;
						if (num == 0)
						{
						}
						num = (short)553058304;
						if (num == 0)
						{
						}
						num = (short)1237712896;
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00131568 File Offset: 0x0012F768
		private bool InitUI()
		{
			short num = (short)1803616256;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					goto IL_3AB;
				case 1:
					if (this._fixtureName.IsOnLeftSide())
					{
						num = (short)1549860864;
						num = (short)322174993;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.gridLeftPorts.Visibility = Visibility.Collapsed;
					num = (short)1507852310;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					this.textblockStdLeftPort.Text = "Differential Port";
					this.textblockStdRightPort.Text = "Differential Port";
					flag = true;
					num = (short)1862336531;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)601817094;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (!base.IsInitialized)
					{
						num = (short)2028142599;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.contentcontrolIllus.Content = this._uctrlIllustration;
					num = (short)1627783192;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (flag)
					{
						num = (short)1613889554;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				case 6:
					if (this.theAFR.IsMultiFixturesCharacterization)
					{
						num = (short)1470693396;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2A1;
				case 7:
					return false;
				case 8:
				case 12:
					num = (short)588972041;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (this._standardType.IsReflection())
					{
						num = (short)458424336;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 10:
					if (this.theAFR.IsSingleEnded)
					{
						num = (short)1003487255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)337248267;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (!this._dataset.e())
					{
						num = (short)810745858;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_10C;
				case 13:
				case 22:
					break;
				case 14:
					return true;
				case 15:
					num = (short)733085697;
					if (num != 0)
					{
						goto IL_10C;
					}
					goto IL_10C;
				case 16:
					num = (short)183173121;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					this.gridRightPorts.Visibility = Visibility.Collapsed;
					num = (short)2141257741;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					goto IL_164;
				case 19:
					goto IL_10C;
				case 20:
					goto IL_43B;
				case 21:
					this.textblockStandardName.Text = string.Format("{0} {1}", this._fixtureName.ToDisplayName(), this._standardType.ToDisplayName(this.theAFR.IsRunningOnPNA));
					num = (short)943521804;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					flag = true;
					num = (short)851443727;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
					if (this._standardType.IsReflection())
					{
						num = (short)1633157141;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textblockStandardName.Text = this._standardType.ToDisplayName(this.theAFR.IsRunningOnPNA);
					num = (short)199098376;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_3AB;
				}
				flag = false;
				this.textblockStdLeftPort.Text = "Single-Ended Port";
				this.textblockStdRightPort.Text = "Single-Ended Port";
				num = (short)1189871626;
				num2 = (int)((IntPtr)num);
				continue;
				IL_10C:
				num = (short)434963361;
				short num3 = num;
				num = (short)561709985;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_164:
					this.comboboxStd3rdPort.Visibility = Visibility.Collapsed;
					this.comboboxStd4thPort.Visibility = Visibility.Collapsed;
					num = (short)423100430;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					num = (short)439156736;
					if (num == 0)
					{
					}
					num = (short)1674313733;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_2A1:
				num = (short)1059848196;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3AB:
				if (this._standardType != StandardTypes.StdFixturedDut)
				{
					goto IL_2A1;
				}
				num = (short)1107755011;
				num2 = (int)((IntPtr)num);
			}
			return false;
			IL_43B:
			return this.InitMultiportUI();
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x001319B8 File Offset: 0x0012FBB8
		private bool InitMultiportUI()
		{
			short num = (short)492830720;
			switch (num)
			{
			}
			bool result;
			IEnumerator enumerator;
			for (;;)
			{
				result = false;
				num = (short)1036648453;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int left1Id;
					int left2Id;
					int right1Id;
					int right2Id;
					IllustrationFixtureThruPorts illustrationFixtureThruPorts;
					int num3;
					DutPortsMapping dutPortsMapping;
					int[] portsAr;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_691;
					case 1:
						num = (short)1051328544;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 30:
						illustrationFixtureThruPorts = new IllustrationFixtureThruPorts(left1Id, left2Id, right1Id, right2Id);
						num = (short)1378746385;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return true;
					case 4:
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)1906900993;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1321992208;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (!this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)96993283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockStandardName.Text = "Fixture DUT";
						this.LessPortsRemapBorder.Visibility = Visibility.Collapsed;
						this.NPortRemapStackPanel.Visibility = Visibility.Visible;
						this.NPortScrollViewer.Visibility = Visibility.Visible;
						num = (short)1920598020;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					case 24:
						num3 = 0;
						num = (short)1936195611;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_83C;
					case 8:
					{
						string value = string.Format("FixtureA{0}", num3 + 1);
						string value2 = string.Format("FixtureB{0}", num3 + 1);
						FixtureNames fixtureAName;
						bool flag = Enum.TryParse<FixtureNames>(value, out fixtureAName);
						FixtureNames fixtureBName;
						bool flag2 = Enum.TryParse<FixtureNames>(value2, out fixtureBName);
						if (flag)
						{
							num = (short)1140326418;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_83C;
					}
					case 9:
						portsAr = dutPortsMapping.a(false, false).Select(delegate(cu cu_0)
						{
							short num7 = (short)546284810;
							short num8 = num7;
							num7 = (short)902472970;
							switch (num8 == num7)
							{
							default:
								num7 = (short)945094656;
								break;
							case true:
								break;
							}
							num7 = (short)1895628800;
							if (num7 == 0)
							{
							}
							num7 = (short)537067521;
							if (num7 == 0)
							{
							}
							return cu_0.o();
						}).OrderBy(delegate(int int_0)
						{
							short num7 = (short)903631455;
							short num8 = num7;
							num7 = (short)822628959;
							switch (num8 == num7)
							{
							default:
								num7 = (short)1223098368;
								break;
							case true:
								break;
							}
							num7 = (short)645595137;
							if (num7 == 0)
							{
							}
							num7 = (short)882311168;
							if (num7 == 0)
							{
							}
							return int_0;
						}).ToArray<int>();
						num = (short)1489043462;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						illustrationFixtureThruPorts.ComboBoxLefte1Index = 4 * num3;
						illustrationFixtureThruPorts.ComboBoxRight1Index = 4 * num3 + 1;
						illustrationFixtureThruPorts.ComboBoxLefte2Index = 4 * num3 + 2;
						illustrationFixtureThruPorts.ComboBoxRight2Index = 4 * num3 + 3;
						num = (short)2118516758;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					case 22:
						illustrationFixtureThruPorts.update();
						this.NPortRemapStackPanel.Children.Add(illustrationFixtureThruPorts);
						num3++;
						num = (short)377552917;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.theAFR.IsDifferential)
						{
							num = (short)303235085;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					case 13:
						num = (short)1516503073;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)1370554368;
						if (this.Is_SE_Dataset)
						{
							num = (short)1123418132;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1101856777;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						bool flag2;
						if (!flag2)
						{
							num = (short)1259798535;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureAName;
						illustrationFixtureThruPorts.fixtureAName = fixtureAName;
						FixtureNames fixtureBName;
						illustrationFixtureThruPorts.fixtureBName = fixtureBName;
						illustrationFixtureThruPorts.bindingComboBoxSource(portsAr);
						num = (short)1361707031;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num4 = this.theAFR.NumOfMeasurementPorts / 2;
						goto IL_78;
					case 17:
						num = (short)1637154817;
						if (num == 0)
						{
						}
						illustrationFixtureThruPorts.IsTwoPorts = (!this.theAFR.IsDifferential || !this.Is_SE_Dataset);
						illustrationFixtureThruPorts.CorrectLength = this.theAFR.CorrectLength;
						illustrationFixtureThruPorts.CorrectMatch = this.theAFR.CorrectMatch;
						num = (short)865337352;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						num = (short)1094909967;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (this.Is_SE_Dataset)
						{
							num = (short)575537162;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 20:
						num = (short)181862428;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
					case 27:
						num = (short)404226073;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						if (this.theAFR.IsDifferential)
						{
							num = (short)73990173;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22D;
					case 25:
						if (num3 >= num5)
						{
							num = (short)1454440474;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)104136716;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						enumerator = this.NPortRemapStackPanel.Children.GetEnumerator();
						num = (short)1391394816;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						portsAr = dutPortsMapping.a(false).Select(delegate(ct ct_0)
						{
							short num7 = (short)613971654;
							short num8 = num7;
							num7 = (short)1097627334;
							switch (num8 == num7)
							{
							default:
								num7 = (short)1721106432;
								break;
							case true:
								break;
							}
							num7 = (short)258932736;
							if (num7 == 0)
							{
							}
							num7 = (short)623837185;
							if (num7 == 0)
							{
							}
							return ct_0.g();
						}).OrderBy(delegate(int int_0)
						{
							short num7 = (short)1143172413;
							short num8 = num7;
							num7 = (short)1959554365;
							switch (num8 == num7)
							{
							default:
								num7 = (short)2088042496;
								break;
							case true:
								break;
							}
							num7 = (short)772538369;
							if (num7 == 0)
							{
							}
							num7 = (short)933232640;
							if (num7 == 0)
							{
							}
							return int_0;
						}).ToArray<int>();
						num = (short)1337524248;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						num = (short)554696723;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						left1Id = 4 * num3;
						right1Id = 4 * num3 + 1;
						left2Id = 4 * num3 + 2;
						right2Id = 4 * num3 + 3;
						num = (short)1933246494;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num4 = this.theAFR.NumOfMeasurementPorts / 4;
						goto IL_78;
					case 33:
						if (this.Is_SE_Dataset)
						{
							num = (short)2112946207;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_40;
					}
					break;
					IL_40:
					left1Id = 2 * num3;
					left2Id = -1;
					right1Id = 2 * num3 + 1;
					right2Id = -1;
					num = (short)793575426;
					num2 = (int)((IntPtr)num);
					continue;
					IL_78:
					num5 = num4;
					dutPortsMapping = this._dataset.y();
					portsAr = null;
					num = (short)143196174;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22D:
					illustrationFixtureThruPorts.ComboBoxLefte1Index = 2 * num3;
					illustrationFixtureThruPorts.ComboBoxRight1Index = 2 * num3 + 1;
					num = (short)1062797323;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_691:
			try
			{
				num = (short)1158217733;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts3;
						IllustrationFixtureThruPorts illustrationFixtureThruPorts2 = illustrationFixtureThruPorts3;
						illustrationFixtureThruPorts2.comboBoxSelectionChanged = (Action<int, int, int>)Delegate.Combine(illustrationFixtureThruPorts2.comboBoxSelectionChanged, new Action<int, int, int>(this.comboBoxIndexChanged));
						num = (short)569114624;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_7D3;
					case 3:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts3;
						if (illustrationFixtureThruPorts3 != null)
						{
							num = (short)151453697;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1046675462;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1140584374;
						short num6 = num;
						num = (short)2112024502;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1377239040;
							if (num == 0)
							{
							}
							IllustrationFixtureThruPorts illustrationFixtureThruPorts3 = enumerator.Current as IllustrationFixtureThruPorts;
							num = (short)1477509123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 6:
						num = (short)1394933762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)251265028;
					num2 = (int)((IntPtr)num);
				}
				IL_7D3:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = (short)136183809;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_839;
						case 1:
							if (disposable != null)
							{
								num = (short)821624834;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_839;
						case 2:
							disposable.Dispose();
							num = (short)1788542976;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_839:;
			}
			return result;
			IL_83C:
			throw new Exception("Enum parsing of Multiport fixture name fails!");
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0013222C File Offset: 0x0013042C
		private void comboBoxIndexChanged(int portID, int originIndex, int currentIndex)
		{
			short num = (short)1752236033;
			if (num == 0)
			{
			}
			IEnumerator enumerator = this.NPortRemapStackPanel.Children.GetEnumerator();
			try
			{
				num = (short)1701052416;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 3:
					case 7:
					case 10:
					case 16:
						goto IL_144;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1920139270;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = enumerator.Current as IllustrationFixtureThruPorts;
						num = (short)1965162498;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts != null)
						{
							num = (short)579403797;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_144;
					}
					case 4:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (portID != illustrationFixtureThruPorts.ComboBoxRight2ID)
						{
							num = (short)1789984773;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_144;
					}
					case 5:
						num = (short)1577451531;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						num = (short)1198260241;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)456327183;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte2Index = originIndex;
						num = (short)2024079367;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts.ComboBoxRight2Index == currentIndex)
						{
							num = (short)50724888;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_144;
					}
					case 12:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (portID != illustrationFixtureThruPorts.ComboBoxLeft1ID)
						{
							num = (short)1882390548;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 13:
						num = (short)1843462166;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (portID != illustrationFixtureThruPorts.ComboBoxLeft2ID)
						{
							num = (short)470745096;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_179;
					}
					case 15:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts.ComboBoxLefte2Index == currentIndex)
						{
							num = (short)10747913;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_179;
					}
					case 17:
						goto IL_389;
					case 18:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxRight1Index = originIndex;
						num = (short)1073938448;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (portID != illustrationFixtureThruPorts.ComboBoxRight1ID)
						{
							num = (short)1336082445;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C6;
					}
					case 20:
						num = (short)1318912025;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1154351116;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts.ComboBoxRight1Index == currentIndex)
						{
							num = (short)843186194;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C6;
					}
					case 23:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxLefte1Index = originIndex;
						goto IL_91;
					}
					case 24:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						illustrationFixtureThruPorts.ComboBoxRight2Index = originIndex;
						num = (short)509345802;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts.ComboBoxLefte1Index == currentIndex)
						{
							num = (short)1424162839;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_144;
					}
					num = (short)583794702;
					num2 = (int)((IntPtr)num);
					continue;
					IL_91:
					num = (short)541523971;
					num2 = (int)((IntPtr)num);
					continue;
					IL_179:
					num = (short)792610931;
					short num3 = num;
					num = (short)222120051;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_91;
					default:
						num = (short)966918144;
						if (num == 0)
						{
						}
						num = (short)2056454163;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_C6:
					num = (short)1216544772;
					num2 = (int)((IntPtr)num);
					continue;
					IL_144:
					num = (short)97976321;
					num2 = (int)((IntPtr)num);
				}
				IL_389:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = (short)1599668225;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_3E7;
						case 1:
							if (disposable != null)
							{
								num = (short)1610743810;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3E7;
						case 2:
							disposable.Dispose();
							num = (short)488767488;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_3E7:;
			}
			num = (short)819724288;
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00132648 File Offset: 0x00130848
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x001326B8 File Offset: 0x001308B8
		private int[] DutLogicPortNums
		{
			[CompilerGenerated]
			get
			{
				short num = (short)216733273;
				short num2 = num;
				num = (short)1607865945;
				switch (num2 == num)
				{
				default:
					num = (short)2133458944;
					if (num == 0)
					{
					}
					num = (short)1361969152;
					num = (short)978190337;
					if (num == 0)
					{
					}
					return this.<DutLogicPortNums>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1913771393;
				short num2 = num;
				num = (short)1980880257;
				switch (num2 == num)
				{
				default:
					num = (short)1360330753;
					if (num == 0)
					{
					}
					num = (short)139132928;
					num = (short)652345344;
					if (num == 0)
					{
					}
					this.<DutLogicPortNums>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00132728 File Offset: 0x00130928
		private bool InitPorts()
		{
			short num = (short)541196292;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.Is_SE_Dataset)
					{
						num = (short)1163460611;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1309474821;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_104;
				case 2:
				{
					num = (short)856293377;
					if (num == 0)
					{
					}
					num = (short)364473202;
					short num3 = num;
					num = (short)408316786;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_3;
				}
				case 3:
					goto IL_135;
				case 4:
					goto IL_40;
				case 5:
					break;
				default:
					goto IL_40;
				}
				IL_16:
				num = (short)1837694976;
				if (this.Is_MixedMode_Dataset)
				{
					num = (short)1616052225;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_13C;
				IL_40:
				if (this._dataset == null)
				{
					num = (short)417333250;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)997916672;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			goto IL_10B;
			IL_104:
			return this.InitPorts_MixedMode_Dataset();
			IL_10B:
			num = (short)1967783936;
			if (num == 0)
			{
			}
			this.AddMessage("There is no data to be remapped.");
			this.buttonLoad.IsEnabled = false;
			return false;
			IL_135:
			return this.InitPorts_SE_Dataset();
			IL_13C:
			this.AddMessage("Invalid input dataset, please check input dataset, and try again.");
			this.buttonLoad.IsEnabled = false;
			return false;
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0013288C File Offset: 0x00130A8C
		private int[] Get_Default_SE_PortNum_Index()
		{
			short num = (short)1796669440;
			switch (num)
			{
			default:
			{
				num = (short)440991745;
				int num2 = (int)((IntPtr)num);
				int fixtureNumber;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)463732757;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_390;
					case 1:
						num = (short)1739522049;
						if (num == 0)
						{
						}
						break;
					case 2:
						num = (short)1155530764;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)235143185;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_366;
					case 4:
						goto IL_378;
					case 5:
						goto IL_37F;
					case 6:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)116981775;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)546504712;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)651755523;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)1486290962;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_390;
					case 9:
						num = (short)568262667;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1853095949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_390;
					case 11:
						if (this._fixtureName.IsOnLeftSide())
						{
							num = (short)253886469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)500957184;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)2010841097;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)826343434;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						num = (short)65732614;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (this._standardType.IsReflection())
						{
							num = (short)1746599956;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_390;
					case 15:
						goto IL_3A0;
					case 16:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)597229572;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BB;
					case 17:
						goto IL_3C6;
					case 18:
						goto IL_3D1;
					case 19:
						if (fixtureNumber > 0)
						{
							num = (short)2092892162;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1803288592;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						fixtureNumber = this._fixtureName.GetFixtureNumber();
						num = (short)109314067;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						goto IL_3F1;
					}
					num = (short)1421239540;
					short num3 = num;
					num = (short)773940468;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_3BB;
					default:
						num = (short)1654587392;
						if (num == 0)
						{
						}
						if (this._standardType.IsThru())
						{
							num = (short)942342151;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1254621198;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_366:
				return new int[]
				{
					0,
					1,
					2,
					3
				};
				IL_378:
				return new int[1];
				IL_37F:
				int num4 = (fixtureNumber - 1) * 2;
				return new int[]
				{
					num4
				};
				IL_390:
				num = (short)170393600;
				return new int[0];
				IL_3A0:
				int num5 = (fixtureNumber - 1) * 4;
				int num6 = num5 + 2;
				return new int[]
				{
					num5,
					num6
				};
				IL_3BB:
				return new int[]
				{
					0,
					1
				};
				IL_3C6:
				return new int[]
				{
					0,
					1
				};
				IL_3D1:
				int num7 = (fixtureNumber - 1) * 4 + 1;
				int num8 = num7 + 2;
				return new int[]
				{
					num7,
					num8
				};
				IL_3F1:
				int num9 = (fixtureNumber - 1) * 2 + 1;
				return new int[]
				{
					num9
				};
			}
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00132C9C File Offset: 0x00130E9C
		private bool InitPorts_SE_Dataset()
		{
			short num = (short)270467072;
			switch (num)
			{
			default:
			{
				num = (short)889913362;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int[] array;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 < array.Length)
						{
							num = (short)1519058978;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_290;
					}
					case 1:
					case 2:
					case 6:
					case 7:
					case 10:
					case 35:
					case 46:
					case 47:
					case 48:
					case 50:
						return true;
					case 3:
						goto IL_9A8;
					case 4:
					{
						int num4;
						if (num4 < array.Length)
						{
							num = (short)1346240554;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxStd2ndPort.SelectedItem = array[0];
						num = (short)1659043847;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						num = (short)1476984870;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						int num5;
						this.comboboxStd1stPort.SelectedItem = array[num5];
						num = (short)1091829762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.theAFR.IsSingleEnded)
						{
							num = (short)1511653396;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_798;
					case 11:
						if (this.Is_BAL_Reflect_Right)
						{
							num = (short)507052077;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 12:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1732313143;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_798;
					case 13:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)2016477184;
							num = (short)885260329;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_798;
					case 14:
						if (array.Length < 2)
						{
							num = (short)1691942944;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxStd1stPort.SelectedItem = array[0];
						this.comboboxStd2ndPort.SelectedItem = array[1];
						num = (short)887619590;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						if (array.Length < 2)
						{
							num = (short)1674575925;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num6 = this.Get_Default_SE_PortNum_Index()[0];
						int num7 = this.Get_Default_SE_PortNum_Index()[1];
						num = (short)1304821817;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (this.theAFR.IsDifferential)
						{
							num = (short)1600782353;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_478;
					case 17:
						num = (short)1439236097;
						if (num != 0)
						{
							goto IL_3A2;
						}
						goto IL_3A2;
					case 18:
						goto IL_5DC;
					case 19:
						if (this.Is_BAL_Thru)
						{
							num = (short)2027946020;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)46530618;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						num = (short)1325531148;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)6881294;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)1810104343;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_478;
					case 23:
						break;
					case 24:
					{
						int num3;
						this.comboboxStd1stPort.SelectedItem = array[num3];
						int num8;
						this.comboboxStd3rdPort.SelectedItem = array[num8];
						num = (short)586678322;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 25:
					{
						if (array.Length < 2)
						{
							num = (short)2110849054;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3 = this.Get_Default_SE_PortNum_Index()[0];
						int num8 = this.Get_Default_SE_PortNum_Index()[1];
						num = (short)408813568;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						if (array.Length < 1)
						{
							num = (short)815530011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = this.Get_Default_SE_PortNum_Index()[0];
						num = (short)1276182584;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						goto IL_9B3;
					case 28:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1859977247;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_478;
					case 29:
					{
						int num6;
						this.comboboxStd2ndPort.SelectedItem = array[num6];
						int num7;
						this.comboboxStd4thPort.SelectedItem = array[num7];
						num = (short)1439760432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						goto IL_9BE;
					case 31:
						num = (short)348454934;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						goto IL_9C9;
					case 33:
						num = (short)629866512;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						num = (short)1744830507;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						num = (short)1483604012;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
					{
						num = (short)1034132804;
						short num9 = num;
						num = (short)1254202692;
						switch ((num9 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3A2;
						}
						goto Block_11;
					}
					case 38:
					{
						if (array.Length < 1)
						{
							num = (short)1694302245;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num4 = this.Get_Default_SE_PortNum_Index()[0];
						num = (short)767033348;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 39:
					{
						int num7;
						if (num7 < array.Length)
						{
							num = (short)933953565;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87;
					}
					case 40:
						num = (short)1779892233;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
						goto IL_1C4;
					case 42:
					{
						int num4;
						this.comboboxStd2ndPort.SelectedItem = array[num4];
						num = (short)1843003427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
					{
						int num8;
						if (num8 < array.Length)
						{
							num = (short)1765998616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_290;
					}
					case 44:
						if (array.Length < 4)
						{
							num = (short)34078723;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxStd1stPort.SelectedItem = array[0];
						this.comboboxStd2ndPort.SelectedItem = array[1];
						this.comboboxStd3rdPort.SelectedItem = array[2];
						this.comboboxStd4thPort.SelectedItem = array[3];
						num = (short)1233453066;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						num = (short)405536783;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						if (!this.Is_SE_Reflect_Left)
						{
							num = (short)1524432936;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1C4;
					case 51:
						num = (short)1335885863;
						num2 = (int)((IntPtr)num);
						continue;
					case 52:
						if (this.Is_SE_Reflect_Right)
						{
							num = (short)1758068741;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2070216723;
						num2 = (int)((IntPtr)num);
						continue;
					case 53:
						goto IL_9F0;
					case 54:
						if (this.Is_SE_Thru)
						{
							num = (short)1014628373;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)749666353;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
						num = (short)1899298829;
						num2 = (int)((IntPtr)num);
						continue;
					case 56:
					{
						int num5;
						if (num5 < array.Length)
						{
							num = (short)2059337736;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.comboboxStd1stPort.SelectedItem = array[0];
						num = (short)798752814;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 57:
					{
						int num6;
						if (num6 < array.Length)
						{
							num = (short)111476787;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87;
					}
					case 58:
						if (!this.Is_BAL_Reflect_Left)
						{
							num = (short)1398669345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_5DC;
					}
					num = (short)1890254873;
					num2 = (int)((IntPtr)num);
					continue;
					IL_87:
					this.comboboxStd2ndPort.SelectedItem = array[0];
					this.comboboxStd4thPort.SelectedItem = array[1];
					num = (short)648085551;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C4:
					num = (short)1801977882;
					num2 = (int)((IntPtr)num);
					continue;
					IL_290:
					this.comboboxStd1stPort.SelectedItem = array[0];
					this.comboboxStd3rdPort.SelectedItem = array[1];
					num = (short)559349761;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A2:
					num = (short)725483548;
					num2 = (int)((IntPtr)num);
					continue;
					IL_478:
					num = (short)1324875787;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5DC:
					array = this._dataset.y().a(false).Select(delegate(ct ct_0)
					{
						short num10 = (short)1108492899;
						short num11 = num10;
						num10 = (short)1777615459;
						switch (num11 == num10)
						{
						default:
							num10 = (short)151191552;
							break;
						case true:
							break;
						}
						num10 = (short)2086928384;
						if (num10 == 0)
						{
						}
						num10 = (short)1096941569;
						if (num10 == 0)
						{
						}
						return ct_0.g();
					}).OrderBy(delegate(int int_0)
					{
						short num10 = (short)1813970945;
						if (num10 == 0)
						{
						}
						num10 = (short)1589051392;
						num10 = (short)1309285800;
						short num11 = num10;
						num10 = (short)668736936;
						switch (num11 == num10)
						{
						default:
							num10 = (short)1406861312;
							if (num10 == 0)
							{
							}
							return int_0;
						}
					}).ToArray<int>();
					this.comboboxStd1stPort.ItemsSource = array;
					this.comboboxStd2ndPort.ItemsSource = array;
					this.comboboxStd3rdPort.ItemsSource = array;
					this.comboboxStd4thPort.ItemsSource = array;
					this.DutLogicPortNums = array;
					num = (short)24444982;
					num2 = (int)((IntPtr)num);
					continue;
					IL_798:
					num = (short)1699479604;
					num2 = (int)((IntPtr)num);
				}
				Block_11:
				goto IL_9D4;
				IL_9A8:
				throw new Exception("Less than 4 parameters in selected data set, please select another data set.");
				IL_9B3:
				throw new Exception("No parameter found in selected data set, please select another data set.");
				IL_9BE:
				throw new Exception("Less than 2 parameters in selected data set, please select another data set.");
				IL_9C9:
				throw new Exception("Less than 2 parameters in selected data set, please select another data set.");
				IL_9D4:
				num = (short)1643446272;
				if (num == 0)
				{
				}
				throw new Exception("No parameter found in selected data set, please select another data set.");
				IL_9F0:
				throw new Exception("Less than 2 parameters in selected data set, please select another data set.");
			}
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x001336A8 File Offset: 0x001318A8
		private bool InitPorts_MixedMode_Dataset()
		{
			short num = (short)293797889;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				int[] array;
				switch (num2)
				{
				case 0:
					num = (short)1313210369;
					if (num == 0)
					{
					}
					num = (short)1133248517;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_2BF;
				case 2:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)483131401;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 3:
					if (array.Length > 1)
					{
						num = (short)1243676680;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.comboboxStd2ndPort.SelectedItem = array[0];
					num = (short)1176633350;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				case 6:
				case 11:
				case 14:
					return true;
				case 5:
					if (array.Length < 2)
					{
						num = (short)1001586709;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.comboboxStd1stPort.SelectedItem = array[0];
					this.comboboxStd2ndPort.SelectedItem = array[1];
					num = (short)1621557262;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (!this.Is_BAL_Reflect_Left)
					{
						num = (short)1162346506;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_81;
				case 8:
					this.comboboxStd2ndPort.SelectedItem = array[1];
					num = (short)801570820;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					num = (short)1363410966;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)2098135042;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					num = (short)1574567956;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
				{
					num = (short)1782802068;
					short num3 = num;
					num = (short)1343514260;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C0;
					}
					goto Block_5;
				}
				case 15:
					if (array.Length < 1)
					{
						num = (short)482869265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.comboboxStd1stPort.SelectedItem = array[0];
					num = (short)1834942464;
					num = (short)1696464907;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					if (this.Is_BAL_Thru)
					{
						goto IL_C0;
					}
					num = (short)1002307591;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					goto IL_3F6;
				case 18:
					if (this.Is_BAL_Reflect_Right)
					{
						num = (short)631504908;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				case 19:
					goto IL_81;
				case 20:
					if (array.Length < 1)
					{
						num = (short)373948429;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2026635267;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					goto IL_401;
				case 22:
					if (this.theAFR.GatingOnDutMeasurement)
					{
						num = (short)1251082259;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_2BF;
				}
				num = (short)1459683346;
				num2 = (int)((IntPtr)num);
				continue;
				IL_81:
				num = (short)1461190671;
				num2 = (int)((IntPtr)num);
				continue;
				IL_C0:
				num = (short)1838743552;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2BF:
				array = this._dataset.y().a(false, true).Select(delegate(cu cu_0)
				{
					short num4 = (short)718536705;
					if (num4 == 0)
					{
					}
					num4 = (short)1281687552;
					num4 = (short)1551445539;
					short num5 = num4;
					num4 = (short)825503267;
					switch (num5 == num4)
					{
					default:
						num4 = (short)1828847616;
						if (num4 == 0)
						{
						}
						return cu_0.o();
					}
				}).OrderBy(delegate(int int_0)
				{
					short num4 = (short)1979379570;
					short num5 = num4;
					num4 = (short)374271858;
					switch (num5 == num4)
					{
					default:
						num4 = (short)782958592;
						break;
					case true:
						break;
					}
					num4 = (short)1696727041;
					if (num4 == 0)
					{
					}
					num4 = (short)1698103296;
					if (num4 == 0)
					{
					}
					return int_0;
				}).ToArray<int>();
				this.comboboxStd1stPort.ItemsSource = array;
				this.comboboxStd2ndPort.ItemsSource = array;
				this.DutLogicPortNums = array;
				num = (short)1854275600;
				num2 = (int)((IntPtr)num);
			}
			Block_5:
			num = (short)1004339200;
			if (num == 0)
			{
			}
			throw new Exception("No parameter found in selected data set, please select another data set.");
			IL_3F6:
			throw new Exception("No parameter found in selected data set, please select another data set.");
			IL_401:
			throw new Exception("Less than 2 parameters in selected data set, please select another data set.");
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00133AC4 File Offset: 0x00131CC4
		private bool AdequateToFacilitateAGoodAFRMeasurements()
		{
			short num = (short)1284767744;
			num = (short)218149203;
			short num2 = num;
			num = (short)2131079507;
			switch (num2 == num)
			{
			default:
				num = (short)1921056768;
				if (num == 0)
				{
				}
				num = (short)654442497;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00133B30 File Offset: 0x00131D30
		private int GetMappedStdPort(int dutPhysicalPortNum)
		{
			short num = (short)2015363072;
			num = (short)1083179008;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num = (short)898301954;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_F2;
				}
				switch (dutPhysicalPortNum)
				{
				case 1:
					goto IL_6C;
				case 2:
					goto IL_D0;
				case 3:
					goto IL_E1;
				case 4:
					goto IL_FD;
				default:
					num = (short)181993473;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_6C:
			num = (short)770968235;
			short num3 = num;
			num = (short)1540819627;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E1:
				return (int)this.comboboxStd3rdPort.SelectedValue;
			default:
				num = (short)1545404417;
				if (num == 0)
				{
				}
				num = (short)478806016;
				if (num == 0)
				{
				}
				return (int)this.comboboxStd1stPort.SelectedValue;
			}
			IL_D0:
			return (int)this.comboboxStd2ndPort.SelectedValue;
			IL_F2:
			throw new ArgumentException("DUT port number can only be 1, 2, 3 or 4.");
			IL_FD:
			return (int)this.comboboxStd4thPort.SelectedValue;
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00133C4C File Offset: 0x00131E4C
		// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00133CBC File Offset: 0x00131EBC
		public bool MapSingleEndedPorts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)456327168;
				num = (short)1789833718;
				short num2 = num;
				num = (short)129610230;
				switch (num2 == num)
				{
				default:
					num = (short)1609170945;
					if (num == 0)
					{
					}
					num = (short)229113856;
					if (num == 0)
					{
					}
					return this.<MapSingleEndedPorts>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)2015428608;
				num = (short)28841411;
				short num2 = num;
				num = (short)175445443;
				switch (num2 == num)
				{
				default:
					num = (short)1157562369;
					if (num == 0)
					{
					}
					num = (short)2012676096;
					if (num == 0)
					{
					}
					this.<MapSingleEndedPorts>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00133D2C File Offset: 0x00131F2C
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00133D9C File Offset: 0x00131F9C
		public bool MapMixedModePorts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1652621312;
				num = (short)1719588777;
				short num2 = num;
				num = (short)1216993193;
				switch (num2 == num)
				{
				default:
					num = (short)687079424;
					if (num == 0)
					{
					}
					num = (short)1126170625;
					if (num == 0)
					{
					}
					return this.<MapMixedModePorts>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)1131413504;
				num = (short)1407564542;
				short num2 = num;
				num = (short)1840102142;
				switch (num2 == num)
				{
				default:
					num = (short)2136342529;
					if (num == 0)
					{
					}
					num = (short)1352990720;
					if (num == 0)
					{
					}
					this.<MapMixedModePorts>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00133E0C File Offset: 0x0013200C
		// (set) Token: 0x060011A8 RID: 4520 RVA: 0x00133E7C File Offset: 0x0013207C
		public DutPortsMapping FromPortsMap
		{
			[CompilerGenerated]
			get
			{
				short num = (short)233373696;
				num = (short)1605234177;
				short num2 = num;
				num = (short)1546317313;
				switch (num2 == num)
				{
				default:
					num = (short)1153695745;
					if (num == 0)
					{
					}
					num = (short)429981696;
					if (num == 0)
					{
					}
					return this.<FromPortsMap>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)1208680448;
				num = (short)1653997569;
				if (num == 0)
				{
				}
				num = (short)2092401892;
				short num2 = num;
				num = (short)646939876;
				switch (num2 == num)
				{
				default:
					num = (short)1159528448;
					if (num == 0)
					{
					}
					this.<FromPortsMap>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00133EEC File Offset: 0x001320EC
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x00133F5C File Offset: 0x0013215C
		public DutPortsMapping ToPortsMap
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1798373376;
				num = (short)387048431;
				short num2 = num;
				num = (short)2056512495;
				switch (num2 == num)
				{
				default:
					num = (short)758513664;
					if (num == 0)
					{
					}
					num = (short)1249574913;
					if (num == 0)
					{
					}
					return this.<ToPortsMap>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)1725104128;
				num = (short)880481209;
				short num2 = num;
				num = (short)1419973561;
				switch (num2 == num)
				{
				default:
					num = (short)2113273857;
					if (num == 0)
					{
					}
					num = (short)756547584;
					if (num == 0)
					{
					}
					this.<ToPortsMap>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x00133FCC File Offset: 0x001321CC
		private void SetupRemap_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					base.Cursor = Cursors.Wait;
					num = (short)1518731269;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.Remap_SE_Multiport();
							num = (short)581500937;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						case 8:
						case 9:
							num = (short)1850212354;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_139;
						case 3:
							if (this.theAFR.IsSingleEnded)
							{
								num = (short)1830682624;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.Remap_Diff_Multiport();
							num = (short)1170145288;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)1858207751;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (this._standardType == StandardTypes.StdFixturedDut)
							{
								num = (short)861798404;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3F;
						case 6:
							num = (short)1044709379;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)859176966;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3F;
						}
						break;
						IL_3F:
						this.SetupRemapInternal();
						num = (short)226099201;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_139:;
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
				return;
			}
			finally
			{
				base.Cursor = Cursors.Arrow;
				this.ShowMessage();
			}
			num = (short)2020069098;
			short num3 = num;
			num = (short)1958203114;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)431357952;
				break;
			}
			num = (short)1364525056;
			if (num == 0)
			{
			}
			num = (short)1428422657;
			if (num == 0)
			{
			}
			base.DialogResult = new bool?(true);
			base.Close();
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x001341E0 File Offset: 0x001323E0
		public void SetupRemap()
		{
			short num;
			try
			{
				for (;;)
				{
					base.Cursor = Cursors.Wait;
					num = (short)2045378565;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 3:
						case 6:
							num = (short)806420482;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.theAFR.IsMultiFixturesCharacterization)
							{
								num = (short)284688391;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						case 2:
							goto IL_17B;
						case 4:
							goto IL_A3;
						case 5:
							if (this._standardType == StandardTypes.StdFixturedDut)
							{
								num = (short)1217921028;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F8;
						case 7:
							num = (short)1298333704;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							num = (short)1786370855;
							short num3 = num;
							num = (short)1231215399;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_A3;
							default:
								num = (short)2101608448;
								if (num == 0)
								{
								}
								if (this.theAFR.IsSingleEnded)
								{
									num = (short)1268383753;
									num2 = (int)((IntPtr)num);
									continue;
								}
								this.Remap_Diff_Multiport();
								num = (short)1794572291;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 9:
							this.Remap_SE_Multiport();
							num = (short)539951104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_A3:
						num = (short)1182203905;
						num2 = (int)((IntPtr)num);
						continue;
						IL_F8:
						this.SetupRemapInternal();
						num = (short)1756495878;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_17B:;
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
			}
			num = (short)1999634432;
			num = (short)1532231681;
			if (num == 0)
			{
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x001343B8 File Offset: 0x001325B8
		protected void SetupRemapInternal()
		{
			short num;
			try
			{
				num = (short)2051473421;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 5:
					case 14:
					case 16:
					case 19:
					case 22:
					case 23:
					case 24:
					case 26:
					case 47:
						num = (short)1657864219;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)242155553;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A9;
					case 2:
						num = (short)562888713;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)215285789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A9;
					case 4:
						if (this._standardType != StandardTypes.Std2xThru)
						{
							num = (short)1992556578;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_344;
					case 6:
						num = (short)1125122049;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this._standardType == StandardTypes.StdFixturedDut)
						{
							num = (short)962396188;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.Remap_SE_2P();
						num = (short)493748246;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)866844711;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						if (this._standardType != StandardTypes.Std2xThru)
						{
							num = (short)2113011720;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 10:
						if (this._fixtureName.IsOnRightSide())
						{
							num = (short)1708326929;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 11:
						num = (short)289734691;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (!this._fixtureName.IsOnLeftSide())
						{
							num = (short)1293746214;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D0;
					case 13:
						goto IL_3F3;
					case 15:
						num = (short)1644167205;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						goto IL_29E;
					case 18:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1629421610;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 20:
						if (this._standardType == StandardTypes.StdShort)
						{
							num = (short)446693419;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1138032686;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (this._standardType != StandardTypes.StdOpen)
						{
							num = (short)2058616864;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CE;
					case 25:
						goto IL_344;
					case 27:
						goto IL_657;
					case 28:
						num = (short)484376594;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						goto IL_2D0;
					case 30:
						num = (short)693436447;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
						goto IL_27B;
					case 32:
						num = (short)147456020;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						num = (short)695599116;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						num = (short)1510015020;
						num2 = (int)((IntPtr)num);
						continue;
					case 35:
						if (this._standardType == StandardTypes.StdShort)
						{
							num = (short)194248744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1678442503;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
						if (this.theAFR.GatingOnDutMeasurement)
						{
							num = (short)986447902;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E8;
					case 37:
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)1771175942;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A9;
					case 38:
						num = (short)1334902787;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						if (this._standardType == StandardTypes.Std2nd2xThru)
						{
							num = (short)1824260141;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1980104745;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
						goto IL_11F;
					case 41:
						if (this._standardType != StandardTypes.StdOpen)
						{
							num = (short)1612120075;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11F;
					case 42:
						num = (short)1730609188;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						goto IL_CE;
					case 44:
						if (this._standardType == StandardTypes.Std2nd2xThru)
						{
							num = (short)2075394073;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1309933589;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
						break;
					case 46:
						if (this._standardType == StandardTypes.StdFixturedDut)
						{
							num = (short)319881231;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.Remap_BAL_2P();
						num = (short)968884224;
						num2 = (int)((IntPtr)num);
						continue;
					case 48:
						num = (short)1108082698;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_3F3;
					}
					this.Remap_SE_2P();
					num = (short)913440815;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CE:
					this.Remap_BAL_1P();
					num = (short)123404311;
					num2 = (int)((IntPtr)num);
					continue;
					IL_11F:
					this.SetupRemap_SE_1P();
					num = (short)255524888;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A9:
					this.Remap_BAL_2P();
					num = (short)1247674387;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1E8:
					this.Remap_SE_2P();
					num = (short)1259798544;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27B:
					if (!this._fixtureName.IsOnLeftSide())
					{
						num = (short)998113328;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_29E;
					IL_2D0:
					this.Remap_BAL_1P();
					num = (short)1436599107;
					short num3 = num;
					num = (short)2059715395;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_27B;
					default:
						num = (short)87687168;
						if (num == 0)
						{
						}
						num = (short)116981765;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_29E:
					this.SetupRemap_SE_1P();
					num = (short)1990590478;
					num2 = (int)((IntPtr)num);
					continue;
					IL_344:
					this.Remap_BAL_2P();
					num = (short)1144455194;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3F3:
					if (this.theAFR.IsSingleEnded)
					{
						num = (short)735248386;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1123221508;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_657:;
			}
			catch (Exception ex)
			{
				this.ClearMessage();
				this.AddMessage(ex.Message);
			}
			num = (short)1743978496;
			num = (short)295501825;
			if (num == 0)
			{
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00134A6C File Offset: 0x00132C6C
		private void SetupRemap_SE_1P()
		{
			short num = (short)26083334;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.DutLogicPortNums.Length != 1)
					{
						return;
					}
					num = (short)1877865224;
					short num3 = num;
					num = (short)913306376;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_205;
					default:
						num = (short)1351417856;
						if (num == 0)
						{
						}
						num = (short)1094647812;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
				case 9:
				{
					this.FromPortsMap = new DutPortsMapping(1);
					int num4;
					this.FromPortsMap.b(1, num4);
					this.ToPortsMap = new DutPortsMapping(1);
					this.ToPortsMap.b(1, 1);
					this.MapSingleEndedPorts = true;
					num = (short)37289984;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				{
					if (this._fixtureName.IsOnLeftSide())
					{
						num = (short)936968200;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num4 = this.GetMappedStdPort(2);
					num = (short)1087504384;
					num = (short)1937440769;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					this.NeedShowWindow = false;
					num = (short)1413021703;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)1061224458;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_205;
				case 7:
					return;
				case 8:
				{
					int num4 = this.GetMappedStdPort(1);
					num = (short)1325662209;
					if (num == 0)
					{
					}
					num = (short)1727397897;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 10:
				{
					int num4;
					if (this.DutLogicPortNums[0] == num4)
					{
						num = (short)814678019;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				}
				if (!this._dataset.e())
				{
					num = (short)1238106117;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					int num4 = -1;
					num = (short)939393026;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_205:
			throw new Exception("No single ended parameters found in the data set.");
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00134C8C File Offset: 0x00132E8C
		private void Remap_SE_2P()
		{
			short num = (short)76378048;
			short num2 = num;
			num = (short)1527279552;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_103:
				num = (short)811466752;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)1335689216;
				if (num == 0)
				{
				}
				num = (short)1182990337;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = (short)795475973;
					num3 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_E5;
				case 2:
					goto IL_116;
				case 3:
					num = (short)1824325632;
					if (!this._dataset.e())
					{
						num = (short)505413634;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_12C;
				case 4:
					goto IL_121;
				case 5:
					if (!this._standardType.IsThru())
					{
						num = (short)412614660;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)820838403;
					num3 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			goto IL_F6;
			IL_E5:
			num = (short)1112276993;
			if (num == 0)
			{
			}
			IL_F6:
			if (this.theAFR.IsSingleEnded)
			{
				goto IL_103;
			}
			goto IL_121;
			IL_116:
			throw new Exception("No single ended parameters found in the data set.");
			IL_121:
			throw new Exception("Cannot remap single-ended 2 ports data, because the fixture standard topology does not match.");
			IL_12C:
			int mappedStdPort = this.GetMappedStdPort(1);
			int mappedStdPort2 = this.GetMappedStdPort(2);
			this.FromPortsMap = new DutPortsMapping(2);
			this.FromPortsMap.b(1, mappedStdPort);
			this.FromPortsMap.b(2, mappedStdPort2);
			this.ToPortsMap = new DutPortsMapping(2);
			this.ToPortsMap.b(1, 1);
			this.ToPortsMap.b(2, 2);
			this.MapSingleEndedPorts = true;
			this.NeedShowWindow = true;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00134E30 File Offset: 0x00133030
		private void Remap_BAL_1P()
		{
			short num = (short)1379324099;
			short num2 = num;
			num = (short)225366211;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)497942528;
				num = (short)2024013824;
				if (num == 0)
				{
				}
				if (!this._dataset.e())
				{
					this.Remap_BAL_1P_ConsistOf_MixMode_Data();
					return;
				}
				break;
			}
			num = (short)124583937;
			if (num == 0)
			{
			}
			this.Remap_BAL_1P_ConsistOf_SE_Data();
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00134EB4 File Offset: 0x001330B4
		private void Remap_BAL_1P_ConsistOf_SE_Data()
		{
			short num = (short)1580072960;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_25C;
				case 1:
				case 6:
				{
					this.FromPortsMap = new DutPortsMapping(2);
					int num3;
					this.FromPortsMap.b(1, num3);
					int num4;
					this.FromPortsMap.b(2, num4);
					this.ToPortsMap = new DutPortsMapping(2);
					this.ToPortsMap.b(1, 1);
					this.ToPortsMap.b(2, 2);
					this.MapSingleEndedPorts = true;
					num = (short)1259339792;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
					num = (short)1534197769;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					int num4;
					if (this.DutLogicPortNums.Contains(num4))
					{
						num = (short)545849349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 4:
					goto IL_2D9;
				case 5:
					this.NeedShowWindow = false;
					num = (short)1887961092;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
				{
					int num3;
					if (this.DutLogicPortNums.Contains(num3))
					{
						num = (short)1621491726;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 8:
				{
					if (this._dataset.i() < 2)
					{
						num = (short)1839529994;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3 = 1;
					int num4 = 2;
					num = (short)951779341;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 9:
				{
					int num3;
					int num4;
					if (num3 == num4)
					{
						return;
					}
					num = (short)1304419708;
					short num5 = num;
					num = (short)915791228;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1271398400;
						if (num == 0)
						{
						}
						num = (short)1901592587;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 10:
					goto IL_2EC;
				case 11:
					num = (short)1279590407;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					goto IL_2F7;
				case 13:
				{
					if (this._fixtureName.IsOnLeftSide())
					{
						num = (short)2007498767;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3 = this.GetMappedStdPort(2);
					int num4 = this.GetMappedStdPort(4);
					break;
				}
				case 14:
					num = (short)1111097347;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
				{
					num = (short)1660616704;
					int num3 = this.GetMappedStdPort(1);
					int num4 = this.GetMappedStdPort(3);
					num = (short)1907294214;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 16:
					if (this.DutLogicPortNums.Length == 2)
					{
						num = (short)32636930;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				default:
					goto IL_25C;
				}
				num = (short)300023809;
				num2 = (int)((IntPtr)num);
				continue;
				IL_25C:
				if (!this._dataset.e())
				{
					num = (short)1627062284;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)489095176;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_2D9:
			num = (short)1186660353;
			if (num != 0)
			{
				return;
			}
			return;
			IL_2EC:
			throw new Exception("At least need 2 single-ended ports to map 1 differential port.");
			IL_2F7:
			throw new Exception("No single ended parameters found in the data set.");
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x001351C4 File Offset: 0x001333C4
		private void Remap_BAL_1P_ConsistOf_MixMode_Data()
		{
			short num = (short)603193354;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.NeedShowWindow = false;
					goto IL_20F;
				case 1:
				{
					int num3 = this.GetMappedStdPort(1);
					num = (short)934936582;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 2:
				case 6:
				{
					this.FromPortsMap = new DutPortsMapping(2);
					int num3;
					this.FromPortsMap.a(1, 2, num3);
					this.ToPortsMap = new DutPortsMapping(2);
					this.ToPortsMap.a(1, 2, 1);
					this.MapMixedModePorts = true;
					num = (short)2109079561;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
				{
					num = (short)305594369;
					if (num == 0)
					{
					}
					num = (short)1010600568;
					short num4 = num;
					num = (short)1503103608;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_20F;
					default:
						num = (short)1176043520;
						if (num == 0)
						{
						}
						num = (short)670629896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					return;
				case 5:
					if (!this._standardType.IsReflection())
					{
						num = (short)551092236;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)489881613;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)641662981;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
				{
					int num3;
					if (this.DutLogicPortNums[0] == num3)
					{
						num = (short)1519255552;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				}
				case 9:
					num = (short)1922760704;
					if (this.DutLogicPortNums.Length == 1)
					{
						num = (short)1967521795;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 11:
				{
					if (this._fixtureName.IsOnLeftSide())
					{
						num = (short)1337196545;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3 = this.GetMappedStdPort(2);
					num = (short)1067319298;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 12:
					goto IL_28D;
				case 13:
				{
					if (!this._dataset.c())
					{
						num = (short)1618673678;
						num2 = (int)((IntPtr)num);
						continue;
					}
					int num3 = -1;
					num = (short)1410596875;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					goto IL_298;
				}
				if (this.theAFR.IsDifferential)
				{
					num = (short)1862008839;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_20F:
				num = (short)903741444;
				num2 = (int)((IntPtr)num);
			}
			IL_28D:
			throw new Exception("Cannot remap differential 1 port data, because the fixture standard topology does not match.");
			IL_298:
			throw new Exception("No mixed mode parameters found in the data set.");
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00135474 File Offset: 0x00133674
		private void Remap_BAL_2P()
		{
			short num = (short)1706982742;
			short num2 = num;
			num = (short)1706327382;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_FE:
				num = (short)847118336;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)345374720;
				if (num == 0)
				{
				}
				num = (short)590872577;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = (short)1827667973;
					num3 = (int)((IntPtr)num);
					break;
				default:
					goto IL_F1;
				case 2:
					goto IL_111;
				case 3:
					num = (short)1376780289;
					if (num == 0)
					{
					}
					num = (short)1678704640;
					if (!this._dataset.e())
					{
						goto IL_123;
					}
					num = (short)1074790402;
					num3 = (int)((IntPtr)num);
					break;
				case 4:
					goto IL_118;
				case 5:
					if (this._standardType.IsReflection())
					{
						num = (short)922615812;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)505937923;
						num3 = (int)((IntPtr)num);
					}
					break;
				}
			}
			IL_F1:
			if (this.theAFR.IsDifferential)
			{
				goto IL_FE;
			}
			goto IL_118;
			IL_111:
			this.Remap_BAL_2P_ConsistOf_SE_Data();
			return;
			IL_118:
			throw new Exception("Cannot remap single-ended 2 ports data, because the fixture standard topology does not match.");
			IL_123:
			this.Remap_BAL_2P_ConsistOf_MixMode_Data();
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x001355AC File Offset: 0x001337AC
		private void Remap_BAL_2P_ConsistOf_SE_Data()
		{
			short num = (short)502988800;
			num = (short)71892992;
			switch (num)
			{
			default:
			{
				num = (short)652279808;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_F1;
					case 2:
						if (this._dataset.i() < 4)
						{
							num = (short)735117315;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_118;
					case 3:
					{
						num = (short)814051760;
						short num3 = num;
						num = (short)724529584;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_72;
						}
						goto Block_1;
					}
					}
					IL_72:
					num = (short)793378817;
					if (num == 0)
					{
					}
					if (!this._dataset.e())
					{
						num = (short)1324744705;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1006895106;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_1:
				goto IL_FC;
				IL_F1:
				throw new Exception("No single ended parameters found in the data set.");
				IL_FC:
				num = (short)387842048;
				if (num == 0)
				{
				}
				throw new Exception("At least need 4 single-ended ports to map 2 differential ports.");
				IL_118:
				int mappedStdPort = this.GetMappedStdPort(1);
				int mappedStdPort2 = this.GetMappedStdPort(2);
				int mappedStdPort3 = this.GetMappedStdPort(3);
				int mappedStdPort4 = this.GetMappedStdPort(4);
				this.FromPortsMap = new DutPortsMapping(4);
				this.FromPortsMap.b(1, mappedStdPort);
				this.FromPortsMap.b(2, mappedStdPort2);
				this.FromPortsMap.b(3, mappedStdPort3);
				this.FromPortsMap.b(4, mappedStdPort4);
				this.ToPortsMap = new DutPortsMapping(4);
				this.ToPortsMap.b(1, 1);
				this.ToPortsMap.b(2, 2);
				this.ToPortsMap.b(3, 3);
				this.ToPortsMap.b(4, 4);
				this.MapSingleEndedPorts = true;
				this.NeedShowWindow = true;
				return;
			}
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00135780 File Offset: 0x00133980
		private void Remap_BAL_2P_ConsistOf_MixMode_Data()
		{
			short num = (short)1611464709;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)919209489;
					short num3 = num;
					num = (short)215680529;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_130;
					default:
						num = (short)2109472768;
						if (num == 0)
						{
						}
						if (!this._standardType.IsThru())
						{
							num = (short)340918273;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)719519748;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					goto IL_130;
				case 2:
					num = (short)2089615360;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_125;
				case 4:
					num = (short)2082275329;
					if (num == 0)
					{
					}
					num = (short)860880896;
					if (!this._dataset.c())
					{
						num = (short)1768620035;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_13B;
				}
				if (!this.theAFR.IsDifferential)
				{
					goto IL_130;
				}
				num = (short)1747976194;
				num2 = (int)((IntPtr)num);
			}
			IL_125:
			throw new Exception("No mixed mode parameters found in the data set.");
			IL_130:
			throw new Exception("Cannot remap differential 2 ports data, because the fixture standard topology does not match.");
			IL_13B:
			int mappedStdPort = this.GetMappedStdPort(1);
			int mappedStdPort2 = this.GetMappedStdPort(2);
			this.FromPortsMap = new DutPortsMapping(4);
			this.FromPortsMap.a(1, 3, mappedStdPort);
			this.FromPortsMap.a(2, 4, mappedStdPort2);
			this.ToPortsMap = new DutPortsMapping(4);
			this.ToPortsMap.a(1, 3, 1);
			this.ToPortsMap.a(2, 4, 2);
			this.MapMixedModePorts = true;
			this.NeedShowWindow = true;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00135938 File Offset: 0x00133B38
		private void Remap_SE_Multiport()
		{
			short num = (short)1129447424;
			switch (num)
			{
			default:
			{
				num = (short)490668035;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IllustrationFixtureThruPorts illustrationFixtureThruPorts;
					int num6;
					int num9;
					switch (num2)
					{
					case 0:
						goto IL_26C;
					case 1:
					{
						int num3 = illustrationFixtureThruPorts.ComboBoxLefte1Index + 1;
						int num4 = illustrationFixtureThruPorts.ComboBoxRight1Index + 1;
						int num5 = 2 * num6 + 1;
						int num7 = 2 * num6 + 2;
						this.FromPortsMap.b(num5, num3);
						this.FromPortsMap.b(num7, num4);
						this.ToPortsMap.b(num5, num5);
						this.ToPortsMap.b(num7, num7);
						num = (short)955973638;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 5:
						num = (short)2041511945;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_1A0;
					case 4:
						return;
					case 6:
						goto IL_16E;
					case 7:
					{
						num = (short)1715534372;
						short num8 = num;
						num = (short)2061302308;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)818937856;
							if (num == 0)
							{
							}
							if (illustrationFixtureThruPorts != null)
							{
								num = (short)903151617;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16E;
						}
						break;
					}
					case 8:
					{
						if (!this.theAFR.IsSingleEnded)
						{
							num = (short)149553156;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
						num9 = numOfMeasurementPorts / 2;
						this.FromPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						this.ToPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						num6 = 0;
						num = (short)2117664773;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						break;
					case 10:
						num = (short)824770561;
						if (num == 0)
						{
						}
						num = (short)294256648;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_1A0;
					}
					if (num6 >= num9)
					{
						num = (short)2005991424;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)432013312;
					illustrationFixtureThruPorts = (this.NPortRemapStackPanel.Children[num6] as IllustrationFixtureThruPorts);
					num = (short)1653211143;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16E:
					num6++;
					num = (short)1676541954;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A0:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						return;
					}
					num = (short)1856438282;
					num2 = (int)((IntPtr)num);
				}
				IL_26C:
				this.MapSingleEndedPorts = true;
				this.NeedShowWindow = true;
				return;
			}
			}
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00135BC0 File Offset: 0x00133DC0
		private void Remap_Diff_Multiport_ConsistOf_MixMode_Data()
		{
			short num = (short)1614282752;
			switch (num)
			{
			default:
			{
				num = (short)299630595;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IllustrationFixtureThruPorts illustrationFixtureThruPorts;
					int num6;
					int num9;
					switch (num2)
					{
					case 0:
						goto IL_27F;
					case 1:
					{
						int num3 = illustrationFixtureThruPorts.ComboBoxLefte1Index + 1;
						int num4 = illustrationFixtureThruPorts.ComboBoxRight1Index + 1;
						int num5 = 2 * num6 + 1;
						int num7 = 2 * num6 + 2;
						this.FromPortsMap.a(num5, num5 + 2, num3);
						this.FromPortsMap.a(num7, num7 + 2, num4);
						this.ToPortsMap.a(num5, num5 + 2, num5);
						this.ToPortsMap.a(num7, num7 + 2, num7);
						num = (short)1751252998;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					case 5:
						num = (short)1203240969;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_1A0;
					case 4:
						return;
					case 6:
						goto IL_16E;
					case 7:
					{
						num = (short)192893842;
						short num8 = num;
						num = (short)381178770;
						switch ((num8 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)991494144;
							if (num == 0)
							{
							}
							if (illustrationFixtureThruPorts != null)
							{
								num = (short)1897791489;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_16E;
						}
						break;
					}
					case 8:
					{
						num = (short)1389428737;
						if (num == 0)
						{
						}
						if (!this.theAFR.IsDifferential)
						{
							num = (short)875429892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
						num9 = numOfMeasurementPorts / 4;
						this.FromPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						this.ToPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						num6 = 0;
						num = (short)922091525;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						break;
					case 10:
						num = (short)1189937160;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_1A0;
					}
					if (num6 >= num9)
					{
						num = (short)1597964288;
						num2 = (int)((IntPtr)num);
						continue;
					}
					illustrationFixtureThruPorts = (this.NPortRemapStackPanel.Children[num6] as IllustrationFixtureThruPorts);
					num = (short)1533214720;
					num = (short)2101739527;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16E:
					num6++;
					num = (short)78905346;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A0:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						return;
					}
					num = (short)980025354;
					num2 = (int)((IntPtr)num);
				}
				IL_27F:
				this.MapSingleEndedPorts = true;
				this.NeedShowWindow = true;
				return;
			}
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00135E5C File Offset: 0x0013405C
		private void Remap_Diff_Multiport_ConsistOf_SE_Data()
		{
			short num = (short)1667301376;
			switch (num)
			{
			default:
			{
				num = (short)1743585281;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					{
						if (this._dataset.i() < 8)
						{
							num = (short)1637482508;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int numOfMeasurementPorts = this.theAFR.NumOfMeasurementPorts;
						int num3 = numOfMeasurementPorts / 4;
						this.FromPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						this.ToPortsMap = new DutPortsMapping(numOfMeasurementPorts);
						num4 = 0;
						num = (short)1719336969;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_27B;
					case 2:
						goto IL_345;
					case 3:
					{
						num = (short)708571472;
						short num5 = num;
						num = (short)146534736;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_187;
						default:
							num = (short)1076625408;
							if (num == 0)
							{
							}
							if (!this.theAFR.IsDifferential)
							{
								num = (short)195100676;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)486801414;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						return;
					case 5:
					{
						int num3;
						if (num4 >= num3)
						{
							num = (short)935067650;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts = this.NPortRemapStackPanel.Children[num4] as IllustrationFixtureThruPorts;
						num = (short)88932366;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (!this._dataset.e())
						{
							goto IL_187;
						}
						num = (short)571604992;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)1118502915;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_354;
					case 9:
					case 11:
						num = (short)2042167301;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						int num6 = illustrationFixtureThruPorts.ComboBoxLefte1Index + 1;
						int num7 = illustrationFixtureThruPorts.ComboBoxRight1Index + 1;
						int num8 = illustrationFixtureThruPorts.ComboBoxLefte2Index + 1;
						int num9 = illustrationFixtureThruPorts.ComboBoxRight2Index + 1;
						int num10 = 4 * num4 + 1;
						int num11 = 4 * num4 + 2;
						int num12 = 4 * num4 + 3;
						int num13 = 4 * num4 + 4;
						this.FromPortsMap.b(num10, num6);
						this.FromPortsMap.b(num11, num7);
						this.FromPortsMap.b(num12, num8);
						this.FromPortsMap.b(num13, num9);
						this.ToPortsMap.b(num10, num10);
						this.ToPortsMap.b(num11, num11);
						this.ToPortsMap.b(num12, num12);
						this.ToPortsMap.b(num13, num13);
						num = (short)1355022349;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_368;
					case 13:
						break;
					case 14:
					{
						num = (short)1759444993;
						if (num == 0)
						{
						}
						IllustrationFixtureThruPorts illustrationFixtureThruPorts;
						if (illustrationFixtureThruPorts != null)
						{
							num = (short)63373322;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_27B;
					}
					num4++;
					num = (short)642777099;
					num2 = (int)((IntPtr)num);
					continue;
					IL_187:
					num = (short)566689800;
					num2 = (int)((IntPtr)num);
					continue;
					IL_27B:
					if (!this.theAFR.IsMultiFixturesCharacterization)
					{
						return;
					}
					num = (short)1044185095;
					num2 = (int)((IntPtr)num);
				}
				IL_345:
				this.MapSingleEndedPorts = true;
				this.NeedShowWindow = true;
				return;
				IL_354:
				num = (short)1048772608;
				throw new Exception("No single ended parameters found in the data set.");
				IL_368:
				throw new Exception("At least need 8 single-ended ports.");
			}
			}
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x001361DC File Offset: 0x001343DC
		private void Remap_Diff_Multiport()
		{
			short num = (short)184942597;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1131113916;
					short num3 = num;
					num = (short)1534487996;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_12F;
					default:
						num = (short)580124673;
						if (num == 0)
						{
						}
						num = (short)736624640;
						if (num == 0)
						{
						}
						if (!this.theAFR.IsMultiFixturesCharacterization)
						{
							num = (short)240844801;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)47185924;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					goto IL_12F;
				case 2:
					num = (short)1634795520;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_128;
				case 4:
					if (this._dataset.e())
					{
						num = (short)2083717120;
						num = (short)1454374915;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_13A;
				}
				if (!this.theAFR.IsDifferential)
				{
					goto IL_12F;
				}
				num = (short)363790338;
				num2 = (int)((IntPtr)num);
			}
			IL_128:
			this.Remap_Diff_Multiport_ConsistOf_SE_Data();
			return;
			IL_12F:
			throw new Exception("Cannot remap ports data, because the fixture standard topology does not match.");
			IL_13A:
			this.Remap_Diff_Multiport_ConsistOf_MixMode_Data();
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0013632C File Offset: 0x0013452C
		private void ClearMessage()
		{
			short num = (short)1097596929;
			if (num == 0)
			{
			}
			num = (short)806944768;
			num = (short)249151965;
			short num2 = num;
			num = (short)21414365;
			switch (num2 == num)
			{
			default:
				num = (short)1850736640;
				if (num == 0)
				{
				}
				this.outputMsg.Clear();
				return;
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x001363A0 File Offset: 0x001345A0
		private void AddMessage(string string_0)
		{
			short num = (short)1220005327;
			short num2 = num;
			num = (short)784321999;
			switch (num2 == num)
			{
			default:
				num = (short)681508864;
				break;
			case true:
				break;
			}
			num = (short)762970112;
			if (num == 0)
			{
			}
			num = (short)1417019393;
			if (num == 0)
			{
			}
			this.outputMsg.Add(string_0);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00136418 File Offset: 0x00134618
		private void ShowMessage()
		{
			short num = (short)416415746;
			int num2 = (int)((IntPtr)num);
			StringBuilder stringBuilder;
			for (;;)
			{
				num = (short)1741488129;
				if (num != 0)
				{
				}
				switch (num2)
				{
				case 0:
				case 4:
					num = (short)1340014598;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_195;
				default:
					if (this.outputMsg.Count == 0)
					{
						num = (short)1948712967;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.zoneError.Visibility = Visibility.Visible;
					break;
				case 3:
					goto IL_1AD;
				case 5:
				{
					if (this.outputMsg.Count == 1)
					{
						num = (short)1081081857;
						num2 = (int)((IntPtr)num);
						continue;
					}
					stringBuilder = new StringBuilder();
					int num3 = 0;
					num = (short)288882692;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 6:
				{
					int num3;
					if (num3 >= this.outputMsg.Count)
					{
						num = (short)620756995;
						num2 = (int)((IntPtr)num);
						continue;
					}
					string value = string.Format("{0}. {1}", num3 + 1, this.outputMsg[num3]).Trim();
					stringBuilder.AppendLine(value);
					num3++;
					num = (short)1304100864;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
				{
					num = (short)1853161472;
					num = (short)627314448;
					short num4 = num;
					num = (short)60755728;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16B;
					}
					goto Block_4;
				}
				}
				IL_16B:
				num = (short)350027781;
				num2 = (int)((IntPtr)num);
			}
			Block_4:
			goto IL_1BF;
			IL_195:
			this.textblockError.Text = this.outputMsg[0];
			return;
			IL_1AD:
			this.textblockError.Text = stringBuilder.ToString();
			return;
			IL_1BF:
			num = (short)1366032384;
			if (num == 0)
			{
			}
			this.textblockError.Text = string.Empty;
			this.zoneError.Visibility = Visibility.Collapsed;
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00136614 File Offset: 0x00134814
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x00136684 File Offset: 0x00134884
		private bool IgnoreComboboxEvents
		{
			[CompilerGenerated]
			get
			{
				short num = (short)122282023;
				short num2 = num;
				num = (short)1784209447;
				switch (num2 == num)
				{
				default:
					num = (short)1408303104;
					break;
				case true:
					break;
				}
				num = (short)906362881;
				if (num == 0)
				{
				}
				num = (short)453640192;
				if (num == 0)
				{
				}
				return this.<IgnoreComboboxEvents>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)711898963;
				short num2 = num;
				num = (short)1777710931;
				switch (num2 == num)
				{
				default:
					num = (short)1607204864;
					break;
				case true:
					break;
				}
				num = (short)2063794176;
				if (num == 0)
				{
				}
				num = (short)2055798785;
				if (num == 0)
				{
				}
				this.<IgnoreComboboxEvents>k__BackingField = value;
			}
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x001366F4 File Offset: 0x001348F4
		private void Combobox_Pna1stPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)1323696132;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_8A;
				case 2:
					return;
				case 3:
					if (this.IgnoreComboboxEvents)
					{
						num = (short)1515847682;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)745209857;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)2067791872;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)915013635;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_8A:
			num = (short)1977614336;
			try
			{
				for (;;)
				{
					this.IgnoreComboboxEvents = true;
					num = (short)1620705286;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1731264520;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.comboboxStd2ndPort.SelectedItem != null)
							{
								num = (short)1407451152;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_163;
						case 2:
						{
							int num3 = (int)e.RemovedItems[0];
							int num4 = (int)this.comboboxStd1stPort.SelectedItem;
							num = (short)2108162049;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							goto IL_C2;
						case 4:
							num = (short)1523777555;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							int num3;
							this.comboboxStd4thPort.SelectedItem = num3;
							num = (short)221184010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)2119172096;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CB;
						case 7:
							if (this.comboboxStd3rdPort.SelectedItem != null)
							{
								num = (short)1781923844;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C2;
						case 8:
						{
							num = (short)429702622;
							short num5 = num;
							num = (short)890617310;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1EE;
							default:
								num = (short)295043072;
								if (num == 0)
								{
								}
								if (e.AddedItems.Count > 0)
								{
									num = (short)690880514;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1CB;
							}
							break;
						}
						case 9:
							if (this.comboboxStd4thPort.SelectedItem != null)
							{
								goto IL_1EE;
							}
							goto IL_1CB;
						case 10:
							goto IL_1CB;
						case 11:
						{
							int num4;
							if ((int)this.comboboxStd4thPort.SelectedItem == num4)
							{
								num = (short)1107886085;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CB;
						}
						case 12:
						{
							int num4;
							if ((int)this.comboboxStd2ndPort.SelectedItem == num4)
							{
								num = (short)141361169;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_163;
						}
						case 13:
							goto IL_163;
						case 14:
							goto IL_3CB;
						case 15:
						{
							int num3;
							this.comboboxStd3rdPort.SelectedItem = num3;
							num = (short)488898563;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 16:
							num = (short)739049484;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
						{
							int num3;
							this.comboboxStd2ndPort.SelectedItem = num3;
							num = (short)744816653;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							num = (short)289275915;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							int num4;
							if ((int)this.comboboxStd3rdPort.SelectedItem == num4)
							{
								num = (short)605028367;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C2;
						}
						}
						break;
						IL_C2:
						num = (short)1843855361;
						if (num == 0)
						{
						}
						num = (short)834732041;
						num2 = (int)((IntPtr)num);
						continue;
						IL_163:
						num = (short)430702599;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1CB:
						num = (short)1554317326;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1EE:
						num = (short)992149522;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3CB:;
			}
			finally
			{
				this.IgnoreComboboxEvents = false;
			}
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00136AF4 File Offset: 0x00134CF4
		private void Combobox_Pna2ndPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)542244868;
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
					return;
				case 3:
					if (this.IgnoreComboboxEvents)
					{
						num = (short)1129250818;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)591200256;
					num = (short)681115649;
					if (num == 0)
					{
					}
					num = (short)360185857;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1263927296;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1093337091;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_A7:
			try
			{
				for (;;)
				{
					this.IgnoreComboboxEvents = true;
					num = (short)2004877318;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)842596360;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.comboboxStd1stPort.SelectedItem != null)
							{
								num = (short)759037968;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_167;
						case 2:
						{
							int num3 = (int)e.RemovedItems[0];
							int num4 = (int)this.comboboxStd2ndPort.SelectedItem;
							num = (short)742457345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							goto IL_D7;
						case 4:
							num = (short)2071658515;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							int num3;
							this.comboboxStd4thPort.SelectedItem = num3;
							num = (short)1374027786;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)1493434368;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CF;
						case 7:
							if (this.comboboxStd3rdPort.SelectedItem != null)
							{
								num = (short)1347158020;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D7;
						case 8:
						{
							num = (short)1014153858;
							short num5 = num;
							num = (short)1878311554;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1F2;
							default:
								num = (short)827064320;
								if (num == 0)
								{
								}
								if (e.AddedItems.Count > 0)
								{
									num = (short)65994754;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1CF;
							}
							break;
						}
						case 9:
							if (this.comboboxStd4thPort.SelectedItem != null)
							{
								goto IL_1F2;
							}
							goto IL_1CF;
						case 10:
							goto IL_1CF;
						case 11:
						{
							int num4;
							if ((int)this.comboboxStd4thPort.SelectedItem == num4)
							{
								num = (short)1927413765;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1CF;
						}
						case 12:
						{
							int num4;
							if ((int)this.comboboxStd1stPort.SelectedItem == num4)
							{
								num = (short)1828519953;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_167;
						}
						case 13:
							goto IL_167;
						case 14:
							goto IL_3CF;
						case 15:
						{
							int num3;
							this.comboboxStd3rdPort.SelectedItem = num3;
							num = (short)2052128771;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 16:
							num = (short)911147020;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
						{
							int num3;
							this.comboboxStd1stPort.SelectedItem = num3;
							num = (short)1478557709;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							num = (short)81461259;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							int num4;
							if ((int)this.comboboxStd3rdPort.SelectedItem == num4)
							{
								num = (short)2096103439;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D7;
						}
						}
						break;
						IL_D7:
						num = (short)129040393;
						num2 = (int)((IntPtr)num);
						continue;
						IL_167:
						num = (short)19726343;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1CF:
						num = (short)1274150926;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1F2:
						num = (short)1023082514;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3CF:;
			}
			finally
			{
				this.IgnoreComboboxEvents = false;
			}
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00136EF8 File Offset: 0x001350F8
		private void Combobox_Pna3rdPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)866516996;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_9E;
				case 2:
					goto IL_3D1;
				case 3:
					if (this.IgnoreComboboxEvents)
					{
						num = (short)1574567937;
						if (num == 0)
						{
						}
						num = (short)1748434946;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1612972033;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1108213760;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1216086019;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_9E:
			try
			{
				for (;;)
				{
					this.IgnoreComboboxEvents = true;
					num = (short)418906118;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1769144328;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.comboboxStd1stPort.SelectedItem != null)
							{
								num = (short)1544814608;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15E;
						case 2:
						{
							int num3 = (int)e.RemovedItems[0];
							int num4 = (int)this.comboboxStd3rdPort.SelectedItem;
							num = (short)759365633;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							goto IL_CE;
						case 4:
							num = (short)1196032019;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							int num3;
							this.comboboxStd4thPort.SelectedItem = num3;
							num = (short)1552613386;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)541655040;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C6;
						case 7:
							if (this.comboboxStd2ndPort.SelectedItem != null)
							{
								num = (short)1306198020;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_CE;
						case 8:
						{
							num = (short)1053303854;
							short num5 = num;
							num = (short)1724851246;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1E9;
							default:
								num = (short)255983616;
								if (num == 0)
								{
								}
								if (e.AddedItems.Count > 0)
								{
									num = (short)987561986;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1C6;
							}
							break;
						}
						case 9:
							if (this.comboboxStd4thPort.SelectedItem != null)
							{
								goto IL_1E9;
							}
							goto IL_1C6;
						case 10:
							goto IL_1C6;
						case 11:
						{
							int num4;
							if ((int)this.comboboxStd4thPort.SelectedItem == num4)
							{
								num = (short)2057371653;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1C6;
						}
						case 12:
						{
							int num4;
							if ((int)this.comboboxStd1stPort.SelectedItem == num4)
							{
								num = (short)6815761;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_15E;
						}
						case 13:
							goto IL_15E;
						case 14:
							goto IL_3C6;
						case 15:
						{
							int num3;
							this.comboboxStd2ndPort.SelectedItem = num3;
							num = (short)1498152963;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 16:
							num = (short)746979340;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
						{
							int num3;
							this.comboboxStd1stPort.SelectedItem = num3;
							num = (short)319750157;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							num = (short)1431437323;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							int num4;
							if ((int)this.comboboxStd2ndPort.SelectedItem == num4)
							{
								num = (short)904921103;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_CE;
						}
						}
						break;
						IL_CE:
						num = (short)1515782153;
						num2 = (int)((IntPtr)num);
						continue;
						IL_15E:
						num = (short)1438253063;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1C6:
						num = (short)1862991886;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1E9:
						num = (short)1022099474;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3C6:;
			}
			finally
			{
				this.IgnoreComboboxEvents = false;
			}
			return;
			IL_3D1:
			num = (short)805044224;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x001372FC File Offset: 0x001354FC
		private void Combobox_Pna4thPort_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)765460484;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_8A;
				case 2:
					return;
				case 3:
					if (this.IgnoreComboboxEvents)
					{
						num = (short)717357058;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)160825345;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)877985792;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1821900803;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_8A:
			num = (short)2046230528;
			try
			{
				for (;;)
				{
					this.IgnoreComboboxEvents = true;
					num = (short)1291386886;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1072234504;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.comboboxStd1stPort.SelectedItem != null)
							{
								num = (short)142606352;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_152;
						case 2:
						{
							int num3 = (int)e.RemovedItems[0];
							int num4 = (int)this.comboboxStd4thPort.SelectedItem;
							num = (short)1779040257;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							goto IL_C2;
						case 4:
							num = (short)1450573843;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
						{
							int num3;
							this.comboboxStd3rdPort.SelectedItem = num3;
							num = (short)1975255050;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							if (e.RemovedItems.Count > 0)
							{
								num = (short)1537867776;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1BA;
						case 7:
							if (this.comboboxStd2ndPort.SelectedItem != null)
							{
								num = (short)501678084;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C2;
						case 8:
						{
							num = (short)940004707;
							short num5 = num;
							num = (short)724129123;
							switch ((num5 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1DD;
							default:
								num = (short)1391263744;
								if (num == 0)
								{
								}
								if (e.AddedItems.Count > 0)
								{
									num = (short)370999298;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1BA;
							}
							break;
						}
						case 9:
							if (this.comboboxStd3rdPort.SelectedItem != null)
							{
								goto IL_1DD;
							}
							goto IL_1BA;
						case 10:
							goto IL_1BA;
						case 11:
						{
							int num4;
							if ((int)this.comboboxStd3rdPort.SelectedItem == num4)
							{
								num = (short)406388741;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1BA;
						}
						case 12:
						{
							int num4;
							if ((int)this.comboboxStd1stPort.SelectedItem == num4)
							{
								num = (short)1208287249;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_152;
						}
						case 13:
							goto IL_152;
						case 14:
							goto IL_3BA;
						case 15:
						{
							int num3;
							this.comboboxStd2ndPort.SelectedItem = num3;
							num = (short)1620508675;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 16:
							num = (short)584056844;
							num2 = (int)((IntPtr)num);
							continue;
						case 17:
						{
							int num3;
							this.comboboxStd1stPort.SelectedItem = num3;
							num = (short)725876749;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							num = (short)568459275;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							int num4;
							if ((int)this.comboboxStd2ndPort.SelectedItem == num4)
							{
								num = (short)882835471;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_C2;
						}
						}
						break;
						IL_C2:
						num = (short)831062025;
						num2 = (int)((IntPtr)num);
						continue;
						IL_152:
						num = (short)1315045383;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1BA:
						num = (short)383975438;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1DD:
						num = (short)1676541970;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_3BA:;
			}
			finally
			{
				num = (short)1271070721;
				if (num == 0)
				{
				}
				this.IgnoreComboboxEvents = false;
			}
		}

		// Token: 0x0400088D RID: 2189
		private readonly AutoFixtureRemoval theAFR;

		// Token: 0x0400088E RID: 2190
		private readonly FixtureNames _fixtureName;

		// Token: 0x0400088F RID: 2191
		private readonly StandardTypes _standardType;

		// Token: 0x04000890 RID: 2192
		private readonly FixtureStandard _standard;

		// Token: 0x04000891 RID: 2193
		private readonly SParameterDataSet _dataset;

		// Token: 0x04000892 RID: 2194
		private readonly UserControl _uctrlIllustration;

		// Token: 0x04000893 RID: 2195
		private bool _needShowWindow = true;

		// Token: 0x04000899 RID: 2201
		private readonly List<string> outputMsg = new List<string>();
	}
}
