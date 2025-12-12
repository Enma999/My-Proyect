using System.Net.Mail; // <-- Nuevo
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaSystem.API.Data;
using PizzaSystem.Models.Entities;

namespace PizzaSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly PizzaSystemDbContext _context;

        public OrdersController(PizzaSystemDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            // Incluye los datos del Cliente y la Pizza para que se vean los nombres en la tabla
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Pizza)
                .Include(o => o.Combo)
                .ToListAsync();
        }

        // Agrega o verifica que este método exista en OrdersController.cs
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest("El ID del pedido no coincide.");
            }

            // Opcional: Validar que el cliente o la pizza existan si los IDs no son nulos
            if (order.CustomerId.HasValue && !_context.Customers.Any(c => c.Id == order.CustomerId))
            {
                return NotFound($"Cliente con ID {order.CustomerId} no encontrado.");
            }

            // Limpiar relaciones
            order.Customer = null;
            order.Pizza = null;
            order.Combo = null;

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Orders.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            // Validar que el cliente existe antes de guardar
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == order.CustomerId);
            if (!customerExists)
            {
                return BadRequest("El ID del Cliente no existe. Crea el cliente primero.");
            }

            // Limpiamos las navegaciones para evitar errores de ciclo
            order.Customer = null;
            order.Pizza = null;
            order.Combo = null;
            order.Route = null;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOrders), new { id = order.Id }, order);
        }

        // POST: api/Orders/SendReceiptEmail/5
        [HttpPost("SendReceiptEmail/{id}")]
        public async Task<IActionResult> SendReceiptEmail(int id)
        {
            // --- CONFIGURACIÓN DE CORREO (¡REVISA ESTO!) ---
            // 🛑 DEBES USAR TU CONTRASEÑA DE APLICACIÓN DE 16 DÍGITOS
            const string SENDER_EMAIL = "tucorreo@gmail.com";
            const string SENDER_PASSWORD = "TU_CONTRASEÑA_DE_APLICACION";
            const string SENDER_NAME = "Pizzería Enmanuel";
            // ---------------------------------------------------

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Pizza)
                .Include(o => o.Combo)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound("Pedido no encontrado.");
            if (order.Customer == null || string.IsNullOrEmpty(order.Customer.Email))
                return BadRequest("El cliente no tiene correo electrónico registrado.");

            try
            {
                var mail = new MailMessage();
                mail.From = new MailAddress(SENDER_EMAIL, SENDER_NAME);
                mail.To.Add(order.Customer.Email);
                mail.Subject = $"Recibo de Pedido #{order.Id}";
                mail.Body = "Contenido HTML del recibo..."; // (El cuerpo HTML que ya tenías)
                mail.IsBodyHtml = true;

                // Configuración más compatible (Puerto 587 con SSL)
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    EnableSsl = true,
                    UseDefaultCredentials = false, // Forzar uso de credenciales explícitas
                    Credentials = new NetworkCredential(SENDER_EMAIL, SENDER_PASSWORD),
                };

                await smtpClient.SendMailAsync(mail);
                return Ok(new { message = $"Recibo enviado a {order.Customer.Email}." });
            }
            catch (SmtpException smtpEx)
            {
                // Esto captura la falla de autenticación (5.7.0)
                string authError = $"Error al enviar el correo: El servidor SMTP (Gmail) rechazó la conexión. Verifique que la Contraseña de Aplicación de 16 dígitos sea correcta.";
                return StatusCode(500, authError);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error desconocido: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
