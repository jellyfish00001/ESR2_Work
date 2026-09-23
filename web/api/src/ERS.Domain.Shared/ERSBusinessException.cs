using System;

namespace ERS;

/// <summary>
/// 当整个请求需要控制 Table数据修改同步时   抛出此异常
/// 例如：填单提交，特别是控制状态的地方
/// </summary>
public class ERSBusinessException : Exception
{
    public ERSBusinessException(string message, Exception inner) : base(message, inner) { }
    public ERSBusinessException(string message) : base(message) { }
    public override string Message
    {
        get
        {
            return base.Message;
        }
    }
}
