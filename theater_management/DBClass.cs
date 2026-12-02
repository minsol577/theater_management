using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace theater_management
{
    public class SqlCommandItem
    {
        public string Sql { get; }
        public OracleParameter[] Parameters { get; }

        public SqlCommandItem(string sql, params OracleParameter[] parameters)
        {
            Sql = sql;
            Parameters = parameters;
        }
    }

    public partial class DBClass
    {
        // App.config의 connectionStrings에서 연결 문자열을 읽어옵니다
        private string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        public OracleConnection Con { get; set; }
        public OracleCommand DCom { get; set; }
        public OracleDataAdapter DA { get; set; }
        public DataSet DS { get; set; }

        public void DB_Open()
        {
            try
            {
                if (Con == null)
                    Con = new OracleConnection(connStr);
                if (Con.State != ConnectionState.Open)
                    Con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 연결 실패: " + ex.Message);
            }
        }

        // 연결 해제
        public void DB_Close()
        {
            try
            {
                if (Con != null && Con.State == ConnectionState.Open)
                    Con.Close();
            }
            catch { }
        }

        // OracleParameter 생성 헬퍼
        public static OracleParameter Param(string name, object value)
        {
            return new OracleParameter(name, value ?? DBNull.Value);
        }

        private OracleCommand CreateCommand(string sql, OracleParameter[] parameters)
        {
            OracleCommand cmd = new OracleCommand(sql, Con);
            cmd.BindByName = true;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            return cmd;
        }

        // SELECT 조회 결과를 DataSet으로 반환 (기본)
        public DataSet DB_Select(string sql, string tableName)
        {
            return DB_Select(sql, tableName, null);
        }

        // SELECT 조회 결과를 DataSet으로 반환 (매개변수 활용 - ADOForm ver6)
        public DataSet DB_Select(string sql, string tableName, params OracleParameter[] parameters)
        {
            DS = new DataSet();
            try
            {
                DB_Open();
                if (Con == null || Con.State != ConnectionState.Open)
                    return DS;

                using (OracleCommand cmd = CreateCommand(sql, parameters))
                {
                    DA = new OracleDataAdapter(cmd);
                    DA.Fill(DS, tableName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("조회 오류: " + ex.Message);
            }
            return DS;
        }

        // 연결형 OracleDataReader 반환 (ADOForm ver5, ver7, ver8)
        public OracleDataReader DB_ExecuteReader(string sql, params OracleParameter[] parameters)
        {
            try
            {
                DB_Open();
                if (Con == null || Con.State != ConnectionState.Open)
                    return null;

                DCom = CreateCommand(sql, parameters);
                return DCom.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("조회 오류: " + ex.Message);
                return null;
            }
        }

        // INSERT, UPDATE, DELETE 단일 실행 (기본)
        public int DB_Execute(string sql)
        {
            return DB_Execute(sql, null);
        }

        // INSERT, UPDATE, DELETE 단일 실행 (매개변수 활용 - ADOForm ver8)
        public int DB_Execute(string sql, params OracleParameter[] parameters)
        {
            int result = 0;
            try
            {
                DB_Open();
                if (Con == null || Con.State != ConnectionState.Open)
                    return 0;

                using (DCom = CreateCommand(sql, parameters))
                {
                    result = DCom.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("실행 오류: " + ex.Message);
            }
            return result;
        }

        // 여러 SQL을 하나의 트랜잭션으로 실행 (기본)
        public bool DB_ExecuteTransaction(List<string> sqlList)
        {
            var items = new List<SqlCommandItem>();
            foreach (string sql in sqlList)
                items.Add(new SqlCommandItem(sql));
            return DB_ExecuteTransaction(items);
        }

        // 여러 SQL을 매개변수와 함께 하나의 트랜잭션으로 실행 (중간 실패 시 전체 롤백)
        public bool DB_ExecuteTransaction(List<SqlCommandItem> commands)
        {
            DB_Open();
            if (Con == null || Con.State != ConnectionState.Open)
                return false;

            OracleTransaction tx = null;
            try
            {
                tx = Con.BeginTransaction();
                foreach (SqlCommandItem item in commands)
                {
                    using (OracleCommand cmd = CreateCommand(item.Sql, item.Parameters))
                    {
                        cmd.Transaction = tx;
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tx?.Rollback();
                MessageBox.Show("처리 중 오류가 발생했습니다. 전체 작업이 취소됩니다.\n" + ex.Message);
                return false;
            }
        }
    }
}
