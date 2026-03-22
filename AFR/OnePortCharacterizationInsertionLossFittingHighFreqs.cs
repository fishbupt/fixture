using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000C1 RID: 193
	[ComVisible(false)]
	public class OnePortCharacterizationInsertionLossFittingHighFreqs
	{
		// Token: 0x06000CDD RID: 3293 RVA: 0x000CF7E8 File Offset: 0x000CD9E8
		public OnePortCharacterizationInsertionLossFittingHighFreqs(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("begin") == null)
			{
				this.xelement_0.Add(new XAttribute("begin", 0.7));
			}
			if (this.xelement_0.Attribute("end") == null)
			{
				this.xelement_0.Add(new XAttribute("end", 0.9));
			}
			if (this.xelement_0.Attribute("mergePoint") == null)
			{
				this.xelement_0.Add(new XAttribute("mergePoint", 0.85));
			}
			if (this.xelement_0.Attribute("mergeSpan") == null)
			{
				this.xelement_0.Add(new XAttribute("mergeSpan", 0.1));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000CF900 File Offset: 0x000CDB00
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x000CF9AC File Offset: 0x000CDBAC
		public double Begin
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1236712169;
					short num2 = num;
					num = (short)456440553;
					switch (num2 == num)
					{
					default:
						num = (short)1495531520;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("begin").Value);
						break;
					}
				}
				catch
				{
					result = 0.7;
				}
				num = (short)1648492544;
				num = (short)664207361;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1470196094;
				short num2 = num;
				num = (short)422603134;
				switch (num2 == num)
				{
				default:
					num = (short)1874919424;
					if (num == 0)
					{
					}
					num = (short)2125725696;
					num = (short)1125384193;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("begin").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x000CFA38 File Offset: 0x000CDC38
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x000CFAE4 File Offset: 0x000CDCE4
		public double End
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)157138904;
					short num2 = num;
					num = (short)2026422232;
					switch (num2 == num)
					{
					default:
						num = (short)93257728;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("end").Value);
						break;
					}
				}
				catch
				{
					result = 0.9;
				}
				num = (short)320536576;
				num = (short)1446969345;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1931511676;
				short num2 = num;
				num = (short)677807996;
				switch (num2 == num)
				{
				default:
					num = (short)442302465;
					if (num == 0)
					{
					}
					num = (short)1141964800;
					num = (short)901185536;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("end").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x000CFB70 File Offset: 0x000CDD70
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x000CFC1C File Offset: 0x000CDE1C
		public double MergePoint
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1857054006;
					short num2 = num;
					num = (short)337995062;
					switch (num2 == num)
					{
					default:
						num = (short)1771700224;
						if (num == 0)
						{
						}
						num = (short)679739393;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("mergePoint").Value);
						break;
					}
				}
				catch
				{
					result = 0.85;
				}
				num = (short)1862926336;
				return result;
			}
			set
			{
				short num = (short)1055355387;
				short num2 = num;
				num = (short)146502139;
				switch (num2 == num)
				{
				default:
					num = (short)1768161280;
					if (num == 0)
					{
					}
					num = (short)927465472;
					num = (short)900136961;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("mergePoint").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x000CFCA8 File Offset: 0x000CDEA8
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x000CFD54 File Offset: 0x000CDF54
		public double MergeSpan
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2016527899;
					short num2 = num;
					num = (short)882296347;
					switch (num2 == num)
					{
					default:
						num = (short)1049362432;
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
				num = (short)1119551488;
				num = (short)1892810753;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1067982410;
				short num2 = num;
				num = (short)2123112010;
				switch (num2 == num)
				{
				default:
					num = (short)1417674752;
					if (num == 0)
					{
					}
					num = (short)1411776512;
					num = (short)1675165697;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("mergeSpan").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x040004A6 RID: 1190
		private readonly XElement xelement_0;
	}
}
