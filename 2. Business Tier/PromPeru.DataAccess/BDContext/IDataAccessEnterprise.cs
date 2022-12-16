using System.Data;
using System.Data.SqlClient;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
    public interface IDataAccessEnterprise
    {
        SqlCommand DASqlCommand { get; set; }

        void DAAgregarParametro(string x_parameterName, object x_value, SqlDbType x_sqlDbType, bool unmodified = false);
        void DAAgregarParametro(string x_parameterName, object x_value, SqlDbType x_sqlDbType, byte x_precision, byte x_scale, bool unmodified = false);
        void DAAgregarParametro(string x_parameterName, object x_value, SqlDbType x_sqlDbType, byte x_precision, byte x_scale, ParameterDirection x_direction, bool unmodified = false);
        void DAAgregarParametro(string x_parameterName, object x_value, SqlDbType x_sqlDbType, int x_size, bool unmodified = false);
        void DAAgregarParametro(string x_parameterName, object x_value, SqlDbType x_sqlDbType, int x_size, ParameterDirection x_direction, bool unmodified = false);
        void DAAsignarProcedure(string x_procedure);
        void DAAsignarProcedure(string x_procedure, InstanceEntity x_accion);
        void DABeginTransaction();
        void DACommitTransaction();
        DataSet DAExecuteDataSet();
        int DAExecuteNonQuery();
        IDataReader DAExecuteReader();
        object DAExecuteScalar();
        void DARollbackTransaction();
    }
}