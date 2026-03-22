using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000BF RID: 191
	[ComVisible(false)]
	public class OnePortCharacterizationInsertionLossFitting
	{
		// Token: 0x06000CD1 RID: 3281 RVA: 0x000CF06C File Offset: 0x000CD26C
		public OnePortCharacterizationInsertionLossFitting(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("LowFreqs") == null)
			{
				this.xelement_0.Add(new XElement("LowFreqs"));
			}
			if (this.xelement_0.Element("HighFreqs") == null)
			{
				this.xelement_0.Add(new XElement("HighFreqs"));
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x000CF0E8 File Offset: 0x000CD2E8
		public OnePortCharacterizationInsertionLossFittingLowFreqs LowFreqs
		{
			get
			{
				short num = (short)2037683006;
				short num2 = num;
				num = (short)2046858046;
				switch (num2 == num)
				{
				default:
					num = (short)744095745;
					if (num == 0)
					{
					}
					num = (short)1786707968;
					num = (short)549978112;
					if (num == 0)
					{
					}
					return new OnePortCharacterizationInsertionLossFittingLowFreqs(this.xelement_0.Element("LowFreqs"));
				}
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000CF16C File Offset: 0x000CD36C
		public OnePortCharacterizationInsertionLossFittingHighFreqs HighFreqs
		{
			get
			{
				short num = (short)522879285;
				short num2 = num;
				num = (short)463307061;
				switch (num2 == num)
				{
				default:
					num = (short)85983233;
					if (num == 0)
					{
					}
					num = (short)714539008;
					num = (short)1120272384;
					if (num == 0)
					{
					}
					return new OnePortCharacterizationInsertionLossFittingHighFreqs(this.xelement_0.Element("HighFreqs"));
				}
			}
		}

		// Token: 0x040004A4 RID: 1188
		private readonly XElement xelement_0;
	}
}
