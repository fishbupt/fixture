using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000BE RID: 190
	[ComVisible(false)]
	public class OnePortCharacterizationGating
	{
		// Token: 0x06000CC6 RID: 3270 RVA: 0x000CE90C File Offset: 0x000CCB0C
		public OnePortCharacterizationGating(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("mode") == null)
			{
				this.xelement_0.Add(new XAttribute("mode", OnePortAfrGatingPositionMode.minimum));
			}
			if (this.xelement_0.Attribute("n") == null)
			{
				this.xelement_0.Add(new XAttribute("n", 4));
			}
			if (this.xelement_0.Attribute("position1") == null)
			{
				this.xelement_0.Add(new XAttribute("position1", -1.0));
			}
			if (this.xelement_0.Attribute("position2") == null)
			{
				this.xelement_0.Add(new XAttribute("position2", -1.0));
			}
			if (this.xelement_0.Attribute("nForS22") == null)
			{
				this.xelement_0.Add(new XAttribute("nForS22", 4));
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x000CEA4C File Offset: 0x000CCC4C
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x000CEAFC File Offset: 0x000CCCFC
		public OnePortAfrGatingPositionMode Mode
		{
			get
			{
				short num;
				OnePortAfrGatingPositionMode result;
				try
				{
					num = (short)1931869411;
					short num2 = num;
					num = (short)1748172003;
					switch (num2 == num)
					{
					default:
						num = (short)384368640;
						if (num == 0)
						{
						}
						result = (OnePortAfrGatingPositionMode)Enum.Parse(typeof(OnePortAfrGatingPositionMode), this.xelement_0.Attribute("mode").Value);
						break;
					}
				}
				catch
				{
					result = OnePortAfrGatingPositionMode.minimum;
				}
				num = (short)492961792;
				num = (short)143065089;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1837561208;
				short num2 = num;
				num = (short)1784870264;
				switch (num2 == num)
				{
				default:
					num = (short)1391591425;
					if (num == 0)
					{
					}
					num = (short)1366425600;
					num = (short)1455030272;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("mode").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x000CEB8C File Offset: 0x000CCD8C
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x000CEC38 File Offset: 0x000CCE38
		public double N
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)254701050;
					short num2 = num;
					num = (short)521629178;
					switch (num2 == num)
					{
					default:
						num = (short)1384972288;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("n").Value);
						break;
					}
				}
				catch
				{
					result = 4.0;
				}
				num = (short)816316416;
				num = (short)1522204673;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1830235271;
				short num2 = num;
				num = (short)406137991;
				switch (num2 == num)
				{
				default:
					num = (short)496500736;
					if (num == 0)
					{
					}
					num = (short)1839398912;
					num = (short)1306591233;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("n").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000CECC4 File Offset: 0x000CCEC4
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x000CED70 File Offset: 0x000CCF70
		public double Position1
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1784491008;
					short num2 = num;
					num = (short)121383936;
					switch (num2 == num)
					{
					default:
						num = (short)1641611264;
						if (num == 0)
						{
						}
						num = (short)1038090241;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("position1").Value);
						break;
					}
				}
				catch
				{
					result = -1.0;
				}
				num = (short)993198080;
				return result;
			}
			set
			{
				short num = (short)1273786400;
				short num2 = num;
				num = (short)1143894048;
				switch (num2 == num)
				{
				default:
					num = (short)1231749120;
					if (num == 0)
					{
					}
					num = (short)25886720;
					num = (short)3276801;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("position1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000CEDFC File Offset: 0x000CCFFC
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x000CEEA8 File Offset: 0x000CD0A8
		public double Position2
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1060027016;
					short num2 = num;
					num = (short)286571144;
					switch (num2 == num)
					{
					default:
						num = (short)81854464;
						if (num == 0)
						{
						}
						num = (short)2040791041;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("position2").Value);
						break;
					}
				}
				catch
				{
					result = -1.0;
				}
				num = (short)1090584576;
				return result;
			}
			set
			{
				short num = (short)518477699;
				short num2 = num;
				num = (short)476731267;
				switch (num2 == num)
				{
				default:
					num = (short)2106982401;
					if (num == 0)
					{
					}
					num = (short)1446248448;
					num = (short)132513792;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("position2").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000CEF34 File Offset: 0x000CD134
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x000CEFE0 File Offset: 0x000CD1E0
		public double NForS22
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)632268262;
					short num2 = num;
					num = (short)2053809638;
					switch (num2 == num)
					{
					default:
						num = (short)94371840;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("nForS22").Value);
						break;
					}
				}
				catch
				{
					result = 4.0;
				}
				num = (short)674103296;
				num = (short)1934884865;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)985376830;
				short num2 = num;
				num = (short)84977726;
				switch (num2 == num)
				{
				default:
					num = (short)226689025;
					if (num == 0)
					{
					}
					num = (short)2048851968;
					num = (short)691798016;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("nForS22").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x040004A3 RID: 1187
		private readonly XElement xelement_0;
	}
}
