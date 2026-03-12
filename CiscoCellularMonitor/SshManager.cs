using Renci.SshNet;

namespace CiscoCellularMonitor
{
    public class SshManager
    {
        public static string Run(string host,string user,string pass,string cmd)
        {
            using(var client = new SshClient(host,user,pass))
            {
                client.Connect();
                var result = client.RunCommand(cmd);
                client.Disconnect();
                return result.Result;
            }
        }
    }
}
