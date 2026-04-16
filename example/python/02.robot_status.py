
import __common
import sys
import os
# 强制添加jkrc所在路径（核心代码）
sys.path.append(r"D:\1\SDK2.1.11\Windows\python3\x64")

# 以下是原脚本代码
import jkrc
import time

def main():
    rc = jkrc.RC("192.168.137.164")
    rc.login()

    ret = robot.get_robot_status()
    print(ret)

    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()