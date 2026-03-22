using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000127 RID: 295
	[Guid("95337A86-787D-4B53-B7D1-FC55031A2CAA")]
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[ComImport]
	public interface IApplication7 : IApplication6
	{
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001242 RID: 4674
		// (set) Token: 0x06001243 RID: 4675
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
