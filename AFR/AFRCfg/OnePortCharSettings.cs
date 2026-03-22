using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AFR;

namespace AFRCfg
{
	// Token: 0x0200001B RID: 27
	public class OnePortCharSettings : INotifyPropertyChanged
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000179 RID: 377 RVA: 0x0002A89C File Offset: 0x00028A9C
		// (remove) Token: 0x0600017A RID: 378 RVA: 0x0002A980 File Offset: 0x00028B80
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				short num = (short)731840513;
				if (num != 0)
				{
				}
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)1510277120;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_30;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)1976041474;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_30;
						}
						case 2:
							return;
						}
						break;
						IL_30:
						num = (short)722810343;
						short num3 = num;
						num = (short)1923626471;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1621950464;
							num = (short)1148715008;
							if (num == 0)
							{
							}
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)2063532033;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					short num = (short)1103757312;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)834207745;
							if (num != 0)
							{
								goto IL_20;
							}
							goto IL_20;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)361955330;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20;
						}
						case 2:
							return;
						}
						break;
						IL_20:
						num = (short)1725878372;
						short num3 = num;
						num = (short)336449636;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)2043412480;
							num = (short)859176960;
							if (num == 0)
							{
							}
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)1941438465;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0002AA70 File Offset: 0x00028C70
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)330956800;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_3B;
				case 1:
					break;
				case 2:
					return;
				default:
					goto IL_3B;
				}
				IL_16:
				this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
				num = (short)436142082;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3B:
				if (this.propertyChangedEventHandler_0 == null)
				{
					break;
				}
				num = (short)199710457;
				short num3 = num;
				num = (short)1966429945;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_16;
				default:
					num = (short)1230897153;
					if (num == 0)
					{
					}
					num = (short)1267531776;
					num = (short)1680539648;
					if (num == 0)
					{
					}
					num = (short)1892810753;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0002AB48 File Offset: 0x00028D48
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0002ABB8 File Offset: 0x00028DB8
		public OnePortAfrGatingPositionMode Mode
		{
			get
			{
				short num = (short)1564929257;
				short num2 = num;
				num = (short)577629417;
				switch (num2 == num)
				{
				default:
					num = (short)1069285376;
					break;
				case true:
					break;
				}
				num = (short)338755585;
				if (num == 0)
				{
				}
				num = (short)1777401856;
				if (num == 0)
				{
				}
				return this.onePortAfrGatingPositionMode_0;
			}
			set
			{
				short num = (short)1881464008;
				short num2 = num;
				num = (short)588635336;
				switch (num2 == num)
				{
				default:
					num = (short)440991744;
					break;
				case true:
					break;
				}
				num = (short)1864564737;
				if (num == 0)
				{
				}
				num = (short)586022912;
				if (num == 0)
				{
				}
				this.onePortAfrGatingPositionMode_0 = value;
				this.NotifyPropertyChanged("Mode");
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0002AC34 File Offset: 0x00028E34
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0002ACA4 File Offset: 0x00028EA4
		public double N
		{
			get
			{
				short num = (short)1153475845;
				short num2 = num;
				num = (short)683320581;
				switch (num2 == num)
				{
				default:
					num = (short)932773888;
					break;
				case true:
					break;
				}
				num = (short)1141047296;
				if (num == 0)
				{
				}
				num = (short)8716289;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			set
			{
				short num = (short)1001914369;
				if (num == 0)
				{
				}
				num = (short)736952320;
				num = (short)1086864703;
				short num2 = num;
				num = (short)531316031;
				switch (num2 == num)
				{
				default:
					num = (short)169213952;
					if (num == 0)
					{
					}
					this.double_0 = value;
					this.NotifyPropertyChanged("N");
					return;
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0002AD20 File Offset: 0x00028F20
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0002AD90 File Offset: 0x00028F90
		public double Position1
		{
			get
			{
				short num = (short)691692123;
				short num2 = num;
				num = (short)207970907;
				switch (num2 == num)
				{
				default:
					num = (short)601620480;
					break;
				case true:
					break;
				}
				num = (short)832176128;
				if (num == 0)
				{
				}
				num = (short)1987379201;
				if (num == 0)
				{
				}
				return this.double_1;
			}
			set
			{
				short num = (short)184243036;
				short num2 = num;
				num = (short)1658213212;
				switch (num2 == num)
				{
				default:
					num = (short)891617280;
					break;
				case true:
					break;
				}
				num = (short)1901985793;
				if (num == 0)
				{
				}
				num = (short)2031288320;
				if (num == 0)
				{
				}
				this.double_1 = value;
				this.NotifyPropertyChanged("Position1");
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0002AE0C File Offset: 0x0002900C
		// (set) Token: 0x06000183 RID: 387 RVA: 0x0002AE7C File Offset: 0x0002907C
		public double Position2
		{
			get
			{
				short num = (short)1438580737;
				if (num == 0)
				{
				}
				num = (short)1199243264;
				num = (short)116169760;
				short num2 = num;
				num = (short)1692638240;
				switch (num2 == num)
				{
				default:
					num = (short)248119296;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			set
			{
				short num = (short)536817876;
				short num2 = num;
				num = (short)1700999380;
				switch (num2 == num)
				{
				default:
					num = (short)45416448;
					break;
				case true:
					break;
				}
				num = (short)1949433857;
				if (num == 0)
				{
				}
				num = (short)1250295808;
				if (num == 0)
				{
				}
				this.double_2 = value;
				this.NotifyPropertyChanged("Position2");
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0002AEF8 File Offset: 0x000290F8
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0002AF68 File Offset: 0x00029168
		public double LowFreqFitStart
		{
			get
			{
				short num = (short)1444213639;
				short num2 = num;
				num = (short)498660231;
				switch (num2 == num)
				{
				default:
					num = (short)1171324928;
					break;
				case true:
					break;
				}
				num = (short)728760320;
				if (num == 0)
				{
				}
				num = (short)741277697;
				if (num == 0)
				{
				}
				return this.double_3;
			}
			set
			{
				short num = (short)724773264;
				short num2 = num;
				num = (short)254880144;
				switch (num2 == num)
				{
				default:
					num = (short)935460864;
					break;
				case true:
					break;
				}
				num = (short)935657473;
				if (num == 0)
				{
				}
				num = (short)1820983296;
				if (num == 0)
				{
				}
				this.double_3 = value;
				this.NotifyPropertyChanged("LowFreqFitStart");
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0002AFE4 File Offset: 0x000291E4
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0002B054 File Offset: 0x00029254
		public double LowFreqFitStop
		{
			get
			{
				short num = (short)1482982131;
				short num2 = num;
				num = (short)1794343667;
				switch (num2 == num)
				{
				default:
					num = (short)1153368064;
					break;
				case true:
					break;
				}
				num = (short)2044985344;
				if (num == 0)
				{
				}
				num = (short)989134849;
				if (num == 0)
				{
				}
				return this.double_4;
			}
			set
			{
				short num = (short)418941739;
				short num2 = num;
				num = (short)1737788203;
				switch (num2 == num)
				{
				default:
					num = (short)790036480;
					break;
				case true:
					break;
				}
				num = (short)694681601;
				if (num == 0)
				{
				}
				num = (short)412614656;
				if (num == 0)
				{
				}
				this.double_4 = value;
				this.NotifyPropertyChanged("LowFreqFitStop");
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0002B0D0 File Offset: 0x000292D0
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0002B140 File Offset: 0x00029340
		public double LowFreqMergePt
		{
			get
			{
				short num = (short)667207575;
				short num2 = num;
				num = (short)1240909719;
				switch (num2 == num)
				{
				default:
					num = (short)1163853824;
					break;
				case true:
					break;
				}
				num = (short)1823866880;
				if (num == 0)
				{
				}
				num = (short)232521729;
				if (num == 0)
				{
				}
				return this.double_5;
			}
			set
			{
				short num = (short)1213399041;
				if (num == 0)
				{
				}
				num = (short)1146748928;
				num = (short)1599416307;
				short num2 = num;
				num = (short)2113939443;
				switch (num2 == num)
				{
				default:
					num = (short)1236729856;
					if (num == 0)
					{
					}
					this.double_5 = value;
					this.NotifyPropertyChanged("LowFreqMergePt");
					return;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0002B1BC File Offset: 0x000293BC
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0002B22C File Offset: 0x0002942C
		public double LowFreqMergeSpan
		{
			get
			{
				short num = (short)1830935070;
				short num2 = num;
				num = (short)535747102;
				switch (num2 == num)
				{
				default:
					num = (short)736886784;
					break;
				case true:
					break;
				}
				num = (short)1591279617;
				if (num == 0)
				{
				}
				num = (short)536870912;
				if (num == 0)
				{
				}
				return this.double_6;
			}
			set
			{
				short num = (short)882879663;
				short num2 = num;
				num = (short)1580706991;
				switch (num2 == num)
				{
				default:
					num = (short)1426587648;
					break;
				case true:
					break;
				}
				num = (short)1876361217;
				if (num == 0)
				{
				}
				num = (short)1506344960;
				if (num == 0)
				{
				}
				this.double_6 = value;
				this.NotifyPropertyChanged("LowFreqMergeSpan");
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0002B2A8 File Offset: 0x000294A8
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0002B318 File Offset: 0x00029518
		public double HighFreqFitStart
		{
			get
			{
				short num = (short)137733760;
				short num2 = num;
				num = (short)242263680;
				switch (num2 == num)
				{
				default:
					num = (short)281935872;
					break;
				case true:
					break;
				}
				num = (short)368443393;
				if (num == 0)
				{
				}
				num = (short)1338310656;
				if (num == 0)
				{
				}
				return this.double_7;
			}
			set
			{
				short num = (short)2080112641;
				if (num == 0)
				{
				}
				num = (short)483917824;
				num = (short)1220451307;
				short num2 = num;
				num = (short)1011457003;
				switch (num2 == num)
				{
				default:
					num = (short)185925632;
					if (num == 0)
					{
					}
					this.double_7 = value;
					this.NotifyPropertyChanged("HighFreqFitStart");
					return;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0002B394 File Offset: 0x00029594
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0002B404 File Offset: 0x00029604
		public double HighFreqFitStop
		{
			get
			{
				short num = (short)1537012968;
				short num2 = num;
				num = (short)1086256360;
				switch (num2 == num)
				{
				default:
					num = (short)1391722496;
					break;
				case true:
					break;
				}
				num = (short)607649793;
				if (num == 0)
				{
				}
				num = (short)1129512960;
				if (num == 0)
				{
				}
				return this.double_8;
			}
			set
			{
				short num = (short)1125515265;
				if (num == 0)
				{
				}
				num = (short)193724416;
				num = (short)365734109;
				short num2 = num;
				num = (short)1062185181;
				switch (num2 == num)
				{
				default:
					num = (short)270467072;
					if (num == 0)
					{
					}
					this.double_8 = value;
					this.NotifyPropertyChanged("HighFreqFitStop");
					return;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0002B480 File Offset: 0x00029680
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0002B4F0 File Offset: 0x000296F0
		public double HighFreqMergePt
		{
			get
			{
				short num = (short)154248586;
				short num2 = num;
				num = (short)983147914;
				switch (num2 == num)
				{
				default:
					num = (short)645332992;
					break;
				case true:
					break;
				}
				num = (short)1071579137;
				if (num == 0)
				{
				}
				num = (short)1876623360;
				if (num == 0)
				{
				}
				return this.double_9;
			}
			set
			{
				short num = (short)817758209;
				if (num == 0)
				{
				}
				num = (short)1350107136;
				num = (short)1638956802;
				short num2 = num;
				num = (short)554925826;
				switch (num2 == num)
				{
				default:
					num = (short)2069299200;
					if (num == 0)
					{
					}
					this.double_9 = value;
					this.NotifyPropertyChanged("HighFreqMergePt");
					return;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0002B56C File Offset: 0x0002976C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0002B5DC File Offset: 0x000297DC
		public double HighFreqMergeSpan
		{
			get
			{
				short num = (short)1822613942;
				short num2 = num;
				num = (short)1869013430;
				switch (num2 == num)
				{
				default:
					num = (short)1142489088;
					break;
				case true:
					break;
				}
				num = (short)504496128;
				if (num == 0)
				{
				}
				num = (short)106496001;
				if (num == 0)
				{
				}
				return this.double_10;
			}
			set
			{
				short num = (short)498760395;
				short num2 = num;
				num = (short)360872651;
				switch (num2 == num)
				{
				default:
					num = (short)1440284672;
					break;
				case true:
					break;
				}
				num = (short)1816395777;
				if (num == 0)
				{
				}
				num = (short)1183842304;
				if (num == 0)
				{
				}
				this.double_10 = value;
				this.NotifyPropertyChanged("HighFreqMergeSpan");
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0002B658 File Offset: 0x00029858
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0002B6C8 File Offset: 0x000298C8
		public double SpikeTolerantParameter
		{
			get
			{
				short num = (short)86439033;
				short num2 = num;
				num = (short)1907553401;
				switch (num2 == num)
				{
				default:
					num = (short)408485888;
					break;
				case true:
					break;
				}
				num = (short)1941569537;
				if (num == 0)
				{
				}
				num = (short)1065222144;
				if (num == 0)
				{
				}
				return this.double_11;
			}
			set
			{
				short num = (short)1072580746;
				short num2 = num;
				num = (short)1619871882;
				switch (num2 == num)
				{
				default:
					num = (short)868941824;
					break;
				case true:
					break;
				}
				num = (short)422182912;
				if (num == 0)
				{
				}
				num = (short)1537474561;
				if (num == 0)
				{
				}
				this.double_11 = value;
				this.NotifyPropertyChanged("SpikeTolerantParameter");
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0002B744 File Offset: 0x00029944
		public string Validate()
		{
			short num = (short)1307770908;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.LowFreqMergeSpan >= 0.0)
					{
						num = (short)357171215;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6B5;
				case 1:
					goto IL_6AF;
				case 2:
					num = (short)709754925;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.HighFreqMergeSpan >= 0.0)
					{
						num = (short)1609498648;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D6;
				case 4:
					num = (short)1458896921;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (this.HighFreqFitStart >= 0.0)
					{
						num = (short)218497056;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D0;
				case 6:
					num = (short)593231872;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (this.HighFreqFitStart <= 1.0)
					{
						num = (short)41156627;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D0;
				case 8:
					if (this.SpikeTolerantParameter > 10.0)
					{
						num = (short)2132017164;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_69D;
				case 9:
					num = (short)1640300547;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					if (this.LowFreqMergeSpan > 1.0)
					{
						num = (short)1305542694;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1218707461;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_6A3;
				case 12:
					goto IL_6A9;
				case 13:
					if (this.SpikeTolerantParameter > 0.0)
					{
						num = (short)1538719761;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6A9;
				case 14:
					if (this.HighFreqMergePt >= 0.0)
					{
						num = (short)1236926466;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D6;
				case 15:
					num = (short)818544650;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					if (this.LowFreqFitStop > 1.0)
					{
						num = (short)1127415809;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2080243743;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					num = (short)1898905608;
					num2 = (int)((IntPtr)num);
					continue;
				case 18:
					num = (short)86638613;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
					num = (short)1727791148;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
				{
					if (this.LowFreqFitStart > 1.0)
					{
						goto IL_6AF;
					}
					num = (short)1217262909;
					short num3 = num;
					num = (short)416609597;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_6D0;
					default:
						num = (short)1581514752;
						if (num == 0)
						{
						}
						num = (short)52166660;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 21:
					if (this.Position1 <= 0.0)
					{
						num = (short)321257513;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1036386334;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					if (this.N <= 0.0)
					{
						num = (short)267059240;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_232;
				case 23:
					goto IL_6D6;
				case 24:
					num = (short)1908342826;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					if (this.LowFreqFitStop >= 0.0)
					{
						num = (short)1984430113;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6AF;
				case 26:
					num = (short)101711901;
					num2 = (int)((IntPtr)num);
					continue;
				case 27:
					if (this.LowFreqMergePt <= 1.0)
					{
						num = (short)1390870534;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6B5;
				case 28:
					goto IL_213;
				case 29:
					if (this.HighFreqFitStop > 1.0)
					{
						num = (short)769261602;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1622933518;
					num2 = (int)((IntPtr)num);
					continue;
				case 30:
					if (this.Position2 <= 0.0)
					{
						num = (short)1779105803;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 31:
					if (this.LowFreqMergePt >= 0.0)
					{
						num = (short)729481255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6B5;
				case 32:
					num = (short)1196490759;
					num2 = (int)((IntPtr)num);
					continue;
				case 33:
					num = (short)2083323920;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					goto IL_6D0;
				case 35:
					if (this.Mode == OnePortAfrGatingPositionMode.custom)
					{
						num = (short)13369362;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 36:
					if (this.LowFreqFitStart >= 0.0)
					{
						num = (short)1719664677;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6AF;
				case 37:
					num = (short)1989935124;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					goto IL_6B5;
				case 39:
					num = (short)29884443;
					num2 = (int)((IntPtr)num);
					continue;
				case 40:
					goto IL_6C4;
				case 41:
					goto IL_6CA;
				case 42:
					if (this.HighFreqMergeSpan > 1.0)
					{
						num = (short)1434910743;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)826212365;
					num2 = (int)((IntPtr)num);
					continue;
				case 43:
					num = (short)1189478422;
					num2 = (int)((IntPtr)num);
					continue;
				case 44:
					if (this.HighFreqFitStop >= 0.0)
					{
						num = (short)1566507034;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D0;
				case 45:
					num = (short)1061289985;
					if (num == 0)
					{
					}
					if (this.HighFreqMergePt <= 1.0)
					{
						num = (short)679936009;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6D6;
				default:
					goto IL_213;
				}
				num = (short)1965621284;
				num2 = (int)((IntPtr)num);
				continue;
				IL_213:
				if (this.Mode == OnePortAfrGatingPositionMode.minimum)
				{
					num = (short)209322027;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_232:
				num = (short)2139815971;
				num2 = (int)((IntPtr)num);
			}
			IL_69D:
			return string.Empty;
			IL_6A3:
			return "Position 2 should be greater than 0.";
			IL_6A9:
			return "Spike tolerant paremter should be between between 0 and 1.";
			IL_6AF:
			return "Fitting data range of low frequencies should between 0 and 1.";
			IL_6B5:
			num = (short)194052096;
			return "Merge data range of low frequencies should between 0 and 1.";
			IL_6C4:
			return "N must be greater than 0.";
			IL_6CA:
			return "Position 1 should be greater than 0.";
			IL_6D0:
			return "Fitting data range of high frequencies should between 0 and 1.";
			IL_6D6:
			return "Merge data range of high frequencies should between 0 and 1.";
		}

		// Token: 0x04000068 RID: 104
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x04000069 RID: 105
		private OnePortAfrGatingPositionMode onePortAfrGatingPositionMode_0;

		// Token: 0x0400006A RID: 106
		private double double_0 = 4.0;

		// Token: 0x0400006B RID: 107
		private double double_1 = -1.0;

		// Token: 0x0400006C RID: 108
		private double double_2 = -1.0;

		// Token: 0x0400006D RID: 109
		private double double_3;

		// Token: 0x0400006E RID: 110
		private double double_4 = 0.25;

		// Token: 0x0400006F RID: 111
		private double double_5 = 0.1;

		// Token: 0x04000070 RID: 112
		private double double_6 = 0.1;

		// Token: 0x04000071 RID: 113
		private double double_7 = 0.7;

		// Token: 0x04000072 RID: 114
		private double double_8 = 0.9;

		// Token: 0x04000073 RID: 115
		private double double_9 = 0.85;

		// Token: 0x04000074 RID: 116
		private double double_10 = 0.1;

		// Token: 0x04000075 RID: 117
		private double double_11 = 3.0;
	}
}
