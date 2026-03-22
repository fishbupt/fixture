using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200015D RID: 349
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("74A20C3F-5A6D-4D2A-B120-C9AE3B2AE52A")]
	[ComImport]
	public interface INoiseFigure6 : INoiseFigure5
	{
		// Token: 0x060012E1 RID: 4833
		void _VtblGap1_26();

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060012E2 RID: 4834
		// (set) Token: 0x060012E3 RID: 4835
		[DispId(15)]
		int DeviceInputPort { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060012E4 RID: 4836
		// (set) Token: 0x060012E5 RID: 4837
		[DispId(16)]
		int DeviceOutputPort { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
