using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B4 RID: 180
	[ComVisible(false)]
	public class UserSettingsSpecifyStandards
	{
		// Token: 0x06000C5E RID: 3166 RVA: 0x000C74F4 File Offset: 0x000C56F4
		public UserSettingsSpecifyStandards(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("AdvancedSettingsExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsExpanded", false));
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x000C7548 File Offset: 0x000C5748
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x000C75EC File Offset: 0x000C57EC
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1789995783;
					short num2 = num;
					num = (short)1275603719;
					switch (num2 == num)
					{
					default:
						num = (short)345899008;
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
				num = (short)2106064896;
				num = (short)1222639617;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)963737128;
				short num2 = num;
				num = (short)1481471528;
				switch (num2 == num)
				{
				default:
					num = (short)258867200;
					break;
				case true:
					break;
				}
				num = (short)1203240960;
				if (num == 0)
				{
				}
				num = (short)1839202305;
				if (num == 0)
				{
				}
				this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
			}
		}

		// Token: 0x04000496 RID: 1174
		private readonly XElement xelement_0;
	}
}
