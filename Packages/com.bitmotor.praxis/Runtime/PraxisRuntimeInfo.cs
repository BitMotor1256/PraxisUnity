namespace Praxis.Runtime
{
    /// <summary>
    /// 程序集标识类。
    ///
    /// 唯一用途：让 <c>Praxis.Runtime.asmdef</c> 拥有至少一个源文件，
    /// 从而触发程序集生成，使编译链路可被验证。
    ///
    /// 不承载任何业务逻辑，脚手架验证通过后可随时删除。
    /// </summary>
    public static class PraxisRuntimeInfo
    {
        /// <summary>UPM 包名。</summary>
        public const string PackageName = "com.bitmotor.praxis";

        /// <summary>包版本，与 package.json 保持一致。</summary>
        public const string Version = "0.1.0";
    }
}
