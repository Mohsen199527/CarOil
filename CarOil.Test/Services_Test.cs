using CarOil.Infra.JsonServices;
using CarOil.Logic;

namespace CarOil.Test
{
    [TestClass]
    public class Services_Test
    {
        private CustomerService? _services;

        [TestMethod]
        public void Customers_ShouldHaveCustomers_Test()
        {
            //arrange
            string _path = $"E:\\Customers.json";

            //act
            _services = new CustomerService(new CustomerServices(_path));
            var _result = _services.GetAll().Any();

            //assert 
            Assert.AreNotSame(false, _result);
            
        }

        [TestMethod]
        public void AddCustomer_ShouldResultBeTrue_Test()
        {
            //arrange
         string _path = $"E:\\Customers.json";
         _services = new CustomerService(new CustomerServices(_path));

            //act
            var _result = _services.Add(new Shared.Customer() 
            {
                ID = Guid.NewGuid(),
                Name = "ãÍÓä",
                Pnumber = "123456",
                BarCode = "ABC123",
                //Maker = "Toyota",
                //Model = "Camry"
            });

            //assert 
            Assert.IsTrue(_result);
    
        }


        [TestMethod]
        public void CheckValidationOfJsonFile_ShouldReturnFalseWhenFormatOfFileNotCorrect_Test()
        {
            //arrange
            string _path = $"E:\\CustomersFailedFileJson.json";
            _services = new CustomerService(new CustomerServices(_path));

            //act
            var _result = _services.Add(new Shared.Customer()
            {
                ID = Guid.NewGuid(),
                Name = "John Doe",
                Pnumber = "123456",
                BarCode = "ABC123",
                //Maker = "Toyota",
                //Model = "Camry"
            });

            //assert 
            Assert.IsFalse(_result);
        }

        [TestMethod]
        public void UpdateCustomer_ShouldReturnTrue_Test()
        {
            //arrange
            string _path = $"E:\\Customers.json";
            _services = new CustomerService(new CustomerServices(_path));
            var _customer = new Shared.Customer()
            {
                ID = Guid.Parse("c2bda5a0-77c3-45b4-a013-1dd432ddbf72"),
                Name = "Mohsen Ansari",
                Pnumber = "0921122331",
                BarCode = "ABC123",
                //Maker = "Toyota",
                //Model = "Carola"
            };
            
            //act
            _services.Update(_customer);
            //assert

                //from local _services
            var _actualCustomer = _services.Get(_customer.ID); 
            Assert.AreEqual(_customer.ID, _actualCustomer.ID);
            Assert.AreEqual(_customer.Name, _actualCustomer.Name);
            Assert.AreEqual(_customer.Pnumber, _actualCustomer.Pnumber);
            Assert.AreEqual(_customer.BarCode, _actualCustomer.BarCode);
            //Assert.AreEqual(_customer.Maker, _actualCustomer.Maker);
            //Assert.AreEqual(_customer.Model, _actualCustomer.Model);
                //from File Live
            _actualCustomer = _services.GetAll().SingleOrDefault(n=> n.ID == _customer.ID)??new Shared.Customer();
            Assert.AreEqual(_customer.ID, _actualCustomer.ID);
            Assert.AreEqual(_customer.Name, _actualCustomer.Name);
            Assert.AreEqual(_customer.Pnumber, _actualCustomer.Pnumber);
            Assert.AreEqual(_customer.BarCode, _actualCustomer.BarCode);
            //Assert.AreEqual(_customer.Maker, _actualCustomer.Maker);
            //Assert.AreEqual(_customer.Model, _actualCustomer.Model);
        }


        [TestMethod]
        public void DeleteCustomer_ShouldReturnFalseWhenCheckCustomerAfterDelete_Test()
        {
            //arrange
            string _path = $"E:\\Customers.json";
            _services = new CustomerService(new CustomerServices(_path));
            //act
            var _result = _services.Delete(new Shared.Customer()
            {
                ID = Guid.Parse("b1101d66-bc65-4a8c-abb3-67de9f89e6df"),
                Name = "John Doe",
                Pnumber = "123456",
                BarCode = "ABC123",
                //Maker = "Toyota",
                //Model = "Camry"
            });
            //assert 
                //from Local _services
            Assert.AreEqual(Guid.Empty, _services.Get(Guid.Parse("b1101d66-bc65-4a8c-abb3-67de9f89e6df")).ID);
                //from File Live
            Assert.IsNull(_services.GetAll().SingleOrDefault(n=> n.ID == Guid.Parse("b1101d66-bc65-4a8c-abb3-67de9f89e6df")));
        }

