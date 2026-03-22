using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E4 RID: 228
	[ComVisible(false)]
	public partial class UCtrlMeasureStd : UserControl
	{
		// Token: 0x06000EFD RID: 3837 RVA: 0x00002838 File Offset: 0x00000A38
		public UCtrlMeasureStd(AutoFixtureRemoval autoFixtureRemoval_0, FixtureNames fixName, StandardTypes stdType)
		{
			this.theAFR = autoFixtureRemoval_0;
			this._fixtureName = fixName;
			this._standardType = stdType;
			this.InitializeComponent();
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000EFE RID: 3838 RVA: 0x000F0CD8 File Offset: 0x000EEED8
		// (remove) Token: 0x06000EFF RID: 3839 RVA: 0x000F0D50 File Offset: 0x000EEF50
		public event RoutedEventHandler LoadStdClick
		{
			add
			{
				short num = (short)85065728;
				num = (short)2074292958;
				short num2 = num;
				num = (short)115749598;
				switch (num2 == num)
				{
				default:
					num = (short)328531968;
					if (num == 0)
					{
					}
					num = (short)1453785089;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlMeasureStd.LoadStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)1684602880;
				num = (short)1094081477;
				short num2 = num;
				num = (short)1430346693;
				switch (num2 == num)
				{
				default:
					num = (short)1332609024;
					if (num == 0)
					{
					}
					num = (short)903806977;
					if (num == 0)
					{
					}
					base.RemoveHandler(UCtrlMeasureStd.LoadStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x000F0DC8 File Offset: 0x000EEFC8
		public ICommand CmdLoadStdClick
		{
			get
			{
				short num = (short)1516075650;
				short num2 = num;
				num = (short)1633974914;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_3A;
				default:
					num = (short)168493056;
					goto IL_3A;
				}
				int num3;
				for (;;)
				{
					IL_B2:
					switch (num3)
					{
					case 1:
						this._cmdLoadStdClick = new DelegateCommand(delegate(object object_0)
						{
							short num4 = (short)894500864;
							num4 = (short)1924349754;
							short num5 = num4;
							num4 = (short)129384250;
							switch (num5 == num4)
							{
							default:
								num4 = (short)812122113;
								if (num4 == 0)
								{
								}
								num4 = (short)614072320;
								if (num4 == 0)
								{
								}
								base.RaiseEvent(new RoutedEventArgs(UCtrlMeasureStd.LoadStdClickEvent));
								return;
							}
						});
						num = (short)1595277314;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_C6;
					}
					if (this._cmdLoadStdClick != null)
					{
						break;
					}
					num = (short)1288372225;
					num3 = (int)((IntPtr)num);
				}
				IL_C6:
				return this._cmdLoadStdClick;
				IL_3A:
				num = (short)1373437952;
				if (num == 0)
				{
				}
				num = (short)1082654721;
				if (num == 0)
				{
				}
				num = (short)735379456;
				num3 = (int)((IntPtr)num);
				goto IL_B2;
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000F01 RID: 3841 RVA: 0x000F0EA4 File Offset: 0x000EF0A4
		// (remove) Token: 0x06000F02 RID: 3842 RVA: 0x000F0F1C File Offset: 0x000EF11C
		public event RoutedEventHandler MeasureStdClick
		{
			add
			{
				short num = (short)722927616;
				num = (short)1248759675;
				short num2 = num;
				num = (short)1359777659;
				switch (num2 == num)
				{
				default:
					num = (short)1112408064;
					if (num == 0)
					{
					}
					num = (short)1752301569;
					if (num == 0)
					{
					}
					base.AddHandler(UCtrlMeasureStd.MeasureStdClickEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)569245696;
				num = (short)88392076;
				short num2 = num;
				num = (short)1818083724;
				switch (num2 == num)
				{
				default:
					num = (short)1849425921;
					if (num == 0)
					{
					}
					num = (short)1242169344;
					if (num == 0)
					{
					}
					base.RemoveHandler(UCtrlMeasureStd.MeasureStdClickEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x000F0F94 File Offset: 0x000EF194
		public ICommand CmdMeasureStdClick
		{
			get
			{
				short num = (short)772079617;
				if (num == 0)
				{
				}
				num = (short)710803456;
				num = (short)434857505;
				short num2 = num;
				num = (short)913008161;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1030488064;
					if (num == 0)
					{
					}
					num = (short)633012224;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 1:
						this._cmdMeasureStdClick = new DelegateCommand(delegate(object object_0)
						{
							short num4 = (short)34865152;
							num4 = (short)1886447141;
							short num5 = num4;
							num4 = (short)1989010981;
							switch (num5 == num4)
							{
							default:
								num4 = (short)142147585;
								if (num4 == 0)
								{
								}
								num4 = (short)858980352;
								if (num4 == 0)
								{
								}
								base.RaiseEvent(new RoutedEventArgs(UCtrlMeasureStd.MeasureStdClickEvent));
								return;
							}
						});
						num = (short)11075586;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_C6;
					}
					if (this._cmdMeasureStdClick != null)
					{
						break;
					}
					num = (short)666697729;
					num3 = (int)((IntPtr)num);
				}
				IL_C6:
				return this._cmdMeasureStdClick;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x000F1070 File Offset: 0x000EF270
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)2080309248;
				num = (short)828104976;
				short num2 = num;
				num = (short)117235984;
				switch (num2 == num)
				{
				default:
					num = (short)1951924225;
					if (num == 0)
					{
					}
					num = (short)495517696;
					if (num == 0)
					{
					}
					return this._fixtureName;
				}
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x000F10E0 File Offset: 0x000EF2E0
		public StandardTypes StandardType
		{
			get
			{
				short num = (short)618528768;
				num = (short)1196862332;
				short num2 = num;
				num = (short)934587260;
				switch (num2 == num)
				{
				default:
					num = (short)1919877120;
					if (num == 0)
					{
					}
					num = (short)1675427841;
					if (num == 0)
					{
					}
					return this._standardType;
				}
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x000F1150 File Offset: 0x000EF350
		public bool IsOpen
		{
			get
			{
				while (this._standardType == StandardTypes.StdOpen)
				{
					short num = (short)733227571;
					short num2 = num;
					num = (short)1770007091;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1592918016;
						if (num == 0)
						{
						}
						num = (short)394592256;
						num = (short)296353793;
						if (num == 0)
						{
						}
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x000F11C8 File Offset: 0x000EF3C8
		public bool IsShort
		{
			get
			{
				while (this._standardType == StandardTypes.StdShort)
				{
					short num = (short)1968114249;
					short num2 = num;
					num = (short)161811017;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)526516225;
						if (num == 0)
						{
						}
						num = (short)1005387776;
						num = (short)303366144;
						if (num == 0)
						{
						}
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x000F1240 File Offset: 0x000EF440
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x000F12B0 File Offset: 0x000EF4B0
		public bool IsSingleEnded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1550188544;
				num = (short)1553431054;
				short num2 = num;
				num = (short)703625742;
				switch (num2 == num)
				{
				default:
					num = (short)899809281;
					if (num == 0)
					{
					}
					num = (short)443023360;
					if (num == 0)
					{
					}
					return this.<IsSingleEnded>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)966787072;
				num = (short)594052173;
				short num2 = num;
				num = (short)1068401741;
				switch (num2 == num)
				{
				default:
					num = (short)98959360;
					if (num == 0)
					{
					}
					num = (short)822542337;
					if (num == 0)
					{
					}
					this.<IsSingleEnded>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x000F1320 File Offset: 0x000EF520
		public string HeaderText
		{
			get
			{
				string result;
				for (;;)
				{
					IL_00:
					for (;;)
					{
						short num = (short)1186463744;
						string arg = this.FixtureName.ToDisplayName();
						result = string.Empty;
						num = (short)1346306049;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							num = (short)2131258950;
							short num3 = num;
							num = (short)1181904454;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							}
							num = (short)1362755584;
							if (num == 0)
							{
							}
							switch (num2)
							{
							case 0:
								result = string.Format("{0} Open", arg);
								num = (short)978714627;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								if (this.IsOpen)
								{
									num = (short)1969881089;
									if (num == 0)
									{
									}
									num = (short)760086528;
									num2 = (int)((IntPtr)num);
									continue;
								}
								result = string.Format("{0} Short", arg);
								num = (short)1829240834;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
							case 3:
								return result;
							}
							break;
						}
					}
				}
				return result;
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000F142C File Offset: 0x000EF62C
		public void Update()
		{
			short num = (short)520093696;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)555614208;
					goto IL_1A2;
				case 1:
				case 5:
					goto IL_200;
				case 2:
					if (this.FixtureName.IsOnLeftSide())
					{
						num = (short)1579155460;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1977221121;
					if (num == 0)
					{
					}
					this.illusStdFixtureA.Visibility = Visibility.Collapsed;
					this.illusStdFixtureB.Visibility = Visibility.Visible;
					this.illusStdFixtureB.IsSingleEnded = this.IsSingleEnded;
					this.illusStdFixtureB.IsOpen = this.IsOpen;
					this.illusStdFixtureB.IsShort = this.IsShort;
					this.illusStdFixtureB.DisplayName = this.FixtureName.ToDisplayName();
					this.illusStdFixtureB.CorrectLength = true;
					this.illusStdFixtureB.CorrectMatch = true;
					this.illusStdFixtureB.Update();
					num = (short)1556086789;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					num = (short)83766259;
					short num3 = num;
					num = (short)719924211;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					}
					goto Block_1;
				}
				case 4:
					break;
				default:
					goto IL_1A2;
				}
				IL_16:
				this.illusStdFixtureA.Visibility = Visibility.Visible;
				this.illusStdFixtureA.IsSingleEnded = this.IsSingleEnded;
				this.illusStdFixtureA.IsOpen = this.IsOpen;
				this.illusStdFixtureA.IsShort = this.IsShort;
				this.illusStdFixtureA.DisplayName = this.FixtureName.ToDisplayName();
				this.illusStdFixtureA.Update();
				this.illusStdFixtureB.Visibility = Visibility.Collapsed;
				num = (short)466485249;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1A2:
				if (!base.IsInitialized)
				{
					num = (short)1640890371;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)266141698;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)55902208;
			if (num == 0)
			{
			}
			return;
			IL_200:
			this.textboxStdName.Text = this.HeaderText;
			this.UpdateDataState();
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x000F1650 File Offset: 0x000EF850
		public void UpdateDataState()
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)1002176513;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)311951366;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 8:
					case 12:
					case 13:
						num = (short)1113391111;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)955711501;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						num = (short)380948312;
						short num3 = num;
						num = (short)846319448;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)947912704;
							if (num == 0)
							{
							}
							num = (short)1621426187;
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
							this.textboxDataState.Text = string.Empty;
							num = (short)1194524674;
							num2 = (int)((IntPtr)num);
							continue;
						case FixtureStandardDataOption.Loaded:
						{
							FixtureStandard fixtureStandard;
							this.textboxDataState.Text = fixtureStandard.LoadedFilePath;
							num = (short)1614151692;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case FixtureStandardDataOption.Measured:
							this.textboxDataState.Text = "Measured";
							num = (short)2047279112;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)2003304451;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 6:
						if (this.theAFR.Worker.StdCollection != null)
						{
							num = (short)1907687428;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_285;
					case 7:
					{
						FixtureStandard fixtureStandard;
						if (fixtureStandard.DataState == FixtureStandardDataOption.NotSpecified)
						{
							num = (short)1524629514;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_267;
					}
					case 9:
						goto IL_274;
					case 10:
						goto IL_2A2;
					case 11:
					{
						if (!this.theAFR.Worker.StdCollection.Contains(this.FixtureName, this.StandardType))
						{
							num = (short)1461518345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureStandard fixtureStandard = this.theAFR.Worker.StdCollection.Find(this.FixtureName, this.StandardType);
						FixtureStandardDataOption dataState = fixtureStandard.DataState;
						num = (short)2029322245;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					if (this.theAFR.Worker == null)
					{
						goto IL_285;
					}
					num = (short)1240793088;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_267:
			this.imageDataState.Visibility = Visibility.Visible;
			return;
			IL_274:
			num = (short)1650262017;
			if (num == 0)
			{
			}
			IL_285:
			this.textboxDataState.Text = string.Empty;
			this.imageDataState.Visibility = Visibility.Hidden;
			return;
			IL_2A2:
			num = (short)931463168;
			this.imageDataState.Visibility = Visibility.Hidden;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x000F1914 File Offset: 0x000EFB14
		public UserControl CloneIllustration()
		{
			short num;
			for (;;)
			{
				num = (short)1574699009;
				if (num == 0)
				{
				}
				if (!this.FixtureName.IsOnLeftSide())
				{
					goto IL_75;
				}
				num = (short)1456181055;
				short num2 = num;
				num = (short)1349422911;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4F;
				}
			}
			IL_4F:
			num = (short)1680736256;
			num = (short)1022885888;
			if (num == 0)
			{
			}
			return this.illusStdFixtureA.Clone();
			IL_75:
			return this.illusStdFixtureB.Clone();
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000F1B88 File Offset: 0x000EFD88
		// Note: this type is marked as 'beforefieldinit'.
		static UCtrlMeasureStd()
		{
			short num = (short)734003200;
			num = (short)1935285768;
			short num2 = num;
			num = (short)1318460936;
			switch (num2 == num)
			{
			default:
				num = (short)1212219393;
				if (num == 0)
				{
				}
				num = (short)550764544;
				if (num == 0)
				{
				}
				UCtrlMeasureStd.LoadStdClickEvent = EventManager.RegisterRoutedEvent("LoadStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlMeasureStd));
				UCtrlMeasureStd.MeasureStdClickEvent = EventManager.RegisterRoutedEvent("MeasureStdClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlMeasureStd));
				return;
			}
		}

		// Token: 0x040006C0 RID: 1728
		private readonly AutoFixtureRemoval theAFR;

		// Token: 0x040006C1 RID: 1729
		private readonly FixtureNames _fixtureName;

		// Token: 0x040006C2 RID: 1730
		private readonly StandardTypes _standardType;

		// Token: 0x040006C4 RID: 1732
		private ICommand _cmdLoadStdClick;

		// Token: 0x040006C6 RID: 1734
		private ICommand _cmdMeasureStdClick;
	}
}
