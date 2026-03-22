using System;
using System.Runtime.InteropServices;

// Token: 0x02000014 RID: 20
[ComVisible(false)]
public static class GClass17
{
	// Token: 0x060000D1 RID: 209 RVA: 0x00012E18 File Offset: 0x00011018
	public static GClass16[] smethod_0(this GClass16[] gclass16_0)
	{
		GClass16[] array;
		for (;;)
		{
			for (;;)
			{
				short num = (short)2062286849;
				if (num != 0)
				{
				}
				int num2 = gclass16_0.Length;
				array = new GClass16[num2];
				int num3 = 0;
				num = (short)140443650;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 2:
						num = (short)386596867;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
						return array;
					case 3:
					{
						num = (short)1949110163;
						short num5 = num;
						num = (short)650579859;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)385679360;
							if (num == 0)
							{
							}
							if (num3 >= num2)
							{
								num = (short)1795489792;
								num = (short)338100225;
								num4 = (int)((IntPtr)num);
								continue;
							}
							array[num3] = gclass16_0[num3].method_0();
							num3++;
							num = (short)1717829632;
							num4 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
				}
			}
		}
		return array;
	}

	// Token: 0x0400003E RID: 62
	[NonSerialized]
	string string_0 = 32;
}
