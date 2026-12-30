using Com.Scm.Dvo;

namespace Com.Scm.Adm.DicDetail.Dvo;

/// <summary>
/// 字典信息表
/// </summary>
public class AdmDicDetailDvo : ScmDataDvo
{
    /// <summary>
    /// 分类编号
    /// </summary>
    public long dic_header_id { get; set; }

    /// <summary>
    /// 值
    /// </summary>
    public int value { get; set; }

    /// <summary>
    /// 键（可选）
    /// </summary>
    public string codec { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string namec { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int od { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string remark { get; set; }

    /// <summary>
    /// 标记 1=默认  2=其他
    /// </summary>
    public int tag { get; set; }

    /// <summary>
    /// 分类
    /// </summary>
    public int cat { get; set; }
}
