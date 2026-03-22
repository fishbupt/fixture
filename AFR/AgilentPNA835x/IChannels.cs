using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000147 RID: 327
	[TypeIdentifier]
	[Guid("500980A1-286A-11D3-A44D-0010A4FEC852")]
	[CompilerGenerated]
	[DefaultMember("Item")]
	[ComImport]
	public interface IChannels : IEnumerable
	{
		// Token: 0x06001284 RID: 4740
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IChannel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001285 RID: 4741
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
