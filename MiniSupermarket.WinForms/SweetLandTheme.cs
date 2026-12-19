using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public static class SweetLandTheme
    {
        // 60% Nền chính
        public static readonly Color IvoryWhite = ColorTranslator.FromHtml("#FFFDF9");
        public static readonly Color MilkCream = ColorTranslator.FromHtml("#FAF4EE");

        // 30% Nhận diện thương hiệu Sweet Land
        public static readonly Color StrawberryPastel = ColorTranslator.FromHtml("#F4A6B8");
        public static readonly Color BlushLight = ColorTranslator.FromHtml("#FDF2F5");
        public static readonly Color SoftBorder = ColorTranslator.FromHtml("#ECD8DF");

        // 10% Nhấn thao tác & trạng thái
        public static readonly Color CacaoDark = ColorTranslator.FromHtml("#4A2C2A");
        public static readonly Color MutedText = ColorTranslator.FromHtml("#7C5D5A");
        public static readonly Color SuccessGreen = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color WarningAmber = ColorTranslator.FromHtml("#D97706");
        public static readonly Color DangerRed = ColorTranslator.FromHtml("#DC2626");

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = IvoryWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = SoftBorder;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.RowTemplate.Height = 34;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = CacaoDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = IvoryWhite;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = CacaoDark;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = IvoryWhite;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.DefaultCellStyle.BackColor = IvoryWhite;
            dgv.DefaultCellStyle.ForeColor = CacaoDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.SelectionBackColor = BlushLight;
            dgv.DefaultCellStyle.SelectionForeColor = CacaoDark;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = MilkCream;
        }
    }
}
