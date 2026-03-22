using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000046 RID: 70
	public class OnePortGatingSettings
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x00057E34 File Offset: 0x00056034
		public OnePortGatingSettings(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Attribute("Mode") == null)
			{
				this.xelement_0.Add(new XAttribute("Mode", PresetOnePortGatingMode.Minimum));
				flag = true;
			}
			if (this.xelement_0.Attribute("N") == null)
			{
				this.xelement_0.Add(new XAttribute("N", 4));
				flag = true;
			}
			if (this.xelement_0.Attribute("Position1") == null)
			{
				this.xelement_0.Add(new XAttribute("Position1", -1.0));
				flag = true;
			}
			if (this.xelement_0.Attribute("Position2") == null)
			{
				this.xelement_0.Add(new XAttribute("Position2", -1.0));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00057F54 File Offset: 0x00056154
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00058004 File Offset: 0x00056204
		public PresetOnePortGatingMode Mode
		{
			get
			{
				short num;
				PresetOnePortGatingMode result;
				try
				{
					num = (short)1919764956;
					short num2 = num;
					num = (short)1925532124;
					switch (num2 == num)
					{
					default:
						num = (short)764936193;
						if (num == 0)
						{
						}
						num = (short)1222049792;
						if (num == 0)
						{
						}
						result = (PresetOnePortGatingMode)Enum.Parse(typeof(PresetOnePortGatingMode), this.xelement_0.Attribute("Mode").Value);
						break;
					}
				}
				catch
				{
					result = PresetOnePortGatingMode.Minimum;
				}
				num = (short)1082916864;
				return result;
			}
			set
			{
				short num = (short)1807843737;
				short num2 = num;
				num = (short)628851097;
				switch (num2 == num)
				{
				default:
					num = (short)1264910337;
					if (num == 0)
					{
					}
					num = (short)1490485248;
					num = (short)881262592;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Mode").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00058094 File Offset: 0x00056294
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00058140 File Offset: 0x00056340
		public double N
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)718613324;
					short num2 = num;
					num = (short)1298672460;
					switch (num2 == num)
					{
					default:
						num = (short)1974599680;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("N").Value);
						break;
					}
				}
				catch
				{
					result = 4.0;
				}
				num = (short)1713700864;
				num = (short)1863122945;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1091511696;
				short num2 = num;
				num = (short)1558652304;
				switch (num2 == num)
				{
				default:
					num = (short)57344001;
					if (num == 0)
					{
					}
					num = (short)215744512;
					num = (short)1508048896;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("N").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x000581CC File Offset: 0x000563CC
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00058278 File Offset: 0x00056478
		public double Position1
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1051806001;
					short num2 = num;
					num = (short)694503729;
					switch (num2 == num)
					{
					default:
						num = (short)1016791040;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Position1").Value);
						break;
					}
				}
				catch
				{
					result = -1.0;
				}
				num = (short)1143472128;
				num = (short)36175873;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1954391803;
				short num2 = num;
				num = (short)384673531;
				switch (num2 == num)
				{
				default:
					num = (short)978911233;
					if (num == 0)
					{
					}
					num = (short)1233715200;
					num = (short)717094912;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Position1").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00058304 File Offset: 0x00056504
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x000583B0 File Offset: 0x000565B0
		public double Position2
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)1765510949;
					short num2 = num;
					num = (short)1275432741;
					switch (num2 == num)
					{
					default:
						num = (short)1363607552;
						if (num == 0)
						{
						}
						result = Convert.ToDouble(this.xelement_0.Attribute("Position2").Value);
						break;
					}
				}
				catch
				{
					result = -1.0;
				}
				num = (short)491913216;
				num = (short)445448193;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1634579521;
				short num2 = num;
				num = (short)44938305;
				switch (num2 == num)
				{
				default:
					num = (short)1526792192;
					if (num == 0)
					{
					}
					num = (short)1315307520;
					num = (short)884342785;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("Position2").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000198 RID: 408
		private readonly XElement xelement_0;
	}
}
