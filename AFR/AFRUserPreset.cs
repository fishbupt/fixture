using System;
using System.IO;
using System.Windows;
using System.Xml.Linq;
using PLTS;

namespace AFR
{
	// Token: 0x0200003E RID: 62
	public class AFRUserPreset
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00051AC4 File Offset: 0x0004FCC4
		public static AFRUserPreset Instance
		{
			get
			{
				for (;;)
				{
					IL_00:
					short num = (short)1750138881;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_BB;
						case 1:
						{
							num = (short)1018849058;
							short num3 = num;
							num = (short)2056873762;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)707198976;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						case 2:
							num = (short)1003356161;
							if (num == 0)
							{
							}
							AFRUserPreset.afruserPreset_0 = new AFRUserPreset();
							num = (short)1637679104;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1751449600;
						if (AFRUserPreset.afruserPreset_0 != null)
						{
							goto IL_BB;
						}
						num = (short)1246691330;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_BB:
				return AFRUserPreset.afruserPreset_0;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00051B94 File Offset: 0x0004FD94
		protected XElement Root
		{
			get
			{
				short num = (short)893583361;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_CD;
					case 1:
						goto IL_4D;
					case 2:
						num = (short)1529544704;
						this.xelement_0 = this.Doc.Element("AFRUserPreset");
						break;
					default:
						goto IL_4D;
					}
					IL_3A:
					num = (short)1609170944;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4D:
					num = (short)1139884176;
					short num3 = num;
					num = (short)1692483728;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_3A;
					default:
						num = (short)2133262336;
						if (num == 0)
						{
						}
						if (this.xelement_0 != null)
						{
							goto IL_CD;
						}
						num = (short)621281281;
						if (num == 0)
						{
						}
						num = (short)286195714;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_CD:
				return this.xelement_0;
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000023CC File Offset: 0x000005CC
		private AFRUserPreset()
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00051C74 File Offset: 0x0004FE74
		public string FilePath
		{
			get
			{
				short num = (short)1998323714;
				int num2 = (int)((IntPtr)num);
				string text;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Directory.CreateDirectory(text);
						num = (short)5439488;
						num = (short)2113627476;
						short num3 = num;
						num = (short)52913492;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1745158145;
							if (num == 0)
							{
							}
							num = (short)584974336;
							if (num == 0)
							{
							}
							num = (short)1073283075;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (!Directory.Exists(text))
						{
							num = (short)1092681728;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_106;
					case 2:
						goto IL_16;
					case 3:
						goto IL_106;
					case 4:
						goto IL_11B;
					default:
						goto IL_16;
					}
					IL_23:
					num = (short)953483268;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (!string.IsNullOrEmpty(this.string_0))
					{
						goto IL_23;
					}
					text = AutoFixtureRemoval.LocalAppDataFolder;
					num = (short)327417857;
					num2 = (int)((IntPtr)num);
				}
				IL_106:
				text += "\\AFRUserPreset.xml";
				this.string_0 = text;
				return text;
				IL_11B:
				return this.string_0;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00051DA4 File Offset: 0x0004FFA4
		protected XDocument Doc
		{
			get
			{
				short num = (short)1172963350;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						try
						{
							this.xdocument_0 = XDocument.Load(this.FilePath);
						}
						catch
						{
							flag = true;
						}
						goto IL_4B8;
					case 1:
						goto IL_4B8;
					case 2:
						if (File.Exists(this.FilePath))
						{
							num = (short)90636288;
							num2 = (int)((IntPtr)num);
							continue;
						}
						flag = true;
						num = (short)862322689;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.xdocument_0.Root.Element("AdvancedConfiguration") == null)
						{
							num = (short)715456517;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_4CE;
					case 4:
						num = (short)629997568;
						break;
					case 5:
						this.xdocument_0.Root.Add(new XElement("AdvancedConfiguration"));
						num = (short)1815019527;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_1DE;
					case 7:
						goto IL_4CE;
					case 8:
						goto IL_E5;
					case 9:
						if (this.xdocument_0.Root.Element("MeasureStandards") == null)
						{
							num = (short)1338900501;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1F4;
					case 10:
						goto IL_252;
					case 11:
						this.xdocument_0.Root.Add(new XElement("RemoveFixture"));
						num = (short)1821704202;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						this.xdocument_0.Root.Add(new XElement("SpecifyStandards"));
						num = (short)1858404370;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (this.xdocument_0.Root.Element("SpecifyStandards") == null)
						{
							num = (short)1738735628;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_20A;
					case 14:
						for (;;)
						{
							this.xdocument_0.Root.Add(new XElement("DescribeFixture"));
							num = (short)227166218;
							short num3 = num;
							num = (short)2053785610;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_2F1;
							}
						}
						IL_2F1:
						num = (short)1942618112;
						if (num == 0)
						{
						}
						num = (short)1665466374;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						this.xdocument_0 = new XDocument(new object[]
						{
							new XElement("AFRUserPreset")
						});
						num = (short)2115436552;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						goto IL_4D5;
					case 17:
						if (this.xdocument_0.Root.Element("RemoveFixture") == null)
						{
							num = (short)1336541195;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_252;
					case 18:
						goto IL_20A;
					case 19:
						goto IL_1F4;
					case 20:
						if (this.xdocument_0.Root.Element("DescribeFixture") == null)
						{
							num = (short)90570766;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DE;
					case 21:
						this.xdocument_0.Root.Add(new XElement("MeasureStandards"));
						num = (short)1347485715;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_141;
					case 23:
						num = (short)1707474945;
						if (num == 0)
						{
						}
						this.xdocument_0.Root.Add(new XElement("SaveFixture"));
						num = (short)1028915204;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						if (flag)
						{
							num = (short)421330959;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E5;
					case 25:
						if (this.xdocument_0.Root.Element("SaveFixture") == null)
						{
							num = (short)2018574359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_141;
					}
					num = (short)272891907;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E5:
					num = (short)2124677140;
					num2 = (int)((IntPtr)num);
					continue;
					IL_141:
					if (this.xdocument_0 != null)
					{
						num = (short)1971650576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					flag = false;
					num = (short)1167327234;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1DE:
					num = (short)251461645;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1F4:
					num = (short)1535508497;
					num2 = (int)((IntPtr)num);
					continue;
					IL_20A:
					num = (short)1437859849;
					num2 = (int)((IntPtr)num);
					continue;
					IL_252:
					num = (short)171507737;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4B8:
					num = (short)1391132696;
					num2 = (int)((IntPtr)num);
				}
				IL_4CE:
				return this.xdocument_0;
				IL_4D5:
				return this.xdocument_0;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0005229C File Offset: 0x0005049C
		public void LoadDocFromFile(string filePath)
		{
			if (!File.Exists(filePath))
			{
				goto IL_30;
			}
			IL_08:
			try
			{
				this.xdocument_0 = XDocument.Load(filePath);
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format("Error in loading AFR settings: {0}", ex.Message));
			}
			IL_30:
			short num = (short)1345810384;
			short num2 = num;
			num = (short)489254864;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_08;
			default:
				num = (short)478543873;
				if (num == 0)
				{
				}
				num = (short)2051473408;
				num = (short)1637023744;
				if (num == 0)
				{
				}
				return;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00052348 File Offset: 0x00050548
		public void Flush()
		{
			short num;
			try
			{
				num = (short)257197918;
				short num2 = num;
				num = (short)453936990;
				switch (num2 == num)
				{
				default:
					num = (short)855965696;
					if (num == 0)
					{
					}
					num = (short)713818113;
					if (num == 0)
					{
					}
					FilerHelpers.SetNonReadonlyFileAttribute(this.FilePath);
					this.Doc.Save(this.FilePath);
					break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format("Failed to save the AFR user preset file: {0}", ex.Message));
			}
			num = (short)651034624;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000523F8 File Offset: 0x000505F8
		public void SaveSettingsToFile(string filePath)
		{
			short num;
			try
			{
				num = (short)204572734;
				short num2 = num;
				num = (short)34441278;
				switch (num2 == num)
				{
				default:
					num = (short)305594369;
					if (num == 0)
					{
					}
					num = (short)293732352;
					if (num == 0)
					{
					}
					FilerHelpers.SetNonReadonlyFileAttribute(filePath);
					this.Doc.Save(filePath);
					break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format("Failed to save the AFR user preset file: {0}", ex.Message));
			}
			num = (short)509149184;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000524A0 File Offset: 0x000506A0
		public UserPresetDescribeFixture DescribeFixture
		{
			get
			{
				UserPresetDescribeFixture result;
				short num;
				for (;;)
				{
					XElement xelement = this.Doc.Root.Element("DescribeFixture");
					result = null;
					num = (short)1542324226;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_C8;
						case 1:
							num = (short)1728446464;
							result = new UserPresetDescribeFixture(xelement);
							goto IL_61;
						case 2:
						{
							num = (short)185501341;
							short num3 = num;
							num = (short)1218545309;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_61;
							default:
								num = (short)579862528;
								if (num == 0)
								{
								}
								if (xelement != null)
								{
									num = (short)890830849;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return result;
							}
							break;
						}
						}
						break;
						IL_61:
						num = (short)13828096;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_C8:
				num = (short)1855324161;
				if (num == 0)
				{
				}
				return result;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00052588 File Offset: 0x00050788
		public UserPresetSpecifyStandards SpecifyStandards
		{
			get
			{
				UserPresetSpecifyStandards result;
				for (;;)
				{
					XElement xelement = this.Doc.Root.Element("SpecifyStandards");
					result = null;
					short num = (short)964952066;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return result;
						case 1:
							num = (short)1122959360;
							result = new UserPresetSpecifyStandards(xelement);
							goto IL_6F;
						case 2:
						{
							num = (short)244187137;
							if (num == 0)
							{
							}
							num = (short)1868410487;
							short num3 = num;
							num = (short)1339993719;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6F;
							default:
								num = (short)1911095296;
								if (num == 0)
								{
								}
								if (xelement != null)
								{
									num = (short)813891585;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return result;
							}
							break;
						}
						}
						break;
						IL_6F:
						num = (short)1473380352;
						num2 = (int)((IntPtr)num);
					}
				}
				return result;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0005266C File Offset: 0x0005086C
		public UserPresetRemoveFixture RemoveFixture
		{
			get
			{
				UserPresetRemoveFixture result;
				for (;;)
				{
					XElement xelement = this.Doc.Root.Element("RemoveFixture");
					result = null;
					short num = (short)1318912002;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return result;
						case 1:
							num = (short)1792737280;
							result = new UserPresetRemoveFixture(xelement);
							goto IL_6F;
						case 2:
						{
							num = (short)763893841;
							short num3 = num;
							num = (short)610015313;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6F;
							default:
								num = (short)1957494784;
								if (num == 0)
								{
								}
								num = (short)871432193;
								if (num == 0)
								{
								}
								if (xelement != null)
								{
									num = (short)1750925313;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return result;
							}
							break;
						}
						}
						break;
						IL_6F:
						num = (short)1243348992;
						num2 = (int)((IntPtr)num);
					}
				}
				return result;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00052750 File Offset: 0x00050950
		public UserPresetSaveFixture SaveFixture
		{
			get
			{
				UserPresetSaveFixture result;
				for (;;)
				{
					XElement xelement = this.Doc.Root.Element("SaveFixture");
					result = null;
					short num = (short)2049048578;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return result;
						case 1:
							num = (short)118423552;
							result = new UserPresetSaveFixture(xelement);
							goto IL_6F;
						case 2:
						{
							num = (short)238747649;
							if (num == 0)
							{
							}
							num = (short)1752567996;
							short num3 = num;
							num = (short)716247228;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_6F;
							default:
								num = (short)164757504;
								if (num == 0)
								{
								}
								if (xelement != null)
								{
									num = (short)524746753;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return result;
							}
							break;
						}
						}
						break;
						IL_6F:
						num = (short)632619008;
						num2 = (int)((IntPtr)num);
					}
				}
				return result;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00052834 File Offset: 0x00050A34
		public UserPresetAdvancedConfiguration AdvancedConfiguration
		{
			get
			{
				UserPresetAdvancedConfiguration result;
				short num;
				for (;;)
				{
					XElement xelement = this.Doc.Root.Element("AdvancedConfiguration");
					result = null;
					num = (short)1135935490;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_D2;
						case 1:
							num = (short)2023686144;
							result = new UserPresetAdvancedConfiguration(xelement);
							AFRUserPreset.Instance.Flush();
							goto IL_61;
						case 2:
						{
							num = (short)242116615;
							short num3 = num;
							num = (short)758212615;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_61;
							default:
								num = (short)1973092352;
								if (num == 0)
								{
								}
								if (xelement != null)
								{
									num = (short)502792193;
									num2 = (int)((IntPtr)num);
									continue;
								}
								return result;
							}
							break;
						}
						}
						break;
						IL_61:
						num = (short)2064449536;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_D2:
				num = (short)1455226881;
				if (num == 0)
				{
				}
				return result;
			}
		}

		// Token: 0x0400018D RID: 397
		private static AFRUserPreset afruserPreset_0;

		// Token: 0x0400018E RID: 398
		private XElement xelement_0;

		// Token: 0x0400018F RID: 399
		private string string_0 = string.Empty;

		// Token: 0x04000190 RID: 400
		private XDocument xdocument_0;
	}
}
