using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000042 RID: 66
	public class UserPresetRemoveFixture
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x00056AC0 File Offset: 0x00054CC0
		public UserPresetRemoveFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("CorrectionMethod") == null)
			{
				this.xelement_0.Add(new XElement("CorrectionMethod", PresetCorrectionMethod.PLTSMeas));
			}
			if (this.xelement_0.Element("EnableExtrapolation") == null)
			{
				this.xelement_0.Add(new XElement("EnableExtrapolation", false));
			}
			if (this.xelement_0.Element("CompensatePower") == null)
			{
				this.xelement_0.Add(new XElement("CompensatePower", false));
			}
			if (this.xelement_0.Element("PromptForCalset") == null)
			{
				this.xelement_0.Add(new XElement("PromptForCalset", false));
			}
			if (this.xelement_0.Element("ApplyToOtherCalset") == null)
			{
				this.xelement_0.Add(new XElement("ApplyToOtherCalset", false));
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00056BF0 File Offset: 0x00054DF0
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00056CA4 File Offset: 0x00054EA4
		public PresetCorrectionMethod CorrectionMethod
		{
			get
			{
				short num;
				PresetCorrectionMethod result;
				try
				{
					num = (short)1178749785;
					short num2 = num;
					num = (short)1893682009;
					switch (num2 == num)
					{
					default:
						num = (short)502267904;
						if (num == 0)
						{
						}
						result = (PresetCorrectionMethod)Enum.Parse(typeof(PresetCorrectionMethod), this.xelement_0.Element("CorrectionMethod").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetCorrectionMethod.PLTSMeas;
				}
				num = (short)2018639872;
				num = (short)2123890689;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1329650620;
				short num2 = num;
				num = (short)1252842428;
				switch (num2 == num)
				{
				default:
					num = (short)1737359361;
					if (num == 0)
					{
					}
					num = (short)1917255680;
					if (num == 0)
					{
					}
					num = (short)1138032640;
					this.xelement_0.Element("CorrectionMethod").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00056D34 File Offset: 0x00054F34
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00056DD8 File Offset: 0x00054FD8
		public bool EnableExtrapolation
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)332267521;
					if (num == 0)
					{
					}
					num = (short)157779712;
					short num2 = num;
					num = (short)667780864;
					switch (num2 == num)
					{
					default:
						num = (short)1361248256;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("EnableExtrapolation").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1579483136;
				return result;
			}
			set
			{
				short num = (short)2051103910;
				short num2 = num;
				num = (short)679304358;
				switch (num2 == num)
				{
				default:
					num = (short)14548993;
					if (num == 0)
					{
					}
					num = (short)2118123520;
					if (num == 0)
					{
					}
					num = (short)1077411840;
					this.xelement_0.Element("EnableExtrapolation").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00056E64 File Offset: 0x00055064
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00056F08 File Offset: 0x00055108
		public bool CompensatePower
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)259596613;
					short num2 = num;
					num = (short)149823813;
					switch (num2 == num)
					{
					default:
						num = (short)1665007616;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("CompensatePower").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)882704384;
				num = (short)1311703041;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1378776619;
				short num2 = num;
				num = (short)2036954667;
				switch (num2 == num)
				{
				default:
					num = (short)1423769600;
					if (num == 0)
					{
					}
					num = (short)316211201;
					if (num == 0)
					{
					}
					num = (short)183304192;
					this.xelement_0.Element("CompensatePower").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00056F94 File Offset: 0x00055194
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x00057038 File Offset: 0x00055238
		public bool PromptForCalset
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1508049500;
					short num2 = num;
					num = (short)741278300;
					switch (num2 == num)
					{
					default:
						num = (short)1316552705;
						if (num == 0)
						{
						}
						num = (short)767819776;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("PromptForCalset").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)789577728;
				return result;
			}
			set
			{
				short num = (short)132846999;
				short num2 = num;
				num = (short)1129387415;
				switch (num2 == num)
				{
				default:
					num = (short)11272193;
					if (num == 0)
					{
					}
					num = (short)1208680448;
					if (num == 0)
					{
					}
					num = (short)1205207040;
					this.xelement_0.Element("PromptForCalset").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x000570C4 File Offset: 0x000552C4
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x00057168 File Offset: 0x00055368
		public bool ApplyToOtherCalset
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1188938239;
					short num2 = num;
					num = (short)481739263;
					switch (num2 == num)
					{
					default:
						num = (short)599392256;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("ApplyToOtherCalset").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2023358464;
				num = (short)1817444353;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1130041750;
				short num2 = num;
				num = (short)1369248150;
				switch (num2 == num)
				{
				default:
					num = (short)773849089;
					if (num == 0)
					{
					}
					num = (short)1172242432;
					if (num == 0)
					{
					}
					num = (short)1429143552;
					this.xelement_0.Element("ApplyToOtherCalset").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000194 RID: 404
		private readonly XElement xelement_0;
	}
}
