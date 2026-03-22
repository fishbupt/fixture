using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000035 RID: 53
	[ComVisible(false)]
	public class DeembedPltsFileScpiEventArgs
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0004B8D0 File Offset: 0x00049AD0
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0004B940 File Offset: 0x00049B40
		public DeembedPltsFile File
		{
			[CompilerGenerated]
			get
			{
				short num = (short)404832887;
				short num2 = num;
				num = (short)1926316663;
				switch (num2 == num)
				{
				default:
					num = (short)364576768;
					break;
				case true:
					break;
				}
				num = (short)846069761;
				if (num == 0)
				{
				}
				num = (short)1032585216;
				if (num == 0)
				{
				}
				return this.deembedPltsFile_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)872584876;
				short num2 = num;
				num = (short)2106169004;
				switch (num2 == num)
				{
				default:
					num = (short)1700921344;
					break;
				case true:
					break;
				}
				num = (short)1842151425;
				if (num == 0)
				{
				}
				num = (short)1665531904;
				if (num == 0)
				{
				}
				this.deembedPltsFile_0 = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0004B9B0 File Offset: 0x00049BB0
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0004BA20 File Offset: 0x00049C20
		public bool SetSystemZ0ToCalibrationReferenceZ0
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1808652358;
				short num2 = num;
				num = (short)1944967238;
				switch (num2 == num)
				{
				default:
					num = (short)33488896;
					break;
				case true:
					break;
				}
				num = (short)819331073;
				if (num == 0)
				{
				}
				num = (short)1490157568;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2047389141;
				short num2 = num;
				num = (short)1325116885;
				switch (num2 == num)
				{
				default:
					num = (short)647823360;
					break;
				case true:
					break;
				}
				num = (short)881524736;
				if (num == 0)
				{
				}
				num = (short)192282625;
				if (num == 0)
				{
				}
				this.bool_0 = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0004BA90 File Offset: 0x00049C90
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x0004BB00 File Offset: 0x00049D00
		public double CalibrationReferenceZ0
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1878468122;
				short num2 = num;
				num = (short)1225074202;
				switch (num2 == num)
				{
				default:
					num = (short)1165754368;
					break;
				case true:
					break;
				}
				num = (short)973733889;
				if (num == 0)
				{
				}
				num = (short)1097596928;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2006125132;
				short num2 = num;
				num = (short)1183582796;
				switch (num2 == num)
				{
				default:
					num = (short)517144576;
					break;
				case true:
					break;
				}
				num = (short)248381440;
				if (num == 0)
				{
				}
				num = (short)698351617;
				if (num == 0)
				{
				}
				this.double_0 = value;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0004BB70 File Offset: 0x00049D70
		public int GetFixturePortsNumber()
		{
			short num;
			int result;
			try
			{
				num = (short)659701022;
				short num2 = num;
				num = (short)519060766;
				switch (num2 == num)
				{
				default:
					num = (short)496631808;
					if (num == 0)
					{
					}
					result = int.Parse(Path.GetExtension(this.File.GetFixtureFileNameOnPort(1)).Trim(new char[]
					{
						'.',
						's',
						'p',
						'S',
						'P'
					}));
					break;
				}
			}
			catch
			{
				throw new Exception("Need characterize fixture files first.");
			}
			num = (short)395247617;
			if (num == 0)
			{
			}
			num = (short)1554776064;
			return result;
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0004BC28 File Offset: 0x00049E28
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0004BC98 File Offset: 0x00049E98
		public bool ApplyFinalGating
		{
			get
			{
				short num = (short)226230273;
				if (num == 0)
				{
				}
				num = (short)294584320;
				num = (short)587677878;
				short num2 = num;
				num = (short)986661046;
				switch (num2 == num)
				{
				default:
					num = (short)98107392;
					if (num == 0)
					{
					}
					return this.bool_1;
				}
			}
			set
			{
				short num = (short)1686372353;
				if (num == 0)
				{
				}
				num = (short)1112145920;
				num = (short)313693826;
				short num2 = num;
				num = (short)892114562;
				switch (num2 == num)
				{
				default:
					num = (short)1689649152;
					if (num == 0)
					{
					}
					this.bool_1 = value;
					return;
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0004BD08 File Offset: 0x00049F08
		public cs AFRFinalGatingArg
		{
			get
			{
				short num = (short)1909063682;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1536792075;
						short num3 = num;
						num = (short)2076743179;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						case 1:
							break;
						default:
							num = (short)1858535424;
							break;
						}
						num = (short)15532033;
						if (num == 0)
						{
						}
						num = (short)665976832;
						if (num == 0)
						{
						}
						this.cs_0 = new cs();
						num = (short)2147352577;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_C3;
					}
					if (this.cs_0 != null)
					{
						break;
					}
					num = (short)958595072;
					num2 = (int)((IntPtr)num);
				}
				IL_C3:
				return this.cs_0;
			}
		}

		// Token: 0x04000129 RID: 297
		[CompilerGenerated]
		private DeembedPltsFile deembedPltsFile_0;

		// Token: 0x0400012A RID: 298
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400012B RID: 299
		[CompilerGenerated]
		private double double_0;

		// Token: 0x0400012C RID: 300
		private bool bool_1;

		// Token: 0x0400012D RID: 301
		private cs cs_0;
	}
}
