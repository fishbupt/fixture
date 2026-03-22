using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E3 RID: 227
	[ComVisible(false)]
	public partial class UCtrlCfgPna2PortsDeembedding : UserControl
	{
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x000EFC8C File Offset: 0x000EDE8C
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x000EFC1C File Offset: 0x000EDE1C
		public AutoFixtureRemoval theAFR
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)2134441985;
				if (num == 0)
				{
				}
				num = (short)1914634240;
				num = (short)1615275654;
				short num2 = num;
				num = (short)599205510;
				switch (num2 == num)
				{
				default:
					num = (short)2059075584;
					if (num == 0)
					{
					}
					return this.<theAFR>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)604243504;
				short num2 = num;
				num = (short)1105266224;
				switch (num2 == num)
				{
				default:
					num = (short)168165376;
					break;
				case true:
					break;
				}
				num = (short)1607925761;
				if (num == 0)
				{
				}
				num = (short)728301568;
				if (num == 0)
				{
				}
				this.<theAFR>k__BackingField = value;
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00002823 File Offset: 0x00000A23
		public UCtrlCfgPna2PortsDeembedding()
		{
			this.InitializeComponent();
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x000EFCFC File Offset: 0x000EDEFC
		public ComboBox ComboBox1
		{
			get
			{
				short num;
				for (;;)
				{
					num = (short)181141506;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_7A;
						case 1:
							goto IL_C7;
						case 3:
							if (this.comboBoxSingPort1.Visibility != Visibility.Visible)
							{
								num = (short)615251969;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_DA;
						}
						if (!base.IsInitialized)
						{
							num = (short)1319501824;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)793051139;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_7A:
					num = (short)2080768000;
					num = (short)459306358;
					short num3 = num;
					num = (short)1101755766;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_B4;
					}
				}
				IL_B4:
				num = (short)518782976;
				if (num == 0)
				{
				}
				return null;
				IL_C7:
				num = (short)1771110401;
				if (num == 0)
				{
				}
				return null;
				IL_DA:
				return this.comboBoxSingPort1;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x000EFDEC File Offset: 0x000EDFEC
		public ComboBox ComboBox2
		{
			get
			{
				short num;
				for (;;)
				{
					num = (short)1998389250;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_8B;
						case 1:
							goto IL_D8;
						case 3:
							if (this.comboBoxSingPort2.Visibility != Visibility.Visible)
							{
								num = (short)642711553;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_DA;
						}
						if (!base.IsInitialized)
						{
							num = (short)2090270720;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1773207553;
							if (num == 0)
							{
							}
							num = (short)117309443;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_8B:
					num = (short)1561067520;
					num = (short)2144956668;
					short num3 = num;
					num = (short)312373500;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_C5;
					}
				}
				IL_C5:
				num = (short)941948928;
				if (num == 0)
				{
				}
				return null;
				IL_D8:
				return null;
				IL_DA:
				return this.comboBoxSingPort2;
			}
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x000EFEDC File Offset: 0x000EE0DC
		private void ComboBox_Port1_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			while (!base.IsInitialized)
			{
				short num = (short)1614975474;
				short num2 = num;
				num = (short)929010162;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)582090753;
					if (num == 0)
					{
					}
					num = (short)1243283456;
					num = (short)2110324736;
					if (num == 0)
					{
					}
					return;
				}
			}
			e.RoutedEvent = UCtrlCfgPna2PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000EFF68 File Offset: 0x000EE168
		private void ComboBox_Port2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)35586049;
				if (num == 0)
				{
				}
				if (base.IsInitialized)
				{
					goto IL_65;
				}
				num = (short)593345886;
				short num2 = num;
				num = (short)1196670302;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4A;
				}
			}
			IL_4A:
			num = (short)1537540096;
			num = (short)1602420736;
			if (num == 0)
			{
			}
			return;
			IL_65:
			e.RoutedEvent = UCtrlCfgPna2PortsDeembedding.PortsSelectionChangedEvent;
			(sender as UIElement).RaiseEvent(e);
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000EEF RID: 3823 RVA: 0x000EFFF4 File Offset: 0x000EE1F4
		// (remove) Token: 0x06000EF0 RID: 3824 RVA: 0x000F006C File Offset: 0x000EE26C
		public event RoutedEventHandler PortsSelectionChanged
		{
			add
			{
				short num = (short)1149894656;
				num = (short)839966942;
				short num2 = num;
				num = (short)1461969118;
				switch (num2 == num)
				{
				default:
					num = (short)875560961;
					if (num == 0)
					{
					}
					num = (short)258015232;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlCfgPna2PortsDeembedding.PortsSelectionChangedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)2022965248;
				num = (short)1198194689;
				if (num == 0)
				{
				}
				num = (short)1529495124;
				short num2 = num;
				num = (short)473513556;
				switch (num2 == num)
				{
				default:
					num = (short)349962240;
					if (num == 0)
					{
					}
					base.RemoveHandler(UCtrlCfgPna2PortsDeembedding.PortsSelectionChangedEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x000F00E4 File Offset: 0x000EE2E4
		public CheckBox CheckBox1
		{
			get
			{
				short num = (short)765488003;
				short num2 = num;
				num = (short)140012419;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)1669595136;
					if (num == 0)
					{
					}
					num = (short)924909569;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_C2;
						case 2:
							num = (short)2016608256;
							if (this.checkBoxApply1.Visibility != Visibility.Visible)
							{
								num = (short)1714356227;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D5;
						case 3:
							goto IL_DC;
						}
						if (!base.IsInitialized)
						{
							num = (short)1447886848;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)2141388802;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_C2:
					num = (short)347996161;
					if (num != 0)
					{
						break;
					}
					break;
					IL_D5:
					return this.checkBoxApply1;
					IL_DC:
					return null;
				}
				}
				return null;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x000F01D0 File Offset: 0x000EE3D0
		public CheckBox CheckBox2
		{
			get
			{
				short num = (short)2090442838;
				short num2 = num;
				num = (short)891920470;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)1034682368;
					if (num == 0)
					{
					}
					num = (short)1626996737;
					if (num == 0)
					{
					}
					num = (short)1982136321;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_DC;
						case 2:
							num = (short)1349844992;
							if (this.checkBoxApply2.Visibility != Visibility.Visible)
							{
								num = (short)865337347;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_D3;
						case 3:
							goto IL_DA;
						}
						if (!base.IsInitialized)
						{
							num = (short)401276928;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)789774338;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_D3:
					return this.checkBoxApply2;
					IL_DA:
					return null;
				}
				}
				IL_DC:
				return null;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x000F02BC File Offset: 0x000EE4BC
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x000F032C File Offset: 0x000EE52C
		public FixtureNames FixtureAName
		{
			private get
			{
				short num = (short)1453916160;
				num = (short)1191247873;
				if (num == 0)
				{
				}
				num = (short)228609194;
				short num2 = num;
				num = (short)1133530282;
				switch (num2 == num)
				{
				default:
					num = (short)1711407104;
					if (num == 0)
					{
					}
					return this._fixtureAName;
				}
			}
			set
			{
				short num = (short)1564934144;
				num = (short)1059119762;
				short num2 = num;
				num = (short)1233379986;
				switch (num2 == num)
				{
				default:
					num = (short)2067202049;
					if (num == 0)
					{
					}
					num = (short)1444085760;
					if (num == 0)
					{
					}
					this._fixtureAName = value;
					return;
				}
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x000F039C File Offset: 0x000EE59C
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x000F040C File Offset: 0x000EE60C
		public FixtureNames FixtureBName
		{
			private get
			{
				short num = (short)621543424;
				num = (short)938868737;
				if (num == 0)
				{
				}
				num = (short)2059960775;
				short num2 = num;
				num = (short)1900249543;
				switch (num2 == num)
				{
				default:
					num = (short)561512448;
					if (num == 0)
					{
					}
					return this._fixtureBName;
				}
			}
			set
			{
				short num = (short)1400635392;
				num = (short)1500832016;
				short num2 = num;
				num = (short)30466320;
				switch (num2 == num)
				{
				default:
					num = (short)1277886465;
					if (num == 0)
					{
					}
					num = (short)1044840448;
					if (num == 0)
					{
					}
					this._fixtureBName = value;
					return;
				}
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000F047C File Offset: 0x000EE67C
		public void Update()
		{
			short num = (short)1626144770;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1862788969;
				short num3 = num;
				num = (short)1295116137;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_5B;
				default:
					num = (short)100007936;
					goto IL_5B;
				}
				IL_16:
				num = (short)1500381185;
				if (num == 0)
				{
				}
				if (!base.IsInitialized)
				{
					num = (short)799080449;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)459538432;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5B:
				num = (short)731709440;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					if (this.theAFR == null)
					{
						num = (short)5767174;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1659043843;
						num2 = (int)((IntPtr)num);
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_16;
				case 3:
					if (this.theAFR.IsOnlyOneFixture)
					{
						num = (short)646053895;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.comboBoxSingPort2.Visibility = Visibility.Visible;
						this.checkBoxApply2.Visibility = Visibility.Visible;
						num = (short)1828847620;
						num2 = (int)((IntPtr)num);
					}
					break;
				case 4:
				case 5:
					goto IL_180;
				case 6:
					return;
				case 7:
					this.comboBoxSingPort2.Visibility = Visibility.Collapsed;
					this.checkBoxApply2.Visibility = Visibility.Collapsed;
					num = (short)706936837;
					num2 = (int)((IntPtr)num);
					break;
				default:
					goto IL_16;
				}
			}
			return;
			IL_180:
			this.illus.IsSingleEnded = this.theAFR.IsSingleEnded;
			this.illus.IsOnePort = this.theAFR.IsOnlyOneFixture;
			this.illus.CorrectMatch = this.theAFR.CorrectMatch;
			this.illus.CorrectLength = this.theAFR.CorrectLength;
			this.illus.FixtureAName = this.FixtureAName;
			this.illus.FixtureBName = this.FixtureBName;
			this.illus.Update();
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000F0690 File Offset: 0x000EE890
		public DeembedPorts Get_Deembedding_PortsCfg()
		{
			short num = (short)1797849091;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 1:
					goto IL_359;
				case 2:
				{
					if (this.checkBoxApply2.Visibility == Visibility.Visible)
					{
						goto IL_2B0;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 3:
					goto IL_2D1;
				case 4:
					num = (short)1998127104;
					break;
				case 5:
				{
					num = (short)393519258;
					short num3 = num;
					num = (short)222011546;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2B0;
					default:
						num = (short)1405747200;
						if (num == 0)
						{
						}
						if (this.comboBoxSingPort1.Visibility == Visibility.Visible)
						{
							num = (short)373358607;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 6:
				{
					if (!this.theAFR.IsOnlyOneFixture)
					{
						num = (short)37879816;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 7:
					num = (short)429719557;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					num = (short)1691353090;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					if (this.comboBoxSingPort2.Visibility == Visibility.Visible)
					{
						num = (short)1369899020;
						num2 = (int)((IntPtr)num);
						continue;
					}
					DeembedPorts deembedPorts;
					return deembedPorts;
				}
				case 10:
					num = (short)1709178881;
					if (num == 0)
					{
					}
					num = (short)2086928393;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_35D;
				case 12:
				{
					DeembedPorts deembedPorts;
					deembedPorts.Enable2 = this.checkBoxApply2.IsChecked.GetValueOrDefault();
					deembedPorts.Pna2ndPort = (short)((int)this.comboBoxSingPort2.SelectedValue);
					deembedPorts.Network2FixtureName = this.FixtureBName;
					deembedPorts.Network2FilePath = this.theAFR.Worker.GetTemporaryFilePathOf(this.FixtureBName, "");
					num = (short)1848246272;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 13:
				{
					if (this.theAFR.Worker == null)
					{
						num = (short)1751056395;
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
					num = (short)1165754382;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 14:
					if (this.checkBoxApply1.Visibility == Visibility.Visible)
					{
						num = (short)2007171079;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 15:
				{
					DeembedPorts deembedPorts;
					deembedPorts.Enable1 = this.checkBoxApply1.IsChecked.GetValueOrDefault();
					deembedPorts.Pna1stPort = (short)((int)this.comboBoxSingPort1.SelectedValue);
					deembedPorts.Network1FixtureName = this.FixtureAName;
					deembedPorts.Network1FilePath = this.theAFR.Worker.GetTemporaryFilePathOf(this.FixtureAName, "");
					num = (short)270729220;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_2D1;
				}
				num = (short)869597190;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2B0:
				num = (short)924057610;
				num2 = (int)((IntPtr)num);
				continue;
				IL_2D1:
				if (!base.IsInitialized)
				{
					num = (short)124321793;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1333461005;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_359:
			return null;
			IL_35D:
			return null;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000F0C48 File Offset: 0x000EEE48
		// Note: this type is marked as 'beforefieldinit'.
		static UCtrlCfgPna2PortsDeembedding()
		{
			short num = (short)1451556864;
			num = (short)637201818;
			short num2 = num;
			num = (short)1700326810;
			switch (num2 == num)
			{
			default:
				num = (short)1541341184;
				if (num == 0)
				{
				}
				num = (short)928055297;
				if (num == 0)
				{
				}
				UCtrlCfgPna2PortsDeembedding.PortsSelectionChangedEvent = EventManager.RegisterRoutedEvent("PortsSelectionChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlCfgPna2PortsDeembedding));
				return;
			}
		}

		// Token: 0x040006B8 RID: 1720
		private FixtureNames _fixtureAName;

		// Token: 0x040006B9 RID: 1721
		private FixtureNames _fixtureBName = FixtureNames.FixtureB;
	}
}
