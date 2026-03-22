using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x0200004A RID: 74
	public class UserPresetTwoPortsCharacterization
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x000591E0 File Offset: 0x000573E0
		public UserPresetTwoPortsCharacterization(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Attribute("GatingAlgorithm") == null)
			{
				this.xelement_0.Add(new XAttribute("GatingAlgorithm", PresetGatingAlgorithm.PNA));
				flag = true;
			}
			if (this.xelement_0.Attribute("Apply2ndGatingS22") == null)
			{
				this.xelement_0.Add(new XAttribute("Apply2ndGatingS22", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnforceIntegrity") == null)
			{
				this.xelement_0.Add(new XAttribute("EnforceIntegrity", false));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnforcePassivity") == null)
			{
				this.xelement_0.Add(new XAttribute("EnforcePassivity", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("EnforceReciprocity") == null)
			{
				this.xelement_0.Add(new XAttribute("EnforceReciprocity", true));
				flag = true;
			}
			if (this.xelement_0.Attribute("RecallEnforcedFixtDut") == null)
			{
				this.xelement_0.Add(new XAttribute("RecallEnforcedFixtDut", true));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00059360 File Offset: 0x00057560
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00059410 File Offset: 0x00057610
		public PresetGatingAlgorithm GatingAlgorithm
		{
			get
			{
				short num;
				PresetGatingAlgorithm result;
				try
				{
					num = (short)2026569729;
					if (num == 0)
					{
					}
					num = (short)372774593;
					short num2 = num;
					num = (short)1655445185;
					switch (num2 == num)
					{
					default:
						num = (short)595918848;
						if (num == 0)
						{
						}
						result = (PresetGatingAlgorithm)Enum.Parse(typeof(PresetGatingAlgorithm), this.xelement_0.Attribute("GatingAlgorithm").Value);
						break;
					}
				}
				catch
				{
					result = PresetGatingAlgorithm.PNA;
				}
				num = (short)2125922304;
				return result;
			}
			set
			{
				short num = (short)1662071792;
				short num2 = num;
				num = (short)1144665072;
				switch (num2 == num)
				{
				default:
					num = (short)1246101505;
					if (num == 0)
					{
					}
					num = (short)280100864;
					num = (short)913833984;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("GatingAlgorithm").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000594A0 File Offset: 0x000576A0
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00059544 File Offset: 0x00057744
		public bool Apply2ndGatingS22
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2091605064;
					short num2 = num;
					num = (short)1268997192;
					switch (num2 == num)
					{
					default:
						num = (short)2044919808;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("Apply2ndGatingS22").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1007681536;
				num = (short)242876417;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)348769486;
				short num2 = num;
				num = (short)1985268942;
				switch (num2 == num)
				{
				default:
					num = (short)745603073;
					if (num == 0)
					{
					}
					num = (short)1271332864;
					num = (short)1626079232;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Apply2ndGatingS22").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000595D0 File Offset: 0x000577D0
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00059674 File Offset: 0x00057874
		public bool EnforceIntegrity
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)178914383;
					short num2 = num;
					num = (short)1567884367;
					switch (num2 == num)
					{
					default:
						num = (short)363659264;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnforceIntegrity").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)566624256;
				num = (short)142802945;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1342664524;
				short num2 = num;
				num = (short)1423077196;
				switch (num2 == num)
				{
				default:
					num = (short)1768685569;
					if (num == 0)
					{
					}
					num = (short)606535680;
					num = (short)1713831936;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnforceIntegrity").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00059700 File Offset: 0x00057900
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x000597A4 File Offset: 0x000579A4
		public bool EnforcePassivity
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1393306172;
					short num2 = num;
					num = (short)2080713276;
					switch (num2 == num)
					{
					default:
						num = (short)1854930944;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnforcePassivity").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)38862848;
				num = (short)1598423041;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1090120500;
				short num2 = num;
				num = (short)201976628;
				switch (num2 == num)
				{
				default:
					num = (short)1447952385;
					if (num == 0)
					{
					}
					num = (short)398852096;
					num = (short)1880555520;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnforcePassivity").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00059830 File Offset: 0x00057A30
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x000598D4 File Offset: 0x00057AD4
		public bool EnforceReciprocity
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2122954879;
					short num2 = num;
					num = (short)1664202879;
					switch (num2 == num)
					{
					default:
						num = (short)1958936576;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("EnforceReciprocity").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)280756224;
				num = (short)559284225;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1348572158;
				short num2 = num;
				num = (short)1823839230;
				switch (num2 == num)
				{
				default:
					num = (short)158269440;
					if (num == 0)
					{
					}
					num = (short)2039152640;
					num = (short)1234632705;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnforceReciprocity").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00059960 File Offset: 0x00057B60
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00059A04 File Offset: 0x00057C04
		public bool RecallEnforcedFixtDut
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1195349683;
					short num2 = num;
					num = (short)1522308787;
					switch (num2 == num)
					{
					default:
						num = (short)628555777;
						if (num == 0)
						{
						}
						num = (short)113115136;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("RecallEnforcedFixtDut").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1372192768;
				return result;
			}
			set
			{
				short num = (short)709815302;
				short num2 = num;
				num = (short)1623321606;
				switch (num2 == num)
				{
				default:
					num = (short)1273495553;
					if (num == 0)
					{
					}
					num = (short)840499200;
					num = (short)2010906624;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("RecallEnforcedFixtDut").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400019C RID: 412
		private readonly XElement xelement_0;
	}
}
