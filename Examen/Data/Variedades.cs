using Dapper;
using Examen.Models;
using Microsoft.Data.Sqlite;

namespace Examen.Data
{
    public class Variedades
    {
        private readonly SqliteConnection SqliteConnection;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Variedades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm INTEGER NOT NULL,
                            LongitudMaxCm INTEGER NOT NULL
                        );";
            SqliteConnection.Execute(sql);

            SembrarCatalogoInicial();
        }

        private void SembrarCatalogoInicial()
        {
            int total = SqliteConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedades;");
            if (total > 0)
            {
                return;
            }

            var iniciales = new List<Variedad>
            {
                new Variedad { Nombre = "Freedom", Color = "Rojo", LongitudMinCm = 40, LongitudMaxCm = 80 },
                new Variedad { Nombre = "Explorer", Color = "Rojo Oscuro", LongitudMinCm = 50, LongitudMaxCm = 90 },
                new Variedad { Nombre = "Vendela", Color = "Crema", LongitudMinCm = 40, LongitudMaxCm = 70 },
                new Variedad { Nombre = "Mondial", Color = "Blanco", LongitudMinCm = 50, LongitudMaxCm = 85 },
                new Variedad { Nombre = "Pink Floyd", Color = "Rosado", LongitudMinCm = 50, LongitudMaxCm = 90 },
                new Variedad { Nombre = "Brighton", Color = "Amarillo", LongitudMinCm = 40, LongitudMaxCm = 75 }
            };

            foreach (var v in iniciales)
            {
                Insertar(v);
            }
        }

        public Variedad Insertar(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";

            variedad.Id = SqliteConnection.ExecuteScalar<int>(sql, variedad);
            return variedad;
        }

        public List<Variedad> Leer()
        {
            string sql = @"SELECT * FROM Variedades ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Variedades WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }

        public bool Actualizar(Variedad variedad)
        {
            string sql = @"UPDATE Variedades
                           SET Nombre = @Nombre,
                               Color = @Color,
                               LongitudMinCm = @LongitudMinCm,
                               LongitudMaxCm = @LongitudMaxCm
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, variedad) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Variedades WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
