using Com.Scm.Enums;

namespace Com.Scm.Sys.Notes.Dvo
{
    /// <summary>
    /// 
    /// </summary>
    public class NotesSearchRequest : ScmSearchPageRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long cat_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ScmNotesTypeEnum types { get; set; }
    }
}
