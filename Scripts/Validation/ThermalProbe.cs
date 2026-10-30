using System;
using System.Management;
class ThermalProbe {
 static int Main() { try {
  using(var s=new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature")) {
   int n=0; foreach(ManagementObject x in s.Get()) {n++; var v=x["CurrentTemperature"];Console.WriteLine("Thermal zone "+n+": "+v+" tenths kelvin"+(v==null?"":" ("+((Convert.ToDouble(v)/10)-273.15).ToString("F1")+" C)"));}
   Console.WriteLine("Zones returned: "+n+"; no independent temperature comparison.");return n>0?0:2;
  }
 } catch(Exception e){Console.WriteLine("Thermal query failed: "+e.GetType().Name+" HRESULT=0x"+e.HResult.ToString("X8")+" "+e.Message);return 1;} }
}
