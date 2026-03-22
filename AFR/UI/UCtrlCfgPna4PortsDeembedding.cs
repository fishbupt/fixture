using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E1 RID: 225
	[ComVisible(false)]
	public class UCtrlCfgPna4PortsDeembedding : UserControl, IComponentConnector
	{
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000EC258 File Offset: 0x000EA458
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x000EC1E8 File Offset: 0x000EA3E8
		public AutoFixtureRemoval theAFR
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)1538550205;
				short num2 = num;
				num = (short)974875069;
				switch (num2 == num)
				{
				default:
					num = (short)35782656;
					num = (short)206241793;
					if (num == 0)
					{
					}
					num = (short)488833024;
					if (num == 0)
					{
					}
					return this.<theAFR>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)15687934;
				short num2 = num;
				num = (short)1441095934;
				switch (num2 == num)
				{
				default:
					num = (short)561184768;
					num = (short)1887174656;
					if (num == 0)
					{
					}
					num = (short)922419201;
					if (num == 0)
					{
					}
					this.<theAFR>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000027F5 File Offset: 0x000009F5
		public UCtrlCfgPna4PortsDeembedding()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x000EC2C8 File Offset: 0x000EA4C8
		public ComboBox ComboBox1
		{
			get
			{
				short num = (short)1667301379;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)554106880;
					switch (num2)
					{
					case 0:
						num = (short)91947009;
						if (num == 0)
						{
						}
						if (this.comboBoxDiffPort1.Visibility != Visibility.Visible)
						{
							goto IL_77;
						}
						goto IL_CE;
					case 1:
						goto IL_D5;
					case 2:
					{
						num = (short)696732119;
						short num3 = num;
						num = (short)149572055;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_77;
						}
						goto Block_2;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)1166344194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)350158848;
					num2 = (int)((IntPtr)num);
					continue;
					IL_77:
					num = (short)1819279361;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_D7;
				IL_CE:
				return this.comboBoxDiffPort1;
				IL_D5:
				return null;
				IL_D7:
				num = (short)592773120;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x000EC3C0 File Offset: 0x000EA5C0
		public ComboBox ComboBox2
		{
			get
			{
				short num = (short)678232067;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)403898368;
					switch (num2)
					{
					case 0:
						if (this.comboBoxDiffPort2.Visibility != Visibility.Visible)
						{
							goto IL_88;
						}
						goto IL_CE;
					case 1:
						goto IL_D5;
					case 2:
					{
						num = (short)1238401226;
						short num3 = num;
						num = (short)1628078282;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_88;
						}
						goto Block_2;
					}
					}
					num = (short)1514668033;
					if (num == 0)
					{
					}
					if (!base.IsInitialized)
					{
						num = (short)1232797698;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1204551680;
					num2 = (int)((IntPtr)num);
					continue;
					IL_88:
					num = (short)2075525121;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_D7;
				IL_CE:
				return this.comboBoxDiffPort2;
				IL_D5:
				return null;
				IL_D7:
				num = (short)1082785792;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x000EC4B8 File Offset: 0x000EA6B8
		public ComboBox ComboBox3
		{
			get
			{
				short num = (short)1003225091;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)956366848;
					switch (num2)
					{
					case 0:
						if (this.comboBoxDiffPort3.Visibility != Visibility.Visible)
						{
							goto IL_77;
						}
						goto IL_BD;
					case 1:
						goto IL_D5;
					case 2:
					{
						num = (short)398712685;
						short num3 = num;
						num = (short)556588909;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_77;
						}
						goto Block_2;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)191496194;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2063269888;
					num2 = (int)((IntPtr)num);
					continue;
					IL_77:
					num = (short)1806237697;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_D7;
				IL_BD:
				num = (short)1319829505;
				if (num == 0)
				{
				}
				return this.comboBoxDiffPort3;
				IL_D5:
				return null;
				IL_D7:
				num = (short)1556676608;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x000EC5B0 File Offset: 0x000EA7B0
		public ComboBox ComboBox4
		{
			get
			{
				short num = (short)1812463619;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)504365056;
					switch (num2)
					{
					case 0:
						if (this.comboBoxDiffPort4.Visibility != Visibility.Visible)
						{
							goto IL_77;
						}
						goto IL_BD;
					case 1:
						goto IL_C4;
					case 2:
					{
						num = (short)1712734798;
						short num3 = num;
						num = (short)1800684110;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_77;
						}
						goto Block_2;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)853213186;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1743978496;
					num2 = (int)((IntPtr)num);
					continue;
					IL_77:
					num = (short)226885633;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_D7;
				IL_BD:
				return this.comboBoxDiffPort4;
				IL_C4:
				num = (short)2058092545;
				if (num == 0)
				{
				}
				return null;
				IL_D7:
				num = (short)1475215360;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000EC6A8 File Offset: 0x000EA8A8
		private void ComboBox_Port1_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)173146113;
			if (num == 0)
			{
			}
			if (!base.IsInitialized)
			{
				num = (short)1436878833;
				short num2 = num;
				num = (short)2115831793;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1747451904;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)621150208;
			e.RoutedEvent = UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x000EC734 File Offset: 0x000EA934
		private void ComboBox_Port2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num;
			if (!base.IsInitialized)
			{
				num = (short)738350581;
				short num2 = num;
				num = (short)1500075509;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1594032128;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)1398079489;
			if (num == 0)
			{
			}
			num = (short)354484224;
			e.RoutedEvent = UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000EC7C0 File Offset: 0x000EA9C0
		private void ComboBox_Port3_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num;
			if (!base.IsInitialized)
			{
				num = (short)2066617785;
				short num2 = num;
				num = (short)744494521;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2081882112;
					if (num == 0)
					{
					}
					num = (short)856096769;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)1680801792;
			e.RoutedEvent = UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000EC84C File Offset: 0x000EAA4C
		private void ComboBox_Port4_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num;
			if (!base.IsInitialized)
			{
				num = (short)861533974;
				short num2 = num;
				num = (short)1723725590;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1513553920;
					if (num == 0)
					{
					}
					return;
				}
			}
			num = (short)825163777;
			if (num == 0)
			{
			}
			num = (short)2006253568;
			e.RoutedEvent = UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000EBD RID: 3773 RVA: 0x000EC8D8 File Offset: 0x000EAAD8
		// (remove) Token: 0x06000EBE RID: 3774 RVA: 0x000EC950 File Offset: 0x000EAB50
		public event RoutedEventHandler PortsSelectionChanged
		{
			add
			{
				short num = (short)1646179993;
				short num2 = num;
				num = (short)1674426009;
				switch (num2 == num)
				{
				default:
					num = (short)1911160832;
					num = (short)689504257;
					if (num == 0)
					{
					}
					num = (short)2142109696;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)1501797679;
				short num2 = num;
				num = (short)1855823151;
				switch (num2 == num)
				{
				default:
					num = (short)166395904;
					num = (short)1657602049;
					if (num == 0)
					{
					}
					num = (short)1906704384;
					if (num == 0)
					{
					}
					base.RemoveHandler(UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent, value);
					return;
				}
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x000EC9C8 File Offset: 0x000EABC8
		public CheckBox CheckBox1
		{
			get
			{
				short num = (short)115539971;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1161494528;
					switch (num2)
					{
					case 0:
						if (this.checkBoxApply1.Visibility != Visibility.Visible)
						{
							goto IL_77;
						}
						goto IL_BD;
					case 1:
						goto IL_C4;
					case 2:
					{
						num = (short)838962321;
						short num3 = num;
						num = (short)920685713;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_77;
						}
						goto Block_2;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)1318780930;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)928186368;
					num2 = (int)((IntPtr)num);
					continue;
					IL_77:
					num = (short)1711603713;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_C6;
				IL_BD:
				return this.checkBoxApply1;
				IL_C4:
				return null;
				IL_C6:
				num = (short)1577975809;
				if (num == 0)
				{
				}
				num = (short)1664811008;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x000ECAC0 File Offset: 0x000EACC0
		public CheckBox CheckBox2
		{
			get
			{
				short num = (short)977666051;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1532821504;
					switch (num2)
					{
					case 0:
						if (this.checkBoxApply2.Visibility != Visibility.Visible)
						{
							goto IL_88;
						}
						goto IL_CE;
					case 1:
						goto IL_D5;
					case 2:
					{
						num = (short)365406850;
						short num3 = num;
						num = (short)448309890;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_88;
						}
						goto Block_2;
					}
					}
					if (!base.IsInitialized)
					{
						num = (short)1152319489;
						if (num == 0)
						{
						}
						num = (short)303300610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1898315776;
					num2 = (int)((IntPtr)num);
					continue;
					IL_88:
					num = (short)495976449;
					num2 = (int)((IntPtr)num);
				}
				Block_2:
				goto IL_D7;
				IL_CE:
				return this.checkBoxApply2;
				IL_D5:
				return null;
				IL_D7:
				num = (short)1036517376;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x000ECBB8 File Offset: 0x000EADB8
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x000ECC28 File Offset: 0x000EAE28
		public FixtureNames FixtureAName
		{
			private get
			{
				short num = (short)1680648401;
				short num2 = num;
				num = (short)1753000145;
				switch (num2 == num)
				{
				default:
					num = (short)772079616;
					num = (short)1812332545;
					if (num == 0)
					{
					}
					num = (short)741867520;
					if (num == 0)
					{
					}
					return this._fixtureAName;
				}
			}
			set
			{
				short num = (short)1362034689;
				if (num == 0)
				{
				}
				num = (short)1304287973;
				short num2 = num;
				num = (short)1859508965;
				switch (num2 == num)
				{
				default:
					num = (short)1345519616;
					break;
				case true:
					break;
				}
				num = (short)644349952;
				if (num == 0)
				{
				}
				this._fixtureAName = value;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x000ECC98 File Offset: 0x000EAE98
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x000ECD08 File Offset: 0x000EAF08
		public FixtureNames FixtureBName
		{
			private get
			{
				short num = (short)122290177;
				if (num == 0)
				{
				}
				num = (short)1419228317;
				short num2 = num;
				num = (short)73381021;
				switch (num2 == num)
				{
				default:
					num = (short)211091456;
					break;
				case true:
					break;
				}
				num = (short)205914112;
				if (num == 0)
				{
				}
				return this._fixtureBName;
			}
			set
			{
				short num = (short)341986950;
				short num2 = num;
				num = (short)1555713670;
				switch (num2 == num)
				{
				default:
					num = (short)1307115520;
					num = (short)135659520;
					if (num == 0)
					{
					}
					num = (short)1047003137;
					if (num == 0)
					{
					}
					this._fixtureBName = value;
					return;
				}
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x000ECD78 File Offset: 0x000EAF78
		public void Update()
		{
			short num = (short)900136965;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1275265025;
					if (num == 0)
					{
					}
					this.comboBoxDiffPort2.Visibility = Visibility.Collapsed;
					this.comboBoxDiffPort4.Visibility = Visibility.Collapsed;
					this.checkBoxApply2.Visibility = Visibility.Collapsed;
					num = (short)689045505;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)1433757201;
					short num3 = num;
					num = (short)2134664721;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_7E;
					}
					goto Block_4;
				}
				case 2:
					goto IL_7E;
				case 3:
					return;
				case 4:
					if (this.theAFR == null)
					{
						num = (short)510590979;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)223084546;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					goto IL_199;
				case 7:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1356267527;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1662713860;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7E:
				num = (short)521142272;
				if (this.theAFR.IsOnlyOneFixture)
				{
					num = (short)60293120;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.comboBoxDiffPort2.Visibility = Visibility.Visible;
					this.comboBoxDiffPort4.Visibility = Visibility.Visible;
					this.checkBoxApply2.Visibility = Visibility.Visible;
					num = (short)995098630;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			num = (short)354091008;
			if (num != 0)
			{
			}
			IL_199:
			this.illus.IsSingleEnded = this.theAFR.IsSingleEnded;
			this.illus.IsOnePort = this.theAFR.IsOnlyOneFixture;
			this.illus.CorrectMatch = this.theAFR.CorrectMatch;
			this.illus.CorrectLength = this.theAFR.CorrectLength;
			this.illus.FixtureAName = this.FixtureAName;
			this.illus.FixtureBName = this.FixtureBName;
			this.illus.Update();
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x000ECFA4 File Offset: 0x000EB1A4
		public DeembedPorts Get_Deembedding_PortsCfg()
		{
			short num = (short)441122823;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_40F;
				case 1:
					num = (short)909443087;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					if (this.theAFR.Worker == null)
					{
						num = (short)100466701;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts = new DeembedPorts();
					deembedPorts.Network1FixtureName = FixtureNames.FixtureA;
					deembedPorts.Network2FixtureName = FixtureNames.FixtureB;
					deembedPorts.Enable1 = false;
					deembedPorts.Enable2 = false;
					deembedPorts.Pna1stPort = -1;
					deembedPorts.Pna2ndPort = -1;
					deembedPorts.Pna3rdPort = -1;
					deembedPorts.Pna4thPort = -1;
					num = (short)2082406405;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 3:
					num = (short)1098448914;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
				{
					num = (short)194707457;
					if (num == 0)
					{
					}
					DeembedPorts deembedPorts;
					deembedPorts.Enable2 = this.checkBoxApply2.IsChecked.GetValueOrDefault();
					deembedPorts.Pna2ndPort = (short)((int)this.comboBoxDiffPort2.SelectedValue);
					deembedPorts.Pna4thPort = (short)((int)this.comboBoxDiffPort4.SelectedValue);
					deembedPorts.Network2FixtureName = this.FixtureBName;
					deembedPorts.Network2FilePath = this.theAFR.Worker.GetTemporaryFilePathOf(this.FixtureBName, "");
					num = (short)2115436563;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					num = (short)1390739456;
					if (this.checkBoxApply1.Visibility == Visibility.Visible)
					{
						num = (short)1406926858;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_52;
				case 6:
				{
					DeembedPorts deembedPorts;
					deembedPorts.Enable1 = this.checkBoxApply1.IsChecked.GetValueOrDefault();
					deembedPorts.Pna1stPort = (short)((int)this.comboBoxDiffPort1.SelectedValue);
					deembedPorts.Pna3rdPort = (short)((int)this.comboBoxDiffPort3.SelectedValue);
					deembedPorts.Network1FixtureName = this.FixtureAName;
					deembedPorts.Network1FilePath = this.theAFR.Worker.GetTemporaryFilePathOf(this.FixtureAName, "");
					num = (short)531955728;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 7:
					goto IL_194;
				case 8:
					if (this.comboBoxDiffPort1.Visibility == Visibility.Visible)
					{
						num = (short)2007433225;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_52;
				case 9:
					num = (short)1295974414;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)826933256;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
				{
					if (!this.theAFR.IsOnlyOneFixture)
					{
						num = (short)734003203;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 12:
				{
					if (this.comboBoxDiffPort2.Visibility == Visibility.Visible)
					{
						num = (short)192872449;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 13:
					goto IL_411;
				case 14:
					if (this.comboBoxDiffPort3.Visibility == Visibility.Visible)
					{
						num = (short)1100021766;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_52;
				case 15:
				{
					if (this.comboBoxDiffPort4.Visibility == Visibility.Visible)
					{
						num = (short)1478164484;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 16:
					goto IL_52;
				case 17:
					break;
				case 18:
				{
					if (this.checkBoxApply2.Visibility == Visibility.Visible)
					{
						num = (short)1238499345;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 19:
				{
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				default:
					goto IL_194;
				}
				IL_3C:
				num = (short)535887884;
				num2 = (int)((IntPtr)num);
				continue;
				IL_52:
				num = (short)517155500;
				short num3 = num;
				num = (short)1444096684;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_3C;
				default:
					num = (short)1822687232;
					if (num == 0)
					{
					}
					num = (short)689111051;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_194:
				if (!base.IsInitialized)
				{
					num = (short)1620770816;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1849098242;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_40F:
			return null;
			IL_411:
			return null;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x000ED3C8 File Offset: 0x000EB5C8
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (this._contentLoaded)
			{
				short num = (short)1569853501;
				short num2 = num;
				num = (short)15405117;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_65;
				case 1:
					break;
				default:
					num = (short)573571072;
					break;
				}
				num = (short)402259969;
				if (num == 0)
				{
				}
				num = (short)29491200;
				if (num == 0)
				{
				}
				return;
			}
			IL_65:
			this._contentLoaded = true;
			Uri resourceLocator = new Uri("/AFR;component/ui/uctrcfgpna4portsdeembedding.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x000ED454 File Offset: 0x000EB654
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		internal Delegate _CreateDelegate(Type delegateType, string handler)
		{
			short num = (short)155054082;
			short num2 = num;
			num = (short)2083450882;
			switch (num2 == num)
			{
			default:
				num = (short)552599552;
				break;
			case true:
				break;
			}
			num = (short)909115393;
			if (num == 0)
			{
			}
			num = (short)2140667904;
			if (num == 0)
			{
			}
			return Delegate.CreateDelegate(delegateType, this, handler);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x000ED4C8 File Offset: 0x000EB6C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			short num = (short)1356267521;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_196;
				case 2:
				{
					num = (short)1818482634;
					short num3 = num;
					num = (short)583587786;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_196;
					default:
						num = (short)889847808;
						num = (short)778305536;
						if (num == 0)
						{
						}
						num = (short)1786707968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				switch (connectionId)
				{
				case 1:
					goto IL_C5;
				case 2:
					goto IL_D2;
				case 3:
					goto IL_F6;
				case 4:
					goto IL_11A;
				case 5:
					goto IL_127;
				case 6:
					goto IL_134;
				case 7:
					goto IL_158;
				case 8:
					goto IL_17C;
				case 9:
					goto IL_189;
				default:
					num = (short)496762882;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_C5:
			this.gridDiffPorts13 = (UniformGrid)target;
			return;
			IL_D2:
			this.comboBoxDiffPort1 = (ComboBox)target;
			this.comboBoxDiffPort1.SelectionChanged += this.ComboBox_Port1_SelectionChanged;
			return;
			IL_F6:
			this.comboBoxDiffPort3 = (ComboBox)target;
			this.comboBoxDiffPort3.SelectionChanged += this.ComboBox_Port3_SelectionChanged;
			return;
			IL_11A:
			this.checkBoxApply1 = (CheckBox)target;
			return;
			IL_127:
			this.gridDiffPorts24 = (UniformGrid)target;
			return;
			IL_134:
			this.comboBoxDiffPort2 = (ComboBox)target;
			this.comboBoxDiffPort2.SelectionChanged += this.ComboBox_Port2_SelectionChanged;
			return;
			IL_158:
			this.comboBoxDiffPort4 = (ComboBox)target;
			this.comboBoxDiffPort4.SelectionChanged += this.ComboBox_Port4_SelectionChanged;
			return;
			IL_17C:
			this.checkBoxApply2 = (CheckBox)target;
			return;
			IL_189:
			this.illus = (IllustrationFixturedDut)target;
			return;
			IL_196:
			num = (short)668401665;
			if (num == 0)
			{
			}
			this._contentLoaded = true;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x000ED684 File Offset: 0x000EB884
		// Note: this type is marked as 'beforefieldinit'.
		static UCtrlCfgPna4PortsDeembedding()
		{
			short num = (short)2130807928;
			short num2 = num;
			num = (short)89885816;
			switch (num2 == num)
			{
			default:
				num = (short)817037312;
				break;
			case true:
				break;
			}
			num = (short)2061893633;
			if (num == 0)
			{
			}
			num = (short)573571072;
			if (num == 0)
			{
			}
			UCtrlCfgPna4PortsDeembedding.PortsSelectionChangedEvent = EventManager.RegisterRoutedEvent("PortsSelectionChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlCfgPna4PortsDeembedding));
		}

		// Token: 0x0400068A RID: 1674
		private FixtureNames _fixtureAName;

		// Token: 0x0400068B RID: 1675
		private FixtureNames _fixtureBName = FixtureNames.FixtureB;

		// Token: 0x0400068C RID: 1676
		internal UniformGrid gridDiffPorts13;

		// Token: 0x0400068D RID: 1677
		internal ComboBox comboBoxDiffPort1;

		// Token: 0x0400068E RID: 1678
		internal ComboBox comboBoxDiffPort3;

		// Token: 0x0400068F RID: 1679
		internal CheckBox checkBoxApply1;

		// Token: 0x04000690 RID: 1680
		internal UniformGrid gridDiffPorts24;

		// Token: 0x04000691 RID: 1681
		internal ComboBox comboBoxDiffPort2;

		// Token: 0x04000692 RID: 1682
		internal ComboBox comboBoxDiffPort4;

		// Token: 0x04000693 RID: 1683
		internal CheckBox checkBoxApply2;

		// Token: 0x04000694 RID: 1684
		internal IllustrationFixturedDut illus;

		// Token: 0x04000695 RID: 1685
		private bool _contentLoaded;
	}
}
