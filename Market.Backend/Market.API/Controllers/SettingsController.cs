using Market.Application.Modules.Settings.AppSettings.Queries.Get;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class SettingsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public Task<GetAppSettingsQueryDto> Get(CancellationToken ct) => sender.Send(new GetAppSettingsQuery(), ct);
    }
}