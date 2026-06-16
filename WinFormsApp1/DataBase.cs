using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class DataBase
    {
        SqlConnection sqlConnection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS01;Initial Catalog=MolochnyZavod;Integrated Security=True;Encrypt=False");

        public void openconnection() 
        { 

         if (sqlConnection.State == System.Data.ConnectionState.Closed) 
         {
                sqlConnection.Open();   
         }


        }

        public void closeconnection()
        {

            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }


        }

        public SqlConnection getConnection() 
        { 
         return sqlConnection;
        }

    }
}
