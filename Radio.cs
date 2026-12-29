// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

class Radio : IDisposable {
 [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern SafeFileHandle CreateFile(string path,uint mode,int share,IntPtr security,int disposition,int flags,IntPtr template);
 [DllImport("BluetoothApis.dll")]
 static extern int BluetoothGATTGetCharacteristics(SafeFileHandle h,IntPtr service,ushort n,[Out] byte[] buf,out ushort actual,uint flags);
 [DllImport("BluetoothApis.dll")]
 static extern int BluetoothGATTSetCharacteristicValue(SafeFileHandle h,byte[] chr,byte[] data,ulong context,uint flags);
 public string Name,Path;
 public override string ToString(){return Name;}
 public static IEnumerable<Radio> Devices(){
 using(var k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\DeviceClasses\{0000ff00-0000-1000-8000-00805f9b34fb}")){
 if(k==null)yield break;
 foreach(string s in k.GetSubKeyNames()){
 int p=s.IndexOf("}_")+2;
 if(p<2||p+12>s.Length)continue;
 string mac=s.Substring(p,12);
 var a=Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\BTHPORT\Parameters\Devices\"+mac,"Name",null) as byte[];
 if(a==null)continue;
 string name=System.Text.Encoding.UTF8.GetString(a).TrimEnd('\0');
 if(name.ToUpperInvariant().Contains("P12"))yield return new Radio{Name=name+"   ·   "+mac.ToUpperInvariant(),Path=@"\\?\"+s.Substring(4)};
 }}}
 SafeFileHandle h;
 byte[] channel;
 bool german,hungarian;
 public string Open(bool useGerman=false,bool useHungarian=false){
 german=useGerman;hungarian=useHungarian;
 channel=null;h=CreateFile(Path,0xc0000000,3,IntPtr.Zero,3,0,IntPtr.Zero);
 if(h.IsInvalid) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
 byte[] b=new byte[36*64]; ushort n;
 int err=BluetoothGATTGetCharacteristics(h,IntPtr.Zero,64,b,out n,0);
 Marshal.ThrowExceptionForHR(err);
 string details="";
 for(int i=0;i<n;i++){
 int j=i*36;
 int id=BitConverter.ToUInt16(b,j+8);
 details+=id.ToString("X4")+" W"+b[j+30]+" NR"+b[j+31]+" N"+b[j+33]+"  ";
 if(id==0xff02 && (b[j+30]|b[j+31])!=0){channel=new byte[36]; Array.Copy(b,j,channel,0,36);}
 }
 return details;
 }
  public void Send(byte[] packet){
 if(channel==null)throw new IOException(hungarian?"Nem található az FF02 írási csatorna.":german?"Kein Schreibkanal FF02 gefunden.":"No FF02 write channel found.");
 // P12 FF02 supports 90 bytes per write. Keep acknowledged writes for backpressure.
 const int chunk=90;
 for(int pos=0;pos<packet.Length;pos+=chunk){
 int len=Math.Min(chunk,packet.Length-pos);
 var block=new byte[len+4]; block[0]=(byte)len;
 Array.Copy(packet,pos,block,4,len);
 int hr=BluetoothGATTSetCharacteristicValue(h,channel,block,0,channel[30]!=0?0u:32u);
 Marshal.ThrowExceptionForHR(hr);
 if(channel[30]==0)Thread.Sleep(30);
 }
 }
 public void Dispose(){if(h!=null)h.Dispose();}
}





