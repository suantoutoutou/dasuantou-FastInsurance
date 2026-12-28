# 编译和校验 · Build and verify

使用 .NET 10 SDK、Python 3.10+ 和自备的 SPT 5.0.0。解压源码包，在含 package.py 的目录执行以下命令，把路径换成本机 SPT_Runtime 目录。构建不要求安装 Fika。

```powershell
python package.py "D:\SPT\SPT_Runtime"
```

脚本从本机引用 SPT 程序集，读取 SPT_Data/configs/insurance.json 作为测试输入。测试在内存中运行，不启动服务器，不访问玩家档案。31 项检查涵盖预设、参数边界、旧版冲突识别、按玩家延迟与多商人排除复查。脚本将玩家包、源码包和 SHA256.txt 写到 dist，不会安装或上传文件。服务端集成测试和真人联测范围另见 TESTING.md。

Use the .NET 10 SDK, Python 3.10+ and a local SPT 5.0.0 runtime. Run the command above from the source root with your own SPT_Runtime path. No Fika installation or remote package restore is required. The build reads local reference assemblies and insurance settings. It runs offline regression checks without starting a server or loading profiles, then creates both archives and a SHA-256 manifest under dist. See TESTING.md for independent integration checks and pending live tests. Keep the complete corresponding source and license with any future public release as described in LICENSE.md.

Build the distribution DLL against 5.0.0 to keep the minimum assembly reference at 5.0.0. Run the same tests against a separate 5.0.1 runtime for patch compatibility.

分发版使用 5.0.0 编译，以便两个版本都能加载。可在独立副本使用 5.0.1 运行相同的测试。
