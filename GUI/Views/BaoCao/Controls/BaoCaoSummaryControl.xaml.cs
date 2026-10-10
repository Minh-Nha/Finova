using System.Windows.Controls;
using DTO;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoSummaryControl : UserControl
    {
        public BaoCaoSummaryControl()
        {
            InitializeComponent();
        }

        public void BindData(BaoCaoTongQuanDTO? tq)
        {
            if (tq == null)
            {
                txtTongThu.Text = "0 đ";
                txtTongChi.Text = "0 đ";
                txtChenhLech.Text = "0 đ";
                txtTyLeChiTieu.Text = "0%";
                txtTyLeTietKiemSub.Text = "Tiết kiệm: 0%";
                txtThayDoiThu.Text = "― 0% so với kỳ trước";
                txtThayDoiChi.Text = "― 0% so với kỳ trước";
                txtThayDoiChenhLech.Text = "― 0% so với kỳ trước";
                return;
            }

            txtTongThu.Text = tq.TongThuFormatted;
            txtTongChi.Text = tq.TongChiFormatted;
            txtChenhLech.Text = tq.ChenhLechFormatted;
            txtTyLeChiTieu.Text = tq.TyLeChiTieuFormatted;
            txtTyLeTietKiemSub.Text = $"Tiết kiệm: {tq.TyLeTietKiemFormatted}";

            txtThayDoiThu.Text = tq.ThayDoiThuText;
            txtThayDoiChi.Text = tq.ThayDoiChiText;
            txtThayDoiChenhLech.Text = tq.ThayDoiTietKiemText;
        }
    }
}
