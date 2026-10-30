using System;
using System.Management;
class PowerMeterProbe {
 static int Main(){try{using(var search=new ManagementObjectSearcher(@"root\CIMV2\power","SELECT CurrentReading, UnitModifier, SupportCapabilities FROM Win32_PowerMeter")){int count=0;foreach(ManagementObject meter in search.Get()){count++;Console.WriteLine("Meter "+count+": reading="+meter["CurrentReading"]+"; unit modifier="+meter["UnitModifier"]+"; capabilities="+meter["SupportCapabilities"]);}Console.WriteLine("Meters returned: "+count+"; no independent measurement comparison.");return count>0?0:2;}}catch(Exception e){Console.WriteLine("Power meter query failed: "+e.GetType().Name+" HRESULT=0x"+e.HResult.ToString("X8")+" "+e.Message);return 1;}}
}
