using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000148 RID: 328
	[CompilerGenerated]
	[Guid("639A1FC5-2C8F-439F-94C8-16AAB867454B")]
	[TypeIdentifier]
	[DefaultMember("Item")]
	[ComImport]
	public interface IChannels2 : IChannels
	{
		// Token: 0x06001286 RID: 4742
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IChannel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001287 RID: 4743
		void _VtblGap1_4();

		// Token: 0x06001288 RID: 4744
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Hold();

		// Token: 0x06001289 RID: 4745
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resume();
	}
}
