using ApiBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;



namespace ApiBiblioteca.Controllers;



[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly BibliotecaContext _context;



    public UsuarioController(BibliotecaContext context)
    {
        _context = context;
    }



    // READ
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> ObtenerUsuarios()
    {
        return await _context.Usuarios.ToListAsync();
    }



    // READ POR ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> ObtenerUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);



        if (usuario == null)
            return NotFound();



        return usuario;
    }



    // CREATE
    [HttpPost]
    public async Task<ActionResult<Usuario>> CrearUsuario(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);



        await _context.SaveChangesAsync();



        return CreatedAtAction(
            nameof(ObtenerUsuario),
            new { id = usuario.Id },
            usuario);
    }



    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarUsuario(int id, Usuario usuario)
    {
        if (id != usuario.Id)
            return BadRequest();



        _context.Entry(usuario).State =
            EntityState.Modified;



        await _context.SaveChangesAsync();



        return NoContent();
    }



    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);



        if (usuario == null)
            return NotFound();



        _context.Usuarios.Remove(usuario);



        await _context.SaveChangesAsync();



        return NoContent();
    }



    // PARAMETRO SQL
    [HttpGet("buscar/{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var parametro = new SqliteParameter("@id", id);



        var usuarios = await _context.Usuarios
            .FromSqlRaw(
                "SELECT * FROM Usuario WHERE ID = @id",
                parametro)
            .ToListAsync();



        return Ok(usuarios);
    }
}

