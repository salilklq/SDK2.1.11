
import __common
import sys
import os

# 把 jkrc.pyd 所在的路径添加到 Python 搜索路径
jkrc_path = os.path.abspath(r"D:\1\SDK2.1.11\Windows\python3\x64")
sys.path.append(jkrc_path)

# 然后再导入 jkrc
import jkrc

def main():
    rc = jkrc.RC("192.168.137.164")
    rc.login()
    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()