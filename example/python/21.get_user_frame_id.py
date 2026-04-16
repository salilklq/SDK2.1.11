
import __common

def main():
    rc = jkrc.RC("192.168.137.152")
    rc.login()

    print(rc.get_user_frame_data(1))

    rc.logout()

if __name__ == '__main__':
    __common.init_env()
    import jkrc

    main()