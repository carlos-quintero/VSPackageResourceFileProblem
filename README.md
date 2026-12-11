# VSPackageResourceFileProblem
When a VSIX project ('MyPackage.csproj') references a class library project ('MyPlugIn.csproj') that uses satellite language resources (such as 'es-ES'), Microsoft.VSSDK.BuildTools 17.6.2164 generates a VSIX file that contains the first localized resource Dll in the root folder:

- With Microsoft.VSSDK.BuildTools 17.6.2164 the generated MyPackage.vsix file (\src\MyPackage\bin\Debug\net48\MyPackage.vsix) contains in the root folder the file 'MyPlugIn.resources.dll' of the es-ES culture.
- With Microsoft.VSSDK.BuildTools 17.5.4074 the problem does not happen.

FWIW, the problem was fixed in Microsoft.VSSDK.BuildTools 18.11.1034.

Note: the VSIX .csproj project file was converted from classic project format to SDK-style project format as described in https://www.cazzulino.com/sdk-style-vsix.html. Not sure if the problem happens with the classic project style, or with the SDK-style of the new modern native VSIX templates.