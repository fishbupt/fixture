using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000041 RID: 65
	public class UserPresetMeasureStandards
	{
		// Token: 0x06000540 RID: 1344 RVA: 0x00054F74 File Offset: 0x00053174
		public UserPresetMeasureStandards(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("File2XThru") == null)
			{
				this.xelement_0.Add(new XElement("File2XThru", string.Empty));
			}
			if (this.xelement_0.Element("File2nd2XThru") == null)
			{
				this.xelement_0.Add(new XElement("File2nd2XThru", string.Empty));
			}
			if (this.xelement_0.Element("FileFixturedDut") == null)
			{
				this.xelement_0.Add(new XElement("FileFixturedDut", string.Empty));
			}
			if (this.xelement_0.Element("FileOpenA1") == null)
			{
				this.xelement_0.Add(new XElement("FileOpenA1", string.Empty));
			}
			if (this.xelement_0.Element("FileOpenB1") == null)
			{
				this.xelement_0.Add(new XElement("FileOpenB1", string.Empty));
			}
			if (this.xelement_0.Element("FileShortA1") == null)
			{
				this.xelement_0.Add(new XElement("FileShortA1", string.Empty));
			}
			if (this.xelement_0.Element("FileShortB1") == null)
			{
				this.xelement_0.Add(new XElement("FileShortB1", string.Empty));
			}
			if (this.xelement_0.Element("RemappedPorts") == null)
			{
				this.xelement_0.Add(new XElement("RemappedPorts", string.Empty));
			}
			if (this.xelement_0.Element("ZASingleEnded") == null)
			{
				this.xelement_0.Add(new XElement("ZASingleEnded", 0));
			}
			if (this.xelement_0.Element("ZBSingleEnded") == null)
			{
				this.xelement_0.Add(new XElement("ZBSingleEnded", 0));
			}
			if (this.xelement_0.Element("ZADifferential") == null)
			{
				this.xelement_0.Add(new XElement("ZADifferential", 0));
			}
			if (this.xelement_0.Element("ZBDifferential") == null)
			{
				this.xelement_0.Add(new XElement("ZBDifferential", 0));
			}
			if (this.xelement_0.Element("ZACommonMode") == null)
			{
				this.xelement_0.Add(new XElement("ZACommonMode", 0));
			}
			if (this.xelement_0.Element("ZBCommonMode") == null)
			{
				this.xelement_0.Add(new XElement("ZBCommonMode", 0));
			}
			if (this.xelement_0.Element("ImMethod") == null)
			{
				this.xelement_0.Add(new XElement("ImMethod", PresetImpedanceMethod.Default));
			}
			if (this.xelement_0.Element("ZMarkerXValue") == null)
			{
				this.xelement_0.Add(new XElement("ZMarkerXValue", 0));
			}
			if (this.xelement_0.Element("FixtureAGate") == null)
			{
				this.xelement_0.Add(new XElement("FixtureAGate", 0));
			}
			if (this.xelement_0.Element("FixtureBGate") == null)
			{
				this.xelement_0.Add(new XElement("FixtureBGate", 0));
			}
			if (this.xelement_0.Element("FixtureALength") == null)
			{
				this.xelement_0.Add(new XElement("FixtureALength", 0));
			}
			if (this.xelement_0.Element("FixtureBLength") == null)
			{
				this.xelement_0.Add(new XElement("FixtureBLength", 0));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x000553D4 File Offset: 0x000535D4
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00055458 File Offset: 0x00053658
		public string File2XThru
		{
			get
			{
				short num = (short)527304297;
				short num2 = num;
				num = (short)1921648233;
				switch (num2 == num)
				{
				default:
					num = (short)1705705473;
					if (num == 0)
					{
					}
					num = (short)843186176;
					if (num == 0)
					{
					}
					num = (short)414384128;
					return this.xelement_0.Element("File2XThru").Value;
				}
			}
			set
			{
				short num = (short)1356444217;
				short num2 = num;
				num = (short)684438073;
				switch (num2 == num)
				{
				default:
					num = (short)120782849;
					if (num == 0)
					{
					}
					num = (short)1187184640;
					if (num == 0)
					{
					}
					num = (short)1339949056;
					this.xelement_0.Element("File2XThru").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000554DC File Offset: 0x000536DC
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00055560 File Offset: 0x00053760
		public string File2nd2XThru
		{
			get
			{
				short num = (short)671860413;
				short num2 = num;
				num = (short)1378338493;
				switch (num2 == num)
				{
				default:
					num = (short)1792409601;
					if (num == 0)
					{
					}
					num = (short)830078976;
					if (num == 0)
					{
					}
					num = (short)1071054848;
					return this.xelement_0.Element("File2nd2XThru").Value;
				}
			}
			set
			{
				short num = (short)959833150;
				short num2 = num;
				num = (short)489415742;
				switch (num2 == num)
				{
				default:
					num = (short)96862209;
					if (num == 0)
					{
					}
					num = (short)1169948672;
					if (num == 0)
					{
					}
					num = (short)372834304;
					this.xelement_0.Element("File2nd2XThru").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000555E4 File Offset: 0x000537E4
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00055668 File Offset: 0x00053868
		public string FileFixturedDut
		{
			get
			{
				short num = (short)371318530;
				short num2 = num;
				num = (short)1190584066;
				switch (num2 == num)
				{
				default:
					num = (short)1546387456;
					if (num == 0)
					{
					}
					num = (short)1577910273;
					if (num == 0)
					{
					}
					num = (short)1237450752;
					return this.xelement_0.Element("FileFixturedDut").Value;
				}
			}
			set
			{
				short num = (short)555679745;
				if (num == 0)
				{
				}
				num = (short)642703475;
				short num2 = num;
				num = (short)1453252723;
				switch (num2 == num)
				{
				default:
					num = (short)921239552;
					if (num == 0)
					{
					}
					num = (short)942211072;
					this.xelement_0.Element("FileFixturedDut").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x000556EC File Offset: 0x000538EC
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00055770 File Offset: 0x00053970
		public string FileOpenA1
		{
			get
			{
				short num = (short)1984424977;
				short num2 = num;
				num = (short)1350298641;
				switch (num2 == num)
				{
				default:
					num = (short)1305346049;
					if (num == 0)
					{
					}
					num = (short)1540161536;
					if (num == 0)
					{
					}
					num = (short)842465280;
					return this.xelement_0.Element("FileOpenA1").Value;
				}
			}
			set
			{
				short num = (short)961052237;
				short num2 = num;
				num = (short)148667981;
				switch (num2 == num)
				{
				default:
					num = (short)1905393665;
					if (num == 0)
					{
					}
					num = (short)1784283136;
					if (num == 0)
					{
					}
					num = (short)2005794816;
					this.xelement_0.Element("FileOpenA1").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x000557F4 File Offset: 0x000539F4
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00055878 File Offset: 0x00053A78
		public string FileOpenB1
		{
			get
			{
				short num = (short)1973457544;
				short num2 = num;
				num = (short)673682056;
				switch (num2 == num)
				{
				default:
					num = (short)2139422721;
					if (num == 0)
					{
					}
					num = (short)465108992;
					if (num == 0)
					{
					}
					num = (short)1630994432;
					return this.xelement_0.Element("FileOpenB1").Value;
				}
			}
			set
			{
				short num = (short)1655733632;
				short num2 = num;
				num = (short)109477248;
				switch (num2 == num)
				{
				default:
					num = (short)180224000;
					if (num == 0)
					{
					}
					num = (short)1654521857;
					if (num == 0)
					{
					}
					num = (short)201850880;
					this.xelement_0.Element("FileOpenB1").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x000558FC File Offset: 0x00053AFC
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00055980 File Offset: 0x00053B80
		public string FileShortA1
		{
			get
			{
				short num = (short)598671361;
				if (num == 0)
				{
				}
				num = (short)340105213;
				short num2 = num;
				num = (short)865376253;
				switch (num2 == num)
				{
				default:
					num = (short)732037120;
					if (num == 0)
					{
					}
					num = (short)253034496;
					return this.xelement_0.Element("FileShortA1").Value;
				}
			}
			set
			{
				short num = (short)706160303;
				short num2 = num;
				num = (short)561915567;
				switch (num2 == num)
				{
				default:
					num = (short)1085603840;
					if (num == 0)
					{
					}
					num = (short)1867055105;
					if (num == 0)
					{
					}
					num = (short)606011392;
					this.xelement_0.Element("FileShortA1").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00055A04 File Offset: 0x00053C04
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00055A88 File Offset: 0x00053C88
		public string FileShortB1
		{
			get
			{
				short num = (short)1174744950;
				short num2 = num;
				num = (short)1569271670;
				switch (num2 == num)
				{
				default:
					num = (short)586219521;
					if (num == 0)
					{
					}
					num = (short)1100218368;
					if (num == 0)
					{
					}
					num = (short)319160320;
					return this.xelement_0.Element("FileShortB1").Value;
				}
			}
			set
			{
				short num = (short)1280311297;
				if (num == 0)
				{
				}
				num = (short)2113179446;
				short num2 = num;
				num = (short)1077251894;
				switch (num2 == num)
				{
				default:
					num = (short)564199424;
					if (num == 0)
					{
					}
					num = (short)1242169344;
					this.xelement_0.Element("FileShortB1").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00055B0C File Offset: 0x00053D0C
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00055B90 File Offset: 0x00053D90
		public string RemappedPorts
		{
			get
			{
				short num = (short)836264524;
				short num2 = num;
				num = (short)307913292;
				switch (num2 == num)
				{
				default:
					num = (short)148701185;
					if (num == 0)
					{
					}
					num = (short)2116419584;
					if (num == 0)
					{
					}
					num = (short)1658650624;
					return this.xelement_0.Element("RemappedPorts").Value;
				}
			}
			set
			{
				short num = (short)1886712200;
				short num2 = num;
				num = (short)2016604552;
				switch (num2 == num)
				{
				default:
					num = (short)1386807297;
					if (num == 0)
					{
					}
					num = (short)1493368832;
					if (num == 0)
					{
					}
					num = (short)344850432;
					this.xelement_0.Element("RemappedPorts").Value = value;
					return;
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00055C14 File Offset: 0x00053E14
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00055CC0 File Offset: 0x00053EC0
		public double ZASingleEnded
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2054661237;
					short num2 = num;
					num = (short)807183477;
					switch (num2 == num)
					{
					default:
						num = (short)863436800;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZASingleEnded").Value);
						break;
					}
				}
				catch
				{
					result = 50.0;
				}
				num = (short)1143341056;
				num = (short)1852375041;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)675815428;
				short num2 = num;
				num = (short)567418884;
				switch (num2 == num)
				{
				default:
					num = (short)1492844545;
					if (num == 0)
					{
					}
					num = (short)397082624;
					if (num == 0)
					{
					}
					num = (short)480968704;
					this.xelement_0.Element("ZASingleEnded").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00055D4C File Offset: 0x00053F4C
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00055DF8 File Offset: 0x00053FF8
		public double ZBSingleEnded
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1005253661;
					short num2 = num;
					num = (short)2028860445;
					switch (num2 == num)
					{
					default:
						num = (short)1645412352;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZBSingleEnded").Value);
						break;
					}
				}
				catch
				{
					result = 50.0;
				}
				num = (short)1822294016;
				num = (short)1820131329;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1781202842;
				short num2 = num;
				num = (short)1500970906;
				switch (num2 == num)
				{
				default:
					num = (short)1406664705;
					if (num == 0)
					{
					}
					num = (short)1179779072;
					if (num == 0)
					{
					}
					num = (short)676397056;
					this.xelement_0.Element("ZBSingleEnded").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00055E84 File Offset: 0x00054084
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00055F30 File Offset: 0x00054130
		public double ZADifferential
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2111084609;
					short num2 = num;
					num = (short)2038667329;
					switch (num2 == num)
					{
					default:
						num = (short)901971968;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZADifferential").Value);
						break;
					}
				}
				catch
				{
					result = 100.0;
				}
				num = (short)1604124672;
				num = (short)1120272385;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)640763925;
				short num2 = num;
				num = (short)1194215445;
				switch (num2 == num)
				{
				default:
					num = (short)401211393;
					if (num == 0)
					{
					}
					num = (short)1935802368;
					if (num == 0)
					{
					}
					num = (short)218562560;
					this.xelement_0.Element("ZADifferential").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00055FBC File Offset: 0x000541BC
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00056068 File Offset: 0x00054268
		public double ZBDifferential
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1474623969;
					short num2 = num;
					num = (short)1392900577;
					switch (num2 == num)
					{
					default:
						num = (short)256180224;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZBDifferential").Value);
						break;
					}
				}
				catch
				{
					result = 100.0;
				}
				num = (short)4653056;
				num = (short)1446445057;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1876757660;
				short num2 = num;
				num = (short)1980370076;
				switch (num2 == num)
				{
				default:
					num = (short)401801217;
					if (num == 0)
					{
					}
					num = (short)1773404160;
					if (num == 0)
					{
					}
					num = (short)863174656;
					this.xelement_0.Element("ZBDifferential").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x000560F4 File Offset: 0x000542F4
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x000561A0 File Offset: 0x000543A0
		public double ZACommonMode
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1633922736;
					short num2 = num;
					num = (short)544255664;
					switch (num2 == num)
					{
					default:
						num = (short)784334848;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZACommonMode").Value);
						break;
					}
				}
				catch
				{
					result = 25.0;
				}
				num = (short)1097334784;
				num = (short)1509818369;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1101102268;
				short num2 = num;
				num = (short)1070628028;
				switch (num2 == num)
				{
				default:
					num = (short)1030750209;
					if (num == 0)
					{
					}
					num = (short)724369408;
					if (num == 0)
					{
					}
					num = (short)1118699520;
					this.xelement_0.Element("ZACommonMode").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0005622C File Offset: 0x0005442C
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x000562D8 File Offset: 0x000544D8
		public double ZBCommonMode
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)528133996;
					short num2 = num;
					num = (short)17149804;
					switch (num2 == num)
					{
					default:
						num = (short)1778843648;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZBCommonMode").Value);
						break;
					}
				}
				catch
				{
					result = 25.0;
				}
				num = (short)1411514368;
				num = (short)17891329;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1967586560;
				short num2 = num;
				num = (short)1585642752;
				switch (num2 == num)
				{
				default:
					num = (short)575930369;
					if (num == 0)
					{
					}
					num = (short)1633222656;
					if (num == 0)
					{
					}
					num = (short)670040064;
					this.xelement_0.Element("ZBCommonMode").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00056364 File Offset: 0x00054564
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00056418 File Offset: 0x00054618
		public PresetImpedanceMethod ImMethod
		{
			get
			{
				short num;
				PresetImpedanceMethod result;
				try
				{
					num = (short)1865772895;
					short num2 = num;
					num = (short)1858957151;
					switch (num2 == num)
					{
					default:
						num = (short)1321992192;
						if (num == 0)
						{
						}
						result = (PresetImpedanceMethod)Enum.Parse(typeof(PresetImpedanceMethod), this.xelement_0.Element("ImMethod").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetImpedanceMethod.Default;
				}
				num = (short)5832704;
				num = (short)788398081;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1313931265;
				if (num == 0)
				{
				}
				num = (short)577966038;
				short num2 = num;
				num = (short)1604653014;
				switch (num2 == num)
				{
				default:
					num = (short)121307136;
					if (num == 0)
					{
					}
					num = (short)1353056256;
					this.xelement_0.Element("ImMethod").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x000564A8 File Offset: 0x000546A8
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00056554 File Offset: 0x00054754
		public double ZMarkerXValue
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1283231782;
					short num2 = num;
					num = (short)278827046;
					switch (num2 == num)
					{
					default:
						num = (short)1600258048;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("ZMarkerXValue").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)2073886720;
				num = (short)723845121;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1036296435;
				short num2 = num;
				num = (short)128164083;
				switch (num2 == num)
				{
				default:
					num = (short)1194131457;
					if (num == 0)
					{
					}
					num = (short)444071936;
					if (num == 0)
					{
					}
					num = (short)2083323904;
					this.xelement_0.Element("ZMarkerXValue").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x000565E0 File Offset: 0x000547E0
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0005668C File Offset: 0x0005488C
		public double FixtureAGate
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1050385337;
					short num2 = num;
					num = (short)816028601;
					switch (num2 == num)
					{
					default:
						num = (short)269156352;
						if (num == 0)
						{
						}
						num = (short)1696202753;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("FixtureAGate").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)1139736576;
				return result;
			}
			set
			{
				short num = (short)830596505;
				short num2 = num;
				num = (short)707913113;
				switch (num2 == num)
				{
				default:
					num = (short)1701838849;
					if (num == 0)
					{
					}
					num = (short)1178468352;
					if (num == 0)
					{
					}
					num = (short)1383727104;
					this.xelement_0.Element("FixtureAGate").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00056718 File Offset: 0x00054918
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x000567C4 File Offset: 0x000549C4
		public double FixtureBGate
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)10751388;
					short num2 = num;
					num = (short)1718947228;
					switch (num2 == num)
					{
					default:
						num = (short)659685376;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("FixtureBGate").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)329777152;
				num = (short)2097086465;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1854996481;
				if (num == 0)
				{
				}
				num = (short)63780607;
				short num2 = num;
				num = (short)1646933759;
				switch (num2 == num)
				{
				default:
					num = (short)312672256;
					if (num == 0)
					{
					}
					num = (short)419692544;
					this.xelement_0.Element("FixtureBGate").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00056850 File Offset: 0x00054A50
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x000568FC File Offset: 0x00054AFC
		public double FixtureALength
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)164285432;
					short num2 = num;
					num = (short)685624312;
					switch (num2 == num)
					{
					default:
						num = (short)1256783872;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("FixtureALength").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)925696000;
				num = (short)1920204801;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1701665603;
				short num2 = num;
				num = (short)1064786755;
				switch (num2 == num)
				{
				default:
					num = (short)259457025;
					if (num == 0)
					{
					}
					num = (short)1104805888;
					if (num == 0)
					{
					}
					num = (short)958070784;
					this.xelement_0.Element("FixtureALength").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00056988 File Offset: 0x00054B88
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00056A34 File Offset: 0x00054C34
		public double FixtureBLength
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1953921288;
					short num2 = num;
					num = (short)2098297096;
					switch (num2 == num)
					{
					default:
						num = (short)764936192;
						if (num == 0)
						{
						}
						num = (short)217448449;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("FixtureBLength").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)1321992192;
				return result;
			}
			set
			{
				short num = (short)1326474487;
				short num2 = num;
				num = (short)1237673207;
				switch (num2 == num)
				{
				default:
					num = (short)958726145;
					if (num == 0)
					{
					}
					num = (short)581632000;
					if (num == 0)
					{
					}
					num = (short)1893728256;
					this.xelement_0.Element("FixtureBLength").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000193 RID: 403
		private readonly XElement xelement_0;
	}
}
