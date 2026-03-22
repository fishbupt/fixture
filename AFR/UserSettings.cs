using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B2 RID: 178
	[ComVisible(false)]
	public class UserSettings
	{
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x000C5E9C File Offset: 0x000C409C
		public static UserSettings Instance
		{
			get
			{
				short num = (short)103477439;
				short num2 = num;
				num = (short)703131839;
				switch (num2 == num)
				{
				default:
					num = (short)437977088;
					break;
				case true:
					break;
				}
				num = (short)793444353;
				if (num == 0)
				{
				}
				num = (short)972095488;
				if (num == 0)
				{
				}
				return new UserSettings();
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0000261E File Offset: 0x0000081E
		private UserSettings()
		{
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x000C5F0C File Offset: 0x000C410C
		protected string FilePath
		{
			get
			{
				short num = (short)733806592;
				num = (short)1034623402;
				short num2 = num;
				num = (short)1222515114;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1927217152;
					if (num == 0)
					{
					}
					num = (short)424935425;
					if (num == 0)
					{
					}
					if (string.IsNullOrEmpty(this.string_0))
					{
						this.string_0 = AutoFixtureRemoval.LocalAppDataFolder + "\\pna_afr_user_settings.xml";
						return this.string_0;
					}
					break;
				}
				return this.string_0;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000C5FA4 File Offset: 0x000C41A4
		protected XDocument Doc
		{
			get
			{
				short num = (short)519307282;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_93;
					case 1:
						this.xdocument_0.Root.Add(new XElement("SaveFixture"));
						num = (short)1605435402;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						this.xdocument_0.Root.Add(new XElement("Misc"));
						num = (short)521011209;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						this.xdocument_0 = XDocument.Load(this.FilePath);
						num = (short)224002074;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.xdocument_0.Root.Element("MeasureStandards") == null)
						{
							num = (short)717422608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3A1;
					case 5:
						goto IL_3A1;
					case 6:
						this.xdocument_0.Root.Add(new XElement("SpecifyStandards"));
						num = (short)663289856;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						this.xdocument_0.Root.Add(new XElement("DescribeFixture"));
						num = (short)676593672;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_158;
					case 9:
						goto IL_50F;
					case 10:
						goto IL_321;
					case 11:
						if (this.xdocument_0.Root.Element("SaveFixture") == null)
						{
							num = (short)770310145;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_321;
					case 12:
						goto IL_2D9;
					case 13:
						if (this.xdocument_0.Root.Element("RemoveFixture") == null)
						{
							num = (short)391184398;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2D9;
					case 14:
						this.xdocument_0.Root.Add(new XElement("RemoveFixture"));
						num = (short)1037959180;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
					{
						num = (short)1446796532;
						short num3 = num;
						num = (short)775773428;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2C;
						}
						goto Block_7;
					}
					case 16:
						this.xdocument_0.Root.Add(new XElement("MeasureStandards"));
						num = (short)1172504581;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					case 26:
						num = (short)215875604;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						goto IL_1D3;
					case 19:
						if (File.Exists(this.FilePath))
						{
							num = (short)1460338691;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)394592256;
						this.xdocument_0 = new XDocument(new object[]
						{
							new XElement("PnaAfrUserSettings")
						});
						num = (short)1236140049;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						if (this.xdocument_0.Root.Element("DescribeFixture") == null)
						{
							num = (short)1114119;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					case 21:
						if (this.xdocument_0.Root.Element("Tweaks") == null)
						{
							num = (short)1053884441;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A9;
					case 22:
						if (this.xdocument_0.Root.Element("Misc") == null)
						{
							num = (short)1614938114;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_50F;
					case 23:
						goto IL_A9;
					case 24:
						if (this.xdocument_0.Root.Element("SpecifyStandards") == null)
						{
							num = (short)493223942;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_93;
					case 25:
						break;
					default:
						goto IL_1D3;
					}
					IL_2C:
					this.xdocument_0.Root.Add(new XElement("Tweaks"));
					num = (short)203358231;
					num2 = (int)((IntPtr)num);
					continue;
					IL_93:
					num = (short)142016516;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A9:
					num = (short)2090008598;
					num2 = (int)((IntPtr)num);
					continue;
					IL_158:
					num = (short)1108279320;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D3:
					if (this.xdocument_0 != null)
					{
						num = (short)256573455;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1774911507;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2D9:
					num = (short)800325643;
					num2 = (int)((IntPtr)num);
					continue;
					IL_321:
					num = (short)1670381589;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3A1:
					num = (short)1238302733;
					num2 = (int)((IntPtr)num);
				}
				Block_7:
				num = (short)1128660993;
				if (num == 0)
				{
				}
				num = (short)1057554432;
				if (num == 0)
				{
				}
				return this.xdocument_0;
				IL_50F:
				return this.xdocument_0;
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000C64C8 File Offset: 0x000C46C8
		public void Flush()
		{
			short num;
			try
			{
				num = (short)861863936;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_98;
					case 1:
					{
						num = (short)1460531402;
						short num3 = num;
						num = (short)1215164618;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)121896960;
							if (num == 0)
							{
							}
							this.xdocument_0.Save(this.FilePath);
							UserSettings.NeedFlush = false;
							break;
						}
						num = (short)2144796674;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						break;
					case 3:
						goto IL_CC;
					default:
						goto IL_98;
					}
					IL_16:
					num = (short)595853315;
					num2 = (int)((IntPtr)num);
					continue;
					IL_98:
					if (this.xdocument_0 == null)
					{
						goto IL_16;
					}
					num = (short)475136001;
					num2 = (int)((IntPtr)num);
				}
				IL_CC:;
			}
			catch
			{
			}
			num = (short)905576448;
			num = (short)367460353;
			if (num == 0)
			{
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000C65D0 File Offset: 0x000C47D0
		public UserSettingsDescribeFixture DescribeFixture
		{
			get
			{
				short num = (short)278002793;
				short num2 = num;
				num = (short)537459817;
				switch (num2 == num)
				{
				default:
					num = (short)330891264;
					break;
				case true:
					break;
				}
				num = (short)1357971457;
				if (num == 0)
				{
				}
				num = (short)347537408;
				if (num == 0)
				{
				}
				return new UserSettingsDescribeFixture(this.Doc.Root.Element("DescribeFixture"));
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x000C6658 File Offset: 0x000C4858
		public UserSettingsSpecifyStandards SpecifyStandards
		{
			get
			{
				short num = (short)2101739521;
				if (num == 0)
				{
				}
				num = (short)554762240;
				num = (short)956284541;
				short num2 = num;
				num = (short)312000125;
				switch (num2 == num)
				{
				default:
					num = (short)1695023104;
					if (num == 0)
					{
					}
					return new UserSettingsSpecifyStandards(this.Doc.Root.Element("SpecifyStandards"));
				}
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x000C66E0 File Offset: 0x000C48E0
		public UserSettingsMeasureStandards MeasureStandards
		{
			get
			{
				short num = (short)956241460;
				short num2 = num;
				num = (short)191698484;
				switch (num2 == num)
				{
				default:
					num = (short)929103872;
					break;
				case true:
					break;
				}
				num = (short)276234241;
				if (num == 0)
				{
				}
				num = (short)1812267008;
				if (num == 0)
				{
				}
				return new UserSettingsMeasureStandards(this.Doc.Root.Element("MeasureStandards"));
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x000C6768 File Offset: 0x000C4968
		public UserSettingsRemoveFixture RemoveFixture
		{
			get
			{
				short num = (short)1457003715;
				short num2 = num;
				num = (short)593501379;
				switch (num2 == num)
				{
				default:
					num = (short)102825984;
					break;
				case true:
					break;
				}
				num = (short)1446182913;
				if (num == 0)
				{
				}
				num = (short)1006960640;
				if (num == 0)
				{
				}
				return new UserSettingsRemoveFixture(this.Doc.Root.Element("RemoveFixture"));
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x000C67F0 File Offset: 0x000C49F0
		public UserSettingsSaveFixture SaveFixture
		{
			get
			{
				short num = (short)1346174977;
				if (num == 0)
				{
				}
				num = (short)180617216;
				num = (short)161279379;
				short num2 = num;
				num = (short)68873619;
				switch (num2 == num)
				{
				default:
					num = (short)1620901888;
					if (num == 0)
					{
					}
					return new UserSettingsSaveFixture(this.Doc.Root.Element("SaveFixture"));
				}
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x000C6878 File Offset: 0x000C4A78
		public UserSettingsMisc Misc
		{
			get
			{
				short num = (short)69581450;
				short num2 = num;
				num = (short)1201977994;
				switch (num2 == num)
				{
				default:
					num = (short)1579483136;
					break;
				case true:
					break;
				}
				num = (short)1377763328;
				if (num == 0)
				{
				}
				num = (short)1372127233;
				if (num == 0)
				{
				}
				return new UserSettingsMisc(this.Doc.Root.Element("Misc"));
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x000C6900 File Offset: 0x000C4B00
		public UserSettingsTweaks Tweaks
		{
			get
			{
				short num = (short)1088880641;
				if (num == 0)
				{
				}
				num = (short)2017656832;
				num = (short)1019476907;
				short num2 = num;
				num = (short)947387307;
				switch (num2 == num)
				{
				default:
					num = (short)1129775104;
					if (num == 0)
					{
					}
					return new UserSettingsTweaks(this.Doc.Root.Element("Tweaks"));
				}
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x000C6988 File Offset: 0x000C4B88
		public void SyncAdvSettings()
		{
			short num = (short)74579969;
			if (num == 0)
			{
			}
			num = (short)1754595329;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_74;
				case 2:
					this.Tweaks.SaveUserPresetSettings();
					num = (short)509476864;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!this.Tweaks.EnableUserPreset)
				{
					return;
				}
				num = (short)205586434;
				num2 = (int)((IntPtr)num);
			}
			IL_74:
			num = (short)279481240;
			short num3 = num;
			num = (short)418220952;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)372441088;
				if (num == 0)
				{
				}
				num = (short)30998528;
				break;
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x000C6A54 File Offset: 0x000C4C54
		// Note: this type is marked as 'beforefieldinit'.
		static UserSettings()
		{
			short num = (short)1200070079;
			short num2 = num;
			num = (short)373726655;
			switch (num2 == num)
			{
			default:
				num = (short)1965096960;
				break;
			case true:
				break;
			}
			num = (short)1574633473;
			if (num == 0)
			{
			}
			num = (short)1236533248;
			if (num == 0)
			{
			}
			UserSettings.NeedFlush = false;
			UserSettings.AFRVersion = "2024.1.0";
		}

		// Token: 0x04000491 RID: 1169
		public static bool NeedFlush;

		// Token: 0x04000492 RID: 1170
		public static string AFRVersion;

		// Token: 0x04000493 RID: 1171
		private string string_0 = string.Empty;

		// Token: 0x04000494 RID: 1172
		private XDocument xdocument_0;
	}
}
