
using MQTTnet;

namespace MaisonetteAPI.Services
{
    public class MqttService : IHostedService
    {
        private IMqttClient? _client;
        private MqttClientOptions? _options;
        private readonly  ILogger<MqttService> _logger;
        public bool IsConnected => _client?.IsConnected ?? false;

        public MqttService(ILogger<MqttService> logger)
        {
            _logger = logger;
        }

        //------------------------------------ Lancement communication
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            MqttClientFactory factory = new MqttClientFactory();
            _client = factory.CreateMqttClient();
            _options = new MqttClientOptionsBuilder()
                .WithTcpServer("localhost",1883)  // broker local (image docker)
                .WithClientId("MaisonetteAPI")    // Id de l'api dans le broker
                .Build();

            _client.ConnectedAsync += (ct) =>
            {
                _logger.LogInformation("Connected");
                return  Task.CompletedTask;
            };
            await _client.ConnectAsync(_options, cancellationToken);
        }

        //------------------------------------ Arret  communication
        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (IsConnected)
            {
                await _client.DisconnectAsync();
                _logger.LogInformation("Disconnected");
            }
        }
        //------------------------------- Publication  communication
        public async Task PublishAsync(string topic,string payload)
        {
            if (!IsConnected)
            {
                _logger.LogError("Not Connected");
                return;
            }
            MqttApplicationMessage message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payload)
                .Build();

            await _client!.PublishAsync(message);
        }
    }
}
