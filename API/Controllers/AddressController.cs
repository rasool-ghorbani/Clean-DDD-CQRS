using Application.Features.Customers.Addresses.Commands.CreateAddress;
using Application.Features.Customers.Addresses.Commands.DeleteAddress;
using Application.Features.Customers.Addresses.Commands.UpdateAddress;
using Application.Features.Customers.Addresses.Queries.GetAddressById;
using Application.Features.Customers.Addresses.Queries.GetAddressesByCustomerId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[Action]")]
    public class AddressController : ControllerBase
    {
        private readonly ISender _mediatr;

        public AddressController(ISender mediatr)
        {
            _mediatr = mediatr;
        }

        // ===========================
        // Query: Get All Addresses of a Customer
        // ===========================
        [HttpGet]
        public async Task<IActionResult> GetByCustomerId([FromQuery] GetAddressesByCustomerIdQuery payload, CancellationToken cancellationToken = default)
        {
            var result = await _mediatr.Send(payload, cancellationToken);
            return Ok(result);
        }

        // ===========================
        // Query: Get Address by Id
        // ===========================
        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] GetAddressByIdQuery payload, CancellationToken cancellationToken = default)
        {
            var result = await _mediatr.Send(payload, cancellationToken);
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        // ===========================
        // Command: Create Address
        // ===========================
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateAddressCommand payload, CancellationToken cancellationToken = default)
        {
            var result = await _mediatr.Send(payload, cancellationToken);
            return Ok(result); // برمی‌گردونه Id جدید Address
        }

        // ===========================
        // Command: Update Address
        // ===========================
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAddressCommand payload, CancellationToken cancellationToken = default)
        {
            await _mediatr.Send(payload, cancellationToken);
            return Ok(null);
        }

        // ===========================
        // Command: Delete Address (Soft Delete)
        // ===========================
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteAddressCommand payload, CancellationToken cancellationToken = default)
        {
            await _mediatr.Send(payload, cancellationToken);
            return Ok(null);
        }
    }

}
