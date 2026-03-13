using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Richfood.Areas.Admin.Pages.Reports
{
    [Authorize(Roles = "Admin")]
    public class SalesModel : PageModel
    {
        private readonly IConfiguration _config;

        public SalesModel(IConfiguration config)
        {
            _config = config;
        }

        public DateTime FromDate { get; set; } = DateTime.UtcNow.AddDays(-30);
        public DateTime ToDate { get; set; } = DateTime.UtcNow;

        public List<SalesRow> Results { get; set; }

        public async Task OnGetAsync()
        {
            Results = new List<SalesRow>();
            var conn = _config.GetConnectionString("DefaultConnection");
            using var sql = new SqlConnection(conn);
            using var cmd = new SqlCommand("sp_SalesReport", sql) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@FromDate", FromDate.Date);
            cmd.Parameters.AddWithValue("@ToDate", ToDate.Date);
            await sql.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync())
            {
                Results.Add(new SalesRow { Date = rdr.GetDateTime(0), TotalSales = rdr.GetDecimal(1) });
            }
        }
    }

    public class SalesRow
    {
        public DateTime Date { get; set; }
        public decimal TotalSales { get; set; }
    }
}
