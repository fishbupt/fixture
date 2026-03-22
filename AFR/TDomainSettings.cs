using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x0200004C RID: 76
	public class TDomainSettings
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0005A6CC File Offset: 0x000588CC
		public TDomainSettings(XElement xelement_1)
		{
			bool flag = false;
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("UseAliasFreeStepFreq") == null)
			{
				this.xelement_0.Add(new XAttribute("UseAliasFreeStepFreq", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnableManualStartStop") == null)
			{
				this.xelement_0.Add(new XAttribute("EnableManualStartStop", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("StartTime") == null)
			{
				this.xelement_0.Add(new XAttribute("StartTime", -0.2));
				flag = true;
			}
			if (this.xelement_0.Attribute("StopTime") == null)
			{
				this.xelement_0.Add(new XAttribute("StopTime", 5.0));
				flag = true;
			}
			if (this.xelement_0.Attribute("CheckWindowCoeff") == null)
			{
				this.xelement_0.Add(new XAttribute("CheckWindowCoeff", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("WindowCoeffType") == null)
			{
				this.xelement_0.Add(new XAttribute("WindowCoeffType", PresetWindowCoeffType.Normal));
				flag = true;
			}
			if (this.xelement_0.Attribute("CheckDutGate") == null)
			{
				this.xelement_0.Add(new XAttribute("CheckDutGate", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("GateCoeff") == null)
			{
				this.xelement_0.Add(new XAttribute("GateCoeff", 3.6));
				flag = true;
			}
			if (this.xelement_0.Attribute("GateType") == null)
			{
				this.xelement_0.Add(new XAttribute("GateType", PresetGateType.SingleEnded));
				flag = true;
			}
			if (this.xelement_0.Attribute("ReflectOnly") == null)
			{
				this.xelement_0.Add(new XAttribute("ReflectOnly", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("FitThrus") == null)
			{
				this.xelement_0.Add(new XAttribute("FitThrus", false));
				flag = true;
			}
			if (this.xelement_0.Element("ILFitting") == null)
			{
				this.xelement_0.Add(new XElement("ILFitting"));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0005A9B4 File Offset: 0x00058BB4
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0005AA58 File Offset: 0x00058C58
		public bool UseAliasFreeStepFreq
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1118497394;
					short num2 = num;
					num = (short)2062019186;
					switch (num2 == num)
					{
					default:
						num = (short)1882914817;
						if (num == 0)
						{
						}
						num = (short)1523843072;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("UseAliasFreeStepFreq").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)562102272;
				return result;
			}
			set
			{
				short num = (short)1075917392;
				short num2 = num;
				num = (short)386871888;
				switch (num2 == num)
				{
				default:
					num = (short)561905665;
					if (num == 0)
					{
					}
					num = (short)2063269888;
					if (num == 0)
					{
					}
					num = (short)556597248;
					this.xelement_0.Attribute("UseAliasFreeStepFreq").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0005AAE4 File Offset: 0x00058CE4
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0005AB88 File Offset: 0x00058D88
		public bool EnableManualStartStop
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1142467748;
					short num2 = num;
					num = (short)2135010468;
					switch (num2 == num)
					{
					default:
						num = (short)1209466880;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnableManualStartStop").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)151519232;
				num = (short)1506738177;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1096487863;
				short num2 = num;
				num = (short)1082528695;
				switch (num2 == num)
				{
				default:
					num = (short)1833107457;
					if (num == 0)
					{
					}
					num = (short)692322304;
					if (num == 0)
					{
					}
					num = (short)1201668096;
					this.xelement_0.Attribute("EnableManualStartStop").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0005AC14 File Offset: 0x00058E14
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0005ACC0 File Offset: 0x00058EC0
		public double StartTime
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1044587388;
					short num2 = num;
					num = (short)1999709052;
					switch (num2 == num)
					{
					default:
						num = (short)1981415424;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("StartTime").Value);
						break;
					}
				}
				catch
				{
					result = -0.2;
				}
				num = (short)1118240768;
				num = (short)1801388033;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)13668409;
				short num2 = num;
				num = (short)164728889;
				switch (num2 == num)
				{
				default:
					num = (short)767623169;
					if (num == 0)
					{
					}
					num = (short)225574912;
					if (num == 0)
					{
					}
					num = (short)488505344;
					this.xelement_0.Attribute("StartTime").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0005AD4C File Offset: 0x00058F4C
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0005ADF8 File Offset: 0x00058FF8
		public double StopTime
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)9853749;
					short num2 = num;
					num = (short)718887733;
					switch (num2 == num)
					{
					default:
						num = (short)90374144;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("StopTime").Value);
						break;
					}
				}
				catch
				{
					result = 5.0;
				}
				num = (short)979107840;
				num = (short)274595841;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)411369473;
				if (num == 0)
				{
				}
				num = (short)1920358393;
				short num2 = num;
				num = (short)1330010105;
				switch (num2 == num)
				{
				default:
					num = (short)2000486400;
					if (num == 0)
					{
					}
					num = (short)1381629952;
					this.xelement_0.Attribute("StopTime").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0005AE84 File Offset: 0x00059084
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0005AF28 File Offset: 0x00059128
		public bool CheckWindowCoeff
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1877602231;
					short num2 = num;
					num = (short)1658056631;
					switch (num2 == num)
					{
					default:
						num = (short)859111424;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("CheckWindowCoeff").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1378746368;
				num = (short)1193148417;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)267173060;
				short num2 = num;
				num = (short)260029636;
				switch (num2 == num)
				{
				default:
					num = (short)113049601;
					if (num == 0)
					{
					}
					num = (short)1550974976;
					if (num == 0)
					{
					}
					num = (short)131137536;
					this.xelement_0.Attribute("CheckWindowCoeff").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0005AFB4 File Offset: 0x000591B4
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0005B064 File Offset: 0x00059264
		public PresetWindowCoeffType WindowCoeffType
		{
			get
			{
				short num;
				PresetWindowCoeffType result;
				try
				{
					num = (short)1522597889;
					if (num == 0)
					{
					}
					num = (short)1907240430;
					short num2 = num;
					num = (short)871706094;
					switch (num2 == num)
					{
					default:
						num = (short)1709309952;
						if (num == 0)
						{
						}
						result = (PresetWindowCoeffType)Enum.Parse(typeof(PresetWindowCoeffType), this.xelement_0.Attribute("WindowCoeffType").Value);
						break;
					}
				}
				catch
				{
					result = PresetWindowCoeffType.Normal;
				}
				num = (short)368181248;
				return result;
			}
			set
			{
				short num = (short)756007195;
				short num2 = num;
				num = (short)1840890139;
				switch (num2 == num)
				{
				default:
					num = (short)1298595841;
					if (num == 0)
					{
					}
					num = (short)2121465856;
					if (num == 0)
					{
					}
					num = (short)1892614144;
					this.xelement_0.Attribute("WindowCoeffType").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0005B0F4 File Offset: 0x000592F4
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0005B198 File Offset: 0x00059398
		public bool CheckDutGate
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)702106960;
					short num2 = num;
					num = (short)1754942800;
					switch (num2 == num)
					{
					default:
						num = (short)1439825920;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("CheckDutGate").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2019819520;
				num = (short)1359413249;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)621855200;
				short num2 = num;
				num = (short)244564448;
				switch (num2 == num)
				{
				default:
					num = (short)256049152;
					if (num == 0)
					{
					}
					num = (short)1865809921;
					if (num == 0)
					{
					}
					num = (short)1161625600;
					this.xelement_0.Attribute("CheckDutGate").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0005B224 File Offset: 0x00059424
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0005B2CC File Offset: 0x000594CC
		public float GateCoeff
		{
			get
			{
				short num;
				float result;
				try
				{
					num = (short)37225942;
					short num2 = num;
					num = (short)1384842710;
					switch (num2 == num)
					{
					default:
						num = (short)561184768;
						if (num == 0)
						{
						}
						result = float.Parse(this.xelement_0.Attribute("GateCoeff").Value);
						break;
					}
				}
				catch
				{
					result = 3.6f;
				}
				num = (short)317652992;
				num = (short)1233190913;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1919919181;
				short num2 = num;
				num = (short)1295426637;
				switch (num2 == num)
				{
				default:
					num = (short)131334145;
					if (num == 0)
					{
					}
					num = (short)1990197248;
					if (num == 0)
					{
					}
					num = (short)194052096;
					this.xelement_0.Attribute("GateCoeff").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0005B358 File Offset: 0x00059558
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0005B408 File Offset: 0x00059608
		public PresetGateType GateType
		{
			get
			{
				short num;
				PresetGateType result;
				try
				{
					num = (short)697659843;
					short num2 = num;
					num = (short)1888055747;
					switch (num2 == num)
					{
					default:
						num = (short)1297678336;
						if (num == 0)
						{
						}
						result = (PresetGateType)Enum.Parse(typeof(PresetGateType), this.xelement_0.Attribute("GateType").Value);
						break;
					}
				}
				catch
				{
					result = PresetGateType.SingleEnded;
				}
				num = (short)1126039552;
				num = (short)1222901761;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)9394533;
				short num2 = num;
				num = (short)450976101;
				switch (num2 == num)
				{
				default:
					num = (short)1436811264;
					if (num == 0)
					{
					}
					num = (short)1654915073;
					if (num == 0)
					{
					}
					num = (short)749076480;
					this.xelement_0.Attribute("GateType").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0005B498 File Offset: 0x00059698
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0005B53C File Offset: 0x0005973C
		public bool ReflectOnly
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1016420878;
					short num2 = num;
					num = (short)345332238;
					switch (num2 == num)
					{
					default:
						num = (short)878510080;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("ReflectOnly").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)865992704;
				num = (short)1429995521;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1890135669;
				short num2 = num;
				num = (short)2054368885;
				switch (num2 == num)
				{
				default:
					num = (short)22151168;
					if (num == 0)
					{
					}
					num = (short)2012413953;
					if (num == 0)
					{
					}
					num = (short)702742528;
					this.xelement_0.Attribute("ReflectOnly").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0005B5C8 File Offset: 0x000597C8
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0005B66C File Offset: 0x0005986C
		public bool FitThrus
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1787464856;
					short num2 = num;
					num = (short)1476824216;
					switch (num2 == num)
					{
					default:
						num = (short)2021720065;
						if (num == 0)
						{
						}
						num = (short)1915879424;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("FitThrus").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)791019520;
				return result;
			}
			set
			{
				short num = (short)857249217;
				short num2 = num;
				num = (short)629315009;
				switch (num2 == num)
				{
				default:
					num = (short)765984769;
					if (num == 0)
					{
					}
					num = (short)703397888;
					if (num == 0)
					{
					}
					num = (short)1066139648;
					this.xelement_0.Attribute("FitThrus").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0005B6F8 File Offset: 0x000598F8
		public InsertionLossFitting ILFitting
		{
			get
			{
				short num = (short)539775496;
				short num2 = num;
				num = (short)945967624;
				switch (num2 == num)
				{
				default:
					num = (short)1338114049;
					if (num == 0)
					{
					}
					num = (short)344260608;
					if (num == 0)
					{
					}
					num = (short)553320448;
					return new InsertionLossFitting(this.xelement_0.Element("ILFitting"));
				}
			}
		}

		// Token: 0x0400019E RID: 414
		private readonly XElement xelement_0;
	}
}
