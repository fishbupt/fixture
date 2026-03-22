using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000BA RID: 186
	[ComVisible(false)]
	public class AFRDUTGate
	{
		// Token: 0x06000CA9 RID: 3241 RVA: 0x000CD390 File Offset: 0x000CB590
		public AFRDUTGate(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("finalDutGating") == null)
			{
				this.xelement_0.Add(new XAttribute("finalDutGating", false));
			}
			if (this.xelement_0.Attribute("finalDutGatingOnlyRL") == null)
			{
				this.xelement_0.Add(new XAttribute("finalDutGatingOnlyRL", true));
			}
			if (this.xelement_0.Attribute("finalDutGatingDomainIndex") == null)
			{
				this.xelement_0.Add(new XAttribute("finalDutGatingDomainIndex", 0));
			}
			if (this.xelement_0.Attribute("finalDutGatingCoef") == null)
			{
				this.xelement_0.Add(new XAttribute("finalDutGatingCoef", 3.6));
			}
			if (this.xelement_0.Attribute("DutStandardIndex") == null)
			{
				this.xelement_0.Add(new XAttribute("DutStandardIndex", 0));
			}
			if (this.xelement_0.Attribute("finalDutILFitting") == null)
			{
				this.xelement_0.Add(new XAttribute("finalDutILFitting", false));
			}
			if (this.xelement_0.Element("ILFitting") == null)
			{
				this.xelement_0.Add(new XElement("ILFitting"));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x000CD530 File Offset: 0x000CB730
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x000CD5D4 File Offset: 0x000CB7D4
		public bool FinalDutGating
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)333586760;
					short num2 = num;
					num = (short)1238573384;
					switch (num2 == num)
					{
					default:
						num = (short)28114944;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("finalDutGating").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)39911425;
				if (num == 0)
				{
				}
				num = (short)2035023872;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1482883073;
					if (num == 0)
					{
					}
					num = (short)1533930087;
					short num2 = num;
					num = (short)1576004199;
					switch (num2 == num)
					{
					default:
					{
						num = (short)517603328;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Attribute("finalDutGating").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)1430388736;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x000CD678 File Offset: 0x000CB878
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x000CD71C File Offset: 0x000CB91C
		public bool FinalDutGatingOnlyRL
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1485028491;
					short num2 = num;
					num = (short)1842527371;
					switch (num2 == num)
					{
					default:
						num = (short)255066112;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("finalDutGatingOnlyRL").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)855244801;
				if (num == 0)
				{
				}
				num = (short)1419968512;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)24563370;
					short num2 = num;
					num = (short)102878890;
					switch (num2 == num)
					{
					default:
					{
						num = (short)573046784;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Attribute("finalDutGatingOnlyRL").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)1727135745;
				if (num == 0)
				{
				}
				num = (short)927727616;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000CD7C0 File Offset: 0x000CB9C0
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x000CD864 File Offset: 0x000CBA64
		public bool FinalDutILFitting
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1556543280;
					short num2 = num;
					num = (short)1636038448;
					switch (num2 == num)
					{
					default:
						num = (short)1772421120;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("finalDutILFitting").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)1099890689;
				if (num == 0)
				{
				}
				num = (short)228524032;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1510505820;
					short num2 = num;
					num = (short)2026208604;
					switch (num2 == num)
					{
					default:
					{
						num = (short)837746688;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Attribute("finalDutILFitting").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)177209345;
				if (num == 0)
				{
				}
				num = (short)311296000;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x000CD908 File Offset: 0x000CBB08
		public OnePortCharacterizationInsertionLossFitting ILFitting
		{
			get
			{
				short num = (short)1041822707;
				short num2 = num;
				num = (short)219476979;
				switch (num2 == num)
				{
				default:
					num = (short)236453888;
					num = (short)1863188480;
					if (num == 0)
					{
					}
					num = (short)420544513;
					if (num == 0)
					{
					}
					return new OnePortCharacterizationInsertionLossFitting(this.xelement_0.Element("ILFitting"));
				}
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x000CD98C File Offset: 0x000CBB8C
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x000CDA30 File Offset: 0x000CBC30
		public int FinalDutGatingDomainIndex
		{
			get
			{
				short num;
				int result;
				try
				{
					num = (short)1024697750;
					short num2 = num;
					num = (short)1415030166;
					switch (num2 == num)
					{
					default:
						num = (short)1776746496;
						if (num == 0)
						{
						}
						result = int.Parse(this.xelement_0.Attribute("finalDutGatingDomainIndex").Value);
						break;
					}
				}
				catch
				{
					result = 2;
				}
				num = (short)271712257;
				if (num == 0)
				{
				}
				num = (short)1174536192;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)109482496;
					short num2 = num;
					num = (short)67342848;
					switch (num2 == num)
					{
					default:
						num = (short)2000355328;
						if (num == 0)
						{
						}
						this.xelement_0.Attribute("finalDutGatingDomainIndex").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)961478657;
				if (num == 0)
				{
				}
				num = (short)318242816;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x000CDAD0 File Offset: 0x000CBCD0
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x000CDB78 File Offset: 0x000CBD78
		public float FinalDutGatingCoef
		{
			get
			{
				short num;
				float result;
				try
				{
					num = (short)634470358;
					short num2 = num;
					num = (short)312098774;
					switch (num2 == num)
					{
					default:
						num = (short)1965293568;
						if (num == 0)
						{
						}
						result = float.Parse(this.xelement_0.Attribute("finalDutGatingCoef").Value);
						break;
					}
				}
				catch
				{
					result = 2f;
				}
				num = (short)1838219265;
				if (num == 0)
				{
				}
				num = (short)21692416;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)2099423440;
					short num2 = num;
					num = (short)1289267408;
					switch (num2 == num)
					{
					default:
						num = (short)1998782465;
						if (num == 0)
						{
						}
						num = (short)1020461056;
						if (num == 0)
						{
						}
						this.xelement_0.Attribute("finalDutGatingCoef").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)612827136;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x000CDC18 File Offset: 0x000CBE18
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x000CDCBC File Offset: 0x000CBEBC
		public int DutStandardIndex
		{
			get
			{
				short num;
				int result;
				try
				{
					num = (short)1758742377;
					short num2 = num;
					num = (short)428492649;
					switch (num2 == num)
					{
					default:
						num = (short)676462593;
						if (num == 0)
						{
						}
						num = (short)1292697600;
						if (num == 0)
						{
						}
						result = int.Parse(this.xelement_0.Attribute("DutStandardIndex").Value);
						break;
					}
				}
				catch
				{
					result = 0;
				}
				num = (short)1204027392;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1368232405;
					short num2 = num;
					num = (short)1133285845;
					switch (num2 == num)
					{
					default:
						num = (short)2114650112;
						if (num == 0)
						{
						}
						num = (short)2071068673;
						if (num == 0)
						{
						}
						this.xelement_0.Attribute("DutStandardIndex").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)2043346944;
			}
		}

		// Token: 0x0400049C RID: 1180
		private readonly XElement xelement_0;
	}
}
