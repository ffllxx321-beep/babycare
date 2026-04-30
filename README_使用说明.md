# SY335BH-S 原生 Revit 参数化族生成说明

> 说明：当前仓库是小程序工程，不包含 Revit 二进制环境，因此本次交付为**可编译的 Revit Add-in 源码 + 参数与建模说明**。在安装 Revit 的 Windows 环境编译并执行后，将生成 `SY335BH-S_Excavator_Parametric.rfa` 骨架文件，并按本文步骤补全嵌套族细节。

## 1. 交付内容

- `revit/SY335BH-S-FamilyGenerator/`：C# Revit 插件工程。
- `README_使用说明.md`：使用说明。
- `参数说明.md`：实例参数、类型参数、可见性参数定义。
- `材质说明.md`：材质参数定义与映射建议。

## 2. 环境要求

- Autodesk Revit 2024（或将 csproj 的 API 引用改为你的 Revit 版本）
- Visual Studio 2022（.NET Framework 4.8）

## 3. 编译与安装

1. 用 VS 打开 `revit/SY335BH-S-FamilyGenerator/SY335BH-S-FamilyGenerator.csproj`。
2. 确认 RevitAPI.dll / RevitAPIUI.dll 路径存在。
3. 编译后将 DLL 放到：
   - `C:\RevitAddins\SY335BH-S-FamilyGenerator\SY335BH-S-FamilyGenerator.dll`
4. 将 `revit/SY335BH-S-FamilyGenerator/SY335BH-S-FamilyGenerator.addin` 复制到：
   - `%AppData%\Autodesk\Revit\Addins\2024\`

## 4. 生成族文件

1. 启动 Revit。
2. 执行外部命令 **SY335BH-S Family Generator**。
3. 插件会自动创建 Generic Model 主族骨架并保存：
   - `Desktop\SY335BH-S_Excavator_Parametric.rfa`

## 5. 族内二次完善（必须）

插件已建立核心参数与骨架参考线；为了达到你要求的精细度，请继续在族编辑器中补全嵌套族：

- TrackAssembly（高细节履带板，每侧 49 块）
- UpperAssembly
- Cab（玻璃分片、窗框、座椅、操纵杆、显示屏）
- Boom
- Stick
- Bucket（侧板、肋板、齿座、斗齿）
- HydraulicCylinder
- HydraulicHose
- DecalPlate

并在主族中通过角度标注关联以下实例参数：

- `SY_UpperSwingAngle`
- `SY_BoomAngle`
- `SY_StickAngle`
- `SY_BucketAngle`

## 6. 验收检查建议

- 在项目中载入族后，直接在实例属性改姿态角，几何应立即更新。
- 运输姿态尺寸核对：长 10700、宽 3190、高 3470（mm，允许 1% 误差）。
- 材质参数可在项目中替换，并可视区分车身黄、履带黑、玻璃与液压金属。

