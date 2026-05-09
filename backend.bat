set basePath=%~dp0
echo 当前路径是: %basePath%
echo --------------------------------
echo 编译后台程序
del /S /Q %basePath%release\zlinkweb\*
dotnet publish   %basePath%backend\Zlink.Web\Zlink.Web.csproj --configuration Release --self-contained --runtime linux-x64 --output %basePath%release\zlinkweb\linux64

dotnet publish  %basePath%backend\Zlink.Web\Zlink.Web.csproj --configuration Release  --self-contained --runtime win-x64 --output %basePath%release\zlinkweb\win64
pause