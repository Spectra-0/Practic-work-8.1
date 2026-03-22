using System;
using System.Collections.Generic;

namespace LogisticsAdapter
{
    public interface IInternalDeliveryService
    {
        void DeliverOrder(string orderId);
        string GetDeliveryStatus(string orderId);
        double CalculateDeliveryCost(string orderId);
    }

    public class InternalDeliveryService : IInternalDeliveryService
    {
        private Dictionary<string, string> _orders = new Dictionary<string, string>();
        private Dictionary<string, double> _orderCosts = new Dictionary<string, double>();

        public InternalDeliveryService()
        {
            _orders["ORD-001"] = "Доставлен";
            _orders["ORD-002"] = "В пути";
            _orders["ORD-003"] = "Ожидает отправки";

            _orderCosts["ORD-001"] = 350.00;
            _orderCosts["ORD-002"] = 420.00;
            _orderCosts["ORD-003"] = 280.00;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine($"[Внутренняя служба] Начинаем доставку заказа {orderId}");

                if (!_orders.ContainsKey(orderId))
                {
                    _orders[orderId] = "В обработке";
                    _orderCosts[orderId] = 300.00;
                }

                _orders[orderId] = "Доставлен";
                Console.WriteLine($"[Внутренняя служба] Заказ {orderId} успешно доставлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка] Внутренняя доставка: {ex.Message}");
                throw;
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                if (_orders.ContainsKey(orderId))
                    return $"[Внутренняя служба] Статус заказа {orderId}: {_orders[orderId]}";

                return $"[Внутренняя служба] Заказ {orderId} не найден";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка] Получение статуса: {ex.Message}");
                return "Ошибка получения статуса";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                if (_orderCosts.ContainsKey(orderId))
                    return _orderCosts[orderId];

