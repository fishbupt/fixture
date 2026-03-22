using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011E RID: 286
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[Guid("5FE19C4F-D777-4480-B3D0-8F192F5F0ABA")]
	[ComImport]
	public interface IApplication17 : IApplication16
	{
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001230 RID: 4656
		// (set) Token: 0x06001231 RID: 4657
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
