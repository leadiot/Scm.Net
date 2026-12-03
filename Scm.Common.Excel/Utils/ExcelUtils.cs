using MiniExcelLibs;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Com.Scm.Utils
{
    public class ExcelUtils
    {
        public static async Task<List<T>> Read<T>(Stream stream) where T : class, new()
        {
            var list = new List<T>();
            await foreach (var item in stream.QueryAsync<T>())
            {
                list.Add(item);
            }
            return list;
        }
    }
}