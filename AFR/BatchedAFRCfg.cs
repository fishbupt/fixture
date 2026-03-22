using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x0200006E RID: 110
	[ComVisible(false)]
	public class BatchedAFRCfg : INotifyPropertyChanged
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060008F1 RID: 2289 RVA: 0x0008ED68 File Offset: 0x0008CF68
		// (remove) Token: 0x060008F2 RID: 2290 RVA: 0x0008EE50 File Offset: 0x0008D050
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					short num = (short)161981440;
					short num2 = num;
					num = (short)1424729088;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_4E:
						num = (short)266797058;
						num3 = (int)((IntPtr)num);
						break;
					case 1:
						goto IL_61;
					default:
						num = (short)404029440;
						goto IL_61;
					}
					PropertyChangedEventHandler propertyChangedEventHandler;
					for (;;)
					{
						IL_3A:
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num3)
						{
						case 0:
							goto IL_0C;
						case 1:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								goto Block_1;
							}
							goto IL_0C;
						case 2:
							return;
						}
						break;
						IL_0C:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)1711931393;
						num3 = (int)((IntPtr)num);
					}
					continue;
					Block_1:
					goto IL_4E;
					IL_61:
					num = (short)247267328;
					if (num == 0)
					{
					}
					propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)780795905;
					if (num == 0)
					{
					}
					num = (short)1691746304;
					num3 = (int)((IntPtr)num);
					goto IL_3A;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)455540737;
				if (num != 0)
				{
				}
				for (;;)
				{
					num = (short)745799680;
					num = (short)1486733809;
					short num2 = num;
					num = (short)205046257;
					int num3;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_61:
						num = (short)1632894978;
						num3 = (int)((IntPtr)num);
						break;
					case 1:
						goto IL_74;
					default:
						goto IL_74;
					}
					PropertyChangedEventHandler propertyChangedEventHandler;
					for (;;)
					{
						IL_4D:
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num3)
						{
						case 0:
							goto IL_1F;
						case 1:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								goto Block_2;
							}
							goto IL_1F;
						case 2:
							return;
						}
						break;
						IL_1F:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)184549377;
						num3 = (int)((IntPtr)num);
					}
					continue;
					Block_2:
					goto IL_61;
					IL_74:
					num = (short)1788084224;
					if (num == 0)
					{
					}
					propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)1813905408;
					num3 = (int)((IntPtr)num);
					goto IL_4D;
				}
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0008EF38 File Offset: 0x0008D138
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)848625664;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)808976385;
					if (num == 0)
					{
						goto IL_55;
					}
					goto IL_55;
				case 1:
					this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
					break;
				case 2:
					return;
				default:
					goto IL_55;
				}
				IL_28:
				num = (short)439222272;
				num = (short)1433796610;
				num2 = (int)((IntPtr)num);
				continue;
				IL_55:
				num = (short)182406617;
				short num3 = num;
				num = (short)299257305;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_28;
				default:
					num = (short)1176043520;
					if (num == 0)
					{
					}
					if (this.propertyChangedEventHandler_0 == null)
					{
						return;
					}
					num = (short)1729101825;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0008F00C File Offset: 0x0008D20C
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0008F07C File Offset: 0x0008D27C
		public string IDN
		{
			get
			{
				short num = (short)549385084;
				short num2 = num;
				num = (short)70120316;
				switch (num2 == num)
				{
				default:
					num = (short)2045968384;
					if (num == 0)
					{
					}
					num = (short)330235904;
					num = (short)577699841;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			set
			{
				short num = (short)1038330092;
				short num2 = num;
				num = (short)800172268;
				switch (num2 == num)
				{
				default:
					num = (short)562561025;
					if (num == 0)
					{
					}
					num = (short)365494272;
					num = (short)1904476160;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0008F0EC File Offset: 0x0008D2EC
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0008F15C File Offset: 0x0008D35C
		public CalibrationReferenceZ0Option CalRefZ0Option
		{
			get
			{
				short num = (short)883443358;
				short num2 = num;
				num = (short)1541424798;
				switch (num2 == num)
				{
				default:
					num = (short)204079105;
					if (num == 0)
					{
					}
					num = (short)1826553856;
					num = (short)143589376;
					if (num == 0)
					{
					}
					return this.calibrationReferenceZ0Option_0;
				}
			}
			set
			{
				short num = (short)324796061;
				short num2 = num;
				num = (short)1038483101;
				switch (num2 == num)
				{
				default:
					num = (short)186318849;
					if (num == 0)
					{
					}
					num = (short)804913152;
					num = (short)1047461888;
					if (num == 0)
					{
					}
					this.calibrationReferenceZ0Option_0 = value;
					this.NotifyPropertyChanged("CalRefZ0Option");
					return;
				}
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0008F1D8 File Offset: 0x0008D3D8
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0008F248 File Offset: 0x0008D448
		public string FilepathThru
		{
			get
			{
				short num = (short)523775382;
				short num2 = num;
				num = (short)1353461142;
				switch (num2 == num)
				{
				default:
					num = (short)2060910593;
					if (num == 0)
					{
					}
					num = (short)1190658048;
					num = (short)385089536;
					if (num == 0)
					{
					}
					return this.string_1;
				}
			}
			set
			{
				short num = (short)1309217652;
				short num2 = num;
				num = (short)1930105716;
				switch (num2 == num)
				{
				default:
					num = (short)1323106304;
					if (num == 0)
					{
					}
					num = (short)1937244160;
					num = (short)594280449;
					if (num == 0)
					{
					}
					this.string_1 = value;
					this.NotifyPropertyChanged("FilepathThru");
					return;
				}
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0008F2C4 File Offset: 0x0008D4C4
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0008F334 File Offset: 0x0008D534
		public string FilepathOpen
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1153127311;
				short num2 = num;
				num = (short)792155023;
				switch (num2 == num)
				{
				default:
					num = (short)1718091777;
					if (num == 0)
					{
					}
					num = (short)788004864;
					num = (short)752353280;
					if (num == 0)
					{
					}
					return this.string_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2042471631;
				short num2 = num;
				num = (short)1336190159;
				switch (num2 == num)
				{
				default:
					num = (short)2034368512;
					if (num == 0)
					{
					}
					num = (short)1284243456;
					num = (short)946864129;
					if (num == 0)
					{
					}
					this.string_2 = value;
					return;
				}
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0008F3A4 File Offset: 0x0008D5A4
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0008F414 File Offset: 0x0008D614
		public string FilepathFixtureA1
		{
			get
			{
				short num = (short)1836056577;
				if (num == 0)
				{
				}
				num = (short)1223788078;
				short num2 = num;
				num = (short)1748338222;
				switch (num2 == num)
				{
				default:
					num = (short)136839168;
					num = (short)117571584;
					if (num == 0)
					{
					}
					return this.string_3;
				}
			}
			set
			{
				short num = (short)584823420;
				short num2 = num;
				num = (short)1768206972;
				switch (num2 == num)
				{
				default:
					num = (short)1208287232;
					if (num == 0)
					{
					}
					num = (short)2113798144;
					num = (short)1539440641;
					if (num == 0)
					{
					}
					this.string_3 = value;
					return;
				}
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0008F484 File Offset: 0x0008D684
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0008F4F4 File Offset: 0x0008D6F4
		public string FilepathFixtureB1
		{
			get
			{
				short num = (short)1477365674;
				short num2 = num;
				num = (short)857657258;
				switch (num2 == num)
				{
				default:
					num = (short)902365184;
					if (num == 0)
					{
					}
					num = (short)1105133568;
					num = (short)1605107713;
					if (num == 0)
					{
					}
					return this.string_4;
				}
			}
			set
			{
				short num = (short)2030769680;
				short num2 = num;
				num = (short)1588074000;
				switch (num2 == num)
				{
				default:
					num = (short)1902051329;
					if (num == 0)
					{
					}
					num = (short)682754048;
					num = (short)1554317312;
					if (num == 0)
					{
					}
					this.string_4 = value;
					return;
				}
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0008F564 File Offset: 0x0008D764
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0008F5D4 File Offset: 0x0008D7D4
		public string FilepathDut
		{
			get
			{
				short num = (short)2075130435;
				short num2 = num;
				num = (short)1392769603;
				switch (num2 == num)
				{
				default:
					num = (short)436928512;
					if (num == 0)
					{
					}
					num = (short)92012544;
					num = (short)1322057729;
					if (num == 0)
					{
					}
					return this.string_5;
				}
			}
			set
			{
				short num = (short)1076176627;
				short num2 = num;
				num = (short)2089232115;
				switch (num2 == num)
				{
				default:
					num = (short)875626496;
					if (num == 0)
					{
					}
					num = (short)1966080;
					num = (short)977141761;
					if (num == 0)
					{
					}
					this.string_5 = value;
					this.NotifyPropertyChanged("FilepathDut");
					return;
				}
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0008F650 File Offset: 0x0008D850
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0008F6C0 File Offset: 0x0008D8C0
		public string FilepathAfredut
		{
			get
			{
				short num = (short)582214294;
				short num2 = num;
				num = (short)599581334;
				switch (num2 == num)
				{
				default:
					num = (short)139395073;
					if (num == 0)
					{
					}
					num = (short)1134428160;
					num = (short)2010644480;
					if (num == 0)
					{
					}
					return this.string_6;
				}
			}
			set
			{
				short num = (short)936102247;
				short num2 = num;
				num = (short)1812056423;
				switch (num2 == num)
				{
				default:
					num = (short)1170341889;
					if (num == 0)
					{
					}
					num = (short)1156775936;
					num = (short)1080229888;
					if (num == 0)
					{
					}
					this.string_6 = value;
					this.NotifyPropertyChanged("FilepathAfredut");
					return;
				}
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0008F73C File Offset: 0x0008D93C
		public bool SameFilepaths(BatchedAFRCfg fpaths)
		{
			short num = (short)2092630019;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (fpaths.string_5.ToLower() != this.string_5.ToLower())
					{
						num = (short)823590917;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1912209409;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (fpaths.string_6.ToLower() != this.string_6.ToLower())
					{
						num = (short)643825671;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return true;
				case 2:
					return false;
				case 4:
				{
					num = (short)2036941140;
					short num3 = num;
					num = (short)556482900;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_9E;
					}
					goto Block_2;
				}
				case 5:
					goto IL_17E;
				case 6:
					if (fpaths.string_1.ToLower() != this.string_1.ToLower())
					{
						num = (short)1251475458;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)183828480;
					num = (short)429850624;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					return false;
				}
				IL_9E:
				if (this == fpaths)
				{
					num = (short)113246212;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)629276678;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)1424883712;
			if (num == 0)
			{
			}
			return true;
			IL_17E:
			num = (short)2134638593;
			if (num == 0)
			{
			}
			return false;
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0008F8DC File Offset: 0x0008DADC
		public static string NameOfXElement
		{
			get
			{
				short num = (short)150528635;
				short num2 = num;
				num = (short)859234939;
				switch (num2 == num)
				{
				default:
					num = (short)423821312;
					if (num == 0)
					{
					}
					num = (short)972947456;
					num = (short)1624440833;
					if (num == 0)
					{
					}
					return "BatchedAFRCfg";
				}
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0008F94C File Offset: 0x0008DB4C
		public XElement ToXElement()
		{
			XElement xelement;
			for (;;)
			{
				xelement = new XElement(BatchedAFRCfg.NameOfXElement, new object[]
				{
					new XAttribute("characterizationMethod", CharacterizationMethod.FixAB_OneThruEquIL),
					new XAttribute("calRefZ0Option", this.calibrationReferenceZ0Option_0)
				});
				xelement.Add(new XElement("Thru", new XAttribute("filePath", this.string_1)));
				xelement.Add(new XElement("Dut", new XAttribute("filePath", this.string_5)));
				xelement.Add(new XElement("Afredut", new XAttribute("filePath", this.string_6)));
				short num = (short)660602882;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1496186880;
						num = (short)1464405002;
						short num3 = num;
						num = (short)587271178;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_60;
						default:
							num = (short)741277696;
							if (num == 0)
							{
							}
							xelement.Add(new XElement("FixtureA1", new XAttribute("filePath", this.string_3)));
							num = (short)212533253;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						xelement.Add(new XElement("FixtureB1", new XAttribute("filePath", this.string_4)));
						num = (short)169738243;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1922760705;
						if (num == 0)
						{
						}
						if (!string.IsNullOrWhiteSpace(this.string_3))
						{
							goto IL_60;
						}
						goto IL_06;
					case 3:
						return xelement;
					case 4:
						if (!string.IsNullOrWhiteSpace(this.string_4))
						{
							num = (short)1047724033;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return xelement;
					case 5:
						goto IL_06;
					}
					break;
					IL_06:
					num = (short)1236729860;
					num2 = (int)((IntPtr)num);
					continue;
					IL_60:
					num = (short)1177157632;
					num2 = (int)((IntPtr)num);
				}
			}
			return xelement;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0008FB94 File Offset: 0x0008DD94
		public static BatchedAFRCfg CreateFrom(XElement xelement_0)
		{
			short num;
			BatchedAFRCfg result;
			try
			{
				num = (short)475987968;
				switch (num)
				{
				default:
				{
					num = (short)668860430;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						BatchedAFRCfg batchedAFRCfg;
						XElement xelement;
						XElement xelement2;
						switch (num2)
						{
						case 0:
						{
							XAttribute xattribute;
							batchedAFRCfg.string_4 = xattribute.Value;
							num = (short)1567162386;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							batchedAFRCfg.calibrationReferenceZ0Option_0 = CalibrationReferenceZ0Option.SystemZ0;
							num = (short)973275144;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						case 8:
							goto IL_23A;
						case 3:
							goto IL_3CA;
						case 4:
						{
							XAttribute xattribute2 = xelement.Attribute("filePath");
							num = (short)322306060;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							num = (short)618987530;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							break;
						case 7:
							if (xelement2 != null)
							{
								num = (short)542113809;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B2;
						case 9:
							if (xelement_0.Attribute("calRefZ0Option") != null)
							{
								num = (short)1791426565;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_23A;
						case 10:
							if (string.Compare(xelement_0.Attribute("calRefZ0Option").Value, "SystemZ0", true) == 0)
							{
								num = (short)793444353;
								num2 = (int)((IntPtr)num);
								continue;
							}
							batchedAFRCfg.calibrationReferenceZ0Option_0 = CalibrationReferenceZ0Option.MeasuredFixtureZ0;
							num = (short)1532690434;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						{
							XAttribute xattribute;
							if (xattribute != null)
							{
								num = (short)259522560;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_B2;
						}
						case 12:
						{
							XAttribute xattribute2;
							if (xattribute2 != null)
							{
								num = (short)919928851;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10E;
						}
						case 13:
							goto IL_3CC;
						case 14:
							goto IL_136;
						case 15:
							goto IL_10E;
						case 16:
							if (xelement != null)
							{
								num = (short)1184956420;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_10E;
						case 17:
						{
							XAttribute xattribute = xelement2.Attribute("filePath");
							num = (short)496435211;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 18:
							goto IL_B2;
						case 19:
						{
							num = (short)166145926;
							short num3 = num;
							num = (short)1357066118;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								num = (short)876347392;
								if (num == 0)
								{
								}
								XAttribute xattribute2;
								batchedAFRCfg.string_3 = xattribute2.Value;
								num = (short)2027356175;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
						}
						default:
							goto IL_136;
						}
						result = null;
						num = (short)1418461197;
						num2 = (int)((IntPtr)num);
						continue;
						IL_B2:
						result = batchedAFRCfg;
						num = (short)793837571;
						num2 = (int)((IntPtr)num);
						continue;
						IL_10E:
						xelement2 = xelement_0.Element("FixtureB1");
						num = (short)842334215;
						num2 = (int)((IntPtr)num);
						continue;
						IL_136:
						if (xelement_0.Name != "BatchedAFRCfg")
						{
							num = (short)873529350;
							num2 = (int)((IntPtr)num);
							continue;
						}
						batchedAFRCfg = new BatchedAFRCfg();
						num = (short)1343094793;
						num2 = (int)((IntPtr)num);
						continue;
						IL_23A:
						batchedAFRCfg.string_1 = xelement_0.Element("Thru").Attribute("filePath").Value;
						batchedAFRCfg.string_5 = xelement_0.Element("Dut").Attribute("filePath").Value;
						batchedAFRCfg.string_6 = xelement_0.Element("Afredut").Attribute("filePath").Value;
						xelement = xelement_0.Element("FixtureA1");
						num = (short)1994719248;
						num2 = (int)((IntPtr)num);
					}
					IL_3CA:
					IL_3CC:
					break;
				}
				}
			}
			catch
			{
				result = null;
			}
			num = (short)1582301184;
			num = (short)587726849;
			if (num == 0)
			{
			}
			return result;
		}

		// Token: 0x040002C2 RID: 706
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x040002C3 RID: 707
		private string string_0 = "Keysight Technologies, PLTS";

		// Token: 0x040002C4 RID: 708
		private CalibrationReferenceZ0Option calibrationReferenceZ0Option_0 = CalibrationReferenceZ0Option.MeasuredFixtureZ0;

		// Token: 0x040002C5 RID: 709
		private string string_1 = string.Empty;

		// Token: 0x040002C6 RID: 710
		[CompilerGenerated]
		private string string_2;

		// Token: 0x040002C7 RID: 711
		private string string_3 = string.Empty;

		// Token: 0x040002C8 RID: 712
		private string string_4 = string.Empty;

		// Token: 0x040002C9 RID: 713
		private string string_5 = string.Empty;

		// Token: 0x040002CA RID: 714
		private string string_6 = string.Empty;
	}
}
