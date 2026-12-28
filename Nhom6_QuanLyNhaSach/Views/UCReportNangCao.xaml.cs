using System.Windows;
using System.Windows.Controls;
using Nhom6_QuanLyNhaSach.Report;

namespace Nhom6_QuanLyNhaSach.Views
{
    public partial class UCReportNangCao : UserControl
    {
        public UCReportNangCao()
        {
            InitializeComponent();
        }

        private void btn_showreport_Click(object sender, RoutedEventArgs e)
        {
            ReportNangCao rpt = new ReportNangCao();
            
            // ÉP REPORT PHẢI KẾT NỐI VÀO ĐÚNG DATABASE ĐANG CHẠY CỦA APP
            CrystalDecisions.Shared.ConnectionInfo connInfo = new CrystalDecisions.Shared.ConnectionInfo();
            connInfo.ServerName = @"DESKTOP-GOIGK5T\SQLEXPRESS";
            connInfo.DatabaseName = "QLNhaSach";
            connInfo.IntegratedSecurity = true;

            foreach (CrystalDecisions.CrystalReports.Engine.Table table in rpt.Database.Tables)
            {
                CrystalDecisions.Shared.TableLogOnInfo tableLogOnInfo = table.LogOnInfo;
                tableLogOnInfo.ConnectionInfo = connInfo;
                table.ApplyLogOnInfo(tableLogOnInfo);
            }
            
            rpt.Refresh();
            report1.ViewerCore.ReportSource = rpt;
        }
    }
}
