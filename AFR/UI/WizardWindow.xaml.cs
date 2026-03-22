using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using AFR.Data;
using AFRCfg;

namespace AFR.UI
{
	// Token: 0x020000F4 RID: 244
	[ComVisible(false)]
	public partial class WizardWindow : Window
	{
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x00119F28 File Offset: 0x00118128
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x00119F98 File Offset: 0x00118198
		public AutoFixtureRemoval theAFR
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1747171162;
				short num2 = num;
				num = (short)1576253274;
				switch (num2 == num)
				{
				default:
					num = (short)1253310464;
					break;
				case true:
					break;
				}
				num = (short)1853227009;
				if (num == 0)
				{
				}
				num = (short)1933115392;
				if (num == 0)
				{
				}
				return this.<theAFR>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)918230572;
				short num2 = num;
				num = (short)1112741420;
				switch (num2 == num)
				{
				default:
					num = (short)1099366400;
					break;
				case true:
					break;
				}
				num = (short)229572608;
				if (num == 0)
				{
				}
				num = (short)1209139201;
				if (num == 0)
				{
				}
				this.<theAFR>k__BackingField = value;
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0011A008 File Offset: 0x00118208
		public WizardWindow(AutoFixtureRemoval autoFixtureRemoval_0)
		{
			this.theAFR = autoFixtureRemoval_0;
			base.DataContext = autoFixtureRemoval_0;
			this.InitializeComponent();
			try
			{
				if (this.theAFR.IsRunningOnPNA)
				{
					if (this.theAFR.Fencing)
					{
						this.btnAFRCfg.IsEnabled = false;
						this.btnAFRCfg.ToolTip = "License for AFR Config is invalid";
					}
					else
					{
						this.btnAFRCfg.IsEnabled = true;
						this.btnAFRCfg.ToolTip = " AFR Config";
					}
					base.Title = string.Format("Automatic Fixture Removal (AFR V{0})", Assembly.GetExecutingAssembly().GetName().Version);
				}
				else
				{
					base.Title = string.Format("Automatic Fixture Removal (AFR {0})", UserSettings.AFRVersion);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0011A0F8 File Offset: 0x001182F8
		private void ButtonConnectPNA_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1752825857;
			if (num == 0)
			{
			}
			num = (short)738066432;
			switch (num)
			{
			default:
			{
				num = (short)1142161410;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_92;
					case 1:
						return;
					}
					if (this.theAFR.thePna != null)
					{
						num = (short)747962369;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)695402496;
						num = (short)1975713792;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_92:
				try
				{
					for (;;)
					{
						PnaCom pnaCom = new PnaCom();
						WndConnectPNA wndConnectPNA = new WndConnectPNA();
						wndConnectPNA.Owner = this;
						bool? flag = wndConnectPNA.ShowDialog();
						num = (short)1993014637;
						short num3 = num;
						num = (short)775617901;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						num = (short)502071296;
						if (num == 0)
						{
						}
						num = (short)1474035715;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_198;
							case 1:
							{
								string hostName = wndConnectPNA.HostName;
								pnaCom.Connect(hostName);
								this.theAFR.thePna = pnaCom;
								this.buttonConnectPNA.Content = string.Format("Connect to {0} (DEBUG ONLY)", hostName);
								num = (short)1518993410;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 2:
								goto IL_DB;
							case 3:
								if (flag.GetValueOrDefault())
								{
									num = (short)2088042497;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_DB;
							}
							break;
							IL_DB:
							num = (short)2008350720;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_198:;
				}
				catch (Exception ex)
				{
					MessageBoxEx.Show(this, "Connect to VNA Failed, " + ex.Message, "AFR", MessageBoxButton.OK, MessageBoxImage.Exclamation, -1.0, -1.0);
				}
				return;
			}
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0011A2F4 File Offset: 0x001184F4
		private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)2007171072;
			switch (num)
			{
			default:
			{
				num = (short)1384185893;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					case 22:
					case 45:
					case 50:
					case 64:
					case 65:
					case 81:
						break;
					case 1:
						switch (num3)
						{
						case 1:
							goto IL_B84;
						case 2:
							goto IL_B90;
						case 3:
							goto IL_B9C;
						case 4:
							goto IL_BA8;
						case 5:
							goto IL_BB4;
						case 6:
							goto IL_BC0;
						default:
							num = (short)1769930818;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 2:
					{
						TabItem tabItem;
						if (tabItem != null)
						{
							num = (short)210567203;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						num = (short)291438673;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)849200565;
						short num4 = num;
						num = (short)1484637621;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9E;
						default:
							num = (short)2134310912;
							if (num != 0)
							{
								goto IL_1EE;
							}
							goto IL_1EE;
						}
						break;
					}
					case 5:
					case 40:
						num = (short)1155596324;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						string name;
						if (!(name == "ti2"))
						{
							num = (short)225378363;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 2;
						num = (short)1973747732;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)874315849;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						string name;
						if (!(name == "ti3"))
						{
							num = (short)1671299148;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 3;
						num = (short)1224998912;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					case 20:
					case 25:
					case 30:
					case 56:
					case 80:
						goto IL_9E;
					case 10:
						return;
					case 11:
						num = (short)537460742;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						this.tab1.GoingForward();
						num = (short)774635562;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						this.tab4.GoingForward();
						num = (short)1718288412;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						num = (short)99549199;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					case 26:
					case 27:
					case 39:
					case 44:
					case 83:
						num = (short)2034696225;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						num = (short)405340216;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
						num = (short)1252261939;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						string name;
						if (!(name == "ti6"))
						{
							num = (short)508493827;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 6;
						num = (short)567476289;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						this.tab5.GoingForward();
						num = (short)552861734;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						num = (short)1624375373;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
					case 53:
						num = (short)1999372331;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_35E;
					case 28:
						goto IL_25F;
					case 29:
					{
						bool[] array;
						if (array[0])
						{
							num = (short)1593573388;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5AA;
					}
					case 31:
						num = (short)901251090;
						num2 = (int)((IntPtr)num);
						continue;
					case 32:
						num = (short)596508680;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
					{
						int num5;
						if (num5 > 0)
						{
							num = (short)612696085;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					}
					case 34:
					{
						int num5;
						switch (num5)
						{
						case 1:
							this.tab1.Deselected();
							this.UpdateTabState();
							num = (short)1439891483;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.tab2.Deselected();
							num = (short)300154924;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							this.tab3.Deselected();
							num = (short)1563361319;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							this.tab4.Deselected();
							num = (short)273547347;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							this.tab5.Deselected();
							num = (short)1004077082;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1400700942;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 35:
					{
						TabItem tabItem;
						string name = tabItem.Name;
						num = (short)612040775;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
					{
						int num5;
						int num6;
						if (num6 >= num5 - 1)
						{
							num = (short)451149892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool[] array;
						array[num6] = false;
						num6++;
						num = (short)1775828997;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
						goto IL_5EF;
					case 38:
						goto IL_10B;
					case 41:
						num = (short)1285226525;
						num2 = (int)((IntPtr)num);
						continue;
					case 42:
						goto IL_5AA;
					case 43:
					{
						int num7;
						if (num7 >= num3 - 1)
						{
							num = (short)369950761;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool[] array;
						array[num7] = true;
						num7++;
						num = (short)613220375;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
					{
						string name;
						if (!(name == "ti3"))
						{
							num = (short)724893745;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 3;
						num = (short)1434058782;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
					{
						bool[] array = new bool[5];
						int num6 = 0;
						num = (short)1593245736;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
					{
						string name;
						if (!(name == "ti4"))
						{
							num = (short)2076377105;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 4;
						num = (short)880345168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 49:
						num = (short)1160708144;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
					{
						string name;
						if (!(name == "ti5"))
						{
							num = (short)431620112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 5;
						num = (short)252051481;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 52:
					{
						TabItem tabItem2;
						if (tabItem2 != null)
						{
							num = (short)1726283851;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9E;
					}
					case 54:
						this.tab3.GoingForward();
						num = (short)266862596;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
					{
						num = (short)394067969;
						if (num == 0)
						{
						}
						TabItem tabItem2 = e.RemovedItems[0] as TabItem;
						num = (short)1538588724;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 57:
					{
						bool[] array;
						if (array[4])
						{
							num = (short)1112342547;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					}
					case 58:
					{
						string name;
						if (!(name == "ti5"))
						{
							num = (short)580583455;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 5;
						num = (short)2086600749;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 59:
						num = (short)1756102702;
						num2 = (int)((IntPtr)num);
						continue;
					case 60:
					{
						bool[] array;
						if (array[1])
						{
							num = (short)1790967887;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_35E;
					}
					case 61:
						if (e.AddedItems.Count > 0)
						{
							num = (short)1084358718;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 62:
					{
						TabItem tabItem = e.AddedItems[0] as TabItem;
						num = (short)1493172226;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 63:
						if (e.RemovedItems.Count > 0)
						{
							num = (short)266076215;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9E;
					case 66:
						goto IL_BCD;
					case 67:
						num = (short)1275854906;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
					{
						int num5;
						int num7 = num5 - 1;
						num = (short)1444085813;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 69:
					{
						int num5;
						if (num5 < num3)
						{
							num = (short)1818689583;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					}
					case 70:
					{
						bool[] array;
						if (array[3])
						{
							num = (short)936247309;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_25F;
					}
					case 71:
					{
						string name;
						if (!(name == "ti1"))
						{
							num = (short)2109603847;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 1;
						num = (short)567607346;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 72:
					{
						bool[] array;
						if (array[2])
						{
							num = (short)1046216758;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EE;
					}
					case 73:
					{
						string name;
						if (!(name == "ti2"))
						{
							num = (short)910753824;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 2;
						num = (short)1597964310;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 74:
					{
						string name;
						if (!(name == "ti4"))
						{
							num = (short)1525940291;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num3 = 4;
						num = (short)391118912;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 75:
					{
						TabItem tabItem2;
						string name = tabItem2.Name;
						num = (short)771424338;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 76:
						num = (short)1071906890;
						num2 = (int)((IntPtr)num);
						continue;
					case 77:
						if (num3 > 0)
						{
							num = (short)1620901966;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					case 78:
						num = (short)517931077;
						num2 = (int)((IntPtr)num);
						continue;
					case 79:
						this.tab2.GoingForward();
						num = (short)1964113944;
						num2 = (int)((IntPtr)num);
						continue;
					case 82:
					{
						string name;
						if (!(name == "ti1"))
						{
							num = (short)410779659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num5 = 1;
						num = (short)186908681;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_5EF;
					}
					num = (short)1021116450;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9E:
					num3 = -1;
					num = (short)1841692733;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10B:
					num = (short)39190529;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1EE:
					num = (short)19595334;
					num2 = (int)((IntPtr)num);
					continue;
					IL_25F:
					num = (short)33226809;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35E:
					num = (short)105906248;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5AA:
					num = (short)1592459324;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5EF:
					if (!base.IsInitialized)
					{
						num = (short)1800142858;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						int num5 = -1;
						num = (short)1856045119;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_B84:
				this.tab1.Selected();
				return;
				IL_B90:
				this.tab2.Selected();
				return;
				IL_B9C:
				this.tab3.Selected();
				return;
				IL_BA8:
				this.tab4.Selected();
				return;
				IL_BB4:
				this.tab5.Selected();
				return;
				IL_BC0:
				this.tab6.Selected();
				return;
				IL_BCD:
				num = (short)1019084800;
				return;
			}
			}
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0011AED8 File Offset: 0x001190D8
		public void SelectTab(int selectedIndex)
		{
			short num = (short)1245240539;
			short num2 = num;
			num = (short)1203756251;
			switch (num2 == num)
			{
			default:
				num = (short)1564934144;
				break;
			case true:
				break;
			}
			num = (short)1682898944;
			if (num == 0)
			{
			}
			num = (short)634978305;
			if (num == 0)
			{
			}
			this.theTabControl.SelectedIndex = selectedIndex;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0011AF50 File Offset: 0x00119150
		public void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			for (;;)
			{
				IL_00:
				short num = (short)1070989312;
				num = (short)1234894849;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1171838618;
						short num3 = num;
						num = (short)1494472346;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
						{
							num = (short)534183936;
							if (num == 0)
							{
							}
							System.Windows.Controls.TabControl tabControl = this.theTabControl;
							int selectedIndex = tabControl.SelectedIndex - 1;
							tabControl.SelectedIndex = selectedIndex;
							num = (short)1187577858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 1:
						num = (short)622723073;
						if (num == 0)
						{
						}
						break;
					case 2:
						return;
					}
					if (this.theTabControl.SelectedIndex <= 0)
					{
						return;
					}
					num = (short)2109079552;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0011B030 File Offset: 0x00119230
		public void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			for (;;)
			{
				IL_00:
				short num = (short)565968896;
				num = (short)1396178945;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)117702657;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						num = (short)1891659438;
						short num3 = num;
						num = (short)44068526;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
						{
							num = (short)1610612736;
							if (num == 0)
							{
							}
							System.Windows.Controls.TabControl tabControl = this.theTabControl;
							int selectedIndex = tabControl.SelectedIndex + 1;
							tabControl.SelectedIndex = selectedIndex;
							num = (short)1628307458;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
						return;
					}
					if (this.theTabControl.SelectedIndex >= this.theTabControl.Items.Count - 1)
					{
						return;
					}
					num = (short)1514799104;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0011B124 File Offset: 0x00119324
		public void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)820489054;
				short num2 = num;
				num = (short)1964813150;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_99:
					base.Close();
					num = (short)1381171203;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)665714688;
					if (num == 0)
					{
					}
					num = (short)1156513793;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_B2;
					case 2:
						num = (short)2093416448;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_B4;
					}
					if (this.CanClose())
					{
						goto IL_99;
					}
					num = (short)1948516354;
					num3 = (int)((IntPtr)num);
				}
				IL_B2:
				IL_B4:;
			}
			catch
			{
			}
			num = (short)400752640;
			num = (short)1057947649;
			if (num == 0)
			{
			}
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0011B214 File Offset: 0x00119414
		public void Button_Help_Click(int topicID)
		{
			short num = (short)610402312;
			int num2 = (int)((IntPtr)num);
			string text;
			string text2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!File.Exists(text))
					{
						num = (short)1201537039;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_165;
				case 1:
				case 11:
					goto IL_73;
				case 2:
					if (string.IsNullOrWhiteSpace(this.helpFilePath))
					{
						num = (short)891158533;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_73;
				case 3:
					goto IL_391;
				case 4:
					Help.ShowHelp(null, this.helpFilePath, HelpNavigator.TopicId, topicID.ToString());
					num = (short)421789709;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					goto IL_210;
				case 6:
					num = (short)1513750538;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					num = (short)343670784;
					if (this.theAFR.thePna != null)
					{
						num = (short)938082323;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_73;
				case 8:
					goto IL_260;
				case 9:
					num = (short)1770061846;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
				{
					num = (short)2074226425;
					short num3 = num;
					num = (short)1387278073;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_210;
					default:
						num = (short)431947776;
						if (num == 0)
						{
						}
						if (File.Exists(this.helpFilePath))
						{
							num = (short)1007812612;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					break;
				}
				case 12:
					if (!string.IsNullOrWhiteSpace(this.helpFilePath))
					{
						num = (short)1681915910;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 13:
					return;
				case 14:
					if (!File.Exists(text))
					{
						num = (short)390594576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_165;
				case 15:
					text = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\Help\\" + text;
					num = (short)220790798;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					goto IL_3BF;
				case 17:
					if (!File.Exists(text2))
					{
						num = (short)1312227331;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.helpFilePath = text2;
					num = (short)678166529;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					num = (short)638648341;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
				{
					PnaCom pnaCom;
					text = pnaCom.GetHelpFilePath();
					num = (short)1134100480;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 20:
				{
					PnaCom pnaCom = this.theAFR.thePna as PnaCom;
					num = (short)338755591;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 21:
					if (string.IsNullOrWhiteSpace(this.helpFilePath))
					{
						num = (short)719388692;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_73;
				case 22:
					if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
					{
						num = (short)23003154;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				default:
					goto IL_260;
				}
				IL_3A:
				num = (short)898695170;
				num2 = (int)((IntPtr)num);
				continue;
				IL_260:
				if (this.theAFR != null)
				{
					num = (short)1731133449;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_3A;
				IL_73:
				num = (short)1431175180;
				num2 = (int)((IntPtr)num);
				continue;
				IL_165:
				this.helpFilePath = text;
				num = (short)864485387;
				num2 = (int)((IntPtr)num);
				continue;
				IL_210:
				text2 = Path.GetDirectoryName(Assembly.GetAssembly(typeof(WizardWindow)).Location) + "\\Help\\PLTSHelp.chm";
				num = (short)1614741521;
				num2 = (int)((IntPtr)num);
			}
			IL_391:
			MessageBoxEx.Show(this, "Can NOT open file " + text2, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
			return;
			IL_3BF:
			num = (short)1683226625;
			if (num == 0)
			{
			}
			MessageBoxEx.Show(this, "Can NOT open file " + text, "", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0011B620 File Offset: 0x00119820
		private void Window_Closing(object sender, CancelEventArgs e)
		{
			for (;;)
			{
				IL_00:
				short num = (short)1028063232;
				num = (short)585957377;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)106532843;
						short num3 = num;
						num = (short)2064551915;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1197539328;
							if (num == 0)
							{
							}
							num = (short)887554049;
							if (num == 0)
							{
							}
							e.Cancel = true;
							num = (short)1787625474;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_BF;
					}
					if (this.CanClose())
					{
						goto IL_BF;
					}
					num = (short)907149312;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_BF:
			this.theAFR.Exit();
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0011B6F8 File Offset: 0x001198F8
		private bool CanClose()
		{
			short num = (short)1442643969;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (MessageBoxEx.Show(this, "Are you sure you want to exit Automatic Fixture Removal(AFR)?", "AFR", MessageBoxButton.YesNo, MessageBoxImage.Question, -1.0, -1.0) != MessageBoxResult.Yes)
					{
						num = (short)616562690;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A0;
				case 1:
				{
					num = (short)1248435886;
					short num3 = num;
					num = (short)1976737454;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A0;
					default:
						num = (short)684982272;
						num = (short)1076101120;
						if (num == 0)
						{
						}
						num = (short)740622337;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				case 2:
					return false;
				case 3:
					return true;
				case 4:
					goto IL_116;
				}
				if (this.CloseConfirmed)
				{
					num = (short)507379715;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)119996416;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A0:
				this.CloseConfirmed = true;
				num = (short)669188100;
				num2 = (int)((IntPtr)num);
			}
			return false;
			IL_116:
			try
			{
				for (;;)
				{
					this.tab1.Closing();
					this.tab2.Closing();
					this.tab3.Closing();
					this.tab4.Closing();
					this.tab5.Closing();
					num = (short)1626013698;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this._wndUserPreset.IsVisible)
							{
								num = (short)176619523;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_169;
						case 1:
							goto IL_169;
						case 2:
							if (this._wndUserPreset != null)
							{
								num = (short)880541700;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_169;
						case 3:
							this._wndUserPreset.Close();
							num = (short)1578369025;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)802750464;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_202;
						}
						break;
						IL_169:
						num = (short)1496907781;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_202:;
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0011B920 File Offset: 0x00119B20
		private void Expander_Expanded(object sender, RoutedEventArgs e)
		{
			short num = (short)2124283905;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)637403137;
				if (num != 0)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)1129246514;
					short num3 = num;
					num = (short)1186262834;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_D1;
					default:
						num = (short)1283260416;
						num = (short)40239104;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				case 2:
					if (this.theTabControl.SelectedIndex == 3)
					{
						goto IL_D1;
					}
					return;
				case 3:
					return;
				case 4:
					this.tab4.WindowSizeChanged();
					num = (short)161349632;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1066205187;
					num2 = (int)((IntPtr)num);
					continue;
				}
				base.Width = this.wndWidth;
				base.Height = this.wndHeight;
				num = (short)1048576002;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D1:
				num = (short)499449860;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0011BA48 File Offset: 0x00119C48
		private void Expander_Collapsed(object sender, RoutedEventArgs e)
		{
			short num = (short)356843521;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					num = (short)890203830;
					short num3 = num;
					num = (short)1616408246;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)578486272;
						num = (short)1262288896;
						if (num == 0)
						{
							goto IL_A9;
						}
						goto IL_A9;
					}
					break;
				}
				case 2:
					if (this.theTabControl.SelectedIndex != 3)
					{
						return;
					}
					break;
				case 3:
					return;
				case 4:
					this.tab4.WindowSizeChanged();
					num = (short)2117730304;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_A9;
				}
				num = (short)343277572;
				num2 = (int)((IntPtr)num);
				continue;
				IL_A9:
				if (!base.IsInitialized)
				{
					num = (short)1207828481;
					if (num == 0)
					{
					}
					num = (short)1748566019;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.wndHeight = base.Height;
					base.Height = 128.0;
					num = (short)910557186;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0011BB74 File Offset: 0x00119D74
		private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			for (;;)
			{
				IL_00:
				short num = (short)830013440;
				num = (short)2082799617;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)973799425;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						num = (short)1789464287;
						short num3 = num;
						num = (short)1369640671;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1040056320;
							if (num == 0)
							{
							}
							this.tab4.WindowSizeChanged();
							num = (short)1290665986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						return;
					}
					if (this.theTabControl.SelectedIndex != 3)
					{
						return;
					}
					num = (short)419168256;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0011BC4C File Offset: 0x00119E4C
		private int Find_FileName_Filter_Index(string filter, string defaultExt)
		{
			int num;
			for (;;)
			{
				string[] array = filter.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				num = 0;
				short num2 = (short)2113863682;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_123;
					case 1:
					{
						if (array[num].Contains(defaultExt))
						{
							num2 = (short)559808512;
							num2 = (short)497221632;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1833041921;
						if (num2 == 0)
						{
						}
						num2 = (short)1554058460;
						short num4 = num2;
						num2 = (short)143723740;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num2 = (short)42205184;
							if (num2 == 0)
							{
							}
							num++;
							num2 = (short)863240196;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					case 2:
					case 4:
						num2 = (short)51118083;
						num3 = (int)((IntPtr)num2);
						continue;
					case 3:
						if (num >= array.Length)
						{
							num2 = (short)381288453;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						num2 = (short)1973944321;
						num3 = (int)((IntPtr)num2);
						continue;
					case 5:
						return -1;
					}
					break;
				}
			}
			IL_123:
			return num / 2 + 1;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0011BD84 File Offset: 0x00119F84
		public string OpenFile(string title, string defaultExt, string filter)
		{
			short num = (short)1230438400;
			switch (num)
			{
			}
			UserSettings instance;
			OpenFileDialog openFileDialog;
			for (;;)
			{
				instance = UserSettings.Instance;
				num = (short)1406271499;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					string text;
					switch (num2)
					{
					case 0:
						if (num3 < 0)
						{
							num = (short)438632466;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_197;
					case 1:
						goto IL_237;
					case 2:
						if (num3 < 0)
						{
							num = (short)1696923653;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_50;
					case 3:
						defaultExt = "*.*";
						num = (short)1861746697;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						title = "Open File";
						num = (short)1195769862;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)914358297;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_28B;
					case 7:
						if (!Directory.Exists(text))
						{
							num = (short)531234817;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AC;
					case 8:
					{
						int num4;
						num3 = num4;
						num = (short)1482686476;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						goto IL_107;
					case 10:
						if (string.IsNullOrWhiteSpace(filter))
						{
							num = (short)1620705299;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8C;
					case 11:
						if (string.IsNullOrWhiteSpace(title))
						{
							num = (short)819068932;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_28B;
					case 12:
						goto IL_50;
					case 13:
						goto IL_413;
					case 14:
						num = (short)1196032007;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)2095513614;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_237;
					case 16:
						num = (short)746913793;
						if (num == 0)
						{
						}
						if (openFileDialog.ShowDialog(this.GetWin32Window()) == System.Windows.Forms.DialogResult.OK)
						{
							num = (short)1351811085;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_436;
					case 17:
						goto IL_197;
					case 18:
						goto IL_17E;
					case 19:
					{
						num = (short)86060635;
						short num5 = num;
						num = (short)1881026139;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_17E;
						default:
							num = (short)1832583168;
							if (num == 0)
							{
							}
							filter = "All Files (*.*)|*.*";
							num = (short)497156119;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 20:
						if (string.IsNullOrWhiteSpace(defaultExt))
						{
							num = (short)960430083;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_107;
					case 21:
					{
						int num4 = this.Find_FileName_Filter_Index(filter, "*.s*p");
						num = (short)1632829464;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						goto IL_AC;
					case 23:
						num = (short)349503488;
						goto IL_8C;
					case 24:
					{
						int num4;
						if (num4 >= 0)
						{
							num = (short)140443656;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_50;
					}
					case 25:
						if (new Regex("^[*]?.s\\d+p$", RegexOptions.IgnoreCase).Match(defaultExt).Success)
						{
							num = (short)1798897685;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_50;
					}
					break;
					IL_50:
					num = (short)1594818560;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8C:
					num3 = this.Find_FileName_Filter_Index(filter, defaultExt);
					num = (short)215678978;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AC:
					num = (short)643366932;
					num2 = (int)((IntPtr)num);
					continue;
					IL_107:
					num = (short)2000617482;
					num2 = (int)((IntPtr)num);
					continue;
					IL_17E:
					num3 = 0;
					num = (short)1694171153;
					num2 = (int)((IntPtr)num);
					continue;
					IL_197:
					openFileDialog = new OpenFileDialog();
					openFileDialog.CheckFileExists = true;
					openFileDialog.CheckPathExists = true;
					openFileDialog.Title = title;
					openFileDialog.InitialDirectory = text;
					openFileDialog.Filter = filter;
					openFileDialog.FilterIndex = num3;
					num = (short)231342096;
					num2 = (int)((IntPtr)num);
					continue;
					IL_237:
					text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
					num = (short)1456013334;
					num2 = (int)((IntPtr)num);
					continue;
					IL_28B:
					text = instance.MeasureStandards.InitialDir;
					num = (short)1982595087;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_413:
			string fileName = openFileDialog.FileName;
			instance.MeasureStandards.InitialDir = Path.GetDirectoryName(fileName);
			instance.Flush();
			return fileName;
			IL_436:
			return string.Empty;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0011C1CC File Offset: 0x0011A3CC
		public string SaveFile(string title, string defaultName, string defaultExt, string filter)
		{
			short num = (short)422576128;
			switch (num)
			{
			}
			UserSettings instance;
			SaveFileDialog saveFileDialog;
			for (;;)
			{
				instance = UserSettings.Instance;
				num = (short)1906704388;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						goto IL_124;
					case 1:
						defaultExt = "*.*";
						num = (short)608174080;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						defaultName = "fixture";
						num = (short)1229127694;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (string.IsNullOrWhiteSpace(filter))
						{
							num = (short)1922629642;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_171;
					case 4:
						goto IL_83;
					case 5:
						title = "Save File";
						num = (short)813105160;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)547946507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E7;
					case 7:
						goto IL_32A;
					case 8:
						goto IL_A2;
					case 9:
						if (saveFileDialog.ShowDialog(this.GetWin32Window()) == System.Windows.Forms.DialogResult.OK)
						{
							num = (short)1406074887;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_34A;
					case 10:
						num = (short)1416101889;
						if (num == 0)
						{
						}
						filter = "All Files (*.*)|*.*";
						num = (short)1181024268;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)800391185;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_171;
					case 13:
						if (string.IsNullOrWhiteSpace(defaultName))
						{
							num = (short)1639055362;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13B;
					case 14:
						goto IL_13B;
					case 15:
						if (string.IsNullOrWhiteSpace(defaultExt))
						{
							num = (short)428670977;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_124;
					case 16:
						goto IL_E7;
					case 17:
						if (!Directory.Exists(text))
						{
							num = (short)67108880;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 18:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1690697728;
					num = (short)142911297;
					short num3 = num;
					num = (short)1129490241;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_83:
						if (string.IsNullOrWhiteSpace(title))
						{
							num = (short)1032978437;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						num = (short)2113077248;
						if (num == 0)
						{
						}
						num = (short)706019341;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_A2:
					text = instance.MeasureStandards.InitialDir;
					num = (short)1399521286;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E7:
					text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
					num = (short)1731002386;
					num2 = (int)((IntPtr)num);
					continue;
					IL_124:
					num = (short)780075011;
					num2 = (int)((IntPtr)num);
					continue;
					IL_13B:
					num = (short)1253703695;
					num2 = (int)((IntPtr)num);
					continue;
					IL_171:
					saveFileDialog = new SaveFileDialog();
					saveFileDialog.CheckPathExists = true;
					saveFileDialog.Title = title;
					saveFileDialog.InitialDirectory = text;
					saveFileDialog.DefaultExt = defaultExt;
					saveFileDialog.Filter = filter;
					saveFileDialog.FileName = defaultName;
					saveFileDialog.OverwritePrompt = false;
					num = (short)975568905;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_32A:
			string fileName = saveFileDialog.FileName;
			instance.MeasureStandards.InitialDir = Path.GetDirectoryName(fileName);
			instance.Flush();
			return fileName;
			IL_34A:
			return string.Empty;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0011C528 File Offset: 0x0011A728
		public void SaveSParamFile(string title, string defaultName, string defaultExt, string filter, out string fileName, ref FDYDataFormats dataFmt)
		{
			short num = (short)2060124160;
			switch (num)
			{
			}
			UserSettings instance;
			for (;;)
			{
				instance = UserSettings.Instance;
				num = (short)962134034;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int dataFormat;
					string text;
					switch (num2)
					{
					case 0:
						if (string.IsNullOrWhiteSpace(defaultExt))
						{
							num = (short)1824653321;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_135;
					case 1:
						dataFormat = 2;
						num = (short)298778627;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 7:
					case 10:
					case 24:
						goto IL_4F2;
					case 3:
					case 16:
					case 30:
					{
						SaveSParamFileDialog saveSParamFileDialog = new SaveSParamFileDialog();
						saveSParamFileDialog.Title = title;
						saveSParamFileDialog.InitialDir = text;
						saveSParamFileDialog.DefaultExt = defaultExt;
						saveSParamFileDialog.Filter = filter;
						saveSParamFileDialog.FileName = defaultName;
						saveSParamFileDialog.DataFormat = dataFormat;
						num = (short)1524957215;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (string.IsNullOrWhiteSpace(defaultName))
						{
							num = (short)407633949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_11E;
					case 5:
						title = "Save File";
						num = (short)2109145096;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!string.IsNullOrWhiteSpace(text))
						{
							num = (short)190775328;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_163;
					case 8:
						goto IL_236;
					case 9:
						defaultExt = "*.*";
						num = (short)331481113;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						int dataFormat2;
						switch (dataFormat2)
						{
						case 0:
							dataFmt = FDYDataFormats.RI;
							num = (short)564264967;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							dataFmt = FDYDataFormats.DB;
							num = (short)1763115032;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							dataFmt = FDYDataFormats.MA;
							num = (short)2146959362;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)545980435;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						if (dataFmt == FDYDataFormats.DB)
						{
							num = (short)2074869781;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)979894286;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						filter = "All Files (*.*)|*.*";
						num = (short)1700528155;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						if (dataFmt == FDYDataFormats.MA)
						{
							num = (short)1417740289;
							num2 = (int)((IntPtr)num);
							continue;
						}
						dataFormat = 0;
						num = (short)1027538960;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (string.IsNullOrWhiteSpace(filter))
						{
							num = (short)493682701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F4;
					case 17:
						if (!Directory.Exists(text))
						{
							num = (short)427425814;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14C;
					case 18:
						if (string.IsNullOrWhiteSpace(title))
						{
							num = (short)1630208005;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_236;
					case 19:
						num = (short)938344468;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
					{
						num = (short)192704745;
						short num3 = num;
						num = (short)1140355305;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_10D;
						default:
							num = (short)1249968128;
							if (num == 0)
							{
							}
							dataFmt = FDYDataFormats.RI;
							num = (short)549191690;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 21:
						dataFormat = 1;
						num = (short)2088173568;
						num = (short)2098069534;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_163;
					case 23:
						goto IL_14C;
					case 25:
						goto IL_135;
					case 26:
						goto IL_10D;
					case 27:
						goto IL_F4;
					case 28:
					{
						SaveSParamFileDialog saveSParamFileDialog;
						fileName = saveSParamFileDialog.FileName;
						int dataFormat2 = saveSParamFileDialog.DataFormat;
						num = (short)231014411;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						defaultName = "fixture";
						num = (short)1724776474;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						SaveSParamFileDialog saveSParamFileDialog;
						if (saveSParamFileDialog.ShowDialog(this.GetWin32Window().Handle) == System.Windows.Forms.DialogResult.OK)
						{
							num = (short)534839324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_50C;
					}
					case 32:
						num = (short)333250577;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_F4:
					dataFormat = 0;
					num = (short)1746665484;
					num2 = (int)((IntPtr)num);
					continue;
					IL_11E:
					num = (short)1442643968;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10D:
					num = (short)1714749441;
					if (num == 0)
					{
						goto IL_11E;
					}
					goto IL_11E;
					IL_135:
					num = (short)900333583;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14C:
					num = (short)147849220;
					num2 = (int)((IntPtr)num);
					continue;
					IL_163:
					text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
					num = (short)1332871191;
					num2 = (int)((IntPtr)num);
					continue;
					IL_236:
					text = instance.MeasureStandards.InitialDir;
					num = (short)1189675014;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_4F2:
			instance.MeasureStandards.InitialDir = Path.GetDirectoryName(fileName);
			instance.Flush();
			return;
			IL_50C:
			fileName = string.Empty;
			dataFmt = FDYDataFormats.RI;
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0011CA50 File Offset: 0x0011AC50
		private void Button_AFRCfg_Click(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)1469054977;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.theAFR.Fencing)
						{
							num = (short)886505475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CA;
					case 1:
						num = (short)438435840;
						break;
					case 2:
					{
						num = (short)1540217890;
						short num3 = num;
						num = (short)2060246050;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)201129984;
							if (num == 0)
							{
							}
							num = (short)1235025920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						goto IL_ED;
					}
					if (!this.theAFR.IsRunningOnPNA)
					{
						goto IL_CA;
					}
					num = (short)934871042;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_CA:
			new MainWindow(this.theAFR.IsRunningOnPNA)
			{
				Owner = Window.GetWindow(this)
			}.ShowDialog();
			return;
			IL_ED:
			num = (short)762380289;
			if (num == 0)
			{
			}
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0011CB5C File Offset: 0x0011AD5C
		private void BtnUserPreset_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1105150841;
			short num2 = num;
			num = (short)680346489;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_11F:
				num = (short)1176305668;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)692453376;
				if (num == 0)
				{
				}
				num = (short)596901889;
				if (num == 0)
				{
				}
				num = (short)144179201;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
					num = (short)1370619904;
					break;
				case 2:
					goto IL_112;
				case 3:
					num = (short)1824915458;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
					IL_69:
					this._wndUserPreset = new WndUserPreset(this);
					this._wndUserPreset.Left = base.Left - this._wndUserPreset.Width;
					this._wndUserPreset.Top = base.Top;
					this._wndUserPreset.Show();
					num = (short)1366163456;
					num3 = (int)((IntPtr)num);
					continue;
				}
				if (this._wndUserPreset == null)
				{
					goto IL_69;
				}
				num = (short)1552154627;
				num3 = (int)((IntPtr)num);
			}
			IL_112:
			if (!this._wndUserPreset.IsVisible)
			{
				goto IL_11F;
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0011CC9C File Offset: 0x0011AE9C
		public void LoadSettingsFromPresetFile(string filePath)
		{
			short num = (short)636551169;
			if (num == 0)
			{
			}
			num = (short)1019485616;
			short num2 = num;
			num = (short)329588144;
			switch (num2 == num)
			{
			default:
				num = (short)1511194624;
				break;
			case true:
				break;
			}
			num = (short)1377435648;
			if (num == 0)
			{
			}
			AFRUserPreset.Instance.LoadDocFromFile(filePath);
			this.tab1.LoadUserPresetSettings();
			this.tab2.LoadUserPresetSettings();
			this.tab4.LoadUserPresetSettings();
			this.tab5.LoadUserPresetSettings();
			UserSettings instance = UserSettings.Instance;
			instance.Tweaks.LoadUserPresetSettings(instance);
			this.SelectTab(2);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0011CD58 File Offset: 0x0011AF58
		private void UpdateTabState()
		{
			short num = (short)2018836481;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1513750528;
				switch (num2)
				{
				case 0:
					if (this.theAFR == null)
					{
						num = (short)2089222146;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1502347268;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					goto IL_F7;
				case 2:
					goto IL_17D;
				case 3:
					num = (short)2102198279;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					break;
				case 5:
				{
					if (!this.theAFR.UseStdFixturedDut)
					{
						num = (short)31784968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1876701760;
					short num3 = num;
					num = (short)269431360;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_C1;
					}
					goto Block_3;
				}
				case 6:
					num = (short)2069757952;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (!this.theAFR.UseAnyReflectStd)
					{
						num = (short)1202389001;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1AD;
				case 8:
					goto IL_1AD;
				case 9:
					num = (short)2068840453;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_F7;
				}
				IL_C1:
				if (!this.theAFR.IsMultiFixturesCharacterization)
				{
					num = (short)408813571;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_1AD;
				IL_F7:
				if (this.tabItem_5 == null)
				{
					return;
				}
				num = (short)138870790;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			goto IL_18F;
			IL_17D:
			num = (short)1843658753;
			if (num == 0)
			{
			}
			return;
			IL_18F:
			num = (short)491388928;
			if (num == 0)
			{
			}
			this.tabItem_5.IsEnabled = true;
			return;
			IL_1AD:
			this.tabItem_5.IsEnabled = false;
		}

		// Token: 0x040007EA RID: 2026
		private WndUserPreset _wndUserPreset;

		// Token: 0x040007EB RID: 2027
		private string helpFilePath = string.Empty;

		// Token: 0x040007EC RID: 2028
		private bool CloseConfirmed;

		// Token: 0x040007ED RID: 2029
		private double wndWidth = 840.0;

		// Token: 0x040007EE RID: 2030
		private double wndHeight = 580.0;
	}
}
