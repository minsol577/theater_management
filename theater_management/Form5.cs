using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace theater_management
{
    public partial class Form5 : Form
    {
        DBClass db = new DBClass();
        public Form5()
        {
            InitializeComponent();
            this.FormClosed += (s, ev) => db.DB_Close();
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            LoadSalesInfo();
        }

        public void LoadSalesInfo()
        {
            string sqlSummary = @"
                SELECT
                    (SELECT COUNT(*) FROM movie) AS movie_cnt,
                    (SELECT COUNT(*) FROM customer) AS cust_cnt,
                    (SELECT COUNT(*) FROM reservation WHERE reservation_status = '예매완료') AS ticket_cnt,
                    (SELECT NVL(SUM(total_payment), 0) FROM reservation WHERE reservation_status = '예매완료') AS total_sales
                FROM DUAL";

            DataSet ds = db.DB_Select(sqlSummary, "sum");
            if (!ds.Tables.Contains("sum") || ds.Tables["sum"].Rows.Count == 0)
            {
                MessageBox.Show("매출 요약 데이터를 불러오지 못했습니다.");
                return;
            }

            DataRow r = ds.Tables["sum"].Rows[0];
            lblTotalMovies.Text    = $"등록 영화: {r["movie_cnt"]}편";
            lblTotalCustomers.Text = $"총 회원 수: {r["cust_cnt"]}명";
            lblTotalTickets.Text   = $"누적 예매 건수: {r["ticket_cnt"]}건";
            lblTotalSales.Text     = $"총 티켓 매출: {Convert.ToInt32(r["total_sales"]):N0}원";

            // 결제수단별 매출 통계 그리드 (예매완료 건만 집계)
            string sqlMethod = @"
                SELECT p.payment_method AS 결제수단, COUNT(*) AS 건수, SUM(p.payment_amount) AS 매출합계
                FROM payment p
                JOIN reservation r ON p.reservation_id = r.reservation_id
                WHERE r.reservation_status = '예매완료'
                GROUP BY p.payment_method";

            DataSet dsMethod = db.DB_Select(sqlMethod, "method");
            if (dsMethod.Tables.Contains("method"))
                dgvMethodSales.DataSource = dsMethod.Tables["method"];

            // 최근 예매/결제 내역 ListView (OracleDataReader + 다중 조인 - ADOForm ver5)
            LoadRecentSalesListView();
        }

        private void LoadRecentSalesListView()
        {
            lvRecentSales.Items.Clear();
            string sql = @"
                SELECT r.reservation_id,
                       c.customer_name,
                       m.movie_name,
                       NVL(p.payment_method, '-') AS payment_method,
                       r.total_payment,
                       r.reservation_status
                FROM reservation r
                JOIN customer c ON r.customer_id = c.customer_id
                JOIN screening_schedule s ON r.schedule_id = s.schedule_id
                JOIN movie m ON s.movie_id = m.movie_id
                LEFT JOIN payment p ON r.reservation_id = p.reservation_id
                ORDER BY r.reservation_id DESC";

            using (OracleDataReader reader = db.DB_ExecuteReader(sql))
            {
                if (reader == null) return;
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader[0].ToString());
                    item.SubItems.Add(reader[1].ToString());
                    item.SubItems.Add(reader[2].ToString());
                    item.SubItems.Add(reader[3].ToString());
                    item.SubItems.Add(string.Format("{0:N0}원", Convert.ToInt32(reader[4])));
                    item.SubItems.Add(reader[5].ToString());
                    lvRecentSales.Items.Add(item);
                }
            }
        }
    }
}
