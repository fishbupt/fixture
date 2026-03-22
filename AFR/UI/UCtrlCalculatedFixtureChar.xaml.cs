using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000E2 RID: 226
	[ComVisible(false)]
	public partial class UCtrlCalculatedFixtureChar : UserControl
	{
		// Token: 0x06000ECB RID: 3787 RVA: 0x0000280A File Offset: 0x00000A0A
		public UCtrlCalculatedFixtureChar()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000ED714 File Offset: 0x000EB914
		private void TextBox_KeyDown_LenT(object sender, KeyEventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)1197539330;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_87;
					case 1:
						return;
					case 3:
						num = (short)2025259009;
						if (num == 0)
						{
						}
						if (e.Key != Key.Return)
						{
							num = (short)221446145;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					}
					if (!base.IsInitialized)
					{
						num = (short)1365049344;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)863502339;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_87:
				num = (short)137560064;
				num = (short)1677172715;
				short num3 = num;
				num = (short)1903927275;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_C1;
				}
			}
			IL_C1:
			num = (short)1995243520;
			if (num == 0)
			{
			}
			return;
			IL_D4:
			this.InFixtureThruLengthChanged();
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000ED7FC File Offset: 0x000EB9FC
		private void TextBox_LostFocus_LenT(object sender, RoutedEventArgs e)
		{
			if (!base.IsInitialized)
			{
				short num = (short)1646240025;
				short num2 = num;
				num = (short)1349624089;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_65;
				case 1:
					break;
				default:
					num = (short)1242103808;
					break;
				}
				num = (short)1014366208;
				if (num == 0)
				{
				}
				num = (short)177537025;
				if (num == 0)
				{
				}
				return;
			}
			IL_65:
			this.InFixtureThruLengthChanged();
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000ED874 File Offset: 0x000EBA74
		private void InFixtureThruLengthChanged()
		{
			short num;
			for (;;)
			{
				double calculatedThruLengthBetweenLeftRightFixtures = 0.0;
				string text = this.textboxLenT.Text;
				num = (short)1659699203;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1852178433;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						calculatedThruLengthBetweenLeftRightFixtures = 0.0;
						num = (short)1395851268;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						num = (short)680591360;
						try
						{
							calculatedThruLengthBetweenLeftRightFixtures = double.Parse(text);
							goto IL_DD;
						}
						catch
						{
							MessageBox.Show("Invalid input for Thru length, please input a real number.", "AFR Calculated Fixture Characteristics", MessageBoxButton.OK, MessageBoxImage.Hand);
							this.Update_Data_Length();
							return;
						}
						goto IL_79;
					case 2:
						goto IL_79;
					case 3:
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)260112384;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)334626817;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_DD;
					}
					break;
					IL_DD:
					this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures = calculatedThruLengthBetweenLeftRightFixtures;
					this.theAFR.CalculatedThruLengthBetweenLeftRightFixturesChanged();
					this.Update_Data_Length();
					num = (short)891551746;
					num2 = (int)((IntPtr)num);
					continue;
					IL_79:
					num = (short)241555146;
					short num3 = num;
					num = (short)1072682698;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_DD;
					}
					goto Block_3;
				}
			}
			Block_3:
			num = (short)1663500288;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000ED9F0 File Offset: 0x000EBBF0
		private void TextBox_KeyDown_LenA(object sender, KeyEventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)2011496450;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_76;
					case 1:
						return;
					case 3:
						if (e.Key != Key.Return)
						{
							num = (short)2067922945;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					}
					if (!base.IsInitialized)
					{
						num = (short)1435697152;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1404960771;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_76:
				num = (short)1449551771;
				short num3 = num;
				num = (short)1902208923;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				case 1:
					goto IL_B0;
				}
				break;
			}
			num = (short)1291976704;
			IL_B0:
			num = (short)1649541121;
			if (num == 0)
			{
			}
			num = (short)250150912;
			if (num == 0)
			{
			}
			return;
			IL_D4:
			this.FixtureA_Length_Changed();
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000EDAD8 File Offset: 0x000EBCD8
		private void TextBox_LostFocus_LenA(object sender, RoutedEventArgs e)
		{
			if (!base.IsInitialized)
			{
				short num = (short)508496203;
				short num2 = num;
				num = (short)412158283;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_65;
				case 1:
					break;
				default:
					num = (short)1513947136;
					break;
				}
				num = (short)2106982400;
				if (num == 0)
				{
				}
				num = (short)226623489;
				if (num == 0)
				{
				}
				return;
			}
			IL_65:
			this.FixtureA_Length_Changed();
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000EDB50 File Offset: 0x000EBD50
		private void FixtureA_Length_Changed()
		{
			short num = (short)585236480;
			switch (num)
			{
			}
			string messageBoxText;
			string caption;
			for (;;)
			{
				num = (short)401552166;
				short num2 = num;
				num = (short)1616786214;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_1DE;
				}
				num = (short)431226880;
				if (num == 0)
				{
				}
				num = (short)1439170561;
				if (num == 0)
				{
				}
				messageBoxText = string.Format("Invalid input for {0} length, please input a real number.", this.FixtureAChars.FixtureName.ToDisplayName());
				caption = "AFR Calculated Fixture Characteristics";
				string text = this.textboxLenA.Text;
				num = (short)1848442885;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (this.FixtureBChars != null)
						{
							num = (short)2047410178;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_147;
					case 1:
						goto IL_147;
					case 2:
						this.FixtureBChars.FixtureLengthChanged = true;
						num = (short)1679425537;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_1DE;
					case 4:
						return;
					case 5:
					{
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)225902595;
							num3 = (int)((IntPtr)num);
							continue;
						}
						double editedFixtureLength = 0.0;
						num = (short)1530527750;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						double editedFixtureLength;
						try
						{
							editedFixtureLength = double.Parse(text);
						}
						catch
						{
							MessageBox.Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.Hand);
							this.Update_Data_Length();
							return;
						}
						this.FixtureAChars.EditedFixtureLength = editedFixtureLength;
						this.theAFR.CalculatedFixtureALengthChanged(this.FixtureAChars.FixtureName);
						this.FixtureAChars.FixtureLengthChanged = true;
						num = (short)2027749376;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_147:
					this.Update_Data_Length();
					num = (short)1954873344;
					num = (short)1190854660;
					num3 = (int)((IntPtr)num);
				}
			}
			return;
			IL_1DE:
			MessageBox.Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.Hand);
			this.Update_Data_Length();
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000EDD5C File Offset: 0x000EBF5C
		private void TextBox_KeyDown_LenB(object sender, KeyEventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)1844445186;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_76;
					case 1:
						return;
					case 3:
						if (e.Key != Key.Return)
						{
							num = (short)1993801729;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					}
					if (!base.IsInitialized)
					{
						num = (short)1524105216;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)940048387;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_76:
				num = (short)1427010894;
				short num3 = num;
				num = (short)306410830;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				case 1:
					goto IL_B0;
				}
				break;
			}
			num = (short)1336999936;
			IL_B0:
			num = (short)641138689;
			if (num == 0)
			{
			}
			num = (short)640090112;
			if (num == 0)
			{
			}
			return;
			IL_D4:
			this.FixtureB_Length_Changed();
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000EDE44 File Offset: 0x000EC044
		private void TextBox_LostFocus_LenB(object sender, RoutedEventArgs e)
		{
			if (!base.IsInitialized)
			{
				short num = (short)521852297;
				short num2 = num;
				num = (short)575591817;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_65;
				case 1:
					break;
				default:
					num = (short)204144640;
					break;
				}
				num = (short)1231224832;
				if (num == 0)
				{
				}
				num = (short)314179585;
				if (num == 0)
				{
				}
				return;
			}
			IL_65:
			this.FixtureB_Length_Changed();
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000EDEBC File Offset: 0x000EC0BC
		private void FixtureB_Length_Changed()
		{
			short num = (short)714604544;
			switch (num)
			{
			}
			string messageBoxText;
			string caption;
			for (;;)
			{
				messageBoxText = "Invalid input for Fixture B length, please input a real number.";
				num = (short)1481375748;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
					case 15:
						this.Update_Data_Length();
						num = (short)2131951617;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
						num = (short)1520631809;
						if (num == 0)
						{
						}
						messageBoxText = string.Format("Invalid input for {0} length, please input a real number.", this.FixtureBChars.FixtureName.ToDisplayName());
						num = (short)354615310;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						this.FixtureAChars.FixtureLengthChanged = true;
						num = (short)1304363020;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.FixtureBChars != null)
						{
							num = (short)1276772354;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1797455878;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						double editedFixtureLength;
						this.FixtureAChars.EditedFixtureLength = editedFixtureLength;
						this.FixtureAChars.FixtureLengthChanged = true;
						this.theAFR.CalculatedFixtureALengthChanged(this.FixtureAChars.FixtureName);
						num = (short)1038417935;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (this.theAFR.IsFixtureAAprimeCase)
						{
							num = (short)558497802;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_7E;
					case 7:
						if (this.FixtureAChars != null)
						{
							num = (short)979632131;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A7;
					case 8:
					{
						num = (short)1379317189;
						short num3 = num;
						num = (short)904377797;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_BD;
						default:
							num = (short)1245052928;
							if (num == 0)
							{
							}
							try
							{
								double editedFixtureLength = double.Parse(text);
							}
							catch
							{
								MessageBox.Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.Hand);
								this.Update_Data_Length();
								return;
							}
							num = (short)1034878987;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 9:
						goto IL_349;
					case 10:
						messageBoxText = "Invalid input for Fixture A' length, please input a real number.";
						num = (short)549978125;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (this.theAFR.IsFixtureAAprimeCase)
						{
							num = (short)338886661;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1235222528;
						double editedFixtureLength;
						this.FixtureBChars.EditedFixtureLength = editedFixtureLength;
						this.FixtureBChars.FixtureLengthChanged = true;
						num = (short)418775047;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_A7;
					case 13:
					case 14:
						goto IL_7E;
					case 16:
					{
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)1703018505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double editedFixtureLength = 0.0;
						num = (short)1665400840;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_7E:
					caption = "AFR Calculated Fixture Characteristics";
					text = this.textboxLenB.Text;
					num = (short)993525776;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD:
					num = (short)1263665152;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A7:
					this.theAFR.CalculatedFixtureBLengthChanged(this.FixtureBChars.FixtureName);
					goto IL_BD;
				}
			}
			return;
			IL_349:
			MessageBox.Show(messageBoxText, caption, MessageBoxButton.OK, MessageBoxImage.Hand);
			this.Update_Data_Length();
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x000EE2A4 File Offset: 0x000EC4A4
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x000EE234 File Offset: 0x000EC434
		public AutoFixtureRemoval theAFR
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)426057987;
				short num2 = num;
				num = (short)1392976131;
				switch (num2 == num)
				{
				default:
					num = (short)2025193472;
					break;
				case true:
					break;
				}
				num = (short)1442381825;
				if (num == 0)
				{
				}
				num = (short)1627324416;
				if (num == 0)
				{
				}
				return this.<theAFR>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)57011191;
				short num2 = num;
				num = (short)1051061239;
				switch (num2 == num)
				{
				default:
					num = (short)1219428352;
					break;
				case true:
					break;
				}
				num = (short)1454505985;
				if (num == 0)
				{
				}
				num = (short)1374617600;
				if (num == 0)
				{
				}
				this.<theAFR>k__BackingField = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x000EE384 File Offset: 0x000EC584
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x000EE314 File Offset: 0x000EC514
		public CalculatedFixtureCharacteristics FixtureAChars
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)1472199833;
				short num2 = num;
				num = (short)1320090777;
				switch (num2 == num)
				{
				default:
					num = (short)1394278400;
					break;
				case true:
					break;
				}
				num = (short)1972240385;
				if (num == 0)
				{
				}
				num = (short)1287913472;
				if (num == 0)
				{
				}
				return this.<FixtureAChars>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1456734209;
				if (num == 0)
				{
				}
				num = (short)851968;
				num = (short)1983098875;
				short num2 = num;
				num = (short)155037691;
				switch (num2 == num)
				{
				default:
					num = (short)1262551040;
					if (num == 0)
					{
					}
					this.<FixtureAChars>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x000EE464 File Offset: 0x000EC664
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x000EE3F4 File Offset: 0x000EC5F4
		public CalculatedFixtureCharacteristics FixtureBChars
		{
			[CompilerGenerated]
			private get
			{
				short num = (short)628562855;
				short num2 = num;
				num = (short)2026707879;
				switch (num2 == num)
				{
				default:
					num = (short)2113929216;
					break;
				case true:
					break;
				}
				num = (short)744816640;
				if (num == 0)
				{
				}
				num = (short)626917377;
				if (num == 0)
				{
				}
				return this.<FixtureBChars>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)886359811;
				short num2 = num;
				num = (short)1021495043;
				switch (num2 == num)
				{
				default:
					num = (short)1974730752;
					break;
				case true:
					break;
				}
				num = (short)960102401;
				if (num == 0)
				{
				}
				num = (short)1844510720;
				if (num == 0)
				{
				}
				this.<FixtureBChars>k__BackingField = value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x000EE4D4 File Offset: 0x000EC6D4
		public bool IsSingleEnded
		{
			get
			{
				short num = (short)822741580;
				short num2 = num;
				num = (short)898828876;
				switch (num2 == num)
				{
				default:
					num = (short)497876992;
					break;
				case true:
					break;
				}
				num = (short)1004929024;
				if (num == 0)
				{
				}
				num = (short)1278672897;
				if (num == 0)
				{
				}
				return this.theAFR.IsSingleEnded;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x000EE548 File Offset: 0x000EC748
		public bool CorrectMatch
		{
			get
			{
				short num = (short)1623306282;
				short num2 = num;
				num = (short)980791338;
				switch (num2 == num)
				{
				default:
					num = (short)368312320;
					break;
				case true:
					break;
				}
				num = (short)875888641;
				if (num == 0)
				{
				}
				num = (short)1176567808;
				if (num == 0)
				{
				}
				return this.theAFR.CorrectMatch;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x000EE5BC File Offset: 0x000EC7BC
		public bool CorrectLength
		{
			get
			{
				short num = (short)1998946498;
				short num2 = num;
				num = (short)805011650;
				switch (num2 == num)
				{
				default:
					num = (short)1790443520;
					break;
				case true:
					break;
				}
				num = (short)1097859073;
				if (num == 0)
				{
				}
				num = (short)858390528;
				if (num == 0)
				{
				}
				return this.theAFR.CorrectLength;
			}
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x000EE630 File Offset: 0x000EC830
		public void Update()
		{
			short num = (short)2038759424;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_144;
				case 1:
					num = (short)112066561;
					if (num == 0)
					{
					}
					num = (short)305201156;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (this.theAFR.FixturesNumber == FixturesNumberOption.FixtureA)
					{
						num = (short)1794703369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)258408453;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_190;
				case 4:
					if (this.FixtureBChars == null)
					{
						num = (short)1677918214;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A6;
				case 5:
					if (this.FixtureAChars != null)
					{
						num = (short)270532609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_19B;
				case 6:
					goto IL_19B;
				case 7:
				{
					if (this.FixtureAChars != null)
					{
						goto IL_1A6;
					}
					num = (short)829566581;
					short num3 = num;
					num = (short)746008181;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)53084160;
						if (num == 0)
						{
						}
						num = (short)1054801923;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 8:
					return;
				case 9:
					num = (short)884998144;
					num = (short)1132527623;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_144;
				}
				IL_98:
				num = (short)213385218;
				num2 = (int)((IntPtr)num);
				continue;
				IL_144:
				if (base.IsInitialized)
				{
					goto IL_98;
				}
				num = (short)695861256;
				num2 = (int)((IntPtr)num);
			}
			IL_190:
			throw new Exception("Fixture A standards are not measured yet.");
			IL_19B:
			throw new Exception("Fixture standards are not measured yet.");
			IL_1A6:
			this.Update_Visibility();
			this.Update_Data();
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000EE7F0 File Offset: 0x000EC9F0
		private void Update_Visibility()
		{
			short num = (short)621441449;
			short num2 = num;
			num = (short)2002678185;
			switch (num2 == num)
			{
			default:
				num = (short)1819738112;
				break;
			case true:
				break;
			}
			num = (short)1682636800;
			if (num == 0)
			{
			}
			num = (short)715849729;
			if (num == 0)
			{
			}
			this.Update_Visibility_Impedance();
			this.Update_Visibility_Length();
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000EE868 File Offset: 0x000ECA68
		private void Update_Visibility_Impedance()
		{
			for (;;)
			{
				this.illusFixtureA.IsSingleEnded = this.IsSingleEnded;
				this.illusFixtureA.DisplayName = this.FixtureAChars.FixtureName.ToDisplayName();
				this.illusFixtureA.Update();
				this.textblockZ3.Visibility = Visibility.Visible;
				this.textboxZ3.Visibility = Visibility.Visible;
				short num = (short)1369178114;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_349;
					case 1:
					case 9:
						goto IL_CB;
					case 2:
					{
						num = (short)1902947176;
						short num3 = num;
						num = (short)1661250408;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_14A;
						default:
							num = (short)353042432;
							if (num == 0)
							{
							}
							if (this.IsSingleEnded)
							{
								num = (short)1932525581;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_06;
						}
						break;
					}
					case 3:
						if (this.IsSingleEnded)
						{
							num = (short)1841430534;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CB;
					case 4:
						if (this.FixtureBChars == null)
						{
							num = (short)522518536;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.stackpanelZ2Z4.Visibility = Visibility.Visible;
						this.illusFixtureB.IsSingleEnded = this.IsSingleEnded;
						this.illusFixtureB.DisplayName = this.FixtureBChars.FixtureName.ToDisplayName();
						this.illusFixtureB.CorrectMatch = this.CorrectMatch;
						this.illusFixtureB.CorrectLength = this.CorrectLength;
						this.illusFixtureB.Update();
						this.textblockZ2.Visibility = Visibility.Visible;
						this.textboxZ2.Visibility = Visibility.Visible;
						this.textblockZ4.Visibility = Visibility.Visible;
						this.textboxZ4.Visibility = Visibility.Visible;
						num = (short)1253441539;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.theAFR.IsOnlyOneFixture)
						{
							goto IL_14A;
						}
						goto IL_36A;
					case 6:
						this.textblockZ4.Visibility = Visibility.Collapsed;
						this.textboxZ4.Visibility = Visibility.Collapsed;
						num = (short)2008154112;
						num = (short)949485569;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						goto IL_3AB;
					case 8:
						this.stackpanelZ2Z4.Visibility = Visibility.Collapsed;
						num = (short)1538523145;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)1389101057;
						if (num == 0)
						{
						}
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)2142961671;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3BC;
					case 11:
						num = (short)614268938;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.IsSingleEnded)
						{
							num = (short)1714094091;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1025376261;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						this.textblockZ3.Visibility = Visibility.Collapsed;
						this.textboxZ3.Visibility = Visibility.Collapsed;
						num = (short)1869807630;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_06;
					}
					break;
					IL_06:
					num = (short)555941892;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CB:
					num = (short)1595867148;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14A:
					num = (short)1757544448;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_349:
			this.textblockZ1.Text = "Diff. Z:";
			this.textblockZ3.Text = "Comm. Z:";
			return;
			IL_36A:
			this.textblockZ1.Text = "Diff. ZA:";
			this.textblockZ3.Text = "Comm. ZA:";
			this.textblockZ2.Text = "Diff. ZB:";
			this.textblockZ4.Text = "Comm. ZB:";
			return;
			IL_3AB:
			this.textblockZ1.Text = "Z:";
			return;
			IL_3BC:
			this.textblockZ1.Text = "ZA:";
			this.textblockZ2.Text = "ZB:";
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000EEC54 File Offset: 0x000ECE54
		private void Update_Visibility_Length()
		{
			for (;;)
			{
				bool flag = true;
				short num = (short)1538195467;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
					case 22:
						this.textblockLenA.Text = this.FixtureAChars.FixtureName.ToDisplayName() + " ";
						num = (short)1646395402;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						flag = false;
						num = (short)1354956815;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
						this.textboxLenB.IsEnabled = false;
						num = (short)1602945026;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.theAFR.Use_A_ReflectsOnly_B_isIdentical_with_A)
						{
							num = (short)603455492;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textboxLenB.IsEnabled = true;
						num = (short)1694892054;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						flag = false;
						num = (short)1595211784;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					case 16:
						num = (short)1239220224;
						num = (short)106889234;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_339;
					case 9:
						num = (short)1548091409;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						if (this.theAFR.IsFixtureAAprimeCase)
						{
							num = (short)433324044;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)645922830;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (!this.theAFR.UseStd2XThru)
						{
							num = (short)490536966;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_339;
					case 12:
						goto IL_49F;
					case 13:
						this.textblockSignPlusTB.Visibility = Visibility.Collapsed;
						this.textblockLenB.Visibility = Visibility.Collapsed;
						this.textboxLenB.Visibility = Visibility.Collapsed;
						this.textblockLenBunit.Visibility = Visibility.Collapsed;
						this.textblockSignEqual.Visibility = Visibility.Collapsed;
						this.textblockLenATB.Visibility = Visibility.Collapsed;
						this.textblockLenATBunit.Visibility = Visibility.Collapsed;
						num = (short)898564096;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
						goto IL_246;
					case 15:
						goto IL_161;
					case 17:
						if (!this.theAFR.UseStd2XThru)
						{
							num = (short)116391949;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1DC;
					case 18:
					{
						num = (short)2020996207;
						short num3 = num;
						num = (short)696710255;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_246;
						default:
							num = (short)959643648;
							if (num == 0)
							{
							}
							if (this.theAFR.IsOnlyOneFixture)
							{
								num = (short)1863581705;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1DC;
						}
						break;
					}
					case 19:
						if (this.theAFR.IsUserSetZeroThruBetweenLeftRightFixtures)
						{
							num = (short)2012872705;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_161;
					case 20:
						this.textblockSignPlusAT.Visibility = Visibility.Visible;
						this.textblockSignPlusAT.Visibility = Visibility.Visible;
						this.textblockLenT.Visibility = Visibility.Visible;
						this.textboxLenT.Visibility = Visibility.Visible;
						this.textblockLenTunit.Visibility = Visibility.Visible;
						num = (short)886898704;
						num2 = (int)((IntPtr)num);
						continue;
					case 21:
						if (flag)
						{
							num = (short)1451294740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.textblockSignPlusAT.Visibility = Visibility.Collapsed;
						this.textblockLenT.Visibility = Visibility.Collapsed;
						this.textboxLenT.Visibility = Visibility.Collapsed;
						this.textblockLenTunit.Visibility = Visibility.Collapsed;
						num = (short)2060386305;
						if (num == 0)
						{
						}
						num = (short)395837447;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						this.textblockLenB.Text = this.FixtureBChars.FixtureName.ToDisplayName() + " ";
						num = (short)336986115;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_161:
					num = (short)84541461;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1DC:
					this.textblockSignPlusTB.Visibility = Visibility.Visible;
					this.textblockLenB.Visibility = Visibility.Visible;
					this.textboxLenB.Visibility = Visibility.Visible;
					this.textblockLenBunit.Visibility = Visibility.Visible;
					this.textblockSignEqual.Visibility = Visibility.Visible;
					this.textblockLenATB.Visibility = Visibility.Visible;
					this.textblockLenATBunit.Visibility = Visibility.Visible;
					num = (short)390397957;
					num2 = (int)((IntPtr)num);
					continue;
					IL_246:
					if (this.FixtureBChars != null)
					{
						num = (short)1456930839;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_339:
					num = (short)548798483;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_49F:
			this.textblockLenB.Text = "Fixture A'";
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000EF114 File Offset: 0x000ED314
		private void Update_Data()
		{
			short num = (short)977499878;
			short num2 = num;
			num = (short)719091430;
			switch (num2 == num)
			{
			default:
				num = (short)29097984;
				break;
			case true:
				break;
			}
			num = (short)1828782081;
			if (num == 0)
			{
			}
			num = (short)1735065600;
			if (num == 0)
			{
			}
			this.Update_Data_Impedance();
			this.Update_Data_Length();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000EF18C File Offset: 0x000ED38C
		public void Update_Data_Impedance()
		{
			short num = (short)505085953;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.FixtureBChars != null)
					{
						num = (short)1490288642;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					this.textboxZ2.Text = string.Format(this._digitFmt, this.FixtureBChars.ZDiff);
					this.textboxZ4.Text = string.Format(this._digitFmt, this.FixtureBChars.Zcomn);
					num = (short)899481605;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.FixtureBChars != null)
					{
						num = (short)1886650369;
						if (num == 0)
						{
						}
						num = (short)1555824640;
						num = (short)239796232;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 4:
				{
					num = (short)394251393;
					short num3 = num;
					num = (short)955239553;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1199046656;
						if (num == 0)
						{
						}
						break;
					}
					this.textboxZ1.Text = string.Format(this._digitFmt, this.FixtureAChars.ZSe);
					num = (short)262147;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
					return;
				case 6:
					if (this.IsSingleEnded)
					{
						num = (short)706412548;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.textboxZ1.Text = string.Format(this._digitFmt, this.FixtureAChars.ZDiff);
					this.textboxZ3.Text = string.Format(this._digitFmt, this.FixtureAChars.Zcomn);
					num = (short)1630076928;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					return;
				case 8:
					goto IL_223;
				}
				if (!base.IsInitialized)
				{
					num = (short)846397447;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)383451142;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_223:
			this.textboxZ2.Text = string.Format(this._digitFmt, this.FixtureBChars.ZSe);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000EF3E4 File Offset: 0x000ED5E4
		public void Update_Data_Length()
		{
			short num = (short)1252524032;
			switch (num)
			{
			default:
			{
				num = (short)1250164737;
				int num2 = (int)((IntPtr)num);
				double editedFixtureLength;
				double num3;
				double num4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.theAFR.IsFixtureAAprimeCase)
						{
							num = (short)319029255;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2C3;
					case 2:
						this.textboxLenT.Text = string.Format(this._digitFmt, this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures);
						num3 = editedFixtureLength + this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures + editedFixtureLength;
						num = (short)266403846;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						this.textboxLenT.Text = string.Format(this._digitFmt, this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures);
						double editedFixtureLength2;
						num4 = editedFixtureLength + this.theAFR.CalculatedThruLengthBetweenLeftRightFixtures + editedFixtureLength2;
						num = (short)547684360;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_33A;
					case 5:
						this.textboxLenA.Text = string.Format(this._digitFmt, editedFixtureLength);
						this.textboxLenB.Text = string.Format(this._digitFmt, editedFixtureLength);
						num3 = editedFixtureLength * 2.0;
						num = (short)745209866;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_3B6;
					case 7:
						if (this.theAFR.Use_A_ReflectsOnly_B_isIdentical_with_A)
						{
							num = (short)1563230212;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1966091;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_3DD;
					case 9:
						goto IL_399;
					case 10:
						if (this.theAFR.UseStd2XThru)
						{
							num = (short)481689602;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3B6;
					case 11:
					{
						if (this.theAFR.IsOnlyOneFixture)
						{
							num = (short)713752585;
							num2 = (int)((IntPtr)num);
							continue;
						}
						double editedFixtureLength2 = this.FixtureBChars.EditedFixtureLength;
						this.textboxLenA.Text = string.Format(this._digitFmt, editedFixtureLength);
						this.textboxLenB.Text = string.Format(this._digitFmt, editedFixtureLength2);
						num4 = editedFixtureLength + editedFixtureLength2;
						num = (short)437518337;
						if (num == 0)
						{
						}
						num = (short)47251469;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						goto IL_3D3;
					case 13:
						if (this.theAFR.UseStd2XThru)
						{
							num = (short)1977286659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3DD;
					}
					num = (short)1932914060;
					short num5 = num;
					num = (short)1524231564;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_2C3:
						num = (short)824311813;
						num2 = (int)((IntPtr)num);
						break;
					default:
						num = (short)1866334208;
						if (num == 0)
						{
						}
						if (!base.IsInitialized)
						{
							num = (short)2130837516;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							editedFixtureLength = this.FixtureAChars.EditedFixtureLength;
							num = (short)1620180992;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_33A:
				this.textboxLenA.Text = string.Format(this._digitFmt, editedFixtureLength);
				this.textboxLenB.Text = string.Format(this._digitFmt, editedFixtureLength);
				this.textblockLenATB.Text = string.Format(this._digitFmt, editedFixtureLength * 2.0);
				return;
				IL_399:
				this.textboxLenA.Text = string.Format(this._digitFmt, editedFixtureLength);
				return;
				IL_3B6:
				this.textblockLenATB.Text = string.Format(this._digitFmt, num3);
				return;
				IL_3D3:
				num = (short)149684224;
				return;
				IL_3DD:
				this.textblockLenATB.Text = string.Format(this._digitFmt, num4);
				return;
			}
			}
		}

		// Token: 0x04000699 RID: 1689
		private string _digitFmt = "{0:F4}";
	}
}
