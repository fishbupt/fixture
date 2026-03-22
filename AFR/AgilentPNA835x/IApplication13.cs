using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011A RID: 282
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[Guid("60055CBB-5FAC-4BE6-AE2C-E80333E6C262")]
	[ComImport]
	public interface IApplication13 : IApplication12
	{
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001228 RID: 4648
		// (set) Token: 0x06001229 RID: 4649
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
