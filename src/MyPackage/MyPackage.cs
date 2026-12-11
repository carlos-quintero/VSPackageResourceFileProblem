using System;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell;

namespace MyPackage
{
   [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
   [Guid("3A80C5C5-FFDB-4783-9446-7AE14C5709E8")]
   public sealed class MyPackage : AsyncPackage
   {
   }
}
