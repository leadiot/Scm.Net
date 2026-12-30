using Com.Scm.Dvo;

namespace Com.Scm.Sys.SysAdvInfo.Dvo;

/// <summary>
/// 广告位信息表
/// </summary>
public class SysAdvInfoDvo : ScmDvo
{
    /// <summary>
    /// 栏目Id
    /// </summary>
    public long column_id { get; set; }

    /// <summary>
    /// 广告名称
    /// </summary>
    public string title { get; set; }

    /// <summary>
    /// 广告位类型
    /// </summary>
    public int types { get; set; }

    /// <summary>
    /// 广告位图片
    /// </summary>
    public string image_url { get; set; }

    /// <summary>
    /// 连接地址
    /// </summary>
    public string link_url { get; set; }

    /// <summary>
    /// 跳转方式
    /// </summary>
    public string target { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string remark { get; set; }

    /// <summary>
    /// 广告位代码
    /// </summary>
    public string codes { get; set; }

    /// <summary>
    /// 是否开启时间限制
    /// </summary>
    public bool time_limit { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public long begin_time { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public long end__time { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int od { get; set; }

    /// <summary>
    /// 广告点击率
    /// </summary>
    public int hits { get; set; }
}
