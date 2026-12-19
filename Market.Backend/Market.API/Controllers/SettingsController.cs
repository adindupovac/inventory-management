using Market.Application.Modules.Settings.AppSettings.Commands.Update;
using Market.Application.Modules.Settings.AppSettings.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class SettingsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public Task<GetAppSettingsQueryDto> Get(CancellationToken ct) => sender.Send(new GetAppSettingsQuery(), ct);

        [HttpPut]
        [Authorize(Policy = PolicyNames.Admin)]
        public async Task Update(UpdateAppSettingsCommand command, CancellationToken ct) => await sender.Send(command, ct);
    }
}