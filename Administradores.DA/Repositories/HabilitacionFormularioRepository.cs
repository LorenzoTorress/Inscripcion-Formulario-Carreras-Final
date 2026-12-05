using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Administradores.BR.Interfaces.Repositories;
using Administradores.Models.Exceptions;
using Administradores.Models.Formularios.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Administradores.DA.Repositories
{
    /// <summary>
    /// Implementa las operaciones de acceso a datos para gestionar los formularios
    /// de habilitación mediante procedimientos almacenados.
    /// </summary>
    public class HabilitacionFormularioRepository : IHabilitacionFormularioRepository
    {
        /// <summary>
        /// Cadena de conexion utilizada para establecer conexion con la base de datos.
        /// </summary>
        private readonly string _connectionString;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HabilitacionFormularioRepository"/>
        /// con la cadena de conexión a la base de datos.
        /// </summary>
        /// <param name="connectionString">
        /// Cadena de conexión utilizada para establecer conexiones con la base de datos.
        /// </param>
        public HabilitacionFormularioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<HabilitacionFormulario>> ListarAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                return await connection.QueryAsync<HabilitacionFormulario>(
                    "sp_Listar_Habilitacion_Formulario",
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    "Error al obtener los formularios.",
                    ex);
            }
        }

        /// <inheritdoc />
        /// <inheritdoc />
        public async Task<HabilitacionFormulario?> ObtenerPorIdAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var parameters = new DynamicParameters();
                parameters.Add("@ID_Hab_Form", id);

                return await connection.QuerySingleOrDefaultAsync<HabilitacionFormulario>(
                    "sp_Obtener_Habilitacion_Formulario_Por_Id",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    "Error al obtener el formulario por su ID.",
                    ex);
            }
        }

        public async Task CrearAsync(HabilitacionFormulario formulario)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var parameters = new DynamicParameters();

                parameters.Add("@Hab_Form_Año", formulario.Hab_Form_Año);
                parameters.Add(
                    "@Hab_Form_Fecha_Inicio",
                    formulario.Hab_Form_Fecha_Inicio);
                parameters.Add(
                    "@Hab_Form_Fecha_Cierre",
                    formulario.Hab_Form_Fecha_Cierre);

                await connection.ExecuteAsync(
                    "sp_Insert_Habilitacion_Formulario",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    "Error al crear el formulario.",
                    ex);
            }
        }

        /// <inheritdoc />
        public async Task EditarAsync(HabilitacionFormulario formulario)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var parameters = new DynamicParameters();

                parameters.Add("@ID_Hab_Form", formulario.ID_Hab_Form);
                parameters.Add(
                    "@Hab_Form_Fecha_Inicio",
                    formulario.Hab_Form_Fecha_Inicio);
                parameters.Add(
                    "@Hab_Form_Fecha_Cierre",
                    formulario.Hab_Form_Fecha_Cierre);
                parameters.Add(
                    "@Hab_Form_Estado",
                    formulario.Hab_Form_Estado);
                parameters.Add("@Row_Version", formulario.Row_Version);

                // El procedimiento solo modifica la fila si la versión coincide
                // con la que el usuario consultó; devuelve la cantidad de filas afectadas.
                var filasAfectadas = await connection.QuerySingleAsync<int>(
                    "sp_Update_Habilitacion_Formulario_Concurrente",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (filasAfectadas == 0)
                {
                    throw new ConcurrenciaException(
                        "El formulario fue modificado o eliminado por otro usuario.");
                }
            }
            catch (ConcurrenciaException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    "Error al modificar el formulario.",
                    ex);
            }
        }

        /// <inheritdoc />
        public async Task EliminarAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var parameters = new DynamicParameters();
                parameters.Add("@ID_Hab_Form", id);

                await connection.ExecuteAsync(
                    "sp_Delete_Habilitacion_Formulario",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    "Error al eliminar el formulario.",
                    ex);
            }
        }
    }
}