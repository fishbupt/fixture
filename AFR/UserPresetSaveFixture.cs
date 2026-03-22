using System;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x02000043 RID: 67
	public class UserPresetSaveFixture
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x000571F4 File Offset: 0x000553F4
		public UserPresetSaveFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("FixtureFileFolder") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFileFolder", string.Empty));
			}
			if (this.xelement_0.Element("FixtureFileBaseName") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFileBaseName", string.Empty));
			}
			if (this.xelement_0.Element("SaveFileType") == null)
			{
				this.xelement_0.Add(new XElement("SaveFileType", PresetDataFileTypes.TouchStone));
			}
			if (this.xelement_0.Element("Make4pFrom2pData") == null)
			{
				this.xelement_0.Add(new XElement("Make4pFrom2pData", false));
			}
			if (this.xelement_0.Element("SaveFilePortsOrient") == null)
			{
				this.xelement_0.Add(new XElement("SaveFilePortsOrient", false));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00057320 File Offset: 0x00055520
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x000573A4 File Offset: 0x000555A4
		public string FixtureFileFolder
		{
			get
			{
				short num = (short)1401618385;
				short num2 = num;
				num = (short)1718812625;
				switch (num2 == num)
				{
				default:
					num = (short)768147457;
					if (num == 0)
					{
					}
					num = (short)884604928;
					if (num == 0)
					{
					}
					num = (short)1519648768;
					return this.xelement_0.Element("FixtureFileFolder").Value;
				}
			}
			set
			{
				short num = (short)1535438473;
				short num2 = num;
				num = (short)1766190729;
				switch (num2 == num)
				{
				default:
					num = (short)1974992897;
					if (num == 0)
					{
					}
					num = (short)48955392;
					if (num == 0)
					{
					}
					num = (short)344588288;
					this.xelement_0.Element("FixtureFileFolder").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00057428 File Offset: 0x00055628
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x000574AC File Offset: 0x000556AC
		public string FixtureFileBaseName
		{
			get
			{
				short num = (short)1243381969;
				short num2 = num;
				num = (short)281706705;
				switch (num2 == num)
				{
				default:
					num = (short)1699545089;
					if (num == 0)
					{
					}
					num = (short)1135804416;
					if (num == 0)
					{
					}
					num = (short)29229056;
					return this.xelement_0.Element("FixtureFileBaseName").Value;
				}
			}
			set
			{
				short num = (short)154329521;
				short num2 = num;
				num = (short)1070129585;
				switch (num2 == num)
				{
				default:
					num = (short)1062600705;
					if (num == 0)
					{
					}
					num = (short)185204736;
					if (num == 0)
					{
					}
					num = (short)228130816;
					this.xelement_0.Element("FixtureFileBaseName").Value = value;
					return;
				}
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00057530 File Offset: 0x00055730
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x000575E4 File Offset: 0x000557E4
		public PresetDataFileTypes SaveFileType
		{
			get
			{
				short num;
				PresetDataFileTypes result;
				try
				{
					num = (short)2093647407;
					short num2 = num;
					num = (short)615220783;
					switch (num2 == num)
					{
					default:
						num = (short)1151336448;
						if (num == 0)
						{
						}
						num = (short)1246822401;
						if (num == 0)
						{
						}
						result = (PresetDataFileTypes)Enum.Parse(typeof(PresetDataFileTypes), this.xelement_0.Element("SaveFileType").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetDataFileTypes.TouchStone;
				}
				num = (short)1431896064;
				return result;
			}
			set
			{
				short num = (short)917225044;
				short num2 = num;
				num = (short)390512212;
				switch (num2 == num)
				{
				default:
					num = (short)895811584;
					if (num == 0)
					{
					}
					num = (short)1856897025;
					if (num == 0)
					{
					}
					num = (short)89849856;
					this.xelement_0.Element("SaveFileType").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00057674 File Offset: 0x00055874
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00057718 File Offset: 0x00055918
		public bool Make4pFrom2pData
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1028175959;
					short num2 = num;
					num = (short)1908127831;
					switch (num2 == num)
					{
					default:
						num = (short)827916288;
						if (num == 0)
						{
						}
						num = (short)739966977;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("Make4pFrom2pData").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)183369728;
				return result;
			}
			set
			{
				short num = (short)877181472;
				short num2 = num;
				num = (short)1210563104;
				switch (num2 == num)
				{
				default:
					num = (short)2133196801;
					if (num == 0)
					{
					}
					num = (short)398262272;
					if (num == 0)
					{
					}
					num = (short)1663303680;
					this.xelement_0.Element("Make4pFrom2pData").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x000577A4 File Offset: 0x000559A4
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00057858 File Offset: 0x00055A58
		public PresetFixturePortOrientation SaveFilePortsOrient
		{
			get
			{
				short num;
				PresetFixturePortOrientation result;
				try
				{
					num = (short)630784001;
					if (num == 0)
					{
					}
					num = (short)579417486;
					short num2 = num;
					num = (short)773338510;
					switch (num2 == num)
					{
					default:
						num = (short)1703149568;
						if (num == 0)
						{
						}
						result = (PresetFixturePortOrientation)Enum.Parse(typeof(PresetFixturePortOrientation), this.xelement_0.Element("SaveFilePortsOrient").Value, true);
						break;
					}
				}
				catch
				{
					result = PresetFixturePortOrientation.PLTS;
				}
				num = (short)1720975360;
				return result;
			}
			set
			{
				short num = (short)1846239814;
				short num2 = num;
				num = (short)51274310;
				switch (num2 == num)
				{
				default:
					num = (short)1158086657;
					if (num == 0)
					{
					}
					num = (short)416415744;
					if (num == 0)
					{
					}
					num = (short)1150222336;
					this.xelement_0.Element("SaveFilePortsOrient").Value = value.ToString();
					return;
				}
			}
		}

		// Token: 0x04000195 RID: 405
		private readonly XElement xelement_0;
	}
}
