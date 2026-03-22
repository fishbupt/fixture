using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000137 RID: 311
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("1649C324-284A-11D3-A44D-0010A4FEC852")]
	[ComImport]
	public interface IChannel
	{
		// Token: 0x06001264 RID: 4708
		void _VtblGap1_21();

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001265 RID: 4709
		[DispId(13)]
		int channelNumber { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
