using Microsoft.Extensions.Hosting;
using MQTTnet;
using MQTTnet.Client;
using System.Text;
using System.Text.Json;
using SmartHomeServer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace SmartHomeServer.Services
{
    public class MqttBackgroundService : BackgroundService
    {
        private IMqttClient _mqttClient;
        private readonly IServiceProvider _serviceProvider;

        public MqttBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var mqttFactory = new MqttFactory();
            _mqttClient = mqttFactory.CreateMqttClient();

            var mqttClientOptions = new MqttClientOptionsBuilder()
                .WithClientId("SmartHomeServer_" + Guid.NewGuid().ToString())
                .WithTcpServer("test.mosquitto.org", 1883)
                .WithCleanSession()
                .Build();

            // Thiết lập sự kiện KHI NHẬN ĐƯỢC TIN NHẮN
            _mqttClient.ApplicationMessageReceivedAsync += async e =>
            {
                string topic = e.ApplicationMessage.Topic;
                string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                Console.WriteLine($"[MQTT Nhận] Topic: {topic} | Dữ liệu: {payload}");

                if (topic == "smarthome/sensors")
                {
                    await ProcessAndSaveSensorData(payload);
                }
            };

            // Thiết lập sự kiện KHI KẾT NỐI THÀNH CÔNG
            _mqttClient.ConnectedAsync += async e =>
            {
                Console.WriteLine("MQTT Service đã kết nối thành công tới test.mosquitto.org!");
                // Phải subscribe sau khi đã kết nối thành công
                await _mqttClient.SubscribeAsync("smarthome/sensors");
                Console.WriteLine("Đã Subscribe vào topic: smarthome/sensors");
            };

            // Thiết lập sự kiện KHI BỊ MẤT KẾT NỐI (Tự động kết nối lại)
            _mqttClient.DisconnectedAsync += async e =>
            {
                Console.WriteLine("MQTT bị mất kết nối! Đang thử kết nối lại...");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                try
                {
                    await _mqttClient.ConnectAsync(mqttClientOptions, stoppingToken);
                }
                catch
                {
                    Console.WriteLine("Kết nối lại thất bại.");
                }
            };

            // Bắt đầu kết nối lần đầu
            try
            {
                await _mqttClient.ConnectAsync(mqttClientOptions, stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khởi tạo MQTT: " + ex.Message);
            }
        }

        private async Task ProcessAndSaveSensorData(string jsonPayload)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(jsonPayload);
                JsonElement root = doc.RootElement;

                int deviceId = root.GetProperty("device_id").GetInt32();
                float temp = root.GetProperty("temperature").GetSingle();
                float humi = root.GetProperty("humidity").GetSingle();
                float light = root.GetProperty("light").GetSingle();

                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<SmartHomeDbContext>();

                    var newSensorData = new SensorDatum
                    {
                        DeviceId = deviceId,
                        Temperature = temp,
                        Humidity = humi,
                        Light = light,
                        Timestamp = DateTime.Now
                    };

                    dbContext.SensorData.Add(newSensorData);
                    await dbContext.SaveChangesAsync();
                    Console.WriteLine("=> Đã lưu vào Database!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xử lý Data: {ex.Message}");
            }
        }
    }
}