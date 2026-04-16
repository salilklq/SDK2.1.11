
import __common

def main():
    rc = jkrc.RC("192.168.137.152")
    rc.login()
    print(rc.send_tio_rs_command(0, bytearray([192, 1, 2, 3, 4])))
    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()