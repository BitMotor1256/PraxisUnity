using UnityEditor;
using UnityEngine;

namespace Praxis.Editor
{
    /// <summary>
    /// 编辑器侧最小入口。
    ///
    /// 唯一用途：让 <c>Praxis.Editor.asmdef</c> 拥有至少一个源文件，
    /// 从而触发程序集生成。同时提供一个可手动点击的验证入口。
    ///
    /// 不承载任何业务逻辑，脚手架验证通过后可随时删除。
    /// </summary>
    internal static class PraxisEditorBootstrap
    {
        private const string MenuPath = "Tools/Praxis/About";

        [MenuItem(MenuPath)]
        private static void ShowAbout()
        {
            EditorUtility.DisplayDialog(
                "Praxis",
                string.Format("{0} v{1}\nUnity {2}",
                    Runtime.PraxisRuntimeInfo.PackageName,
                    Runtime.PraxisRuntimeInfo.Version,
                    Application.unityVersion),
                "OK");
        }
    }
}
