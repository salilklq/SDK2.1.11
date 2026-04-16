
import __common

def main():
    rc = jkrc.RC("172.30.3.13")
    rc.login()
    chnid = 1
    rc.send_tio_rs_command(chnid, bytearray([1, 6, 1, 3, 3, 192]))
    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()