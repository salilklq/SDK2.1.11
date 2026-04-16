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

        result = jakaAPI.set_installation_angle(ref handle, 1, 2);
        assert_0_or_exit(result, "set installation angle failed.");

        JKTYPE.Quaternion quat = new JKTYPE.Quaternion();
        JKTYPE.Rpy appang = new JKTYPE.Rpy();
        result = jakaAPI.get_installation_angle(ref handle, ref quat, ref appang);
        assert_0_or_exit(result, "get installation angle failed.");

        Console.WriteLine("quat:{0} {1} {2} {3}", quat.x, quat.y, quat.z, quat.s);
        Console.WriteLine("ang: {0} {1} {2}", appang.rx, appang.ry, appang.rz);

        jakaAPI.destory_handler(ref handle);
    }
}
