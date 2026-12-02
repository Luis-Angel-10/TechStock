namespace TechStock.API.Services;

public class RecursoNoEncontradoException(string mensaje) : Exception(mensaje);
