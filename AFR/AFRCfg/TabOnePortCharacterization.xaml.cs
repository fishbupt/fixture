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
	// Token: 0x0200001A RID: 26
	public partial class TabOnePortCharacterization : UserControl
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00002294 File Offset: 0x00000494
		public TabOnePortCharacterization()
		{
			base.DataContext = this.onePortCharSettings_0;
			this.InitializeComponent();
			this.method_0();
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00029D1C File Offset: 0x00027F1C
		private void method_0()
		{
			short num = (short)659554305;
			if (num == 0)
			{
			}
			num = (short)1079967744;
			switch (num)
			{
			default:
			{
				num = (short)904921089;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_84;
					case 2:
						goto IL_308;
					}
					if (this.bool_0)
					{
						num = (short)1022361602;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)41418752;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_84:
				try
				{
					for (;;)
					{
						this.bool_0 = true;
						UserSettings instance = UserSettings.Instance;
						this.onePortCharSettings_0.SpikeTolerantParameter = instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter;
						OnePortCharacterizationGating gating = instance.Tweaks.OnePortCharacterization.Gating;
						this.onePortCharSettings_0.Mode = gating.Mode;
						this.onePortCharSettings_0.N = gating.N;
						this.onePortCharSettings_0.Position1 = gating.Position1;
						this.onePortCharSettings_0.Position2 = gating.Position2;
						OnePortCharacterizationInsertionLossFitting ilfitting = instance.Tweaks.OnePortCharacterization.ILFitting;
						this.onePortCharSettings_0.LowFreqFitStart = ilfitting.LowFreqs.Begin;
						this.onePortCharSettings_0.LowFreqFitStop = ilfitting.LowFreqs.End;
						this.onePortCharSettings_0.LowFreqMergePt = ilfitting.LowFreqs.MergePoint;
						this.onePortCharSettings_0.LowFreqMergeSpan = ilfitting.LowFreqs.MergeSpan;
						this.onePortCharSettings_0.HighFreqFitStart = ilfitting.HighFreqs.Begin;
						this.onePortCharSettings_0.HighFreqFitStop = ilfitting.HighFreqs.End;
						this.onePortCharSettings_0.HighFreqMergePt = ilfitting.HighFreqs.MergePoint;
						this.onePortCharSettings_0.HighFreqMergeSpan = ilfitting.HighFreqs.MergeSpan;
						OnePortAfrGatingPositionMode mode = this.onePortCharSettings_0.Mode;
						num = (short)183959554;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_2B5;
							case 1:
								goto IL_2F9;
							case 2:
								switch (mode)
								{
								case OnePortAfrGatingPositionMode.normal:
									this.radioButton_1.IsChecked = new bool?(true);
									num = (short)1800536067;
									num2 = (int)((IntPtr)num);
									continue;
								case OnePortAfrGatingPositionMode.minimum:
									this.radioButton_0.IsChecked = new bool?(true);
									num = (short)2117926913;
									num2 = (int)((IntPtr)num);
									continue;
								case OnePortAfrGatingPositionMode.custom:
									this.radioButton_2.IsChecked = new bool?(true);
									num = (short)2044002304;
									num2 = (int)((IntPtr)num);
									continue;
								default:
									num = (short)2081816580;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							case 3:
								goto IL_2FB;
							case 4:
								num = (short)1394212869;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
								goto IL_2FD;
							}
							break;
						}
					}
					IL_2B5:
					num = (short)613197982;
					short num3 = num;
					num = (short)292202654;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_2FD:
						break;
					default:
						num = (short)792330240;
						if (num == 0)
						{
						}
						break;
					}
					IL_2F9:
					IL_2FB:;
				}
				finally
				{
					this.bool_0 = false;
				}
				return;
				IL_308:
				num = (short)1410400256;
				return;
			}
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0002A058 File Offset: 0x00028258
		private void RadioButton_Minimum_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)340262913;
			if (num == 0)
			{
			}
			num = (short)670040064;
			num = (short)215989079;
			short num2 = num;
			num = (short)1080933207;
			switch (num2 == num)
			{
			default:
				num = (short)1656225792;
				if (num == 0)
				{
				}
				this.onePortCharSettings_0.Mode = OnePortAfrGatingPositionMode.minimum;
				this.method_1();
				return;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0002A0D4 File Offset: 0x000282D4
		private void RadioButton_Normal_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)319879030;
			short num2 = num;
			num = (short)1201534838;
			switch (num2 == num)
			{
			default:
				num = (short)1817575424;
				break;
			case true:
				break;
			}
			num = (short)1581252608;
			if (num == 0)
			{
			}
			num = (short)1972305921;
			if (num == 0)
			{
			}
			this.onePortCharSettings_0.Mode = OnePortAfrGatingPositionMode.normal;
			this.method_1();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0002A150 File Offset: 0x00028350
		private void RadioButton_Custom_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1612447745;
			if (num == 0)
			{
			}
			num = (short)690094080;
			num = (short)763029704;
			short num2 = num;
			num = (short)1167059144;
			switch (num2 == num)
			{
			default:
				num = (short)1814626304;
				if (num == 0)
				{
				}
				this.onePortCharSettings_0.Mode = OnePortAfrGatingPositionMode.custom;
				this.method_1();
				return;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0002A1CC File Offset: 0x000283CC
		private void method_1()
		{
			this.groupBox_0.Visibility = Visibility.Hidden;
			this.groupBox_1.Visibility = Visibility.Hidden;
			this.groupBox_2.Visibility = Visibility.Hidden;
			switch (this.onePortCharSettings_0.Mode)
			{
			case OnePortAfrGatingPositionMode.normal:
			{
				short num = (short)1051000833;
				if (num == 0)
				{
				}
				num = (short)497352704;
				this.groupBox_1.Visibility = Visibility.Visible;
				return;
			}
			case OnePortAfrGatingPositionMode.minimum:
				this.groupBox_0.Visibility = Visibility.Visible;
				return;
			case OnePortAfrGatingPositionMode.custom:
			{
				short num = (short)1440648931;
				short num2 = num;
				num = (short)1332514531;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)252051456;
					if (num == 0)
					{
					}
					this.groupBox_2.Visibility = Visibility.Visible;
					return;
				}
				break;
			}
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0002A2A4 File Offset: 0x000284A4
		private void Button_Reset_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)543508139;
			short num2 = num;
			num = (short)608585387;
			switch (num2 == num)
			{
			default:
				num = (short)292749312;
				break;
			case true:
				break;
			}
			num = (short)1288437761;
			if (num == 0)
			{
			}
			num = (short)2123563008;
			if (num == 0)
			{
			}
			UserSettings instance = UserSettings.Instance;
			instance.Tweaks.OnePortCharacterization.Reset();
			instance.Flush();
			this.method_0();
			this.method_2();
			MessageBox.Show("Current tab(1 Port Char. (Using OPEN/SHORT only)) has been reseted!\n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0002A344 File Offset: 0x00028544
		private void Button_Apply_Click(object sender, RoutedEventArgs e)
		{
			string text = this.onePortCharSettings_0.Validate();
			if (text != string.Empty)
			{
				short num = (short)1785659392;
				num = (short)1210253313;
				if (num == 0)
				{
				}
				num = (short)1698445942;
				short num2 = num;
				num = (short)1724791414;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1558118400;
					if (num == 0)
					{
					}
					MessageBox.Show(text);
					return;
				}
			}
			this.method_2();
			MessageBox.Show("Current tab(1 Port Char. (Using OPEN/SHORT only))'s changes have been saved!\n The changes will take effect once a reload or remeasurement is carried out..", "Information:");
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0002A3E4 File Offset: 0x000285E4
		private void Button_Exit_Click(object sender, RoutedEventArgs e)
		{
			string text = this.onePortCharSettings_0.Validate();
			if (text != string.Empty)
			{
				short num = (short)1964572672;
				num = (short)441481997;
				short num2 = num;
				num = (short)1204452109;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1764622337;
					if (num == 0)
					{
					}
					num = (short)230883328;
					if (num == 0)
					{
					}
					MessageBox.Show(text);
					return;
				}
			}
			this.method_2();
			Window.GetWindow(this).Close();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0002A480 File Offset: 0x00028680
		private void method_2()
		{
			short num = (short)902814936;
			short num2 = num;
			num = (short)1734401240;
			switch (num2 == num)
			{
			default:
				num = (short)493027328;
				break;
			case true:
				break;
			}
			num = (short)521601024;
			if (num == 0)
			{
			}
			num = (short)1859584001;
			if (num == 0)
			{
			}
			UserSettings instance = UserSettings.Instance;
			instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter = this.onePortCharSettings_0.SpikeTolerantParameter;
			OnePortCharacterizationGating gating = instance.Tweaks.OnePortCharacterization.Gating;
			gating.Mode = this.onePortCharSettings_0.Mode;
			if (this.onePortCharSettings_0.Mode == OnePortAfrGatingPositionMode.minimum)
			{
				gating.N = this.onePortCharSettings_0.N;
			}
			if (this.onePortCharSettings_0.Mode == OnePortAfrGatingPositionMode.custom)
			{
				gating.Position1 = this.onePortCharSettings_0.Position1;
				gating.Position2 = this.onePortCharSettings_0.Position2;
			}
			OnePortCharacterizationInsertionLossFitting ilfitting = instance.Tweaks.OnePortCharacterization.ILFitting;
			ilfitting.LowFreqs.Begin = this.onePortCharSettings_0.LowFreqFitStart;
			ilfitting.LowFreqs.End = this.onePortCharSettings_0.LowFreqFitStop;
			ilfitting.LowFreqs.MergePoint = this.onePortCharSettings_0.LowFreqMergePt;
			ilfitting.LowFreqs.MergeSpan = this.onePortCharSettings_0.LowFreqMergeSpan;
			ilfitting.HighFreqs.Begin = this.onePortCharSettings_0.HighFreqFitStart;
			ilfitting.HighFreqs.End = this.onePortCharSettings_0.HighFreqFitStop;
			ilfitting.HighFreqs.MergePoint = this.onePortCharSettings_0.HighFreqMergePt;
			ilfitting.HighFreqs.MergeSpan = this.onePortCharSettings_0.HighFreqMergeSpan;
			instance.Flush();
			UserSettings.Instance.SyncAdvSettings();
		}

		// Token: 0x0400005F RID: 95
		private readonly OnePortCharSettings onePortCharSettings_0 = new OnePortCharSettings();

		// Token: 0x04000060 RID: 96
		private bool bool_0;
	}
}
