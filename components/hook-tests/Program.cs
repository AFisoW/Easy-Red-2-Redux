using System.Linq;
using System;
using ER2RockTraversal;
using System.Reflection;
using System.Runtime.Loader;
void Check(Type t,Type manager,bool ok){
 var method=PropHook.Resolve(t,manager);
 if((method!=null)!=ok) throw new Exception(t.Name);
 Console.WriteLine("PASS "+t.Name+" "+method);
}
Check(typeof(Visible),typeof(Manager),true);
Check(typeof(Hidden),typeof(Manager),true);
Check(typeof(Wrong),typeof(Manager),false);
Check(typeof(Unknown),typeof(Manager),false);
Check(typeof(StaticMethod),typeof(Manager),false);
Check(typeof(Ambiguous),typeof(Manager),false);
if(args.Length>0){
 var dir=System.IO.Path.GetFullPath(args[0]);
 AssemblyLoadContext.Default.Resolving+=(ctx,name)=>{
 var f=System.IO.Path.Combine(dir,name.Name+".dll");
 return System.IO.File.Exists(f)?ctx.LoadFromAssemblyPath(f):null;};
 var a=Assembly.LoadFrom(System.IO.Path.Combine(dir,"Assembly-CSharp.dll"));
 var prop=a.GetType("MapPropManager.MapPropReference",true)!;
 var m=a.GetType("DestructibleManager",true)!;
 foreach(var method in prop.GetMethods(BindingFlags.Instance|BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic).Where(x=>!x.IsSpecialName)) Console.WriteLine(method+" "+method.Attributes);
 foreach(var field in prop.GetFields(BindingFlags.Static|BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic).Where(x=>x.Name.Contains("DestructibleManager"))) Console.WriteLine(field+" "+field.Attributes);
 foreach(var method in prop.GetMethods().Where(x=>!x.IsSpecialName && x.GetParameters().Length==1 && x.GetParameters()[0].ParameterType==m)) Console.WriteLine(method+" slot="+Array.IndexOf(prop.GetMethods(BindingFlags.Instance|BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic),method)+" il="+Convert.ToHexString(method.GetMethodBody()!.GetILAsByteArray()!));
 Console.WriteLine("MVID "+prop.Module.ModuleVersionId);
 Check(prop,m,true);
}
class Manager {}
class Visible { public void FinalizeInstantiation(Manager m){} }
class Hidden { private void FinalizeInstantiation(Manager m){} }
class Wrong { public int FinalizeInstantiation(Manager m)=>0; }
class Unknown { public void A(Manager m){} }
class StaticMethod { public static void FinalizeInstantiation(Manager m){} }
class Ambiguous { public void A(Manager m){} public void B(Manager m){} }
