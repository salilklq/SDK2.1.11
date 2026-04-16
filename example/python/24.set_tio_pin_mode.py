import __common

def main():
    rc = jkrc.RC("192.168.137.152")
    rc.login()
    print(rc.set_tio_pin_mode(0, 0x11))
    print(rc.get_tio_pin_mode(0))
    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()