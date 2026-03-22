using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000BB RID: 187
	[ComVisible(false)]
	public class AdvancedFixturedDutCharacterization
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x000CDD5C File Offset: 0x000CBF5C
		public AdvancedFixturedDutCharacterization(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("SearchStart") == null)
			{
				this.xelement_0.Add(new XAttribute("SearchStart", 0.2));
			}
			if (this.xelement_0.Attribute("SearchStop") == null)
			{
				this.xelement_0.Add(new XAttribute("SearchStop", 0.8));
			}
			if (this.xelement_0.Attribute("Threshold") == null)
			{
				this.xelement_0.Add(new XAttribute("Threshold", 0.005));
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x000CDE34 File Offset: 0x000CC034
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x000CDEE0 File Offset: 0x000CC0E0
		public double SearchStart
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1888922853;
					short num2 = num;
					num = (short)1712827621;
					switch (num2 == num)
					{
					default:
						num = (short)383975425;
						if (num == 0)
						{
						}
						num = (short)33882112;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("SearchStart").Value);
						break;
					}
				}
				catch
				{
					result = 0.2;
				}
				num = (short)467992576;
				return result;
			}
			set
			{
				short num = (short)1149381735;
				short num2 = num;
				num = (short)641412199;
				switch (num2 == num)
				{
				default:
					num = (short)1298333697;
					if (num == 0)
					{
					}
					num = (short)303235072;
					num = (short)266797056;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("SearchStart").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x000CDF6C File Offset: 0x000CC16C
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x000CE018 File Offset: 0x000CC218
		public double SearchStop
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1666460453;
					short num2 = num;
					num = (short)1023093541;
					switch (num2 == num)
					{
					default:
						num = (short)1249968128;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("SearchStop").Value);
						break;
					}
				}
				catch
				{
					result = 0.8;
				}
				num = (short)985006080;
				num = (short)1627258881;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1494871183;
				short num2 = num;
				num = (short)566815887;
				switch (num2 == num)
				{
				default:
					num = (short)1713373185;
					if (num == 0)
					{
					}
					num = (short)132382720;
					num = (short)1269104640;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("SearchStop").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x000CE0A4 File Offset: 0x000CC2A4
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x000CE150 File Offset: 0x000CC350
		public double Threshold
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1831505094;
					short num2 = num;
					num = (short)707235014;
					switch (num2 == num)
					{
					default:
						num = (short)1507852288;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Threshold").Value);
						break;
					}
				}
				catch
				{
					result = 0.005;
				}
				num = (short)177274880;
				num = (short)2093547521;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)684392449;
				if (num == 0)
				{
				}
				num = (short)164413559;
				short num2 = num;
				num = (short)166969463;
				switch (num2 == num)
				{
				default:
					num = (short)1879703552;
					num = (short)1564672000;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Threshold").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400049D RID: 1181
		private readonly XElement xelement_0;
	}
}
