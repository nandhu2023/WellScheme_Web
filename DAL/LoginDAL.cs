using Model;
using MySql.Data.MySqlClient;
using System.Data;
using MySqlHelper = Utils.MySqlHelper;

namespace DAL
{
    public class LoginDAL
    {
        private readonly MySqlHelper _mySqlHelper;
        public LoginDAL(string connectionstring)
        {
            _mySqlHelper = new MySqlHelper(connectionstring);
        }
        public int ValidateUser(string username, string password)
        {

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_username", Value = username },
                new MySqlParameter(){ ParameterName = "p_password", Value = password },
            };

            int.TryParse(_mySqlHelper.ExecuteScalar("Account_ValidateUser", CommandType.StoredProcedure, param), out int UserId);

            return UserId;
        }
        public UserModel GetUserDetailsByID(int userid)
        {

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_userid", Value = userid },
            };
            return null;
        }

        public ApplicantModel GetApplicantBy(int Id, int Mobile)
        {
            ApplicantModel model = new ApplicantModel();

            MySqlParameter[] param = new MySqlParameter[]
               {
                new MySqlParameter(){ ParameterName = "p_ApplicantId", Value = Id },
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = Mobile }
               };

            using (DataTable dt = _mySqlHelper.ExecuteParamerizedSelectCommand("Account_GetApplicant", CommandType.StoredProcedure, param))
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (!string.IsNullOrEmpty(dr["ApplicantId"].ToString()))
                        {
                            model.ApplicantId = Convert.ToInt32(dr["ApplicantId"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dr["MobileNumber"].ToString()))
                        {
                            model.MobileNumber = dr["MobileNumber"].ToString() ?? "";
                        }
                    }
                }
            }
            return model;
        }

        public int SaveApplicant(string MobileNumber)
        {

            MySqlParameter[] param = new MySqlParameter[]
            {
                new MySqlParameter(){ ParameterName = "p_MobileNumber", Value = MobileNumber }
            };

            int.TryParse(_mySqlHelper.ExecuteScalar("Account_Save", CommandType.StoredProcedure, param), out int result);

            return result;
        }



    }
}