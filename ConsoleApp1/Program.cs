



using ConsoleApp1;

var cars = CarRepository.GetCars();
var default_Car = new Car(44 , "VolvoX" , "GT" , 2020 , "ABC" , "RED" , 220);
var info = cars.FirstOrDefault(c => c.Make == "Volvobb");

CarRepository.Print(null);
