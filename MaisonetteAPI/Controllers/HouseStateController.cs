using MaisonetteAPI.Entities;
using MaisonetteAPI.Entities.Contexts;
using MaisonetteAPI.Hubs;
using MaisonetteAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;


namespace MaisonetteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HouseStateController : ControllerBase
    {
        public readonly MyDbContext _dbContext;
        private readonly MqttService _mqttService;
        private IHubContext<HouseHub> _hubContext;

        public HouseStateController(MyDbContext dbContext, MqttService mqttService, IHubContext<HouseHub> hubContext)
        {
            _dbContext = dbContext;
            _mqttService = mqttService;
            _hubContext = hubContext;
        }



        // *********************************************************************
        //                                G E T
        // *********************************************************************
        // ------------------------- GetState() ----------------------------
        [HttpGet]
        public IActionResult GetState()
        {
            HouseState? state = _dbContext.HouseState
                .OrderByDescending(hs => hs.Id)?.FirstOrDefault();
            if(state is null )
            {
                return NotFound("Rien de trouvé !!!!");
            }
            return Ok(state);
        }
        // ------------------------- GetTemp() ----------------------------
        [HttpGet("Temperature")]
        public IActionResult GetTemp()
        {
            //------------ lire temperature depuis capteurs
            double temperature = 0; //ReadTemperature(); // fonction a definir
            if (temperature < 0 && temperature > 40)
            {
                Console.WriteLine($"Warning/!\\  Temperature !!  :{temperature}");
            }
            return Ok(new {value= temperature});
        }
        // ------------------------- GetHumidity() ----------------------------
        [HttpGet("Humidity")]
        public IActionResult GetHumidity()
        {
            //------------ lire temperature depuis capteurs
            double humidity = 0; // ReadHumidity();  // fonction a definir
            if (humidity < 0 && humidity > 40)
            {
                Console.WriteLine($"Warning/!\\  Humidity !!  :{humidity}");
            }
            return Ok(new { value = humidity });
        }

        // *********************************************************************
        //                                P O S T
        // *********************************************************************
        // ------------------------- ToggleHumidityTemp() ----------------------------
        [HttpPost("HumidTemp")]
        public IActionResult ToggleHumidityTemp([FromBody]HouseState houseState)
        {
            Console.WriteLine("Check Humidity and Temperature  ");
            HouseState state = _dbContext.HouseState.SingleOrDefault(hs => hs.Id == houseState.Id)!;

            if (state.Humidity > 70 || (state.Temperature < 0 && state.Temperature > 40))
            {
                Console.WriteLine($"Warning/!\\  Humidity : {state.Humidity} or Temperature at the limit  !!  :{state.Temperature}");
            }
            return Ok(state);
        }
        // ------------------------- ToggleHumidity() ----------------------------
        [HttpPost("Humidity")]
        public IActionResult ToggleHumidity([FromBody] HouseState houseState)
        {
            Console.WriteLine("Check Humidity  ");
            HouseState state = _dbContext.HouseState.SingleOrDefault(hs => hs.Id == houseState.Id)!;

            if (state.Humidity > 70)
            {
                Console.WriteLine($"Warning/!\\  Humidity !!  :{state.Humidity}");
            }
            return Ok(state);// 200
        }
        // ------------------------- ToggleLight() ----------------------------
        [HttpPost("Fan")]
        public async Task<IActionResult> ToggleLight()
        {
            // Contacter maisonnette pour allumer lampe
            Console.WriteLine("Toggle  Fan  !!!");
            await _mqttService.StartAsync(CancellationToken.None);
            await _mqttService.PublishAsync("maisonnette/Fan","");
            await _mqttService.StopAsync(CancellationToken.None);

            return NoContent(); // 204
        }
        // ------------------------- AddHouseState() ----------------------------
        [HttpPost("AddState")]
        public IActionResult AddHouseState([FromBody] HouseState houseState) // [FromBody] indique ce que l'on veut recevoir
        {
            _dbContext.Add(houseState);     // va stocker les nvelles données dans la db
            _dbContext.SaveChanges();       // "commit"
            _hubContext.Clients.All.SendAsync("newState", houseState);
            return Created(); // 201
        }
        // *********************************************************************
        //                                P U T
        // *********************************************************************
        // ------------------------- ToggleFan() ----------------------------
        [HttpPut("Fan")]
        public IActionResult ToggleFan([FromBody] HouseState houseState)
        {
            Console.WriteLine("Check Fan  ");
            HouseState state = _dbContext.HouseState.SingleOrDefault(hs => hs.Id == houseState.Id)!;

            return Ok(state);
        }

        // *********************************************************************
        //                             D E L E T E
        // *********************************************************************


    }
}
