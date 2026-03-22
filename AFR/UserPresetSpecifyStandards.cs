using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000040 RID: 64
	public class UserPresetSpecifyStandards
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x000538E8 File Offset: 0x00051AE8
		public UserPresetSpecifyStandards(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("AdvancedSettingsExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsExpanded", false));
			}
			if (this.xelement_0.Element("AdvancedSettingsNPortExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsNPortExpanded", false));
			}
			if (this.xelement_0.Element("UseOpenA1") == null)
			{
				this.xelement_0.Add(new XElement("UseOpenA1", false));
			}
			if (this.xelement_0.Element("UseOpenB1") == null)
			{
				this.xelement_0.Add(new XElement("UseOpenB1", false));
			}
			if (this.xelement_0.Element("UseShortA1") == null)
			{
				this.xelement_0.Add(new XElement("UseShortA1", false));
			}
			if (this.xelement_0.Element("UseShortB1") == null)
			{
				this.xelement_0.Add(new XElement("UseShortB1", false));
			}
			if (this.xelement_0.Element("Use2XThru") == null)
			{
				this.xelement_0.Add(new XElement("Use2XThru", false));
			}
			if (this.xelement_0.Element("Use2nd2XThru") == null)
			{
				this.xelement_0.Add(new XElement("Use2nd2XThru", false));
			}
			if (this.xelement_0.Element("UseFixturedDut") == null)
			{
				this.xelement_0.Add(new XElement("UseFixturedDut", false));
			}
			if (this.xelement_0.Element("InFixtureThruType") == null)
			{
				this.xelement_0.Add(new XElement("InFixtureThruType", PresetThruTypesBetweenFixtures.KnownThru));
			}
			if (this.xelement_0.Element("InFixtureThruLen") == null)
			{
				this.xelement_0.Add(new XElement("InFixtureThruLen", 0));
			}
			if (this.xelement_0.Element("UseAllOpens") == null)
			{
				this.xelement_0.Add(new XElement("UseAllOpens", false));
			}
			if (this.xelement_0.Element("UseAllShorts") == null)
			{
				this.xelement_0.Add(new XElement("UseAllShorts", false));
			}
			if (this.xelement_0.Element("NPortOpenFixtureNames") == null)
			{
				this.xelement_0.Add(new XElement("NPortOpenFixtureNames", string.Empty));
			}
			if (this.xelement_0.Element("NPortShortFixtureNames") == null)
			{
				this.xelement_0.Add(new XElement("NPortShortFixtureNames", string.Empty));
			}
			if (this.xelement_0.Element("UseOneGroupThrus") == null)
			{
				this.xelement_0.Add(new XElement("UseOneGroupThrus", false));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00053C70 File Offset: 0x00051E70
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00053D14 File Offset: 0x00051F14
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1841350111;
					short num2 = num;
					num = (short)1578747359;
					switch (num2 == num)
					{
					default:
						num = (short)899481600;
						if (num == 0)
						{
						}
						num = (short)731643905;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("AdvancedSettingsExpanded").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)21889024;
				return result;
			}
			set
			{
				short num = (short)2053655435;
				short num2 = num;
				num = (short)718949259;
				switch (num2 == num)
				{
				default:
					num = (short)845873152;
					if (num == 0)
					{
					}
					num = (short)154599425;
					if (num == 0)
					{
					}
					num = (short)2134376448;
					this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00053DA0 File Offset: 0x00051FA0
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00053E44 File Offset: 0x00052044
		public bool AdvancedSettingsNPortExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)727625359;
					short num2 = num;
					num = (short)1511370383;
					switch (num2 == num)
					{
					default:
						num = (short)2107768833;
						if (num == 0)
						{
						}
						num = (short)180158464;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("AdvancedSettingsNPortExpanded").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)316276736;
				return result;
			}
			set
			{
				short num = (short)1810191417;
				short num2 = num;
				num = (short)763712569;
				switch (num2 == num)
				{
				default:
					num = (short)1146355713;
					if (num == 0)
					{
					}
					num = (short)839909376;
					if (num == 0)
					{
					}
					num = (short)866975744;
					this.xelement_0.Element("AdvancedSettingsNPortExpanded").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00053ED0 File Offset: 0x000520D0
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00053F74 File Offset: 0x00052174
		public bool UseOpenA1
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)416096588;
					short num2 = num;
					num = (short)970269004;
					switch (num2 == num)
					{
					default:
						num = (short)416546816;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseOpenA1").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)751894529;
				if (num == 0)
				{
				}
				num = (short)81461248;
				return result;
			}
			set
			{
				short num = (short)2045145727;
				short num2 = num;
				num = (short)921531007;
				switch (num2 == num)
				{
				default:
					num = (short)550633472;
					if (num == 0)
					{
					}
					num = (short)2109472769;
					if (num == 0)
					{
					}
					num = (short)2037121024;
					this.xelement_0.Element("UseOpenA1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00054000 File Offset: 0x00052200
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x000540A4 File Offset: 0x000522A4
		public bool UseOpenB1
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1211479069;
					short num2 = num;
					num = (short)303805469;
					switch (num2 == num)
					{
					default:
						num = (short)2147287040;
						if (num == 0)
						{
						}
						num = (short)1146421249;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseOpenB1").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2014904320;
				return result;
			}
			set
			{
				short num = (short)485858995;
				short num2 = num;
				num = (short)1090690739;
				switch (num2 == num)
				{
				default:
					num = (short)1361510400;
					if (num == 0)
					{
					}
					num = (short)1729429505;
					if (num == 0)
					{
					}
					num = (short)418316288;
					this.xelement_0.Element("UseOpenB1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00054130 File Offset: 0x00052330
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x000541D4 File Offset: 0x000523D4
		public bool UseShortA1
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)844043746;
					short num2 = num;
					num = (short)2135889378;
					switch (num2 == num)
					{
					default:
						num = (short)787677184;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseShortA1").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)424869889;
				if (num == 0)
				{
				}
				num = (short)426180608;
				return result;
			}
			set
			{
				short num = (short)2121366789;
				short num2 = num;
				num = (short)915569925;
				switch (num2 == num)
				{
				default:
					num = (short)519438337;
					if (num == 0)
					{
					}
					num = (short)2112684032;
					if (num == 0)
					{
					}
					num = (short)1731264512;
					this.xelement_0.Element("UseShortA1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00054260 File Offset: 0x00052460
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00054304 File Offset: 0x00052504
		public bool UseShortB1
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1699480586;
					short num2 = num;
					num = (short)2085159946;
					switch (num2 == num)
					{
					default:
						num = (short)166461440;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseShortB1").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)38404097;
				if (num == 0)
				{
				}
				num = (short)1829175296;
				return result;
			}
			set
			{
				short num = (short)395908102;
				short num2 = num;
				num = (short)883102726;
				switch (num2 == num)
				{
				default:
					num = (short)2016477184;
					if (num == 0)
					{
					}
					num = (short)1510473729;
					if (num == 0)
					{
					}
					num = (short)1842216960;
					this.xelement_0.Element("UseShortB1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00054390 File Offset: 0x00052590
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00054434 File Offset: 0x00052634
		public bool Use2XThru
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)625011000;
					short num2 = num;
					num = (short)377809208;
					switch (num2 == num)
					{
					default:
						num = (short)1895890944;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("Use2XThru").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)299433985;
				if (num == 0)
				{
				}
				num = (short)556924928;
				return result;
			}
			set
			{
				short num = (short)1751384065;
				if (num == 0)
				{
				}
				num = (short)1512608437;
				short num2 = num;
				num = (short)1752273589;
				switch (num2 == num)
				{
				default:
					num = (short)443940864;
					if (num == 0)
					{
					}
					num = (short)115802112;
					this.xelement_0.Element("Use2XThru").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000544C0 File Offset: 0x000526C0
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00054564 File Offset: 0x00052764
		public bool Use2nd2XThru
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1787232257;
					if (num == 0)
					{
					}
					num = (short)2066956162;
					short num2 = num;
					num = (short)1101676418;
					switch (num2 == num)
					{
					default:
						num = (short)842661888;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("Use2nd2XThru").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)442105856;
				return result;
			}
			set
			{
				short num = (short)504518667;
				short num2 = num;
				num = (short)801134603;
				switch (num2 == num)
				{
				default:
					num = (short)1460666369;
					if (num == 0)
					{
					}
					num = (short)385941504;
					if (num == 0)
					{
					}
					num = (short)556597248;
					this.xelement_0.Element("Use2nd2XThru").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x000545F0 File Offset: 0x000527F0
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00054694 File Offset: 0x00052894
		public bool UseFixturedDut
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1188250987;
					short num2 = num;
					num = (short)1932477803;
					switch (num2 == num)
					{
					default:
						num = (short)2100232192;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseFixturedDut").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)205914113;
				if (num == 0)
				{
				}
				num = (short)1530462208;
				return result;
			}
			set
			{
				short num = (short)1320957802;
				short num2 = num;
				num = (short)1411921770;
				switch (num2 == num)
				{
				default:
					num = (short)1389101057;
					if (num == 0)
					{
					}
					num = (short)804847616;
					if (num == 0)
					{
					}
					num = (short)190840832;
					this.xelement_0.Element("UseFixturedDut").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00054720 File Offset: 0x00052920
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x000547D4 File Offset: 0x000529D4
		public PresetThruTypesBetweenFixtures InFixtureThruType
		{
			get
			{
				short num;
				PresetThruTypesBetweenFixtures result;
				try
				{
					num = (short)181819913;
					short num2 = num;
					num = (short)231692809;
					switch (num2 == num)
					{
					default:
						num = (short)1431502848;
						if (num == 0)
						{
						}
						num = (short)173735937;
						if (num == 0)
						{
						}
						result = (PresetThruTypesBetweenFixtures)Enum.Parse(typeof(PresetThruTypesBetweenFixtures), this.xelement_0.Element("InFixtureThruType").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetThruTypesBetweenFixtures.KnownThru;
				}
				num = (short)617938944;
				return result;
			}
			set
			{
				short num = (short)1734154633;
				short num2 = num;
				num = (short)187177353;
				switch (num2 == num)
				{
				default:
					num = (short)94044161;
					if (num == 0)
					{
					}
					num = (short)1266548736;
					if (num == 0)
					{
					}
					num = (short)408420352;
					this.xelement_0.Element("InFixtureThruType").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00054864 File Offset: 0x00052A64
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00054910 File Offset: 0x00052B10
		public double InFixtureThruLen
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)358013479;
					short num2 = num;
					num = (short)867228199;
					switch (num2 == num)
					{
					default:
						num = (short)254410752;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("InFixtureThruLen").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)1999437825;
				if (num == 0)
				{
				}
				num = (short)900268032;
				return result;
			}
			set
			{
				short num = (short)984267074;
				short num2 = num;
				num = (short)970635586;
				switch (num2 == num)
				{
				default:
					num = (short)958791680;
					if (num == 0)
					{
					}
					num = (short)1810825217;
					if (num == 0)
					{
					}
					num = (short)1350959104;
					this.xelement_0.Element("InFixtureThruLen").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0005499C File Offset: 0x00052B9C
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00054A40 File Offset: 0x00052C40
		public bool UseAllOpens
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)50109659;
					short num2 = num;
					num = (short)1847041243;
					switch (num2 == num)
					{
					default:
						num = (short)1058865153;
						if (num == 0)
						{
						}
						num = (short)85131264;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseAllOpens").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)830341120;
				return result;
			}
			set
			{
				short num = (short)571080705;
				if (num == 0)
				{
				}
				num = (short)331428307;
				short num2 = num;
				num = (short)398668243;
				switch (num2 == num)
				{
				default:
					num = (short)292028416;
					if (num == 0)
					{
					}
					num = (short)200540160;
					this.xelement_0.Element("UseAllOpens").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00054ACC File Offset: 0x00052CCC
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00054B70 File Offset: 0x00052D70
		public bool UseAllShorts
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2057938125;
					short num2 = num;
					num = (short)2097849549;
					switch (num2 == num)
					{
					default:
						num = (short)1626734592;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseAllShorts").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2070675457;
				if (num == 0)
				{
				}
				num = (short)1587544064;
				return result;
			}
			set
			{
				short num = (short)1161101313;
				if (num == 0)
				{
				}
				num = (short)840311883;
				short num2 = num;
				num = (short)587408459;
				switch (num2 == num)
				{
				default:
					num = (short)1854930944;
					if (num == 0)
					{
					}
					num = (short)917372928;
					this.xelement_0.Element("UseAllShorts").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00054BFC File Offset: 0x00052DFC
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00054C9C File Offset: 0x00052E9C
		public string NPortOpenFixtureNames
		{
			get
			{
				short num;
				string result;
				try
				{
					num = (short)1368392479;
					short num2 = num;
					num = (short)683475743;
					switch (num2 == num)
					{
					default:
						num = (short)1191641089;
						if (num == 0)
						{
						}
						num = (short)2056257536;
						if (num == 0)
						{
						}
						result = this.xelement_0.Element("NPortOpenFixtureNames").Value;
						break;
					}
				}
				catch
				{
					result = string.Empty;
				}
				num = (short)70975488;
				return result;
			}
			set
			{
				short num = (short)1442817094;
				short num2 = num;
				num = (short)914072646;
				switch (num2 == num)
				{
				default:
					num = (short)1445265408;
					if (num == 0)
					{
					}
					num = (short)230555649;
					if (num == 0)
					{
					}
					num = (short)586088448;
					this.xelement_0.Element("NPortOpenFixtureNames").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00054D20 File Offset: 0x00052F20
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00054DC0 File Offset: 0x00052FC0
		public string NPortShortFixtureNames
		{
			get
			{
				short num;
				string result;
				try
				{
					num = (short)73600653;
					short num2 = num;
					num = (short)679087757;
					switch (num2 == num)
					{
					default:
						num = (short)1762525184;
						if (num == 0)
						{
						}
						result = this.xelement_0.Element("NPortShortFixtureNames").Value;
						break;
					}
				}
				catch
				{
					result = string.Empty;
				}
				num = (short)1459027968;
				num = (short)290783233;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1539405038;
				short num2 = num;
				num = (short)749958382;
				switch (num2 == num)
				{
				default:
					num = (short)1928593409;
					if (num == 0)
					{
					}
					num = (short)1018888192;
					if (num == 0)
					{
					}
					num = (short)1907949568;
					this.xelement_0.Element("NPortShortFixtureNames").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00054E44 File Offset: 0x00053044
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00054EE8 File Offset: 0x000530E8
		public bool UseOneGroupThrus
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)80994636;
					short num2 = num;
					num = (short)1242292556;
					switch (num2 == num)
					{
					default:
						num = (short)1677787136;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseOneGroupThrus").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)832438272;
				num = (short)1157627905;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1865227889;
				short num2 = num;
				num = (short)1273437809;
				switch (num2 == num)
				{
				default:
					num = (short)1410793473;
					if (num == 0)
					{
					}
					num = (short)702676992;
					if (num == 0)
					{
					}
					num = (short)767885312;
					this.xelement_0.Element("UseOneGroupThrus").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000192 RID: 402
		private readonly XElement xelement_0;
	}
}
