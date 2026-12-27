using Npgsql;
using SimpleServiceASMX.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Services.Description;


namespace SimpleServiceASMX.Repositories
{
    public class DeviceRepository
    {
        private readonly string connectionString;

        public DeviceRepository()
        {
            var setting = ConfigurationManager.ConnectionStrings["DeviceDb"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DeviceDb' tidak ditemukan di Web.config.");
            }

            connectionString = setting.ConnectionString;
        }

        public List<Devices> GetAll()
        {
            var result = new List<Devices>();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(
                    "SELECT id, type, name, protocol, status FROM devices ORDER BY id",
                    connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(Map(reader));
                    }
                }
            }

            return result;
        }

        public Devices GetById(string id)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(
                    "SELECT id, type, name, protocol, status FROM devices WHERE id = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
        }

        public Devices Add(Devices devices)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new NpgsqlCommand(
                    "INSERT INTO devices (id, type, name, protocol, status) " +
                    "VALUES (@id, @type, @name, @protocol, @status)",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", devices.Id);
                    command.Parameters.AddWithValue("@type", devices.Type);
                    command.Parameters.AddWithValue("@name", devices.Name);
                    command.Parameters.AddWithValue("@protocol", devices.Protocol);
                    command.Parameters.AddWithValue("@status", devices.Status);

                    try
                    {
                        return command.ExecuteNonQuery() == 1 ? devices : null;
                    }
                    catch (PostgresException ex) when (ex.SqlState == "23505")
                    {
                        return null;
                    }
                }
            }
        }

        private static Devices Map(NpgsqlDataReader reader)
        {
            return new Devices
            {
                Id = reader.GetString(reader.GetOrdinal("id")),
                Type = reader.GetString(reader.GetOrdinal("type")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Protocol = reader.GetString(reader.GetOrdinal("protocol")),
                Status = reader.GetString(reader.GetOrdinal("status"))
            };
        }
    }
}