using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200002F RID: 47
	[ComVisible(false)]
	public class CalculatedFixtureCharacteristics
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x00047DA0 File Offset: 0x00045FA0
		public CalculatedFixtureCharacteristics(AutoFixtureRemoval autoFixtureRemoval_1, FixtureNames fixtureName)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
			this.fixtureName = fixtureName;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00047FC0 File Offset: 0x000461C0
		public FixtureNames FixtureName
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)857971150;
				short num2 = num;
				num = (short)185375182;
				switch (num2 == num)
				{
				default:
					num = (short)1578565632;
					break;
				case true:
					break;
				}
				num = (short)75628544;
				if (num == 0)
				{
				}
				num = (short)173801473;
				if (num == 0)
				{
				}
				return this.fixtureName;
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00048030 File Offset: 0x00046230
		public void ResetFixtureLength()
		{
			short num = (short)834347644;
			short num2 = num;
			num = (short)258744956;
			switch (num2 == num)
			{
			default:
				num = (short)1842479104;
				break;
			case true:
				break;
			}
			num = (short)306446337;
			if (num == 0)
			{
			}
			num = (short)1915420672;
			if (num == 0)
			{
			}
			this._calculatedFixturelength = 0.0;
			this.nullable_0 = null;
			this.autoFixtureRemoval_0.CharSettingsChanged();
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000480C0 File Offset: 0x000462C0
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00048130 File Offset: 0x00046330
		public double CalculatedFixturelength
		{
			get
			{
				short num = (short)267007791;
				short num2 = num;
				num = (short)1280390959;
				switch (num2 == num)
				{
				default:
					num = (short)886571008;
					break;
				case true:
					break;
				}
				num = (short)975896577;
				if (num == 0)
				{
				}
				num = (short)492961792;
				if (num == 0)
				{
				}
				return this._calculatedFixturelength;
			}
			set
			{
				short num = (short)132716784;
				short num2 = num;
				num = (short)1960515824;
				switch (num2 == num)
				{
				default:
					num = (short)519962624;
					break;
				case true:
					break;
				}
				num = (short)1309999105;
				if (num == 0)
				{
				}
				num = (short)688193536;
				if (num == 0)
				{
				}
				this._calculatedFixturelength = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000481A0 File Offset: 0x000463A0
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x00048228 File Offset: 0x00046428
		public double EditedFixtureLength
		{
			get
			{
				short num = (short)1566643604;
				short num2 = num;
				num = (short)2059146644;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1610743808;
					if (num == 0)
					{
					}
					num = (short)1131413505;
					if (num == 0)
					{
					}
					if (this.nullable_0 != null)
					{
						num = (short)178192384;
						return this.nullable_0.Value;
					}
					break;
				}
				return this._calculatedFixturelength;
			}
			set
			{
				short num2;
				for (;;)
				{
					double? num = this.nullable_0;
					num2 = (short)39256064;
					int num3 = (int)((IntPtr)num2);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (num.GetValueOrDefault() == value & num != null)
							{
								goto IL_C5;
							}
							num2 = (short)2009464832;
							num2 = (short)436515658;
							short num4 = num2;
							num2 = (short)877835082;
							switch ((num4 == num2) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_11;
							default:
								num2 = (short)549322752;
								if (num2 == 0)
								{
								}
								num2 = (short)1535901698;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							break;
						}
						case 1:
							goto IL_C5;
						case 2:
							this.autoFixtureRemoval_0.CharSettingsChanged();
							goto IL_11;
						}
						break;
						IL_11:
						num2 = (short)1903230977;
						num3 = (int)((IntPtr)num2);
					}
				}
				IL_C5:
				num2 = (short)1057882113;
				if (num2 == 0)
				{
				}
				this.nullable_0 = new double?(value);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00048318 File Offset: 0x00046518
		public void ResetImpedance()
		{
			short num = (short)1178859504;
			short num2 = num;
			num = (short)1917843440;
			switch (num2 == num)
			{
			default:
				num = (short)1203240960;
				break;
			case true:
				break;
			}
			num = (short)324337664;
			if (num == 0)
			{
			}
			num = (short)1220214785;
			if (num == 0)
			{
			}
			this.ZSe = 50.0;
			this.ZDiff = 100.0;
			this.Zcomn = 25.0;
			this.autoFixtureRemoval_0.CharSettingsChanged();
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000483BC File Offset: 0x000465BC
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0004842C File Offset: 0x0004662C
		public double ZSe
		{
			get
			{
				short num = (short)953410130;
				short num2 = num;
				num = (short)1167974994;
				switch (num2 == num)
				{
				default:
					num = (short)74055680;
					break;
				case true:
					break;
				}
				num = (short)1206386688;
				if (num == 0)
				{
				}
				num = (short)2015100929;
				if (num == 0)
				{
				}
				return this.double_0;
			}
			set
			{
				short num = (short)355467264;
				num = (short)2112094209;
				if (num == 0)
				{
				}
				num = (short)475010845;
				short num2 = num;
				num = (short)1641813789;
				switch (num2 == num)
				{
				default:
					num = (short)2128871424;
					if (num == 0)
					{
					}
					this.double_0 = value;
					return;
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0004849C File Offset: 0x0004669C
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0004850C File Offset: 0x0004670C
		public double ZDiff
		{
			get
			{
				short num = (short)1674248192;
				num = (short)1566837380;
				short num2 = num;
				num = (short)2045119108;
				switch (num2 == num)
				{
				default:
					num = (short)91947009;
					if (num == 0)
					{
					}
					num = (short)1290665984;
					if (num == 0)
					{
					}
					return this.double_1;
				}
			}
			set
			{
				short num = (short)737280000;
				num = (short)1712056772;
				short num2 = num;
				num = (short)1497491908;
				switch (num2 == num)
				{
				default:
					num = (short)713228289;
					if (num == 0)
					{
					}
					num = (short)1899560960;
					if (num == 0)
					{
					}
					this.double_1 = value;
					return;
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0004857C File Offset: 0x0004677C
		// (set) Token: 0x060003DD RID: 989 RVA: 0x000485EC File Offset: 0x000467EC
		public double Zcomn
		{
			get
			{
				short num = (short)737214464;
				num = (short)424781251;
				short num2 = num;
				num = (short)592750019;
				switch (num2 == num)
				{
				default:
					num = (short)1614544896;
					if (num == 0)
					{
					}
					num = (short)265420801;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			set
			{
				short num = (short)1492779008;
				num = (short)552437184;
				short num2 = num;
				num = (short)1211205056;
				switch (num2 == num)
				{
				default:
					num = (short)2099380225;
					if (num == 0)
					{
					}
					num = (short)1436614656;
					if (num == 0)
					{
					}
					this.double_2 = value;
					return;
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0004865C File Offset: 0x0004685C
		// (set) Token: 0x060003DF RID: 991 RVA: 0x000486CC File Offset: 0x000468CC
		public double ZSe0
		{
			get
			{
				short num = (short)1176240128;
				num = (short)1592845563;
				short num2 = num;
				num = (short)302048507;
				switch (num2 == num)
				{
				default:
					num = (short)147718145;
					if (num == 0)
					{
					}
					num = (short)718929920;
					if (num == 0)
					{
					}
					return this.double_3;
				}
			}
			set
			{
				short num = (short)1171062784;
				num = (short)1395785729;
				if (num == 0)
				{
				}
				num = (short)545893804;
				short num2 = num;
				num = (short)230600108;
				switch (num2 == num)
				{
				default:
					num = (short)92078080;
					if (num == 0)
					{
					}
					this.double_3 = value;
					return;
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0004873C File Offset: 0x0004693C
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000487AC File Offset: 0x000469AC
		public double ZSeDUT
		{
			get
			{
				short num = (short)308805632;
				num = (short)1978142913;
				short num2 = num;
				num = (short)922751169;
				switch (num2 == num)
				{
				default:
					num = (short)913506304;
					if (num == 0)
					{
					}
					num = (short)320864257;
					if (num == 0)
					{
					}
					return this.double_4;
				}
			}
			set
			{
				short num = (short)1434255360;
				num = (short)719585281;
				if (num == 0)
				{
				}
				num = (short)1166974549;
				short num2 = num;
				num = (short)949067349;
				switch (num2 == num)
				{
				default:
					num = (short)2010578944;
					if (num == 0)
					{
					}
					this.double_4 = value;
					return;
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0004881C File Offset: 0x00046A1C
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0004888C File Offset: 0x00046A8C
		public double ZDiff0
		{
			get
			{
				short num = (short)719323136;
				num = (short)104934765;
				short num2 = num;
				num = (short)971910509;
				switch (num2 == num)
				{
				default:
					num = (short)1281097729;
					if (num == 0)
					{
					}
					num = (short)1994588160;
					if (num == 0)
					{
					}
					return this.double_5;
				}
			}
			set
			{
				short num = (short)220004352;
				num = (short)720897;
				if (num == 0)
				{
				}
				num = (short)222832766;
				short num2 = num;
				num = (short)1938040958;
				switch (num2 == num)
				{
				default:
					num = (short)453705728;
					if (num == 0)
					{
					}
					this.double_5 = value;
					return;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x000488FC File Offset: 0x00046AFC
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0004896C File Offset: 0x00046B6C
		public double ZDiffFDUT
		{
			get
			{
				short num = (short)1602813952;
				num = (short)1355400017;
				short num2 = num;
				num = (short)1631306577;
				switch (num2 == num)
				{
				default:
					num = (short)446431233;
					if (num == 0)
					{
					}
					num = (short)175505408;
					if (num == 0)
					{
					}
					return this.double_6;
				}
			}
			set
			{
				short num = (short)578420736;
				num = (short)828639625;
				short num2 = num;
				num = (short)23005577;
				switch (num2 == num)
				{
				default:
					num = (short)196083713;
					if (num == 0)
					{
					}
					num = (short)1920991232;
					if (num == 0)
					{
					}
					this.double_6 = value;
					return;
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000489DC File Offset: 0x00046BDC
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00048A4C File Offset: 0x00046C4C
		public double ZComn0
		{
			get
			{
				short num = (short)219414528;
				num = (short)1380560427;
				short num2 = num;
				num = (short)1727770155;
				switch (num2 == num)
				{
				default:
					num = (short)345047041;
					if (num == 0)
					{
					}
					num = (short)98435072;
					if (num == 0)
					{
					}
					return this.double_7;
				}
			}
			set
			{
				short num = (short)561119232;
				num = (short)1815281665;
				if (num == 0)
				{
				}
				num = (short)1094065198;
				short num2 = num;
				num = (short)76028974;
				switch (num2 == num)
				{
				default:
					num = (short)467664896;
					if (num == 0)
					{
					}
					this.double_7 = value;
					return;
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00048ABC File Offset: 0x00046CBC
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00048B2C File Offset: 0x00046D2C
		public double ZComFDUT
		{
			get
			{
				short num = (short)2017132544;
				num = (short)1730740225;
				if (num == 0)
				{
				}
				num = (short)199249298;
				short num2 = num;
				num = (short)2124565906;
				switch (num2 == num)
				{
				default:
					num = (short)397017088;
					if (num == 0)
					{
					}
					return this.double_8;
				}
			}
			set
			{
				short num = (short)94765056;
				num = (short)325256439;
				short num2 = num;
				num = (short)917767415;
				switch (num2 == num)
				{
				default:
					num = (short)1940979713;
					if (num == 0)
					{
					}
					num = (short)344981504;
					if (num == 0)
					{
					}
					this.double_8 = value;
					return;
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00048B9C File Offset: 0x00046D9C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00048C0C File Offset: 0x00046E0C
		public double ZSePort2FA
		{
			get
			{
				short num = (short)1531117568;
				num = (short)1883153579;
				short num2 = num;
				num = (short)121349291;
				switch (num2 == num)
				{
				default:
					num = (short)305790976;
					if (num == 0)
					{
					}
					num = (short)76677121;
					if (num == 0)
					{
					}
					return this.double_9;
				}
			}
			set
			{
				short num = (short)324403200;
				num = (short)1089900149;
				short num2 = num;
				num = (short)321490549;
				switch (num2 == num)
				{
				default:
					num = (short)2022047744;
					if (num == 0)
					{
					}
					num = (short)56623105;
					if (num == 0)
					{
					}
					this.double_9 = value;
					return;
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00048C7C File Offset: 0x00046E7C
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00048CEC File Offset: 0x00046EEC
		public double ZSePort4FA
		{
			get
			{
				short num = (short)1613168640;
				num = (short)2077702286;
				short num2 = num;
				num = (short)902379662;
				switch (num2 == num)
				{
				default:
					num = (short)2136604673;
					if (num == 0)
					{
					}
					num = (short)1734803456;
					if (num == 0)
					{
					}
					return this.double_10;
				}
			}
			set
			{
				short num = (short)249692160;
				num = (short)1067778049;
				if (num == 0)
				{
				}
				num = (short)314086920;
				short num2 = num;
				num = (short)733386248;
				switch (num2 == num)
				{
				default:
					num = (short)1376124928;
					if (num == 0)
					{
					}
					this.double_10 = value;
					return;
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00048D5C File Offset: 0x00046F5C
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00048DCC File Offset: 0x00046FCC
		public double ZSePort1FB
		{
			get
			{
				short num = (short)217382912;
				num = (short)133861785;
				short num2 = num;
				num = (short)1667142041;
				switch (num2 == num)
				{
				default:
					num = (short)1465712641;
					if (num == 0)
					{
					}
					num = (short)1238237184;
					if (num == 0)
					{
					}
					return this.double_11;
				}
			}
			set
			{
				short num = (short)1457520640;
				num = (short)252460002;
				short num2 = num;
				num = (short)699546594;
				switch (num2 == num)
				{
				default:
					num = (short)726925313;
					if (num == 0)
					{
					}
					num = (short)966983680;
					if (num == 0)
					{
					}
					this.double_11 = value;
					return;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00048E3C File Offset: 0x0004703C
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00048EAC File Offset: 0x000470AC
		public double ZSePort3FB
		{
			get
			{
				short num = (short)91488256;
				num = (short)284606623;
				short num2 = num;
				num = (short)1833615519;
				switch (num2 == num)
				{
				default:
					num = (short)524222465;
					if (num == 0)
					{
					}
					num = (short)663814144;
					if (num == 0)
					{
					}
					return this.double_12;
				}
			}
			set
			{
				short num = (short)1079050240;
				num = (short)1592520133;
				short num2 = num;
				num = (short)434957765;
				switch (num2 == num)
				{
				default:
					num = (short)1559298049;
					if (num == 0)
					{
					}
					num = (short)462159872;
					if (num == 0)
					{
					}
					this.double_12 = value;
					return;
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00048F1C File Offset: 0x0004711C
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00048F8C File Offset: 0x0004718C
		public double ZSePort2DutFA
		{
			get
			{
				short num = (short)1173028864;
				num = (short)1812004556;
				short num2 = num;
				num = (short)1309146828;
				switch (num2 == num)
				{
				default:
					num = (short)1552220160;
					if (num == 0)
					{
					}
					num = (short)1568145409;
					if (num == 0)
					{
					}
					return this.double_13;
				}
			}
			set
			{
				short num = (short)1629814784;
				num = (short)1794462972;
				short num2 = num;
				num = (short)644568316;
				switch (num2 == num)
				{
				default:
					num = (short)2141192193;
					if (num == 0)
					{
					}
					num = (short)1634729984;
					if (num == 0)
					{
					}
					this.double_13 = value;
					return;
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00048FFC File Offset: 0x000471FC
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0004906C File Offset: 0x0004726C
		public double ZSePort4DutFA
		{
			get
			{
				short num = (short)766509056;
				num = (short)1293067977;
				short num2 = num;
				num = (short)780969673;
				switch (num2 == num)
				{
				default:
					num = (short)108920832;
					if (num == 0)
					{
					}
					num = (short)8257537;
					if (num == 0)
					{
					}
					return this.double_14;
				}
			}
			set
			{
				short num = (short)1949958144;
				num = (short)1080582938;
				short num2 = num;
				num = (short)875324186;
				switch (num2 == num)
				{
				default:
					num = (short)725876736;
					if (num == 0)
					{
					}
					num = (short)302710785;
					if (num == 0)
					{
					}
					this.double_14 = value;
					return;
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000490DC File Offset: 0x000472DC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0004914C File Offset: 0x0004734C
		public double ZSePort1DutFB
		{
			get
			{
				short num = (short)737738752;
				num = (short)677575350;
				short num2 = num;
				num = (short)1503197878;
				switch (num2 == num)
				{
				default:
					num = (short)2029322241;
					if (num == 0)
					{
					}
					num = (short)1319829504;
					if (num == 0)
					{
					}
					return this.double_15;
				}
			}
			set
			{
				short num = (short)583991296;
				num = (short)50883719;
				short num2 = num;
				num = (short)433024135;
				switch (num2 == num)
				{
				default:
					num = (short)2038038529;
					if (num == 0)
					{
					}
					num = (short)131858432;
					if (num == 0)
					{
					}
					this.double_15 = value;
					return;
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000491BC File Offset: 0x000473BC
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0004922C File Offset: 0x0004742C
		public double ZSePort3DutFB
		{
			get
			{
				short num = (short)900923392;
				num = (short)1363040955;
				short num2 = num;
				num = (short)1405835963;
				switch (num2 == num)
				{
				default:
					num = (short)1379794945;
					if (num == 0)
					{
					}
					num = (short)215154688;
					if (num == 0)
					{
					}
					return this.double_16;
				}
			}
			set
			{
				short num = (short)1568669696;
				num = (short)2069495809;
				if (num == 0)
				{
				}
				num = (short)1002111449;
				short num2 = num;
				num = (short)570294745;
				switch (num2 == num)
				{
				default:
					num = (short)2098069504;
					if (num == 0)
					{
					}
					this.double_16 = value;
					return;
				}
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0004929C File Offset: 0x0004749C
		public double Get_Default_MarkerPosition_FixtureZ0()
		{
			short num = (short)272498688;
			double result;
			for (;;)
			{
				double calculatedFixturelength = this.CalculatedFixturelength;
				result = calculatedFixturelength * 2.0;
				num = (short)1831337984;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)1707868161;
						if (num == 0)
						{
						}
						if (this.autoFixtureRemoval_0.IsOnePortCharacterization)
						{
							num = (short)188612609;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 1:
					{
						num = (short)954458870;
						short num3 = num;
						num = (short)2053563126;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return result;
						default:
							num = (short)395968512;
							if (num == 0)
							{
							}
							num = (short)1646198790;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						num = (short)1055784963;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.autoFixtureRemoval_0.Worker.Freqs != null)
						{
							num = (short)1698037764;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 4:
					{
						double[] freqs = this.autoFixtureRemoval_0.Worker.Freqs;
						GateTransformModeOption gatingTransformMode = this.autoFixtureRemoval_0.Worker.GatingTransformMode;
						result = OnePortCharGateStartStop.Get_S11fix_Default(freqs, calculatedFixturelength, gatingTransformMode).Item2;
						num = (short)585302021;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						return result;
					case 6:
						if (this.autoFixtureRemoval_0.Worker != null)
						{
							num = (short)1782513666;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00049430 File Offset: 0x00047630
		internal void method_0()
		{
			short num = (short)77725696;
			num = (short)671833546;
			short num2 = num;
			num = (short)1439522250;
			switch (num2 == num)
			{
			default:
				num = (short)1834024960;
				if (num == 0)
				{
				}
				num = (short)354156545;
				if (num == 0)
				{
				}
				this.GatingChanged = false;
				this.FixtureLengthChanged = false;
				this.autoFixtureRemoval_0.CharSettingsChanged();
				return;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000494B4 File Offset: 0x000476B4
		public double Get_Default_MarkerPosition_Gate()
		{
			short num = (short)1106509824;
			num = (short)1748303872;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_C6;
				case 1:
					break;
				case 2:
					num = (short)1038024708;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_115;
				case 4:
				{
					if (this.autoFixtureRemoval_0.Worker.Freqs == null)
					{
						num = (short)374276099;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)518225016;
					short num3 = num;
					num = (short)1053588600;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_A0;
					}
					goto Block_3;
				}
				case 5:
					if (this.autoFixtureRemoval_0.Worker != null)
					{
						num = (short)405471234;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_13B;
				default:
					goto IL_C6;
				}
				IL_A0:
				num = (short)1756233733;
				num2 = (int)((IntPtr)num);
				continue;
				IL_C6:
				if (!this.autoFixtureRemoval_0.IsOnePortCharacterization)
				{
					goto IL_104;
				}
				num = (short)1561329665;
				num2 = (int)((IntPtr)num);
			}
			Block_3:
			goto IL_128;
			IL_104:
			return this.CalculatedFixturelength * 2.0;
			IL_115:
			num = (short)546963457;
			if (num != 0)
			{
				goto IL_13B;
			}
			goto IL_13B;
			IL_128:
			num = (short)1311637504;
			if (num != 0)
			{
			}
			double[] freqs = this.autoFixtureRemoval_0.Worker.Freqs;
			double calculatedFixturelength = this.autoFixtureRemoval_0.CalculatedFixtureChars[this.FixtureName].CalculatedFixturelength;
			GateTransformModeOption gatingTransformMode = this.autoFixtureRemoval_0.Worker.GatingTransformMode;
			return OnePortCharGateStartStop.Get_S11fix_Default(freqs, calculatedFixturelength, gatingTransformMode).Item2;
			IL_13B:
			throw new Exception("Advanced gating position adjustment: frequencies unknown.");
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00049650 File Offset: 0x00047850
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x000496C0 File Offset: 0x000478C0
		public bool GatingChanged
		{
			[CompilerGenerated]
			get
			{
				short num = (short)214564864;
				num = (short)737693503;
				short num2 = num;
				num = (short)1391284031;
				switch (num2 == num)
				{
				default:
					num = (short)1355284480;
					if (num == 0)
					{
					}
					num = (short)728825857;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)540737536;
				num = (short)1994113610;
				short num2 = num;
				num = (short)1358152266;
				switch (num2 == num)
				{
				default:
					num = (short)2048458752;
					if (num == 0)
					{
					}
					num = (short)2082209793;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00049730 File Offset: 0x00047930
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x000497A0 File Offset: 0x000479A0
		public double GateStopA11
		{
			get
			{
				short num = (short)1933246464;
				num = (short)945538066;
				short num2 = num;
				num = (short)880329746;
				switch (num2 == num)
				{
				default:
					num = (short)736821249;
					if (num == 0)
					{
					}
					num = (short)324599808;
					if (num == 0)
					{
					}
					return this.double_17;
				}
			}
			set
			{
				short num = (short)2013003776;
				num = (short)1380962485;
				short num2 = num;
				num = (short)861786293;
				switch (num2 == num)
				{
				default:
					num = (short)1840119809;
					if (num == 0)
					{
					}
					num = (short)2073362432;
					if (num == 0)
					{
					}
					this.double_17 = value;
					return;
				}
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00049810 File Offset: 0x00047A10
		public double Get_Default_MarkerPosition_FixtureLength()
		{
			short num = (short)2048196608;
			num = (short)91725157;
			short num2 = num;
			num = (short)1249484133;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1652293633;
				if (num == 0)
				{
				}
				num = (short)81002496;
				if (num == 0)
				{
				}
				if (!this.autoFixtureRemoval_0.IsOnePortCharacterization)
				{
					return this.CalculatedFixturelength * 2.0;
				}
				break;
			}
			return this.autoFixtureRemoval_0.CalculatedFixtureChars[this.FixtureName].CalculatedFixturelength * 2.0;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000498BC File Offset: 0x00047ABC
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0004992C File Offset: 0x00047B2C
		public bool FixtureLengthChanged
		{
			[CompilerGenerated]
			get
			{
				short num = (short)351141888;
				num = (short)573850547;
				short num2 = num;
				num = (short)169231283;
				switch (num2 == num)
				{
				default:
					num = (short)376700929;
					if (num == 0)
					{
					}
					num = (short)1373175808;
					if (num == 0)
					{
					}
					return this.bool_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2142437376;
				num = (short)1590242497;
				short num2 = num;
				num = (short)494677185;
				switch (num2 == num)
				{
				default:
					num = (short)473563137;
					if (num == 0)
					{
					}
					num = (short)799539200;
					if (num == 0)
					{
					}
					this.bool_1 = value;
					return;
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0004999C File Offset: 0x00047B9C
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00049A0C File Offset: 0x00047C0C
		public double RotatedFixtureRoundtripLength
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1439694848;
				num = (short)1292040200;
				short num2 = num;
				num = (short)864483336;
				switch (num2 == num)
				{
				default:
					num = (short)1556545537;
					if (num == 0)
					{
					}
					num = (short)926547968;
					if (num == 0)
					{
					}
					return this.double_18;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2087518208;
				num = (short)1616459850;
				short num2 = num;
				num = (short)666122314;
				switch (num2 == num)
				{
				default:
					num = (short)267649024;
					if (num == 0)
					{
					}
					num = (short)183500801;
					if (num == 0)
					{
					}
					this.double_18 = value;
					return;
				}
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00049A7C File Offset: 0x00047C7C
		public ImpedanceProfile[] GetImpedanceProfileOfMeasuredStd()
		{
			short num = (short)504758272;
			num = (short)1826080686;
			short num2 = num;
			num = (short)1508493230;
			switch (num2 == num)
			{
			default:
				num = (short)529006592;
				if (num == 0)
				{
				}
				num = (short)1455751169;
				if (num == 0)
				{
				}
				return this.autoFixtureRemoval_0.Worker.Get_ImpedanceProfile_MeasuredStd(this.FixtureName);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00049AFC File Offset: 0x00047CFC
		public ImpedanceProfile[] GetImpedanceProfileOfMeasuredFixtureDut()
		{
			short num = (short)2131820544;
			num = (short)893834012;
			short num2 = num;
			num = (short)652202780;
			switch (num2 == num)
			{
			default:
				num = (short)531759104;
				if (num == 0)
				{
				}
				num = (short)2055667713;
				if (num == 0)
				{
				}
				return this.autoFixtureRemoval_0.Worker.Get_ImpedanceProfile_MeasuredFixtureDut(this.FixtureName);
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00049B7C File Offset: 0x00047D7C
		public ImpedanceProfile[] GetImpedanceProfileOfExtractedFixture(bool theFarEnd = false)
		{
			short num = (short)1074987008;
			num = (short)212331426;
			short num2 = num;
			num = (short)1278733218;
			switch (num2 == num)
			{
			default:
				num = (short)783286273;
				if (num == 0)
				{
				}
				num = (short)1846018048;
				if (num == 0)
				{
				}
				return this.autoFixtureRemoval_0.Worker.Get_ImpedanceProfile_ExtractedFixture(this.FixtureName, theFarEnd);
			}
		}

		// Token: 0x040000F4 RID: 244
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000F5 RID: 245
		private readonly FixtureNames fixtureName;

		// Token: 0x040000F6 RID: 246
		public double _calculatedFixturelength;

		// Token: 0x040000F7 RID: 247
		private double? nullable_0;

		// Token: 0x040000F8 RID: 248
		private double double_0 = 50.0;

		// Token: 0x040000F9 RID: 249
		private double double_1 = 100.0;

		// Token: 0x040000FA RID: 250
		private double double_2 = 25.0;

		// Token: 0x040000FB RID: 251
		private double double_3 = 50.0;

		// Token: 0x040000FC RID: 252
		private double double_4 = 50.0;

		// Token: 0x040000FD RID: 253
		private double double_5 = 100.0;

		// Token: 0x040000FE RID: 254
		private double double_6 = 100.0;

		// Token: 0x040000FF RID: 255
		private double double_7 = 25.0;

		// Token: 0x04000100 RID: 256
		private double double_8 = 25.0;

		// Token: 0x04000101 RID: 257
		private double double_9 = 50.0;

		// Token: 0x04000102 RID: 258
		private double double_10 = 50.0;

		// Token: 0x04000103 RID: 259
		private double double_11 = 50.0;

		// Token: 0x04000104 RID: 260
		private double double_12 = 50.0;

		// Token: 0x04000105 RID: 261
		private double double_13 = 50.0;

		// Token: 0x04000106 RID: 262
		private double double_14 = 50.0;

		// Token: 0x04000107 RID: 263
		private double double_15 = 50.0;

		// Token: 0x04000108 RID: 264
		private double double_16 = 50.0;

		// Token: 0x04000109 RID: 265
		public double Z_D1S2_FA_PortS2 = 50.0;

		// Token: 0x0400010A RID: 266
		public double Z_D1S4_FA_PortS4 = 50.0;

		// Token: 0x0400010B RID: 267
		public double Z_S1D2_FA_PortD2 = 100.0;

		// Token: 0x0400010C RID: 268
		public double Z_S3D2_FA_PortD2 = 100.0;

		// Token: 0x0400010D RID: 269
		public double Z_D1S2_FB_PortD1 = 100.0;

		// Token: 0x0400010E RID: 270
		public double Z_D1S4_FB_PortD1 = 100.0;

		// Token: 0x0400010F RID: 271
		public double Z_S1D2_FB_PortS1 = 50.0;

		// Token: 0x04000110 RID: 272
		public double Z_S3D2_FB_PortS3 = 50.0;

		// Token: 0x04000111 RID: 273
		public double Z_D1S2_FDUT_FA_PortS2 = 50.0;

		// Token: 0x04000112 RID: 274
		public double Z_D1S4_FDUT_FA_PortS4 = 50.0;

		// Token: 0x04000113 RID: 275
		public double Z_S1D2_FDUT_FA_PortD2 = 100.0;

		// Token: 0x04000114 RID: 276
		public double Z_S3D2_FDUT_FA_PortD2 = 100.0;

		// Token: 0x04000115 RID: 277
		public double Z_D1S2_FDUT_FB_PortD1 = 100.0;

		// Token: 0x04000116 RID: 278
		public double Z_D1S4_FDUT_FB_PortD1 = 100.0;

		// Token: 0x04000117 RID: 279
		public double Z_S1D2_FDUT_FB_PortS1 = 50.0;

		// Token: 0x04000118 RID: 280
		public double Z_S3D2_FDUT_FB_PortS3 = 50.0;

		// Token: 0x04000119 RID: 281
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400011A RID: 282
		private double double_17 = -2.0;

		// Token: 0x0400011B RID: 283
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400011C RID: 284
		[CompilerGenerated]
		private double double_18;
	}
}
