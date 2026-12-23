using MySql.Data.MySqlClient;
using System.Data;
using System.Drawing;

namespace Utils
{
    public class MySqlHelper
    {
        private string ConnectionString;

        public MySqlHelper(string _conString)
        {
            ConnectionString = _conString;
        }

        public DataTable ExecuteSelectCommand(string CommandName, CommandType cmdType)
        {
            DataTable table = null;

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            table = new DataTable();
                            da.Fill(table);
                        }

                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }

                    }
                }
            }

            return table;
        }

        public DataTable ExecuteParamerizedSelectCommand(string CommandName, CommandType cmdType, IDbDataParameter[] param)
        {
            DataTable table = new DataTable();

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(table);
                        }


                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return table;
        }

        public bool ExecuteNonQuery(string CommandName, CommandType cmdType, IDbDataParameter[] pars)
        {
            int result = 0;

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(pars);
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteNonQuery();

                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return (result > 0);
        }

        public bool ExecuteNonQuery(string CommandName, CommandType cmdType)
        {
            int result = 0;

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteNonQuery();

                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return (result > 0);
        }

        public string ExecuteScalar(string CommandName, CommandType cmdType, IDbDataParameter[] pars)
        {
            string result = "";

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(pars);
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        result = cmd.ExecuteScalar()?.ToString() ?? "";

                    }
                    catch (MySqlException sqlex)
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                        throw ex;

                    }
                    finally
                    {

                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();

                        }
                    }
                }
            }

            return result;
        }

        public DataSet ExecuteMutipleSelectCommand(string CommandName, CommandType cmdType)
        {
            DataSet dataset = null;
            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            dataset = new DataSet();
                            da.Fill(dataset);
                        }
                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }
                }
            }
            return dataset;
        }

        public DataSet ExecuteParamerizedMultipleSelectCommand(string CommandName, CommandType cmdType, IDbDataParameter[] param)
        {
            DataSet dataset = new DataSet();

            using (MySqlConnection con = new MySqlConnection(this.ConnectionString))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);
                    cmd.CommandTimeout = 1800;

                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dataset);
                        }
                    }
                    catch (MySqlException sqlex)
                    {
                        throw sqlex;
                    }
                    catch (DataException dataex)
                    {
                        throw dataex;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }
                }
            }
            return dataset;
        }

        public IDbDataParameter GetDataParameter(string parameter, object value)
        {
            throw new NotImplementedException();
        }

        public Stream ExecuteStream(string CommandName, CommandType cmdType, IDbDataParameter[] param)
        {
            MemoryStream memoryStream = new MemoryStream();

            using (MySqlConnection conn = new MySqlConnection(this.ConnectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(param);
                    cmd.CommandTimeout = 1800; // 30 minutes timeout

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    using (StreamWriter writer = new StreamWriter(memoryStream, leaveOpen: true))
                    {
                        // Write the header (column names) only once at the beginning
                        var columnNames = new List<string>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            columnNames.Add(reader.GetName(i));
                        }

                        writer.WriteLine(string.Join(",", columnNames)); // Write header
                        writer.Flush(); // Flush header to ensure it's sent immediately

                        // Stream data row by row as it's being read from the database
                        while (reader.Read())
                        {
                            var values = new List<string>();

                            // Loop through all columns and get their values dynamically
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                values.Add(reader[i]?.ToString() ?? string.Empty); // Handle null values
                            }

                            writer.WriteLine(string.Join(",", values)); // Write current row
                            writer.Flush(); // Flush after each row to stream it immediately
                        }
                    }
                }
            }

            memoryStream.Position = 0;
            return memoryStream;
        }


    }
}
