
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
        assert_0_or_exit(result, "create handler failed.");

        result = jakaAPI.set_rs485_chn_mode(ref handle, 0, 1);
        assert_0_or_exit(result, "set rs485 chn mod failed.");

        int chnmod = 0;
        result = jakaAPI.get_rs485_chn_mode(ref handle, 0, ref chnmod);
        assert_0_or_exit(result, "get rs485 chn mod failed.");

        Console.WriteLine("get rs485 chnmod {0}:{1}", 0, chnmod);

        jakaAPI.destory_handler(ref handle);
    }
}