using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment2.Models
{
    internal class IDevice
    {
        private interface IDevice
        {
            void TurnOn();
            void TurnOff();
            void ShowStatus();
        }
        class Light : IDevice
        {
            private bool isOn;
            private int brightness;
            public Light()
            {
                isOn = false;
                brightness = 0; 
            }
            public void TurnOn()
            {
                isOn = true;
                brightness = 100; 
            }
            public void TurnOff()
            {
                isOn = false;
                brightness = 0; 
            }
            public void ShowStatus()
            {
                Console.WriteLine($"LightBulb is currently {(isOn ? "ON" : "OFF")} ,Brightness: {brightness}%.");
            }
        }    
        class Thermostat : IDevice
        {
            private bool isOn;
            private double currentTemperature;
            public Thermostat()
            {
                
                isOn = false;
            }
            public void TurnOn()
            {
                isOn = true;
                currentTemperature = 24.0; 
            }
            public void TurnOff()
            {
                isOn = false;
            }
            public void ShowStatus()
            {
                Console.WriteLine($"Thermostat is currently {(isOn ? "ON" : "OFF")}, Current Temperature: {currentTemperature}°C.");
            }
        }

    }
    class Controller
    {
        public void OperatelDevice(IDevice device)
        {
            device.TurnOn();
            device.ShowStatus();
            device.TurnOff();
            device.ShowStatus();
        }
        internal void OperatelDevice(Light livingRoom)
        {
            throw new NotImplementedException();
        }
        internal void OperatelDevice(Thermostat homeThermostat)
        {
            throw new NotImplementedException();
        }
    }
}
