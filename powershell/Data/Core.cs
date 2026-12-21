using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Xml.Linq;
using BlowFishCS;

internal static class Ultrawide {
 internal const string Version="0.1.3",Exe="TheWolfAmongUsRemastered.exe",Archive="Fables_pc_Ultrawide_ar_all.ttarch2",Descriptor="_resdesc_50_Ultrawide.lua",Receipt="UltrawideFix.install.xml";
 // Each supported game build has its own patch position and its own copy of the settings menu script.
 internal sealed class Build{internal readonly string Label,Original,Patched,Template;internal readonly int Offset;internal Build(string label,string original,string patched,int offset,string template){Label=label;Original=original;Patched=patched;Offset=offset;Template=template;}}
 internal static readonly Build[] Builds={
  new Build("PCS.18.3.7896 (Patch 1, 16 December 2026)","be0985cb0f93cc576b95a5a221761025354540179595ce809f463fae02d17d5f","62fcacbe874d7f7d77fa6a7a8562f7850b0cabd5efb27523adc2ccbb25c39a5e",0x818b26,"template7896"),
  new Build("PCS.18.3.7585 (launch version)","e8cedcf34066760e480689d44964dc5596f5585c77a19a2627786a8163a65616","460b789149554cf31dfbef60b16cf503a7afd19a3b3f1f79a6bd119b4821a615",0x818486,"template7585")};
 internal static Build Find(string hash){return Builds.FirstOrDefault(b=>b.Original==hash||b.Patched==hash);}
 static byte[] Key={0x85,0xca,0x8f,0xa0,0x89,0xdf,0x64,0x73,0xa2,0xb2,0xd6,0xc6,0x9e,0xca,0xc6,0x88,0x99,0x5a,0x73,0xd8,0x9f,0xe1,0x9b,0xe2,0x96,0x51,0x9f,0x9b,0x9a,0xce,0xcd,0x99,0xd2,0x76,0x62,0x7f,0xa7,0xc4,0x9b,0xd8,0xda,0xe7,0xa9,0x9c,0x67,0x78,0xb3,0xd1,0xb1,0xc8,0x99,0x64,0xa0,0xa2,0x85};
 internal static string Hash(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
 internal static string DataDirectory;
 static byte[] Resource(string name){string file=name=="template7585"?"Menu_settings.7585.template.luac":name=="template7896"?"Menu_settings.7896.template.luac":name=="descriptor"?"descriptor.lua":null;if(file==null||String.IsNullOrEmpty(DataDirectory))throw new Exception("Missing setup data directory");return File.ReadAllBytes(Path.Combine(DataDirectory,file));}
 internal static byte[] Code(int width,int height,Build build){
  if(width<800||height<600||width>16384||height>8640)throw new Exception("Choose a width from 800 to 16384 and a height from 600 to 8640.");
  byte[] input=Resource(build.Template),needle=Encoding.ASCII.GetBytes("CUSTOM_ULTRAWIDE_MODE");int at=-1;
  for(int i=4;i<=input.Length-needle.Length;i++){bool match=true;for(int j=0;j<needle.Length;j++)if(input[i+j]!=needle[j]){match=false;break;}if(match){if(at>=0)throw new Exception("Ambiguous template");at=i;}}
  if(at<4||BitConverter.ToUInt32(input,at-4)!=needle.Length+1||input[at+needle.Length]!=0)throw new Exception("Unsupported Lua template");
  byte[] mode=Encoding.ASCII.GetBytes(width+"x"+height);
  using(var m=new MemoryStream())using(var w=new BinaryWriter(m)){w.Write(input,0,at-4);w.Write(mode.Length+1);w.Write(mode);w.Write((byte)0);w.Write(input,at+needle.Length+1,input.Length-at-needle.Length-1);return m.ToArray();}
 }
 internal static byte[] Encrypt(byte[] code){var cipher=new BlowFish(Key,7).Crypt_ECB(code.Skip(4).ToArray(),7,false);var check=new BlowFish(Key,7).Crypt_ECB((byte[])cipher.Clone(),7,true);if(!check.SequenceEqual(code.Skip(4)))throw new Exception("Script verification failed");return new byte[]{27,76,69,110}.Concat(cipher).ToArray();}
 internal static byte[] Addon(int width,int height,Build build){byte[] script=Encrypt(Code(width,height,build)),name=Encoding.ASCII.GetBytes("Menu_settings.lua\0");using(var m=new MemoryStream())using(var w=new BinaryWriter(m)){
  w.Write(Encoding.ASCII.GetBytes("NCTT"));w.Write((ulong)(12+28+65536+script.Length));w.Write(Encoding.ASCII.GetBytes("4ATT"));w.Write(65536);w.Write(1);w.Write(0xe4c822402cd81ef5UL);w.Write(0UL);w.Write(script.Length);w.Write(0);w.Write((ushort)0);w.Write((ushort)0);w.Write(name);w.Write(new byte[65536-name.Length]);w.Write(script);return m.ToArray();}}
 internal static byte[] Patch(byte[] bytes,bool enable){Build build=Find(Hash(bytes));if(build==null)throw new Exception("This game version is not supported by setup "+Version+". Nothing was changed. The game may have been updated since this setup was released: look for a newer version of the ultrawide fix. See README.txt.");byte[] result=(byte[])bytes.Clone();result[build.Offset]=(byte)(enable?0:1);if(Hash(result)!=(enable?build.Patched:build.Original))throw new Exception("Executable verification failed");return result;}
 static void Closed(){if(Process.GetProcessesByName("TheWolfAmongUsRemastered").Length!=0)throw new Exception("Close every The Wolf Among Us Remastered window before using setup.");}
 static string A(string game){return Path.Combine(game,"Archives",Archive);}static string D(string game){return Path.Combine(game,"Archives",Descriptor);}
 static byte[] ReadOptional(string file){return File.Exists(file)?File.ReadAllBytes(file):null;}
 static void Put(string path,byte[] data){if(data==null){if(File.Exists(path))File.Delete(path);}else File.WriteAllBytes(path,data);}
 static bool Active(XElement r){return r!=null&&(string)r.Attribute("active")=="true";}
 static bool Missing(string game){return !File.Exists(A(game))&&!File.Exists(D(game));}
 // After a game update both addon files may already have been removed by hand; that is fine. Changed files are still refused.
 static void CheckFiles(string game,XElement r,bool mayBeMissing){if(mayBeMissing&&Missing(game))return;if(!File.Exists(A(game))||!File.Exists(D(game)))throw new Exception("One of the installed ultrawide files is missing. Setup will not guess which files to change.");if(Hash(File.ReadAllBytes(A(game)))!=(string)r.Element("archiveHash")||Hash(File.ReadAllBytes(D(game)))!=(string)r.Element("descriptorHash"))throw new Exception("The installed ultrawide files have changed. Setup will not overwrite them.");}
 static void WriteExe(string path,byte[] original,byte[] desired){if(original.SequenceEqual(desired))return;int offset=Enumerable.Range(0,original.Length).First(i=>original[i]!=desired[i]);using(var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.Read)){byte[] now=new byte[f.Length];int n=0,t;while(n<now.Length&&(t=f.Read(now,n,now.Length-n))>0)n+=t;if(!now.SequenceEqual(original))throw new Exception("The executable changed during setup");f.Position=offset;f.WriteByte(desired[offset]);f.Flush(true);}if(Hash(File.ReadAllBytes(path))!=Hash(desired))throw new Exception("Executable readback failed");}
 internal static string Apply(string game,int width,int height,bool test=false){
  if(!test)Closed();game=Path.GetFullPath(game);string exe=Path.Combine(game,Exe);if(!File.Exists(exe)||!Directory.Exists(Path.Combine(game,"Archives")))throw new Exception("Choose the game folder containing "+Exe+" and Archives.");
  byte[] before=File.ReadAllBytes(exe),patched=Patch(before,true);Build build=Find(Hash(before));byte[] archive=Addon(width,height,build),descriptor=Resource("descriptor");
  string receipt=Path.Combine(game,Receipt);XElement old=File.Exists(receipt)?XElement.Load(receipt):null;
  byte[] oldA=ReadOptional(A(game)),oldD=ReadOptional(D(game));string backup;
  // An active receipt from another build means the game was updated after installation. The old addon and its
  // backups belong to that build, so start a fresh record instead of carrying them forward.
  bool updated=Active(old)&&Find((string)old.Element("beforeExe"))!=build;
  if(Active(old))CheckFiles(game,old,updated);
  if(Active(old)&&!updated)backup=(string)old.Element("backup");
  else if(updated){backup=Path.Combine(game,"UltrawideFix-backup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));Directory.CreateDirectory(backup);File.Copy(receipt,Path.Combine(backup,"previous-build-receipt.xml"));}
  else{
   if((oldA!=null&&Hash(oldA)!="9687c20ae4fb5f20f97753a1791bdcd5d135c29bb0009261a9df2b4768c4add5")||(oldD!=null&&Hash(oldD)!="338b43c27c9b06fef344cc41c2f9746b95e48e40fa3830978f88ac542788aab8"))throw new Exception("Other files already use this ultrawide addon's names. Remove or back up that version before using setup.");
   backup=Path.Combine(game,"UltrawideFix-backup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));Directory.CreateDirectory(backup);if(oldA!=null)File.WriteAllBytes(Path.Combine(backup,"archive.bin"),oldA);if(oldD!=null)File.WriteAllBytes(Path.Combine(backup,"descriptor.bin"),oldD);
  }
  var r=Active(old)&&!updated?new XElement(old):new XElement("UltrawideFix",new XAttribute("active","true"),new XElement("beforeExe",Hash(before)),new XElement("backup",backup),new XElement("beforeArchive",updated||oldA==null?"":Hash(oldA)),new XElement("beforeDescriptor",updated||oldD==null?"":Hash(oldD)));
  r.SetAttributeValue("active","true");r.SetElementValue("archiveHash",Hash(archive));r.SetElementValue("descriptorHash",Hash(descriptor));r.SetElementValue("width",width);r.SetElementValue("height",height);r.SetElementValue("version",Version);r.SetElementValue("gameBuild",build.Label);
  try{File.WriteAllBytes(A(game),archive);File.WriteAllBytes(D(game),descriptor);WriteExe(exe,before,patched);if(Hash(File.ReadAllBytes(A(game)))!=Hash(archive)||Hash(File.ReadAllBytes(D(game)))!=Hash(descriptor))throw new Exception("Addon readback failed");r.Save(receipt);}
  catch{Put(A(game),oldA);Put(D(game),oldD);byte[] now=File.ReadAllBytes(exe);if(!now.SequenceEqual(before)&&Hash(now)==build.Patched)WriteExe(exe,now,before);throw;}
  return "Installed for game version "+build.Label+". Start the game and choose "+width+"x"+height+" in Settings > Graphics.\r\nCommon presets are also available. Saves and other settings were not changed.";
 }
 internal static string Undo(string game,bool test=false){
  if(!test)Closed();game=Path.GetFullPath(game);string path=Path.Combine(game,Receipt);if(!File.Exists(path))throw new Exception("No installation receipt was found in this folder.");var r=XElement.Load(path);if(!Active(r))return "This setup installation has already been undone.";
  string exe=Path.Combine(game,Exe),priorHash=(string)r.Element("beforeExe");byte[] before=File.ReadAllBytes(exe);Build current=Find(Hash(before)),prior=Find(priorHash);if(prior==null)throw new Exception("Invalid receipt");
  if(current!=prior){ // The game was updated after installation: remove the addon; older backups belong to the old game version.
   CheckFiles(game,r,true);byte[] goneA=ReadOptional(A(game)),goneD=ReadOptional(D(game));
   try{Put(A(game),null);Put(D(game),null);if(current!=null)WriteExe(exe,before,Patch(before,false));r.SetAttributeValue("active","false");r.Save(path);}catch{Put(A(game),goneA);Put(D(game),goneD);throw;}
   return "Undone: the ultrawide addon files were removed.\r\n"+(current!=null?"The game has been updated since the fix was installed, and its executable is in its original state.":"The executable was left as it is because this setup does not recognise it. If a game update replaced it, nothing more is needed. If you are unsure, use Verify integrity of game files in Steam.")+"\r\nSaves and display preferences were preserved.";
  }
  CheckFiles(game,r,false);
  string backup=Path.GetFullPath((string)r.Element("backup")),prefix=game.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;if(!backup.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)||!Path.GetFileName(backup).StartsWith("UltrawideFix-backup-"))throw new Exception("Unexpected backup location");
  byte[] restore=Patch(before,priorHash==prior.Patched);
  byte[] a=ReadOptional(Path.Combine(backup,"archive.bin")),d=ReadOptional(Path.Combine(backup,"descriptor.bin"));if((a==null?"":Hash(a))!=(string)r.Element("beforeArchive")||(d==null?"":Hash(d))!=(string)r.Element("beforeDescriptor"))throw new Exception("Backup files changed or are missing");
  byte[] currentA=File.ReadAllBytes(A(game)),currentD=File.ReadAllBytes(D(game));try{Put(A(game),a);Put(D(game),d);WriteExe(exe,before,restore);r.SetAttributeValue("active","false");r.Save(path);}catch{Put(A(game),currentA);Put(D(game),currentD);byte[] now=File.ReadAllBytes(exe);if(Hash(now)!=Hash(before))WriteExe(exe,now,before);throw;}
  return "Undone: the executable and ultrawide addon were restored to their state before this setup.\r\nBackups were retained. Your current saves and display preferences were preserved.";
 }
}
