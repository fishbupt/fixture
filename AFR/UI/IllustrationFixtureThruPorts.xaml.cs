using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000D5 RID: 213
	public partial class IllustrationFixtureThruPorts : UserControl
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public IllustrationFixtureThruPorts(int left1Id, int left2Id, int right1Id, int right2Id)
		{
			this.InitializeComponent();
			this.left1Id = left1Id;
			this.left2Id = left2Id;
			this.right1Id = right1Id;
			this.right2Id = right2Id;
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x000E2D40 File Offset: 0x000E0F40
		public int ComboBoxLeft1ID
		{
			get
			{
				short num = (short)1270580363;
				short num2 = num;
				num = (short)655000715;
				switch (num2 == num)
				{
				default:
					num = (short)944439297;
					if (num == 0)
					{
					}
					num = (short)288686080;
					num = (short)2098528256;
					if (num == 0)
					{
					}
					return this.left1Id;
				}
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x000E2DB0 File Offset: 0x000E0FB0
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x000E2E20 File Offset: 0x000E1020
		public int ComboBoxLeft2ID
		{
			get
			{
				short num = (short)1636423830;
				short num2 = num;
				num = (short)1895684246;
				switch (num2 == num)
				{
				default:
					num = (short)260177921;
					if (num == 0)
					{
					}
					num = (short)1455357952;
					num = (short)134938624;
					if (num == 0)
					{
					}
					return this.left2Id;
				}
			}
			set
			{
				short num = (short)2019702359;
				short num2 = num;
				num = (short)76297815;
				switch (num2 == num)
				{
				default:
					num = (short)1558249472;
					if (num == 0)
					{
					}
					num = (short)1635713024;
					num = (short)304742401;
					if (num == 0)
					{
					}
					this.left2Id = value;
					return;
				}
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x000E2E90 File Offset: 0x000E1090
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x000E2F00 File Offset: 0x000E1100
		public int ComboBoxRight1ID
		{
			get
			{
				short num = (short)1197345722;
				short num2 = num;
				num = (short)1569196986;
				switch (num2 == num)
				{
				default:
					num = (short)1449525249;
					if (num == 0)
					{
					}
					num = (short)1998520320;
					num = (short)209059840;
					if (num == 0)
					{
					}
					return this.right1Id;
				}
			}
			set
			{
				short num = (short)533565188;
				short num2 = num;
				num = (short)1397460740;
				switch (num2 == num)
				{
				default:
					num = (short)757071873;
					if (num == 0)
					{
					}
					num = (short)879427584;
					num = (short)412614656;
					if (num == 0)
					{
					}
					this.right1Id = value;
					return;
				}
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x000E2F70 File Offset: 0x000E1170
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x000E2FE0 File Offset: 0x000E11E0
		public int ComboBoxRight2ID
		{
			get
			{
				short num = (short)982882521;
				short num2 = num;
				num = (short)2099550425;
				switch (num2 == num)
				{
				default:
					num = (short)1121320961;
					if (num == 0)
					{
					}
					num = (short)669319168;
					num = (short)881983488;
					if (num == 0)
					{
					}
					return this.right2Id;
				}
			}
			set
			{
				short num = (short)1133711114;
				short num2 = num;
				num = (short)202247946;
				switch (num2 == num)
				{
				default:
					num = (short)135200769;
					if (num == 0)
					{
					}
					num = (short)1620115456;
					num = (short)1144848384;
					if (num == 0)
					{
					}
					this.right2Id = value;
					return;
				}
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x000E3050 File Offset: 0x000E1250
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x000E30C0 File Offset: 0x000E12C0
		public bool IsTwoPorts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1044381697;
				if (num == 0)
				{
				}
				num = (short)402591683;
				short num2 = num;
				num = (short)2026966979;
				switch (num2 == num)
				{
				default:
					num = (short)46333952;
					num = (short)2094137344;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1955973067;
				short num2 = num;
				num = (short)176015307;
				switch (num2 == num)
				{
				default:
					num = (short)2012020737;
					if (num == 0)
					{
					}
					num = (short)813367296;
					num = (short)659881984;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x000E3130 File Offset: 0x000E1330
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x000E31A0 File Offset: 0x000E13A0
		public bool IsOnePort
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1101719329;
				short num2 = num;
				num = (short)2011752225;
				switch (num2 == num)
				{
				default:
					num = (short)589430784;
					if (num == 0)
					{
					}
					num = (short)1903493120;
					num = (short)255721473;
					if (num == 0)
					{
					}
					return this.bool_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1932270554;
				short num2 = num;
				num = (short)1783503834;
				switch (num2 == num)
				{
				default:
					num = (short)1933508609;
					if (num == 0)
					{
					}
					num = (short)627638272;
					num = (short)1111752704;
					if (num == 0)
					{
					}
					this.bool_1 = value;
					return;
				}
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x000E3210 File Offset: 0x000E1410
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x000E3280 File Offset: 0x000E1480
		public int NumOfPorts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1587478519;
				short num2 = num;
				num = (short)903086071;
				switch (num2 == num)
				{
				default:
					num = (short)1278803969;
					if (num == 0)
					{
					}
					num = (short)152764416;
					num = (short)584450048;
					if (num == 0)
					{
					}
					return this.int_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1553470409;
				short num2 = num;
				num = (short)1550390217;
				switch (num2 == num)
				{
				default:
					num = (short)1172176897;
					if (num == 0)
					{
					}
					num = (short)2002714624;
					num = (short)1823080448;
					if (num == 0)
					{
					}
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000E32F0 File Offset: 0x000E14F0
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x000E3360 File Offset: 0x000E1560
		public bool CorrectMatch
		{
			[CompilerGenerated]
			get
			{
				short num = (short)631417177;
				short num2 = num;
				num = (short)1829153113;
				switch (num2 == num)
				{
				default:
					num = (short)130875392;
					if (num == 0)
					{
					}
					num = (short)1347354624;
					num = (short)1069613057;
					if (num == 0)
					{
					}
					return this.bool_2;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)437870119;
				short num2 = num;
				num = (short)1359896103;
				switch (num2 == num)
				{
				default:
					num = (short)1064239105;
					if (num == 0)
					{
					}
					num = (short)815136768;
					num = (short)324337664;
					if (num == 0)
					{
					}
					this.bool_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000E33D0 File Offset: 0x000E15D0
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x000E3440 File Offset: 0x000E1640
		public bool CorrectLength
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2063473366;
				short num2 = num;
				num = (short)1485183702;
				switch (num2 == num)
				{
				default:
					num = (short)1947926529;
					if (num == 0)
					{
					}
					num = (short)455540736;
					num = (short)437714944;
					if (num == 0)
					{
					}
					return this.bool_3;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)58343270;
				short num2 = num;
				num = (short)926433126;
				switch (num2 == num)
				{
				default:
					num = (short)1711865856;
					if (num == 0)
					{
					}
					num = (short)90963968;
					num = (short)890699777;
					if (num == 0)
					{
					}
					this.bool_3 = value;
					return;
				}
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x000E34B0 File Offset: 0x000E16B0
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x000E3520 File Offset: 0x000E1720
		public FixtureNames fixtureAName
		{
			[CompilerGenerated]
			get
			{
				short num = (short)890175489;
				if (num == 0)
				{
				}
				num = (short)1842473849;
				short num2 = num;
				num = (short)72739705;
				switch (num2 == num)
				{
				default:
					num = (short)1704460288;
					num = (short)1177550848;
					if (num == 0)
					{
					}
					return this.fixtureNames_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)805396475;
				short num2 = num;
				num = (short)206528507;
				switch (num2 == num)
				{
				default:
					num = (short)1152647169;
					if (num == 0)
					{
					}
					num = (short)1969094656;
					num = (short)444858368;
					if (num == 0)
					{
					}
					this.fixtureNames_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x000E3590 File Offset: 0x000E1790
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x000E3600 File Offset: 0x000E1800
		public FixtureNames fixtureBName
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1670493063;
				short num2 = num;
				num = (short)2141369223;
				switch (num2 == num)
				{
				default:
					num = (short)1741422593;
					if (num == 0)
					{
					}
					num = (short)170655744;
					num = (short)207552512;
					if (num == 0)
					{
					}
					return this.fixtureNames_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1698501859;
				short num2 = num;
				num = (short)1740575971;
				switch (num2 == num)
				{
				default:
					num = (short)1371406337;
					if (num == 0)
					{
					}
					num = (short)347209728;
					num = (short)2130706432;
					if (num == 0)
					{
					}
					this.fixtureNames_1 = value;
					return;
				}
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000E3670 File Offset: 0x000E1870
		public void bindingComboBoxSource(int[] portsAr)
		{
			short num;
			for (;;)
			{
				this.comboBox_0.ItemsSource = portsAr;
				num = (short)2118844417;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.IsTwoPorts)
						{
							num = (short)138805250;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_53;
					case 1:
						if (!this.IsTwoPorts)
						{
							num = (short)1054736388;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_06;
					case 2:
						this.comboBox_3.ItemsSource = portsAr;
						num = (short)704905219;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_53;
					case 4:
						num = (short)2057764864;
						goto IL_31;
					case 5:
						goto IL_06;
					}
					break;
					IL_06:
					this.comboBox_2.ItemsSource = portsAr;
					num = (short)575078400;
					num2 = (int)((IntPtr)num);
					continue;
					IL_31:
					this.comboBox_1.ItemsSource = portsAr;
					num = (short)1278148613;
					num2 = (int)((IntPtr)num);
					continue;
					IL_53:
					num = (short)651353669;
					short num3 = num;
					num = (short)1713561157;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_31;
					}
					goto Block_1;
				}
			}
			Block_1:
			num = (short)920322049;
			if (num == 0)
			{
			}
			num = (short)1684209664;
			if (num == 0)
			{
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x000E37BC File Offset: 0x000E19BC
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x000E3830 File Offset: 0x000E1A30
		public int ComboBoxLefte1Index
		{
			get
			{
				short num = (short)1014622016;
				short num2 = num;
				num = (short)1522591552;
				switch (num2 == num)
				{
				default:
					num = (short)87818240;
					if (num == 0)
					{
					}
					num = (short)711393281;
					if (num == 0)
					{
					}
					num = (short)1672085504;
					return this.comboBox_0.SelectedIndex;
				}
			}
			set
			{
				short num = (short)191037442;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_98;
					case 2:
					{
						num = (short)2015289204;
						short num3 = num;
						num = (short)795336564;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_98;
						default:
							num = (short)1067188224;
							if (num == 0)
							{
							}
							num = (short)600637441;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					num = (short)1160052736;
					if (value < this.comboBox_0.Items.Count)
					{
						num = (short)22937601;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_98:
					this.comboBox_0.SelectedIndex = value;
					num = (short)1712783360;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x000E3908 File Offset: 0x000E1B08
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x000E397C File Offset: 0x000E1B7C
		public int ComboBoxLefte2Index
		{
			get
			{
				short num = (short)213000530;
				short num2 = num;
				num = (short)606478674;
				switch (num2 == num)
				{
				default:
					num = (short)611385345;
					if (num == 0)
					{
					}
					num = (short)1798045696;
					if (num == 0)
					{
					}
					num = (short)1243938816;
					return this.comboBox_1.SelectedIndex;
				}
			}
			set
			{
				short num = (short)1862467586;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_98;
					case 2:
					{
						num = (short)2136632439;
						short num3 = num;
						num = (short)290155639;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_98;
						default:
							num = (short)1092681729;
							if (num == 0)
							{
							}
							num = (short)475725824;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					num = (short)97583104;
					if (value < this.comboBox_1.Items.Count)
					{
						num = (short)1927348225;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_98:
					this.comboBox_1.SelectedIndex = value;
					num = (short)1081278464;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x000E3A54 File Offset: 0x000E1C54
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x000E3AC8 File Offset: 0x000E1CC8
		public int ComboBoxRight1Index
		{
			get
			{
				short num = (short)1734191659;
				short num2 = num;
				num = (short)2115152427;
				switch (num2 == num)
				{
				default:
					num = (short)524615681;
					if (num == 0)
					{
					}
					num = (short)849805312;
					if (num == 0)
					{
					}
					num = (short)156958720;
					return this.comboBox_2.SelectedIndex;
				}
			}
			set
			{
				short num = (short)1572208642;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_98;
					case 2:
					{
						num = (short)1749659216;
						short num3 = num;
						num = (short)1003204176;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_98;
						default:
							num = (short)2134769664;
							if (num == 0)
							{
							}
							num = (short)1717698561;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					num = (short)99876864;
					if (value < this.comboBox_2.Items.Count)
					{
						num = (short)888537089;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_98:
					this.comboBox_2.SelectedIndex = value;
					num = (short)185597952;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x000E3BA0 File Offset: 0x000E1DA0
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x000E3C14 File Offset: 0x000E1E14
		public int ComboBoxRight2Index
		{
			get
			{
				short num = (short)2090390734;
				short num2 = num;
				num = (short)1055249614;
				switch (num2 == num)
				{
				default:
					num = (short)1931804673;
					if (num == 0)
					{
					}
					num = (short)1996226560;
					if (num == 0)
					{
					}
					num = (short)82509824;
					return this.comboBox_3.SelectedIndex;
				}
			}
			set
			{
				short num = (short)315490306;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_B8;
					case 1:
						goto IL_87;
					case 2:
					{
						num = (short)225175928;
						short num3 = num;
						num = (short)1333717368;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_87;
						default:
							num = (short)1331691520;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					}
					if (value < this.comboBox_3.Items.Count)
					{
						num = (short)1588199424;
						num = (short)2146762753;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_87:
					this.comboBox_3.SelectedIndex = value;
					num = (short)1406926848;
					num2 = (int)((IntPtr)num);
				}
				IL_B8:
				num = (short)226033665;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x000E3CEC File Offset: 0x000E1EEC
		public int ComboBoxLeft1SelectedNum
		{
			get
			{
				short num = (short)738512878;
				short num2 = num;
				num = (short)1384239086;
				switch (num2 == num)
				{
				default:
				{
					num = (short)1874395137;
					if (num == 0)
					{
					}
					num = (short)1418264576;
					if (num == 0)
					{
					}
					num = (short)700317696;
					int result = -1;
					int.TryParse(this.comboBox_0.Text, out result);
					return result;
				}
				}
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000E3D6C File Offset: 0x000E1F6C
		public int ComboBoxLeft2SelectedNum
		{
			get
			{
				short num = (short)1607555032;
				short num2 = num;
				num = (short)603019224;
				switch (num2 == num)
				{
				default:
				{
					num = (short)658964481;
					if (num == 0)
					{
					}
					num = (short)798818304;
					if (num == 0)
					{
					}
					num = (short)213385216;
					int result = -1;
					int.TryParse(this.comboBox_1.Text, out result);
					return result;
				}
				}
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x000E3DEC File Offset: 0x000E1FEC
		public int ComboBoxRight1SelectedNum
		{
			get
			{
				short num = (short)911704372;
				short num2 = num;
				num = (short)1533116724;
				switch (num2 == num)
				{
				default:
				{
					num = (short)392560640;
					if (num == 0)
					{
					}
					num = (short)1818689537;
					if (num == 0)
					{
					}
					num = (short)129695744;
					int result = -1;
					int.TryParse(this.comboBox_2.Text, out result);
					return result;
				}
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x000E3E6C File Offset: 0x000E206C
		public int ComboBoxRight2SelectedNum
		{
			get
			{
				short num = (short)1094261158;
				short num2 = num;
				num = (short)1015224742;
				switch (num2 == num)
				{
				default:
				{
					num = (short)161611777;
					if (num == 0)
					{
					}
					num = (short)1827995648;
					if (num == 0)
					{
					}
					num = (short)2121203712;
					int result = -1;
					int.TryParse(this.comboBox_3.Text, out result);
					return result;
				}
				}
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000E3EEC File Offset: 0x000E20EC
		public void update()
		{
			short num = (short)50593795;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_F6;
				case 1:
					this.comboBox_1.Visibility = Visibility.Collapsed;
					this.comboBox_3.Visibility = Visibility.Collapsed;
					num = (short)1807941632;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_FF;
				}
				if (this.IsTwoPorts)
				{
					num = (short)226099201;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)702949957;
					short num3 = num;
					num = (short)641870405;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_FF;
					default:
						num = (short)1487273985;
						if (num == 0)
						{
						}
						num = (short)1764425728;
						if (num == 0)
						{
						}
						this.comboBox_1.Visibility = Visibility.Visible;
						this.comboBox_3.Visibility = Visibility.Visible;
						num = (short)1229848578;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
			}
			IL_F6:
			num = (short)1683816448;
			IL_FF:
			this.illustrationFixturedDut_0.IsSingleEnded = this.IsTwoPorts;
			this.illustrationFixturedDut_0.IsOnePort = this.IsOnePort;
			this.illustrationFixturedDut_0.CorrectMatch = this.CorrectMatch;
			this.illustrationFixturedDut_0.CorrectLength = this.CorrectLength;
			this.illustrationFixturedDut_0.FixtureAName = this.fixtureAName;
			this.illustrationFixturedDut_0.FixtureBName = this.fixtureBName;
			this.illustrationFixturedDut_0.Update();
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000E406C File Offset: 0x000E226C
		private void comboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)957087744;
			switch (num)
			{
			default:
			{
				num = (short)137887761;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)511115264;
						num = (short)418054147;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)967770118;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					case 7:
					case 13:
					case 15:
					case 20:
						num = (short)1482162184;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						int arg = -1;
						num = (short)470941716;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						return;
					case 5:
					{
						ComboBox comboBox;
						if (comboBox == null)
						{
							num = (short)872087568;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string name = comboBox.Name;
						num = (short)1807417353;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						string name;
						if (!(name == "comboBoxRight2"))
						{
							num = (short)834011136;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int arg = this.right2Id;
						num = (short)912982023;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						ComboBox comboBox;
						int num3;
						if (int.TryParse(comboBox.Text, out num3))
						{
							num = (short)2048589834;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 9:
					{
						string name;
						if (!(name == "comboBoxLeft1"))
						{
							num = (short)1541931022;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int arg = this.left1Id;
						num = (short)2058878989;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						int arg;
						ComboBox comboBox;
						int num3;
						this.comboBoxSelectionChanged(arg, num3 - 1, comboBox.SelectedIndex);
						num = (short)337707012;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						num = (short)569442323;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						return;
					case 14:
					{
						num = (short)843088241;
						short num4 = num;
						num = (short)1306165617;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)234618880;
							if (num == 0)
							{
							}
							num = (short)188481554;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 16:
						return;
					case 17:
						goto IL_CE;
					case 18:
					{
						string name;
						if (!(name == "comboBoxLeft2"))
						{
							num = (short)484179979;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int arg = this.left2Id;
						break;
					}
					case 19:
					{
						string name;
						if (!(name == "comboBoxRight1"))
						{
							num = (short)1197932545;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int arg = this.right1Id;
						num = (short)337903631;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_CE;
					}
					num = (short)970063874;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CE:
					if (this.comboBoxSelectionChanged == null)
					{
						num = (short)254214145;
						if (num == 0)
						{
						}
						num = (short)590544908;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						ComboBox comboBox = sender as ComboBox;
						num = (short)515637253;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x000E4440 File Offset: 0x000E2640
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		internal Delegate method_0(Type type_0, string string_0)
		{
			short num = (short)1904191883;
			short num2 = num;
			num = (short)716941707;
			switch (num2 == num)
			{
			default:
				num = (short)1613103104;
				if (num == 0)
				{
				}
				num = (short)935526401;
				if (num == 0)
				{
				}
				num = (short)1369636864;
				return Delegate.CreateDelegate(type_0, this, string_0);
			}
		}

		// Token: 0x040005D6 RID: 1494
		public Action<int, int, int> comboBoxSelectionChanged;

		// Token: 0x040005D7 RID: 1495
		private int left1Id = -1;

		// Token: 0x040005D8 RID: 1496
		private int left2Id = -1;

		// Token: 0x040005D9 RID: 1497
		private int right1Id = -1;

		// Token: 0x040005DA RID: 1498
		private int right2Id = -1;

		// Token: 0x040005DB RID: 1499
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040005DC RID: 1500
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x040005DD RID: 1501
		[CompilerGenerated]
		private int int_0;

		// Token: 0x040005DE RID: 1502
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x040005DF RID: 1503
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x040005E0 RID: 1504
		[CompilerGenerated]
		private FixtureNames fixtureNames_0;

		// Token: 0x040005E1 RID: 1505
		[CompilerGenerated]
		private FixtureNames fixtureNames_1;
	}
}
