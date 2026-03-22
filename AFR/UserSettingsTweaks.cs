using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B9 RID: 185
	[ComVisible(false)]
	public class UserSettingsTweaks
	{
		// Token: 0x06000C7D RID: 3197 RVA: 0x000C8954 File Offset: 0x000C6B54
		public UserSettingsTweaks(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("improvedMeasuredFixtureZ0") == null)
			{
				this.xelement_0.Add(new XAttribute("improvedMeasuredFixtureZ0", false));
			}
			if (this.xelement_0.Element("AdvancedFixturedDutCharacterization") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedFixturedDutCharacterization"));
			}
			if (this.xelement_0.Element("AdvancedOnePortCharacterization") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedOnePortCharacterization"));
			}
			if (this.xelement_0.Element("AdvancedTwoPortsCharacterization") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedTwoPortsCharacterization"));
			}
			if (this.xelement_0.Element("TimeDomainSettings") == null)
			{
				this.xelement_0.Add(new XElement("TimeDomainSettings"));
			}
			XElement xelement = this.xelement_0.Element("TimeDomainSettings");
			if (xelement.Attribute("autoStartStop") == null)
			{
				xelement.Add(new XAttribute("autoStartStop", true));
			}
			if (xelement.Attribute("startNs") == null)
			{
				xelement.Add(new XAttribute("startNs", -0.2));
			}
			if (xelement.Attribute("stopNs") == null)
			{
				xelement.Add(new XAttribute("stopNs", 5.0));
			}
			if (xelement.Attribute("TDFirstAlias") == null)
			{
				xelement.Add(new XAttribute("TDFirstAlias", false));
			}
			if (xelement.Attribute("manualWindowCoefOn") == null)
			{
				xelement.Add(new XAttribute("manualWindowCoefOn", false));
			}
			if (xelement.Attribute("manualWindowCoefIndex") == null)
			{
				xelement.Add(new XAttribute("manualWindowCoefIndex", 2));
			}
			if (this.xelement_0.Element("DUTGating") == null)
			{
				this.xelement_0.Add(new XElement("DUTGating"));
			}
			if (this.xelement_0.Element("MeasuredFixtureZ0Iteration") == null)
			{
				this.xelement_0.Add(new XElement("MeasuredFixtureZ0Iteration"));
			}
			XElement xelement2 = this.xelement_0.Element("MeasuredFixtureZ0Iteration");
			if (xelement2.Attribute("tolerance") == null)
			{
				xelement2.Add(new XAttribute("tolerance", 0.1));
			}
			if (xelement2.Attribute("number") == null)
			{
				xelement2.Add(new XAttribute("number", 10));
			}
			if (xelement2.Attribute("MeasuredFixtureZ0IsAutoIteration") == null)
			{
				xelement2.Add(new XAttribute("MeasuredFixtureZ0IsAutoIteration", true));
			}
			if (xelement2.Attribute("AutoIterateIfRefZ0Set") == null)
			{
				xelement2.Add(new XAttribute("AutoIterateIfRefZ0Set", true));
			}
			if (xelement2.Attribute("MeasuredDUTFixtureIMC") == null)
			{
				xelement2.Add(new XAttribute("MeasuredDUTFixtureIMC", true));
			}
			if (xelement2.Attribute("IsFineTuningEnabled") == null)
			{
				xelement2.Add(new XAttribute("IsFineTuningEnabled", true));
			}
			if (xelement2.Attribute("IsEnhancedImpedanceIterationEnabled") == null)
			{
				xelement2.Add(new XAttribute("IsEnhancedImpedanceIterationEnabled", true));
			}
			if (this.xelement_0.Element("ModeConversion") == null)
			{
				this.xelement_0.Add(new XElement("ModeConversion"));
			}
			XElement xelement3 = this.xelement_0.Element("ModeConversion");
			if (xelement3.Attribute("on") == null)
			{
				xelement3.Add(new XAttribute("on", true));
			}
			if (this.xelement_0.Attribute("EnableUserPreset") == null)
			{
				this.xelement_0.Add(new XAttribute("EnableUserPreset", false));
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x000C8E04 File Offset: 0x000C7004
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x000C8EA8 File Offset: 0x000C70A8
		public bool ImprovedMeasuredFixtureZ0
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)701867311;
					short num2 = num;
					num = (short)111846703;
					switch (num2 == num)
					{
					default:
						num = (short)267649024;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("improvedMeasuredFixtureZ0").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1331691520;
				num = (short)767361025;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)768898068;
				short num2 = num;
				num = (short)581334036;
				switch (num2 == num)
				{
				default:
					num = (short)1246363648;
					break;
				case true:
					break;
				}
				num = (short)965017601;
				if (num == 0)
				{
				}
				num = (short)214171648;
				if (num == 0)
				{
				}
				this.xelement_0.Attribute("improvedMeasuredFixtureZ0").Value = value.ToString();
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x000C8F34 File Offset: 0x000C7134
		public void ResetImprovedMeasuredFixtureZ0()
		{
			short num;
			try
			{
				num = (short)2030026509;
				short num2 = num;
				num = (short)902217485;
				switch (num2 == num)
				{
				default:
					num = (short)627638272;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("improvedMeasuredFixtureZ0").Remove();
					break;
				}
			}
			catch
			{
			}
			num = (short)1329004544;
			num = (short)1165426689;
			if (num == 0)
			{
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x000C8FCC File Offset: 0x000C71CC
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x000C9104 File Offset: 0x000C7304
		public double MeasuredFixtureZ0IterationTolerance
		{
			get
			{
				short num2;
				double result;
				try
				{
					for (;;)
					{
						double num = double.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("tolerance").Value);
						num2 = (short)505937922;
						int num3 = (int)((IntPtr)num2);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								result = 0.1;
								num2 = (short)1513488387;
								num3 = (int)((IntPtr)num2);
								continue;
							case 1:
								goto IL_EF;
							case 2:
							{
								if (num <= 0.0)
								{
									num2 = (short)1234698240;
									num3 = (int)((IntPtr)num2);
									continue;
								}
								result = num;
								num2 = (short)1180269295;
								short num4 = num2;
								num2 = (short)969898735;
								switch ((num4 == num2) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									num2 = (short)307953664;
									if (num2 == 0)
									{
									}
									num2 = (short)1723269121;
									num3 = (int)((IntPtr)num2);
									continue;
								}
								break;
							}
							case 3:
								goto IL_F1;
							}
							break;
						}
					}
					IL_EF:
					IL_F1:;
				}
				catch
				{
					result = 0.1;
				}
				num2 = (short)973602816;
				num2 = (short)320143361;
				if (num2 == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)438582383;
					short num2 = num;
					num = (short)1583234159;
					switch (num2 == num)
					{
					default:
						num = (short)1359282176;
						if (num == 0)
						{
						}
						num = (short)2009595905;
						if (num == 0)
						{
						}
						this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("tolerance").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)994050048;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x000C91B4 File Offset: 0x000C73B4
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x000C92D8 File Offset: 0x000C74D8
		public int MeasuredFixtureZ0IterationNumber
		{
			get
			{
				short num2;
				int result;
				try
				{
					for (;;)
					{
						int num = (int)double.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("number").Value);
						num2 = (short)1624113154;
						int num3 = (int)((IntPtr)num2);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								result = 99;
								num2 = (short)1385234435;
								num3 = (int)((IntPtr)num2);
								continue;
							case 1:
								goto IL_E2;
							case 2:
							{
								if (num > 99)
								{
									num2 = (short)229638144;
									num3 = (int)((IntPtr)num2);
									continue;
								}
								result = num;
								num2 = (short)480114267;
								short num4 = num2;
								num2 = (short)879294043;
								switch ((num4 == num2) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									num2 = (short)2118320128;
									if (num2 == 0)
									{
									}
									num2 = (short)1648164865;
									num3 = (int)((IntPtr)num2);
									continue;
								}
								break;
							}
							case 3:
								goto IL_E4;
							}
							break;
						}
					}
					IL_E2:
					IL_E4:;
				}
				catch
				{
					result = 10;
				}
				num2 = (short)924516352;
				num2 = (short)768409601;
				if (num2 == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1405851166;
					short num2 = num;
					num = (short)14784030;
					switch (num2 == num)
					{
					default:
						num = (short)1296498688;
						if (num == 0)
						{
						}
						this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("number").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)953352192;
				num = (short)1746665473;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000C9388 File Offset: 0x000C7588
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x000C9438 File Offset: 0x000C7638
		public bool MeasuredFixtureZ0IsAutoIteration
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1797633085;
					short num2 = num;
					num = (short)1102754877;
					switch (num2 == num)
					{
					default:
						num = (short)1019150336;
						if (num == 0)
						{
						}
						num = (short)572653569;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("MeasuredFixtureZ0IsAutoIteration").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2120417280;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)792718124;
					short num2 = num;
					num = (short)1465183020;
					switch (num2 == num)
					{
					default:
						num = (short)356450304;
						if (num == 0)
						{
						}
						this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("MeasuredFixtureZ0IsAutoIteration").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)1682636800;
				num = (short)1723858945;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x000C94E8 File Offset: 0x000C76E8
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x000C9598 File Offset: 0x000C7798
		public bool MeasuredDUTFixtureIMC
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1947444891;
					short num2 = num;
					num = (short)2090903195;
					switch (num2 == num)
					{
					default:
						num = (short)2071920641;
						if (num == 0)
						{
						}
						num = (short)402915328;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("MeasuredDUTFixtureIMC").Value);
						break;
					}
				}
				catch
				{
					result = true;
				}
				num = (short)1212416000;
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)954709156;
					short num2 = num;
					num = (short)794997924;
					switch (num2 == num)
					{
					default:
						num = (short)274661376;
						if (num == 0)
						{
						}
						this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("MeasuredDUTFixtureIMC").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)1672609792;
				num = (short)818610177;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x000C9648 File Offset: 0x000C7848
		public void ResetMeasuredFixtureZ0Iteration()
		{
			short num;
			try
			{
				num = (short)812290661;
				short num2 = num;
				num = (short)646222437;
				switch (num2 == num)
				{
				default:
					num = (short)1931345921;
					if (num == 0)
					{
					}
					num = (short)1292828672;
					if (num == 0)
					{
					}
					this.xelement_0.Element("MeasuredFixtureZ0Iteration").Remove();
					break;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			num = (short)739639296;
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x000C96EC File Offset: 0x000C78EC
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x000C979C File Offset: 0x000C799C
		public bool AutoIterateIfRefZ0Set
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2136408570;
					short num2 = num;
					num = (short)587727354;
					switch (num2 == num)
					{
					default:
						num = (short)365232128;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("AutoIterateIfRefZ0Set").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)946077696;
				num = (short)311623681;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)35389441;
				if (num == 0)
				{
				}
				num = (short)205062144;
				num = (short)2138282410;
				short num2 = num;
				num = (short)1447467434;
				switch (num2 == num)
				{
				default:
					num = (short)795017216;
					if (num == 0)
					{
					}
					this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("AutoIterateIfRefZ0Set").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x000C9838 File Offset: 0x000C7A38
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x000C98E8 File Offset: 0x000C7AE8
		public bool IsFineTuningEnabled
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)171774791;
					short num2 = num;
					num = (short)426578759;
					switch (num2 == num)
					{
					default:
						num = (short)1748041728;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("IsFineTuningEnabled").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)114229248;
				num = (short)375521281;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)843309496;
				short num2 = num;
				num = (short)1693770168;
				switch (num2 == num)
				{
				default:
					num = (short)880279552;
					break;
				case true:
					break;
				}
				num = (short)88670209;
				if (num == 0)
				{
				}
				num = (short)231538688;
				if (num == 0)
				{
				}
				this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("IsFineTuningEnabled").Value = value.ToString();
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x000C9984 File Offset: 0x000C7B84
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x000C9A34 File Offset: 0x000C7C34
		public bool IsEnhancedImpedanceIterationEnabled
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1132593153;
					if (num == 0)
					{
					}
					num = (short)1222189212;
					short num2 = num;
					num = (short)1597055132;
					switch (num2 == num)
					{
					default:
						num = (short)1588920320;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("IsEnhancedImpedanceIterationEnabled").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)875888640;
				return result;
			}
			set
			{
				short num = (short)687701580;
				short num2 = num;
				num = (short)1372421708;
				switch (num2 == num)
				{
				default:
					num = (short)444923904;
					break;
				case true:
					break;
				}
				num = (short)1008730113;
				if (num == 0)
				{
				}
				num = (short)1173553152;
				if (num == 0)
				{
				}
				this.xelement_0.Element("MeasuredFixtureZ0Iteration").Attribute("IsEnhancedImpedanceIterationEnabled").Value = value.ToString();
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x000C9AD0 File Offset: 0x000C7CD0
		public AFRDUTGate DUTFinalGate
		{
			get
			{
				short num = (short)272640706;
				short num2 = num;
				num = (short)1712204482;
				switch (num2 == num)
				{
				default:
					num = (short)433258496;
					break;
				case true:
					break;
				}
				num = (short)46202881;
				if (num == 0)
				{
				}
				num = (short)1194196992;
				if (num == 0)
				{
				}
				return new AFRDUTGate(this.xelement_0.Element("DUTGating"));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x000C9B54 File Offset: 0x000C7D54
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x000C9C04 File Offset: 0x000C7E04
		public bool ManualWindowCoefOn
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)926480051;
					short num2 = num;
					num = (short)2030171827;
					switch (num2 == num)
					{
					default:
						num = (short)695468032;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("manualWindowCoefOn").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1441857536;
				num = (short)1114832897;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1242716282;
					short num2 = num;
					num = (short)74143866;
					switch (num2 == num)
					{
					default:
					{
						num = (short)1039073281;
						if (num == 0)
						{
						}
						num = (short)717750272;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Element("TimeDomainSettings").Attribute("manualWindowCoefOn").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)518782976;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x000C9CB4 File Offset: 0x000C7EB4
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x000C9D64 File Offset: 0x000C7F64
		public int ManualWindowCoefIndex
		{
			get
			{
				short num;
				int result;
				try
				{
					num = (short)722015066;
					short num2 = num;
					num = (short)1793332058;
					switch (num2 == num)
					{
					default:
						num = (short)561184768;
						if (num == 0)
						{
						}
						result = int.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("manualWindowCoefIndex").Value);
						break;
					}
				}
				catch
				{
					result = 2;
				}
				num = (short)1369505792;
				num = (short)1091829761;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)284477231;
					short num2 = num;
					num = (short)1280427823;
					switch (num2 == num)
					{
					default:
						num = (short)210305025;
						if (num == 0)
						{
						}
						num = (short)844759040;
						if (num == 0)
						{
						}
						this.xelement_0.Element("TimeDomainSettings").Attribute("manualWindowCoefIndex").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)171573248;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x000C9E14 File Offset: 0x000C8014
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x000C9EC4 File Offset: 0x000C80C4
		public bool TDFirstAlias
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)771199653;
					short num2 = num;
					num = (short)2134938277;
					switch (num2 == num)
					{
					default:
						num = (short)1292632064;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("TDFirstAlias").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2012545024;
				num = (short)20316161;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1583960009;
					short num2 = num;
					num = (short)1470517193;
					switch (num2 == num)
					{
					default:
					{
						num = (short)1438449664;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Element("TimeDomainSettings").Attribute("TDFirstAlias").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)233570304;
				num = (short)558039041;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x000C9F74 File Offset: 0x000C8174
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x000CA028 File Offset: 0x000C8228
		public bool ManualStartStopTimeOn
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2082295775;
					short num2 = num;
					num = (short)636899295;
					switch (num2 == num)
					{
					default:
						num = (short)583663616;
						if (num == 0)
						{
						}
						result = !bool.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("autoStartStop").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)423624704;
				num = (short)1984036865;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1760717204;
					short num2 = num;
					num = (short)1510893972;
					switch (num2 == num)
					{
					default:
					{
						num = (short)792199169;
						if (num == 0)
						{
						}
						num = (short)1918173184;
						if (num == 0)
						{
						}
						bool flag = !value;
						this.xelement_0.Element("TimeDomainSettings").Attribute("autoStartStop").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)223346688;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x000CA0DC File Offset: 0x000C82DC
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x000CA194 File Offset: 0x000C8394
		public double ManualStartTimeNs
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)2070664615;
					short num2 = num;
					num = (short)1448662439;
					switch (num2 == num)
					{
					default:
						num = (short)1242038272;
						if (num == 0)
						{
						}
						result = double.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("startNs").Value);
						break;
					}
				}
				catch
				{
					result = -0.2;
				}
				num = (short)1911422976;
				num = (short)822738945;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)902509716;
					short num2 = num;
					num = (short)1193489556;
					switch (num2 == num)
					{
					default:
						num = (short)1036910592;
						if (num == 0)
						{
						}
						this.xelement_0.Element("TimeDomainSettings").Attribute("startNs").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)548470784;
				num = (short)1917124609;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x000CA244 File Offset: 0x000C8444
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x000CA2FC File Offset: 0x000C84FC
		public double ManualStopTimeNs
		{
			get
			{
				short num;
				double result;
				try
				{
					num = (short)813851860;
					short num2 = num;
					num = (short)1284007124;
					switch (num2 == num)
					{
					default:
						num = (short)2141716480;
						if (num == 0)
						{
						}
						result = double.Parse(this.xelement_0.Element("TimeDomainSettings").Attribute("stopNs").Value);
						break;
					}
				}
				catch
				{
					result = -0.2;
				}
				num = (short)1199308800;
				num = (short)747438081;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)774071771;
					short num2 = num;
					num = (short)45114843;
					switch (num2 == num)
					{
					default:
						num = (short)757530624;
						if (num == 0)
						{
						}
						this.xelement_0.Element("TimeDomainSettings").Attribute("stopNs").Value = value.ToString();
						break;
					}
				}
				catch
				{
				}
				num = (short)1635123200;
				num = (short)1132724225;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x000CA3AC File Offset: 0x000C85AC
		public void ResetTimeDomainSettings()
		{
			short num;
			try
			{
				num = (short)912969302;
				short num2 = num;
				num = (short)1202835030;
				switch (num2 == num)
				{
				default:
					num = (short)1731854336;
					if (num == 0)
					{
					}
					this.xelement_0.Element("TimeDomainSettings").Remove();
					break;
				}
			}
			catch
			{
			}
			num = (short)327155712;
			num = (short)1124139009;
			if (num == 0)
			{
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x000CA444 File Offset: 0x000C8644
		public AdvancedFixturedDutCharacterization FixtureDutCharacterization
		{
			get
			{
				short num = (short)201129984;
				num = (short)1815709857;
				short num2 = num;
				num = (short)22710433;
				switch (num2 == num)
				{
				default:
					num = (short)1613234177;
					if (num == 0)
					{
					}
					num = (short)488767488;
					if (num == 0)
					{
					}
					return new AdvancedFixturedDutCharacterization(this.xelement_0.Element("AdvancedFixturedDutCharacterization"));
				}
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x000CA4C8 File Offset: 0x000C86C8
		public AdvancedOnePortCharacterization OnePortCharacterization
		{
			get
			{
				short num = (short)901251072;
				num = (short)1164138955;
				short num2 = num;
				num = (short)468933067;
				switch (num2 == num)
				{
				default:
					num = (short)2021064705;
					if (num == 0)
					{
					}
					num = (short)750780416;
					if (num == 0)
					{
					}
					return new AdvancedOnePortCharacterization(this.xelement_0.Element("AdvancedOnePortCharacterization"));
				}
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x000CA54C File Offset: 0x000C874C
		public AdvancedTwoPortsThruCharacterization TwoPortsCharacterization
		{
			get
			{
				short num = (short)303955968;
				num = (short)279858366;
				short num2 = num;
				num = (short)1581993150;
				switch (num2 == num)
				{
				default:
					num = (short)560857088;
					if (num == 0)
					{
					}
					num = (short)736296961;
					if (num == 0)
					{
					}
					return new AdvancedTwoPortsThruCharacterization(this.xelement_0.Element("AdvancedTwoPortsCharacterization"));
				}
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x000CA5D0 File Offset: 0x000C87D0
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x000CA754 File Offset: 0x000C8954
		public bool ModeConversionOn
		{
			get
			{
				short num;
				bool result;
				try
				{
					for (;;)
					{
						num = (short)2131695203;
						short num2 = num;
						num = (short)901125731;
						XElement xelement;
						int num3;
						XAttribute xattribute;
						switch ((num2 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_BE:
							if (xelement == null)
							{
								num = (short)164954114;
								num3 = (int)((IntPtr)num);
							}
							else
							{
								xattribute = xelement.Attribute("on");
								num = (short)1128660995;
								num3 = (int)((IntPtr)num);
							}
							break;
						case 1:
							goto IL_C6;
						default:
							goto IL_C6;
						}
						for (;;)
						{
							IL_87:
							switch (num3)
							{
							case 0:
								goto IL_BE;
							case 1:
								goto IL_133;
							case 2:
								result = true;
								num = (short)764411905;
								num3 = (int)((IntPtr)num);
								continue;
							case 3:
								if (xattribute == null)
								{
									num = (short)209518597;
									num3 = (int)((IntPtr)num);
									continue;
								}
								result = bool.Parse(xattribute.Value);
								num = (short)468058118;
								num3 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_135;
							case 5:
								result = true;
								num = (short)1779630084;
								num3 = (int)((IntPtr)num);
								continue;
							case 6:
								goto IL_137;
							}
							break;
						}
						continue;
						IL_C6:
						num = (short)1931608064;
						if (num == 0)
						{
						}
						xelement = this.xelement_0.Element("ModeConversion");
						num = (short)729284608;
						num3 = (int)((IntPtr)num);
						goto IL_87;
					}
					IL_133:
					IL_135:
					IL_137:;
				}
				catch
				{
					result = true;
				}
				num = (short)2006712320;
				num = (short)1979449345;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num;
				try
				{
					num = (short)1061940288;
					short num2 = num;
					num = (short)2060840000;
					switch (num2 == num)
					{
					default:
					{
						num = (short)702087168;
						if (num == 0)
						{
						}
						bool flag = value;
						this.xelement_0.Element("ModeConversion").Attribute("on").Value = flag.ToString();
						break;
					}
					}
				}
				catch
				{
				}
				num = (short)713162752;
				num = (short)1321205761;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000CA804 File Offset: 0x000C8A04
		public void ResetModeConversion()
		{
			short num;
			try
			{
				num = (short)1336652449;
				short num2 = num;
				num = (short)1360245409;
				int num3;
				XElement xelement;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					for (;;)
					{
						IL_BE:
						switch (num3)
						{
						case 0:
							xelement.Remove();
							num = (short)1670184962;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							if (xelement != null)
							{
								num = (short)759889921;
								if (num == 0)
								{
								}
								num = (short)1677197312;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_44;
						case 2:
							goto IL_44;
						case 3:
							goto IL_D6;
						}
						break;
						IL_44:
						num = (short)729022467;
						num3 = (int)((IntPtr)num);
					}
					break;
					IL_D6:
					goto IL_DB;
				default:
					num = (short)1634926592;
					if (num != 0)
					{
					}
					break;
				}
				xelement = this.xelement_0.Element("ModeConversion");
				num = (short)548732929;
				num3 = (int)((IntPtr)num);
				goto IL_BE;
			}
			catch
			{
			}
			IL_DB:
			num = (short)1799159808;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x000CA908 File Offset: 0x000C8B08
		public void ResetDutGate()
		{
			short num;
			try
			{
				num = (short)2066829765;
				short num2 = num;
				num = (short)1629442501;
				int num3;
				XElement xelement;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					for (;;)
					{
						IL_AD:
						switch (num3)
						{
						case 0:
							xelement.Remove();
							num = (short)2116485122;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							if (xelement != null)
							{
								num = (short)2113339392;
								num3 = (int)((IntPtr)num);
								continue;
							}
							goto IL_44;
						case 2:
							goto IL_44;
						case 3:
							goto IL_C5;
						}
						break;
						IL_44:
						num = (short)2013659139;
						num3 = (int)((IntPtr)num);
					}
					break;
					IL_C5:
					goto IL_CA;
				default:
					num = (short)882311168;
					if (num != 0)
					{
					}
					break;
				}
				xelement = this.xelement_0.Element("DUTGating");
				num = (short)2023948289;
				num3 = (int)((IntPtr)num);
				goto IL_AD;
			}
			catch
			{
			}
			IL_CA:
			num = (short)1558577152;
			num = (short)198639617;
			if (num == 0)
			{
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x000CAA0C File Offset: 0x000C8C0C
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x000CAA94 File Offset: 0x000C8C94
		public bool EnableUserPreset
		{
			get
			{
				short num = (short)409272320;
				num = (short)1656684226;
				short num2 = num;
				num = (short)567606978;
				switch (num2 == num)
				{
				default:
					num = (short)1871577088;
					if (num == 0)
					{
					}
					num = (short)11075585;
					if (num == 0)
					{
					}
					return bool.Parse(this.xelement_0.Attribute("EnableUserPreset").Value);
				}
			}
			set
			{
				short num = (short)274137088;
				num = (short)339445394;
				short num2 = num;
				num = (short)1998947986;
				switch (num2 == num)
				{
				default:
					num = (short)633733121;
					if (num == 0)
					{
					}
					num = (short)2067333120;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("EnableUserPreset").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x000CAB20 File Offset: 0x000C8D20
		public void SaveUserPresetSettings()
		{
			short num = (short)191889408;
			switch (num)
			{
			}
			for (;;)
			{
				num = (short)871694336;
				UserPresetAdvancedConfiguration advancedConfiguration = AFRUserPreset.Instance.AdvancedConfiguration;
				num = (short)1651572756;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					InsertionLossFittingHighFreqs highFreqs;
					OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs2;
					UserSettingsTweaks tweaks;
					UserPresetGeneralConfig general;
					UserPresetTwoPortsCharacterization twoPortsConfig;
					AdvancedTwoPortsThruCharacterization twoPortsCharacterization;
					TDomainSettings settingsTD;
					AFRDUTGate dutfinalGate;
					switch (num2)
					{
					case 0:
					{
						OnePortCharacterizationGating gating;
						int mode = (int)gating.Mode;
						OnePortGatingSettings gating2;
						gating2.Mode = (PresetOnePortGatingMode)mode;
						bool flag = true;
						num = (short)1215430690;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						highFreqs.Begin = highFreqs2.Begin;
						bool flag = true;
						num = (short)611385420;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_7A0;
					case 3:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating2.N = gating.N;
						bool flag = true;
						num = (short)640876580;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_CC6;
					case 5:
						if (tweaks.MeasuredFixtureZ0IterationTolerance != general.Tolerance)
						{
							num = (short)1440809016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E83;
					case 6:
					case 27:
						goto IL_215;
					case 7:
						goto IL_924;
					case 8:
					{
						general.EnableFineTuning = tweaks.IsFineTuningEnabled;
						bool flag = true;
						num = (short)1310916689;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						twoPortsConfig.EnforceIntegrity = twoPortsCharacterization.IntegrityEnforcement;
						bool flag = true;
						num = (short)1238040658;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						if (tweaks.IsFineTuningEnabled != general.EnableFineTuning)
						{
							num = (short)1540227080;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6BE;
					case 11:
						goto IL_99F;
					case 12:
						goto IL_751;
					case 13:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating2.Position2 = gating.Position2;
						bool flag = true;
						num = (short)1532100612;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (tweaks.IsEnhancedImpedanceIterationEnabled != general.EnableEnhancedImpedanceIteration)
						{
							num = (short)948764701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_713;
					case 15:
					{
						settingsTD.FitThrus = dutfinalGate.FinalDutILFitting;
						bool flag = true;
						num = (short)730988608;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						if (tweaks.ManualStartStopTimeOn != settingsTD.EnableManualStartStop)
						{
							num = (short)742719543;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6D5;
					case 17:
					{
						general.AutoIterateIfMethodChecked = tweaks.MeasuredFixtureZ0IsAutoIteration;
						bool flag = true;
						num = (short)425721975;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						general.EnableModeConversion = tweaks.ModeConversionOn;
						bool flag = true;
						num = (short)1962868762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						UserPresetOnePortCharacterization onePortConfig;
						onePortConfig.SpikeToleranceParameter = tweaks.OnePortCharacterization.SpikeTolerantParameter;
						bool flag = true;
						num = (short)1187184734;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						if (advancedConfiguration == null)
						{
							num = (short)2035548213;
							num2 = (int)((IntPtr)num);
							continue;
						}
						tweaks = UserSettings.Instance.Tweaks;
						bool flag = false;
						UserPresetOnePortCharacterization onePortConfig = advancedConfiguration.OnePortConfig;
						OnePortGatingSettings gating2 = onePortConfig.Gating;
						OnePortCharacterizationGating gating = tweaks.OnePortCharacterization.Gating;
						num = (short)1727856679;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Position1 != gating2.Position1)
						{
							num = (short)145686618;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_892;
					}
					case 22:
						goto IL_8F;
					case 23:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						highFreqs3.MergePoint = highFreqs4.MergePoint;
						bool flag = true;
						num = (short)724631629;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						if (twoPortsCharacterization.ReciprocityEnforcement != twoPortsConfig.EnforceReciprocity)
						{
							num = (short)1193672807;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6A7;
					case 25:
						if (dutfinalGate.FinalDutGating != settingsTD.CheckDutGate)
						{
							num = (short)1055850594;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_39E;
					case 26:
						goto IL_B7E;
					case 28:
						goto IL_E83;
					case 29:
					{
						general.EnableEnhancedImpedanceIteration = tweaks.IsEnhancedImpedanceIterationEnabled;
						bool flag = true;
						num = (short)1725825099;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
						goto IL_C30;
					case 31:
						if (tweaks.TDFirstAlias != settingsTD.UseAliasFreeStepFreq)
						{
							num = (short)1955528814;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8A9;
					case 32:
						goto IL_962;
					case 33:
						if (highFreqs2.MergeSpan != highFreqs.MergeSpan)
						{
							num = (short)270729339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_184;
					case 34:
						goto IL_DA9;
					case 35:
						if (tweaks.MeasuredDUTFixtureIMC != general.CorrectImpedance)
						{
							num = (short)1456799861;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B5;
					case 36:
						goto IL_4BD;
					case 37:
					{
						settingsTD.GateType = PresetGateType.Differential;
						bool flag = true;
						num = (short)709296155;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						goto IL_BBC;
					case 39:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Mode != (OnePortAfrGatingPositionMode)gating2.Mode)
						{
							num = (short)739180544;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA9;
					}
					case 40:
					{
						settingsTD.GateCoeff = dutfinalGate.FinalDutGatingCoef;
						bool flag = true;
						num = (short)331481187;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 41:
						if (dutfinalGate.FinalDutGatingOnlyRL != settingsTD.ReflectOnly)
						{
							num = (short)1814691892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8E7;
					case 42:
					{
						int gateAlgorithm = (int)twoPortsCharacterization.GateAlgorithm;
						twoPortsConfig.GatingAlgorithm = (PresetGatingAlgorithm)gateAlgorithm;
						bool flag = true;
						num = (short)867762272;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 43:
						if (tweaks.AutoIterateIfRefZ0Set != general.AutoIterateIfZ0Set)
						{
							num = (short)419364933;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62B;
					case 44:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Position2 != gating2.Position2)
						{
							num = (short)1931280397;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CC6;
					}
					case 45:
					{
						settingsTD.WindowCoeffType = (PresetWindowCoeffType)tweaks.ManualWindowCoefIndex;
						bool flag = true;
						num = (short)1929117707;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
					{
						settingsTD.GateType = PresetGateType.SingleEnded;
						bool flag = true;
						num = (short)1041956870;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
						if (tweaks.ManualWindowCoefOn != settingsTD.CheckWindowCoeff)
						{
							num = (short)1946484827;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C30;
					case 48:
						if (dutfinalGate.FinalDutGatingDomainIndex == 0)
						{
							num = (short)1599668324;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)11403372;
						num2 = (int)((IntPtr)num);
						continue;
					case 49:
						if (highFreqs2.MergePoint != highFreqs.MergePoint)
						{
							num = (short)1994850382;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BBC;
					case 50:
						if (tweaks.ModeConversionOn != general.EnableModeConversion)
						{
							num = (short)349634578;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B7E;
					case 51:
					{
						UserPresetOnePortCharacterization onePortConfig;
						if (tweaks.OnePortCharacterization.SpikeTolerantParameter != onePortConfig.SpikeToleranceParameter)
						{
							num = (short)658702355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E0;
					}
					case 52:
					{
						settingsTD.ReflectOnly = dutfinalGate.FinalDutGatingOnlyRL;
						bool flag = true;
						num = (short)282460222;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
						return;
					case 54:
					{
						UserPresetOnePortCharacterization onePortConfig;
						InsertionLossFitting ilfitting = onePortConfig.ILFitting;
						InsertionLossFittingLowFreqs lowFreqs = ilfitting.LowFreqs;
						OnePortCharacterizationInsertionLossFittingLowFreqs lowFreqs2 = tweaks.OnePortCharacterization.ILFitting.LowFreqs;
						if (lowFreqs2.Begin != lowFreqs.Begin)
						{
							lowFreqs.Begin = lowFreqs2.Begin;
							bool flag = true;
						}
						if (lowFreqs2.End != lowFreqs.End)
						{
							lowFreqs.End = lowFreqs2.End;
							bool flag = true;
						}
						if (lowFreqs2.MergePoint != lowFreqs.MergePoint)
						{
							lowFreqs.MergePoint = lowFreqs2.MergePoint;
							bool flag = true;
						}
						if (lowFreqs2.MergeSpan != lowFreqs.MergeSpan)
						{
							lowFreqs.MergeSpan = lowFreqs2.MergeSpan;
							bool flag = true;
						}
						InsertionLossFittingHighFreqs highFreqs3 = ilfitting.HighFreqs;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4 = tweaks.OnePortCharacterization.ILFitting.HighFreqs;
						num = (short)247332923;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 55:
					{
						settingsTD.EnableManualStartStop = tweaks.ManualStartStopTimeOn;
						bool flag = true;
						num = (short)1325858896;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
					{
						general.Tolerance = tweaks.MeasuredFixtureZ0IterationTolerance;
						bool flag = true;
						num = (short)637009948;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 57:
						if (twoPortsCharacterization.GateAlgorithm != (GatingAlgorithm)twoPortsConfig.GatingAlgorithm)
						{
							num = (short)613351466;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4D4;
					case 58:
						if (tweaks.ManualWindowCoefIndex != (int)settingsTD.WindowCoeffType)
						{
							num = (short)957022253;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_99F;
					case 59:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						if (highFreqs4.Begin != highFreqs3.Begin)
						{
							num = (short)839254117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_962;
					}
					case 60:
						goto IL_7DE;
					case 61:
						if (tweaks.MeasuredFixtureZ0IterationNumber != general.NumOfIterations)
						{
							num = (short)648151161;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_924;
					case 62:
						goto IL_8E7;
					case 63:
					{
						twoPortsConfig.Apply2ndGatingS22 = twoPortsCharacterization.Apply2ndGatingS22;
						bool flag = true;
						num = (short)1195376753;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 64:
						goto IL_1C2;
					case 65:
						goto IL_8A9;
					case 66:
						goto IL_892;
					case 67:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						highFreqs3.End = highFreqs4.End;
						bool flag = true;
						num = (short)1601241090;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 68:
						goto IL_614;
					case 69:
					{
						general.AutoIterateIfZ0Set = tweaks.AutoIterateIfRefZ0Set;
						bool flag = true;
						num = (short)1800667222;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 70:
						if (twoPortsCharacterization.Apply2ndGatingS22 != twoPortsConfig.Apply2ndGatingS22)
						{
							num = (short)264306751;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_22C;
					case 71:
					{
						settingsTD.StartTime = tweaks.ManualStartTimeNs;
						bool flag = true;
						num = (short)1794441238;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 72:
						if (highFreqs2.End != highFreqs.End)
						{
							num = (short)355336277;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7DE;
					case 73:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						if (highFreqs4.End != highFreqs3.End)
						{
							num = (short)1239482435;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7A0;
					}
					case 74:
						if (twoPortsCharacterization.RecallEnforcedFDut != twoPortsConfig.RecallEnforcedFixtDut)
						{
							num = (short)409337945;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_751;
					case 75:
						goto IL_713;
					case 76:
						goto IL_690;
					case 77:
						goto IL_26A;
					case 78:
					{
						highFreqs.MergePoint = highFreqs2.MergePoint;
						bool flag = true;
						num = (short)1592983590;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 79:
						goto IL_41A;
					case 80:
						goto IL_6D5;
					case 81:
						goto IL_6BE;
					case 82:
						goto IL_539;
					case 83:
						goto IL_6A7;
					case 84:
						if (highFreqs2.Begin != highFreqs.Begin)
						{
							num = (short)450560001;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_690;
					case 85:
					{
						highFreqs.End = highFreqs2.End;
						bool flag = true;
						num = (short)1451032636;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 86:
						goto IL_62B;
					case 87:
						goto IL_F2;
					case 88:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						if (highFreqs4.MergeSpan != highFreqs3.MergeSpan)
						{
							num = (short)131924075;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_614;
					}
					case 89:
					{
						twoPortsConfig.RecallEnforcedFixtDut = twoPortsCharacterization.RecallEnforcedFDut;
						bool flag = true;
						num = (short)1614610444;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 90:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating2.Position1 = gating.Position1;
						bool flag = true;
						num = (short)1282342978;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 91:
					{
						settingsTD.CheckWindowCoeff = tweaks.ManualWindowCoefOn;
						bool flag = true;
						num = (short)1168506910;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 92:
						if (tweaks.MeasuredFixtureZ0IsAutoIteration != general.AutoIterateIfMethodChecked)
						{
							num = (short)1646002193;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_109;
					case 93:
						if (twoPortsCharacterization.IntegrityEnforcement != twoPortsConfig.EnforceIntegrity)
						{
							num = (short)159645705;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_539;
					case 94:
						goto IL_2E0;
					case 95:
					{
						twoPortsConfig.EnforcePassivity = twoPortsCharacterization.PassivityEnforcement;
						bool flag = true;
						num = (short)2002976847;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 96:
						goto IL_4D4;
					case 97:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.N != gating2.N)
						{
							num = (short)411303939;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4BD;
					}
					case 98:
					{
						settingsTD.CheckDutGate = dutfinalGate.FinalDutGating;
						bool flag = true;
						num = (short)1605369962;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 99:
						goto IL_147;
					case 100:
						num = (short)1113260146;
						num2 = (int)((IntPtr)num);
						continue;
					case 101:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						highFreqs3.Begin = highFreqs4.Begin;
						bool flag = true;
						num = (short)502267936;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 102:
						if (twoPortsCharacterization.PassivityEnforcement != twoPortsConfig.EnforcePassivity)
						{
							num = (short)1525219423;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_41A;
					case 103:
					{
						twoPortsConfig.EnforceReciprocity = twoPortsCharacterization.ReciprocityEnforcement;
						bool flag = true;
						num = (short)950927443;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 104:
						return;
					case 105:
						goto IL_3B5;
					case 106:
						goto IL_39E;
					case 107:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						highFreqs3.MergeSpan = highFreqs4.MergeSpan;
						bool flag = true;
						num = (short)388300868;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 108:
						if (settingsTD.GateType != PresetGateType.Differential)
						{
							num = (short)1760624677;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					case 109:
					{
						settingsTD.StopTime = tweaks.ManualStopTimeNs;
						bool flag = true;
						num = (short)396034135;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 110:
					{
						settingsTD.UseAliasFreeStepFreq = tweaks.TDFirstAlias;
						bool flag = true;
						num = (short)1890844737;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 111:
					{
						bool flag;
						if (!flag)
						{
							return;
						}
						num = (short)476487154;
						short num3 = num;
						num = (short)781950450;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2E0;
						default:
							num = (short)284819456;
							if (num == 0)
							{
							}
							num = (short)38404220;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 112:
					{
						InsertionLossFittingHighFreqs highFreqs3;
						OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs4;
						if (highFreqs4.MergePoint != highFreqs3.MergePoint)
						{
							num = (short)1592983575;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_26A;
					}
					case 113:
						goto IL_22C;
					case 114:
						if (settingsTD.GateType != PresetGateType.SingleEnded)
						{
							num = (short)105447470;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_215;
					case 115:
						if (dutfinalGate.FinalDutILFitting != settingsTD.FitThrus)
						{
							num = (short)79495183;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1C2;
					case 116:
						goto IL_184;
					case 117:
					{
						general.CorrectImpedance = tweaks.MeasuredDUTFixtureIMC;
						bool flag = true;
						num = (short)1704853609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 118:
						if (dutfinalGate.FinalDutGatingCoef != settingsTD.GateCoeff)
						{
							num = (short)448528424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_147;
					case 119:
						goto IL_109;
					case 120:
						if (tweaks.ManualStopTimeNs != settingsTD.StopTime)
						{
							num = (short)846266477;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F2;
					case 121:
					{
						general.NumOfIterations = tweaks.MeasuredFixtureZ0IterationNumber;
						bool flag = true;
						num = (short)990248967;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 122:
						if (tweaks.ManualStartTimeNs != settingsTD.StartTime)
						{
							num = (short)1018167367;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F;
					case 123:
					{
						highFreqs.MergeSpan = highFreqs2.MergeSpan;
						bool flag = true;
						num = (short)866058356;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 124:
						AFRUserPreset.Instance.Flush();
						num = (short)2105278568;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_8F:
					num = (short)1449197688;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F2:
					num = (short)2044919855;
					num2 = (int)((IntPtr)num);
					continue;
					IL_109:
					num = (short)596901931;
					num2 = (int)((IntPtr)num);
					continue;
					IL_147:
					num = (short)1901002800;
					num2 = (int)((IntPtr)num);
					continue;
					IL_184:
					num = (short)539099228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C2:
					highFreqs2 = dutfinalGate.ILFitting.HighFreqs;
					highFreqs = settingsTD.ILFitting.HighFreqs;
					num = (short)19267668;
					num2 = (int)((IntPtr)num);
					continue;
					IL_215:
					num = (short)1494810665;
					num2 = (int)((IntPtr)num);
					continue;
					IL_22C:
					num = (short)1477771357;
					num2 = (int)((IntPtr)num);
					continue;
					IL_26A:
					num = (short)500432984;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2E0:
					twoPortsConfig = advancedConfiguration.TwoPortsConfig;
					twoPortsCharacterization = tweaks.TwoPortsCharacterization;
					num = (short)213319737;
					num2 = (int)((IntPtr)num);
					continue;
					IL_39E:
					num = (short)984940662;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3B5:
					num = (short)712900658;
					num2 = (int)((IntPtr)num);
					continue;
					IL_41A:
					num = (short)1277231128;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4BD:
					num = (short)901054485;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4D4:
					num = (short)1267531846;
					num2 = (int)((IntPtr)num);
					continue;
					IL_539:
					num = (short)1975058534;
					num2 = (int)((IntPtr)num);
					continue;
					IL_614:
					num = (short)1106051123;
					num2 = (int)((IntPtr)num);
					continue;
					IL_62B:
					num = (short)1108213765;
					num2 = (int)((IntPtr)num);
					continue;
					IL_690:
					num = (short)64880712;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6A7:
					num = (short)1106837578;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6BE:
					num = (short)1626931214;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6D5:
					num = (short)377356410;
					num2 = (int)((IntPtr)num);
					continue;
					IL_713:
					num = (short)145031279;
					num2 = (int)((IntPtr)num);
					continue;
					IL_751:
					general = advancedConfiguration.General;
					settingsTD = general.SettingsTD;
					num = (short)1178075167;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7A0:
					num = (short)295829616;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7DE:
					num = (short)1800601649;
					num2 = (int)((IntPtr)num);
					continue;
					IL_892:
					num = (short)718471212;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8A9:
					num = (short)751370256;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8E7:
					num = (short)1118371955;
					num2 = (int)((IntPtr)num);
					continue;
					IL_924:
					num = (short)277807139;
					num2 = (int)((IntPtr)num);
					continue;
					IL_962:
					num = (short)1961885769;
					num2 = (int)((IntPtr)num);
					continue;
					IL_99F:
					dutfinalGate = tweaks.DUTFinalGate;
					num = (short)506134553;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B7E:
					num = (short)1550450698;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BBC:
					num = (short)883621921;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C30:
					num = (short)1882914817;
					if (num == 0)
					{
					}
					num = (short)256507962;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CC6:
					num = (short)212598838;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DA9:
					num = (short)1847459937;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E83:
					num = (short)887160893;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x000CBF10 File Offset: 0x000CA110
		public void LoadUserPresetSettings(UserSettings instance)
		{
			short num = (short)2075262976;
			switch (num)
			{
			}
			for (;;)
			{
				UserPresetAdvancedConfiguration advancedConfiguration = AFRUserPreset.Instance.AdvancedConfiguration;
				num = (short)1004863593;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs;
					InsertionLossFittingHighFreqs highFreqs2;
					OnePortCharacterizationInsertionLossFittingLowFreqs lowFreqs;
					InsertionLossFittingLowFreqs lowFreqs2;
					UserSettingsTweaks tweaks;
					TDomainSettings settingsTD;
					OnePortCharacterizationInsertionLossFittingHighFreqs highFreqs3;
					InsertionLossFittingHighFreqs highFreqs4;
					UserPresetGeneralConfig general;
					AdvancedTwoPortsThruCharacterization twoPortsCharacterization;
					UserPresetTwoPortsCharacterization twoPortsConfig;
					AFRDUTGate dutfinalGate;
					UserPresetOnePortCharacterization onePortConfig;
					switch (num2)
					{
					case 0:
					{
						highFreqs.End = highFreqs2.End;
						bool flag = true;
						num = (short)638648390;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						instance.Flush();
						num = (short)475660355;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_3A0;
					case 3:
					{
						num = (short)2057961472;
						lowFreqs.Begin = lowFreqs2.Begin;
						bool flag = true;
						num = (short)372113501;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (tweaks.TDFirstAlias != settingsTD.UseAliasFreeStepFreq)
						{
							num = (short)1355808813;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1146;
					case 5:
						if (highFreqs3.Begin != highFreqs4.Begin)
						{
							num = (short)674889783;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_82C;
					case 6:
						if (tweaks.ManualStartTimeNs != settingsTD.StartTime)
						{
							num = (short)1399717966;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9B8;
					case 7:
						goto IL_1146;
					case 8:
					{
						highFreqs.MergeSpan = highFreqs2.MergeSpan;
						bool flag = true;
						num = (short)493224047;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						tweaks.ModeConversionOn = general.EnableModeConversion;
						bool flag = true;
						num = (short)962658324;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						highFreqs.MergePoint = highFreqs2.MergePoint;
						bool flag = true;
						num = (short)338427991;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						twoPortsCharacterization.Apply2ndGatingS22 = twoPortsConfig.Apply2ndGatingS22;
						bool flag = true;
						num = (short)1208680562;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Position1 != gating2.Position1)
						{
							num = (short)1024458836;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101D;
					}
					case 13:
					{
						tweaks.IsFineTuningEnabled = general.EnableFineTuning;
						bool flag = true;
						num = (short)1031536722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						if (highFreqs.MergeSpan != highFreqs2.MergeSpan)
						{
							num = (short)383385608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DF;
					case 15:
						goto IL_101D;
					case 16:
					{
						lowFreqs.End = lowFreqs2.End;
						bool flag = true;
						num = (short)2041053186;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 17:
						goto IL_9B8;
					case 18:
						goto IL_E85;
					case 19:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Position2 != gating2.Position2)
						{
							num = (short)1964834869;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_118;
					}
					case 20:
						goto IL_F64;
					case 21:
						if (lowFreqs.MergePoint != lowFreqs2.MergePoint)
						{
							num = (short)364183591;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_18C;
					case 22:
					{
						lowFreqs.MergeSpan = lowFreqs2.MergeSpan;
						bool flag = true;
						num = (short)2026111005;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
						goto IL_693;
					case 24:
						if (tweaks.ModeConversionOn != general.EnableModeConversion)
						{
							num = (short)1183973385;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F64;
					case 25:
						goto IL_9F5;
					case 26:
						if (dutfinalGate.FinalDutILFitting != settingsTD.FitThrus)
						{
							num = (short)774373404;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CDD;
					case 27:
						goto IL_AC;
					case 28:
					{
						dutfinalGate.FinalDutILFitting = settingsTD.FitThrus;
						bool flag = true;
						num = (short)1255604272;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						goto IL_AD2;
					case 30:
						if (highFreqs3.End != highFreqs4.End)
						{
							num = (short)338362475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E48;
					case 31:
					{
						twoPortsCharacterization.PassivityEnforcement = twoPortsConfig.EnforcePassivity;
						bool flag = true;
						num = (short)1159856164;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						if (tweaks.ManualStartStopTimeOn != settingsTD.EnableManualStartStop)
						{
							num = (short)1093074990;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E85;
					case 33:
						goto IL_E48;
					case 34:
						goto IL_62F;
					case 35:
					{
						tweaks.ManualWindowCoefOn = settingsTD.CheckWindowCoeff;
						bool flag = true;
						num = (short)773652539;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
						goto IL_405;
					case 37:
						goto IL_BAA;
					case 38:
						goto IL_2A2;
					case 39:
					{
						lowFreqs.MergePoint = lowFreqs2.MergePoint;
						bool flag = true;
						num = (short)633864314;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 40:
						if (dutfinalGate.FinalDutGatingDomainIndex != (int)settingsTD.GateType)
						{
							num = (short)1867251793;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_6D0;
					case 41:
						goto IL_59D;
					case 42:
						if (tweaks.ManualWindowCoefOn != settingsTD.CheckWindowCoeff)
						{
							num = (short)1564278819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B46;
					case 43:
					{
						tweaks.MeasuredFixtureZ0IsAutoIteration = general.AutoIterateIfMethodChecked;
						bool flag = true;
						num = (short)135856255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 44:
						goto IL_7D7;
					case 45:
					{
						tweaks.TDFirstAlias = settingsTD.UseAliasFreeStepFreq;
						bool flag = true;
						num = (short)1330970631;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
					{
						tweaks.ManualStartStopTimeOn = settingsTD.EnableManualStartStop;
						bool flag = true;
						num = (short)226623506;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
					{
						tweaks.MeasuredFixtureZ0IterationTolerance = general.Tolerance;
						bool flag = true;
						num = (short)984219682;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 48:
						goto IL_CDD;
					case 49:
						if (twoPortsCharacterization.ReciprocityEnforcement != twoPortsConfig.EnforceReciprocity)
						{
							num = (short)1078263894;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1A3;
					case 50:
					{
						tweaks.ManualWindowCoefIndex = (int)settingsTD.WindowCoeffType;
						bool flag = true;
						num = (short)1909784644;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 51:
						if (twoPortsCharacterization.GateAlgorithm != (GatingAlgorithm)twoPortsConfig.GatingAlgorithm)
						{
							num = (short)297402447;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_B08;
					case 52:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating.N = gating2.N;
						bool flag = true;
						num = (short)1846673483;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 53:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating.Position2 = gating2.Position2;
						bool flag = true;
						num = (short)320012413;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 54:
						if (tweaks.OnePortCharacterization.SpikeTolerantParameter != onePortConfig.SpikeToleranceParameter)
						{
							num = (short)269090880;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_500;
					case 55:
					{
						highFreqs3.Begin = highFreqs4.Begin;
						bool flag = true;
						num = (short)791347280;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
						goto IL_A94;
					case 57:
						if (tweaks.IsEnhancedImpedanceIterationEnabled != general.EnableEnhancedImpedanceIteration)
						{
							num = (short)1481506908;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BAA;
					case 58:
					{
						highFreqs.Begin = highFreqs2.Begin;
						bool flag = true;
						num = (short)974520417;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 59:
						goto IL_B46;
					case 60:
					{
						dutfinalGate.FinalDutGating = settingsTD.CheckDutGate;
						bool flag = true;
						num = (short)1300103195;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 61:
						goto IL_B08;
					case 62:
						if (lowFreqs.MergeSpan != lowFreqs2.MergeSpan)
						{
							num = (short)1089929238;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AD2;
					case 63:
						if (tweaks.AutoIterateIfRefZ0Set != general.AutoIterateIfZ0Set)
						{
							num = (short)54788208;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A94;
					case 64:
					{
						tweaks.OnePortCharacterization.SpikeTolerantParameter = onePortConfig.SpikeToleranceParameter;
						bool flag = true;
						num = (short)692453477;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 65:
					{
						num = (short)1795227649;
						if (num == 0)
						{
						}
						dutfinalGate.FinalDutGatingCoef = settingsTD.GateCoeff;
						bool flag = true;
						num = (short)2024341577;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 66:
						if (tweaks.MeasuredDUTFixtureIMC != general.CorrectImpedance)
						{
							num = (short)206504010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_9F5;
					case 67:
						return;
					case 68:
						goto IL_31C;
					case 69:
					{
						num = (short)311671766;
						short num3 = num;
						num = (short)1461959638;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_9B8;
						default:
						{
							num = (short)1076625408;
							if (num == 0)
							{
							}
							OnePortCharacterizationGating gating;
							OnePortGatingSettings gating2;
							if (gating.N != gating2.N)
							{
								num = (short)490471476;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_8BB;
						}
						}
						break;
					}
					case 70:
						goto IL_362;
					case 71:
						if (tweaks.IsFineTuningEnabled != general.EnableFineTuning)
						{
							num = (short)844365837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7EE;
					case 72:
					{
						OnePortGatingSettings gating2;
						int mode = (int)gating2.Mode;
						OnePortCharacterizationGating gating;
						gating.Mode = (OnePortAfrGatingPositionMode)mode;
						bool flag = true;
						num = (short)2005663788;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 73:
						goto IL_101;
					case 74:
					{
						tweaks.MeasuredDUTFixtureIMC = general.CorrectImpedance;
						bool flag = true;
						num = (short)95813657;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 75:
						goto IL_8BB;
					case 76:
					{
						highFreqs3.MergePoint = highFreqs4.MergePoint;
						bool flag = true;
						num = (short)643498007;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 77:
						return;
					case 78:
					{
						tweaks.ManualStartTimeNs = settingsTD.StartTime;
						bool flag = true;
						num = (short)1682505745;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 79:
					{
						int gatingAlgorithm = (int)twoPortsConfig.GatingAlgorithm;
						twoPortsCharacterization.GateAlgorithm = (GatingAlgorithm)gatingAlgorithm;
						bool flag = true;
						num = (short)985530429;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 80:
						goto IL_82C;
					case 81:
					{
						dutfinalGate.FinalDutGatingDomainIndex = (int)settingsTD.GateType;
						bool flag = true;
						num = (short)1345454171;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 82:
						goto IL_7EE;
					case 83:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						if (gating.Mode != (OnePortAfrGatingPositionMode)gating2.Mode)
						{
							num = (short)1218510920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7D7;
					}
					case 84:
					{
						OnePortCharacterizationGating gating;
						OnePortGatingSettings gating2;
						gating.Position1 = gating2.Position1;
						bool flag = true;
						num = (short)1195048975;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 85:
					{
						twoPortsCharacterization.IntegrityEnforcement = twoPortsConfig.EnforceIntegrity;
						bool flag = true;
						num = (short)1396965496;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 86:
					{
						twoPortsCharacterization.ReciprocityEnforcement = twoPortsConfig.EnforceReciprocity;
						bool flag = true;
						num = (short)825098361;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 87:
						goto IL_5DB;
					case 88:
						goto IL_54E;
					case 89:
						if (twoPortsCharacterization.Apply2ndGatingS22 != twoPortsConfig.Apply2ndGatingS22)
						{
							num = (short)750583819;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_265;
					case 90:
						if (highFreqs.Begin != highFreqs2.Begin)
						{
							num = (short)941621306;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5F2;
					case 91:
						goto IL_6D0;
					case 92:
					{
						tweaks.IsEnhancedImpedanceIterationEnabled = general.EnableEnhancedImpedanceIteration;
						bool flag = true;
						num = (short)2083192869;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 93:
						goto IL_4E9;
					case 94:
						if (highFreqs3.MergePoint != highFreqs4.MergePoint)
						{
							num = (short)201523276;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_693;
					case 95:
					{
						tweaks.MeasuredFixtureZ0IterationNumber = general.NumOfIterations;
						bool flag = true;
						num = (short)1295450150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 96:
						if (tweaks.MeasuredFixtureZ0IterationTolerance != general.Tolerance)
						{
							num = (short)1993867311;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62F;
					case 97:
						goto IL_5F2;
					case 98:
						if (highFreqs.MergePoint != highFreqs2.MergePoint)
						{
							num = (short)796917770;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_5DB;
					case 99:
						if (highFreqs3.MergeSpan != highFreqs4.MergeSpan)
						{
							num = (short)1313669249;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_59D;
					case 100:
						if (twoPortsCharacterization.RecallEnforcedFDut != twoPortsConfig.RecallEnforcedFixtDut)
						{
							num = (short)13041782;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_54E;
					case 101:
						goto IL_500;
					case 102:
						if (lowFreqs.Begin != lowFreqs2.Begin)
						{
							num = (short)1835139075;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4E9;
					case 103:
						if (twoPortsCharacterization.IntegrityEnforcement != twoPortsConfig.EnforceIntegrity)
						{
							num = (short)412090453;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1BA;
					case 104:
					{
						tweaks.ManualStopTimeNs = settingsTD.StopTime;
						bool flag = true;
						num = (short)1394409595;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 105:
					{
						if (advancedConfiguration == null)
						{
							num = (short)1035534413;
							num2 = (int)((IntPtr)num);
							continue;
						}
						tweaks = instance.Tweaks;
						bool flag = false;
						onePortConfig = advancedConfiguration.OnePortConfig;
						OnePortCharacterizationGating gating = tweaks.OnePortCharacterization.Gating;
						OnePortGatingSettings gating2 = onePortConfig.Gating;
						num = (short)160825427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 106:
						if (twoPortsCharacterization.PassivityEnforcement != twoPortsConfig.EnforcePassivity)
						{
							num = (short)1553006623;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_405;
					case 107:
					{
						highFreqs3.End = highFreqs4.End;
						bool flag = true;
						num = (short)1644888097;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 108:
						if (lowFreqs.End != lowFreqs2.End)
						{
							num = (short)129892368;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A0;
					case 109:
						if (highFreqs.End != highFreqs2.End)
						{
							num = (short)955973632;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_362;
					case 110:
						if (tweaks.ManualWindowCoefIndex != (int)settingsTD.WindowCoeffType)
						{
							num = (short)1057292338;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_31C;
					case 111:
						goto IL_2DF;
					case 112:
					{
						tweaks.AutoIterateIfRefZ0Set = general.AutoIterateIfZ0Set;
						bool flag = true;
						num = (short)391249976;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 113:
						if (tweaks.MeasuredFixtureZ0IterationNumber != general.NumOfIterations)
						{
							num = (short)440270943;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2A2;
					case 114:
						goto IL_265;
					case 115:
					{
						bool flag;
						if (flag)
						{
							num = (short)790102017;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 116:
						goto IL_175;
					case 117:
					{
						dutfinalGate.FinalDutGatingOnlyRL = settingsTD.ReflectOnly;
						bool flag = true;
						num = (short)754712692;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 118:
					{
						twoPortsCharacterization.RecallEnforcedFDut = twoPortsConfig.RecallEnforcedFixtDut;
						bool flag = true;
						num = (short)1923743832;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 119:
						if (tweaks.MeasuredFixtureZ0IsAutoIteration != general.AutoIterateIfMethodChecked)
						{
							num = (short)1702821931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C3;
					case 120:
						goto IL_1BA;
					case 121:
						goto IL_1A3;
					case 122:
						goto IL_18C;
					case 123:
						goto IL_47;
					case 124:
						if (dutfinalGate.FinalDutGatingOnlyRL != settingsTD.ReflectOnly)
						{
							num = (short)260964469;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_175;
					case 125:
						goto IL_118;
					case 126:
						if (dutfinalGate.FinalDutGatingCoef != settingsTD.GateCoeff)
						{
							num = (short)1586102337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_101;
					case 127:
						goto IL_C3;
					case 128:
						if (dutfinalGate.FinalDutGating != settingsTD.CheckDutGate)
						{
							num = (short)1020723260;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AC;
					case 129:
					{
						highFreqs3.MergeSpan = highFreqs4.MergeSpan;
						bool flag = true;
						num = (short)522977321;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 130:
						if (tweaks.ManualStopTimeNs != settingsTD.StopTime)
						{
							num = (short)1578238056;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_47;
					}
					break;
					IL_47:
					num = (short)134217770;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AC:
					num = (short)1667563646;
					num2 = (int)((IntPtr)num);
					continue;
					IL_C3:
					num = (short)350879807;
					num2 = (int)((IntPtr)num);
					continue;
					IL_101:
					num = (short)817627176;
					num2 = (int)((IntPtr)num);
					continue;
					IL_118:
					lowFreqs = tweaks.OnePortCharacterization.ILFitting.LowFreqs;
					lowFreqs2 = onePortConfig.ILFitting.LowFreqs;
					num = (short)591593574;
					num2 = (int)((IntPtr)num);
					continue;
					IL_175:
					num = (short)1060831258;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18C:
					num = (short)1774780478;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A3:
					num = (short)647430244;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1BA:
					num = (short)1303707754;
					num2 = (int)((IntPtr)num);
					continue;
					IL_265:
					num = (short)281411687;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2A2:
					num = (short)1172635714;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DF:
					num = (short)1180762166;
					num2 = (int)((IntPtr)num);
					continue;
					IL_31C:
					dutfinalGate = tweaks.DUTFinalGate;
					num = (short)1516699776;
					num2 = (int)((IntPtr)num);
					continue;
					IL_362:
					num = (short)11337826;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A0:
					num = (short)1234567189;
					num2 = (int)((IntPtr)num);
					continue;
					IL_405:
					num = (short)469958705;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4E9:
					num = (short)1871380588;
					num2 = (int)((IntPtr)num);
					continue;
					IL_500:
					twoPortsConfig = advancedConfiguration.TwoPortsConfig;
					twoPortsCharacterization = tweaks.TwoPortsCharacterization;
					num = (short)699924531;
					num2 = (int)((IntPtr)num);
					continue;
					IL_54E:
					general = advancedConfiguration.General;
					settingsTD = general.SettingsTD;
					num = (short)1561067524;
					num2 = (int)((IntPtr)num);
					continue;
					IL_59D:
					num = (short)1559429239;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5DB:
					num = (short)1514668046;
					num2 = (int)((IntPtr)num);
					continue;
					IL_5F2:
					num = (short)1979383917;
					num2 = (int)((IntPtr)num);
					continue;
					IL_62F:
					num = (short)1101529201;
					num2 = (int)((IntPtr)num);
					continue;
					IL_693:
					num = (short)1969029219;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6D0:
					num = (short)870973564;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7D7:
					num = (short)499580997;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7EE:
					num = (short)1530200121;
					num2 = (int)((IntPtr)num);
					continue;
					IL_82C:
					num = (short)924909598;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8BB:
					num = (short)246153228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9B8:
					num = (short)525992066;
					num2 = (int)((IntPtr)num);
					continue;
					IL_9F5:
					num = (short)1731199000;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A94:
					num = (short)1362362464;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AD2:
					highFreqs = tweaks.OnePortCharacterization.ILFitting.HighFreqs;
					highFreqs2 = onePortConfig.ILFitting.HighFreqs;
					num = (short)1166475354;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B08:
					num = (short)406782041;
					num2 = (int)((IntPtr)num);
					continue;
					IL_B46:
					num = (short)141951086;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BAA:
					num = (short)1961558131;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CDD:
					highFreqs3 = dutfinalGate.ILFitting.HighFreqs;
					highFreqs4 = settingsTD.ILFitting.HighFreqs;
					num = (short)1312096261;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E48:
					num = (short)2077622366;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E85:
					num = (short)462946310;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F64:
					num = (short)1587544135;
					num2 = (int)((IntPtr)num);
					continue;
					IL_101D:
					num = (short)334561299;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1146:
					num = (short)1157759008;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x0400049B RID: 1179
		private readonly XElement xelement_0;
	}
}
