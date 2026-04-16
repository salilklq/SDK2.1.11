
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

        result = jakaAPI.set_tio_pin_mode(ref handle, 0, 0x11);
        assert_0_or_exit(result, "set tio pin mode failed.");

        int pin_mode = 0;
        result = jakaAPI.get_tio_pin_mode(ref handle, 0, ref pin_mode);
        assert_0_or_exit(result, "get tio pin mode failed.");

        Console.WriteLine("get tio pin mode {0}:0x{1:x}", 0, pin_mode);

        jakaAPI.destory_handler(ref handle);
    }
}