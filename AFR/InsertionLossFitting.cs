using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000047 RID: 71
	public class InsertionLossFitting
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x0005843C File Offset: 0x0005663C
		public InsertionLossFitting(XElement xelement_1)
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x000584B8 File Offset: 0x000566B8
		public InsertionLossFittingLowFreqs LowFreqs
		{
			get
			{
				short num = (short)449559685;
				short num2 = num;
				num = (short)1955118213;
				switch (num2 == num)
				{
				default:
					num = (short)529137665;
					if (num == 0)
					{
					}
					num = (short)1023213568;
					num = (short)1187381248;
					if (num == 0)
					{
					}
					return new InsertionLossFittingLowFreqs(this.xelement_0.Element("LowFreqs"));
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0005853C File Offset: 0x0005673C
		public InsertionLossFittingHighFreqs HighFreqs
		{
			get
			{
				short num = (short)168280340;
				short num2 = num;
				num = (short)1012187412;
				switch (num2 == num)
				{
				default:
					num = (short)1167523840;
					if (num == 0)
					{
					}
					num = (short)889389056;
					num = (short)98172929;
					if (num == 0)
					{
					}
					return new InsertionLossFittingHighFreqs(this.xelement_0.Element("HighFreqs"));
				}
			}
		}

		// Token: 0x04000199 RID: 409
		private readonly XElement xelement_0;
	}
}
