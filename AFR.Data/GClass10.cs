using System;
using AFR.Data;

// Token: 0x0200000D RID: 13
public static class GClass10
{
	// Token: 0x06000085 RID: 133 RVA: 0x0000B760 File Offset: 0x00009960
	public static string smethod_0(this RLCGModes rlcgmodes_0)
	{
		short num = (short)811663361;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			num = (short)1992549998;
			short num3 = num;
			num = (short)1077798510;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_F8;
			}
			num = (short)253755392;
			num = (short)756219904;
			if (num == 0)
			{
			}
			switch (num2)
			{
			case 0:
				num = (short)226689026;
				num2 = (int)((IntPtr)num);
				continue;
			case 2:
				goto IL_F2;
			}
			switch (rlcgmodes_0)
			{
			case RLCGModes.FourPortWElementExtracted:
				goto IL_BD;
			case RLCGModes.FourPortWElementSmoothed:
				goto IL_C3;
			case RLCGModes.DifferentialData:
				goto IL_C9;
			case RLCGModes.CommonData:
				goto IL_E0;
			case RLCGModes.FourPortFitted:
				goto IL_E6;
			case RLCGModes.FourPortExtracted:
				goto IL_F8;
			case RLCGModes.FourPortSmoothed:
				goto IL_EC;
			default:
				num = (short)1620836352;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		IL_BD:
		return "4 Port W-Element Extracted";
		IL_C3:
		return "4 Port W-Element Smoothed";
		IL_C9:
		num = (short)1200619521;
		if (num == 0)
		{
		}
		return "Differential Data";
		IL_E0:
		return "Common Data";
		IL_E6:
		return "4 Port Fitted";
		IL_EC:
		return "4 Port Smoothed";
		IL_F2:
		throw new NotImplementedException();
		IL_F8:
		return "4 Port Extracted";
	}

	// Token: 0x06000086 RID: 134 RVA: 0x0000B86C File Offset: 0x00009A6C
	public static RLCGModes smethod_1(string string_1)
	{
		short num;
		for (;;)
		{
			string text = string_1.ToLower();
			num = (short)1526923282;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return RLCGModes.FourPortWElementSmoothed;
				case 1:
				{
					num = (short)1937568274;
					short num3 = num;
					num = (short)1097331218;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_21B;
					}
					goto Block_14;
				}
				case 2:
					if (!text.Contains("w-element"))
					{
						num = (short)506724359;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3C8;
				case 3:
					return RLCGModes.FourPortWElementExtracted;
				case 4:
					return RLCGModes.DifferentialData;
				case 5:
					if (text.Contains("common"))
					{
						num = (short)1964376075;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 6:
					num = (short)1556676629;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					return RLCGModes.FourPortSmoothed;
				case 8:
					if (text.Contains("differential"))
					{
						num = (short)894894095;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1EF;
				case 9:
					if (text.Contains("smoothed"))
					{
						num = (short)306315287;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3C8;
				case 10:
					num = (short)1674379278;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					goto IL_21B;
				case 12:
					num = (short)1447624721;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (text.Contains("data"))
					{
						num = (short)2039545860;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1EF;
				case 14:
					if (text.Contains("smoothed"))
					{
						num = (short)1404633088;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B1;
				case 15:
					num = (short)824377357;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					if (text.Contains("extracted"))
					{
						num = (short)1701380108;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_157;
				case 17:
					if (!text.Contains("w-element"))
					{
						num = (short)1609564161;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_157;
				case 18:
					if (text.Contains("w-element"))
					{
						num = (short)1693450246;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_EA;
				case 19:
					return RLCGModes.CommonData;
				case 20:
					return RLCGModes.FourPortFitted;
				case 21:
					if (text.Contains("extracted"))
					{
						num = (short)1857945603;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_EA;
				case 22:
					if (text.Contains("w-element"))
					{
						num = (short)1539244042;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_B1;
				case 23:
					num = (short)366346242;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
					if (text.Contains("data"))
					{
						num = (short)419758099;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_62;
				case 25:
					if (text.Contains("fitted"))
					{
						num = (short)1456406548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)502136848;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_62:
				num = (short)1796800537;
				num2 = (int)((IntPtr)num);
				continue;
				IL_B1:
				num = (short)2045771784;
				num2 = (int)((IntPtr)num);
				continue;
				IL_EA:
				num = (short)1292500993;
				if (num == 0)
				{
				}
				num = (short)292945942;
				num2 = (int)((IntPtr)num);
				continue;
				IL_157:
				num = (short)146472969;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1EF:
				num = (short)203030533;
				num2 = (int)((IntPtr)num);
				continue;
				IL_21B:
				num = (short)1091829784;
				num2 = (int)((IntPtr)num);
			}
		}
		Block_14:
		num = (short)1767702528;
		if (num == 0)
		{
		}
		return RLCGModes.FourPortExtracted;
		IL_3C8:
		num = (short)946077696;
		throw new Exception(string.Format("Unrecognizable RLCG mode \"{0}\"", string_1));
	}

	// Token: 0x04000024 RID: 36
	[NonSerialized]
	string string_0 = 32;
}
