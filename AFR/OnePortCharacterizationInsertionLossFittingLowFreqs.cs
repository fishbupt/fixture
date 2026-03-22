using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000C0 RID: 192
	[ComVisible(false)]
	public class OnePortCharacterizationInsertionLossFittingLowFreqs
	{
		// Token: 0x06000CD4 RID: 3284 RVA: 0x000CF1F0 File Offset: 0x000CD3F0
		public OnePortCharacterizationInsertionLossFittingLowFreqs(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("begin") == null)
			{
				this.xelement_0.Add(new XAttribute("begin", 0.0));
			}
			if (this.xelement_0.Attribute("end") == null)
			{
				this.xelement_0.Add(new XAttribute("end", 0.25));
			}
			if (this.xelement_0.Attribute("mergePoint") == null)
			{
				this.xelement_0.Add(new XAttribute("mergePoint", 0.1));
			}
			if (this.xelement_0.Attribute("mergeSpan") == null)
			{
				this.xelement_0.Add(new XAttribute("mergeSpan", 0.1));
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000CF308 File Offset: 0x000CD508
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x000CF3B4 File Offset: 0x000CD5B4
		public double Begin
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1879798372;
					short num2 = num;
					num = (short)833909348;
					switch (num2 == num)
					{
					default:
						num = (short)1632960512;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("begin").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)205258752;
				num = (short)441778177;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1904105546;
				short num2 = num;
				num = (short)1247041610;
				switch (num2 == num)
				{
				default:
					num = (short)395640833;
					if (num == 0)
					{
					}
					num = (short)638648320;
					num = (short)7340032;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("begin").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000CF440 File Offset: 0x000CD640
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x000CF4EC File Offset: 0x000CD6EC
		public double End
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)630997153;
					short num2 = num;
					num = (short)797917345;
					switch (num2 == num)
					{
					default:
						num = (short)2072051712;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("end").Value);
						break;
					}
				}
				catch
				{
					result = 0.25;
				}
				num = (short)1448017920;
				num = (short)1750663169;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)920567614;
				short num2 = num;
				num = (short)2021637950;
				switch (num2 == num)
				{
				default:
					num = (short)152371201;
					if (num == 0)
					{
					}
					num = (short)1087373312;
					num = (short)66322432;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("end").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x000CF578 File Offset: 0x000CD778
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x000CF624 File Offset: 0x000CD824
		public double MergePoint
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1915147227;
					short num2 = num;
					num = (short)911135707;
					switch (num2 == num)
					{
					default:
						num = (short)2139684864;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("mergePoint").Value);
						break;
					}
				}
				catch
				{
					result = 0.1;
				}
				num = (short)431423488;
				num = (short)733085697;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)709135999;
				short num2 = num;
				num = (short)1976733311;
				switch (num2 == num)
				{
				default:
					num = (short)616235008;
					if (num == 0)
					{
					}
					num = (short)2020999168;
					num = (short)360579073;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("mergePoint").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x000CF6B0 File Offset: 0x000CD8B0
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x000CF75C File Offset: 0x000CD95C
		public double MergeSpan
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2095579137;
					if (num == 0)
					{
					}
					num = (short)68214736;
					short num2 = num;
					num = (short)484958160;
					switch (num2 == num)
					{
					default:
						num = (short)1006567424;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("mergeSpan").Value);
						break;
					}
				}
				catch
				{
					result = 0.1;
				}
				num = (short)330366976;
				return result;
			}
			set
			{
				short num = (short)1724519009;
				short num2 = num;
				num = (short)189403745;
				switch (num2 == num)
				{
				default:
					num = (short)1295253504;
					if (num == 0)
					{
					}
					num = (short)391708672;
					num = (short)1947598849;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("mergeSpan").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x040004A5 RID: 1189
		private readonly XElement xelement_0;
	}
}
