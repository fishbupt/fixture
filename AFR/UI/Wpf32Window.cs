using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;

namespace AFR.UI
{
	// Token: 0x020000F5 RID: 245
	[ComVisible(false)]
	internal class Wpf32Window : System.Windows.Forms.IWin32Window
	{
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0011D2B4 File Offset: 0x0011B4B4
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x0011D324 File Offset: 0x0011B524
		public IntPtr Handle
		{
			[CompilerGenerated]
			get
			{
				short num = (short)410161210;
				short num2 = num;
				num = (short)423399482;
				switch (num2 == num)
				{
				default:
					num = (short)1727922176;
					num = (short)802291713;
					if (num == 0)
					{
					}
					num = (short)35127296;
					if (num == 0)
					{
					}
					return this.<Handle>k__BackingField;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)41932813;
				short num2 = num;
				num = (short)1653987341;
				switch (num2 == num)
				{
				default:
					num = (short)1211301888;
					num = (short)906362881;
					if (num == 0)
					{
					}
					num = (short)1894318080;
					if (num == 0)
					{
					}
					this.<Handle>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0000297F File Offset: 0x00000B7F
		public Wpf32Window(Window wpfWindow)
		{
			this.Handle = new WindowInteropHelper(wpfWindow).Handle;
		}
	}
}
