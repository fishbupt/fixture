using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using AFR.Data;

namespace AFR
{
	// Token: 0x020000B7 RID: 183
	[ComVisible(false)]
	public class UserSettingsSaveFixture
	{
		// Token: 0x06000C6B RID: 3179 RVA: 0x000C7C94 File Offset: 0x000C5E94
		public UserSettingsSaveFixture(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("FixtureFileType") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFileType", DataFileTypes.TouchStone.ToString()));
			}
			if (this.xelement_0.Element("FixtureFilePortOrientation") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFilePortOrientation", FixtureFilePortOrientationOption.PNA.ToString()));
			}
			if (this.xelement_0.Element("FixtureFileFrequencyUnit") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFileFrequencyUnit", SParameterFrequencyUnit.MHz.ToString()));
			}
			if (this.xelement_0.Element("FixtureFilesFolder") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFilesFolder", string.Empty));
			}
			if (this.xelement_0.Element("FixtureFilesBaseName") == null)
			{
				this.xelement_0.Add(new XElement("FixtureFilesBaseName", string.Empty));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x000C7DDC File Offset: 0x000C5FDC
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x000C7E90 File Offset: 0x000C6090
		public DataFileTypes FixtureFileType
		{
			get
			{
				short num;
				DataFileTypes result;
				try
				{
					num = (short)184022301;
					short num2 = num;
					num = (short)2126705949;
					switch (num2 == num)
					{
					default:
						num = (short)1108934657;
						if (num == 0)
						{
						}
						num = (short)524484608;
						if (num == 0)
						{
						}
						result = (DataFileTypes)Enum.Parse(typeof(DataFileTypes), this.xelement_0.Element("FixtureFileType").Value, true);
						break;
					}
				}
				catch
				{
					result = DataFileTypes.TouchStone;
				}
				num = (short)860291072;
				return result;
			}
			set
			{
				short num = (short)1631460529;
				short num2 = num;
				num = (short)1479482545;
				switch (num2 == num)
				{
				default:
					num = (short)538836992;
					break;
				case true:
					break;
				}
				num = (short)434110465;
				if (num == 0)
				{
				}
				num = (short)947650560;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixtureFileType").Value = value.ToString();
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x000C7F20 File Offset: 0x000C6120
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x000C7FD4 File Offset: 0x000C61D4
		public FixtureFilePortOrientationOption FixtureFilePortOrientation
		{
			get
			{
				short num;
				FixtureFilePortOrientationOption result;
				try
				{
					num = (short)758403631;
					short num2 = num;
					num = (short)1551716911;
					switch (num2 == num)
					{
					default:
						num = (short)1685716992;
						if (num == 0)
						{
						}
						num = (short)660537345;
						if (num == 0)
						{
						}
						result = (FixtureFilePortOrientationOption)Enum.Parse(typeof(FixtureFilePortOrientationOption), this.xelement_0.Element("FixtureFilePortOrientation").Value, true);
						break;
					}
				}
				catch
				{
					result = FixtureFilePortOrientationOption.PNA;
				}
				num = (short)1823145984;
				return result;
			}
			set
			{
				short num = (short)1734780675;
				short num2 = num;
				num = (short)1257219843;
				switch (num2 == num)
				{
				default:
					num = (short)1665662976;
					break;
				case true:
					break;
				}
				num = (short)141164545;
				if (num == 0)
				{
				}
				num = (short)284950528;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixtureFilePortOrientation").Value = value.ToString();
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x000C8064 File Offset: 0x000C6264
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x000C8118 File Offset: 0x000C6318
		public SParameterFrequencyUnit FixtureFileFrequencyUnit
		{
			get
			{
				short num;
				SParameterFrequencyUnit result;
				try
				{
					num = (short)1532086243;
					short num2 = num;
					num = (short)161597411;
					switch (num2 == num)
					{
					default:
						num = (short)304349185;
						if (num == 0)
						{
						}
						num = (short)1131347968;
						if (num == 0)
						{
						}
						result = (SParameterFrequencyUnit)Enum.Parse(typeof(SParameterFrequencyUnit), this.xelement_0.Element("FixtureFileFrequencyUnit").Value, true);
						break;
					}
				}
				catch
				{
					result = SParameterFrequencyUnit.MHz;
				}
				num = (short)1810432000;
				return result;
			}
			set
			{
				short num = (short)450207499;
				short num2 = num;
				num = (short)1025482507;
				switch (num2 == num)
				{
				default:
					num = (short)1636892672;
					break;
				case true:
					break;
				}
				num = (short)1551040512;
				if (num == 0)
				{
				}
				num = (short)1081802753;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixtureFileFrequencyUnit").Value = value.ToString();
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x000C81A8 File Offset: 0x000C63A8
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x000C82B4 File Offset: 0x000C64B4
		public string FixtureFilesFolder
		{
			get
			{
				short num;
				for (;;)
				{
					num = (short)1036910592;
					string value = this.xelement_0.Element("FixtureFilesFolder").Value;
					num = (short)1878917122;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1664090115;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)1501712113;
							short num3 = num;
							num = (short)747982577;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_3;
						}
						case 2:
							num = (short)1591214081;
							if (num == 0)
							{
							}
							if (!string.IsNullOrWhiteSpace(value))
							{
								num = (short)257949696;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F5;
						case 3:
							if (!Directory.Exists(value))
							{
								num = (short)794951681;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return value;
						}
						break;
					}
				}
				Block_3:
				num = (short)1280049152;
				if (num == 0)
				{
				}
				IL_F5:
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
			set
			{
				short num = (short)2034749605;
				short num2 = num;
				num = (short)723374245;
				switch (num2 == num)
				{
				default:
					num = (short)1703870464;
					break;
				case true:
					break;
				}
				num = (short)846790656;
				if (num == 0)
				{
				}
				num = (short)995491841;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixtureFilesFolder").Value = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x000C8338 File Offset: 0x000C6538
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x000C83CC File Offset: 0x000C65CC
		public string FixtureFilesBaseName
		{
			get
			{
				string value = this.xelement_0.Element("FixtureFilesBaseName").Value;
				if (string.IsNullOrWhiteSpace(value))
				{
					short num = (short)1409257690;
					short num2 = num;
					num = (short)718639322;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1733623808;
						num = (short)1713438720;
						if (num == 0)
						{
						}
						num = (short)106758145;
						if (num == 0)
						{
						}
						return "Fixture";
					}
				}
				return value;
			}
			set
			{
				short num = (short)1268682915;
				short num2 = num;
				num = (short)677023907;
				switch (num2 == num)
				{
				default:
					num = (short)1242562560;
					break;
				case true:
					break;
				}
				num = (short)1421148160;
				if (num == 0)
				{
				}
				num = (short)91488257;
				if (num == 0)
				{
				}
				this.xelement_0.Element("FixtureFilesBaseName").Value = value;
			}
		}

		// Token: 0x04000499 RID: 1177
		private readonly XElement xelement_0;
	}
}
