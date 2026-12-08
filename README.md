# Unity 2D 横版动作角色控制 Demo

一个用 Unity 和 C# 制作的动作原型，可体验横向移动、跳跃、空中和地面冲刺、两段普攻以及冲刺接攻击。角色行为通过有限状态机组织，Animator 的动画事件通知攻击状态结束，Cinemachine 驱动场景跟随和视差背景。

## 启动

1. 在 Unity Hub 中选择此仓库目录，使用 **Unity 6.6（6000.6.11f1）** 打开。Windows 上建议将仓库克隆到较短的路径，方便 Unity 导入资源包。
2. 等待 Unity 导入资源与包后，打开 `Assets/Scenes/SampleScene.unity`，点击 **Play**。
3. 用 **A / D** 或 **← / →** 移动，**K** 跳跃，**Space** 冲刺，**J** 攻击。冲刺期间按 **J** 可在冲刺结束且着地时接冲刺攻击。

角色也支持滑墙和蹬墙跳。SampleScene 当前保留地面碰撞，测试墙面动作时可加入带 **BoxCollider2D** 的 **Wall** 层物体，空中贴墙后用 **W / S** 调整下滑速度，用 **L** 蹬墙跳。

## 素材

环境使用 Ansimuz 的 Sunny Land 背景与地形贴图，按 CC0 1.0 发布。[作者的 CC0 下载页](https://opengameart.org/content/sunny-land-2d-pixel-art-pack)

公开版本使用自行绘制的机器人精灵表，沿用原工程的动画切片引用和动作事件。[本地版本使用的 Clembod 角色素材](https://clembod.itch.io/warrior-free-animation-set)
