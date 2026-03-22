using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200014F RID: 335
	[CompilerGenerated]
	[Guid("CE08E8A2-B57B-440C-871D-E3F54E5F752F")]
	[TypeIdentifier]
	[ComImport]
	public interface IGainCompression
	{
		// Token: 0x060012A8 RID: 4776
		void _VtblGap1_12();

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060012A9 RID: 4777
		// (set) Token: 0x060012AA RID: 4778
		[DispId(8)]
		int DeviceInputPort { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060012AB RID: 4779
		// (set) Token: 0x060012AC RID: 4780
		[DispId(9)]
		int DeviceOutputPort { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
