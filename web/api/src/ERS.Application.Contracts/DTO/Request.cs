namespace ERS.DTO
{
    public class Request<T>
    {
        public int pageIndex { get; set; } = 1; // 当前页数
        public int pageSize { get; set; } = 10; // 每页记录数
        public bool pageOpen { get; set; } = false ; // 是否不管分頁抓取總數
        public T data { get; set; }
    }
}