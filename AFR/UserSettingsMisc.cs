using System;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x020000B8 RID: 184
	[ComVisible(false)]
	public class UserSettingsMisc
	{
		// Token: 0x06000C76 RID: 3190 RVA: 0x000C8450 File Offset: 0x000C6650
		public UserSettingsMisc(XElement xelement_1)
		{
			this.xelement_0 = xelement_1;
			if (this.xelement_0.Attribute("pnaHostName") == null)
			{
				this.xelement_0.Add(new XAttribute("pnaHostName", "A-N5230C-1635"));
			}
			if (this.xelement_0.Attribute("showBatchedAFRMenu") == null)
			{
				this.xelement_0.Add(new XAttribute("showBatchedAFRMenu", false));
			}
			if (this.xelement_0.Attribute("showAFRCfgMenu") == null)
			{
				this.xelement_0.Add(new XAttribute("showAFRCfgMenu", false));
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x000C8510 File Offset: 0x000C6710
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x000C8594 File Offset: 0x000C6794
		public string PnaHostName
		{
			get
			{
				short num = (short)1003935147;
				short num2 = num;
				num = (short)18470315;
				switch (num2 == num)
				{
				default:
					num = (short)708968448;
					break;
				case true:
					break;
				}
				num = (short)343932929;
				if (num == 0)
				{
				}
				num = (short)532414464;
				if (num == 0)
				{
				}
				return this.xelement_0.Attribute("pnaHostName").Value;
			}
			set
			{
				short num = (short)1467467315;
				short num2 = num;
				num = (short)288278067;
				switch (num2 == num)
				{
				default:
					num = (short)679542784;
					break;
				case true:
					break;
				}
				num = (short)1939537920;
				if (num == 0)
				{
				}
				num = (short)404881409;
				if (num == 0)
				{
				}
				this.xelement_0.Attribute("pnaHostName").Value = value;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x000C8618 File Offset: 0x000C6818
		public bool ShowBatchedAFRMenu
		{
			get
			{
				short num;
				bool result;
				try
				{
					for (;;)
					{
						XAttribute xattribute = this.xelement_0.Attribute("showBatchedAFRMenu");
						num = (short)1281228802;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								result = bool.Parse(xattribute.Value);
								num = (short)1058275331;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								goto IL_E3;
							case 2:
							{
								if (xattribute != null)
								{
									num = (short)1387921408;
									num2 = (int)((IntPtr)num);
									continue;
								}
								result = false;
								num = (short)254808140;
								short num3 = num;
								num = (short)1473253452;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									num = (short)108134401;
									if (num == 0)
									{
									}
									num = (short)39976960;
									if (num == 0)
									{
									}
									num = (short)650969089;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 3:
								goto IL_E5;
							}
							break;
						}
					}
					IL_E3:
					IL_E5:;
				}
				catch
				{
					result = false;
				}
				num = (short)405012480;
				return result;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x000C872C File Offset: 0x000C692C
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x000C883C File Offset: 0x000C6A3C
		public bool ShowAFRCfgMenu
		{
			get
			{
				short num;
				bool result;
				try
				{
					for (;;)
					{
						XAttribute xattribute = this.xelement_0.Attribute("showAFRCfgMenu");
						num = (short)94699522;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								result = bool.Parse(xattribute.Value);
								num = (short)614531075;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								goto IL_CF;
							case 2:
							{
								if (xattribute != null)
								{
									num = (short)787087360;
									num2 = (int)((IntPtr)num);
									continue;
								}
								result = false;
								num = (short)1727752857;
								short num3 = num;
								num = (short)1256090265;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									num = (short)1641611264;
									if (num == 0)
									{
									}
									num = (short)982319105;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							case 3:
								goto IL_D1;
							}
							break;
						}
					}
					IL_CF:
					IL_D1:;
				}
				catch
				{
					result = false;
				}
				num = (short)744226816;
				num = (short)228851713;
				if (num == 0)
				{
				}
				return result;
			}
			set
			{
				short num = (short)1139711875;
				short num2 = num;
				num = (short)1255972739;
				switch (num2 == num)
				{
				default:
					num = (short)1564278784;
					break;
				case true:
					break;
				}
				num = (short)1212678145;
				if (num == 0)
				{
				}
				num = (short)984875008;
				if (num == 0)
				{
				}
				this.xelement_0.Attribute("showAFRCfgMenu").Value = value.ToString();
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000C88C8 File Offset: 0x000C6AC8
		public void Reset()
		{
			short num;
			try
			{
				num = (short)1737662436;
				short num2 = num;
				num = (short)285056996;
				switch (num2 == num)
				{
				default:
					num = (short)2118582272;
					if (num == 0)
					{
					}
					this.xelement_0.RemoveAll();
					break;
				}
			}
			catch
			{
			}
			num = (short)1795162112;
			num = (short)1583611905;
			if (num == 0)
			{
			}
		}

		// Token: 0x0400049A RID: 1178
		private readonly XElement xelement_0;
	}
}
