using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000C2 RID: 194
	[ComVisible(false)]
	public class AdvancedTwoPortsThruCharacterization
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x000CFDE0 File Offset: 0x000CDFE0
		public AdvancedTwoPortsThruCharacterization(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("gatingAlgorithm") == null)
			{
				this.xelement_0.Add(new XAttribute("gatingAlgorithm", GatingAlgorithm.const_1));
			}
			if (this.xelement_0.Attribute("apply2ndGatingS22") == null)
			{
				this.xelement_0.Add(new XAttribute("apply2ndGatingS22", false));
			}
			if (this.xelement_0.Attribute("integrityEnforcement") == null)
			{
				this.xelement_0.Add(new XAttribute("integrityEnforcement", false));
			}
			if (this.xelement_0.Attribute("passivityEnforcement") == null)
			{
				this.xelement_0.Add(new XAttribute("passivityEnforcement", true));
			}
			if (this.xelement_0.Attribute("reciprocityEnforcement") == null)
			{
				this.xelement_0.Add(new XAttribute("reciprocityEnforcement", true));
			}
			if (this.xelement_0.Attribute("reciprocityTolerance") == null)
			{
				this.xelement_0.Add(new XAttribute("reciprocityTolerance", 0.01f));
			}
			if (this.xelement_0.Attribute("recallEnforcedFDut") == null)
			{
				this.xelement_0.Add(new XAttribute("recallEnforcedFDut", true));
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x000CFF80 File Offset: 0x000CE180
		public void Reset()
		{
			short num = (short)369164299;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					float num3 = 0.01f;
					this.xelement_0.Attribute("reciprocityTolerance").Value = num3.ToString();
					num = (short)1080950801;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 1:
					this.xelement_0.Attribute("integrityEnforcement").Value = false.ToString();
					num = (short)887160851;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
				{
					num = (short)592196990;
					short num4 = num;
					num = (short)598816126;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_249;
					default:
						num = (short)139132928;
						if (num == 0)
						{
						}
						if (this.xelement_0.Attribute("passivityEnforcement") != null)
						{
							num = (short)2088108039;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1FA;
					}
					break;
				}
				case 3:
					this.xelement_0.Attribute("gatingAlgorithm").Value = GatingAlgorithm.const_1.ToString();
					num = (short)763756560;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (this.xelement_0.Attribute("recallEnforcedFDut") != null)
					{
						num = (short)1755840525;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 5:
					goto IL_249;
				case 6:
					goto IL_1E4;
				case 7:
					this.xelement_0.Attribute("passivityEnforcement").Value = true.ToString();
					num = (short)353828872;
					num2 = (int)((IntPtr)num);
					continue;
				case 8:
					goto IL_1FA;
				case 9:
					if (this.xelement_0.Attribute("reciprocityEnforcement") != null)
					{
						num = (short)1167261701;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1E4;
				case 10:
					if (this.xelement_0.Attribute("reciprocityTolerance") != null)
					{
						num = (short)1805516800;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_53;
				case 11:
					goto IL_157;
				case 12:
					if (this.xelement_0.Attribute("apply2ndGatingS22") != null)
					{
						num = (short)1408499726;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3D;
				case 13:
					this.xelement_0.Attribute("recallEnforcedFDut").Value = true.ToString();
					num = (short)1308098580;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					this.xelement_0.Attribute("apply2ndGatingS22").Value = false.ToString();
					num = (short)17170450;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					if (this.xelement_0.Attribute("integrityEnforcement") != null)
					{
						num = (short)1735131137;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 16:
					goto IL_69;
				case 17:
					goto IL_53;
				case 18:
					goto IL_3D;
				case 19:
					num = (short)509935617;
					if (num == 0)
					{
					}
					break;
				case 20:
					return;
				default:
					goto IL_157;
				}
				num = (short)2049900546;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3D:
				num = (short)1671692303;
				num2 = (int)((IntPtr)num);
				continue;
				IL_53:
				num = (short)869400580;
				num2 = (int)((IntPtr)num);
				continue;
				IL_69:
				num = (short)40828928;
				num = (short)1611005964;
				num2 = (int)((IntPtr)num);
				continue;
				IL_157:
				if (this.xelement_0.Attribute("gatingAlgorithm") != null)
				{
					num = (short)22151171;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_69;
				IL_1E4:
				num = (short)2033451018;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1FA:
				num = (short)1559232521;
				num2 = (int)((IntPtr)num);
				continue;
				IL_249:
				this.xelement_0.Attribute("reciprocityEnforcement").Value = true.ToString();
				num = (short)229376006;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000D03BC File Offset: 0x000CE5BC
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x000D046C File Offset: 0x000CE66C
		public GatingAlgorithm GateAlgorithm
		{
			get
			{
				short num;
				GatingAlgorithm result;
				try
				{
					num = (short)892002441;
					short num2 = num;
					num = (short)1394860169;
					switch (num2 == num)
					{
					default:
						num = (short)1695219712;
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
				num = (short)1943404544;
				num = (short)1985544193;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)746587162;
				short num2 = num;
				num = (short)557122586;
				switch (num2 == num)
				{
				default:
					num = (short)804782080;
					if (num == 0)
					{
					}
					num = (short)771883008;
					num = (short)782565377;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("gatingAlgorithm").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x000D04FC File Offset: 0x000CE6FC
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x000D05A0 File Offset: 0x000CE7A0
		public bool Apply2ndGatingS22
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2127409863;
					short num2 = num;
					num = (short)2144383687;
					switch (num2 == num)
					{
					default:
						num = (short)1790640129;
						if (num == 0)
						{
						}
						num = (short)170917888;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("apply2ndGatingS22").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1367277568;
				return result;
			}
			set
			{
				short num = (short)1566385787;
				short num2 = num;
				num = (short)898246267;
				switch (num2 == num)
				{
				default:
					num = (short)832765953;
					if (num == 0)
					{
					}
					num = (short)1863385088;
					num = (short)959643648;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("apply2ndGatingS22").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x000D062C File Offset: 0x000CE82C
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x000D06D0 File Offset: 0x000CE8D0
		public bool IntegrityEnforcement
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)2007935555;
					short num2 = num;
					num = (short)1702472259;
					switch (num2 == num)
					{
					default:
						num = (short)929300481;
						if (num == 0)
						{
						}
						num = (short)1742471168;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("integrityEnforcement").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)2138243072;
				return result;
			}
			set
			{
				short num = (short)803831929;
				short num2 = num;
				num = (short)156205177;
				switch (num2 == num)
				{
				default:
					num = (short)701628417;
					if (num == 0)
					{
					}
					num = (short)2031222784;
					num = (short)116850688;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("integrityEnforcement").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x000D075C File Offset: 0x000CE95C
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x000D0800 File Offset: 0x000CEA00
		public bool PassivityEnforcement
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1832451706;
					short num2 = num;
					num = (short)520683130;
					switch (num2 == num)
					{
					default:
						num = (short)1821245441;
						if (num == 0)
						{
						}
						num = (short)1717043200;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("passivityEnforcement").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)329187328;
				return result;
			}
			set
			{
				short num = (short)217200539;
				short num2 = num;
				num = (short)109852571;
				switch (num2 == num)
				{
				default:
					num = (short)1339359232;
					num = (short)683737088;
					if (num == 0)
					{
					}
					num = (short)180551681;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("passivityEnforcement").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000D088C File Offset: 0x000CEA8C
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x000D0930 File Offset: 0x000CEB30
		public bool ReciprocityEnforcement
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1391879545;
					short num2 = num;
					num = (short)85681529;
					switch (num2 == num)
					{
					default:
						num = (short)1541603329;
						if (num == 0)
						{
						}
						num = (short)1695940608;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("reciprocityEnforcement").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)831193088;
				return result;
			}
			set
			{
				short num = (short)231019478;
				short num2 = num;
				num = (short)6165462;
				switch (num2 == num)
				{
				default:
					num = (short)222691328;
					num = (short)1708064769;
					if (num == 0)
					{
					}
					num = (short)1073020928;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("reciprocityEnforcement").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000D09BC File Offset: 0x000CEBBC
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000D0A64 File Offset: 0x000CEC64
		public float ReciprocityTolerance
		{
			get
			{
				short num;
				float result;
				try
				{
					num = (short)334379183;
					short num2 = num;
					num = (short)1338783919;
					switch (num2 == num)
					{
					default:
						num = (short)1370161152;
						if (num == 0)
						{
						}
						result = float.Parse(this.xelement_0.Attribute("reciprocityTolerance").Value);
						break;
					}
				}
				catch
				{
					result = 0.01f;
				}
				num = (short)246611968;
				num = (short)763101185;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)432770273;
				short num2 = num;
				num = (short)1673432289;
				switch (num2 == num)
				{
				default:
					num = (short)1950351360;
					num = (short)1741619200;
					if (num == 0)
					{
					}
					num = (short)316342273;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("reciprocityTolerance").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000D0AF0 File Offset: 0x000CECF0
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000D0B94 File Offset: 0x000CED94
		public bool RecallEnforcedFDut
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)413022801;
					short num2 = num;
					num = (short)161888849;
					switch (num2 == num)
					{
					default:
						num = (short)1343029248;
						if (num == 0)
						{
						}
						result = bool.Parse(this.xelement_0.Attribute("recallEnforcedFDut").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1188560896;
				num = (short)51511297;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)805308158;
				short num2 = num;
				num = (short)221447934;
				switch (num2 == num)
				{
				default:
					num = (short)1699872768;
					num = (short)1057554432;
					if (num == 0)
					{
					}
					num = (short)881131521;
					if (num == 0)
					{
					}
					this.xelement_0.Attribute("recallEnforcedFDut").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x040004A7 RID: 1191
		private readonly XElement xelement_0;
	}
}
