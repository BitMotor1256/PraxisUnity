using NUnit.Framework;
using Praxis.Runtime;

namespace Praxis.Tests.EditMode
{
    /// <summary>
    /// 脚手架冒烟测试。
    ///
    /// 目的仅为验证：
    /// 1. Praxis.Tests.EditMode 程序集能引用 Praxis.Runtime 与 Praxis.Editor
    /// 2. NUnit 依赖正确解析
    /// 3. Test Runner 能发现并执行用例
    ///
    /// 全部通过即说明脚手架装配正确，与本项目功能无关。
    /// </summary>
    public class PraxisSmokeTests
    {
        [Test]
        public void RuntimeAssembly_IsReferencedAndLoadable()
        {
            Assert.AreEqual("com.bitmotor.praxis", PraxisRuntimeInfo.PackageName,
                "Praxis.Runtime 程序集未被正确引用");
        }

        [Test]
        public void TestEnvironment_RunsInEditor()
        {
            Assert.IsTrue(UnityEngine.Application.isEditor,
                "EditMode 测试应运行于编辑器环境");
        }
    }
}
