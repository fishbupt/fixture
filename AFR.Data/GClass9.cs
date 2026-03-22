using System;
using AFR.Data;

// Token: 0x0200000C RID: 12
public static class GClass9
{
	// Token: 0x06000080 RID: 128 RVA: 0x0000AD24 File Offset: 0x00008F24
	public static string smethod_0(this SignalingModes signalingModes_0)
	{
		short num = (short)699858946;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				num = (short)368522090;
				short num3 = num;
				num = (short)840053610;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_110;
				default:
					num = (short)995557376;
					if (num == 0)
					{
					}
					num = (short)1541734401;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 1:
				goto IL_D1;
			}
			switch (signalingModes_0)
			{
			case SignalingModes.SingleEnded:
				goto IL_E0;
			case SignalingModes.Differential:
				goto IL_E6;
			case SignalingModes.CommonMode:
				goto IL_EC;
			case SignalingModes.MixedMode:
				goto IL_F2;
			case SignalingModes.All:
				goto IL_F8;
			case SignalingModes.SDD:
				goto IL_FE;
			case SignalingModes.SDC:
				goto IL_104;
			case SignalingModes.SCD:
				goto IL_10A;
			case SignalingModes.SCC:
				goto IL_110;
			case SignalingModes.SDS:
				goto IL_116;
			case SignalingModes.SSD:
				goto IL_11C;
			case SignalingModes.SCS:
				goto IL_122;
			case SignalingModes.SSC:
				goto IL_128;
			case SignalingModes.Selected:
				goto IL_12E;
			default:
				num = (short)1735196672;
				num2 = (int)((IntPtr)num);
				break;
			}
		}
		IL_D1:
		num = (short)1263271936;
		throw new NotImplementedException();
		IL_E0:
		return "Single Ended";
		IL_E6:
		return "Differential";
		IL_EC:
		return "Common Mode";
		IL_F2:
		return "Mixed Mode";
		IL_F8:
		return "All";
		IL_FE:
		return "SDD Only";
		IL_104:
		return "SDC Only";
		IL_10A:
		return "SCD Only";
		IL_110:
		return "SCC Only";
		IL_116:
		return "SDS Only";
		IL_11C:
		return "SSD Only";
		IL_122:
		return "SCS Only";
		IL_128:
		return "SSC Only";
		IL_12E:
		num = (short)713031681;
		if (num == 0)
		{
		}
		return "Selected";
	}

	// Token: 0x06000081 RID: 129 RVA: 0x0000AE78 File Offset: 0x00009078
	public static SignalingModes smethod_1(string string_1)
	{
		for (;;)
		{
			string text = string_1.ToLower();
			short num = (short)336658480;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1121320961;
				if (num != 0)
				{
				}
				switch (num2)
				{
				case 0:
					return SignalingModes.SSC;
				case 1:
					if (text.Contains("all"))
					{
						num = (short)423821343;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1126694944;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return SignalingModes.CommonMode;
				case 3:
					if (text.Contains("differential"))
					{
						num = (short)356188206;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1628110866;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (text.Contains("ssc"))
					{
						num = (short)42729500;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_477;
				case 5:
					if (text.Contains("mode"))
					{
						num = (short)1128988689;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_655;
				case 6:
					return SignalingModes.SCD;
				case 7:
					if (text.Contains("ended"))
					{
						num = (short)1766457356;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_688;
				case 8:
					if (text.Contains("scs"))
					{
						num = (short)1135607832;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_203;
				case 9:
					if (text.Contains("only"))
					{
						num = (short)1862205450;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_203;
				case 10:
					return SignalingModes.SCS;
				case 11:
					num = (short)413532160;
					num = (short)2064777258;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					return SignalingModes.SingleEnded;
				case 13:
					if (text.Contains("mode"))
					{
						num = (short)409337858;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_30F;
				case 14:
					if (text.Contains("scc"))
					{
						num = (short)920584215;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3DC;
				case 15:
				{
					if (!text.Contains("only"))
					{
						goto IL_5FC;
					}
					num = (short)164912991;
					short num3 = num;
					num = (short)1240096607;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_418;
					default:
						num = (short)1219756032;
						if (num == 0)
						{
						}
						num = (short)207224866;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 16:
					return SignalingModes.SSD;
				case 17:
					return SignalingModes.MixedMode;
				case 18:
					if (text.Contains("common"))
					{
						num = (short)881197077;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_30F;
				case 19:
					if (text.Contains("only"))
					{
						num = (short)807272481;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B0;
				case 20:
					num = (short)1308229647;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					num = (short)1434386445;
					num2 = (int)((IntPtr)num);
					continue;
				case 22:
					num = (short)656343045;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					num = (short)1085276185;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
					num = (short)565641225;
					num2 = (int)((IntPtr)num);
					continue;
				case 25:
					if (text.Contains("only"))
					{
						num = (short)1388445737;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3DC;
				case 26:
					if (text.Contains("only"))
					{
						num = (short)1649606662;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_53B;
				case 27:
					return SignalingModes.Selected;
				case 28:
					goto IL_418;
				case 29:
					if (text.Contains("sdc"))
					{
						num = (short)1979908132;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_58A;
				case 30:
					if (text.Contains("only"))
					{
						num = (short)1426522112;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_477;
				case 31:
					return SignalingModes.All;
				case 32:
					if (text.Contains("sdd"))
					{
						num = (short)1113849895;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_4B0;
				case 33:
					return SignalingModes.SDD;
				case 34:
					return SignalingModes.SDS;
				case 35:
					num = (short)1207828506;
					num2 = (int)((IntPtr)num);
					continue;
				case 36:
					num = (short)760217640;
					num2 = (int)((IntPtr)num);
					continue;
				case 37:
					if (text.Contains("ssd"))
					{
						num = (short)2140209163;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5C3;
				case 38:
					if (text.Contains("scd"))
					{
						num = (short)286523427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_53B;
				case 39:
					num = (short)1824522259;
					num2 = (int)((IntPtr)num);
					continue;
				case 40:
					if (text.Contains("only"))
					{
						num = (short)544538668;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_58A;
				case 41:
					return SignalingModes.SCC;
				case 42:
					if (text.Contains("only"))
					{
						num = (short)651624464;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5C3;
				case 43:
					if (text.Contains("sds"))
					{
						num = (short)1699741716;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_5FC;
				case 44:
					return SignalingModes.SDC;
				case 45:
					if (text.Contains("selected"))
					{
						num = (short)1093140507;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_6FE;
				case 46:
					return SignalingModes.Differential;
				case 47:
					if (text.Contains("mixed"))
					{
						num = (short)191299606;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_655;
				case 48:
					if (text.Contains("single"))
					{
						num = (short)1558118449;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_688;
				case 49:
					num = (short)415236103;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_203:
				num = (short)1994326020;
				num2 = (int)((IntPtr)num);
				continue;
				IL_30F:
				num = (short)63176751;
				num2 = (int)((IntPtr)num);
				continue;
				IL_3DC:
				num = (short)1378549803;
				num2 = (int)((IntPtr)num);
				continue;
				IL_418:
				num = (short)1426718750;
				num2 = (int)((IntPtr)num);
				continue;
				IL_477:
				num = (short)1137573933;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4B0:
				num = (short)903872541;
				num2 = (int)((IntPtr)num);
				continue;
				IL_53B:
				num = (short)2113470478;
				num2 = (int)((IntPtr)num);
				continue;
				IL_58A:
				num = (short)327718;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5C3:
				num = (short)1876623368;
				num2 = (int)((IntPtr)num);
				continue;
				IL_5FC:
				num = (short)729743397;
				num2 = (int)((IntPtr)num);
				continue;
				IL_655:
				num = (short)1253638145;
				num2 = (int)((IntPtr)num);
				continue;
				IL_688:
				num = (short)1902641155;
				num2 = (int)((IntPtr)num);
			}
		}
		return SignalingModes.SSC;
		IL_6FE:
		throw new Exception(string.Format("Unrecognizable signal mode \"{0}\"", string_1));
	}

	// Token: 0x06000082 RID: 130 RVA: 0x0000B598 File Offset: 0x00009798
	public static bool smethod_2(this SignalingModes signalingModes_0)
	{
		short num = (short)139657216;
		num = (short)230050374;
		short num2 = num;
		num = (short)851724870;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)1576140800;
			if (num == 0)
			{
			}
			if (signalingModes_0 != SignalingModes.SingleEnded)
			{
				return false;
			}
			num = (short)930414593;
			if (num != 0)
			{
			}
			break;
		}
		return true;
	}

	// Token: 0x06000083 RID: 131 RVA: 0x0000B60C File Offset: 0x0000980C
	public static bool smethod_3(this SignalingModes signalingModes_0)
	{
		short num = (short)278200320;
		int num2 = (int)((IntPtr)num);
		for (;;)
		{
			num = (short)79101952;
			switch (num2)
			{
			case 1:
				if (signalingModes_0 - SignalingModes.SDD <= 7)
				{
					num = (short)1173291011;
					num2 = (int)((IntPtr)num);
					continue;
				}
				return false;
			case 2:
			{
				num = (short)1500521499;
				short num3 = num;
				num = (short)458105883;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)464584704;
					if (num == 0)
					{
					}
					num = (short)1940455425;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
			}
			case 3:
				return true;
			}
			num = (short)228655105;
			if (num == 0)
			{
			}
			if (signalingModes_0 - SignalingModes.Differential <= 2)
			{
				return true;
			}
			num = (short)1289945090;
			num2 = (int)((IntPtr)num);
		}
		return false;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x0000B6EC File Offset: 0x000098EC
	public static bool smethod_4(this SignalingModes signalingModes_0)
	{
		short num = (short)597491712;
		num = (short)1278423845;
		short num2 = num;
		num = (short)1299264293;
		switch ((num2 == num) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			num = (short)1925054464;
			if (num == 0)
			{
			}
			if (signalingModes_0 - SignalingModes.SDD > 7)
			{
				num = (short)1166934017;
				if (num == 0)
				{
				}
				return false;
			}
			break;
		}
		return true;
	}

	// Token: 0x04000023 RID: 35
	[NonSerialized]
	string string_0 = 32;
}
