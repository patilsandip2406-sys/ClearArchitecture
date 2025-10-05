using CleanArch.Application.Commands;
using CleanArch.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OutstandingCardHoldersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OutstandingCardHoldersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetOutStandingCardHolders()
        {
            CardHolderDto[] cardHolders = new CardHolderDto[5];
            cardHolders[0] = new CardHolderDto("Alice Johnson", 150.75m);
            cardHolders[1] = new CardHolderDto("Bob Smith", 0.00m);
            cardHolders[2] = new CardHolderDto("Charlie Brown", 320.50m);
            cardHolders[3] = new CardHolderDto("Diana Miller", 0.00m);
            cardHolders[4] = new CardHolderDto("Edward Davis", 50.25m);

            try
            {
                var result = await _mediator.Send(new CardHolderCommand(cardHolders));
                if (result is null) return NotFound();
                return Ok(result);
            }
            catch (System.InvalidOperationException ex)
            {
                // Check ex.InnerException here
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return BadRequest(ex);
                throw;
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
                throw;
            }
            
        }
    }
}