                return 300.00;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка] Расчет стоимости: {ex.Message}");
                return 0;
            }
        }
    }

    public class ExternalLogisticsServiceA
    {
        private Dictionary<int, string> _shipments = new Dictionary<int, string>();
        private Dictionary<int, double> _shipmentCosts = new Dictionary<int, double>();

        public ExternalLogisticsServiceA()
        {
            _shipments[1001] = "Delivered";
            _shipments[1002] = "In transit";
            _shipments[1003] = "Pending";

            _shipmentCosts[1001] = 25.50;
            _shipmentCosts[1002] = 32.00;
            _shipmentCosts[1003] = 18.75;
        }

        public void ShipItem(int itemId)
        {
            Console.WriteLine($"[LogisticsServiceA] Отправка предмета ID: {itemId}");

            if (!_shipments.ContainsKey(itemId))
            {
                _shipments[itemId] = "Processing";
                _shipmentCosts[itemId] = 20.00;
            }

            _shipments[itemId] = "Shipped";
        }

        public string TrackShipment(int shipmentId)
        {
            if (_shipments.ContainsKey(shipmentId))
                return _shipments[shipmentId];

            return "Not found";
        }

        public double GetShippingCost(int shipmentId)
        {
            if (_shipmentCosts.ContainsKey(shipmentId))
                return _shipmentCosts[shipmentId];

            return 0;
        }
    }

    public class ExternalLogisticsServiceB
    {
        private Dictionary<string, string> _packages = new Dictionary<string, string>();
        private Dictionary<string, double> _packageCosts = new Dictionary<string, double>();

        public ExternalLogisticsServiceB()
        {
            _packages["PKG-ABC-001"] = "Delivered";
            _packages["PKG-ABC-002"] = "In transit";
            _packages["PKG-ABC-003"] = "Awaiting pickup";

            _packageCosts["PKG-ABC-001"] = 45.00;
            _packageCosts["PKG-ABC-002"] = 38.50;
            _packageCosts["PKG-ABC-003"] = 52.30;
        }

        public void SendPackage(string packageInfo)
        {
            Console.WriteLine($"[LogisticsServiceB] Отправка посылки: {packageInfo}");

            var trackingCode = $"PKG-{DateTime.Now.Ticks}";
            _packages[trackingCode] = "Processing";
            _packageCosts[trackingCode] = 40.00;
        }

        public string CheckPackageStatus(string trackingCode)
        {
            if (_packages.ContainsKey(trackingCode))
                return _packages[trackingCode];

            return "Package not found";
        }

        public double CalculatePackageCost(string trackingCode)
        {
            if (_packageCosts.ContainsKey(trackingCode))
                return _packageCosts[trackingCode];

            return 0;
        }
    }

    public class DhlLogisticsService
    {
        private Dictionary<string, string> _trackings = new Dictionary<string, string>();
        private Dictionary<string, double> _prices = new Dictionary<string, double>();

        public DhlLogisticsService()
        {
            _trackings["DHL-001"] = "DELIVERED";
            _trackings["DHL-002"] = "IN_TRANSIT";
            _trackings["DHL-003"] = "CREATED";

            _prices["DHL-001"] = 67.80;
            _prices["DHL-002"] = 54.25;
            _prices["DHL-003"] = 42.50;
        }

        public void CreateShipment(string shipmentId, double weight)
        {
            Console.WriteLine($"[DHL] Создание отправления {shipmentId}, вес: {weight} кг");
            _trackings[shipmentId] = "CREATED";
            _prices[shipmentId] = weight * 15.50;
        }

        public string GetTrackingInfo(string trackingNumber)
        {
            if (_trackings.ContainsKey(trackingNumber))
                return _trackings[trackingNumber];

            return "UNKNOWN";
        }

        public double GetPrice(string trackingNumber)
        {
            if (_prices.ContainsKey(trackingNumber))
                return _prices[trackingNumber];

            return 0;
        }
    }

    public class LogisticsAdapterA : IInternalDeliveryService
    {
        private ExternalLogisticsServiceA _serviceA;
        private Dictionary<string, int> _orderMapping = new Dictionary<string, int>();

        public LogisticsAdapterA(ExternalLogisticsServiceA serviceA)
        {
            _serviceA = serviceA;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine($"[Адаптер A] Обработка заказа {orderId} через ExternalLogisticsServiceA");

                int itemId;
                if (!_orderMapping.ContainsKey(orderId))
                {
                    itemId = new Random().Next(2000, 3000);
                    _orderMapping[orderId] = itemId;
                }
                else
                {
                    itemId = _orderMapping[orderId];
                }

                _serviceA.ShipItem(itemId);
                Console.WriteLine($"[Адаптер A] Заказ {orderId} передан в стороннюю службу (Item ID: {itemId})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер A ОШИБКА] {ex.Message}");
                throw;
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return "[Адаптер A] Заказ не найден в системе";

                var itemId = _orderMapping[orderId];
                var status = _serviceA.TrackShipment(itemId);

                string russianStatus = status switch
                {
                    "Delivered" => "Доставлен",
                    "Shipped" => "Отправлен",
                    "In transit" => "В пути",
                    "Processing" => "В обработке",
                    _ => status
                };

                return $"[Адаптер A] Статус заказа {orderId}: {russianStatus}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер A ОШИБКА] Получение статуса: {ex.Message}");
                return "Ошибка получения статуса";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return 350.00;

                var itemId = _orderMapping[orderId];
                var costInUSD = _serviceA.GetShippingCost(itemId);
                var costInRub = costInUSD * 95.00;

                Console.WriteLine($"[Адаптер A] Стоимость доставки для {orderId}: {costInRub:F2} руб. ({costInUSD:F2} USD)");
                return costInRub;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер A ОШИБКА] Расчет стоимости: {ex.Message}");
                return 400.00;
            }
        }
    }

    public class LogisticsAdapterB : IInternalDeliveryService
    {
        private ExternalLogisticsServiceB _serviceB;
        private Dictionary<string, string> _orderMapping = new Dictionary<string, string>();

        public LogisticsAdapterB(ExternalLogisticsServiceB serviceB)
        {
            _serviceB = serviceB;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine($"[Адаптер B] Обработка заказа {orderId} через ExternalLogisticsServiceB");

                if (!_orderMapping.ContainsKey(orderId))
                {
                    var packageInfo = $"Order: {orderId}, Weight: 2.5kg";
                    _serviceB.SendPackage(packageInfo);
                    var trackingCode = $"PKG-{DateTime.Now.Ticks}";
                    _orderMapping[orderId] = trackingCode;
                    Console.WriteLine($"[Адаптер B] Заказ {orderId} передан в службу B (Tracking: {trackingCode})");
                }
                else
                {
                    var existingTracking = _orderMapping[orderId];
                    Console.WriteLine($"[Адаптер B] Заказ {orderId} уже существует (Tracking: {existingTracking})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер B ОШИБКА] {ex.Message}");
                throw;
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return "[Адаптер B] Заказ не найден в системе";

                var trackingCode = _orderMapping[orderId];
                var status = _serviceB.CheckPackageStatus(trackingCode);

                string russianStatus = status switch
                {
                    "Delivered" => "Доставлен",
                    "In transit" => "В пути",
                    "Awaiting pickup" => "Ожидает получения",
                    "Processing" => "В обработке",
                    _ => status
                };

                return $"[Адаптер B] Статус заказа {orderId}: {russianStatus}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер B ОШИБКА] Получение статуса: {ex.Message}");
                return "Ошибка получения статуса";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return 380.00;

                var trackingCode = _orderMapping[orderId];
                var cost = _serviceB.CalculatePackageCost(trackingCode);

                if (cost == 0) cost = 400.00;

                Console.WriteLine($"[Адаптер B] Стоимость доставки для {orderId}: {cost:F2} руб.");
                return cost;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Адаптер B ОШИБКА] Расчет стоимости: {ex.Message}");
                return 420.00;
            }
        }
    }

    public class DhlAdapter : IInternalDeliveryService
    {
        private DhlLogisticsService _dhl;
        private Dictionary<string, string> _orderMapping = new Dictionary<string, string>();

        public DhlAdapter(DhlLogisticsService dhl)
        {
            _dhl = dhl;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine($"[DHL Адаптер] Обработка заказа {orderId} через DHL");

                if (!_orderMapping.ContainsKey(orderId))
                {
                    var shipmentId = $"DHL-{orderId}";
                    _orderMapping[orderId] = shipmentId;
                    _dhl.CreateShipment(shipmentId, 3.2);
                    Console.WriteLine($"[DHL Адаптер] Заказ {orderId} передан в DHL (Shipment: {shipmentId})");
                }
                else
                {
                    var existingShipment = _orderMapping[orderId];
                    Console.WriteLine($"[DHL Адаптер] Заказ {orderId} уже существует (Shipment: {existingShipment})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DHL Адаптер ОШИБКА] {ex.Message}");
                throw;
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return "[DHL Адаптер] Заказ не найден";

                var trackingNumber = _orderMapping[orderId];
                var status = _dhl.GetTrackingInfo(trackingNumber);

                string russianStatus = status switch
                {
                    "DELIVERED" => "Доставлен",
                    "IN_TRANSIT" => "В пути",
                    "CREATED" => "Создан",
                    _ => status
                };

                return $"[DHL Адаптер] Статус заказа {orderId}: {russianStatus}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DHL Адаптер ОШИБКА] {ex.Message}");
                return "Ошибка получения статуса";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                if (!_orderMapping.ContainsKey(orderId))
                    return 500.00;

                var trackingNumber = _orderMapping[orderId];
                var costInUSD = _dhl.GetPrice(trackingNumber);
                var costInRub = costInUSD * 95.00;

                Console.WriteLine($"[DHL Адаптер] Стоимость доставки для {orderId}: {costInRub:F2} руб.");
                return costInRub;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DHL Адаптер ОШИБКА] {ex.Message}");
                return 520.00;
            }
        }
    }

    public static class DeliveryServiceFactory
    {
        public enum ServiceType
        {
            Internal,
            LogisticsA,
            LogisticsB,
            DHL
        }

        public static IInternalDeliveryService CreateService(ServiceType type)
        {
            return type switch
            {
                ServiceType.Internal => new InternalDeliveryService(),
                ServiceType.LogisticsA => new LogisticsAdapterA(new ExternalLogisticsServiceA()),
                ServiceType.LogisticsB => new LogisticsAdapterB(new ExternalLogisticsServiceB()),
                ServiceType.DHL => new DhlAdapter(new DhlLogisticsService()),
                _ => throw new ArgumentException($"Неизвестный тип службы: {type}")
            };
        }

        public static IInternalDeliveryService CreateService(string typeName)
        {
            return typeName?.ToLower() switch
            {
                "internal" => new InternalDeliveryService(),
                "logisticsa" or "a" => new LogisticsAdapterA(new ExternalLogisticsServiceA()),
                "logisticsb" or "b" => new LogisticsAdapterB(new ExternalLogisticsServiceB()),
                "dhl" => new DhlAdapter(new DhlLogisticsService()),
                _ => throw new ArgumentException($"Неизвестный тип службы: {typeName}")
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА МОНИТОРИНГА ЛОГИСТИКИ ===\n");

            var testOrders = new[] { "ORD-001", "ORD-002", "ORD-003", "ORD-004" };

            Console.WriteLine("1. Тестирование внутренней службы доставки:");
            var internalService = DeliveryServiceFactory.CreateService(DeliveryServiceFactory.ServiceType.Internal);
            TestDeliveryService(internalService, testOrders[0]);

            Console.WriteLine("\n" + new string('-', 80) + "\n");

            Console.WriteLine("2. Тестирование адаптера для LogisticsServiceA:");
            var serviceA = DeliveryServiceFactory.CreateService(DeliveryServiceFactory.ServiceType.LogisticsA);
            TestDeliveryService(serviceA, testOrders[1]);

            Console.WriteLine("\n" + new string('-', 80) + "\n");

            Console.WriteLine("3. Тестирование адаптера для LogisticsServiceB:");
            var serviceB = DeliveryServiceFactory.CreateService(DeliveryServiceFactory.ServiceType.LogisticsB);
            TestDeliveryService(serviceB, testOrders[2]);

            Console.WriteLine("\n" + new string('-', 80) + "\n");

            Console.WriteLine("4. Тестирование адаптера для DHL:");
            var dhlService = DeliveryServiceFactory.CreateService("DHL");
            TestDeliveryService(dhlService, testOrders[3]);

            Console.WriteLine("\n" + new string('-', 80) + "\n");

            Console.WriteLine("5. Демонстрация обработки ошибок:");
            try
            {
                var invalidService = DeliveryServiceFactory.CreateService("unknown");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }

        static void TestDeliveryService(IInternalDeliveryService service, string orderId)
        {
            Console.WriteLine($"\n--- Тестирование для заказа: {orderId} ---");

            var status = service.GetDeliveryStatus(orderId);
            Console.WriteLine($"Статус до: {status}");

            var cost = service.CalculateDeliveryCost(orderId);
            Console.WriteLine($"Стоимость доставки: {cost:F2} руб.");

            service.DeliverOrder(orderId);

            status = service.GetDeliveryStatus(orderId);
            Console.WriteLine($"Статус после: {status}");

            cost = service.CalculateDeliveryCost(orderId);
            Console.WriteLine($"Стоимость после доставки: {cost:F2} руб.");
        }
    }
}