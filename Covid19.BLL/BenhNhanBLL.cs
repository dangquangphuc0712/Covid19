using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    //  hiển thị đúng 4 cột lên DataGridView
    public class BenhNhanHienThi
    {
        [DisplayName("Mã BN")]
        public string MaBN { get; set; } = string.Empty;

        [DisplayName("Tên BN")]
        public string TenBN { get; set; } = string.Empty;

        [DisplayName("Tình Trạng")]
        public string TenTT { get; set; } = string.Empty;

        [DisplayName("F")]
        public string F { get; set; } = string.Empty;

        
        [Browsable(false)]
        public int MaTT { get; set; }

        [Browsable(false)]
        public string? GhiChu { get; set; }

        [Browsable(false)]
        public string? BNTXG { get; set; }
    }

    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL _dal = new BenhNhanDAL();

        public async Task<List<BenhNhanHienThi>> LayDanhSachHienThiAsync()
        {
            List<BenhNhan> ds = await _dal.LayTatCaKemTinhTrangAsync();
            Dictionary<string, BenhNhan> dict = ds.ToDictionary(b => b.MaBN);

            return ds.Select(b => new BenhNhanHienThi
            {
                MaBN = b.MaBN,
                TenBN = b.TenBN,
                TenTT = b.TinhTrang?.TenTT ?? "",
                F = TinhF(b, dict),
                MaTT = b.MaTT,
                GhiChu = b.GhiChu,
                BNTXG = b.BNTXG
            }).ToList();
        }

        // Thuật toán tính F0, F1, F2... (Câu 3)
        public string TinhF(BenhNhan bn, Dictionary<string, BenhNhan> dict)
        {
            int cap = 0;
            string? nguon = bn.BNTXG;
            HashSet<string> daDuyet = new HashSet<string> { bn.MaBN };

            while (!string.IsNullOrWhiteSpace(nguon))
            {
                if (daDuyet.Contains(nguon)) return ""; // Tránh vòng lặp
                if (!dict.TryGetValue(nguon, out BenhNhan? bnNguon)) return ""; // Không tìm thấy nguồn -> để trống

                daDuyet.Add(nguon);
                cap++;
                nguon = bnNguon.BNTXG;
            }
            return $"F{cap}";
        }

        public async Task<List<string>> LayDanhSachMaBenhNhanChoComboBoxAsync()
        {
            List<BenhNhan> ds = await _dal.LayTatCaAsync();
            List<string> ketQua = new List<string> { "" }; // Dòng đầu tiên mặc định để trống
            ketQua.AddRange(ds.Select(b => b.MaBN));
            return ketQua;
        }

        // Xử lý nút Cập Nhật (Câu 5): Validate -> Thêm mới hoặc Cập nhật
        public async Task LuuAsync(BenhNhan bn)
        {
            if (string.IsNullOrWhiteSpace(bn.MaBN) || string.IsNullOrWhiteSpace(bn.TenBN))
                throw new ArgumentException("Vui lòng nhập đầy đủ thông tin bệnh nhân!");

            if (bn.MaBN.Trim().Length != 6)
                throw new ArgumentException("Mã bệnh nhân phải có 6 kí tự!");

            if (!string.IsNullOrWhiteSpace(bn.BNTXG) && bn.BNTXG == bn.MaBN)
                throw new ArgumentException("Bệnh nhân không thể tự lây nhiễm từ chính mình!");

            BenhNhan? tonTai = await _dal.TimTheoMaAsync(bn.MaBN);
            if (tonTai == null)
            {
                await _dal.ThemAsync(bn);
            }
            else
            {
                await _dal.CapNhatAsync(bn);
            }
        }
        public class BenhNhanBaoCaoDTO
        {
            public string MaBN { get; set; } = string.Empty;
            public string TenBN { get; set; } = string.Empty;
            public string GhiChu { get; set; } = string.Empty;
        }
        public async Task<List<BenhNhanBaoCaoDTO>> LayBaoCaoTheoTinhTrangAsync(int maTT)
        {
            List<BenhNhan> ds = await _dal.LayTheoTinhTrangAsync(maTT);
            return ds.Select(b => new BenhNhanBaoCaoDTO
            {
                MaBN = b.MaBN,
                TenBN = b.TenBN,
                GhiChu = b.GhiChu ?? ""
            }).ToList();
        }
    }

}