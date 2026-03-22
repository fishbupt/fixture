using System;
using System.Xml.Linq;
using AFR.Data;

namespace AFR
{
	// Token: 0x0200003F RID: 63
	public class UserPresetDescribeFixture
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x00052928 File Offset: 0x00050B28
		public UserPresetDescribeFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("FixInputsOption") == null)
			{
				this.xelement_0.Add(new XElement("FixInputsOption", SignalingModes.SingleEnded));
			}
			if (this.xelement_0.Element("NumOfFixtures") == null)
			{
				this.xelement_0.Add(new XElement("NumOfFixtures", 2));
			}
			if (this.xelement_0.Element("CalRefZ0Option") == null)
			{
				this.xelement_0.Add(new XElement("CalRefZ0Option", PresetCalRefZ0Option.SystemZ0));
			}
			if (this.xelement_0.Element("AdvancedSettingsExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsExpanded", false));
			}
			if (this.xelement_0.Element("CorrectMatch") == null)
			{
				this.xelement_0.Add(new XElement("CorrectMatch", true));
			}
			if (this.xelement_0.Element("CorrectLength") == null)
			{
				this.xelement_0.Add(new XElement("CorrectLength", false));
			}
			if (this.xelement_0.Element("BandLimitedDevice") == null)
			{
				this.xelement_0.Add(new XElement("BandLimitedDevice", false));
			}
			if (this.xelement_0.Element("FixtureRefZValue") == null)
			{
				this.xelement_0.Add(new XElement("FixtureRefZValue", 50.0));
			}
			if (this.xelement_0.Element("UseFixturedDut") == null)
			{
				this.xelement_0.Add(new XElement("UseFixturedDut", false));
			}
			if (this.xelement_0.Element("UseThrus") == null)
			{
				this.xelement_0.Add(new XElement("UseThrus", false));
			}
			if (this.xelement_0.Element("SetSysZ") == null)
			{
				this.xelement_0.Add(new XElement("SetSysZ", false));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00052BA8 File Offset: 0x00050DA8
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00052C5C File Offset: 0x00050E5C
		public SignalingModes FixInputsOption
		{
			get
			{
				short num;
				SignalingModes result;
				try
				{
					num = (short)1306232386;
					short num2 = num;
					num = (short)410814018;
					switch (num2 == num)
					{
					default:
						num = (short)729874432;
						if (num == 0)
						{
						}
						result = (SignalingModes)Enum.Parse(typeof(SignalingModes), this.xelement_0.Element("FixInputsOption").Value, true);
						break;
					}
				}
				catch
				{
					result = SignalingModes.SingleEnded;
				}
				num = (short)1416888321;
				if (num == 0)
				{
				}
				num = (short)1681522688;
				return result;
			}
			set
			{
				short num = (short)1732873372;
				short num2 = num;
				num = (short)1255115932;
				switch (num2 == num)
				{
				default:
					num = (short)827523072;
					if (num == 0)
					{
					}
					num = (short)375062529;
					if (num == 0)
					{
					}
					num = (short)1446510592;
					this.xelement_0.Element("FixInputsOption").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00052CEC File Offset: 0x00050EEC
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00052D90 File Offset: 0x00050F90
		public int NumOfFixtures
		{
			get
			{
				short num;
				int result;
				try
				{
					num = (short)1488662474;
					short num2 = num;
					num = (short)1301426122;
					switch (num2 == num)
					{
					default:
						num = (short)1245642753;
						if (num == 0)
						{
						}
						num = (short)1106182144;
						if (num == 0)
						{
						}
						result = Convert.ToInt32(this.xelement_0.Element("NumOfFixtures").Value);
						break;
					}
				}
				catch
				{
					result = 2;
				}
				num = (short)1096548352;
				return result;
			}
			set
			{
				short num = (short)1341915137;
				if (num == 0)
				{
				}
				num = (short)570789266;
				short num2 = num;
				num = (short)854298002;
				switch (num2 == num)
				{
				default:
					num = (short)60227584;
					if (num == 0)
					{
					}
					num = (short)1973813248;
					this.xelement_0.Element("NumOfFixtures").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00052E1C File Offset: 0x0005101C
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00052ED0 File Offset: 0x000510D0
		public PresetCalRefZ0Option CalRefZ0Option
		{
			get
			{
				short num;
				PresetCalRefZ0Option result;
				try
				{
					num = (short)648033453;
					short num2 = num;
					num = (short)1784100013;
					switch (num2 == num)
					{
					default:
						num = (short)363724800;
						if (num == 0)
						{
						}
						result = (PresetCalRefZ0Option)Enum.Parse(typeof(PresetCalRefZ0Option), this.xelement_0.Element("CalRefZ0Option").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetCalRefZ0Option.SystemZ0;
				}
				num = (short)1697644545;
				if (num == 0)
				{
				}
				num = (short)1673396224;
				return result;
			}
			set
			{
				short num = (short)416353629;
				short num2 = num;
				num = (short)1490423133;
				switch (num2 == num)
				{
				default:
					num = (short)1729888256;
					if (num == 0)
					{
					}
					num = (short)945225729;
					if (num == 0)
					{
					}
					num = (short)1598554112;
					this.xelement_0.Element("CalRefZ0Option").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00052F60 File Offset: 0x00051160
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00053004 File Offset: 0x00051204
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1786769612;
					short num2 = num;
					num = (short)1649537228;
					switch (num2 == num)
					{
					default:
						num = (short)984875008;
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
				num = (short)1464205313;
				if (num == 0)
				{
				}
				num = (short)475660288;
				return result;
			}
			set
			{
				short num = (short)1878476453;
				short num2 = num;
				num = (short)1135167141;
				switch (num2 == num)
				{
				default:
					num = (short)1894055937;
					if (num == 0)
					{
					}
					num = (short)1580335104;
					if (num == 0)
					{
					}
					num = (short)1403256832;
					this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00053090 File Offset: 0x00051290
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x00053134 File Offset: 0x00051334
		public bool CorrectMatch
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1189092404;
					short num2 = num;
					num = (short)754457652;
					switch (num2 == num)
					{
					default:
						num = (short)436731904;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("CorrectMatch").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1756954625;
				if (num == 0)
				{
				}
				num = (short)865009664;
				return result;
			}
			set
			{
				short num = (short)1987685855;
				short num2 = num;
				num = (short)728935903;
				switch (num2 == num)
				{
				default:
					num = (short)26738689;
					if (num == 0)
					{
					}
					num = (short)1126432768;
					if (num == 0)
					{
					}
					num = (short)1626341376;
					this.xelement_0.Element("CorrectMatch").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x000531C0 File Offset: 0x000513C0
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00053264 File Offset: 0x00051464
		public bool CorrectLength
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)728605621;
					short num2 = num;
					num = (short)1590207413;
					switch (num2 == num)
					{
					default:
						num = (short)630325248;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("CorrectLength").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1784348673;
				if (num == 0)
				{
				}
				num = (short)2101084160;
				return result;
			}
			set
			{
				short num = (short)2060989313;
				short num2 = num;
				num = (short)1398682497;
				switch (num2 == num)
				{
				default:
					num = (short)69926913;
					if (num == 0)
					{
					}
					num = (short)548077568;
					if (num == 0)
					{
					}
					num = (short)139395072;
					this.xelement_0.Element("CorrectLength").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x000532F0 File Offset: 0x000514F0
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x00053394 File Offset: 0x00051594
		public bool BandLimitedDevice
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)81568572;
					short num2 = num;
					num = (short)460759868;
					switch (num2 == num)
					{
					default:
						num = (short)962002944;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("BandLimitedDevice").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1623982081;
				if (num == 0)
				{
				}
				num = (short)694419456;
				return result;
			}
			set
			{
				short num = (short)1661665281;
				if (num == 0)
				{
				}
				num = (short)1531726725;
				short num2 = num;
				num = (short)30755717;
				switch (num2 == num)
				{
				default:
					num = (short)164495360;
					if (num == 0)
					{
					}
					num = (short)1387266048;
					this.xelement_0.Element("BandLimitedDevice").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00053420 File Offset: 0x00051620
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x000534CC File Offset: 0x000516CC
		public double FixtureRefZValue
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)67601470;
					short num2 = num;
					num = (short)1734247486;
					switch (num2 == num)
					{
					default:
						num = (short)294912000;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Element("FixtureRefZValue").Value);
						break;
					}
				}
				catch
				{
					result = 50.0;
				}
				num = (short)924712961;
				if (num == 0)
				{
				}
				num = (short)94765056;
				return result;
			}
			set
			{
				short num = (short)942007287;
				short num2 = num;
				num = (short)1719067639;
				switch (num2 == num)
				{
				default:
					num = (short)1352859649;
					if (num == 0)
					{
					}
					num = (short)1895825408;
					if (num == 0)
					{
					}
					num = (short)1036713984;
					this.xelement_0.Element("FixtureRefZValue").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00053558 File Offset: 0x00051758
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x000535FC File Offset: 0x000517FC
		public bool UseFixturedDut
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)754415631;
					short num2 = num;
					num = (short)5470223;
					switch (num2 == num)
					{
					default:
						num = (short)1178992640;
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
				num = (short)1099825153;
				if (num == 0)
				{
				}
				num = (short)1337917440;
				return result;
			}
			set
			{
				short num = (short)1866480008;
				short num2 = num;
				num = (short)700791176;
				switch (num2 == num)
				{
				default:
					num = (short)889651201;
					if (num == 0)
					{
					}
					num = (short)1369178112;
					if (num == 0)
					{
					}
					num = (short)910229504;
					this.xelement_0.Element("UseFixturedDut").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00053688 File Offset: 0x00051888
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0005372C File Offset: 0x0005192C
		public bool UseThrus
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)931542789;
					short num2 = num;
					num = (short)353580805;
					switch (num2 == num)
					{
					default:
						num = (short)856883200;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("UseThrus").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)831586305;
				if (num == 0)
				{
				}
				num = (short)2064056320;
				return result;
			}
			set
			{
				short num = (short)1474822145;
				if (num == 0)
				{
				}
				num = (short)2046554699;
				short num2 = num;
				num = (short)1326314059;
				switch (num2 == num)
				{
				default:
					num = (short)701562880;
					if (num == 0)
					{
					}
					num = (short)1285292032;
					this.xelement_0.Element("UseThrus").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x000537B8 File Offset: 0x000519B8
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0005385C File Offset: 0x00051A5C
		public bool SetSysZ
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2043543553;
					if (num == 0)
					{
					}
					num = (short)1636983198;
					short num2 = num;
					num = (short)846881182;
					switch (num2 == num)
					{
					default:
						num = (short)721223680;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("SetSysZ").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1455292416;
				return result;
			}
			set
			{
				short num = (short)26869761;
				if (num == 0)
				{
				}
				num = (short)1245500425;
				short num2 = num;
				num = (short)585815049;
				switch (num2 == num)
				{
				default:
					num = (short)1163001856;
					if (num == 0)
					{
					}
					num = (short)1233649664;
					this.xelement_0.Element("SetSysZ").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000191 RID: 401
		private readonly XElement xelement_0;
	}
}
