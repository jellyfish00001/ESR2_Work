using System;

namespace ERS.DTO
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
    public class IgnoreTimeZoneConvertAttribute : System.Attribute // 修正：明確指定 System.Attribute
    {
    }

}
