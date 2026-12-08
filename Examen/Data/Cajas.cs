using Dapper;
using Examen.Models;
using Microsoft.Data.Sqlite;

namespace Examen.Data
{
    public class Cajas
    {
        private readonly SqliteConnection SqliteConnection;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Cajas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT NOT NULL,
                            MotivoReapertura TEXT NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Caja Insertar(Caja caja)
        {
            caja.Estado = "Armando";
            caja.FechaCierre = string.Empty;
            caja.MotivoReapertura = string.Empty;

            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";

            caja.Id = SqliteConnection.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> Leer(string? busqueda = null, string? estado = null)
        {
            string sql = @"SELECT * FROM Cajas
                           WHERE (@Busqueda IS NULL OR @Busqueda = '' OR Cliente LIKE @Patron OR CodigoEtiqueta LIKE @Patron)
                             AND (@Estado IS NULL OR @Estado = '' OR @Estado = 'Todas' OR Estado = @Estado)
                           ORDER BY Id DESC;";

            return SqliteConnection.Query<Caja>(sql, new
            {
                Busqueda = busqueda?.Trim(),
                Patron = $"%{busqueda?.Trim()}%",
                Estado = estado
            }).AsList();
        }

        public Caja? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public bool Actualizar(Caja caja)
        {
            string sql = @"UPDATE Cajas
                           SET Cliente = @Cliente,
                               TipoCaja = @TipoCaja,
                               CodigoEtiqueta = @CodigoEtiqueta,
                               Estado = @Estado,
                               FechaCierre = @FechaCierre,
                               MotivoReapertura = @MotivoReapertura
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, caja) > 0;
        }

        public bool Cerrar(int id, string fechaCierre)
        {
            string sql = @"UPDATE Cajas
                           SET Estado = 'Cerrada',
                               FechaCierre = @FechaCierre
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { Id = id, FechaCierre = fechaCierre }) > 0;
        }

        public bool Reabrir(int id, string motivo)
        {
            string sql = @"UPDATE Cajas
                           SET Estado = 'Armando',
                               FechaCierre = '',
                               MotivoReapertura = @Motivo
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { Id = id, Motivo = motivo }) > 0;
        }

        public bool Eliminar(int id)
        {
            SqliteConnection.Execute("DELETE FROM Bonches WHERE CajaId = @Id;", new { Id = id });
            return SqliteConnection.Execute("DELETE FROM Cajas WHERE Id = @Id;", new { Id = id }) > 0;
        }
    }
}
