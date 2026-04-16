#include <JAKAZuRobot.h>
#include <iostream>

int main()
{
    JAKAZuRobot robot;
    robot.login_in("192.168.137.152");


    robot.login_out();
    return 0;
}