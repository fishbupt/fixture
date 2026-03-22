using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E5 RID: 229
	public partial class UCtrlNPortsLoadMeasure : UserControl
	{
		// Token: 0x06000F13 RID: 3859 RVA: 0x0000285B File Offset: 0x00000A5B
		public UCtrlNPortsLoadMeasure(AutoFixtureRemoval autoFixtureRemoval_1, FixtureNames fixName, int int_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
			this.fixName = fixName;
			this.int_0 = int_1;
			this.InitializeComponent();
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000F1D34 File Offset: 0x000EFF34
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)634519552;
				num = (short)1322966355;
				short num2 = num;
				num = (short)612556115;
				switch (num2 == num)
				{
				default:
					num = (short)322764800;
					if (num == 0)
					{
					}
					num = (short)2009661441;
					if (num == 0)
					{
					}
					return this.fixName;
				}
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x000F1DA4 File Offset: 0x000EFFA4
		public int GroupNumber
		{
			get
			{
				short num = (short)659488768;
				num = (short)1419091656;
				short num2 = num;
				num = (short)633249480;
				switch (num2 == num)
				{
				default:
					num = (short)1684406273;
					if (num == 0)
					{
					}
					num = (short)45023232;
					if (num == 0)
					{
					}
					return this.int_0;
				}
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000F1E14 File Offset: 0x000F0014
		public void Update()
		{
			for (;;)
			{
				IL_00:
				short num = (short)1864302592;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_22B;
					case 1:
					case 12:
					{
						this.illustration2XThru_0.Update();
						bool flag = false;
						num = (short)1609367562;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						return;
					case 3:
					case 6:
						goto IL_323;
					case 4:
						this.dockPanel_0.Visibility = Visibility.Visible;
						this.illustrationFixtureBTB_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
						this.illustrationFixtureBTB_0.CorrectMatch = this.autoFixtureRemoval_0.CorrectMatch;
						this.illustrationFixtureBTB_0.CorrectLength = this.autoFixtureRemoval_0.CorrectLength;
						this.illustrationFixtureBTB_0.IsZeroThru = this.autoFixtureRemoval_0.IsUserSetZeroThruBetweenLeftRightFixtures;
						this.illustrationFixtureBTB_0.Update();
						num = (short)974848006;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						this.illustration2XThru_0.IsAAPrime = true;
						num = (short)808452108;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						bool flag;
						if (flag)
						{
							num = (short)2051145732;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1945239552;
						this.dockPanel_0.Visibility = Visibility.Collapsed;
						num = (short)1078263811;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						bool flag = this.autoFixtureRemoval_0.UseStdNPortsFixtureCollection[this.fixName].UseSecond2xThru;
						num = (short)455802891;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.autoFixtureRemoval_0.IsOnlyOneFixture)
						{
							num = (short)629276677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.illustration2XThru_0.IsAAPrime = this.autoFixtureRemoval_0.UseStdSecond2XThru;
						num = (short)1334968321;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						num = (short)1209274324;
						short num3 = num;
						num = (short)896012244;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)650706944;
							if (num == 0)
							{
							}
							if (this.autoFixtureRemoval_0.UseStdNPortsFixtureCollection[this.fixName] != null)
							{
								num = (short)277676040;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						break;
					}
					case 11:
						break;
					default:
						goto IL_22B;
					}
					num = (short)384630791;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22B:
					num = (short)1056047105;
					if (num == 0)
					{
					}
					if (!base.IsInitialized)
					{
						num = (short)86704130;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.textBlock_0.Text = string.Format("Group{0}", this.int_0);
						this.illustration2XThru_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
						this.illustration2XThru_0.CorrectMatch = this.autoFixtureRemoval_0.CorrectMatch;
						this.illustration2XThru_0.CorrectLength = this.autoFixtureRemoval_0.CorrectLength;
						this.illustration2XThru_0.IsZeroThru = this.autoFixtureRemoval_0.IsUserSetZeroThruBetweenLeftRightFixtures;
						num = (short)101187593;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			return;
			IL_323:
			this.UpdateDataState();
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000F214C File Offset: 0x000F034C
		public void UpdateDataState()
		{
			short num = (short)1410990080;
			num = (short)2086089752;
			short num2 = num;
			num = (short)498938904;
			switch (num2 == num)
			{
			default:
				num = (short)1270546433;
				if (num == 0)
				{
				}
				num = (short)214433792;
				if (num == 0)
				{
				}
				this.Update2xThruDataState();
				this.Update2nd2xThruDataState();
				return;
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x000F21C4 File Offset: 0x000F03C4
		public void Update2xThruDataState()
		{
			for (;;)
			{
				IL_00:
				short num = (short)930349057;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)616824838;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 8:
					case 12:
					case 13:
						num = (short)2073362439;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)1515323405;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)69290978;
						short num3 = num;
						num = (short)1963871202;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1792737280;
							if (num == 0)
							{
							}
							num = (short)838860811;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_0.Text = string.Empty;
							num = (short)1345585154;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard fixtureStandard;
							this.textBox_0.Text = fixtureStandard.LoadedFilePath;
							num = (short)68943884;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_0.Text = "Measured";
							num = (short)1867055112;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)105447427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (this.autoFixtureRemoval_0.Worker.StdCollection != null)
						{
							num = (short)1677524996;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_281;
					case 7:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1228406794;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_274;
					}
					case 9:
						goto IL_281;
					case 10:
						goto IL_29E;
					case 11:
					{
						if (!this.autoFixtureRemoval_0.Worker.StdCollection.Contains(this.FixtureName, StandardTypes.Std2xThru))
						{
							num = (short)1493303305;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1538326528;
						num = (short)909901825;
						if (num == 0)
						{
						}
						FixtureStandard fixtureStandard = this.autoFixtureRemoval_0.Worker.StdCollection.Find(this.FixtureName, StandardTypes.Std2xThru);
						FixtureStandardDataOption dataState = fixtureStandard.DataState;
						num = (short)1745289221;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (this.autoFixtureRemoval_0.Worker == null)
					{
						goto IL_281;
					}
					num = (short)1967194112;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_274:
			this.image_0.Visibility = Visibility.Visible;
			return;
			IL_281:
			this.textBox_0.Text = string.Empty;
			this.image_0.Visibility = Visibility.Hidden;
			return;
			IL_29E:
			this.image_0.Visibility = Visibility.Hidden;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x000F247C File Offset: 0x000F067C
		public void Update2nd2xThruDataState()
		{
			for (;;)
			{
				short num = (short)65208320;
				num = (short)1072295905;
				short num2 = num;
				num = (short)1874587617;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_2A6;
				}
				num = (short)1622409216;
				if (num == 0)
				{
				}
				FixtureNames fixtureNames = this.FixtureName + 1;
				num = (short)1266024449;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)1206648838;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.autoFixtureRemoval_0.Worker != null)
						{
							num = (short)1271660544;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27C;
					case 2:
					case 8:
					case 12:
					case 13:
						num = (short)4653063;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)133758977;
						if (num == 0)
						{
						}
						num = (short)1735917581;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1961754635;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						FixtureStandardDataOption dataState;
						switch (dataState)
						{
						case FixtureStandardDataOption.NotSpecified:
							this.textBox_1.Text = string.Empty;
							num = (short)423362562;
							num3 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard fixtureStandard;
							this.textBox_1.Text = fixtureStandard.LoadedFilePath;
							num = (short)1417936908;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textBox_1.Text = "Measured";
							num = (short)1407778824;
							num3 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)284229635;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (this.autoFixtureRemoval_0.Worker.StdCollection != null)
						{
							num = (short)2118189060;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_27C;
					case 7:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1300889610;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A6;
					}
					case 9:
						goto IL_27C;
					case 10:
						goto IL_299;
					case 11:
					{
						if (!this.autoFixtureRemoval_0.Worker.StdCollection.Contains(fixtureNames, StandardTypes.Std2nd2xThru))
						{
							num = (short)1595211785;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.autoFixtureRemoval_0.Worker.StdCollection.Find(fixtureNames, StandardTypes.Std2nd2xThru);
						FixtureStandardDataOption dataState = fixtureStandard.DataState;
						num = (short)328728581;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
			IL_27C:
			this.textBox_1.Text = string.Empty;
			this.image_1.Visibility = Visibility.Hidden;
			return;
			IL_299:
			this.image_1.Visibility = Visibility.Hidden;
			return;
			IL_2A6:
			this.image_1.Visibility = Visibility.Visible;
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000F1A RID: 3866 RVA: 0x000F273C File Offset: 0x000F093C
		// (remove) Token: 0x06000F1B RID: 3867 RVA: 0x000F27B4 File Offset: 0x000F09B4
		public event RoutedEventHandler Load2xThruStdClick
		{
			add
			{
				short num = (short)1155072000;
				num = (short)861194839;
				short num2 = num;
				num = (short)94292567;
				switch (num2 == num)
				{
				default:
					num = (short)34144257;
					if (num == 0)
					{
					}
					num = (short)1194131456;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlNPortsLoadMeasure.Load2xThruStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)1783693312;
				num = (short)635440389;
				short num2 = num;
				num = (short)923274501;
				switch (num2 == num)
				{
				default:
					num = (short)1717043201;
					if (num == 0)
					{
					}
					num = (short)1459879936;
					if (num == 0)
					{
					}
					base.RemoveHandler(UCtrlNPortsLoadMeasure.Load2xThruStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x000F282C File Offset: 0x000F0A2C
		public ICommand CmdLoad2xThruStdClick
		{
			get
			{
				short num = (short)1839398913;
				if (num == 0)
				{
				}
				num = (short)1671168000;
				num = (short)1693963852;
				short num2 = num;
				num = (short)153409100;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1756889088;
					if (num == 0)
					{
					}
					num = (short)2071199744;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 1:
						this.icommand_0 = new DelegateCommand(new Action<object>(this.method_0));
						num = (short)440336386;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_C6;
					}
					if (this.icommand_0 != null)
					{
						break;
					}
					num = (short)2009726977;
					num3 = (int)((IntPtr)num);
				}
				IL_C6:
				return this.icommand_0;
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000F1D RID: 3869 RVA: 0x000F2908 File Offset: 0x000F0B08
		// (remove) Token: 0x06000F1E RID: 3870 RVA: 0x000F2980 File Offset: 0x000F0B80
		public event RoutedEventHandler Measure2xThruStdClick
		{
			add
			{
				short num = (short)342360064;
				num = (short)1442988802;
				short num2 = num;
				num = (short)1086014210;
				switch (num2 == num)
				{
				default:
					num = (short)1278345216;
					if (num == 0)
					{
					}
					num = (short)941817857;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlNPortsLoadMeasure.Measure2xThruStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)444530689;
				if (num == 0)
				{
				}
				num = (short)43840695;
				short num2 = num;
				num = (short)178975927;
				switch (num2 == num)
				{
				default:
					num = (short)1806499840;
					if (num == 0)
					{
					}
					num = (short)2093285376;
					base.RemoveHandler(UCtrlNPortsLoadMeasure.Measure2xThruStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x000F29F8 File Offset: 0x000F0BF8
		public ICommand CmdMeasure2xThruStdClick
		{
			get
			{
				short num = (short)948414129;
				short num2 = num;
				num = (short)1593943729;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_B5:
					num = (short)448528385;
					if (num != 0)
					{
					}
					if (this.icommand_1 != null)
					{
						goto IL_C8;
					}
					num = (short)56426496;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)277938176;
					if (num == 0)
					{
					}
					num = (short)1343946753;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.icommand_1 = new DelegateCommand(new Action<object>(this.method_1));
						num = (short)1258356738;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_AC;
					case 2:
						goto IL_C8;
					}
					break;
				}
				goto IL_B5;
				IL_AC:
				num = (short)813891584;
				goto IL_B5;
				IL_C8:
				return this.icommand_1;
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000F20 RID: 3872 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
		// (remove) Token: 0x06000F21 RID: 3873 RVA: 0x000F2B4C File Offset: 0x000F0D4C
		public event RoutedEventHandler Load2nd2xThruStdClick
		{
			add
			{
				short num = (short)1305663302;
				short num2 = num;
				num = (short)1282725702;
				switch (num2 == num)
				{
				default:
					num = (short)1992687616;
					if (num == 0)
					{
					}
					num = (short)28835841;
					if (num == 0)
					{
					}
					num = (short)1683685376;
					base.AddHandler(UCtrlNPortsLoadMeasure.Load2nd2xThruStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)879892092;
				short num2 = num;
				num = (short)1071257212;
				switch (num2 == num)
				{
				default:
					num = (short)1202126848;
					if (num == 0)
					{
					}
					num = (short)906756097;
					if (num == 0)
					{
					}
					num = (short)561446912;
					base.RemoveHandler(UCtrlNPortsLoadMeasure.Load2nd2xThruStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x000F2BC4 File Offset: 0x000F0DC4
		public ICommand CmdLoad2nd2xThruStdClick
		{
			get
			{
				short num = (short)154380906;
				short num2 = num;
				num = (short)802007658;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_BC:
					if (this.icommand_2 != null)
					{
						goto IL_C4;
					}
					num = (short)1043333120;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)198115329;
					if (num == 0)
					{
					}
					num = (short)51511296;
					if (num == 0)
					{
					}
					num = (short)1203896320;
					num = (short)1905590273;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.icommand_2 = new DelegateCommand(new Action<object>(this.method_2));
						num = (short)1559298050;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_BC;
					case 2:
						goto IL_C4;
					}
				}
				IL_C4:
				return this.icommand_2;
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000F23 RID: 3875 RVA: 0x000F2C9C File Offset: 0x000F0E9C
		// (remove) Token: 0x06000F24 RID: 3876 RVA: 0x000F2D14 File Offset: 0x000F0F14
		public event RoutedEventHandler Measure2nd2xThruStdClick
		{
			add
			{
				short num = (short)1893772291;
				short num2 = num;
				num = (short)948612099;
				switch (num2 == num)
				{
				default:
					num = (short)1138491392;
					if (num == 0)
					{
					}
					num = (short)2125266945;
					if (num == 0)
					{
					}
					num = (short)1423638528;
					base.AddHandler(UCtrlNPortsLoadMeasure.Measure2nd2xThruStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)87942650;
				short num2 = num;
				num = (short)1518855674;
				switch (num2 == num)
				{
				default:
					num = (short)1229979649;
					if (num == 0)
					{
					}
					num = (short)2093285376;
					if (num == 0)
					{
					}
					num = (short)352321536;
					base.RemoveHandler(UCtrlNPortsLoadMeasure.Measure2nd2xThruStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x000F2D8C File Offset: 0x000F0F8C
		public ICommand CmdMeasure2nd2xThruStdClick
		{
			get
			{
				short num = (short)638103408;
				short num2 = num;
				num = (short)262319984;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_BC:
					if (this.icommand_3 != null)
					{
						goto IL_C4;
					}
					num = (short)624558080;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)537329664;
					if (num == 0)
					{
					}
					num = (short)406388737;
					if (num == 0)
					{
					}
					num = (short)604241920;
					num = (short)1867710465;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.icommand_3 = new DelegateCommand(new Action<object>(this.method_3));
						num = (short)1667825666;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_BC;
					case 2:
						goto IL_C4;
					}
				}
				IL_C4:
				return this.icommand_3;
			}
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000F2E64 File Offset: 0x000F1064
		public UserControl CloneIllustration(StandardTypes sType)
		{
			short num = (short)2037590993;
			short num2 = num;
			num = (short)2137205713;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_AB:
				num = (short)1296039936;
				num = (short)985137153;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)474021888;
				if (num == 0)
				{
				}
				num = (short)1382875138;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				num = (short)596836353;
				if (num != 0)
				{
				}
				switch (num3)
				{
				case 0:
					if (sType == StandardTypes.Std2nd2xThru)
					{
						num = (short)1255997443;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C7;
				case 1:
					goto IL_C9;
				case 3:
					goto IL_D5;
				}
				if (sType == StandardTypes.Std2xThru)
				{
					goto IL_AB;
				}
				num = (short)1176305664;
				num3 = (int)((IntPtr)num);
			}
			IL_C7:
			return null;
			IL_C9:
			return this.illustration2XThru_0.Clone();
			IL_D5:
			return this.illustrationFixtureBTB_0.Clone();
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x000F3194 File Offset: 0x000F1394
		// Note: this type is marked as 'beforefieldinit'.
		static UCtrlNPortsLoadMeasure()
		{
			short num = (short)1666126881;
			short num2 = num;
			num = (short)2140607521;
			switch (num2 == num)
			{
			default:
				num = (short)1666449409;
				if (num == 0)
				{
				}
				num = (short)480182272;
				if (num == 0)
				{
				}
				num = (short)63963136;
				UCtrlNPortsLoadMeasure.Load2xThruStdClickEvent = EventManager.RegisterRoutedEvent("Load2xThruStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlNPortsLoadMeasure));
				UCtrlNPortsLoadMeasure.Measure2xThruStdClickEvent = EventManager.RegisterRoutedEvent("Measure2xThruStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlNPortsLoadMeasure));
				UCtrlNPortsLoadMeasure.Load2nd2xThruStdClickEvent = EventManager.RegisterRoutedEvent("Load2nd2xThruStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlNPortsLoadMeasure));
				UCtrlNPortsLoadMeasure.Measure2nd2xThruStdClickEvent = EventManager.RegisterRoutedEvent("Measure2nd2xThruStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlNPortsLoadMeasure));
				return;
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x000F3290 File Offset: 0x000F1490
		[CompilerGenerated]
		private void method_0(object object_0)
		{
			short num = (short)395182081;
			if (num == 0)
			{
			}
			num = (short)1263165754;
			short num2 = num;
			num = (short)405692730;
			switch (num2 == num)
			{
			default:
				num = (short)139788288;
				if (num == 0)
				{
				}
				num = (short)738852864;
				base.RaiseEvent(new RoutedEventArgs(UCtrlNPortsLoadMeasure.Load2xThruStdClickEvent));
				return;
			}
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000F330C File Offset: 0x000F150C
		[CompilerGenerated]
		private void method_1(object object_0)
		{
			short num = (short)895755847;
			short num2 = num;
			num = (short)401942087;
			switch (num2 == num)
			{
			default:
				num = (short)1175453696;
				if (num == 0)
				{
				}
				num = (short)546177025;
				if (num == 0)
				{
				}
				num = (short)590938112;
				base.RaiseEvent(new RoutedEventArgs(UCtrlNPortsLoadMeasure.Measure2xThruStdClickEvent));
				return;
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000F3388 File Offset: 0x000F1588
		[CompilerGenerated]
		private void method_2(object object_0)
		{
			short num = (short)1983447041;
			if (num == 0)
			{
			}
			num = (short)1085327452;
			short num2 = num;
			num = (short)1232586844;
			switch (num2 == num)
			{
			default:
				num = (short)863633408;
				if (num == 0)
				{
				}
				num = (short)139919360;
				base.RaiseEvent(new RoutedEventArgs(UCtrlNPortsLoadMeasure.Load2nd2xThruStdClickEvent));
				return;
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000F3404 File Offset: 0x000F1604
		[CompilerGenerated]
		private void method_3(object object_0)
		{
			short num = (short)958952524;
			short num2 = num;
			num = (short)477000780;
			switch (num2 == num)
			{
			default:
				num = (short)648413184;
				if (num == 0)
				{
				}
				num = (short)950992897;
				if (num == 0)
				{
				}
				num = (short)1342308352;
				base.RaiseEvent(new RoutedEventArgs(UCtrlNPortsLoadMeasure.Measure2nd2xThruStdClickEvent));
				return;
			}
		}

		// Token: 0x040006D1 RID: 1745
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040006D2 RID: 1746
		private FixtureNames fixName;

		// Token: 0x040006D3 RID: 1747
		private readonly int int_0;

		// Token: 0x040006D5 RID: 1749
		private ICommand icommand_0;

		// Token: 0x040006D7 RID: 1751
		private ICommand icommand_1;

		// Token: 0x040006D9 RID: 1753
		private ICommand icommand_2;

		// Token: 0x040006DB RID: 1755
		private ICommand icommand_3;
	}
}
