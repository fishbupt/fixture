using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B6 RID: 182
	[ComVisible(false)]
	public class UserSettingsRemoveFixture
	{
		// Token: 0x06000C68 RID: 3176 RVA: 0x000C7B10 File Offset: 0x000C5D10
		public UserSettingsRemoveFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("AdvancedSettingsExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsExpanded", false));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x000C7B64 File Offset: 0x000C5D64
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x000C7C08 File Offset: 0x000C5E08
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1303314433;
					if (num == 0)
					{
					}
					num = (short)733752721;
					short num2 = num;
					num = (short)25046417;
					switch (num2 == num)
					{
					default:
						num = (short)1496121344;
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
				num = (short)512360448;
				return result;
			}
			set
			{
				short num = (short)624004660;
				short num2 = num;
				num = (short)1034587700;
				switch (num2 == num)
				{
				default:
					num = (short)538050560;
					break;
				case true:
					break;
				}
				num = (short)704184320;
				if (num == 0)
				{
				}
				num = (short)1336541185;
				if (num == 0)
				{
				}
				this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
			}
		}

		// Token: 0x04000498 RID: 1176
		private readonly XElement xelement_0;
	}
}
