using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000118 RID: 280
	[Guid("09DF8BAE-9E80-4F16-802B-F1AD9EF6D5D9")]
	[DefaultMember("Visible")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface IApplication11 : IApplication10
	{
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001224 RID: 4644
		// (set) Token: 0x06001225 RID: 4645
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
