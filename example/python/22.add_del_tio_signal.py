
import __common

def main():
    rc = jkrc.RC("192.168.137.152")
    rc.login()

    sign_info = {
        'sig_name': '1234',
        'chn_id': 1,
        'sig_type': 10,
        'value': 10,
        'frequency': 5,
        'sig_addr': 1
    }
    print(rc.add_tio_rs_signal(sign_info))

    print(rc.get_rs485_signal_info())

    print(rc.del_tio_rs_signal('1234'))

    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()