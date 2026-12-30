using Com.Scm.Dvo;

namespace Com.Scm.Adm.DicHeader.Dvo;

/// <summary>
/// 字典分类信息
/// </summary>
public class AdmDicHeaderDvo : ScmDataDvo
{
    /// <summary>
    /// 父节点
    /// </summary>
    public long pid { get; set; }

    /// <summary>
    /// 层级
    /// </summary>
    public int layer { get; set; }

    /// <summary>
    /// 分类名称
    /// </summary>
    public string namec { get; set; }

    /// <summary>
    /// 分类标识
    /// </summary>
    public string codec { get; set; }

    /// <summary>
    /// 1=系统 2=商城
    /// </summary>
    public int types { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int od { get; set; }
}
