using System.Collections.Generic;
using System.Threading.Tasks;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class TinhTrangBLL
    {
        private readonly TinhTrangDAL _dal = new TinhTrangDAL();

        public async Task<List<TinhTrang>> LayTatCaAsync()
        {
            return await _dal.LayTatCaAsync();
        }
    }
}