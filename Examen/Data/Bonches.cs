using Dapper;
using Examen.Models;
using Microsoft.Data.Sqlite;

namespace Examen.Data
{
    public class Bonches
    {
        private readonly SqliteConnection SqliteConnection;

        public Bonches(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Bonches (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL,
                            VariedadId INTEGER NOT NULL,
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm INTEGER NOT NULL,
                            Rechazado INTEGER NOT NULL,
                            CausaRechazo TEXT NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public static int CalcularTallos(int longitudCm) => longitudCm >= 80 ? 20 : 25;

        public Bonche Insertar(Bonche bonche)
        {
            bonche.Tallos = CalcularTallos(bonche.LongitudCm);
            if (!bonche.Rechazado)
            {
                bonche.CausaRechazo = string.Empty;
            }

            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";

            bonche.Id = SqliteConnection.ExecuteScalar<int>(sql, bonche);
            return bonche;
        }

        public List<Bonche> LeerPorCajaId(int cajaId)
        {
            string sql = @"SELECT b.*,
                                  COALESCE(v.Nombre, '') AS VariedadNombre,
                                  COALESCE(v.Color, '') AS VariedadColor
                           FROM Bonches b
                           LEFT JOIN Variedades v ON b.VariedadId = v.Id
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id DESC;";

            return SqliteConnection.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public Bonche? LeerPorId(int id)
        {
            string sql = @"SELECT b.*,
                                  COALESCE(v.Nombre, '') AS VariedadNombre,
                                  COALESCE(v.Color, '') AS VariedadColor
                           FROM Bonches b
                           LEFT JOIN Variedades v ON b.VariedadId = v.Id
                           WHERE b.Id = @Id;";

            return SqliteConnection.QueryFirstOrDefault<Bonche>(sql, new { Id = id });
        }

        public int ContarValidosPorCaja(int cajaId, int? excluirBoncheId = null)
        {
            string sql = @"SELECT COUNT(*) FROM Bonches
                           WHERE CajaId = @CajaId
                             AND Rechazado = 0
                             AND (@ExcluirId IS NULL OR Id != @ExcluirId);";

            return SqliteConnection.ExecuteScalar<int>(sql, new { CajaId = cajaId, ExcluirId = excluirBoncheId });
        }

        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT b.*,
                                  COALESCE(v.Nombre, '') AS VariedadNombre,
                                  COALESCE(v.Color, '') AS VariedadColor,
                                  COALESCE(c.CodigoEtiqueta, '') AS CajaCodigo,
                                  COALESCE(c.Cliente, '') AS CajaCliente
                           FROM Bonches b
                           LEFT JOIN Variedades v ON b.VariedadId = v.Id
                           LEFT JOIN Cajas c ON b.CajaId = c.Id
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";

            return SqliteConnection.Query<Bonche>(sql).AsList();
        }

        public bool Actualizar(Bonche bonche)
        {
            bonche.Tallos = CalcularTallos(bonche.LongitudCm);
            if (!bonche.Rechazado)
            {
                bonche.CausaRechazo = string.Empty;
            }

            string sql = @"UPDATE Bonches
                           SET CajaId = @CajaId,
                               VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Bonches WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
