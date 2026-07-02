using UnityEngine;
namespace QRScanner.Demo
{

    public class BarcodeScannerDemo : MonoBehaviour
    {
        private Core.QRScanner _scannerService;

        private void Start()
        {
            // 1. Initialize the pure C# service
            _scannerService = new Core.QRScanner();

            // 2. Subscribe to the successful scan event
            _scannerService.OnQRScanned += HandleQRScanned;
        
            Debug.Log("Scanner Service initialized and waiting for input...");
        }

        private void Update()
        {
            // Feed Unity's raw keyboard input to the service every frame.
            // Input.inputString works regardless of UI focus, as long as the application window is active.
            _scannerService.ProcessInput(Input.inputString);
        }

        private void HandleQRScanned(string barcode)
        {
            // This is where you trigger your game logic, database lookup, etc.
            Debug.Log($"<color=green>[Scanner Success]</color> Read code: {barcode}");
        }

        private void OnDestroy()
        {
            // Always unsubscribe from events when the object is destroyed to prevent memory leaks
            if (_scannerService != null)
            {
                _scannerService.OnQRScanned -= HandleQRScanned;
            }
        }
    }
}