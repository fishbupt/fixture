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
	// Token: 0x020000E7 RID: 231
	[ComVisible(false)]
	public partial class UCtrlSelectStd : UserControl
	{
		// Token: 0x06000F38 RID: 3896 RVA: 0x000028A7 File Offset: 0x00000AA7
		public UCtrlSelectStd(FixtureNames fixName)
		{
			this._fixtureName = fixName;
			this.InitializeComponent();
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x000F4004 File Offset: 0x000F2204
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x000F4080 File Offset: 0x000F2280
		public bool UseOpenStd
		{
			get
			{
				short num = (short)588430589;
				short num2 = num;
				num = (short)978369789;
				switch (num2 == num)
				{
				default:
					num = (short)1386872833;
					if (num == 0)
					{
					}
					num = (short)1014824960;
					if (num == 0)
					{
					}
					num = (short)298385408;
					return (bool)base.GetValue(UCtrlSelectStd.UseOpenStdProperty);
				}
			}
			set
			{
				short num = (short)1689217709;
				short num2 = num;
				num = (short)1852861101;
				switch (num2 == num)
				{
				default:
					num = (short)13172737;
					if (num == 0)
					{
					}
					num = (short)712507392;
					if (num == 0)
					{
					}
					num = (short)354484224;
					base.SetValue(UCtrlSelectStd.UseOpenStdProperty, value);
					return;
				}
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x000F40FC File Offset: 0x000F22FC
		public ICommand CmdUseOpenStd
		{
			get
			{
				short num = (short)1821268835;
				short num2 = num;
				num = (short)698440547;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_BC:
					if (this._cmdUseOpenStd != null)
					{
						goto IL_C4;
					}
					num = (short)496566272;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1334771713;
					if (num == 0)
					{
					}
					num = (short)585498624;
					if (num == 0)
					{
					}
					num = (short)617086976;
					num = (short)1623588865;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this._cmdUseOpenStd = new DelegateCommand(delegate(object object_0)
						{
							for (;;)
							{
								for (;;)
								{
									short num4 = (short)1507000321;
									if (num4 != 0)
									{
									}
									bool flag = (bool)object_0;
									num4 = (short)87162883;
									int num5 = (int)((IntPtr)num4);
									for (;;)
									{
										switch (num5)
										{
										case 0:
										{
											num4 = (short)1535502733;
											short num6 = num4;
											num4 = (short)103410061;
											switch ((num6 == num4) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												num4 = (short)1831403520;
												if (num4 == 0)
												{
												}
												base.RaiseEvent(new RoutedEventArgs(UCtrlSelectStd.UseOpenStdUncheckedEvent));
												num4 = (short)925171712;
												num4 = (short)715522050;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											break;
										}
										case 1:
											goto IL_107;
										case 2:
											return;
										case 3:
											if (flag)
											{
												num4 = (short)943652865;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											num4 = (short)2000814084;
											num5 = (int)((IntPtr)num4);
											continue;
										case 4:
											if (!flag)
											{
												num4 = (short)1201733632;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											return;
										}
										break;
									}
								}
							}
							IL_107:
							base.RaiseEvent(new RoutedEventArgs(UCtrlSelectStd.UseOpenStdCheckedEvent));
						});
						num = (short)2036662274;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_BC;
					case 2:
						goto IL_C4;
					}
				}
				IL_C4:
				return this._cmdUseOpenStd;
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000F3C RID: 3900 RVA: 0x000F41D4 File Offset: 0x000F23D4
		// (remove) Token: 0x06000F3D RID: 3901 RVA: 0x000F424C File Offset: 0x000F244C
		public event RoutedEventHandler UseOpenStdChecked
		{
			add
			{
				short num = (short)761361833;
				short num2 = num;
				num = (short)1141601705;
				switch (num2 == num)
				{
				default:
					num = (short)1847853057;
					if (num == 0)
					{
					}
					num = (short)840237056;
					if (num == 0)
					{
					}
					num = (short)2090270720;
					base.AddHandler(UCtrlSelectStd.UseOpenStdCheckedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)1830617089;
				if (num == 0)
				{
				}
				num = (short)1141143104;
				short num2 = num;
				num = (short)1624405568;
				switch (num2 == num)
				{
				default:
					num = (short)916586496;
					if (num == 0)
					{
					}
					num = (short)2025193472;
					base.RemoveHandler(UCtrlSelectStd.UseOpenStdCheckedEvent, value);
					return;
				}
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000F3E RID: 3902 RVA: 0x000F42C4 File Offset: 0x000F24C4
		// (remove) Token: 0x06000F3F RID: 3903 RVA: 0x000F433C File Offset: 0x000F253C
		public event RoutedEventHandler UseOpenStdUnchecked
		{
			add
			{
				short num = (short)722147000;
				short num2 = num;
				num = (short)1759123128;
				switch (num2 == num)
				{
				default:
					num = (short)1463156737;
					if (num == 0)
					{
					}
					num = (short)614137856;
					if (num == 0)
					{
					}
					num = (short)1979908096;
					base.AddHandler(UCtrlSelectStd.UseOpenStdUncheckedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)1728028278;
				short num2 = num;
				num = (short)2103811702;
				switch (num2 == num)
				{
				default:
					num = (short)2058223617;
					if (num == 0)
					{
					}
					num = (short)432668672;
					if (num == 0)
					{
					}
					num = (short)649854976;
					base.RemoveHandler(UCtrlSelectStd.UseOpenStdUncheckedEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x000F43B4 File Offset: 0x000F25B4
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x000F4430 File Offset: 0x000F2630
		public bool UseShortStd
		{
			get
			{
				short num = (short)847926246;
				short num2 = num;
				num = (short)297358310;
				switch (num2 == num)
				{
				default:
					num = (short)799866881;
					if (num == 0)
					{
					}
					num = (short)1901068288;
					if (num == 0)
					{
					}
					num = (short)411238400;
					return (bool)base.GetValue(UCtrlSelectStd.UseShortStdProperty);
				}
			}
			set
			{
				short num = (short)1093912390;
				short num2 = num;
				num = (short)430819142;
				switch (num2 == num)
				{
				default:
					num = (short)549781504;
					if (num == 0)
					{
					}
					num = (short)1620901889;
					if (num == 0)
					{
					}
					num = (short)1240793088;
					base.SetValue(UCtrlSelectStd.UseShortStdProperty, value);
					return;
				}
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x000F44AC File Offset: 0x000F26AC
		public ICommand CmdUseShortStd
		{
			get
			{
				short num = (short)758875479;
				short num2 = num;
				num = (short)1105036631;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_BC:
					if (this._cmdUseShortStd != null)
					{
						goto IL_C4;
					}
					num = (short)1410531328;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)144572417;
					if (num == 0)
					{
					}
					num = (short)2065170432;
					if (num == 0)
					{
					}
					num = (short)254476288;
					num = (short)1496580097;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this._cmdUseShortStd = new DelegateCommand(delegate(object object_0)
						{
							for (;;)
							{
								for (;;)
								{
									bool flag = (bool)object_0;
									short num4 = (short)1260060675;
									int num5 = (int)((IntPtr)num4);
									for (;;)
									{
										switch (num5)
										{
										case 0:
										{
											num4 = (short)1073376187;
											short num6 = num4;
											num4 = (short)1599957947;
											switch ((num6 == num4) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												num4 = (short)1949892609;
												if (num4 == 0)
												{
												}
												num4 = (short)1367867392;
												if (num4 == 0)
												{
												}
												base.RaiseEvent(new RoutedEventArgs(UCtrlSelectStd.UseShortStdUncheckedEvent));
												num4 = (short)2017656832;
												num4 = (short)1627455490;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											break;
										}
										case 1:
											goto IL_FF;
										case 2:
											return;
										case 3:
											if (flag)
											{
												num4 = (short)1204289537;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											num4 = (short)1716584452;
											num5 = (int)((IntPtr)num4);
											continue;
										case 4:
											if (!flag)
											{
												num4 = (short)1411579904;
												num5 = (int)((IntPtr)num4);
												continue;
											}
											return;
										}
										break;
									}
								}
							}
							IL_FF:
							base.RaiseEvent(new RoutedEventArgs(UCtrlSelectStd.UseShortStdCheckedEvent));
						});
						num = (short)52690946;
						num3 = (int)((IntPtr)num);
						break;
					default:
						goto IL_BC;
					case 2:
						goto IL_C4;
					}
				}
				IL_C4:
				return this._cmdUseShortStd;
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000F43 RID: 3907 RVA: 0x000F4584 File Offset: 0x000F2784
		// (remove) Token: 0x06000F44 RID: 3908 RVA: 0x000F45FC File Offset: 0x000F27FC
		public event RoutedEventHandler UseShortStdChecked
		{
			add
			{
				short num = (short)765779356;
				short num2 = num;
				num = (short)1323490716;
				switch (num2 == num)
				{
				default:
					num = (short)727449601;
					if (num == 0)
					{
					}
					num = (short)1302593536;
					if (num == 0)
					{
					}
					num = (short)1139408896;
					base.AddHandler(UCtrlSelectStd.UseShortStdCheckedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)412653311;
				short num2 = num;
				num = (short)1647482623;
				switch (num2 == num)
				{
				default:
					num = (short)1007681537;
					if (num == 0)
					{
					}
					num = (short)2121334784;
					if (num == 0)
					{
					}
					num = (short)1110114304;
					base.RemoveHandler(UCtrlSelectStd.UseShortStdCheckedEvent, value);
					return;
				}
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000F45 RID: 3909 RVA: 0x000F4674 File Offset: 0x000F2874
		// (remove) Token: 0x06000F46 RID: 3910 RVA: 0x000F46EC File Offset: 0x000F28EC
		public event RoutedEventHandler UseShortStdUnchecked
		{
			add
			{
				short num = (short)1372919158;
				short num2 = num;
				num = (short)1743590774;
				switch (num2 == num)
				{
				default:
					num = (short)720961536;
					if (num == 0)
					{
					}
					num = (short)789839873;
					if (num == 0)
					{
					}
					num = (short)3538944;
					base.AddHandler(UCtrlSelectStd.UseShortStdUncheckedEvent, value);
					return;
				}
			}
			remove
			{
				short num = (short)234038510;
				short num2 = num;
				num = (short)1278551278;
				switch (num2 == num)
				{
				default:
					num = (short)538574849;
					if (num == 0)
					{
					}
					num = (short)140115968;
					if (num == 0)
					{
					}
					num = (short)2099904512;
					base.RemoveHandler(UCtrlSelectStd.UseShortStdUncheckedEvent, value);
					return;
				}
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x000F4764 File Offset: 0x000F2964
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)2142954299;
				short num2 = num;
				num = (short)583459643;
				switch (num2 == num)
				{
				default:
					num = (short)641531905;
					if (num == 0)
					{
					}
					num = (short)874184704;
					if (num == 0)
					{
					}
					num = (short)1431961600;
					return this._fixtureName;
				}
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x000F47D4 File Offset: 0x000F29D4
		// (set) Token: 0x06000F49 RID: 3913 RVA: 0x000F4844 File Offset: 0x000F2A44
		public bool IsSingleEnded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1815711878;
				short num2 = num;
				num = (short)501846150;
				switch (num2 == num)
				{
				default:
					num = (short)656998401;
					if (num == 0)
					{
					}
					num = (short)1750794240;
					if (num == 0)
					{
					}
					num = (short)173015040;
					return this.<IsSingleEnded>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)343670934;
				short num2 = num;
				num = (short)2100428950;
				switch (num2 == num)
				{
				default:
					num = (short)344981504;
					if (num == 0)
					{
					}
					num = (short)2094006273;
					if (num == 0)
					{
					}
					num = (short)908918784;
					this.<IsSingleEnded>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000F48B4 File Offset: 0x000F2AB4
		public void Update()
		{
			if (this.FixtureName.IsOnLeftSide())
			{
				short num;
				for (;;)
				{
					num = (short)717946880;
					num = (short)2146238465;
					if (num != 0)
					{
					}
					num = (short)2085220919;
					short num2 = num;
					num = (short)871559735;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				num = (short)215941120;
				if (num == 0)
				{
				}
				this.illusStdFixtureA.Visibility = Visibility.Visible;
				this.illusStdFixtureA.DisplayName = this.FixtureName.ToDisplayName();
				this.illusStdFixtureA.IsSingleEnded = this.IsSingleEnded;
				this.illusStdFixtureA.Update();
				this.illusStdFixtureB.Visibility = Visibility.Collapsed;
				return;
			}
			this.illusStdFixtureA.Visibility = Visibility.Collapsed;
			this.illusStdFixtureB.Visibility = Visibility.Visible;
			this.illusStdFixtureB.DisplayName = this.FixtureName.ToDisplayName();
			this.illusStdFixtureB.IsSingleEnded = this.IsSingleEnded;
			this.illusStdFixtureB.CorrectLength = true;
			this.illusStdFixtureB.CorrectMatch = true;
			this.illusStdFixtureB.Update();
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000F4BF8 File Offset: 0x000F2DF8
		// Note: this type is marked as 'beforefieldinit'.
		static UCtrlSelectStd()
		{
			short num = (short)1831550349;
			short num2 = num;
			num = (short)1039023501;
			switch (num2 == num)
			{
			default:
				num = (short)1927348225;
				if (num == 0)
				{
				}
				num = (short)523763712;
				if (num == 0)
				{
				}
				num = (short)1998061568;
				UCtrlSelectStd.UseOpenStdProperty = DependencyProperty.Register("UseOpenStd", typeof(bool), typeof(UCtrlSelectStd), new FrameworkPropertyMetadata(false)
				{
					BindsTwoWayByDefault = true
				});
				UCtrlSelectStd.UseOpenStdCheckedEvent = EventManager.RegisterRoutedEvent("UseOpenStdChecked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlSelectStd));
				UCtrlSelectStd.UseOpenStdUncheckedEvent = EventManager.RegisterRoutedEvent("UseOpenStdUnchecked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlSelectStd));
				UCtrlSelectStd.UseShortStdProperty = DependencyProperty.Register("UseShortStd", typeof(bool), typeof(UCtrlSelectStd), new FrameworkPropertyMetadata(false)
				{
					BindsTwoWayByDefault = true
				});
				UCtrlSelectStd.UseShortStdCheckedEvent = EventManager.RegisterRoutedEvent("UseShortStdChecked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlSelectStd));
				UCtrlSelectStd.UseShortStdUncheckedEvent = EventManager.RegisterRoutedEvent("UseShortStdUnchecked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(UCtrlSelectStd));
				return;
			}
		}

		// Token: 0x040006FE RID: 1790
		private readonly FixtureNames _fixtureName;

		// Token: 0x040006FF RID: 1791
		public static readonly DependencyProperty UseOpenStdProperty;

		// Token: 0x04000700 RID: 1792
		private ICommand _cmdUseOpenStd;

		// Token: 0x04000703 RID: 1795
		public static readonly DependencyProperty UseShortStdProperty;

		// Token: 0x04000704 RID: 1796
		private ICommand _cmdUseShortStd;
	}
}
