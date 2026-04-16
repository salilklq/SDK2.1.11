using jakaApi;
using jkType;
using System;
using System.Text;

class Program
{
    static void SetEnvironment()
    {
        string cur_path = Environment.CurrentDirectory;
        string[] paths = cur_path.Split("example");
        var path = Environment.GetEnvironmentVariable("PATH");
        //此处指定jakaApi.dll和jakaApi.lib的路径
        Environment.SetEnvironmentVariable("PATH", Path.Join(paths[0], "out\\shared\\Release\\") + ";" + path);
    }

    static void assert_0_or_exit(int ret, string msg)
    {
        if (ret != 0)
        {
            Console.WriteLine("{0}({1}) failed.", msg, ret);
            System.Environment.Exit(-1);
        }
    }

    public static void Main(string[] args)
    {
        SetEnvironment();

        int handle = 0;
        int result = jakaAPI.create_handler("192.168.137.152", ref handle);

        int chn_id = 0;
        byte[] cmd = {((byte)'t'), (byte)'e', (byte)'s', (byte)'t', 192};
        result = jakaAPI.send_tio_rs_command(ref handle, chn_id, cmd, cmd.Length);
        assert_0_or_exit(result, "send tio rs command failed.");

        jakaAPI.destory_handler(ref handle);
    }
}