import math
import os
from pathlib import Path
import sys
import time


SDK_DIR = str(Path(__file__).resolve().parents[2] / "Windows" / "python3" / "x64")
ROBOT_IP = "10.5.5.100"

# Angles copied from the controller safety page, unit: degree.
FACTORY_JOINT_DEG = [-90, 0, 152, 120, 0, 0]
OPEN_JOINT_DEG = [0, 90, 0, 30, 90, 0]
INITIAL_JOINT_DEG = [-90, 0, 152, 120, 0, 0]

HOME_JOINT_DEG = INITIAL_JOINT_DEG
NAMED_JOINT_POSES_DEG = [
    ("factory", FACTORY_JOINT_DEG),
    ("open", OPEN_JOINT_DEG),
    ("initial", INITIAL_JOINT_DEG),
]

JOINT_SPEED_RAD = 0.5
DWELL_SECONDS = 1.0


def deg_to_rad_list(values):
    return [math.radians(value) for value in values]


def check(ret, name):
    if ret[0] != 0:
        raise RuntimeError(f"{name} failed: {ret}")
    return ret[1] if len(ret) > 1 else None


def print_joint_position(rc, title):
    ret = rc.get_joint_position()
    if ret[0] == 0 and len(ret) > 1:
        joint_rad = ret[1]
        joint_deg = [round(math.degrees(value), 3) for value in joint_rad]
        print(f"{title}: {joint_deg}")
    else:
        print(f"{title}: read failed -> {ret}")


def move_joint_abs(rc, joint_deg, name):
    joint_rad = deg_to_rad_list(joint_deg)
    print(f"move to {name}: {joint_deg}")
    check(rc.joint_move(joint_rad, 0, True, JOINT_SPEED_RAD), f"joint_move {name}")
    print_joint_position(rc, f"arrived {name}")


def main():
    if not Path(SDK_DIR).exists():
        raise FileNotFoundError(f"SDK dir not found: {SDK_DIR}")

    os.add_dll_directory(SDK_DIR)
    sys.path.append(SDK_DIR)

    import jkrc

    rc = jkrc.RC(ROBOT_IP)

    try:
        check(rc.login(), "login")
        check(rc.power_on(), "power_on")
        check(rc.enable_robot(), "enable_robot")

        print_joint_position(rc, "current joint")

        move_joint_abs(rc, HOME_JOINT_DEG, "home")
        time.sleep(DWELL_SECONDS)

        previous_pose = HOME_JOINT_DEG
        for name, waypoint in NAMED_JOINT_POSES_DEG:
            if waypoint == previous_pose:
                print(f"skip {name}: same as previous pose")
                continue

            move_joint_abs(rc, waypoint, name)
            previous_pose = waypoint
            time.sleep(DWELL_SECONDS)

        move_joint_abs(rc, HOME_JOINT_DEG, "home")

    finally:
        try:
            rc.disable_robot()
        except Exception:
            pass
        try:
            rc.power_off()
        except Exception:
            pass
        try:
            rc.logout()
        except Exception:
            pass


if __name__ == "__main__":
    main()
