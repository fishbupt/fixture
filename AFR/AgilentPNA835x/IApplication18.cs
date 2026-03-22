using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011F RID: 287
	[CompilerGenerated]
	[DefaultMember("Visible")]
	[Guid("7B93A7D3-3C8A-4C8E-A872-995BB9D0392D")]
	[TypeIdentifier]
	[ComImport]
	public interface IApplication18 : IApplication17
	{
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001232 RID: 4658
		// (set) Token: 0x06001233 RID: 4659
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
