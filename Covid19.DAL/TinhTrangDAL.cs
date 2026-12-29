using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class TinhTrangDAL
    {
        public async Task<List<TinhTrang>> LayTatCaAsync()
        {
            using var context = new Covid19Context();
            return await context.TinhTrangs.OrderBy(t => t.MaTT).ToListAsync();
        }
    }
}