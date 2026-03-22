using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000048 RID: 72
	public class InsertionLossFittingLowFreqs
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x000585C0 File Offset: 0x000567C0
		public InsertionLossFittingLowFreqs(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Attribute("Begin") == null)
			{
				this.xelement_0.Add(new XAttribute("Begin", 0.0));
				flag = true;
			}
			if (this.xelement_0.Attribute("End") == null)
			{
				this.xelement_0.Add(new XAttribute("End", 0.25));
				flag = true;
			}
			if (this.xelement_0.Attribute("MergePoint") == null)
			{
				this.xelement_0.Add(new XAttribute("MergePoint", 0.1));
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x000586F0 File Offset: 0x000568F0
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0005879C File Offset: 0x0005699C
		public double Begin
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1552325947;
					short num2 = num;
					num = (short)2033229115;
					switch (num2 == num)
					{
					default:
						num = (short)208535552;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Begin").Value);
						break;
					}
				}
				catch
				{
					result = 0.0;
				}
				num = (short)1114308608;
				num = (short)1323499521;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)2003495767;
				short num2 = num;
				num = (short)363260759;
				switch (num2 == num)
				{
				default:
					num = (short)2110980097;
					if (num == 0)
					{
					}
					num = (short)1687748608;
					num = (short)1416757248;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Begin").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00058828 File Offset: 0x00056A28
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x000588D4 File Offset: 0x00056AD4
		public double End
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)135936133;
					short num2 = num;
					num = (short)1506556037;
					switch (num2 == num)
					{
					default:
						num = (short)1326710784;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("End").Value);
						break;
					}
				}
				catch
				{
					result = 0.25;
				}
				num = (short)1375993856;
				num = (short)1292697601;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1264613983;
				short num2 = num;
				num = (short)599358047;
				switch (num2 == num)
				{
				default:
					num = (short)102629376;
					if (num == 0)
					{
					}
					num = (short)801505280;
					num = (short)846790657;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("End").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00058960 File Offset: 0x00056B60
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00058A0C File Offset: 0x00056C0C
		public double MergePoint
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)489658836;
					short num2 = num;
					num = (short)1385994708;
					switch (num2 == num)
					{
					default:
						num = (short)69206016;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("MergePoint").Value);
						break;
					}
				}
				catch
				{
					result = 0.1;
				}
				num = (short)291110912;
				num = (short)345047041;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)889207552;
				short num2 = num;
				num = (short)21183232;
				switch (num2 == num)
				{
				default:
					num = (short)173342721;
					if (num == 0)
					{
					}
					num = (short)916389888;
					num = (short)1004011520;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("MergePoint").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00058A98 File Offset: 0x00056C98
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00058B44 File Offset: 0x00056D44
		public double MergeSpan
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)449011145;
					short num2 = num;
					num = (short)1609850313;
					switch (num2 == num)
					{
					default:
						num = (short)571408384;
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
				num = (short)204341248;
				num = (short)621936641;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)734990341;
				short num2 = num;
				num = (short)1466568709;
				switch (num2 == num)
				{
				default:
					num = (short)100532225;
					if (num == 0)
					{
					}
					num = (short)1911357440;
					num = (short)408158208;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("MergeSpan").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400019A RID: 410
		private readonly XElement xelement_0;
	}
}
