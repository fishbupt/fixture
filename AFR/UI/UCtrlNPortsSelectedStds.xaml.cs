using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E6 RID: 230
	public partial class UCtrlNPortsSelectedStds : UserControl
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x0000287E File Offset: 0x00000A7E
		public UCtrlNPortsSelectedStds(AutoFixtureRemoval autoFixtureRemoval_1, int multiportIndex = -1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
			this.MultiPortIndex = multiportIndex;
			this.InitializeComponent();
			this.UpdateGUI();
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000F3480 File Offset: 0x000F1680
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x000F34F0 File Offset: 0x000F16F0
		public int MultiPortIndex
		{
			get
			{
				short num = (short)348083668;
				short num2 = num;
				num = (short)744445396;
				switch (num2 == num)
				{
				default:
					num = (short)840171521;
					if (num == 0)
					{
					}
					num = (short)1622999040;
					if (num == 0)
					{
					}
					num = (short)1969487872;
					return this.int_0;
				}
			}
			set
			{
				short num = (short)1605959681;
				if (num == 0)
				{
				}
				num = (short)1640501687;
				short num2 = num;
				num = (short)2005930423;
				switch (num2 == num)
				{
				default:
					num = (short)255852544;
					if (num == 0)
					{
					}
					num = (short)1249574912;
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x000F3560 File Offset: 0x000F1760
		public void UpdateGUI()
		{
			short num = (short)1183275050;
			short num2 = num;
			num = (short)922048554;
			switch (num2 == num)
			{
			default:
				num = (short)786104321;
				if (num == 0)
				{
				}
				num = (short)791019520;
				if (num == 0)
				{
				}
				num = (short)319422464;
				this.method_0();
				this.method_1();
				this.method_2();
				return;
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x000F35DC File Offset: 0x000F17DC
		private void method_0()
		{
			short num = (short)2063794177;
			if (num == 0)
			{
			}
			num = (short)964110872;
			short num2 = num;
			num = (short)1149905432;
			switch (num2 == num)
			{
			default:
				num = (short)730726400;
				if (num == 0)
				{
				}
				num = (short)1969356800;
				this.textBlock_0.Text = string.Format("Group {0}", this.MultiPortIndex);
				this.illustration2XThru_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
				this.illustration2XThru_0.CorrectMatch = this.autoFixtureRemoval_0.CorrectMatch;
				this.illustration2XThru_0.CorrectLength = this.autoFixtureRemoval_0.CorrectLength;
				this.illustration2XThru_0.IsZeroThru = this.autoFixtureRemoval_0.IsUserSetZeroThruBetweenLeftRightFixtures;
				this.illustration2XThru_0.IsAAPrime = this.autoFixtureRemoval_0.UseStdSecond2XThru;
				this.illustration2XThru_0.MultiPortIndex = this.MultiPortIndex;
				this.illustration2XThru_0.Update();
				this.illustrationFixtureBTB_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
				this.illustrationFixtureBTB_0.CorrectMatch = this.autoFixtureRemoval_0.CorrectMatch;
				this.illustrationFixtureBTB_0.CorrectLength = this.autoFixtureRemoval_0.CorrectLength;
				this.illustrationFixtureBTB_0.IsZeroThru = this.autoFixtureRemoval_0.IsUserSetZeroThruBetweenLeftRightFixtures;
				this.illustrationFixtureBTB_0.MultiPortIndex = this.MultiPortIndex;
				this.illustrationFixtureBTB_0.Update();
				this.illustrationFixtureA_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
				this.illustrationFixtureA_0.Update();
				this.illustrationFixtureB_0.IsSingleEnded = this.autoFixtureRemoval_0.IsSingleEnded;
				this.illustrationFixtureB_0.CorrectMatch = this.autoFixtureRemoval_0.CorrectMatch;
				this.illustrationFixtureB_0.CorrectLength = this.autoFixtureRemoval_0.CorrectLength;
				this.illustrationFixtureB_0.Update();
				return;
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000F37D4 File Offset: 0x000F19D4
		private void method_1()
		{
			for (;;)
			{
				this.checkBox_1.Visibility = Visibility.Collapsed;
				short num = (short)1307574274;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.autoFixtureRemoval_0.UseStdSecond2XThru = true;
						this.checkBox_1.IsChecked = new bool?(true);
						this.checkBox_1.Visibility = Visibility.Visible;
						num = (short)1719533580;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.checkBox_1.Visibility == Visibility.Visible)
						{
							num = (short)542965771;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_48;
					case 2:
						if (this.autoFixtureRemoval_0.ThruTypeBetweenLeftRightFixtures != ThruTypesBetweenFixtures.UnknownThruUseDut)
						{
							num = (short)637861892;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F;
					case 3:
						if (this.autoFixtureRemoval_0.CorrectLength)
						{
							num = (short)2105737216;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8F;
					case 4:
						num = (short)1422721027;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						this.checkBox_4.IsChecked = new bool?(this.autoFixtureRemoval_0.UseStdOpenFixtureB);
						this.checkBox_5.IsChecked = new bool?(this.autoFixtureRemoval_0.UseStdShortFixtureB);
						goto IL_148;
					case 6:
						return;
					case 7:
						goto IL_1B8;
					case 8:
						this.checkBox_2.IsChecked = new bool?(this.autoFixtureRemoval_0.UseStdOpenFixtureA);
						this.checkBox_3.IsChecked = new bool?(this.autoFixtureRemoval_0.UseStdShortFixtureA);
						num = (short)108068871;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)521404417;
						if (num == 0)
						{
						}
						if (this.stackPanel_1.Visibility == Visibility.Visible)
						{
							num = (short)1679556616;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1B8;
					case 10:
						if (this.stackPanel_2.Visibility == Visibility.Visible)
						{
							num = (short)1729232901;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 11:
					{
						num = (short)211016055;
						short num3 = num;
						num = (short)1483856247;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_148;
						default:
							num = (short)1957167104;
							if (num == 0)
							{
							}
							this.checkBox_1.IsChecked = new bool?(this.autoFixtureRemoval_0.UseStdSecond2XThru);
							num = (short)554958863;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						goto IL_8F;
					case 13:
						this.checkBox_0.IsChecked = new bool?(this.autoFixtureRemoval_0.IsUseStdNPortsFixture);
						num = (short)1637416974;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_29;
					case 15:
						num = (short)269811712;
						goto IL_48;
					case 16:
						if (this.checkBox_0.Visibility == Visibility.Visible)
						{
							num = (short)1632894989;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_29;
					}
					break;
					IL_29:
					num = (short)762052609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_48:
					num = (short)228786185;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8F:
					this.stackPanel_3.Visibility = Visibility.Collapsed;
					this.stackPanel_0.Visibility = Visibility.Collapsed;
					this.checkBox_1.IsEnabled = false;
					this.checkBox_0.IsEnabled = false;
					num = (short)301924368;
					num2 = (int)((IntPtr)num);
					continue;
					IL_148:
					num = (short)2105475078;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B8:
					num = (short)843776010;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x000F3B5C File Offset: 0x000F1D5C
		private void method_2()
		{
			short num;
			for (;;)
			{
				this.stackPanel_3.Visibility = Visibility.Visible;
				num = (short)695664640;
				num = (short)737869824;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.autoFixtureRemoval_0.UseStd2XThru)
						{
							num = (short)1428422663;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.stackPanel_3.Visibility = Visibility.Collapsed;
						num = (short)1630076934;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.autoFixtureRemoval_0.UseStdSecond2XThru)
						{
							num = (short)757006338;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
					{
						num = (short)756734668;
						short num3 = num;
						num = (short)1728764620;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_42;
						}
						goto Block_3;
					}
					case 3:
						if (this.autoFixtureRemoval_0.IsUserSetZeroThruBetweenLeftRightFixtures)
						{
							num = (short)1196687365;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						num = (short)109248513;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_42;
					case 6:
						return;
					case 7:
						num = (short)2130247683;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this.autoFixtureRemoval_0.CorrectLength)
						{
							num = (short)1152974852;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1AC;
					}
					break;
					IL_42:
					num = (short)66519041;
					if (num == 0)
					{
					}
					num = (short)1259143176;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			num = (short)1608908800;
			if (num == 0)
			{
			}
			this.stackPanel_3.Visibility = Visibility.Collapsed;
			return;
			IL_1AC:
			this.stackPanel_3.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x000F3DB0 File Offset: 0x000F1FB0
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal Delegate method_3(Type type_0, string string_0)
		{
			short num = (short)532744052;
			short num2 = num;
			num = (short)1080297332;
			switch (num2 == num)
			{
			default:
				num = (short)1533411329;
				if (num == 0)
				{
				}
				num = (short)1930887168;
				if (num == 0)
				{
				}
				num = (short)103809024;
				return Delegate.CreateDelegate(type_0, this, string_0);
			}
		}

		// Token: 0x040006EB RID: 1771
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040006EC RID: 1772
		private int int_0 = -1;
	}
}
