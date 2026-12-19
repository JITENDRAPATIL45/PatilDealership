namespace PatilDealership.Models
{
    public static class CarData
    {
        public static List<Car> GetAllCars() => new()
        {
            // BMW
            new Car { Id = 1, Brand = "BMW", Name = "BMW 330Li M Sport",
                Description = "A premium long-wheelbase sedan offering sporty performance, sophisticated styling, advanced technology, and first-class comfort.",
                Price = "Rs. 79.00 Lakh", MainImage = "BMW 330 Li .png",
                GalleryImage1 = "BMW 330 Li 1.png", GalleryImage2 = "BMW 330 Li 2.png", GalleryImage3 = "BMW 330 Li 3.png",
                Engine = "2.0L TwinPower Turbo 4-Cylinder", Power = "255 HP", Torque = "400 Nm",
                ZeroToHundred = "5.9 seconds", TopSpeed = "250 km/h", Transmission = "8-Speed Steptronic Automatic",
                Drive = "Rear-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "Luxury Sedan" },

            new Car { Id = 2, Brand = "BMW", Name = "BMW M2",
                Description = "A compact high-performance BMW M car delivering thrilling acceleration, sharp handling, aggressive styling, and everyday usability.",
                Price = "Rs. 1.40 Crore", MainImage = "BMW M2.png",
                GalleryImage1 = "BMW M2 1.png", GalleryImage2 = "BMW M2 2.png", GalleryImage3 = "BMW M5 3.png",
                Engine = "3.0L Twin-Turbocharged Inline-6", Power = "473 HP", Torque = "600 Nm",
                ZeroToHundred = "4.1 seconds", TopSpeed = "250 km/h", Transmission = "8-Speed Automatic",
                Drive = "Rear-Wheel Drive", Fuel = "Petrol", Seats = "4", BodyType = "Sports Coupe" },

            new Car { Id = 3, Brand = "BMW", Name = "BMW M4 Competition",
                Description = "A high-performance BMW coupé combining aggressive styling, powerful M-engineering, sharp handling, and everyday luxury.",
                Price = "Rs. 1.56 Crore", MainImage = "BMW M4.png",
                GalleryImage1 = "BMW M4 1.png", GalleryImage2 = "BMW M4 2.png", GalleryImage3 = "BMW M4 3.png",
                Engine = "3.0L Twin-Turbocharged Inline-6", Power = "503 HP", Torque = "650 Nm",
                ZeroToHundred = "3.9 seconds", TopSpeed = "250 km/h", Transmission = "8-Speed Automatic",
                Drive = "Rear-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "Sports Coupe" },

            new Car { Id = 4, Brand = "BMW", Name = "BMW M5",
                Description = "A powerful luxury performance sedan combining BMW M engineering, electrified V8 performance, and everyday practicality.",
                Price = "Rs. 2.09 Crore", MainImage = "BMW M5.png",
                GalleryImage1 = "BMW M5 1.png", GalleryImage2 = "BMW M5 3.png", GalleryImage3 = "BMW M5 2.png",
                Engine = "4.4L Twin-Turbo V8 + Electric Motor", Power = "717 HP", Torque = "1,000 Nm",
                ZeroToHundred = "3.5 seconds", TopSpeed = "305 km/h", Transmission = "8-Speed M Steptronic",
                Drive = "M xDrive AWD", Fuel = "Plug-in Hybrid", Seats = "5", BodyType = "Performance Sedan" },

            // Mercedes
            new Car { Id = 5, Brand = "Mercedes", Name = "Mercedes G-Wagon",
                Description = "An iconic luxury SUV combining legendary G-Class design with powerful AMG performance, advanced technology, and exceptional off-road capability.",
                Price = "Rs. 3.10 Crore", MainImage = "mercedes G-Wagon.png",
                GalleryImage1 = "mercedes G-Wagon 1.png", GalleryImage2 = "mercedes G-Wagon 2.png", GalleryImage3 = "mercedes G-Wagon 3.png",
                Engine = "4.0L V8 Biturbo", Power = "577 HP", Torque = "850 Nm",
                ZeroToHundred = "4.4 seconds", TopSpeed = "220 km/h", Transmission = "AMG SPEEDSHIFT TCT 9G",
                Drive = "AMG Performance 4MATIC AWD", Fuel = "Petrol", Seats = "5", BodyType = "Luxury SUV" },

            new Car { Id = 6, Brand = "Mercedes", Name = "Mercedes-AMG GT 63 4MATIC+",
                Description = "A breathtaking AMG sports car combining V8 power, precision handling and premium luxury in a striking coupé design.",
                Price = "Rs. 3.20 Crore", MainImage = "mercedes AMG c63.png",
                GalleryImage1 = "Mercedes AMG C63 1.png", GalleryImage2 = "Mercedes AMG C63 2.png", GalleryImage3 = "Mercedes AMG C63 3.png",
                Engine = "4.0L V8 Biturbo", Power = "585 HP", Torque = "800 Nm",
                ZeroToHundred = "3.2 seconds", TopSpeed = "315 km/h", Transmission = "AMG SPEEDSHIFT MCT 9G",
                Drive = "AMG Performance 4MATIC+ AWD", Fuel = "Petrol", Seats = "2", BodyType = "Sports Coupe" },

            new Car { Id = 7, Brand = "Mercedes", Name = "Mercedes-AMG C 63 S E PERFORMANCE",
                Description = "A high-performance AMG sedan combining advanced plug-in hybrid technology, explosive acceleration, and everyday luxury.",
                Price = "Rs. 1.95 Crore", MainImage = "Mercedes AMG GT Coupe.png",
                GalleryImage1 = "Mercedes AMG GT Coupe 1.png", GalleryImage2 = "Mercedes AMG GT Coupe 2.png", GalleryImage3 = "Mercedes AMG GT Coupe 3.png",
                Engine = "2.0L Turbocharged 4-Cylinder + Electric Motor", Power = "671 HP", Torque = "1,020 Nm",
                ZeroToHundred = "3.4 seconds", TopSpeed = "280 km/h", Transmission = "AMG SPEEDSHIFT MCT 9G",
                Drive = "AMG Performance 4MATIC+ AWD", Fuel = "Petrol + Plug-in Hybrid", Seats = "5", BodyType = "Performance Sedan" },

            new Car { Id = 8, Brand = "Mercedes", Name = "Mercedes-AMG SL 55 4MATIC+",
                Description = "A stunning AMG roadster combining V8 performance, luxury and an exhilarating open-top driving experience.",
                Price = "Rs. 2.34 Crore", MainImage = "Mercedes-Benz AMG SL55.png",
                GalleryImage1 = "Mercedes-Benz AMG SL55 1.png", GalleryImage2 = "Mercedes-Benz AMG SL55 2.png", GalleryImage3 = "Mercedes-Benz AMG SL55 3.png",
                Engine = "2.0L Turbocharged 4-Cylinder + Electric Motor", Power = "671 HP", Torque = "1,020 Nm",
                ZeroToHundred = "3.4 seconds", TopSpeed = "280 km/h", Transmission = "AMG SPEEDSHIFT MCT 9G",
                Drive = "AMG Performance 4MATIC+ AWD", Fuel = "Petrol + Plug-in Hybrid", Seats = "5", BodyType = "Performance Sedan" },

            // Bugatti
            new Car { Id = 9, Brand = "Bugatti", Name = "Bugatti Chiron",
                Description = "An iconic Bugatti hypercar powered by a quad-turbo W16 engine, delivering extraordinary performance, extreme speed, and unmatched luxury.",
                Price = "Rs. 28.40 Crore", MainImage = "Bugatti Chiron.png",
                GalleryImage1 = "Bugatti Chiron 1.png", GalleryImage2 = "Bugatti Chiron 2.png", GalleryImage3 = "Bugatti Chiron 3.png",
                Engine = "8.0L Quad-Turbo W16", Power = "1,479 HP", Torque = "1,600 Nm",
                ZeroToHundred = "2.4 seconds", TopSpeed = "420 km/h*", Transmission = "7-Speed Dual-Clutch Automatic",
                Drive = "All-Wheel Drive", Fuel = "Petrol", Seats = "2", BodyType = "Hypercar" },

            new Car { Id = 10, Brand = "Bugatti", Name = "Bugatti Bolide",
                Description = "An extreme track-focused Bugatti built around lightweight construction, massive aerodynamic downforce, and the legendary W16 engine.",
                Price = "Rs. 96.00 Crore", MainImage = "Bugatti bolide.png",
                GalleryImage1 = "Bugatti bolide 1.png", GalleryImage2 = "Bugatti bolide 2.png", GalleryImage3 = "Bugatti bolide 3.png",
                Engine = "8.0L Quad-Turbo W16", Power = "1,578 HP", Torque = "1,600 Nm",
                ZeroToHundred = "~2.2 seconds", TopSpeed = "380+ km/h*", Transmission = "7-Speed Sequential",
                Drive = "All-Wheel Drive", Fuel = "Petrol", Seats = "2", BodyType = "Track Hypercar" },

            new Car { Id = 11, Brand = "Bugatti", Name = "Bugatti La Voiture Noire",
                Description = "An ultra-exclusive Bugatti hypercar featuring a handcrafted black design, legendary W16 power, and unmatched luxury.",
                Price = "Rs. 160.00 Crore", MainImage = "bugatti la voiture noire.png",
                GalleryImage1 = "bugatti la voiture noire1.png", GalleryImage2 = "bugatti la voiture noire2.png", GalleryImage3 = "bugatti la voiture noire3.png",
                Engine = "8.0L Quad-Turbo W16", Power = "1,479 HP", Torque = "1,600 Nm",
                ZeroToHundred = "~2.4 seconds", TopSpeed = "420 km/h", Transmission = "7-Speed Dual-Clutch Automatic",
                Drive = "All-Wheel Drive", Fuel = "Petrol", Seats = "2", BodyType = "Luxury Hypercar" },

            new Car { Id = 12, Brand = "Bugatti", Name = "Bugatti Mistral",
                Description = "Ultra-exclusive open-top Bugatti powered by the legendary W16 engine, combining breathtaking performance with luxury and an iconic roadster design.",
                Price = "Rs. 36.52 Crore", MainImage = "bugatti mistral.png",
                GalleryImage1 = "bugatti mistral1.png", GalleryImage2 = "bugatti mistral2.png", GalleryImage3 = "bugatti mistral3.png",
                Engine = "8.0L Quad-Turbo W16", Power = "1,578 HP", Torque = "1,600 Nm",
                ZeroToHundred = "~2.4 seconds", TopSpeed = "420 km/h", Transmission = "7-Speed Dual-Clutch Automatic",
                Drive = "All-Wheel Drive", Fuel = "Petrol", Seats = "2", BodyType = "Roadster Hypercar" },

            // Tata
            new Car { Id = 13, Brand = "Tata", Name = "Tata Nexon",
                Description = "A stylish compact SUV offering strong performance, modern technology, premium comfort, and excellent everyday practicality.",
                Price = "Rs. 7.99 Lakh", MainImage = "tata nexon.png",
                GalleryImage1 = "tata nexon 1.png", GalleryImage2 = "tata nexon 2.png", GalleryImage3 = "tata nexon 3.png",
                Engine = "1.2L Turbocharged Petrol", Power = "118 HP", Torque = "170 Nm",
                ZeroToHundred = "~11 seconds", TopSpeed = "~180 km/h", Transmission = "6-Speed Manual / 6-Speed AMT / 7-Speed DCA",
                Drive = "Front-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "Compact SUV" },

            new Car { Id = 14, Brand = "Tata", Name = "Tata Curvv",
                Description = "Stylish coupe SUV with a bold design, spacious interior, modern technology and a smooth driving experience.",
                Price = "Rs. 10.00 Lakh", MainImage = "Tata Curvv.png",
                GalleryImage1 = "Tata Curvv 1.png", GalleryImage2 = "Tata Curvv 2.png", GalleryImage3 = "Tata Curvv 3.png",
                Engine = "1.2L Turbocharged Petrol", Power = "123 HP", Torque = "225 Nm",
                ZeroToHundred = "~10 seconds", TopSpeed = "~180 km/h", Transmission = "6-Speed Manual / 7-Speed DCA",
                Drive = "Front-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "SUV Coupe" },

            new Car { Id = 15, Brand = "Tata", Name = "Tata Punch",
                Description = "Compact SUV with bold styling, practical interiors, modern features and excellent city-friendly performance.",
                Price = "Rs. 6.00 Lakh", MainImage = "Tata punch.png",
                GalleryImage1 = "Tata punch 1.png", GalleryImage2 = "Tata punch 2.png", GalleryImage3 = "Tata punch 3.png",
                Engine = "1.2L Petrol", Power = "87 HP", Torque = "115 Nm",
                ZeroToHundred = "~18 sec", TopSpeed = "N/A", Transmission = "5-Speed Manual / AMT",
                Drive = "Front-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "Compact SUV" },

            new Car { Id = 16, Brand = "Tata", Name = "Tata Sierra",
                Description = "Premium SUV with a bold modern design, spacious cabin, advanced features and strong road presence.",
                Price = "Rs. 11.00 Lakh", MainImage = "Tata sierra.png",
                GalleryImage1 = "Tata sierra 1.png", GalleryImage2 = "Tata sierra 2.png", GalleryImage3 = "Tata sierra 3.png",
                Engine = "1.5L Turbo Petrol", Power = "~160 HP", Torque = "~250 Nm",
                ZeroToHundred = "~10 sec", TopSpeed = "N/A", Transmission = "6-Speed Manual / Automatic",
                Drive = "Front-Wheel Drive", Fuel = "Petrol", Seats = "5", BodyType = "Premium SUV" }
        };
    }
}