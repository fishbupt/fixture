using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011B RID: 283
	[TypeIdentifier]
	[CompilerGenerated]
	[DefaultMember("Visible")]
	[Guid("6F1C1E00-6E3D-4666-88DE-9452CDBA0DAE")]
	[ComImport]
	public interface IApplication14 : IApplication13
	{
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x0600122A RID: 4650
		// (set) Token: 0x0600122B RID: 4651
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
