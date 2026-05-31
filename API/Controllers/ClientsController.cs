using API.Models;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public ClientsController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public List<Client> GetClients()
        {
            //return context.Clients.OrderByDescending(c=>c.Id).ToList();
            return context.Clients.FromSqlRaw("SELECT * FROM Clients ORDER BY Id DESC").ToList();

        }

        [HttpGet("{id}")]
        public IActionResult GetClient(int id)
        {
            //var client = context.Clients.Find(id);
            var client = context.Clients.FromSqlInterpolated($"Select * from Clients where id = {id}").FirstOrDefault();
            if (client == null)
            {
                return NotFound();
            }

            return Ok(client);
        }

        [HttpPost]
        public IActionResult CreateClient(ClientDto clientDto)
        {
            //        var otherClient = context.Clients.FirstOrDefault(c => c.Email == clientDto.Email);
            var otherClient = context.Clients.FromSqlInterpolated($"Select * from Clients where email = {clientDto.Email}").FirstOrDefault();
            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The Email Address is already Used");
                var validation = new ValidationProblemDetails(ModelState);
                return BadRequest(validation);
            }

            var client = new Client
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Phone = clientDto.Phone,
                Address = clientDto.Address,
                Status = clientDto.Status,
                CreatedAt = DateTime.Now,
            };

            //context.Clients.Add(client);
            //context.SaveChanges();

            context.Database.ExecuteSqlInterpolated($@"
    INSERT INTO Clients
    (
        FirstName,
        LastName,
        Email,
        Phone,
        Address,
        Status,
        CreatedAt
    )
    VALUES
    (
        {client.FirstName},
        {client.LastName},
        {client.Email},
        {client.Phone},
        {client.Address},
        {client.Status},
        {DateTime.Now}
    )
");
            return Ok(client);
        }


        [HttpPut("{id}")]
        public IActionResult EditClient(int id,ClientDto clientDto)
        {
            //var otherClient = context.Clients.FirstOrDefault(c => c.Id != id && c.Email == clientDto.Email);
            var otherClient = context.Clients.FromSqlInterpolated($"Select * from clients where id != {id} and email ={clientDto.Email}").FirstOrDefault();
            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The Email Address is already used");
                var validation = new ValidationProblemDetails(ModelState);
                return BadRequest(validation);
            }

            var client = context.Clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }
            //client.FirstName = clientDto.FirstName;
            //client.LastName = clientDto.LastName;
            //client.Email = clientDto.Email;
            //client.Phone = clientDto.Phone ?? "";
            //client.Address = clientDto.Address ?? "";
            //client.Status = clientDto.Status;
            
            //context.SaveChanges();

            context.Database.ExecuteSqlInterpolated($@"
        UPDATE Clients
        SET
            FirstName = {clientDto.FirstName},
            LastName = {clientDto.LastName},
            Email = {clientDto.Email},
            Phone = {clientDto.Phone ?? ""},
            Address = {clientDto.Address ?? ""},
            Status = {clientDto.Status}
        WHERE Id = {id}
    ");

            return Ok(client);
        }


        //Delete
        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
            //var client = context.Clients.Find(id);
            var client = context.Clients.FromSqlInterpolated($"Select * from Clients where id = {id}").FirstOrDefault();
            if (client == null)
            {
                return NotFound();
            }

            //context.Clients.Remove(client);
            //context.SaveChanges();


            context.Database.ExecuteSqlInterpolated($@"Delete from Clients where id = {id}");

            return Ok();
        }
        }
}
