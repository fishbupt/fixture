using System;
using System.Runtime.InteropServices;

// Token: 0x02000002 RID: 2
[ComVisible(false)]
public static class GClass0
{
	// Token: 0x06000001 RID: 1 RVA: 0x000022DC File Offset: 0x000004DC
	public static void smethod_0<T>(this T[] gparam_0, T gparam_1)
	{
		short num = (short)1656619013;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				num = (short)1045757953;
				if (num != 0)
				{
					goto IL_82;
				}
				goto IL_82;
			case 1:
				return;
			case 2:
				goto IL_82;
			case 3:
				goto IL_10E;
			case 4:
				if (num3 >= gparam_0.Length)
				{
					num = (short)474480641;
					num2 = (int)((IntPtr)num);
					continue;
				}
				gparam_0[num3] = gparam_1;
				num3++;
				num = (short)79101952;
				num2 = (int)((IntPtr)num);
				continue;
			}
			if (gparam_0 == null)
			{
				num = (short)1106706435;
				num2 = (int)((IntPtr)num);
				continue;
			}
			num3 = 0;
			num = (short)550436866;
			num2 = (int)((IntPtr)num);
			continue;
			IL_82:
			num = (short)574017826;
			short num4 = num;
			num = (short)977260834;
			switch ((num4 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)982777856;
				if (num == 0)
				{
				}
				num = (short)1986068484;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		return;
		IL_10E:
		num = (short)903151616;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002400 File Offset: 0x00000600
	public static T[] smethod_1<T>(this T[] gparam_0)
	{
		short num = (short)1518010373;
		int num2 = (int)((IntPtr)num);
		T[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			case 2:
			{
				num = (short)1798256221;
				short num3 = num;
				num = (short)1388263005;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					num = (short)1257570305;
					if (num == 0)
					{
					}
					num = (short)687276032;
					if (num == 0)
					{
					}
					num = (short)37224452;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 1:
				return array;
			case 3:
				goto IL_11A;
			case 4:
			{
				int num4;
				int num5;
				if (num4 >= num5)
				{
					num = (short)839974913;
					num2 = (int)((IntPtr)num);
					continue;
				}
				array[num4] = gparam_0[num4];
				num4++;
				num = (short)1404043264;
				num2 = (int)((IntPtr)num);
				continue;
			}
			}
			if (gparam_0 == null)
			{
				num = (short)850984963;
				num2 = (int)((IntPtr)num);
			}
			else
			{
				int num5 = gparam_0.Length;
				array = new T[num5];
				int num4 = 0;
				num = (short)614465538;
				num2 = (int)((IntPtr)num);
			}
		}
		return array;
		IL_11A:
		num = (short)923729920;
		return null;
	}

	// Token: 0x04000001 RID: 1
	[NonSerialized]
	string string_0 = 32;
}
