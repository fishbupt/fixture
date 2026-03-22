using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000075 RID: 117
	[ComVisible(false)]
	public static class StandardTypesExtension
	{
		// Token: 0x0600091F RID: 2335 RVA: 0x00091310 File Offset: 0x0008F510
		public static bool IsReflection(this StandardTypes stdType)
		{
			short num = (short)759300097;
			if (num == 0)
			{
			}
			num = (short)1842872322;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_97;
				case 1:
				{
					num = (short)1049036091;
					short num3 = num;
					num = (short)718341435;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_97;
					}
					goto Block_3;
				}
				case 2:
					num = (short)322043904;
					break;
				case 3:
					if (stdType == StandardTypes.StdShort)
					{
						num = (short)1026686977;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				if (stdType != StandardTypes.StdOpen)
				{
					num = (short)1996095488;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return true;
				IL_97:
				num = (short)873267203;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			num = (short)227540992;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x000913F4 File Offset: 0x0008F5F4
		public static bool IsThru(this StandardTypes stdType)
		{
			if (stdType.IsReflection())
			{
				short num = (short)1269628928;
				num = (short)623050753;
				if (num == 0)
				{
				}
				num = (short)1533294292;
				short num2 = num;
				num = (short)1554003668;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1036124160;
					if (num == 0)
					{
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00091468 File Offset: 0x0008F668
		public static string ToDisplayName(this StandardTypes stdType, bool runOnPNA = false)
		{
			short num = (short)904593413;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_123;
				case 1:
					goto IL_132;
				case 2:
					if (runOnPNA)
					{
						num = (short)791674880;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_138;
				case 3:
					num = (short)435814401;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_13E;
				case 6:
				{
					num = (short)955502795;
					short num3 = num;
					num = (short)1317458123;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_156;
					default:
						num = (short)1207894017;
						if (num == 0)
						{
						}
						num = (short)1827602432;
						if (num == 0)
						{
						}
						if (runOnPNA)
						{
							num = (short)938541060;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_150;
					}
					break;
				}
				}
				switch (stdType)
				{
				case StandardTypes.Std2xThru:
					num = (short)311558146;
					num2 = (int)((IntPtr)num);
					break;
				case StandardTypes.Std2nd2xThru:
					num = (short)1864630278;
					num2 = (int)((IntPtr)num);
					break;
				case StandardTypes.StdOpen:
					goto IL_156;
				case StandardTypes.StdShort:
					goto IL_144;
				case StandardTypes.StdFixturedDut:
					goto IL_14A;
				default:
					num = (short)344981507;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_123:
			num = (short)1227620352;
			return "Thru";
			IL_132:
			return string.Empty;
			IL_138:
			return "2X Thru";
			IL_13E:
			return "Second Thru";
			IL_144:
			return "Short";
			IL_14A:
			return "Fixture DUT";
			IL_150:
			return "Second 2X Thru";
			IL_156:
			return "Open";
		}
	}
}
