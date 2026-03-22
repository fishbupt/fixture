using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x0200004B RID: 75
	public class UserPresetGeneralConfig
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x00059A90 File Offset: 0x00057C90
		public UserPresetGeneralConfig(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Element("TimeDomainSettings") == null)
			{
				this.xelement_0.Add(new XElement("TimeDomainSettings"));
				flag = true;
			}
			if (this.xelement_0.Attribute("AutoIterateIfMethodChecked") == null)
			{
				this.xelement_0.Add(new XAttribute("AutoIterateIfMethodChecked", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("AutoIterateIfZ0Set") == null)
			{
				this.xelement_0.Add(new XAttribute("AutoIterateIfZ0Set", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("Tolerance") == null)
			{
				this.xelement_0.Add(new XAttribute("Tolerance", 0.1));
				flag = true;
			}
			if (this.xelement_0.Attribute("NumOfIterations") == null)
			{
				this.xelement_0.Add(new XAttribute("NumOfIterations", 10));
				flag = true;
			}
			if (this.xelement_0.Attribute("CorrectImpedance") == null)
			{
				this.xelement_0.Add(new XAttribute("CorrectImpedance", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnableModeConversion") == null)
			{
				this.xelement_0.Add(new XAttribute("EnableModeConversion", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnableFineTuning") == null)
			{
				this.xelement_0.Add(new XAttribute("EnableFineTuning", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnableEnhancedImpedanceIteration") == null)
			{
				this.xelement_0.Add(new XAttribute("EnableEnhancedImpedanceIteration", true));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00059CC0 File Offset: 0x00057EC0
		public TDomainSettings SettingsTD
		{
			get
			{
				short num = (short)1546565279;
				short num2 = num;
				num = (short)747288223;
				switch (num2 == num)
				{
				default:
					num = (short)1066729472;
					if (num == 0)
					{
					}
					num = (short)1639645184;
					num = (short)764608513;
					if (num == 0)
					{
					}
					return new TDomainSettings(this.xelement_0.Element("TimeDomainSettings"));
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00059D44 File Offset: 0x00057F44
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00059DE8 File Offset: 0x00057FE8
		public bool AutoIterateIfMethodChecked
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)568215438;
					short num2 = num;
					num = (short)1947551630;
					switch (num2 == num)
					{
					default:
						num = (short)425197568;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("AutoIterateIfMethodChecked").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)119406592;
				num = (short)551616513;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1682436523;
				short num2 = num;
				num = (short)1977282987;
				switch (num2 == num)
				{
				default:
					num = (short)448200704;
					if (num == 0)
					{
					}
					num = (short)2058682368;
					num = (short)1141440513;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("AutoIterateIfMethodChecked").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00059E74 File Offset: 0x00058074
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00059F18 File Offset: 0x00058118
		public bool AutoIterateIfZ0Set
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1477913967;
					short num2 = num;
					num = (short)1666133359;
					switch (num2 == num)
					{
					default:
						num = (short)484114432;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("AutoIterateIfZ0Set").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)2006843392;
				num = (short)2123628545;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1853554689;
				if (num == 0)
				{
				}
				num = (short)98748841;
				short num2 = num;
				num = (short)1280493993;
				switch (num2 == num)
				{
				default:
					num = (short)1393491968;
					num = (short)741736448;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("AutoIterateIfZ0Set").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00059FA4 File Offset: 0x000581A4
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0005A050 File Offset: 0x00058250
		public double Tolerance
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1423637824;
					short num2 = num;
					num = (short)1965620544;
					switch (num2 == num)
					{
					default:
						num = (short)412155904;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Tolerance").Value);
						break;
					}
				}
				catch
				{
					result = 0.1;
				}
				num = (short)1523777536;
				num = (short)1882718209;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1153833756;
				short num2 = num;
				num = (short)1829182236;
				switch (num2 == num)
				{
				default:
					num = (short)568000513;
					if (num == 0)
					{
					}
					num = (short)253820928;
					num = (short)540344320;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Tolerance").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0005A0DC File Offset: 0x000582DC
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x0005A180 File Offset: 0x00058380
		public int NumOfIterations
		{
			get
			{
				short num;
				int result;
				try
				{
					num = (short)1267257033;
					short num2 = num;
					num = (short)708955849;
					switch (num2 == num)
					{
					default:
						num = (short)1477443584;
						if (num == 0)
						{
						}
						result = Convert.ToInt32(this.xelement_0.Attribute("NumOfIterations").Value);
						break;
					}
				}
				catch
				{
					result = 10;
				}
				num = (short)796852224;
				num = (short)1576730625;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)579140873;
				short num2 = num;
				num = (short)1705639177;
				switch (num2 == num)
				{
				default:
					num = (short)325517313;
					if (num == 0)
					{
					}
					num = (short)272695296;
					num = (short)207224832;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("NumOfIterations").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0005A20C File Offset: 0x0005840C
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0005A2B0 File Offset: 0x000584B0
		public bool CorrectImpedance
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)718071783;
					short num2 = num;
					num = (short)811132903;
					switch (num2 == num)
					{
					default:
						num = (short)1463025664;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("CorrectImpedance").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)439353344;
				num = (short)127533057;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)600086322;
				short num2 = num;
				num = (short)1041274674;
				switch (num2 == num)
				{
				default:
					num = (short)1286668288;
					if (num == 0)
					{
					}
					num = (short)1096810496;
					num = (short)1124990977;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("CorrectImpedance").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0005A33C File Offset: 0x0005853C
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0005A3E0 File Offset: 0x000585E0
		public bool EnableModeConversion
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)978760720;
					short num2 = num;
					num = (short)1659417616;
					switch (num2 == num)
					{
					default:
						num = (short)356712448;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnableModeConversion").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)920911872;
				num = (short)995229697;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1945743652;
				short num2 = num;
				num = (short)62042404;
				switch (num2 == num)
				{
				default:
					num = (short)670302209;
					if (num == 0)
					{
					}
					num = (short)578813952;
					num = (short)1890910208;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnableModeConversion").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0005A46C File Offset: 0x0005866C
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0005A510 File Offset: 0x00058710
		public bool EnableFineTuning
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1524200108;
					short num2 = num;
					num = (short)45183660;
					switch (num2 == num)
					{
					default:
						num = (short)1837170689;
						if (num == 0)
						{
						}
						num = (short)1958739968;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnableFineTuning").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)775553024;
				return result;
			}
			set
			{
				short num = (short)1442270141;
				short num2 = num;
				num = (short)446516157;
				switch (num2 == num)
				{
				default:
					num = (short)2106392577;
					if (num == 0)
					{
					}
					num = (short)157483008;
					num = (short)2092236800;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnableFineTuning").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0005A59C File Offset: 0x0005879C
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0005A640 File Offset: 0x00058840
		public bool EnableEnhancedImpedanceIteration
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1267914471;
					short num2 = num;
					num = (short)1510266599;
					switch (num2 == num)
					{
					default:
						num = (short)95092736;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnableEnhancedImpedanceIteration").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)859701248;
				num = (short)1452802049;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)758763758;
				short num2 = num;
				num = (short)1071960302;
				switch (num2 == num)
				{
				default:
					num = (short)387579904;
					if (num == 0)
					{
					}
					num = (short)609026048;
					num = (short)459800577;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnableEnhancedImpedanceIteration").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400019D RID: 413
		private readonly XElement xelement_0;
	}
}
