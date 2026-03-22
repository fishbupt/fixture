using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000033 RID: 51
	[ComVisible(false)]
	public class DeembedPltsFilesEventArgs
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x0004B3C0 File Offset: 0x000495C0
		public int GetFixturePortsNumber()
		{
			short num;
			int result;
			try
			{
				num = (short)894125018;
				short num2 = num;
				num = (short)278152154;
				switch (num2 == num)
				{
				default:
					num = (short)1743323137;
					if (num == 0)
					{
					}
					num = (short)677183488;
					if (num == 0)
					{
					}
					result = int.Parse(Path.GetExtension(this.Files[0].GetFixtureFileNameOnPort(1)).Trim(new char[]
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
			num = (short)2063204352;
			return result;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0004B478 File Offset: 0x00049678
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0004B4E8 File Offset: 0x000496E8
		public DeembedPltsFile[] Files
		{
			[CompilerGenerated]
			get
			{
				short num = (short)504399956;
				short num2 = num;
				num = (short)860915796;
				switch (num2 == num)
				{
				default:
					num = (short)1463943168;
					break;
				case true:
					break;
				}
				num = (short)1594949633;
				if (num == 0)
				{
				}
				num = (short)1072693248;
				if (num == 0)
				{
				}
				return this.deembedPltsFile_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1338254870;
				short num2 = num;
				num = (short)1156458006;
				switch (num2 == num)
				{
				default:
					num = (short)1992949760;
					break;
				case true:
					break;
				}
				num = (short)531365888;
				if (num == 0)
				{
				}
				num = (short)1724776449;
				if (num == 0)
				{
				}
				this.deembedPltsFile_0 = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0004B558 File Offset: 0x00049758
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0004B5C8 File Offset: 0x000497C8
		public bool ApplyFinalGating
		{
			get
			{
				short num = (short)2035952559;
				short num2 = num;
				num = (short)1902783407;
				switch (num2 == num)
				{
				default:
					num = (short)172097536;
					break;
				case true:
					break;
				}
				num = (short)636616705;
				if (num == 0)
				{
				}
				num = (short)1886519296;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			set
			{
				short num = (short)946039129;
				short num2 = num;
				num = (short)954100057;
				switch (num2 == num)
				{
				default:
					num = (short)1572274176;
					break;
				case true:
					break;
				}
				num = (short)2047672321;
				if (num == 0)
				{
				}
				num = (short)1456865280;
				if (num == 0)
				{
				}
				this.bool_0 = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0004B638 File Offset: 0x00049838
		public cs AFRFinalGatingArg
		{
			get
			{
				short num = (short)928710658;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)883204219;
						short num3 = num;
						num = (short)452173947;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						case 1:
							break;
						default:
							num = (short)1442512896;
							break;
						}
						num = (short)1898905601;
						if (num == 0)
						{
						}
						num = (short)475004928;
						if (num == 0)
						{
						}
						this.cs_0 = new cs();
						num = (short)1675165697;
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
					num = (short)1986658304;
					num2 = (int)((IntPtr)num);
				}
				IL_C3:
				return this.cs_0;
			}
		}

		// Token: 0x04000124 RID: 292
		[CompilerGenerated]
		private DeembedPltsFile[] deembedPltsFile_0;

		// Token: 0x04000125 RID: 293
		private bool bool_0;

		// Token: 0x04000126 RID: 294
		private cs cs_0;
	}
}
