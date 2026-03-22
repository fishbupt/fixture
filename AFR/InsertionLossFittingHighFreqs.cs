using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000049 RID: 73
	public class InsertionLossFittingHighFreqs
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x00058BD0 File Offset: 0x00056DD0
		public InsertionLossFittingHighFreqs(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Attribute("Begin") == null)
			{
				this.xelement_0.Add(new XAttribute("Begin", 0.7));
				flag = true;
			}
			if (this.xelement_0.Attribute("End") == null)
			{
				this.xelement_0.Add(new XAttribute("End", 0.9));
				flag = true;
			}
			if (this.xelement_0.Attribute("MergePoint") == null)
			{
				this.xelement_0.Add(new XAttribute("MergePoint", 0.85));
				flag = true;
			}
			if (this.xelement_0.Attribute("MergeSpan") == null)
			{
				this.xelement_0.Add(new XAttribute("MergeSpan", 0.1));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00058D00 File Offset: 0x00056F00
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x00058DAC File Offset: 0x00056FAC
		public double Begin
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1532010908;
					short num2 = num;
					num = (short)490971548;
					switch (num2 == num)
					{
					default:
						num = (short)1545535488;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Begin").Value);
						break;
					}
				}
				catch
				{
					result = 0.7;
				}
				num = (short)626720768;
				num = (short)1479868417;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1992957985;
				short num2 = num;
				num = (short)1597972513;
				switch (num2 == num)
				{
				default:
					num = (short)431489024;
					if (num == 0)
					{
					}
					num = (short)542703616;
					num = (short)392036353;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Begin").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00058E38 File Offset: 0x00057038
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00058EE4 File Offset: 0x000570E4
		public double End
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)279034376;
					short num2 = num;
					num = (short)1832499720;
					switch (num2 == num)
					{
					default:
						num = (short)696254464;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("End").Value);
						break;
					}
				}
				catch
				{
					result = 0.9;
				}
				num = (short)1196032000;
				num = (short)103677953;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1560436586;
				short num2 = num;
				num = (short)304242538;
				switch (num2 == num)
				{
				default:
					num = (short)252444673;
					if (num == 0)
					{
					}
					num = (short)1213792256;
					num = (short)1632305152;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("End").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00058F70 File Offset: 0x00057170
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0005901C File Offset: 0x0005721C
		public double MergePoint
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1750880072;
					short num2 = num;
					num = (short)1761955656;
					switch (num2 == num)
					{
					default:
						num = (short)43778048;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("MergePoint").Value);
						break;
					}
				}
				catch
				{
					result = 0.85;
				}
				num = (short)1447690240;
				num = (short)766574593;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1665957544;
				short num2 = num;
				num = (short)1618050728;
				switch (num2 == num)
				{
				default:
					num = (short)1114112;
					if (num == 0)
					{
					}
					num = (short)2010054656;
					num = (short)1042743297;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("MergePoint").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x000590A8 File Offset: 0x000572A8
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00059154 File Offset: 0x00057354
		public double MergeSpan
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)534057432;
					short num2 = num;
					num = (short)1719013848;
					switch (num2 == num)
					{
					default:
						num = (short)1024327680;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("MergeSpan").Value);
						break;
					}
				}
				catch
				{
					result = 0.1;
				}
				num = (short)1893728256;
				num = (short)1874132993;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1730684341;
				short num2 = num;
				num = (short)339944885;
				switch (num2 == num)
				{
				default:
					num = (short)514064385;
					if (num == 0)
					{
					}
					num = (short)356450304;
					num = (short)2012086272;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("MergeSpan").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400019B RID: 411
		private readonly XElement xelement_0;
	}
}
