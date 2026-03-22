using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using AFR.Data;

namespace AFR
{
	// Token: 0x020000B3 RID: 179
	[ComVisible(false)]
	public class UserSettingsDescribeFixture
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x000C6AD0 File Offset: 0x000C4CD0
		public UserSettingsDescribeFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("FixInputsOption") == null)
			{
				this.xelement_0.Add(new XElement("FixInputsOption", string.Empty));
			}
			if (this.xelement_0.Element("NumOfFixtures") == null)
			{
				this.xelement_0.Add(new XElement("NumOfFixtures", string.Empty));
			}
			if (this.xelement_0.Element("CalRefZ0Option") == null)
			{
				this.xelement_0.Add(new XElement("CalRefZ0Option", string.Empty));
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
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x000C6C68 File Offset: 0x000C4E68
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x000C6D1C File Offset: 0x000C4F1C
		public SignalingModes FixInputsOption
		{
			get
			{
				short num;
				SignalingModes result;
				try
				{
					num = (short)1876856070;
					short num2 = num;
					num = (short)1304661254;
					switch (num2 == num)
					{
					default:
						num = (short)1604976640;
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
				num = (short)1724579840;
				num = (short)539492353;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1271746094;
				short num2 = num;
				num = (short)1994018350;
				switch (num2 == num)
				{
				default:
					num = (short)1612709888;
					break;
				case true:
					break;
				}
				num = (short)296878081;
				if (num == 0)
				{
				}
				num = (short)221773824;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixInputsOption").Value = value.ToString();
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000C6DAC File Offset: 0x000C4FAC
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x000C6E60 File Offset: 0x000C5060
		public FixturesNumberOption NumOfFixtures
		{
			get
			{
				short num;
				FixturesNumberOption result;
				try
				{
					num = (short)1716391041;
					short num2 = num;
					num = (short)2019101825;
					switch (num2 == num)
					{
					default:
						num = (short)858193920;
						if (num == 0)
						{
						}
						result = (FixturesNumberOption)Enum.Parse(typeof(FixturesNumberOption), this.xelement_0.Element("NumOfFixtures").Value, true);
						break;
					}
				}
				catch
				{
					result = FixturesNumberOption.FixtureAB;
				}
				num = (short)318242816;
				num = (short)492240897;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)744497119;
				short num2 = num;
				num = (short)720379871;
				switch (num2 == num)
				{
				default:
					num = (short)1045692416;
					break;
				case true:
					break;
				}
				num = (short)544276481;
				if (num == 0)
				{
				}
				num = (short)235274240;
				if (num == 0)
				{
				}
				this.xelement_0.Element("NumOfFixtures").Value = value.ToString();
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x000C6EF0 File Offset: 0x000C50F0
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x000C6FA4 File Offset: 0x000C51A4
		public CalibrationReferenceZ0Option CalRefZ0Option
		{
			get
			{
				short num;
				CalibrationReferenceZ0Option result;
				try
				{
					num = (short)1665143652;
					short num2 = num;
					num = (short)1648038756;
					switch (num2 == num)
					{
					default:
						num = (short)1134231553;
						if (num == 0)
						{
						}
						num = (short)1746010112;
						if (num == 0)
						{
						}
						result = (CalibrationReferenceZ0Option)Enum.Parse(typeof(CalibrationReferenceZ0Option), this.xelement_0.Element("CalRefZ0Option").Value, true);
						break;
					}
				}
				catch
				{
					result = CalibrationReferenceZ0Option.SystemZ0;
				}
				num = (short)1897857024;
				return result;
			}
			set
			{
				short num = (short)456174250;
				short num2 = num;
				num = (short)277129898;
				switch (num2 == num)
				{
				default:
					num = (short)549453824;
					break;
				case true:
					break;
				}
				num = (short)1959985152;
				if (num == 0)
				{
				}
				num = (short)1754726401;
				if (num == 0)
				{
				}
				this.xelement_0.Element("CalRefZ0Option").Value = value.ToString();
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x000C7034 File Offset: 0x000C5234
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x000C70D8 File Offset: 0x000C52D8
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1216658013;
					short num2 = num;
					num = (short)1111472733;
					switch (num2 == num)
					{
					default:
						num = (short)916652032;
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
				num = (short)1812856832;
				num = (short)2017918977;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1749782291;
				short num2 = num;
				num = (short)1193250579;
				switch (num2 == num)
				{
				default:
					num = (short)39649280;
					break;
				case true:
					break;
				}
				num = (short)1748828160;
				if (num == 0)
				{
				}
				num = (short)1879900161;
				if (num == 0)
				{
				}
				this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x000C7164 File Offset: 0x000C5364
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x000C7208 File Offset: 0x000C5408
		public bool CorrectMatch
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1993945521;
					short num2 = num;
					num = (short)1610822065;
					switch (num2 == num)
					{
					default:
						num = (short)397606912;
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
				num = (short)909967360;
				num = (short)1738080257;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1780129467;
				short num2 = num;
				num = (short)1722719931;
				switch (num2 == num)
				{
				default:
					num = (short)1537802240;
					break;
				case true:
					break;
				}
				num = (short)685768704;
				if (num == 0)
				{
				}
				num = (short)669319169;
				if (num == 0)
				{
				}
				this.xelement_0.Element("CorrectMatch").Value = value.ToString();
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x000C7294 File Offset: 0x000C5494
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x000C7338 File Offset: 0x000C5538
		public bool CorrectLength
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1282154629;
					short num2 = num;
					num = (short)646848645;
					switch (num2 == num)
					{
					default:
						num = (short)2134376448;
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
				num = (short)1748566016;
				num = (short)1892745217;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)427489903;
				short num2 = num;
				num = (short)246479471;
				switch (num2 == num)
				{
				default:
					num = (short)163643392;
					break;
				case true:
					break;
				}
				num = (short)2065432576;
				if (num == 0)
				{
				}
				num = (short)1486225409;
				if (num == 0)
				{
				}
				this.xelement_0.Element("CorrectLength").Value = value.ToString();
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x000C73C4 File Offset: 0x000C55C4
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x000C7468 File Offset: 0x000C5668
		public bool BandLimitedDevice
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1960535627;
					short num2 = num;
					num = (short)1617126987;
					switch (num2 == num)
					{
					default:
						num = (short)755171329;
						if (num == 0)
						{
						}
						num = (short)136511488;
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
				num = (short)196804608;
				return result;
			}
			set
			{
				short num = (short)1305348672;
				short num2 = num;
				num = (short)2023164480;
				switch (num2 == num)
				{
				default:
					num = (short)1652162560;
					break;
				case true:
					break;
				}
				num = (short)1460404225;
				if (num == 0)
				{
				}
				num = (short)2072772608;
				if (num == 0)
				{
				}
				this.xelement_0.Element("BandLimitedDevice").Value = value.ToString();
			}
		}

		// Token: 0x04000495 RID: 1173
		private readonly XElement xelement_0;
	}
}
