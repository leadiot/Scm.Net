using Com.Scm.Dto;
using System.ComponentModel.DataAnnotations;

namespace Com.Scm.Sys.SysAdvInfo.Dto;

/// <summary>
/// 广告位信息表
/// </summary>
public class SysAdvInfoDto : ScmDto
{
    /// <summary>
    /// 栏目Id
    /// </summary>
    [Required]
    public long column_id { get; set; }

    /// <summary>
    /// 广告名称
    /// </summary>
    [Required]
    [StringLength(128)]
    public string title { get; set; }

    /// <summary>
    /// 广告位类型
    /// </summary>
    [Required]
    public int types { get; set; } = 1;

    /// <summary>
    /// 广告位图片
    /// </summary>
    [StringLength(128)]
    public string image_url { get; set; }

    /// <summary>
    /// 连接地址
    /// </summary>
    [StringLength(128)]
    public string link_url { get; set; }

    /// <summary>
    /// 跳转方式
    /// </summary>
    [Required]
    [StringLength(32)]
    public string target { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(512)]
    public string remark { get; set; }

    /// <summary>
    /// 广告位代码
    /// </summary>
    [StringLength(512)]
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
    /// 结束时间（与表字段 end__time 保持一致）
    /// </summary>
    public long end__time { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    [Required]
    public int od { get; set; } = 1;

    /// <summary>
    /// 广告点击率
    /// </summary>
    public int hits { get; set; }
}
