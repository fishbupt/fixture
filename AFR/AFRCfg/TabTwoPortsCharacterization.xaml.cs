using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using AFR;

namespace AFRCfg
{
	// Token: 0x0200001C RID: 28
	public partial class TabTwoPortsCharacterization : UserControl
	{
		// Token: 0x06000198 RID: 408 RVA: 0x000022BF File Offset: 0x000004BF
		public TabTwoPortsCharacterization()
		{
			base.DataContext = this.twoPortsCharSettings_0;
			this.InitializeComponent();
			this.method_0();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0002BEE4 File Offset: 0x0002A0E4
		private void method_0()
		{
			short num = (short)1933180928;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_6A;
				case 1:
				{
					num = (short)656867329;
					if (num == 0)
					{
					}
					num = (short)1081589075;
					short num3 = num;
					num = (short)1719057747;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_57;
					}
					goto Block_1;
				}
				case 2:
					goto IL_B2;
				default:
					goto IL_6A;
				}
				IL_57:
				num = (short)1183514626;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6A:
				if (!this.bool_0)
				{
					goto IL_57;
				}
				num = (short)1711472641;
				num2 = (int)((IntPtr)num);
			}
			Block_1:
			num = (short)1710358528;
			num = (short)1708916736;
			if (num == 0)
			{
			}
			return;
			IL_B2:
			try
			{
				for (;;)
				{
					this.bool_0 = true;
					AdvancedTwoPortsThruCharacterization twoPortsCharacterization = UserSettings.Instance.Tweaks.TwoPortsCharacterization;
					this.twoPortsCharSettings_0.GateAlgorithm = twoPortsCharacterization.GateAlgorithm;
					GatingAlgorithm gateAlgorithm = this.twoPortsCharSettings_0.GateAlgorithm;
					num = (short)1537998853;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1983840263;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						case 3:
						case 7:
							this.checkBox_0.IsChecked = new bool?(twoPortsCharacterization.Apply2ndGatingS22);
							this.checkBox_1.IsChecked = new bool?(twoPortsCharacterization.IntegrityEnforcement);
							this.checkBox_2.IsChecked = new bool?(twoPortsCharacterization.PassivityEnforcement);
							this.checkBox_3.IsChecked = new bool?(twoPortsCharacterization.ReciprocityEnforcement);
							this.textBox_0.Text = twoPortsCharacterization.ReciprocityTolerance.ToString();
							this.checkBox_4.IsChecked = new bool?(twoPortsCharacterization.RecallEnforcedFDut);
							num = (short)1650065414;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							num = (short)57475076;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							if (gateAlgorithm != GatingAlgorithm.const_1)
							{
								num = (short)1751056384;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.radioButton_1.IsChecked = new bool?(true);
							num = (short)103546881;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							if (gateAlgorithm != GatingAlgorithm.plts)
							{
								num = (short)833421314;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.radioButton_0.IsChecked = new bool?(true);
							num = (short)2059141123;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_25F;
						}
						break;
					}
				}
				IL_25F:;
			}
			finally
			{
				this.bool_0 = false;
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0002C178 File Offset: 0x0002A378
		private void RadioButton_GatingAlgorithm_PLTS_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)323555645;
			short num2 = num;
			num = (short)267587901;
			switch (num2 == num)
			{
			default:
				num = (short)742195200;
				break;
			case true:
				break;
			}
			num = (short)1561329665;
			if (num == 0)
			{
			}
			num = (short)837746688;
			if (num == 0)
			{
			}
			this.twoPortsCharSettings_0.GateAlgorithm = GatingAlgorithm.plts;
			this.method_1();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0002C1F4 File Offset: 0x0002A3F4
		private void RadioButton_GatingAlgorithm_PNA_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)769037816;
			short num2 = num;
			num = (short)846697976;
			switch (num2 == num)
			{
			default:
				num = (short)1730412544;
				break;
			case true:
				break;
			}
			num = (short)1881538560;
			if (num == 0)
			{
			}
			num = (short)1814495233;
			if (num == 0)
			{
			}
			this.twoPortsCharSettings_0.GateAlgorithm = GatingAlgorithm.const_1;
			this.method_1();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0002C270 File Offset: 0x0002A470
		private void method_1()
		{
			short num = (short)2096564494;
			short num2 = num;
			num = (short)562301198;
			switch (num2 == num)
			{
			default:
				num = (short)553058304;
				break;
			case true:
				break;
			}
			num = (short)1883176961;
			if (num == 0)
			{
			}
			num = (short)448135168;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0002C2DC File Offset: 0x0002A4DC
		private void Button_Reset_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)90436614;
			short num2 = num;
			num = (short)1990063110;
			switch (num2 == num)
			{
			default:
				num = (short)596246528;
				break;
			case true:
				break;
			}
			num = (short)1056243712;
			if (num == 0)
			{
			}
			num = (short)262537217;
			if (num == 0)
			{
			}
			UserSettings instance = UserSettings.Instance;
			instance.Tweaks.TwoPortsCharacterization.Reset();
			instance.Flush();
			this.method_0();
			this.method_2();
			MessageBox.Show("Current tab(2 Ports Char. (Using 2X Thru)) has been reseted! \n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0002C37C File Offset: 0x0002A57C
		private void Button_Apply_Click(object sender, RoutedEventArgs e)
		{
			string text;
			short num;
			for (;;)
			{
				text = this.twoPortsCharSettings_0.Validate();
				if (!(text != string.Empty))
				{
					goto IL_7D;
				}
				num = (short)1106519959;
				short num2 = num;
				num = (short)188688279;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4A;
				}
			}
			IL_4A:
			num = (short)1315635200;
			num = (short)1546911744;
			if (num == 0)
			{
			}
			num = (short)1367670785;
			if (num == 0)
			{
			}
			MessageBox.Show(text);
			return;
			IL_7D:
			this.method_2();
			MessageBox.Show("Current tab(2 Ports Char. (Using 2X Thru))'s changes have been saved! \n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0002C41C File Offset: 0x0002A61C
		private void Button_Exit_Click(object sender, RoutedEventArgs e)
		{
			string text;
			short num;
			for (;;)
			{
				text = this.twoPortsCharSettings_0.Validate();
				if (!(text != string.Empty))
				{
					goto IL_7D;
				}
				num = (short)2057193582;
				short num2 = num;
				num = (short)729892974;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_4A;
				}
			}
			IL_4A:
			num = (short)1188560896;
			num = (short)1520173057;
			if (num == 0)
			{
			}
			num = (short)1591148544;
			if (num == 0)
			{
			}
			MessageBox.Show(text);
			return;
			IL_7D:
			this.method_2();
			Window.GetWindow(this).Close();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0002C4B8 File Offset: 0x0002A6B8
		private void method_2()
		{
			short num = (short)541917185;
			if (num == 0)
			{
			}
			num = (short)1863974912;
			num = (short)1056082854;
			short num2 = num;
			num = (short)563055526;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1951531008;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				AdvancedTwoPortsThruCharacterization twoPortsCharacterization = instance.Tweaks.TwoPortsCharacterization;
				twoPortsCharacterization.GateAlgorithm = this.twoPortsCharSettings_0.GateAlgorithm;
				twoPortsCharacterization.Apply2ndGatingS22 = this.checkBox_0.IsChecked.GetValueOrDefault();
				twoPortsCharacterization.IntegrityEnforcement = this.checkBox_1.IsChecked.GetValueOrDefault();
				twoPortsCharacterization.PassivityEnforcement = this.checkBox_2.IsChecked.GetValueOrDefault();
				twoPortsCharacterization.ReciprocityEnforcement = this.checkBox_3.IsChecked.GetValueOrDefault();
				twoPortsCharacterization.RecallEnforcedFDut = this.checkBox_4.IsChecked.GetValueOrDefault();
				float reciprocityTolerance = 0.01f;
				if (float.TryParse(this.textBox_0.Text, out reciprocityTolerance))
				{
					twoPortsCharacterization.ReciprocityTolerance = reciprocityTolerance;
				}
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x04000076 RID: 118
		private readonly TwoPortsCharSettings twoPortsCharSettings_0 = new TwoPortsCharSettings();

		// Token: 0x04000077 RID: 119
		private bool bool_0;
	}
}
