using Shiny.BluetoothLE;
using Shiny;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShinyBleIssue
{
    public class BleLifecycleDelegate : IBleDelegate
    {
        private readonly IBleManager bleManager;

        public BleLifecycleDelegate(IBleManager bleManager)
        {
            Console.WriteLine("** Hello BleLifecycleDelegate **");
            this.bleManager = bleManager;
        }

        public async Task OnAdapterStateChanged(AccessState state)
        {
            Console.WriteLine($"🔄 [BLE] Bluetooth state : {state}");

            if (state == AccessState.Available)
            {
                Console.WriteLine("✅ Bluetooth enabled");
            }
            else
            {
                Console.WriteLine("❌ Bluetooth disabled !");
            }

            return;
        }

        public Task OnPeripheralStateChanged(IPeripheral peripheral)
        {
            return Task.CompletedTask;
        }
    }
}
