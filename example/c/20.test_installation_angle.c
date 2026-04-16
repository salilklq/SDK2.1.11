#include <jakaAPI.h>

#define STDERR stderr
#define STDOUT stdout

int main()
{
    JKHD hd;
    errno_t ret = create_handler("192.168.137.152", &hd);
    if (ret != ERR_SUCC)
    {
        fprintf(STDERR, "create handler failed.\n");
        return -1;
    }

    power_on(&hd);

    ret = set_installation_angle(&hd, 0, 180);
    if (ret != ERR_SUCC)
    {
        fprintf(STDERR, "set installation angle failed.\n");
        return -1;
    }

    Quaternion quat;
    Rpy rpy;
    ret = get_installation_angle(&hd, &quat, &rpy);
    if (ret != ERR_SUCC)
    {
        fprintf(STDERR, "get installation angle failed.\n");
        return -1;
    }

    fprintf(STDOUT, "installation angle:\n");
    fprintf(STDOUT, "rpy: rx: %lf, rz: %lf\n", rpy.rx, rpy.rz);
    fprintf(STDOUT, "quat: x: %lf, y: %lf, z: %lf, s: %lf\n", quat.x, quat.y, quat.z, quat.s);

    ret = destory_handler(&hd);
    if (ret != ERR_SUCC)
    {
        fprintf(STDERR, "destory handler failed.\n");
        return -1;
    }

    return 0;
}