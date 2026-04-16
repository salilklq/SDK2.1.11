# Windows Python3 示例说明

本文档只介绍 Windows 平台下的 Python3 驱动使用方式，重点是 `30.home_and_waypoints.py`。

## 1. 环境要求

- 操作系统：Windows x64
- Python：`3.10 x64`
- SDK Python 模块目录：`Windows/python3/x64`

注意：

- 当前 SDK 中的 `jkrc.pyd` 已验证可在 `Python 3.10` 下导入。
- `Python 3.13` 下会导入失败，不建议使用。

## 2. 相关文件

- 主示例：`example/python/30.home_and_waypoints.py`
- 启动脚本：`run_home_and_waypoints.bat`
- Python 模块：`Windows/python3/x64/jkrc.pyd`

## 3. 示例 30 做什么

`30.home_and_waypoints.py` 是一个最小可用的关节运动示例，流程如下：

1. 连接机器人控制器
2. 机器人上电
3. 机器人使能
4. 运动到初始姿态
5. 依次运动到几个预设关节姿态
6. 最后回到初始姿态
7. 退出前自动下使能、下电、断开连接

脚本当前使用的姿态角来源于示教器安全设置页面。

## 4. 当前姿态配置

脚本里当前定义了三组关节角，单位都是`度`：

```python
FACTORY_JOINT_DEG = [-90, 0, 152, 120, 0, 0]
OPEN_JOINT_DEG = [0, 90, 0, 30, 90, 0]
INITIAL_JOINT_DEG = [-90, 0, 152, 120, 0, 0]
```

说明：

- `FACTORY_JOINT_DEG`：出厂姿态
- `OPEN_JOINT_DEG`：打开姿态
- `INITIAL_JOINT_DEG`：初始姿态

脚本执行时使用绝对关节运动。

如果某个姿态和上一个姿态完全相同，脚本会自动跳过，避免重复运动。

## 5. 运行前需要修改的内容

打开 `example/python/30.home_and_waypoints.py`，确认这项配置：

```python
ROBOT_IP = "10.5.5.100"
```

把它改成你的机器人控制器 IP。

## 6. SDK 路径为什么是通用的

脚本没有写死电脑上的绝对目录，而是通过当前脚本路径自动计算 SDK 模块目录：

```python
SDK_DIR = str(Path(__file__).resolve().parents[2] / "Windows" / "python3" / "x64")
```

这表示：

- 只要整个 SDK 文件夹结构不变
- 不管 SDK 放在 `D:`、`E:` 还是别的电脑目录下
- 都可以自动找到 `jkrc.pyd`

## 7. 运行方式

推荐在 SDK 根目录运行。

方式一：直接运行 Python 脚本

```powershell
py -3.10 .\example\python\30.home_and_waypoints.py
```

方式二：运行批处理脚本

```powershell
.\run_home_and_waypoints.bat
```

也可以直接双击：

- `run_home_and_waypoints.bat`

## 8. 运动参数说明

脚本中有两个常用参数：

```python
JOINT_SPEED_RAD = 0.5
DWELL_SECONDS = 1.0
```

说明：

- `JOINT_SPEED_RAD`：关节速度，单位 `rad/s`
- `DWELL_SECONDS`：每个点到位后的停留时间，单位 `s`

如果你想让机械臂运动更慢、更安全，可以把速度改小，例如：

```python
JOINT_SPEED_RAD = 0.2
```

## 9. 返回值和错误处理

SDK 接口通常返回元组，例如：

- 成功：`(0,)` 或 `(0, data)`
- 失败：`(-1,)`、`(-3,)` 等

脚本里的 `check()` 会在返回值不是 `0` 时直接抛出异常，便于快速定位问题。

常见错误码：

- `0`：成功
- `-3`：通信失败，通常是 IP 不通或网线/网段有问题
- `-5`：急停
- `-6`：未上电
- `-7`：未使能
- `-20`：碰撞保护
- `-22`：软限位

## 10. 登录失败怎么排查

如果出现：

```text
RuntimeError: login failed
```

优先检查下面几项：

1. 机器人控制器 IP 是否正确
2. 电脑和控制器是否在同一网段
3. 网线是否正常，网口灯是否亮
4. Windows 网卡是否已经手动配置静态 IP
5. 机器人控制器是否已经完全启动完成
6. 控制器是否允许 SDK/外部控制连接

可以先在 PowerShell 中测试网络：

```powershell
ping 10.5.5.100
```

如果 `ping` 都不通，SDK 一般也无法登录。

## 11. 安全建议

- 第一次运行时，把 `JOINT_SPEED_RAD` 调低
- 先空载测试，不要先装工件
- 先确认当前姿态到目标姿态的路径不会撞机
- 机械臂附近不要站人
- 随时准备急停

## 12. 后续可扩展内容

这个示例适合作为起点，后面可以继续扩展成：

- 多个示教点循环运行
- 抓取放置流程
- IO 控制夹爪
- 先回安全点再执行任务
- 从命令行传入机器人 IP 和速度参数
