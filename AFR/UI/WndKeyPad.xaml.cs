using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000FC RID: 252
	[ComVisible(false)]
	public partial class WndKeyPad : Window, IStyleConnector
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x00121460 File Offset: 0x0011F660
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x001214D0 File Offset: 0x0011F6D0
		public string theText
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1273591612;
				short num2 = num;
				num = (short)1367045948;
				switch (num2 == num)
				{
				default:
					num = (short)958201856;
					num = (short)432406529;
					if (num == 0)
					{
					}
					num = (short)2129395712;
					if (num == 0)
					{
					}
					return this.<theText>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)579862529;
				if (num == 0)
				{
				}
				num = (short)1932273830;
				short num2 = num;
				num = (short)848570534;
				switch (num2 == num)
				{
				default:
					num = (short)341049344;
					break;
				case true:
					break;
				}
				num = (short)1036845056;
				if (num == 0)
				{
				}
				this.<theText>k__BackingField = value;
			}
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00121540 File Offset: 0x0011F740
		public WndKeyPad(string string_0)
		{
			this.InitializeComponent();
			this.theText = string_0;
			this.textBoxEntry.Text = string_0;
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				this.textBoxEntry.CaretIndex = string_0.Length;
				this.textBoxEntry.Focus();
			}
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00121594 File Offset: 0x0011F794
		private void ToggleButton_CapsLock_Checked(object sender, RoutedEventArgs e)
		{
			if (!base.IsInitialized)
			{
				short num = (short)1449197569;
				if (num == 0)
				{
				}
				num = (short)28712341;
				short num2 = num;
				num = (short)1721441685;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1750204416;
					if (num == 0)
					{
					}
					num = (short)1778581504;
					return;
				}
			}
			this.btnA.Content = "A";
			this.btnB.Content = "B";
			this.btnC.Content = "C";
			this.btnD.Content = "D";
			this.btnE.Content = "E";
			this.btnF.Content = "F";
			this.btnG.Content = "G";
			this.btnH.Content = "H";
			this.btnI.Content = "I";
			this.btnJ.Content = "J";
			this.btnK.Content = "K";
			this.btnL.Content = "L";
			this.btnM.Content = "M";
			this.btnN.Content = "N";
			this.btnO.Content = "O";
			this.btnP.Content = "P";
			this.btnQ.Content = "Q";
			this.btnR.Content = "R";
			this.btnS.Content = "S";
			this.btnT.Content = "T";
			this.btnU.Content = "U";
			this.btnV.Content = "V";
			this.btnW.Content = "W";
			this.btnX.Content = "X";
			this.btnY.Content = "Y";
			this.btnZ.Content = "Z";
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x001217A8 File Offset: 0x0011F9A8
		private void ToggleButton_CapsLock_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)1637889133;
			short num2 = num;
			num = (short)1974744173;
			switch (num2 == num)
			{
			default:
				num = (short)1837957120;
				num = (short)265420801;
				if (num == 0)
				{
				}
				num = (short)643891200;
				if (num == 0)
				{
				}
				this.btnA.Content = "a";
				this.btnB.Content = "b";
				this.btnC.Content = "c";
				this.btnD.Content = "d";
				this.btnE.Content = "e";
				this.btnF.Content = "f";
				this.btnG.Content = "g";
				this.btnH.Content = "h";
				this.btnI.Content = "i";
				this.btnJ.Content = "j";
				this.btnK.Content = "k";
				this.btnL.Content = "l";
				this.btnM.Content = "m";
				this.btnN.Content = "n";
				this.btnO.Content = "o";
				this.btnP.Content = "p";
				this.btnQ.Content = "q";
				this.btnR.Content = "r";
				this.btnS.Content = "s";
				this.btnT.Content = "t";
				this.btnU.Content = "u";
				this.btnV.Content = "v";
				this.btnW.Content = "w";
				this.btnX.Content = "x";
				this.btnY.Content = "y";
				this.btnZ.Content = "z";
				return;
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x001219B4 File Offset: 0x0011FBB4
		private void Button_Char_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1020264448;
			switch (num)
			{
			default:
			{
				num = (short)91488261;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int caretIndex;
						if (caretIndex < 0)
						{
							num = (short)1349255171;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)85655552;
						string str;
						string text = text.Substring(0, caretIndex) + str + text.Substring(caretIndex);
						this.textBoxEntry.Text = text;
						this.textBoxEntry.CaretIndex = caretIndex + 1;
						num = (short)536936454;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					case 6:
						goto IL_1ED;
					case 2:
						return;
					case 3:
					{
						string text;
						string str;
						text += str;
						this.textBoxEntry.Text = text;
						this.textBoxEntry.CaretIndex = text.Length - 1;
						num = (short)970457089;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
					{
						num = (short)656505177;
						short num3 = num;
						num = (short)1931770201;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							num = (short)1617362944;
							if (num == 0)
							{
							}
							Button button;
							if (!(button.Content is string))
							{
								num = (short)44302338;
								num2 = (int)((IntPtr)num);
								continue;
							}
							string str = button.Content as string;
							string text = this.textBoxEntry.Text;
							int caretIndex = this.textBoxEntry.CaretIndex;
							num = (short)197132288;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 7:
						return;
					}
					if (!(sender is Button))
					{
						num = (short)1013710855;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						Button button = sender as Button;
						num = (short)470614017;
						if (num == 0)
						{
						}
						num = (short)1065943044;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_1ED:
				this.textBoxEntry.Focus();
				return;
			}
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00121BBC File Offset: 0x0011FDBC
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)996211645;
			short num2 = num;
			num = (short)1810365373;
			switch (num2 == num)
			{
			default:
				num = (short)1032323072;
				num = (short)2125004801;
				if (num == 0)
				{
				}
				num = (short)1451753472;
				if (num == 0)
				{
				}
				this.theText = this.textBoxEntry.Text;
				base.DialogResult = new bool?(true);
				base.Close();
				return;
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00121C48 File Offset: 0x0011FE48
		private void Button_Back_Click(object sender, RoutedEventArgs e)
		{
			for (;;)
			{
				string text = this.textBoxEntry.Text;
				int caretIndex = this.textBoxEntry.CaretIndex;
				short num = (short)1694892034;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)462436953;
						short num3 = num;
						num = (short)1163278937;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FE;
						default:
							num = (short)569835520;
							num = (short)15663104;
							if (num == 0)
							{
							}
							num = (short)1074593793;
							if (num == 0)
							{
							}
							text = text.Substring(0, caretIndex - 1) + text.Substring(caretIndex);
							this.textBoxEntry.Text = text;
							this.textBoxEntry.CaretIndex = caretIndex - 1;
							num = (short)1006960641;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_FE;
					case 2:
						if (caretIndex > 0)
						{
							num = (short)1050411008;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FE;
					}
					break;
				}
			}
			IL_FE:
			this.textBoxEntry.Focus();
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x001220EC File Offset: 0x001202EC
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IStyleConnector.Connect(int connectionId, object target)
		{
			short num = (short)1721237506;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1030875866;
					short num3 = num;
					num = (short)1067248346;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						num = (short)1486356480;
						if (num == 0)
						{
						}
						num = (short)1760755712;
						num = (short)2146697217;
						if (num == 0)
						{
						}
						EventSetter eventSetter = new EventSetter();
						eventSetter.Event = ButtonBase.ClickEvent;
						eventSetter.Handler = new RoutedEventHandler(this.Button_Char_Click);
						((Style)target).Setters.Add(eventSetter);
						num = (short)315686913;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				case 1:
					return;
				}
				if (connectionId != 1)
				{
					break;
				}
				num = (short)723845120;
				num2 = (int)((IntPtr)num);
			}
		}
	}
}
