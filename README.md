# ShellN

AOT compatible .NET bindings for the Windows Shell, built on [DirectNAot](https://github.com/smourier/DirectNAot).

Two packages come out of this repository:

* [ShellN](https://www.nuget.org/packages/ShellN), the generated interop layer.
  It exposes the COM interfaces, item id lists (PIDLs) and the related Win32 surface, ready for trimming and Native AOT.
* [ShellN.Extensions](https://www.nuget.org/packages/ShellN.Extensions), a friendly managed layer on top of it,
  where the shell is browsed and operated as objects rather than as paths.

The extensions reach everything the shell knows about, drives and folders, libraries, archives opened as folders,
and virtual locations like This PC:

* navigate with ShellItem, ShellFolder and KnownFolder.
* read a PropertyStore, display names, attributes and icons.
* get a stream for an item, so its content can be read even when it is not a plain file.
* invoke the real Windows context menu and its verbs.
* watch the shell for changes with ChangeNotifier.

[ShellBat](https://github.com/smourier/ShellBat) is the application these were written for, and it uses them as packages.
