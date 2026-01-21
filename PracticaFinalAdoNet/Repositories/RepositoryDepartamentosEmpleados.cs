using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PracticaFinalAdoNet.Helpers;
using PracticaFinalAdoNet.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Text;

#region STORED PROCEDURES

//select * from DEPT
//select * from EMP
//exec SP_ALL_DEPARTAMENTOS
//----------------------------------------------
//alter procedure SP_ALL_DEPARTAMENTOS
//as
//	select * from DEPT
//go
//exec SP_ALL_DEPARTAMENTOS
//----------------------------------------------
//alter procedure SP_DEPARTAMENTO_POR_NOMBRE
//( @dnombre nvarchar(50))
//as
//	select * from DEPT where DNOMBRE=@dnombre
//go

//exec SP_DEPARTAMENTO_POR_NOMBRE 'VENTAS'
//----------------------------------------------
//create procedure SP_INSERT_DEPT
//(@deptno int, @dnombre nvarchar(50), @localidad nvarchar(50))
//as
//	insert into DEPT values (@deptno, @dnombre, @localidad)
//go
//----------------------------------------------

//create procedure SP_EMPLEADOS_DEPARTAMENTO
//( @deptno int)
//as
//	select * from EMP where DEPT_NO = @deptno
//go

//exec SP_EMPLEADOS_DEPARTAMENTO 10
//----------------------------------------------
//create procedure SP_EMPLEADOS_POR_ID
//(@empno int)
//as
//	select * from EMP where EMP_NO = @empno
//go

//exec SP_EMPLEADOS_POR_ID 7782
//----------------------------------------------
//create procedure SP_UPDATE_EMPLEADO
//(@empno int, @apellido nvarchar(50), @oficio nvarchar(50), @salario int)
//as
//	update EMP set APELLIDO=@apellido, OFICIO = @oficio, Salario = @salario where EMP_NO=@empno
//go

//exec SP_UPDATE_EMPLEADO 7618,'ALCALA','empleado',119001

#endregion


namespace PracticaFinalAdoNet.Repositories
{
    public class RepositoryDepartamentosEmpleados
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;
        public RepositoryDepartamentosEmpleados()
        {
            IConfigurationRoot configuration = HelperConfiguration.GetConfiguration();
            string connectionString = configuration.GetConnectionString("SqlLocalTajamar");

            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetDepartamentosAsync()
        {
            string sql = "SP_ALL_DEPARTAMENTOS";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<string> departamentos = new List<string>();
            while (await this.reader.ReadAsync())
            {
                string nombreDepartamento = this.reader["DNOMBRE"].ToString();
                departamentos.Add(nombreDepartamento);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<Departamento> GetDepartamentoAsync(string nombreDepartamento)
        {
            string sql = "SP_DEPARTAMENTO_POR_NOMBRE";
            this.com.Parameters.AddWithValue("@dnombre", nombreDepartamento);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento departamento = new Departamento();
            while (await this.reader.ReadAsync())
            {
                departamento.IdDepartamento = int.Parse(this.reader["DEPT_NO"].ToString());
                departamento.DNombre = this.reader["DNOMBRE"].ToString();
                departamento.Localidad = this.reader["LOC"].ToString();
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return departamento;
        }

        public async Task InsertDepartamentoAsync(int deptno, string dnombre, string loc)
        {
            string sql = "SP_INSERT_DEPT";
            this.com.Parameters.AddWithValue("@deptno", deptno);
            this.com.Parameters.AddWithValue("@dnombre", dnombre);
            this.com.Parameters.AddWithValue("@localidad", loc);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task<List<Empleado>> GetEmpleadosDepartamentoAsync(int idDepartamento)
        {
            string sql = "SP_EMPLEADOS_DEPARTAMENTO";
            this.com.Parameters.AddWithValue("@deptno", idDepartamento);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Empleado> empleados = new List<Empleado>();
            while (await this.reader.ReadAsync())
            {
                Empleado empleado = new Empleado();
                empleado.IdEmpleado = int.Parse(this.reader["EMP_NO"].ToString());
                empleado.Apellido = this.reader["APELLIDO"].ToString();
                empleado.Oficio = this.reader["OFICIO"].ToString();
                empleado.Salario = int.Parse(this.reader["SALARIO"].ToString());
                empleados.Add(empleado);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return empleados;
        }

        public async Task<Empleado> GetEmpleadoIdAsync(int idEmpleado)
        {
            string sql = "SP_EMPLEADOS_POR_ID";
            this.com.Parameters.AddWithValue("@empno", idEmpleado);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql; 
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Empleado empleado = new Empleado();
            while (await this.reader.ReadAsync())
            {
                empleado.Apellido = this.reader["APELLIDO"].ToString();
                empleado.Oficio = this.reader["OFICIO"].ToString();
                empleado.Salario = int.Parse(this.reader["SALARIO"].ToString());
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return empleado;
        }

        public async Task UpdateEmpleadoAsync(int idEmpleado, string apellido, string oficio, int salario)
        {
            string sql = "SP_UPDATE_EMPLEADO";
            this.com.Parameters.AddWithValue("@empno", idEmpleado);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.Parameters.AddWithValue("@salario", salario);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
