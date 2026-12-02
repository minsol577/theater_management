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
    public partial class Form2 : Form
    {
        DBClass db = new DBClass();
        public Form2()
        {
            InitializeComponent();
            this.FormClosed += (s, ev) => db.DB_Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            rdoMovieName.Checked = true;
            rdoReserve.Checked = true;

            // DataGridView 기본 속성 (샘플 가이드 반영)
            dataGridView1.AllowUserToAddRows = false;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView3.AllowUserToAddRows = false;

            LoadScheduleList("", "");
            LoadReservationList();
            LoadVipCustomerList();
        }

        // 1. 상영 스케줄 조회 및 검색/정렬 (좌하단 dataGridView1)
        public void LoadScheduleList(string keyword, string sortBy)
        {
            string sql = @"
                SELECT s.schedule_id AS 스케줄번호,
                       m.movie_name AS 영화명,
                       m.age_rating AS 관람등급,
                       t.theater_name AS 상영관,
                       s.screening_round AS 회차,
                       s.start_time AS 시작시간,
                       s.end_time AS 종료시간,
                       (t.total_seats - (
                           SELECT COUNT(*) FROM reservation_seat rs
                           JOIN reservation r ON rs.reservation_id = r.reservation_id
                           WHERE r.schedule_id = s.schedule_id AND r.reservation_status = '예매완료'
                       )) AS 잔여좌석
                FROM screening_schedule s
                JOIN movie m ON s.movie_id = m.movie_id
                JOIN theater t ON s.theater_id = t.theater_id
                WHERE 1=1 ";

            var parameters = new List<OracleParameter>();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                if (rdoMovieName.Checked)
                    sql += " AND m.movie_name LIKE :keyword ";
                else
                    sql += " AND t.theater_name LIKE :keyword ";
                parameters.Add(DBClass.Param("keyword", $"%{keyword}%"));
            }

            if (sortBy == "TIME") sql += " ORDER BY s.start_time ASC";
            else if (sortBy == "TITLE") sql += " ORDER BY m.movie_name ASC";
            else if (sortBy == "THEATER") sql += " ORDER BY t.theater_id ASC";
            else sql += " ORDER BY s.schedule_id ASC";

            DataSet ds = db.DB_Select(sql, "schedule", parameters.ToArray());
            if (ds.Tables.Contains("schedule"))
            {
                dataGridView1.DataSource = ds.Tables["schedule"];
                lblScheduleCount.Text = $"총 {ds.Tables["schedule"].Rows.Count}건";
            }
        }

        // 2. 예매 현황 조회 (우상단 dataGridView2)
        public void LoadReservationList()
        {
            string sql = @"
                SELECT r.reservation_id AS 예매번호,
                       c.customer_name AS 고객명,
                       m.movie_name AS 영화명,
                       r.total_payment AS 결제금액,
                       r.reservation_status AS 상태
                FROM reservation r
                JOIN customer c ON r.customer_id = c.customer_id
                JOIN screening_schedule s ON r.schedule_id = s.schedule_id
                JOIN movie m ON s.movie_id = m.movie_id
                ORDER BY r.reservation_id DESC";

            DataSet ds = db.DB_Select(sql, "reservation");
            if (ds.Tables.Contains("reservation"))
            {
                dataGridView2.DataSource = ds.Tables["reservation"];
                lblReserveCount.Text = $"총 {ds.Tables["reservation"].Rows.Count}건";
            }
        }

        // 3. VIP 및 고객 포인트 현황 (우하단 dataGridView3)
        public void LoadVipCustomerList()
        {
            string sql = @"
                SELECT customer_id AS 고객ID,
                       customer_name AS 고객명,
                       vip_grade AS 등급,
                       point AS 보유포인트
                FROM customer
                ORDER BY point DESC";

            DataSet ds = db.DB_Select(sql, "customer");
            if (ds.Tables.Contains("customer"))
            {
                dataGridView3.DataSource = ds.Tables["customer"];
                lblVipCount.Text = $"총 {ds.Tables["customer"].Rows.Count}명";
            }
        }

        // 검색 버튼
        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadScheduleList(txtFind1.Text.Trim(), "");
        }

        // 초기화(이전) 버튼
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFind1.Clear();
            LoadScheduleList("", "");
        }

        // 정렬 버튼 3종
        private void btnSortTime_Click(object sender, EventArgs e) => LoadScheduleList(txtFind1.Text.Trim(), "TIME");
        private void btnSortTitle_Click(object sender, EventArgs e) => LoadScheduleList(txtFind1.Text.Trim(), "TITLE");
        private void btnSortTheater_Click(object sender, EventArgs e) => LoadScheduleList(txtFind1.Text.Trim(), "THEATER");

        // 예매 / 취소 실행 버튼
        private void btnReserveOrCancel_Click(object sender, EventArgs e)
        {
            string inputId = txtFind2.Text.Trim();
            if (!int.TryParse(inputId, out int targetId))
            {
                MessageBox.Show("스케줄번호(예매 시) 또는 예매번호(취소 시)를 숫자로 입력하세요.");
                return;
            }

            if (rdoReserve.Checked)
            {
                OpenReservationPopup(targetId);
            }
            else
            {
                CancelReservation(targetId);
            }
        }

        private void OpenReservationPopup(int scheduleId)
        {
            using (Form6 popup = new Form6(scheduleId))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    LoadScheduleList("", "");
                    LoadReservationList();
                    LoadVipCustomerList();
                }
            }
        }

        private void CancelReservation(int reservationId)
        {
            // 1) 예매 정보 및 현재 상태 조회 (파라미터 활용 + 중복 취소 방지)
            string sqlInfo = "SELECT customer_id, total_payment, reservation_status FROM reservation WHERE reservation_id = :resId";
            DataSet dsInfo = db.DB_Select(sqlInfo, "res", DBClass.Param("resId", reservationId));
            if (!dsInfo.Tables.Contains("res") || dsInfo.Tables["res"].Rows.Count == 0)
            {
                MessageBox.Show("해당 예매번호를 찾을 수 없습니다.");
                return;
            }

            DataRow resRow = dsInfo.Tables["res"].Rows[0];
            if (resRow["reservation_status"].ToString() == "취소")
            {
                MessageBox.Show("이미 취소된 예매입니다.");
                return;
            }

            int custId = Convert.ToInt32(resRow["customer_id"]);
            int earnedPt = (int)(Convert.ToInt32(resRow["total_payment"]) * 0.05);

            // 2) 트랜잭션: 예매 상태 취소 + 적립 포인트 차감 + 등급 재산정
            var commands = new List<SqlCommandItem>
            {
                new SqlCommandItem(
                    "UPDATE reservation SET reservation_status = '취소' WHERE reservation_id = :resId",
                    DBClass.Param("resId", reservationId)
                ),
                new SqlCommandItem(
                    @"UPDATE customer
                      SET point = GREATEST(0, point - :earnedPt),
                          vip_grade = CASE
                              WHEN GREATEST(0, point - :earnedPt) >= 3000 THEN 'VIP'
                              WHEN GREATEST(0, point - :earnedPt) >= 2000 THEN 'GOLD'
                              WHEN GREATEST(0, point - :earnedPt) >= 1000 THEN 'SILVER'
                              ELSE '일반'
                          END
                      WHERE customer_id = :custId",
                    DBClass.Param("earnedPt", earnedPt),
                    DBClass.Param("custId", custId)
                )
            };

            if (db.DB_ExecuteTransaction(commands))
            {
                MessageBox.Show($"예매가 취소되었습니다. (차감 포인트: {earnedPt}P)");
                LoadScheduleList("", "");
                LoadReservationList();
                LoadVipCustomerList();
            }
        }

        // 그리드 우클릭 시 해당 행 자동 선택
        private void dataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && sender is DataGridView dgv)
            {
                dgv.ClearSelection();
                dgv.Rows[e.RowIndex].Selected = true;
                dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[0];
            }
        }

        // 단축 메뉴: 선택 스케줄 예매 진행 (다중 폼 정보 전달 - ADOForm ver7)
        private void menuReserveSelected_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (int.TryParse(dataGridView1.CurrentRow.Cells["스케줄번호"].Value?.ToString(), out int scheduleId))
            {
                OpenReservationPopup(scheduleId);
            }
        }

        // 단축 메뉴: 영화/상영 관리 열기
        private void menuOpenMovieAdmin_Click(object sender, EventArgs e)
        {
            Form3 movieForm = Application.OpenForms.OfType<Form3>().FirstOrDefault();
            if (movieForm == null || movieForm.IsDisposed)
            {
                movieForm = new Form3 { MdiParent = this.MdiParent };
                movieForm.Show();
            }
            else
            {
                movieForm.Activate();
            }
        }

        // 단축 메뉴: 선택 예매 취소
        private void menuCancelSelected_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null) return;
            if (int.TryParse(dataGridView2.CurrentRow.Cells["예매번호"].Value?.ToString(), out int resId))
            {
                if (MessageBox.Show($"예매번호 {resId}번을 취소하시겠습니까?", "예매 취소 확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    CancelReservation(resId);
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
