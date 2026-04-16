import __common

def main():
    rc = jkrc.RC("192.168.137.152")
    rc.login()
    print(rc.set_rs485_chn_mode(0, 1))
    print(rc.get_rs485_chn_mode(0))
    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()