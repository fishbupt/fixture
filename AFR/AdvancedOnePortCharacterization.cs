using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000BC RID: 188
	[ComVisible(false)]
	public class AdvancedOnePortCharacterization
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x000CE1DC File Offset: 0x000CC3DC
		public AdvancedOnePortCharacterization(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("Gating") == null)
			{
				this.xelement_0.Add(new XElement("Gating"));
			}
			if (this.xelement_0.Element("ILFitting") == null)
			{
				this.xelement_0.Add(new XElement("ILFitting"));
			}
			if (this.xelement_0.Attribute("gatingAlgorithm") == null)
			{
				this.xelement_0.Add(new XAttribute("gatingAlgorithm", GatingAlgorithm.const_1));
			}
			if (this.xelement_0.Attribute("SpikeTolerantParameter") == null)
			{
				this.xelement_0.Add(new XAttribute("SpikeTolerantParameter", "3"));
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000CE2C8 File Offset: 0x000CC4C8
		public void Reset()
		{
			short num = (short)803733506;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.xelement_0.Element("Gating").Remove();
					this.xelement_0.Add(new XElement("Gating"));
					num = (short)305266696;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					return;
				case 2:
					goto IL_1FC;
				case 3:
					this.xelement_0.Attribute("gatingAlgorithm").Value = GatingAlgorithm.const_1.ToString();
					num = (short)611057673;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (this.xelement_0.Attribute("SpikeTolerantParameter") != null)
					{
						num = (short)1288896512;
						num = (short)668860422;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 5:
				{
					num = (short)708804520;
					short num3 = num;
					num = (short)1572831144;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_CA;
					default:
						num = (short)918487040;
						if (num == 0)
						{
						}
						if (this.xelement_0.Attribute("gatingAlgorithm") != null)
						{
							num = (short)333250563;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87;
					}
					break;
				}
				case 6:
					this.xelement_0.Attribute("SpikeTolerantParameter").Value = "3";
					num = (short)269156353;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (this.xelement_0.Element("ILFitting") != null)
					{
						goto IL_CA;
					}
					break;
				case 8:
					goto IL_9D;
				case 9:
					goto IL_87;
				case 10:
					num = (short)691732481;
					if (num == 0)
					{
					}
					break;
				case 11:
					this.xelement_0.Element("ILFitting").Remove();
					this.xelement_0.Add(new XElement("ILFitting"));
					num = (short)1578500106;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_1FC;
				}
				num = (short)308543493;
				num2 = (int)((IntPtr)num);
				continue;
				IL_87:
				num = (short)1289289732;
				num2 = (int)((IntPtr)num);
				continue;
				IL_9D:
				num = (short)1424228359;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1FC:
				if (this.xelement_0.Element("Gating") != null)
				{
					num = (short)1973223424;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_9D;
				IL_CA:
				num = (short)1829699595;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000CE580 File Offset: 0x000CC780
		public OnePortCharacterizationGating Gating
		{
			get
			{
				short num = (short)2126808663;
				short num2 = num;
				num = (short)570918487;
				switch (num2 == num)
				{
				default:
					num = (short)547946496;
					if (num == 0)
					{
					}
					num = (short)299827200;
					num = (short)370081793;
					if (num == 0)
					{
					}
					return new OnePortCharacterizationGating(this.xelement_0.Element("Gating"));
				}
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x000CE604 File Offset: 0x000CC804
		public OnePortCharacterizationInsertionLossFitting ILFitting
		{
			get
			{
				short num = (short)6242495;
				short num2 = num;
				num = (short)125714623;
				switch (num2 == num)
				{
				default:
					num = (short)172097536;
					if (num == 0)
					{
					}
					num = (short)1751187456;
					num = (short)1388183553;
					if (num == 0)
					{
					}
					return new OnePortCharacterizationInsertionLossFitting(this.xelement_0.Element("ILFitting"));
				}
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x000CE688 File Offset: 0x000CC888
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x000CE738 File Offset: 0x000CC938
		public GatingAlgorithm GateAlgorithm
		{
			get
			{
				short num;
				GatingAlgorithm result;
				try
				{
					num = (short)786556493;
					short num2 = num;
					num = (short)905307725;
					switch (num2 == num)
					{
					default:
						num = (short)754057216;
						if (num == 0)
						{
						}
						num = (short)1225981953;
						if (num == 0)
						{
						}
						result = (GatingAlgorithm)Enum.Parse(typeof(GatingAlgorithm), this.xelement_0.Attribute("gatingAlgorithm").Value);
						break;
					}
				}
				catch
				{
					result = GatingAlgorithm.const_1;
				}
				num = (short)601554944;
				return result;
			}
			set
			{
				short num = (short)1927809476;
				short num2 = num;
				num = (short)357370308;
				switch (num2 == num)
				{
				default:
					num = (short)239599617;
					if (num == 0)
					{
					}
					num = (short)1311768576;
					num = (short)757923840;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("gatingAlgorithm").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x000CE7C8 File Offset: 0x000CC9C8
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x000CE880 File Offset: 0x000CCA80
		public double SpikeTolerantParameter
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2123409455;
					short num2 = num;
					num = (short)43100207;
					switch (num2 == num)
					{
					default:
					{
						num = (short)2043543552;
						if (num == 0)
						{
						}
						double num3 = 2.0;
						double.TryParse(this.xelement_0.Attribute("SpikeTolerantParameter").Value, out num3);
						result = num3;
						break;
					}
					}
				}
				catch
				{
					result = 2.0;
				}
				num = (short)302645248;
				num = (short)499056641;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)480660716;
				short num2 = num;
				num = (short)1793412332;
				switch (num2 == num)
				{
				default:
					num = (short)316669953;
					if (num == 0)
					{
					}
					num = (short)1867776000;
					num = (short)49414144;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("SpikeTolerantParameter").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x0400049E RID: 1182
		private readonly XElement xelement_0;
	}
}
