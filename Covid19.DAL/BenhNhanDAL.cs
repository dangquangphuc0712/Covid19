using System.Collections.Generic;
using System.Threading.Tasks;
using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        public async Task<List<BenhNhan>> LayTheoTinhTrangAsync(int maTT)
        {
            using var context = new Covid19Context();
            return await context.BenhNhans
                .Where(b => b.MaTT == maTT)
                .ToListAsync();
        }
        public async Task<List<BenhNhan>> LayTatCaKemTinhTrangAsync()
        {
            using var context = new Covid19Context();
            return await context.BenhNhans
                .Include(b => b.TinhTrang)
                .ToListAsync();
        }

        public async Task<List<BenhNhan>> LayTatCaAsync()
        {
            using var context = new Covid19Context();
            return await context.BenhNhans.ToListAsync();
        }

        public async Task<BenhNhan?> TimTheoMaAsync(string maBN)
        {
            using var context = new Covid19Context();
            return await context.BenhNhans.FindAsync(maBN);
        }

        public async Task ThemAsync(BenhNhan bn)
        {
            using var context = new Covid19Context();
            context.BenhNhans.Add(bn);
            await context.SaveChangesAsync();
        }

        public async Task CapNhatAsync(BenhNhan bnMoi)
        {
            using var context = new Covid19Context();
            BenhNhan? bn = await context.BenhNhans.FindAsync(bnMoi.MaBN);
            if (bn != null)
            {
                bn.TenBN = bnMoi.TenBN;
                bn.MaTT = bnMoi.MaTT;
                bn.GhiChu = bnMoi.GhiChu;
                bn.BNTXG = bnMoi.BNTXG;
                await context.SaveChangesAsync();
            }
        }
    }
}