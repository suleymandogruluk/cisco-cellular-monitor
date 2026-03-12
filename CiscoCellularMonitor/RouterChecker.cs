namespace CiscoCellularMonitor
{
    public class RouterChecker
    {
        public static string DetectCellular(string ip,string u,string p)
        {
            var r = SshManager.Run(ip,u,p,"show ip interface brief | i Cellular");

            if(r.Contains("0/2/0")) return "Cellular0/2/0";
            if(r.Contains("0/0/0")) return "Cellular0/0/0";

            return "Cellular0/1/0";
        }

        public static bool CheckSLA(string ip,string u,string p)
        {
            var r = SshManager.Run(ip,u,p,"show ip sla statistics 12");
            return !r.Contains("Timeout");
        }

        public static void ResetCellular(string ip,string u,string p,string iface)
        {
            var id = iface.Replace("Cellular","");
            SshManager.Run(ip,u,p,$"hw-module cellular {id} reset");
        }
    }
}
