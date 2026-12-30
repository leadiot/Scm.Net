using Com.Scm.Dvo;

namespace Com.Scm.Sys.SysAdvColumn.Dvo;

/// <summary>
/// 广告位栏目表
/// </summary>
public class SysAdvColumnDvo : ScmDataDvo
{
    /// <summary>
    /// 父编号
    /// </summary>
    public long pid { get; set; }

    /// <summary>
    /// 层级
    /// </summary>
    public int layer { get; set; }

    /// <summary>
    /// 栏目名称
    /// </summary>
    public string namec { get; set; }

    /// <summary>
    /// 栏目类型
    /// </summary>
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
    public string remark { get; set; }

    /// <summary>
    /// 站点ID
    /// </summary>
    public long site_id { get; set; }
}
