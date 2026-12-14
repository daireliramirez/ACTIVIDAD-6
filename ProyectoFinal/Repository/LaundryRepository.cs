using LaundryApp.Connection;
using LaundryApp.Models;
using Microsoft.Data.Sqlite;

namespace LaundryApp.Repository;

public class LaundryRepository(AppDbContext dbContext) {
 
  private readonly AppDbContext _dbContext = dbContext;

  public List<Laundry> FindAll() {
   List<Laundry> laundry = _dbContext.Laundry.ToList();

   return laundry;
  }

  public bool ExistOne() {
    return _dbContext.Laundry.Any();
  }

  public int Delete(int id) {
    var laundry = _dbContext.Laundry.FirstOrDefault( b => b.IdLavanderia == id);

    if(laundry is null) return 0;

    _dbContext.Laundry.Remove(laundry);
    _dbContext.SaveChanges();

    return 1;
  }

  public int Create(string nombre, string horario, string direccion) {
    Laundry laundry = new(){Nombre = nombre, Horario = horario, Direccion = direccion};
  
  _dbContext.Add(laundry);

  return _dbContext.SaveChanges();
  }

  public int Update(int id, string nombre, string horario, string direccion) {
   var laundry = _dbContext.Laundry.FirstOrDefault( b => b.IdLavanderia == id);

    if(laundry is null) return 0;

    laundry.Nombre = nombre;
    laundry.Horario = horario;
    laundry.Direccion = direccion;

    return _dbContext.SaveChanges();

  }
 }