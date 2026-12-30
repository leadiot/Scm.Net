using Com.Scm.Dto;
using System.ComponentModel.DataAnnotations;

namespace Com.Scm.Sys.SysAdvColumn.Dto;

/// <summary>
/// 广告位栏目表
/// </summary>
public class SysAdvColumnDto : ScmDto
{
    /// <summary>
    /// 上级栏目（0=顶级）
    /// </summary>
    public long pid { get; set; }

    /// <summary>
    /// 层级
    /// </summary>
    public int layer { get; set; } = 1;

    /// <summary>
    /// 栏目名称
    /// </summary>
    [Required]
    [StringLength(32)]
    public string namec { get; set; }

    /// <summary>
    /// 栏目类型
    /// </summary>
    [StringLength(50)]
    public string flag { get; set; }

    /// <summary>
    /// 栏目宽度
    /// </summary>
    public int width { get; set; }

    /// <summary>
    /// 栏目高度
    /// </summary>
    public int height { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int od { get; set; }

    /// <summary>
    /// 栏目说明
    /// </summary>
    [StringLength(512)]
    public string remark { get; set; }

    /// <summary>
    /// 站点ID
    /// </summary>
    public long site_id { get; set; }
}
