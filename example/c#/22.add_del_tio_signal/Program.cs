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

        JKTYPE.SignInfo sign_info = new JKTYPE.SignInfo();
        sign_info.sig_name = "test_sig";
        sign_info.chn_id = 1;
        sign_info.sig_type = 0;
        sign_info.value = 10;
        sign_info.frequency = 10;
        sign_info.sig_addr = 0x1;
        result = jakaAPI.add_tio_rs_signal(ref handle, sign_info);
        assert_0_or_exit(result, "add_tio_rs_signal failed.");

        int size = 16;
        JKTYPE.SignInfo[] sign_info_arr = new JKTYPE.SignInfo[size];
        for (ulong i = 0; i < 16; i++)
        {
            sign_info_arr[i] = new JKTYPE.SignInfo();
        }
        result = jakaAPI.get_rs485_signal_info(ref handle, sign_info_arr, ref size);
        assert_0_or_exit(result, "get_rs485_signal_info failed.");

        for (int i = 0; i < size; i++)
        {
            var sinfo = sign_info_arr[i];
            Console.WriteLine("name: {0} chn_id:{1}", sinfo.sig_name, sinfo.chn_id);
        }

        result = jakaAPI.del_tio_rs_signal(ref handle, sign_info.sig_name);
        assert_0_or_exit(result, "del_tio_rs_signal failed.");

        jakaAPI.destory_handler(ref handle);
    }
}