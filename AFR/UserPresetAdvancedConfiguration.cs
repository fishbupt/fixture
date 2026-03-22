using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000044 RID: 68
	public class UserPresetAdvancedConfiguration
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x000578E8 File Offset: 0x00055AE8
		public UserPresetAdvancedConfiguration(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("OnePortConfig") == null)
			{
				this.xelement_0.Add(new XElement("OnePortConfig"));
			}
			if (this.xelement_0.Element("TwoPortsConfig") == null)
			{
				this.xelement_0.Add(new XElement("TwoPortsConfig"));
			}
			if (this.xelement_0.Element("General") == null)
			{
				this.xelement_0.Add(new XElement("General"));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00057998 File Offset: 0x00055B98
		public UserPresetOnePortCharacterization OnePortConfig
		{
			get
			{
				short num = (short)1614950663;
				short num2 = num;
				num = (short)1539584263;
				switch (num2 == num)
				{
				default:
					num = (short)1680277505;
					if (num == 0)
					{
					}
					num = (short)714801152;
					if (num == 0)
					{
					}
					num = (short)1690501120;
					return new UserPresetOnePortCharacterization(this.xelement_0.Element("OnePortConfig"));
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00057A1C File Offset: 0x00055C1C
		public UserPresetTwoPortsCharacterization TwoPortsConfig
		{
			get
			{
				short num = (short)1054863121;
				short num2 = num;
				num = (short)1076096785;
				switch (num2 == num)
				{
				default:
					num = (short)15990785;
					if (num == 0)
					{
					}
					num = (short)1344536576;
					num = (short)395771904;
					if (num == 0)
					{
					}
					return new UserPresetTwoPortsCharacterization(this.xelement_0.Element("TwoPortsConfig"));
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00057AA0 File Offset: 0x00055CA0
		public UserPresetGeneralConfig General
		{
			get
			{
				short num = (short)794693357;
				short num2 = num;
				num = (short)1156452077;
				switch (num2 == num)
				{
				default:
					num = (short)97517569;
					if (num == 0)
					{
					}
					num = (short)1499660288;
					num = (short)928907264;
					if (num == 0)
					{
					}
					return new UserPresetGeneralConfig(this.xelement_0.Element("General"));
				}
			}
		}

		// Token: 0x04000196 RID: 406
		private readonly XElement xelement_0;
	}
}
