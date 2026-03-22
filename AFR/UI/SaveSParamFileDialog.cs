using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AFR.UI
{
	// Token: 0x020000DB RID: 219
	[ComVisible(false)]
	public class SaveSParamFileDialog
	{
		// Token: 0x06000E93 RID: 3731
		[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool GetSaveFileName(ref SaveSParamFileDialog.OPENFILENAME openfilename_0);

		// Token: 0x06000E94 RID: 3732
		[DllImport("Comdlg32.dll")]
		private static extern int CommDlgExtendedError();

		// Token: 0x06000E95 RID: 3733
		[DllImport("user32.dll")]
		private static extern bool SetWindowPos(int int_25, int int_26, int int_27, int int_28, int int_29, int int_30, uint uint_3);

		// Token: 0x06000E96 RID: 3734
		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(int int_25, ref SaveSParamFileDialog.RECT rect_0);

		// Token: 0x06000E97 RID: 3735
		[DllImport("user32.dll")]
		private static extern int GetParent(int int_25);

		// Token: 0x06000E98 RID: 3736
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern bool SetWindowText(int int_25, string string_5);

		// Token: 0x06000E99 RID: 3737
		[DllImport("user32.dll")]
		private static extern int SendMessage(int int_25, int int_26, int int_27, int int_28);

		// Token: 0x06000E9A RID: 3738
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern int SendMessage(int int_25, int int_26, int int_27, string string_5);

		// Token: 0x06000E9B RID: 3739
		[DllImport("user32.dll")]
		private static extern bool DestroyWindow(int int_25);

		// Token: 0x06000E9C RID: 3740
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern int GetDlgItem(int int_25, int int_26);

		// Token: 0x06000E9D RID: 3741
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern int CreateWindowEx(int int_25, string string_5, string string_6, uint uint_3, int int_26, int int_27, int int_28, int int_29, int int_30, int int_31, int int_32, int int_33);

		// Token: 0x06000E9E RID: 3742
		[DllImport("user32.dll")]
		private static extern bool ScreenToClient(int int_25, ref SaveSParamFileDialog.POINT point_0);

		// Token: 0x06000E9F RID: 3743 RVA: 0x000EB538 File Offset: 0x000E9738
		private int method_0(int int_25, int int_26, IntPtr intptr_0, IntPtr intptr_1)
		{
			short num = (short)1272381440;
			switch (num)
			{
			default:
			{
				num = (short)1900085259;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 1:
					case 7:
						return 0;
					case 2:
					{
						num = (short)1566365367;
						short num3 = num;
						num = (short)316462775;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_195;
						default:
						{
							num = (short)481492992;
							if (num == 0)
							{
							}
							Rectangle bounds = this.screen_0.Bounds;
							SaveSParamFileDialog.RECT rect = default(SaveSParamFileDialog.RECT);
							int parent = SaveSParamFileDialog.GetParent(int_25);
							SaveSParamFileDialog.GetWindowRect(parent, ref rect);
							int int_27 = (bounds.Right + bounds.Left - (rect.int_2 - rect.int_0)) / 2;
							int int_28 = (bounds.Bottom + bounds.Top - (rect.int_3 - rect.int_1)) / 2;
							SaveSParamFileDialog.SetWindowPos(parent, 0, int_27, int_28, rect.int_2 - rect.int_0, rect.int_3 - rect.int_1 + 32, 4U);
							int dlgItem = SaveSParamFileDialog.GetDlgItem(parent, 1089);
							SaveSParamFileDialog.RECT rect2 = default(SaveSParamFileDialog.RECT);
							SaveSParamFileDialog.GetWindowRect(dlgItem, ref rect2);
							SaveSParamFileDialog.POINT point = default(SaveSParamFileDialog.POINT);
							point.int_0 = rect2.int_0;
							point.int_1 = rect2.int_3;
							SaveSParamFileDialog.ScreenToClient(parent, ref point);
							int int_29 = SaveSParamFileDialog.CreateWindowEx(0, "STATIC", "sparamfmtlabel", 1342242816U, point.int_0, point.int_1 + 12, 200, 100, parent, 0, 0, 0);
							SaveSParamFileDialog.SetWindowText(int_29, "&Format:");
							int int_30 = SaveSParamFileDialog.SendMessage(dlgItem, 49, 0, 0);
							SaveSParamFileDialog.SendMessage(int_29, 48, int_30, 0);
							int dlgItem2 = SaveSParamFileDialog.GetDlgItem(parent, 1136);
							rect2 = default(SaveSParamFileDialog.RECT);
							SaveSParamFileDialog.GetWindowRect(dlgItem2, ref rect2);
							point = default(SaveSParamFileDialog.POINT);
							point.int_0 = rect2.int_0;
							point.int_1 = rect2.int_3;
							SaveSParamFileDialog.ScreenToClient(parent, ref point);
							SaveSParamFileDialog.POINT point2 = default(SaveSParamFileDialog.POINT);
							point2.int_0 = rect2.int_2;
							point2.int_1 = rect2.int_1;
							SaveSParamFileDialog.ScreenToClient(parent, ref point2);
							int int_31 = SaveSParamFileDialog.CreateWindowEx(0, "ComboBox", "sparamfmtcombobox", 1342243331U, point.int_0, point.int_1 + 8, point2.int_0 - point.int_0, 100, parent, 0, 0, 0);
							SaveSParamFileDialog.SendMessage(int_31, 48, int_30, 0);
							SaveSParamFileDialog.SendMessage(int_31, 323, 0, "Real/Imaginary");
							SaveSParamFileDialog.SendMessage(int_31, 323, 0, "LogMag/Angle (dB/deg)");
							SaveSParamFileDialog.SendMessage(int_31, 323, 0, "LinMag/Angle (unit/deg)");
							SaveSParamFileDialog.SendMessage(int_31, 334, this.int_2, 0);
							this.int_0 = int_29;
							this.int_1 = int_31;
							num = (short)1669988359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 3:
						SaveSParamFileDialog.DestroyWindow(this.int_1);
						num = (short)300744709;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.int_1 != 0)
						{
							goto IL_195;
						}
						goto IL_176;
					case 5:
						goto IL_176;
					case 6:
					{
						if (int_26 != 78)
						{
							num = (short)1121124353;
							if (num == 0)
							{
							}
							num = (short)1412562954;
							num2 = (int)((IntPtr)num);
							continue;
						}
						SaveSParamFileDialog.NMHDR nmhdr = (SaveSParamFileDialog.NMHDR)Marshal.PtrToStructure(intptr_1, typeof(SaveSParamFileDialog.NMHDR));
						this.int_2 = SaveSParamFileDialog.SendMessage(this.int_1, 327, 0, 0);
						num = (short)1917714433;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						if (this.int_0 != 0)
						{
							num = (short)1932263437;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					case 9:
						num = (short)14876678;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1925971980;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)463011840;
						break;
					case 12:
						if (int_26 == 272)
						{
							num = (short)1395785730;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					case 13:
						SaveSParamFileDialog.DestroyWindow(this.int_0);
						num = (short)92733440;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (int_26 != 2)
					{
						num = (short)338034697;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1956970500;
					num2 = (int)((IntPtr)num);
					continue;
					IL_176:
					num = (short)721682440;
					num2 = (int)((IntPtr)num);
					continue;
					IL_195:
					num = (short)86769667;
					num2 = (int)((IntPtr)num);
				}
				return 0;
			}
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x000EB9F8 File Offset: 0x000E9BF8
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x000EBA68 File Offset: 0x000E9C68
		public string Title
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1580531713;
				if (num == 0)
				{
				}
				num = (short)2008302639;
				short num2 = num;
				num = (short)1450722351;
				switch (num2 == num)
				{
				default:
					num = (short)1136721920;
					break;
				case true:
					break;
				}
				num = (short)151191552;
				if (num == 0)
				{
				}
				return this.string_4;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1285318847;
				short num2 = num;
				num = (short)1930258623;
				switch (num2 == num)
				{
				default:
					num = (short)1383661568;
					num = (short)107282432;
					if (num == 0)
					{
					}
					num = (short)755499009;
					if (num == 0)
					{
					}
					this.string_4 = value;
					return;
				}
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x000EBAD8 File Offset: 0x000E9CD8
		// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x000EBB48 File Offset: 0x000E9D48
		public string DefaultExt
		{
			get
			{
				short num = (short)1385365505;
				if (num == 0)
				{
				}
				num = (short)916677122;
				short num2 = num;
				num = (short)587096578;
				switch (num2 == num)
				{
				default:
					num = (short)734593024;
					break;
				case true:
					break;
				}
				num = (short)1042481152;
				if (num == 0)
				{
				}
				return this.string_1;
			}
			set
			{
				short num = (short)299827201;
				if (num == 0)
				{
				}
				num = (short)665162143;
				short num2 = num;
				num = (short)648778143;
				switch (num2 == num)
				{
				default:
					num = (short)928382976;
					break;
				case true:
					break;
				}
				num = (short)324403200;
				if (num == 0)
				{
				}
				this.string_1 = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x000EBBB8 File Offset: 0x000E9DB8
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x000EBC28 File Offset: 0x000E9E28
		public string Filter
		{
			get
			{
				short num = (short)1573752;
				short num2 = num;
				num = (short)638911352;
				switch (num2 == num)
				{
				default:
					num = (short)1071972352;
					num = (short)1743192064;
					if (num == 0)
					{
					}
					num = (short)1248919553;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			set
			{
				short num = (short)1167750915;
				short num2 = num;
				num = (short)1193441027;
				switch (num2 == num)
				{
				default:
					num = (short)196673536;
					num = (short)1882980352;
					if (num == 0)
					{
					}
					num = (short)555548673;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x000EBC98 File Offset: 0x000E9E98
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x000EBD08 File Offset: 0x000E9F08
		public string FileName
		{
			get
			{
				short num = (short)2018088542;
				short num2 = num;
				num = (short)421631582;
				switch (num2 == num)
				{
				default:
					num = (short)377356288;
					num = (short)1474887681;
					if (num == 0)
					{
					}
					num = (short)1701707776;
					if (num == 0)
					{
					}
					return this.string_3;
				}
			}
			set
			{
				short num = (short)218955777;
				if (num == 0)
				{
				}
				num = (short)680484834;
				short num2 = num;
				num = (short)190930914;
				switch (num2 == num)
				{
				default:
					num = (short)2144862208;
					break;
				case true:
					break;
				}
				num = (short)1656815616;
				if (num == 0)
				{
				}
				this.string_3 = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x000EBD78 File Offset: 0x000E9F78
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x000EBDE8 File Offset: 0x000E9FE8
		public string InitialDir
		{
			get
			{
				short num = (short)1742698878;
				short num2 = num;
				num = (short)1738176894;
				switch (num2 == num)
				{
				default:
					num = (short)431292416;
					num = (short)134938624;
					if (num == 0)
					{
					}
					num = (short)5636097;
					if (num == 0)
					{
					}
					return this.string_2;
				}
			}
			set
			{
				short num = (short)185964513;
				short num2 = num;
				num = (short)904894433;
				switch (num2 == num)
				{
				default:
					num = (short)134742016;
					num = (short)552206336;
					if (num == 0)
					{
					}
					num = (short)1427963905;
					if (num == 0)
					{
					}
					this.string_2 = value;
					return;
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x000EBE58 File Offset: 0x000EA058
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x000EBEC8 File Offset: 0x000EA0C8
		public int DataFormat
		{
			get
			{
				short num = (short)410124289;
				if (num == 0)
				{
				}
				num = (short)1211001922;
				short num2 = num;
				num = (short)804219970;
				switch (num2 == num)
				{
				default:
					num = (short)1944518656;
					break;
				case true:
					break;
				}
				num = (short)1855062016;
				if (num == 0)
				{
				}
				return this.int_2;
			}
			set
			{
				short num = (short)1736659251;
				short num2 = num;
				num = (short)1701400883;
				switch (num2 == num)
				{
				default:
					num = (short)933691392;
					num = (short)584843265;
					if (num == 0)
					{
					}
					num = (short)2118909952;
					if (num == 0)
					{
					}
					this.int_2 = value;
					return;
				}
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000EBF38 File Offset: 0x000EA138
		public DialogResult ShowDialog(IntPtr hwndOwner)
		{
			SaveSParamFileDialog.OPENFILENAME openfilename;
			short num;
			int num3;
			for (;;)
			{
				openfilename = default(SaveSParamFileDialog.OPENFILENAME);
				openfilename.int_0 = Marshal.SizeOf<SaveSParamFileDialog.OPENFILENAME>(openfilename);
				openfilename.string_0 = this.string_0.Replace('|', '\0') + "\0";
				openfilename.string_4 = this.string_2;
				openfilename.string_2 = this.string_3 + new string(' ', 512);
				openfilename.int_4 = openfilename.string_2.Length;
				openfilename.string_3 = Path.GetFileName(this.string_3) + new string(' ', 512);
				openfilename.int_5 = openfilename.string_3.Length;
				num = (short)187891718;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)654049280;
					switch (num2)
					{
					case 0:
						openfilename.int_0 -= 12;
						num = (short)1858076676;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num3 = SaveSParamFileDialog.CommDlgExtendedError();
						num = (short)1807482883;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (Environment.OSVersion.Platform != PlatformID.Win32NT)
						{
							num = (short)382861312;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 3:
						if (num3 != 0)
						{
							num = (short)892207112;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)39518213;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_E3;
					case 5:
						return DialogResult.Cancel;
					case 6:
						openfilename.string_5 = (string.IsNullOrWhiteSpace(this.Title) ? "Save File" : this.Title);
						openfilename.string_6 = this.string_1;
						openfilename.intptr_0 = hwndOwner;
						this.screen_0 = Screen.FromHandle(hwndOwner);
						openfilename.int_6 = 591908;
						openfilename.ofnhookProcDelegate_0 = new SaveSParamFileDialog.OFNHookProcDelegate(this.method_0);
						num = (short)1411121154;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (!SaveSParamFileDialog.GetSaveFileName(ref openfilename))
						{
							num = (short)87818241;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1249443841;
						if (num == 0)
						{
						}
						num = (short)238126515;
						short num4 = num;
						num = (short)503154099;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_2;
					}
					case 8:
						goto IL_27D;
					}
					break;
					IL_E3:
					num = (short)1604190215;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)807993344;
			if (num != 0)
			{
			}
			this.string_3 = openfilename.string_2;
			return DialogResult.OK;
			IL_27D:
			throw new ApplicationException("Couldn't show file open dialog - " + num3.ToString());
		}

		// Token: 0x04000646 RID: 1606
		private int int_0;

		// Token: 0x04000647 RID: 1607
		private int int_1;

		// Token: 0x04000648 RID: 1608
		private string string_0 = "";

		// Token: 0x04000649 RID: 1609
		private string string_1 = "";

		// Token: 0x0400064A RID: 1610
		private string string_2 = "";

		// Token: 0x0400064B RID: 1611
		private string string_3 = "";

		// Token: 0x0400064C RID: 1612
		private int int_2;

		// Token: 0x0400064D RID: 1613
		private Screen screen_0;

		// Token: 0x0400064E RID: 1614
		private const int int_3 = 32;

		// Token: 0x0400064F RID: 1615
		private const int int_4 = 524288;

		// Token: 0x04000650 RID: 1616
		private const int int_5 = 4096;

		// Token: 0x04000651 RID: 1617
		private const int int_6 = 4;

		// Token: 0x04000652 RID: 1618
		private const int int_7 = 8192;

		// Token: 0x04000653 RID: 1619
		private const int int_8 = 65536;

		// Token: 0x04000654 RID: 1620
		private const int int_9 = 2;

		// Token: 0x04000655 RID: 1621
		private const int int_10 = 2048;

		// Token: 0x04000656 RID: 1622
		private const int int_11 = 1;

		// Token: 0x04000657 RID: 1623
		private const int int_12 = 2;

		// Token: 0x04000658 RID: 1624
		private const int int_13 = 4;

		// Token: 0x04000659 RID: 1625
		private const int int_14 = 272;

		// Token: 0x0400065A RID: 1626
		private const int int_15 = 2;

		// Token: 0x0400065B RID: 1627
		private const int int_16 = 48;

		// Token: 0x0400065C RID: 1628
		private const int int_17 = 49;

		// Token: 0x0400065D RID: 1629
		private const int int_18 = 3;

		// Token: 0x0400065E RID: 1630
		private const int int_19 = 512;

		// Token: 0x0400065F RID: 1631
		private const int int_20 = 323;

		// Token: 0x04000660 RID: 1632
		private const int int_21 = 334;

		// Token: 0x04000661 RID: 1633
		private const int int_22 = 327;

		// Token: 0x04000662 RID: 1634
		private const uint uint_0 = 268435456U;

		// Token: 0x04000663 RID: 1635
		private const uint uint_1 = 1073741824U;

		// Token: 0x04000664 RID: 1636
		private const uint uint_2 = 65536U;

		// Token: 0x04000665 RID: 1637
		private const int int_23 = -606;

		// Token: 0x04000666 RID: 1638
		private const int int_24 = 78;

		// Token: 0x04000667 RID: 1639
		[CompilerGenerated]
		private string string_4;

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x06000EAF RID: 3759
		private delegate int OFNHookProcDelegate(int int_0, int int_1, IntPtr intptr_0, IntPtr intptr_1);

		// Token: 0x020000DD RID: 221
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct OPENFILENAME
		{
			// Token: 0x04000668 RID: 1640
			public int int_0;

			// Token: 0x04000669 RID: 1641
			public IntPtr intptr_0;

			// Token: 0x0400066A RID: 1642
			public int int_1;

			// Token: 0x0400066B RID: 1643
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_0;

			// Token: 0x0400066C RID: 1644
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_1;

			// Token: 0x0400066D RID: 1645
			public int int_2;

			// Token: 0x0400066E RID: 1646
			public int int_3;

			// Token: 0x0400066F RID: 1647
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_2;

			// Token: 0x04000670 RID: 1648
			public int int_4;

			// Token: 0x04000671 RID: 1649
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_3;

			// Token: 0x04000672 RID: 1650
			public int int_5;

			// Token: 0x04000673 RID: 1651
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_4;

			// Token: 0x04000674 RID: 1652
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_5;

			// Token: 0x04000675 RID: 1653
			public int int_6;

			// Token: 0x04000676 RID: 1654
			public short short_0;

			// Token: 0x04000677 RID: 1655
			public short short_1;

			// Token: 0x04000678 RID: 1656
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_6;

			// Token: 0x04000679 RID: 1657
			public int int_7;

			// Token: 0x0400067A RID: 1658
			public SaveSParamFileDialog.OFNHookProcDelegate ofnhookProcDelegate_0;

			// Token: 0x0400067B RID: 1659
			[MarshalAs(UnmanagedType.LPTStr)]
			public string string_7;

			// Token: 0x0400067C RID: 1660
			public int int_8;

			// Token: 0x0400067D RID: 1661
			public int int_9;

			// Token: 0x0400067E RID: 1662
			public int int_10;
		}

		// Token: 0x020000DE RID: 222
		private struct RECT
		{
			// Token: 0x0400067F RID: 1663
			public int int_0;

			// Token: 0x04000680 RID: 1664
			public int int_1;

			// Token: 0x04000681 RID: 1665
			public int int_2;

			// Token: 0x04000682 RID: 1666
			public int int_3;
		}

		// Token: 0x020000DF RID: 223
		private struct POINT
		{
			// Token: 0x04000683 RID: 1667
			public int int_0;

			// Token: 0x04000684 RID: 1668
			public int int_1;
		}

		// Token: 0x020000E0 RID: 224
		private struct NMHDR
		{
			// Token: 0x04000685 RID: 1669
			public IntPtr intptr_0;

			// Token: 0x04000686 RID: 1670
			public IntPtr intptr_1;

			// Token: 0x04000687 RID: 1671
			public int int_0;
		}
	}
}
