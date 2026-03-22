using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000115 RID: 277
	[DefaultMember("Visible")]
	[Guid("16D3C696-5F97-11D2-BC1F-0060B0B52EA7")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface IApplication
	{
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600121E RID: 4638
		// (set) Token: 0x0600121F RID: 4639
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
