using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000038 RID: 56
	[ComVisible(false)]
	public class DeembedPltsFile : INotifyPropertyChanged
	{
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000449 RID: 1097 RVA: 0x0004C160 File Offset: 0x0004A360
		// (remove) Token: 0x0600044A RID: 1098 RVA: 0x0004C244 File Offset: 0x0004A444
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					short num = (short)471388493;
					short num2 = num;
					num = (short)1575407949;
					PropertyChangedEventHandler propertyChangedEventHandler2;
					PropertyChangedEventHandler propertyChangedEventHandler;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_49:
						propertyChangedEventHandler = propertyChangedEventHandler2;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler, value);
						propertyChangedEventHandler2 = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler);
						num = (short)1758527488;
						num3 = (int)((IntPtr)num);
						break;
					}
					case 1:
						goto IL_79;
					default:
						goto IL_79;
					}
					for (;;)
					{
						IL_24:
						switch (num3)
						{
						case 0:
							num = (short)177602560;
							if (propertyChangedEventHandler2 == propertyChangedEventHandler)
							{
								num = (short)230424577;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_49;
						case 1:
							return;
						case 2:
							goto IL_38;
						}
						break;
					}
					continue;
					IL_38:
					num = (short)1998323713;
					if (num == 0)
					{
						goto IL_49;
					}
					goto IL_49;
					IL_79:
					num = (short)1910439936;
					if (num == 0)
					{
					}
					propertyChangedEventHandler2 = this.propertyChangedEventHandler_0;
					num = (short)1106313218;
					num3 = (int)((IntPtr)num);
					goto IL_24;
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					short num = (short)838111312;
					short num2 = num;
					num = (short)1465552976;
					PropertyChangedEventHandler propertyChangedEventHandler2;
					PropertyChangedEventHandler propertyChangedEventHandler;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_38:
						propertyChangedEventHandler = propertyChangedEventHandler2;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler, value);
						propertyChangedEventHandler2 = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler);
						num = (short)1257373696;
						num3 = (int)((IntPtr)num);
						break;
					}
					case 1:
						goto IL_68;
					default:
						goto IL_68;
					}
					for (;;)
					{
						IL_24:
						switch (num3)
						{
						case 0:
							num = (short)2051014656;
							if (propertyChangedEventHandler2 == propertyChangedEventHandler)
							{
								num = (short)2132082689;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_38;
						case 1:
							return;
						case 2:
							goto IL_38;
						}
						break;
					}
					continue;
					IL_68:
					num = (short)915668993;
					if (num == 0)
					{
					}
					num = (short)675610624;
					if (num == 0)
					{
					}
					propertyChangedEventHandler2 = this.propertyChangedEventHandler_0;
					num = (short)1196556290;
					num3 = (int)((IntPtr)num);
					goto IL_24;
				}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0004C328 File Offset: 0x0004A528
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)255131650;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1924857856;
					num = (short)1063741206;
					short num3 = num;
					num = (short)231892758;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						num = (short)689766400;
						if (num == 0)
						{
						}
						this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
						num = (short)106889217;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					return;
				}
				num = (short)539033601;
				if (num == 0)
				{
				}
				if (this.propertyChangedEventHandler_0 == null)
				{
					break;
				}
				num = (short)402587648;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0004C400 File Offset: 0x0004A600
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0004C470 File Offset: 0x0004A670
		public bool Selected
		{
			get
			{
				short num = (short)1105273913;
				short num2 = num;
				num = (short)682632249;
				switch (num2 == num)
				{
				default:
					num = (short)480116736;
					break;
				case true:
					break;
				}
				num = (short)1719926785;
				if (num == 0)
				{
				}
				num = (short)2090401792;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			set
			{
				short num = (short)116980211;
				short num2 = num;
				num = (short)3078643;
				switch (num2 == num)
				{
				default:
					num = (short)539623424;
					break;
				case true:
					break;
				}
				num = (short)1134362624;
				if (num == 0)
				{
				}
				num = (short)994377729;
				if (num == 0)
				{
				}
				this.bool_0 = value;
				this.NotifyPropertyChanged("Selected");
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0004C4EC File Offset: 0x0004A6EC
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0004C55C File Offset: 0x0004A75C
		public int DocumentID
		{
			get
			{
				short num = (short)1061363884;
				short num2 = num;
				num = (short)1165631660;
				switch (num2 == num)
				{
				default:
					num = (short)907149312;
					break;
				case true:
					break;
				}
				num = (short)1718157313;
				if (num == 0)
				{
				}
				num = (short)1792540672;
				if (num == 0)
				{
				}
				return this.int_0;
			}
			set
			{
				short num = (short)814123720;
				short num2 = num;
				num = (short)520129224;
				switch (num2 == num)
				{
				default:
					num = (short)553385984;
					break;
				case true:
					break;
				}
				num = (short)744947712;
				if (num == 0)
				{
				}
				num = (short)177012737;
				if (num == 0)
				{
				}
				this.int_0 = value;
				this.NotifyPropertyChanged("DocumentID");
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0004C5D8 File Offset: 0x0004A7D8
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0004C648 File Offset: 0x0004A848
		public string FileName
		{
			get
			{
				short num = (short)449618128;
				short num2 = num;
				num = (short)1286709456;
				switch (num2 == num)
				{
				default:
					num = (short)1280704512;
					break;
				case true:
					break;
				}
				num = (short)193724417;
				if (num == 0)
				{
				}
				num = (short)1419706368;
				if (num == 0)
				{
				}
				return this.string_0;
			}
			set
			{
				short num = (short)586125799;
				short num2 = num;
				num = (short)1857720807;
				switch (num2 == num)
				{
				default:
					num = (short)1716387840;
					break;
				case true:
					break;
				}
				num = (short)1899036672;
				if (num == 0)
				{
				}
				num = (short)709099521;
				if (num == 0)
				{
				}
				this.string_0 = value;
				this.NotifyPropertyChanged("FileName");
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0004C6C4 File Offset: 0x0004A8C4
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0004C734 File Offset: 0x0004A934
		public bool IsApplied
		{
			get
			{
				short num = (short)1051482948;
				short num2 = num;
				num = (short)2143509316;
				switch (num2 == num)
				{
				default:
					num = (short)1329528832;
					break;
				case true:
					break;
				}
				num = (short)156499968;
				if (num == 0)
				{
				}
				num = (short)52232193;
				if (num == 0)
				{
				}
				return this.bool_1;
			}
			set
			{
				short num = (short)1082468005;
				short num2 = num;
				num = (short)821634725;
				switch (num2 == num)
				{
				default:
					num = (short)1626406912;
					break;
				case true:
					break;
				}
				num = (short)1631715329;
				if (num == 0)
				{
				}
				num = (short)1284243456;
				if (num == 0)
				{
				}
				this.bool_1 = value;
				this.NotifyPropertyChanged("IsApplied");
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0004C7B0 File Offset: 0x0004A9B0
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0004C820 File Offset: 0x0004AA20
		public DutTopology PortsMapping
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1800889959;
				short num2 = num;
				num = (short)1849058919;
				switch (num2 == num)
				{
				default:
					num = (short)1378156544;
					break;
				case true:
					break;
				}
				num = (short)2141650945;
				if (num == 0)
				{
				}
				num = (short)1483014144;
				if (num == 0)
				{
				}
				return this.dutTopology_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)801898497;
				if (num == 0)
				{
				}
				num = (short)942800896;
				num = (short)74527785;
				short num2 = num;
				num = (short)1586246697;
				switch (num2 == num)
				{
				default:
					num = (short)1077477376;
					if (num == 0)
					{
					}
					this.dutTopology_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0004C890 File Offset: 0x0004AA90
		public int GetNumberOfNeededFixtures(SignalingModes inputOpt)
		{
			int result;
			for (;;)
			{
				result = 1;
				short num = (short)1782054918;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.PortsMapping.IsSingleEndedOnePort)
						{
							num = (short)1034813441;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					case 1:
						num = (short)1830158337;
						if (num != 0)
						{
							goto IL_3F;
						}
						goto IL_3F;
					case 2:
					case 5:
					case 7:
						return result;
					case 3:
						if (inputOpt == SignalingModes.SingleEnded)
						{
							num = (short)936230114;
							short num3 = num;
							num = (short)1347992802;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_DA;
							case 1:
								break;
							default:
								num = (short)1764818944;
								break;
							}
							num = (short)1288503296;
							if (num == 0)
							{
							}
							num = (short)1957101572;
							num2 = (int)((IntPtr)num);
							continue;
						}
						result = (int)((double)this.PortsMapping.NumOfDutPorts / 2.0 + 0.5);
						num = (short)1694498821;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						result = this.PortsMapping.NumOfDutPorts;
						num = (short)1257177090;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!this.PortsMapping.IsDifferentialOnePort)
						{
							num = (short)1189019656;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3F;
					case 8:
						num = (short)1167261696;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_3F:
					result = 1;
					num = (short)291635207;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DA:
					num = (short)1018691587;
					num2 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0004CA38 File Offset: 0x0004AC38
		public string GetFixtureFileNameOnPort(int dutPnum)
		{
			if (this.dictionary_0.ContainsKey(dutPnum))
			{
				short num = (short)1543095624;
				short num2 = num;
				num = (short)2111685960;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1013448704;
					if (num == 0)
					{
					}
					break;
				}
				num = (short)1596522496;
				num = (short)1903820801;
				if (num == 0)
				{
				}
				return this.dictionary_0[dutPnum];
			}
			return string.Empty;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0004CAC4 File Offset: 0x0004ACC4
		public void SetFixtureFileNameOnPort(int dutPnum, string fpath)
		{
			short num = (short)1741658077;
			short num2 = num;
			num = (short)2120914909;
			switch (num2 == num)
			{
			default:
				num = (short)1586757632;
				break;
			case true:
				break;
			}
			num = (short)1314258945;
			if (num == 0)
			{
			}
			num = (short)1170014208;
			if (num == 0)
			{
			}
			this.dictionary_0[dutPnum] = fpath;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0004CB3C File Offset: 0x0004AD3C
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0004CBAC File Offset: 0x0004ADAC
		public bool DeembedL1
		{
			get
			{
				short num = (short)1673330689;
				if (num == 0)
				{
				}
				num = (short)831979520;
				num = (short)1631289088;
				short num2 = num;
				num = (short)2003336960;
				switch (num2 == num)
				{
				default:
					num = (short)1117585408;
					if (num == 0)
					{
					}
					return this.bool_2;
				}
			}
			set
			{
				short num = (short)1073872897;
				if (num == 0)
				{
				}
				num = (short)6619136;
				num = (short)1010601958;
				short num2 = num;
				num = (short)828674022;
				switch (num2 == num)
				{
				default:
					num = (short)2060517376;
					if (num == 0)
					{
					}
					this.bool_2 = value;
					this.NotifyPropertyChanged("DeembedL1");
					return;
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0004CC28 File Offset: 0x0004AE28
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0004CC98 File Offset: 0x0004AE98
		public bool DeembedR1
		{
			get
			{
				short num = (short)1156872218;
				short num2 = num;
				num = (short)1501001754;
				switch (num2 == num)
				{
				default:
					num = (short)1615527936;
					break;
				case true:
					break;
				}
				num = (short)9109505;
				if (num == 0)
				{
				}
				num = (short)2097217536;
				if (num == 0)
				{
				}
				return this.bool_3;
			}
			set
			{
				short num = (short)1318711776;
				short num2 = num;
				num = (short)424735200;
				switch (num2 == num)
				{
				default:
					num = (short)1371406336;
					if (num == 0)
					{
					}
					num = (short)1690697728;
					num = (short)1461518337;
					if (num == 0)
					{
					}
					this.bool_3 = value;
					this.NotifyPropertyChanged("DeembedR1");
					return;
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0004CD14 File Offset: 0x0004AF14
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0004CD84 File Offset: 0x0004AF84
		public bool DeembedL2
		{
			get
			{
				short num = (short)1635964984;
				short num2 = num;
				num = (short)2016991288;
				switch (num2 == num)
				{
				default:
					num = (short)882180097;
					if (num == 0)
					{
					}
					num = (short)157089792;
					num = (short)1745944576;
					if (num == 0)
					{
					}
					return this.bool_4;
				}
			}
			set
			{
				short num = (short)1318846465;
				if (num == 0)
				{
				}
				num = (short)178862176;
				short num2 = num;
				num = (short)1038432352;
				switch (num2 == num)
				{
				default:
					num = (short)126615552;
					num = (short)934215680;
					if (num == 0)
					{
					}
					this.bool_4 = value;
					this.NotifyPropertyChanged("DeembedL2");
					return;
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0004CE00 File Offset: 0x0004B000
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0004CE70 File Offset: 0x0004B070
		public bool DeembedR2
		{
			get
			{
				short num = (short)310420346;
				short num2 = num;
				num = (short)923050874;
				switch (num2 == num)
				{
				default:
					num = (short)21757952;
					if (num == 0)
					{
					}
					num = (short)1616314368;
					num = (short)3342337;
					if (num == 0)
					{
					}
					return this.bool_5;
				}
			}
			set
			{
				short num = (short)1049394441;
				short num2 = num;
				num = (short)992509193;
				switch (num2 == num)
				{
				default:
					num = (short)16777217;
					if (num == 0)
					{
					}
					num = (short)1198391296;
					num = (short)626524160;
					if (num == 0)
					{
					}
					this.bool_5 = value;
					this.NotifyPropertyChanged("DeembedR2");
					return;
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0004CEEC File Offset: 0x0004B0EC
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0004CF5C File Offset: 0x0004B15C
		public bool DeembedL3
		{
			get
			{
				short num = (short)797967525;
				short num2 = num;
				num = (short)926221477;
				switch (num2 == num)
				{
				default:
					num = (short)961871872;
					if (num == 0)
					{
					}
					num = (short)2026110976;
					num = (short)1008992257;
					if (num == 0)
					{
					}
					return this.bool_6;
				}
			}
			set
			{
				short num = (short)338607178;
				short num2 = num;
				num = (short)1509473354;
				switch (num2 == num)
				{
				default:
					num = (short)1287979009;
					if (num == 0)
					{
					}
					num = (short)592183296;
					num = (short)1214578688;
					if (num == 0)
					{
					}
					this.bool_6 = value;
					this.NotifyPropertyChanged("DeembedL3");
					return;
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0004CFD8 File Offset: 0x0004B1D8
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0004D048 File Offset: 0x0004B248
		public bool DeembedR3
		{
			get
			{
				short num = (short)912710582;
				short num2 = num;
				num = (short)1078778806;
				switch (num2 == num)
				{
				default:
					num = (short)1956904961;
					if (num == 0)
					{
					}
					num = (short)1817640960;
					num = (short)78184448;
					if (num == 0)
					{
					}
					return this.bool_7;
				}
			}
			set
			{
				short num = (short)447548600;
				short num2 = num;
				num = (short)180489400;
				switch (num2 == num)
				{
				default:
					num = (short)858193921;
					if (num == 0)
					{
					}
					num = (short)1404305408;
					num = (short)1932460032;
					if (num == 0)
					{
					}
					this.bool_7 = value;
					this.NotifyPropertyChanged("DeembedR3");
					return;
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0004D0C4 File Offset: 0x0004B2C4
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0004D134 File Offset: 0x0004B334
		public bool DeembedL4
		{
			get
			{
				short num = (short)170532300;
				short num2 = num;
				num = (short)39787980;
				switch (num2 == num)
				{
				default:
					num = (short)1153040385;
					if (num == 0)
					{
					}
					num = (short)1420689408;
					num = (short)2049376256;
					if (num == 0)
					{
					}
					return this.bool_8;
				}
			}
			set
			{
				short num = (short)1385963488;
				short num2 = num;
				num = (short)785391584;
				switch (num2 == num)
				{
				default:
					num = (short)655622145;
					if (num == 0)
					{
					}
					num = (short)1914503168;
					num = (short)993787904;
					if (num == 0)
					{
					}
					this.bool_8 = value;
					this.NotifyPropertyChanged("DeembedL4");
					return;
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0004D1B0 File Offset: 0x0004B3B0
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0004D220 File Offset: 0x0004B420
		public bool DeembedR4
		{
			get
			{
				short num = (short)1712488229;
				short num2 = num;
				num = (short)568819493;
				switch (num2 == num)
				{
				default:
					num = (short)919011329;
					if (num == 0)
					{
					}
					num = (short)1128202240;
					num = (short)29491200;
					if (num == 0)
					{
					}
					return this.bool_9;
				}
			}
			set
			{
				short num = (short)918146583;
				short num2 = num;
				num = (short)427544087;
				switch (num2 == num)
				{
				default:
					num = (short)363593729;
					if (num == 0)
					{
					}
					num = (short)1188298752;
					num = (short)1812201472;
					if (num == 0)
					{
					}
					this.bool_9 = value;
					this.NotifyPropertyChanged("DeembedR4");
					return;
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0004D29C File Offset: 0x0004B49C
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0004D30C File Offset: 0x0004B50C
		public bool DeembedL5
		{
			get
			{
				short num = (short)711735780;
				short num2 = num;
				num = (short)1529756132;
				switch (num2 == num)
				{
				default:
					num = (short)1558773760;
					if (num == 0)
					{
					}
					num = (short)728170496;
					num = (short)1122566145;
					if (num == 0)
					{
					}
					return this.bool_10;
				}
			}
			set
			{
				short num = (short)2109312564;
				short num2 = num;
				num = (short)602639924;
				switch (num2 == num)
				{
				default:
					num = (short)2104098817;
					if (num == 0)
					{
					}
					num = (short)33751040;
					num = (short)1907359744;
					if (num == 0)
					{
					}
					this.bool_10 = value;
					this.NotifyPropertyChanged("DeembedL5");
					return;
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0004D388 File Offset: 0x0004B588
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0004D3F8 File Offset: 0x0004B5F8
		public bool DeembedR5
		{
			get
			{
				short num = (short)1321211247;
				short num2 = num;
				num = (short)464393583;
				switch (num2 == num)
				{
				default:
					num = (short)2085814273;
					if (num == 0)
					{
					}
					num = (short)182714368;
					num = (short)611450880;
					if (num == 0)
					{
					}
					return this.bool_11;
				}
			}
			set
			{
				short num = (short)75787085;
				short num2 = num;
				num = (short)149056333;
				switch (num2 == num)
				{
				default:
					num = (short)351666177;
					if (num == 0)
					{
					}
					num = (short)763232256;
					num = (short)1099890688;
					if (num == 0)
					{
					}
					this.bool_11 = value;
					this.NotifyPropertyChanged("DeembedR5");
					return;
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0004D474 File Offset: 0x0004B674
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0004D4E4 File Offset: 0x0004B6E4
		public bool DeembedL6
		{
			get
			{
				short num = (short)1763954383;
				short num2 = num;
				num = (short)5689039;
				switch (num2 == num)
				{
				default:
					num = (short)19595264;
					if (num == 0)
					{
					}
					num = (short)1413414912;
					num = (short)776798209;
					if (num == 0)
					{
					}
					return this.bool_12;
				}
			}
			set
			{
				short num = (short)1467096638;
				short num2 = num;
				num = (short)77536830;
				switch (num2 == num)
				{
				default:
					num = (short)2133852160;
					if (num == 0)
					{
					}
					num = (short)2010578944;
					num = (short)931594241;
					if (num == 0)
					{
					}
					this.bool_12 = value;
					this.NotifyPropertyChanged("DeembedL6");
					return;
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0004D560 File Offset: 0x0004B760
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0004D5D0 File Offset: 0x0004B7D0
		public bool DeembedR6
		{
			get
			{
				short num = (short)469212344;
				short num2 = num;
				num = (short)1248566456;
				switch (num2 == num)
				{
				default:
					num = (short)1179910145;
					if (num == 0)
					{
					}
					num = (short)1867710464;
					num = (short)684195840;
					if (num == 0)
					{
					}
					return this.bool_13;
				}
			}
			set
			{
				short num = (short)835368857;
				short num2 = num;
				num = (short)1431615385;
				switch (num2 == num)
				{
				default:
					num = (short)750780417;
					if (num == 0)
					{
					}
					num = (short)1174929408;
					num = (short)1442971648;
					if (num == 0)
					{
					}
					this.bool_13 = value;
					this.NotifyPropertyChanged("DeembedR6");
					return;
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0004D64C File Offset: 0x0004B84C
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0004D6BC File Offset: 0x0004B8BC
		public bool DeembedL7
		{
			get
			{
				short num = (short)290005773;
				short num2 = num;
				num = (short)1394287373;
				switch (num2 == num)
				{
				default:
					num = (short)83427328;
					if (num == 0)
					{
					}
					num = (short)2134376448;
					num = (short)1322713089;
					if (num == 0)
					{
					}
					return this.bool_14;
				}
			}
			set
			{
				short num = (short)614040906;
				short num2 = num;
				num = (short)2124711242;
				switch (num2 == num)
				{
				default:
					num = (short)1812791297;
					if (num == 0)
					{
					}
					num = (short)748879872;
					num = (short)1999634432;
					if (num == 0)
					{
					}
					this.bool_14 = value;
					this.NotifyPropertyChanged("DeembedL7");
					return;
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0004D738 File Offset: 0x0004B938
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0004D7A8 File Offset: 0x0004B9A8
		public bool DeembedR7
		{
			get
			{
				short num = (short)552695908;
				short num2 = num;
				num = (short)449869924;
				switch (num2 == num)
				{
				default:
					num = (short)194052097;
					if (num == 0)
					{
					}
					num = (short)203948032;
					num = (short)890896384;
					if (num == 0)
					{
					}
					return this.bool_15;
				}
			}
			set
			{
				short num = (short)2019221977;
				short num2 = num;
				num = (short)1639899609;
				switch (num2 == num)
				{
				default:
					num = (short)177995777;
					if (num == 0)
					{
					}
					num = (short)733609984;
					num = (short)869662720;
					if (num == 0)
					{
					}
					this.bool_15 = value;
					this.NotifyPropertyChanged("DeembedR7");
					return;
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0004D824 File Offset: 0x0004BA24
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0004D894 File Offset: 0x0004BA94
		public bool DeembedL8
		{
			get
			{
				short num = (short)1950685712;
				short num2 = num;
				num = (short)1616517648;
				switch (num2 == num)
				{
				default:
					num = (short)487391233;
					if (num == 0)
					{
					}
					num = (short)2132148224;
					num = (short)2026242048;
					if (num == 0)
					{
					}
					return this.bool_16;
				}
			}
			set
			{
				short num = (short)1805070363;
				short num2 = num;
				num = (short)1412116507;
				switch (num2 == num)
				{
				default:
					num = (short)526319616;
					if (num == 0)
					{
					}
					num = (short)1393557504;
					num = (short)944832513;
					if (num == 0)
					{
					}
					this.bool_16 = value;
					this.NotifyPropertyChanged("DeembedL8");
					return;
				}
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0004D910 File Offset: 0x0004BB10
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0004D980 File Offset: 0x0004BB80
		public bool DeembedR8
		{
			get
			{
				short num = (short)1600610786;
				short num2 = num;
				num = (short)1581212130;
				switch (num2 == num)
				{
				default:
					num = (short)1208156161;
					if (num == 0)
					{
					}
					num = (short)526254080;
					num = (short)1748172800;
					if (num == 0)
					{
					}
					return this.bool_17;
				}
			}
			set
			{
				short num = (short)918670399;
				short num2 = num;
				num = (short)1048431679;
				switch (num2 == num)
				{
				default:
					num = (short)597819393;
					if (num == 0)
					{
					}
					num = (short)1939668992;
					num = (short)972423168;
					if (num == 0)
					{
					}
					this.bool_17 = value;
					this.NotifyPropertyChanged("DeembedR8");
					return;
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0004D9FC File Offset: 0x0004BBFC
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0004DA6C File Offset: 0x0004BC6C
		public bool DeembedL9
		{
			get
			{
				short num = (short)1522037208;
				short num2 = num;
				num = (short)168980952;
				switch (num2 == num)
				{
				default:
					num = (short)255393793;
					if (num == 0)
					{
					}
					num = (short)1310195712;
					num = (short)1817444352;
					if (num == 0)
					{
					}
					return this.bool_18;
				}
			}
			set
			{
				short num = (short)1132778154;
				short num2 = num;
				num = (short)1005179562;
				switch (num2 == num)
				{
				default:
					num = (short)1186660353;
					if (num == 0)
					{
					}
					num = (short)930611200;
					num = (short)2106720256;
					if (num == 0)
					{
					}
					this.bool_18 = value;
					this.NotifyPropertyChanged("DeembedL9");
					return;
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0004DAE8 File Offset: 0x0004BCE8
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0004DB58 File Offset: 0x0004BD58
		public bool DeembedR9
		{
			get
			{
				short num = (short)630032181;
				short num2 = num;
				num = (short)685147957;
				switch (num2 == num)
				{
				default:
					num = (short)2008219649;
					if (num == 0)
					{
					}
					num = (short)135397376;
					num = (short)50069504;
					if (num == 0)
					{
					}
					return this.bool_19;
				}
			}
			set
			{
				short num = (short)1034362019;
				short num2 = num;
				num = (short)1295064227;
				switch (num2 == num)
				{
				default:
					num = (short)1430323200;
					if (num == 0)
					{
					}
					num = (short)895483904;
					num = (short)596246529;
					if (num == 0)
					{
					}
					this.bool_19 = value;
					this.NotifyPropertyChanged("DeembedR9");
					return;
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0004DBD4 File Offset: 0x0004BDD4
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0004DC44 File Offset: 0x0004BE44
		public bool DeembedL10
		{
			get
			{
				short num = (short)2030510887;
				short num2 = num;
				num = (short)2082677543;
				switch (num2 == num)
				{
				default:
					num = (short)1318125569;
					if (num == 0)
					{
					}
					num = (short)2057371648;
					num = (short)987627520;
					if (num == 0)
					{
					}
					return this.bool_20;
				}
			}
			set
			{
				short num = (short)320042166;
				short num2 = num;
				num = (short)87061686;
				switch (num2 == num)
				{
				default:
					num = (short)934936577;
					if (num == 0)
					{
					}
					num = (short)1222180864;
					num = (short)278724608;
					if (num == 0)
					{
					}
					this.bool_20 = value;
					this.NotifyPropertyChanged("DeembedL10");
					return;
				}
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0004DCC0 File Offset: 0x0004BEC0
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0004DD30 File Offset: 0x0004BF30
		public bool DeembedR10
		{
			get
			{
				short num = (short)116265745;
				short num2 = num;
				num = (short)107942673;
				switch (num2 == num)
				{
				default:
					num = (short)846331904;
					if (num == 0)
					{
					}
					num = (short)1463025664;
					num = (short)849805313;
					if (num == 0)
					{
					}
					return this.bool_21;
				}
			}
			set
			{
				short num = (short)898865389;
				short num2 = num;
				num = (short)1094621421;
				switch (num2 == num)
				{
				default:
					num = (short)846725121;
					if (num == 0)
					{
					}
					num = (short)1338638336;
					num = (short)458227712;
					if (num == 0)
					{
					}
					this.bool_21 = value;
					this.NotifyPropertyChanged("DeembedR10");
					return;
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0004DDAC File Offset: 0x0004BFAC
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0004DE1C File Offset: 0x0004C01C
		public bool DeembedL11
		{
			get
			{
				short num = (short)388230357;
				short num2 = num;
				num = (short)1616833749;
				switch (num2 == num)
				{
				default:
					num = (short)686817281;
					if (num == 0)
					{
					}
					num = (short)775815168;
					num = (short)2051801088;
					if (num == 0)
					{
					}
					return this.bool_22;
				}
			}
			set
			{
				short num = (short)929163789;
				short num2 = num;
				num = (short)800844301;
				switch (num2 == num)
				{
				default:
					num = (short)824180737;
					if (num == 0)
					{
					}
					num = (short)1271201792;
					num = (short)674824192;
					if (num == 0)
					{
					}
					this.bool_22 = value;
					this.NotifyPropertyChanged("DeembedL11");
					return;
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0004DE98 File Offset: 0x0004C098
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0004DF08 File Offset: 0x0004C108
		public bool DeembedR11
		{
			get
			{
				short num = (short)1007361939;
				short num2 = num;
				num = (short)1357193107;
				switch (num2 == num)
				{
				default:
					num = (short)1080492032;
					if (num == 0)
					{
					}
					num = (short)1943011328;
					num = (short)1075904513;
					if (num == 0)
					{
					}
					return this.bool_23;
				}
			}
			set
			{
				short num = (short)1774140841;
				short num2 = num;
				num = (short)1174617513;
				switch (num2 == num)
				{
				default:
					num = (short)1523908609;
					if (num == 0)
					{
					}
					num = (short)370999296;
					num = (short)967311360;
					if (num == 0)
					{
					}
					this.bool_23 = value;
					this.NotifyPropertyChanged("DeembedR11");
					return;
				}
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0004DF84 File Offset: 0x0004C184
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
		public bool DeembedL12
		{
			get
			{
				short num = (short)1993360630;
				short num2 = num;
				num = (short)1187333366;
				switch (num2 == num)
				{
				default:
					num = (short)139329537;
					if (num == 0)
					{
					}
					num = (short)1613496320;
					num = (short)1232404480;
					if (num == 0)
					{
					}
					return this.bool_24;
				}
			}
			set
			{
				short num = (short)1462271503;
				short num2 = num;
				num = (short)1403813391;
				switch (num2 == num)
				{
				default:
					num = (short)1632829441;
					if (num == 0)
					{
					}
					num = (short)1008533504;
					num = (short)15466496;
					if (num == 0)
					{
					}
					this.bool_24 = value;
					this.NotifyPropertyChanged("DeembedL12");
					return;
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0004E070 File Offset: 0x0004C270
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0004E0E0 File Offset: 0x0004C2E0
		public bool DeembedR12
		{
			get
			{
				short num = (short)1799717635;
				short num2 = num;
				num = (short)1319273219;
				switch (num2 == num)
				{
				default:
					num = (short)893779969;
					if (num == 0)
					{
					}
					num = (short)942669824;
					num = (short)1390673920;
					if (num == 0)
					{
					}
					return this.bool_25;
				}
			}
			set
			{
				short num = (short)714371591;
				short num2 = num;
				num = (short)979071495;
				switch (num2 == num)
				{
				default:
					num = (short)2088566785;
					if (num == 0)
					{
					}
					num = (short)1752629248;
					num = (short)1347026944;
					if (num == 0)
					{
					}
					this.bool_25 = value;
					this.NotifyPropertyChanged("DeembedR12");
					return;
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0004E15C File Offset: 0x0004C35C
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0004E1CC File Offset: 0x0004C3CC
		public bool DeembedL13
		{
			get
			{
				short num = (short)1123605535;
				short num2 = num;
				num = (short)639556639;
				switch (num2 == num)
				{
				default:
					num = (short)1922498561;
					if (num == 0)
					{
					}
					num = (short)935854080;
					num = (short)202113024;
					if (num == 0)
					{
					}
					return this.bool_26;
				}
			}
			set
			{
				short num = (short)1084250254;
				short num2 = num;
				num = (short)1199265934;
				switch (num2 == num)
				{
				default:
					num = (short)377749504;
					if (num == 0)
					{
					}
					num = (short)58261504;
					num = (short)2070085633;
					if (num == 0)
					{
					}
					this.bool_26 = value;
					this.NotifyPropertyChanged("DeembedL13");
					return;
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0004E248 File Offset: 0x0004C448
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x0004E2B8 File Offset: 0x0004C4B8
		public bool DeembedR13
		{
			get
			{
				short num = (short)531639426;
				short num2 = num;
				num = (short)739781762;
				switch (num2 == num)
				{
				default:
					num = (short)425787393;
					if (num == 0)
					{
					}
					num = (short)1750532096;
					num = (short)1800667136;
					if (num == 0)
					{
					}
					return this.bool_27;
				}
			}
			set
			{
				short num = (short)1767220724;
				short num2 = num;
				num = (short)1451402740;
				switch (num2 == num)
				{
				default:
					num = (short)1212743681;
					if (num == 0)
					{
					}
					num = (short)1408368640;
					num = (short)836173824;
					if (num == 0)
					{
					}
					this.bool_27 = value;
					this.NotifyPropertyChanged("DeembedR13");
					return;
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0004E334 File Offset: 0x0004C534
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x0004E3A4 File Offset: 0x0004C5A4
		public bool DeembedL14
		{
			get
			{
				short num = (short)1458415474;
				short num2 = num;
				num = (short)1151969138;
				switch (num2 == num)
				{
				default:
					num = (short)1142423553;
					if (num == 0)
					{
					}
					num = (short)2109931520;
					num = (short)1691615232;
					if (num == 0)
					{
					}
					return this.bool_28;
				}
			}
			set
			{
				short num = (short)1665096186;
				short num2 = num;
				num = (short)518609402;
				switch (num2 == num)
				{
				default:
					num = (short)2004418561;
					if (num == 0)
					{
					}
					num = (short)1726808064;
					num = (short)1158676480;
					if (num == 0)
					{
					}
					this.bool_28 = value;
					this.NotifyPropertyChanged("DeembedL14");
					return;
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0004E420 File Offset: 0x0004C620
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0004E490 File Offset: 0x0004C690
		public bool DeembedR14
		{
			get
			{
				short num = (short)130730253;
				short num2 = num;
				num = (short)1190709517;
				switch (num2 == num)
				{
				default:
					num = (short)579338241;
					if (num == 0)
					{
					}
					num = (short)2125332480;
					num = (short)57016320;
					if (num == 0)
					{
					}
					return this.bool_29;
				}
			}
			set
			{
				short num = (short)1448542209;
				if (num == 0)
				{
				}
				num = (short)2125619394;
				short num2 = num;
				num = (short)1834049730;
				switch (num2 == num)
				{
				default:
					num = (short)597753856;
					num = (short)489488384;
					if (num == 0)
					{
					}
					this.bool_29 = value;
					this.NotifyPropertyChanged("DeembedR14");
					return;
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0004E50C File Offset: 0x0004C70C
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0004E57C File Offset: 0x0004C77C
		public bool DeembedL15
		{
			get
			{
				short num = (short)1924920109;
				short num2 = num;
				num = (short)2113139501;
				switch (num2 == num)
				{
				default:
					num = (short)826277889;
					if (num == 0)
					{
					}
					num = (short)1428291584;
					num = (short)1808990208;
					if (num == 0)
					{
					}
					return this.bool_30;
				}
			}
			set
			{
				short num = (short)1668415489;
				if (num == 0)
				{
				}
				num = (short)242139265;
				short num2 = num;
				num = (short)75153537;
				switch (num2 == num)
				{
				default:
					num = (short)2080112640;
					num = (short)1549729792;
					if (num == 0)
					{
					}
					this.bool_30 = value;
					this.NotifyPropertyChanged("DeembedL15");
					return;
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0004E5F8 File Offset: 0x0004C7F8
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0004E668 File Offset: 0x0004C868
		public bool DeembedR15
		{
			get
			{
				short num = (short)1412038657;
				if (num == 0)
				{
				}
				num = (short)103599827;
				short num2 = num;
				num = (short)1834864339;
				switch (num2 == num)
				{
				default:
					num = (short)1642397696;
					num = (short)491520000;
					if (num == 0)
					{
					}
					return this.bool_31;
				}
			}
			set
			{
				short num = (short)1938707182;
				short num2 = num;
				num = (short)1150702318;
				switch (num2 == num)
				{
				default:
					num = (short)1333723137;
					if (num == 0)
					{
					}
					num = (short)833290240;
					num = (short)1939668992;
					if (num == 0)
					{
					}
					this.bool_31 = value;
					this.NotifyPropertyChanged("DeembedR15");
					return;
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0004E6E4 File Offset: 0x0004C8E4
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x0004E754 File Offset: 0x0004C954
		public bool DeembedL16
		{
			get
			{
				short num = (short)1428537339;
				short num2 = num;
				num = (short)1893515259;
				switch (num2 == num)
				{
				default:
					num = (short)2002518017;
					if (num == 0)
					{
					}
					num = (short)2052521984;
					num = (short)1232076800;
					if (num == 0)
					{
					}
					return this.bool_32;
				}
			}
			set
			{
				short num = (short)1965932961;
				short num2 = num;
				num = (short)923517345;
				switch (num2 == num)
				{
				default:
					num = (short)1260781569;
					if (num == 0)
					{
					}
					num = (short)1143734272;
					num = (short)1867513856;
					if (num == 0)
					{
					}
					this.bool_32 = value;
					this.NotifyPropertyChanged("DeembedL16");
					return;
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0004E7D0 File Offset: 0x0004C9D0
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x0004E840 File Offset: 0x0004CA40
		public bool DeembedR16
		{
			get
			{
				short num = (short)976879617;
				if (num == 0)
				{
				}
				num = (short)575890168;
				short num2 = num;
				num = (short)1890476792;
				switch (num2 == num)
				{
				default:
					num = (short)747438080;
					num = (short)2949120;
					if (num == 0)
					{
					}
					return this.bool_33;
				}
			}
			set
			{
				short num = (short)1063769226;
				short num2 = num;
				num = (short)370136202;
				switch (num2 == num)
				{
				default:
					num = (short)1807482880;
					if (num == 0)
					{
					}
					num = (short)1420951552;
					num = (short)1595998209;
					if (num == 0)
					{
					}
					this.bool_33 = value;
					this.NotifyPropertyChanged("DeembedR16");
					return;
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0004E8BC File Offset: 0x0004CABC
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0004E92C File Offset: 0x0004CB2C
		public bool DeembedL17
		{
			get
			{
				short num = (short)1980760065;
				if (num == 0)
				{
				}
				num = (short)1640520295;
				short num2 = num;
				num = (short)1802132071;
				switch (num2 == num)
				{
				default:
					num = (short)498335744;
					num = (short)1445003264;
					if (num == 0)
					{
					}
					return this.bool_34;
				}
			}
			set
			{
				short num = (short)258150262;
				short num2 = num;
				num = (short)1870270326;
				switch (num2 == num)
				{
				default:
					num = (short)342425601;
					if (num == 0)
					{
					}
					num = (short)1506410496;
					num = (short)323485696;
					if (num == 0)
					{
					}
					this.bool_34 = value;
					this.NotifyPropertyChanged("DeembedL17");
					return;
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0004E9A8 File Offset: 0x0004CBA8
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x0004EA18 File Offset: 0x0004CC18
		public bool DeembedR17
		{
			get
			{
				short num = (short)1718065887;
				short num2 = num;
				num = (short)839686879;
				switch (num2 == num)
				{
				default:
					num = (short)134742016;
					if (num == 0)
					{
					}
					num = (short)2020278272;
					num = (short)450428929;
					if (num == 0)
					{
					}
					return this.bool_35;
				}
			}
			set
			{
				short num = (short)1300056866;
				short num2 = num;
				num = (short)154356514;
				switch (num2 == num)
				{
				default:
					num = (short)644546560;
					if (num == 0)
					{
					}
					num = (short)2138177536;
					num = (short)1772683265;
					if (num == 0)
					{
					}
					this.bool_35 = value;
					this.NotifyPropertyChanged("DeembedR17");
					return;
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0004EA94 File Offset: 0x0004CC94
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0004EB04 File Offset: 0x0004CD04
		public bool DeembedL18
		{
			get
			{
				short num = (short)207067307;
				short num2 = num;
				num = (short)784111787;
				switch (num2 == num)
				{
				default:
					num = (short)90439680;
					if (num == 0)
					{
					}
					num = (short)1008533504;
					num = (short)305594369;
					if (num == 0)
					{
					}
					return this.bool_36;
				}
			}
			set
			{
				short num = (short)895574658;
				short num2 = num;
				num = (short)1289314946;
				switch (num2 == num)
				{
				default:
					num = (short)612630529;
					if (num == 0)
					{
					}
					num = (short)1577975808;
					num = (short)245104640;
					if (num == 0)
					{
					}
					this.bool_36 = value;
					this.NotifyPropertyChanged("DeembedL18");
					return;
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0004EB80 File Offset: 0x0004CD80
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x0004EBF0 File Offset: 0x0004CDF0
		public bool DeembedR18
		{
			get
			{
				short num = (short)1571618817;
				if (num == 0)
				{
				}
				num = (short)1532406511;
				short num2 = num;
				num = (short)1224059631;
				switch (num2 == num)
				{
				default:
					num = (short)876412928;
					num = (short)1577975808;
					if (num == 0)
					{
					}
					return this.bool_37;
				}
			}
			set
			{
				short num = (short)1896138029;
				short num2 = num;
				num = (short)1791345965;
				switch (num2 == num)
				{
				default:
					num = (short)1004863489;
					if (num == 0)
					{
					}
					num = (short)777912320;
					num = (short)359858176;
					if (num == 0)
					{
					}
					this.bool_37 = value;
					this.NotifyPropertyChanged("DeembedR18");
					return;
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0004EC6C File Offset: 0x0004CE6C
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0004ECDC File Offset: 0x0004CEDC
		public bool DeembedL19
		{
			get
			{
				short num = (short)1186233123;
				short num2 = num;
				num = (short)40270627;
				switch (num2 == num)
				{
				default:
					num = (short)1749417985;
					if (num == 0)
					{
					}
					num = (short)1553989632;
					num = (short)808189952;
					if (num == 0)
					{
					}
					return this.bool_38;
				}
			}
			set
			{
				short num = (short)1505755137;
				if (num == 0)
				{
				}
				num = (short)195263618;
				short num2 = num;
				num = (short)1672903810;
				switch (num2 == num)
				{
				default:
					num = (short)344326144;
					num = (short)1225195520;
					if (num == 0)
					{
					}
					this.bool_38 = value;
					this.NotifyPropertyChanged("DeembedL19");
					return;
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0004ED58 File Offset: 0x0004CF58
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0004EDC8 File Offset: 0x0004CFC8
		public bool DeembedR19
		{
			get
			{
				short num = (short)719027832;
				short num2 = num;
				num = (short)756842104;
				switch (num2 == num)
				{
				default:
					num = (short)1635254273;
					if (num == 0)
					{
					}
					num = (short)174456832;
					num = (short)469303296;
					if (num == 0)
					{
					}
					return this.bool_39;
				}
			}
			set
			{
				short num = (short)242803906;
				short num2 = num;
				num = (short)454812866;
				switch (num2 == num)
				{
				default:
					num = (short)122880001;
					if (num == 0)
					{
					}
					num = (short)1129840640;
					num = (short)20643840;
					if (num == 0)
					{
					}
					this.bool_39 = value;
					this.NotifyPropertyChanged("DeembedR19");
					return;
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0004EE44 File Offset: 0x0004D044
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0004EEB4 File Offset: 0x0004D0B4
		public bool DeembedL20
		{
			get
			{
				short num = (short)1192296106;
				short num2 = num;
				num = (short)1482030762;
				switch (num2 == num)
				{
				default:
					num = (short)1414397953;
					if (num == 0)
					{
					}
					num = (short)855310336;
					num = (short)1738539008;
					if (num == 0)
					{
					}
					return this.bool_40;
				}
			}
			set
			{
				short num = (short)57212929;
				if (num == 0)
				{
				}
				num = (short)991715087;
				short num2 = num;
				num = (short)96558863;
				switch (num2 == num)
				{
				default:
					num = (short)1467088896;
					num = (short)1490681856;
					if (num == 0)
					{
					}
					this.bool_40 = value;
					this.NotifyPropertyChanged("DeembedL20");
					return;
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0004EF30 File Offset: 0x0004D130
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0004EFA0 File Offset: 0x0004D1A0
		public bool DeembedR20
		{
			get
			{
				short num = (short)398881442;
				short num2 = num;
				num = (short)909144738;
				switch (num2 == num)
				{
				default:
					num = (short)690487296;
					if (num == 0)
					{
					}
					num = (short)407240704;
					num = (short)377749505;
					if (num == 0)
					{
					}
					return this.bool_41;
				}
			}
			set
			{
				short num = (short)1135977725;
				short num2 = num;
				num = (short)1332716797;
				switch (num2 == num)
				{
				default:
					num = (short)2116747265;
					if (num == 0)
					{
					}
					num = (short)1139736576;
					num = (short)400162816;
					if (num == 0)
					{
					}
					this.bool_41 = value;
					this.NotifyPropertyChanged("DeembedR20");
					return;
				}
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0004F01C File Offset: 0x0004D21C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0004F08C File Offset: 0x0004D28C
		public bool DeembedL21
		{
			get
			{
				short num = (short)850002502;
				short num2 = num;
				num = (short)1011941958;
				switch (num2 == num)
				{
				default:
					num = (short)372047872;
					if (num == 0)
					{
					}
					num = (short)1266679808;
					num = (short)1841168385;
					if (num == 0)
					{
					}
					return this.bool_42;
				}
			}
			set
			{
				short num = (short)583403101;
				short num2 = num;
				num = (short)2111178333;
				switch (num2 == num)
				{
				default:
					num = (short)1769668609;
					if (num == 0)
					{
					}
					num = (short)698155008;
					num = (short)107610112;
					if (num == 0)
					{
					}
					this.bool_42 = value;
					this.NotifyPropertyChanged("DeembedL21");
					return;
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0004F108 File Offset: 0x0004D308
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0004F178 File Offset: 0x0004D378
		public bool DeembedR21
		{
			get
			{
				short num = (short)898237882;
				short num2 = num;
				num = (short)246089146;
				switch (num2 == num)
				{
				default:
					num = (short)1447165953;
					if (num == 0)
					{
					}
					num = (short)1737424896;
					num = (short)1156120576;
					if (num == 0)
					{
					}
					return this.bool_43;
				}
			}
			set
			{
				short num = (short)214942082;
				short num2 = num;
				num = (short)535937410;
				switch (num2 == num)
				{
				default:
					num = (short)792526849;
					if (num == 0)
					{
					}
					num = (short)307232768;
					num = (short)1726414848;
					if (num == 0)
					{
					}
					this.bool_43 = value;
					this.NotifyPropertyChanged("DeembedR21");
					return;
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0004F1F4 File Offset: 0x0004D3F4
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0004F264 File Offset: 0x0004D464
		public bool DeembedL22
		{
			get
			{
				short num = (short)1336083352;
				short num2 = num;
				num = (short)860816280;
				switch (num2 == num)
				{
				default:
					num = (short)755499009;
					if (num == 0)
					{
					}
					num = (short)136380416;
					num = (short)586481664;
					if (num == 0)
					{
					}
					return this.bool_44;
				}
			}
			set
			{
				short num = (short)707247085;
				short num2 = num;
				num = (short)634371053;
				switch (num2 == num)
				{
				default:
					num = (short)1382481920;
					if (num == 0)
					{
					}
					num = (short)924123136;
					num = (short)1800798209;
					if (num == 0)
					{
					}
					this.bool_44 = value;
					this.NotifyPropertyChanged("DeembedL22");
					return;
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0004F2E0 File Offset: 0x0004D4E0
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0004F350 File Offset: 0x0004D550
		public bool DeembedR22
		{
			get
			{
				short num = (short)2045116417;
				if (num == 0)
				{
				}
				num = (short)949429452;
				short num2 = num;
				num = (short)929178828;
				switch (num2 == num)
				{
				default:
					num = (short)1592786944;
					num = (short)1889140736;
					if (num == 0)
					{
					}
					return this.bool_45;
				}
			}
			set
			{
				short num = (short)1558970369;
				if (num == 0)
				{
				}
				num = (short)1823610846;
				short num2 = num;
				num = (short)1751128030;
				switch (num2 == num)
				{
				default:
					num = (short)653590528;
					num = (short)891748352;
					if (num == 0)
					{
					}
					this.bool_45 = value;
					this.NotifyPropertyChanged("DeembedR22");
					return;
				}
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0004F3CC File Offset: 0x0004D5CC
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0004F43C File Offset: 0x0004D63C
		public bool DeembedL23
		{
			get
			{
				short num = (short)111607809;
				if (num == 0)
				{
				}
				num = (short)1273039260;
				short num2 = num;
				num = (short)1227164060;
				switch (num2 == num)
				{
				default:
					num = (short)1098317824;
					num = (short)949878784;
					if (num == 0)
					{
					}
					return this.bool_46;
				}
			}
			set
			{
				short num = (short)1120675442;
				short num2 = num;
				num = (short)1721509490;
				switch (num2 == num)
				{
				default:
					num = (short)1688338433;
					if (num == 0)
					{
					}
					num = (short)917241856;
					num = (short)694222848;
					if (num == 0)
					{
					}
					this.bool_46 = value;
					this.NotifyPropertyChanged("DeembedL23");
					return;
				}
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0004F4B8 File Offset: 0x0004D6B8
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0004F528 File Offset: 0x0004D728
		public bool DeembedR23
		{
			get
			{
				short num = (short)968173941;
				short num2 = num;
				num = (short)725231989;
				switch (num2 == num)
				{
				default:
					num = (short)1945632769;
					if (num == 0)
					{
					}
					num = (short)20840448;
					num = (short)1775108096;
					if (num == 0)
					{
					}
					return this.bool_47;
				}
			}
			set
			{
				short num = (short)26108582;
				short num2 = num;
				num = (short)1841259174;
				switch (num2 == num)
				{
				default:
					num = (short)371982337;
					if (num == 0)
					{
					}
					num = (short)818872320;
					num = (short)181731328;
					if (num == 0)
					{
					}
					this.bool_47 = value;
					this.NotifyPropertyChanged("DeembedR23");
					return;
				}
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0004F5A4 File Offset: 0x0004D7A4
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0004F614 File Offset: 0x0004D814
		public bool DeembedL24
		{
			get
			{
				short num = (short)884254179;
				short num2 = num;
				num = (short)287090147;
				switch (num2 == num)
				{
				default:
					num = (short)1777532929;
					if (num == 0)
					{
					}
					num = (short)1691484160;
					num = (short)1458044928;
					if (num == 0)
					{
					}
					return this.bool_48;
				}
			}
			set
			{
				short num = (short)1510260771;
				short num2 = num;
				num = (short)477675555;
				switch (num2 == num)
				{
				default:
					num = (short)1972764673;
					if (num == 0)
					{
					}
					num = (short)1899495424;
					num = (short)215154688;
					if (num == 0)
					{
					}
					this.bool_48 = value;
					this.NotifyPropertyChanged("DeembedL24");
					return;
				}
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0004F690 File Offset: 0x0004D890
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0004F700 File Offset: 0x0004D900
		public bool DeembedR24
		{
			get
			{
				short num = (short)124452865;
				if (num == 0)
				{
				}
				num = (short)678156529;
				short num2 = num;
				num = (short)985913585;
				switch (num2 == num)
				{
				default:
					num = (short)817692672;
					num = (short)326303744;
					if (num == 0)
					{
					}
					return this.bool_49;
				}
			}
			set
			{
				short num = (short)217776129;
				if (num == 0)
				{
				}
				num = (short)1845570356;
				short num2 = num;
				num = (short)257239860;
				switch (num2 == num)
				{
				default:
					num = (short)170000384;
					num = (short)2037645312;
					if (num == 0)
					{
					}
					this.bool_49 = value;
					this.NotifyPropertyChanged("DeembedR24");
					return;
				}
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0004F77C File Offset: 0x0004D97C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0004F7EC File Offset: 0x0004D9EC
		public bool DeembedL25
		{
			get
			{
				short num = (short)659261204;
				short num2 = num;
				num = (short)734758676;
				switch (num2 == num)
				{
				default:
					num = (short)1911160833;
					if (num == 0)
					{
					}
					num = (short)220004352;
					num = (short)1732575232;
					if (num == 0)
					{
					}
					return this.bool_50;
				}
			}
			set
			{
				short num = (short)1489193737;
				short num2 = num;
				num = (short)1561545481;
				switch (num2 == num)
				{
				default:
					num = (short)448397312;
					if (num == 0)
					{
					}
					num = (short)635764736;
					num = (short)1717436417;
					if (num == 0)
					{
					}
					this.bool_50 = value;
					this.NotifyPropertyChanged("DeembedL25");
					return;
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0004F868 File Offset: 0x0004DA68
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0004F8D8 File Offset: 0x0004DAD8
		public bool DeembedR25
		{
			get
			{
				short num = (short)1421475840;
				num = (short)457958209;
				short num2 = num;
				num = (short)2080891713;
				switch (num2 == num)
				{
				default:
					num = (short)1306591233;
					if (num == 0)
					{
					}
					num = (short)2020278272;
					if (num == 0)
					{
					}
					return this.bool_51;
				}
			}
			set
			{
				short num = (short)1956118528;
				num = (short)823263233;
				if (num == 0)
				{
				}
				num = (short)406599040;
				short num2 = num;
				num = (short)2127246720;
				switch (num2 == num)
				{
				default:
					num = (short)1136263168;
					if (num == 0)
					{
					}
					this.bool_51 = value;
					this.NotifyPropertyChanged("DeembedR25");
					return;
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0004F954 File Offset: 0x0004DB54
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x0004F9C4 File Offset: 0x0004DBC4
		public bool DeembedL26
		{
			get
			{
				short num = (short)987496448;
				num = (short)1524097840;
				short num2 = num;
				num = (short)687399728;
				switch (num2 == num)
				{
				default:
					num = (short)2125529089;
					if (num == 0)
					{
					}
					num = (short)128712704;
					if (num == 0)
					{
					}
					return this.bool_52;
				}
			}
			set
			{
				short num = (short)157614080;
				num = (short)552024033;
				short num2 = num;
				num = (short)413480929;
				switch (num2 == num)
				{
				default:
					num = (short)3866625;
					if (num == 0)
					{
					}
					num = (short)1161756672;
					if (num == 0)
					{
					}
					this.bool_52 = value;
					this.NotifyPropertyChanged("DeembedL26");
					return;
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0004FA40 File Offset: 0x0004DC40
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0004FAB0 File Offset: 0x0004DCB0
		public bool DeembedR26
		{
			get
			{
				short num = (short)1423376384;
				num = (short)1952373083;
				short num2 = num;
				num = (short)1759828315;
				switch (num2 == num)
				{
				default:
					num = (short)67764225;
					if (num == 0)
					{
					}
					num = (short)946667520;
					if (num == 0)
					{
					}
					return this.bool_53;
				}
			}
			set
			{
				short num = (short)666763264;
				num = (short)1444772253;
				short num2 = num;
				num = (short)104561053;
				switch (num2 == num)
				{
				default:
					num = (short)662306816;
					if (num == 0)
					{
					}
					num = (short)2012086273;
					if (num == 0)
					{
					}
					this.bool_53 = value;
					this.NotifyPropertyChanged("DeembedR26");
					return;
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0004FB2C File Offset: 0x0004DD2C
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0004FB9C File Offset: 0x0004DD9C
		public bool DeembedL27
		{
			get
			{
				short num = (short)1530265600;
				num = (short)1412476318;
				short num2 = num;
				num = (short)691907998;
				switch (num2 == num)
				{
				default:
					num = (short)394657792;
					if (num == 0)
					{
					}
					num = (short)539164673;
					if (num == 0)
					{
					}
					return this.bool_54;
				}
			}
			set
			{
				short num = (short)1293746176;
				num = (short)2051080193;
				if (num == 0)
				{
				}
				num = (short)1293641556;
				short num2 = num;
				num = (short)541550420;
				switch (num2 == num)
				{
				default:
					num = (short)606339072;
					if (num == 0)
					{
					}
					this.bool_54 = value;
					this.NotifyPropertyChanged("DeembedL27");
					return;
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0004FC18 File Offset: 0x0004DE18
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0004FC88 File Offset: 0x0004DE88
		public bool DeembedR27
		{
			get
			{
				short num = (short)2057568256;
				num = (short)398458881;
				if (num == 0)
				{
				}
				num = (short)1090136785;
				short num2 = num;
				num = (short)1796877009;
				switch (num2 == num)
				{
				default:
					num = (short)1724579840;
					if (num == 0)
					{
					}
					return this.bool_55;
				}
			}
			set
			{
				short num = (short)994312192;
				num = (short)1826160641;
				if (num == 0)
				{
				}
				num = (short)1595484911;
				short num2 = num;
				num = (short)1282091759;
				switch (num2 == num)
				{
				default:
					num = (short)404291584;
					if (num == 0)
					{
					}
					this.bool_55 = value;
					this.NotifyPropertyChanged("DeembedR27");
					return;
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0004FD04 File Offset: 0x0004DF04
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0004FD74 File Offset: 0x0004DF74
		public bool DeembedL28
		{
			get
			{
				short num = (short)849477632;
				num = (short)1592721409;
				if (num == 0)
				{
				}
				num = (short)2140068738;
				short num2 = num;
				num = (short)1684265858;
				switch (num2 == num)
				{
				default:
					num = (short)106299392;
					if (num == 0)
					{
					}
					return this.bool_56;
				}
			}
			set
			{
				short num = (short)1752563712;
				num = (short)1893138433;
				if (num == 0)
				{
				}
				num = (short)373744715;
				short num2 = num;
				num = (short)1951261771;
				switch (num2 == num)
				{
				default:
					num = (short)982122496;
					if (num == 0)
					{
					}
					this.bool_56 = value;
					this.NotifyPropertyChanged("DeembedL28");
					return;
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0004FDF0 File Offset: 0x0004DFF0
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0004FE60 File Offset: 0x0004E060
		public bool DeembedR28
		{
			get
			{
				short num = (short)1703542784;
				num = (short)1731748376;
				short num2 = num;
				num = (short)1699176984;
				switch (num2 == num)
				{
				default:
					num = (short)795410432;
					if (num == 0)
					{
					}
					num = (short)1062469633;
					if (num == 0)
					{
					}
					return this.bool_57;
				}
			}
			set
			{
				short num = (short)1864040448;
				num = (short)963154974;
				short num2 = num;
				num = (short)1368953886;
				switch (num2 == num)
				{
				default:
					num = (short)1373831169;
					if (num == 0)
					{
					}
					num = (short)690028544;
					if (num == 0)
					{
					}
					this.bool_57 = value;
					this.NotifyPropertyChanged("DeembedR28");
					return;
				}
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0004FEDC File Offset: 0x0004E0DC
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0004FF4C File Offset: 0x0004E14C
		public bool DeembedL29
		{
			get
			{
				short num = (short)186777600;
				num = (short)1187007966;
				short num2 = num;
				num = (short)1338723806;
				switch (num2 == num)
				{
				default:
					num = (short)796655617;
					if (num == 0)
					{
					}
					num = (short)339869696;
					if (num == 0)
					{
					}
					return this.bool_58;
				}
			}
			set
			{
				short num = (short)110166016;
				num = (short)378153429;
				short num2 = num;
				num = (short)48114133;
				switch (num2 == num)
				{
				default:
					num = (short)1167785985;
					if (num == 0)
					{
					}
					num = (short)1236140032;
					if (num == 0)
					{
					}
					this.bool_58 = value;
					this.NotifyPropertyChanged("DeembedL29");
					return;
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0004FFC8 File Offset: 0x0004E1C8
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00050038 File Offset: 0x0004E238
		public bool DeembedR29
		{
			get
			{
				short num = (short)1103822848;
				num = (short)279990439;
				short num2 = num;
				num = (short)893276327;
				switch (num2 == num)
				{
				default:
					num = (short)117768193;
					if (num == 0)
					{
					}
					num = (short)1124466688;
					if (num == 0)
					{
					}
					return this.bool_59;
				}
			}
			set
			{
				short num = (short)1109655552;
				num = (short)1953693697;
				if (num == 0)
				{
				}
				num = (short)1155512734;
				short num2 = num;
				num = (short)539081118;
				switch (num2 == num)
				{
				default:
					num = (short)1379860480;
					if (num == 0)
					{
					}
					this.bool_59 = value;
					this.NotifyPropertyChanged("DeembedR29");
					return;
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000500B4 File Offset: 0x0004E2B4
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00050124 File Offset: 0x0004E324
		public bool DeembedL30
		{
			get
			{
				short num = (short)1462173696;
				num = (short)499235815;
				short num2 = num;
				num = (short)2021768167;
				switch (num2 == num)
				{
				default:
					num = (short)302710785;
					if (num == 0)
					{
					}
					num = (short)1003028480;
					if (num == 0)
					{
					}
					return this.bool_60;
				}
			}
			set
			{
				short num = (short)229048320;
				num = (short)631158;
				short num2 = num;
				num = (short)1288610166;
				switch (num2 == num)
				{
				default:
					num = (short)993460225;
					if (num == 0)
					{
					}
					num = (short)995098624;
					if (num == 0)
					{
					}
					this.bool_60 = value;
					this.NotifyPropertyChanged("DeembedL30");
					return;
				}
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000501A0 File Offset: 0x0004E3A0
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00050210 File Offset: 0x0004E410
		public bool DeembedR30
		{
			get
			{
				short num = (short)1577123840;
				num = (short)536400113;
				short num2 = num;
				num = (short)1223020785;
				switch (num2 == num)
				{
				default:
					num = (short)137035777;
					if (num == 0)
					{
					}
					num = (short)935657472;
					if (num == 0)
					{
					}
					return this.bool_61;
				}
			}
			set
			{
				short num = (short)11599872;
				num = (short)439656058;
				short num2 = num;
				num = (short)1584045690;
				switch (num2 == num)
				{
				default:
					num = (short)1207304193;
					if (num == 0)
					{
					}
					num = (short)1514078208;
					if (num == 0)
					{
					}
					this.bool_61 = value;
					this.NotifyPropertyChanged("DeembedR30");
					return;
				}
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0005028C File Offset: 0x0004E48C
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x000502FC File Offset: 0x0004E4FC
		public bool DeembedL31
		{
			get
			{
				short num = (short)1401683968;
				num = (short)1038805673;
				short num2 = num;
				num = (short)661711529;
				switch (num2 == num)
				{
				default:
					num = (short)1793196033;
					if (num == 0)
					{
					}
					num = (short)1401487360;
					if (num == 0)
					{
					}
					return this.bool_62;
				}
			}
			set
			{
				short num = (short)1400700928;
				num = (short)1351713537;
				short num2 = num;
				num = (short)666993409;
				switch (num2 == num)
				{
				default:
					num = (short)92733440;
					if (num == 0)
					{
					}
					num = (short)718536705;
					if (num == 0)
					{
					}
					this.bool_62 = value;
					this.NotifyPropertyChanged("DeembedL31");
					return;
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00050378 File Offset: 0x0004E578
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x000503E8 File Offset: 0x0004E5E8
		public bool DeembedR31
		{
			get
			{
				short num = (short)530382848;
				num = (short)102842757;
				short num2 = num;
				num = (short)1242055045;
				switch (num2 == num)
				{
				default:
					num = (short)587202560;
					if (num == 0)
					{
					}
					num = (short)51183617;
					if (num == 0)
					{
					}
					return this.bool_63;
				}
			}
			set
			{
				short num = (short)582287360;
				num = (short)729641529;
				short num2 = num;
				num = (short)2142138937;
				switch (num2 == num)
				{
				default:
					num = (short)378011649;
					if (num == 0)
					{
					}
					num = (short)1186594816;
					if (num == 0)
					{
					}
					this.bool_63 = value;
					this.NotifyPropertyChanged("DeembedR31");
					return;
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00050464 File Offset: 0x0004E664
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x000504D4 File Offset: 0x0004E6D4
		public bool DeembedL32
		{
			get
			{
				short num = (short)1853554688;
				num = (short)569456908;
				short num2 = num;
				num = (short)1131755788;
				switch (num2 == num)
				{
				default:
					num = (short)1231945729;
					if (num == 0)
					{
					}
					num = (short)1414856704;
					if (num == 0)
					{
					}
					return this.bool_64;
				}
			}
			set
			{
				short num = (short)615972864;
				num = (short)251676745;
				short num2 = num;
				num = (short)1407731785;
				switch (num2 == num)
				{
				default:
					num = (short)1417216001;
					if (num == 0)
					{
					}
					num = (short)749404160;
					if (num == 0)
					{
					}
					this.bool_64 = value;
					this.NotifyPropertyChanged("DeembedL32");
					return;
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00050550 File Offset: 0x0004E750
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x000505C0 File Offset: 0x0004E7C0
		public bool DeembedR32
		{
			get
			{
				short num = (short)416481280;
				num = (short)1765809994;
				short num2 = num;
				num = (short)650780490;
				switch (num2 == num)
				{
				default:
					num = (short)2043412480;
					if (num == 0)
					{
					}
					num = (short)2049245185;
					if (num == 0)
					{
					}
					return this.bool_65;
				}
			}
			set
			{
				short num = (short)607649792;
				num = (short)1962457856;
				short num2 = num;
				num = (short)470399744;
				switch (num2 == num)
				{
				default:
					num = (short)870842369;
					if (num == 0)
					{
					}
					num = (short)1594490880;
					if (num == 0)
					{
					}
					this.bool_65 = value;
					this.NotifyPropertyChanged("DeembedR32");
					return;
				}
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0005063C File Offset: 0x0004E83C
		public void SetDeembedPortStateScpi(bool isLeft, int portIndex, bool state)
		{
			short num = (short)1224015872;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)860356609;
					if (num == 0)
					{
					}
					break;
				case 1:
					switch (portIndex)
					{
					case 1:
						goto IL_1BD;
					case 2:
						goto IL_1C5;
					case 3:
						goto IL_1CD;
					case 4:
						goto IL_1D5;
					case 5:
						goto IL_1DD;
					case 6:
						goto IL_1E5;
					case 7:
						goto IL_1ED;
					case 8:
						goto IL_1F5;
					case 9:
						goto IL_1FD;
					case 10:
						goto IL_205;
					case 11:
						goto IL_20D;
					case 12:
						goto IL_215;
					case 13:
						goto IL_21D;
					case 14:
						goto IL_225;
					case 15:
						goto IL_22D;
					case 16:
						goto IL_235;
					case 17:
						goto IL_23D;
					case 18:
						goto IL_245;
					case 19:
						goto IL_24D;
					case 20:
						goto IL_255;
					case 21:
						goto IL_25D;
					case 22:
						goto IL_265;
					case 23:
						goto IL_26D;
					case 24:
						goto IL_275;
					case 25:
						goto IL_27D;
					case 26:
						goto IL_28E;
					case 27:
						goto IL_296;
					case 28:
						goto IL_29E;
					case 29:
						goto IL_2A6;
					case 30:
						goto IL_2AE;
					case 31:
						goto IL_2B6;
					case 32:
						goto IL_2BE;
					default:
						num = (short)383320066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 2:
					goto IL_2C6;
				case 3:
					return;
				case 4:
					num = (short)933167109;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					switch (portIndex)
					{
					case 1:
						goto IL_30A;
					case 2:
						goto IL_312;
					case 3:
						goto IL_31A;
					case 4:
						goto IL_322;
					case 5:
						goto IL_32A;
					case 6:
						goto IL_332;
					case 7:
						goto IL_33A;
					case 8:
						goto IL_342;
					case 9:
						goto IL_34A;
					case 10:
						goto IL_352;
					case 11:
						goto IL_35A;
					case 12:
						goto IL_362;
					case 13:
						goto IL_36A;
					case 14:
						goto IL_372;
					case 15:
						goto IL_37A;
					case 16:
						goto IL_382;
					case 17:
						goto IL_38A;
					case 18:
						goto IL_392;
					case 19:
						goto IL_39A;
					case 20:
						goto IL_3A2;
					case 21:
						goto IL_3AA;
					case 22:
						goto IL_3B2;
					case 23:
						goto IL_3BA;
					case 24:
						goto IL_3C2;
					case 25:
						goto IL_3CA;
					case 26:
						goto IL_3D2;
					case 27:
						goto IL_3DA;
					case 28:
						goto IL_3E2;
					case 29:
						goto IL_3EA;
					case 30:
						goto IL_3F2;
					case 31:
						goto IL_3FA;
					case 32:
						goto IL_402;
					default:
						num = (short)949485571;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				if (isLeft)
				{
					num = (short)2076311556;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)686292993;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1BD:
			this.DeembedR1 = state;
			return;
			IL_1C5:
			this.DeembedR2 = state;
			return;
			IL_1CD:
			this.DeembedR3 = state;
			return;
			IL_1D5:
			this.DeembedR4 = state;
			return;
			IL_1DD:
			this.DeembedR5 = state;
			return;
			IL_1E5:
			this.DeembedR6 = state;
			return;
			IL_1ED:
			this.DeembedR7 = state;
			return;
			IL_1F5:
			this.DeembedR8 = state;
			return;
			IL_1FD:
			this.DeembedR9 = state;
			return;
			IL_205:
			this.DeembedR10 = state;
			return;
			IL_20D:
			this.DeembedR11 = state;
			return;
			IL_215:
			this.DeembedR12 = state;
			return;
			IL_21D:
			this.DeembedR13 = state;
			return;
			IL_225:
			this.DeembedR14 = state;
			return;
			IL_22D:
			this.DeembedR15 = state;
			return;
			IL_235:
			this.DeembedR16 = state;
			return;
			IL_23D:
			this.DeembedR17 = state;
			return;
			IL_245:
			this.DeembedR18 = state;
			return;
			IL_24D:
			this.DeembedR19 = state;
			return;
			IL_255:
			this.DeembedR20 = state;
			return;
			IL_25D:
			this.DeembedR21 = state;
			return;
			IL_265:
			this.DeembedR22 = state;
			return;
			IL_26D:
			this.DeembedR23 = state;
			return;
			IL_275:
			this.DeembedR24 = state;
			return;
			IL_27D:
			num = (short)1693581312;
			this.DeembedR25 = state;
			return;
			IL_28E:
			this.DeembedR26 = state;
			return;
			IL_296:
			this.DeembedR27 = state;
			return;
			IL_29E:
			this.DeembedR28 = state;
			return;
			IL_2A6:
			this.DeembedR29 = state;
			return;
			IL_2AE:
			this.DeembedR30 = state;
			return;
			IL_2B6:
			this.DeembedR31 = state;
			return;
			IL_2BE:
			this.DeembedR32 = state;
			return;
			IL_2C6:
			num = (short)1627169681;
			short num3 = num;
			num = (short)431137681;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_3A2:
				this.DeembedL20 = state;
				return;
			default:
				num = (short)1045495808;
				if (num == 0)
				{
				}
				return;
			}
			return;
			IL_30A:
			this.DeembedL1 = state;
			return;
			IL_312:
			this.DeembedL2 = state;
			return;
			IL_31A:
			this.DeembedL3 = state;
			return;
			IL_322:
			this.DeembedL4 = state;
			return;
			IL_32A:
			this.DeembedL5 = state;
			return;
			IL_332:
			this.DeembedL6 = state;
			return;
			IL_33A:
			this.DeembedL7 = state;
			return;
			IL_342:
			this.DeembedL8 = state;
			return;
			IL_34A:
			this.DeembedL9 = state;
			return;
			IL_352:
			this.DeembedL10 = state;
			return;
			IL_35A:
			this.DeembedL11 = state;
			return;
			IL_362:
			this.DeembedL12 = state;
			return;
			IL_36A:
			this.DeembedL13 = state;
			return;
			IL_372:
			this.DeembedL14 = state;
			return;
			IL_37A:
			this.DeembedL15 = state;
			return;
			IL_382:
			this.DeembedL16 = state;
			return;
			IL_38A:
			this.DeembedL17 = state;
			return;
			IL_392:
			this.DeembedL18 = state;
			return;
			IL_39A:
			this.DeembedL19 = state;
			return;
			IL_3AA:
			this.DeembedL21 = state;
			return;
			IL_3B2:
			this.DeembedL22 = state;
			return;
			IL_3BA:
			this.DeembedL23 = state;
			return;
			IL_3C2:
			this.DeembedL24 = state;
			return;
			IL_3CA:
			this.DeembedL25 = state;
			return;
			IL_3D2:
			this.DeembedL26 = state;
			return;
			IL_3DA:
			this.DeembedL27 = state;
			return;
			IL_3E2:
			this.DeembedL28 = state;
			return;
			IL_3EA:
			this.DeembedL29 = state;
			return;
			IL_3F2:
			this.DeembedL30 = state;
			return;
			IL_3FA:
			this.DeembedL31 = state;
			return;
			IL_402:
			this.DeembedL32 = state;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00050A54 File Offset: 0x0004EC54
		public void InitDeembedPortStateScpi()
		{
			for (;;)
			{
				int num = 1;
				short num2 = (short)1413349376;
				num2 = (short)851443713;
				if (num2 != 0)
				{
				}
				num2 = (short)1478098946;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
					case 2:
						for (;;)
						{
							num2 = (short)646402884;
							short num4 = num2;
							num2 = (short)1315918660;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_8F;
							}
						}
						IL_8F:
						num2 = (short)1233125376;
						if (num2 == 0)
						{
						}
						num2 = (short)291504131;
						num3 = (int)((IntPtr)num2);
						continue;
					case 3:
						if (num > 32)
						{
							num2 = (short)409731072;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						this.SetDeembedPortStateScpi(true, num, false);
						this.SetDeembedPortStateScpi(false, num, false);
						num++;
						num2 = (short)99549185;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					break;
				}
			}
		}

		// Token: 0x04000132 RID: 306
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x04000133 RID: 307
		private bool bool_0;

		// Token: 0x04000134 RID: 308
		private int int_0 = -1;

		// Token: 0x04000135 RID: 309
		private string string_0 = string.Empty;

		// Token: 0x04000136 RID: 310
		private bool bool_1;

		// Token: 0x04000137 RID: 311
		[CompilerGenerated]
		private DutTopology dutTopology_0;

		// Token: 0x04000138 RID: 312
		private Dictionary<int, string> dictionary_0 = new Dictionary<int, string>();

		// Token: 0x04000139 RID: 313
		private bool bool_2 = true;

		// Token: 0x0400013A RID: 314
		private bool bool_3 = true;

		// Token: 0x0400013B RID: 315
		private bool bool_4 = true;

		// Token: 0x0400013C RID: 316
		private bool bool_5 = true;

		// Token: 0x0400013D RID: 317
		private bool bool_6 = true;

		// Token: 0x0400013E RID: 318
		private bool bool_7 = true;

		// Token: 0x0400013F RID: 319
		private bool bool_8 = true;

		// Token: 0x04000140 RID: 320
		private bool bool_9 = true;

		// Token: 0x04000141 RID: 321
		private bool bool_10 = true;

		// Token: 0x04000142 RID: 322
		private bool bool_11 = true;

		// Token: 0x04000143 RID: 323
		private bool bool_12 = true;

		// Token: 0x04000144 RID: 324
		private bool bool_13 = true;

		// Token: 0x04000145 RID: 325
		private bool bool_14 = true;

		// Token: 0x04000146 RID: 326
		private bool bool_15 = true;

		// Token: 0x04000147 RID: 327
		private bool bool_16 = true;

		// Token: 0x04000148 RID: 328
		private bool bool_17 = true;

		// Token: 0x04000149 RID: 329
		private bool bool_18 = true;

		// Token: 0x0400014A RID: 330
		private bool bool_19 = true;

		// Token: 0x0400014B RID: 331
		private bool bool_20 = true;

		// Token: 0x0400014C RID: 332
		private bool bool_21 = true;

		// Token: 0x0400014D RID: 333
		private bool bool_22 = true;

		// Token: 0x0400014E RID: 334
		private bool bool_23 = true;

		// Token: 0x0400014F RID: 335
		private bool bool_24 = true;

		// Token: 0x04000150 RID: 336
		private bool bool_25 = true;

		// Token: 0x04000151 RID: 337
		private bool bool_26 = true;

		// Token: 0x04000152 RID: 338
		private bool bool_27 = true;

		// Token: 0x04000153 RID: 339
		private bool bool_28 = true;

		// Token: 0x04000154 RID: 340
		private bool bool_29 = true;

		// Token: 0x04000155 RID: 341
		private bool bool_30 = true;

		// Token: 0x04000156 RID: 342
		private bool bool_31 = true;

		// Token: 0x04000157 RID: 343
		private bool bool_32 = true;

		// Token: 0x04000158 RID: 344
		private bool bool_33 = true;

		// Token: 0x04000159 RID: 345
		private bool bool_34 = true;

		// Token: 0x0400015A RID: 346
		private bool bool_35 = true;

		// Token: 0x0400015B RID: 347
		private bool bool_36 = true;

		// Token: 0x0400015C RID: 348
		private bool bool_37 = true;

		// Token: 0x0400015D RID: 349
		private bool bool_38 = true;

		// Token: 0x0400015E RID: 350
		private bool bool_39 = true;

		// Token: 0x0400015F RID: 351
		private bool bool_40 = true;

		// Token: 0x04000160 RID: 352
		private bool bool_41 = true;

		// Token: 0x04000161 RID: 353
		private bool bool_42 = true;

		// Token: 0x04000162 RID: 354
		private bool bool_43 = true;

		// Token: 0x04000163 RID: 355
		private bool bool_44 = true;

		// Token: 0x04000164 RID: 356
		private bool bool_45 = true;

		// Token: 0x04000165 RID: 357
		private bool bool_46 = true;

		// Token: 0x04000166 RID: 358
		private bool bool_47 = true;

		// Token: 0x04000167 RID: 359
		private bool bool_48 = true;

		// Token: 0x04000168 RID: 360
		private bool bool_49 = true;

		// Token: 0x04000169 RID: 361
		private bool bool_50 = true;

		// Token: 0x0400016A RID: 362
		private bool bool_51 = true;

		// Token: 0x0400016B RID: 363
		private bool bool_52 = true;

		// Token: 0x0400016C RID: 364
		private bool bool_53 = true;

		// Token: 0x0400016D RID: 365
		private bool bool_54 = true;

		// Token: 0x0400016E RID: 366
		private bool bool_55 = true;

		// Token: 0x0400016F RID: 367
		private bool bool_56 = true;

		// Token: 0x04000170 RID: 368
		private bool bool_57 = true;

		// Token: 0x04000171 RID: 369
		private bool bool_58 = true;

		// Token: 0x04000172 RID: 370
		private bool bool_59 = true;

		// Token: 0x04000173 RID: 371
		private bool bool_60 = true;

		// Token: 0x04000174 RID: 372
		private bool bool_61 = true;

		// Token: 0x04000175 RID: 373
		private bool bool_62 = true;

		// Token: 0x04000176 RID: 374
		private bool bool_63 = true;

		// Token: 0x04000177 RID: 375
		private bool bool_64 = true;

		// Token: 0x04000178 RID: 376
		private bool bool_65 = true;
	}
}
