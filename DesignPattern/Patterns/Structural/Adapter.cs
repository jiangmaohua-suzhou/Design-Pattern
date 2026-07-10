using System;

namespace DesignPattern.Patterns.Structural
{
    /// <summary>
    /// 适配器模式 (Adapter)
    /// 将一个类的接口转换成客户希望的另一个接口，使原本不兼容的类可以一起工作。
    /// 适用场景：集成第三方库、遗留系统接口适配。
    /// </summary>
    public static class AdapterDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 适配器模式 (Adapter) ===");

            IJsonSerializer serializer = new LegacyXmlAdapter(new LegacyXmlSerializer());
            var json = serializer.Serialize(new { Name = "Alice", Age = 25 });
            Console.WriteLine(json);
        }
    }

    // 目标接口：客户端期望 JSON
    public interface IJsonSerializer
    {
        string Serialize(object data);
    }

    // 遗留系统：只支持 XML
    public class LegacyXmlSerializer
    {
        public string ToXml(string name, int age)
            => $"<user><name>{name}</name><age>{age}</age></user>";
    }

    // 适配器：将 XML 接口适配为 JSON 接口
    public class LegacyXmlAdapter : IJsonSerializer
    {
        private readonly LegacyXmlSerializer _legacy;

        public LegacyXmlAdapter(LegacyXmlSerializer legacy)
        {
            _legacy = legacy;
        }

        public string Serialize(object data)
        {
            dynamic d = data;
            var xml = _legacy.ToXml(d.Name, d.Age);
            // 简化演示：假装转换成了 JSON
            return $"{{ \"xml\": \"{xml}\" }}";
        }
    }
}