        [TestMethod]
        public void GetCustomer_ShouldReturnTrue_Test()
        {
            //arrange
            string _path = $"E:\\Customers.json";
            _services = new CustomerService(new CustomerServices(_path));
            var _Customer = new Shared.Customer()
            {
                ID = Guid.Parse("2d08a025-7d64-4bf1-bfb0-a91a37fd7169"),
                Name = "John Doe",
                Pnumber = "123456",
                BarCode = "ABC123",
                //Maker = "Toyota",
                //Model = "Camry"
            };
            //act
            //assert 
            var _actualCustomer = _services.Get(_Customer.ID);
            Assert.AreNotEqual(Guid.Empty, _actualCustomer.ID);
        }

        [TestMethod]
        public void AddCar_ShouldReturnTrue_Test()
        {
            string _path = $"E:\\Cars.json";
            CarService _services = new CarService(new CarServices(_path));

            //act
            var _result = _services.Add(new Shared.Car()
            {
                ID = Guid.NewGuid(),
                Maker = "Toyota",
                Model = "Camry" , 
                Motor = "V4"
            });
            //assert 
            Assert.IsTrue(_result);
        }

        [TestMethod]
        public void Cars_ShouldHaveCars_Test()
        {
            //arrange
            string _path = $"E:\\Cars.json";

            //act
            CarService _services = new CarService(new CarServices(_path));
            var _result = _services.GetAll().Any();
            //assert 
            Assert.AreNotSame(false, _result);
        }

        [TestMethod]
        public void UpdateCar_ShouldReturnTrue_Test()
        {
            //arrange
            string _path = $"E:\\Cars.json";
            CarService _services = new CarService(new CarServices(_path));
            var _car = new Shared.Car()
            {
                ID = Guid.Parse("19cf60ca-1193-4386-b27a-68522efec002"),
                Maker = "Toyota",
                Model = "Camry",
                Motor = "V4"
            };

            //act
            _services.Update(_car);
            //assert

            //from local _services
            var _actualCustomer = _services.Get(_car.ID);
            Assert.AreEqual(_car.ID, _actualCustomer.ID);
            Assert.AreEqual(_car.Maker, _actualCustomer.Maker);
            Assert.AreEqual(_car.Model, _actualCustomer.Model);
            Assert.AreEqual(_car.Motor, _actualCustomer.Motor);
            //from File Live
            _actualCustomer = _services.GetAll().SingleOrDefault(n => n.ID == _car.ID) ?? new Shared.Car();
            Assert.AreEqual(_car.ID, _actualCustomer.ID);
            Assert.AreEqual(_car.Maker, _actualCustomer.Maker);
            Assert.AreEqual(_car.Model, _actualCustomer.Model);
            Assert.AreEqual(_car.Motor, _actualCustomer.Motor);
        }
        [TestMethod]
        public async Task AddCarAsync_ShouldAddNewCarAtEndOfFile_Test()
        {
            string _path = "E:\\Cars.json";
            CarService _services = new CarService(new CarServices(_path));

            // Arrange
            var _cars = await _services.GetAllAsync();
            int _countBefore = _cars.Count;

            // Act
            await _services.AddAsync(new Shared.Car()
            {
                ID = Guid.NewGuid(),
                Maker = "Toyota",
                Model = "Camry",
                Motor = "20V4"
            });

            // Arrange again to get the updated list
            _cars = await _services.GetAllAsync();
            int _countAfter = _cars.Count;

            // Assert
            Console.WriteLine($"Count Before: {_countBefore}");
            Console.WriteLine($"Count After: {_countAfter}");
            Assert.AreEqual(_countBefore + 1, _countAfter);
        }

    }
}