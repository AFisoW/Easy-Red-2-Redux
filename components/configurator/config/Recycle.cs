using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
namespace Redux.Settings;

internal static class Recycle
{
    [ComImport,Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellItem{
        [PreserveSig] int BindToHandler(IntPtr context,ref Guid handler,ref Guid iid,out ITransferSource source);
    }
    [ComImport,Guid("00adb003-bde9-45c6-8e29-d09f9353e108"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ITransferSource{
        // Unused vtable entries preceding RecycleItem. No deletion method exposed.
        void Advise();void Unadvise();void SetProperties();void OpenItem();void MoveItem();
        [PreserveSig] int RecycleItem(IShellItem item,IShellItem destination,uint flags,out IShellItem result);
    }
    [DllImport("shell32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)]
    static extern int SHCreateItemFromParsingName(string path,IntPtr context,ref Guid iid,out IShellItem item);
    [DllImport("shell32.dll",ExactSpelling=true)]
    static extern int SHGetKnownFolderItem(ref Guid id,uint flags,IntPtr token,ref Guid iid,out IShellItem item);

    static bool Move(string path){
        if(!OperatingSystem.IsWindows())return false;
        Guid binId=new("b7534046-3ecb-4c18-be4e-64cd4cb7d6ac"),transfer=new("d5e346a1-f753-4932-b403-4574800e2498");
        var iid=typeof(IShellItem).GUID;
        var sourceId=typeof(ITransferSource).GUID;
        IShellItem bin=null,parent=null,file=null,result=null;
        ITransferSource source=null;
        try{
            return SHGetKnownFolderItem(ref binId,0,IntPtr.Zero,ref iid,out bin)==0 &&
                SHCreateItemFromParsingName(Path.GetDirectoryName(path),IntPtr.Zero,ref iid,out parent)==0 &&
                SHCreateItemFromParsingName(path,IntPtr.Zero,ref iid,out file)==0 &&
                parent.BindToHandler(IntPtr.Zero,ref transfer,ref sourceId,out source)==0 &&
                source.RecycleItem(file,bin,0,out result)>=0 && result!=null && !File.Exists(path);
        }finally{
            foreach(object obj in new object[]{result,source,file,parent,bin})
                if(obj!=null)Marshal.ReleaseComObject(obj);
        }
    }

    internal static Task<string> Start(BackupCleanup plan){
        var done=new TaskCompletionSource<string>();
        if(!OperatingSystem.IsWindows()){done.SetResult("Windows Recycle Bin unavailable. No changes made.");return done.Task;}
        var thread=new Thread(()=>{
            try{done.SetResult(plan.Run(Move));}
            catch(Exception e){done.SetResult("Cleanup stopped. "+e.Message);}
        }){IsBackground=true};
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return done.Task;
    }
}
