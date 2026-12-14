using Microsoft.Data.Sqlite;
using LaundryApp.Database;

var db =  new Database("./laundry.db");
var connection = db.Getconnection();

//CONSULTA A LA BASE DE DATOS
var sql = "SELECT * FROM cliente";

using var command = new SqliteCommand(sql, connection);
var reader = command.ExecuteReader();

// while (reader.Read()) {
//    var id = reader.GetInt32(0);
//    var firstName = reader.GetString(1);
//    var lastName = reader.GetString(2);
//    var telefono = reader.GetInt32(3);
//  Console.WriteLine($"El cliente con id {id} se llama {firstName} {lastName} y su telefono es {telefono}");
// } 

Inserta registro en la base de datos
var sql = "INSERT INTO cliente(nombre, apellido, telefono) VALUES(@nombre, @apellido, @telefono)RETURNING id_cliente;";

command.Parameters.AddWithValues("@nombre", "Daireli");
command.Parameters.AddWithValues("@apellido", "Ramirez");
command.Parameters.AddWithValues("@telefono", "809-123-1234");

var lasId = commandId.ExecuteScalar();
//var rowInserted = command.ExecuteNonQuery();

// Recuperar el id generado

Console.WriteLine($"El ultimo registro insertado es: {lastIdInserted}");

//ELIMINAR
//  var sql = "DELETE FROM cliente WHERE id_cliente = @id_cliente";
//  int id = 2;

//  using var command = new SqliteCommand(sql, connection);
//  command.Parameters.AddWithValues("@id_cliente", id);

// var rowDeleted = command.ExecuteNonQuery();
// Console.WriteLine($"El cliente con el id {id} fue eliminado");

//ACTUALIZAR
var sql = """
UPDATE cliente SET nombre = @nombre, apellido = @apellido, telefono = @telefono
WHERE id_cliente = @id;

""";
int id = 2;

using var command = nre SqliteCommand(sql, connection);

command.Parameters.AddWithValues("@nombre", "Daireli");
command.Parameters.AddWithValues("@apellido", "Ramirez");
command.Parameters.AddWithValues("@nombre", "809-123-1234");
command.Parameters.AddWithValues("@id", "2");

var rowUpdate = command.ExecuteNonQuery();
Console.WriteLine($"El cliente con el id {id} ha sido actualizado.");