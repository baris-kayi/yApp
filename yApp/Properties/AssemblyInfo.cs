using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
// Testler servis ve veritabani siniflarina dogrudan erisir;
// hepsi internal oldugu icin ayri derlemeye acilmasi gerekiyor.
[assembly: InternalsVisibleTo("yApp.Tests")]

[assembly: AssemblyTitle("yApp")]
[assembly: AssemblyDescription("Weekly task tracker, monthly planner and personal library.")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("yApp")]
[assembly: AssemblyCopyright("Copyright © 2026 Baris Kayi — MIT License")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("de6317ff-b630-4639-a8f9-2e1c13f210c1")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version
//      Build Number
//      Revision
//
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]
