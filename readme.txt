【说明】
1、有关软件的介绍及部署文档，请访问：https://gitee.com/leadiot/scm.net。
2、本压缩包为服务端应用，在您部署运行并登录系统后，在“下载中心”菜单里可以下载各平台的应用。
3、系统默认的登录方式：
用户：admin
口令：123456
端口：9999

【Windows下运行方式】
1、下载.Net Core Runtime 10.0并安装。
2、双击Scm.Net.exe启动服务；

【Ubuntu下运行方式】
1、更新安装源：
sudo apt update
2、安装unzip:
audo apt install -y unzip
3、解压文件：
unzip Scm.Web.zip -d ./scm
4、安装.Net Core Runtime 10.0：
sudo apt install -y aspnetcore-runtime-10.0
5、启动服务：
dotnet Scm.Net.dll

问题：
1、如果系统提示：Command 'dotnet' not found，请执行：sudo ln -s /usr/bin/dotnet /usr/local/bin/dotnet
