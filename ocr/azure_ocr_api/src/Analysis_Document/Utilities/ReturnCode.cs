using System.Xml.Serialization;


namespace Analysis_Document.Utilities
{
    public class CodeContent
    {
        [XmlElement(ElementName = "code")]
        public int? Code { get; set; }
        [XmlElement(ElementName = "message")]
        public string? Message { get; set; }
        [XmlElement(ElementName = "status")]
        public string? Status { get; set; }
    }

    public class ReturnCode
    {
        public static readonly CodeContent RC100 = new()
        {
            Code = 200,
            Message = "操作成功!",
            Status = "OK"
        };

        public static readonly CodeContent RC999 = new()
        {
            Code = 999,
            Message = "操作失败!",
            Status = "NG"
        };

        public static readonly CodeContent RC205 = new()
        {
            Code = 205,
            Message = "要创建的资料已存在!",
            Status = "NG"
        };

        public static readonly CodeContent RC206 = new()
        {
            Code = 206,
            Message = "请求参数有空值!",
            Status = "NG"
        };

        public static readonly CodeContent RC207 = new()
        {
            Code = 207,
            Message = "要进行更新的资料不存在!",
            Status = "NG"
        };
        public static readonly CodeContent RC212 = new()
        {
            Code = 212,
            Message = "要删除的资料不存在!",
            Status = "NG"
        };

        public static readonly CodeContent RC213 = new()
        {
            Code = 213,
            Message = "上传的文件为空!",
            Status = "NG"
        };

        public static readonly CodeContent RC214 = new()
        {
            Code = 214,
            Message = "上传的Excel文件Sheet Name不正确!",
            Status = "NG"
        };

        public static readonly CodeContent RC215 = new()
        {
            Code = 215,
            Message = "员工工号不存在!",
            Status = "NG"
        };

        public static readonly CodeContent RC216 = new()
        {
            Code = 216,
            Message = "Site不存在!",
            Status = "NG"
        };


        public static readonly CodeContent RC221 = new()
        {
            Code = 221,
            Message = "上传档案的日期小于本周日期.",
            Status = "NG"
        };
        public static readonly CodeContent RC200 = new()
        {
            Code = 100,
            Message = "服务开启限流保护,请稍后再试!",
            Status = "NG"
        };

        public static readonly CodeContent RC201 = new()
        {
            Code = 201,
            Message = "服务开启降级保护,请稍后再试!",
            Status = "NG"
        };

        public static readonly CodeContent RC202 = new()
        {
            Code = 202,
            Message = "热点参数限流,请稍后再试!",
            Status = "NG"
        };

        public static readonly CodeContent RC203 = new()
        {
            Code = 203,
            Message = "系统规则不满足要求,请稍后再试!",
            Status = "NG"
        };

        public static readonly CodeContent RC204 = new()
        {
            Code = 204,
            Message = "授权规则不通过,请稍后再试!",
            Status = "NG"
        };

        public static readonly CodeContent RC403 = new()
        {
            Code = 403,
            Message = "无访问权限,请联系管理员授予权限!",
            Status = "NG"
        };

        public static readonly CodeContent RC401 = new()
        {
            Code = 401,
            Message = "匿名用户访问无权限资源时的异常!",
            Status = "NG"
        };

        public static readonly CodeContent RC500 = new()
        {
            Code = 500,
            Message = "系统异常,请稍后重试!",
            Status = "NG"
        };

        public static readonly CodeContent INVALID_TOKEN = new()
        {
            Code = 2001,
            Message = "访问令牌不合法!",
            Status = "NG"
        };

        public static readonly CodeContent ACCESS_DENIED = new()
        {
            Code = 2003,
            Message = "没有权限访问该资源!",
            Status = "NG"
        };

        public static readonly CodeContent CLIENT_AUTHENTICATION_FAILED = new()
        {
            Code = 1001,
            Message = "客户端认证失败!",
            Status = "NG"
        };

        public static readonly CodeContent USERNAME_OR_PASSWORD_ERROR = new()
        {
            Code = 1002,
            Message = "用户名或密码错误!",
            Status = "NG"
        };

        public static readonly CodeContent UNSUPPORTED_GRANT_TYPE = new()
        {
            Code = 1003,
            Message = "不支持的认证模式",
            Status = "NG"
        };

        public static readonly CodeContent RC2001 = new()
        {
            Code = 2001,
            Message = "no data found!",
            Status = "NG"
        };
        public static readonly CodeContent RC2002 = new()
        {
            Code = 2002,
            Message = "query data error!",
            Status = "NG"
        };
        public static readonly CodeContent RC2003 = new()
        {
            Code = 2003,
            Message = "ea_id is null!",
            Status = "NG"
        };
        public static readonly CodeContent RC2004 = new()
        {
            Code = 2004,
            Message = "system_name is null!",
            Status = "NG"
        };
        public static readonly CodeContent RC2005 = new()
        {
            Code = 2005,
            Message = "Model key cannot be null or empty!",
            Status = "NG"
        };
        public static readonly CodeContent RC2006 = new()
        {
            Code = 2006,
            Message = "Endpoint cannot be null or empty!",
            Status = "NG"
        };
        public static readonly CodeContent RC2007 = new()
        {
            Code = 2007,
            Message = "ClientId is null or not exist!",
            Status = "NG"
        };
        public static readonly CodeContent RC2008 = new()
        {
            Code = 2008,
            Message = "Method error!",
            Status = "NG"
        };
        public static readonly CodeContent RC2009 = new()
        {
            Code = 2009,
            Message = "File cannot be null or empty!",
            Status = "NG"
        };
        public static readonly CodeContent RC2010 = new()
        {
            Code = 2010,
            Message = "File type not supported!",
            Status = "NG"
        };
        public static readonly CodeContent RC2011 = new()
        {
            Code = 2011,
            Message = "Invoice region or type cannot be null or empty!",
            Status = "NG"
        };
        public static readonly CodeContent RC2012 = new()
        {
            Code = 2012,
            Message = "Compose Model not exists!",
            Status = "NG"
        };
        public static readonly CodeContent RC2013 = new()
        {
            Code = 2013,
            Message = "Data save error!",
            Status = "NG"
        };

        public static readonly CodeContent RC2014 = new()
        {
            Code = 2014,
            Message = "ModelId length is more than 50!",
            Status = "NG"
        };

        public static readonly CodeContent RC2015 = new()
        {
            Code = 2015,
            Message = "Model data is not initial on OCR API platform",
            Status = "NG"
        };



        public readonly int code;

        /**
         * 自定义描述
         */
        public readonly string message;

        /**
         * 自定义状态
         */
        public readonly string status;


        /**
         * 构造函数
         *
         * @param code    状态码
         * @param message 描述
         * @param status  状态
         */
        public ReturnCode(int code, string message, string status)
        {
            this.code = code;
            this.message = message;
            this.status = status;
        }
    }

}