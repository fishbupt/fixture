using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000026 RID: 38
	[ComVisible(false)]
	public class UseFixtureOpenShortStd
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00002335 File Offset: 0x00000535
		public UseFixtureOpenShortStd(AutoFixtureRemoval autoFixtureRemoval_1, FixtureNames fixName)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
			this.fixName = fixName;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00046600 File Offset: 0x00044800
		public FixtureNames FixtureName
		{
			get
			{
				short num = (short)1277179523;
				short num2 = num;
				num = (short)406533763;
				switch (num2 == num)
				{
				default:
					num = (short)1868759040;
					break;
				case true:
					break;
				}
				num = (short)576782337;
				if (num == 0)
				{
				}
				num = (short)25493504;
				if (num == 0)
				{
				}
				return this.fixName;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00046670 File Offset: 0x00044870
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x000466E0 File Offset: 0x000448E0
		public bool Use
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1711717659;
				short num2 = num;
				num = (short)249150747;
				switch (num2 == num)
				{
				default:
					num = (short)1641414656;
					break;
				case true:
					break;
				}
				num = (short)1704722433;
				if (num == 0)
				{
				}
				num = (short)261292032;
				if (num == 0)
				{
				}
				return this.bool_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1514065617;
				short num2 = num;
				num = (short)885182161;
				switch (num2 == num)
				{
				default:
					num = (short)1616838656;
					break;
				case true:
					break;
				}
				num = (short)266862593;
				if (num == 0)
				{
				}
				num = (short)1991573504;
				if (num == 0)
				{
				}
				this.bool_0 = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00046750 File Offset: 0x00044950
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x000467CC File Offset: 0x000449CC
		public bool UseOpenStd
		{
			get
			{
				short num = (short)725492500;
				short num2 = num;
				num = (short)1566384916;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1062273024;
					if (num == 0)
					{
					}
					if (this.Use)
					{
						num = (short)591003649;
						if (num == 0)
						{
						}
						num = (short)1834942464;
						return this.bool_1;
					}
					break;
				}
				return false;
			}
			set
			{
				short num = (short)882573312;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_F0;
					case 1:
						break;
					case 2:
						num = (short)510918657;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						this.autoFixtureRemoval_0.WorkerChanged();
						num = (short)1318649860;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_8B;
					case 5:
						if (!this.bool_1)
						{
							num = (short)1670905858;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_147;
					case 6:
					{
						num = (short)1286710059;
						short num3 = num;
						num = (short)1326293803;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4C;
						}
						goto Block_1;
					}
					default:
						goto IL_F0;
					}
					IL_4C:
					if (!this.bool_2)
					{
						num = (short)814219270;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_147;
					IL_8B:
					this.bool_1 = value;
					num = (short)82706432;
					num = (short)1711276033;
					if (num == 0)
					{
					}
					num = (short)1484718085;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F0:
					if (this.bool_1 == value)
					{
						goto IL_8B;
					}
					num = (short)1172045827;
					num2 = (int)((IntPtr)num);
				}
				Block_1:
				num = (short)1235025920;
				if (num == 0)
				{
				}
				this.Use = false;
				return;
				IL_147:
				this.Use = true;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00046928 File Offset: 0x00044B28
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x000469A4 File Offset: 0x00044BA4
		public bool UseShortStd
		{
			get
			{
				short num = (short)597132950;
				short num2 = num;
				num = (short)1270384278;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2092630016;
					if (num == 0)
					{
					}
					if (this.Use)
					{
						return this.bool_2;
					}
					break;
				}
				num = (short)1728184320;
				num = (short)108855297;
				if (num == 0)
				{
				}
				return false;
			}
			set
			{
				short num = (short)897777664;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_F0;
					case 1:
						break;
					case 2:
						num = (short)1482227713;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						this.autoFixtureRemoval_0.WorkerChanged();
						num = (short)578289668;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_9C;
					case 5:
						if (!this.bool_1)
						{
							num = (short)1920729090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_147;
					case 6:
					{
						num = (short)553610502;
						short num3 = num;
						num = (short)367226118;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_4C;
						}
						goto Block_1;
					}
					default:
						goto IL_F0;
					}
					IL_4C:
					if (!this.bool_2)
					{
						num = (short)1683619841;
						if (num == 0)
						{
						}
						num = (short)999620614;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_147;
					IL_9C:
					num = (short)1904279552;
					this.bool_2 = value;
					num = (short)1731985413;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F0:
					if (this.bool_2 == value)
					{
						goto IL_9C;
					}
					num = (short)1457192963;
					num2 = (int)((IntPtr)num);
				}
				Block_1:
				num = (short)290127872;
				if (num == 0)
				{
				}
				this.Use = false;
				return;
				IL_147:
				this.Use = true;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00046B00 File Offset: 0x00044D00
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00046B70 File Offset: 0x00044D70
		public string OpenFilePath
		{
			[CompilerGenerated]
			get
			{
				short num = (short)189591166;
				short num2 = num;
				num = (short)1928851070;
				switch (num2 == num)
				{
				default:
					num = (short)751632384;
					break;
				case true:
					break;
				}
				num = (short)1805254657;
				if (num == 0)
				{
				}
				num = (short)1982595072;
				if (num == 0)
				{
				}
				return this.string_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)279397414;
				short num2 = num;
				num = (short)417678374;
				switch (num2 == num)
				{
				default:
					num = (short)723058688;
					break;
				case true:
					break;
				}
				num = (short)1572274177;
				if (num == 0)
				{
				}
				num = (short)1536098304;
				if (num == 0)
				{
				}
				this.string_0 = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00046BE0 File Offset: 0x00044DE0
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00046C50 File Offset: 0x00044E50
		public string ShortFilePath
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1577616288;
				short num2 = num;
				num = (short)1577616288;
				switch (num2 == num)
				{
				default:
					num = (short)1320419328;
					break;
				case true:
					break;
				}
				num = (short)1600258048;
				if (num == 0)
				{
				}
				num = (short)303955969;
				if (num == 0)
				{
				}
				return this.string_1;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)361294461;
				short num2 = num;
				num = (short)1441393277;
				switch (num2 == num)
				{
				default:
					num = (short)1168572416;
					break;
				case true:
					break;
				}
				num = (short)1458241536;
				if (num == 0)
				{
				}
				num = (short)1390936065;
				if (num == 0)
				{
				}
				this.string_1 = value;
			}
		}

		// Token: 0x040000DF RID: 223
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000E0 RID: 224
		private readonly FixtureNames fixName;

		// Token: 0x040000E1 RID: 225
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040000E2 RID: 226
		private bool bool_1;

		// Token: 0x040000E3 RID: 227
		private bool bool_2;

		// Token: 0x040000E4 RID: 228
		[CompilerGenerated]
		private string string_0;

		// Token: 0x040000E5 RID: 229
		[CompilerGenerated]
		private string string_1;
	}
}
