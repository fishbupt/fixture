using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Forms;

namespace AFR.UI
{
	// Token: 0x020000F6 RID: 246
	[ComVisible(false)]
	public static class WindowExtensions
	{
		// Token: 0x060010CA RID: 4298 RVA: 0x0011D394 File Offset: 0x0011B594
		public static IWin32Window GetWin32Window(this Window parent)
		{
			short num = (short)863109649;
			short num2 = num;
			num = (short)2036793873;
			switch (num2 == num)
			{
			default:
				num = (short)1541144576;
				num = (short)1594490880;
				if (num == 0)
				{
				}
				num = (short)1594556417;
				if (num == 0)
				{
				}
				return new Wpf32Window(parent);
			}
		}
	}
}
