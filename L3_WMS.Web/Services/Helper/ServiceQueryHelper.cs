using System.Text;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services.Helper
{
    public static class ServiceQueryHelper
    {
        public static string BuildQuery(GridFilter? filter, GridSort? sort)
        {
            var query = new StringBuilder();

            if (filter is not null)
            {
                if (!string.IsNullOrWhiteSpace(filter.Field))
                {
                    query.Append($"&filter.Field={Uri.EscapeDataString(filter.Field)}");
                }
                if (!string.IsNullOrWhiteSpace(filter.Operator))
                {
                    query.Append($"&filter.Operator={Uri.EscapeDataString(filter.Operator)}");
                }
                if (!string.IsNullOrWhiteSpace(filter.Value))
                {
                    query.Append($"&filter.Value={Uri.EscapeDataString(filter.Value)}");
                }
            }

            if (sort is not null)
            {
                if (!string.IsNullOrWhiteSpace(sort.Field))
                {
                    query.Append($"&sort.Field={Uri.EscapeDataString(sort.Field)}");
                }
                if (!string.IsNullOrWhiteSpace(sort.Direction))
                {
                    query.Append($"&sort.Direction={Uri.EscapeDataString(sort.Direction)}");
                }
            }

            return query.ToString();
        }
    }
}