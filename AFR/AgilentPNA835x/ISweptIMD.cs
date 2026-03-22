using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200015F RID: 351
	[Guid("0A56F71C-1858-4EBA-84B1-2B37182BE76A")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface ISweptIMD
	{
		// Token: 0x060012E7 RID: 4839
		void _VtblGap1_27();

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060012E8 RID: 4840
		[DispId(16)]
		int DeviceInputPort { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060012E9 RID: 4841
		[DispId(17)]
		int DeviceOutputPort { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
