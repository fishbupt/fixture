using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B5 RID: 181
	[ComVisible(false)]
	public class UserSettingsMeasureStandards
	{
		// Token: 0x06000C61 RID: 3169 RVA: 0x000C7678 File Offset: 0x000C5878
		public UserSettingsMeasureStandards(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Element("InitialDir") == null)
			{
				this.xelement_0.Add(new XElement("InitialDir", string.Empty));
			}
			if (this.xelement_0.Element("MeasurementFileBaseName") == null)
			{
				this.xelement_0.Add(new XElement("MeasurementFileBaseName", string.Empty));
			}
			if (this.xelement_0.Element("AdvancedSettingsExpanded") == null)
			{
				this.xelement_0.Add(new XElement("AdvancedSettingsExpanded", true));
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x000C7738 File Offset: 0x000C5938
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x000C7844 File Offset: 0x000C5A44
		public string InitialDir
		{
			get
			{
				short num;
				for (;;)
				{
					num = (short)1464926208;
					string value = this.xelement_0.Element("InitialDir").Value;
					num = (short)1195573250;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)670564355;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)893860079;
							short num3 = num;
							num = (short)1372469487;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_3;
						}
						case 2:
							if (!string.IsNullOrWhiteSpace(value))
							{
								num = (short)1106247680;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F5;
						case 3:
							if (!Directory.Exists(value))
							{
								num = (short)490078209;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return value;
						}
						break;
					}
				}
				Block_3:
				num = (short)1880883201;
				if (num == 0)
				{
				}
				num = (short)1746796544;
				if (num == 0)
				{
				}
				IL_F5:
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
			set
			{
				short num = (short)1505437733;
				short num2 = num;
				num = (short)1161439269;
				switch (num2 == num)
				{
				default:
					num = (short)1613496320;
					break;
				case true:
					break;
				}
				num = (short)555220993;
				if (num == 0)
				{
				}
				num = (short)719781888;
				if (num == 0)
				{
				}
				this.xelement_0.Element("InitialDir").Value = value;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x000C78C8 File Offset: 0x000C5AC8
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x000C795C File Offset: 0x000C5B5C
		public string MeasurementFileBaseName
		{
			get
			{
				string value = this.xelement_0.Element("MeasurementFileBaseName").Value;
				if (string.IsNullOrWhiteSpace(value))
				{
					short num = (short)641989040;
					short num2 = num;
					num = (short)1597438384;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1809645568;
						num = (short)1768161280;
						if (num == 0)
						{
						}
						num = (short)404881409;
						if (num == 0)
						{
						}
						return "Measurement";
					}
				}
				return value;
			}
			set
			{
				short num = (short)766308845;
				short num2 = num;
				num = (short)1437790701;
				switch (num2 == num)
				{
				default:
					num = (short)1514536960;
					break;
				case true:
					break;
				}
				num = (short)690225153;
				if (num == 0)
				{
				}
				num = (short)1964507136;
				if (num == 0)
				{
				}
				this.xelement_0.Element("MeasurementFileBaseName").Value = value;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x000C79E0 File Offset: 0x000C5BE0
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x000C7A84 File Offset: 0x000C5C84
		public bool AdvancedSettingsExpanded
		{
			get
			{
				short num;
				bool result;
				try
				{
					num = (short)1884064376;
					short num2 = num;
					num = (short)977963640;
					switch (num2 == num)
					{
					default:
						num = (short)1953824768;
						if (num == 0)
						{
						}
						result = Convert.ToBoolean(this.xelement_0.Element("AdvancedSettingsExpanded").Value);
						break;
					}
				}
				catch
				{
					result = false;
				}
				num = (short)1286275072;
				num = (short)1124073473;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1115269965;
				short num2 = num;
				num = (short)402762573;
				switch (num2 == num)
				{
				default:
					num = (short)1537474560;
					break;
				case true:
					break;
				}
				num = (short)9175041;
				if (num == 0)
				{
				}
				num = (short)2028470272;
				if (num == 0)
				{
				}
				this.xelement_0.Element("AdvancedSettingsExpanded").Value = value.ToString();
			}
		}

		// Token: 0x04000497 RID: 1175
		private readonly XElement xelement_0;
	}
}
