using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000045 RID: 69
	public class UserPresetOnePortCharacterization
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00057B24 File Offset: 0x00055D24
		public UserPresetOnePortCharacterization(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			bool flag = false;
			if (this.xelement_0.Element("Gating") == null)
			{
				this.xelement_0.Add(new XElement("Gating"));
			}
			if (this.xelement_0.Element("ILFitting") == null)
			{
				this.xelement_0.Add(new XElement("ILFitting"));
			}
			if (this.xelement_0.Attribute("SpikeToleranceParameter") == null)
			{
				this.xelement_0.Add(new XAttribute("SpikeToleranceParameter", "3"));
				flag = true;
			}
			if (flag)
			{
				AFRUserPreset.Instance.Flush();
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00057BE8 File Offset: 0x00055DE8
		public OnePortGatingSettings Gating
		{
			get
			{
				short num = (short)1247314609;
				short num2 = num;
				num = (short)1881113265;
				switch (num2 == num)
				{
				default:
					num = (short)1429602305;
					if (num == 0)
					{
					}
					num = (short)970326016;
					num = (short)276824064;
					if (num == 0)
					{
					}
					return new OnePortGatingSettings(this.xelement_0.Element("Gating"));
				}
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00057C6C File Offset: 0x00055E6C
		public InsertionLossFitting ILFitting
		{
			get
			{
				short num = (short)1793916929;
				if (num == 0)
				{
				}
				num = (short)832499034;
				short num2 = num;
				num = (short)37547354;
				switch (num2 == num)
				{
				default:
					num = (short)425328640;
					num = (short)479592448;
					if (num == 0)
					{
					}
					return new InsertionLossFitting(this.xelement_0.Element("ILFitting"));
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00057CF0 File Offset: 0x00055EF0
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00057DA8 File Offset: 0x00055FA8
		public double SpikeToleranceParameter
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)46855945;
					short num2 = num;
					num = (short)1938814729;
					switch (num2 == num)
					{
					default:
					{
						num = (short)1101987840;
						if (num == 0)
						{
						}
						double num3 = 2.0;
						double.TryParse(this.xelement_0.Attribute("SpikeToleranceParameter").Value, out num3);
						result = num3;
						break;
					}
					}
				}
				catch
				{
					result = 2.0;
				}
				num = (short)1003159552;
				num = (short)1990197249;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1515621110;
				short num2 = num;
				num = (short)1574341366;
				switch (num2 == num)
				{
				default:
					num = (short)1457389569;
					if (num == 0)
					{
					}
					num = (short)1315635200;
					num = (short)955514880;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("SpikeToleranceParameter").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000197 RID: 407
		private readonly XElement xelement_0;
	}
}
