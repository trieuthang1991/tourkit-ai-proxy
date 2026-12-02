using System;
using System.IO;
using Xunit;

namespace TourkitAiProxy.Tests;

/// <summary>
/// Khối "Điều kiện chung" ở màn AI Import NCC phải SỬA ĐƯỢC.
///
/// <para>Nó từng chỉ là danh sách &lt;li&gt; để đọc, trong khi đúng khối đó mới là thứ
/// <see cref="TourkitAiProxy.Domain.NccImport.NccQuoteMapper"/> ghép thành ô "Ghi chú" của nhà
/// cung cấp lúc lưu. Hệ quả: AI bóc thừa dòng rác hay sót một điều kiện là người dùng phải sang
/// CRM gõ lại tay toàn bộ — mọi ô khác trên màn hình đều sửa được, riêng ô này thì không
/// (lỗi TK-5200).</para>
///
/// <para>Chốt bằng mã vì đây là loại lỗi im lặng: màn hình vẫn hiện đủ chữ, chỉ là gõ vào không
/// được, nên review mắt thường rất dễ bỏ qua.</para>
/// </summary>
public class NccImportConditionsEditableGuardTests
{
    /// <summary>Cắt đúng khối điều kiện, không trèo sang khối khác của trang.</summary>
    private static string KhoiDieuKien()
    {
        var src = DocFile("wwwroot/pages/ncc-import.jsx");
        var i = src.IndexOf("Điều kiện chung — SỬA ĐƯỢC", StringComparison.Ordinal);
        Assert.True(i >= 0, "Không thấy khối Điều kiện chung — đã đổi tên hoặc bị gỡ?");
        var j = src.IndexOf("{active.meta &&", i, StringComparison.Ordinal);
        Assert.True(j > i, "Không thấy mốc kết thúc khối — khối kế đã đổi?");
        return src[i..j];
    }

    /// <summary>
    /// <b>Phải là ô nhập, không phải danh sách để đọc.</b> Đây chính là ca lỗi gốc: render bằng
    /// &lt;li&gt; thì nhìn vẫn đủ nội dung nhưng không ai sửa được.
    /// </summary>
    [Fact]
    public void Dieu_kien_phai_la_o_nhap_chu_khong_phai_li()
    {
        var khoi = KhoiDieuKien();
        Assert.DoesNotContain("<li", khoi);
        Assert.Contains("<textarea", khoi);
        Assert.Contains("setCond(i, e.target.value)", khoi);
    }

    /// <summary>
    /// Sửa được thôi chưa đủ: AI bóc trượt hẳn thì mảng rỗng, phải còn đường tự thêm dòng. Thiếu
    /// nút này là người dùng lại phải sang CRM gõ tay — đúng cái lỗi vừa chữa.
    /// </summary>
    [Fact]
    public void Phai_them_va_xoa_duoc_dong()
    {
        var khoi = KhoiDieuKien();
        Assert.Contains("onClick={addCond}", khoi);
        Assert.Contains("onClick={() => delCond(i)}", khoi);
    }

    /// <summary>
    /// Khối phải hiện CẢ KHI rỗng. Ẩn đi lúc không có điều kiện nào thì nút "Thêm dòng" biến mất
    /// đúng lúc cần nó nhất.
    /// </summary>
    [Fact]
    public void Khoi_phai_hien_ca_khi_chua_co_dieu_kien_nao()
    {
        var khoi = KhoiDieuKien();
        // Không được bọc khối trong điều kiện "chỉ hiện khi length > 0" như bản cũ.
        Assert.DoesNotContain("conditions || []).length > 0 &&", khoi);
        Assert.Contains("conds.length === 0", khoi);
    }

    /// <summary>
    /// Ghi điều kiện phải giữ nguyên phần còn lại của báo giá: cùng một object chứa thông tin NCC
    /// và các bảng giá. Dựng lại object chỉ có <c>conditions</c> là mất sạch bảng giá vừa sửa tay.
    /// </summary>
    [Fact]
    public void Ghi_dieu_kien_khong_duoc_lam_mat_phan_con_lai_cua_bao_gia()
    {
        var src = DocFile("wwwroot/pages/ncc-import.jsx");
        var i = src.IndexOf("const patchConds", StringComparison.Ordinal);
        Assert.True(i >= 0, "Không thấy patchConds");
        var j = src.IndexOf("const setActiveServiceId", i, StringComparison.Ordinal);
        Assert.True(j > i, "Không thấy mốc kết thúc patchConds");
        Assert.Contains("...it.quote", src[i..j]);
    }

    private static string DocFile(string duongDanTuongDoi)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "TourkitAiProxy.csproj")))
            d = d.Parent;
        Assert.NotNull(d);
        var f = Path.Combine(d!.FullName, duongDanTuongDoi.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(f), $"Không thấy {f}");
        return File.ReadAllText(f);
    }
}
